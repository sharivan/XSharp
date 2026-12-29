using System.Security.Cryptography;
using XSharp.Enemies.X3;
using XSharp.Engine.Entities.Weapons;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class RexControlTests
{
    [ProgramFact]
    public void ProjectileMotionMatchesBothOriginalFlightPaths()
    {
        var read = Program();
        foreach (bool steering in new[] { false, true })
        {
            var shot = new RexShotControl();
            shot.Start((2848, 672), default, steering, read);
            using var output = new MemoryStream();
            using var writer = new BinaryWriter(output);
            int visits = steering ? 244 : 27;
            for (int tick = 0; tick < visits; tick++)
            {
                if (tick != 0) shot.Move((2576, 671), tick, read);
                Assert.Equal(steering && tick > 0 && tick % 8 == 0, shot.RequestTrail);
                if (steering && tick == 8) Assert.Equal(new Vector(-13, 13), shot.TrailOffset);
                bool visible = X3WeaponArea.Contains(shot.Origin, (2656, 512), 256, 224);
                writer.Write((byte)(!visible && shot.CullOutside ? 4 : 2));
                writer.Write((byte)(shot.Origin.X.RawValue >> 8));
                writer.Write((ushort)shot.Origin.X.Floor());
                writer.Write((byte)(shot.Origin.Y.RawValue >> 8));
                writer.Write((ushort)shot.Origin.Y.Floor());
                writer.Write((byte)shot.Flags);
                writer.Write((byte)shot.Remaining);
                writer.Write((byte)(shot.Image | 128));
                writer.Write((short)(shot.Velocity.X.RawValue >> 8));
                writer.Write((short)-(shot.Velocity.Y.RawValue >> 8));
                writer.Write((byte)shot.Delay);
                writer.Write((byte)shot.Decisions);
                writer.Write((byte)shot.Angle);
            }
            string expected = steering ?
                "297D82FA294C85CC847D8D75732B9FC85BD7E61580EC8F0A0675F90730CDEA4C" :
                "0A5ADD39C74B0EFE9F102812547980288247630F796D438F41989C12F8C77C54";
            Assert.Equal(expected, Convert.ToHexString(SHA256.HashData(output.ToArray())));
            Assert.Equal(!steering, shot.CullOutside);
            if (!steering) continue;

            // Keep the owner alive but put X in the opposite octant
            // to force decisions past the transition to normal culling.
            while (shot.Decisions > 0)
                shot.Move(shot.Origin - shot.Velocity * 32, 1, read);
            Assert.False(shot.CullOutside);
            Vector point = shot.Origin;
            Vector step = shot.Velocity;
            shot.Move(point + step, 2, read);
            Assert.True(shot.CullOutside);
            Assert.Equal(point + step, shot.Origin);
            Assert.Equal(step, shot.Velocity);
        }
    }
}
