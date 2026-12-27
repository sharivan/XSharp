using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Players;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X1;

namespace XSharp.Enemies.X1;

public sealed partial class RoadAttackerCarrier
{
    private static int? NextEffectSlot() =>
        Engine.FindFreeX1SmallEffectSlot(Engine.UseOriginalObjectSlots ? 31 : Consts.MAX_ENTITIES);

    private static SnesObjectPoolController EffectPool =>
        SnesObjectPoolController.GetOrCreate(Engine, 0x1928, 32, 31);

    // $83:F74A. The window uses the same record as a small sprite, but
    // +04/+07 hold the center and target half-width during this task.
    private void ReserveWindow(Entity panel)
    {
        if (Engine.UseOriginalObjectSlots && Engine.CurrentGame == OriginalGame.X1 &&
            NextEffectSlot() is int slot && EffectPool.Pool.TryAllocateAt(panel.Index, slot, out _))
            panel.DeathEvent += ReleaseWindow;
    }

    private void ReleaseWindow(Entity panel)
    {
        panel.DeathEvent -= ReleaseWindow;
        EffectPool.Pool.Release(panel.Index, (
            FixedSingle.FromSubpixels(X1CapsuleDialogueWindowControl.CenterX),
            FixedSingle.FromSubpixels(X1CapsuleDialogueWindowControl.TargetHalfWidth)));
    }

    private EntityReference<IntroBoardingClamp> boardingClamp;
    private IntroBoardingClampControl ActiveClamp =>
        boardingClamp?.Target is { Alive: true, MarkedToRemove: false } clamp &&
        clamp.Passenger?.Target is { } body && body == passenger?.Target ? clamp.Control : null;

    // $88:9750 samples the ship before its final movement on both passes.
    // $88:9773 and $88:96A7 attach this specific clamp to the passenger.
    private void DeployClamp(Vector origin)
    {
        boardingClamp = null;
        if (NextEffectSlot() is not int slot)
            return;
        boardingClamp = Engine.Entities.Create<IntroBoardingClamp>();
        var clamp = boardingClamp.Target;
        clamp.NativeSlot = slot;
        clamp.Passenger = passenger;
        clamp.Origin = origin;
        Engine.RetainX1SmallEffectPosition(clamp, slot);
        clamp.Spawn();
    }

    // $83:CFE5. Each allocation can fail independently. The centered
    // explosion is visual only and does not play the enemy death sound.
    private void EmitImpact(RoadAttackerPassenger actor, bool flash)
    {
        var origin = actor.Combat.Position.RoundToFloor();
        if (NextEffectSlot() is int arm)
        {
            var fragment = Engine.Entities.Create<IntroArmorFragment>().Target;
            fragment.NativeSlot = arm;
            fragment.Origin = origin;
            Engine.RetainX1SmallEffectPosition(fragment, arm);
            fragment.Spawn();
        }

        Engine.SpawnX1ImpactExplosion(origin + (-19, -12));
        if (flash)
            EmitArmorFlash(actor);
    }

    // $83:CD18 reserves the first free record before the pellet retires.
    // The rescue uses the same effect after the arm and explosion.
    internal static void EmitArmorFlash(RoadAttackerPassenger actor)
    {
        if (NextEffectSlot() is int light)
        {
            var flash = Engine.Entities.Create<IntroArmorFlash>().Target;
            flash.NativeSlot = light;
            flash.Armor = Engine.Entities.GetReferenceTo(actor);
            Engine.RetainX1SmallEffectPosition(flash, light);
            // $83:F9F4 initializes only the image on the first update.
            if (Engine.UseOriginalObjectSlots && Engine.CurrentGame == OriginalGame.X1)
            {
                var pool = EffectPool.Pool;
                flash.Origin += (pool.ReadRetainedWord(flash.Index, 5), pool.ReadRetainedWord(flash.Index, 8));
            }
            flash.Spawn();
        }
    }

    // $83:D65E requests an attached effect. $83:D681 allocates the
    // stationary landing effect before the two independent dust draws.
    private static void EmitArmorTrail(RoadAttackerPassenger actor, bool jump)
    {
        if (!Engine.UseOriginalObjectSlots || Engine.CurrentGame != OriginalGame.X1 ||
            NextEffectSlot() is not int slot)
            return;
        var trail = Engine.Entities.Create<IntroArmorTrail>().Target;
        trail.NativeSlot = slot;
        trail.Armor = Engine.Entities.GetReferenceTo(actor);
        trail.Jump = jump;
        trail.Origin = jump ? Vector.NULL_VECTOR : actor.Origin.RoundToFloor();
        Engine.RetainX1SmallEffectPosition(trail, slot);
        if (jump)
        {
            var pool = EffectPool.Pool;
            trail.Origin += (pool.ReadRetainedWord(trail.Index, 5), pool.ReadRetainedWord(trail.Index, 8));
        }
        trail.Spawn();
    }

