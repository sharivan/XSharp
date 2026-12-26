# X1 — Anglerge linked small actor and release motion

X1 USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. There is no direct family 1 placement for $1C. Regular $21, catalogued as Anglerge, creates it at $82:B67D. Both stage 01 placements enter the same constructor. The decimal tuples (stage, index, type, ID, parameter, X, Y) are (1,19,3,33,128,3022,633) and (1,33,3,33,130,4382,633). Both have flags 4 and match zero. The parent stores the child address and drives its introduction. The child reads the parent response byte and low seven HP bits. Zero HP switches to independent ballistic motion with a parity-based visibility check and no subsequent animation tick in that branch.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Regular parent $21 at $0E68 + $40 * i, 0 <= i < 15 | +$0B | 1 | Bit 7 selects the offset introduction. The remaining bits select the two-byte parameter entries. The two placements use low values zero and two. | `82:AE71`, `82:AE73`, `82:AEA6`, `82:AEA8` |
| Regular parent $21 at $0E68 + $40 * i, 0 <= i < 15 | +$1A | 2 | Absolute small-record address stored by the constructor and reused for the initial shift, linked motion and final low-byte snap. | `82:B689`, `82:AE83`, `82:B75B`, `82:AF70` |
| Regular parent $21 at $0E68 + $40 * i, 0 <= i < 15 | +$27 | 1 | Health starts at 64. Child release depends on the low seven bits only. | `82:AE5D`, `82:AFC2`, `82:F389`, `82:F38C` |
| Regular parent $21 at $0E68 + $40 * i, 0 <= i < 15 | +$2A | 1 | Previous and current hit response. The active branch clears an old response and increments this byte on a positive weapon result. | `82:AE69`, `82:AFA0`, `82:AFAD`, `82:F380` |
| Regular parent $21 at $0E68 + $40 * i, 0 <= i < 15 | +$33 | 3 | Vertical introduction offset in subpixels, with fraction at +$33 and integer word at +$34. Subtraction propagates borrow into +$35. | `82:AEBC`, `82:AF5C`, `82:AF62`, `82:AF6A` |
| Small $1C at $1928 + $20 * i, 0 <= i < 31 | +$01 | 1 | Even primary byte offset into the three-word dispatch. Initialization and release both continue to the shared linked tail on the same visit. | `82:F353`, `82:F360`, `82:F392` |
| Small $1C at $1928 + $20 * i, 0 <= i < 31 | +$05 | 2 | Integer X starts at parent X plus 50. No fractional byte is written in the constructor. | `82:B696` |
| Small $1C at $1928 + $20 * i, 0 <= i < 31 | +$07 | 3 | Fraction followed by integer Y. Initial parent offset is eight pixels, with another 80 for both observed placements. The linked movement narrows X before accessing the high byte. | `82:B69F`, `82:AE8B`, `82:B764`, `82:B767`, `82:B76E`, `82:AF77` |
| Small $1C at $1928 + $20 * i, 0 <= i < 31 | +$0C | 2 | Parent record address copied from D. It is only dereferenced in the linked state. | `82:B68D`, `82:B68E`, `82:F37E` |
| Small $1C at $1928 + $20 * i, 0 <= i < 31 | +$11 | 1 | Attribute copied from $7F:8331 and masked when the parent response byte is nonzero. Release reloads it unmasked. | `82:F37A`, `82:F387`, `82:F398` |
| Small $1C at $1928 + $20 * i, 0 <= i < 31 | +$1A | 6 | Two signed 8.8 words for horizontal and upward speed followed by vertical and horizontal acceleration bytes. Set once on transition to independent movement. | `82:F39D`, `82:F3A2`, `82:F3A4`, `82:F3A8`, `82:F3BE` |
| Shared lower WRAM | $0B9B | 1 | Low bit selects the free-motion visibility tail. Its value does not suppress movement. | `82:F3C2`, `82:F3C5`, `82:F3C6` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F407` | `DB F4` | `80` | `80:F4DB` | `80:D36F` | Bridge selected by the two-byte entry in bank $80. |
| `80:F4DC` | `53 F3 82` | encoded | `82:F353` | `80:F4DB` | Long operand of the bridge JSL. |
| `80:F935` | `6C FA` | `80` | `80:FA6C` | `80:D55A` | Regular parent selector $21. |
| `80:FA6D` | `11 AE 82` | encoded | `82:AE11` | `80:FA6C` | Regular parent routine. |
| `82:AE16` | `1C AE` | `82` | `82:AE1C` | `82:AE13` | Byte offset $00. Parent introduction. |
| `82:AE18` | `91 AF` | `82` | `82:AF91` | `82:AE13` | Byte offset $02. Parent combat. |
| `82:AE1A` | `42 B3` | `82` | `82:B342` | `82:AE13` | Byte offset $04. Parent defeat. |
| `82:AE21` | `29 AE` | `82` | `82:AE29` | `82:AE1E` | Byte offset $00. Allocate linked objects. |
| `82:AE23` | `C4 AE` | `82` | `82:AEC4` | `82:AE1E` | Byte offset $02. Check camera. |
| `82:AE25` | `54 AF` | `82` | `82:AF54` | `82:AE1E` | Byte offset $04. Move linked objects. |
| `82:AE27` | `3C AF` | `82` | `82:AF3C` | `82:AE1E` | Byte offset $06. Wait for the camera to return. |
| `82:F358` | `5E F3` | `82` | `82:F35E` | `82:F355` | Byte offset $00. Initialize. |
| `82:F35A` | `76 F3` | `82` | `82:F376` | `82:F355` | Byte offset $02. Read the linked owner. |
| `82:F35C` | `B4 F3` | `82` | `82:F3B4` | `82:F355` | Byte offset $04. Fly free. |
| `82:AE49` | `7D B6` | `82` | `82:B67D` | `82:AE48` | Construct small $1C. |
| `82:B67E` | `D3 82 82` | encoded | `82:82D3` | `82:B67D` | First free small record. |
| `82:AF55` | `59 B7` | `82` | `82:B759` | `82:AF54` | Drive linked introduction motion. |
| `82:F373` | `07 8F 84` | encoded | `84:8F07` | `82:F372` | Select the initial program. |
| `82:F3AD` | `EA 8E 84` | encoded | `84:8EEA` | `82:F3AC` | Advance only while linked or releasing. |
| `82:F3B1` | `B4 80 82` | encoded | `82:80B4` | `82:F3B0` | Visibility tail. |
| `82:F3B5` | `6E 80 82` | encoded | `82:806E` | `82:F3B4` | Pre-motion culling. |
| `82:F3BB` | `98 83 82` | encoded | `82:8398` | `82:F3BA` | Clear only the child record. |
| `82:F3BF` | `74 81 82` | encoded | `82:8174` | `82:F3BE` | Apply acceleration and move. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D36B

Dispatch with byte A and X using the local record ID.

```asm
; Source    M   X   Instruction       Interpretation
80:D36B   8   8   LDA $0A           ; Read the selector from actor direct page.
80:D36D   8   8   ASL A             ; Double the byte for the word directory.
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; ID $1C selects the program-bank word at $80:F407.
```

### 80:D392

Dispatch with byte A and X using the local record ID.

```asm
; Source    M   X   Instruction       Interpretation
80:D392   8   8   LDA $0A           ; Read the selector from actor direct page.
80:D394   8   8   ASL A             ; Double the byte for the word directory.
80:D395   8   8   TAX
80:D396   8   8   JSR ($F3CF,X)     ; ID $1C selects the program-bank word at $80:F407.
```

### 80:F4DB

Bridge from the bank $80 scan.

```asm
; Source    M   X   Instruction       Interpretation
80:F4DB   8   8   JSL $82F353       ; Call the assigned long controller address with D at the actor.
80:F4DF   8   8   RTS               ; Return to the scanner. RTS does not depend on widths left by the controller.
```

### 80:D35B

Ordinary small-pool scan. The first record is at $1928 and D becomes its base.

```asm
; Source    M   X   Instruction       Interpretation
80:D35B   8   8   REP #$20
80:D35D  16   8   LDA #$1928
80:D360  16   8   TCD               ; Use each record as the active direct page.
80:D361  16   8   SEP #$30          ; Both A and indexes are byte sized for the ID lookup.
80:D363   8   8   LDA $00
80:D365   8   8   BEQ $80:D372      ; Skip empty records.
80:D367   8   8   LDA #$80
80:D369   8   8   TRB $0E           ; Clear bit 7 of the visibility marker before ordinary dispatch.
```

### 80:D380

The alternate scan requires negative occupancy for normal processing.

```asm
; Source    M   X   Instruction       Interpretation
80:D380   8   8   REP #$20
80:D382  16   8   LDA #$1928
80:D385  16   8   TCD               ; Install the slot as direct page.
80:D386  16   8   SEP #$30          ; Restore both byte widths before examining the flag.
80:D388   8   8   LDA $00
80:D38A   8   8   BEQ $80:D3A3      ; Skip unoccupied slots.
80:D38C   8   8   BPL $80:D39B      ; A newly created positive record skips controller dispatch in this pass.
80:D38E   8   8   LDA #$80
80:D390   8   8   TRB $0E           ; Negative records clear the high visibility bit before dispatch.
```

### 80:D39B

Visibility-only branch and record stride.

```asm
; Source    M   X   Instruction       Interpretation
80:D39B   8   8   LDA $0E
80:D39D   8   8   BPL $80:D3A3      ; Skip even the visibility call when the flag is nonnegative.
80:D39F   8   8   JSL $8280B4       ; Only the display service runs here.
80:D3A3   8   8   REP #$21
80:D3A5  16   8   TDC
80:D3A6  16   8   ADC #$0020        ; Add 32 bytes to the current direct page.
80:D3A9  16   8   CMP #$1D08        ; Stop before $1D08. The small pool contains 31 records.
80:D3AC  16   8   BCC $80:D385      ; Repeat the filtered pass for another slot.
80:D3AE  16   8   SEP #$30
80:D3B0   8   8   RTS
```

### 80:D556

The parent belongs to the separate regular directory. Byte widths follow the regular scan setup.

```asm
; Source    M   X   Instruction       Interpretation
80:D556   8   8   LDA $0A           ; Read parent record +$0A.
80:D558   8   8   ASL A             ; Two bytes per regular selector.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; ID $21 selects $80:F935.
```

### 80:FA6C

Regular $21 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FA6C   8   8   JSL $82AE11       ; Call the Anglerge controller.
80:FA70   8   8   RTS               ; Return to the regular scan. RTS is independent of the return widths.
```

