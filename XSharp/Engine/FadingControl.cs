using System;
using XSharp.Graphics;
using XSharp.Math.Geometry;
using XSharp.Serialization;

namespace XSharp.Engine;

[Flags]
public enum FadingFlags
{
    NONE = 0,
    ALPHA = 1,
    RED = 2,
    GREEN = 4,
    BLUE = 8,
    RGB_MINIMUM = 16,
    RGB_SUBTRACT = 32,
    RGB_ADD_SUBTRACT = 64,

    ALL = ALPHA | RED | GREEN | BLUE,
    COLORS = RED | GREEN | BLUE
}

public class FadingControl : ISerializable
{
    public static Color Apply(Color color, FadingControl fading)
    {
        if (fading == null || fading.FadingLevel == Vector4.Zero)
            return color;
        var levels = fading.FadingLevel;
        if ((fading.Flags & FadingFlags.RGB_MINIMUM) != 0)
        {
            byte minimum = (byte)(levels.X * 255f + 0.5f);
            return new Color(System.Math.Max(color.R, minimum), System.Math.Max(color.G, minimum),
                System.Math.Max(color.B, minimum), color.A);
        }
        if ((fading.Flags & FadingFlags.RGB_SUBTRACT) != 0)
        {
            int amount = (int)(levels.X * 255f + 0.5f);
            return new Color(System.Math.Max(0, color.R - amount), System.Math.Max(0, color.G - amount),
                System.Math.Max(0, color.B - amount), color.A);
        }
        var target = fading.FadingColor;
        if ((fading.Flags & FadingFlags.RGB_ADD_SUBTRACT) != 0)
        {
            static int Channel(int source, float add, int subtract) =>
                System.Math.Max(0, System.Math.Min(248, source + (int)(add * 255f + 0.5f)) - subtract);
            return new Color(Channel(color.R, levels.X, target.R), Channel(color.G, levels.Y, target.G),
                Channel(color.B, levels.Z, target.B), color.A);
        }
        return new Color(Blend(color.R, target.R, levels.X), Blend(color.G, target.G, levels.Y),
            Blend(color.B, target.B, levels.Z), Blend(color.A, target.A, levels.W));
    }

    private static byte Blend(byte source, byte target, float level)
    {
        return (byte) System.Math.Clamp(
            (int) System.Math.Round(source + (target - source) * System.Math.Clamp(level, 0, 1)), 0, 255);
    }

    public bool Fading
    {
        get;
        private set;
    }

    public FadingFlags Flags
    {
        get;
        set;
    } = FadingFlags.COLORS;

    public bool Paused
    {
        get;
        set;
    }

    public Vector4 FadingLevel
    {
        get;
        set;
    } = Vector4.Zero;

    /// <summary>Restore colors from white by lowering a shared minimum, preserving alpha.</summary>
    public void SetRgbMinimum(byte minimum)
    {
        float value = minimum / 255f;
        FadingColor = Color.White;
        FadingLevel = new Vector4(value, value, value, 0);
        Flags = minimum == 0 ? FadingFlags.COLORS : FadingFlags.COLORS | FadingFlags.RGB_MINIMUM;
    }

    public void SetRgbSubtraction(byte amount)
    {
        float value = amount / 255f;
        FadingLevel = new Vector4(value, value, value, 0);
        Flags = amount == 0 ? FadingFlags.COLORS : FadingFlags.COLORS | FadingFlags.RGB_SUBTRACT;
    }

    // Saturate the addition in five-bit space before subtracting. The cap
    // matters even when the two operations would otherwise cancel out.
    internal void SetRgbAddSubtract(byte red, byte green, byte blue, byte subtract)
    {
        if ((red | green | blue) == 0)
        {
            SetRgbSubtraction(subtract);
            return;
        }
        FadingLevel = new Vector4(red / 255f, green / 255f, blue / 255f, 0);
        FadingColor = new Color(subtract, subtract, subtract, (byte)255);
        Flags = FadingFlags.COLORS | FadingFlags.RGB_ADD_SUBTRACT;
    }

