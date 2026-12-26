# X1 — Floor sampling, slope resolution and center resampling

Static X1 USA analysis on the SHA-1 pinned by romlab. The normal path checks the center before either edge. A material selects a bank-local handler by its low six bits. For codes $01 through $0C the integer surface height H uses the one-based horizontal sample. Contact requires the center flag and local Y strictly greater than H. Ordinary nonwrapping snaps write cellTop + H - 1 - footOffset into integer Y. The minus one is explicit for $01 and $02 and comes from the carry into SBC for the other ten shapes. Material bit 6 can additionally request a fixed-point X displacement and a fresh horizontal collision check. A center probe on a slope base redispatches the upper cell with synthetic local Y. SnesSlopeSurface implements the height function. Probe admission, the carry chain and nested dispatch are separate behaviors to test. Seven profiles below have observed floor reads of +5 through +8. The first horizontal center is reflected when bit six of +$11 is set. The floor route adds half height. A supported probe adds four pixels of reach under ordinary stage conditions. The selected readings establish no use of the next byte in these profiles.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Entity indexed by X with D = 0 | +$04 | 3 | X in units of 1/256 pixel. Byte +$04 is the fraction and +$05 holds the integer word. The optional slope shift updates all three bytes. | `84:90C3`, `84:9721`, `84:9729`, `84:9768`, `84:9770`, `84:97BB`, `84:97C3`, `84:9804`, `84:980C` |
| Entity indexed by X with D = 0 | +$08 | 2 | Integer Y in pixels. Slope snaps leave the preceding fractional byte intact. | `84:91ED`, `84:9715`, `84:975C`, `84:97AF`, `84:97F8` |
| Entity indexed by X with D = 0 | +$11 | 1 | Bit 6 mirrors the center X offset before either edge is calculated. | `84:9269`, `84:9282`, `84:929B` |
| Entity indexed by X with D = 0 | +$1C | 2 | When integer Y equals +$24 the sign and zero tests of this word select the vertical path. | `84:91E5` |
| Entity indexed by X with D = 0 | +$20 | 2 | Address of the probe shape in the current data bank. The floor script reads bytes 5 through 8. | `84:925B`, `84:927D`, `84:9294` |
| Entity indexed by X with D = 0 | +$24 | 2 | Integer Y comparison word used to choose floor, ceiling or the stationary fallback. | `84:91EF` |
| Entity indexed by X with D = 0 | +$29 | 1 | Signed horizontal sample offset in pixels. The order is center, center minus half width and center plus half width. | `84:9270`, `84:928D`, `84:92A4`, `84:90BC` |
| Entity indexed by X with D = 0 | +$2A | 1 | Signed Y offset for the sampler. The dispatcher temporarily adds reach, then restores the original byte. | `84:9264`, `84:95CE`, `84:90CF`, `84:95E4` |
| Entity indexed by X with D = 0 | +$2B | 1 | Contact flags. Each floor attempt clears bit 2 before calling the material handler and sets it on success. | `84:95EC`, `84:960B` |
| Entity indexed by X with D = 0 | +$2E | 1 | Last raw floor sample, including attribute bits. A sample need not be accepted to update this byte. | `84:95D3` |
| Entity indexed by X with D = 0 | +$2F | 1 | Any nonzero value suppresses additional vertical reach, including the six-pixel case. | `84:924F` |
| Current data bank at the address from entity +$20 | +$05 | 1 | Horizontal center offset in pixels, negated on a mirrored probe. | `84:9266`, `84:927F`, `84:9296` |
| Current data bank at the address from entity +$20 | +$06 | 1 | Vertical center offset in pixels, added to half height. | `84:925D` |
| Current data bank at the address from entity +$20 | +$07 | 1 | Half width in pixels used by the left and right edges. | `84:928A`, `84:92A1` |
| Current data bank at the address from entity +$20 | +$08 | 1 | Half height in pixels used to construct the bottom probe. | `84:9261` |
| Scratch direct page at zero | +$00 | 2 | World X during sampling. Reused for the zero-extended slope height or subtrahend at dispatch. | `84:90C5`, `84:90CB`, `84:95EE`, `84:96DD`, `84:973D`, `84:9797`, `84:97E8` |
| Scratch direct page at zero | +$02 | 2 | World Y during sampling. Overwritten with the original foot offset with a zero high byte for the integer correction. | `84:90D8`, `84:90E2`, `84:95F2`, `84:95F4`, `84:9713`, `84:975A`, `84:97AD`, `84:97F6` |
| Scratch direct page at zero | +$06 | 2 | Even byte index inside the scene during mapping. Later stores the base word for rising quarters or the base byte for descending quarters. | `84:918A`, `84:91A9`, `84:978B`, `84:978D`, `84:97DB` |
| Scratch direct page at zero | +$08 | 1 | Bit 7 grants slope eligibility only to the center. Bits 0 through 6 encode extra reach in pixels. | `84:9259`, `84:927B`, `84:95C7`, `84:96D3`, `84:978F`, `84:97DD` |
| Scratch direct page at zero | +$0A | 2 | Integer cell top aligned down to 16 pixels at the actual sampled Y. | `84:90DC`, `84:90E4`, `84:970A`, `84:9756`, `84:97A6`, `84:97F2` |
| Scratch direct page at zero | +$0C | 1 | Horizontal sample u in 1 through 16. It reaches 16 before any shifts. | `84:90EB`, `84:96DA`, `84:9737`, `84:9793`, `84:97E1` |
| Scratch direct page at zero | +$0E | 1 | Vertical sample v in 1 through 16. Center base resampling replaces it with $80. | `84:90F2`, `84:96E4`, `84:973F`, `84:979E`, `84:97EA`, `84:9876` |
| Scratch direct page at zero | +$10 | 3 | Temporary long pointer. Built from immediate words for $7EE800, then rebuilt from $0B92 through $0B94 for the material lookup. Both reads use a byte offset in Y. | `84:916D`, `84:9172`, `84:91A0`, `84:9101`, `84:9106`, `84:9108` |
| Scratch direct page at zero | +$10 | 4 | During dispatch this storage holds two integer words for optional restoration, X then Y. The earlier long pointer no longer occupies this storage. | `84:95F8`, `84:95FC`, `84:930C`, `84:9310` |
| Scratch direct page at zero | +$14 | 2 | The stationary path tests the whole word. The restoration helper reads only the low byte. | `84:91DE`, `84:9308` |
| Scratch direct page at zero | +$18 | 1 | Raw material. Bits 0 through 5 select geometry. Word BIT at $17 puts bit 6 into V for the horizontal adjustment. | `84:95D5`, `84:95D7`, `84:9717`, `84:975E`, `84:97B1`, `84:97FA` |
| Scratch direct page at zero | +$28 | 2 | Even floor table offset from twice the masked material code. | `84:95DF`, `84:95FE` |
| Scratch direct page at zero | +$2C | 2 | Saved entity index for the handler and its caller while X is used for indirect dispatch. | `84:95E1`, `84:95E6`, `84:9605`, `84:9616`, `84:9708` |
| Absolute data bank | $1F1C | 1 | Nonzero selects the six-pixel reach before the +$2F override. Bit 7 additionally enables two post-contact clears. | `84:9247`, `84:994C` |
| Absolute data bank | $0B92 | 3 | Runtime address of the material table. Two word reads copy its address word and bank byte into the long pointer used by the sampler. | `84:90FE`, `84:9103`, `84:9108` |
| Foreground scene grid in WRAM | $7EE800 | 1024 | 32 rows of 32 selector bytes. The index uses five high coordinate bits per axis. A word read is masked to one selector. | `84:916A`, `84:916F`, `84:919D`, `84:91A0`, `84:91A2` |
| Foreground cell words in WRAM | $7E2000 | 2 | Each scene uses a $200-byte stride. The word at the computed offset gives the byte index into the material table. | `84:91A7`, `84:91A9`, `84:90F9`, `84:90FD`, `84:9108` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `84:961E` | `D3 96` | `84` | `84:96D3` | `84:9600` | Floor code 01, H = 16 - (u >> 1). Indexed by twice the six-bit code in bank $84. |
| `84:9620` | `EB 96` | `84` | `84:96EB` | `84:9600` | Floor code 02, H = 8 - (u >> 1). Indexed by twice the six-bit code in bank $84. |
| `84:9622` | `33 97` | `84` | `84:9733` | `84:9600` | Floor code 03, H = 8 + (u >> 1). Indexed by twice the six-bit code in bank $84. |
| `84:9624` | `45 97` | `84` | `84:9745` | `84:9600` | Floor code 04, H = u >> 1. Indexed by twice the six-bit code in bank $84. |
| `84:9626` | `7D 97` | `84` | `84:977D` | `84:9600` | Floor code 05, H = 16 - (u >> 2). Indexed by twice the six-bit code in bank $84. |
| `84:9628` | `81 97` | `84` | `84:9781` | `84:9600` | Floor code 06, H = 12 - (u >> 2). Indexed by twice the six-bit code in bank $84. |
| `84:962A` | `85 97` | `84` | `84:9785` | `84:9600` | Floor code 07, H = 8 - (u >> 2). Indexed by twice the six-bit code in bank $84. |
| `84:962C` | `89 97` | `84` | `84:9789` | `84:9600` | Floor code 08, H = 4 - (u >> 2). Indexed by twice the six-bit code in bank $84. |
| `84:962E` | `CD 97` | `84` | `84:97CD` | `84:9600` | Floor code 09, H = 12 + (u >> 2). Indexed by twice the six-bit code in bank $84. |
| `84:9630` | `D1 97` | `84` | `84:97D1` | `84:9600` | Floor code 0A, H = 8 + (u >> 2). Indexed by twice the six-bit code in bank $84. |
| `84:9632` | `D5 97` | `84` | `84:97D5` | `84:9600` | Floor code 0B, H = 4 + (u >> 2). Indexed by twice the six-bit code in bank $84. |
| `84:9634` | `D9 97` | `84` | `84:97D9` | `84:9600` | Floor code 0C, H = u >> 2. Indexed by twice the six-bit code in bank $84. |
| `84:968A` | `08 99` | `84` | `84:9908` | `84:9600` | Floor code 37. Flat snap then negative half-pixel shift. |
| `84:968C` | `FA 98` | `84` | `84:98FA` | `84:9600` | Floor code 38. Flat snap then positive half-pixel shift. |
| `84:968E` | `16 98` | `84` | `84:9816` | `84:9600` | Floor code 39. Slope base with upper-cell resampling. |
| `84:9690` | `16 98` | `84` | `84:9816` | `84:9600` | Floor code 3A. Second slope base sharing the resampling path. |
| `84:91D6` | `AC 92` | `84` | `84:92AC` | `84:91D5` | Initial horizontal check. |
| `84:91D9` | `ED 91` | `84` | `84:91ED` | `84:91D8` | Select the vertical direction. |
| `84:9273` | `C4 95` | `84` | `84:95C4` | `84:9272` | Center floor probe. |
| `84:9290` | `C4 95` | `84` | `84:95C4` | `84:928F` | Left floor probe. |
| `84:92A7` | `C4 95` | `84` | `84:95C4` | `84:92A6` | Right floor probe. |
| `84:95D1` | `B3 90` | `84` | `84:90B3` | `84:95D0` | Sample the map using signed offsets. |
| `84:90F7` | `6A 91` | `84` | `84:916A` | `84:90F6` | Construct the foreground cell index. |
| `84:960E` | `4C 99` | `84` | `84:994C` | `84:960D` | Conditional post-contact clears. |
| `84:9611` | `08 93` | `84` | `84:9308` | `84:9610` | Optional restoration after a hit. |
| `84:9619` | `08 93` | `84` | `84:9308` | `84:9618` | Optional restoration after a miss. |
| `84:9879` | `E6 95` | `84` | `84:95E6` | `84:9878` | Nested dispatch of the upper material. |
| `84:972C` | `AC 92` | `84` | `84:92AC` | `84:972B` | Recheck horizontal contact after the optional slope shift. |
| `84:9773` | `AC 92` | `84` | `84:92AC` | `84:9772` | Recheck horizontal contact after the optional slope shift. |
| `84:97C6` | `AC 92` | `84` | `84:92AC` | `84:97C5` | Recheck horizontal contact after the optional slope shift. |
| `84:980F` | `AC 92` | `84` | `84:92AC` | `84:980E` | Recheck horizontal contact after the optional slope shift. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:C432` | `034432` | `84:9266`, `84:925D`, `84:928A`, `84:9261` | 1 | 4 | 1 + 1 + 1 + 1 | 4 | Operand `86:0005`, first byte index 50221. Chill Penguin admission. x1-shared-81b536 loads $C42D at $81:B55B and stores it at $81:B55E. Center (0, 2), half extents (14, 17). |
| `86:D798` | `035798` | `84:9266`, `84:925D`, `84:928A`, `84:9261` | 1 | 4 | 1 + 1 + 1 + 1 | 4 | Operand `86:0005`, first byte index 55187. Sigma final fall. x1-actor-65 loads $D793 at $88:CDBD and stores it at $88:CDC0. Center (0, -2), half extents (25, 28). |
| `86:D8A0` | `0358A0` | `84:9266`, `84:925D`, `84:928A`, `84:9261` | 1 | 4 | 1 + 1 + 1 + 1 | 4 | Operand `86:0005`, first byte index 55451. Small health. x1-shared-82e3ff loads $D89B at $82:E36B and stores it at $82:E36E. Center (0, 0), half extents (4, 4). |
| `86:D8AA` | `0358AA` | `84:9266`, `84:925D`, `84:928A`, `84:9261` | 1 | 4 | 1 + 1 + 1 + 1 | 4 | Operand `86:0005`, first byte index 55461. Large health. x1-shared-82e3ff loads $D8A5 at $82:E362 and stores it at $82:E36E. Center (0, 0), half extents (6, 6). |
| `86:D8C2` | `0358C2` | `84:9266`, `84:925D`, `84:928A`, `84:9261` | 1 | 4 | 1 + 1 + 1 + 1 | 4 | Operand `86:0005`, first byte index 55485. Sub-tank. x1-shared-81e4cd loads $D8BD at $81:E4EC and stores it at $81:E4EF. Center (0, 0), half extents (6, 8). |
| `86:DAA8` | `035AA8` | `84:9266`, `84:925D`, `84:928A`, `84:9261` | 1 | 4 | 1 + 1 + 1 + 1 | 4 | Operand `86:0005`, first byte index 55971. Heart Tank. x1-shared-81e998 loads $DAA3 at $81:E9BB and stores it at $81:E9BE. Center (0, 0), half extents (6, 8). |
| `86:DB53` | `035B53` | `84:9266`, `84:925D`, `84:928A`, `84:9261` | 1 | 4 | 1 + 1 + 1 + 1 | 4 | Operand `86:0005`, first byte index 56142. RT-55J room falling piece. x1-event-1d loads $DB4E at $87:EF3B and stores it at $87:EF3E. Center (0, 0), half extents (15, 15). |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 84:91CE

Shared collision entry after the REP #$30 and direct-page setup in either wrapper.

```asm
; Source    M   X   Instruction       Interpretation
84:91CE  16  16   LDA $2B,X         ; X identifies the entity. The wrappers have moved the entity direct-page address into X and set D to zero.
84:91D0  16  16   AND #$FF00        ; Preserve the high byte of the word while clearing previous contact bits at +$2B.
84:91D3  16  16   STA $2B,X
84:91D5  16  16   JSR $92AC         ; Resolve horizontal movement first. The return at $9305 selects 16-bit A and indexes.
84:91D8  16  16   JSR $91ED         ; Route vertical contact using integer Y and the prior comparison word.
84:91DB  16  16   PLD
84:91DC  16  16   PLP               ; Restore caller status. The following return belongs to the caller mode.
```

### 84:91ED

Branch to a floor or ceiling probe from the 16-bit vertical comparison.

```asm
; Source    M   X   Instruction       Interpretation
84:91ED  16  16   LDA $08,X
84:91EF  16  16   CMP $24,X         ; Compare integer Y with +$24, ignoring the fractional coordinate.
84:91F1  16  16   BEQ $84:91E5      ; Equal integer positions use the separate +$1C test.
84:91F3  16  16   BPL $84:9242      ; For unequal words take the floor path when the subtraction has N clear. N set falls through to ceiling checks at $91F5.
```

### 84:91E5

Select a vertical direction on equal integer positions.

```asm
; Source    M   X   Instruction       Interpretation
84:91E5  16  16   LDA $1C,X         ; Read the whole +$1C word while M is still 16.
84:91E7  16  16   BEQ $84:91DE      ; Zero tests scratch $14.
84:91E9  16  16   BPL $84:91F5      ; A nonzero word with bit 15 clear selects ceiling probes.
84:91EB  16  16   BRA $84:9242      ; Bit 15 set selects floor probes.
```

### 84:91DE

Zero movement fallback.

```asm
; Source    M   X   Instruction       Interpretation
84:91DE  16  16   LDA $14
84:91E0  16  16   BEQ $84:9242      ; The ordinary zero scratch word selects the floor even at rest.
84:91E2  16  16   SEP #$30          ; The other path changes both widths before the long return. Its caller contract is unresolved.
84:91E4   8   8   RTL
```

### 84:9242

Probe the center, then the left and right edges in that order.

```asm
; Source    M   X   Instruction       Interpretation
84:9242  16  16   SEP #$20          ; Only A narrows. The immediate LDY instructions use two-byte operands.
84:9244   8  16   LDY #$0004        ; Start with four pixels of extra depth.
84:9247   8  16   LDA $1F1C
84:924A   8  16   BEQ $84:924F      ; A nonzero $1F1C selects six pixels.
84:924C   8  16   LDY #$0006
84:924F   8  16   LDA $2F,X
84:9251   8  16   BEQ $84:9256      ; A nonzero +$2F overrides either choice and reduces reach to zero.
84:9253   8  16   LDY #$0000
84:9256   8  16   TYA
84:9257   8  16   ORA #$80          ; Set bit 7 for the center and keep the reach in the low bits.
84:9259   8  16   STA $08
84:925B   8  16   LDY $20,X         ; Load the probe shape address from the entity. Absolute indexed reads use the current data bank.
84:925D   8  16   LDA $0006,Y
84:9260   8  16   CLC
84:9261   8  16   ADC $0008,Y
84:9264   8  16   STA $2A,X         ; Foot offset is shape byte 6 plus byte 8, before extra reach.
84:9266   8  16   LDA $0005,Y
84:9269   8  16   BIT $11,X
84:926B   8  16   BVC $84:9270      ; BIT copies entity flag bit 6 to V. Negate the shape X center only when that bit is set.
84:926D   8  16   EOR #$FF
84:926F   8  16   INC A
84:9270   8  16   STA $29,X         ; Save the signed horizontal offset for the center.
84:9272   8  16   JSR $95C4         ; Sample and dispatch the center.
84:9275   8  16   BNE $84:92A9      ; A successful ordinary center check skips both edges.
84:9277   8  16   LDA $08
84:9279   8  16   AND #$7F          ; Strip center eligibility before the remaining checks. Keep the depth.
84:927B   8  16   STA $08
84:927D   8  16   LDY $20,X
84:927F   8  16   LDA $0005,Y
84:9282   8  16   BIT $11,X
84:9284   8  16   BVC $84:9289      ; Apply the same orientation to the center before subtracting the half width.
84:9286   8  16   EOR #$FF
84:9288   8  16   INC A
84:9289   8  16   SEC
84:928A   8  16   SBC $0007,Y
84:928D   8  16   STA $29,X         ; Use the left offset first regardless of orientation.
84:928F   8  16   JSR $95C4         ; Check the left edge.
84:9292   8  16   BNE $84:92A9      ; Skip the right edge on an ordinary hit.
84:9294   8  16   LDY $20,X
84:9296   8  16   LDA $0005,Y
84:9299   8  16   BIT $11,X
84:929B   8  16   BVC $84:92A0
84:929D   8  16   EOR #$FF          ; Negate the center on the mirrored path.
84:929F   8  16   INC A
84:92A0   8  16   CLC
84:92A1   8  16   ADC $0007,Y
84:92A4   8  16   STA $29,X         ; The right edge uses the oriented center plus the half width.
84:92A6   8  16   JSR $95C4         ; Last floor attempt. The dispatcher publishes contact bit 2.
84:92A9   8  16   REP #$30          ; Both A and indexes return to 16 bits.
84:92AB  16  16   RTS
```

### 84:90B3

Convert signed offsets to a cell index and obtain a material byte for the floor caller.

```asm
; Source    M   X   Instruction       Interpretation
84:90B3   8  16   PHD
84:90B4   8  16   PHX               ; Preserve the 16-bit entity index. The floor caller supplies M8 and X16.
84:90B5   8  16   PHP
84:90B6   8  16   SEP #$20
84:90B8   8  16   REP #$10
84:90BA   8  16   STZ $01
84:90BC   8  16   LDA $29,X
84:90BE   8  16   BPL $84:90C2      ; Negative X offsets extend through $01 = $FF.
84:90C0   8  16   DEC $01
84:90C2   8  16   CLC
84:90C3   8  16   ADC $05,X
84:90C5   8  16   STA $00           ; The low-byte addition supplies carry for the high byte at $90C9.
84:90C7   8  16   LDA $06,X
84:90C9   8  16   ADC $01
84:90CB   8  16   STA $01
84:90CD   8  16   STZ $03
84:90CF   8  16   LDA $2A,X
84:90D1   8  16   BPL $84:90D5      ; Negative Y offsets extend through $03 = $FF.
84:90D3   8  16   DEC $03
84:90D5   8  16   CLC
84:90D6   8  16   ADC $08,X
84:90D8   8  16   STA $02           ; Store the low byte of the world probe Y.
84:90DA   8  16   AND #$F0
84:90DC   8  16   STA $0A           ; Clear the low nibble for the 16-pixel cell origin. AND preserves carry.
84:90DE   8  16   LDA $09,X
84:90E0   8  16   ADC $03
84:90E2   8  16   STA $03
84:90E4   8  16   STA $0B           ; High byte of the sampled cell top.
84:90E6   8  16   LDA $00
84:90E8   8  16   AND #$0F
84:90EA   8  16   INC A
84:90EB   8  16   STA $0C           ; Store u = (worldX & 15) + 1, from 1 through 16.
84:90ED   8  16   LDA $02
84:90EF   8  16   AND #$0F
84:90F1   8  16   INC A
84:90F2   8  16   STA $0E           ; Store v = (worldY & 15) + 1, from 1 through 16.
84:90F4   8  16   REP #$20
84:90F6  16  16   JSR $916A         ; Both widths are 16 for the spatial index helper.
84:90F9  16  16   LDA $7E2000,X     ; Read a little-endian cell word at $7E2000 plus the computed byte offset.
84:90FD  16  16   TAY
84:90FE  16  16   LDA $0B92
84:9101  16  16   STA $10           ; Start rebuilding the material pointer from $0B92 through $0B94.
84:9103  16  16   LDA $0B94
84:9106  16  16   STA $12           ; The low byte of this word supplies the bank. The following direct-page long operand uses only three pointer bytes.
84:9108  16  16   LDA [$10],Y       ; Use the cell word in Y as the byte offset, with no extra scale.
84:910A  16  16   AND #$00FF        ; Discard the high byte of the indexed read.
84:910D  16  16   PLP               ; Restore M8 and X16 for this caller.
```

### 84:910E

Complete the sampler return under the restored floor-caller widths.

```asm
; Source    M   X   Instruction       Interpretation
84:910E   8  16   PLX               ; Restore entity X after using it as a byte offset.
84:910F   8  16   PLD               ; Restore the saved direct page.
84:9110   8  16   RTS
```

### 84:916A

Index the foreground scene grid and its 16 by 16 cells.

```asm
; Source    M   X   Instruction       Interpretation
84:916A  16  16   LDA #$E800
84:916D  16  16   STA $10           ; Build the low word of the direct-page long pointer.
84:916F  16  16   LDA #$007E
84:9172  16  16   STA $12           ; Set bank $7E, giving $7EE800 for this entry.
84:9174  16  16   LDA $02
84:9176  16  16   AND #$00F0
84:9179  16  16   ASL A
84:917A  16  16   STA $04           ; Each row of 16 cell words occupies 32 bytes.
84:917C  16  16   LDA $00
84:917E  16  16   AND #$00FF
84:9181  16  16   LSR A
84:9182  16  16   LSR A
84:9183  16  16   LSR A
84:9184  16  16   AND #$FFFE        ; The three shifts and mask give twice the cell column within this scene.
84:9187  16  16   CLC
84:9188  16  16   ADC $04
84:918A  16  16   STA $06           ; Save the even local byte offset, from 0 through $1FE.
84:918C  16  16   LDA $00
84:918E  16  16   XBA
84:918F  16  16   AND #$001F
84:9192  16  16   STA $04           ; Scene column uses bits 8 through 12 of world X.
84:9194  16  16   LDA $02
84:9196  16  16   AND #$1F00
84:9199  16  16   LSR A
84:919A  16  16   LSR A
84:919B  16  16   LSR A
84:919C  16  16   CLC
84:919D  16  16   ADC $04           ; Scene row times 32 plus column gives an index from 0 through 1023.
84:919F  16  16   TAY
84:91A0  16  16   LDA [$10],Y       ; Read from [$10],Y. Only the low byte of this word is a scene selector.
84:91A2  16  16   AND #$00FF
84:91A5  16  16   TAY
84:91A6  16  16   XBA
84:91A7  16  16   ASL A             ; XBA followed by ASL scales the selector by $200 bytes in 16-bit arithmetic.
84:91A8  16  16   CLC
84:91A9  16  16   ADC $06           ; CLC before ADC discards any overflow from the shift.
84:91AB  16  16   TAX               ; Return the resulting byte offset in X for $90F9.
84:91AC  16  16   RTS
```

### 84:95C4

Sample the extended foot, then restore the original foot offset before dispatch.

```asm
; Source    M   X   Instruction       Interpretation
84:95C4   8  16   LDA $2A,X
84:95C6   8  16   PHA               ; Save the unextended byte on the stack.
84:95C7   8  16   LDA $08
84:95C9   8  16   AND #$7F
84:95CB   8  16   CLC
84:95CC   8  16   ADC $2A,X
84:95CE   8  16   STA $2A,X         ; Add only the low seven reach bits to the signed sample offset.
84:95D0   8  16   JSR $90B3         ; Return the raw collision byte through A.
84:95D3   8  16   STA $2E,X         ; Record the raw sample on the entity even before a handler accepts it.
84:95D5   8  16   STA $18           ; Preserve both attribute bits in scratch.
84:95D7   8  16   AND #$3F          ; Mask to 64 materials. ASL doubles the code for two-byte entries.
84:95D9   8  16   ASL A
84:95DA   8  16   XBA
84:95DB   8  16   LDA #$00          ; Clear the hidden accumulator byte via the two XBA instructions before the 16-bit transfer.
84:95DD   8  16   XBA
84:95DE   8  16   TAY
84:95DF   8  16   STY $28           ; Save an even byte index in the range $00 through $7E.
84:95E1   8  16   STX $2C           ; Keep the entity index while X is reused by the indirect call.
84:95E3   8  16   PLA
84:95E4   8  16   STA $2A,X         ; Restore the original foot offset. Reach has already affected the sampled tile.
```

### 84:95E6

Dispatch either the first sample or a resampled center cell.

```asm
; Source    M   X   Instruction       Interpretation
84:95E6   8  16   LDX $2C           ; The nested path from $9878 enters here after installing a different table index.
84:95E8   8  16   LDA #$FB
84:95EA   8  16   AND $2B,X
84:95EC   8  16   STA $2B,X         ; Clear contact bit 2 for this attempt and preserve other bits.
84:95EE   8  16   STZ $01           ; Zero the high byte for the later height term at $00.
84:95F0   8  16   LDA $2A,X
84:95F2   8  16   STA $02           ; Copy the unextended foot offset to $02. The next store zero extends it for the height calculation.
84:95F4   8  16   STZ $03
84:95F6   8  16   LDY $05,X
84:95F8   8  16   STY $10           ; Save the current integer X in scratch previously used for the material pointer.
84:95FA   8  16   LDY $08,X
84:95FC   8  16   STY $12           ; Save the current integer Y. A nested attempt replaces this snapshot.
84:95FE   8  16   LDX $28           ; Set X to the byte offset in the floor directory.
84:9600   8  16   JSR ($961C,X)     ; Program-bank indexed indirect call through 64 little-endian words at $84961C.
84:9603   8  16   BEQ $84:9616      ; A handler returning Z set bypasses contact publication.
84:9605   8  16   LDX $2C
84:9607   8  16   LDA #$04
84:9609   8  16   ORA $2B,X
84:960B   8  16   STA $2B,X         ; Set bit 2 on the entity after a successful handler.
84:960D   8  16   JSR $994C         ; Run the conditional clearing of two absolute bytes.
84:9610   8  16   JSR $9308         ; Apply optional restoration before forcing a nonzero return.
84:9613   8  16   LDA #$01          ; Explicit success lets the caller skip subsequent probes.
84:9615   8  16   RTS
```

### 84:9616

Return from a rejected material.

```asm
; Source    M   X   Instruction       Interpretation
84:9616   8  16   LDX $2C           ; Restore X even when the handler left the table offset there.
84:9618   8  16   JSR $9308         ; The ordinary $14 = 0 path returns Z set from $9308. There is no unconditional load of zero after this call.
84:961B   8  16   RTS
```

### 84:9308

Optionally restore the integer coordinate words.

```asm
; Source    M   X   Instruction       Interpretation
84:9308   8  16   LDA $14
84:930A   8  16   BEQ $84:9314      ; When $14 is zero retain changes and return with Z set.
84:930C   8  16   LDY $10
84:930E   8  16   STY $05,X         ; Write the saved integer X. The fraction at +$04 is outside this store.
84:9310   8  16   LDY $12
84:9312   8  16   STY $08,X         ; Write the saved integer Y. This path leaves flags from the preceding LDY.
84:9314   8  16   RTS
```

### 84:994C

Conditional post-contact side effects.

```asm
; Source    M   X   Instruction       Interpretation
84:994C   8  16   LDA $1F1C
84:994F   8  16   BPL $84:9957      ; Skip the two stores when bit 7 of $1F1C is clear.
84:9951   8  16   STZ $0C21         ; Clear one byte at $0C21.
84:9954   8  16   STZ $0C22         ; Clear the adjacent byte at $0C22. Their wider gameplay purpose was not established.
84:9957   8  16   RTS
```

### 84:96D3

Rising half slope code 01.

```asm
; Source    M   X   Instruction       Interpretation
84:96D3   8  16   LDA $08
84:96D5   8  16   BMI $84:96DA      ; Only a center sample can take the height path.
84:96D7   8  16   JMP $977A         ; Reject an edge through the common zero return.
```

### 84:96DA

Compare half rise 01 with penetration.

```asm
; Source    M   X   Instruction       Interpretation
84:96DA   8  16   LDA $0C
84:96DC   8  16   LSR A             ; Unsigned shift computes u divided by two with truncation.
84:96DD   8  16   STA $00           ; Keep the subtrahend for the common height calculation.
84:96DF   8  16   LDA #$10
84:96E1   8  16   SEC
84:96E2   8  16   SBC $00           ; H = 16 minus the saved subtrahend.
84:96E4   8  16   CMP $0E
84:96E6   8  16   BCC $84:9706      ; BCC means H < v. Equality is a miss.
84:96E8   8  16   JMP $977A         ; No contact on or above the threshold.
```

### 84:96EB

Rising half slope code 02.

```asm
; Source    M   X   Instruction       Interpretation
84:96EB   8  16   LDA $08
84:96ED   8  16   BMI $84:96F2      ; Only a center sample can take the height path.
84:96EF   8  16   JMP $977A         ; Reject an edge through the common zero return.
```

### 84:96F2

Compare half rise 02 with penetration.

```asm
; Source    M   X   Instruction       Interpretation
84:96F2   8  16   LDA $0C
84:96F4   8  16   LSR A             ; Unsigned shift computes u divided by two with truncation.
84:96F5   8  16   CLC
84:96F6   8  16   ADC #$08          ; Increase the subtrahend by eight for the upper segment.
84:96F8   8  16   STA $00           ; Keep the subtrahend for the common height calculation.
84:96FA   8  16   LDA #$10
84:96FC   8  16   SEC
84:96FD   8  16   SBC $00           ; H = 16 minus the saved subtrahend.
84:96FF   8  16   CMP $0E
84:9701   8  16   BCC $84:9706      ; BCC means H < v. Equality is a miss.
84:9703   8  16   JMP $977A         ; No contact on or above the threshold.
```

### 84:9706

Snap the rising half slopes and optionally displace X to the left.

```asm
; Source    M   X   Instruction       Interpretation
84:9706   8  16   REP #$21          ; Clear M and carry together. The next addition starts with no carry.
84:9708  16  16   LDX $2C
84:970A  16  16   LDA $0A
84:970C  16  16   ADC #$000F        ; Start with cellTop + 15. Both subtractions below have an explicit SEC.
84:970F  16  16   SEC
84:9710  16  16   SBC $00
84:9712  16  16   SEC
84:9713  16  16   SBC $02
84:9715  16  16   STA $08,X         ; Integer Y = cellTop + H - 1 - footOffset. Leave the fraction at +$07 intact.
84:9717  16  16   BIT $17           ; A 16-bit BIT at $17 copies bit 6 of the high byte $18 into V.
84:9719  16  16   BVC $84:972E      ; Skip displacement for an unflagged material.
84:971B  16  16   LDA $04,X
84:971D  16  16   CLC
84:971E  16  16   ADC #$FEE0        ; Add the low 16 bits of -$0120 in units of 1/256 pixel.
84:9721  16  16   STA $04,X         ; Update the fractional and low integer bytes of X.
84:9723  16  16   SEP #$20
84:9725   8  16   LDA $06,X
84:9727   8  16   ADC #$FF          ; Sign-extend through the high byte, including carry from the low word.
84:9729   8  16   STA $06,X         ; Finish the -1.125 pixel request before any horizontal correction.
84:972B   8  16   JSR $92AC         ; Check horizontal collision again. $9305 restores both widths to 16.
```

### 84:972E

Return a successful rising half slope.

```asm
; Source    M   X   Instruction       Interpretation
84:972E  16  16   SEP #$20          ; Both the direct branch and the side check arrive with a 16-bit accumulator. Narrow it before returning one.
84:9730   8  16   LDA #$01
84:9732   8  16   RTS
```

### 84:9733

Descending half slope for code $03.

```asm
; Source    M   X   Instruction       Interpretation
84:9733   8  16   LDA $08
84:9735   8  16   BPL $84:977A      ; Edges fail the center test.
84:9737   8  16   LDA $0C
84:9739   8  16   LSR A
84:973A   8  16   CLC
84:973B   8  16   ADC #$08          ; H = 8 + (u >> 1).
84:973D   8  16   STA $00           ; Keep H in $00 for the snap.
84:973F   8  16   CMP $0E
84:9741   8  16   BCS $84:977A      ; Reject H >= v. At u = 16 the height is 16, which no normal v exceeds.
84:9743   8  16   BRA $84:9752      ; Use the shared descending calculation.
```

### 84:9745

Descending half slope for code $04.

```asm
; Source    M   X   Instruction       Interpretation
84:9745   8  16   LDA $08
84:9747   8  16   BPL $84:977A      ; Only the center proceeds.
84:9749   8  16   LDA $0C
84:974B   8  16   LSR A
84:974C   8  16   STA $00           ; Store H = u >> 1.
84:974E   8  16   CMP $0E
84:9750   8  16   BCS $84:977A      ; Reject H >= v, including equality.
```

### 84:9752

Resolve descending half slopes and optionally displace X to the right.

```asm
; Source    M   X   Instruction       Interpretation
84:9752   8  16   REP #$21          ; Clear carry and select a 16-bit accumulator.
84:9754  16  16   LDX $2C
84:9756  16  16   LDA $0A
84:9758  16  16   ADC $00           ; Add H to the aligned cell top.
84:975A  16  16   SBC $02           ; SBC consumes carry from ADC. Without a wrap at $FFFF it subtracts the foot offset and one extra pixel.
84:975C  16  16   STA $08,X         ; Write only the integer Y word.
84:975E  16  16   BIT $17
84:9760  16  16   BVC $84:9775      ; BIT $17 in word mode tests material bit 6 through V. Skip the shift when clear.
84:9762  16  16   LDA $04,X
84:9764  16  16   CLC
84:9765  16  16   ADC #$0120        ; Add $0120 to the low fixed-point word for a +1.125 pixel request.
84:9768  16  16   STA $04,X         ; Store the low word including fraction.
84:976A  16  16   SEP #$20
84:976C   8  16   LDA $06,X
84:976E   8  16   ADC #$00
84:9770   8  16   STA $06,X         ; Propagate carry into the most significant X byte.
84:9772   8  16   JSR $92AC         ; Recheck the horizontal side after the shift.
```

### 84:9775

Return a successful descending half slope.

```asm
; Source    M   X   Instruction       Interpretation
84:9775  16  16   SEP #$20          ; Restore M8 for the dispatcher and return one.
84:9777   8  16   LDA #$01
84:9779   8  16   RTS
```

### 84:977A

Shared rejection.

```asm
; Source    M   X   Instruction       Interpretation
84:977A   8  16   LDA #$00          ; Return zero with Z set, without snapping the entity.
84:977C   8  16   RTS
```

### 84:977D

Quarter slope segment 05.

```asm
; Source    M   X   Instruction       Interpretation
84:977D   8  16   LDA #$10          ; Select base 16 for material code 05.
84:977F   8  16   BRA $84:978B      ; Share the center check and height computation with the other segments.
```

### 84:9781

Quarter slope segment 06.

```asm
; Source    M   X   Instruction       Interpretation
84:9781   8  16   LDA #$0C          ; Select base 12 for material code 06.
84:9783   8  16   BRA $84:978B      ; Share the center check and height computation with the other segments.
```

### 84:9785

Quarter slope segment 07.

```asm
; Source    M   X   Instruction       Interpretation
84:9785   8  16   LDA #$08          ; Select base 8 for material code 07.
84:9787   8  16   BRA $84:978B      ; Share the center check and height computation with the other segments.
```

### 84:9789

Quarter slope segment 08.

```asm
; Source    M   X   Instruction       Interpretation
84:9789   8  16   LDA #$04          ; Select base 4 for material code 08.
```

### 84:97CD

Quarter slope segment 09.

```asm
; Source    M   X   Instruction       Interpretation
84:97CD   8  16   LDA #$0C          ; Select base 12 for material code 09.
84:97CF   8  16   BRA $84:97DB      ; Share the center check and height computation with the other segments.
```

### 84:97D1

Quarter slope segment 0A.

```asm
; Source    M   X   Instruction       Interpretation
84:97D1   8  16   LDA #$08          ; Select base 8 for material code 0A.
84:97D3   8  16   BRA $84:97DB      ; Share the center check and height computation with the other segments.
```

### 84:97D5

Quarter slope segment 0B.

```asm
; Source    M   X   Instruction       Interpretation
84:97D5   8  16   LDA #$04          ; Select base 4 for material code 0B.
84:97D7   8  16   BRA $84:97DB      ; Share the center check and height computation with the other segments.
```

### 84:97D9

Quarter slope segment 0C.

```asm
; Source    M   X   Instruction       Interpretation
84:97D9   8  16   LDA #$00          ; Select base 0 for material code 0C.
```

### 84:978B

Rising quarter slope admission for codes $05 through $08.

```asm
; Source    M   X   Instruction       Interpretation
84:978B   8  16   STA $06           ; Store the selected segment base.
84:978D   8  16   STZ $07           ; Zero-extend the base for the later 16-bit addition.
84:978F   8  16   LDA $08
84:9791   8  16   BPL $84:977A      ; Reject either edge.
84:9793   8  16   LDA $0C
84:9795   8  16   LSR A
84:9796   8  16   LSR A
84:9797   8  16   STA $00           ; Two shifts produce t = u >> 2. The final pixel reaches four.
84:9799   8  16   LDA $06
84:979B   8  16   SEC
84:979C   8  16   SBC $00           ; H = base - t.
84:979E   8  16   CMP $0E
84:97A0   8  16   BCS $84:977A      ; Reject H >= v.
```

### 84:97A2

Snap the rising quarter slope and apply any left displacement.

```asm
; Source    M   X   Instruction       Interpretation
84:97A2   8  16   REP #$21          ; Clear carry and select word arithmetic.
84:97A4  16  16   LDX $2C
84:97A6  16  16   LDA $0A
84:97A8  16  16   ADC $06           ; Add the segment base to the cell top.
84:97AA  16  16   SBC $00           ; Use carry from ADC for the subtraction of t. When the sum fits, SBC supplies the extra minus one.
84:97AC  16  16   SEC               ; Reset carry so the final subtraction takes only the original foot offset.
84:97AD  16  16   SBC $02
84:97AF  16  16   STA $08,X         ; Update integer Y and preserve the fraction.
84:97B1  16  16   BIT $17
84:97B3  16  16   BVC $84:97C8      ; Skip the shift if raw material bit 6 is clear.
84:97B5  16  16   LDA $04,X
84:97B7  16  16   CLC
84:97B8  16  16   ADC #$FF00        ; Add -$0100 in the low word for a one-pixel left request.
84:97BB  16  16   STA $04,X         ; Store the low two X bytes.
84:97BD  16  16   SEP #$20
84:97BF   8  16   LDA $06,X
84:97C1   8  16   ADC #$FF
84:97C3   8  16   STA $06,X         ; Write the sign extension with propagated carry.
84:97C5   8  16   JSR $92AC         ; Check horizontal contact again after displacement.
```

### 84:97C8

Return a successful rising quarter slope.

```asm
; Source    M   X   Instruction       Interpretation
84:97C8  16  16   SEP #$20          ; Restore M8 and return one.
84:97CA   8  16   LDA #$01
84:97CC   8  16   RTS
```

### 84:97DB

Descending quarter slope admission for codes $09 through $0C.

```asm
; Source    M   X   Instruction       Interpretation
84:97DB   8  16   STA $06           ; Store the selected base byte.
84:97DD   8  16   LDA $08
84:97DF   8  16   BPL $84:977A      ; Reject an edge.
84:97E1   8  16   LDA $0C
84:97E3   8  16   LSR A
84:97E4   8  16   LSR A
84:97E5   8  16   CLC
84:97E6   8  16   ADC $06           ; H = base + (u >> 2).
84:97E8   8  16   STA $00           ; Save H for the shared snap.
84:97EA   8  16   CMP $0E
84:97EC   8  16   BCS $84:977A      ; Reject H >= v.
```

### 84:97EE

Snap the descending quarter slope and apply any right displacement.

```asm
; Source    M   X   Instruction       Interpretation
84:97EE   8  16   REP #$21          ; Clear carry before adding H to the cell top.
84:97F0  16  16   LDX $2C
84:97F2  16  16   LDA $0A
84:97F4  16  16   ADC $00
84:97F6  16  16   SBC $02           ; Consume the carry from ADC. A nonwrapping addition leads to subtraction of footOffset + 1.
84:97F8  16  16   STA $08,X         ; Update only integer Y.
84:97FA  16  16   BIT $17
84:97FC  16  16   BVC $84:9811      ; Skip the shift if material bit 6 is clear.
84:97FE  16  16   LDA $04,X
84:9800  16  16   CLC
84:9801  16  16   ADC #$0100        ; Add $0100 for a one-pixel right request.
84:9804  16  16   STA $04,X         ; Store the low two X bytes.
84:9806  16  16   SEP #$20
84:9808   8  16   LDA $06,X
84:980A   8  16   ADC #$00
84:980C   8  16   STA $06,X         ; Write back the high byte with propagated carry.
84:980E   8  16   JSR $92AC         ; Check horizontal contact again after displacement.
```

### 84:9811

Return a successful descending quarter slope.

```asm
; Source    M   X   Instruction       Interpretation
84:9811  16  16   SEP #$20          ; Restore M8 and return one.
84:9813   8  16   LDA #$01
84:9815   8  16   RTS
```

### 84:9874

Center continuation of the $39 and $3A base handlers after the upper cell has been sampled.

```asm
; Source    M   X   Instruction       Interpretation
84:9874   8  16   LDA #$80
84:9876   8  16   STA $0E           ; Replace normal local Y with $80, larger than all twelve slope thresholds.
84:9878   8  16   JSR $95E6         ; Redispatch using the new index through $95E6, bypassing the initial reach addition and sampler. The center bit remains set.
84:987B   8  16   LDA #$01          ; Force one even if the inner handler rejected the upper material. A successful inner handler and its outer caller both run the contact publication path.
84:987D   8  16   RTS
```

## Sources

- `MegaEDXCore/Research/mmx1-slope-contact.json`
- `docs/parity/penguin-stage-begin/slope-fix/README.md`
- `XSharpShared/Engine/Collision/SnesSlopeSurface.cs`
- `XSharp/Engine/Entities/PlayerSlopeContact.cs`
- `tools/parity/test_x1_actor_terrain.py`
- `XSharp/Engine/Entities/Items/Item.cs`

## Open questions

- Static instruction and table review only. No live trajectories or full-controller equivalence were measured. The arithmetic descriptions assume native binary mode and ordinary in-range world coordinates.
- The $91DE exceptional exit with nonzero scratch $14 and the upstream writers of +$1C, +$2F and $1F1C need caller-specific review. Do not generalize the ordinary miss condition to a path that restores coordinates.
- The slope-base setup and edge paths at $9816 through $9873, plus the flat and conveyor handlers and horizontal recheck, are treated separately in x1_world-5. The valid stage combinations for stacked bases or a nonslope upper cell were not established.
- The managed TrySampleSlope also checks the absolute correction against reach. The reviewed native slope branches test penetration directly. Test deep overlap, flagged slopes, stationary probes and base-to-slope seams before inferring a gameplay difference.
- The command python -B tools/parity/test_x1_actor_terrain.py --replay runs ten controller cases. Each row requires a ROM-selected word store at +$20 and all listed byte reads through Y in one scenario and slot, possibly over multiple visits. Writes by test setup or a restored pointer invalidate the source. The fast empty-cell controls supply the pointer explicitly and add no bytes to the intervals. Reach in a controller test does not establish natural occurrence at a particular clock.
- ProbeRecoveryTerrain in Item.cs builds a zero-centered box with the small or large health radius. The life at $D8B3 is already covered in x1-drop-motion, center (1, -2) with half extents (6, 9). Test that profile independently of its combat rectangle. The two permanent tanks use the same terrain bounds in the trials. The side inset is outside these floor reads.
