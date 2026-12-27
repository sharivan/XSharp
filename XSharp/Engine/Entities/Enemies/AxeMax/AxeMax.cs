using XSharp.Gameplay.X1;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Enemies.AxeMax;

public class AxeMax : Sprite
{
    #region StaticFields
    public static readonly Color[] AXE_MAX_PALETTE =
    [
        Color.Transparent, // 0
        Color.FromBgra(0xFF386080), // 1
        Color.FromBgra(0xFF6090B0), // 2
        Color.FromBgra(0xFFA8C8E8), // 3
        Color.FromBgra(0xFFB85820), // 4
        Color.FromBgra(0xFFE8A040), // 5           
        Color.FromBgra(0xFFF8D888), // 6
        Color.FromBgra(0xFF287828), // 7
        Color.FromBgra(0xFF78B058), // 8
        Color.FromBgra(0xFFC8F0A0), // 9
        Color.FromBgra(0xFF705870), // A
        Color.FromBgra(0xFFA090A0), // B
        Color.FromBgra(0xFFE0D0E0), // C
        Color.FromBgra(0xFF783830), // D
        Color.FromBgra(0xFFF87858), // E
        Color.FromBgra(0xFF302820) // F
    ];

    public const int TRUNK_COUNT = 2;
    #endregion

    #region Precache
    [Precache]
    internal static void Precache()
    {
        // The composite root/base/logs are Sprites, so declare their fixed source bank explicitly.
        Engine.PrecacheNativeSoundContext(XSharp.Engine.Content.OriginalGame.X1);
        var palette = Engine.PrecachePalette("axeMaxPalette", AXE_MAX_PALETTE);
        var spriteSheet = Engine.CreateSpriteSheet("AxeMax", true, true);

        spriteSheet.CurrentTexture = Engine.CreateImageTextureFromEmbeddedResource("Sprites.Enemies.X1.AxeMax.png");
        spriteSheet.CurrentPalette = palette;

        foreach (string name in new[] { "Idle", "Laughing", "Throwing" })
        {
            var sequence = spriteSheet.AddFrameSquence(name);
            sequence.Hitbox = AxeMaxLumberjack.HITBOX;
            foreach (var frame in X1AxeMaxArtData.Frames)
                sequence.AddFrame(frame.OriginX, frame.OriginY, frame.Left, frame.Top, frame.Width, frame.Height);
        }
        foreach (var part in new[] {
            (Name: "TrunkBase", Index: 11, Hitbox: AxeMaxTrunkBase.HITBOX),
            (Name: "TrunkIdle", Index: 12, Hitbox: AxeMaxTrunk.IDLE_HITBOX),
            (Name: "TrunkThrown", Index: 13, Hitbox: AxeMaxTrunk.IDLE_HITBOX) })
        {
            var sequence = spriteSheet.AddFrameSquence(part.Name);
            sequence.Hitbox = part.Hitbox;
            var frame = X1AxeMaxArtData.Frames[part.Index];
            sequence.AddFrame(frame.OriginX, frame.OriginY, frame.Left, frame.Top, frame.Width, frame.Height, 1, true);
        }

        spriteSheet.ReleaseCurrentTexture();
        Engine.PrecacheEntityAssets<AxeMaxTrunkBase>();
        Engine.PrecacheEntityAssets<AxeMaxLumberjack>();
        Engine.PrecacheEntityAssets<AxeMaxTrunk>();
        Engine.PrecacheEntityAssets<AxeMaxTrunkHurtbox>();
    }
    #endregion

    private EntityReference<AxeMaxTrunkBase> trunkBase;
    private EntityReference<AxeMaxLumberjack> lumberjack;

    public AxeMaxTrunkBase TrunkBase => trunkBase;

    public AxeMaxLumberjack Lumberjack => lumberjack;

    public int TrunkCount { get; set; } = TRUNK_COUNT;

    public AxeMax()
    {
    }

    protected override void OnCreate()
    {
        base.OnCreate();

        KillOnOffscreen = true;

        trunkBase = Engine.Entities.Create<AxeMaxTrunkBase>();
        TrunkBase.AxeMax = this;

        lumberjack = Engine.Entities.Create<AxeMaxLumberjack>();
        Lumberjack.AxeMax = this;

        DefaultDirection = Direction.LEFT;
    }

    public override FixedSingle GetGravity()
    {
        return 0;
    }

    // $81:D201..D219 copies the event anchor into independent projectile
    // records. A stationary floor adjustment would move the root and its
    // parented base after the logs have already received their coordinates.
    protected override bool AutoAdjustOnTheFloorDuringPhysics =>
        !SpawnOnCameraColumn && base.AutoAdjustOnTheFloorDuringPhysics;

    protected override Box GetHitbox()
    {
        return AxeMaxTrunkBase.HITBOX;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();

        Direction = DefaultDirection;

        TrunkBase.Respawnable = true;
        TrunkBase.Origin = Origin;
        TrunkBase.Parent = this;
        if (!DeferPile && !TrunkBase.TrySpawnBase())
        {
            Kill();
            return;
        }

        Lumberjack.Respawnable = true;
        Lumberjack.Origin = (Direction == Direction.LEFT ? Origin.X + 32 : Origin.X - 32, Origin.Y - 14);
        Lumberjack.Parent = this;
        Lumberjack.Spawn();
    }

    internal bool DeferPile => SpawnOnCameraColumn && Engine.UpdatePlayerPhysicsBeforeActors;

    protected override void OnThink()
    {
        base.OnThink();
        // The root allocates all three projectile records in its first
        // update. Their initialization belongs to the next projectile pass.
        if (DeferPile && FrameCounter == 0)
        {
            if (TrunkBase.TrySpawnBase())
                TrunkBase.PreparePile();
            else
                Kill();
        }
    }

    protected override void OnDeath()
    {
        TrunkBase.Respawnable = Respawnable;
        TrunkBase.Kill();

        Lumberjack.Respawnable = Respawnable;
        Lumberjack.Kill();

        base.OnDeath();
    }

    public void MakeLumberjackLaugh()
    {
        Lumberjack?.MakeLaughing();
    }
}
