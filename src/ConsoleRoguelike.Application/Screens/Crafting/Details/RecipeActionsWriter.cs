using ConsoleRoguelike.Application.Screens.Lists.Details;
using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.Application.Sessions;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Crafting;
using SadConsole.UI;

namespace ConsoleRoguelike.Application.Screens.Crafting.Details;

/// <summary>
/// Crafting it, what is missing to craft it, or how to learn it.
/// </summary>
public class RecipeActionsWriter : ElementDetailsWriter<RecipeEntry>
{
    private readonly GameSession _session;

    public RecipeActionsWriter(GameSession session)
    {
        _session = session ?? throw new ArgumentNullException(nameof(session));
    }

    public void Write(RecipeEntry element, DetailsWriterContext context, ref int row, ControlHost controls, ScreenSurface screenSurface)
    {
        if (!element.IsKnown)
        {
            foreach (string learnRow in StringSplit.SplitElegantly(CraftingPresentationUtils.GetHowToLearn(element.Recipe), 44))
            {
                ListDetailsWriterUtils.CreateDefaultLabel(learnRow, new Point(1, row++), Color.AnsiYellowBright, controls);
            }
        }
        else if (_session.QueuedAction is CraftAction queued)
        {
            string queuedText = GameTexts.Instance.Get("ui-crafting-queued", ("recipe", GameIdentities.Instance.RecipeIdentityProvider.Get(queued.Recipe).Name));
            ListDetailsWriterUtils.CreateDefaultLabel(queuedText, new Point(1, row++), Color.AnsiYellowBright, controls);
        }
        else if (element.CanCraft)
            ListDetailsWriterUtils.CreateDefaultLabel(GameTexts.Instance.Get("ui-crafting-craft"), new Point(1, row++), ColorExtensions.DetailsActionColor, controls);
        else
            ListDetailsWriterUtils.CreateDefaultLabel(GetMissingText(element.Plan), new Point(1, row++), Color.AnsiRedBright, controls);

        row++;
    }

    //The first thing that is missing.
    private static string GetMissingText(CraftingPlan plan)
    {
        IngredientPlan ingredient = plan.Ingredients.FirstOrDefault(x => !x.IsMet);
        if (ingredient is not null)
            return GameTexts.Instance.Get("ui-crafting-missing", ("missing", CraftingPresentationUtils.GetIngredientName(ingredient.Requirement)));

        SourcePlan source = plan.Sources.FirstOrDefault(x => !x.IsMet);
        if (source is not null)
            return GameTexts.Instance.Get("ui-crafting-missing", ("missing", GameIdentities.Instance.CraftingSourceIdentityProvider.Get(source.Requirement.Source).Name));

        return GameTexts.Instance.Get("ui-crafting-not-enough-resources");
    }
}
