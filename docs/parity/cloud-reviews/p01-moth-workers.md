# P01 • Which Moth workers resume and which restart

On X2 USA, **95 decoder suspensions preserve a player update**.
The only missing player calls after READY are still Neons 484 and
491. The two normal-speed captures and their individually advanced
counterparts agree through inputs 917 and 797. These are observations
of the original code. [The continuous CPU model through 495](p01-moth-gameplay.md)
and [the first switch](p01-moth-switch.md) are separate checks.

## Counts per mode

The three rows per route overlap. Idle counts saved $8100 or $8103.
Retained counts negative decoder polls that hand over a new post.
Blocked counts vectors with an earlier post still outstanding. These
three columns partition each range. The first 23 blocked entries
belong to the interrupted transfer before READY. Port counts exclude
the initial synchronization row. The original [495-display
receipt](p01-moth-entry.md) includes that row.

| Range | $CEA4 | Idle | Retained | Blocked | CPU hooks | Writes | DMA starts | DMA bytes |
|---|---:|---:|---:|---:|---:|---:|---:|---:|
| Neons 1–917 | 727 | 827 | 65 | 25 | 31,396 | 24,684 | 2,358 | 719,440 |
| Neons 189–917 | 727 | 662 | 65 | 2 | 28,106 | 22,350 | 2,193 | 629,680 |
| Neons 496–917 | 422 | 359 | 63 | 0 | 18,220 | 11,432 | 1,047 | 353,952 |
| Burner 1–797 | 609 | 744 | 30 | 23 | 24,357 | 21,311 | 2,084 | 637,488 |
| Burner 189–797 | 609 | 579 | 30 | 0 | 21,067 | 18,977 | 1,919 | 547,728 |
| Burner 496–797 | 302 | 281 | 21 | 0 | 10,933 | 7,754 | 715 | 250,736 |

The collector checks 918 low-WRAM samples and 38 image checkpoints
for Neons, 798 and 34 for Burner. It also checks the five memory
domains at each image checkpoint and compares both streams of
monitored writes. Each mode reported one Waterbox hash warning
and two X11 BadMatch diagnostics. The comparisons include actual
decoded RGBA and PNG digests. There is no XSharp screen comparison.

| Transfer list | Neons starts / bytes | Burner starts / bytes |
|---|---:|---:|
| oam | 892 / 485,248 | 774 / 421,056 |
| full | 66 / 33,792 | 74 / 37,888 |
| partial | 264 / 25,344 | 161 / 15,456 |
| general | 374 / 138,944 | 323 / 126,976 |
| tiles | 762 / 36,112 | 752 / 36,112 |

## Required task order

* The [scheduler](../native-code/x2/x2-boot-scheduler.md) tests
  $0030+X in slots zero through five. State 1 starts with the stack
  at +6. State 2 decrements the byte at +1 and resumes on zero
  with the stack at +4. The final slot is different. $00:812B
  (file $00012B) clears $09CE before that dispatch. State 1 starts
  a fresh decoder, states above 1 restore it without decrement.
* Of 3,916 Neons and 1,574 Burner visits to $00:8186, 65 and 30
  see a negative post. The [yield](../native-code/x2/x2-shared-0081bd.md)
  at $00:819D (file $00019D) returns to $80F8 with S=$02B5,
  M16/X8. The post survives through admission and the player
  call. Slot six resumes after the clear at $8156 with S=$02BA,
  M8/X16. All 95 returns use this order.
* The [slot-one producer](../native-code/x2/x2-service-00da22.md)
  starts at $00:AD38 (file $002D38). The first Neons entry at
  491 runs after the interrupted slot zero finally yields. The
  pending producer is replaced twice, on 506 and 548. The selector
  changes from $0C to $00 and back. Each fresh jump uses S=$017F.
  A saved S=$0174 may remain in $0044. The new jump does not
  execute the old RTS. Burner starts once at 484. The final
  producer exits are Neons 584 and Burner 527.
* The [decoder](../native-code/x2/x2-resource-worker.md) finishes
  eleven times on Neons and four on Burner. A completed decoder
  does not imply a completed producer. On Neons 505 it finishes
  with the producer still waiting. The next fresh dispatch
  replaces the pending producer before it consumes the result.

## Why the same producer can yield four ways

$00:ADCE calls $815F after saving DB=$2A and installing DB=$06.
Read the saved return word of the outer JSR at S+9. The first two
paths use S=$0174. The descriptor builder adds eight bytes of
stack depth and yields at S=$016C. Each cell below counts outgoing
suspensions and observed returns on that stack.

| Call | Saved word | Reason | Neons out / back | Burner out / back |
|---|---|---|---:|---:|
| $AD72 | $AD74 | decoder | 76 / 74 | 34 / 34 |
| $ADB7 | $ADB9 | record | 9 / 9 | 4 / 4 |
| $AE58 | $AE5A | capacity | 2 / 2 | 1 / 1 |
| $AE6A | $AE6C | marker | 6 / 6 | 4 / 4 |

At RTS $00:8156, compare P after PLP, PLY and PLX. Saved P is at
S+1, Y at S+2, X at S+4, the inner return $ADD0 at S+6 and the
bank at S+8. Word PLX sets N/Z last. On Neons 564 and Burner 525,
X=0 turns the saved $25 into $27. The other flags survive.

### Capacity and the one-byte marker

