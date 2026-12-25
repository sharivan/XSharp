# X2 — Spin Wheel ground probes and the reference height at a ledge

In the X2 USA ordinary weapon pass, the scheduler copies the integer coordinates to slot +$22 and +$24 before dispatch. Rolling sets +$2F to zero. With $1F2E clear the bottom probes then sample four pixels beyond the eight-pixel foot. Falling sets +$2F to one and probes the foot itself. Only the center probe carries the slope enable bit. Slopes $01 through $0C require a one-based local Y strictly greater than their threshold. The integer snap leaves the Y fraction intact. Material dispatch uses the low six bits of the sampled byte, but the full byte remains in the slot. On loss of support without a wall, the wheel sets its upward velocity from the saved integer Y minus the current integer Y, scaled by 256 with byte wrap. X2SpinWheelWeapon.Resolve supplies requested.Y.Floor() as ReferenceY, which can differ from the saved pre-motion Y. The alternative dispatch entry skips the coordinate copy. This is a static comparison, with no original-game trace.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Weapon slot, direct page | +$00 | 1 | Slot activity. Zero is skipped by both scans. Only a negative value dispatches in the alternate scan. | `00:D0A8`, `00:D0CA`, `00:D0CE` |
| Weapon slot, direct page | +$0A | 1 | Weapon ID. The ordinary wheel is $0A. Its index is doubled for the word table. | `00:D100`, `00:D102`, `00:D104` |
| Weapon slot, direct page | +$22 | 2 | Integer X snapshot before ordinary dispatch, in pixels. | `00:D0F4` |
| Weapon slot, direct page | +$24 | 2 | Integer Y snapshot before ordinary dispatch, in pixels. The alternate entry skips the store. | `00:D0F8`, `07:8689` |
| Weapon slot, direct page | +$1C | 2 | Signed upward velocity with eight fractional bits. On support loss only the wrapped low byte of saved Y minus current Y survives as the integer component. | `07:8682`, `07:8684`, `07:8692` |
| Weapon slot, direct page | +$20 | 2 | Descriptor address in the assumed $06 data bank. A zero word bypasses the service before it clears contact bits. | `07:84DF`, `08:CD62`, `08:CDFB` |
| Weapon slot, direct page | +$2F | 1 | Zero permits the extra floor search distance. Nonzero suppresses it. The ordinary solid handler clears the mode on contact. | `07:859E`, `07:8672`, `08:CDEF`, `08:D265` |
| Global low RAM | $1F2E | 1 | Shared collision mode. A nonzero value selects six instead of four extra pixels unless the slot overrides the distance. | `00:CF12`, `00:CF1E`, `08:CDE7` |
| Weapon slot indexed by X | +$05 | 2 | Integer X in pixels. The lookup adds signed +$29 without the fraction at +$04. | `08:CB7F`, `08:CB83`, `08:D184`, `08:CEAE` |
| Weapon slot indexed by X | +$08 | 2 | Integer Y in pixels. This is compared to the previous sample and adjusted by contact handlers. Fractional +$07 is separate. | `08:CD8D`, `08:CB92`, `08:CB9A`, `08:D188`, `08:CEB2`, `08:D261`, `08:D2AC`, `08:D313`, `08:D386`, `08:D3F1` |
| Weapon slot indexed by X | +$29 | 1 | Signed horizontal probe displacement in pixels. The wheel's bottom probes use 0, -8, then +8. | `08:CE10`, `08:CE2D`, `08:CE44`, `08:CB78` |
| Weapon slot indexed by X | +$2A | 1 | Signed vertical probe displacement. Base +8 is temporarily extended for material lookup only. | `08:CE04`, `08:D158`, `08:CB8B`, `08:D16E` |
| Weapon slot indexed by X | +$2B | 1 | Bits 0 and 1 denote side contact and bit 2 denotes floor contact. The entry masks the word to preserve adjacent +$2C. | `08:CD6E`, `08:CD73`, `08:D176`, `08:D199`, `07:8678`, `07:867A`, `07:867E` |
| Weapon slot indexed by X | +$2E | 1 | Raw last vertical material sampled. Each attempted bottom probe replaces it before masking for dispatch. | `08:D15D`, `08:D161` |
| Descriptor at DB:$B754 | +$05 | 4 | Signed X and Y center offsets followed by horizontal and vertical half-extents in pixels. The wheel uses 0, 0, 8 and 8. | `08:CDFD`, `08:CE01`, `08:CE06`, `08:CE2A`, `08:CE41` |
| Service scratch, D = 0 | $08 | 1 | Bit 7 enables center slope tests. Bits 0 through 6 hold additional search depth in pixels. | `08:CDF9`, `08:CE1B`, `08:D151`, `08:D153`, `08:D256`, `08:D26A`, `08:D282`, `08:D2EA`, `08:D2FC`, `08:D366`, `08:D3D6` |
| Service scratch, D = 0 | $02 | 2 | First the two-byte sample Y, then the signed geometric foot offset without the extra search depth. | `08:CB94`, `08:CB9E`, `08:D17A`, `08:D17E`, `08:D182` |
| Service scratch, D = 0 | $0A | 2 | Y pixel coordinate of the top of the sampled 16-pixel tile. | `08:CB98`, `08:CBA0`, `08:D2A1`, `08:D30D`, `08:D37D`, `08:D3EB` |
| Service scratch, D = 0 | $0C | 1 | One-based horizontal coordinate within a 16-pixel tile. | `08:CBA7`, `08:D271`, `08:D289`, `08:D2EE`, `08:D300`, `08:D36A`, `08:D3DA` |
| Service scratch, D = 0 | $0E | 1 | One-based vertical coordinate within a 16-pixel tile, after adding the search depth. | `08:CBAE`, `08:D244`, `08:D27B`, `08:D296`, `08:D2F6`, `08:D305`, `08:D375`, `08:D3E3` |
| Service scratch, D = 0 | $10 | 4 | Temporary long material base in bytes $10 through $12, then overwritten with word X and word Y for conditional restoration. This differs from the scheduler snapshot in the slot. | `08:CBBD`, `08:CBC2`, `08:CBC4`, `08:D186`, `08:D18A`, `08:CEAC`, `08:CEB0` |
| Service scratch, D = 0 | $14 | 1 | Coordinate restoration switch. The entry clears the word, while the helper tests its low byte. | `08:CD6C`, `08:CEA8` |
| Service scratch, D = 0 | $18 | 1 | Full sampled material, retained separately from the six-bit table class. | `08:D15F` |
| Service scratch, D = 0 | $28 | 2 | Even byte offset into a table of 64 program-bank pointers. | `08:D169`, `08:D18C`, `08:D18E` |
| Service scratch, D = 0 | $2C | 2 | Slot address retained while X carries the handler index. | `08:D16B`, `08:D193`, `08:D1A4` |
| Service scratch, D = 0 | $00 | 2 | Reused after material lookup for the solid penetration count or slope threshold term. The caller clears the high byte before the slope dispatch. | `08:D178`, `08:D246`, `08:D274`, `08:D28F`, `08:D2F4`, `08:D303`, `08:D36E`, `08:D3E1` |
| Service scratch, D = 0 | $06 | 2 | Zero-extended threshold base for the quarter slopes, in pixels. | `08:D362`, `08:D364`, `08:D3D2`, `08:D3D4` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:CEBB` | `A0 D0` | `00` | `00:D0A0` | `00:CEBA` | Ordinary pool scan selected when $1F25 is zero. |
| `00:D0AD` | `F0 D0` | `00` | `00:D0F0` | `00:D0AC` | Subroutine entry before the two word snapshots. |
| `00:D0D1` | `FA D0` | `00` | `00:D0FA` | `00:D0D0` | Alternate subroutine entry past those snapshots. |
| `00:F921` | `8B F9` | `00` | `00:F98B` | `00:D104` | Program-bank weapon table $F90D, two-byte entries, ID $0A at byte offset $14. |
| `00:F98C` | `8D 84 07` | encoded | `07:848D` | `00:F98B` | Long operand names the ordinary wheel controller. |
| `07:84DD` | `54 B7` | `06` | `06:B754` | `07:84DC` | Immediate descriptor word later used via slot +$20. The bank is supplied by DB, not the immediate. |
| `07:85A1` | `5E CD 08` | encoded | `08:CD5E` | `07:85A0` | Long terrain call with the falling override set. |
| `07:8675` | `5E CD 08` | encoded | `08:CD5E` | `07:8674` | Long terrain call with the rolling override clear. |
| `08:CD76` | `4C CE` | `08` | `08:CE4C` | `08:CD75` | Side resolution runs before direction selection. |
| `08:CD79` | `8D CD` | `08` | `08:CD8D` | `08:CD78` | Select the vertical branch using integer Y and its snapshot. |
| `08:CE13` | `4E D1` | `08` | `08:D14E` | `08:CE12` | Center probe passes the marker in scratch $08. |
| `08:CE30` | `4E D1` | `08` | `08:D14E` | `08:CE2F` | Left probe reuses the floor routine without the marker. |
| `08:CE47` | `4E D1` | `08` | `08:D14E` | `08:CE46` | Right probe follows two misses. |
| `08:D15B` | `6F CB` | `08` | `08:CB6F` | `08:D15A` | Compute the sampled position and material with D already zero. |
| `08:CBB3` | `3C CC` | `08` | `08:CC3C` | `08:CBB2` | Translate scratch coordinates into a WRAM map offset. |
| `08:D19F` | `A8 CE` | `08` | `08:CEA8` | `08:D19E` | Shared conditional position restoration on success. |
| `08:D19C` | `A9 D5` | `08` | `08:D5A9` | `08:D19B` | Conditionally clear a pair of bytes after floor contact. |
| `08:D210` | `42 D2` | `08` | `08:D242` | `08:D18E` | Class $33 uses the ordinary solid floor handler, as do $13, $34 through $36 and $3B through $3D. |
| `08:D1AC` | `6A D2` | `08` | `08:D26A` | `08:D18E` | Class $01 is a center-only half slope. Table base $08:D1AA, two-byte program-bank entries indexed by the masked class times two. |
| `08:D1AE` | `82 D2` | `08` | `08:D282` | `08:D18E` | Class $02 is a center-only half slope. Table base $08:D1AA, two-byte program-bank entries indexed by the masked class times two. |
| `08:D1B0` | `EA D2` | `08` | `08:D2EA` | `08:D18E` | Class $03 is a center-only half slope. Table base $08:D1AA, two-byte program-bank entries indexed by the masked class times two. |
| `08:D1B2` | `FC D2` | `08` | `08:D2FC` | `08:D18E` | Class $04 is a center-only half slope. Table base $08:D1AA, two-byte program-bank entries indexed by the masked class times two. |
| `08:D1B4` | `54 D3` | `08` | `08:D354` | `08:D18E` | Class $05 is a center-only quarter slope. Table base $08:D1AA, two-byte program-bank entries indexed by the masked class times two. |
| `08:D1B6` | `58 D3` | `08` | `08:D358` | `08:D18E` | Class $06 is a center-only quarter slope. Table base $08:D1AA, two-byte program-bank entries indexed by the masked class times two. |
| `08:D1B8` | `5C D3` | `08` | `08:D35C` | `08:D18E` | Class $07 is a center-only quarter slope. Table base $08:D1AA, two-byte program-bank entries indexed by the masked class times two. |
| `08:D1BA` | `60 D3` | `08` | `08:D360` | `08:D18E` | Class $08 is a center-only quarter slope. Table base $08:D1AA, two-byte program-bank entries indexed by the masked class times two. |
| `08:D1BC` | `C4 D3` | `08` | `08:D3C4` | `08:D18E` | Class $09 is a center-only quarter slope. Table base $08:D1AA, two-byte program-bank entries indexed by the masked class times two. |
| `08:D1BE` | `C8 D3` | `08` | `08:D3C8` | `08:D18E` | Class $0A is a center-only quarter slope. Table base $08:D1AA, two-byte program-bank entries indexed by the masked class times two. |
| `08:D1C0` | `CC D3` | `08` | `08:D3CC` | `08:D18E` | Class $0B is a center-only quarter slope. Table base $08:D1AA, two-byte program-bank entries indexed by the masked class times two. |
| `08:D1C2` | `D0 D3` | `08` | `08:D3D0` | `08:D18E` | Class $0C is a center-only quarter slope. Table base $08:D1AA, two-byte program-bank entries indexed by the masked class times two. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:CEB0

Select the weapon scan in the early scheduling path. Both registers are narrow after $00:CE77 and $00:CE8A.

```asm
; Source    M   X   Instruction       Interpretation
00:CEB0   8   8   LDA $1F25         ; Read the scan selector. The later scheduling path at $00:CEF6 makes the same choice.
00:CEB3   8   8   BEQ $00:CEBA      ; Zero enters the scan that saves coordinates.
00:CEB5   8   8   JSR $D0C2         ; Nonzero selects the alternate path, with no coordinate copy here.
00:CEB8   8   8   BRA $00:CEBD      ; Skip the normal call.
```

### 00:CEBA

Run the ordinary weapon scan.

```asm
; Source    M   X   Instruction       Interpretation
00:CEBA   8   8   JSR $D0A0         ; Enter the $10D8 pool with 8-bit A and index registers.
```

### 00:CF10

Identify a separate user of the global collision mode after the weapon scans.

```asm
; Source    M   X   Instruction       Interpretation
00:CF10   8   8   LDA #$80
00:CF12   8   8   STA $1F2E         ; Select the high-bit mode only here in this sequence.
00:CF15   8   8   LDX $1F2B
00:CF18   8   8   BNE $00:CF1E      ; A disabled call still runs the clear.
00:CF1A   8   8   JSL $08C314       ; Call with $1F2E set to $80.
00:CF1E   8   8   STZ $1F2E         ; Clear the mode again.
```

### 00:D0A0

Walk active 64-byte weapon slots via D, the direct-page register.

```asm
; Source    M   X   Instruction       Interpretation
00:D0A0   8   8   REP #$20
00:D0A2  16   8   LDA #$10D8        ; First slot is at $10D8.
00:D0A5  16   8   TCD               ; D becomes the base of this slot.
00:D0A6  16   8   SEP #$30          ; Narrow A and both index registers for the slot test.
00:D0A8   8   8   LDA $00
00:D0AA   8   8   BEQ $00:D0AF      ; A zero active byte skips dispatch.
00:D0AC   8   8   JSR $D0F0         ; The ordinary entry snapshots the integer coordinates.
00:D0AF   8   8   LDA $1F25
00:D0B2   8   8   BNE $00:D0DD      ; Recheck the scan selector before advancing.
00:D0B4   8   8   REP #$21          ; Widen A and clear carry before the slot stride.
00:D0B6  16   8   TDC
00:D0B7  16   8   ADC #$0040        ; Advance by $40 bytes.
00:D0BA  16   8   CMP #$1318
00:D0BD  16   8   BCC $00:D0A5      ; Continue below the exclusive limit $1318, for nine slots total.
00:D0BF  16   8   SEP #$30
00:D0C1   8   8   RTS
```

### 00:D0C2

Alternate entry for the same pool.

```asm
; Source    M   X   Instruction       Interpretation
00:D0C2   8   8   REP #$20
00:D0C4  16   8   LDA #$10D8
00:D0C7  16   8   TCD               ; Use the slot as direct page.
00:D0C8  16   8   SEP #$30
00:D0CA   8   8   LDA $00
00:D0CC   8   8   BEQ $00:D0DD      ; Skip empty slots.
00:D0CE   8   8   BPL $00:D0D5      ; A positive active byte takes the separate draw check.
00:D0D0   8   8   JSR $D0FA         ; Negative active byte dispatches after the coordinate stores.
00:D0D3   8   8   BRA $00:D0DD      ; Go to the alternate loop continuation.
```

### 00:D0F0

Snapshot integer coordinates, then dispatch by weapon ID.

```asm
; Source    M   X   Instruction       Interpretation
00:D0F0   8   8   REP #$20          ; The ordinary entry widens A. Index registers remain 8-bit.
00:D0F2  16   8   LDA $05
00:D0F4  16   8   STA $22           ; Save integer X before any wheel motion.
00:D0F6  16   8   LDA $08
00:D0F8  16   8   STA $24           ; Save integer Y before the controller runs. The fractional byte +$07 is excluded.
00:D0FA  16   8   SEP #$20          ; The alternate entry starts here with no new saved X or Y.
00:D0FC   8   8   LDA #$80
00:D0FE   8   8   TRB $0E           ; Clear bit 7 of the slot flags at +$0E.
00:D100   8   8   LDA $0A           ; Use the weapon ID as an unsigned byte.
00:D102   8   8   ASL A             ; Each program-bank table entry occupies two bytes.
00:D103   8   8   TAX
00:D104   8   8   JMP ($F90D,X)     ; ID $0A reads $F90D + $14 and jumps to $00:F98B.
```

### 00:F98B

Call the ordinary Spin Wheel entry.

```asm
; Source    M   X   Instruction       Interpretation
00:F98B   8   8   JSL $07848D       ; The selected trampoline calls the wheel with D still pointing at its slot.
00:F98F   8   8   RTS               ; Return to the weapon scan.
```

### 07:84DC

Bind the ordinary wheel collision descriptor. REP #$20 at $07:84D5 selects a word.

```asm
; Source    M   X   Instruction       Interpretation
07:84DC  16   8   LDA #$B754        ; Use $B754 in the documented descriptor bank $06. Bytes +5 through +9 are 0, 0, 8, 8, 8.
07:84DF  16   8   STA $20           ; Store the descriptor word for shared collision code.
```

### 07:8599

Falling wheel selects the unextended floor test.

```asm
; Source    M   X   Instruction       Interpretation
07:8599   8   8   JSR $8937         ; Integrate and clamp through $07:8937, which leaves A narrow.
07:859C   8   8   LDA #$01
07:859E   8   8   STA $2F           ; Select falling mode before collision.
07:85A0   8   8   JSL $08CD5E       ; The service preserves the caller status and direct page.
07:85A4   8   8   LDA $2B
07:85A6   8   8   BIT #$04          ; Test only floor bit 2 here.
07:85A8   8   8   BNE $07:85BD      ; Contact enters landing. A miss continues to the separate stage check.
```

### 07:866C

Rolling wheel prioritizes a wall over floor contact.

```asm
; Source    M   X   Instruction       Interpretation
07:866C   8   8   JSR $8887         ; Apply direction to horizontal speed. $07:889E restores narrow A and indexes.
07:866F   8   8   JSR $8937         ; Integrate before terrain resolution.
07:8672   8   8   STZ $2F           ; Allow an extended floor probe.
07:8674   8   8   JSL $08CD5E       ; Resolve sides before the vertical probes.
07:8678   8   8   LDA $2B
07:867A   8   8   BIT #$03
07:867C   8   8   BNE $07:86A3      ; Either side bit selects the stalled state, including simultaneous floor contact.
07:867E   8   8   BIT #$04
07:8680   8   8   BEQ $07:8687      ; No floor and no wall enters the saved-height calculation.
07:8682   8   8   STZ $1C           ; Clear low velocity byte on supported ground.
07:8684   8   8   STZ $1D           ; Clear high velocity byte as well.
07:8686   8   8   RTS
```

### 07:8687

Loss of support without a wall sets upward velocity from the scheduler snapshot.

```asm
; Source    M   X   Instruction       Interpretation
07:8687   8   8   REP #$20          ; Widen A for word subtraction.
07:8689  16   8   LDA $24           ; Read the scheduler snapshot, not the requested post-motion height.
07:868B  16   8   SEC
07:868C  16   8   SBC $08           ; Subtract the current integer Y with carry set.
07:868E  16   8   XBA               ; Exchange accumulator bytes. The mask retains the low byte of the difference as the new high byte.
07:868F  16   8   AND #$FF00
07:8692  16   8   STA $1C           ; Write signed upward speed in units of 1/256 pixel per update.
07:8694  16   8   SEP #$20          ; Restore the byte accumulator before the airborne transition.
```

### 07:86A3

Consume side contact in the rolling state.

```asm
; Source    M   X   Instruction       Interpretation
07:86A3   8   8   LDA #$06
07:86A5   8   8   STA $02           ; Set the normal phase to stalled ($06).
07:86A7   8   8   STZ $03           ; Restart at subphase zero.
07:86A9   8   8   RTS
```

### 08:CD5E

Enter from the wheel with D at the slot. Save status and D, switch to wide registers and address the slot through X.

```asm
; Source    M   X   Instruction       Interpretation
08:CD5E   8   8   PHP
08:CD5F   8   8   PHD
08:CD60   8   8   REP #$30          ; Both A and indexes become 16-bit.
08:CD62  16  16   LDA $20
08:CD64  16  16   BEQ $08:CD7B      ; A null descriptor returns without clearing the previous contact flags.
08:CD66  16  16   TDC
08:CD67  16  16   TAX               ; X keeps the slot address after the following change of D.
08:CD68  16  16   LDA #$0000
08:CD6B  16  16   TCD               ; Set D to zero for the service scratch area. Unindexed $08 is now distinct from slot +$08.
08:CD6C  16  16   STZ $14           ; Zero the position restoration switch and its high byte.
08:CD6E  16  16   LDA $2B,X
08:CD70  16  16   AND #$FF00        ; Retain +$2C while clearing the contact byte at +$2B.
08:CD73  16  16   STA $2B,X         ; Commit the masked word.
08:CD75  16  16   JSR $CE4C         ; Resolve sides first. The side service returns with REP #$30 at $08:CEA5.
08:CD78  16  16   JSR $CD8D         ; Choose floor or ceiling using the resulting position and saved height.
08:CD7B  16  16   PLD               ; Restore the caller slot as direct page.
08:CD7C  16  16   PLP               ; Restore caller widths before the long return.
```

### 08:CD7D

Return to the wheel after PLP.

```asm
; Source    M   X   Instruction       Interpretation
08:CD7D   8   8   RTL               ; The wheel resumes with byte A and indexes.
```

### 08:CD8D

Choose the vertical direction after side resolution.

```asm
; Source    M   X   Instruction       Interpretation
08:CD8D  16  16   LDA $08,X         ; Read current integer Y.
08:CD8F  16  16   CMP $24,X         ; Compare against saved Y using a 16-bit subtraction.
08:CD91  16  16   BEQ $08:CD85      ; When the integer Y has not changed, inspect vertical speed.
08:CD93  16  16   BPL $08:CDE2      ; A nonnegative nonzero difference selects floor. A negative difference falls through to ceiling at $CD95.
```

### 08:CD85

Resolve the equal-height case from signed vertical velocity.

```asm
; Source    M   X   Instruction       Interpretation
08:CD85  16  16   LDA $1C,X         ; Positive velocity moves upward because integration subtracts it from Y.
08:CD87  16  16   BEQ $08:CD7E      ; Zero velocity uses the scratch switch.
08:CD89  16  16   BPL $08:CD95      ; Positive velocity selects ceiling.
08:CD8B  16  16   BRA $08:CDE2      ; Negative velocity selects floor.
```

### 08:CD7E

Resolve equal Y and zero velocity.

```asm
; Source    M   X   Instruction       Interpretation
08:CD7E  16  16   LDA $14
08:CD80  16  16   BEQ $08:CDE2      ; The switch was cleared on entry. Zero still tests the floor.
08:CD82  16  16   SEP #$30          ; Nonzero skips the vertical test and narrows the registers.
08:CD84   8   8   RTS
```

### 08:CDE2

Construct center, left and right floor probes in that order. The descriptor offsets are byte quantities and Y indexes the descriptor as a word.

```asm
; Source    M   X   Instruction       Interpretation
08:CDE2  16  16   SEP #$20          ; Narrow A only, keeping X and Y wide.
08:CDE4   8  16   LDY #$0004        ; Default to four pixels beyond the bottom.
08:CDE7   8  16   LDA $1F2E
08:CDEA   8  16   BEQ $08:CDEF      ; Retain four if the global mode is zero.
08:CDEC   8  16   LDY #$0006        ; Otherwise start with six.
08:CDEF   8  16   LDA $2F,X
08:CDF1   8  16   BEQ $08:CDF6      ; Only zero slot mode keeps the extra distance.
08:CDF3   8  16   LDY #$0000        ; Override either default with zero for the falling wheel.
08:CDF6   8  16   TYA
08:CDF7   8  16   ORA #$80          ; Mark the center sample with bit 7.
08:CDF9   8  16   STA $08           ; Store the marker and distance outside the slot.
08:CDFB   8  16   LDY $20,X         ; Read the descriptor address from the slot.
08:CDFD   8  16   LDA $0006,Y
08:CE00   8  16   CLC
08:CE01   8  16   ADC $0008,Y       ; Add half-height to the descriptor Y offset.
08:CE04   8  16   STA $2A,X         ; The ordinary wheel stores +8 as the unextended bottom offset.
08:CE06   8  16   LDA $0005,Y
08:CE09   8  16   BIT $11,X
08:CE0B   8  16   BVC $08:CE10      ; Facing bit 6 clear leaves the X offset alone. Otherwise negate it.
08:CE0D   8  16   EOR #$FF
08:CE0F   8  16   INC A
08:CE10   8  16   STA $29,X         ; The ordinary descriptor has zero X bias in either direction.
08:CE12   8  16   JSR $D14E         ; Test center first.
08:CE15   8  16   BNE $08:CE49      ; A nonzero result skips both corners.
08:CE17   8  16   LDA $08
08:CE19   8  16   AND #$7F          ; Clear only bit 7, keeping the search distance for both corner calls.
08:CE1B   8  16   STA $08           ; Subsequent samples cannot satisfy the center-only slope checks.
08:CE1D   8  16   LDY $20,X
08:CE1F   8  16   LDA $0005,Y
08:CE22   8  16   BIT $11,X
08:CE24   8  16   BVC $08:CE29      ; Negate the center bias only when facing bit 6 is set.
08:CE26   8  16   EOR #$FF
08:CE28   8  16   INC A
08:CE29   8  16   SEC
08:CE2A   8  16   SBC $0007,Y       ; Subtract half-width from signed center bias.
08:CE2D   8  16   STA $29,X         ; Left offset is -8 on this wheel.
08:CE2F   8  16   JSR $D14E         ; Test the left corner.
08:CE32   8  16   BNE $08:CE49      ; A left hit skips the right corner.
08:CE34   8  16   LDY $20,X
08:CE36   8  16   LDA $0005,Y
08:CE39   8  16   BIT $11,X         ; Read the same facing bit for the right corner.
08:CE3B   8  16   BVC $08:CE40      ; A clear bit skips the two's complement adjustment.
08:CE3D   8  16   EOR #$FF
08:CE3F   8  16   INC A
08:CE40   8  16   CLC
08:CE41   8  16   ADC $0007,Y       ; Add half-width.
08:CE44   8  16   STA $29,X         ; Right offset is +8.
08:CE46   8  16   JSR $D14E         ; Last sample also replaces the raw material byte, even on a miss.
08:CE49   8  16   REP #$30          ; Restore both widths to 16 bits for the enclosing routine.
08:CE4B  16  16   RTS
```

### 08:CB6F

Build a pixel sample, one-based local coordinates and a material lookup from the current probe offsets.

```asm
; Source    M   X   Instruction       Interpretation
08:CB6F   8  16   PHD
08:CB70   8  16   PHX
08:CB71   8  16   PHP               ; Save the 8-bit A and 16-bit index mode used by the floor probe.
08:CB72   8  16   SEP #$20
08:CB74   8  16   REP #$10          ; Ensure both indexes are wide.
08:CB76   8  16   STZ $01           ; Start the signed X extension at zero.
08:CB78   8  16   LDA $29,X
08:CB7A   8  16   BPL $08:CB7E      ; A negative byte needs high byte $FF.
08:CB7C   8  16   DEC $01
08:CB7E   8  16   CLC
08:CB7F   8  16   ADC $05,X         ; Add signed displacement to the integer X. Its fractional byte is excluded.
08:CB81   8  16   STA $00           ; Store the low sample coordinate.
08:CB83   8  16   LDA $06,X
08:CB85   8  16   ADC $01
08:CB87   8  16   STA $01           ; Finish the word with carry and sign extension.
08:CB89   8  16   STZ $03           ; Repeat for Y.
08:CB8B   8  16   LDA $2A,X
08:CB8D   8  16   BPL $08:CB91      ; A nonnegative Y displacement needs no extension.
08:CB8F   8  16   DEC $03
08:CB91   8  16   CLC
08:CB92   8  16   ADC $08,X         ; Add the temporarily extended foot to the integer Y.
08:CB94   8  16   STA $02           ; Store low sample Y.
08:CB96   8  16   AND #$F0
08:CB98   8  16   STA $0A           ; Retain the tile-aligned low byte, leaving the addition carry intact.
08:CB9A   8  16   LDA $09,X
08:CB9C   8  16   ADC $03
08:CB9E   8  16   STA $03           ; Complete the sample Y word.
08:CBA0   8  16   STA $0B           ; Complete the aligned tile-top Y word.
08:CBA2   8  16   LDA $00
08:CBA4   8  16   AND #$0F
08:CBA6   8  16   INC A
08:CBA7   8  16   STA $0C           ; Local X is (sample X & 15) + 1, ranging from 1 through 16.
08:CBA9   8  16   LDA $02
08:CBAB   8  16   AND #$0F
08:CBAD   8  16   INC A
08:CBAE   8  16   STA $0E           ; Local Y is (sample Y & 15) + 1.
08:CBB0   8  16   REP #$20          ; Widen A for map and material-table reads.
08:CBB2  16  16   JSR $CC3C         ; Convert the sample coordinates into a map word offset.
08:CBB5  16  16   LDA $7E2800,X     ; Use the map word at $7E:2800 + X as the material-table byte offset.
08:CBB9  16  16   TAY
08:CBBA  16  16   LDA $09C2
08:CBBD  16  16   STA $10           ; Copy the low word of the material-table address.
08:CBBF  16  16   LDA $09C4
08:CBC2  16  16   STA $12           ; The low byte of this second word supplies the bank for [$10].
08:CBC4  16  16   LDA [$10],Y       ; Read through the 24-bit base with the map word in Y.
08:CBC6  16  16   AND #$00FF        ; Return only the low byte, including the two upper material flags.
08:CBC9  16  16   PLP               ; Restore the caller's widths before popping X.
```

### 08:CBCA

Return from the material lookup in the floor caller's mode.

```asm
; Source    M   X   Instruction       Interpretation
08:CBCA   8  16   PLX               ; Restore the full slot address in X.
08:CBCB   8  16   PLD               ; Restore D, which is zero for this caller.
08:CBCC   8  16   RTS
```

### 08:D14E

Temporarily extend the probe, restore its geometry, then dispatch through a 64-entry material table.

```asm
; Source    M   X   Instruction       Interpretation
08:D14E   8  16   LDA $2A,X
08:D150   8  16   PHA               ; Preserve the base bottom offset on the stack.
08:D151   8  16   LDA $08
08:D153   8  16   AND #$7F          ; Exclude the center marker from the distance.
08:D155   8  16   CLC
08:D156   8  16   ADC $2A,X
08:D158   8  16   STA $2A,X         ; Only the material sample uses this extended offset.
08:D15A   8  16   JSR $CB6F         ; Obtain the full material byte and local coordinates.
08:D15D   8  16   STA $2E,X         ; Overwrite the last vertical sample in the slot.
08:D15F   8  16   STA $18           ; Keep the full material for later flag tests.
08:D161   8  16   AND #$3F          ; Only six low bits select a handler.
08:D163   8  16   ASL A             ; Double the class for a table with two-byte entries.
08:D164   8  16   XBA               ; The XBA, zero load and second XBA clear the upper accumulator byte before the 16-bit transfer.
08:D165   8  16   LDA #$00
08:D167   8  16   XBA
08:D168   8  16   TAY
08:D169   8  16   STY $28           ; Save the zero-extended byte offset, from $00 to $7E.
08:D16B   8  16   STX $2C           ; Save the slot base before using X as the table index.
08:D16D   8  16   PLA
08:D16E   8  16   STA $2A,X         ; Restore the unextended geometric offset before resolving the sample.
08:D170   8  16   LDX $2C
08:D172   8  16   LDA #$FB
08:D174   8  16   AND $2B,X
08:D176   8  16   STA $2B,X         ; Clear floor bit 2 while retaining the side results.
08:D178   8  16   STZ $01
08:D17A   8  16   STZ $03
08:D17C   8  16   LDA $2A,X
08:D17E   8  16   STA $02           ; Replace sample Y scratch with the base bottom offset.
08:D180   8  16   BPL $08:D184      ; Sign-extend the displacement into $03 if negative.
08:D182   8  16   DEC $03
08:D184   8  16   LDY $05,X
08:D186   8  16   STY $10           ; Save integer X over the now-consumed material pointer.
08:D188   8  16   LDY $08,X
08:D18A   8  16   STY $12           ; Save integer Y for optional restoration.
08:D18C   8  16   LDX $28           ; Load the even handler index.
08:D18E   8  16   JSR ($D1AA,X)     ; Call the program-bank word at $08:D1AA + 2 * (material & $3F).
08:D191   8  16   BEQ $08:D1A4      ; A zero result takes the miss path.
08:D193   8  16   LDX $2C
08:D195   8  16   LDA #$04
08:D197   8  16   ORA $2B,X
08:D199   8  16   STA $2B,X         ; On success set bit 2 of slot +$2B.
08:D19B   8  16   JSR $D5A9         ; Run the shared success hook. Its additional stores require negative $1F2E.
08:D19E   8  16   JSR $CEA8         ; Restore pre-handler coordinates only if scratch $14 requests it.
08:D1A1   8  16   LDA #$01          ; Report success so the caller skips later samples.
08:D1A3   8  16   RTS
```

### 08:D1A4

Restore the slot pointer on a floor miss.

```asm
; Source    M   X   Instruction       Interpretation
08:D1A4   8  16   LDX $2C           ; Recover the slot base on the miss path.
08:D1A6   8  16   JSR $CEA8         ; A zero restoration switch leaves the zero flag set, so sampling can continue.
08:D1A9   8  16   RTS
```

### 08:CEA8

Conditional restoration of the two integer coordinates.

```asm
; Source    M   X   Instruction       Interpretation
08:CEA8   8  16   LDA $14
08:CEAA   8  16   BEQ $08:CEB4      ; With the switch clear, return without changing either coordinate.
08:CEAC   8  16   LDY $10
08:CEAE   8  16   STY $05,X         ; Otherwise restore saved X.
08:CEB0   8  16   LDY $12
08:CEB2   8  16   STY $08,X         ; Restore saved Y.
08:CEB4   8  16   RTS
```

### 08:D5A9

Shared success hook.

```asm
; Source    M   X   Instruction       Interpretation
08:D5A9   8  16   LDA $1F2E
08:D5AC   8  16   BPL $08:D5B4      ; Skip both clears unless mode bit 7 is set.
08:D5AE   8  16   STZ $0A51         ; Clear the low byte at $0A51.
08:D5B1   8  16   STZ $0A52         ; Clear its adjacent high byte.
08:D5B4   8  16   RTS
```

### 08:D242

Ordinary solid floor handler. Resolve with the sampled local Y and the configured extension.

```asm
; Source    M   X   Instruction       Interpretation
08:D242   8  16   LDX $2C           ; Recover the slot address.
08:D244   8  16   LDA $0E
08:D246   8  16   STA $00           ; Use the one-based tile Y as an unsigned penetration count.
08:D248   8  16   STZ $01           ; Clear the high byte for word subtraction.
08:D24A   8  16   REP #$21          ; Widen A and clear carry.
08:D24C  16  16   LDA $1F2E
08:D24F  16  16   AND #$00FF
08:D252  16  16   BEQ $08:D256      ; Skip the additional mode-specific write when the low byte of $1F2E is zero.
08:D254  16  16   STZ $A7,X         ; Clear a word at slot-relative $A7 only in that additional mode.
08:D256  16  16   LDA $08
08:D258  16  16   AND #$007F        ; Remove the center marker and any high byte from the distance.
08:D25B  16  16   CLC
08:D25C  16  16   ADC $08,X         ; Add the search depth to the current integer origin.
08:D25E  16  16   SEC
08:D25F  16  16   SBC $00           ; Subtract one-based local Y. This places the original bottom one pixel above the sampled tile.
08:D261  16  16   STA $08,X         ; Write only integer Y, preserving the slot's fractional byte.
08:D263  16  16   SEP #$20
08:D265   8  16   STZ $2F,X         ; Clear the slot's override on this successful solid-floor path.
08:D267   8  16   LDA #$01          ; Return a nonzero floor result.
08:D269   8  16   RTS
```

### 08:D26A

Class $01 accepts only the center sample.

```asm
; Source    M   X   Instruction       Interpretation
08:D26A   8  16   LDA $08
08:D26C   8  16   BMI $08:D271      ; The marker selects the class $01 height calculation.
08:D26E   8  16   JMP $D351         ; Corners report zero.
```

### 08:D271

Class $01 uses H = 16 - floor(localX / 2) with one-based coordinates.

```asm
; Source    M   X   Instruction       Interpretation
08:D271   8  16   LDA $0C
08:D273   8  16   LSR A
08:D274   8  16   STA $00           ; Use half the one-based X as the subtrahend.
08:D276   8  16   LDA #$10
08:D278   8  16   SEC
08:D279   8  16   SBC $00
08:D27B   8  16   CMP $0E           ; Compare the height threshold with one-based local Y.
08:D27D   8  16   BCC $08:D29D      ; Carry clear means local Y is strictly greater than H, so snap.
08:D27F   8  16   JMP $D351         ; Equality is a miss.
```

### 08:D282

Class $02 also requires the center sample.

```asm
; Source    M   X   Instruction       Interpretation
08:D282   8  16   LDA $08
08:D284   8  16   BMI $08:D289      ; Only the marked center reaches the height check.
08:D286   8  16   JMP $D351         ; A corner cannot support this slope.
```

### 08:D289

Class $02 uses H = 8 - floor(localX / 2).

```asm
; Source    M   X   Instruction       Interpretation
08:D289   8  16   LDA $0C
08:D28B   8  16   LSR A
08:D28C   8  16   CLC               ; Increase the subtrahend by eight relative to class $01.
08:D28D   8  16   ADC #$08
08:D28F   8  16   STA $00           ; Keep it in scratch for the shared snap.
08:D291   8  16   LDA #$10
08:D293   8  16   SEC
08:D294   8  16   SBC $00
08:D296   8  16   CMP $0E
08:D298   8  16   BCC $08:D29D      ; Accept only local Y greater than H.
08:D29A   8  16   JMP $D351         ; Return zero for a sample on or above the threshold.
```

### 08:D29D

Commit the integer Y for classes $01 and $02 before any material-specific secondary effects.

```asm
; Source    M   X   Instruction       Interpretation
08:D29D   8  16   REP #$21          ; REP clears carry and widens A.
08:D29F  16  16   LDX $2C
08:D2A1  16  16   LDA $0A           ; Start from the sampled tile top.
08:D2A3  16  16   ADC #$000F
08:D2A6  16  16   SEC
08:D2A7  16  16   SBC $00           ; Subtract the class-specific subtrahend from tile top + 15.
08:D2A9  16  16   SEC
08:D2AA  16  16   SBC $02           ; Subtract the unextended geometric bottom displacement.
08:D2AC  16  16   STA $08,X         ; Store tile top + H - 1 - bottom. No fractional write occurs here.
```

### 08:D2EA

Class $03 uses H = 8 + floor(localX / 2).

```asm
; Source    M   X   Instruction       Interpretation
08:D2EA   8  16   LDA $08
08:D2EC   8  16   BPL $08:D351      ; Reject corner probes.
08:D2EE   8  16   LDA $0C
08:D2F0   8  16   LSR A
08:D2F1   8  16   CLC
08:D2F2   8  16   ADC #$08
08:D2F4   8  16   STA $00           ; Store the threshold directly.
08:D2F6   8  16   CMP $0E
08:D2F8   8  16   BCS $08:D351      ; Reject local Y less than or equal to H.
08:D2FA   8  16   BRA $08:D309      ; Use the common increasing-height snap.
```

### 08:D2FC

Class $04 uses H = floor(localX / 2).

```asm
; Source    M   X   Instruction       Interpretation
08:D2FC   8  16   LDA $08
08:D2FE   8  16   BPL $08:D351      ; Reject corner probes.
08:D300   8  16   LDA $0C
08:D302   8  16   LSR A
08:D303   8  16   STA $00           ; Store the halved one-based X without the extra eight.
08:D305   8  16   CMP $0E
08:D307   8  16   BCS $08:D351      ; Only a strictly deeper local Y falls through.
```

### 08:D309

Commit the integer Y for classes $03 and $04.

```asm
; Source    M   X   Instruction       Interpretation
08:D309   8  16   REP #$21          ; Widen A and clear carry.
08:D30B  16  16   LDX $2C
08:D30D  16  16   LDA $0A
08:D30F  16  16   ADC $00           ; Add the threshold to the aligned tile top.
08:D311  16  16   SBC $02           ; Use the preceding ADC carry directly. Without carry out, SBC subtracts one additional pixel.
08:D313  16  16   STA $08,X         ; Store the integer result before later material-specific effects.
```

### 08:D351

Common rejection for classes $01 through $08 and several table entries.

```asm
; Source    M   X   Instruction       Interpretation
08:D351   8  16   LDA #$00          ; A zero return lets the caller try the next probe.
08:D353   8  16   RTS
```

### 08:D354

Class $05 threshold base.

```asm
; Source    M   X   Instruction       Interpretation
08:D354   8  16   LDA #$10          ; Start at 16.
08:D356   8  16   BRA $08:D362      ; Use the decreasing quarter-slope routine.
```

### 08:D358

Class $06 threshold base.

```asm
; Source    M   X   Instruction       Interpretation
08:D358   8  16   LDA #$0C          ; Start at 12.
08:D35A   8  16   BRA $08:D362      ; Join the same quarter-slope routine.
```

### 08:D35C

Class $07 threshold base.

```asm
; Source    M   X   Instruction       Interpretation
08:D35C   8  16   LDA #$08          ; Start at 8.
08:D35E   8  16   BRA $08:D362      ; Join the same quarter-slope routine.
```

### 08:D360

Class $08 threshold base.

```asm
; Source    M   X   Instruction       Interpretation
08:D360   8  16   LDA #$04          ; Start at 4 and fall through.
```

### 08:D362

Classes $05 through $08 use H = base - floor(localX / 4).

```asm
; Source    M   X   Instruction       Interpretation
08:D362   8  16   STA $06           ; Save the selected base with zero extension.
08:D364   8  16   STZ $07
08:D366   8  16   LDA $08
08:D368   8  16   BPL $08:D351      ; A corner lacks the center marker and cannot snap.
08:D36A   8  16   LDA $0C
08:D36C   8  16   LSR A
08:D36D   8  16   LSR A
08:D36E   8  16   STA $00           ; Two shifts divide one-based local X by four.
08:D370   8  16   LDA $06
08:D372   8  16   SEC
08:D373   8  16   SBC $00           ; Compute the threshold in pixels.
08:D375   8  16   CMP $0E
08:D377   8  16   BCS $08:D351      ; Reject local Y at or above the surface, including equality.
08:D379   8  16   REP #$21          ; Clear carry and widen A for the integer coordinate.
08:D37B  16  16   LDX $2C
08:D37D  16  16   LDA $0A
08:D37F  16  16   ADC $06           ; Add the base to the aligned tile top.
08:D381  16  16   SBC $00           ; Subtract the quarter term using the carry from the addition. A clear carry subtracts one more pixel.
08:D383  16  16   SEC
08:D384  16  16   SBC $02           ; Subtract the geometric bottom with carry explicitly set.
08:D386  16  16   STA $08,X         ; Commit the integer origin before the secondary material path.
```

### 08:D3C4

Class $09 threshold base.

```asm
; Source    M   X   Instruction       Interpretation
08:D3C4   8  16   LDA #$0C          ; Start at 12.
08:D3C6   8  16   BRA $08:D3D2      ; Use the increasing quarter-slope routine.
```

### 08:D3C8

Class $0A threshold base.

```asm
; Source    M   X   Instruction       Interpretation
08:D3C8   8  16   LDA #$08          ; Start at 8.
08:D3CA   8  16   BRA $08:D3D2      ; Join the same quarter-slope routine.
```

### 08:D3CC

Class $0B threshold base.

```asm
; Source    M   X   Instruction       Interpretation
08:D3CC   8  16   LDA #$04          ; Start at 4.
08:D3CE   8  16   BRA $08:D3D2      ; Join the same quarter-slope routine.
```

### 08:D3D0

Class $0C threshold base.

```asm
; Source    M   X   Instruction       Interpretation
08:D3D0   8  16   LDA #$00          ; Start at zero and fall through.
```

### 08:D3D2

Classes $09 through $0C use H = base + floor(localX / 4).

```asm
; Source    M   X   Instruction       Interpretation
08:D3D2   8  16   STA $06           ; Save the selected base as a word.
08:D3D4   8  16   STZ $07
08:D3D6   8  16   LDA $08
08:D3D8   8  16   BPL $08:D42F      ; Reject corners. Only the center sets the marker in scratch $08.
08:D3DA   8  16   LDA $0C
08:D3DC   8  16   LSR A
08:D3DD   8  16   LSR A
08:D3DE   8  16   CLC
08:D3DF   8  16   ADC $06           ; Add the base to the quarter term.
08:D3E1   8  16   STA $00           ; Keep H for the snap.
08:D3E3   8  16   CMP $0E
08:D3E5   8  16   BCS $08:D42F      ; Require one-based local Y greater than H.
08:D3E7   8  16   REP #$21          ; Widen A and clear carry.
08:D3E9  16  16   LDX $2C
08:D3EB  16  16   LDA $0A
08:D3ED  16  16   ADC $00           ; Add H to tile top.
08:D3EF  16  16   SBC $02           ; Subtract the unextended geometric bottom and the inverse carry from the previous addition.
08:D3F1  16  16   STA $08,X         ; Commit integer Y without changing the fraction.
```

### 08:D42F

Reject the second group of quarter slopes.

```asm
; Source    M   X   Instruction       Interpretation
08:D42F   8  16   LDA #$00          ; Return zero so a later probe can run.
08:D431   8  16   RTS
```

## Sources

- `docs/parity/x2-spin-wheel/README.md`
- `docs/parity/x2-spin-wheel/source.json`
- `XSharpShared/Engine/Players/X2/X2SpinWheelControl.cs`
- `XSharp/Engine/Entities/Weapons/X2SpinWheelWeapon.cs`
- `XSharp.Tests/SpinWheelSlopeIntegrationTests.cs`

## Open questions

- The alternate scan dispatches through $00:D0FA only for negative active bytes. Whether that entry is reachable for this wheel and when stale coordinates persist need a slot trace.
- The scheduler sets $1F2E around $08:C314 after the weapon scans and clears it again. The six-pixel variant is a shared service option. No evidence here shows the wheel taking it.
- The descriptor address assumes the documented data bank $06. The side and ceiling resolvers, special floor materials, material-dependent post-snap pushes and stage $0E override are outside the floor arithmetic reviewed here.
- Compare a rolling wheel over a ledge with a fractional Y that crosses an integer boundary, recording +$08, +$24, +$1C, +$2B, +$2E and +$2F before and after collision. Existing host slope tests do not establish this native sequence.
