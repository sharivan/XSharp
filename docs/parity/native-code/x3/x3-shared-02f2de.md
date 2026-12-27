# X3 — Nine additional small-effect actions and their release gates

$02:F2DE (headerless file offset $0172DE). Active ID $10 dispatch through $02:F2A7. These are explicit action controls after a real script initialization. They distinguish hold, advance, accelerated movement, replacement, countdown, delta following, absolute following and release notification. The tests establish behavior of these byte offsets without claiming that the supplied parent or descriptor is paired with them during play.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Effect D=$1818+$20*n | +$02 | 1 | Even byte motion displacement supplied explicitly in the tests. | `02:F2A7` |
| Effect D=$1818+$20*n | +$03 | 1 | Offset $0C submits on nonzero. Offset $16 releases on nonzero. | `02:F342`, `02:F3BD` |
| Effect D=$1818+$20*n | +$0B | 1 | Optional replacement selector. Zero means advance. $80 requests selector zero. | `02:F330`, `02:F334`, `02:F33A` |
| Effect D=$1818+$20*n | +$0C | 2 | Source address through DBR=$06. No validation in these three actions. | `02:F391`, `02:F3C3`, `02:F3E3` |
| Effect D=$1818+$20*n | +$0F | 1 | Negative holds for offsets 2 and 6. Negative releases for $14 and $18. | `02:F2DE`, `02:F2F2`, `02:F3AD`, `02:F3DD` |
| Effect D=$1818+$20*n | +$1F | 1 | Horizontal acceleration magnitude in offset $0A. Countdown in $0E. | `02:F328`, `02:F34B` |
| Linked record | +$22 | 4 | Old integer X and Y before the displacement update. | `02:F397`, `02:F3A3` |
| Linked record | +$36 | 1 | Terminal decrement. A zero entry wraps to 255. | `02:F3E5` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `02:F2AE` | `DE F2` | `02` | `02:F2DE` | `02:F2A9` | Offset $02. Hold a terminal image and keep trying normal submission. |
| `02:F2B0` | `EA F2` | `02` | `02:F2EA` | `02:F2A9` | Offset $04. Always advance before ordinary submission. |
| `02:F2B2` | `F2 F2` | `02` | `02:F2F2` | `02:F2A9` | Offset $06. Hold on negative and use the expanded margins. |
| `02:F2B6` | `1A F3` | `02` | `02:F31A` | `02:F2A9` | Offset $0A. Check position before acceleration and resample after movement. |
| `02:F2B8` | `30 F3` | `02` | `02:F330` | `02:F2A9` | Offset $0C. Consume optional animation request, then test submission gate. |
| `02:F2BA` | `4B F3` | `02` | `02:F34B` | `02:F2A9` | Offset $0E. Decrement +$1F before testing for release. |
| `02:F2C0` | `8F F3` | `02` | `02:F38F` | `02:F2A9` | Offset $14. Follow the linked displacement before marker test. |
| `02:F2C2` | `BD F3` | `02` | `02:F3BD` | `02:F2A9` | Offset $16. Gate absolute follow on +$03. |
| `02:F2C4` | `DD F3` | `02` | `02:F3DD` | `02:F2A9` | Offset $18. Notify the linked record on terminal marker. |
| `02:F2E3` | `4A B9 04` | encoded | `04:B94A` | `02:F2E2` | Advance animation. |
| `02:F2E7` | `36 D6 02` | encoded | `02:D636` | `02:F2E6` | Standard submission. |
| `02:F2EB` | `4A B9 04` | encoded | `04:B94A` | `02:F2EA` | Advance animation. |
| `02:F2EF` | `36 D6 02` | encoded | `02:D636` | `02:F2EE` | Standard submission. |
| `02:F2F7` | `4A B9 04` | encoded | `04:B94A` | `02:F2F6` | Advance animation. |
| `02:F2FB` | `11 D6 02` | encoded | `02:D611` | `02:F2FA` | Expanded submission. |
| `02:F31B` | `8A D5 02` | encoded | `02:D58A` | `02:F31A` | Check broad lifetime rectangle. |
| `02:F321` | `28 D9 02` | encoded | `02:D928` | `02:F320` | Clear words at +$00,+$02,+$0E. |
| `02:F325` | `4A B9 04` | encoded | `04:B94A` | `02:F324` | Advance animation. |
| `02:F329` | `F8 D6 02` | encoded | `02:D6F8` | `02:F328` | Accelerate and integrate. |
| `02:F32D` | `36 D6 02` | encoded | `02:D636` | `02:F32C` | Standard submission. |
| `02:F337` | `67 B9 04` | encoded | `04:B967` | `02:F336` | Select animation. |
| `02:F33F` | `4A B9 04` | encoded | `04:B94A` | `02:F33E` | Advance animation. |
| `02:F348` | `36 D6 02` | encoded | `02:D636` | `02:F347` | Standard submission. |
| `02:F350` | `28 D9 02` | encoded | `02:D928` | `02:F34F` | Clear words at +$00,+$02,+$0E. |
| `02:F354` | `4A B9 04` | encoded | `04:B94A` | `02:F353` | Advance animation. |
| `02:F358` | `36 D6 02` | encoded | `02:D636` | `02:F357` | Standard submission. |
| `02:F3B2` | `28 D9 02` | encoded | `02:D928` | `02:F3B1` | Clear words at +$00,+$02,+$0E. |
| `02:F3B6` | `36 D6 02` | encoded | `02:D636` | `02:F3B5` | Standard submission. |
| `02:F3BA` | `4A B9 04` | encoded | `04:B94A` | `02:F3B9` | Advance animation. |
| `02:F3D2` | `4A B9 04` | encoded | `04:B94A` | `02:F3D1` | Advance animation. |
| `02:F3D6` | `36 D6 02` | encoded | `02:D636` | `02:F3D5` | Standard submission. |
| `02:F3DA` | `28 D9 02` | encoded | `02:D928` | `02:F3D9` | Clear words at +$00,+$02,+$0E. |
| `02:F3EB` | `28 D9 02` | encoded | `02:D928` | `02:F3EA` | Clear words at +$00,+$02,+$0E. |
| `02:F3EF` | `4A B9 04` | encoded | `04:B94A` | `02:F3EE` | Advance animation. |
| `02:F3F3` | `36 D6 02` | encoded | `02:D636` | `02:F3F2` | Standard submission. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 02:F2A7

