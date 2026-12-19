using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;

namespace XSharp.Enemies.X2;

/// <summary>X2 USA $02:CB3A..CC83. Timed gas release, Morgun flame ignition and burn/recovery scripts.</summary>
public sealed class GasPipe : OriginalAnimatedEnemy, IX2LegacyPlacement
{
    void ISerializableListener.OnDeserialized(Serializer serializer) =>
        IX2LegacyPlacement.Restore(this, serializer, GetConfigurationValue<object?>, SetConfigurationValue<object>);

    public static EnemyDefinition Data { get; } = new(typeof(GasPipe), new(EnemyMotion.Stationary, Defense: EnemyDefense.Armored, Health: 1, Damage: 2, Speed: 0), nativeAnimation: true)
    {
        PlacementParameters = (source, origin) => new
        {
            Origin = origin,
            StartsRight = (source & 0x40) != 0,
            FlippedVertically = (source & 0x80) != 0
        }
    };

    public override EnemyDefinition Definition => Data;
    [field: NamedSnapshotOnly]
    public bool StartsRight { get; set; }
    [field: NamedSnapshotOnly]
    public bool FlippedVertically { get; set; }
    private byte mode, timer;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }

    protected override void InitializeOriginalControl()
    {
        mode = 0;
        timer = 30;
        Invincible = true;
        ContactDamage = 0;
        Visible = false;
        Direction = StartsRight ? Direction.RIGHT : Direction.LEFT;
        UpsideDown = FlippedVertically;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        SetOriginalAnimation(0);
    }
    public void Ignite()
    {
        if (mode != 2)
            return;
        PlayNativeSound(0x5F, "Gas Pipe ignition"); // $02CB9D.
        mode = 4; // Initialization runs on the following tick, just like changing $33 inside the emitting branch.
    }
    protected override void ThinkOriginalControl()
    {
        switch (mode)
        {
            case 0:
                Visible = false;
                ContactDamage = 0;
                if (--timer == 0)
                {
                    timer = 240;
                    mode = 2;
                    SetOriginalAnimation(0);
                }
                break;
            case 2:
                if (--timer == 0)
                {
                    mode = 0;
                    timer = 120;
                    Visible = false;
                    return;
                }
                if (Engine.Entities.OfType<Morgun>().Any(m => m.HasFlameContact(Hitbox)))
                    Ignite();
                Visible = (Engine.FrameCounter & 3) == 0;
                if (Visible)
                    AdvanceOriginalAnimation();
                break;
            case 4:
                timer = 90;
                mode = 6;
                ContactDamage = 2;
                Visible = true;
                SetOriginalAnimation(1);
                break;
            case 6:
                AdvanceOriginalAnimation();
                if (OriginalAnimation.ConsumeEventFlags() != 0)
                    PlayNativeSound(0x38, "Gas Pipe flame pulse"); // $02CBE9 -> $02CC7D clears $0F after use.
                if (--timer == 0)
                {
                    SetOriginalAnimation(2);
                    mode = 8;
                }
                break;
            case 8:
                AdvanceOriginalAnimation();
                if ((OriginalAnimation.Flags & 128) != 0)
                {
                    mode = 0;
                    timer = 120;
                    ContactDamage = 0;
                    Visible = false;
                }
                break;
        }
    }
    protected override Box GetHitbox()
    {
        var data = Definition.Art.OriginalAnimation;
        if (data is null)
            return Definition.Hitbox;
        // $02:CBCC installs the fire box on burn initialization, one tick after ignition.
        int pointer = mode is 6 or 8 ? 0x06CDDD : 0x06CDD8;
        int x = (sbyte) data.Read(pointer, true), y = (sbyte) data.Read(pointer + 1, true);
        int w = data.Read(pointer + 2, true), h = data.Read(pointer + 3, true);
        return new(x - w, y - h, w * 2, h * 2);
    }
}
