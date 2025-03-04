using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.Shared;

namespace ConsoleRoguelike.GameRules.Characters;

public class Hero : BaseCharacter
{
    private CharacterAction _nextAction;

    public Hero(ResourceI hp, ResourceI mp, ResourceI sp, ResourceI food) : base("Potamia", hp, mp, sp, food)
    {
        _nextAction = null;
    }

    public override CharacterAction GetAction(GameState gameState)
    {
        CharacterAction action = _nextAction;
        _nextAction = null;
        return action;
    }

    public void SetNextAction(CharacterAction action)
    {
        _nextAction = action;
    }
}