namespace ConsoleRoguelike.GameRules.Tests.Characters.Factions;

/// <summary>
/// The hostility caused by attacks: the one of the victim to its attacker, and the one of the citizens to the player.
/// The hero belongs to the player and citizen factions, like the one of the game.
/// </summary>
public class HostilityTests
{
    private readonly EventBag _eventBag = new EventBag();
    private readonly TestPlayer _hero = new TestPlayer("Hero");
    private readonly TestCreature _citizen = new TestCreature("Citizen");
    private readonly TestCreature _otherCitizen = new TestCreature("Other citizen");
    private readonly TestCreature _wolf = new TestCreature("Wolf");
    private readonly World _world;

    public HostilityTests()
    {
        _hero.AddFaction(CharacterFaction.Player);
        _hero.AddFaction(CharacterFaction.Citizen);
        _citizen.AddFaction(CharacterFaction.Citizen);
        _otherCitizen.AddFaction(CharacterFaction.Citizen);
        _wolf.AddFaction(CharacterFaction.Wilderness);
        _world = new TestWorldBuilder().WithHero(_hero, new Point(1, 1))
                                       .WithInhabitant(_citizen, new Point(1, 2))
                                       .WithInhabitant(_otherCitizen, new Point(5, 5))
                                       .WithInhabitant(_wolf, new Point(2, 1))
                                       .Build();
    }

    private void Attack(Character attacker, Character victim, int damage = 1)
    {
        victim.ReceiveAttack(new Attack(attacker, AttackType.Melee, DamageType.True, damage, 100, 0, null), _world, _eventBag);
    }

    private bool AreCitizensHostileToThePlayer()
    {
        return _world.IsFactionHostileTo(CharacterFaction.Citizen, CharacterFaction.Player);
    }

    [Fact]
    public void NobodyAttacked_NobodyIsHostile()
    {
        Assert.False(_wolf.IsHostileTo(_hero, _world));
        Assert.False(_hero.IsHostileTo(_wolf, _world));
        Assert.False(AreCitizensHostileToThePlayer());
    }

    [Fact]
    public void ReceiveAttack_OnlyTheVictimBecomesHostileToTheAttacker()
    {
        Attack(_wolf, _citizen);

        Assert.True(_citizen.IsHostileTo(_wolf, _world));
        Assert.False(_citizen.IsHostileTo(_hero, _world));
        Assert.False(_wolf.IsHostileTo(_citizen, _world));
        Assert.False(_otherCitizen.IsHostileTo(_wolf, _world));
        Assert.Equal(new CharacterBecameHostileEvent(_citizen, _wolf), Assert.Single(_eventBag.Events.OfType<CharacterBecameHostileEvent>()));
    }

    [Fact]
    public void ReceiveAttack_SameFaction_TheVictimBecomesHostileToo()
    {
        Attack(_otherCitizen, _citizen);

        Assert.True(_citizen.IsHostileTo(_otherCitizen, _world));
    }

    [Fact]
    public void ReceiveAttack_SeveralAttackers_IsHostileToAllOfThem()
    {
        Attack(_wolf, _citizen);
        Attack(_otherCitizen, _citizen);

        Assert.True(_citizen.IsHostileTo(_wolf, _world));
        Assert.True(_citizen.IsHostileTo(_otherCitizen, _world));
    }

    [Fact]
    public void ReceiveAttack_AttackedAgain_DoesNotRepeatTheEvents()
    {
        Attack(_hero, _citizen);
        Attack(_hero, _citizen);

        Assert.Single(_eventBag.Events.OfType<CharacterBecameHostileEvent>());
        Assert.Single(_eventBag.Events.OfType<FactionBecameHostileEvent>());
    }

    [Fact]
    public void ReceiveAttack_WithoutDamage_AlsoCausesHostility()
    {
        Attack(_hero, _citizen, 0);

        Assert.True(_citizen.IsHostileTo(_hero, _world));
        Assert.True(AreCitizensHostileToThePlayer());
    }

    [Fact]
    public void ReceiveAttack_VictimDies_DoesNotBecomeHostile()
    {
        Attack(_hero, _wolf, 100);

        Assert.False(_wolf.IsHostileTo(_hero, _world));
        Assert.Empty(_eventBag.Events.OfType<CharacterBecameHostileEvent>());
    }

