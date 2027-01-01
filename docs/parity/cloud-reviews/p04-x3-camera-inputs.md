# P04 X3 camera visits with independent actor inputs

Each visit gets a new, zeroed 8 KiB target. The measured actor
snapshot stays on the assertion side of the test. The post, scan,
meters, sprite lists, dialogue and transfer paths receive the new
target. The saved stage and stack base come from the initial load.
The dispatcher writes its active return $998B and the running task
state. The comparison rejects unexpected activity on idle paths.
A synthetic control puts an unreported partial request and a stale
second slot byte in the reference. Neither appears in the target.

The first run without inherited bytes diverged at Heart Tank 114,
Neons 100 and climb 71. It exposed two missing inputs.

* $02:D832 tests **both** bytes of a slot. Before each scan the
  test uses current pool owners, excluding placements newly admitted
  by that scan. It checks the occupied predicate on all 87 slots.
  The synthetic second byte must count as occupied even when the
  first byte is zero. The clock needs the predicate only.
* $00:A2FA first checks $1F4F, then bit 0 of $0A56. The heart
  controller holds the former at six. $13:C16A claims it for the
  capsule and $02:FCD6 transfers it to the window. $02:FB92 returns
  it before cleanup and $05:CA07 releases it one visit after the
  player. The firing action owns the latter until $04:9CF9 clears
  it. The supported paths have no unlocked menu request.

| Route | Slots checked | Occupied | Scene locks | Arm locks |
| --- | ---: | ---: | ---: | ---: |
| Heart Tank | 41,847 | 3,745 | 89 | 1 |
| Neons | 60,987 | 6,092 | 0 | 38 |
| Climb | 117,885 | 11,070 | 394 | 60 |
| Total | 220,719 | 20,907 | 483 | 99 |

After both repairs the climb still lacked the 24-byte queue cursor
at input 1001. During dialogue 18 visits have three pose packets
each. Publishing the actor queue before visiting the small window
preserves these packets. The font, if requested, appends at the
current cursor. All active lengths are still checked after the window.

This separates the input bytes for the camera and subsequent work
from the per-visit measurements. The saved start, original controller
sequence and stage resources remain initial inputs. The actor CPU
duration before the camera and the dialogue bus widths still come
from separate timing measurements. The ready port response is a
separate condition. The result does not certify autonomous timing
of the entire stage.
