namespace RProvider.Runtime

open System.Collections.Generic
open RBridge
open RBridge.Extensions
open RBridge.Extensions.ActivePatterns
open RProvider.Common
open RProvider.Common.Serialisation
open RProvider.Runtime
open RProvider
open DisposeOps


/// [omit]
/// The layer that the type provider accesses to
/// interop with R.
module RInterop =

    type private ResultBuilder() =
        member _.Bind(m, f) = Result.bind f m
        member _.Return(x) = Ok x
        member _.ReturnFrom(m: Result<_, _>) = m
        member _.Zero() = Ok()
        member _.Delay(f) = f ()

    let private result = ResultBuilder()

    let private ofOption errMsg =
        function
        | Some o -> Ok o
        | None -> Error errMsg

    /// List packages available in the loaded R instance.
    let getPackages () : string [] =
        LogFile.logf "Communicating with R to get packages"

        match Evaluate.eval Singletons.globalEnv.Value ".packages(all.available=T)" with
        | Error e ->
            LogFile.logf "Failed to get packages from R: %s" e
            Array.empty
        | Ok v ->
            v |>> function
            | CharacterVector Singletons.engine.Value v ->
                v
                |>> Extract.extractStringArray Singletons.engine.Value
                |> Array.choose id
            | _ -> failwith "Unexpected result getting packages"

    open DisposeOps

    /// Get the description for a particular package from R.
    let getPackageDescription packageName : string =
        Evaluate.eval Singletons.globalEnv.Value (sprintf "packageDescription(\"%s\")$Description" packageName)
        |>>! (SymbolicExpression.tryGetValue >> ofOption "[Could not extract package description]")
        |> Result.defaultValue "[Could not get package description from R]"

    let private rdDocumentationScript =
        """
rprovider_normalize_ws <- function(s) {
  if (length(s) == 0L || is.na(s)) return("")
  trimws(gsub("[[:space:]]+", " ", as.character(s)))
}

rprovider_rd_node_text <- function(x) {
  if (is.null(x)) return("")
  if (is.character(x)) return(paste(x, collapse = ""))
  if (!is.list(x)) return("")
  tag <- attr(x, "Rd_tag")
  if (is.null(tag)) tag <- ""
  if (tag %in% c("\\dots", "\\ldots")) return("...")
  if (identical(tag, "\\cr")) return("\n")
  if (identical(tag, "\\R")) return("R")
  if (tag %in% c("\\eqn", "\\deqn")) {
    if (length(x) >= 2L) return(rprovider_rd_node_text(x[[2L]]))
    if (length(x) >= 1L) return(rprovider_rd_node_text(x[[1L]]))
    return("")
  }
  if (identical(tag, "\\ifelse")) {
    if (length(x) >= 3L) return(rprovider_rd_node_text(x[[3L]]))
    if (length(x) >= 2L) return(rprovider_rd_node_text(x[[2L]]))
    return("")
  }
  if (identical(tag, "\\href")) {
    if (length(x) >= 2L) return(rprovider_rd_node_text(x[[2L]]))
    if (length(x) >= 1L) return(rprovider_rd_node_text(x[[1L]]))
    return("")
  }
  if (identical(tag, "\\link")) {
    if (length(x) >= 2L) return(rprovider_rd_node_text(x[[2L]]))
    return(paste(vapply(x, rprovider_rd_node_text, "", USE.NAMES = FALSE), collapse = ""))
  }
  if (tag %in% c("\\sQuote", "\\squote")) {
    inner <- paste(vapply(x, rprovider_rd_node_text, "", USE.NAMES = FALSE), collapse = "")
    return(paste0("'", inner, "'"))
  }
  if (tag %in% c("\\dQuote", "\\dquote")) {
    inner <- paste(vapply(x, rprovider_rd_node_text, "", USE.NAMES = FALSE), collapse = "")
    return(paste0("\"", inner, "\""))
  }
  paste(vapply(x, rprovider_rd_node_text, "", USE.NAMES = FALSE), collapse = "")
}

rprovider_rd_arguments <- function(rd) {
  tags <- vapply(rd, function(node) {
    tag <- attr(node, "Rd_tag")
    if (is.null(tag)) "" else tag
  }, "")
  idx <- which(tags == "\\arguments")
  if (!length(idx)) return(list())
  args <- rd[[idx[1L]]]
  out <- list()
  collect <- function(node) {
    tag <- attr(node, "Rd_tag")
    if (is.null(tag)) tag <- ""
    if (identical(tag, "\\item") && length(node) >= 2L) {
      name <- rprovider_normalize_ws(rprovider_rd_node_text(node[[1L]]))
      description <- rprovider_normalize_ws(rprovider_rd_node_text(node[[2L]]))
      names <- trimws(strsplit(name, ",", fixed = TRUE)[[1L]])
      for (argName in names) {
        if (nzchar(argName)) {
          out[[length(out) + 1L]] <<- list(argName, description)
        }
      }
    } else if (tag %in% c("\\arguments", "\\itemize", "\\enumerate", "\\describe")) {
      for (child in node) collect(child)
    }
  }
  collect(args)
  out
}

rprovider_function_documentation <- function(packageName) {
  rdPath <- system.file("Meta", "Rd.rds", package = packageName)
  if (!nzchar(rdPath)) return(character())
  rds <- readRDS(rdPath)
  db <- tryCatch(suppressWarnings(tools::Rd_db(packageName)), error = function(e) list())
  rows <- character()
  for (i in seq_len(nrow(rds))) {
    fn <- rprovider_normalize_ws(rds$Name[i])
    title <- rprovider_normalize_ws(rds$Title[i])
    file <- as.character(rds$File[i])
    rd <- if (file %in% names(db)) db[[file]] else NULL
    args <- if (is.null(rd)) list() else rprovider_rd_arguments(rd)
    if (length(args) == 0L) {
      rows <- c(rows, paste(fn, title, "", "", sep = "\t"))
    } else {
      for (a in args) {
        rows <- c(rows, paste(fn, title, rprovider_normalize_ws(a[[1L]]), rprovider_normalize_ws(a[[2L]]), sep = "\t"))
      }
    }
  }
  rows
}
"""

    /// Read a package's help metadata to extract the title of each
    /// user-facing function together with descriptions of its arguments.
    let getFunctionDocumentation packageName : (string * string * (string * string)[]) array =
        let evalStringArray expr : Result<string [], string> =
            Evaluate.eval Singletons.globalEnv.Value expr
            |>>! (SymbolicExpression.tryGetValue >> ofOption "Could not extract to string array")

        result {
            do! Evaluate.exec Singletons.globalEnv.Value ("{\n" + rdDocumentationScript + "\nNULL\n}")
            let! rows = evalStringArray $"rprovider_function_documentation('{packageName}')"

            return
                rows
                |> Array.choose (fun row ->
                    let parts = row.Split([| '\t' |])
                    if parts.Length >= 4 then
                        Some(parts.[0], parts.[1], parts.[2], String.concat "\t" parts.[3..])
                    else None)
                |> Array.groupBy (fun (name, _, _, _) -> name)
                |> Array.map (fun (name, entries) ->
                    let title = entries.[0] |> fun (_, title, _, _) -> title
                    let arguments =
                        entries
                        |> Array.choose (fun (_, _, argName, argDescription) ->
                            if System.String.IsNullOrWhiteSpace argName then None
                            else Some(argName, argDescription))
                    name, title, arguments)
        }
        |> Result.defaultValue [||]

    /// Read a package's metadata to extract descriptions
    /// of each user-facing function.
    let getFunctionDescriptions packageName : (string * string) array =
        getFunctionDocumentation packageName
        |> Array.map (fun (name, title, _) -> name, title)

    let loadPackage packageName : unit =
        if not (Singletons.loadedPackages.Contains packageName) then
            use result =
                Evaluate.eval Singletons.globalEnv.Value ("require(" + packageName + ")")
                |> Result.defaultWith (fun _ -> failwith "Failed to load package")

            match SymbolicExpression.tryGetValue<bool option> result |> ofOption "Failed to load package" with
            | Error e -> failwith e
            | Ok res ->
                match res with
                | Some res -> if not res then failwithf "Package %s not installed" packageName
                | None -> failwithf "Loading package %s failed" packageName

                Singletons.loadedPackages.Add packageName |> ignore

    /// Determines whether an expression is a value or a function.
    /// If a function, determines which arguments are available.
    let internal bindingInfo sexp : RValue =

        match sexp with
        | Closure Singletons.engine.Value clos ->
            let names =
                match Closures.tryFormals Singletons.engine.Value clos with
                | Some formals -> formals |> List.map (fun f -> f.Name)
                | None -> []

            let hasVarArgs = names |> List.contains "..."
            let args = names |> List.filter ((<>) "...")
            RValue.Function(args, hasVarArgs)

        | ActivePatterns.BuiltinFunction Singletons.engine.Value _
        | ActivePatterns.SpecialFunction Singletons.engine.Value _ ->
            // Don't know how to reflect on builtin or special args so just do as varargs
            RValue.Function([], true)

        | RealVector Singletons.engine.Value _
        | CharacterVector Singletons.engine.Value _
        | LogicalVector Singletons.engine.Value _
        | IntegerVector Singletons.engine.Value _
        | ComplexVector Singletons.engine.Value _
        | RawVector Singletons.engine.Value _
        | List Singletons.engine.Value _ -> RValue.Value

        | _ ->
            // LogFile.logf "Ignoring name of unknown SEXP: %A" (SymbolicExpression.print Singletons.engine.Value sexp)
            RValue.Value

    /// Get bindings representing the named and varargs of
    /// each function in a package.
    let getBindings (packageName: string) =

        // Get the package environment (not namespace environment)
        let pkgNs = Environment.ofNamespace Singletons.engine.Value packageName

        let names = 
            Call.callFuncByName Convert.toR Singletons.globalEnv.Value "base" "getNamespaceExports" [] [| pkgNs |]
            |>>= (Extract.extractStringArray Singletons.engine.Value >> Array.choose id)
            |> Result.defaultValue [||]

        let lazyData =
            Evaluate.eval Singletons.globalEnv.Value (sprintf "ls(loadNamespace(\"%s\")$.__NAMESPACE__.$lazydata)" packageName)
            |>>= (Extract.extractStringArray Singletons.engine.Value >> Array.choose id)
            |> Result.defaultValue [||]

        names
        |> Array.choose
            (fun name ->
                match Environment.tryGetValue Singletons.engine.Value pkgNs name with
                | None -> None
                | Some sexp ->
                    use forced = Promise.force Singletons.engine.Value sexp
                    let info = bindingInfo forced
                    Some(name, serializeRValue info))
        |> Array.append (lazyData |> Array.map(fun l -> l, serializeRValue RValue.Value))

    let globalEnvironment () = Singletons.globalEnv.Value

    /// Given an R environment scope, call a function given the
    /// named and unnamed arguments.
    let callFunc
        (rEnv: REnvironment)
        (fn: SymbolicExpression)
        (argsByName: seq<KeyValuePair<string, obj>>)
        (varArgs: obj [])
        : SymbolicExpression =

        Call.callFunc Convert.toR rEnv fn argsByName varArgs
        |> Result.defaultWith (fun e -> failwithf "Error in function: %s" e)

    /// Call an R function by name given a function name.
    let callFuncByName
        (rEnv: REnvironment)
        (packageName: string)
        (funcName: string)
        (namedArgs: seq<KeyValuePair<string, obj>>)
        (varArgs: obj array)
        : SymbolicExpression =

        Call.callFuncByName Convert.toR rEnv packageName funcName namedArgs varArgs
        |> Result.defaultWith (fun e -> failwithf "Error in function: %s" e)

    /// Call an R function given arguments, using serialised values (i.e.
    /// from the type provider itself over a socket).
    /// Always uses the global environment.
    let call
        (packageName: string)
        (funcName: string)
        (serializedRVal: string)
        (namedArgs: obj [])
        (varArgs: obj [])
        : SymbolicExpression =

        Call.call Convert.toR packageName funcName serializedRVal namedArgs varArgs
        |> Result.defaultWith (fun e -> failwithf "Error in function: %s" e)

    /// Checks if an R package is installed.
    let isPackageInstalled globEnv (pkgName: string) =
        try
            let res =
                callFuncByName globEnv "base" "requireNamespace"
                    (dict [
                        "package", box pkgName
                        "quietly", box true
                    ]) [||]
            res.FromR<bool>() = true
        with _ -> false


