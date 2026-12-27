using System;
using XSharp.Enemies.X1;
using XSharp.Engine.Demos;
using XSharp.Engine.Graphics;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Enemies.MegaTortoise;

/// <summary>Projectile-bank actor $25. Only native X1 placements create it.
/// The existing MegaTortoiseBomb remains the standalone/custom actor.</summary>
internal sealed class X1MegaTortoiseBomb : Enemy, IMovieActorState
{
    // Rev 1 $80:D241 visits the projectile bank before the ordinary
    // enemies at $80:D25B. A $4A birth can use this same enemy pass.
    public override int ControllerPriority => -1;
    internal X1MegaTortoiseBombControl OriginalControl { get; } = new();

    [Precache]
    new internal static void Precache() => Engine.CallPrecacheAction<MegaTortoise>();

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpawnFacedToPlayer = false;
        PaletteName = "MegaTortoisePalette";
        SpriteSheetName = "MegaTortoise";
        SetAnimationNames("BombLaunching", "BombPreFalling", "BombFalling");
        InitialAnimationName = "BombLaunching";
    }

    public override FixedSingle GetGravity() => 0;
    protected override void DoPhysics() { }
    protected override bool AutomaticallyRetireOffscreen => false;
    protected override Box GetHitbox() => MegaTortoise.BOMB_HITBOX;
    public override bool OwnsWeaponCollisionPass => true;
    public override bool OwnsPlayerCollisionPass => true;
    protected override bool UseX1StandardBusterDamage => true;

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        Health = MegaTortoise.BOMB_HEALTH;
        ContactDamage = 3;
        Animating = false;
    }

    private static byte ReadTerrain(X1TerrainSample point) =>
        (byte)(Engine.World.ForegroundLayout.GetMapFrom(new Vector(point.X, point.Y) + Consts.WORLD_OFFSET)?.CollisionData ?? 0);

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Paused) return;
        if (OriginalControl.Phase == 0)
        {
            // The player has moved since CompleteGameplaySpawns. $83:AD8F
            // reads the new integer position during the projectile pass.
            OriginalControl.Initialize(Origin, Engine.Player?.Origin.X.Floor() ?? Origin.X.Floor(), Direction == Direction.RIGHT);
            Velocity = OriginalControl.Velocity;
            Visible = InX1Viewport();
            if (!Visible) Kill();
            return;
        }
        if (OriginalControl.Advance(ReadTerrain))
        {
            Kill();
            SpawnBlast();
            return;
        }

        Origin = OriginalControl.Origin;
        Velocity = OriginalControl.Velocity;
        // $83:AD59 checks the previous submission before $82:80B4.
        if (Visible)
        {
            if (Engine.Player is { Alive: true, MarkedToRemove: false, MountedVehicle: null } player &&
                IntersectsHitboxes(player))
                Hurt(player, ContactDamage);
            if (OriginalControl.Phase != 4) CheckOriginalWeapons();
        }
        Visible = InX1Viewport();
        if (!Visible && OriginalControl.Phase != 4)
        {
            Kill();
            return;
        }
        switch (OriginalControl.Animation.Frame)
        {
            case 12: SetCurrentAnimationByName("BombLaunching", 0); break;
            case 13: SetCurrentAnimationByName("BombPreFalling", 0); break;
            case 14: SetCurrentAnimationByName("BombFalling", 0); break;
            default: SetCurrentAnimationByName("BombFalling", OriginalControl.Animation.Frame == 17 ? 9 : 1); break;
        }
        Animating = false;
    }

    protected override void OnHurt(Sprite victim, FixedSingle damage)
    {
        base.OnHurt(victim, damage);
        if (victim is Player && damage > 0) OriginalControl.Detonate();
    }

    protected override bool OnBreak()
    {
        OriginalControl.Detonate();
        return false;
    }

    protected override void OnDeath()
    {
        if (OwnedX1ObjectPool(0x1428, 64, 8) is { } pool)
        {
            pool.WriteRetainedByte(Index, 10, 0x25);
            pool.WriteRetainedWord(Index, 26, unchecked((ushort)(Velocity.X.RawValue >> 8)));
            pool.WriteRetainedWord(Index, 28, unchecked((ushort)(-Velocity.Y.RawValue >> 8)));
        }
        base.OnDeath();
    }

    private void SpawnBlast()
    {
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES) return;
        var slots = SnesObjectPoolController.GetOrCreate(Engine, 0xE68, 64, 15);
        if (!slots.Pool.HasFree || Engine.Entities.Count >= Consts.MAX_ENTITIES) return;
        if (MegaTortoise.OriginalBlastType is not { } type)
        {
            // Without the optional X1 module, retain the legacy visual.
            Engine.CreateExplosionEffect(Origin, nativeGame: SoundGame, useX1SmallEffectPool: false)
                .Target.UseX1NativeSoundBounds = true;
            return;
        }
        var blast = Engine.Entities.Create(type, null).Target;
        if (!slots.TryReserveUntilDeath(blast, out var slot))
            throw new InvalidOperationException("The X1 explosion allocation changed.");
        blast.CameraEventSlotAddress = slot.Address;
        blast.Origin = slot.ApplyFractions(Origin);
        blast.Spawn();
    }

    object IMovieActorState.DescribeMovieActor()
    {
        if (Spawning) return null;
        var clock = OriginalControl.Animation;
        return new
        {
            OriginalControl.Phase, OriginalControl.Subphase,
            script = new { image = clock.Frame, clock.Remaining, cursor = clock.ScriptAddress, clock.Flags }
        };
    }
}
