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
    /// Whether the current character was removed and the next <see cref="Advance"/> gives the turn to its follower.
    /// </summary>
    public bool CurrentCharacterRemoved => _currentCharacterRemoved;

    /// <summary>
    /// Sets the queue as it was captured.
    /// </summary>
    public void Restore(List<Character> characters, int currentIndex, bool currentCharacterRemoved)
    {
        Characters.Clear();
        Characters.AddRange(characters);
        CurrentIndex = currentIndex;
        _currentCharacterRemoved = currentCharacterRemoved;
    }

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

    /// <summary>
    /// Rotates the queue until the first player is at its front, keeping everyone's cyclic order. Only for the start of a round:
    /// the current index doesn't change. The players have to be contiguous, as they are in a game.
    /// </summary>
    public void MovePlayersFirst()
    {
        int firstPlayerIndex = Characters.FindIndex(x => x is PlayerCharacter);
        if (firstPlayerIndex <= 0)
            return;

        List<Character> charactersBefore = Characters.GetRange(0, firstPlayerIndex);
        Characters.RemoveRange(0, firstPlayerIndex);
        Characters.AddRange(charactersBefore);
    }

    /// <summary>
    /// Gives the turn to the front of the queue, as a new round does.
    /// </summary>
    public void StartRound()
    {
        CurrentIndex = 0;
        _currentCharacterRemoved = false;
    }

    public void AddCharacter(Character character)
    {
        Characters.Add(character);
    }

    /// <summary>
    /// Inserts a character right after another one, so it plays next after it. The current character doesn't change.
    /// </summary>
    public void InsertCharacterAfter(Character character, Character previousCharacter)
    {
        int previousIndex = Characters.FindIndex(x => x.Id == previousCharacter.Id);
        if (previousIndex < 0)
            throw new ArgumentException($"Character {previousCharacter.Name} is not in the turn queue", nameof(previousCharacter));

        int index = previousIndex + 1;
        Characters.Insert(index, character);

        //Characters before the current one move it forward. If the current character was removed, its follower
        //already holds CurrentIndex, and a character inserted there must play before it, so the index doesn't change.
        if (index < CurrentIndex || (index == CurrentIndex && !_currentCharacterRemoved))
            CurrentIndex++;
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