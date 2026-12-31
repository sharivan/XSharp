# B195 · The Kaiser BG2 handoff after a lethal hit

ENG-20261229-16, R48, X3 USA. **Display 7332 is the first
with BG2 disabled after the hit.** The actor writes the shadow on
7331, its 643rd update after contact. The offsets change on
7391, another 30 actor updates later. There is no need to clear
the tilemap for this transition. **OAM still contains all four
Kaiser records on 7332.** Their final list is held for this
display. The next transfer removes them on 7333.

## Keep both wall controls

Follow the [opening](b195-kaiser-display.md) through the 49 held
displays. Keep Y pressed through 6582 and release on 6583 in
both new controls. The movement reproduces the
[earlier CPU predictions](b195-kaiser-redirect.md). Each cell
below uses a physical display number. The shot turns at 6532 in
both runs and takes the same vertical vector.

| Movement | B starts | X at the turn | First fatal contact | Result |
| --- | --- | --- | --- | --- |
| Aligned | 6544 and 6568 | 1814,2735 | 6572 | Missile at 1812,2663 kills X before release |
| Start 20 visits earlier | 6524 and 6548 | 1813,2702 | 6588 | Charge reaches the body at +5 from release |

The first input, five-domain record and compact-state differences
all occur at 6495 between opening and aligned, then 6524 between
aligned and early. In the aligned case X goes from three HP to
zero at (1814,2682). The last shot position remains submitted
on 6573–6603 and disappears from physical OAM on 6604. Kaiser
stays at 32 HP. No second-form defeat hook fires on that route.

In the early case, `$04:CF0E` selects `$06:E4A5+$04BD`, response
2, with D=`$0D58` and X=`$10D8`. The full-health CPU control
retains 30 HP. The display test changes only the receiver's HP
from 32 to one at the first positive `$04:CF38` for each form,
after the response was selected. On 6588 the subtract produces
`$FF`, N set and Z and C clear. `$04:CF5C` clears HP. X still
has three HP at (1829,2647). The Buster is at (1860,2635).
The missile is still present at (1812,2695) in the newly
produced list. This is a controlled defeat, with a real projectile
contact and a deliberately shortened fight.

From the first player visit on 6399 through the contact, the
comparison with the CPU checks each input, action, position,
attribute, pose, velocities, charge, HP magnitude, logic clock,
RNG and both boss coordinates. It also checks 79 missile
submissions on the aligned route, then 95 missile and
5 Buster submissions on the early route. The CPU setup
uses the same reconstruction as the redirect test.

## From the caller to the hardware

`t=0` is the command list following the hit, indexed by master
cycles. For subsequent updates count producers at `$03:8DAE`.
Each physical sample uses the last completed producer before the
most recent admitted transfer at `$7E:2043`. The screen can hold
one list for more than one display. `$C1` and the offsets are
the end-of-display WRAM values. `$212C` and the scroll are the
values used on that display.

| Display | Producer | DMA | Kaiser records | `$C1` | `$212C` | `$1EA2,$1EA4` | `$210F,$2110` |
| ---: | ---: | ---: | ---: | --- | --- | --- | --- |
| 7331 | 7330 | 7331 | 4 | `$11` | `$13` | `$FFA1,$F400` | `$0321,$FE00` |
| 7332 | 7330 | 7331 | 4 | `$11` | `$11` | `$FFA1,$F400` | `$0321,$FE00` |
| 7333 | 7331 | 7333 | 0 | `$11` | `$11` | `$FFA1,$F400` | `$0321,$FE00` |
| 7391 | 7389 | 7391 | 0 | `$11` | `$11` | `$8000,$8000` | `$0321,$FE00` |
| 7392 | 7389 | 7391 | 0 | `$11` | `$11` | `$8000,$8000` | `$0321,$FE00` |
| 7437 | 7389 | 7391 | 0 | `$11` | `$11` | `$8000,$8000` | `$0321,$FE00` |
| 7439 | 7437 | 7439 | 0 | `$11` | `$11` | `$8000,$8000` | `$8480,$8B00` |
| 7441 | 7439 | 7441 | 0 | `$11` | `$11` | `$8000,$8000` | `$8470,$8AF0` |
| 7469 | 7468 | 7469 | 0 | `$11` | `$11` | `$8000,$8000` | `$8380,$8A00` |

* The last four-record producer starts at 7330. Its first
  admitted transfer is 7331. The producer at 7331
  omits the body and all three links. Its transfer is 7333.
  The held OAM bytes match the preceding display exactly. Before
  removal the packed body kind is `$085F` on updates zero and one,
  then `$045F` through 642. The three `$44` IDs retain their subtypes.
  All observed OAM states from the hit through the message request
  agree with their lists.
