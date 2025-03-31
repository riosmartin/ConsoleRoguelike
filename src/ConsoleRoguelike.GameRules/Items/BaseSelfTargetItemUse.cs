using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Items;

public abstract class BaseSelfTargetItemUse : SelfTargetItemUse
{
    public int Cooldown { get; }
    public int RemainingCooldown { get; private set; }
    public abstract Dictionary<CharacterResource, int> UseCost { get; }
    public abstract void Use(Humanoid user, Item item, World world, EventBag eventBag);
    public abstract ActionResult ValidateUse(Humanoid user, Item item, World world);

    protected BaseSelfTargetItemUse(int cooldown, int remainingCooldown)
    {
        Cooldown = cooldown;
        RemainingCooldown = remainingCooldown;
    }

    public virtual void AfterUsed(Humanoid user, Item item, World world)
    {
        RemainingCooldown = Cooldown;
    }

    public void ReduceCooldown()
    {
        if (RemainingCooldown > 0)
            RemainingCooldown--;
    }
}