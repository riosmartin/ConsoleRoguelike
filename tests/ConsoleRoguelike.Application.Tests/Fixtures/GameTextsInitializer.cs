using System.Runtime.CompilerServices;
using ConsoleRoguelike.Application.Localization;

namespace ConsoleRoguelike.Application.Tests.Fixtures;

/// <summary>
/// The tests check the English texts, whatever the default language of the game is. A missing or wrong text makes the test fail.
/// </summary>
internal static class GameTextsInitializer
{
    [ModuleInitializer]
    internal static void Initialize()
    {
        GameTexts.Instance.SetLanguage("en");
        GameTexts.Instance.ThrowOnProblems = true;
    }
}
