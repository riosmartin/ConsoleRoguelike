using ConsoleRoguelike.Application.Screens;
using ConsoleRoguelike.Application.Sessions;
using ConsoleRoguelike.Application.Tests.Fixtures.Headless;
using ConsoleRoguelike.Shared.Logging;
using SadConsole.Input;

namespace ConsoleRoguelike.Application.Tests.Screens;

[Collection(SadConsoleCollection.Name)]
public class RootScreenSmokeTests
{
    [Fact]
    public void PressingAMovementKey_MakesTheHeroWalkThroughTheRealScreens()
    {
        TestWorldBuilder builder = new TestWorldBuilder().WithHeroAt(new Point(5, 5));
        World world = builder.Build();
        RootScreen root = new RootScreen(new LocalGameSession(world, new NullLogger()));
        GameLoop.Settle(root);

        root.ProcessKeyboard(KeyboardInput.Press(Keys.D));
        GameLoop.Settle(root);

        Assert.Equal(new Point(6, 5), world.CurrentMap.GetInhabitantPosition(builder.Hero));
    }
}
