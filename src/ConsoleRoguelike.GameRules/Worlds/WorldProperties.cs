using ConsoleRoguelike.GameRules.Characters.Blueprints;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Crafting;
using ConsoleRoguelike.GameRules.Items.Enchantments;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.GameRules.Worlds;

public class WorldProperties
{
    public CharacterAbilities CharacterAbilities { get; private set; }
    public ItemEnchantments ItemEnchantments { get; private set; }
    public List<Type> ItemTypes { get; private set; }
    public Dictionary<Type, HumanoidBlueprint> HumanoidBlueprints { get; private set; }
    public CraftingRecipes CraftingRecipes { get; private set; }
    public Action<World, EventBag> ScheduledUpdate { get; init; }
    public IReadOnlyList<int> ScheduleMinutes { get; init; } = WorldClock.DailyBoundaries;
    public WorldProperties(CharacterAbilities characterAbilities,
                           ItemEnchantments itemEnchantments,
                           List<Type> itemTypes,
                           Dictionary<Type, HumanoidBlueprint> humanoidBlueprints,
                           CraftingRecipes craftingRecipes)
    {
        CharacterAbilities = characterAbilities ?? throw new ArgumentNullException(nameof(characterAbilities));
        ItemEnchantments = itemEnchantments ?? throw new ArgumentNullException(nameof(itemEnchantments));
        ItemTypes = itemTypes ?? throw new ArgumentNullException(nameof(itemTypes));
        HumanoidBlueprints = humanoidBlueprints ?? throw new ArgumentNullException(nameof(humanoidBlueprints));
        CraftingRecipes = craftingRecipes ?? throw new ArgumentNullException(nameof(craftingRecipes));
    }
}
