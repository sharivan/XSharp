namespace XSharp.Gameplay.X2;

internal sealed partial class X2WeatherTransition
{
    // The original $7F:CD90 ring has a current entry even with no successor.
    // The compact low-weather model can be promoted on the first high region
    // or orb hit. An import without the upper bank cannot recover this ring.
    [XSharp.Serialization.NamedSnapshotOnly] private bool lowMemoryImport;
    [XSharp.Serialization.NamedSnapshotOnly] private byte[]? commands;
    [XSharp.Serialization.NamedSnapshotOnly] private byte head, tail;
    [XSharp.Serialization.NamedSnapshotOnly] private byte brightness, interval;
    [field: XSharp.Serialization.NamedSnapshotOnly] internal bool LightningBlocked { get; private set; }

    // BG3 shares the owner's two coordinate words. $07:FACC clears
    // only the horizontal word on entry. The previous vertical byte
    // survives a direct bridge and is zero after the low sky program.
    [field: XSharp.Serialization.NamedSnapshotOnly] internal byte RainX { get; private set; }
    [field: XSharp.Serialization.NamedSnapshotOnly] internal byte RainY { get; private set; }
    [field: XSharp.Serialization.NamedSnapshotOnly] internal byte RainPalette { get; private set; }

    [XSharp.Serialization.NamedSnapshotOnly] private byte nextWave, fraction;
    [field: XSharp.Serialization.NamedSnapshotOnly] internal byte Wave { get; private set; }

    internal void SeedRain(byte y) => RainY = y;
    internal void SeedScroll(byte x, byte y) => (RainX, RainY) = (x, y);

    // Both bridges count down six changes. The high-band routine
    // holds nine through its last visit, before bridge 6 takes over.
    internal int DisplayBrightness => Action switch
    {
        4 => 9 + Transition,
        6 => Phase == 0 ? 9 : 15 - Transition,
        0 when Phase == 0 && published == 3 => 9,
        8 or 10 => 9,
        _ => 15
    };

    private void PublishRows(byte action)
    {
        if (action == 10)
        {
            int x = fraction + 32;
            fraction = unchecked((byte)x);
            RainX = unchecked((byte)(RainX + (x >> 8)));
        }
        // $07:FE93 uses the phase before decrementing the divider.
        Wave = nextWave;
        if (RowTimer == 1)
        {
            RowTimer = action == 10 ? (ushort)3 : (ushort)5;
            nextWave = (byte)((nextWave + 1) & 31);
        }
        else RowTimer = unchecked((ushort)(RowTimer - 1));
        Toggle ^= 1;
    }

    internal ushort RefreshBudget => refresh;
    internal byte[] Pending
    {
        get
        {
            if (commands == null) return [];
            byte[] result = new byte[((tail - head) & 15) + 1];
            for (int i = 0; i < result.Length; i++) result[i] = commands[(head + i) & 15];
            return result;
        }
    }

    private void ExpandQueue()
    {
        if (commands != null) return;
        commands = new byte[16];
        commands[head] = next;
        // During a fade-out the successor is already the head. A region
        // change on a previous visit can also have left one request behind.
        if (previousRegion != byte.MaxValue)
        {
            byte pending = previousRegion == 6 ? (byte)2 : (byte)0;
            if (pending != next) commands[++tail] = pending;
        }
    }

    // $07:FD27 refreshes the 600-visit budget even on a duplicate, full
    // ring or failure to reserve two consecutive entries across groups.
    internal void Request(byte code)
    {
        if (code is not (0 or 2 or 8 or 10))
            throw new ArgumentOutOfRangeException(nameof(code));
        if (unavailable) return;
        if (lowMemoryImport)
        {
            unavailable = true;
            return;
        }
        ExpandQueue();
        refresh = 600;
        byte last = commands![tail];
        if (last == code || last is 4 or 6 || ((tail + 1) & 15) == head) return;
        if (last >= 8 || code >= 8)
        {
            if (((tail + 2) & 15) == head) return;
            if (last < 8 || code < 8)
                Append(last < 8 ? (byte)4 : (byte)6);
        }
        Append(code);
    }

