using XSharp.Gameplay.X1;
using System.Collections.Generic;

using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Util;

namespace XSharp.Engine.Entities.Enemies.AxeMax;

public class AxeMaxTrunkBase : Sprite, IPlayerSolidContactSource
{
    #region StaticFields
    public static readonly Box HITBOX = ((0, 0), (-13, -11), (13, 6));
    #endregion

    #region Precache
    [Precache]
    internal static void Precache()
    {
        Engine.CallPrecacheAction<AxeMax>();
    }
    #endregion

    private EntityReference<AxeMax> axeMax;
    private List<EntityReference<AxeMaxTrunk>> trunkPile;
    // $80:D257 visits the projectiles in record order before $80:D271
    // runs the regular enemies. The unbounded allocator preserves creation
    // order within this pass. Legacy placements keep their editor behavior.
    internal static int ProjectilePriority(Sprite actor)
    {
        if (actor.CameraEventSlotAddress is >= 0x1428 and < 0x1628)
            return -9 + (actor.CameraEventSlotAddress - 0x1428) / 64;
        return Engine.UpdatePlayerPhysicsBeforeActors && Engine.CurrentGame == OriginalGame.X1 ? -1 : 0;
    }

    public override int ControllerPriority => AxeMax?.DeferPile == true ? ProjectilePriority(this) : base.ControllerPriority;

    internal BitSet readyTrunks;
    public X1AxeMaxRegeneration NativeRegeneration { get; } = new();

    public bool IsReady => trunkPile.Count == TrunkCount && IsAllTrunksReady();

    public bool FirstRegenerating
    {
        get;
        private set;
    }

    public bool Regenerating
    {
        get;
        private set;
    }

    public AxeMax AxeMax
    {
        get => axeMax;
        internal set => axeMax = value;
    }

    public int TrunkCount => AxeMax.TrunkCount;

    public int ThrownTrunkCount
    {
        get;
        internal set;
    }

    public IReadOnlyList<EntityReference<AxeMaxTrunk>> TrunkPile => trunkPile;

    public AxeMaxTrunkBase()
    {
    }

    protected override void OnCreate()
    {
        base.OnCreate();

        PaletteName = "axeMaxPalette";
        SpriteSheetName = "AxeMax";

        SetAnimationNames("TrunkBase");
        InitialAnimationName = "TrunkBase";

        trunkPile = [];
        readyTrunks = [];
    }

    public override FixedSingle GetGravity()
    {
        return 0;
    }

    protected override Box GetHitbox()
    {
        return HITBOX;
    }

    internal bool IsAllTrunksReady()
    {
        return trunkPile.Count == 0 || readyTrunks.TestRange(0, trunkPile.Count);
    }

    internal Vector GetTrunkPositionFromIndex(int index)
    {
        var origin = PixelOrigin;
        return (origin.X, origin.Y - 16 * (index + 1));
    }

    private static SnesObjectPoolController ProjectileSlots =>
        Engine.UseOriginalObjectSlots && Engine.CurrentGame == OriginalGame.X1
            ? SnesObjectPoolController.GetOrCreate(Engine, 0x1428, 64, 8) : null;

    // X1 Rev 1 $81:D200 allocates a projectile for the base and each log.
    // Only the integer coordinates are copied. The old speed survives until
    // the projectile's own initialization ($81:B1DF) on the next pass.
    private static bool ReserveProjectile(SnesObjectPoolController slots, Sprite actor)
    {
        if (slots == null || !slots.Pool.UsesNativeSlots)
            return true;
        if (!slots.TryReserveUntilDeath(actor, out var slot))
            return false;
        actor.CameraEventSlotAddress = slot.Address;
        actor.Origin = slot.ApplyFractions(actor.Origin);
        actor.Velocity = slots.RetainedVelocity(actor);
        return true;
    }

    internal static void RetainProjectileVelocity(Sprite actor)
    {
        if (!actor.Alive || ProjectileSlots?.Pool is not { } pool || !pool.TryGetOwnedSlot(actor.Index, out _))
            return;
        pool.WriteRetainedWord(actor.Index, 26, unchecked((ushort)(actor.Velocity.X.RawValue >> 8)));
        pool.WriteRetainedWord(actor.Index, 28, unchecked((ushort)(-actor.Velocity.Y.RawValue >> 8)));
    }

    internal bool TrySpawnBase()
    {
        // $81:D0AF..D0B8 retires the parent if the base cannot be allocated.
        if (!ReserveProjectile(ProjectileSlots, this))
            return false;
        Spawn();
        return true;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();

        playerContact = Direction.NONE;
        KillOnOffscreen = false;
        CheckCollisionWithWorld = false;
        CollisionData = CollisionData.SOLID;

        if (!AxeMax.DeferPile)
            PreparePile();
        Engine.PlayNativeSound(XSharp.Engine.Content.OriginalGame.X1, 0x7D, "Axe Max log formation", GetType().FullName);
    }

    internal void PreparePile()
    {
        FirstRegenerating = true;
        Regenerating = true;
        ThrownTrunkCount = 0;
        NativeRegeneration.Initialize();

        trunkPile.Clear();
        readyTrunks.Clear();

        for (int i = 0; i < TrunkCount; i++)
            SpawnTrunk(i, initial: true);
    }

