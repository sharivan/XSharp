using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>The carried $82 form of X3 event $33. Its first floor contact bypasses rolling.</summary>
public sealed class GansekiCarrierRock : Enemy
{
    protected override byte? OriginalObjectQueue => 6;
    public override byte? OriginalObjectPriority => 2;
    protected override int? ObjectSubmissionIndex => CameraEventSlotAddress;

    private enum Phase { Held, Falling, Expiring }

    private Phase phase;
    private bool released;
    private int remaining;

    public override OriginalGame SoundGame => OriginalGame.X3;

    [Precache]
    internal static void Precache()
    {
        Engine.CallPrecacheAction<RockFragment>();
        const string path = "Sprites.Enemies.X3.enemies1.png";
        const string key = nameof(GansekiCarrierRock);
        var assembly = typeof(GansekiCarrierRock).Assembly;
        if (assembly.GetManifestResourceInfo($"{assembly.GetName().Name}.Assets.{path}") == null)
            return;

        // The existing sheet contains a single isolated rock below the rider.
        // Only its eight foreground colors are mapped. The magenta key maps to index zero.
        var sheet = Engine.CreateSpriteSheet(key, true, true);
        sheet.CurrentPalette = Engine.PrecachePalette(key,
        [
            Color.Transparent,
            new Color(56, 16, 0, 255), new Color(72, 24, 8, 255),
            new Color(88, 48, 24, 255), new Color(112, 64, 40, 255),
            new Color(136, 80, 48, 255), new Color(168, 96, 56, 255),
            new Color(208, 128, 88, 255), new Color(224, 176, 120, 255)
        ]);
        sheet.CurrentTexture = Engine.CreateImageTextureFromEmbeddedResource(assembly, path);
        var pose = sheet.AddFrameSquence("Rock");
        pose.Hitbox = new Box(-23, -23, 46, 46);
        pose.AddFrame(24, 24, 2, 789, 48, 48, 1, true);
        var pieces = sheet.AddFrameSquence("Original");
        pieces.AddFrame(6, 5, 59, 805, 11, 8, 1, false);
        pieces.AddFrame(4, 5, 126, 801, 8, 8, 1, false);
        pieces.AddFrame(2, 3, 77, 805, 4, 6, 1, false);
        pieces.AddFrame(8, 8, 140, 797, 16, 16, 1, false);
        sheet.ReleaseCurrentTexture();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = nameof(GansekiCarrierRock);
        SetAnimationNames("Rock");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        phase = Phase.Held;
        remaining = 0;
        Velocity = Vector.NULL_VECTOR;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        KillOnOffscreen = false;
        ContactDamage = 4;
        Health = 32;
        HitResponse = HitResponse.ACCEPT;
    }

    // The owner can signal release while the child is still in the spawn queue.
    internal void Release() => released = true;

    protected override Box GetHitbox() => new(-23, -23, 46, 46);
    public override FixedSingle GetGravity() => 0;
    protected override Vector IntegratePhysicsVelocity(bool landed, bool blockedUp) => Velocity;
    protected override void DoPhysics() { }

    protected override void OnThink()
    {
        base.OnThink();
        switch (phase)
        {
            case Phase.Held:
                // $02:E549 merely arms the acceleration. The next update moves.
                if (released)
                {
                    released = false;
                    phase = Phase.Falling;
                    CheckCollisionWithWorld = true;
                    KillOnOffscreen = true;
                }
                break;

            case Phase.Falling:
                // $02:E65E and $02:E482. The carried form never checks terrain type $3F.
                Velocity = (0, Velocity.Y + FixedSingle.FromSubpixels(32));
                base.DoPhysics();
                if (!Landed)
                    break;
                PlayNativeSound(0x49, "Ganseki Carrier rock landing");
                Velocity = Vector.NULL_VECTOR;
                ContactDamage = 0;
                HitResponse = HitResponse.IGNORE;
                phase = Phase.Expiring;
                remaining = 64;
                break;

            case Phase.Expiring:
                // $02:E514 tests the current count before decrementing it.
                if (remaining == 0)
                {
                    Kill();
                    break;
                }
                Visible = RockFragment.Blink(this, remaining);
                remaining--;
                break;
        }
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage)
    {
        return X3EnemyDamage.TryReceiver02(attacker, damage, out var value) ? value : base.GetWeaponDamage(attacker, damage);
    }

    protected override void OnExplode() => RockFragment.Emit(this, randomOrientation: true);
    protected override void DropItems() { }
}
