using System;

namespace ExoInstruments.Core
{
    /// <summary>
    /// The boresight's recent path on the sky, split into a steady drift and the wobble about it.
    ///
    /// The body rate at one instant cannot tell those apart. Read as a drift across the whole exposure,
    /// the wobble of an attitude held by reaction wheels smeared a frame by thousands of arcseconds,
    /// which the kernel then cut into a flat square around every star. Sampled in the equatorial frame,
    /// so a frame that co-rotates with the planet adds no motion of its own.
    /// </summary>
    public sealed class BoresightMotion
    {
        /// <summary>Samples closer than this add nothing to a drift or an rms, and would shorten the span held.</summary>
        public const double SampleIntervalSeconds = 0.1;

        /// <summary>Shortest window an estimate is made over, so a short exposure still sees the wobble.</summary>
        public const double MinimumWindowSeconds = 2.0;

        // 4096 samples at 0.1 s is the last 409 s; a longer exposure extrapolates the drift from them.
        private const int Capacity = 4096;
        private const int MinimumSamples = 8;
        // Net displacement, in wobble rms, a short history must show before its drift is extrapolated.
        private const double DriftSignificance = 3.0;
        // Past this angle from the mean the tangent plane stops being a fair map, and the path is measured directly.
        private const double MaxTangentAngleRad = 0.5;
        private const double RadToArcsec = 180.0 / Math.PI * 3600.0;

        // Allocated on the first sample: every part instance carries one, and only a flying one ever fills it.
        private double[] times, xs, ys, zs, us, vs;
        private int[] window;
        private int next;
        private int count;

        public int Count => count;

        public void Clear()
        {
            next = 0;
            count = 0;
        }

        private double LatestTime => times[(next - 1 + Capacity) % Capacity];

        /// <summary>True when a sample taken at ut would be kept, so the caller can skip computing one.</summary>
        public bool Due(double ut) => count == 0 || ut < LatestTime || ut - LatestTime >= SampleIntervalSeconds;

        /// <summary>Records the boresight as a direction in the equatorial frame at universal time ut.</summary>
        public void Add(double ut, double x, double y, double z)
        {
            double norm = Math.Sqrt(x * x + y * y + z * z);
            if (!(norm > 0.0) || double.IsNaN(ut) || double.IsInfinity(ut)) return;
            if (count > 0)
            {
                // Time running backwards is a revert or a reload: the history is of another attitude.
                if (ut < LatestTime) Clear();
                else if (ut - LatestTime < SampleIntervalSeconds) return;
            }
            if (times == null)
            {
                times = new double[Capacity]; xs = new double[Capacity]; ys = new double[Capacity];
                zs = new double[Capacity]; us = new double[Capacity]; vs = new double[Capacity];
                window = new int[Capacity];
            }

            times[next] = ut;
            xs[next] = x / norm;
            ys[next] = y / norm;
            zs[next] = z / norm;
            next = (next + 1) % Capacity;
            if (count < Capacity) count++;
        }

