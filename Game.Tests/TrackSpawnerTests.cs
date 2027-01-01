using Game.Core;

namespace Game.Tests;

public sealed class TrackSpawnerTests
{
    [Fact]
    public void SpeedAndDistanceIncludeThePartOfAStepAfterTheSpeedCap()
    {
        var track = new TrackSpawner(1);
        var player = new PlayerController();
        Assert.Equal(8, track.Speed);
        track.Update(TimeSpan.FromSeconds(10), player);
        Assert.Equal(10, track.Speed);
        Assert.Equal(90, track.Distance);
        track.Update(TimeSpan.FromSeconds(45), player);
        Assert.Equal(18, track.Speed);
        Assert.Equal(740, track.Distance);
    }

    [Fact]
    public void ThreeMinuteRunsKeepAnAdjacentRouteAndReuseTheSamePool()
    {
        var step = TimeSpan.FromMilliseconds(16);
        var duration = TimeSpan.FromMinutes(3);
        var player = new PlayerController();
        for (int seed = 0; seed < 32; seed++)
        {
            var track = new TrackSpawner(seed);
            var instances = new HashSet<Obstacle>();
            var kinds = new HashSet<ObstacleKind>();
            double lastRow = 0;
            int reachable = 0b010; // Start in the middle lane.
            int rows = 0;

            for (var elapsed = TimeSpan.Zero; elapsed < duration; elapsed += step)
            {
                track.Update(step, player);
                var obstacles = track.Obstacles;
                Assert.InRange(obstacles.Length, 1, TrackSpawner.PoolSize);
                for (int i = 0; i < obstacles.Length;)
                {
                    double position = obstacles[i].Position;
                    int blocked = 0;
                    do
                    {
                        var obstacle = obstacles[i++];
                        instances.Add(obstacle);
                        kinds.Add(obstacle.Kind);
                        int lane = obstacle.X switch { -2 => 1, 0 => 2, 2 => 4, _ => 0 };
                        Assert.NotEqual(0, lane);
                        Assert.Equal(0, blocked & lane);
                        blocked |= lane;
                    } while (i < obstacles.Length && obstacles[i].Position == position);

                    if (position <= lastRow)
                        continue;

                    // Check actual reachable lanes without relying on the generator's choice.
                    reachable = (reachable | (reachable << 1) | (reachable >> 1)) & ~blocked & 0b111;
                    Assert.NotEqual(0, reachable);
                    double warning = (position - track.Distance) / track.Speed;
                    Assert.True(warning >= 1.5);
                    if (rows > 0)
                        Assert.True((position - lastRow) / TrackSpawner.MaxSpeed >= 1.5);
                    lastRow = position;
                    rows++;
                }
            }

            Assert.True(rows >= 85);
            Assert.Equal(TrackSpawner.PoolSize, instances.Count);
            Assert.Equal(4, kinds.Count);
            Assert.Equal(18, track.Speed);
            Assert.Equal(2990, track.Distance, precision: 6);
        }
    }

    [Theory]
    [InlineData(ObstacleKind.Rickshaw, false, false)]
    [InlineData(ObstacleKind.Cow, false, false)]
    [InlineData(ObstacleKind.FruitCart, true, false)]
    [InlineData(ObstacleKind.Banner, false, true)]
    public void OnlyTheCorrectActionOrChangingLaneClearsAnObstacle(
        ObstacleKind kind, bool jumpClears, bool slideClears)
    {
        var player = new PlayerController();
        var track = new TrackSpawner(11);
        for (int i = 0; i < 180; i++)
        {
            foreach (var obstacle in track.Obstacles)
            {
                if (obstacle.Kind != kind)
                    continue;

                Assert.False(obstacle.Blocks(obstacle.X + (obstacle.X == 2 ? -2 : 2), PlayerAction.Running));
                Assert.True(obstacle.Blocks(obstacle.X, PlayerAction.Running));
                Assert.Equal(!jumpClears, obstacle.Blocks(obstacle.X, PlayerAction.Jumping));
                Assert.Equal(!slideClears, obstacle.Blocks(obstacle.X, PlayerAction.Sliding));
                return;
            }
            track.Update(TimeSpan.FromSeconds(1), player);
        }
        Assert.Fail($"Missing obstacle {kind}");
    }

    [Fact]
    public void HitIsCheckedAtCrossingAndClearedWhenRecycled()
    {
        var track = new TrackSpawner(4);
        var obstacle = track.Obstacles[0];
        var player = new PlayerController();
        player.Update(TimeSpan.Zero, new(Left: obstacle.X < 0, Right: obstacle.X > 0));
        var step = TimeSpan.FromMilliseconds(10);
        double first = obstacle.Position;
        for (int i = 0; i < 300 && track.Distance < first; i++)
        {
            Assert.False(obstacle.WasHit);
            track.Update(step, player);
        }
        Assert.True(obstacle.WasHit);
        player.Update(step, new(Jump: true, Left: player.X == 2, Right: player.X != 2));
        track.Update(step, player);
        Assert.True(obstacle.WasHit);
        for (int i = 0; i < 60 && obstacle.Position == first; i++)
            track.Update(TimeSpan.FromSeconds(1), player);
        Assert.True(obstacle.Position > first);
        Assert.False(obstacle.WasHit);
    }
}