At $00:AE51 (file $002E51) with DB=$2A, M8/X16, compare the old
$1F38 to $40 before charging. At $AE88 store the sum of the
old value and the descriptor count shifted right once. Neons
526 and 562 accept 37+32=69. Burner 523 accepts 34+32=66.
The **next** descriptor then waits at $AE58. That wait preserves
Y. The cursor X reloads from $A4 once a resume reaches $AE60.

The $FF marker at $2A:Y is a second condition. $AE6A yields at
least once even with an empty budget. At $AE72 a high counter
branches back to the same wait. Only after it drops below 64
does the producer reload X and advance Y by one. The charges
above therefore give two successive waits at the same Y. The
table distinguishes the saved return word on each display.

| Route | Yield | Reason | End $1F38 | Resume |
|---|---:|---|---:|---:|
| Neons | 526 | capacity | 69 | 527 |
| Neons | 527 | marker | 40 | 528 |
| Neons | 528 | marker | 32 | 529 |
| Neons | 562 | capacity | 69 | 563 |
| Neons | 563 | marker | 0 | 564 |
| Neons | 564 | marker | 32 | 565 |
| Neons | 581 | marker | 32 | 582 |
| Neons | 582 | marker | 32 | 583 |
| Burner | 504 | marker | 32 | 505 |
| Burner | 505 | marker | 32 | 506 |
| Burner | 523 | capacity | 66 | 524 |
| Burner | 524 | marker | 0 | 525 |
| Burner | 525 | marker | 32 | 526 |

The [six CPU controls](../../../tools/parity/native_x2_moth_workers.py)
start at $AE51 with X=24. At $2A:FCA8 a starting budget of 63
accepts a 32-unit charge, giving 95. With 64 it yields, then
retries the same Y. At the marker $2A:FCAA the sequence of supplied
budgets 64, 64, 63, 64, 0 gives two capacity waits and two marker
waits. Varying the peer cursor by eight per pass returns X=56,
Y=$FCAB, A=32 at $AE88. The descriptor bytes come from the pinned
ROM. The peer budgets in this control are synthetic.

## A player call can still hold position

[The Heart Tank](../native-code/x2/x2-life-cycle.md) at item slot
$1518 provides a second test of task admission in both recordings.
Keep this separate from ordinary health pickups in B99. The first
pickup update already moved X before the item sets its seven gates.
The next **89** calls at $CEA4 all return with unchanged position.
The logic counter $09CC continues advancing on every one.

| Route | Item enters | First grant | Second grant | Gates clear | Motion resumes |
|---|---:|---:|---:|---:|---:|
| Neons | 686 | 770 | 774 | 775 | 776 |
| Burner | 610 | 694 | 698 | 699 | 700 |

The first row of item state has +$26=4 and +$27=80. At +80 the
state advances to step 4. Each fourth update grants a point.
Current and maximum HP at the end of a display go from 26 through
27 to 28. $1F25..2B are all 1 through +88, then clear at +89
while player state $0018 and acquisition byte $1F4F=6 remain.
On +90 the item retires, $1F4F clears and motion resumes. $09E6
is already 1 before pickup and remains 1 throughout these windows.

On Neons 776, Y in units of 1/256 pixel goes from 151,372 at
$CEA4 to 152,012 at $CEA8. At $CF49 it is 151,500, matching
the final sample. The later correction is exactly two pixels.
Use both checkpoints before attributing the difference to the
player routine. On Burner 700, X advances from 255,304 to
256,445 and stays there at $CF49. Y remains 151,499.

The [floor writer](../native-code/x2/x2-shared-02dcde.md#08d256)
is $08:D261 (file $045261). The [isolated CPU replay](../../../tools/parity/test_x2_moth_workers.py)
uses the preceding memory sample, current interrupt and movie
input. It checks the callback clocks from RTI through $CF49.
With D=0, DB=$06, X=$09D8 and M16/X16, $D256 masks $08 with
$007F, adds the player's integer Y and subtracts $00. On Neons,
593 + 0 − 2 gives 591. The STA writes only $09E0..E1, preserving
fraction $CC in $09DF. On Burner, 591 + 6 − 6 leaves 591 with
fraction $CB. After SEP #$20, $D265 clears player +$2F.
This trace isolates the store without assuming all later actor
and camera states match.

## How to check

Use Python 3.14. Run the [collector](../../../tools/parity/linux_x2_moth_full.py)
with `--key MN` and `--key MB`, each in `--mode normal` and
`--mode paused-a`. Supply `--base` outside Git and the private
`--emulator`, `--movie`, `--image` and `--firmware` paths. Keep
the emulator, movies, original graphics, inputs, trace rows and
state files outside the repositories. The allowed automatic pause
in normal mode requires the last selected input to coincide with
the true end of the read-only movie.

```sh
python tools/parity/native_x2_moth_workers.py
python tools/parity/native_x2_moth_workers.py --base "$XSHARP_TEST_MOTH_FULL" --root "$XSHARP_TEST_SCENE_DIR" --write
python -m unittest discover -s tools/parity -p 'test_x2_moth_workers.py'
```

The second command also needs `XSHARP_TEST_ROM_X2` for the approved
USA revision `637079014421563283cded6aeaa0604597b2e33c`. The [aggregate receipt](p01-moth-workers.json)
covers scheduled hooks and counters. It does not establish full
processor coverage, X1/X3 timing or whole-scene engine parity.
