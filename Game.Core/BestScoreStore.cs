using System.Text.Json;

namespace Game.Core;

public sealed class BestScoreStore(string directory)
{
    private readonly string _path = Path.Combine(directory, "best-score.json");
    private record SaveData(int BestScore);

    public int Load()
    {
        try
        {
            var data = JsonSerializer.Deserialize<SaveData>(File.ReadAllText(_path));
            return Math.Max(0, data?.BestScore ?? 0);
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or JsonException)
        {
            return 0;
        }
    }

    public void Save(int bestScore)
    {
        try
        {
            Directory.CreateDirectory(directory);
            string temp = _path + ".tmp";
            File.WriteAllText(temp, JsonSerializer.Serialize(new SaveData(bestScore)));
            File.Move(temp, _path, overwrite: true);
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            // A read-only profile should not interrupt play. Keep the session record.
            System.Diagnostics.Debug.WriteLine(error.Message);
        }
    }
}
