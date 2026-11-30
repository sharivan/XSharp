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
    public const int TOMBOT_FIRST_SPAWN_INTERVAL = 166;
    public const int TOMBOT_SPAWN_INTERVAL = 96;
    #endregion

    #region Precache
    [Precache]
    new internal static void Precache()
    {
        Engine.CallPrecacheAction<Tombot.Tombot>();
    }
    #endregion

    private bool firstSpawn;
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

        HitResponse = HitResponse.REFLECT; // TODO : This enemy should only reflect shots but Fire Wave (or another desired weapon).
        ContactDamage = 0;
        Health = HP;
        SpawnFacedToPlayer = false;

        firstSpawn = true;
        destructionPending = false;
        destructionFrame = -1;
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

        if (firstSpawn)
        {
            if (FrameCounter == TOMBOT_FIRST_SPAWN_INTERVAL)
            {
                firstSpawn = false;
                SpawnTombot();
            }
        }
        else if ((FrameCounter - TOMBOT_FIRST_SPAWN_INTERVAL) % TOMBOT_SPAWN_INTERVAL == 0)
        {
            SpawnTombot();
        }
    }

    public EntityReference<Tombot.Tombot> SpawnTombot()
    {
        var player = Engine.Player;

        Tombot.Tombot tombot = Engine.Entities.Create<Tombot.Tombot>(new
        {
            Origin = Origin + TOMBOT_SPAWN_OFFSET_Y * Vector.DOWN_VECTOR,
            Direction = player != null ? GetHorizontalDirection(player) : Direction.RIGHT
        });

        tombot.Spawn();
        return tombot;
    }

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (attacker is INativeWeaponAttack { WeaponGame: OriginalGame.X1, NativeWeaponIndex: 0x19 or 0x1A } attack)
        {
            // Class 11 reflects buster fire, but accepts fist columns 19/1A as 5/10 damage.
            // There is no per-swing immunity: the movie's frames 368..371 apply four successive 5-HP hits.
            HitResponse previous = HitResponse;
            HitResponse = HitResponse.ACCEPT;
            damage = attack.NativeWeaponIndex == 0x1A ? 10 : 5;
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
