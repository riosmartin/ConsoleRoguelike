using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Shared;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Worlds;
using ConsoleRoguelike.GameRules.Characters.Abilities;
using ConsoleRoguelike.GameRules.Characters.Buffs;
using ConsoleRoguelike.GameRules.Characters.Attributes;
using ConsoleRoguelike.GameRules.Characters.Conversations;
using ConsoleRoguelike.GameRules.Characters.Factions;

namespace ConsoleRoguelike.GameRules.Characters;

public interface Character : Entity,
                             Healable, 
                             TileInhabitant
{
    public string Name { get; }
    public TurnState TurnState { get; }
    public int VisionRange { get; }
    //Derived Stats
    public Conversation Conversation { get; }
    public IReadOnlyCollection<CharacterFaction> Factions { get; }
    public Character LastAttacker { get; }
    public Guid? PursuitTargetId { get; set; }
    public void AddFaction(CharacterFaction faction);
    public void RemoveFaction(CharacterFaction faction);
    public bool HasFaction(CharacterFaction faction);
    public IReadOnlyCollection<CharacterFaction> EnemyFactions { get; }
    public void AddEnemyFaction(CharacterFaction faction);
    public void RemoveEnemyFaction(CharacterFaction faction);
    public bool HasEnemyFaction(CharacterFaction faction);
    public bool IsEnemy(Character character);
    public bool IsHostileTo(Character character, World world);
    public void BecomeHostileTo(Character character, EventBag eventBag);
    public void ForgetLastAttacker();
    public void OnPlayerLeftMap();
    public void AddBuff(Buff buff, EventBag eventBag);
    public void RemoveBuff(Buff buff, EventBag eventBag);
    public void ReplaceBuff(Buff newBuff, EventBag eventBag);
    public bool HasBuff(Type buffType);
    public IReadOnlyCollection<Buff> Buffs { get; }
    public T GetBuff<T>() where T : Buff;
    public int GetResourceCurrentValue(CharacterResource resource);
    public int GetResourceMaxValue(CharacterResource resource);
    public bool IsResourceFull(CharacterResource resource);
    public void AlterResourceCurrentValue(CharacterResource resource, int delta, EventBag eventBag);
    public void AlterResourceMaxValue(CharacterResource resource, int delta, EventBag eventBag);
    public int GetAttribute(CharacterAttribute attribute);
    public void AlterAttribute(CharacterAttribute attribute, int delta, EventBag eventBag);
    public float GetBaseSkill(CharacterSkill skill);
    public int GetBonusSkill(CharacterSkill skill);
    public void AlterBonusSkill(CharacterSkill skill, int delta, EventBag eventBag);
    public void AlterBaseSkill(CharacterSkill skill, float delta, EventBag eventBag);
    public void AddSkillXp(CharacterSkill skill, int xp, EventBag eventBag);
    public int GetSkill(CharacterSkill skill);
    public float GetStat(CharacterStat stat);
    public void AlterStat(CharacterStat stat, float delta, EventBag eventBag);
    public List<Attack> GetMeleeAttacks(Attackable target);
    public List<Attack> GetRangedAttacks(Attackable target, int distance);
    public bool HasEnoughSkill(CharacterAbility ability);
    public bool IsPassiveActive(PassiveAbility ability);
    public int GetAbilityCooldown(CharacterAbility ability, int currentRound);
    public void StartAbilityCooldown(CharacterAbility ability, int currentRound);
    public bool HasEnoughResources(Dictionary<CharacterResource, int> resources);
    public void PerformAction(CharacterAction action, World gamestate, EventBag eventBag);
    public void EndTurn(World world, EventBag eventBag);
    public void StartTurn(World world, EventBag eventBag);
    public void Pass(World world, EventBag eventBag);
    public CharacterAction GetAction(World world);
    public void Die(World world, EventBag eventBag);
}
