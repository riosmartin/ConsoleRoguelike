using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.GameRules.Characters.Buffs;

public class AdrenalineRushBuff : Buff
{
    public override int? ExpiresAtRound { get; }
    public AdrenalineRushBuff(int? expiresAtRound) => ExpiresAtRound = expiresAtRound;

    public override void Apply(Character character, EventBag events) => Alter(character, 25, events);
    public override void Remove(Character character, EventBag events) => Alter(character, -25, events);

    private static void Alter(Character character, int amount, EventBag events)
    {
        character.AlterStat(CharacterStat.Resilience, amount, events);
        character.AlterStat(CharacterStat.MeleeCrit, amount, events);
        character.AlterStat(CharacterStat.RangedCrit, amount, events);
    }
}