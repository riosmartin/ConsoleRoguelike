using ConsoleRoguelike.GameRules.Characters;

namespace ConsoleRoguelike.GameRules;

public class TurnQueue
{
    public readonly List<Character> Characters;
    public int CurrentIndex { get; private set; }

    //Set when the current character is removed: its follower then takes its index,
    //so the next Advance must not move forward again or that follower would lose its turn.
    private bool _currentCharacterRemoved;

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
        _currentCharacterRemoved = false;
    }

    public Character Current => Characters[CurrentIndex];

    /// <summary>
    /// Moves the turn to the next character.
    /// </summary>
    /// <returns>True when the queue wrapped around and a new round starts.</returns>
    public bool Advance()
    {
        if (_currentCharacterRemoved)
        {
            _currentCharacterRemoved = false;
            if (CurrentIndex < Characters.Count)
                return false;

            CurrentIndex = 0;
            return true;
        }

        CurrentIndex = (CurrentIndex + 1) % Characters.Count;
        return CurrentIndex == 0;
    }

    public void AddCharacter(Character character)
    {
        Characters.Add(character);
    }

    public void RemoveCharacter(Character character)
    {
        int index = Characters.FindIndex(x => x.Id == character.Id);
        if (index < 0)
            return;

        if (index < CurrentIndex)
            CurrentIndex--;
        else if (index == CurrentIndex)
            _currentCharacterRemoved = true;

        Characters.RemoveAt(index);
    }
}