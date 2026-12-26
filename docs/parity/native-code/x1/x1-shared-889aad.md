# X1 — Mine cart $3C contact, three unconditional map clears and camera-limited refresh

X1 USA v1.0, $88:9AAD at headerless file offset $041AAD. A lateral $3C response writes map word zero at three heights, from bottom to top. Velocity sign alone chooses X plus or minus 27. Each individual write precedes an independent presentation request. The branch tests neither the material of the destination nor a replacement pointer. Repeated scene indices can address the same map storage.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$05 | 2 | Cart integer X. | `88:9ABF` |
| Actor direct page | +$08 | 2 | Cart integer Y. | `88:9AC7` |
| Actor direct page | +$1A | 2 | Signed horizontal speed. | `88:9A92`, `88:9AB7` |
| Actor direct page | +$2B | 1 | Lateral response bits. | `88:9A67`, `88:9A69` |
| Actor direct page | +$2D | 1 | Exact side material. | `88:9A6D`, `88:9A6F` |
| Actor direct page | +$33 | 1 | Direction mirror. | `88:980D`, `88:9A88` |
| Actor direct page | +$39 | 2 | Vertical offset word. | `88:9AB2`, `88:9AC4`, `88:9ADD` |
| Low WRAM | $0000 | 4 | World integer X and Y. | `88:9AC1`, `88:9AC9`, `84:9174`, `84:917C` |
| Low WRAM | $0008 | 2 | Replacement word. | `88:9ACC`, `84:9120` |
| WRAM bank $7E | $E800 | 1024 | Foreground scene directory. | `84:916A`, `84:91A0` |
| WRAM bank $7E | $2000 + X | 2 | Selected scene map word. | `84:9122` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `88:988D` | `B6 98` | `88` | `88:98B6` | `88:981A` | Rail. |
| `88:988F` | `A8 99` | `88` | `88:99A8` | `88:981A` | Ascent. |
| `88:9891` | `BC 99` | `88` | `88:99BC` | `88:981A` | Descent. |
| `88:9812` | `97 9A` | `88` | `88:9A97` | `88:9811` | Store current Y in history. |
| `88:9815` | `D0 D7 82` | encoded | `82:D7D0` | `88:9814` | Platform pass. |
| `88:981E` | `BE 91 84` | encoded | `84:91BE` | `88:981D` | Terrain resolution follows the state. |
| `88:98CC` | `67 9A` | `88` | `88:9A67` | `88:98CB` | Handle previous contact before rail acceleration. |
| `88:99A9` | `67 9A` | `88` | `88:9A67` | `88:99A8` | Resolve side before vertical integration. |
| `88:99BD` | `67 9A` | `88` | `88:9A67` | `88:99BC` | Resolve side before floor test. |
| `88:9A74` | `AD 9A` | `88` | `88:9AAD` | `88:9A73` | Use the caller's short return. |
| `88:9A7B` | `70 9B` | `88` | `88:9B70` | `88:9A7A` | Dust for $34 in x1-shared-889b70. |
| `88:9AD0` | `11 91 84` | encoded | `84:9111` | `88:9ACF` | Write one map word unconditionally. |
| `88:9AD4` | `D7 B8 80` | encoded | `80:B8D7` | `88:9AD3` | Request two rows of updates only within the camera gate. See x1-service-819e97. |
| `84:9112` | `15 91` | `84` | `84:9115` | `84:9111` | Short adapter. |
| `84:911E` | `6A 91` | `84` | `84:916A` | `84:911D` | Resolve foreground scene. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 88:9801

Regular actor $2B direct page. M8/X8, DBR $86, binary mode. Order from x1-pool-f6a5-1b.

```asm
; Source    M   X   Instruction       Interpretation
88:9801   8   8   LDA $2C
88:9803   8   8   STA $38
88:9805   8   8   LDA #$80
88:9807   8   8   STA $2C
88:9809   8   8   LDA $11
88:980B   8   8   AND #$3F
88:980D   8   8   ORA $33
88:980F   8   8   STA $11
88:9811   8   8   JSR $9A97         ; Store current Y in history.
88:9814   8   8   JSL $82D7D0       ; Platform pass.
88:9818   8   8   LDX $02
88:981A   8   8   JSR ($988B,X)     ; Run one movement state.
88:981D   8   8   JSL $8491BE       ; Terrain resolution follows the state.
```

