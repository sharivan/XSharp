using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using XSharp.Engine.Collision;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Enemies.Amenhopper;
using XSharp.Engine.Entities.Enemies.AxeMax;
using XSharp.Engine.Entities.Enemies.BombBeen;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Entities.Enemies.Bosses.ArmoredArmadillo;
using XSharp.Engine.Entities.Enemies.Bosses.BoomerKuwanger;
using XSharp.Engine.Entities.Enemies.Bosses.ChillPenguin;
using XSharp.Engine.Entities.Enemies.Bosses.DRex;
using XSharp.Engine.Entities.Enemies.Bosses.FlameMammoth;
using XSharp.Engine.Entities.Enemies.Bosses.LauchOctupus;
using XSharp.Engine.Entities.Enemies.Bosses.RangdaBangda;
using XSharp.Engine.Entities.Enemies.Bosses.Sigma;
using XSharp.Engine.Entities.Enemies.Bosses.SparkMandrill;
using XSharp.Engine.Entities.Enemies.Bosses.StingChameleon;
using XSharp.Engine.Entities.Enemies.Bosses.Vile;
using XSharp.Engine.Entities.Enemies.Crusher;
using XSharp.Engine.Entities.Enemies.DeathRogumerCannon;
using XSharp.Engine.Entities.Enemies.DigLabour;
using XSharp.Engine.Entities.Enemies.DodgeBlaster;
using XSharp.Engine.Entities.Enemies.Flammingle;
using XSharp.Engine.Entities.Enemies.GunVolt;
using XSharp.Engine.Entities.Enemies.Hoganmer;
using XSharp.Engine.Entities.Enemies.Hotarion;
using XSharp.Engine.Entities.Enemies.LiftCannon;
using XSharp.Engine.Entities.Enemies.MegaTortoise;
using XSharp.Engine.Entities.Enemies.MetallC15;
using XSharp.Engine.Entities.Enemies.Minibosses.BeeBlader;
using XSharp.Engine.Entities.Enemies.Minibosses.ThunderSlimer;
using XSharp.Engine.Entities.Enemies.RayBit;
using XSharp.Engine.Entities.Enemies.RayTrap;
using XSharp.Engine.Entities.Enemies.RoadAttackers;
using XSharp.Engine.Entities.Enemies.ScrapRobo;
using XSharp.Engine.Entities.Enemies.SlideCannon;
using XSharp.Engine.Entities.Enemies.Snowball;
using XSharp.Engine.Entities.Enemies.SnowShooter;
using XSharp.Engine.Entities.Enemies.Tombot;
using XSharp.Engine.Entities.Enemies.TurnCannon;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Triggers;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Input;
using XSharp.Engine.IO;
using XSharp.Engine.Sound;
using XSharp.Engine.World;
using XSharp.Graphics;
using XSharp.Interop;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Math.Geometry;
using static XSharp.Engine.Consts;
using static XSharp.Engine.Functions;
using EventInfo = System.Reflection.EventInfo;
using MMXWorld = XSharp.Engine.World.World;

namespace XSharp.Engine;

public abstract partial class BaseEngine : IRenderable, IRenderTarget, IDemoStateHost
{
    public static BaseEngine Engine
    {
        get;
        protected set;
    }

    public static void Initialize(Type engineType, dynamic initializers)
    {
        if (Engine == null)
        {
            Engine = (BaseEngine) Activator.CreateInstance(engineType, true);
            Engine.ConfigurePlayerProfileEnvironment();
            Engine.Initialize(initializers);
        }
    }

    public static void Initialize<EngineType>(dynamic initializers) where EngineType : BaseEngine
    {
        Initialize(typeof(EngineType), initializers);
    }

    public static void Run()
    {
        Engine.Execute();
    }

    public static void RunSingleFrame()
    {
        Engine.RenderSingleFrame();
    }

    public static void DisposeEngine()
    {
        Engine?.Dispose();
        Engine = null;
    }

    public static uint NextHighestPowerOfTwo(uint v)
    {
        v--;
        v |= v >> 1;
        v |= v >> 2;
        v |= v >> 4;
        v |= v >> 8;
        v |= v >> 16;
        v++;

        return v;
    }

    private static readonly byte[] EMPTY_TEXTURE_DATA = new byte[4096];

    private static void ZeroDataRect(DataRectangle dataRect, int length)
    {
        int remaining = length;
        IntPtr ptr = dataRect.DataPointer;
        while (remaining > 0)
        {
            int bytesToCopy = remaining > EMPTY_TEXTURE_DATA.Length ? EMPTY_TEXTURE_DATA.Length : remaining;
            Marshal.Copy(EMPTY_TEXTURE_DATA, 0, ptr, bytesToCopy);
            ptr += bytesToCopy;
            remaining -= bytesToCopy;
        }
    }

    public abstract DataStream CreateDataStream(IntPtr ptr, int sizeInBytes, bool canRead, bool canWrite);

    private void FillRegion(DataRectangle dataRect, int length, Box box, int paletteIndex)
    {
        int dstX = (int) box.Left;
        int dstY = (int) box.Top;
        int width = (int) box.Width;
        int height = (int) box.Height;

        using var dstDS = CreateDataStream(dataRect.DataPointer, length * sizeof(byte), true, true);
        for (int y = dstY; y < dstY + height; y++)
        {
            for (int x = dstX; x < dstX + width; x++)
            {
                dstDS.Seek(y * dataRect.Pitch + x * sizeof(byte), SeekOrigin.Begin);
                dstDS.Write((byte) paletteIndex);
            }
        }
    }

    private void DrawChargingPointLevel1Small(DataRectangle dataRect, int length, Vector point)
    {
        FillRegion(dataRect, length, new Box(point.X, point.Y, 1, 1), 1);
    }

    private void DrawChargingPointLevel1Large(DataRectangle dataRect, int length, Vector point)
    {
        FillRegion(dataRect, length, new Box(point.X, point.Y, 2, 2), 1);
    }

    private void DrawChargingPointLevel2Small1(DataRectangle dataRect, int length, Vector point)
    {
        FillRegion(dataRect, length, new Box(point.X, point.Y, 1, 1), 2);
    }

    private void DrawChargingPointLevel2Small2(DataRectangle dataRect, int length, Vector point)
    {
        FillRegion(dataRect, length, new Box(point.X, point.Y, 1, 1), 3);

        FillRegion(dataRect, length, new Box(point.X, point.Y - 1, 1, 1), 4);
        FillRegion(dataRect, length, new Box(point.X, point.Y + 1, 1, 1), 4);
        FillRegion(dataRect, length, new Box(point.X - 1, point.Y, 1, 1), 4);
        FillRegion(dataRect, length, new Box(point.X + 1, point.Y, 1, 1), 4);

        FillRegion(dataRect, length, new Box(point.X - 1, point.Y - 1, 1, 1), 5);
        FillRegion(dataRect, length, new Box(point.X + 1, point.Y - 1, 1, 1), 5);
        FillRegion(dataRect, length, new Box(point.X - 1, point.Y + 1, 1, 1), 5);
        FillRegion(dataRect, length, new Box(point.X + 1, point.Y + 1, 1, 1), 5);
    }

    private void DrawChargingPointLevel2Large1(DataRectangle dataRect, int length, Vector point)
    {
        FillRegion(dataRect, length, new Box(point.X, point.Y, 2, 2), 2);
    }

    private void DrawChargingPointLevel2Large2(DataRectangle dataRect, int length, Vector point)
    {
        FillRegion(dataRect, length, new Box(point.X, point.Y, 2, 2), 3);

        FillRegion(dataRect, length, new Box(point.X, point.Y - 1, 2, 1), 4);
        FillRegion(dataRect, length, new Box(point.X, point.Y + 2, 2, 1), 4);
        FillRegion(dataRect, length, new Box(point.X - 1, point.Y, 1, 2), 4);
        FillRegion(dataRect, length, new Box(point.X + 2, point.Y, 1, 2), 4);
    }

    private void DrawChargingPointSmall(DataRectangle dataRect, int length, Vector point, int level, int type)
    {
        switch (type)
        {
            case 1:
                switch (level)
                {
                    case 1:
                        DrawChargingPointLevel1Small(dataRect, length, point);
                        break;

                    case 2:
                        DrawChargingPointLevel2Small1(dataRect, length, point);
                        break;
                }

                break;

            case 2:
                switch (level)
                {
                    case 1:
                        DrawChargingPointLevel1Small(dataRect, length, point);
                        break;

                    case 2:
                        DrawChargingPointLevel2Small2(dataRect, length, point);
                        break;
                }

                break;
        }
    }

    private void DrawChargingPointLarge(DataRectangle dataRect, int length, Vector point, int level, int type)
    {
        switch (type)
        {
            case 1:
                switch (level)
                {
                    case 1:
                        DrawChargingPointLevel1Large(dataRect, length, point);
                        break;

                    case 2:
                        DrawChargingPointLevel2Large1(dataRect, length, point);
                        break;
                }

                break;

            case 2:
                switch (level)
                {
                    case 1:
                        DrawChargingPointLevel1Large(dataRect, length, point);
                        break;

                    case 2:
                        DrawChargingPointLevel2Large2(dataRect, length, point);
                        break;
                }

                break;
        }
    }

    public static void DisposeResource(IDisposable resource)
    {
        try
        {
            resource?.Dispose();
        }
        catch
        {
        }
    }

    private static Vector GetDashSparkOrigin(Player player)
    {
        return player.Direction switch
        {
            Direction.LEFT => player.Hitbox.LeftTop + (23 - 15, 20),
            Direction.RIGHT => player.Hitbox.RightTop + (-23 + 15, 20),
            _ => Vector.NULL_VECTOR,
        };
    }

    protected ITexture whitePixelTexture;
    protected ITexture blackPixelTexture;
    protected ITexture foregroundTilemap;
    protected ITexture backgroundTilemap;

    protected ITexture stageTexture;
    protected IFont infoFont;
    protected IFont coordsTextFont;
    protected IFont highlightMapTextFont;

    protected ILine line;

    protected IKeyboard keyboard;
    protected IJoystick joystick;

    private List<SpriteSheet> spriteSheets;
    private Dictionary<string, int> spriteSheetsByName;

    private List<Palette> precachedPalettes;
    private Dictionary<string, int> precachedPalettesByName;

    internal List<PrecachedSound> precachedSounds;
    internal Dictionary<string, int> precachedSoundsByName;
    internal Dictionary<string, int> precachedSoundsByFileName;
    private List<SoundChannel> soundChannels;
    private Dictionary<string, int> soundChannelsByName;

    internal Partition<Entity> partition;
    private EntitySet<Entity> resultSet;

    private int lastLives;
    private bool respawning;
    private Vector lastPlayerOrigin;
    private Vector lastPlayerVelocity;
    private Vector lastCameraLeftTop;

    private List<EntityReference<Checkpoint>> checkpoints;
    private EntitySet<Entity> aliveEntities;
    internal EntitySet<Entity> spawnedEntities;
    internal EntitySet<Entity> removedEntities;
    private EntitySet<Sprite> freezingSpriteExceptions;
    private List<Sprite>[] sprites;
    private List<HUD>[] huds;

    /// <summary>The current level identifier, available to optional game-content factories.</summary>
    public ushort CurrentLevel => CurrentStage;
    private bool changeLevel;
    private ushort levelToChange;
    private bool gameOver;
    private bool loadingLevel;
    private bool paused;

    private long lastCurrentMemoryUsage;
    private EntityReference<Checkpoint> currentCheckpoint;
    private List<Vector> cameraConstraints;

    protected bool frameAdvance;
    protected long frameAdvanceStartTime;
    protected bool recording;
    protected bool playbacking;

    private bool wasPressingToggleFrameAdvance;
    private Key? frameStepKey;
    private const int FrameStepDelayMilliseconds = 500;
    private bool wasPressingSaveState;
    private bool wasPressingLoadState;
    private bool wasPressingNextSlot;
    private bool wasPressingPreviousSlot;
    private bool wasPressingRecord;
    private bool wasPressingPlayback;
    private bool wasPressingToggleNoClip;
    private bool wasPressingToggleCameraConstraints;
    private bool wasPressingToggleDrawCollisionBox;
    private bool wasPressingToggleShowColliders;
    private bool wasPressingToggleDrawMapBounds;
    private bool wasPressingToggleDrawTouchingMapBounds;
    private bool wasPressingToggleDrawHighlightedPointingTiles;
    private bool wasPressingToggleDrawPlayerOriginAxis;
    private bool wasPressingToggleShowInfoText;
    private bool wasPressingToggleShowCheckpointBounds;
    private bool wasPressingToggleShowTriggerBounds;
    private bool wasPressingToggleShowTriggerCameraLook;
    private bool wasPressingToggleDrawBackground;
    private bool wasPressingToggleDrawDownLayer;
    private bool wasPressingToggleDrawUpLayer;
    private bool wasPressingToggleDrawSprites;

    private IRomLevelRuntime mmx;
    public static Func<IRomLevelRuntime> RomRuntimeFactory
    {
        get; set;
    }
    private static IRomLevelRuntime CreateRomRuntime()
    {
        return RomRuntimeFactory?.Invoke()
        ?? throw new NotSupportedException("Direct ROM loading requires the optional XSharp.RomCompatibility research module. Import a level asset for normal gameplay.");
    }

    private bool romLoaded;

    protected bool drawBackground = true;
    protected bool drawDownLayer = true;
    protected bool drawSprites = true;
    protected bool drawX = true;
    protected bool drawUpLayer = true;

    protected bool drawHitbox = DEBUG_DRAW_HITBOX;
    protected bool showDrawBox = DEBUG_SHOW_BOUNDING_BOX;
    protected bool showColliders = DEBUG_SHOW_COLLIDERS;
    protected bool drawLevelBounds = DEBUG_DRAW_MAP_BOUNDS;
    protected bool drawTouchingMapBounds = DEBUG_HIGHLIGHT_TOUCHING_MAPS;
    protected bool drawHighlightedPointingTiles = DEBUG_HIGHLIGHT_POINTED_TILES;
    protected bool drawPlayerOriginAxis = DEBUG_DRAW_PLAYER_ORIGIN_AXIS;
    protected bool showInfoText = DEBUG_SHOW_INFO_TEXT;
    protected bool showCheckpointBounds = DEBUG_DRAW_CHECKPOINT;
    protected bool showTriggerBounds = DEBUG_SHOW_TRIGGERS;
    protected bool showTriggerCameraLockDirection = DEBUG_SHOW_CAMERA_TRIGGER_EXTENSIONS;
    protected bool enableSpawningBlackScreen = ENABLE_SPAWNING_BLACK_SCREEN;

    // Create Clock and FPS counters
    private readonly Stopwatch clock = new();
    private readonly Timing.FrameDeadlineClock videoFrameClock = new(Stopwatch.Frequency, TICKRATE);
    private long lastMeasuringFPSElapsedTicks;
    private long renderFrameCounter;
    private long lastRenderFrameCounter;

    private string infoMessage = null;
    private long infoMessageStartTime;
    private int infoMessageShowingTime;
    private int infoMessageFadingTime;
    private FadingControl infoMessageFadingControl;

    private EntityReference<Camera> camera;
    private EntityReference<Player> player;
    private EntityReference<PlayerHealthHUD> hp;
    private EntityReference<ReadyHUD> readyHUD;
    private EntityReference<Boss> boss;

    internal Dictionary<string, PrecacheAction> precacheActions;
    internal Dictionary<string, Type> entityClasses;
    internal Dictionary<(Type type, string inputName), MethodInfo> entityInputs;
    internal Dictionary<(Type type, string outputName), EventInfo> entityOutputs;

    public abstract string Title
    {
        get;
        set;
    }

    public abstract Size2F ClientSize
    {
        get;
    }

    public MMXWorld World
    {
        get;
        private set;
    }

    public EntityFactory Entities
    {
        get;
        private set;
    }

    public Box DrawBox
    {
        get; private set;
    }

    public ITexture ForegroundTilemap
    {
        get => foregroundTilemap;
        set
        {
            if (foregroundTilemap != value)
            {
                DisposeResource(foregroundTilemap);
                foregroundTilemap = value;
            }
        }
    }

    public ITexture BackgroundTilemap
    {
        get => backgroundTilemap;
        set
        {
            if (backgroundTilemap != value)
            {
                DisposeResource(backgroundTilemap);
                backgroundTilemap = value;
            }
        }
    }

    public IReadOnlySet<Entity> AliveEntities => aliveEntities;

    // A factory-only rewind has no later engine section to reload these
    // bindings. Reacquire the restored instances before expiring old handles.
    // A full restore subsequently reads the saved indices from the engine stream.
    internal void RebindFactoryReferences()
    {
        EntityReference<T> Rebind<T>(EntityReference<T> previous) where T : Entity =>
            previous?.TargetIndex is int index && (uint)index < (uint)Entities.Items.Count &&
            Entities[index] is T current ? Entities.GetReferenceTo(current) : null;

        camera = Rebind(camera);
        player = Rebind(player);
        hp = Rebind(hp);
        readyHUD = Rebind(readyHUD);
        boss = Rebind(boss);
        currentCheckpoint = Rebind(currentCheckpoint);
        if (checkpoints != null)
            for (int i = 0; i < checkpoints.Count; i++)
                checkpoints[i] = Rebind(checkpoints[i]);
    }

    public Camera Camera => camera;

    public Player Player => player;

    public PlayerHealthHUD HP => hp;

    public ReadyHUD ReadyHUD => readyHUD;

    public FixedSingle HealthCapacity
    {
        get;
        set;
    } = X_INITIAL_HEALT_CAPACITY;

    public Box CameraConstraintsBox
    {
        get;
        set;
    }

    public Vector CameraConstraintsOrigin
    {
        get;
        set;
    }

    public IEnumerable<Vector> CameraConstraints => cameraConstraints;

    public bool NoCameraConstraints { get; set; } = NO_CAMERA_CONSTRAINTS;

    public Vector MinCameraPos => NoCameraConstraints || Camera.NoConstraints ? World.ForegroundLayout.BoundingBox.LeftTop : CameraConstraintsBox.LeftTop;

    public Vector MaxCameraPos => NoCameraConstraints || Camera.NoConstraints ? World.ForegroundLayout.BoundingBox.RightBottom : CameraConstraintsBox.RightBottom;

    public bool Paused
    {
        get => paused;

        set
        {
            if (value && !paused)
                PauseGame();
            else if (!value && paused)
                ContinueGame();
        }
    }

    public FixedSingle DrawScale
    {
        get;
        set;
    } = DEFAULT_DRAW_SCALE;

    public string ROMPath
    {
        get;
        private set;
    } = null;

    internal int NativePlayerLayer => CurrentLevelPackage?.NativePlayerLayer ??
        (romLoaded ? SpriteLayers.PlayerDefault(CurrentGame, CurrentStage) : 0);

    public Checkpoint CurrentCheckpoint
    {
        get => currentCheckpoint;
        set => SetCheckpoint(value);
    }

    public Palette ForegroundPalette
    {
        get;
        set
        {
            if (field != value)
            {
                //DisposeResource(foregroundPalette);
                field = value;
            }
        }
    }

    public Palette BackgroundPalette
    {
        get;
        set
        {
            if (field != value)
            {
                //DisposeResource(backgroundPalette);
                field = value;
            }
        }
    }

    public int ObjectTile
    {
        get => mmx?.ObjLoad ?? CurrentResourceState.ObjectTile;

        set
        {
            if (customLevel != null)
            {
                ApplyPackageResources(CurrentResourceState with { ObjectTile = value }, DynamicProperty.OBJECT_TILE);
                return;
            }
            mmx.SetLevel(mmx.Level, CurrentCheckpoint.Point, value, mmx.TileLoad, mmx.PalLoad);
            mmx.LoadTilesAndPalettes();
            mmx.LoadPalette(false);
            mmx.LoadPalette(true);
            mmx.RefreshMapCache(false);
            mmx.RefreshMapCache(true);
        }
    }

    public int BackgroundTile
    {
        get => mmx?.TileLoad ?? CurrentResourceState.BackgroundTile;

        set
        {
            if (customLevel != null)
            {
                ApplyPackageResources(CurrentResourceState with { BackgroundTile = value }, DynamicProperty.BACKGROUND_TILE);
                return;
            }
            mmx.SetLevel(mmx.Level, CurrentCheckpoint.Point, mmx.ObjLoad, value, mmx.PalLoad);
            mmx.LoadTilesAndPalettes();
            mmx.LoadPalette(false);
            mmx.LoadPalette(true);
            mmx.RefreshMapCache(false);
            mmx.RefreshMapCache(true);
        }
    }

    public int Palette
    {
        get => mmx?.PalLoad ?? CurrentResourceState.Palette;

        set
        {
            if (customLevel != null)
            {
                ApplyPackageResources(CurrentResourceState with { Palette = value }, DynamicProperty.PALETTE);
                return;
            }
            mmx.SetLevel(mmx.Level, CurrentCheckpoint.Point, mmx.ObjLoad, mmx.TileLoad, value);
            mmx.LoadTilesAndPalettes();
            mmx.LoadPalette(false);
            mmx.LoadPalette(true);
            mmx.RefreshMapCache(false);
            mmx.RefreshMapCache(true);
        }
    }

    public Color BackgroundColor
    {
        get;
        set;
    } = Color.Black;

    // The presentation size belongs to the window. Backends with a
    // separate output projection can rasterize the entire frame, including
    // color math, scanlines and intermediate targets, on the console grid.
    protected virtual bool UsesNativeStageSize => false;

    internal void ConfigureStageScale(FixedSingle scale)
    {
        if (UsesNativeStageSize)
        {
            StageSize = SCREEN_SIZE;
            DrawScale = 1;
        }
        else DrawScale = scale;
    }

    public Vector StageSize
    {
        get;
        set;
    } = DEFAULT_CLIENT_SIZE;

    public bool Running
    {
        get;
        protected internal set;
    }

    public IReadOnlyList<EntityReference<Checkpoint>> Checkpoints => checkpoints;

    public long FrameCounter
    {
        get;
        private set;
    } = 0;

    public FadingControl FadingControl
    {
        get;
        private set;
    }

    public float FadingOSTLevel
    {
        get;
        private set;
    }

    public float FadingOSTInitialVolume
    {
        get;
        private set;
    }

    public float FadingOSTVolume
    {
        get;
        private set;
    }

    public bool FadingOST
    {
        get;
        private set;
    }

    public bool FadeInOST
    {
        get;
        private set;
    }

    public long FadingOSTFrames
    {
        get;
        private set;
    }

    public long FadingOSTTick
    {
        get;
        private set;
    }

    public Action OnFadingOSTComplete
    {
        get;
        private set;
    }

    public bool SpawningBlackScreen
    {
        get;
        private set;
    } = false;

    public int SpawningBlackScreenFrameCounter
    {
        get;
        private set;
    } = 0;

    public bool DyingEffectActive
    {
        get;
        private set;
    } = false;

    public int DyingEffectFrameCounter
    {
        get;
        private set;
    } = 0;

    public bool Freezing
    {
        get;
        private set;
    }

    public int FreezingFrames
    {
        get;
        private set;
    }

    public Action OnFreezeComplete
    {
        get;
        private set;
    }

    public int FreezeFrameCounter
    {
        get;
        private set;
    }

    public int FreezingFrameCounter
    {
        get;
        private set;
    }

    public bool FreezingSprites
    {
        get;
        private set;
    } = false;

    public int FreezingSpritesFrames
    {
        get;
        private set;
    } = 0;

    public int FreezingSpritesFrameCounter
    {
        get;
        private set;
    } = 0;

    public Action OnFreezeSpritesComplete
    {
        get;
        private set;
    } = null;

    public Action DelayedAction
    {
        get;
        private set;
    } = null;

    public int DelayedActionFrames
    {
        get;
        private set;
    } = 0;

    public int DelayedActionFrameCounter
    {
        get;
        private set;
    } = 0;

    public RNG RNG
    {
        get;
        private set;
    }

    public Boss Boss
    {
        get => boss;
        private set => boss = value;
    }

    public bool BossBattle
    {
        get;
        private set;
    } = false;

    public bool BossIntroducing
    {
        get;
        private set;
    } = false;

    public int CurrentSaveSlot
    {
        get;
        set;
    } = 0;

    public bool Editing
    {
        get;
        set;
    } = false;

    public RectangleF RenderRectangle => DrawBox.ToRectangleF();

    public WaveStreamFactory WaveStreamUtil
    {
        get;
        private set;
    }

    private PlayerPhysicsProfile playerPhysics = PlayerPhysicsProfile.Legacy;

    /// <summary>
    /// Opt into original object-slot capacities, occupancy and retained fractions.
    /// Set before loading content; pools capture this policy when created.
    /// Independent of the selected X physics profile; disabled for ordinary engine use.
    /// </summary>
    public bool UseOriginalObjectSlots
    {
        get; set;
    }

    /// <summary>Runtime camera policy: allowed screen region for the followed entity; null retains legacy tracking.</summary>
    public Box? CameraFocusScreenBounds
    {
        get; set;
    }

    /// <summary>Run player-owned shots, including newly created shots, after the player and before other controllers (X2).</summary>
    public bool UpdatePlayerWeaponsAfterPlayer
    {
        get; set;
    }

    /// <summary>Controllers that own shot contact use the same dispatch order as the frame loop.</summary>
    public bool DispatchPlayerBeforeActors => Player != null &&
        (PlayerProfile.SourceGame == XSharp.Engine.Content.OriginalGame.X3 || UpdatePlayerWeaponsAfterPlayer || UpdatePlayerPhysicsBeforeActors);

    /// <summary>Complete player and weapon motion before actor AI reads their positions.</summary>
    public bool UpdatePlayerPhysicsBeforeActors
    {
        get => updatePlayerPhysicsBeforeActors ?? PlayerPhysics.CompletePlayerPhysicsBeforeActors;
        set => updatePlayerPhysicsBeforeActors = value;
    }
    private bool? updatePlayerPhysicsBeforeActors;
    private readonly HashSet<Entity> earlyPostThinkEntities = [];

    internal void CompleteEntityPostThink(Entity entity)
    {
        if (IsPlayerUpdateHeld(entity) || earlyPostThinkEntities.Contains(entity)) return;
        entity.PostThink();
        if (entity is Player target && pendingMotionEffects != null)
            FinishPlayerMotion(target);
    }

