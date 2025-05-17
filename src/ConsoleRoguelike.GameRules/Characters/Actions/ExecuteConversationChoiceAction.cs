using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Characters.Conversations;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Characters.Actions;

public class ExecuteConversationChoiceAction : CharacterAction
{
    private const int BaseSpCost = 0;
    public Dialog Dialog { get; }
    public ConversationChoice Choice { get; }

    public ExecuteConversationChoiceAction(Dialog dialog, ConversationChoice choice)
    {
        Dialog = dialog ?? throw new ArgumentNullException(nameof(dialog));
        Choice = choice ?? throw new ArgumentNullException(nameof(choice));
    }

    public void Perform(Character performer, World world, EventBag eventBag)
    {
        Choice.Execute(Dialog, world, eventBag);
        eventBag.AddEvent(new ConversationChoiceExecutedEvent(Dialog, Choice));
        if (Choice.NextPageKey is not null)
        {
            if (Choice.NextPageKey == "Home")
                Dialog.SetPage(Dialog.GetHomePageKey(), eventBag);
            else
                Dialog.SetPage(Choice.NextPageKey, eventBag);
        }
    }

    public ActionResult Validate(Character performer, World world)
    {
        if (performer is not PlayerCharacter)
            return new InvalidPerformerResult(performer);

        return new SuccessfulActionResult();
    }

    public Dictionary<CharacterResource, int> GetActionCosts(Character performer)
    {
        return new Dictionary<CharacterResource, int> { { CharacterResource.Sp, BaseSpCost } };
    }

}