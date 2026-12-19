using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

internal sealed class CrusherHead : Enemy
{
    internal CrusherMotion Motion = null!;
    internal EntityReference<Crusher> Owner = null!;
    private byte terrainBelow, terrainSide;
    private long initializedFrame;
    public override OriginalGame SoundGame => OriginalGame.X1;
    // Attached heads are retired by their carrier. Detached heads are independent.
    protected override bool AutomaticallyRetireOffscreen => Motion is { BodyAlive: false };
    public override int ControllerPriority => -1;
    public override bool OwnsWeaponCollisionPass => Owner?.Target?.OwnsWeaponCollisionPass == true;
    [Precache]
    internal static void Precache()
    {
    }
    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = Crusher.Data.Key;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }
    protected override void OnSpawn()
    {
        base.OnSpawn();
        InitializeHealth(4);
        ContactDamage = 4;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        terrainBelow = terrainSide = 0;
        initializedFrame = Engine.FrameCounter;
        Sync();
    }
    protected override void OnThink()
    {
        base.OnThink();
        if (initializedFrame == Engine.FrameCounter)
            return;
        bool initializing = !Motion.HeadInitialized;
        Motion.AdvanceHead(Resolve, CrusherServices.Tile, () => Engine.RNG.NextValue(), AllocateChains, BreakTerrain,
            (p, row) => CrusherServices.Explode(this, p, row), InHeadViewport());
        Sync();
        if (!Motion.HeadAlive)
            Kill();
        else if (!initializing && OwnsWeaponCollisionPass && Motion.HeadHealth > 0)
            CheckOriginalWeapons();
    }
    private bool InHeadViewport()
    {
        // $82:80B4, head origin relative to the camera with 32/16 pixel margins.
        var camera = Engine.Camera;
        if (camera == null)
            return true;
        int x = Origin.X.Floor() - camera.Left.Floor();
        int y = Origin.Y.Floor() - camera.Top.Floor();
        return x >= -32 && x < camera.Width + 32 && y >= -16 && y < camera.Height + 16;
    }

    private X1TerrainResult Resolve(CrusherTerrainQuery q)
    {
        return CrusherServices.Resolve(q, ref terrainBelow, ref terrainSide, Motion.Facing == Direction.RIGHT);
    }

    internal bool Reserved;
    private void Sync()
    {
        Origin = Motion.HeadOrigin;
        Direction = Motion.Facing;
        ContactDamage = Motion.HeadHealth > 0 ? 4 : 0;
        if (Health <= 0 && Motion.HeadHealth > 0)
            InitializeHealth(Motion.HeadHealth);
        Velocity = (FixedSingle.FromSubpixels(Motion.HeadHorizontal), FixedSingle.FromSubpixels(-Motion.HeadUpward));
        SetCurrentAnimationByName("Original", Motion.HeadAnimation.Frame);
        Animating = false;
    }
    private bool AllocateChains()
    {
        if (Engine.Entities.Count > Consts.MAX_ENTITIES - 8)
            return false;
        // Shared model, independent silent link sprites; never emit body-copy projectiles.
        var old = Engine.Entities.OfType<CrusherChain>().Where(c => c.Alive && ReferenceEquals(c.Motion, Motion)).ToArray();
        if (old.Length == 7)
        {
            foreach (var c in old)
                c.ResetAnimation();
            return true;
        }
        foreach (var c in old)
            c.Kill();
        for (int i = 0; i < 7; i++)
        {
            var link = Engine.Entities.Create<CrusherChain>().Target;
            link.Motion = Motion;
            link.Part = i;
            link.Origin = Origin;
            link.Spawn();
        }
        return true;
    }
    private void BreakTerrain(Vector origin)
    {
        Engine.PlayNativeSound(OriginalGame.X1, 0x26, "Crusher terrain break", GetType().FullName);
        if (Owner?.Target is not { UseOriginalTerrainPatches: true } || Engine.CurrentGame != OriginalGame.X1 ||
            Engine.CurrentLevelPackage is not { } package || !package.Entries["level.json"].TryGetProperty("sourceSha1", out var source) ||
            !string.Equals(source.GetString(), Crusher.Data.Art.RomSha1, StringComparison.OrdinalIgnoreCase))
            return;
        var layout = Engine.World.ForegroundLayout;
        foreach (int x in new[] { 8, -8 })
        {
            var point = origin.RoundToFloor() + (x, 24);
            byte code = CrusherServices.Tile(point);
            if (code < 52)
                continue;
            int flags = code == 53 ? 8 : 0;
            Set(point, flags != 0 ? 0x304 : 0x307);
            foreach (var (offset, bit) in new[] { (new Vector(16, 0), 1), (new Vector(-16, 0), 4), (new Vector(0, 16), 2) })
                if (CrusherServices.Tile(point + offset) >= 52)
                    flags |= bit;
            int map = Crusher.Data.Art.OriginalAnimation.Read(0x86C0EA + flags * 2, false);
            Set(point, map);
        }
        void Set(Vector point, int id)
        {
            if (layout.GetSceneFrom(point) != null)
                layout.SetMapLocal(point + Consts.WORLD_OFFSET, Engine.ResolveLevelMap("ForegroundTilemap", id));
        }
    }
    protected override Box GetHitbox()
    {
        return new(-8, 0, 16, 16);
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage)
    {
        return CrusherServices.WeaponDamage(attacker, damage);
    }

    protected override void OnTakeDamagePost(Sprite attacker, FixedSingle damage)
    {
        Motion.HeadHit((byte) System.Math.Clamp(Health.Ceil(), 0, 127));
        if (Health <= 0)
            ContactDamage = 0;
        base.OnTakeDamagePost(attacker, damage);
    }
    protected override bool OnBreak()
    {
        return false;
    }

    protected override void DoPhysics()
    {
    }
    protected override void OnDeath()
    {
        if (Reserved)
        {
            SnesObjectPoolController.GetOrCreate(Engine, 0x1428, 64, 8).Pool.Release(Index, Origin);
            Reserved = false;
        }
        if (Motion.HeadAlive)
            Motion.Despawn();
        base.OnDeath();
    }
}

