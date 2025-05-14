using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Conversations;
using ConsoleRoguelike.GameRules.Characters.Equipments;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Items.Blueprints;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Characters.Blueprints;

public abstract class HumanoidBlueprint
{
    public Type HumanoidType { get; }
    private readonly List<BlueprintExecutor> _startingItems;

    public HumanoidBlueprint(Type humanoidType,
                             List<BlueprintExecutor> startingItems)
    {
        HumanoidType = humanoidType ?? throw new ArgumentNullException(nameof(humanoidType));
        _startingItems = startingItems ?? throw new ArgumentNullException(nameof(startingItems));
    }

    public Humanoid Create(Guid id, string name, World world)
    {
        
        Humanoid humanoid = (Humanoid)Activator.CreateInstance(HumanoidType, id, name);
        EventBag mockEventBag = new EventBag();
        foreach (BlueprintExecutor executor in _startingItems)
        {
            foreach (Item item in executor.Execute(world))
            {
                humanoid.AddItem(item);
                if (item is Equipment equipment)
                {
                    foreach (BodyPart bodyPart in equipment.BodyParts)
                    {
                        if (humanoid.GetEquipment(bodyPart) is null)
                        {
                            humanoid.EquipItem(item, bodyPart, mockEventBag);
                            break;
                        }
                    }
                }

            }
        }
        return humanoid;
    }
}