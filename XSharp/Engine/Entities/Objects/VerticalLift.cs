using System;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Objects;

/// <summary>Boarding-controlled elevator. Travel is signed in screen coordinates.</summary>
[Entity("func_vertical_lift")]
public sealed class VerticalLift : Sprite, IPlayerSolidContactSource
{
    private Direction contact, vehicleContact;
    private EntityReference vehicle;
    private int home;
    private int? importedWeapons;
    private bool importedLock;
    private bool retiring;
    [XSharp.Serialization.NamedSnapshotOnly] private bool initializingDeck;
    private bool NativePlacement => SpawnOnCameraColumn && Engine.CurrentGame == OriginalGame.X3;

    // $07:E3F6 places the deck in list 6 alongside other enemies.
    protected override byte? OriginalObjectQueue => NativePlacement ? (byte)6 : base.OriginalObjectQueue;
    protected override int? ObjectSubmissionIndex => X3SubmissionOrder(CameraEventSlotAddress);

    [Property] public int Travel { get; set; }
    [Property] public bool Narrow { get; set; }
    [Property] public bool RequiresProgress { get; set; }
    [Property] public bool Locked { get; set; }
    public bool InTransit { get; private set; }
    internal bool MotorActive => InTransit || retiring;
    public bool Returning { get; private set; }
    public int Delay { get; private set; }
    private int HalfWidth => Narrow ? 18 : 32;
    protected override bool AutomaticallyRetireOffscreen => false;

    [Precache]
    internal static void Precache() => Engine.PrecacheEntityAssets<VerticalLiftMotor>();

    // $07:E3F0 selects one of four static deck poses from group $41.
    private void PresentDeck(int? retainedPose = null)
    {
        bool descending = (Travel > 0) != Returning;
        SetCurrentAnimationByName(Narrow ? "Narrow" : "Wide", retainedPose ?? ((InTransit ? 2 : 0) + (descending ? 1 : 0)));
        Animating = false;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        MirrorAnimationFromDirection = false;
        SpriteSheetName = nameof(VerticalLift);
        SetAnimationNames("Narrow", "Wide");
        InitialAnimationName = "Wide";
        KillOnOffscreen = true;
    }

    public override void Spawn()
    {
        base.Spawn();
        if (NativePlacement) Visible = false;
    }

    protected override void OnSpawn()
    {
        InitialAnimationName = Narrow ? "Narrow" : "Wide";
        base.OnSpawn();
        initializingDeck = NativePlacement;
        if (initializingDeck) Visible = false;
        home = ProximitySpawnOrigin.Y.Floor();
        InTransit = Returning = retiring = false;
        Delay = 0;
        PresentDeck();
        ClearContacts();
        Invincible = true;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
    }

    internal void ImportProgress(ReadOnlySpan<byte> ram)
    {
        int acquired = 0;
        for (int offset = 0x1FBC; offset < 0x1FCC; offset += 2)
            if ((ram[offset] & 0x40) != 0) acquired++;
        importedWeapons = acquired;
        importedLock = (ram[0x1FD8] & 0x30) != 0;
    }

    internal X3LiftWaitClock? WaitingClock(ushort page) =>
        !initializingDeck && !retiring && !InTransit && !Narrow && !Locked && importedWeapons is int count
            ? new(page, RequiresProgress, Returning, (byte)count, importedLock, (byte)Delay)
            : null;

    internal void RetireImportedLift() => RetireForProximity();

    internal void RestoreTrip(bool moving, bool returning, int delay, bool supportingPlayer, bool exiting,
        int? retainedPose = null, bool visible = true)
    {
        initializingDeck = false;
        retiring = exiting;
        Visible = visible && !retiring;
        InTransit = moving;
        Returning = returning;
        Delay = delay;
        PresentDeck(retainedPose);
        ClearContacts();
        contact = supportingPlayer ? Direction.DOWN : Direction.NONE;
    }

    private bool MayDepart()
    {
        if (Locked) return false;
        if (!RequiresProgress) return true;
        return importedWeapons is int acquired
            ? X3VerticalLiftControl.CanStart(true, acquired, importedLock)
            : Engine.VileStageAccessible();
    }

    public override FixedSingle GetGravity() => 0;
    protected override Box GetHitbox() => new(-HalfWidth, -8, 2 * HalfWidth, 16);
    protected override Box GetCollisionBox() => GetHitbox();

    public PlayerSolidContact GetPlayerSolidContact(Player player) => new(contact);

    private void ClearContacts()
    {
        contact = vehicleContact = Direction.NONE;
        vehicle = null;
    }

