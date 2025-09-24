using SkiaSharp;
using SkiaSvgFonts;
using Svg;
using Svg.Skia;
using System.Xml;

if (args.Length > 0) {
    TypefaceProvider.AllowTinos = args[0] != "--only-foo";
}

var white = new SKPaint() { Color = new SKColor(0xFF, 0xFF, 0xFF), };
int w = 250, h = 80, dpi = 12;
var spaces = new String(' ', 120);

var tp = TypefaceProvider.INSTANCE;
var tinos = tp.FromFamilyName("FOO", default, default, default);
Console.WriteLine($"{tinos.FamilyName} loaded");

var svg = $"""
    <svg width="{w}" height="{h}">
        <text x="20" y="10" style="color:black;">ABCDEFGHIJ 0123456789 default font</text>
        <text x="20" y="30" style="color:black;font-family:foo;">ABCDEFGHIJ 0123456789 Tinos font</text>
        <text x="20" y="50" style="color:black;font-family:Wingdings;">ABCDEFGHIJ 0123456789 Wingdings font</text>
    </svg>
    """;
var svgBmp = DrawSvg(svg);
var svgPng = svgBmp.Encode(SKEncodedImageFormat.Png, 90);
var svgPath = $"{Path.GetRandomFileName()}.svg.png";
File.WriteAllBytes(svgPath, svgPng.ToArray());
Console.WriteLine($"Wrote SVG image to {svgPath}");

foreach (var (font, n) in TypefaceProvider.REQUEST_COUNTS.OrderByDescending(kvp => kvp.Value)) {
    Console.WriteLine($"{(font + spaces)[0..24]}\t{n}");
}

SKBitmap DrawSvg(string xml) {
    SvgDocument.PointsPerInch = dpi;
    var svg = new SKSvg();
    svg.Settings.TypefaceProviders.Clear();
    svg.Settings.TypefaceProviders.Add(TypefaceProvider.INSTANCE);
    var xmlDoc = ReadXml(xml);
    var svgDoc = SvgDocument.Open(xmlDoc);
    svg.FromSvgDocument(svgDoc);

    var bmp = new SKBitmap(dpi * w, dpi * h, isOpaque: true);
    using (var canvas = new SKCanvas(bmp)) {
        canvas.Scale(dpi);
        canvas.DrawRect(0, 0, w, h, white);
        canvas.DrawPicture(svg.Picture);
    }

    return bmp;
}

XmlDocument ReadXml(string xml) {
    var doc = new XmlDocument();
    var rd = XmlReader.Create(new StringReader(xml));
    doc.Load(rd);
    return doc;
}
