namespace UiModel;

public enum ControlKind
{
    Button,
    Label,
    List,
    CheckBox,
    Panel,
    Group,
    Tabs,
    Progress
}

public enum LayoutDirection
{
    Horizontal,
    Vertical
}

public enum EventOrigin
{
    User,
    Programmatic
}

public enum TriState
{
    Unchecked,
    Checked,
    Mixed
}

public enum NotificationKind
{
    Focus,
    Activate,
    Selection,
    Check,
    Scroll,
    Tab,
    Progress,
    Idle,
    PanelOpened,
    PanelClosed,
    Blocked,
    ContentChanged
}

public enum FocusRecovery
{
    Restore,
    Fallback,
    Empty
}

public sealed record ControlSpec(
    string Id,
    ControlKind Kind,
    string Text,
    string? ParentId = null,
    LayoutDirection Layout = LayoutDirection.Vertical,
    int ViewportWidth = 0,
    int ViewportHeight = 0,
    int ContentWidth = 0,
    int ContentHeight = 0,
    IReadOnlyList<string>? Items = null);

public sealed record Notification(
    int Sequence,
    NotificationKind Kind,
    string ControlId,
    EventOrigin Origin,
    string From,
    string To,
    string Detail);

public sealed record UiSnapshot(
    string? FocusedId,
    string? ActiveTabId,
    int SelectedIndex,
    int ScrollX,
    int ScrollY,
    TriState CheckState,
    float DeterminateFraction,
    int IndeterminateOffset,
    int IdleTick,
    string UpdateText,
    string? ModalId,
    string? NonModalId,
    Notification? LastNotification);
