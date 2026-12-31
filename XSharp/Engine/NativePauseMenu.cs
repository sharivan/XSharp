using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.Json;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Menus;
using XSharp.Graphics;
using XSharp.Graphics.Snes;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private static readonly string[] X1MenuWeaponIds = ["homing_torpedo", "chameleon_sting", "rolling_shield", "fire_wave",
        "storm_tornado", "electric_spark", "boomerang_cutter", "shotgun_ice"];
    private static readonly string[] X2MenuWeaponIds = ["crystal_hunter", "bubble_splash", "silk_shot", "spin_wheel",
        "sonic_slicer", "strike_chain", "magnet_mine", "speed_burner", "giga_crush", "item_tracer"];
    private static readonly string[] X3MenuWeaponIds = ["acid_burst", "parasitic_bomb", "triad_thunder", "spinning_blade",
        "ray_splasher", "gravity_well", "frost_shield", "tornado_fang", "hyper_charge"];
    private readonly Dictionary<int, string> nativeMenuWeaponBindings = new();
    private INativePauseMenuController nativePauseController = new X2PauseMenuController();
    private bool nativeWeaponCursorMoved;
    private SnesMenuPackage nativePausePackage;
    private INativePauseMenuRaster nativePauseRaster;
    private NativePauseMenuClock nativePauseClock;
    private OriginalGame nativePauseClockGame;
    private bool pendingNativeStageExit;
    private readonly NativePauseMusicEnvelope nativePauseMusic = new();
    private void AdvanceNativePauseMusic()
    {
        nativePauseMusic.Advance();
        AdvanceStageMusicEffects();
        ApplyNativePauseMusicGain();
    }
    private void ApplyNativePauseMusicGain()
    {
        if (soundChannels != null && soundChannels.Count > 3)
            soundChannels[3].TransitionGain = nativePauseMusic.Gain * StageMusicEffectsGain;
    }
    private NativePauseMenuVideo nativePauseVideo;
    private bool nativeX1ReserveCompletedThisFrame;
    private bool nativePauseStageBrightnessApplied;
    private int? NativePauseStageBrightness => Paused && PauseMenu?.SourceGame != null &&
        nativePauseVideo?.Front.ShowsEquipment == false ? nativePauseVideo.Front.Brightness : null;
    private int lastNativePauseBrightness = -1;
    /// <summary>Native transition state; custom menus have no native clock.</summary>
    public NativePauseMenuPhase? NativePausePhase => PauseMenu?.SourceGame == null ? null : nativePauseClock?.Phase;
    private ITexture nativePauseTexture;
    private ITexture nativePauseViewportTexture;
    private uint[] nativePauseViewportPixels;
    private int[] nativePauseViewportRow;
    private int nativePauseViewportWidth, nativePauseViewportHeight;
    private NativePauseLayoutMode lastNativePauseLayout;
    private NativePauseLayoutMode? pauseLayoutOverride;
    private NativePauseLayoutMode EffectivePauseLayout => pauseLayoutOverride ?? PauseMenu.NativeLayout;
    private NativePauseMenuView lastNativePauseView;
    private readonly uint[] nativePausePixels = new uint[256 * 224];
    private readonly int[] nativePauseRow = new int[256];

    /// <summary>Bind an authored weapon to an original menu slot before loading a level.
    /// X1 uses slots 1..8, X2 uses 1..10, X3 uses 1..9; slot zero is always the buster.</summary>
    public void BindNativePauseMenuWeapon(int slot, string weaponId)
    {
        RequireAssetPrecache(nameof(BindNativePauseMenuWeapon));
        if (slot is < 1 or > 10)
            throw new ArgumentOutOfRangeException(nameof(slot));
        ArgumentException.ThrowIfNullOrWhiteSpace(weaponId);
        if (nativeMenuWeaponBindings.Any(binding => binding.Key != slot && binding.Value == weaponId))
            throw new ArgumentException("The weapon is already bound to another menu slot.", nameof(weaponId));
        nativeMenuWeaponBindings[slot] = weaponId;
    }
    private string[] NativeMenuWeaponIds => PauseMenu?.SourceGame switch
    {
        OriginalGame.X1 => X1MenuWeaponIds,
        OriginalGame.X3 => X3MenuWeaponIds,
        _ => X2MenuWeaponIds
    };
    private string NativeMenuWeapon(int slot)
    {
        return nativeMenuWeaponBindings.GetValueOrDefault(slot, NativeMenuWeaponIds[slot - 1]);
    }

    /// <summary>Tests the native stage's acquired-weapon bit through the host inventory.
    /// Menu slot overrides apply only when the menu belongs to that same game.</summary>
    public bool HasNativeStageExitWeapon(OriginalGame game, int stage)
    {
        int slot = NativeStageExitRules.RequiredWeaponSlot(game.ToString(), stage);
        if (slot < 1)
            return false;
        // Imported stage flags exist even when the host lacks a playable
        // controller for the corresponding weapon. Input-only replays have no import.
        if (game == OriginalGame.X3 && Demo.ImportedStart is { Game: OriginalGame.X3 } start)
            return start.HasX3Weapon(slot);
        string[] ids = game switch
        {
            OriginalGame.X1 => X1MenuWeaponIds,
            OriginalGame.X2 => X2MenuWeaponIds,
            OriginalGame.X3 => X3MenuWeaponIds,
            _ => throw new ArgumentOutOfRangeException(nameof(game))
        };
        string id = PauseMenu?.SourceGame == game ? nativeMenuWeaponBindings.GetValueOrDefault(slot, ids[slot - 1]) : ids[slot - 1];
        return UnlockedSpecialWeapons.Any(weapon => weapon.Id == id);
    }
    private static INativePauseMenuController CreateNativePauseController(OriginalGame game)
    {
        return game switch
        {
            OriginalGame.X1 => new X1PauseMenuController(),
            OriginalGame.X2 => new X2PauseMenuController(),
            OriginalGame.X3 => new X3PauseMenuController(),
            _ => throw new NotSupportedException("This native menu controller is not implemented yet.")
        };
    }

    private void EnsureNativePauseController(OriginalGame game)
    {
        if (game == OriginalGame.X1 && nativePauseController is not X1PauseMenuController ||
            game == OriginalGame.X2 && nativePauseController is not X2PauseMenuController ||
            game == OriginalGame.X3 && nativePauseController is not X3PauseMenuController)
            nativePauseController = CreateNativePauseController(game);
    }
    private static NativePauseMenuTiming BaseNativePauseTiming(OriginalGame game)
    {
        return game switch
        {
            OriginalGame.X1 => NativePauseMenuTiming.X1,
            OriginalGame.X2 => NativePauseMenuTiming.X2,
            OriginalGame.X3 => NativePauseMenuTiming.X3,
            _ => throw new NotSupportedException("Unknown native menu clock.")
        };
    }

    private void EnsureNativePauseClock(OriginalGame game)
    {
        // A transaction and any save made inside it retain their original clock.
        // Resource triggers can choose a different workload at the next menu entry.
        if (nativePauseClock != null && nativePauseClockGame == game && nativePauseClock.Phase != NativePauseMenuPhase.Gameplay)
            return;
        var timing = BaseNativePauseTiming(game);
        if (CurrentLevelPackage is { } level && level.Game == game &&
            nativePausePackage?.Manifest.Game == level.Game.ToString() &&
            level.Entries["level.json"].TryGetProperty("sourceSha1", out var source) && source.GetString() == nativePausePackage.Manifest.RomSha1)
        {
            var resources = CurrentResourceState;
            var workload = nativePausePackage.Manifest.RestoreTimings.FirstOrDefault(entry => entry.Stage == level.Stage &&
                entry.ObjectTile == resources.ObjectTile && entry.BackgroundTile == resources.BackgroundTile);
            if (workload != null)
                timing = timing.WithResourceRestore(workload.RestoredAt, workload.ExitLoadInputAt, workload.ExitReadyAt);
        }
        timing = timing.WithSceneBrightness(SceneBrightness);
        if (nativePauseClock != null && nativePauseClockGame == game && nativePauseClock.Timing == timing)
            return;
        nativePauseClockGame = game;
        nativePauseClock = new(timing);
    }
    private void ResetNativePauseTransition()
    {
        nativePauseMusic.Reset();
        ApplyNativePauseMusicGain();
        nativePauseClock?.Restore(new(NativePauseMenuPhase.Gameplay, 0));
        pendingNativeStageExit = false;
        nativePauseVideo = null;
        if (PlayerInventory?.NativeX1Reserves?.Bank.Selected is >= 0 && GetNativeX1ReserveBank() is { } bank)
        {
            bank.Restore(bank.Snapshot with
            {
                Selected = -1,
                Countdown = 0,
                Gain = 0
            });
            SaveNativeX1ReserveBank();
        }
    }
    private bool TryOpenNativePauseFromInput(Keys keys)
    {
        if (PauseMenu?.SourceGame == null || paused || loadingLevel || Editing || Freezing ||
            Player is not { CanEnterNativePauseMenu: true } player || !keys.HasFlag(Keys.START) || player.Keys.HasFlag(Keys.START))
            return false;
        // Admit Start before stage RNG, actors and camera advance. The accepted frame is clock zero.
        player.PushKeys(keys);
        PauseGame();
        return true;
    }
    private bool AdvanceNativePauseInput(Keys keys)
    {
        if (PauseMenu?.SourceGame is not { } source || !paused || Player == null)
            return false;
        var menuLayout = Stage.GetMenuLayout("pause.native");
        if (!menuLayout.UpdatesEnabled) return true;
        if (!menuLayout.ReceivesInput) keys = Keys.NONE;
        EnsureNativePauseClock(source);
        nativePauseVideo ??= new(new(GetNativePauseView(), nativePauseClock.ShowsEquipment, nativePauseClock.Brightness),
            new(GetNativePauseView(), nativePauseClock.ShowsEquipment, nativePauseClock.Brightness));
        nativePauseVideo.Advance();
        nativeX1ReserveCompletedThisFrame = false;
        nativePauseClock.Advance();
        if (nativePauseClock.Phase == NativePauseMenuPhase.Gameplay)
        {
            paused = false;
            if (source == OriginalGame.X3)
                Player.ResumeHyperChargeMenu();
            return false; // The normal preparation path samples input and advances gameplay exactly once.
        }
        if (nativePauseClock.Phase == NativePauseMenuPhase.ExitReady)
        {
            // The native exit has already faded to black. Destination loading belongs to
            // the game, and must not start the unrelated outgoing-teleport sequence.
            if (pendingNativeStageExit)
            {
                pendingNativeStageExit = false;
                GameManager?.OnNativePauseMenuExit(this);
            }
            return true;
        }
        if (nativePauseClock.SamplesMappedInput)
            Player.PushKeys(keys);
        if (nativePauseClock.AcceptsMenuInput)
            UpdatePauseMenu(Player.Keys & ~Player.LastKeys);
        nativePauseVideo.Queue(new(GetNativePauseView(), nativePauseClock.ShowsEquipment, nativePauseClock.Brightness), nativeX1ReserveCompletedThisFrame,
            updateHdma: nativePauseClock.Phase == NativePauseMenuPhase.Active);
        return true;
    }
    private void PrecacheNativePauseMenu()
    {
        if (PauseMenu?.SourceGame is not { } source)
            return;

        int count = NativeMenuWeaponIds.Length;
        if (nativeMenuWeaponBindings.Keys.Any(slot => slot > count) ||
            Enumerable.Range(1, count).Select(NativeMenuWeapon).Distinct(StringComparer.Ordinal).Count() != count ||
            nativeMenuWeaponBindings.Values.Any(id => !specialWeapons.ContainsKey(id)))
            throw new InvalidOperationException("Native menu bindings must identify distinct registered weapons.");
        EnsureNativePauseController(source);
        EnsureNativePauseClock(source);
        PrecachePauseMenuExtensions();
        if (nativePausePackage == null || nativePausePackage.Manifest.Game != source.ToString())
        {
            using var encoded = OpenAssetForPrecache($"Menus/{source}/equipment.xmenu");
            nativePausePackage = SnesMenuPackage.Load(encoded);
            nativePauseRaster = source switch
            {
                OriginalGame.X1 => new X1PauseMenuRaster(nativePausePackage),
                OriginalGame.X2 => new X2PauseMenuRaster(nativePausePackage),
                OriginalGame.X3 => new X3PauseMenuRaster(nativePausePackage),
                _ => throw new NotSupportedException("Unknown native menu.")
            };
        }
        nativePauseTexture ??= CreateEmptyTexture(256, 224, Format.A8R8G8B8);
        PrepareNativePauseViewport();
        nativePauseRaster.Render(nativePausePixels, NewNativePauseView(source));
        UploadNativePausePixels();
        EnsureNativeMenuLayout();
        PrecacheNativeSoundContext(source);
        lastNativePauseView = null;
    }
    private void DisposeNativePauseMenuTexture()
    {
        DisposeNativeSettingsPresentation();
        DisposeResource(nativePauseTexture);
        nativePauseTexture = null;
        lastNativePauseView = null;
        DisposeResource(nativePauseViewportTexture);
        nativePauseViewportTexture = null;
        nativePauseViewportPixels = null;
        nativePauseViewportRow = null;
    }
    private void PrepareNativePauseViewport()
    {
        var size = NativePauseMenuLayout.Canvas(System.Math.Max(1, (int) ClientSize.Width), System.Math.Max(1, (int) ClientSize.Height));
        if (size.Width == nativePauseViewportWidth && size.Height == nativePauseViewportHeight &&
            (size == (256, 224) || nativePauseViewportTexture != null))
            return;
        DisposeResource(nativePauseViewportTexture);
        nativePauseViewportTexture = null;
        nativePauseViewportWidth = size.Width;
        nativePauseViewportHeight = size.Height;
        nativePauseViewportPixels = null;
        nativePauseViewportRow = null;
        if (size == (256, 224))
            return;
        nativePauseViewportTexture = CreateEmptyTexture(size.Width, size.Height, Format.A8R8G8B8);
        nativePauseViewportPixels = new uint[size.Width * size.Height];
        nativePauseViewportRow = new int[size.Width];
    }
    private void OpenNativePauseMenu()
    {
        if (PauseMenu?.SourceGame is not (OriginalGame.X1 or OriginalGame.X2 or OriginalGame.X3))
            return;
        EnsureNativePauseController(PauseMenu.SourceGame.Value);
        nativePauseController.Open(CurrentNativeWeaponSlot());
        nativeWeaponCursorMoved = false;
        EnsureNativePauseClock(PauseMenu.SourceGame.Value);
        nativePauseClock.Open();
        pendingNativeStageExit = false;
        nativePauseMusic.Reduce(nativePauseClock.Timing.OpeningLoadInputAt);
        pauseMenuPages?.Restore(new(0, 0, 0));
        OpenNativeX1ReserveMenu();
        if (Player != null)
        {
            var initialView = GetNativePauseView();
            nativePauseVideo = new(new(initialView, false, SceneBrightness), new(initialView, nativePauseClock.ShowsEquipment, nativePauseClock.Brightness));
        }
        else
            nativePauseVideo = null;
        lastNativePauseView = null;
        lastNativePauseBrightness = -1;
    }
    private int CurrentNativeWeaponSlot()
    {
        int slot = 0;
        if (SelectedSpecialWeapon is { } selected)
            for (int index = 1; index <= NativeMenuWeaponIds.Length; index++)
                if (NativeMenuWeapon(index) == selected.Id)
                {
                    slot = index;
                    break;
                }
        return slot;
    }
    private NativePauseMenuView NewNativePauseView(OriginalGame game)
    {
        return game switch
        {
            OriginalGame.X1 => new X1PauseMenuView(),
            OriginalGame.X2 => new X2PauseMenuView { ZeroPartsMask = (int) ((GameManager?.Context as CampaignContext)?.ZeroParts ?? X2ZeroParts.None) },
            OriginalGame.X3 => new X3PauseMenuView
            {
                PlayingZero = Player?.PlayingX3Zero == true,
                RideArmorMask = (int) (GameManager?.Context.RideArmors ?? RideArmorModels.None)
            },
            _ => throw new NotSupportedException("Unknown native menu view.")
        };
    }

    private NativePauseMenuView GetNativePauseView()
    {
        int capacity = System.Math.Clamp(HealthCapacity.Floor(), 16, 32) & ~1;
        // Each armor-N.oam keeps the original equipment nibble ($1F99/$1FD0/$1FD1).
        var parts = Player?.PlayingX3Zero == true ? ArmorParts.None : PlayerArmorParts;
        int armor = ((parts & ArmorParts.Helmet) != 0 ? 1 : 0) |
            ((parts & ArmorParts.Arms) != 0 ? 2 : 0) |
            ((parts & ArmorParts.Body) != 0 ? 4 : 0) |
            ((parts & ArmorParts.Legs) != 0 ? 8 : 0);
        int[] weapons = Enumerable.Repeat(-1, NativeMenuWeaponIds.Length).ToArray();
        var unlocked = UnlockedSpecialWeapons.ToDictionary(weapon => weapon.Id, StringComparer.Ordinal);
        for (int slot = 1; slot <= weapons.Length; slot++)
            if (unlocked.TryGetValue(NativeMenuWeapon(slot), out var weapon))
                weapons[slot - 1] = GetWeaponEnergy(weapon.Id) * 28 / weapon.EnergyCapacity;
        int[] reserves = Enumerable.Repeat(-1, 4).ToArray();
        if (PlayerInventory is { } campaign)
        {
            string[] ids = campaign.OrderedSubTanks().Take(4).ToArray();
            for (int index = 0; index < ids.Length; index++)
                reserves[index] = campaign.GetSubTankEnergy(ids[index]);
        }
        NativePauseMenuView defaults = NewNativePauseView(PauseMenu.SourceGame.Value);
        if (defaults is X1PauseMenuView && GetNativeX1ReserveBank() is { } bank)
        {
            for (int index = 0; index < 4; index++)
                reserves[index] = (bank.Raw(index) & 128) == 0 ? -1 : System.Math.Min(14, bank.Raw(index) & 15);
            defaults = ((X1PauseMenuView) defaults) with
            {
                DisplayedTankEnergy = bank.Snapshot.Display,
                NativeTankBytes = Enumerable.Range(0, 4).Select(bank.Raw).ToImmutableArray()
            };
        }
        return defaults with
        {
            Health = System.Math.Clamp(Player.Health.Floor(), 0, capacity),
            HealthCapacity = capacity,
            Lives = System.Math.Clamp(Player.Lives, 0, 9),
            ArmorMask = armor,
            Cursor = nativePauseController.Cursor,
            PreviewWeapon = nativePauseController.PreviewWeapon,
            WeaponEnergy = weapons.ToImmutableArray(),
            TankEnergy = reserves.ToImmutableArray()
        };
    }
    private bool UpdateNativePauseMenu(Keys pressed)
    {
        if (PauseMenu?.SourceGame is not (OriginalGame.X1 or OriginalGame.X2 or OriginalGame.X3))
            return false;
        ushort mapped = (ushort) ((pressed.HasFlag(Keys.START) ? 0x1000 : 0) | (pressed.HasFlag(Keys.SHOT) ? 0x4000 : 0) |
            (pressed.HasFlag(Keys.LEFT) ? 0x0200 : 0) | (pressed.HasFlag(Keys.RIGHT) ? 0x0100 : 0) |
            (pressed.HasFlag(Keys.UP) ? 0x0800 : 0) | (pressed.HasFlag(Keys.DOWN) ? 0x0400 : 0));
        // Stage exit policy is supplied by the game manager, not inferred from the stage's weapon ID.
        int preview = nativePauseController.PreviewWeapon;
        var result = nativePauseController.Update(mapped, GetNativePauseView(), GameManager?.CanExitLevel(this) == true);
        nativeWeaponCursorMoved |= nativePauseController.PreviewWeapon != preview;
        if (result.PrecedingSoundCommand >= 0)
            PlayNativeSound(PauseMenu.SourceGame.Value, (byte) result.PrecedingSoundCommand, "Pause menu", "Common");
        if (result.SoundCommand >= 0)
            PlayNativeSound(PauseMenu.SourceGame.Value, (byte) result.SoundCommand, "Pause menu", "Common");
        switch (result.Action)
        {
            case NativePauseMenuAction.Close:
                // A foreign weapon has no native cursor slot. Closing with
                // Start on the unchanged fallback must preserve that selection.
                bool keepForeign = !nativeWeaponCursorMoved && result.Slot == 0 && (pressed & Keys.START) != 0 &&
                    SelectedSpecialWeapon != null && CurrentNativeWeaponSlot() == 0;
                if (result.Slot >= 0 && !keepForeign)
                    TrySelectWeapon(result.Slot == 0 ? null : NativeMenuWeapon(result.Slot));
                ContinueGame();
                break;
            case NativePauseMenuAction.UseTank:
                // $00:C8A3 permits navigation but rejects a reserve for Zero.
                if (Player?.PlayingX3Zero == true) break;
                if (PauseMenu.SourceGame == OriginalGame.X1)
                {
                    BeginNativeX1Reserve(result.Slot);
                    break;
                }
                var id = PlayerInventory?.OrderedSubTanks().ElementAtOrDefault(result.Slot);
                if (id != null)
                    TryUseSubTank(id);
                break;
            case NativePauseMenuAction.ExitStage:
                pendingNativeStageExit = true;
                nativePauseClock.Close(exitStage: true);
                break;
        }
        return true;
    }
    private bool RenderNativePauseMenu()
    {
        if (PauseMenu?.SourceGame is not (OriginalGame.X1 or OriginalGame.X2 or OriginalGame.X3))
            return false;
        if (nativePauseTexture == null || nativePauseRaster == null)
            throw new InvalidOperationException("Native pause graphics were not precached.");
        int brightness = nativePauseVideo?.Front.Brightness ?? nativePauseClock?.Brightness ?? 15;
        if (nativePauseVideo?.Front.ShowsEquipment == false || nativePauseVideo == null && nativePauseClock is { ShowsEquipment: false })
        {
            // Renderers with the SNES postprocess already faded the frozen stage copy.
            // Other backends retain their existing alpha projection until they implement it.
            if (brightness < 15 && (brightness == 0 || !nativePauseStageBrightnessApplied))
                FillRectangle(RenderRectangle, new Color(0, 0, 0, 255 - brightness * 17));
            return true;
        }
        var view = nativePauseVideo?.Front.View ?? GetNativePauseView();
        bool changed = pauseMenuPages is { } pages && (pages.IsTransitioning || pages.CurrentPageId != "equipment") ||
            brightness != lastNativePauseBrightness || lastNativePauseLayout != EffectivePauseLayout || !view.VisuallyEquals(lastNativePauseView);
        int entityRevision = NativeMenuEntityRevision();
        if (changed || entityRevision != lastNativeMenuEntityRevision)
        {
            ComposeNativeMenuEntities(view);
            RenderPauseMenuExtensions();
            SnesMasterBrightness.Apply(nativePausePixels, brightness);
            UploadNativePausePixels();
            lastNativeMenuEntityRevision = entityRevision;
            lastNativePauseBrightness = brightness;
            lastNativePauseView = view;
            lastNativePauseLayout = EffectivePauseLayout;
        }
        var menuTexture = nativePauseViewportTexture ?? nativePauseTexture;
        if (SettingsSlideFraction > 0)
            DrawTexture(new XSharp.Math.Fixed.Geometry.Box(-StageSize.X * SettingsSlideFraction, 0, StageSize.X, StageSize.Y), menuTexture, linear: false);
        else DrawTexture(menuTexture, linear: false);
        Stage.GetMenuLayout("pause.native").RenderNativeOverlay(this);
        return true;
    }
    private void UploadNativePausePixels()
    {
        var rect = nativePauseTexture.LockRectangle();
        try
        {
            for (int y = 0; y < 224; y++)
            {
                for (int x = 0; x < 256; x++)
                    nativePauseRow[x] = unchecked((int) nativePausePixels[y * 256 + x]);
                Marshal.Copy(nativePauseRow, 0, IntPtr.Add(rect.DataPointer, y * rect.Pitch), 256);
            }
        }
        finally { nativePauseTexture.UnlockRectangle(); }
        if (nativePauseViewportTexture != null)
        {
            NativePauseMenuLayout.Compose(PauseMenu.SourceGame.Value.ToString(), nativePausePixels, nativePauseViewportPixels,
                nativePauseViewportWidth, nativePauseViewportHeight, EffectivePauseLayout,
                pauseMenuPages is { } pages && (pages.IsTransitioning || pages.CurrentPageId != "equipment"));
            var viewport = nativePauseViewportTexture.LockRectangle();
            try
            {
                for (int y = 0; y < nativePauseViewportHeight; y++)
                {
                    for (int x = 0; x < nativePauseViewportWidth; x++)
                        nativePauseViewportRow[x] = unchecked((int) nativePauseViewportPixels[y * nativePauseViewportWidth + x]);
                    Marshal.Copy(nativePauseViewportRow, 0, IntPtr.Add(viewport.DataPointer, y * viewport.Pitch), nativePauseViewportWidth);
                }
            }
            finally { nativePauseViewportTexture.UnlockRectangle(); }
        }
    }
    private sealed record NativePauseSnapshotV1(int Version, string Name, ImmutableArray<Players.PauseMenuExtensionPage> Extensions,
        X2PauseMenuController.State Cursor, Dictionary<int, string> Bindings);
    private sealed record NativePauseSnapshot(int Version, OriginalGame Game, string Name, ImmutableArray<Players.PauseMenuExtensionPage> Extensions,
        string Cursor, Dictionary<int, string> Bindings, NativePauseMenuClock.State? Clock = null, bool PendingExit = false, PausePagesSnapshot Pages = null, NativePauseVideoSnapshot Video = null,
        NativePauseMenuTiming Timing = null, NativePauseLayoutMode Layout = NativePauseLayoutMode.Responsive, NativePauseMusicEnvelope.State? Music = null,
        bool WeaponCursorMoved = false);
    private string CaptureNativePauseMenuSnapshot()
    {
        return PauseMenu?.SourceGame is not (OriginalGame.X1 or OriginalGame.X2 or OriginalGame.X3) ? null :
        JsonSerializer.Serialize(new NativePauseSnapshot(8, PauseMenu.SourceGame.Value, PauseMenu.Name, PauseMenu.ExtensionPages,
            nativePauseController.Capture(), new(nativeMenuWeaponBindings), nativePauseClock?.Snapshot, pendingNativeStageExit, CapturePauseMenuPages(), CaptureNativePauseVideo(), nativePauseClock?.Timing, EffectivePauseLayout, nativePauseMusic.Snapshot, nativeWeaponCursorMoved));
    }

    private void RestoreNativePauseMenuSnapshot(string json)
    {
        using var document = JsonDocument.Parse(json);
        NativePauseSnapshot state;
        if (document.RootElement.GetProperty("Version").GetInt32() == 1)
        {
            var old = JsonSerializer.Deserialize<NativePauseSnapshotV1>(json) ?? throw new InvalidDataException("Missing native pause state.");
            state = new(2, OriginalGame.X2, old.Name, old.Extensions, JsonSerializer.Serialize(old.Cursor), old.Bindings);
        }
        else
            state = JsonSerializer.Deserialize<NativePauseSnapshot>(json) ?? throw new InvalidDataException("Missing native pause state.");
        if (state.Version is not (2 or 3 or 4 or 5 or 6 or 7 or 8) || state.Game is not (OriginalGame.X1 or OriginalGame.X2 or OriginalGame.X3) || state.Bindings == null || state.Version == 8 && state.Timing == null)
            throw new InvalidDataException("Unsupported native pause state.");
        var profile = Players.PauseMenuProfile.FromName(state.Game.ToString()) with
        {
            Name = state.Name,
            ExtensionPages = state.Extensions,
            NativeLayout = state.Layout
        };
        profile.Validate();
        var cursor = CreateNativePauseController(state.Game);
        cursor.RestoreCapture(state.Cursor);
        int maximum = state.Game switch
        {
            OriginalGame.X1 => 8,
            OriginalGame.X3 => 9,
            _ => 10
        };
        if (state.Bindings.Any(binding => binding.Key < 1 || binding.Key > maximum || string.IsNullOrWhiteSpace(binding.Value)) ||
            state.Bindings.Values.Distinct(StringComparer.Ordinal).Count() != state.Bindings.Count)
            throw new InvalidDataException("Invalid native menu weapon bindings.");
        var restoredTiming = state.Version < 8 ? BaseNativePauseTiming(state.Game) : state.Timing;
        if (nativePauseClock == null || nativePauseClockGame != state.Game || nativePauseClock.Timing != restoredTiming)
            nativePauseClock = new(restoredTiming);
        nativePauseClockGame = state.Game;
        var clockState = state.Clock ?? new(paused ? NativePauseMenuPhase.Active : NativePauseMenuPhase.Gameplay, 0);
        // Earlier envelopes queued a generic teleport after normal closing. Migrate that
        // pending request to the native confirmation rather than resuming gameplay.
        if (state.Version < 6 && state.PendingExit)
            clockState = new(NativePauseMenuPhase.Exiting, 0);
        if (state.Version < 7 && clockState.Phase == NativePauseMenuPhase.Active)
            clockState = clockState with
            {
                Frame = 1
            };
        if (paused == (clockState.Phase == NativePauseMenuPhase.Gameplay) ||
            state.PendingExit && clockState.Phase is not (NativePauseMenuPhase.Exiting or NativePauseMenuPhase.ExitReady) ||
            clockState.Phase == NativePauseMenuPhase.Exiting && !state.PendingExit)
            throw new InvalidDataException("Native menu clock disagrees with pause state.");
        nativePauseClock.Restore(clockState);
        pendingNativeStageExit = state.PendingExit;
        nativeWeaponCursorMoved = state.WeaponCursorMoved;
        PauseMenu = profile;
        nativeMenuWeaponBindings.Clear();
        foreach (var binding in state.Bindings)
            nativeMenuWeaponBindings.Add(binding.Key, binding.Value);
        EnsureNativePauseController(state.Game);
        nativePauseController.RestoreCapture(cursor.Capture());
        RestorePauseMenuPages(state.Pages);
        RestoreNativePauseVideo(state.Game, state.Video);
        lastNativePauseView = null;
        if (state.Music is { } music)
            nativePauseMusic.Restore(music);
        else
        {
            nativePauseMusic.Reset();
            if (paused)
                nativePauseMusic.Restore(new(128, 128, 0, 0));
        }
        ApplyNativePauseMusicGain();
    }
    private sealed record NativePauseVideoFrame(string View, bool ShowsEquipment, int Brightness);
    private sealed record NativePauseVideoSnapshot(NativePauseVideoFrame Front, NativePauseVideoFrame Queued);
    private NativePauseVideoSnapshot CaptureNativePauseVideo()
    {
        if (nativePauseVideo == null)
            return null;
        NativePauseVideoFrame Capture(NativePauseMenuVideo.Frame frame) => new(JsonSerializer.Serialize(frame.View, frame.View.GetType()), frame.ShowsEquipment, frame.Brightness);
        return new(Capture(nativePauseVideo.Front), Capture(nativePauseVideo.Queued));
    }
    private void RestoreNativePauseVideo(OriginalGame game, NativePauseVideoSnapshot state)
    {
        if (state == null)
        {
            nativePauseVideo = null;
            return;
        }
        NativePauseMenuVideo.Frame Read(NativePauseVideoFrame frame)
        {
            if (frame?.View == null || frame.View.Length > 65536)
                throw new InvalidDataException("Invalid native video view.");
            Type type = game switch
            {
                OriginalGame.X1 => typeof(X1PauseMenuView),
                OriginalGame.X2 => typeof(X2PauseMenuView),
                _ => typeof(X3PauseMenuView)
            };
            var view = (NativePauseMenuView) JsonSerializer.Deserialize(frame.View, type);
            return new(view, frame.ShowsEquipment, frame.Brightness);
        }
        nativePauseVideo = new(Read(state.Front), Read(state.Queued));
    }

}
