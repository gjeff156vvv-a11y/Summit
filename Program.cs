using Spectre.Console;
namespace Summit;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        var state = new AppState();
        Exception? crashException = null;
        bool Running = true;
        var layoutFactory = new LayoutFactory();
        var Window = layoutFactory.CreateLayout(state.ScreenLayoutType);
        AnsiConsole.Cursor.Hide();
        Console.Clear();
        try
        {
            AnsiConsole.Live(Window)
                .Start(ctx => 
                    {
                        state.CurrentMode.Render(Window,state);
                        ctx.UpdateTarget(Window);
                        ctx.Refresh();

                        while(Running)
                        {
                            if(state.ScreenLayoutType != state.CurrentMode.RequiredLayout)
                            {
                                state.ScreenLayoutType = state.CurrentMode.RequiredLayout;
                                ctx.UpdateTarget(layoutFactory.CreateLayout(state.ScreenLayoutType));
                            }
                            if(state.IsDirty) 
                            {
                                state.IsDirty = false;
                            }
                            state.CurrentMode.Render(Window,state);
                            ctx.UpdateTarget(Window);
                            ctx.Refresh();

                            Thread.Sleep(50);
                        }
                    });
        }
        catch (Exception ex)
        {
            // Запоминаем ошибку, но пока не выводим, так как консоль еще занята Live-режимом
            crashException = ex;
        }
        finally
        {
            // Сначала гарантированно возвращаем консоль в нормальное состояние
            AnsiConsole.Cursor.Show();
            Console.Clear();

            if (crashException != null)
            {
                AnsiConsole.MarkupLine("[bold red]Summit закрыт из-за ошибки:[/]");
                AnsiConsole.WriteException(crashException, ExceptionFormats.ShortenPaths | ExceptionFormats.ShortenTypes);
            }
            else
            {
                AnsiConsole.MarkupLine("[yellow]Summit закрыт. До встречи![/]");
            }    
        }
    }
}
