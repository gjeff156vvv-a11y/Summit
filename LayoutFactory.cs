using Spectre.Console;
namespace Summit;

public class LayoutFactory
{
    private Layout CreateFullScreen()
    {
         return new Layout("Root")
            .SplitRows(
                    new Layout("Summit"),
                    new Layout("Comands").Size(3)
            );
    }
    private Layout CreateSplitScreen()
    {
        var layout = CreateFullScreen();
        layout["Stackly"].SplitColumns(
                new Layout("List"),
                new Layout("Edit"));

        layout["List"].SplitRows(
                new Layout("Search").Size(3),
                new Layout("ProgresBar").Size(3),
                new Layout("Tree"));

        layout["Edit"].SplitRows(
                new Layout("Hello").Size(6),
                new Layout("Details"));

        return layout;
    }

    public Layout CreateLayout(ScreenLayoutType layoutType)
    {
        switch (layoutType)
        {
            case ScreenLayoutType.FullScreen: return CreateFullScreen();
            case ScreenLayoutType.SplitScreen: return CreateSplitScreen();
        }
        return null;
    }
}
