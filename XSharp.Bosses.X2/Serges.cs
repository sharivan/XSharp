using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using Phase = XSharp.Bosses.X2.SergesControl.Phase;

namespace XSharp.Bosses.X2;

/// <summary>Roaming Serges. The platform and its shield each consume
/// an additional type-three slot. The fortress tank has a different owner.</summary>
public sealed class Serges : X2HunterBody, IMovieActorState
{
    private EntityReference<X2HunterEncounter>? owner;
    private bool enterOnAllocation;
    private bool initialized;
    private int projection, slice;

    public X2HunterEncounter? Room => owner?.Target;
    public SergesControl Control { get; private set; } = new();
    public override bool InitializeInCurrentUpdate => enterOnAllocation;
    protected override string Bank => X2HunterArt.Serges;
    protected override int Receiver => Control.Receiver;
    protected override int BodyHealth => Control.Health;
    protected override byte ResolveResponse(int row, int column) => SergesTankContact.Response(row, column);
    protected override bool ApplyDamage(int amount) => Control.ReceiveAppliedDamage(amount);
    protected override Box GetHitbox() => new(-11, -17, 22, 34);
    protected override Box GetCollisionBox() => new(-15, -15, 30, 48);

    [Precache]
    internal static void Precache()
    {
        Engine.PrecacheEntityAssets<SergesEscort>();
        Engine.PrecacheEntityAssets<SergesProjectile>();
        Engine.PrecacheNativeSoundContext(OriginalGame.X2, "Overlay-61");
    }

    internal bool Bind(X2HunterEncounter source)
    {
        if (!Reserve()) return false;
        owner = Engine.Entities.GetReferenceTo(source);
        enterOnAllocation = NativeSlot == 0 || NativeSlot > source.NativeSlot;
        return true;
    }

    internal void PlayCue(byte id) => Engine.PlayNativeSound(SoundGame, id, "Serges", GetType().FullName,
        id >= 0x70 ? "Overlay-61" : "Common");

    protected override void OnSpawn()
    {
        base.OnSpawn();
        if (enterOnAllocation && Room is { } room) Enter(room);
    }

    private void Enter(X2HunterEncounter room)
    {
        var camera = room.RoomCamera;
        Control.Enter(camera.X.Floor(), camera.Y.Floor(), room.FirstMeeting(X2Hunter.Serges), X2HunterArt.Get(Engine, Bank));
        initialized = true;
        Publish();
        SergesEscort.RequestPlatform(this);
    }

    private void Scan()
    {
        PlaceWithoutCollision(Position(Control.X256, Control.Y256));
        Direction = Control.FacingRight ? Direction.RIGHT : Direction.LEFT;
        ScanWeapons();
    }

    private void Publish() =>
        ShowBody(Control.X256, Control.Y256, Control.Horizontal, Control.Upward, Control.FacingRight, Control.Cursor.Pose, Control.Flash);

    protected override void OnThink()
    {
        base.OnThink();
        if (Room is not { Alive: true, MarkedToRemove: false } room)
        {
            Kill();
            return;
        }
        if (!initialized)
        {
            Enter(room);
            return;
        }
        if (Engine.Player is not { Alive: true } player) return;
        var previous = Control.State;
        var step = Control.Advance(new(player.PixelOrigin.X.Floor(), static () => (byte)Engine.RNG.NextValue(), MaterialAt)
        {
            FirePressed = player.PressedShot,
            MessageOpen = room.Printing,
            WasVisible = InView(),
            Scan = Scan,
            Contact = () => ScanPlayer(player)
        }, X2HunterArt.Get(Engine, Bank));
        if (previous == Phase.Fill) DisplayHealth();
        if (step.Message is byte text) room.Say(text);
        if (step.StartFight) room.StartFight();
        if (step.Project)
        {
            projection = step.ProjectedAngle;
            slice = step.ProjectedSlice;
        }
        if (step.OpeningShot)
            SergesProjectile.Launch(this, SergesProjectileControl.Kind.Opening);
        if (step.Mine is int anchor)
            SergesProjectile.Launch(this, SergesProjectileControl.Kind.Mine, anchor: anchor);
        if (step.ShotAngle is int angle && SergesProjectile.Launch(this, SergesProjectileControl.Kind.Radial, angle: angle))
            PlayCue(0x76);
        if (step.Recover) room.Recover(X2Hunter.Serges);
        if (step.Freeze)
        {
            room.HoldPlayer();
            FreezeX2Defeat();
        }
        if (step.Release) room.ResumeWait();
        if (step.Done)
        {
            Visible = HealthHUD.Visible = false;
            Kill();
            return;
        }
        Publish();
    }

    object IMovieActorState.DescribeMovieActor() => new
    {
        dispatch = 0x56, role = 0, NativeSlot, initialized,
        phase = Control.State.ToString(), action = Control.Action.ToString(), Control.Step, Control.Cursor,
        Control.Timer, Control.Receiver, Control.Flash, Control.Angle, Control.Slice, Control.Rotating,
        projection, slice, Control.Armed, Control.Mines, Control.PlatformLocked
    };
}
