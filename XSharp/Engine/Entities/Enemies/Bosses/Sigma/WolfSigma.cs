using System;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Enemies.Bosses.Sigma;

public class WolfSigma : SigmaRoomBoss
{
    // $88:CBDA selects row zero during the sixty-visit cooldown.
    protected override bool ReflectDuringCooldown => true;
    protected override ReadOnlySpan<byte> Resistance =>
        [128, 128, 1, 128, 128, 128, 128, 128, 128, 2, 128, 128, 128, 128, 128,
         128, 128, 128, 2, 128, 128, 128, 128, 128, 128, 128, 128, 128, 128, 1];

    private EntityReference<WolfHand> left, right;
    private EntityReference<WolfBackdrop> backdrop;
    private int age, delay, shotIndex;
    private bool active;
    private enum Attack { Wait, Fan, Sweep, Hand }
    private Attack attack;

    [Precache]
    new internal static void Precache()
    {
        var sheet = Engine.CreateSpriteSheet("WolfSigma", true, true);
        sheet.CurrentTexture = Engine.CreateImageTextureFromEmbeddedResource("Sprites.Enemies.Bosses.X1.Wolf Sigma.png");
        var room = sheet.AddFrameSquence("Room");
        var head = sheet.AddFrameSquence("Head");
        var hand = sheet.AddFrameSquence("Hand");
        for (int i = 0; i < 5; i++)
        {
            room.AddFrame(128,104,2 + i * 258,1,256,208,1);
            head.AddFrame(32,40,2 + i * 258,212,64,76,1);
            // The last column below the head is fire. The lit claw
            // occupies the first cell of the three action poses above it.
            if (i == 4) hand.AddFrame(16,13,1172,211,32,27,1);
            else hand.AddFrame(16,13,2 + i * 258,290,32,27,1);
        }
        var orb = sheet.AddFrameSquence("Orb");
        orb.AddFrame(8,8,1127,271,16,16,2,true);
        orb.AddFrame(8,8,1147,271,16,16,2);
        var flame = sheet.AddFrameSquence("Flame");
        flame.AddFrame(16,16,1034,297,32,31,2,true);
        flame.AddFrame(16,16,1070,297,32,31,2);
        flame.AddFrame(16,16,1106,297,32,31,2);
        var bolt = sheet.AddFrameSquence("Bolt");
        bolt.AddFrame(16,16,1242,263,32,32,2,true);
        sheet.ReleaseCurrentTexture();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = "WolfSigma";
        SpawnFacedToPlayer = false;
        SetAnimationNames("Head");
        InitialAnimationName = "Head";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Direction = DefaultDirection;
        InvincibilityFrames = 60;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        HitResponse = HitResponse.IGNORE;
        ContactDamage = 0;
        Animating = false;
        age = delay = 0;
        active = false;
        backdrop = Engine.Entities.Create<WolfBackdrop>(new { Origin = new Vector(128, 104) });
        backdrop.Target.Spawn();
        left = CreateHand(42);
        right = CreateHand(214);
    }

    private EntityReference<WolfHand> CreateHand(int x)
    {
        var hand = Engine.Entities.Create<WolfHand>(new { Origin = new Vector(x, 112) });
        hand.Target.OwnerBoss = this;
        hand.Target.Spawn();
        return hand;
    }

    public override FixedSingle GetGravity() => 0;
    protected override Box GetHitbox() => new(-10, -32, 20, 18);
    public override bool UsesInclusiveWeaponContact => true;
    public override bool OwnsPlayerCollisionPass => true;
    protected override void OnPlayBossBattleOST()
    {
        if (Consts.ENABLE_OST && !Engine.PlayNativeMusic(OriginalGame.X1, 0x2B))
            Engine.PlayWolfSigmaBatleOST();
    }

    protected override void OnHealthFilled() => delay = 30;

    protected override void OnThink()
    {
        base.OnThink();
        if (Exploding || MarkedToRemove || age > 579 && Health <= 0 && !HealthFilling) return;
        if (!active)
        {
            // $65 conversion, relative to formation at d377. Keep the
            // last thirty locked visits separate from the 32 HP writes.
            age++;
            // $88:CAF3 follows the shared defeat sequence, not the lethal hit.
            if (age == 128 && Consts.ENABLE_OST && !Engine.PlayNativeMusic(OriginalGame.X1, 0x2F))
                Engine.PlayWolfSigmaIntroIntroOST();
            int step = age switch { < 37 => 0, < 97 => 1, < 128 => 2, < 285 => 3, _ => 4 };
            SetCurrentAnimationByName("Head", step);
            backdrop.Target.SetCurrentAnimationByName("Room", step);
            left.Target.SetCurrentAnimationByName("Hand", step);
            right.Target.SetCurrentAnimationByName("Hand", step);
            if (age == 579) StartHealthFilling();
            if (delay == 0 || --delay > 0) return;
            active = true;
            attack = Attack.Wait;
            delay = 16;
            ContactDamage = 10;
            OnStartBattle();
            return;
        }
        // $88:CC2D restores $86:D793 after the smaller weapon receiver ($D79D).
        CheckStagePlayerContact(new Box(Origin, (-23, -34), (23, 10)));
        if (Health <= 0 || --delay > 0) return;
        switch (attack)
        {
            case Attack.Wait:
                int choice = Engine.RNG.NextValue(4);
                if (choice < 2)
                {
                    attack = choice == 0 ? Attack.Fan : Attack.Sweep;
                    shotIndex = choice == 0 ? 8 : 63;
                    delay = choice == 0 ? 30 : 60;
                }
                else
                {
                    (choice == 2 ? left : right).Target.Command();
                    attack = Attack.Hand;
                }
                break;
            case Attack.Fan:
                ReadOnlySpan<int> vx = [1444, 1228, 912, 496, 0, -496, -912, -1228, -1444];
                ReadOnlySpan<int> vy = [1444, 1636, 1828, 1984, 2048, 1984, 1828, 1636, 1444];
                delay = 16;
                if (Launch("WolfSigma", "Orb", (128,78), vx[shotIndex], vy[shotIndex], 13, 64, 10, 7) && --shotIndex < 0)
                    Rest();
                break;
            case Attack.Sweep:
                delay = 3;
                if (Launch("WolfSigma", "Flame", (128,86), -64 * ((shotIndex >> 1) - 16), 2048, 1, 15, 14, 10)
                    && --shotIndex < 0)
                    Rest();
                break;
            case Attack.Hand:
                if (!left.Target.Busy && !right.Target.Busy) Rest();
                break;
        }
    }

