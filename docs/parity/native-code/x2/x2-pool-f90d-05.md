# X2 — Weapon slot $05, eight-step flight and reflected return

X2 USA 637079014421563283cded6aeaa0604597b2e33c. This selector belongs to the $F90D player weapon pool, with no direct stage family. $01:8791 indexes five local subroutines. ID $05 computes velocity from a rotating sample plus a facing-adjusted drift, replacing its velocity each movement tick. A separate phase reverses horizontal drift and adds upward drift without moving on that tick. An out-of-window result releases the slot, as does the final phase. The meaning of this weapon in ordinary play must be distinguished from what the dispatch table permits. Across eight uninterrupted movement calls the signed table contributions cancel. Integrating the sampled values gives 48 pixels forward and no net vertical shift before reversal. After one reversal the same cycle produces 48 pixels backward and 24 up if facing remains fixed. These are static arithmetic checks. Actor contact supplies all three external response states. A numeric survivor forces retirement even for a zero cell, lethal damage selects state six, and $80 selects reversal with +$30 incremented twice over the two calls. Rows 0, 5 and 9 show $80, 0 and 2 respectively in column 5.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Weapon slot direct page | +$00 | 1 | Activation byte. The selective pass tests bit 7. Allocation checks a zero header word. | `80:D0A8`, `80:D0CA`, `00:DB07`, `00:DB69` |
| Weapon slot direct page | +$01 | 1 | Even program-table offset. Zero initializes, two moves, four reverses drift, six resumes and eight retires. | `01:8791`, `01:88CF`, `01:883A` |
| Weapon slot direct page | +$04 | 3 | X in 16.8 fixed point. Only the integer word at +$05 is set during placement. | `01:8917`, `00:D9B2`, `00:D9C3` |
| Weapon slot direct page | +$07 | 3 | Y in 16.8 fixed point, increasing downward. Fraction at +$07 preserved on initialization. | `01:8926`, `00:D9C8`, `00:D9DF` |
| Weapon slot direct page | +$0A | 1 | Weapon ID $05. An unrelated stage object with ID $05 does not index this table. | `80:D100`, `01:88D3`, `01:8919` |
| Weapon slot direct page | +$0E | 1 | Visibility marker tested only after movement submission. | `80:D0FE`, `01:8818`, `00:D87B`, `00:D882` |
| Weapon slot direct page | +$11 | 1 | Initial flags ($09E9 AND $70) OR 4. Facing bit 6 selects both phase direction and bias sign. | `01:88E9`, `01:87C5`, `01:87FA`, `01:890B` |
| Weapon slot direct page | +$16 | 1 | Group 8. Script 5 is supplied separately. | `01:87BC`, `01:87C0` |
| Weapon slot direct page | +$1A | 2 | Signed Q8 vx recomputed from a sampled component and X drift. | `01:87EE`, `01:8805`, `00:D9B4` |
| Weapon slot direct page | +$1C | 2 | Signed Q8 vy, positive upward, recomputed with Y drift. | `01:87F6`, `01:880C`, `00:D9CA` |
| Weapon slot direct page | +$20 | 2 | Shape selector $B5F2. The dispatch uses a different table. | `01:87B2` |
| Weapon slot direct page | +$22 | 2 | Prior integer X saved only on the ordinary path. | `80:D0F4` |
| Weapon slot direct page | +$24 | 2 | Prior integer Y saved only on the ordinary path. | `80:D0F8` |
| Weapon slot direct page | +$2C | 2 | Word additionally cleared by extended retirement. | `00:DB6F` |
| Weapon slot direct page | +$30 | 1 | Interaction gate cleared at launch, incremented on reverse and retirement. | `01:88EB`, `01:8836`, `01:8841` |
| Weapon slot direct page | +$37 | 1 | Phase. Starts at zero and traverses eight values separated by four, scaled by four again for the byte index. | `01:87A4`, `01:87C9`, `01:87D7`, `01:87E1` |
| Weapon slot direct page | +$38 | 2 | Horizontal drift initialized to $0600, negated by state four before applying facing. | `01:87AB`, `01:87F8`, `01:8829` |
| Weapon slot direct page | +$3A | 2 | Upward drift initialized to zero and changed to $0300 by state four. | `01:87AD`, `01:8807`, `01:882E` |
| Weapon slot direct page | +$3C | 1 | Cached muzzle pair byte offset used without scaling or range check here. | `01:88ED` |
| WRAM | $1F25 | 1 | Nonzero selects the restricted pass. Re-evaluated between records. | `80:D0AF`, `80:D0DD` |
| Player DP $09D8 | +$35 | 1 | Player shot count at $0A0D decremented on either release route. | `01:8843` |
| ROM under DB $06 | $F324 | 128 | 32 records of signed little-endian X and upward Y words. ID $05 samples records 0, 4, 8, 12, 16, 20, 24 and 28. X and Y each use three left shifts. | `01:87E8`, `01:87F0` |
| ROM under DB $06 | $B5F6 + pose | 2 | Unsigned X magnitude followed by signed Y offset. Facing selects the X sign. | `01:88EF`, `01:88FB` |
| Player DP $09D8 | +$59 | 1 | Queued request divided by two for the provisional actor lookup. | `08:B837`, `08:B863` |
| ROM under DB $06 | $AF61 | 22 | Rows of eleven one-byte selectors for ordinary and charged specials. | `08:B90C` |
| ROM under DB $06 | $AFF4 | 6 | Two rows of three bytes indexed by stock. Neither contains $05. | `08:B064`, `08:B089` |
| Actor direct page | +$28 | 1 | Actor damage row selector. The ID 5 column is chosen only after loading the row displacement. | `08:DAB2`, `08:DAB9`, `08:DABD` |
| Contact scratch | $0000 | 2 | Masked weapon ID temporarily, then saved slot X on negative-cell route. | `08:DAA6`, `08:DAD9`, `08:DB7D` |
| Weapon slot via X | +$01 | 1 | Externally written for contact. $04 reflects, $06 resumes and $08 retires. | `08:DB13`, `08:DB31`, `08:DB82`, `08:DBA8` |
| Weapon slot via X | +$30 | 1 | On a reflected ID 5 this gate increments in the special handler, then again at $01:8836. | `08:D7B6`, `08:DB23`, `08:DB93`, `01:8836` |
| Player DP $09D8 | +$59 | 1 | Reviewed direct writers queue 2, 4, 6 or 8 and the return paths clear the byte. | `08:B040`, `08:B053`, `08:BC72`, `08:BCA4`, `08:BCE6`, `08:BD2A`, `08:BD6E`, `08:BE01`, `08:B797`, `08:B834` |
| ROM under DB $06 | $AF22 | 6 | First six provisional selector bytes $00, $01, $03, $1D, $03, $01. For observed request codes zero through eight the highest index is four. | `08:B867` |
| ROM under DB $06 | $F3A4 | 2 | Relative word $00B2 for actor row zero. Adding column 5 selects $06:F45B, cell $80 for reversal. | `08:DAB9`, `08:DABD`, `08:DAD4` |
| ROM under DB $06 | $F3AE | 2 | Relative word $008C for actor row 5. Column 5 reaches $06:F435, a zero that still leads to state 8 on a surviving actor. | `08:DAB9`, `08:DAD4`, `08:DB13` |
| ROM under DB $06 | $F3B6 | 2 | Relative word $01BC for actor row 9. Column 5 at $06:F565 supplies damage two. | `08:DAB9`, `08:DAD4`, `08:DB02` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D0AD` | `F0 D0` | `80` | `80:D0F0` | `80:D0AC` | Normal near call saves coordinates. |
| `80:D0D1` | `FA D0` | `80` | `80:D0FA` | `80:D0D0` | Selective near call enters after the saves. |
| `01:8797` | `A1 87` | `01` | `01:87A1` | `01:8793` | Weapon state byte index $00 in program bank. |
| `01:8799` | `C5 87` | `01` | `01:87C5` | `01:8793` | Weapon state byte index $02 in program bank. |
| `01:879B` | `21 88` | `01` | `01:8821` | `01:8793` | Weapon state byte index $04 in program bank. |
| `01:879D` | `38 88` | `01` | `01:8838` | `01:8793` | Weapon state byte index $06 in program bank. |
| `01:879F` | `41 88` | `01` | `01:8841` | `01:8793` | Weapon state byte index $08 in program bank. |
| `01:87A2` | `CD 88` | `01` | `01:88CD` | `01:87A1` | Same-bank shared placement and mode setup. |
| `08:DB79` | `7D DB` | `08` | `08:DB7D` | `08:DADF` | Negative cell byte index $00 in program bank. |
| `08:DB7B` | `A3 DB` | `08` | `08:DBA3` | `08:DADF` | Negative cell byte index $02 in program bank. |
| `08:B718` | `37 B8` | `08` | `08:B837` | `08:B717` | Generic mapper for the first route. |
| `08:B7CB` | `37 B8` | `08` | `08:B837` | `08:B7CA` | Generic mapper for the second route. |
| `03:8268` | `9C 8A` | `03` | `03:8A9C` | `03:8267` | Indirect ID helper near call. |
| `03:8369` | `9C 8A` | `03` | `03:8A9C` | `03:8368` | Indirect ID helper near call. |
| `03:8487` | `9C 8A` | `03` | `03:8A9C` | `03:8486` | Indirect ID helper near call. |
| `03:8625` | `9C 8A` | `03` | `03:8A9C` | `03:8624` | Indirect ID helper near call. |
| `08:D7C2` | `9B DA` | `08` | `08:DA9B` | `08:D7C1` | Transfer from overlap scan to the damage resolver. |
| `80:F917` | `72 F9` | `80` | `80:F972` | `80:D104` | Indexed $F90D dispatch word for local ID $05. |
| `80:F973` | `91 87 01` | encoded | `01:8791` | `80:F972` | Complete 24-bit JSL operand of the bank $80 bridge. |
| `80:D0DA` | `59 D8 00` | encoded | `00:D859` | `80:D0D9` | Selective presentation and stride / JSL operand. |
| `01:87B7` | `59 D8 00` | encoded | `00:D859` | `01:87B6` | Initialize / JSL operand. |
| `01:87C1` | `90 C6 08` | encoded | `08:C690` | `01:87C0` | Initialize / JSL operand. |
| `01:8811` | `AF D9 00` | encoded | `00:D9AF` | `01:8810` | Phase sample and movement / JSL operand. |
| `01:8815` | `59 D8 00` | encoded | `00:D859` | `01:8814` | Phase sample and movement / JSL operand. |
| `01:881D` | `73 C6 08` | encoded | `08:C673` | `01:881C` | Phase sample and movement / JSL operand. |
| `01:8833` | `59 D8 00` | encoded | `00:D859` | `01:8832` | Reverse bias / JSL operand. |
| `01:883D` | `73 C6 08` | encoded | `08:C673` | `01:883C` | Resume flight / JSL operand. |
| `01:8847` | `67 DB 00` | encoded | `00:DB67` | `01:8846` | Release weapon / JSL operand. |
| `08:DAFA` | `1E 85 00` | encoded | `00:851E` | `08:DAF9` | Surviving contact / JSL operand. |
| `08:DB0E` | `1E 85 00` | encoded | `00:851E` | `08:DB0D` | Surviving contact / JSL operand. |
| `08:B09B` | `49 85 00` | encoded | `00:8549` | `08:B09A` | Second stock lookup and activation / JSL operand. |
| `08:DB9F` | `1E 85 00` | encoded | `00:851E` | `08:DB9E` | Special cell $80 / JSL operand. |
| `08:D7BC` | `65 D8 08` | encoded | `08:D865` | `08:D7BB` | Actor tests weapon slots / JSL operand. |
| `08:B712` | `02 DB 00` | encoded | `00:DB02` | `08:B711` | First generic allocation / JSL operand. |
| `08:B7C5` | `02 DB 00` | encoded | `00:DB02` | `08:B7C4` | Second generic allocation / JSL operand. |
| `03:8AA0` | `02 DB 00` | encoded | `00:DB02` | `03:8A9F` | Separate indirect producer / JSL operand. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D0A0

Normal weapon pass

```asm
; Source    M   X   Instruction       Interpretation
80:D0A0   8   8   REP #$20
80:D0A2  16   8   LDA #$10D8        ; First record at $10D8.
80:D0A5  16   8   TCD
80:D0A6  16   8   SEP #$30          ; Establish byte A and indices.
80:D0A8   8   8   LDA $00
80:D0AA   8   8   BEQ $80:D0AF      ; Skip inactive records.
80:D0AC   8   8   JSR $D0F0         ; Call the coordinate-saving path.
80:D0AF   8   8   LDA $1F25
80:D0B2   8   8   BNE $80:D0DD      ; Recheck the pass selector after each slot.
80:D0B4   8   8   REP #$21
80:D0B6  16   8   TDC
80:D0B7  16   8   ADC #$0040        ; Stride 64.
80:D0BA  16   8   CMP #$1318        ; End exclusive $1318, nine slots.
80:D0BD  16   8   BCC $80:D0A5
80:D0BF  16   8   SEP #$30
80:D0C1   8   8   RTS
```

### 80:D0C2

Selective weapon pass

```asm
; Source    M   X   Instruction       Interpretation
80:D0C2   8   8   REP #$20
80:D0C4  16   8   LDA #$10D8        ; Same first address.
80:D0C7  16   8   TCD
80:D0C8  16   8   SEP #$30
80:D0CA   8   8   LDA $00
80:D0CC   8   8   BEQ $80:D0DD
80:D0CE   8   8   BPL $80:D0D5      ; Positive live slots skip logic.
80:D0D0   8   8   JSR $D0FA         ; Negative headers dispatch without saving coordinates.
80:D0D3   8   8   BRA $80:D0DD      ; Continue at mode check.
```

### 80:D0D5

Selective presentation and stride

```asm
; Source    M   X   Instruction       Interpretation
80:D0D5   8   8   LDA $0E
80:D0D7   8   8   BPL $80:D0DD      ; Only marked slots reach presentation.
80:D0D9   8   8   JSL $00D859       ; No weapon update on this route.
80:D0DD   8   8   LDA $1F25
80:D0E0   8   8   BEQ $80:D0AF      ; Switch back if $1F25 clears.
80:D0E2   8   8   REP #$21
80:D0E4  16   8   TDC
80:D0E5  16   8   ADC #$0040
80:D0E8  16   8   CMP #$1318        ; End at the same bound.
80:D0EB  16   8   BCC $80:D0C7
80:D0ED  16   8   SEP #$30
80:D0EF   8   8   RTS
```

### 80:D0F0

Weapon preparation and dispatch

```asm
; Source    M   X   Instruction       Interpretation
80:D0F0   8   8   REP #$20          ; Enter with byte registers from normal scan.
80:D0F2  16   8   LDA $05
80:D0F4  16   8   STA $22           ; Save integer X.
80:D0F6  16   8   LDA $08
80:D0F8  16   8   STA $24           ; Save integer Y.
80:D0FA  16   8   SEP #$20          ; Selective path joins here with byte A already, ordinary path narrows.
80:D0FC   8   8   LDA #$80
80:D0FE   8   8   TRB $0E           ; Reset presentation marker bit.
80:D100   8   8   LDA $0A           ; Double weapon ID.
80:D102   8   8   ASL A
80:D103   8   8   TAX
80:D104   8   8   JMP ($F90D,X)     ; Indirect jump through bank $80 words, $05 gives $F90D+$0A.
```

### 00:DB02

Weapon pool allocator

```asm
; Source    M   X   Instruction       Interpretation
00:DB02   8   8   REP #$30
00:DB04  16  16   LDX #$10D8        ; Search the same nine records.
00:DB07  16  16   LDA $0000,X
00:DB0A  16  16   BEQ $00:DAFF      ; A zero word header means free.
00:DB0C  16  16   TXA
00:DB0D  16  16   CLC
00:DB0E  16  16   ADC #$0040        ; Advance by $40.
00:DB11  16  16   TAX
00:DB12  16  16   CPX #$1318        ; End exclusive $1318.
00:DB15  16  16   BCC $00:DB07
00:DB17  16  16   SEP #$20
00:DB19   8  16   LDA #$01          ; A=1, Z clear on failure.
00:DB1B   8  16   RTL
```

### 00:DAFF

Allocator success

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set M8 and Z, retaining X16 for address stores.
00:DB01   8  16   RTL
```

