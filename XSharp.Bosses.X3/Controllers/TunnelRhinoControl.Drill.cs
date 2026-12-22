using XSharp.Math.Fixed;
using Vector = XSharp.Math.Fixed.Geometry.Vector;

namespace XSharp.Bosses.X3;

public sealed partial class TunnelRhinoControl
{
    public enum DrillKind { Line, Spread, Carry }
    public enum DrillEffect { None, Pulse, MovePlayer, Release, Retire }

    public readonly record struct DrillInput
    {
        public bool OwnerDefeated { get; init; }
        public bool Offscreen { get; init; }
        public bool Ground { get; init; }
        public bool Wall { get; init; }
        public bool Terrain { get; init; }
        public Vector Correction { get; init; }
        public bool DestroyedByHit { get; init; }
        public Func<Drill, Terrain>? ProbeTerrain { get; init; }
        public Func<Drill, bool>? ResolveHit { get; init; }
    }

    /// <summary>Projectile 26, $08:AB9B. A Release result decrements the
    /// owner's drill count. Carry and owner-defeat removal bypass that path.</summary>
    [XSharp.Serialization.Serializable]
    public sealed class Drill
    {
        private enum Step { Created, Init, Separate, Travel, Embedded, Carry, Removed }

        public DrillKind Kind { get; private set; }
        public int Number { get; private set; }
        public Vector Origin { get; internal set; }
        public Vector Velocity => (FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(-vy));
        public bool FacingRight => right;
        public bool Initialized => step is Step.Separate or Step.Travel or Step.Embedded or Step.Carry;
        public int Selector { get; private set; }
        public int SelectorAge { get; private set; }
        public int Pose => GetFrame(Selector, SelectorAge);
        public int Health { get; private set; }
        public int Receiver => 0x0D;
        public int ContactDamage => Initialized && Kind != DrillKind.Carry ? 4 : 0;
        public bool PulseRequested { get; private set; }
        public bool Removed => step == Step.Removed;

        private bool right;
        private Step step;
        private int vx, vy, separate, wait, pulse;

        public Drill() { }

        public Drill(DrillKind kind, int number, Vector origin, bool facingRight)
        {
            Kind = kind;
            Number = number;
            Origin = origin.RoundToFloor();
            right = facingRight;
        }

        public DrillEffect Tick(DrillInput input = default)
        {
            PulseRequested = false;
            if (Removed)
                return DrillEffect.None;
            if (step == Step.Created)
            {
                step = Step.Init;
                return DrillEffect.None;
            }
            if (input.OwnerDefeated)
                return Remove(false);

            switch (step)
            {
                case Step.Init:
                    Initialize();
                    if (Kind == DrillKind.Carry)
                        return DrillEffect.None;
                    break;
                case Step.Separate:
                    if (separate != 0)
                    {
                        separate--;
                        Origin += Velocity;
                    }
                    else if (--wait == 0)
                    {
                        vy = 0;
                        Selector = 12;
                        SelectorAge = 0;
                        step = Step.Travel;
                    }
                    break;
                case Step.Travel:
                    if (Kind == DrillKind.Line && vx is not (1024 or -1024))
                        vx += right ? 64 : -64;
                    var contact = MoveAndProbe(input);
                    if (contact.Ground || contact.Wall || contact.Ceiling)
                    {
                        if (Kind == DrillKind.Line)
                            vx = right ? 0x50 : -0xB0;
                        else
                        {
                            // $08:AE47 shifts the native, positive-up Y register.
                            vx >>= 2;
                            vy >>= 2;
                        }
                        step = Step.Embedded;
                    }
                    break;
                case Step.Embedded:
                    Origin += Velocity;
                    if (input.Offscreen)
                    {
                        // $08:AE02 returns through the caller to $04:B94A.
                        SelectorAge = AdvanceSelector(Selector, SelectorAge);
                        return Remove(true);
                    }
                    // $08:ACE6/$08:ADFB emit $73 before the common weapon test.
                    PulseRequested = (pulse++ & 31) == 0;
                    break;
                case Step.Carry:
                    vy = unchecked((short) (vy - 64));
                    var carry = MoveAndProbe(input);
                    if (carry.Ground)
                        return Remove(false);
                    if (carry.Wall)
                        vx = 0;
                    return DrillEffect.MovePlayer;
            }
            // $04:CB74 reads the preceding visibility flag. $04:B94A runs only
            // after the hit path has returned without destroying this slot.
            if (input.DestroyedByHit || !input.Offscreen && input.ResolveHit?.Invoke(this) == true)
            {
                Health = 0;
                return Remove(true);
            }
            SelectorAge = AdvanceSelector(Selector, SelectorAge);
            return PulseRequested ? DrillEffect.Pulse : DrillEffect.None;
        }

        private Terrain MoveAndProbe(DrillInput input)
        {
            Origin += Velocity;
            var contact = input.ProbeTerrain?.Invoke(this)
                ?? new Terrain(input.Ground, input.Wall, input.Correction, input.Terrain);
            Origin += contact.Correction;
            return contact;
        }

        private void Initialize()
        {
            switch (Kind)
            {
                case DrillKind.Line:
                    Origin += (right ? 46 : -46, AddLow(Origin.Y.Floor(), -8) - Origin.Y.Floor());
                    separate = Number == 3 ? 0 : 16;
                    wait = Number == 3 ? 160 : 96;
                    vy = Number switch { 1 => -256, 2 => 256, _ => 0 };
                    Health = 18;
                    Selector = 15;
                    step = Step.Separate;
                    break;
                case DrillKind.Spread:
                    // $86:EFD6, $86:EFE7 and the velocity pairs at $86:E18E.
                    if (Number != 1)
                        right = false; // $08:AD8F clears bit 6 for both diagonal scripts.
                    (int x, int y, vx, vy) = Number switch
                    {
                        3 => (-18, -24, -361, 361),
                        2 => (14, -24, 361, 361),
                        _ => (right ? 40 : -40, -8, right ? 512 : -512, 0)
                    };
                    Origin += (x, y);
                    Health = 16;
                    Selector = 11 + Number;
                    step = Step.Travel;
                    break;
                case DrillKind.Carry:
                    vx = right ? 256 : -256;
                    vy = 1024;
                    step = Step.Carry;
                    break;
            }
        }

        private DrillEffect Remove(bool release)
        {
            step = Step.Removed;
            return release ? DrillEffect.Release : DrillEffect.Retire;
        }
    }
}
