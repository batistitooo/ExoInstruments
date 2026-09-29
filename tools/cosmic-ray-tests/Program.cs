using System;
using System.Globalization;
using ExoInstruments.Core;

// Every instrument on the roster, through the shipped cosmic-ray generator at every binning the camera
// offers, with the catalogue's own figures. Tracks used to be drawn in binned pixels, so a 4x4 frame
// put each strike across 16 times the silicon it crosses; these checks fail if that comes back on any
// instrument. The published comparisons (Miles et al. 2021) live in tools/spacecraft-tests section 10.
//
// Run from this directory with:
//   dotnet run -c Release -p:Core=../../ExoInstruments/Core

internal static class Program
{
    private static int failures;
    private static int checks;

    // Native pixels a side of the test region, divisible by every binning, so each binning sees the
    // same strikes from the same seed.
    private const int Region = 1200;
    private const int Strikes = 1000;

    private static void Main()
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;

        foreach (var spec in VisualTelescopeCatalog.All)
        {
            string name = $"{spec.Name} / {spec.CameraName}";
            if (!(spec.CosmicRayEventsPerMinutePerCm2 > 0.0))
            {
                Console.WriteLine($"{name}: no rate published, no strikes drawn");
                Console.WriteLine();
                continue;
            }

            bool angled = spec.CosmicRaySiliconThicknessMicrons > 0.0 && spec.CosmicRayAngularExponent > -1.0;
            bool additive = spec.CosmicRayElectronsPerEvent > 0.0;
            Console.WriteLine($"{name}: {(angled ? $"{spec.CosmicRaySiliconThicknessMicrons} um, n = {spec.CosmicRayAngularExponent}" : "fallback 2-13 px")}, "
                            + (additive ? $"{spec.CosmicRayElectronsPerEvent} e- per strike" : "saturating"));

            // A binned pixel is part of a strike's footprint when it holds 1% of the strike, whatever
            // the detector's noise.
            double threshold = 0.01 * (additive
                ? spec.CosmicRayElectronsPerEvent
                : CosmicRayTracks.SaturatingWellFraction * spec.FullWellElectrons);
            var touched = new double[5];
            var charge = new double[5];
            for (int bin = 1; bin <= 4; bin++)
            {
                int side = Region / bin;
                var frame = new float[side * side];
                Deposit(spec, frame, side, side, bin, Strikes, 1);
                double total = 0.0;
                int n = 0;
                foreach (float v in frame)
                {
                    total += v;
                    if (v > threshold) n++;
                }
                touched[bin] = n / (double)Strikes;
                charge[bin] = total / Strikes;
            }
            Console.WriteLine($"    binned pixels per strike {touched[1]:F2} / {touched[2]:F2} / {touched[3]:F2} / {touched[4]:F2}, "
                            + $"{charge[1]:F0} e- per strike, at 1x1 to 4x4");

            // Additive strikes are the same electrons summed differently, so only float rounding may
            // differ. A saturating strike lifts each native pixel from an even share of its binned
            // pixel, so the rare strike that lands on an earlier one may add slightly more.
            double spread = 0.0;
            for (int bin = 2; bin <= 4; bin++)
                spread = Math.Max(spread, Math.Abs(charge[bin] / charge[1] - 1.0));
            double tolerance = additive ? 1.0e-4 : 0.01;
            Check("charge per strike does not depend on binning", spread < tolerance, $"worst {spread:P3}");

            // The regression itself: a strike's footprint in binned pixels must shrink as the bins grow.
            // Drawn in binned pixels it stayed the same at every binning.
            Check("a 4x4 frame needs under half the pixels 1x1 does",
                  touched[4] < 0.5 * touched[1], $"{touched[4]:F2} against {touched[1]:F2}");

            // The real frame, whose native size need not divide by the binning: nothing may land outside it.
            bool inside = true;
            string detail = "";
            for (int bin = 1; bin <= 4 && inside; bin++)
            {
                int w = spec.NativeSensorWidthPx / bin, h = spec.NativeSensorHeightPx / bin;
                var frame = new float[w * h];
                try
                {
                    Deposit(spec, frame, w, h, bin, 2000, 2);
                }
                catch (IndexOutOfRangeException)
                {
                    inside = false;
                    detail = $"out of range at {bin}x{bin}";
                }
                if (inside) detail += $"{(bin > 1 ? ", " : "")}{w}x{h}";
            }
            Check("every strike lands inside the full frame", inside, detail);
            Console.WriteLine();
        }

        Console.WriteLine($"{checks - failures}/{checks} checks passed.");
        Environment.Exit(failures == 0 ? 0 : 1);
    }

    // The same call SolarSystemCameraTexture.ApplyCosmicRays makes.
    private static void Deposit(VisualTelescopeSpec spec, float[] frame, int w, int h, int bin, int strikes, ulong seed)
        => CosmicRayTracks.Deposit(frame, w, h, bin, strikes, new Pcg32(seed, Pcg32.StreamCosmicRays),
                                   spec.NativePixelSizeMeters * 1.0e6,
                                   spec.CosmicRaySiliconThicknessMicrons, spec.CosmicRayAngularExponent,
                                   spec.CosmicRayElectronsPerEvent, spec.FullWellElectrons);

    private static void Check(string what, bool ok, string detail)
    {
        checks++;
        if (!ok) failures++;
        Console.WriteLine($"  [{(ok ? "OK  " : "FAIL")}] {what}"
                        + (string.IsNullOrEmpty(detail) ? "" : $": {detail}"));
    }
}
