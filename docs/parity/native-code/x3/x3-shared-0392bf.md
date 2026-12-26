# X3 — The boss meter keeps 24 reserved entries for its final hide and release pass

$03:92BF (headerless file offset $0192BF). This is the third meter called by $03:8DA0 after player and weapon. D zero, DBR=$06, M8/X16 and binary arithmetic. A nonzero owner word at $1F1F overrides the reservation even if the selector immediately hides, holds or releases the meter. Owner +$27 supplies seven value bits and a refresh bit. Selector zero repeats initialization on subsequent calls, unlike X1. The cartridge writes CX4 window records. No device readback or final object priority is inferred.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1F1F | 2 | Owner address published by boss logic. Zero suppresses this entire meter. | `03:92BF`, `03:9317`, `03:9322`, `03:93D2`, `03:93D5` |
| Low WRAM | $1F21 | 1 | Byte offset in the five-word table. | `03:92D1`, `03:93CF`, `03:93E9`, `00:C648`, `00:CB25` |
| Owner Y | +$27 | 1 | Bit 7 requests refresh. Initialization sets it and the refresh clears it. | `03:931A`, `03:931F`, `03:9325`, `03:9375` |
| D zero | $00 | 2 | Remaining points and current Y, both byte arithmetic. | `03:932F`, `03:9333`, `03:933F`, `03:934B`, `03:9380` |
| D zero | $E4 | 3 | Reservation word and group byte forwarded to the CX4 command. | `03:92C6`, `03:92C8`, `03:92CC`, `03:8DCA`, `03:8DD1` |
| CX4 window | $6040 | 32 | Eight initialized four-byte records. Only the first seven are used for normal values. | `03:92F2`, `03:92F7`, `03:92FC`, `03:9301`, `03:93BD` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:92D8` | `E2 92` | `03` | `03:92E2` | `03:92D5` | Initialize. |
| `03:92DA` | `22 93` | `03` | `03:9322` | `03:92D5` | Refresh only. |
| `03:92DC` | `C1 93` | `03` | `03:93C1` | `03:92D5` | Release. |
| `03:92DE` | `D9 93` | `03` | `03:93D9` | `03:92D5` | Pause hide. |
| `03:92E0` | `BE 92` | `03` | `03:92BE` | `03:92D5` | Hold. |
| `03:8DA6` | `ED 8F` | `03` | `03:8FED` | `03:8DA5` | Player meter. |
| `03:8DA9` | `9F 91` | `03` | `03:919F` | `03:8DA8` | Weapon meter. |
| `03:8DAC` | `BF 92` | `03` | `03:92BF` | `03:8DAB` | Boss meter. |
| `03:932B` | `C0 93` | `03` | `03:93C0` | `03:932A` | Clean refresh return. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:8DA5

Ordering before the object queues.

```asm
; Source    M   X   Instruction       Interpretation
03:8DA5   8  16   JSR $8FED
03:8DA8   8  16   JSR $919F
03:8DAB   8  16   JSR $92BF         ; The third meter can replace $E4/$E6 even if it emits no new records.
03:8DAE   8  16   LDX $1E5D
03:8DB1   8  16   STX $6621
03:8DB4   8  16   LDX $1E60
03:8DB7   8  16   STX $6623
03:8DBA   8  16   LDA $E4
03:8DBC   8  16   STA $6626         ; Reservation count.
03:8DBF   8  16   LDA $E7
03:8DC1   8  16   STA $6625
03:8DC4   8  16   REP #$20
03:8DC6  16  16   LDA $E4
03:8DC8  16  16   ASL A
03:8DC9  16  16   ASL A
03:8DCA  16  16   STA $6627         ; Byte offset equals four times the reservation.
03:8DCD  16  16   SEP #$20
03:8DCF   8  16   LDA $E6
03:8DD1   8  16   STA $6629         ; Group count follows in a separate byte.
03:8DD4   8  16   STZ $6620
```

### 03:92BE

Null owner and selector eight.

```asm
; Source    M   X   Instruction       Interpretation
03:92BE   8  16   RTS               ; Common return. No owner means no reservation override.
```

### 03:92BF

Owner gate and raw offset dispatch.

```asm
; Source    M   X   Instruction       Interpretation
03:92BF   8  16   LDX $1F1F         ; Test both pointer bytes. Even a low byte of zero can select a valid address.
03:92C2   8  16   BEQ $03:92BE
03:92C4   8  16   LDA #$18
03:92C6   8  16   STA $E4           ; Reserve 24 entries, or six groups of four.
03:92C8   8  16   STZ $E5
03:92CA   8  16   LDA #$06
03:92CC   8  16   STA $E6
03:92CE   8  16   LDA #$00
03:92D0   8  16   XBA               ; Clear B so TAX zero-extends the selector.
03:92D1   8  16   LDA $1F21
03:92D4   8  16   TAX
03:92D5   8  16   JMP ($92D8,X)     ; Five even offsets are defined. No local bounds or alignment check.
```

### 03:92E2

Initialize eight records and request a refresh.

```asm
; Source    M   X   Instruction       Interpretation
03:92E2   8  16   LDA #$AA
03:92E4   8  16   STA $6203         ; Write $AA to three bytes in the upper window.
03:92E7   8  16   STA $6204
03:92EA   8  16   STA $6205
03:92ED   8  16   LDX #$0000
03:92F0   8  16   LDA #$E8
03:92F2   8  16   STA $6040,X       ; Each record starts with X=232, Y=224, code $80, attributes $34.
03:92F5   8  16   LDA #$E0
03:92F7   8  16   STA $6041,X
03:92FA   8  16   LDA #$80
03:92FC   8  16   STA $6042,X
03:92FF   8  16   LDA #$34
03:9301   8  16   STA $6043,X
03:9304   8  16   INX
03:9305   8  16   INX
03:9306   8  16   INX
03:9307   8  16   INX
03:9308   8  16   CPX #$0020        ; Stop at byte offset 32.
03:930B   8  16   BNE $03:92F0
03:930D   8  16   LDA #$50
03:930F   8  16   STA $6041         ; Replace the first Y and code with $50/$AA.
03:9312   8  16   LDA #$AA
03:9314   8  16   STA $6042
03:9317   8  16   LDY $1F1F
03:931A   8  16   LDA $0027,Y
03:931D   8  16   ORA #$80
03:931F   8  16   STA $0027,Y       ; Set the owner refresh bit and fall through. There is no selector increment.
```

### 03:9322

Refresh admission.

```asm
; Source    M   X   Instruction       Interpretation
03:9322   8  16   LDY $1F1F
03:9325   8  16   LDA $0027,Y
03:9328   8  16   BMI $03:932D      ; Negative means redraw. Otherwise X stays at selector 2 and A holds clean HP.
03:932A   8  16   JMP $93C0
```

### 03:932D

Full filled records.

```asm
; Source    M   X   Instruction       Interpretation
03:932D   8  16   AND #$7F
03:932F   8  16   STA $00           ; Unclamped low seven bits.
03:9331   8  16   LDA #$40
03:9333   8  16   STA $01           ; Initial boundary Y=64.
03:9335   8  16   LDX #$0004        ; Preserve the first record. The first filled entry starts at byte offset 4.
03:9338   8  16   LDA $00
03:933A   8  16   BEQ $03:9370      ; Zero remaining bypasses the partial filled case.
03:933C   8  16   SEC
03:933D   8  16   SBC #$08
03:933F   8  16   STA $00
03:9341   8  16   BMI $03:9358      ; A negative remainder means fewer than eight points were left.
03:9343   8  16   LDA $01
03:9345   8  16   STA $6041,X
03:9348   8  16   SEC
03:9349   8  16   SBC #$10
03:934B   8  16   STA $01           ; Eight points consume sixteen vertical units.
03:934D   8  16   LDA #$80
03:934F   8  16   STA $6042,X
03:9352   8  16   INX
03:9353   8  16   INX
03:9354   8  16   INX
03:9355   8  16   INX
03:9356   8  16   BRA $03:9338
```

### 03:9358

Partial filled record.

```asm
; Source    M   X   Instruction       Interpretation
03:9358   8  16   ASL $00           ; Double the negative remainder modulo 256.
03:935A   8  16   LDA $01
03:935C   8  16   SEC
03:935D   8  16   SBC $00           ; Subtract it to place the overlap precisely at the remaining value.
03:935F   8  16   STA $6041,X
03:9362   8  16   SEC
03:9363   8  16   SBC #$10
03:9365   8  16   STA $01
03:9367   8  16   LDA #$80
03:9369   8  16   STA $6042,X
03:936C   8  16   INX
03:936D   8  16   INX
03:936E   8  16   INX
03:936F   8  16   INX
```

### 03:9370

Acknowledge owner and append empty records.

```asm
; Source    M   X   Instruction       Interpretation
03:9370   8  16   LDA $0027,Y
03:9373   8  16   AND #$7F
03:9375   8  16   STA $0027,Y       ; Clear the marker directly in the health byte.
03:9378   8  16   LDA #$20
03:937A   8  16   SEC
03:937B   8  16   SBC $0027,Y       ; Capacity is the literal 32. Over-capacity input wraps this byte.
03:937E   8  16   STA $00
03:9380   8  16   LDA $00
03:9382   8  16   SEC
03:9383   8  16   SBC #$08          ; Unlike the filled loop, attempt one more subtraction even at exact zero.
03:9385   8  16   STA $00
03:9387   8  16   BMI $03:939E
03:9389   8  16   LDA $01
03:938B   8  16   STA $6041,X
03:938E   8  16   SEC
03:938F   8  16   SBC #$10
03:9391   8  16   STA $01
03:9393   8  16   LDA #$82
03:9395   8  16   STA $6042,X       ; Use code $82 for the empty segment.
03:9398   8  16   INX
03:9399   8  16   INX
03:939A   8  16   INX
03:939B   8  16   INX
03:939C   8  16   BRA $03:9380
```

### 03:939E

Required terminal pair.

```asm
; Source    M   X   Instruction       Interpretation
03:939E   8  16   ASL $00
03:93A0   8  16   LDA $01
03:93A2   8  16   SEC
03:93A3   8  16   SBC $00
03:93A5   8  16   STA $6041,X       ; For HP 0..32, this Y is always 16, including exact multiples of eight.
03:93A8   8  16   SEC
03:93A9   8  16   SBC #$10
03:93AB   8  16   STA $01
03:93AD   8  16   LDA #$82
03:93AF   8  16   STA $6042,X
03:93B2   8  16   INX
03:93B3   8  16   INX
03:93B4   8  16   INX
03:93B5   8  16   INX
03:93B6   8  16   LDA $01
03:93B8   8  16   STA $6041,X       ; Final Y zero.
03:93BB   8  16   LDA #$84
03:93BD   8  16   STA $6042,X       ; A=$0084, X=$0018 for legal HP, Y=owner, N and C set, Z and V clear.
03:93C0   8  16   RTS
```

### 03:93C1

Hide then release.

```asm
; Source    M   X   Instruction       Interpretation
03:93C1   8  16   LDX #$0018
03:93C4   8  16   LDA #$E0
03:93C6   8  16   STA $6041,X       ; Write Y=$E0 in descending offsets 24 to 0 by four. The eighth initialized record is outside the loop.
03:93C9   8  16   DEX
03:93CA   8  16   DEX
03:93CB   8  16   DEX
03:93CC   8  16   DEX
03:93CD   8  16   BPL $03:93C4
03:93CF   8  16   STZ $1F21         ; Reset the selector and clear the owner with two STZ instructions. X=$FFFC, A=$E0, N set.
03:93D2   8  16   STZ $1F1F
03:93D5   8  16   STZ $1F20
03:93D8   8  16   RTS
```

### 03:93D9

Hide but retain the owner.

```asm
; Source    M   X   Instruction       Interpretation
03:93D9   8  16   LDX #$0018
03:93DC   8  16   LDA #$E0
03:93DE   8  16   STA $6041,X       ; Same seven Y writes.
03:93E1   8  16   DEX
03:93E2   8  16   DEX
03:93E3   8  16   DEX
03:93E4   8  16   DEX
03:93E5   8  16   BPL $03:93DC
03:93E7   8  16   LDA #$08
03:93E9   8  16   STA $1F21         ; Move to offset eight. A=8, X=$FFFC, N/Z clear.
03:93EC   8  16   RTS
```

### 00:C63E

Pause entry.

```asm
; Source    M   X   Instruction       Interpretation
00:C63E   8   8   LDA #$04          ; Hide both earlier displays and supply selector six for the boss.
00:C640   8   8   STA $1F22
00:C643   8   8   STA $1F23
00:C646   8   8   LDA #$06
00:C648   8   8   STA $1F21
```

### 00:CB1D

Pause return.

```asm
; Source    M   X   Instruction       Interpretation
00:CB1D   8   8   LDA $3A           ; Force the next non-null owner back to selector zero.
00:CB1F   8   8   STA $1F22
00:CB22   8   8   STZ $1F23
00:CB25   8   8   STZ $1F21
```

## Sources

- `docs/parity/native-code/x3/x3-shared-00dd55.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-shared-039005.md`
- `docs/parity/native-code/x3/x3-actor-47.md`
- `docs/parity/native-code/x3/x3-pause-open.md`
- `docs/parity/native-code/x3/x3-shared-00cc88.md`
- `XSharp/Engine/Entities/Enemies/Bosses/BossHealthHUD.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/Boss.cs`
- `tools/parity/test_x1_bank80_returns.py`
- `tools/parity/test_x2_bank00_high.py`

## Open questions

- Regression. test_x3_bank01_03_hud.py exercises all 128 low-seven-bit values through initialization, repeat, clean and marked paths. Legal HP always gives six Y/code pairs after the first record. HP=33 moves the cap into the eighth record, 41 writes past the initialized range, and 127 ends at offsets $49/$4A. These values do not establish that a live boss can exceed 32 HP.
- A high-byte-only owner $0D00 and selectors 6,8,4,0 produce reservation counts 24,24,24,16. Release clears the owner before the CX4 header is written, yet the smaller reservation only returns on the following call.
- Comparison. test_x1_bank80_returns.py demonstrates X1 $80:DA24 advancing the initial selector to 2. X2 $00:D6E5 and X3 retain zero. Selector 2 is tested explicitly here without assuming a normal producer. BossHealthHUD.OnPostThink uses Boss.MaxHealth and Boss.Health, so CPU refresh and slot reservation have no direct equivalent. Compare nonstandard capacities separately.
