using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Buffs;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.Shared;

namespace ConsoleRoguelike.GameRules.Worlds;

public partial class World
{
    private IEnumerable<Character> AllCharacters() =>
        Players.Cast<Character>().Concat(GetMaps().SelectMany(map => map.Inhabitants.Values)
            .Select(x => x.Object).OfType<Character>()).DistinctBy(x => x.Id);

    private int NextBuffExpiryRound() => AllCharacters().SelectMany(x => x.Buffs)
        .Where(x => x.ExpiresAtRound > CurrentRound).Select(x => x.ExpiresAtRound.Value).DefaultIfEmpty(int.MaxValue).Min();

    private void ExpireBuffs(EventBag events)
    {
        foreach (Character character in AllCharacters())
        {
            List<Buff> expired = character.Buffs.Where(x => x.ExpiresAtRound <= CurrentRound).ToList();
            foreach (Buff buff in expired)
                character.RemoveBuff(buff, events);
            if (expired.Count > 0)
                foreach (TileMap map in GetMaps().Where(x => x != CurrentMap && x.InhabitantExists(character)))
                    events.AffectedMaps.Add(map);
        }
    }

    public bool IsAwareOf(Character observer, Character target)
    {
        if (observer == target || observer is PlayerCharacter && target is PlayerCharacter)
            return true;
        return target.GetBuff<StealthBuff>() is not { } stealth || stealth.DetectedBy.Contains(observer.Id);
    }

    public bool IsVisibleToPartyOrObserver(Character observer, Character target)
        => IsAwareOf(observer, target) || observer is PlayerCharacter && GetLivingPlayers().Any(x => IsAwareOf(x, target) &&
            CanSee(x, CurrentMap.GetInhabitantPosition(target)));

    public TileInhabitant GetKnownInhabitantAt(Point position)
    {
        TileInhabitant inhabitant = CurrentMap.GetKnownInhabitantAt(position);
        return inhabitant is Character target && !IsVisibleToParty(target) ? null : inhabitant;
    }

    public bool IsVisibleToParty(Character target)
        => target is PlayerCharacter || GetLivingPlayers().Any(x => IsAwareOf(x, target));

    public void RevealTo(Character observer, Character target)
    {
        if (target.GetBuff<StealthBuff>() is { } stealth && !stealth.DetectedBy.Contains(observer.Id))
            stealth.DetectedBy.Add(observer.Id);
    }

    public void RefreshStealth()
    {
        var characters = CurrentMap.Inhabitants.Values.Select(x => x.Object).OfType<Character>().ToList();
        foreach (Character target in characters.Where(x => x.HasBuff(typeof(StealthBuff))))
        {
            StealthBuff stealth = target.GetBuff<StealthBuff>();
            Point position = CurrentMap.GetInhabitantPosition(target);
            foreach (Character observer in characters.Where(x => x != target && !(x is PlayerCharacter && target is PlayerCharacter)))
            {
                if (!CanSee(observer, position))
                {
                    stealth.DetectedBy.Remove(observer.Id);
                    continue;
                }
                if (stealth.DetectedBy.Contains(observer.Id) || stealth.LastRolls.GetValueOrDefault(observer.Id, -1) == CurrentRound)
                    continue;

                stealth.LastRolls[observer.Id] = CurrentRound;
                float distraction = (observer.PursuitTargetId is Guid pursued && pursued != target.Id || observer.LastAttacker != null && observer.LastAttacker != target) ? 40 : 0;
                float darkness = Lighting.At(position) == TileLighting.Darkness ? 15 : 0;
                float adjacency = PointExtensions.NeighborDirections.Contains(position - CurrentMap.GetInhabitantPosition(observer)) ? 20 : 0;
                float chance = Math.Clamp(50 + observer.GetStat(CharacterStat.StealthDetection) - target.GetStat(CharacterStat.Stealth)
                    - distraction - darkness + adjacency, 5, 95);
                if (Rng.Float(0, 100) < chance)
                    stealth.DetectedBy.Add(observer.Id);
            }
        }
    }
}