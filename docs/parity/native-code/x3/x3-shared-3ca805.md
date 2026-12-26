# X3 — Hell Crusher body link, attached X follow and signal ordering

$3C:A805 (headerless file offset $1E2805). Both child steps enter with D on the child, DBR=$06 and byte registers. Y is a byte offset into a pair table. Arm offset zero follows integer body X minus two and separately follows body Y. Attached tracks use offset four to copy integer X only. Signal three bypasses the arm follow but starts the track delay after the track X copy. Neither follow overwrites position fractions. This extends the previous initialization and ownership review through the live coordinate reads.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Child at D | +$3E | 2 | Body slot address, checked by the outer handler. The coordinate service itself does not validate identity or activity. | `3C:A68E`, `3C:A80C`, `3C:A821` |
| Child at D | +$05 | 2 | Integer X, independent of child +$04 and owner +$04. | `3C:A80E`, `3C:A815` |
| Child at D | +$08 | 2 | Integer Y, updated on the ordinary arm path only. | `3C:A823`, `3C:A82A` |
| Bank $06 | $C4BC | 8 | Two pairs of signed words in order (−2,0) and (0,32). The second vertical word is not used at $3C:A530. | `3C:A812`, `3C:A827`, `3C:A52E` |
| Arm at D | +$34 | 1 | Cached owner step for script selection. | `3C:A848`, `3C:A857`, `3C:A861` |
| Tracks at D | +$39 | 1 | Windup visit counter loaded with $60 after signal three. | `3C:A541`, `3C:A550` |
| Bank $7F | $CD91 | 1 | Signals one and three skip arm follow. Two is acknowledged by the attached track. | `3C:A41E`, `3C:A533`, `3C:A54B` |
| Low WRAM | $1EA2 | 2 | Shared word adjusted by the track X difference. | `3C:A877`, `3C:A87E` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `3C:A42D` | `05 A8` | `3C` | `3C:A805` | `3C:A42C` | Arm X. |
| `3C:A432` | `1A A8` | `3C` | `3C:A81A` | `3C:A431` | Arm Y. |
| `3C:A435` | `2F A8` | `3C` | `3C:A82F` | `3C:A434` | Cached timing selector. |
| `3C:A438` | `4A B9 04` | encoded | `04:B94A` | `3C:A437` | Clock after follow. |
| `3C:A43F` | `67 B9 04` | encoded | `04:B967` | `3C:A43E` | Trigger timing. |
| `3C:A4DE` | `AE BF 04` | encoded | `04:BFAE` | `3C:A4DD` | Support resolution. |
| `3C:A4E7` | `6D A8` | `3C` | `3C:A86D` | `3C:A4E6` | Displacement adjustment. |
| `3C:A4F0` | `7F C0 04` | encoded | `04:C07F` | `3C:A4EF` | Rider motion. |
| `3C:A531` | `05 A8` | `3C` | `3C:A805` | `3C:A530` | Track X. |
| `3C:A41A` | `1E A4` | `3C` | `3C:A41E` | `3C:A416` | Arm attached. |
| `3C:A41C` | `4D A4` | `3C` | `3C:A44D` | `3C:A416` | Drill cycle. |
| `3C:A522` | `2E A5` | `3C` | `3C:A52E` | `3C:A4E3` | Track attached. |
| `3C:A524` | `50 A5` | `3C` | `3C:A550` | `3C:A4E3` | Windup. |
| `3C:A526` | `62 A5` | `3C` | `3C:A562` | `3C:A4E3` | Outbound. |
| `3C:A528` | `7F A5` | `3C` | `3C:A57F` | `3C:A4E3` | Hold. |
| `3C:A52A` | `94 A5` | `3C` | `3C:A594` | `3C:A4E3` | Return. |
| `3C:A52C` | `AB A5` | `3C` | `3C:A5AB` | `3C:A4E3` | Alignment. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 3C:A805

Horizontal follow.

```asm
; Source    M   X   Instruction       Interpretation
3C:A805   8   8   REP #$30          ; Widen both register groups.
3C:A807  16  16   TYA
3C:A808  16  16   AND #$00FF        ; Zero-extend Y low. It is already a byte displacement, with no local bound check.
3C:A80B  16  16   TAY
3C:A80C  16  16   LDX $3E           ; Read the body slot pointer from the child.
3C:A80E  16  16   LDA $0005,X       ; Load body integer X through the low WRAM mirror.
3C:A811  16  16   CLC               ; Ignore incoming carry.
3C:A812  16  16   ADC $C4BC,Y       ; Add signed offset −2 for the arm, zero for the tracks, modulo 65536.
3C:A815  16  16   STA $05           ; Store only integer X, preserving the child fraction.
3C:A817  16  16   SEP #$30          ; Return to byte widths without changing N/Z/C/V from the word addition.
3C:A819   8   8   RTS               ; B:A holds the result. Low X is the owner address low byte. Low Y, D and DBR survive.
```

