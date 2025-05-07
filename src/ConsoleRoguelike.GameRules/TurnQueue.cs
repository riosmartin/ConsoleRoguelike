using ConsoleRoguelike.GameRules.Characters;

namespace ConsoleRoguelike.GameRules;

public class TurnQueue
{
    public readonly List<Character> Characters;
    public int CurrentIndex { get; private set; }
    public TurnQueue()
    {
        Characters = new List<Character>();
        CurrentIndex = 0;
    }

    public TurnQueue(List<Character> characters, int currentIndex)
    {
        Characters = new List<Character>();
        Characters.AddRange(characters);
        CurrentIndex = currentIndex;
    }

    public void SetCharacters(List<Character> characters)
    {
        Characters.Clear();
        Characters.AddRange(characters);
        CurrentIndex = 0;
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