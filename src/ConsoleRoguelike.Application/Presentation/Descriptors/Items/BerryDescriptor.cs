using ConsoleRoguelike.Demo.Items;
using ConsoleRoguelike.GameRules.Characters;

namespace ConsoleRoguelike.Application.Presentation.Descriptors.Items;

public class BerryDescriptor : Descriptor
{
    public BerryDescriptor(string templateKey) : base(templateKey, typeof(BaseBerry))
    {

    }

    protected override (string Name, object Value)[] GetArguments(Character character, object element)
    {
        BaseBerry berry = (BaseBerry)element;
        return new (string, object)[] { ("manaRestoration", berry.GetManaRestoration()), ("foodRestoration", berry.GetFoodRestoration()) };
    }
}
