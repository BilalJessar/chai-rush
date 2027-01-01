using Game.Core;

namespace Game.Desktop;

internal sealed partial class Scene
{
    private const int Cocoa = 0x422031, Cream = 0xFFF3CE, Honey = 0xFFCA55;

    private void DrawCube(SugarCube cube, double distance)
    {
        var (x, y, scale) = PerspectiveRenderer.Project(cube.X, cube.Position - distance);
        int size = (int)Math.Round(24 * scale) + 3;
        Oval((int)x, (int)y, size, Math.Max(1, size / 5), 0xB46843);
        SugarIcon((int)x, (int)y - size * 2, size);
    }

    private void SugarIcon(int x, int y, int radius)
    {
        int edge = Math.Max(1, radius / 7);
        Box(x - radius, y - radius, 2 * radius, 2 * radius, 0x28505C);
        Box(x - radius + edge, y - radius + edge, 2 * (radius - edge), 2 * (radius - edge), 0x91DBE8);
        Box(x - radius + edge, y - radius + edge, radius * 3 / 2, radius * 3 / 2, 0xFFFFFF);
        Box(x - radius / 2, y - radius / 2, edge, edge, 0xBDE5F1);
        Box(x, y, edge, edge, 0xBDE5F1);
    }

    private void DrawHud(GameRun run)
    {
        Box(20, 20, 204, 68, Cocoa);
        Box(20, 84, 204, 4, Honey);
        Text("SCORE", 34, 30, 2, Honey);
        Number(run.Score.Score, 34, 52, 3, Cream);
        Box(234, 20, 160, 68, Cocoa);
        Box(234, 84, 160, 4, 0x6BCFD0);
        SugarIcon(262, 53, 15);
        Number(run.Score.SugarCubes, 289, 43, 3, Cream);

        Box(744, 20, 196, 68, Cocoa);
        Box(744, 84, 196, 4, Honey);
        for (int i = 0; i < MeterSystem.Capacity; i++)
        {
            int x = 780 + 60 * i;
            int color = i < run.Meter.Cups ? Cream : 0x80525B;
            Oval(x + 17, 51, 10, 10, color);
            Oval(x + 17, 51, 5, 5, Cocoa);
            Band(39, 65, x - 18, x + 18, x - 12, x + 12, color);
            Oval(x, 39, 18, 5, color);
            Oval(x, 39, 14, 3, i < run.Meter.Cups ? 0xCF672C : Cocoa);
            Box(x - 18, 68, 36, 3, color);
        }
    }

    private void Number(int value, int x, int y, int size, int color)
    {
        Span<char> digits = stackalloc char[11];
        value.TryFormat(digits, out int count);
        Text(digits[..count], x, y, size, color);
    }

    private void Text(ReadOnlySpan<char> text, int x, int y, int size, int color)
    {
        foreach (char letter in text)
        {
            var rows = Glyph(letter);
            for (int row = 0; row < rows.Length; row++)
                for (int col = 0; col < 5; col++)
                    if ((rows[row] & (16 >> col)) != 0)
                        Box(x + col * size, y + row * size, size, size, color);
            x += 6 * size;
        }
    }

    // Each row of the hand-drawn typeface uses five bits, left to right.
    private static ReadOnlySpan<byte> Glyph(char c) => c switch
    {
        '0' => [14,17,19,21,25,17,14],
        '1' => [4,12,4,4,4,4,14],
        '2' => [14,17,1,2,4,8,31],
        '3' => [30,1,1,14,1,1,30],
        '4' => [2,6,10,18,31,2,2],
        '5' => [31,16,16,30,1,1,30],
        '6' => [14,16,16,30,17,17,14],
        '7' => [31,1,2,4,8,8,8],
        '8' => [14,17,17,14,17,17,14],
        '9' => [14,17,17,15,1,1,14],
        'A' => [14,17,17,31,17,17,17],
        'B' => [30,17,17,30,17,17,30],
        'C' => [15,16,16,16,16,16,15],
        'D' => [30,17,17,17,17,17,30],
        'E' => [31,16,16,30,16,16,31],
        'G' => [15,16,16,23,17,17,15],
        'H' => [17,17,17,31,17,17,17],
        'I' => [14,4,4,4,4,4,14],
        'L' => [16,16,16,16,16,16,31],
        'M' => [17,27,21,21,17,17,17],
        'N' => [17,25,25,21,19,19,17],
        'O' => [14,17,17,17,17,17,14],
        'P' => [30,17,17,30,16,16,16],
        'Q' => [14,17,17,17,21,18,13],
        'R' => [30,17,17,30,20,18,17],
        'S' => [15,16,16,14,1,1,30],
        'T' => [31,4,4,4,4,4,4],
        'U' => [17,17,17,17,17,17,14],
        'V' => [17,17,17,17,17,10,4],
        'Y' => [17,17,10,4,4,4,4],
        _ => []
    };
}
