using XSharp.Enemies.Common.Native;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Players;

public enum GravityWellReaction : byte
{
    None, Pull, Shake, Lift = 4
}

/// <summary>X3 USA $02:DB3F. A hostile actor keeps running until its delay expires.</summary>
[Serializable]
internal sealed class X3GravityReaction
{
    private GravityWellReaction reaction;
    private byte phase;
    internal int Remaining { get; private set; }
    internal bool Rising => reaction == GravityWellReaction.Lift && phase == 2;
    internal enum Result { Normal, Controlled, Release, Destroy }

    internal void Begin(GravityWellReaction response, int delay)
    {
        reaction = response;
        Remaining = delay;
        phase = 0;
    }

    internal Result Step(ref Vector position, ref Vector velocity, Vector field, bool active, int clock)
    {
        if (phase == 0)
        {
            if (--Remaining > 0) return Result.Normal;
            phase = 1;
            Remaining = 30;
            if (reaction == GravityWellReaction.Lift) velocity = Vector.NULL_VECTOR;
            return Result.Controlled;
        }

        if (phase == 1 && !active) return Result.Release;
        if (Rising)
        {
            velocity += (0, -0.25);
            position += velocity;
            return Result.Controlled;
        }
        bool slowPull = phase == 1; // $DBB2 still runs on the transition tick.
        if (--Remaining == 0)
        {
            if (phase == 2) return Result.Destroy;
            phase = 2;
            Remaining = 30;
        }

        if (reaction == GravityWellReaction.Pull)
        {
            int i = 2 * NativeAim32.Select(unchecked((ushort)position.X.Floor()), unchecked((ushort)position.Y.Floor()),
                unchecked((ushort)field.X.Floor()), unchecked((ushort)field.Y.Floor()),
                static index => X3GravityWellData.Octants[index]);
            // $02:DBB2 and $02:DBD9 use direct displacement, leaving VX/VY alone.
            int Speed(int index) => slowPull ? X3GravityWellData.Pull[index] >> 2 :
                Remaining >= 22 ? X3GravityWellData.Pull[index] :
                X3GravityWellData.Speeds[index] * (Remaining >= 14 ? 1 : 2);
            position += new Vector(FixedSingle.FromSubpixels(Speed(i)), FixedSingle.FromSubpixels(-Speed(i + 1)));
        }
        else
        {
            // $02:DCCE. Lift still shakes on the tick that switches to rise.
            position += (X3GravityWellData.Shake[clock & 3], 0);
        }
        return Result.Controlled;
    }
}
