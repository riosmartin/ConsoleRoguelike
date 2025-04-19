using ConsoleRoguelike.GameRules.Characters;

namespace ConsoleRoguelike.GameRules;

public class TurnQueue
{
    public readonly List<Character> Characters;
    public int CurrentIndex { get; private set; }
    public TurnQueue(List<Character> characters, int currentIndex)
    {
        Characters = new List<Character>();
        Characters.AddRange(characters);
        CurrentIndex = currentIndex;
    }

    public Character Current => Characters[CurrentIndex];
    public void Advance()
    {
        CurrentIndex = (CurrentIndex + 1) % Characters.Count;
    }

    public void AddCharacter(Character character)
    {
        Characters.Add(character);
    }

    public void RemoveCharacter(Character character)
    {
        if (Characters.FindIndex(x => x.Id == character.Id) < CurrentIndex)
        {
            CurrentIndex--;
        }
        Characters.Remove(character);
    }
}