    private bool explicitPlayerPhysics;
    public PlayerPhysicsProfile PlayerPhysics
    {
        get => playerPhysics;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            value.Validate();
            playerPhysics = value;
            explicitPlayerPhysics = true;
        }
    }

    protected BaseEngine()
    {
        if (InitialProfile("XSHARP_PHYSICS", PlayerPhysicsProfile.FromName) is { } physics)
            PlayerPhysics = physics;
    }

    protected abstract WaveStreamFactory CreateWaveStreamUtil();

    protected virtual void Initialize(dynamic initializers)
    {
        ConfigurePlayerProfileEnvironment();
        RNG = new RNG();

        Entities = new EntityFactory();
        aliveEntities = [];
        spawnedEntities = [];
        removedEntities = [];
        sprites = new List<Sprite>[NUM_SPRITE_LAYERS];
        huds = new List<HUD>[NUM_SPRITE_LAYERS];

        for (int i = 0; i < sprites.Length; i++)
            sprites[i] = [];

        for (int i = 0; i < huds.Length; i++)
            huds[i] = [];

        freezingSpriteExceptions = [];
        checkpoints = [];

        spriteSheets = [];
        spriteSheetsByName = [];

        precachedPalettes = [];
        precachedPalettesByName = [];

        precachedSounds = [];
        precachedSoundsByName = [];
        precachedSoundsByFileName = [];
        soundChannels = [];
        soundChannelsByName = [];

        FadingControl = new FadingControl();
        infoMessageFadingControl = new FadingControl();

        precacheActions = [];
        entityClasses = [];
        entityInputs = [];
        entityOutputs = [];

        cameraConstraints = [];

        WaveStreamUtil = CreateWaveStreamUtil();

        // Sound channels:
        // 0 - X
        // 1 - Weapons (including X-Buster)
        // 2 - Effects (charging, explosions, damage hit, etc)
        // 3 - OST
        // 4 - Enemies (including bosses)
        // 5 - Ambient
        // 6 - Unused
        // 7 - Unused

        CreateSoundChannel("X", 0.25f); // 0
        CreateSoundChannel("Weapons", 0.25f); // 1
        CreateSoundChannel("Effects", 0.25f); // 2
        CreateSoundChannel("OST", 0.5f); // 3
        CreateSoundChannel("Enemies", 0.25f); // 4
        CreateSoundChannel("Ambient", 0.25f); // 5
        CreateSoundChannel("Unused1", 0.25f); // 6
        CreateSoundChannel("Unused2", 0.25f); // 7

        loadingLevel = true;

        ConfigureStageScale(DEFAULT_DRAW_SCALE);
        UpdateScale();

        World = new MMXWorld(32, 32);
        partition = new Partition<Entity>(World.ForegroundLayout.BoundingBox, World.ForegroundLayout.SceneRowCount, World.ForegroundLayout.SceneColCount);
        resultSet = [];

        ResetDevice();
        LoadInitialLevel();

        FrameCounter = 0;
        renderFrameCounter = 0;
        lastRenderFrameCounter = 0;
        clock.Start();
        videoFrameClock.Reset(clock.ElapsedTicks);
        lastMeasuringFPSElapsedTicks = clock.ElapsedTicks;

        RegisterInputsAndOutputs();

        Running = true;
    }

    private void RegisterInputsAndOutputs()
    {
        var assemblies = AppDomain.CurrentDomain.GetAssemblies();
        foreach (var assembly in assemblies)
        {
            var types = assembly.GetTypes()
                .Where(t => t.IsClass && !t.IsAbstract && t.IsSubclassOf(typeof(Entity)));

            foreach (var type in types)
            {
                var attr = type.GetCustomAttribute<EntityAttribute>(inherit: false);
                if (attr != null)
                {
                    string className = attr.ClassName;
                    className ??= type.Name;
                    RegisterEntityClass(className, type);
                }

                var methods = type.GetMethods(BindingFlags.Public | BindingFlags.Instance);
                foreach (var method in methods)
                {
                    var methodAttr = method.GetCustomAttribute<InputAttribute>(inherit: true);
                    if (methodAttr == null)
                        continue;

                    string inputName = methodAttr.Name;
                    inputName ??= method.Name;
                    RegisterEntityInput(type, inputName, method);
                }

                var events = type.GetEvents(BindingFlags.Public);
                foreach (var evt in events)
                {
                    var eventAttr = evt.GetCustomAttribute<OutputAttribute>(inherit: true);
                    if (eventAttr == null)
                        continue;

                    string outputName = eventAttr.Name;
                    outputName ??= evt.Name;
                    RegisterEntityOutput(type, outputName, evt);
                }
            }
        }
    }

    /// <summary>Root directory for local sound files and extraction manifests.</summary>
    public string SoundAssetsDirectory { get; set; } = Path.Combine("Assets", "Sounds");

    public bool PrecacheSound(string name, string relativePath, out PrecachedSound sound, bool raiseExceptionIfNameExists = true)
    {
        // Reusing a decoded asset must not even probe for a sibling manifest during gameplay.
        if (precachedSoundsByFileName.ContainsKey(relativePath))
            return CacheSound(name, relativePath, null, out sound, raiseExceptionIfNameExists);
        RequireAssetPrecache(relativePath);
        string file = Path.Combine(SoundAssetsDirectory, relativePath);
        return CacheSound(name, relativePath, AudioAssetManifest.FindForFile(file, OpenSoundAssetFile, SoundAssetFileExists), out sound, raiseExceptionIfNameExists);
    }

    private bool CacheSound(string name, string relativePath, AudioAssetMetadata metadata, out PrecachedSound sound,
        bool raiseExceptionIfNameExists = true)
    {
        // A name must never silently alias another file when an existing file is reused.
        if (precachedSoundsByName.TryGetValue(name, out int namedIndex) &&
            precachedSounds[namedIndex].RelativePath != relativePath)
        {
            if (raiseExceptionIfNameExists)
                throw new DuplicatePrecachedSoundNameException(name);
            sound = precachedSounds[namedIndex];
            return false;
        }
        if (precachedSoundsByFileName.TryGetValue(relativePath, out int index))
        {
            sound = precachedSounds[index];
            if (metadata != null && sound.Metadata != null &&
                (sound.Metadata with
                {
                    Id = metadata.Id
                }) != metadata)
                throw new InvalidDataException("Conflicting metadata for a cached sound.");
            if (metadata != null && sound.Metadata == null)
            {
                RequireAssetPrecache(relativePath);
                metadata.ValidateContent(sound.Stream, OpenSoundAssetFile);
                sound.Metadata = metadata;
            }
            sound.AddName(name);
            precachedSoundsByName.TryAdd(name, index);
            return false;
        }
        RequireAssetPrecache(relativePath);
        var stream = DecodeSoundAsset(relativePath);
        try
        {
            metadata?.ValidateContent(stream, OpenSoundAssetFile);
        }
        catch { stream.Dispose(); throw; }
        sound = new PrecachedSound(name, relativePath, stream, metadata);
        index = precachedSounds.Count;
        precachedSounds.Add(sound);
        precachedSoundsByName.Add(name, index);
        precachedSoundsByFileName.Add(relativePath, index);
        return true;
    }

    public bool PrecacheSound(string name, string relativePath)
    {
        return PrecacheSound(name, relativePath, out _);
    }

    /// <summary>Loads one audible native ID and its PCM loop data, including shared SFX clips.</summary>
    public bool PrecacheSoundFromManifest(string name, string relativeManifestPath, int id)
    {
        RequireAssetPrecache(relativeManifestPath);
        var metadata = AudioAssetManifest.Load(Path.Combine(SoundAssetsDirectory, relativeManifestPath), OpenSoundAssetFile).GetEntry(id);
        return CacheManifestSound(name, metadata);
    }

    internal bool CacheManifestSound(string name, AudioAssetMetadata metadata)
    {
        string root = Path.GetFullPath(SoundAssetsDirectory);
        if (!metadata.FilePath.StartsWith(root + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("Manifest audio must remain inside the sound assets directory.");
        string relative = Path.GetRelativePath(root, metadata.FilePath);
        return CacheSound(name, relative, metadata, out _);
    }

    protected virtual void Unload()
    {
        ShutdownControllerConnections();
        ShutdownDeveloperConsole();
        UnloadLevel();

        foreach (var channel in soundChannels)
            DisposeResource(channel);

        soundChannels.Clear();
        soundChannelsByName.Clear();

        foreach (var sound in precachedSounds)
            DisposeResource(sound);

        precachedSounds.Clear();
        nativeSoundPlayback = null;
        precachedSoundsByName.Clear();
        precachedSoundsByFileName.Clear();

        DisposeResource(mmx);
        DisposeDevice();
    }

    protected abstract ITexture CreateStageTexture();

    protected abstract void InitGraphicDevice();

    private void CreateFonts()
    {
        var fontDescription = new FontDescription()
        {
            Height = 36,
            Italic = false,
            CharacterSet = FontCharacterSet.Ansi,
            FaceName = "Arial",
            OutputPrecision = FontPrecision.TrueType,
            PitchAndFamily = FontPitchAndFamily.Default,
            Quality = FontQuality.Antialiased,
            Weight = FontWeight.Bold
        };

        infoFont = CreateFont(fontDescription);

        fontDescription = new FontDescription()
        {
            Height = 24,
            Italic = false,
            CharacterSet = FontCharacterSet.Ansi,
            FaceName = "Arial",
            OutputPrecision = FontPrecision.TrueType,
            PitchAndFamily = FontPitchAndFamily.Default,
            Quality = FontQuality.Antialiased,
            Weight = FontWeight.Bold
        };

        coordsTextFont = CreateFont(fontDescription);

        fontDescription = new FontDescription()
        {
            Height = 24,
            Italic = false,
            CharacterSet = FontCharacterSet.Ansi,
            FaceName = "Arial",
            OutputPrecision = FontPrecision.TrueType,
            PitchAndFamily = FontPitchAndFamily.Default,
            Quality = FontQuality.Antialiased,
            Weight = FontWeight.Bold
        };

        highlightMapTextFont = CreateFont(fontDescription);
    }

    protected abstract IKeyboard CreateKeyboard();

    protected abstract IJoystick CreateJoystick();

    // A failed initialization retries with the previous driver. Keep the
    // pre-reset colors until the whole rebuild succeeds, including that retry.
    private LevelPaletteSnapshot pendingDevicePalettes;

    protected virtual void ResetDevice()
    {
        using var assetScope = BeginAssetPrecache();
        pendingDevicePalettes ??= LevelPaletteSnapshot.Capture(this);
        DisposeDevice();
        InitGraphicDevice();

        keyboard?.Dispose();
        keyboard = CreateKeyboard();
        UpdateControllerConnections(Environment.TickCount64);

        CreateFonts();
        RecreateDialogueResources();

        line = CreateLine();

        whitePixelTexture = CreateImageTextureFromEmbeddedResource("Tiles.white_pixel.png", false);
        blackPixelTexture = CreateImageTextureFromEmbeddedResource("Tiles.black_pixel.png", false);

        stageTexture = CreateStageTexture();
        PrepareSnesColorComposition();
        PrepareScanlineScroll();

        RecallPrecacheActions();

        // Load tiles & object positions from the ROM (if exist)

        if (romLoaded)
        {
            mmx.SetLevel(mmx.Level, CurrentCheckpoint?.Point ?? mmx.Point, mmx.ObjLoad, mmx.TileLoad, mmx.PalLoad);
            mmx.LoadTilesAndPalettes();
            mmx.LoadPalette(false);
            mmx.LoadPalette(true);
            mmx.RefreshMapCache(false);
            mmx.RefreshMapCache(true);

            World.Tessellate();
        }

        if (customLevel != null)
        {
            customLevel.ApplyGraphics(this);
            World.Tessellate();
        }
        pendingDevicePalettes?.Apply(this);
        RecreateSceneryResources();
        foreach (var entity in Entities)
        {
            if (entity is Sprite sprite)
                sprite.OnDeviceReset();
        }
        if (nativePausePackage != null && !PostStageMenuActive)
            PrecacheNativePauseMenu();
        if (PauseMenu?.SettingsEnabled == true)
            PrecacheNativeSettingsPresentation();
        PrecacheHUDLayoutImages();
        PrepareHighwayLighting();
        RestoreX2DefeatTiles(pendingDevicePalettes);
        if (clock.IsRunning) simulationClock.Reset();
        pendingDevicePalettes = null;
    }

    public void SetCheckpoint(Checkpoint value, int objectTile = -1, int backgroundTile = -1, int palette = -1)
    {
        if (CurrentCheckpoint != value)
        {
            var previousLayer = CurrentLevelPackage?.PlayerLayer(CurrentCheckpoint);
            currentCheckpoint = Entities.GetReferenceTo(value);
            if (!loadingLevel && previousLayer != CurrentLevelPackage?.PlayerLayer(value) && Player is { Alive: true } currentPlayer)
                currentPlayer.RefreshSpriteLayer();
            if (CurrentCheckpoint != null)
            {
                CameraConstraintsBox = CurrentCheckpoint.Hitbox;
                if (loadingLevel) SetArrivalCameraTop();

                if (loadingLevel && CurrentGame is XSharp.Engine.Content.OriginalGame.X1 or XSharp.Engine.Content.OriginalGame.X2 &&
                    (romLoaded ? !mmx.HasBackgroundTransitions : customLevel?.NativePaletteWrites == true))
                    XSharp.Engine.Entities.Logical.BackgroundFollow.PlaceHalfSpeedCheckpoint(this, CurrentCheckpoint);

                if (customLevel != null)
                {
                    var defaults = customLevel.ResourcesFor(CurrentCheckpoint.Point);
                    SetPackageResources(new(objectTile < 0 ? defaults.ObjectTile : objectTile,
                        backgroundTile < 0 ? defaults.BackgroundTile : backgroundTile, palette < 0 ? defaults.Palette : palette));
                }
                else if (romLoaded)
                {
                    mmx.SetLevel(mmx.Level, CurrentCheckpoint.Point, objectTile, backgroundTile, palette);
                    mmx.LoadTilesAndPalettes();
                    mmx.LoadPalette(false);
                    mmx.LoadPalette(true);
                    mmx.RefreshMapCache(false);
                    mmx.RefreshMapCache(true);
                }
            }
            else
            {
                CameraConstraintsBox = World.ForegroundLayout.BoundingBox;
            }
        }
    }

    internal void AddChargingEffectFrames(SpriteSheet.FrameSequence sequence, int level)
    {
        sequence.Sheet.CurrentTexture = CreateChargingTexture([new Vector(27, 2), new Vector(27, 46)], [true, true], [2, 2], level);
        sequence.AddFrame(0, 0, CHARGING_EFFECT_HITBOX_SIZE, CHARGING_EFFECT_HITBOX_SIZE, 1, true, OriginPosition.CENTER);
        sequence.Sheet.CurrentTexture = CreateChargingTexture([new Vector(27, 3), new Vector(27, 45), new Vector(5, 24), new Vector(49, 24)], [true, true, true, true], [2, 2, 2, 2], level);
        sequence.AddFrame(0, 0, CHARGING_EFFECT_HITBOX_SIZE, CHARGING_EFFECT_HITBOX_SIZE, 1, false, OriginPosition.CENTER);
        sequence.Sheet.CurrentTexture = CreateChargingTexture([new Vector(6, 24), new Vector(27, 5), new Vector(27, 44), new Vector(48, 24)], [true, true, true, true], [2, 2, 2, 2], level);
        sequence.AddFrame(0, 0, CHARGING_EFFECT_HITBOX_SIZE, CHARGING_EFFECT_HITBOX_SIZE, 1, false, OriginPosition.CENTER);
        sequence.Sheet.CurrentTexture = CreateChargingTexture([new Vector(7, 24), new Vector(11, 40), new Vector(43, 8), new Vector(47, 24), new Vector(27, 43), new Vector(28, 6)], [true, true, true, true, false, false], [2, 1, 1, 2, 2, 2], level);
        sequence.AddFrame(0, 0, CHARGING_EFFECT_HITBOX_SIZE, CHARGING_EFFECT_HITBOX_SIZE, 1, false, OriginPosition.CENTER);
        sequence.Sheet.CurrentTexture = CreateChargingTexture([new Vector(8, 24), new Vector(12, 39), new Vector(42, 9), new Vector(46, 24), new Vector(27, 42), new Vector(28, 7)], [true, true, true, true, false, false], [2, 1, 1, 2, 2, 2], level);
        sequence.AddFrame(0, 0, CHARGING_EFFECT_HITBOX_SIZE, CHARGING_EFFECT_HITBOX_SIZE, 1, false, OriginPosition.CENTER);
        sequence.Sheet.CurrentTexture = CreateChargingTexture([new Vector(11, 8), new Vector(13, 38), new Vector(41, 10), new Vector(43, 40), new Vector(10, 25), new Vector(27, 41), new Vector(27, 7), new Vector(44, 23)], [true, true, true, true, false, false, false, false], [1, 2, 2, 1, 2, 1, 1, 2], level);
        sequence.AddFrame(0, 0, CHARGING_EFFECT_HITBOX_SIZE, CHARGING_EFFECT_HITBOX_SIZE, 1, false, OriginPosition.CENTER);
        sequence.Sheet.CurrentTexture = CreateChargingTexture([new Vector(12, 9), new Vector(14, 37), new Vector(40, 11), new Vector(42, 39), new Vector(11, 25), new Vector(28, 9), new Vector(43, 23)], [true, true, true, true, false, false, false], [1, 2, 2, 1, 2, 1, 2], level);
        sequence.AddFrame(0, 0, CHARGING_EFFECT_HITBOX_SIZE, CHARGING_EFFECT_HITBOX_SIZE, 1, false, OriginPosition.CENTER);
        sequence.Sheet.CurrentTexture = CreateChargingTexture([new Vector(13, 10), new Vector(19, 44), new Vector(35, 4), new Vector(41, 38), new Vector(12, 25), new Vector(16, 36), new Vector(39, 13), new Vector(43, 24)], [true, true, true, true, false, false, false, false], [1, 2, 2, 1, 1, 2, 2, 1], level);
        sequence.AddFrame(0, 0, CHARGING_EFFECT_HITBOX_SIZE, CHARGING_EFFECT_HITBOX_SIZE, 1, false, OriginPosition.CENTER);
        sequence.Sheet.CurrentTexture = CreateChargingTexture([new Vector(14, 11), new Vector(19, 43), new Vector(35, 5), new Vector(40, 37), new Vector(13, 25), new Vector(17, 35), new Vector(38, 14), new Vector(42, 24)], [true, true, true, true, false, false, false, false], [1, 2, 2, 1, 1, 2, 2, 1], level);
        sequence.AddFrame(0, 0, CHARGING_EFFECT_HITBOX_SIZE, CHARGING_EFFECT_HITBOX_SIZE, 1, false, OriginPosition.CENTER);
        sequence.Sheet.CurrentTexture = CreateChargingTexture([new Vector(7, 16), new Vector(20, 42), new Vector(34, 6), new Vector(47, 32), new Vector(16, 13), new Vector(18, 34), new Vector(37, 15), new Vector(39, 36)], [true, true, true, true, false, false, false, false], [2, 1, 1, 2, 1, 2, 2, 1], level);
        sequence.AddFrame(0, 0, CHARGING_EFFECT_HITBOX_SIZE, CHARGING_EFFECT_HITBOX_SIZE, 1, false, OriginPosition.CENTER);
        sequence.Sheet.CurrentTexture = CreateChargingTexture([new Vector(8, 16), new Vector(20, 41), new Vector(34, 7), new Vector(46, 32), new Vector(17, 4), new Vector(19, 33), new Vector(36, 16), new Vector(38, 35)], [true, true, true, true, false, false, false, false], [2, 1, 1, 2, 1, 2, 2, 1], level);
        sequence.AddFrame(0, 0, CHARGING_EFFECT_HITBOX_SIZE, CHARGING_EFFECT_HITBOX_SIZE, 1, false, OriginPosition.CENTER);
        sequence.Sheet.CurrentTexture = CreateChargingTexture([new Vector(9, 16), new Vector(19, 4), new Vector(24, 40), new Vector(33, 8), new Vector(35, 44), new Vector(45, 31), new Vector(18, 15), new Vector(37, 34)], [true, true, true, true, true, true, false, false], [2, 2, 1, 1, 2, 2, 1, 1], level);
        sequence.AddFrame(0, 0, CHARGING_EFFECT_HITBOX_SIZE, CHARGING_EFFECT_HITBOX_SIZE, 1, false, OriginPosition.CENTER);
        sequence.Sheet.CurrentTexture = CreateChargingTexture([new Vector(10, 17), new Vector(19, 5), new Vector(21, 39), new Vector(39, 9), new Vector(35, 43), new Vector(44, 30), new Vector(19, 16), new Vector(36, 33)], [true, true, true, true, true, true, false, false], [2, 2, 1, 1, 2, 2, 1, 1], level);
        sequence.AddFrame(0, 0, CHARGING_EFFECT_HITBOX_SIZE, CHARGING_EFFECT_HITBOX_SIZE, 1, false, OriginPosition.CENTER);
        sequence.Sheet.CurrentTexture = CreateChargingTexture([new Vector(7, 32), new Vector(47, 16), new Vector(12, 18), new Vector(21, 7), new Vector(22, 38), new Vector(33, 11), new Vector(35, 43), new Vector(44, 31)], [true, true, false, false, false, false, false, false], [2, 2, 2, 2, 1, 1, 2, 2], level);
        sequence.AddFrame(0, 0, CHARGING_EFFECT_HITBOX_SIZE, CHARGING_EFFECT_HITBOX_SIZE, 1, false, OriginPosition.CENTER);
        sequence.Sheet.CurrentTexture = CreateChargingTexture([new Vector(8, 32), new Vector(46, 16), new Vector(13, 19), new Vector(20, 8), new Vector(22, 37), new Vector(33, 12), new Vector(36, 42), new Vector(43, 30)], [true, true, false, false, false, false, false, false], [2, 2, 2, 2, 1, 1, 2, 2], level);
        sequence.AddFrame(0, 0, CHARGING_EFFECT_HITBOX_SIZE, CHARGING_EFFECT_HITBOX_SIZE, 1, false, OriginPosition.CENTER);
        sequence.Sheet.CurrentTexture = CreateChargingTexture([new Vector(21, 8), new Vector(33, 40), new Vector(10, 32), new Vector(14, 19), new Vector(42, 30), new Vector(46, 18)], [true, true, false, false, false, false], [1, 1, 2, 2, 2, 2], level);
        sequence.AddFrame(0, 0, CHARGING_EFFECT_HITBOX_SIZE, CHARGING_EFFECT_HITBOX_SIZE, 1, false, OriginPosition.CENTER);
        sequence.Sheet.CurrentTexture = CreateChargingTexture([new Vector(21, 9), new Vector(33, 39), new Vector(11, 32), new Vector(15, 20), new Vector(41, 29), new Vector(45, 18)], [true, true, false, false, false, false], [1, 1, 2, 2, 2, 2], level);
        sequence.AddFrame(0, 0, CHARGING_EFFECT_HITBOX_SIZE, CHARGING_EFFECT_HITBOX_SIZE, 1, false, OriginPosition.CENTER);
        sequence.Sheet.CurrentTexture = CreateChargingTexture([new Vector(11, 29), new Vector(43, 17), new Vector(23, 10)], [true, true, false], [1, 1, 1], level);
        sequence.AddFrame(0, 0, CHARGING_EFFECT_HITBOX_SIZE, CHARGING_EFFECT_HITBOX_SIZE, 1, false, OriginPosition.CENTER);
        sequence.Sheet.CurrentTexture = CreateChargingTexture([new Vector(13, 30), new Vector(42, 19)], [true, true], [1, 1], level);
        sequence.AddFrame(0, 0, CHARGING_EFFECT_HITBOX_SIZE, CHARGING_EFFECT_HITBOX_SIZE, 1, false, OriginPosition.CENTER);
        sequence.Sheet.CurrentTexture = CreateChargingTexture([new Vector(14, 29), new Vector(41, 20)], [false, false], [1, 1], level);
        sequence.AddFrame(0, 0, CHARGING_EFFECT_HITBOX_SIZE, CHARGING_EFFECT_HITBOX_SIZE, 1, false, OriginPosition.CENTER);
        sequence.Sheet.CurrentTexture = CreateChargingTexture([new Vector(15, 29), new Vector(40, 20)], [false, false], [1, 1], level);
        sequence.AddFrame(0, 0, CHARGING_EFFECT_HITBOX_SIZE, CHARGING_EFFECT_HITBOX_SIZE, 1, false, OriginPosition.CENTER);
        sequence.Sheet.CurrentTexture = CreateChargingTexture([new Vector(27, 1), new Vector(27, 47)], [true, true], [2, 2], level);
        sequence.AddFrame(0, 0, CHARGING_EFFECT_HITBOX_SIZE, CHARGING_EFFECT_HITBOX_SIZE, 1, false, OriginPosition.CENTER);
    }

    public void StartFadingOST(float volume, int frames, bool fadeIn, Action onFadingComplete = null)
    {
        soundChannels[3].SaveVolume();

        FadingOST = true;
        FadingOSTInitialVolume = soundChannels[3].Volume;
        FadingOSTVolume = volume;
        FadingOSTFrames = frames;
        FadingOSTLevel = fadeIn ? 1 : 0;
        FadeInOST = fadeIn;
        FadingOSTTick = 0;
        OnFadingOSTComplete = onFadingComplete;
    }

    public void StartFadingOST(float volume, int frames, Action onFadingComplete = null)
    {
        StartFadingOST(volume, frames, false, onFadingComplete);
    }

    internal ITexture CreateChargingTexture(Vector[] points, bool[] large, int[] types, int level)
    {
        int width1 = (int) NextHighestPowerOfTwo(CHARGING_EFFECT_HITBOX_SIZE);
        int height1 = (int) NextHighestPowerOfTwo(CHARGING_EFFECT_HITBOX_SIZE);
        int length = width1 * height1;

        var result = CreateEmptyTexture(width1, height1);
        DataRectangle rect = result.LockRectangle(true);

        ZeroDataRect(rect, length);

        for (int i = 0; i < points.Length; i++)
        {
            if (large[i])
                DrawChargingPointLarge(rect, length, points[i], level, types[i]);
            else
                DrawChargingPointSmall(rect, length, points[i], level, types[i]);
        }

        result.UnlockRectangle();
        return result;
    }

    public virtual ITexture CreateAtlasSource(int width, int height) => CreateEmptyTexture(width, height, Format.A8R8G8B8);

    public abstract ITexture CreateEmptyTexture(int width, int height, Format format = Format.L8);

    public abstract ITexture CreateImageTextureFromFile(string filePath, bool systemMemory = true);

    public ITexture CreateImageTextureFromEmbeddedResource(string path, bool systemMemory = true)
    {
        if (path is "Sprites.X.X[small].png" or "Sprites.X.Weapons.png" or "Sprites.X.Effects.png")
        {
            using var stream = OpenAssetForPrecache(path);
            return CreateImageTextureFromStream(stream, systemMemory);
        }
        return CreateImageTextureFromEmbeddedResource(Assembly.GetExecutingAssembly(), path, systemMemory);
    }

    public ITexture CreateImageTextureFromEmbeddedResource(Assembly assembly, string path, bool systemMemory = true)
    {
        RequireAssetPrecache(path);
        string assemblyName = assembly.GetName().Name;
        using var stream = assembly.GetManifestResourceStream($"{assemblyName}.Assets.{path}");
        var texture = CreateImageTextureFromStream(stream, systemMemory);
        return texture;
    }

    public abstract ITexture CreateImageTextureFromStream(Stream stream, bool systemMemory = true);

    protected abstract IFont CreateFont(FontDescription description);

    protected abstract ILine CreateLine();

    /// <summary>Draw a prepared atlas region at a world position when supported by the host.</summary>
    public virtual bool TryRenderRegion(ITexture texture, Palette palette, FadingControl fading, Box source, Vector position, Matrix transform) => false;

    public abstract void RenderSprite(ITexture texture, Palette palette, FadingControl fadingControl, Box box, Matrix transform, int repeatX = 1, int repeatY = 1);

    public void RenderSprite(ITexture texture, FadingControl fadingControl, Box box, Matrix transform, int repeatX = 1, int repeatY = 1)
    {
        RenderSprite(texture, null, fadingControl, box, transform, repeatX, repeatY);
    }

    public void RenderSprite(ITexture texture, FadingControl fadingControl, Vector v, Matrix transform, int repeatX = 1, int repeatY = 1)
    {
        RenderSprite(texture, null, fadingControl, v, transform, repeatX, repeatY);
    }

    public void RenderSprite(ITexture texture, FadingControl fadingControl, FixedSingle x, FixedSingle y, Matrix transform, int repeatX = 1, int repeatY = 1)
    {
        RenderSprite(texture, null, fadingControl, new Box(x, y, texture.Width, texture.Height), transform, repeatX, repeatY);
    }

    public void RenderSprite(ITexture texture, Palette palette, FadingControl fadingControl, Vector v, Matrix transform, int repeatX = 1, int repeatY = 1)
    {
        activeX3HighPage?.Observe(texture, palette, fadingControl, v, transform, repeatX, repeatY);
        RenderSprite(texture, palette, fadingControl, new Box(v.X, v.Y, texture.Width, texture.Height), transform, repeatX, repeatY);
    }

    public void RenderSprite(ITexture texture, Palette palette, FadingControl fadingControl, FixedSingle x, FixedSingle y, Matrix transform, int repeatX = 1, int repeatY = 1)
    {
        RenderSprite(texture, palette, fadingControl, new Box(x, y, texture.Width, texture.Height), transform, repeatX, repeatY);
    }

    private void ClearEntities()
    {
        DisposeHighwayLighting();
        liveStage?.Clear();
        Entities.Clear();
        aliveEntities.Clear();

        foreach (var layer in sprites)
            layer.Clear();

        foreach (var layer in huds)
            layer.Clear();

        spawnedEntities.Clear();
        removedEntities.Clear();

        freezingSpriteExceptions.Clear();
    }

    private const int SpawnFadeFrames = 26;

    // Keep the first moving player update fixed. The ordinary banner
    // follows the host fade. In X2 the allocation starts its own fade,
    // followed by 164 READY visits and two stationary player visits.
    private bool ShouldStartX2CheckpointReady()
    {
        if (CurrentGame != XSharp.Engine.Content.OriginalGame.X2 || CurrentStage is < 1 or > 8 ||
            CurrentLevelPackage?.NativeControllersEnabled != true || Editing ||
            GetSpriteSheetByName("Ready")?.GetFrameSequence("Ready") is not { } banner)
            return false;

        int pending = SPAWNING_BLACK_SCREEN_FRAMES - SpawningBlackScreenFrameCounter + SpawnFadeFrames + banner.Count;
        return pending == StageReadySequence.Allocated + ReadyHUD.StationaryVisits &&
            !Entities.Any(e => e is XSharp.Engine.Entities.Logical.CameraIntro &&
                e.Alive && !e.MarkedToRemove && !IsInterfaceEntity(e));
    }

    private void OnSpawningBlackScreenComplete(bool x2Checkpoint = false)
    {
        foreach (var channel in soundChannels)
            channel.Stop();

        FadingOST = false;
        FadingOSTLevel = 0;
        soundChannels[3].Volume = 0.5f;

        if (romLoaded)
        {
            if (CurrentGame == XSharp.Engine.Content.OriginalGame.X1)
            {
                switch (mmx.Level)
                {
                    case 8:
                        PlayOST("Chill Penguin", 83, 50.152);
                        break;

                    case 12:
                        PlayOST("Sigma Stage", 9.285, 4.677);
                        break;
                }
            }
        }

        customLevel?.PlayMusic(this);
        CurrentLevelDefinition?.OnReady(this);
        DispatchLevelScriptEvent("OnReady");
        FadingControl.Reset();
        if (x2Checkpoint)
        {
            ShowReadyHUD();
            ReadyHUD.BeginX2Checkpoint();
            // $00:D25A already submits the life meter during READY.
            EnsurePlayerLifeMeter();
        }
        else
            FadingControl.Start(Color.Black, SpawnFadeFrames, FadingFlags.COLORS, FadingFlags.COLORS, StartReadyHUD);
    }

    private Keys HandleInput(out bool nextFrame)
    {
        Keys keys = Keys.NONE;
        nextFrame = !frameAdvance;

        if (ENABLE_BACKGROUND_INPUT || IsFocused())
        {
            keyboard.Poll();
            var state = keyboard.GetCurrentState();
            bool capturingSettings = CaptureSettingsKeyboard(state);
            keys |= capturingSettings ? Keys.NONE : PollConsoleBindings(state);
            // Bind commands run during polling. A freeze/unfreeze affects this
            // update immediately; a single-step is consumed by OnFrame below.
            nextFrame = !frameAdvance;
            if (capturingSettings) state = new BlockedSettingsKeyboard();
            state = new ConsoleShortcutState(state, Console.Bindings);

            if (state.IsPressed(Key.Pause))
            {
                if (!wasPressingToggleFrameAdvance)
                {
                    wasPressingToggleFrameAdvance = true;
                    frameAdvance = !frameAdvance;
                    nextFrame = !frameAdvance;
                }
            }
            else
            {
                wasPressingToggleFrameAdvance = false;
            }

            bool legacyStep = state.IsPressed(Key.Backslash);
            Key? stepKey = capturingSettings ? null : legacyStep ? Key.Backslash : heldStepBinding;
            if (stepKey != frameStepKey)
            {
                frameStepKey = stepKey;
                frameAdvanceStartTime = Environment.TickCount64;
                // Bound keys already requested one consoleStep on the press.
                if (legacyStep)
                {
                    frameAdvance = true;
                    nextFrame = true;
                }
            }
            else if (stepKey.HasValue && frameAdvance &&
                Environment.TickCount64 - frameAdvanceStartTime >= FrameStepDelayMilliseconds)
            {
                // Keep the pause latch set. The host clock admits each normal
                // update while held, with no queued steps left over on release.
                nextFrame = true;
            }

            if (state.IsPressed(Key.F5) && !state.IsPressed(Key.LeftShift) && !state.IsPressed(Key.RightShift))
            {
                if (!wasPressingSaveState)
                {
                    wasPressingSaveState = true;
                    SaveState();
                }
            }
            else
            {
                wasPressingSaveState = false;
            }

            if (state.IsPressed(Key.F7) && !state.IsPressed(Key.LeftShift) && !state.IsPressed(Key.RightShift))
            {
                if (!wasPressingLoadState)
                {
                    wasPressingLoadState = true;
                    LoadState();
                }
            }
            else
            {
                wasPressingLoadState = false;
            }

            HandleDemoShortcuts(state.IsPressed(Key.F9), state.IsPressed(Key.F10));

            if (state.IsPressed(Key.Equals))
            {
                if (!wasPressingNextSlot)
                {
                    wasPressingNextSlot = true;
                    CurrentSaveSlot++;
                    if (CurrentSaveSlot >= SAVE_SLOT_COUNT)
                        CurrentSaveSlot = 0;

                    ShowInfoMessage($"Current save slot seted to #{CurrentSaveSlot}.");
                }
            }
            else
            {
                wasPressingNextSlot = false;
            }

            if (state.IsPressed(Key.Minus))
            {
                if (!wasPressingPreviousSlot)
                {
                    wasPressingPreviousSlot = true;
                    CurrentSaveSlot--;
                    if (CurrentSaveSlot < 0)
                        CurrentSaveSlot = SAVE_SLOT_COUNT - 1;

                    ShowInfoMessage($"Current save slot seted to #{CurrentSaveSlot}.");
                }
            }
            else
            {
                wasPressingPreviousSlot = false;
            }

            if (state.IsPressed(Key.N) && !Demo.Active)
            {
                if (!wasPressingToggleNoClip)
                {
                    wasPressingToggleNoClip = true;
                    if (Console.Cheats && Player != null)
                    {
                        // Use the same authorized, recordable path as the console command.
                        Console.Enqueue("noclip", true);
                        Console.Flush();
                        ShowInfoMessage($"No clip {(Player.NoClip ? "activated" : "deactivated")}.");
                    }
                }
            }
            else
            {
                wasPressingToggleNoClip = false;
            }

            if (state.IsPressed(Key.M) && !Demo.Active)
            {
                if (!wasPressingToggleCameraConstraints)
                {
                    wasPressingToggleCameraConstraints = true;
                    if (Console.Cheats)
                    {
                        Console.Enqueue("toggle camera_unlocked", true);
                        Console.Flush();
                        ShowInfoMessage($"Camera constraints {(NoCameraConstraints ? "deactivated" : "activated")}.");
                    }
                }
            }
            else
            {
                wasPressingToggleCameraConstraints = false;
            }

            if (state.IsPressed(Key.D1))
            {
                if (!wasPressingToggleDrawCollisionBox)
                {
                    wasPressingToggleDrawCollisionBox = true;
                    drawHitbox = !drawHitbox;

                    ShowInfoMessage($"Draw hitbox {(drawHitbox ? "activated" : "deactivated")}.");
                }
            }
            else
            {
                wasPressingToggleDrawCollisionBox = false;
            }

            if (state.IsPressed(Key.D2))
            {
                if (!wasPressingToggleShowColliders)
                {
                    wasPressingToggleShowColliders = true;
                    showColliders = !showColliders;

                    ShowInfoMessage($"Show colliders {(showColliders ? "activated" : "deactivated")}.");
                }
            }
            else
            {
                wasPressingToggleShowColliders = false;
            }

            if (state.IsPressed(Key.D3))
            {
                if (!wasPressingToggleDrawMapBounds)
                {
                    wasPressingToggleDrawMapBounds = true;
                    drawLevelBounds = !drawLevelBounds;

                    ShowInfoMessage($"Draw level bounds {(drawLevelBounds ? "activated" : "deactivated")}.");
                }
            }
            else
            {
                wasPressingToggleDrawMapBounds = false;
            }

            if (state.IsPressed(Key.D4))
            {
                if (!wasPressingToggleDrawTouchingMapBounds)
                {
                    wasPressingToggleDrawTouchingMapBounds = true;
                    drawTouchingMapBounds = !drawTouchingMapBounds;

                    ShowInfoMessage($"Draw touching tilemap bounds {(drawTouchingMapBounds ? "activated" : "deactivated")}.");
                }
            }
            else
            {
                wasPressingToggleDrawTouchingMapBounds = false;
            }

            if (state.IsPressed(Key.D5))
            {
                if (!wasPressingToggleDrawHighlightedPointingTiles)
                {
                    wasPressingToggleDrawHighlightedPointingTiles = true;
                    drawHighlightedPointingTiles = !drawHighlightedPointingTiles;

                    ShowInfoMessage($"Draw highlighted pointing tiles {(drawHighlightedPointingTiles ? "activated" : "deactivated")}.");
                }
            }
            else
            {
                wasPressingToggleDrawHighlightedPointingTiles = false;
            }

            if (state.IsPressed(Key.D6))
            {
                if (!wasPressingToggleDrawPlayerOriginAxis)
                {
                    wasPressingToggleDrawPlayerOriginAxis = true;
                    drawPlayerOriginAxis = !drawPlayerOriginAxis;

                    ShowInfoMessage($"Draw player origin axis {(drawPlayerOriginAxis ? "activated" : "deactivated")}.");
                }
            }
            else
            {
                wasPressingToggleDrawPlayerOriginAxis = false;
            }

            if (state.IsPressed(Key.D7))
            {
                if (!wasPressingToggleShowInfoText)
                {
                    wasPressingToggleShowInfoText = true;
                    showInfoText = !showInfoText;

                    ShowInfoMessage($"Show info text {(showInfoText ? "activated" : "deactivated")}.");
                }
            }
            else
            {
                wasPressingToggleShowInfoText = false;
            }

            if (state.IsPressed(Key.D8))
            {
                if (!wasPressingToggleShowCheckpointBounds)
                {
                    wasPressingToggleShowCheckpointBounds = true;
                    showCheckpointBounds = !showCheckpointBounds;

                    ShowInfoMessage($"Show checkpoint bounds {(showCheckpointBounds ? "activated" : "deactivated")}.");
                }
            }
            else
            {
                wasPressingToggleShowCheckpointBounds = false;
            }

            if (state.IsPressed(Key.D9))
            {
                if (!wasPressingToggleShowTriggerBounds)
                {
                    wasPressingToggleShowTriggerBounds = true;
                    showTriggerBounds = !showTriggerBounds;

                    ShowInfoMessage($"Show trigger bounds {(showTriggerBounds ? "activated" : "deactivated")}.");
                }
            }
            else
            {
                wasPressingToggleShowTriggerBounds = false;
            }

            if (state.IsPressed(Key.D0))
            {
                if (!wasPressingToggleShowTriggerCameraLook)
                {
                    wasPressingToggleShowTriggerCameraLook = true;
                    showTriggerCameraLockDirection = !showTriggerCameraLockDirection;

                    ShowInfoMessage($"Show trigger camera lock direction {(showTriggerCameraLockDirection ? "activated" : "deactivated")}.");
                }
            }
            else
            {
                wasPressingToggleShowTriggerCameraLook = false;
            }

            if (state.IsPressed(Key.F1))
            {
                if (!wasPressingToggleDrawBackground)
                {
                    wasPressingToggleDrawBackground = true;
                    drawBackground = !drawBackground;

                    ShowInfoMessage($"Draw background {(drawBackground ? "activated" : "deactivated")}.");
                }
            }
            else
            {
                wasPressingToggleDrawBackground = false;
            }

            if (state.IsPressed(Key.F2))
            {
                if (!wasPressingToggleDrawDownLayer)
                {
                    wasPressingToggleDrawDownLayer = true;
                    drawDownLayer = !drawDownLayer;

                    ShowInfoMessage($"Draw foreground down layer {(drawDownLayer ? "activated" : "deactivated")}.");
                }
            }
            else
            {
                wasPressingToggleDrawDownLayer = false;
            }

            if (state.IsPressed(Key.F3))
            {
                if (!wasPressingToggleDrawUpLayer)
                {
                    wasPressingToggleDrawUpLayer = true;
                    drawUpLayer = !drawUpLayer;

                    ShowInfoMessage($"Draw foreground up layer {(drawUpLayer ? "activated" : "deactivated")}.");
                }
            }
            else
            {
                wasPressingToggleDrawUpLayer = false;
            }

            if (state.IsPressed(Key.F4))
            {
                if (!wasPressingToggleDrawSprites)
                {
                    wasPressingToggleDrawSprites = true;
                    drawSprites = !drawSprites;

                    ShowInfoMessage($"Draw sprites {(drawSprites ? "activated" : "deactivated")}.");
                }
            }
            else
            {
                wasPressingToggleDrawSprites = false;
            }

            if (joystick != null)
            {
                try
                {
                    // Both devices update the same held bindings. The earlier
                    // keyboard poll still includes last frame's gamepad holds.
                    // ReadConfiguredGamepad returns the final combined state,
                    // including keyboard holds and unbound defaults.
                    keys = ReadConfiguredGamepad();
                }
                catch (Exception e)
                {
                    ControllerPollFailed(e);
                    Console.Flush();
                    keys = capturingSettings ? Keys.NONE : ConsoleButtonState;
                }
            }
        }
        else
        {
            frameStepKey = null;
            Console.ReleaseKeys();
            ResetConsoleInput();
        }

        return SettingsCaptureBlocksInput ? Keys.NONE : keys;
    }

    private void HandleScreenEffects()
    {
        FadingControl.DoFrame();

        if (FadingOST)
        {
            FadingOSTTick++;
            if (FadingOSTTick > FadingOSTFrames)
            {
                FadingOST = false;
                OnFadingOSTComplete?.Invoke();
            }
            else
            {
                FadingOSTLevel = (float) FadingOSTTick / FadingOSTFrames;
                if (FadeInOST)
                    FadingOSTLevel = 1 - FadingOSTLevel;

                soundChannels[3].Volume = FadingOSTInitialVolume * (1 - FadingOSTLevel) + FadingOSTVolume * FadingOSTLevel;
            }
        }

        if (SpawningBlackScreen)
        {
            SpawningBlackScreenFrameCounter++;
            bool x2Checkpoint = ShouldStartX2CheckpointReady();
            if (x2Checkpoint || SpawningBlackScreenFrameCounter >= SPAWNING_BLACK_SCREEN_FRAMES)
            {
                SpawningBlackScreen = false;
                OnSpawningBlackScreenComplete(x2Checkpoint);
            }
        }

        if (DyingEffectActive)
        {
            if (Player != null && !Player.DeadByAbiss)
            {
                if (DyingEffectFrameCounter % 32 == 0)
                    CreateXDieExplosionEffect(DyingEffectFrameCounter % 64 == 0 ? 0 : System.Math.PI / 8);
                else if (DyingEffectFrameCounter == 1)
                    CreateXDieExplosionEffect(System.Math.PI / 8);
            }

            DyingEffectFrameCounter++;
        }

        AdvanceX2HealthClock();
        AdvanceX3PickupClock();
        if (Freezing)
        {
            if (AcquiringX2HeartTank)
                AdvanceX2HeartEffects(restricted: true);

            // X1 $81:EAC6, X2 $01:E450 and X3 $01:E940 keep the submitted
            // pose on contact. The first suspended update clears its draw bit.
            if (FreezingFrameCounter == 1 && (OnFreezeComplete == FirstX1HeartTankTick ||
                OnFreezeComplete == FirstX2HeartTankTick || AcquiringX3HeartTank))
                foreach (var heart in aliveEntities.OfType<HeartTank>())
                    if (heart.NativeTiming && heart.Collected)
                        heart.Visible = false;

            // $01:D88B keeps the recovered item's slot during the area
            // hold. Its last submitted pose survives only the pickup tick.
            if (FreezingFrameCounter == 1 && UseOriginalObjectSlots && CurrentGame == XSharp.Engine.Content.OriginalGame.X3)
                foreach (var item in aliveEntities.OfType<Item>())
                    if (item.X3LaunchedRecovery && item.Collected)
                        item.Visible = false;

            if (FreezingFrames > 0 && FreezingFrameCounter >= FreezingFrames)
            {
                Freezing = false;
                OnFreezeComplete?.Invoke();
            }
            else
            {
                FreezingFrameCounter++;
            }
        }

        if (Freezing && (DispatchingX3HealthRecovery || AcquiringX3HeartTank))
            AdvanceX3RecoveryEffects(contact: false);

        // $01:E133 releases the door before the room and body see the
        // admission bit in the same visit. Waiting for post-think adds
        // another wave step. X3 $01:E23B likewise resumes $3C:CA25 in
        // the closing visit. Only the door's own freeze can release it.
        if (!Freezing && FreezingSprites && FreezingSpritesFrames == -1 && OnFreezeSpritesComplete == null &&
            CurrentGame is XSharp.Engine.Content.OriginalGame.X2 or XSharp.Engine.Content.OriginalGame.X3 &&
            Player is { CrossingBossDoor: true, Freezed: false } crossing && freezingSpriteExceptions.Contains(crossing))
            freezingSpriteExceptions.OfType<BossDoorSprite>().FirstOrDefault()?.FinishPanelBeforeActors();

        if (DelayedAction != null)
        {
            if (DelayedActionFrameCounter >= DelayedActionFrames)
            {
                DelayedAction?.Invoke();
                DelayedAction = null;
            }
            else
            {
                DelayedActionFrameCounter++;
            }
        }

        if (FreezingSprites)
        {
            if (FreezingSpritesFrames > 0 && FreezingSpritesFrameCounter >= FreezingSpritesFrames)
            {
                FreezingSprites = false;
                OnFreezeSpritesComplete?.Invoke();
                OnFreezeSpritesComplete = null;
            }
            else
            {
                FreezingSpritesFrameCounter++;
                // $80:D51D keeps the defeated X1 body active during the restricted pass.
                // Use the saved freeze owner. Do not run normal AI, physics or the effect clock.
                if (OnFreezeSpritesComplete?.Target is Boss { Alive: true, MarkedToRemove: false, UsesX1DefeatBody: true } owner &&
                    OnFreezeSpritesComplete == owner.Explode)
                {
                    // The lethal shot was submitted on contact. On the next
                    // visit $09/$01 waits for the small-effect pass to resume.
                    if (FreezingSpritesFrameCounter == 1 && owner.UseX1DefeatSequence)
                        foreach (var entity in aliveEntities)
                            if (entity is BusterLemon { PendingX1Impact: not null, State: LemonState.EXPLODING } shot)
                                shot.Visible = false;
                    owner.AdvanceX1DefeatBody(holding: true);
                }
            }
        }
    }

    // $80:D2A0..D2AA selects $D3D2 while a door holds $1F18.
    // The ordinary locks and splitters have positive status, including
    // fresh column reservations. Only negative records are dispatched.
    private static bool IsX1StreamedTrigger(Entity actor) =>
        actor.CameraEventSlotAddress is >= 0x1D08 and < 0x1E08 &&
        actor is CameraLockTrigger or ChangeDynamicPropertyTrigger or CheckpointTriggerOnce;

    internal bool HoldsX1DoorEvent(Entity actor) =>
        UseOriginalObjectSlots && CurrentGame == XSharp.Engine.Content.OriginalGame.X1 &&
        Player is { CrossingBossDoor: true } && IsX1StreamedTrigger(actor);

    internal void ReleaseX1DoorEvents()
    {
        // $81:E817 clears the hold before the ordinary $80:D3B1 pass.
        // A new splitter must sample the release side before X moves again.
        if (UseOriginalObjectSlots)
            foreach (var added in spawnedEntities)
            {
                if (!IsX1StreamedTrigger(added) || IsInterfaceEntity(added))
                    continue;
                CompleteEntitySpawn(added);
                spawnedEntities.Remove(added);
                if (added is ChangeDynamicPropertyTrigger { Alive: true, MarkedToRemove: false } line)
                    line.ObserveX1DoorRelease(objectTilesOnly: false);
            }
        foreach (var marker in Entities.OfType<CheckpointTriggerOnce>())
            if (marker.Alive && !marker.MarkedToRemove)
                marker.CheckAxis();
    }

    internal void CompleteGameplaySpawns()
    {
        // $00:98B7 runs small effects only. $00:98FF dispatches enemies
        // alongside the two stationary player visits, before descent.
        bool waitForX2Player = CurrentGame == XSharp.Engine.Content.OriginalGame.X2 &&
            CurrentStage is >= 1 and <= 8 && Player is { Alive: false, Dead: false, State: PlayerState.NONE };
        if (waitForX2Player && ReadyHUD is { Alive: true, AdmitsX2Enemies: true } ready)
        {
            waitForX2Player = false;
            if (ready.X2Opening is { Remaining: 0 })
            {
                Player.Origin = PlayerSpawnOrigin;
                Player.Direction = CheckpointFacesLeft ? Direction.LEFT : Direction.RIGHT;
            }
        }

        // OnSpawn may queue a child in a recycled slot below the current
        // cursor. Finish the current pass in slot order, then drain any
        // missed births. Menu layouts own their pending entries.
        bool processed;
        do
        {
            processed = false;
            foreach (var added in spawnedEntities)
            {
                // $00:DB34 leaves the ordinary $31 header untouched
                // until the first unrestricted effect pass.
                if (added is X3DashDust { MarkedToRemove: false } && UsesX3StageSlots &&
                    Freezing && DispatchingX3HealthRecovery)
                    continue;
                if (added is ChillPenguin { WaitingForDoor: true, MarkedToRemove: false })
                    continue;
                // $80:D329 does not dispatch a positive item while the first
                // panel owns the camera. The next door keeps its reservation.
                if (added is X1VerticalDoor { MarkedToRemove: false } && Player is { CrossingBossDoor: true })
                    continue;
                if (IsInterfaceEntity(added) || added.SpawnOnCameraColumn && AcquiringX1PlacedTank ||
                    HoldsX1DoorEvent(added))
                    continue;
                // A larger pool does not change the first enemy update.
                if (waitForX2Player && added.IsX2CameraEnemy)
                    continue;
                CompleteEntitySpawn(added);
                // A short X2 transfer has no READY pass to scan the arrival
                // band. The player must already be live for arena checks.
                // Reserve enemies in time for the first $00:98F6 visit.
                if (added == Player && Player.StartingX2Rematch)
                    foreach (var scanner in Entities.OfType<CameraEventSpawner>())
                        if (!IsInterfaceEntity(scanner)) scanner.RestartScan();
                spawnedEntities.Remove(added);
                processed = true;
            }
        }
        while (processed && spawnedEntities.Count != 0);
    }

    // Keep initial and mid-update activation identical, including render-layer and partition membership.
    private void CompleteEntitySpawn(Entity added)
    {
        aliveEntities.Add(added);
        if (!added.MarkedToRemove)
            added.NotifySpawn();

        if (added is Sprite sprite)
        {
            if (sprite is HUD hud)
            {
                int newLayer = hud.Layer;
                if (newLayer < 0 || newLayer >= huds.Length)
                    throw new IndexOutOfRangeException($"Invalid layer '{newLayer}'.");

                var layer = huds[newLayer];

                if (hud.priority >= 0)
                {
                    layer.Insert(hud.priority, hud);

                    for (int i = hud.priority + 1; i < layer.Count; i++)
                    {
                        var otherHUD = layer[i];
                        otherHUD.priority = i;
                    }
                }
                else
                {
                    hud.priority = layer.Count;
                    layer.Add(hud);
                }
            }
            else
            {
                // Keep HUDs on their own lists. A placement may pin a world
                // sprite independently of its class and the global actor setting.
                if (sprite is not XSharp.Engine.Entities.Player && CurrentLevelPackage is { } level)
                    sprite.ResolveSpawnLayer(level.ActorLayer);
                int newLayer = sprite.Layer;
                if (newLayer < 0 || newLayer >= sprites.Length)
                    throw new IndexOutOfRangeException($"Invalid layer '{newLayer}'.");

                InsertIntoSpriteLayer(sprites[newLayer], sprite);
            }
        }

        if (added.MarkedToRemove)
        {
            // Keep normal deferred removal: freeing the factory slot here could
            // reuse an index still held by the pending-spawn enumerator. The
            // registered render entry remains hidden until that cleanup runs.
            aliveEntities.Remove(added);
            if (added is Sprite cancelled)
                cancelled.Visible = false;
            return;
        }
        added.PostSpawn();
    }

    private bool IsPlayerWeapon(Entity entity)
    {
        return entity is Weapon weapon && weapon.Shooter == Player;
    }

    private Entity[] CameraParticipants() => aliveEntities.Where(e =>
        (e is ICameraUpdateObserver or IX2CameraSlotExpiry or ChangeDynamicPropertyTrigger or CameraLockTrigger { X1RegionIndex: not null }
            or CameraLockTrigger { UsesNativeEventSlot: true } or XSharp.Engine.Entities.Logical.X1ForegroundEdit ||
            e is BackgroundScrollTrigger && UsesX3CameraMarker(e)) &&
        CanUpdateGameplayEntity(e)).ToArray();

    private void RetireX1Splitters(Entity[] participants)
    {
        // X1 $80:D274..D294 runs the type-2 camera test after scrolling,
        // but before $80:9119 scans newly exposed columns. Only drain these
        // removals here. Other queued deaths keep their usual lifetime.
        foreach (var entity in participants)
            if (!HoldsX1DoorEvent(entity) &&
                (entity is ChangeDynamicPropertyTrigger splitter && splitter.TryRetireForCamera() ||
                 entity is CameraLockTrigger region && region.TryRetireForCamera()) && removedEntities.Remove(entity))
                RemoveEntity(entity);
    }

    private void CompleteX1TankCamera()
    {
        // $80:D285..D290 checks the camera/background gate separately
        // from the six held actor banks. Finish tracking before the scan.
        foreach (var background in aliveEntities.OfType<Entities.Logical.BackgroundFollow>())
            if (!background.MarkedToRemove && CanUpdateGameplayEntity(background))
                background.ApplyX1TankCamera();
        foreach (var scanner in CameraParticipants().OfType<CameraEventSpawner>())
            scanner.OnCameraUpdated();
    }

    internal void NotifyCameraUpdated()
    {
        if (CurrentGame == XSharp.Engine.Content.OriginalGame.X2)
            AdvanceX2WaterGate();
        if (CurrentGame == XSharp.Engine.Content.OriginalGame.X3)
            AdvanceX3WaterGate();
        // A stable snapshot permits observers to allocate the following update's actors.
        var participants = CameraParticipants();
        if (CurrentGame == XSharp.Engine.Content.OriginalGame.X1)
        {
            RetireX1Splitters(participants);
            // $80:D39B dispatches edits before the entering-column scan.
            // A finishing edit can free a slot for that very scan.
            foreach (var edit in participants.OfType<XSharp.Engine.Entities.Logical.X1ForegroundEdit>()
                .OrderBy(edit => edit.CameraEventSlotAddress))
            {
                edit.Dispatch();
                if (edit.MarkedToRemove && removedEntities.Remove(edit))
                    RemoveEntity(edit);
            }
        }
        else if (UseOriginalObjectSlots && CurrentGame is
            XSharp.Engine.Content.OriginalGame.X2 or XSharp.Engine.Content.OriginalGame.X3)
        {
            // $00:CF2F releases finished small effects before $00:DC50.
            // The camera may immediately reuse their records, including +$0C.
            if (CurrentGame == XSharp.Engine.Content.OriginalGame.X2 && !FreezingSprites)
                foreach (var effect in participants)
                    if (effect is IX2CameraSlotExpiry { ExpiresOnNextVisit: true })
                        effect.Kill();

            // X2 $01:FD29 and $02:EB99 run before $00:DC59. In X3, $03:DDF3
            // runs before $00:DE3A. Both use the new scroll and can release
            // a slot that the entering band immediately claims again.
            foreach (var entity in participants)
                if ((entity is ChangeDynamicPropertyTrigger { UsesX2EventSlot: true } line && line.TryRetireForCamera() ||
                     entity is CameraLockTrigger { UsesNativeEventSlot: true } region && region.TryRetireForCamera() ||
                     TryRetireX3CameraMarker(entity)) &&
                    removedEntities.Remove(entity))
                    RemoveEntity(entity);
        }
        foreach (var entity in participants)
            if (entity is ICameraUpdateObserver observer)
                observer.OnCameraUpdated();
    }

    private bool HasLateWeaponPass() => aliveEntities.Any(e =>
        e is Weapon { DelaysWeaponPassUntilAfterItems: true, Alive: true, MarkedToRemove: false } && IsPlayerWeapon(e));

    /// <summary>Controller phase shared by normal and sprite-frozen updates; independent of rendering/audio.</summary>
    internal void AdvanceEntityControllers(bool spritesFrozen)
    {
        // X1 $82:80B4 and X3 room actors read the preceding foreground.
        // If neither rendering nor effects sampled it, a finished impact
        // could otherwise displace the next room for the entire encounter.
        if (effectScrollPending && CurrentGame is
            XSharp.Engine.Content.OriginalGame.X1 or XSharp.Engine.Content.OriginalGame.X3)
            RefreshEntityCameraShake();

        earlyPostThinkEntities.Clear();
        bool initialFreeze = FreezingSprites;
        bool x3 = Player != null && PlayerProfile.SourceGame == XSharp.Engine.Content.OriginalGame.X3;
        if (!x3RecoveryReleased)
            x3LateWeaponPass = x3 && HasLateWeaponPass();
        bool lateChain = false;
        SnesObjectPoolController chainPool = null;
        // Leave space for the X3 item and type-2 passes between explicit
        // controller priorities. Equal priorities retain their stable order.
        long Priority(Entity entity)
        {
            int priority = entity.ControllerPriority;
            if (lateChain)
            {
                // $00:CEF1 runs $10D8 and $0B48 in address order after
                // enemy records (100..123), before small effects (200..239).
                if (IsPlayerWeapon(entity))
                    return 19L * 125 + (chainPool != null && chainPool.Pool.TryGetOwnedSlot(entity.Index, out var slot)
                        ? (slot.Address - 0x10D8) / 64 : 9);
                if (entity is X2StrikeChainSegment segment)
                    return 19L * 126 + (segment.NativeSlot.Address == 0 ? 12 : (segment.NativeSlot.Address - 0x0B48) / 32);
            }
            if (priority != 0) return 19L * priority;
            // X2 00:D05E and X3 00:DB5D visit the 16 type-2 slots after ordinary actors.
            // A reused low slot must run before a surviving higher slot,
            // even with a player profile from another game.
            if (entity.CameraEventSlotAddress is >= 0x1D18 and < 0x1E18)
            {
                // $00:CF46 follows both the late pass and $00:D008 in X2.
                long pass = CurrentGame == XSharp.Engine.Content.OriginalGame.X2 ? 19L * 250 : 3;
                return pass + ((entity.CameraEventSlotAddress - 0x1D18) >> 4);
            }
            if (!x3) return 0;
            // $00:D9BE..D9C8 scans $1518 between the earlier enemy
            // projectiles and the ordinary body pass, in slot order.
            if (entity is (SmallHealthRecover or BigHealthRecover) && UsesX3StageSlots &&
                entity.CameraEventSlotAddress is >= 0x1518 and < 0x1818)
                return -16 + (entity.CameraEventSlotAddress - 0x1518) / 48;
            if (entity is SmallHealthRecover or BigHealthRecover or HeartTank) return 1;
            return x3LateWeaponPass && IsPlayerWeapon(entity) ? 2 : 0;
        }
        IEnumerable<Entity> OrderedActors(IEnumerable<Entity> source)
        {
            var ordered = source.OrderBy(Priority);
            if (!UsesX3StageSlots) return ordered;
            var batch = ordered.ToArray();
            SnesObjectPoolController.OrderX3Bodies(batch);
            return batch;
        }
        // A player-owned sequence may freeze or restore dispatchers during this
        // update. Apply that transition before later weapon/actor controllers.
        bool CanUpdate(Entity entity) => !(FreezingSprites != initialFreeze ? FreezingSprites : spritesFrozen) || entity is not Sprite || freezingSpriteExceptions.Contains(entity);
        // X3 runs the player before either shot pool. Ordinary drills move before
        // receivers check them, even when a receiver owns an earlier entity slot.
        bool playerFirst = DispatchPlayerBeforeActors;
        if (!playerFirst || !CanUpdate(Player))
        {
            // $00:CE9F precedes $00:CEE4. When X has missed his pass,
            // a boss releasing the freeze later in this visit must not let
            // PostThink integrate the last prepared displacement again.
            if (playerFirst)
                HoldPlayerForCurrentUpdate();
            foreach (var entity in OrderedActors(aliveEntities))
                if (CanUpdateGameplayEntity(entity) && entity != Camera && !entity.UpdateAfterCamera && CanUpdate(entity))
                    entity.DoFrame();
            InitializeLateSpawns(CanUpdate);
            return;
        }

        // Admit new shots before the $10D8 dispatcher. The late X3 pool still runs after items.
        var playerObservers = aliveEntities.Where(CanUpdateGameplayEntity).OfType<IPlayerUpdateObserver>().ToArray();
        if (CanUpdateGameplayEntity(Player))
        {
            // X2 $00:CE73 saves the pilot position before $00:CE92 moves
            // the vehicle. Camera limits need that delta even if the
            // vehicle entered the entity list before the bounds controller.
            bool trackVehicle = CurrentGame == XSharp.Engine.Content.OriginalGame.X2 &&
                Player.MountedVehicle is IPlayerUpdateObserver;
            if (trackVehicle)
                foreach (var observer in playerObservers)
                    if (observer is NativeCameraBoundsController) observer.BeforePlayerUpdate(Player);
            foreach (var observer in playerObservers)
                if (!trackVehicle || observer is not NativeCameraBoundsController) observer.BeforePlayerUpdate(Player);
        }
        if (CanUpdateGameplayEntity(Player)) Player.DoFrame();
        bool earlyMotion = UpdatePlayerPhysicsBeforeActors && CanUpdateGameplayEntity(Player);
        if (earlyMotion)
        {
            // External velocity is consumed and cleared in PostThink. A later push
            // would miss entry and carry over after leaving or disabling the field.
            foreach (var entity in aliveEntities)
                if (entity.UpdateBeforePlayerMotion && CanUpdateGameplayEntity(entity) && CanUpdate(entity))
                    entity.DoFrame();
            Player.PostThink();
            earlyPostThinkEntities.Add(Player);
            if (pendingMotionEffects != null) FinishPlayerMotion(Player);
            foreach (var observer in playerObservers)
                observer.AfterPlayerMotion(Player);
        }
        foreach (var shot in spawnedEntities.Where(entity => CanUpdateGameplayEntity(entity) && IsPlayerWeapon(entity) && !entity.UpdateAfterCamera && CanUpdate(entity)).ToArray())
        {
            spawnedEntities.Remove(shot);
            CompleteEntitySpawn(shot);
            shot.PreThink();
        }
        // X2 $01:9855 and $01:A6DB set $1F35 at hook initialization.
        // Admission above includes the new tip on the firing update.
        lateChain = PlayerProfile.SourceGame == XSharp.Engine.Content.OriginalGame.X2 &&
            aliveEntities.Any(entity => entity is X2StrikeChainWeapon { Alive: true, MarkedToRemove: false } &&
                IsPlayerWeapon(entity));
        if (lateChain && UseOriginalObjectSlots)
            chainPool = SnesObjectPoolController.FindX2PlayerWeapons(this);
        foreach (var entity in aliveEntities)
            if (!x3LateWeaponPass && !lateChain && CanUpdateGameplayEntity(entity) && IsPlayerWeapon(entity) && !entity.UpdateAfterCamera && CanUpdate(entity))
            {
                entity.DoFrame();
                if (UpdatePlayerPhysicsBeforeActors)
                {
                    entity.PostThink();
                    earlyPostThinkEntities.Add(entity);
                }
            }
        var remaining = earlyMotion ? aliveEntities.Where(entity => !entity.UpdateBeforePlayerMotion) : aliveEntities;
        DispatchRemainingActors(OrderedActors(remaining), initialFreeze, spritesFrozen, lateChain);
    }

    /// <summary>Optional content phase after the camera has consumed completed actor motion.</summary>
    internal void AdvanceAfterCameraControllers(bool spritesFrozen)
    {
        effectScrollPending = true;
        if (pendingMusic is { Command: PenguinEntryCue } entry)
            entry.ResumeSmallEffects = true;
        RunAfterCameraControllers(spritesFrozen, resumeSmallEffects: false);
    }

    private void RunAfterCameraControllers(bool spritesFrozen, bool resumeSmallEffects)
    {
        bool CanUpdate(Entity entity) => !spritesFrozen || entity is not Sprite || freezingSpriteExceptions.Contains(entity);
        foreach (var entity in aliveEntities.OrderBy(entity => entity.ControllerPriority))
        {
            if (!CanUpdateGameplayEntity(entity) || entity == Player || entity == Camera || !InAfterCameraPass(entity, resumeSmallEffects))
                continue;
            if (spritesFrozen && entity is IX1SmallPoolEffect && !CanUpdate(entity))
                CheckHeldX1EffectVisibility(entity);
            else if (entity.UpdateAfterCamera && CanUpdate(entity))
                entity.DoFrame();
        }
        InitializeLateSpawns(entity => InAfterCameraPass(entity, resumeSmallEffects) && CanUpdate(entity), afterCamera: true);
    }

    private bool InAfterCameraPass(Entity entity, bool resumeSmallEffects) =>
        resumeSmallEffects ? entity is IX1SmallPoolEffect :
        pendingMusic is not { ResumeSmallEffects: true } || entity is not IX1SmallPoolEffect;

    private void FinishAfterCameraControllers(bool resumeSmallEffects)
    {
        foreach (var entity in aliveEntities.Where(entity => !IsInterfaceEntity(entity) && entity.UpdateAfterCamera &&
                     entity != Camera && entity is not HUD).ToArray())
        {
            if (!InAfterCameraPass(entity, resumeSmallEffects))
                continue;
            if (CrystalHunterAllowsUpdate(entity) && (!FreezingSprites || entity is not Sprite sprite || freezingSpriteExceptions.Contains(sprite)))
                CompleteEntityPostThink(entity);
        }
    }

    private void InitializeLateSpawns(Func<Entity, bool> canUpdate, bool afterCamera = false)
    {
        // Only explicit companions join this snapshot. Never recurse into their spawns.
        var pending = spawnedEntities.Where(entity => !IsInterfaceEntity(entity) && entity.InitializeInCurrentUpdate && entity.UpdateAfterCamera == afterCamera &&
            !entity.MarkedToRemove && canUpdate(entity)).ToArray();
        if (afterCamera && UseOriginalObjectSlots && pending.Length > 1)
            X3WeaponFragment.OrderNativeSpawns(pending);
        foreach (var entity in pending)
        {
            if (!spawnedEntities.Remove(entity))
                continue;
            CompleteEntitySpawn(entity);
            if (entity.MarkedToRemove)
                continue;
            entity.PreThink();
            if (entity.MarkedToRemove || entity is not ILinkedSpawn group)
                continue;
            foreach (var part in group.SpawnCompanions)
            {
                if (part == null || part.MarkedToRemove || part.UpdateAfterCamera != afterCamera ||
                    IsInterfaceEntity(part) || !canUpdate(part) || !spawnedEntities.Remove(part))
                    continue;
                CompleteEntitySpawn(part);
                if (!part.MarkedToRemove)
                    part.PreThink();
            }
        }
    }

    protected virtual bool OnFrame()
    {
        BeginEntityUpdateFrame();
        demoFramePending = false;
        // Hardware discovery must continue while paused, at movie EOF, or with the console open.
        UpdateControllerConnections(Environment.TickCount64);
        AdvanceConsole();
        bool nextFrame = !frameAdvance;
        if (Console.CapturesInput) frameStepKey = null;
        Keys keys = Console.CapturesInput ? Keys.NONE : ReadFrameInput(out nextFrame);
        bool consoleStepping = consoleStep;
        if (consoleStep)
        {
            nextFrame = true;
            consoleStep = false;
        }
        if (!consoleStepping && (consoleSkipSimulation || EffectiveConsoleTimeScale == 0 || Console.CapturesInput && Console.Variables["con_pause"].Bool))
            return false;

        if (!nextFrame)
            return false;

        if (Demo.Mode == DemoMode.Playback)
            ReplayConsoleCommands();
        else if (!Console.CapturesInput)
            keys |= ConsoleButtonState;

        // Host frame-advance pauses consume no movie rows. EOF holds the simulation until explicitly stopped.
        if (!Demo.TryResolveInput(keys, out keys))
            return false;
        consolePressedButtons = Keys.NONE;
        lastDemoInput = keys;
        demoFramePending = Demo.Active;
        recording = Demo.Mode == DemoMode.Recording;
        playbacking = Demo.Mode is DemoMode.Playback or DemoMode.Completed;
        // Consume the video input and report it, but leave mapped player
        // input, simulation time and all controllers on the prior task.
        if (Demo.TaskHeld)
            return false;
        if (IntroPasswordScreen != null)
        {
            AdvanceIntroPassword(keys);
            return false;
        }
        if (RematchMenu is { } menu)
        {
            AdvanceX2RematchMenu(menu, keys);
            return false;
        }
        // NMI reads the controller during transfers. The mapped key history,
        // gameplay clock and RNG only advance at the next full stage update.
        if (PendingX1MainTask || pendingMusic != null || missedDispatches != 0)
            return AdvanceX1Transfer();
        // A new X1 task scan precedes READY and gameplay admission.
        Demo.AdvanceX1TaskClock();
        AdvanceNativePauseMusic();
        if (Demo.AdvanceX3PauseReturn(Player, keys))
            return false;

        // READY holds ordinary controllers. Small effects already run.
        if (Demo.Opening is { } opening)
        {
            highwayLight?.AdvanceOpening(opening);
            AdvanceX1OpeningPalettes(opening.Remaining);
            return false;
        }
        if (Demo.X2Opening is { } second)
        {
            AdvanceX2OpeningEffects(second.Remaining);
            return false;
        }
        if (Demo.X3Opening is { } third)
        {
            if (third.StartsTask) Player.AdvanceImportedX3Task(teleport: false);
            if (third.CameraFillStep > 0) ScanX3OpeningPalettes(third.CameraFillStep);
            if (third.DispatchEffects) AdvanceX3OpeningEffects();
            return false;
        }
        if (Demo.ImportingReady && Demo.ReadyRemaining is -1 or -2)
        {
            if (Demo.ImportingX3Ready)
            {
                Player.AdvanceImportedX3Task(teleport: true);
                AdvanceX3OpeningEffects();
            }
            else if (Demo.ImportingX2Ready) AdvanceX2OpeningClock();
            else
            {
                Player.AdvanceImportedTeleportClock();
                AdvanceX1OpeningPalettes(Demo.ReadyRemaining);
            }
        }
        if (Demo.ReadyRemaining == -1 && Demo.ImportingReady)
        {
            RNG.NextValue();
            if (Demo.ImportingX1Ready) RNG.NextValue();
            Player.BeginImportedTeleport();
            if (Demo.ImportingX2Ready)
            {
                Player.AdvanceImportedX2SpawnInput(keys, initializing: true);
                AdvanceX2OpeningEffects(Demo.ReadyRemaining);
            }
            highwayLight?.Control.Advance(Camera.Left.Floor());
            Player.Velocity = Vector.NULL_VECTOR;
            return false;
        }
        if (Demo.ReadyRemaining == -2 && Demo.ImportingReady)
        {
            RNG.NextValue();
            Player.Velocity = Player.Physics.TeleportSpeed * Vector.DOWN_VECTOR;
            if (Demo.ImportingX1Ready) Player.AdvanceImportedX1SpawnCharge(keys);
            if (Demo.ImportingX2Ready)
            {
                Player.AdvanceImportedX2SpawnInput(keys, initializing: false);
                AdvanceX2OpeningEffects(Demo.ReadyRemaining);
                AdvanceX2OpeningScenery();
            }
            return false;
        }

        if (AdvancePausedLayouts(keys))
            return false;

        // $00:E52E samples the edge before the rematch. $00:9F3E tests
        // admission after the actor pass, including its final camera work.
        bool rematch = keys.HasFlag(Keys.START) && DefersX2RematchPause;
        var startPlayer = rematch && Player is { } candidate && !candidate.Keys.HasFlag(Keys.START)
            ? candidate : null;
        if (!rematch && TryOpenNativePauseFromInput(keys))
        {
            AdvanceHUDLayouts(keys);
            return false;
        }

        AdvanceHUDLayouts(keys);
        if (Stage.Gameplay is { Active: false } or { UpdatesEnabled: false }) return false;
        if (Stage.Gameplay is { ReceivesInput: false }) keys = Keys.NONE;
        // Intentional charged Crystal Hunter timing precedes the native gameplay
        // RNG and dispatch. Video/input/menu clocks keep running on skipped updates.
        if (!Freezing && !FreezingSprites && Player?.Freezed != true && !AdmitCrystalHunterGameplay()) return false;
        if (Player?.X1VictoryActive != true && !HoldX2GameplayDraw)
            RNG.NextValue();

        if (Player != null)
        {
            lastPlayerOrigin = Player.Origin;
            lastPlayerVelocity = Player.Velocity;
        }
        else
        {
            lastPlayerOrigin = Vector.NULL_VECTOR;
            lastPlayerVelocity = Vector.NULL_VECTOR;
        }

        lastCameraLeftTop = Camera != null ? Camera.LeftTop : Vector.NULL_VECTOR;

        FrameCounter++;
        frameBrightnessLimit = 15;

        if (!Editing)
        {
            levelOutputSystem?.Bind();
            levelOutputSystem?.Drain();
        }

        if (Editing)
        {
            var origin = Camera.Origin;

            if (keys.HasLeft())
            {
                origin += 4 * Vector.LEFT_VECTOR;
            }
            else if (keys.HasRight())
            {
                origin += 4 * Vector.RIGHT_VECTOR;
            }

            if (keys.HasUp())
            {
                origin += 4 * Vector.UP_VECTOR;
            }
            else if (keys.HasDown())
            {
                origin += 4 * Vector.DOWN_VECTOR;
            }

            if (origin != Camera.Origin)
                Camera.SetOrigin(origin, false);

            return false;
        }

        HandleScreenEffects();
        if (PostStageMenuActive)
            return false;
        if (CurrentGame == XSharp.Engine.Content.OriginalGame.X2 && Player is { Dying: true })
            AdvanceX2DeathClock();

        if (!loadingLevel)
        {
            CompleteGameplaySpawns();

            Player?.PushKeys(keys);
            if (Freezing || x3RecoveryReleased)
                Player?.AdvanceX3PickupCommand();
            AdmitRoomTimeEffect();

            if (Freezing)
            {
                // X1 Rev 1 $80:D26F tests $1F19 separately from the six
                // actor holds. Only the interior tank updates return here.
                // Contact and release already run the normal camera pass.
                if (!paused && AcquiringX1PlacedTank && CurrentGame == XSharp.Engine.Content.OriginalGame.X1 && Camera != null)
                {
                    headImpactShake.Advance();
                    pillarShake.Advance();
                    Camera.PostThink();
                    CompleteX1TankCamera();
                }
                else if (AcquiringX2HeartTank || AcquiringX2Health)
                {
                    AdvanceOpeningPalettes();
                    Player?.ChargingEffect?.AdvanceX2RestrictedPass();
                }
                else if (AcquiringX3HeartTank || DispatchingX3HealthRecovery)
                    Player?.ChargingEffect?.AdvanceX3RestrictedPass();
                return false;
            }

            if (!paused && (Player == null || !Player.Freezed))
            {
                headImpactShake.Advance();
                pillarShake.Advance();
            }

            if (paused || Player != null && Player.Freezed && (!FreezingSprites || freezingSpriteExceptions.Contains(Player)))
            {
                if (!holdPlayerForCurrentUpdate) Player?.PreThink();
                Camera?.PreThink();

                if (!holdPlayerForCurrentUpdate) Player?.DoFrame();
            }
            else
            {
                if (FreezingSprites)
                {
                    foreach (var entity in aliveEntities)
                    {
                        if (entity is not Sprite sprite || freezingSpriteExceptions.Contains(sprite))
                        {
                            if (CanUpdateGameplayEntity(entity) && entity != Camera)
                                entity.PreThink();
                        }
                    }

                    if (!holdPlayerForCurrentUpdate) Player?.PreThink();
                    Camera?.PreThink();

                    AdvanceEntityControllers(spritesFrozen: true);
                }
                else
                {
                    foreach (var entity in aliveEntities)
                    {
                        if (CanUpdateGameplayEntity(entity) && entity != Camera)
                            entity.PreThink();
                    }

                    if (!holdPlayerForCurrentUpdate) Player?.PreThink();
                    Camera?.PreThink();

                    AdvanceEntityControllers(spritesFrozen: false);
                }
            }
        }
        bool completed = FinishGameplayUpdate();
        if (completed && startPlayer != null && startPlayer == Player && InX2RematchRoom &&
            keys.HasFlag(Keys.START) && !loadingLevel && !Freezing && !paused && startPlayer.CanEnterNativePauseMenu)
            PauseGame();
        return completed;
    }

    private bool FinishGameplayUpdate()
    {
        if (pendingMusic != null)
            return false;
        if (!loadingLevel)
        {
            World?.OnFrame();
            if (!IsRecoveryPassHeld(Camera) && CrystalHunterAllowsUpdate(Camera)) Camera?.DoFrame();

            if (removedEntities.Count > 0)
            {
                // Kill has already released contacts and the native slot.
                // Keep any submitted image at its original draw priority.
                List<Entity> pendingDraws = null;
                foreach (var removed in removedEntities)
                    if (removed is Sprite { RetainSubmittedImage: true })
                        (pendingDraws ??= []).Add(removed);
                    else
                        RemoveEntity(removed);

                removedEntities.Clear();
                if (pendingDraws != null)
                    foreach (var pending in pendingDraws)
                        removedEntities.Add(pending);
            }
        }

        //Scene audio commands/owner retirement may change during actor updates.
        //Refresh presentation gain without advancing either audio clock twice.
        ApplyNativePauseMusicGain();
        AdvanceBusterChargeSound();
        // A transfer can replace the entire entity collection. Finish all
        // controllers and removals on the old map before switching packages.
        if (pendingTransport != null)
        {
            var transport = pendingTransport;
            pendingTransport = null;
            transport.Complete();
        }
        else if (changeLevel)
        {
            changeLevel = false;
            LoadLevel(levelToChange);
        }

        if (gameOver)
        {

        }

        return true;
    }

    public Vector GetDrawScale()
    {
        if (renderingMenuLayout != null)
        {
            var canvas = renderingMenuLayout.Canvas;
            return ((float)StageSize.X / canvas.Width, (float)StageSize.Y / canvas.Height);
        }
        var scaleX = StageSize.X / Camera.Width;
        var scaleY = StageSize.Y / Camera.Height;
        return (scaleX, scaleY);
    }

    public Vector GetCameraScale()
    {
        var scaleX = Camera.Width / SCREEN_WIDTH;
        var scaleY = Camera.Height / SCREEN_HEIGHT;
        return (scaleX, scaleY);
    }

    public Vector2 WorldVectorToScreen(Vector v, bool transform = true)
    {
        if (renderingMenuLayout != null)
        {
            if (!transform) return v.ToVector2();
            var point = renderingMenuLayout.ToScreen((float)v.X, (float)v.Y, 0, 0);
            return new(point.Left, point.Top);
        }
        var drawScale = transform ? GetDrawScale() : (1, 1);
        return ((v.RoundToFloor() - RenderCameraLeftTop.RoundToFloor()) * drawScale + (transform ? DrawBox.LeftTop : (0, 0))).ToVector2();
    }

    public Vector2 WorldVectorToScreen(FixedSingle x, FixedSingle y)
    {
        return WorldVectorToScreen(new Vector(x, y));
    }

    public Vector ScreenPointToVector(int x, int y)
    {
        return ScreenPointToVector(new Point(x, y));
    }

    public Vector ScreenPointToVector(Point p)
    {
        var drawScale = GetDrawScale();
        return (new Vector(p.X, p.Y) - DrawBox.LeftTop) / drawScale + Camera.LeftTop;
    }

    public Vector ScreenVector2ToWorld(Vector2 v)
    {
        var drawScale = GetDrawScale();
        return (new Vector(v.X, v.Y) - DrawBox.LeftTop) / drawScale + Camera.LeftTop;
    }

    public RectangleF WorldBoxToScreen(Box box, bool transform = true)
    {
        if (renderingMenuLayout != null && !transform) return box.ToRectangleF();
        if (renderingMenuLayout != null)
            return renderingMenuLayout.ToScreen((float)box.LeftTop.X, (float)box.LeftTop.Y, (float)box.Width, (float)box.Height);
        var drawScale = transform ? GetDrawScale() : (1, 1);
        return ((box.LeftTopOrigin().RoundOriginToFloor() - RenderCameraLeftTop.RoundToFloor()) * drawScale + (transform ? DrawBox.LeftTop : (0, 0))).ToRectangleF();
    }

    public IReadOnlyList<Sprite> GetSprites(int layer)
    {
        if (layer < 0 || layer >= sprites.Length)
            throw new IndexOutOfRangeException($"Invalid layer '{layer}'.");

        return sprites[layer];
    }

    public IReadOnlyList<HUD> GetHUDs(int layer)
    {
        if (layer < 0 || layer >= huds.Length)
            throw new IndexOutOfRangeException($"Invalid layer '{layer}'.");

        return huds[layer];
    }

    public void TogglePauseGame()
    {
        if (paused)
            ContinueGame();
        else
            PauseGame();
    }

    internal bool DefersX2RematchPause => InX2RematchRoom &&
        PauseMenu?.SourceGame == XSharp.Engine.Content.OriginalGame.X2;

    public void PauseGame()
    {
        if (!paused)
        {
            ReleaseX2StagePresentation();
            // Native pause discards effect voices (including sustained charge),
            // rather than suspending them. Only the stage music keeps its cursor.
            StopNativeEffectVoices();
            showSubTanks = false;
            ResetPauseSettings();
            OpenNativePauseMenu();
        }
        paused = true;
    }

    public void ContinueGame()
    {
        if (SubTankTransferActive)
            return;
        if (paused && PauseMenu?.SourceGame != null && nativePauseClock != null)
        {
            if (nativePauseClock.AcceptsMenuInput)
            {
                nativePauseClock.Close();
                nativePauseMusic.Resume();
            }
            return;
        }
        paused = false;
    }

    public void NextLevel()
    {
        changeLevel = true;
        levelToChange = (ushort) (CurrentStage + 1);
    }

    internal void OnGameOver()
    {
        gameOver = true;
    }

    /// <summary>Lets an application select its starting ROM/stage before any simulation tick runs.</summary>
    protected virtual void LoadInitialLevel()
    {
        if (GameManager != null)
            LoadLevel(GameManager.InitialLevel, GameManager.InitialCheckpoint);
        else if (Environment.GetEnvironmentVariable("XSHARP_LEVEL_PACKAGE") is { Length: > 0 } package)
            LoadLevelPackage(package);
        else
            throw new InvalidOperationException("Configure a game manager or XSHARP_LEVEL_PACKAGE with an imported level asset.");
    }

    internal Vector PlayerSpawnOrigin => romLoaded ? mmx.CharacterPos :
        CurrentCheckpoint?.CharacterPos ?? customLevel?.Spawn ?? new Vector(SCREEN_WIDTH * 0.5f, 0);

    private bool CheckpointFacesLeft => romLoaded ? mmx.CheckpointFacesLeft : CurrentCheckpoint?.FacesLeft == true;

    private void EnsurePlayerLifeMeter()
    {
        if (HP is { Alive: false, Spawning: false } meter)
            meter.Spawn();
    }

    public void SpawnPlayer()
    {
        var spawnPos = PlayerSpawnOrigin;
        Camera.LeftTop = romLoaded ? mmx.CameraPos :
            CurrentCheckpoint?.CameraPos ?? customLevel?.Camera ?? new Vector(SCREEN_WIDTH * 0.5f, 0);

        // All three native games use checkpoint telDwn to pass through overhead terrain.
        // X2 $08:A60A/$08:C31D and X3 $04:9216/$04:B58A test the +64 countdown.
        SpawnX(spawnPos, romLoaded && CurrentGame is XSharp.Engine.Content.OriginalGame.X1
            or XSharp.Engine.Content.OriginalGame.X2 or XSharp.Engine.Content.OriginalGame.X3
            ? mmx.TeleportCollisionDelay : CurrentCheckpoint?.TeleportCollisionDelay ?? (byte) 0);
        GameManager?.OnPlayerSpawned(this);
        CurrentLevelDefinition?.OnPlayerSpawned(this);
        ApplyPlayerConsoleSettings();
        DispatchLevelScriptEvent("OnPlayerSpawned");
        EnsurePlayerLifeMeter();
        SpawnWeaponEnergyHUD();

        Camera.FocusOn = Player;
        if (romLoaded)
            CurrentCheckpoint = checkpoints.Count > 0 ? checkpoints[mmx.Point] : null;
    }

    public Games.GameManager GameManager
    {
        get; private set;
    }
    public LevelPackage CurrentLevelPackage
    {
        get; private set;
    }

    /// <summary>Resolves a source tilemap ID through the loaded atlas offset, including an
    /// optional reserved transparent map. This is a prepared-data lookup without asset IO.</summary>
    public Map ResolveLevelMap(string tilemap, int mapId, bool background = false)
    {
        if (customLevel != null)
            return customLevel.ResolveMap(this, tilemap, mapId, background);
        if (mapId < 0)
            throw new ArgumentOutOfRangeException(nameof(mapId));
        return (background ? (Layout) World.BackgroundLayout : World.ForegroundLayout).GetMapByID(mapId)
            ?? throw new ArgumentOutOfRangeException(nameof(mapId));
    }
    public LevelResourceState CurrentResourceState
    {
        get; private set;
    }
    public ushort CurrentStage
    {
        get; private set;
    }
    public Levels.LevelDefinition CurrentLevelDefinition
    {
        get; private set;
    }
    private bool levelLogicLoaded;
    private void UnloadLevelLogic()
    {
        if (!levelLogicLoaded)
            return;
        levelLogicLoaded = false;
        CurrentLevelDefinition?.OnUnloaded(this);
    }
    public XSharp.Engine.Content.OriginalGame CurrentGame => customLevel?.Game ?? (XSharp.Engine.Content.OriginalGame) (mmx?.Type ?? 0);

    private JsonLevelLoader customLevel;
    private string customLevelPath;
    private ushort customCheckpoint;

    internal void RestoreInventoryPalette(LevelPaletteSnapshot snapshot) =>
        customLevel?.RestoreInventoryPalette(this, snapshot);

    private void SetPackageResources(LevelResourceState state) => ApplyPackageResources(state, null);

    private void ApplyPackageResources(LevelResourceState state, DynamicProperty? request)
    {
        // A native selector is a copy command, including when another event requests the same group.
        if (state == CurrentResourceState && !(request == DynamicProperty.PALETTE && customLevel.NativePaletteWrites))
            return;
        customLevel.SelectGraphics(this, state, request);
        CurrentResourceState = state;
    }

    public void LoadLevelPackage(string path, ushort checkpoint = 0)
    {
        LoadLevel(Levels.LevelDefinition.FromFile(path), checkpoint);
    }

    public void LoadLevel(Levels.LevelDefinition definition, ushort checkpoint = 0) =>
        LoadDefinedLevel(definition, checkpoint, null);

    private void LoadDefinedLevel(Levels.LevelDefinition definition, ushort checkpoint, ushort? restoredStage)
    {
        ArgumentNullException.ThrowIfNull(definition);
        using var input = definition.OpenPackage();
        var package = LevelPackage.Read(input).ForStageVariant(definition.Variant, X3StoryProgress, restoredStage);
        LoadPreparedPackage(definition, checkpoint, package, PrepareLevelPackage(package, checkpoint));
    }

    private static (JsonLevelLoader Loader, LevelResourceState Resources) PrepareLevelPackage(LevelPackage package, ushort checkpoint)
    {
        var loader = new JsonLevelLoader(package);
        loader.ValidateCheckpoint(checkpoint);
        var resources = loader.ResourcesFor(checkpoint);
        return (new JsonLevelLoader(package.ForResources(resources), package), resources);
    }

    private void LoadPreparedPackage(Levels.LevelDefinition definition, ushort checkpoint, LevelPackage package,
        (JsonLevelLoader Loader, LevelResourceState Resources) preparation, Games.VileReturnRoute? origin = null)
    {
        using var gameplayScope = BeginGameplayLoad();
        var (prepared, initialResources) = preparation;
        UnloadLevelLogic();
        // The selector can replace a stage during its exit or death fade.
        // A pending teleport completion would reload the new map at point
        // zero while its startup screen is still black. Cancel only after
        // validation, so a rejected selection leaves the current exit intact.
        FadingControl.Reset();
        FadingOST = false;
        FadingOSTLevel = 0;
        FadingOSTTick = FadingOSTFrames = 0;
        OnFadingOSTComplete = null;
        DyingEffectActive = false;
        DyingEffectFrameCounter = 0;
        if (GameManager != null)
            GameManager.Context.VileOrigin = origin;
        CurrentLevelDefinition = definition;
        CurrentLevelPackage = package;
        CurrentResourceState = initialResources;
        if (!explicitPlayerPhysics)
        {
            playerPhysics = package.Game switch
            {
                XSharp.Engine.Content.OriginalGame.X2 => PlayerPhysicsProfile.MegaManX2,
                XSharp.Engine.Content.OriginalGame.X3 => PlayerPhysicsProfile.MegaManX3,
                _ => PlayerPhysicsProfile.MegaManX
            };
            // Resolve an implicit startup default only once. Loading another
            // map must not replace independently chosen player physics.
            explicitPlayerPhysics = true;
        }
        customLevel = prepared;
        customLevelPath = definition.FilePath;
        romLoaded = false;
        DisposeResource(mmx);
        mmx = null;
        ROMPath = null;
        LoadLevel(prepared.Stage, checkpoint);
    }

    public void ReloadLevel()
    {
        if (customLevel != null)
            LoadLevel(CurrentStage, CurrentCheckpoint?.Point ?? customCheckpoint);
        else
            LoadLevel(ROMPath, CurrentStage, INITIAL_CHECKPOINT);
    }

    public void ReloadLevel(ushort level, ushort point)
    {
        if (customLevel != null)
            LoadLevel(level, point);
        else
            LoadLevel(ROMPath, level, point);
    }

    public void LoadLevel(string romPath, ushort level, ushort point)
    {

        using var gameplayScope = BeginGameplayLoad();
        UnloadLevelLogic();
        customLevel = null;
        CurrentLevelPackage = null;
        CurrentLevelDefinition = null;
        customLevelPath = null;
        ROMPath = romPath;

        if (LOAD_ROM)
        {
            mmx = CreateRomRuntime();
            mmx.LoadNewRom(romPath);
            mmx.Init();

            if (mmx.CheckROM() != 0)
            {
                romLoaded = true;
                mmx.LoadFont();
                mmx.LoadProperties();
            }
        }

        LoadLevel(level, point);

        if (romLoaded)
            mmx.UpdateVRAMCache();
    }

    public void LoadLevel()
    {
        byte retryClock = respawning && !gameOver && CurrentGame == XSharp.Engine.Content.OriginalGame.X2
            ? Camera?.X2RetryClock ?? 0 : (byte)0;
        // X3 keeps the stage's destruction bits on death (00:9D1C, 00:9B2E).
        // The checkpoint rebuilds placements, not the old actors or their slot timers.
        int destroyed = 0;
        if (respawning && !gameOver && CurrentGame == XSharp.Engine.Content.OriginalGame.X3)
            foreach (var block in Entities.OfType<Breakable>())
                if (block.SpawnWithGroup && block.DestructionLatched && !IsInterfaceEntity(block))
                    destroyed |= block.DestructionMask;

        LoadLevel(CurrentStage, (ushort) (CurrentCheckpoint != null ? CurrentCheckpoint.Point : 0));
        if (retryClock != 0 && Camera != null) Camera.X2RetryClock = retryClock;

        if (destroyed != 0)
            foreach (var block in Entities.OfType<Breakable>())
                if (block.SpawnWithGroup && (destroyed & block.DestructionMask) != 0 && !IsInterfaceEntity(block))
                    block.RestoreBroken();
    }

    public void LoadLevel(ushort level, ushort checkpoint = 0)
    {
        using var gameplayScope = BeginGameplayLoad();
        checkpoint = PrepareX2RematchProgress(level, checkpoint);
        pendingTransport = null;
        InvalidateCrystalHunterCaptures();
        checkpoint = PrepareDopplerProgress(level, checkpoint);
        customLevel?.ValidateCheckpoint(checkpoint);
        if (CurrentLevelPackage != null && customLevel != null)
        {
            CurrentResourceState = customLevel.ResourcesFor(checkpoint);
            customLevel = new JsonLevelLoader(CurrentLevelPackage.ForResources(CurrentResourceState), CurrentLevelPackage);
        }
        customCheckpoint = checkpoint;
        if (PlayerInventory is { } inventory)
            inventory.ActiveSubTank = null;
        showSubTanks = false;
        selectedSubTank = 0;
        paused = false;
        ResetNativePauseTransition();
        ResetHeadImpactShake();
        ResetX1Transfers();
        SceneBrightness = frameBrightnessLimit = 15;
        lock (this)
        {
            loadingLevel = true;

            try
            {
                UnloadLevel();

                CurrentStage = level;
                ApplyPendingProfiles();
                BeginMapIO(CurrentLevelDefinition?.Id ?? $"rom:{ROMPath}:{level}");
                LevelLoading?.Invoke(this);

                camera = Entities.Create<Camera>(new
                {
                    Width = SCREEN_WIDTH,
                    Height = SCREEN_HEIGHT
                });

                Camera.Spawn();

                player = Entities.Create<Player>(new
                {
                    Name = "X",
                    Respawnable = true
                });

                hp = Entities.Create<PlayerHealthHUD>(new
                {
                    Name = "HP",
                    Respawnable = true
                });

                if (romLoaded)
                {
                    mmx.SetLevel(level, checkpoint);

                    mmx.LoadLevel();
                    mmx.LoadEventsToEngine();
                    mmx.LoadToWorld(false);

                    mmx.LoadBackground();
                    mmx.LoadToWorld(true);

                    CurrentCheckpoint = checkpoints[mmx.Point];
                    CameraConstraintsBox = CurrentCheckpoint.Hitbox;

                    foreach (var controller in Content.CreateLevelControllers(CurrentGame, level, this))
                        controller.Spawn();

                    if (CurrentGame == XSharp.Engine.Content.OriginalGame.X1)
                    {
                        switch (mmx.Level)
                        {
                            case 8:
                                PrecacheSound("Chill Penguin", @"OST\X1\12 - Chill Penguin.mp3");
                                break;

                            case 12:
                                PrecacheSound("Sigma Stage", @"OST\X1\27 - Sigma Intro 2.mp3");
                                break;
                        }
                    }
                }
                else
                {
                    customLevel?.Apply(this);
                    CameraConstraintsBox = World.ForegroundLayout.BoundingBox;
                    partition = new Partition<Entity>(World.ForegroundLayout.BoundingBox, World.ForegroundLayout.SceneRowCount, World.ForegroundLayout.SceneColCount);
                    customLevel?.ApplyEntities(this);
                    if (customLevel?.CheckpointCount > 0)
                        CurrentCheckpoint = checkpoints[checkpoint];
                    if (CurrentLevelPackage?.NativeControllersEnabled != false)
                        foreach (var controller in Content.CreateLevelControllers(CurrentGame, CurrentStage, this))
                            controller.Spawn();
                    if (CurrentLevelDefinition != null && !ReloadingRoom)
                        GameManager?.OnLevelLoaded(this, CurrentLevelDefinition);
                    levelLogicLoaded = CurrentLevelDefinition != null;
                    CurrentLevelDefinition?.OnLoaded(this);
                }

                CompleteLevelPrecache();
                customLevel?.RefreshInventoryPalette(this);
                customLevel?.ApplyForegroundVariants(this);
                World.Tessellate();

                loadingLevel = false;
                respawning = false;

                if (ReloadingRoom)
                {
                    SpawningBlackScreen = false;
                    FadingControl.Reset();
                }
                else if (enableSpawningBlackScreen)
                {
                    SpawningBlackScreen = true;
                    SpawningBlackScreenFrameCounter = 0;
                }
                else
                {
                    OnSpawningBlackScreenComplete();
                }

                Camera.FocusOn = null;
                var cameraPos = romLoaded ? mmx.CameraPos : CurrentCheckpoint?.CameraPos ?? customLevel?.Camera ?? Vector.NULL_VECTOR;
                Camera.LeftTop = cameraPos;
            }
            finally
            {
                loadingLevel = false;
            }
        }
    }

    internal IReadOnlyDictionary<string, Levels.PaletteAnimationData> LevelPalettePrograms { get; set; }

    private void UnloadLevel()
    {
        ReleaseX2StagePresentation();
        DisposeSceneryResources();
        scenerySources.Clear();
        hasSnowfall = false;
        LevelPalettePrograms = null;
        pendingDevicePalettes = null;
        levelOutputSystem?.Reset();
        delayedConsoleInputs.Clear();
        LevelAssetsPrecached = false;
        UnloadLevelLogic();
        // Cancel work owned by the old room without invoking its callbacks.
        // A snapshot restore reinstates the saved timers after loading the map.
        boss = null;
        BossBattle = BossIntroducing = false;
        DelayedAction = null;
        DelayedActionFrames = DelayedActionFrameCounter = 0;
        FreezingSprites = false;
        FreezingSpritesFrames = FreezingSpritesFrameCounter = 0;
        OnFreezeSpritesComplete = null;
        Freezing = false;
        FreezingFrames = FreezingFrameCounter = FreezeFrameCounter = 0;
        OnFreezeComplete = null;
        // On retries X has already been removed. Both retries and passwords
        // keep the session's spare count, including zero after the last spare.
        int livesWithoutPlayer = respawning || PostStageMenuActive
            ? GameManager?.Context.Lives ?? Player?.Lives ?? lastLives
            : X_INITIAL_LIVES;
        ClearEntities();
        Scripts.ClearLevelAssets();
        ResetLevelAssetPrecache();

        DisposeResource(World);

        checkpoints.Clear();
        partition.Clear();

        lastLives = Player != null ? Player.Lives : livesWithoutPlayer;
        player = null;
        readyHUD = null;
        hp = null;

        long currentMemoryUsage = GC.GetTotalMemory(true);
        long delta = currentMemoryUsage - lastCurrentMemoryUsage;
        Debug.WriteLine("**************************Total memory: {0}({1}{2})", currentMemoryUsage, delta > 0 ? "+" : delta < 0 ? "-" : "", delta);
        lastCurrentMemoryUsage = currentMemoryUsage;
    }

    protected internal void UpdateScale()
    {
        var size = ClientSize;
        FixedSingle width = size.Width;
        FixedSingle height = size.Height;

        Vector drawOrigin;
        /*if (width / height < SIZE_RATIO)
        {
            drawScale = width / DEFAULT_CLIENT_WIDTH;
            MMXFloat newHeight = drawScale * DEFAULT_CLIENT_HEIGHT;
            drawOrigin = new MMXVector(0, (height - newHeight) * 0.5);
            height = newHeight;
        }
        else
        {
            drawScale = height / DEFAULT_CLIENT_HEIGHT;
            MMXFloat newWidth = drawScale * DEFAULT_CLIENT_WIDTH;
            drawOrigin = new MMXVector((width - newWidth) * 0.5, 0);
            width = newWidth;
        }*/
        drawOrigin = Vector.NULL_VECTOR;

        DrawBox = new Box(drawOrigin.X, drawOrigin.Y, width, height);
    }

    private void DrawSlopeMap(Box box, RightTriangle triangle, Color color, float strokeWidth)
    {
        Vector tv1 = triangle.Origin;
        Vector tv2 = triangle.VCathetusOpositeVertex;
        Vector tv3 = triangle.HCathetusOpositeVertex;

        DrawLine(tv2, tv3, strokeWidth, color);

        FixedSingle h = tv1.Y - box.Top;
        FixedSingle H = MAP_SIZE - h;
        if (H > 0)
        {
            if (triangle.HCathetusVector.X < 0)
            {
                DrawLine(tv2, box.LeftBottom, strokeWidth, color);
                DrawLine(tv3, box.RightBottom, strokeWidth, color);
            }
            else
            {
                DrawLine(tv3, box.LeftBottom, strokeWidth, color);
                DrawLine(tv2, box.RightBottom, strokeWidth, color);
            }

            DrawLine(box.LeftBottom, box.RightBottom, strokeWidth, color);
        }
        else
        {
            DrawLine(tv3, tv1, strokeWidth, color);
            DrawLine(tv1, tv2, strokeWidth, color);
        }
    }

    private void DrawHighlightMap(int row, int col, CollisionData collisionData, Color color)
    {
        Box mapBox = GetMapBoundingBox(row, col);
        if (collisionData.IsSolidBlock())
        {
            DrawRectangle(mapBox, 4, color);
        }
        else if (collisionData.IsSlope())
        {
            RightTriangle st = collisionData.MakeSlopeTriangle() + mapBox.LeftTop;
            DrawSlopeMap(mapBox, st, color, 4);
        }
    }

    private void CheckAndDrawTouchingMap(int row, int col, CollisionData collisionData, Box collisionBox, Color color, bool ignoreSlopes = false)
    {
        Box halfCollisionBox1 = (collisionBox.Left, collisionBox.Top, collisionBox.Width * 0.5, collisionBox.Height);
        Box halfCollisionBox2 = (collisionBox.Left + collisionBox.Width * 0.5, collisionBox.Top, collisionBox.Width * 0.5, collisionBox.Height);

        Box mapBox = GetMapBoundingBox(row, col);
        if (collisionData.IsSolidBlock() && CollisionChecker.HasIntersection(mapBox, collisionBox))
        {
            DrawRectangle(mapBox, 4, color);
        }
        else if (!ignoreSlopes && collisionData.IsSlope())
        {
            RightTriangle st = collisionData.MakeSlopeTriangle() + mapBox.LeftTop;
            Vector hv = st.HCathetusVector;
            if (hv.X > 0 && st.HasIntersectionWith(halfCollisionBox2) || hv.X < 0 && st.HasIntersectionWith(halfCollisionBox1))
                DrawSlopeMap(mapBox, st, color, 4);
        }
    }

    private void CheckAndDrawTouchingMaps(Box collisionBox, Color color, bool ignoreSlopes = false)
    {
        Cell start = GetMapCellFromPos(collisionBox.LeftTop);
        Cell end = GetMapCellFromPos(collisionBox.RightBottom);

        int startRow = start.Row;
        int startCol = start.Col;

        if (startRow < 0)
            startRow = 0;

        if (startRow >= World.ForegroundLayout.MapRowCount)
            startRow = World.ForegroundLayout.MapRowCount - 1;

        if (startCol < 0)
            startCol = 0;

        if (startCol >= World.ForegroundLayout.MapColCount)
            startCol = World.ForegroundLayout.MapColCount - 1;

        int endRow = end.Row;
        int endCol = end.Col;

        if (endRow < 0)
            endRow = 0;

        if (endRow >= World.ForegroundLayout.MapRowCount)
            endRow = World.ForegroundLayout.MapRowCount - 1;

        if (endCol < 0)
            endCol = 0;

        if (endCol >= World.ForegroundLayout.MapColCount)
            endCol = World.ForegroundLayout.MapColCount - 1;

        for (int row = startRow; row <= endRow; row++)
        {
            for (int col = startCol; col <= endCol; col++)
            {
                var v = new Vector(col * MAP_SIZE, row * MAP_SIZE);
                Map map = World.ForegroundLayout.GetMapFrom(v);
                if (map != null)
                    CheckAndDrawTouchingMap(row, col, map.CollisionData, collisionBox, color, ignoreSlopes);
            }
        }
    }

    public void DrawLine(Vector from, Vector to, float width, Color color, FadingControl fadingControl = null)
    {
        DrawLine(WorldVectorToScreen(from), WorldVectorToScreen(to), width, color, fadingControl);
    }

    public abstract void DrawLine(Vector2 from, Vector2 to, float width, Color color, FadingControl fadingControl = null);

    public void DrawRectangle(Box box, float borderWith, Color color, FadingControl fadingControl = null)
    {
        DrawRectangle(WorldBoxToScreen(box), borderWith, color, fadingControl);
    }

    public abstract void DrawRectangle(RectangleF rect, float borderWith, Color color, FadingControl fadingControl = null);

    public void FillRectangle(Box box, Color color, FadingControl fadingControl = null)
    {
        FillRectangle(WorldBoxToScreen(box), color, fadingControl);
    }

    public abstract void FillRectangle(RectangleF rect, Color color, FadingControl fadingControl = null);

    public void DrawText(string text, IFont font, RectangleF drawRect, FontDrawFlags drawFlags, Color color, FadingControl fadingControl = null)
    {
        DrawText(text, font, drawRect, drawFlags, Matrix.Identity, color, out _, fadingControl);
    }

    public void DrawText(string text, IFont font, RectangleF drawRect, FontDrawFlags drawFlags, Color color, out RectangleF fontDimension, FadingControl fadingControl = null)
    {
        DrawText(text, font, drawRect, drawFlags, Matrix.Identity, color, out fontDimension, fadingControl);
    }

    public void DrawText(string text, IFont font, RectangleF drawRect, FontDrawFlags drawFlags, Matrix transform, Color color, FadingControl fadingControl = null)
    {
        DrawText(text, font, drawRect, drawFlags, transform, color, out _, fadingControl);
    }

    public void DrawText(string text, IFont font, RectangleF drawRect, FontDrawFlags drawFlags, float offsetX, float offsetY, Color color, FadingControl fadingControl = null)
    {
        Matrix transform = Matrix.Translation(offsetX, offsetY, 0);
        DrawText(text, font, drawRect, drawFlags, transform, color, out _, fadingControl);
    }

    public void DrawText(string text, IFont font, RectangleF drawRect, FontDrawFlags drawFlags, float offsetX, float offsetY, Color color, out RectangleF fontDimension, FadingControl fadingControl = null)
    {
        Matrix transform = Matrix.Translation(offsetX, offsetY, 0);
        DrawText(text, font, drawRect, drawFlags, transform, color, out fontDimension, fadingControl);
    }

    public abstract void DrawText(string text, IFont font, RectangleF drawRect, FontDrawFlags drawFlags, Matrix transform, Color color, out RectangleF fontDimension, FadingControl fadingControl = null);

    // Host diagnostics use output pixels. Keep authored text and in-game HUDs
    // on the stage projection, even when they share a font with diagnostics.
    protected virtual RectangleF DrawOutputText(string text, IFont font, RectangleF rect, FontDrawFlags flags,
        Color color, float offsetY = 0, FadingControl fading = null)
    {
        DrawText(text, font, rect, flags, 0, offsetY, color, out var dimensions, fading);
        return dimensions;
    }

    public void ShowInfoMessage(string message, int time = 3000, int fadingTime = 1000, EngineLogSeverity severity = EngineLogSeverity.Information)
    {
        WriteLog(severity, message, "Engine");
        infoMessage = message;
        infoMessageShowingTime = time;
        infoMessageFadingTime = fadingTime;
        infoMessageStartTime = DateTimeOffset.Now.ToUnixTimeMilliseconds();
    }

    public abstract void ShowErrorMessage(string message);

    protected abstract void DisposeDeviceResources();

    private void DisposeDevice()
    {
        DisposeSceneryResources();
        DisposeNativePauseMenuTexture();
        DisposeHUDLayoutImages();
        foreach (var spriteSheet in spriteSheets)
            DisposeResource(spriteSheet);

        spriteSheets.Clear();
        spriteSheetsByName.Clear();
        weaponHudIcons.Clear();
        playerArmorFrames.Clear();
        x2RaisedHelmet = null;
        nativePlayerBlueFrames.Clear();
        nativePlayerArmorFrames.Clear();
        gigaPlayerFrames.Clear();
        DisposeRideArmorPilotGraphics();

        foreach (var palette in precachedPalettes)
            DisposeResource(palette);

        precachedPalettes.Clear();
        precachedPalettesByName.Clear();

        liveStage?.OnDisposeDevice();
        World?.OnDisposeDevice();

        DisposeResource(whitePixelTexture);
        DisposeResource(blackPixelTexture);
        ReleaseX2StagePresentation();
        DisposeResource(stageTexture);
        DisposeHighwayLighting();
        DisposeSnesColorComposition();
        DisposeScanlineScroll();

        DisposeResource(foregroundTilemap);
        DisposeResource(backgroundTilemap);

        DisposeResource(ForegroundPalette);
        DisposeResource(BackgroundPalette);
        ForegroundPalette = BackgroundPalette = null;

        DisposeResource(infoFont);
        DisposeDialogueResources();
        DisposeResource(coordsTextFont);
        DisposeResource(highlightMapTextFont);

        DisposeResource(line);

        DisposeDeviceResources();
    }

    protected abstract bool BeginScene();

    protected abstract void EndScene();

    protected abstract void Present();

    public void DrawTexture(ITexture texture, Palette palette = null, bool linear = false)
    {
        DrawTexture((0, 0, StageSize.X, StageSize.Y), texture, palette, linear);
    }

    public abstract void DrawTexture(Box destBox, ITexture texture, Palette palette = null, bool linear = false);
    protected bool LinearStageFilter => developerConsole?.Variables["r_filter_linear"].Bool ?? SAMPLER_STATE_LINEAR;

    /// <summary>Optional renderer postprocess for five-bit SNES master brightness.
    /// Return false to retain the host's alpha fade. Used by native pause transitions and scene lighting.</summary>
    protected virtual bool TryDrawTextureWithSnesBrightness(ITexture texture, int brightness)
    {
        return false;
    }

    private void RenderSingleFrame()
    {
        #region FPS and title update   
        var elapsedTicks = clock.ElapsedTicks;
        var deltaMilliseconds = 1000 * (elapsedTicks - lastMeasuringFPSElapsedTicks) / Stopwatch.Frequency;
        if (deltaMilliseconds >= 1000)
        {
            lastMeasuringFPSElapsedTicks = elapsedTicks;

            var deltaFrames = renderFrameCounter - lastRenderFrameCounter;
            lastRenderFrameCounter = renderFrameCounter;

            var fps = 1000.0 * deltaFrames / deltaMilliseconds;

            // Update window title with FPS once every second
            Title = $"X# - FPS: {fps:F2} ({(float) deltaMilliseconds / deltaFrames:F2}ms/frame)";
        }
        #endregion

        Render(this);
    }

    private void Render()
    {
        if (ApplyGraphicsRestart()) return;
        PrepareFrame();
        if (ActiveVerticalSync == true)
        {
            // Only device-paced presentation needs conversion from display Hz.
            RenderVideoFrame(clock.ElapsedTicks);
            videoFrameClock.Reset(clock.ElapsedTicks);
            return;
        }

        // The deadline already paces this path at the simulation rate. Sampling a
        // second clock here would miss updates on short frames after a late wakeup.
        simulationClock.Reset();
        RenderConsoleTimedFrame();
        (frameWaiter ??= new()).Wait(clock, videoFrameClock);
        videoFrameClock.Complete(clock.ElapsedTicks);
    }

    public abstract bool IsFocused();

    protected abstract Point GetCursorPosition();

    public abstract Point PointToClient(Point point);

    protected abstract IRenderTarget GetRenderTarget(int level);

    protected abstract void SetRenderTarget(int level, IRenderTarget target);

    protected abstract void Clear(Color color);

    protected abstract void PrepareRender();

    // Preserve the established Think/PostThink/camera/I/O order. Profiles with
    // early player physics complete this same update before drawing as well,
    // so a new player position is never paired with the previous camera.
    private void CompleteLogicalFrame(bool nextFrame)
    {
        if (nextFrame)
        {
            if (Freezing || Player == null || !Player.Freezed)
            {
                if (FreezingSprites)
                {
                    foreach (var entity in aliveEntities)
                    {
                        if (CanUpdateGameplayEntity(entity) && entity != Camera && !entity.UpdateAfterCamera && (entity is not Sprite sprite || freezingSpriteExceptions.Contains(sprite)) && (entity is not HUD hud || freezingSpriteExceptions.Contains(hud)))
                            CompleteEntityPostThink(entity);
                    }
                }
                else
                {
                    foreach (var entity in aliveEntities)
                    {
                        if (CanUpdateGameplayEntity(entity) && entity != Camera && entity is not HUD && !entity.UpdateAfterCamera)
                            CompleteEntityPostThink(entity);
                    }
                }
            }
            else
            {
                if (Player != null)
                    CompleteEntityPostThink(Player);
            }

            if (!IsRecoveryPassHeld(Camera) && CrystalHunterAllowsUpdate(Camera)) Camera?.PostThink();

            // A tank starts its hold after the player has already moved.
            // Admit this last band now. Its actors must wait for dispatch.
            if (!Paused && !loadingLevel && AcquiringX1PlacedTank && CurrentGame == XSharp.Engine.Content.OriginalGame.X1)
                CompleteX1TankCamera();

            if (!Paused && !Freezing && !loadingLevel && (Player == null || !Player.Freezed))
            {
                NotifyCameraUpdated();
                AdvanceAfterCameraControllers(FreezingSprites);
                SubmitWaterScroll();
                FinishX1HighwayGraphics();
                FinishAfterCameraControllers(resumeSmallEffects: false);
            }
            else if (Freezing && X3PickupContact)
                AdvanceX3RecoveryEffects(contact: true);

            foreach (var layer in huds)
            {
                foreach (var hud in layer)
                    if (CanUpdateGameplayEntity(hud)) hud.PostThink();
            }
        }

        if (nextFrame && !Editing)
        {
            levelOutputSystem?.Bind();
            levelOutputSystem?.DrainAfterControllers();
        }
        // X2 also dispatches the armor followers on the two teleport setup
        // visits, before the ordinary world and camera loop resumes.
        if (nextFrame || Demo.ImportingX2Ready && Demo.ReadyRemaining is -1 or -2)
            Player?.AdvanceX2ArmorFollowers(reloadArrival: Demo.ImportingX2Ready && Demo.ReadyRemaining == -2);
        if (nextFrame || Demo.ImportingX3Ready && Demo.ReadyRemaining is -1 or -2)
            Player?.AdvanceX3ArmorFollowers(reloadArrival: Demo.ImportingX3Ready && Demo.ReadyRemaining == -2);
        CompleteDemoFrame();
    }

    public virtual void Render(IRenderTarget target)
    {
        PrepareFrame();
        // Minimized/lost/resizing devices cannot display this update. Do not
        // consume gameplay input or advance half an entity update in that case.
        if (!BeginScene())
            return;
        bool nextFrame = !presentationOnly && OnFrame();
        if (nextFrame && !Paused && !Freezing && !loadingLevel && Player is { Freezed: false })
            LatchWaterDisplay();

        bool completeBeforeDrawing = UpdatePlayerPhysicsBeforeActors;
        if (completeBeforeDrawing)
            CompleteLogicalFrame(nextFrame);

        PrepareRender();

        var backBuffer = GetRenderTarget(0);
        bool x2Stage = !Editing && !Paused && !loadingLevel && CurrentGame == XSharp.Engine.Content.OriginalGame.X2;
        var visibleStage = PrepareX2StagePresentation(x2Stage ? Demo.X2StageAdmission : null,
            x2Stage ? Demo.X2ReadyAdmission : null);
        var stageRenderTarget = stageTexture.RenderTarget;

        SetRenderTarget(0, stageRenderTarget);
        bool background = !Editing && drawBackground && GameplayLayerVisible("background");
        var scroll = background ? BackgroundLayout.FindScroll() : null;
        // Sparse scenery and camera shake can expose the bottom of the world.
        // Only the intermediate layer passes need a transparent clear.
        var backdropColor = scroll?.BackdropColor is { } backdrop
            ? FadingControl.Apply(backdrop, FadingControl)
            : background && World.BackgroundLayout.Visible && BackgroundColor == Color.Black && customLevel?.NativeBackdrop is { } native
                ? native : BackgroundColor;
        if (Boss is { Alive: true, MarkedToRemove: false, FadeBackdropWithBackground: true })
            backdropColor = FadingControl.Apply(backdropColor, World.BackgroundLayout.FadingControl);
        Clear(PreparePowerPlantLighting(backdropColor));
        PrepareBackgroundWindow();

        RefreshEntityCameraShake();
        renderingShakenWorld = !Editing;
        bool drawWater = false;
        Palette foregroundForOverlays;
        try
        {
            if (!RenderGigaColorWorld(backdropColor))
            {
                if (CurrentStage == 1 && CurrentGame == XSharp.Engine.Content.OriginalGame.X1)
                    RenderWaterColors(null, seedLaunchBackdrop: true);
                BeginHighwayLighting();
                bool lower = drawDownLayer && GameplayLayerVisible("foreground");
                bool actors = drawSprites && GameplayLayerVisible("actors");
                bool upper = drawUpLayer && GameplayLayerVisible("foreground");
                var blend = ActiveLayerBlend();
                bool blendBackground = background && blend?.BlendUpperBackground == true;
                var held = !Editing && background && blend == null
                    ? (scroll as Entities.Logical.BackgroundFollow)?.HeldSlimer : null;
                bool hideShell = held?.Control.ShellInterval == 0;
                var shell = snesPass != null && !hideShell ? held : null;
                bool priorityBackground = shell != null || blend == null && scroll?.UpperBackgroundOverActors == true;
                RenderLowerWorld(background, lower && !blendBackground,
                    background && !blendBackground && !priorityBackground && !hideShell, actors, scroll, backdropColor);

                if (shell != null)
                {
                    // $17/$10: low BG1 is already on the main screen. Only
                    // OBJ contributes beneath the shell, before high BG1 and OBJ3.
                    DrawBlendedLayers(true, false, actors, shell.Control);
                    if (upper) RenderScrolledForeground(1);
                }
                else if (blendBackground)
                {
                    DrawBlendedLayers(true, lower, actors);
                    if (upper) RenderScrolledForeground(1);
                }
                else if (actors && upper && blend?.BlendUpperBackground == false)
                    DrawBlendedLayers(false, false, true);
                else
                {
                    if (actors) DrawWorldActors(0);
                    RenderMapPlanes(1, false, upper, priorityBackground, false, scroll, Color.Transparent);
                }
                if (actors) DrawWorldActors(1);
                drawWater = true;
            }
            foregroundForOverlays = RenderForegroundPalette ?? ForegroundPalette;
        }
        finally
        {
            RenderBackgroundPalette = RenderForegroundPalette = null;
            stageFlash = default;
            x2ActorTint = null;
            highwayIntensity = null;
            renderingShakenWorld = false;
        }

        ISceneOverlayEntity sand = null;
        if (!Editing)
            foreach (var entity in aliveEntities)
                if (entity.Alive && !entity.MarkedToRemove && !IsInterfaceEntity(entity) && entity is ISceneOverlayEntity overlay)
                {
                    if (entity is Entities.Logical.PaletteAnimation { IsOstrichSand: true })
                        sand = overlay;
                    else
                        overlay.RenderSceneOverlay(this, foregroundForOverlays);
                }

        foreach (var layer in huds)
        {
            for (int i = layer.Count - 1; i >= 0; i--)
            {
                var hud = layer[i];
                if (!IsInterfaceEntity(hud) && Stage.EntityLayer(hud) == "hud" && GameplayLayerVisible("hud")) hud.Render(this);
            }
        }

        var opening = Demo.PresentedOpening;
        var second = Demo.PresentedX2Opening;
        // When the previous image is already in its own texture, build
        // the current banner in the pending texture. Brightness remains
        // a property of the displayed post.
        var x2Banner = ReferenceEquals(visibleStage, stageTexture) ? second : Demo.X2Opening;
        var third = Demo.PresentedX3Opening;
        if (GameplayLayerVisible("hud"))
        {
            if (opening is { Enabled: true } banner) ReadyHUD.RenderOpening(this, banner.Image);
            else if (x2Banner is { Enabled: true } x2) ReadyHUD.RenderOpening(this, x2.Image);
            else if (third is { Enabled: true } ready) ReadyHUD.RenderOpening(this, ready.Image);
        }
        // The original life meter and ready banner are objects under BG3.
        // Application UI such as the pause menu is not part of that pass.
        sand?.RenderSceneOverlay(this, foregroundForOverlays);
        if (drawWater) RenderWaterColors(foregroundForOverlays);
        Stage.RenderAdditionalGameplayLayers(this);
        ApplyX3CorridorWhite();
        SetRenderTarget(0, backBuffer);
        int? openingBrightness = opening?.Brightness ?? second?.Brightness ?? third?.Brightness
            ?? Demo.PresentedX3PauseReturnBrightness;
        int brightness = NativePauseStageBrightness ?? (openingBrightness.HasValue
            ? System.Math.Min(SceneBrightness, openingBrightness.Value) : GameplayBrightness);
        // X2's map and object palettes can use different eight-bit
        // expansions. Replicate the final five-bit RGB after composition.
        bool expand = !Editing && CurrentGame == XSharp.Engine.Content.OriginalGame.X2 &&
            FadingControl?.RenderLevel == Vector4.Zero;
        nativePauseStageBrightnessApplied = (brightness < 15 || expand) &&
            TryDrawTextureWithSnesBrightness(visibleStage, brightness);
        if (!nativePauseStageBrightnessApplied)
        {
            DrawTexture(visibleStage, null, LinearStageFilter);
            if (NativePauseStageBrightness == null && brightness < 15)
                FillRectangle(RenderRectangle, new Color(0, 0, 0, 255 - brightness * 17));
        }

        if (!completeBeforeDrawing)
            CompleteLogicalFrame(nextFrame);

        if (!Editing && (respawning || SpawningBlackScreen))
            FillRectangle(Camera != null ? WorldBoxToScreen(Camera.BoundingBox) : RenderRectangle, Color.Black, FadingControl);

        if (drawHitbox || showColliders || showDrawBox || showTriggerBounds)
        {
            resultSet.Clear();
            partition.Query(resultSet, World.ForegroundLayout.BoundingBox, false);
            foreach (Entity entity in resultSet)
            {
                if (entity == Player)
                    continue;

                switch (entity)
                {
                    case Sprite sprite when sprite is not HUD and not SpriteEffect:
                    {
                        if (drawHitbox)
                        {
                            Box hitbox = sprite.Hitbox;
                            var rect = WorldBoxToScreen(hitbox);

                            if (!entity.Alive)
                            {
                                if (entity.Respawnable || entity.SpawnOnNear)
                                    FillRectangle(rect, DEAD_RESPAWNABLE_HITBOX_COLOR);
                                else
                                    FillRectangle(rect, DEAD_HITBOX_COLOR);
                            }
                            else
                            {
                                FillRectangle(rect, HITBOX_COLOR);
                            }

                            bool touchingNull = false;
                            foreach (var touching in entity.TouchingEntities)
                            {
                                if (touching == null)
                                    touchingNull = true;
                                else if (touching is Sprite)
                                    DrawLine(entity.Origin, touching.Origin, 2, HITBOX_BORDER_COLOR);
                            }

                            if (touchingNull)
                                DrawRectangle(rect, 2, HITBOX_BORDER_COLOR);
                        }

                        if (showDrawBox)
                        {
                            Box drawBox = sprite.DrawBox;
                            var rect = WorldBoxToScreen(drawBox);
                            FillRectangle(rect, BOUNDING_BOX_COLOR);
                        }

                        if (showColliders)
                        {
                            SpriteCollider collider = sprite.WorldCollider;
                            if (collider != null)
                            {
                                FillRectangle(WorldBoxToScreen(collider.DownCollider), DOWN_COLLIDER_COLOR);
                                FillRectangle(WorldBoxToScreen(collider.UpCollider), UP_COLLIDER_COLOR);
                                FillRectangle(WorldBoxToScreen(collider.LeftCollider), LEFT_COLLIDER_COLOR);
                                FillRectangle(WorldBoxToScreen(collider.RightCollider), RIGHT_COLLIDER_COLOR);
                            }
                        }

                        break;
                    }

                    case BaseTrigger trigger when showTriggerBounds:
                    {
                        var rect = WorldBoxToScreen(trigger.Hitbox);

                        if (trigger is not ChangeDynamicPropertyTrigger)
                        {
                            if (Player != null && trigger.IsTouching(Player))
                                FillRectangle(rect, TRIGGER_BOX_COLOR);
                        }

                        switch (trigger)
                        {
                            case CheckpointTriggerOnce:
                                DrawRectangle(rect, 4, CHECKPOINT_TRIGGER_BORDER_BOX_COLOR);
                                break;

                            case CameraLockTrigger cameraLockTrigger when showTriggerCameraLockDirection:
                            {
                                DrawRectangle(rect, 4, TRIGGER_BORDER_BOX_COLOR);

                                Vector constraintOrigin = cameraLockTrigger.ConstraintOrigin;
                                foreach (var constraint in cameraLockTrigger.Constraints)
                                    DrawLine(WorldVectorToScreen(constraintOrigin), WorldVectorToScreen(constraintOrigin + constraint), 4, CAMERA_LOCK_COLOR);

                                break;
                            }

                            case ChangeDynamicPropertyTrigger changeDynamicPropertyTrigger:
                            {
                                var box = changeDynamicPropertyTrigger.Hitbox;
                                var origin = box.Origin;
                                var mins = box.Mins;
                                var maxs = box.Maxs;
                                switch (changeDynamicPropertyTrigger.Orientation)
                                {
                                    case SplitterTriggerOrientation.HORIZONTAL:
                                        DrawLine(new Vector(origin.X + mins.X, origin.Y), new Vector(origin.X + maxs.X, origin.Y), 4, Color.Purple);
                                        break;

                                    case SplitterTriggerOrientation.VERTICAL:
                                        DrawLine(new Vector(origin.X, origin.Y + mins.Y), new Vector(origin.X, origin.Y + maxs.Y), 4, Color.Purple);
                                        break;

                                }

                                break;
                            }

                            default:
                                DrawRectangle(rect, 4, TRIGGER_BORDER_BOX_COLOR);
                                break;
                        }

                        break;
                    }
                }
            }
        }

        if (Player != null)
        {
            if (drawTouchingMapBounds)
            {
                var collider = Player.WorldCollider;

                CheckAndDrawTouchingMaps(collider.LeftCollider + STEP_LEFT_VECTOR, LEFT_COLLIDER_COLOR, true);
                CheckAndDrawTouchingMaps(collider.UpCollider + STEP_UP_VECTOR, UP_COLLIDER_COLOR);
                CheckAndDrawTouchingMaps(collider.RightCollider + STEP_RIGHT_VECTOR, RIGHT_COLLIDER_COLOR, true);
                CheckAndDrawTouchingMaps(collider.DownCollider + STEP_DOWN_VECTOR, DOWN_COLLIDER_COLOR);
            }

            if (drawHitbox)
            {
                Box hitbox = Player.Hitbox;
                var rect = WorldBoxToScreen(hitbox);
                FillRectangle(rect, HITBOX_COLOR);

                bool touchingNull = false;
                foreach (var touching in Player.TouchingEntities)
                {
                    if (touching == null)
                        touchingNull = true;
                    else if (touching is Sprite)
                        DrawLine(Player.Origin, touching.Origin, 2, HITBOX_BORDER_COLOR);
                }

                if (touchingNull)
                    DrawRectangle(rect, 2, HITBOX_BORDER_COLOR);
            }

            if (showDrawBox)
            {
                Box drawBox = Player.DrawBox;
                var rect = WorldBoxToScreen(drawBox);
                FillRectangle(rect, BOUNDING_BOX_COLOR);
            }

            if (showColliders)
            {
                SpriteCollider collider = Player.WorldCollider;
                if (collider != null)
                {
                    FillRectangle(WorldBoxToScreen(collider.DownCollider), DOWN_COLLIDER_COLOR);
                    FillRectangle(WorldBoxToScreen(collider.UpCollider), UP_COLLIDER_COLOR);
                    FillRectangle(WorldBoxToScreen(collider.LeftCollider), LEFT_COLLIDER_COLOR);
                    FillRectangle(WorldBoxToScreen(collider.RightCollider), RIGHT_COLLIDER_COLOR);
                }
            }
        }

        if (drawHighlightedPointingTiles)
        {
            var cursorPos = PointToClient(GetCursorPosition());
            Vector v = ScreenPointToVector(cursorPos.X, cursorPos.Y);
            DrawOutputText($"Mouse Pos: X: {(float) v.X} Y: {(float) v.Y}", highlightMapTextFont, new RectangleF(0, 0, 400, 50), FontDrawFlags.Left | FontDrawFlags.Top, TOUCHING_MAP_COLOR);

            Scene scene = World.ForegroundLayout.GetSceneFrom(v);
            if (scene != null)
            {
                Cell sceneCell = GetSceneCellFromPos(v);
                Box sceneBox = GetSceneBoundingBox(sceneCell);
                DrawRectangle(WorldBoxToScreen(sceneBox), 4, TOUCHING_MAP_COLOR);
                DrawOutputText($"Scene: ID: {scene.ID} Row: {sceneCell.Row} Col: {sceneCell.Col}", highlightMapTextFont, new RectangleF(0, 50, 400, 50), FontDrawFlags.Left | FontDrawFlags.Top, TOUCHING_MAP_COLOR);

                Block block = World.ForegroundLayout.GetBlockFrom(v);
                if (block != null)
                {
                    Cell blockCell = GetBlockCellFromPos(v);
                    Box blockBox = GetBlockBoundingBox(blockCell);
                    DrawRectangle(WorldBoxToScreen(blockBox), 4, TOUCHING_MAP_COLOR);
                    DrawOutputText($"Block: ID: {block.ID} Row: {blockCell.Row} Col: {blockCell.Col}", highlightMapTextFont, new RectangleF(0, 100, 400, 50), FontDrawFlags.Left | FontDrawFlags.Top, TOUCHING_MAP_COLOR);

                    Map map = World.ForegroundLayout.GetMapFrom(v);
                    if (map != null)
                    {
                        Cell mapCell = GetMapCellFromPos(v);
                        Box mapBox = GetMapBoundingBox(mapCell);
                        DrawRectangle(WorldBoxToScreen(mapBox), 4, TOUCHING_MAP_COLOR);
                        DrawOutputText($"Map: ID: {map.ID} Row: {mapCell.Row} Col: {mapCell.Col}", highlightMapTextFont, new RectangleF(0, 150, 400, 50), FontDrawFlags.Left | FontDrawFlags.Top, TOUCHING_MAP_COLOR);

                        Tile tile = World.ForegroundLayout.GetTileFrom(v);
                        if (tile != null)
                        {
                            Cell tileCell = GetTileCellFromPos(v);
                            Box tileBox = GetTileBoundingBox(tileCell);
                            DrawRectangle(WorldBoxToScreen(tileBox), 4, TOUCHING_MAP_COLOR);
                            DrawOutputText($"Tile: ID: {tile.ID} Row: {tileCell.Row} Col: {tileCell.Col}", highlightMapTextFont, new RectangleF(0, 200, 400, 50), FontDrawFlags.Left | FontDrawFlags.Top, TOUCHING_MAP_COLOR);
                        }
                    }
                }
            }
        }

        RectangleF drawRect = RenderRectangle;

        if (drawPlayerOriginAxis && Player != null)
        {
            var v = WorldVectorToScreen(Player.Origin);

            line.Width = 2;

            line.Begin();
            line.Draw([new(v.X, v.Y - (float) Camera.Height), new(v.X, v.Y + (float) Camera.Height)], Color.Blue);
            line.Draw([new(v.X - (float) Camera.Width, v.Y), new(v.X + (float) Camera.Width, v.Y)], Color.Blue);
            line.End();
        }

        if (showCheckpointBounds && CurrentCheckpoint != null)
            DrawRectangle(CurrentCheckpoint.Hitbox, 4, Color.Yellow);

        if (showInfoText && Player != null)
        {
            string text = $"Checkpoint: {(CurrentCheckpoint != null ? currentCheckpoint.TargetIndex.ToString() : "none")}";
            var fontDimension = DrawOutputText(text, infoFont, drawRect, FontDrawFlags.Bottom | FontDrawFlags.Left, Color.White);

            text = $"Camera: CX: {(float) Camera.Left * 256}({(float) (Camera.Left - lastCameraLeftTop.X) * 256}) CY: {(float) Camera.Top * 256}({(float) (Camera.Top - lastCameraLeftTop.Y) * 256})";
            fontDimension = DrawOutputText(text, infoFont, drawRect, FontDrawFlags.Bottom | FontDrawFlags.Left, Color.White, -fontDimension.Height);

            text = $"Player: X: {(float) Player.Origin.X * 256}({(float) (Player.Origin.X - lastPlayerOrigin.X) * 256}) Y: {(float) Player.Origin.Y * 256}({(float) (Player.Origin.Y - lastPlayerOrigin.Y) * 256}) VX: {(float) Player.Velocity.X * 256}({(float) (Player.Velocity.X - lastPlayerVelocity.X) * 256}) VY: {(float) Player.Velocity.Y * -256}({(float) (Player.Velocity.Y - lastPlayerVelocity.Y) * -256}) Gravity: {(float) Player.GetGravity() * 256}";
            DrawOutputText(text, infoFont, drawRect, FontDrawFlags.Bottom | FontDrawFlags.Left, Color.White, -2 * fontDimension.Height);
        }

        RenderPauseEquipmentMenu();
        RenderPauseSettings();
        liveStage?.RenderInterfaces(this);

        // Host notifications remain visible over full-screen native pause menus.
        if (infoMessage != null)
        {
            long deltaTime = DateTimeOffset.Now.ToUnixTimeMilliseconds() - infoMessageStartTime;
            if (infoMessageShowingTime > 0 && deltaTime >= infoMessageShowingTime)
            {
                infoMessage = null;
            }
            else
            {
                if (infoMessageFadingTime > 0 && deltaTime >= infoMessageFadingTime)
                {
                    var color = new Color(0, 0, 0, (float) (deltaTime - infoMessageFadingTime) / infoMessageFadingTime);
                    infoMessageFadingControl.FadingLevel = color.ToVector4();
                    infoMessageFadingControl.FadingColor = Color.Transparent;
                }
                else
                {
                    infoMessageFadingControl.FadingLevel = Vector4.Zero;
                }

                DrawOutputText(infoMessage, infoFont, drawRect, FontDrawFlags.Top | FontDrawFlags.Left, Color.White, fading: infoMessageFadingControl);
            }
        }

        try
        {
            EndScene();
            Present();
            renderFrameCounter++;
        }
        catch (Exception)
        {
        }
    }

    public void Deserialize(BinaryReader reader)
    {
        InvalidateCrystalHunterCaptures();
        if (Demo.Active && !Demo.RestoringState)
            throw new InvalidOperationException("Stop the active demo before loading a state.");
        ReleaseX2StagePresentation();
        using var gameplayScope = BeginGameplayLoad();
        levelOutputSystem?.Unbind();
        using var assetScope = BeginAssetPrecache();
        using var serializer = new EngineBinarySerializer(reader);
        serializer.ReadSnapshotHeader();
        pendingProfiles = null;
        serializer.CompatibilityWarning = message => LogWarning(message, "SaveState");
        using var soundRestoreScope = BeginSoundStateRestore();
        bool originalCombatStats = false;
        string managerState = null;
        string foregroundMapState = null, backgroundMapState = null;

        if (LOAD_ROM)
        {
            string romPath = serializer.ReadString(false);
            if (romPath == "xsharp-state:player-v6")
            {
                ApplyPlayerProfile((XSharp.Engine.Players.PlayerProfile) serializer.ReadValue(typeof(XSharp.Engine.Players.PlayerProfile)), applyPauseMenu: false);
                playerPhysics = (PlayerPhysicsProfile) serializer.ReadValue(typeof(PlayerPhysicsProfile));
                playerPhysics.Validate();
                explicitPlayerPhysics = serializer.ReadBool();
                romPath = serializer.ReadString(false);
            }
            if (romPath == "xsharp-state:profiles-v5")
            {
                PlayerBuster = (XSharp.Engine.Players.BusterProfile) serializer.ReadValue(typeof(XSharp.Engine.Players.BusterProfile));
                CommonAudio = (XSharp.Engine.Players.CommonAudioProfile) serializer.ReadValue(typeof(XSharp.Engine.Players.CommonAudioProfile));
                romPath = serializer.ReadString(false);
            }
            if (romPath == "xsharp-state:terrain-v4")
            {
                foregroundMapState = serializer.ReadString(false);
                backgroundMapState = serializer.ReadString(false);
                romPath = serializer.ReadString(false);
            }
            if (romPath == "xsharp-state:session-v3")
            {
                originalCombatStats = true;
                managerState = serializer.ReadString(false);
                romPath = serializer.ReadString(false);
            }
            if (romPath == CombatStateHeader)
            {
                originalCombatStats = true;
                romPath = serializer.ReadString(false);
            }
            ushort level = serializer.ReadUShort();
            ushort point = serializer.ReadUShort();
            int objLoad = serializer.ReadInt();
            int tileLoad = serializer.ReadInt();
            int palLoad = serializer.ReadInt();

            World.ForegroundLayout.ResetMapChanges();
            World.BackgroundLayout.ResetMapChanges();

            if (romPath.StartsWith("xsharp-asset:", StringComparison.Ordinal))
            {
                var definition = GameManager?.ResolveLevel(romPath[13..]) ??
                    throw new InvalidDataException("A registered game manager is required to restore an embedded level asset.");
                LoadDefinedLevel(definition, point, level);
            }
            else if (romPath.StartsWith("xsharp-level:", StringComparison.Ordinal) ||
                     romPath.StartsWith("xsharp-variant:", StringComparison.Ordinal))
            {
                LoadDefinedLevel(Levels.LevelDefinition.FromFileState(romPath), point, level);
            }
            else if (ROMPath != romPath || customLevel != null)
            {
                customLevel = null;
                customLevelPath = null;
                ROMPath = romPath;
                CurrentStage = level;

                if (LOAD_ROM)
                {
                    World.Clear();

                    DisposeResource(mmx);

                    mmx = CreateRomRuntime();
                    mmx.LoadNewRom(romPath);
                    mmx.Init();

                    if (mmx.CheckROM() != 0)
                    {
                        romLoaded = true;
                        mmx.LoadFont();
                        mmx.LoadProperties();
                    }

                    mmx.SetLevel(level, point, objLoad, tileLoad, palLoad);

                    mmx.LoadLevel();
                    mmx.LoadEventsToEngine();
                    mmx.LoadToWorld(false);

                    mmx.LoadBackground();
                    mmx.LoadToWorld(true);

                    World.Tessellate();

                    if (romLoaded)
                        mmx.UpdateVRAMCache();
                }
            }
            else if (level != CurrentStage)
            {
                CurrentStage = level;

                World.Clear();

                mmx.SetLevel(level, point, objLoad, tileLoad, palLoad);

                mmx.LoadLevel();
                mmx.LoadEventsToEngine();
                mmx.LoadToWorld(false);

                mmx.LoadBackground();
                mmx.LoadToWorld(true);

                World.Tessellate();

                if (romLoaded)
                    mmx.UpdateVRAMCache();

                World.Tessellate();
            }
            else
            {
                mmx.SetLevel(level, point, objLoad, tileLoad, palLoad);
                mmx.LoadTilesAndPalettes();
                mmx.LoadPalette(false);
                mmx.LoadPalette(true);
                mmx.RefreshMapCache(false);
                mmx.RefreshMapCache(true);
            }
            if (customLevel != null)
                SetPackageResources(new(objLoad, tileLoad, palLoad));
            if (foregroundMapState != null)
                World.ForegroundLayout.RestoreMapChanges(foregroundMapState);
            if (backgroundMapState != null)
                World.BackgroundLayout.RestoreMapChanges(backgroundMapState);
        }

        if (managerState != null)
        {
            (GameManager ?? throw new InvalidDataException("A game manager is required to restore session state.")).RestoreState(managerState);
            customLevel?.RefreshInventoryPalette(this);
        }
        Entities.Deserialize(serializer);
        if (!originalCombatStats)
            foreach (var entity in Entities)
                if (entity is Enemy enemy)
                    enemy.RestoreLegacyCombatStats();

        RNG.Deserialize(serializer);

        lastLives = serializer.ReadInt();
        respawning = serializer.ReadBool();

        lastPlayerOrigin = serializer.ReadVector();
        lastPlayerVelocity = serializer.ReadVector();
        lastCameraLeftTop = serializer.ReadVector();

        var entries = new List<PrecachedSound>();
        var entriesByName = new HashSet<string>();
        var entriesByFileName = new HashSet<string>();

        int soundStreamCount = serializer.ReadInt();
        for (int i = 0; i < soundStreamCount; i++)
        {
            int nameCount = serializer.ReadInt();
            var names = new string[nameCount];

            for (int j = 0; j < nameCount; j++)
            {
                string name = serializer.ReadString(false);
                names[j] = name;
            }

            string path = ResolveSavedSoundPath(serializer.ReadString(false), names);

            var entry = new PrecachedSound(path, names);
            entries.Add(entry);

            foreach (var name in names)
                entriesByName.Add(name);

            entriesByFileName.Add(path);
        }

        foreach (var (names, path, format) in entries)
            foreach (var name in names)
                PrecacheSound(name, path);

        // TODO : The folowwing serialization & deserialization code for palettes and sprite sheets may crash the program.
        // Please fix it in future to make full serialization for palettes and sprite sheets as accurate as the same method used for the sounds above. 

        var precachedSoundPaths = new List<string>(precachedSoundsByFileName.Keys);
        foreach (var path in precachedSoundPaths)
        {
            int index = precachedSoundsByFileName[path];
            var sound = precachedSounds[index];
            if (!entriesByFileName.Contains(path))
            {
                precachedSoundsByFileName.Remove(path);

                foreach (var name in sound.Names)
                    precachedSoundsByName.Remove(name);

                precachedSounds[index] = null;
                sound.Dispose();
            }
        }

        var precachedSoundNames = new List<string>(precachedSoundsByName.Keys);
        foreach (var name in precachedSoundNames)
        {
            int index = precachedSoundsByName[name];
            var sound = precachedSounds[index];
            if (!entriesByName.Contains(name))
            {
                precachedSoundsByName.Remove(name);
                sound.RemoveName(name);
            }
        }

        RestoreSoundChannels(serializer);

        int paletteCount = serializer.ReadInt();
        var paletteNames = new HashSet<string>();
        for (int i = 0; i < paletteCount; i++)
        {
            string name = serializer.ReadString(false);
            paletteNames.Add(name);
        }

        var precachedPaletteNames = new List<string>(precachedPalettesByName.Keys);
        foreach (var name in precachedPaletteNames)
        {
            int index = precachedPalettesByName[name];
            var palette = precachedPalettes[index];
            if (!paletteNames.Contains(name))
            {
                precachedPalettesByName.Remove(name);
                precachedPalettes[index] = null;
                palette.Dispose();
            }
        }

        int spriteSheetCount = serializer.ReadInt();
        var spriteSheetNames = new HashSet<string>();
        for (int i = 0; i < spriteSheetCount; i++)
        {
            string name = serializer.ReadString(false);
            spriteSheetNames.Add(name);
        }

        var precachedSpriteSheetNames = new List<string>(spriteSheetsByName.Keys);
        foreach (var name in precachedSpriteSheetNames)
        {
            int index = spriteSheetsByName[name];
            var spriteSheet = spriteSheets[index];
            if (!spriteSheetNames.Contains(name))
            {
                spriteSheetsByName.Remove(name);
                spriteAnimationSources.Remove(name);
                spriteSheets[index] = null;
                spriteSheet.Dispose();
            }
        }

        var precacheActions = new Dictionary<string, PrecacheAction>();
        var actionsToCall = new List<PrecacheAction>();
        int precacheActionCount = serializer.ReadInt();
        for (int i = 0; i < precacheActionCount; i++)
        {
            string typeName = serializer.ReadString(false);
            var action = new PrecacheAction(serializer);
            typeName = action.Type.AssemblyQualifiedName;
            precacheActions.Add(typeName, action);
            if (this.precacheActions.TryAdd(typeName, action))
            {
                action.Reset(false);
                actionsToCall.Add(action);
            }
        }

        var typeNames = new List<string>(this.precacheActions.Keys);
        foreach (var typeName in typeNames)
        {
            if (!precacheActions.ContainsKey(typeName))
                this.precacheActions.Remove(typeName);
        }

        foreach (var action in actionsToCall)
            action.Call();

        entityClasses.Clear();
        int classCount = serializer.ReadInt();
        for (int i = 0; i < classCount; i++)
        {
            string className = serializer.ReadString();
            var type = serializer.ReadType();
            entityClasses.Add(className, type);
        }

        entityInputs.Clear();
        int inputCount = serializer.ReadInt();
        for (int i = 0; i < inputCount; i++)
        {
            var type = serializer.ReadType();
            string inputName = serializer.ReadString();
            var method = serializer.ReadMethodInfo(type);
            entityInputs.Add((type, inputName), method);
        }

        entityOutputs.Clear();
        int outputCount = serializer.ReadInt();
        for (int i = 0; i < outputCount; i++)
        {
            var type = serializer.ReadType();
            string inputName = serializer.ReadString();
            var @event = serializer.ReadEventInfo(type);
            entityOutputs.Add((type, inputName), @event);
        }

        partition.Deserialize(serializer);

        checkpoints.Clear();
        int checkpointCount = serializer.ReadInt();
        for (int i = 0; i < checkpointCount; i++)
        {
            var checkpoint = serializer.ReadEntityReference<Checkpoint>();
            checkpoints.Add(checkpoint);
        }

        int checkPointIndex = serializer.ReadInt();
        currentCheckpoint = checkPointIndex != -1 ? checkpoints[checkPointIndex] : null;

        cameraConstraints.Clear();
        int constraintCount = serializer.ReadInt();
        for (int i = 0; i < constraintCount; i++)
        {
            var constraint = serializer.ReadVector();
            cameraConstraints.Add(constraint);
        }

        HealthCapacity = serializer.ReadFixedSingle();
        CameraConstraintsOrigin = serializer.ReadVector();
        CameraConstraintsBox = serializer.ReadBox();

        gameOver = serializer.ReadBool();
        paused = serializer.ReadBool();

        ConfigureStageScale(serializer.ReadFixedSingle());

        BackgroundColor = Color.FromAbgr(serializer.ReadInt());
        Running = serializer.ReadBool();
        FrameCounter = serializer.ReadLong();

        aliveEntities.Deserialize(serializer);
        foreach (var placed in aliveEntities.OfType<IWorldPlacement>().Where(s => s.PlacementOrder != 0).OrderBy(s => s.PlacementOrder))
            placed.RebuildGeometry();
        spawnedEntities.Deserialize(serializer);
        removedEntities.Deserialize(serializer);

        freezingSpriteExceptions.Deserialize(serializer);

        for (int i = 0; i < sprites.Length; i++)
            sprites[i] = (List<Sprite>) serializer.ReadList<Sprite>(false);

        for (int i = 0; i < huds.Length; i++)
            huds[i] = (List<HUD>) serializer.ReadList<HUD>(false);

        camera = serializer.ReadEntityReference<Camera>();
        player = serializer.ReadEntityReference<Player>();
        hp = serializer.ReadEntityReference<PlayerHealthHUD>();
        readyHUD = serializer.ReadEntityReference<ReadyHUD>();
        boss = serializer.ReadEntityReference<Boss>();

        FadingControl.Deserialize(serializer);
        World.ForegroundLayout.FadingControl.Deserialize(serializer);
        World.BackgroundLayout.FadingControl.Deserialize(serializer);

        FadingOSTLevel = serializer.ReadFloat();
        FadingOSTInitialVolume = serializer.ReadFloat();
        FadingOSTVolume = serializer.ReadFloat();
        FadingOST = serializer.ReadBool();
        FadeInOST = serializer.ReadBool();
        FadingOSTFrames = serializer.ReadLong();
        FadingOSTTick = serializer.ReadLong();
        serializer.DeserializeProperty(nameof(OnFadingOSTComplete), typeof(BaseEngine), this);
        SpawningBlackScreen = serializer.ReadBool();
        SpawningBlackScreenFrameCounter = serializer.ReadInt();
        DyingEffectActive = serializer.ReadBool();
        DyingEffectFrameCounter = serializer.ReadInt();
        Freezing = serializer.ReadBool();
        FreezingFrames = serializer.ReadInt();
        serializer.DeserializeProperty(nameof(OnFreezeComplete), typeof(BaseEngine), this);
        FreezeFrameCounter = serializer.ReadInt();
        FreezingFrameCounter = serializer.ReadInt();
        FreezingSprites = serializer.ReadBool();
        FreezingSpritesFrames = serializer.ReadInt();
        FreezingSpritesFrameCounter = serializer.ReadInt();
        serializer.DeserializeProperty(nameof(OnFreezeSpritesComplete), typeof(BaseEngine), this);
        serializer.DeserializeProperty(nameof(DelayedAction), typeof(BaseEngine), this);
        DelayedActionFrames = serializer.ReadInt();
        DelayedActionFrameCounter = serializer.ReadInt();
        BossBattle = serializer.ReadBool();
        BossIntroducing = serializer.ReadBool();

        string stageLayoutsState = null;
        string consoleState = null, outputState = null, pauseMenuState = null, armorRuntimeState = null, busterRuntimeState = null, busterTrailState = null, techniqueRuntimeState = null, chargeAudioState = null, godRecoveryState = null;
        string transferState = null, ambientAudioState = null;
        LevelPaletteSnapshot savedPalettes = null;
        string terrainVariant = null;
        int restoredSceneBrightness = 15;
        while (reader.BaseStream.CanSeek && reader.BaseStream.Position < reader.BaseStream.Length)
        {
            string extension = serializer.ReadString(false), payload = serializer.ReadString(false);
            if (extension == "xsharp-x1-transfers:v1")
                transferState = payload;
            else if (extension == "xsharp-stage-layouts:v1")
                stageLayoutsState = payload;
            else if (extension == "xsharp-console:v1")
                consoleState = payload;
            else if (extension == "xsharp-player-armor:v1")
                armorRuntimeState = payload;
            else if (extension == "xsharp-player-buster:v1")
                busterRuntimeState = payload;
            else if (extension == "xsharp-player-techniques:v1")
                techniqueRuntimeState = payload;
            else if (extension == "xsharp-player-god-recovery:v1")
                godRecoveryState = payload;
            else if (extension == "xsharp-buster-charge-audio:v1")
                chargeAudioState = payload;
            else if (extension == "xsharp-ambient-audio:v1")
                ambientAudioState = payload;
            else if (extension == "xsharp-buster-trails:v1")
                busterTrailState = payload;
            else if (extension == LevelPaletteSnapshot.Extension)
                savedPalettes = LevelPaletteSnapshot.Read(payload);
            else if (extension == JsonLevelLoader.TerrainVariantExtension && terrainVariant == null && customLevel != null)
                terrainVariant = payload;
            else if (extension == "xsharp-outputs:v1")
                outputState = payload;
            else if (extension is "xsharp-pause-menu:v1" or "xsharp-pause-menu:v2" or "xsharp-pause-menu:v3" or "xsharp-pause-menu:v4" or "xsharp-pause-menu:v5" or "xsharp-pause-menu:v6" or "xsharp-pause-menu:v7" or "xsharp-pause-menu:v8")
                pauseMenuState = payload;
            else if (extension == "xsharp-scene-brightness:v1" && int.TryParse(payload, System.Globalization.NumberStyles.None,
                System.Globalization.CultureInfo.InvariantCulture, out var intensity) && intensity is >= 0 and <= 15)
                restoredSceneBrightness = intensity;
            else
                throw new InvalidDataException("Unknown save-state extension.");
        }

        customLevel?.RestoreTerrainVariant(this, terrainVariant);
        serializer.Resolve();
        foreach (var listener in Entities.OfType<IEntitySnapshotListener>())
            listener.OnSnapshotRestored();
        RestorePlayerArmorRuntime(armorRuntimeState);
        RestorePlayerBusterRuntime(busterRuntimeState);
        RestoreBusterChargeSoundRuntime(chargeAudioState);
        RestoreAmbientAudio(ambientAudioState);
        RestorePlayerTechniqueRuntime(techniqueRuntimeState);
        RestorePlayerGodRecoveryRuntime(godRecoveryState);
        RestoreNativeBusterTrails(busterTrailState);
        SceneBrightness = restoredSceneBrightness;
        RestoreX1Transfers(transferState);
        if (pauseMenuState != null)
            RestoreNativePauseMenuSnapshot(pauseMenuState);
        else
        {
            nativePauseController.Open(0);
            nativePauseMusic.Reset();
            ApplyNativePauseMusicGain();
        }
        if (Player != null)
            Player.StingCloak = Entities.OfType<X1ChameleonStingWeapon>().FirstOrDefault(w =>
                w.Charged && w.Alive && !w.MarkedToRemove && w.PlayerOwner == Player);
        if (stageLayoutsState != null)
        {
            // Restoring an embedded level loads the map first, which installs
            // gameplay layouts and callbacks absent from the post-stage save.
            if (Player == null && Entities.OfType<X1PasswordHUD>().Any())
            {
                UnloadLevelLogic();
                liveStage?.Clear();
            }
            RestoreStageLayouts(stageLayoutsState);
        }
        if (consoleState != null)
            RestoreConsoleSnapshot(consoleState);
        if (outputState != null)
            LevelOutputs.Restore(outputState);
        else
        {
            if (levelOutputSystem != null)
            {
                levelOutputSystem.ResetSession();
                levelOutputSystem.Bind();
            }
        }
        // A state may remove cached clips, so rebuild bank aliases before resuming playback.
        var nativeContexts = nativeSoundPlayback?.GetKnownContexts();
        nativeSoundPlayback = null;
        if (nativeContexts != null)
            foreach (var (game, context) in nativeContexts)
                PrecacheNativeSoundContext(game, context);
        CompleteLevelPrecache();
        savedPalettes?.Apply(this);
        RestoreX2DefeatTiles(savedPalettes);
    }

    public void Serialize(BinaryWriter writer)
    {
        using var serializer = new EngineBinarySerializer(writer);
        serializer.WriteSnapshotHeader();

        if (LOAD_ROM)
        {
            // In the Sandbox, Custom is a selectable bundle. Omitting it
            // would inherit whichever game happened to be active at load time.
            if (AllowPlayerProfileSwitching || PlayerProfile != XSharp.Engine.Players.PlayerProfile.Custom)
            {
                serializer.WriteString("xsharp-state:player-v6", false);
                serializer.WriteValue(typeof(XSharp.Engine.Players.PlayerProfile), PlayerProfile);
                serializer.WriteValue(typeof(PlayerPhysicsProfile), PlayerPhysics);
                serializer.WriteBool(explicitPlayerPhysics);
            }
            if (PlayerProfile != XSharp.Engine.Players.PlayerProfile.Custom || PlayerBuster != XSharp.Engine.Players.BusterProfile.Custom || CommonAudio != XSharp.Engine.Players.CommonAudioProfile.Custom)
            {
                serializer.WriteString("xsharp-state:profiles-v5", false);
                serializer.WriteValue(typeof(XSharp.Engine.Players.BusterProfile), PlayerBuster);
                serializer.WriteValue(typeof(XSharp.Engine.Players.CommonAudioProfile), CommonAudio);
            }
            serializer.WriteString("xsharp-state:terrain-v4", false);
            serializer.WriteString(World.ForegroundLayout.CaptureMapChanges(), false);
            serializer.WriteString(World.BackgroundLayout.CaptureMapChanges(), false);
            serializer.WriteString(GameManager != null ? "xsharp-state:session-v3" : CombatStateHeader, false);
            if (GameManager != null)
                serializer.WriteString(GameManager.CaptureState(), false);
            serializer.WriteString(customLevel != null ? customLevelPath != null ? CurrentLevelDefinition.FileStateReference : "xsharp-asset:" + CurrentLevelDefinition.Id : ROMPath, false);
            serializer.WriteUShort(CurrentStage);
            serializer.WriteUShort(customLevel != null ? CurrentCheckpoint?.Point ?? customCheckpoint : mmx.Point);
            serializer.WriteInt(customLevel != null ? CurrentResourceState.ObjectTile : mmx.ObjLoad);
            serializer.WriteInt(customLevel != null ? CurrentResourceState.BackgroundTile : mmx.TileLoad);
            serializer.WriteInt(customLevel != null ? CurrentResourceState.Palette : mmx.PalLoad);
        }

        Entities.Serialize(serializer);

        RNG.Serialize(serializer);

        serializer.WriteInt(lastLives);
        serializer.WriteBool(respawning);

        serializer.WriteVector(lastPlayerOrigin);
        serializer.WriteVector(lastPlayerVelocity);
        serializer.WriteVector(lastCameraLeftTop);

        int precachedSoundCount = 0;
        foreach (var sound in precachedSounds)
        {
            if (sound != null)
                precachedSoundCount++;
        }

        serializer.WriteInt(precachedSoundCount);
        foreach (var sound in precachedSounds)
        {
            if (sound != null)
            {
                serializer.WriteInt(sound.Names.Count);
                foreach (var name in sound.Names)
                    serializer.WriteString(name, false);

                serializer.WriteString(sound.RelativePath, false);
            }
        }

        foreach (var channel in soundChannels)
            channel.Serialize(serializer);

        serializer.WriteInt(precachedPalettesByName.Count);
        foreach (var kv in precachedPalettesByName)
        {
            string name = kv.Key;
            serializer.WriteString(name, false);
        }

        serializer.WriteInt(spriteSheetsByName.Count);
        foreach (var kv in spriteSheetsByName)
        {
            string name = kv.Key;
            serializer.WriteString(name, false);
        }

        serializer.WriteInt(precacheActions.Count);
        foreach (var kv in precacheActions)
        {
            var typeName = kv.Key;
            var action = kv.Value;

            serializer.WriteString(typeName, false);
            action.Serialize(serializer);
        }

        serializer.WriteInt(entityClasses.Count);
        foreach (var kv in entityClasses)
        {
            string className = kv.Key;
            var type = kv.Value;

            serializer.WriteString(className);
            serializer.WriteType(type);
        }

        serializer.WriteInt(entityInputs.Count);
        foreach (var kv in entityInputs)
        {
            var key = kv.Key;
            var type = key.type;
            string inputName = key.inputName;
            var method = kv.Value;

            serializer.WriteType(type);
            serializer.WriteString(inputName);
            serializer.WriteMethodInfo(method, false, false);
        }

        serializer.WriteInt(entityOutputs.Count);
        foreach (var kv in entityOutputs)
        {
            var key = kv.Key;
            var type = key.type;
            string inputName = key.outputName;
            var @event = kv.Value;

            serializer.WriteType(type);
            serializer.WriteString(inputName);
            serializer.WriteEventInfo(@event, false);
        }

        partition.Serialize(serializer);

        serializer.WriteInt(checkpoints.Count);
        foreach (var checkpoint in checkpoints)
            serializer.WriteEntityReference(checkpoint);

        serializer.WriteInt(CurrentCheckpoint != null ? CurrentCheckpoint.Point : -1);

        serializer.WriteInt(cameraConstraints.Count);
        foreach (var constraint in cameraConstraints)
            serializer.WriteVector(constraint);

        serializer.WriteFixedSingle(HealthCapacity);
        serializer.WriteVector(CameraConstraintsOrigin);
        serializer.WriteBox(CameraConstraintsBox);

        serializer.WriteBool(gameOver);
        serializer.WriteBool(paused);

        // Keep existing states portable to hosts using the legacy projection.
        serializer.WriteFixedSingle(UsesNativeStageSize ? DEFAULT_DRAW_SCALE : DrawScale);

        serializer.WriteInt(BackgroundColor.ToAbgr());
        serializer.WriteBool(Running);
        serializer.WriteLong(FrameCounter);

        aliveEntities.Serialize(serializer);
        spawnedEntities.Serialize(serializer);
        removedEntities.Serialize(serializer);

        freezingSpriteExceptions.Serialize(serializer);

        foreach (var spriteLayer in sprites)
            serializer.WriteList<Sprite>(spriteLayer, false);

        foreach (var hudLayer in huds)
            serializer.WriteList<HUD>(hudLayer, false);

        serializer.WriteEntityReference(camera);
        serializer.WriteEntityReference(player);
        serializer.WriteEntityReference(hp);
        serializer.WriteEntityReference(readyHUD);
        serializer.WriteEntityReference(boss);

        FadingControl.Serialize(serializer);
        World.ForegroundLayout.FadingControl.Serialize(serializer);
        World.BackgroundLayout.FadingControl.Serialize(serializer);

        serializer.WriteFloat(FadingOSTLevel);
        serializer.WriteFloat(FadingOSTInitialVolume);
        serializer.WriteFloat(FadingOSTVolume);
        serializer.WriteBool(FadingOST);
        serializer.WriteBool(FadeInOST);
        serializer.WriteLong(FadingOSTFrames);
        serializer.WriteLong(FadingOSTTick);
        serializer.WriteDelegate(OnFadingOSTComplete);
        serializer.WriteBool(SpawningBlackScreen);
        serializer.WriteInt(SpawningBlackScreenFrameCounter);
        serializer.WriteBool(DyingEffectActive);
        serializer.WriteInt(DyingEffectFrameCounter);
        serializer.WriteBool(Freezing);
        serializer.WriteInt(FreezingFrames);
        serializer.WriteDelegate(OnFreezeComplete);
        serializer.WriteInt(FreezeFrameCounter);
        serializer.WriteInt(FreezingFrameCounter);
        serializer.WriteBool(FreezingSprites);
        serializer.WriteInt(FreezingSpritesFrames);
        serializer.WriteInt(FreezingSpritesFrameCounter);
        serializer.WriteDelegate(OnFreezeSpritesComplete);
        serializer.WriteDelegate(DelayedAction);
        serializer.WriteInt(DelayedActionFrames);
        serializer.WriteInt(DelayedActionFrameCounter);
        serializer.WriteBool(BossBattle);
        serializer.WriteBool(BossIntroducing);

        if (developerConsole != null)
        {
            serializer.WriteString("xsharp-console:v1", false);
            serializer.WriteString(CaptureConsoleSnapshot(), false);
        }
        if (levelOutputSystem?.HasState == true)
        {
            serializer.WriteString("xsharp-outputs:v1", false);
            serializer.WriteString(levelOutputSystem.Capture(), false);
        }
        if (CaptureStageLayouts() is { } stageLayouts)
        {
            serializer.WriteString("xsharp-stage-layouts:v1", false);
            serializer.WriteString(stageLayouts, false);
        }
        if (CaptureNativePauseMenuSnapshot() is { } nativeMenuState)
        {
            serializer.WriteString("xsharp-pause-menu:v8", false);
            serializer.WriteString(nativeMenuState, false);
        }
        if (CaptureX1Transfers() is { } transferState)
        {
            serializer.WriteString("xsharp-x1-transfers:v1", false);
            serializer.WriteString(transferState, false);
        }
        if (SceneBrightness != 15)
        {
            serializer.WriteString("xsharp-scene-brightness:v1", false);
            serializer.WriteString(SceneBrightness.ToString(System.Globalization.CultureInfo.InvariantCulture), false);
        }
        if (customLevel?.TerrainVariant is { } terrainVariant)
        {
            serializer.WriteString(JsonLevelLoader.TerrainVariantExtension, false);
            serializer.WriteString(terrainVariant, false);
        }
        if (LevelPaletteSnapshot.Capture(this) is { } savedPalettes)
        {
            serializer.WriteString(LevelPaletteSnapshot.Extension, false);
            serializer.WriteString(savedPalettes.Serialize(), false);
        }
        if (CapturePlayerArmorRuntime() is { } armorRuntimeState)
        {
            serializer.WriteString("xsharp-player-armor:v1", false);
            serializer.WriteString(armorRuntimeState, false);
        }
        if (CapturePlayerBusterRuntime() is { } busterRuntimeState)
        {
            serializer.WriteString("xsharp-player-buster:v1", false);
            serializer.WriteString(busterRuntimeState, false);
        }
        if (CaptureAmbientAudio() is { } ambientAudioState)
        {
            serializer.WriteString("xsharp-ambient-audio:v1", false);
            serializer.WriteString(ambientAudioState, false);
        }
        if (CaptureBusterChargeSoundRuntime() is { } chargeAudioState)
        {
            serializer.WriteString("xsharp-buster-charge-audio:v1", false);
            serializer.WriteString(chargeAudioState, false);
        }
        if (CapturePlayerTechniqueRuntime() is { } techniqueRuntimeState)
        {
            serializer.WriteString("xsharp-player-techniques:v1", false);
            serializer.WriteString(techniqueRuntimeState, false);
        }

        if (CaptureNativeBusterTrails() is { } busterTrailState)
        {
            serializer.WriteString("xsharp-buster-trails:v1", false);
            serializer.WriteString(busterTrailState, false);
        }
        if (CapturePlayerGodRecoveryRuntime() is { } godRecoveryState)
        {
            serializer.WriteString("xsharp-player-god-recovery:v1", false);
            serializer.WriteString(godRecoveryState, false);
        }
        writer.Flush();
    }

    public void LoadState(int slot = -1)
    {
        using var gameplayScope = BeginGameplayLoad();
        // Protect all user-facing entry points, including F7 and host calls.
        // Demo snapshots use IDemoStateHost.RestoreDemoState independently.
        if (!Console.Cheats)
        {
            ShowInfoMessage("Can't load a state without sv_cheats 1.", severity: EngineLogSeverity.Warning);
            return;
        }
        if (Demo.Active)
        {
            ShowInfoMessage("Stop the active demo before loading a state.", severity: EngineLogSeverity.Warning);
            return;
        }
        if (slot == -1)
            slot = CurrentSaveSlot;

        try
        {
            byte[] state;
            try
            {
                state = File.ReadAllBytes(Path.Combine("sstates", $"state.{slot}"));
            }
            catch (Exception e) when (e is FileNotFoundException or DirectoryNotFoundException)
            {
                ShowInfoMessage($"Save slot #{slot} is empty.", severity: EngineLogSeverity.Warning);
                return;
            }
            var stateHost = (IDemoStateHost)this;
            XSharp.Serialization.SnapshotIO.Restore(state, stateHost.CaptureDemoState, stateHost.RestoreDemoState);
            // A demo rewind and a rollback must resume the exact saved deadlines.
            NotifyUserStateLoaded();

            ShowInfoMessage($"State #{slot} loaded.");
        }
        catch (Exception e)
        {
            ShowInfoMessage($"Error on loading state #{slot}: {e.Message}", severity: EngineLogSeverity.Error);
        }
    }

    public void SaveState(int slot = -1)
    {
        if (slot == -1)
            slot = CurrentSaveSlot;

        try
        {
            string fileName = Path.Combine("sstates", $"state.{slot}");
            Directory.CreateDirectory(Path.GetDirectoryName(fileName));
            XSharp.Serialization.SnapshotIO.Save(fileName, stream =>
            {
                using var writer = new BinaryWriter(stream, System.Text.Encoding.UTF8, true);
                Serialize(writer);
            });

            ShowInfoMessage($"State #{slot} saved.");
        }
        catch (Exception e)
        {
            ShowInfoMessage($"Error on saving state #{slot}: {e.Message}", severity: EngineLogSeverity.Error);
        }
    }

    public EntityReference<ChangeDynamicPropertyTrigger> AddChangeDynamicPropertyTrigger(Vector origin, DynamicProperty prop, int forward, int backward, SplitterTriggerOrientation orientation)
        => AddChangeDynamicPropertyTrigger(origin, prop, forward, backward, orientation, false);

    internal EntityReference<ChangeDynamicPropertyTrigger> AddChangeDynamicPropertyTrigger(Vector origin, DynamicProperty prop,
        int forward, int backward, SplitterTriggerOrientation orientation, bool streamWithCamera)
    {
        ChangeDynamicPropertyTrigger trigger = Entities.Create<ChangeDynamicPropertyTrigger>(new
        {
            Origin = origin,
            Hitbox = (origin, (-SCREEN_WIDTH * 0.5, -SCREEN_HEIGHT * 0.5), (SCREEN_WIDTH * 0.5, SCREEN_HEIGHT * 0.5)),
            Property = prop,
            Forward = forward,
            Backward = backward,
            Orientation = orientation,
            KillOnOffscreen = streamWithCamera
        });

        if (streamWithCamera)
            trigger.Place(false);
        else
            trigger.Spawn();
        return Entities.GetReferenceTo(trigger);
    }

    public EntityReference<Checkpoint> AddCheckpoint(ushort index, Box boundingBox, Vector characterPos, Vector cameraPos, Vector backgroundPos, Vector forceBackground, uint scroll, byte teleportCollisionDelay = 0) =>
        AddCheckpoint(index, boundingBox, characterPos, cameraPos, backgroundPos, forceBackground, scroll, teleportCollisionDelay, false);

    public EntityReference<Checkpoint> AddCheckpoint(ushort index, Box boundingBox, Vector characterPos, Vector cameraPos, Vector backgroundPos, Vector forceBackground, uint scroll, byte teleportCollisionDelay, bool facesLeft)
    {
        Checkpoint checkpoint = Entities.Create<Checkpoint>(new
        {
            Point = index,
            boundingBox.Origin,
            Hitbox = boundingBox,
            CharacterPos = characterPos,
            CameraPos = cameraPos,
            BackgroundPos = backgroundPos,
            ForceBackground = forceBackground,
            Scroll = scroll,
            TeleportCollisionDelay = teleportCollisionDelay,
            FacesLeft = facesLeft
        });

        checkpoints.Add(checkpoint);
        checkpoint.Spawn();
        return Entities.GetReferenceTo(checkpoint);
    }

    // The native marker only advances the respawn index. Camera and graphics changes have their own events.
    public void RecordRespawnCheckpoint(Checkpoint checkpoint) => currentCheckpoint = Entities.GetReferenceTo(checkpoint);

    public EntityReference<CheckpointTriggerOnce> AddCheckpointTrigger(ushort index, Vector origin)
        => AddCheckpointTrigger(index, origin, CheckpointActivation.Touch);

    internal EntityReference<CheckpointTriggerOnce> AddCheckpointTrigger(ushort index, Vector origin, CheckpointActivation activation)
    {
        CheckpointTriggerOnce trigger = Entities.Create<CheckpointTriggerOnce>(new
        {
            Origin = origin,
            Hitbox = (origin, (0, -SCREEN_HEIGHT * 0.5), (SCREEN_WIDTH * 0.5, SCREEN_HEIGHT * 0.5)),
            Checkpoint = (Checkpoint) checkpoints[index]
        });

        if (activation == CheckpointActivation.Touch)
            trigger.Spawn();
        else
        {
            trigger.Activation = activation;
            trigger.KillOnOffscreen = true;
            trigger.Place(false);
        }
        return Entities.GetReferenceTo(trigger);
    }

    private VileFloor AddVileFloor(Vector origin, int section)
    {
        VileFloor floor = Entities.Create<VileFloor>(new { Origin = origin });
        floor.ConfigureSection(section);
        floor.Place(respawnable: false);
        return floor;
    }

    private VileCountdown AddVileCountdown(Vector origin)
    {
        VileCountdown timer = Entities.Create<VileCountdown>(new { Origin = origin });
        timer.Place(respawnable: false);
        return timer;
    }

    private VileLift AddVileLift(Vector origin, int shaft)
    {
        // $06:C532 replaces the event X coordinate with the center of the shaft.
        VileLift lift = Entities.Create<VileLift>(new { Origin = origin, ShaftCenter = shaft == 0 ? 1152 : 3712 });
        lift.Place();
        return lift;
    }

    private X3RideArmorFloor AddX3RideArmorFloor(Vector origin)
    {
        X3RideArmorFloor floor = Entities.Create<X3RideArmorFloor>(new { Origin = origin });
        floor.Place(respawnable: false);
        return floor;
    }

    internal void UpdateX3Propellers(int page) => customLevel?.UpdatePropellerTiles(this, page);

    internal void UpdateDopplerTiles(byte program, int page) => customLevel?.UpdateDopplerTiles(this, program, page);

    private X3PropellerTransfer AddX3Propellers(Vector origin, byte program = 0)
    {
        X3PropellerTransfer transfer = Entities.Create<X3PropellerTransfer>(new { Origin = origin, Program = program });
        transfer.Place();
        return transfer;
    }

    private X3GravityWellPlatform AddX3GravityWellPlatform(Vector origin)
    {
        X3GravityWellPlatform platform = Entities.Create<X3GravityWellPlatform>(new { Origin = origin });
        platform.Place();
        return platform;
    }

    private ShaftLift AddShaftLift(Vector origin, bool beetle)
    {
        ShaftLift lift = Entities.Create<ShaftLift>(new { Origin = origin, Beetle = beetle });
        lift.Place();
        return lift;
    }

    private VerticalLift AddVerticalLift(Vector origin, ushort placement)
    {
        int route = placement & 0x7F;
        VerticalLift lift = Entities.Create<VerticalLift>(new
        {
            Origin = origin,
            Travel = XSharp.Engine.Parity.X3VerticalLiftControl.Travel(route),
            Narrow = CurrentLevel == 1,
            RequiresProgress = route == 4
        });
        lift.Place();
        return lift;
    }

    public Sprite AddObjectEvent(ushort id, ushort subid, Vector origin)
    {
        if (ENABLE_ENEMIES && Content.TryCreate(CurrentGame, id, this, subid, origin, out var contentEntity))
            return contentEntity;
        return !ENABLE_ENEMIES && id != 0x2
            ? null
            : id switch
            {
                0x01 when CurrentGame == XSharp.Engine.Content.OriginalGame.X1 => AddHoganmer(subid, origin),
                0x02 when CurrentGame == XSharp.Engine.Content.OriginalGame.X1 => AddChillPenguin(origin),
                0x03 when CurrentGame == XSharp.Engine.Content.OriginalGame.X1 => AddThunderSlimer(subid, origin),
                0x04 when CurrentGame == XSharp.Engine.Content.OriginalGame.X1 => AddFlammingle(subid, origin),
                0x05 when CurrentGame == XSharp.Engine.Content.OriginalGame.X1 => AddBoomerKuwanger(origin),
                0x05 when CurrentGame == XSharp.Engine.Content.OriginalGame.X3 && subid == 0 => AddShaftLift(origin, beetle: false),
                0x19 when CurrentGame == XSharp.Engine.Content.OriginalGame.X3 && subid == 0x11 => AddShaftLift(origin, beetle: true),
                0x06 when CurrentGame == XSharp.Engine.Content.OriginalGame.X1 => AddPlanty(subid, origin),
                0x07 when CurrentGame == XSharp.Engine.Content.OriginalGame.X1 => AddLaunchOctupus(subid, origin),
                0x09 when CurrentGame == XSharp.Engine.Content.OriginalGame.X2 => null, // Scriver belongs to the optional X2 enemies module.
                0x64 or 0x66 when CurrentGame == XSharp.Engine.Content.OriginalGame.X2 => AddNativeX2Breakable(origin, id, subid),
                0x0A when CurrentGame == XSharp.Engine.Content.OriginalGame.X1 => AddStingChameleon(subid, origin),
                0x0B when CurrentGame == XSharp.Engine.Content.OriginalGame.X1 => AddAxeMax(subid, origin),
                0x0C when CurrentGame == XSharp.Engine.Content.OriginalGame.X1 => AddFlameMammoth(origin),
                0x0D when CurrentGame == XSharp.Engine.Content.OriginalGame.X1 => AddRushRoader(subid, origin),
                0x0F when CurrentGame == XSharp.Engine.Content.OriginalGame.X1 => AddCrusher(subid, origin),
                0x10 when CurrentGame == XSharp.Engine.Content.OriginalGame.X1 => null, // Sine Faller belongs to the optional X1 enemies module.
                0x11 when CurrentGame == XSharp.Engine.Content.OriginalGame.X1 => AddRoadAttacker(subid, origin),
                0x13 when CurrentGame == XSharp.Engine.Content.OriginalGame.X1 => AddDodgeBlaster(subid, origin),
                0x14 when CurrentGame == XSharp.Engine.Content.OriginalGame.X1 => AddArmoredArmadillo(subid, origin),
                0x15 when CurrentGame == XSharp.Engine.Content.OriginalGame.X1 => AddSpiky(subid, origin),
                0x16 when CurrentGame == XSharp.Engine.Content.OriginalGame.X1 => AddHoverPlatform(subid, origin),
                0x17 when CurrentGame == XSharp.Engine.Content.OriginalGame.X1 => AddTurnCannon(subid, origin),
                0x19 when CurrentGame == XSharp.Engine.Content.OriginalGame.X1 => AddBombBeen(subid, origin),
                0x1D when CurrentGame == XSharp.Engine.Content.OriginalGame.X1 => AddGulpfer(subid, origin),
                0x1E when CurrentGame == XSharp.Engine.Content.OriginalGame.X1 => AddMadPecker(subid, origin),
                0x20 when CurrentGame == XSharp.Engine.Content.OriginalGame.X1 => AddAmenhopper(subid, origin),
                0x22 when CurrentGame == XSharp.Engine.Content.OriginalGame.X1 => AddBeeBlader(subid, origin),
                0x02 when CurrentGame == XSharp.Engine.Content.OriginalGame.X3 && CurrentStage == 4 && subid == 0
                    => AddX3Propellers(origin),
                0x02 when CurrentGame == XSharp.Engine.Content.OriginalGame.X3 && CurrentStage == 13 && subid is 5 or 6
                    => AddX3Propellers(origin, (byte)subid),
                0x31 when CurrentGame == XSharp.Engine.Content.OriginalGame.X3 && CurrentStage == 9 && subid < 2
                    => AddVileLift(origin, subid),
                0x37 when CurrentGame == XSharp.Engine.Content.OriginalGame.X3 && CurrentStage == 5 && subid == 0
                    => AddX3GravityWellPlatform(origin),
                0x3A when CurrentGame == XSharp.Engine.Content.OriginalGame.X3 && CurrentStage == 5 && subid == 0
                    => AddX3RideArmorFloor(origin),
                0x39 when CurrentGame == XSharp.Engine.Content.OriginalGame.X3 && CurrentStage == 9 && subid < 3
                    => AddVileFloor(origin, subid),
                0x40 when CurrentGame == XSharp.Engine.Content.OriginalGame.X3 && CurrentStage == 9 && subid == 0
                    => AddVileCountdown(origin),
                0x26 when CurrentGame == XSharp.Engine.Content.OriginalGame.X3 && XSharp.Engine.Parity.X3VerticalLiftControl.IsPlacement(subid)
                    => AddVerticalLift(origin, subid),
                0x27 when CurrentGame == XSharp.Engine.Content.OriginalGame.X1 => AddBallDeVoux(subid, origin),
                0x29 when CurrentGame == XSharp.Engine.Content.OriginalGame.X1 => AddGunVolt(subid, origin),
                0x2B when CurrentGame == XSharp.Engine.Content.OriginalGame.X1 => AddMineCart(subid, origin),
                0x2C when CurrentGame == XSharp.Engine.Content.OriginalGame.X1 => AddMoleBorer(subid, origin),
                0x2C when CurrentGame == XSharp.Engine.Content.OriginalGame.X2 => AddProbe8201U(subid, origin),
                0x2D when CurrentGame == XSharp.Engine.Content.OriginalGame.X1 => AddBattonBoneG(subid, origin),
                0x2E when CurrentGame == XSharp.Engine.Content.OriginalGame.X1 => AddMetallC15(subid, origin),
                0x2F when CurrentGame == XSharp.Engine.Content.OriginalGame.X3 => AddLegacyRideArmorStation(origin),
                0x2F when CurrentGame == XSharp.Engine.Content.OriginalGame.X1 => AddArmorSoldier(subid, origin),
                0x30 when CurrentGame == XSharp.Engine.Content.OriginalGame.X1 => AddDigLabour(subid, origin),
                0x31 when CurrentGame == XSharp.Engine.Content.OriginalGame.X1 => AddSparkMandrill(subid, origin),
                0x36 when CurrentGame == XSharp.Engine.Content.OriginalGame.X1 => AddJamminger(subid, origin),
                0x37 when CurrentGame == XSharp.Engine.Content.OriginalGame.X1 => AddHotarion(subid, origin),
                0x39 when CurrentGame == XSharp.Engine.Content.OriginalGame.X1 => AddCompressor(subid, origin),
                0x3A when CurrentGame == XSharp.Engine.Content.OriginalGame.X1 => AddTombot(subid, origin),
                0x3B when CurrentGame == XSharp.Engine.Content.OriginalGame.X1 => AddLadderYadder(subid, origin),
                0x3D when CurrentGame == XSharp.Engine.Content.OriginalGame.X1 => AddBKElevator(subid, origin),
                0x40 when CurrentGame == XSharp.Engine.Content.OriginalGame.X1 => AddCoil(subid, origin),
                0x42 when CurrentGame == XSharp.Engine.Content.OriginalGame.X1 => AddRayField(subid, origin),
                0x44 when CurrentGame == XSharp.Engine.Content.OriginalGame.X1 => AddRayTrap(subid, origin),
                0x46 when CurrentGame == XSharp.Engine.Content.OriginalGame.X1 => AddMissiles(subid, origin),
                0x47 when CurrentGame == XSharp.Engine.Content.OriginalGame.X1 => AddFlamePillar(subid, origin),
                0x49 when CurrentGame == XSharp.Engine.Content.OriginalGame.X1 => AddSkyClaw(subid, origin),
                0x4C when CurrentGame == XSharp.Engine.Content.OriginalGame.X1 => AddDrippingLava(subid, origin),
                0x4D => AddCapsule(subid, origin),
                0x4F when CurrentGame == XSharp.Engine.Content.OriginalGame.X1 => AddRollingGabyoall(subid, origin),
                0x50 when CurrentGame == XSharp.Engine.Content.OriginalGame.X1 => AddDeathRogumerCannon(subid, origin),
                0x50 when CurrentGame == XSharp.Engine.Content.OriginalGame.X2 => AddBattonBoneG(subid, origin),
                0x51 when CurrentGame == XSharp.Engine.Content.OriginalGame.X1 => AddRayBit(subid, origin),
                0x53 when CurrentGame == XSharp.Engine.Content.OriginalGame.X1 => AddSnowShooter(subid, origin),
                0x54 when CurrentGame == XSharp.Engine.Content.OriginalGame.X1 => AddSnowball(subid, origin),
                0x57 when CurrentGame == XSharp.Engine.Content.OriginalGame.X1 => AddIgloo(subid, origin),
                0x59 when CurrentGame == XSharp.Engine.Content.OriginalGame.X1 => AddLiftCannon(subid, origin),
                0x5B when CurrentGame == XSharp.Engine.Content.OriginalGame.X1 => AddMegaTortoise(subid, origin),
                0x5D when CurrentGame == XSharp.Engine.Content.OriginalGame.X1 => AddRangdaBangda(subid, origin),
                0x62 when CurrentGame == XSharp.Engine.Content.OriginalGame.X1 => AddDRex(subid, origin),
                0x63 when CurrentGame == XSharp.Engine.Content.OriginalGame.X1 => null, // Bosspider belongs to the optional X1 bosses module.
                0x64 when CurrentGame == XSharp.Engine.Content.OriginalGame.X1 => AddPrisionCapsule(subid, origin),
                0x65 when CurrentGame == XSharp.Engine.Content.OriginalGame.X1 => AddJediSigma(origin),
                0x66 when CurrentGame == XSharp.Engine.Content.OriginalGame.X1 => AddVile(subid, origin),
                0x67 when CurrentGame == XSharp.Engine.Content.OriginalGame.X1 => AddRideArmorVile(subid, origin),
                _ => null
            };
    }

    private bool IsX2VictoryRoom(Player killer) =>
        CurrentGame == XSharp.Engine.Content.OriginalGame.X2 && CurrentStage <= 11 &&
        Boss is { UsesX2Defeat: true } && killer?.Physics is MegaManX2PhysicsProfile;

    private bool IsX3VictoryRoom(Player killer) =>
        CurrentGame == XSharp.Engine.Content.OriginalGame.X3 && CurrentStage <= 8 &&
        Boss is { UsesX3Defeat: true } && killer?.Physics is MegaManX3PhysicsProfile;

    private void OnBossDefeated(Boss boss, Player killer)
    {
        if (CurrentGame == XSharp.Engine.Content.OriginalGame.X1 && boss.UseX1DefeatSequence)
            RecordX1StageWeapon();

        if (IsX2VictoryRoom(killer))
        {
            // $00:990E checks player health before $1F36. Do not let the
            // campaign award this clear before the player rejects victory.
            if (!killer.Alive || killer.Dying || killer.Health <= 0 || killer.StageExitActive)
                return;
            // $00:9700..9724 latches previous acquisition at room entry.
            // The campaign callback below can grant it on this visit.
            killer.X2VictoryBypass = SkipX2VictoryPose();
        }

        // $00:9A4B latches the previous ownership flag at entry. Sample
        // before the campaign records this defeat, even on the first clear.
        if (CurrentStage != 0 && IsX3VictoryRoom(killer) && !killer.StageExitActive)
            killer.X3VictoryBypass = Demo.ImportedStart is { Game: XSharp.Engine.Content.OriginalGame.X3 }
                ? HasNativeStageExitWeapon(CurrentGame, CurrentStage)
                : X3StageCleared(CurrentStage);

        if (GameManager is { } manager)
        {
            manager.OnBossDefeated(this, killer);
            return;
        }
        BeginBossVictory(killer);
    }

    internal void BeginBossVictory(Player killer)
    {
        // The Doctor's reply replaces the stage-clear sequence in Doppler III.
        // Preserve the manager's completion callback but skip the generic
        // 390-update delay and DepartAfterVictory's celebration.
        if (CurrentGame == XSharp.Engine.Content.OriginalGame.X3 && CurrentStage == 12 &&
            Boss is { PlayStageClearMusic: false })
        {
            killer.StopMoving();
            killer.StartTeleporting(false);
            return;
        }

        if (killer.Physics.WalkToCenterAfterBossDefeat)
        {
            killer.BeginX1Victory();
            return;
        }

        // The X2 room signals after this update's player pass. The three
        // fortress fights and CF-0 also post the 480-tick request. The
        // teleporter rematches use OnRematchDefeated and never request it.
        if (IsX2VictoryRoom(killer))
        {
            killer.BeginX2Victory();
            return;
        }
        if (IsX3VictoryRoom(killer))
        {
            killer.BeginX3Victory();
            return;
        }
        killer.StopMoving();
        killer.Invincible = true;
        killer.InputLocked = true;
        killer.FaceToScreenCenter();

        // Retain the existing host music and departure policy. The room
        // timeout is independent of the player pose and departure clocks.
        if (Boss?.PlayStageClearMusic != false) PlayVictorySound();
        DoDelayedAction((int) (6.5 * 60), killer.DepartAfterVictory);
    }

    public EntityReference<CameraLockTrigger> AddCameraLockTrigger(Box boundingBox, IEnumerable<Vector> extensions)
        => AddCameraLockTrigger(boundingBox, extensions, null);

    internal EntityReference<CameraLockTrigger> AddCameraLockTrigger(Box boundingBox, IEnumerable<Vector> extensions, Vector? entryOffset)
    {
        CameraLockTrigger trigger = Entities.Create<CameraLockTrigger>(new
        {
            Origin = boundingBox.Origin + (entryOffset ?? Vector.NULL_VECTOR),
            Hitbox = boundingBox
        });

        trigger.AddConstraints(extensions);
        trigger.CameraEntryOffset = entryOffset;
        if (entryOffset.HasValue)
            trigger.Place(false);
        else
            trigger.Spawn();
        return trigger;
    }

    internal CameraConstraintRequest UpdateCameraConstraintsBox()
    {
        Box boundingBox = CameraConstraintsBox;
        FixedSingle minX = boundingBox.Left;
        FixedSingle minY = boundingBox.Top;
        FixedSingle maxX = boundingBox.Right;
        FixedSingle maxY = boundingBox.Bottom;

        CameraConstraintEdges changedEdges = CameraConstraintEdges.None;
        foreach (Vector constraint in cameraConstraints)
        {
            if (constraint.Y == 0)
            {
                if (constraint.X < 0)
                {
                    minX = CameraConstraintsOrigin.X + constraint.X;
                    changedEdges |= CameraConstraintEdges.Left;
                }
                else
                {
                    maxX = CameraConstraintsOrigin.X + constraint.X;
                    changedEdges |= CameraConstraintEdges.Right;
                }
            }
            else if (constraint.X == 0)
            {
                if (constraint.Y < 0)
                {
                    minY = CameraConstraintsOrigin.Y + constraint.Y;
                    changedEdges |= CameraConstraintEdges.Top;
                }
                else
                {
                    maxY = CameraConstraintsOrigin.Y + constraint.Y;
                    changedEdges |= CameraConstraintEdges.Bottom;
                }
            }
        }

        var request = new CameraConstraintRequest(minX, maxX, minY, maxY, changedEdges);
        CameraConstraintsBox = request.Bounds;
        return request;
    }

    public void SetCameraConstraints(Vector origin, IEnumerable<Vector> extensions)
        => SetCameraConstraints(origin, extensions, null);

    public void SetCameraConstraints(Vector origin, IEnumerable<Vector> extensions, CameraConstraintRequest? explicitLimits)
    {
        CameraConstraintsOrigin = origin;

        cameraConstraints.Clear();
        cameraConstraints.AddRange(extensions);

        CameraConstraintRequest requested = UpdateCameraConstraintsBox();
        if (explicitLimits is { } limits)
        {
            var edges = limits.ChangedEdges;
            requested = new(
                edges.HasFlag(CameraConstraintEdges.Left) ? limits.Left : requested.Left,
                edges.HasFlag(CameraConstraintEdges.Right) ? limits.Right : requested.Right,
                edges.HasFlag(CameraConstraintEdges.Top) ? limits.Top : requested.Top,
                edges.HasFlag(CameraConstraintEdges.Bottom) ? limits.Bottom : requested.Bottom,
                requested.ChangedEdges | edges);
            CameraConstraintsBox = requested.Bounds;
            // X2/01 requests equal edges at the last checkpoint. X3 can
            // write a stale far scroll behind the current minimum ($03:E297).
            // Preserve the directed request for observers, but keep a full
            // viewport available to the player in these rooms.
            const CameraConstraintEdges horizontal = CameraConstraintEdges.Left | CameraConstraintEdges.Right;
            bool fixedRoom = (edges & horizontal) == horizontal && requested.Left == requested.Right;
            bool staleRight = CurrentGame == XSharp.Engine.Content.OriginalGame.X3 &&
                (edges & horizontal) == CameraConstraintEdges.Right;
            if (Camera != null && (fixedRoom || staleRight) && requested.Right < requested.Left + Camera.Width)
                CameraConstraintsBox = new Box(requested.Left, requested.Top, Camera.Width, requested.Bottom - requested.Top);
        }
        // An optional policy may retain different effective bounds. Notify equal
        // requests too, and retain this request while observers publish their state.
        if (aliveEntities is not null)
            foreach (var observer in aliveEntities.Where(CanUpdateGameplayEntity).OfType<ICameraConstraintRequestObserver>().ToArray())
                observer.OnCameraConstraintsRequested(requested);
    }

    public void SetCameraConstraints(Vector origin, params Vector[] extensions)
    {
        SetCameraConstraints(origin, (IEnumerable<Vector>) extensions);
    }

    public void AddConstraint(Vector constraint)
    {
        cameraConstraints.Add(constraint);
    }

    public Vector GetConstraint(int index)
    {
        return cameraConstraints[index];
    }

    public bool ContainsConstraint(Vector constraint)
    {
        return cameraConstraints.Contains(constraint);
    }

    public void ClearConstraints()
    {
        cameraConstraints.Clear();
    }

    internal EntityReference<Weapon> ShootLemon(Player shooter, Vector origin, bool dashLemon, byte? originalX1GunPose = null)
    {
        if (PlayerBuster is XSharp.Engine.Players.MegaManX3BusterProfile)
            return ShootNativeX3Buster(shooter, origin, dashLemon ? (byte) 6 : (byte) 0);
        if (PlayerBuster.UseRegisteredFactories && (!PlayerBuster.SourceGame.HasValue || PlayerBuster.SourceGame == CurrentGame) && Content.TryCreatePlayerWeapon(CurrentGame, XSharp.Engine.Content.PlayerWeaponKind.Lemon, this, shooter, origin, dashLemon, out var custom))
        {
            if (custom != null)
            {
                custom.InventoryFamily = "buster";
                custom.Spawn();
            }
            else
                shooter.NotifyShotEnded(false);
            return Entities.GetReferenceTo<Weapon>(custom);
        }
        if (PlayerBuster is XSharp.Engine.Players.MegaManX2BusterProfile && !HasX2ShotCapacity) return null;
        BusterLemon lemon = Entities.Create<BusterLemon>(new
        {
            Shooter = shooter,
            Origin = origin,
            DashLemon = dashLemon,
            InitialX1GunPose = originalX1GunPose,
            InitialDirection = originalX1GunPose.HasValue ? (Direction?)shooter.NativeArmShotDirection : null
        });

        lemon.SpawnBasicShot();
        return Entities.GetReferenceTo<Weapon>(lemon);
    }

    internal EntityReference<Weapon> ShootSemiCharged(Player shooter, Vector origin)
    {
        if (PlayerBuster is XSharp.Engine.Players.MegaManX3BusterProfile)
            return ShootNativeX3Buster(shooter, origin, 1);
        if (PlayerBuster.UseRegisteredFactories && (!PlayerBuster.SourceGame.HasValue || PlayerBuster.SourceGame == CurrentGame) && Content.TryCreatePlayerWeapon(CurrentGame, XSharp.Engine.Content.PlayerWeaponKind.SemiCharged, this, shooter, origin, false, out var custom))
        {
            if (custom != null)
            {
                custom.InventoryFamily = "buster";
                custom.Spawn();
            }
            else
                shooter.NotifyShotEnded(true);
            return Entities.GetReferenceTo<Weapon>(custom);
        }
        if (PlayerBuster is XSharp.Engine.Players.MegaManX2BusterProfile)
            return ShootX2BasicCharge(shooter, origin, 1);
        BusterSemiCharged semiCharged = Entities.Create<BusterSemiCharged>(new
        {
            Shooter = shooter,
            InitialX1GunPose = PlayerBuster is XSharp.Engine.Players.MegaManXBusterProfile ? shooter.X1ArmGunPose : (byte?)null,
            Origin = origin
        });

        semiCharged.SpawnBasicShot();
        return Entities.GetReferenceTo<Weapon>(semiCharged);
    }

    internal EntityReference<Weapon> ShootCharged(Player shooter, Vector origin, byte? originalX1GunPose = null)
    {
        if (PlayerBuster is XSharp.Engine.Players.MegaManX3BusterProfile)
            return ShootNativeX3Buster(shooter, origin, 3);
        if (PlayerBuster.UseRegisteredFactories && (!PlayerBuster.SourceGame.HasValue || PlayerBuster.SourceGame == CurrentGame) && Content.TryCreatePlayerWeapon(CurrentGame, XSharp.Engine.Content.PlayerWeaponKind.Charged, this, shooter, origin, false, out var custom))
        {
            if (custom != null)
            {
                custom.InventoryFamily = "buster";
                custom.Spawn();
            }
            else
                shooter.NotifyShotEnded(true);
            return Entities.GetReferenceTo<Weapon>(custom);
        }
        if (PlayerBuster is XSharp.Engine.Players.MegaManX2BusterProfile)
            return ShootX2BasicCharge(shooter, origin, 3);
        BusterCharged charged = originalX1GunPose is byte pose && PlayerBuster is XSharp.Engine.Players.MegaManXBusterProfile
            ? Entities.Create<X1FullCharge>(new
            {
                Shooter = shooter,
                Origin = origin,
                GunPose = pose,
                InitialDirection = (Direction?)shooter.NativeArmShotDirection
            })
            : Entities.Create<BusterCharged>(new { Shooter = shooter, Origin = origin });

        charged.SpawnBasicShot();
        return Entities.GetReferenceTo<Weapon>(charged);
    }

    private EntityReference<Weapon> ShootNativeX3Buster(Player shooter, Vector origin, byte id)
    {
        if (!HasX3ShotCapacity) return null;
        NativeX3Buster weapon = Entities.Create<NativeX3Buster>(new
        {
            PlayerOwner = shooter,
            Origin = origin,
            WeaponId = id
        });
        weapon.Spawn();
        return Entities.GetReferenceTo<Weapon>(weapon);
    }

    internal EntityReference<ChargingEffect> StartChargingEffect(Player player)
    {
        ChargingEffect effect = Entities.Create<ChargingEffect>(new
        {
            Charger = player
        });

        effect.Spawn();
        return Entities.GetReferenceTo(effect);
    }

    internal EntityReference<SpriteEffect> StartDashSparkEffect(Player player)
    {
        if (Content.TryCreatePlayerEffect(CurrentGame, XSharp.Engine.Content.PlayerEffectKind.DashSpark, this, player, out var custom))
        {
            custom?.Spawn();
            return Entities.GetReferenceTo<SpriteEffect>(custom);
        }
        if (player.UsesX1MovementEffects)
        {
            var flash = X1MovementFlash.Emit(player, wallKick: false);
            return flash == null ? null : Entities.GetReferenceTo<SpriteEffect>(flash);
        }
        if (player.UsesX3MovementFlashes)
        {
            var spark = X3GroundDashSpark.Emit(player);
            return spark == null ? null : Entities.GetReferenceTo<SpriteEffect>(spark);
        }
        DashSparkEffect effect = Entities.Create<DashSparkEffect>(new
        {
            Parent = player,
            Origin = GetDashSparkOrigin(player),
            player.Direction
        });

        effect.Spawn();
        return Entities.GetReferenceTo<SpriteEffect>(effect);
    }

    public EntityReference<Smoke> SpawnSmoke(Vector origin)
    {
        return SpawnSmoke(origin, Vector.NULL_VECTOR);
    }

    public EntityReference<Smoke> SpawnSmoke(Vector origin, Vector velocity)
    {
        Smoke effect = Entities.Create<Smoke>(new
        {
            Origin = origin,
            Velocity = velocity
        });

        effect.Spawn();
        return Entities.GetReferenceTo(effect);
    }

    internal EntityReference<SpriteEffect> StartDashSmokeEffect(Player player)
    {
        if (Content.TryCreatePlayerEffect(CurrentGame, XSharp.Engine.Content.PlayerEffectKind.DashSmoke, this, player, out var custom))
        {
            custom?.Spawn();
            return Entities.GetReferenceTo<SpriteEffect>(custom);
        }
        if (player.UsesX1MovementEffects)
        {
            var dust = X1DashDust.Emit(player);
            return dust == null ? null : Entities.GetReferenceTo<SpriteEffect>(dust);
        }
        DashSmokeEffect effect = Entities.Create<DashSmokeEffect>(new
        {
            Player = player
        });

        effect.Spawn();
        return Entities.GetReferenceTo<SpriteEffect>(effect);
    }

    internal EntityReference<WallSlideEffect> StartWallSlideEffect(Player player)
    {
        WallSlideEffect effect = Entities.Create<WallSlideEffect>(new
        {
            Player = player
        });

        effect.Spawn();
        return Entities.GetReferenceTo(effect);
    }

    internal EntityReference<SpriteEffect> StartWallKickEffect(Player player)
    {
        if (Content.TryCreatePlayerEffect(CurrentGame, XSharp.Engine.Content.PlayerEffectKind.WallKick, this, player, out var custom))
        {
            custom?.Spawn();
            return Entities.GetReferenceTo<SpriteEffect>(custom);
        }
        if (player.UsesX1MovementEffects)
        {
            var flash = X1MovementFlash.Emit(player, wallKick: true);
            return flash == null ? null : Entities.GetReferenceTo<SpriteEffect>(flash);
        }
        if (player.UsesX3MovementFlashes)
        {
            var flash = X3WallKickFlash.Emit(player);
            return flash == null ? null : Entities.GetReferenceTo<SpriteEffect>(flash);
        }
        WallKickEffect effect = Entities.Create<WallKickEffect>(new
        {
            Player = player
        });

        effect.Spawn();
        return Entities.GetReferenceTo<SpriteEffect>(effect);
    }

    internal EntityReference<ExplosionEffect> CreateExplosionEffect(Vector origin, ExplosionEffectSound effectSound = ExplosionEffectSound.ENEMY_DIE_1,
        XSharp.Engine.Content.OriginalGame? nativeGame = null, bool useX1SmallEffectPool = true)
    {
        var source = nativeGame ?? CurrentGame;
        if (source == XSharp.Engine.Content.OriginalGame.X1 && useX1SmallEffectPool)
        {
            if (FindFreeX1SmallEffectSlot(UseOriginalObjectSlots ? 31 : MAX_ENTITIES) is not { } slot)
                return null;
            var pool = UseOriginalObjectSlots && CurrentGame == XSharp.Engine.Content.OriginalGame.X1
                ? X1SmallEffects : null;
            if (Entities.Count >= MAX_ENTITIES) // The pool controller can take the last entity slot.
                return null;
            ExplosionEffect smallEffect = Entities.Create<X1SmallExplosionEffect>(new
            {
                EffectSound = effectSound,
                NativeSoundGame = (XSharp.Engine.Content.OriginalGame?) source,
                NativeSlot = slot
            });
            // $84:A4B5 and $84:A467 write the integer words only. Keep the
            // victim's origin out of the settings reapplied during PostSpawn.
            smallEffect.Origin = origin;
            pool?.ReserveAtUntilDeath(smallEffect, slot);
            smallEffect.Spawn();
            return Entities.GetReferenceTo(smallEffect);
        }

        ExplosionEffect effect = Entities.Create<ExplosionEffect>(new
        {
            Origin = origin,
            EffectSound = effectSound,
            NativeSoundGame = (XSharp.Engine.Content.OriginalGame?) source
        });

        effect.Spawn();
        return Entities.GetReferenceTo(effect);
    }

    private EntityReference<XDieExplosion> CreateXDieExplosionEffect(double phase)
    {
        XDieExplosion effect = Entities.Create<XDieExplosion>(new
        {
            Offset = Player.Origin - Camera.LeftTop,
            Phase = phase
        });

        effect.Spawn();
        return Entities.GetReferenceTo(effect);
    }

    public EntityReference<Hoganmer> AddHoganmer(ushort subid, Vector origin)
    {
        Hoganmer entity = Entities.Create<Hoganmer>(new
        {
            Origin = origin
        });

        entity.Place(false);
        return Entities.GetReferenceTo(entity);
    }

    public EntityReference<ChillPenguin> AddChillPenguin(Vector origin)
    {
        ChillPenguin entity = Entities.Create<ChillPenguin>(new
        {
            Origin = origin
        });

        entity.BossDefeatedEvent += OnBossDefeated;
        Boss = entity;

        return Entities.GetReferenceTo(entity);
    }

    public EntityReference<ThunderSlimer> AddThunderSlimer(ushort subid, Vector origin)
    {
        ThunderSlimer entity = Entities.Create<ThunderSlimer>(new
        {
            Origin = origin
        });

        entity.Place(respawnable: false);
        return Entities.GetReferenceTo(entity);
    }

    public EntityReference<Flammingle> AddFlammingle(ushort subid, Vector origin)
    {
        Flammingle entity = Entities.Create<Flammingle>(new
        {
            Origin = origin
        });

        entity.Place();
        return Entities.GetReferenceTo(entity);
    }

    public EntityReference<BoomerKuwanger> AddBoomerKuwanger(Vector origin)
    {
        BoomerKuwanger entity = Entities.Create<BoomerKuwanger>(new
        {
            Origin = origin
        });

        entity.BossDefeatedEvent += OnBossDefeated;
        Boss = entity;

        return Entities.GetReferenceTo(entity);
    }

    public EntityReference<Planty> AddPlanty(ushort subid, Vector origin)
    {
        Planty entity = Entities.Create<Planty>(new
        {
            Origin = origin
        });

        entity.Place();
        return Entities.GetReferenceTo(entity);
    }

    public EntityReference<LaunchOctupus> AddLaunchOctupus(ushort subid, Vector origin)
    {
        LaunchOctupus entity = Entities.Create<LaunchOctupus>(new
        {
            Origin = origin
        });

        entity.BossDefeatedEvent += OnBossDefeated;
        Boss = entity;

        return Entities.GetReferenceTo(entity);
    }

    public EntityReference<StingChameleon> AddStingChameleon(ushort subid, Vector origin)
    {
        StingChameleon entity = Entities.Create<StingChameleon>(new
        {
            Origin = origin
        });

        entity.BossDefeatedEvent += OnBossDefeated;
        Boss = entity;

        return Entities.GetReferenceTo(entity);
    }

    public EntityReference<AxeMax> AddAxeMax(ushort subid, Vector origin)
    {
        AxeMax entity = Entities.Create<AxeMax>(new
        {
            Origin = origin,
            SpawnOnCameraColumn = true
        });

        entity.Place();
        return Entities.GetReferenceTo(entity);
    }

    public EntityReference<FlameMammoth> AddFlameMammoth(Vector origin)
    {
        FlameMammoth entity = Entities.Create<FlameMammoth>(new
        {
            Origin = origin
        });

        entity.BossDefeatedEvent += OnBossDefeated;
        Boss = entity;

        return Entities.GetReferenceTo(entity);
    }

    public EntityReference<RushRoader> AddRushRoader(ushort subid, Vector origin)
    {
        RushRoader entity = Entities.Create<RushRoader>(new
        {
            Origin = origin
        });

        entity.Place();
        return Entities.GetReferenceTo(entity);
    }

    public EntityReference<Crusher> AddCrusher(ushort subid, Vector origin)
    {
        Crusher entity = Entities.Create<Crusher>(new
        {
            Origin = origin
        });

        entity.Place();
        return Entities.GetReferenceTo(entity);
    }

    public EntityReference<RoadAttacker> AddRoadAttacker(ushort subid, Vector origin)
    {
        RoadAttacker entity = Entities.Create<RoadAttacker>(new
        {
            Origin = origin
        });

        entity.Place();
        return Entities.GetReferenceTo(entity);
    }

    public EntityReference<DodgeBlaster> AddDodgeBlaster(ushort subid, Vector origin)
    {
        DodgeBlaster entity = Entities.Create<DodgeBlaster>(new
        {
            Origin = origin
        });

        entity.Place();
        return Entities.GetReferenceTo(entity);
    }

    public EntityReference<ArmoredArmadillo> AddArmoredArmadillo(ushort subid, Vector origin)
    {
        ArmoredArmadillo entity = Entities.Create<ArmoredArmadillo>(new
        {
            Origin = origin
        });

        entity.BossDefeatedEvent += OnBossDefeated;
        Boss = entity;

        return Entities.GetReferenceTo(entity);
    }

    public EntityReference<Spiky> AddSpiky(ushort subid, Vector origin)
    {
        Spiky entity = Entities.Create<Spiky>(new
        {
            Origin = origin,
            SpawnOnCameraColumn = true
        });

        entity.Place();
        return Entities.GetReferenceTo(entity);
    }

    public EntityReference<HoverPlatform> AddHoverPlatform(ushort subid, Vector origin)
    {
        HoverPlatform entity = Entities.Create<HoverPlatform>(new
        {
            Origin = origin,
            // X1 $87:97C6 tests the sign of the loaded subtype byte.
            DefaultDirection = (subid & 0x80) != 0 ? Direction.LEFT : Direction.RIGHT,
            HasTurnCannon = (subid & 1) != 0
        });

        if (CurrentGame == XSharp.Engine.Content.OriginalGame.X1)
            entity.SpawnOnCameraColumn = true;
        entity.Place();
        return Entities.GetReferenceTo(entity);
    }

    public EntityReference<TurnCannon> AddTurnCannon(ushort subid, Vector origin)
    {
        TurnCannon entity = Entities.Create<TurnCannon>(new
        {
            Origin = origin,
            UpsideDown = (subid & 0x1) != 0
        });

        entity.Place();
        return Entities.GetReferenceTo(entity);
    }

    public EntityReference<BombBeen> AddBombBeen(ushort subid, Vector origin)
    {
        BombBeen entity = Entities.Create<BombBeen>(new
        {
            Origin = origin,
            SpawnOnCameraColumn = true
        });

        entity.Place();
        return Entities.GetReferenceTo(entity);
    }

    public EntityReference<Gulpfer> AddGulpfer(ushort subid, Vector origin)
    {
        Gulpfer entity = Entities.Create<Gulpfer>(new
        {
            Origin = origin
        });

        entity.Place();
        return Entities.GetReferenceTo(entity);
    }

    public EntityReference<MadPecker> AddMadPecker(ushort subid, Vector origin)
    {
        MadPecker entity = Entities.Create<MadPecker>(new
        {
            Origin = origin
        });

        entity.Place();
        return Entities.GetReferenceTo(entity);
    }

    public EntityReference<Amenhopper> AddAmenhopper(ushort subid, Vector origin)
    {
        Amenhopper entity = Entities.Create<Amenhopper>(new
        {
            Origin = origin
        });

        entity.Place();
        return Entities.GetReferenceTo(entity);
    }

    public EntityReference<BeeBlader> AddBeeBlader(ushort subid, Vector origin)
    {
        if (Content.TryCreate(XSharp.Engine.Content.OriginalGame.X1, 0x22, this, subid, origin, out var actor))
            return actor is BeeBlader ship ? Entities.GetReferenceTo(ship) : null;
        BeeBlader entity = Entities.Create<BeeBlader>(new
        {
            Origin = origin
        });

        entity.Place();
        return Entities.GetReferenceTo(entity);
    }

    public EntityReference<ScrapRobo> AddScrapRobo(ushort subid, Vector origin)
    {
        ScrapRobo entity = Entities.Create<ScrapRobo>(new
        {
            Origin = origin
        });

        entity.Place();
        return Entities.GetReferenceTo(entity);
    }

    public EntityReference<SlideCannon> AddSlideCannon(ushort subid, Vector origin)
    {
        SlideCannon entity = Entities.Create<SlideCannon>(new
        {
            Origin = origin
        });

        entity.Place();
        return Entities.GetReferenceTo(entity);
    }

    public EntityReference<BallDeVoux> AddBallDeVoux(ushort subid, Vector origin)
    {
        BallDeVoux entity = Entities.Create<BallDeVoux>(new
        {
            Origin = origin
        });

        entity.Place();
        return Entities.GetReferenceTo(entity);
    }

    public EntityReference<GunVolt> AddGunVolt(ushort subid, Vector origin)
    {
        GunVolt entity = Entities.Create<GunVolt>(new
        {
            Origin = origin,
            KillOnOffscreen = (subid & 0x80) == 0
        });

        entity.Place(false, (subid & 0x80) != 0 ? Direction.BOTH : Direction.RIGHT | Direction.BOTH_VERTICAL);
        return Entities.GetReferenceTo(entity);
    }

    public EntityReference<MineCart> AddMineCart(ushort subid, Vector origin)
    {
        MineCart entity = Entities.Create<MineCart>(new
        {
            Origin = origin
        });

        entity.Place();
        return Entities.GetReferenceTo(entity);
    }

    public EntityReference<MoleBorer> AddMoleBorer(ushort subid, Vector origin)
    {
        MoleBorer entity = Entities.Create<MoleBorer>(new
        {
            Origin = origin
        });

        entity.Place();
        return Entities.GetReferenceTo(entity);
    }

    public EntityReference<Probe8201U> AddProbe8201U(ushort subid, Vector origin)
    {
        Probe8201U entity = Entities.Create<Probe8201U>(new
        {
            Origin = origin,
            MovingVertically = (subid & 0x20) == 0,
            StartMovingBackward = (subid & 0x20) == 0,
            MoveDistance = (subid & 0x04) != 0 ? 7 * Probe8201U.BASE_MOVE_DISTANCE : Probe8201U.BASE_MOVE_DISTANCE
        });

        entity.Place();
        return Entities.GetReferenceTo(entity);
    }

    public EntityReference<RollingGabyoall> AddRollingGabyoall(ushort subid, Vector origin)
    {
        RollingGabyoall entity = Entities.Create<RollingGabyoall>(new
        {
            Origin = origin
        });

        entity.Place();
        return Entities.GetReferenceTo(entity);
    }

    public EntityReference<DeathRogumerCannon> AddDeathRogumerCannon(ushort subid, Vector origin)
    {
        DeathRogumerCannon entity = Entities.Create<DeathRogumerCannon>(new
        {
            Origin = origin
        });

        entity.Place();
        return Entities.GetReferenceTo(entity);
    }

    public EntityReference<BattonBoneG> AddBattonBoneG(ushort subid, Vector origin)
    {
        // TODO : If subid == 0 the enemy will be Batton M-501. Implement it.

        BattonBoneG entity = Entities.Create<BattonBoneG>(new
        {
            Origin = origin
        });

        entity.Place();
        return Entities.GetReferenceTo(entity);
    }

    public EntityReference<MetallC15> AddMetallC15(ushort subid, Vector origin)
    {
        MetallC15 entity = Entities.Create<MetallC15>(new
        {
            Origin = origin
        });

        entity.Place();
        return Entities.GetReferenceTo(entity);
    }

    public ArmorSoldier AddArmorSoldier(ushort subid, Vector origin)
    {
        ArmorSoldier entity = Entities.Create<ArmorSoldier>(new
        {
            Origin = origin
        });

        entity.Place();
        return Entities.GetReferenceTo(entity);
    }

    public EntityReference<DigLabour> AddDigLabour(ushort subid, Vector origin)
    {
        DigLabour entity = Entities.Create<DigLabour>(new
        {
            Origin = origin
        });

        entity.Place();
        return Entities.GetReferenceTo(entity);
    }

    public EntityReference<SparkMandrill> AddSparkMandrill(ushort subid, Vector origin)
    {
        SparkMandrill entity = Entities.Create<SparkMandrill>(new
        {
            Origin = origin
        });

        entity.BossDefeatedEvent += OnBossDefeated;
        Boss = entity;

        return Entities.GetReferenceTo(entity);
    }

    public EntityReference<Jamminger> AddJamminger(ushort subid, Vector origin)
    {
        Jamminger entity = Entities.Create<Jamminger>(new
        {
            Origin = origin
        });

        entity.Place();
        return Entities.GetReferenceTo(entity);
    }

    public EntityReference<Hotarion> AddHotarion(ushort subid, Vector origin)
    {
        Hotarion entity = Entities.Create<Hotarion>(new
        {
            Origin = origin
        });

        entity.Place();
        return Entities.GetReferenceTo(entity);
    }

    public EntityReference<Compressor> AddCompressor(ushort subid, Vector origin)
    {
        Compressor entity = Entities.Create<Compressor>(new
        {
            Origin = origin
        });

        entity.Place();
        return Entities.GetReferenceTo(entity);
    }

    public EntityReference<Tombot> AddTombot(ushort subid, Vector origin)
    {
        Tombot entity = Entities.Create<Tombot>(new
        {
            Origin = subid == 0x80 ? new Vector(origin.X, origin.Y - ((origin.Y.Floor() >> 8) << 8)) : origin,
            ImmediateTakeoff = (subid & 0x10) != 0,
            LowPriorityTakeoff = (subid & 2) != 0,
            Direction = (subid & 1) != 0 ? Direction.RIGHT : Direction.LEFT
        });

        entity.Place(false);
        return Entities.GetReferenceTo(entity);
    }

    public EntityReference<LadderYadder> AddLadderYadder(ushort subid, Vector origin)
    {
        LadderYadder entity = Entities.Create<LadderYadder>(new
        {
            Origin = origin
        });

        entity.Place(false);
        return Entities.GetReferenceTo(entity);
    }

    public EntityReference<BKElevator> AddBKElevator(ushort subid, Vector origin)
    {
        BKElevator entity = Entities.Create<BKElevator>(new
        {
            Origin = origin
        });

        entity.Place();
        return Entities.GetReferenceTo(entity);
    }

    public EntityReference<Coil> AddCoil(ushort subid, Vector origin)
    {
        Coil entity = Entities.Create<Coil>(new
        {
            Origin = origin
        });

        entity.Place();
        return Entities.GetReferenceTo(entity);
    }

    public EntityReference<RayField> AddRayField(ushort subid, Vector origin)
    {
        RayField entity = Entities.Create<RayField>(new
        {
            Origin = origin
        });

        entity.Place();
        return Entities.GetReferenceTo(entity);
    }

    public EntityReference<RayTrap> AddRayTrap(ushort subid, Vector origin)
    {
        RayTrap entity = Entities.Create<RayTrap>(new
        {
            Origin = origin
        });

        entity.Place();
        return Entities.GetReferenceTo(entity);
    }

    public EntityReference<Missiles> AddMissiles(ushort subid, Vector origin)
    {
        Missiles entity = Entities.Create<Missiles>(new
        {
            Origin = origin
        });

        entity.Place();
        return Entities.GetReferenceTo(entity);
    }

    public EntityReference<FlamePillar> AddFlamePillar(ushort subid, Vector origin)
    {
        FlamePillar entity = Entities.Create<FlamePillar>(new
        {
            Origin = origin
        });

        entity.Place();
        return Entities.GetReferenceTo(entity);
    }

    public EntityReference<SkyClaw> AddSkyClaw(ushort subid, Vector origin)
    {
        SkyClaw entity = Entities.Create<SkyClaw>(new
        {
            Origin = origin
        });

        entity.Place();
        return Entities.GetReferenceTo(entity);
    }

    public EntityReference<DrippingLava> AddDrippingLava(ushort subid, Vector origin)
    {
        DrippingLava entity = Entities.Create<DrippingLava>(new
        {
            Origin = origin
        });

        entity.Place();
        return Entities.GetReferenceTo(entity);
    }

    public Sprite AddCapsule(ushort subid, Vector origin)
    {
        if (CurrentGame == XSharp.Engine.Content.OriginalGame.X1 && CurrentLevel is 2 or 4 or 5 or 8)
        {
            var source = new XSharp.Engine.Players.X1ArmorCapsuleWorldControl(CurrentLevel);
            return AddX1ArmorCapsule(source.Part, new(source.OriginX, source.OriginY),
                source.ChangesCameraBounds ? new Vector(source.CameraTargetX, source.CameraTargetY) : null).Target;
        }
        if (CurrentGame == XSharp.Engine.Content.OriginalGame.X3 && CurrentLevel is >= 1 and <= 8 or 10)
        {
            var source = new XSharp.Engine.Players.X3ArmorCapsuleWorldControl(CurrentLevel);
            return AddX3ArmorCapsule((XSharp.Engine.Entities.Objects.X3CapsuleSequence)CurrentLevel,
                new Vector(source.OriginX, source.OriginY), source.ChangesCameraBounds
                    ? new Vector(source.CameraTargetX, source.CameraTargetY) : null).Target;
        }
        // Secret X1 and X2 capsules retain their separate source sequences.
        return null;
    }

    public EntityReference<ArmorCapsule> AddX1ArmorCapsule(Games.ArmorParts part, Vector origin, Vector? cameraTarget = null)
    {
        var entity = Entities.Create<ArmorCapsule>(new { Game = XSharp.Engine.Content.OriginalGame.X1, Part = part, Origin = origin, CameraTarget = cameraTarget });
        entity.Target.Place();
        return entity;
    }

    public EntityReference<ArmorCapsule> AddX3ArmorCapsule(X3CapsuleSequence sequence, Vector origin, Vector? cameraTarget = null)
    {
        var entity = Entities.Create<ArmorCapsule>(new { Sequence = sequence, Origin = origin, CameraTarget = cameraTarget });
        entity.Target.Place();
        return entity;
    }

    public EntityReference<RayBit> AddRayBit(ushort subid, Vector origin)
    {
        RayBit entity = Entities.Create<RayBit>(new
        {
            Origin = origin,
            SpawnOnCameraColumn = true
        });

        entity.Place();
        return Entities.GetReferenceTo(entity);
    }

    public EntityReference<SnowShooter> AddSnowShooter(ushort subid, Vector origin)
    {
        SnowShooter entity = Entities.Create<SnowShooter>(new
        {
            Origin = origin
        });

        entity.Place();
        return Entities.GetReferenceTo(entity);
    }

    public EntityReference<Snowball> AddSnowball(ushort subid, Vector origin)
    {
        Snowball entity = Entities.Create<Snowball>(new
        {
            Origin = origin
        });

        entity.Place(true, Direction.RIGHT | Direction.BOTH_VERTICAL);
        return Entities.GetReferenceTo(entity);
    }

    public EntityReference<Igloo> AddIgloo(ushort subid, Vector origin)
    {
        Igloo entity = Entities.Create<Igloo>(new
        {
            Origin = origin
        });

        entity.Place();
        return Entities.GetReferenceTo(entity);
    }

    public EntityReference<LiftCannon> AddLiftCannon(ushort subid, Vector origin)
    {
        LiftCannon entity = Entities.Create<LiftCannon>(new
        {
            Origin = origin
        });

        entity.Place();
        return Entities.GetReferenceTo(entity);
    }

    public EntityReference<MegaTortoise> AddMegaTortoise(ushort subid, Vector origin)
    {
        MegaTortoise entity = Entities.Create<MegaTortoise>(new
        {
            Origin = origin
        });

        entity.ConfigureX1Placement(subid);
        entity.Place(false);
        return Entities.GetReferenceTo(entity);
    }

    public EntityReference<RangdaBangda> AddRangdaBangda(ushort subid, Vector origin)
    {
        RangdaBangda entity = Entities.Create<RangdaBangda>(new
        {
            Origin = origin
        });

        entity.BossDefeatedEvent += OnBossDefeated;
        Boss = entity;

        return Entities.GetReferenceTo(entity);
    }

    public EntityReference<DRex> AddDRex(ushort subid, Vector origin)
    {
        DRex entity = Entities.Create<DRex>(new
        {
            Origin = origin
        });

        entity.BossDefeatedEvent += OnBossDefeated;
        Boss = entity;

        return Entities.GetReferenceTo(entity);
    }

    /// <summary>Creates an optional content boss and connects it to the engine's room/defeat lifecycle.</summary>
    public EntityReference<T> CreateBoss<T>(Vector origin) where T : Boss, new()
    {
        T entity = Entities.Create<T>(new
        {
            Origin = origin
        });

        if (entity == null) return null;
        entity.BossDefeatedEvent += OnBossDefeated;
        Boss = entity;

        return Entities.GetReferenceTo(entity);
    }

    public EntityReference<PrisionCapsule> AddPrisionCapsule(ushort subid, Vector origin)
    {
        PrisionCapsule entity = Entities.Create<PrisionCapsule>(new
        {
            Origin = origin
        });

        entity.Place();
        return Entities.GetReferenceTo(entity);
    }

    public EntityReference<JediSigma> AddJediSigma(Vector origin)
    {
        JediSigma entity = Entities.Create<JediSigma>(new
        {
            Origin = origin
        });

        entity.BossDefeatedEvent += OnBossDefeated;
        Boss = entity;

        return Entities.GetReferenceTo(entity);
    }

    public EntityReference<Vile> AddVile(ushort subid, Vector origin)
    {
        Vile entity = Entities.Create<Vile>(new
        {
            Origin = origin
        });

        entity.BossDefeatedEvent += OnBossDefeated;
        Boss = entity;

        return Entities.GetReferenceTo(entity);
    }

    public EntityReference<RideArmorVile> AddRideArmorVile(ushort subid, Vector origin)
    {
        RideArmorVile entity = Entities.Create<RideArmorVile>(new
        {
            Origin = origin
        });

        entity.BossDefeatedEvent += OnBossDefeated;
        Boss = entity;

        return Entities.GetReferenceTo(entity);
    }

    private void SpawnX(Vector origin, byte collisionDelay = 0)
    {
        Player.Origin = origin;
        Player.SpawnCollisionDelay = collisionDelay;
        Player.Spawn();
        // Entity.Spawn resets Direction to the unmirrored art direction.
        if (CheckpointFacesLeft)
            Player.Direction = Direction.LEFT;
        Player.Lives = lastLives;
    }

    // +$11 changes a sprite's relationship to the map. It does not
    // change its place in the +$12 object queue. On either insertion
    // use the destination's live peers, including composite overrides.
    private static void InsertIntoSpriteLayer(List<Sprite> layer, Sprite sprite)
    {
        int index = sprite.priority >= 0 ? sprite.priority : sprite.GetSpawnPriority(layer);
        if (index < 0) index = layer.Count;
        layer.Insert(index, sprite);
        for (int i = index; i < layer.Count; i++)
            layer[i].priority = i;
    }

    private static void RemoveFromRenderLayer<T>(List<T> layer, T sprite) where T : Sprite
    {
        int index = layer.IndexOf(sprite);
        sprite.priority = -1;
        if (index < 0) return;
        layer.RemoveAt(index);
        for (int i = index; i < layer.Count; i++)
            layer[i].priority = i;
    }

    private void RemoveEntity(Entity entity, bool force = false)
    {
        try
        {
            RemoveEntityCore(entity, force);
        }
        catch (Exception error) when (RecordRemovalFailure(error, entity, force))
        {
            throw;
        }
    }

    // Capture only on failure, before unwinding. Never handle the exception here.
    private bool RecordRemovalFailure(Exception error, Entity entity, bool force)
    {
        string context = $"RemoveEntity {entity.GetType().FullName} | index {entity.Index} | alive {entity.Alive} | spawning {entity.Spawning} | force {force}";
        if (entity is Sprite sprite)
        {
            int layer = sprite.Layer;
            context += $" | layer {layer} | priority {sprite.Priority}";
            var layers = sprite is HUD ? (Array)huds : sprites;
            if (layers != null && (uint)layer < (uint)layers.Length && layers.GetValue(layer) is System.Collections.IList entries)
                context += $" | count {entries.Count} | actual index {entries.IndexOf(sprite)}";
        }
        XSharp.Engine.Diagnostics.FatalErrorReports.RecordContext(error, context);
        return false;
    }

    // A layout transfer and a removal both end the actor's contacts in
    // the old layout before its identity there becomes unavailable.
    internal void ReleaseTriggerContacts(Entity entity)
    {
        if (entity.contactTriggers is not { } contacts || entity.releasingTriggerContacts)
            return;

        entity.releasingTriggerContacts = true;
        try
        {
            // Preserve factory order. A callback may disable a later trigger.
            for (int i = contacts.FirstSetBit(); i >= 0; i = contacts.FirstSetBit(i + 1))
            {
                contacts.Reset(i);
                if (Entities[i] is BaseTrigger trigger && trigger != entity && trigger.Alive && !trigger.MarkedToRemove)
                    trigger.EndContactWith(entity);
            }
        }
        finally { entity.releasingTriggerContacts = false; }
    }

    private void RemoveEntityCore(Entity entity, bool force)
    {
        // A parent can die after queuing a child but before its first update.
        // Cancel the pending slot before cleanup or reuse by the factory.
        spawnedEntities.Remove(entity);
        if (entity is HUD hud)
            RemoveFromRenderLayer(huds[hud.Layer], hud);
        else if (entity is Sprite sprite)
            RemoveFromRenderLayer(sprites[sprite.Layer], sprite);

        ReleaseTriggerContacts(entity);
        entity.Cleanup();
        entity.Alive = false;
        entity.Dead = true;
        entity.DeathFrame = entity.LifecycleFrameNumber;

        aliveEntities.Remove(entity);

        // Offscreen retirement only retains an instance that can be reactivated.
        // A transient shot has no placement to revisit and must release its slot.
        if (force || !entity.Respawnable && !(entity.KilledOnOffscreen && entity.HasProximityPlacement))
            Entities.Remove(entity);
        else if (entity.SpawnOnNear)
            entity.ResetFromInitParams();
    }

    internal bool IntroSkipRequested => (lastDemoInput & Keys.START) != 0;

    private void StartReadyHUD()
    {
        foreach (var entity in Entities)
            if (entity is XSharp.Engine.Entities.Logical.CameraIntro intro && intro.TryBegin())
                return;
        ShowReadyHUD();
    }

    internal void ShowReadyHUD()
    {
        if (ReadyHUD != null)
            RemoveEntity(ReadyHUD, true);

        readyHUD = Entities.Create<ReadyHUD>(new
        {
            Name = "Ready"
        });

        ReadyHUD.Spawn();
    }

    protected abstract Palette CreatePalette(ITexture texture, int index, string name, int count);

    public Palette PrecachePalette(string name, Color[] colors, int capacity = 256, bool raiseExceptionIfNameAlreadyExists = true)
    {
        if (precachedPalettesByName.TryGetValue(name, out int index))
        {
            if (raiseExceptionIfNameAlreadyExists)
                throw new DuplicatePaletteNameException(name);

            return precachedPalettes[index];
        }

        if (colors.Length > capacity)
            throw new ArgumentException($"Length of colors should up to {capacity}.");

        var texture = CreateEmptyTexture(capacity, 1, Format.A8R8G8B8);
        DataRectangle rect = texture.LockRectangle();

        using (var stream = CreateDataStream(rect.DataPointer, capacity * 1 * sizeof(int), true, true))
        {
            for (int i = 0; i < colors.Length; i++)
                stream.Write(colors[i].ToBgra());

            for (int i = colors.Length; i < capacity; i++)
                stream.Write(0);
        }

        texture.UnlockRectangle();

        index = precachedPalettes.Count;
        var result = CreatePalette(texture, index, name, colors.Length);

        precachedPalettes.Add(result);
        precachedPalettesByName.Add(name, index);

        return result;
    }

    public ITexture PrecachePaletteTexture(ITexture image, int capacity = 256)
    {
        var palette = CreateEmptyTexture(capacity, 1, Format.A8R8G8B8);

        DataRectangle paletteRect = palette.LockRectangle();
        DataRectangle imageRect = image.LockRectangle();

        try
        {
            using var paletteStream = CreateDataStream(paletteRect.DataPointer, capacity * 1 * sizeof(int), true, true);

            int width = image.Width;
            int height = image.Height;
            using var imageStream = CreateDataStream(imageRect.DataPointer, width * height * sizeof(int), true, true);

            var colors = new Dictionary<Color, int>();

            while (imageStream.Position < imageStream.Length)
            {
                Color color = imageStream.Read<Color>();
                if (color != Color.Transparent && !colors.ContainsKey(color))
                {
                    int index = colors.Count;
                    colors.Add(color, index);
                    paletteStream.Write(index);
                }
            }

            for (int i = colors.Count; i < capacity; i++)
                paletteStream.Write(0);
        }
        finally
        {
            image.UnlockRectangle();
            palette.UnlockRectangle();
        }

        return palette;
    }

    public Palette GetPaletteByIndex(int index)
    {
        return index >= 0 && index < precachedPalettes.Count ? precachedPalettes[index] : null;
    }

    public Palette GetPaletteByName(string name)
    {
        return precachedPalettesByName.TryGetValue(name, out int index) ? precachedPalettes[index] : null;
    }

    internal void UpdatePaletteName(Palette palette, string name)
    {
        if (name == palette.Name)
            return;

        if (precachedPalettesByName.ContainsKey(name))
            throw new DuplicatePaletteNameException(name);

        if (palette.Name is not null and not "")
            precachedPalettesByName.Remove(palette.Name);

        precachedPalettesByName.Add(name, palette.Index);

        palette.name = name;
    }

    private SpriteSheet AddSpriteSheet(string name, SpriteSheet sheet, bool raiseExceptionIfNameAlreadyExists = true)
    {
        if (spriteSheetsByName.TryGetValue(name, out int index))
        {
            if (raiseExceptionIfNameAlreadyExists)
                throw new DuplicateSpriteSheetNameException(name);

            return spriteSheets[index];
        }

        index = spriteSheets.Count;
        sheet.Index = index;
        sheet.name = name;

        spriteSheets.Add(sheet);
        spriteSheetsByName.Add(name, index);

        return sheet;
    }

    protected abstract SpriteSheet CreateSpriteSheet(bool disposeTexture = false, bool precache = false);

    protected abstract SpriteSheet CreateSpriteSheet(ITexture texture, bool disposeTexture = false, bool precache = false);

    protected abstract SpriteSheet CreateSpriteSheet(string imageFileName, bool precache = false);

    public SpriteSheet CreateSpriteSheet(string name, bool disposeTexture = false, bool precache = false, bool raiseExceptionIfNameAlreadyExists = true)
    {
        return AddSpriteSheet(name, CreateSpriteSheet(disposeTexture, precache), raiseExceptionIfNameAlreadyExists);
    }

    public SpriteSheet CreateSpriteSheet(string name, ITexture texture, bool disposeTexture = false, bool precache = false, bool raiseExceptionIfNameAlreadyExists = true)
    {
        return AddSpriteSheet(name, CreateSpriteSheet(texture, disposeTexture, precache), raiseExceptionIfNameAlreadyExists);
    }

    public SpriteSheet CreateSpriteSheet(string name, string imageFileName, bool precache = false, bool raiseExceptionIfNameAlreadyExists = true)
    {
        return AddSpriteSheet(name, CreateSpriteSheet(imageFileName, precache), raiseExceptionIfNameAlreadyExists);
    }

    public SpriteSheet GetSpriteSheetByIndex(int index)
    {
        return index >= 0 && index < spriteSheets.Count ? spriteSheets[index] : null;
    }

    public SpriteSheet GetSpriteSheetByName(string name)
    {
        return spriteSheetsByName.TryGetValue(name, out int index) ? spriteSheets[index] : null;
    }

    internal void UpdateSpriteSheetName(SpriteSheet sheet, string name)
    {
        if (name == sheet.Name)
            return;

        if (spriteSheetsByName.ContainsKey(name))
            throw new DuplicateSpriteSheetNameException(name);

        if (sheet.Name is not null and not "")
            spriteSheetsByName.Remove(sheet.Name);

        spriteSheetsByName.Add(name, sheet.Index);
        if (!string.IsNullOrEmpty(sheet.Name) && spriteAnimationSources.Remove(sheet.Name, out var source))
            spriteAnimationSources[name] = source;

        sheet.name = name;
    }

    // Host-only output mute must apply before level loading can start any music.
    public bool MuteAudioOutputOnStartup { get; set; }

    protected abstract SoundChannel CreateSoundChannel(float volume = 1);

    internal SoundChannel CreateSoundChannel(string name, float volume)
    {
        if (soundChannelsByName.ContainsKey(name))
            throw new DuplicateSoundChannelNameException(name);

        int index = soundChannels.Count;
        var channel = CreateSoundChannel(volume);
        channel.Index = index;
        channel.name = name;

        soundChannels.Add(channel);
        soundChannelsByName.Add(name, index);

        return channel;
    }

    public SoundChannel GetSoundChannelByIndex(int index)
    {
        return index >= 0 && index < soundChannels.Count ? soundChannels[index] : null;
    }

    public SoundChannel GetSoundChannelByName(string name)
    {
        return soundChannelsByName.TryGetValue(name, out int index) ? soundChannels[index] : null;
    }

    internal void UpdateSoundChannelName(SoundChannel channel, string name)
    {
        if (name == channel.Name)
            return;

        if (soundChannelsByName.ContainsKey(name))
            throw new DuplicatePaletteNameException(name);

        if (channel.Name is not null and not "")
            soundChannelsByName.Remove(channel.Name);

        soundChannelsByName.Add(name, channel.Index);

        channel.name = name;
    }

    protected abstract void DoRenderLoop(Action action);

    private void Execute()
    {
        while (Running)
        {
            // Main loop
            DoRenderLoop(Render);
        }
    }

    public void PlaySound(int channelIndex, string name, double stopTime, double loopTime, bool ignoreUpdatesUntilPlayed = false)
    {
        if (!ENABLE_OST && channelIndex == 3)
            return;

        var sound = precachedSounds[precachedSoundsByName[name]];
        var channel = soundChannels[channelIndex];

        long previous = channel.PlaybackRevision;
        channel.Play(sound, stopTime, loopTime, ignoreUpdatesUntilPlayed);
        if (channel.PlaybackRevision != previous)
            channel.RestoreVolume();
    }

    public void PlaySound(int channel, string name, double loopTime, bool ignoreUpdatesUntilFinished = false)
    {
        PlaySound(channel, name, -1, loopTime, ignoreUpdatesUntilFinished);
    }

    public void PlaySound(int channel, string name, bool ignoreUpdatesUntilFinished = false)
    {
        PlaySound(channel, name, -1, -1, ignoreUpdatesUntilFinished);
    }

    public void ClearSoundLoopPoint(int channelIndex, string name, bool clearStopPoint = false)
    {
        var sound = precachedSounds[precachedSoundsByName[name]];
        var channel = soundChannels[channelIndex];

        if (channel.IsPlaying(sound))
            channel.ClearSoundLoopPoint(clearStopPoint);
    }

    public void ClearSoundStopPoint(int channelIndex, string name)
    {
        var sound = precachedSounds[precachedSoundsByName[name]];
        var channel = soundChannels[channelIndex];

        if (channel.IsPlaying(sound))
            channel.ClearSoundStopPoint();
    }

    public void PlayOST(string name, double stopTime, double loopTime)
    {
        PlaySound(3, name, stopTime, loopTime);
    }

    public void PlayOST(string name, double loopTime)
    {
        PlaySound(3, name, loopTime);
    }

    public void PlayOST(string name)
    {
        PlaySound(3, name);
    }

    public void StopOST()
    {
        StopSound(3);
    }

    public void StopOST(string name)
    {
        StopSound(3, name);
    }

    public void StopBossBattleOST()
    {
        StopIfCached("Boss Battle");
        StopIfCached("Sigma Boss Battle");
        StopIfCached("Jedi Sigma Battle");
        StopIfCached("Wolf Sigma Battle");
        StopIfCached("Native/X1/Music/1E");
        StopIfCached("Native/X1/Music/2A");
        StopIfCached("Native/X1/Music/2B");

        void StopIfCached(string name)
        {
            if (precachedSoundsByName.ContainsKey(name))
                StopOST(name);
        }
    }

    public void StopSound(int channelIndex)
    {
        var channel = soundChannels[channelIndex];
        channel.StopStream();
    }

    public void StopSound(int channelIndex, string name)
    {
        var sound = precachedSounds[precachedSoundsByName[name]];
        var channel = soundChannels[channelIndex];

        if (channel.IsPlaying(sound))
            channel.StopStream();
    }

    public void StopAllSounds(int exceptChannel = -1)
    {
        for (int channelIndex = 0; channelIndex < soundChannels.Count; channelIndex++)
        {
            if (channelIndex != exceptChannel)
            {
                var channel = soundChannels[channelIndex];
                channel.StopStream();
            }
        }
    }

    internal void ReloadLevelTransition()
    {
        DyingEffectActive = false;
        respawning = true;
        // The next life starts on Buster. A checkpoint retry keeps the
        // ammunition already spent, including fractional weapon units.
        if (GameManager?.Context is { } inventory)
            inventory.SelectedWeaponId = null;

        FadingControl.Reset();
        FadingControl.Start(Color.Black, 28, FadingFlags.COLORS, FadingFlags.COLORS, LoadLevel);

        StartFadingOST(0, 60, () => soundChannels[3].Stop());
    }

    internal void StartDyingEffect()
    {
        DyingEffectActive = true;
        DyingEffectFrameCounter = 0;
        FadingControl.Reset();
        FadingControl.Start(Color.White, 132, ReloadLevelTransition);
    }

    public SmallHealthRecover DropSmallHealthRecover(Vector origin, int durationFrames) =>
        DropHealthRecover<SmallHealthRecover>(origin, durationFrames);

    public BigHealthRecover DropBigHealthRecover(Vector origin, int durationFrames) =>
        DropHealthRecover<BigHealthRecover>(origin, durationFrames);

    private T DropHealthRecover<T>(Vector origin, int durationFrames) where T : Item, new() =>
        UseOriginalObjectSlots && CurrentGame == XSharp.Engine.Content.OriginalGame.X3 && durationFrames == ITEM_DURATION_FRAMES
            ? Item.DropX3Recovery<T>(this, origin)
            : SpawnUnreservedHealth<T>(origin, durationFrames);

    // A source with its own slot allocator must not also consume an X3
    // stage slot when used in a mixed-content level.
    private T SpawnUnreservedHealth<T>(Vector origin, int durationFrames) where T : Item, new()
    {
        T drop = Entities.Create<T>(new { Origin = origin, DurationFrames = durationFrames }).Target;
        drop.Spawn();
        return drop;
    }

    /// <summary>Ammo from the X3 enemy drop table shares its slot and launch clock with health.</summary>
    public Item DropX3AmmoRecover(Vector origin, bool large)
    {
        // X1 and Strike Chain drops can also appear on an X3 map with
        // their own slot allocators. Keep their existing entry points separate.
        if (!UseOriginalObjectSlots || CurrentGame != XSharp.Engine.Content.OriginalGame.X3)
            return large ? DropBigAmmoRecover(origin, ITEM_DURATION_FRAMES) : DropSmallAmmoRecover(origin, ITEM_DURATION_FRAMES);
        return large ? Item.DropX3Recovery<BigAmmoRecover>(this, origin) : Item.DropX3Recovery<SmallAmmoRecover>(this, origin);
    }

    public SmallAmmoRecover DropSmallAmmoRecover(Vector origin, int durationFrames)
    {
        SmallAmmoRecover drop = Entities.Create<SmallAmmoRecover>(new
        {
            Origin = origin,
            DurationFrames = durationFrames
        });

        drop.Spawn();
        return drop;
    }

    public BigAmmoRecover DropBigAmmoRecover(Vector origin, int durationFrames)
    {
        BigAmmoRecover drop = Entities.Create<BigAmmoRecover>(new
        {
            Origin = origin,
            DurationFrames = durationFrames
        });

        drop.Spawn();
        return drop;
    }

    public LifeUp DropLifeUp(Vector origin, int durationFrames)
    {
        LifeUp drop = Entities.Create<LifeUp>(new
        {
            Origin = origin,
            DurationFrames = durationFrames
        });

        drop.Spawn();
        return drop;
    }

    public SmallHealthRecover AddSmallHealthRecover(Vector origin)
    {
        SmallHealthRecover item = Entities.Create<SmallHealthRecover>(new
        {
            Origin = origin,
            DurationFrames = 0
        });

        item.Place();
        return item;
    }

    public BigHealthRecover AddBigHealthRecover(Vector origin)
    {
        BigHealthRecover item = Entities.Create<BigHealthRecover>(new
        {
            Origin = origin,
            DurationFrames = 0
        });

        item.Place();
        return item;
    }

    public SmallAmmoRecover AddSmallAmmoRecover(Vector origin)
    {
        SmallAmmoRecover item = Entities.Create<SmallAmmoRecover>(new
        {
            Origin = origin,
            DurationFrames = 0
        });

        item.Place();
        return item;
    }

    public BigAmmoRecover AddBigAmmoRecover(Vector origin)
    {
        BigAmmoRecover item = Entities.Create<BigAmmoRecover>(new
        {
            Origin = origin,
            DurationFrames = 0
        });

        item.Place();
        return item;
    }

    public LifeUp AddLifeUp(Vector origin)
    {
        LifeUp item = Entities.Create<LifeUp>(new
        {
            Origin = origin,
            DurationFrames = 0
        });

        item.Place();
        return item;
    }

    public HeartTank AddHeartTank(Vector origin)
    {
        HeartTank item = Entities.Create<HeartTank>(new
        {
            Origin = origin
        });

        item.Place();
        return item;
    }

    public SubTankItem AddSubTank(Vector origin)
    {
        SubTankItem item = Entities.Create<SubTankItem>(new
        {
            Origin = origin
        });

        item.Place();
        return item;
    }

    internal void StartHealthRecovering(int amount)
    {
        if (PlayerProfile.SourceGame == XSharp.Engine.Content.OriginalGame.X2)
        {
            StartX2HealthRecovery(amount);
            return;
        }
        if (PlayerProfile.SourceGame == XSharp.Engine.Content.OriginalGame.X3)
        {
            x3RecoveryStarted = true;
            FreezeForUpdates(4, [X3HealthAward(initial: true)] () => X3RecoveryTick(amount));
            return;
        }
        Freeze(4, () => HealthRecoveringStep(amount));
    }

    // $01:D8D6..D8FB clamps even if capacity was reached during the wait.
    // The notification precedes the budget decrement and the release visit.
    private void X3RecoveryTick(int amount)
    {
        if (Player != null && Player.Health > 0)
        {
            Player.Health = FixedSingle.Min(Player.Health + 1, HealthCapacity);
            bool atCapacity = Player.Health >= HealthCapacity;
            PlayHealthRecoveryTick();
            if (amount > 1 && !atCapacity)
            {
                FreezeForUpdates(4, [X3HealthAward] () => X3RecoveryTick(amount - 1));
                return;
            }
        }
        FreezeForUpdates(1, FinishX3Recovery);
    }

    private void FinishX3Recovery()
    {
        // Resolve before PreThink so it observes the same gate as Think/PostThink.
        x3LateWeaponPass = HasLateWeaponPass();
        x3RecoveryReleased = true;
        HoldPlayerForCurrentUpdate();
    }

    internal void HealthRecoveringStep(int amount)
    {
        Player.Health++;
        amount--;

        PlayHealthRecoveryTick();

        if (amount > 0)
            Freeze(4, () => HealthRecoveringStep(amount));
    }

    internal void StartHeartTankAcquiring()
    {
        if (PlayerProfile.UseOriginalX1HeartTankTiming)
        {
            StartNativeX1HeartTankAcquiring();
            return;
        }
        if (PlayerProfile.SourceGame == XSharp.Engine.Content.OriginalGame.X2)
        {
            StartNativeX2HeartTankAcquiring();
            return;
        }
        if (PlayerProfile.SourceGame == XSharp.Engine.Content.OriginalGame.X3)
        {
            StartNativeX3HeartTankAcquiring();
            return;
        }
        PlayCollectionSound(Players.CollectionAudioAction.HeartTank);
        Freeze(84, () => HeartTankAcquiringStep(2));
    }

    internal void HeartTankAcquiringStep(int amount)
    {
        Player.Health++;
        HealthCapacity++;
        amount--;

        PlayHealthRecoveryTick();

        if (amount > 0)
            Freeze(4, () => HeartTankAcquiringStep(amount));

        // TODO : Implement the remaining
    }

    private void PlayHealthRecoveryTick()
    {
        PlayCollectionSound(Players.CollectionAudioAction.HealthFill);
    }

    internal void StartSubTankAcquiring()
    {
        PlayCollectionSound(Players.CollectionAudioAction.SubTank);
        Freeze(84, SubTankAcquiringStep);
    }

    internal void SubTankAcquiringStep()
    {
        // TODO : Implement
    }

    public void Freeze(int frames, Action onFreezeComplete = null)
    {
        Freezing = true;
        FreezingFrames = frames;
        OnFreezeComplete = onFreezeComplete;
        FreezingFrameCounter = 0;
    }

    public void Unfreeze()
    {
        Freezing = false;
        OnFreezeComplete?.Invoke();
    }

    internal EntityReference<BossDoor> AddBossDoor(byte eventSubId, Vector pos)
    {
        bool secondDoor = (eventSubId & 0x80) != 0;
        BossDoor door = Entities.Create<BossDoor>(new
        {
            Origin = pos,
            Bidirectional = false,
            StartBossBattle = secondDoor,
            AwaysVisible = false
        });

        door.OpeningEvent += source => DoorOpening(secondDoor);
        door.ClosedEvent += source => DoorClosing(secondDoor);
        door.Spawn();

        return door;
    }

    private void DoorOpening(bool secondDoor)
    {
        CurrentLevelDefinition?.OnBossDoorOpening(this, secondDoor);
        DispatchLevelScriptEvent("OnBossDoorOpening", XSharp.Scripting.ScriptValue.From(secondDoor));
    }
    private void DoorClosing(bool secondDoor)
    {
        CurrentLevelDefinition?.OnBossDoorClosed(this, secondDoor);
        DispatchLevelScriptEvent("OnBossDoorClosed", XSharp.Scripting.ScriptValue.From(secondDoor));
    }

    public void FreezeSprites(int frames, Action onComplete, params Sprite[] exceptions)
    {
        FreezingSprites = true;
        FreezingSpritesFrames = frames;
        FreezingSpritesFrameCounter = 0;
        OnFreezeSpritesComplete = onComplete;

        freezingSpriteExceptions.Clear();

        if (exceptions != null && exceptions.Length > 0)
            freezingSpriteExceptions.AddRange(exceptions);
    }

    public void FreezeSprites(int frames, params Sprite[] exceptions)
    {
        FreezeSprites(frames, null, exceptions);
    }

    public void FreezeSprites(params Sprite[] exceptions)
    {
        FreezeSprites(-1, null, exceptions);
    }

    internal void PrepareDoorRoom(IBossRoomPreparation room)
    {
        room.PrepareRoom();
        // Only extend the door's own freeze. Another scripted freeze may
        // have replaced it since the panel started opening.
        if (FreezingSprites && FreezingSpritesFrames == -1 && OnFreezeSpritesComplete == null &&
            Player is { CrossingBossDoor: true } player && freezingSpriteExceptions.Contains(player) &&
            room.DoorController is { } controller)
            freezingSpriteExceptions.Add(controller);
    }

    // A scripted transition can be removed before reaching its release
    // callback. Leave a replacement freeze and its completion action alone.
    internal void CancelSpriteFreezeFor(Sprite participant)
    {
        if (FreezingSprites && FreezingSpritesFrames == -1 && OnFreezeSpritesComplete == null &&
            participant != null && freezingSpriteExceptions.Contains(participant))
            UnfreezeSprites();
    }

    // A timed scene may be removed while ordinary sprites are still on
    // hold. Do not consume another scene's countdown or its callback.
    public void CancelTimedSpriteFreezeFor(Sprite owner, int frames)
    {
        if (FreezingSprites && frames > 0 && FreezingSpritesFrames == frames && OnFreezeSpritesComplete == null &&
            owner != null && freezingSpriteExceptions.Count == 1 && freezingSpriteExceptions.Contains(owner))
            UnfreezeSprites();
    }

    public void UnfreezeSprites()
    {
        FreezingSprites = false;
        OnFreezeSpritesComplete?.Invoke();
    }

    public void KillAllAliveEnemies()
    {
        foreach (var entity in Entities)
        {
            if (entity is Enemy)
                entity.Kill();
        }
    }

    public void KillAllAliveWeapons()
    {
        foreach (var entity in Entities)
        {
            if (entity is Weapon)
                entity.Kill();
        }
    }

    public void KillAllAliveEnemiesAndWeapons()
    {
        foreach (var entity in Entities)
        {
            if (entity is Enemy or Weapon)
                entity.Kill();
        }
    }

    public void PlayBossIntroOST()
    {
        PlayOST("Boss Intro", 13, 6.328125);
    }

    public void PlaySigmaBossIntroOST()
    {
        // Existing loop shared by Jedi Sigma and the X1 fortress/Vile introductions.
        PlayOST("Sigma Boss Intro", 16.418, 8.226);
    }

    public void PlayBossBatleOST()
    {
        PlayOST("Boss Battle", 57, 28.798);
    }

    public void PlaySigmaBossBatleOST()
    {
        // Existing file-specific loop: return to 0.023 s at 55.348 s.
        PlayOST("Sigma Boss Battle", 55.348, 0.023);
    }

    public void PlayJediSigmaBatleOST()
    {
        PlayOST("Jedi Sigma Battle", 35.020, 17.339);
    }

    public void PlayWolfSigmaIntroIntroOST()
    {
        PlayOST("Wolf Sigma Intro");
    }

    public void PlayWolfSigmaBatleOST()
    {
        PlayOST("Wolf Sigma Battle", 105.582, 52.020);
    }

    internal void FinishBossIntroduction()
    {
        BossIntroducing = false;
    }

    // Camera-admitted bosses already exist when their own room controller
    // requests the lock. Do not schedule a second spawn or play a door cue.
    internal bool TryBeginPlacedBoss(Boss actor, bool rematch)
    {
        if (!actor.Alive || actor.MarkedToRemove || BossBattle || Boss is { Alive: true } && Boss != actor)
            return false;

        if (rematch && Boss is { Alive: false, Spawning: false, MarkedToRemove: false } && Boss != actor)
            actor.SuspendedBoss = boss;
        Boss = actor;
        BossBattle = BossIntroducing = true;
        if (rematch)
            actor.BossDefeatedEvent += OnRematchDefeated;
        else
            actor.BossDefeatedEvent += OnBossDefeated;
        return true;
    }

    private void OnRematchDefeated(Boss actor, Player player)
    {
        if (Boss != actor) return;
        ReleasePlacedEncounter(actor, player);
        TryFinishX2Rematch(actor, player);
    }

    private void ReleasePlacedEncounter(Boss actor, Player player)
    {
        actor.BossDefeatedEvent -= OnRematchDefeated;
        BossBattle = BossIntroducing = false;
        boss = actor.SuspendedBoss;
        actor.SuspendedBoss = null;
        player.InputLocked = false;
        player.Invincible = false;
    }

    // A mid-stage encounter can yield control to a playable escape instead of
    // calling the stage victory handler. Only the current boss may release it.
    public void FinishBossEncounter(Boss actor)
    {
        if (actor == null || Boss != actor || !BossBattle) return;
        actor.BossDefeatedEvent -= OnBossDefeated;
        ReleasePlacedEncounter(actor, Player);
    }

    internal void StartBossBattle()
    {
        // A second door notification must not restart a running introduction
        // or replace the active rematch with the dormant final encounter.
        if (BossBattle)
            return;

        if (Camera is { } camera)
            foreach (var occupant in aliveEntities.OfType<Boss>())
                if (occupant.IsDoorRematchAt(camera.LeftTop) && TryBeginPlacedBoss(occupant, true))
                {
                    occupant.OnDoorRematchStarted();
                    return;
                }

        // Room entry is driven by the registered boss, independently of whether
        // the level came from an imported asset or the optional ROM adapter.
        if (Boss != null)
        {
            BossBattle = true;
            BossIntroducing = true;
            if (Boss.ControlsDoorIntroduction)
            {
                DoDelayedAction(0, Boss.Spawn);
                return;
            }

            if (TrySuspendPenguinEntry())
                return;

            if (Boss.UsesSigmaBossMusic)
                PlaySigmaBossIntroOST();
            else
                PlayBossIntroOST();

            DoDelayedAction(Boss.IntroSpawnDelay, Boss.Spawn);
        }
    }

    internal void SelectSigmaPhase(Boss phase)
    {
        Boss = phase;
        BossIntroducing = true;
        Player.InputLocked = true;
        Player.Invincible = true;
    }

    internal void StartSigmaBossBattle()
    {
        if (Boss != null)
        {
            BossBattle = true;
            BossIntroducing = true;
            // $88:C481 requests the introduction only when the pair arrives.
            DoDelayedAction(60, Boss.Spawn);
        }
    }

    public void DoDelayedAction(int frames, Action action)
    {
        DelayedAction = action;
        DelayedActionFrames = frames;
        DelayedActionFrameCounter = 0;
    }

    public void PlayBossExplosionLoop()
    {
        PlayOST("Boss Explosion", 5.651, 0.323);
    }

    public void PlayBossExplosionEnd()
    {
        PlayOST("Boss Final Explode");
    }

    internal void OnPlayerTeleported()
    {
        FadingControl.Reset();
        // On a strict X1 departure the timer still owns the completion
        // callback. Scene intensity supplies all the darkening.
        var channels = Player is { UsesX1ExitFade: true } ? FadingFlags.NONE : FadingFlags.COLORS;
        FadingControl.Start(Color.Black, 60, channels, FadingFlags.NONE, OnPlayerTeleportCompleted);
    }

    private void OnPlayerTeleportCompleted()
    {
        if (CanShowIntroPassword && Player is { IsExitingX1Intro: true })
            EnterIntroPassword();
        else if (CanShowX2RematchMenu && X2RematchMask == 0xFF &&
            GameManager.Context is Games.CampaignContext { NativeStageVariant: 4 })
            EnterX2RematchMenu();
        else if (GameManager is { } manager)
            manager.OnPlayerTeleportCompleted(this);
        else
            ReloadLevel();
    }

    internal void UpdateSpriteLayer(Sprite sprite, int newLayer)
    {
        if (sprite is HUD hud)
        {
            if (newLayer < 0 || newLayer >= huds.Length)
                throw new IndexOutOfRangeException($"Invalid layer '{newLayer}'.");

            RemoveFromRenderLayer(huds[hud.Layer], hud);
            var layer = huds[newLayer];
            layer.Add(hud);
            hud.priority = layer.Count - 1;
            hud.layer = newLayer;
            return;
        }

        if (newLayer < 0 || newLayer >= sprites.Length)
            throw new IndexOutOfRangeException($"Invalid layer '{newLayer}'.");

        RemoveFromRenderLayer(sprites[sprite.Layer], sprite);
        sprite.layer = newLayer;
        InsertIntoSpriteLayer(sprites[newLayer], sprite);
    }

    // Only reinsert the actor that switched submission lists. A scripted
    // priority on an unrelated actor must not trigger a layer-wide sort.
    internal void RefreshObjectOrder(Sprite sprite)
    {
        if (!sprite.Alive || sprite.Priority < 0 || sprite.ReleasedQueue == null) return;
        var layer = sprites[sprite.Layer];
        int current = sprite.Priority;
        if (current >= layer.Count || layer[current] != sprite) return;
        int target = sprite.GetSpawnPriority(layer);
        if (target < 0) target = layer.Count;
        if (target > current) target--;
        if (target != current) UpdateSpritePriority(sprite, target);
    }

    internal void UpdateSpritePriority(Sprite sprite, int priority)
    {
        int layerIndex = sprite.Layer;
        int lastPriority = sprite.Priority;

        if (sprite is HUD hud)
        {
            var layer = huds[layerIndex];

            if (priority < 0)
                priority = 0;
            else if (priority >= layer.Count)
                priority = layer.Count - 1;

            int start = System.Math.Min(priority, lastPriority);
            int end = System.Math.Max(priority, lastPriority);

            layer.Remove(hud);
            layer.Insert(priority, hud);

            for (int i = start; i <= end; i++)
            {
                hud = layer[i];
                hud.priority = i;
            }
        }
        else
        {
            var layer = sprites[layerIndex];

            if (priority < 0)
                priority = 0;
            else if (priority >= layer.Count)
                priority = layer.Count - 1;

            layer.Remove(sprite);

            int start = System.Math.Min(priority, lastPriority);
            int end = System.Math.Max(priority, lastPriority);

            layer.Insert(priority, sprite);

            for (int i = start; i <= end; i++)
            {
                sprite = layer[i];
                sprite.priority = i;
            }
        }
    }

    public void CallPrecacheAction(Type baseType)
    {
        PrecacheAction first = null;
        PrecacheAction previous = null;

        for (var type = baseType; type != null; type = type.BaseType)
        {
            if (precacheActions.TryGetValue(type.AssemblyQualifiedName, out var action))
            {
                first ??= action;
                previous?.Parent = action;
                break;
            }

            action = new PrecacheAction(type);
            precacheActions.Add(type.AssemblyQualifiedName, action);
            first ??= action;

            action.Method = PrecacheMethod(type);

            previous?.Parent = action;
            previous = action;
        }

        first?.Call();
    }

    public void CallPrecacheAction<EntityType>() where EntityType : Entity
    {
        CallPrecacheAction(typeof(EntityType));
    }

    private void RecallPrecacheActions()
    {
        // A per-level declaration left inactive by a map change may refer to
        // files that exist only in the previous package. Snapshot before Reset.
        var actions = precacheActions.Values.Where(action => action.Called ||
            action.Method?.GetCustomAttribute<PrecacheAttribute>()?.PerLevel != true).ToArray();
        foreach (var action in actions)
            action.Reset();
        foreach (var action in actions)
            action.Call();
        RecreateSpriteAnimationAssets();
        // The weapon meter draws a cached frame directly, outside Sprite.OnDeviceReset.
        if (LevelAssetsPrecached)
            PrecacheWeaponHudIcons();
    }

    internal void RegisterEntityClass(string className, Type type)
    {
        entityClasses.Add(className, type);
    }

    internal void RegisterEntityInput(Type type, string inputName, MethodInfo method)
    {
        entityInputs.Add((type, inputName), method);
    }

    internal void RegisterEntityOutput(Type type, string outputName, EventInfo @event)
    {
        entityOutputs.Add((type, outputName), @event);
    }

    internal Type GetEntityClass(string className)
    {
        if (entityClasses.TryGetValue(className, out var type))
            return type;

        return null;
    }

    internal MethodInfo GetInputByTarget(Entity target, string inputName)
    {
        Type type = target.GetType();
        if (entityInputs != null && entityInputs.TryGetValue((type, inputName), out var method))
            return method;

        return null;
    }

    internal EventInfo GetOutputByTarget(Entity target, string outputName)
    {
        Type type = target.GetType();
        if (entityOutputs != null && entityOutputs.TryGetValue((type, outputName), out var @event))
            return @event;

        return null;
    }

    public abstract void WriteVertex(DataStream vbData, float x, float y, float u, float v);

    public virtual void WriteTriangle(DataStream vbData, Vector r0, Vector r1, Vector r2, Vector t0, Vector t1, Vector t2)
    {
        WriteVertex(vbData, (float) r0.X, (float) r0.Y, (float) t0.X, (float) t0.Y);
        WriteVertex(vbData, (float) r1.X, (float) r1.Y, (float) t1.X, (float) t1.Y);
        WriteVertex(vbData, (float) r2.X, (float) r2.Y, (float) t2.X, (float) t2.Y);
    }

    public virtual void WriteSquare(DataStream vbData, Vector vSource, Vector vDest, Vector srcSize, Vector dstSize, bool flipped = false, bool mirrored = false)
    {
        if (vSource.X < 0 || vSource.X > 1 || vSource.Y < 0 || vSource.Y > 1)
            throw new Exception();

        var r0 = new Vector(vDest.X, vDest.Y);
        var r1 = new Vector(vDest.X + dstSize.X, vDest.Y);
        var r2 = new Vector(vDest.X + dstSize.X, vDest.Y - dstSize.Y);
        var r3 = new Vector(vDest.X, vDest.Y - dstSize.Y);

        var t0 = new Vector(vSource.X, vSource.Y);
        var t1 = new Vector(vSource.X + srcSize.X, vSource.Y);
        var t2 = new Vector(vSource.X + srcSize.X, vSource.Y + srcSize.Y);
        var t3 = new Vector(vSource.X, vSource.Y + srcSize.Y);

        if (t0.X < 0 || t0.X > 1 || t0.Y < 0 || t0.Y > 1)
            throw new Exception();

        if (t1.X < 0 || t1.X > 1 || t1.Y < 0 || t1.Y > 1)
            throw new Exception();

        if (t2.X < 0 || t2.X > 1 || t2.Y < 0 || t2.Y > 1)
            throw new Exception();

        if (t3.X < 0 || t3.X > 1 || t3.Y < 0 || t3.Y > 1)
            throw new Exception();

        if (flipped)
        {
            if (mirrored)
            {
                WriteTriangle(vbData, r0, r1, r2, t2, t3, t0);
                WriteTriangle(vbData, r0, r2, r3, t2, t0, t1);
            }
            else
            {
                WriteTriangle(vbData, r0, r1, r2, t3, t2, t1);
                WriteTriangle(vbData, r0, r2, r3, t3, t1, t0);
            }
        }
        else if (mirrored)
        {
            WriteTriangle(vbData, r0, r1, r2, t1, t0, t3);
            WriteTriangle(vbData, r0, r2, r3, t1, t3, t2);
        }
        else
        {
            WriteTriangle(vbData, r0, r1, r2, t0, t1, t2);
            WriteTriangle(vbData, r0, r2, r3, t0, t2, t3);
        }
    }

    protected internal abstract Scene CreateScene(int id);

    public void Dispose()
    {
        Running = false;
        frameWaiter?.Dispose();
        Unload();
        GC.SuppressFinalize(this);
    }

    public Tileset AddTileset(string name, int rows, int cols)
    {
        return new Tileset(name, rows, cols);
    }

    public Tileset AddTileset(string name, Palette palette, int rows, int cols)
    {
        return new Tileset(name, palette, rows, cols);
    }

    public Tilemap AddTilemap(string name, int rows, int cols)
    {
        return new Tilemap(name, rows, cols);
    }

    public Tilemap AddTilemap(string name, Tileset tileset, int rows, int cols)
    {
        return new Tilemap(name, tileset, rows, cols);
    }

    public Content.EnemyContentRegistry Content { get; } = new();

    /// <summary>Loads selected modules before level initialization and original-object event dispatch.</summary>
    public static void Initialize<EngineType>(dynamic initializers, IEnumerable<Content.IGameContentModule> modules) where EngineType : BaseEngine
    {
        Initialize(typeof(EngineType), initializers, modules);
    }

    /// <summary>Selects a render host at runtime while preserving optional content registration.</summary>
    public static void Initialize(Type engineType, dynamic initializers, IEnumerable<Content.IGameContentModule> modules, Games.GameManager gameManager = null, Action<BaseEngine> configure = null)
    {
        ArgumentNullException.ThrowIfNull(engineType);
        ArgumentNullException.ThrowIfNull(modules);
        if (!typeof(BaseEngine).IsAssignableFrom(engineType) || engineType.IsAbstract)
            throw new ArgumentException("Expected a concrete engine host type.", nameof(engineType));
        if (Engine != null)
            throw new InvalidOperationException("The engine is already initialized.");
        var instance = (BaseEngine) Activator.CreateInstance(engineType, true);
        instance.GameManager = gameManager;
        gameManager?.Context.Validate();
        foreach (var module in modules)
            instance.Content.RegisterModule(module);
        instance.ConfigurePlayerProfileEnvironment();
        configure?.Invoke(instance);
        // Convar environment bindings are startup state, not first-frame gameplay commands.
        // Import after profile/host configuration and before any entity or asset is loaded.
        // Weapon IDs are registered during precache. Resolve the inventory and startup selection together there.
        instance.Console.ApplyEnvironment(name => name is WeaponInventoryEnvironment or WeaponSelectionEnvironment ||
            instance.ProfileVariables.Any(v => name == v.EnvironmentVariable || name == v.FallbackEnvironmentVariable)
            ? null : Environment.GetEnvironmentVariable(name));
        Engine = instance;
        instance.Initialize(initializers);
    }

    /// <summary>Override to supply scripted inputs without a keyboard or joystick.</summary>
    protected virtual Keys ReadFrameInput(out bool nextFrame)
    {
        return HandleInput(out nextFrame);
    }

    private const string CombatStateHeader = "xsharp-state:combat-v2";

    // Append demo members to preserve compiler-generated callback names embedded in legacy save states.
    private bool demoFramePending;
    private Keys lastDemoInput;

    public DemoController Demo => field ??= new DemoController(this);

    /// <summary>Default F9/F10 movie path, resolved against the application's working directory.</summary>
    public string DemoPath { get; set; } = @"demos\latest.bk2";

    /// <summary>Raised after the accepted tick's PostThink/physics phase, including the last movie frame.</summary>
    public event Action<DemoFrame> DemoFrameCompleted;

    Guid IDemoStateHost.BuildId => typeof(BaseEngine).Module.ModuleVersionId;

    IReadOnlyDictionary<string, string> IDemoStateHost.DemoMetadata
    {
        get
        {
            var metadata = new Dictionary<string, string>
            {
                ["GameName"] = GameManager?.Id ?? CurrentLevelDefinition?.Id ?? Path.GetFileNameWithoutExtension(ROMPath) ?? "XSharp",
                ["XSharpEngine"] = GetType().FullName,
                ["XSharpPlayerProfile"] = PlayerProfile.Name,
                ["XSharpBusterProfile"] = PlayerBuster.Name,
                ["XSharpCommonAudioProfile"] = CommonAudio.Name,
                ["XSharpPhysics"] = PlayerPhysics.Name,
                ["XSharpOriginalObjectSlots"] = UseOriginalObjectSlots ? "1" : "0",
                ["XSharpX1TransferTiming"] = UseX1TransferTiming ? "1" : "0",
                ["PAL"] = "0"
            };
            if (LOAD_ROM && !string.IsNullOrEmpty(ROMPath))
            {
                using var stream = File.OpenRead(ROMPath);
                metadata["SHA1"] = Convert.ToHexString(System.Security.Cryptography.SHA1.HashData(stream));
            }
            return metadata;
        }
    }

    byte[] IDemoStateHost.CaptureDemoState()
    {
        using var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream);
        Serialize(writer);
        writer.Flush();
        return stream.ToArray();
    }

    void IDemoStateHost.RestoreDemoState(ReadOnlyMemory<byte> state)
    {
        using var reader = new BinaryReader(new MemoryStream(state.ToArray(), false));
        Deserialize(reader);
        if (reader.BaseStream.Position != reader.BaseStream.Length)
            throw new InvalidDataException("The demo snapshot contains trailing state data.");
    }

    private void HandleDemoShortcuts(bool recordPressed, bool playbackPressed)
    {
        try
        {
            if (recordPressed && !wasPressingRecord)
            {
                if (Demo.Mode == DemoMode.Recording)
                {
                    var movie = Demo.StopRecording();
                    recording = false;
                    ShowInfoMessage($"Demo saved: {movie.FrameCount} frames. {DemoPath}");
                }
                else
                {
                    Demo.StartRecording(DemoPath);
                    recording = true;
                    ShowInfoMessage($"Recording demo. Press F9 to save. {DemoPath}");
                }
            }
            if (playbackPressed && !wasPressingPlayback)
            {
                if (Demo.Mode is DemoMode.Playback or DemoMode.Completed)
                {
                    Demo.StopPlayback();
                    playbacking = false;
                    ShowInfoMessage("Demo playback stopped.");
                }
                else
                {
                    var movie = Bk2MovieFile.Read(DemoPath);
                    if (!Demo.Active && Demo.IsBuildMismatch(movie))
                    {
                        ShowInfoMessage(DemoController.IncompatibleBuildMessage, severity: EngineLogSeverity.Warning);
                        return;
                    }
                    Demo.StartPlayback(movie);
                    playbacking = true;
                    ShowInfoMessage("Playing demo. Press F10 to stop; EOF holds the final frame.");
                }
            }
        }
        catch (Exception error) when (error is InvalidDataException or IOException or InvalidOperationException or UnauthorizedAccessException or ArgumentException)
        {
            ShowInfoMessage($"Demo error: {error.Message}", severity: EngineLogSeverity.Error);
        }
        finally
        {
            wasPressingRecord = recordPressed;
            wasPressingPlayback = playbackPressed;
        }
    }

    private void CompleteDemoFrame()
    {
        if (!demoFramePending)
            return;
        demoFramePending = false;
        if (DemoFrameCompleted == null)
            return;
        var origin = Player?.Origin;
        var velocity = Player?.Velocity;
        DemoFrameCompleted(new DemoFrame(FrameCounter, Demo.Position - 1, lastDemoInput,
            origin?.X.RawValue, origin?.Y.RawValue, velocity?.X.RawValue, velocity?.Y.RawValue,
            Player?.CurrentStateID, RNG.Value));
    }

    // X2 $08:E10B. The sound draw precedes the clock gate and the
    // independent X and Y draws. A failed allocation consumes all draws.
    public void EmitX2RegionBurst(Vector origin, int tick, int mask, int maskX, int maskY, Action<byte> cue)
    {
        if ((tick & 15) == 0)
            cue((RNG.NextValue() & 1) == 0 ? (byte)0x23 : (byte)0x26);
        if ((tick & mask) != 0) return;
        var shift = new Vector(RNG.NextValue() & maskX, RNG.NextValue() & maskY);
        SpawnSilentX2Explosion(origin.RoundToFloor() + shift);
    }

    // $08:E0BE allocates the X2 small effect independently for each map
    // change. The calling event supplies its own sound once for the pair.
    public void SpawnSilentX2Explosion(Vector origin)
    {
        if (Content.SilentX2Explosion is { } spawn)
        {
            spawn(this, origin);
            return;
        }

        var pool = SnesObjectPoolController.GetOrCreate(this, 0x1818, 32, 40);
        if (!pool.Pool.HasFree || !Entities.TryCreate<ExplosionEffect>(out var reference))
            return;
        var effect = reference.Target;
        if (!pool.TryReserveUntilDeath(effect, out var slot))
            throw new InvalidOperationException("Expected a free X2 explosion slot.");
        effect.Origin = slot.Address == 0 ? origin : slot.ApplyFractions(origin);
        effect.EffectSound = ExplosionEffectSound.NONE;
        effect.NativeSoundGame = XSharp.Engine.Content.OriginalGame.X2;
        effect.Spawn();
    }

    /// <summary>Spawns the shared explosion without exposing the internal effect implementation to optional content.</summary>
    public void SpawnExplosion(Vector origin, ExplosionEffectSound effectSound = ExplosionEffectSound.ENEMY_DIE_1)
    {
        CreateExplosionEffect(origin, effectSound);
    }

    /// <summary>Source identity selects the native visual pool independently of the loaded level.</summary>
    public void SpawnExplosion(Vector origin, ExplosionEffectSound effectSound, XSharp.Engine.Content.OriginalGame sourceGame)
    {
        CreateExplosionEffect(origin, effectSound, sourceGame);
    }
}
