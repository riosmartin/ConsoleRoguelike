using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.GameRules.Characters.Actions.Results;

public record UnableToEquipItemResult : ActionResult
{
    public Character Performer { get; }
    public Item Item { get; }
    public BodyPart BodyPart { get; }

    public UnableToEquipItemResult(Character performer, Item item, BodyPart bodyPart)
    {
        Performer = performer ?? throw new ArgumentNullException(nameof(performer));
        Item = item ?? throw new ArgumentNullException(nameof(item));
        BodyPart = bodyPart;
    }
}