using ConsoleRoguelike.Demo.Skills.Abilities.Events;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Abilities;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Characters.Attributes;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Skills.Abilities.BlueMagic;

public class MysticAugmentAbility : ItemTargetAbility, CharacterAbility
{
    public const int BaseQualityImprovement = 5;
    public int Cooldown => 60;
    public bool ConsumesTurn => true;
    public Dictionary<CharacterResource, int> AbilityCosts { get; private set; }
    public CharacterSkill ParentSkill { get; private set; }
    public int MinimumSkillRequired { get; private set; }

    public MysticAugmentAbility()
    {
        AbilityCosts = new Dictionary<CharacterResource, int>() { { CharacterResource.BlueMana, 1 } };
        ParentSkill = CharacterSkill.BlueMagic;
        MinimumSkillRequired = 1;
    }

    public int GetAdjustedQualityImprovement(Character caster)
    {
        return AbilityScaling.GetScaledValue(BaseQualityImprovement, caster.GetAttribute(CharacterAttribute.Intelligence), caster.GetSkill(ParentSkill));
    }

    public void Cast(Character caster, Item targetItem, World world, EventBag eventBag)
    {
        int qualityImprovement = GetAdjustedQualityImprovement(caster);
        int previousQuality = targetItem.Quality.CurrentValue;
        targetItem.AlterQuality(qualityImprovement, eventBag);
        eventBag.AddEvent(new MysticAugmentAbilityEvent(caster, targetItem, qualityImprovement));
        int xp = targetItem.Quality.CurrentValue > previousQuality ? SkillExperience.DirectXp : SkillExperience.FailedXp(SkillExperience.DirectXp);
        SkillExperience.Award(caster, ParentSkill, xp, eventBag);
    }

    public ActionResult ValidateCasting(Character caster, Item targetItem, World world)
    {
        if (caster is not Humanoid)
            return new InvalidPerformerResult(caster);

        return new SuccessfulActionResult();
    }

    public bool ValidateTargetItem(Item targetItem)
    {
        return targetItem.Category == ItemCategory.ConsumablePotion || targetItem.Category == ItemCategory.Wand;
    }
}
