using XSharp.Math.Fixed.Geometry;
using static XSharp.Engine.Consts;
using XSharp.Enemies.X1;

namespace XSharp.Engine.Entities.Items;

public abstract partial class Item : Sprite
{
    private EntityReference<Sprite> collectionCarrier;
    protected bool HasCollectionCarrier => collectionCarrier?.Target is { Alive: true, MarkedToRemove: false };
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
    // X1 $86:D89B/$86:D8A5 measure both terrain and pickup from the
    // center. The shared recovery sheets instead use a bottom anchor.
    private byte RecoveryRadius => (byte)(this is SmallAmmoRecover or SmallHealthRecover ? 4 : 6);
    private Box RecoveryBounds => new(Vector.NULL_VECTOR, (-RecoveryRadius, -RecoveryRadius), (RecoveryRadius, RecoveryRadius));

    protected override Box GetHitbox() => collectionCarrier?.Target is { Alive: true, MarkedToRemove: false } ?
        // X2 $01:D3ED switches attached drops to06:E282: half-width16,
        // half-height6. Keep the larger collection area while returning.
        new(Vector.NULL_VECTOR, (-16, -6), (16, 6)) : CenteredRecovery ? RecoveryBounds : base.GetHitbox();
    protected override void DoPhysics()
    {
        if (collectionCarrier?.Target is { Alive: true, MarkedToRemove: false }) return;
        collectionCarrier = null;
        if (!CenteredRecovery && !X2PlacedLife)
            base.DoPhysics();
    }

    public bool UseX1RecoveryMotion
    {
        get => X1PlacedAmmo || GetConfigurationValue(nameof(UseX1RecoveryMotion), false);
        set => SetConfigurationValue(nameof(UseX1RecoveryMotion), value);
    }

    internal bool X3PlacedHealth => SpawnOnNear && DurationFrames == 0 && this is (SmallHealthRecover or BigHealthRecover) &&
        Engine.CurrentGame == Content.OriginalGame.X3;
    internal bool X3PlacedHeart => this is HeartTank && X3PlacedTank;
    internal bool X3PlacedTank => this is PlacedTankItem && SpawnOnNear && SpawnOnCameraColumn &&
        DurationFrames == 0 && Engine.CurrentGame == Content.OriginalGame.X3 &&
        Engine.PlayerProfile.SourceGame == Content.OriginalGame.X3;
    internal bool X3PlacedPickup => X3PlacedHealth || X3PlacedTank;
    private bool CenteredRecovery => UseX1RecoveryMotion || X2HealthRecovery || X3PlacedHealth || X3LaunchedRecovery;

    protected override bool AutomaticallyRetireOffscreen => !CenteredRecovery;

    // Mounting disables the pilot's combat contacts. Stage items and drops
    // still test the pilot, including persistent tanks and field modules.
    protected override bool TracksMountedPlayer => true;

    private static Box PickupBounds(Player player)
    {
        if (player.MountedVehicle is not { Alive: true, MarkedToRemove: false } vehicle)
            return player.Hitbox;
        // X2 $03:8739 installs $06:B2C4 on the pilot. The Rabbit hull
        // has a different origin and misses pickups beside the feet.
        return vehicle is IPlayerVehicle { RiderHitbox: not null } ? player.Hitbox : vehicle.Hitbox;
    }

    protected override bool CheckTouching(Entity entity)
    {
        if (entity is Player player)
        {
            if (CenteredRecovery && collectionCarrier is null) return false;
            if (TracksMountedPlayer && player.MountedVehicle != null)
                return XSharp.Gameplay.X2.X2BusterControl.Intersects(Hitbox, PickupBounds(player));
        }
        return base.CheckTouching(entity);
    }

    private bool resumedX1Recovery;
    private bool resumedX1BlinkOdd;
    private bool x1HealthCeilingContact;
    private bool skipX1HealthSubmission;

    internal void ResumeSupportedX1Recovery(byte remaining, byte blinkCounter)
    {
        // $81:DFE0 probes support without launching a fresh drop. $27
        // advances only once the previous timer is below the blink limit.
        resumedX1Recovery = true;
        DurationFrameCounter = DurationFrames - remaining + 2;
        Blinking = remaining < ITEM_BLINKING_FRAMES - 1;
        resumedX1BlinkOdd = Blinking && (blinkCounter & 1) != 0;
        InvisibleOnNextFrame = resumedX1BlinkOdd;
    }

    protected override void OnBlink(int frameCounter)
    {
        base.OnBlink(resumedX1BlinkOdd ? frameCounter + 1 : frameCounter);
    }

