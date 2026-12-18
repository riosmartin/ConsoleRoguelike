using ConsoleRoguelike.Demo.Characters.Actions;
using ConsoleRoguelike.GameRules.Characters;

namespace ConsoleRoguelike.Application.Presentation.Descriptors.Conversations;

public class RestChoiceDescriptor : ConversationDescriptor
{
    public RestChoiceDescriptor(string templateKey) : base(templateKey)
    {

    }

    protected override (string Name, object Value)[] GetArguments(Character character, object element)
    {
        return new (string, object)[] { ("price", RestAction.PricePerHour) };
    }
}
