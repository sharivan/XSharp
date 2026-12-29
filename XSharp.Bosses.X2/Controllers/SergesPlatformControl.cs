namespace XSharp.Bosses.X2;

/// <summary>Role two checks the player on its previous surface. Its two
/// end receivers run before the new position and optional rider carry.</summary>
[XSharp.Serialization.Serializable]
public sealed class SergesPlatformControl
{
    public enum Phase { Setup, Active, Retiring, Finished }

    public readonly record struct Input(int BodyX, int BodyY, bool Locked, bool Traveling, bool Deploying, bool Retiring)
    {
        public Func<int, int, bool>? Surface { get; init; }
        public Action<int, int>? EndContact { get; init; }
        public Action<int, int>? Carry { get; init; }
    }

    public Phase State { get; private set; }
    public int X { get; private set; }
    public int Y { get; private set; }
    public X2HunterAnimation.Cursor Cursor { get; private set; }

    public void Advance(Input input, X2HunterAnimation bank)
    {
        if (State == Phase.Setup)
        {
            Cursor = bank.Select(7);
            State = Phase.Active;
            return;
        }
        if (State != Phase.Active)
        {
            State = Phase.Finished;
            return;
        }
        if (input.Retiring)
        {
            State = Phase.Retiring;
            return;
        }
        if (input.Deploying) Cursor = bank.Select(8);
        else if (input.Traveling) Cursor = bank.Select(7);

        int oldX = X, oldY = Y;
        bool riding = false;
        if (!input.Locked)
        {
            riding = input.Surface?.Invoke(X, Y - 1) == true;
            input.EndContact?.Invoke(X - 19, Y - 1);
            input.EndContact?.Invoke(X + 19, Y - 1);
        }
        X = input.BodyX;
        if (input.Locked) Y = input.BodyY + 28;
        if (riding) input.Carry?.Invoke(X - oldX, Y - oldY);
        Cursor = bank.Advance(Cursor);
    }
}

/// <summary>Role four follows the platform but polls the body for
/// retirement. The fire edge and the body action are sampled separately.</summary>
[XSharp.Serialization.Serializable]
public sealed class SergesShieldControl
{
    public readonly record struct Output(bool Submit = false, bool Scan = false, bool Pulse = false, bool Retire = false);

    public bool Initialized { get; private set; }
    public int X { get; private set; }
    public int Y { get; private set; }
    public int Remaining { get; private set; }
    public X2HunterAnimation.Cursor Cursor { get; private set; }

    public Output Advance(SergesPlatformControl platform, SergesControl body, X2HunterAnimation bank, int frame, bool pressed)
    {
        if (!Initialized)
        {
            Initialized = true;
            Cursor = bank.Select(12);
            return default;
        }
        X = platform.X;
        Y = platform.Y;
        if (pressed) Remaining = 70;
        if (body.State == SergesControl.Phase.Finished) return new(Retire: true);
        if (Remaining == 0 || --Remaining >= 60) return default;
        // The last active visit still writes zero, tests the receiver
        // and requests the fourth pulse before subsequent turns go idle.
        body.Armed = Remaining;
        return new(Submit: (frame & 1) != 0, Scan: true, Pulse: (Remaining & 15) == 0);
    }
}
