namespace UiModel;

public sealed class UiClient
{
    public const string FallbackFocusId = "btnQuit";

    private static readonly string[] InitialItems =
    [
        "Alpha",
        "Beta",
        "Gamma",
        "Delta",
        "Epsilon",
        "Zeta"
    ];

    private readonly List<ControlSpec> _controls;
    private readonly Dictionary<string, ControlSpec> _byId;
    private readonly HashSet<string> _unavailable = new();
    private readonly List<string> _focusOrder =
    [
        "btnAction",
        "listItems",
        "checkEnabled",
        "btnChange",
        "tabAlpha",
        "tabBeta",
        "btnSide",
        FallbackFocusId
    ];

    private int _sequence;

    public UiClient()
    {
        _controls =
        [
            new ControlSpec("panelMain", ControlKind.Panel, "Main panel", null, LayoutDirection.Vertical, 54, 14, 90, 32),
            new ControlSpec("groupForm", ControlKind.Group, "groupForm", "panelMain", LayoutDirection.Vertical),
            new ControlSpec("labelStatus", ControlKind.Label, "Status: ready", "groupForm", LayoutDirection.Horizontal),
            new ControlSpec("btnAction", ControlKind.Button, "Action", "groupForm", LayoutDirection.Horizontal),
            new ControlSpec("checkEnabled", ControlKind.CheckBox, "Enabled", "groupForm", LayoutDirection.Horizontal),
            new ControlSpec("btnChange", ControlKind.Button, "Change content", "groupForm", LayoutDirection.Horizontal),
            new ControlSpec("listItems", ControlKind.List, "Items", "groupForm", LayoutDirection.Vertical, Items: InitialItems),
            new ControlSpec("tabsDemo", ControlKind.Tabs, "Tabs", "panelMain", LayoutDirection.Horizontal),
            new ControlSpec("tabAlpha", ControlKind.Group, "Alpha", "tabsDemo", LayoutDirection.Vertical),
            new ControlSpec("tabBeta", ControlKind.Group, "Beta", "tabsDemo", LayoutDirection.Vertical),
            new ControlSpec("progressDeterminate", ControlKind.Progress, "Determinate", "groupForm", LayoutDirection.Horizontal),
            new ControlSpec("progressIndeterminate", ControlKind.Progress, "Indeterminate", "groupForm", LayoutDirection.Horizontal),
            new ControlSpec("labelWide", ControlKind.Label, "Wide content at column 60", "panelMain", LayoutDirection.Horizontal),
            new ControlSpec("labelBottom", ControlKind.Label, "Bottom content at row 28", "panelMain", LayoutDirection.Horizontal),
            new ControlSpec("panelSide", ControlKind.Panel, "Non-modal side", "panelMain", LayoutDirection.Vertical, 20, 10, 20, 10),
            new ControlSpec("btnSide", ControlKind.Button, "Side action", "panelSide", LayoutDirection.Horizontal),
            new ControlSpec("panelModal", ControlKind.Panel, "Modal", null, LayoutDirection.Vertical, 40, 8, 40, 8),
            new ControlSpec("btnCloseModal", ControlKind.Button, "Close modal", "panelModal", LayoutDirection.Horizontal),
            new ControlSpec("btnQuit", ControlKind.Button, "Exit", "panelMain", LayoutDirection.Horizontal)
        ];

        _byId = _controls.ToDictionary(control => control.Id);

        State.FocusedId = "btnAction";
        State.ActiveTab["tabsDemo"] = "tabAlpha";
        State.Selection["listItems"] = 0;
        State.Scroll["panelMain"] = (0, 0);
        State.Checks["checkEnabled"] = TriState.Unchecked;
        State.Progress["progressDeterminate"] = 0.1f;
        State.Progress["progressIndeterminate"] = 0f;
        State.Indeterminate["progressIndeterminate"] = 0;
    }

    public UiState State { get; } = new();

    public IReadOnlyList<ControlSpec> Controls => _controls;

    public IEnumerable<string> FocusOrder => _focusOrder;

    public ControlSpec Get(string id) => _byId[id];

    public bool IsAvailable(string id) => _byId.ContainsKey(id) && !_unavailable.Contains(id);

    public bool IsFocusable(string id) =>
        IsAvailable(id)
        && (Get(id).Kind is ControlKind.Button or ControlKind.List or ControlKind.CheckBox
            || id is "tabAlpha" or "tabBeta");

    public void SetUnavailable(string id, bool unavailable)
    {
        if (unavailable)
        {
            _unavailable.Add(id);
        }
        else
        {
            _unavailable.Remove(id);
        }
    }

    public TriState GetCheck(string id) => State.Checks.TryGetValue(id, out var value) ? value : TriState.Unchecked;

    public (int X, int Y) GetScroll(string id) =>
        State.Scroll.TryGetValue(id, out var value) ? value : (0, 0);

    public string? GetActiveTab(string id) =>
        State.ActiveTab.TryGetValue(id, out var value) ? value : null;