    // X1 $81:DEC3 and $82:E384. Separate initialization, launch, rise,
    // fall and supported updates. The terminal phase frees the slot one tick later.
    private void AdvanceX1Recovery()
    {
        skipX1HealthSubmission = false;
        if (Collected || collectionCarrier is not null)
            return;
        // $82:E34E selects the health flight pose. Neither the rise nor
        // the fall calls $84:8EEA. Ammo starts cycling after $81:DF21.
        bool health = this is BigHealthRecover or SmallHealthRecover;
        Animating = health ? DurationFrameCounter > 2 : resumedX1Recovery || FrameCounter > 1;
        if (FrameCounter == 0 && !resumedX1Recovery)
            return;
        if (KillOnOffscreen && !IsInLiveArea(VectorKind.ORIGIN))
        {
            // $82:806E branches to retirement before the animation call.
            Animating = false;
            KillOnNextFrame();
            return;
        }
        if (FrameCounter == 1 && !resumedX1Recovery)
        {
            Velocity = (0, -0x2F5 / 256.0);
            return;
        }

        // $82:E3C3 reads the previous terrain result. A ceiling hit branches
        // to $82:E3D5 without motion, submission or a collection test.
        if (x1HealthCeilingContact)
        {
            x1HealthCeilingContact = false;
            skipX1HealthSubmission = true;
            Velocity = Vector.NULL_VECTOR;
            return;
        }

        Vector previous = Origin;
        // $81:DF70 consumes the previous contact flag. The first supported
        // update still integrates once with the wider grounded floor probe.
        bool settling = DurationFrameCounter == 1;
        bool grounded = DurationFrameCounter > 1;
        // $81:DF84 / $82:E41F initialize the blink byte one visit
        // after first support, before the settling integration.
        if (settling && Engine.UseOriginalObjectSlots && Engine.CurrentGame == Content.OriginalGame.X1)
            OwnedX1PickupPool()?.WriteRetainedByte(Index, 0x27, 0);
        bool rising = Velocity.Y < 0;
        if (!grounded)
        {
            Velocity += new Vector(0, 0x37 / 256.0);
            Origin += Velocity;
            if (rising && Velocity.Y >= 0)
            {
                // $81:DF51 switches to falling before the animation call.
                Animating = false;
                Velocity = Vector.NULL_VECTOR;
                return;
            }
            if (Velocity.Y > 5)
                Velocity = (0, 5);
        }
        var terrain = ProbeRecoveryTerrain(previous, grounded || settling);
        if ((terrain.Contact & 8) != 0)
        {
            if (health && rising)
                x1HealthCeilingContact = true;
            else
                Velocity = Vector.NULL_VECTOR;
        }
        if ((terrain.Contact & 4) != 0)
        {
            // $82:E407 records contact but leaves the drop in its flight
            // pose. $82:E46E selects the supported script one update later.
            // The shared idle sequence already omits that first spent tick.
            if (health ? DurationFrameCounter == 2 : settling)
                OnLanded();
            // $81:DFD0 probes the floor without integrating the stored
            // vertical speed. It clears that register only on support loss.
            int remainingBeforeTick = DurationFrames - (DurationFrameCounter - 2);
            // $81:DFF1 / $82:E498 decrement a full wrapping byte before
            // expiration, even on the last invisible update.
            if (grounded && !SpawnOnNear && DurationFrames > 0 && remainingBeforeTick < ITEM_BLINKING_FRAMES &&
                Engine.UseOriginalObjectSlots && Engine.CurrentGame == Content.OriginalGame.X1 &&
                OwnedX1PickupPool() is { } pool)
                pool.WriteRetainedByte(Index, 0x27, unchecked((byte)(pool.ReadRetainedByte(Index, 0x27) - 1)));
            DurationFrameCounter++;
            if (DurationFrames > 0 && DurationFrameCounter - 2 >= DurationFrames)
            {
                // $81:DFE4 changes to the retirement phase before the next
                // animation step. The last live image remains for this tick.
                Animating = false;
                KillOnNextFrame();
                return;
            }
            // $81:DFE4 tests the timer before decrement. The settling
            // update sets the timer, then the first hidden tick is 59 -> 58.
            // Reassigning Blinking every tick would reset Sprite's blink counter.
            if (!Blinking && grounded && DurationFrames > 0 && remainingBeforeTick < ITEM_BLINKING_FRAMES)
                Blinking = true;
        }
        else
        {
            if (grounded)
            {
                Velocity = Vector.NULL_VECTOR;
                if (health)
                    Animating = false;
            }
            DurationFrameCounter = 0;
        }

        CheckRecoveryContact();
    }

