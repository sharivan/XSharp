# P02 · X3 USA · Frost Shield through the last input

All **5,515 inputs** now run from the [suspended opcode](p02-frost-origin.md)
with the original program and P1 log. The calculation reproduces all
**5,482 player calls**. Frame zero is the saved state. A
display number here names the input that advances to that sample.

## Compare the three clocks in the engine

1. Count the 5,515 visits to the interrupt handler at $7E:2000.
   The first 12 pass through the pause exit before player dispatch.
   These advance $09CB only. Two command sequences on display 3
   are expected.
2. Look for 5,494 admissions at $00:8108. In 21 other displays the
   prior task finishes with $09CE still set at vector entry.
   The handler reads the pad and restores control to the interrupted
   instruction. There is no new DMA start or player call. The task
   then clears the post. The two counters, RNG, player position,
   integer camera X and Y and $0A2F–33 all retain their values.
3. Compare $09CC against calls to $00:9C54. Within those 5,482
   calls there are 37 admissions in HP recovery, each with a real
   player visit. The other 5,445 calls
   include all remaining player states. Stopping the whole player
   when the charge stops would also stop the blink timer.

The [earlier run through 835](p02-frost-carry.md) reproduces exactly
as a prefix. A pending $09CE at V225 H0 alone would reject 22 passes.
On 828 the `STZ $09CE` already in progress at $00:812E finishes
at +16 and the stacked PC is $00:8131. That address is seen twice
on 828. The first visit resumes the old task. The second follows the
new one. Display 734 still loses its player pass. Of the ordinary
waits, 2,485 interrupt $00:8103 and 3,008 interrupt $00:8106.

## The seven later holds

Each row below has $FF at H0 and at the vector. The span of the
instruction crossing H0, its successor's interrupt test if needed
and acceptance use CPU clocks relative to V225 H0 without refresh.
The vector and RTI columns include elapsed refresh. The RTI column
marks the opcode callback, 52 usable clocks before the restored PC.

| Display | At H0 | Span | Accepting instruction | Test | Accept | Saved PC | Busy reads | Vector | RTI |
| ---: | --- | ---: | --- | ---: | ---: | --- | ---: | ---: | ---: |
| 2905 | $7E26EB | -8…+14 | $7E26F4 | 1,518 | 1,526 | $038DF0 | 23 | 1,660 | 5,678 |
| 2911 | $00817D | -8…+30 | $00817D | 22 | 30 | $00817F | 43 | 124 | 5,502 |
| 2917 | $7E26E9 | -10…+6 | $7E26F4 | 5,510 | 5,518 | $038DF0 | 0 | 5,772 | 8,232 |
| 3985 | $038FA1 | -38…+8 | $038FA4 | 30 | 38 | $038FA5 | 42 | 132 | 5,444 |
| 4012 | $00817C | -6…+8 | $00817D | 38 | 46 | $00817F | 42 | 140 | 5,452 |
| 4337 | $038FB7 | -42…+6 | $038FBB | 30 | 38 | $038FBD | 45 | 132 | 5,642 |
| 4355 | $7E26E5 | -20…+20 | $7E26F4 | 2,810 | 2,818 | $038DF0 | 2 | 2,992 | 5,584 |

At 2911 and 4012, the saved `SEP #$30` has **yet to run**. The
task was saved with P=$14, A16 and X8. There is still work between
that save and the store clearing the pending byte. On 3985, `PHX`
at $03:8FA4 saves the slot before the next instruction. On 4337
the return targets `PLX`. X still holds the directory index.
Use the [interrupted frame table](p02-frost-list-interrupts.md)
for all 22 file offsets, register widths, stack owners and return
instructions. In this run 11 holds interrupt the sprite lists, eight
return from a masked command and two resume the saved task. The
handler has 607 busy retries across the held displays.

## Comparing a charge pause with HP recovery

Use the **previous** sample's seven flags at $1F25–2B to select
the next recovery visit in this recording. On contact the item
writes $98 to $0A7B after player dispatch. On release the player
still takes the no-motion $18 handler at $04:9364. The item then
clears the flags and publishes the request in the restore column.
Reading the flags after the item runs gives the right count but
misclassifies both endpoints of every transaction.