    private void Rest()
    {
        attack = Attack.Wait;
        delay = 48 + Engine.RNG.NextValue(32);
    }

    protected override void OnDying()
    {
        active = false;
        ContactDamage = 0;
        HitResponse = HitResponse.IGNORE;
        left?.Target?.Kill();
        right?.Target?.Kill();
        base.OnDying();
    }

    protected override void OnDeath()
    {
        backdrop?.Target?.Kill();
        left?.Target?.Kill();
        right?.Target?.Kill();
        base.OnDeath();
    }
}

public sealed class WolfBackdrop : Sprite
{
    public override byte? OriginalObjectPriority => 0;
    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = "WolfSigma";
        SetAnimationNames("Room");
        InitialAnimationName = "Room";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Layer = 0;
        Animating = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        KillOnOffscreen = false;
    }

    protected override Box GetHitbox() => Box.EMPTY_BOX;
    public override FixedSingle GetGravity() => 0;
}

public sealed class WolfHand : Sprite
{
    internal EntityReference<WolfSigma> OwnerBoss { get; set; }
    private int center, phase, timer, charge;
    private Vector home;
    private enum Motion { Orbit, Aim, Descend, Hold, Return, Fire }
    private Motion motion;
    internal bool Busy => motion != Motion.Orbit;
    internal void Command()
    {
        home = Origin;
        timer = 37;
        motion = Motion.Aim;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = "WolfSigma";
        SetAnimationNames("Hand");
        InitialAnimationName = "Hand";
    }

    public override FixedSingle GetGravity() => 0;
    protected override Box GetHitbox() => new(-16, -12, 32, 24);
    protected override Box GetCollisionBox() => GetHitbox();

    protected override void OnSpawn()
    {
        base.OnSpawn();
        center = Origin.X.Floor();
        charge = 52;
        Animating = false;
        CheckCollisionWithWorld = false;
        CollisionData = CollisionData.SOLID;
        KillOnOffscreen = false;
    }

    // $86:EEB7, projected to the high byte after multiplication by eight.
    private static int Offset(int n)
    {
        ReadOnlySpan<int> quarter = [0, 99, 195, 284, 361, 425, 472, 501, 512];
        int i = n & 15;
        return (quarter[i > 8 ? 16 - i : i] * ((n & 16) == 0 ? 1 : -1)) >> 5;
    }

    private void Discharge()
    {
        OwnerBoss.Target.Launch("WolfSigma", "Bolt", (Origin.X,112), 0, 0, 0, 18, 12, 16);
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (OwnerBoss?.Target is not { Alive: true } owner || owner.Exploding) { Kill(); return; }
        if (Engine.BossIntroducing) return;
        switch (motion)
        {
            case Motion.Orbit:
                if ((Engine.FrameCounter & 1) == 0)
                    phase = (phase + (center == 42 ? -1 : 1)) & 31;
                Velocity = new Vector(center + Offset(phase), 112 - Offset(phase + 8)) - Origin;
                if (--charge == 0) { Discharge(); charge = 103; }
                break;
            case Motion.Aim:
                Velocity = Vector.NULL_VECTOR;
                if (--timer > 0) break;
                var delta = Engine.Player.Origin - Origin;
                int distance = (int)System.Math.Sqrt((double)(delta.X * delta.X + delta.Y * delta.Y));
                timer = System.Math.Max(1, distance / 4);
                Velocity = delta / timer;
                motion = Motion.Descend;
                break;
            case Motion.Descend:
                if (--timer > 0) break;
                Velocity = Vector.NULL_VECTOR;
                timer = 60;
                motion = Motion.Hold;
                break;
            case Motion.Hold:
                if (--timer <= 0) motion = Motion.Return;
                break;
            case Motion.Return:
                var diff = home - Origin;
                if (diff.X.Abs < 2 && diff.Y.Abs < 2)
                {
                    Velocity = diff;
                    timer = 30;
                    motion = Motion.Fire;
                }
                else
                    Velocity = diff / System.Math.Max(1, (diff.X.Abs + diff.Y.Abs).Floor() / 2);
                break;
            case Motion.Fire:
                Velocity = Vector.NULL_VECTOR;
                if (--timer == 12) Discharge();
                if (timer == 0) motion = Motion.Orbit;
                break;
        }
    }
}