/// Printing using R's internal print() function.
module Printing =

    /// Print an R expression in R's console.
    let internal callPrint (env: REnvironment) (sexp: SymbolicExpression) =
        RInterop.callFuncByName env "base" "print" [] [| sexp |] |> ignore

    /// Sink redirects output from R into a file.
    let callSink (env: REnvironment) (file: string option) =
        match file with
        | Some path -> RInterop.callFuncByName env "base" "sink" (dict [ "file", box path ]) [||] |> ignore
        | None -> RInterop.callFuncByName env "base" "sink" [] [||] |> ignore

    /// Print by redirecting the output to a temp file.
    let internal printUsingTempFile (sexp: SymbolicExpression) =
        let temp = System.IO.Path.GetTempFileName()

        try
            callSink Singletons.globalEnv.Value (Some temp)
            callPrint Singletons.globalEnv.Value sexp
            callSink Singletons.globalEnv.Value None
            System.IO.File.ReadAllText temp
        finally
            System.IO.File.Delete temp


namespace RProvider

/// Contains helper functions for calling the functions generated by the R provider,
/// such as the `namedParams` function for specifying named parameters.
/// The module is automatically opened when you open the `RProvider` namespace.
[<AutoOpen>]
module Helpers =

    /// Construct a dictionary of named params to pass to an R function.
    ///
    /// ## Example
    /// For example, if you want to call the `R.plot` function with named parameters
    /// specifying `x`, `type`, `col` and `ylim`, you can use the following:
    ///
    ///     [ "x", box widgets;
    ///       "type", box "o";
    ///       "col", box "blue";
    ///       "ylim", box [0; 25] ]
    ///     |> namedParams |> R.plot
    ///
    let namedParams (s: seq<string * _>) = dict <| Seq.map (fun (n, v) -> n, box v) s
