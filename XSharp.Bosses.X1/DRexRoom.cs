using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Enemies.Bosses.DRex;
using XSharp.Engine.Graphics;
using XSharp.Enemies.X1;
using XSharp.Gameplay.X1;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X1;

/// <summary>
/// Stage eleven places the lower BG2 platform. The head has a separate
/// regular slot and takes over the gauge only after settling.
/// </summary>
public sealed class DRexRoom : DRex, IBackgroundScrollSource, ICameraShakeSource, IPlayerSolidContactSource, IMovieActorState, ISceneOverlayEntity
{
    internal const string Sheet = "DRex";
    internal const string Blast = "DRexBlast", Charge = "DRexCharge";
    private const string Jaw = "DRexJaw", JawHit = "DRexJawHit", JawCharge = "DRexJawCharge";
    private EntityReference<DRexHead> head;
    private DRexBlast?[] projectiles = new DRexBlast?[8];
    private X1HorizontalShakeControl horizontal = new(), vertical = new();
    private bool admitted, awaitingHead, linkedGauge, finished;
    private Vector oldOrigin;
    private Vector[] oldExtensions;
    private Box oldLimits;
    private bool constrained;
    private Direction blocked, side;
    private bool carriesUp;
    [XSharp.Serialization.NamedSnapshotOnly] private byte[]? light;

    internal DRexLower Platform { get; private set; } = new();
    internal DRexHead? Head => head?.Target;
    internal int Slot { get; private set; }
    internal bool Aligned => Engine.Camera.Left.Floor() == Platform.Left;

    public override bool ControlsDoorIntroduction => true;
    public override bool OwnsWeaponCollisionPass => true;
    public override OriginalGame SoundGame => OriginalGame.X1;
    public bool ControlsBackground => admitted;
    // $88:BFA9 masks BG2 during both loading sweeps. $88:BFD9 restores
    // it before the first anchor write. The jaw uses high BG2 over low BG1.
    public bool BackgroundVisible => !finished && Platform.Phase != DRexPhase.Setup;
    public bool UpperBackgroundOverTerrain => true;
    // $09 places BG2 high between the ball (OBJ2) and head (OBJ3).
    public bool UpperBackgroundOverActors => true;
    public bool RepeatHorizontally => false;
    public Vector CameraShakeOffset => new(horizontal.Offset, vertical.Offset);
    public bool CameraShakeActive => horizontal.Active || vertical.Active;
    public Vector BackgroundCameraPosition => Platform.Phase == DRexPhase.Setup || Platform.CreateHead
        ? new(Platform.RisePass == 1 ? 722 : 978, 152 + Platform.Height)
        : new(722 + Engine.Camera.Left.Floor() - Platform.PixelsX, 152 + Engine.Camera.Top.Floor() - Platform.PixelsY);

    [Precache]
    internal static void Precache()
    {
        var assembly = typeof(DRexRoom).Assembly;
        Engine.PrecacheIndexedObjectGroup(assembly, Sheet, "X1Fortress.A0.bin", maxWidth: 128);
        Engine.PrecacheObjectPalette(Blast, "X1Fortress.A0.Blast.bin", assembly);
        Engine.PrecacheObjectPalette(Charge, "X1Fortress.A0.Charge.bin", assembly);
        Engine.PrecacheObjectPalette(Jaw, "X1Fortress.A0.Jaw.bin", assembly);
        Engine.PrecacheObjectPalette(JawHit, "X1Fortress.A0.JawHit.bin", assembly);
        Engine.PrecacheObjectPalette(JawCharge, "X1Fortress.A0.JawCharge.bin", assembly);
        Engine.PrecacheEntityAssets<DRexHead>();
        Engine.PrecacheEntityAssets<DRexShot>();
        Engine.PrecacheNativeSoundContext(OriginalGame.X1);
        Engine.PrecacheNativeMusic(OriginalGame.X1, 0x23, 0x24);
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Visible = CheckTouchingEntities = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        HitResponse = HitResponse.IGNORE;
        ContactDamage = 0;
        HealthHUD.Visible = false;
        Platform = new();
        Platform.Place(Origin);
        projectiles = new DRexBlast?[8];
        head = null;
        Slot = 0;
        admitted = awaitingHead = linkedGauge = finished = constrained = false;
        blocked = side = Direction.NONE;
        carriesUp = false;
        light = null;
        horizontal = new();
        vertical = new();
        Engine.Player.InputLocked = true;
    }

