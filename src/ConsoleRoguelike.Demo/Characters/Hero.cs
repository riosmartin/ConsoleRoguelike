using ConsoleRoguelike.GameRules.Characters;

namespace ConsoleRoguelike.Demo.Characters;

public class Hero : PlayerCharacter
{
    public Hero(Guid id, string name, int maxHp, int maxSp) : base(id, name, maxHp, maxSp)
    {

    }
}