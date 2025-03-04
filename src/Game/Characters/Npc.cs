using ConsoleRoguelike.Shared;

namespace ConsoleRoguelike.GameRules.Characters;

public abstract class Npc : BaseCharacter
{
    protected Npc(string name, ResourceI hp, ResourceI mp, ResourceI sp, ResourceI food) : base(name, hp, mp, sp, food)
    {

    }
}