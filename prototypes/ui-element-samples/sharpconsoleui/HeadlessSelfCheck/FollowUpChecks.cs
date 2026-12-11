using UiModel;

namespace HeadlessSelfCheck;

// Existing model-only scenarios; no native controls or terminal initialization.
internal static class FollowUpChecks
{
    public static void Run(CheckReport report)
    {
        report.Run(
            "R2-wheel-scroll",
            "Map wheel down/right/up/left through ScrollBy, the same model path used by H/J/K/L.",
            "Scroll moves 0,0 -> 0,1 -> 1,1 -> 1,0 -> 0,0 with User origin on all four events.",
            () =>
            {
                var client = new UiClient();
                client.ScrollBy("panelMain", 0, 1, EventOrigin.User);
                var down = client.GetScroll("panelMain");
                client.ScrollBy("panelMain", 1, 0, EventOrigin.User);
                var right = client.GetScroll("panelMain");
                client.ScrollBy("panelMain", 0, -1, EventOrigin.User);
                var up = client.GetScroll("panelMain");
                client.ScrollBy("panelMain", -1, 0, EventOrigin.User);
                var left = client.GetScroll("panelMain");
                var events = client.State.Notifications.Where(notification => notification.Kind == NotificationKind.Scroll).ToArray();
                var actual = $"down={down.X},{down.Y}; right={right.X},{right.Y}; up={up.X},{up.Y}; left={left.X},{left.Y}; events={events.Length}; origins={string.Join(",", events.Select(e => e.Origin))}";
                var pass = down == (0, 1) && right == (1, 1) && up == (1, 0) && left == (0, 0)
                    && events.Length == 4 && events.All(e => e.Origin == EventOrigin.User);
                return (pass, actual);
            });

        report.Run(
            "R2-list-clicks-beta-tab",
            "Select Alpha, Beta and Gamma in the list, then select tabBeta.",
            "Model focus and active tab become tabBeta; no btnQuit activation is recorded.",
            () =>
            {
                var client = new UiClient();
                client.SetFocus("listItems", EventOrigin.User);
                client.SelectItem("listItems", 0, EventOrigin.User);
                client.SelectItem("listItems", 1, EventOrigin.User);
                client.SelectItem("listItems", 2, EventOrigin.User);
                client.SelectTab("tabsDemo", "tabBeta", EventOrigin.User);
                var quitActivations = client.State.Notifications.Count(notification => notification.Kind == NotificationKind.Activate && notification.ControlId == "btnQuit");
                var last = client.State.LastNotification!;
                var actual = $"focus={client.State.FocusedId}; tab={client.GetActiveTab("tabsDemo")}; selection={client.GetSelection("listItems")}; quitActivations={quitActivations}; last={last.Kind}/{last.ControlId}";
                var pass = client.State.FocusedId == "tabBeta"
                    && client.GetActiveTab("tabsDemo") == "tabBeta"
                    && client.GetSelection("listItems") == 2
                    && quitActivations == 0
                    && last.Kind == NotificationKind.Tab;
                return (pass, actual);
            });

        report.Run(
            "R2-keyboard-tab-nav",
            "AdvanceFocus four times from btnAction, then once more.",
            "Focus order reaches tabAlpha then tabBeta and tab state follows focus.",
            () =>
            {
                var client = new UiClient();
                client.SetFocus("btnAction", EventOrigin.User);
                for (var index = 0; index < 4; index++)
                {
                    client.AdvanceFocus(1, EventOrigin.User);
                }

                var firstTabFocus = client.State.FocusedId;
                var firstTabState = client.GetActiveTab("tabsDemo");
                client.AdvanceFocus(1, EventOrigin.User);
                var secondTabFocus = client.State.FocusedId;
                var secondTabState = client.GetActiveTab("tabsDemo");
                var actual = $"order={string.Join(",", client.FocusOrder)}; first={firstTabFocus}/{firstTabState}; second={secondTabFocus}/{secondTabState}";
                var pass = firstTabFocus == "tabAlpha" && firstTabState == "tabAlpha"
                    && secondTabFocus == "tabBeta" && secondTabState == "tabBeta";
                return (pass, actual);
            });

        report.Run(
            "R2-p-model-event",
            "Set checkbox Mixed then Checked with Programmatic origin.",
            "Last non-idle event is Check Mixed->Checked with Programmatic origin.",
            () =>
            {
                var client = new UiClient();
                client.SetCheckState("checkEnabled", TriState.Mixed, EventOrigin.Programmatic);
                client.SetCheckState("checkEnabled", TriState.Checked, EventOrigin.Programmatic);
                client.AdvanceIdle(EventOrigin.Programmatic);
                var visible = client.State.Notifications.Last(notification => notification.Kind != NotificationKind.Idle && notification.Kind != NotificationKind.Progress);
                var actual = $"lastNonIdle={visible.Kind}/{visible.Origin}/{visible.From}->{visible.To}; check={client.GetCheck("checkEnabled")}";
                var pass = visible.Kind == NotificationKind.Check && visible.Origin == EventOrigin.Programmatic
                    && visible.From == "Mixed" && visible.To == "Checked"
                    && client.GetCheck("checkEnabled") == TriState.Checked;
                return (pass, actual);
            });

        report.Run(
            "R3-p-two-step",
            "Set Mixed programmatically, then set Checked after a delayed UI timeout.",
            "Intermediate state is Mixed and final state is Checked with Programmatic Mixed->Checked notification.",
            () =>
            {
                var client = new UiClient();
                client.SetCheckState("checkEnabled", TriState.Mixed, EventOrigin.Programmatic);
                var intermediate = client.GetCheck("checkEnabled");
                client.SetCheckState("checkEnabled", TriState.Checked, EventOrigin.Programmatic);
                var finalEvent = client.State.LastNotification!;
                var actual = $"intermediate={intermediate}; final={client.GetCheck("checkEnabled")}; last={finalEvent.Kind}/{finalEvent.Origin}/{finalEvent.From}->{finalEvent.To}";
                var pass = intermediate == TriState.Mixed
                    && client.GetCheck("checkEnabled") == TriState.Checked
                    && finalEvent.Kind == NotificationKind.Check && finalEvent.Origin == EventOrigin.Programmatic
                    && finalEvent.From == "Mixed" && finalEvent.To == "Checked";
                return (pass, actual);
            });

        report.Run(
            "R3-modal-close-repeat",
            "Open and close the modal twice.",
            "Modal state is null after each close and two PanelClosed events are recorded.",
            () =>
            {
                var client = new UiClient();
                client.OpenPanel("panelModal", modal: true, EventOrigin.User);
                client.ClosePanel("panelModal", FocusRecovery.Restore, EventOrigin.User);
                var first = client.State.ModalId;
                client.OpenPanel("panelModal", modal: true, EventOrigin.User);
                client.ClosePanel("panelModal", FocusRecovery.Restore, EventOrigin.User);
                var closed = client.State.Notifications.Count(notification => notification.Kind == NotificationKind.PanelClosed && notification.ControlId == "panelModal");
                var actual = $"first={first ?? "(none)"}; second={client.State.ModalId ?? "(none)"}; closedEvents={closed}";
                var pass = first is null && client.State.ModalId is null && closed == 2;
                return (pass, actual);
            });

        report.Run(
            "R3-modal-blocks-tab",
            "Open modal, then try SelectTab(tabBeta).",
            "Selection returns false, tab remains tabAlpha, and a User Blocked event is recorded.",
            () =>
            {
                var client = new UiClient();
                client.OpenPanel("panelModal", modal: true, EventOrigin.User);
                var selected = client.SelectTab("tabsDemo", "tabBeta", EventOrigin.User);
                var blocked = client.State.Notifications.Last(notification => notification.Kind == NotificationKind.Blocked);
                var actual = $"selected={selected}; tab={client.GetActiveTab("tabsDemo")}; blocked={blocked.Origin}/{blocked.ControlId}/{blocked.Detail}";
                var pass = !selected && client.GetActiveTab("tabsDemo") == "tabAlpha"
                    && blocked.Origin == EventOrigin.User && blocked.ControlId == "tabBeta";
                return (pass, actual);
            });
    }
}
