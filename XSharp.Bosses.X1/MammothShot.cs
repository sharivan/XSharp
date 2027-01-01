using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X1;

public sealed class MammothShot : Enemy, IMammothShotFrame
{
    private EntityReference<Mammoth> owner;
    private NativeSpriteAnimation animation = new();
    private bool right, firstSlot;
    private byte flameOffset;
    internal FlameMammothShotControl Control { get; private set; }
    public override int ControllerPriority => -1;
    public override bool OwnsWeaponCollisionPass => true;
    public override OriginalGame SoundGame => OriginalGame.X1;
    private static SnesObjectPoolController Pool => SnesObjectPoolController.GetOrCreate(Engine, 0x1428, 64, 8);
    internal static bool Available => Pool.Pool.HasFree;

    [Precache]
    internal static void Precache() { }

    private static IEnumerable<MammothShot> Shots(Mammoth parent) =>
        Engine.Entities.OfType<MammothShot>().Where(s => s.owner?.Target == parent && !s.MarkedToRemove && (s.Alive || s.Spawning));

    internal static (int Count, ushort? First) OilSlots(Mammoth parent)
    {
        int count = 0;
        ushort? first = null;
        foreach (var s in Shots(parent))
            if (s.Control.Kind == MammothProjectile.Oil)
            {
                count++;
                if (s.firstSlot) first = (ushort)s.Origin.X.Floor();
            }
        return (count, first);
    }

    internal static void Clear(Mammoth parent)
    {
        foreach (var s in Shots(parent).ToArray()) s.Kill();
    }

    internal static void Launch(Mammoth parent, MammothSpawn spawn)
    {
        var pool = Pool;
        if (!pool.Pool.HasFree || !Engine.Entities.TryCreate<MammothShot>(out var reference)) return;
        var shot = reference.Target;
        if (!pool.TryReserveUntilDeath(shot, out var slot))
            throw new InvalidOperationException("Lost Mammoth shot slot.");
        shot.firstSlot = slot.Address == 0x1428 || slot.Address == 0 && !Shots(parent).Any(s => s.firstSlot);
        shot.owner = Engine.Entities.GetReferenceTo(parent);
        shot.right = spawn.Right;
        shot.Origin = slot.ApplyFractions((spawn.X, spawn.Y));
        shot.Control = new(spawn, slot.FractionX, slot.FractionY);
        shot.Spawn();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = MammothAtlas.Sheet;
        SetAnimationNames("Body", "Flame");
        InitialAnimationName = "Body";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Direction = right ? Direction.RIGHT : Direction.LEFT;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = KillOnOffscreen = false;
        CanGoOutOfMapBounds = true;
        HitResponse = HitResponse.IGNORE;
        ContactDamage = 2;
        InitializeHealth(1);
        Visible = Animating = false;
    }

    protected override void DoPhysics() { }
    protected override void DropItems() { }
    protected override bool OnBreak() => false;

    protected override Box GetHitbox()
    {
        if (Control?.Kind == MammothProjectile.Fire) return new(Vector.NULL_VECTOR, (-6, -3), (6, 7));
        if (Control?.Phase is not (MammothShotPhase.Rising or MammothShotPhase.Burning))
            return new(Vector.NULL_VECTOR, (-7, -7), (7, 7));
        var (y, h) = flameOffset switch { 4 => (0, 17), 8 => (-8, 24), 12 => (-16, 32), _ => (8, 9) };
        return new(Vector.NULL_VECTOR, (-10, y - h), (10, y + h));
    }

    protected override Box GetCollisionBox() => GetHitbox();

    MammothShotInput IMammothShotFrame.AfterMotion(MammothShotInput input)
    {
        bool flame = Control.Phase is MammothShotPhase.Rising or MammothShotPhase.Burning;
        bool fire = Control.Kind == MammothProjectile.Fire;
        bool flying = Control.Phase == MammothShotPhase.Flying;
        var terrain = Mammoth.Terrain(Origin, Control.X256, Control.Y256, flying ? Control.Upward : (short)0,
            !fire && flying, right, fire ? new(0, 3, 6, 5, 4) : flame ? new(0, 8, 10, 9, 5) : new(0, -8, 8, 8, 5));
        PlaceWithoutCollision(Mammoth.Offset(terrain.X256.Value, terrain.Y256.Value));
        if (Control.Phase != MammothShotPhase.Puddle) return input with { Terrain = terrain };
        bool lit = Shots(owner.Target).Any(s => s.Alive && s.Control.Kind == MammothProjectile.Fire &&
            X2BusterControl.Intersects(Hitbox, s.Hitbox));
        return input with { Terrain = terrain, TouchingFire = lit,
            TouchingPlayer = !Engine.Player.NoClip && X2BusterControl.Intersects(Hitbox, Engine.Player.Hitbox) };
    }

