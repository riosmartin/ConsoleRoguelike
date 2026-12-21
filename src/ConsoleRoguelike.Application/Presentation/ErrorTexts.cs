using System.Net.Sockets;
using ConsoleRoguelike.Demo.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Gathering;
using ConsoleRoguelike.Multiplayer.Messages;
using ConsoleRoguelike.Multiplayer.Saves;
using ConsoleRoguelike.Networking.Connections;

namespace ConsoleRoguelike.Application.Presentation;

/// <summary>
/// What the player reads when something can't be done: the rules, the server, the saves and the connections only tell which problem it is.
/// </summary>
public static class ErrorTexts
{
    public static string Get(ActionResult result)
    {
        if (result is ResourceAlreadyFullResult full)
            return GameTexts.Instance.Get("log-action-resource-full", ("resource", GameIdentities.Instance.CharacterResourceIdentityProvider.Get(full.Resource).Name));
        if (result is PartyMemberOutsideTentResult tent)
            return GameTexts.Instance.Get("log-rest-outside-tent", ("character", tent.Character.Name));
        if (result is PartyMemberOutsideInnResult outside)
            return GameTexts.Instance.Get("log-rest-outside", ("character", outside.Character.Name));
        if (result is PartyMemberCannotPayRestResult cannotPay)
            return GameTexts.Instance.Get("log-rest-cannot-pay", ("character", cannotPay.Character.Name));

        return GameTexts.Instance.Get(result switch
        {
            CraftingSourceNotFoundResult => "log-action-source-not-found",
            InsufficientGoldResult => "log-action-insufficient-gold",
            InvalidMovementResult => "log-action-invalid-movement",
            InvalidTargetResult => "log-action-invalid-target",
            GatheringToolRequiredResult { Activity: GatheringActivity.Mining } => "log-gather-needs-pickaxe",
            GatheringToolRequiredResult { Activity: GatheringActivity.Fishing } => "log-gather-needs-rod",
            GatheringToolRequiredResult { Activity: GatheringActivity.Woodcutting } => "log-gather-needs-axe",
            ItemContainerNotFoundResult or ItemNotFoundResult => "log-action-item-not-found",
            NoItemEquippedResult => "log-action-nothing-equipped",
            NoRangedWeaponResult => "log-action-no-ranged-weapon",
            ReloadRequiredResult => "log-crossbow-reload-required",
            NotEnoughAmmoResult => "log-action-not-enough-ammo",
            NotEnoughConditionResult => "log-action-not-enough-condition",
            NotEnoughResourcesResult => "log-action-not-enough-resources",
            NotEnoughSkillResult => "log-action-not-enough-skill",
            AbilityOnCooldownResult => "log-ability-cooldown",
            SwordRequiredResult => "log-ability-sword-required",
            OutOfLineOfSightResult => "log-action-out-of-sight",
            OutOfRangeResult => "log-action-out-of-range",
            RecipeAlreadyKnownResult => "log-action-recipe-known",
            InvalidRestDurationResult => "log-rest-invalid-duration",
            ShopClosedResult => "log-shop-closed",
            UnableToEquipItemResult => "log-action-unable-to-equip",
            _ => "log-action-invalid"
        });
    }

    public static string Get(CharacterChoiceError error)
    {
        return GameTexts.Instance.Get(error switch
        {
            CharacterChoiceError.PlayersNotReady => "error-choice-players-not-ready",
            CharacterChoiceError.NotANewWorld => "error-choice-not-a-new-world",
            CharacterChoiceError.InvalidCharacter => "error-choice-invalid-character",
            CharacterChoiceError.NotASavedGame => "error-choice-not-a-saved-game",
            CharacterChoiceError.CharacterUnavailable => "error-choice-character-unavailable",
            CharacterChoiceError.WorldNotCreated => "error-choice-world-not-created",
            CharacterChoiceError.NoLivingCharacter => "error-choice-no-living-character",
            _ => throw new ArgumentException($"The character choice error {error} has no text")
        });
    }

    public static string Get(SaveGameError error)
    {
        if (error is SaveGameError.NameTooLong)
            return GameTexts.Instance.Get("error-save-name-too-long", ("max", SaveGameFolder.MaxNameLength));

        return GameTexts.Instance.Get(error switch
        {
            SaveGameError.NameMissing => "error-save-name-missing",
            SaveGameError.NameWithInvalidCharacters => "error-save-name-characters",
            SaveGameError.NameReserved => "error-save-name-reserved",
            SaveGameError.NameInUse => "error-save-name-in-use",
            SaveGameError.NotWritable => "error-save-not-writable",
            SaveGameError.NotReadable => "error-save-not-readable",
            SaveGameError.NotFound => "error-save-not-found",
            SaveGameError.AnotherVersion => "error-save-another-version",
            SaveGameError.WorldNotRestorable => "error-save-world-not-restorable",
            SaveGameError.NotTheHost => "error-save-not-the-host",
            SaveGameError.NoGame => "error-save-no-game",
            _ => throw new ArgumentException($"The save error {error} has no text")
        });
    }

    public static string Get(ConnectionClosure closure)
    {
        return GameTexts.Instance.Get(closure.Reason switch
        {
            CloseReason.ClosedByPeer => GetDisconnectKey(closure.Detail),
            CloseReason.ConnectionLost => "error-connection-lost",
            CloseReason.TimedOut => "error-connection-timed-out",
            CloseReason.ProtocolError => "error-connection-protocol",
            _ => "error-connection-closed"
        });
    }

    private static string GetDisconnectKey(string reason)
    {
        return reason switch
        {
            DisconnectReasons.HostLeft => "error-disconnect-host-left",
            DisconnectReasons.ServerStopped or DisconnectReasons.ServerShuttingDown => "error-disconnect-server-stopped",
            DisconnectReasons.PlaceTaken => "error-disconnect-place-taken",
            DisconnectReasons.AlreadyPlaying => "error-disconnect-already-playing",
            DisconnectReasons.NotInSavedGame => "error-disconnect-not-in-saved-game",
            _ => "error-connection-closed"
        };
    }

    /// <summary>
    /// Why a port can't be listened on.
    /// </summary>
    public static string Get(SocketError error)
    {
        return GameTexts.Instance.Get(error switch
        {
            SocketError.AddressAlreadyInUse => "error-port-in-use",
            SocketError.AccessDenied => "error-port-denied",
            _ => "error-port-unavailable"
        });
    }
}
