using System.Runtime.CompilerServices;
using ConsoleRoguelike.Demo.Characters;

namespace ConsoleRoguelike.Application.Tests.Fixtures;

/// <summary>
/// <see cref="ConsoleRoguelike.Application.Presentation.Identities.GameIdentities"/> resolves its type-keyed identities
/// in the Demo assembly, looking only among the assemblies that are ALREADY loaded. If any test touched
/// <c>GameIdentities.Instance</c> before the Demo assembly was loaded, its static initialization would fail for the whole
/// test run. This module initializer loads the Demo assembly before any test runs.
/// </summary>
internal static class DemoAssemblyLoader
{
    [ModuleInitializer]
    internal static void LoadDemoAssembly()
    {
        _ = typeof(Hero).Assembly;
    }
}
