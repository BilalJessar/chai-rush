using Game.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game.Desktop;

public sealed class ChaiRushGame : Microsoft.Xna.Framework.Game
{
    private readonly IPlayerInput _input = new KeyboardInput();
    private readonly StateManager _state = new(new BestScoreStore(Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ChaiRush")));
    private Scene _scene = null!;
    private GameSounds _sounds = null!;

    public ChaiRushGame()
    {
        _ = new GraphicsDeviceManager(this)
        {
            PreferredBackBufferWidth = Scene.Width,
            PreferredBackBufferHeight = Scene.Height
        };
        Window.Title = "Chai Rush";
        IsMouseVisible = true;
    }

    protected override void LoadContent()
    {
        _scene = new Scene(GraphicsDevice);
        _sounds = new GameSounds();
        _state.Feedback += _sounds.Play;
    }

    protected override void UnloadContent()
    {
        _state.Feedback -= _sounds.Play;
        _sounds.Dispose();
        _scene.Dispose();
    }

    protected override void Update(GameTime gameTime)
    {
        if (IsActive)
        {
            _state.Update(gameTime.ElapsedGameTime, _input.Read());
            if (_state.QuitRequested)
                Exit();
        }

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        _scene.Draw(_state);
        base.Draw(gameTime);
    }
}
