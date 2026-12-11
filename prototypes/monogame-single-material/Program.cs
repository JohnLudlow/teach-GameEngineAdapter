// No command-line modes yet: the default and only behavior is a one-draw smoke.
try
{
    using var game = new MaterialSmoke();
    game.Run();
    return game.Verified ? 0 : 1;
}
catch (Exception error)
{
    Console.Error.WriteLine(error);
    return 1;
}
