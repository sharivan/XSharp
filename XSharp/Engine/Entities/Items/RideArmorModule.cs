using System;
using XSharp.Engine.Entities.Objects;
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
    private const string Sheet = nameof(RideArmorStation);
    private int age;
    [Property] public RideArmorModuleType Model { get; set; } = RideArmorModuleType.Kangaroo;
    private RideArmorModels Unlock => (RideArmorModels)Model;
    private bool Owned => (Engine.GameManager?.Context.RideArmors & Unlock) == Unlock;

    [Precache]
    internal static void Precache()
    {
        if (Engine.GetSpriteSheetByName(Sheet) == null)
            Engine.PrecacheRideArmorArt();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DurationFrames = 0;
        SpriteSheetName = Sheet;
        SetAnimationNames("StationSelector");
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
        // $01:F17D initializes and hands off to falling without advancing
        // the script. $01:F1FE and $01:F22C then advance once per step.
        int first = Model switch { RideArmorModuleType.Kangaroo => 4, RideArmorModuleType.Hawk => 8, _ => 12 };
        ReadOnlySpan<byte> poses = [1, 0, 2, 3, 2, 0];
        SetCurrentAnimationByName("StationSelector", first + poses[System.Math.Max(0, age - 2) / 2 % poses.Length]);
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
