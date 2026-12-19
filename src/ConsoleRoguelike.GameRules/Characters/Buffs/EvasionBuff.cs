using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.GameRules.Characters.Buffs;

public class EvasionBuff : Buff
{
    public override int? ExpiresAtRound { get; }
    public float Dodge { get; }

    public EvasionBuff(int? expiresAtRound, float dodge)
    {
        ExpiresAtRound = expiresAtRound;
        Dodge = dodge;
    }

    public override void Apply(Character character, EventBag events) => character.AlterStat(CharacterStat.Dodge, Dodge, events);
    public override void Remove(Character character, EventBag events) => character.AlterStat(CharacterStat.Dodge, -Dodge, events);
}