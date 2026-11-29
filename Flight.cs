namespace FlappyBird;

internal sealed class Gate(float x, int gapTop)
{
    public const int Width = 55;
    public const int Gap = 145;
    public float X = x;
    public int GapTop = gapTop;
    public bool Passed;
}

internal sealed class Flight
{
    public const int Width = 640, Ground = 362, BirdX = 100, BirdSize = 26;
    private float velocity;
    public float Y { get; private set; }
    public float Speed => Math.Min(5.5f, 2.6f + Score * 0.13f);
    public int Score { get; private set; }
    public bool Ended { get; private set; }
    public Gate[] Gates { get; } = [new(320, 105), new(570, 155)];

    public Flight() => Reset();

    public void Reset()
    {
        Y = 150;
        velocity = 0;
        Score = 0;
        Ended = false;
        for (int i = 0; i < Gates.Length; i++)
        {
            Gates[i].X = 320 + i * 250;
            Gates[i].GapTop = 105 + i * 50;
            Gates[i].Passed = false;
        }
    }

    public void Flap() => velocity = -6.1f;

    public void Step()
    {
        if (Ended) return;
        velocity += 0.34f;
        Y += velocity;
        Ended = Y < 0 || Y + BirdSize >= Ground;
        foreach (Gate gate in Gates)
        {
            gate.X -= Speed;
            float right = gate.X + Gate.Width;
            if (gate.X < BirdX + BirdSize && right > BirdX &&
                (Y < gate.GapTop || Y + BirdSize > gate.GapTop + Gate.Gap))
                Ended = true;
            if (!Ended && !gate.Passed && right <= BirdX)
            {
                gate.Passed = true;
                Score++;
            }
            if (right < 0)
            {
                gate.X = Gates.Max(other => other.X) + 250;
                gate.GapTop = Random.Shared.Next(55, 175);
                gate.Passed = false;
            }
        }
    }
}
