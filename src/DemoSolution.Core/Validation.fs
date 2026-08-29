/// Applicative validation helpers – accumulate all errors instead of short-circuiting.
module DemoSolution.Core.Validation

open DemoSolution.Core.Result

// ─── Validation type alias ───────────────────────────────────────────────────

type Validation<'a> = Result<'a, string list>

// ─── Helpers ─────────────────────────────────────────────────────────────────

let validateNotEmpty (fieldName: string) (value: string) : Validation<string> =
    if System.String.IsNullOrWhiteSpace(value) then
        Error [$"{fieldName} must not be empty."]
    else
        Ok value

let validatePositive (fieldName: string) (value: float) : Validation<float> =
    if value > 0.0 then Ok value
    else Error [$"{fieldName} must be a positive number (got {value})."]

let validateNonNegative (fieldName: string) (value: float) : Validation<float> =
    if value >= 0.0 then Ok value
    else Error [$"{fieldName} must be non-negative (got {value})."]

let validateRange (fieldName: string) (min: float) (max: float) (value: float) : Validation<float> =
    if value >= min && value <= max then Ok value
    else Error [$"{fieldName} must be in [{min}, {max}] (got {value})."]

/// Combine two validations, accumulating errors.
let andAlso (v1: Validation<'a>) (v2: Validation<'b>) : Validation<'a * 'b> =
    combine v1 v2

/// Apply a function inside Validation, accumulating errors on the left.
let applyValidation (fV: Validation<'a -> 'b>) (xV: Validation<'a>) : Validation<'b> =
    match fV, xV with
    | Ok f,     Ok x     -> Ok (f x)
    | Error e1, Error e2 -> Error (e1 @ e2)
    | Error e,  _        -> Error e
    | _,        Error e  -> Error e

let (<*|>) = applyValidation
