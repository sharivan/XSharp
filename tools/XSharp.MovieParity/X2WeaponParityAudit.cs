using System.Buffers.Binary;
using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Gameplay.X2;

/// <summary>Read-only native player-weapon comparisons. Unwritten stale initialization fields are excluded.</summary>
internal sealed class X2WeaponParityAudit
{
    public int? FirstDifference { get; private set; }
    public int ComparedWeapons { get; private set; }
    public int ExactWeapons { get; private set; }
    public List<object> FirstDifferences { get; } = [];
    public string Scope => "Native buster slot identity, lifetime, positions, active velocity, routine, phase, gun pose and active animation. Stale full-charge animation/velocity before initialization are excluded.";

    internal void Observe(int frame, ReadOnlySpan<byte> memory, BaseEngine engine, MovieLayerAudit layers)
    {
        var active = engine.Entities.OfType<NativeBuster>().Where(weapon => weapon.Alive && !weapon.MarkedToRemove || weapon.Spawning)
            .ToDictionary(weapon => (int)weapon.NativeSlotAddress);
        for (int address = 0x10D8; address < 0x1318; address += 64)
        {
            var slot = memory.Slice(address,64);
            bool known = slot[0] != 0 && slot[10] is 0 or 1 or 3 or 6;
            active.TryGetValue(address,out var weapon);
            if (!known && weapon == null) continue;
            ComparedWeapons++;
            var errors = new List<string>();
            if (known != (weapon != null)) errors.Add("lifetime");
            if (known && weapon != null)
            {
                var state = weapon.OriginalState;
                Check("id",slot[10],state.Id);
                if (slot[10] == state.Id) layers.ObserveMatched(address, slot, weapon);
                Check("x",U24(slot[4..]),(weapon.Origin.X.RawValue >> 8) & 0xFFFFFF);
                Check("y",U24(slot[7..]),(weapon.Origin.Y.RawValue >> 8) & 0xFFFFFF);
                Check("routine",slot[1],state.Routine); Check("state",slot[2],state.State); Check("substate",slot[3],state.Substate);
                Check("gun-pose",slot[60],state.PoseIndex);
                Check("facing",slot[17] & 64,weapon.Direction == XSharp.Engine.Direction.RIGHT ? 64 : 0);
                if (state.Id != 3 || state.Routine == 2 && state.State == 2 && state.Substate != 0)
                {
                    Check("vx",BinaryPrimitives.ReadInt16LittleEndian(slot[26..]),weapon.Velocity.X.RawValue >> 8);
                    Check("vy",BinaryPrimitives.ReadInt16LittleEndian(slot[28..]),-(weapon.Velocity.Y.RawValue >> 8));
                }
                if (state.AnimationScript != 0)
                {
                    Check("animation-remaining",slot[19],state.AnimationRemaining);
                    Check("animation-flags",slot[15],state.AnimationFlags);
                    Check("animation-frame",slot[23] & 127,state.AnimationFrame);
                    Check("animation-script",BinaryPrimitives.ReadUInt16LittleEndian(slot[20..]),state.AnimationScript);
                }
            }
            if (errors.Count == 0) ExactWeapons++;
            else
            {
                FirstDifference ??= frame;
                if (FirstDifferences.Count < 20) FirstDifferences.Add(new { frame, address, errors });
            }
            void Check(string name,int expected,int actual) { if (expected != actual) errors.Add($"{name}: expected {expected}, got {actual}"); }
        }
    }
    private static int U24(ReadOnlySpan<byte> value) => value[0] | value[1] << 8 | value[2] << 16;
}
