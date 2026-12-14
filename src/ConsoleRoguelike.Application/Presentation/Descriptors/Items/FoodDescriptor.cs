using ConsoleRoguelike.Demo.Items;
using ConsoleRoguelike.GameRules.Characters;

namespace ConsoleRoguelike.Application.Presentation.Descriptors.Items;

public class FoodDescriptor : Descriptor
{
    public FoodDescriptor(string templateKey) : base(templateKey, typeof(BaseFood))
    {
    }

    protected override (string Name, object Value)[] GetArguments(Character character, object element)
    {
        BaseFood food = (BaseFood)element;
        return new (string, object)[] { ("foodRestoration", food.GetAdjustedFoodValue((Humanoid)character)) };
    }
}
