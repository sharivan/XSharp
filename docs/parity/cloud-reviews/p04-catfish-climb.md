# P04 · X3 USA · Catfish climb to the armor capsule

**1,355 player calls for 1,363 inputs.** Eight interrupts catch
an incomplete player task. Six more interrupt the staging worker
after it cleared the scheduler post. Those six admit a player.
The remaining 1,349 return to the wait loop. The dialogue window
costs time but never loses an update on this recording.

This extends the [measured interruptions](p04-catfish-interrupts.md)
and [local decoder checks](../native-x3-catfish-workers/README.md)
to a continuous CPU prediction. The only replay inputs are the
accepted USA image, the embedded state and the P1 log. No saved PC
from a later sample, timer, transfer size or device read count
is supplied.

## Which task has the post

As in [Heart Tank](p04-catfish-heart.md) the saved PC is $008106.
Six clocks remain on the high operand at $008105 and eight on
the read of $09CE. The last-cycle test at H6 vectors on this LDA.
The first $7E:2000 callback is at V225 H108. There are 614 idle
returns to $00:8103 and 735 to $00:8106. The following tables
use the input that **enters** the interrupt. Do not subtract one
except when selecting the preceding memory sample.

### Eight blocked updates

The test column counts available CPU clocks from V225 H0.
Entry and RTI are relative master clocks including refresh.
S is the stack pointer on entry. $09CE is $FF both at H0 and
on entry in every row. The held path reads the new pad, suppresses
general DMA and returns into the old task. Its STZ at $00:812E
then clears that post. Do not dispatch $00:8108 again on these
inputs. The next logic advance belongs to the next input.

| Input | At H0 | Last instruction | Test | Return | P | S | Auto waits | Entry | RTI |
|---:|---|---|---:|---|---|---|---:|---:|---:|
| 155 | $7E26E9 | $7E26F4 | 9,410 | $038DF0 | $B5 | $0130 | 0 | 9,792 | 12,252 |
| 161 | $7E26E5 | $7E26F4 | 5,480 | $038DF0 | $B5 | $0130 | 0 | 5,742 | 8,202 |
| 192 | $038F73 | $038F76 | 48 | $038F79 | $24 | $012D | 43 | 150 | 5,528 |
| 237 | $038FCB | $038FCB | 6 | $038FCD | $84 | $012B | 43 | 108 | 5,486 |
| 239 | $038F62 | $038F64 | 32 | $038F67 | $24 | $012F | 43 | 134 | 5,512 |
| 242 | $038F67 | $038F69 | 18 | $038F6C | $24 | $012F | 44 | 120 | 5,564 |
| 245 | $038F93 | $038F93 | 18 | $038F95 | $26 | $012D | 44 | 120 | 5,564 |
| 249 | $038F20 | $038F20 | 26 | $038F70 | $24 | $012D | 45 | 128 | 5,638 |

* On **155 and 161**, $4200 still inhibits NMI during CX4 work.
  The command loop crosses H0 at $7E:26E9 or $7E:26E5. Sampling
  precedes the reenabling write itself. RTL at $7E:26F4 accepts,
  returning to $03:8DF0 with byte A and indexes, DBR=$06, D=0,
  X=1 and A=$00B1. Automatic input polling is already complete.
* The other six interrupt sprite submission, with byte A, word
  indexes, D=0 and DBR=$06. On **237**, $03:8FCB runs from −42
  to +14. Its test at +6 is just sufficient. On **239**, the
  first instruction finishes at +8 with a test below threshold.
  The saved address is $03:8F67. Check the live registers and
  the [slot audit](p04-catfish-interrupts.md) before identifying
  the actor from X. At **249**, $03:8F20 returns to $03:8F70.
  The next PC need not be the next linear address.

### Six staging interruptions

