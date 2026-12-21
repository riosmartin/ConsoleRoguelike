using ConsoleRoguelike.Multiplayer.Serialization;
using ConsoleRoguelike.Networking.Messages;

namespace ConsoleRoguelike.Multiplayer.Messages;

/// <summary>
/// The game's messages on top of the networking protocol, and how they are serialized.
/// </summary>
public static class GameProtocol
{
    /// <summary>
    /// Changes whenever the game's messages or the state of its worlds change, so different versions don't play together and saves
    /// of another version aren't loaded.
    /// </summary>
    public const int Version = 11;

    public static MessageTypes CreateMessageTypes()
    {
        return new MessageTypes().Register<LobbyState>()
                                 .Register<SubmitCharacter>()
                                 .Register<EditCharacter>()
                                 .Register<SelectCharacter>()
                                 .Register<CharacterChoiceResult>()
                                 .Register<SetReady>()
                                 .Register<StartGame>()
                                 .Register<FullSnapshot>()
                                 .Register<NetworkIdsAssigned>()
                                 .Register<StateUpdate>()
                                 .Register<SubmitAction>()
                                 .Register<ActionRejected>()
                                 .Register<ActionResolved>()
                                 .Register<SetTimeMode>()
                                 .Register<SetGameSpeed>()
                                 .Register<PresentingChanged>()
                                 .Register<RequestResync>()
                                 .Register<PlayerConnectionChanged>();
    }

    /// <summary>
    /// The serializer of one side: captured values travel with that side's network ids.
    /// </summary>
    public static JsonMessageSerializer CreateSerializer(GameTypeNames typeNames, NetworkIds networkIds)
    {
        return new JsonMessageSerializer(CreateMessageTypes(), new CapturedValueJsonConverter(typeNames, networkIds));
    }
}
