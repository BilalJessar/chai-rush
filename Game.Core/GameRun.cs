namespace Game.Core;

public sealed class GameRun(int? seed = null)
{
    public PlayerController Player { get; } = new();
    public TrackSpawner Track { get; } = new(seed);
    public ScoreSystem Score { get; } = new();
    public MeterSystem Meter { get; } = new();
    public double StridePhase { get; private set; }

    public void Update(TimeSpan elapsed, PlayerInput input)
    {
        if (Meter.Empty)
            return;

        Player.Update(elapsed, input);
        Track.Update(elapsed, Player);
        if (Player.Action == PlayerAction.Running)
        {
            // A full left/right cycle speeds up from 1.6 to 2.4 Hz with the track.
            double cyclesPerSecond = 1.6 + (Track.Speed - 8) * 0.08;
            StridePhase = (StridePhase + elapsed.TotalSeconds * cyclesPerSecond) % 1;
        }
        Score.Update(Track.Distance, Track.CollectedThisStep);
        Meter.Update(elapsed, Track.HitThisStep);
    }
}
