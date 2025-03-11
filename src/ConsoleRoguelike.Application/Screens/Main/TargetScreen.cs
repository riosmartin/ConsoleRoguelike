using SadConsole.UI;
using SadConsole.UI.Controls;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.Application.Screens.Utils;

namespace ConsoleRoguelike.Application.Screens.Main;

public class TargetScreen : ScreenSurface
{
    private TileMap _map;
    private Point _target;

    private readonly Label _tileLabel;
    private readonly Label _tileGlyphLabel;
    private readonly Label _inhabitantLabel;
    private readonly Label _inhabitantGlyphLabel;
    private readonly Label _inhabitantPositionLabel;
    public TargetScreen(int width, int height, TileMap map) : base(width, height)
    {
        _map = map ?? throw new ArgumentException("Map cannot be null");
        _target = Point.None;

        ControlHost controls = new();
        SadComponents.Add(controls);
        FocusedMode = FocusBehavior.None;

        _tileGlyphLabel = new Label(width - 2);
        _tileGlyphLabel.Position = new Point(1, 1);
        _tileGlyphLabel.Alignment = HorizontalAlignment.Center;

        _tileLabel = new Label(width - 2);
        _tileLabel.Position = new Point(1, 3);
        _tileLabel.Alignment = HorizontalAlignment.Center;

        _inhabitantGlyphLabel = new Label(width - 2);
        _inhabitantGlyphLabel.Position = new Point(1, 5);
        _inhabitantGlyphLabel.Alignment = HorizontalAlignment.Center;

        _inhabitantLabel = new Label(width - 2);
        _inhabitantLabel.Position = new Point(1, 7);
        _inhabitantLabel.Alignment = HorizontalAlignment.Center;

        _inhabitantPositionLabel = new Label(width - 2);
        _inhabitantPositionLabel.Position = new Point(1, 9);
        _inhabitantPositionLabel.Alignment = HorizontalAlignment.Center;

        controls.Add(_tileLabel);
        controls.Add(_tileGlyphLabel);
        controls.Add(_inhabitantGlyphLabel);
        controls.Add(_inhabitantLabel);
        controls.Add(_inhabitantPositionLabel);
    }

    public void SetMap(TileMap map)
    {
        _map = map;
    }

    public void SetTarget(Point target)
    {
        _target = target;
    }

    public override void Update(TimeSpan delta)
    {
        base.Update(delta);

        if (_map is null)
            return;

        if (_target == Point.None)
        {
            _tileLabel.DisplayText = string.Empty;
            _tileGlyphLabel.DisplayText = string.Empty;
            _inhabitantLabel.DisplayText = string.Empty;
            _inhabitantGlyphLabel.DisplayText = string.Empty;
            _inhabitantPositionLabel.DisplayText = string.Empty;
            return;
        }

        _tileLabel.DisplayText = _map.Tiles[_target.X, _target.Y].GetName();
        ColoredGlyphBase glyph = _map.Tiles[_target.X, _target.Y].GetGlyph();
        _tileGlyphLabel.TextColor = glyph.Foreground;
        _tileGlyphLabel.DisplayText = $"{glyph.GlyphCharacter}";

        TileInhabitant inhabitant = _map.GetInhabitantAt(_target);

        if (inhabitant is null)
        {
            _inhabitantLabel.DisplayText = string.Empty;
            _inhabitantGlyphLabel.DisplayText = string.Empty;
            _inhabitantPositionLabel.DisplayText = string.Empty;
            return;
        }

        _inhabitantPositionLabel.DisplayText = $"{_map.GetInhabitantPosition(inhabitant)}";
        _inhabitantGlyphLabel.DisplayText = $"{(char)inhabitant.GetGlyph().Glyph}";
        _inhabitantGlyphLabel.TextColor = inhabitant.GetGlyph().Foreground;

        if (inhabitant is Character character)
            _inhabitantLabel.DisplayText = $"{character.GetType().Name} {character.Name}";
        else //Display other inhabitant types
            _inhabitantLabel.DisplayText = $"{inhabitant.GetType().Name}";
    }
}