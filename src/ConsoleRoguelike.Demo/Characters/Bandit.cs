using ConsoleRoguelike.Demo.Characters.AI;
using ConsoleRoguelike.GameRules.Characters.Factions;

namespace ConsoleRoguelike.Demo.Characters;

public class Bandit : BaseNpc
{
    public Bandit(Guid id, string name) : base(id, name, 100, 60, null, CreateAI())
    {
        AddFaction(CharacterFaction.Criminal);
        AddEnemyFaction(CharacterFaction.Player);
        AddEnemyFaction(CharacterFaction.Citizen);
    }

    //It chases its enemy factions in sight, since it is hostile to them.
    private static CharacterAI CreateAI()
    {
        CharacterDetector targetDetector = new CharacterDetector();
        return new CharacterAI(new AttackBehavior(targetDetector), new RoamBehavior(new Random()));
    }
}
