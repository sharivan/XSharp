# Future native audio playback

Requested on 2026-12-11. This is a future feature, not an implemented backend.

Support playback of the original X1/X2/X3 audio resources without converting
them beforehand into complete WAV, FLAC or MP3 recordings. Export the native
sequence programs, BRR instrument samples, resource tables and required driver
data into self-contained asset packages. Runtime playback must not require the
original ROM. Keep these packages separated by source game and preserve the
existing semantic cue names and context aliases.

Evaluate a source-compatible sequencer/DSP implementation versus an isolated
SPC700/S-DSP backend executing the extracted driver. Reusing only BRR samples
does not reproduce the original music: sequencing, envelopes, pitch, echo,
noise, timing, resource overlays and music/effect voice arbitration also matter.
Do not assume a 64 KiB SPC snapshot is the native ROM storage format or that
one snapshot captures every stage-specific sound context.

Integrate the backend with the normal audio API, precache, gain controls,
pause behavior, looping, save states and deterministic offline rendering.
Retain portable prerecorded exports as an alternative distribution format.
Compare generated PCM and source-driver behavior against pinned original-game
captures, including concurrent effects and transitions, before claiming parity.

Expected benefit: replace long recorded waveforms with compact musical
instructions and shared instrument resources. The exact savings depend on
package sharing and the selected runtime backend. Current MP3 distribution work
continues independently; this entry does not enable native playback.
