using System.Linq;
using XSharp.Gameplay.X1;
using XSharp.Engine.Content;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Enemies;

public class Igloo : Enemy
{
    #region StaticFields
    public static readonly FixedSingle HP = 16; // X1 USA $87:E3A3; damage-table class 11.
    public static readonly Box HITBOX = ((0, 0), (-48, -24), (48, 24));

    public static readonly FixedSingle TOMBOT_SPAWN_OFFSET_Y = 38;
    public const int TOMBOT_FIRST_SPAWN_INTERVAL = 156;
    public const int TOMBOT_SPAWN_INTERVAL = 96;
    #endregion

    #region Precache
    [Precache]
    new internal static void Precache()
    {
        Engine.CallPrecacheAction<Tombot.Tombot>();
    }
    #endregion

    // In X1 the generator keeps updating offscreen until destroyed or cleared
    // at the door. Releasing its slot changes later enemies' spawn fractions.
    protected override bool AutomaticallyRetireOffscreen => !UseX1CameraEventSlot;

    private long initializedFrame;
    public X1IglooSpawnerControl OriginalSpawner { get; } = new();
    private bool destructionPending;
    private long destructionFrame;

    public Igloo()
    {
    }

    protected override void OnCreate()
    {
        base.OnCreate();
    }

    public override FixedSingle GetGravity()
    {
        return 0;
    }

    protected override Box GetHitbox()
    {
        return HITBOX;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();

        HitResponse = HitResponse.REFLECT;
        ContactDamage = 0;
        Health = HP;
        SpawnFacedToPlayer = false;

        destructionPending = false;
        destructionFrame = -1;
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        OriginalSpawner.Initialize();
        initializedFrame = Engine.FrameCounter;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (destructionPending)
        {
            if (Engine.FrameCounter > destructionFrame)
            {
                OnBroke();
                Kill();
            }
            return;
        }

        if (Engine.FrameCounter == initializedFrame) return;
        int active = Engine.Entities.OfType<Tombot.Tombot>()
            .Count(actor => (actor.Alive || actor.Spawning) && !actor.MarkedToRemove);
        OriginalSpawner.Advance(active, () => SpawnTombot());
    }

    public EntityReference<Tombot.Tombot> SpawnTombot()
    {
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES) return null;
        var player = Engine.Player;

        Tombot.Tombot tombot = Engine.Entities.Create<Tombot.Tombot>(new
        {
            Origin = Origin + TOMBOT_SPAWN_OFFSET_Y * Vector.DOWN_VECTOR,
            ImmediateTakeoff = true,
            Direction = player != null ? GetHorizontalDirection(player) : Direction.RIGHT
        });

        tombot.Spawn();
        return tombot;
    }

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        // $86:EF37 + row11 offset0226 = $86:F15D. Positive columns
        // are Hadouken04=32, Fire Wave0A=3/14=4 and fists19=5/1A=10.
        // Keep this receiver's own policy; a weapon's fallback damage is not
        // the native resistance of the igloo.
        int acceptedDamage = attacker is INativeWeaponAttack { WeaponGame: OriginalGame.X1 } attack
            ? attack.NativeWeaponIndex switch { 0x04 => 32, 0x0A => 3, 0x14 => 4, 0x19 => 5, 0x1A => 10, _ => 0 }
            : attacker is IWeaponAttackIdentity { AttackIdentity.Weapon: "fire_wave" } named
                ? named.AttackIdentity.Variant == "charged" ? 4 : 3 : 0;
        if (acceptedDamage != 0)
        {
            // Class 11 reflects buster fire, but accepts the named fire/fist columns.
            // There is no per-swing immunity: the movie's frames 368..371 apply four successive 5-HP hits.
            HitResponse previous = HitResponse;
            HitResponse = HitResponse.ACCEPT;
            damage = acceptedDamage;
            try
            {
                return base.OnTakeDamage(attacker, ref damage);
            }
            finally { HitResponse = previous; }
        }
        return base.OnTakeDamage(attacker, ref damage);
    }

    protected override bool OnBreak()
    {
        // $87:E36D requests death state 08; map destruction runs on the next update.
        // Retire the generator with its map patch. Offscreen removal alone
        // must still allow an intact igloo to return.
        Unplace();
        destructionPending = true;
        destructionFrame = Engine.FrameCounter;
        return false;
    }

    protected override void OnBroke()
    {
        base.OnBroke();

        // $87:E472 selects stage-8 map patch 0 ($84:C078), relative to (X-48,Y-32).
        // Clear the three roof/body rows and leave the original six-cell broken base.
        if (Engine.CurrentGame == OriginalGame.X1 && Engine.CurrentStage == 8)
        {
            var layout = Engine.World.ForegroundLayout;
            for (int row = 0; row < 4; row++)
                for (int col = 0; col < 6; col++)
                {
                    int map = row == 3 ? 0x29A + col : 0;
                    var position = Origin + (-48 + col * 16, -32 + row * 16);
                    if (layout.GetSceneFrom(position) != null)
                        layout.SetMapLocal(position, Engine.ResolveLevelMap("ForegroundTilemap", map));
                }
        }
        // Cosmetic ice fragments are a separate presentation adapter.
    }
}
