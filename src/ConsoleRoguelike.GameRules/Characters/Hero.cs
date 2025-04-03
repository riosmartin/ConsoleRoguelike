using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Characters;

public class Hero : BaseHumanoid, Humanoid
{
    private CharacterAction _nextAction;

    public Hero(int maxHp, int maxSp) : base("Potamia", maxHp, maxSp)
    {
        _nextAction = null;
    }

    public override CharacterAction GetAction(World world)
    {
        CharacterAction action = _nextAction;
        _nextAction = null;
        return action;
    }

    public override Attack GetMeleeAttack()
    {
        //TODO : get damage from weapons
        return new Attack(4, DamageType.Physical);
    }

    public override Attack GetRangedAttack()
    {
        return new Attack(3, DamageType.Physical);
    }

    public void SetNextAction(CharacterAction action)
    {
        _nextAction = action;
    }
}