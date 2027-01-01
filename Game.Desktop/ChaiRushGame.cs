using Game.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game.Desktop;

public sealed class ChaiRushGame : Microsoft.Xna.Framework.Game
{
    private readonly IPlayerInput _input = new KeyboardInput();
    private readonly PlayerController _player = new();
    private readonly TrackSpawner _track = new();
    private Scene _scene = null!;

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

    protected override void LoadContent() => _scene = new Scene(GraphicsDevice);

    protected override void UnloadContent() => _scene.Dispose();

    protected override void Update(GameTime gameTime)
    {
        if (IsActive)
        {
            _player.Update(gameTime.ElapsedGameTime, _input.Read());
            _track.Update(gameTime.ElapsedGameTime, _player);
        }

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        _scene.Draw(_player, _track);
        base.Draw(gameTime);
    }
}