    protected void CheckRecoveryContact()
    {
        if (Engine.Player is { Alive: true, MarkedToRemove: false } player &&
            XSharp.Gameplay.X2.X2BusterControl.Intersects(Hitbox, PickupBounds(player)))
            OnStartTouch(player);
    }

    private X1TerrainResult ProbeRecoveryTerrain(Vector previous, bool supported) =>
        ProbeRecoveryTerrain(previous, supported, RecoveryRadius, RecoveryRadius, 1);

    protected X1TerrainResult ProbeRecoveryTerrain(Vector previous, bool supported, byte halfWidth, byte halfHeight, byte flags)
        => ProbeRecoveryTerrain(previous, supported, new X1TerrainCollider(0, 0, halfWidth, halfHeight, flags));

    protected X1TerrainResult ProbeRecoveryTerrain(Vector previous, bool supported, X1TerrainCollider box)
    {
        var pool = Engine.UseOriginalObjectSlots && Engine.CurrentGame == Content.OriginalGame.X1 &&
            (UseX1RecoveryMotion || this is PlacedTankItem { NativeTiming: true }) ? OwnedX1PickupPool() : null;
        var terrain = X1EnemyTerrain.Resolve(Origin, (ushort)previous.X.Floor(), (ushort)previous.Y.Floor(),
            (short)-(Velocity.Y.RawValue >> 8), 0x37, (byte)(supported ? 0 : 0x24), false,
            box,
            Sample,
            previousSide: pool?.ReadRetainedByte(Index, 0x2D) ?? 0);
        if (pool != null)
        {
            // $84:90BC reads signed offsets. The last sample can be above,
            // below or beside the actor. A skipped side probe preserves +$2D.
            pool.WriteRetainedWord(Index, 0x29, unchecked((ushort)((byte)terrain.ProbeOffsetX | (byte)terrain.ProbeOffsetY << 8)));
            pool.WriteRetainedByte(Index, 0x2B, terrain.Contact);
            pool.WriteRetainedByte(Index, 0x2D, terrain.Side);
            pool.WriteRetainedByte(Index, 0x2E, terrain.Below);
            pool.WriteRetainedByte(Index, 0x2F, terrain.Airborne);
        }
        if (X3PlacedTank && this is SubTankItem)
            x3HealthContact = terrain.Contact;
        Origin = terrain.Origin;
        return terrain;

        byte Sample(X1TerrainSample probe)
        {
            byte tile = (byte)(Engine.World.ForegroundLayout.GetMapFrom(new Vector(probe.X, probe.Y) + WORLD_OFFSET)?.CollisionData ?? 0);
            // X3 $04:C553 sends $33 directly to flat support. $C8D8/$C8E4
            // also take $C904 when $1F2E is clear. Only the player receives
            // the two-pixel spike allowance used by the X1 resolver.
            if (probe.Phase == 3 && X3PlacedTank && (tile & 63) is 0x33 or 0x3E or 0x3F)
                return (byte)Collision.CollisionData.SOLID;
            return tile;
        }
    }

    // X1 $82:806E and X3 $02:D58A compare integer origins, exclusive at right/bottom.
    protected bool InRecoveryWindow(int margin)
    {
        var camera = Engine.Camera;
        if (camera == null) return true;
        int dx = Origin.X.Floor() - camera.Left.Floor();
        int dy = Origin.Y.Floor() - camera.Top.Floor();
        return dx >= -margin && dx < camera.Width.Floor() + margin &&
            dy >= -margin && dy < camera.Height.Floor() + margin;
    }

    protected override void OnPostRender()
    {
        base.OnPostRender();
        // $81:DF21 returns after setting launch speed, before the draw
        // call. OnPostRender sees the incremented controller frame.
        // $82:80B4 also suppresses draws outside the inner viewport.
        // $82:806E uses a wider rectangle for retirement.
        if (UseX1RecoveryMotion && collectionCarrier is null &&
            (skipX1HealthSubmission || (!resumedX1Recovery && FrameCounter == 2) || !InX1Viewport()))
            InvisibleOnNextFrame = true;
    }

    private string sessionItemId;
    private Games.PersistentItemKind? PersistentKind => this is HeartTank ? Games.PersistentItemKind.HeartTank : this is SubTankItem ? Games.PersistentItemKind.SubTank : null;
    internal string PlacementCollectionId => SessionItemId(Engine.CurrentLevelDefinition?.Id, PersistentKind, ProximitySpawnOrigin);
    internal static string SessionItemId(string levelId, Games.PersistentItemKind? kind, Vector origin) =>
        $"{levelId}/{kind}/{origin.X.RawValue}/{origin.Y.RawValue}";

