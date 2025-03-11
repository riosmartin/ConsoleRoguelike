using ConsoleRoguelike.Shared;

namespace ConsoleRoguelike.GameRules.Characters;

public abstract class Npc : BaseCharacter
{
    protected Npc(string name, int maxHp, int maxSp) : base(name, maxHp, maxSp)
    {

    }
}