    private void Append(byte code)
    {
        tail = (byte)((tail + 1) & 15);
        commands![tail] = code;
    }

    private void AdvanceCommands(byte region, byte candidate, byte logicCounter,
        Func<bool>? acquireTransfer, Action? releaseTransfer)
    {
        ExpandQueue();
        previousLogic = logicCounter;
        if (refresh > 0) refresh--;
        if (region != previousRegion)
        {
            previousRegion = region;
            tail = commands![head] is 4 or 6 ? (byte)((head + 1) & 15) : head;
            Request(candidate);
        }
        else if (refresh == 0)
            Request(candidate);

        // $07:F7C3 advances the head before the outgoing program. The
        // successor comparison precedes the mask, so a head of 15 reads
        // the index itself instead of the command at index zero.
        if (Phase == 4 && Hold == 0 && head != tail)
        {
            byte successor = head == 15 ? head : commands![head + 1];
            head = (byte)((head + 1) & 15);
            if (successor != Action) Phase = 6;
        }
        if (Phase == 0)
        {
            Action = commands![head];
            Toggle = 0;
            Phase = 2;
            Hold = 20;
            switch (Action)
            {
                case 0:
                    published = 1;
                    Phase = 4;
                    break;
                case 2:
                    published = 0;
                    RainY = nextWave = 0;
                    RowTimer = 3;
                    Transition = 12;
                    break;
                case 4:
                case 6:
                    published = 1;
                    Transition = 6;
                    Hold = 60;
                    if (Action == 6) Phase = 4;
                    break;
                case 8:
                    published = 3;
                    RainX = fraction = 0;
                    LightningBlocked = true;
                    Transition = acquireTransfer?.Invoke() == true ? (byte)1 : (byte)0;
                    if (Transition == 0) Hold = 0;
                    brightness = 0;
                    interval = 1;
                    break;
                case 10:
                    published = 2;
                    nextWave = 0;
                    RowTimer = 3;
                    brightness = 0;
                    interval = 1;
                    break;
            }
        }

        // The active routine still owns its last row update when the
        // outgoing palette finishes and changes the next action.
        byte rowAction = Action;
        if (Phase == 6)
        {
            switch (Action)
            {
                case 0:
                case 4:
                    Phase = 0;
                    break;
                case 2:
                    if (Transition == 12) Action = Phase = 0;
                    else if ((logicCounter & 3) == 0) Transition++;
                    break;
                case 6:
                    if (Transition == 0) Action = Phase = 0;
                    else if ((logicCounter & 3) == 0) Transition--;
                    break;
                case 8:
                case 10:
                    if (Action == 8) LightningBlocked = true;
                    if (!AdvancePalette(false)) break;
                    if (Action == 8 && Transition != 0)
                    {
                        releaseTransfer?.Invoke();
                        LightningBlocked = false;
                    }
                    Action = Action == 10 ? (byte)6 : (byte)0;
                    Phase = 0;
                    break;
            }
        }
        else if (Phase == 2)
        {
            if (Action is 2 or 4)
            {
                if (Transition == 0) Phase = 4;
                else if ((logicCounter & 3) == 0) Transition--;
            }
            else if (AdvancePalette(true))
            {
                if (Action == 8) LightningBlocked = false;
                Phase = 4;
            }
        }
        if (Phase == 4 && Hold != 0) Hold--;
        if (Action == 8)
        {
            RainX = unchecked((byte)(RainX + 1));
            RainY = unchecked((byte)(RainY - 1));
        }
        if (Action == 2 || rowAction == 10) PublishRows(rowAction);
    }

    // The twelve channels change in parallel. Completion waits for the
    // first qualified visit with no remaining changes, in both directions.
    private bool AdvancePalette(bool entering)
    {
        if (--interval != 0) return false;
        interval = 2;
        RainPalette = brightness;
        if (brightness == (entering ? 15 : 0)) return true;
        brightness = (byte)(brightness + (entering ? 1 : -1));
        return false;
    }
}
