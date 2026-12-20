using ConsoleRoguelike.Application.Localization;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Abilities;
using ConsoleRoguelike.GameRules.Characters.Buffs;
using ConsoleRoguelike.GameRules.Worlds;
using SadConsole.Input;

namespace ConsoleRoguelike.Application.Screens.Skills;

public class AbilityBindings
{
    private readonly World _world;
    private readonly PlayerCharacter _hero;
    private readonly GameSettings _settings;
    private readonly string[] _slots;
    private readonly Dictionary<string, CharacterAbility> _abilities;
    private readonly HashSet<Keys> _heldKeys = new();

    public AbilityBindings(World world, PlayerCharacter hero, GameSettings settings)
    {
        _world = world;
        _hero = hero;
        _settings = settings;
        _slots = settings.GetAbilityBindings(hero.Id);
        _abilities = world.Properties.CharacterAbilities.GetAllAbilities().ToDictionary(x => x.GetType().FullName);
    }

    public CharacterAbility Get(int slot) => _slots[slot] is string name ? _abilities.GetValueOrDefault(name) : null;

    public int GetSlot(CharacterAbility ability) => Array.IndexOf(_slots, ability.GetType().FullName);

    public void Bind(int slot, CharacterAbility ability)
    {
        if (ability is not ActiveAbility || !_hero.HasEnoughSkill(ability))
            return;
        int previous = GetSlot(ability);
        if (previous == slot)
            return;
        if (previous >= 0)
            _slots[previous] = null;
        _slots[slot] = ability.GetType().FullName;
        _settings.SetAbilityBindings(_hero.Id, _slots);
    }

    public void Clear(CharacterAbility ability)
    {
        int slot = GetSlot(ability);
        if (slot < 0)
            return;
        _slots[slot] = null;
        _settings.SetAbilityBindings(_hero.Id, _slots);
    }

    public bool CanActivate(CharacterAbility ability) => ability is ActiveAbility active &&
        _world.CurrentMap.InhabitantExists(_hero) &&
        (_hero.HasEnoughSkill(ability) || ability is StealthToggleAbility && _hero.HasBuff(typeof(StealthBuff))) &&
        _hero.HasEnoughResources(active.AbilityCosts) && _hero.GetAbilityCooldown(ability, _world.CurrentRound) == 0;

    public int PressedSlot(Keyboard keyboard)
    {
        _heldKeys.IntersectWith(keyboard.KeysDown.Select(x => x.Key));
        int slot = -1;
        for (int i = 0; i < 9; i++)
        {
            Keys key = (Keys)((int)Main.GameplayKeyBindings.Abilities.Key + i);
            if (keyboard.IsKeyPressed(key) && _heldKeys.Add(key) && slot == -1)
                slot = i;
        }
        return slot;
    }
}
