using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Abilities;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Crafting;

namespace ConsoleRoguelike.Application.Screens.Skills;

public record SkillUnlock(CharacterSkill Skill, int RequiredLevel, CharacterAbility Ability, Recipe Recipe)
{
    public bool IsAvailable(PlayerCharacter hero) => Recipe is not null ? hero.KnowsRecipe(Recipe)
        : Ability is PassiveAbility passive ? hero.IsPassiveActive(passive) : hero.HasEnoughSkill(Ability);

    public string Kind => GameTexts.Instance.Get(Recipe is not null ? "ui-unlock-recipe"
        : Ability is PassiveAbility ? "ui-unlock-passive" : "ui-unlock-active");

    public string Name => Recipe is not null ? GameIdentities.Instance.RecipeIdentityProvider.Get(Recipe).Name
        : GameIdentities.Instance.AbilityIdentityProvider.Get(Ability).Name;
}