using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.GameRules.Events;

public record CharacterEquippedItemEvent : Event
{
    public Character Character { get; }
    public Item Item { get; }
    public BodyPart BodyPart { get; }

    public CharacterEquippedItemEvent(Character character, Item item, BodyPart bodyPart)
    {
        Character = character ?? throw new ArgumentNullException(nameof(character));
        Item = item ?? throw new ArgumentNullException(nameof(item));
        BodyPart = bodyPart;
    }
}