using ConsoleRoguelike.Demo.Characters.AI;
using ConsoleRoguelike.GameRules.Characters.Factions;

namespace ConsoleRoguelike.Demo.Characters;

/// <summary>
/// Minds its own business, unless someone from outside the wilderness gets too close.
/// </summary>
public class GiantRat : BaseAnimal
{
    private const int AggroDistance = 2;
    private const int StepChance = 20;

    public GiantRat(Guid id) : base(id, 20, 60, 5, 50, 0, 1, CreateAI())
    {
        AddFaction(CharacterFaction.Wilderness);
    }

    private static CharacterAI CreateAI()
    {
        CharacterDetector targetDetector = new CharacterDetector(new DetectionRule(x => !x.HasFaction(CharacterFaction.Wilderness), AggroDistance));
        return new CharacterAI(new AttackBehavior(targetDetector), new WanderBehavior(new Random(), StepChance));
    }
}
