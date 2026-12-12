using ConsoleRoguelike.Demo.Characters.AI;
using ConsoleRoguelike.Demo.Characters.Conversations.Guard;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Factions;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Characters;

/// <summary>
/// Roams attacking any criminal it sees, and defends the citizens: it is also hostile to the factions that the citizens are hostile to.
/// </summary>
public class Guard : BaseNpc
{
    public Guard(Guid id, string name) : base(id, name, 120, 80, new GuardConversation(), CreateAI())
    {
        AddFaction(CharacterFaction.Citizen);
    }

    public override bool IsHostileTo(Character character, World world)
    {
        return base.IsHostileTo(character, world) || character.Factions.Any(x => world.IsFactionHostileTo(CharacterFaction.Citizen, x));
    }

    private static CharacterAI CreateAI()
    {
        CharacterDetector targetDetector = new CharacterDetector(new DetectionRule(x => x.HasFaction(CharacterFaction.Criminal)));
        return new CharacterAI(new AttackBehavior(targetDetector), new RoamBehavior(new Random()));
    }
}
