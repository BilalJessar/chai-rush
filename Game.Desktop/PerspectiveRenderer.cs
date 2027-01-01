using Game.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game.Desktop;

internal static class PerspectiveRenderer
{
    private const float CameraDistance = 10f;
    private const float Horizon = 184f;
    private const float Ground = 452f;
    private const float PixelsPerUnit = 110f;

    public static (float X, float Y, float Scale) Project(float x, double depth)
    {
        float scale = CameraDistance / (CameraDistance + (float)depth);
        return (Scene.Width / 2f + x * PixelsPerUnit * scale,
            Horizon + (Ground - Horizon) * scale, scale);
    }

    public static void DrawTrack(SpriteBatch batch, Texture2D pixel, double distance)
    {
        // Each paving joint and pair of lane markers loops from the horizon.
        const int interval = 4;
        for (double z = TrackSpawner.LookAhead - distance % interval; z >= -interval; z -= interval)
        {
            var (_, y, scale) = Project(0, z);
            int center = Scene.Width / 2;
            int half = (int)(3 * PixelsPerUnit * scale);
            int thickness = Math.Max(1, (int)(scale * 3));
            batch.Draw(pixel, new Rectangle(center - half, (int)y, half * 2, thickness),
                new Color(215, 131, 70));

            DrawMarker(batch, pixel, -1, z);
            DrawMarker(batch, pixel, 1, z);
        }
    }

    private static void DrawMarker(SpriteBatch batch, Texture2D pixel, int laneEdge, double depth)
    {
        var (x, y, scale) = Project(laneEdge, depth);
        var (endX, endY, _) = Project(laneEdge, Math.Min(depth + 1.45, TrackSpawner.LookAhead));
        var delta = new Vector2(endX - x, endY - y);
        batch.Draw(pixel, new Vector2(x, y), null, new Color(255, 232, 152),
            MathF.Atan2(delta.Y, delta.X), new Vector2(0, 0.5f),
            new Vector2(delta.Length(), Math.Max(1, scale * 8)), SpriteEffects.None, 0);
    }
}
