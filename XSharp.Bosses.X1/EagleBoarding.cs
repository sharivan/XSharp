using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Contact = XSharp.Engine.Players.X3CapsuleCollisionControl;

// $87:C07A owns boarding from either entrance. Event $20 independently
// admits Storm Eagle on the checkpoint route.
namespace XSharp.Bosses.X1;

public sealed class EagleBoarding : Enemy, IX1AirportBoarding, IPlayerSolidContactSource, ICameraShakeSource, IMovieActorState
{
    public enum Step { Setup, Waiting, Folding, Moving, Arrival, Settling, Opening, Loading, Handoff, Release }

    private const int ArenaLeft = 0x1760;
    private static readonly (int Duration, Vector Delta)[] route = [(64, (0, -1)), (80, (-2, 0)), (68, (0, -1))];
    private int elapsed, delay, segment, command;
    private bool rider;
    private X1HorizontalShakeControl horizontal = new(), vertical = new();
    public Vector CameraShakeOffset => new(horizontal.Offset, vertical.Offset);
    public Step Phase { get; private set; }
    public bool BoardingStarted => Phase >= Step.Folding;
    public override bool OwnsPlayerCollisionPass => true;
    public override bool OwnsWeaponCollisionPass => true;
    public PlayerSolidContact GetPlayerSolidContact(Player player) => player == Engine.Player &&
        rider && player.IsEncounterHeldBy(this) ? new(Direction.DOWN) { CarriesUp = Velocity.Y < 0 } : default;
    object IMovieActorState.DescribeMovieActor() => new { Phase, elapsed, delay, segment, command, rider, CameraShakeOffset };

    [Precache]
    internal static void Precache()
    {
        Engine.PrecacheX1Airport(0x29);
        Engine.PrecacheEntityAssets<Eagle>();
        Engine.PrecacheNativeSoundContext(OriginalGame.X1);
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        // $87:C09E sets +$11.6. Mirror the assembled group $29 around
        // its pivot, leaving the already mirrored +5 contact center intact.
        DefaultDirection = Direction.LEFT;
        MirrorAnimationFromDirection = true;
        SpawnFacedToPlayer = false;
        SpriteSheetName = X1AirportPrograms.BoardingSheet;
        SetAnimationNames("Original");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Direction = Direction.RIGHT;
        KillOnOffscreen = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        HitResponse = HitResponse.IGNORE;
        ContactDamage = 0;
        Visible = Animating = false;
        Velocity = Vector.NULL_VECTOR;
        horizontal = new();
        vertical = new();
        elapsed = delay = segment = command = 0;
        rider = false;
        Phase = Step.Setup;
    }

