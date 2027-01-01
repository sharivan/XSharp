# P04 X3 object transfers before the camera pass

The continuous replay starts the transfer gate with the table and
image cached by the saved display. It then derives each request from
the high-level player, the weapon pool in slot order and the capsule
controller. Before timing a display, it checks the cache, the pose
budget at $1F38, the cursor at $A4 and each active 16-bit length at
$0503 + 8i against the original actor pass. The checked values replace
the observed inputs. Stale lengths beyond the cursor have no effect.

| Route | Actor visits | Player packets | Weapon packets | Font packets | Bytes |
| --- | ---: | ---: | ---: | ---: | ---: |
| Heart Tank | 481 | 159 | 19 | 0 | 66,848 |
| Neons | 701 | 347 | 47 | 0 | 147,808 |
| Climb | 1,355 | 558 | 64 | 1 | 232,288 |
| Total | 2,537 | 1,064 | 130 | 1 | 446,944 |

* $04:8090 compares the low table byte and the transfer image.
  The arm sheet selects $CE45 or $D334. $04:BCF1 discards half a
  32-byte unit **per packet** and adds the result to a byte. The
  transfer still carries all its bytes. A zero budget initially failed
  at inputs 5, 6 and 8 respectively, each requiring 33 units.
* $01:8979 binds the medium shot on both creation and entry to
  motion. $01:8FF4 waits for a full shot's first animation cell.
  During impact the upload can run before the next animation step.
  $01:C2ED binds the shared orbit image once for three readers.
* A first attempt using only submitted sprites missed the medium shot
  at Neons 560 and the full shot at climb 862. $01:89F2 and $01:9067
  still lead to $04:BCA2, adding 14 and 11 units respectively on the
  way out. Checking the occupied weapon slots preserves both final
  transfers without adding visible submissions.
* At climb 965 the font gate at $02:F9F5 observes zero pose units.
  $02:FA00 calls $00:872F with offset $0E, appending 2,304 bytes
  through the general directory while leaving $1F38 alone.

The check establishes the logical lengths and their order for these
visits. It does not verify the DMA payload or the external response to
a queued command. Actor entry timing and HDMA bus widths still use the
separate controls described in the camera sequence review.
