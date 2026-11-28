using Spectre.Console.Rendering;
using Spectre.Console;
namespace Summit;

public class ViewTargetList
{
    public Rows CreateView(AppState state)
    {
        var items = new List<IRenderable>();

        if (state.targets.Count == 0)
        {
            items.Add(new Markup("[grey]Список целей пуст. Нажмите 'n', чтобы добавить первую.[/]"));
            return new Rows(items);
        }

        for (int i = 0; i < state.targets.Count; i++)
        {
            var target = state.targets[i];
            bool isSelected = i == state.SelectedTargetIndex; // или имя твоего индекса в AppState

            // 1. Обрезаем слишком длинное название, чтобы не сдвигать полоску, и выравниваем по левому краю (25 символов)
            string rawTitle = target.Title.Length > 22 ? target.Title[..22] + "..." : target.Title;
            string name = $"{Markup.Escape(rawTitle),-25}";

            // 2. Рисуем полоску прогресса
            string bar = DrawBar(target);

            // 3. Форматируем проценты (выравнивание по правому краю на 3 символа) и точные цифры
            string percent = $"{target.ProgressPercent,3:F0}%";
            string details = $"({target.CurrentValue}/{target.TargetValue} {Markup.Escape(target.Unit)})";

            // 4. Собираем итоговую строку с подсветкой выбранного элемента
            string prefix = isSelected ? "[bold cyan]>[/] " : "  ";
            string titleColor = isSelected ? "bold cyan" : "white";

            string line = $"{prefix}[{titleColor}]{name}[/] {bar} [bold]{percent}[/] [grey]{details}[/]";
            items.Add(new Markup(line));
        }

        return new Rows(items);
    }

    private string DrawBar(Target target)
    {
        int reservedWidth = 60;
        int width = Math.Max(10, AnsiConsole.Profile.Width - reservedWidth);

        double ratio = Math.Clamp(target.ProgressPercent / 100.0, 0.0, 1.0);
        int filled = (int)Math.Round(ratio * width);
        int empty = width - filled;

        return $"[green]{new string('█', filled)}[/][grey]{new string('░', empty)}[/]";
    }
}