### 82:AE11

Primary parent state selection.

```asm
; Source    M   X   Instruction       Interpretation
82:AE11   8   8   LDX $01
82:AE13   8   8   JMP ($AE16,X)     ; Three bank $82 words use even byte offsets into the parent table.
```

### 82:AE1C

Introduction substate dispatch.

```asm
; Source    M   X   Instruction       Interpretation
82:AE1C   8   8   LDX $02
82:AE1E   8   8   JMP ($AE21,X)     ; Four bank $82 pointers use the parent secondary byte.
```

### 82:AE29

The common constructor runs before checking parameter bit 7.

```asm
; Source    M   X   Instruction       Interpretation
82:AE29   8   8   PHB               ; Save DBR across the setup transfer.
82:AE2A   8   8   REP #$31
82:AE2C  16  16   LDA #$CBAA
82:AE2F  16  16   STA $20           ; Store a descriptor pointer in the parent.
82:AE31  16  16   LDX #$CB74
82:AE34  16  16   LDY #$0AA1
82:AE37  16  16   LDA #$000D
82:AE3A  16  16   MVN $86,$00       ; Move fourteen descriptor bytes from $86:CB74 to $00:0AA1.
82:AE3D  16  16   LDA #$012C
82:AE40  16  16   STA $3B           ; Initialize a parent word to 300.
82:AE42  16  16   SEP #$30
82:AE44   8   8   PLB               ; Restore DBR after narrowing both register groups.
82:AE45   8   8   JSR $B7DB         ; Run the parameter-dependent preparation helper before spawning children.
82:AE48   8   8   JSR $B67D         ; Create the small $1C actor and save its address at +$1A.
82:AE4B   8   8   JSR $B706         ; Create another linked actor through a different pool and store it at +$1C.
82:AE4E   8   8   JSR $B731         ; Request small $1E and store its address at +$0F.
82:AE51   8   8   LDA #$01
82:AE53   8   8   STA $0E           ; Initialize the parent visibility byte.
82:AE55   8   8   STZ $11           ; Clear attributes.
82:AE57   8   8   LDA #$04
82:AE59   8   8   STA $26           ; Set parent contact value four.
82:AE5B   8   8   LDA #$40
82:AE5D   8   8   STA $27           ; Initialize HP to 64. Child +$0C points to this record.
82:AE5F   8   8   STA $29           ; Retain another copy of the initial value.
82:AE61   8   8   LDA #$07
82:AE63   8   8   STA $28           ; Set parent weapon row seven.
82:AE65   8   8   STZ $2C           ; Clear parent scratch.
82:AE67   8   8   STZ $3A           ; Clear local state.
82:AE69   8   8   STZ $2A           ; Clear the response byte observed by the $1C child.
82:AE6B   8   8   STZ $19           ; Clear the local byte preceding the saved child address.
82:AE6D   8   8   LDA #$FF
82:AE6F   8   8   STA $18           ; Write the parent resource marker.
82:AE71   8   8   LDA $0B
82:AE73   8   8   BMI $82:AE7A      ; Both known parameters $80 and $82 take the raised-offset initialization path.
82:AE75   8   8   LDA #$02
82:AE77   8   8   STA $01           ; A clear sign would instead enter parent primary two directly.
82:AE79   8   8   RTL
```

