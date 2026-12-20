using XSharp.Engine.Collision;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using KindId = XSharp.Bosses.X3.VoltCatfishProjectile;
using Signal = XSharp.Bosses.X3.VoltCatfishSignal;

namespace XSharp.Bosses.X3;

/// <summary>X3 projectile $27, $08:AE6A. Construction consumes the initialization dispatch.
/// The caller supplies the original $3A index and one low byte per successful pulse RNG draw.</summary>
[XSharp.Serialization.Serializable]
public sealed class VoltCatfishProjectileControl
{
    public enum Phase { Outbound, Rising, AtWall, Returning, Waiting, Attached, Pulsing, Retiring, Retired }
    public const int Group = 0xAF;
    public KindId Kind { get; private set; }
    public int Index { get; private set; }
    public Phase State { get; private set; }
    public Vector Origin { get; private set; }
    public Vector Velocity { get; private set; }
    public bool FacingRight { get; private set; }
    public int Timer { get; private set; }
    public bool Visible { get; private set; }
    public bool Retired => State == Phase.Retired;
    public bool Retiring => State == Phase.Retiring;
    public int RadiusX => 6;
    public int RadiusY => Kind is KindId.Finisher or KindId.ChargePair ? 24 : 6;
    public int ContactDamage => Kind switch { KindId.Finisher => 6, KindId.ChargePair => 4, _ => 2 };
    public int Health { get; private set; }
    public int Receiver => 0x16;
    public int Script { get; private set; }
    public int Age { get; private set; }

    // $3F:BB4B. Every record used here lasts two script advances.
    private static ReadOnlySpan<byte> Poses(int script) => script switch
    {
        0 => [2, 5, 3, 5, 4, 5],
        1 => [6, 7, 8, 7],
        2 => [9, 13, 17, 12, 10, 14, 15, 13, 11, 12, 16, 14],
        3 => [18, 19],
        4 => [20, 21],
        5 => [22, 23],
        8 => [34, 35, 36, 28, 29, 30],
        9 => [31, 32, 33],
        11 => [34, 35, 37, 38],
        _ => throw new ArgumentOutOfRangeException(nameof(script))
    };

    public int Pose => Poses(Script)[Age / 2];

    public VoltCatfishProjectileControl() { }

