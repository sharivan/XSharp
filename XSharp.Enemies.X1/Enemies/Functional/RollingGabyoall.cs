using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

/// <summary>X1 USA $87:D119..D3AC: bounded patrol, forty-tick decision clock,
/// native RNG branching and script-driven transformations.</summary>
public sealed class RollingGabyoall : OriginalAnimatedEnemy, IEntitySnapshotListener
{
    public static EnemyDefinition Data { get; } = new(typeof(RollingGabyoall), new(EnemyMotion.Fly, EnemyAttack.None, EnemyDefense.Armored, Health: 1, Damage: 3), nativeAnimation: true)
    {
        PreparePalette = () =>
        {
            using var stream = OpenCrawler();
            return Array.ConvertAll(BaseEngine.ReadX1ObjectPalette(stream), XSharp.Graphics.Color.FromBgra);
        },
        PrepareTexture = texture =>
        {
            using var stream = OpenCrawler();
            var crops = Data.Art.Frames.Select(f =>
                new Box(f.Left + f.OriginX, f.Top + f.OriginY, f.Left, f.Top, f.Width, f.Height)).ToArray();
            BaseEngine.CopyX1ObjectPoses(stream, texture, crops);
        }
    };

    private static Stream OpenCrawler() =>
        typeof(RollingGabyoall).Assembly.GetManifestResourceStream("X1Crawler.15.bin")
        ?? throw new InvalidDataException("Missing X1 crawler graphics.");

    public override byte? OriginalObjectPalette => 5;
    public override EnemyDefinition Definition => Data;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }

    private byte mode, phase, timer;
    private bool alternate, longTransform;
    private short vx;
    private int homeX;
    private bool transformRight;

    private bool PlayerOnRight() =>
        Engine.Player is { } player && (ushort) player.Origin.X.Floor() >= (ushort) Origin.X.Floor();

    private void SetPatrolSpeed(bool right)
    {
        vx = right ? (short) 0xC0 : (short) -0xC0;
        Velocity = (FixedSingle.FromSubpixels(vx), 0);
    }

    protected override void InitializeOriginalControl()
    {
        homeX = Origin.X.Floor();
        mode = 2;
        phase = 0;
        timer = 40;
        alternate = true;
        SetPatrolSpeed(PlayerOnRight());
        Invincible = true;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        SetOriginalAnimation(3);
    }
    void IEntitySnapshotListener.OnSnapshotRestored()
    {
        // The old FixedSingle homeX is skipped by the named reader. Zero is a
        // valid anchor, so only recover an impossible displacement from placement.
        if (Alive && homeX == 0 && System.Math.Abs(Origin.X.Floor()) > 48)
            homeX = GetConfigurationValue(nameof(Origin), Origin).X.Floor();
    }

    protected override void ThinkOriginalControl()
    {
        if (mode == 2)
        {
            if (--timer == 0)
            {
                int choice = Engine.RNG.NextValue() & 7;
                bool skip = alternate ? choice == 0 : choice >= 4;
                longTransform = alternate ? choice >= 4 : choice >= 2;
                if (skip)
                {
                    timer = 40;
                    Patrol();
                    UpdateContact();
                    return;
                }
                alternate = !alternate;
                // $87:D30A samples the target now. $87:D20E writes the speed on the next dispatch.
                transformRight = PlayerOnRight();
                mode = 4;
                phase = 0;
                UpdateContact();
                return;
            }
            Patrol();
            UpdateContact();
            return;
        }
        if (phase == 0)
        {
            SetOriginalAnimation(alternate ? 1 : 2);
            SetPatrolSpeed(transformRight);
            phase = longTransform ? (byte) 6 : alternate ? (byte) 4 : (byte) 2;
            if (longTransform)
                timer = 128;
            UpdateContact();
            return;
        }
        if (phase == 6)
        {
            if (--timer == 0)
            {
                phase = 8;
                UpdateContact();
                return;
            }
            if ((OriginalAnimation.Flags & 128) != 0)
            {
                alternate = (OriginalAnimation.Flags & 15) != 1;
                SetOriginalAnimation(alternate ? 1 : 2);
            }
            else
                AdvanceOriginalAnimation();
            Patrol();
            UpdateContact();
            return;
        }
        if ((OriginalAnimation.Flags & 128) != 0)
        {
            mode = 2;
            phase = 0;
            timer = 40;
        }
        else
        {
            Patrol();
            AdvanceOriginalAnimation();
        }
        UpdateContact();
    }
    private void Patrol()
    {
        MoveOriginal(vx, 0);
        // $87:D368 compares the integer word and clamps only that word, leaving the fraction intact.
        int delta = Origin.X.Floor() - homeX;
        if (delta is > -48 and < 48)
            return;
        Origin += ((delta >= 0 ? 48 : -48) - delta, 0);
        SetPatrolSpeed(vx < 0);
        Direction = Direction.Oposite();
    }
    private void UpdateContact()
    {
        int flags = OriginalAnimation.Flags;
        ContactDamage = (flags & 0x20) != 0 ? 0 : 3;
        HitResponse = (flags & 0x30) == 0x30 ? HitResponse.IGNORE : HitResponse.REFLECT;
    }

    protected override Box GetHitbox()
    {
        var data = Definition.Art.OriginalAnimation;
        int flags = OriginalAnimation.Flags;
        int pointer = (flags & 0x10) != 0 ? 0x86D3D9 : (flags & 0x22) == 0x22 ? 0x86D3E3 : 0x86D3DE;
        int x = (sbyte) data.Read(pointer, true), y = (sbyte) data.Read(pointer + 1, true);
        int width = data.Read(pointer + 2, true), height = data.Read(pointer + 3, true);
        if (Direction == Direction.RIGHT)
            x = -x;
        return new Box(x - width, y - height, width * 2, height * 2);
    }
}
