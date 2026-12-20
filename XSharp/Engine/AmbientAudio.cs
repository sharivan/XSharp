using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Sound;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    internal bool MatchesAmbientSound(SoundChannel channel, string name) =>
        name != null && precachedSoundsByName.TryGetValue(name, out int index) && channel.IsPlaying(precachedSounds[index]);

    private string CaptureAmbientAudio()
    {
        List<AmbientGeneric.PlaybackState> states = null;
        foreach (var emitter in Entities.OfType<AmbientGeneric>())
        {
            if (!emitter.Active)
                continue;
            // An empty list distinguishes displaced emitters from a legacy snapshot.
            states ??= [];
            if (emitter.CapturePlayback() is { } state)
                states.Add(state);
        }
        return states == null ? null : JsonSerializer.Serialize(states);
    }

    private void RestoreAmbientAudio(string payload)
    {
        var emitters = Entities.OfType<AmbientGeneric>().Where(e => e.Active);
        if (payload == null)
        {
            // Old saves recorded intent and cursor only. Never guess between competing owners.
            foreach (var group in emitters.GroupBy(e => e.Channel))
            {
                var channel = GetSoundChannelByIndex(group.Key);
                if (channel?.Playing != true)
                    continue;
                var matches = group.Where(e => MatchesAmbientSound(channel, e.SoundName)).Take(2).ToArray();
                if (matches.Length == 1)
                    matches[0].RestorePlayback(channel, null);
            }
            return;
        }

        var owners = emitters.ToDictionary(e => e.Index);
        HashSet<int> channels = [];
        foreach (var state in JsonSerializer.Deserialize<AmbientGeneric.PlaybackState[]>(payload) ?? [])
        {
            if (state != null && owners.Remove(state.Entity, out var emitter) && channels.Add(state.Channel) &&
                GetSoundChannelByIndex(state.Channel) is { Playing: true } channel)
                emitter.RestorePlayback(channel, state);
        }
    }
}
