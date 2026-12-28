using System.Buffers.Binary;
using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Enemies.X2;
using XSharp.Gameplay.X2;

/// <summary>Independent slot/lifetime audit for translated debris and player dust/sparks.</summary>
internal sealed class X2SmallObjectParityAudit
{
    public int? FirstDifference { get; private set; }
    public int ComparedObjects { get; private set; }
    public int ExactObjects { get; private set; }
    public List<object> FirstDifferences { get; } = [];
    public Dictionary<string, object> FirstDifferenceByDispatch { get; } = [];
    public string Scope => "Fragments: identity, lifetime, position, velocity, counter, facing, animation and native draw request. Wall dust, dash smoke/sparks, death explosions and buster contact flashes: identity, lifetime, position, facing, animation and native draw request; active smoke velocity and contact producer weapon slots are also compared. Unrelated retained velocity/counter bytes are excluded. Dispatch 10 outside wall-effect sheet 17 is an unresolved mismatch. Other small objects remain unmapped.";

    internal void Observe(int frame, ReadOnlySpan<byte> memory, BaseEngine engine, MovieLayerAudit layers)
    {
        var active = engine.Entities.OfType<Sprite>()
            .Where(actor => (actor.Alive && !actor.MarkedToRemove) || actor.Spawning)
            .Select(actor => (Actor: actor, Address: actor switch
            {
                X2EnemyDebris fragment => fragment.NativeSlotAddress,
                X2EnemyExplosion explosion => explosion.NativeSlotAddress,
                NativeWallSlideDust dust => dust.NativeSlotAddress,
                _ => (ushort)0
            })).Where(value => value.Address != 0).ToDictionary(value => (int)value.Address, value => value.Actor);
        for (int address = 0x1818; address < 0x1D18; address += 32)
        {
            var slot = memory.Slice(address, 32);
            var expectedAnimation = (Remaining: (int)slot[19], Flags: (int)slot[15], Frame: slot[23] & 127, Script: U16(slot[20..]));
            bool known = slot[0] != 0 && slot[10] is 0x2B or 0x37 or 0x10 or 0x31 or 0x0B or 0x02 or 0x09;
            active.TryGetValue(address, out var actor);
            if (!known && actor == null) continue;
            ComparedObjects++;
            var errors = new List<string>();
            // Keep unresolved observations in the mismatch count, even if an
            // engine effect happens to occupy the same address.
            if (known && slot[10] == 0x10 && !NativeWallSlideDust.SupportsOriginalSlot(slot))
                errors.Add($"unmapped dispatch 10 sprite {slot[22]:X2}");
            if (known != (actor != null)) errors.Add("lifetime");
            if (known && actor != null)
            {
                Check("dispatch", slot[10], Dispatch(actor));
                if (slot[10] == Dispatch(actor) && errors.Count == 0) layers.ObserveMatched(address, slot, actor);
                Check("x", U24(slot[4..]), (actor.Origin.X.RawValue >> 8) & 0xFFFFFF);
                Check("y", U24(slot[7..]), (actor.Origin.Y.RawValue >> 8) & 0xFFFFFF);
                Check("facing", slot[17] & 64, actor.Direction == Direction.RIGHT ? 64 : 0);
                if (actor is X2EnemyDebris debris)
                {
                    Check("draw-request", (slot[14] & 128) != 0 ? 1 : 0, debris.Visible ? 1 : 0);
                    Check("vx", I16(slot[26..]), actor.Velocity.X.RawValue >> 8);
                    Check("vy", I16(slot[28..]), -(actor.Velocity.Y.RawValue >> 8));
                    var state = debris.OriginalState;
                    Check("counter", slot[16], state.Counter);
                    Animation(state.AnimationRemaining, state.AnimationFlags, state.AnimationFrame, state.AnimationScript);
                }
                else if (actor is NativeWallSlideDust dust)
                {
                    Check("draw-request", (slot[14] & 128) != 0 ? 1 : 0, dust.Visible ? 1 : 0);
                    if(dust is NativeImpactSpark impact) Check("producer-weapon-slot",U16(slot[26..]),impact.WeaponSlotAddress);
                    if (dust is NativeDashDust)
                    {
                        Check("vx", I16(slot[26..]), actor.Velocity.X.RawValue >> 8);
                        Check("vy", I16(slot[28..]), -(actor.Velocity.Y.RawValue >> 8));
                    }
                    var state = dust.OriginalState;
                    Animation(state.AnimationRemaining, state.AnimationFlags, state.AnimationFrame, state.AnimationScript);
                }
                else if(actor is X2EnemyExplosion explosion)
                {
                    Check("draw-request", (slot[14] & 128) != 0 ? 1 : 0, explosion.Visible ? 1 : 0);
                    var state=explosion.OriginalState;
                    Animation(state.AnimationRemaining,state.AnimationFlags,state.AnimationFrame,state.AnimationScript);
                }
            }
            if (errors.Count == 0) ExactObjects++;
            else
            {
                FirstDifference ??= frame;
                var difference = new { frame, address, type = actor?.GetType().FullName, errors };
                if (FirstDifferences.Count < 16) FirstDifferences.Add(difference);
                string dispatch = (known ? slot[10] : Dispatch(actor!)).ToString("X2");
                FirstDifferenceByDispatch.TryAdd(dispatch, difference);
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
    private static int U16(ReadOnlySpan<byte> bytes) => BinaryPrimitives.ReadUInt16LittleEndian(bytes);
    private static int Dispatch(Sprite actor) => actor switch
    {
        X2EnemyDebris fragment => fragment.FragmentSubtype>=22 ? 0x37 : 0x2B,
        X2EnemyExplosion => 2,
        NativeWallSlideDust dust => dust.NativeDispatchId,
        _ => throw new InvalidOperationException("Unknown small-object adapter.")
    };
    private static int I16(ReadOnlySpan<byte> bytes) => BinaryPrimitives.ReadInt16LittleEndian(bytes);
    private static int U24(ReadOnlySpan<byte> bytes) => bytes[0] | bytes[1] << 8 | bytes[2] << 16;
}
