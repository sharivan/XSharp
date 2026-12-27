using XSharp.Serialization;

namespace XSharp.Enemies.X2;

public sealed partial class X2ActorDispatcher
{
    // $04:DD8C initializes the logical blocks once. Repeated $11 markers
    // and alternate placement records must not undo a break or landing.
    [NamedSnapshotOnly] private IceBlockMemory? ice;
    internal IceBlockMemory Ice => ice ??= new IceBlockMemory();
}

[XSharp.Serialization.Serializable]
internal sealed class IceBlockMemory
{
    internal byte[] Damage = new byte[18];
    internal ushort[] Heights = [1008, 1008, 1008, 1008, 1008, 1008, 1008, 1008, 1264, 1152,
        960, 1024, 1088, 1152, 1088, 1152, 1088, 1152];

    private uint imported;
    internal bool HasImported(ushort selector) => (imported & (1u << selector)) != 0;

    // The 8 KiB replay seed only covers low WRAM. Match the occupied
    // header word, ID and selector at $03:CD41. Later bank $7F changes
    // come solely from the running controllers.
    internal static IceBlockMemory Import(ReadOnlySpan<byte> lowWram)
    {
        var memory = new IceBlockMemory();
        for (int slot = 0x0D18; slot < 0x10D8; slot += 64)
        {
            int selector = lowWram[slot + 11];
            if ((lowWram[slot] | lowWram[slot + 1]) != 0 &&
                lowWram[slot + 10] == 0x40 && selector < memory.Damage.Length)
                memory.imported |= 1u << selector;
        }
        return memory;
    }
}
