using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Items.Uses;

public class ConsumableUseOnSelf : SelfTargetItemUse
{
    public Dictionary<CharacterResource, int> UseCost { get; }
    public Dictionary<CharacterResource, int> ResourcesToAlter { get; }

    public ConsumableUseOnSelf(int spCost, Dictionary<CharacterResource, int> resourcesToAlter)
    {
        UseCost = new Dictionary<CharacterResource, int> { { CharacterResource.Sp, spCost } };
        ResourcesToAlter = resourcesToAlter ?? throw new ArgumentNullException(nameof(resourcesToAlter));
    }

    public void AfterUsed(Humanoid user, Item item, World world)
    {
        user.RemoveItem(item);
    }

    public void Use(Humanoid user, Item item, World world, EventBag eventBag)
    {
        foreach (KeyValuePair<CharacterResource, int> resourceToAlter in ResourcesToAlter)
        {
            user.AlterResourceCurrentValue(resourceToAlter.Key, resourceToAlter.Value, eventBag);
        }
    }

    public ActionResult ValidateUse(Humanoid user, Item item, World world)
    {
        return new SuccessfulActionResult();
    }
}