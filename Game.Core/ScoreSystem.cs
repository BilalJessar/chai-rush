namespace Game.Core;

public sealed class ScoreSystem
{
    public int SugarCubes { get; private set; }
    public int Score { get; private set; }

    public void Update(double distance, int collected)
    {
        SugarCubes += collected;
        Score = (int)Math.Floor(distance) + 10 * SugarCubes;
    }
}
