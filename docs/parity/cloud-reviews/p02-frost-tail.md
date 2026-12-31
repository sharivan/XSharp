# P02 · X3 USA · Player work after the action returns

**For display 733 charge 2,074 before the pose comparison and
470 after it.** The [request gate](https://github.com/sharivan/XSharp/blob/78be450ea58391343df487a277d8339b13e9d38e/XSharpShared/Engine/Parity/X3ActorDispatchClock.cs)
and [transfer service](https://github.com/sharivan/XSharp/blob/78be450ea58391343df487a277d8339b13e9d38e/XSharpShared/Engine/Parity/X3ActorDisplayClock.cs) already account
for 230 and 3,126. The full return therefore costs 5,900 master
clocks. Charging all 5,900 as extra work would duplicate 3,356.
Of the [8,054 previously unassigned clocks](p02-frost-residual.md)
on that display, these two outer sections account for 2,544.
The remaining 5,510 are inside the phase dispatch.

[Intervals and controls](p02-frost-tail.json) ·
[Native generator](../../../tools/parity/native_x3_frost_tail.py) ·
[Compiled control](../../../tools/parity/managed_x3_frost_tail.py) ·
[Tests](../../../tools/parity/test_x3_frost_tail.py)

## What belongs to the caller

The interval is half-open, from `04:8059` / file `020059` to
`00:D98F` / file `00598F`. It includes the final RTL. Values
are intrinsic master clocks, excluding interrupt time, refresh
and DMA. D=$09D8, DBR=$06, S=$0130 and binary M8/X8 at the
start of all 5,482 calls. The word clears at `04:807C` and
`04:807E` use M16/X8. The [failed allocation control](../native-code/x3/x3-shared-049c1e.md#04807a)
uses X16 in the same instructions. That path is outside this sample.

| Entry | Next boundary | Clocks | Executed work |
| --- | --- | ---: | --- |
| `04:8059` | `04:805C` | 194 | JSR $B180. With $1F40 zero the coordinate crossing check exits immediately. |
| `04:805C` | `04:807A` | 1,460 or 52 | Check +$6E and action +$02. The long path decays slope, adds it to X, decays the flat term, then applies it. |
| `04:807A` | `04:8088` | 210 | Clear the +$9C and +$9E words and byte +$2C. Copy +$65 to +$66. |
| `04:8088` | `04:808B` | 162 | JSR $B380 exits on zero +$70. |
| `04:808B` | `04:8090` | 48 | BIT $0CD3 leaves V clear. BVS falls through. |
| `04:8090` | `04:BCA2` or `04:80A2` | 230 or 174 | Gate owns the 62-clock JSL if taken. |
| `04:BCA2` | `04:80A2` | 944, 3,126 or 4,226 | Transfer through RTL. This interval exists only when called. |
| `04:80A2` | `00:D98F` | 470 | Save the pose pair, update attributes and restore the caller. |

The four displacement calls are `JSR $B876 / $B892 / $B8AC / $B8DE`
at `04:806E / 8071 / 8074 / 8077`. They cost 192, 400, 322 and
374 respectively with both signed terms zero. The comparisons
before them cost 172. An active +$6E bypasses all four on
**37 visits**, at 350–358, 764–768, 3963–3971, 4036–4044, 4364–4368. The 666-clock prefix applies to those
visits. Its saving is 1,408 per call.

## Keep three different tests separate

1. At `04:808B`, bit 6 of $0CD3 forces the call at `04:809E`,
   bypassing both comparisons. No such override occurs here.
2. [The ordinary gate](../native-code/x3/x3-service-04a63c.md#048088)
   compares the **low** byte of +$31 with +$B3. When equal, it
   compares (+$17 & $7F) with +$A4. The recorded table is always
   $CE45 and the saved byte always $45. **1,295 visits** still
   have bit 7 of +$17 set while both comparisons agree. None
   request a transfer. Display 789 is one example.
3. Only after entry does [the service](../native-code/x3/x3-service-04bca2.md#04bca2)
   test bit 7. A clear bit would cost 232 for the short exit.
   Every recorded request has the bit set. Resolve the relative
   word at `05:CE45 + 2 × pose`, using file `02CE45` as base.
   Zero first length means an empty transfer. Otherwise consume
   six-byte records until byte five has bit 7 set. Each record
   adds eight to absolute $00A4 and half its first byte, rounded
   down, to $1F38. Both counters wrap as bytes.

The empty calls are 51, 67, 1221, 1889, 2060, 2124, 2234, 2298, 2314, 2601, 5493. They clear bit 7 and leave the queue
counters unchanged. Display 51 exercises this branch. For a
nonempty list of n records, the body costs 944 + 1,100n − 18.

```asm
04:80A2   8/8  LDA $31     ; Save table low at +$B3.
04:80A6   8/8  LDA $17     ; Mask off bit 7 before saving at player +$A4.
04:80AE   8/8  TRB $7E     ; Clear bit 3. The next STZ clears +$19.
04:80B2   8/8  LDA $11     ; Keep low nibble, OR +$A2 and +$69 into the byte.
04:80BC   8/8  PLD         ; D becomes zero. S becomes $0132.
04:80BD   8/8  PLP         ; P becomes $36. S becomes $0133.
04:80BE   8/8  RTL         ; Return to $00:D98F with S=$0136.
```

Player +$A4 is a **cache** at $0A7C. Absolute $00A4 is the
**queue cursor**. Confusing them can still pass a static pose test.

## Recorded examples and the full comparison

| Display | +$17 | Prior +$A4 | Prefix | Gate | Body | Final +$17 | Cursor | Units | Including return |
| ---: | --- | --- | ---: | ---: | ---: | --- | ---: | ---: | ---: |
| 13 | `00` | `00` | 2,074 | 174 | 0 | `00` | 0 | 0 | 2,718 |
| 47 | `81` | `00` | 2,074 | 230 | 4,226 | `01` | 24 | 33 | 7,000 |
| 51 | `82` | `01` | 2,074 | 230 | 944 | `02` | 0 | 0 | 3,718 |
| 90 | `99` | `19` | 2,074 | 174 | 0 | `99` | 40 | 32 | 2,718 |
| 105 | `83` | `1B` | 2,074 | 230 | 3,126 | `03` | 16 | 24 | 5,900 |
| 350 | `B8` | `38` | 666 | 174 | 0 | `B8` | 0 | 0 | 1,310 |
| 733 | `8A` | `09` | 2,074 | 230 | 3,126 | `0A` | 16 | 32 | 5,900 |
| 789 | `B8` | `38` | 2,074 | 174 | 0 | `B8` | 0 | 0 | 2,718 |
| 828 | `B7` | `36` | 2,074 | 230 | 4,226 | `37` | 24 | 39 | 7,000 |

Of 5,482 visits, 4,373 skip the request, 11 transfer empty lists,
589 transfer two records and 509 transfer three. The compiled
control matched the request flag, both service times, final pose
and both queue counters on **all 5,482**. The four symbol-checked
sources in `ce0f310a6` match `78be450ea`.
This comparison supplies the true boundary inputs from the
[continuous player replay](p02-frost-complete.md). It does not
test an integrated actor schedule.

| Item | Master clocks over the recording |
| --- | ---: |
| Before comparison | 11,317,572 |
| Managed request including JSL | 1,015,972 |
| Managed transfer through RTL | 4,002,632 |
| Cleanup and caller return | 2,576,540 |
| Total | 18,912,716 |

The caller owns 13,894,112 of the total. Each JSON window lists
its inclusive final display, visits and the four component sums
in table order. Each path lists prefix, gate, body, entire return,
occurrences, first and last display. Each example lists display,
six inputs (table, saved low byte, pose, saved pose, cursor, units),
six outputs (request, gate, body, pose, cursor, units), prefix and
entire return.

## Counterexamples outside the recording

* The 512 isolated action and inhibit combinations include actions
  $6E, $70 and $72. Without +$6E their prefixes cost 728, 760 and
  792. A nonzero +$6E takes precedence in all 256 combinations.
* With signed +$A7=−10 and +$B4=−32, the prefix costs 2,370 and
  leaves −2 and zero. With 32 and 32 and a one-pixel lead over
  the previous X, it costs 2,318 and leaves 24 and zero.
* In the [water controls](../native-code/x3/x3-pool-f527-0c.md),
  moving from Y128 to Y129 across line 128 reaches `04:B305`
  with +$74=32. The reverse crossing leaves it zero. With +$70
  set and positive HP, +$71 goes from 59 to 60 before `04:B390`.
  A value of 255 wraps to zero. These probes stop at the next
  service before attempting to allocate any effects.
* Forcing $0CD3=$40 reaches `04:809E` after 2,080 clocks before
  the JSL. Do not apply the ordinary request charge to that case.

## Reproduction

From `tools/parity` use the commands below. The ordinary check
uses the saved data. For `--rom` set `XSHARP_TEST_ROM_X3`.
For a full fresh run also set `XSHARP_TEST_X3_CAPTURES` to the
private scene root and `XSHARP_TEST_X3_STOCK_BUILD` to the trusted
.NET 9 Release output with portable symbols. Use `--write` with
`--replay` to regenerate both files. Only aggregate counters and
the listed boundary fields are published.

```sh
python -B native_x3_frost_tail.py
python -B native_x3_frost_tail.py --rom
python -B -m unittest test_x3_frost_tail
python -B native_x3_frost_tail.py --replay
```
