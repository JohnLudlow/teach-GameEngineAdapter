using Jumbee.Console;

/// <summary>Reports actual exported package APIs; it does not exercise control behavior.</summary>
internal static class ApiInventory
{
    public static void Print()
    {
        string[] controlNames =
        [
            "Button", "Checkbox", "ListBox", "TextLabel", "TabPanel",
            "ProgressBar", "ControlFrame", "GroupBox"
        ];

        foreach (var type in typeof(Canvas).Assembly.GetExportedTypes()
                     .Where(type => type.Name.Contains("Snapshot") || controlNames.Contains(type.Name)))
        {
            var declaredMethods = type.GetMethods()
                .Where(method => method.DeclaringType == type)
                .Select(method => method.ToString());
            System.Console.WriteLine(type.FullName + "\n" + string.Join("\n", declaredMethods));
        }
    }
}
