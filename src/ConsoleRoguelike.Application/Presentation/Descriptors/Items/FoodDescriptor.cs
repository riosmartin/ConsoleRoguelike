using ConsoleRoguelike.Application.Presentation.Identities.Characters.Resources;
using ConsoleRoguelike.Demo.Items.Instances;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Application.Presentation.Descriptors.Items;

public class FoodDescriptor : Descriptor<Item>
{
    private static readonly string FoodRestorationToken = "{FoodRestoration}";
    public FoodDescriptor(string template) : base(template, typeof(Apple))
    {
    }

    protected override string BuildDescription(Character character, Item element)
    {
        return _template.Replace(FoodRestorationToken, $"{element.GetAdjustedValue(Apple.BaseFoodValue)}");
    }
}