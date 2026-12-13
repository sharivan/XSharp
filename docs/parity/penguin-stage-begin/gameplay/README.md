# Penguin Stage (begin) gameplay and object lifetime audit

Run the muted original-input replay from the repository root with the original
movie available locally. Choose a new output directory.

```powershell
python tools/parity/run_x1_penguin_begin_replay.py --movie "C:\Program Files\BizHawk\Movies\Penguin Stage (begin).bk2" --output "$env:TEMP/penguin-begin-check"
```

The comparison uses the retained Rev 1 WRAM sample in ../native and the
imported X1 stage 08. The movie and level use distinct US revisions, identified
in report.json. The host initializes X, camera and RNG once at frame 158.
No original actor state is injected, no update is held, and no per-frame
correction is applied. Frames 159 through 991 match X/Y, VX/VY including
fractional residues, camera XY, HP and RNG on all 833 input results.
Pre-spawn startup, all animation states, rendered pixels and audio are outside
that claim. The original reference came from BSNESv115+ and was reused offline.

## Contact evidence

* The first two ordinary shots hit Ray Bit at 211 and 216. Slots 1228 and
  1268 are free on 212 and 217. Small effects 09 persist separately.
* Ordinary full shot 03 tracks X horizontally through frame 332. It destroys
  both upper logs at 338, hits the lumberjack at 342 and retires at 351.
  Releasing ordinary shot slots permits the shot at 348. The lumberjack dies
  at 365 while the root remains allocated through 510. New logs enter at
  381 and 397. At 404 the rising log pushes X right by two integer pixels.
  The signed contact uses 81:B2B6, 84:9C0E and the narrow 86:C0CE record in
  the retained Axe Max and capsule source packets. The actor uses X's hurtbox,
  distinct from the wider world probes. Full rider and wall-flag parity is open.
* Bomb Been at (570,1091) is admitted at camera X=288 on frame 358, becomes
  active at 359 and retires at 401. The earlier proximity path admitted it at
  366. Ray Bit at (881,1139) initializes on 555 and takes damage on 556.
* Strict X1 uses the center sample for downhill speed at 423, 463 and 482.
  Slope landings at 641 and 677 preserve the incoming fraction and falling
  velocity until the next update. The trailing support at 830..831 keeps the
  previous downhill speed for the jump at 832. Other profiles need separate
  evidence before sharing these timing changes.

## Reading actor-lifetimes.json

The audit tracks post-update WRAM allocations in the X1 enemy, shot, child,
item and small effect pools and corresponding live or queued XSharp sprites.
Spawn means first allocated frame. Active means the first initialized frame.
Despawn means the first frame absent, including removal requests in XSharp.
Null boundaries are unobserved. A slot reused with another type starts a new
record. Reuse of the same type within a single frame can be invisible.
First/last inside compare integer origins against each camera independently.
They do not establish sprite visibility or distinguish every offscreen interval.

Placed enemies match by class and initial position. The remaining metrics
compare counts by type and frame, including duplicate simultaneous events.
The host's separate lumberjack and trunk hurtboxes have no extra native slots.
Unclassified host objects are listed separately. The snapshot archive retains
the fields used by the assertions. All 11 placed enemies spawn, activate and
depart on the same frames. The mapped sample has 81/81 matching allocations,
81/81 activations and 79/79 retirements. The first Axe Max update creates
each pile (base and two logs) at 293 and 620. The parts become active at
294 and 621. Recovery pickup removals now include 441, 452, 572 and 645.

## Projectile and effect timing

X1 USA $82:80B4 tests the integer projectile origin against camera-relative
intervals [-32,288) and [-16,240) at 256 by 224. $81:A287 frees a normal
shot immediately after motion. $83:8C88 schedules a full charge for removal
by $83:8D29 on the following update without another displacement. At 567
the normal shot reaches exactly 288 relative to the previous camera thanks
to the retained half pixel in slot $1268. The full shots leave at 562 and 840.

The two logs meet the full charge exactly at their left edge (968) on
frame 682. Inclusive collision runs before regeneration so both explosions
are allocated and activated on that frame. Bomb Been likewise checks shots
after motion and before effect initialization, including the kill at 401.

All five tracked recovery drops match both coordinates to 1/256 pixel.
The X1 pool at $1628 has 16 slots of 48 bytes and retains fractional
coordinates on reuse. The first ground contact still integrates motion
before the settling update at $81:DF70. Collection retires the item on
the following update. $81:DF11 and $82:E3A5 initialize upward speed $02F5 and gravity
$37. In the capture the item in $1658 rises from 1137 at 422, reaches
1118.16015625 at 436, enters collection at 451 and disappears at 452.

## Recovery drop alignment

The X1 USA health and ammo initializers at $81:DEB3 and $82:E347
select centered records at $86:D89B (small, radius 4) or $86:D8A5
(large, radius 6). These offsets belong to the item center. The shared
X Weapons frames use a bottom anchor. Under X1 recovery motion only,
the animation origin moves down by the radius, leaving the original
world origin, fractional position and settling clock unchanged.

Run LevelSmoke with `--penguin 0 --demo-strict-x1 --penguin-drops`.
The test moves the camera to the cave and uses the Batton Bone row 1
drop factory with four RNG seeds. It checks contact bounds and sprite
alignment during 80 updates. On the flat floor at X=1926 the large
health sprite used to end at Y=1433. Both sizes now end at Y=1439.
The smoke isolates the drop after allocation, without replaying the kill.

## Bomb Been and reused slots

The original enemy record at $0EE8 ends Ray Bit at frame 420 with position
559.5,1137.75. The camera event at 641 writes only integer coordinates,
leaving Bomb Been at 1010.5,1059.75. Its hover at 898,1059.75 lasts through
794. Starting from whole pixels instead retires it one frame early. The
last flyer resumes motion at 977 and retires after moving on 981. With
original slots enabled, X1 camera events share the first-free enemy pool
with other reviewed X1 actors. The placement stays unchanged for re-entry.

The frame checks compare active flags and full coordinates of Ray Bit,
Bomb Been and its bombs throughout the capture. Seven bombs appear at
632, 656, 757, 781, 888, 912 and 960. Five leave at 783, 807, 823, 925
and 979. The two remaining lifetimes extend past the last sample.

X1 USA $82:8C4C..8D99 dispatches projectile $0B. Its $86:C111 descriptor
has terrain offsets (0,2), half-extents (4,4) and inset 3. Speed magnitudes
at $86:C11F are 0.5, 1.5 and 3 pixels per update. Free flight integrates
gravity before testing $82:806E and resolving terrain through $84:91BE.
The floor and wall phases probe support at +12 Y or signed 8 X and
detonate on a value below $34 or after 40+20+10+10 updates. The blast
keeps the projectile slot for 42 updates in the capture. XSharp uses a
separate visual helper, excluded from the mapped pool. The film shows
floor contacts and does not establish wall attachment or blast damage.

## Continuity into the cave

The final 8192 decompressed bytes of `../native/scene.bin.gz` match the
initial low WRAM in `Penguin Stage (entering the cave).bk2` (2838 inputs).
For this specific BSNESv115+ snapshot, decompress the ZIP member
`Core.bin.zst` with Zstandard and compare bytes [192584, 200776).
This verifies only low WRAM at the boundary. It does not establish the
subsequent event times or the full emulator state.

- Movie SHA-256 `01cce25637469e648859d1370aefa7f3320c503441d8dd8e14ead6d09e38ad66`
- Low WRAM SHA-256 `e41bc4b2ed107c0aad787e0d2195cf98b502feb328bd0f1da1c23e31ebe072ed`
