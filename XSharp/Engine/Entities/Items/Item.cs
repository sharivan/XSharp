using XSharp.Math.Fixed.Geometry;
using static XSharp.Engine.Consts;

namespace XSharp.Engine.Entities.Items;

public abstract class Item : Sprite
{
    private EntityReference<Sprite> collectionCarrier;
    /// <summary>Attachment used by retrieval weapons. Collected items remain
    /// eligible for normal player contact; their own gravity waits for release.</summary>
    public bool TryAttachCollector(Sprite carrier)
    {
        if (carrier == null || !carrier.Alive || Collected || collectionCarrier?.Target is { Alive: true, MarkedToRemove: false }) return false;
        collectionCarrier = Engine.Entities.GetReferenceTo(carrier); return true;
    }
    public void ReleaseCollector(Sprite carrier)
    {
        if (collectionCarrier?.Target == carrier) collectionCarrier = null;
    }
    protected override Box GetHitbox() => collectionCarrier?.Target is { Alive: true, MarkedToRemove: false } ?
        // X2 $01:D3ED switches attached drops to06:E282: half-width16,
        // half-height6. Keep the larger collection area while returning.
        new(Vector.NULL_VECTOR, (-16, -6), (16, 6)) : base.GetHitbox();
    protected override void DoPhysics()
    {
        if (collectionCarrier?.Target is { Alive: true, MarkedToRemove: false }) return;
        collectionCarrier = null; base.DoPhysics();
    }
    private string sessionItemId;
    private Games.PersistentItemKind? PersistentKind => this is HeartTank ? Games.PersistentItemKind.HeartTank : this is SubTankItem ? Games.PersistentItemKind.SubTank : null;
    private string SessionItemId(Vector origin)
    {
        return $"{Engine.CurrentLevelDefinition?.Id}/{PersistentKind}/{origin.X.RawValue}/{origin.Y.RawValue}";
    }

    public override bool CanSpawnFromProximity()
    {
        return !(PersistentKind != null && Engine.GameManager?.WasCollected(SessionItemId(ProximitySpawnOrigin)) == true) && base.CanSpawnFromProximity();
    }

    public int DurationFrames
    {
        get;
        set;
    } = ITEM_DURATION_FRAMES;

    public int DurationFrameCounter
    {
        get;
        set;
    } = 0;

    public bool Collected
    {
        get;
        private set;
    } = false;

    protected Item()
    {
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Collected = false;
        collectionCarrier = null;

        DurationFrameCounter = 0;
        KillOnOffscreen = true;
        if (PersistentKind != null && Engine.GameManager != null)
        {
            sessionItemId = SessionItemId(ProximitySpawnOrigin);
            if (Engine.GameManager.WasCollected(sessionItemId))
                Kill();
        }
    }

    protected virtual void OnCollecting(Player player)
    {
    }

    protected virtual bool RemoveAfterCollection => true;

    protected override void OnStartTouch(Entity entity)
    {
        base.OnStartTouch(entity);

        if (!Collected && entity is Player player)
        {
            if (PersistentKind is { } kind && Engine.GameManager != null &&
                !Engine.GameManager.TryCollect(kind, sessionItemId))
            {
                Kill();
                return;
            }
            Collected = true;
            OnCollecting(player);
            if (RemoveAfterCollection)
                Kill();
        }
    }

    protected override void OnThink()
    {
        base.OnThink();

        if (DurationFrames > 0)
        {
            if (DurationFrameCounter >= DurationFrames)
            {
                Kill();
                return;
            }

            if (!Blinking && DurationFrameCounter >= DurationFrames - ITEM_BLINKING_FRAMES)
                Blinking = true;
        }

        if (Landed || BlockedLeft || BlockedRight || BlockedUp)
            DurationFrameCounter++;
    }
}
