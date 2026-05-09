namespace SpireSkeleton.Terminal.Screens;

public interface IScreen
{
    void Render();
    void HandleInput(ConsoleKeyInfo key);
    bool ShouldExit { get; }
    IScreen? NextScreen { get; }
}
