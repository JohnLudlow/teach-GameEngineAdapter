using System.Collections.ObjectModel;
using System.Drawing;
using Terminal.Gui;
using Terminal.Gui.App;
using Terminal.Gui.Drivers;
using Terminal.Gui.Input;
using Terminal.Gui.ViewBase;
using Terminal.Gui.Views;
using UiModel;

var client = new UiClient();

using var app = Application.Create();
app.Init();

var window = new DemoWindow(client, app);
app.AddTimeout(TimeSpan.FromSeconds(1), () =>
{
    client.AdvanceIdle(EventOrigin.Programmatic);
    window.SyncFromState();
    return true;
});

app.Run(window);
Console.WriteLine($"TERMINAL_EXIT_CLEAN tick={client.State.IdleTick}");

internal sealed class DemoWindow : Window
{
    private readonly UiClient _client;
    private readonly IApplication _app;
    private readonly Dictionary<string, View> _views = new();
    private readonly ObservableCollection<string> _items;
    private readonly Label _topStatus;
    private readonly Label _eventLine;
    private readonly Label _helpLine;
    private readonly Label _helpLine2;
    private readonly Label _scrollLine;
    private readonly Label _innerStatus;
    private readonly ListView _list;
    private readonly CheckBox _check;
    private readonly Tabs _tabs;
    private readonly ProgressBar _determinate;
    private readonly ProgressBar _indeterminate;
    private readonly FrameView _mainPanel;
    private readonly FrameView _sidePanel;
    private readonly Button _sideButton;
    private bool _syncing;

