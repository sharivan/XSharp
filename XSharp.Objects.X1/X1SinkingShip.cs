using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Objects.X1;

/// <summary>Type 3 $28. The hull is drawn by the background plane. The
/// damage receiver, four solid regions and six bomb owners remain live.</summary>
public sealed class X1SinkingShip : Enemy, IPlayerSolidContactSource, IMovieActorState
{
    private static readonly Box Hull = new(-108, 12, 216, 40);
    private static readonly Box Bridge = new(-16, -5, 48, 16);
    private static readonly Box Launchers = new(8, -5, 96, 16);
    private static readonly Box Keel = new(-80, 40, 96, 32);
    private readonly EntityReference<X1ShipBomb>[] bombs = new EntityReference<X1ShipBomb>[6];
    private byte timer, clawTimer, descent, terrainIndex, mapTimer, airborne;
    private short upward;
    private bool secondHalf;
    private Direction contacts;

    public byte Phase { get; private set; }
    public int TerrainIndex => terrainIndex;
    public override bool InitializeInCurrentUpdate => true;
    public override bool OwnsWeaponCollisionPass => true;
    public override bool OwnsPlayerCollisionPass => true;

    object IMovieActorState.DescribeMovieActor() => new
    {
        Phase, timer, secondHalf, upward, clawTimer, descent, terrainIndex, mapTimer, airborne, contacts
    };

    [Precache]
    internal static void Precache()
    {
        Engine.PrecacheNativeSoundContext(OriginalGame.X1);
        Engine.PrecacheEntityAssets<X1ShipBomb>();
        if (X1OceanActors.SkyClawType(Engine) is { } claw)
            Engine.PrecacheEntityAssets(claw);
    }

    protected override Box GetHitbox() => Bridge;
    public override FixedSingle GetGravity() => 0;
    protected override void DoPhysics() { }

