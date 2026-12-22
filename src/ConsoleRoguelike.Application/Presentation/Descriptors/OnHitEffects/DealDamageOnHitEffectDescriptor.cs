using ConsoleRoguelike.Application.Presentation.Identities.Combat;
using ConsoleRoguelike.Demo.Combat.OnHitEffects;
using ConsoleRoguelike.GameRules.Characters;

namespace ConsoleRoguelike.Application.Presentation.Descriptors.OnHitEffects;

public class DealDamageOnHitEffectDescriptor : Descriptor
{
    public DealDamageOnHitEffectDescriptor(string templateKey) : base(templateKey, typeof(DealDamageOnHitEffect))
    {

    }

    protected override (string Name, object Value)[] GetArguments(Character character, object element)
    {
        DealDamageOnHitEffect effect = (DealDamageOnHitEffect)element;
        DamageTypeIdentity damageTypeIdentity = GameIdentities.Instance.DamageTypeIdentityProvider.Get(effect.DamageType);

        return new (string, object)[] { ("damage", GameTexts.Instance.FormatDecimal(effect.Damage, "0.##")), ("damageType", damageTypeIdentity.Name) };
    }
}