### 3C:A81A

Vertical counterpart reached by the arm.

```asm
; Source    M   X   Instruction       Interpretation
3C:A81A   8   8   REP #$30
3C:A81C  16  16   TYA
3C:A81D  16  16   AND #$00FF
3C:A820  16  16   TAY
3C:A821  16  16   LDX $3E           ; Reload the owner pointer after the previous truncation of X.
3C:A823  16  16   LDA $0008,X
3C:A826  16  16   CLC
3C:A827  16  16   ADC $C4BE,Y       ; The adjacent word at offset zero is zero.
3C:A82A  16  16   STA $08           ; Replace integer Y only. The attached track caller does not call this helper.
3C:A82C  16  16   SEP #$30
3C:A82E   8   8   RTS
```

### 3C:A68B

Link installation in the existing body allocator.

```asm
; Source    M   X   Instruction       Interpretation
3C:A68B   8  16   REP #$20
3C:A68D  16  16   TDC               ; Body D, not child X.
3C:A68E  16  16   STA $003E,X       ; Store the complete owner address.
3C:A691  16  16   SEP #$30
3C:A693   8   8   RTS
```

### 3C:A40B

Active arm following its owner-lifetime checks.

```asm
; Source    M   X   Instruction       Interpretation
3C:A40B   8  16   LDA $0011,X
3C:A40E   8  16   ORA #$30
3C:A410   8  16   STA $11           ; Update attributes from owner flags OR $30.
3C:A412   8  16   SEP #$10
3C:A414   8   8   LDX $03
3C:A416   8   8   JSR ($A41A,X)     ; Arm step zero indexes the follow and trigger decision.
3C:A419   8   8   RTS
```

### 3C:A41E

Arm before the drill.

```asm
; Source    M   X   Instruction       Interpretation
3C:A41E   8   8   LDA $7FCD91
3C:A422   8   8   CMP #$01
3C:A424   8   8   BEQ $3C:A43C      ; Signal one bypasses both coordinate writes.
3C:A426   8   8   CMP #$03
3C:A428   8   8   BEQ $3C:A43C      ; Signal three also bypasses both.
3C:A42A   8   8   LDY #$00
3C:A42C   8   8   JSR $A805         ; Use the first horizontal offset.
3C:A42F   8   8   LDY #$00
3C:A431   8   8   JSR $A81A         ; Independently copy integer Y.
3C:A434   8   8   JSR $A82F         ; Update the owner-dependent timing selection before advancing it.
3C:A437   8   8   JSL $04B94A
3C:A43B   8   8   RTS
```

### 3C:A43C

Arm trigger.

```asm
; Source    M   X   Instruction       Interpretation
3C:A43C   8   8   LDA #$06
3C:A43E   8   8   JSL $04B967       ; Select script six immediately.
3C:A442   8   8   LDA #$30
3C:A444   8   8   JSL $01802B
3C:A448   8   8   LDA #$02
3C:A44A   8   8   STA $03           ; Enter step two with the previous coordinates.
3C:A44C   8   8   RTS
```

### 3C:A82F

Timing update following both coordinate writes.

```asm
; Source    M   X   Instruction       Interpretation
3C:A82F   8   8   REP #$10
3C:A831   8  16   LDX $3E
3C:A833   8  16   LDA $003B,X
3C:A836   8  16   BNE $3C:A86A      ; Nonzero owner +$3B bypasses this selection.
3C:A838   8  16   LDA $0001,X
3C:A83B   8  16   BEQ $3C:A86A      ; An owner in mode zero also skips.
3C:A83D   8  16   LDA $0003,X
3C:A840   8  16   CMP #$02
3C:A842   8  16   BEQ $3C:A850      ; Owner steps two and four take the other timing path.
3C:A844   8  16   CMP #$04
3C:A846   8  16   BEQ $3C:A850
3C:A848   8  16   CMP $34
3C:A84A   8  16   BEQ $3C:A86A      ; Unchanged cached steps skip reselection.
3C:A84C   8  16   LDA #$05          ; Otherwise request script five.
3C:A84E   8  16   BRA $3C:A85D
```

### 3C:A850

Special owner steps and script change.

