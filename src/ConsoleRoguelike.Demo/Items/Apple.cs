using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.Shared;

namespace ConsoleRoguelike.Demo.Items;

public class Apple : BaseItem
{
    public Apple() : base(Guid.NewGuid(), new ResourceI(75, 100), 0.1f, 10)
    {
        
    }
}