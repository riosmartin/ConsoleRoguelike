using ConsoleRoguelike.Application.Utils;
using SadConsole.StringParser;
using SadConsole.UI;

namespace ConsoleRoguelike.Application.Screens.Main;

public class LogScreen : ControlsConsole
{
    private IParser _parser;
    public LogScreen(int width, int height) : base(width, height)
    {
        _parser = new Default();
    }

    public void PrintMessage(string message)
    {
        this.ShiftUp();
        this.Print(1, Height - 1, _parser.Parse(StringParsing.SetColor(Color.AnsiWhite, $"- {message}")));
    }
}