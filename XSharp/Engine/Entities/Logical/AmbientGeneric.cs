using System;

namespace XSharp.Engine.Entities.Logical;

/// <summary>Nonspatial, Source-style sound emitter. The shared sound channels own playback and save-state cursors.</summary>
[Entity("ambient_generic")]
public class AmbientGeneric : LogicalEntity
{
    private bool startPending;
    [Property]
    public string SoundName
    {
        get; set;
    }
    [Property] public int Channel { get; set; } = 3;
    [Property]
    public bool StartSilent
    {
        get; set;
    }
    [Property] public double StopTime { get; set; } = -1;
    [Property] public double LoopTime { get; set; } = -1;

    /// <summary>Last play/stop intent. A replacement track on the shared channel is never stopped by this entity.</summary>
    [Property]
    public bool Active
    {
        get; private set;
    }

    public override void Spawn()
    {
        startPending = true;
        Active = false;
        base.Spawn();
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = false;
        CheckTouchingEntities = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (!Enabled || !startPending)
            return;
        startPending = false;
        if (!StartSilent)
            PlaySound();
    }

    [Input]
    public void PlaySound()
    {
        if (!Enabled)
            return;
        if (Channel < 0 || Engine.GetSoundChannelByIndex(Channel) == null)
            throw new InvalidOperationException("Invalid ambient sound channel.");
        Engine.PlaySound(Channel, SoundName, StopTime, LoopTime);
        startPending = false;
        Active = true;
    }

    [Input]
    public void StopSound()
    {
        startPending = false;
        if (Active)
            Engine.StopSound(Channel, SoundName);
        Active = false;
    }

    [Input]
    public void ToggleSound()
    {
        if (Active)
            StopSound();
        else
            PlaySound();
    }

    protected override void OnDeath()
    {
        StopSound();
        base.OnDeath();
    }
}
