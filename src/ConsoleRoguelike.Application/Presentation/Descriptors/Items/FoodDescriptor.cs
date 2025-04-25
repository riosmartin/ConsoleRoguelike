using ConsoleRoguelike.Demo.Items;
using ConsoleRoguelike.GameRules.Characters;

namespace ConsoleRoguelike.Application.Presentation.Descriptors.Items;

public class FoodDescriptor : Descriptor
{
    private static readonly string FoodRestorationToken = "{FoodRestoration}";
    public FoodDescriptor(string template) : base(template, typeof(BaseFood))
    {
    }

    protected override string BuildDescription(Character character, object element)
    {
        BaseFood food = (BaseFood)element;
        return _template.Replace(FoodRestorationToken, $"{food.GetAdjustedFoodValue((Humanoid)character)}");
    }
}