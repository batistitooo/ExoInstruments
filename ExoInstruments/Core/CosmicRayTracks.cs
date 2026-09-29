using System;

namespace ExoInstruments.Core
{
    /// <summary>
    /// Lays cosmic-ray events into a frame. Each event is traced on the NATIVE pixel grid and its
    /// charge summed into the binned pixels, so a strike covers the same silicon at every binning
    /// instead of growing with the binning factor.
    ///
    /// Where the detector's depth and angle distribution are published, a track projects
    /// T tan(theta) onto the pixels, with cos(theta) drawn from p(theta) ~ sin(theta) cos^n(theta)
    /// (Miles et al. 2021, ApJ 918, 86, Eq. 9). Elsewhere it keeps a uniform 2 to 13 native pixels.
    ///
    /// Pure C#, no Unity dependency.
    /// </summary>
    public static class CosmicRayTracks
    {
        /// <summary>Track length bounds, in native pixels, for a detector with no published depth.</summary>
        public const int FallbackMinTrackPx = 2;
        public const int FallbackMaxTrackPx = 13;

        /// <summary>
        /// Charge a track leaves in each native pixel it crosses when no per-event charge is published,
        /// as a fraction of the native full well: just short of saturation, so a strike stays
        /// distinguishable from a blown pixel.
        /// </summary>
        public const double SaturatingWellFraction = 0.85;

        /// <summary>Spacing of the charge samples along a track, native pixels.</summary>
        public const double StepNativePx = 0.25;

        /// <summary>Gaussian charge diffusion applied to each sample, native pixels.</summary>
        public const double DiffusionSigmaNativePx = 0.5;

        /// <summary>
        /// Deposits <paramref name="events"/> strikes into a binned frame of electrons, in place.
        /// A positive <paramref name="electronsPerEvent"/> is the median event's charge, added and
        /// capped at the binned well; zero lifts each crossed native pixel to the saturating level.
        /// NaN depth or exponent selects the fallback lengths.
        /// </summary>
        public static void Deposit(float[] raw, int width, int height, int binning, int events, Random rng,
                                   double pixelPitchMicrons, double depthMicrons, double angularExponent,
                                   double electronsPerEvent, double nativeFullWellElectrons)
        {
            if (events <= 0) return;
            int b = Math.Max(1, binning);
            int spanX = width * b, spanY = height * b;
            float ceiling = (float)(nativeFullWellElectrons * b * b);
            bool angled = depthMicrons > 0.0 && pixelPitchMicrons > 0.0 && angularExponent > -1.0;
            bool additive = electronsPerEvent > 0.0;

            double inverseExponent = angled ? 1.0 / (angularExponent + 1.0) : 0.0;
            double depthPx = angled ? depthMicrons / pixelPitchMicrons : 0.0;
            // The published charge is a median, so path length is scaled to the median event's.
            double medianCos = angled ? Math.Pow(0.5, inverseExponent) : 1.0;
            // Nothing past the frame diagonal can land in the frame.
            double reach = Math.Sqrt((double)spanX * spanX + (double)spanY * spanY) + 4.0 * DiffusionSigmaNativePx;

            var wx = new double[5];
            var wy = new double[5];

            for (int e = 0; e < events; e++)
            {
                double x0 = rng.NextDouble() * spanX;
                double y0 = rng.NextDouble() * spanY;
                double phi = rng.NextDouble() * 2.0 * Math.PI;

                double length, pathScale = 1.0;
                if (angled)
                {
                    // 1 - U lies in (0, 1], so cos(theta) never reaches zero.
                    double cosTheta = Math.Pow(1.0 - rng.NextDouble(), inverseExponent);
                    length = depthPx * Math.Sqrt(Math.Max(0.0, 1.0 - cosTheta * cosTheta)) / cosTheta;
                    pathScale = medianCos / cosTheta;
                }
                else
                {
                    length = FallbackMinTrackPx + rng.Next(FallbackMaxTrackPx - FallbackMinTrackPx + 1);
                }

                int steps = Math.Max(1, (int)Math.Ceiling(length / StepNativePx));
                int walk = length > reach ? (int)Math.Ceiling(reach / StepNativePx) : steps;
                double dx = Math.Cos(phi) * length / steps;
                double dy = Math.Sin(phi) * length / steps;

                if (additive)
                {
                    double perStep = electronsPerEvent * pathScale / steps;
                    for (int s = 0; s < walk; s++)
                        DepositDiffused(raw, width, spanX, spanY, b, x0 + (s + 0.5) * dx, y0 + (s + 0.5) * dy,
                                        perStep, ceiling, wx, wy);
                }
                else
                {
                    DepositSaturating(raw, width, spanX, spanY, b, x0, y0, dx, dy, walk,
                                      SaturatingWellFraction * nativeFullWellElectrons, ceiling);
                }
            }
        }

