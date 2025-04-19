using ConsoleRoguelike.Demo.Items.Instances;
using ConsoleRoguelike.GameRules.Characters;

namespace ConsoleRoguelike.Application.Presentation.Descriptors.Items;

public class RottenMatterDescriptor : Descriptor
{
    private readonly string FoodValueToken = "{foodRestoration}";
    public RottenMatterDescriptor(string template) : base(template, typeof(RottenMatter))
    {

    }

    protected override string BuildDescription(Character character, object element)
    {
        RottenMatter rottenMatter = (RottenMatter)element;   
        return _template.Replace(FoodValueToken, $"{rottenMatter.GetFoodValue()}", StringComparison.CurrentCultureIgnoreCase);
    }
}