
using ConsoleRoguelike.Application.Utils;

namespace ConsoleRoguelike.Application.Presentation;

public class StringProvider
{
    private readonly Dictionary<string, string> _strings;

    public StringProvider(Dictionary<string, string> strings)
    {
        _strings = strings ?? throw new ArgumentNullException(nameof(strings));
    }

    public string GetRaw(string key)
    {
        if (!_strings.ContainsKey(key))
        {
            return $"[String {key} not found]";
        }
        return _strings[key];
    }

    public ColoredString GetColored(string key)
    {
        if (!_strings.ContainsKey(key))
        {
            return StringParsing.Parse($"[String {key} not found]");
        }
        return StringParsing.Parse(_strings[key]);
    }
}

