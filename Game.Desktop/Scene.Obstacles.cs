using Game.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game.Desktop;

internal sealed partial class Scene
{
    private readonly RenderTarget2D[] _sprites = new RenderTarget2D[Enum.GetValues<ObstacleKind>().Length];
    private static readonly Vector2 Feet = new(112, 198);

    private void DrawObstacle(Obstacle obstacle, double distance)
    {
        double depth = obstacle.Position - distance;
        var (x, y, scale) = PerspectiveRenderer.Project(obstacle.X, depth);
        var tint = obstacle.WasHit ? new Color(255, 95, 85) : Color.White;
        // Fade passed objects so they don't hide the runner or the next row.
        float alpha = Math.Clamp(1f + (float)depth / 4, 0, 1);
        _batch.Draw(_sprites[(int)obstacle.Kind], new Vector2(x, y), null, tint * alpha,
            0, Feet, scale, SpriteEffects.None, 0);
    }

    private RenderTarget2D CreateObstacleSprite(GraphicsDevice device, ObstacleKind kind)
    {
        var sprite = new RenderTarget2D(device, 224, 216);
        device.SetRenderTarget(sprite);
        device.Clear(Color.Transparent);
        _batch.Begin();
        Oval(112, 198, 93, 12, 0xB46843);
        switch (kind)
        {
            case ObstacleKind.Rickshaw: DrawRickshaw(); break;
            case ObstacleKind.FruitCart: DrawFruitCart(); break;
            case ObstacleKind.Banner: DrawBanner(); break;
            case ObstacleKind.Cow: DrawCow(); break;
        }
        _batch.End();
        return sprite;
    }

    private void DrawRickshaw()
    {
        const int ink = 0x30202B, gold = 0xFFB51E, green = 0x006955;
        Box(38, 43, 148, 130, ink);
        Band(21, 49, 48, 176, 28, 196, ink);
        Band(27, 55, 52, 172, 34, 190, gold);
        Box(44, 55, 136, 49, gold);
        Box(51, 55, 122, 43, ink);
        Box(56, 59, 112, 34, 0x205261);
        Line(72, 90, 98, 62, 5, 0x518F94);
        Line(87, 90, 113, 62, 3, 0x518F94);
        Box(110, 56, 5, 41, ink);
        Box(33, 102, 158, 67, green);
        Box(33, 109, 158, 6, gold);
        Box(33, 153, 158, 5, gold);
        foreach (int x in new[] { 53, 171 })
        {
            Box(x - 14, 166, 28, 31, ink);
            Oval(x, 136, 14, 14, ink);
            Oval(x, 136, 10, 10, 0xFF4830);
            Oval(x, 132, 6, 3, 0xFFB559);
        }
        Box(87, 124, 50, 20, 0xFFEFBD);
        Box(95, 132, 34, 4, ink);
        Box(27, 166, 170, 10, ink);
        Box(29, 166, 166, 4, 0xB6B6A0);
    }

    private void DrawFruitCart()
    {
        const int wood = 0x773523;
        Box(35, 172, 154, 8, wood);
        foreach (int x in new[] { 52, 172 })
        {
            Oval(x, 176, 23, 23, 0x37222A);
            Oval(x, 176, 15, 15, 0xB36030);
            Oval(x, 176, 7, 7, 0xFFD485);
        }
        for (int row = 0; row < 2; row++)
        {
            for (int j = 0; j < 5 + row; j++)
            {
                int x = 56 + 28 * j - 14 * row;
                int y = 119 + row * 20;
                Oval(x, y, 15, 15, (row + j) % 2 == 0 ? 0xD32C19 : 0xFF8D0A);
                Oval(x - 4, y - 5, 4, 3, 0xFFE1A2);
                Oval(x + 5, y - 14, 8, 4, 0x248146);
            }
        }
        Box(22, 139, 180, 30, wood);
        Box(18, 136, 188, 7, 0xFFCC61);
        Box(28, 146, 168, 16, 0xB65B29);
        for (int x = 37; x < 200; x += 50)
            Box(x, 143, 6, 23, wood);
    }

    private void DrawBanner()
    {
        const int gold = 0xFFCA45;
        foreach (int x in new[] { 14, 210 })
        {
            Box(x - 5, 22, 10, 176, 0x5B3026);
            Oval(x, 20, 9, 9, gold);
            Box(x - 7, 181, 14, 17, 0x37222A);
        }
        Box(6, 30, 212, 9, 0x50242C);
        Box(19, 37, 186, 69, 0xA31441);
        Box(19, 39, 186, 5, gold);
        Box(19, 99, 186, 6, gold);
        for (int x = 49; x < 200; x += 63)
        {
            Line(x - 20, 61, x, 82, 9, 0xFFF5D3);
            Line(x, 82, x + 20, 61, 9, 0xFFF5D3);
        }
    }

    private void DrawCow()
    {
        const int ink = 0x40272A, cream = 0xFFF1CD;
        Line(49, 107, 23, 148, 6, ink);
        Oval(22, 150, 7, 12, ink);
        foreach (int x in new[] { 58, 80, 127, 149 })
        {
            Box(x - 7, 134, 14, 58, cream);
            Box(x - 8, 184, 16, 14, ink);
        }
        Oval(104, 121, 70, 42, cream);
        Oval(71, 112, 26, 28, ink);
        Oval(112, 143, 19, 16, ink);
        foreach (int x in new[] { 135, 189 })
        {
            Band(47, 78, x - 2, x + 2, x - 10, x + 10, 0xFFDC8F);
            Oval(x, 84, 23, 11, ink);
        }
        Oval(162, 98, 35, 37, cream);
        Oval(146, 87, 15, 18, ink);
        Oval(162, 122, 31, 16, 0xE99474);
        foreach (int x in new[] { 149, 175 })
        {
            Oval(x, 92, 5, 7, ink);
            Oval(x - 1, 90, 2, 2, cream);
            Oval(x, 121, 4, 4, ink);
        }
    }
}
