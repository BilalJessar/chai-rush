namespace Game.Core;

public sealed class GameRun(int? seed = null)
{
    public PlayerController Player { get; } = new();
    public TrackSpawner Track { get; } = new(seed);
    public ScoreSystem Score { get; } = new();

    public void Update(TimeSpan elapsed, PlayerInput input)
    {
        Player.Update(elapsed, input);
        Track.Update(elapsed, Player);
        Score.Update(Track.Distance, Track.CollectedThisStep);
    }
}
