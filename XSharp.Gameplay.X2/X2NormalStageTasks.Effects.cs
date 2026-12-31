using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Gameplay.X2;

public readonly record struct X2NormalEffectState(byte Id, ushort X, int YRaw, byte Flags11,
    X2WallDustOriginalState Animation, bool Visible);

public sealed partial class X2NormalStageTasks
{
    [Serializable]
    internal sealed class DashEffect
    {
        public byte Id;
        [XSharp.Serialization.NamedSnapshotOnly] public bool AirDash;
        public ushort X;
        public int YRaw;
        public short VelocityY;
        public byte Flags11;
        public bool Visible;
        public bool Initial;
        public NativeAnimation Animation = new();

        public X2WallDustOriginalState State => new(Animation.Remaining, Animation.Flags,
            (byte) (Animation.Frame | 128), Animation.Address);
    }

    private DashEffect?[] effects = new DashEffect?[40];
    private byte[] fractionsY = new byte[40];

    public X2NormalEffectState? ReadEffect(int slot)
    {
        if ((uint) slot >= effects.Length)
            throw new ArgumentOutOfRangeException(nameof(slot));
        var effect = effects[slot];
        if (effect == null)
            return null;
        return new(effect.Id, effect.X, effect.YRaw, effect.Flags11, effect.State, effect.Visible);
    }

    private void ImportEffect(ReadOnlySpan<byte> memory, int address)
    {
        int slot = (address - 0x1818) / 32;
        bool dust = memory[address + 10] == 0x31;
        bool wall = memory[address + 10] == 0x10;
        bool rising = wall && memory[address + 2] == 0x10;
        byte sheet = dust || wall ? (byte) 0x17 : (byte) 0x60;
        if (!rising && (memory[address + 22] != sheet || memory[address + 18] != (dust ? 0 : 2) ||
            (dust && Word(memory, address + 30) != 16)))
            throw new NotSupportedException("Unexpected X2 small effect variant.");
        var effect = new DashEffect
        {
            Id = memory[address + 10],
            AirDash = memory[address + 10] == 0x0B && memory[address + 11] == 2,
            X = Word(memory, address + 5),
            YRaw = (Word(memory, address + 8) << 8) | fractionsY[slot],
            // Stationary wall effects ignore any stale velocity left in the slot.
            VelocityY = dust || rising ? unchecked((short) Word(memory, address + 28)) : (short) 0,
            Flags11 = memory[address + 17],
            Visible = memory[address + 14] != 0
        };
        if (rising)
        {
            X2RisingDust.Import(memory.Slice(address, 32), effect.Animation);
            effects[slot] = effect;
            return;
        }
        // $EACB zeroes the subtype on both wall effects. Recover it
        // from the live script and let Restore validate the entry.
        ushort script = Word(memory, address + 20);
        byte id = wall && script >= X2WaterVaporData.Get(6).Address ? (byte) 6 : memory[address + 11];
        effect.Animation.Restore(sheet, id, script, memory[address + 19]);
        if (effect.Animation.Flags != memory[address + 15] || effect.State.AnimationFrame != memory[address + 23])
            throw new InvalidDataException("Inconsistent X2 small animation.");
        effects[slot] = effect;
    }

    private void AllocateEffects(X2PlayerDispatchState before, X2PlayerDispatchWork work)
    {
        AllocateEffects(before, work, effects, fractionsY);
        occupied = work.SmallSlots;
    }

    internal static void AllocateEffects(X2PlayerDispatchState before, X2PlayerDispatchWork work,
        DashEffect?[] effects, ReadOnlySpan<byte> fractionsY)
    {
        // $C1F7 writes only the integer coordinates, leaving the fractions
        // of the previous slot occupant. $C232 defers the spark origin.
        if (work.DustSlot is int dust)
        {
            effects[dust] = new()
            {
                Id = 0x31, Initial = true, X = (ushort) (before.Motion.XRaw >> 8),
                YRaw = ((before.Motion.YRaw + (15 << 8)) & 0xFFFF00) | fractionsY[dust],
                Flags11 = (byte) ((before.Flags11 & 0x70) | 4), Animation = new(0x17, 0)
            };
        }
        if (work.SparkSlot is int spark)
        {
            effects[spark] = new()
            {
                AirDash = work.Player.Mode == 0x54,
                Id = 0x0B, Initial = true, YRaw = fractionsY[spark],
                Flags11 = (byte) ((work.Player.Flags11 & 0x70) | 2), Animation = new(0x60, 1)
            };
        }
        if (work.WallKick is X2WallKickFlash flash)
        {
            effects[flash.Slot] = new()
            {
                Id = 0x10, Initial = true, X = flash.X, YRaw = (flash.Y << 8) | fractionsY[flash.Slot],
                Flags11 = flash.Flags11, Animation = new(0x17, 6)
            };
        }
        if (work.WallDust is X2WallSlideParticle particle)
        {
            effects[particle.Slot] = new()
            {
                Id = 0x10, Initial = true, X = particle.X, YRaw = (particle.Y << 8) | fractionsY[particle.Slot],
                Flags11 = particle.Flags11, Animation = new(0x17, 0)
            };
        }
    }

