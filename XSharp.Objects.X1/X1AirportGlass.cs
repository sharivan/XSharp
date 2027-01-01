using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Enemies.GunVolt;
using XSharp.Engine.Graphics;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Objects.X1;

/// <summary>Regular actor $41. The endpoints receive weapon contacts. The
/// center links a Gun Volt and owns the outward collapse of both walls.</summary>
public sealed class X1AirportGlass : Enemy, ICameraShakeSource, IMovieActorState
{
    public ushort Subtype { get; set; }
    public bool Cleared { get; private set; }
    public GunVolt Guard => guard?.Target;
    private EntityReference<GunVolt> guard;
    private bool initialized, collapsing;
    private int mapDelay, pair;
    private X1HorizontalShakeControl shake = new();
    public Vector CameraShakeOffset => new(shake.Offset, 0);
    private bool Center => (Subtype & 128) != 0;
    public override bool OwnsWeaponCollisionPass => true;
    public override bool OwnsPlayerCollisionPass => true;
    protected override bool UseX1StandardBusterDamage => true;
    object IMovieActorState.DescribeMovieActor() => new { Subtype, Cleared, initialized, collapsing, mapDelay, pair, CameraShakeOffset };

    [Precache]
    internal static void Precache()
    {
        Engine.PrecacheX1Airport();
        Engine.PrecacheEntityAssets<X1AirportShatter>();
        Engine.PrecacheNativeSoundContext(OriginalGame.X1);
        Engine.PrecacheEntityAssets<GunVolt>();
    }

    protected override Box GetHitbox() => Center ? Box.EMPTY_BOX : new(-8, -48, 16, 96);
    protected override void DoPhysics() { }
    public override FixedSingle GetGravity() => 0;

    protected override void OnSpawn()
    {
        SpawnFacedToPlayer = false;
        base.OnSpawn();
        KillOnOffscreen = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        Visible = initialized = collapsing = false;
        HitResponse = Center ? HitResponse.IGNORE : HitResponse.ACCEPT;
        Health = 2;
        ContactDamage = 0;
        guard = null;
        pair = mapDelay = 0;
        shake = new();
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Paused) return;
        shake.Advance();
        if (!initialized)
        {
            initialized = true;
            if (Center)
                guard = X1OceanActors.Create<GunVolt>(Engine, PixelOrigin - (0, 6), new { KillOnOffscreen = false, SpawnOnCameraColumn = true });
            return;
        }
        if (Cleared)
        {
            Respawnable = false;
            Kill();
            return;
        }
        if (!Center)
        {
            if (!AirportMargins.Contains(Engine, Origin))
                RetireForProximity();
            else
                CheckOriginalWeapons(true);
            return;
        }

        // Failed allocation leaves a clean, null link. The original does
        // not retry it, and only a linked actor runs the camera test.
        if (!collapsing)
        {
            if (guard is null) return;
            if (!AirportMargins.Contains(Engine, Origin))
            {
                Guard?.Kill();
                RetireForProximity();
                return;
            }
            if (Guard is { Spawning: true } || Guard is { Alive: true, MarkedToRemove: false, Health: var hp } && hp > 0)
                return;
            guard = null;
            collapsing = true;
            mapDelay = 8;
        }
        Collapse();
    }

    private void Collapse()
    {
        if (--mapDelay != 0) return;
        mapDelay = 6;
        var center = PixelOrigin - (16, 72);
        if (pair == 0)
        {
            Engine.AirportPrograms.ApplyMap(Engine, 3, center);
            shake.Begin(20, 3, 1);
        }
        else
        {
            ReadOnlySpan<int> left = [4, 3, 4, 3, 4, 3, 2, 0];
            ReadOnlySpan<int> right = [4, 3, 4, 3, 4, 5, 6, 1];
            int offset = pair == 8 ? 240 : pair * 32;
            Engine.AirportPrograms.ApplyMap(Engine, left[pair - 1], center - (offset, 0));
            Engine.AirportPrograms.ApplyMap(Engine, right[pair - 1], center + (pair == 8 ? 256 : offset, 0));
        }
        if (++pair <= 8) return;
        foreach (var pane in Engine.Entities.OfType<X1AirportGlass>())
            if (!pane.Center) pane.Cleared = true;
        Respawnable = false;
        Kill();
    }

    // $87:B575 checks the shared result, even when a pellet leaves one
    // of the two initial HP. Opening is independent of any debris slots.
    protected override void OnTakeDamagePost(Sprite attacker, FixedSingle damage)
    {
        base.OnTakeDamagePost(attacker, damage);
        if (Center || damage <= 0 || Cleared) return;
        Engine.AirportPrograms.ApplyMap(Engine, Subtype, PixelOrigin - (8, 48));
        // $87:B6C6 saves the pane X over the side selector. Both nonzero
        // origins therefore use the right endpoint, even on a left hit.
        var effect = X1OceanActors.CreateSmall<X1AirportShatter>(Engine, (1912, 604),
            slot => new { NativeSlot = slot });
        if (effect is not null)
        {
            effect.Target.Direction = Subtype == 0 ? Direction.LEFT : Direction.RIGHT;
            Engine.PlayNativeSound(OriginalGame.X1, 0x1B, "Airport window", GetType().FullName);
        }
        Cleared = true;
        Respawnable = false;
        Kill();
    }

    protected override bool OnBreak() => false;
}
