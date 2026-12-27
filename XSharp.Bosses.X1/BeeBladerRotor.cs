using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X1;

// $82:F465, independent of the ship's animation and camera lock.
[XSharp.Serialization.Serializable]
internal sealed class BeeBladerRotorMotion
{
    internal int Phase { get; private set; } = 2;
    internal int Image { get; private set; }
    internal int SoundTimer { get; private set; }
    internal int Gravity { get; private set; }
    internal Vector Origin { get; private set; }
    internal Vector Velocity { get; private set; }
    internal bool Visible { get; private set; }

    internal BeeBladerRotorMotion(Vector origin, Vector velocity)
    {
        Origin = origin;
        Velocity = velocity;
    }

    internal bool Advance(BeeBladerMotion? parent, int cameraX, int cameraY, out bool playSound)
    {
        // $82:806E tests the previous position, before copying the owner's words.
        playSound = (uint)(Origin.X.Floor() - cameraX + 64) < 384 &&
            (uint)(Origin.Y.Floor() - cameraY + 64) < 352 && ++SoundTimer == 6;
        if (playSound)
            SoundTimer = 0;

        Image = (Image + 1) & 3;
        bool released = Phase == 4;
        if (released)
        {
            Velocity -= (0, FixedSingle.FromSubpixels(Gravity));
            Origin += Velocity;
        }
        else
        {
            if (parent == null)
                return false;
            Origin = Origin - Origin.RoundToFloor() + (parent.X >> 8, parent.Y >> 8);
            if (parent.Health == 0)
            {
                // $82:F4B7 initializes the launch but does not integrate until $82:F4D2.
                Phase = 4;
                Velocity = (0, -2);
                Gravity = 32;
            }
        }
        Visible = InDrawWindow(Origin, cameraX, cameraY);
        return !released || Visible;
    }

    // $82:808F. The bounds apply to the origin, not to individual tiles.
    internal static bool InDrawWindow(Vector position, int cameraX, int cameraY,
        int width = 256, int height = 224) =>
        (uint)(position.X.Floor() - cameraX + 96) < (uint)(width + 192) &&
        (uint)(position.Y.Floor() - cameraY + 80) < (uint)(height + 160);
}

internal sealed class BeeBladerRotor : Sprite, IX1GravityPoolEffect, IX1HighwayController
{
    // An optional local art package supplies the four native rotor images.
    internal static readonly EnemyDefinition? Data =
        typeof(BeeBladerRotor).Assembly.GetManifestResourceInfo("XSharp.Bosses.X1.Assets.Enemies.BeeBladerRotor.json") != null
        ? new(typeof(BeeBladerRotor), new(EnemyMotion.Stationary, Damage: 0), nativeAnimation: true)
        : null;

    [Precache]
    internal static void Precache()
    {
        if (Data != null)
            EnemyDefinition.Precache(Data);
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        if (Data == null)
            return;
        SpriteSheetName = Data.Key;
        PaletteName = BeeBlader.BodyPalette;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    public override byte? OriginalObjectPalette => 4;
    public int NativeSlot { get; private set; }
    public override int ControllerPriority => 200 + NativeSlot;
    public override bool UpdateAfterCamera => true;
    public override bool InitializeInCurrentUpdate => true;
    internal ushort OwnerAddress { get; private set; }
    internal BeeBladerRotorMotion Motion { get; private set; }
    byte IX1GravityPoolEffect.StoredGravity => Motion is { Phase: 4 }
        ? (byte)Motion.Gravity : Engine.RetainedX1EffectGravity(this);

    void IX1HighwayController.Measure(ref XSharp.Engine.Timing.X1HighwayMainWork work, int x)
    {
        if (Motion is { Phase: 4, Visible: true })
            work.BeeRotor(Motion.Image, Origin.Y.Floor() - Engine.WorldCameraLeftTop.Y.Floor());
    }
    private EntityReference<BeeBlader> owner;

    // $82:B8FB clears only the integer coordinates. The hidden first update
    // selects the initial image, preserving fractions and both speed words.
    internal static void Emit(BeeBlader ship, ushort address)
    {
        if (Engine.FindFreeX1SmallEffectSlot(Engine.UseOriginalObjectSlots ? 31 : Consts.MAX_ENTITIES) is not int slot)
            return;
        BeeBladerRotor rotor = Engine.Entities.Create<BeeBladerRotor>();
        if (rotor == null)
            return;
        rotor.NativeSlot = slot;
        rotor.owner = Engine.Entities.GetReferenceTo(ship);
        rotor.OwnerAddress = address;
        rotor.Origin = Vector.NULL_VECTOR;
        Engine.RetainX1SmallEffectPosition(rotor, slot);
        rotor.Motion = new(rotor.Origin, rotor.Velocity);
        rotor.Spawn();
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        Visible = Animating = KillOnOffscreen = false;
        Velocity = Motion.Velocity;
    }

    protected override void OnThink()
    {
        base.OnThink();
        var view = Engine.WorldCameraLeftTop;
        var parent = owner?.Target is { Alive: true, MarkedToRemove: false } ship ? ship.Motion : null;
        bool alive = Motion.Advance(parent, view.X.Floor(), view.Y.Floor(), out bool sound);
        if (sound)
            Engine.PlayNativeSound(OriginalGame.X1, 0x1C, "Bee Blader rotor", nameof(BeeBladerRotor));
        PlaceWithoutCollision(Motion.Origin);
        Velocity = Motion.Velocity;
        Visible = Motion.Visible;
        if (Data != null)
        {
            SetCurrentAnimationByName("Original", Motion.Image);
            Animating = false;
        }
        if (!alive)
            Kill();
    }

    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }

    // Keep a visible mechanical fallback for installations without local art.
    public override void Render(IRenderTarget target)
    {
        if (Data != null)
        {
            base.Render(target);
            return;
        }
        if (!Alive || MarkedToRemove || !Visible || InvisibleOnNextFrame)
            return;
        var hub = Origin.RoundToFloor() - (12, 41);
        var ink = new Color(16, 24, 48);
        var steel = new Color(99, 132, 165);
        var light = new Color(222, 239, 255);
        void Bar(int x, int y, int width, int height, Color color) =>
            Engine.FillRectangle(new Box(hub.X + x, hub.Y + y, width, height), color, FadingControl);
        int radius = Motion.Image switch { 0 => 62, 2 => 8, _ => 32 };
        int skew = Motion.Image switch { 1 => -1, 3 => 1, _ => 0 };
        foreach (int side in (ReadOnlySpan<int>)[-1, 1])
        {
            int x = side < 0 ? -radius : 0;
            int y = side * skew * 2;
            Bar(x, y - 3, radius, 7, ink);
            Bar(x + 1, y - 2, radius - 2, 4, steel);
            Bar(x + 3, y - 2, radius - 6, 1, light);
            Bar(x + (side < 0 ? 2 : radius - 5), y - 2, 3, 5, new Color(255, 181, 24));
        }
        Bar(-8, -5, 16, 10, ink);
        Bar(-5, -8, 10, 16, ink);
        Bar(-6, -4, 12, 8, steel);
        Bar(-4, -6, 8, 12, steel);
        Bar(-4, -5, 7, 2, light);
        Bar(-3, -2, 6, 6, ink);
        Bar(-2, -2, 4, 4, new Color(255, 181, 24));
    }
}
