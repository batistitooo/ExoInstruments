using System;
using System.Threading.Tasks;

namespace ExoInstruments.Core
{
    /// <summary>
    /// Convolution of a full sensor frame with an arbitrary 2D kernel, via the overlap-add
    /// method over FFT tiles.
    ///
    /// Why this exists rather than a direct convolution loop: a real point-spread function
    /// (see OpticalPsf) is radially symmetric but NOT separable, so it cannot be applied as a
    /// horizontal pass followed by a vertical one the way a box or Gaussian kernel can. Applied
    /// directly, an instrument PSF a few tens of pixels across costs O(W*H*K^2), of order
    /// 10^10 operations on a multi-megapixel frame, i.e. minutes per exposure. Transforming
    /// tiles instead makes it O(W*H*log N), which keeps a capture in the second range while
    /// computing exactly the same result: overlap-add is an exact restructuring of linear
    /// convolution, not an approximation of it.
    ///
    /// Outside the frame the image is treated as zero rather than edge-clamped. That is the
    /// physically right choice here: beyond the sensor there is sky, and in these frames the sky
    /// is black. Edge-clamping would smear the border pixel outwards and invent flux that the
    /// detector never collected.
    ///
    /// Pure C# with no Unity dependency, like the rest of Core.
    /// </summary>
    public static class FourierConvolution
    {
        // Smallest transform this will use; below it the per-tile overhead dominates.
        private const int MinTransformSize = 64;
        // Largest transform this will use, bounding the per-tile working set.
        private const int MaxTransformSize = 1024;

        /// <summary>
        /// Convolves image (row-major, width*height) in place with a square kernel of
        /// half-width kernelRadius, i.e. (2*kernelRadius+1)^2 taps, centred on each pixel.
        /// The kernel is used exactly as supplied; normalise it beforehand if flux is to be
        /// conserved (OpticalPsf.BuildKernel already does).
        /// </summary>
        public static void Convolve(float[] image, int width, int height, float[] kernel, int kernelRadius)
        {
            if (image == null || kernel == null || kernelRadius < 1) return;
            int k = 2 * kernelRadius + 1;
            if (kernel.Length != k * k) return;
            if (width <= 0 || height <= 0 || image.Length != width * height) return;

            int n = TransformSizeFor(k);
            int tile = n - k + 1;               // usable input span per tile
            if (tile < 1) return;

            // Kernel transform, computed once and reused by every tile.
            var kernelRe = new double[n * n];
            var kernelIm = new double[n * n];
            for (int y = 0; y < k; y++)
                for (int x = 0; x < k; x++)
                    kernelRe[y * n + x] = kernel[y * k + x];
            Transform2D(kernelRe, kernelIm, n, false);

            // The ACCUMULATOR stays double as well: a frame's tiles are summed into it, and the
            // whole point of the change is that a faint background must survive being added to
            // beside a bright star.
            var accum = new double[width * height];
            var re = new double[n * n];
            var im = new double[n * n];

            for (int tileY = 0; tileY < height; tileY += tile)
            {
                for (int tileX = 0; tileX < width; tileX += tile)
                {
                    Array.Clear(re, 0, re.Length);
                    Array.Clear(im, 0, im.Length);

                    int spanY = Math.Min(tile, height - tileY);
                    int spanX = Math.Min(tile, width - tileX);
                    bool anySignal = false;
                    for (int y = 0; y < spanY; y++)
                    {
                        int src = (tileY + y) * width + tileX;
                        int dst = y * n;
                        for (int x = 0; x < spanX; x++)
                        {
                            float v = image[src + x];
                            re[dst + x] = v;
                            if (v != 0f) anySignal = true;
                        }
                    }

                    // A TILE WITH NOTHING IN IT CONTRIBUTES NOTHING, exactly. Convolution is
                    // linear, so an all-zero input transforms to zero, multiplies to zero and
                    // comes back zero, and adding that to the accumulator leaves every bit of it
                    // as it was. This is a skipped no-op, not a dropped term.
                    //
                    // It is worth testing for because the signal plane at this point is SPARSE by
                    // construction: the sky has not been added yet (it is uniform, and a uniform
                    // field through a unit-sum kernel is unchanged, so it goes in afterwards), the
                    // stars are points, and a deep-sky target occupies the part of the frame it
                    // subtends. A galaxy portrait on a wide field, or any frame where the rendered
                    // scene came back empty, leaves whole tiles at zero.
                    if (!anySignal) continue;

                    Transform2D(re, im, n, false);

                    // Pointwise complex product with the kernel spectrum.
                    for (int i = 0; i < re.Length; i++)
                    {
                        double ar = re[i], ai = im[i], br = kernelRe[i], bi = kernelIm[i];
                        re[i] = ar * br - ai * bi;
                        im[i] = ar * bi + ai * br;
                    }

                    Transform2D(re, im, n, true);

                    // Overlap-add: this tile's full linear-convolution support is
                    // (span + k - 1) wide and sits shifted back by the kernel's half-width,
                    // so neighbouring tiles' tails land on the same output pixels and sum.
                    int outSpanY = Math.Min(spanY + k - 1, n);
                    int outSpanX = Math.Min(spanX + k - 1, n);
                    for (int y = 0; y < outSpanY; y++)
                    {
                        int oy = tileY + y - kernelRadius;
                        if (oy < 0 || oy >= height) continue;
                        int rowIn = y * n;
                        int rowOut = oy * width;
                        for (int x = 0; x < outSpanX; x++)
                        {
                            int ox = tileX + x - kernelRadius;
                            if (ox < 0 || ox >= width) continue;
                            accum[rowOut + ox] += re[rowIn + x];
                        }
                    }
                }
            }

            for (int i = 0; i < image.Length; i++) image[i] = (float)accum[i];
        }

