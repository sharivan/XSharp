using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>Original X2 body choices, 20-update swims and 180-update animation-gated discharge.
/// Native companion/debris and complete combat/culling parity remain separate.</summary>
public sealed class JellySeeker : OriginalAnimatedEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(JellySeeker), new(EnemyMotion.Swim, EnemyAttack.None, EnemyDefense.Normal, Health: 4, Damage: 2, Speed: 0.75, Range: 160, Period: 100, Active: 40, JumpSpeed: 4, ShotSpeed: 3), nativeAnimation: true);
    public override EnemyDefinition Definition => Data;
    // $2A:C52B selects row three. $2A:C588 scans the tip even
    // when the body yields this visit's drawing to its companion.
    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        damage > 0 && attacker is INativeWeaponAttack
            { UsesOriginalWeaponDamage: true, WeaponGame: OriginalGame.X2, NativeWeaponIndex: 0x0C or 0x15 } attack
            ? (FixedSingle)X2CommonDamage.ClassThree[attack.NativeWeaponIndex]
            : base.GetWeaponDamage(attacker, damage);

    private JellySeekerControl control = new();
    public JellySeekerPhase Phase => control.Phase;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.PrecacheNativeSoundContext(OriginalGame.X2, "Song-15");
    }
    protected override void InitializeOriginalControl()
    {
        var data = Data.Art.OriginalAnimation;
        control.Initialize(Origin, data.Table, data.Read);
        OriginalAnimation = control.Animation;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
    }
    protected override void ThinkOriginalControl()
    {
        var data = Data.Art.OriginalAnimation;
        byte? cue = control.Step(Engine.Player?.Origin ?? Origin, Engine.RNG.NextValue, data.Table, data.Read);
        OriginalAnimation = control.Animation;
        Origin = control.Origin;
        Velocity = control.Velocity;
        if (cue is { } command)
            PlayNativeSound(command, "Jelly Seeker electric discharge", context: "Song-15");
    }
    protected override void OnExplode()
    {
        base.OnExplode();
        // $2A:C5C7 requests one bubble before the drop, never on culling.
        if (Engine.CurrentGame == OriginalGame.X2)
            Engine.EmitX2WaterBubble(Origin, Layer);
    }
    protected override Box GetHitbox()
    {
        return control.Phase == JellySeekerPhase.Discharging
        ? new(-24, -24, 48, 44) : new(-9, -17, 18, 34); // $06:CDFB / CDF6.
    }
}
