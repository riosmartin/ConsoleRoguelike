using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Worlds;
namespace ConsoleRoguelike.Demo.Items.Instances.Potions;
public class LightHealingPotion : BasePotion
{
    public const int BaseRestoration = 10;
    public LightHealingPotion(Guid id, ItemCondition condition, ItemQuality quality) : base(id, condition, quality, 25) { }
    public override void Use(Humanoid user, World world, EventBag eventBag)
        => RestoreResources(user, new[] { CharacterResource.Hp }, GetRestoration(user, BaseRestoration), eventBag);
    public override ActionResult ValidateUse(Humanoid user, World world) => new SuccessfulActionResult();
}