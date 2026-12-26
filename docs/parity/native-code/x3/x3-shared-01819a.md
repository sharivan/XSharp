# X3 — Route countdown and the three fixed-color shadows

$01:819A (headerless file offset $00819A). With byte A and indexes, D=$0D18 and ordinary DBR=$06, the long call copies the entire byte at $0D4D to three low WRAM mirrors. RTL leaves A equal to the byte with N and Z from LDA. C, V, B, X, Y, D and DBR are unchanged. The three original call sites lead to eight physical JSL sites across four setup and countdown pairs. Banks $80 and $00 mirror the same route code. Each setup writes $1F before the first countdown visit. Absent other writers or early departure, that visit writes $1F again, the 32nd writes zero then decrements the local byte to $FF, and the 33rd takes the negative branch without a copy. The NMI consumer ORs component selects into the stored bytes. No display port is written by the helper itself.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Route D=$0D18 | +$35 | 1 | Phase-local wait or raw fixed-color intensity. Ordinary setup writes $1F. | `01:819A`, `80:C029`, `80:C05A`, `80:C092`, `80:C11C`, `80:C189`, `00:C1C4` |
| Low WRAM | $00D3 | 1 | Primary step, an even byte displacement. | `80:BED3`, `80:C04E`, `80:C067`, `80:C0A4`, `80:C0B5`, `80:C1B4`, `00:C1CE` |
| Low WRAM | $00D4 | 1 | Nested step consulted at primary offset $0E. | `80:C0B9`, `80:C124`, `80:C144`, `80:C17B` |
| Low WRAM | $00C9 | 2 | CGWSEL and CGADSUB shadows. The same ramp can run under addition or subtraction. | `80:C01F`, `80:C024`, `80:C08D`, `80:C117`, `80:C13F` |
| Low WRAM | $00CB | 3 | Three consecutive unmasked bytes. The NMI path uses D=0 to read them. | `01:819C`, `01:819F`, `01:81A2`, `08:8118`, `08:811F`, `08:8126` |
| PPU | $2132 | 1 | Fixed color data port. The helper only stages bytes. Each port write occurs in a separate routine. | `08:811C`, `08:8123`, `08:812A` |
| Route D=$0D18 | +$0C | 2 | Script address used by nested step four to select the wait preceding the last ramp. | `80:C0E9`, `80:C152`, `80:C156` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:BF09` | `11 C0` | `80` | `80:C011` | `80:BED6` | Primary offset $06. |
| `80:BF0B` | `52 C0` | `80` | `80:C052` | `80:BED6` | Primary offset $08. |
| `80:BF0D` | `6B C0` | `80` | `80:C06B` | `80:BED6` | Primary offset $0A. |
| `80:BF0F` | `A8 C0` | `80` | `80:C0A8` | `80:BED6` | Primary offset $0C. |
| `80:BF11` | `B9 C0` | `80` | `80:C0B9` | `80:BED6` | Primary offset $0E. |
| `80:BF13` | `BC C1` | `80` | `80:C1BC` | `80:BED6` | Primary offset $10. |
| `80:C0BF` | `C7 C0` | `80` | `80:C0C7` | `80:C0BC` | Third setup. |
| `80:C0C1` | `31 C1` | `80` | `80:C131` | `80:C0BC` | Third countdown. |
| `80:C0C3` | `4C C1` | `80` | `80:C14C` | `80:C0BC` | Marker and optional wait. |
| `80:C0C5` | `83 C1` | `80` | `80:C183` | `80:C0BC` | Fourth setup after the wait. |
| `80:C02C` | `9A 81 01` | encoded | `01:819A` | `80:C02B` | Setup in pass 1. |
| `80:C057` | `9A 81 01` | encoded | `01:819A` | `80:C056` | Countdown in pass 1. |
| `80:C095` | `9A 81 01` | encoded | `01:819A` | `80:C094` | Setup in pass 2. |
| `80:C0AD` | `9A 81 01` | encoded | `01:819A` | `80:C0AC` | Countdown in pass 2. |
| `80:C11F` | `9A 81 01` | encoded | `01:819A` | `80:C11E` | Setup in pass 3. |
| `80:C136` | `9A 81 01` | encoded | `01:819A` | `80:C135` | Countdown in pass 3. |
| `80:C18C` | `9A 81 01` | encoded | `01:819A` | `80:C18B` | Setup in pass 4. |
| `00:C1C1` | `9A 81 01` | encoded | `01:819A` | `00:C1C0` | Countdown in pass 4. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 01:819A

Byte copy at the long-call destination.

```asm
; Source    M   X   Instruction       Interpretation
01:819A   8   8   LDA $35           ; Read D+$35. No mask, clamp or decrement.
01:819C   8   8   STA $00CB         ; Replace the first fixed-color component shadow.
01:819F   8   8   STA $00CC         ; Duplicate the same byte for the second.
01:81A2   8   8   STA $00CD         ; Duplicate it for the third. None of the stores changes P.
01:81A5   8   8   RTL               ; Return to the bank of the individual JSL.
```

### 80:BECE

Primary route table shared by the four passes.

```asm
; Source    M   X   Instruction       Interpretation
80:BECE   8   8   PHD               ; Keep the old page on the stack.
80:BECF   8   8   PEA $0D18
80:BED2   8   8   PLD               ; Install D=$0D18 for the selected body.
80:BED3   8   8   LDX $00D3         ; Use $D3 directly as a byte displacement.
80:BED6   8   8   JSR ($BF03,X)     ; Read the target word in PBR. The bank-zero mirror has the same words.
80:BED9   8   8   PLD               ; Restore D after the selected body returns.
```

### 80:C011

First setup waits for the predecrement to reach zero.

```asm
; Source    M   X   Instruction       Interpretation
80:C011   8   8   DEC $35           ; The prior countdown is distinct from the new ramp.
80:C013   8   8   BEQ $80:C01A      ; Branch to fixed-color setup only on zero.
80:C015   8   8   JSL $0180B8
80:C019   8   8   RTS
```

### 80:C01A

First preparation and route step $08.

```asm
; Source    M   X   Instruction       Interpretation
80:C01A   8   8   LDA #$17
80:C01C   8   8   STA $00C1         ; Write the layer mask.
80:C01F   8   8   STZ $00C9         ; Select fixed-color math.
80:C022   8   8   LDA #$3F
80:C024   8   8   STA $00CA         ; Enable addition with $3F.
80:C027   8   8   LDA #$1F
80:C029   8   8   STA $35           ; Set +$35 to 31.
80:C02B   8   8   JSL $01819A       ; First publish before the other preparation calls.
80:C02F   8   8   JSL $0181A6
80:C033   8   8   PEA $0000
80:C036   8   8   PLD               ; Switch to D=0 for these services.
80:C037   8   8   JSR $8824
80:C03A   8   8   LDY #$C8
80:C03C   8   8   JSR $B47A
80:C03F   8   8   JSR $8162
80:C042   8   8   PEA $0D18
80:C045   8   8   PLD               ; Restore D=$0D18.
80:C046   8   8   LDA #$00
80:C048   8   8   JSL $0181D3
80:C04C   8   8   LDA #$08
80:C04E   8   8   STA $00D3         ; Select the $C052 ramp.
80:C051   8   8   RTS
```

### 80:C05D

Transition at the end of the first ramp.

```asm
; Source    M   X   Instruction       Interpretation
80:C05D   8   8   LDA #$30
80:C05F   8   8   STA $35           ; The $30 write is immediately superseded.
80:C061   8   8   LDA #$FF
80:C063   8   8   STA $35           ; The next step actually sees $FF unless another writer intervenes.
80:C065   8   8   LDA #$0A
80:C067   8   8   STA $00D3         ; Move to offset $0A.
80:C06A   8   8   RTS
```

### 80:C06B

The next countdown has a separate test at $18.

```asm
; Source    M   X   Instruction       Interpretation
80:C06B   8   8   DEC $35           ; Decrement first.
80:C06D   8   8   BEQ $80:C08B      ; Zero reaches the second preparation.
80:C06F   8   8   LDA $35
80:C071   8   8   CMP #$18
80:C073   8   8   BNE $80:C0A7      ; A nonzero count other than $18 returns without refreshing the shadows.
80:C075   8   8   LDA #$00
80:C077   8   8   STA $0000
80:C07A   8   8   LDA #$03
80:C07C   8   8   STA $0001
80:C07F   8   8   JSL $018129
80:C083   8   8   LDA #$2B
80:C085   8   8   JSL $01802B
80:C089   8   8   BRA $80:C0A7
```

### 80:C08B

Second preparation and route step $0C.

```asm
; Source    M   X   Instruction       Interpretation
80:C08B   8   8   LDA #$3F
80:C08D   8   8   STA $00CA         ; The second pass also uses $3F.
80:C090   8   8   LDA #$1F
80:C092   8   8   STA $35           ; Reset to 31.
80:C094   8   8   JSL $01819A       ; Publish before the service at $01:81BC.
80:C098   8   8   JSL $0181BC
80:C09C   8   8   LDA #$01
80:C09E   8   8   JSL $0181D3
80:C0A2   8   8   LDA #$0C
80:C0A4   8   8   STA $00D3         ; Use offset $0C on the next ordinary pass.
80:C0A7   8   8   RTS
```

### 80:C0B3

Enter the nested sequence.

```asm
; Source    M   X   Instruction       Interpretation
80:C0B3   8   8   LDA #$0E          ; The negative exit selects primary step $0E.
80:C0B5   8   8   STA $00D3
80:C0B8   8   8   RTS
```

### 80:C0B9

Second dispatch table.

```asm
; Source    M   X   Instruction       Interpretation
80:C0B9   8   8   LDX $00D4         ; This time the selector is the absolute $00D4.
80:C0BC   8   8   JMP ($C0BF,X)     ; Reuse the primary JSR return address.
```

### 80:C0C7

Nested setup. The display math differs from the two preceding passes.

```asm
; Source    M   X   Instruction       Interpretation
80:C0C7   8   8   STZ $18           ; The word at $C0BF selects this entry for a zero substep.
80:C0C9   8   8   LDA #$FF
80:C0CB   8   8   STA $10
80:C0CD   8   8   LDA #$39
80:C0CF   8   8   STA $11
80:C0D1   8   8   LDA $1F18
80:C0D4   8   8   TAX
80:C0D5   8   8   LDA $9BDB,X       ; The stage selector picks the resource identifier.
80:C0D8   8   8   STA $16
80:C0DA   8   8   LDA $1F18
80:C0DD   8   8   ASL A
80:C0DE   8   8   TAX
80:C0DF   8   8   REP #$20
80:C0E1  16   8   LDA $9BCB,X
80:C0E4  16   8   STA $31
80:C0E6  16   8   LDA $9BE3,X
80:C0E9  16   8   STA $0C           ; Keep the near script pointer for the marker test.
80:C0EB  16   8   LDA #$0080
80:C0EE  16   8   STA $05
80:C0F0  16   8   LDA #$0070
80:C0F3  16   8   STA $08
80:C0F5  16   8   SEP #$20
80:C0F7   8   8   LDA ($0C)         ; Read its current instruction through DBR.
80:C0F9   8   8   AND #$3F
80:C0FB   8   8   JSL $04B967
80:C0FF   8   8   LDA $31
80:C101   8   8   ORA $32
80:C103   8   8   BEQ $80:C109
80:C105   8   8   JSL $04BCA2
80:C109   8   8   LDA #$02
80:C10B   8   8   STA $12
80:C10D   8   8   LDA #$17
80:C10F   8   8   STA $00C1
80:C112   8   8   STZ $00C9         ; Select fixed color.
80:C115   8   8   LDA #$90
80:C117   8   8   STA $00CA         ; The $90 mask selects subtraction for objects.
80:C11A   8   8   LDA #$1F
80:C11C   8   8   STA $35           ; Seed +$35 with $1F again.
80:C11E   8   8   JSL $01819A       ; Third setup copy.
80:C122   8   8   LDA #$02
80:C124   8   8   STA $00D4         ; Set the nested step to two.
80:C127   8   8   LDA $1F18
80:C12A   8   8   BNE $80:C130      ; The optional helper runs only for selector zero.
80:C12C   8   8   JSL $018156
80:C130   8   8   RTS
```

### 80:C13D

The third negative exit changes the operation.

```asm
; Source    M   X   Instruction       Interpretation
80:C13D   8   8   LDA #$3F
80:C13F   8   8   STA $00CA         ; Go back to $3F addition.
80:C142   8   8   LDA #$04
80:C144   8   8   STA $00D4         ; Select nested step four.
80:C147   8   8   JSL $02D636       ; The other path jumps here after decrementing.
80:C14B   8   8   RTS
```

### 80:C14C

Step four waits on a script marker.

```asm
; Source    M   X   Instruction       Interpretation
80:C14C   8   8   LDA $0F           ; A nonnegative marker skips pointer advancement.
80:C14E   8   8   BPL $80:C162
80:C150   8   8   REP #$20
80:C152  16   8   INC $0C           ; Increment the near pointer as a word.
80:C154  16   8   SEP #$20
80:C156   8   8   LDA ($0C)
80:C158   8   8   BMI $80:C175      ; A negative byte at the new position takes the final wait setup.
80:C15A   8   8   LDA ($0C)
80:C15C   8   8   AND #$3F
80:C15E   8   8   JSL $04B967
80:C162   8   8   JSL $02D636       ; Submit independently of the phase counter.
80:C166   8   8   JSL $04B94A
80:C16A   8   8   LDA $31
80:C16C   8   8   ORA $32
80:C16E   8   8   BEQ $80:C174
80:C170   8   8   JSL $04BCA2
80:C174   8   8   RTS
```

### 80:C175

Delay before the last ramp.

```asm
; Source    M   X   Instruction       Interpretation
80:C175   8   8   LDA #$14
80:C177   8   8   STA $35           ; Start a 20-visit wait.
80:C179   8   8   LDA #$06
80:C17B   8   8   STA $00D4         ; Select nested offset six.
80:C17E   8   8   JSL $02D636
80:C182   8   8   RTS
```

### 80:C183

Fourth preparation after the wait.

```asm
; Source    M   X   Instruction       Interpretation
80:C183   8   8   DEC $35           ; Predecrement the wait.
80:C185   8   8   BNE $80:C1B7      ; Remain here on nonzero.
80:C187   8   8   LDA #$1F
80:C189   8   8   STA $35           ; Replace the expired wait with $1F.
80:C18B   8   8   JSL $01819A       ; Fourth setup copy.
80:C18F   8   8   LDA #$15
80:C191   8   8   STA $00C1
80:C194   8   8   LDA $26
80:C196   8   8   CLC
80:C197   8   8   ADC #$37
80:C199   8   8   PEA $0000
80:C19C   8   8   PLD               ; Load D=0 for other services.
80:C19D   8   8   JSR $8691
80:C1A0   8   8   LDY #$36
80:C1A2   8   8   JSR $B47A
80:C1A5   8   8   JSR $8162
80:C1A8   8   8   PEA $0D18
80:C1AB   8   8   PLD               ; Bring back the route page.
80:C1AC   8   8   LDA #$60
80:C1AE   8   8   JSL $01802B
80:C1B2   8   8   LDA #$10
80:C1B4   8   8   STA $00D3         ; Select primary offset $10.
80:C1B7   8   8   JSL $02D636
80:C1BB   8   8   RTS
```

### 80:C052

Countdown for $D3=$08.

```asm
; Source    M   X   Instruction       Interpretation
80:C052   8   8   LDA $35           ; Read the route count on D=$0D18.
80:C054   8   8   BMI $80:C05D      ; Test bit 7 before the copy. Zero still reaches the JSL.
80:C056   8   8   JSL $01819A       ; Publish the predecrement value.
80:C05A   8   8   DEC $35           ; Count down through zero only after RTL.
80:C05C   8   8   RTS               ; Return to dispatch.
```

### 80:C0A8

Countdown for $D3=$0C.

```asm
; Source    M   X   Instruction       Interpretation
80:C0A8   8   8   LDA $35           ; Read the route count on D=$0D18.
80:C0AA   8   8   BMI $80:C0B3      ; Test bit 7 before the copy. Zero still reaches the JSL.
80:C0AC   8   8   JSL $01819A       ; Publish the predecrement value.
80:C0B0   8   8   DEC $35           ; Count down through zero only after RTL.
80:C0B2   8   8   RTS               ; Return to dispatch.
```

### 80:C131

Countdown for $D4=$02 inside $D3=$0E.

```asm
; Source    M   X   Instruction       Interpretation
80:C131   8   8   LDA $35           ; Read the route count on D=$0D18.
80:C133   8   8   BMI $80:C13D      ; Test bit 7 before the copy. Zero still reaches the JSL.
80:C135   8   8   JSL $01819A       ; Publish the predecrement value.
80:C139   8   8   DEC $35           ; Count down through zero only after RTL.
80:C13B   8   8   BRA $80:C147      ; Submit the object after the decrement.
```

### 00:C1BC

Countdown for $D3=$10.

```asm
; Source    M   X   Instruction       Interpretation
00:C1BC   8   8   LDA $35           ; Read the route count on D=$0D18.
00:C1BE   8   8   BMI $00:C1C8      ; Test bit 7 before the copy. Zero still reaches the JSL.
00:C1C0   8   8   JSL $01819A       ; Publish the predecrement value.
00:C1C4   8   8   DEC $35           ; Count down through zero only after RTL.
00:C1C6   8   8   BRA $00:C1D1      ; Submit the object after the decrement.
```

### 00:C1C8

Final exit reuses the count byte.

```asm
; Source    M   X   Instruction       Interpretation
00:C1C8   8   8   LDA #$5A
00:C1CA   8   8   STA $35           ; Replace the negative value with 90.
00:C1CC   8   8   LDA #$12
00:C1CE   8   8   STA $00D3         ; Move to primary step $12.
00:C1D1   8   8   JSL $02D636       ; Both paths reach submission.
00:C1D5   8   8   RTS
```

### 08:8118

NMI transfer from D=0 after the boot copy. Upper bits of the input survive.

Executed from `7E:2118` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8118  7E:2118   8  16   LDA $CB           ; Read the first shadow with the interrupt page active.
08:811A  7E:211A   8  16   ORA #$20          ; Force the red select bit.
08:811C  7E:211C   8  16   STA $2132         ; Write COLDATA.
08:811F  7E:211F   8  16   LDA $CC
08:8121  7E:2121   8  16   ORA #$40          ; Force green.
08:8123  7E:2123   8  16   STA $2132         ; Write the second value.
08:8126  7E:2126   8  16   LDA $CD
08:8128  7E:2128   8  16   ORA #$80          ; Force blue.
08:812A  7E:212A   8  16   STA $2132         ; Write the last value.
```

## Sources

- `docs/parity/native-code/x3/x3-actor-69.md`
- `docs/parity/native-code/x3/x3-pool-f527-1d.md`
- `docs/parity/native-code/x3/x3-shared-008561.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-service-7e2043.md`
- `docs/parity/native-code/x3/x3-shared-0085c5.md`
- `XSharp/Engine/FadingControl.cs`
- `XSharp/Engine/SceneLighting.cs`

## Open questions

- Regression boundary with D=$0D18 and $0D4D=0 at $80:C052. All three shadows become zero, the local byte becomes $FF, and the next visit changes $D3 without writing the three shadows. Directly calling $01:819A with $E1 preserves all three high bits.
- XSharp FadingControl.OnFrame interpolates normalized channels and SceneLighting exposes a four-bit brightness limit. This byte-copy interface and its ordering relative to NMI need independent comparison. The route can be interrupted and multiple writers can replace a shadow before its transfer. No visible duration follows from the call counts alone.