### 82:B67D

Allocate one small-pool record.

```asm
; Source    M   X   Instruction       Interpretation
82:B67D   8   8   JSL $8282D3       ; $82:82D3 scans 31 headers at $20-byte steps. Success sets Z, failure returns one with Z clear. Both leave byte A and word X.
```

### 82:B681

Establish both directions of the link and initialize integer coordinates.

```asm
; Source    M   X   Instruction       Interpretation
82:B681   8  16   INC $0000,X       ; No branch checks allocation success before using the returned X. This differs from guarded small allocations.
82:B684   8  16   LDA #$1C
82:B686   8  16   STA $000A,X       ; Choose ID $1C in the small pool.
82:B689   8  16   STX $1A           ; Store the two-byte child address in the parent at +$1A.
82:B68B   8  16   REP #$21          ; Widen A and clear carry for the first coordinate.
82:B68D  16  16   TDC               ; Transfer the current parent direct page to word A.
82:B68E  16  16   STA $000C,X       ; Store that address in child +$0C.
82:B691  16  16   LDA $05
82:B693  16  16   ADC #$0032        ; Add 50 pixels to the parent integer X.
82:B696  16  16   STA $0005,X       ; Store only the child integer X. Its fractional byte is untouched.
82:B699  16  16   LDA $08
82:B69B  16  16   CLC
82:B69C  16  16   ADC #$0008        ; Add eight pixels to the parent Y.
82:B69F  16  16   STA $0008,X       ; Store only integer Y.
82:B6A2  16  16   SEP #$30          ; Restore both register groups to byte widths.
82:B6A4   8   8   RTS
```