        /// <summary>
        /// A wide radially symmetric PSF, prepared once as the spectrum of a kernel that spans the
        /// WHOLE frame, so a convolution with it costs one transform pair and truncates nothing.
        ///
        /// WHY THIS EXISTS ALONGSIDE Convolve. A tiled kernel has to stop somewhere, and where it
        /// stops the profile drops to zero in one pixel. Renormalising afterwards conserves the
        /// flux but not the surface brightness, so around a bright source the boundary is a visible
        /// edge in the shape of the kernel's support. For a compact PSF that edge sits where the
        /// profile is already 1e-6 of its peak and nothing shows. Fried's long-exposure atmospheric
        /// PSF is the opposite case: its wings fall only as theta^(-11/3), so at any radius a tile
        /// can afford the profile is still percent-level, and the edge is plainly visible.
        ///
        /// WHY IT IS EXACT AND NOT MERELY BIGGER. The grid is padded to at least 2N-1 on each axis
        /// and the kernel is laid out over lags -N/2 to N/2-1 with negative lags wrapped to the top
        /// of the array, which is the standard ordering that makes a circular convolution agree
        /// with a linear one. Two pixels of an N-wide frame are never more than N-1 apart, so every
        /// lag that can occur inside the frame is present in the kernel at its true value and no
        /// wrap-around can reach the frame. The profile IS truncated, at a lag no pair of sensor
        /// pixels can realise. Light at larger offsets left the sensor, which is the same thing the
        /// zero-padding in Convolve above already assumes.
        ///
        /// Sampling the transfer function straight onto the grid instead would be cheaper by one
        /// transform, and is wrong for the same reason in reverse: it yields the ALIASED kernel,
        /// sum over m of PSF(lag + mN), which re-injects wing flux that should have left the sensor
        /// on the far side. Measured on ZIMPOL's halo that reaches 3.5e-2 of the profile at 500 px.
        ///
        /// The kernel is used exactly as supplied and never renormalised, so the caller's profile
        /// must already be in fractions of the source's total flux (see
        /// OpticalPsf.AtmosphericPerPixelScale). Flux beyond the frame is then genuinely lost,
        /// which is what a finite sensor does.
        /// </summary>
        public sealed class RadialKernelSpectrum
        {
            private readonly float[] _re;
            private readonly float[] _im;

