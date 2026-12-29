# B72 • X3 camera events from the moving scanner

The X3 scanner explains every late change of camera limits on the six
Catfish paths. A full list of rectangles gives an early contact at
Begin 640. The native order admits that entry at the end of 640 and
first applies its command at 641.

## One state per recording

The [CPU check](../../../tools/parity/test_x3_catfish_locks.py) extends
[primary follow](../native-x3-catfish-camera/README.md) by deriving the
requests. The starting low WRAM sample is Begin 239 or sample zero of
the other recording. The pinned stage 05 directory is rebuilt privately.
The links at +$0C of the initially occupied type 2 slots mark claimed
rows. The remaining inputs are the measured player path and logic clock,
$1F2A and $1F2B for event and camera gating, and two capsule call sites.
The Climb visits to $13:C177 on 920 and $05:C9E4 on 1313 save and
restore four limit words through $7F:F000. Both run before follow.
The subsequent scroll, limit values and type 2 slots are outputs.

In each of 11,162 admitted updates the primary pass precedes $00:DA23,
which precedes the scanner at $00:DE3A. For all 11,210 samples including
48 holds, all 256 bytes at $1D18–1E17 agree. So do player and camera
history, scroll, requested and effective limits. The scanner handles
other admission types too. This isolated slice does not advance those
actors or establish sustained occupancy in those other pools.

| Recording | Lock visits | Initialized | Contacts | Command writes | Released locks | Type 2 allocation calls |
|---|---:|---:|---:|---:|---:|---:|
| Begin | 1,574 | 8 | 542 | 1,084 | 6 | 8 |
| Climb | 2,792 | 6 | 371 | 878 | 9 | 7 |
| Heart | 1,440 | 2 | 175 | 339 | 0 | 3 |
| Neons | 2,749 | 14 | 563 | 1,095 | 13 | 16 |
| Frost Shield | 0 | 0 | 0 | 0 | 0 | 14 |
| Tornado Fang | 629 | 0 | 0 | 0 | 3 | 3 |
| Total | 9,184 | 30 | 1,651 | 3,396 | 31 | 51 |

A contact is a visit to $03:DDCE. One contact can write several words
at $03:DDE9 and repeat the previous values. Only 16 passes change the
requests, six in Begin, two each in Climb and Heart and six in Neons.
$02:D88D also handles siblings with event IDs $04, $15, $17 and $18.

## First difference and exit

The negative control decodes the [camera commands](../../../tools/parity/native_camera_locks.py)
independently and also applies rectangles containing the player without
a matching slot eligible on entry. There are 29 extra contacts.

| Recording | Samples | Parameter | First eligible pass | Effect on requests |
|---|---|---:|---:|---|
| Begin | 640 | $02 | 641 | Minimum X 768 instead of 256 on 640 |
| Climb | 381 | $11 | 382 | Same values |
| Climb | 653–678 | $14 | 679 | Same values |
| Neons | 255 | $0A | 256 | Same values |

At Begin 640 the player is at (1537, 2696). X scroll crosses 1408
from 1405 to 1409. The column supplies parameters $03 and $02 to
$1D18 and $1D28 with row links $FB24 and $FB29. Both states are
zero at publication. The pass at 641 sets state two, caches $E997
and $E98C and writes the limits for $02. Both request controls then
agree through the end. This example isolates the consequence of
ignoring residence. It makes no finding about the pictured X2 door.

## Controlled boundaries

The [ROM probes](../../../tools/parity/test_x3_camera_rectangles.py)
enter the mirrored $80:DA23 scheduler with M=X=8 and DB=$06.
A nonzero mask admits only status bit 7. Row allocation tests the full
status and state word, so state two alone still consumes capacity.
Replaying the same exposed column after freeing one and then two slots
confirms that a failed reservation leaves its marker available.

With DB=$03 the resident path uses integer player words, admits left
and top and excludes right and bottom. Two overlapping stage 01 records
at (1600, 576) give maximum X 2048 or 1536 according to the later slot.
The left word 1280 survives both orders. After command processing,
$03:DDF3 retires a region when right or bottom lies below scroll minus
64, or when left or top reaches scroll plus 320. The probes straddle
all four exact thresholds and check $02:D917 clearing the linked marker.
The signed tests here use ordinary stage coordinates.

From the repository root with `XSHARP_TEST_ROM_X3` set locally, run

```sh
PYTHONPATH=tools/parity python -B -m unittest test_x3_camera_rectangles
```

Set `XSHARP_TEST_X3_CAPTURES` to the private recording root and add
`test_x3_catfish_locks` for the continuous test. No recordings or game
data are required in source control.
