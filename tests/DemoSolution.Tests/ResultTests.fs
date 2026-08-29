module DemoSolution.Tests.ResultTests

open Microsoft.VisualStudio.TestTools.UnitTesting
open DemoSolution.Core.Result

[<TestClass>]
type ResultTests() =

    [<TestMethod>]
    member _.``succeed returns Ok``() =
        let r = succeed 42
        Assert.AreEqual(Ok 42, r)

    [<TestMethod>]
    member _.``fail returns Error``() =
        let r : Result<int, string> = fail "oops"
        Assert.AreEqual(Error "oops", r)

    [<TestMethod>]
    member _.``bind propagates Ok``() =
        let r = succeed 10 >>= (fun x -> succeed (x * 2))
        Assert.AreEqual(Ok 20, r)

    [<TestMethod>]
    member _.``bind short-circuits on Error``() =
        let mutable called = false
        let r : Result<int, string> =
            fail "err" >>= (fun x -> called <- true; succeed (x + 1))
        Assert.IsFalse(called)
        Assert.AreEqual(Error "err", r)

    [<TestMethod>]
    member _.``map transforms Ok value``() =
        let r = succeed 5 |> map (fun x -> x * x)
        Assert.AreEqual(Ok 25, r)

    [<TestMethod>]
    member _.``map does not affect Error``() =
        let r : Result<int, string> = fail "e" |> map (fun x -> x + 1)
        Assert.AreEqual(Error "e", r)

    [<TestMethod>]
    member _.``result computation expression works``() =
        let r =
            result {
                let! a = succeed 3
                let! b = succeed 4
                return a + b
            }
        Assert.AreEqual(Ok 7, r)

    [<TestMethod>]
    member _.``result computation expression short-circuits``() =
        let r =
            result {
                let! a = succeed 3
                let! _ = fail "stop"
                return a + 100   // should not reach here
            }
        Assert.AreEqual(Error "stop", r)

    [<TestMethod>]
    member _.``tee calls side-effect on Ok``() =
        let mutable seen = 0
        succeed 7 |> tee (fun x -> seen <- x) |> ignore
        Assert.AreEqual(7, seen)

    [<TestMethod>]
    member _.``ofOption returns Ok when Some``() =
        Assert.AreEqual(Ok 99, ofOption "missing" (Some 99))

    [<TestMethod>]
    member _.``ofOption returns Error when None``() =
        Assert.AreEqual(Error "missing", ofOption "missing" (None: int option))
