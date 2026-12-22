namespace ConsoleRoguelike.GameRules.Characters.Buffs;

public abstract class TurnBuff : Buff
{
    public int TurnsRemaining { get; protected set; }
    public bool Deferred { get; protected set; }

    protected TurnBuff(int turnsRemaining, bool deferred)
    {
        TurnsRemaining = turnsRemaining;
        Deferred = deferred;
    }

    public bool Advance()
    {
        if (Deferred)
        {
            Deferred = false;
            return false;
        }
        return --TurnsRemaining <= 0;
    }
}
