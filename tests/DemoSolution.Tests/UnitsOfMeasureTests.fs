module DemoSolution.Tests.UnitsOfMeasureTests

open Microsoft.VisualStudio.TestTools.UnitTesting
open DemoSolution.Core.UnitsOfMeasure

[<TestClass>]
type UnitsOfMeasureTests() =

    [<TestMethod>]
    member _.``toMm converts metres to millimetres``() =
        let v = 1.0<m>
        let result = toMm v
        Assert.AreEqual(1000.0<mm>, result)

    [<TestMethod>]
    member _.``toM converts millimetres to metres``() =
        let v = 500.0<mm>
        let result = toM v
        Assert.AreEqual(0.5<m>, result)

    [<TestMethod>]
    member _.``toDeg converts radians to degrees``() =
        let pi = System.Math.PI
        let result = toDeg (pi * 1.0<rad>)
        Assert.AreEqual(180.0, float result, 1e-10)

    [<TestMethod>]
    member _.``toRad converts degrees to radians``() =
        let result = toRad 180.0<deg>
        Assert.AreEqual(System.Math.PI, float result, 1e-10)

    [<TestMethod>]
    member _.``round-trip mm -> m -> mm is identity``() =
        let original = 250.0<mm>
        let result = original |> toM |> toMm
        Assert.AreEqual(float original, float result, 1e-10)

    [<TestMethod>]
    member _.``toPa converts MPa to Pa``() =
        let result = toPa 1.0<MPa>
        Assert.AreEqual(1_000_000.0, float result, 1e-6)

    [<TestMethod>]
    member _.``toMPa converts Pa to MPa``() =
        let result = toMPa 1_000_000.0<Pa>
        Assert.AreEqual(1.0, float result, 1e-10)

    [<TestMethod>]
    member _.``toKN converts N to kN``() =
        let result = toKN 5000.0<N>
        Assert.AreEqual(5.0, float result, 1e-10)

    [<TestMethod>]
    member _.``toN converts kN to N``() =
        let result = toN 3.0<kN>
        Assert.AreEqual(3000.0, float result, 1e-10)