    [Fact]
    public void PlayerAttacksACitizen_TheCitizenFactionBecomesHostileToThePlayerFaction()
    {
        Attack(_hero, _citizen);

        Assert.True(AreCitizensHostileToThePlayer());
        Assert.False(_world.IsFactionHostileTo(CharacterFaction.Player, CharacterFaction.Citizen));
        Assert.Equal(new FactionBecameHostileEvent(CharacterFaction.Citizen, CharacterFaction.Player), Assert.Single(_eventBag.Events.OfType<FactionBecameHostileEvent>()));
    }

    [Fact]
    public void PlayerKillsACitizen_TheCitizenFactionBecomesHostileToo()
    {
        Attack(_hero, _citizen, 100);

        Assert.False(_world.CurrentMap.InhabitantExists(_citizen));
        Assert.True(AreCitizensHostileToThePlayer());
    }

    [Fact]
    public void PlayerAttacksSomeoneElse_NoFactionBecomesHostile()
    {
        Attack(_hero, _wolf);

        Assert.True(_wolf.IsHostileTo(_hero, _world));
        Assert.False(AreCitizensHostileToThePlayer());
        Assert.Empty(_eventBag.Events.OfType<FactionBecameHostileEvent>());
    }

    [Fact]
    public void NonPlayerAttacksACitizen_NoFactionBecomesHostile()
    {
        Attack(_wolf, _citizen);
        Attack(_otherCitizen, _citizen);
        Attack(_wolf, _hero);

        Assert.False(AreCitizensHostileToThePlayer());
        Assert.Empty(_eventBag.Events.OfType<FactionBecameHostileEvent>());
    }

    [Fact]
    public void PlayerAttacksAnotherPlayer_DealsItsDamageButChangesNoHostility()
    {
        //Even a player that is also a citizen: players are always allies.
        TestPlayer friend = new TestPlayer("Friend");
        friend.AddFaction(CharacterFaction.Player);
        friend.AddFaction(CharacterFaction.Citizen);
        _world.CurrentMap.AddInhabitant(friend, new Point(3, 3));

        Attack(_hero, friend, 5);

        Assert.Equal(95, friend.GetResourceCurrentValue(CharacterResource.Hp));
        Assert.False(friend.IsHostileTo(_hero, _world));
        Assert.Null(friend.LastAttacker);
        Assert.False(AreCitizensHostileToThePlayer());
        Assert.DoesNotContain(_eventBag.Events, x => x is CharacterBecameHostileEvent or FactionBecameHostileEvent);
    }

    [Theory]
    [InlineData(5)]
    [InlineData(100)]
    public void SelfAttack_DealsItsDamageButChangesNoHostility(int damage)
    {
        Attack(_hero, _hero, damage);

        Assert.Equal(100 - damage, _hero.GetResourceCurrentValue(CharacterResource.Hp));
        Assert.False(_hero.IsHostileTo(_hero, _world));
        Assert.False(_citizen.IsHostileTo(_hero, _world));
        Assert.False(AreCitizensHostileToThePlayer());
        Assert.DoesNotContain(_eventBag.Events, x => x is CharacterBecameHostileEvent or FactionBecameHostileEvent);
    }

    [Fact]
    public void EndTurn_Starving_ChangesNoHostility()
    {
        _hero.AlterResourceCurrentValue(CharacterResource.Food, -100, _eventBag);

        _hero.EndTurn(_world, _eventBag);

        Assert.Equal(99, _hero.GetResourceCurrentValue(CharacterResource.Hp));
        Assert.False(AreCitizensHostileToThePlayer());
        Assert.DoesNotContain(_eventBag.Events, x => x is CharacterBecameHostileEvent or FactionBecameHostileEvent);
    }