    public override bool CanSpawnFromProximity()
    {
        return !(PersistentKind != null && Engine.GameManager?.WasCollected(PlacementCollectionId) == true) && base.CanSpawnFromProximity();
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
        if (CenteredRecovery)
            foreach (var animation in Animations)
                animation.Offset = (0, RecoveryRadius);
        // Initialization leaves the previous owner's speeds in the slot
        // until the X2 launch visit or X3 $01:D72A / $01:E8AF setup.
        if (X1PlacedAmmo && CameraEventSlotAddress != 0)
        {
            Velocity = SnesObjectPoolController.GetOrCreate(Engine, 0x1628, 48, 16).RetainedVelocity(this);
            DefaultDirection = Direction = Direction.LEFT;
        }
        if (X2HealthRecovery && CameraEventSlotAddress != 0)
            Velocity = SnesObjectPoolController.GetOrCreate(Engine, 0x1518, 48, 16).RetainedVelocity(this);
        if (X3StagePickup && CameraEventSlotAddress != 0 &&
            SnesObjectPoolController.X3StageObjects(Engine) is { } objects)
            Velocity = objects.RetainedVelocity(this);
        Collected = false;
        collectionCarrier = null;
        resumedX1Recovery = resumedX1BlinkOdd = false;
        x1HealthCeilingContact = skipX1HealthSubmission = false;

        DurationFrameCounter = 0;
        KillOnOffscreen = true;
        if (PersistentKind != null && Engine.GameManager != null)
        {
            sessionItemId = PlacementCollectionId;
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
            // $81:E032..E051. A living player with no selected weapon or
            // a full selection enters the immediate scan. A timed refill
            // has its own remaining-credit writer and is excluded here.
            if (UseX1RecoveryMotion && this is (SmallAmmoRecover or BigAmmoRecover) &&
                Engine.UseOriginalObjectSlots && Engine.CurrentGame == Content.OriginalGame.X1 && player.Health > 0)
            {
                var weapon = Engine.SelectedSpecialWeapon;
                if (weapon == null || weapon.AcceptEnergyDrops && Engine.GetWeaponEnergy(weapon.Id) >= weapon.EnergyCapacity)
                    OwnedX1PickupPool()?.WriteRetainedByte(Index, 0x27, this is SmallAmmoRecover ? (byte)2 : (byte)8);
            }
            if (X3LaunchedAmmo && player.Health > 0)
            {
                // $01:D54F..D56B leaves the original credit in +27 on
                // the immediate path, even if the scan uses only part of it.
                var weapon = Engine.SelectedSpecialWeapon;
                if (weapon == null || Engine.NativeHyperChargeSelected ||
                    weapon.AcceptEnergyDrops && Engine.GetWeaponEnergy(weapon.Id) >= weapon.EnergyCapacity)
                {
                    byte credit = this is SmallAmmoRecover ? (byte)2 : (byte)8;
                    SnesObjectPoolController.X3StageObjects(Engine)?.Pool.WriteRetainedByte(Index, 0x27, credit);
                    Engine.ApplyX3ImmediateAmmo(credit);
                }
            }
            OnCollecting(player);
            if (RemoveAfterCollection)
            {
                if (UseX1RecoveryMotion || X2HealthRecovery || X2PlacedLife || X3LaunchedRecovery)
                {
                    // X1 $81:DFB5/$81:E012, X2 $01:D570..D586/$01:DA49 and X3 $01:D809
                    // submit the last pose before checking contact.
                    // The pickup branch skips animation and frees the slot
                    // on the following update. Attached pickups use touch.
                    if (collectionCarrier is null)
                        Animating = false;
                    else
                        Visible = false;
                    // A timed refill keeps the item in its stage slot
                    // through the separate gate-release visit.
                    bool delayedHealth = X2HealthRecovery && Engine.AcquiringX2Health &&
                        this is SmallHealthRecover or BigHealthRecover && collectionCarrier is null;
                    if (!delayedHealth && (!X3LaunchedRecovery || !Engine.Freezing))
                        KillOnNextFrame();
                }
                else
                    Kill();
            }
        }
    }

    protected override void OnThink()
    {
        base.OnThink();

        if (UseX1RecoveryMotion)
        {
            if (X1PlacedAmmo) AdvanceX1PlacedAmmo();
            else AdvanceX1Recovery();
            return;
        }

        if (X2HealthRecovery)
        {
            AdvanceX2Health();
            return;
        }

        if (X3PlacedHealth || X3LaunchedRecovery)
        {
            AdvanceX3Recovery();
            return;
        }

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
