using System.Diagnostics;
using Jumbee.Console;
using Jumbee.Console.Drawing;
using Prototype;

/// <summary>Translates terminal-free scene data into the package's retained Canvas operations.</summary>
internal sealed class Demo : Canvas
{
    private int scene;
    private bool ascii;
    private double angle;
    private int lastWidth;
    private int lastHeight;
    private readonly Stopwatch clock = new();
    private double total;

    public int Updates;
    public double Max;
    public double Mean => total / Math.Max(1, Updates);

    public Demo(bool fallback)
    {
        ascii = fallback;
        Width = 100;
        Height = 36;
        Interactive = true; // Native Canvas owns arrow/zoom input; the runner registers scene hotkeys.
        Reset();
        Draw();
        Feed(() => { angle += .015; Draw(); }, 100);
    }

    public void Next()
    {
        scene = (scene + 1) % 4;
        Draw();
    }

    public void Fallback()
    {
        ascii = !ascii;
        Draw();
    }

    public void ResetView()
    {
        Reset();
        Draw();
    }

    private void Reset()
    {
        // 2:1 cell height/width is an assumption, not measured font geometry.
        var span = Scene.Spans(
            Size.Width > 0 ? Size.Width : 100,
            Size.Height > 0 ? Size.Height : 36,
            2,
            1);
        XBounds = (-span.XSpan / 2, span.XSpan / 2);
        YBounds = (-span.YSpan / 2, span.YSpan / 2);
    }

    private void Draw()
    {
        // Preserve the original measurement boundary: glue only, not asynchronous output.
        clock.Restart();
        ResetOnSizeChange();
        Clear();
        ClearLabels();
        Marker = ascii ? CanvasMarker.Custom : CanvasMarker.Braille;
        CustomMarker = '#';

        var colors = ascii
            ? new[] { Color.White, Color.White, Color.White }
            : new[] { new Color(240, 110, 70), new Color(60, 220, 150), new Color(90, 150, 255) };
        foreach (var figure in Scene.Build(scene, angle))
        {
            // Per-figure layers enforce figure order at cell granularity, not subpixel colour order.
            Layer();
            DrawFigure(figure, colors[figure.Color]);
        }

        DrawLabels();
        clock.Stop();
        total += clock.Elapsed.TotalMilliseconds;
        Max = Math.Max(Max, clock.Elapsed.TotalMilliseconds);
        Updates++;
    }

    private void ResetOnSizeChange()
    {
        if (Size.Width != lastWidth || Size.Height != lastHeight)
        {
            lastWidth = Size.Width;
            lastHeight = Size.Height;
            Reset();
        }
    }

    private void DrawFigure(Figure figure, Color color)
    {
        if (figure.Filled)
        {
            // IShape.Draw is internal in 0.2.1: use Points instead of an external polygon shape.
            // Keep the original fixed sampling density, including its allocation/update cost.
            Add(new Points(Scene.Fill(figure.Vertices, .035), color));
        }
        else if (figure.Vertices.Length == 64)
        {
            // Scene's 64-vertex convention denotes circles; their outlines use the native primitive.
            var vertices = figure.Vertices;
            var centerX = vertices.Average(point => point.X);
            var centerY = vertices.Average(point => point.Y);
            Add(new Circle(centerX, centerY, vertices[0].X - centerX, color));
        }
        else
        {
            DrawPolygonOutline(figure.Vertices, color);
        }
    }

    private void DrawPolygonOutline(Vec[] vertices, Color color)
    {
        for (int i = 0; i < vertices.Length; i++)
        {
            var start = vertices[i];
            var end = vertices[(i + 1) % vertices.Length];
            Add(new Line(start.X, start.Y, end.X, end.Y, color));
        }
    }

    private void DrawLabels()
    {
        // Canvas.Print always overlays every shape. This does NOT prove mixed text/shape painter order.
        var x = XBounds.Min + .5;
        var top = YBounds.Max - .5;
        Print(x, top, $"Jumbee 0.2.1 scene {scene + 1}/4 | arrows pan +/- zoom | Esc quit", Color.White);
        Print(x, top - 1.2, "N/Ctrl+N next shapes/camera/clip/text | F fallback | R reset | Q quit", Color.White);
        Print(-8, 0, ascii ? Scene.Fallback("World anchor: café 界 🚀") : "World anchor: café 界", Color.White);

        // Bounds-relative position approximates a viewport anchor; glyphs are never zoom-scaled.
        // Mean intentionally covers prior completed updates, as in the original sample.
        Print(x, YBounds.Min + 1, $"fixed viewport anchor | {(ascii ? "ASCII mono forced" : "Braille RGB requested")} | glue {Mean:F2}ms write {UI.AverageWriteTime:F2}ms latency {UI.AverageFrameLatency:F2}ms", Color.White);
    }
}