            /// <summary>Padded grid dimensions.</summary>
            public int Nx { get; }
            public int Ny { get; }

            /// <summary>Fraction of the source's flux the grid holds; the remainder falls at lags no two sensor pixels can span.</summary>
            public double EnclosedFraction { get; }

            /// <summary>Side of the pixel blocks the spectrum works on; 1 is the frame itself. See BuildBlocked.</summary>
            public int Block { get; private set; } = 1;

            private RadialKernelSpectrum(float[] re, float[] im, int nx, int ny, double enclosed)
            {
                _re = re; _im = im; Nx = nx; Ny = ny; EnclosedFraction = enclosed;
            }

            /// <summary>
            /// As Build, and when the frame is too large to pad, on blocks of up to maxBlock pixels a side: the
            /// frame is summed into them, convolved, and spread back bilinearly between block centres. Only for a
            /// profile wide against the block, which loses nothing to it.
            /// </summary>
            public static RadialKernelSpectrum BuildBlocked(int width, int height,
                                                            Func<double, double> profileAtPixelRadius,
                                                            long maxTransformCells, int maxBlock)
            {
                if (profileAtPixelRadius == null) return null;
                for (int f = 1; f <= Math.Max(1, maxBlock); f++)
                {
                    int block = f;
                    double area = (double)f * f;
                    RadialKernelSpectrum spectrum = Build((width + f - 1) / f, (height + f - 1) / f,
                        r => area * profileAtPixelRadius(r * block), maxTransformCells);
                    if (spectrum == null) continue;
                    spectrum.Block = f;
                    return spectrum;
                }
                return null;
            }

            /// <summary>
            /// Prepares the spectrum, or returns null when the padded grid would exceed maxTransformCells so a
            /// caller can fall back and say so.
            /// </summary>
            public static RadialKernelSpectrum Build(int width, int height,
                                                     Func<double, double> profileAtPixelRadius,
                                                     long maxTransformCells)
            {
                if (profileAtPixelRadius == null || width <= 0 || height <= 0) return null;
                int nx = NextPowerOfTwoAtLeast(2 * width - 1);
                int ny = NextPowerOfTwoAtLeast(2 * height - 1);
                if (nx <= 0 || ny <= 0 || (long)nx * ny > maxTransformCells) return null;

                var re = new double[nx * ny];
                var im = new double[nx * ny];

                double sum = 0.0;
                for (int dy = -ny / 2; dy < ny / 2; dy++)
                {
                    int row = ((dy + ny) % ny) * nx;
                    double dy2 = (double)dy * dy;
                    for (int dx = -nx / 2; dx < nx / 2; dx++)
                    {
                        double v = profileAtPixelRadius(Math.Sqrt(dx * (double)dx + dy2));
                        re[row + (dx + nx) % nx] = v;
                        sum += v;
                    }
                }

                Transform2D(re, im, nx, ny, false);

                // Kept single: the kernel's own spectrum spans no great range, and at 2048x2048 a
                // double copy would be 67 MB held for the life of the cache rather than 33.
                var reF = new float[re.Length];
                var imF = new float[im.Length];
                for (int i = 0; i < re.Length; i++) { reF[i] = (float)re[i]; imF[i] = (float)im[i]; }
                return new RadialKernelSpectrum(reF, imF, nx, ny, sum);
            }

            /// <summary>Convolves the frame in place. width and height must match what Build was given.</summary>
            public void Apply(float[] image, int width, int height)
            {
                if (image == null || image.Length != width * height) return;
                if (Block > 1) ApplyBlocked(image, width, height);
                else ApplyFull(image, width, height);
            }

