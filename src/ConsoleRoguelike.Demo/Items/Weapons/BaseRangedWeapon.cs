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

namespace ConsoleRoguelike.Demo.Items.Weapons;

public abstract class BaseRangedWeapon : BaseEquipment, RangedWeapon, MadeOfMaterial
{
    protected override bool HasNewIntrinsicModifiers => true;
    public WeaponCombatProfile Profile { get; protected set; } = new();
    public WeaponCombatProfile ScaledProfile => Profile.Scale(Material.GetMaterialMultiplier());

    private const float CombatSkillHitFactor = 1f;
    private const float CombatSkillCritFactor = 0.25f;
    public CharacterSkill CombatSkill { get; }
    public abstract Type AmmoType { get; }
    public List<OnHitEffect> OnHitEffects { get; }
    public Material Material { get; private set; }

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
                               int baseRangedDamage,
                               int baseRange,
                               List<OnHitEffect> onHitEffects,
                               CharacterSkill combatSkill) : base(id, itemCategory, condition, quality, weight, baseValue, bodyParts)
    {
        OnHitEffects = onHitEffects ?? new List<OnHitEffect>();
        _baseRangedDamage = baseRangedDamage;
        _baseRange = baseRange;
        CombatSkill = combatSkill;
        Material = material;
        AlterBaseValue((int)(BaseValue * (Material.GetMaterialMultiplier() - 1f)));
    }

    public int GetHitChance(Humanoid attacker)
    {
        return GetHitChance(attacker, 1);
    }

    public int GetCritChance(Humanoid attacker)
    {
        return Math.Clamp((int)(ScaledProfile.CriticalChance + attacker.GetStat(CharacterStat.RangedCrit) + attacker.GetSkill(CombatSkill) * CombatSkillCritFactor), 0, 100);
    }

    public void AddOnHitEffect(OnHitEffect onHitEffect, EventBag eventBag)
    {
        OnHitEffects.Add(onHitEffect);
    }

    public void RemoveOnHitEffect(OnHitEffect onHitEffect, EventBag eventBag)
    {
        OnHitEffects.Remove(onHitEffect);
    }

    public Attack GetRangedAttack(Humanoid attacker, Attackable defender, int distance)
    {
        return new Attack(attacker, AttackType.Ranged, DamageType.Physical, GetRangedDamage(attacker), GetHitChance(attacker, distance), GetCritChance(attacker), new List<OnHitEffect>(OnHitEffects)) { Profile = ScaledProfile };
    }

    public int GetHitChance(Humanoid attacker, int distance)
    {
        float hitChance = 75 + ScaledProfile.Accuracy + attacker.GetStat(CharacterStat.RangedHit) + attacker.GetSkill(CombatSkill) * CombatSkillHitFactor;
        return Math.Clamp((int)(hitChance - 5 * Math.Max(0, distance - 1)), 5, 100);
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
        writer.Write("baseRangedDamage", _baseRangedDamage);
        writer.Write("baseRange", _baseRange);
        writer.Write("onHitEffects", OnHitEffects);
    }

    // Old saves stored the original constructor damage rather than the alteration delta.
    private int LegacyBaseDamage(int fallback) => GetType().Name switch
    {
        "ShortBow" => 31, "RecurveBow" => 40, "LongBow" => 51, "CrabBow" => 61, "CompoundBow" => 72,
        "HandCrossbow" => 24, "LightCrossbow" => 34, "LeverCrossbow" => 43, "WindlassCrossbow" => 59, "Arbalest" => 69,
        _ => fallback
    };

    public override void RestoreState(StateReader reader)
    {
        base.RestoreState(reader);
        if (reader.Has("baseRangedDamage"))
        {
            int savedDamage = reader.Read<int>("baseRangedDamage");
            if (reader.Has("equipmentProfileVersion"))
                _baseRangedDamage = savedDamage;
            else
                _baseRangedDamage += savedDamage - LegacyBaseDamage(savedDamage);
        }
        if (reader.Has("baseRange"))
            _baseRange = reader.Read<int>("baseRange");
        OnHitEffects.Clear();
        OnHitEffects.AddRange(reader.Read<List<OnHitEffect>>("onHitEffects"));
    }
}