* The first `$11` main-screen store after the hide callback occurs
  at V=225, H=301, reported PC `$7E:2339`, just after
  [the store at `$7E:2336`](../native-code/x3/x3-shared-39b89f.md).
  The already populated page stays in VRAM.
* Substate six counts down from 30. On update 673, bit zero of
  `$1F5D` clears and 16-bit X replaces both offsets. The ordinary
  effect row is requested separately. Both waits count 30 updates,
  spanning 60 and 78 physical displays here.
  The timer is still zero in substate six on 7391–7436. It reloads
  to 30 with substate eight on 7437, when the producer for update
  673 finally starts. The prior transfer remains active through
  7438. No scroll writes occur on 7392–7438. The next transfer
  uses `$8480,$8B00` on 7439. The two `$8000` values are offsets.
* At update 703, display 7469, `$05:9E43` selects message `$1F`.
  The main mask becomes `$15` on 7473, adding BG3 while BG2 stays
  disabled through 7750. The trace includes 984 complete
  producers after contact. It ends before `$05:9E67` or
  `$05:9FAE`. The [later allocation](../native-code/x3/x3-shared-05979c.md)
  has a separate isolated CPU control.

The 15 nontransparent entries of each of BG2 palette 5, OBJ 4
and OBJ 2 match the [independent CPU task](b195-kaiser-tint.md)
across 727 physical displays, 6743–7469 inclusive,
when indexed by the displayed producer. This includes the color
split on 6873, the ordinary OBJ 2 row on 7439 and
restoration of the other two rows on 7441. Using the
callback display as the transfer date would put the restored
effect colors 48 displays too early.

### Compare the occupied page under both masks

For each selected display, keep its actual scroll, BG1, object
data and CGRAM. Recompute the high BG2 winner with the bit clear
and set. The actual mask must reproduce the observed RGB5 color.
This second calculation separates the enable bit from the later
retirement of the four records. The source page has 5,822 opaque
points. The screen clips some rows. The skip column excludes lines
above 32 objects or 34 eight-pixel slivers.

| Display | Checked | Skipped | Different winner | Different color | Example x,y • shown/hidden CGRAM index |
| ---: | ---: | ---: | ---: | ---: | --- |
| 7331 | 5822 | 0 | 3543 | 0 | none |
| 7332 | 5822 | 0 | 3543 | 0 | none |
| 7333 | 5822 | 0 | 4623 | 0 | none |
| 7334 | 5822 | 0 | 4623 | 0 | none |
| 7335 | 5822 | 0 | 5116 | 2279 | 96,68 • 95/40 |
| 7336 | 5822 | 0 | 5116 | 2279 | 96,68 • 95/40 |
| 7337 | 5822 | 0 | 5116 | 2868 | 96,68 • 95/40 |
| 7391 | 5822 | 0 | 5822 | 5822 | 53,69 • 95/77 |
| 7392 | 5822 | 0 | 5822 | 5822 | 53,69 • 95/77 |

Display 7332 changes the winning layer at 3,543 points but the
flash makes every color at those points identical. The first
distinguishable difference after the mask change is on 7335.
At (96,68), for example, index 40 wins with BG2 hidden. Re-enabling
BG2 would give index 95. Both are tested against that display's
own palette.
These checks compare the actual display with its own alternate
mask, without carrying a palette or a sprite position from a
different display.

### Selected instructions

A and X are widths in bits. File offsets assume headerless LoROM.
The actor uses DBR=`$06`. The two bank-eight instructions are
shown at their source addresses before the WRAM copy.

