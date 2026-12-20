# Declarative level audio

Prefer the level manifest for a stage's default music, or an `ambient_generic`
entity for tracks controlled by entity I/O. [Scripting](scripting.md) remains a
third option for conditional behavior. All three use the existing sound cache,
WAV/FLAC/MP3 decoder and native audio loop manifests. They do not decode assets
or probe sidecar files during gameplay.

## Default music in the level manifest

The `.xlevel` ZIP's `level.json` accepts an optional `music` object:

```json
{
  "music": {
    "name": "Chill Penguin",
    "file": "OST/X1/12 - Chill Penguin.mp3",
    "stopTime": 83,
    "loopTime": 50.152
  }
}
```

This is the declaration shipped in the Penguin demo's imported asset. The
original geometry is unchanged. Its door script is also contained in the package;
there is no Penguin-specific C# level class, and Lua does not select or start the
default music.

`file` is relative to `BaseEngine.SoundAssetsDirectory` (normally
`Assets/Sounds`). Rooted paths, traversal, empty components and unsupported
extensions are rejected before loading. The asset can be supplied by the host's
registered asset packages, like other sounds. Omitting `name` generates a stable
path-derived cache alias. An explicit name must not conflict with another file
already in the host's sound cache.

The loader precaches the asset during level loading. `Ready` starts it on the
music channel (3), before the optional C# `OnReady` callback. Neither changing
palette/resource state nor restoring a save state restarts it: audio-channel
serialization restores the actual source/cursor/loop state. Respawning/reloading
the level starts its normal music again.

`stopTime` and `loopTime` are optional seconds. With both omitted (default -1),
the existing audio asset manifest supplies its sample-accurate loop/stop points.
This is the preferred declaration for AudioExtractor's native FLAC/WAV/MP3
assets. Explicit legacy time coordinates are supported for existing OST files.
An explicit nonnegative loop must precede an explicit positive stop.

## Sandbox stage themes and labels

The F8 selector reads the optional `title` and `boss` fields from the installed
catalog, keyed by game and decimal stage number. For example, X1/08 appears as
`08: Snow Mountain Stage (Chill Penguin)`. The boss label identifies the
encounter in the source game and does not indicate controller completeness.
Stages without a principal boss omit the boss field and the parentheses, as
in `12: X-Hunter Stage 4 - Boss Rush`. Older catalogs without titles keep the
numeric label.

`tools/levels/native-levels.json` stores the display names. English location names
use the X1 credits and the stage references for [X1](https://megamanwiki.com/wiki/Walkthrough%3AMega_Man_X),
[X2](https://megamanwiki.com/wiki/Mega_Man_X2) and
[X3](https://www.megamanwiki.com/wiki/Walkthrough%3ANeon_Tiger).
The supported ROM revisions determine the order and music independently of
these labels. After stage hooks, `tools/levels/regenerate_levels.py` reads
one command byte per stage from the verified, headerless LoROM image.
The regression fixture lists the expected bytes in stage order.

| Game | Dispatch | Table | Decimal stage IDs |
| --- | --- | --- | --- |
| X1 | `$80:9A07` | `$86:88B0` | 00-12 |
| X2 | `$00:9846` | `$06:883A` | 00-12 |
| X3 | `$00:9B98` | `$86:890B` | 00-14 |

For example, the Volt Catfish package and editable project store
`{"file":"Native/X3/Music/x3-music-2B.flac","nativeCommand":43}` as their
`music` object. The file is available for preview in the editor. The level
loader precaches the command from the installed game's manifest, which
provides the distributed MP3 or development FLAC and its own loop points.
An edited file path takes precedence over a stale command. A stage hook
that already supplies music takes precedence over the table, preserving
the Penguin demo's shared package and explicit loop.

The X2/05 computer stage normally selects `$13`. Its final campaign route
(variant 4, check at `$00:9833`) selects `$2B` instead. Both are prepared
during loading. Ordinary Sandbox selection uses the normal route.

### Checking the distributed catalog

`tools/levels/test_regenerate_levels.py` compares the stage commands to
the supported images when `XSHARP_TEST_ROM_X1`, `XSHARP_TEST_ROM_X2` and
`XSHARP_TEST_ROM_X3` are set. It checks each available editable project's
music declaration against its compiled level. Missing external fixtures
are reported as skipped.

With `XSHARP_TEST_GRAPHICS_HOST` pointing to a built LevelSandbox directory,
the suite also checks the installed catalog, level hashes, audio bank source
revisions, file hashes and loop bounds for every stage and the alternate
X2 route. Resolve files through their manifest entries because multiple
commands can share one file. The Penguin override is compared directly
with the source MP3. These checks verify packaging and declared loop bounds.
They do not measure the decoded waveform at the loop seam.

## Sound emitter entity

Add an entity to `entities/entities.json`:

```json
{
  "ClassName": "ambient_generic",
  "Properties": {
    "targetname": "stage_music",
    "name": "My Stage Track",
    "file": "Music/MyStage.flac",
    "channel": 3,
    "startSilent": true
  }
}
```

The loader declares/preloads its sound before gameplay and creates an
`AmbientGeneric`. `channel` defaults to 3; valid shared channels are 0..7.
`stopTime` / `loopTime` have the same meaning as the manifest fields. With
`startSilent: false` (default), the first enabled controller update starts it.
With `true`, it waits for an input. It is nonphysical and survives offscreen.

Inputs are `PlaySound`, `StopSound` and `ToggleSound`; the ordinary entity I/O
system can address its target name. `Active` stores the last play/stop intent.
A fresh spawn resets that intent; full save states serialize it and any pending
startup, while the audio subsystem serializes the playback cursor. Stopping or
removing an emitter only stops its own sound if that sound still occupies the
channel; it never stops a replacement boss track.

This is the nonspatial XSharp subset of Valve's
[`ambient_generic`](https://github.com/ValveSoftware/source-sdk-2013/blob/master/src/game/server/sound.cpp),
with the Source input names. It does not implement Source's attenuation, pitch
modulation or fade envelopes. XSharp's normal shared-channel priority rules
remain in effect. Disable prevents startup/play; `StopSound` remains available.

A C# level can create the same entity after explicitly precaching its sound:

```csharp
engine.PrecacheSound("My Stage Track", @"Music\MyStage.flac");
AmbientGeneric music = engine.Entities.Create<AmbientGeneric>(new
{
    SoundName = "My Stage Track", Channel = 3, StartSilent = true
});
music.TargetName = "stage_music";
music.Spawn();
```

## Script control

Use a deliberately restricted entity input capability:

```lua
engine.call("sound_input", "stage_music", "PlaySound")
engine.call("sound_input", "stage_music", "StopSound")
```

`engine.call("play_music", name, stop, loop)` is also available for explicitly
precached assets. Neither call accepts an arbitrary path, CLR method or object.
During script save-state reconstruction, recorded responses are replayed without
calling these audio inputs again.
