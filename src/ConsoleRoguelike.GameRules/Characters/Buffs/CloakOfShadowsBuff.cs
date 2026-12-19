using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.GameRules.Characters.Buffs;

public class CloakOfShadowsBuff : Buff
{
    public override int? ExpiresAtRound { get; }

    public CloakOfShadowsBuff(int? expiresAtRound) => ExpiresAtRound = expiresAtRound;

    public override void Apply(Character character, EventBag events) => character.AlterStat(CharacterStat.DodgeMultiplier, 100, events);
    public override void Remove(Character character, EventBag events) => character.AlterStat(CharacterStat.DodgeMultiplier, -100, events);
}