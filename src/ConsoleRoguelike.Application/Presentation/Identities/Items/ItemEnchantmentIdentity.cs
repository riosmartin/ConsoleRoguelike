using ConsoleRoguelike.Application.Presentation.Descriptors;
using Newtonsoft.Json;

namespace ConsoleRoguelike.Application.Presentation.Identities.Items;

public class ItemEnchantmentIdentity
{
    [JsonConverter(typeof(DescriptorJsonConverter))]
    public Descriptor NameDescriptor { get; set; }
}