    [Fact]
    public void MeleeAttackAction_CausesHostilityAfterTheAttackEvent()
    {
        new MeleeAttackAction(new Point(1, 2)).Perform(_hero, _world, _eventBag);

        Assert.True(_citizen.IsHostileTo(_hero, _world));
        List<Type> eventTypes = _eventBag.Events.Select(x => x.GetType()).ToList();
        Assert.True(eventTypes.IndexOf(typeof(MeleeAttackEvent)) < eventTypes.IndexOf(typeof(CharacterBecameHostileEvent)));
    }

    [Fact]
    public void ChangeMap_EndsTheHostilityBetweenCharactersButNotBetweenFactions()
    {
        TileMap firstMap = _world.CurrentMap;
        TileMap otherMap = new TileMap(new Tile[10, 10]);
        Attack(_hero, _citizen);
        Attack(_hero, _wolf);
        Attack(_wolf, _otherCitizen);
        Attack(_wolf, _hero);

        _world.ChangeMap(otherMap, new Point(5, 5), _world.Players[0]);

        AssertOnlyFactionsAreHostile();

        _world.ChangeMap(firstMap, new Point(1, 1), _world.Players[0]);

        AssertOnlyFactionsAreHostile();
    }

    private void AssertOnlyFactionsAreHostile()
    {
        Assert.False(_citizen.IsHostileTo(_hero, _world));
        Assert.False(_wolf.IsHostileTo(_hero, _world));
        Assert.False(_otherCitizen.IsHostileTo(_wolf, _world));
        Assert.False(_hero.IsHostileTo(_wolf, _world));
        Assert.True(AreCitizensHostileToThePlayer());
    }

    [Fact]
    public void ChangeMap_CharactersOfTheNewMapKeepTheirHostility()
    {
        TestCreature foreigner = new TestCreature("Foreigner");
        TileMap otherMap = new TileMap(new Tile[10, 10]);
        otherMap.AddInhabitant(foreigner, new Point(0, 0));
        foreigner.BecomeHostileTo(_wolf, _eventBag);

        _world.ChangeMap(otherMap, new Point(5, 5), _world.Players[0]);

        Assert.True(foreigner.IsHostileTo(_wolf, _world));
    }

    [Fact]
    public void Teleport_WithinTheSameMap_KeepsTheHostility()
    {
        _world.CurrentMap.AddTransition(new Point(0, 1), new MapTransition(_world.CurrentMap, new Point(8, 8)));
        Attack(_hero, _wolf);

        new WalkAction(new Point(-1, 0)).Perform(_hero, _world, _eventBag);

        Assert.Equal(new Point(8, 8), _world.CurrentMap.GetInhabitantPosition(_hero));
        Assert.True(_wolf.IsHostileTo(_hero, _world));
    }

    [Fact]
    public void AttackedAgainAfterComingBack_BecomesHostileAgain()
    {
        TileMap firstMap = _world.CurrentMap;
        Attack(_hero, _wolf);
        _world.ChangeMap(new TileMap(new Tile[10, 10]), new Point(5, 5), _world.Players[0]);
        _world.ChangeMap(firstMap, new Point(1, 1), _world.Players[0]);

        Attack(_hero, _wolf);

        Assert.True(_wolf.IsHostileTo(_hero, _world));
        Assert.Equal(2, _eventBag.Events.OfType<CharacterBecameHostileEvent>().Count());
    }

    [Fact]
    public void LastAttacker_IsTheLatestOneUntilItIsForgotten()
    {
        Assert.Null(_citizen.LastAttacker);

        Attack(_wolf, _citizen);
        Attack(_otherCitizen, _citizen);

        Assert.Same(_otherCitizen, _citizen.LastAttacker);

        _citizen.ForgetLastAttacker();

        Assert.Null(_citizen.LastAttacker);
        Assert.True(_citizen.IsHostileTo(_otherCitizen, _world));
    }

    [Fact]
    public void LastAttacker_SelfAttack_IsNotKept()
    {
        Attack(_hero, _hero);

        Assert.Null(_hero.LastAttacker);
    }

    [Fact]
    public void LastAttacker_ThePlayerLeavesTheMap_IsForgotten()
    {
        Attack(_hero, _wolf);

        _world.ChangeMap(new TileMap(new Tile[10, 10]), new Point(5, 5), _world.Players[0]);

        Assert.Null(_wolf.LastAttacker);
    }
}
