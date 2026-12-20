using ConsoleRoguelike.Application.Screens.Main;
using ConsoleRoguelike.Application.Screens.Main.States;
using ConsoleRoguelike.Application.Screens.Skills;
using ConsoleRoguelike.Application.Tests.Fixtures.Headless;
using ConsoleRoguelike.Demo.Skills.Abilities.RedMagic;
using SadConsole.Input;

namespace ConsoleRoguelike.Application.Tests.Screens.Main;

[Collection(SadConsoleCollection.Name)]
public class MiscGameplayTests
{
    [Fact]
    public void Log_RetainsLastHundredAndFollowsLatestOnlyWhenRequested()
    {
        HeadlessGameHost.Start();
        LogScreen log = new LogScreen(40, 6);
        for (int i = 0; i < 105; i++)
            log.PrintMessage($"Message {i:D3}");

        Assert.Contains("Message 104", ScreenText.All(log));
        log.Scroll(-1000);
        Assert.Contains("Message 005", ScreenText.All(log));
        Assert.DoesNotContain("Message 004", ScreenText.All(log));
        log.PrintMessage("Message 105");
        Assert.Contains("Message 006", ScreenText.All(log));
        Assert.DoesNotContain("Message 105", ScreenText.All(log));
        log.Scroll(int.MaxValue);
        Assert.Contains("Message 105", ScreenText.All(log));
    }

    [Fact]
    public void Skills_NumberBindsAbilityAndMainScreenUsesIt()
    {
        var root = GameScreens.Create(new TestWorldBuilder().Build());
        root.Session.Hero.AlterBonusSkill(CharacterSkill.RedMagic, 10, new EventBag());
        root.Session.Hero.AlterResourceCurrentValue(CharacterResource.RedMana, 10, new EventBag());
        root.OpenSkillsScreen();
        SkillsListScreen list = root.SkillsScreen.ContainedScreen.Children.OfType<SkillsListScreen>().Single();
        ListSurfaces.ToggleRow(list, 0);
        ListSurfaces.ClickRow(list, 1);
        GameScreens.Press(root, Keys.D9);
        Assert.IsType<SparkAbility>(root.AbilityBindings.Get(8));
        GameScreens.Press(root, Keys.Escape);
        GameScreens.Press(root, Keys.D9);
        Assert.IsType<TileTargetAbilityState>(root.MainScreen.State);
    }

    [Fact]
    public void PauseMenu_OpensKeyboardSettingsAndReturnsToPause()
    {
        var root = GameScreens.Create(new TestWorldBuilder().Build());
        GameScreens.Press(root, Keys.Escape);
        GameScreens.Press(root, Keys.K);
        Assert.Same(root.KeyboardSettingsScreen, root.ActiveScreen);
        Assert.Contains("Crafting [C]", ScreenText.All(root.KeyboardSettingsScreen));
        Assert.Contains("Stealing [T]", ScreenText.All(root.KeyboardSettingsScreen));
        GameScreens.Press(root, Keys.Escape);
        Assert.Same(root.PauseMenuScreen, root.ActiveScreen);
    }
}
