using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;

namespace XSharp.Enemies.X2;

/// <summary>X2 USA $08:F793..F89A: stationary Tubamail generator, thirty-tick
/// preparation and animation-flag releases. Native population limit is three.</summary>
public sealed class TubamailS : OriginalAnimatedEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(TubamailS), new(EnemyMotion.Stationary, EnemyAttack.Spawn, Health: 24, Damage: 2, Speed: 0), nativeAnimation: true)
    {
        // $08:F79E does not read a placement parameter. $08:F855 clears the child's variant.
        PlacementParameters = (_, origin) => new { Origin = origin }
    };

    public override EnemyDefinition Definition => Data;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.PrecacheEntityAssets<CannonDriverAmbient>();
        Engine.PrecacheEntityAssets<TubamailLaunch>();
        Engine.PrecacheEntityAssets<X2EnemyExplosion>();
    }

    [NamedSnapshotOnly] private TubamailSlot slot;
    public override int ControllerPriority => slot.Priority;
    protected override bool AutomaticallyRetireOffscreen => slot.Priority == 0;

    private byte mode, timer;
    private bool entered;
    protected override void InitializeOriginalControl()
    {
        slot = TubamailSlot.Start(this);
        mode = 0;
        timer = 0;
        entered = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        SetOriginalAnimation(0);
    }
    protected override void ThinkOriginalControl()
    {
        if (slot.Releasing)
        {
            RetireForProximity();
            return;
        }
        if (!slot.Begin(this))
            return;
        AdvanceGenerator();
        slot.Submit(this);
    }

    private void AdvanceGenerator()
    {
        if (mode == 0)
        {
            if (!entered)
            {
                SetOriginalAnimation(0);
                timer = 30;
                entered = true;
                return;
            }
            if (--timer != 0)
                return;
            // $08:F81D checks the shared count only before opening.
            int count = slot.Priority != 0 ? X2EnemyFactories.EnsureDispatcher(Engine).TubamailCount :
                Engine.Entities.OfType<Tubamail>().Count(e => !e.Descends && e.Alive && !e.MarkedToRemove);
            if (count >= 3)
            {
                entered = false;
                return;
            }
            PlayNativeSound(0x30, "Tubamail generator preparation"); // $08F829, before opening.
            mode = 2;
            entered = false;
            SetOriginalAnimation(1);
            return;
        }
        AdvanceOriginalAnimation();
        if (OriginalAnimation.Flags == 0)
            return;
        if ((OriginalAnimation.Flags & 128) != 0)
        {
            mode = 0;
            entered = false;
            return;
        }
        if (slot.Priority != 0)
        {
            X2EnemyFactories.EnsureDispatcher(Engine).SpawnGeneratedTubamail(this);
            return;
        }
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES - 8)
            return;
        Tubamail child = Engine.Entities.Create<Tubamail>();
        child.Origin = Origin + (0, -4);
        child.Spawn();
    }
    protected override Box GetHitbox()
    {
        return NativeShape(Definition, 0x06D900);
    }

    protected override void OnExplode()
    {
        // $08:F7EB..F7F6: common explosion followed by F874 with X=0, then X=1.
        // $06:D913 contains 24,26; these are destruction bursts, not child-release cues.
        PlayNativeSound(0x23, "Tubamail generator explosion");
        Engine.SpawnExplosion(Origin, ExplosionEffectSound.NONE);
        PlayNativeSound(0x24, "Tubamail generator left destruction burst");
        PlayNativeSound(0x26, "Tubamail generator right destruction burst");
    }
    internal static Box NativeShape(EnemyDefinition definition, int pointer)
    {
        var data = definition.Art.OriginalAnimation;
        int x = (sbyte) data.Read(pointer, true), y = (sbyte) data.Read(pointer + 1, true);
        int width = data.Read(pointer + 2, true), height = data.Read(pointer + 3, true);
        return new Box(x - width, y - height, width * 2, height * 2);
    }
}

/// <summary>Original object 58, $08:F89B..FAA5. Rises from a generator or descends from
/// a placement, then holds for sixteen ticks before accelerating horizontally.</summary>
internal sealed partial class Tubamail : OriginalAnimatedEnemy, IX2LegacyPlacement
{
    void ISerializableListener.OnDeserialized(Serializer serializer) =>
        IX2LegacyPlacement.Restore(this, serializer, GetConfigurationValue<object?>, SetConfigurationValue<object>);

    public Tubamail()
    {
    }
    public override EnemyDefinition Definition => TubamailS.Data;
    [field: NamedSnapshotOnly]
    public bool Descends { get; set; }

    // $08:F921 selects distinct entry points. All seven standalone events in stage 08 select descent.
    internal static Tubamail PlaceDescending(BaseEngine engine, ushort _, Vector origin)
    {
        if (X2ActorDispatcher.SharesCameraScan(engine))
            X2EnemyFactories.EnsureDispatcher(engine);
        Tubamail child = engine.Entities.Create<Tubamail>(new { Origin = origin, Descends = true });
        child.Place();
        return child;
    }