            private void ApplyFull(float[] image, int width, int height)
            {
                if (NextPowerOfTwoAtLeast(2 * width - 1) != Nx || NextPowerOfTwoAtLeast(2 * height - 1) != Ny) return;

                var re = new double[Nx * Ny];
                var im = new double[Nx * Ny];
                for (int y = 0; y < height; y++)
                    for (int x = 0; x < width; x++) re[y * Nx + x] = image[y * width + x];

                Transform2D(re, im, Nx, Ny, false);
                for (int i = 0; i < re.Length; i++)
                {
                    double ar = re[i], ai = im[i], br = _re[i], bi = _im[i];
                    re[i] = ar * br - ai * bi;
                    im[i] = ar * bi + ai * br;
                }
                Transform2D(re, im, Nx, Ny, true);

                for (int y = 0; y < height; y++)
                    for (int x = 0; x < width; x++) image[y * width + x] = (float)re[y * Nx + x];
            }

            private void ApplyBlocked(float[] image, int width, int height)
            {
                int f = Block, cw = (width + f - 1) / f, ch = (height + f - 1) / f;
                var coarse = new float[cw * ch];
                for (int y = 0; y < height; y++)
                {
                    int row = (y / f) * cw;
                    for (int x = 0; x < width; x++) coarse[row + x / f] += image[y * width + x];
                }

                ApplyFull(coarse, cw, ch);

                double share = 1.0 / ((double)f * f);
                for (int y = 0; y < height; y++)
                {
                    double cy = (y + 0.5) / f - 0.5;
                    int y0 = (int)Math.Floor(cy);
                    double ty = cy - y0;
                    int ya = Math.Max(0, Math.Min(ch - 1, y0)), yb = Math.Max(0, Math.Min(ch - 1, y0 + 1));
                    for (int x = 0; x < width; x++)
                    {
                        double cx = (x + 0.5) / f - 0.5;
                        int x0 = (int)Math.Floor(cx);
                        double tx = cx - x0;
                        int xa = Math.Max(0, Math.Min(cw - 1, x0)), xb = Math.Max(0, Math.Min(cw - 1, x0 + 1));
                        double top = coarse[ya * cw + xa] * (1.0 - tx) + coarse[ya * cw + xb] * tx;
                        double bottom = coarse[yb * cw + xa] * (1.0 - tx) + coarse[yb * cw + xb] * tx;
                        image[y * width + x] = (float)(share * (top * (1.0 - ty) + bottom * ty));
                    }
                }
            }
        }

        /// <summary>
        /// Convolves the frame in place with a unit-sum isotropic Gaussian of any width, as one pass
        /// along the rows and one along the columns. For a blur wider than a tiled kernel can hold:
        /// cutting it there and renormalising turns it into a flat square.
        /// Light carried past the frame edge is lost, as on a real sensor.
        /// </summary>
        public static void ConvolveGaussian(float[] image, int width, int height, double sigmaPx)
        {
            if (image == null || width <= 0 || height <= 0 || image.Length != width * height) return;
            if (!(sigmaPx > 0.0) || double.IsInfinity(sigmaPx)) return;
            GaussianPass(image, width, height, sigmaPx, alongRows: true);
            GaussianPass(image, width, height, sigmaPx, alongRows: false);
        }

