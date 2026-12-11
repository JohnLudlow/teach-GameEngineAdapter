using Jumbee.Console;
using UiModel;

/// <summary>Prototype adapter: native widgets stay here; the copied canonical model is not modified.</summary>
internal sealed class DemoScreen
{
    public UiClient Client { get; } = new();
    public GameViewport Viewport { get; } = new();
    public Grid Root { get; }
    private readonly Dictionary<string, IFocusable> focus = new();
    private readonly TextLabel status = Label("Starting");
    private readonly TextLabel events = Label("Events: ready");
    private readonly TextLabel state = Label("State");
    private readonly TextLabel sideStatus = Label("Non-modal side closed");
    private readonly TextLabel inner = Label("Status: ready");
    private readonly Checkbox check = new("Enabled");
    private readonly ListBox list;
    private readonly TabPanel tabs;
    private readonly ProgressBar determinate = new("Determinate", .1, 1);
    private readonly ProgressBar indeterminate = new("Indeterminate", 0, 1) { IsIndeterminate = true, ShowSpinner = true };
    private readonly ControlFrame mainFrame;
    private bool syncing;
    private Dialog? modal;
    private int pulses;
    private bool mixedPending;
    private string? itemRevision;
    public Action<int>? AutomationStep { get; set; }

    public DemoScreen()
    {
        var action = Button("btnAction", "Action", () => Client.Activate("btnAction", EventOrigin.User));
        var change = Button("btnChange", "Change content", ChangeContent);
        var quit = Button("btnQuit", "Exit", UI.Stop);
        var side = Button("btnSide", "Side action", () => { if (Client.State.NonModalId is not null) Client.Activate("btnSide", EventOrigin.User); else Client.RecordBlocked("btnSide", "Non-modal panel is closed"); });
        list = new ListBox(Client.Get("listItems").Items!);
        Track("listItems", list);
        Track("checkEnabled", check);
        check.Changed += (_, value) => { if (!syncing) { Client.SetCheckState("checkEnabled", value ? TriState.Checked : TriState.Unchecked, EventOrigin.User); Sync(); } };
        list.SelectionChanged += (_, _) => { if (!syncing) { Client.SelectItem("listItems", list.SelectedIndex, EventOrigin.User); Sync(); } };
        tabs = new TabPanel(TabBarDock.Top,
            ("Alpha", Label("Tab Alpha: same logical controls")),
            ("Beta", Label("Tab Beta: selection persists")));
        Track("tabAlpha", tabs.Headers[0]);
        Track("tabBeta", tabs.Headers[1]);
        tabs.SelectionChanged += (_, index) => { if (!syncing) { Client.SelectTab("tabsDemo", index == 0 ? "tabAlpha" : "tabBeta", EventOrigin.User); Sync(); } };

        var row = new Grid(columnWidths: [14, 18, 20], rowHeights: [3], controls: [[action, check, change]]);
        var form = new ScrollableGroup(new Grid(columnWidths: [52], rowHeights: [3, 1, 1, 1, 6, 4, 2, 1, 9, 1], controls:
        [
            [row], [inner], [determinate], [indeterminate], [list], [tabs], [quit],
            [Label("Wide target: horizontal scroll NOT mapped natively")], [], [Label("BOTTOM-ROW: vertical scroll target")]
        ]));
        mainFrame = new ControlFrame(form, title: "panelMain / groupForm: native vertical viewport");
        var sidePanel = new Grid(columnWidths: [54], rowHeights: [1, 3, 1, 3], controls:
        [[sideStatus], [side], [Label("Panel actions (also M/N/Esc hotkeys)")],
         [new Grid(columnWidths: [18, 18, 18], rowHeights: [3], controls:
          [[PlainButton("Modal", OpenModal), PlainButton("Side", ToggleSide), PlainButton("Close side", CloseSide)]])]]);
        var left = new Grid(columnWidths: [56], rowHeights: [18, 8], controls: [[mainFrame], [sidePanel]]);
        var body = new Grid(columnWidths: [56, 58], rowHeights: [26], controls: [[left, Viewport]]);
        Root = new Grid(columnWidths: [114], rowHeights: [1, 26, 1, 1, 1, 1, 1], controls:
        [[status], [body], [events], [state],
         [Label("Tab/Enter native | A action S select T toggle P Mixed->Checked C content B tabs")],
         [Label("M modal N side Esc close | H/J/K/L logical scroll (horizontal model-only) Q exit")],
         [Label("Native UI + native Canvas: one Jumbee input/cursor/frame owner; no second render loop")]]);
        Viewport.Tick = Pulse;
        BindKeys();
        Sync();
    }

    private static TextLabel Label(string text) => new(TextLabelOrientation.Horizontal, text, Color.White);
    private static Button PlainButton(string text, Action action)
    {
        var button = new Button(text);
        button.Activated += (_, _) => action();
        return button;
    }
    private Button Button(string id, string text, Action action)
    {
        var button = PlainButton(text, () => { if (Client.SetFocus(id, EventOrigin.User)) action(); Sync(); });
        Track(id, button);
        return button;
    }
    private void Track(string id, IFocusable control)
    {
        focus[id] = control;
        control.OnFocus += () => { if (!syncing) { Client.SetFocus(id, EventOrigin.User); Sync(); } };
    }

    public void Start() { UI.SetFocus(focus["btnAction"]); indeterminate.Start(); }

