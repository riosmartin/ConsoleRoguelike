using ConsoleRoguelike.GameRules.Combat;

namespace ConsoleRoguelike.GameRules.Characters;

public abstract class Creature : BaseCharacter
{
    protected Creature(Guid id, string name, int maxHp) : base(id, name, maxHp, null)
    {

    }

    public override int GetResistance(Resistance resistance)
    {
        return 0;
    }
}

