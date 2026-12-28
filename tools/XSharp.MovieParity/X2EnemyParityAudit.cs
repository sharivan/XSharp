using System.Buffers.Binary;
using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;

/// <summary>Read-only comparison of implemented native actor identities and class-specific state.</summary>
internal sealed class X2EnemyParityAudit
{
    public int? FirstDifference { get; private set; }
    public int ComparedActors { get; private set; }
    public int ExactActors { get; private set; }
    public List<object> FirstDifferences { get; } = [];

    internal void Observe(int frame, ReadOnlySpan<byte> memory, BaseEngine engine, MovieLayerAudit layers)
    {
        var active = engine.Entities.OfType<Sprite>().Where(actor => (actor.Alive && !actor.MarkedToRemove) || actor.Spawning)
            .Select(actor => (Actor: actor, Address: Address(actor))).Where(actor => actor.Address != 0)
            .ToDictionary(actor => (int)actor.Address, actor => actor.Actor);
        foreach (int address in Enumerable.Range(0, 15).Select(index => 0xD18 + index * 64)
            .Concat(Enumerable.Range(0, 8).Select(index => 0x1318 + index * 64)))
        {
            var slot = memory.Slice(address, 64);
            var expectedAnimation = (Remaining: (int)slot[19], Flags: (int)slot[15], Frame: slot[23] & 127, Script: U16(slot[20..]));
            bool known = slot[0] != 0 && (address < 0x10D8 ? slot[10] is 9 or 0x5B : slot[10] == 0x29);
            active.TryGetValue(address, out var actor);
            if (!known && actor == null) continue;
            ComparedActors++;
            var errors = new List<string>();
            if (known != (actor != null)) errors.Add("lifetime");
            if (known && actor != null)
            {
                int id = actor switch { Scriver => 9, Aclanda => 0x5B, AclandaProjectile => 0x29, _ => -1 };
                Check("dispatch", slot[10], id);
                if (slot[10] == id) layers.ObserveMatched(address, slot, actor);
                if (slot[1] == 0)
                {
                    if (!actor.Spawning) errors.Add("allocation-initialization-phase");
                }
                else
                {
                    if (!actor.Alive) errors.Add("initialized-lifetime");
                    Check("x", U24(slot[4..]), (actor.Origin.X.RawValue >> 8) & 0xFFFFFF);
                    Check("y", U24(slot[7..]), (actor.Origin.Y.RawValue >> 8) & 0xFFFFFF);
                    Check("vx", I16(slot[26..]), actor.Velocity.X.RawValue >> 8);
                    Check("vy", I16(slot[28..]), -(actor.Velocity.Y.RawValue >> 8));
                    Check("health", slot[39] & 127, actor.Health.Floor());
                    Check("facing", slot[17] & 64, actor.Direction == Direction.RIGHT ? 64 : 0);
                    switch (actor)
                    {
                        case Scriver scriver:
                            var s = scriver.OriginalState;
                            Check("routine", slot[1], s.Mode); Check("substate", slot[2], s.Substate);
                            Check("idle", slot[54], s.IdleTimer); Check("facing-clock", slot[51], s.FacingClock);
                            Check("can-face", slot[52], s.CanFace); Check("tip-contact", slot[55], s.DrillTipContact ? 1 : 0);
                            Check("collision-definition", U16(slot[32..]), s.CollisionDefinition);
                            Animation(s.AnimationRemaining, s.AnimationFlags, s.AnimationFrame, s.AnimationScript);
                            break;
                        case Aclanda aclanda:
                            var a = aclanda.OriginalState;
                            Check("routine", slot[1], a.Routine); Check("attack", slot[2], a.Attack);
                            Check("substate", slot[3], a.Substate); Check("part", slot[11] & 15, a.Part);
                            if (!aclanda.IsHead)
                            {
                                Check("timer", slot[51], a.Timer); Check("head-lost", slot[53], a.HeadLost ? 1 : 0);
                            }
                            Animation(a.AnimationRemaining, a.AnimationFlags, a.AnimationFrame, a.AnimationScript);
                            break;
                        case AclandaProjectile projectile:
                            var p = projectile.OriginalState;
                            Check("routine", slot[1], p.Routine); Check("timer", slot[55], p.Timer);
                            Check("flash", slot[58], p.FlashRemaining);
                            Animation(p.AnimationRemaining, p.AnimationFlags, p.AnimationFrame, p.AnimationScript);
                            break;
                    }
                }
            }
            if (errors.Count == 0) ExactActors++;
            else
            {
                FirstDifference ??= frame;
                if (FirstDifferences.Count < 12) FirstDifferences.Add(new { frame, address, type = actor?.GetType().FullName, errors });
            }

            void Check(string name, int expected, int actual)
            {
                if (expected != actual) errors.Add($"{name}: expected {expected}, got {actual}");
            }
            void Animation(int remaining, int flags, int image, int script)
            {
                Check("animation-remaining", expectedAnimation.Remaining, remaining);
                Check("animation-flags", expectedAnimation.Flags, flags);
                Check("animation-frame", expectedAnimation.Frame, image);
                Check("animation-script", expectedAnimation.Script, script);
            }
        }
    }

    private static ushort Address(Sprite actor) => actor switch
    {
        Scriver scriver => scriver.NativeSlotAddress,
        Aclanda aclanda => aclanda.NativeSlotAddress,
        AclandaProjectile projectile => projectile.NativeSlotAddress,
        _ => 0
    };
    private static int U16(ReadOnlySpan<byte> bytes) => BinaryPrimitives.ReadUInt16LittleEndian(bytes);
    private static int I16(ReadOnlySpan<byte> bytes) => BinaryPrimitives.ReadInt16LittleEndian(bytes);
    private static int U24(ReadOnlySpan<byte> bytes) => bytes[0] | bytes[1] << 8 | bytes[2] << 16;
}
