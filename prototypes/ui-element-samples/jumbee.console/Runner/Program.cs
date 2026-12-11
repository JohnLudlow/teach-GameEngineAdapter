using Jumbee.Console;

// Keep argument precedence: --controls wins; --api constructs the canvas but does not start UI.
if (args.Contains("--controls"))
{
    await ControlsDemo.RunAsync();
    return;
}

var demo = new Demo(args.Contains("--ascii"));
if (args.Contains("--api"))
{
    ApiInventory.Print();
    return;
}

RegisterGraphicsHotKeys(demo);
UI.SetFocus(demo);
await UI.Start(
    new Grid(columnWidths: [100], rowHeights: [36], controls: [[demo]]),
    width: 100,
    height: 36);

System.Console.WriteLine($"JUMBEE_EXIT_CLEAN updates={demo.Updates} meanGlueMs={demo.Mean:F3} maxGlueMs={demo.Max:F3} canvas={demo.Size.Width}x{demo.Size.Height} writeMs={UI.AverageWriteTime:F3} latencyMs={UI.AverageFrameLatency:F3}");

static void RegisterGraphicsHotKeys(Demo demo)
{
    UI.RegisterHotKey(UI.HotKeys.Escape, UI.Stop);
    UI.RegisterHotKey(UI.HotKeys.CtrlN, demo.Next);
    UI.RegisterHotKey(UI.HotKeys.CtrlP, demo.Fallback);
    UI.RegisterHotKey(UI.HotKeys.CtrlF12, demo.ResetView);
    UI.RegisterHotKey(UI.HotKeys.Char('n'), demo.Next);
    UI.RegisterHotKey(UI.HotKeys.Char('f'), demo.Fallback);
    UI.RegisterHotKey(UI.HotKeys.Char('r'), demo.ResetView);
    UI.RegisterHotKey(UI.HotKeys.Char('q'), UI.Stop);
}