### 01:8791

ID $05 entry

```asm
; Source    M   X   Instruction       Interpretation
01:8791   8   8   LDX $01           ; +$01 is already a byte displacement.
01:8793   8   8   JSR ($8797,X)     ; Call through five bank-$01 words.
01:8796   8   8   RTL               ; The selected RTS returns here for an RTL to the bridge.
```

### 01:87A1

Initialize

```asm
; Source    M   X   Instruction       Interpretation
01:87A1   8   8   JSR $88CD         ; Common launcher sets +$01 to 2 and computes the muzzle origin.
01:87A4   8   8   STZ $37           ; Start phase at zero.
01:87A6   8   8   REP #$20
01:87A8  16   8   LDA #$0600
01:87AB  16   8   STA $38           ; Set horizontal bias to +$0600.
01:87AD  16   8   STZ $3A           ; Zero vertical bias.
01:87AF  16   8   LDA #$B5F2
01:87B2  16   8   STA $20           ; Set shape selector $B5F2.
01:87B4  16   8   SEP #$20
01:87B6   8   8   JSL $00D859       ; Run submission without testing its result here.
01:87BA   8   8   LDA #$08
01:87BC   8   8   STA $16           ; Group 8.
01:87BE   8   8   LDA #$05
01:87C0   8   8   JSL $08C690       ; Install script 5 and return without moving.
01:87C4   8   8   RTS
```

