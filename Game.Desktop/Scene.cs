using Game.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game.Desktop;

internal sealed partial class Scene : IDisposable
{
    public const int Width = 960;
    public const int Height = 540;
    private readonly SpriteBatch _batch;
    private readonly Texture2D _pixel;
    private readonly Texture2D _circle;
    private readonly RenderTarget2D _background;

    public Scene(GraphicsDevice device)
    {
        _batch = new SpriteBatch(device);
        _pixel = new Texture2D(device, 1, 1);
        _pixel.SetData(new[] { Color.White });
        _circle = new Texture2D(device, 128, 128);
        var pixels = new Color[128 * 128];
        for (int i = 0; i < pixels.Length; i++)
        {
            float x = i % 128 - 63.5f, y = i / 128 - 63.5f;
            if (x * x + y * y <= 64 * 64)
                pixels[i] = Color.White;
        }
        _circle.SetData(pixels);

        // Cache the skyline and stalls separately from the moving road markings.
        _background = new RenderTarget2D(device, Width, Height);
        device.SetRenderTarget(_background);
        device.Clear(Rgb(0xFFBC70));
        _batch.Begin();
        DrawBazaar();
        _batch.End();
        foreach (var kind in Enum.GetValues<ObstacleKind>())
            _sprites[(int)kind] = CreateObstacleSprite(device, kind);
        device.SetRenderTarget(null);
    }

    public void Draw(StateManager state)
    {
        _batch.Begin();
        _batch.Draw(_background, Vector2.Zero, Color.White);
        if (state.Current != Screen.MainMenu)
            DrawRun(state.Run);
        if (state.Current != Screen.Playing)
            DrawMenu(state);
        _batch.End();
    }

    private void DrawRun(GameRun run)
    {
        var player = run.Player;
        var track = run.Track;
        PerspectiveRenderer.DrawTrack(_batch, _pixel, track.Distance);
        var obstacles = track.Obstacles;
        int i = obstacles.Length - 1;
        int cube = track.Cubes.Length - 1;
        for (; i >= 0 && obstacles[i].Position > track.Distance; i--)
        {
            if (cube >= 0 && track.Cubes[cube].Position == obstacles[i].Position)
                DrawCube(track.Cubes[cube--], track.Distance);
            DrawObstacle(obstacles[i], track.Distance);
        }

        var (screenX, ground, _) = PerspectiveRenderer.Project(player.X, 0);
        int x = (int)screenX;
        int lift = (int)MathF.Round(125 * player.JumpHeight);
        Oval(x, (int)ground + 1, 51 - lift / 6, 10 - lift / 25, 0xB46843);
        DrawRunner(x, (int)ground - lift, player.Action, run.StridePhase);
        for (; i >= 0; i--)
            DrawObstacle(obstacles[i], track.Distance);
        DrawHud(run);
    }

    private void DrawBazaar()
    {
        Oval(526, 126, 65, 65, 0xFFE799);
        Box(0, 172, Width, 55, 0xF49C56);
        for (int i = 0; i < 14; i++)
        {
            int roof = 108 + i * 37 % 70;
            Box(132 + i * 51, roof, 54, 220 - roof, 0xE78B4C);
            Box(129 + i * 51, roof, 61, 6, 0xD97441);
        }

        // Arched gateway at the far end of the street.
        const int brick = 0xB95130;
        Oval(480, 128, 45, 40, brick);
        Box(478, 70, 4, 25, brick);
        Oval(480, 83, 6, 6, brick);
        Box(415, 132, 130, 90, brick);
        Box(406, 126, 148, 9, 0x873A29);
        Box(412, 135, 136, 4, 0xFFB44F);
        Arch(480, 183, 36, 221, 0xFFB44F);
        Arch(480, 183, 30, 221, 0x78352A);
        Arch(480, 195, 24, 221, 0xFFCB76);
        foreach (int x in new[] { 416, 544 })
        {
            Box(x - 14, 104, 28, 116, brick);
            Oval(x, 103, 15, 15, 0x873A29);
            Box(x - 18, 104, 36, 7, 0xFFC360);
            Arch(x, 124, 6, 143, 0x78352A);
        }

        Box(0, 220, Width, 320, 0xC46739);
        Band(220, 540, 430, 530, 0, 960, 0x943D2C);
        Band(220, 540, 433, 527, 20, 940, 0xFFCA72);
        Band(220, 540, 435, 525, 42, 918, 0xE79754);
        Band(220, 540, 465, 495, 334, 626, 0xF2AB5F);
        foreach (int side in new[] { -1, 1 })
        {
            DrawStalls(side);
        }

        // A string of pennants across the skyline.
        int[] colors = [0xCD3925, 0x09696A, 0xFFE58A];
        for (int i = 0; i < 16; i++)
        {
            int x = 240 + i * 30;
            int y = 50 - (i - 8) * (i - 8);
            int end = 50 - (i - 7) * (i - 7);
            Line(x, y, x + 30, end, 3, 0x613331);
            int mid = (y + end) / 2;
            Band(mid + 1, mid + 24, x + 4, x + 26, x + 16, x + 17, colors[i % 3]);
        }
    }

