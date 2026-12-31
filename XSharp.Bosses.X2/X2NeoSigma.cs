using System.Runtime.CompilerServices;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Engine.Players;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;
using Phase = XSharp.Bosses.X2.X2NeoSigmaControl.Phase;

namespace XSharp.Bosses.X2;

/// <summary>$29:E71A, the event in the shaft. Loading the lower room may
/// start in midair. Only $2A:DFC1 closes the ceiling, on ground contact.</summary>
public sealed class X2NeoSigma : X2HunterBody, IPlayerControlSource, IPlayerPoseEffect, IMovieActorState, IX2FlashSource
{
    private const string SceneColors = "Objects/X2/X2FinalColors.bin";
    private const string ShaftColors = "Objects/X2/X2ShaftColors.bin";
    private sealed record Lighting(Color[] Arena, Box Bounds, PaletteAnimationData? Shaft);
    private static readonly ConditionalWeakTable<BaseEngine, Lighting> palettes = new();
    private EntityReference<X2CapsuleDialogueHUD>? dialogue;
    [XSharp.Serialization.NamedSnapshotOnly] private X2PlayerWaitControl? descent;
    private int walk, speed;
    public X2NeoSigmaControl Control { get; private set; } = new();
    protected override byte? OriginalObjectQueue => 2;
    public override byte? OriginalObjectPalette => 4; // $2A:B96D, group $94.
    X2FlashWindow? IX2FlashSource.ActiveFlash
    {
        get
        {
            if (Control.State is Phase.Project or Phase.Converge)
            {
                // $2A:E05D..E0D1 starts all three channels at 16. Each pair
                // reaching the center restores four units, cycling B, G, R.
                // The thirteenth pair clears the effect before the dialogue.
                byte Level(int offset) => (byte)(16 - 4 * ((Control.Pair + offset) / 3));
                return new X2FlashWindow(0, 255, 0) { ObjectSubtraction = (Level(0), Level(1), Level(2)) };
            }
            return Control.State == Phase.Fight && Control.Charge > 0
                ? new X2FlashWindow(0, 255, (byte)Control.Charge) { YellowObjectCharge = true }
                : null;
        }
    }
    protected override string Bank => X2HunterArt.Sigma;
    protected override int Receiver => Control.Receiver;
    protected override int BodyHealth => Control.Health;
    protected override byte ResolveResponse(int row, int column) => X2NeoSigmaControl.Response(row, column);
    protected override bool ApplyDamage(int amount) => Control.ReceiveAppliedDamage(amount);
    protected override Box GetHitbox() => Control.Hitbox;
    protected override Box GetCollisionBox() => Control.TerrainBox;

    [Precache]
    internal static void Precache()
    {
        X2HunterArt.PrecacheFinal(Engine);
        X2PlayerWaitAdapter.Precache(Engine);
        Engine.PrecacheEntityAssets<X2SigmaVirus>();
        Engine.PrecacheEntityAssets<X2NeoSigmaShot>();
        Engine.PrecacheEntityAssets<X2NeoSigmaWeapon>();
        Engine.PrecacheEntityAssets<PaletteAnimation>();
        Engine.PrecacheEntityAssets<X2CapsuleDialogueHUD>();
        X2FinalAudio.Precache(Engine);
        Engine.PrecacheNativeMusic(OriginalGame.X2, 0x2D);
        if (palettes.TryGetValue(Engine, out _)) return;
        using var stream = Engine.AssetExistsForPrecache(SceneColors) ? Engine.OpenAssetForPrecache(SceneColors)
            : typeof(X2NeoSigma).Assembly.GetManifestResourceStream(SceneColors);
        if (stream == null) return;
        using var reader = new BinaryReader(stream);
        var colors = new Color[10 * 16];
        for (int i = 0; i < colors.Length; i++)
        {
            int word = reader.ReadUInt16();
            colors[i] = new((byte)((word & 31) << 3), (byte)((word >> 5 & 31) << 3),
                (byte)((word >> 10 & 31) << 3), (byte)((i & 15) == 0 ? 0 : 255));
        }
        if (stream.ReadByte() != -1) throw new InvalidDataException("Unexpected X2 final room colors.");
        palettes.Add(Engine, ReadLighting(colors));
    }

