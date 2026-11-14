using System.Globalization;
using System.Text.Json;

public static class SetsAndMaps
{
    /// <summary>
    /// The words parameter contains a list of two character 
    /// words (lower case, no duplicates). Using sets, find an O(n) 
    /// solution for returning all symmetric pairs of words.  
    ///
    /// For example, if words was: [am, at, ma, if, fi], we would return :
    ///
    /// ["am & ma", "if & fi"]
    ///
    /// The order of the array does not matter, nor does the order of the specific words in each string in the array.
    /// at would not be returned because ta is not in the list of words.
    ///
    /// As a special case, if the letters are the same (example: 'aa') then
    /// it would not match anything else (remember the assumption above
    /// that there were no duplicates) and therefore should not be returned.
    /// </summary>
    /// <param name="words">An array of 2-character words (lowercase, no duplicates)</param>
    public static string[] FindPairs(string[] words)
    {
        // Plan: walk through the words once. Keep a set of the words seen so far.
        // For each word, build its reverse. If the reverse is already in the set,
        // we have found a symmetric pair. Skip words like "aa" (same letter twice)
        // because they would only match themselves. Set add/lookup is O(1), so the
        // whole loop is O(n).
        // Each word is stored as a number (first letter * 65536 + second letter),
        // which hashes faster than creating a new string for every word.
        var seen = new HashSet<int>();
        var pairs = new List<string>();

        foreach (var word in words)
        {
            var key = word[0] * 65536 + word[1];
            var reverseKey = word[1] * 65536 + word[0];

            if (key != reverseKey && seen.Contains(reverseKey))
            {
                pairs.Add($"{word} & {word[1]}{word[0]}");
            }

            seen.Add(key);
        }

        return pairs.ToArray();
    }

    /// <summary>
    /// Read a census file and summarize the degrees (education)
    /// earned by those contained in the file.  The summary
    /// should be stored in a dictionary where the key is the
    /// degree earned and the value is the number of people that 
    /// have earned that degree.  The degree information is in
    /// the 4th column of the file.  There is no header row in the
    /// file.
    /// </summary>
    /// <param name="filename">The name of the file to read</param>
    /// <returns>fixed array of divisors</returns>
    public static Dictionary<string, int> SummarizeDegrees(string filename)
    {
        var degrees = new Dictionary<string, int>();
        foreach (var line in File.ReadLines(filename))
        {
            var fields = line.Split(",");
            // The degree is in the 4th column (index 3). Skip any line that is too short.
            if (fields.Length < 4)
                continue;

            var degree = fields[3];

            // First time seeing this degree: start its count at 1. Otherwise add 1.
            if (degrees.ContainsKey(degree))
                degrees[degree] += 1;
            else
                degrees[degree] = 1;
        }

        return degrees;
    }

    /// <summary>
    /// Determine if 'word1' and 'word2' are anagrams.  An anagram
    /// is when the same letters in a word are re-organized into a 
    /// new word.  A dictionary is used to solve the problem.
    /// 
    /// Examples:
    /// is_anagram("CAT","ACT") would return true
    /// is_anagram("DOG","GOOD") would return false because GOOD has 2 O's
    /// 
    /// Important Note: When determining if two words are anagrams, you
    /// should ignore any spaces.  You should also ignore cases.  For 
    /// example, 'Ab' and 'Ba' should be considered anagrams
    /// 
    /// Reminder: You can access a letter by index in a string by 
    /// using the [] notation.
    /// </summary>
    public static bool IsAnagram(string word1, string word2)
    {
        // Plan: use a dictionary that maps each letter to how many times it appears.
        // 1. Go through word1 and add 1 to the count of each letter (ignoring spaces and case).
        // 2. Go through word2 and subtract 1 from the count of each letter (ignoring spaces and case).
        //    If a letter is missing or its count is already 0, word2 has a letter that word1
        //    doesn't have enough of, so they can't be anagrams.
        // 3. If every count ends at 0, both words used exactly the same letters.
        // Each step is a single pass with O(1) dictionary operations, so this is O(n).
        var counts = new Dictionary<char, int>();

        foreach (var letter in word1)
        {
            if (letter == ' ')
                continue;

            var key = char.ToLowerInvariant(letter);
            counts[key] = counts.GetValueOrDefault(key) + 1;
        }

        foreach (var letter in word2)
        {
            if (letter == ' ')
                continue;

            var key = char.ToLowerInvariant(letter);
            if (!counts.TryGetValue(key, out var remaining) || remaining == 0)
                return false;

            counts[key] = remaining - 1;
        }

        // word1 may still have letters left over that word2 didn't use
        foreach (var remaining in counts.Values)
        {
            if (remaining != 0)
                return false;
        }

        return true;
    }

    /// <summary>
    /// This function will read JSON (Javascript Object Notation) data from the 
    /// United States Geological Service (USGS) consisting of earthquake data.
    /// The data will include all earthquakes in the current day.
    /// 
    /// JSON data is organized into a dictionary. After reading the data using
    /// the built-in HTTP client library, this function will return a list of all
    /// earthquake locations ('place' attribute) and magnitudes ('mag' attribute).
    /// Additional information about the format of the JSON data can be found 
    /// at this website:  
    /// 
    /// https://earthquake.usgs.gov/earthquakes/feed/v1.0/geojson.php
    /// 
    /// </summary>
    public static string[] EarthquakeDailySummary()
    {
        const string uri = "https://earthquake.usgs.gov/earthquakes/feed/v1.0/summary/all_day.geojson";
        using var client = new HttpClient();
        using var getRequestMessage = new HttpRequestMessage(HttpMethod.Get, uri);
        using var jsonStream = client.Send(getRequestMessage).Content.ReadAsStream();
        using var reader = new StreamReader(jsonStream);
        var json = reader.ReadToEnd();
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

        var featureCollection = JsonSerializer.Deserialize<FeatureCollection>(json, options);

        // The classes in FeatureCollection.cs describe the JSON, so each earthquake is a
        // feature with a "place" and a "mag" inside its "properties".
        var summaries = new List<string>();

        if (featureCollection?.Features == null)
            return [];

        foreach (var feature in featureCollection.Features)
        {
            var place = feature.Properties?.Place ?? "Unknown location";

            // Some earthquakes have no magnitude yet (null in the JSON)
            var mag = feature.Properties?.Mag;
            var magText = mag.HasValue ? mag.Value.ToString(CultureInfo.InvariantCulture) : "N/A";

            summaries.Add($"{place} - Mag {magText}");
        }

        return summaries.ToArray();
    }
}