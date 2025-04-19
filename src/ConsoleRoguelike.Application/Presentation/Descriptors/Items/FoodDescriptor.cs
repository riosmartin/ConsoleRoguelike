using ConsoleRoguelike.Demo.Items.Instances.Food;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Application.Presentation.Descriptors.Items;

public class FoodDescriptor : Descriptor
{
    private static readonly string FoodRestorationToken = "{FoodRestoration}";
    public FoodDescriptor(string template) : base(template, typeof(Apple))
    {
    }

    protected override string BuildDescription(Character character, object element)
    {
        Item item = (Item)element;
        return _template.Replace(FoodRestorationToken, $"{item.GetAdjustedValue(Apple.BaseFoodValue)}");
    }
}