using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Maps;

namespace ConsoleRoguelike.GameRules.Gathering;

public interface ResourceNode : TileInhabitant
{
    public GatheringActivity GatheringActivity { get; }
    public Type ProductType { get; }
    public Item CreateResource(int quality);
}
