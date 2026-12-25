# X2 — X2 floor sampling, twelve ramp profiles and material-driven horizontal motion

Static review of the supplied X2 revision 637079014421563283CDED6AEAA0604597B2E33C. The actor collision entry saves P and D, forces 16-bit registers and uses D=0 with X holding the actor base. The floor path then uses 8-bit A and 16-bit indexes. Its center probe can look 0, 4 or 6 pixels below the nominal foot. Only the center accepts low-six-bit materials $01..$0C. With u=(sampleX & 15)+1 and v=(sampleY & 15)+1, a slope accepts v > h(u). For ordinary nonwrapping coordinates it writes integer actor Y = aligned sample tile top + h - 1 - signed nominal foot offset. The one-based coordinate and twelve h values agree with the existing SnesSlopeSurface height formulas. Additional effects depend on raw material bits 7 and 6. In particular bit 6 adds a signed 24-bit fixed-point X displacement, then repeats the lateral probe before publishing floor contact. These effects and the exact probe order merit separate adapter tests beyond the existing Spin Wheel ramp traversal cases.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor record | +$04 | 3 | Horizontal position, fractional byte at +$04 followed by the integer word at +$05. Flagged slope drift adds to this coordinate with carry into the high byte. | `08:D2D8`, `08:D2E0`, `08:D33F`, `08:D347`, `08:D3B2`, `08:D3BA`, `08:D41D`, `08:D425` |
| Actor record | +$08 | 2 | Integer vertical position in pixels. The ramp stores target these two bytes, leaving the preceding fraction at +$07 untouched. | `08:D2AC`, `08:D313`, `08:D386`, `08:D3F1` |
| Actor record | +$11 | 1 | Bit 6 mirrors descriptor center X before applying the left or right radius. | `08:CE09`, `08:CE22`, `08:CE39` |
| Actor record | +$1C | 2 | Vertical speed word consulted for an unchanged integer Y. Negative values choose floor sampling. | `08:CD85`, `08:CD89`, `08:CD8B` |
| Actor record | +$20 | 2 | Terrain descriptor address loaded into Y for data-bank-relative reads. Zero disables the entire collision pass. | `08:CD62`, `08:CDFB`, `08:CE1D`, `08:CE34` |
| Actor record | +$22 | 2 | Saved integer X used by the lateral recheck. | `08:CE51` |
| Actor record | +$24 | 2 | Saved integer Y used to choose the vertical pass. | `08:CD8F` |
| Actor record | +$29 | 1 | Signed horizontal offset for the active probe, in pixels. | `08:CE10`, `08:CE2D`, `08:CE44`, `08:CB78` |
| Actor record | +$2A | 1 | Signed vertical offset in pixels. Temporarily includes lookahead during the map read. | `08:CE04`, `08:D158`, `08:D16E`, `08:CB8B` |
| Actor record | +$2B | 1 | Result flags. Low two bits indicate sides and bit 2 indicates accepted floor contact. | `08:CD73`, `08:D176`, `08:D199`, `07:867A`, `02:C0B2` |
| Actor record | +$2E | 1 | Material of the latest floor sample, including the two attribute bits. Written even when the ramp subsequently rejects a corner. | `08:D15D` |
| Actor record | +$2F | 1 | Nonzero suppresses lookahead. The reviewed flat response clears this byte on success. | `07:859E`, `07:8672`, `08:CDEF`, `08:D265` |
| Actor record | +$A7 | 2 | Additional signed actor quantity accessed only in the gated paths shown. Direction determines the $0400 or $FC00 adjustment. Its downstream units remain open. | `08:D2C8`, `08:D32F`, `08:D3A2`, `08:D40D` |
| Terrain descriptor addressed by actor +$20 | +$05 | 1 | Horizontal center offset in pixels before mirroring. | `08:CE06`, `08:CE1F`, `08:CE36` |
| Terrain descriptor addressed by actor +$20 | +$06 | 1 | Vertical center offset in pixels. | `08:CDFD`, `08:CE75` |
| Terrain descriptor addressed by actor +$20 | +$07 | 1 | Horizontal radius for the outer probes. | `08:CE2A`, `08:CE41` |
| Terrain descriptor addressed by actor +$20 | +$08 | 1 | Vertical radius added at the foot. Weather Seed uses 9 and Spin Wheel uses 8. | `08:CE01`, `08:CE85`, `08:CE99` |
| Terrain descriptor addressed by actor +$20 | +$09 | 1 | Inset from top and bottom for the lateral pass. | `08:CE89`, `08:CE9D` |
| Scratch direct page D=0 | +$00 | 2 | Reused scratch. Initially sample X, then the zero-extended height or subtracted term for the active ramp. | `08:CB81`, `08:CB87`, `08:D178`, `08:D274`, `08:D2F4`, `08:D36E`, `08:D3E1` |
| Scratch direct page D=0 | +$02 | 2 | Initially sample Y, later the sign-extended nominal Y offset for correction. | `08:CB94`, `08:CB9E`, `08:D17E`, `08:D182`, `08:D2AA` |
| Scratch direct page D=0 | +$06 | 2 | Reused first for the within-scene byte offset, then for a quarter-ramp base. | `08:CC5C`, `08:D362`, `08:D3D2` |
| Scratch direct page D=0 | +$08 | 1 | Bit 7 permits ramps only at center. Low seven bits hold 0, 4 or 6 pixels of extra sample depth. | `08:CDF9`, `08:CE1B`, `08:D153`, `08:D26A`, `08:D366` |
| Scratch direct page D=0 | +$0A | 2 | Y coordinate of the sampled tile top, aligned down to 16 pixels. | `08:CB98`, `08:CBA0`, `08:D2A1`, `08:D30D`, `08:D37D`, `08:D3EB` |
| Scratch direct page D=0 | +$0C | 1 | Horizontal coordinate inside a 16-pixel tile, one-based. | `08:CBA7`, `08:D271`, `08:D36A` |
| Scratch direct page D=0 | +$0E | 1 | Vertical coordinate inside the sampled tile, one-based. A match requires v strictly greater than h. | `08:CBAE`, `08:D27B`, `08:D2F6`, `08:D375`, `08:D3E3` |
| Scratch direct page D=0 | +$10 | 4 | Temporary long pointer at $10..$12 for scene and material reads. Reused as two saved actor coordinate words after sampling. | `08:CC3F`, `08:CC44`, `08:CBBD`, `08:CBC2`, `08:D186`, `08:D18A`, `08:CEAC`, `08:CEB0` |
| Scratch direct page D=0 | +$14 | 2 | Restore control initialized to zero. The stationary test reads a word and the coordinate rollback helper checks its low byte. | `08:CD6C`, `08:CD7E`, `08:CEA8` |
| Scratch direct page D=0 | +$18 | 1 | Raw material copy. Word BIT at $17 reads bits 7 and 6 of this high byte into N and V independently of A. | `08:D15F`, `08:D2B6`, `08:D2CE`, `08:D335`, `08:D3A8`, `08:D413` |
| Scratch direct page D=0 | +$28 | 2 | Zero-extended handler byte offset 2 * (material & $3F). | `08:D169`, `08:D18C` |
| Scratch direct page D=0 | +$2C | 2 | Saved actor base while X holds a dispatch offset. | `08:D16B`, `08:D193`, `08:D29F` |
| Low RAM | +$09C2 | 3 | Little-endian long base of the material table copied to scratch. The fourth copied byte does not participate in the long address. | `08:CBBA`, `08:CBBF`, `08:CBC4` |
| Low RAM | +$1F2E | 1 | Zero allows a default depth of 4. Nonzero selects 6 and enables actor +$A7 updates. Bit 7 also gates two clears after contact. | `08:CDE7`, `08:D2AE`, `08:D5A9` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:D1AC` | `6A D2` | `08` | `08:D26A` | `08:D18E` | Material $01 in the 64-entry floor table, stride two in program bank $08. Height is 16 - (u >> 1). |
| `08:D1AE` | `82 D2` | `08` | `08:D282` | `08:D18E` | Material $02 in the 64-entry floor table, stride two in program bank $08. Height is 8 - (u >> 1). |
| `08:D1B0` | `EA D2` | `08` | `08:D2EA` | `08:D18E` | Material $03 in the 64-entry floor table, stride two in program bank $08. Height is 8 + (u >> 1). |
| `08:D1B2` | `FC D2` | `08` | `08:D2FC` | `08:D18E` | Material $04 in the 64-entry floor table, stride two in program bank $08. Height is u >> 1. |
| `08:D1B4` | `54 D3` | `08` | `08:D354` | `08:D18E` | Material $05 in the 64-entry floor table, stride two in program bank $08. Height is 16 - (u >> 2). |
| `08:D1B6` | `58 D3` | `08` | `08:D358` | `08:D18E` | Material $06 in the 64-entry floor table, stride two in program bank $08. Height is 12 - (u >> 2). |
| `08:D1B8` | `5C D3` | `08` | `08:D35C` | `08:D18E` | Material $07 in the 64-entry floor table, stride two in program bank $08. Height is 8 - (u >> 2). |
| `08:D1BA` | `60 D3` | `08` | `08:D360` | `08:D18E` | Material $08 in the 64-entry floor table, stride two in program bank $08. Height is 4 - (u >> 2). |
| `08:D1BC` | `C4 D3` | `08` | `08:D3C4` | `08:D18E` | Material $09 in the 64-entry floor table, stride two in program bank $08. Height is 12 + (u >> 2). |
| `08:D1BE` | `C8 D3` | `08` | `08:D3C8` | `08:D18E` | Material $0A in the 64-entry floor table, stride two in program bank $08. Height is 8 + (u >> 2). |
| `08:D1C0` | `CC D3` | `08` | `08:D3CC` | `08:D18E` | Material $0B in the 64-entry floor table, stride two in program bank $08. Height is 4 + (u >> 2). |
| `08:D1C2` | `D0 D3` | `08` | `08:D3D0` | `08:D18E` | Material $0C in the 64-entry floor table, stride two in program bank $08. Height is u >> 2. |
| `08:D1D0` | `42 D2` | `08` | `08:D242` | `08:D18E` | Material $13 uses the flat response. |
| `08:D210` | `42 D2` | `08` | `08:D242` | `08:D18E` | Material $33 shares the flat response. |
| `07:85A1` | `5E CD 08` | encoded | `08:CD5E` | `07:85A0` | Spin Wheel with zero probe depth. |
| `07:8675` | `5E CD 08` | encoded | `08:CD5E` | `07:8674` | Spin Wheel with depth enabled. |
| `02:C0AD` | `5E CD 08` | encoded | `08:CD5E` | `02:C0AC` | Weather Seed impact test. |
| `08:CD76` | `4C CE` | `08` | `08:CE4C` | `08:CD75` | Initial lateral pass. |
| `08:CD79` | `8D CD` | `08` | `08:CD8D` | `08:CD78` | Select the vertical direction. |
| `08:CE13` | `4E D1` | `08` | `08:D14E` | `08:CE12` | Center floor probe. |
| `08:CE30` | `4E D1` | `08` | `08:D14E` | `08:CE2F` | Left floor probe. |
| `08:CE47` | `4E D1` | `08` | `08:D14E` | `08:CE46` | Right floor probe. |
| `08:D15B` | `6F CB` | `08` | `08:CB6F` | `08:D15A` | Material sampler. |
| `08:CBB3` | `3C CC` | `08` | `08:CC3C` | `08:CBB2` | Scene and map lookup. |
| `08:D19C` | `A9 D5` | `08` | `08:D5A9` | `08:D19B` | Post-hit mode check. |
| `08:D19F` | `A8 CE` | `08` | `08:CEA8` | `08:D19E` | Coordinate restore on hit. |
| `08:D1A7` | `A8 CE` | `08` | `08:CEA8` | `08:D1A6` | Coordinate restore on miss. |
| `08:D2E3` | `4C CE` | `08` | `08:CE4C` | `08:D2E2` | Side recheck after negative half-ramp drift. |
| `08:D34A` | `4C CE` | `08` | `08:CE4C` | `08:D349` | Side recheck after positive half-ramp drift. |
| `08:D3BD` | `4C CE` | `08` | `08:CE4C` | `08:D3BC` | Side recheck after negative quarter-ramp drift. |
| `08:D428` | `4C CE` | `08` | `08:CE4C` | `08:D427` | Side recheck after positive quarter-ramp drift. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:859C

Spin Wheel tests for a floor without lookahead.

```asm
; Source    M   X   Instruction       Interpretation
07:859C   8   8   LDA #$01
07:859E   8   8   STA $2F           ; Select zero extra depth for this call.
07:85A0   8   8   JSL $08CD5E       ; Run actor terrain collision.
07:85A4   8   8   LDA $2B
07:85A6   8   8   BIT #$04
07:85A8   8   8   BNE $07:85BD      ; Take the contact branch when bit 2 is set.
```

### 07:8672

Spin Wheel permits lookahead and checks the lateral result first.

```asm
; Source    M   X   Instruction       Interpretation
07:8672   8   8   STZ $2F           ; Clear the depth override for this call.
07:8674   8   8   JSL $08CD5E       ; Use the same terrain entry as the earlier test.
07:8678   8   8   LDA $2B
07:867A   8   8   BIT #$03
07:867C   8   8   BNE $07:86A3      ; Either side flag branches away before the floor test.
07:867E   8   8   BIT #$04          ; Test bit 2 only if neither side was flagged.
```

### 02:C0AC

Released Weather Seed reads the same contact byte.

```asm
; Source    M   X   Instruction       Interpretation
02:C0AC   8   8   JSL $08CD5E       ; Run collision after vertical integration.
02:C0B0   8   8   LDA $2B
02:C0B2   8   8   BIT #$04
02:C0B4   8   8   BEQ $02:C10B      ; Skip the impact path when contact bit 2 is clear.
```

### 08:CD5E

Enter with D at the actor record. Save caller state and establish global scratch.

```asm
; Source    M   X   Instruction       Interpretation
08:CD5E   8   8   PHP
08:CD5F   8   8   PHD
08:CD60   8   8   REP #$30          ; Force 16-bit A, X and Y regardless of caller.
08:CD62  16  16   LDA $20
08:CD64  16  16   BEQ $08:CD7B      ; A null terrain descriptor skips both passes.
08:CD66  16  16   TDC
08:CD67  16  16   TAX               ; Keep the original direct-page base in X.
08:CD68  16  16   LDA #$0000
08:CD6B  16  16   TCD               ; Set D to zero for scratch access.
08:CD6C  16  16   STZ $14           ; Initialize the coordinate restore control word to zero.
08:CD6E  16  16   LDA $2B,X
08:CD70  16  16   AND #$FF00
08:CD73  16  16   STA $2B,X         ; Clear the actor contact byte and preserve its neighbor.
08:CD75  16  16   JSR $CE4C         ; Run the lateral pass first.
08:CD78  16  16   JSR $CD8D         ; Select a vertical pass using the current and saved Y words.
08:CD7B  16  16   PLD
08:CD7C  16  16   PLP               ; Restore caller status after restoring D.
```

### 08:CD7D

Return in the illustrated caller mode.

```asm
; Source    M   X   Instruction       Interpretation
08:CD7D   8   8   RTL               ; PLP has restored the original widths.
```

### 08:CD7E

Stationary fallback.

```asm
; Source    M   X   Instruction       Interpretation
08:CD7E  16  16   LDA $14
08:CD80  16  16   BEQ $08:CDE2      ; A zero scratch word still selects the floor pass.
08:CD82  16  16   SEP #$30          ; The other case exits with narrow registers before caller restoration.
08:CD84   8   8   RTS
```

### 08:CD85

When integer Y did not change, consult the vertical speed.

```asm
; Source    M   X   Instruction       Interpretation
08:CD85  16  16   LDA $1C,X
08:CD87  16  16   BEQ $08:CD7E      ; Use the stationary fallback for zero speed.
08:CD89  16  16   BPL $08:CD95      ; Positive upward speed tests the upper probes.
08:CD8B  16  16   BRA $08:CDE2      ; Negative speed selects the floor.
```

### 08:CD8D

Vertical pass selector after the lateral routine returns wide.

```asm
; Source    M   X   Instruction       Interpretation
08:CD8D  16  16   LDA $08,X
08:CD8F  16  16   CMP $24,X         ; Compare integer actor Y with the saved Y word.
08:CD91  16  16   BEQ $08:CD85      ; Resolve ties using speed.
08:CD93  16  16   BPL $08:CDE2      ; A nonnegative difference after excluding equality selects the floor. A negative difference falls through to the upper probes.
```

### 08:CDE2

Schedule center, left and right probes with a common nominal Y offset.

```asm
; Source    M   X   Instruction       Interpretation
08:CDE2  16  16   SEP #$20          ; Narrow A only. The following immediate LDY instructions retain two-byte operands.
08:CDE4   8  16   LDY #$0004
08:CDE7   8  16   LDA $1F2E
08:CDEA   8  16   BEQ $08:CDEF      ; Keep a four-pixel lookahead if $1F2E is zero. Otherwise load six.
08:CDEC   8  16   LDY #$0006
08:CDEF   8  16   LDA $2F,X
08:CDF1   8  16   BEQ $08:CDF6      ; A nonzero actor +$2F replaces either depth with zero.
08:CDF3   8  16   LDY #$0000
08:CDF6   8  16   TYA
08:CDF7   8  16   ORA #$80
08:CDF9   8  16   STA $08           ; Store depth in the low bits and mark the center with bit 7.
08:CDFB   8  16   LDY $20,X         ; Read the terrain descriptor through the actor pointer.
08:CDFD   8  16   LDA $0006,Y
08:CE00   8  16   CLC
08:CE01   8  16   ADC $0008,Y
08:CE04   8  16   STA $2A,X         ; Nominal foot offset is descriptor[6] + descriptor[8] in byte arithmetic.
08:CE06   8  16   LDA $0005,Y
08:CE09   8  16   BIT $11,X
08:CE0B   8  16   BVC $08:CE10      ; Negate the horizontal center when actor +$11 bit 6 is set.
08:CE0D   8  16   EOR #$FF
08:CE0F   8  16   INC A
08:CE10   8  16   STA $29,X         ; Install the signed center offset.
08:CE12   8  16   JSR $D14E         ; Probe the center first.
08:CE15   8  16   BNE $08:CE49      ; A nonzero result finishes the floor pass.
08:CE17   8  16   LDA $08
08:CE19   8  16   AND #$7F
08:CE1B   8  16   STA $08           ; Clear the center marker for both remaining probes.
08:CE1D   8  16   LDY $20,X
08:CE1F   8  16   LDA $0005,Y
08:CE22   8  16   BIT $11,X
08:CE24   8  16   BVC $08:CE29      ; Apply the same horizontal mirror before subtracting the radius.
08:CE26   8  16   EOR #$FF
08:CE28   8  16   INC A
08:CE29   8  16   SEC
08:CE2A   8  16   SBC $0007,Y
08:CE2D   8  16   STA $29,X         ; Install center minus descriptor[7].
08:CE2F   8  16   JSR $D14E         ; Try the left foot.
08:CE32   8  16   BNE $08:CE49      ; Skip the right foot on success.
08:CE34   8  16   LDY $20,X
08:CE36   8  16   LDA $0005,Y
08:CE39   8  16   BIT $11,X
08:CE3B   8  16   BVC $08:CE40      ; Mirror the center before adding the radius.
08:CE3D   8  16   EOR #$FF
08:CE3F   8  16   INC A
08:CE40   8  16   CLC
08:CE41   8  16   ADC $0007,Y
08:CE44   8  16   STA $29,X         ; Install center plus descriptor[7].
08:CE46   8  16   JSR $D14E         ; Try the right foot last.
08:CE49   8  16   REP #$30          ; Restore both wide modes.
08:CE4B  16  16   RTS
```

### 08:CEA8

Conditional rollback of integer actor coordinates.

```asm
; Source    M   X   Instruction       Interpretation
08:CEA8   8  16   LDA $14
08:CEAA   8  16   BEQ $08:CEB4      ; Return directly if the low restore byte is zero.
08:CEAC   8  16   LDY $10
08:CEAE   8  16   STY $05,X         ; Otherwise restore the saved X word.
08:CEB0   8  16   LDY $12
08:CEB2   8  16   STY $08,X         ; Restore the saved Y word as well.
08:CEB4   8  16   RTS
```

### 08:CB6F

Form signed world probes, retain one-based local coordinates and load the raw material.

```asm
; Source    M   X   Instruction       Interpretation
08:CB6F   8  16   PHD
08:CB70   8  16   PHX
08:CB71   8  16   PHP
08:CB72   8  16   SEP #$20          ; The sampler explicitly forces byte A and word indexes.
08:CB74   8  16   REP #$10
08:CB76   8  16   STZ $01
08:CB78   8  16   LDA $29,X
08:CB7A   8  16   BPL $08:CB7E      ; Sign-extend horizontal offset through scratch $01.
08:CB7C   8  16   DEC $01
08:CB7E   8  16   CLC
08:CB7F   8  16   ADC $05,X
08:CB81   8  16   STA $00
08:CB83   8  16   LDA $06,X
08:CB85   8  16   ADC $01
08:CB87   8  16   STA $01           ; Finish integer sample X including carry from its low byte.
08:CB89   8  16   STZ $03
08:CB8B   8  16   LDA $2A,X
08:CB8D   8  16   BPL $08:CB91      ; Sign-extend vertical offset through scratch $03.
08:CB8F   8  16   DEC $03
08:CB91   8  16   CLC
08:CB92   8  16   ADC $08,X
08:CB94   8  16   STA $02
08:CB96   8  16   AND #$F0
08:CB98   8  16   STA $0A           ; Keep the aligned low byte of the sampled tile top.
08:CB9A   8  16   LDA $09,X
08:CB9C   8  16   ADC $03
08:CB9E   8  16   STA $03
08:CBA0   8  16   STA $0B           ; Complete the tile top with the signed high-byte sum.
08:CBA2   8  16   LDA $00
08:CBA4   8  16   AND #$0F
08:CBA6   8  16   INC A
08:CBA7   8  16   STA $0C           ; Store u = (sampleX & 15) + 1, including 16 at the right edge.
08:CBA9   8  16   LDA $02
08:CBAB   8  16   AND #$0F
08:CBAD   8  16   INC A
08:CBAE   8  16   STA $0E           ; Store v = (sampleY & 15) + 1.
08:CBB0   8  16   REP #$20
08:CBB2  16  16   JSR $CC3C         ; Produce a word-table byte index from the two sample coordinates.
08:CBB5  16  16   LDA $7E2800,X     ; Read the map word at $7E:2800 + X. This becomes an unscaled material byte index in Y.
08:CBB9  16  16   TAY
08:CBBA  16  16   LDA $09C2
08:CBBD  16  16   STA $10           ; Copy the material table address from $09C2.
08:CBBF  16  16   LDA $09C4
08:CBC2  16  16   STA $12           ; The low byte of this word supplies the indirect bank at $12.
08:CBC4  16  16   LDA [$10],Y       ; Read a word via the long pointer plus Y, keeping its low byte.
08:CBC6  16  16   AND #$00FF
08:CBC9  16  16   PLP               ; Recover the entry widths before restoring X.
```

### 08:CBCA

Return to the byte material caller.

```asm
; Source    M   X   Instruction       Interpretation
08:CBCA   8  16   PLX               ; Restore the actor index. PLD and RTS leave the sampled accumulator intact.
08:CBCB   8  16   PLD
08:CBCC   8  16   RTS
```

### 08:CC3C

Translate a probe to a word-table offset through the WRAM scene directory.

```asm
; Source    M   X   Instruction       Interpretation
08:CC3C  16  16   LDA #$E800
08:CC3F  16  16   STA $10           ; Install the low word of the scene directory address.
08:CC41  16  16   LDA #$007E
08:CC44  16  16   STA $12           ; Complete the long pointer to $7E:E800.
08:CC46  16  16   LDA $02
08:CC48  16  16   AND #$00F0
08:CC4B  16  16   ASL A
08:CC4C  16  16   STA $04           ; Row within the scene contributes (sampleY & $F0) * 2 bytes.
08:CC4E  16  16   LDA $00
08:CC50  16  16   AND #$00FF
08:CC53  16  16   LSR A
08:CC54  16  16   LSR A
08:CC55  16  16   LSR A
08:CC56  16  16   AND #$FFFE
08:CC59  16  16   CLC
08:CC5A  16  16   ADC $04
08:CC5C  16  16   STA $06           ; Add two bytes per column within the 16 by 16 tile scene.
08:CC5E  16  16   LDA $00
08:CC60  16  16   XBA
08:CC61  16  16   AND #$001F
08:CC64  16  16   STA $04           ; Keep the five scene-column bits from the high X byte.
08:CC66  16  16   LDA $02
08:CC68  16  16   AND #$1F00
08:CC6B  16  16   LSR A
08:CC6C  16  16   LSR A
08:CC6D  16  16   LSR A
08:CC6E  16  16   CLC
08:CC6F  16  16   ADC $04
08:CC71  16  16   TAY               ; Index the scene directory by ((sampleY >> 8) & 31) * 32 + ((sampleX >> 8) & 31).
08:CC72  16  16   LDA [$10],Y       ; Fetch the scene number. The next mask keeps its low byte.
08:CC74  16  16   AND #$00FF
08:CC77  16  16   TAY
08:CC78  16  16   XBA
08:CC79  16  16   ASL A             ; After XBA, doubling scales each scene by 512 bytes.
08:CC7A  16  16   CLC
08:CC7B  16  16   ADC $06
08:CC7D  16  16   TAX               ; Return the 16-bit byte offset for the map word in X.
08:CC7E  16  16   RTS
```

### 08:D14E

Sample at the extended depth, restore nominal geometry, dispatch by low six material bits and publish a hit.

```asm
; Source    M   X   Instruction       Interpretation
08:D14E   8  16   LDA $2A,X
08:D150   8  16   PHA               ; Save the original vertical probe offset.
08:D151   8  16   LDA $08
08:D153   8  16   AND #$7F
08:D155   8  16   CLC
08:D156   8  16   ADC $2A,X
08:D158   8  16   STA $2A,X         ; Temporarily add the low seven depth bits to the actor probe.
08:D15A   8  16   JSR $CB6F         ; Sample the material and local coordinates.
08:D15D   8  16   STA $2E,X         ; Keep the raw material on the actor even before acceptance.
08:D15F   8  16   STA $18           ; Keep a second copy for the attribute tests in the slope handlers.
08:D161   8  16   AND #$3F          ; Mask to a geometry index in 0..63.
08:D163   8  16   ASL A
08:D164   8  16   XBA
08:D165   8  16   LDA #$00
08:D167   8  16   XBA
08:D168   8  16   TAY               ; XBA around the byte clear zero-extends the doubled index into Y.
08:D169   8  16   STY $28           ; Save the even byte offset.
08:D16B   8  16   STX $2C           ; Save the actor base independently of the dispatch index.
08:D16D   8  16   PLA
08:D16E   8  16   STA $2A,X         ; Restore the nominal foot offset before correction.
08:D170   8  16   LDX $2C
08:D172   8  16   LDA #$FB
08:D174   8  16   AND $2B,X
08:D176   8  16   STA $2B,X         ; Clear only floor bit 2 for this attempt.
08:D178   8  16   STZ $01           ; Zero the high byte for subsequent word reads of the height term.
08:D17A   8  16   STZ $03
08:D17C   8  16   LDA $2A,X
08:D17E   8  16   STA $02
08:D180   8  16   BPL $08:D184      ; A negative byte offset needs a high byte of $FF.
08:D182   8  16   DEC $03
08:D184   8  16   LDY $05,X
08:D186   8  16   STY $10           ; Save integer X.
08:D188   8  16   LDY $08,X
08:D18A   8  16   STY $12           ; Save integer Y.
08:D18C   8  16   LDX $28
08:D18E   8  16   JSR ($D1AA,X)     ; Select one of 64 little-endian near handler addresses in program bank $08.
08:D191   8  16   BEQ $08:D1A4      ; A zero result takes the miss epilogue.
08:D193   8  16   LDX $2C
08:D195   8  16   LDA #$04
08:D197   8  16   ORA $2B,X
08:D199   8  16   STA $2B,X         ; Set floor bit 2 while retaining the other contact bits.
08:D19B   8  16   JSR $D5A9         ; Apply the extra sign-gated clears.
08:D19E   8  16   JSR $CEA8         ; Honor coordinate rollback before returning success.
08:D1A1   8  16   LDA #$01          ; Return nonzero explicitly.
08:D1A3   8  16   RTS
```

### 08:D1A4

Miss epilogue.

```asm
; Source    M   X   Instruction       Interpretation
08:D1A4   8  16   LDX $2C           ; Restore X to the actor base.
08:D1A6   8  16   JSR $CEA8         ; The normal zero restore control also leaves Z set for the next probe decision.
08:D1A9   8  16   RTS
```

### 08:D5A9

Post-contact mode check.

```asm
; Source    M   X   Instruction       Interpretation
08:D5A9   8  16   LDA $1F2E
08:D5AC   8  16   BPL $08:D5B4      ; Skip the pair of clears when $1F2E bit 7 is clear.
08:D5AE   8  16   STZ $0A51         ; Clear $0A51.
08:D5B1   8  16   STZ $0A52         ; Clear the adjacent byte.
08:D5B4   8  16   RTS
```

### 08:D242

Flat response used by several material numbers, including $13 and $33.

```asm
; Source    M   X   Instruction       Interpretation
08:D242   8  16   LDX $2C
08:D244   8  16   LDA $0E
08:D246   8  16   STA $00           ; Use the full one-based local Y depth.
08:D248   8  16   STZ $01
08:D24A   8  16   REP #$21
08:D24C  16  16   LDA $1F2E
08:D24F  16  16   AND #$00FF
08:D252  16  16   BEQ $08:D256      ; Only nonzero mode clears the extra actor word.
08:D254  16  16   STZ $A7,X         ; Clear actor +$A7 as a word.
08:D256  16  16   LDA $08
08:D258  16  16   AND #$007F
08:D25B  16  16   CLC
08:D25C  16  16   ADC $08,X
08:D25E  16  16   SEC
08:D25F  16  16   SBC $00           ; Subtract v from integer actor Y plus lookahead.
08:D261  16  16   STA $08,X         ; Write the integer position. Unlike ramp handlers, this path has no center-marker requirement.
08:D263  16  16   SEP #$20
08:D265   8  16   STZ $2F,X         ; Clear the depth override on this accepted flat contact.
08:D267   8  16   LDA #$01          ; Report success.
08:D269   8  16   RTS
```

### 08:D26A

Material $01 center guard.

```asm
; Source    M   X   Instruction       Interpretation
08:D26A   8  16   LDA $08
08:D26C   8  16   BMI $08:D271      ; Only the center has a negative mode byte.
08:D26E   8  16   JMP $D351         ; Reject a corner immediately.
```

### 08:D271

Material $01 has h = 16 - (u >> 1).

```asm
; Source    M   X   Instruction       Interpretation
08:D271   8  16   LDA $0C
08:D273   8  16   LSR A
08:D274   8  16   STA $00           ; Keep the subtracted half-step term.
08:D276   8  16   LDA #$10
08:D278   8  16   SEC
08:D279   8  16   SBC $00
08:D27B   8  16   CMP $0E
08:D27D   8  16   BCC $08:D29D      ; Accept strictly when h < v.
08:D27F   8  16   JMP $D351         ; Equality and larger h miss.
```

### 08:D282

Material $02 center guard.

```asm
; Source    M   X   Instruction       Interpretation
08:D282   8  16   LDA $08
08:D284   8  16   BMI $08:D289      ; Enter the profile only for the center probe.
08:D286   8  16   JMP $D351         ; Reject either corner.
```

### 08:D289

Material $02 has h = 8 - (u >> 1).

```asm
; Source    M   X   Instruction       Interpretation
08:D289   8  16   LDA $0C
08:D28B   8  16   LSR A
08:D28C   8  16   CLC
08:D28D   8  16   ADC #$08
08:D28F   8  16   STA $00           ; Store 8 + (u >> 1) as the term subtracted from 16.
08:D291   8  16   LDA #$10
08:D293   8  16   SEC
08:D294   8  16   SBC $00
08:D296   8  16   CMP $0E
08:D298   8  16   BCC $08:D29D      ; Branch to the common correction only for h < v.
08:D29A   8  16   JMP $D351         ; Return zero otherwise.
```

### 08:D29D

Correct the $01 and $02 half ramps and handle material bit 7 in enabled modes.

```asm
; Source    M   X   Instruction       Interpretation
08:D29D   8  16   REP #$21          ; Widen A and clear carry. X and Y remain wide.
08:D29F  16  16   LDX $2C
08:D2A1  16  16   LDA $0A
08:D2A3  16  16   ADC #$000F
08:D2A6  16  16   SEC
08:D2A7  16  16   SBC $00           ; Tile top plus 15 minus the stored term gives the last pixel above the surface.
08:D2A9  16  16   SEC
08:D2AA  16  16   SBC $02           ; Subtract the original signed foot offset, excluding lookahead.
08:D2AC  16  16   STA $08,X         ; Write only the integer Y word.
08:D2AE  16  16   LDA $1F2E
08:D2B1  16  16   AND #$00FF
08:D2B4  16  16   BEQ $08:D2CE      ; Zero $1F2E skips the extra word update.
08:D2B6  16  16   BIT $17           ; Word BIT sees raw material $18 as the high byte of $17..$18.
08:D2B8  16  16   BPL $08:D2CC      ; Clear the extra word when material bit 7 is clear.
08:D2BA  16  16   LDA $A7,X
08:D2BC  16  16   CLC
08:D2BD  16  16   ADC #$FC00
08:D2C0  16  16   CMP #$FC00        ; Compare the wrapped sum with $FC00 after adding -$0400.
08:D2C3  16  16   BPL $08:D2C8      ; Keep the sum if the subtraction result has N clear. Otherwise use $FC00.
08:D2C5  16  16   LDA #$FC00
08:D2C8  16  16   STA $A7,X         ; Store the selected actor word.
08:D2CA  16  16   BRA $08:D2CE      ; Continue to the independent bit 6 test.
```

### 08:D2CC

Apply negative half-ramp drift only for material bit 6.

```asm
; Source    M   X   Instruction       Interpretation
08:D2CC  16  16   STZ $A7,X         ; Clear the word on the enabled bit-7-clear path.
08:D2CE  16  16   BIT $17
08:D2D0  16  16   BVC $08:D2E5      ; V clear skips drift regardless of the mode gate above.
08:D2D2  16  16   LDA $04,X
08:D2D4  16  16   CLC
08:D2D5  16  16   ADC #$FEE0
08:D2D8  16  16   STA $04,X         ; Add $FEE0 to the fraction and low integer X bytes.
08:D2DA  16  16   SEP #$20
08:D2DC   8  16   LDA $06,X
08:D2DE   8  16   ADC #$FF
08:D2E0   8  16   STA $06,X         ; Propagate carry and $FF through the high integer byte, completing -$0120 in 1/256-pixel units.
08:D2E2   8  16   JSR $CE4C         ; Recheck the lateral probes with the changed X. This call returns wide.
```

### 08:D2E5

Complete the first half-ramp pair.

```asm
; Source    M   X   Instruction       Interpretation
08:D2E5  16  16   SEP #$20          ; Return to byte A after either wide predecessor.
08:D2E7   8  16   LDA #$01          ; Report success.
08:D2E9   8  16   RTS
```

### 08:D2EA

Material $03 has h = 8 + (u >> 1).

```asm
; Source    M   X   Instruction       Interpretation
08:D2EA   8  16   LDA $08
08:D2EC   8  16   BPL $08:D351      ; Reject corners.
08:D2EE   8  16   LDA $0C
08:D2F0   8  16   LSR A
08:D2F1   8  16   CLC
08:D2F2   8  16   ADC #$08
08:D2F4   8  16   STA $00           ; Save the height itself.
08:D2F6   8  16   CMP $0E
08:D2F8   8  16   BCS $08:D351      ; Reject h >= v.
08:D2FA   8  16   BRA $08:D309      ; Use the positive-profile correction.
```

### 08:D2FC

Material $04 has h = u >> 1.

```asm
; Source    M   X   Instruction       Interpretation
08:D2FC   8  16   LDA $08
08:D2FE   8  16   BPL $08:D351      ; Reject corners.
08:D300   8  16   LDA $0C
08:D302   8  16   LSR A
08:D303   8  16   STA $00           ; Save the shifted value directly.
08:D305   8  16   CMP $0E
08:D307   8  16   BCS $08:D351      ; Reject h >= v.
```

### 08:D309

Correct $03 and $04 and process the positive bit-7 adjustment.

```asm
; Source    M   X   Instruction       Interpretation
08:D309   8  16   REP #$21          ; REP clears carry and widens A.
08:D30B  16  16   LDX $2C
08:D30D  16  16   LDA $0A
08:D30F  16  16   ADC $00
08:D311  16  16   SBC $02           ; No SEC follows the height addition. With no carry out, SBC subtracts one extra pixel.
08:D313  16  16   STA $08,X         ; Replace integer Y without touching its fraction.
08:D315  16  16   LDA $1F2E
08:D318  16  16   AND #$00FF
08:D31B  16  16   BEQ $08:D335      ; Skip the extra word update for zero mode.
08:D31D  16  16   BIT $17
08:D31F  16  16   BPL $08:D333      ; Clear that word for unflagged material in the enabled mode.
08:D321  16  16   LDA $A7,X
08:D323  16  16   CLC
08:D324  16  16   ADC #$0400        ; Add $0400 for bit 7.
08:D327  16  16   CMP #$0400
08:D32A  16  16   BMI $08:D32F      ; Keep the sum if the comparison with $0400 has N set. Otherwise use $0400.
08:D32C  16  16   LDA #$0400
08:D32F  16  16   STA $A7,X         ; Write actor +$A7.
08:D331  16  16   BRA $08:D335      ; Proceed to bit 6.
```

### 08:D333

Positive half-ramp drift.

```asm
; Source    M   X   Instruction       Interpretation
08:D333  16  16   STZ $A7,X         ; Clear the word for the enabled bit-7-clear path.
08:D335  16  16   BIT $17
08:D337  16  16   BVC $08:D34C      ; Skip horizontal motion when material bit 6 is clear.
08:D339  16  16   LDA $04,X
08:D33B  16  16   CLC
08:D33C  16  16   ADC #$0120
08:D33F  16  16   STA $04,X         ; Add $0120 to the low word of the fixed-point X coordinate.
08:D341  16  16   SEP #$20
08:D343   8  16   LDA $06,X
08:D345   8  16   ADC #$00
08:D347   8  16   STA $06,X         ; Propagate carry through the high byte for a net +1.125 pixels.
08:D349   8  16   JSR $CE4C         ; Re-run the lateral pass, returning wide.
```

### 08:D34C

Complete the second half-ramp pair.

```asm
; Source    M   X   Instruction       Interpretation
08:D34C  16  16   SEP #$20          ; Narrow A after the wide paths.
08:D34E   8  16   LDA #$01          ; Return success.
08:D350   8  16   RTS
```

### 08:D351

Common miss for $01..$08.

```asm
; Source    M   X   Instruction       Interpretation
08:D351   8  16   LDA #$00          ; Return zero and set Z.
08:D353   8  16   RTS
```

### 08:D354

Material $05 starts at 16.

```asm
; Source    M   X   Instruction       Interpretation
08:D354   8  16   LDA #$10
08:D356   8  16   BRA $08:D362      ; Pass 16 to the decreasing quarter profile.
```

### 08:D358

Material $06 starts at 12.

```asm
; Source    M   X   Instruction       Interpretation
08:D358   8  16   LDA #$0C
08:D35A   8  16   BRA $08:D362      ; Pass 12 to the decreasing quarter profile.
```

### 08:D35C

Material $07 starts at 8.

```asm
; Source    M   X   Instruction       Interpretation
08:D35C   8  16   LDA #$08
08:D35E   8  16   BRA $08:D362      ; Pass 8 to the decreasing quarter profile.
```

### 08:D360

Material $08 starts at 4.

```asm
; Source    M   X   Instruction       Interpretation
08:D360   8  16   LDA #$04          ; Fall through with a base of 4.
```

### 08:D362

Compute h = base - (u >> 2) for $05..$08.

```asm
; Source    M   X   Instruction       Interpretation
08:D362   8  16   STA $06           ; Keep the selected base.
08:D364   8  16   STZ $07           ; Zero-extend it for word arithmetic.
08:D366   8  16   LDA $08
08:D368   8  16   BPL $08:D351      ; Reject the left and right probes.
08:D36A   8  16   LDA $0C
08:D36C   8  16   LSR A
08:D36D   8  16   LSR A
08:D36E   8  16   STA $00           ; Save the quarter-step term.
08:D370   8  16   LDA $06
08:D372   8  16   SEC
08:D373   8  16   SBC $00
08:D375   8  16   CMP $0E
08:D377   8  16   BCS $08:D351      ; Reject h >= v.
```

### 08:D379

Correct decreasing quarter ramps and handle bit 7.

```asm
; Source    M   X   Instruction       Interpretation
08:D379   8  16   REP #$21          ; Use word A with clear carry.
08:D37B  16  16   LDX $2C
08:D37D  16  16   LDA $0A
08:D37F  16  16   ADC $06
08:D381  16  16   SBC $00           ; Subtract the quarter term and the borrow left by a nonwrapping addition.
08:D383  16  16   SEC
08:D384  16  16   SBC $02           ; Subtract the nominal foot offset with carry preset.
08:D386  16  16   STA $08,X         ; Replace integer Y.
08:D388  16  16   LDA $1F2E
08:D38B  16  16   AND #$00FF
08:D38E  16  16   BEQ $08:D3A8      ; Skip the word adjustment for zero mode.
08:D390  16  16   BIT $17
08:D392  16  16   BPL $08:D3A6      ; Clear the extra word if material bit 7 is clear.
08:D394  16  16   LDA $A7,X
08:D396  16  16   CLC
08:D397  16  16   ADC #$FC00        ; Apply the same -$0400 increment as the first half pair.
08:D39A  16  16   CMP #$FC00
08:D39D  16  16   BPL $08:D3A2      ; Keep the sum on N clear after comparison with $FC00.
08:D39F  16  16   LDA #$FC00
08:D3A2  16  16   STA $A7,X         ; Store the selected word.
08:D3A4  16  16   BRA $08:D3A8      ; Proceed to material bit 6.
```

### 08:D3A6

Negative quarter-ramp drift.

```asm
; Source    M   X   Instruction       Interpretation
08:D3A6  16  16   STZ $A7,X         ; Clear the extra word on the enabled unflagged path.
08:D3A8  16  16   BIT $17
08:D3AA  16  16   BVC $08:D3BF      ; Skip drift if material bit 6 is clear.
08:D3AC  16  16   LDA $04,X
08:D3AE  16  16   CLC
08:D3AF  16  16   ADC #$FF00
08:D3B2  16  16   STA $04,X         ; Add $FF00 to the low fixed-point word.
08:D3B4  16  16   SEP #$20
08:D3B6   8  16   LDA $06,X
08:D3B8   8  16   ADC #$FF
08:D3BA   8  16   STA $06,X         ; The sign extension and carry complete a one-pixel left displacement.
08:D3BC   8  16   JSR $CE4C         ; Run the lateral pass again and return wide.
```

### 08:D3BF

Complete the decreasing quarter profiles.

```asm
; Source    M   X   Instruction       Interpretation
08:D3BF  16  16   SEP #$20          ; Return to byte A.
08:D3C1   8  16   LDA #$01          ; Report success.
08:D3C3   8  16   RTS
```

### 08:D3C4

Material $09 starts at 12.

```asm
; Source    M   X   Instruction       Interpretation
08:D3C4   8  16   LDA #$0C
08:D3C6   8  16   BRA $08:D3D2      ; Pass 12 to the increasing quarter profile.
```

### 08:D3C8

Material $0A starts at 8.

```asm
; Source    M   X   Instruction       Interpretation
08:D3C8   8  16   LDA #$08
08:D3CA   8  16   BRA $08:D3D2      ; Pass 8 to the increasing quarter profile.
```

### 08:D3CC

Material $0B starts at 4.

```asm
; Source    M   X   Instruction       Interpretation
08:D3CC   8  16   LDA #$04
08:D3CE   8  16   BRA $08:D3D2      ; Pass 4 to the increasing quarter profile.
```

### 08:D3D0

Material $0C starts at zero.

```asm
; Source    M   X   Instruction       Interpretation
08:D3D0   8  16   LDA #$00          ; Fall through with a zero base.
```

### 08:D3D2

Compute h = base + (u >> 2) for $09..$0C.

```asm
; Source    M   X   Instruction       Interpretation
08:D3D2   8  16   STA $06           ; Keep the selected base.
08:D3D4   8  16   STZ $07           ; Zero-extend it.
08:D3D6   8  16   LDA $08
08:D3D8   8  16   BPL $08:D42F      ; Reject corners.
08:D3DA   8  16   LDA $0C
08:D3DC   8  16   LSR A
08:D3DD   8  16   LSR A
08:D3DE   8  16   CLC
08:D3DF   8  16   ADC $06
08:D3E1   8  16   STA $00           ; Save the complete height.
08:D3E3   8  16   CMP $0E
08:D3E5   8  16   BCS $08:D42F      ; Reject h >= v.
```

### 08:D3E7

Correct increasing quarter ramps and handle bit 7.

```asm
; Source    M   X   Instruction       Interpretation
08:D3E7   8  16   REP #$21          ; Widen A and clear carry.
08:D3E9  16  16   LDX $2C
08:D3EB  16  16   LDA $0A
08:D3ED  16  16   ADC $00
08:D3EF  16  16   SBC $02           ; Subtract the offset and the borrow following a nonwrapping tile-top plus height addition.
08:D3F1  16  16   STA $08,X         ; Write integer Y.
08:D3F3  16  16   LDA $1F2E
08:D3F6  16  16   AND #$00FF
08:D3F9  16  16   BEQ $08:D413      ; Skip the extra word update for zero mode.
08:D3FB  16  16   BIT $17
08:D3FD  16  16   BPL $08:D411      ; Clear the word if material bit 7 is clear.
08:D3FF  16  16   LDA $A7,X
08:D401  16  16   CLC
08:D402  16  16   ADC #$0400        ; Apply the positive $0400 adjustment.
08:D405  16  16   CMP #$0400
08:D408  16  16   BMI $08:D40D      ; Keep the sum on N set after comparison with $0400.
08:D40A  16  16   LDA #$0400
08:D40D  16  16   STA $A7,X         ; Store the selected word.
08:D40F  16  16   BRA $08:D413      ; Proceed to material bit 6.
```

### 08:D411

Positive quarter-ramp drift.

```asm
; Source    M   X   Instruction       Interpretation
08:D411  16  16   STZ $A7,X         ; Clear the extra word on the enabled bit-7-clear path.
08:D413  16  16   BIT $17
08:D415  16  16   BVC $08:D42A      ; Skip drift if material bit 6 is clear.
08:D417  16  16   LDA $04,X
08:D419  16  16   CLC
08:D41A  16  16   ADC #$0100
08:D41D  16  16   STA $04,X         ; Add $0100 to the fixed-point low word.
08:D41F  16  16   SEP #$20
08:D421   8  16   LDA $06,X
08:D423   8  16   ADC #$00
08:D425   8  16   STA $06,X         ; Propagate carry for one pixel to the right.
08:D427   8  16   JSR $CE4C         ; Run the lateral pass again and return wide.
```

### 08:D42A

Complete the increasing quarter profiles.

```asm
; Source    M   X   Instruction       Interpretation
08:D42A  16  16   SEP #$20          ; Restore byte A.
08:D42C   8  16   LDA #$01          ; Return success.
08:D42E   8  16   RTS
```

### 08:D42F

Miss for the increasing quarter profiles.

```asm
; Source    M   X   Instruction       Interpretation
08:D42F   8  16   LDA #$00          ; Return zero and set Z.
08:D431   8  16   RTS
```

### 08:CE4C

Lateral pass reached at entry and after flagged ramp displacement.

```asm
; Source    M   X   Instruction       Interpretation
08:CE4C  16  16   REP #$30          ; Force both widths to 16. Drift callers enter with byte A and word indexes, while the initial pass already has both wide.
08:CE4E  16  16   LDA $05,X
08:CE50  16  16   SEC
08:CE51  16  16   SBC $22,X
08:CE53  16  16   STA $00           ; Store integer X minus the saved X word.
08:CE55  16  16   SEP #$20
08:CE57   8  16   BEQ $08:CEA5      ; Equal integer positions skip all lateral probes.
08:CE59   8  16   LDY $20,X         ; Read the descriptor for the leading probe.
08:CE5B   8  16   LDA $0005,Y
08:CE5E   8  16   BIT $11,X
08:CE60   8  16   BVC $08:CE65      ; Mirror the center if actor bit 6 is set.
08:CE62   8  16   EOR #$FF
08:CE64   8  16   INC A
08:CE65   8  16   BIT $00           ; The sign test here reads the low byte of the displacement.
08:CE67   8  16   BPL $08:CE6F      ; Select the right radius when bit 7 is clear.
08:CE69   8  16   SEC
08:CE6A   8  16   SBC $0007,Y
08:CE6D   8  16   BRA $08:CE73      ; Take the left probe with radius subtracted.
```

### 08:CE6F

Try center height, upper inset and lower inset along the selected side.

```asm
; Source    M   X   Instruction       Interpretation
08:CE6F   8  16   CLC
08:CE70   8  16   ADC $0007,Y       ; Add the horizontal radius for the right probe.
08:CE73   8  16   STA $29,X         ; Store the side offset.
08:CE75   8  16   LDA $0006,Y
08:CE78   8  16   STA $2A,X         ; Start at the descriptor center Y.
08:CE7A   8  16   JSR $CEB5         ; Run the side-material response.
08:CE7D   8  16   BNE $08:CEA5      ; A hit finishes this pass.
08:CE7F   8  16   LDY $20,X
08:CE81   8  16   LDA $0006,Y
08:CE84   8  16   SEC
08:CE85   8  16   SBC $0008,Y
08:CE88   8  16   CLC
08:CE89   8  16   ADC $0009,Y
08:CE8C   8  16   STA $2A,X         ; Upper sample uses center minus radius plus inset.
08:CE8E   8  16   JSR $CEB5         ; Try the upper position.
08:CE91   8  16   BNE $08:CEA5      ; A hit suppresses the last sample.
08:CE93   8  16   LDY $20,X
08:CE95   8  16   LDA $0006,Y
08:CE98   8  16   CLC
08:CE99   8  16   ADC $0008,Y
08:CE9C   8  16   SEC
08:CE9D   8  16   SBC $0009,Y
08:CEA0   8  16   STA $2A,X         ; Lower sample uses center plus radius minus inset. All three Y offsets coincide for the Spin Wheel record where radius and inset are both 8.
08:CEA2   8  16   JSR $CEB5         ; Try the lower position.
08:CEA5   8  16   REP #$30          ; Return with both register widths at 16.
08:CEA7  16  16   RTS
```

## Sources

- `docs/enemies/native/review/X2-WeatherSeed.md`
- `docs/parity/x2-spin-wheel/README.md`
- `XSharpShared/Engine/Collision/SnesSlopeSurface.cs`
- `XSharp/Engine/Entities/Weapons/X2SpinWheelWeapon.cs`
- `XSharp.Tests/SpinWheelSlopeIntegrationTests.cs`

## Open questions

- Static code and table review only. No emulator, gameplay or frame comparison. M8/X8 at the example callers follows their byte-oriented actor dispatch convention. The collision entry resets both widths before its first data read. Descriptor addressing assumes the data bank maps the documented bank $06 records and low RAM.
- The caller-specific meaning and production of $1F2E, the quantity at actor +$A7 and the full behavior of the lateral, overhead and special-material handlers remain outside this review. A material bit causing drift does not by itself establish a particular named conveyor in a stage.
- The ordinary snap formulas assume no 16-bit carry out of tile top plus height. Several positive-profile and quarter-profile paths deliberately feed ADC carry into SBC. Preserve the instruction sequence for wrapping coordinates. Scratch $14 can restore saved coordinates in other modes.
- For a future regression, compare equal and one-pixel-deeper one-based Y at column 15, corner-only intersections, $2F set and clear, and flagged versus plain material. Compare stored +$2E, X fraction, integer Y, floor and wall flags after lateral rechecks. The Spin Wheel host currently samples material at its resolved foot and masks bit 7. That observation alone does not establish a gameplay discrepancy.
