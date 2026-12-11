using XSharp.Gameplay.X1;
using System.Collections.Generic;

using XSharp.Engine.Collision;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Util;

namespace XSharp.Engine.Entities.Enemies.AxeMax;

public class AxeMaxTrunkBase : Sprite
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

    protected override void OnSpawn()
    {
        base.OnSpawn();

        KillOnOffscreen = false;
        CheckCollisionWithWorld = false;
        CollisionData = CollisionData.SOLID;

        FirstRegenerating = true;
        Regenerating = true;
        ThrownTrunkCount = 0;
        NativeRegeneration.Initialize();

        trunkPile.Clear();
        readyTrunks.Clear();

        for (int i = 0; i < TrunkCount; i++)
            SpawnTrunk(i);

        // The native initial base is also projectile 08 (selector 02), alongside
        // the two movable logs (selector 03). All three initialize through $81:B201.
        Engine.PlayNativeSound(XSharp.Engine.Content.OriginalGame.X1, 0x7D, "Axe Max log formation", GetType().FullName);
    }

    private void SpawnTrunk(int index)
    {
        // Each host log also creates a hurtbox. Leave a failed attempt available
        // for the existing regeneration retry instead of creating a partial log.
        if (Engine.Entities.Count > Consts.MAX_ENTITIES - 2)
            return;
        AxeMaxTrunk trunk = Engine.Entities.Create<AxeMaxTrunk>();
        trunkPile.Add(trunk);

        trunk.TrunkBase = this;
        trunk.Origin = GetTrunkPositionFromIndex(index);
        trunk.TrunkIndex = index;
        trunk.Spawn();
    }

    protected override void OnThink()
    {
        base.OnThink();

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
            SpawnTrunk(trunkPile.Count);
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
