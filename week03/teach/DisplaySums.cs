public static class DisplaySums {
    public static void Run() {
        DisplaySumPairs([1, 2, 3, 4, 5, 6, 7, 8, 9, 10]);
        // Should show something like (order does not matter):
        // 6 4
        // 7 3
        // 8 2
        // 9 1 

        Console.WriteLine("------------");
        DisplaySumPairs([-20, -15, -10, -5, 0, 5, 10, 15, 20]);
        // Should show something like (order does not matter):
        // 10 0
        // 15 -5
        // 20 -10

        Console.WriteLine("------------");
        DisplaySumPairs([5, 11, 2, -4, 6, 8, -1]);
        // Should show something like (order does not matter):
        // 8 2
        // -1 11
    }

    /// <summary>
    /// Display pairs of numbers (no duplicates should be displayed) that sum to
    /// 10 using a set in O(n) time.  We are assuming that there are no duplicates
    /// in the list.
    /// </summary>
    /// <param name="numbers">array of integers</param>
    private static void DisplaySumPairs(int[] numbers) {
        // Keep a set of the numbers seen so far. For each number, the partner that makes
        // a sum of 10 is (10 - number). If that partner is already in the set, print the pair.
        // The number is added to the set after the check, so a number never pairs with itself
        // (for example 5 + 5). One pass with O(1) set operations makes this O(n).
        var seen = new HashSet<int>();

        foreach (var number in numbers) {
            var partner = 10 - number;

            if (seen.Contains(partner))
                Console.WriteLine($"{number} {partner}");

            seen.Add(number);
        }
    }
}