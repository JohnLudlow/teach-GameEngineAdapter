using UiModel;

var checks = new List<CheckResult>();

Run(
    "H-V1",
    "Construct the default fake control set.",
    "All eight control kinds exist; panelMain -> groupForm -> child nesting; horizontal and vertical layout flags are present.",
    () =>
    {
        var client = new UiClient();
        var kinds = client.Controls.Select(control => control.Kind).Distinct().OrderBy(kind => kind).ToArray();
        var group = client.Get("groupForm");
        var nested = client.Controls.Any(control => control.ParentId == group.Id);
        var layouts = client.Controls.Select(control => control.Layout).Distinct().ToArray();
        var actual = $"kinds={string.Join(",", kinds)}; groupParent={group.ParentId}; nestedChildren={nested}; layouts={string.Join(",", layouts)}";
        var pass = kinds.Length == 8
            && group.ParentId == "panelMain"
            && nested
            && layouts.Contains(LayoutDirection.Horizontal)
            && layouts.Contains(LayoutDirection.Vertical);
        return (pass, actual);
    });

Run(
    "H-V2",
    "ScrollBy(panelMain, +36, +18) then ScrollBy(panelMain, -100, -100).",
    "First call clamps to content size (36,18); second call clamps to origin (0,0); both events use the supplied origin.",
    () =>
    {
        var client = new UiClient();
        var first = client.ScrollBy("panelMain", 36, 18, EventOrigin.User);
        var afterFirst = client.GetScroll("panelMain");
        var firstEvent = client.State.LastNotification!;
        var second = client.ScrollBy("panelMain", -100, -100, EventOrigin.User);
        var afterSecond = client.GetScroll("panelMain");
        var secondEvent = client.State.LastNotification!;
        var actual = $"firstApplied={first.Dx},{first.Dy}; first={afterFirst.X},{afterFirst.Y}; firstEvent={firstEvent.Origin}/{firstEvent.From}->{firstEvent.To}; secondApplied={second.Dx},{second.Dy}; second={afterSecond.X},{afterSecond.Y}; secondEvent={secondEvent.Origin}/{secondEvent.From}->{secondEvent.To}";
        var pass = afterFirst == (36, 18)
            && first == (36, 18)
            && firstEvent.Origin == EventOrigin.User
            && afterSecond == (0, 0)
            && second == (-36, -18)
            && secondEvent.Origin == EventOrigin.User;
        return (pass, actual);
    });

Run(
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

Run(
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

Run(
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

Run(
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

Run(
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

Run(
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

Run(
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

Run(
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

Run(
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

Run(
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

Run(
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

Run(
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

Run(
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

Run(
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

Run(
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

Run(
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

NotRun("R3-checkbox-spacing", "Visual checkbox spacing requires a real terminal capture.");
NotRun("R3-tab-header-spacing", "Visual tab header spacing requires a real terminal capture.");
NotRun("R3-p-intermediate", "Intermediate mixed glyph requires a real terminal capture.");
NotRun("R3-p-final", "Final checked glyph and visible event require a real terminal capture.");
NotRun("R3-modal-ui", "Dialog close and repeated open/close require a real terminal session.");
NotRun("R3-modal-tab-click-ui", "Pointer hit target while modal requires Herdr mouse injection.");
NotRun("R2-padding-hover", "Visual padding, TabSpacing and hover styling require a real terminal capture; the headless model has no theme.");
NotRun("R2-p-visible", "Visible event-line retention after the one-second timer requires a real terminal capture.");
NotRun("H-V6-shell", "Shell usability after normal exit is a real-terminal observation; headless checks do not start or stop a terminal.");

Console.WriteLine("HEADLESS SELF-CHECK START " + DateTime.UtcNow.ToString("O"));
Console.WriteLine("Candidate: fake engine-neutral model only; no Terminal.Gui reference in HeadlessSelfCheck.");
foreach (var check in checks)
{
    Console.WriteLine();
    Console.WriteLine($"CHECK {check.Id}");
    Console.WriteLine($"INPUTS: {check.Inputs}");
    Console.WriteLine($"EXPECTED: {check.Expected}");
    Console.WriteLine($"ACTUAL: {check.Actual}");
    Console.WriteLine($"RESULT: {check.Status}");
}

var passed = checks.Count(check => check.Status == "PASS");
var failed = checks.Count(check => check.Status == "FAIL");
var notRun = checks.Count(check => check.Status == "NOT RUN");
Console.WriteLine();
Console.WriteLine($"SUMMARY: pass={passed} fail={failed} not-run={notRun}");
Console.WriteLine("HEADLESS RESULT: " + (failed == 0 ? "PASS" : "FAIL"));
Console.WriteLine("HEADLESS SELF-CHECK END " + DateTime.UtcNow.ToString("O"));
Environment.ExitCode = failed == 0 ? 0 : 1;

void Run(string id, string inputs, string expected, Func<(bool Pass, string Actual)> action)
{
    try
    {
        var (pass, actual) = action();
        checks.Add(new CheckResult(id, inputs, expected, actual, pass ? "PASS" : "FAIL"));
    }
    catch (Exception exception)
    {
        checks.Add(new CheckResult(id, inputs, expected, $"EXCEPTION: {exception}", "FAIL"));
    }
}

void NotRun(string id, string reason)
{
    checks.Add(new CheckResult(id, "N/A", "N/A", reason, "NOT RUN"));
}

static string Format(UiSnapshot snapshot) =>
    $"focus={snapshot.FocusedId ?? "(none)"}; tab={snapshot.ActiveTabId ?? "(none)"}; selection={snapshot.SelectedIndex}; scroll={snapshot.ScrollX},{snapshot.ScrollY}; check={snapshot.CheckState}";

internal sealed record CheckResult(string Id, string Inputs, string Expected, string Actual, string Status);
