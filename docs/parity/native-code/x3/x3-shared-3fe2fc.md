# X3 — One free slot lets the moving defeat effect consume two draws before the periodic burst

$3F:E2FC (headerless file offset $1FE2FC). The $3F:E252 request needs a nonzero stage, status below 3 and the low two bits of $09CC clear. It attempts allocation before drawing. The later periodic request uses a different order. The actor D, DBR=$06 and byte widths are preserved. Effect family $09 receives subtype $80 and a separate facing byte, making it move with an asymmetric 32 or 33 visit lifetime.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $09CC | 1 | Only residue zero permits the moving request. | `3F:E2FC`, `3F:E2FF` |
| Low WRAM | $09D6 | 2 | Two draws per success and zero per failed slot. | `04:BE3D`, `04:BE43`, `04:BE47`, `04:BE4A` |
| Effect | +$0A | 3 | ID $09, subtype $80 and direction 0 or $40. | `3F:E30E`, `3F:E313`, `3F:E31A`, `01:F507` |
| Effect | +$05 | 2 | Integer X only. The original fraction is untouched by creation. | `3F:E330` |
| Effect | +$08 | 2 | Integer Y only. | `3F:E344` |
| Effect | +$1A | 4 | Signed X speed and positive-up Y speed, in 256ths of a pixel per visit. | `01:F51F`, `01:F524`, `01:F54E`, `01:F560` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `3F:E253` | `FC E2` | `3F` | `3F:E2FC` | `3F:E252` | Optional moving request. |
| `3F:E256` | `4A E3` | `3F` | `3F:E34A` | `3F:E255` | Periodic request. |
| `3F:E304` | `59 D8 02` | encoded | `02:D859` | `3F:E303` | Small pool scan. |
| `3F:E320` | `35 BE 04` | encoded | `04:BE35` | `3F:E31F` | X draw. |
| `3F:E334` | `35 BE 04` | encoded | `04:BE35` | `3F:E333` | Y draw. |
| `00:F5DD` | `DE F4 01` | encoded | `01:F4DE` | `00:F5DC` | ID $09 handler. |
| `01:F500` | `67 B9 04` | encoded | `04:B967` | `01:F4FF` | Install animation. |
| `01:F529` | `4A B9 04` | encoded | `04:B94A` | `01:F528` | Advance animation. |
| `01:F549` | `8E D7 02` | encoded | `02:D78E` | `01:F548` | Position update. |
| `01:F565` | `36 D6 02` | encoded | `02:D636` | `01:F564` | Visibility. |
| `01:F56B` | `28 D9 02` | encoded | `02:D928` | `01:F56A` | Release. |
| `00:F539` | `DC F5` | `00` | `00:F5DC` | `00:DB1B` | ID $09 dispatch. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 3F:E22A

Worker phase 2.

```asm
; Source    M   X   Instruction       Interpretation
3F:E22A   8   8   LDA $0058
3F:E22D   8   8   CMP #$05
3F:E22F   8   8   BNE $3F:E249      ; Exact 5 exits through the hide branch. All other values reach $E249 with A low still equal to $0058.
```

### 3F:E249

Optional request and unconditional continuation.

```asm
; Source    M   X   Instruction       Interpretation
3F:E249   8   8   CMP #$03
3F:E24B   8   8   BCS $3F:E255      ; Reject unsigned status at least three.
3F:E24D   8   8   LDA $1FAE
3F:E250   8   8   BEQ $3F:E255      ; Stage zero omits this request.
3F:E252   8   8   JSR $E2FC
3F:E255   8   8   JMP $E34A         ; Process +$36 independently, including after a slot rejection.
```

### 3F:E2FC

Four-visit gate.

```asm
; Source    M   X   Instruction       Interpretation
3F:E2FC   8   8   LDA $09CC
3F:E2FF   8   8   AND #$03          ; Only low bits matter. The skip returns A low=1..3, N/Z clear, C/V unchanged, X intact.
3F:E301   8   8   BNE $3F:E349
3F:E303   8   8   JSL $02D859       ; Search forty two-byte headers at stride $20. A failure leaves X=$1D18, M8/X16 and A=$1D01. No generator call on this path.
3F:E307   8   8   BNE $3F:E347
```

