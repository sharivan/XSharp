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
    private int timingSize, tokenIndex;
    public int ConsumedBytes
    {
        get; private set;
    }
    public int ProducedBytes { get; private set;
    }
    public int RemainingBytes => (timingSize == 0 ? output.Length : timingSize) - ProducedBytes;
    public ReadOnlySpan<byte> Output => timingSize == 0 ? output.AsSpan(0, ProducedBytes) : default;
    public X2GraphicsYieldPoint Boundary
    {
        get; private set;
    }
    public bool Completed => Boundary == X2GraphicsYieldPoint.Completed;

    public X2GraphicsDecodeTask(ReadOnlySpan<byte> bytes, int outputSize) : this(bytes, outputSize, false) { }

    // Timing-only jobs carry one length per token. Zero denotes a
    // literal. No literal values, distances or pixel output exist.
    internal X2GraphicsDecodeTask(ReadOnlySpan<byte> bytes, int outputSize, bool lengthsOnly)
    {
        if (outputSize is <= 0 or > 0x20000)
            throw new ArgumentOutOfRangeException(nameof(outputSize));
        if (lengthsOnly)
        {
            if (bytes.IsEmpty || bytes[0] != 0 || bytes.Length > outputSize)
                throw new InvalidDataException("Invalid X2 token list.");
            foreach (byte length in bytes)
            {
                if (length > 63)
                    throw new InvalidDataException("An X2 copy length exceeds six bits.");
                timingSize += length == 0 ? 1 : length;
            }
            if (timingSize != outputSize)
                throw new InvalidDataException("X2 token lengths do not cover the requested output.");
        }
        compressed = bytes.ToArray();
        output = lengthsOnly ? [] : new byte[outputSize];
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
            if (timingSize == 0) control = Next();
            else ++ConsumedBytes;
            tokensRemaining = 8;
            controls++;
        }
        while (true)
        {
            int length = Token();
            if (length != 0)
            {
                copies++;
                copied += length;
                // B301 branches straight to completion after the final copy.
                // There is no final checkpoint that could preserve a pending NMI.
                Boundary = RemainingBytes == 0 ? X2GraphicsYieldPoint.Completed : X2GraphicsYieldPoint.AfterBackReference;
                break;
            }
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

    // Return the copy length, or zero after consuming a literal.
    private int Token()
    {
        if (timingSize != 0)
        {
            int count = compressed[tokenIndex++];
            ConsumedBytes += count == 0 ? 1 : 2;
            ProducedBytes += count == 0 ? 1 : count;
            return count;
        }
        bool backReference = (control & 128) != 0;
        control = (control << 1) & 255;
        if (!backReference)
        {
            byte literal = Next();
            output[ProducedBytes++] = literal;
            return 0;
        }
        int first = Next(), length = first >> 2, distance = ((first & 3) << 8) | Next();
        if (length == 0 || distance == 0 || distance > ProducedBytes || length > RemainingBytes)
            throw new InvalidDataException("Invalid graphics back-reference.");
        for (int index = 0; index < length; index++)
        {
            output[ProducedBytes] = output[ProducedBytes - distance];
            ProducedBytes++;
        }
        return length;
    }

    private byte Next()
    {
        if (ConsumedBytes >= compressed.Length)
            throw new InvalidDataException("Truncated graphics stream.");
        return compressed[ConsumedBytes++];
    }
}
