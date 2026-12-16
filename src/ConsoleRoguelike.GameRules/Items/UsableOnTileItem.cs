using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Items;

public interface UsableOnTileItem
{
    public Dictionary<CharacterResource, int> UseCost { get; }
    public bool ConsumesTurn { get; }
    public int Range { get; }
    public int Cooldown { get; }
    public int RemainingCooldown { get; }
    public void Use(Humanoid user, Point targetTile, World world, EventBag eventBag);
    public ActionResult ValidateUse(Humanoid user, Point targetTile, World world);
    public void AfterUsed(Humanoid user, Point targetTile, World world, EventBag eventBag);
    public void ReduceCooldown(EventBag eventBag);
    public void IncurCooldown(EventBag eventBag);
}