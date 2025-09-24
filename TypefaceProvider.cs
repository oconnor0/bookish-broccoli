using SkiaSharp;
using Svg.Skia.TypefaceProviders;

namespace SkiaSvgFonts {
    class TypefaceProvider : ITypefaceProvider {
        public static readonly TypefaceProvider INSTANCE = new();

        public static readonly Dictionary<string, int> REQUEST_COUNTS = new();

        public static bool AllowTinos = true;

        SKTypeface tinos;

        TypefaceProvider() { }

        public SKTypeface FromFamilyName(
            string fontFamily,
            SKFontStyleWeight weight,
            SKFontStyleWidth _width,
            SKFontStyleSlant slant
        ) {
            if (!REQUEST_COUNTS.TryGetValue(fontFamily, out var n)) {
                n = 0;
            }
            REQUEST_COUNTS[fontFamily] = n + 1;

            if (fontFamily.Contains("foo", StringComparison.InvariantCultureIgnoreCase)
                || (AllowTinos && fontFamily.Contains("tinos", StringComparison.InvariantCultureIgnoreCase))
            ) {
                Console.WriteLine($"{fontFamily} resolved");
                tinos ??= SKTypeface.FromFile("./Tinos/Tinos-Regular.ttf");
                return tinos;
            } else {
                // This line is necessary so that whatever fallback font lookup
                // inside Svg.Skia doesn't grab installed fonts.
                return SKTypeface.Default;
            }
        }
    }
}
