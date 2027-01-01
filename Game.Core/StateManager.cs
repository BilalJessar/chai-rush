namespace Game.Core;

public enum Screen { MainMenu, Playing, Paused, GameOver }

public sealed class StateManager(BestScoreStore? records = null)
{
    public int BestScore { get; private set; } = records?.Load() ?? 0;
    private PlayerInput _previous;
    public Screen Current { get; private set; } = Screen.MainMenu;
    public GameRun Run { get; private set; } = new();
    public bool SecondOption { get; private set; }
    public bool QuitRequested { get; private set; }

    public void Update(TimeSpan elapsed, PlayerInput input)
    {
        var previous = _previous;
        _previous = input;
        if (Current is Screen.MainMenu or Screen.GameOver)
        {
            if ((input.Up && !previous.Up) || (input.Down && !previous.Down))
                SecondOption = !SecondOption;

            if (input.Confirm && !previous.Confirm)
            {
                if (!SecondOption)
                {
                    Run = new GameRun();
                    Current = Screen.Playing;
                }
                else if (Current == Screen.GameOver)
                {
                    Current = Screen.MainMenu;
                    SecondOption = false;
                }
                else
                {
                    QuitRequested = true;
                }
            }
            return;
        }

        if (input.Pause && !previous.Pause)
        {
            Current = Current == Screen.Playing ? Screen.Paused : Screen.Playing;
            return;
        }

        if (Current == Screen.Playing)
        {
            Run.Update(elapsed, input);
            if (Run.Meter.Empty)
            {
                Current = Screen.GameOver;
                if (Run.Score.Score > BestScore)
                {
                    BestScore = Run.Score.Score;
                    records?.Save(BestScore);
                }
            }
        }
    }
}
