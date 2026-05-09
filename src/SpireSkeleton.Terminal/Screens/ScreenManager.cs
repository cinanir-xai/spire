namespace SpireSkeleton.Terminal.Screens;

public class ScreenManager
{
    public IScreen Current { get; private set; }
    public bool Quit { get; private set; }

    public ScreenManager(IScreen initialScreen)
    {
        Current = initialScreen;
    }

    public void Step()
    {
        Current.Render();
        var key = System.Console.ReadKey(intercept: true);
        Current.HandleInput(key);

        if (Current.ShouldExit)
        {
            if (Current.NextScreen == null)
            {
                Quit = true;
                return;
            }
            Current = Current.NextScreen;
        }
    }
}
