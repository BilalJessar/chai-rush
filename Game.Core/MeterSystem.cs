namespace Game.Core;

public sealed class MeterSystem
{
    public const int Capacity = 3;
    private static readonly TimeSpan Protection = TimeSpan.FromMilliseconds(1500);
    private TimeSpan _remaining;

    public int Cups { get; private set; } = Capacity;
    public bool Empty => Cups == 0;

    public void Update(TimeSpan elapsed, bool hit)
    {
        _remaining = elapsed >= _remaining ? TimeSpan.Zero : _remaining - elapsed;
        if (hit && !Empty && _remaining == TimeSpan.Zero)
        {
            Cups--;
            _remaining = Protection;
        }
    }
}
