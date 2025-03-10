using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.Shared;
using ConsoleRoguelike.GameRules.Combat;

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

    public override Attack GetMeleeAttack()
    {
        return new Attack(4);
    }

    public override Attack GetRangedAttack()
    {
        return new Attack(3);
    }

    public void SetNextAction(CharacterAction action)
    {
        _nextAction = action;
    }
}