public static class UniqueLetters {
    public static void Run() {
        var test1 = "abcdefghjiklmnopqrstuvwxyz"; // Expect True because all letters unique
        Console.WriteLine(AreUniqueLetters(test1));

        var test2 = "abcdefghjiklanopqrstuvwxyz"; // Expect False because 'a' is repeated
        Console.WriteLine(AreUniqueLetters(test2));

        var test3 = "";
        Console.WriteLine(AreUniqueLetters(test3)); // Expect True because its an empty string
    }

    /// <summary>Determine if there are any duplicate letters in the text provided</summary>
    /// <param name="text">Text to check for duplicate letters</param>
    /// <returns>true if all letters are unique, otherwise false</returns>
    private static bool AreUniqueLetters(string text) {
        // Use a set of the letters seen so far. If a letter is already in the set,
        // it is a duplicate. One pass with O(1) set operations makes this O(n).
        var lettersSeen = new HashSet<char>();

        foreach (var letter in text) {
            // Add returns false if the letter was already in the set
            if (!lettersSeen.Add(letter))
                return false;
        }

        return true;
    }
}