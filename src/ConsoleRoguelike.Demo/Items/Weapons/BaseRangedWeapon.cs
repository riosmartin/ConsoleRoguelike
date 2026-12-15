using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Equipments;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Combat.OnHitEffects;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.States;
using System.Diagnostics.CodeAnalysis;

namespace ConsoleRoguelike.Demo.Items.Weapons;

public abstract class BaseRangedWeapon : BaseEquipment, RangedWeapon, MadeOfMaterial
{
    private const float CombatSkillHitFactor = 1f;
    private const float CombatSkillCritFactor = 0.25f;
    private const float CombatSkillASFactor = 1f;
    public CharacterSkill CombatSkill { get; }
    public List<OnHitEffect> OnHitEffects { get; }
    public Material Material { get; private set; }

    private readonly int _baseSpCost;
    private int _baseRangedDamage;
    private int _baseRange;
    protected BaseRangedWeapon(Guid id, 
                               ItemCategory itemCategory, 
                               ItemCondition condition, 
                               ItemQuality quality, 
                               Material material,
                               float weight, 
                               int baseValue, 
                               BodyPart[] bodyParts,
                               int baseSpCost,
                               int baseRangedDamage,
                               int baseRange,
                               List<OnHitEffect> onHitEffects,
                               CharacterSkill combatSkill) : base(id, itemCategory, condition, quality, weight, baseValue, bodyParts)
    {
        OnHitEffects = onHitEffects ?? new List<OnHitEffect>();
        _baseRangedDamage = baseRangedDamage;
        _baseRange = baseRange;
        _baseSpCost = baseSpCost;
        CombatSkill = combatSkill;
        Material = material;
        AlterBaseValue((int)(BaseValue * (Material.GetMaterialMultiplier() - 1f)));
    }

    public int GetHitChance(Humanoid attacker)
    {
        return (int)(attacker.GetStat(CharacterStat.RangedHit) + attacker.GetSkill(CombatSkill) * CombatSkillHitFactor);
    }

    public int GetCritChance(Humanoid attacker)
    {
        return (int)(attacker.GetStat(CharacterStat.RangedCrit) + attacker.GetSkill(CombatSkill) * CombatSkillCritFactor);
    }

    public void AddOnHitEffect(OnHitEffect onHitEffect, EventBag eventBag)
    {
        OnHitEffects.Add(onHitEffect);
    }

    public void RemoveOnHitEffect(OnHitEffect onHitEffect, EventBag eventBag)
    {
        OnHitEffects.Remove(onHitEffect);
    }

    public int GetRangedSpCost(Humanoid attacker)
    {
        float totalAS = attacker.GetStat(CharacterStat.RangedAS) + attacker.GetSkill(CombatSkill) * CombatSkillASFactor;
        float asRatio = totalAS / 100f;
        return (int)(_baseSpCost / (asRatio == 0 ? 1 : asRatio));
    }

    public Attack GetRangedAttack(Humanoid attacker, Attackable defender)
    {
        return new Attack(attacker, AttackType.Ranged, DamageType.Physical, GetRangedDamage(attacker), GetHitChance(attacker), GetCritChance(attacker), new List<OnHitEffect>(OnHitEffects));
    }

    [ExcludeFromCodeCoverage(Justification = "Not implemented yet. Excluded from testing (docs/Architecture.md §10).")]
    public int GetHitChance(Humanoid attacker, int distance)
    {
        throw new NotImplementedException();
    }

    public int GetRangedDamage(Humanoid attacker)
    {
        return (int)(GetAdjustedValue(_baseRangedDamage) * Material.GetMaterialMultiplier());
    }

    public int GetRange(Humanoid attacker)
    {
        return _baseRange;
    }

    public void AlterRangedDamage(int delta, EventBag eventBag)
    {
        _baseRangedDamage += delta;
    }

    public void AlterRange(int delta, EventBag eventBag)
    {
        _baseRange += delta;
    }

    /// <summary>
    /// The material is also a constructor argument.
    /// </summary>
    public override void CaptureState(StateWriter writer)
    {
        base.CaptureState(writer);
        writer.Write("material", Material);
        writer.Write("onHitEffects", OnHitEffects);
    }

    public override void RestoreState(StateReader reader)
    {
        base.RestoreState(reader);
        OnHitEffects.Clear();
        OnHitEffects.AddRange(reader.Read<List<OnHitEffect>>("onHitEffects"));
    }
}
