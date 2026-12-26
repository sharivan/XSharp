# X2 — Stage 07 scene scroll bands and duplicate admission

X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. The $F653 scene table maps selector $2F to $03:F412. Stage $07 has two matching type 1 placements, index 96 at (6112,384) and 98 at (6112,816), both parameter and match zero, flags 0 and 4. The seven-byte ROM records at $29:EFBB and $29:EFC9 agree with the package. Index 97 at $29:EFC2 is a separate type 2 selector $0F sharing the first coordinate. The scene controller ignores position and parameter in these handlers. It rejects another occupied same-id record, initializes a seven-byte control descriptor, then alternates two WRAM lists of twelve count/scroll pairs. The unique active path at $03:F41D sets the enable byte every update. The shared initializer and builder alone do not identify the separate $03:F326 controller's update policy. ROM bank $80 is the $00 mirror. Local dispatch words stay in the executing program bank. The table builder switches DBR explicitly.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Scene direct page | +$00 | 1 | Any nonzero status runs in the ordinary pass. The restricted pass calls the handler only for negative status bytes. | `80:D010`, `80:D035`, `80:D039` |
| Scene direct page | +$0A | 1 | Pool-local byte selector, doubled for a program-bank word lookup in both scans. | `80:D018`, `80:D03F` |
| Scene direct page | +$01 | 1 | Even phase offset. Accepted initialization writes two. No transition to four occurs in this active routine. | `03:F412`, `03:F33E`, `00:DB5E` |
| Scene direct page | +$10 | 1 | Bit zero selects the WRAM buffer, initially clear. The builder reads a word, but only its original low bit matters. | `03:F340`, `03:F3AD`, `03:F42C`, `03:F430` |
| Scene direct page | +$14 | 2 | Indirect destination address. The caller writes $D200 for clear parity or $D000 for set parity. The builder selects bank $7F. | `03:F3B5`, `03:F3D2`, `03:F3DA`, `03:F3F4`, `03:F3FC`, `03:F40C` |
| Scene direct page | +$1C | 2 | Unsigned running camera value. Logical right shifts round down. Reset between the two runs. | `03:F3C6`, `03:F3D8`, `03:F3E7`, `03:F3FA` |
| Low WRAM | $1E5D | 2 | Integer camera X in pixels, independently read at the start of each run. | `03:F3C1`, `03:F3E3` |
| Low WRAM | $08DF | 7 | Descriptor initially copied from $06:EB17. Byte zero is initially clear and becomes one on active updates. Bytes 1 and 2 are $02 and $0F. Bytes 3 and 4 hold the chosen base, byte 5 is $7F, and byte 6 is zero. | `03:F348`, `03:F34E`, `03:F3B7`, `03:F429` |
| ROM bank $06 | $EB1E | 12 | Twelve count bytes in final buffer order, decimal 20, 12, 8, 8, 8, 8, 24, 8, 8, 16, 24 and 1. The first loop consumes seven bytes, the reverse loop consumes five. | `03:F3CB`, `03:F3ED` |
| WRAM bank $7F | $D000 or $D200 | 38 | Twelve count-byte and little-endian scroll-word triples followed by a zero word. Divisors in memory order are 4, 8, 16, 32, 64, 128, 256, 32, 16, 8, 4 and 2. | `03:F3B5`, `03:F3D2`, `03:F3DA`, `03:F3F4`, `03:F3FC`, `03:F40C` |
| Low WRAM scratch | $002C | 2 | Temporary self address used to exclude this scene slot from Y's byte count. | `08:DED1`, `08:DED4` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F6B1` | `C2 F7` | `80` | `80:F7C2` | `80:D01C` | Scene selector $2F indexes $80:F653 + $5E. The restricted call at $80:D043 uses the identical pointer. |
| `80:F7C3` | `12 F4 03` | encoded | `03:F412` | `80:F7C2` | Three-byte operand of the scene $2F veneer. |
| `03:F417` | `31 F3` | `03` | `03:F331` | `03:F414` | Phase zero uses the shared duplicate check and initializer. |
| `03:F419` | `1D F4` | `03` | `03:F41D` | `03:F414` | Phase two uses the selector-specific active update. |
| `03:F41B` | `A6 F3` | `03` | `03:F3A6` | `03:F414` | Phase four retires the slot. |
| `03:F332` | `B4 DE 08` | encoded | `08:DEB4` | `03:F331` | Shared scene-list search in the same forty-record pool. |
| `03:F339` | `5C DB 00` | encoded | `00:DB5C` | `03:F338` | Immediate header clear on duplicate admission. |
| `03:F420` | `AA F3` | `03` | `03:F3AA` | `03:F41F` | Local selection helper in bank $03. |
| `03:F423` | `BB F3` | `03` | `03:F3BB` | `03:F422` | Local list generator in bank $03. |
| `03:F3A7` | `5C DB 00` | encoded | `00:DB5C` | `03:F3A6` | Common release tail for phase four. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D008

