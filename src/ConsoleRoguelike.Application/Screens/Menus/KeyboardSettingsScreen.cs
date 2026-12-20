using ConsoleRoguelike.Application.Screens.Lists;
using ConsoleRoguelike.Application.Screens.Main;
using ConsoleRoguelike.Application.Screens.Lists.Details;
using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.Application.Shared;
using ConsoleRoguelike.Application.Utils;
using SadConsole.Input;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Worlds;
using SadConsole.UI;

namespace ConsoleRoguelike.Application.Screens.Menus;

public class KeyboardSettingsScreen : MarginContainer, TopLevelScreen
{
    private readonly ListScreen<Binding, Binding> _list;
    private readonly ListDetailsScreen<Binding, Binding> _details;
    public event Action OnCloseSignal;

    public KeyboardSettingsScreen(PlayerCharacter hero, World world, bool isHost) : base("", new ScreenSurface(RootScreen.ScreenSize.X - 4, RootScreen.ScreenSize.Y - 2))
    {
        _list = new ListScreen<Binding, Binding>(GameTexts.Instance.Get("menu-keyboard-settings"), 98, 41,
            new List<ListColumn<Binding, Binding>> { new BindingColumn() }, new ListOptions(false));
        _details = new ListDetailsScreen<Binding, Binding>(49, 41,
            new List<ElementDetailsWriter<Binding>> { new BindingDetails() }, null, null, null, hero, world);
        _details.Position = new Point(_list.Width + 1, 0);
        _list.OnSelectedRowsUpdated += (parents, _) =>
        {
            if (parents.Count == 1)
                _details.PrintParent(parents[0]);
            else
                _details.PrintNullSelection();
        };
        ContainedScreen.Children.Add(_list);
        ContainedScreen.Children.Add(_details);
        var bindings = GameplayKeyBindings.All.ToList();
        if (isHost)
            bindings.AddRange(new[] { GameplayKeyBindings.AcceptJoin, GameplayKeyBindings.RejectJoin, GameplayKeyBindings.BanJoin });
        _list.SetData(bindings.Select(x => new Binding(x)).ToList());
        _list.SelectRow(0);
        _list.RefreshSelection();
    }

    public override bool ProcessKeyboard(Keyboard keyboard)
    {
        if (keyboard.IsKeyPressed(Keys.Escape))
        {
            OnCloseSignal?.Invoke();
            return true;
        }
        return _list.ProcessNavigation(keyboard);
    }

    private record Binding(GameplayKeyBinding KeyBinding) : Parent<Binding>
    {
        public List<Binding> Children => new();
        public string Name => GameTexts.Instance.Get(KeyBinding.NameKey);
        public string Key => KeyBinding.KeyLabel;
    }

    private class BindingColumn : ListColumn<Binding, Binding>
    {
        public int Width => 97;
        public ColoredString GetHeader() => new ColoredString(GameTexts.Instance.Get("ui-key-action"));
        public ColoredString GetParentContent(Binding parent) => new ColoredString($"{parent.Name} [{parent.Key}]");
        public ColoredString GetChildContent(Binding child) => GetParentContent(child);
    }

    private class BindingDetails : ElementDetailsWriter<Binding>
    {
        public void Write(Binding binding, DetailsWriterContext context, ref int row, ControlHost controls, ScreenSurface screenSurface)
        {
            ListDetailsWriterUtils.CreateDefaultLabel(binding.Name, new Point(1, row++), Color.White, controls);
            ListDetailsWriterUtils.CreateDefaultLabel(GameTexts.Instance.Get("ui-key-binding", ("key", binding.Key)), new Point(1, row++), Color.Yellow, controls);
            foreach (string line in GameTexts.Instance.Get(binding.KeyBinding.DescriptionKey).SplitElegantly(45))
                ListDetailsWriterUtils.CreateDefaultLabel(line, new Point(1, row++), Color.White, controls);
        }
    }
}