    public DemoWindow(UiClient client, IApplication app)
    {
        _client = client;
        _app = app;
        _items = new ObservableCollection<string>(client.Get("listItems").Items ?? []);

        Title = "Terminal.Gui 2.6.0 candidate — fake model";
        X = 0;
        Y = 0;
        Width = 78;
        Height = 38;

        _topStatus = new Label { X = 1, Y = 0, Width = Dim.Fill(2), Height = 1 };
        Add(_topStatus);

        _mainPanel = new FrameView
        {
            Id = "panelMain",
            Title = "panelMain — scroll viewport 54x14 / content 90x32",
            X = 0,
            Y = 1,
            Width = Dim.Percent(70),
            Height = Dim.Fill(4)
        };
        _mainPanel.ContentSizeTracksViewport = false;
        _mainPanel.SetContentSize(new Size(90, 32));
        _mainPanel.ViewportSettings = ViewportSettingsFlags.HasScrollBars;
        Add(_mainPanel);
        _views["panelMain"] = _mainPanel;

        var group = new FrameView
        {
            Id = "groupForm",
            Title = "groupForm — horizontal row + vertical stack",
            X = 0,
            Y = 0,
            Width = 52,
            Height = 12
        };
        _mainPanel.Add(group);
        _views["groupForm"] = group;

        var action = new Button { Id = "btnAction", Text = "Action", X = 1, Y = 0, MouseHighlightStates = MouseState.None };
        group.Add(action);
        _views["btnAction"] = action;

        _check = new CheckBox
        {
            Id = "checkEnabled",
            Text = " Enabled",
            AllowCheckStateNone = true,
            X = Pos.Right(action) + 2,
            Y = 0,
            MouseHighlightStates = MouseState.None
        };
        group.Add(_check);
        _views["checkEnabled"] = _check;

        var change = new Button
        {
            Id = "btnChange",
            Text = "Change content",
            X = Pos.Right(_check) + 3,
            Y = 0,
            MouseHighlightStates = MouseState.None
        };
        group.Add(change);
        _views["btnChange"] = change;

        _innerStatus = new Label { Id = "labelStatus", X = 1, Y = 2, Width = 48, Height = 1 };
        group.Add(_innerStatus);
        _views["labelStatus"] = _innerStatus;

        _determinate = new ProgressBar
        {
            Id = "progressDeterminate",
            X = 1,
            Y = 4,
            Width = 45,
            Height = 1,
            ProgressBarStyle = ProgressBarStyle.Continuous
        };
        group.Add(_determinate);
        _views["progressDeterminate"] = _determinate;

        _indeterminate = new ProgressBar
        {
            Id = "progressIndeterminate",
            X = 1,
            Y = 5,
            Width = 45,
            Height = 1,
            ProgressBarStyle = ProgressBarStyle.MarqueeBlocks
        };
        group.Add(_indeterminate);
        _views["progressIndeterminate"] = _indeterminate;

        _list = new ListView { Id = "listItems", X = 1, Y = 7, Width = 46, Height = 5, MouseHighlightStates = MouseState.None };
        _list.SetSource(_items);
        group.Add(_list);
        _views["listItems"] = _list;

        var quit = new Button { Id = "btnQuit", Text = "Exit", X = 1, Y = 13, MouseHighlightStates = MouseState.None };
        _mainPanel.Add(quit);
        _views["btnQuit"] = quit;

        _tabs = new Tabs { Id = "tabsDemo", X = 0, Y = 15, Width = 52, Height = 7, TabSpacing = 0, MouseHighlightStates = MouseState.None };
        _mainPanel.Add(_tabs);
        _views["tabsDemo"] = _tabs;

        var tabAlpha = new FrameView { Id = "tabAlpha", Title = "Alpha", Width = Dim.Fill(), Height = Dim.Fill(), MouseHighlightStates = MouseState.None };
        tabAlpha.Add(new Label { X = 1, Y = 1, Text = "Tab Alpha content" });
        _tabs.Add(tabAlpha);
        _views["tabAlpha"] = tabAlpha;

        var tabBeta = new FrameView { Id = "tabBeta", Title = "Beta", Width = Dim.Fill(), Height = Dim.Fill(), MouseHighlightStates = MouseState.None };
        tabBeta.Add(new Label { X = 1, Y = 1, Text = "Tab Beta content" });
        _tabs.Add(tabBeta);
        _views["tabBeta"] = tabBeta;

        var wide = new Label { Id = "labelWide", X = 56, Y = 2, Text = "RIGHT-EDGE: horizontal scroll target" };
        _mainPanel.Add(wide);
        _views["labelWide"] = wide;

        var bottom = new Label { Id = "labelBottom", X = 2, Y = 29, Text = "BOTTOM-ROW: vertical scroll target" };
        _mainPanel.Add(bottom);
        _views["labelBottom"] = bottom;

        _sidePanel = new FrameView
        {
            Id = "panelSide",
            Title = "Non-modal side",
            X = Pos.Percent(70) + 1,
            Y = 1,
            Width = Dim.Fill(1),
            Height = 6,
            Visible = false
        };
        Add(_sidePanel);
        _views["panelSide"] = _sidePanel;
        _sidePanel.Add(new Label { X = 1, Y = 1, Text = "Underlying controls remain usable." });
        _sideButton = new Button { Id = "btnSide", Text = "Side action", X = 1, Y = 3, MouseHighlightStates = MouseState.None };
        _sidePanel.Add(_sideButton);
        _views["btnSide"] = _sideButton;

        _eventLine = new Label { X = 0, Y = Pos.AnchorEnd(4), Width = Dim.Fill(), Height = 1 };
        _helpLine = new Label { X = 0, Y = Pos.AnchorEnd(3), Width = Dim.Fill(), Height = 1 };
        _helpLine2 = new Label { X = 0, Y = Pos.AnchorEnd(2), Width = Dim.Fill(), Height = 1 };
        _scrollLine = new Label { X = 0, Y = Pos.AnchorEnd(1), Width = Dim.Fill(), Height = 1 };
        Add(_eventLine, _helpLine, _helpLine2, _scrollLine);
        _helpLine.Text = "Tab focus Enter activate B tab H/J/K/L wheel scroll S select T toggle";
        _helpLine2.Text = "P mixed->checked C content M modal N side Esc close F10 exit";

        action.Accepted += (_, _) => HandleActivate("btnAction");
        change.Accepted += (_, _) =>
        {
            _client.ApplyContentChange("labelStatus");
            _client.ApplyContentChange("listItems");
            SyncFromState();
        };
        quit.Accepted += (_, _) =>
        {
            _client.Activate("btnQuit", EventOrigin.User);
            SyncFromState();
            _app.RequestStop(this);
        };
        _sideButton.Accepted += (_, _) => HandleActivate("btnSide");

        _list.ValueChanged += (_, args) =>
        {
            if (_syncing)
            {
                return;
            }

            if (_client.State.ModalId is not null)
            {
                _client.RecordBlocked("listItems", "modal blocks underlying list selection");
                _syncing = true;
                _list.SelectedItem = _client.GetSelection("listItems");
                _syncing = false;
                RefreshText();
                return;
            }

            _client.SelectItem("listItems", args.NewValue ?? 0, EventOrigin.User);
            SyncFromState();
        };

        _check.ValueChanged += (_, args) =>
        {
            if (_syncing)
            {
                return;
            }

            if (_client.State.ModalId is not null)
            {
                _client.RecordBlocked("checkEnabled", "modal blocks underlying checkbox change");
                _syncing = true;
                _check.Value = ToTerminalCheckState(_client.GetCheck("checkEnabled"));
                _syncing = false;
                RefreshText();
                return;
            }

            var state = args.NewValue switch
            {
                CheckState.Checked => TriState.Checked,
                CheckState.None => TriState.Mixed,
                _ => TriState.Unchecked
            };
            _client.SetCheckState("checkEnabled", state, EventOrigin.User);
            SyncFromState();
        };

        _tabs.ValueChanged += (_, args) =>
        {
            if (_syncing)
            {
                return;
            }

            if (_client.State.ModalId is not null)
            {
                _client.RecordBlocked(args.NewValue?.Id ?? "tabsDemo", "modal blocks underlying tab selection");
                RestoreTabViewWithoutFocus();
                RefreshText();
                return;
            }

            if (args.NewValue?.Id is not string tabId)
            {
                return;
            }

            _client.SelectTab("tabsDemo", tabId, EventOrigin.User);
            SyncFromState();
        };

        _tabs.HasFocusChanged += (_, args) =>
        {
            if (_syncing || _client.State.ModalId is not null || !args.NewValue)
            {
                return;
            }

            // F6 focuses the Tabs group itself, which has no model ID; track the active tab header instead.
            if (_client.GetActiveTab("tabsDemo") is string activeTabId)
            {
                _client.SetFocus(activeTabId, EventOrigin.User);
                RefreshText();
            }
        };

        foreach (var id in new[] { "btnAction", "listItems", "checkEnabled", "btnChange", "tabAlpha", "tabBeta", "btnSide", "btnQuit" })
        {
            _views[id].HasFocusChanged += (_, args) =>
            {
                if (_syncing || _client.State.ModalId is not null || !args.NewValue)
                {
                    return;
                }

                _client.SetFocus(id, EventOrigin.User);
                RefreshText();
            };
        }

        _mainPanel.MouseEvent += (_, mouse) =>
        {
            if (_client.State.ModalId is not null)
            {
                if (mouse.IsWheel || (mouse.Flags & MouseFlags.LeftButtonClicked) != 0)
                {
                    _client.RecordBlocked(mouse.IsWheel ? "wheel" : "pointer", "modal blocks underlying pointer interaction");
                    RefreshText();
                }

                mouse.Handled = true;
                return;
            }

            if (!mouse.IsWheel)
            {
                return;
            }

            if ((mouse.Flags & MouseFlags.WheeledUp) != 0)
            {
                Scroll(0, -1);
            }
            else if ((mouse.Flags & MouseFlags.WheeledDown) != 0)
            {
                Scroll(0, 1);
            }
            else if ((mouse.Flags & MouseFlags.WheeledLeft) != 0)
            {
                Scroll(-1, 0);
            }
            else if ((mouse.Flags & MouseFlags.WheeledRight) != 0)
            {
                Scroll(1, 0);
            }

            mouse.Handled = true;
        };

        _tabs.MouseEvent += (_, mouse) =>
        {
            if (_client.State.ModalId is null || (mouse.Flags & MouseFlags.LeftButtonClicked) == 0)
            {
                return;
            }

            _client.RecordBlocked("tabsDemo", "modal blocks underlying tab pointer input");
            mouse.Handled = true;
            RefreshText();
        };

        MouseEvent += (_, mouse) =>
        {
            if (_client.State.ModalId is null || (mouse.Flags & MouseFlags.LeftButtonClicked) == 0)
            {
                return;
            }

            _client.RecordBlocked("pointer", "modal blocks underlying pointer interaction");
            mouse.Handled = true;
            RefreshText();
        };

        KeyDown += (_, key) => HandleWindowKeyDown(key);
        SyncFromState();
    }

