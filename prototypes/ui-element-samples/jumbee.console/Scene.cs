namespace Prototype;

// Deliberately package-free: the runner translates these values into native retained operations.
public readonly record struct Vec(double X, double Y);
public sealed record Figure(Vec[] Vertices, bool Filled, int Color);

public static class Scene
{
    public static Vec Rotate(Vec v, double angle) => new(
        v.X * Math.Cos(angle) - v.Y * Math.Sin(angle),
        v.X * Math.Sin(angle) + v.Y * Math.Cos(angle));

    public static Vec[] Polygon(Vec center, int count, double rx, double ry, double angle = 0) =>
        Enumerable.Range(0, count).Select(i =>
        {
            var point = Rotate(new Vec(
                rx * Math.Cos(2 * Math.PI * i / count),
                ry * Math.Sin(2 * Math.PI * i / count)), angle);
            return new Vec(center.X + point.X, center.Y + point.Y);
        }).ToArray();

    public static bool Contains(Vec[] polygon, Vec p)
    {
        // Even/odd crossing rule. Keep strict comparisons: boundary sampling affects the fill output.
        bool inside = false;
        for (int i = 0, j = polygon.Length - 1; i < polygon.Length; j = i++)
        {
            var a = polygon[i];
            var b = polygon[j];
            if ((a.Y > p.Y) != (b.Y > p.Y) &&
                p.X < (b.X - a.X) * (p.Y - a.Y) / (b.Y - a.Y) + a.X)
            {
                inside = !inside;
            }
        }
        return inside;
    }

    public static List<(double X, double Y)> Fill(Vec[] polygon, double step = .10)
    {
        // World-space sampling, not viewport-adaptive rasterization. Preserve loop order and density.
        var points = new List<(double, double)>();
        for (double y = polygon.Min(v => v.Y); y <= polygon.Max(v => v.Y); y += step)
        {
            for (double x = polygon.Min(v => v.X); x <= polygon.Max(v => v.X); x += step)
            {
                if (Contains(polygon, new(x, y)))
                    points.Add((x, y));
            }
        }
        return points;
    }

    public static Figure[] Build(int scene, double angle = 0) => scene switch
    {
        0 => ShapePairs(angle),
        1 => CameraRepresentatives(angle),
        2 => ClippingAndOrder(),
        _ => TextBackdrop()
    };

    private static Figure[] ShapePairs(double angle) =>
    [
        new(Polygon(new(-12, 6), 4, 5, 5, Math.PI / 4 + angle), true, 0),
        new(Polygon(new(0, 6), 64, 4, 4), true, 1),
        new(Polygon(new(12, 6), 3, 5, 5, angle), true, 2),
        new(Polygon(new(-12, -6), 4, 5, 5, Math.PI / 4 + angle), false, 0),
        new(Polygon(new(0, -6), 64, 4, 4), false, 1),
        new(Polygon(new(12, -6), 3, 5, 5, angle), false, 2)
    ];

    private static Figure[] CameraRepresentatives(double angle) =>
    [
        new(Polygon(new(0, 0), 64, 7, 7), false, 1),
        new(Polygon(new(12, 0), 4, 5, 5, angle), true, 0)
    ];

    private static Figure[] ClippingAndOrder() =>
    [
        // First figure crosses the default left bound. Later figures deliberately overlap.
        new(Polygon(new(-19, 0), 4, 8, 8, Math.PI / 4), true, 0),
        new(Polygon(new(0, 0), 4, 9, 9, Math.PI / 4), true, 1),
        new(Polygon(new(3, 0), 3, 9, 9), true, 2)
    ];

    private static Figure[] TextBackdrop() =>
    [
        new(Polygon(new(-8, 0), 64, 6, 6), false, 1),
        new(Polygon(new(8, 0), 3, 6, 6), true, 2)
    ];

    // Explicit ASCII policy: one replacement per rune, not a terminal/font capability detector.
    public static string Fallback(string value) => string.Concat(value.EnumerateRunes()
        .Select(r => r.Value >= 32 && r.Value <= 126 ? r.ToString() : "?"));

    public static (double XSpan, double YSpan) Spans(int width, int height, double aspect, double zoom) =>
        (40 / zoom, 40 * height * aspect / width / zoom);
}