### 01:88CD

Common weapon placement

```asm
; Source    M   X   Instruction       Interpretation
01:88CD   8   8   LDA #$02
01:88CF   8   8   STA $01           ; Choose movement phase 2.
01:88D1   8   8   LDY #$04
01:88D3   8   8   LDA $0A
01:88D5   8   8   CMP #$01
01:88D7   8   8   BNE $01:88DB      ; ID 5 keeps 4, only ID 1 selects 6.
01:88D9   8   8   LDY #$06
01:88DB   8   8   STY $0000
01:88DE   8   8   LDX $1FAD
01:88E1   8   8   LDA $09E9         ; Read player attributes.
01:88E4   8   8   AND #$70
01:88E6   8   8   ORA $0000
01:88E9   8   8   STA $11           ; Keep bits $70 and OR in the selected low bits.
01:88EB   8   8   STZ $30           ; Clear interaction gate.
01:88ED   8   8   LDX $3C           ; Load cached pose offset directly.
01:88EF   8   8   LDA $B5F6,X       ; Read X magnitude.
01:88F2   8   8   STA $0000
01:88F5   8   8   STZ $0001         ; Zero-extend it.
01:88F8   8   8   STZ $0003
01:88FB   8   8   LDA $B5F7,X       ; Read the adjacent signed Y byte.
01:88FE   8   8   STA $0002
01:8901   8   8   BPL $01:8906
01:8903   8   8   DEC $0003         ; Negative uses high byte $FF.
01:8906   8   8   REP #$20
01:8908  16   8   LDA $0000
01:890B  16   8   BIT $10           ; Word BIT reads bit 6 of +$11 through V.
01:890D  16   8   BVS $01:8913
01:890F  16   8   EOR #$FFFF
01:8912  16   8   INC A             ; Negate X magnitude when clear.
01:8913  16   8   CLC
01:8914  16   8   ADC $09DD
01:8917  16   8   STA $05           ; Save player X plus signed offset.
01:8919  16   8   LDX $0A
01:891B  16   8   CPX #$01
01:891D  16   8   BEQ $01:8928      ; Only ID 1 skips Y. ID 5 writes both integer words.
01:891F  16   8   LDA $09E0
01:8922  16   8   CLC
01:8923  16   8   ADC $0002
01:8926  16   8   STA $08           ; Fractional bytes stay intact.
01:8928  16   8   SEP #$20          ; Restore byte A.
01:892A   8   8   RTS
```