    private static SnesObjectPoolController Regular =>
        SnesObjectPoolController.GetOrCreate(Engine, 0x0E68, 64, 15);

    private bool Admit()
    {
        var bank = Regular.Pool;
        if (!bank.TryGetOwnedSlot(Index, out var slot) && !bank.TryAllocate(Index, out slot))
            return false;
        admitted = true;
        Slot = slot.Address;
        oldOrigin = Engine.CameraConstraintsOrigin;
        oldExtensions = Engine.CameraConstraints.ToArray();
        oldLimits = Engine.CameraConstraintsBox;
        constrained = true;
        int left = Platform.Left, top = Platform.Top;
        Engine.SetCameraConstraints((left, top), Array.Empty<Vector>(),
            new CameraConstraintRequest(left, left + Engine.Camera.Width, top, top + Engine.Camera.Height, CameraConstraintEdges.All));
        return true;
    }

    private bool CreatePartner()
    {
        var bank = Regular;
        if (!bank.Pool.HasFree || !Engine.Entities.TryCreate<DRexHead>(out var created)) return false;
        var partner = created.Target;
        if (!bank.TryReserveUntilDeath(partner, out var slot))
        {
            partner.Spawn();
            partner.Kill();
            return false;
        }
        head = created;
        partner.Attach(this, slot.Address, slot.ApplyFractions(Platform.Position));
        return true;
    }

    internal DRexBlast? PreviousBlast(int slot) => projectiles[slot];
    internal void RetainBlast(int slot, DRexBlast shot) => projectiles[slot] = shot;

    protected override Box GetHitbox() => new(Vector.NULL_VECTOR, (-38, -16), (38, 16));
    protected override void DoPhysics() { }
    protected override bool OnBreak() => false;

    private static byte Surface(X1TerrainSample point) =>
        (byte)(Engine.World.ForegroundLayout.GetMapFrom(new Vector(point.X, point.Y) + Consts.WORLD_OFFSET)?.CollisionData ?? 0);

    protected override void OnPlayBossBattleOST()
    {
        // $88:C10C follows the last health-bar delay.
        if (Consts.ENABLE_OST && !Engine.PlayNativeMusic(SoundGame, 0x24))
            base.OnPlayBossBattleOST();
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (finished || Platform.Phase == DRexPhase.Gone) return;
        if (!admitted && !Admit()) return;
        if (awaitingHead)
        {
            // A failed $88:C310 leaves an uninitialized link on hardware.
            // Never use that address to step an unrelated managed actor.
            awaitingHead = !CreatePartner();
            return;
        }
        horizontal.Advance();
        vertical.Advance();
        int before = Platform.EndStep, health = Platform.Health;
        var previous = Platform.Position;
        blocked = side = Direction.NONE;
        carriesUp = false;
        // $88:C1AC tests the current terrain on each recovery visit,
        // including the last decrement that resets the platform step.
        bool wallRecovery = Platform.Phase == DRexPhase.Active &&
            Platform.Action == LowerAction.Traverse && Platform.Step == 4;
        bool align = Platform.Phase == DRexPhase.Active && Platform.Action == LowerAction.Align && Platform.Step == 0;
        Platform.Advance(Head?.Control, Aligned, () => Engine.RNG.NextValue(), Surface);
        // $88:C041 runs once on the transition out of the alignment wait.
        if (align && Platform.Step == 1 && Consts.ENABLE_OST && !Engine.PlayNativeMusic(SoundGame, 0x23))
            Engine.PlaySigmaBossIntroOST();
        PlaceWithoutCollision(Platform.Position);
        Velocity = Platform.Speed;
        if (Platform.CreateHead)
        {
            awaitingHead = !CreatePartner();
            return;
        }
        if (Platform.Phase == DRexPhase.Gone)
        {
            ReleaseLower();
            return;
        }
        if (Platform.Phase == DRexPhase.Ending)
        {
            HitResponse = HitResponse.IGNORE;
            if (before == 2) Burst(Origin, 7);
            return;
        }
        if (Platform.Filling) HealthHUD.Visible = true;
        if (!linkedGauge) InitializeHealth(Platform.Health);
        if (health < Platform.Health) PlayCue(0x0C);
        if (Platform.Ready)
        {
            PlayCue(0x0C);
            OnStartBattle();
        }
        if (Platform.Shake) Impact();
        if (Platform.Slam)
        {
            horizontal.Begin(30, 3, 1);
            PlayCue(0x48);
        }
        if (wallRecovery && Engine.Player is { Alive: true, X1CurrentWallOnly: true } player)
            player.RequestX1Stagger(this, 30);
        bool active = Platform.Phase == DRexPhase.Active && !Platform.Filling;
        HitResponse = active ? HitResponse.REFLECT : HitResponse.IGNORE;
        if (active) CheckOriginalWeapons(stopAfterContact: true);
        if (Platform.Phase == DRexPhase.Active)
            ResolvePlayer(previous);
    }


