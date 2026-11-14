/*
 * CSE 212 Lesson 6C 
 * 
 * This code will analyze the NBA basketball data and create a table showing
 * the players with the top 10 career points.
 * 
 * Note about columns:
 * - Player ID is in column 0
 * - Points is in column 8
 * 
 * Each row represents the player's stats for a single season with a single team.
 */

using Microsoft.VisualBasic.FileIO;

public class Basketball
{
    public static void Run()
    {
        var players = new Dictionary<string, int>();

        using var reader = new TextFieldParser("basketball.csv");
        reader.TextFieldType = FieldType.Delimited;
        reader.SetDelimiters(",");
        reader.ReadFields(); // ignore header row
        while (!reader.EndOfData) {
            var fields = reader.ReadFields()!;
            var playerId = fields[0];
            var points = int.Parse(fields[8]);

            // Each row is one season, so add this season's points to the player's career total
            if (players.ContainsKey(playerId))
                players[playerId] += points;
            else
                players[playerId] = points;
        }

        // Sort the players by career points (highest first) and keep the first 10
        var topPlayers = players
            .OrderByDescending(player => player.Value)
            .Take(10)
            .Select(player => player.Key)
            .ToArray();

        Console.WriteLine("Top 10 career points:");
        foreach (var playerId in topPlayers) {
            Console.WriteLine($"{playerId}: {players[playerId]}");
        }
    }
}