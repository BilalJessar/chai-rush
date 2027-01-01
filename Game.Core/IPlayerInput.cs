namespace Game.Core;

public interface IPlayerInput
{
    PlayerInput Read();
}

public readonly record struct PlayerInput(
    bool Left = false, bool Right = false, bool Jump = false, bool Slide = false,
    bool Up = false, bool Down = false, bool Confirm = false, bool Pause = false);
