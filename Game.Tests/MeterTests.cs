using Game.Core;

namespace Game.Tests;

public sealed class MeterTests
{
    [Fact]
    public void IgnoredHitsDoNotExtendProtectionAndExactBoundaryAllowsDamage()
    {
        var meter = new MeterSystem();
        Assert.Equal(3, meter.Cups);
        meter.Update(TimeSpan.Zero, true);
        Assert.Equal(2, meter.Cups);
        meter.Update(TimeSpan.FromMilliseconds(1499), true);
        Assert.Equal(2, meter.Cups);
        meter.Update(TimeSpan.FromMilliseconds(1), true);
        Assert.Equal(1, meter.Cups);
        meter.Update(TimeSpan.FromSeconds(1.5), false);
        Assert.False(meter.Empty);
        meter.Update(TimeSpan.Zero, true);
        Assert.True(meter.Empty);
        meter.Update(TimeSpan.FromSeconds(2), true);
        Assert.Equal(0, meter.Cups);
    }

    [Fact]
    public void ThreeSeparateMissesStopTheRunAndFreezeItsScore()
    {
        var run = new GameRun(813);
        var step = TimeSpan.FromMilliseconds(16);
        for (int i = 0; i < 3000 && !run.Meter.Empty; i++)
        {
            int before = run.Meter.Cups;
            run.Update(step, default);
            Assert.Equal(before - (run.Track.HitThisStep ? 1 : 0), run.Meter.Cups);
        }

        Assert.True(run.Meter.Empty);
        double distance = run.Track.Distance;
        int score = run.Score.Score;
        run.Update(TimeSpan.FromSeconds(5), new(Left: true));
        Assert.Equal(0, run.Player.X);
        Assert.Equal(distance, run.Track.Distance);
        Assert.Equal(score, run.Score.Score);
    }
}
