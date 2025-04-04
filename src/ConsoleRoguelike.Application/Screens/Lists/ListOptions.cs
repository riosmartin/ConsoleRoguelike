namespace ConsoleRoguelike.Application.Screens.Lists;

public class ListOptions
{
    public readonly bool AllowMultiselect;
    public readonly bool ExpandSingleItem;
    public ListOptions(bool allowMultiselect = true, bool expandSingleItem = true)
    {
        AllowMultiselect = allowMultiselect;
        ExpandSingleItem = expandSingleItem;
    }
}