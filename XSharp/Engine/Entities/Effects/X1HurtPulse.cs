using XSharp.Engine.Content;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Effects;

// $AF:CB64. The final pose sets bit 7 on entry, so its four-tick
// duration is never exhausted. The next dispatch frees the record.
internal readonly record struct X1HurtPulseFrame(int Age)
{
    internal int Image => Age / 4;
    internal int Remaining => 4 - Age % 4;
    internal int Cursor => 0xCB64 + 3 * Image;
    internal int Flags => Image == 4 ? 0x80 : 0;
    internal bool CanAdvance(bool recoil) => recoil && Flags == 0;

    // X[small] already composites the five spark patterns onto the blue
    // player or the bright recoil silhouette. Reuse the matching cells.
    internal int Pose => Age switch
    {
        0 => 4, 1 => 5, < 12 => 4 + (Age & ~1), < 16 => 16, _ => 17
    };
}

/// <summary>Small effect $0B/00. The X1 pose and the spark use separate
/// draw queues. Mixed equipment retains the combined cuts.</summary>
public sealed class X1HurtPulse : Sprite, IX1SmallPoolEffect, IPlayerPoseEffect
{
    internal const string WhitePalette = "X1 body recoil spark";
    internal const string SparkPalette = "X1 recoil spark";
    internal const string OutlinePalette = "X1 recoil outline";
    internal const string CorePalette = "X1 recoil core";
    private int age;
    private X1HurtPulseFrame Frame => new(age);
    [field: XSharp.Serialization.NamedSnapshotOnly]
    internal byte RetainedQueue { get; set; }
    public int NativeSlot { get; private set; }
    public int Image => Frame.Image;
    public int Remaining => Frame.Remaining;
    public int Cursor => Frame.Cursor;
    public int Flags => Frame.Flags;
    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }

    // $81:870D tests bit 0 of the recoil script. $AF:A44F contains
    // a four-tick pose followed by one tick with that bit set.
    internal static bool Triggered(int tick) => tick == 5;

    // $81:9C70 allocates before the small effect pass. The player moves
    // before $81:F0D7 initializes the integer coordinates of the slot.
    public static void Emit()
    {
        if (Engine.CurrentGame != OriginalGame.X1 || !Engine.UseOriginalObjectSlots ||
            Engine.FindFreeX1SmallEffectSlot(31) is not int slot)
            return;
        X1HurtPulse pulse = Engine.Entities.Create<X1HurtPulse>();
        if (pulse == null)
            return;
        pulse.NativeSlot = slot;
        pulse.Origin = Engine.Player.Origin.RoundToFloor();
        Engine.RetainX1SmallEffectPosition(pulse, slot);
        pulse.Spawn();
    }

    private void Follow(Player player) =>
        Origin += player.Origin.RoundToFloor() - Origin.RoundToFloor();

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = Animating = Visible = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        age = 0;
        if (Engine.Player is { } player)
            Follow(player);
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Player is not { Alive: true } player)
        {
            Kill();
            return;
        }
        // $81:F103 follows before testing $86:DC64, even on release.
        // The captured $2E pose thus occupies a slot for just one tick.
        Follow(player);
        if (!Frame.CanAdvance(player.TakingDamage && !player.IsCaptured))
        {
            Kill();
            return;
        }
        var view = Engine.WorldCameraLeftTop;
        Visible = !OutsideX1Viewport(Origin.X.Floor() - view.X.Floor(), Origin.Y.Floor() - view.Y.Floor(),
            Engine.Camera.Width.Floor(), Engine.Camera.Height.Floor());
        age++;
    }

    public override void Render(IRenderTarget target)
    {
        if (!Alive || MarkedToRemove || !Visible || Engine.Player is not { TakingDamage: true, SeparateX1Recoil: true } player)
            return;
        if (Engine.PlayerArmorEquipment.Body?.Game == OriginalGame.X1)
        {
            Engine.RenderX1BodyPulse(target, Frame.Image, PixelOrigin, Engine.GetPaletteByName(WhitePalette));
            return;
        }
        DrawPulse(player, target, PixelOrigin, Frame.Image);
    }

    internal static void DrawPulse(Player player, IRenderTarget target, Vector point, int image,
        string sparkPalette = SparkPalette, string corePalette = CorePalette)
    {
        // Isolate the spark inks from the five shared blue cuts. The
        // effect has its own draw order and does not mirror with X.
        var row = player.SpriteSheet.GetFrameSequence("TakingDamage");
        var bands = player.SpriteSheet.GetFrameSequence("X1RecoilBands");
        void Draw(SpriteSheet.Frame frame, int shift = 0, string palette = null) =>
            player.CurrentAnimation.Render(target, frame, point + (0, shift),
                player.DefaultDirection.Oposite(), Engine.GetPaletteByName(palette ?? sparkPalette));

        switch (image)
        {
            case 0: Draw(row[5], -1); break;
            case 1: Draw(row[8], 1); break;
            case 2:
                Draw(bands[0], palette: OutlinePalette);
                Draw(bands[1], palette: corePalette);
                break;
            case 3: Draw(bands[2]); break;
            case 4: Draw(row[17]); break;
        }
    }

    public PlayerPoseOverlay? GetPlayerPose(Player player)
    {
        if (!player.TakingDamage || player.IsCaptured || player.SeparateX1Recoil)
            return null;
        var frames = player.SpriteSheet?.GetFrameSequence("TakingDamage");
        if (frames == null || frames.Count <= Frame.Pose)
            return null;
        return new PlayerPoseOverlay(player.SpriteSheetName, frames[Frame.Pose].Index) { UseEquipment = true };
    }
}
