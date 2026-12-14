using ConsoleRoguelike.Application.Presentation.Descriptors.Conversations;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Conversations;

namespace ConsoleRoguelike.Application.Presentation.Identities.Characters.Conversations;

public class ConversationPageIdentityProvider
{
    private readonly Dictionary<Type, ConversationPageIdentity> _identities;

    public ConversationPageIdentityProvider(Dictionary<Type, ConversationPageIdentity> identities)
    {
        _identities = identities ?? throw new ArgumentNullException(nameof(identities));
    }

    public ConversationPageIdentity GetIdentity(ConversationPage page)
    {
        if (_identities.ContainsKey(page.GetType()))
        {
            return _identities[page.GetType()];
        }

        return _identities.Single(x => x.Key.IsAssignableFrom(page.GetType())).Value;

    }

    public string GetText(Character character, Character interlocutor, ConversationPage page)
    {
        ConversationDescriptor descriptor = new ConversationDescriptor(GetIdentity(page).TextKey);
        return descriptor.GetDescription(character, interlocutor);
    }
}