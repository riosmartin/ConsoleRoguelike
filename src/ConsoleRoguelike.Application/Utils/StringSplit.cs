namespace ConsoleRoguelike.Application.Utils;

public static class StringSplit
{
    public static List<string> SplitString(string input, int maxLength)
    {
        List<string> result = new List<string>();
        string currentChunk = "";

        // Split the input string into words
        string[] words = input.Split(' ');

        foreach (var word in words)
        {
            // Check if adding the current word exceeds maxLength
            if (currentChunk.Length + word.Length + 1 <= maxLength)
            {
                // If not, add the word to the current chunk
                if (currentChunk.Length > 0)
                    currentChunk += " ";  // Add space if it's not the first word in the chunk
                currentChunk += word;
            }
            else
            {
                // If yes, push the current chunk to the result list and start a new chunk
                result.Add(currentChunk);
                currentChunk = word;  // Start the new chunk with the current word
            }
        }

        // Add the last chunk if it contains any words
        if (!string.IsNullOrEmpty(currentChunk))
        {
            result.Add(currentChunk);
        }

        return result;
    }
}