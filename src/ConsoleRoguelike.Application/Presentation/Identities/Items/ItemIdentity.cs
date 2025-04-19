using ConsoleRoguelike.Application.Presentation.Descriptors;
using ConsoleRoguelike.GameRules.Items;
using Newtonsoft.Json;

namespace ConsoleRoguelike.Application.Presentation.Identities.Items;

public class ItemIdentity
{
    public string Name { get; set; }
    public string Description { get; set; }
    [JsonConverter(typeof(DescriptorJsonConverter))]
    public Descriptor<object> UseOnSelfDescriptor { get; set; }
    [JsonConverter(typeof(DescriptorJsonConverter))]
    public Descriptor<Item> UseOnTileDescriptor { get; set; }
}