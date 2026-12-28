using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Levels;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>X3 USA $07:EE88. The machine is part of BG1. Its weapon receiver
/// also directs the transfer between the two orientations of the ship.</summary>
public sealed class CrawfishControlUnit : Enemy, IX3WeaponTarget, IPlayerControlSource, ICameraShakeSource, IX3StageFlash
{
    private enum Step { Armed, Start, Explosions, Brighten, Transfer, Restore, Finish }
    private Step step;
    private byte counter, delay, cycle;
    private int cameraLeft;
    private X3PlayerApproachControl approach;
    private SteppedShakeControl shake = new();
    private EntityReference<X3CameraBoundsController> camera;

    public override OriginalGame SoundGame => OriginalGame.X3;
    public override bool OwnsPlayerCollisionPass => true;
    public override bool OwnsWeaponCollisionPass => true;
    bool IX3WeaponTarget.ActiveForTargeting => false;
    bool IX3WeaponTarget.Submitted => step == Step.Armed && X3ProjectileSlots.InDrawWindow(Origin);
    public bool CameraShakeActive => shake.Active;
    public Vector CameraShakeOffset => new(0, shake.Offset);
    public bool ControlsPlayer(Player player) => approach?.Controls(player) == true;
    public PlayerControlFrame AdvancePlayerControl(Player player) => approach.Advance(player);
    public byte? FixedWhite => step is Step.Brighten or Step.Transfer or Step.Restore or Step.Finish
        ? (byte)(counter >> 2) : null;

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        Visible = false;
        ContactDamage = 0;
        Health = 16;
        step = Step.Armed;
        HitResponse = HitResponse.ACCEPT;
        Invincible = false;
        KillOnOffscreen = true;
        cycle = 0;
        delay = 1;
        counter = 16;
        shake = new();
    }

    protected override Box GetHitbox() => new(-24, -48, 48, 96);
    protected override void DoPhysics() { }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        X3EnemyDamage.TryReceiver02(attacker, damage, out byte value) ? value : base.GetWeaponDamage(attacker, damage);

    protected override bool OnBreak()
    {
        if (step == Step.Armed)
        {
            step = Step.Start;
            HitResponse = HitResponse.IGNORE;
            Invincible = true;
            KillOnOffscreen = false;
        }
        return false;
    }

    protected override void OnDeath()
    {
        approach?.End(this, cancelled: true);
        approach = null;
        camera = null;
        base.OnDeath();
    }

    protected override void OnThink()
    {
        base.OnThink();
        shake.Advance();
        switch (step)
        {
            case Step.Armed:
                if (X3ProjectileSlots.InDrawWindow(Origin)) CheckFirstX3Weapon();
                break;
            case Step.Start:
                approach = new();
                approach.Begin(Engine, this, 0x1560);
                shake.Begin(0xC0, 3, 1);
                shake.Advance();
                step = Step.Explosions;
                break;
            case Step.Explosions:
                Burst();
                if (--counter == 0) step = Step.Brighten;
                break;
            case Step.Brighten:
                Burst();
                if (++counter == 124)
                {
                    Patch(false);
                    delay = 16;
                    step = Step.Transfer;
                    Engine.KillAllAliveWeapons();
                    var bounds = Engine.Entities.OfType<X3CameraBoundsController>()
                        .FirstOrDefault(c => c.Alive && !c.MarkedToRemove);
                    if (bounds != null) camera = Engine.Entities.GetReferenceTo(bounds);
                    cameraLeft = bounds?.EffectiveBounds?.MaxX ?? Engine.Camera.Left.Floor();
                }
                break;
            case Step.Transfer:
                if (delay > 0)
                {
                    delay--;
                    break;
                }
                // $07:EF5B moves the pilot and both limit pairs in lockstep.
                // Fractions survive the integer adds. The room is one screen wide.
                if (cameraLeft < 0x1600)
                {
                    int dx = System.Math.Min(2, 0x1600 - cameraLeft);
                    cameraLeft += dx;
                    if (Engine.Player is { Alive: true } pilot) pilot.Origin += (dx, 0);
                    if (camera?.Target?.TryPinHorizontalScroll(cameraLeft) != true)
                        Engine.CameraConstraintsBox = new Box(cameraLeft, Engine.Camera.Top, Engine.Camera.Width, Engine.Camera.Height);
                    if (cameraLeft < 0x1600) break;
                }
                Patch(true);
                approach.End(this);
                counter = 127;
                step = Step.Restore;
                break;
            case Step.Restore:
                if (--counter < 4) step = Step.Finish;
                break;
            case Step.Finish:
                Unplace();
                Kill();
                break;
        }
    }

    private void Burst()
    {
        if (--delay != 0) return;
        System.ReadOnlySpan<byte> intervals = [10, 8, 6, 9];
        delay = intervals[cycle];
        cycle = (byte)((cycle + 1) & 3);
        System.ReadOnlySpan<(int X, int Y)> offsets =
            [(16, -16), (0, 48), (-8, 0), (-16, -24), (24, 8), (-8, 24), (8, -40), (-24, -8)];
        var (dx, dy) = offsets[Engine.RNG.NextValue() & 7];
        // $07:EFD8 clears carry only once. Negative X offsets carry into Y.
        Engine.EmitX3SmallExplosion(PixelOrigin + (dx, dy + (dx < 0 ? 1 : 0)), nameof(CrawfishControlUnit));
    }

    private static void Patch(bool rebuild)
    {
        if (Engine.CurrentGame != OriginalGame.X3 || Engine.CurrentStage != 6) return;
        var layout = Engine.World.ForegroundLayout;
        // $06:C329 and $06:C369. The second pass visits just the first two
        // columns in the original, right-to-left order.
        System.ReadOnlySpan<int> columns = [5656, 5640, 5576, 5592, 5608, 5624];
        System.ReadOnlySpan<int> maps = [993, 1009, 977, 1014, 1014, 1014];
        int index = 0;
        foreach (int column in columns)
        {
            if (rebuild && index == maps.Length) break;
            for (int y = column == 5576 ? 2744 : 2712; y <= 2744; y += 16)
            {
                int id = rebuild ? maps[index++] : 0;
                Vector point = new Vector(column, y) + Consts.WORLD_OFFSET;
                if (layout.GetSceneFrom(point) != null && layout.GetMapByID(id) != null)
                    layout.SetMapLocal(point, Engine.ResolveLevelMap("ForegroundTilemap", id));
            }
        }
    }
}
