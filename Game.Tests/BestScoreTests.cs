using Game.Core;

namespace Game.Tests;

public sealed class BestScoreTests : IDisposable
{
    private readonly DirectoryInfo _folder = Directory.CreateTempSubdirectory("ChaiRushTests-");
    private BestScoreStore Store() => new(_folder.FullName);
    public void Dispose() => _folder.Delete(recursive: true);

    private static void FinishRun(StateManager state)
    {
        state.Update(TimeSpan.Zero, new(Confirm: true));
        for (int i = 0; i < 12000 && state.Current == Screen.Playing; i++)
            state.Update(TimeSpan.FromMilliseconds(16), default);
        Assert.Equal(Screen.GameOver, state.Current);
    }

    [Fact]
    public void RecordIsWrittenAtGameOverAndLoadedOnRestart()
    {
        var state = new StateManager(Store());
        Assert.Equal(0, state.BestScore);
        FinishRun(state);
        Assert.True(state.BestScore > 0);
        Assert.Equal(state.Run.Score.Score, state.BestScore);
        Assert.Equal(state.BestScore, new StateManager(Store()).BestScore);
    }

    [Fact]
    public void LowerScoreCannotReplaceExistingRecord()
    {
        Store().Save(100000);
        var state = new StateManager(Store());
        FinishRun(state);
        Assert.Equal(100000, state.BestScore);
        Assert.Equal(100000, Store().Load());
    }

    [Theory]
    [InlineData("{")]
    [InlineData("{\"BestScore\":-3}")]
    [InlineData("null")]
    public void DamagedRecordCanBeReplaced(string json)
    {
        File.WriteAllText(Path.Combine(_folder.FullName, "best-score.json"), json);
        Assert.Equal(0, Store().Load());
        Store().Save(200);
        Assert.Equal(200, Store().Load());
    }
}
