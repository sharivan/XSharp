using System;
using System.Collections.Generic;
using XSharp.Engine.Entities;

namespace XSharp.Engine.Demos;

internal static partial class MovieSceneActors
{
    // A fixed armor slot is a component of this specific player generation.
    // Keep it separate from the entity registry, just as it is in the engine.
    internal static Dictionary<string, object> X3Armor(Player player, string ownerKey)
    {
        var result = new Dictionary<string, object>(StringComparer.Ordinal);
        if (player.X3Followers == null || !player.Alive || player.MarkedToRemove)
            return result;
        foreach (var part in player.X3Followers.Active)
        {
            var pose = part.Pose;
            string key = FormattableString.Invariant($"{ownerKey}/armor/{part.Ordinal}");
            result.Add(key, new
            {
                type = part.GetType().FullName,
                slot = part.Address,
                position = new[] { part.X, part.Y },
                // Submission is not proof of on-screen pixels.
                visible = (bool?)null,
                state = new { parent = player.Index, alive = part.Active, spawning = false },
                nativeActor = new
                {
                    part = part.Part.ToString(), part.Dispatch, part.Ordinal, part.Activation, part.Initialization,
                    part.BaseSheet, part.Sheet, part.Scratch18, part.Submitted,
                    pose.DrawGate, pose.Attributes, pose.Image, pose.Pending, pose.Field19
                }
            });
        }
        return result;
    }
}