    private void SpawnTrunk(int index, bool initial)
    {
        // Each host log also creates a hurtbox. Leave a failed attempt available
        // for the existing regeneration retry instead of creating a partial log.
        var slots = ProjectileSlots;
        if (slots is { Pool.HasFree: false } || Engine.Entities.Count > Consts.MAX_ENTITIES - 2)
            return;
        AxeMaxTrunk trunk = Engine.Entities.Create<AxeMaxTrunk>();
        trunk.TrunkBase = this;
        trunk.PrepareFormation(index, initial);
        if (!ReserveProjectile(slots, trunk))
            throw new System.InvalidOperationException("Axe Max log allocation changed.");
        trunkPile.Add(trunk);
        trunk.Spawn();
    }

    [XSharp.Serialization.NamedSnapshotOnly]
    private Direction playerContact;

    private static bool OwnsContact(Player player) =>
        Engine.UpdatePlayerPhysicsBeforeActors && Engine.CurrentGame == OriginalGame.X1 &&
        player.Physics is StrictMegaManXPhysicsProfile;

    PlayerSolidContact IPlayerSolidContactSource.GetPlayerSolidContact(Player player) =>
        OwnsContact(player) ? new(playerContact) : default;

    void IPlayerSolidContactSource.AddResolvedSolids(Player player, EntitySet<Sprite> solids)
    {
        // Let the projectile dispatcher resolve the integrated player
        // position. The wide artwork must not stop the earlier player sweep.
        if (OwnsContact(player))
            solids.Add(this);
    }

    private void ResolvePlayerContact()
    {
        playerContact = Direction.NONE;
        if (Engine.Player is not { Alive: true, NoClip: false, CheckCollisionWithSolidSprites: true,
            PlayerSpawning: false, Dying: false, IsCaptured: false, MountedVehicle: null } player ||
            !OwnsContact(player))
            return;

        var movement = AxeMaxTrunk.ResolveBody(Origin, player.Origin, player.Hitbox, out playerContact);
        if (movement != Vector.NULL_VECTOR)
            player.Origin += movement;
    }

    protected override void OnThink()
    {
        base.OnThink();

        if (!Engine.Paused)
            ResolvePlayerContact();

        // A hit removes the log synchronously. Count the new gap in this
        // update's regeneration clock and visit the next log at the same index.
        if (Engine.UpdatePlayerPhysicsBeforeActors && !Engine.Paused)
        {
            for (int i = 0; i < trunkPile.Count;)
            {
                AxeMaxTrunk trunk = trunkPile[i];
                int count = trunkPile.Count;
                trunk?.Hurtbox?.CheckPileContact();
                if (trunkPile.Count == count)
                    i++;
            }
        }

        bool throwing = AxeMax.Lumberjack is { Alive: true, MarkedToRemove: false, Throwing: true };
        if (NativeRegeneration.Advance(trunkPile.Count >= TrunkCount, throwing, trunkPile.Count > 0))
        {
            Regenerating = true;
            SpawnTrunk(trunkPile.Count, initial: false);
        }
        if (IsReady) Regenerating = false;
    }

    protected override void OnDeath()
    {
        foreach (var trunkRef in trunkPile)
        {
            var trunk = (AxeMaxTrunk) trunkRef;
            if (trunk != null)
            {
                trunk.TrunkBase = null;
                trunk.Kill();
            }
        }

        trunkPile.Clear();
        readyTrunks.Clear();

        RetainProjectileVelocity(this);
        base.OnDeath();
    }

    internal void ThrowTrunk()
    {
        if (trunkPile.Count > 0)
        {
            var trunk = (AxeMaxTrunk) trunkPile[0];
            if (trunk != null && trunk.Ready)
            {
                trunkPile.RemoveAt(0);
                readyTrunks.Clear();

                trunk.Throw(AxeMax.Direction);
                if (AxeMax.DeferPile) return;

                for (int i = 0; i < trunkPile.Count; i++)
                {
                    trunk = (AxeMaxTrunk) trunkPile[i];

                    if (trunk != null)
                    {
                        trunk.TrunkIndex = i;

                        if (trunk.Ready)
                            readyTrunks.Set(i);
                        else
                            readyTrunks.Reset(i);
                    }
                    else
                        readyTrunks.Reset(i);
                }
            }
        }
    }

    // $81:D252..D271. The old upper link survives the release. On the
    // next body dispatch the surviving log takes the lower link and enters
    // its independent descent, before the next projectile pass.
    internal void PromoteUpper()
    {
        if (!AxeMax.DeferPile || trunkPile.Count == 0) return;
        var survivor = trunkPile[0].Target;
        if (survivor is not { TrunkIndex: 1, Alive: true, MarkedToRemove: false }) return;
        survivor.TrunkIndex = 0;
        readyTrunks.Clear();
        survivor.Settle();
    }

    internal void NotifyTrunkReady(AxeMaxTrunk trunk)
    {
        if (trunk.TrunkIndex >= 0)
        {
            if (trunk.Ready)
                readyTrunks.Set(trunk.TrunkIndex);
            else
                readyTrunks.Reset(trunk.TrunkIndex);
        }

        if (trunkPile.Count == TrunkCount)
            FirstRegenerating = false;
    }

    internal void NotifyTrunkDeath(AxeMaxTrunk trunk)
    {
        if (trunk.Thrown)
            ThrownTrunkCount--;
        else
        {
            trunkPile.Remove(trunk);
            readyTrunks.Clear();
            if (AxeMax.DeferPile) return;

            for (int i = 0; i < trunkPile.Count; i++)
            {
                trunk = (AxeMaxTrunk) trunkPile[i];
                if (trunk != null)
                {
                    trunk.TrunkIndex = i;

                    if (trunk.Ready)
                        readyTrunks.Set(i);
                    else
                        readyTrunks.Reset(i);
                }
                else
                    readyTrunks.Reset(i);
            }
        }
    }
}
