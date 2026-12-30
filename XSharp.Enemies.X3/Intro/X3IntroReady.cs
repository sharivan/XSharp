using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>$04:976E requests one $0A/01 effect after the dialogue.
/// Its $01:F56E script owns presentation only. X is already active.</summary>
internal sealed class X3IntroReady : Sprite
{
    internal int Remaining { get; private set; }
    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;
    public override int ControllerPriority => 200;

    internal static void Request()
    {
        var pool = Engine.UseOriginalObjectSlots ? SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40) : null;
        if (pool is { Pool.HasFree: false } || !Engine.Entities.TryCreate<X3IntroReady>(out var created)) return;
        var banner = created.Target;
        if (pool != null && !pool.TryReserveUntilDeath(banner, out _))
        {
            banner.Spawn();
            banner.Kill();
            return;
        }
        banner.Origin = Engine.Camera.EventScroll + (128, 112);
        banner.Spawn();
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = CheckTouchingEntities = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        Animating = Visible = false;
        Remaining = ReadyHUD.StageSequenceLength;
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        Advance();
    }

    protected override void OnThink()
    {
        base.OnThink();
        Advance();
    }

    private void Advance()
    {
        Visible = ReadyHUD.StageSequenceVisible(--Remaining);
        if (Remaining == 0) Kill();
    }

    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }
    public override void Render(IRenderTarget target)
    {
        if (Visible) ReadyHUD.RenderStageSequence(Engine, Remaining);
    }
}