    public void SyncFromState()
    {
        _syncing = true;

        var state = _client.State;
        var scroll = _client.GetScroll("panelMain");
        _innerStatus.Text = _client.Get("labelStatus").Text;
        var modelItems = _client.Get("listItems").Items ?? [];
        if (!_items.SequenceEqual(modelItems))
        {
            _items.Clear();
            foreach (var item in modelItems)
            {
                _items.Add(item);
            }
        }

        _list.SelectedItem = _client.GetSelection("listItems");
        _check.Value = ToTerminalCheckState(_client.GetCheck("checkEnabled"));
        _determinate.Fraction = state.Progress.TryGetValue("progressDeterminate", out var fraction) ? fraction : 0f;
        _indeterminate.Fraction = state.Progress.TryGetValue("progressIndeterminate", out var offset) ? offset : 0f;

        var activeTab = _client.GetActiveTab("tabsDemo");
        if (activeTab is not null && _views.TryGetValue(activeTab, out var tabView) && _tabs.Value != tabView)
        {
            _tabs.Value = tabView;
        }

        if (state.ModalId is null && state.FocusedId is not null && !IsTabFocusId(state.FocusedId)
            && _views.TryGetValue(state.FocusedId, out var focusView)
            && focusView.CanFocus && focusView.Visible && !focusView.HasFocus)
        {
            try
            {
                focusView.SetFocus();
            }
            catch (InvalidOperationException exception)
            {
                _client.RecordBlocked($"focus:{state.FocusedId}", $"Focus exception avoided: {exception.Message}");
            }
        }

        RefreshText();
        foreach (var view in _views.Values)
        {
            view.SetNeedsDraw();
        }

        SetNeedsDraw();
        _syncing = false;
    }

