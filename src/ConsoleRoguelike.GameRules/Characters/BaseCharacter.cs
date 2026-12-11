using ConsoleRoguelike.GameRules.Characters.Abilities;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Characters.Attributes;
using ConsoleRoguelike.GameRules.Characters.Attributes.LevelingHandlers;
using ConsoleRoguelike.GameRules.Characters.Buffs;
using ConsoleRoguelike.GameRules.Characters.Conversations;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Characters.Skills.LevelingHandlers;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Shared;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Characters;

public abstract class BaseCharacter : Character
{
    public const int BaseVisionRange = 6;
    private const int MinimumVisionRange = 1;

    private static readonly Dictionary<CharacterAttribute, AttributeLevelingHandler> _attributeLevelingHandlers = new Dictionary<CharacterAttribute, AttributeLevelingHandler>
    {
        {CharacterAttribute.Strength, new StrengthLevelingHandler()},
        {CharacterAttribute.Agility, new AgilityLevelingHandler()},
        {CharacterAttribute.Intelligence, new IntelligenceLevelingHandler()},
        {CharacterAttribute.Dexterity, new DexterityLevelingHandler()},
        {CharacterAttribute.Vitality, new VitalityLevelingHandler()},

    };

    private static readonly Dictionary<CharacterSkill, SkillLevelingHandler> _skillLevelingHandlers = new Dictionary<CharacterSkill, SkillLevelingHandler>
    {
        {CharacterSkill.Axes, new AxesSkillLevelingHandler()},
        {CharacterSkill.BlackMagic, new BlackMagicSkillLevelingHandler()},
        {CharacterSkill.BlueMagic, new BlueMagicSkillLevelingHandler()},
        {CharacterSkill.BluntWeapons, new BluntWeaponsSkillLevelingHandler()},
        {CharacterSkill.Bows, new BowsSkillLevelingHandler()},
        {CharacterSkill.Crafting, new CraftingSkillLevelingHandler()},
        {CharacterSkill.Crossbows, new CrossbowsSkillLevelingHandler()},
        {CharacterSkill.Daggers, new DaggersSkillLevelingHandler()},
        {CharacterSkill.DualWeapons, new DualWeaponsSkillLevelingHandler()},
        {CharacterSkill.Evasion, new EvasionSkillLevelingHandler()},
        {CharacterSkill.GreenMagic, new GreenMagicSkillLevelingHandler()},
        {CharacterSkill.HeavyArmor, new HeavyArmorSkillLevelingHandler()},
        {CharacterSkill.Legerdemain, new LegerdemainSkillLevelingHandler()},
        {CharacterSkill.LightArmor, new LightArmorSkillLevelingHandler()},
        {CharacterSkill.Perception, new PerceptionSkillLevelingHandler()},
        {CharacterSkill.Persuasion, new PersuasionSkillLevelingHandler()},
        {CharacterSkill.RedMagic, new RedMagicSkillLevelingHandler()},
        {CharacterSkill.Shields, new ShieldsSkillLevelingHandler()},
        {CharacterSkill.Sneaking, new SneakingSkillLevelingHandler()},
        {CharacterSkill.Swords, new SwordsSkillLevelingHandler()},
        {CharacterSkill.Throwing, new ThrowingSkillLevelingHandler()},
        {CharacterSkill.UnarmedCombat, new UnarmedCombatSkillLevelingHandler()},
    };

    private readonly Dictionary<CharacterAttribute, int> _attributes;
    private readonly Dictionary<CharacterSkill, ResourceF> _baseSkills;
    private readonly Dictionary<CharacterSkill, int> _bonusSkills;
    private readonly Dictionary<CharacterResource, ResourceI> _resources;
    private readonly Dictionary<CharacterStat, float> _stats;
    private readonly Dictionary<Type, Buff> _buffs;
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public TurnState TurnState { get; private set; }
    public bool BlocksVision { get; private set; }
    public bool AllowsItemBeneath { get; private set; }
    public Conversation Conversation { get; }

    //Rounded before truncating, so a value that should be whole isn't lowered by float precision errors.
    public int VisionRange => Math.Max(MinimumVisionRange, (int)Math.Round(GetStat(CharacterStat.VisionRange), 2));

