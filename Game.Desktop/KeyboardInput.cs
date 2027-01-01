using Game.Core;
using Microsoft.Xna.Framework.Input;

namespace Game.Desktop;

internal sealed class KeyboardInput : IPlayerInput
{
    public PlayerInput Read()
    {
        var keys = Keyboard.GetState();
        return new PlayerInput(
            Left: keys.IsKeyDown(Keys.Left) || keys.IsKeyDown(Keys.A),
            Right: keys.IsKeyDown(Keys.Right) || keys.IsKeyDown(Keys.D),
            Jump: keys.IsKeyDown(Keys.Up) || keys.IsKeyDown(Keys.W) || keys.IsKeyDown(Keys.Space),
            Slide: keys.IsKeyDown(Keys.Down) || keys.IsKeyDown(Keys.S),
            Up: keys.IsKeyDown(Keys.Up),
            Down: keys.IsKeyDown(Keys.Down),
            Confirm: keys.IsKeyDown(Keys.Enter),
            Pause: keys.IsKeyDown(Keys.Escape));
    }
}
