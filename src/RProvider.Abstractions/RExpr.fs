namespace RProvider.Abstractions

open System

/// An expression (function, value etc.) in R.
/// It is the root erased type of R expressions within
/// RProvider.
type RExpr =
    | RExpr of IDisposable
    
    interface IDisposable with
        member this.Dispose() =
            let (RExpr inner) = this
            inner.Dispose ()


/// Helpers to bridge between RExpr and the runtime.
module RExpr =

    /// Unwrap an RExpr to its underlying object.
    let unwrap (RExpr o) = o

    /// Wrap an object back into RExpr.
    let wrap (o: IDisposable) = RExpr o
