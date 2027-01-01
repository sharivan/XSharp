using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies.BombBeen;
using XSharp.Engine.Entities.Enemies.Bosses.ChillPenguin;
using XSharp.Engine.Entities.Enemies.GunVolt;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Timing;

namespace XSharp.Engine;

/// <summary>Controller interrupted at a synchronous music call, before the rest of the actor pass.</summary>
public interface IX1MusicTransferClient
{
    bool CanResumeMusicTransfer(byte command);
    void OnMusicTransferred(byte command);
}

/// <summary>Traffic using the X1 small-effects pass and a vehicle-sized OBJ list.</summary>
public interface IX1HighwayTraffic { }

/// <summary>Optional X1 content contributes work without an engine dependency on its assembly.</summary>
public interface IX1HighwayController
{
    void Measure(ref X1HighwayMainWork work, int x);
}

public abstract partial class BaseEngine
{
    // A scheduler wait is expressed in accepted video inputs, never host time
    // or Present calls. A paused host and a second draw on a fast display
    // therefore cannot consume any of the budget.
    public bool UseX1TransferTiming { get; set; }
    public byte? PendingX1MusicCommand => pendingMusic?.Command;

    // Save indices, never an iterator or a closure over a live controller.
    private sealed class MusicCall
    {
        public int Owner { get; init; }
        public byte Command { get; init; }
        public int Remaining { get; set; }
        public bool InitialFreeze { get; init; }
        public bool SpritesFrozen { get; init; }
        public bool ResumeSmallEffects { get; set; }
        public bool PlayerHeld { get; init; }
        public List<int> Later { get; init; } = [];
        public int[] Completed { get; init; }
    }

    public X1GraphicsSample HighwayGraphicsSample { get; private set; }
    private X1HighwayGraphics highwayGraphics;
    private X1HighwayMainWork terrainWork;
    private int priorHighwayTiles;
    private int priorFinalExplosions;
    private int? priorDeckPlayerX;
    public bool PendingX1MainTask { get; private set; }

    public void RecordX1HighwayBreak(int columns, int neighbors)
    {
        if (TimeX1Transfers && CurrentLevel == 0)
            terrainWork.BreakTerrain(columns, neighbors);
    }

    public void RecordX1HighwayPatch(int left, int width)
    {
        if (TimeX1Transfers && CurrentLevel == 0)
            terrainWork.CollapsePatch(left, width);
    }

    public void RecordX1HighwayDeckLanding()
    {
        if (TimeX1Transfers && CurrentLevel == 0)
            terrainWork.BeeDeckLanding();
    }

    private bool TimeX1Transfers => UseX1TransferTiming && CurrentGame == OriginalGame.X1 &&
        PlayerPhysics is StrictMegaManXPhysicsProfile && UpdatePlayerPhysicsBeforeActors;

    // Only the streamed splitter requests a queue. Checkpoint selection
    // and state restore also write ObjectTile, but do not start task $10.
    internal void QueueX1ObjectGraphics(int group)
    {
        if (!TimeX1Transfers)
            return;
        highwayGraphics = X1HighwayGraphics.Start(CurrentLevel, group);
        if (highwayGraphics.Stage == 7)
            highwayGraphics = highwayGraphics with { PreviousTiles = priorHighwayTiles };
    }

