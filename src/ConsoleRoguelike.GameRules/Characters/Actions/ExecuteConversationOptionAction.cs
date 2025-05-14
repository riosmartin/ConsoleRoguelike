using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Characters.Conversations;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Characters.Actions;

public class ExecuteConversationOptionAction : CharacterAction
{
    private const int BaseSpCost = 0;
    public ConversationChoice Option { get; }

    public ExecuteConversationOptionAction(ConversationChoice option)
    {
        Option = option;
    }

    public void Perform(Character performer, World world, EventBag eventBag)
    {
        /*
        Option.Execute(Dialog, world, eventBag);
        if (Option.NextPage is not null)
        {
            //eventBag.AddEvent(new DialogPageChanged(Dialog, Dialog.Conversation.GetPage(Option.NextPage)));
        }*/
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