```asm
; Source    M   X   Instruction       Interpretation
3C:A850   8  16   LDA #$B4
3C:A852   8  16   STA $39           ; Write 180 even when the cached step still matches.
3C:A854   8  16   LDA $0003,X
3C:A857   8  16   CMP $34
3C:A859   8  16   BEQ $3C:A86A
3C:A85B   8  16   LDA #$09          ; Select script nine on change.
3C:A85D   8  16   PHA
3C:A85E   8  16   LDA $0003,X
3C:A861   8  16   STA $34           ; Cache the new step before installing its script.
3C:A863   8  16   PLA
3C:A864   8  16   SEP #$10
3C:A866   8   8   JSL $04B967
```

### 3C:A86A

Timing exit.

```asm
; Source    M   X   Instruction       Interpretation
3C:A86A   8  16   SEP #$10          ; Normalize X after the changed and unchanged paths.
3C:A86C   8   8   RTS
```

### 3C:A4D7

Attached platform order in the track caller.

```asm
; Source    M   X   Instruction       Interpretation
3C:A4D7   8  16   SEP #$10
3C:A4D9   8   8   LDA #$80
3C:A4DB   8   8   STA $2C
3C:A4DD   8   8   JSL $04BFAE       ; Resolve support at the old position.
3C:A4E1   8   8   LDX $03
3C:A4E3   8   8   JSR ($A522,X)     ; Then dispatch the track step.
3C:A4E6   8   8   JSR $A86D         ; Subtract integer displacement from a shared word.
3C:A4E9   8   8   LDA $2C
3C:A4EB   8   8   BIT #$01
3C:A4ED   8   8   BEQ $3C:A4F3
3C:A4EF   8   8   JSL $04C07F       ; Carry only when the support bit was set.
```

### 3C:A52E

Attached track step.

```asm
; Source    M   X   Instruction       Interpretation
3C:A52E   8   8   LDY #$04
3C:A530   8   8   JSR $A805         ; Read the second pair’s horizontal offset, zero.
3C:A533   8   8   LDA $7FCD91       ; Read the shared signal only after following X.
3C:A537   8   8   CMP #$03
3C:A539   8   8   BNE $3C:A545
3C:A53B   8   8   LDA #$02
3C:A53D   8   8   STA $03           ; Three selects step two.
3C:A53F   8   8   LDA #$60
3C:A541   8   8   STA $39           ; Seed 96. No decrement on this visit.
3C:A543   8   8   BRA $3C:A54F
```

### 3C:A545

Attached acknowledgment.

```asm
; Source    M   X   Instruction       Interpretation
3C:A545   8   8   CMP #$02
3C:A547   8   8   BNE $3C:A54F
3C:A549   8   8   LDA #$05
3C:A54B   8   8   STA $7FCD91       ; Change signal two to five. All other non-three values leave the signal unchanged.
3C:A54F   8   8   RTS
```

### 3C:A550

Track step two.

```asm
; Source    M   X   Instruction       Interpretation
3C:A550   8   8   DEC $39           ; Count subsequent track visits.
3C:A552   8   8   BNE $3C:A561
3C:A554   8   8   REP #$20
3C:A556  16   8   LDA #$FD00
3C:A559  16   8   STA $1A           ; On expiry set speed $FD00, three pixels left per integration.
3C:A55B  16   8   SEP #$20
3C:A55D   8   8   LDA #$04
3C:A55F   8   8   STA $03           ; Enter the outbound step.
3C:A561   8   8   RTS
```

### 3C:A86D

Track displacement accumulator.

```asm
; Source    M   X   Instruction       Interpretation
3C:A86D   8   8   REP #$20
3C:A86F  16   8   LDA $05
3C:A871  16   8   SEC
3C:A872  16   8   SBC $22           ; Subtract the word at +$22 from current integer X.
3C:A874  16   8   STA $0000
3C:A877  16   8   LDA $1EA2
3C:A87A  16   8   SEC
3C:A87B  16   8   SBC $0000
3C:A87E  16   8   STA $1EA2         ; Subtract that displacement from $1EA2 modulo 65536.
3C:A881  16   8   SEP #$20
3C:A883   8   8   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-actor-hell-crusher.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/enemies/native/review/X3-HellCrusher.md`
- `XSharp.Enemies.X3/Enemies/Functional/HellCrusher.cs`
- `XSharp.Enemies.X3/Enemies/Functional/HellCrusherPart.cs`
- `XSharp.Tests/X3HellCrusherTests.cs`

## Open questions

- Regression. Give the body and both children different position fractions. Test arm body X=1 and 2, then signal three for both children. Only the tracks follow X on that visit. Repeat signal two for the track acknowledgment, then 96 windup visits.
- HellCrusher.AdvanceTracks preserves BasePosition.Y while attached, matching the missing vertical call. HellCrusherPart.OnThink assigns body.PixelOrigin minus (2,0) to the arm. Trace whether the managed arm updates on the same visit that the native signal bypasses follow and whether child fractions can remain nonzero during ordinary play.
