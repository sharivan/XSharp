using System;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Items;

public enum RideArmorModuleType
{
    Kangaroo = 2, Hawk = 4, Frog = 8
}

/// <summary>X3 field module. Chimera is released from a hanger separately.</summary>
[Entity("item_ride_armor_module")]
public sealed class RideArmorModule : Item
{
    private const string Sheet = nameof(RideArmorModule);
    private int age;
    [Property] public RideArmorModuleType Model { get; set; } = RideArmorModuleType.Kangaroo;
    private RideArmorModels Unlock => (RideArmorModels)Model;
    private bool Owned => (Engine.GameManager?.Context.RideArmors & Unlock) == Unlock;

    [Precache]
    internal static void Precache()
    {
        if (Engine.GetSpriteSheetByName(Sheet) == null)
            Engine.CreateGeneratedSpriteSheet(Sheet, 12, 16, ModulePixel);
    }

    // Small metal cartridges with a pulsing K, H or F indicator.
    private static int ModulePixel(int pose, int x, int y)
    {
        if (pose >= 12) return 0;
        int dx = System.Math.Abs(x * 2 + 1), dy = System.Math.Abs(y * 2 + 1);
        if (dx + dy > 26) return 0;
        if (dx == 15 || dy == 15 || dx + dy == 26) return unchecked((int)0xFF101930);
        if (dx > 9 || dy > 9) return unchecked((int)(y < -5 || x < -5 ? 0xFFDBF6FF : 0xFF52769F));
        int column = x + 2, row = y + 3;
        bool lit = column is >= 0 and < 5 && row is >= 0 and < 7 && (column == 0 || (pose / 4) switch
        {
            0 => column == System.Math.Abs(row - 3) + 1,
            1 => column == 4 || row == 3,
            _ => row == 0 || row == 3 && column < 4
        });
        if (!lit) return unchecked((int)0xFF172743);
        return unchecked((int)((pose & 3) switch
        {
            0 => 0xFFFFFFFF, 1 => 0xFF95FFFF, 2 => 0xFF4CDBFF, _ => 0xFF42A5FF
        }));
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DurationFrames = 0;
        SpriteSheetName = Sheet;
        SetAnimationNames("Original");
    }

    public override bool CanSpawnFromProximity() => !Owned && base.CanSpawnFromProximity();

    protected override void OnSpawn()
    {
        base.OnSpawn();
        if (Owned || !System.Enum.IsDefined(Model))
        {
            Kill();
            return;
        }
        age = 0;
        Velocity = Vector.NULL_VECTOR;
        CheckCollisionWithWorld = true;
        CheckCollisionWithSolidSprites = false;
        ShowPose();
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Owned)
        {
            Kill();
            return;
        }
        age++;
        ShowPose();
    }

    private void ShowPose()
    {
        // Assembly 3E scripts 5..7 at $3F:97C2. Six two-tick steps.
        int first = Model switch { RideArmorModuleType.Kangaroo => 0, RideArmorModuleType.Hawk => 4, _ => 8 };
        ReadOnlySpan<byte> poses = [1, 0, 2, 3, 2, 0];
        SetCurrentAnimationByName("Original", first + poses[age / 2 % poses.Length]);
        Animating = false;
    }

    protected override bool TracksMountedPlayer => false;
    protected override Box GetHitbox() => new(-8, -8, 16, 16);
    protected override Box GetCollisionBox() => GetHitbox();
    public override FixedSingle GetGravity() => FixedSingle.FromSubpixels(0x37);
    protected override FixedSingle GetTerminalDownwardSpeed() => 5;

    protected override void DoPhysics()
    {
        // $01:F17D initializes without moving. The first downward step
        // clears stored speed as it hands off to the falling routine.
        if (age < 2) return;
        base.DoPhysics();
        if (age == 2) Velocity = Vector.NULL_VECTOR;
    }

    protected override void OnCollecting(Player player)
    {
        if (Owned || Engine.GameManager?.Context is not { } session) return;
        session.RideArmors |= Unlock;
        // $01:F23D requests cue 19 and counts down sixteen updates.
        Engine.PlayCollectionSound(Players.CollectionAudioAction.SubTank);
        Engine.Freeze(16);
    }
}
