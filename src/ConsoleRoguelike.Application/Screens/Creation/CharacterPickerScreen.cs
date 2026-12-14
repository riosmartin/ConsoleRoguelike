using ConsoleRoguelike.Application.Screens.Menus;
using ConsoleRoguelike.Multiplayer.Messages;
using SadConsole.Input;
using SadConsole.UI.Controls;

namespace ConsoleRoguelike.Application.Screens.Creation;

internal class CharacterPickerScreen : BaseMenuScreen
{
    private readonly List<SavedCharacter> _party;
    private readonly List<ButtonBox> _choices = new();
    private readonly int _playerId;
    private int _focused;

    public event Action<Guid> Selected;
    public event Action Closed;

    public CharacterPickerScreen(LobbyState lobby, int playerId) : base(GameTexts.Instance.Get("creation-picker-title"))
    {
        _party = lobby.SavedParty;
        _playerId = playerId;
        for (int index = 0; index < _party.Count; index++)
        {
            int choice = index;
            ButtonBox button = new ButtonBox(76, 3) { Position = new Point(CenterX - 38, 4 + 4 * index) };
            button.Click += (_, _) => Select(choice);
            _controls.Add(button);
            _choices.Add(button);
        }
        _choices.Add(AddButton(GameTexts.Instance.Get("menu-back"), 36, () => Closed?.Invoke()));
        Guid? active = lobby.Players.FirstOrDefault(x => x.PlayerId == playerId)?.CharacterId;
        _focused = Math.Max(0, _party.FindIndex(x => x.Id == active));
        _controls.FocusedControl = _choices[_focused];
        Refresh(lobby);
    }

    public void Refresh(LobbyState lobby)
    {
        for (int index = 0; index < _party.Count; index++)
        {
            SavedCharacter character = _party[index];
            LobbyPlayer player = lobby.Players.FirstOrDefault(x => x.CharacterId == character.Id);
            string claim = player is null ? GameTexts.Instance.Get("creation-picker-available")
                : player.PlayerId == _playerId ? GameTexts.Instance.Get("creation-picker-yours")
                : GameTexts.Instance.Get("creation-picker-taken", ("player", player.Name));
            _choices[index].Text = $"{(character.IsDead ? GameTexts.Instance.Get("creation-picker-dead", ("character", character.Name)) : character.Name)}   {claim}";
        }
    }

    private void Select(int index)
    {
        _focused = index;
        Selected?.Invoke(_party[index].Id);
    }

    public override bool ProcessKeyboard(Keyboard keyboard)
    {
        if (keyboard.IsKeyPressed(Keys.Escape))
            Closed?.Invoke();
        else if (keyboard.IsKeyPressed(Keys.Enter))
        {
            if (_focused < _party.Count)
                Select(_focused);
            else
                Closed?.Invoke();
        }
        else if (keyboard.IsKeyPressed(Keys.Up) || keyboard.IsKeyPressed(Keys.Down) || keyboard.IsKeyPressed(Keys.Tab))
        {
            bool backwards = keyboard.IsKeyPressed(Keys.Up) || keyboard.IsKeyPressed(Keys.Tab) &&
                             (keyboard.IsKeyDown(Keys.LeftShift) || keyboard.IsKeyDown(Keys.RightShift));
            _focused = (_focused + (backwards ? -1 : 1) + _choices.Count) % _choices.Count;
            _controls.FocusedControl = _choices[_focused];
        }
        else
            return false;
        return true;
    }
}
