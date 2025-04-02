using ConsoleRoguelike.Application.Presentation.Identities.Descriptors;
using ConsoleRoguelike.GameRules.Items;
using Newtonsoft.Json;

namespace ConsoleRoguelike.Application.Presentation.Identities.Items;

public class ItemIdentity
{
    public string Name { get; set; }
    public string Description { get; set; }
    [JsonConverter(typeof(DescriptorJsonConverter))]
    public Descriptor<Item> UseOnSelfDescriptor { get; set; }
    [JsonConverter(typeof(DescriptorJsonConverter))]
    public Descriptor<Item> UseOnTileDescriptor { get; set; }
}