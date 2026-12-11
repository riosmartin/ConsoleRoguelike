namespace ConsoleRoguelike.GameRules.Tests.Fixtures;

public class TestMeleeWeapon : BaseEquipment, MeleeWeapon
{
    public int Damage { get; private set; }
    public int SpCost { get; }
    public CharacterSkill CombatSkill => CharacterSkill.Swords;
    public List<OnHitEffect> OnHitEffects { get; } = new List<OnHitEffect>();

    public TestMeleeWeapon(int damage = 10, int spCost = 40) : base(Guid.NewGuid(), ItemCategory.WeaponSword, new ItemCondition(50), new ItemQuality(50), 1f, 10, new[] { BodyPart.MainHand, BodyPart.OffHand })
    {
        Damage = damage;
        SpCost = spCost;
    }

    public int GetHitChance(Humanoid attacker)
    {
        return 100;
    }

    public int GetCritChance(Humanoid attacker)
    {
        return 0;
    }

    public int GetMeleeSpCost(Humanoid attacker)
    {
        return SpCost;
    }

    public int GetMeleeDamage(Humanoid attacker)
    {
        return Damage;
    }

    public Attack GetMeleeAttack(Humanoid attacker, Attackable defender)
    {
        return new Attack(attacker, AttackType.Melee, DamageType.Physical, Damage, 100, 0, new List<OnHitEffect>(OnHitEffects));
    }

    public void AlterMeleeDamage(int delta, EventBag eventBag)
    {
        Damage += delta;
    }

    public void AddOnHitEffect(OnHitEffect onHitEffect)
    {
        OnHitEffects.Add(onHitEffect);
    }

    public void RemoveOnHitEffect(OnHitEffect onHitEffect)
    {
        OnHitEffects.Remove(onHitEffect);
    }
}

public class TestRangedWeapon : BaseEquipment, RangedWeapon
{
    public int Damage { get; private set; }
    public int SpCost { get; }
    public int Range { get; private set; } = 5;
    public CharacterSkill CombatSkill => CharacterSkill.Bows;
    public List<OnHitEffect> OnHitEffects { get; } = new List<OnHitEffect>();

    public TestRangedWeapon(int damage = 8, int spCost = 30) : base(Guid.NewGuid(), ItemCategory.WeaponBow, new ItemCondition(50), new ItemQuality(50), 1f, 10, new[] { BodyPart.MainHand, BodyPart.OffHand })
    {
        Damage = damage;
        SpCost = spCost;
    }

    public int GetHitChance(Humanoid attacker, int distance)
    {
        return 100;
    }

    public int GetCritChance(Humanoid attacker)
    {
        return 0;
    }

    public int GetRangedSpCost(Humanoid attacker)
    {
        return SpCost;
    }

    public int GetRangedDamage(Humanoid attacker)
    {
        return Damage;
    }

    public int GetRange(Humanoid attacker)
    {
        return Range;
    }

    public Attack GetRangedAttack(Humanoid attacker, Attackable defender)
    {
        return new Attack(attacker, AttackType.Ranged, DamageType.Physical, Damage, 100, 0, null);
    }

    public void AlterRangedDamage(int delta, EventBag eventBag)
    {
        Damage += delta;
    }

    public void AlterRange(int delta, EventBag eventBag)
    {
        Range += delta;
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