The loader begins at $00:B1FC on 528. Entries at $B730 occur
on 528, 531 and 536. Exits at $B816 occur on 529, 534 and 538.
All six negative tests of $09CE follow a new post. The other 568
read zero. On 530, 535 and 539 the last descriptor is still $60,
but the interrupted PC is in the idle loop. Compare the
[conditional stack save](p04-catfish-heart.md#pass-the-post-between-stacks).
Here both rightmost columns exclude refresh and the cost of RTI.

| Input | H0 PC | Last PC | Test | Return PC | P | Entry | After RTI to BIT | To dispatch |
|---:|---|---|---:|---|---|---:|---:|---:|
| 529 | $B7CF | $B7CF | 6 | $B7D0 | $84 | 108 | 254 | 726 |
| 532 | $B779 | $B779 | 14 | $B77B | $A5 | 116 | 1,502 | 1,974 |
| 533 | $B779 | $B779 | 8 | $B77B | $A4 | 110 | 1,912 | 2,384 |
| 534 | $B785 | $B785 | 10 | $B787 | $25 | 112 | 1,314 | 1,786 |
| 537 | $B7A4 | $B7A6 | 10 | $B7A7 | $05 | 112 | 1,168 | 1,640 |
| 538 | $B7E4 | $B7E4 | 14 | $B779 | $24 | 114 | 2,032 | 2,504 |

The [Gravity Well platform](../native-x3-gravity-deck/README.md)
still supports the player at $0D18+$2C bit 0 over 769–779, from
the same continuous run. Those visits precede window setup.

## Two channels in the capsule dialogue

The [dialogue controller](../native-code/x3/x3-pool-f527-2a.md)
uses a 32-byte record at $1858 (selector $2A). Center X=128 and
Y=80, with half-extents at +$1A and +$1B. D points to the record.
Offsets below are observed after executing the named input.
All bank $02 file addresses are $010000 plus the low 15 bits.

| Input | +01/+02 | Half-extents | Action |
|---:|---|---|---|
| 965 | 00/02 | 0,0 | Enter setup |
| 966 | 00/04 | 0,0 | Preserve 32 bytes from $0300 in $7F:BC00 |
| 967 | 01/00 | 0,0 | Enable both descriptors and build the first lists |
| 968–1055 | 01/00 | 1,1 through 88,48 | Increment until each extent reaches its own limit |
| 1056 | 01/02 | 88,48 | Comparison-only visit starts the message task, $0060=2 |
| 1224 | 01/02 | 88,48 | Task clears $0060 after the window's turn |
| 1225 | 01/04 | 88,48 | Select closing, no decrement yet |
| 1226–1273 | 01/04 | 87,47 through 40,0 | Decrement both and generate new lists |
| 1274 | 01/06 | 39,0 | Only one extent changes, queue free, disable both descriptors |
| 1275 | free | 39,0 | Restore $0300 and release the slot, stale extents remain |

```asm
; D=$1858. Installation at $02:FACD, file $017ACD.
FACD  PHB             ; preserve DBR=$06
FACE  REP #$30        ; word A and indexes
FAD0  LDX #$DAD8      ; $06:DAD8, file $035AD8
FAD3  LDY #$08D1
FAD6  LDA #$000D      ; count minus one
FAD9  MVN $06,$00     ; two seven-byte records, DBR becomes zero
FADC  SEP #$30
FADE  PLB
FADF  JSR $FBDD       ; build the staging lists at $0952
; $02:FC38 finishes the first list with byte X still counting bytes
FC38  STZ $0952,X
FC3B  INX             ; count the terminator
FC3C  REP #$21        ; word A and clear carry, keep byte X
FC3E  TXA
FC3F  ADC #$0902      ; address after the first active list
FC42  STA $08DB       ; channel 6 pointer for the next interrupt
FC45  SEP #$20
```

At $7E:2316 (ROM $08:8316, file $040316) the NMI publishes
$C0 to $420C. The block move at $7E:2326 then copies the previous
80-byte shadow from $0952 to $0902. The check compares every byte
of all 307 copies. Using the new shadow too soon changes
**136** comparisons. It would switch the second
pointer one visit early at 984 and 1257. On 1274 the interrupt
still uses both channels even though the controller clears the two
enable bytes later in that pass.

Both channels use direct mode zero. Channel 7 writes WH0 ($2126).
Channel 6 writes WH1 ($2127). For half-height h, form counts
80−h, 2h, 144−h, with a zero terminator. Split a count of 128 or
more after 127 lines. Outside the rectangle write $FF on the left
and zero on the right. Inside it use 128−width and 128+width.
Zero width makes the left byte $80 negative, so $02:FC11 substitutes
zero. At h=16 the final run is 127+1 and the right stream starts
at $090B. At h=17 the last count fits in 127 and it starts at $0909.

| Inputs | WH1 list | Halts | Clocks |
|---|---|---:|---:|
| 968–984 | $090B | 3,681 | 121,908 |
| 985–1257 | $0909 | 61,425 | 2,027,900 |
| 1258–1274 | $090B | 3,681 | 122,004 |

At 968 and 1274 the middle count is zero. Both streams stop
after 80 lines even though later counts are still present in memory.
This gives 81 halts including initialization. The other 305
displays each have 225. Total **68,787 halts and 2,271,812 CPU
clocks**. Setup occupies 24 bus clocks before alignment. Each
line requests eight plus eight per live channel plus eight per
channel transferring its data byte. Account for the CPU bus cycle
and both alignments before charging the halt.

## Timing test within JSR

The check selects every seventeenth instruction in the predicted
task at 968, adds fixed observation sites and removes duplicates.
A separate muted normal playback covers those 260 addresses on
968–972. All 9,403 visits agree on PC, clock, beam and registers.
For a slow absolute JSR the steps are 8,8,8,6,8,8. Moving the idle
step one place earlier preserves the 46-clock sum and all five
low-memory results. It changes **1,178 callback times**.

| Input | Visits | Wrong times | First affected PC | Error in clocks |
|---:|---:|---:|---|---:|
| 968 | 1,846 | 929 | $00:DD12 | −2 |
| 969 | 1,906 | 0 | | |
| 970 | 1,903 | 161 | $00:B8AC | −4 |
| 971 | 1,904 | 88 | $00:DB0C | −4 |
| 972 | 1,844 | 0 | | |

On 968 the error is already **+22** clocks at the player entry.
The five total HDMA costs alone cannot distinguish the two orders.

## What to compare in XSharp

The [managed control](../../../tools/parity/test_x3_catfish_window_managed.py)
uses the window controller and `X3CapsuleDialogueCanvas` at `999a448e`.
It begins with the font request at 965, supplies the text-task gate
from the preceding observation and performs one ordinary advance per
visit. The phase and both extents agree on **311 of 311** visits.
The test uses a blank local canvas and checks that every nonzero
pixel belongs to a single filled rectangle. It compares that rectangle
with the rows decoded from the two active streams, including both
horizontal edges. The glyphs and the underlying scene are absent.

* Rendering the returned mask immediately gives **136** differences.
  At 968 this draws X=127–129 and Y=79–80 while the active window
  is still empty. Retaining the preceding mask for display gives
  **zero** differences through removal. `X3CapsuleDialogueHUD.Advance`
  stores the current geometry. Check which simulation visit feeds
  `Render` before introducing a delay in the renderer.
* Giving the controller the new $0060 instead makes it select closing
  on 1224. This yields 51 state differences. Even with the previous
  mask there are then 48 different rectangles. The first is on 1226,
  X=41–215 and Y=33–126 instead of X=40–216 and Y=32–127.
  Keep the two sequencing decisions separate.

This comparison isolates the ordinary noncontinuation path with no
resource delay. It does not reconstruct the managed text task,
certify a one-frame visual bug on Windows or establish how other
games schedule a window.

## Verification and limits

[Public counts](p04-catfish-climb.json) include 25,380
CPU visits in the main trace, 4,487 general DMA
starts carrying 1,273,770 bytes and 11,173,888
low-WRAM byte comparisons including the origin. Two muted BizHawk
2.11 BSNESv115+ replays agree at 38 image checkpoints
and on all 16,171 port observations. The detail run overlaps the
main trace. Each recorded one Waterbox hash warning and two X11
BadMatch warnings. Timing agreement does not prove the game's
pixel composition, all memory or an unconstrained XSharp run.

Follow the [private prerequisites](p04-catfish-heart.md#evidence-and-reproduction)
for the climb. The detail command predicts the slice before
recording. Select fresh folders outside Git. For the optional .NET
check point `XSHARP_TEST_X3_WALL_MANAGED` at the trusted .NET 9
test output at `999a448e`.

```sh
for mode in normal paused-a
do
  python -B tools/parity/linux_x3_catfish_full.py --key AC --mode "$mode" \
    --base "$XSHARP_TEST_X3_CATFISH_END" --movie "$CLIMB_MOVIE" \
    --emulator "$BIZHAWK" --image "$XSHARP_TEST_ROM_X3" --firmware "$CX4"
done
python -B tools/parity/native_x3_catfish_climb.py --capture-detail \
  --detail "$XSHARP_TEST_X3_CATFISH_DETAIL" --movie "$CLIMB_MOVIE" \
  --emulator "$BIZHAWK" --image "$XSHARP_TEST_ROM_X3" --firmware "$CX4"
python -B tools/parity/native_x3_catfish_climb.py --write \
  --pair "$XSHARP_TEST_X3_CATFISH_END" --reference-dir "$XSHARP_TEST_X3_CAPTURES" \
  --detail "$XSHARP_TEST_X3_CATFISH_DETAIL"
python -B tools/parity/test_x3_catfish_climb.py
python -B tools/parity/test_x3_catfish_window_managed.py
```

With no arguments the generator checks both public reports offline.
