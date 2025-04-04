using ConsoleRoguelike.Application.Utils;
using SadConsole.StringParser;
using SadConsole.UI;

namespace ConsoleRoguelike.Application.Screens.Main;

public class LogScreen : ControlsConsole
{
    public LogScreen(int width, int height) : base(width, height)
    {
        
    }

    public void PrintMessage(string message)
    {
        this.ShiftUp();
        this.Print(1, Height - 1, StringParsing.Parse(StringParsing.SetColor(Color.AnsiWhite, $"- {message}")));
    }
}