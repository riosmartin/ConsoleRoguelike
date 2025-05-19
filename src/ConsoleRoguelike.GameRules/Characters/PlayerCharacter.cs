using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Characters;

public abstract class PlayerCharacter : BaseHumanoid, Humanoid
{
    private CharacterAction _nextAction;

    protected PlayerCharacter(Guid id, string name, int maxHp, int maxSp) : base(id, name, maxHp, maxSp, null)
    {
        _nextAction = null;
    }

    public override CharacterAction GetAction(World world)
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