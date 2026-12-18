using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;

namespace ConsoleRoguelike.Demo.Characters.Actions.Results;

public record PartyMemberCannotPayRestResult(PlayerCharacter Character) : ActionResult;
