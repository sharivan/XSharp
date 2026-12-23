using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Objects;

/// <summary>X3 $3C:B1B6. Each released block starts the next one to its right.</summary>
public sealed class VileFloor : Sprite, IPlayerSolidContactSource
{
    public enum Backdrop { Factory, OpenShaft }

    public int BlockCount { get; private set; }
    public int TriggerRadius { get; private set; }
    public Backdrop Background { get; private set; }
    public int BlockIndex { get; private set; }
    public bool Falling { get; private set; }

    private int delay, speed;
    private Direction contact;
    private bool landed;

    public override Palette Palette => Engine.RenderForegroundPalette ?? Engine.ForegroundPalette;

    [Precache]
    internal static void Precache() => Engine.PrecacheVileFloor();

    internal void ConfigureSection(int section)
    {
        // $06:C5F2..C5F7 and the three patch sequences at $06:C5FE.
        BlockCount = section == 1 ? 10 : 8;
        TriggerRadius = section switch { 0 => 5, 1 => 10, _ => 14 };
        Background = section == 0 ? Backdrop.Factory : Backdrop.OpenShaft;
    }

    internal bool InRange(int dx) => dx >= -TriggerRadius && dx < TriggerRadius;

    internal int Replacement(int column) =>
        Background == Backdrop.OpenShaft ? 0 : column % 4 == 2 ? 0x48 : 0x49;

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = nameof(VileFloor);
        MirrorAnimationFromDirection = false;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Visible = Animating = KillOnOffscreen = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        Invincible = true;
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        if (BlockIndex == 0) Origin -= (0, 1);
    }

    protected override Box GetHitbox() => new(-7, -7, 14, 14);
    protected override void DoPhysics() { }
    public PlayerSolidContact GetPlayerSolidContact(Player player) => new(contact);

    protected override void OnThink()
    {
        base.OnThink();
        contact = Direction.NONE;
        if (landed)
        {
            Kill();
            return;
        }

        var player = Engine.Player;
        if (!Falling)
        {
            // $02:DA99 compares unsigned horizontal distance only.
            if (delay == 0)
            {
                if (player is { Alive: true } && InRange(player.Origin.X.Floor() - Origin.X.Floor())) delay = 1;
                return;
            }
            if (--delay > 0) return;
            var layout = Engine.World.ForegroundLayout;
            layout.SetMapLocal(Origin, Engine.ResolveLevelMap("ForegroundTilemap", Replacement(BlockIndex)));
            Visible = Falling = true;
            if (BlockIndex + 1 < BlockCount) StartNext();
            return;
        }

        if (player is { Alive: true, Dying: false, NoClip: false, IsCaptured: false, MountedVehicle: null,
            CheckCollisionWithSolidSprites: true, PlayerSpawning: false, MarkedToRemove: false })
        {
            bool dash = player.Dashing;
            var hit = X3VerticalLiftControl.FloorContact(player.Origin.X.Floor() - Origin.X.Floor(),
                player.Origin.Y.Floor() + (dash ? 5 : -1) - Origin.Y.Floor(), dash);
            contact = hit.Side;
            if (hit.X != 0 || hit.Y != 0) player.Origin += (hit.X, hit.Y);
        }

        // $02:D7C2 integrates the accelerated speed before $3C:B32A limits it.
        int oldY = Origin.Y.Floor();
        speed = System.Math.Min(0x400, speed + 0x40);
        Velocity = (0, FixedSingle.FromSubpixels(speed));
        Origin += Velocity;
        if (contact == Direction.DOWN) player.Origin += (0, Origin.Y.Floor() - oldY);
        var floor = Engine.World.ForegroundLayout.GetMapFrom(PixelOrigin + (0, 7));
        landed = floor != null && floor.CollisionData != Collision.CollisionData.NONE;
    }

    private void StartNext()
    {
        // $3C:B28B leaves the remaining tiles intact if there is no free slot.
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES) return;
        var slots = Engine.UseOriginalObjectSlots ? CameraEventSpawner.X3EnemySlots : null;
        if (slots is { Pool.HasFree: false } || !Engine.Entities.TryCreate<VileFloor>(out var reference)) return;
        var next = reference.Target;
        next.Origin = Origin + (16, 0);
        if (slots != null)
        {
            if (!slots.TryReserveUntilDeath(next, out var slot)) return;
            next.CameraEventSlotAddress = slot.Address;
            next.Origin = slot.ApplyFractions(next.Origin);
        }
        next.BlockCount = BlockCount;
        next.Background = Background;
        next.BlockIndex = BlockIndex + 1;
        next.delay = next.CameraEventSlotAddress < CameraEventSlotAddress ? 8 : 7;
        next.Spawn();
    }
}