    private void EmitRecoilDust(IntroArmorCombat armor)
    {
        if (rescue.DustCount < 4 && armor.Landed && armor.Recoiling && TryEmitArmorDust(armor.Position))
            rescue.DustCount++;
    }

    // $83:CDB3/$83:CDEA. Both recoil and dash use centered dust.
    // Unlike the two landing puffs this consumes no random values.
    internal static bool TryEmitArmorDust(Vector origin)
    {
        var layout = Engine.World.ForegroundLayout;
        var position = origin.RoundToFloor();
        if (layout.GetMapFrom(position + (0, 34))?.CollisionData == CollisionData.MUD ||
            layout.GetMapFrom(position + (0, 16))?.CollisionData == CollisionData.MUD ||
            NextEffectSlot() is not int slot)
            return false;
        var dust = Engine.Entities.Create<RideArmorDust>().Target;
        dust.NativeSlot = slot;
        dust.Origin = position + (0, 32);
        Engine.RetainX1SmallEffectPosition(dust, slot);
        dust.Spawn();
        return true;
    }

    // $81:8F27 invokes $81:9C70 on bit 0 of the release animation.
    private void EmitReleaseEffect()
    {
        if (Engine.UseOriginalObjectSlots && Engine.CurrentGame == OriginalGame.X1)
        {
            XSharp.Engine.Entities.Effects.X1HurtPulse.Emit();
            return;
        }
        if (NextEffectSlot() is not int slot)
            return;
        var pulse = Engine.Entities.Create<IntroReleasePulse>().Target;
        pulse.NativeSlot = slot;
        pulse.Origin = rescue.Player.Position.RoundToFloor();
        Engine.RetainX1SmallEffectPosition(pulse, slot);
        pulse.Spawn();
    }
}

// Keep the previous release-only placeholder for old saves and profiles
// without native slots. The original state check at $86:DC64 expects $0E.
internal sealed class IntroReleasePulse : Entity, IX1SmallPoolEffect
{
    public int NativeSlot { get; set; }
    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;
    protected override Box GetHitbox() => Box.EMPTY_BOX;

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = CheckTouchingEntities = false;
    }

    protected override void OnThink()
    {
        if (Engine.Player is { } player)
            Origin += player.Origin.RoundToFloor() - Origin.RoundToFloor();
        Kill();
    }
}

internal abstract class IntroArmorEffect : Sprite, IX1SmallPoolEffect
{
    public int NativeSlot { get; set; }
    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckTouchingEntities = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        KillOnOffscreen = Animating = Visible = false;
        Direction = Direction.LEFT;
    }
}

// $83:D7AC / $83:F9B5. Bounce only after crossing the floor, keeping
// the original fractional Y and halving the previous downward speed.
internal sealed class IntroArmorFragment : IntroArmorEffect, IX1MovingPoolEffect
{
    private bool bounced;
    private int age;

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.RIGHT;
        Layer = 1;
        SpriteSheetName = PaletteName = RoadAttackerPassenger.Sheet;
        SetAnimationNames("DetachedArm");
        InitialAnimationName = "DetachedArm";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Velocity = (-1, -3);
    }

    protected override void OnThink()
    {
        base.OnThink();
        // $83:D7AC allocates the arm before the centered explosion.
        // Its lower slot covers the burst from the first visible tick.
        if (age == 0)
            BringToFront();
        if (!bounced && Origin.Y.Floor() > 444)
        {
            bounced = true;
            Origin += (0, 444 - Origin.Y.Floor());
            Velocity = (Velocity.X, -Velocity.Y / 2);
        }
        var camera = Engine.Camera;
        int x = Origin.X.Floor() - camera.Left.Floor();
        int y = Origin.Y.Floor() - camera.Top.Floor();
        if (x < -64 || x >= camera.Width.Floor() + 64 || y < -64 || y >= camera.Height.Floor() + 64)
        {
            Kill();
            return;
        }
        Velocity += (0, FixedSingle.FromSubpixels(48));
        Origin += Velocity;
        // $82:80B4 submits a smaller area than the lifetime check above.
        x = Origin.X.Floor() - camera.Left.Floor();
        y = Origin.Y.Floor() - camera.Top.Floor();
        Visible = (++age & 1) != 0 && x >= -32 && x < camera.Width.Floor() + 32 &&
            y >= -16 && y < camera.Height.Floor() + 16;
    }
}

// $83:F9F4 and $82:EDA5 share the $AF:C2CE script table. The
// existing RideArmor atlas contains all of the images used by both.
internal sealed partial class IntroArmorTrail : IntroArmorEffect
{
    internal EntityReference<RoadAttackerPassenger> Armor;
    internal bool Jump;
    private NativeSpriteAnimation animation = new();
    public int Image => animation.Frame;
    public int Remaining => animation.Remaining;
    public int Cursor => animation.ScriptAddress;
    public int Flags => animation.Flags;
    public override byte? OriginalObjectPalette => 4;

