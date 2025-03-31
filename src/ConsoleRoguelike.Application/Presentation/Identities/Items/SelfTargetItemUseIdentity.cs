using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Application.Presentation.Identities.Items;

public class SelfTargetItemUseIdentity<T> where T : SelfTargetItemUse
{
    public string Name { get; }
    public string Description { get; }

    public string GetFullDescription(SelfTargetItemUse use)
    {
        string 
        return use.GetType().GetProperty(propName).GetValue(src, null);
    }
}