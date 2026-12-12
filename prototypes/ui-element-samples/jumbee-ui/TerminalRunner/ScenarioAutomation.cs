using Jumbee.Console;
using UiModel;

/// <summary>Opt-in UI-thread smoke script. It drives adapter/model actions, not fake terminal keystrokes.</summary>
internal static class ScenarioAutomation
{
    public static void Attach(DemoScreen screen)
    {
        screen.AutomationStep = pulse =>
        {
            switch (pulse)
            {
                case 5: screen.Client.Activate("btnAction", EventOrigin.User); break;
                case 10: screen.Client.SelectItem("listItems", 2, EventOrigin.User); break;
                case 15: screen.Client.SetCheckState("checkEnabled", TriState.Mixed, EventOrigin.Programmatic); break;
                case 20: screen.Client.SetCheckState("checkEnabled", TriState.Checked, EventOrigin.Programmatic); break;
                case 25: screen.ChangeContent(); break;
                case 30: screen.Client.SelectTab("tabsDemo", "tabBeta", EventOrigin.User); break;
                case 35: screen.ToggleSide(); break;
                case 40: screen.OpenModal(); break;
                case 45: screen.Client.Activate("btnAction", EventOrigin.User); break; // model blocking evidence
                case 50: screen.CloseModal(); break;
                case 55: screen.CloseSide(); break;
                case 60: screen.Scroll(0, 3); break;
                case 65: UI.Stop(); break;
            }
        };
    }
}
