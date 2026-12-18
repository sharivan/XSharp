using System;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

// Logical scene actor. The carrier advances its motion once per update,
// even if the factory has deferred insertion into the active entity list.
internal sealed class RoadAttackerPassenger : Entity
{
    [Precache]
    internal static void Precache() { }

    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckTouchingEntities = KillOnOffscreen = false;
    }
}

// Intro encounter, actor $32. Stop at the first combat decision. The
// carrier has its own clock and can finish ascending before touchdown.
[XSharp.Serialization.Serializable]
internal sealed class RoadAttackerArrival(Vector origin)
{
    internal Vector Position = origin;
    internal int Phase, Step, Image, ImageTime;
    internal short Upward;
    internal bool Landed, Aborted;
    internal bool Ready => Phase == 4;
    private int timer, pose, remaining;
    private byte airborne = 255;

    // $86:CF40 and $86:CFF3. The last two clamp poses are shorter.
    private static ReadOnlySpan<sbyte> ReleaseOffsets => [4, 4, 5, 3, -1, 1, -1];
    private static ReadOnlySpan<byte> LandingImages => [16, 0, 13, 14, 15, 14, 13];

    internal void Advance(Func<X1TerrainSample, byte> sample)
    {
        if (Ready || Aborted)
            return;
        switch (Phase)
        {
            case 0: // $83:D064
                if (Step == 0)
                {
                    Step = 1;
                    ImageTime = 8;
                    Upward = -128;
                    timer = 84;
                }
                Position += (0, FixedSingle.HALF);
                if (--timer == 0)
                {
                    Phase = 2;
                    Step = 0;
                }
                break;
            case 2: // $83:D090 reads the clamp's previous image timer.
                if (Step == 0)
                {
                    Step = 1;
                    timer = 4;
                }
                if (--timer != 0)
                    break;
                Position += (0, ReleaseOffsets[pose++]);
                timer = pose < 5 ? 4 : 2;
                if (pose == ReleaseOffsets.Length)
                {
                    Phase = 0x24;
                    Step = 0;
                }
                break;
            case 0x24:
                AdvanceLanding(sample);
                break;
        }
    }

    private void AdvanceLanding(Func<X1TerrainSample, byte> sample)
    {
        switch (Step)
        {
            case 0: // $83:D64A falls through to the jump on entry.
                Step = 2;
                Upward = 0x500;
                Image = 12;
                goto case 2;
            case 2:
                if (Landed)
                {
                    Step = 4;
                    Image = LandingImages[0];
                    ImageTime = 2;
                    pose = 0;
                    break;
                }
                Upward -= 64;
                var moved = Position - new Vector(0, FixedSingle.FromSubpixels(Upward));
                var result = X1EnemyTerrain.Resolve(moved, (ushort)Position.X.Floor(), (ushort)Position.Y.Floor(),
                    Upward, 64, airborne, false, new(0, 1, 15, 32, 10), sample);
                Position = result.Origin;
                airborne = result.Airborne;
                Landed = (result.Contact & 4) != 0;
                // $83:D68E clamps after integration, not before.
                if (Upward < -1408)
                    Upward = -1408;
                // A modified Intro without the road must not retain the input lock.
                Aborted = !Landed && Position.Y >= 768;
                break;
            case 4:
                // $83:D6A0 consumes the animation end flag on the next tick.
                if (pose == LandingImages.Length)
                {
                    Step = 6;
                    remaining = 176;
                    ImageTime--;
                    break;
                }
                if (--ImageTime == 0)
                {
                    if (++pose < LandingImages.Length)
                        Image = LandingImages[pose];
                    ImageTime = 2;
                }
                break;
            case 6:
                if (--remaining == 0)
                {
                    Step = 8;
                    remaining = 60;
                }
                break;
            case 8: // $83:D6C6 restores control once the transition finishes.
                if (--remaining == 0)
                {
                    Phase = 4;
                    Step = 0;
                }
                break;
        }
    }
}
