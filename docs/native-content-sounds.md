# Native actor and object sounds

This is an incremental sound integration audit, not a certification of complete enemy AI or frame parity.
Sound identity belongs to `(original game, SPC bank context, command)`; a numeric ID alone is insufficient.
The source of semantic names is [the extractor catalog](../AudioExtractor/Data/native-sound-names.json).
[Revision-pinned evidence](native-content-sound-source.json) preserves ROM SHA1s, CPU call addresses,
neighboring bytes and span SHA256s for future reverse engineering and HunterBaseStudio reuse.

## Runtime bridge

`BaseEngine.PlayNativeSound` loads schema-3 manifests from `Assets/Sounds/Native/<game>/Sfx/<context>`.
It uses decoded WAV/FLAC/MP3 metadata through the existing audio backend, and never opens a ROM.
`NativeSoundRequested` exposes action, actor, command, context and simulation frame to headless tools.
Enemy content determines its original game independently of the loaded stage. Generic projectiles
retain their owner's game even after the owner is removed. Missing optional assets return false;
legacy common-hit/explosion sounds remain a fallback where they were already available.

The fixed enemy/spare channels 4, 6 and 7 are allocated by pending physical output, then age.
Player, weapon, music and ambient channels remain separate. This does not emulate SPC voice priorities.
Queue helpers $80:88A2 (X1), $00:851E (X2), and $01:8000 (X3) compute spatial position;
they are **not duplicate filters**. The neighboring entry points enqueue centered commands.
Same-frame deduplication is an explicit optional host policy, disabled by default.
Stereo positioning and native SPC voice arbitration are not yet replicated by this PCM bridge.

## Reviewed first batch

- Shared nonlethal enemy weapon damage: X1 11, X2/X3 20; native Ride Armor impact: X1 3C, X2/X3 34.
  Lethal and rejected/invulnerable hits do not request a nonlethal cue. Default explosions use 23;
  weapon ricochets use X1 10, X2/X3 2A.
- X1 Ride Armor and Armor Soldier: jump 38, landing 39, animation footsteps 39/3A/3B,
  dash 3B, armored damage 09, successful punch 3C, foot-gunner shot 21, ejection request 17.
  Command 17 has no audible Common payload in the current capture and remains a silent manifest entry.
- Planty: 2F on emergence, rather than on every Iworm spawn. Ray Trap: 55 after successful laser allocation.
- Aclanda: ballistic head shot 13 only after successful allocation; its short straight head shot has no
  corresponding queue call. Body projectiles request 2E only at expansion completion (4 to 6).
- Morgun flame shot 39 before allocation; Refleczer beam shot 2F after the allocation attempt;
  Gas Pipe ignition 5F; Tubamail generator preparation 30 before opening.
- Blady blade deployment 44; Notor Banger shot 58; Helit missile shot 13.
  Helit's body controller remains functional/approximate: matching the sound does not establish original timing.

## Remaining audit

Own-body calls, child/projectile calls, shared damage/explosion helpers, alternate death effects,
context-dependent overlays and stage-object controllers must be reviewed separately.
A bounded EnemyExtractor packet without a queue call does not establish silence.
The first batch does not complete the requested audit of every implemented enemy/object or boss.
Do not assign overlay 70+ commands to the Common bank or infer meanings from a neighboring actor's calls.

## Naming and verification

`AudioExtractor --name-assets <native-root>` renames identified audible clips and updates every
manifest alias and resumable sidecar. Individual manifests are renamed to `<audio filename>.clip.json`;
[the tracked filename map](native-audio-renames.md) records both old/new audio and manifest paths. IDs and PCM/encoded hashes remain stable.
The first run renamed 29 physical clips for 30 command/context definitions (one silent command).
All 555 files and all 11,491 manifest references were decoded/hash-verified afterward.
Pure controller tests cover Ride Armor jump cues and both Aclanda expansion branches;
headless actor tests cover original-game damage routing across the functional roster.
Audio tests verify missing assets, request observation and channel isolation. Live emulator/acoustic
comparison of the complete roster is still pending.