    private void BindKeys()
    {
        Key('a', () => Client.Activate("btnAction", EventOrigin.User));
        Key('s', () => Client.SelectNextItem("listItems", EventOrigin.User));
        Key('t', () => Client.ToggleCheck("checkEnabled", EventOrigin.User));
        Key('p', () => { Client.SetCheckState("checkEnabled", TriState.Mixed, EventOrigin.Programmatic); mixedPending = true; });
        Key('c', ChangeContent);
        Key('b', () => Client.SelectTab("tabsDemo", Client.GetActiveTab("tabsDemo") == "tabAlpha" ? "tabBeta" : "tabAlpha", EventOrigin.User));
        Key('m', OpenModal);
        Key('n', ToggleSide);
        Key('h', () => Scroll(-4, 0)); Key('l', () => Scroll(4, 0));
        Key('j', () => Scroll(0, 3)); Key('k', () => Scroll(0, -3));
        Key('q', UI.Stop);
        // Canonical cross-group traversal is adapter glue, not native composite-local Tab order.
        UI.RegisterHotKey(UI.HotKeys.Tab, () => MoveFocus(1));
        UI.RegisterHotKey(UI.HotKeys.ShiftTab, () => MoveFocus(-1));
        UI.RegisterHotKey(UI.HotKeys.Escape, () => { if (modal is not null) modal.Close(DialogResult.Ok); else CloseSide(); Sync(); });
    }
    private void MoveFocus(int delta)
    {
        if (modal is not null) return; // Native dialog retains focus on its OK control.
        Client.AdvanceFocus(delta, EventOrigin.User);
        RestoreFocus();
        Sync();
    }
    private void Key(char key, Action action) => UI.RegisterHotKey(UI.HotKeys.Char(key), () =>
    {
        if (modal is not null && key != 'q') Client.RecordBlocked(key.ToString(), "Modal panel blocks underlying shortcut");
        else action();
        Sync();
    });
    public void ChangeContent() { Client.ApplyContentChange("labelStatus"); Client.ApplyContentChange("listItems"); }
    public void Scroll(int dx, int dy)
    {
        var applied = Client.ScrollBy("panelMain", dx, dy, EventOrigin.User);
        // ControlFrame supports vertical scrolling. Horizontal logical state is disclosed, never faked visually.
        mainFrame.Scroll(applied.Dy);
    }
    public void ToggleSide()
    {
        if (Client.State.NonModalId is null) Client.OpenPanel("panelSide", false, EventOrigin.User);
        else CloseSide();
    }
    public void CloseSide()
    {
        if (Client.ClosePanel("panelSide", FocusRecovery.Restore, EventOrigin.User)) RestoreFocus();
    }
    public void CloseModal() => modal?.Close(DialogResult.Ok);
    public void OpenModal()
    {
        if (modal is not null) return;
        Client.OpenPanel("panelModal", true, EventOrigin.User);
        modal = new Dialog("Modal — underlying controls blocked", "Native dialog; Escape/OK closes and restores saved focus.", DialogButtons.Ok);
        modal.Completed += (_, _) =>
        {
            Client.ClosePanel("panelModal", FocusRecovery.Restore, EventOrigin.User);
            modal = null;
            RestoreFocus();
            Sync();
        };
        modal.Show();
        Client.SetFocus("btnCloseModal", EventOrigin.User);
    }
    private void RestoreFocus()
    {
        if (Client.State.FocusedId is { } id && focus.TryGetValue(id, out var control)) UI.SetFocus(control);
    }
    private void Pulse()
    {
        pulses++;
        if (pulses % 5 == 0)
        {
            if (mixedPending) { Client.SetCheckState("checkEnabled", TriState.Checked, EventOrigin.Programmatic); mixedPending = false; }
            Client.AdvanceIdle(EventOrigin.Programmatic);
        }
        AutomationStep?.Invoke(pulses);
        Sync();
    }
    public void Sync()
    {
        if (syncing) return;
        syncing = true;
        try
        {
            check.IsChecked = Client.GetCheck("checkEnabled") == TriState.Checked;
            check.Text = "Enabled:" + (Client.GetCheck("checkEnabled") switch { TriState.Checked => "on", TriState.Mixed => "MIXED", _ => "off" });
            var revision = Client.Get("listItems").Items![0];
            if (itemRevision != revision) { list.Clear(); list.AddItems(Client.Get("listItems").Items!); itemRevision = revision; }
            list.SelectedIndex = Client.GetSelection("listItems");
            tabs.SelectedIndex = Client.GetActiveTab("tabsDemo") == "tabAlpha" ? 0 : 1;
            determinate.Value = Client.State.Progress["progressDeterminate"];
            inner.Text = Client.Get("labelStatus").Text;
            sideStatus.Text = Client.State.NonModalId is null ? "Non-modal CLOSED (side action blocked by adapter)" : "Non-modal OPEN (main remains usable)";
            status.Text = $"Jumbee native UI / V1-V6 candidate | tick {Client.State.IdleTick} | canvas glue {Viewport.MeanGlueMs:F2}ms write {UI.AverageWriteTime:F2}ms latency {UI.AverageFrameLatency:F2}ms";
            state.Text = $"focus={Client.State.FocusedId} tab={Client.GetActiveTab("tabsDemo")} selection={Client.GetSelection("listItems")} check={Client.GetCheck("checkEnabled")} scroll={Client.GetScroll("panelMain")} modal={Client.State.ModalId ?? "none"}";
            var last = Client.State.Notifications.LastOrDefault(n => n.Kind is not NotificationKind.Idle and not NotificationKind.Progress);
            if (last is not null) events.Text = $"[{last.Origin}] {last.Kind} {last.ControlId}: {last.From} -> {last.To} {last.Detail}";
        }
        finally { syncing = false; }
    }
}

/// <summary>Explicit content-height contract lets the native frame clip and vertically scroll this composite.</summary>
internal sealed class ScrollableGroup(ILayout layout) : CompositeControl(layout), IScrollable
{
    public int MeasureHeight(int width) => 32;
}
