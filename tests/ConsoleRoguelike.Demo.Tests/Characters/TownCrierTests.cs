using ConsoleRoguelike.GameRules.Engine;

namespace ConsoleRoguelike.Demo.Tests.Characters;

public class TownCrierTests
{
    private static readonly Point Post = new Point(15, 15);
    private readonly TownCrier _crier = new TownCrier(Guid.NewGuid(), "Tobias");
    private readonly Hero _hero = TestCharacters.CreateHero();
    private readonly EventBag _eventBag = new EventBag();

    private World CreateWorld(Point heroPosition)
    {
        _crier.AssignPost(Post);
        return new TestWorldBuilder().WithSize(40, 40).WithInhabitant(_hero, heroPosition).WithInhabitant(_crier, Post).Build();
    }

    private void PlayRounds(World world, int rounds, EventBag played = null)
    {
        GameEngine engine = new GameEngine(world);
        for (int i = 0; i < rounds; i++)
        {
            _hero.AlterResourceCurrentValue(CharacterResource.Food, 100, _eventBag);
            _hero.SetNextAction(new PassAction());
            engine.Next(played ?? new EventBag());
        }
    }

    [Fact]
    public void Crier_IsACitizenOfHundredHp()
    {
        Assert.Equal(100, _crier.GetResourceMaxValue(CharacterResource.Hp));
        Assert.True(_crier.HasFaction(CharacterFaction.Citizen));
    }

    [Fact]
    public void Attacked_RunsAwayInSilence_AndOnlyReturnsWhenThePartyHasLeft()
    {
        World world = CreateWorld(Post + new Point(1, 0));
        _crier.ReceiveAttack(new Attack(_hero, AttackType.Melee, DamageType.True, 1, 100, 0, null), world, _eventBag);
        EventBag played = new EventBag();

        PlayRounds(world, 40, played);
        Assert.NotEqual(Post, world.CurrentMap.GetInhabitantPosition(_crier));
        Assert.Empty(played.Events.OfType<CharacterAnnouncedEvent>());

        //The attacker out of sight isn't enough.
        world.CurrentMap.MoveInhabitant(_crier, new Point(1, 1));
        world.CurrentMap.MoveInhabitant(_hero, new Point(38, 38));
        PlayRounds(world, 40);
        Assert.Equal(new Point(1, 1), world.CurrentMap.GetInhabitantPosition(_crier));

        _crier.OnPlayerLeftMap();
        PlayRounds(world, 70);
        Assert.Equal(Post, world.CurrentMap.GetInhabitantPosition(_crier));
    }

    [Fact]
    public void ManyRoundsNextToHim_AnnouncementsAreSparseAndNeverRepeatInARow()
    {
        World world = CreateWorld(Post + new Point(1, 0));
        GameEngine engine = new GameEngine(world);
        List<(int Round, CrierAnnouncement Line)> announced = new List<(int, CrierAnnouncement)>();

        for (int i = 0; i < 3000; i++)
        {
            _hero.AlterResourceCurrentValue(CharacterResource.Food, 100, _eventBag);
            _hero.SetNextAction(new PassAction());
            EventBag played = new EventBag();
            engine.Next(played);
            announced.AddRange(played.Events.OfType<CharacterAnnouncedEvent>().Select(x => (_crier.LastAnnouncementRound.Value, x.Announcement)));
        }

        Assert.InRange(announced.Count, 20, 30);
        for (int i = 1; i < announced.Count; i++)
        {
            Assert.True(announced[i].Round - announced[i - 1].Round >= 100);
            Assert.NotEqual(announced[i - 1].Line, announced[i].Line);
        }
        Assert.Equal(Post, world.CurrentMap.GetInhabitantPosition(_crier));
    }

    [Fact]
    public void State_KeepsThePostAndTheLastAnnouncement()
    {
        _crier.AssignPost(Post);
        _crier.RememberAnnouncement(CrierAnnouncement.GreetTheGuards, 345);

        TownCrier restored = CapturedStates.AssertRoundTrip(_crier);

        Assert.Equal((Post, 345, CrierAnnouncement.GreetTheGuards), (restored.Post, restored.LastAnnouncementRound.Value, restored.LastAnnouncement.Value));
    }

    [Fact]
    public void State_BeforeHisFirstAnnouncement_HasNone()
    {
        TownCrier restored = CapturedStates.AssertRoundTrip(_crier);

        Assert.Null(restored.LastAnnouncement);
        Assert.Null(restored.LastAnnouncementRound);
    }

    [Fact]
    public void RefusesToTalk_OnlyToWhoIsWanted()
    {
        World world = CreateWorld(new Point(3, 3));
        Assert.False(_crier.RefusesToTalk(_hero, world));

        world.SetFactionHostility(CharacterFaction.Citizen, CharacterFaction.Player, _eventBag);

        Assert.True(_crier.RefusesToTalk(_hero, world));
    }
}
