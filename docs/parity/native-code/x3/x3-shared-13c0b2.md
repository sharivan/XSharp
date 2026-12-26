# X3 — The capsule resolves each solid before checking that piece’s expanded side box

$13:C0B2 (headerless file offset $09C0B2). The active mode of enemy $4D begins in M8 X8 with D at the actor, DBR=$06 and binary arithmetic. It can remove an offscreen actor before selecting a box. For a visible actor the low nibble of the current script marker selects a byte displacement into two solid records. Each side check follows its matching correction and can run when the correction was suppressed. This precedes the opening and hologram state tables.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Capsule | +$0F | 1 | Low nibble selects an offset into each solid pair. | `13:C0CD`, `13:C0E3` |
| Capsule | +$20 | 2 | Descriptor offset in bank six, updated up to four times. | `13:C0D6`, `13:C0EC`, `13:C588`, `13:C58E` |
| Capsule | +$2C | 1 | Bit seven suppresses crushing. Support may also set bit zero. | `13:C0BE`, `04:C048` |
| Low WRAM | $09DA | 1 | Player action. The step byte is discarded. | `13:C0C2` |
| Low WRAM | $0A04 | 1 | Player contact flags. The side tests update bits seven and six independently of pushout. | `04:CA3E`, `04:CA43`, `04:CA4D` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `13:C007` | `B2 C0` | `13` | `13:C0B2` | `13:C002` | Active capsule mode. |
| `13:C0D4` | `96 CC` | `06` | `06:CC96` | `13:C0D3` | Base for the upper solid selected in bank six. |
| `13:C0EA` | `9A CC` | `06` | `06:CC9A` | `13:C0E9` | Base for the lower solid. |
| `13:C0B3` | `8A D5 02` | encoded | `02:D58A` | `13:C0B2` | Visibility. |
| `13:C0B9` | `17 D9 02` | encoded | `02:D917` | `13:C0B8` | Release. |
| `13:C0D9` | `AE BF 04` | encoded | `04:BFAE` | `13:C0D8` | Upper solid. |
| `13:C0DD` | `88 C5` | `13` | `13:C588` | `13:C0DC` | Expand upper box. |
| `13:C0E0` | `30 CA 04` | encoded | `04:CA30` | `13:C0DF` | Upper side. |
| `13:C0EF` | `AE BF 04` | encoded | `04:BFAE` | `13:C0EE` | Lower solid. |
| `13:C0F3` | `88 C5` | `13` | `13:C588` | `13:C0F2` | Expand lower box. |
| `13:C0F6` | `30 CA 04` | encoded | `04:CA30` | `13:C0F5` | Lower side. |
| `04:BFC8` | `5C CC 04` | encoded | `04:CC5C` | `04:BFC7` | Solid overlap. |
| `04:CA37` | `5C CC 04` | encoded | `04:CC5C` | `04:CA36` | Expanded overlap. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:CC96` | `034C96` | `04:CCCE`, `04:CC9C`, `04:CCA7` | 8 | 4 | 2 + 1 + 1 | 32 | Operand `06:0000`, first byte index 52374. For markers zero and eight, four solid and four expanded rectangles. Signed local X and Y precede two unsigned half-extents. The first word read overlaps Y. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 13:C000

Actor mode.

```asm
; Source    M   X   Instruction       Interpretation
13:C000   8   8   LDX $01           ; Offset two reaches the body update.
13:C002   8   8   JMP ($C005,X)
```

### 13:C0B2

Visibility.

```asm
; Source    M   X   Instruction       Interpretation
13:C0B2   8   8   JSL $02D58A
13:C0B6   8   8   BCC $13:C0BC      ; Carry clear continues. Carry set leaves via the marker-aware release.
13:C0B8   8   8   JML $02D917       ; If +$0C holds a word pointer, the release clears that one byte in bank $7E before clearing the slot. It can return with word indexes.
```

### 13:C0BC

Contact order.

```asm
; Source    M   X   Instruction       Interpretation
13:C0BC   8   8   LDA #$80
13:C0BE   8   8   TSB $2C           ; Set crush suppression on the capsule before either correction.
13:C0C0   8   8   REP #$21
13:C0C2  16   8   LDA $09DA         ; Load both player action bytes, then mask out the high one.
13:C0C5  16   8   AND #$00FF
13:C0C8  16   8   CMP #$001E
13:C0CB  16   8   BEQ $13:C0E3      ; Only player action $1E skips the upper pair here.
13:C0CD  16   8   LDA $0F
13:C0CF  16   8   AND #$000F        ; Use the low nibble as a raw byte offset. Exercised values are zero and eight.
13:C0D2  16   8   CLC
13:C0D3  16   8   ADC #$CC96
13:C0D6  16   8   STA $20           ; Select the narrow upper box.
13:C0D8  16   8   JSL $04BFAE       ; Apply the first bounded correction.
13:C0DC  16   8   JSR $C588         ; Advance the descriptor by 16 bytes, using word A.
13:C0DF  16   8   JSL $04CA30       ; Read the corrected player position again.
13:C0E3  16   8   LDA $0F           ; Re-read the marker for the lower pair.
13:C0E5  16   8   AND #$000F
13:C0E8  16   8   CLC
13:C0E9  16   8   ADC #$CC9A
13:C0EC  16   8   STA $20           ; Lower solid begins four bytes after its upper partner.
13:C0EE  16   8   JSL $04BFAE
13:C0F2  16   8   JSR $C588
13:C0F5  16   8   JSL $04CA30       ; The lower expanded pointer remains installed.
```

### 13:C0F9

Post-contact state.

```asm
; Source    M   X   Instruction       Interpretation
13:C0F9  16   8   SEP #$20          ; Return to M8 before the nested selector.
13:C0FB   8   8   LDX $02
13:C0FD   8   8   JSR ($C104,X)     ; Only now run the current capsule phase.
13:C100   8   8   JML $02D611       ; Tail-call the submission helper.
```

### 13:C588

Expanded descriptor.

```asm
; Source    M   X   Instruction       Interpretation
13:C588  16   8   LDA $20
13:C58A  16   8   CLC
13:C58B  16   8   ADC #$0010        ; Add $0010 with carry cleared. Every selected address remains in bank $06.
13:C58E  16   8   STA $20           ; Word A retains the new address. Carry, overflow, sign and zero are clear for the reviewed inputs.
13:C590  16   8   RTS
```

### 04:BFAE

Solid admission from a word-A caller.

```asm
; Source    M   X   Instruction       Interpretation
04:BFAE  16   8   PHP
04:BFAF  16   8   SEP #$20          ; Temporarily use M8, then widen indexes.
04:BFB1   8   8   REP #$10
04:BFB3   8  16   BIT $0CD3
04:BFB6   8  16   BVS $04:BFCD      ; Mounted flag bypasses the correction.
04:BFB8   8  16   LDA $0A3C
04:BFBB   8  16   BNE $04:BFCD      ; A nonzero player +$64 also bypasses it.
04:BFBD   8  16   LDA $09FF
04:BFC0   8  16   AND #$7F
04:BFC2   8  16   BEQ $04:BFCD      ; Require nonzero low-seven-bit HP.
04:BFC4   8  16   LDX #$09D8
04:BFC7   8  16   JSL $04CC5C
04:BFCB   8  16   BCS $04:BFD0      ; Carry set transfers to the existing bounded resolver. Either exit restores the saved status.
04:BFCD   8  16   PLP
```

### 04:C046

Underneath the solid.

```asm
; Source    M   X   Instruction       Interpretation
04:C046  16  16   SEP #$20
04:C048   8  16   LDA $2C           ; Read the capsule flags as a byte.
04:C04A   8  16   BMI $04:C05F      ; The bit set at $13:C0BE bypasses the damage route even with floor contact.
04:C04C   8  16   LDY $0010
04:C04F   8  16   LDA $002B,Y
04:C052   8  16   BIT #$04
04:C054   8  16   BEQ $04:C05F
04:C056   8  16   LDA #$7F
04:C058   8  16   STA $09FE
04:C05B   8  16   JSL $04D06F       ; Other actors without the flag may reach this service.
```

### 04:CA30

Independent side check.

```asm
; Source    M   X   Instruction       Interpretation
04:CA30  16   8   PHP
04:CA31  16   8   REP #$10          ; Only the indexes are widened. A is still a word.
04:CA33  16  16   LDX #$09D8
04:CA36  16  16   JSL $04CC5C       ; Call the rectangle test without the earlier health, mount or exclusion checks.
```

### 04:CC5C

Null first pointer.

```asm
; Source    M   X   Instruction       Interpretation
04:CC5C  16  16   PHY               ; The early return keeps M16 and clears carry.
04:CC5D  16  16   LDY $20
04:CC5F  16  16   BNE $04:CC64
04:CC61  16  16   PLY
04:CC62  16  16   CLC
04:CC63  16  16   RTL
```

### 04:CC64

Null second pointer.

```asm
; Source    M   X   Instruction       Interpretation
04:CC64  16  16   LDY $0020,X       ; The same rejection occurs when the player has no active rectangle.
04:CC67  16  16   BNE $04:CC6C
04:CC69  16  16   PLY
04:CC6A  16  16   CLC
04:CC6B  16  16   RTL
```

### 04:CC92

Descriptor dimensions.

```asm
; Source    M   X   Instruction       Interpretation
04:CC92   8  16   LDY $0020,X
04:CC95   8  16   LDX $20           ; Use the body’s descriptor word as X with DBR=$06.
04:CC97   8  16   PHD
04:CC98   8  16   PEA $0000
04:CC9B   8  16   PLD
04:CC9C   8  16   LDA $0002,X       ; Sum unsigned horizontal extents as bytes.
04:CC9F   8  16   CLC
04:CCA0   8  16   ADC $0002,Y
04:CCA3   8  16   STA $00
04:CCA5   8  16   STZ $01
04:CCA7   8  16   LDA $0003,X       ; Sum vertical extents separately. The displacement calculation uses word arithmetic.
04:CCAA   8  16   CLC
04:CCAB   8  16   ADC $0003,Y
04:CCAE   8  16   STA $02
04:CCB0   8  16   STZ $03
04:CCB2   8  16   REP #$21
```

### 04:CCCE

Horizontal centre.

```asm
; Source    M   X   Instruction       Interpretation
04:CCCE  16  16   LDA $0000,X       ; Load the packed centre and sign-extend its low byte before accounting for facing.
04:CCD1  16  16   AND #$00FF
04:CCD4  16  16   BIT #$0080
04:CCD7  16  16   BEQ $04:CCDC
04:CCD9  16  16   ORA #$FF00
```

### 04:CD24

Vertical centre.

```asm
; Source    M   X   Instruction       Interpretation
04:CD24  16  16   LDA $0001,X       ; Load the next byte through a word read and sign-extend.
04:CD27  16  16   AND #$00FF
04:CD2A  16  16   BIT #$0080
04:CD2D  16  16   BEQ $04:CD32
04:CD2F  16  16   ORA #$FF00
04:CD32  16  16   BIT $08
```

### 04:CD5F

Non-null return.

```asm
; Source    M   X   Instruction       Interpretation
04:CD5F  16  16   SEP #$20          ; After a full comparison, narrow A on return, even though the capsule called the side test with M16.
04:CD61   8  16   PLD
04:CD62   8  16   PLX
04:CD63   8  16   PLY
04:CD64   8  16   RTL               ; Carry still reports overlap.
```

### 04:CA3A

Successful side path.

```asm
; Source    M   X   Instruction       Interpretation
04:CA3A   8  16   BCC $04:CA50      ; A null descriptor also branches here with carry clear but M16. It skips all immediate loads.
04:CA3C   8  16   LDA #$80
04:CA3E   8  16   TSB $0A04         ; Set the player’s side bit.
04:CA41   8  16   LDA #$40
04:CA43   8  16   TSB $0A04         ; Initially set bit six.
04:CA46   8  16   LDY $0000         ; The signed horizontal result selects the side.
04:CA49   8  16   BPL $04:CA50
04:CA4B   8  16   LDA #$40
04:CA4D   8  16   TRB $0A04         ; Clear bit six on a negative result.
04:CA50   8  16   PLP               ; Restore the capsule’s original M16 X8.
```

### 04:CA51

Capsule caller.

```asm
; Source    M   X   Instruction       Interpretation
04:CA51  16   8   RTL               ; Return with D and DBR unchanged.
```

## Sources

- `docs/parity/native-code/x3/x3-capsule.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-shared-13c591.md`
- `docs/parity/native-code/x3/x3-actor-05.md`
- `docs/parity/native-code/x3/x3-ride-dock.md`
- `docs/parity/native-code/x3/x3-checkpoint-loader.md`
- `XSharp/Engine/Players/X3CapsuleCollisionControl.cs`
- `XSharp/Engine/Entities/Objects/ArmorCapsule.cs`
- `XSharp/Engine/Players/X3CapsuleWorldData.g.cs`

## Open questions

- Regression. test_x3_collision_dynamic.py probes 18 contact vectors with actor (1344,1922), player descriptor $B404 and a supplied floor latch. A closed capsule with player (0,-14) relative to the actor moves X by minus twelve across both corrections. Waiting reduces this to minus six. Waiting with an open body gives zero. At relative (0,-52) the upward correction is two pixels, but at (0,-51) the contact switches to horizontal. At Y=-29 the expanded upper side accepts X=39 and rejects X=40. No case reaches the crush service.
- The side test still sets $0A04 to $80 or $C0 at relative X=-25 or +25 and Y=-14 with mounted bit set, nonzero $0A3C, or zero masked HP, provided a player descriptor remains. A null descriptor instead rejects the overlap. The remote case releases its marker and skips all contacts.
- XSharp. X3CapsuleCollisionControl.ResolveBody follows the alternating correction and expanded tests. ArmorCapsule.Advance suppresses the entire call while mounted or dying, after clearing its own blocking and wall flags. Establish when a live player still has a descriptor and whether another system consumes those flags before assigning behavioral significance to the isolated mismatch. Script values beyond the exercised low nibbles are unverified.
