using Spectre.Console;
namespace Summit;

public class TargetsMod: IMode
{
    public ScreenLayoutType RequiredLayout { get;} = ScreenLayoutType.FullScreen;
    public void ProcessKey(ConsoleKeyInfo key, AppState state)
    {
        
    }
    public void Render(Layout window, AppState state)
    {
        var view = new ViewTargetList();
        Rows Targets = view.CreateView(state);
        Panel targetList = UiHelper.CreateStyledPanel(Targets,"ЦЕЛИ",Color.White,BoxBorder.Rounded);
        window["Summit"].Update(targetList);
    }
}