### 01:87C5

Advance phase to the right

```asm
; Source    M   X   Instruction       Interpretation
01:87C5   8   8   BIT $11           ; Byte BIT reads facing through V.
01:87C7   8   8   BVC $01:87D7      ; Clear takes the decreasing path.
01:87C9   8   8   LDA $37           ; Add four modulo 32 on the reachable cycle.
01:87CB   8   8   INC A
01:87CC   8   8   INC A
01:87CD   8   8   INC A
01:87CE   8   8   INC A
01:87CF   8   8   CMP #$1D
01:87D1   8   8   BMI $01:87E1      ; BMI after comparing with $1D keeps values through $1C.
01:87D3   8   8   LDA #$00          ; Wrap to zero.
01:87D5   8   8   BRA $01:87E1
```

### 01:87D7

Phase sample and movement

```asm
; Source    M   X   Instruction       Interpretation
01:87D7   8   8   LDA $37           ; Subtract four for the opposite direction.
01:87D9   8   8   DEC A
01:87DA   8   8   DEC A
01:87DB   8   8   DEC A
01:87DC   8   8   DEC A
01:87DD   8   8   BPL $01:87E1
01:87DF   8   8   LDA #$1C          ; Wrap negative to $1C.
01:87E1   8   8   STA $37           ; Store before use. The first sample differs from phase zero.
01:87E3   8   8   ASL A
01:87E4   8   8   ASL A
01:87E5   8   8   TAX               ; X is phase times four.
01:87E6   8   8   REP #$20
01:87E8  16   8   LDA $F324,X       ; Read word X component under DB $06.
01:87EB  16   8   ASL A
01:87EC  16   8   ASL A
01:87ED  16   8   ASL A
01:87EE  16   8   STA $1A           ; Store eight times the component after three word shifts.
01:87F0  16   8   LDA $F326,X       ; Adjacent word is upward Y.
01:87F3  16   8   ASL A
01:87F4  16   8   ASL A
01:87F5  16   8   ASL A
01:87F6  16   8   STA $1C           ; Store its scaled value.
01:87F8  16   8   LDA $38
01:87FA  16   8   BIT $10           ; Word BIT uses +$11 bit 6 again.
01:87FC  16   8   BVS $01:8802
01:87FE  16   8   EOR #$FFFF        ; Negate only the X bias when facing is clear.
01:8801  16   8   INC A
01:8802  16   8   CLC
01:8803  16   8   ADC $1A
01:8805  16   8   STA $1A           ; Sum X in 16 bits.
01:8807  16   8   LDA $3A
01:8809  16   8   CLC
01:880A  16   8   ADC $1C
01:880C  16   8   STA $1C           ; Add Y bias without a facing transform.
01:880E  16   8   SEP #$20
01:8810   8   8   JSL $00D9AF       ; Integrate the current velocities.
01:8814   8   8   JSL $00D859       ; Submit after movement.
01:8818   8   8   LDA $0E
01:881A   8   8   BEQ $01:8841      ; Zero +$0E retires immediately without a script tick.
01:881C   8   8   JSL $08C673       ; Otherwise advance the script.
01:8820   8   8   RTS
```

### 01:8821

Reverse bias

```asm
; Source    M   X   Instruction       Interpretation
01:8821   8   8   REP #$20
01:8823  16   8   LDA $38
01:8825  16   8   EOR #$FFFF
01:8828  16   8   INC A
01:8829  16   8   STA $38           ; Negate horizontal drift in place.
01:882B  16   8   LDA #$0300
01:882E  16   8   STA $3A           ; Set upward drift to $0300.
01:8830  16   8   SEP #$20
01:8832   8   8   JSL $00D859       ; Submit without integrating or testing the marker.
01:8836   8   8   INC $30           ; Increment +$30 and fall through to state 6 code.
```

### 01:8838

Resume flight

```asm
; Source    M   X   Instruction       Interpretation
01:8838   8   8   LDA #$02
01:883A   8   8   STA $01           ; Return to movement phase 2.
01:883C   8   8   JSL $08C673       ; Advance the script. Direct entry at 6 skips the drift change, submission and gate increment.
01:8840   8   8   RTS
```

### 01:8841

Release weapon

```asm
; Source    M   X   Instruction       Interpretation
01:8841   8   8   INC $30           ; Both the out-of-window branch and state 8 increment +$30.
01:8843   8   8   DEC $0A0D         ; Decrement player byte $0A0D without clamping.
01:8846   8   8   JSL $00DB67       ; Clear slot through the extended release helper.
01:884A   8   8   RTS
```

### 00:DB67

Extended release

```asm
; Source    M   X   Instruction       Interpretation
00:DB67   8   8   REP #$20
00:DB69  16   8   STZ $00           ; Clear header, nested state and visibility word.
00:DB6B  16   8   STZ $02
00:DB6D  16   8   STZ $0E
00:DB6F  16   8   STZ $2C           ; Also clear +$2C, leaving fractions intact.
00:DB71  16   8   SEP #$20          ; Restore byte A.
00:DB73   8   8   RTL
```