    public VoltCatfishProjectileControl(KindId kind, int index, Vector origin, bool facingRight, Func<int> random)
    {
        Kind = kind;
        Index = index;
        FacingRight = facingRight;
        Origin = origin.RoundToFloor();
        Health = ContactDamage;
        int sign = facingRight ? 1 : -1;
        switch (kind)
        {
            case KindId.Single:
            case KindId.FirstVolley:
            case KindId.SecondVolley:
                // $06:F00D/F019. Vertical velocity is stored even for X-only movement.
                Origin += (24 * sign, kind == KindId.Single ? 16 : -24);
                Velocity = (3 * sign, index switch { 0 => 0, 1 => 1, _ => -1 });
                Timer = 40;
                Script = kind switch { KindId.Single => 0, KindId.FirstVolley => 1, _ => 3 };
                break;
            case KindId.Finisher:
                Origin += (index == 0 ? -8 * sign : 8 * sign, -16);
                Script = 4;
                State = Phase.Waiting;
                break;
            case KindId.Pulse:
                // $08:AF4A and $06:F027. The low bytes are unsigned, including for a negative high byte.
                ReadOnlySpan<int> x = [-5, -4, -3, -2, 2, 3, 4, 5];
                ReadOnlySpan<int> y = [4, 5, 6, 7, 7, 6, 5, 4];
                int i = random() & 7;
                Velocity = (FixedSingle.FromSubpixels(256 * x[i] + (random() & 255)),
                    FixedSingle.FromSubpixels(-256 * y[i] - (random() & 255)));
                Origin += (0, -24);
                Script = 11;
                State = Phase.Pulsing;
                break;
            case KindId.ChargePair:
                Health = 32;
                Script = 8;
                State = Phase.Attached;
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(kind));
        }
    }

    /// <summary>Weapon returns accepted damage to this charge column. The host latches
    /// returned signals for the owner's next update and handles player damage immunity.</summary>
    public Signal Advance(Vector camera, VoltCatfishControl owner, Func<int, int, CollisionData> materialAt,
        Action<VoltCatfishProjectileControl>? touch = null, Func<VoltCatfishProjectileControl, int>? weapon = null)
    {
        if (Retired || Retiring)
        {
            Visible = false;
            State = Phase.Retired;
            return Signal.None;
        }
        // $08:AFC3. Stagger leaves the single shot alive.
        if (owner.Phase == VoltCatfishPhase.Defeated ||
            (Kind != KindId.Single && owner.Phase is VoltCatfishPhase.StunStart or VoltCatfishPhase.Stunned))
        {
            State = Phase.Retiring;
            return Signal.None;
        }

        Signal signal = Signal.None;
        switch (State)
        {
            case Phase.Outbound:
                signal = Outbound(materialAt);
                break;
            case Phase.AtWall:
                if (Kind == KindId.SecondVolley)
                {
                    signal = Signal.Second;
                    State = Phase.Retiring;
                }
                else if (owner.Phase == VoltCatfishPhase.Pull)
                {
                    Velocity = (-Velocity.X, Velocity.Y);
                    Timer = 10;
                    Select(2);
                    State = Phase.Returning;
                }
                break;
            case Phase.Returning:
                if (Timer != 0)
                    Timer--;
                else if (ReturnTo(owner.Origin))
                {
                    signal = Signal.Finish;
                    State = Phase.Retiring;
                }
                break;
            case Phase.Waiting:
                // $08:B0D9 reads the owner's animation flags after its script advance.
                if (owner.Animation == 12 && owner.AnimationAge is >= 12 and < 24)
                {
                    Velocity = (0, -3);
                    Select(5);
                    State = Phase.Rising;
                }
                break;
            case Phase.Rising:
                Origin += (0, Velocity.Y);
                if (Kind == KindId.Single)
                {
                    var hit = VoltCatfishTerrain.ResolveProjectile(Origin, (0, Velocity.Y), Kind, materialAt);
                    Origin = hit.Position;
                    if (hit.Ceiling) State = Phase.Retiring;
                }
                else if (!Visible)
                    State = Phase.Retiring;
                break;
            case Phase.Attached:
                Origin = owner.Origin.RoundToFloor() + (Index == 0 ? -40 : 40, 0);
                FacingRight = false;
                if (owner.Phase is VoltCatfishPhase.Idle or VoltCatfishPhase.IdleStart)
                {
                    State = Phase.Retiring;
                    break;
                }
                if (Script == 8 && Age == 10) Select(9);
                if (Visible && weapon != null)
                {
                    Health = System.Math.Max(0, Health - weapon(this));
                    if (Health == 0) State = Phase.Retiring;
                }
                break;
            case Phase.Pulsing:
                Velocity += (0, FixedSingle.FromSubpixels(64));
                Origin += Velocity;
                // $08:B149 performs its own pass before the shared $08:AFE6 tail.
                if (Visible) touch?.Invoke(this);
                Refresh(camera);
                Animate();
                if (!Visible) State = Phase.Retiring;
                break;
        }

        Refresh(camera);
        if (Visible && Health > 0) touch?.Invoke(this);
        Animate();
        return signal;
    }

    private Signal Outbound(Func<int, int, CollisionData> materialAt)
    {
        Vector motion = Kind == KindId.Single ? new Vector(Velocity.X, 0) : Velocity;
        var hit = VoltCatfishTerrain.ResolveProjectile(Origin + motion, motion, Kind, materialAt);
        Origin = hit.Position;
        if (Kind == KindId.Single)
        {
            if (hit.Wall)
            {
                Velocity = (Velocity.X, -3);
                State = Phase.Rising;
            }
        }
        else if (hit.Wall)
        {
            State = Phase.AtWall;
            return Signal.First;
        }
        else if (hit.Grounded || (Timer != 0 && --Timer == 0))
            Velocity = (Velocity.X, 0);
        return Signal.None;
    }

    private bool ReturnTo(Vector owner)
    {
        // $08:B170 subtracts only the low bytes. Y correction never gates the X acknowledgement.
        Origin += (Velocity.X, 0);
        int dy = (Origin.Y.Floor() & 255) - (owner.Y.Floor() & 255);
        if (System.Math.Abs(dy) >= 4)
            Origin += (0, (sbyte)dy < 0 ? 1 : -1);
        return System.Math.Abs((Origin.X.Floor() & 255) - (owner.X.Floor() & 255)) < 8;
    }

    private void Select(int script)
    {
        Script = script;
        Age = 0;
    }

    private void Animate() => Age = (Age + 1) % (Poses(Script).Length * 2);

    private void Refresh(Vector camera)
    {
        int x = Origin.X.Floor() - camera.X.Floor();
        int y = Origin.Y.Floor() - camera.Y.Floor();
        Visible = x is >= -32 and < 288 && y is >= -32 and < 256;
    }
}