    private void FinishX1HighwayGraphics()
    {
        HighwayGraphicsSample = default;
        var main = terrainWork;
        terrainWork = default;
        if (!TimeX1Transfers || CurrentLevel != 0 || Player == null || Camera == null)
        {
            priorFinalExplosions = 0;
            priorDeckPlayerX = null;
            if (TimeX1Transfers && CurrentLevel == 7 && Player != null && Camera != null)
            {
                if (highwayGraphics.Stage != CurrentLevel)
                    highwayGraphics = default;
                FinishX1KuwangerGraphics();
            }
            else if (TimeX1Transfers && CurrentLevel == 8 && Player != null && Camera != null)
            {
                // A late main pass can span two video samples while both
                // graphics tasks are idle. Retain the prior tile demand.
                if (highwayGraphics.Stage != CurrentLevel)
                    highwayGraphics = default;
                FinishX1StageGraphics();
            }
            else
            {
                priorHighwayTiles = 0;
                highwayGraphics = default;
            }
            return;
        }
        int columns = X1HighwayWork.ChangedColumns(lastCameraLeftTop.X.Floor(), Camera.Left.Floor());
        var (parts, tiles) = Player.X1HighwayPose();
        int left = Camera.Left.Floor();
        int cars = 0, smoke = 0, shots = 0, finalExplosions = 0;
        int chargeParts = 0;
        foreach (var entity in aliveEntities)
        {
            if (entity.MarkedToRemove || !entity.Alive)
                continue;
            int x = entity.Origin.X.Floor() - left;
            switch (entity)
            {
                case IX1HighwayController controller:
                    controller.Measure(ref main, x);
                    break;
                case BombBeen bee when main.CollapsingRoad:
                    main.BombBeen(x, bomb: false, dropping: bee.State == BombBeenState.DROPPING_BOMBS);
                    break;
                case BombBeenBomb when main.CollapsingRoad:
                    main.BombBeen(x, bomb: true);
                    break;
                case ChargingEffect charge when charge.NativeParticleStage > 0:
                    chargeParts = System.Math.Min(8, 2 + 2 * (charge.NativeParticleImage / 2));
                    if (main.CollapsingRoad)
                        main.Submit(chargeParts, x);
                    break;
                case GunVolt gun:
                    main.GunVolt(gun.OriginalControl.Image, x);
                    break;
                case BusterLemon:
                    main.Shot(1, x);
                    break;
                case BusterSemiCharged semi:
                    main.Shot(semi.Hitting || semi.Exploding ? 6 : 8, x);
                    break;
                case X1LemonImpact:
                    main.Submit(4, x);
                    break;
                case X1SmallExplosionEffect burst:
                    main.Explosion(burst.FrameCounter, x, burst.Visible);
                    if (burst.Visible && burst.FrameCounter == 21)
                        finalExplosions++;
                    break;
            }
            if (entity is IX1HighwayTraffic)
                cars++;
            else if (entity is X1BossSmoke { UpdateAfterCamera: true })
                smoke++;
            else if (entity is X1FullCharge shot)
            {
                shots++;
                tiles += shot.X1TransferTiles;
            }
        }
        int playerX = Player.Origin.X.Floor();
        if (main.FallingDeck)
        {
            // $81:83A6 and $81:8411 start movement on the next controller
            // dispatch. The transition itself still draws the previous pose.
            int frame = Player.CurrentAnimation?.CurrentFrame ?? 0;
            bool enteringMotion = Player.PreWalking && frame == 1 || Player.WalkingOnly && frame == 2;
            if (Player.Standing && Player.Shooting)
            {
                parts = 7; // Image $32 is reloaded every other tick.
                if ((frame & 1) == 0)
                    tiles += 30;
            }
            else if (Player.PreWalking && frame > 0 || Player.WalkingOnly && frame == 1)
            {
                parts = 9; // Image $51
                if (Player.PreWalking && frame == 1)
                    tiles += 30;
            }
            main.BeePlayer(priorDeckPlayerX is int previous && previous != playerX, enteringMotion);
            main.BeeRetiredExplosions(priorFinalExplosions);
        }
        if (main.HasRoadAttacker)
        {
            main.RoadPlayer(Player.WalkingOnly, Player.Falling, chargeParts > 0);
            if (chargeParts > 0)
                main.Submit(chargeParts, playerX - left);
        }
        // $81:8271 alternates the player OBJ pass during damage protection.
        // This does not cancel the tile transfer at $81:818A.
        if (!main.HasRoadAttacker || Player.RemainingInvincibilityFrames <= 0 || (Player.X1LogicPhase & 1) != 0)
            main.Submit(parts, playerX - left);
        priorDeckPlayerX = main.FallingDeck ? playerX : null;
        priorFinalExplosions = finalExplosions;
        PendingX1MainTask = main.Overruns(columns, priorHighwayTiles);
        priorHighwayTiles = tiles;
        if (PendingX1MainTask || !highwayGraphics.Active)
            return;

        var work = new X1HighwayWork(columns, parts, Player.X1BusterChargeState.Phase >= 4,
            Player.Falling, cars, smoke, shots, tiles)
        {
            MainClocks = main.HasRoadAttacker ? main.Clocks(columns, 0) : null
        };
        AdvanceHighwayDecoder(work);
    }

