using Jumbee.Console;

/// <summary>A separate native button/label smoke demo, not a graphics-overlay or full UI suite.</summary>
internal static class ControlsDemo
{
    public static async Task RunAsync()
    {
        int count = 0;
        var label = new TextLabel(TextLabelOrientation.Horizontal, "Count: 0", Color.Cyan1);
        var button = new Button("Increment");
        button.Activated += (_, _) => label.Text = $"Count: {++count}";

        UI.RegisterHotKey(UI.HotKeys.Escape, UI.Stop);
        UI.SetFocus(button);
        await UI.Start(new Grid(
            columnWidths: [40],
            rowHeights: [1, 3],
            controls: [[label], [button]]));

        System.Console.WriteLine($"CONTROLS_EXIT count={count}");
    }
}