Ordinary scene scan, forty records.

```asm
; Source    M   X   Instruction       Interpretation
80:D008   8   8   REP #$20
80:D00A  16   8   LDA #$1818        ; Begin at $1818.
80:D00D  16   8   TCD               ; Install the current record as D.
80:D00E  16   8   SEP #$30          ; Force byte A and indices.
80:D010   8   8   LDA $00
80:D012   8   8   BEQ $80:D01F      ; Skip status zero.
80:D014   8   8   LDA #$80
80:D016   8   8   TRB $0E           ; Clear bit 7 of the current display marker.
80:D018   8   8   LDA $0A
80:D01A   8   8   ASL A             ; Double the local scene selector.
80:D01B   8   8   TAX
80:D01C   8   8   JSR ($F653,X)     ; JSR through the word at $F653 + 2*selector in the program bank.
80:D01F   8   8   REP #$21
80:D021  16   8   TDC
80:D022  16   8   ADC #$0020        ; The slot stride is $20 bytes.
80:D025  16   8   CMP #$1D18
80:D028  16   8   BCC $80:D00D      ; Continue below the exclusive $1D18 boundary.
80:D02A  16   8   SEP #$30
80:D02C   8   8   RTS
```

### 80:D02D

Restricted scene scan with a status-bit gate.

```asm
; Source    M   X   Instruction       Interpretation
80:D02D   8   8   REP #$20
80:D02F  16   8   LDA #$1818
80:D032  16   8   TCD               ; Set D from the slot address.
80:D033  16   8   SEP #$30          ; Byte A and indices before checking eligibility.
80:D035   8   8   LDA $00
80:D037   8   8   BEQ $80:D050      ; Skip a free record.
80:D039   8   8   BPL $80:D048      ; Positive status bypasses the type handler.
80:D03B   8   8   LDA #$80
80:D03D   8   8   TRB $0E           ; Clear the old marker's sign bit for a negative status.
80:D03F   8   8   LDA $0A
80:D041   8   8   ASL A             ; Double the scene selector.
80:D042   8   8   TAX
80:D043   8   8   JSR ($F653,X)     ; The same word table is used here.
80:D046   8   8   BRA $80:D050      ; Advance directly to the loop tail.
```

### 80:D048

Presentation-only branch and common iteration tail.

```asm
; Source    M   X   Instruction       Interpretation
80:D048   8   8   LDA $0E
80:D04A   8   8   BPL $80:D050      ; Skip the display service unless the old marker has bit 7 set.
80:D04C   8   8   JSL $00D859       ; Submit through the narrow camera gate without executing scene logic.
80:D050   8   8   REP #$21
80:D052  16   8   TDC
80:D053  16   8   ADC #$0020        ; Step to the next record.
80:D056  16   8   CMP #$1D18
80:D059  16   8   BCC $80:D032      ; Repeat within the same forty-slot pool.
80:D05B  16   8   SEP #$30          ; Restore byte widths.
80:D05D   8   8   RTS
```

### 80:F7C2