        /// <summary>
        /// Drift and wobble over the window ending at endUt: a straight line fitted on the tangent plane,
        /// its slope in arcsec/s and the rms about it per axis in arcsec. A path too long for the plane
        /// is measured along its length instead, as pure drift. False when too little history covers the
        /// window, and the caller should then not claim a measurement.
        /// </summary>
        public bool TryEstimate(double endUt, double windowSeconds,
                                out double driftArcsecPerSecond, out double wobbleArcsecRms)
        {
            driftArcsecPerSecond = 0.0;
            wobbleArcsecRms = 0.0;
            if (count < MinimumSamples || double.IsNaN(endUt)) return false;

            double requested = Math.Max(MinimumWindowSeconds, double.IsNaN(windowSeconds) ? 0.0 : windowSeconds);
            double start = endUt - requested;

            // The ring indices inside [start, endUt], oldest first. Times never decrease along the ring.
            int n = 0;
            for (int k = count - 1; k >= 0; k--)
            {
                int i = (next - 1 - k + Capacity) % Capacity;
                double t = times[i];
                if (t < start) continue;
                if (t > endUt) break;
                window[n++] = i;
            }
            if (n < MinimumSamples) return false;
            double earliest = times[window[0]], latest = times[window[n - 1]];
            double span = latest - earliest;
            if (span < 0.5 * MinimumWindowSeconds) return false;

            double mx = 0.0, my = 0.0, mz = 0.0, mt = 0.0;
            for (int k = 0; k < n; k++)
            {
                int i = window[k];
                mx += xs[i]; my += ys[i]; mz += zs[i]; mt += times[i];
            }
            double mn = Math.Sqrt(mx * mx + my * my + mz * mz);
            mt /= n;

            // A sweep this wide has no useful tangent plane, and at these rates the drift is the whole story.
            bool compact = mn > 1e-9;
            if (compact)
            {
                mx /= mn; my /= mn; mz /= mn;
                for (int k = 0; k < n && compact; k++)
                {
                    int i = window[k];
                    double dot = xs[i] * mx + ys[i] * my + zs[i] * mz;
                    compact = dot > Math.Cos(MaxTangentAngleRad);
                }
            }
            if (!compact)
            {
                double path = 0.0;
                for (int k = 1; k < n; k++) path += AngleRad(window[k - 1], window[k]);
                driftArcsecPerSecond = path / span * RadToArcsec;
                return true;
            }

            // Tangent-plane basis about the mean direction: e1 = a x m for a helper axis a away from m.
            double ax = Math.Abs(mz) < 0.9 ? 0.0 : 1.0, az = Math.Abs(mz) < 0.9 ? 1.0 : 0.0;
            double e1x = -az * my, e1y = az * mx - ax * mz, e1z = ax * my;
            double e1n = Math.Sqrt(e1x * e1x + e1y * e1y + e1z * e1z);
            e1x /= e1n; e1y /= e1n; e1z /= e1n;
            double e2x = my * e1z - mz * e1y, e2y = mz * e1x - mx * e1z, e2z = mx * e1y - my * e1x;

            double stt = 0.0, sut = 0.0, svt = 0.0, su = 0.0, sv = 0.0;
            for (int k = 0; k < n; k++)
            {
                int i = window[k];
                double dot = xs[i] * mx + ys[i] * my + zs[i] * mz;
                double u = (xs[i] * e1x + ys[i] * e1y + zs[i] * e1z) / dot;
                double v = (xs[i] * e2x + ys[i] * e2y + zs[i] * e2z) / dot;
                double dt = times[i] - mt;
                us[k] = u; vs[k] = v;
                stt += dt * dt; sut += dt * u; svt += dt * v; su += u; sv += v;
            }

            double slopeU = stt > 0.0 ? sut / stt : 0.0;
            double slopeV = stt > 0.0 ? svt / stt : 0.0;
            double meanU = su / n, meanV = sv / n;

            double ss = 0.0;
            for (int k = 0; k < n; k++)
            {
                double dt = times[window[k]] - mt;
                double ru = us[k] - (meanU + slopeU * dt);
                double rv = vs[k] - (meanV + slopeV * dt);
                ss += ru * ru + rv * rv;
            }

            driftArcsecPerSecond = Math.Sqrt(slopeU * slopeU + slopeV * slopeV) * RadToArcsec;
            wobbleArcsecRms = Math.Sqrt(ss / (2.0 * n)) * RadToArcsec;

            // Past the history the drift is extrapolated over the rest of the exposure, which would also
            // multiply the slope a wobble alone leaves in a short fit. Only a drift that moved the
            // boresight clearly further than it wobbles is carried there.
            if (requested > 1.1 * span && driftArcsecPerSecond * span < DriftSignificance * wobbleArcsecRms)
                driftArcsecPerSecond = 0.0;
            return true;
        }

        // Angle between two stored directions, accurate at small angles where acos is not.
        private double AngleRad(int a, int b)
        {
            double cx = ys[a] * zs[b] - zs[a] * ys[b];
            double cy = zs[a] * xs[b] - xs[a] * zs[b];
            double cz = xs[a] * ys[b] - ys[a] * xs[b];
            double dot = xs[a] * xs[b] + ys[a] * ys[b] + zs[a] * zs[b];
            return Math.Atan2(Math.Sqrt(cx * cx + cy * cy + cz * cz), dot);
        }
    }
}
