namespace ConsoleRoguelike.GameRules.Characters.Buffs;

public class ParryBuff : TurnBuff
{
    public ParryBuff(int turnsRemaining, bool deferred) : base(turnsRemaining, deferred) { }
}
