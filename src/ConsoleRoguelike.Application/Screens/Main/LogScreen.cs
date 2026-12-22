using ConsoleRoguelike.Application.Utils;
using SadConsole.Quick;
using SadConsole.UI;

namespace ConsoleRoguelike.Application.Screens.Main;

public class LogScreen : ControlsConsole
{
    private const int HistoryLimit = 100;
    private readonly List<List<ColoredString>> _messages = new();
    private int _top;
    private bool _following = true;
    private int _unread;

    public LogScreen(int width, int height) : base(width, height)
    {
        UseMouse = true;
        FocusOnMouseClick = false;
        this.WithMouse((_, state) =>
        {
            if (!state.IsOnScreenObject || state.Mouse.ScrollWheelValueChange == 0)
                return false;
            Scroll(state.Mouse.ScrollWheelValueChange < 0 ? -1 : 1);
            return true;
        });
    }

    public void PrintMessage(string message)
    {
        ColoredString text = StringParsing.Parse(StringParsing.SetColor(Color.AnsiWhite, $"- {message}"));
        List<ColoredString> lines = new();
        foreach (ColoredString line in text.SplitElegantly(Width - 2))
        {
            for (int i = 0; i < line.Length; i += Width - 2)
                lines.Add(line.SubString(i, Math.Min(Width - 2, line.Length - i)));
        }
        _messages.Add(lines);
        if (!_following)
            _unread++;
        if (_messages.Count > HistoryLimit)
        {
            _top = Math.Max(0, _top - _messages[0].Count);
            _messages.RemoveAt(0);
        }
        Draw();
    }

    public void CopyHistoryFrom(LogScreen previous)
    {
        _messages.Clear();
        _messages.AddRange(previous._messages);
        _top = previous._top;
        _following = previous._following;
        _unread = previous._unread;
        Draw();
    }

    public void Scroll(int lines)
    {
        int bottom = Math.Max(0, _messages.Sum(x => x.Count) - Height);
        _top = (int)Math.Clamp((long)_top + lines, 0, bottom);
        _following = _top == bottom;
        if (_following)
            _unread = 0;
        Draw();
    }

    private void Draw()
    {
        this.Clear();
        List<ColoredString> lines = _messages.SelectMany(x => x).ToList();
        int bottom = Math.Max(0, lines.Count - Height);
        _top = _following ? bottom : Math.Min(_top, bottom);
        int y = _following ? Math.Max(0, Height - lines.Count) : 0;
        foreach (ColoredString line in lines.Skip(_top).Take(Height))
            this.Print(1, y++, line);
        if (Parent is MarginContainer frame)
        {
            string indicator = _following ? (_top > 0 ? "PgUp" : null) : _unread > 0 ? $"+{Math.Min(_unread, 9999)}" : "PgDn";
            frame.SetClock(indicator?.PadRight(5));
            frame.SetScrollbar(_top, Height, lines.Count);
        }
    }
}
