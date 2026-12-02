using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Gameplay.X2;

public enum X2GraphicsYieldPoint : byte
{
    BeforeGroup, AfterBackReference, Completed
}

/// <summary>Work between native cooperative checkpoints; these counts are not CPU cycle estimates.</summary>
public readonly record struct X2GraphicsDecodeWork(int ControlBytes, int LiteralBytes, int BackReferences, int CopiedBytes);

/// <summary>
/// Device-independent X2 USA $00:B25E..B344 decompression task. A caller may suspend
/// at each exposed $00:8184 checkpoint, but cannot interrupt a literal group or copy.
/// Native CPU/DMA timing and the main scheduler are deliberately separate inputs.
/// </summary>
[Serializable]
public sealed class X2GraphicsDecodeTask
{
    private byte[] compressed;
    private byte[] output;
    private int control;
    private int tokensRemaining;
    public int ConsumedBytes
    {
        get; private set;
    }
    public int ProducedBytes { get; private set;
    }
    public int RemainingBytes => output.Length - ProducedBytes;
    public ReadOnlySpan<byte> Output => output.AsSpan(0, ProducedBytes);
    public X2GraphicsYieldPoint Boundary
    {
        get; private set;
    }
    public bool Completed => Boundary == X2GraphicsYieldPoint.Completed;

    public X2GraphicsDecodeTask(ReadOnlySpan<byte> bytes, int outputSize)
    {
        if (outputSize is <= 0 or > 0x20000)
            throw new ArgumentOutOfRangeException(nameof(outputSize));
        compressed = bytes.ToArray();
        output = new byte[outputSize];
        Boundary = X2GraphicsYieldPoint.BeforeGroup;
    }

    /// <summary>Resumes one checkpoint and stops at the next one, or at task completion.</summary>
    public X2GraphicsDecodeWork Resume()
    {
        if (Completed)
            throw new InvalidOperationException("The graphics task has already completed.");
        int controls = 0, literals = 0, copies = 0, copied = 0;
        if (Boundary == X2GraphicsYieldPoint.AfterBackReference)
        {
            // B30B yields before DEC FE. An eighth-token copy is followed by a
            // separate B290 group checkpoint, even though it produces no bytes.
            if (--tokensRemaining == 0)
            {
                Boundary = X2GraphicsYieldPoint.BeforeGroup;
                return new(0, 0, 0, 0);
            }
        }
        else
        {
            control = Next();
            tokensRemaining = 8;
            controls++;
        }
        while (true)
        {
            bool backReference = (control & 128) != 0;
            control = (control << 1) & 255;
            if (backReference)
            {
                int first = Next(), length = first >> 2, distance = ((first & 3) << 8) | Next();
                if (length == 0 || distance == 0 || distance > ProducedBytes || length > RemainingBytes)
                    throw new InvalidDataException("Invalid graphics back-reference.");
                for (int index = 0; index < length; index++)
                {
                    output[ProducedBytes] = output[ProducedBytes - distance];
                    ProducedBytes++;
                }
                copies++;
                copied += length;
                // B301 branches straight to completion after the final copy.
                // There is no final checkpoint that could preserve a pending NMI.
                Boundary = RemainingBytes == 0 ? X2GraphicsYieldPoint.Completed : X2GraphicsYieldPoint.AfterBackReference;
                break;
            }
            byte literal = Next();
            output[ProducedBytes++] = literal;
            literals++;
            if (RemainingBytes == 0)
            {
                Boundary = X2GraphicsYieldPoint.Completed;
                break;
            }
            if (--tokensRemaining == 0)
            {
                Boundary = X2GraphicsYieldPoint.BeforeGroup;
                break;
            }
        }
        return new(controls, literals, copies, copied);
    }

    private byte Next()
    {
        if (ConsumedBytes >= compressed.Length)
            throw new InvalidDataException("Truncated graphics stream.");
        return compressed[ConsumedBytes++];
    }
}
