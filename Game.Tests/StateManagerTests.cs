using Game.Core;

namespace Game.Tests;

public sealed class StateManagerTests
{
    private readonly StateManager _state = new();
    private void Step(PlayerInput input = default) =>
        _state.Update(TimeSpan.FromMilliseconds(16), input);

    [Fact]
    public void HoldingDownSelectsQuitOnlyOnceAndEnterConfirms()
    {
        Assert.Equal(Screen.MainMenu, _state.Current);
        Step(new(Down: true));
        Step(new(Down: true));
        Step(new(Confirm: true));
        Assert.True(_state.QuitRequested);
    }

    [Fact]
    public void EscapeFreezesRunAndRequiresASecondPressToResume()
    {
        Step(new(Confirm: true));
        Step(new(Jump: true));
        Step(new(Pause: true));
        Assert.Equal(Screen.Paused, _state.Current);
        double distance = _state.Run.Track.Distance;
        _state.Update(TimeSpan.FromSeconds(5), new(Pause: true, Right: true));
        Step();
        Assert.Equal(distance, _state.Run.Track.Distance);
        Assert.Equal(0, _state.Run.Player.X);
        Assert.Equal(PlayerAction.Jumping, _state.Run.Player.Action);
        Step(new(Pause: true));
        Step();
        Assert.Equal(Screen.Playing, _state.Current);
        Assert.True(_state.Run.Track.Distance > distance);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void GameOverCanReturnToMenuOrRetryWithAFreshRun(bool menu)
    {
        Step(new(Confirm: true));
        var old = _state.Run;
        for (int i = 0; i < 12000 && _state.Current == Screen.Playing; i++)
            Step();
        Assert.Equal(Screen.GameOver, _state.Current);
        if (menu)
        {
            Step(new(Up: true));
            Step(new(Confirm: true));
            Assert.Equal(Screen.MainMenu, _state.Current);
            Assert.False(_state.SecondOption);
            Step();
        }
        Step(new(Confirm: true));
        Assert.Equal(Screen.Playing, _state.Current);
        Assert.NotSame(old, _state.Run);
        Assert.Equal(0, _state.Run.Score.Score);
        Assert.Equal(3, _state.Run.Meter.Cups);
    }
}