    protected override void OnSpawn()
    {
        // The terrain stays in its authored direction even when X enters from the left.
        SpawnFacedToPlayer = false;
        base.OnSpawn();
        KillOnOffscreen = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        Visible = false;
        Health = 64;
        ContactDamage = 0;
        Phase = 2;
        timer = 65;
        upward = 64;
        secondHalf = false;
        clawTimer = descent = terrainIndex = mapTimer = airborne = 0;
        contacts = Direction.NONE;
        Array.Clear(bombs);
        // $82:D97A decrements +34 before testing zero, without seeding it.
        if (Engine.UseOriginalObjectSlots)
            clawTimer = SnesObjectPoolController.GetOrCreate(Engine, 0xE68, 64, 15).Pool.ReadRetainedByte(Index, 0x34);
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Paused || Phase == 6)
            return;
        if (Phase == 2)
            Replenish();
        var before = PixelOrigin;
        ResolvePlayer();
        if (Phase == 2)
        {
            // $82:D785 switches speed before the expiry visit's step.
            if (--timer == 0)
            {
                secondHalf = !secondHalf;
                timer = 65;
                upward = secondHalf ? (short) -64 : (short) 64;
            }
            upward += (short) (secondHalf ? 1 : -1);
            Integrate();
        }
        else
            Sink();
        if ((contacts & Direction.DOWN) != 0 && Engine.Player is { } rider)
            rider.Origin += PixelOrigin - before;
        if (Phase == 2 && InX1Viewport())
            CheckOriginalWeapons(true);
    }

    private void Replenish()
    {
        if (unchecked(--clawTimer) == 0)
        {
            clawTimer = 120;
            X1OceanActors.CreateRegistered(Engine, 0x49, 0x81, PixelOrigin + (20, 0));
        }
        // $82:D9AB..D9E5 scans the logical roster backwards, stopping
        // immediately on exhaustion. $86:CDDA contains fixed X,Y pairs.
        for (int i = bombs.Length - 1; i >= 0; i--)
        {
            if (bombs[i]?.Target is { Alive: true } or { Spawning: true })
                continue;
            var origin = i < 3 ? new Vector(5530 + 16 * i, 403) : new Vector(5514 + 16 * (i - 3), 423);
            bombs[i] = X1OceanActors.Create<X1ShipBomb>(Engine, origin, new { RosterIndex = (byte) i });
            if (bombs[i] is null)
                break;
        }
    }

    // $86:EF37 row 8. Only the bridge at $86:CD8E accepts weapon hits.
    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage)
    {
        if (damage <= 0 || attacker is not INativeWeaponAttack
            { UsesOriginalWeaponDamage: true, WeaponGame: OriginalGame.X1, NativeWeaponIndex: < 30 } hit)
            return base.GetWeaponDamage(attacker, damage);
        return hit.NativeWeaponIndex switch
        {
            2 or 3 or 5 or 6 or 16 or 18 or 19 or 21 or 22 or 23 => 2,
            4 => 32, 11 => 3, 17 => 0, 20 => 4, 27 => 127, _ => 1
        };
    }

    protected override bool OnBreak()
    {
        if (Phase == 2)
        {
            Phase = 4;
            descent = 0;
            Health = 0;
            HitResponse = HitResponse.IGNORE;
        }
        return false;
    }

    public PlayerSolidContact GetPlayerSolidContact(Player player) => player == Engine.Player
        ? new(contacts) { CarriesUp = Velocity.Y < 0 && (contacts & Direction.DOWN) != 0 } : default;

    private void ResolvePlayer()
    {
        contacts = Direction.NONE;
        if (Engine.Player is not { Alive: true, Dying: false, NoClip: false } player || player.Health <= 0)
            return;
        Resolve(Hull);
        Resolve(Phase == 2 ? Bridge : Launchers);
        Resolve(Phase == 2 ? Keel : Bridge);
        Resolve(Phase == 2 ? Launchers : Keel);

        void Resolve(Box region)
        {
            var solid = region + PixelOrigin;
            var playerBox = player.Hitbox.RoundOriginToFloor();
            // $84:9C0E counts the shared edge as one pixel. $82:D7D0
            // subtracts that pixel again for top and side corrections.
            if (!solid.IsOverlaping(playerBox, BoxSide.BORDERS, BoxSide.BORDERS))
                return;
            bool above = playerBox.Center.Y < solid.Center.Y;
            int dy = (above ? playerBox.Bottom - solid.Top : solid.Bottom - playerBox.Top).Floor();
            if (dy >= 7)
            {
                bool left = playerBox.Center.X < solid.Center.X;
                int dx = (left ? playerBox.Right - solid.Left : solid.Right - playerBox.Left).Floor();
                int shift = System.Math.Min(6, dx);
                player.Origin += (left ? -shift : shift, 0);
                contacts |= left ? Direction.RIGHT : Direction.LEFT;
            }
            else if (above)
            {
                player.Origin -= (0, System.Math.Min(2, dy));
                contacts |= Direction.DOWN;
            }
            else
            {
                if (player.Landed)
                    Hurt(player, 0x7F);
                player.Origin += (0, System.Math.Min(3, dy + 1));
                contacts |= Direction.UP;
            }
        }
    }

    private void Integrate()
    {
        Velocity = (0, FixedSingle.FromSubpixels(-upward));
        Origin += Velocity;
    }

    private static byte ReadTerrain(X1TerrainSample point) =>
        (byte) (Engine.World.ForegroundLayout.GetMapFrom(new Vector(point.X, point.Y) + Consts.WORLD_OFFSET)?.CollisionData ?? 0);

    private bool ProbeFloor(Vector previous)
    {
        // $82:D623 leaves the keel ($CD9A) selected for the four breakable rows.
        // $82:D6B2 then switches to $CDA4 for the seabed and both rebounds.
        X1TerrainCollider terrain = new(-32, terrainIndex < 0x18 ? (sbyte)16 : (sbyte)48, 48, 16, 4);
        var contact = X1EnemyTerrain.Resolve(Origin, (ushort) previous.X.Floor(), (ushort) previous.Y.Floor(),
            upward, descent == 2 ? (byte) 8 : (byte) 32, airborne, false, terrain, ReadTerrain);
        airborne = contact.Airborne;
        Origin = contact.Origin;
        return (contact.Contact & 4) != 0;
    }

    private void Sink()
    {
        switch (descent)
        {
            case 0:
                descent = 2;
                upward = 0;
                Velocity = Vector.NULL_VECTOR;
                terrainIndex = 0x14;
                mapTimer = 60;
                PlayNativeSound(0x21, "Ship sinking");
                break;
            case 2:
                if (mapTimer > 0 && --mapTimer == 0)
                    X1ShipTerrain.DamageDeck(Engine);
                var previous = Origin;
                upward = (short) (System.Math.Max(-1024, (int) upward) - 8);
                Integrate();
                if (!ProbeFloor(previous))
                    break;
                PlayNativeSound(0x25, "Ship impact");
                if (terrainIndex < 0x18)
                {
                    X1ShipTerrain.OpenRow(Engine, terrainIndex++);
                    upward = 0;
                }
                else
                {
                    descent = 4;
                    upward = 0x300;
                }
                break;
            case 4:
            case 6:
                // $82:D6FE and D722 test terrain before the next integration.
                if (ProbeFloor(Origin))
                {
                    if (descent == 4)
                    {
                        upward = 0x200;
                        PlayNativeSound(0x25, "Ship rebound");
                    }
                    descent += 2;
                }
                upward -= 32;
                Integrate();
                break;
            case 8:
                PlayNativeSound(0x25, "Ship settles");
                X1ShipTerrain.Settle(Engine, PixelOrigin);
                Phase = 6;
                contacts = Direction.NONE;
                Velocity = Vector.NULL_VECTOR;
                break;
        }
    }
}
