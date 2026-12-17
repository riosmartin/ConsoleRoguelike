- All changes introduced should follow the existing code conventions, patterns and architecture. The produced code should resemble the existing ones' structure.
Most entities have an associated "identity" which works as their presentation data. When updating or adding entities those should be updated too, like for tiles, the corresponding glyph index and its color.
- Texts shown to the player are never written in the code or in the identities: they go in the files of every language, in 'src/ConsoleRoguelike.Application/Files/Localization', following 'docs/Localization/Guide.md'. The Spanish texts use the words in 'docs/Localization/Glossary.md'.
- The available glyphs are located in 'C:\Programacion\ConsoleRoguelike\src\ConsoleRoguelike.Application\bin\Debug\net6.0\Fonts\DefaultFont.png'.
- There's an existing 'launch.json' file for running the game if needed.
- All documentation should be placed under the 'docs' folder. You can create subfolders inside for organizing different documentation topics if needed.
- There's an 'Architecture.md' doc inside the 'docs' folder with a general explanation of the existing systems.
- Never perform git operations that change the repository, like committing, staging, stashing, resetting, restoring or switching branches. Only use git for checking files if needed (status, diff, log...). The user handles the repository work.
- When listing any elements (Like questions) preface them with a number so I can reference that number for answering them.
- The game is meant to be played with friends, so don't worry about behavior under modified clients: don't add validations or tests for actions that only a modified client could send, and don't report them as problems. What can happen with unmodified clients still matters, like out of date screens or other players acting in between.

## Testing modes

There are three ways of checking a change. Run the game with the **window hidden** by default. Use the **full window** only for features whose visual output has to be validated.

| Mode | What it is | When to use it |
|---|---|---|
| Headless | The automated tests ('dotnet test src/ConsoleRoguelike.sln'). The UI tests use a fake host: no window, no graphics and simulated input. 'Program.cs' and code using 'Game.Instance' don't run. | Always, for every change. See 'docs/Testing.md'. |
| Hidden window | The real game, from 'Program.cs', with real rendering, but its window is never shown. | Every time the game has to be run, except for the case below. |
| Full window | The real game in a visible window, e.g. with 'launch.json'. | Only when the feature requires its visual output to be validated. |

How to run the game with the window hidden:
- Use a temporary console app outside the repository that references the built game DLLs and the same package versions, with a copy of the 'Fonts' folder in its output. Don't change the game's code for this.
- Before starting the game, use reflection to replace the static field 'Show' of MonoGame's internal type 'Sdl+Window' with a delegate that does nothing. MonoGame creates its window hidden and only shows it through that field.
- Start the game by invoking the entry point of the 'ConsoleRoguelike.Application' assembly, and drive it from the 'Game.Instance.FrameRender' event. 'Game.Instance.Screen' is the 'RootScreen'.
- To press keys, pass your own list of keys to MonoGame's internal 'Keyboard.SetKeys' once the game is running, then add and remove keys from it. Leave a few frames between pressing and releasing.
- Screenshots also work in this mode: save 'SadConsole.Host.Global.RenderOutput' with 'SaveAsPng'.
- Always end the process from the app, with a timeout in case something fails, because there is no window to close.
- This relies on internals of MonoGame 3.8.1, so it may need changes if the package is updated. If it stops working, say so instead of opening a visible window.
- When running tests, only run the involved tests, don't perform full-suite runs as I'll take care of that.
- Prefer using short timeouts (2 minute max) when required to avoid spending too much time waiting. If you repeteadly hit a timeout many times, just report it and I'll look into it.
- Don't perform any regression tests with a clean tree, I'll run that myself, just implement what the plan describes and ensure it works on the current version. 
- Avoid performing multiple runs of the game for verification or for flakiness avoidance. Execute at max 5 runs for this purpose, only if it's really needed.