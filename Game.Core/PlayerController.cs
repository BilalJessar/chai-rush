namespace Game.Core;

public enum PlayerAction { Running, Jumping, Sliding }

public sealed class PlayerController
{
    private static readonly TimeSpan ActionDuration = TimeSpan.FromMilliseconds(700);
    private TimeSpan _elapsed;
    private PlayerInput _previous;

    public int X { get; private set; }
    public PlayerAction Action { get; private set; }
    public bool StartedAction { get; private set; }

    public float JumpHeight
    {
        get
        {
            if (Action != PlayerAction.Jumping)
                return 0;

            float progress = (float)(_elapsed / ActionDuration);
            return 4 * progress * (1 - progress);
        }
    }

    public void Update(TimeSpan elapsed, PlayerInput input)
    {
        StartedAction = false;
        if (Action != PlayerAction.Running)
        {
            _elapsed += elapsed;
            if (_elapsed >= ActionDuration)
                Action = PlayerAction.Running;
        }

        // Each press moves one lane, including during a jump or slide.
        int left = input.Left && !_previous.Left ? 1 : 0;
        int right = input.Right && !_previous.Right ? 1 : 0;
        X = Math.Clamp(X + 2 * (right - left), -2, 2);

        if (Action == PlayerAction.Running)
        {
            _elapsed = TimeSpan.Zero;
            if (input.Jump && !_previous.Jump)
                Action = PlayerAction.Jumping;
            else if (input.Slide && !_previous.Slide)
                Action = PlayerAction.Sliding;
            StartedAction = Action != PlayerAction.Running;
        }

        _previous = input;
    }
}