    [Precache]
    internal static void Precache() => Engine.PrecacheEntityAssets<RideArmor>();

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = RideArmor.Data.Key;
        SetAnimationNames("Original");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        if (Armor?.Target is { } actor)
            Direction = actor.Direction;
        var art = ArmorSoldier.Data.Art.OriginalAnimation;
        animation.Set(art.Table, Jump ? 12 : 11, art.Read);
        CurrentAnimation.CurrentFrame = Image;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Jump && Armor?.Target is { } actor)
            Origin += actor.Origin.RoundToFloor() - Origin.RoundToFloor();
        if ((Flags & 128) != 0)
        {
            Kill();
            return;
        }
        var art = ArmorSoldier.Data.Art.OriginalAnimation;
        animation.Advance(art.Table & 0xFF0000, art.Read);
        CurrentAnimation.CurrentFrame = Image;
        Visible = InX1Viewport();
    }
}

internal sealed partial class IntroArmorFlash : IntroArmorEffect
{
    internal EntityReference<RoadAttackerPassenger> Armor;
    private NativeSpriteAnimation animation = new();
    internal NativeSpriteAnimation AnimationState => animation;

    [Precache]
    internal static void Precache()
    {
        Engine.PrecacheEntityAssets<ArmorSoldier>();
        Engine.PrecacheEntityAssets<RoadAttackerPassenger>();
    }

    // $83:F9F4 selects assembly $4F but reads the stage's OBJ attributes
    // from $7F:8349. Bank 4 holds Vile's colors even on a damage flash.
    public override byte? OriginalObjectPalette => 4;

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = ArmorSoldier.Data.Key;
        PaletteName = RoadAttackerPassenger.Sheet;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        if (Armor?.Target is { } actor)
            Direction = actor.Direction;
        var art = ArmorSoldier.Data.Art.OriginalAnimation;
        animation.Set(art.Table, 13, art.Read);
        SyncImage();
    }

    private void SyncImage()
    {
        SetCurrentAnimationByName("Original", animation.Frame);
        Animating = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Armor?.Target is not { Alive: true, MarkedToRemove: false } actor)
        {
            Kill();
            return;
        }
        Origin += actor.Origin.RoundToFloor() - Origin.RoundToFloor();
        if ((animation.Flags & 128) != 0)
        {
            Kill();
            return;
        }
        var art = ArmorSoldier.Data.Art.OriginalAnimation;
        animation.Advance(art.Table & 0xff0000, art.Read);
        SyncImage();
        // $83:FA32 submits the overlay via $82:80B4. Its lifetime runs
        // independently of the smaller camera-relative drawing window.
        var camera = Engine.Camera;
        int x = Origin.X.Floor() - camera.Left.Floor();
        int y = Origin.Y.Floor() - camera.Top.Floor();
        Visible = x >= -32 && x < camera.Width.Floor() + 32 &&
            y >= -16 && y < camera.Height.Floor() + 16;
    }
}

// Both passenger transfers use $83:FA36, independent of the faster car delivery clamp.
// Extend for 84 half-steps, open, wait for the armor or timeout, then
// close and retract. The carrier signals boarding separately.
internal sealed class IntroBoardingClamp : IntroArmorEffect, IX1MovingPoolEffect, IMovieActorState
{
    internal EntityReference<RoadAttackerPassenger> Passenger;
    internal IntroBoardingClampControl Control { get; private set; }

    object IMovieActorState.DescribeMovieActor() => Control == null ? null : new
    {
        Control.Phase, Control.Timer, Control.Image, Control.Remaining, Control.Cursor, Control.Flags
    };

    protected override void OnCreate()
    {
        base.OnCreate();
        Priority = 0;
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = RoadAttackerClamp.Data.Key;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        // $83:FA4A explicitly clears the Y fraction but leaves X alone.
        Control = new();
        Origin = (Origin.X, Origin.Y.Floor());
        Velocity = (0, FixedSingle.FromSubpixels(128));
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Passenger?.Target is not { Alive: true, MarkedToRemove: false } && Control.Phase < 6)
        {
            Kill();
            return;
        }

        int displacement = Control.Advance();
        if (Control.Phase == 8)
            Velocity = (0, -1);
        if (displacement != 0)
            Origin += (0, FixedSingle.FromSubpixels(displacement));
        if (Control.Finished)
        {
            Kill();
            return;
        }
        SetCurrentAnimationByName("Original", Control.Image);
        Animating = false;
        Visible = RoadAttacker.InDisplayWindow(Engine, Origin);
    }
}