    private void RefreshText()
    {
        var state = _client.State.Snapshot();
        _topStatus.Text = $"focus={state.FocusedId ?? "(none)"} tab={state.ActiveTabId ?? "(none)"} sel={SelectionText()} chk={state.CheckState} idle={state.IdleTick}";
        _scrollLine.Text = $"scroll={state.ScrollX},{state.ScrollY}/36,18 det={state.DeterminateFraction:P0} ind={state.IndeterminateOffset} modal={state.ModalId ?? "none"} side={state.NonModalId ?? "none"}";
        var last = state.LastNotification;
        var visible = _client.State.Notifications.LastOrDefault(
            notification => notification.Kind != NotificationKind.Idle && notification.Kind != NotificationKind.Progress) ?? last;
        _eventLine.Text = visible is null
            ? "LAST: (none)"
            : $"LAST #{visible.Sequence} [{visible.Origin}] {visible.Kind} {visible.ControlId} {visible.From}->{visible.To} - {visible.Detail}";
    }

    private static bool IsTabFocusId(string? id) => id is "tabAlpha" or "tabBeta";

    private static CheckState ToTerminalCheckState(TriState state) => state switch
    {
        TriState.Checked => CheckState.Checked,
        TriState.Mixed => CheckState.None,
        _ => CheckState.UnChecked
    };

    private void RestoreTabViewWithoutFocus()
    {
        var restoreId = _client.GetActiveTab("tabsDemo");
        if (restoreId is null || !_views.TryGetValue(restoreId, out var restoreView) || _tabs.Value == restoreView)
        {
            return;
        }

        _syncing = true;
        _tabs.Value = restoreView;
        _syncing = false;
    }

    private string SelectionText()
    {
        var index = _client.GetSelection("listItems");
        var items = _client.Get("listItems").Items ?? [];
        return index >= 0 && index < items.Count ? $"{index}:{items[index]}" : "(none)";
    }

    private void HandleActivate(string id)
    {
        if (_client.State.ModalId is not null && !IsDescendantOf(id, _client.State.ModalId))
        {
            _client.RecordBlocked(id, "modal panel blocks underlying activation");
        }
        else
        {
            _client.Activate(id, EventOrigin.User);
        }

        SyncFromState();
    }

    private bool IsDescendantOf(string id, string ancestorId)
    {
        var current = _client.Get(id).ParentId;
        while (current is not null)
        {
            if (current == ancestorId)
            {
                return true;
            }

            var spec = _client.Controls.FirstOrDefault(control => control.Id == current);
            current = spec?.ParentId;
        }

        return false;
    }

