namespace SpireSkeleton.Terminal.Input;

public static class InputHandler
{
    public static ConsoleKeyInfo ReadKey() => System.Console.ReadKey(intercept: true);
}
