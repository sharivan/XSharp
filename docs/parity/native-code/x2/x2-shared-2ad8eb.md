# X2 — Two alternating effect regions at Sigma Virus defeat

Entry `$2A:D8EB` at file offset `$1558EB` in the unheadered image. The defeat loop calls this helper at $2A:D68F even when $08A4 skips scale, transform and layer updates. The last scale decrement in action $18 increments $08A5 before returning to the caller. A nonzero value admits two consecutive $08:E10B requests on that same visit. D points to the body, DBR=$06 and M8/X8. Word A writes two successive sets of five scratch words. Each callee restores M16/X8. The local return is M8/X8. Both sets use source integer X minus 32 plus a draw masked by 63. The first Y offset is -96 plus a draw masked by 96 on even ticks. The second is 16 plus a draw masked by 40 on ticks divisible by four. All sums wrap to words. The two Y ranges are sparse.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Sigma Virus D | +$02 | 1 | Action $18 to $1A, then $1C. | `2A:D679`, `2A:D894`, `2A:D896`, `2A:D89D`, `2A:D89F` |
| Sigma Virus D | +$05 | 2 | Integer X. Terminal position retains the high byte. | `2A:D885`, `2A:D910`, `2A:D932` |
| Sigma Virus D | +$08 | 2 | Integer Y. Terminal position retains the high byte. | `2A:D889`, `2A:D910`, `2A:D932` |
| Sigma Virus D | +$39 | 1 | Countdown under action $1A. | `2A:D881`, `2A:D899` |
| Low WRAM | $0880 | 1 | Scale countdown. | `2A:D872`, `2A:D875` |
| Low WRAM | $08A4 | 1 | Skips the local layer and transform work. | `2A:D67E`, `2A:D87C` |
| Low WRAM | $08A5 | 1 | Independent emitter gate. Any nonzero byte enters. | `2A:D88B`, `2A:D8EB`, `2A:D8EE` |
| Low WRAM | $0000 | 4 | Two signed position biases overwritten by final coordinates on an eligible attempt. | `2A:D8F5`, `2A:D8FB`, `2A:D917`, `2A:D91D` |
| Low WRAM | $0004 | 4 | Two position masks. The helper reuses this space after applying them. | `2A:D901`, `2A:D907`, `2A:D923`, `2A:D929` |
| Low WRAM | $0008 | 2 | Timing mask, tested as a byte in the shared emitter. | `2A:D90D`, `2A:D92F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `2A:D6C0` | `72 D8` | `2A` | `2A:D872` | `2A:D67B` | Terminal scale action $18. |
| `2A:D6C2` | `99 D8` | `2A` | `2A:D899` | `2A:D67B` | Delay action $1A. |
| `2A:D690` | `EB D8` | `2A` | `2A:D8EB` | `2A:D68F` | Request bursts independently of the earlier skip. |
| `2A:D891` | `1E 85 00` | encoded | `00:851E` | `2A:D890` | Send the transition request before the two region checks. |
| `2A:D911` | `0B E1 08` | encoded | `08:E10B` | `2A:D910` | Command and position gates are independent. The helper restores M16. |
| `2A:D933` | `0B E1 08` | encoded | `08:E10B` | `2A:D932` | Make the second attempt regardless of the first result. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 2A:D679

Defeat action dispatch in x2-shared-2ac082.

```asm
; Source    M   X   Instruction       Interpretation
2A:D679   8   8   LDX $02
2A:D67B   8   8   JSR ($D6A8,X)     ; Use the even action offset as a word index.
2A:D67E   8   8   LDA $08A4
2A:D681   8   8   BNE $2A:D68F      ; After terminal repositioning bypass the layer and transform helpers.
```

### 2A:D68F

Both routes meet here.

```asm
; Source    M   X   Instruction       Interpretation
2A:D68F   8   8   JSR $D8EB         ; Request bursts independently of the earlier skip.
```

### 2A:D872

Last scale decrement in x2-shared-2add04.

```asm
; Source    M   X   Instruction       Interpretation
2A:D872   8   8   DEC $0880
2A:D875   8   8   BNE $2A:D898      ; Wait for a zero result.
2A:D877   8   8   LDA #$13
2A:D879   8   8   STA $00C1         ; Hide the affected layer.
2A:D87C   8   8   INC $08A4         ; Skip future layer and transform updates.
2A:D87F   8   8   LDA #$F0
2A:D881   8   8   STA $39           ; Delay 240 visits.
2A:D883   8   8   LDA #$80
2A:D885   8   8   STA $05           ; Low integer X only.
2A:D887   8   8   LDA #$80
2A:D889   8   8   STA $08           ; Low integer Y only.
2A:D88B   8   8   INC $08A5         ; Enable this shared emitter.
2A:D88E   8   8   LDA #$7C
2A:D890   8   8   JSL $00851E       ; Send the transition request before the two region checks.
2A:D894   8   8   INC $02           ; Advance to the countdown.
2A:D896   8   8   INC $02
2A:D898   8   8   RTS
```

### 2A:D899

The following delay.

```asm
; Source    M   X   Instruction       Interpretation
2A:D899   8   8   DEC $39
2A:D89B   8   8   BNE $2A:D8A1      ; Stay here until the timer reaches zero.
2A:D89D   8   8   INC $02           ; Advance to the next action, retaining the emitter gate.
2A:D89F   8   8   INC $02
2A:D8A1   8   8   RTS
```

### 2A:D8EB

Set up two independent mask and bias records in shared scratch.

```asm
; Source    M   X   Instruction       Interpretation
2A:D8EB   8   8   LDA $08A5
2A:D8EE   8   8   BEQ $2A:D938      ; Return on zero, leaving Z set.
2A:D8F0   8   8   REP #$20          ; Widen A to write five words.
2A:D8F2  16   8   LDA #$FFE0
2A:D8F5  16   8   STA $0000         ; Bias X by minus 32.
2A:D8F8  16   8   LDA #$FFA0
2A:D8FB  16   8   STA $0002         ; Bias Y by minus 96.
2A:D8FE  16   8   LDA #$003F
2A:D901  16   8   STA $0004         ; Mask X with 63.
2A:D904  16   8   LDA #$0060
2A:D907  16   8   STA $0006         ; Mask Y with 96, selecting bits five and six.
2A:D90A  16   8   LDA #$0001
2A:D90D  16   8   STA $0008         ; Test bit zero of $09CC.
2A:D910  16   8   JSL $08E10B       ; Command and position gates are independent. The helper restores M16.
2A:D914  16   8   LDA #$FFE0
2A:D917  16   8   STA $0000         ; Reset X bias after the first call may have replaced it.
2A:D91A  16   8   LDA #$0010
2A:D91D  16   8   STA $0002         ; Second region begins 16 pixels below the source.
2A:D920  16   8   LDA #$003F
2A:D923  16   8   STA $0004         ; Keep the X mask.
2A:D926  16   8   LDA #$0028
2A:D929  16   8   STA $0006         ; Mask Y with 40, selecting bits three and five.
2A:D92C  16   8   LDA #$0003
2A:D92F  16   8   STA $0008         ; Test the low two tick bits.
2A:D932  16   8   JSL $08E10B       ; Make the second attempt regardless of the first result.
2A:D936  16   8   SEP #$20          ; Restore byte A.
2A:D938   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-shared-2add04.md`
- `docs/parity/native-code/x2/x2-shared-2ac082.md`
- `docs/parity/native-code/x2/x2-shared-03909e.md`
- `docs/parity/native-code/x2/x2-pool-f653-02.md`
- `docs/parity/native-code/x2/x2-service-00851e.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-05.md`
- `docs/bosses/X2.md`
- `XSharp/Engine/Entities/Enemies/Bosses/Sigma/SigmaVirus.cs`
- `XSharp.Enemies.X2/Enemies/Functional/CannonDriverEffects.cs`
- `XSharp/Engine/RNG.cs`
- `tools/parity/test_x2_bank2a_services.py`

## Open questions

- Regression follows the action dispatcher from the final two scale decrements through all 240 visits of the next delay. $08A5 controls requests independently of $08A4. The transition visit writes $80 only to the low integer bytes, keeping high bytes in the sample at $0E and $0D. A 240 countdown is a delay until action $1C. The common helper remains enabled on the exit visit.
- Sixteen phase residues crossed with zero, one or two free slots exercise both masks. Y displacements are {-96,-64,-32,0} and {16,24,48,56}. At tick zero each call draws once for the spatial command then twice for position before allocation. Both calls together consume six draws under complete exhaustion. One free slot goes to the first region. For an even tick outside a multiple of four only that region draws. Odd ticks still rebuild the scratch words.
- CannonDriverEffects.Burst has a comparable command-before-position order for a different mask, gate and bias. Calling its fixed settings twice would change both the RNG cadence and coordinates. The SigmaVirus stub has no corresponding emitter. Capture actual contention, event timing and termination after the delay before attributing visual lifetimes to these attempts.
