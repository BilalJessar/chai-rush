using Game.Core;

namespace Game.Tests;

public sealed class RunEventTests
{
    [Fact]
    public void JumpingAgainAtTheLandingBoundaryProducesANewCue()
    {
        var state = new StateManager();
        var events = new List<RunEvent>();
        state.Feedback += events.Add;
        state.Update(TimeSpan.Zero, new(Confirm: true));
        state.Update(TimeSpan.Zero, new(Jump: true));
        state.Update(TimeSpan.FromMilliseconds(699), default);
        state.Update(TimeSpan.FromMilliseconds(1), new(Jump: true));
        Assert.Equal(new[] { RunEvent.Jump, RunEvent.Jump }, events);
    }

    [Fact]
    public void HoldAndPauseDoNotReplayMovementCues()
    {
        var state = new StateManager();
        var events = new List<RunEvent>();
        state.Feedback += events.Add;
        var step = TimeSpan.FromMilliseconds(16);
        state.Update(step, new(Confirm: true));
        state.Update(step, new(Jump: true));
        state.Update(step, new(Pause: true));
        state.Update(step, default);
        state.Update(step, new(Pause: true));
        state.Update(TimeSpan.FromSeconds(1), new(Jump: true));
        state.Update(step, new(Slide: true));
        state.Update(step, new(Slide: true));
        Assert.Equal(new[] { RunEvent.Jump, RunEvent.Slide }, events);
    }

    [Fact]
    public void PickupsAndSpillsEmitOnceAndGameOverFollowsTheFinalSpill()
    {
        var state = new StateManager();
        var events = new List<RunEvent>();
        state.Feedback += events.Add;
        var step = TimeSpan.FromMilliseconds(16);
        state.Update(step, new(Confirm: true));
        var lane = state.Run.Track.Cubes[0].X;
        state.Update(step, new(Left: lane < 0, Right: lane > 0));
        for (int i = 0; i < 12000 && state.Current == Screen.Playing; i++)
            state.Update(step, default);
        state.Update(step, default);
        Assert.Equal(RunEvent.Sugar, events.First());
        Assert.Equal(state.Run.Score.SugarCubes, events.Count(e => e == RunEvent.Sugar));
        Assert.Equal(3, events.Count(e => e == RunEvent.Hit));
        Assert.Single(events, e => e == RunEvent.GameOver);
        Assert.Equal(RunEvent.GameOver, events.Last());
    }
}