    // Reserve negative alpha in the shader constant and texture cache keys only.
    // The serialized level stays in [0,1] and Start/Reset restore normal blending.
    public Vector4 RenderLevel => (Flags & (FadingFlags.RGB_MINIMUM | FadingFlags.RGB_SUBTRACT | FadingFlags.RGB_ADD_SUBTRACT)) switch
    {
        FadingFlags.RGB_MINIMUM => new Vector4(FadingLevel.X, FadingLevel.Y, FadingLevel.Z, -1),
        FadingFlags.RGB_SUBTRACT => new Vector4(FadingLevel.X, FadingLevel.Y, FadingLevel.Z, -2),
        FadingFlags.RGB_ADD_SUBTRACT => new Vector4(FadingLevel.X, FadingLevel.Y, FadingLevel.Z, -3),
        _ => FadingLevel
    };

    public Color FadingColor
    {
        get;
        set;
    } = Color.Black;

    public FadingFlags FadeIn
    {
        get;
        set;
    } = FadingFlags.COLORS;

    public long FadingFrames
    {
        get;
        set;
    }

    public long FadingTick
    {
        get;
        set;
    }

    public Action OnFadingComplete
    {
        get;
        set;
    }

    internal void DoFrame()
    {
        OnFrame();
    }

    protected virtual void OnFrame()
    {
        if (Fading && !Paused)
        {
            FadingTick++;
            if (FadingTick > FadingFrames)
            {
                FadingLevel = new Vector4(
                        Flags.HasFlag(FadingFlags.RED) ? (FadeIn.HasFlag(FadingFlags.RED) ? 0 : 1) : FadingLevel.X,
                        Flags.HasFlag(FadingFlags.GREEN) ? (FadeIn.HasFlag(FadingFlags.GREEN) ? 0 : 1) : FadingLevel.Y,
                        Flags.HasFlag(FadingFlags.BLUE) ? (FadeIn.HasFlag(FadingFlags.BLUE) ? 0 : 1) : FadingLevel.Z,
                        Flags.HasFlag(FadingFlags.ALPHA) ? (FadeIn.HasFlag(FadingFlags.ALPHA) ? 0 : 1) : FadingLevel.W
                    );

                Fading = false;
                OnFadingComplete?.Invoke();
            }
            else
            {
                float level = (float) FadingTick / FadingFrames;
                FadingLevel = new Vector4(
                    Flags.HasFlag(FadingFlags.RED) ? (FadeIn.HasFlag(FadingFlags.RED) ? 1 - level : level) : FadingLevel.X,
                    Flags.HasFlag(FadingFlags.GREEN) ? (FadeIn.HasFlag(FadingFlags.GREEN) ? 1 - level : level) : FadingLevel.Y,
                    Flags.HasFlag(FadingFlags.BLUE) ? (FadeIn.HasFlag(FadingFlags.BLUE) ? 1 - level : level) : FadingLevel.Z,
                    Flags.HasFlag(FadingFlags.ALPHA) ? (FadeIn.HasFlag(FadingFlags.ALPHA) ? 1 - level : level) : FadingLevel.W
                    );
            }
        }
    }

    public void Reset()
    {
        Fading = false;
        Paused = false;
        FadingColor = Color.Transparent;
        FadingFrames = 0;
        FadingLevel = Vector4.Zero;
        Flags = FadingFlags.COLORS;
        FadeIn = FadingFlags.COLORS;
        FadingTick = 0;
        OnFadingComplete = null;
    }

