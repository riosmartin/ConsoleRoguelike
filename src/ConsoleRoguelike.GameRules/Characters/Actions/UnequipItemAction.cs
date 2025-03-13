using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.GameRules.Characters.Actions;

public class UnequipItemAction : CharacterAction
{
    public Dictionary<CharacterResource, int> ActionCosts { get; }
    public BodyPart BodyPart { get; }

    public UnequipItemAction(BodyPart bodyPart)
    {
        ActionCosts = new Dictionary<CharacterResource, int>() { { CharacterResource.Sp, 1 } };
        BodyPart = bodyPart;
    }

    public void Perform(Character performer, GameState gameState, EventBag eventBag)
    {
        Humanoid humanoid = (Humanoid)performer;
        humanoid.UnequipItem(BodyPart, eventBag);
    }

    public ActionResult Validate(Character performer, GameState gameState)
    {
        if (performer is not Humanoid humanoid)
            return new InvalidPerformerResult(performer);

        if (humanoid.GetEquipment(BodyPart) is null)
            return new NoItemEquippedResult(performer, BodyPart);

        return new SuccessfulActionResult();
    }
}