namespace Game.Core;

public enum ObstacleKind { Rickshaw, FruitCart, Banner, Cow }
public readonly record struct SugarCube(int X, double Position);

public sealed class Obstacle
{
    public ObstacleKind Kind { get; internal set; }
    public int X { get; internal set; }
    public double Position { get; internal set; }
    public bool WasHit { get; internal set; }

    public bool Blocks(int x, PlayerAction action) => X == x && Kind switch
    {
        ObstacleKind.FruitCart => action != PlayerAction.Jumping,
        ObstacleKind.Banner => action != PlayerAction.Sliding,
        _ => true
    };
}

public sealed class TrackSpawner
{
    private const double Acceleration = 0.2;
    public const double MaxSpeed = 18;
    public const int LookAhead = 64;
    private const int Behind = 4;
    private const int MinGap = 28;
    // At most two obstacles per row, including the row passing behind the runner.
    public const int PoolSize = 2 * (1 + (LookAhead + Behind) / MinGap);

    private readonly Random _random;
    private readonly Obstacle[] _pool = new Obstacle[PoolSize];
    private readonly SugarCube[] _cubes = new SugarCube[PoolSize / 2];
    private int _cubeCount;
    private int _count;
    private int _clearLane;
    private double _nextRow = 22;

    public double Speed { get; private set; } = 8;
    public double Distance { get; private set; }
    public ReadOnlySpan<Obstacle> Obstacles => _pool.AsSpan(0, _count);
    public ReadOnlySpan<SugarCube> Cubes => _cubes.AsSpan(0, _cubeCount);
    public int CollectedThisStep { get; private set; }
    public bool HitThisStep { get; private set; }

    public TrackSpawner(int? seed = null)
    {
        _random = seed.HasValue ? new Random(seed.Value) : new Random();
        for (int i = 0; i < _pool.Length; i++)
            _pool[i] = new Obstacle();

        FillTrack();
    }

    public void Update(TimeSpan elapsed, PlayerController player)
    {
        double previous = Distance;
        double seconds = elapsed.TotalSeconds;
        double accelerating = Math.Min(seconds, (MaxSpeed - Speed) / Acceleration);
        double endSpeed = Math.Min(MaxSpeed, Speed + Acceleration * seconds);
        Distance += (Speed + endSpeed) * 0.5 * accelerating + endSpeed * (seconds - accelerating);
        Speed = endSpeed;

        CollectedThisStep = 0;
        while (_cubeCount > 0 && _cubes[0].Position <= Distance)
        {
            if (_cubes[0].X == player.X)
                CollectedThisStep++;
            Array.Copy(_cubes, 1, _cubes, 0, --_cubeCount);
        }

        HitThisStep = false;
        foreach (var obstacle in Obstacles)
        {
            if (previous < obstacle.Position && obstacle.Position <= Distance)
            {
                obstacle.WasHit = obstacle.Blocks(player.X, player.Action);
                HitThisStep |= obstacle.WasHit;
            }
        }

        // Keep the active prefix ordered by distance and reuse expired objects at the tail.
        while (_count > 0 && _pool[0].Position < Distance - Behind)
        {
            var expired = _pool[0];
            Array.Copy(_pool, 1, _pool, 0, _pool.Length - 1);
            _pool[^1] = expired;
            _count--;
        }

        FillTrack();
    }

    private void FillTrack()
    {
        while (_nextRow <= Distance + LookAhead)
        {
            // Reserve an empty lane at most one step from the previous safe lane.
            // Even at top speed the player gets at least 28 / 18 seconds between rows.
            _clearLane = Math.Clamp(_clearLane + 2 * _random.Next(-1, 2), -2, 2);
            int first = _clearLane == -2 ? 0 : -2;
            int second = _clearLane == 2 ? 0 : 2;
            if (_random.Next(2) == 0)
                (first, second) = (second, first);

            if (_nextRow >= Distance - Behind)
            {
                if (_nextRow > Distance)
                    _cubes[_cubeCount++] = new SugarCube(_clearLane, _nextRow);
                Spawn(first);
                if (_random.Next(2) == 0)
                    Spawn(second);
            }
            _nextRow += _random.Next(MinGap, MinGap + 8);
        }
    }

    private void Spawn(int x)
    {
        var obstacle = _pool[_count++];
        obstacle.Position = _nextRow;
        obstacle.X = x;
        obstacle.Kind = (ObstacleKind)_random.Next(4);
        obstacle.WasHit = false;
    }
}
