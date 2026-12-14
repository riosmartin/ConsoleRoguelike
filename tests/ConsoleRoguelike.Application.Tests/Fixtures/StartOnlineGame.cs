using ConsoleRoguelike.Application.Sessions;
using ConsoleRoguelike.GameRules.Characters.Creation;

namespace ConsoleRoguelike.Application.Tests.Fixtures;

public static class StartOnlineGame
{
    public static async Task PlayAsync(OnlineGame game, CharacterBuild build = null)
    {
        void Poll() => game.Client.Update(new EventBag());

        Polling.Until(() => game.Client.Lobby is not null, Poll, "the lobby");
        if (game.Client.Lobby.CatalogSeed is { } seed)
        {
            build ??= new CharacterBuild(game.PlayerName, new(), new(), new());
            Assert.True(await game.Client.SubmitCharacterAsync(1, seed, build));
            Polling.Until(() => game.Client.CharacterChoice?.RequestId == 1, Poll, "character validation");
            Assert.Null(game.Client.CharacterChoice.Error);
        }
        Assert.True(await game.Client.StartGameAsync());
        Polling.Until(() => game.Client.World is not null, Poll, "the world");
    }
}
