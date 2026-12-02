using System;

namespace XSharp.Engine.Players;

/// <summary>Host-owned page metadata. Controllers and presentation are supplied separately by the host.</summary>
public sealed record PauseMenuExtensionPage(string Id, string Title);

public readonly record struct PauseMenuPageSlide(int Distance, int PixelsPerUpdate)
{
    public void Validate()
    {
        if (Distance < 0 || PixelsPerUpdate < 0 || (Distance == 0) != (PixelsPerUpdate == 0))
            throw new ArgumentException("A page slide must be immediate or have positive distance and speed.");
    }
}

/// <summary>Portable page routing and displacement, without rendering, audio, ROM access or gameplay.
/// This does not implement the native Zero controller or its availability conditions.</summary>
public sealed class PauseMenuPageFlow
{
    public readonly record struct State(int CurrentPage, int TargetPage, int Offset);
    private readonly PauseMenuProfile profile;
    public State Snapshot
    {
        get; private set;
    }
    public bool IsTransitioning => Snapshot.CurrentPage != Snapshot.TargetPage;
    public string CurrentPageId => PageId(Snapshot.CurrentPage);
    public string TargetPageId => PageId(Snapshot.TargetPage);
    public int Offset => Snapshot.Offset;

    public PauseMenuPageFlow(PauseMenuProfile profile)
    {
        ArgumentNullException.ThrowIfNull(profile);
        profile.Validate();
        this.profile = profile;
    }

    private string PageId(int index)
    {
        return index == 0 ? "equipment" : profile.ExtensionPages[index - 1].Id;
    }

    /// <summary>Clamped navigation. With no host pages, the X3 shoulder buttons cannot open a Zero page.</summary>
    public bool TryMove(int direction)
    {
        if (direction is not (-1 or 1))
            throw new ArgumentOutOfRangeException(nameof(direction));
        if (IsTransitioning)
            return false;
        int target = Snapshot.CurrentPage + direction;
        if (target < 0 || target > profile.ExtensionPages.Length)
            return false;
        Snapshot = profile.ExtensionSlide.Distance == 0
            ? new(target, target, 0) : new(Snapshot.CurrentPage, target, 0);
        return true;
    }

    /// <summary>Advance once per accepted menu update; movement/RNG in the stage is independent.</summary>
    public void Advance()
    {
        if (!IsTransitioning)
            return;
        int sign = Snapshot.TargetPage > Snapshot.CurrentPage ? -1 : 1;
        int distance = profile.ExtensionSlide.Distance;
        int magnitude = (int) System.Math.Min(distance, System.Math.Abs((long) Offset) + profile.ExtensionSlide.PixelsPerUpdate);
        Snapshot = magnitude == distance
            ? new(Snapshot.TargetPage, Snapshot.TargetPage, 0)
            : Snapshot with
            {
                Offset = sign * magnitude
            };
    }

    /// <summary>Restore a host/demo snapshot only if it can be produced by this page list.</summary>
    public void Restore(State state)
    {
        int count = profile.ExtensionPages.Length;
        bool moving = state.CurrentPage != state.TargetPage;
        long offset = state.Offset;
        if (state.CurrentPage < 0 || state.CurrentPage > count || state.TargetPage < 0 || state.TargetPage > count ||
            (!moving && offset != 0) || (moving &&
            (System.Math.Abs(state.CurrentPage - state.TargetPage) != 1 || profile.ExtensionSlide.Distance == 0 ||
             System.Math.Abs(offset) >= profile.ExtensionSlide.Distance ||
             System.Math.Abs(offset) % profile.ExtensionSlide.PixelsPerUpdate != 0 ||
             offset != 0 && System.Math.Sign(offset) != System.Math.Sign(state.CurrentPage - state.TargetPage))))
            throw new ArgumentException("Invalid pause page state for this profile.", nameof(state));
        Snapshot = state;
    }
}
