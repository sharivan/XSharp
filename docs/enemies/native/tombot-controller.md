# Tombot native body and detached effects

The supported X1 USA ROM is449A00631208FBCC8D58209E66D0D488674B7FB1.
The [source receipt](tombot-source.json) retains83:E404..E7E1, the shared
integer aim/motion services, all eight sprite64 scripts and small30/31 routines.
The C# adaptation is manually reviewed from that assembly; the extractor exports
data/art and assembly, not an automatic AI transpilation.

## Body behavior

`X1TombotControl` lives in Shared and has no renderer, audio, ROM or Core host
dependency. It retains signed8.8 velocity,24-bit positions, byte counters,
word-coordinate aim and the native animation clock. The ordinary launch moves
upward1.5 pixels for15 updates, then stops and starts the2/44/16-update takeoff
sequence. `ImmediateTakeoff` starts that sequence directly, retaining the native
byte-clear nuance that leaves upward0100. Igloo releases use this mode.

Takeoff advances motion/animation only in the source branches that do so. It
emits three dust attempts at updates8,10,16 in the immediate path and two detached
pieces at update62 (ordinary path78). The pieces use their own atlas images22/21,
directed integer X offsets1/9 and Y+9; they are not copies of the enemy body.
Each allocation is attempted independently before publishing the child. With
optional original object limits, they share31 small slots with the other reviewed
small effects. Exhaustion skips effects without stopping the body or consuming RNG.

Pursuit uses the original32-direction selector and halves its velocity table.
Retargeting waits32..39 updates based on global frame and scheduling phase, not
RNG. A requested turn preserves old velocity, reinitializes selector2 on the next
update and flips facing at flags81. Its16-image turn replaces the old fixed11-frame
turn. At horizontal distance296 from home it leaves straight upward. The native
32/16 display margins control retirement; generic terrain physics does not move
the bird a second time.

The Core adapter initializes after authored spawn parameters are restored,
synchronizes each native image explicitly and disables automatic animation and
terrain movement. Legacy public tuning constants remain source-compatible; they
do not parameterize the new source-derived controller. `AddTombot` translates the native launch/facing bits into
`ImmediateTakeoff` and `Direction`. Exact native80 resets the Y page at the import
boundary. Neither body nor effects expose a raw subid. Editor native metadata
offers meaningful facing and immediate-takeoff controls; its initial preview is
regenerated from the same checked atlas metadata as the runtime.

## Effects and presentation

Small30 (`TombotLoad`) moves on its hidden initialization update, falls with30
acceleration, alternates visible/hidden steps and checks its byte lifetime before
moving. It performs255 moves if visibility does not retire it sooner. It does
not collide with terrain or use the old generic falling-load behavior.

Small31 (`TombotTakeoffDust`) initializes without movement/draw. Its reviewed
sprite17 clock checks the old terminal marker before advancing; the expanding
variant moves for24 updates with upward10 acceleration. Its motion/lifetime are
native-derived. Its separate atlas is composed from graphics0A, palette1C and
sprite17 with tile bias80. All six images match the retained common smoke atlas
pixel for pixel, including colors, after transparent trimming. The runtime uses
original OAM extents/origins rather than centering those trimmed rectangles.
This static/common-art crosscheck is not a new original PPU capture.

`EnemyExtractor --x1-tombot-art` exports all24 sprite64 frames from graphics5F,
palette11E and assembly64, retaining OAM origins and eight scripts. There is no
missing tile in the exported body/fragment atlas. Regeneration tests compare PNG,
frame metadata, scripts and palette receipt for both atlases; a pixel regression
also checks all six smoke images against the existing common art. Unsupported
revisions fail before creating output.

## Repeatable validation and remaining boundaries

```powershell
python tools/parity/extract_x1_tombot_source.py --rom XSharp/Assets/ROMs/ShittyDash.mmx --check
dotnet EnemyExtractor/bin/Debug/net9.0/EnemyExtractor.dll --rom XSharp/Assets/ROMs/ShittyDash.mmx --x1-tombot-art --output <directory>
python tools/Export-EditorSpriteMetadata.py
pwsh -NoProfile -File tools/Test-Regressions.ps1 -NoRestore
```

Pure/adapter tests protect the failed-before ordinary lift, both release paths,
emission timing/offsets, marker-driven turning, velocity preservation, home limit,
native retarget arithmetic, effect birth/expiry, allocation failure, import
semantics and serialization. The muted complete-host Igloo smoke retains the
first attempt156, observes the native body/helpers and compares100 resumed
updates including positions, velocities, states, animation scripts and RNG. It
also forces a complete turn and compares the displayed image against the native
script on every body update, then asserts sound precache count is unchanged
during gameplay.

This is a functional source-derived port, not new complete original-emulator
movie, pixel or acoustic equivalence. Complete common-enemy pool occupancy and
lag scheduling are still open: until all users bind native direct-page slots,
the body adapter derives its retarget phase from the host entity index. Native
OAM priority/layer mapping and the optional80 scratch-Y escape context are also
not yet established. The generator's separate legacy offscreen policy and its
detailed death effects were not recalibrated by this body conversion.

See [the validation receipt](tombot-controller-validation.json).