    private void AdvanceHighwayDecoder(X1HighwayWork work)
    {
        highwayGraphics = highwayGraphics.Advance(work, out var sample, out bool overrun);
        HighwayGraphicsSample = sample;
        PendingX1MainTask = highwayGraphics.SuspendedClocks > 0;
        if (overrun)
            missedDispatches++;
    }

    private sealed record TransferState(MusicCall Call, int MissedDispatches, X1HighwayGraphics Graphics = default,
        int PriorTiles = 0, bool MainTask = false, int FinalExplosions = 0, int? DeckPlayerX = null);
    private MusicCall pendingMusic;
    private int missedDispatches;
    private Entity activeTransferClient;

    internal bool AwaitingMusicReturn(Entity caller) => pendingMusic?.Owner == caller.Index;

    /// <summary>Request a carrier-sequence cue. True means that the caller
    /// must defer the code after the call to OnMusicTransferred.</summary>
    public bool RequestX1IntroMusic(Entity caller, byte command)
    {
        var cost = X1TransferBudget.ForIntroMusic(command);
        if (caller == null || caller != activeTransferClient || cost.UploadTicks == 0 || pendingMusic != null)
        {
            PlayNativeMusic(OriginalGame.X1, command);
            return false;
        }

        SuspendX1Music(caller, command, cost);
        return true;
    }

    // Rev 1 $81:B537 sets +$34 to 60 before the optional $2E call.
    // $81:B546 decrements it for the first time on return. The host
    // receives the room handoff at the end of the door's PostThink, while
    // the placed boss is still dormant. Only the later small-effect pass
    // has yet to run. The player and earlier actors must not run twice.
    private const byte PenguinEntryCue = 0x2E;
    private static readonly X1TransferBudget PenguinEntryTransfer = new(4, 4);

    private bool CanBeginPenguinEntry =>
        TimeX1Transfers && CurrentLevel == 8 && BossBattle && BossIntroducing && DelayedAction == null &&
        Boss is ChillPenguin { Alive: false, Dead: false, MarkedToRemove: false } penguin &&
        (!penguin.Spawning || penguin.WaitingForDoor);

    private bool TrySuspendPenguinEntry()
    {
        if (!CanBeginPenguinEntry || pendingMusic != null || PendingX1MainTask || missedDispatches != 0)
            return false;
        pendingMusic = new()
        {
            Owner = Boss.Index, Command = PenguinEntryCue,
            Remaining = PenguinEntryTransfer.UploadTicks, Completed = []
        };
        NativeMusicRequested?.Invoke(OriginalGame.X1, PenguinEntryCue);
        return true;
    }

    private bool CanResumePenguinEntry(MusicCall call) =>
        CanBeginPenguinEntry && Boss.Index == call.Owner && call.Completed is { Length: 0 } &&
        call.Later is { Count: 0 } && !call.InitialFreeze && !call.SpritesFrozen && !call.PlayerHeld;

    // Rev 1 $80:87A2 saves $81:B61C on the last HP visit.
    // Six interrupts retain this particular caller. The return finishes
    // its actor pass without another skipped stage dispatch.
    private static readonly X1TransferBudget PenguinBattleTransfer = new(6, 6);

    internal void RequestX1PenguinBattleMusic(ChillPenguin caller)
    {
        if (caller != null && caller == activeTransferClient && pendingMusic == null &&
            caller.CanTransferBattleCue)
            SuspendX1Music(caller, ChillPenguin.BattleCue, PenguinBattleTransfer);
    }

