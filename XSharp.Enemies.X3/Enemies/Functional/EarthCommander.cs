using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;

namespace XSharp.Enemies.X3;

/// <summary>X3 event 06, $07:995D. The rotor is an independent damage receiver.</summary>
public sealed class EarthCommander : EarthCommanderReceiver, IX3TaskActor, INativeRecoilContact
{
    // $04:CD74 posts the late body hit. X keeps the movement just
    // submitted and consumes the recoil on the next player visit.
    public OriginalGame RecoilGame => OriginalGame.X3;
    public bool DefersPlayerRecoil => UsesNativeTerrain;

    internal ushort BodyPage => CameraEventSlotAddress;
    X3TaskActor IX3TaskActor.Visit => new(6, phase switch { Phase.Hover => 0, Phase.Fall => 4, Phase.Run => 6, _ => 2 },
        volley, Stage: phase switch { Phase.Brake => 1, Phase.Wait => 2, Phase.Rise => 3, _ => 0 })
    {
        CommanderReleasing = exit is Exit.Offscreen or Exit.Release,
        Flight = new((ushort)homeY, (byte)(clockwise ? 0 : 1), (byte)angle, (byte)turnDelay, (byte)wait)
    };

    // $07:9983, $07:9B18 and $07:9B46..9B51
    public override bool IgnoresTriadThunderField => phase != Phase.Run || (UsesNativeTerrain ? unsupported : !Landed);
    private bool UsesNativeTerrain => SpawnOnCameraColumn || Engine.UseOriginalObjectSlots;

