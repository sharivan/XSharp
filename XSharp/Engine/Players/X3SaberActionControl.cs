using System;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Players;

/// <summary>X3 player5C/5E. Low animation nibbles are resume selectors, so
/// jumping or landing must not restart the slash or drop its emission marker.</summary>
[Serializable]
public sealed class X3SaberActionControl
{
    [Serializable] public readonly record struct State(bool Active, bool Air, bool Pending, byte Resume, X3SaberAnimation.State Animation,bool UpwardDash=false)
    {
        [field: XSharp.Serialization.NamedSnapshotOnly]
        public bool Zero { get; init; }
    }
    public readonly record struct Update(bool Emit = false, bool JumpImpulse = false, bool ClearVertical = false, bool DeferredMotion = false, bool Complete = false);
    private X3SaberAnimation animation = new();
    private bool active, air, pending;
    private byte resume;
    public bool Active => active;
    public bool Air => air;
    public bool PresentationAir => animation.Snapshot.Initialized && animation.Snapshot.Selector >= 14;
    public byte Image => animation.Image;
    public bool UpwardDash {get;private set;}
    [XSharp.Serialization.NamedSnapshotOnly] private bool zero;
    public State Snapshot => new(active, air, pending, resume, animation.Snapshot, UpwardDash) { Zero = zero };
    public void Begin(bool airborne, bool upwardDash = false) => Begin(airborne, upwardDash, false);
    internal void Begin(bool airborne, bool upwardDash, bool zero)
    {
        this.zero = zero;
        active = true;
        UpwardDash=upwardDash;
        air = airborne;
        pending = true;
        resume = 0;
        animation = new();
    }
    /// <summary>The optional host policy gates unsupported Saber Neon impulses;
    /// native animation, slash emission and grounded jumps retain their rules.</summary>
    public Update Step(bool pressedJump, bool landed, bool canAllocate,bool allowUnsupportedJump=true)
    {
        if (!active)
            return default;
        if (pending)
        {
            pending = false;
            animation.Select(false, (byte)((air ? 14 : 0) + resume), zero);
            resume = 0;
            // 94F5 falls through to9513 on ground entry. A dash classified as
            // ground can therefore request5E immediately, before its first
            // moving air update; the air entry itself remains deferred.
            if (air || !zero && landed && !pressedJump)
                return new(DeferredMotion: true);
        }
        byte flags = animation.Flags;
        if (air && landed)
        {
            resume = (byte)(flags & 15);
            air = false;
            pending = true;
            return new(DeferredMotion: true);
        }
        if ((flags & 128) != 0)
        {
            active = false;
            return new(Complete: true);
        }
        if (!air && (!landed || pressedJump))
        {
            resume = (byte)(flags & 15);
            air = true;
            pending = true;
            // For the buster/saber route, support loss also reaches9871.
            // It writes0553 even without a fresh Jump edge. The later air
            // handler tests held Jump and can cancel the ascent.
            bool jump=landed||allowUnsupportedJump;
            return new(JumpImpulse: jump,ClearVertical:!jump, DeferredMotion: true);
        }
        bool emit = (flags & 64) != 0 && canAllocate;
        animation.Advance();
        return new(Emit: emit);
    }
    public void Restore(State state)
    {
        var restored = new X3SaberAnimation();
        restored.Restore(state.Animation);
        if (state.Resume > (state.Zero ? 10 : 13) || state.Animation.Weapon ||
            state.Animation.Initialized && state.Zero != state.Animation.Zero ||
            state.Active && !state.Pending && !state.Animation.Initialized)
            throw new ArgumentException("Invalid saber player action.");
        zero = state.Zero;
        active = state.Active;
        air = state.Air;
        pending = state.Pending;
        resume = state.Resume;
        UpwardDash=state.UpwardDash;
        animation = restored;
    }
}
