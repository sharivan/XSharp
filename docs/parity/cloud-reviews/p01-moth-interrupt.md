# P01 · X2 Moth Stage, the two missing updates

**At 483 the player used 5,854 more intrinsic clocks than the entry-palette control.**
The display ending at 484 interrupted the ninth camera lookup. The next hold,
ending at 491, interrupted the task yield. The processor saved different
return addresses in the two cases. Both interrupts found the prior post
still pending. Neither display called the player again.

This updates the [Windows phase controls](https://github.com/sharivan/XSharp/blob/999a448e642383ac27becbd99b747a622864db12/docs/parity/x2-moth-interrupt-boundary.md)
at `999a448e`. See the [receipt](p01-moth-interrupt.json) for the two
independent runs on X2 USA `637079014421563283cded6aeaa0604597b2e33c` and the input and WRAM hashes.

## Interrupt frames

Frame zero is the embedded movie state. A callback belongs to the display
it is about to finish. The clock and V/H columns come from the first
`$7E:2000` callback in the **second** display of each pair. H is the core's
horizontal counter in dots. S is the stack pointer after native interrupt
entry and before the first software push. Read P at S+1 and the 24-bit return
PC at S+2..4. The restored status and PC were checked again on the two
interrupted paths, 52 master clocks after `$7E:2042`.

| Displays | Total master clocks | V / H | S | Saved P | $09CE | Saved PC |
| --- | ---: | ---: | --- | --- | --- | --- |
| 479 → 480 | 2,399,662,340 | 225 / 29 | `$02FB` | `$36` | `$00` | `$00:8103` |
| 483 → 484 | 2,401,091,800 | 225 / 28 | `$012E` | `$04` | `$FF` | `$00:DD18` |
| 490 → 491 | 2,403,593,372 | 225 / 30 | `$0134` | `$35` | `$FF` | `$00:817E` |

The [NMI](../native-code/x2/x2-interrupts.md) acknowledges the interrupt
and posts again. On 484 and 491 the running task returns to the interrupted
instruction. The [scheduler](../native-code/x2/x2-boot-scheduler.md)
clears `$09CE` at `$00:812B`. There is no `$8105` admission on either
display. At 485 and 492 the next interrupt finds zero and admits a pass.
On 480 a new pass starts directly.

At 483 the main task reached `$DCD6` nine times and returned to `$DCD9`
eight times. At NMI entry `$00=0321`, `$06=0002` and `$14=FA20`. After
the return to `$DD18` there is one more call and two returns. Column
`$19` precedes the extra life in `$1A`. The live slot at `$1518` already
has status 1, phase 2 and link `$FA34`. The pending life cannot explain the
earlier cost. At 490 the same slot remains occupied.

## Player cost under Right + Y + B

All three calls see held `$C100` and no new edge. Counts below are elapsed
master clocks between execution callbacks. The main interval runs from
`$00:CE75` to `$00:CF49`. The player interval runs from `$00:CEA4` to
`$00:CEA8`. The two net columns subtract 40 per WRAM refresh, using the
measured V/H endpoints. The last two columns retain the stalls.

| Display | Main | Refreshes | Net | Player | Refreshes | Net | C52E → 9602 | BE18 → BE73 |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 479 | 207,354 | 152 | 201,274 | 19,780 | 15 | 19,180 | 268 | 6,038 |
| 483 | 313,290 | 230 | 304,090 | 27,858 | 20 | 27,058 | 444 | 5,998 |
| 490 | 258,994 | 190 | 251,394 | 13,336 | 10 | 12,936 | 308 | 120 |

The earlier controlled approach at display 483 cost 298,236 for the main
interval and 21,204 for X. Both residuals equal 5,854. Two isolated
changes on the pinned CPU account for that amount, with D=`$09D8`,
DB=`$06`, M8/X8 and decimal mode clear.

1. **Direction state adds 136.** Before 483, X has
   `+$7F=00` and `+$80=00`. `$08:C52E` sees Right and positive facing,
   selects state 2 and reloads 20. With state 2 and nine ticks it would
   decrement to eight. The two calls through RTS cost 404
   and 268 respectively. One refresh accounts for the
   remaining 40 in the measured call.
2. **The [charge palette](../native-code/x2/x2-shared-08be18.md) adds
   5,718.** The incoming `+$5A/5B` pair is `01/01` and
   `+$82=04`. Countdown expiry calls `$01:8000` with X=`$0010`,
   Y=`$0138`. The selector advances to 6 and the delay reloads to two.
   From `$08:BE18` up to the RTS, this takes 5,838 versus
   120 with the request off. Four refreshes make the live
   interval 5,998. At 479 the same request crosses five refreshes.
   At 490 the request is off.

The transfer list entering 483 had 16 bytes of descriptors and four 64-byte
runs with a total cursor of 272. At `$CF49` the next list had **32** bytes
of descriptors and eight runs of 48, 48, 24, 24, 56, 56, 16 and 16 bytes.
Their cursor was 320. These pending lengths and descriptor digest survived
to the 484 interrupt. Distinguish the work charged on this visit from the
queue to be consumed later.

## Reproduction and limits

Run `python -B tools/parity/linux_field_interrupts.py --case P01` to check
the generated document against the receipt. For an independent pair pass
`--private DIR --capture --emulator EXE --movie BK2 --rom SFC --cx4 ROM --wram FILE`.
Use the private low-WRAM recording from `linux_wram_reference.py`.
Omit `--capture` to recheck those two runs. Use `--write` with the pair
to regenerate the receipt and this page. Use
`python -B tools/parity/test_linux_field_interrupts.py` for the CPU controls.

Normal speed and individually advanced playback agreed on 497
low-WRAM samples against the independent trace, 26 images
and corresponding domain hashes at 471–496, and all 2,114
callback rows. Each process ran muted on a private Xvfb display with
BizHawk 2.11 and BSNESv115+. Waterbox mismatch / X11 BadMatch warning
counts in run order were 1 / 2, 1 / 2. These warnings remain in the receipt.

This establishes the two interrupt returns and the player cost in the sampled
interval. The 5,854 clocks alone fall 30 short of the earlier synthetic
`$DD18` window. The live phase and previous work still matter. Do not add a
fixed wait to the engine. Check how the charge and direction fields develop
before this interval and compare unpaced execution from input zero. The
Windows engine and full-scene parity remain unverified.
