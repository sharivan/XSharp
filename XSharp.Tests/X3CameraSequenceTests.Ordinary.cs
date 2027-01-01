using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Weapons;

namespace XSharp.Tests;

public sealed partial class X3CameraSequenceTests
{
    private sealed partial class DrawLists
    {
        private readonly Dictionary<NativeX3Buster, ushort> impactCells = new();

        private static byte OrbPalette(byte variant) => variant switch
        {
            1 => 0, 2 => 4, 3 => 6,
            _ => throw new InvalidDataException("Not an orbiting arm shot.")
        };

        private bool Pending(NativeX3Buster shot)
        {
            var state = shot.OriginalState;
            if (state.Id == 6) return true;
            // $01:9085 initializes and uploads the impact immediately.
            // Later visits clear the previous request at $04:BCB3 before
            // $04:B9AF can set a new one in the animation tail.
            if (state is not { Id: 3, Routine: 8, State: 2 })
            {
                impactCells.Remove(shot);
                return false;
            }
            bool advanced = impactCells.TryGetValue(shot, out ushort previous) && previous != state.AnimationScript;
            impactCells[shot] = state.AnimationScript;
            return advanced;
        }

        private Image ProjectActor(Entity actor)
        {
            int frame = (actor as Sprite)?.CurrentAnimation?.CurrentFrame ?? 0;
            int flips = (actor.Direction == Direction.RIGHT ? 64 : 0) |
                (actor is Sprite { UpsideDown: true } ? 128 : 0);
            Image Cell(byte id, int flags, int sheet, int cell, bool pending = true) =>
                new(actor.Origin.X.Floor(), actor.Origin.Y.Floor(), id, checked((byte)flags),
                    checked((byte)sheet), checked((byte)cell), pending);

            return actor switch
            {
                HeadGunner => Cell(0x18, 0x2B | flips, 0x2A, frame),
                Crablaster => Cell(0x11, 0x2D | flips, 0x20, frame),
                CrablasterShot shot => Cell(shot.NativeProjectileId, 0x2D | flips, 0x20, frame),
                CrablasterShellPiece => Cell(0x2B, 0x2D | flips, 0x20, frame),
                MetaCapsule => Cell(0x16, 0x2D | flips, 0x2B, frame),
                // $02:F710 clears the plane, preserving the body's flips.
                // This effect uses the unmirrored cell at its default facing.
                MetaCapsuleMount mount => Cell(0x16, 0x0D | (mount.UpsideDown ? 128 : 0) |
                    (mount.Direction != mount.DefaultDirection ? 64 : 0), 0x2B, frame),
                MetaCapsuleShot shot => Cell(shot.NativeProjectileId, 0x2D | flips, 0x2B, frame),
                MetaCapsuleFragment => Cell(0x2B, 0x2D | flips, 0x2B, frame),
                Caterkiller => Cell(0x0B, 0x2F | flips, 0x1F, frame),
                Caterkiller.TreadRecord tread => Cell(0x27, 0x2F | flips, 0x1F, tread.Image),
                CaterkillerShot shot => Cell(shot.NativeProjectileId, 0x2F | flips, 0x1F, frame),
                CaterkillerFragment => Cell(0x2B, 0x2F | flips, 0x1F, frame),

                ArmorCapsule => Cell(0x4D, 0x3F, 0x88, frame),
                X3ArmorCapsuleHologramEffect => Cell(0x5C, 0x21, 0x89, frame),
                VerticalLift => Cell(0x26, 0x29, 0x41, frame),
                X3GravityWellPlatform => Cell(0x37, 0x2B, 0x73, frame),
                HeartTank => Cell(0x0B, 0x2F, 0x38, frame / 11),
                BigAmmoRecover => Cell(1, 0x24, 7, (frame / 2) switch { 0 => 1, 2 => 3, _ => 2 }),

                ChargingEffect charge => Cell(1, 0x20 | charge.X3Particle.Flags | flips,
                    0x6E + charge.X3Particle.Stage, charge.NativeParticleImage),
                NativeX3Buster shot => Cell(shot.WeaponId, (shot.WeaponId == 6 ? 0x24 : 0x26) | flips,
                    shot.WeaponId switch { 1 => 14, 3 => 158, 6 => 8, _ => throw new InvalidDataException("Unknown shot.") },
                    shot.OriginalState.AnimationFrame, Pending(shot)),
                X3BusterTrailEffect => Cell(0x34, 0x26 | flips, 158, 12 + frame),
                X3ArmOrbWeapon orb => Cell(0x1D, 0x20 | OrbPalette(orb.Variant), orb.OriginalState.Sheet,
                    orb.OriginalState.AnimationFrame, orb.Variant != 1),
                X3ArmOrbTrail history => Cell(0x32, 0x20 | OrbPalette(history.Producer.Variant), 58, 8),

                X3GroundDashSpark spark => Cell(0x0B, 0x22 | flips, spark.Sheet, spark.Image),
                X3WallKickFlash => Cell(0x10, 0x24 | flips, 0x17, frame),
                X3WallSlideDust => Cell(0x10, 0x24 | flips, 0x17, X3ActorSubmissions.DustImage(frame)),
                X3DashDust => Cell(0x31, 0x24 | flips, 0x17, X3ActorSubmissions.DustImage(frame)),
                X3SmallExplosionEffect => Cell(2, 0x24, 8, X3ActorSubmissions.ExplosionImage(frame)),
                X3WeaponImpact => Cell(9, 0x24, 0x17, frame < 4 ? 0 : frame < 6 ? 1 : 2),
                _ => throw new InvalidDataException($"Unknown image for {actor.GetType()}.")
            };
        }
    }
}