    public BaseCharacter(Guid id, string name, int maxHp, int maxSp, Conversation conversation)
    {
        Id = id;
        Name = name;
        BlocksVision = false;
        AllowsItemBeneath = true;
        Conversation = conversation;

        _resources = new Dictionary<CharacterResource, ResourceI>();
        _attributes = new Dictionary<CharacterAttribute, int>();
        _baseSkills = new Dictionary<CharacterSkill, ResourceF>();
        _bonusSkills = new Dictionary<CharacterSkill, int>();
        _stats = new Dictionary<CharacterStat, float>();
        _buffs = new Dictionary<Type, Buff>();

        _resources[CharacterResource.Hp] = new ResourceI(maxHp, maxHp, false);
        _resources[CharacterResource.Sp] = new ResourceI(maxSp, maxSp, true);
        _resources[CharacterResource.Food] = new ResourceI(100, 100, false);
        _resources[CharacterResource.Hp] = new ResourceI(maxHp, maxHp, false);
        _resources[CharacterResource.RedMana] = new ResourceI(0, 0, false);
        _resources[CharacterResource.BlueMana] = new ResourceI(0, 0, false);
        _resources[CharacterResource.GreenMana] = new ResourceI(0, 0, false);
        _resources[CharacterResource.BlackMana] = new ResourceI(0, 0, false);

        foreach (CharacterAttribute attribute in Enum.GetValues(typeof(CharacterAttribute)))
        {
            _attributes[attribute] = 0;
        }

        foreach (CharacterSkill skill in Enum.GetValues(typeof(CharacterSkill)))
        {
            _baseSkills[skill] = new ResourceF(0, 100);
            _bonusSkills[skill] = 0;
        }

        foreach (CharacterStat stat in Enum.GetValues(typeof(CharacterStat)))
        {
            _stats[stat] = 0;
        }

        _stats[CharacterStat.VisionRange] = BaseVisionRange;
    }

    public abstract int GetResistance(Resistance resistance);

    public void AddBuff(Buff buff, EventBag eventBag)
    {
        if (_buffs.ContainsKey(buff.GetType()))
            throw new Exception("Tried adding an existing buff into a character");

        _buffs.Add(buff.GetType(), buff);
    }

    public void RemoveBuff(Buff buff, EventBag eventBag)
    {
        _buffs.Remove(buff.GetType());
    }

    public void ReplaceBuff(Buff newBuff, EventBag eventBag)
    {
        _buffs[newBuff.GetType()] = newBuff ;
    }

    public bool HasBuff(Type buffType)
    {
        return _buffs.ContainsKey(buffType);
    }

    public int GetResourceCurrentValue(CharacterResource resource)
    {
        return _resources[resource].CurrentValue;
    }

    public int GetResourceMaxValue(CharacterResource resource)
    {
        return _resources[resource].MaxValue;
    }

    public bool IsResourceFull(CharacterResource resource)
    {
        return _resources[resource].IsFull();
    }

    public void AlterResourceCurrentValue(CharacterResource resource, int delta, EventBag eventBag)
    {
        _resources[resource].AlterCurrentValue(delta);
        eventBag.AddEvent(new CharacterResourceCurrentValueChangedEvent(this, resource, delta));
    }

    public void AlterResourceMaxValue(CharacterResource resource, int delta, EventBag eventBag)
    {
        _resources[resource].AlterMaxValue(delta);
        eventBag.AddEvent(new CharacterResourceMaxValueChangedEvent(this, resource, delta));
    }

    public int GetAttribute(CharacterAttribute attribute)
    {
        return _attributes[attribute];
    }

    public void AlterAttribute(CharacterAttribute attribute, int delta, EventBag eventBag)
    {
        int newValue = _attributes[attribute] + delta;
        _attributeLevelingHandlers[attribute].OnAttributeLevelChanged(_attributes[attribute], newValue, this, eventBag);
        _attributes[attribute] = newValue;
        eventBag.AddEvent(new CharacterAttributeChangedEvent(this, attribute, delta));
    }

    public void AlterBaseSkill(CharacterSkill skill, float delta, EventBag eventBag)
    {
        if (delta == 0)
            throw new ArgumentException("delta cannot be 0");

        float currentValue = _baseSkills[skill].CurrentValue;

        _baseSkills[skill].AlterCurrentValue(delta);

        float newValue = _baseSkills[skill].CurrentValue;

        if ((int)currentValue != (int)newValue)
        {
            _skillLevelingHandlers[skill].OnSkillLevelChanged((int)currentValue, (int)newValue, this, eventBag);
            eventBag.AddEvent(new CharacterBaseSkillLevelChangedEvent(this, skill, (int)newValue));
        }
        eventBag.AddEvent(new CharacterSkillChangedEvent(this, skill, delta));
    }

    public float GetBaseSkill(CharacterSkill skill)
    {
        return _baseSkills[skill].CurrentValue;
    }

    public int GetBonusSkill(CharacterSkill skill)
    {
        return _bonusSkills[skill];
    }

    public int GetSkill(CharacterSkill skill)
    {
        return (int)Math.Round(_baseSkills[skill].CurrentValue + _bonusSkills[skill], MidpointRounding.ToZero);
    }

    public void AlterBonusSkill(CharacterSkill skill, int delta, EventBag eventBag)
    {
        float newValue = _bonusSkills[skill] + delta;
        float currentValue = _bonusSkills[skill];

        _bonusSkills[skill] += delta;

        _skillLevelingHandlers[skill].OnSkillLevelChanged((int)currentValue, (int)newValue, this, eventBag);
        
        eventBag.AddEvent(new CharacterSkillChangedEvent(this, skill, delta));
    }

