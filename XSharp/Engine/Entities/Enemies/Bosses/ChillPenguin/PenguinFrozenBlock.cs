using XSharp.Engine.Collision;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using static XSharp.Engine.Entities.Enemies.Bosses.ChillPenguin.ChillPenguin;

namespace XSharp.Engine.Entities.Enemies.Bosses.ChillPenguin;

public class PenguinFrozenBlock : Sprite
{
    #region Precache
    [Precache]
    internal static void Precache()
    {
        Engine.CallPrecacheAction<ChillPenguin>();
    }
    #endregion

    private EntityReference<ChillPenguin> attacker;

    public ChillPenguin Attacker
    {
        get => attacker;
        internal set => attacker = Engine.Entities.GetReferenceTo(value);
    }

    public bool Exploding
    {
        get;
        private set;
    }

    public int Hits
    {
        get;
        private set;
    }

    public PenguinFrozenBlock()
    {
        Layer = 1;
        SpriteSheetName = "ChillPenguin";
        CollisionData = CollisionData.SOLID;

        SetAnimationNames("FrozenBlock");
    }

    protected override Box GetHitbox()
    {
        return PENGUIN_FROZEN_BLOCK_HITBOX;
    }

    public override FixedSingle GetGravity()
    {
        return 0;
    }

    public void Explode()
    {
        if (Exploding)
            return;

        DetatchFromPlayer();

        Exploding = true;
        if (!Engine.PlayNativeSound(XSharp.Engine.Content.OriginalGame.X1, 0x4C, "Penguin frozen block break", GetType().FullName))
            Engine.PlaySound(4, "Ice Freeze"); // $81:BEBA/BEEC.

        PenguinIce.SpawnFragments(Origin);
        Kill();
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();

        // $81:BD16 takes control after X's charge and movement dispatch.
        // The first $1E wait visit belongs to the following update.
        attachAfterMotion = Engine.UpdatePlayerPhysicsBeforeActors;
        if (!attachAfterMotion)
            AttachToPlayer(Engine.Player);
        Health = 8;
        Invincible = true;

        Exploding = false;
        Hits = 0;
        remaining = FROZEN_BLOCK_DURATION - 1;
        hitFrame = -1;

        SetCurrentAnimationByName("FrozenBlock");
    }

    [XSharp.Serialization.NamedSnapshotOnly] private bool attachAfterMotion;

    private void AttachToPlayer(Player player)
    {
        player.ForcedStateException = PlayerState.TAKING_DAMAGE;
        player.ForcedState = PlayerState.STAND;
        player.Velocity = player.Velocity.XVector;
        player.InputLocked = true;
        player.TakeDamageEvent += OnPlayerTakedamage;
        Origin = player.Origin;
        Parent = player;
        Direction = player.Direction;
    }

    protected override void OnBroke()
    {
        Explode();
    }

    private void DetatchFromPlayer()
    {
        var player = Engine.Player;
        if (Parent == player)
        {
            player.ForcedStateException = PlayerState.NONE;
            player.ForcedState = PlayerState.NONE;
            player.InputLocked = Attacker.Exploding;
            player.TakeDamageEvent -= OnPlayerTakedamage;

            Parent = null;
        }
    }

    protected override void OnDeath()
    {
        DetatchFromPlayer();

        base.OnDeath();
    }

    private int remaining;
    private long hitFrame;

    // $81:BECE checks only the high byte of fresh SNES inputs. The low
    // byte contains dash and the shoulder buttons. Simultaneous edges count once.
    internal static int AdvanceTimer(int ticks, Keys current, Keys previous)
    {
        const Keys mask = Keys.LEFT | Keys.RIGHT | Keys.UP | Keys.DOWN | Keys.JUMP | Keys.SHOT | Keys.START | Keys.SELECT;
        return System.Math.Max(0, ticks - 1 - ((current & ~previous & mask) != 0 ? 10 : 0));
    }

    protected override void OnThink()
    {
        base.OnThink();
        var player = Engine.Player;
        if (attachAfterMotion)
        {
            attachAfterMotion = false;
            AttachToPlayer(player);
        }
        if (hitFrame >= 0)
        {
            if (Engine.FrameCounter != hitFrame)
                Explode();
            return;
        }
        int next = AdvanceTimer(remaining, player.Keys, player.LastKeys);
        if (remaining - next > 1)
            Hits++;
        remaining = next;
        if (remaining == 0 || player.GodMode || player.NoClip)
            Break();
    }

    private void OnPlayerTakedamage(Sprite source, Sprite attacker, FixedSingle damage)
    {
        // $81:BEBA sees the freeze flag cleared by the next player update.
        if (Engine.UpdatePlayerPhysicsBeforeActors && Engine.Player.TakingDamage)
            hitFrame = Engine.FrameCounter;
        else
            Explode();
    }
}