    private int VisitEffects(Span<int> handlers, Span<X2Cx4SpriteRecord> priority, ref int count,
        out int sparkCount) =>
        VisitEffects(Gameplay, effects, fractionsY, ref occupied, handlers, priority, ref count, out sparkCount);

    internal static int VisitEffects(X2NormalGameplayClock gameplay, DashEffect?[] effects, Span<byte> fractionsY,
        ref ulong occupied, Span<int> handlers, Span<X2Cx4SpriteRecord> priority, ref int count, out int sparkCount)
    {
        int visited = 0;
        Span<X2Cx4SpriteRecord> sparks = stackalloc X2Cx4SpriteRecord[32];
        sparkCount = 0;
        for (int slot = 0; slot < effects.Length; slot++)
        {
            var task = effects[slot];
            if (task == null) continue;
            // $06:E7D9..E7DE selects animation one for both variants,
            // but $01:EB52 compares against a different action byte.
            bool dashing = gameplay.Player.Mode == (task.AirDash ? 0x54 : 0x14);
            bool dust = task.Id == 0x31;
            bool rising = task.Id == 0x10 && task.VelocityY == X2RisingDust.Velocity;
            bool firstList = dust || rising;
            bool full = firstList ? count == 32 : sparkCount == 32;
            bool retire;
            if (rising)
            {
                var visit = X2RisingDust.Visit(task.Animation, task.Initial, task.X, task.YRaw,
                    gameplay.CameraX, gameplay.CameraY, full);
                handlers[visited++] = visit.IntrinsicMasterCycles;
                task.YRaw = visit.YRaw;
                task.Visible = visit.Visible;
                retire = visit.Path == X2RisingDustPath.Retire;
            }
            else
            {
                // $01:EB25 copies X's integer position after terrain. The
                // ground and air variants then keep it ($01:EB40).
                if (task.Initial && task.Id == 0x0B)
                {
                    task.X = (ushort) (gameplay.Player.Motion.XRaw >> 8);
                    task.YRaw = (gameplay.Player.Motion.YRaw & 0xFFFF00) | (task.YRaw & 255);
                }
                var before = task.Initial ? default : task.State;
                retire = !task.Initial && (task.Animation.Marker || (task.Id == 0x0B && !dashing));
                if (!task.Initial && !retire)
                {
                    task.Animation.Advance();
                    if (dust)
                    {
                        task.VelocityY = unchecked((short) (task.VelocityY + 16));
                        task.YRaw = (task.YRaw - task.VelocityY) & 0xFFFFFF;
                    }
                }

                int dx = task.X - gameplay.CameraX, dy = (task.YRaw >> 8) - gameplay.CameraY;
                handlers[visited++] = dust ? X2SmallObjectWorkPlanner.DashDust(before, dx, dy, full)
                    : task.Id == 0x10 ? X2SmallObjectWorkPlanner.WallDust(before, dx, dy, full)
                    : X2SmallObjectWorkPlanner.DashSpark(before, dx, dy, dashing, full);
                task.Visible = !task.Initial && unchecked((ushort) (dx + 32)) < 320 && unchecked((ushort) (dy + 16)) < 256;
            }
            if (retire)
            {
                effects[slot] = null;
                fractionsY[slot] = (byte) (task.YRaw & 255);
                occupied &= ~(1UL << slot);
                continue;
            }

            task.Initial = false;
            if (!task.Visible || full) continue;
            var record = new X2Cx4SpriteRecord(task.Animation.Sheet, (byte) (task.Animation.Frame & 127),
                task.Flags11, (ushort) (task.YRaw >> 8)) { X = task.X }.InSmallSlot(slot);
            if (firstList)
                priority[count++] = record;
            else
                sparks[sparkCount++] = record;
        }
        // $D36D consumes list $E9 before $EA, including the earlier pickups.
        sparks[..sparkCount].CopyTo(priority[count..]);
        count += sparkCount;
        return visited;
    }
}
