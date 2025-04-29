using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Combat.OnHitEffects;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Worlds;
using ConsoleRoguelike.Shared;

namespace ConsoleRoguelike.GameRules.Characters.Actions;

public class ThrowItemAction : CharacterAction
{
    public Item Item { get; }
    public Point TargetTile { get; }

    public ThrowItemAction(Item item, Point targetTile)
    {
        Item = item ?? throw new ArgumentNullException(nameof(item));
        TargetTile = targetTile;
    }

    public void Perform(Character performer, World world, EventBag eventBag)
    {
        Point performerTile = world.CurrentMap.GetInhabitantPosition(performer);
        int throwingPower = (int)performer.GetStat(CharacterStat.ThrowingPower);
        int throwDistance = (int)performerTile.Distance(TargetTile);
        int throwPrecision = Item.GetThrowPrecision(throwingPower, throwDistance);
        Random rnd = new Random();
        Point targetTile = rnd.Next(0, 101) < throwPrecision ? TargetTile : world.CurrentMap.GetRandomAdjacentTile(TargetTile);
        TileInhabitant inhabitant = world.CurrentMap.GetInhabitantAt(targetTile);
        
        eventBag.AddEvent(new ItemThrowEvent(performer, Item, targetTile));

        if (inhabitant is null)
        {
            world.CurrentMap.AddItem(Item, targetTile, eventBag);
            return;
        }
        
        int throwDamage = Item.GetThrowDamage(throwingPower);
        List<OnHitEffect> onHitEffects = Item is MeleeWeapon meleeWeapon ? meleeWeapon.OnHitEffects : null;
        Attack attack = new Attack(performer, AttackType.Ranged, DamageType.Physical, throwDamage, 200, 0, onHitEffects);
        inhabitant.ReceiveAttack(attack, world, eventBag);
        inhabitant = world.CurrentMap.GetInhabitantAt(targetTile);
        
        if (inhabitant is null || inhabitant.AllowsItemBeneath)
            world.CurrentMap.AddItem(Item, targetTile, eventBag);
        else
            world.CurrentMap.AddItem(Item, world.CurrentMap.GetRandomAdjacentTile(targetTile), eventBag);
    }

    public ActionResult Validate(Character performer, World world)
    {
        if (performer is not Humanoid humanoid)
            return new InvalidPerformerResult(performer);

        Point performerTile = world.CurrentMap.GetInhabitantPosition(performer);
        if (performerTile.Distance(TargetTile) > Item.GetThrowDistance((int)humanoid.GetStat(CharacterStat.ThrowingPower)))
            return new OutOfRangeResult();

        return new SuccessfulActionResult();
    }

    public Dictionary<CharacterResource, int> GetActionCosts(Character performer)
    {
        return new Dictionary<CharacterResource, int> () { { CharacterResource.Sp, Item.GetThrowSpCost() } };
    }
}