using ConsoleRoguelike.Demo.Characters.AI;
using ConsoleRoguelike.GameRules.Characters.Factions;

namespace ConsoleRoguelike.Demo.Characters;

/// <summary>
/// Roams looking for prey, and also attacks anyone from outside the wilderness that comes close.
/// </summary>
public class Wolf : BaseAnimal
{
    private const int AggroDistance = 5;

    public Wolf(Guid id) : base(id, 40, 100, 10, 75, 3, 5, CreateAI())
    {
        AddFaction(CharacterFaction.Wilderness);
        AddFaction(CharacterFaction.Hunter);
        AddEnemyFaction(CharacterFaction.Prey);
    }

    private static CharacterAI CreateAI()
    {
        //Prey is an enemy faction, so it is chased whenever it is in sight. The rule is for intruders that come too close.
        CharacterDetector targetDetector = new CharacterDetector(new DetectionRule(x => !x.HasFaction(CharacterFaction.Wilderness), AggroDistance));
        return new CharacterAI(new AttackBehavior(targetDetector), new RoamBehavior(new Random()));
    }
}
