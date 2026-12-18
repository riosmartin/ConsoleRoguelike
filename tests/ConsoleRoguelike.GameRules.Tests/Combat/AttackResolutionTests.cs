namespace ConsoleRoguelike.GameRules.Tests.Combat;

public class AttackResolutionTests
{
    [Theory]
    [InlineData(AttackType.Melee)]
    [InlineData(AttackType.Ranged)]
    public void Prediction_IncludesAccuracyDodgeCritAndResistance(AttackType type)
    {
        TestHumanoid defender = new TestHumanoid(maxHp: 100);
        EventBag events = new EventBag();
        defender.AlterStat(CharacterStat.Dodge, 20, events);
        defender.AlterStat(CharacterStat.PhysicalResistance, 50, events);
        Attack attack = new Attack(new TestCreature(), type, DamageType.Physical, 60, 75, 10, null);

        AttackPrediction prediction = defender.PredictAttack(attack);

        Assert.Equal(60, prediction.HitChance, 6);
        Assert.Equal(6, prediction.CritChance, 6);
        Assert.Equal(40, prediction.ExpectedDamage);
        Assert.Equal(100, defender.GetResourceCurrentValue(CharacterResource.Hp));
    }

    [Theory]
    [InlineData(0, 0, 100, AttackResultType.Missed, 0)]
    [InlineData(100, 100, 100, AttackResultType.Dodged, 0)]
    [InlineData(100, 0, 0, AttackResultType.Hit, 40)]
    [InlineData(100, 0, 100, AttackResultType.Hit, 60)]
    public void Resolution_MatchesPredictionAtProbabilityBoundaries(int hit, int dodge, int crit, AttackResultType type, int damage)
    {
        TestHumanoid defender = new TestHumanoid(maxHp: 100);
        EventBag events = new EventBag();
        defender.AlterStat(CharacterStat.Dodge, dodge, events);
        defender.AlterStat(CharacterStat.PhysicalResistance, 50, events);
        Attack attack = new Attack(new TestCreature(), AttackType.Melee, DamageType.Physical, 60, hit, crit, null);
        World world = new TestWorldBuilder().WithInhabitant(defender, new Point(1, 1)).Build();

        Assert.Equal(40, defender.PredictAttack(attack).ExpectedDamage);
        AttackResult result = defender.ReceiveAttack(attack, world, events);
        Assert.Equal(type, result.Type);
        Assert.Equal(damage, result.DamageDealt);
        Assert.Equal(type == AttackResultType.Hit && crit == 100, result.IsCritical);
        Assert.Equal(100 - damage, defender.GetResourceCurrentValue(CharacterResource.Hp));
    }
}