    private void SuspendX1Music(Entity caller, byte command, X1TransferBudget cost)
    {
        NativeMusicRequested?.Invoke(OriginalGame.X1, command);
        pendingMusic = new()
        {
            Owner = caller.Index, Command = command, Remaining = cost.UploadTicks,
            InitialFreeze = dispatchInitialFreeze, SpritesFrozen = dispatchSpritesFrozen,
            Completed = earlyPostThinkEntities.Select(e => e.Index).ToArray(), PlayerHeld = holdPlayerForCurrentUpdate
        };
        missedDispatches += cost.HeldTicks - cost.UploadTicks;
    }

    /// <summary>A completed decoder task can overrun the last scheduler poll.</summary>
    public void MissX1GraphicsDispatch(Entity caller)
    {
        if (caller != null && caller == activeTransferClient)
            missedDispatches++;
    }

    private bool dispatchInitialFreeze, dispatchSpritesFrozen;

    private void DispatchRemainingActors(IEnumerable<Entity> actors, bool initialFreeze, bool spritesFrozen, bool lateChain = false)
    {
        bool CanUpdate(Entity e) => !(FreezingSprites != initialFreeze ? FreezingSprites : spritesFrozen) ||
            e is not Sprite || freezingSpriteExceptions.Contains(e);
        bool timed = TimeX1Transfers;
        foreach (var entity in actors)
        {
            if (pendingMusic != null)
            {
                pendingMusic.Later.Add(entity.Index);
                continue;
            }
            if (!CanUpdateGameplayEntity(entity) || entity == Player || entity == Camera ||
                (!x3LateWeaponPass && !lateChain && IsPlayerWeapon(entity)) || entity.UpdateAfterCamera || !CanUpdate(entity))
                continue;

            if (timed && entity is IX1MusicTransferClient)
            {
                activeTransferClient = entity;
                dispatchInitialFreeze = initialFreeze;
                dispatchSpritesFrozen = spritesFrozen;
                try { entity.DoFrame(); }
                finally { activeTransferClient = null; }
            }
            else
                entity.DoFrame();

            // X1 $80:D257 completes the hostile shot pass before $D271.
            // A killing hit in the enemy pass can freeze later PostThink
            // calls, but must not cancel the projectile's final movement.
            if (UpdatePlayerPhysicsBeforeActors && (IsPlayerWeapon(entity) ||
                CurrentGame == OriginalGame.X1 && entity is IX1HostileProjectile { FinishMotionBeforeEnemies: true }))
            {
                entity.PostThink();
                earlyPostThinkEntities.Add(entity);
            }
        }
        if (pendingMusic == null)
            InitializeLateSpawns(CanUpdate);
    }

    // Return true only on the return from the call. The rest of that single
    // update (world, camera, PostThink and outputs) must finish exactly once.
    private bool AdvanceX1Transfer()
    {
        if (PendingX1MainTask)
        {
            PendingX1MainTask = false;
            if (highwayGraphics.SuspendedClocks > 0)
                AdvanceHighwayDecoder(default);
            return false;
        }
        if (pendingMusic is not { } call)
        {
            if (highwayGraphics.Active)
                HighwayGraphicsSample = highwayGraphics.CompletedDecode();
            missedDispatches--;
            return false;
        }
        if (--call.Remaining > 0)
            return false;

        pendingMusic = null;
        if (call.Command == PenguinEntryCue)
        {
            if (CanResumePenguinEntry(call))
            {
                PlayBossIntroOST();
                DoDelayedAction(Boss.IntroSpawnDelay, Boss.Spawn);
                ResumePenguinDoorGraphics();
                if (call.ResumeSmallEffects)
                {
                    // $80:D380 follows the blocked $81:B545. Finish this
                    // visit now, before polling another gameplay input.
                    RunAfterCameraControllers(FreezingSprites, resumeSmallEffects: true);
                    FinishAfterCameraControllers(resumeSmallEffects: true);
                }
            }
            return false;
        }
        foreach (int index in call.Completed)
            earlyPostThinkEntities.Add(Entities[index]);
        holdPlayerForCurrentUpdate = call.PlayerHeld;
        var owner = Entities[call.Owner];
        // Penguin starts the already precached boss track through its own
        // callback, preserving the host's existing loop and asset choice.
        if (owner is not ChillPenguin || call.Command != ChillPenguin.BattleCue)
            PlayPreparedNativeMusic(OriginalGame.X1, call.Command);
        if (owner is IX1MusicTransferClient client && owner.Alive && !owner.MarkedToRemove)
        {
            try
            {
                client.OnMusicTransferred(call.Command);
                owner.CompleteThink();
            }
            catch (EntityCapacityException) { /* Same admission policy as Entity.DoFrame. */ }
        }
        DispatchRemainingActors(call.Later.Select(index => Entities[index]), call.InitialFreeze, call.SpritesFrozen);
        return FinishGameplayUpdate();
    }

