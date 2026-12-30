using System;
using KLPlumbingCore;

public static class DrainSlopeTests
{
    private static void Check(bool condition, string name)
    {
        if (!condition) throw new Exception(name);
    }

    public static void Main()
    {
        // The 2% slope and 110 mm fall are test inputs from the plan, not project defaults.
        var direct = DrainSlope.Evaluate(new[] { new PointMm(0, 0, 2800), new PointMm(5000, 0, 2690) }, 0.02);
        var detour = DrainSlope.Evaluate(new[] { new PointMm(0, 0, 2800), new PointMm(6200, 0, 2690) }, 0.02);
        var moved = DrainSlope.Evaluate(new[] { new PointMm(0, 0, 2800), new PointMm(5500, 0, 2690) }, 0.02);
        var fitting = DrainSlope.Evaluate(new[] { new PointMm(0, 0, 2800), new PointMm(5500, 0, 2690) }, 0.02, 5);
        var reverse = DrainSlope.Evaluate(new[] {
            new PointMm(0, 0, 2800), new PointMm(2000, 0, 2760), new PointMm(3000, 0, 2770), new PointMm(5000, 0, 2690)
        }, 0.02);

        Check(direct.Feasible && direct.RequiredFallMm == 100, "A fall");
        Check(!detour.Feasible && Math.Abs(detour.ShortfallMm - 14) < 0.001, "B lacks 14 mm");
        Check(moved.Feasible && moved.ShortfallMm == 0, "C preliminary");
        Check(!fitting.Feasible && Math.Abs(fitting.ShortfallMm - 5) < 0.001, "C with fitting lacks 5 mm");
        Check(!reverse.Feasible && reverse.HasReverseSegment, "Reverse segment rejected");
        Console.WriteLine("PASS DrainSlope: 5 scenarios");
    }
}
