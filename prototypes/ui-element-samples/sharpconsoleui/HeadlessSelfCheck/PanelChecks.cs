using UiModel;

namespace HeadlessSelfCheck;

// Existing model-only scenarios; no native controls or terminal initialization.
internal static class PanelChecks
{
    public static void Run(CheckReport report)
    {
        report.Run(
            "H-V3-modal-block",
            "Open modal panel; Activate(btnAction); SetFocus(listItems); AdvanceFocus(+1).",
            "Underlying activation and focus attempts return false and emit User Blocked events; focus may advance only to modal descendant btnCloseModal.",
            () =>
            {
                var client = new UiClient();
                client.SetFocus("btnAction", EventOrigin.User);
                client.OpenPanel("panelModal", modal: true, EventOrigin.User);
                var activated = client.Activate("btnAction", EventOrigin.User);
                var underlyingFocus = client.SetFocus("listItems", EventOrigin.User);
                var focused = client.AdvanceFocus(1, EventOrigin.User);
                var blocked = client.State.Notifications.Where(notification => notification.Kind == NotificationKind.Blocked).ToArray();
                var actual = $"activate={activated}; underlyingFocus={underlyingFocus}; advanceFocus={focused}; focus={client.State.FocusedId}; blockedCount={blocked.Length}; origins={string.Join(",", blocked.Select(n => n.Origin))}";
                var pass = !activated && !underlyingFocus && focused && client.State.FocusedId == "btnCloseModal"
                    && blocked.Length == 2 && blocked.All(notification => notification.Origin == EventOrigin.User);
                return (pass, actual);
            });

        report.Run(
            "H-V3-nonmodal-permits",
            "Open non-modal panel; Activate(btnSide).",
            "Activation returns true and emits a User Activate event for btnSide.",
            () =>
            {
                var client = new UiClient();
                client.OpenPanel("panelSide", modal: false, EventOrigin.User);
                var activated = client.Activate("btnSide", EventOrigin.User);
                var last = client.State.LastNotification!;
                var actual = $"activate={activated}; nonModal={client.State.NonModalId}; last={last.Kind}/{last.Origin}/{last.ControlId}";
                var pass = activated && client.State.NonModalId == "panelSide"
                    && last.Kind == NotificationKind.Activate && last.Origin == EventOrigin.User && last.ControlId == "btnSide";
                return (pass, actual);
            });

        report.Run(
            "H-V3-restore",
            "Focus listItems; open modal; close with FocusRecovery.Restore.",
            "Focus returns to listItems; PanelClosed event records eligible prior focus restoration.",
            () =>
            {
                var client = new UiClient();
                client.SetFocus("listItems", EventOrigin.User);
                client.OpenPanel("panelModal", modal: true, EventOrigin.User);
                var closed = client.ClosePanel("panelModal", FocusRecovery.Restore, EventOrigin.User);
                var last = client.State.LastNotification!;
                var actual = $"closed={closed}; focus={client.State.FocusedId}; modal={client.State.ModalId ?? "(none)"}; last={last.Kind}/{last.To}/{last.Detail}";
                var pass = closed && client.State.FocusedId == "listItems" && client.State.ModalId is null
                    && last.Kind == NotificationKind.PanelClosed && last.To == "listItems";
                return (pass, actual);
            });

        report.Run(
            "H-V3-fallback",
            "Focus btnAction; mark it unavailable; open modal; close with FocusRecovery.Fallback.",
            "Focus moves to agreed fallback btnQuit; PanelClosed event records fallback use.",
            () =>
            {
                var client = new UiClient();
                client.SetFocus("btnAction", EventOrigin.User);
                client.SetUnavailable("btnAction", true);
                client.OpenPanel("panelModal", modal: true, EventOrigin.User);
                var closed = client.ClosePanel("panelModal", FocusRecovery.Fallback, EventOrigin.User);
                var last = client.State.LastNotification!;
                var actual = $"closed={closed}; focus={client.State.FocusedId}; last={last.Kind}/{last.To}/{last.Detail}";
                var pass = closed && client.State.FocusedId == UiClient.FallbackFocusId
                    && last.Kind == NotificationKind.PanelClosed && last.To == UiClient.FallbackFocusId;
                return (pass, actual);
            });

        report.Run(
            "H-V3-empty",
            "Focus listItems; open non-modal panel; close with FocusRecovery.Empty.",
            "Focus is null and PanelClosed event records an empty focus result.",
            () =>
            {
                var client = new UiClient();
                client.SetFocus("listItems", EventOrigin.User);
                client.OpenPanel("panelSide", modal: false, EventOrigin.User);
                var closed = client.ClosePanel("panelSide", FocusRecovery.Empty, EventOrigin.User);
                var last = client.State.LastNotification!;
                var actual = $"closed={closed}; focus={client.State.FocusedId ?? "(none)"}; last={last.Kind}/{last.To}/{last.Detail}";
                var pass = closed && client.State.FocusedId is null
                    && last.Kind == NotificationKind.PanelClosed && last.To == "(none)";
                return (pass, actual);
            });
    }
}
