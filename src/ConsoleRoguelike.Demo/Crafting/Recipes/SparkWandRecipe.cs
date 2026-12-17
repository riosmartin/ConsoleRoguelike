using ConsoleRoguelike.Demo.Items.Instances.Wands;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Attributes;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Crafting;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Crafting.Recipes;

public class SparkWandRecipe : BaseRecipe
{
    private const int FullCharge = 100;
    private const int RedManaCost = 1;
    private const int RequiredRedMagic = 10;

    public SparkWandRecipe() : base(RecipeCategory.Wands,
                                    typeof(SparkWand),
                                    new CraftingRequirement[]
                                    {
                                        new IngredientRequirement(typeof(InertWand), 1),
                                    },
                                    unlockedBy: new[] { new SkillRequirement(CharacterSkill.RedMagic, RequiredRedMagic) },
                                    costs: new Dictionary<CharacterResource, int> { { CharacterResource.RedMana, RedManaCost } },
                                    qualitySkill: CharacterSkill.RedMagic,
                                    qualityAttribute: CharacterAttribute.Intelligence)
    {

    }

    //A wand's condition is its charges.
    protected override int GetCondition(IReadOnlyList<Item> ingredients)
    {
        return FullCharge;
    }
}