    public float GetStat(CharacterStat stat)
    {
        return _stats[stat];
    }

    public void AlterStat(CharacterStat stat, float delta, EventBag eventBag)
    {
        _stats[stat] += delta;
        eventBag.AddEvent(new CharacterStatChangedEvent(this, stat, delta));
    }

    public HealingResult ReceiveHealing(Healing healing, World world, EventBag eventBag)
    {
        int totalHealing = Math.Min(healing.Amount, GetResourceMaxValue(CharacterResource.Hp) - healing.Amount);
        AlterResourceCurrentValue(CharacterResource.Hp, healing.Amount, eventBag);
        return new HealingResult(totalHealing);
    }

    private int ApplyProtectionReductionToDamage(int damage, DamageType damageType)
    {
        return damageType switch
        {
            DamageType.True => damage,
            DamageType.Physical => (int)(damage / (1f + (GetResistance(Resistance.Physical) / 100f))),
            DamageType.Magical => (int)(damage / (1f + (GetResistance(Resistance.Magical) / 100f))),
            DamageType.Phantasmal => (int)(damage / (1f + (GetResistance(Resistance.Phantasmal) / 100f))),
            _ => throw new Exception("Invalid Damage type detected"),
        };
    }

    public AttackResult ReceiveAttack(Attack attack, World world, EventBag eventBag)
    {
        if (_resources[CharacterResource.Hp].CurrentValue == 0)
            return AttackResult.Ignored;

        int damageAfterProtection = ApplyProtectionReductionToDamage(attack.Damage, attack.DamageType);
        AlterResourceCurrentValue(CharacterResource.Hp, -damageAfterProtection, eventBag);

        AttackResult attackResult = new AttackResult(damageAfterProtection);

        if (_resources[CharacterResource.Hp].CurrentValue == 0)
            Die(world, eventBag);

        return attackResult;
    }

    public virtual void Die(World world, EventBag eventBag)
    {
        OnBeforeDying(world, eventBag);
        world.RemoveCharacter(this);
        eventBag.AddEvent(new CharacterDiedEvent(this));
    }

    protected abstract void OnBeforeDying(World world, EventBag eventBag);

    public bool HasEnoughSkill(CharacterAbility ability)
    {
        return GetSkill(ability.ParentSkill) >= ability.MinimumSkillRequired;
    }

    public bool HasEnoughResources(Dictionary<CharacterResource, int> resources)
    {
        foreach (KeyValuePair<CharacterResource, int> resource in resources)
        {
            if (resource.Key != CharacterResource.Sp && GetResourceCurrentValue(resource.Key) < resource.Value)
                return false;
        }
        return true;
    }

    public void PerformAction(CharacterAction action, World world, EventBag eventBag)
    {
        foreach (KeyValuePair<CharacterResource, int> actionCost in action.GetActionCosts(this))
        {
            if (actionCost.Key != CharacterResource.Sp && _resources[actionCost.Key].CurrentValue < actionCost.Value)
                throw new Exception($"Tried to execute an action without any enough resources! (Required {actionCost.Key}: {actionCost.Value}. Current: {_resources[actionCost.Key]}");
        }

        foreach (KeyValuePair<CharacterResource, int> actionCost in action.GetActionCosts(this))
        {
            AlterResourceCurrentValue(actionCost.Key, -actionCost.Value, eventBag);
        }

        action.Perform(this, world, eventBag);
    }

    public void StartTurn(World world, EventBag eventBag)
    {
        //Trigger start of turn buffs & effects
        AlterResourceCurrentValue(CharacterResource.Sp, _resources[CharacterResource.Sp].MaxValue, eventBag);
        TurnState = TurnState.PlayingTurn;
    }

    public void Pass(World world, EventBag eventBag)
    {
        TurnState = TurnState.EndingTurn;
    }

    public void EndTurn(World world, EventBag eventBag)
    {
        //Trigger end of turn buffs & effects
        ProcessFoodConsumption(world, eventBag);
        TurnState = TurnState.WaitingForTurn;
    }

    private void ProcessFoodConsumption(World world, EventBag eventBag)
    {
        if (_resources[CharacterResource.Food].CurrentValue == 0) 
            //Create a "Starve" action or something like that to encapsulate
            //the behaviour and create its own CharacterStarvedEvent.
            ReceiveAttack(new Attack(this, AttackType.True, DamageType.True, 1, 99999, 0, null), world, eventBag);
        else if (world.CurrentRound % 10 == 0)
            _resources[CharacterResource.Food].AlterCurrentValue(-1);
    }

    public abstract CharacterAction GetAction(World world);
    public abstract int GetMeleeAttacksCost();
    public abstract List<Attack> GetMeleeAttacks(Attackable attackable);
    public abstract int GetRangedAttacksCost();
    public abstract List<Attack> GetRangedAttacks(Attackable attackable);

    public bool CanBeAttacked()
    {
        return _resources[CharacterResource.Hp].CurrentValue > 0;
    }
}