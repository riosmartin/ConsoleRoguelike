using SadConsole.UI;
using SadConsole.UI.Controls;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.GameRules.Items;
using SadConsole.StringParser;
using ConsoleRoguelike.Application.Presentation.Identities.Maps;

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
    private readonly Label _itemContainerLabel;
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
        _tileLabel.Position = new Point(1, 2);
        _tileLabel.Alignment = HorizontalAlignment.Center;

        _inhabitantGlyphLabel = new Label(width - 2);
        _inhabitantGlyphLabel.Position = new Point(1, 4);
        _inhabitantGlyphLabel.Alignment = HorizontalAlignment.Center;

        _inhabitantLabel = new Label(width - 2);
        _inhabitantLabel.Position = new Point(1, 5);
        _inhabitantLabel.Alignment = HorizontalAlignment.Center;

        _inhabitantPositionLabel = new Label(width - 2);
        _inhabitantPositionLabel.Position = new Point(1, 6);
        _inhabitantPositionLabel.Alignment = HorizontalAlignment.Center;

        _itemContainerLabel = new Label(width - 2);
        _itemContainerLabel.Position = new Point(1, 8);
        _itemContainerLabel.Alignment = HorizontalAlignment.Center;

        controls.Add(_tileLabel);
        controls.Add(_tileGlyphLabel);
        controls.Add(_inhabitantGlyphLabel);
        controls.Add(_inhabitantLabel);
        controls.Add(_inhabitantPositionLabel);
        controls.Add(_itemContainerLabel);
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
            _itemContainerLabel.DisplayText = string.Empty;
            return;
        }


        PrintTile();
        PrintInhabitant();
        PrintItemContainer();
    }

    private void PrintTile()
    {
        _tileLabel.DisplayText = _map.Tiles[_target.X, _target.Y].GetName();
        ColoredGlyphBase glyph = _map.Tiles[_target.X, _target.Y].GetGlyph();
        _tileGlyphLabel.TextColor = glyph.Foreground;
        _tileGlyphLabel.DisplayText = $"{glyph.GlyphCharacter}";
    }

    private void PrintInhabitant()
    {
        TileInhabitant inhabitant = _map.GetInhabitantAt(_target);
        
        if (inhabitant is null)
        {
            _inhabitantLabel.DisplayText = string.Empty;
            _inhabitantGlyphLabel.DisplayText = string.Empty;
            _inhabitantPositionLabel.DisplayText = string.Empty;
            return;
        }

        TileInhabitantIdentity inhabitantIdentity = GameIdentities.Instance.TileInhabitantIdentityProvider.Get(inhabitant);
        _inhabitantPositionLabel.DisplayText = $"{_map.GetInhabitantPosition(inhabitant)}";
        _inhabitantGlyphLabel.DisplayText = $"{inhabitantIdentity.Symbol}";
        _inhabitantGlyphLabel.TextColor = inhabitantIdentity.Color;

        

        if (inhabitant is Character character)
        {
            string characterName = inhabitantIdentity.Name;
            if (character.Name.Length > 0)
                characterName = $"{characterName} {character.Name}";
            _inhabitantLabel.DisplayText = characterName;
        }
        else
        {
            _inhabitantLabel.DisplayText = $"{inhabitant.GetType().Name}";
        }
            
    }

    private void PrintItemContainer()
    {
        ItemContainer itemContainer = _map.GetItemContainerAt(_target);

        if (itemContainer is null)
        {
            _itemContainerLabel.DisplayText = "";
            return;
        }
        IParser parser = new Default();
        _itemContainerLabel.DisplayText = $"{(char)248} {itemContainer.Count()} Item{(itemContainer.Count() > 1 ? "s" : "")} on floor";
    }
}