namespace UiModel;

public sealed class UiState
{
    public string? FocusedId { get; set; }

    public string? ModalId { get; set; }

    public string? NonModalId { get; set; }

    public int IdleTick { get; set; }

    public string UpdateText { get; set; } = "Idle tick 0 — no input received";

    public Notification? LastNotification { get; set; }

    public Dictionary<string, string?> ActiveTab { get; } = new();

    public Dictionary<string, int> Selection { get; } = new();

    public Dictionary<string, (int X, int Y)> Scroll { get; } = new();

    public Dictionary<string, TriState> Checks { get; } = new();

    public Dictionary<string, float> Progress { get; } = new();

    public Dictionary<string, int> Indeterminate { get; } = new();

    public Dictionary<string, string?> SavedFocusBeforePanel { get; } = new();

    public List<Notification> Notifications { get; } = new();

    public UiSnapshot Snapshot()
    {
        Scroll.TryGetValue("panelMain", out var scroll);
        Checks.TryGetValue("checkEnabled", out var check);
        Progress.TryGetValue("progressDeterminate", out var determinate);
        Indeterminate.TryGetValue("progressIndeterminate", out var indeterminate);
        Selection.TryGetValue("listItems", out var selected);
        ActiveTab.TryGetValue("tabsDemo", out var tab);

        return new UiSnapshot(
            FocusedId,
            tab,
            selected,
            scroll.X,
            scroll.Y,
            check,
            determinate,
            indeterminate,
            IdleTick,
            UpdateText,
            ModalId,
            NonModalId,
            LastNotification);
    }
}
