using System.Buffers.Binary;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Parity;
using XSharp.Engine.Players;

namespace XSharp.Tests;

public sealed partial class X3CameraSequenceTests
{
    private sealed partial class DrawLists
    {
        private X3ObjectUploadQueue uploads = new();
        private readonly Dictionary<NativeX3Buster, (X3BusterState State, bool Pending)> priorShots = new();
        private readonly HashSet<X3ArmOrbWeapon> uploadedOrbs = new();
        private ushort poseTable = BinaryPrimitives.ReadUInt16LittleEndian(initial.Span[0xA09..]);
        private byte pose = initial.Span[0xA7C];
        private ReadOnlySpan<byte> UploadBank => cartridge.AsSpan(5 * 0x8000, 0x8000);
        private int playerPackets, weaponPackets, fontPackets, uploadBytes;
        internal (int, int, int, int) Uploads => (playerPackets, weaponPackets, fontPackets, uploadBytes);

        private void StartUploads()
        {
            uploads = new();
            var armor = game.Player.X3Followers;
            ushort table = armor.Arms.BaseSheet switch
            {
                0x5D => 0xCE45,
                0x35 => 0xD334,
                _ => throw new InvalidDataException("Unknown X transfer family.")
            };
            byte next = armor.TransferImage!.Value;
            if (new X3PlayerPoseGate((byte)table, (byte)poseTable, next, pose).Requested)
            {
                uploads.AppendPose(UploadBank, table, next);
                playerPackets += uploads.Sizes.Count;
            }
            pose = next;
            poseTable = table;

            // The transfer gate precedes the visibility check. A departing
            // projectile can still upload its next animation cell.
            var slots = game.Entities.OfType<SnesObjectPoolController>().SingleOrDefault(
                p => p.StartAddress == 0x10D8 && p.BelongsToGame(OriginalGame.X3));
            if (slots == null) return;
            for (ushort slot = 0x10D8; slot < 0x1318; slot += 64)
            {
                if (!slots.Pool.TryGetOwner(slot, out int owner)) continue;
                int before = uploads.Sizes.Count;
                switch (game.Entities[owner])
                {
                    case X3ArmOrbWeapon { Variant: 1 } orb when uploadedOrbs.Add(orb):
                        // $01:C2ED uploads once for all three readers.
                        uploads.AppendPose(UploadBank, 0xDCF0, orb.OriginalState.AnimationFrame);
                        break;
                    case NativeX3Buster { WeaponId: 1 or 3, OriginalState.AnimationScript: not 0 } shot:
                        UploadShot(shot);
                        break;
                }
                weaponPackets += uploads.Sizes.Count - before;
            }
        }

        private void UploadShot(NativeX3Buster shot)
        {
            var current = shot.OriginalState;
            bool first = !priorShots.TryGetValue(shot, out var prior);
            bool advanced = first || prior.State.AnimationScript != current.AnimationScript;
            // $01:9085 uploads the first impact immediately. On subsequent
            // visits $04:BCB3 clears the previous request before $04:B9AF
            // can set a new one in the animation tail.
            bool pending = !first && advanced && current is { Id: 3, Routine: 8, State: 2 } &&
                prior.State is { Routine: 8, State: 2 };
            priorShots[shot] = (current, pending);
            if (current.Id == 1)
            {
                // $01:8979 binds the initial cell again on entry to motion.
                if (advanced || prior.State.Substate != current.Substate)
                    uploads.AppendPose(UploadBank, 0xDC19, current.AnimationFrame);
            }
            else if (!pending && (advanced || prior.Pending))
                uploads.AppendPose(UploadBank, 0xDC75, current.AnimationFrame);
        }

        internal void PublishUploads(ActorInputs scene, int sample, bool font)
        {
            if (font)
            {
                int before = uploads.Sizes.Count;
                uploads.AppendRequest(cartridge.AsSpan(6 * 0x8000, 0x8000), 0x0E);
                fontPackets += uploads.Sizes.Count - before;
            }
            uploadBytes += uploads.Sizes.Sum(size => size);
            BinaryPrimitives.WriteUInt16LittleEndian(state.AsSpan(0xA09), poseTable);
            state[0xA7C] = pose;
            CheckAndPublish(state, scene, sample, 0xA09, 2);
            CheckAndPublish(state, scene, sample, 0xA7C, 1);
            uploads.WriteLengths(state);
            CheckAndPublish(state, scene, sample, 0xA4, 1);
            for (int i = 0; i < uploads.Cursor; i += 8)
                CheckAndPublish(state, scene, sample, 0x503 + i, 2);
        }
    }
}