### 82:AE7A

For high-bit placements the constructor adjusts all three children and uses the low seven bits as a table selector.

```asm
; Source    M   X   Instruction       Interpretation
82:AE7A   8   8   LDA #$02
82:AE7C   8   8   STA $02           ; Select the camera-check substate.
82:AE7E   8   8   STA $0BA1         ; Copy offset two into the shared byte.
82:AE81   8   8   REP #$31          ; Widen A and indexes and clear carry.
82:AE83  16  16   LDX $1A           ; Reload the address of small $1C.
82:AE85  16  16   LDA $0008,X
82:AE88  16  16   ADC #$0050        ; Add 80 to its previous Y, yielding parent Y plus 88.
82:AE8B  16  16   STA $0008,X       ; The two starting integer positions are therefore (3072,721) and (4432,721) if the parents start at the placement coordinates.
82:AE8E  16  16   LDX $1C           ; Load the companion address.
82:AE90  16  16   LDA $0008,X
82:AE93  16  16   CLC
82:AE94  16  16   ADC #$0050
82:AE97  16  16   STA $0008,X       ; Apply the same 80-pixel shift to that record.
82:AE9A  16  16   LDX $0F           ; Load the remaining companion.
82:AE9C  16  16   LDA $0008,X
82:AE9F  16  16   CLC
82:AEA0  16  16   ADC #$0050
82:AEA3  16  16   STA $0008,X       ; Shift its integer Y too.
82:AEA6  16  16   LDA $0B
82:AEA8  16  16   AND #$007F        ; Mask away the placement sign and the following byte of the word load.
82:AEAB  16  16   ASL A             ; Double the low selector for two-byte table entries.
82:AEAC  16  16   TAX
82:AEAD  16  16   LDA $CBEC,X       ; DBR $86 gives 600 at $CBEC and $CBF0, the two observed indices.
82:AEB0  16  16   STA $1F28         ; Write the first selected word.
82:AEB3  16  16   LDA $CBF2,X       ; The corresponding $CBF2 and $CBF6 words both read 671.
82:AEB6  16  16   STA $1F2A         ; Store the second selection.
82:AEB9  16  16   LDA #$0050
82:AEBC  16  16   STA $34           ; Initialize the integer offset at +$34 to 80.
82:AEBE  16  16   JSR $B40D         ; Compute the display offset using parent +$34.
82:AEC1  16  16   SEP #$30          ; Narrow the registers before returning.
82:AEC3   8   8   RTL
```