    private static Lighting ReadLighting(Color[] arena)
    {
        using var stream = Engine.AssetExistsForPrecache(ShaftColors) ? Engine.OpenAssetForPrecache(ShaftColors)
            : typeof(X2NeoSigma).Assembly.GetManifestResourceStream(ShaftColors);
        if (stream == null) return new(arena, default, null);

        using var reader = new BinaryReader(stream);
        int left = reader.ReadUInt16(), right = reader.ReadUInt16();
        int top = reader.ReadUInt16(), bottom = reader.ReadUInt16();
        var shaft = new PaletteAnimationData { FirstColor = 96, LoopFrame = 4, Frames = new PaletteAnimationFrame[5] };
        for (int i = 0; i < shaft.Frames.Length; i++)
        {
            var frame = shaft.Frames[i] = new() { Duration = reader.ReadByte(), Colors = new ushort[16] };
            for (int j = 0; j < frame.Colors.Length; j++) frame.Colors[j] = reader.ReadUInt16();
        }
        if (right <= left || bottom <= top || stream.ReadByte() != -1)
            throw new InvalidDataException("Unexpected X2 shaft palette program.");
        shaft.Validate();
        return new(arena, new Box(left, top, right - left, bottom - top), shaft);
    }

    private static void Light(int step, bool enteringShaft)
    {
        if (!palettes.TryGetValue(Engine, out var lighting)) return;
        // $2A:DF96 attempts the small allocation once. $2A:DFB9 still
        // initializes the arena bands when the pool is full.
        if (enteringShaft && lighting.Shaft != null)
            PaletteAnimation.LaunchX2SmallProgram("animations/palette-3B.json",
                lighting.Shaft, new Vector(3712, 3328), lighting.Bounds);
        var colors = lighting.Arena;
        void Apply(Palette palette)
        {
            if (palette == null || palette.Capacity < 96) return;
            palette.SetColors(16, colors.AsSpan(step * 16, 16));
            palette.SetColors(80, colors.AsSpan((5 + step) * 16, 16));
        }
        Apply(Engine.ForegroundPalette);
        if (Engine.BackgroundPalette != Engine.ForegroundPalette) Apply(Engine.BackgroundPalette);
    }

    internal static X2NeoSigma? PlaceRoom(BaseEngine engine, ushort variant, Vector origin)
    {
        if (!engine.X2FinalStage || variant != 0 || engine.CurrentLevelPackage?.NativeControllersEnabled == false)
            return null;
        var room = engine.Entities.Create<X2NeoSigma>(new { Origin = origin, SpawnOnCameraColumn = true }).Target;
        room.Place(respawnable: false);
        return room;
    }

