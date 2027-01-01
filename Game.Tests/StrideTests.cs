using Game.Core;

namespace Game.Tests;

public sealed class StrideTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void StrideStopsDuringJumpOrSlideAndContinuesAfterwards(bool jump)
    {
        var run = new GameRun(3);
        var step = TimeSpan.FromMilliseconds(100);
        run.Update(step, default);
        double phase = run.StridePhase;
        Assert.InRange(phase, 0.16, 0.17);
        run.Update(step, new(Jump: jump, Slide: !jump));
        run.Update(step, default);
        Assert.Equal(phase, run.StridePhase);
        run.Update(TimeSpan.FromMilliseconds(600), default);
        Assert.NotEqual(phase, run.StridePhase);
        Assert.InRange(run.StridePhase, 0, 1);
    }

    [Fact]
    public void PausingFreezesTheRunningPose()
    {
        var state = new StateManager();
        var step = TimeSpan.FromMilliseconds(16);
        state.Update(step, new(Confirm: true));
        state.Update(step, default);
        var phase = state.Run.StridePhase;
        state.Update(step, new(Pause: true));
        state.Update(TimeSpan.FromSeconds(1), default);
        Assert.Equal(phase, state.Run.StridePhase);
    }
}
