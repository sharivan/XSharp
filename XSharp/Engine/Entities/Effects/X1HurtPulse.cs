using XSharp.Engine.Content;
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

/// <summary>Small effect $0B/00. Its display is part of the player pose,
/// while the small slot lifetime and coordinates belong to the effect.</summary>
public sealed class X1HurtPulse : Sprite, IX1SmallPoolEffect, IPlayerPoseEffect
{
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

    public PlayerPoseOverlay? GetPlayerPose(Player player)
    {
        if (!player.TakingDamage || player.IsCaptured)
            return null;
        var frames = player.SpriteSheet?.GetFrameSequence("TakingDamage");
        if (frames == null || frames.Count <= Frame.Pose)
            return null;
        return new PlayerPoseOverlay(player.SpriteSheetName, frames[Frame.Pose].Index) { UseEquipment = true };
    }
}
