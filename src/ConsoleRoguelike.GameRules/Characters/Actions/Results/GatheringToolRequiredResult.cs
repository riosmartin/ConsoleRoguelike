using ConsoleRoguelike.GameRules.Gathering;

namespace ConsoleRoguelike.GameRules.Characters.Actions.Results;

public record GatheringToolRequiredResult(GatheringActivity Activity) : ActionResult;