### 88:98C7

Rail contact.

```asm
; Source    M   X   Instruction       Interpretation
88:98C7   8   8   LDA $35
88:98C9   8   8   STA $36
88:98CB   8   8   JSR $9A67         ; Handle previous contact before rail acceleration.
```

### 88:99A8

Ascent.

```asm
; Source    M   X   Instruction       Interpretation
88:99A8   8   8   JSR $9A67         ; Resolve side before vertical integration.
```

### 88:99BC

Descent.

```asm
; Source    M   X   Instruction       Interpretation
88:99BC   8   8   JSR $9A67         ; Resolve side before floor test.
```

### 88:9A67

Common gate.

```asm
; Source    M   X   Instruction       Interpretation
88:9A67   8   8   LDA $2B
88:9A69   8   8   BIT #$03          ; Only low two bits indicate side contact.
88:9A6B   8   8   BEQ $88:9A96
88:9A6D   8   8   LDA $2D
88:9A6F   8   8   CMP #$3C          ; Exact $3C.
88:9A71   8   8   BNE $88:9A76
88:9A73   8   8   JMP $9AAD         ; Use the caller's short return.
```

### 88:9A76

Second material.

```asm
; Source    M   X   Instruction       Interpretation
88:9A76   8   8   CMP #$34
88:9A78   8   8   BNE $88:9A84
88:9A7A   8   8   JSR $9B70         ; Dust for $34 in x1-shared-889b70.
88:9A7D   8   8   LDA #$04
88:9A7F   8   8   STA $01           ; Commit primary four.
88:9A81   8   8   STZ $02
88:9A83   8   8   RTS
```

### 88:9A84

Ordinary side response.

```asm
; Source    M   X   Instruction       Interpretation
88:9A84   8   8   LDA $33
88:9A86   8   8   EOR #$40          ; Toggle direction bit six.
88:9A88   8   8   STA $33
88:9A8A   8   8   REP #$20
88:9A8C  16   8   LDA $1A
88:9A8E  16   8   EOR #$FFFF
88:9A91  16   8   INC A
88:9A92  16   8   STA $1A           ; Negate horizontal speed as a word.
88:9A94  16   8   SEP #$20
88:9A96   8   8   RTS
```

### 88:9AAD

Break response.

```asm
; Source    M   X   Instruction       Interpretation
88:9AAD   8   8   REP #$20
88:9AAF  16   8   LDA #$0010
88:9AB2  16   8   STA $39           ; Initial vertical offset +16.
88:9AB4  16   8   LDA #$001B
88:9AB7  16   8   BIT $1A
88:9AB9  16   8   BPL $88:9ABE      ; Use positive side for zero speed as well.
88:9ABB  16   8   LDA #$FFE5
88:9ABE  16   8   CLC
88:9ABF  16   8   ADC $05
88:9AC1  16   8   STA $0000         ; Set scratch X to integer cart X plus signed 27.
88:9AC4  16   8   LDA $39
88:9AC6  16   8   CLC
88:9AC7  16   8   ADC $08
88:9AC9  16   8   STA $0002         ; Set scratch Y to cart Y plus current offset.
88:9ACC  16   8   STZ $0008         ; Replacement word zero.
88:9ACF  16   8   JSL $849111       ; Write one map word unconditionally.
88:9AD3  16   8   JSL $80B8D7       ; Request two rows of updates only within the camera gate. See x1-service-819e97.
88:9AD7  16   8   LDA $39
88:9AD9  16   8   CLC
88:9ADA  16   8   ADC #$FFF0
88:9ADD  16   8   STA $39           ; Subtract 16.
88:9ADF  16   8   CMP #$FFE0
88:9AE2  16   8   BNE $88:9AB4      ; Process +16, zero and -16. End with -32.
88:9AE4  16   8   SEP #$20
88:9AE6   8   8   RTS               ; Return M8/X8, B:A = $FFE0. Final CMP sets C and Z, clears N. V clear on the final addition. D and DBR preserved. X and Y scratch.
```

### 84:9111

Map writer called from M16/X8.