    [NamedSnapshotOnly] private TubamailSlot slot;
    [field: NamedSnapshotOnly] internal bool SetupOnRelease { get; set; }
    public override bool InitializeInCurrentUpdate => SetupOnRelease;
    public override int ControllerPriority => slot.Priority;
    protected override bool AutomaticallyRetireOffscreen => slot.Priority == 0 && !(NativeX2 && falling);

    private byte mode, timer;
    private short vx, vy;
    private ushort homeY;
    private static ushort NativeY(FixedSingle y) => unchecked((ushort) y.Floor());
    private bool falling;
    internal bool JetActive => !falling || fallStep == FallStep.Setup;
    [Precache]
    internal static void Precache()
    {
        // A standalone placement can be loaded before the generator that owns the shared sheet.
        Engine.PrecacheEntityAssets<TubamailS>();
    }
    protected override void InitializeOriginalControl()
    {
        slot = TubamailSlot.Start(this);
        Health = 4;
        ContactDamage = 1;
        homeY = NativeY(Origin.Y);
        mode = timer = 0;
        vx = vy = 0;
        falling = false;
        fallStep = FallStep.Setup;
        retiring = false;
        FaceToPlayer();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        SetOriginalAnimation(2);
    }
    protected override void ThinkOriginalControl()
    {
        if (slot.Releasing)
        {
            RetireForProximity();
            return;
        }
        if (!falling && !slot.Begin(this, SetupOnRelease))
            return;
        AdvanceChild();
        // $08:F8FA samples the post-motion receiver. The lethal visit
        // still submits the child before $08:FA04 runs on the next pass.
        if (!falling && OwnsWeaponCollisionPass)
            X2RoomEnemy.FirstX2Weapon(this)?.Hit(this);
        if (!MarkedToRemove)
            slot.Submit(this);
    }

    private void AdvanceChild()
    {
        if (falling)
        {
            if (NativeX2)
            {
                AdvanceFall();
                return;
            }
            vx = (short) System.Math.Clamp(vx + Direction.GetHorizontalSignal() * 0x40, -0x480, 0x480);
            vy -= 8;
            MoveOriginal(vx, vy);
            // $08:FA04..FA0D reaches FAA6 after the falling-death controller;
            // $08:FAA6..FAB3 gates command 23 by the global update counter, not local age.
            if ((Engine.FrameCounter & 3) == 0)
                PlayNativeSound(0x23, "Tubamail falling destruction pulse");
            if (--timer == 0 || Landed || BlockedLeft || BlockedRight)
            {
                base.OnBroke();
                Kill();
            }
            return;
        }
        switch (mode)
        {
            case 0:
                vx = 0;
                vy = Descends ? (short) -0x200 : (short) 0x1C0;
                Velocity = (0, FixedSingle.FromSubpixels(-vy));
                timer = 10;
                mode = 1;
                return;
            case 1:
                MoveOriginal(0, vy);
                if (!Descends && timer != 0)
                {
                    timer--;
                    return;
                }
                // $08:F951..F96E and F98B..F9A7 compare unsigned integer Y words.
                // Keep the fraction for motion and through the launch delay.
                ushort y = NativeY(Origin.Y);
                bool atLimit = Descends ? y > unchecked((ushort) (homeY + 192)) : y <= unchecked((ushort) (homeY - 192));
                if (!atLimit)
                {
                    if (Engine.Player is not { } player)
                        return;
                    ushort targetY = NativeY(player.Origin.Y);
                    if (Descends ? y < targetY : y > targetY)
                        return;
                }
                mode = 2;
                return;
            case 2:
                vx = (short) (Direction.GetHorizontalSignal() * 0x1C0);
                vy = 0;
                // $08:F9B5 loads both speeds before the stationary countdown.
                Velocity = (FixedSingle.FromSubpixels(vx), 0);
                timer = 16;
                if (NativeX2) TubamailLaunch.Attach(this);
                mode = 3;
                return;
            case 3:
                if (--timer == 0)
                    mode = 4;
                return;
            default:
                vx = (short) System.Math.Clamp(vx + Direction.GetHorizontalSignal() * 0x40, -0x480, 0x480);
                MoveOriginal(vx, 0);
                return;
        }
    }
    protected override bool OnBreak()
    {
        if (falling)
            return false;
        falling = true;
        Invincible = true;
        ContactDamage = 0;
        if (NativeX2)
        {
            HitResponse = HitResponse.IGNORE;
            InitializeHealth(0);
            timer = 0;
            return false;
        }
        timer = 20;
        if (vx == 0)
        {
            vx = (short) (Direction.GetHorizontalSignal() * 0x1C0);
            vy = 0;
        }
        CheckCollisionWithWorld = true;
        return false;
    }
    protected override void OnExplode()
    {
        if (NativeX2)
            X2EnemyFactories.EnsureDispatcher(Engine).SpawnExplosion(PixelOrigin);
        else
            Engine.SpawnExplosion(Origin, ExplosionEffectSound.NONE);
    }

    protected override Box GetHitbox()
    {
        return TubamailS.NativeShape(Definition, 0x06D905);
    }

    protected override Box GetCollisionBox()
    {
        return GetHitbox();
    }
}