    public PlayerSolidContact GetPlayerSolidContact(Player player) =>
        player == Engine.Player ? new(blocked, side) { CarriesUp = carriesUp } : default;

    private void ResolvePlayer(Vector previous)
    {
        if (Engine.Player is not { Alive: true, NoClip: false, Dying: false } player)
            return;
        var box = player.Hitbox;
        int x = player.Origin.X.Floor(), y = player.Origin.Y.Floor();
        var result = DRexPlatformContact.Resolve(previous, Platform.ContactPosition, x, y,
            new((short)(box.Center.X.Floor() - x), (short)(box.Center.Y.Floor() - y),
                (byte)(box.Width.Floor() / 2), (byte)(box.Height.Floor() / 2)),
            player.Landed, player.HadOpposingWallContacts, player.IsDamageImmune || player.TakingDamage);
        (blocked, side, carriesUp) = (result.Sides.BlockingSides, result.Sides.WallJumpSide, result.Sides.CarriesUp);
        if (result.Damage > 0) Hurt(player, result.Damage);
        // $88:C002 pushes before the player's final terrain probe. Our
        // ordinary movement sweep has already run, so sweep only the
        // horizontal integer displacement supplied by this platform.
        int dx = result.X;
        if (dx != 0 && player.CheckCollisionWithWorld)
        {
            var collider = player.WorldCollider;
            var before = collider.Box.Origin.X;
            if (collider.MoveContactSolid((System.Math.Sign(dx), 0), System.Math.Abs(dx)))
            {
                // $88:C393 tests the two opposing contacts on the next
                // visit. Merely reaching the edge does not pin the rider.
                blocked |= dx < 0 ? Direction.LEFT : Direction.RIGHT;
                dx = (collider.Box.Origin.X - before).Floor();
            }
        }
        player.Origin += (dx, result.Y);
    }

    internal void Impact()
    {
        vertical.Begin(30, 3, 1);
        PlayCue(0x20);
    }

    internal void PlayCue(byte cue) => Engine.PlayNativeSound(SoundGame, cue, "D-Rex", GetType().FullName);

