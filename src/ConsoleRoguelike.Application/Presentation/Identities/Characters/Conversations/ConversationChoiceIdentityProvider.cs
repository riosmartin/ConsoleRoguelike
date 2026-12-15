using ConsoleRoguelike.Application.Presentation.Descriptors.Conversations;
using ConsoleRoguelike.Demo.Characters.Conversations.Choices;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Conversations;

namespace ConsoleRoguelike.Application.Presentation.Identities.Characters.Conversations;

public class ConversationChoiceIdentityProvider
{
    private readonly Dictionary<Type, ConversationChoiceIdentity> _identities;

    public ConversationChoiceIdentityProvider(Dictionary<Type, ConversationChoiceIdentity> identities)
    {
        _identities = identities ?? throw new ArgumentNullException(nameof(identities));
    }

    public ConversationChoiceIdentity GetIdentity(ConversationChoice choice)
    {
        if (_identities.ContainsKey(choice.GetType()))
        {
            return _identities[choice.GetType()];
        }

        return _identities.Single(x => x.Key.IsAssignableFrom(choice.GetType())).Value;

    }

    public string GetText(Character character, Character interlocutor, ConversationChoice choice)
    {
        string textKey = GetIdentity(choice).TextKey;
        ConversationDescriptor descriptor = choice is RestConversationChoice ? new RestChoiceDescriptor(textKey) : new ConversationDescriptor(textKey);
        return descriptor.GetDescription(character, interlocutor);
    }
}