### 3F:E309

Successful $09 producer.

```asm
; Source    M   X   Instruction       Interpretation
3F:E309   8  16   INC $0000,X       ; Set the low status byte to one. The routine byte is already zero.
3F:E30C   8  16   LDA #$09
3F:E30E   8  16   STA $000A,X
3F:E311   8  16   LDA #$80
3F:E313   8  16   STA $000B,X       ; Subtype $80 selects animation zero and the moving branch.
3F:E316   8  16   LDA $11
3F:E318   8  16   AND #$40          ; Retain only facing bit 6 from the owner.
3F:E31A   8  16   STA $000C,X
3F:E31D   8  16   REP #$20
3F:E31F  16  16   JSL $04BE35       ; Draw only after reserving the slot.
3F:E323  16  16   AND #$001F
3F:E326  16  16   LSR A             ; Magnitude is bits 1..4. Bit zero chooses the sign.
3F:E327  16  16   BCC $3F:E32D
3F:E329  16  16   EOR #$FFFF
3F:E32C  16  16   INC A             ; Negate by complement and increment. Both signs can give zero.
3F:E32D  16  16   CLC
3F:E32E  16  16   ADC $05
3F:E330  16  16   STA $0005,X       ; X spans -15..15 pixels around the actor, modulo 65536.
3F:E333  16  16   JSL $04BE35
3F:E337  16  16   AND #$000F        ; Y uses the lower four bits, giving -7..7.
3F:E33A  16  16   LSR A
3F:E33B  16  16   BCC $3F:E341
3F:E33D  16  16   EOR #$FFFF
3F:E340  16  16   INC A
3F:E341  16  16   CLC
3F:E342  16  16   ADC $08           ; N/Z/C/V on success describe the final word addition.
3F:E344  16  16   STA $0008,X
3F:E347  16  16   SEP #$30          ; Both paths return byte widths. X retains only the slot low byte or $18 at exhaustion.
```

### 3F:E349

Return to $E255.

```asm
; Source    M   X   Instruction       Interpretation
3F:E349   8   8   RTS               ; Y unchanged. A contains the final Y word on success.
```

### 04:BE35

Random update for both accepted coordinates.

```asm
; Source    M   X   Instruction       Interpretation
04:BE35  16  16   PHP
04:BE36  16  16   REP #$20
04:BE38  16  16   LDA $09D6
04:BE3B  16  16   ASL A
04:BE3C  16  16   CLC
04:BE3D  16  16   ADC $09D6         ; Add the original seed to its doubled value with carry clear.
04:BE40  16  16   XBA
04:BE41  16  16   SEP #$20
04:BE43   8  16   STA $09D7         ; The new high seed byte is bits 8..15 of three times the old seed.
04:BE46   8  16   CLC
04:BE47   8  16   ADC $09D6         ; The new low byte adds that high byte to the old low byte modulo 256.
04:BE4A   8  16   STA $09D6
04:BE4D   8  16   PLP               ; Restore the original status including M16 and X16 in this calling path.
```

### 00:DB17

Ordinary small-effect sweep.

```asm
; Source    M   X   Instruction       Interpretation
00:DB17   8   8   LDA $0A           ; Read the ID at the newly selected effect D and index the program-bank wrapper by twice its value.
00:DB19   8   8   ASL A
00:DB1A   8   8   TAX
00:DB1B   8   8   JSR ($F527,X)
```

### 00:F5DC

ID $09 wrapper.

```asm
; Source    M   X   Instruction       Interpretation
00:F5DC   8   8   JSL $01F4DE       ; The existing contact-effect review also covers this shared consumer.
00:F5E0   8   8   RTS
```

### 01:F4F7

Moving branch on first dispatch.

