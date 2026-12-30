using System;
using System.Collections.Generic;

namespace KLPlumbingCore
{
    public struct PointMm
    {
        public readonly double X, Y, Z;
        public PointMm(double x, double y, double z) { X = x; Y = y; Z = z; }
    }

    public sealed class SlopeResult
    {
        public double HorizontalLengthMm, AvailableFallMm, RequiredFallMm, ShortfallMm;
        public bool HasReverseSegment, HasInsufficientSegment;
        public bool Feasible { get { return !HasReverseSegment && !HasInsufficientSegment && ShortfallMm <= 0.001; } }
    }

    public static class DrainSlope
    {
        public static SlopeResult Evaluate(IReadOnlyList<PointMm> downstreamPath, double minimumSlope,
            double additionalFittingFallMm = 0)
        {
            if (downstreamPath == null || downstreamPath.Count < 2) throw new ArgumentException("At least two points are required.");
            if (minimumSlope < 0 || double.IsNaN(minimumSlope) || double.IsInfinity(minimumSlope))
                throw new ArgumentOutOfRangeException("minimumSlope");
            if (additionalFittingFallMm < 0 || double.IsNaN(additionalFittingFallMm) || double.IsInfinity(additionalFittingFallMm))
                throw new ArgumentOutOfRangeException("additionalFittingFallMm");

            var result = new SlopeResult();
            for (int i = 1; i < downstreamPath.Count; i++)
            {
                var start = downstreamPath[i - 1];
                var end = downstreamPath[i];
                double length = Math.Sqrt(Math.Pow(end.X - start.X, 2) + Math.Pow(end.Y - start.Y, 2));
                double fall = start.Z - end.Z;
                if (fall < -0.001) result.HasReverseSegment = true;
                if (length > 0.001 && fall + 0.001 < minimumSlope * length)
                    result.HasInsufficientSegment = true;
                result.HorizontalLengthMm += length;
            }

            result.AvailableFallMm = downstreamPath[0].Z - downstreamPath[downstreamPath.Count - 1].Z;
            result.RequiredFallMm = minimumSlope * result.HorizontalLengthMm + additionalFittingFallMm;
            result.ShortfallMm = Math.Max(0, result.RequiredFallMm - result.AvailableFallMm);
            return result;
        }
    }
}
