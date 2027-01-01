using System;
using XSharp.Engine.Content;
using XSharp.Gameplay.X2;

namespace XSharp.Engine.Entities;

public partial class Player
{
    internal readonly record struct X2ScriptCell(ushort Address, byte Flags, byte Image);

    // Resolve the active presentation owner's cell in the $2F:A222
    // directory. A repeated tile and duration alone do not identify it.
    // Neither the animation clock nor the graphics cache advances here.
    internal X2ScriptCell? X2BodyScript
    {
        get
        {
            if (!UsesX2ArmorFollowers || !Alive || MarkedToRemove || !Engine.Demo.PlayerDispatched ||
                X2ScenePresentation.HasValue || X2CapturePresentation.HasValue || NativeRecoilPresentation.HasValue)
                return null;
            if (TryGetNativeArmorPose(out var armor, out var ticks))
            {
                if (armor.Game != OriginalGame.X2) return null;
                if (NativeArmFiringState is { Active: true, Script: > 0 } arm)
                    return X2Cursor(arm.Script);
                // The outgoing marker is held for one fall request after
                // the two airborne arm controllers have released the pose.
                if (PreservingNativeArmFall && ticks == 255)
                    return armor.Image switch { 94 => X2Cell(0x3C, 5), 98 => X2Cell(0x42, 6), _ => null };
                return null;
            }
            if (HorizontalDashPresentation.HasValue)
            {
                // $9CBA and $9D59 keep the gun phase even when two
                // consecutive entries share image 55 or 58.
                byte? pose = horizontalDashRequestPose ?? ReadHorizontalDashPose();
                return pose switch
                {
                    38 or 40 or 42 or 44 => X2Cell(Shooting ? 0x13 : 0x5C, (pose.Value - 38) / 2),
                    46 when x2PostDashAge is <= 7 => X2Cell(Shooting ? 0x17 : 0x60, x2PostDashAge < 2 ? 0 : 1),
                    _ => null
                };
            }
            if (X2LandingPresentation is { } landing)
                return landing.Sequence switch
                {
                    "Spawn" => X2Cell(0x6F, 0),
                    "SpawnEnd" => X2Cell(0x70, landing.Index <= 2 ? 0 : landing.Index - 2),
                    "Landing" or "ShootLanding" => X2Cell(Shooting ? 7 : 0x50, landing.Index == 0 ? 0 : 1),
                    _ => null
                };
            if (X2LadderRequestPresentation.HasValue) return null;
            if (X2GroundRequestPresentation is { } ground)
                return X2GroundCell(ground);
            if (MovementRequestPresentation is { } request)
                return request.Sequence == "SpawnEnd" ? X2Cell(0x70, 6) : X2AirCell(request.Sequence, request.Index);
            if (WallSlidePresentation is { } wall)
                return X2AirCell(wall.Sequence, wall.Index);
            if (X2StandingBusterPresentation is { } shot)
                return X2Cursor(shot.Cursor);
            if (AirPresentation is { } air)
                return X2AirCell(air.Sequence, air.Index);
            if (WalkingPresentationTicks.HasValue)
                return X2Cell(Shooting ? 9 : 0x52, x1WalkGunFrame);
            if (X2PreWalkTicks.HasValue)
                return X2Cell(0x66, 0);
            return Standing && CurrentAnimation != null && IdleRequestCell(false) is { } idle
                ? X2GroundCell(idle) : null;
        }
    }

    private X2ScriptCell? X2AirCell(string sequence, int index)
    {
        // The last rise cell and first fall cell use the same atlas frame.
        // A pending slide or kick can still hold the outgoing fall cell.
        bool fall = Falling && x1FallGunAge > 0 || WallSliding || WallJumpAge == 1;
        bool shot = sequence.StartsWith("Shoot", StringComparison.Ordinal);
        return sequence switch
        {
            "Jumping" or "ShootJumping" => X2Cell(shot ? 1 : 0x4A, index == 0 ? 0 : 1),
            "GoingUp" or "ShootGoingUp" when fall => X2Cell(shot ? 4 : 0x4D, 0),
            "GoingUp" or "ShootGoingUp" => X2Cell(shot ? 1 : 0x4A, 2),
            "Falling" or "ShootFalling" => X2Cell(shot ? 4 : 0x4D, index == 0 ? 1 : 2),
            "WallJumping" or "ShootWallJumping" => X2Cell(shot ? 0x1B : 0x64, index == 0 ? 0 : 1),
            "WallSliding" or "ShootWallSliding" => X2Cell(shot ? 0x18 : 0x61, index switch { 0 => 0, 5 => 1, 11 => 2, _ => -1 }),
            _ => null
        };
    }

    private static X2ScriptCell? X2GroundCell(X1AirPose pose)
    {
        if (pose.Sequence == "Stand")
        {
            int age = pose.Index;
            var cells = X2PlayerAnimationData.Get(0x49).Entries;
            for (int i = 0; i < cells.Length; i++)
            {
                if (age < cells[i].Duration) return X2Cell(0x49, i);
                age -= cells[i].Duration;
            }
            return null;
        }
        return pose.Sequence switch
        {
            "Walking" or "ShootWalking" => X2Cell(pose.Sequence == "Walking" ? 0x52 : 9,
                WalkAtlasFrames.IndexOf((byte)pose.Index)),
            "Shooting" => X2Cell(0, pose.Index < 4 ? 0 : 1),
            "PreWalking" => X2Cell(0x66, 0),
            _ => null
        };
    }

    private static X2ScriptCell? X2Cursor(ushort address)
    {
        byte id = X2PlayerAnimationData.Find(address);
        return X2Cell(id, (address - X2PlayerAnimationData.Get(id).Address) / 3);
    }

    private static X2ScriptCell? X2Cell(int id, int entry)
    {
        var row = X2PlayerAnimationData.Get((byte)id);
        if ((uint)entry >= row.Entries.Length) return null;
        var cell = row.Entries[entry];
        return new((ushort)(row.Address + 3 * entry), cell.Flags, cell.Frame);
    }
}