### 00:D9AF

Velocity-only integration

```asm
; Source    M   X   Instruction       Interpretation
00:D9AF   8   8   PHP               ; Save status for an exact width return.
00:D9B0   8   8   REP #$21
00:D9B2  16   8   LDA $04
00:D9B4  16   8   ADC $1A           ; Add Q8 vx to the low position word.
00:D9B6  16   8   STA $04
00:D9B8  16   8   SEP #$20
00:D9BA   8   8   LDA #$00
00:D9BC   8   8   BIT $1B
00:D9BE   8   8   BPL $00:D9C1      ; Propagate sign with carry into high X.
00:D9C0   8   8   DEC A
00:D9C1   8   8   ADC $06
00:D9C3   8   8   STA $06
00:D9C5   8   8   REP #$20
00:D9C7  16   8   SEC
00:D9C8  16   8   LDA $07
00:D9CA  16   8   SBC $1C           ; Subtract upward vy.
00:D9CC  16   8   STA $07
00:D9CE  16   8   SEP #$20
00:D9D0   8   8   STZ $0000
00:D9D3   8   8   BIT $1D
00:D9D5   8   8   BPL $00:D9DA      ; Sign-extend vy for the high-byte subtraction.
00:D9D7   8   8   DEC $0000
00:D9DA   8   8   LDA $09
00:D9DC   8   8   SBC $0000
00:D9DF   8   8   STA $09
00:D9E1   8   8   PLP               ; Restore caller status.
```

### 00:D9E2

Velocity return

```asm
; Source    M   X   Instruction       Interpretation
00:D9E2   8   8   RTL               ; Return with M8/X8 for this caller.
```

### 00:D859

Screen bounds

```asm
; Source    M   X   Instruction       Interpretation
00:D859   8   8   REP #$20
00:D85B  16   8   SEC
00:D85C  16   8   LDA $05
00:D85E  16   8   SBC $1E5D
00:D861  16   8   CLC
00:D862  16   8   ADC #$0020
00:D865  16   8   CMP #$0140
00:D868  16   8   BCS $00:D879      ; Require unsigned X minus camera X plus 32 below 320.
00:D86A  16   8   SEC
00:D86B  16   8   LDA $08
00:D86D  16   8   SBC $1E60
00:D870  16   8   CLC
00:D871  16   8   ADC #$0010
00:D874  16   8   CMP #$0100
00:D877  16   8   BCC $00:D87E      ; Require unsigned Y minus camera Y plus 16 below 256.
00:D879  16   8   SEP #$20
00:D87B   8   8   STZ $0E           ; Outside clears +$0E, triggering movement retirement.
00:D87D   8   8   RTL
```

### 00:D87E

Accepted position

```asm
; Source    M   X   Instruction       Interpretation
00:D87E  16   8   SEP #$20
00:D880   8   8   LDA #$81
00:D882   8   8   STA $0E           ; Set +$0E to $81 before dispatch to a queue.
00:D884   8   8   SEP #$30          ; Force byte A and X.
00:D886   8   8   LDX $12
00:D888   8   8   BPL $00:D88C
00:D88A   8   8   LDX #$0A
00:D88C   8   8   JMP ($D88F,X)     ; Dispatch by local queue byte offset.
```

### 08:DA9B

Incoming weapon resolution in actor context

```asm
; Source    M   X   Instruction       Interpretation
08:DA9B   8  16   REP #$20
08:DA9D  16  16   STX $1F30         ; Save current weapon slot X.
08:DAA0  16  16   LDA $000A,X       ; Read ID byte as part of a word then mask.
08:DAA3  16  16   AND #$00FF
08:DAA6  16  16   STA $0000
08:DAA9  16  16   CMP #$0007
08:DAAC  16  16   BNE $08:DAB2      ; ID 5 bypasses ID 7 backlink.
08:DAAE  16  16   TDC
08:DAAF  16  16   STA $0038,X
08:DAB2  16  16   LDA $28           ; Actor +$28 selects damage row.
08:DAB4  16  16   AND #$00FF
08:DAB7  16  16   ASL A
08:DAB8  16  16   TAY
08:DAB9  16  16   LDA $F3A4,Y       ; Offset word from $F3A4 + twice row.
08:DABC  16  16   CLC
08:DABD  16  16   ADC $0000         ; Add weapon ID to row offset.
08:DAC0  16  16   TAY
08:DAC1  16  16   SEP #$20
08:DAC3   8  16   STZ $0005
08:DAC6   8  16   LDA $0000
08:DAC9   8  16   STA $1F2F         ; Cache ID in $1F2F.
08:DACC   8  16   LDA #$01
08:DACE   8  16   STA $0004
08:DAD1   8  16   LDA #$00
08:DAD3   8  16   XBA
08:DAD4   8  16   LDA $F3A4,Y       ; Read cell via $F3A4,Y.
08:DAD7   8  16   BPL $08:DAE7      ; Nonnegative goes to ordinary hit handling.
08:DAD9   8  16   STX $0000
08:DADC   8  16   AND #$7F          ; Negative masks off bit 7 to dispatch.
08:DADE   8  16   TAX
08:DADF   8  16   JSR ($DB79,X)     ; Invoke a special handler in bank $08.
08:DAE2   8  16   LDX $0000         ; Restore weapon X.
08:DAE5   8  16   BRA $08:DB38
```

### 08:DAE7

Surviving contact

```asm
; Source    M   X   Instruction       Interpretation
08:DAE7   8  16   BNE $08:DAEC
08:DAE9   8  16   STZ $0004         ; Zero cell also reaches the state write on a surviving target.
08:DAEC   8  16   LDA $1F2F
08:DAEF   8  16   CMP #$19
08:DAF1   8  16   BEQ $08:DAF7
08:DAF3   8  16   CMP #$1A
08:DAF5   8  16   BNE $08:DAFD      ; ID 5 bypasses the special command.
08:DAF7   8  16   LDA #$34
08:DAF9   8  16   JSL $00851E
08:DAFD   8  16   LDA $27
08:DAFF   8  16   AND #$7F
08:DB01   8  16   SEC
08:DB02   8  16   SBC $F3A4,Y       ; Subtract the cell from masked target HP.
08:DB05   8  16   BMI $08:DB28      ; Negative and zero take the lethal path.
08:DB07   8  16   BEQ $08:DB28
08:DB09   8  16   STA $27
08:DB0B   8  16   LDA #$20
08:DB0D   8  16   JSL $00851E
08:DB11   8  16   LDA #$08
08:DB13   8  16   STA $0001,X       ; Surviving actor selects weapon phase 8.
08:DB16   8  16   STZ $0002,X       ; Clear weapon substate bytes.
08:DB19   8  16   STZ $0003,X
08:DB1C   8  16   LDA $000A,X
08:DB1F   8  16   CMP #$0F
08:DB21   8  16   BEQ $08:DB34
08:DB23   8  16   INC $0030,X       ; ID 5 also increments its +$30 gate here.
08:DB26   8  16   BRA $08:DB34
```

