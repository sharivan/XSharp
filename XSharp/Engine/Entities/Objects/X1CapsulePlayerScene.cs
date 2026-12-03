using XSharp.Engine.Content;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Objects;

/// <summary>Player-pass bridge for X1 capsule scenes. The enclosing body owns
/// contacts, camera, acquisition clocks and reward; this component owns native
/// wait/action38, prepared poses and forced walkout input. No inventory is granted.</summary>
public sealed class X1CapsulePlayerScene : Entity, IPlayerControlSource, IPlayerPoseEffect, IPlayerInputEffect, IPlayerPaletteEffect
{
    [Precache]
    internal static void Precache()
    {
        X1CapsulePalettes.Precache(Engine);
        X1CapsulePresentation.PrecachePlayer(Engine);
        Engine.PrecacheEntityAssets<X1CapsuleCrystalEffect>();
        Engine.PrecacheEntityAssets<X1ArmorCapsuleParticleEffect>();
        Engine.PrecacheNativeSoundContext(OriginalGame.X1);
    }
    public enum ScenePhase { Waiting, AcquisitionWait, Celebration, Walkout, Released }
    private EntityReference<Player> owner;
    private EntityReference<X1CapsuleCrystalEffect> crystal;
    private X1PlayerWaitControl wait;
    private X1CapsulePlayerAnimation celebration;
    private X1CapsulePaletteControl palette;
    private bool owned, savedInputLocked, savedInvincible;
    private Keys forcedHeld, forcedPressed;
    public Player PlayerOwner { get => owner; set => owner = Engine.Entities.GetReferenceTo(value); }
    public ScenePhase Phase { get; private set; } = ScenePhase.Released;
    public X1PlayerWaitControl.State? WaitState => wait?.Snapshot;
    public X1CapsulePlayerAnimation.State? CelebrationState => celebration?.Snapshot;
    public X1CapsulePaletteControl.State? PaletteState => palette?.Snapshot;
    public void ApplyPaletteResource(ushort resource) => palette?.Apply(resource);
    public void RestorePlayerPalette() => palette?.RestorePlayerPalette();
    public string GetPlayerPaletteName(Player player) => owned && ReferenceEquals(player, owner?.Target) &&
        palette?.PlayerResource is { } resource ? X1CapsulePalettes.PlayerKey(resource) : null;
    protected override void OnCreate()
    { base.OnCreate(); SpawnOnNear = Respawnable = KillOnOffscreen = false; }
    protected override void OnSpawn()
    {
        base.OnSpawn();
        if (PlayerOwner == null) PlayerOwner = Engine.Player;
        var player = PlayerOwner;
        if (player == null) { Kill(); return; }
        savedInputLocked = player.InputLocked; savedInvincible = player.Invincible; owned = true;
        player.InputLocked = player.Invincible = true; player.CancelBusterCharge();
        wait = new(); celebration = null; palette = new(); Phase = ScenePhase.Waiting;
    }
    /// <summary>87:CCD4 replaces the integer X word and keeps its subpixel.
    /// Capture requests action1E again; it does not freeze the last airborne pose.</summary>
    public void CaptureAt(FixedSingle centerX)
    {
        if (!owned || PlayerOwner is not { } player) return;
        player.Origin = (centerX.Floor() + player.Origin.X - player.Origin.X.Floor(), player.Origin.Y);
        wait = new(); celebration = null; forcedHeld = forcedPressed = Keys.NONE;
        Phase = ScenePhase.AcquisitionWait;
    }
    public void RequestCelebration()
    {
        if (!owned) return;
        wait?.Cancel(); celebration = new(); Phase = ScenePhase.Celebration;
    }
    public void BeginWalkout()
    {
        if (!owned) return;
        wait?.Cancel(); celebration = null; Phase = ScenePhase.Walkout;
        PlayerOwner.InputLocked = false;
    }
    public void SetWalkoutInput(Keys held, Keys pressed)
    { if (Phase == ScenePhase.Walkout) { forcedHeld = held; forcedPressed = pressed; } }
    public void Release()
    {
        if (owned && PlayerOwner is { } player)
        { player.InputLocked = savedInputLocked; player.Invincible = savedInvincible; }
        owned = false; wait?.Cancel(); celebration = null; palette?.RestorePlayerPalette(); Phase = ScenePhase.Released;
        forcedHeld = forcedPressed = Keys.NONE;
    }
    protected override void OnThink()
    {
        base.OnThink();
        if (owned && (PlayerOwner == null || !PlayerOwner.Alive || PlayerOwner.MarkedToRemove || PlayerOwner.Dying)) Kill();
    }
    public bool ControlsPlayer(Player player) => owned && ReferenceEquals(player, owner?.Target) &&
        (wait?.Active == true || Phase == ScenePhase.Celebration && celebration?.Snapshot.Finished == false);
    public PlayerControlFrame AdvancePlayerControl(Player player)
    {
        static short Q8(FixedSingle value) => unchecked((short)(value.RawValue >> (FixedSingle.FIXED_BITS_COUNT - 8)));
        if (wait?.Active == true)
        {
            var step = wait.Advance(new(player.HasFloorContact, Q8(player.Velocity.X), Q8(player.Velocity.Y)));
            return new(new(FixedSingle.FromSubpixels(step.VelocityX), FixedSingle.FromSubpixels(step.VelocityY)),
                new(FixedSingle.FromSubpixels(step.MotionX), FixedSingle.FromSubpixels(step.MotionY)),
                step.GroundPose ? PlayerState.STAND : PlayerState.FALL, step.ResetMovement);
        }
        var pose = celebration.Advance();
        if (pose.CrystalAndSound)
        {
            Engine.PlayNativeSound(OriginalGame.X1, 0x2D, "Armor capsule celebration", GetType().FullName);
            if (Engine.Entities.TryCreate<X1CapsuleCrystalEffect>(out var child, new
            { Origin = player.Origin.RoundToFloor(), Direction = player.Direction, Layer = player.Layer }))
            { crystal = child; child.Target.Spawn(); }
        }
        return new(player.Velocity, Vector.NULL_VECTOR, PlayerState.STAND);
    }
    public PlayerPoseOverlay? GetPlayerPose(Player player)
    {
        if (!owned || !ReferenceEquals(player, owner?.Target)) return null;
        bool Prepared(string key) => Engine.GetSpriteSheetByName(key) != null;
        if (celebration?.Presenting == true) return X1CapsulePresentation.SelectCelebration(Engine.PlayerArmorEquipment, Prepared);
        return wait?.Waiting == true ? X3CapsulePresentation.SelectWaitPose(Engine.PlayerArmorEquipment, wait.Image,
            Engine.PlayerProfile.SourceGame ?? OriginalGame.X1, Prepared) : null;
    }
    public void ReadPhysicalInput(Player player, Keys physical) { }
    public PlayerInputOverlay GetInputOverlay(Player player) => owned && ReferenceEquals(player, owner?.Target)
        ? new(forcedHeld, forcedPressed, ReplaceInput: true) : default;
    protected override void OnDeath() { Release(); crystal?.Target?.Kill(); base.OnDeath(); }
    protected override Box GetHitbox() => Box.EMPTY_BOX;
}
