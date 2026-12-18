using ConsoleRoguelike.Demo.Events;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Crafting;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.States;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Inhabitants.Campfires;

/// <summary>
/// Fire to craft with, for a number of rounds. It blocks the way but not the vision, and attacking it puts it out.
/// </summary>
public class Campfire : ExpiringInhabitant, CraftingSourceProvider, Restorable, LightSource
{
    public const int DurationRounds = 300;

    public Guid Id { get; }
    public int ExpiresAtRound { get; private set; }
    public bool BlocksVision => false;
    public int LightRadius => 5;
    public bool AllowsItemBeneath => true;
    public bool IsSpentByUse => false;
    public Dictionary<CharacterResource, int> CraftingCosts { get; }

    public Campfire(Guid id, int expiresAtRound)
    {
        Id = id;
        ExpiresAtRound = expiresAtRound;
        CraftingCosts = new Dictionary<CharacterResource, int>();
    }

    public void CaptureState(StateWriter writer)
    {
        writer.Write("expiresAtRound", ExpiresAtRound);
    }

    public void RestoreState(StateReader reader)
    {
        ExpiresAtRound = reader.Read<int>("expiresAtRound");
    }

    public bool Provides(CraftingSource source)
    {
        return source is CraftingSource.Fire;
    }

    public void OnUsedForCrafting(Humanoid user, World world, EventBag eventBag)
    {

    }

    public bool CanBeAttacked()
    {
        return true;
    }

    /// <summary>
    /// Any attack puts it out. It isn't a hit, so it deals no damage and on-hit effects don't apply.
    /// </summary>
    public AttackResult ReceiveAttack(Attack attack, World world, EventBag eventBag)
    {
        //The second weapon of the attack that put it out.
        if (!world.CurrentMap.InhabitantExists(this))
            return AttackResult.Ignored;

        world.CurrentMap.RemoveInhabitant(this);
        eventBag.AddEvent(new CampfirePutOutEvent(this, attack.Attacker));

        return new AttackResult(AttackResultType.Negated, 0);
    }

    public int GetResistance(Resistance resistance)
    {
        return 0;
    }
}
