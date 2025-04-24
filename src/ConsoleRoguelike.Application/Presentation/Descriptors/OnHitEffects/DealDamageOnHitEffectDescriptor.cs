using ConsoleRoguelike.Application.Presentation.Identities.Characters.Combat;
using ConsoleRoguelike.Demo.Combat.OnHitEffects;
using ConsoleRoguelike.GameRules.Characters;

namespace ConsoleRoguelike.Application.Presentation.Descriptors.Items;

public class DealDamageOnHitEffectDescriptor : Descriptor
{
    private static readonly string DamageToken = "{Damage}";
    private static readonly string DamageTypeToken = "{DamageType}";
    public DealDamageOnHitEffectDescriptor(string template) : base(template, typeof(DealDamageOnHitEffect))
    {

    }

    protected override string BuildDescription(Character character, object element)
    {
        DealDamageOnHitEffect effect = (DealDamageOnHitEffect)element;
        DamageTypeIdentity damageTypeIdentity = GameIdentities.Instance.DamageTypeIdentityProvider.Get(effect.DamageType);

        return _template.Replace(DamageToken, $"{effect.Damage}", StringComparison.CurrentCultureIgnoreCase)
                        .Replace(DamageTypeToken, $"{damageTypeIdentity.Name}", StringComparison.CurrentCultureIgnoreCase);
    }
}