    public Direction GetVehicleContact(Sprite passenger) =>
        Alive && !MarkedToRemove && vehicle?.Target == passenger ? vehicleContact : Direction.NONE;

    private void ResolveVehicle(Player player)
    {
        foreach (var entity in Engine.Entities)
        {
            if (entity is not ILiftVehicle { AcceptsLiftContact: true } ||
                entity is not Sprite { Alive: true, MarkedToRemove: false, NoClip: false, CheckCollisionWithSolidSprites: true } armor)
                continue;
            var hit = X3VerticalLiftControl.VehicleContact(armor.Origin.X.Floor() - Origin.X.Floor(),
                armor.Origin.Y.Floor() - Origin.Y.Floor(), HalfWidth, player?.MountedVehicle == armor);
            if (hit.Side == Direction.NONE) continue;
            vehicle = Engine.Entities.GetReferenceTo(entity.Index);
            vehicleContact = hit.Side;
            if (hit.X != 0 || hit.Y != 0) armor.Origin += (hit.X, hit.Y);
            return; // The original has one vehicle slot.
        }
    }

    private void ResolveContact(Player player)
    {
        if (player is not { Alive: true, Dying: false, NoClip: false, IsCaptured: false, CheckCollisionWithSolidSprites: true }
            || player.MountedVehicle != null || player.PlayerSpawning || player.MarkedToRemove) return;
        bool dash = player.Dashing;
        var hit = X3VerticalLiftControl.Contact(player.Origin.X.Floor() - Origin.X.Floor(),
            player.Origin.Y.Floor() + (dash ? 5 : -1) - Origin.Y.Floor(), HalfWidth, dash);
        contact = hit.Side;
        if (hit.X != 0 || hit.Y != 0) player.Origin += (hit.X, hit.Y);
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (retiring)
        {
            RetireForProximity();
            return;
        }
        int y = Origin.Y.Floor();
        int relativeX = Origin.X.Floor() - Engine.Camera.Left.Floor();
        int relativeY = y - Engine.Camera.Top.Floor();
        // $07:E3F0 selects the deck pose without submitting it. From
        // $07:E450 onward the draw window is checked before movement.
        if (NativePlacement)
        {
            bool draw = !initializingDeck && X3VerticalLiftControl.CanDraw(relativeX, relativeY);
            if (Visible != draw) Visible = draw;
            initializingDeck = false;
        }
        if (KillOnOffscreen && X3VerticalLiftControl.Outside(relativeX, relativeY))
        {
            // $07:E460 switches to routine 04. $07:E474 releases the
            // shared enemy slot only on the next dispatch.
            retiring = true;
            Visible = InTransit = false;
            ClearContacts();
            return;
        }
        var player = Engine.Player;
        ClearContacts();
        // $07:E47F tests X first while waiting. The two moving routines
        // test the vehicle first. The pilot skips the on-foot probe.
        if (InTransit) ResolveVehicle(player);
        ResolveContact(player);
        if (!InTransit) ResolveVehicle(player);
        AdvanceDeck(player, y);
        if (vehicle?.Target is ILiftVehicle passenger) passenger.OnLiftContact(this);
    }

    private void AdvanceDeck(Player player, int y)
    {
        if (!InTransit)
        {
            // $07:E49B sends route four's lower stop straight to DEC,
            // including zero. The upper stop tests progress before the timer.
            if (RequiresProgress && Returning)
            {
                Delay = unchecked((byte)(Delay - 1));
                return;
            }
            if (Delay > 0)
            {
                if (!RequiresProgress || MayDepart()) Delay--;
            }
            else if ((contact == Direction.DOWN || vehicleContact == Direction.DOWN) && Travel != 0 && MayDepart())
            {
                InTransit = true;
                PresentDeck();
                VerticalLiftMotor.Start(this, (Travel > 0) != Returning);
            }
            return;
        }

        if (X3VerticalLiftControl.Reached(y, home, Travel, Returning))
        {
            InTransit = false;
            Returning = !Returning;
            Delay = X3VerticalLiftControl.EndpointDelay;
            PresentDeck();
            return;
        }

        // $07:E4F8 carries before moving up, $07:E57E after moving down.
        // Both transfer integer displacement and retain the rider's fraction.
        int step = (Travel > 0) != Returning ? X3VerticalLiftControl.Speed : -X3VerticalLiftControl.Speed;
        Origin += (0, FixedSingle.FromSubpixels(step));
        int displacement = Origin.Y.Floor() - y;
        if (step > 0 && displacement != 0)
        {
            if (contact == Direction.DOWN) player.Origin += (0, displacement);
            if (vehicleContact == Direction.DOWN && vehicle?.Target is Sprite armor)
                armor.Origin += (0, displacement);
        }
    }
}
