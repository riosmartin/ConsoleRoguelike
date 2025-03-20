using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Application.Screens.Lists;

public interface ListColumn<ParentType, ChildType>
{
    public int Width { get; }
    public ColoredString GetHeader();
    public ColoredString GetParentContent(ParentType parent);
    public ColoredString GetChildContent(ChildType child, bool shortVersion);
}