    public void Start(Color color, int frames, FadingFlags flags = FadingFlags.COLORS, FadingFlags fadeIn = FadingFlags.NONE, Action onFadingComplete = null)
    {
        Fading = true;
        Paused = false;
        FadingColor = new Color(
                    flags.HasFlag(FadingFlags.RED) ? color.R : FadingColor.R,
                    flags.HasFlag(FadingFlags.GREEN) ? color.G : FadingColor.G,
                    flags.HasFlag(FadingFlags.BLUE) ? color.B : FadingColor.B,
                    flags.HasFlag(FadingFlags.ALPHA) ? color.A : FadingColor.A
                    );
        FadingFrames = frames;
        FadingLevel = new Vector4(
                    flags.HasFlag(FadingFlags.RED) ? (fadeIn.HasFlag(FadingFlags.RED) ? 1 : 0) : FadingLevel.X,
                    flags.HasFlag(FadingFlags.GREEN) ? (fadeIn.HasFlag(FadingFlags.GREEN) ? 1 : 0) : FadingLevel.Y,
                    flags.HasFlag(FadingFlags.BLUE) ? (fadeIn.HasFlag(FadingFlags.BLUE) ? 1 : 0) : FadingLevel.Z,
                    flags.HasFlag(FadingFlags.ALPHA) ? (fadeIn.HasFlag(FadingFlags.ALPHA) ? 1 : 0) : FadingLevel.W
                    );
        Flags = flags;
        FadeIn = fadeIn;
        FadingTick = 0;
        OnFadingComplete = onFadingComplete;
    }

    public void Start(Color color, int frames, Action onFadingComplete = null)
    {
        Start(color, frames, FadingFlags.COLORS, FadingFlags.NONE, onFadingComplete);
    }

    public void SeekToStart()
    {
        SeekToPosition(Vector4.Zero);
    }

    public void SeekToEnd()
    {
        SeekToPosition(Vector4.One);
    }

    public void SeekToPosition(Vector4 position)
    {
        if (Fading)
        {
            Fading = false;
            FadingLevel = new Vector4(
                    Flags.HasFlag(FadingFlags.RED) ? (FadeIn.HasFlag(FadingFlags.RED) ? 1 - position.X : position.X) : FadingLevel.X,
                    Flags.HasFlag(FadingFlags.GREEN) ? (FadeIn.HasFlag(FadingFlags.GREEN) ? 1 - position.Y : position.Y) : FadingLevel.Y,
                    Flags.HasFlag(FadingFlags.BLUE) ? (FadeIn.HasFlag(FadingFlags.BLUE) ? 1 - position.Z : position.Z) : FadingLevel.Z,
                    Flags.HasFlag(FadingFlags.ALPHA) ? (FadeIn.HasFlag(FadingFlags.ALPHA) ? 1 - position.W : position.W) : FadingLevel.W
                    );
            OnFadingComplete?.Invoke();
        }
    }

    public void Deserialize(ISerializer serializer)
    {
        Fading = serializer.ReadBool();
        Flags = serializer.ReadEnum<FadingFlags>();
        Paused = serializer.ReadBool();
        float x = serializer.ReadFloat();
        float y = serializer.ReadFloat();
        float z = serializer.ReadFloat();
        float w = serializer.ReadFloat();
        FadingLevel = new Vector4(x, y, z, w);
        FadingColor = Color.FromRgba(serializer.ReadInt());
        FadeIn = serializer.ReadEnum<FadingFlags>();
        FadingFrames = serializer.ReadLong();
        FadingTick = serializer.ReadLong();
        serializer.DeserializeProperty(nameof(OnFadingComplete), typeof(FadingControl), this);
    }

    public void Serialize(ISerializer serializer)
    {
        serializer.WriteBool(Fading);
        serializer.WriteEnum(Flags);
        serializer.WriteBool(Paused);
        serializer.WriteFloat(FadingLevel.X);
        serializer.WriteFloat(FadingLevel.Y);
        serializer.WriteFloat(FadingLevel.Z);
        serializer.WriteFloat(FadingLevel.W);
        serializer.WriteInt(FadingColor.ToRgba());
        serializer.WriteEnum(FadeIn);
        serializer.WriteLong(FadingFrames);
        serializer.WriteLong(FadingTick);
        serializer.WriteDelegate(OnFadingComplete);
    }
}