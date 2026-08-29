/// Railway-Oriented Programming (ROP) helpers built on top of F# Result<'T,'E>.
module DemoSolution.Core.Result

// ─── Core ROP Operators ───────────────────────────────────────────────────────

/// Bind (>>=): chain Result-returning functions.
let bind (f: 'a -> Result<'b, 'e>) (result: Result<'a, 'e>) : Result<'b, 'e> =
    match result with
    | Ok value    -> f value
    | Error error -> Error error

/// Map: transform the Ok value, leaving Error unchanged.
let map (f: 'a -> 'b) (result: Result<'a, 'e>) : Result<'b, 'e> =
    match result with
    | Ok value    -> Ok (f value)
    | Error error -> Error error

/// MapError: transform the Error value, leaving Ok unchanged.
let mapError (f: 'e1 -> 'e2) (result: Result<'a, 'e1>) : Result<'a, 'e2> =
    match result with
    | Ok value    -> Ok value
    | Error error -> Error (f error)

/// Apply: apply a Result<function> to a Result<value>.
let apply (fResult: Result<'a -> 'b, 'e>) (xResult: Result<'a, 'e>) : Result<'b, 'e> =
    match fResult, xResult with
    | Ok f,    Ok x    -> Ok (f x)
    | Error e, _       -> Error e
    | _,       Error e -> Error e

/// Lift a plain function into the Result world.
let lift (f: 'a -> 'b) (x: 'a) : Result<'b, 'e> = Ok (f x)

/// Return Ok.
let succeed (x: 'a) : Result<'a, 'e> = Ok x

/// Return Error.
let fail (e: 'e) : Result<'a, 'e> = Error e

/// Combine two Results, keeping both errors when both fail.
let combine (r1: Result<'a, 'e list>) (r2: Result<'b, 'e list>) : Result<'a * 'b, 'e list> =
    match r1, r2 with
    | Ok a,     Ok b     -> Ok (a, b)
    | Error e1, Error e2 -> Error (e1 @ e2)
    | Error e,  _        -> Error e
    | _,        Error e  -> Error e

/// Execute a side-effecting function on Ok, then pass through unchanged.
let tee (f: 'a -> unit) (result: Result<'a, 'e>) : Result<'a, 'e> =
    match result with
    | Ok value -> f value; Ok value
    | error    -> error

/// Convert Option to Result.
let ofOption (error: 'e) (opt: 'a option) : Result<'a, 'e> =
    match opt with
    | Some value -> Ok value
    | None       -> Error error

/// Convert Result to Option (discards error).
let toOption (result: Result<'a, 'e>) : 'a option =
    match result with
    | Ok value -> Some value
    | Error _  -> None

// ─── Computation Expression ───────────────────────────────────────────────────

type ResultBuilder() =
    member _.Return(x)          = Ok x
    member _.ReturnFrom(m)      = m
    member _.Bind(m, f)         = bind f m
    member _.Zero()             = Ok ()
    member _.Combine(m1, m2)    = bind (fun _ -> m2) m1
    member _.Delay(f)           = f
    member _.Run(f)             = f ()

let result = ResultBuilder()

// ─── Infix Operators ──────────────────────────────────────────────────────────

/// Bind operator.
let (>>=) m f = bind f m

/// Kleisli composition (fish operator).
let (>=>) f g x = f x >>= g

/// Map operator.
let (<!>) f m = map f m

/// Apply operator.
let (<*>) fR xR = apply fR xR
