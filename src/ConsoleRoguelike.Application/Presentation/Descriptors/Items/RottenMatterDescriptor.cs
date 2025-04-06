using ConsoleRoguelike.Application.Presentation.Identities.Characters.Resources;
using ConsoleRoguelike.Demo.Items.Instances;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Application.Presentation.Descriptors.Items;

public class RottenMatterDescriptor : Descriptor<Item>
{
    private readonly string FoodValueToken = "{foodRestoration}";
    public RottenMatterDescriptor(string template) : base(template, typeof(RottenMatter))
    {

    }

    protected override string BuildDescription(Character character, Item element)
    {
        RottenMatter rottenMatter = (RottenMatter)element;   
        return _template.Replace(FoodValueToken, $"{rottenMatter.GetFoodValue()}", StringComparison.CurrentCultureIgnoreCase);
    }
}