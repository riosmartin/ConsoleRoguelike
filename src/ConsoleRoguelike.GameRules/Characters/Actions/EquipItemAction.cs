using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Characters.Actions;

public class EquipItemAction : CharacterAction
{
    private const int BaseSpCost = 50;
    public Item Item { get; }
    public BodyPart BodyPart { get; }

    public EquipItemAction(Item item, BodyPart bodyPart)
    {
        Item = item ?? throw new ArgumentNullException(nameof(item));
        BodyPart = bodyPart;
    }

    public void Perform(Character performer, World world, EventBag eventBag)
    {
        Humanoid humanoid = (Humanoid)performer;
        humanoid.EquipItem(Item, BodyPart, eventBag);
    }

    public ActionResult Validate(Character performer, World world)
    {
        if (performer is not Humanoid humanoid)
            return new InvalidPerformerResult(performer);

        if (!humanoid.CanEquip(Item, BodyPart))
            return new UnableToEquipItemResult(performer, Item, BodyPart);

        return new SuccessfulActionResult();
    }

    public Dictionary<CharacterResource, int> GetActionCosts(Character performer)
    {
        return new Dictionary<CharacterResource, int> { { CharacterResource.Sp, BaseSpCost } };
    }
}