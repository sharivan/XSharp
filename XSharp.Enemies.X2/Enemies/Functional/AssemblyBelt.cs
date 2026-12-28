using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

internal abstract class AssemblyPart : Sprite
{
    protected int Order { get; set; }
    public override int ControllerPriority => Order;


    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = "X2." + GetType().Name;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = CheckTouchingEntities = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
    }

    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }

    protected void Show(int pose)
    {
        SetCurrentAnimationByName("Original", pose);
        Animating = false;
        Visible = X2ActorCulling.IsInsideDrawWindow(PixelOrigin.X.Floor(), PixelOrigin.Y.Floor(),
            Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor());
    }
}

internal sealed class AssemblyBelt : AssemblyPart
{
    public override byte? OriginalObjectPalette => 6;
    private EntityReference<AssemblyLamp>? lamp;
    private EntityReference<X2ActorDispatcher> dispatcher = null!;
    internal AssemblyMotion Motion { get; private set; } = null!;

    [Precache]
    internal static void Precache()
    {
        Engine.PrecacheEntityAssets<AssemblyLamp>();
        const string path = "Objects/X2/AssemblyBelt.bin";
        if (Engine.AssetExistsForPrecache(path))
            AssemblyLamp.SetProgram(Engine.PrecacheObjectBank(path, ["X2.AssemblyBelt"], 9, 9, 42, 0, 64, 1));
    }

    internal void Initialize(AssemblyMotion motion, int slot)
    {
        Motion = motion;
        Order = 10 + slot;
        Origin = motion.Origin;
        dispatcher = Engine.Entities.GetReferenceTo(X2EnemyFactories.EnsureDispatcher(Engine));
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        Visible = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        bool running = Motion.Running;
        bool wait = running && Motion.Middle && Motion.Action == 0 &&
            Scrambler.AcceptPopulation(dispatcher.Target.ScramblerCount) && !TryMakeScrambler();
        int before = Motion.Action;
        Motion.Advance(wait);
        if (before == 2 && Motion.Action == 4)
            lamp = AssemblyLamp.Start(this);
        else if (before == 4 && Motion.Action != 4)
        {
            lamp?.Target?.Stop();
            lamp = null;
        }
        if (Motion.State == 0)
        {
            Kill();
            return;
        }
        if (!running) return;
        Origin = Motion.Origin;
        Velocity = Motion.Velocity;
        Show(Motion.Pose);
        if (!Motion.Middle) return;

        if ((dispatcher.Target.CurrentLogicCounter & 7) == 0)
            Engine.PlayNativeSound(OriginalGame.X2, 0x72, "Factory belt", nameof(AssemblyBelt), "Song-19");

        var player = Engine.Player;
        if (player is not { Alive: true, Dying: false } || player.Health <= 0 || player.InputLocked) return;
        var box = player.Hitbox.RoundOriginToFloor();
        var point = PixelOrigin;
        if (point.X + 8 < box.Left || point.X - 8 > box.Right ||
            point.Y - 8 < box.Top || point.Y - 24 > box.Bottom) return;
        player.Origin += (point.X - player.PixelOrigin.X, 0);
        Motion.Batch.Touched = true;
    }

    private bool TryMakeScrambler()
    {
        var actors = dispatcher.Target;
        if (!actors.HasFreeEnemySlot || !Engine.Entities.TryCreate<Scrambler>(out var reference)) return false;
        var body = reference.Target;
        if (!((IX2CameraActorSlotSource)actors).TryReserveCameraActorUntilDeath(body, out var slot))
            throw new InvalidOperationException("Factory enemy slot changed during admission.");
        body.BeginAssembly(this, slot);
        body.Spawn();

        // $07:F2F3 failure only suppresses the cover, never the body or the belt.
        var small = SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40);
        if (small.Pool.HasFree && Engine.Entities.TryCreate<AssemblyCover>(out var coverRef))
        {
            var cover = coverRef.Target;
            if (!small.TryReserveUntilDeath(cover, out var effect))
                throw new InvalidOperationException("Factory effect slot changed during admission.");
            cover.Initialize(this, body, effect.Address == 0 ? 0 : (effect.Address - 0x1818) / 32);
            cover.Spawn();
        }
        return true;
    }
}

internal sealed class AssemblyCover : AssemblyPart
{
    private EntityReference<AssemblyBelt> item = null!;
    private EntityReference<Scrambler> body = null!;
    private AssemblyCoverMotion motion = new();
    public override byte? OriginalObjectPriority => 0;
    public override byte? OriginalObjectPalette => 4;

    [Precache]
    internal static void Precache()
    {
        Engine.PrecacheEntityAssets<Scrambler>();
        const string path = "Objects/X2/AssemblyCover.bin";
        if (Engine.AssetExistsForPrecache(path))
            Engine.PrecacheObjectMasks(path, "X2.AssemblyCover", 28, 17, Scrambler.Data.Key, "Assembly", 28);
    }

    internal void Initialize(AssemblyBelt owner, Scrambler receiver, int slot)
    {
        body = Engine.Entities.GetReferenceTo(receiver);
        item = Engine.Entities.GetReferenceTo(owner);
        Order = 200 + slot;
        Origin = owner.PixelOrigin - (0, 28);
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        Show(0);
        body.Target.SetAssemblyMask(0);
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (item.Target is not { Alive: true, MarkedToRemove: false } belt)
        {
            Kill();
            return;
        }
        motion.Advance(belt.Motion.Station);
        if (motion.State == 0)
        {
            Kill();
            return;
        }
        Origin = belt.PixelOrigin - (0, 28);
        Show(motion.Pose);
        body.Target?.SetAssemblyMask(motion.Pose);
    }

    protected override void OnDeath()
    {
        body.Target?.SetAssemblyMask(-1);
        base.OnDeath();
    }
}
