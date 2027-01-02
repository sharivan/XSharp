using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

// $03:E938 runs in the item pass, before the scanner and its children.
internal sealed class CentipedeBlockSource : Entity, IX2CameraItemPlacement
{
    internal CentipedeColumns Columns { get; private set; } = new();
    public override int ControllerPriority => CameraEventSlotAddress == 0 ? -16 : -16 + (CameraEventSlotAddress - 0x1518) / 48;
    protected override bool ContactsEnabledByDefault => false;
    protected override Box GetHitbox() => Box.EMPTY_BOX;

    [Precache]
    internal static void Precache()
    {
        Engine.PrecacheEntityAssets<SnesObjectPoolController>();
        Engine.PrecacheEntityAssets<CentipedeBlock>();
    }

    internal static Entity PlaceNative(BaseEngine engine, Vector origin)
    {
        X2EnemyFactories.EnsureDispatcher(engine);
        var source = engine.Entities.Create<CentipedeBlockSource>(new { Origin = origin, SpawnOnCameraColumn = true }).Target;
        source.Place(false);
        return source;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = false;
        Columns = new();
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.FreezingSprites || Engine.Player is not { Alive: true, Dying: false } player ||
            player.CaptureOwner is TargetingScanner) return;
        Columns.Advance(player.PixelOrigin.X.Floor(), Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor(),
            BleckerSpotlight.AlarmCount(Engine), Engine.RNG, Admit);
        if (Columns.Closed) Kill();
    }

    private bool Admit(int x, int y, int speed) => CentipedeBlock.TrySpawn(this, (x, y), speed);
}

// $03:CD6F. Camera culling affects drawing only. The floor test,
// weapon test and player contact all belong to the same dispatch.
internal sealed class CentipedeBlock : X2RoomEnemy, INativeRecoilContact
{
    // $03:CE22 checks the incoming whole-pixel position before the map
    // sweep. At equal X the actor is on the right, so recoil goes left.
    OriginalGame INativeRecoilContact.RecoilGame => OriginalGame.X2;
    bool INativeRecoilContact.DefersPlayerRecoil => true;
    bool INativeRecoilContact.UsesPreTerrainContact(Player player) => true;

    private const string NameKey = "X2.CentipedeBlock";
    protected override string Sheet => NameKey;
    public override OriginalGame SoundGame => OriginalGame.X2;
    protected override byte? OriginalObjectQueue => 6;
    public override byte? OriginalObjectPalette => 5;
    public override byte? OriginalObjectPriority => 2;
    public override bool InitializeInCurrentUpdate => true;
    public override bool OwnsWeaponCollisionPass => true;
    public override bool OwnsPlayerCollisionPass => true;

    private enum Phase { Falling, Landing, Destroyed, Final }
    private Phase phase;
    private EntityReference<CentipedeBlockSource> source = null!;
    private int step, age, extension;

    [Precache]
    internal static void Precache()
    {
        const string path = "Objects/X2/CentipedeBlock.bin";
        if (Engine.AssetExistsForPrecache(path))
            Engine.PrecacheObjectBank(path, [NameKey], 82, 5, 0);
        Engine.PrecacheEntityAssets<X2ActorDispatcher>();
    }

    internal static bool TrySpawn(CentipedeBlockSource owner, Vector origin, int speed)
    {
        if (!Dispatcher.HasFreeEnemySlot || !Engine.Entities.TryCreate<CentipedeBlock>(out var result)) return false;
        var child = result.Target;
        child.Origin = origin;
        child.ReserveLinked();
        child.source = Engine.Entities.GetReferenceTo(owner);
        child.step = speed;
        child.extension = Dispatcher.BlockProbeExtension(child);
        child.Spawn();
        return true;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        InitializeHealth(2);
        HitResponse = HitResponse.ACCEPT;
        ContactDamage = 1;
        phase = Phase.Falling;
        age = 0;
    }

    protected override Box GetHitbox() => new(-16, -16, 32, 32);

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        // The item pass allocates before $03:CD6F. The first two movement
        // steps belong to this update, even though the actor list was frozen.
        AdvanceBlock();
    }

    protected override void OnThink()
    {
        base.OnThink();
        AdvanceBlock();
    }

    private void AdvanceBlock()
    {
        if (Engine.FreezingSprites || Engine.Player?.CaptureOwner is TargetingScanner) return;
        int x = PixelOrigin.X.Floor();
        var owner = source.Target;
        if (owner is not { Alive: true, MarkedToRemove: false } || owner.Columns.Closed)
        {
            if (phase == Phase.Falling) OnExplode();
            Kill();
            return;
        }
        switch (phase)
        {
            case Phase.Destroyed:
                owner.Columns.Destroy(x);
                Kill();
                return;
            case Phase.Final:
                owner.Columns.Finish(Engine, x, PixelOrigin.Y.Floor());
                Kill();
                return;
            case Phase.Landing:
                owner.Columns.Land(Engine, x, PixelOrigin.Y.Floor());
                phase = Phase.Final;
                return;
        }

        if (age == 0 && Move(0x380))
        {
            owner.Columns.Destroy(x);
            Kill();
            return;
        }
        bool landed = Move(0x560);
        ShowPose(landed ? 4 : (++age / 7) & 3);
        FirstX2Weapon()?.Hit(this);
        if (phase == Phase.Destroyed) return;
        if (Engine.Player is { Alive: true, NoClip: false } player &&
            TouchesBeforeTerrain(player))
        {
            Hurt(player, ContactDamage);
            // $03:CE32 repeats the overlap test when invulnerability
            // suppresses damage. The block still breaks against a live X.
            if (player.Health > 0)
            {
                Shatter();
                return;
            }
        }
        if (landed)
        {
            HitResponse = HitResponse.IGNORE;
            ContactDamage = 0;
            phase = Phase.Landing;
        }
    }

    private bool TouchesBeforeTerrain(Player player)
    {
        // $03:CE22..CE46 precedes the wall correction. On the way up,
        // X can touch an incoming block before the previous row pushes him back.
        var target = player.Hitbox;
        if (Engine.UpdatePlayerPhysicsBeforeActors)
            target += player.RequestedPhysicsOrigin - player.Origin;
        return Hitbox.RoundOriginToFloor().IsOverlaping(target.RoundOriginToFloor(), BoxSide.BORDERS, BoxSide.BORDERS);
    }

    private bool Move(int minimumY)
    {
        Origin += (0, step);
        int y = PixelOrigin.Y.Floor();
        if (y < minimumY) return false;
        Vector probe = (PixelOrigin.X, y + 16 + extension);
        if (Engine.World.ForegroundLayout.GetMapFrom(probe + Consts.WORLD_OFFSET)?.CollisionData != CollisionData.SOLID)
            return false;
        // Floor resolution clears +$2F even if a player hit destroys the block.
        if (extension == 0) Dispatcher.ClearBlockProbe(this);
        Origin = (Origin.X, (probe.Y.Floor() & ~15) - 17);
        return true;
    }

    private void Shatter()
    {
        HitResponse = HitResponse.IGNORE;
        ContactDamage = 0;
        phase = Phase.Destroyed;
        Visible = false;
        OnExplode();
    }

    protected override bool OnBreak()
    {
        if (phase == Phase.Falling) Shatter();
        return false;
    }
}
