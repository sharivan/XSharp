using static XSharp.Engine.Consts;

namespace XSharp.Engine.Entities.Items;

public abstract class Item : Sprite
{
    private string sessionItemId;
    private Games.PersistentItemKind? PersistentKind => this is HeartTank ? Games.PersistentItemKind.HeartTank : this is SubTankItem ? Games.PersistentItemKind.SubTank : null;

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

        DurationFrameCounter = 0;
        KillOnOffscreen = true;
        if (PersistentKind != null && Engine.GameManager != null)
        {
            sessionItemId = $"{Engine.CurrentLevelDefinition?.Id}/{PersistentKind}/{Origin.X.RawValue}/{Origin.Y.RawValue}";
            if (Engine.GameManager.WasCollected(sessionItemId)) Kill();
        }
    }

    protected virtual void OnCollecting(Player player)
    {
    }

    protected override void OnStartTouch(Entity entity)
    {
        base.OnStartTouch(entity);

        if (entity is Player player)
        {
            if (PersistentKind is {} kind && Engine.GameManager != null &&
                !Engine.GameManager.TryCollect(kind, sessionItemId)) { Kill(); return; }
            Collected = true;
            OnCollecting(player);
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