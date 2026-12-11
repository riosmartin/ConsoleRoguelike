using ConsoleRoguelike.Application.Presentation.Identities;
using ConsoleRoguelike.Application.Screens.Conversations;
using ConsoleRoguelike.Application.Tests.Fixtures.Headless;
using ConsoleRoguelike.Demo.Characters;

namespace ConsoleRoguelike.Application.Tests.Screens.Conversations;

[Collection(SadConsoleCollection.Name)]
public class CharacterPortraitScreenTests
{
    [Fact]
    public void SetCharacter_DrawsItsGlyphEightTimesBigger()
    {
        HeadlessGameHost.Start();
        Blacksmith blacksmith = new Blacksmith(Guid.NewGuid(), "Rickard");
        CharacterPortraitScreen screen = new CharacterPortraitScreen("NPC", 20, 10);

        screen.SetCharacter(blacksmith);

        IScreenSurface glyphSurface = (IScreenSurface)screen.ContainedScreen.Children.Single();
        Assert.Equal(GameIdentities.Instance.TileInhabitantIdentityProvider.Get(blacksmith).Symbol, (char)glyphSurface.Surface[0, 0].Glyph);
        Assert.Equal(screen.FontSize * 8, glyphSurface.FontSize);
        Assert.Equal("NPC", screen.Title);
    }
}
