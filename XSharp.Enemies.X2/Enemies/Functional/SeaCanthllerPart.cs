using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>A body piece allocated by native object 29 from the linked type 2A controller.</summary>
internal sealed class SeaCanthllerPart : Enemy
{
    // $06:CC5A and the linked contact box records.
    private readonly record struct PartData(int Health, int Start, int Broken, int X, int Y, int HalfWidth, int HalfHeight);
    private static readonly PartData[] Pieces =
    [
        new(12, 0, 1, -45, -2, 11, 15),
        new(40, 2, 3, -24, 11, 7, 19),
        new(30, 4, 5, 1, -12, 16, 18),
        new(24, 6, 7, 26, -17, 8, 8),
        new(120, 8, 9, 32, -1, 15, 16),
        new(30, 10, -1, -8, 16, 15, 11),
        new(12, 14, -1, -46, 5, 15, 15),
        new(72, 13, -1, 11, 15, 16, 19)
    ];
    private static readonly Vector[] ExplosionOffsets = // $06:CCF0
    [
        (46, 0), (10, 6), (7, -12), (-26, -12), (-42, -1), (15, 12), (50, 7), (-12, 20)
    ];

    private readonly NativeSpriteAnimation animation = new();
    internal EntityReference<SeaCanthller> Body { get; set; } = null!;
    public override bool OwnsWeaponCollisionPass => Engine.PlayerBuster.SourceGame == OriginalGame.X2;
    public override bool ReflectCrystalHunter => true;
    public override int ControllerPriority => Body?.Target?.LinkedPriority(this) ?? 0;
    // A free pool appends every newly claimed part after its owner.
    // A bounded pool can reuse an earlier slot, which has already run.
    public override bool InitializeInCurrentUpdate => Body?.Target is { } parent &&
        (!Engine.UseOriginalObjectSlots || ControllerPriority > parent.ControllerPriority);
    internal int Part
    {
        get; set;
    }
    private enum SetupPhase : byte { Ready, WaitingForGraphics, FirstDraw }
    [XSharp.Serialization.NamedSnapshotOnly] private SetupPhase setup;
    internal NativeSpriteAnimation? ActivePartAnimation =>
        Alive && setup != SetupPhase.WaitingForGraphics ? animation : null;
    private bool broken;
    [XSharp.Serialization.NotSerializable] private long detachedFrame = -1;
    private bool preparingBubble;
    [XSharp.Serialization.NotSerializable]
    private SeaCanthllerSearchlight? searchlight;

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = SeaCanthller.Data.Key;
        PaletteName = SeaCanthller.Data.Key;
        // $03:90DC forces the part facing before the player can affect its hitbox.
        SpawnFacedToPlayer = false;
        DefaultDirection = Direction.RIGHT;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        KillOnOffscreen = false;
        // $07:D7D0 already claimed the slot, retained its fractions and
        // recorded the parent. $03:90D0 can still return before $00:DA22.
        if (Engine.X2ObjectGraphicsBusy)
        {
            setup = SetupPhase.WaitingForGraphics;
            CheckTouchingEntities = breakable = Visible = Animating = false;
            ContactDamage = 0;
            HitResponse = HitResponse.IGNORE;
            return;
        }
        InitializePart(InitializeInCurrentUpdate);
    }

    private void InitializePart(bool deferDraw)
    {
        // $03:90D6..912B installs the contact, health and initial cell.
        // The integer position copy and attack dispatch belong to $03:9132.
        Health = Pieces[Part].Health;
        ContactDamage = 3;
        SetAnimation(Pieces[Part].Start);
        setup = deferDraw ? SetupPhase.FirstDraw : SetupPhase.Ready;
        if (deferDraw)
            Visible = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Body.Target is not { Alive: true, MarkedToRemove: false } body)
        {
            Kill();
            return;
        }
        if (setup == SetupPhase.WaitingForGraphics)
        {
            if (Engine.X2ObjectGraphicsBusy)
                return;
            InitializePart(deferDraw: true);
            HitResponse = HitResponse.ACCEPT;
            breakable = CheckTouchingEntities = true;
            return;
        }
        // $03:973D marks detached pieces for $03:946B on the next visit.
        // A weapon can invoke OnBreak before this controller in the same update.
        if (broken && Pieces[Part].Broken < 0 && SimulationFrame != detachedFrame)
        {
            Follow(body);
            Kill();
            return;
        }
        var encounter = body.ActiveEncounter;
        if (encounter != null && encounter.Route.LinkedParts != SeaCanthllerRoute.PartPhase.Active)
        {
            // $03:9132 leaves attack, damage and animation dispatch immediately.
            // $03:946B then follows the sinking body and draws only on odd ticks.
            HitResponse = HitResponse.IGNORE;
            ContactDamage = 0;
            Visible = false;
            switch (encounter.Route.LinkedParts)
            {
                case SeaCanthllerRoute.PartPhase.Stop:
                    FindSearchlight()?.Stop();
                    break;
                case SeaCanthllerRoute.PartPhase.Follow:
                case SeaCanthllerRoute.PartPhase.Release:
                    Follow(body);
                    if (encounter.Route.LinkedParts == SeaCanthllerRoute.PartPhase.Release)
                        Kill();
                    else
                        Visible = (X2EnemyFactories.EnsureDispatcher(Engine).CurrentLogicCounter & 1) != 0;
                    break;
            }
            return;
        }

        Follow(body);
        if (setup == SetupPhase.FirstDraw || FrameCounter == 0 && InitializeInCurrentUpdate)
        {
            setup = SetupPhase.Ready;
            Visible = true;
        }
        if (!broken && encounter != null)
        {
            UpdateAttack(encounter);
            // $03:916E selects row zero only until gate zero releases.
            // A retained broken piece has zero HP. The independent $29
            // receiver can still reflect shots behind its silhouette.
            HitResponse = encounter.Route.PartsProtected ? HitResponse.REFLECT : HitResponse.ACCEPT;
            if (OwnsWeaponCollisionPass)
                X2RoomEnemy.FirstX2Weapon(this)?.Hit(this);
        }
        var art = SeaCanthller.Data.Art.OriginalAnimation;
        animation.Advance(art.Table & 0xFF0000, art.Read);
        ApplyPose();
    }

    private void Follow(SeaCanthller body)
    {
        // $03:9487 copies the integer words on both the active and exit
        // paths. The child's own +04/+07 fractions survive until slot reuse.
        Origin = Engine.UseOriginalObjectSlots ? body.PixelOrigin + (Origin - PixelOrigin) : body.PixelOrigin;
    }

    private void UpdateAttack(SeaCanthllerEncounter encounter)
    {
        if (Part == 1)
        {
            var light = FindSearchlight();
            if (light == null && Engine.Entities.Count < Consts.MAX_ENTITIES)
            {
                light = Engine.Entities.Create<SeaCanthllerSearchlight>().Target;
                light.Part = Engine.Entities.GetReferenceTo(this);
                light.Spawn();
                searchlight = light;
            }
            light?.Advance(this, encounter);
        }
        if (Part == 2 && encounter.Route.Attack == 2)
            encounter.LaunchVolley(Origin); // $03:9384
        if (Part != 6)
            return;
        if (!preparingBubble)
        {
            if (encounter.Route.Attack != 4)
                return;
            preparingBubble = true;
            SetAnimation(11); // $03:9413
            return;
        }
        if ((animation.Flags & 128) != 0)
        {
            encounter.Route.Attack = 0;
            preparingBubble = false;
            SetAnimation(14);
            return;
        }
        if ((animation.Flags & 0x7F) != 0)
            encounter.LaunchBubble(Origin);
    }

    protected override bool OnBreak()
    {
        if (broken)
            return false;
        broken = true;
        FindSearchlight()?.Stop();
        var body = Body.Target;
        body?.LosePart();
        HitResponse = HitResponse.IGNORE;
        ContactDamage = 0;
        X2EnemyFactories.EnsureDispatcher(Engine).SpawnExplosion(PixelOrigin + ExplosionOffsets[Part]);
        int selector = Pieces[Part].Broken;
        if (selector >= 0)
            SetAnimation(selector);
        else
        {
            detachedFrame = SimulationFrame;
            if (body != null)
                Detach(body.Velocity);
        }
        return false;
    }

    private void Detach(Vector parentVelocity)
    {
        // $03:9741 requests scene $2B from the same pool as the explosion,
        // after restoring the undisplaced integer position. Failure is final.
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES)
            return;
        var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40).Pool;
        if (!pool.HasFree)
            return;
        var fragment = Engine.Entities.Create<X2EnemyDebris>(new
        {
            FragmentSubtype = (byte) (Part + 0x5F),
            Direction = Direction.RIGHT
        }).Target;
        if (!pool.TryAllocate(fragment.Index, out var slot))
            throw new InvalidOperationException("Sea Canthller debris allocation changed.");
        fragment.AssignNativeSlot(slot);
        fragment.InitializeSeaCanthller(PixelOrigin, parentVelocity);
        fragment.Spawn();
    }

    protected override void OnDeath()
    {
        FindSearchlight()?.Stop();
        searchlight = null;
        if (Engine.UseOriginalObjectSlots)
            Engine.Entities.OfType<X2ActorDispatcher>().FirstOrDefault()?.ReleaseEnemySlot(this);
        base.OnDeath();
    }

    private SeaCanthllerSearchlight? FindSearchlight()
    {
        return Part == 1
        ? searchlight ??= Engine.Entities.OfType<SeaCanthllerSearchlight>()
            .FirstOrDefault(light => light.Part.Target == this && !light.MarkedToRemove)
        : null;
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage)
    {
        if (damage > 0 && attacker is INativeWeaponAttack
            { UsesOriginalWeaponDamage: true, WeaponGame: OriginalGame.X2 } attack &&
            RoadRider.WeaponDamage(attack.NativeWeaponIndex) is int amount)
            return amount; // $06:F4A2, shared row two.
        return base.GetWeaponDamage(attacker, damage);
    }

    protected override Box GetHitbox()
    {
        var piece = Pieces[Part];
        // The unsubmitted record holds the raw descriptor. On an active
        // visit the collision service applies bit 6 to its signed X offset.
        int x = setup == SetupPhase.Ready ? -piece.X : piece.X;
        return new(0, 0, x - piece.HalfWidth, piece.Y - piece.HalfHeight, piece.HalfWidth * 2, piece.HalfHeight * 2);
    }

    public override FixedSingle GetGravity()
    {
        return 0;
    }

    protected override void DoPhysics()
    {
    }

    private void SetAnimation(int selector)
    {
        var art = SeaCanthller.Data.Art.OriginalAnimation;
        animation.Set(art.Table, selector, art.Read);
        ApplyPose();
    }

    private void ApplyPose()
    {
        SetCurrentAnimationByName("Original", animation.Frame);
        // $03:90DC sets the horizontal flip bit on every linked piece.
        CurrentAnimation.Mirrored = true;
        Animating = false;
    }
}
