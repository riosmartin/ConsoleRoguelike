using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.GameRules.Characters.Actions;

public class EquipItemAction : CharacterAction
{
    public Dictionary<CharacterResource, int> ActionCosts { get; }
    public Item Item { get; }
    public BodyPart BodyPart { get; }

    public EquipItemAction(Item item, BodyPart bodyPart)
    {
        ActionCosts = new Dictionary<CharacterResource, int>() { { CharacterResource.Sp, 1 } };
        Item = item ?? throw new ArgumentNullException(nameof(item));
        BodyPart = bodyPart;
    }

    public void Perform(Character performer, GameState gameState, EventBag eventBag)
    {
        Humanoid humanoid = (Humanoid)performer;
        humanoid.EquipItem(Item, BodyPart, eventBag);
    }

    public ActionResult Validate(Character performer, GameState gameState)
    {
        if (performer is not Humanoid humanoid)
            return new InvalidPerformerResult(performer);

        if (!humanoid.CanEquip(Item, BodyPart))
            return new UnableToEquipItemResult(performer, Item, BodyPart);

        return new SuccessfulActionResult();
    }
}