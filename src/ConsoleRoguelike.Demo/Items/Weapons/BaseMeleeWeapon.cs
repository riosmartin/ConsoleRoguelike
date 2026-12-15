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

public abstract class BaseMeleeWeapon : BaseEquipment, MeleeWeapon, MadeOfMaterial
{
    private const float CombatSkillHitFactor = 1f;
    private const float CombatSkillCritFactor = 0.25f;
    private const float CombatSkillASFactor = 1f;
    public CharacterSkill CombatSkill { get; }
    public List<OnHitEffect> OnHitEffects { get; }

    public Material Material { get; private set; }

    private readonly int _baseSpCost;
    private int _baseMeleeDamage;
    protected BaseMeleeWeapon(Guid id, 
                              ItemCategory itemCategory, 
                              ItemCondition condition, 
                              ItemQuality quality,
                              Material material,
                              float weight, 
                              int baseValue, 
                              BodyPart[] bodyParts,
                              int baseSpCost,
                              int baseMeleeDamage,
                              List<OnHitEffect> onHitEffects,
                              CharacterSkill combatSkill) : base(id, itemCategory, condition, quality, weight, baseValue, bodyParts)
    {
        OnHitEffects = onHitEffects ?? new List<OnHitEffect>();
        _baseMeleeDamage = baseMeleeDamage;
        _baseSpCost = baseSpCost;
        CombatSkill = combatSkill;
        Material = material;
        AlterBaseValue((int)(BaseValue * (Material.GetMaterialMultiplier() - 1f)));
    }

    public int GetHitChance(Humanoid attacker)
    {
        return (int)(attacker.GetStat(CharacterStat.MeleeHit) + attacker.GetSkill(CombatSkill) * CombatSkillHitFactor);
    }

    public int GetCritChance(Humanoid attacker)
    {
        return (int)(attacker.GetStat(CharacterStat.MeleeCrit) + attacker.GetSkill(CombatSkill) * CombatSkillCritFactor);
    }

    public int GetMeleeSpCost(Humanoid attacker)
    {
        float totalAS = (int) (attacker.GetStat(CharacterStat.MeleeAS) + attacker.GetSkill(CombatSkill) * CombatSkillASFactor);
        float asRatio = totalAS / 100f;
        return (int)(_baseSpCost / (asRatio == 0 ? 1 : asRatio));
    }

    public int GetMeleeDamage(Humanoid attacker)
    {
        return (int) (GetAdjustedValue(_baseMeleeDamage) * Material.GetMaterialMultiplier());
    }

    public Attack GetMeleeAttack(Humanoid attacker, Attackable defender)
    {
        return new Attack(attacker, AttackType.Melee, DamageType.Physical, GetMeleeDamage(attacker), GetHitChance(attacker), GetCritChance(attacker), new List<OnHitEffect>(OnHitEffects));
    }
    
    public void AlterMeleeDamage(int delta, EventBag eventBag)
    {
        _baseMeleeDamage += delta;
    }

    public void AddOnHitEffect(OnHitEffect onHitEffect)
    {
        OnHitEffects.Add(onHitEffect);
    }

    public void RemoveOnHitEffect(OnHitEffect onHitEffect)
    {
        OnHitEffects.Remove(onHitEffect);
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
