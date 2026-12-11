using UiModel;

namespace HeadlessSelfCheck;

// Existing model-only scenarios; no native controls or terminal initialization.
internal static class StateAndEventChecks
{
    public static void Run(CheckReport report)
    {
        report.Run(
            "H-V4",
            "Focus listItems; select Gamma; select tabBeta; scroll panelMain to (5,4); change labelStatus and listItems content.",
            "Focus, tab, single selection and scroll are unchanged after both content changes; ContentChanged events are emitted.",
            () =>
            {
                var client = new UiClient();
                client.SetFocus("listItems", EventOrigin.User);
                client.SelectItem("listItems", 2, EventOrigin.User);
                client.SelectTab("tabsDemo", "tabBeta", EventOrigin.User);
                client.ScrollBy("panelMain", 5, 4, EventOrigin.User);
                var before = client.State.Snapshot();
                var changedLabel = client.ApplyContentChange("labelStatus");
                var changedList = client.ApplyContentChange("listItems");
                var after = client.State.Snapshot();
                var events = client.State.Notifications.Where(notification => notification.Kind == NotificationKind.ContentChanged).ToArray();
                var actual = $"before=[{Format(before)}]; after=[{Format(after)}]; changed={changedLabel},{changedList}; contentEvents={events.Length}; lastText={client.Get("labelStatus").Text}";
                var pass = changedLabel && changedList
                    && before.FocusedId == after.FocusedId
                    && before.ActiveTabId == after.ActiveTabId
                    && before.SelectedIndex == after.SelectedIndex
                    && before.ScrollX == after.ScrollX && before.ScrollY == after.ScrollY
                    && events.Length == 2
                    && client.Get("labelStatus").Text.Contains("rev2", StringComparison.Ordinal);
                return (pass, actual);
            });

        report.Run(
            "H-V5-events",
            "User toggle check; programmatic set Mixed then Checked.",
            "User event is Unchecked -> Checked with User origin; programmatic Mixed -> Checked event has Programmatic origin.",
            () =>
            {
                var client = new UiClient();
                client.ToggleCheck("checkEnabled", EventOrigin.User);
                var userEvent = client.State.LastNotification!;
                client.SetCheckState("checkEnabled", TriState.Mixed, EventOrigin.Programmatic);
                client.SetCheckState("checkEnabled", TriState.Checked, EventOrigin.Programmatic);
                var programmaticEvent = client.State.LastNotification!;
                var actual = $"user={userEvent.Kind}/{userEvent.Origin}/{userEvent.From}->{userEvent.To}/{userEvent.Detail}; programmatic={programmaticEvent.Kind}/{programmaticEvent.Origin}/{programmaticEvent.From}->{programmaticEvent.To}/{programmaticEvent.Detail}";
                var pass = userEvent.Kind == NotificationKind.Check && userEvent.Origin == EventOrigin.User
                    && userEvent.From == "Unchecked" && userEvent.To == "Checked"
                    && programmaticEvent.Kind == NotificationKind.Check && programmaticEvent.Origin == EventOrigin.Programmatic
                    && programmaticEvent.From == "Mixed" && programmaticEvent.To == "Checked"
                    && programmaticEvent.Detail == "Activation";
                return (pass, actual);
            });

        report.Run(
            "H-V5-single-selection",
            "SelectItem(listItems, 4); SelectNextItem(listItems) twice.",
            "Selection ends at the last item (5) with one integer selection value; each change emits a Selection event.",
            () =>
            {
                var client = new UiClient();
                client.SelectItem("listItems", 4, EventOrigin.User);
                client.SelectNextItem("listItems", EventOrigin.User);
                client.SelectNextItem("listItems", EventOrigin.User);
                var selectionEvents = client.State.Notifications.Count(notification => notification.Kind == NotificationKind.Selection);
                var actual = $"selection={client.GetSelection("listItems")}; selectionValues={client.State.Selection.Count}; events={selectionEvents}; last={client.State.LastNotification!.From}->{client.State.LastNotification!.To}";
                var pass = client.GetSelection("listItems") == 5
                    && client.State.Selection.Count == 1
                    && selectionEvents == 3;
                return (pass, actual);
            });

        report.Run(
            "H-V6-idle",
            "AdvanceIdle(Programmatic) three times with no user input.",
            "Tick=3, determinate=0.3, indeterminate=3, update text reports tick 3; Idle and Progress events use Programmatic origin.",
            () =>
            {
                var client = new UiClient();
                for (var index = 0; index < 3; index++)
                {
                    client.AdvanceIdle(EventOrigin.Programmatic);
                }

                var snapshot = client.State.Snapshot();
                var idleEvents = client.State.Notifications.Where(notification => notification.Kind == NotificationKind.Idle).ToArray();
                var progressEvents = client.State.Notifications.Where(notification => notification.Kind == NotificationKind.Progress).ToArray();
                var actual = $"tick={snapshot.IdleTick}; determinate={snapshot.DeterminateFraction:F1}; indeterminate={snapshot.IndeterminateOffset}; text={snapshot.UpdateText}; idle={idleEvents.Length}/{string.Join(",", idleEvents.Select(e => e.Origin))}; progress={progressEvents.Length}/{string.Join(",", progressEvents.Select(e => e.Origin))}";
                var pass = snapshot.IdleTick == 3
                    && Math.Abs(snapshot.DeterminateFraction - 0.3f) < 0.0001f
                    && snapshot.IndeterminateOffset == 3
                    && snapshot.UpdateText.Contains("tick 3", StringComparison.Ordinal)
                    && idleEvents.Length == 3 && idleEvents.All(e => e.Origin == EventOrigin.Programmatic)
                    && progressEvents.Length == 3 && progressEvents.All(e => e.Origin == EventOrigin.Programmatic);
                return (pass, actual);
            });
    }

    private static string Format(UiSnapshot snapshot) =>
        $"focus={snapshot.FocusedId ?? "(none)"}; tab={snapshot.ActiveTabId ?? "(none)"}; selection={snapshot.SelectedIndex}; scroll={snapshot.ScrollX},{snapshot.ScrollY}; check={snapshot.CheckState}";
}
