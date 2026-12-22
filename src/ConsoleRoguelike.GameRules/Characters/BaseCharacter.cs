using ConsoleRoguelike.GameRules.Characters.Abilities;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Characters.Attributes;
using ConsoleRoguelike.GameRules.Characters.Attributes.LevelingHandlers;
using ConsoleRoguelike.GameRules.Characters.Buffs;

using ConsoleRoguelike.GameRules.Characters.Conversations;
using ConsoleRoguelike.GameRules.Characters.Factions;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Characters.Skills.LevelingHandlers;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Shared;
using ConsoleRoguelike.GameRules.States;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Characters;

public abstract partial class BaseCharacter : Character, Restorable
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
        {CharacterSkill.Alchemy, new CraftingProfessionSkillLevelingHandler()},
        {CharacterSkill.Smithing, new CraftingProfessionSkillLevelingHandler()},
        {CharacterSkill.Cooking, new CraftingProfessionSkillLevelingHandler()},
        {CharacterSkill.Survival, new SurvivalSkillLevelingHandler()},
        {CharacterSkill.BlackMagic, new BlackMagicSkillLevelingHandler()},
        {CharacterSkill.BlueMagic, new BlueMagicSkillLevelingHandler()},
        {CharacterSkill.BluntWeapons, new BluntWeaponsSkillLevelingHandler()},
        {CharacterSkill.Bows, new BowsSkillLevelingHandler()},
        {CharacterSkill.Crossbows, new CrossbowsSkillLevelingHandler()},
        {CharacterSkill.Daggers, new DaggersSkillLevelingHandler()},
        {CharacterSkill.DualWielding, new DualWieldingSkillLevelingHandler()},
        {CharacterSkill.Athletics, new AthleticsSkillLevelingHandler()},
        {CharacterSkill.GreenMagic, new GreenMagicSkillLevelingHandler()},
        {CharacterSkill.HeavyArmor, new HeavyArmorSkillLevelingHandler()},
        {CharacterSkill.LightArmor, new LightArmorSkillLevelingHandler()},
        {CharacterSkill.MediumArmor, new MediumArmorSkillLevelingHandler()},
        {CharacterSkill.Robes, new RobesSkillLevelingHandler()},
        {CharacterSkill.Perception, new PerceptionSkillLevelingHandler()},
        {CharacterSkill.Trading, new TradingSkillLevelingHandler()},
        {CharacterSkill.RedMagic, new RedMagicSkillLevelingHandler()},
        {CharacterSkill.Sneaking, new SneakingSkillLevelingHandler()},
        {CharacterSkill.Swords, new SwordsSkillLevelingHandler()},
    };

    private readonly Dictionary<CharacterAttribute, int> _attributes;
    private readonly Dictionary<CharacterSkill, ResourceF> _baseSkills;
    private readonly Dictionary<CharacterSkill, int> _bonusSkills;
    private readonly Dictionary<CharacterResource, ResourceI> _resources;
    private readonly Dictionary<CharacterStat, float> _stats;
    private readonly Dictionary<Type, Buff> _buffs;
    private readonly HashSet<CharacterFaction> _factions;
    private readonly HashSet<CharacterFaction> _enemyFactions;
    private readonly HashSet<Guid> _hostileCharacters;
    public Guid Id { get; private set; }
    public string Name { get; private set; }

    internal void SetCreationName(string name)
    {
        Name = name;
    }
    public TurnState TurnState { get; protected set; }
    public Guid? NaturalHomeMap { get; set; }
    public bool BlocksVision { get; private set; }
    public bool AllowsItemBeneath { get; private set; }
    public Conversation Conversation { get; }
    public IReadOnlyCollection<CharacterFaction> Factions => _factions;
    public IReadOnlyCollection<CharacterFaction> EnemyFactions => _enemyFactions;

    /// <summary>
    /// The last character that attacked this one, until it is forgotten.
    /// </summary>
    public Character LastAttacker { get; private set; }
    public Guid? PursuitTargetId { get; set; }

    //Rounded before truncating, so a value that should be whole isn't lowered by float precision errors.
    public int VisionRange => Math.Max(MinimumVisionRange, (int)Math.Round(GetStat(CharacterStat.VisionRange), 2));

    public BaseCharacter(Guid id, string name, int maxHp, Conversation conversation)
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
        _factions = new HashSet<CharacterFaction>();
        _enemyFactions = new HashSet<CharacterFaction>();
        _hostileCharacters = new HashSet<Guid>();

        _resources[CharacterResource.Hp] = new ResourceI(maxHp, maxHp, false);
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
        _stats[CharacterStat.BackstabPower] = 100;
    }

    public abstract int GetResistance(Resistance resistance);

    public void AddBuff(Buff buff, EventBag eventBag)
    {
        if (_buffs.ContainsKey(buff.GetType()))
            throw new Exception("Tried adding an existing buff into a character");

        using var change = BeginSkillChange(eventBag);
        _buffs.Add(buff.GetType(), buff);
        buff.Apply(this, eventBag);
        eventBag.AddEvent(new CharacterBuffChangedEvent(this, buff.GetType().Name, true));
    }

    public void RemoveBuff(Buff buff, EventBag eventBag)
    {
        using var change = BeginSkillChange(eventBag);
        if (_buffs.Remove(buff.GetType(), out Buff active))
        {
            active.Remove(this, eventBag);
            eventBag.AddEvent(new CharacterBuffChangedEvent(this, active.GetType().Name, false));
        }
    }

    public void ReplaceBuff(Buff newBuff, EventBag eventBag)
    {
        using var change = BeginSkillChange(eventBag);
        RemoveBuff(newBuff, eventBag);
        AddBuff(newBuff, eventBag);
    }

    public IReadOnlyCollection<Buff> Buffs => _buffs.Values;
    public T GetBuff<T>() where T : Buff => _buffs.GetValueOrDefault(typeof(T)) as T;

    public bool HasBuff(Type buffType)
    {
        return _buffs.ContainsKey(buffType);
    }

    /// <summary>
    /// The character's own state. Its abilities, conversation and AI come from its type and aren't captured.
    /// </summary>
    public virtual void CaptureState(StateWriter writer)
    {
        writer.Write("name", Name);
        writer.Write("resources", _resources);
        writer.Write("attributes", _attributes);
        writer.Write("baseSkills", _baseSkills);
        writer.Write("bonusSkills", _bonusSkills);
        writer.Write("activePassives", _activePassives.OrderBy(x => x, StringComparer.Ordinal).ToList());
        writer.Write("abilityReadyRounds", _abilityReadyRounds);
        writer.Write("stats", _stats);
        writer.Write("manaProgress", _manaProgress);
        writer.Write("buffs", _buffs.Values.ToList());
        writer.Write("factions", _factions.OrderBy(x => x).ToList());
        writer.Write("enemyFactions", _enemyFactions.OrderBy(x => x).ToList());
        writer.Write("hostileCharacters", _hostileCharacters.OrderBy(x => x).ToList());
        writer.Write("lastAttacker", LastAttacker);
        writer.Write("pursuitTargetId", PursuitTargetId);
        writer.Write("turnState", TurnState);
        writer.Write("naturalHomeMap", NaturalHomeMap);
    }

    /// <summary>
    /// Sets every value as it was captured, without leveling handlers or events.
    /// </summary>
    public virtual void RestoreState(StateReader reader)
    {
        CopyInto(reader.Read<Dictionary<CharacterResource, ResourceI>>("resources"), _resources);
        CopyInto(reader.Read<Dictionary<CharacterAttribute, int>>("attributes"), _attributes);
        CopyInto(reader.Read<Dictionary<CharacterSkill, ResourceF>>("baseSkills"), _baseSkills);
        CopyInto(reader.Read<Dictionary<CharacterSkill, int>>("bonusSkills"), _bonusSkills);
        _activePassives.Clear();
        _activePassives.UnionWith(reader.Read<List<string>>("activePassives"));
        CopyInto(reader.Read<Dictionary<string, int>>("abilityReadyRounds"), _abilityReadyRounds);
        CopyInto(reader.Read<Dictionary<CharacterStat, float>>("stats"), _stats);
        foreach (CharacterStat stat in Enum.GetValues<CharacterStat>())
            _stats.TryAdd(stat, 0);
        foreach (CharacterSkill skill in Enum.GetValues<CharacterSkill>())
        {
            _baseSkills.TryAdd(skill, new ResourceF(0, 100));
            _bonusSkills.TryAdd(skill, 0);
        }
        _manaProgress.Clear();
        if (reader.Has("manaProgress"))
            CopyInto(reader.Read<Dictionary<CharacterResource, double>>("manaProgress"), _manaProgress);

        _buffs.Clear();
        foreach (Buff buff in reader.Read<List<Buff>>("buffs"))
        {
            _buffs.Add(buff.GetType(), buff);
        }

        _factions.Clear();
        _factions.UnionWith(reader.Read<List<CharacterFaction>>("factions"));
        _enemyFactions.Clear();
        _enemyFactions.UnionWith(reader.Read<List<CharacterFaction>>("enemyFactions"));
        _hostileCharacters.Clear();
        _hostileCharacters.UnionWith(reader.Read<List<Guid>>("hostileCharacters"));
        LastAttacker = reader.Read<Character>("lastAttacker");
        PursuitTargetId = reader.Read<Guid?>("pursuitTargetId");
        TurnState = reader.Read<TurnState>("turnState");
        NaturalHomeMap = reader.Has("naturalHomeMap") ? reader.Read<Guid?>("naturalHomeMap") : null;
    }

    private static void CopyInto<TKey, TValue>(Dictionary<TKey, TValue> source, Dictionary<TKey, TValue> destination)
    {
        destination.Clear();
        foreach (KeyValuePair<TKey, TValue> entry in source)
        {
            destination.Add(entry.Key, entry.Value);
        }
    }

    public void AddFaction(CharacterFaction faction)
    {
        _factions.Add(faction);
    }

    public void RemoveFaction(CharacterFaction faction)
    {
        _factions.Remove(faction);
    }

    public bool HasFaction(CharacterFaction faction)
    {
        return _factions.Contains(faction);
    }

    public void AddEnemyFaction(CharacterFaction faction)
    {
        _enemyFactions.Add(faction);
    }

    public void RemoveEnemyFaction(CharacterFaction faction)
    {
        _enemyFactions.Remove(faction);
    }

    public bool HasEnemyFaction(CharacterFaction faction)
    {
        return _enemyFactions.Contains(faction);
    }

    /// <summary>
    /// Whether the other character belongs to any of this character's enemy factions, whatever other factions they both have.
    /// </summary>
    public bool IsEnemy(Character character)
    {
        return character.Factions.Any(_enemyFactions.Contains);
    }

    /// <summary>
    /// Whether this character considers the other one an enemy: because it belongs to one of its enemy factions, which lasts for good,
    /// or because of something it did (personal hostility, which ends when the player leaves the map).
    /// </summary>
    public virtual bool IsHostileTo(Character character, World world)
    {
        return _hostileCharacters.Contains(character.Id) || IsEnemy(character);
    }

    public void BecomeHostileTo(Character character, EventBag eventBag)
    {
        if (_hostileCharacters.Add(character.Id))
            eventBag.AddEvent(new CharacterBecameHostileEvent(this, character));
    }

    public void ForgetLastAttacker()
    {
        LastAttacker = null;
    }

    /// <summary>
    /// The hostility between characters ends when the player leaves their map. The one between factions is kept by the world.
    /// </summary>
    public virtual void OnPlayerLeftMap()
    {
        _hostileCharacters.Clear();
        PursuitTargetId = null;
        if (GetBuff<StealthBuff>() is { } stealth) { stealth.DetectedBy.Clear(); stealth.LastRolls.Clear(); }
        ForgetLastAttacker();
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
        if (_pendingResourceMaxChanges.Remove(resource, out int pendingMaximum))
            ApplyResourceMaxValue(resource, pendingMaximum, eventBag);
        _resources[resource].AlterCurrentValue(delta);
        eventBag.AddEvent(new CharacterResourceCurrentValueChangedEvent(this, resource, delta));
    }

    public void AlterResourceMaxValue(CharacterResource resource, int delta, EventBag eventBag)
    {
        if (_skillChangeDepth > 0 && _characterAbilities is not null)
        {
            _pendingResourceMaxChanges[resource] = _pendingResourceMaxChanges.GetValueOrDefault(resource) + delta;
            return;
        }
        ApplyResourceMaxValue(resource, delta, eventBag);
    }

    private void ApplyResourceMaxValue(CharacterResource resource, int delta, EventBag eventBag)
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

        using var change = BeginSkillChange(eventBag);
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

    public void AddSkillXp(CharacterSkill skill, int xp, EventBag eventBag)
    {
        if (xp < 0)
            throw new ArgumentOutOfRangeException(nameof(xp));

        float currentValue = GetBaseSkill(skill);
        int level = (int)currentValue;
        if (xp == 0 || level == SkillExperience.MaxLevel)
            return;

        long remainingXp = (long)SkillExperience.CurrentXp(currentValue) + xp;
        int requiredXp = SkillExperience.RequiredXp(level);
        while (level < SkillExperience.MaxLevel && remainingXp >= requiredXp)
        {
            remainingXp -= requiredXp;
            level++;
            requiredXp = SkillExperience.RequiredXp(level);
        }

        int acceptedXp = xp;
        if (level == SkillExperience.MaxLevel)
        {
            acceptedXp -= (int)remainingXp;
            remainingXp = 0;
        }

        float newValue = requiredXp == 0 ? level : level + (float)remainingXp / requiredXp;
        AlterBaseSkill(skill, newValue - currentValue, eventBag);
        eventBag.AddEvent(new CharacterSkillXpChangedEvent(this, skill, acceptedXp, (int)remainingXp));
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
        using var change = BeginSkillChange(eventBag);
        float newValue = _bonusSkills[skill] + delta;
        float currentValue = _bonusSkills[skill];

        _bonusSkills[skill] += delta;

        _skillLevelingHandlers[skill].OnSkillLevelChanged((int)currentValue, (int)newValue, this, eventBag);
        
        eventBag.AddEvent(new CharacterSkillChangedEvent(this, skill, delta));
    }

    public float GetStat(CharacterStat stat)
    {
        return stat switch
        {
            CharacterStat.RedSpellpower or CharacterStat.BlueSpellpower or CharacterStat.GreenSpellpower or CharacterStat.BlackSpellpower => _stats[stat] + _stats[CharacterStat.Spellpower],
            CharacterStat.RedManaRegeneration or CharacterStat.BlueManaRegeneration or CharacterStat.GreenManaRegeneration or CharacterStat.BlackManaRegeneration => Math.Max(0, 100 + _stats[stat] + _stats[CharacterStat.ManaRegeneration]),
            _ => _stats[stat]
        };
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

    public AttackPrediction PredictAttack(Attack attack)
    {
        return AttackResolution.Predict(attack, this);
    }

    public AttackResult ReceiveAttack(Attack attack, World world, EventBag eventBag)
    {
        if (_resources[CharacterResource.Hp].CurrentValue == 0)
            return AttackResult.Ignored;

        if (attack.AttackType == AttackType.Magic)
            StealthCombat.BreakStealth(attack.Attacker, world, eventBag);
        if (world.TimeMode == Engine.Time.TimeMode.Continuous && this is PlayerCharacter && attack.Attacker.Id != Id)
            eventBag.PlayerAttacked = true;

        AttackResult attackResult = AttackResolution.Resolve(attack, this);
        if (attackResult.Type is AttackResultType.Hit or AttackResultType.Blocked)
            AlterResourceCurrentValue(CharacterResource.Hp, -attackResult.DamageDealt, eventBag);
        if (attackResult.Type == AttackResultType.Parried)
            ReplaceBuff(new ParryBuff(1, TurnState != TurnState.WaitingForTurn), eventBag);
        if (attackResult.Type == AttackResultType.Hit && attackResult.DamageDealt > 0 && CanBeAttacked())
            ApplyWeaponEffects(attack, eventBag);

        SkillExperience.AwardDefense(this, attack, attackResult, eventBag);

        if (_resources[CharacterResource.Hp].CurrentValue == 0)
            Die(world, eventBag);

        ReactToAttacker(attack.Attacker, world, eventBag);

        return attackResult;
    }

    private void ReactToAttacker(Character attacker, World world, EventBag eventBag)
    {
        //Self-inflicted attacks (e.g. casting an ability on its own tile) change no hostility for anyone.
        if (attacker.Id == Id)
            return;

        //Players are always allies: they can harm each other, but that never makes anyone hostile.
        if (attacker is PlayerCharacter && this is PlayerCharacter)
            return;

        if (_resources[CharacterResource.Hp].CurrentValue > 0)
        {
            LastAttacker = attacker;
            BecomeHostileTo(attacker, eventBag);
        }

        if (attacker.HasFaction(CharacterFaction.Player) && HasFaction(CharacterFaction.Citizen))
            world.SetFactionHostility(CharacterFaction.Citizen, CharacterFaction.Player, eventBag);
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
            if (GetResourceCurrentValue(resource.Key) < resource.Value)
                return false;
        }
        return true;
    }

    public void PerformAction(CharacterAction action, World world, EventBag eventBag)
    {
        foreach (KeyValuePair<CharacterResource, int> actionCost in action.GetActionCosts(this))
        {
            if (_resources[actionCost.Key].CurrentValue < actionCost.Value)
                throw new Exception($"Tried to execute an action without any enough resources! (Required {actionCost.Key}: {actionCost.Value}. Current: {_resources[actionCost.Key]}");
        }

        foreach (KeyValuePair<CharacterResource, int> actionCost in action.GetActionCosts(this))
        {
            AlterResourceCurrentValue(actionCost.Key, -actionCost.Value, eventBag);
        }

        action.Perform(this, world, eventBag);

        //A character killed by its own action has no turn left to end.
        if (action.ConsumesTurn && world.CurrentMap.InhabitantExists(this))
            Pass(world, eventBag);
    }

    public void StartTurn(World world, EventBag eventBag)
    {
        //Trigger start of turn buffs & effects
        TurnState = TurnState.PlayingTurn;
        if (GetBuff<StunBuff>() is { Deferred: false })
        {
            if (this is PlayerCharacter player)
                player.SetNextAction(null);
            Pass(world, eventBag);
        }
    }

    public void Pass(World world, EventBag eventBag)
    {
        TurnState = TurnState.EndingTurn;
    }

    public void ResetTurn() => TurnState = TurnState.WaitingForTurn;

    public virtual void EndTurn(World world, EventBag eventBag)
    {
        EndCombatEffects(world, eventBag);
        TurnState = TurnState.WaitingForTurn;
    }

    public abstract CharacterAction GetAction(World world);
    public abstract List<Attack> GetMeleeAttacks(Attackable attackable);
    public abstract List<Attack> GetRangedAttacks(Attackable attackable, int distance);

    public bool CanBeAttacked()
    {
        return _resources[CharacterResource.Hp].CurrentValue > 0;
    }
}
