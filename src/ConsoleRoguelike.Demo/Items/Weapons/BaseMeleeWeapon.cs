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
    protected override bool HasNewIntrinsicModifiers => true;
    public WeaponCombatProfile Profile { get; protected set; } = new();
    public WeaponCombatProfile ScaledProfile => Profile.Scale(Material.GetMaterialMultiplier());

    private const float CombatSkillHitFactor = 1f;
    private const float CombatSkillCritFactor = 0.25f;
    public CharacterSkill CombatSkill { get; }
    public List<OnHitEffect> OnHitEffects { get; }

    public Material Material { get; private set; }

    private int _baseMeleeDamage;
    protected BaseMeleeWeapon(Guid id, 
                              ItemCategory itemCategory, 
                              ItemCondition condition, 
                              ItemQuality quality,
                              Material material,
                              float weight, 
                              int baseValue, 
                              BodyPart[] bodyParts,
                              int baseMeleeDamage,
                              List<OnHitEffect> onHitEffects,
                              CharacterSkill combatSkill) : base(id, itemCategory, condition, quality, weight, baseValue, bodyParts)
    {
        OnHitEffects = onHitEffects ?? new List<OnHitEffect>();
        _baseMeleeDamage = baseMeleeDamage;
        CombatSkill = combatSkill;
        Material = material;
        AlterBaseValue((int)(BaseValue * (Material.GetMaterialMultiplier() - 1f)));
    }

    public int GetHitChance(Humanoid attacker)
    {
        return Math.Clamp((int)(75 + ScaledProfile.Accuracy + attacker.GetStat(CharacterStat.MeleeHit) + attacker.GetSkill(CombatSkill) * CombatSkillHitFactor), 5, 100);
    }

    public int GetCritChance(Humanoid attacker)
    {
        return Math.Clamp((int)(ScaledProfile.CriticalChance + attacker.GetStat(CharacterStat.MeleeCrit) + attacker.GetSkill(CombatSkill) * CombatSkillCritFactor), 0, 100);
    }

    public int GetMeleeDamage(Humanoid attacker)
    {
        return (int) (GetAdjustedValue(_baseMeleeDamage) * Material.GetMaterialMultiplier());
    }

    public Attack GetMeleeAttack(Humanoid attacker, Attackable defender)
    {
        return new Attack(attacker, AttackType.Melee, DamageType.Physical, GetMeleeDamage(attacker), GetHitChance(attacker), GetCritChance(attacker), new List<OnHitEffect>(OnHitEffects)) { Profile = ScaledProfile };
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
        writer.Write("baseMeleeDamage", _baseMeleeDamage);
        writer.Write("onHitEffects", OnHitEffects);
    }

    public override void RestoreState(StateReader reader)
    {
        base.RestoreState(reader);
        if (reader.Has("baseMeleeDamage"))
            _baseMeleeDamage = reader.Read<int>("baseMeleeDamage");
        OnHitEffects.Clear();
        OnHitEffects.AddRange(reader.Read<List<OnHitEffect>>("onHitEffects"));
    }
}
