using System.Buffers.Binary;
using Game.Core;
using Microsoft.Xna.Framework.Audio;

namespace Game.Desktop;

internal sealed class GameSounds : IDisposable
{
    private const int Rate = 22050;
    private readonly Dictionary<RunEvent, SoundEffect> _effects = new();

    public GameSounds()
    {
        try
        {
            foreach (var cue in Enum.GetValues<RunEvent>())
                _effects[cue] = CreateEffect(cue);
        }
        catch (NoAudioHardwareException)
        {
            // A computer without a playback device can still run the game.
            Dispose();
        }
    }

    public void Play(RunEvent cue)
    {
        if (_effects.TryGetValue(cue, out var effect))
            effect.Play(0.45f, 0, 0);
    }

    private static SoundEffect CreateEffect(RunEvent cue)
    {
        // Duration, starting and ending frequency, and amount of filtered noise.
        var (duration, start, end, noise) = cue switch
        {
            RunEvent.Jump => (0.20, 260, 810, 0.04),
            RunEvent.Slide => (0.36, 190, 65, 0.93),
            RunEvent.Sugar => (0.23, 1460, 1510, 0.01),
            RunEvent.Hit => (0.24, 145, 33, 0.55),
            RunEvent.GameOver => (0.70, 360, 68, 0.06),
            _ => throw new ArgumentOutOfRangeException(nameof(cue))
        };
        int count = (int)(Rate * duration);
        var pcm = new byte[2 * count];
        var random = new Random(13);
        double phase = 0, hiss = 0;
        for (int i = 0; i < count; i++)
        {
            double t = (double)i / count;
            phase += Math.Tau * (start + (end - start) * t) / Rate;
            hiss = hiss * 0.65 + (random.NextDouble() * 2 - 1) * 0.35;
            double tone = 0.8 * Math.Sin(phase) + 0.2 * Math.Sin(phase * 2.03);
            double envelope = Math.Min(1, i / 90.0) * (1 - t) * (1 - t);
            double sample = envelope * ((1 - noise) * tone + noise * hiss);
            BinaryPrimitives.WriteInt16LittleEndian(pcm.AsSpan(i * 2), (short)(sample * 30000));
        }
        return new SoundEffect(pcm, Rate, AudioChannels.Mono);
    }

    public void Dispose()
    {
        foreach (var effect in _effects.Values)
            effect.Dispose();
        _effects.Clear();
    }
}