Active $02:F263 path. Entry D is the effect, DBR=$06, M8/X8 and decimal clear.

```asm
; Source    M   X   Instruction       Interpretation
02:F2A7   8   8   LDX $02           ; Treat +$02 as an unscaled byte displacement. The tests set it explicitly after the first pass.
02:F2A9   8   8   JMP ($F2AC,X)     ; Use PBR=$02 for the table and target. No range or evenness check here.
```

### 02:F2DE

Offset $02. Hold versus advance.

```asm
; Source    M   X   Instruction       Interpretation
02:F2DE   8   8   LDA $0F           ; N from the script marker. The effect remains allocated on either branch.
02:F2E0   8   8   BMI $02:F2E6      ; Skip only the script tick if negative.
02:F2E2   8   8   JSL $04B94A       ; Nonnegative advances once.
02:F2E6   8   8   JML $02D636       ; Try the normal submission rectangle X [-32,288), Y [-32,256), relative to the camera.
```

### 02:F2EA

Offset $04. No local marker or lifetime test.

```asm
; Source    M   X   Instruction       Interpretation
02:F2EA   8   8   JSL $04B94A       ; Even a negative marker permits an animation tick.
02:F2EE   8   8   JML $02D636       ; Same normal margins after the tick.
```

### 02:F2F2

Offset $06. Different margins with the same hold condition as $02.

```asm
; Source    M   X   Instruction       Interpretation
02:F2F2   8   8   LDA $0F           ; Read +$0F as a byte.
02:F2F4   8   8   BMI $02:F2FA      ; Negative holds the current duration.
02:F2F6   8   8   JSL $04B94A       ; Otherwise advance first.
02:F2FA   8   8   JML $02D611       ; Wider rectangle X [-96,352), Y [-80,304). Failing it clears +$0E without freeing the slot.
```

### 02:F31A

Offset $0A. Position test before any motion or script update.

