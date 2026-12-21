namespace ConsoleRoguelike.GameRules.Characters.Buffs;

public class StaggerBuff : TurnBuff
{
    public StaggerBuff(int turnsRemaining, bool deferred) : base(turnsRemaining, deferred) { }
}
