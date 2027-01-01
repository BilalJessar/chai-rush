using Game.Core;

namespace Game.Tests;

public sealed class PlayerControllerTests
{
    private readonly PlayerController _player = new();

    [Theory]
    [InlineData(true, -2)]
    [InlineData(false, 2)]
    public void EachPressMovesOneLaneAndStopsAtEdge(bool goLeft, int edge)
    {
        var outward = new PlayerInput(Left: goLeft, Right: !goLeft);
        var inward = new PlayerInput(Left: !goLeft, Right: goLeft);
        Assert.Equal(0, _player.X);
        Step(outward);
        Assert.Equal(edge, _player.X);
        Step();
        Step(outward);
        Assert.Equal(edge, _player.X);
        Step(inward);
        Step(inward);
        Assert.Equal(0, _player.X);
        Step();
        Step(inward);
        Assert.Equal(-edge, _player.X);
    }

    [Theory]
    [InlineData(PlayerAction.Jumping)]
    [InlineData(PlayerAction.Sliding)]
    public void ActionLasts700msAndRequiresAnotherPress(PlayerAction action)
    {
        var held = new PlayerInput(Jump: action == PlayerAction.Jumping, Slide: action == PlayerAction.Sliding);
        Step(held);
        Assert.Equal(action, _player.Action);
        Step(held, 699);
        Assert.Equal(action, _player.Action);
        Step(held, 1);
        Assert.Equal(PlayerAction.Running, _player.Action);
        Step();
        Step(held);
        Assert.Equal(action, _player.Action);
    }

    [Fact]
    public void JumpPeaksHalfwayAndAllowsSteeringWithoutInterruptingIt()
    {
        Step(new(Jump: true));
        Assert.Equal(0f, _player.JumpHeight);
        Step(new(Right: true, Slide: true), 350);
        Assert.Equal(2, _player.X);
        Assert.Equal(PlayerAction.Jumping, _player.Action);
        Assert.Equal(1f, _player.JumpHeight);
        Step(milliseconds: 350);
        Assert.Equal(0f, _player.JumpHeight);
        Assert.Equal(PlayerAction.Running, _player.Action);
    }

    [Fact]
    public void SlideAllowsSteeringAndPreventsJumpUntilComplete()
    {
        Step(new(Slide: true));
        Step(new(Left: true, Jump: true), 100);
        Assert.Equal(-2, _player.X);
        Assert.Equal(PlayerAction.Sliding, _player.Action);
        Step(milliseconds: 600);
        Step(new(Jump: true));
        Assert.Equal(PlayerAction.Jumping, _player.Action);
    }

    private void Step(PlayerInput input = default, int milliseconds = 16) =>
        _player.Update(TimeSpan.FromMilliseconds(milliseconds), input);
}