    protected override void OnThink()
    {
        base.OnThink();
        var parent = owner.Target;
        var player = Engine.Player;
        var before = Control.Phase;
        var result = Control.Advance(new((ushort)player.Origin.X.Floor(),
            ParentDefeated: parent is not { Alive: true, Exploding: false },
            PreviousPlayerX: (ushort)player.LastOrigin.X.Floor(), Frame: this), Mammoth.RandomByte);
        if (Control.Phase == MammothShotPhase.Removed) { Kill(); return; }
        PlaceWithoutCollision(Mammoth.Offset(Control.X256, Control.Y256));
        Velocity = Mammoth.Offset(Control.Horizontal, -Control.Upward);
        if (before == MammothShotPhase.New && Control.Kind == MammothProjectile.Fire) parent.PlayCue(0x5B);
        if (result.Splash) parent.PlayCue(0x56);
        if (result.Ignite) parent.PlayCue(0x5C);
        if (result.AdjustedPlayerX is ushort x)
            player.Origin = (x + (player.Origin.X - player.Origin.X.Floor()), player.Origin.Y);
        bool flame = Control.Phase is MammothShotPhase.Rising or MammothShotPhase.Burning;
        if (before != Control.Phase)
        {
            animation.Set(flame ? MammothAtlas.FlameScripts : MammothAtlas.Scripts, Control.Animation, MammothAtlas.Read);
            if (before == MammothShotPhase.New && Control.Kind == MammothProjectile.Fire && Control.Phase == MammothShotPhase.Flying)
                animation.Advance(0xAF0000, MammothAtlas.Read);
        }
        else if (Control.Kind != MammothProjectile.Oil || before != MammothShotPhase.Flying)
            animation.Advance(0xAF0000, MammothAtlas.Read);
        PaletteName = flame ? MammothAtlas.Flame : MammothAtlas.Sheet;
        int frame = flame ? MammothFlameArt.NativeFrames.IndexOf(animation.Frame) : animation.Frame;
        SetCurrentAnimationByName(flame ? "Flame" : "Body", frame);
        Animating = false;
        Visible = Control.Phase != MammothShotPhase.Burning || Control.BurnRemaining >= 30 || (Control.BurnRemaining & 1) != 0;
        flameOffset = result.FlameContactOffset;
        var target = player.MountedVehicle ?? player;
        if (result.ContactCheck && !player.NoClip && X2BusterControl.Intersects(Hitbox, target.Hitbox))
            Hurt(target, ContactDamage);
    }
}

public sealed class MammothTrunk : Sprite
{
    private EntityReference<Mammoth> owner;
    private NativeSpriteAnimation animation = new();
    internal bool Detached { get; private set; }
    private bool cutting;
    protected override byte? OriginalObjectQueue => 4;
    public override int ControllerPriority => 1;

    [Precache]
    internal static void Precache() { }

    internal static EntityReference<MammothTrunk> Attach(Mammoth parent)
    {
        var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x0E68, 64, 15);
        if (!pool.Pool.HasFree || !Engine.Entities.TryCreate<MammothTrunk>(out var reference)) return null;
        var trunk = reference.Target;
        if (!pool.TryReserveUntilDeath(trunk, out _))
            throw new InvalidOperationException("Lost Mammoth trunk slot.");
        trunk.owner = Engine.Entities.GetReferenceTo(parent);
        trunk.Origin = parent.Origin;
        trunk.Spawn();
        return reference;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = MammothAtlas.Sheet;
        SetAnimationNames("Body");
        InitialAnimationName = "Body";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = KillOnOffscreen = false;
        CanGoOutOfMapBounds = true;
        Visible = Animating = false;
    }

    protected override void DoPhysics() { }

    internal void Follow(byte? selector, bool detach)
    {
        if (Detached || !Alive) return;
        var parent = owner.Target;
        if (detach)
        {
            // The cut schedules the falling state. Finish the current
            // picture in place and start selector 18 on the next pass.
            Detached = cutting = true;
            Velocity = Vector.NULL_VECTOR;
            return;
        }
        else
        {
            PlaceWithoutCollision((parent.Origin.X.Floor(), parent.Origin.Y.Floor()));
            Direction = parent.Direction;
            PaletteName = parent.PaletteName;
        }
        if (selector.HasValue) animation.Set(MammothAtlas.Scripts, selector.Value, MammothAtlas.Read);
        else animation.Advance(0xAF0000, MammothAtlas.Read);
        SetCurrentAnimationByName("Body", animation.Frame);
        Animating = false;
        Visible = true;
    }

    internal void AdvanceBeforeHold()
    {
        if (!Alive || MarkedToRemove) return;
        if (Detached) AdvanceFall();
        else Follow(null, false);
    }

    internal void AdvanceFall()
    {
        if (Velocity == Vector.NULL_VECTOR)
        {
            Velocity = (0, 1);
            animation.Set(MammothAtlas.Scripts, 18, MammothAtlas.Read);
            SetCurrentAnimationByName("Body", animation.Frame);
            Animating = false;
        }
        Velocity += Mammoth.Offset(0, 16);
        PlaceWithoutCollision(Origin + Velocity);
        Visible = (Engine.Player.X1LogicCounter & 1) != 0;
        if (Visible && !InX1Viewport())
        {
            Visible = false;
            Kill();
        }
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (owner.Target is not { Alive: true } parent) { Kill(); return; }
        if (Detached)
        {
            // The last restricted pass still excludes a severed child.
            if (!cutting && !parent.LastTrunkHold)
                AdvanceFall();
            cutting = false;
        }
        else if (parent.Exploding)
        {
            // $82:95F0..9607. Copy, snap and advance the attached child before
            // testing the updated parent step. Detached motion has its own exit.
            Follow(null, false);
            // Both parts use OBJ palette 4. Copy just its current appearance,
            // leaving the parent's clock and completion callback on the body.
            FadingControl.Flags = parent.FadingControl.Flags;
            FadingControl.FadingColor = parent.FadingControl.FadingColor;
            FadingControl.FadingLevel = parent.FadingControl.FadingLevel;
            if (parent.RetireAttachedTrunk)
            {
                Visible = false;
                Kill();
            }
        }
    }
}