    public int GetSelection(string id) =>
        State.Selection.TryGetValue(id, out var value) ? value : -1;

    public bool SetFocus(string id, EventOrigin origin)
    {
        if (!IsFocusable(id))
        {
            return false;
        }

        if (!IsAllowed(id))
        {
            return false;
        }

        var previous = State.FocusedId;
        State.FocusedId = id;
        if (id is "tabAlpha" or "tabBeta")
        {
            State.ActiveTab["tabsDemo"] = id;
        }

        if (previous != id)
        {
            Emit(NotificationKind.Focus, id, origin, previous ?? "(none)", id, "Focus moved");
        }

        return true;
    }

    public bool AdvanceFocus(int delta, EventOrigin origin)
    {
        if (State.ModalId is not null)
        {
            var modalCandidates = _controls
                .Where(control => IsFocusable(control.Id) && IsDescendantOf(control.Id, State.ModalId))
                .Select(control => control.Id)
                .ToList();

            if (modalCandidates.Count == 0)
            {
                RecordBlocked("focus", "modal panel blocks underlying focus");
                return false;
            }

            var modalIndex = modalCandidates.IndexOf(State.FocusedId ?? string.Empty);
            var nextModal = modalCandidates[(modalIndex + delta + modalCandidates.Count) % modalCandidates.Count];
            return SetFocus(nextModal, origin);
        }

        var candidates = _focusOrder.Where(IsFocusable).ToList();
        if (candidates.Count == 0)
        {
            State.FocusedId = null;
            Emit(NotificationKind.Focus, "(none)", origin, State.FocusedId ?? "(none)", "(none)", "No focusable controls");
            return true;
        }

        var index = candidates.IndexOf(State.FocusedId ?? string.Empty);
        var nextIndex = index < 0
            ? (delta > 0 ? 0 : candidates.Count - 1)
            : (index + delta + candidates.Count) % candidates.Count;
        return SetFocus(candidates[nextIndex], origin);
    }

    public bool Activate(string id, EventOrigin origin)
    {
        if (!IsAvailable(id) || !IsAllowed(id))
        {
            return false;
        }

        var previous = Get(id).Text;
        Emit(NotificationKind.Activate, id, origin, previous, previous, $"Activated {previous}");
        return true;
    }

    public bool SelectItem(string id, int index, EventOrigin origin)
    {
        if (!IsAvailable(id) || !IsAllowed(id))
        {
            return false;
        }

        var spec = Get(id);
        var itemCount = spec.Items?.Count ?? 0;
        if (itemCount == 0)
        {
            return false;
        }

        var clamped = Math.Clamp(index, 0, itemCount - 1);
        var previous = GetSelection(id);
        State.Selection[id] = clamped;
        Emit(NotificationKind.Selection, id, origin, ItemText(spec, previous), ItemText(spec, clamped), "Single selection");
        return true;
    }

    public bool SelectNextItem(string id, EventOrigin origin) =>
        SelectItem(id, GetSelection(id) + 1, origin);

    public bool SetCheckState(string id, TriState state, EventOrigin origin)
    {
        if (!IsAvailable(id) || !IsAllowed(id))
        {
            return false;
        }

        var previous = GetCheck(id);
        State.Checks[id] = state;
        Emit(NotificationKind.Check, id, origin, previous.ToString(), state.ToString(),
            state == TriState.Checked || previous == TriState.Checked ? "Activation" : "State change");
        return true;
    }

    public bool ToggleCheck(string id, EventOrigin origin)
    {
        var next = GetCheck(id) == TriState.Checked ? TriState.Unchecked : TriState.Checked;
        return SetCheckState(id, next, origin);
    }

    public (int Dx, int Dy) ScrollBy(string id, int dx, int dy, EventOrigin origin)
    {
        if (!IsAvailable(id) || !IsAllowed(id))
        {
            return (0, 0);
        }

        var spec = Get(id);
        var current = GetScroll(id);
        var maxX = Math.Max(0, spec.ContentWidth - spec.ViewportWidth);
        var maxY = Math.Max(0, spec.ContentHeight - spec.ViewportHeight);
        var nextX = Math.Clamp(current.X + dx, 0, maxX);
        var nextY = Math.Clamp(current.Y + dy, 0, maxY);
        var appliedX = nextX - current.X;
        var appliedY = nextY - current.Y;
        State.Scroll[id] = (nextX, nextY);
        Emit(NotificationKind.Scroll, id, origin, $"{current.X},{current.Y}", $"{nextX},{nextY}",
            $"Applied {appliedX},{appliedY}");
        return (appliedX, appliedY);
    }

    public bool SelectTab(string containerId, string tabId, EventOrigin origin)
    {
        if (!IsAvailable(tabId) || !IsAllowed(tabId))
        {
            return false;
        }

        var previous = GetActiveTab(containerId);
        State.ActiveTab[containerId] = tabId;
        SetFocus(tabId, origin);
        Emit(NotificationKind.Tab, containerId, origin, previous ?? "(none)", tabId, "Tab selected");
        return true;
    }

