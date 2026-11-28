using Spectre.Console.Rendering;
using Spectre.Console;
namespace Summit;
public static class UiHelper
{
    public static Panel CreateStyledPanel(IRenderable content, string title, Color borderColor, BoxBorder border)
    {
        return new Panel(content)
            .Header($" {title} ")
            .Border(border)
            .BorderColor(borderColor)
            .Expand();
    }
}

