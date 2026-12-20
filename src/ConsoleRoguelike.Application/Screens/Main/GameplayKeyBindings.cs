using SadConsole.Input;

namespace ConsoleRoguelike.Application.Screens.Main;

public record GameplayKeyBinding(Keys Key, string KeyLabel, string NameKey, string DescriptionKey);

public static class GameplayKeyBindings
{
    public static readonly GameplayKeyBinding North = new(Keys.W, "W", "key-action-north", "key-action-north.description");
    public static readonly GameplayKeyBinding South = new(Keys.S, "S", "key-action-south", "key-action-south.description");
    public static readonly GameplayKeyBinding West = new(Keys.A, "A", "key-action-west", "key-action-west.description");
    public static readonly GameplayKeyBinding East = new(Keys.D, "D", "key-action-east", "key-action-east.description");
    public static readonly GameplayKeyBinding Pass = new(Keys.Space, "Space", "key-action-pass", "key-action-pass.description");
    public static readonly GameplayKeyBinding Inventory = new(Keys.I, "I", "key-action-inventory", "key-action-inventory.description");
    public static readonly GameplayKeyBinding Pickup = new(Keys.G, "G", "key-action-pickup", "key-action-pickup.description");
    public static readonly GameplayKeyBinding Skills = new(Keys.Q, "Q", "key-action-skills", "key-action-skills.description");
    public static readonly GameplayKeyBinding Craft = new(Keys.C, "C", "key-action-craft", "key-action-craft.description");
    public static readonly GameplayKeyBinding Steal = new(Keys.T, "T", "key-action-steal", "key-action-steal.description");
    public static readonly GameplayKeyBinding Attack = new(Keys.F, "F", "key-action-attack", "key-action-attack.description");
    public static readonly GameplayKeyBinding Gather = new(Keys.H, "H", "key-action-gather", "key-action-gather.description");
    public static readonly GameplayKeyBinding Look = new(Keys.LeftShift, "Shift", "key-action-look", "key-action-look.description");
    public static readonly GameplayKeyBinding ZoomIn = new(Keys.OemPlus, "+", "key-action-zoom-in", "key-action-zoom-in.description");
    public static readonly GameplayKeyBinding ZoomOut = new(Keys.OemMinus, "-", "key-action-zoom-out", "key-action-zoom-out.description");
    public static readonly GameplayKeyBinding Pause = new(Keys.Escape, "Esc", "key-action-pause", "key-action-pause.description");
    public static readonly GameplayKeyBinding Time = new(Keys.Tab, "Tab", "key-action-time", "key-action-time.description");
    public static readonly GameplayKeyBinding Slower = new(Keys.F1, "F1", "key-action-slower", "key-action-slower.description");
    public static readonly GameplayKeyBinding Faster = new(Keys.F2, "F2", "key-action-faster", "key-action-faster.description");
    public static readonly GameplayKeyBinding Abilities = new(Keys.D1, "1-9", "key-action-abilities", "key-action-abilities.description");
    public static readonly GameplayKeyBinding LogUp = new(Keys.PageUp, "Page Up", "key-action-log-up", "key-action-log-up.description");
    public static readonly GameplayKeyBinding LogDown = new(Keys.PageDown, "Page Down", "key-action-log-down", "key-action-log-down.description");
    public static readonly GameplayKeyBinding LogEnd = new(Keys.End, "End", "key-action-log-end", "key-action-log-end.description");

    public static readonly GameplayKeyBinding AcceptJoin = new(Keys.F1, "F1", "key-action-join-accept", "key-action-join-accept.description");
    public static readonly GameplayKeyBinding RejectJoin = new(Keys.F2, "F2", "key-action-join-reject", "key-action-join-reject.description");
    public static readonly GameplayKeyBinding BanJoin = new(Keys.F3, "F3", "key-action-join-ban", "key-action-join-ban.description");

    public static IReadOnlyList<GameplayKeyBinding> All { get; } = new[]
    {
        North, South, West, East, Pass, Inventory, Pickup, Skills, Craft, Steal, Attack, Gather, Look, ZoomIn, ZoomOut, Pause, Time, Slower, Faster, Abilities, LogUp, LogDown, LogEnd
    };
}
