using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Timing;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

internal sealed class CrusherHead : Enemy, IX1HighwayController
{
    public override byte? OriginalObjectPalette => PaletteName == "flashingPalette" ? (byte)0 : (byte)5;

    void IX1HighwayController.Measure(ref X1HighwayMainWork work, int x)
    {
        work.Head(Motion.HeadPhase == 4 && Motion.HeadStep is 4 or 6);
        // Allocation and $82:85C4 initialization do not submit a head.
        if (FrameCounter >= 3 && Visible && InX1Viewport())
            work.Submit(Crusher.Parts(Motion.HeadAnimation.Frame), x);
    }

    internal CrusherMotion Motion = null!;
    // The head can outlive its carrier and its entity slot.
    internal bool NativeCarrier;
    internal bool UseOriginalTerrainPatches;
    private byte terrainBelow, terrainSide;
    private long initializedFrame;
    public override OriginalGame SoundGame => OriginalGame.X1;
    // Attached heads are retired by their carrier. Detached heads are independent.
    protected override bool AutomaticallyRetireOffscreen => Motion is { BodyAlive: false };
    public override int ControllerPriority => -1;
    public override bool OwnsWeaponCollisionPass => NativeCarrier && Engine.UpdatePlayerPhysicsBeforeActors;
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
        if (NativeCarrier)
            Visible = false;
    }

    protected override void OnContactDamage(Player player)
    {
        if (!NativeCarrier || Visible && InX1Viewport())
            base.OnContactDamage(player);
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (initializedFrame == Engine.FrameCounter)
            return;
        if (!Motion.HeadAlive)
        {
            Kill();
            return;
        }
        bool initializing = !Motion.HeadInitialized;
        // $82:86DC checks the preceding submission before detached motion.
        Motion.AdvanceHead(Resolve, CrusherServices.Tile, () => Engine.RNG.NextValue(), AllocateChains, BreakTerrain,
            (p, row) => CrusherServices.Explode(this, p, row), NativeCarrier ? Visible : InX1Viewport(), Engine.BeginCrusherImpactShake);
        Sync();
        // $82:85B4 only initializes. $82:85E2 checks the moved head
        // before weapon contacts and before the later carrier pass.
        if (NativeCarrier)
            Visible = !initializing && Motion.HeadHealth > 0 && InX1Viewport();
        if (!Motion.HeadAlive)
        {
            // $82:8682 and $82:871F switch to removal routine 4.
            // Keep the silent slot through this dispatch, as for the carrier.
            ContactDamage = 0;
            Visible = false;
            if (Motion.Retiring || !NativeCarrier)
                Kill();
        }
        else if (OwnsWeaponCollisionPass && Visible)
            CheckOriginalWeapons();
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
        if (Health != Motion.HeadHealth)
            InitializeHealth(Motion.HeadHealth);
        Velocity = (FixedSingle.FromSubpixels(Motion.HeadHorizontal), FixedSingle.FromSubpixels(-Motion.HeadUpward));
        SetCurrentAnimationByName("Original", Motion.HeadAnimation.Frame);
        Animating = false;
    }
    private bool AllocateChains()
    {
        // Shared model, independent silent link sprites; never emit body-copy projectiles.
        var old = Engine.Entities.OfType<CrusherChain>().Where(c => c.Alive && !c.MarkedToRemove && ReferenceEquals(c.Motion, Motion)).ToArray();
        int count = Motion.ChainOrigins.Length;
        if (old.Length == count)
        {
            foreach (var c in old)
                c.ResetAnimation();
            return true;
        }
        foreach (var c in old)
            c.Kill();

        bool native = Engine.UseOriginalObjectSlots && Engine.CurrentGame == OriginalGame.X1;
        if (Engine.Entities.Count > Consts.MAX_ENTITIES - count)
            return false;
        // RetainX1SmallEffectPosition needs a pool controller as well as the links.
        if (native)
        {
            var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x1928, 32, 31).Pool;
            if (pool.FreeCount < count || Engine.Entities.Count > Consts.MAX_ENTITIES - count)
                return false;
        }

        // $82:88D8 scans forward, filling the head's pointer list backwards.
        // Other effects may also occupy logical slots without owning pool records.
        var links = new CrusherChain[count];
        for (int i = 0; i < count; i++)
        {
            if (Engine.FindFreeX1SmallEffectSlot(native ? 31 : Consts.MAX_ENTITIES) is not int slot)
            {
                // $82:8919 discards the entire partial chain on allocation failure.
                for (int j = 0; j < i; j++)
                    links[j].Kill();
                return false;
            }
            var link = links[i] = Engine.Entities.Create<CrusherChain>().Target;
            link.Head = Engine.Entities.GetReferenceTo(this);
            link.Motion = Motion;
            link.Part = count - 1 - i;
            link.NativeSlot = slot;
            link.Origin = Motion.HeadOrigin.RoundToFloor();
            Engine.RetainX1SmallEffectPosition(link, slot);
            link.Spawn();
        }
        return true;
    }
    private void BreakTerrain(Vector origin)
    {
        Engine.PlayNativeSound(OriginalGame.X1, 0x26, "Crusher terrain break", GetType().FullName);
        CrusherDebris.Emit(origin);
        if (!UseOriginalTerrainPatches || Engine.CurrentGame != OriginalGame.X1 ||
            Engine.CurrentLevelPackage is not { } package || !package.Entries["level.json"].TryGetProperty("sourceSha1", out var source) ||
            !string.Equals(source.GetString(), Crusher.Data.Art.RomSha1, StringComparison.OrdinalIgnoreCase))
            return;
        var layout = Engine.World.ForegroundLayout;
        var edits = CrusherTerrain.BreakGround(origin, CrusherServices.Tile, Set);
        Engine.RecordX1HighwayBreak(edits.Columns, edits.Neighbors);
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
        if (Health != Motion.HeadHealth)
            InitializeHealth(Motion.HeadHealth);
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
            var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x1428, 64, 8).Pool;
            pool.WriteRetainedWord(Index, 26, unchecked((ushort)Motion.HeadHorizontal));
            pool.WriteRetainedWord(Index, 28, unchecked((ushort)Motion.HeadUpward));
            // $82:85B4 first writes HP one dispatch after admission. A
            // recycled child can still expose it before initializing itself.
            if (Motion.HeadInitialized)
                pool.WriteRetainedByte(Index, 0x27, Motion.HeadHealth);
            pool.Release(Index, Origin);
            Reserved = false;
        }
        if (Motion.HeadAlive)
            Motion.Despawn();
        base.OnDeath();
    }
}

