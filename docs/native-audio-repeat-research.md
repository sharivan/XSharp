# Native repeat-command evidence

This is an isolated SPC-driver observation, not a general voice policy.
The reusable read-only probe is `AudioExtractor --probe-sfx`; it needs no GUI,
ROM patch on disk, playback device or generated media files. Captures remain in
memory and only small JSON metrics/hashes are written.

## X2 command 70 / Sea Canthller path phase

Revision: `637079014421563283CDED6AEAA0604597B2E33C`.
The CPU controller tests global update `$09CC & 7` at `$07:D887` and queues
70 at `$07:D890` during its path phase. This is not its generic projectile cue.
Stage selection `$04:BBA2..BBA8` reads table `$86:883A` with stage `$1FAD`;
stage 03 selects song 15, whose resource banks are 4E/53/55/5D.
The song dispatcher uses data bank 86 (`$86:8077`, `$86:8087`).
These are bank uploads, not a requirement to play music during the probe.

[The reproducible report](native-audio-repeat-probe-x2-70.json) records a stable
single/control PCM hash and a different repeated capture (eight requests every
eight updates). The second request starts at PCM frame 4265; the first difference
is frame 4324. The isolated cue remains audible from 416 through 26396 inclusive,
at 32040 Hz. Repeated requests therefore affect this fixture before the single
cue finishes. This does not distinguish restart, overlapping voices or another
driver action. The engine's shared PCM pool must not be described as original
SPC arbitration on this evidence.

Overlay-5D and canonical Song-15 produce equal single-cue PCM for commands 70
and 74 in the installed capture. Context selection still records the native
stage preset rather than inferring semantic identity from the numeric command.
Missing directories are not proof of silence: the extractor deduplicates equal
bank sets. Overlay-5A, for example, is represented by canonical Song-12; command
75 there is audible. The alias metadata now preserves this name; explicit precache resolves it to Song-12. Older captures without alias metadata require the canonical catalog name.

## Recompilation cross-check

[MegaManX2Recomp x2_spc_player.c](https://github.com/mstan/MegaManX2Recomp/blob/622aa882881a07c8238ce17a14381c7d75a979d7/src/x2_spc_player.c)
was inspected at commit `622aa882881a07c8238ce17a14381c7d75a979d7`.
Its SPC loader uploads ROM blocks and delegates audio execution to the framework's
SPC core. It supplies no ready C# table of per-command restart/priority rules.
No source from the recompile project is embedded in this tool.

The source/current engine policy distinction is intentional. Complete mixed-music
SPC arbitration, dynamic pan, enemy path/phase parity and live BizHawk acoustic
certification remain pending.