```asm
; Source    M   X   Instruction       Interpretation
02:F31A   8   8   JSL $02D58A       ; Unsigned comparisons of biased word differences yield C clear for X [-64,320), Y [-64,288).
02:F31E   8   8   BCC $02:F324      ; The input marker is irrelevant here. Negative can continue even though X2 offset $0A releases.
02:F320   8   8   JML $02D928       ; Old position outside. Do not accelerate back in.
```

### 02:F324

Offset $0A, in range at entry.

```asm
; Source    M   X   Instruction       Interpretation
02:F324   8   8   JSL $04B94A       ; Consume a script tick before physics.
02:F328   8   8   JSL $02D6F8       ; Subtract zero-extended +$1F from VX and +$1E from upward speed, each modulo 65536, then add signed VX to X and subtract signed upward speed from Y in Q8.
02:F32C   8   8   JML $02D636       ; Use the updated integer position and the narrower normal bounds. Missing this check alone leaves the slot allocated.
```

### 02:F330

Offset $0C. A nonzero request has priority over advancement.

```asm
; Source    M   X   Instruction       Interpretation
02:F330   8   8   LDA $0B           ; Reuse the parameter byte that was consumed by first dispatch.
02:F332   8   8   BEQ $02:F33E      ; Check Z before masking. A zero byte means no change.
02:F334   8   8   AND #$7F          ; Strip bit 7. The request $80 selects script zero.
02:F336   8   8   JSL $04B967       ; Initialize with the current +$16 group.
02:F33A   8   8   STZ $0B           ; Clear the request once.
02:F33C   8   8   BRA $02:F342      ; Skip a same-visit tick of the new script.
```

### 02:F33E

Offset $0C. Common gate after replacement or ordinary tick.

```asm
; Source    M   X   Instruction       Interpretation
02:F33E   8   8   JSL $04B94A       ; A zero request reaches the script tick.
02:F342   8   8   LDA $03           ; Read the submission gate even when the script was replaced.
02:F344   8   8   BNE $02:F347      ; Any nonzero byte, including $80, requests submission.
02:F346   8   8   RTL               ; Zero returns without entering the camera or queue service.
```

### 02:F347

Allowed submission.

```asm
; Source    M   X   Instruction       Interpretation
02:F347   8   8   JML $02D636       ; Standard rectangle.
```

### 02:F34B

Offset $0E. Countdown replaces marker lifetime.

```asm
; Source    M   X   Instruction       Interpretation
02:F34B   8   8   DEC $1F           ; Eight-bit decrement. Starting at zero wraps to 255.
02:F34D   8   8   BNE $02:F353      ; Z clear continues, regardless of marker.
02:F34F   8   8   JML $02D928       ; One to zero releases before any tick or queue write.
```

### 02:F353

Countdown still running.

```asm
; Source    M   X   Instruction       Interpretation
02:F353   8   8   JSL $04B94A       ; Advance once.
02:F357   8   8   JML $02D636       ; Try standard submission.
```

### 02:F38F

Offset $14. Integer displacement is applied even on the release visit.

```asm
; Source    M   X   Instruction       Interpretation
02:F38F   8   8   REP #$30          ; Widen A and both indices.
02:F391  16  16   LDX $0C           ; Read a WRAM slot address, without checking its header or ID.
02:F393  16  16   LDA $0005,X
02:F396  16  16   SEC
02:F397  16  16   SBC $0022,X       ; Current X minus old X at source +$22. SEC makes this an exact word difference.
02:F39A  16  16   CLC
02:F39B  16  16   ADC $05           ; CLC before adding the displacement to the effect X. Leave +$04 unchanged.
02:F39D  16  16   STA $05
02:F39F  16  16   LDA $0008,X
02:F3A2  16  16   SEC
02:F3A3  16  16   SBC $0024,X       ; Current Y minus old Y at source +$24.
02:F3A6  16  16   CLC
02:F3A7  16  16   ADC $08           ; Add modulo 65536. Keep +$07.
02:F3A9  16  16   STA $08
02:F3AB  16  16   SEP #$30          ; Both widths back to eight.
02:F3AD   8   8   LDA $0F
02:F3AF   8   8   BPL $02:F3B5      ; Inspect the effect marker only now.
02:F3B1   8   8   JML $02D928       ; Release leaves both updated coordinates behind.
```

### 02:F3B5

Offset $14. Submit before advancing.