Scene $2F bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F7C2   8   8   JSL $03F412       ; Call the bank-$03 controller with D at this scene slot.
80:F7C6   8   8   RTS               ; Return to the calling scene loop after RTL.
```

### 03:F412

Select this controller's phase.

```asm
; Source    M   X   Instruction       Interpretation
03:F412   8   8   LDX $01           ; Read the even phase offset as a byte.
03:F414   8   8   JMP ($F417,X)     ; Three bank-$03 words select entry, active list generation or retirement. No local index scaling.
```

### 03:F331

Admit an instance only when no other matching scene header was found.

```asm
; Source    M   X   Instruction       Interpretation
03:F331   8   8   JSL $08DEB4       ; The scan returns byte A and indices with Y equal to twice the number of other matches.
03:F335   8   8   TYA               ; Copy Y to A to test that count.
03:F336   8   8   BEQ $03:F33C      ; Zero reaches initialization.
03:F338   8   8   JML $00DB5C       ; Otherwise clear this record with no descriptor initialization.
```

### 08:DEB4

Scan the scene pool, comparing the id alone and excluding the caller from the count.

```asm
; Source    M   X   Instruction       Interpretation
08:DEB4   8   8   REP #$30          ; Widen A and both indices.
08:DEB6  16  16   LDY #$0000        ; Y is a byte cursor into a word list.
08:DEB9  16  16   LDX #$1818        ; X starts at the scene pool base.
08:DEBC  16  16   LDA $0000,X       ; Read the full status/state word.
08:DEBF  16  16   BEQ $08:DEDB      ; Skip only a zero word.
08:DEC1  16  16   SEP #$20          ; Narrow A for the two id bytes.
08:DEC3   8  16   LDA $000A,X
08:DEC6   8  16   CMP $0A           ; Compare candidate +$0A with caller +$0A. No position, parameter or event-row test.
08:DEC8   8  16   REP #$20
08:DECA  16  16   BNE $08:DEDB      ; Unequal id skips the candidate.
08:DECC  16  16   TXA
08:DECD  16  16   STA $0000,Y       ; Write the slot base to low-memory scratch before testing identity.
08:DED0  16  16   TDC
08:DED1  16  16   STA $002C         ; Store the caller's D for comparison.
08:DED4  16  16   CPX $002C
08:DED7  16  16   BEQ $08:DEDB      ; Self does not advance the count, so its transient word can be overwritten.
08:DED9  16  16   INY               ; Each other match consumes two bytes.
08:DEDA  16  16   INY
08:DEDB  16  16   TXA
08:DEDC  16  16   CLC
08:DEDD  16  16   ADC #$0020        ; Move forward $20 bytes.
08:DEE0  16  16   TAX
08:DEE1  16  16   CMP #$1D18
08:DEE4  16  16   BCC $08:DEBC      ; Repeat below $1D18. At most 39 other records can match.
08:DEE6  16  16   SEP #$30          ; Return with byte A and indices.
08:DEE8   8   8   RTL
```

### 03:F33C

Initialize state and seed both WRAM buffers without running the active loop yet.

```asm
; Source    M   X   Instruction       Interpretation
03:F33C   8   8   LDA #$02
03:F33E   8   8   STA $01           ; Set phase two.
03:F340   8   8   STZ $10           ; Zero the local buffer bit.
03:F342   8   8   REP #$30          ; Use word registers for the block move.
03:F344  16  16   PHB               ; Save DBR.
03:F345  16  16   LDX #$EB17        ; Source begins at $06:EB17.
03:F348  16  16   LDY #$08DF        ; Destination begins at $00:08DF.
03:F34B  16  16   LDA #$0006        ; MVN transfers A+1, hence seven bytes.
03:F34E  16  16   MVN $06,$00       ; Encoded banks are destination $00 then source $06.
03:F351  16  16   PLB               ; Restore the incoming DBR.
03:F352  16  16   LDA #$0000
03:F355  16  16   STA $7FD001       ; The four word stores clear offsets one through four of both buffers.
03:F359  16  16   STA $7FD201
03:F35D  16  16   STA $7FD003
03:F361  16  16   STA $7FD203
03:F365  16  16   SEP #$30          ; Return to byte widths.
03:F367   8   8   LDA #$01
03:F369   8   8   STA $7FD000       ; Initialize the first count at $7F:D000 to one.
03:F36D   8   8   STA $7FD200       ; Initialize $7F:D200 identically. Return before the first full list.
03:F371   8   8   RTL
```

### 03:F41D

Alternate the list and enable the controller on every active update.

```asm
; Source    M   X   Instruction       Interpretation
03:F41D   8   8   REP #$30          ; Widen A and indices before the two local calls.
03:F41F  16  16   JSR $F3AA         ; Choose and publish the base word before populating the list.
03:F422  16  16   JSR $F3BB         ; Build twelve entries and a terminator. Returns word A and indices with DBR $06.
03:F425  16  16   SEP #$30          ; Restore byte A and indices.
03:F427   8   8   LDA #$01
03:F429   8   8   STA $08DF         ; Set $08DF to one unconditionally on this controller's active path.
03:F42C   8   8   LDA $10
03:F42E   8   8   EOR #$01          ; Toggle only bit zero after the list is complete.
03:F430   8   8   STA $10           ; Keep the resulting value for next time.
03:F432   8   8   RTL
```

### 03:F3AA

Publish the odd or even buffer address.

```asm
; Source    M   X   Instruction       Interpretation
03:F3AA  16  16   LDX #$D000        ; Prepare the odd-phase base $D000.
03:F3AD  16  16   LDA $10
03:F3AF  16  16   LSR A             ; Move local bit zero into carry.
03:F3B0  16  16   BCS $03:F3B5      ; Set bit keeps $D000.
03:F3B2  16  16   LDX #$D200        ; Clear bit selects $D200, including the first active update.
03:F3B5  16  16   STX $14           ; Keep the two-byte pointer at +$14.
03:F3B7  16  16   STX $08E2         ; Publish the same word inside the descriptor at $08E2.
03:F3BA  16  16   RTS
```

### 03:F3BB

Construct two runs of three-byte records from unsigned camera X.

```asm
; Source    M   X   Instruction       Interpretation
03:F3BB  16  16   PEA $067F         ; PEA pushes $06 then $7F. Two PLB instructions consume those bytes in reverse order.
03:F3BE  16  16   PLB               ; Use DBR $7F for indirect writes via the local +$14 pointer.
03:F3BF  16  16   SEP #$10          ; Narrow X and Y only. A remains a word.
03:F3C1  16   8   LDA $001E5D       ; Long addressing reads the low WRAM camera word despite the bank switch.
03:F3C5  16   8   LSR A             ; Predivide by two before the first loop.
03:F3C6  16   8   STA $1C
03:F3C8  16   8   LDY #$00
03:F3CA  16   8   TYX               ; Start both cursors at zero.
03:F3CB  16   8   LDA $06EB1E,X     ; Read a word from $06:EB1E + X, then retain only the count byte.
03:F3CF  16   8   AND #$00FF
03:F3D2  16   8   STA ($14),Y       ; Store the masked count as a word. The next store replaces its high byte.
03:F3D4  16   8   INY
03:F3D5  16   8   LDA $1C
03:F3D7  16   8   LSR A             ; Shift once per band. The first band uses X divided by four, the seventh by 256.
03:F3D8  16   8   STA $1C
03:F3DA  16   8   STA ($14),Y       ; Store the shifted scroll word one byte after the count.
03:F3DC  16   8   INY
03:F3DD  16   8   INY
03:F3DE  16   8   INX
03:F3DF  16   8   CPX #$07
03:F3E1  16   8   BNE $03:F3CB      ; Seven forward records fill offsets 0 through 20.
03:F3E3  16   8   LDA $001E5D       ; Restart from the unshifted camera X.
03:F3E7  16   8   STA $1C
03:F3E9  16   8   LDX #$04          ; Begin the second count run at index four.
03:F3EB  16   8   LDY #$21          ; Destination offset $21 is the final record's count.
03:F3ED  16   8   LDA $06EB25,X     ; Read $06:EB25 + X in reverse index order.
03:F3F1  16   8   AND #$00FF
03:F3F4  16   8   STA ($14),Y       ; Write the count, with the next word again replacing the high byte.
03:F3F6  16   8   INY
03:F3F7  16   8   LDA $1C
03:F3F9  16   8   LSR A             ; Generate divisors 2, 4, 8, 16 and 32 while traversing backward.
03:F3FA  16   8   STA $1C
03:F3FC  16   8   STA ($14),Y       ; Store the corresponding scroll word.
03:F3FE  16   8   SEC
03:F3FF  16   8   TYA
03:F400  16   8   SBC #$0004        ; Y already points one byte past the count. Subtract four to step back three bytes overall.
03:F403  16   8   TAY
03:F404  16   8   DEX
03:F405  16   8   BPL $03:F3ED      ; Stop after processing X zero.
03:F407  16   8   LDA #$0000
03:F40A  16   8   LDY #$24
03:F40C  16   8   STA ($14),Y       ; Write a zero word at offset $24 immediately after twelve triples.
03:F40E  16   8   REP #$10          ; Restore word-sized indices.
03:F410  16  16   PLB               ; Pop the saved literal $06 into DBR, rather than an arbitrary previous bank.
03:F411  16  16   RTS
```

### 03:F3A6

Phase four exits through the shared slot clearer.

```asm
; Source    M   X   Instruction       Interpretation
03:F3A6   8   8   JML $00DB5C       ; No separate descriptor disable is issued along this branch.
```

### 00:DB5C

Retire the caller's scene record.

```asm
; Source    M   X   Instruction       Interpretation
00:DB5C   8   8   REP #$20          ; Clear three pairs of bytes with 16-bit A.
00:DB5E  16   8   STZ $00           ; Zero status and phase together.
00:DB60  16   8   STZ $02           ; Zero +$02 and +$03.
00:DB62  16   8   STZ $0E           ; Clear display marker and the adjacent byte.
00:DB64  16   8   SEP #$20          ; Return with byte A. These callers also have byte indices.
00:DB66   8   8   RTL
```

## Sources

- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `XSharp.LevelSandbox/Assets/Levels/X2/07.xlevel`
- `docs/levels/x2-open-event-audit.md`
- `tools/parity/test_x2_open_event_audit.py`
- `docs/parity/native-code/x2/x2-proximity.md`
- `docs/parity/native-code/x2/x2-boot-scheduler.md`

## Open questions

- The two placements do not prove simultaneous residency. Which entry survives depends on allocation and update order. No live trace identified the winning record.
- The data layout is consistent with a direct HDMA scroll table. This analysis covers CPU writes and list contents, not transfer arbitration, on-screen appearance, or an enabled engine implementation. The reviewed retirement branch contains no explicit store clearing $08DF. Later descriptor ownership is unresolved.
