using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;

namespace ConsoleRoguelike.Demo.Characters.Actions.Results;

public record PartyMemberOutsideTentResult : ActionResult
{
    public PlayerCharacter Character { get; }
    public PartyMemberOutsideTentResult(PlayerCharacter character) => Character = character ?? throw new ArgumentNullException(nameof(character));
}