internal sealed class CrusherChain : Sprite
{
    internal CrusherMotion Motion = null!;
    internal int Part;
    private NativeSpriteAnimation animation = new();
    private bool exploding;
    public override int ControllerPriority => 200 + Part;
    [Precache]
    internal static void Precache()
    {
    }
    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = Crusher.Data.Key;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }
    internal void ResetAnimation()
    {
        var d = Crusher.Data.Art.OriginalAnimation;
        animation.Set(d.Table, 5, d.Read);
        exploding = false;
    }
    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckTouchingEntities = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        KillOnOffscreen = false;
        ResetAnimation();
        SetCurrentAnimationByName("Original", animation.Frame);
        Animating = false;
    }
    protected override void OnThink()
    {
        base.OnThink();
        if (!Motion.ChainsPresent)
        {
            Kill();
            return;
        }
        if (Motion.ChainExploding[Part] && !exploding)
        {
            exploding = true;
            var d = Crusher.Data.Art.OriginalAnimation;
            animation.Set(d.Table, 6, d.Read);
        }
        else if (exploding && (animation.Flags & 128) == 0)
        {
            var d = Crusher.Data.Art.OriginalAnimation;
            animation.Advance(d.Table & 0xFF0000, d.Read);
        }
        Origin = Motion.ChainOrigins[Part];
        Direction = Motion.Facing;
        SetCurrentAnimationByName("Original", animation.Frame);
        Animating = false;
    }
    protected override Box GetHitbox()
    {
        return Box.EMPTY_BOX;
    }

    protected override void DoPhysics()
    {
    }
}

/// <summary>Small pool10/sub0 selects Crusher assembly20/script3. This is a silent
/// non-damaging transient, not enemy-projectile10 or a copy of the carrier.</summary>
internal sealed class CrusherBurst : Sprite
{
    private NativeSpriteAnimation animation = new();
    [Precache]
    internal static void Precache()
    {
    }
    internal static bool Emit(Vector origin)
    {
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES - 1)
            return false;
        var burst = Engine.Entities.Create<CrusherBurst>().Target;
        burst.Origin = origin;
        burst.Spawn();
        return true;
    }
    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = PaletteName = Crusher.Data.Key;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }
    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckTouchingEntities = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        var d = Crusher.Data.Art.OriginalAnimation;
        animation = new();
        animation.Set(d.Table, 3, d.Read);
        Sync();
    }
    protected override void OnThink()
    {
        base.OnThink();
        if ((animation.Flags & 128) != 0)
        {
            Kill();
            return;
        }
        var d = Crusher.Data.Art.OriginalAnimation;
        animation.Advance(d.Table & 0xFF0000, d.Read);
        Sync();
    }
    private void Sync()
    {
        SetCurrentAnimationByName("Original", animation.Frame);
        Animating = false;
    }
    protected override Box GetHitbox()
    {
        return Box.EMPTY_BOX;
    }

    protected override void DoPhysics()
    {
    }
}
