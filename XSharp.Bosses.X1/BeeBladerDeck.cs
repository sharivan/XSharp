using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X1;

// $82:E5DA. The segment and the wreck have distinct terminal velocity rules.
internal sealed partial class BeeBladerDeck : Sprite, IX1StageObject, IX1HighwayController, IMovieActorState
{
    object IMovieActorState.DescribeMovieActor() => new
    {
        phase = Spawning ? 0 : prepared && FrameCounter >= 2 ? 4 : 2,
        parameter,
        gravity
    };

    void IX1HighwayController.Measure(ref XSharp.Engine.Timing.X1HighwayMainWork work, int x)
    {
        if (prepared && FrameCounter >= 2)
            work.BeeDeck(x, Origin.Y.Floor() - Engine.WorldCameraLeftTop.Y.Floor());
    }

    internal static readonly EnemyDefinition Data = new(typeof(BeeBladerDeck),
        new(EnemyMotion.Stationary, Damage: 0), nativeAnimation: true);
    private EntityReference<BeeBlader> owner;
    private Vector? pendingCenter;
    private byte? parameter;
    private int speed, gravity;
    private bool prepared;

    [Precache]
    internal static void Precache() => EnemyDefinition.Precache(Data);

    internal void Launch(BeeBlader ship, Vector center)
    {
        owner = Engine.Entities.GetReferenceTo(ship);
        parameter = ship.DeckParameter;
        pendingCenter = null;
        Origin = center;
        Spawn();
        Visible = false;
        if (Engine.UseOriginalObjectSlots && Engine.CurrentGame == XSharp.Engine.Content.OriginalGame.X1)
        {
            var slots = SnesObjectPoolController.GetOrCreate(Engine, 0x1628, 48, 16);
            if (slots.TryReserveUntilDeath(this, out var slot))
            {
                // The ship reserves only the selector and parameter. Until
                // $82:E5E1, +04..09, both speed words and +27 are untouched.
                var pool = slots.Pool;
                pool.WriteRetainedByte(Index, 0x0A, 8);
                if (parameter is { } variant)
                    pool.WriteRetainedByte(Index, 0x0B, variant);
                pendingCenter = slot.ApplyFractions(center);
                Origin = slot.ApplyFractions((unchecked((short)pool.ReadRetainedWord(Index, 5)),
                    unchecked((short)pool.ReadRetainedWord(Index, 8))));
                Velocity = new(FixedSingle.FromSubpixels(unchecked((short)pool.ReadRetainedWord(Index, 0x1A))),
                    FixedSingle.FromSubpixels(-unchecked((short)pool.ReadRetainedWord(Index, 0x1C))));
                InitializeHealth(pool.ReadRetainedByte(Index, 0x27) & 127);
            }
        }
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = PaletteName = Data.Key;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        if (pendingCenter is { } center)
        {
            InitializeSlot();
            Origin = center;
            pendingCenter = null;
        }
        base.OnSpawn();
        KillOnOffscreen = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        Animating = false;
        Visible = false;
        Invincible = true;
        Health = 1;
        gravity = 56;
        speed = 0;
        prepared = false;
    }

    protected override Box GetHitbox() => new(-106, -25, 212, 50);
    protected override void DoPhysics() { }

    protected override void OnThink()
    {
        base.OnThink();
        if (owner?.Target is not { Alive: true, MarkedToRemove: false } ship)
        {
            Kill();
            return;
        }
        if (!prepared)
        {
            // $82:E5E1 initializes without submitting. $82:E62A patches the
            // road and reaches $82:808F on the following dispatch.
            prepared = true;
            CollisionData = CollisionData.SOLID;
            return;
        }
        int before = Origin.Y.Floor();
        var rider = Engine.Player;
        bool carry = rider is { Alive: true, NoClip: false } && rider.Velocity.Y >= 0 &&
            System.Math.Abs(rider.Origin.X.Floor() - Origin.X.Floor()) <= 111 &&
            System.Math.Abs(rider.Hitbox.Bottom.Floor() - (before - 24)) <= 3;
        var y = Origin.Y;
        int step = speed + gravity;
        bool landed = AdvanceFall(FrameCounter, BeeBlader.UsesX1Timing, ship.LandingSurfaceY + 24,
            ref y, ref speed, ref gravity);
        Origin = (Origin.X, y);
        // $82:E66B keeps the capped fall speed even after snapping to the
        // landing surface. The next occupant of $1628 inherits this word.
        Velocity = (0, FixedSingle.FromSubpixels(speed));
        // The wide display test controls only submission. A hidden deck
        // still carries its rider, lands and publishes the foreground edit.
        var view = Engine.WorldCameraLeftTop;
        Visible = !landed && (Engine.Camera is not { } camera ||
            BeeBladerRotorMotion.InDrawWindow(Origin, view.X.Floor(), view.Y.Floor(),
                camera.Width.Floor(), camera.Height.Floor()));
        if (carry)
            rider.Origin += (0, y.Floor() - before);
        if (landed)
        {
            if (OwnedStagePool() is { } pool)
                RetainLandingProbe(pool, Index, LastOrigin, step, speed, gravity,
                    point => (byte)(Engine.World.ForegroundLayout.GetMapFrom(
                        new Vector(point.X, point.Y) + Consts.WORLD_OFFSET)?.CollisionData ?? 0));
            Engine.RecordX1HighwayDeckLanding();
            ship.LandDeck(Origin);
            Kill();
        }
    }

    // Rev 1 $82:E5E1 initializes, $82:E62A patches the road, then $82:E66B falls.
    internal static bool AdvanceFall(long age, bool native, int target, ref FixedSingle y, ref int speed, ref int gravity)
    {
        if (age < (native ? 2 : 1))
            return false;
        speed += gravity;
        y += FixedSingle.FromSubpixels(speed);
        if (speed > 1280)
        {
            speed = 1280;
            gravity = 0;
        }
        if (y.Floor() + 3 < target)
            return false;
        y += target - y.Floor();
        return true;
    }
}
