using Spectre.Console;
namespace Summit;

public interface IMode
{
    public ScreenLayoutType RequiredLayout { get;}
    void ProcessKey(ConsoleKeyInfo key, AppState state);
    void Render(Layout window, AppState state);
}

public enum ScreenLayoutType 
{
    FullScreen,
    SplitScreen
}
