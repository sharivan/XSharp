# Hanged Reploid damage zones and surviving head

The X2 USA ROM (SHA1 `637079014421563283CDED6AEAA0604597B2E33C`)
selects separate support, head and torso weapon receivers. A torso hit leaves the
head suspended. A head hit leaves a falling headless body. Hitting the support
releases the intact actor or the surviving head. These are dismemberment branches;
the earlier description of `$01:C0EE` as a parasite-infection branch was wrong.

The dispatch table at `$01:BE45` is ordered `BE4F, BE9A, BF3C, C08D, C0EE`.
In particular, state 6 is the headless body and state 8 is the surviving head.
The collision descriptor order is support (`C2E0`), head (`C2EA`), torso (`C2F4`),
whole actor (`C2FE`). Addresses and hashes are in [the source record](hanged-reploid-source.json).

The head watches X, chooses horizontal facing there, and starts selector 8 when
the horizontal distance is below 48 pixels. Its animation event `$40` allocates
projectile 03. This does not emit a launch sound. The shot starts at an integer
owner offset of (+/-5,-5), preserves the allocated slot fractions, travels at
(+/-1,+2) pixels/update, and uses selector 9. Terrain contact snaps its position,
selects impact animation 10 and queues common command `$41`. Damage during the
impact uses the animation event flags before advancing the animation cursor.
The torso explosion queues `$23`; its next update emits five fragments with
subtypes `98,97,96,95,94`, using the original group 0D fragment poses.

## Evidence and checks

`MMX2_HangedReploid_DamageCapture.lua` loads an initialized native Stage Select,
selects Morph Moth, traverses the opening with Right/B, fires one ordinary Y shot,
and approaches with normal movement. It does not write actor, camera, VRAM or
palette state. The retained capture contains 733 active body records, 570 active
projectile records, 12 projectile allocations and 12 impact sound requests.

Pure controller tests compare the recorded position, velocity, HP, state, step,
animation address/timer/frame/flags and facing for the body, and position/state/
animation for the projectile. Supplied inputs are recorded player X, native tick
cadence, the accepted torso hit and the native flat-floor impact update. The
previous 1,013-record intact release/hop fixture continues to match.

These fixtures do not prove full-game collision, weapon-slot timing, global RNG,
camera or stage parity. Support graphics/allocation, native weapon/drop tables,
slope/region physics and complete native scheduling remain pending. The engine
weapon adapter queues accepted overlaps and preserves its notification path;
its transient dismemberment marker does not kill the surviving entity.

The full suite has 2,472 passing tests, 24 skipped and the same 25 existing failures
as before this milestone. The suite is not green. The DX9 imported-stage check passes explicit real-weapon torso/head receivers,
five fragment sprites, the red diagonal projectile, cached impact and explosion
cues, no gameplay audio loading, and a 180-update body/projectile/RNG/cue state
replay. The test positions its weapon for receiver checks; it is not an ordinary-
input paired-stage reproduction.

## Intact release and defeat in Moth

The X2 US capture `Moth Stage (begin with neons).bk2` supplies
consecutive low WRAM samples. The stored weapon in $10D8 can overlap
the support before its damage is enabled. $01:BE9A checks the hanging
zones before motion. $01:BF3C checks the released body after motion.
For the actor in $0D58 the support releases at 437, the body takes
its initial 8 HP at 438, and the lethal contact enters routine 4 at 442.

- At 443 $01:C27B calls $08:E0F0 for effect $02 and then $08:DFF5
  with row zero. The weights at $06:B096 are BF 28 00 18 00 01 00 00.
  The jump table at $08:E00D selects no item, small health, small
  ammo or a life for this row. The draw advances RNG to $79B9.
- At 444 $01:C291 decrements a counter initially set to 7.
  The list at $01:C2BD emits six fragments ($99 through $94).
  The separate surviving-head path still emits five. $01:F068
  masks the high bit before indexing $06:EB38. Subtype $99 selects
  animation 6 at $06:EB9C. Two draws per allocated fragment leave
  RNG at $2F44 in this recording.

The integration test checks ordering, fragment IDs and both RNG
values. The continuous movie test also checks the weapon position
and body release against the capture. This does not verify every
fragment pixel, slot or subsequent enemy action.

## Moth arm shot and support collision

After initialization, $01:BE9A advances the sway before $01:BEE4
checks the support via $01:C298 and $08:D79A. At sample 483 the second
arm shot uses X's updated attachment ($2A:C218 calling $01:892B).
The core begins at (729,795). Satellites use its integer coordinates.

$08:D7AC checks occupancy and byte +30. A satellite retained offscreen
by $2A:C402 can still hit the support. At sample 530 a satellite at
(942,814) hits the support near X=929. $08:DB19 increments +30 only
if the target survives. The lethal branch requests routine 06, then
the trail resumes with a new timer at 532. It releases the slot at
562 and charging resumes at 563. The controller comparison checks
the three weapon actors and the affected support. Reused slot fractions
require the original slot allocator. The ordinary allocator starts the
second support at integer Y instead of the captured half-pixel offset.

At 444 the previous occupant leaves $80 in the fractional Y byte at
$0D5F. Camera admission at 527 reuses $0D58 with Y=848.5. At 528
post-spawn initialization must preserve this origin. Restoring the
integer map placement at that point lost the fraction for one update.
The placement itself stays unchanged for future camera admissions.

## Native sound assets

Common command `$41` is now named `Hanged Reploid Projectile Impact`. The extractor
renames its clip and individual `.clip.json` together and updates bank/cache
references. The original-to-semantic map remains in `docs/native-audio-renames.json`.
No audio was re-encoded for this naming update.
