namespace RProvider.Abstractions

/// An raw R expression represented by a pointer.
type RSymbolicExpr = {
    ptr: nativeint
    dispose: unit -> unit }

/// An expression (function, value etc.) in R.
/// It is the root erased type of R expressions within
/// RProvider. Takes ownership of R memory off of RBridge.
type RExpr =
    | RExpr of RSymbolicExpr
    
    interface System.IDisposable with
        member this.Dispose() =
            let (RExpr inner) = this
            inner.dispose ()


/// Helpers to bridge between RExpr and the runtime.
module RExpr =

    /// Unwrap an RExpr to its underlying object.
    let unwrap (RExpr o) = o

    /// Wrap an object back into RExpr.
    let wrap (o: RSymbolicExpr) = RExpr o
