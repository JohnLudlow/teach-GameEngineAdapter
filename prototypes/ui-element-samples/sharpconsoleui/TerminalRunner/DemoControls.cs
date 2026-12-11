using SharpConsoleUI;
using SharpConsoleUI.Builders;
using SharpConsoleUI.Controls;
using UiModel;

namespace TerminalRunner;

// Owns native control construction and layout only. DemoApplication wires model interactions.
internal sealed class DemoControls
{
    public MarkupControl Status { get; } = new(new List<string> { "Ready" });
    public MarkupControl Events { get; } = new(new List<string> { "Event: none" });
    public MarkupControl Label { get; }
    public CheckboxControl Check { get; } = new("Enabled") { Name = "checkEnabled" };
    public ListControl List { get; }
    public TabControl Tabs { get; } = new() { Height = 5 };
    public ProgressBarControl Progress { get; } = new() { MaxValue = 100, Value = 10 };
    public ProgressBarControl Busy { get; } = new() { IsIndeterminate = true };
    public ScrollablePanelControl Panel { get; } = new()
    {
        Height = 12,
        Header = "Native scroll panel / nested form",
        // Wrapping would hide the horizontal-scroll experiment. Wheel handling is native.
        HorizontalScrollMode = ScrollMode.Scroll,
        EnableMouseWheel = true
    };
    public Window Main { get; }

    public DemoControls(ConsoleWindowSystem system, UiClient client)
    {
        Label = new MarkupControl(new List<string> { client.Get("labelStatus").Text });
        List = new ListControl("Items", client.Get("listItems").Items!)
        {
            Height = 6,
            Name = "listItems"
        };
        Tabs.AddTab("Alpha", new MarkupControl(new List<string> { "Alpha page: retained native tab" }));
        Tabs.AddTab("Beta", new MarkupControl(new List<string> { "Beta page: retained native tab" }));
        Main = new WindowBuilder(system)
            .WithTitle("#126 SharpConsoleUI 2.11.1 — native controls")
            .WithSize(88, 40)
            .Centered()
            .Build();
    }

    public void Compose(
        Func<string, string, Action?, ButtonControl> button,
        Action changeContent,
        Action<bool> openPanel,
        Action exit)
    {
        Panel.AddControl(Label);
        Panel.AddControl(button("Action", "btnAction", null));
        Panel.AddControl(Check);
        Panel.AddControl(button("Change content", "btnChange", changeContent));
        Panel.AddControl(List);
        // Deliberately exceeds the viewport in both axes; not production screen content.
        Panel.AddControl(new MarkupControl(Enumerable.Range(0, 28)
            .Select(i => $"Row {i:00}: " + new string('.', 95) + " RIGHT EDGE").ToList()) { Width = 116 });

        Main.AddControl(new MarkupControl(new List<string>
        {
            "Tab / Shift+Tab native focus; arrows native list/tabs; mouse native",
            "F2 modal  F3 non-modal  F4 change  F5 mixed  F6 checked",
            "H/J/K/L scroll  F10 exit. Scroll panel also accepts native wheel."
        }));
        Main.AddControl(Panel);
        Main.AddControl(Tabs);
        Main.AddControl(Progress);
        Main.AddControl(Busy);
        Main.AddControl(button("Open modal", "btnAction", () => openPanel(true)));
        Main.AddControl(button("Open non-modal", "btnSide", () => openPanel(false)));
        Main.AddControl(button("Exit", "btnQuit", exit));
        Main.AddControl(Status);
        Main.AddControl(Events);
    }
}