    private void DrawStalls(int side)
    {
        for (int i = 0; i < 3; i++)
        {
            int size = 1 << i;
            int x = 480 + side * (50 + 84 * size);
            int floor = 220 + size * 38;
            int roof = floor - 60 * size;
            int wall = i switch { 0 => 0xDD783A, 1 => 0xC65B30, _ => 0xA7462A };
            int stripe = (i == 1) == (side == 1) ? 0x147875 : 0xDD4526;
            Box(x - 40 * size, roof - 34 * size, 80 * size, 70 * size, wall);
            Box(x - 43 * size, roof - 34 * size, 86 * size, 3 * size, 0x743127);
            for (int j = -1; j <= 1; j++)
            {
                int window = x + j * 24 * size;
                Arch(window, roof - 19 * size, 8 * size, roof - 5 * size, 0xFFB859);
                Arch(window, roof - 19 * size, 6 * size, roof - 5 * size, 0x68312A);
            }

            Box(x - 40 * size, roof, 80 * size, 60 * size, 0x622924);
            for (int j = -4; j < 4; j++)
            {
                int color = j % 2 == 0 ? stripe : 0xFFE19A;
                int start = x + j * 10 * size;
                int edge = x + j * 12 * size;
                Band(roof, roof + 15 * size, start, start + size * 10, edge, edge + size * 12, color);
                Oval(edge + 6 * size, roof + 15 * size, 6 * size, 5 * size, color);
            }
            for (int j = -3; j <= 3; j++)
            {
                int fruit = j % 2 == 0 ? 0xFFAE20 : 0xDE4F1F;
                Oval(x + j * 9 * size, floor - 19 * size, 5 * size, 5 * size, fruit);
                Oval(x + (j * 9 - 1) * size, floor - 21 * size, size, size, 0xFFED96);
            }
            Box(x - 43 * size, floor - 17 * size, 86 * size, 17 * size, 0x8B3921);
            Box(x - 44 * size, floor - 17 * size, 88 * size, 4 * size, 0xFFAC51);
            Box(x - 43 * size, floor - 4 * size, 86 * size, 4 * size, 0x582421);
            for (int j = -1; j <= 1; j++)
            {
                int center = x + j * 27 * size;
                Box(center - 12 * size, floor - 12 * size, 24 * size, 7 * size, 0xAD4826);
                Box(center - 4 * size, floor - 10 * size, 8 * size, 2 * size, 0x672720);
            }
        }
    }

