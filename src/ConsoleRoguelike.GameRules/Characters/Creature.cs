namespace ConsoleRoguelike.GameRules.Characters;

public abstract class Creature : BaseCharacter
{
    protected Creature(Guid id, string name, int maxHp, int maxSp) : base(id, name, maxHp, maxSp, null)
    {

    }
}