```asm
; Source    M   X   Instruction       Interpretation
01:F4F7   8   8   LDA #$78
01:F4F9   8   8   STA $1E           ; The initialized $78 byte does not control moving release.
01:F4FB   8   8   LDA $0B
01:F4FD   8   8   AND #$7F          ; Select zero from $80 before testing the original high bit again.
01:F4FF   8   8   JSL $04B967
01:F503   8   8   LDA $0B
01:F505   8   8   BPL $01:F528
01:F507   8   8   LDA $0C
01:F509   8   8   BEQ $01:F516      ; Direction zero takes the positive start.
01:F50B   8   8   LDA #$40
01:F50D   8   8   TSB $11
01:F50F   8   8   REP #$20
01:F511  16   8   LDA #$FF40        ; Direction $40 starts at -192 subpixels.
01:F514  16   8   BRA $01:F51F
```

### 01:F516

Positive start and common initialization.

```asm
; Source    M   X   Instruction       Interpretation
01:F516   8   8   LDA #$40
01:F518   8   8   TRB $11
01:F51A   8   8   REP #$20
01:F51C  16   8   LDA #$00C0        ; Start at +192 subpixels.
01:F51F  16   8   STA $1A
01:F521  16   8   LDA #$0200
01:F524  16   8   STA $1C           ; The mover subtracts +512 from Y for two upward pixels.
01:F526  16   8   SEP #$20
01:F528   8   8   JSL $04B94A
01:F52C   8   8   LDA $0B
01:F52E   8   8   BMI $01:F548      ; Moving variants bypass the stationary script-end branch.
```

### 01:F548

Move first, then reduce speed.

```asm
; Source    M   X   Instruction       Interpretation
01:F548   8   8   JSL $02D78E
01:F54C   8   8   REP #$20
01:F54E  16   8   LDA $1A           ; Read the horizontal speed after integrating.
01:F550  16   8   BMI $01:F55A
01:F552  16   8   SEC
01:F553  16   8   SBC #$0006        ; Positive side loses six each visit.
01:F556  16   8   BMI $01:F568      ; Exactly zero survives visit 32. Visit 33 moves vertically once more then retires.
01:F558  16   8   BRA $01:F560
```

### 01:F55A

Negative start.

```asm
; Source    M   X   Instruction       Interpretation
01:F55A  16   8   CLC
01:F55B  16   8   ADC #$0006
01:F55E  16   8   BPL $01:F568      ; Adding six to -6 gives zero, so retire on visit 32 without storing the zero.
01:F560  16   8   STA $1A
01:F562  16   8   SEP #$20
01:F564   8   8   JML $02D636       ; Surviving records go through visibility.
```

### 01:F568

Small-slot release.

```asm
; Source    M   X   Instruction       Interpretation
01:F568  16   8   SEP #$20          ; Return to byte A before cleanup.
01:F56A   8   8   JML $02D928
```

## Sources

- `docs/parity/native-code/x3/x3-boss-victory.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-service-04d757.md`
- `docs/parity/native-code/x3/x3-actor-hamma-hamma.md`
- `XSharp/Engine/Entities/Enemies/Enemy.cs`
- `XSharp.Enemies.X3/Enemies/Functional/X3RoomDefeat.cs`
- `XSharp.Enemies.X3/Enemies/Functional/HellCrusher.cs`
- `XSharp.Enemies.X3/Enemies/Functional/Hotareeca.cs`

## Open questions

- Regression. test_x3_banks3c_3f.py varies all five active phases, stages 0 and 7, every counter residue and zero through two vacancies. With seed $8A95 and a simultaneous periodic expiry, a successful moving request leads to five draws and seed $53C1. Otherwise there are three draws and seed $97A8. With one slot left the moving effect wins. The periodic draws still happen.
- Separate scheduler check. Seed $8A95 gives offsets (+10,0). An initial (139,120) then ends at X=151.375 and Y=54 on the positive branch, or X=126.625 and Y=56 on the negative branch. This uses the ordinary sweep with initial fractions zero. It does not predict which sweep runs throughout a live defeat.
- XSharp. X3RoomDefeat.Advance and Enemy.EmitX3RoomDestructionBurst describe the periodic request. Neither issues this prior $09/$80 request in the checked Hell Crusher or Hotareeca path. Compare pool pressure and generator order across a real encounter before attributing downstream behavior to the extra draws.
