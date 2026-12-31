# REX-2000 in the first Doppler stage

Stage $0A, X3 US. The native event at $3C:F34A selects $51/00.
Previously the X3 registry declined that selector. The other X3 stages,
other subtypes and an installation without the enemy module retain
their existing paths. The gate and its three writers are allocated by
the body program. They have no independent placement aliases.

## Room and timer

* $3C:CB29 adjusts the right camera bound. The left edge and vertical
  interval remain owned by the active room. The approach changes from
  travel to the handoff once the unsigned horizontal comparison succeeds.
  During the partner's entry, the fixed controller can keep moving even
  when the ordinary records are restricted.
* The handoff reads $1FB2 bit 6. The saber flag and Vile's story flags
  have no part in that decision. Old session records omit the new field
  and load with Zero available. An imported X3 state can select the
  alternate branch without changing either weapon ownership or the
  project's persistent configuration.
* Each $3E timer publishes independently. The body runs before the three
  writers in the ordinary slot order. A change from the last writer
  becomes visible to the next body scan. $3C:CB47 checks the timeout
  only when that scan has not received a hit. The restricted fixed
  controller can end its hold on the first offscreen submission.
* The two branches of $08:B5F2 do not start flight together. The
  straight projectile integrates on creation. The guided one consumes
  an initialization pass, then makes at most four steering decisions.
  Both use the ordinary projectile pool. The shared 32-direction
  selector keeps the existing Meta Capsule component table.
* The gate can leave quietly or emit four pieces on destruction. The
  latter path also submits the four small explosions. Neither path
  treats the remaining writer records as a replacement body.

## Door, first conversation and pilot color

The USA event at (2552, 567) is item $07 with parameter $43. At $01:E13B
and $01:E169, bit 6 suppresses the initial panel and the opening wait.
$01:E182 still posts the crossing on the following item visit. There is
one closing panel with assembly $1B. Its $3F:ABA7 script matches the X2
$2F:C8B4 clock. The two panels in the standard atlas occupy separate
16-pixel columns. Only the destination column is visible in this room.

The original reference uses BizHawk 2.11, BSNESv115+ and the supplied
USA revision. The setup selects the first Doppler stage at load, then
places the camera and airborne player before the entrance. It selects
object set 3 and palette set 1, as on the approach through the resource
trigger. At the end of setup, only the recorded controller changes.
This isolates the room from the preceding route.

| Presentation | Result |
| --- | --- |
| 1246–1248 | X advances from 2532 + 40/256 to 2533 + 160/256. Item $1518 switches from $02 to $04 to $06. Stored VX changes from 376 to 116 on $06. |
| 1249–1250 | Scroll 2306, then 2309. X reaches 2534 + 20/256, then 2534 + 136/256. |
| 1365–1366 | The scroll reaches 2560 before the last step to 2587 + 24/256. Closing starts. |
| 1397–1398 | Ground contact at Y 687 precedes the grounded wait substate. |
| 1447–1448 | The 82nd closing image is followed by release, restored VX and the first $3C:CA25 visit. X remains at rest. REX starts at (2848, 672). |
| 1749 | There is an attachment visit and no body visit. The 319th half-pixel step occurs at 1768. |
| 1770, 1786, 1794 | Zero falls at (2752, 512), lands at Y 679, then requests the first message. |
| 2226–2227, 2293 | Zero turns, starts running, then leaves the input hold. |
| 2315–2375 | A shot brings HP from 32 to 29. The flash counter starts at 60 and reaches zero. |

At $01:D3B2 the pilot copies the body's attribute. Two increments
advance the OBJ selector one row. Body and pilot use rows 4 and 5
($0C:EE08 and $0C:EE28), switching to 0 and 1 on a damage flash
($0C:B100 and $0C:A400). Zero uses 6 ($0C:B580). The packaged tests
inspect the palette submitted for the pilot as well as the selectors.

Run `tools/parity/linux_x3_rex.py` once each in `normal` and `paused`
mode with a new output folder named for the mode, `--emulator` pointing
to EmuHawk.exe, `--rom` to the supplied image and `--cx4` to firmware.
Keep the inputs and dumps private. Run `compare normal --paused paused`
from their parent folder or set `XSHARP_TEST_X3_REX` to that parent
and run `tools/parity/test_linux_x3_rex.py`. The pair covers all 1281
presentations from 1180 to 2460 at normal speed without audio output or
frame skipping. The two runs agreed on RGBA, WRAM, VRAM, CGRAM, OAM,
APURAM, raw records and hook visits. The optional test pins their
digests. XSharp regression tests compare controller visits. This does
not assert a complete movie match or reproduce BSNES scheduling stalls.