### 82:AEC4

First camera threshold in the high-bit introduction.

```asm
; Source    M   X   Instruction       Interpretation
82:AEC4   8   8   REP #$20
82:AEC6  16   8   JSR $B40D         ; Update display offset before testing the threshold.
82:AEC9  16   8   LDA $05
82:AECB  16   8   CLC
82:AECC  16   8   ADC #$FEE0        ; Subtract 288 modulo 65536.
82:AECF  16   8   CMP $1E4D
82:AED2  16   8   BCC $82:AEDE      ; When camera X exceeds this threshold, proceed to the nearer check.
82:AED4  16   8   LDX #$00
82:AED6  16   8   STX $0BA1         ; Otherwise clear the shared byte.
82:AED9  16   8   LDX #$06
82:AEDB  16   8   STX $02           ; Enter secondary six until the camera passes the threshold.
82:AEDD  16   8   RTL
```

### 82:AF3C

Wait state for the outer threshold.

```asm
; Source    M   X   Instruction       Interpretation
82:AF3C   8   8   REP #$21
82:AF3E  16   8   LDA $05
82:AF40  16   8   ADC #$FEE0        ; Add negative 288 with carry clear.
82:AF43  16   8   CMP $1E4D
82:AF46  16   8   SEP #$20
82:AF48   8   8   BCS $82:AF53      ; Hold while the camera is at or left of the threshold.
82:AF4A   8   8   LDA #$02
82:AF4C   8   8   STA $02           ; Return to substate two.
82:AF4E   8   8   LDA #$02
82:AF50   8   8   STA $0BA1         ; Restore the shared byte.
82:AF53   8   8   RTL
```

### 82:AF54

The parent moves linked records while its offset counts down.

```asm
; Source    M   X   Instruction       Interpretation
82:AF54   8   8   JSR $B759         ; Update all three linked records before checking the parent offset.
82:AF57   8   8   JSR $B82F         ; Another helper can request a separate small actor on selected global-counter values.
82:AF5A   8   8   REP #$20
82:AF5C  16   8   LDA $33
82:AF5E  16   8   SEC
82:AF5F  16   8   SBC #$0108        ; Subtract 264 subpixels from the low word of the three-byte offset.
82:AF62  16   8   STA $33           ; Store the fraction and low integer byte.
82:AF64  16   8   SEP #$20
82:AF66   8   8   LDA $35
82:AF68   8   8   SBC #$00          ; Propagate borrow into the high byte.
82:AF6A   8   8   STA $35           ; Save the high byte.
82:AF6C   8   8   BPL $82:AF8B      ; While the result is nonnegative remain in the introduction.
82:AF6E   8   8   REP #$10
82:AF70   8  16   LDX $1A           ; Load the $1C slot address with word X and byte A.
82:AF72   8  16   LDA $08
82:AF74   8  16   CLC
82:AF75   8  16   ADC #$08          ; Add eight to the low parent Y byte.
82:AF77   8  16   STA $0008,X       ; Only the low integer Y byte is snapped back. This does not overwrite Y fraction or high byte.
82:AF7A   8  16   LDX $1C
82:AF7C   8  16   STZ $002B,X       ; Clear a field in the other companion.
82:AF7F   8  16   SEP #$10
82:AF81   8   8   LDA #$02
82:AF83   8   8   STA $01           ; Enter active combat.
82:AF85   8   8   STZ $02           ; Clear secondary state.
82:AF87   8   8   STZ $0BA1         ; Clear the shared byte.
82:AF8A   8   8   RTL
```

