using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>X3 USA $07:DC00..DE80. Chews stage 8 terrain while advancing.</summary>
public sealed class Atareeter : OriginalAnimatedEnemy, IX3WeaponTarget
{
    public static EnemyDefinition Data { get; } = new(typeof(Atareeter), new(EnemyMotion.Stationary, Health: 30, Damage: 8, Speed: 0.125), nativeAnimation: true);
    public override EnemyDefinition Definition => Data;
    private byte mode, timer;
    private bool originalTerrain, submitted;
    private int drillTicks;
    private enum Exit { None, Defeated, Offscreen, Release }
    private Exit exit;

    public override bool OwnsPlayerCollisionPass => true;
    public override bool OwnsWeaponCollisionPass => Engine.DispatchPlayerBeforeActors;
    protected override bool AutomaticallyRetireOffscreen => !Engine.UseOriginalObjectSlots;
    bool IX3WeaponTarget.Submitted => submitted;
    bool IX3WeaponTarget.ActiveForTargeting => submitted && exit == Exit.None && drillTicks == 0;

    // $06:C184 contains identical player and weapon records, mirrored by Entity.
    protected override Box GetHitbox() => new(-23, -18, 44, 18);

    public bool TerrainEatingEnabled
    {
        get; set;
    }
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.CallPrecacheAction<X3MovementTrail>();
        Engine.CallPrecacheAction<AtareeterFragment>();
    }

    protected override void InitializeOriginalControl()
    {
        // $02:E13F samples integer X once. A tie faces right.
        if (Engine.Player is { } player)
            Direction = player.Origin.X.Floor() < Origin.X.Floor() ? Direction.LEFT : Direction.RIGHT;
        submitted = false;
        drillTicks = 0;
        exit = Exit.None;
        mode = 0;
        timer = 16;
        Velocity = Vector.NULL_VECTOR;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        TerrainEatingEnabled = true;
        originalTerrain = Engine.CurrentGame == OriginalGame.X3 && Engine.CurrentStage == 8 &&
            Engine.CurrentLevelPackage is { } package && package.Entries["level.json"].TryGetProperty("sourceSha1", out var source) &&
            string.Equals(source.GetString(), Data.Art.RomSha1, StringComparison.OrdinalIgnoreCase);
        SetOriginalAnimation(0);
    }

    protected override void ThinkOriginalControl()
    {
        if (exit == Exit.Offscreen)
        {
            RetireForProximity();
            return;
        }
        if (exit == Exit.Defeated)
        {
            // $07:DC9C releases in the same pass as the effects. $02:D96D draws
            // before reading the four missing selectors at $06:A727.
            exit = Exit.Release;
            Visible = submitted = false;
            for (int i = 0; i < 4; i++) Engine.RNG.NextValue();
            Engine.EmitX3SmallExplosion(Origin, GetType().FullName);
            X3WeaponDrops.Roll(Engine, Origin, 0);
            Break();
            return;
        }
        if (drillTicks > 0)
        {
            if (X3EnemyDamage.AdvanceDrillStun(this, ref drillTicks, out submitted))
                exit = Exit.Offscreen;
            return;
        }
        if (SpawnOnCameraColumn && FrameCounter == 0)
        {
            Visible = false;
            return;
        }

        // $02:D78E adds the stored velocity before the animation and jaw decisions.
        // $04:BE4F reads native map coordinates directly, without a body sweep.
        if (mode == 4)
            Origin += Velocity;
        // $07:DC5A submits the new position before animation or contact.
        submitted = X3ProjectileSlots.InDrawWindow(Origin);
        if (KillOnOffscreen && !submitted)
        {
            Visible = CheckTouchingEntities = false;
            HitResponse = HitResponse.IGNORE;
            exit = Exit.Offscreen;
            return;
        }
        if (SpawnOnCameraColumn) Visible = submitted;
        AdvanceOriginalAnimation();
        UpdateJaw();
        if (!submitted) return;
        if (OwnsWeaponCollisionPass) CheckFirstX3Weapon();
        if (exit == Exit.None && !MarkedToRemove) X3EnemyContact.CheckPlayer(this, Hitbox);
    }

    private void UpdateJaw()
    {
        switch (mode)
        {
            case 0:
                if (--timer == 0)
                {
                    SetOriginalAnimation(1);
                    mode = 2;
                }
                break;
            case 2:
                if ((OriginalAnimation.Flags & 128) != 0)
                {
                    Velocity = (FixedSingle.FromSubpixels(Direction.GetHorizontalSignal() * 0x20), 0);
                    SetOriginalAnimation(3);
                    mode = 4;
                }
                break;
            case 4:
                int forward = Direction.GetHorizontalSignal();
                // $07:DD03 checks the global clock even when eating is disabled.
                if ((Engine.FrameCounter & 7) == 0)
                {
                    X3MovementTrail.Emit(this, forward * 10, 4, riseSpeed: 64);
                    X3MovementTrail.Emit(this, 0, 4, riseSpeed: 64);
                }
                if (TerrainEatingEnabled && originalTerrain)
                    EatTerrain();
                // $07:DD26..DD4B: any upper contact or lower codes 0/3/4 close the jaw.
                if (Probe(forward * 21, -5) != 0 || Probe(forward * 22, 2) is 0 or 3 or 4)
                {
                    Velocity = Vector.NULL_VECTOR;
                    SetOriginalAnimation(4);
                    mode = 6;
                }
                break;
            case 6:
                if ((OriginalAnimation.Flags & 128) != 0)
                {
                    SetOriginalAnimation(0);
                    mode = 8;
                }
                break;
        }
    }

    private int Probe(int dx, int dy)
    {
        // CollisionAt applies WORLD_OFFSET once, so native Y=95 stays in row 5.
        return CollisionAt(Origin + (dx, dy)) & 0x7F;
    }

    private void EatTerrain()
    {
        // $07:DD14 checks collision first. $04:BEF3 then returns the actual map ID.
        if (Probe(0, 8) is 0 or 0x3F)
            return;
        var layout = Engine.World.ForegroundLayout;
        Vector point = Origin + (0, 8) + Consts.WORLD_OFFSET;
        var map = layout.GetMapFrom(point);
        const string tilemap = "ForegroundTilemap";
        if (map != Engine.ResolveLevelMap(tilemap, 0x15) && map != Engine.ResolveLevelMap(tilemap, 0x16) &&
            map != Engine.ResolveLevelMap(tilemap, 0x18) && map != Engine.ResolveLevelMap(tilemap, 0x19))
            return;
        // Stage 8 patch 1 ($05:EDC9) writes one map from offset $19 ($05:EDE2).
        layout.SetMapLocal(point, Engine.ResolveLevelMap(tilemap, 0x17));
        AtareeterFragment.Emit(this);
    }

    public override BombReaction ParasiticBombReaction => BombReaction.Anchor;

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage)
    {
        // $06:E5A9 row 04. Response 84 links without subtracting HP.
        if (damage > 0 && attacker is INativeWeaponAttack
            { UsesOriginalWeaponDamage: true, WeaponGame: OriginalGame.X3, NativeWeaponIndex: var column } &&
            column < X3EnemyDamageData.Receiver04.Length)
        {
            byte response = X3EnemyDamageData.Receiver04[column];
            return response == 0x84 ? 0 : response;
        }
        return base.GetWeaponDamage(attacker, damage);
    }

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage) =>
        exit == Exit.None && drillTicks == 0 && base.OnTakeDamage(attacker, ref damage);

    protected override void OnDamaged(Sprite attacker, FixedSingle damage)
    {
        base.OnDamaged(attacker, damage);
        // $07:DC6B..DC7B clears the eating flag only for a surviving column 09 hit.
        if (damage <= 0) return;
        if (Health <= 0)
        {
            exit = Exit.Defeated;
            HitResponse = HitResponse.IGNORE;
            CheckTouchingEntities = false;
        }
        else if (X3EnemyDamage.IsDrill(attacker))
            drillTicks = 17;
        else if (attacker is INativeWeaponAttack
            { UsesOriginalWeaponDamage: true, WeaponGame: OriginalGame.X3, NativeWeaponIndex: 9 })
            TerrainEatingEnabled = false;
    }

    protected override bool OnBreak() => exit is Exit.None or Exit.Release && base.OnBreak();

    protected override void OnExplode()
    {
        if (exit != Exit.Release) base.OnExplode();
    }

    protected override void DropItems()
    {
        if (exit != Exit.Release) base.DropItems();
    }
}

public sealed class AtareeterFragment : X3ShatterPiece
{
    [Precache]
    internal static void Precache() { }

    internal static void Emit(Atareeter body)
    {
        // $06:C18E selects scripts 6, 7, 8 and 5. Their poses are 5, 6, 7 and 4.
        // Draw all three even if the small-effect pool is full.
        ReadOnlySpan<int> poses = [5, 6, 7, 4];
        Span<int> frames = stackalloc int[3];
        for (int i = 0; i < frames.Length; i++) frames[i] = poses[Engine.RNG.NextValue() & 3];
        EmitPieces<AtareeterFragment>(body, frames);
    }
}
