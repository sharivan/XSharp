using XSharp.Enemies.Common.Native;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

internal readonly record struct GroundSineFallerQuery(Vector Previous, Vector Moved, short Upward, byte Gravity, byte Airborne);

/// <summary>X1 $81:D2CF..D540, nonzero-subtype path. Velocities are signed 8.8,
/// positive upward. Source movement occurs before the pursuit speed clamp.</summary>
[XSharp.Serialization.Serializable]
internal sealed class GroundSineFallerMotion
{
    internal Vector Origin
    {
        get; private set;
    }
    internal short Horizontal
    {
        get; private set;
    }
    internal short Upward { get; private set; } = -512;
    internal byte Mode { get; private set; } = 2;
    internal byte Phase
    {
        get; private set;
    }
    internal byte Wait
    {
        get; private set;
    }
    internal byte Gravity
    {
        get; private set;
    }
    internal byte Airborne
    {
        get; private set;
    }
    internal NativeSpriteAnimation Animation { get; } = new();
    private readonly Vector anchor;
    private bool chasingLeft, hurtPlayer;
    internal GroundSineFallerMotion(Vector origin)
    {
        Origin = anchor = origin;
        Set(0);
    }
    internal void HurtPlayer()
    {
        hurtPlayer = true;
    }

    internal void WeaponHit()
    {
        Horizontal = 0;
    }

    internal void Advance(Vector player, int cameraTop, Func<GroundSineFallerQuery, X1TerrainResult> resolve)
    {
        Vector previous = Origin;
        switch (Mode)
        {
            case 2:
                Animate();
                Move();
                // $81:D38C checks both the borrow and the wrapped 16-bit difference.
                ushort gate = unchecked((ushort) (cameraTop + 32));
                ushort movedY = unchecked((ushort) Origin.Y.Floor());
                if (movedY > gate && unchecked((ushort) (gate - movedY)) >= 0x40)
                    Mode = 4;
                CheckAnchor(player);
                break;
            case 4:
                if (hurtPlayer)
                {
                    Mode = 6;
                    Phase = 0;
                    break;
                }
                Animate();
                if (Phase == 0)
                {
                    Horizontal = 0;
                    Upward = -64;
                    chasingLeft = unchecked((ushort) Origin.X.Floor()) >= unchecked((ushort) player.X.Floor());
                    Phase = 2;
                }
                else if (Phase == 2)
                {
                    Horizontal = unchecked((short) (Horizontal + (chasingLeft ? -64 : 64)));
                    Move();
                    bool playerLeft = unchecked((short) (player.X.Floor() - Origin.X.Floor())) < 0;
                    if (playerLeft != chasingLeft)
                        Phase = 4;
                    Horizontal = (short) System.Math.Clamp((int) Horizontal, -1024, 1024);
                    CheckAnchor(player);
                }
                else
                {
                    if (Horizontal == 0)
                        Phase = 0;
                    else
                    {
                        Horizontal = unchecked((short) (Horizontal + (chasingLeft ? 32 : -32)));
                        Move();
                    }
                    CheckAnchor(player);
                }
                ResolveTerrain();
                break;
            case 6:
                if (Phase == 0)
                {
                    Phase = 1;
                    Upward = 1024;
                    Horizontal = 0;
                }
                Move();
                Animate();
                ResolveTerrain();
                break;
            case 8:
                if (Phase == 0)
                {
                    Phase = 1;
                    Horizontal = Upward = 0;
                    Gravity = 64;
                    Set(1);
                }
                Upward = unchecked((short) (Upward - Gravity));
                Move();
                var floor = Resolve();
                if ((floor.Contact & 4) != 0)
                {
                    Mode = 10;
                    Phase = 2;
                }
                break;
            case 10:
                if (Phase == 0)
                {
                    Phase = 2;
                    Set(1);
                }
                if (Phase == 2)
                {
                    Animate();
                    if ((Animation.Flags & 128) != 0)
                    {
                        Phase = 4;
                        Set(2);
                        Wait = 48;
                        Upward = -64;
                    }
                }
                else if (Phase == 4)
                {
                    Animate();
                    Origin += (0, FixedSingle.FromSubpixels(-Upward));
                    if (--Wait == 0)
                    {
                        Phase = 6;
                        Set(3);
                    }
                }
                else
                    Animate();
                break;
            default:
                throw new InvalidOperationException("Invalid ground Sine Faller source mode.");
        }
        void ResolveTerrain()
        {
            byte contact = Resolve().Contact;
            if (contact == 0)
                return;
            Mode = (byte) ((contact & 4) != 0 ? 10 : 8);
            Phase = 0;
        }
        X1TerrainResult Resolve()
        {
            var result = resolve(new(previous, Origin, Upward, Gravity, Airborne));
            Origin = result.Origin;
            Gravity = result.Gravity;
            Airborne = result.Airborne;
            return result;
        }
    }
    private void CheckAnchor(Vector player)
    {
        // $81:D4FC..D51E takes the magnitude using unsigned word comparisons.
        static int Distance(int a, int b) => System.Math.Abs(unchecked((ushort) a) - unchecked((ushort) b));

        if (Distance(anchor.X.Floor(), player.X.Floor()) >= 256 || Distance(anchor.Y.Floor(), player.Y.Floor()) >= 192)
        {
            Mode = 6;
            Phase = 0;
        }
    }
    private void Move()
    {
        Origin += (FixedSingle.FromSubpixels(Horizontal), FixedSingle.FromSubpixels(-Upward));
    }

    private void Set(int selector)
    {
        var d = GroundSineFaller.Data.Art.OriginalAnimation;
        Animation.Set(d.Table, selector, d.Read);
    }
    private void Animate()
    {
        var d = GroundSineFaller.Data.Art.OriginalAnimation;
        Animation.Advance(d.Table & 0xFF0000, d.Read);
    }
}
