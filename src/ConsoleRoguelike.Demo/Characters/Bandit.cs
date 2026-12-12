using ConsoleRoguelike.Demo.Characters.AI;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Factions;

namespace ConsoleRoguelike.Demo.Characters;

public class Bandit : BaseNpc
{
    public Bandit(Guid id, string name) : base(id, name, 100, 60, null, CreateAI())
    {
        AddFaction(CharacterFaction.Criminal);
    }

    private static CharacterAI CreateAI()
    {
        CharacterDetector targetDetector = new CharacterDetector(new DetectionRule(IsVictim));
        return new CharacterAI(new AttackBehavior(targetDetector), new RoamBehavior(new Random()));
    }

    private static bool IsVictim(Character character)
    {
        return character.HasFaction(CharacterFaction.Citizen) && !character.HasFaction(CharacterFaction.Criminal);
    }
}
