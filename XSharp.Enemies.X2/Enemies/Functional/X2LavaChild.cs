using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>The two $31 records validate the same $2E owner independently.</summary>
internal abstract class X2LavaChild : Sprite
{
    private ushort nativeSlot;
    private bool retiring;

    internal EntityReference<X2LavaRise>? Lava { get; set; }
    public override int ControllerPriority => nativeSlot == 0 ? 0 : 100 + (nativeSlot - 0x0D18) / 64;
    public override bool InitializeInCurrentUpdate => true;
    protected override bool ContactsEnabledByDefault => false;
    protected override bool AutomaticallyRetireOffscreen => false;
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }

    internal void Reserve(SnesObjectSlot slot)
    {
        nativeSlot = slot.Address;
        Origin = slot.ApplyFractions(Origin);
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Visible = Animating = KillOnOffscreen = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.FreezingSprites) return;
        if (retiring)
        {
            Kill();
            return;
        }
        if (Lava?.Target is not { Alive: true, MarkedToRemove: false, Exiting: false } owner)
        {
            Visible = false;
            retiring = true;
            return;
        }
        Advance(owner);
    }

    protected abstract void Advance(X2LavaRise owner);
}

/// <summary>$07:E42A consumes the command before advancing group $B3 and
/// submitting a changed page from the directory at $05:85B9.</summary>
internal sealed class X2LavaTiles : X2LavaChild
{
    private int period, command;
    internal int Page { get; private set; }
    internal int Remaining { get; private set; }

    internal void Request(int selector) => command = selector;

    protected override void Advance(X2LavaRise owner)
    {
        bool upload = command >= 0;
        if (upload)
        {
            Page = 0;
            Remaining = period = command == 1 ? 2 : 8;
            command = -1;
        }
        if (--Remaining == 0)
        {
            Page = (Page + 1) % 3;
            Remaining = period;
            upload = true;
        }
        if (upload) Engine.UpdateX2VolcanoTiles(Page, true);
    }
}

/// <summary>$07:E309 drives the vent head. Layer-two map recipes draw
/// the column left behind as it rises, and erase those rows on descent.</summary>
internal sealed class X2LavaVent : X2LavaChild
{
    internal const string Sheet = "X2 Stag Vent";
    private enum Phase { Setup, Low, Prepare, Lift, High, Fall }
    private Phase phase;
    private bool fast = true;
    private int remaining, animationTick;
    public override byte? OriginalObjectPalette => 6;

    protected override void OnCreate()
    {
        base.OnCreate();
        MirrorAnimationFromDirection = false;
        if (Engine.GetSpriteSheetByName(Sheet)?.GetFrameSequence("Original") == null) return;
        SpriteSheetName = Sheet;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void Advance(X2LavaRise owner)
    {
        switch (phase)
        {
            case Phase.Setup:
                Origin += new Vector(920, 1648) - Origin.RoundToFloor();
                remaining = 20;
                phase = Phase.Low;
                return;

            case Phase.Low:
                if (--remaining != 0) break;
                phase = Phase.Prepare;
                remaining = 9;
                Velocity = (0, -1);
                break;

            case Phase.Prepare:
                if (--remaining != 0)
                {
                    Origin += Velocity;
                    break;
                }
                phase = Phase.Lift;
                Velocity = (0, -8);
                animationTick = 0;
                fast = true;
                Layer = 1;
                WriteRow(1280, 3);
                Engine.PlayNativeSound(OriginalGame.X2, 0x72, "Lava jet", nameof(X2LavaVent), "Song-16");
                owner.PostCommand(1);
                break;

            case Phase.Lift:
                Origin += Velocity;
                if (Origin.Y.Floor() <= 1376)
                {
                    Origin += (0, 1376 - Origin.Y.Floor());
                    phase = Phase.High;
                    remaining = 180;
                }
                EmitOnEvenTick();
                ApplyColumn(owner, rising: true);
                break;

            case Phase.High:
                if (--remaining == 0)
                {
                    phase = Phase.Fall;
                    animationTick = 0;
                    fast = false;
                    Velocity = (0, 4);
                    owner.PostCommand(0);
                }
                EmitOnEvenTick();
                break;

            case Phase.Fall:
                Origin += Velocity;
                if (Origin.Y.Floor() > 1640)
                {
                    Origin += (0, 1640 - Origin.Y.Floor());
                    remaining = 180;
                    phase = Phase.Low;
                    Layer = 0;
                    WriteRow(1280, 7);
                }
                else ApplyColumn(owner, rising: false);
                break;
        }
        CheckContact();
        int duration = fast ? 2 : 8;
        animationTick = (animationTick + 1) % (duration * 3);
        if (CurrentAnimation != null)
        {
            SetCurrentAnimationByName("Original", animationTick / duration);
            Animating = false;
            Visible = X2ActorCulling.IsInsideDrawWindow(PixelOrigin.X.Floor(), PixelOrigin.Y.Floor(),
                Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor());
        }
    }

    private void EmitOnEvenTick()
    {
        if ((ILogicClockSource.GetTick(this) & 1) == 0) X2LavaProjectile.Emit(this);
    }

    private void CheckContact()
    {
        if (Engine.Player is not { Alive: true, Dying: false, TakingDamage: false, IsDamageImmune: false } player ||
            player.Health <= 0) return;
        var box = player.Hitbox - player.Origin + player.Origin.RoundToFloor();
        var center = Origin.RoundToFloor() + (0, 116);
        if (box.Right >= center.X - 27 && box.Left <= center.X + 27 &&
            box.Bottom >= center.Y - 122 && box.Top <= center.Y + 122) Hurt(player, 8);
    }

    private void ApplyColumn(X2LavaRise owner, bool rising)
    {
        int row = owner.BackgroundY(Origin.Y.Floor());
        if ((row & 15) != 8) return;
        // $06:CDE6 has the repeating low bytes 4,6,5.
        WriteRow(row, rising ? 4 + (2 * (row >> 4 & 15)) % 3 : 8);
    }

    private static void WriteRow(int y, int command)
    {
        // The six stage-04 programs each replace one horizontal strip
        // of three maps. Use the layout's own atlas offset for each ID.
        var layout = Engine.World.BackgroundLayout;
        if (layout == null || layout.Width < 1968 || (uint)y >= layout.Height) return;
        ReadOnlySpan<int> maps = command switch
        {
            3 => [16, 17, 18],
            4 => [13, 14, 15],
            5 => [10, 11, 12],
            6 => [7, 8, 9],
            7 => [21, 19, 20],
            _ => [0, 0, 0]
        };
        for (int i = 0; i < maps.Length; i++)
            layout.SetMapLocal((1920 + 16 * i, y), Engine.ResolveLevelMap("BackgroundTilemap", maps[i], true));
    }
}
