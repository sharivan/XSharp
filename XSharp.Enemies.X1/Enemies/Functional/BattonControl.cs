using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Content;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

/// <summary>X1 USA $87:A07F..A45E. Shared Batton state machine; the two variants
/// retain separate assemblies, animation scripts and closed/flight collision definitions.</summary>
public abstract class BattonControl : OriginalAnimatedEnemy
{
    // $87:A1D4 selects row 1 when flight begins; Bone also initializes it
    // at $87:A132. $86:EF39 resolves that row to $86:EF7D. The closed M-501
    // keeps its invulnerability; do not compensate by changing every buster.
    internal static ReadOnlySpan<byte> NativeDamageTable =>
        XSharp.Engine.Players.X1EnemyDamageData.Common;

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage)
    {
        return damage > 0 && attacker is INativeWeaponAttack
            { UsesOriginalWeaponDamage: true, WeaponGame: OriginalGame.X1, NativeWeaponIndex: < 30 } attack
            ? NativeDamageTable[attack.NativeWeaponIndex] : base.GetWeaponDamage(attacker, damage);
    }

    protected abstract bool Bone
    {
        get;
    }
    public bool LimitVerticalPursuit { get; set; }

    private byte mode, phase, flapTimer, flapPeriod;
    [XSharp.Serialization.NamedSnapshotOnly]
    private byte trailDelay;

    private ushort timer;
    private short vx, vy;
    private Vector home;
    private bool unfolding, outsideHome, clearOfTerrain;

    protected override void InitializeOriginalControl()
    {
        home = Origin;
        mode = 2;
        phase = 0;
        unfolding = outsideHome = clearOfTerrain = false;
        vx = vy = 0;
        timer = 1;
        trailDelay = 8;
        ResetFlapClock();
        SetOriginalAnimation(0);
        Invincible = !Bone;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
    }
    private void ResetFlapClock()
    {
        flapTimer = 1;
        // $87:A3AE uses the direct-page slot, independent of the host entity index.
        int phaseOffset = CameraEventSlotAddress == 0 ? Index * 2 : CameraEventSlotAddress >> 5;
        flapPeriod = (byte) (20 + ((phaseOffset + Engine.FrameCounter) & 3));
    }
    protected override void ThinkOriginalControl()
    {
        // $87:A0FA calls $82:806E after updating movement.
        AdvanceFlight();
        // $87:A088 checks the moved actor against weapons before $87:A0FA can retire it.
        if (OwnsWeaponCollisionPass && Alive && !MarkedToRemove)
            CheckOriginalWeapons();
        if (CameraEventSlotAddress != 0 && KillOnOffscreen && !MarkedToRemove && !IsInLiveArea(VectorKind.ORIGIN))
            RetireForProximity();
    }

    protected override bool AutomaticallyRetireOffscreen => CameraEventSlotAddress == 0;

    private void AdvanceFlight()
    {
        switch (mode)
        {
            case 2:
                // $87:A189 calls $82:FC41 with X=2, Y=0. Compare the two
                // integer words against $86:E47D before considering any motion.
                if (Engine.Player is { } target && System.Math.Abs(target.Origin.X.Floor() - Origin.X.Floor()) < 128)
                {
                    mode = 4;
                    phase = 0;
                    if (!Bone)
                        SetOriginalAnimation(1);
                }
                else
                    AdvanceOriginalAnimation();
                return;
            case 4 when phase == 0:
                if ((OriginalAnimation.Flags & 128) == 0)
                {
                    AdvanceOriginalAnimation();
                    return;
                }
                if (Bone && !unfolding)
                {
                    unfolding = true;
                    SetOriginalAnimation(1);
                    return;
                }
                phase = 2;
                Invincible = false;
                timer = 600;
                Velocity = Vector.NULL_VECTOR;
                vx = vy = 0;
                SetOriginalAnimation(2);
                return;
            case 4:
                PlayWingbeat();
                // $87:A3EC subtracts the integer coordinate words. At Y
                // 1095.71875 the distance from home Y 1287 is already 192.
                if (System.Math.Abs(Origin.X.Floor() - home.X.Floor()) >= 296 ||
                    LimitVerticalPursuit && System.Math.Abs(Origin.Y.Floor() - home.Y.Floor()) >= 192)
                {
                    BeginReturn(true);
                    return;
                }
                if (--timer == 0)
                {
                    BeginReturn(false);
                    AdvanceTrail();
                    return;
                }
                if (--flapTimer == 0)
                {
                    flapTimer = flapPeriod;
                    if (Engine.Player is { } player)
                    {
                        var data = Definition.Art.OriginalAnimation;
                        // $87:A250 calls $84:A081 with integer positions. Near a
                        // sector boundary the 5/8 test differs from rounding atan2.
                        Vector aim = player.X1PursuitTarget;
                        int angle = NativeAim32.SelectX1((ushort)Origin.X.Floor(), (ushort)Origin.Y.Floor(),
                            (ushort)aim.X.Floor(), (ushort)aim.Y.Floor());
                        vx = (short) ((short) data.Read(0x86EE37 + angle * 4, false) >> 1);
                        vy = (short) ((short) data.Read(0x86EE39 + angle * 4, false) >> 1);
                        Direction = angle < 16 ? Direction.RIGHT : Direction.LEFT;
                    }
                }
                MoveOriginal(vx, vy);
                AdvanceOriginalAnimation();
                AdvanceTrail();
                return;
            case 6 when phase == 0:
                PlayWingbeat();
                CheckCollisionWithWorld = clearOfTerrain && !outsideHome;
                // $82:825D only integrates Y. Contact may have left a stored X speed.
                MoveOriginal(0, vy);
                AdvanceTrail();
                if (vx != 0)
                    Velocity = (FixedSingle.FromSubpixels(vx), Velocity.Y);
                if (!outsideHome)
                {
                    if (!clearOfTerrain && CollisionAt(Origin + (-16, 0)) == 0 && CollisionAt(Origin + (16, 0)) == 0 &&
                        CollisionAt(Origin + (0, -16)) == 0 && CollisionAt(Origin + (0, 16)) == 0)
                        clearOfTerrain = true;
                    if (clearOfTerrain && BlockedUp)
                    {
                        phase = 2;
                        Invincible = !Bone;
                        CheckCollisionWithWorld = false;
                        SetOriginalAnimation(Bone ? 1 : 3);
                        return;
                    }
                }
                AdvanceOriginalAnimation();
                return;
            case 6 when phase == 2:
                if ((OriginalAnimation.Flags & 128) != 0)
                {
                    phase = 4;
                    timer = 60;
                    if (Bone)
                        SetOriginalAnimation(0);
                }
                AdvanceOriginalAnimation();
                return;
            case 6:
                if (--timer == 0)
                {
                    mode = 2;
                    phase = 0;
                    unfolding = false;
                    SetOriginalAnimation(0);
                    ResetFlapClock();
                }
                else
                    AdvanceOriginalAnimation();
                return;
        }
    }

    // $87:A2B0/$A2DD share one byte across pursuit and ascent. Reset
    // it before asking for a slot, even on a failed request.
    private void AdvanceTrail()
    {
        if (!Bone) return;
        if (trailDelay == 0) trailDelay = 8;
        if (--trailDelay != 0) return;
        trailDelay = 8;
        if (Engine.FindFreeX1SmallEffectSlot(Engine.UseOriginalObjectSlots ? 31 : Consts.MAX_ENTITIES) is not int slot)
            return;
        BattonBoneTrail trail = Engine.Entities.Create<BattonBoneTrail>();
        if (trail == null) return;
        trail.Origin = Origin.RoundToFloor();
        trail.NativeSlot = slot;
        Engine.RetainX1SmallEffectPosition(trail, slot);
        trail.Spawn();
    }

    private void BeginReturn(bool outside, bool afterContact = false)
    {
        mode = 6;
        phase = 0;
        outsideHome = outside;
        clearOfTerrain = false;
        // $87:A299 and $87:A438 clear X, while $87:A0E3 writes only Y.
        // All three store the speed one update before vertical movement.
        if (!afterContact)
            vx = 0;
        vy = 0x280;
        Velocity = (FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(-vy));
        flapTimer = 1;
    }
    protected override void OnContactDamage(Player player)
    {
        base.OnContactDamage(player);
        BeginReturn(false, afterContact: true);
    }
    private void PlayWingbeat()
    {
        // $87A207/$87A2CA gate $87A452 on native subtype bit 0 clear: M-501, not Bone.
        if (!Bone && OriginalAnimation.Flags == 1)
            PlayNativeSound(0x43, "Batton M-501 wingbeat");
    }
    protected override Box GetHitbox()
    {
        var data = Definition.Art.OriginalAnimation;
        if (data is null)
            return base.GetHitbox();
        bool flight = mode == 4 && phase == 2 || mode == 6 && phase < 4;
        int pointer = (Bone ? 0x86CF0F : 0x86CEFB) + (flight ? 10 : 0);
        int x = (sbyte) data.Read(pointer, true), y = (sbyte) data.Read(pointer + 1, true);
        int width = data.Read(pointer + 2, true), height = data.Read(pointer + 3, true);
        if (Direction == Direction.RIGHT)
            x = -x;
        return new Box(x - width, y - height, width * 2, height * 2);
    }
    protected override Box GetCollisionBox()
    {
        return GetHitbox();
    }
}
