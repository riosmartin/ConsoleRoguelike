using ConsoleRoguelike.Demo.Characters.AI;
using ConsoleRoguelike.GameRules.Characters.Factions;

namespace ConsoleRoguelike.Demo.Characters;

/// <summary>
/// Runs away from everyone that isn't a prey too. It can't attack.
/// </summary>
public class Bunny : BaseAnimal
{
    private const int FleeDistance = 5;
    private const int StepChance = 20;

    public Bunny(Guid id) : base(id, 10, 0, 1, 1, CreateAI())
    {
        AddFaction(CharacterFaction.Wilderness);
        AddFaction(CharacterFaction.Prey);
    }

    private static CharacterAI CreateAI()
    {
        CharacterDetector threatDetector = new CharacterDetector(new DetectionRule(x => !x.HasFaction(CharacterFaction.Prey), FleeDistance));
        return new CharacterAI(new FleeBehavior(threatDetector), new WanderBehavior(new Random(), StepChance));
    }
}
