namespace HeadlessSelfCheck;

// Collects results before writing the inherited text report, including terminal-only exclusions.
internal sealed class CheckReport
{
    private readonly List<CheckResult> checks = new();

    public void WriteToConsole()
    {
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
    }

    public void Run(string id, string inputs, string expected, Func<(bool Pass, string Actual)> action)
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

    public void NotRun(string id, string reason)
    {
        checks.Add(new CheckResult(id, "N/A", "N/A", reason, "NOT RUN"));
    }

}

internal sealed record CheckResult(string Id, string Inputs, string Expected, string Actual, string Status);
