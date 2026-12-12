using ConsoleRoguelike.Demo.Characters.AI;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Characters.Conversations;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Characters;

/// <summary>
/// A humanoid that decides its actions with an AI.
/// </summary>
public abstract class BaseNpc : BaseHumanoid
{
    private readonly CharacterAI _ai;

    protected BaseNpc(Guid id, string name, int maxHp, int maxSp, Conversation conversation, CharacterAI ai) : base(id, name, maxHp, maxSp, conversation)
    {
        _ai = ai ?? throw new ArgumentNullException(nameof(ai));
    }

    public override CharacterAction GetAction(World world)
    {
        return _ai.GetAction(this, world);
    }

    public override void OnPlayerLeftMap()
    {
        base.OnPlayerLeftMap();
        _ai.OnPlayerLeftMap();
    }
}