        private static void GaussianPass(float[] image, int width, int height, double sigma, bool alongRows)
        {
            int length = alongRows ? width : height;
            int lines = alongRows ? height : width;
            int n = NextPowerOfTwoAtLeast(2 * length - 1);
            if (n <= 0) return;
            Twiddles twiddles = TwiddlesFor(n);

            // Lags past the line cannot join two of its samples, so +-(length-1) is exact. The norm is
            // the sum over the whole lattice, so what spreads past the edge is not put back.
            var kRe = new double[n];
            var kIm = new double[n];
            double norm = LatticeGaussianSum(sigma);
            for (int d = -(length - 1); d <= length - 1; d++)
                kRe[(d + n) % n] = Math.Exp(-0.5 * (double)d * d / (sigma * sigma)) / norm;
            Transform1D(kRe, kIm, n, false, twiddles, 0);

            Action<int, LineBuffers> pass = (line, buffers) =>
            {
                double[] re = buffers.Re, im = buffers.Im;
                Array.Clear(re, 0, n);
                Array.Clear(im, 0, n);
                for (int i = 0; i < length; i++)
                    re[i] = alongRows ? image[line * width + i] : image[i * width + line];

                Transform1D(re, im, n, false, twiddles, 0);
                for (int i = 0; i < n; i++)
                {
                    double ar = re[i], ai = im[i];
                    re[i] = ar * kRe[i] - ai * kIm[i];
                    im[i] = ar * kIm[i] + ai * kRe[i];
                }
                Transform1D(re, im, n, true, twiddles, 0);

                for (int i = 0; i < length; i++)
                {
                    if (alongRows) image[line * width + i] = (float)re[i];
                    else image[i * width + line] = (float)re[i];
                }
            };

            // Lines are independent, so the result does not depend on the worker count.
            if (ParallelWork.Worthwhile((long)n * lines))
            {
                Parallel.For(0, lines, ParallelWork.Options,
                    () => new LineBuffers(n),
                    (line, state, buffers) => { pass(line, buffers); return buffers; },
                    buffers => { });
                return;
            }

            var single = new LineBuffers(n);
            for (int line = 0; line < lines; line++) pass(line, single);
        }

        // Sum of exp(-k^2 / 2 sigma^2) over every integer k. Past sigma = 1 the closed form is exact to 1e-8.
        private static double LatticeGaussianSum(double sigma)
        {
            if (sigma >= 1.0) return sigma * Math.Sqrt(2.0 * Math.PI);
            double sum = 1.0;
            for (int k = 1; k <= 40; k++) sum += 2.0 * Math.Exp(-0.5 * (double)k * k / (sigma * sigma));
            return sum;
        }

        private static int NextPowerOfTwoAtLeast(int value)
        {
            int n = 1;
            while (n < value)
            {
                n <<= 1;
                if (n <= 0) return 0;   // overflowed
            }
            return n;
        }

