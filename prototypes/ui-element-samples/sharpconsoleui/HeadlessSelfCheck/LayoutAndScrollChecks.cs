using UiModel;

namespace HeadlessSelfCheck;

// Existing model-only scenarios; no native controls or terminal initialization.
internal static class LayoutAndScrollChecks
{
    public static void Run(CheckReport report)
    {
        report.Run(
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

        report.Run(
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
    }
}
