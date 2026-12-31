using System.Text.Json;

namespace LighthouseHome.Tests;

/// <summary>The game's tables, as Data Dump wrote them from the unmodded game.</summary>
internal static class Dump
{
    public static List<JsonElement> Rows(string table) =>
        File.ReadLines(File_($"{table}.jsonl")).Where(line => line.Length > 0).Select(line => JsonDocument.Parse(line).RootElement).ToList();

    public static Dictionary<string, string> Texts(string language) =>
        JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(File_($"lang-{language}.json")))!;

    public static int Int(this JsonElement row, string field) => row.GetProperty(field).GetInt32();

    public static string Text(this JsonElement row, string field) => row.GetProperty(field).GetString() ?? "";

    public static bool Is(this JsonElement row, string field) => row.GetProperty(field).GetBoolean();

    public static List<int> Ints(this JsonElement row, string field) => row.GetProperty(field).EnumerateArray().Select(value => value.GetInt32()).ToList();

    private static string File_(string name) => Repo.Above("game-ref", "BepInEx", "data-dump", name);
}
