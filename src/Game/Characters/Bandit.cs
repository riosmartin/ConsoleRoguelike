using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.Shared;

namespace ConsoleRoguelike.GameRules.Characters;

public class Bandit : Npc
{
    public Bandit(string name, ResourceI hp, ResourceI mp, ResourceI sp, ResourceI food) : base(name, hp, mp, sp, food)
    {

    }

    public override CharacterAction GetAction(GameState gameState)
    {
        //Follow and attack citizens and player
        return new PassAction();
    }

}