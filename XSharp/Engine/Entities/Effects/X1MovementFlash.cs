namespace XSharp.Engine.Entities.Effects;

/// <summary>The detached X1 dash spark ($0B/01) and short wall kick ($10/0E)
/// share the pool and its first-update dispatch, but use different clocks.</summary>
public sealed class X1MovementFlash : SpriteEffect, IX1SmallPoolEffect
{
    public override bool UpdateAfterCamera => true;
    public override bool InitializeInCurrentUpdate => true;
    [field: XSharp.Serialization.NamedSnapshotOnly]
    internal byte RetainedQueue { get; set; }
    public int NativeSlot { get; private set; }
    public bool WallKick { get; private set; }
    private EntityReference<Player> owner;
    private int age;

    public int Image => WallKick ? 0 : 5 + (age < 4 ? 0 : (age - 2) / 2);
    public int Remaining => !WallKick && age < 4 ? 4 - age : 2 - age % 2;
    public int Cursor => WallKick ? (age < 2 ? 0xAECD : 0xAED0) : 0xCB75 + (Image - 5) * 3;
    public int Flags => age == (WallKick ? 2 : 14) ? 0x80 : 0;
    public override byte? OriginalObjectPalette => (byte)(WallKick ? 2 : 1);

    internal static X1MovementFlash Emit(Player player, bool wallKick)
    {
        if (Engine.FindFreeX1SmallEffectSlot(31) is not int slot)
            return null;
        X1MovementFlash flash = Engine.Entities.Create<X1MovementFlash>();
        if (flash == null)
            return null;
        flash.NativeSlot = slot;
        flash.WallKick = wallKick;
        flash.Origin = player.PixelOrigin;
        if (wallKick)
            flash.Origin += (player.Direction == Direction.LEFT ? -14 : 14, player.WallKickFlashOffset());
        else
            flash.owner = Engine.Entities.GetReferenceTo<Player>(player);
        Engine.RetainX1SmallEffectPosition(flash, slot);
        flash.Spawn();
        // $81:9C77 captures facing at emission. Entity.Spawn resets to
        // the default direction before the deferred display dispatcher.
        flash.Direction = player.Direction;
        return flash;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = "X Effects";
        DefaultDirection = Direction.LEFT;
        SetAnimationNames("DashSparkEffect", "WallKickEffect");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        age = 0;
        KillOnOffscreen = Animating = Visible = false;
        SetCurrentAnimationByName(WallKick ? "WallKickEffect" : "DashSparkEffect", 0);
        bool left = Direction == Direction.LEFT;
        if (WallKick)
            CurrentAnimation.Offset = (left ? -6 : -5, -6);
        else
        {
            // $81:F0D7 takes the player's whole position after movement.
            // The slot keeps its fractions and no longer follows the player.
            if (owner?.Target is not Player player)
            {
                Kill();
                return;
            }
            Origin += player.PixelOrigin - PixelOrigin;
            CurrentAnimation.Offset = (left ? 2 : -2, 17);
        }
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Flags != 0 || !WallKick && owner?.Target is not { Alive: true, Dashing: true })
        {
            Kill();
            return;
        }
        age++;
        CurrentAnimation.CurrentFrame = WallKick ? 0 : age - 1;
        Visible = InX1Viewport();
    }

    protected override void DoPhysics() { }
}
