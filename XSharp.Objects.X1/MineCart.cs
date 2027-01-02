using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Gameplay.X1;
using XSharp.Enemies.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.Common;

namespace XSharp.Objects.X1;

/// <summary>X1 USA common object 2B, entry $88:97BA. Rideable mine cart with original slope
/// acceleration, five-pixel speed cap, ledge launch history and quarter-speed landing rebound.</summary>
public sealed class MineCart : OriginalObjectSprite, INativeWeaponAttack
{
    public OriginalGame WeaponGame => OriginalGame.X1;
    public byte NativeWeaponIndex => 0x1B;
    public static OriginalObjectDefinition Data { get; } = new(typeof(MineCart));
    public override OriginalObjectDefinition Definition => Data;
    private static readonly ControlData Control = LoadControl();
    public Direction StartDirection { get; set; } = Direction.RIGHT;
    private FixedSingle[] historyY = new FixedSingle[8];
    private byte historyIndex, animationTick, bodyFrame, crashTimer;
    private short vx, vy;
    private bool hadRider;
    private enum Motion : byte { Idle, Roll, Fall, Rise, Wreck, StartRoll }
    private Motion mode;
    private byte contact, below, side, airborne;
    private bool uphill;
    [Precache]
    internal static void Precache()
    {
        OriginalObjectDefinition.Precache(Data);
        Engine.PrecacheEntityAssets<MineCartFragment>();
        Engine.PrecacheEntityAssets<MineCartDust>();
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        mode = Motion.Idle;
        historyIndex = bodyFrame = 0;
        animationTick = 3;
        crashTimer = 0;
        vx = vy = 0;
        hadRider = false;
        Visible = true;
        historyY = Enumerable.Repeat(Origin.Y, 8).ToArray();
        CollisionData = CollisionData.SOLID;
        contact = below = side = airborne = 0;
        uphill = false;
        CheckCollisionWithWorld = false;
        Direction = StartDirection;
    }
    // $86:CE43. The rider uses the wider 24x11 box independently.
    private static readonly X1TerrainCollider Terrain = new(0, 4, 15, 12, 12);
    private static byte ReadTerrain(X1TerrainSample p) =>
        (byte) (Engine.World.ForegroundLayout.GetMapFrom(new Vector(p.X, p.Y) + Consts.WORLD_OFFSET)?.CollisionData ?? 0);

    protected override void OnThink()
    {
        base.OnThink();
        if (mode == Motion.Wreck)
        {
            AdvanceCrash();
            return;
        }

        Vector previous = Origin;
        bool riding = HasRider();
        historyY[historyIndex] = previous.Y.Floor();
        historyIndex = (byte) ((historyIndex + 1) & 7);
        // $88:9809 writes this before processing last visit's side contact.
        if (vx != 0)
            Direction = vx < 0 ? Direction.LEFT : Direction.RIGHT;

        switch (mode)
        {
            case Motion.Idle:
                if (riding)
                {
                    vx = (short) (StartDirection.GetHorizontalSignal() * 0x100);
                    mode = Motion.StartRoll;
                }
                break;

            case Motion.StartRoll:
                // $88:98B6 resets the wheel clock. The first step is on
                // the following update, both at boarding and on landing.
                animationTick = 3;
                bodyFrame = 0;
                SetCurrentAnimationByName("Original", 0);
                Animating = false;
                uphill = false;
                mode = Motion.Roll;
                break;

            case Motion.Roll:
                if (HandleWall()) return;
                Roll();
                break;

            case Motion.Rise:
            case Motion.Fall:
                if (HandleWall()) return;
                TickRolling();
                if (mode == Motion.Fall && (contact & 4) != 0)
                {
                    int rebound = -vy >> 2;
                    if (rebound < 0xC0)
                    {
                        // $88:99E9 clears +$2F before the same visit's terrain
                        // pass. A slope needs the grounded four-pixel probe.
                        airborne = 0;
                        mode = Motion.StartRoll;
                    }
                    else
                    {
                        vy = (short) rebound;
                        mode = Motion.Rise;
                    }
                }
                else
                {
                    vy -= 13;
                    Move();
                    if (mode == Motion.Rise && vy < 0)
                        mode = Motion.Fall;
                    else if (vy < -0x300)
                        vy = -0x300;
                }
                break;
        }

        // $88:981D runs even on a parked cart and on state transitions.
        var result = X1EnemyTerrain.Resolve(Origin, (ushort)previous.X.Floor(), (ushort)previous.Y.Floor(),
            vy, 0, airborne, Direction == Direction.RIGHT, Terrain, ReadTerrain, below, side);
        Origin = result.Origin;
        contact = result.Contact;
        below = result.Below;
        side = result.Side;
        airborne = result.Airborne;
        Velocity = (FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(-vy));

        // $88:982C..984F copies only the integer displacement. First
        // contact aligns the feet without transferring the cart's speed.
        var delta = Origin.RoundToFloor() - previous.RoundToFloor();
        if (riding && hadRider)
            Engine.Player.CarryWithMomentum(delta, Velocity.X);
        else if (riding)
            Engine.Player.Origin += delta.YVector;
        hadRider = riding;

        // $88:9869 checks both $86:CE4D/$CE51 spike boxes after moving
        // the rider. They also apply while parked, independently of attack 1B.
        if (Engine.Player is { Alive: true, Dying: false, NoClip: false, MarkedToRemove: false } player)
        {
            var box = player.Hitbox;
            var center = PixelOrigin;
            if (box.Top.Floor() <= center.Y + 7 && box.Bottom.Floor() >= center.Y - 5 &&
                (box.Left.Floor() <= center.X - 21 && box.Right.Floor() >= center.X - 31 ||
                 box.Left.Floor() <= center.X + 31 && box.Right.Floor() >= center.X + 21))
                Hurt(player, 2);
        }
    }

