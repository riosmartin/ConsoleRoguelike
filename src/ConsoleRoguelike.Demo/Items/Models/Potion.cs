using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Worlds;
using ConsoleRoguelike.GameRules.Shared;

namespace ConsoleRoguelike.Demo.Items.Models;

public abstract class Potion : BaseItem
{
    protected Potion(ResourceI condition, int quality) : base(Guid.NewGuid(), ItemCategory.ConsumablePotion, condition, 0.2f, quality, 50)
    {
        UseCost = new Dictionary<CharacterResource, int>() { { CharacterResource.Sp, 1 } };

    }

    public void AfterUsed(Humanoid user, World world)
    {
        user.RemoveItem(this);
        user.AddItem(new PotionFlask());
    }

    public abstract void Use(Humanoid user, World world, EventBag eventBag);

    public abstract ActionResult ValidateUse(Humanoid user, World world);
}