### 82:AF8B

Nonterminal introduction visit.

```asm
; Source    M   X   Instruction       Interpretation
82:AF8B   8   8   REP #$20
82:AF8D  16   8   JSR $B40D         ; Update display offset from the current parent word.
82:AF90  16   8   RTL
```

### 82:B759

First linked-object movement in the parent introduction.

```asm
; Source    M   X   Instruction       Interpretation
82:B759   8   8   REP #$30
82:B75B  16  16   LDX $1A           ; Word X receives the stored child address.
82:B75D  16  16   LDA $0007,X       ; Read the linked Y fraction and low integer byte.
82:B760  16  16   SEC
82:B761  16  16   SBC #$0108        ; Subtract $0108, or 1.03125 pixels.
82:B764  16  16   STA $0007,X       ; Commit the low word to the child.
82:B767  16  16   SEP #$30          ; SEP #$30 narrows both A and X. The processor clears the high byte of X here.
82:B769   8   8   LDA $0009,X       ; The high-byte read consequently indexes $0009 using only the low byte of the saved address.
82:B76C   8   8   SBC #$00          ; Propagate borrow from the previous word subtraction.
82:B76E   8   8   STA $0009,X       ; This byte store uses the narrowed index too. Treating it as an unconditional write to child +$09 would hide the width change.
```

### 82:AF9C

Parent response sequence following the combat substate call.

```asm
; Source    M   X   Instruction       Interpretation
82:AF9C   8   8   LDA $2A
82:AF9E   8   8   BEQ $82:AFA5      ; Skip restoration when the previous response byte was zero.
82:AFA0   8   8   STZ $2A           ; Clear a prior response before processing the new hit.
82:AFA2   8   8   JSR $B7C1         ; Restore the saved state through the companion helper.
82:AFA5   8   8   JSL $849B43       ; Check new weapon contact.
82:AFA9   8   8   BEQ $82:AFC4      ; Zero skips the response changes.
82:AFAB   8   8   BMI $82:AFBC      ; A negative result enters the defeat branch.
82:AFAD   8   8   INC $2A           ; A positive result sets the byte read by the linked actor at $82:F380.
82:AFAF   8   8   LDA #$0A
82:AFB1   8   8   STA $3D           ; Set the parent response countdown to ten.
82:AFB3   8   8   LDA #$05
82:AFB5   8   8   STA $28           ; Switch the resistance row.
82:AFB7   8   8   JSR $B7A2         ; Run the response helper.
82:AFBA   8   8   BRA $82:AFC4      ; Continue to the timer tail.
```

### 82:AFBC

A negative response releases the child indirectly through HP.

```asm
; Source    M   X   Instruction       Interpretation
82:AFBC   8   8   LDA #$04
82:AFBE   8   8   STA $01           ; Select parent defeat.
82:AFC0   8   8   STZ $03           ; Clear tertiary state.
82:AFC2   8   8   STZ $27           ; Clear the parent HP byte, enabling the linked launch on its next admitted visit.
```

### 82:F353

Small $1C controller. A byte state indexes the program-bank word table directly.

```asm
; Source    M   X   Instruction       Interpretation
82:F353   8   8   LDX $01           ; Read primary offset from the small record.
82:F355   8   8   JMP ($F358,X)     ; Jump through the three words at $82:F358.
```

### 82:F35E

Initialize and immediately fall into the linked update.

```asm
; Source    M   X   Instruction       Interpretation
82:F35E   8   8   LDA #$02
82:F360   8   8   STA $01           ; Set primary two for subsequent visits.
82:F362   8   8   LDA #$04
82:F364   8   8   STA $12           ; Set draw selector four.
82:F366   8   8   LDA $7F8231       ; Read the runtime resource byte using a long address.
82:F36A   8   8   STA $18           ; Copy that value once.
82:F36C   8   8   LDA #$33
82:F36E   8   8   STA $16           ; Install the program group.
82:F370   8   8   LDA #$02
82:F372   8   8   JSL $848F07       ; Select program two. The routine preserves the byte widths and execution continues into the linked state.
```

### 82:F376

The linked state reads only two bytes from the parent after loading the link.

