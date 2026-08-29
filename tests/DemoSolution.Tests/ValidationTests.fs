module DemoSolution.Tests.ValidationTests

open Microsoft.VisualStudio.TestTools.UnitTesting
open DemoSolution.Core.Validation

[<TestClass>]
type ValidationTests() =

    [<TestMethod>]
    member _.``validateNotEmpty returns Ok for non-empty string``() =
        Assert.AreEqual(Ok "hello", validateNotEmpty "Field" "hello")

    [<TestMethod>]
    member _.``validateNotEmpty returns Error for empty string``() =
        match validateNotEmpty "Field" "" with
        | Error [msg] -> Assert.IsTrue(msg.Contains("Field"))
        | _           -> Assert.Fail("Expected a single error message")

    [<TestMethod>]
    member _.``validatePositive returns Ok for positive number``() =
        Assert.AreEqual(Ok 5.0, validatePositive "X" 5.0)

    [<TestMethod>]
    member _.``validatePositive returns Error for zero``() =
        match validatePositive "X" 0.0 with
        | Error [_] -> ()
        | _         -> Assert.Fail("Expected an error")

    [<TestMethod>]
    member _.``validateRange returns Ok within bounds``() =
        Assert.AreEqual(Ok 50.0, validateRange "T" 0.0 100.0 50.0)

    [<TestMethod>]
    member _.``validateRange returns Error outside bounds``() =
        match validateRange "T" 0.0 100.0 150.0 with
        | Error [_] -> ()
        | _         -> Assert.Fail("Expected an error")

    [<TestMethod>]
    member _.``andAlso accumulates two errors``() =
        let v1 : Result<float, string list> = Error ["err1"]
        let v2 : Result<float, string list> = Error ["err2"]
        match andAlso v1 v2 with
        | Error errs -> Assert.AreEqual(2, errs.Length)
        | _          -> Assert.Fail("Expected accumulated errors")
