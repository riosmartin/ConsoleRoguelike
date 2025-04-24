using ConsoleRoguelike.Application.Presentation.Descriptors;
using Newtonsoft.Json;

namespace ConsoleRoguelike.Application.Presentation.Identities.Characters.Combat;

public class OnHitEffectIdentity
{
    [JsonConverter(typeof(DescriptorJsonConverter))]
    public Descriptor EffectDescriptor { get; }
    [JsonConverter(typeof(DescriptorJsonConverter))]
    public Descriptor OnEnemyDescriptor { get; }
    [JsonConverter(typeof(DescriptorJsonConverter))]
    public Descriptor OnSelfDescriptor { get; }

    public OnHitEffectIdentity(Descriptor effectDescriptor, Descriptor onEnemyDescriptor, Descriptor onSelfDescriptor)
    {
        EffectDescriptor = effectDescriptor ?? throw new ArgumentNullException(nameof(effectDescriptor));
        OnEnemyDescriptor = onEnemyDescriptor ?? throw new ArgumentNullException(nameof(onEnemyDescriptor));
        OnSelfDescriptor = onSelfDescriptor ?? throw new ArgumentNullException(nameof(onSelfDescriptor));
    }
}

    