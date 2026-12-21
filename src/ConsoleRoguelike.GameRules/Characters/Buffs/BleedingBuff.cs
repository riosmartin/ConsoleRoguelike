namespace ConsoleRoguelike.GameRules.Characters.Buffs;

public class BleedingBuff : TurnBuff
{
    public int Stacks { get; private set; }
    public Guid SourceId { get; private set; }

    public BleedingBuff(int turnsRemaining, bool deferred, int stacks, Guid sourceId)
        : base(turnsRemaining, deferred)
    {
        Stacks = stacks;
        SourceId = sourceId;
    }

    public void Refresh(Guid sourceId, bool deferred)
    {
        Stacks++;
        TurnsRemaining = 3;
        Deferred = deferred;
        SourceId = sourceId;
    }
}
