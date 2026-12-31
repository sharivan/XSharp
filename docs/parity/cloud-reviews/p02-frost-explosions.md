# P02 / P04 · X3 USA · When to release the $02/$05 explosion

**Count 22 eligible animation updates after setup.** In this recording
the slot is freed on the update that loads the negative marker. The
last row retains a duration of two. Neither count is spent. An earlier
loss of visibility can instead remove the effect before a tick.

For ENG-20261231-01, this explains the 13 Crablaster reservations in
the [piece allocation control](p02-frost-piece-reservations.md).
The same clock covers five [Earth Commander](../native-code/x3/x3-actor-earth-commander.md)
and two [rotor](../native-code/x3/x3-pool-f8d8-03.md) requests.
The [$0B/$00 recoil spark](p02-frost-spark.md) checks the old event
before advancing. Sharing that rule would keep this explosion too long.

## Producer order and release

For each transition from a free record to $02/$05 in the P02 sample
series, replay the scheduler from the preceding wait. D identifies
the requester. Count stores of type $2B at $02:D9EB by that same D
in this pass before $04:D6BE. There are 72 such stores. At 4466
the trace shows the effect without a preceding same-owner $2B.
The trace alone does not explain that difference.

| Claim | Producer and ID | D | Earlier $2B | Slot | Retained X,Y fractions | Missed updates | Freed |
| ---: | --- | --- | ---: | --- | --- | ---: | ---: |
| 291 | Crablaster $11 | $0D58 | 4 | $1958 | $90, $80 | 0 | 313 |
| 721 | Crablaster $11 | $0D58 | 4 | $1958 | $90, $C0 | 1 | 744 |
| 787 | Crablaster $11 | $0DD8 | 4 | $1AD8 | $00, $00 | 7 | 816 |
| 1415 | Crablaster $11 | $0D58 | 4 | $1958 | $90, $00 | 0 | 1437 |
| 1570 | Crablaster $11 | $0DD8 | 4 | $1958 | $90, $00 | 0 | 1592 |
| 2034 | Earth Commander $06 | $0D98 | 4 | $1958 | $90, $00 | 0 | 2056 |
| 2044 | Rotor $03 | $1358 | 2 | $19B8 | $00, $70 | 0 | 2066 |
| 2059 | Earth Commander $06 | $0D58 | 4 | $1AB8 | $00, $D0 | 0 | 2081 |
| 2254 | Crablaster $11 | $0DD8 | 4 | $1958 | $90, $F0 | 0 | 2276 |
| 2838 | Crablaster $11 | $0D58 | 4 | $1978 | $60, $70 | 0 | 2860 |
| 2904 | Crablaster $11 | $0DD8 | 4 | $19B8 | $00, $70 | 3 | 2929 |
| 2974 | Earth Commander $06 | $0D98 | 4 | $1938 | $00, $B0 | 0 | 2996 |
| 3019 | Crablaster $11 | $0D98 | 4 | $1958 | $90, $B0 | 0 | 3041 |
| 3140 | Crablaster $11 | $0D98 | 4 | $18D8 | $40, $40 | 0 | 3162 |
| 3192 | Earth Commander $06 | $0D58 | 4 | $1A98 | $80, $20 | 0 | 3214 |
| 3936 | Crablaster $11 | $0D58 | 4 | $18D8 | $40, $50 | 0 | 3958 |
| 4013 | Crablaster $11 | $0DD8 | 4 | $19B8 | $00, $30 | 9 | 4044 |
| 4322 | Crablaster $11 | $0DD8 | 4 | $1958 | $90, $60 | 1 | 4345 |
| 4376 | Rotor $03 | $1358 | 2 | $1998 | $00, $80 | 0 | 4398 |
| 4466 | Earth Commander $06 | $0D58 | 0 | $1858 | $00, $08 | 0 | 4488 |

The 481 observations across these intervals include 20 setups,
440 ticks, 12 holds (734, 788, 790, 792, 794, 796, 801, 805, 2905, 2911, 2917, 4337) and nine
restricted passes. At 4034, $19B8 has cursor $85B0 and one count
left. During 4035–4043, $1F29 is set and this owner receives no call.
On 4044 the next admitted pass loads $85B3 and frees the slot. A
fixed display deadline after 4013 would have expired nine visits early.

## Clock and fields

With DBR $06, the allocator searches the $20-byte records beginning
at $1818. The integer stores leave +$04 and +$07 untouched. On the
[effect pass](../native-code/x3/x3-pool-f527-02.md), D is the allocated
record. +$01 distinguishes setup from subsequent visits. Group $08
at +$16 indexes $3F:8018 (file 1F8018) for $3F:8570.
Selector $05 at +$0B indexes $3F:857A (file 1F857A).
Add its word $0028 to the group base. DBR becomes $3F for the row reads
and returns to $06. The image column excludes the high bit at +$17.