internal sealed class CrusherChain : Sprite, IX1SmallPoolEffect, IX1HighwayController, IEntitySnapshotListener
{
    public override byte? OriginalObjectPalette => 5;

    [XSharp.Serialization.NamedSnapshotOnly]
    internal EntityReference<CrusherHead> Head;

    void IEntitySnapshotListener.OnSnapshotRestored()
    {
        if (Head?.Target is { Motion: { } shared })
            Motion = shared;
    }

    void IX1HighwayController.Measure(ref X1HighwayMainWork work, int x)
    {
        work.Link();
        if (Visible)
            work.Submit(Crusher.Parts(animation.Frame), x);
    }

    internal CrusherMotion Motion = null!;
    internal int Part;
    public int NativeSlot { get; internal set; }
    private NativeSpriteAnimation animation = new();
    internal NativeSpriteAnimation AnimationState => animation;
    private bool exploding;
    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;
    public override int ControllerPriority => 200 + NativeSlot;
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
        KillOnOffscreen = Visible = false;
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
        // $82:8930 writes only the integer Y word. Keep both slot fractions.
        Origin = (Origin.X, Motion.ChainOrigins[Part].Y + (Origin.Y - Origin.Y.Floor()));
        if (Motion.ChainExploding[Part] && !exploding)
        {
            exploding = true;
            var d = Crusher.Data.Art.OriginalAnimation;
            animation.Set(d.Table, 6, d.Read);
            Visible = false;
        }
        else if (!exploding || (animation.Flags & 128) == 0)
        {
            if (exploding)
            {
                var d = Crusher.Data.Art.OriginalAnimation;
                animation.Advance(d.Table & 0xFF0000, d.Read);
            }
            Visible = InX1Viewport();
        }
        else
            Visible = false;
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
internal sealed class CrusherBurst : Sprite, IX1SmallPoolEffect, IX1HighwayController
{
    public override byte? OriginalObjectPalette => 5;

    void IX1HighwayController.Measure(ref X1HighwayMainWork work, int x)
    {
        if (Visible)
            work.Submit(Crusher.Parts(animation.Frame), x);
    }

    public int NativeSlot { get; private set; }
    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;
    public override int ControllerPriority => 200 + NativeSlot;
    internal NativeSpriteAnimation AnimationState => animation;
    private NativeSpriteAnimation animation = new();
    [Precache]
    internal static void Precache()
    {
    }
    internal static bool Emit(Vector origin)
    {
        if (Engine.FindFreeX1SmallEffectSlot(Engine.UseOriginalObjectSlots ? 31 : Consts.MAX_ENTITIES) is not int slot)
            return false;
        CrusherBurst burst = Engine.Entities.Create<CrusherBurst>();
        if (burst == null)
            return false;
        burst.NativeSlot = slot;
        burst.Origin = origin;
        Engine.RetainX1SmallEffectPosition(burst, slot);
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
        // $82:EDA5 initializes the script, the next dispatch submits it.
        KillOnOffscreen = Visible = false;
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
        Visible = InX1Viewport();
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
