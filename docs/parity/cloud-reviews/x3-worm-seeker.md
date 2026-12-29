# Worm Seeker-R in Neon Tiger

[Stage 08, event 49](../native-code/x3/x3-actor-27.md) places the head
at (2768,880). The room starts at (2560,768). The level does not place
the five links. Actor $27 creates them in separate enemy records.

## Control and attacks

| Video frame in the winning run | X3 USA behavior |
| --- | --- |
| 22495 | The closed door hands control to the room. $1F5F bit 0 closes the exit. Start the 60-count wait. |
| 22555 | Request tile set 03. $0040 stays busy through 22573. |
| 22575–22576 | Initialize the head at (224,16) relative to the room. X leaves action $1E on the following update. |
| 22584 | First submitted head. Later omissions clear the high bit of +$0E but retain the low contact bit. |
| 22590–22642 | Allocate the neck, then the four following segments at intervals of 13 updates. |
| 22677 | First two shots, at (176,67). Initialize on the next projectile dispatch. |
| 22711–22712 | Both shots report flags 6 at (147,191). OAM shows that position at the next video update. |
| 24273 | The head enters defeat. The links stop moving. |
| 24305–24365 | Start the audio fade and 60-visit freeze, then request the wait action. X holds (2762,943) despite held right. |
| 24954 | Visit 582 removes the remaining links and hides the head. |
| 25078–25124 | Visit 674. The palette finishes and the resource task completes while the logic clock stays still. Drop the item and release the door. |
| 25125 | X is back in action zero. |

$39:957E advances every other update and *writes* every update. The
writer wraps at 288 entries. The reader wraps before the next read.
Each ordinal has one chance to create its successor. $39:9615 allows
an upper-path sample to appear above the room. The lower path uses
the same winding table with the byte offset $B0. Both vertical paths
fire at index 48, and only the upper winding launches at 51 and 239.

The head uses receiver $21. Ordinary and dash pellets take 3 and 5 HP.
The 96-count color flash allows another hit. Links use $22 and reflect
those pellets. $07:FE67 uses receiver $02 and retains the fractions
and draw queue of the prior projectile owner. $04:C0E6 returns contact
bits without snapping the shot out of the floor. At (235,94) the right
edge touches a wall. After a center miss, $04:C241 leaves the zero flag
from the saved Y word. Both vertical corners are skipped unless Y is
zero. Correcting contacts and testing contacts therefore differ even
when comparing only their flags. On the first floor
bounce the first shot also reverses horizontal speed. The second uses
two shifts of the upward speed, 1984/256 becoming 1488/256 in this case.
The eighth impact sets mode 4. The next pass emits the effect and frees
the slot. The room defeat sequence follows the same shared worker as
[Hell Crusher](room-defeat.md) with the separate five-link bursts
from $39:954C and return track $1C.

## Draw order and evidence

All these images use OBJ priority 2. The head uses selector 4, the links
use 6, and the first projectile pair here inherited 4 and 2. The projectile
pass queues earlier than the enemy pass. Within a queue the earlier
submission wins. $02:D636 queues a pointer. Packing reads the coordinates
after movement, even for the shots that submit before moving. The next
video update publishes the list. During a held frame the previous OAM
must remain unchanged.

| Source | OAM frames, inclusive | Pieces checked in order | Held frames included |
| --- | --- | ---: | ---: |
| X falls, run 31 | 22576–23427 | 27,288 | 34 |
| X wins, run 55 | 22576–24955 | 58,834 | 100 |

The composite checks use unscaled 4 bpp tiles from VRAM and native RGB555
colors from CGRAM. The five transfers into $E000 are sampled at 22800,
22740, 22710, 22650 and 22980 respectively in run 31. The remaining
tiles start at $E600. The 21 managed images include the alternate
palette zero versions of the head and projectile.

The two controller routes start with a cold boot, continue through the
stage selector and branch from the same stage 08 approach. No gameplay
memory writes. BizHawk 2.11, BSNESv115+, muted 100% speed with zero
frame skip, 256 × 224. Each interval matched the pause-after-each-step
control run on every video frame, including repeats. The SHA-256 columns
cover pad rows, domain rows in WRAM/VRAM/CGRAM/OAM/APURAM order, then
the concatenated RGBA buffers.

| Inclusive frame interval | Pad | Domains | RGBA |
| --- | --- | --- | --- |
| 22201–23700 | `21a9d4613b220ff51439ebe524539f2ad8af33cd50d1b9df826985a54eccd874` | `b7919d76ba59a412f9323126a81f43a35cd01ba94975f96798d03e3a54edb7df` | `9c70c73e00e31c071f018e64e2cc44c72dac9f701e01caf6baf876e0293a8e48` |
| 22201–25200 | `6fb58d4f0c700a5bfc4ea0effe6d7ed241a4e34fec48a7cbabe9317399403fc8` | `fa5ead5272e787e882738642b42bd439b69f20586358b169cb92700f141d4a0c` | `b655eea4798fe3232510e2be2552f551f1d47919849ef1b07a5b5607f52fc641` |

## Regressions

* [Controller and graphics tests](../../../XSharp.Tests/X3WormSeekerTests.cs)
  use the packaged transfers and a headless room. The trajectory digest
  covers visits 22576–24272, all six integer positions, logical and draw
  flags, ordinals in slot order, image, direction, selector, trail indices
  and path decisions. The isolated enemy pass uses a single seed (525)
  to select the recorded path. It does not exercise the global RNG order,
  player inputs or damage during that trajectory test.
* [Native probes and PPU checks](../../../tools/parity/test_x3_worm_seeker.py)
  use `XSHARP_TEST_ROM_X3`. The optional `XSHARP_TEST_NEON_TIGER` points
  at the private exports containing `tiger31` and `tiger55`. They store
  the first 8192 WRAM bytes, 624 bytes beginning at $7F:CD90 as TRAIL,
  CGRAM, OAM and every thirtieth VRAM buffer as `frame-domain.bin`.
  The CPU sweep, BSNES export and engine have the same trajectory digest.
  [Room scheduling](../../../tools/parity/test_x3_miniboss_defeat.py)
  also checks the five burst services, drop and slot release.
* [Door smoke](../../../tests/XSharp.LevelSmoke/RoomDoorSmoke.cs) allows
  the first damageable pose to enter the aperture before the supplied hit.
  The timed assertion is in engine visits. A Windows LevelSandbox playthrough
  and whole-movie parity remain unverified.
