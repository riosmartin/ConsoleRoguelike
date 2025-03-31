using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Items;

public abstract class Consumable : BaseItem, SelfTargetItemUse
{
    public Dictionary<CharacterResource, int> UseCost { get; }

    public void AfterUsed(Humanoid user, World world)
    {
        user.RemoveItem(this);
    }

    public abstract void Use(Humanoid user, World world, EventBag eventBag);

    public abstract ActionResult ValidateUse(Humanoid user, World world);
}