    public override bool CanSpawnFromProximity() => base.CanSpawnFromProximity() && Engine.X2FinalStage && Reserve();

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Control = new();
        dialogue = null;
        descent = null;
        walk = speed = 0;
    }

    public bool ControlsPlayer(Player player) => (descent != null || walk != 0) && Engine.Boss == this &&
        player.Alive && !player.Dying && player.Health > 0 && !player.NoClip && !player.TakingDamage &&
        !player.PlayerSpawning && !player.Teleporting && !player.IsCaptured && !player.Shoryukening;

    public PlayerControlFrame AdvancePlayerControl(Player player)
    {
        if (walk == 0) return X2PlayerWaitAdapter.Advance(player, descent!);
        // $08:DD29 requests $3A. The wait pose remains visible on the
        // request visit and releases on the next player dispatch.
        descent = null;
        return AlignForFinalRoom(player, ref walk, ref speed);
    }

    public PlayerPoseOverlay? GetPlayerPose(Player player) =>
        descent != null && ControlsPlayer(player) ? X2PlayerWaitAdapter.SelectPose(Engine, descent) : null;

    protected override void OnThink()
    {
        var previous = Control.State;
        base.OnThink();
        if (!Engine.X2FinalStage || Engine.Player is not { Alive: true } player) return;
        if (previous == Phase.Defeat)
        {
            if (HideDefeatBody || Control.State == Phase.Reload) Visible = false;
            return;
        }
        if (previous == Phase.Replace)
        {
            if (!Engine.X2ObjectGraphicsBusy && !Engine.X2GraphicsTransfersPending)
                ReplaceBody(player);
            return;
        }
        if (previous == Phase.Waiting && (player.Dying || player.NoClip || player.Health <= 0 ||
            player.PlayerSpawning || player.Teleporting || !Reserve() || !TryBeginPlacedEncounter(rematch: true))) return;
        var input = new X2NeoSigmaControl.Input(player.PixelOrigin.X.Floor(), player.PixelOrigin.Y.Floor(),
            player.Landed && descent?.Snapshot.Phase != X2PlayerWaitControl.Phase.Air, MaterialAt)
        {
            GraphicsBusy = Engine.X2ObjectGraphicsBusy || Engine.X2GraphicsTransfersPending,
            PlayerReady = walk == 8,
            Clock = unchecked((int)ILogicClockSource.GetTick(this)),
            Random = static () => (byte)Engine.RNG.NextValue(),
            MessageOpen = X2CapsuleDialogueHUD.FortressMessageOpen(dialogue),
            Printing = dialogue?.Target?.DialogueSignals.Visible == true,
            Mouth = dialogue?.Target?.DialogueSignals.Mouth ?? 0
        };
        var result = Control.Advance(input, X2HunterArt.Get(Engine, Bank));
        if (result.Load)
        {
            player.InputLocked = player.Invincible = true;
            if (previous == Phase.Reload)
            {
                Engine.NotifyX2ObjectGraphicsRequest(14);
                return;
            }
            // $08:DCED posts $9E. Action $1E consumes the request on the
            // next player visit, then takes the previous support result
            // before advancing from the falling pose to the ground wait.
            descent = new();
            Engine.NotifyX2ObjectGraphicsRequest(15);
        }
        if (result.ColorStep is int band) Light(band, previous == Phase.Darken);
        if (result.Seal)
        {
            X2BossRoom.SetRoom(new Box(3584, 3328, 256, 224));
            X2FinalTerrain.Apply(10);
            PlaceWithoutCollision(Position(Control.X256, Control.Y256));
        }
        if (result.Align) walk = 2;
        if (result.Pair is int pair)
        {
            X2NeoSigmaShot.Launch(this, 12, pair * 2);
            X2NeoSigmaShot.Launch(this, 12, pair * 2 + 1);
        }
        if (result.Trail is int trail) X2NeoSigmaShot.Launch(this, 2, trail);
        if (result.Projection is int mode) X2NeoSigmaShot.Launch(this, mode, 0);
        if (result.Weapon is int weapon)
            for (int index = weapon == 4 ? 4 : 0; index >= 0; index--)
                X2NeoSigmaWeapon.Launch(this, weapon, index);
        if (result.DrawClaws) X2NeoSigmaShot.Launch(this, 0, 0);
        if (result.Message is byte message)
            dialogue = X2CapsuleDialogueHUD.RequestFortressMessage(Engine, message);
        if (result.Sound is byte sound)
            X2FinalAudio.Play(Engine, sound, "Sigma", GetType().FullName);
        if (result.Music is byte music && Consts.ENABLE_OST) Engine.PlayNativeMusic(SoundGame, music);
        if (previous == Phase.Gauge && Control.Health > 0) DisplayHealth();
        if (result.Release)
        {
            walk = 0;
            OnStartBattle();
        }
        if (Control.State < Phase.Speak) return;
        if (previous == Phase.Fight)
        {
            PlaceWithoutCollision(Position(Control.X256, Control.Y256));
            if (Control.Contact) ScanPlayer(player, 2);
            ScanWeapons();
            Control.FinishScan();
        }
        ShowBody(Control.X256, Control.Y256, Control.Horizontal, Control.Upward,
            Control.Right, Control.Cursor.Pose, Control.Flash);
    }

    protected override void OnDying() => BeginX2Opening();

    protected override void NotifyDefeated()
    {
        // $2A:E556 releases the shared defeat task, not the stage.
        HealthHUD.Visible = false;
        Control.EndExplosion();
    }

    private void ReplaceBody(Player player)
    {
        if (!X2SigmaVirus.TryReplace(this)) return;
        Engine.FinishBossEncounter(this);
        player.InputLocked = player.Invincible = true;
        Kill();
    }

    protected override void OnDeath()
    {
        if (Engine.Boss == this && Engine.Player is { Alive: true, Dying: false })
            Engine.FinishBossEncounter(this);
        dialogue?.Target?.Kill();
        base.OnDeath();
    }

    object IMovieActorState.DescribeMovieActor() => new
    {
        dispatch = 0x67, NativeSlot, walk, speed, state = Control.State.ToString(),
        Control.Timer, Control.Cursor, Control.Pair, Control.Pending, Control.Health
    };
}