### 08:DB28

Lethal contact state write

```asm
; Source    M   X   Instruction       Interpretation
08:DB28   8  16   STZ $27           ; Set target HP to zero.
08:DB2A   8  16   LDA #$FF
08:DB2C   8  16   STA $0004
08:DB2F   8  16   LDA #$06
08:DB31   8  16   STA $0001,X       ; Set weapon phase to 6, the resume-only subroutine.
```

### 08:B05F

First stock lookup

```asm
; Source    M   X   Instruction       Interpretation
08:B05F   8  16   LDA $8E
08:B061   8  16   AND #$FF
08:B063   8  16   TAY
08:B064   8  16   LDA $AFF4,Y       ; The first table maps levels 1 and 2 to IDs $01 and $03.
08:B067   8  16   STA $000A,X       ; Store into this pool, no $05 from these stock levels.
08:B06A   8  16   INC A
08:B06B   8  16   STA $1F1E
08:B06E   8  16   STZ $8E
08:B070   8  16   STZ $0018,X
08:B073   8  16   STZ $0012,X
08:B076   8  16   BRA $08:B098
```

### 08:B078

Second stock lookup and activation

```asm
; Source    M   X   Instruction       Interpretation
08:B078   8  16   LDA #$08
08:B07A   8  16   STA $0018,X
08:B07D   8  16   STZ $90
08:B07F   8  16   LDA #$04
08:B081   8  16   STA $0012,X
08:B084   8  16   LDA $8F
08:B086   8  16   AND #$FF
08:B088   8  16   TAY
08:B089   8  16   LDA $AFF7,Y       ; The second table maps levels 1 and 2 to $1D.
08:B08C   8  16   STA $000A,X       ; Write the slot ID.
08:B08F   8  16   INC A
08:B090   8  16   STA $1F1E
08:B093   8  16   STZ $8F
08:B095   8  16   JSR $BD51
08:B098   8  16   LDA #$06
08:B09A   8  16   JSL $008549
08:B09E   8  16   INC $0000,X       ; Activate.
08:B0A1   8  16   INC $35           ; Increment the same count used by ID 5 retirement.
08:B0A3   8  16   STZ $000B,X
08:B0A6   8  16   RTS
```

### 08:B837

Generic request admissibility

```asm
; Source    M   X   Instruction       Interpretation
08:B837   8  16   LDA $59
08:B839   8  16   BEQ $08:B856      ; Zero and one go to the generic selector.
08:B83B   8  16   CMP #$01
08:B83D   8  16   BEQ $08:B856
08:B83F   8  16   LDA $33
08:B841   8  16   BEQ $08:B856      ; A zero special selection also reaches it.
08:B843   8  16   CMP #$04
08:B845   8  16   BEQ $08:B856
08:B847   8  16   CMP #$0E
08:B849   8  16   BEQ $08:B856
08:B84B   8  16   LDA $35
08:B84D   8  16   BNE $08:B853      ; Other requests can be blocked by the current active count.
08:B84F   8  16   LDA $7D
08:B851   8  16   BEQ $08:B856
08:B853   8  16   LDA #$00          ; Return A zero on rejection.
08:B855   8  16   RTS
```

### 08:B856

Provisional weapon type

```asm
; Source    M   X   Instruction       Interpretation
08:B856   8  16   LDA $33
08:B858   8  16   CMP #$02
08:B85A   8  16   BNE $08:B862
08:B85C   8  16   LDA $AA
08:B85E   8  16   CMP #$03
08:B860   8  16   BCS $08:B853
08:B862   8  16   TXY               ; Save slot X in Y.
08:B863   8  16   LDA $59
08:B865   8  16   LSR A             ; Divide request by two.
08:B866   8  16   TAX
08:B867   8  16   LDA $AF22,X       ; Read the generic byte table under DB $06.
08:B86A   8  16   STA $000A,Y       ; Write provisional ID via Y.
08:B86D   8  16   BNE $08:B87C
08:B86F   8  16   LDA $55
08:B871   8  16   BEQ $08:B87C
08:B873   8  16   LDA $63
08:B875   8  16   BNE $08:B87C
08:B877   8  16   LDA #$06
08:B879   8  16   STA $000A,Y       ; Only an initial zero can become dash ID 6.
08:B87C   8  16   LDA #$00
08:B87E   8  16   STA $0012,Y
08:B881   8  16   LDA $33
08:B883   8  16   BNE $08:B888      ; Special selections take a second lookup.
08:B885   8  16   JMP $B926         ; For the buster, keep the generic selection.
```

### 08:B902

Special actor override

```asm
; Source    M   X   Instruction       Interpretation
08:B902  16  16   SEP #$20
08:B904   8  16   LDA $33           ; Read nonzero selected weapon.
08:B906   8  16   LSR A
08:B907   8  16   CLC
08:B908   8  16   ADC $0004         ; Add row displacement to selection divided by two.
08:B90B   8  16   TAX
08:B90C   8  16   LDA $AF61,X       ; Two eleven-byte rows do not select ID 5.
08:B90F   8  16   BMI $08:B92D      ; Negative skips the actor write.
08:B911   8  16   CMP #$20
08:B913   8  16   BNE $08:B923      ; Code $20 takes its own path.
08:B915   8  16   TSB $87
08:B917   8  16   INC $1F1D
08:B91A   8  16   INC $1F1D
08:B91D   8  16   INC $35
08:B91F   8  16   LDA #$00
08:B921   8  16   BRA $08:B92D
```

### 08:B923

Selected actor return

```asm
; Source    M   X   Instruction       Interpretation
08:B923   8  16   STA $000A,Y       ; Commit special ID.
08:B926   8  16   STZ $0012,X
08:B929   8  16   LDA $000A,Y       ; Read the slot ID back.
08:B92C   8  16   TYX               ; Recover X from Y.
08:B92D   8  16   SEP #$20
08:B92F   8  16   RTS
```