    private void HandleWindowKeyDown(Key key)
    {
        if (_client.State.ModalId is not null)
        {
            return;
        }

        switch (key.KeyCode)
        {
            case KeyCode.F10:
                HandleActivate("btnQuit");
                _app.RequestStop(this);
                key.Handled = true;
                return;
            case KeyCode.M:
                OpenModal();
                key.Handled = true;
                return;
            case KeyCode.N:
                ToggleNonModal();
                key.Handled = true;
                return;
            case KeyCode.Esc when _client.State.NonModalId is not null:
                CloseNonModal();
                key.Handled = true;
                return;
            case KeyCode.H:
                Scroll(-1, 0);
                key.Handled = true;
                return;
            case KeyCode.L:
                Scroll(1, 0);
                key.Handled = true;
                return;
            case KeyCode.K:
                Scroll(0, -1);
                key.Handled = true;
                return;
            case KeyCode.J:
                Scroll(0, 1);
                key.Handled = true;
                return;
            case KeyCode.B:
                var currentTab = _client.GetActiveTab("tabsDemo");
                var nextTab = currentTab == "tabAlpha" ? "tabBeta" : "tabAlpha";
                _client.SelectTab("tabsDemo", nextTab, EventOrigin.User);
                SyncFromState();
                key.Handled = true;
                return;
            case KeyCode.S:
                _client.SelectNextItem("listItems", EventOrigin.User);
                SyncFromState();
                key.Handled = true;
                return;
            case KeyCode.T:
                _client.ToggleCheck("checkEnabled", EventOrigin.User);
                SyncFromState();
                key.Handled = true;
                return;
            case KeyCode.P:
                _client.SetCheckState("checkEnabled", TriState.Mixed, EventOrigin.Programmatic);
                SyncFromState();
                _app.AddTimeout(TimeSpan.FromMilliseconds(650), () =>
                {
                    if (_client.GetCheck("checkEnabled") == TriState.Mixed)
                    {
                        _client.SetCheckState("checkEnabled", TriState.Checked, EventOrigin.Programmatic);
                        SyncFromState();
                    }

                    return false;
                });
                key.Handled = true;
                return;
            case KeyCode.C:
                _client.ApplyContentChange("labelStatus");
                _client.ApplyContentChange("listItems");
                SyncFromState();
                key.Handled = true;
                return;
        }
    }

    private void Scroll(int dx, int dy)
    {
        var applied = _client.ScrollBy("panelMain", dx, dy, EventOrigin.User);
        if (applied.Dx != 0)
        {
            _mainPanel.ScrollHorizontal(applied.Dx);
        }

        if (applied.Dy != 0)
        {
            _mainPanel.ScrollVertical(applied.Dy);
        }

        SyncFromState();
    }

    private void ToggleNonModal()
    {
        if (_client.State.NonModalId is not null)
        {
            CloseNonModal();
            return;
        }

        _client.OpenPanel("panelSide", modal: false, EventOrigin.User);
        _sidePanel.Visible = true;
        _sidePanel.Layout();
        _sideButton.SetFocus();
        SyncFromState();
    }

    private void CloseNonModal()
    {
        _client.ClosePanel("panelSide", FocusRecovery.Restore, EventOrigin.User);
        _sidePanel.Visible = false;
        SyncFromState();
    }

    private void OpenModal()
    {
        _client.OpenPanel("panelModal", modal: true, EventOrigin.User);
        RefreshText();
        SetNeedsDraw();
        Dialog? dialog = null;

        try
        {
            dialog = new Dialog { Title = "MODAL — underlying controls blocked", X = 10, Y = 14, Width = 56, Height = 9 };
            dialog.Add(new Label { X = 1, Y = 1, Text = "Try Tab/Enter/S: underlying controls stay blocked." });
            var blockedLabel = new Label { X = 1, Y = 3, Text = "Blocked attempts: 0" };
            dialog.Add(blockedLabel);
            dialog.AddButton(new Button { Id = "btnCloseModal", Text = "Close modal", IsDefault = true });
            dialog.KeyDown += (_, key) =>
            {
                if (key.KeyCode == KeyCode.Esc)
                {
                    return;
                }

                _client.RecordBlocked(key.AsGrapheme, "modal blocks underlying key input");
                blockedLabel.Text = $"Blocked attempts: {_client.State.Notifications.Count(notification => notification.Kind == NotificationKind.Blocked)}";
                blockedLabel.SetNeedsDraw();
                RefreshText();
                key.Handled = true;
            };

            _app.Run(dialog);
        }
        finally
        {
            if (_client.State.ModalId == "panelModal")
            {
                _client.ClosePanel("panelModal", FocusRecovery.Restore, EventOrigin.User);
            }

            dialog?.Dispose();
            SyncFromState();
        }
    }
}
