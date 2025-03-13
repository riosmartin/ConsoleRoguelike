using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.Shared;
using ConsoleRoguelike.GameRules.Combat;

namespace ConsoleRoguelike.GameRules.Characters;

public class Hero : BaseHumanoid, Humanoid
{
    private CharacterAction _nextAction;

    public Hero(int maxHp, int maxSp) : base("Potamia", maxHp, maxSp)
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