    private void ResetX1Transfers()
    {
        pendingMusic = null;
        missedDispatches = 0;
        priorHighwayTiles = 0;
        priorFinalExplosions = 0;
        priorDeckPlayerX = null;
        PendingX1MainTask = false;
        terrainWork = default;
        highwayGraphics = default;
        HighwayGraphicsSample = default;
    }

    internal string CaptureX1Transfers() => pendingMusic == null && missedDispatches == 0 && !highwayGraphics.Active &&
        priorHighwayTiles == 0 && !PendingX1MainTask && priorFinalExplosions == 0 && priorDeckPlayerX == null ? null :
        JsonSerializer.Serialize(new TransferState(pendingMusic, missedDispatches, highwayGraphics, priorHighwayTiles,
            PendingX1MainTask, priorFinalExplosions, priorDeckPlayerX));

    internal void RestoreX1Transfers(string data)
    {
        if (data == null)
        {
            ResetX1Transfers();
            return;
        }
        var state = JsonSerializer.Deserialize<TransferState>(data);
        if (state == null || state.MissedDispatches is < 0 or > 1 || !state.Graphics.IsValid() ||
            (uint)state.PriorTiles > 255 || (uint)state.FinalExplosions > 255 ||
            state.Graphics.SuspendedClocks > 0 && !state.MainTask ||
            state.MainTask && (state.Call != null || state.MissedDispatches != 0))
            throw new InvalidDataException("Invalid X1 transfer clock.");
        if (state.Call is { } call)
        {
            var cost = call.Command switch
            {
                PenguinEntryCue => PenguinEntryTransfer,
                ChillPenguin.BattleCue when Boss is ChillPenguin && Boss.Index == call.Owner => PenguinBattleTransfer,
                _ => X1TransferBudget.ForIntroMusic(call.Command)
            };
            bool Missing(int i) => (uint)i >= Entities.Items.Count || Entities[i] == null;
            if (call.Remaining < 1 || call.Remaining > cost.UploadTicks ||
                state.MissedDispatches != cost.HeldTicks - cost.UploadTicks ||
                Missing(call.Owner) || Entities[call.Owner] is not IX1MusicTransferClient owner ||
                !(call.Command == PenguinEntryCue ? CanResumePenguinEntry(call) : owner.CanResumeMusicTransfer(call.Command)) ||
                call.ResumeSmallEffects && call.Command != PenguinEntryCue ||
                call.Later == null || call.Completed == null || call.Completed.Any(Missing) ||
                call.Later.Contains(call.Owner) || call.Later.Any(Missing) ||
                call.Later.Distinct().Count() != call.Later.Count)
                throw new InvalidDataException("Invalid suspended X1 controller pass.");
        }
        HighwayGraphicsSample = default;
        terrainWork = default;
        priorHighwayTiles = state.PriorTiles;
        priorFinalExplosions = state.FinalExplosions;
        priorDeckPlayerX = state.DeckPlayerX;
        PendingX1MainTask = state.MainTask;
        highwayGraphics = state.Graphics;
        pendingMusic = state.Call;
        missedDispatches = state.MissedDispatches;
    }
}
