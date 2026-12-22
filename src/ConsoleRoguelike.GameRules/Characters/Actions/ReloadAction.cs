using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Characters.Actions;

public class ReloadAction : CharacterAction
{
    public bool ConsumesTurn => true;

    public ActionResult Validate(Character performer, World world)
    {
        if (performer is not Humanoid humanoid || humanoid.GetEquipment(BodyPart.MainHand) is not ReloadableWeapon weapon || weapon.IsLoaded)
            return new InvalidTargetResult();
        return humanoid.GetItems().Any(item => item.GetType() == weapon.AmmoType)
            ? new SuccessfulActionResult() : new NotEnoughAmmoResult();
    }

    public void Perform(Character performer, World world, EventBag eventBag)
    {
        ((ReloadableWeapon)((Humanoid)performer).GetEquipment(BodyPart.MainHand)).Reload();
        eventBag.AddEvent(new CrossbowReloadedEvent(performer));
    }

    public Dictionary<CharacterResource, int> GetActionCosts(Character performer) => new();
}
