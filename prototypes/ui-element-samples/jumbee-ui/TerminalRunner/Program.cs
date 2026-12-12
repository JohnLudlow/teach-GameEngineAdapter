using System.Text.Json;
using Jumbee.Console;

// No timer exits normal mode. Automation is opt-in and bounded by dispatcher pulses.
var demo = new DemoScreen();
if (args.Contains("--smoke")) ScenarioAutomation.Attach(demo);
demo.Start();
await UI.Start(demo.Root, width: 116, height: 36);
System.Console.WriteLine($"JUMBEE_UI_EXIT tick={demo.Client.State.IdleTick} frames={demo.Viewport.Frames} glueMs={demo.Viewport.MeanGlueMs:F3} writeMs={UI.AverageWriteTime:F3} latencyMs={UI.AverageFrameLatency:F3}");
if (args.Contains("--smoke"))
{
    Directory.CreateDirectory("evidence");
    File.WriteAllText("evidence/smoke-notifications.json", JsonSerializer.Serialize(demo.Client.State.Notifications, new JsonSerializerOptions { WriteIndented = true }));
}
