using ConsoleRoguelike.GameRules.Characters;

namespace ConsoleRoguelike.Application.Presentation.Descriptors.Conversations;

public class ConversationDescriptor : Descriptor
{
    public ConversationDescriptor(string template) : base(template, typeof(Character))
    {

    }

    protected override string BuildDescription(Character character, object element)
    {
        
        return _template;
    }
}