using ConsoleRoguelike.Application.Presentation.Identities.Maps;
using ConsoleRoguelike.GameRules.Characters;


namespace ConsoleRoguelike.Application.Screens.Conversations;

public class CharacterPortraitScreen : MarginContainer
{
    private Character _character;
    private readonly ScreenSurface _characterGlyphSurface;
    public CharacterPortraitScreen(string title, int width, int height) : base(title, new ScreenSurface(width - 4, height - 2))
    {
        ContainedScreen.Position = new Point(6, 1);
        _characterGlyphSurface = new ScreenSurface(1, 1);
        _characterGlyphSurface.Position = new Point(0, 0);
        _characterGlyphSurface.FontSize = _characterGlyphSurface.FontSize * 8;
        ContainedScreen.Children.Add(_characterGlyphSurface);
    }

    public void SetCharacter(Character character)
    {
        _character = character;
        Draw();
    }

    public void Draw()
    {
        TileInhabitantIdentity tileInhabitantIdentity = GameIdentities.Instance.TileInhabitantIdentityProvider.Get(_character);
        tileInhabitantIdentity.GetGlyph().CopyAppearanceTo(_characterGlyphSurface.Surface[new Point(0, 0)]);
    }
}