        /// <summary>
        /// Transform size for a given kernel width: a power of two large enough that each tile carries a useful
        /// span of real pixels, within the bounds above.
        /// </summary>
        /// <summary>
        /// Linear convolution of two square kernels, returning the central (2*rOut+1)^2 of the
        /// result. Both inputs are (2r+1)^2, row-major, centre at the middle.
        ///
        /// WHY THIS EXISTS SEPARATELY FROM Convolve ABOVE. That one convolves a FRAME with a
        /// kernel and tiles the frame. This one convolves two KERNELS, which is what OpticalPsf
        /// does when it composes the terms of a PSF, and the two are different problems: there is
        /// no frame to tile, both operands are of comparable size, and the answer wanted is only
        /// the middle of the support.
        ///
        /// It matters because the direct sum is O(ra^2 * rb^2) and both radii grew. A ground
        /// instrument's kernel is the 257x257 diffraction grid convolved with a 183x183
        /// atmospheric profile: 2.2 billion multiply-adds per sub-band, twelve sub-bands per
        /// capture. Through the transform it is three 512x512 transforms, about seven million
        /// operations, and the answer agrees to the last few bits of double precision.
        ///
        /// Returns null when the padded transform would exceed MaxTransformSize, so the caller
        /// keeps the direct sum for the cases where it is both cheap and exact.
        /// </summary>
        public static double[] ConvolveKernels(double[] a, int ra, double[] b, int rb, int rOut)
        {
            if (a == null || b == null || ra < 0 || rb < 0 || rOut < 0) return null;
            int sizeA = 2 * ra + 1, sizeB = 2 * rb + 1, sizeOut = 2 * rOut + 1;
            if (a.Length != sizeA * sizeA || b.Length != sizeB * sizeB) return null;

            // Linear, not circular: the padded transform must hold the whole support, or the
            // tails wrap round and land back on the middle of the answer.
            int needed = sizeA + sizeB - 1;
            int n = MinTransformSize;
            while (n < needed) n <<= 1;
            if (n > MaxTransformSize) return null;

            var re = new double[n * n];
            var im = new double[n * n];
            for (int y = 0; y < sizeA; y++)
                for (int x = 0; x < sizeA; x++) re[y * n + x] = a[y * sizeA + x];
            Transform2D(re, im, n, false);

            var kre = new double[n * n];
            var kim = new double[n * n];
            for (int y = 0; y < sizeB; y++)
                for (int x = 0; x < sizeB; x++) kre[y * n + x] = b[y * sizeB + x];
            Transform2D(kre, kim, n, false);

            for (int i = 0; i < re.Length; i++)
            {
                double ar = re[i], ai = im[i], br = kre[i], bi = kim[i];
                re[i] = ar * br - ai * bi;
                im[i] = ar * bi + ai * br;
            }
            Transform2D(re, im, n, true);

            // The full support is (needed x needed) with its centre at (ra + rb, ra + rb),
            // because each input was laid down with its own centre at its own (r, r).
            var result = new double[sizeOut * sizeOut];
            int centre = ra + rb;
            for (int dy = -rOut; dy <= rOut; dy++)
            {
                int sy = centre + dy;
                if (sy < 0 || sy >= needed) continue;
                for (int dx = -rOut; dx <= rOut; dx++)
                {
                    int sx = centre + dx;
                    if (sx < 0 || sx >= needed) continue;
                    result[(dy + rOut) * sizeOut + dx + rOut] = re[sy * n + sx];
                }
            }
            return result;
        }

        private static int TransformSizeFor(int kernelWidth)
        {
            int target = Math.Max(MinTransformSize, 4 * kernelWidth);
            int n = MinTransformSize;
            while (n < target && n < MaxTransformSize) n <<= 1;
            // A transform must still be wider than the kernel or no input span fits.
            while (n <= kernelWidth) n <<= 1;
            return n;
        }

        // Separable 2D transform: every row, then every column. n must be a power of two.
        private static void Transform2D(double[] re, double[] im, int n, bool inverse)
            => Transform2D(re, im, n, n, inverse);

        // The rectangular form. nx and ny must each be a power of two. SPREAD ACROSS CORES, AND EXACTLY. A
        // separable transform is a set of INDEPENDENT one-dimensional transforms: no row's result depends on
        // another row's, and once the row pass is finished, no column's depends on another column's. Nothing is
        // accumulated across workers, so each output cell is produced by the same sequence of operations on the
        // same inputs whichever worker ran it, and the result does not depend on the thread count. That is the
        // condition ParallelWork sets out, and this is the easiest place in the pipeline to meet it.
        private static void Transform2D(double[] re, double[] im, int nx, int ny, bool inverse)
        {
            Twiddles rowTwiddles = TwiddlesFor(nx);
            Twiddles columnTwiddles = nx == ny ? rowTwiddles : TwiddlesFor(ny);
            int scratch = Math.Max(nx, ny * ColumnBlock);
            int blocks = (nx + ColumnBlock - 1) / ColumnBlock;

            // Cells transformed, as a stand-in for the work: each pass is one transform per line
            // and each transform is O(length log length).
            bool parallel = ParallelWork.Worthwhile((long)nx * ny);

            if (parallel)
            {
                Parallel.For(0, ny, ParallelWork.Options,
                    () => new LineBuffers(scratch),
                    (y, state, buffers) => { TransformRow(re, im, nx, y, inverse, rowTwiddles, buffers); return buffers; },
                    buffers => { });
                Parallel.For(0, blocks, ParallelWork.Options,
                    () => new LineBuffers(scratch),
                    (b, state, buffers) =>
                    {
                        int x0 = b * ColumnBlock;
                        TransformColumns(re, im, nx, ny, x0, Math.Min(ColumnBlock, nx - x0),
                                         inverse, columnTwiddles, buffers);
                        return buffers;
                    },
                    buffers => { });
                return;
            }

            var single = new LineBuffers(scratch);
            for (int y = 0; y < ny; y++) TransformRow(re, im, nx, y, inverse, rowTwiddles, single);
            for (int x0 = 0; x0 < nx; x0 += ColumnBlock)
                TransformColumns(re, im, nx, ny, x0, Math.Min(ColumnBlock, nx - x0),
                                 inverse, columnTwiddles, single);
        }

