using System.Runtime.CompilerServices;

namespace ConsoleRoguelike.Demo.Tests.Characters.Conversations;

/// <summary>
/// Which choices change the world (<see cref="ConversationChoice.ChangesWorld"/>). None does: resting is an action of its own.
/// </summary>
public class ConversationChoicesWorldTests
{
    public static TheoryData<Type> Choices
    {
        get
        {
            TheoryData<Type> data = new TheoryData<Type>();
            foreach (Type type in typeof(Hero).Assembly.GetTypes().Where(x => typeof(ConversationChoice).IsAssignableFrom(x) && !x.IsAbstract).OrderBy(x => x.Name))
            {
                data.Add(type);
            }
            return data;
        }
    }

    [Theory]
    [MemberData(nameof(Choices))]
    public void Choice_DoesNotChangeTheWorld(Type type)
    {
        Assert.False(((ConversationChoice)RuntimeHelpers.GetUninitializedObject(type)).ChangesWorld);
    }
}
