using ConsoleRoguelike.Application.Presentation.Identities.Abilities;
using ConsoleRoguelike.Application.Presentation.Identities.Characters.Skills;
using ConsoleRoguelike.Application.Screens.Lists.Details;
using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Characters.Abilities;
using SadConsole.UI;

namespace ConsoleRoguelike.Application.Screens.Skills.Details;

public class AbilityDetailsWriter : ElementDetailsWriter<SkillUnlock>
{
    public void Write(SkillUnlock unlock, DetailsWriterContext context, ref int row, ControlHost controls, ScreenSurface screenSurface)
    {
        if (unlock.Recipe is not null)
        {
            WriteRecipe(unlock, context, ref row, controls);
            return;
        }

        CharacterAbility element = unlock.Ability;
        SkillIdentity skillIdentity = GameIdentities.Instance.SkillIdentityProvider.Get(element.ParentSkill);
        AbilityIdentity abilityIdentity = GameIdentities.Instance.AbilityIdentityProvider.Get(element);
        
        ListDetailsWriterUtils.CreateDefaultLabel($"{skillIdentity.Symbol} {abilityIdentity.Name} {skillIdentity.Symbol}", new Point(1, row++), skillIdentity.BrightColor, controls);
        row++;

        List<string> descriptionRows = StringSplit.SplitElegantly(abilityIdentity.Description, 40);
        foreach (string descriptionRow in descriptionRows)
        {
            ListDetailsWriterUtils.CreateDefaultLabel($"{descriptionRow}", new Point(1, row++), Color.AnsiWhite, controls);
        }
        row++;

        

        ListDetailsWriterUtils.CreateDefaultLabel(unlock.Kind, new Point(1, row++), Color.AnsiWhite, controls);
        ListDetailsWriterUtils.CreateDefaultLabel(GameTexts.Instance.Get("ui-ability-level-required", ("level", element.MinimumSkillRequired)), new Point(1, row++), Color.AnsiWhite, controls);
        if (element is PassiveAbility passive)
            ListDetailsWriterUtils.CreateDefaultLabel(GameTexts.Instance.Get(context.Hero.IsPassiveActive(passive) ? "ui-passive-active" : "ui-passive-inactive"), new Point(1, row++), Color.AnsiWhite, controls);

        if (element is ActiveAbility activeAbility)
        {
            ListDetailsWriterUtils.CreateDefaultLabel(GameTexts.Instance.Get("ui-ability-cast"), new Point(1, row++), ColorExtensions.DetailsTitleColor, controls);
            ListDetailsWriterUtils.CreateDefaultLabel(GameTexts.Instance.Get("ui-ability-cooldown", ("rounds", activeAbility.Cooldown)), new Point(1, row++), Color.AnsiWhite, controls);
            if (context.World is not null)
            {
                int remaining = context.Hero.GetAbilityCooldown(element, context.World.CurrentRound);
                if (remaining > 0)
                    ListDetailsWriterUtils.CreateDefaultLabel(GameTexts.Instance.Get("ui-ability-cooldown-remaining", ("rounds", remaining)), new Point(1, row++), Color.AnsiRedBright, controls);
            }
            if (activeAbility is TileTargetAbility tileAbility)
                ListDetailsWriterUtils.CreateDefaultLabel(GameTexts.Instance.Get("ui-item-range", ("range", tileAbility.Range)), new Point(1, row++), Color.AnsiWhite, controls);
            ColoredString costMessage = ListDetailsWriterUtils.CreateResourceCostString(activeAbility.AbilityCosts, activeAbility.ConsumesTurn);
            ListDetailsWriterUtils.CreateDefaultColoredLabel(costMessage, new Point(1, row++), HorizontalAlignment.Center, controls);
        }

        row++;
        List<ColoredString> useDescriptionRows = StringSplit.SplitElegantly(StringParsing.Parse(abilityIdentity.CastDescriptor.GetDescription(context.Hero, element)), 40);
        foreach (ColoredString descriptionRow in useDescriptionRows)
        {
            ListDetailsWriterUtils.CreateDefaultColoredLabel(descriptionRow, new Point(1, row++), HorizontalAlignment.Center, controls);
        }

        row++;
    }

    private static void WriteRecipe(SkillUnlock unlock, DetailsWriterContext context, ref int row, ControlHost controls)
    {
        var recipe = unlock.Recipe;
        var identity = GameIdentities.Instance.RecipeIdentityProvider.Get(recipe);
        ListDetailsWriterUtils.CreateDefaultLabel(identity.Name, new Point(1, row++), Color.AnsiWhiteBright, controls);
        ListDetailsWriterUtils.CreateDefaultLabel(unlock.Kind, new Point(1, row++), Color.AnsiWhite, controls);
        foreach (string line in StringSplit.SplitElegantly(identity.Description, 40))
            ListDetailsWriterUtils.CreateDefaultLabel(line, new Point(1, row++), Color.AnsiWhite, controls);
        row++;
        foreach (var requirement in recipe.UnlockedBy)
        {
            string skill = GameIdentities.Instance.SkillIdentityProvider.Get(requirement.Skill).Name;
            string text = GameTexts.Instance.Get("ui-recipe-base-requirement", ("skill", skill), ("level", requirement.RequiredAmount));
            ListDetailsWriterUtils.CreateDefaultLabel(text, new Point(1, row++), context.Hero.GetBaseSkill(requirement.Skill) >= requirement.RequiredAmount ? Color.AnsiGreenBright : Color.Gray, controls);
        }
        string status = context.Hero.HasLearnedRecipe(recipe) ? "ui-recipe-learned" : context.Hero.KnowsRecipe(recipe) ? "ui-recipe-unlocked" : "ui-recipe-locked";
        ListDetailsWriterUtils.CreateDefaultLabel(GameTexts.Instance.Get(status), new Point(1, row++), Color.AnsiWhite, controls);
        row++;
        ListDetailsWriterUtils.CreateDefaultLabel(GameTexts.Instance.Get("ui-crafting-requires"), new Point(1, row++), ColorExtensions.DetailsTitleColor, controls);
        foreach (var ingredient in recipe.Requirements.OfType<ConsoleRoguelike.GameRules.Crafting.IngredientRequirement>())
            ListDetailsWriterUtils.CreateDefaultLabel(GameTexts.Instance.Get("ui-item-stack", ("count", ingredient.Amount), ("item", CraftingPresentationUtils.GetIngredientName(ingredient))), new Point(1, row++), Color.AnsiWhite, controls);
        foreach (var source in recipe.Requirements.OfType<ConsoleRoguelike.GameRules.Crafting.SourceRequirement>())
            ListDetailsWriterUtils.CreateDefaultLabel(GameIdentities.Instance.CraftingSourceIdentityProvider.Get(source.Source).Name, new Point(1, row++), Color.AnsiWhite, controls);
    }
}
