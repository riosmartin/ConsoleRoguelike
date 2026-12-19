using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Equipments;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Items.Blueprints;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Characters.Blueprints;

public abstract class HumanoidBlueprint
{
    public Type HumanoidType { get; }
    private readonly List<BlueprintExecutor> _startingItems;
    private readonly List<BlueprintExecutor> _stock;

    public HumanoidBlueprint(Type humanoidType,
                             List<BlueprintExecutor> startingItems) : this(humanoidType, startingItems, new List<BlueprintExecutor>())
    {

    }

    /// <param name="stock">What it carries to sell. It never equips it.</param>
    public HumanoidBlueprint(Type humanoidType,
                             List<BlueprintExecutor> startingItems,
                             List<BlueprintExecutor> stock)
    {
        HumanoidType = humanoidType ?? throw new ArgumentNullException(nameof(humanoidType));
        _startingItems = startingItems ?? throw new ArgumentNullException(nameof(startingItems));
        _stock = stock ?? throw new ArgumentNullException(nameof(stock));
    }

    public Humanoid Create(Guid id, string name, World world)
    {
        
        Humanoid humanoid = (Humanoid)Activator.CreateInstance(HumanoidType, id, name);
        EventBag mockEventBag = new EventBag();
        ((BaseCharacter)humanoid).BindAbilities(world.Properties.CharacterAbilities, mockEventBag);
        foreach (BlueprintExecutor executor in _startingItems)
        {
            foreach (Item item in executor.Execute(world))
            {
                humanoid.AddItem(item);
                if (item is Equipment equipment)
                {
                    foreach (BodyPart bodyPart in equipment.BodyParts)
                    {
                        if (!humanoid.GetSlotsInTheWay(equipment, bodyPart).Any())
                        {
                            humanoid.EquipItem(item, bodyPart, mockEventBag);
                            break;
                        }
                    }
                }

            }
        }
        foreach (Item item in CreateStock(world))
            humanoid.AddItem(item);
        return humanoid;
    }

    public List<Item> CreateStock(World world) => _stock.SelectMany(executor => executor.Execute(world)).ToList();
}
