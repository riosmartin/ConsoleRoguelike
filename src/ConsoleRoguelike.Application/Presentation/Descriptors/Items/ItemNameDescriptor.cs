using ConsoleRoguelike.GameRules.Characters;

namespace ConsoleRoguelike.Application.Presentation.Descriptors.Items;

public class ItemNameDescriptor : Descriptor
{
    private static readonly string ItemNameToken = "{ItemName}";
    public ItemNameDescriptor(string template) : base(template, typeof(string))
    {

    }

    protected override string BuildDescription(Character character, object element)
    {
        string itemName = (string)element;
        return _template.Replace(ItemNameToken, $"{itemName}", StringComparison.OrdinalIgnoreCase);
    }
}