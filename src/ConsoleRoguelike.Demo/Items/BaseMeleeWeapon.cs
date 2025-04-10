using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Equipments;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Combat.OnHitEffects;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items;

public abstract class BaseMeleeWeapon : BaseEquipment, MeleeWeapon
{
    public List<OnHitEffect> OnHitEffects { get; }
    public int MeleeDamage { get; private set; }
    protected int _baseSpCost;
    protected BaseMeleeWeapon(Guid id, 
                              ItemCategory itemCategory, 
                              ItemCondition condition, 
                              ItemQuality quality, 
                              float weight, 
                              int baseValue, 
                              BodyPart[] bodyParts,
                              int baseSpCost,
                              int meleeDamage) : base(id, itemCategory, condition, quality, weight, baseValue, bodyParts)
    {
        _baseSpCost = baseSpCost;
        MeleeDamage = meleeDamage;
    }

    public abstract Attack GetMeleeAttack(Humanoid attacker, Attackable defender);
    public abstract int GetMeleeSpCost(Humanoid attacker);

    public void AlterMeleeDamage(int delta, EventBag eventBag)
    {
        MeleeDamage += delta;
    }

    public void AddOnHitEffect(OnHitEffect onHitEffect, EventBag eventBag)
    {
        OnHitEffects.Add(onHitEffect);
    }

    public void RemoveOnHitEffect(OnHitEffect onHitEffect, EventBag eventBag)
    {
        OnHitEffects.Remove(onHitEffect);
    }
}