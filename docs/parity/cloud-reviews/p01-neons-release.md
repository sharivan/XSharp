# P01 · X2 USA · Neons, support impact to paired retirement

**Reuse the half-pixel left in $0D58.** At display 527 the new
Reploid receives integer coordinates (928,848). Its actual Y is
848.5. Starting at the integer placement subtracts 128 subpixels
from Y on **all 46 live calls** through 573. The other 13 compared
fields still agree. Feeding the retained fraction to the same
motion class restores agreement on all 14.

[Visits and task digests](p01-neons-release.json) ·
[Generator](../../../tools/parity/native_x2_neons_release.py) ·
[Tests](../../../tools/parity/test_x2_neons_release.py)

## Where the fraction came from

The [placement record](https://github.com/sharivan/XSharp/blob/78be450ea58391343df487a277d8339b13e9d38e/XSharp.Gameplay.X2/X2TriggerPlacementBuffer.cs) at
`78be450ea` carries slot, ID, subtype, integer X/Y and event
address. Capture the reusable slot's fractional bytes separately.
Only the Y fraction is nonzero in this case. This comparison
isolates two initializations of [HangedReploidMotion](https://github.com/sharivan/XSharp/blob/78be450ea58391343df487a277d8339b13e9d38e/XSharp.Enemies.X2/Enemies/Functional/HangedReploidMotion.cs).
It does not establish which initialization an integrated game would
choose beyond the [current stage test](https://github.com/sharivan/XSharp/blob/78be450ea58391343df487a277d8339b13e9d38e/XSharp.Tests/X2AirborneSearchTests.Approach.cs).

All 27 CPU writes touching $0D58 offsets 00, 01, 07–09, 0C–0D
or 1C–1D between 376 and 528 are in the receipt. All bank $00
and $01 addresses here have the same numeric offset in the
headerless image as their low 16 bits.

| Display | Bus site | Instructions and observed effect |
| --- | --- | --- |
| 376 | `00:DD69..DD92` | First placement. $0D58 gets integer Y864 and event pointer $FA11. |
| 439–442 | `00:D98D..D9DF` | A16 subtracts gravity +$1E from upward speed at +$1C. `SEC / LDA $07 / SBC $1C / STA $07` writes words $6040, $60C0, $6180 and $6280. A8 applies sign and borrow to +$09. Last Y is 866.5. |
| 442, 444 | `01:BF52`, `00:DB5C` | `STA $01` schedules death. Later `REP #$20 / STZ $00` clears the two header bytes. +$07 is still $80. |
| 527 | `00:DD63..DD92` | A8, I16. `LDY #$0001` starts two reads from `($18),Y`. `STA $0008,X` and `STA $0009,X` store $50 and $03 with X=$0D58. `INC $0000,X` allocates. A16 writes event pointer $FA43 from $14. |
| 528 | `00:DA24`, `00:DA4A` | The first body visit sets routine 02. `STZ $1C` clears the old VY word $FF00. The fraction remains $80. |

## Body timing

D points to $0D58 with DBR $06, A8 and I8 on each `00:FCB3`
dispatch. The table uses intrinsic master clocks including the
trampoline. Search is nested inside the body. Empty clears just
the $1118 and $1158 header words on a fresh CPU copy for each
call. Managed uses the live satellites. A dash in that column
means the helper explicitly rejected the state. Motion is in
1/256 pixel, positive VY upward.

| Display | Routine / step | Raw Y | VY | Draw byte | Search | Body | Empty | Managed |
| --- | --- | ---: | ---: | --- | ---: | ---: | ---: | ---: |
| 528 | 02/00 | 217,216 | 0 | 00→00 | 0 | 2,732 | 2,732 | 2,732 |
| 529 | 02/00 | 217,216 | 0 | 00→81 | 0 | 5,202 | 5,202 | 5,036 |
| 530 | 02/00 | 217,216 | 0 | 01→81 | 13,278 | 18,278 | 16,148 | — |
| 531 | 02/02 | 217,216 | 0 | 01→81 | 8,416 | 14,890 | 8,660 | 14,724 |
| 532 | 02/02 | 217,280 | -64 | 01→81 | 8,416 | 28,130 | 21,900 | 27,964 |
| 548 | 02/02 | 227,008 | -1,088 | 01→81 | 8,416 | 28,108 | 21,878 | 27,942 |
| 549 | 02/02 | 228,160 | -1,152 | 01→81 | 5,328 | 25,020 | 21,878 | 24,854 |
| 554 | 02/02 | 234,880 | -1,472 | 01→00 | 5,328 | 24,636 | 21,494 | 24,470 |
| 555 | 02/02 | 236,416 | -1,536 | 00→00 | 356 | 17,186 | 17,186 | 17,020 |
| 556 | 02/02 | 238,016 | -1,600 | 00→00 | 356 | 17,186 | 17,186 | — |
| 557 | 02/04 | 237,504 | 0 | 00→00 | 356 | 10,578 | 10,578 | — |
| 572 | 02/04 | 237,504 | 0 | 00→00 | 356 | 3,366 | 3,366 | 3,200 |
| 573 | 04/04 | 237,504 | 0 | 00→00 | 356 | 3,796 | 3,796 | — |
| 574 | 00/00 | 237,504 | 0 | 00→00 | 0 | 742 | 742 | 742 |

The 47 body calls cost **770,970**. Summing the independently
cleared controls removes 133,122 clocks. This difference measures
the branches taken within those calls. It cannot predict a route
where the first impact never occurred.

### Contact, release and visibility

The [invisible satellite](p01-neons-invisible-satellite.md) hits
the support on 530. The call with both projectiles costs 18,278.
Removing only $1158 leaves one miss, so later receiver tests also
run. That call costs **28,536**, an increase of 10,258.
Removing both leaves 16,148. The [contact planner](https://github.com/sharivan/XSharp/blob/78be450ea58391343df487a277d8339b13e9d38e/XSharp.Gameplay.X2/X2ContactBox.cs)
accepts the one-miss version at 28,370. The real hit still requires
an impact handler. The motion comparison supplies the support hit
through `QueueHit` at the post-sway origin (929,848).

The body keeps $1858 linked and HP byte $80 on 530. One small
pass later, `01:BF7E JSR $C2AC` clears the support and pointer.
`STA $27` restores HP 8. `STA $03` schedules step 02. There is
no fall movement until 532. Two occupied weapon slots add 6,230
clocks per body on 531–548. One adds 3,142 on 549–554. The draw
byte enters 554 as 01 and exits as 00. The short 356-clock search
first occurs on 555. Both velocity guards below fail while the
weapon is still occupied but the body is already hidden.

### The two velocity guards

The [fall helper](https://github.com/sharivan/XSharp/blob/78be450ea58391343df487a277d8339b13e9d38e/XSharp.Gameplay.X2/X2ReploidWork.Entrance.cs#L121-L149)
accepts incoming VY down to −1,472. It rejects **556 and 557**.
The actual CPU checks the floor with `01:BF8C JSL $08:CD5E`
(file $044D5E for the target), then `LDA $2B / BIT #$04`.
Only a clear probe reaches `01:BF96 JSL $00:D98D`.

* On 556, input Y923.5 and VY −1,536 lead to Y929.75 and
  VY −1,600. No floor contact yet. Clamping only this input to
  −1,472 changes Y to 929.5 at the same 17,186 clocks.
* On 557, the floor probe at Y929 succeeds. `01:BF9B REP #$20`
  clears both speed words. A8 selects animation 03 and step 04.
  The result is Y927.75. Changing only the incoming velocity to
  −1,472 on this visit leaves position and cost unchanged, since
  the floor branch bypasses gravity.

Three standalone CPU cases start at Y923.5 with upward speeds
−1,408, −1,472 and −1,536. After the next probe, each lands at
integer Y927 and retains its own fraction ($40, $80 or $C0).
Using integer Y alone would miss both the slot inheritance and
this distinction.

### Both lifetimes expire on the same visit

The pre-scroll camera has Y640 on 572 and Y636 on 573.
Both bodies have integer Y927. At `00:D82E CMP #$0160` the
unsigned Y difference plus 64 increases from 351 to 355. The
return carry now selects `01:BE3B`, skips submission and schedules
routine 04. $0D58 consumes 3,796 clocks and the [other survivor](p01-neons-reploid.md)
at $0D98 consumes 3,630. The difference is the [field lookup](p01-burner-reploid.md).
Moving only camera Y back to 640 keeps $0D58 active at 3,940.
The managed helper accepts that control at 3,774 and rejects
the actual vertical exit. On 574 both take `01:C294 JML $00:DB4B`
and release their placement links for 742 clocks apiece.

Of the 47 timing calls on $0D58, two match directly, 41 differ
by exactly 166 clocks and four reach the exceptions above. All
four one-variable controls match after the same field adjustment.
The [preceding handoff](p01-neons-exit.md) describes the eight
timestamps and 54-byte state packing. The receipt supplies
cumulative SHA-256 targets from 492 through selected later
admissions, ending at 574. These remain native targets.

## Reproduction and limits

The replay verifies 386 low-WRAM samples, DMA requests and 14,925
shared callbacks against the paired 31,396-callback reference.
It then checks all 352 additional task stamps and beam positions
on 531–574 against the muted BSNESv115+ capture. The [capture
notes](p01-neons-exit.md#reproduction-and-scope) include the host
warnings. Direct calls repeat 49 dispatches, ordered execution
markers and 12,544 selected bytes from the two actors, both
satellites and support area. The state comparison checks raw X/Y,
action, step, VX/VY, HP, script address, countdown, frame, animation
flags, facing, hop and wait. The timing check imports each prior
state independently. This evidence covers X2 USA CPU behavior.

In `visits`, columns give display, native, managed and empty clocks,
field helper, fall interval, weapon search, routine, step, input
and output draw bytes, raw Y, signed VY, contact flags, HP byte,
link, support occupancy and camera Y. The fall interval ends on
entry to $BF96, or $BF41 after landing. Store rows contain display,
PC, slot offset, width, value and resulting Y fraction.

```sh
cd tools/parity
python -B native_x2_neons_release.py --verify
python -B -m unittest test_x2_neons_release
python -B native_x2_neons_release.py --verify --rom
python -B native_x2_neons_release.py --verify --private "$PAIRED" \
  --reference-dir "$LOW_SERIES" --tasks "$TASK_SERIES" --build "$TRUSTED_ENEMY_BUILD"
```

Use the approved `XSHARP_TEST_ROM_X2`, private recording directories
and a trusted Release build with portable symbols. The check verifies
16 source documents and two embedded resources. Use `--write`
with the full private arguments to regenerate the report. Keep the
source files, media and raw traces private.