### Pilot occlusion and the first message

The X3 body and pilot both queue at 6. The enemy slot precedes the
small effect in OAM, so a nontransparent chassis pixel hides the pilot.
Zero queues at 0 and covers both. Previously the pilot could cover the
hatch, even with the right ink and color selectors.

The gate in a later slot runs $3C:B369 in the scan that created it.
If allocation reuses a slot below the owner, that slot waits for the
next scan. Each of the three writers starts at 300 before it can
decrement. The first terrain write sets the vertical shake. Visit 1748
contains the body pass and 1749 contains the pilot pass at the same
pair of clocks. Both output images are checked.

On the first message request $1F38 still holds $21 from Zero's landing.
The font request at $02:F9F5 waits one fixed pass. The transfer clears
on 1795, the window initializes on 1796 and opens on 1797. The dialog
slot $1838 is reused by a movement effect after the window closes.
The comparison checks the effect and message IDs before sampling its
dimensions. On 2304, X accepts Jump and Shot during a fall next to
the left wall. $04:A786 retains the wall in +$4F while the shot still
faces right. $04:8858 restores the wall facing on the next visit.

`RexEntranceMatchesRoomClocksAndCompositedActorsThroughFirstDamage`
starts with the packaged door approach and aligns the two X3 counters
once, on admission. The input sequence continues through the first hit
and the end of recovery without intervening state writes. For the 927
completed updates from 1448 through 2375, it compares the controllers,
stored fractions, velocity, HP, recovery, terrain and window clocks,
scroll and the renderer's submitted 256 by 224 actor plane. Each update
contributes both the original nonzero texture indices and the resolved
colors in draw order. Native BGRA uses the same 5-bit expansion as the
packaged palettes.

The independent recordings now retain the OBJ tile bank alongside the
existing domain hashes. For all 928 presentations following these visits,
the checker decodes the OAM, palette, VRAM and scanline limits. It checks
3,079,260 exposed chassis pixels, 96,492 pilot pixels and 435,138 Zero
pixels against the video buffer. The window covers 129,748 samples and
other sprites account for 20. Only the finished dispatch contributes to
the managed actor digest. This comparison covers the three actors and
their overlap.

The two Doppler I scenes share the [standard door and message check](x3-godkarmachine-introduction.md#which-image-is-compared).
The room entrance uses the same 82 closing visits as the officers' room.
At 1366, the panel has a position but no visible tiles. At 1367–1381,
the two edges contain 96 opaque samples at each presentation. The
comparison covers 49,056 panel samples before the health bar obscures
part of the left edge. During the first dialogue, the visible window
contributes 5,954,656 samples over 426 presentations, including 145,267
colored pixels of lettering and the page marker. The packaged test
checks the rendered texture against the original video at five bits per
component. The camera, background layers and Windows graphics driver
are outside this pixel check. Older recordings without `obj.bin` still
verify the clocks and the full emulator video pair.

## Reproduction and limits

The managed controls are RexControlTests, RexStageTests and
LadderGapPhysicsTests for the saved flag. The packaged stage test seeds
a completed entry transfer, admits the 32-HP body and 48-HP gate,
checks the three distinct timer records, and continues through the
partner's release. The controller tests compare the restricted actor,
all three timers, both shot trajectories and the earlier body scan.

The local CPU checks run with an authorized X3 image in
`XSHARP_TEST_ROM_X3`. Run
`python tools/parity/test_x3_rex_events.py --complete` and
`python tools/parity/test_x3_rex_window.py`. The long enemy-only
history keeps projectile allocations occupied. Its attack-attempt and
full-pool results describe that controlled history, not an uninterrupted
playthrough. It observes the body enter the timeout path on visit 2101
and release on 2222. The independent helper and camera studies do not
certify a complete raster, captured controller inputs or all player
and entity states from level start.

StageEffectResources.targets builds three optional object banks and the two pilot rows in
XSharp.Enemies.X3. The banks, their extracted images, comparison streams
and local emulator state remain outside the repository.