### 08:DB7D

Special cell $80

```asm
; Source    M   X   Instruction       Interpretation
08:DB7D   8  16   LDX $0000         ; Reload attacking slot.
08:DB80   8  16   LDA #$04
08:DB82   8  16   STA $0001,X       ; Choose weapon phase four.
08:DB85   8  16   STZ $0002,X       ; Clear +$02.
08:DB88   8  16   LDA $000A,X
08:DB8B   8  16   CMP #$04
08:DB8D   8  16   BEQ $08:DB96
08:DB8F   8  16   CMP #$0F
08:DB91   8  16   BEQ $08:DB96
08:DB93   8  16   INC $0030,X       ; For ID 5 increment +$30 here too. The later reversal increments again.
08:DB96   8  16   STZ $0004
08:DB99   8  16   INC $0005         ; Raise the secondary result.
08:DB9C   8  16   LDA #$2A
08:DB9E   8  16   JSL $00851E
08:DBA2   8  16   RTS
```

### 08:DBA3

Special cell $82

```asm
; Source    M   X   Instruction       Interpretation
08:DBA3   8  16   LDX $0000
08:DBA6   8  16   LDA #$08
08:DBA8   8  16   STA $0001,X       ; Select retirement without writing the substate or +$30 here.
08:DBAB   8  16   RTS
```

### 08:D79A

Actor tests weapon slots

```asm
; Source    M   X   Instruction       Interpretation
08:D79A   8   8   REP #$50
08:D79C   8  16   LDA $27
08:D79E   8  16   AND #$7F
08:D7A0   8  16   STA $27
08:D7A2   8  16   BEQ $08:D7D0      ; Ignore zero HP.
08:D7A4   8  16   LDA $30
08:D7A6   8  16   BNE $08:D7D0      ; Skip gated actors.
08:D7A8   8  16   LDA $0E
08:D7AA   8  16   BEQ $08:D7D0      ; Skip actors with zero visibility.
08:D7AC   8  16   LDX #$10D8        ; First weapon slot.
08:D7AF   8  16   SEP #$20
08:D7B1   8  16   LDA $0000,X
08:D7B4   8  16   BEQ $08:D7C4      ; Skip inactive weapons.
08:D7B6   8  16   LDA $0030,X
08:D7B9   8  16   BNE $08:D7C4      ; A nonzero +$30 prevents retesting.
08:D7BB   8  16   JSL $08D865       ; Check overlap.
08:D7BF   8  16   BCC $08:D7C4
08:D7C1   8  16   JMP $DA9B         ; On carry set transfer to contact resolver.
```

### 08:D7C4

Next slot or miss

```asm
; Source    M   X   Instruction       Interpretation
08:D7C4   8  16   REP #$21
08:D7C6  16  16   TXA
08:D7C7  16  16   ADC #$0040        ; Add 64.
08:D7CA  16  16   TAX
08:D7CB  16  16   CMP #$1318        ; Stop before $1318.
08:D7CE  16  16   BCC $08:D7AF
08:D7D0  16  16   SEP #$30          ; Restore byte widths.
08:D7D2   8   8   LDA #$00
08:D7D4   8   8   RTL
```

### 08:B711

First generic allocation

```asm
; Source    M   X   Instruction       Interpretation
08:B711   8   8   JSL $00DB02       ; Request a weapon slot and receive X16.
```

### 08:B715

First admission

```asm
; Source    M   X   Instruction       Interpretation
08:B715   8  16   BNE $08:B795      ; A full pool skips setup.
08:B717   8  16   JSR $B837         ; Resolve weapon ID.
08:B71A   8  16   BEQ $08:B795      ; Reject if zero result.
08:B71C   8  16   INC A
08:B71D   8  16   STA $1F1E         ; Record actor plus one.
```

### 08:B7C4

Second generic allocation

```asm
; Source    M   X   Instruction       Interpretation
08:B7C4   8   8   JSL $00DB02       ; Request the same nine-slot pool.
```

### 08:B7C8

Second admission

```asm
; Source    M   X   Instruction       Interpretation
08:B7C8   8  16   BNE $08:B832      ; Skip setup on allocation failure.
08:B7CA   8  16   JSR $B837         ; Use the same selector.
08:B7CD   8  16   BEQ $08:B832
08:B7CF   8  16   INC A
08:B7D0   8  16   STA $1F1E         ; Record actor plus one.
```

### 08:B735

First accepted shot

```asm
; Source    M   X   Instruction       Interpretation
08:B735   8  16   INC $35           ; Increment weapon count.
08:B737   8  16   INC $0000,X       ; Activate the reserved slot.
```

### 08:B775

First pose path

```asm
; Source    M   X   Instruction       Interpretation
08:B775   8  16   LDA $0F
08:B777   8  16   AND #$0F          ; Mask script flags before selecting script.
08:B779   8  16   CLC
08:B77A   8  16   ADC $0000
08:B77D   8  16   JSR $C65A
08:B780   8  16   PLX
08:B781   8  16   LDA $0F           ; Read them again after the call.
08:B783   8  16   AND #$0F
08:B785   8  16   CLC
08:B786   8  16   ADC $0000
08:B789   8  16   ASL A
08:B78A   8  16   STA $003C,X       ; Double the sum and store in +$3C.
08:B78D   8  16   STA $1F44         ; Keep a global copy.
08:B790   8  16   LDA $0001
08:B793   8  16   STA $13
```

### 08:B7E8

Second accepted shot

```asm
; Source    M   X   Instruction       Interpretation
08:B7E8   8  16   INC $35           ; Increment count.
08:B7EA   8  16   INC $0000,X       ; Activate slot.
```

### 08:B822

Second pose path

```asm
; Source    M   X   Instruction       Interpretation
08:B822   8  16   LDA $0000
08:B825   8  16   ASL A             ; Double the saved base pose.
08:B826   8  16   STA $003C,X       ; Cache the offset used by the muzzle helper.
08:B829   8  16   STA $1F44
08:B82C   8  16   LDA $0000
08:B82F   8  16   JSR $C65A
```

### 08:B795

Clear first request

