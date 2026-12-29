using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X3;

public sealed partial class DopplerSigma
{
    private EntityReference<DopplerSigmaWindow> beam;
    internal DopplerSigmaWindow WindowActor => beam?.Target is { Alive: true, MarkedToRemove: false } w ? w : null;
    internal void RegisterWindow(DopplerSigmaWindow actor) => beam = Engine.Entities.GetReferenceTo(actor);
}

/// <summary>$05:8B2E, one independent projectile with a double-buffered
/// Cx4 window. Hits read the last even page before the new copy.</summary>
public sealed class DopplerSigmaWindow : Enemy, INativeProjectileContact, IMovieActorState, IBackgroundWindowSource
{
    private EntityReference<DopplerSigma> owner;
    public DopplerSigmaWindowControl Control { get; private set; } = new();
    public override OriginalGame SoundGame => OriginalGame.X3;
    public OriginalGame ProjectileGame => OriginalGame.X3;
    public byte NativeProjectileId => 0x2D;
    public byte? ShieldResponse => null;
    public bool ExcludeFromShieldScan => true;
    public override bool OwnsPlayerCollisionPass => true;
    public override bool OwnsWeaponCollisionPass => true;
    protected override bool AutomaticallyRetireOffscreen => false;
    public override int ControllerPriority => CameraEventSlotAddress == 0
        ? -100 : SnesObjectPoolController.X3ProjectilePriority(CameraEventSlotAddress);
    object IMovieActorState.DescribeMovieActor() => new
    {
        dispatch = NativeProjectileId, Control.Action, Control.Step, Control.Radius, Control.Timer, Control.Published
    };

    [Precache]
    internal static void Precache() { }

    internal static void Attach(DopplerSigma body)
    {
        if (!X3BossProjectiles.TryCreate(body.PixelOrigin, out DopplerSigmaWindow actor)) return;
        actor.owner = Engine.Entities.GetReferenceTo(body);
        actor.Spawn();
        body.RegisterWindow(actor);
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = Visible = CheckTouchingEntities = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        HitResponse = HitResponse.IGNORE;
        InitializeHealth(1);
        Control = new();
    }

    protected override void DoPhysics() { }
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DropItems() { }

    public (byte Left, byte Right) BackgroundWindow(int row) => Control.Edges(row);
    internal bool Contains(Vector point) => Control.Contains(point);

    protected override void OnThink()
    {
        base.OnThink();
        if (owner?.Target is not { Alive: true, MarkedToRemove: false, Kaiser: true } body ||
            Engine.Player is not { Alive: true, Dying: false } player)
        {
            Kill();
            return;
        }
        var c = body.Battle;
        var result = Control.Advance(Engine.WorldCameraLeftTop, player.Origin, player.X3LogicCounter,
            c.Window, c.RightPart, Engine.PlayerArmorEquipment.Body?.Game == OriginalGame.X3, body.Closing);
        if (result.Drain)
        {
            int health = (int)player.Health & 63;
            if (health == 1) Hurt(player, 4);
            else if (health > 1)
            {
                player.Health = health - 1;
                PlayNativeSound(0x0D, "Window drain");
            }
        }
        if (result.Done) c.Window |= 128;
        if (Control.Retired) Kill();
    }
}

[XSharp.Serialization.Serializable]
public sealed class DopplerSigmaWindowControl
{
    private readonly byte[] banks = new byte[1024];
    private Vector point;
    private int offset, page;
    private bool latch;
    public int Action { get; private set; }
    public int Step { get; private set; }
    public int Radius { get; private set; }
    public int Timer { get; private set; }
    public bool Published { get; private set; }
    public bool Retired { get; private set; }

    public DopplerSigmaWindowControl() => Clear();

    public (byte Left, byte Right) Edges(int row) => Published && (uint)row < 256
        ? (banks[page + row], banks[page + 256 + row]) : ((byte)255, (byte)0);

    public bool Contains(Vector value)
    {
        int row = value.Y.Floor() & 255;
        int x = value.X.Floor() & 255;
        return banks[row] < x && x <= banks[row + 256];
    }

    private void Clear()
    {
        Array.Fill(banks, (byte)255, 0, 256);
        Array.Clear(banks, 256, 256);
        Array.Fill(banks, (byte)255, 512, 256);
        Array.Clear(banks, 768, 256);
        latch = Published = false;
    }

    public (bool Drain, bool Done) Advance(Vector camera, Vector player, int clock, int request, int selector,
        bool armor, bool closing)
    {
        if (Retired) return default;
        if (Action == 0)
        {
            if (Step == 0) Step = 2;
            else { Action = 2; Step = 0; }
            return default;
        }
        if (closing && Action == 2)
        {
            Action = 4;
            Step = 8;
        }
        bool drain = false;
        switch (Step)
        {
            case 0:
                if (request == 1) Step = 2;
                return default;
            case 2:
                if (selector is not (9 or 15)) return default;
                Radius = 0;
                offset = selector == 9 ? 100 : 116;
                point = camera.RoundToFloor() + (132, offset);
                Step = 4;
                break;
            case 4:
                if ((clock & 1) == 0 && ++Radius == 48)
                {
                    Step = 6;
                    Timer = 120;
                }
                drain = true;
                break;
            case 6:
                if (--Timer == 0) Step = 8;
                drain = true;
                break;
            case 8:
                if (Radius > 0)
                {
                    drain = true;
                    Radius--;
                }
                if (Radius == 0) Step = 10;
                break;
            case 10:
                Clear();
                Step = 0;
                Retired = closing;
                return (false, true);
        }

        drain = drain && (clock & (armor ? 15 : 7)) == 0 && Contains(player);
        Span<byte> rows = stackalloc byte[Cx4Window.PageSize * 2];
        Cx4Window.Generate(rows, camera.X.Floor(), camera.Y.Floor(), point.X.Floor(), point.Y.Floor(),
            192 - Radius, 192 + Radius, 0);
        page = (clock & 1) << 9;
        if (selector == 9)
        {
            // $01:E7D8 writes exactly $2D reversed pairs and retains
            // the rest of this page until the cleanup pass.
            for (int i = 0; i < offset; i++)
            {
                banks[page + i] = rows[2 * offset - i];
                banks[page + i + 256] = rows[2 * offset - i + 256];
            }
        }
        else
        {
            rows[..226].CopyTo(banks.AsSpan(page));
            rows.Slice(256, 226).CopyTo(banks.AsSpan(page + 256));
        }
        Published = latch;
        latch = true;
        return (drain, false);
    }
}