        // Columns taken at a time in the column pass: eight doubles, which is one 64-byte cache line. WHY IT
        // MATTERS AND WHAT IT DOES NOT CHANGE. Each column is still its own independent transform over the same
        // values, so every output is bit for bit what it was; only the order the cells are FETCHED in changes.
        // A column of a row-major grid is strided, so reading one column pulls a whole cache line per element
        // and uses one of its eight doubles; the other seven belong to the seven neighbouring columns, which
        // were then read again, one line each, when their turn came. Gathering the eight together spends one
        // fetch where the plain loop spent eight. On a 1024x1024 tile the grid is 8 MB per plane and nothing of
        // it stays in cache between columns, which is why the column pass, doing exactly the same arithmetic as
        // the row pass, cost several times as much.
        private const int ColumnBlock = 8;

        // One worker's line buffers, so the row and column passes allocate once per worker rather than once per
        // line.
        private sealed class LineBuffers
        {
            internal readonly double[] Re;
            internal readonly double[] Im;
            internal LineBuffers(int length) { Re = new double[length]; Im = new double[length]; }
        }

        private static void TransformRow(double[] re, double[] im, int nx, int y,
                                         bool inverse, Twiddles twiddles, LineBuffers buffers)
        {
            int row = y * nx;
            Array.Copy(re, row, buffers.Re, 0, nx);
            Array.Copy(im, row, buffers.Im, 0, nx);
            Transform1D(buffers.Re, buffers.Im, nx, inverse, twiddles, 0);
            Array.Copy(buffers.Re, 0, re, row, nx);
            Array.Copy(buffers.Im, 0, im, row, nx);
        }

        private static void TransformColumns(double[] re, double[] im, int nx, int ny,
                                             int x0, int count,
                                             bool inverse, Twiddles twiddles, LineBuffers buffers)
        {
            if (count <= 0) return;
            double[] lineRe = buffers.Re, lineIm = buffers.Im;

            for (int y = 0; y < ny; y++)
            {
                int row = y * nx + x0;
                for (int c = 0; c < count; c++)
                {
                    lineRe[c * ny + y] = re[row + c];
                    lineIm[c * ny + y] = im[row + c];
                }
            }

            for (int c = 0; c < count; c++)
                Transform1D(lineRe, lineIm, ny, inverse, twiddles, c * ny);

            for (int y = 0; y < ny; y++)
            {
                int row = y * nx + x0;
                for (int c = 0; c < count; c++)
                {
                    re[row + c] = lineRe[c * ny + y];
                    im[row + c] = lineIm[c * ny + y];
                }
            }
        }

