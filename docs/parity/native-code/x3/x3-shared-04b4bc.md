# X3 — Whole-palette brightening from the scene countdown and lethal action

$04:B4BC (headerless file offset $0234BC). The long entry tail-called by the scene substep contains a near call to $04:B4C0 (file $0234C0). Player action $0C calls that same worker directly. Both process all 256 colors in reverse order, saturating each five-bit component independently and clearing bit 15. The scene does this on every dispatch including expiry. The player does it 34 times during the uninterrupted 160-visit repeat interval. D=$0CC8 for the scene or $09D8 for the player. DBR=$06, binary arithmetic and byte widths on both routes.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Scene $0CC8 | +$3C | 1 | Countdown from 240. Every visit calls the far wrapper. | `03:B962`, `03:B96A`, `03:B96C`, `03:B978` |
| Low WRAM | $1F36 | 1 | Transition request one on expiry. | `03:B970` |
| Low WRAM | $1FAF | 1 | Progression five on expiry. | `03:B975` |
| Player $09D8 | +$4F | 1 | First delay 60, subsequent delay three. | `04:92DF`, `04:931B`, `04:9321` |
| Player $09D8 | +$8B | 1 | Independent repeat budget. | `04:92E3`, `04:9326`, `04:9338` |
| Low WRAM | $0000 | 4 | Old and rebuilt color scratch words. | `04:B4C8`, `04:B4D7`, `04:B4E9`, `04:B4FB` |
| Low WRAM | $0300 | 512 | Every palette word is rewritten, even if already white. | `04:B4C5`, `04:B501` |
| Low WRAM | $00A1 | 1 | Incremented once per pass. | `04:B50A` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:B979` | `BC B4 04` | encoded | `04:B4BC` | `03:B978` | Long wrapper. |
| `04:9324` | `C0 B4` | `04` | `04:B4C0` | `04:9323` | Near caller. |
| `04:9336` | `E8 92` | `04` | `04:92E8` | `04:9335` | Separate burst. |
| `04:B4BD` | `C0 B4` | `04` | `04:B4C0` | `04:B4BC` | Shared worker. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:B960

Scene substep four finishes.

```asm
; Source    M   X   Instruction       Interpretation
03:B960   8   8   LDA #$F0
03:B962   8   8   STA $3C           ; Seed 240 visits before advancing the transition.
03:B964   8   8   RTL
```

### 03:B965

Scene substep six.

```asm
; Source    M   X   Instruction       Interpretation
03:B965   8   8   LDA #$80
03:B967   8   8   TSB $1F5F
03:B96A   8   8   DEC $3C
03:B96C   8   8   BNE $03:B978      ; Nonzero skips both state stores but still reaches brightening.
03:B96E   8   8   LDA #$01
03:B970   8   8   STA $1F36
03:B973   8   8   LDA #$05
03:B975   8   8   STA $1FAF         ; Progression five is already visible to the worker on expiry.
03:B978   8   8   JML $04B4BC       ; JML preserves the existing long return frame.
```

### 04:92DD

Player repeat interval setup after the initial delay.

```asm
; Source    M   X   Instruction       Interpretation
04:92DD   8   8   LDA #$3C
04:92DF   8   8   STA $4F           ; Set the first palette delay to 60.
04:92E1   8   8   LDA #$A0
04:92E3   8   8   STA $8B           ; Repeat budget 160. Earlier action visits do not consume this delay.
04:92E5   8   8   STZ $0000
```

### 04:931B

Player repeat visit.

```asm
; Source    M   X   Instruction       Interpretation
04:931B   8   8   DEC $4F
04:931D   8   8   BNE $04:9326      ; If this decrement gives zero, reload three and perform the palette pass.
04:931F   8   8   LDA #$03
04:9321   8   8   STA $4F
04:9323   8   8   JSR $B4C0         ; Visits 60, 63, ... 159. With no intervening color changes the 31st pass on visit 150 takes black to white.
04:9326   8   8   LDA $8B           ; The separate effect test uses the old repeat budget.
04:9328   8   8   CMP #$01
04:932A   8   8   BCC $04:9338
04:932C   8   8   AND #$1F
04:932E   8   8   BNE $04:9338
04:9330   8   8   LDA #$08
04:9332   8   8   STA $0000
04:9335   8   8   JSR $92E8         ; At visits 1, 33, 65, 97 and 129. These requests are independent of palette saturation.
04:9338   8   8   DEC $8B           ; Budget decrements after the effect test.
04:933A   8   8   BNE $04:9352
04:933C   8   8   LDA #$06
04:933E   8   8   STA $03           ; Set substate six on expiry.
04:9340   8   8   LDA #$80
04:9342   8   8   INC $1F1C
04:9345   8   8   LDY $B6
04:9347   8   8   BEQ $04:934C
04:9349   8   8   TSB $1F1C
04:934C   8   8   STZ $1F1F
04:934F   8   8   STZ $1F20
04:9352   8   8   RTS
```

### 04:B4BC

Long wrapper.

```asm
; Source    M   X   Instruction       Interpretation
04:B4BC   8   8   JSR $B4C0         ; The worker returns here with RTS. RTL then returns directly to the scene dispatcher.
04:B4BF   8   8   RTL
```

### 04:B4C0

One pass, no early termination.

```asm
; Source    M   X   Instruction       Interpretation
04:B4C0   8   8   REP #$30
04:B4C2  16  16   LDX #$01FE        ; Start at $04FE, descending to $0300 inclusive.
04:B4C5  16  16   LDA $0300,X
04:B4C8  16  16   STA $0000         ; Save original word for all three masks.
04:B4CB  16  16   STZ $0002
04:B4CE  16  16   AND #$001F
04:B4D1  16  16   CMP #$001F
04:B4D4  16  16   BEQ $04:B4D7      ; Red already 31 bypasses INC.
04:B4D6  16  16   INC A
04:B4D7  16  16   STA $0002
04:B4DA  16  16   LDA $0000
04:B4DD  16  16   AND #$03E0
04:B4E0  16  16   CMP #$03E0
04:B4E3  16  16   BEQ $04:B4E9      ; Green already 31 bypasses the $20 addition.
04:B4E5  16  16   CLC
04:B4E6  16  16   ADC #$0020
04:B4E9  16  16   TSB $0002         ; Merge the green field with red. The TSB zero test is unused.
04:B4EC  16  16   LDA $0000
04:B4EF  16  16   AND #$7C00
04:B4F2  16  16   CMP #$7C00
04:B4F5  16  16   BEQ $04:B4FB      ; Blue already 31 bypasses the $0400 addition. All other values increment once.
04:B4F7  16  16   CLC
04:B4F8  16  16   ADC #$0400
04:B4FB  16  16   TSB $0002
04:B4FE  16  16   LDA $0002
04:B501  16  16   STA $0300,X       ; Store the reconstructed BGR555 color. The three masks never propagate bit 15.
04:B504  16  16   DEX
04:B505  16  16   DEX
04:B506  16  16   BPL $04:B4C5      ; Exit when the word index underflows to $FFFE.
04:B508  16  16   SEP #$30
04:B50A   8   8   INC $00A1         ; Byte increment of $A1 can wrap even on an all-white pass.
04:B50D   8   8   RTS               ; RTS in M8/X8, X=$FE, Y low unchanged. B:A is the reconstructed first color. N/Z describe the new request byte. C is set exactly when the last blue component started saturated. V depends on prior ADC work.
```

## Sources

- `docs/parity/native-code/x3/x3-additional-checkpoints-00.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-pool-f527-0e.md`
- `docs/parity/native-code/x1/x1-shared-819c85.md`
- `tools/parity/test_x1_control_transfers.py`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/Entities/Player.cs`

## Open questions

- Regression. Use all 32 component levels with mixed saturation, both bit-15 inputs and a request counter of $FF. Check descending stores and the final status. Run the complete player interval with all 40 effect slots busy and two scene visits spanning expiry.
- The X1 $81:9C85 analysis reports the same 34-pass player cadence. The X1 test also compares two colors across X2 $08:C253 and X3. This review adds the X3 far caller and the independently exercised player timeline.
- BaseEngine.StartDyingEffect starts a 132-frame white fade after the managed dying animation. The native player interval with its own 60-visit lead and three-visit color steps requires aligning the animation handoff and palette uploads before comparing visible frames. No display synchronization is assumed.
