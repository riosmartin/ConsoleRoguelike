using ConsoleRoguelike.Demo.Inhabitants.Campfires;
using ConsoleRoguelike.Demo.Items.Instances;
using ConsoleRoguelike.GameRules.Characters;

namespace ConsoleRoguelike.Application.Presentation.Descriptors.Items;

public class CampfireKitDescriptor : Descriptor
{
    public CampfireKitDescriptor(string templateKey) : base(templateKey, typeof(CampfireKit))
    {

    }

    protected override (string Name, object Value)[] GetArguments(Character character, object element)
    {
        return new (string, object)[] { ("rounds", Campfire.DurationRounds) };
    }
}
