using Game.Core;

namespace Game.Tests;

public sealed class ScoreTests
{
    [Fact]
    public void OnlyCompleteMetresCountAndSugarAddsTenOnce()
    {
        var score = new ScoreSystem();
        score.Update(0.999, 0);
        Assert.Equal(0, score.Score);
        score.Update(1, 1);
        Assert.Equal(11, score.Score);
        score.Update(1.99, 0);
        Assert.Equal(11, score.Score);
        score.Update(2.01, 2);
        Assert.Equal(32, score.Score);
        Assert.Equal(3, score.SugarCubes);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void CubesOnlyCountWhenCrossingInTheirLane(bool collect)
    {
        var run = new GameRun(12);
        var cube = run.Track.Cubes[0];
        int lane = collect ? cube.X : (cube.X == 0 ? 2 : 0);
        run.Update(TimeSpan.FromSeconds(2), new(Left: lane < 0, Right: lane > 0));
        Assert.Equal(0, run.Score.SugarCubes);
        run.Update(TimeSpan.FromSeconds(1), default);
        run.Update(TimeSpan.FromSeconds(1), default);
        Assert.Equal(collect ? 1 : 0, run.Score.SugarCubes);
        Assert.Equal(33 + (collect ? 10 : 0), run.Score.Score);
        Assert.True(run.Track.Cubes[0].Position > cube.Position);
    }

    [Fact]
    public void EveryUpcomingRowHasExactlyOneReachableCube()
    {
        var track = new TrackSpawner(53);
        var player = new PlayerController();
        double previous = 0;
        int lane = 0;
        for (int i = 0; i < 180; i++)
        {
            var obstacles = track.Obstacles.ToArray();
            var rows = obstacles.Where(o => o.Position > track.Distance)
                .Select(o => o.Position).Distinct();
            Assert.Equal(rows, track.Cubes.ToArray().Select(c => c.Position));
            foreach (var cube in track.Cubes)
            {
                Assert.DoesNotContain(obstacles, o => o.Position == cube.Position && o.X == cube.X);
                if (cube.Position <= previous)
                    continue;
                Assert.InRange(Math.Abs(lane - cube.X), 0, 2);
                lane = cube.X;
                previous = cube.Position;
            }
            track.Update(TimeSpan.FromSeconds(1), player);
        }
    }
}
