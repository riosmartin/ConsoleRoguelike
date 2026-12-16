namespace ConsoleRoguelike.GameRules.Characters.Abilities;

public interface ActiveAbility : Ability
{
    public int Cooldown { get; }
    public Dictionary<CharacterResource, int> AbilityCosts { get; }
    public bool ConsumesTurn { get; }
}