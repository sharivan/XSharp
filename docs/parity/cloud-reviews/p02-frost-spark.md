# P02 / P04 · X3 USA · the spark during damage recoil

**Test the new marker on the player. Test the previous marker on
the spark.** The small effect $0B/$00 occupies $18F8 on 3187–3203.
Blocking that single request in the native run gives the exact
four slot addresses of the [compiled second burst](p02-frost-piece-host.md)
on 3191. No change to the fragment constructor is needed to obtain
that address sequence in the trial.

## Two independent occurrences

The uninterrupted Catfish replay from pause has 5,482 player
phase calls. Of 41 entries to 04:B497, 37 come from 04:8AAE
(ground dash), two from 04:8B28 (air dash) and two from
04:86F4 (recoil). The latter are the only $0B/$00 births.

| Observation | Player action $0E | Slot | X,Y fractions retained | Effect +$0F becomes $80 | Header clears |
|---:|---|---|---|---:|---:|
| 3187 | 3183–3213 | $18F8 | $60,$80 | 3203 | 3204 |
| 3565 | 3561–3591 | $18D8 | $40,$90 | 3581 | 3582 |

In both cases the incoming player marker is zero. The player
clock advances to $3F:CFB6, a one-visit entry with marker $01.
At 04:86E6 the CPU sees this **updated** value. The body bit
of $1FD1=$DA is clear and +$B6 is zero. With D=$09D8 and
DBR=$06, the helper saves subtype zero in $0000, claims the
first free word, writes ID $0B and stores +$A2 OR +$69 = $60
at child +$11. The initialized value there is $62. Coordinates
are written by the effect pass after that reservation.

Of 62 recoil dispatches, 58 reach 04:86E6. The two outer
visits of each interval take other paths. The following costs
start at this marker read and stop before 04:8244. Include the
return only once because the call to 04:B497 is a tail jump.

| Observation | Leading words read | To 04:B497 | To 04:B4A2 | To return | Intrinsic master clocks |
|---|---:|---:|---:|---:|---:|
| 56 clear markers | 0 | — | — | — | 108 each |
| 3187 | 8 | 164 | 1,538 | 354 | 2,056 |
| 3565 | 7 | 164 | 1,364 | 354 | 1,882 |

## What keeps the slot occupied

The [shared producer and handler](../native-code/x3/x3-service-04b497.md)
dispatch subtype zero through $06:D8C7 to selector zero in group $60.
The long pointer at $3F:8120 reaches $3F:DA11, whose first word
adds four. The script starts at $3F:DA15. Each row contains duration,
flags and image ID. These IDs describe the original animation clock.

| Age from birth | Cursor | Image ID | Remaining calls | +$0F |
|---|---|---:|---|---|
| 0–3 | $DA15 | 0 | 4 to 1 | $00 |
| 4–7 | $DA18 | 1 | 4 to 1 | $00 |
| 8–11 | $DA1B | 2 | 4 to 1 | $00 |
| 12–15 | $DA1E | 3 | 4 to 1 | $00 |
| 16 | $DA21 | 4 | 4 | $80 |
| 17 | $DA21 | 4 | still 4 after release | $00 |

At birth only the initialization path runs. Each later visit copies
the current player integer X and Y first, preserving the slot's
fractions. Then $06:D8CA requires player action $0E. A set sign bit
in the incoming effect marker causes immediate release. On 3204 the
record therefore still takes X=$0778, Y=$0473 before it clears.
The same order leaves $076A,$046A on 3582. On a continuing visit
visibility precedes the clock. The terminal marker is visible to
the lifetime test **one visit after** the clock loads it.

## Controls for the engine

In three separate CPU trials alter one predicate for one test
on 3187 and immediately restore its input. Clear the player's
marker bit zero, set the body bit, or make +$B6 nonzero. Each
trial yields the same low WRAM as the other two on 3187–3191.
The recorded and alternate choices on 3191 are as follows.

| Case | First | Second | Third | Fourth |
|---|---|---|---|---|
| Recorded | $18D8 | $1918 | $19D8 | $19F8 |
| Without spark | $18D8 | $18F8 | $1918 | $19D8 |

The [first different fraction on 3166](p02-frost-reuse.md)
precedes all three trials. This result explains the later
slot choice only. At both recoils a forced marker one visit
early allocates the same slot. A marker one visit late, **in
addition to** the normal request, creates another spark in the
next slot. An action mismatch on age one removes the spark.
Clearing only the terminal sign for the release test keeps it
alive with three calls remaining.

For the pinned build, inspect the [recoil transition](https://github.com/sharivan/XSharp/blob/2be5ebaed041f79c030de4468007b8c237e3418b/XSharp/Engine/Entities/PlayerX3RecoilPresentation.cs#L19-L58)
together with the [dash-specific lifetime](https://github.com/sharivan/XSharp/blob/2be5ebaed041f79c030de4468007b8c237e3418b/XSharp/Engine/Entities/Effects/X3GroundDashSpark.cs#L54-L79).
The latter follows action $14 and retains the original position.
A recoil effect requires the separate $0E test, fresh integer
coordinates and selector zero. These measurements predict pool
occupancy. They do not establish complete rendering parity.

## Selected instructions

```text
Bus      File    M  X   Instruction
04:86E6  0206E6   8  8  LDA $0F          ; updated player marker
04:86E8  0206E8   8  8  LSR A            ; move bit zero into C
04:86E9  0206E9   8  8  BCC $04:86F7     ; clear skips request
04:86EE  0206EE   8  8  BIT #$04         ; Z set on $DA
04:86F4  0206F4   8  8  JMP $B497        ; subtype zero, share tail return
04:B497  023497   8  8  LDY $B6          ; nonzero skips allocation
04:B49E  02349E   8  8  JSL $02D859      ; first free leading word
04:B4A2  0234A2   8 16  BNE $04:B4B9     ; Z set on success
04:B4B6  0234B6   8 16  STA $000B,X      ; write subtype zero
01:F5FD  00F5FD   8  8  JML $04B967      ; animation setup without a first tick
01:F60A  00F60A  16  8  STA $05          ; follow integer player X
01:F60F  00F60F  16  8  STA $08          ; follow integer player Y
01:F616  00F616   8  8  CMP $D8CA,X      ; DBR $06, subtype zero requires action $0E
01:F61B  00F61B   8  8  LDA $0F          ; incoming effect marker
01:F61D  00F61D   8  8  BPL $01:F623     ; N clear permits visibility and clock
01:F61F  00F61F   8  8  JML $02D928      ; release before ticking
01:F627  00F627   8  8  JML $04B94A      ; clock runs after visibility
```

## Reproduce

Run `python -B native_x3_frost_spark.py` from `tools/parity`
to check this page or add `--write` to regenerate it.
Use `--rom` with `XSHARP_TEST_ROM_X3` for instruction and
pointer checks. With the private `XSHARP_TEST_X3_CAPTURES`
root, `--windows` compares the two 29-visit windows and runs
eleven isolated trials. Add `--replay` to check the entire
cohort from pause. Run `python -B -m unittest test_x3_frost_spark`
for the regression cases.
