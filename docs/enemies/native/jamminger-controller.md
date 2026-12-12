# Jamminger native controller

Supported X1 USA ROM:449A00631208FBCC8D58209E66D0D488674B7FB1.
The [source receipt](jamminger-source.json) retains body36 at83:DD67..DF7E,
the four motion/deceleration helpers, aim lookup, velocity vectors, collider and
both native sprite59 animation scripts. C# was manually adapted from those
routines; the extractor retains source/data/art rather than transpiling the AI.

## Pursuit and deceleration

Initialization stores the integer home X, HP2, contact1, combat descriptor
(1,4,11,9), receiver3 and selector0. The root advances animation even during
initialization, so the first displayed runtime image is1. Authored placement is
restored before controller initialization, including respawn. There is no
body-specific subtype interpretation or target-facing instruction in this routine;
the adapter preserves its authored direction rather than facing the player.

Phase2 selects a32-sector angle using84:A07C and the existing integer aim helper,
reads86:EE37/39, then computes each signed velocity as `v + (v >> 1)`.
It retargets every admitted update and moves before checking whether both
unsigned absolute integer coordinate differences from X are less than64.
This replaces the old normalized vector aimed at a stored player position.

The near transition samples aim again after movement. Two byte accelerations
are obtained by four logical shifts, bit80/sign processing and byte storage;
negative vector components can therefore round differently from positive ones.
The quadrant is `(angle >> 2) & 6`. Phase4 uses the corresponding signs of both
accelerations and moves for32 updates. It does not clamp velocity at zero: its
ending velocity can point away from the original target. Phase6 waits30 updates
without moving, then samples one new direction and stores arithmetic half-speed.
Phase8 applies that stored velocity without tracking X again.

Only phases4 and8 consume the successful-contact indication, and they do so
after movement. Native byte35 is written after dispatch by the common contact
handler; the adapter retains an equivalent pending indication for its following
update. Initial pursuit and the stationary wait ignore it.

## Contact reaction and escape

A successful contact selects animation1, stores upward0400, timer12, phase10
and subphase0. Twelve updates apply vertical-only movement, then sixty updates
wait. The vertical-only helper does not clear the stored VX. The final wait
update selects animation0 and returns to phase2; it does not immediately move.
The existing12/60 regression now checks actual displacement and retained VX,
rather than invoking a removed hand-timed animation callback.

After each state and the root animation call, unsigned absolute horizontal word
distance160 from home enters phase12. It is horizontal distance, not Euclidean
distance to X or distance from a sampled pursuit target. The following update
selects animation0 and sets upward0300; only Y moves. Leaving has an extra
animation call in its state, in addition to the unconditional root call.

The adapter delegates all motion/animation to the Shared controller. Generic
gravity, world collision, automatic animation and generic offscreen retirement
do not run a second simulation. The native visibility margins32/16 and retirement
margins64 are retained, extended around the configured camera dimensions.

## Art, audio and combat

`EnemyExtractor --x1-jamminger-art` regenerates all ten sprite59 frames from
graphics58 and palette114, including original per-image origins and both scripts.
Runtime and the editor preview use these same artifacts. The looping idle images
have1-update durations; laughing images have2-update durations. This replaces
legacy hand-cropped rectangles and their separate animation clock.

The reviewed actor routine has no dedicated action-sound queue call or child
projectile. Shared hit/death/drop audio remains handled by the existing receiver.
The already-validated buster resistance remains1/2/2/4 (ordinary/dash/semi/charged),
not the2/4/4/5 common row used by Ray Bit/Tombot. Shared combat, drops and health
migration remain in the Core adapter. Other original X1 attacks now use all thirty
columns of the same standard native row, while custom/other-game attacks keep
their configured damage.

## Regeneration and limits

```powershell
python tools/parity/extract_x1_jamminger_source.py --rom XSharp/Assets/ROMs/ShittyDash.mmx --check
dotnet EnemyExtractor/bin/Debug/net9.0/EnemyExtractor.dll --rom XSharp/Assets/ROMs/ShittyDash.mmx --x1-jamminger-art --output <directory>
python tools/Export-EditorSpriteMetadata.py
pwsh -NoProfile -File tools/Test-Regressions.ps1 -NoRestore
```

The source-derived Shared controller needs no ROM, graphics, Core or audio host
at runtime. Native global slot occupancy/order, exact contact scheduling,
inherited scratch values, OAM priority and lag are separate precision work.
No new original-emulator movie or PPU/acoustic comparison was performed here.
The [validation receipt](jamminger-controller-validation.json) distinguishes
focused tests, source/art regeneration and complete-host continuation checks.

## Penguin post-capsule drop

The X1 USA call at `83:DD8C` uses `84:A37F` with row 1 after the explosion.
The [movie audit](../../../tools/parity/audit_x1_penguin_post_capsule.py)
checks the RNG, the large health pickup and the actor lifetimes against
the retained BSNES reference with native update cadence.
