using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Characters.Equipments;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Characters.Factions;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Shared;
using ConsoleRoguelike.GameRules.Worlds;
using ConsoleRoguelike.Shared;

namespace ConsoleRoguelike.GameRules.Characters.Actions;

public class StealItemsAction : CharacterAction
{
    private const int BaseStealChance = 50;
    private const float SkillRatio = 2.5f;
    private const float WeightPenalty = 10f;
    public List<Item> Items { get; }
    public Stealable Target { get; }

    public StealItemsAction(List<Item> items, Stealable target)
    {
        Items = items;
        Target = target;
    }

    public void Perform(Character performer, World world, EventBag eventBag)
    {
        int xp = SkillExperience.ValueXp(Items);
        Random rnd = new Random();
        float chance = GetStealChance(performer, Target, Items);
        if (chance == 0f || rnd.NextDouble() >= chance)
        {
            eventBag.AddEvent(new CharacterFailedToStealItemsEvent(performer, Target, Items));
            if (Target is Character victim && victim.HasFaction(CharacterFaction.Citizen) && performer.HasFaction(CharacterFaction.Player))
                world.SetFactionHostility(CharacterFaction.Citizen, CharacterFaction.Player, eventBag);
            SkillExperience.Award(performer, CharacterSkill.Legerdemain, SkillExperience.FailedXp(xp), eventBag);
            SkillExperience.Award(performer, CharacterSkill.Sneaking, SkillExperience.FailedXp(xp / 2), eventBag);
            return;
        }

        Humanoid humanoidPerformer = (Humanoid)performer;
        foreach (Item item in Items)
        {
            if (Target is Equipper equipper)
                equipper.UnequipIfEquipped(item, eventBag);

            Target.RemoveItem(item);
            humanoidPerformer.AddItem(item);
        }

        eventBag.AddEvent(new CharacterStoleItemsEvent(performer, Target, Items));
        SkillExperience.Award(performer, CharacterSkill.Legerdemain, xp, eventBag);
        SkillExperience.Award(performer, CharacterSkill.Sneaking, xp / 2, eventBag);
    }

    public ActionResult Validate(Character performer, World world)
    {
        if (performer is not Humanoid)
            return new InvalidPerformerResult(performer);

        if (Items.Count == 0 || Target is not TileInhabitant tileInhabitant)
            return new InvalidTargetResult();

        //It can die or be left behind after being chosen.
        if (!world.CurrentMap.InhabitantExists(tileInhabitant))
            return new InvalidTargetResult();

        if (world.CurrentMap.GetInhabitantPosition(tileInhabitant).Distance(world.CurrentMap.GetInhabitantPosition(performer)) > 1)
            return new OutOfRangeResult();

        foreach (Item item in Items)
        {
            if (!Target.HasItem(item))
                return new ItemNotFoundResult(item);
        }

        return new SuccessfulActionResult();
    }

    public static float GetItemStealChance(Character performer, Stealable target, Item item)
    {
        int performerStealing = (int)performer.GetStat(CharacterStat.Stealing);
        float effectiveDetection = target.StealthDetection + (item.Weight - 0.1f) * WeightPenalty;
        return Math.Clamp(BaseStealChance + (performerStealing - effectiveDetection) * SkillRatio, 0f, 100f) / 100f;
    }

    public static float GetStealChance(Character performer, Stealable target, List<Item> items)
    {
        if (items.Count == 0)
            return 0f;

        float stealChance = 1f;
        foreach (Item item in items)
        {
            stealChance *= GetItemStealChance(performer, target, item);
        }
        return stealChance;
    }

    public bool ConsumesTurn => true;

    public Dictionary<CharacterResource, int> GetActionCosts(Character performer)
    {
        return new Dictionary<CharacterResource, int>();
    }
}