| Age on entry to row | Bus | File | +$13 | +$0F | Image |
| ---: | --- | --- | ---: | --- | --- |
| 0 | $3F:8598 | 1F8598 | 1 | $00 | $05 |
| 1 | $3F:859B | 1F859B | 2 | $00 | $06 |
| 3 | $3F:859E | 1F859E | 3 | $00 | $05 |
| 6 | $3F:85A1 | 1F85A1 | 3 | $00 | $07 |
| 9 | $3F:85A4 | 1F85A4 | 3 | $00 | $08 |
| 12 | $3F:85A7 | 1F85A7 | 3 | $00 | $09 |
| 15 | $3F:85AA | 1F85AA | 3 | $00 | $0A |
| 18 | $3F:85AD | 1F85AD | 2 | $00 | $0B |
| 20 | $3F:85B0 | 1F85B0 | 2 | $00 | $0D |
| 22 | $3F:85B3 | 1F85B3 | 2 | $80 | $0D |

At retirement the observer at $01:F34A sees +$0F = $80. After the
three word clears the next sample has zero at +$0F. Use +$14 and
+$13 or inspect the branch to distinguish terminal retirement from
the visibility exit. Six isolated trials vary initialization, visibility,
marker, countdown and cursor in private WRAM. Zero visibility jumps
directly to release. A pre-existing negative marker with two counts
still spends one tick before the branch.

## Instruction anchors

M and X give operand widths in bits. The listing selects the relevant
instructions and omits intervening operations. Only this X3 revision
and this captured cohort are covered. Rendering, damage and the
managed schedule remain separate checks.

```text
Bus      File    M  X   Instruction
04:D6B3  0256B3   8 16  JSL $02D859      ; find first free word, X returns its address
04:D6B7  0256B7   8 16  BNE $04:D6DE     ; Z clear skips all stores
04:D6B9  0256B9   8 16  INC $0000,X      ; mark occupied
04:D6BE  0256BE   8 16  STA $000A,X      ; type $02
04:D6C4  0256C4   8 16  STA $0016,X      ; group from $04
04:D6CA  0256CA   8 16  STA $000B,X      ; selector from $05
04:D6CD  0256CD   8 16  STZ $0018,X      ; reset auxiliary byte
04:D6D0  0256D0   8 16  REP #$20         ; widen A
04:D6D5  0256D5  16 16  STA $0005,X      ; integer X from $00
04:D6DB  0256DB  16 16  STA $0008,X      ; integer Y from $02
01:F31C  00F31C   8  8  LDA $01          ; D now addresses the effect
01:F31E  00F31E   8  8  BNE $01:F342     ; skip setup on later calls
01:F320  00F320   8  8  INC $01          ; enter running state
01:F33A  00F33A   8  8  JSL $04B967      ; load first row, no decrement
01:F33E  00F33E   8  8  JML $02D636      ; submit through common path
01:F342  00F342   8  8  LDA $0E          ; remaining display flags
01:F344  00F344   8  8  BEQ $01:F352     ; zero retires before the tick
01:F346  00F346   8  8  JSL $04B94A      ; decrement and reload on expiry
04:B998  023998  16  8  STA $14          ; row cursor, X is 16 on setup
04:B99E  02399E   8  8  STA $13          ; new duration
04:B9A4  0239A4   8  8  STA $0F          ; new event bits
01:F34A  00F34A   8  8  LDA $0F          ; inspect the resulting marker
01:F34C  00F34C   8  8  BMI $01:F352     ; N set retires immediately
01:F34E  00F34E   8  8  JML $02D636      ; ordinary submission
01:F352  00F352   8  8  JML $02D928      ; release without submission
02:D928  015928   8  8  REP #$20         ; widen clears
02:D92A  01592A  16  8  STZ $00          ; free leading word
02:D92C  01592C  16  8  STZ $02          ; clear next word
02:D92E  01592E  16  8  STZ $0E          ; clear display and event
```

## Reproduce

From `tools/parity`, run `python -B native_x3_frost_explosions.py`
to verify the page or add `--write` to regenerate it. Use `--rom`
with `XSHARP_TEST_ROM_X3` for decoding, directory checks and the
six isolated controls. Use `--replay` with that ROM and the private
`XSHARP_TEST_X3_CAPTURES` root for the full census and all 20 CPU
windows. Run `python -B -m unittest test_x3_frost_explosions`
for regression tests.