```asm
; Source    M   X   Instruction       Interpretation
84:9111  16   8   JSR $9115         ; Short adapter.
84:9114  16   8   RTL
```

### 84:9115

Map writer.

```asm
; Source    M   X   Instruction       Interpretation
84:9115  16   8   PHP
84:9116  16   8   PHD
84:9117  16   8   REP #$30
84:9119  16  16   LDA #$0000
84:911C  16  16   TCD               ; Borrow page zero.
84:911D  16  16   JSR $916A         ; Resolve foreground scene.
84:9120  16  16   LDA $08
84:9122  16  16   STA $7E2000,X     ; No old-word or material comparison.
84:9126  16  16   PLD
84:9127  16  16   PLP
```

### 84:9128

Writer exit.

```asm
; Source    M   X   Instruction       Interpretation
84:9128  16   8   RTS               ; Restore caller widths.
```

### 84:916A

Foreground lookup as in x1-service-8490a0.

```asm
; Source    M   X   Instruction       Interpretation
84:916A  16  16   LDA #$E800
84:916D  16  16   STA $10           ; Directory $7E:E800.
84:916F  16  16   LDA #$007E
84:9172  16  16   STA $12
84:9174  16  16   LDA $02
84:9176  16  16   AND #$00F0
84:9179  16  16   ASL A
84:917A  16  16   STA $04           ; Within-scene row times 32.
84:917C  16  16   LDA $00
84:917E  16  16   AND #$00FF
84:9181  16  16   LSR A
84:9182  16  16   LSR A
84:9183  16  16   LSR A
84:9184  16  16   AND #$FFFE
84:9187  16  16   CLC
84:9188  16  16   ADC $04
84:918A  16  16   STA $06           ; Add two times column.
84:918C  16  16   LDA $00
84:918E  16  16   XBA
84:918F  16  16   AND #$001F
84:9192  16  16   STA $04
84:9194  16  16   LDA $02
84:9196  16  16   AND #$1F00
84:9199  16  16   LSR A
84:919A  16  16   LSR A
84:919B  16  16   LSR A
84:919C  16  16   CLC
84:919D  16  16   ADC $04
84:919F  16  16   TAY               ; Y = ((y >> 8) AND 31) times 32 plus ((x >> 8) AND 31).
84:91A0  16  16   LDA [$10],Y
84:91A2  16  16   AND #$00FF        ; One scene byte.
84:91A5  16  16   TAY
84:91A6  16  16   XBA
84:91A7  16  16   ASL A             ; Scene times 512, word arithmetic.
84:91A8  16  16   CLC
84:91A9  16  16   ADC $06
84:91AB  16  16   TAX               ; X = scene offset plus local byte offset.
84:91AC  16  16   RTS
```

## Sources

- `docs/parity/native-code/x1/x1-pool-f6a5-1b.md`
- `docs/parity/native-code/x1/x1-service-819e97.md`
- `docs/parity/native-code/x1/x1-event-02.md`
- `docs/parity/native-code/x1/x1-service-8490a0.md`
- `XSharp.Objects.X1/MineCart.cs`
- `XSharp/Engine/World/LayoutMapChanges.cs`
- `XSharp.Tests/MineCartRailTests.cs`
- `tools/parity/test_x1_banks07_08.py`

## Open questions

- Regression case. Put cart Y on a 256-pixel scene boundary. Test horizontal speeds zero, +$0500, -1 and -$0500 with both side bits. Expect three zero-word stores in order even across distinct scene indices. Only points with relative X in [-16,272) and Y in [-16,240) add 16 bytes per point to the transfer cursor. $BC takes the ordinary reversal.
- MineCart.MoveOnRail samples the leading wall and calls TryBreakMap for the same signed offsets. LayoutMapChanges.TryBreakMap validates each destination separately, skips covered cells and uses BrokenReplacement through a local change. The native three writes use one triggering material and zero for every destination. Confirm whether the stage three maps always satisfy the host's extra conditions, and whether any selected scene is shared.
- Tests inject the previous side response, a synthetic scene directory and empty transfer definitions. They run both the native word writer and queue producer. Confirm the original terrain contact location, visible queue drain and repeated scene use in gameplay. This comparison concerns X1 only.