    internal void UpdateHead(int previousEndStep)
    {
        if (Head?.Control is not { } upper) return;
        if (upper.JawWrite is { } row && !Engine.Player.Dying)
        {
            var source = Engine.GetPaletteByName(row switch
            {
                DRexColor.Hit => JawHit,
                DRexColor.Charge => JawCharge,
                _ => Jaw
            });
            System.Span<Color> colors = stackalloc Color[16];
            source.CopyColors(colors);
            Engine.BackgroundPalette.SetColors(5 * 16, colors);
        }
        if (upper.ShowGauge) linkedGauge = true;
        if (linkedGauge) InitializeHealth(upper.Health);
        if (upper.Phase != DRexPhase.Ending || finished) return;
        var player = Engine.Player;
        player.InputLocked = player.Invincible = true;
        // $88:BBD0 sends F6/02 once, after the 40-frame hold.
        if (previousEndStep == 0 && upper.EndStep == 2) BeginDefeatMusicFade(2);
        if (previousEndStep == 2) Burst(upper.Position, 3);
        if (upper.EndStep == 6)
        {
            if (upper.Ticks == 175) PlayCue(0x21);
            AdvanceLight(upper);
        }
        else if (upper.EndStep == 8)
        {
            // $88:BC87 retires HDMA, then $88:BCB5 fades a single
            // fixed color while the base and head leave separately.
            light ??= new byte[224];
            Array.Fill(light, (byte)upper.Fade);
        }
        if (!upper.EndLevel) return;
        finished = true;
        StopDefeatMusic();
        light = null;
        NotifyDefeated();
        KillOnNextFrame();
    }

    private void Burst(Vector center, int mask)
    {
        int clock = Engine.Player.X1LogicCounter;
        if ((clock & 31) == 0) vertical.Begin(32, 3, 1);
        if ((clock & mask) != 0) return;
        // $84:A4C6 consumes the cue draw and both offsets even when
        // all small effect slots are in use.
        PlayCue((byte)(0x93 + (Engine.RNG.NextValue() & 3)));
        var point = center.RoundToFloor() + ((Engine.RNG.NextValue() & 63) - 32, (Engine.RNG.NextValue() & 31) - 16);
        Engine.SpawnX1ImpactExplosion(point);
    }

    // $88:AD92 and $88:ADB9 shift the 224 indirect COLDATA entries
    // before the channel is published. The second wide copy must see
    // the first one's changes at the center.
    private void AdvanceLight(DRexHeadControl upper)
    {
        light ??= new byte[224];
        if (upper.Ticks >= 176)
        {
            Array.Copy(light, 1, light, 0, 112);
            Array.Copy(light, 112, light, 113, 111);
            light[112] = (byte)upper.Shade;
        }
        else
        {
            Array.Copy(light, 8, light, 0, 109);
            Array.Copy(light, 105, light, 115, 109);
            Array.Fill(light, (byte)upper.Shade, 108, 8);
        }
    }

    public void RenderSceneOverlay(IRenderTarget target)
    {
        if (light == null || finished) return;
        // A zero transfer leaves all three channels alone. The fixed
        // color starts at black and persists until the next write.
        for (int start = 0, end; start < light.Length; start = end)
        {
            int level = light[start];
            end = start + 1;
            while (end < light.Length && (light[end] == 0 || light[end] == level)) end++;
            if (level == 0) continue;
            int amount = level * 255 / 31;
            Engine.FillAdditiveWindow(Engine.Camera.LeftTop + new Box(0, start, 256, end - start),
                new Color(amount, amount, amount, 255), FadingControl);
        }
    }

    private void ReleaseLower()
    {
        if (!admitted) return;
        Engine.Player?.EndEncounterHold(this);
        admitted = false;
        Regular.Pool.Release(Index, Origin);
        Slot = 0;
    }

    protected override void OnDeath()
    {
        ReleaseLower();
        if (constrained)
        {
            Engine.SetCameraConstraints(oldOrigin, oldExtensions,
                new CameraConstraintRequest(oldLimits.Left, oldLimits.Right, oldLimits.Top, oldLimits.Bottom, CameraConstraintEdges.All));
            constrained = false;
        }
        Head?.Kill();
        base.OnDeath();
    }

    object IMovieActorState.DescribeMovieActor() => new
    {
        Slot, Platform.Phase, Platform.Action, Platform.Step, Platform.Ticks, Platform.Health,
        Platform.EndStep, Platform.BothReady, Platform.Release, Platform.HeadDeparted, Platform.CancelShots,
        linkedGauge, awaitingHead, CameraShakeOffset
    };
}