    private void Move() =>
        Origin += new Vector(FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(-vy));

    private void Roll()
    {
        if ((Engine.FrameCounter & 3) == 0)
            Engine.PlayNativeSound(OriginalGame.X1, 0x37, "Mine Cart rolling", GetType().FullName);
        int slope = below switch { 1 or 2 => 0, 3 or 4 => 1, >= 5 and <= 8 => 2, >= 9 and <= 12 => 3, _ => 4 };
        if (uphill && slope == 4)
        {
            // $88:98E7 indexes one word past the advanced ring cursor.
            int rise = historyY[(historyIndex + 1) & 7].Floor() - Origin.Y.Floor();
            vy = (short) (System.Math.Max(0, rise) * 32);
            airborne = 0xFF;
            mode = Motion.Rise;
            return;
        }
        if ((contact & 4) == 0)
        {
            airborne = 13;
            mode = Motion.Fall;
            return;
        }

        bool right = vx > 0 || (vx == 0 && Direction == Direction.RIGHT);
        int category = slope == 4 ? right ? 4 : 5 : right ? Control.SlopeReverse[slope] : slope;
        int acceleration = Control.AccelerationFlags[category * 2];
        uphill = (Control.AccelerationFlags[category * 2 + 1] & 32) != 0;
        // $82:8174/8195 integrate both components before $88:9952
        // limits the stored horizontal speed. Landing keeps the old vy.
        vx += (short) (right == uphill ? -acceleration : acceleration);
        Move();
        vx = (short) System.Math.Clamp((int)vx, -0x500, 0x500);
        TickRolling();
    }

    private bool HandleWall()
    {
        if ((contact & 3) == 0)
            return false;
        int sign = vx < 0 ? -1 : 1;
        if (side == (byte) CollisionData.SOLID2)
        {
            ScatterImpactDust(Origin, sign);
            mode = Motion.Wreck;
            crashTimer = 0;
            CollisionData = CollisionData.NONE;
            vx = vy = 0;
            return true;
        }
        if (side == (byte) CollisionData.BREAKABLE)
        {
            for (int dy = 16; dy >= -16; dy -= 16)
                Engine.World.ForegroundLayout.TryBreakMap(Origin.RoundToFloor() + (sign * 27, dy) + Consts.WORLD_OFFSET);
        }
        else
            vx = (short) -vx;
        return false;
    }

    // $88:9BC5 creates attack 1B only on boarding. $81:A76E mirrors the
    // cart until retirement, even if X has jumped off. Its $86:C036 rectangle
    // is identical to the deck, so use the cart's own contact pair.
    private void Strike(Entity entity)
    {
        if (mode != Motion.Idle && entity is Enemy enemy)
            Hurt(enemy, X1EnemyDamageData.Common[NativeWeaponIndex]);
    }

