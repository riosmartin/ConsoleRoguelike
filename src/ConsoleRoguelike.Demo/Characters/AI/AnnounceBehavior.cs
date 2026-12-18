using ConsoleRoguelike.Demo.Characters.Actions;
using ConsoleRoguelike.Demo.Characters.Announcements;
using ConsoleRoguelike.Demo.Worlds;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Worlds;
using ConsoleRoguelike.Shared;

namespace ConsoleRoguelike.Demo.Characters.AI;

/// <summary>
/// The town crier's remarks, from its post and only while someone can hear them. They are sparse, never the same one twice
/// in a row, and never about someone who died. It keeps no state: the crier remembers its last one.
/// </summary>
public class AnnounceBehavior : AIBehavior
{
    public const int HearingDistance = 12;
    public const int MinWait = 100;
    public const int Chance = 10;

    private static readonly IReadOnlyDictionary<CrierAnnouncement, Type> _subjects = new Dictionary<CrierAnnouncement, Type>
    {
        { CrierAnnouncement.HammeringAtDawn, typeof(Blacksmith) },
        { CrierAnnouncement.TastingPotions, typeof(Alchemist) },
        { CrierAnnouncement.SmokeAtTheEmporium, typeof(MagicMerchant) },
        { CrierAnnouncement.FreshVegetables, typeof(FoodVendor) },
        { CrierAnnouncement.RingsFreeOfCurses, typeof(Jeweller) },
        { CrierAnnouncement.StewAndBeer, typeof(Innkeeper) },
        { CrierAnnouncement.CountedCoins, typeof(Banker) },
        { CrierAnnouncement.BobsSupplies, typeof(GeneralTrader) },
    };

    private readonly Random _random;

    public AnnounceBehavior(Random random)
    {
        _random = random ?? throw new ArgumentNullException(nameof(random));
    }

    public CharacterAction GetAction(Character performer, World world)
    {
        if (performer is not TownCrier crier)
            return null;

        Point position = world.CurrentMap.GetInhabitantPosition(crier);
        if (position != crier.Post)
            return null;
        if (crier.LastAnnouncementRound is int lastRound && world.CurrentRound - lastRound < MinWait)
            return null;

        List<PlayerCharacter> players = world.GetLivingPlayers();
        if (players.Any(x => Lindernix.IsWanted(x, world)))
            return null;

        List<PlayerCharacter> listeners = players.Where(x => position.Distance(world.CurrentMap.GetInhabitantPosition(x)) <= HearingDistance).ToList();
        if (!listeners.Any() || _random.Next(100) >= Chance)
            return null;

        HashSet<Type> alive = world.CurrentMap.Inhabitants.Values.Select(x => x.Object.GetType()).ToHashSet();
        List<CrierAnnouncement> announcements = Enum.GetValues<CrierAnnouncement>()
                                                    .Where(x => x != crier.LastAnnouncement && (!_subjects.TryGetValue(x, out Type subject) || alive.Contains(subject)))
                                                    .ToList();

        return new AnnounceAction(announcements[_random.Next(announcements.Count)], listeners);
    }

    public void OnPlayerLeftMap()
    {

    }
}
