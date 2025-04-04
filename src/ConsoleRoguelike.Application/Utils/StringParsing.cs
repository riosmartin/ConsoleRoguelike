using SadConsole.StringParser;

namespace ConsoleRoguelike.Application.Utils;

public static class StringParsing
{
    private static readonly IParser _parser = new Default();
    public static string SetColor(Color color, string text)
    {
        return $"[c:r f:{color.GetColorString()}]{text}[c:u]";
    }

    public static ColoredString Parse(string str)
    {
        return _parser.Parse(str);
    }

}