```asm
; Bus       File    A  X   Instruction
$04:CF38  $024F38  8 16   LDA $27           ; After the hook, D=$0D58, +$27 is one.
$04:CF3D  $024F3D  8 16   SBC $E4A5,Y       ; Y=$04BD into bank $06. One minus two gives $FF after SEC.
$04:CF40  $024F40  8 16   BMI $04:CF5C      ; N set, Z and C clear. Skip the ordinary HP store.
$04:CF5C  $024F5C  8 16   STZ $27           ; Clear +$27. X=$10D8 still identifies the attacking record.
$05:9DFA  $029DFA  8  8   JSL $3FE1C9       ; Call the shared boss defeat worker.
$05:9DFE  $029DFE  8  8   LDA $34           ; Read +$34. One is sufficient here.
$05:9E00  $029E00  8  8   BEQ $05:9E0F      ; While zero, return without changing the main mask.
$05:9E04  $029E04  8  8   STA $00C1         ; A=$11. Disable BG2 in the shadow, leaving BG1 and OBJ.
$05:9E09  $029E09  8  8   STA $3A           ; Set substate six.
$05:9E0D  $029E0D  8  8   STA $39           ; Start the first wait at 30.
$08:8334  $040334  8  8   LDA $C1           ; Copied to $7E:2334. Read the shadow during NMI.
$08:8336  $040336  8  8   STA $212C         ; Runs at $7E:2336. Publish the main mask.
$05:9E10  $029E10  8  8   DEC $39           ; Substate six decrements the timer. Return if nonzero.
$05:9E16  $029E16  8  8   TRB $1F5D         ; A=1. Clear bit zero of the transition byte.
$05:9E1B  $029E1B  8 16   LDX #$8000        ; After REP #$10, choose the offset sentinel.
$05:9E1E  $029E1E  8 16   STX $1EA2         ; Replace the horizontal offset.
$05:9E21  $029E21  8 16   STX $1EA4         ; Replace the vertical offset.
$05:9E2A  $029E2A  8 16   JSL $01804A       ; X=$00A0, Y=$001C. Request the ordinary effect row.
$05:9E32  $029E32  8  8   JSL $0084BC       ; Call between the offsets and the reload. Its duration was not hooked.
$05:9E38  $029E38  8  8   STA $39           ; Start another 30 updates.
$05:9E3C  $029E3C  8  8   STA $3A           ; Switch to substate eight.
$05:9E3F  $029E3F  8  8   DEC $39           ; Substate eight decrements the timer.
$05:9E43  $029E43  8  8   LDA #$1F          ; Select message $1F on zero.
$05:9E48  $029E48  8  8   JSL $02FCB1       ; Submit the selector via $0008.
$05:9E54  $029E54  8  8   BMI $05:9E5E      ; Substate ten polls the sign of $1F3F.
$05:9E61  $029E61  8 16   JSL $02D8A7       ; Substate twelve asks for an enemy record. Retry if Z clear.
$05:9E6C  $029E6C  8 16   STA $000A,X       ; On success, select actor $60.
```

## Engine checks and reproduction

The [compiled timer control](b195-kaiser-tint.md) checks the
`ce0f310a6` build against the relevant sources at `8a7af9301`.
The Kaiser controllers and defeat palette methods are unchanged
in `78be450ea`. The
[wall-shot change](https://github.com/sharivan/XSharp/blob/78be450ea58391343df487a277d8339b13e9d38e/XSharp/Engine/Entities/PlayerGunOrigin.cs#L28-L39)
at `97d851baa` affects the outgoing slide pose in the engine.
The early control changes action `$09DA` from `$0212` to
`$0010` on 6548, then to `$0210` on 6549. Y is released 35
displays after that second B edge. Through 6582–6584, action is
`$0208`, attribute `$09E9` is `$62` and image `$09EF` moves
through `$1A,$23,$24`. This release does not test firing on
the kick request itself. No managed shot was executed on the
newer revision.
Use producer age for the controller comparison. Check the main
mask on each display even between DMA admissions. This encounter
is specific to X3. No whole-scene parity is inferred.

From `tools/parity`, keep the opening pair in
`XSHARP_TEST_KAISER_LIVE` and both new pairs under another
private directory in `XSHARP_TEST_KAISER_CONTROLS`. Use the
same USA ROM, CX4 and Linux BizHawk 2.11 build as the opening.

```sh
for route in timed lift
do
  python -B linux_x3_kaiser_release.py --base "$XSHARP_TEST_KAISER_CONTROLS" --route "$route" --capture \
    --emulator "$EMUHAWK" --rom "$XSHARP_TEST_ROM_X3" --cx4 "$CX4"
done
python -B linux_x3_kaiser_exit.py --base "$XSHARP_TEST_KAISER_CONTROLS" --opening "$XSHARP_TEST_KAISER_LIVE"
```

Add `--write` to the last command to regenerate the report.
For each input variant both normal and paused runs start cold,
use Xvfb and muted audio and advance one frame at a time. Compare
7,751 RGBA images per run, including frame zero, every WRAM, VRAM,
CGRAM, OAM and APURAM hash, the input, compact state, device log
and the callbacks. Each VRAM snapshot is checked against its
whole-domain hash. The runs had 2, 2, 2, 2
X11 BadMatch warnings respectively and zero Waterbox hash
mismatches. Keep every capture outside Git.

| Route | RGBA SHA-256 | Domain file SHA-256 |
| --- | --- | --- |
| Aligned | `AD7F7B43A5CEE3886C4859863DA3EA2DE38E9E4B1A951C03CA5CFB0337DEB16D` | `B41F90A0048AFA57D015D2F1033064D1FCAA89C84F6447E785031248AD87882A` |
| Early | `E767CAF88D0FF182DCE2032FB0F1D324BAA6B1373D106DF3AE6C424DED48BA52` | `D38036ACEE98172DDC8F6B39605DF72434C5C083C424128B73A7F7F3BCD5F093` |