```asm
; Source    M   X   Instruction       Interpretation
08:B795   8  16   SEP #$10          ; Restore byte X after a failed allocation or ordinary completion.
08:B797   8   8   STZ $59           ; Clear request.
08:B799   8   8   RTS
```

### 08:B832

Clear second request

```asm
; Source    M   X   Instruction       Interpretation
08:B832   8  16   SEP #$10          ; Restore byte X.
08:B834   8   8   STZ $59           ; Clear request.
08:B836   8   8   RTS
```

### 08:B03E

Explicit queued shot

```asm
; Source    M   X   Instruction       Interpretation
08:B03E   8   8   LDA #$08
08:B040   8   8   STA $59           ; Request $08 yields provisional ID $03 through $08:B867.
```

### 08:B051

Explicit queued shot

```asm
; Source    M   X   Instruction       Interpretation
08:B051   8   8   LDA #$06
08:B053   8   8   STA $59           ; Request $06 yields provisional ID $1D through $08:B867.
```

### 08:BC70

Explicit queued shot

```asm
; Source    M   X   Instruction       Interpretation
08:BC70   8   8   LDA #$02
08:BC72   8   8   STA $59           ; Request $02 yields provisional ID $01 through $08:B867.
```

### 08:BCA2

Explicit queued shot

```asm
; Source    M   X   Instruction       Interpretation
08:BCA2   8   8   LDA #$08
08:BCA4   8   8   STA $59           ; Request $08 yields provisional ID $03 through $08:B867.
```

### 08:BCE4

Explicit queued shot

```asm
; Source    M   X   Instruction       Interpretation
08:BCE4   8   8   LDA #$02
08:BCE6   8   8   STA $59           ; Request $02 yields provisional ID $01 through $08:B867.
```

### 08:BD28

Explicit queued shot

```asm
; Source    M   X   Instruction       Interpretation
08:BD28   8   8   LDA #$08
08:BD2A   8   8   STA $59           ; Request $08 yields provisional ID $03 through $08:B867.
```

### 08:BD6C

Explicit queued shot

```asm
; Source    M   X   Instruction       Interpretation
08:BD6C   8   8   LDA #$04
08:BD6E   8   8   STA $59           ; Request $04 yields provisional ID $03 through $08:B867.
```

### 08:BDFF

Explicit queued shot

```asm
; Source    M   X   Instruction       Interpretation
08:BDFF   8   8   LDA #$06
08:BE01   8   8   STA $59           ; Request $06 yields provisional ID $1D through $08:B867.
```

### 00:9193

Absolute request writer

```asm
; Source    M   X   Instruction       Interpretation
00:9193   8   8   LDA #$08
00:9195   8   8   STA $0A31         ; The observed direct absolute write to $0A31 also supplies 8.
00:9198   8   8   RTS
```

### 03:8A9C

Separate indirect producer

```asm
; Source    M   X   Instruction       Interpretation
03:8A9C   8   8   STA $0000         ; Save caller-provided ID.
03:8A9F   8   8   JSL $00DB02       ; Call weapon allocator with its usual wide X return.
```

### 03:8AA3

Indirect allocation result

```asm
; Source    M   X   Instruction       Interpretation
03:8AA3   8  16   BNE $03:8AAE      ; Skip activation on failure.
03:8AA5   8  16   INC $0000,X
03:8AA8   8  16   LDA $0000
03:8AAB   8  16   STA $000A,X       ; Write saved ID to slot.
03:8AAE   8  16   SEP #$10          ; Return to byte X.
03:8AB0   8   8   RTS
```

### 03:8265

Check indirect caller

```asm
; Source    M   X   Instruction       Interpretation
03:8265   8   8   LDA #$19          ; This caller supplies $19, not $05.
03:8267   8   8   JSR $8A9C
```

### 03:8366

Check indirect caller

```asm
; Source    M   X   Instruction       Interpretation
03:8366   8   8   LDA #$19          ; This caller supplies $19, not $05.
03:8368   8   8   JSR $8A9C
```

### 03:8484

Check indirect caller

```asm
; Source    M   X   Instruction       Interpretation
03:8484   8   8   LDA #$19          ; This caller supplies $19, not $05.
03:8486   8   8   JSR $8A9C
```

### 03:8622

Check indirect caller

```asm
; Source    M   X   Instruction       Interpretation
03:8622   8   8   LDA #$19          ; This caller supplies $19, not $05.
03:8624   8   8   JSR $8A9C
```

### 80:F972

Bank $80 trampoline

```asm
; Source    M   X   Instruction       Interpretation
80:F972   8   8   JSL $018791       ; Long call into bank $01.
80:F976   8   8   RTS               ; Return to the pool caller.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `docs/parity/native-dispatch/x2.md`
- `docs/parity/native-code/x2/x2-weapon-slots.md`
- `docs/parity/native-code/x2/x2-service-01892b.md`
- `docs/parity/native-code/x2/x2-service-00d98d.md`
- `XSharp.Gameplay.X2/NativeBuster.cs`
- `XSharp.Gameplay.X2/PlayerWeaponController.cs`
- `XSharp.Tests/X2BusterControlTests.cs`
- `docs/parity/native-code/x2/x2-buster-storage.md`
- `docs/parity/native-code/x2/x2-boss-damage.md`
- `MegaEDXCore/Research/mmx2-usa-runtime.json`

## Open questions

- No normal activation of ID $05 was established. Reviewed generic requests, both stock tables and the two special rows do not select it. $06:AF29 contains $05 at displacement seven from $AF22, but no reviewed request writer supplied that index. Its presence alone does not prove a supported shot.
- PlayerWeaponController constructs ordinary NativeBuster with IDs 0, 1, 3 or 6. NativeBuster.BusterKind does not map ID 5. This is a static coverage boundary without a demonstrated runtime discrepancy. HunterBaseStudio mmx2-usa-runtime.json supplies player state context, not proof of this slot being live.
- Damage cases describe a slot with ID 5 if admitted. The $82 handler is decoded for comparison. No specific row is claimed to give $82 for column 5. No live trace, lifetime guarantee, reachable owner, or rendering equivalence is inferred.
- The four literal LDA #$05 then STA $000A,X candidates at $01:AEBD, $07:A9DB, $08:E088 and $2A:C4B9 use $00:DA97, $00:DB1C, $00:DA7D and $00:DAB1 respectively, not the weapon allocator. The four direct callers checked for $03:8A9C pass $19. These are bounded cross-reference checks, not a proof of dead code.
