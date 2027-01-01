using Game.Core;
using Microsoft.Xna.Framework;

namespace Game.Desktop;

internal sealed partial class Scene
{
    private void Center(string text, int y, int size, int color) =>
        Text(text, (Width - (text.Length * 6 - 1) * size) / 2, y, size, color);

    private void DrawMenu(StateManager state)
    {
        if (state.Current == Screen.MainMenu)
        {
            DrawRunner(480, 453, PlayerAction.Running);
            Panel(64, 220, 514);
            Center("CHAI RUSH", 89, 8, 0x942F29);
            Center("CHAI RUSH", 84, 8, Honey);
            Option("PLAY", 159, !state.SecondOption);
            Option("QUIT", 213, state.SecondOption);
        }
        else
        {
            _batch.Draw(_pixel, new Rectangle(0, 0, Width, Height), Rgb(0x281228) * 0.57f);
            if (state.Current == Screen.Paused)
            {
                Panel(185, 170, 450);
                Center("PAUSED", 217, 7, Honey);
                Center("ESC TO RESUME", 293, 3, Cream);
            }
            else
            {
                Panel(85, 370, 500);
                Center("GAME OVER", 118, 7, Honey);
                Center($"SCORE {state.Run.Score.Score}", 205, 4, Cream);
                Center($"BEST {state.BestScore}", 252, 4, Honey);
                Option("RETRY", 307, !state.SecondOption);
                Option("MENU", 365, state.SecondOption);
            }
        }
    }

    private void Panel(int top, int height, int width)
    {
        int left = (Width - width) / 2;
        Box(left, top + 8, width, height, 0x62242B);
        Box(left, top, width, height, Cocoa);
        Box(left, top, width, 5, Honey);
        Box(left, top + height - 5, width, 5, 0xD95A34);
        for (int x = left + 16; x < left + width; x += width - 32)
        {
            Oval(x, top + 19, 4, 4, Honey);
            Oval(x, top + height - 19, 4, 4, Honey);
        }
    }

    private void Option(string label, int y, bool selected)
    {
        Box(340, y + 4, 280, 44, selected ? 0x005655 : 0x281728);
        Box(340, y, 280, 44, selected ? 0x007773 : 0x673342);
        Center(label, y + 8, 4, selected ? 0xFFFFFF : Cream);
        if (selected)
        {
            Line(357, y + 12, 367, y + 22, 5, Honey);
            Line(367, y + 22, 357, y + 32, 5, Honey);
        }
    }
}
