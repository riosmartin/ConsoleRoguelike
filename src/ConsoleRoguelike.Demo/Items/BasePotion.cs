using ConsoleRoguelike.Demo.Items.Instances;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Items;

public abstract class BasePotion : BaseUsableOnSelfItem
{
    public BasePotion(Guid id,
                      ItemCondition condition, 
                      ItemQuality quality, 
                      int baseValue) : base(id,ItemCategory.ConsumablePotion, condition, quality, 0.2f, baseValue, 0, 0)
    {

    }

    public int GetRestoration(Character user, int baseRestoration)
        => (int)Math.Round(this.GetAdjustedValue(baseRestoration) * (1 + user.GetStat(CharacterStat.PotionEfficiency) / 100f));

    protected void RestoreResources(Humanoid user, IEnumerable<CharacterResource> resources, int amount, EventBag events)
    {
        Dictionary<CharacterResource, int> restored = new();
        foreach (CharacterResource resource in resources)
        {
            int before = user.GetResourceCurrentValue(resource);
            user.AlterResourceCurrentValue(resource, amount, events);
            restored[resource] = user.GetResourceCurrentValue(resource) - before;
        }
        if (restored.Values.Any(x => x > 0))
            ConsoleRoguelike.GameRules.Characters.Skills.SkillExperience.Award(user, ConsoleRoguelike.GameRules.Characters.Skills.CharacterSkill.Alchemy, 2, events);
        events.AddEvent(new ConsoleRoguelike.Demo.Items.Events.PotionConsumedEvent(user, this, restored));
    }

    public override void AfterUsed(Humanoid user, World world, EventBag eventBag)
    {
        user.RemoveItem(this);
        user.AddItem(new EmptyFlask(Guid.NewGuid(), new ItemCondition(100), new ItemQuality(100)));
    }
}