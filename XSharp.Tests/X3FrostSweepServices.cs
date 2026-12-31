using System.Buffers.Binary;
using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X3TaskClockCaptureTests
{
    private sealed partial class FrostActorWalk
    {
        public int VehicleVisits { get; private set; }
        public int AnchorVisits { get; private set; }
        public int PlayerPostVisits { get; private set; }
        public int PlayerPostClocks { get; private set; }

        // $00:DA3B precedes the pickup, $00:DD27 and $04:B58A follow
        // it. A recovery can begin or end between those two boundaries.
        private SweepInput ProjectServices(SweepInput sweep, CameraInput? camera, byte[] observed)
        {
            Assert.Null(game.Player.MountedVehicle);
            Assert.Equal((byte)0, initial[0xCC8]);
            Assert.Equal((byte)0, observed[0xCC8]);
            Assert.Equal((ushort)0, BinaryPrimitives.ReadUInt16LittleEndian(initial.AsSpan(0x1F42)));
            Assert.Equal((ushort)0, BinaryPrimitives.ReadUInt16LittleEndian(observed.AsSpan(0x1F42)));
            ServiceInput? services = null;
            if (!held || !game.Freezing)
            {
                Assert.NotNull(sweep.Services);
                services = new(sweep.Services.Other, held ? null : initial[0xCC8],
                    game.Freezing ? null : new ScrollAnchor(0));
                if (!held) ++VehicleVisits;
                if (!game.Freezing) ++AnchorVisits;
            }
            Assert.Equal(sweep.Services, services);

            PlayerPostInput? post = null;
            if (!game.Freezing)
            {
                Assert.NotNull(camera);
                Assert.NotNull(sweep.PlayerPost);
                Assert.NotNull(sweep.Terrain?.Contacts);
                var contacts = sweep.Terrain.Contacts;
                int index = Array.FindIndex(contacts, visit => visit.Page == 0x09D8);
                Assert.NotEmpty(contacts);
                Assert.Equal(contacts.Length - 1, index);
                post = new(index, sweep.PlayerPost.Other);
                ushort y = X3SweepServiceClock.FinishPlayer(0, contacts[index].Y,
                    BinaryPrimitives.ReadUInt16LittleEndian(camera.Planes.AsSpan(0x12)), out int clocks);
                Assert.Equal((ushort)game.Player.Origin.Y.Floor(), y);
                ++PlayerPostVisits;
                PlayerPostClocks += clocks;
            }
            Assert.Equal(sweep.PlayerPost, post);
            return sweep with { Services = services, PlayerPost = post };
        }
    }
}
