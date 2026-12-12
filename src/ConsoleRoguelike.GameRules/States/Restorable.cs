using ConsoleRoguelike.GameRules.Shared;

namespace ConsoleRoguelike.GameRules.States;

/// <summary>
/// An entity whose whole state can be captured and restored later, for snapshots and save games.
/// It is created again through its public constructor, with the captured values whose names match the constructor's parameters
/// (and its id), and then <see cref="RestoreState"/> sets everything else directly, without side effects such as events,
/// leveling handlers or equipment mutators.
/// </summary>
public interface Restorable : Entity
{
    /// <summary>
    /// Writes every value needed to create the entity again and restore its state. Subclasses add their own values to their base's.
    /// </summary>
    void CaptureState(StateWriter writer);

    /// <summary>
    /// Sets the captured state on an entity created again from it. Every referenced entity already exists.
    /// </summary>
    void RestoreState(StateReader reader);
}
