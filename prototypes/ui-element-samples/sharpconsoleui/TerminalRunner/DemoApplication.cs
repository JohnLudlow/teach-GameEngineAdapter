using SharpConsoleUI;
using SharpConsoleUI.Builders;
using SharpConsoleUI.Controls;
using SharpConsoleUI.Drivers;
using UiModel;

namespace TerminalRunner;

// Prototype adapter: native callbacks -> UiClient, then model state -> retained controls.
// This is intentionally not a complete focus/scroll synchronization contract.
internal sealed class DemoApplication
{
    private readonly UiClient _client = new();
    private readonly ConsoleWindowSystem _system = new(new NetConsoleDriver(RenderMode.Buffer));
    private readonly DemoControls _controls;
    private bool _syncing;
    private Window? _overlay;

    public DemoApplication()
    {
        _controls = new DemoControls(_system, _client);
        _controls.Compose(CreateButton, ChangeContent, OpenPanel, () => _system.RequestExit(0));
        WireNativeEvents();
    }

    public void Run()
    {
        _system.AddWindow(_controls.Main);
        // Timer callbacks marshal onto the UI thread; never mutate native controls on the timer thread.
        using var timer = new Timer(_ => _system.EnqueueOnUIThread(() =>
        {
            _client.AdvanceIdle(EventOrigin.Programmatic);
            SyncFromModel();
        }), null, 1000, 1000);
        SyncFromModel();
        _system.Run();
        Console.WriteLine("SHARPCONSOLEUI_NORMAL_EXIT");
    }

    private ButtonControl CreateButton(string text, string id, Action? action)
    {
        var button = new ButtonControl { Text = text, Name = id };
        button.Click += (_, _) =>
        {
            _client.SetFocus(id, EventOrigin.User);
            _client.Activate(id, EventOrigin.User);
            action?.Invoke();
            SyncFromModel();
        };
        return button;
    }

    private void WireNativeEvents()
    {
        _controls.Check.CheckedChanged += (_, _) =>
        {
            if (_syncing) return;
            _client.SetFocus("checkEnabled", EventOrigin.User);
            _client.SetCheckState("checkEnabled",
                _controls.Check.Checked ? TriState.Checked : TriState.Unchecked, EventOrigin.User);
            SyncFromModel();
        };
        _controls.List.SelectedIndexChanged += (_, _) =>
        {
            if (_syncing) return;
            _client.SetFocus("listItems", EventOrigin.User);
            _client.SelectItem("listItems", _controls.List.SelectedIndex, EventOrigin.User);
            SyncFromModel();
        };
        _controls.Tabs.TabChanged += (_, _) =>
        {
            if (_syncing) return;
            _client.SelectTab("tabsDemo",
                _controls.Tabs.ActiveTabIndex == 0 ? "tabAlpha" : "tabBeta", EventOrigin.User);
            SyncFromModel();
        };
        _controls.Main.PreviewKeyPressed += HandleShortcut;
    }

    private void SyncFromModel()
    {
        // Native setters can raise the same events as input. Do not feed those back as user actions.
        _syncing = true;
        try
        {
            // Native checkbox is boolean: Mixed stays visible in the label/event, not a tri-state glyph.
            _controls.Check.Checked = _client.GetCheck("checkEnabled") == TriState.Checked;
            _controls.Check.Label = "Enabled (model: " + _client.GetCheck("checkEnabled") + ")";
            _controls.List.SelectedIndex = _client.GetSelection("listItems");
            _controls.Tabs.ActiveTabIndex = _client.GetActiveTab("tabsDemo") == "tabBeta" ? 1 : 0;
            _controls.Label.SetContent(new List<string> { _client.Get("labelStatus").Text });
            _controls.Progress.Value = _client.State.Progress["progressDeterminate"] * 100;
            UpdateDiagnostics();
        }
        finally
        {
            _syncing = false;
        }
    }

    private void UpdateDiagnostics()
    {
        // Observe native focus/scroll separately. Forcing focus here would interfere with native navigation.
        var focus = _controls.Main.FocusManager.FocusedControl;
        _controls.Status.SetContent(new List<string>
        {
            $"Native focus: {focus?.GetType().Name} / model: {_client.State.FocusedId}",
            $"Tab={_client.GetActiveTab("tabsDemo")} selection={_client.GetSelection("listItems")} scroll(native)={_controls.Panel.HorizontalScrollOffset},{_controls.Panel.VerticalScrollOffset}",
            _client.State.UpdateText
        });
        // Idle ticks must not immediately erase the event a human is trying to inspect.
        var last = _client.State.Notifications.LastOrDefault(n =>
            n.Kind is not NotificationKind.Idle and not NotificationKind.Progress);
        if (last is not null)
        {
            _controls.Events.SetContent(new List<string>
            {
                $"{last.Origin}: {last.Kind} {last.ControlId} {last.From}->{last.To}", last.Detail
            });
        }
    }

    private void ChangeContent()
    {
        _client.ApplyContentChange("labelStatus");
        _client.ApplyContentChange("listItems");
        var selected = _client.GetSelection("listItems");
        _syncing = true;
        try
        {
            // Refill the same native list and restore its index; suppress intermediate selection events.
            _controls.List.ClearItems();
            foreach (var item in _client.Get("listItems").Items!) _controls.List.AddItem(item);
            _controls.List.SelectedIndex = selected;
        }
        finally
        {
            _syncing = false;
        }
    }

    private void OpenPanel(bool modal)
    {
        if (_overlay is not null) return;
        var id = modal ? "panelModal" : "panelSide";
        _client.OpenPanel(id, modal, EventOrigin.User);
        var builder = new WindowBuilder(_system)
            .WithTitle(modal ? "Modal: underlying input blocked" : "Non-modal: underlying input allowed")
            .WithSize(48, 10).Centered();
        if (modal) builder.AsModal();
        _overlay = builder.Build();
        _overlay.AddControl(new MarkupControl(new List<string>
        {
            "Close restores saved model focus.", "Native window owns focus independently."
        }));
        var close = new ButtonControl { Text = "Close" };
        close.Click += (_, _) => _system.CloseWindow(_overlay!);
        _overlay.AddControl(close);
        _overlay.OnClosed += (_, _) =>
        {
            // Model recovery and native window focus recovery remain independent in this experiment.
            _client.ClosePanel(id, FocusRecovery.Restore, EventOrigin.User);
            _overlay = null;
            SyncFromModel();
        };
        _system.AddWindow(_overlay);
    }

    private void HandleShortcut(object? sender, KeyPressedEventArgs e)
    {
        switch (e.KeyInfo.Key)
        {
            case ConsoleKey.F2: OpenPanel(true); break;
            case ConsoleKey.F3: OpenPanel(false); break;
            case ConsoleKey.F4: ChangeContent(); break;
            case ConsoleKey.F5: _client.SetCheckState("checkEnabled", TriState.Mixed, EventOrigin.Programmatic); break;
            case ConsoleKey.F6: _client.SetCheckState("checkEnabled", TriState.Checked, EventOrigin.Programmatic); break;
            // These deliberately operate on native measured offsets, not the fixed-viewport model.
            case ConsoleKey.H: _controls.Panel.ScrollHorizontalBy(-3); break;
            case ConsoleKey.L: _controls.Panel.ScrollHorizontalBy(3); break;
            case ConsoleKey.J: _controls.Panel.ScrollVerticalBy(3); break;
            case ConsoleKey.K: _controls.Panel.ScrollVerticalBy(-3); break;
            case ConsoleKey.F10: _system.RequestExit(0); break;
            default: return;
        }
        e.Handled = true;
        SyncFromModel();
    }
}