    protected override void OnStartTouch(Entity entity)
    {
        base.OnStartTouch(entity);
        Strike(entity);
    }

    protected override void OnTouching(Entity entity)
    {
        base.OnTouching(entity);
        Strike(entity);
    }

    // $88:9A29 chooses animation 3. Its final flag is read on the
    // update after image 8 appears. The wreck keeps moving offscreen.
    private void AdvanceCrash()
    {
        if (crashTimer == 0)
        {
            Engine.PlayNativeSound(OriginalGame.X1, 0x23, "Mine Cart crash", GetType().FullName);
            Engine.SpawnX1ImpactExplosion(Origin.RoundToFloor());
            vx = (short)(Direction.GetHorizontalSignal() * 0x100);
            vy = 0x400;
        }
        if (crashTimer <= 8)
        {
            SetCurrentAnimationByName("Original", crashTimer < 2 ? 0 : crashTimer < 7 ? 7 : 8);
            Animating = false;
            if (crashTimer++ == 8)
                ScatterFragments();
        }
        else
        {
            vy = unchecked((short)(vy - 0x40));
            Velocity = (FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(-vy));
            Origin += Velocity;
        }
        Visible = (Engine.FrameCounter & 1) != 0;
    }

    // $88:9B70 allocates effect 09/00 before consuming each pair of offsets.
    private void ScatterImpactDust(Vector position, int sign)
    {
        var edge = position.RoundToFloor() + (22 * sign, -8);
        for (int i = 0; i < 8; i++)
        {
            if (Engine.FindFreeX1SmallEffectSlot(31) is not { } slot) break;
            MineCartDust dust = Engine.Entities.Create<MineCartDust>();
            dust.NativeSlot = slot;
            dust.Origin = edge + (Engine.RNG.NextValue() & 7, Engine.RNG.NextValue() & 31);
            dust.Layer = Layer;
            Engine.RetainX1SmallEffectPosition(dust, slot);
            dust.Spawn();
        }
    }

    private void ScatterFragments()
    {
        for (int i = 0; i < 8; i++)
        {
            if (Engine.FindFreeX1SmallEffectSlot(31) is not { } slot) break;
            var piece = X1TerrainDebrisControl.EmitMineCart(i, Origin, Engine.RNG.NextValue);
            MineCartFragment fragment = Engine.Entities.Create<MineCartFragment>();
            fragment.NativeSlot = slot;
            fragment.Variant = piece.Variant;
            fragment.Origin = piece.Origin;
            fragment.InitialVx = piece.Vx;
            fragment.InitialVy = piece.Vy;
            fragment.Layer = Layer;
            Engine.RetainX1SmallEffectPosition(fragment, slot);
            fragment.Spawn();
        }
    }

    private void TickRolling()
    {
        if (--animationTick == 0)
        {
            animationTick = 3;
            bodyFrame ^= 1;
        }
        SetCurrentAnimationByName("Original", bodyFrame);
        Animating = false;
    }
    private bool HasRider()
    {
        if (Engine.Player is not { Alive: true, NoClip: false, Static: false, MarkedToRemove: false } player ||
            player.Dying || !player.CanBeCarriedWhenLanded || player.Velocity.Y < 0)
            return false;
        var box = player.Hitbox;
        return box.Right > Origin.X - 24 && box.Left < Origin.X + 24 && (box.Bottom - (Origin.Y - 11)).Abs <= 1;
    }
    protected override void DoPhysics()
    {
    }
    private static ControlData LoadControl()
    {
        using var stream = typeof(MineCart).Assembly.GetManifestResourceStream("XSharp.Objects.X1.Assets.Objects.MineCart.control.json")
            ?? throw new InvalidDataException("Missing mine-cart original tables.");
        var data = JsonSerializer.Deserialize<ControlData>(stream) ?? throw new InvalidDataException("Missing cart control metadata.");
        if (data.RomSha1 != Data.Art.RomSha1 || data.SlopeReverse.Length != 4 || data.AccelerationFlags.Length != 12)
            throw new InvalidDataException("Invalid original mine-cart control tables.");
        return data;
    }
    private sealed class ControlData
    {
        public ControlData()
        {
        }
        public string RomSha1
        {
            get; set;
        }
        public int[] SlopeReverse { get; set; } = [];
        public int[] AccelerationFlags { get; set; } = [];
    }
}