| Contact | Flags set after update | Action $18 | HP awards | Restore | First free visit | Active blink countdown |
| ---: | ---: | ---: | --- | --- | ---: | --- |
| 349 | 349–357 | 350–358 | 353, 357 | $94 | 359 | — |
| 763 | 763–767 | 764–768 | 767 | $94 | 769 | 2 1 2 1 2 |
| 3962 | 3962–3970 | 3963–3971 | 3966, 3970 | $94 | 3972 | — |
| 4035 | 4035–4043 | 4036–4044 | 4039, 4043 | $86 | 4045 | — |
| 4363 | 4363–4367 | 4364–4368 | 4367 | $84 | 4369 | 1 2 1 2 1 |

Thus on 765 HP is still 21 and the countdown is two. The award on
767 fills the last point and leaves seven in the pickup. The last
$18 visit is 768. During 764–768 and 4364–4368 the blink countdown
continues in opposite initial phases. All five windows preserve
$0A2F–30. The [isolated item checks](../native-x3-frost-items/README.md)
explain the order of the two weapon paths. All 47 rows in the
[HP table](../x23-movies/health-recovery.csv) agree in the continuous
calculation, including the free visit after each transaction.

## Evidence and limits

- The [predictor](../../../tools/parity/native_x3_frost_complete.py)
  computes every interrupt and transfer before reading evidence from
  later displays. The [aggregate checks](p02-frost-complete.json)
  cover 45,187,072 byte comparisons over 5,516 observations
  of the same 8 KiB of low WRAM. This measures repeated execution.
  It adds no new ROM bytes to the coverage ledger.
- Two muted Linux BizHawk 2.11 sessions used Lua 5.4, Xvfb, the
  recorded BSNESv115+ core and CX4 firmware. One ran at 100% and one
  advanced individually. All 93,396 execution callbacks
  per run agree with prediction on PC, time, V/H, A, X, Y, P, D,
  DBR and S. The vector also checks the saved PC, P and pending byte.
- The two modes agree on all 49,424 monitored writes.
  The calculation checks the sites, strobe times and sizes of
  12,812 DMA starts totaling 5,059,104 bytes,
  plus the HDMA control values and order. The budget includes
  40,800,436 DMA clocks and 678 HDMA stops.
  Transfer contents stay private.
- At 51 checkpoints the modes agree on five memory
  domains and the native image. Both runs logged Waterbox and X11
  warnings. The comparison covers selected images. Rendering every
  display and checking all XSharp actors are separate tasks.
- On 5515 expect $00:8103 on the stack, NMI at +120, RTI at +12,256,
  admission at +12,356, player at +93,378 and acknowledgement at
  +125,474. The recording ends there. The verifier requires EOF
  and makes no claim about a subsequent vector.

For the managed comparison start with [the clock test](p02-frost-engine.md).
The original has now been checked without supplying measured interrupts
on this route. A full independent run in the engine is still pending.
Other recordings require their own starting CPU state, transfer sources
and device checks.

## Regeneration

Check the aggregate without private files with
`python -B tools/parity/native_x3_frost_complete.py`. For a new run,
use the [private capture instructions](p02-frost-origin.md) with
[the current collector](../../../tools/parity/linux_x3_frost_capture.py)
through input 5515, once in each mode. Set `XSHARP_TEST_ROM_X3` to
the reviewed image, `XSHARP_TEST_X3_CAPTURES` to the parent of the
private Frost Shield folder and `XSHARP_TEST_X3_FROST_END` to the
parent of `normal` and `paused-a`. Earlier prefix runs lack the
terminal control. With Python 3.14 and Pillow run the following.

```sh
python -B tools/parity/native_x3_frost_complete.py \
  --pair "$XSHARP_TEST_X3_FROST_END" --reference-dir "$XSHARP_TEST_X3_CAPTURES" --write
python -B tools/parity/test_x3_frost_complete.py
```

Only the Markdown and aggregate JSON are regenerated. Keep all
recordings, ROMs, memory logs, port records and native images outside Git.
