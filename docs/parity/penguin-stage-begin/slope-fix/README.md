# Native slope contact and the next Penguin discrepancy

The original Penguin begin trace is unchanged. The source review covers X1 USA1.0
and USA Rev1: the retained1,026 source bytes are identical. The local sample is
(integer X &15)+1, including16 at the final pixel. Only the center floor probe
resolves slope height. All twelve side handlers return no contact. Integer height
correction preserves the fractional Y byte. The port uses the existing movement
sweep and solid-wall collision callbacks.

At the user's subsequent request, native slope contact becomes the shared player
physics default, inherited by common, custom, X1, X2 and X3 profiles. A custom
profile can override UseOriginalSlopeContact. This policy choice does not certify
every X2/X3 original-game material handler. Source evidence remains revision-pinned
to X1; conveyor force, the complete floor dispatcher and all airborne landing
rules are outside this bounded change.

## Reproduction and retained evidence

`../ground-contact-source.json` and the exact MegaEDX catalog retain the source
spans/addresses/hashes. `../ground-contact-fixture.json` regenerates the original
walking rows260..294 and the imported collision cells, translated by whole cells.
The device-free component test uses the real player/world and compares each
position, stored velocity and walking state; no actors or renderer are involved.
`../ground-contact-geometry.json` compares the two revisions' default layout,
scenes, blocks, foreground tilemap, checkpoints and native-event bytes. This is
not an equivalence certificate for all nested runtime resource snapshots.

The initial ground-contact regression failed at271 (engine158 vs original159 in
the translated fixture). The side-probe regression failed20 of24 cases before
slope materials were ignored by horizontal probes. Those24 synthetic cases cover
all twelve shapes in both directions; they are source-backed behavior tests,
not additional original-game recordings.

`engine/comparison.csv` and `engine/report.json` retain the actual production DX9
strict-X1 suffix after the slope repair, aligned once at158, with all833 original
inputs159..991. No original actor-pool import, source-assisted update cadence,
GodMode, NoClip or per-frame correction is used. Position and velocity are exact
for222 input results159..380 (26.6506602641% of this suffix). This is not a whole
movie or whole scene percentage. RNG first differs216, camera381, velocity398
and HP413. Startup127 held updates plus teleport128..158 remain unsupported.

The optional first-difference entity trace produced a byte-identical comparison
CSV across all834 states. `engine/first-position-difference.json` identifies the
first position difference381 as sprite-right contact, with no world-side contact:
Axe Max's two movable logs have already regenerated to their blocking heights.
The engine trace in `engine/log-lifecycle.json` shows destruction followed by
rapid replacement; permanent invulnerability is ruled out. `native-log-retirement.json`
retains read-only original WRAM observations: both native logs retire at338 with
HP80, while the base remains. At381 the original first replacement is only
being initialized at base height1160, rather than already restored to1144/1128. The hurtbox sets Invincible during creation, but Sprite.OnSpawn clears it;
that flag alone therefore does not establish the cause. Contact, damage and
regeneration timing remain under investigation. This slope milestone does not
repair or certify the entire Axe Max controller.

## Reusable research

`tools/parity/extract_x1_slope_contact.py` regenerates the code receipts and the
walking fixture. `sync_x1_slope_research.py --apply --studio PATH` publishes
only the canonical catalog, after validating both revisions. MegaEDX exposes11
named symbols through Mmx1SlopeResearch for the two supported USA revisions;
HunterBaseStudio exposes the same symbols and bytes on its research branch.
Neither API depends on live emulation, graphics, audio or a ROM at runtime.

## Required movie order

Finish research and corrections for `Penguin Stage (begin).bk2` first, then
investigate these movies in this exact order, as requested2026-12-11:

1. `Penguin Stage (entering the cave).bk2`
2. `Penguin Stage (capsule).bk2`
3. `Penguin Stage (post capsule).bk2`
4. `Penguin Stage (ride armor).bk2`
5. `Penguin Stage (ending).bk2`
6. `Penguin Fight.bk2`

These six follow-up movies are queued, not certified. Do not advance based only
on position/velocity agreement if controller state, actors, camera or RNG still
differ. Full native timing/scene parity and the rest of the broader goal remain
open.

## Silent test output

All three diagnostic hosts (X1MovieParity, MovieParity, RideArmorParity) now
construct output channels with host Muted=true before any level/music starts.
A one-time logical Volume=0 assignment can be overwritten by cue playback and
was not a reliable mute. The X1 production host checks all eight channels are
muted with OutputVolume0 after initialization and each compared update. The new
muted replay preserves the prior834-state CSV byte-for-byte. Existing audio
regressions also cover host mute surviving volume restore and format changes.

The no-playback `--verify-muted-channel-factory` preflight fails with the old
unmuted factory and passes with the repaired factory, including logical volume
restoration. This regression reference never opens a level or starts media.
The production runner executes that preflight before the original input replay.
