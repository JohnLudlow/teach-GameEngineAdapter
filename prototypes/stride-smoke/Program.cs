using Stride.Engine;

// Own the engine for the entire window/message-loop lifetime, including shutdown.
// This executable is a compatibility experiment, not an IEngineAdapter implementation.
using var game = new Game();
var frames = 0;
var evidence = Path.Combine(AppContext.BaseDirectory, "runtime-evidence.txt");

// Scheduling before Run is intentional: the task starts after Stride creates its
// graphics device and root scene, so GPU resources must be created inside it.
game.Script.AddTask(async () =>
{
    var scene = SmokeScene.Create(game);
    File.WriteAllText(evidence, $"Scene initialized; runtime={Environment.Version}; Stride={typeof(Game).Assembly.GetName().Version}; entities={scene.Entities.Count}\n");
    while (frames < 180)
    {
        await game.Script.NextFrame();
        frames++;
    }
    File.AppendAllText(evidence, $"Completed {frames} frame scheduler ticks.\n");
    // Interactive mode retains the same static scene after the smoke completes.
    if (!args.Contains("--interactive")) game.Exit();
});

// Run blocks until Exit or window close. No engine resources outlive this scope.
game.Run();
Console.WriteLine(File.ReadAllText(evidence));
