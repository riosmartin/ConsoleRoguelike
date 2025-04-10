using ConsoleRoguelike.Demo.Items;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Application.Presentation.Descriptors.Items;

public class BerryDescriptor : Descriptor<Item>
{
    private static readonly string FoodRestorationToken = "{FoodRestoration}";
    private static readonly string ManaRestorationToken = "{ManaRestoration}";
    public BerryDescriptor(string template) : base(template, typeof(BaseBerry))
    {

    }

    protected override string BuildDescription(Character character, Item element)
    {
        BaseBerry berry = (BaseBerry)element;
        return _template.Replace(ManaRestorationToken, $"{berry.GetManaRestoration()}", StringComparison.CurrentCultureIgnoreCase)
                        .Replace(FoodRestorationToken, $"{berry.GetFoodRestoration()}", StringComparison.CurrentCultureIgnoreCase);
    }
}