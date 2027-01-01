using System.Buffers.Binary;
using XSharp.Engine;

namespace XSharp.Tests;

public sealed partial class X3CameraSequenceTests
{
    private sealed partial class DrawLists
    {
        private int fixedEntries, alternate, fixedPending;
        internal (int, int, int) FixedImages => (fixedEntries, alternate, fixedPending);

        private readonly record struct Image(int X, int Y, byte Event, byte Attributes, byte Sheet, byte Frame, bool Pending);

        private void PublishImage(ActorInputs scene, int sample, ushort slot, Image image)
        {
            if (slot < 0x0B48)
            {
                fixedEntries++;
                if (image.Sheet == 0x33) alternate++;
                if (image.Pending) fixedPending++;
            }
            BinaryPrimitives.WriteUInt16LittleEndian(state.AsSpan(slot + 5), (ushort)image.X);
            BinaryPrimitives.WriteUInt16LittleEndian(state.AsSpan(slot + 8), (ushort)image.Y);
            state[slot + 10] = image.Event;
            state[slot + 17] = image.Attributes;
            state[slot + 22] = image.Sheet;
            state[slot + 23] = (byte)(image.Frame | (image.Pending ? 128 : 0));
            CheckAndPublish(state, scene, sample, slot + 5, 2);
            CheckAndPublish(state, scene, sample, slot + 8, 3);
            CheckAndPublish(state, scene, sample, slot + 17, 1);
            CheckAndPublish(state, scene, sample, slot + 22, 2);
        }

        private void ProjectPlayer(ActorInputs scene, int sample)
        {
            var player = game.Player;
            var armor = player.X3Followers;
            if (state[0x9E6] != 0)
            {
                // Follow the prepared pose. The selected arm sheet
                // distinguishes $00 and $33 on these two X assemblies.
                byte sheet = armor.Arms.BaseSheet switch
                {
                    0x5D => 0,
                    0x35 => 0x33,
                    _ => throw new InvalidDataException("Unknown X assembly.")
                };
                byte flags = (byte)(0x22 | (player.X3AttachmentFacing == Direction.RIGHT ? 64 : 0));
                PublishImage(scene, sample, 0x9D8, new(player.Origin.X.Floor(), player.Origin.Y.Floor(), 0, flags,
                    sheet, armor.TransferImage!.Value, armor.PlayerPending!.Value));
            }
            foreach (var part in armor.Active)
            {
                if (!part.Submitted) continue;
                var pose = part.Pose;
                PublishImage(scene, sample, part.Address, new(pose.X, pose.Y, part.Dispatch, pose.Attributes,
                    part.Sheet, pose.Image!.Value, pose.Pending!.Value));
            }
        }
    }
}
