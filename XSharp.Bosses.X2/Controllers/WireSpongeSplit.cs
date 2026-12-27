using XSharp.Engine.Collision;
using Clock = XSharp.Bosses.X2.WireSpongeAnimation;

namespace XSharp.Bosses.X2;

/// <summary>Wire Sponge's $0B finishing hit, from $04:A757 through the shared explosion.
/// The body continues drifting while the shared explosion runs.</summary>
[XSharp.Serialization.Serializable]
public sealed class WireSpongeSplit
{
    private enum Phase { Start, Freeze, Release, Fall, Settle, Cut, Drift, Handoff, Explosion }

    private Phase phase;
    private int timer, horizontal, upward;
    private readonly WireSpongeContact.Shape shape;
    private int debrisTicks = -1, debrisYRaw;
    private int fragmentAge, fragmentScript;

    public int XRaw { get; private set; }
    public int YRaw { get; private set; }
    public int X => XRaw >> 8;
    public int Y => YRaw >> 8;
    public bool FacingRight { get; }
    public int Animation { get; private set; } = 0x12;
    public int AnimationAge { get; private set; }
    public int Pose => Clock.Pose(Animation, AnimationAge);
    public bool Exploding => phase == Phase.Explosion;
    internal bool Opening => phase == Phase.Start;
    public byte Cue => 0;

    public bool SpawnDebris { get; private set; }
    public int DebrisX { get; private set; }
    public int DebrisY => debrisYRaw >> 8;

    public bool SpawnFragment { get; private set; }
    public int FragmentX { get; private set; }
    public int FragmentY { get; private set; }
    public int FragmentPose => fragmentScript == 0 ? -1 : Clock.Pose(fragmentScript, fragmentAge);

    public WireSpongeSplit(WireSpongeControl body)
    {
        XRaw = body.XRaw;
        YRaw = body.YRaw;
        FacingRight = body.FacingRight;
        horizontal = unchecked((short)-body.VelocityX);
        shape = body.CurrentShape;
    }

    // $01:F0E1 chooses complementary draw phases for consecutive small slots.
    public int DebrisPose(int index) =>
        debrisTicks > 0 && (debrisTicks & 1) == index ? Clock.Pose(0x14 + index, 0) : -1;

    /// <summary>Returns true only on the first handoff to the explosion service.</summary>
    public bool Advance(Func<int, int, CollisionData> materialAt)
    {
        SpawnDebris = SpawnFragment = false;
        if (debrisTicks >= 0)
        {
            // $00:D813 checks visibility before $00:D919 integrates the step.
            if (DebrisY - (Y & 0x1F00) >= 288)
                debrisTicks = -1;
            else
                debrisYRaw += ++debrisTicks * 0x40;
        }
        if (fragmentScript == 0x1C)
            fragmentAge = Clock.Advance(fragmentScript, fragmentAge);

        bool handoff = false;
        switch (phase)
        {
            case Phase.Start:
                // $2A:BFE7 starts the hold, then $2A:BFFC counts down on later updates.
                timer = 60;
                phase = Phase.Freeze;
                return false;

            case Phase.Freeze:
                if (--timer == 0)
                    phase = Phase.Release;
                return false;

            case Phase.Release:
                // $04:A78D sees the phase written by the last hold visit.
                // $04:A79A branches to $A7A1 on this same dispatch.
                phase = Phase.Fall;
                goto case Phase.Fall;

            case Phase.Fall:
                upward = unchecked((short)(upward - 0x40));
                XRaw = (XRaw + horizontal) & 0xFFFFFF;
                YRaw = (YRaw - upward) & 0xFFFFFF;
                var hit = WireSpongeTerrain.ResolveProjectile(XRaw, YRaw, horizontal, upward,
                    WireSpongeContact.CollisionBox(shape, FacingRight), 4, true, materialAt);
                if (hit.CorrectedX is ushort x)
                    XRaw = (x << 8) | (XRaw & 255);
                if (hit.CorrectedY is ushort y)
                    YRaw = (y << 8) | (YRaw & 255);
                if (hit.Wall)
                    horizontal = 0;
                if (hit.Floor)
                {
                    upward = 0;
                    Select(0);
                    timer = 30;
                    phase = Phase.Settle;
                }
                break;

            case Phase.Settle:
                if (--timer == 0)
                {
                    phase = Phase.Cut;
                    Select(0x18);
                    SpawnDebris = true;
                    DebrisX = X;
                    debrisYRaw = Y << 8;
                    debrisTicks = 0;
                }
                return false;

            case Phase.Cut:
                if (Clock.Terminal(Animation, AnimationAge))
                {
                    Select(0x1A);
                    horizontal = FacingRight ? -0x10 : 0x10;
                    SpawnFragment = true;
                    FragmentX = X;
                    FragmentY = Y;
                    fragmentScript = 0x19;
                    timer = 60;
                    phase = Phase.Drift;
                }
                break;

            case Phase.Drift:
                if (--timer == 0)
                {
                    Select(0x1B);
                    fragmentScript = 0x1C;
                    phase = Phase.Handoff;
                }
                XRaw = (XRaw + horizontal) & 0xFFFFFF;
                break;

            case Phase.Handoff:
            case Phase.Explosion:
                handoff = phase == Phase.Handoff;
                phase = Phase.Explosion;
                XRaw = (XRaw + horizontal) & 0xFFFFFF;
                break;
        }

        AnimationAge = Clock.Advance(Animation, AnimationAge);
        return handoff;
    }

    private void Select(int script)
    {
        Animation = script;
        AnimationAge = 0;
    }
}