```asm
; Source    M   X   Instruction       Interpretation
82:F376   8   8   LDA $7F8331       ; Reload the default attribute each visit.
82:F37A   8   8   STA $11           ; Set the current attribute before checking parent response.
82:F37C   8   8   REP #$10          ; Widen the index registers only.
82:F37E   8  16   LDX $0C           ; Read the two-byte parent address with no null or generation test.
82:F380   8  16   LDA $002A,X       ; Read the parent response byte at +$2A.
82:F383   8  16   BEQ $82:F389      ; A zero response keeps the default attribute.
82:F385   8  16   LDA #$0E
82:F387   8  16   TRB $11           ; Otherwise clear bits 1 through 3 for this visit.
82:F389   8  16   LDA $0027,X       ; Read parent health.
82:F38C   8  16   AND #$7F          ; Ignore the high flag bit. A raw value of $80 therefore also triggers release.
82:F38E   8  16   BNE $82:F3AA      ; Positive low health retains the linked state and skips all motion setup.
82:F390   8  16   LDA #$04
82:F392   8  16   STA $01           ; Select primary four. The current visit still uses the linked animation and visibility tail.
82:F394   8  16   LDA $7F8331
82:F398   8  16   STA $11           ; Restore the default attribute again, cancelling any response tint on the release visit.
82:F39A   8  16   LDX #$0100
82:F39D   8  16   STX $1A           ; Set horizontal velocity to +256 subpixels per update.
82:F39F   8  16   LDX #$0200
82:F3A2   8  16   STX $1C           ; Set upward velocity to +512 subpixels per update.
82:F3A4   8  16   STZ $1F           ; Set horizontal acceleration to zero.
82:F3A6   8  16   LDA #$10
82:F3A8   8  16   STA $1E           ; Set downward acceleration to 16 subpixels per update squared.
82:F3AA   8  16   SEP #$10          ; Restore byte indexes.
82:F3AC   8   8   JSL $848EEA       ; Advance the animation once, including initialization and the visit detecting release.
82:F3B0   8   8   JML $8280B4       ; Run the common visibility check. The free-motion parity branch can jump directly here.
```

### 82:F3B4

Independent motion checks retirement before the first move and every subsequent move.

```asm
; Source    M   X   Instruction       Interpretation
82:F3B4   8   8   JSL $82806E       ; The bounds helper compares unsigned X minus camera left plus 64 against 384 and Y minus camera top plus 64 against 352.
82:F3B8   8   8   BCC $82:F3BE      ; Both axes inside the margins keep the actor alive.
82:F3BA   8   8   JML $828398       ; Release the record through $82:8398 without following its former owner link.
```

### 82:F3BE

The launched helper no longer follows or animates with its parent.

```asm
; Source    M   X   Instruction       Interpretation
82:F3BE   8   8   JSL $828174       ; $82:8174 subtracts acceleration before moving. On the first free update X advances one pixel and Y decreases by 496 subpixels. The helper preserves processor status.
82:F3C2   8   8   LDA $0B9B         ; Read the global parity source after movement.
82:F3C5   8   8   LSR A             ; Move bit zero into carry.
82:F3C6   8   8   BCC $82:F3B0      ; On even parity jump directly to visibility at $82:F3B0, bypassing the animation tick at $82:F3AC.
82:F3C8   8   8   RTL               ; Odd parity returns after the same movement. Neither branch advances the script or tests terrain.
```

## Sources

- `docs/bosses/X1.md`
- `EnemyExtractor/Data/catalog.json`
- `XSharp.LevelSandbox/Assets/Levels/X1/01.xlevel`
- `EnemyExtractor/RomImage.cs`
- `docs/enemies/native/snowball-controller.md`

## Open questions

- No unique anatomical name for the child was verified. Other pools reuse numeric ID $1C. The helper on the regular-allocation path at $82:FC17 and the attack allocation near $87:BB7C do not establish a link to this small-pool controller.
- Both placements and the source path were checked statically. Encounter admission, exact player route, exhaustion of small slots, actor order in a particular frame and actual visible timing were not tested. The existing X1 boss inventory reports no confirmed encounter factory.
- The high-byte indexed access after narrowing X at $82:B767 deserves runtime verification. The code below records the processor-width consequence without assuming how a particular capture resolves it.
