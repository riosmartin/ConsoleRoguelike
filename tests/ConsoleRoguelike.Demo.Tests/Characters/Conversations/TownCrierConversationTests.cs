using ConsoleRoguelike.Demo.Characters.Conversations.TownCrier;

namespace ConsoleRoguelike.Demo.Tests.Characters.Conversations;

public class TownCrierConversationTests
{
    private readonly TownCrier _crier = new TownCrier(Guid.NewGuid(), "Tobias");
    private readonly World _world = new TestWorldBuilder().Build();

    private ConversationPage Choose(Dialog dialog, ConversationChoice choice)
    {
        choice.Execute(dialog, _world, new EventBag());
        return dialog.CurrentPage;
    }

    [Fact]
    public void Home_OffersTheFiveTopicsAndBye()
    {
        List<ConversationChoice> choices = _crier.Conversation.HomePage.Choices;

        Assert.Equal(6, choices.Count);
        Assert.IsType<ByeConversationChoice>(choices.Last());
    }

    [Fact]
    public void EveryPersonAndTheCastle_HaveAPage()
    {
        Dialog dialog = new Dialog(_crier);
        HashSet<Type> reached = new HashSet<Type>();
        foreach (ConversationChoice topic in dialog.CurrentPage.Choices.SkipLast(1))
        {
            ConversationPage group = Choose(dialog, topic);
            reached.Add(group.GetType());
            foreach (ConversationChoice person in group.Choices.SkipLast(1))
            {
                ConversationPage page = Choose(dialog, person);
                reached.Add(page.GetType());
                Assert.Equal(group.GetType(), Choose(dialog, page.Choices[0]).GetType());
                Assert.IsType<TownCrierConversationHomePage>(Choose(dialog, page.Choices[1]));
            }
            Assert.IsType<TownCrierConversationHomePage>(Choose(dialog, group.Choices.Last()));
        }

        Type[] expected =
        {
            typeof(TownCrierConversationEquipmentPage), typeof(TownCrierConversationMagicPage), typeof(TownCrierConversationFoodAndLodgingPage),
            typeof(TownCrierConversationRickardPage), typeof(TownCrierConversationVoldoPage), typeof(TownCrierConversationIlvanaPage),
            typeof(TownCrierConversationArboloPage), typeof(TownCrierConversationCrystalysPage), typeof(TownCrierConversationMarlaPage),
            typeof(TownCrierConversationBankPage), typeof(TownCrierConversationCastlePage), typeof(TownCrierConversationBobPage),
        };
        Assert.Equal(expected.Select(x => x.Name).OrderBy(x => x), reached.Select(x => x.Name).OrderBy(x => x));
    }

    [Fact]
    public void Dialog_OnAnyPage_IsRestoredOnIt()
    {
        Dialog dialog = new Dialog(_crier);
        ConversationPage page = Choose(dialog, Choose(dialog, dialog.CurrentPage.Choices[0]).Choices[0]);

        object captured = GameRules.States.StateValues.Capture(new TownCrierBackToMagicChoice());
        ConversationChoice restored = (ConversationChoice)GameRules.States.StateValues.Restore(captured, typeof(ConversationChoice), null);

        Assert.IsType<TownCrierConversationRickardPage>(page);
        Assert.IsType<TownCrierConversationMagicPage>(Choose(dialog, restored));
    }

    //The dialog can only show 6.
    [Fact]
    public void EveryPageOfTheGame_HasSixChoicesAtMost()
    {
        List<Type> types = typeof(Hero).Assembly.GetTypes().Where(x => x.IsSubclassOf(typeof(ConversationPage)) && !x.IsAbstract).ToList();

        Assert.NotEmpty(types);
        Assert.All(types, x => Assert.InRange(((ConversationPage)Activator.CreateInstance(x)).Choices.Count, 1, 6));
    }

    //Pages that refer to each other in static lists can't be initialized, so the way back creates its page when it is chosen.
    [Fact]
    public void NoPageOfTheGame_LeadsBackToItselfThroughTheStaticLists()
    {
        foreach (Type type in typeof(Hero).Assembly.GetTypes().Where(x => x.IsSubclassOf(typeof(ConversationPage)) && !x.IsAbstract))
        {
            AssertNoWayBack((ConversationPage)Activator.CreateInstance(type), new HashSet<Type>());
        }
    }

    private static void AssertNoWayBack(ConversationPage page, HashSet<Type> path)
    {
        Assert.DoesNotContain(page.GetType(), path);
        HashSet<Type> next = new HashSet<Type>(path) { page.GetType() };
        foreach (ChangePageConversationChoice choice in page.Choices.OfType<ChangePageConversationChoice>())
        {
            AssertNoWayBack(choice.NextPage, next);
        }
    }
}