        // The roots of unity a transform of length N steps through, and its bit-reversal permutation, computed
        // once per length and shared by every transform of that length. A TABLE IS MORE ACCURATE THAN THE
        // RECURRENCE IT REPLACES, not merely faster. The previous form advanced the twiddle factor by repeated
        // complex multiplication, w_(j+1) = w_j * w, which is the textbook implementation and also the textbook
        // example of error accumulation: the relative error grows as the square root of the number of steps, so
        // the last butterflies of a 1024-point stage carry roughly thirty times the rounding error of the
        // first. Each entry here is evaluated directly from its own angle, so every one is correct to a
        // rounding, and the transform's error stops depending on how far into the stage a butterfly sits. It is
        // also faster, because the recurrence serialises the inner loop behind a chain of dependent
        // multiplications. One table serves both directions: the inverse transform's twiddle is the forward
        // one's conjugate, so only the sign of the imaginary part changes.
        private sealed class Twiddles
        {
            internal readonly double[] Cos;      // cos(2 pi m / N), m in [0, N/2)
            internal readonly double[] Sin;      // sin(2 pi m / N)
            internal readonly int[] Reversed;    // bit-reversal permutation of [0, N)

            internal Twiddles(int n)
            {
                int half = Math.Max(1, n / 2);
                Cos = new double[half];
                Sin = new double[half];
                for (int m = 0; m < half; m++)
                {
                    double angle = 2.0 * Math.PI * m / n;
                    Cos[m] = Math.Cos(angle);
                    Sin[m] = Math.Sin(angle);
                }

                Reversed = new int[n];
                int bits = 0;
                while ((1 << bits) < n) bits++;
                for (int i = 0; i < n; i++)
                {
                    int r = 0;
                    for (int b = 0; b < bits; b++) if ((i & (1 << b)) != 0) r |= 1 << (bits - 1 - b);
                    Reversed[i] = r;
                }
            }
        }

        // Tables by length. A capture uses at most a handful of lengths and reuses each of them for every line
        // of every tile, so they are built once and held. The tiles ask for at most 2048 entries; ConvolveGaussian
        // asks for twice the longest frame side, a few hundred kilobytes at most.
        private static readonly System.Collections.Generic.Dictionary<int, Twiddles> twiddleTables
            = new System.Collections.Generic.Dictionary<int, Twiddles>();

        private static Twiddles TwiddlesFor(int n)
        {
            lock (twiddleTables)
            {
                if (!twiddleTables.TryGetValue(n, out Twiddles table))
                {
                    table = new Twiddles(n);
                    twiddleTables[n] = table;
                }
                return table;
            }
        }

        // In-place iterative radix-2 Cooley-Tukey FFT over n entries starting at offset. n must be a power of
        // two. The inverse pass carries the 1/n normalisation.
        private static void Transform1D(double[] re, double[] im, int n, bool inverse, Twiddles twiddles, int offset)
        {
            int[] reversed = twiddles.Reversed;
            for (int i = 0; i < n; i++)
            {
                int j = reversed[i];
                if (i < j)
                {
                    int a = offset + i, b = offset + j;
                    double tr = re[a]; re[a] = re[b]; re[b] = tr;
                    double ti = im[a]; im[a] = im[b]; im[b] = ti;
                }
            }

            double[] cos = twiddles.Cos, sin = twiddles.Sin;
            double sign = inverse ? 1.0 : -1.0;

            for (int len = 2; len <= n; len <<= 1)
            {
                int half = len >> 1;
                int stride = n / len;
                for (int i = offset; i < offset + n; i += len)
                {
                    for (int j = 0, m = 0; j < half; j++, m += stride)
                    {
                        double wRe = cos[m], wIm = sign * sin[m];
                        int a = i + j, b = a + half;
                        double ur = re[a], ui = im[a];
                        double br = re[b], bi = im[b];
                        double vr = br * wRe - bi * wIm;
                        double vi = br * wIm + bi * wRe;
                        re[a] = ur + vr; im[a] = ui + vi;
                        re[b] = ur - vr; im[b] = ui - vi;
                    }
                }
            }

            if (inverse)
            {
                double inv = 1.0 / n;
                for (int i = offset; i < offset + n; i++) { re[i] *= inv; im[i] *= inv; }
            }
        }
    }
}
