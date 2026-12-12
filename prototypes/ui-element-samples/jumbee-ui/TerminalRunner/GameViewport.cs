using System.Diagnostics;
using Jumbee.Console;
using Jumbee.Console.Drawing;

/// <summary>One native Canvas within the UI layout; never writes directly to the terminal.</summary>
internal sealed class GameViewport : Canvas
{
    private double angle;
    private int frames;
    private double totalMs;
    public Action? Tick { get; set; }
    public double MeanGlueMs => totalMs / Math.Max(1, frames);
    public int Frames => frames;

    public GameViewport()
    {
        XBounds = (-22, 22);
        YBounds = (-15, 15);
        Background = new Color(10, 18, 30);
        Marker = CanvasMarker.Braille;
        PaintScene();
        // Feed marshals both drawing and model/UI updates onto Jumbee's dispatcher.
        Feed(() => { angle += .08; PaintScene(); Tick?.Invoke(); }, 200);
    }

    private void PaintScene()
    {
        var watch = Stopwatch.StartNew();
        Clear();
        ClearLabels();
        Add(new Rectangle(-19, -12, 38, 24, new Color(50, 90, 130)));
        Add(new Circle(0, 0, 8, new Color(60, 200, 190)));
        var x = 12 * Math.Cos(angle);
        var y = 8 * Math.Sin(angle);
        Layer();
        Add(new Circle(x, y, 2, new Color(250, 160, 70)));
        for (int i = 0; i < 3; i++)
        {
            double a = angle + i * Math.PI * 2 / 3;
            double b = angle + (i + 1) * Math.PI * 2 / 3;
            Add(new Line(5 * Math.Cos(a), 5 * Math.Sin(a), 5 * Math.Cos(b), 5 * Math.Sin(b), new Color(110, 150, 255)));
        }
        Print(-20, 13, "GAME VIEWPORT / native Canvas", Color.White);
        Print(-20, -14, $"frames {frames} glue {MeanGlueMs:F2}ms", Color.White);
        totalMs += watch.Elapsed.TotalMilliseconds;
        frames++;
    }
}
