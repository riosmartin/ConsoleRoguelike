using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Worlds;
using ConsoleRoguelike.GameRules.Shared;

namespace ConsoleRoguelike.Demo.Items;

public abstract class Food : BaseItem, WorldRoundItemReactor
{
    public Dictionary<CharacterResource, int> UseCost { get; }
    
    protected Food(int rotFrequency, int condition, float weight, int quality, int baseValue) : base(Guid.NewGuid(), ItemCategory.ConsumableFood, new ResourceI(condition, 100), weight, quality, baseValue)
    {
        UseCost = new Dictionary<CharacterResource, int>() { { CharacterResource.Sp, 1 } };
        Set
        _rotFrequency = rotFrequency;
    }

    public void AfterUsed(Humanoid user, World world)
    {
        user.RemoveItem(this);
    }

    public abstract void Use(Humanoid user, World world, EventBag eventBag);

    public abstract ActionResult ValidateUse(Humanoid user, World world);

    public void OnWorldRoundStarted(World world, int currentRound, EventBag eventBag)
    {
        
    }
}