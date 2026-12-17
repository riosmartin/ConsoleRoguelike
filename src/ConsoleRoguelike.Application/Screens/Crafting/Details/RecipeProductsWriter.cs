using ConsoleRoguelike.Application.Presentation.Identities.Items;
using ConsoleRoguelike.Application.Screens.Lists.Details;
using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Crafting;
using ConsoleRoguelike.GameRules.Items;
using SadConsole.UI;

namespace ConsoleRoguelike.Application.Screens.Crafting.Details;

/// <summary>
/// What is made: exactly as it would be when every ingredient is there, as nothing about it is random, and otherwise only its name.
/// </summary>
public class RecipeProductsWriter : ElementDetailsWriter<RecipeEntry>
{
    private const int MaxPropertyRows = 2;

    public void Write(RecipeEntry element, DetailsWriterContext context, ref int row, ControlHost controls, ScreenSurface screenSurface)
    {
        ListDetailsWriterUtils.CreateDefaultLabel(GameTexts.Instance.Get("ui-crafting-makes"), new Point(1, row++), ColorExtensions.DetailsTitleColor, controls);

        if (!element.IsKnown || !element.Plan.HasIngredients)
        {
            string productName = GameIdentities.Instance.ItemIdentityProvider.Get(element.Recipe.ProductType).Name;
            ListDetailsWriterUtils.CreateDefaultLabel(productName, new Point(1, row++), Color.AnsiWhite, controls);
            row++;
            return;
        }

        List<Item> products = element.Recipe.CreateProducts(context.Hero, element.Plan.Items);
        foreach (Item product in products)
        {
            ItemIdentity identity = GameIdentities.Instance.ItemIdentityProvider.Get(product);
            ColoredString name = StringParsing.Parse(identity.GetFullNameWithSymbol(product)).Fit(ListDetailsWriterUtils.DefaultLabelWidth);
            ListDetailsWriterUtils.CreateDefaultColoredLabel(name, new Point(1, row++), HorizontalAlignment.Center, controls);

            string property = GetMainProperty(product, identity, context);
            if (property is not null)
            {
                foreach (ColoredString propertyRow in StringParsing.Parse(property).SplitElegantly(44).Take(MaxPropertyRows))
                {
                    ListDetailsWriterUtils.CreateDefaultColoredLabel(propertyRow, new Point(1, row++), HorizontalAlignment.Center, controls);
                }
            }

            int bonus = (int)Math.Round(CraftingQuality.GetBonus(context.Hero, element.Recipe));
            string quality = GameTexts.Instance.Get("ui-crafting-quality", ("quality", product.Quality.CurrentValue), ("bonus", bonus));
            ListDetailsWriterUtils.CreateDefaultLabel(quality, new Point(1, row++), ItemPresentationUtils.ColorFromQuality(product.Quality.CurrentValue), controls);
        }

        row++;
    }

    private static string GetMainProperty(Item product, ItemIdentity identity, DetailsWriterContext context)
    {
        return product switch
        {
            UsableOnSelfItem => identity.UseOnSelfDescriptor.GetDescription(context.Hero, product),
            UsableOnTileItem => identity.UseOnTileDescriptor.GetDescription(context.Hero, product),
            MeleeWeapon meleeWeapon => GameTexts.Instance.Get("ui-item-damage", ("damage", meleeWeapon.GetMeleeDamage(context.Hero))),
            _ => null,
        };
    }
}
