using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Items;

public interface TileTargetItemUse
{
    public Dictionary<CharacterResource, int> UseCost { get; }
    public int Range { get; }
    public void Use(Humanoid user, Item item, Point targetTile, World world, EventBag eventBag);
    public ActionResult ValidateUse(Humanoid user, Item item, Point targetTile, World world);
    public void AfterUsed(Humanoid user, Item item, World world);
}