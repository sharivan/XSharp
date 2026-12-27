# X3 — Blizzard Buffalo, three throw attempts and the final wait

$03:CBBB (headerless file offset $01CBBB). Command eight starts three attempts. The step machine continues through its two recovery markers even after a failed spawn. With room for one projectile, the first biased shot is the only child and the last two visits still spend attempts.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 ID $52, D | +$03 | 1 | Volley step. | `03:CBBD`, `03:CBD6`, `03:CBFB`, `03:CC12` |
| Type 3 ID $52, D | +$0F | 1 | Incoming final marker for the two recovery phases. | `03:CBF5`, `03:CC04` |
| Type 3 ID $52, D | +$39 | 1 | Timer also initialized to three. | `03:CBD2` |
| Type 3 ID $52, D | +$3A | 1 | Attempts remaining. Failure does not refund one. | `03:CBD0`, `03:CC0C` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:CBC2` | `CA CB` | `03` | `03:CBCA` | `03:CBBF` | Orient and seed. |
| `03:CBC4` | `DF CB` | `03` | `03:CBDF` | `03:CBBF` | Attempt on marker bit 6. |
| `03:CBC6` | `F5 CB` | `03` | `03:CBF5` | `03:CBBF` | Wait before recovery. |
| `03:CBC8` | `04 CC` | `03` | `03:CC04` | `03:CBBF` | Wait and repeat or finish. |
| `03:CBCB` | `3F E1 02` | encoded | `02:E13F` | `03:CBCA` | Face the player. |
| `03:CC09` | `3F E1 02` | encoded | `02:E13F` | `03:CC08` | Face the player. |
| `03:CBDB` | `67 B9 04` | encoded | `04:B967` | `03:CBDA` | Select pose. |
| `03:CC00` | `67 B9 04` | encoded | `04:B967` | `03:CBFF` | Select pose. |
| `03:CC17` | `67 B9 04` | encoded | `04:B967` | `03:CC16` | Select pose. |
| `03:CC1C` | `A6 CB` | `03` | `03:CBA6` | `03:CC1B` | Common 30-visit wait. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:CBBB

Entry one visit after $03:CF46.

```asm
; Source    M   X   Instruction       Interpretation
03:CBBB   8   8   SEP #$20          ; D=the $52 body, DBR=$06, incoming M8/X8 after $03:CA0A. SEP explicitly sets M8.
03:CBBD   8   8   LDX $03
03:CBBF   8   8   JMP ($CBC2,X)     ; X8 is +3, an even byte offset in this four-word PB=$03 table.
```

### 03:CBCA

Initialize and orient once.

```asm
; Source    M   X   Instruction       Interpretation
03:CBCA   8   8   JSL $02E13F       ; Subtract body X from player X. Facing bit 6 is set at equality.
03:CBCE   8   8   LDA #$03
03:CBD0   8   8   STA $3A           ; Seed the shared count at three. This byte, not the adjacent timer, is decremented after attempts.
03:CBD2   8   8   STA $39           ; Also write three to the timer, retained through the volley.
03:CBD4   8   8   LDA #$02
03:CBD6   8   8   STA $03           ; Advance to step two. Existing $CBDF waits for bit 6 and calls the shot factory before decrementing regardless of success.
03:CBD8   8   8   LDA #$0A
03:CBDA   8   8   JSL $04B967       ; Pose ten on initialization. The next throw starts with the same pose.
03:CBDE   8   8   RTS
```

### 03:CBF5

Step four. Do not consume a second attempt on a continuing release marker.

```asm
; Source    M   X   Instruction       Interpretation
03:CBF5   8   8   LDA $0F
03:CBF7   8   8   BPL $03:CC03      ; Wait for the final-record bit of the old marker instead of bit 6.
03:CBF9   8   8   LDA #$06
03:CBFB   8   8   STA $03           ; Select the intermediate recovery.
03:CBFD   8   8   LDA #$0C
03:CBFF   8   8   JSL $04B967       ; Pose twelve separates consecutive throws and follows the last one as well.
03:CC03   8   8   RTS
```

### 03:CC04

Step six. Reorient before testing whether another throw exists.

```asm
; Source    M   X   Instruction       Interpretation
03:CC04   8   8   LDA $0F
03:CC06   8   8   BPL $03:CC1A      ; The current animation tick occurs after this decision.
03:CC08   8   8   JSL $02E13F       ; Face the target again even if no attempt remains.
03:CC0C   8   8   LDA $3A
03:CC0E   8   8   BEQ $03:CC1B      ; A zero attempt count is independent of the live shard count in +$3B.
03:CC10   8   8   LDA #$02
03:CC12   8   8   STA $03           ; Otherwise return to step two directly without reseeding from $CBCA.
03:CC14   8   8   LDA #$0A
03:CC16   8   8   JSL $04B967       ; Start pose ten again.
03:CC1A   8   8   RTS
```

### 03:CC1B

Reuse charge recovery.

```asm
; Source    M   X   Instruction       Interpretation
03:CC1B   8   8   JMP $CBA6         ; Tail jump to $CBA6. Its RTS reaches $CA0D with command two and timer 30.
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-blizzard-buffalo.md`
- `docs/parity/native-code/x3/x3-boss-damage.md`
- `docs/parity/native-code/x3/x3-service-03cde0.md`
- `XSharp.Bosses.X3/Controllers/BlizzardBuffaloControl.cs`
- `XSharp.Tests/X3BlizzardBuffaloControlTests.cs`
- `docs/bosses/review/X3-BlizzardBuffalo-details.md`
- `docs/parity/native-code/x3/x3-pool-f8d8-20.md`
- `XSharp.Bosses.X3/BlizzardProjectile.cs`

## Open questions

- Regression. test_volley_recovery_consumes_missed_attempts_on_the_same_markers uses the original stage 02 room, a synthetic decision at t0 and zero, one or three free slots. Attempts occur on t39,97,155 with +$3A then 2,1,0. Commands return to two at t175 in all cases. With three slots the biases are -32,0,+32, and the body pointers at +$38 all equal $0D18.
- XSharp. Throwing and BetweenThrows in BlizzardBuffaloControl have separate accounting for attempts and LiveShards. These tests stop at slot construction. Time to retirement, gameplay pool contention, and the trajectory after the first projectile pass require separate evidence.