    public static EnemyDefinition Data { get; } = new(typeof(EarthCommander),
        new(EnemyMotion.Fly, EnemyAttack.Horizontal, Health: 5, Damage: 2), nativeAnimation: true);

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.CallPrecacheAction<EarthCommanderRotor>();
        Engine.CallPrecacheAction<EarthCommanderArc>();
        Engine.CallPrecacheAction<EarthCommanderFragment>();
    }

    private enum Phase { Hover, Sweep, Brake, Wait, Rise, Fall, Run }
    private Phase phase;
    private EntityReference<EarthCommanderRotor> rotor;
    private int homeY, vx, vy, volley, angle, turnDelay, wait, wallDelay;
    private bool clockwise;
    [NamedSnapshotOnly] private bool unsupported;
    private enum Exit { None, Shatter, Blast, Release, Offscreen, BombReleased }
    private Exit exit;
    internal override bool Retiring => exit != Exit.None;
    internal bool StreamedBody => SpawnOnCameraColumn && CameraEventSlotAddress != 0;
    internal bool Flying => phase is not (Phase.Fall or Phase.Run);

    protected override void OnSpawn()
    {
        base.OnSpawn();
        phase = Phase.Hover;
        exit = Exit.None;
        homeY = Origin.Y.Floor();
        vx = angle = turnDelay = wait = wallDelay = 0;
        vy = -0xD0;
        volley = 8;
        clockwise = true;
        unsupported = false;
        Velocity = Speed();
        Pose(0);
        rotor = null;
        if (!X3ProjectileSlots.TryCreate(Origin, out EarthCommanderRotor propeller)) return;
        propeller.Owner = Engine.Entities.GetReferenceTo(this);
        rotor = Engine.Entities.GetReferenceTo(propeller);
        propeller.Spawn();
    }

    private Vector Speed() => new(FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(vy));

    protected override void QueueDefeat() => exit = Exit.Shatter;

    // A missing bomb changes mode on the body's next visit. The normal
    // shatter and release still run on separate visits with the original HP.
    protected override void OnParasiticBombReleased() => exit = Exit.BombReleased;

    protected override void OnDeath()
    {
        if (rotor?.Target is { IsParasitized: true } attached) attached.Kill();
        base.OnDeath();
    }

    protected override bool OnBreak() => exit is Exit.None or Exit.Release && base.OnBreak();

    protected override void OnExplode()
    {
        if (exit != Exit.Release) base.OnExplode();
    }

    protected override void DropItems()
    {
        if (exit != Exit.Release) base.DropItems();
    }

    protected override void UpdateController()
    {
        // $07:9971..99B2 initializes a streamed body and allocates its
        // rotor. The first hover step and volley decrement belong to mode 02.
        if (StreamedBody && FrameCounter <= 1)
        {
            Visible = FrameCounter != 0;
            if (!Visible) return;
        }

        // $07:9B5E distinguishes weapon defeat, the end of the run and
        // silent retirement. The blast and release never share a dispatch.
        if (Retiring)
        {
            if (exit == Exit.BombReleased) exit = Exit.Shatter;
            else if (exit == Exit.Offscreen) RetireForProximity();
            else if (exit == Exit.Release) Break();
            else
            {
                Visible = false;
                if (exit == Exit.Shatter) EarthCommanderFragment.Emit(this);
                Engine.EmitX3SmallExplosion(Origin, GetType().FullName);
                exit = Exit.Release;
            }
            return;
        }
        if (Stunned)
        {
            if (rotor?.Target is { MarkedToRemove: false, Retiring: false } attached)
                attached.FollowBody(Origin);
            if (AdvanceStun()) exit = Exit.Offscreen;
            return;
        }
        if (Flying)
        {
            Fly();
            if (rotor?.Target is { MarkedToRemove: false } propeller)
            {
                propeller.FollowBody(Origin);
                if (propeller.Retiring) LoseRotor();
            }
            else if (rotor is not null)
                LoseRotor();
        }
        else
            MoveOnGround();

        if (MarkedToRemove) return;
        // $07:9BC9 runs even in the grounded states. Its regular arcs cancel
        // themselves once the owner switches to the post-rotor routines.
        if (volley == 0)
        {
            Fire(Origin);
            volley = 23;
        }
        else
            volley--;
        AdvancePose();
        CheckContacts();
        if (!Retiring && Engine.UseOriginalObjectSlots && KillOnOffscreen && !Submitted)
        {
            exit = Exit.Offscreen;
            Visible = CheckTouchingEntities = false;
            HitResponse = HitResponse.IGNORE;
        }
    }

    private void Fly()
    {
        switch (phase)
        {
            case Phase.Hover:
                Origin += Velocity;
                // $07:9C9D checks home minus current, $02:DA99 player minus body.
                if (homeY - Origin.Y.Floor() is >= -48 and < 48) return;
                // $07:9A19 skips the sweep for negative native VY. This
                // engine stores positive Y downward, before the reversal below.
                if (vy <= 0 && Engine.Player is { } player)
                {
                    int distance = player.Origin.X.Floor() - Origin.X.Floor();
                    if (distance is >= -64 and < 64)
                    {
                        clockwise = distance > 0;
                        angle = clockwise ? 8 : 24;
                        turnDelay = 6;
                        phase = Phase.Sweep;
                    }
                }
                vy = -vy;
                break;
            case Phase.Sweep:
                // Movement consumes the previous speed before reading the next pair.
                Origin += Velocity;
                vx = Component(angle);
                vy = -Component(angle + 8);
                if (turnDelay > 0)
                {
                    turnDelay--;
                    break;
                }
                turnDelay = 6;
                if (angle == 16)
                {
                    clockwise = !clockwise;
                    wait = 40;
                    phase = Phase.Brake;
                }
                else
                    angle = (angle + (clockwise ? 1 : -1)) & 31;
                break;
            case Phase.Brake:
            case Phase.Rise:
                vy -= 0x10;
                Origin += Speed();
                if (phase == Phase.Brake && vy <= 0)
                    phase = Phase.Wait;
                else if (phase == Phase.Rise && vy <= -0x1D0)
                {
                    angle = 0;
                    turnDelay = 6;
                    phase = Phase.Sweep;
                }
                break;
            case Phase.Wait:
                if (wait == 0)
                    phase = Phase.Rise;
                else
                    wait--;
                break;
        }
        Velocity = Speed();
    }

    // $06:E20E has 32 signed 8.8 vectors. Mirror one quadrant and use
    // the same values shifted by a quarter turn for the vertical component.
    private static int Component(int angle)
    {
        ReadOnlySpan<int> quadrant = [0, 99, 195, 284, 361, 425, 472, 501, 512];
        int index = angle & 15;
        return quadrant[index > 8 ? 16 - index : index] * ((angle & 16) != 0 ? -1 : 1);
    }

    private void LoseRotor()
    {
        phase = Phase.Fall;
        ContactDamage += 1;
        Direction = Engine.Player is { } player && player.Origin.X < Origin.X ? Direction.RIGHT : Direction.LEFT;
        vx &= ~255;
        Velocity = Speed();
        wallDelay = 0;
        wait = 80;
        CheckCollisionWithWorld = true;
        LaunchPair(rotating: true);
        Pose(2);
    }

    private void QueueBlast()
    {
        if (Engine.UseOriginalObjectSlots)
        {
            exit = Exit.Blast;
            CheckTouchingEntities = false;
            HitResponse = HitResponse.IGNORE;
        }
        else Break();
    }

    // $07:9BA8 checks support both before applying gravity and after moving.
    // $06:BCD3 supplies the same eight-pixel extent and four-pixel inset
    // for both calls. A previous landing enables the extra floor reach.
    private (bool Before, bool After, bool Wall) MoveAndProbe()
    {
        if (UsesNativeTerrain && CheckCollisionWithWorld)
        {
            var layout = Engine.World.ForegroundLayout;
            var box = GetCollisionBox();
            int ahead = phase == Phase.Run && !unsupported ? 4 : 0;
            var start = X3ProjectileTerrain.Probe(layout, Origin, Origin, box, 4, vy < 0, ahead);
            bool supported = (start.Flags & 4) != 0;
            int vertical = vy + (supported ? 0 : 64);
            var delta = start.Position - Origin + new Vector(FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(vertical));
            var end = X3ProjectileTerrain.ProbeBothAxes(layout, Origin, delta, box, 4, ahead);
            if (!start.NeedsCollider && !end.NeedsCollider)
            {
                vy = vertical;
                Origin = end.Position;
                return (supported, (end.Flags & 4) != 0, (end.Flags & 3) != 0);
            }
        }

        // Keep the world collider for custom movement and special surfaces.
        bool before = Landed;
        if (!before) vy += 64;
        Velocity = Speed();
        MoveWithTerrain();
        return (before, Landed, vx < 0 ? BlockedLeft : BlockedRight);
    }

    private void MoveOnGround()
    {
        if (phase == Phase.Run)
        {
            if (wallDelay > 0) wallDelay--;
            if (wallDelay < 0 || --wait == 0 || homeY - Origin.Y.Floor() is < -128 or >= 128)
            {
                QueueBlast();
                return;
            }
            vx = System.Math.Clamp(vx + (vx < 0 ? -32 : 32), -512, 512);
        }

        var contact = MoveAndProbe();
        unsupported = !contact.After;
        if (contact.After) vy = 0;
        if (phase == Phase.Fall)
        {
            if (contact.After)
            {
                vx = Engine.Player is { } player && player.PixelOrigin.X > PixelOrigin.X ? 32 : -32;
                phase = Phase.Run;
            }
            else if (contact.Before && UsesNativeTerrain)
                QueueBlast();
        }
        else if (contact.Wall)
        {
            if (wallDelay != 0)
                wallDelay = -1;
            else
            {
                wallDelay = 4;
                vx = -vx;
                Direction = Direction == Direction.LEFT ? Direction.RIGHT : Direction.LEFT;
            }
        }
        Velocity = Speed();
    }

    protected override void Fire(Vector target) => LaunchPair(rotating: false);

    private void LaunchPair(bool rotating)
    {
        for (int i = 0; i < 2; i++)
        {
            if (!X3ProjectileSlots.TryCreate(Origin, out EarthCommanderArc arc)) continue;
            arc.Owner = Engine.Entities.GetReferenceTo(this);
            arc.Rotating = rotating;
            arc.Mirrored = i == 0;
            arc.Spawn();
        }
        PlayNativeSound(0x13, "Earth Commander volley launch");
    }

    protected override Box GetHitbox() => new(-8, -8, 16, 16);
    protected override Box GetCollisionBox() => GetHitbox();
}
