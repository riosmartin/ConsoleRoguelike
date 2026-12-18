using ConsoleRoguelike.Application.Screens;
using ConsoleRoguelike.Application.Tests.Fixtures.Headless;
using ConsoleRoguelike.Demo.Characters;
using ConsoleRoguelike.Demo.Items.Instances.Weapons.Swords;
using ConsoleRoguelike.Demo.Skills.Abilities.RedMagic;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using SadConsole.Input;
using SadConsole.UI;
using SadConsole.UI.Controls;

namespace ConsoleRoguelike.Application.Tests.Screens.GameOver;

[Collection(SadConsoleCollection.Name)]
public class GameOverScreenTests
{
    private readonly TestWorldBuilder _builder = new TestWorldBuilder();
    private int _restarts;

    private RootScreen Create()
    {
        RootScreen root = GameScreens.Create(_builder.Build());
        root.OnRestartSignal += () => _restarts++;
        return root;
    }

    private static void KillHeroWithSpark(RootScreen root)
    {
        Hero hero = (Hero)root.Session.Hero;
        hero.AlterBonusSkill(CharacterSkill.RedMagic, 1, new EventBag());
        hero.AlterResourceMaxValue(CharacterResource.RedMana, 1, new EventBag());
        hero.AlterResourceCurrentValue(CharacterResource.RedMana, 1, new EventBag());
        hero.AlterResourceCurrentValue(CharacterResource.Hp, -99, new EventBag());
        hero.SetNextAction(new CastTileTargetAbilityAction(new SparkAbility(), root.World.CurrentMap.GetInhabitantPosition(hero), hero));
        GameLoop.Settle(root);
    }

    [Fact]
    public void HeroDies_ShowsTheGameOverScreen()
    {
        RootScreen root = Create();

        KillHeroWithSpark(root);
        GameLoop.Settle(root);

        Assert.Same(root.GameOverScreen, root.ActiveScreen);
        Assert.True(root.GameOverScreen.IsVisible);
        Assert.False(root.MainScreen.IsVisible);
        Assert.Contains("You have died", ScreenText.All(root.GameOverScreen));
        Assert.Contains("[Enter] Back to the main menu", ScreenText.All(root.GameOverScreen));
        Assert.Equal(0, _restarts);
    }

    [Fact]
    public void AnotherCharacterDies_TheGameGoesOn()
    {
        Citizen citizen = new Citizen(Guid.NewGuid(), "Bob");
        _builder.WithInhabitant(citizen, new Point(6, 5));
        RootScreen root = Create();
        citizen.AlterResourceCurrentValue(CharacterResource.Hp, -99, new EventBag());
        citizen.BecomeHostileTo(root.Session.Hero, new EventBag());

        GameScreens.Press(root, Keys.D);

        Assert.Contains("Bob died!", GameScreens.LogText(root));
        Assert.Same(root.MainScreen, root.ActiveScreen);
    }

    [Fact]
    public void Enter_SignalsTheRestart()
    {
        RootScreen root = Create();
        KillHeroWithSpark(root);

        root.ProcessKeyboard(KeyboardInput.Press(Keys.D));
        Assert.Equal(0, _restarts);

        root.ProcessKeyboard(KeyboardInput.Press(Keys.Enter));
        Assert.Equal(1, _restarts);
    }

    [Fact]
    public void RestartButton_SignalsTheRestart()
    {
        RootScreen root = Create();
        KillHeroWithSpark(root);
        ButtonBox button = root.GameOverScreen.ContainedScreen.SadComponents.OfType<ControlHost>().Single().OfType<ButtonBox>().Single();

        MouseInput.Click(root.GameOverScreen.ContainedScreen, button.Position + new Point(button.Width / 2, 1));

        Assert.Equal(1, _restarts);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void FirstOfTwoWeaponsKillsTheTarget_TheSecondAttackIsNotPresented(bool targetIsTheHero)
    {
        Citizen citizen = new Citizen(Guid.NewGuid(), "Bob");
        _builder.WithInhabitant(citizen, new Point(6, 5));
        RootScreen root = Create();
        Humanoid attacker = targetIsTheHero ? citizen : root.Session.Hero;
        Character target = targetIsTheHero ? root.Session.Hero : citizen;
        EventBag eventBag = new EventBag();
        attacker.EquipItem(DemoItemFactory.Create(typeof(LongSword)), BodyPart.MainHand, eventBag);
        attacker.EquipItem(DemoItemFactory.Create(typeof(LongSword)), BodyPart.OffHand, eventBag);
        attacker.AlterStat(CharacterStat.MeleeHit, 100, eventBag);
        target.AlterResourceCurrentValue(CharacterResource.Hp, -99, eventBag);
        EventBag attackEvents = new EventBag();

        new MeleeAttackAction(root.World.CurrentMap.GetInhabitantPosition(target)).Perform(attacker, root.World, attackEvents);
        Assert.Equal(2, attackEvents.Events.OfType<MeleeAttackEvent>().Count());
        root.EventPresentationEngine.AddEvents(attackEvents);
        GameLoop.Settle(root);

        Assert.False(root.MainScreen.MapScreen.InhabitantExists(target));
        Assert.Same(targetIsTheHero ? root.GameOverScreen : root.MainScreen, root.ActiveScreen);
    }
}
