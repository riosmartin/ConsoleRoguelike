
namespace ConsoleRoguelike.GameRules.Characters.Conversations;

public class Conversation
{
    public ConversationPage HomePage { get; }
    public Conversation(ConversationPage homePage)
    {
        HomePage = homePage ?? throw new ArgumentNullException(nameof(homePage));
    }
}

