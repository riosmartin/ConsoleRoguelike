using ConsoleRoguelike.Demo.Items.Instances;
using ConsoleRoguelike.Demo.Skills.Abilities.Events;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Abilities;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Characters.Attributes;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Skills.Abilities.BlackMagic;

public class RottingFeastAbility : ItemTargetAbility, CharacterAbility
{
    public const int BaseHealing = 4;
    public int Cooldown => 5;
    public bool ConsumesTurn => true;
    public Dictionary<CharacterResource, int> AbilityCosts { get; private set; }
    public CharacterSkill ParentSkill { get; private set; }
    public int MinimumSkillRequired { get; private set; }

    public RottingFeastAbility()
    {
        AbilityCosts = new Dictionary<CharacterResource, int>() { { CharacterResource.BlackMana, 1 } };
        ParentSkill = CharacterSkill.BlackMagic;
        MinimumSkillRequired = 1;
    }

    public int GetMinHealing(Character caster)
    {
        return (int)(BaseHealing * (1f + caster.GetAttribute(CharacterAttribute.Intelligence) / 20f + caster.GetSkill(ParentSkill) / 50f));
    }

    public int GetMaxHealing(Character caster)
    {
        return GetMinHealing(caster) * 2;
    }

    public int GetTotalHealing(Character caster, Item item)
    {
        return (int)(GetMinHealing(caster) * (1f + (item.Condition.CurrentValue / 200f) + (item.Quality.CurrentValue / 200f)));
    }

    public void Cast(Character caster, Item targetItem, World world, EventBag eventBag)
    {
        Humanoid humanoid = (Humanoid)caster;
        humanoid.RemoveItem(targetItem);
        humanoid.AddItem(new RottenMatter(Guid.NewGuid(), new ItemCondition(100), new ItemQuality(100)));
        int healing = GetTotalHealing(caster, targetItem);
        caster.AlterResourceCurrentValue(CharacterResource.Hp, healing, eventBag);
        eventBag.AddEvent(new RottingFeastAbilityEvent(caster, targetItem, healing));
        SkillExperience.Award(caster, ParentSkill, SkillExperience.DirectXp, eventBag);
    }

    public ActionResult ValidateCasting(Character caster, Item targetItem, World world)
    {
        if (caster is not Humanoid)
            return new InvalidPerformerResult(caster);

        return new SuccessfulActionResult();
    }

    public bool ValidateTargetItem(Item targetItem)
    {
        return targetItem.Category is ItemCategory.ConsumableFoodIngredient or ItemCategory.ConsumableFoodBasic or ItemCategory.ConsumableDish;
    }
}