```asm
; Source    M   X   Instruction       Interpretation
02:F3B5   8   8   JSL $02D636       ; Attempt normal submission, even with a stale source link.
02:F3B9   8   8   JML $04B94A       ; Tail to the script tick regardless of the submission result.
```

### 02:F3BD

Offset $16. Gate before copying absolute source position.

```asm
; Source    M   X   Instruction       Interpretation
02:F3BD   8   8   LDA $03           ; Read +$03, independently of +$0F.
02:F3BF   8   8   BNE $02:F3D9      ; Nonzero releases before the source pointer is read.
02:F3C1   8   8   REP #$30          ; Word copy with X16.
02:F3C3  16  16   LDX $0C           ; Use linked address without a liveness check.
02:F3C5  16  16   LDA $0005,X
02:F3C8  16  16   STA $05           ; Replace integer X while retaining the existing fraction.
02:F3CA  16  16   LDA $0008,X
02:F3CD  16  16   STA $08           ; Replace integer Y in the same way.
02:F3CF  16  16   SEP #$30          ; Back to byte registers.
02:F3D1   8   8   JSL $04B94A       ; Tick even with bit 7 set in +$0F.
02:F3D5   8   8   JML $02D636       ; Submit after the tick.
```

### 02:F3D9

Offset $16 release.

```asm
; Source    M   X   Instruction       Interpretation
02:F3D9   8   8   JML $02D928       ; No copy, tick or queue request.
```

### 02:F3DD

Offset $18. Terminal callback.

```asm
; Source    M   X   Instruction       Interpretation
02:F3DD   8   8   LDA $0F           ; Test the marker before advancing.
02:F3DF   8   8   BPL $02:F3EE      ; Nonnegative takes the ordinary route.
02:F3E1   8   8   REP #$10          ; Widen only X and Y.
02:F3E3   8  16   LDX $0C           ; Read the slot pointer. No identity check.
02:F3E5   8  16   DEC $0036,X       ; Decrement one byte at link+$36. No saturation. X2 uses link+$35.
02:F3E8   8  16   SEP #$10          ; Restore byte indices.
02:F3EA   8   8   JML $02D928       ; Clear the effect header after the linked write.
```

### 02:F3EE

Offset $18, live at entry.

```asm
; Source    M   X   Instruction       Interpretation
02:F3EE   8   8   JSL $04B94A       ; Tick the script. Delay any release until a later entry.
02:F3F2   8   8   JML $02D636       ; Tail to the normal rectangle.
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-shared-04b66b.md`
- `docs/parity/native-code/x3/x3-shared-02f36f.md`
- `docs/parity/native-code/x3/x3-shared-07fd20.md`
- `docs/parity/native-code/x3/x3-actor-14.md`
- `docs/parity/native-code/x3/x3-actor-17.md`
- `docs/parity/native-code/x3/x3-actor-39.md`
- `docs/parity/native-code/x3/x3-actor-notor-banger.md`
- `docs/parity/native-code/x3/x3-pool-f7a8-24.md`
- `docs/parity/native-code/x2/x2-actor-refleczer.md`
- `XSharp/Engine/Entities/Effects/X3FrostTrail.cs`
- `tools/parity/test_x3_tail_dispatch.py`

## Open questions

- Regression. test_x3_small_effect_steps.py controls each offset after a direct $01:ECCC request and one real setup scan. It replaces +$02,+$0F,+$13 and the source pointer. These are deliberately artificial entries. The controls bracket each half-open camera margin, motion across an edge, signed overflow, timer wrap, selector $80, linked coordinate wrap and a stale source with zero header. See x3-shared-01eccc for the separate result without action edits.
- X2. Matching synthetic action tests through $03:EAC3 show a negative marker at (0,0) releases immediately at $03:EB84 while X3 ticks and integrates. The X2 $03:EC45 terminal notification alters +$35. Neither title checks the parent ID on those terminal writes. This comparison does not establish an X3 equivalent of the Refleczer emitter.
- XSharp. X3FrostTrail samples its emitter after weapon updates and falls back to its own origin when the emitter is gone. That controller corresponds to offset $12 in x3-shared-02f36f. The delta and absolute copies here have no such liveness check. No natural X3 pairing of these actions with that trail is asserted. Resolve producer and slot lifetime before changing any effect controller.