    // Facing right mirrors the signed horizontal offset of $86:D29C.
    protected override Box GetHitbox() => new(-38, Phase < Step.Moving ? 15 : -1, 86, 16);
    protected override void DoPhysics() { }
    public override FixedSingle GetGravity() => 0;

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Paused || Engine.Player is not { } player) return;
        horizontal.Advance();
        vertical.Advance();
        switch (Phase)
        {
            case Step.Setup:
                // $87:C09E replaces both integer words, retaining the slot fractions.
                Origin += new Vector(0x1840, 0x160) - PixelOrigin;
                Present();
                Phase = Step.Waiting;
                break;
            case Step.Waiting:
                // Both exits from $87:C0D6 reach $C242, including no contact.
                player.SetSceneLayer(player.Origin.X.Floor() is >= 0x1500 and < 0x1920
                    ? SpriteLayerMode.AboveHighTiles : SpriteLayerMode.BehindHighTiles);
                Board(player);
                break;
            case Step.Folding:
                if (elapsed == 0)
                {
                    player.SetSceneLayer(SpriteLayerMode.BehindHighTiles); // $87:C114
                    // $46 replaces the incoming fall pose on the first
                    // held update, even without ordinary floor contact.
                    if (player.IsEncounterHeldBy(this)) player.SetStandState();
                    vertical.Begin(16, 3, 1);
                }
                else
                    rider = false; // +$2C clears on visits 2..16 until support is retested.
                int marker = Present();
                if ((marker & 128) == 0)
                {
                    ReadOnlySpan<int> drop = [0, 5, 9, 13];
                    player.Origin += (0, Origin.Y.Floor() - drop[marker] - player.Origin.Y.Floor());
                    break;
                }
                EagleRoom.SetBounds(Origin, ArenaLeft, ArenaLeft);
                delay = route[segment].Duration;
                Phase = Step.Moving;
                break;
            case Step.Moving:
                // Predecrement, then immediately apply the replacement row.
                if (--delay == 0)
                {
                    if (++segment == route.Length)
                    {
                        Velocity = Vector.NULL_VECTOR;
                        Phase = Step.Arrival;
                        break;
                    }
                    delay = route[segment].Duration;
                }
                // $87:C07A switches from $86:D29C to $86:D2A0 at
                // the end of the fold. $82:D86C resolves the new
                // top before $82:C726 transfers the deck movement.
                rider = ResolveSupport(player);
                Velocity = route[segment].Delta;
                Origin += Velocity;
                if (rider)
                    player.Origin += Velocity;
                Visible = Origin.Y.Floor() >= 0x120;
                break;
            case Step.Arrival:
                EagleRoom.SetBounds(Origin, ArenaLeft, ArenaLeft, 47);
                horizontal.Begin(120, 5, 2);
                delay = 60;
                Phase = Step.Settling;
                break;
            case Step.Settling:
                if (--delay != 0) break;
                delay = 1;
                command = 10;
                Phase = Step.Opening;
                break;
            case Step.Opening:
                if (--delay != 0) break;
                Engine.PlayNativeSound(OriginalGame.X1, 0x21, "Airport launch", GetType().FullName);
                Engine.AirportPrograms.ApplyMap(Engine, command, Vector.NULL_VECTOR);
                if (++command <= 20)
                    delay = 6;
                else
                {
                    player.SetSceneLayer(SpriteLayerMode.AboveHighTiles); // $87:C1D6
                    delay = 60;
                    Phase = Step.Loading;
                }
                break;
            case Step.Loading:
                if (--delay != 0) break;
                if (Engine.CurrentLevelPackage?.AvailableResourceStates.Contains(
                    Engine.CurrentResourceState with { ObjectTile = 7 }) == true)
                    Engine.ObjectTile = 7;
                Phase = Step.Handoff;
                break;
            case Step.Handoff:
                player.EndEncounterHold(this);
                if (StartBoss())
                    player.InputLocked = player.Invincible = true;
                Phase = Step.Release;
                break;
            case Step.Release:
                Kill();
                break;
        }
    }

    private bool ResolveSupport(Player player)
    {
        if (!player.IsEncounterHeldBy(this)) return false;
        var push = ResolveContact(player);
        player.Origin += (push.DeltaX, push.DeltaY);
        return push.Rider;
    }

    // $87:C0D6 and $87:C0BD share the same integer contact resolver.
    // Only the center offset changes when folding replaces the rectangle.
    private Contact.Resolution ResolveContact(Player player)
    {
        int x = player.Origin.X.Floor(), y = player.Origin.Y.Floor();
        var box = player.Hitbox;
        var contact = Contact.Intersect(
            (ushort)Origin.X.Floor(), (ushort)Origin.Y.Floor(), new(5, Phase < Step.Moving ? (short)23 : (short)7, 43, 8),
            (ushort)x, (ushort)y, new((short)(box.Center.X.Floor() - x), (short)(box.Center.Y.Floor() - y),
                (byte)(box.Width.Floor() / 2), (byte)(box.Height.Floor() / 2)));
        return Contact.Resolve(contact, player.Landed);
    }

    private int Present()
    {
        if (Phase == Step.Folding) elapsed++;
        var frame = Engine.AirportPrograms.Frame(X1AirportPrograms.Sequence.Fold, elapsed);
        SetCurrentAnimationByName("Original", frame.Pose);
        Animating = false;
        Visible = true;
        return frame.Command;
    }

    private void Board(Player player)
    {
        if (!player.Alive || player.Health <= 0 || player.Dying || player.InputLocked || player.NoClip) return;
        var push = ResolveContact(player);
        // $82:D81A applies side penetration even when the upper-face
        // test rejected boarding. The player retains both fractions.
        if (!push.Rider)
        {
            if (push.DeltaX != 0 || push.DeltaY != 0)
                player.Origin += (push.DeltaX, push.DeltaY);
            return;
        }
        player.BeginEncounterHold(this);
        if (!player.IsEncounterHeldBy(this)) return;
        player.Origin += (push.DeltaX, push.DeltaY);
        if (Engine.Checkpoints.Count > 2)
            Engine.RecordRespawnCheckpoint(Engine.Checkpoints[2]);
        foreach (var actor in Engine.Entities)
            if (actor != this && actor.Alive && actor is (Enemy or Weapon))
                actor.Kill();
        rider = true;
        Phase = Step.Folding;
    }

    private bool StartBoss()
    {
        var pool = Engine.UseOriginalObjectSlots ? SnesObjectPoolController.GetOrCreate(Engine, 0xE68, 64, 15) : null;
        if (pool is { Pool.HasFree: false } || !Engine.Entities.TryCreate<Eagle>(out var result))
            return false;
        var boss = result.Target;
        boss.Origin = PixelOrigin;
        if (pool != null)
        {
            if (!pool.TryReserveUntilDeath(boss, out var slot))
                throw new InvalidOperationException("Lost Storm Eagle enemy slot.");
            boss.Origin = slot.ApplyFractions(Origin);
        }
        boss.Spawn();
        return true;
    }

    protected override void OnDeath()
    {
        if (Phase is > Step.Setup and < Step.Release && Engine.Player is { Alive: true } player)
            player.SetSceneLayer(SpriteLayerMode.Automatic);
        Engine.Player?.EndEncounterHold(this);
        base.OnDeath();
    }
}