    private void DrawRunner(int x, int y, PlayerAction action, double phase = 0)
    {
        const int ink = 0x30202B, teal = 0x007775, red = 0xE53719, cream = 0xFFF4CE;
        bool sliding = action == PlayerAction.Sliding;
        double stride = action == PlayerAction.Running ? Math.Sin(Math.Tau * phase) : 0;
        int rise = (int)Math.Round(5 * stride * stride);
        int hip = y - (sliding ? 13 : 52) - rise;
        int shoulder = hip - (sliding ? 25 : 43);
        int head = shoulder - (sliding ? 13 : 25);

        // Trousers and shoes.
        for (int side = -1; side <= 1; side += 2)
        {
            int foot = x + side * (sliding ? 36 : 14);
            int sole = y - 7;
            if (action == PlayerAction.Jumping)
                sole -= 17;
            int bend = (int)Math.Round(21 * Math.Max(0, side * stride));
            sole -= bend;
            foot += side * bend / 4;
            int kneeX = x + side * (13 + bend / 2);
            int kneeY = (hip + sole) / 2;
            Line(x + side * 10, hip, kneeX, kneeY, 17, ink);
            Oval(kneeX, kneeY, 8, 8, ink);
            Line(kneeX, kneeY, foot, sole, 17, ink);
            Oval(foot, sole, 12, 9, ink);
            Oval(foot, sole + 2, 9, 5, 0xC06334);
        }

        // Sleeves, hand and chai tray.
        int swing = (int)Math.Round(stride * 11);
        Line(x - 17, shoulder + 7, x - 34 - swing / 2, hip - 4 - swing, 17, 0x004E54);
        Oval(x - 35 - swing / 2, hip - 4 - swing, 8, 8, 0xBD562A);
        Line(x + 16, shoulder + 6, x + 34, shoulder + 24, 17, 0x004E54);
        Oval(x + 34, shoulder + 24, 8, 8, 0x004E54);
        Line(x + 34, shoulder + 24, x + 53, shoulder + 15, 12, 0xCD6232);
        Oval(x + 55, shoulder + 14, 9, 7, 0xF99B4D);
        Box(x + 31, shoulder + 6, 51, 6, ink);
        Box(x + 30, shoulder + 4, 53, 4, 0xFFCE52);
        Oval(x + 69, shoulder - 7, 8, 8, cream);
        Oval(x + 69, shoulder - 7, 4, 4, 0xAD5429);
        Band(shoulder - 16, shoulder + 4, x + 42, x + 68, x + 46, x + 64, cream);
        Oval(x + 55, shoulder - 16, 13, 4, cream);
        Oval(x + 55, shoulder - 16, 10, 2, 0x8F4626);
        Line(x + 54, shoulder - 25, x + 50, shoulder - 31, 3, cream);
        Line(x + 50, shoulder - 31, x + 54, shoulder - 38, 3, cream);

        // Kurta, scarf and cap, seen from behind.
        Band(shoulder, hip + 9, x - 21, x + 21, x - 28, x + 28, 0x004E54);
        Band(shoulder, hip + 2, x - 20, x + 20, x - 22, x + 25, teal);
        Box(x - 25, hip, 50, 3, 0x47BEA5);
        Line(x - 9, shoulder + 2, x - 47, shoulder + 15, 13, red);
        Line(x - 47, shoulder + 15, x - 66, shoulder + 9, 13, red);
        Oval(x - 47, shoulder + 15, 6, 6, red);
        Oval(x, shoulder, 26, 11, 0xB82415);
        Oval(x, shoulder - 4, 27, 9, red);
        Oval(x, head, 24, 23, ink);
        Oval(x - 23, head + 4, 5, 7, 0xEC8547);
        Oval(x + 23, head + 4, 5, 7, 0xEC8547);
        Oval(x, head - 15, 26, 14, cream);
        Box(x - 26, head - 16, 52, 10, cream);
        Box(x - 26, head - 10, 52, 4, 0xFFBC4E);
        for (int i = -2; i <= 2; i++)
            Oval(x + 10 * i, head - 16, 2, 2, red);
    }

    private static Color Rgb(int rgb) => new(rgb >> 16, (rgb >> 8) & 255, rgb & 255);

    private void Box(int x, int y, int w, int h, int color) =>
        _batch.Draw(_pixel, new Rectangle(x, y, w, h), Rgb(color));

    private void Oval(int x, int y, int rx, int ry, int color) =>
        _batch.Draw(_circle, new Rectangle(x - rx, y - ry, 2 * rx, 2 * ry), Rgb(color));

    private void Arch(int x, int y, int radius, int bottom, int color)
    {
        Oval(x, y, radius, radius, color);
        Box(x - radius, y, radius * 2, bottom - y, color);
    }

    private void Line(int x, int y, int endX, int endY, int thickness, int color)
    {
        var delta = new Vector2(endX - x, endY - y);
        _batch.Draw(_pixel, new Vector2(x, y), null, Rgb(color), MathF.Atan2(delta.Y, delta.X),
            new Vector2(0, 0.5f), new Vector2(delta.Length(), thickness), SpriteEffects.None, 0);
    }

    private void Band(int top, int bottom, int left, int right, int endLeft, int endRight, int color)
    {
        for (int y = top; y < bottom; y++)
        {
            float t = (float)(y - top) / (bottom - top);
            int x = left + (int)MathF.Round((endLeft - left) * t);
            int edge = right + (int)MathF.Round((endRight - right) * t);
            Box(x, y, edge - x, 1, color);
        }
    }

    public void Dispose()
    {
        foreach (var sprite in _sprites)
            sprite.Dispose();
        _background.Dispose();
        _circle.Dispose();
        _pixel.Dispose();
        _batch.Dispose();
    }
}
