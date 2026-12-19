using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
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
        public bool PlayerHeld { get; init; }
        public List<int> Later { get; init; } = [];
        public int[] Completed { get; init; }
    }

    public X1GraphicsSample HighwayGraphicsSample { get; private set; }
    private X1HighwayGraphics highwayGraphics;
    private X1HighwayMainWork terrainWork;
    private int priorHighwayTiles;
    public bool PendingX1MainTask { get; private set; }

    public void RecordX1HighwayBreak(int columns, int neighbors)
    {
        if (TimeX1Transfers && CurrentLevel == 0)
            terrainWork.BreakTerrain(columns, neighbors);
    }

    private bool TimeX1Transfers => UseX1TransferTiming && CurrentGame == OriginalGame.X1 &&
        PlayerPhysics is StrictMegaManXPhysicsProfile && UpdatePlayerPhysicsBeforeActors;

    // Only the streamed splitter requests a queue. Checkpoint selection
    // and state restore also write ObjectTile, but do not start task $10.
    internal void QueueX1ObjectGraphics(int group)
    {
        if (TimeX1Transfers && CurrentLevel == 0)
            highwayGraphics = X1HighwayGraphics.Start(group);
    }

    private void FinishX1HighwayGraphics()
    {
        HighwayGraphicsSample = default;
        var main = terrainWork;
        terrainWork = default;
        if (!TimeX1Transfers || CurrentLevel != 0 || Player == null || Camera == null)
        {
            priorHighwayTiles = 0;
            highwayGraphics = default;
            return;
        }
        int columns = X1HighwayWork.ChangedColumns(lastCameraLeftTop.X.Floor(), Camera.Left.Floor());
        var (parts, tiles) = Player.X1HighwayPose();
        main.Submit(parts, Player.Origin.X.Floor() - Camera.Left.Floor());
        int left = Camera.Left.Floor();
        int cars = 0, smoke = 0, shots = 0;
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
                case GunVolt gun:
                    main.GunVolt(gun.OriginalControl.Image, x);
                    break;
                case BusterLemon:
                    main.Shot(1, x);
                    break;
                case BusterSemiCharged semi:
                    main.Shot(semi.Hitting || semi.Exploding ? 6 : 8, x);
                    break;
                case X1LemonImpact or X1SmallExplosionEffect:
                    main.Submit(4, x);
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
        PendingX1MainTask = main.Overruns(columns, priorHighwayTiles);
        priorHighwayTiles = tiles;
        if (PendingX1MainTask || !highwayGraphics.Active)
            return;

        var work = new X1HighwayWork(columns, parts, Player.X1BusterChargeState.Phase >= 4,
            Player.Falling, cars, smoke, shots, tiles);
        highwayGraphics = highwayGraphics.Advance(work, out var sample, out bool overrun);
        HighwayGraphicsSample = sample;
        if (overrun)
            missedDispatches++;
    }

    private sealed record TransferState(MusicCall Call, int MissedDispatches, X1HighwayGraphics Graphics = default,
        int PriorTiles = 0, bool MainTask = false);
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

        NativeMusicRequested?.Invoke(OriginalGame.X1, command);
        pendingMusic = new()
        {
            Owner = caller.Index, Command = command, Remaining = cost.UploadTicks,
            InitialFreeze = dispatchInitialFreeze, SpritesFrozen = dispatchSpritesFrozen,
            Completed = earlyPostThinkEntities.Select(e => e.Index).ToArray(), PlayerHeld = holdPlayerForCurrentUpdate
        };
        missedDispatches += cost.HeldTicks - cost.UploadTicks;
        return true;
    }

    /// <summary>A completed decoder task can overrun the last scheduler poll.</summary>
    public void MissX1GraphicsDispatch(Entity caller)
    {
        if (caller != null && caller == activeTransferClient)
            missedDispatches++;
    }

    private bool dispatchInitialFreeze, dispatchSpritesFrozen;

    private void DispatchRemainingActors(IEnumerable<Entity> actors, bool initialFreeze, bool spritesFrozen)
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
                (!x3LateWeaponPass && IsPlayerWeapon(entity)) || entity.UpdateAfterCamera || !CanUpdate(entity))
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

            if (UpdatePlayerPhysicsBeforeActors && IsPlayerWeapon(entity))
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
        foreach (int index in call.Completed)
            earlyPostThinkEntities.Add(Entities[index]);
        holdPlayerForCurrentUpdate = call.PlayerHeld;
        PlayPreparedNativeMusic(OriginalGame.X1, call.Command);
        var owner = Entities[call.Owner];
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
        PendingX1MainTask = false;
        terrainWork = default;
        highwayGraphics = default;
        HighwayGraphicsSample = default;
    }

    internal string CaptureX1Transfers() => pendingMusic == null && missedDispatches == 0 && !highwayGraphics.Active &&
        priorHighwayTiles == 0 && !PendingX1MainTask ? null :
        JsonSerializer.Serialize(new TransferState(pendingMusic, missedDispatches, highwayGraphics, priorHighwayTiles, PendingX1MainTask));

    internal void RestoreX1Transfers(string data)
    {
        if (data == null)
        {
            ResetX1Transfers();
            return;
        }
        var state = JsonSerializer.Deserialize<TransferState>(data);
        if (state == null || state.MissedDispatches is < 0 or > 1 || !state.Graphics.IsValid() ||
            (uint)state.PriorTiles > 255 || state.MainTask && (state.Call != null || state.MissedDispatches != 0))
            throw new InvalidDataException("Invalid X1 transfer clock.");
        if (state.Call is { } call)
        {
            var cost = X1TransferBudget.ForIntroMusic(call.Command);
            bool Missing(int i) => (uint)i >= Entities.Items.Count || Entities[i] == null;
            if (call.Remaining < 1 || call.Remaining > cost.UploadTicks ||
                state.MissedDispatches != cost.HeldTicks - cost.UploadTicks ||
                Missing(call.Owner) || Entities[call.Owner] is not IX1MusicTransferClient owner ||
                !owner.CanResumeMusicTransfer(call.Command) ||
                call.Later == null || call.Completed == null || call.Completed.Any(Missing) ||
                call.Later.Contains(call.Owner) || call.Later.Any(Missing) ||
                call.Later.Distinct().Count() != call.Later.Count)
                throw new InvalidDataException("Invalid suspended X1 controller pass.");
        }
        HighwayGraphicsSample = default;
        terrainWork = default;
        priorHighwayTiles = state.PriorTiles;
        PendingX1MainTask = state.MainTask;
        highwayGraphics = state.Graphics;
        pendingMusic = state.Call;
        missedDispatches = state.MissedDispatches;
    }
}