        // One charge sample, spread over the 5x5 native pixels around it and summed into binned pixels.
        private static void DepositDiffused(float[] raw, int width, int spanX, int spanY, int b,
                                            double px, double py, double charge, float ceiling,
                                            double[] wx, double[] wy)
        {
            int ix = (int)Math.Floor(px), iy = (int)Math.Floor(py);
            if (ix < -2 || iy < -2 || ix > spanX + 1 || iy > spanY + 1) return;
            DiffusionWeights(px - ix, wx);
            DiffusionWeights(py - iy, wy);

            for (int a = 0; a < 5; a++)
            {
                int cy = iy - 2 + a;
                if (cy < 0 || cy >= spanY) continue;
                int row = (cy / b) * width;
                double rowCharge = charge * wy[a];
                for (int c = 0; c < 5; c++)
                {
                    int cx = ix - 2 + c;
                    if (cx < 0 || cx >= spanX) continue;
                    int i = row + cx / b;
                    raw[i] = Math.Min(raw[i] + (float)(rowCharge * wx[c]), ceiling);
                }
            }
        }

        // Fractions of a unit Gaussian landing in the five cells around a point at offset f in [0, 1)
        // of the middle one, renormalised so the sample's charge is kept whole.
        private static void DiffusionWeights(double f, double[] w)
        {
            double scale = 1.0 / (DiffusionSigmaNativePx * Math.Sqrt(2.0));
            double previous = Erf((-2.0 - f) * scale);
            double first = previous;
            for (int k = 0; k < 5; k++)
            {
                double next = Erf((k - 1.0 - f) * scale);
                w[k] = next - previous;
                previous = next;
            }
            double total = previous - first;
            for (int k = 0; k < 5; k++) w[k] /= total;
        }

        // Lifts each native pixel the track crosses to the saturating level. A binned pixel only knows its
        // total, so each crossed native pixel is taken to hold an even share of it before the strike.
        // A straight track crosses each binned pixel in one run, so a run is lifted at once.
        private static void DepositSaturating(float[] raw, int width, int spanX, int spanY, int b,
                                              double x0, double y0, double dx, double dy, int walk,
                                              double level, float ceiling)
        {
            double share = 1.0 / ((double)b * b);
            int lastX = int.MinValue, lastY = int.MinValue;
            int bin = -1, crossed = 0;
            for (int s = 0; s < walk; s++)
            {
                int cx = (int)Math.Floor(x0 + (s + 0.5) * dx);
                int cy = (int)Math.Floor(y0 + (s + 0.5) * dy);
                if (cx == lastX && cy == lastY) continue;
                lastX = cx; lastY = cy;
                int i = cx < 0 || cy < 0 || cx >= spanX || cy >= spanY ? -1 : (cy / b) * width + cx / b;
                if (i == bin) { crossed++; continue; }
                Lift(raw, bin, crossed, level, share, ceiling);
                bin = i;
                crossed = 1;
            }
            Lift(raw, bin, crossed, level, share, ceiling);
        }

        private static void Lift(float[] raw, int i, int crossed, double level, double share, float ceiling)
        {
            if (i < 0) return;
            double lift = level - raw[i] * share;
            if (lift > 0.0) raw[i] = (float)Math.Min(raw[i] + crossed * lift, ceiling);
        }

        // Abramowitz & Stegun (1964) Eq. 7.1.26, to about 1.2e-7; the target framework has no Math.Erf.
        private static double Erf(double x)
        {
            const double a1 = 0.254829592, a2 = -0.284496736, a3 = 1.421413741;
            const double a4 = -1.453152027, a5 = 1.061405429, p = 0.3275911;

            double ax = Math.Abs(x);
            double t = 1.0 / (1.0 + p * ax);
            double y = 1.0 - (((((a5 * t + a4) * t) + a3) * t + a2) * t + a1) * t * Math.Exp(-ax * ax);
            return x < 0.0 ? -y : y;
        }
    }
}
