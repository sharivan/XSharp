# Flame Stag in the X2 Volcano Zone

## Source and host

The [body audit](../X2-FlameStag.md) and [room survey](../../encounters/X2-FlameStag.md)
identify event $38, role zero, in the supplied X2 USA revision. The same
80 source ranges are indexed by the X2 profile in HunterBaseStudio.
The [checkpoint countdown](Checkpoint.md), [timing notes](Timing.md), [terrain](Terrain.md), [contact](Contact.md),
[projectiles](Projectiles.md) and [sheet mapping](Art.md) distinguish the
native clocks and probes from the playback scaffolding.

Stage 04 event 103 already belongs to the editable and packed levels.
The optional X2 module creates one dormant boss. The second door hands it
control after crossing. The level needs no special post-export rewrite.
The X2 exporter now preserves all 42 teleport delays. The new packages
differ from the preceding 13 packages only in checkpoint timing. During
closing, a vertical X2 door that enters a tall room resumes constrained
camera follow as soon as horizontal scrolling ends. Waiting for the last
panel left the camera above the player and incorrectly triggered abyss
death during the descent. This is a host correction. The precise vertical
scroll trace remains to be compared with the source.

The actor starts at integer player X and player Y minus 128, then integrates
motion in 1/256 pixels. The top used to decide when to turn or slam is the
requested camera constraint. The previous view-relative visibility controls
the next collision pass. The room track requests are $27 and $1A. The boss
loads sound context $59 and emits $73, $74 and $75 for the volley, dash and
carry. HP filling issues $15 once per point.

The host samples the shared RNG only when requested. After each action it
projects the updated box, resolves player contact, then tests weapons in the
selected damage row. The grab reuses the engine capture owner. Its release
probe samples raw material at moved Y + 40 before terrain correction.
The impact and body landing each restart the shared camera pulse (32, 2, 1).
The defeat controller waits for both actors to land before starting the
shared presentation. The shared boss handler remains the only source of
the completed battle notification.

## Stage 04 checkpoint 2

The X2 lookup at `$00:E690` reads stage offset `$0036` at `$06:A4CD`.
Adding the checkpoint index times two gives a second lookup at
`$06:A4FF`. Its offset `$0342` from `$06:A4C5` selects the 31-byte
record at `$06:A807`. Player and camera start at (3200,256) and (3072,256).

`$00:E663` reads offset `+$1D` of this record into player `+$64`.
This is `$12` (18), distinct from the following `$40` loaded into `+$69`.
`$08:A5F3` writes `$F800` to the upward velocity, giving eight pixels
downward per update. `$08:A60A` decrements a nonzero counter during
descent. At `$08:C31D` a nonzero counter bypasses the ordinary world
collision call to `$08:CD5E`. At zero the solver runs again.

## Regression scope

Run the FlameStag tests with XSHARP_TEST_ROM_X2 set to the supported image
for the optional source-table checks. The packaged LevelSmoke case is
`X2/04 2 flame-stag` in tools/Test-Regressions.ps1. It starts at checkpoint
2, walks through the door, and checks admission, emergence, wall contact,
floor correction, HP and music. Combat checks use controlled inputs and
placed weapons. After restoring a save taken during the first volley the
test compares 114 successive body, projectile, player, camera and RNG
observations against the first XSharp run. It also exercises a dash trail,
the powered phase, a grab without GodMode, the separate 2 and 5 HP debits,
player release and completion of the fight. The test uses no runtime ROM.

For the check starting after checkpoint landing, XSharp admitted the boss
at tick 295. Motion began from (3355, 511) at 296. The first wall contact
was (3557, 617.25) at 325, followed by landing at (3476, 663) at 358,
the introduction timer at 413 and control handoff at 537. These are
observations from the automated XSharp route.

Stage 12 event 23 still needs a teleporter-owned admission and return path.
A full original capture must still check simultaneous enemy and weapon slot
ordering, background effects, music envelopes, exact explosion presentation,
and complete player and camera state during capture and release. No verified
whole-scene movie is claimed.
