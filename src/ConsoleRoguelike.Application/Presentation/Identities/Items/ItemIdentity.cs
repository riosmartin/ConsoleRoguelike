using ConsoleRoguelike.Application.Presentation.Descriptors;
using Newtonsoft.Json;

namespace ConsoleRoguelike.Application.Presentation.Identities.Items;

public class ItemIdentity
{
    public string Name { get; set; }
    public string Description { get; set; }
    [JsonConverter(typeof(DescriptorJsonConverter))]
    public Descriptor UseOnSelfDescriptor { get; set; }
    [JsonConverter(typeof(DescriptorJsonConverter))]
    public Descriptor UseOnTileDescriptor { get; set; }
}