namespace ConsoleRoguelike.Application.Utils;

public static class StringParsing
{
    public static string SetColor(Color color, string text)
    {
        return $"[c:r f:{color.GetColorString()}]{text}[c:u]";
    }
}