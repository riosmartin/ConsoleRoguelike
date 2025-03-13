using ConsoleRoguelike.GameRules.Characters.Bodies;

namespace ConsoleRoguelike.GameRules.Characters.Actions.Results;

public record NoItemEquippedResult : ActionResult
{
    public Character Performer { get; }
    public BodyPart BodyPart { get; }

    public NoItemEquippedResult(Character performer, BodyPart bodyPart)
    {
        Performer = performer ?? throw new ArgumentNullException(nameof(performer));
        BodyPart = bodyPart;
    }
}