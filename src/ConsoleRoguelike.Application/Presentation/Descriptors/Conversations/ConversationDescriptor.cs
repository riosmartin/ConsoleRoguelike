using ConsoleRoguelike.GameRules.Characters;

namespace ConsoleRoguelike.Application.Presentation.Descriptors.Conversations;

public class ConversationDescriptor : Descriptor
{
    public ConversationDescriptor(string templateKey) : base(templateKey, typeof(Character))
    {

    }
}