    public void AdvanceIdle(EventOrigin origin)
    {
        State.IdleTick += 1;
        State.Progress["progressDeterminate"] = (State.IdleTick % 10) / 10f;
        var offset = State.IdleTick % 8;
        State.Indeterminate["progressIndeterminate"] = offset;
        State.UpdateText = $"Idle tick {State.IdleTick} — no input received";
        Emit(NotificationKind.Idle, "progressDeterminate", origin,
            (State.IdleTick - 1).ToString(), State.IdleTick.ToString(), State.UpdateText);
        Emit(NotificationKind.Progress, "progressIndeterminate", origin,
            (offset - 1).ToString(), offset.ToString(), "Indeterminate advances without input");
    }

    public bool ApplyContentChange(string id)
    {
        if (!IsAvailable(id))
        {
            return false;
        }

        var spec = Get(id);
        var revision = spec.Text.Contains("rev2", StringComparison.Ordinal) ? "rev3" : "rev2";
        var newText = $"{spec.Text.Split(" [rev", StringSplitOptions.None)[0]} [{revision}]";
        IReadOnlyList<string>? newItems = spec.Items is null
            ? null
            : spec.Items.Select((item, index) => index == 0 ? $"{item} ({revision})" : item).ToArray();
        var updated = spec with { Text = newText, Items = newItems };
        Replace(updated);
        Emit(NotificationKind.ContentChanged, id, EventOrigin.Programmatic, spec.Text, newText,
            "Same logical controls; state untouched");
        return true;
    }

    public bool OpenPanel(string panelId, bool modal, EventOrigin origin)
    {
        if (!IsAvailable(panelId))
        {
            return false;
        }

        State.SavedFocusBeforePanel[panelId] = State.FocusedId;
        if (modal)
        {
            State.ModalId = panelId;
        }
        else
        {
            State.NonModalId = panelId;
        }

        Emit(NotificationKind.PanelOpened, panelId, origin, State.FocusedId ?? "(none)", panelId,
            modal ? "Modal panel opened" : "Non-modal panel opened");
        return true;
    }

    public bool ClosePanel(string panelId, FocusRecovery recovery, EventOrigin origin)
    {
        if (State.ModalId != panelId && State.NonModalId != panelId)
        {
            return false;
        }

        State.SavedFocusBeforePanel.TryGetValue(panelId, out var saved);
        var eligible = saved is not null && IsFocusable(saved);
        string? next;
        var reason = recovery switch
        {
            FocusRecovery.Restore when eligible => "Restored eligible prior focus",
            FocusRecovery.Fallback => "Used agreed fallback",
            FocusRecovery.Empty => "Left focus empty",
            _ => "Prior focus ineligible; used agreed fallback"
        };

        next = recovery switch
        {
            FocusRecovery.Restore when eligible => saved,
            FocusRecovery.Empty => null,
            _ when IsFocusable(FallbackFocusId) => FallbackFocusId,
            _ => null
        };

        if (State.ModalId == panelId)
        {
            State.ModalId = null;
        }

        if (State.NonModalId == panelId)
        {
            State.NonModalId = null;
        }

        var previous = State.FocusedId;
        State.FocusedId = next;
        Emit(NotificationKind.PanelClosed, panelId, origin, previous ?? "(none)", next ?? "(none)", reason);
        return true;
    }

    public void RecordBlocked(string attempted, string reason) =>
        Emit(NotificationKind.Blocked, attempted, EventOrigin.User, State.FocusedId ?? "(none)", "(none)", reason);

    private bool IsAllowed(string id)
    {
        if (!IsAvailable(id))
        {
            return false;
        }

        if (State.ModalId is null || id == State.ModalId || IsDescendantOf(id, State.ModalId))
        {
            return true;
        }

        RecordBlocked(id, "Modal panel blocks underlying interaction");
        return false;
    }

    private bool IsDescendantOf(string id, string? ancestorId)
    {
        var current = Get(id).ParentId;
        while (current is not null)
        {
            if (current == ancestorId)
            {
                return true;
            }

            current = _byId.TryGetValue(current, out var parent) ? parent.ParentId : null;
        }

        return false;
    }

    private string ItemText(ControlSpec spec, int index) =>
        index >= 0 && index < (spec.Items?.Count ?? 0) ? spec.Items![index] : "(none)";

    private void Replace(ControlSpec updated)
    {
        var index = _controls.FindIndex(control => control.Id == updated.Id);
        _controls[index] = updated;
        _byId[updated.Id] = updated;
    }

    private Notification Emit(
        NotificationKind kind,
        string controlId,
        EventOrigin origin,
        string from,
        string to,
        string detail)
    {
        var notification = new Notification(++_sequence, kind, controlId, origin, from, to, detail);
        State.Notifications.Add(notification);
        if (State.Notifications.Count > 80)
        {
            State.Notifications.RemoveAt(0);
        }

        State.LastNotification = notification;
        return notification;
    }
}
