namespace ConsoleRoguelike.Demo.Tests.Combat.OnHitEffects;

public class DealDamageOnHitEffectTests
{
    private readonly EventBag _eventBag = new EventBag();
    private readonly Hero _owner = TestCharacters.CreateHero();
    private readonly Citizen _target = TestCharacters.CreateCitizen();
    private readonly World _world;

    public DealDamageOnHitEffectTests()
    {
        _world = new TestWorldBuilder().WithInhabitant(_owner, new Point(1, 1))
                                       .WithInhabitant(_target, new Point(2, 1))
                                       .Build();
    }

    [Fact]
    public void Constructor_AssignsDamageTypeAndDamage()
    {
        DealDamageOnHitEffect onHitEffect = new DealDamageOnHitEffect(DamageType.Phantasmal, 12);

        Assert.Equal(DamageType.Phantasmal, onHitEffect.DamageType);
        Assert.Equal(12, onHitEffect.Damage);
    }

    [Fact]
    public void Apply_AttackableTarget_DealsTheDamageAndEmitsAnEventBeforeItsConsequences()
    {
        DealDamageOnHitEffect onHitEffect = new DealDamageOnHitEffect(DamageType.Magical, 5);

        onHitEffect.Apply(_owner, _target, _world, _eventBag);

        Assert.Equal(95, _target.GetResourceCurrentValue(CharacterResource.Hp));
        Assert.Equal(new DealDamageOnHitEffectEvent(_owner, _target, new AttackResult(5), onHitEffect), _eventBag.Events.First());
    }

    [Fact]
    public void Apply_DamageIsReducedByTheTargetResistance()
    {
        _target.AlterStat(CharacterStat.PhysicalResistance, 100, _eventBag);

        new DealDamageOnHitEffect(DamageType.Physical, 10).Apply(_owner, _target, _world, _eventBag);

        Assert.Equal(95, _target.GetResourceCurrentValue(CharacterResource.Hp));
    }

    [Fact]
    public void Apply_TargetThatCannotBeAttacked_DoesNothing()
    {
        Signpost signpost = new Signpost(Guid.NewGuid(), SignpostMessage.RickardsArmory);

        new DealDamageOnHitEffect(DamageType.True, 10).Apply(_owner, signpost, _world, _eventBag);

        Assert.Empty(_eventBag.Events);
    }

    [Fact]
    public void MeleeAttackAction_WeaponWithOnHitEffect_AppliesItAfterAHit()
    {
        LongSword sword = new LongSword(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0), Material.Iron);
        sword.AddOnHitEffect(new DealDamageOnHitEffect(DamageType.True, 5));
        _owner.EquipItem(sword, BodyPart.MainHand, _eventBag);
        _owner.AlterStat(CharacterStat.MeleeHit, 100, _eventBag);
        _owner.AlterStat(CharacterStat.MeleeCrit, -100, _eventBag);
        MeleeAttackAction action = new MeleeAttackAction(new Point(2, 1));

        _owner.PerformAction(action, _world, _eventBag);

        Assert.Equal(100 - 38 - 5, _target.GetResourceCurrentValue(CharacterResource.Hp));
        Assert.Contains(_eventBag.Events, x => x is DealDamageOnHitEffectEvent);
    }

    [Fact]
    public void Prediction_IncludesOnHitDamageOnlyWhenTheTargetSurvivesTheStrike()
    {
        DealDamageOnHitEffect effect = new DealDamageOnHitEffect(DamageType.Magical, 10);
        _target.AlterStat(CharacterStat.MagicalResistance, 100, _eventBag);
        Attack attack = new Attack(_owner, AttackType.Ranged, DamageType.Physical, 20, 100, 0, new List<OnHitEffect> { effect });
        Assert.Equal(25, _target.PredictAttack(attack).ExpectedDamage);
        _target.AlterResourceCurrentValue(CharacterResource.Hp, -80, _eventBag);
        Assert.Equal(20, _target.PredictAttack(attack).ExpectedDamage);
    }
}
