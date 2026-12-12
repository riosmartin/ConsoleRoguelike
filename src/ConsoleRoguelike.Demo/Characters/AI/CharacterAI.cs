using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Characters.AI;

/// <summary>
/// Decides the actions of an NPC with a list of behaviors, from the most to the least important.
/// </summary>
public class CharacterAI
{
    private readonly AIBehavior[] _behaviors;

    public CharacterAI(params AIBehavior[] behaviors)
    {
        _behaviors = behaviors ?? throw new ArgumentNullException(nameof(behaviors));
    }

    public CharacterAction GetAction(Character performer, World world)
    {
        foreach (AIBehavior behavior in _behaviors)
        {
            CharacterAction action = behavior.GetAction(performer, world);
            if (action is not null)
                return action;
        }

        return new PassAction();
    }

    public void OnPlayerLeftMap()
    {
        foreach (AIBehavior behavior in _behaviors)
        {
            behavior.OnPlayerLeftMap();
        }
    }
}
