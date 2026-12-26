# X3 — Vehicle-linked effect with delayed coordinate tracking

Static X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. Neither the fifteen-stream placement inventory nor the family-one table alone explains activation. Two bank-$03 constructors supply the missing link. The zero route bypasses the source check. The other route requires source +$4B equal to two and installs parameter four. Six caller sites include a periodic branch requiring +$37 bit seven and a nonzero +$4A divisible by four. Both constructors write D to +$0C and omit the initial coordinates. The child first sets up its script and copies integer X and Y only from the second normal visit. A negative incoming marker releases it even after that visit's coordinate copy. Alternate processing can submit it without advancing.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Effect D, 32 bytes, selected by X during allocation | +$00 | 1 | Newly created active byte one. Normal processing admits it. The alternate loop dispatches only if the high bit has been set separately. | `03:A68E`, `80:DB0F`, `80:DB38` |
| Effect D, 32 bytes, selected by X during allocation | +$01 | 1 | Zero enters setup, then the incremented phase uses position and marker handling on later controller visits. | `01:FB24`, `01:FB28`, `02:D92A` |
| Effect D, 32 bytes, selected by X during allocation | +$05 | 2 | Integer X copied from source +$05, leaving fraction +$04 intact. | `01:FB4B`, `01:FB4E` |
| Effect D, 32 bytes, selected by X during allocation | +$08 | 2 | Integer Y copied from source +$08, leaving fraction +$07 intact. | `01:FB50`, `01:FB53` |
| Effect D, 32 bytes, selected by X during allocation | +$0A | 1 | Effect ID $2C selects offset $58 in the bank-$80 $F527 directory. | `03:A693`, `80:DB17`, `80:DB3E` |
| Effect D, 32 bytes, selected by X during allocation | +$0B | 1 | Unmasked initial script selector. Both verified producer paths supply zero or four. A nonzero value also samples the vehicle submission byte. | `03:A699`, `01:FB32`, `01:FB3F` |
| Effect D, 32 bytes, selected by X during allocation | +$0C | 2 | Optional absolute low-memory source base, copied from D by the constructor. The release routine does not use this as a stage marker. | `03:A6AB`, `01:FB47`, `01:FB5B` |
| Effect D, 32 bytes, selected by X during allocation | +$0E | 1 | Prior submission sign. Positive active slots use this for alternate-pass resubmission only. | `80:DB15`, `80:DB47`, `02:D92E` |
| Effect D, 32 bytes, selected by X during allocation | +$0F | 1 | A negative marker on entry to the active visit releases the record before another pose step. | `01:FB57`, `01:FB59` |
| Effect D, 32 bytes, selected by X during allocation | +$11 | 1 | Initial combined attribute byte copied from source +$11 OR +$33. | `03:A6A5` |
| Effect D, 32 bytes, selected by X during allocation | +$12 | 1 | Submission selector reset during setup. Parameter four replaces it with the fixed vehicle value. | `03:A69E`, `01:FB30`, `01:FB39` |
| Effect D, 32 bytes, selected by X during allocation | +$16 | 1 | Common selector $3D for this effect. | `01:FB3D` |
| Effect D, 32 bytes, selected by X during allocation | +$18 | 1 | Byte copied from $7F:8225 on initialization. | `01:FB2A`, `01:FB2E` |
| Creator direct page in bank-$03 routines | +$4B | 1 | The parameter-four constructor requires exact equality to two. | `03:A67C`, `03:A67E` |
| Creator direct page in bank-$03 routines | +$4A | 1 | A nonzero countdown tested before decrement. Only multiples of four attempt the periodic request. | `03:9E20`, `03:9E2B` |
| Creator direct page in bank-$03 routines | +$49 | 1 | Both substate transitions shown require this byte to be zero. | `03:9EBF`, `03:9F50` |
| Absolute memory | $0CDA | 1 | Fixed vehicle record $0CC8 plus $12, sampled independently of the owner address. | `01:FB36` |
| Creator direct page in bank-$03 routines | +$37 | 1 | Bit seven must be set for this periodic constructor call site. | `03:9E1A`, `03:9E1C` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F57F` | `81 F6` | `80` | `80:F681` | `80:DB1B` | ID $2C in the $F527 directory. The bridge is bank-local. |
| `80:F57F` | `81 F6` | `80` | `80:F681` | `80:DB42` | ID $2C in the $F527 directory. The bridge is bank-local. |
| `80:F682` | `24 FB 01` | encoded | `01:FB24` | `80:F681` | Three-byte controller address embedded in the long call. |
| `01:FB42` | `67 B9 04` | encoded | `04:B967` | `01:FB41` | Tail transfer for initial pose setup. |
| `01:FB5C` | `28 D9 02` | encoded | `02:D928` | `01:FB5B` | Direct slot clearing, without touching a placement marker. |
| `01:FB60` | `4A B9 04` | encoded | `04:B94A` | `01:FB5F` | Single pose step. |
| `01:FB64` | `36 D6 02` | encoded | `02:D636` | `01:FB63` | Tail transfer to visibility submission. |
| `03:A689` | `59 D8 02` | encoded | `02:D859` | `03:A688` | Search the matching $1818 pool. |
| `03:949B` | `78 A6` | `03` | `03:A678` | `03:949A` | Parameter zero. |
| `03:A81F` | `78 A6` | `03` | `03:A678` | `03:A81E` | Parameter zero after the health clear. |
| `03:99D8` | `7C A6` | `03` | `03:A67C` | `03:99D7` | Gated motion request. |
| `03:9E29` | `7C A6` | `03` | `03:A67C` | `03:9E28` | Gated periodic request. |
| `03:9EC8` | `7C A6` | `03` | `03:A67C` | `03:9EC7` | Substate four request. |
| `03:9F59` | `7C A6` | `03` | `03:A67C` | `03:9F58` | Substate ten request. |
| `80:DB4C` | `36 D6 02` | encoded | `02:D636` | `80:DB4B` | Long call using the bank encoded in the instruction. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DB17

ID lookup in the inventory's bank-$80 ROM mirror.

```asm
; Source    M   X   Instruction       Interpretation
80:DB17   8   8   LDA $0A           ; Read the current slot's local selector.
80:DB19   8   8   ASL A             ; Double the byte to index little-endian words.
80:DB1A   8   8   TAX
80:DB1B   8   8   JSR ($F527,X)     ; Use the program-bank directory at $F527 with byte displacement $58.
```

### 80:DB3E

ID lookup in the inventory's bank-$80 ROM mirror.

```asm
; Source    M   X   Instruction       Interpretation
80:DB3E   8   8   LDA $0A           ; Read the current slot's local selector.
80:DB40   8   8   ASL A             ; Double the byte to index little-endian words.
80:DB41   8   8   TAX
80:DB42   8   8   JSR ($F527,X)     ; Use the program-bank directory at $F527 with byte displacement $58.
```

### 80:F681

Short bridge into the selected controller.

```asm
; Source    M   X   Instruction       Interpretation
80:F681   8   8   JSL $01FB24       ; The full long-call operand selects the execution bank.
80:F685   8   8   RTS               ; Return to the slot pass after RTL.
```

### 80:DB07

Ordinary pass walks the 32-byte effect records.

```asm
; Source    M   X   Instruction       Interpretation
80:DB07   8   8   REP #$20
80:DB09  16   8   LDA #$1818        ; Select the pool at $1818.
80:DB0C  16   8   TCD               ; D points at the current effect.
80:DB0D  16   8   SEP #$30          ; Force byte registers before dispatch.
80:DB0F   8   8   LDA $00
80:DB11   8   8   BEQ $80:DB1E      ; A zero active byte skips the handler.
80:DB13   8   8   LDA #$80
80:DB15   8   8   TRB $0E           ; Clear the prior submission bit before selecting the handler.
```

### 80:DB1E

Ordinary loop advance.

```asm
; Source    M   X   Instruction       Interpretation
80:DB1E   8   8   REP #$21          ; Use word A and clear carry.
80:DB20  16   8   TDC
80:DB21  16   8   ADC #$0020        ; Step by $20.
80:DB24  16   8   CMP #$1D18
80:DB27  16   8   BCC $80:DB0C      ; The exclusive end $1D18 gives forty slots.
80:DB29  16   8   SEP #$30          ; Leave byte A and indexes.
80:DB2B   8   8   RTS
```

### 80:DB2C

Alternate pass admits only slots with a negative active byte.

```asm
; Source    M   X   Instruction       Interpretation
80:DB2C   8   8   REP #$20
80:DB2E  16   8   LDA #$1818        ; Begin at the same first record.
80:DB31  16   8   TCD               ; Select the current record.
80:DB32  16   8   SEP #$30          ; Use byte A and indexes.
80:DB34   8   8   LDA $00
80:DB36   8   8   BEQ $80:DB4F      ; Zero skips all processing for this record.
80:DB38   8   8   BPL $80:DB47      ; Positive slots take the visibility-only path.
80:DB3A   8   8   LDA #$80
80:DB3C   8   8   TRB $0E           ; Clear the submission bit for a slot whose handler will execute.
```

### 80:DB45

After alternate dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:DB45   8   8   BRA $80:DB4F      ; Skip the visibility-only case.
```

### 80:DB47

Positive slots can be resubmitted without advancing their controller.

```asm
; Source    M   X   Instruction       Interpretation
80:DB47   8   8   LDA $0E
80:DB49   8   8   BPL $80:DB4F      ; Skip submission if +$0E bit seven is clear.
80:DB4B   8   8   JSL $02D636       ; Call the common visibility helper without loading the owner or advancing the pose.
80:DB4F   8   8   REP #$21
80:DB51  16   8   TDC
80:DB52  16   8   ADC #$0020        ; Step one effect record.
80:DB55  16   8   CMP #$1D18
80:DB58  16   8   BCC $80:DB31      ; Stop at the same $1D18 boundary.
80:DB5A  16   8   SEP #$30          ; Return byte registers.
80:DB5C   8   8   RTS
```

### 01:FB24

One-time setup consumes the raw parameter before any position synchronization.

```asm
; Source    M   X   Instruction       Interpretation
01:FB24   8   8   LDA $01
01:FB26   8   8   BNE $01:FB45      ; Any nonzero phase skips initialization.
01:FB28   8   8   INC $01           ; A fresh zero phase becomes one.
01:FB2A   8   8   LDA $7F8225       ; Read a runtime resource byte through an explicit long address.
01:FB2E   8   8   STA $18           ; Store it at +$18.
01:FB30   8   8   STZ $12           ; Reset the submission selector even if the source copied one.
01:FB32   8   8   LDA $0B
01:FB34   8   8   BEQ $01:FB3B      ; Parameter zero leaves selector zero.
01:FB36   8   8   LDA $0CDA         ; A nonzero parameter samples $0CDA, the byte at +$12 of the fixed vehicle record.
01:FB39   8   8   STA $12           ; Store the sampled submission selector.
01:FB3B   8   8   LDA #$3D
01:FB3D   8   8   STA $16           ; Set +$16 to $3D.
01:FB3F   8   8   LDA $0B           ; Pass the unmasked parameter as the initial script selector.
01:FB41   8   8   JML $04B967       ; Tail transfer to the initializer. Its RTL returns directly to the veneer.
```

### 01:FB45

Later visits follow a nonzero owner address and test the previous marker.

```asm
; Source    M   X   Instruction       Interpretation
01:FB45   8   8   REP #$30          ; Widen A and both indexes.
01:FB47  16  16   LDX $0C           ; Load a 16-bit slot address from +$0C.
01:FB49  16  16   BEQ $01:FB55      ; A null address leaves both coordinates unchanged.
01:FB4B  16  16   LDA $0005,X       ; Read the source's integer X without testing occupancy.
01:FB4E  16  16   STA $05           ; Replace only the integer word, preserving +$04.
01:FB50  16  16   LDA $0008,X       ; Read the corresponding Y word.
01:FB53  16  16   STA $08           ; Leave the child's Y fraction at +$07 unchanged.
01:FB55  16  16   SEP #$30          ; Restore byte A and indexes on both paths.
01:FB57   8   8   LDA $0F           ; Read the marker before advancing.
01:FB59   8   8   BPL $01:FB5F      ; A clear sign bit permits another animation update.
01:FB5B   8   8   JML $02D928       ; A set sign bit tail-calls direct release after the optional position copy.
```

### 01:FB5F

Advance first, then attempt submission.

```asm
; Source    M   X   Instruction       Interpretation
01:FB5F   8   8   JSL $04B94A       ; Advance the script once. A newly loaded negative marker is not tested until a later visit.
01:FB63   8   8   JML $02D636       ; The visibility helper supplies the long return. There is no separate camera-retirement test here.
```

### 02:D859

Allocation uses the entire first word as the free test.

```asm
; Source    M   X   Instruction       Interpretation
02:D859   8   8   REP #$30          ; Return paths share a word index but narrow A.
02:D85B  16  16   LDX #$1818        ; Start at $1818.
02:D85E  16  16   LDA $0000,X
02:D861  16  16   BEQ $02:D8C1      ; A zero header yields the slot address.
02:D863  16  16   TXA
02:D864  16  16   CLC
02:D865  16  16   ADC #$0020        ; Advance by 32 bytes.
02:D868  16  16   TAX
02:D869  16  16   CPX #$1D18
02:D86C  16  16   BCC $02:D85E      ; Continue below the exclusive limit.
02:D86E  16  16   SEP #$20
02:D870   8  16   LDA #$01          ; Return a nonzero byte on exhaustion.
02:D872   8  16   RTL
```

### 02:D8C1

Successful search.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; SEP sets Z and narrows A, preserving word X.
02:D8C3   8  16   RTL
```

### 02:D928

Marker-aware release is bypassed.

```asm
; Source    M   X   Instruction       Interpretation
02:D928   8   8   REP #$20
02:D92A  16   8   STZ $00           ; Clear active and phase bytes.
02:D92C  16   8   STZ $02           ; Clear the next local word.
02:D92E  16   8   STZ $0E           ; Clear flags and script marker. The source pointer itself is not followed during release.
02:D930  16   8   SEP #$20          ; Return with byte A.
02:D932   8   8   RTL
```

### 03:A678

Parameter zero bypasses the source-mode test.

```asm
; Source    M   X   Instruction       Interpretation
03:A678   8   8   LDA #$00          ; Select parameter zero.
03:A67A   8   8   BRA $03:A685      ; Go straight to allocation.
```

### 03:A67C

The second constructor is gated by the source record.

```asm
; Source    M   X   Instruction       Interpretation
03:A67C   8   8   LDA $4B           ; Read the source byte at +$4B.
03:A67E   8   8   CMP #$02
03:A680   8   8   BEQ $03:A683      ; Only the exact value two passes.
03:A682   8   8   RTS               ; All other values return without reserving a slot.
```

### 03:A683

Select parameter four or use the earlier zero.

```asm
; Source    M   X   Instruction       Interpretation
03:A683   8   8   LDA #$04          ; The accepted second route requests parameter four.
03:A685   8   8   STA $0000         ; Save the parameter in absolute scratch.
03:A688   8   8   JSL $02D859       ; Search the 32-byte pool. A returns as a byte with word indexes.
```

### 03:A68C

Initialize ID $2C and attach it to the current direct page.

```asm
; Source    M   X   Instruction       Interpretation
03:A68C   8  16   BNE $03:A6B0      ; Exhaustion restores byte indexes and returns without activating a child.
03:A68E   8  16   INC $0000,X       ; Increment the low active byte from zero to one, leaving phase zero.
03:A691   8  16   LDA #$2C
03:A693   8  16   STA $000A,X       ; Use the effect directory ID $2C.
03:A696   8  16   LDA $0000
03:A699   8  16   STA $000B,X       ; Install the selected zero or four.
03:A69C   8  16   LDA $12
03:A69E   8  16   STA $0012,X       ; Copy the source's +$12. First dispatch clears it and may then sample $0CDA.
03:A6A1   8  16   LDA $11
03:A6A3   8  16   ORA $33           ; Merge the source attribute byte with +$33.
03:A6A5   8  16   STA $0011,X       ; Store the merged byte.
03:A6A8   8  16   REP #$20
03:A6AA  16  16   TDC               ; Read the 16-bit direct-page base of the creator.
03:A6AB  16  16   STA $000C,X       ; Store the source address in the link field. No initial X or Y copy occurs.
03:A6AE  16  16   SEP #$20          ; Restore byte A.
03:A6B0   8  16   SEP #$10          ; Restore byte indexes on either result.
03:A6B2   8   8   RTS
```

### 03:948D

One parameter-zero request follows setup of two 30-count bytes.

```asm
; Source    M   X   Instruction       Interpretation
03:948D   8   8   LDA #$04
03:948F   8   8   TSB $1FE1         ; Set bit two of $1FE1.
03:9492   8   8   LDA #$1E
03:9494   8   8   STA $47           ; Load 30 into +$47.
03:9496   8   8   STA $32           ; Mirror the count into +$32.
03:9498   8   8   STZ $26           ; Clear +$26.
03:949A   8   8   JSR $A678         ; Use the unconditional zero-parameter constructor.
```

### 03:A814

A second zero-parameter request follows clearing the source health byte.

```asm
; Source    M   X   Instruction       Interpretation
03:A814   8   8   LDA #$00
03:A816   8   8   STA $27           ; Set +$27 to zero.
03:A818   8   8   LDA #$20
03:A81A   8   8   TSB $4C           ; Set bit five of +$4C.
03:A81C   8   8   STZ $3F           ; Clear +$3F.
03:A81E   8   8   JSR $A678         ; Call the same constructor and return.
03:A821   8   8   RTS
```

### 03:99D1

Request parameter four after a motion change.

```asm
; Source    M   X   Instruction       Interpretation
03:99D1  16   8   SEP #$20          ; Resume byte A after storing a word velocity.
03:99D3   8   8   LDA #$80
03:99D5   8   8   TRB $4C           ; Clear bit seven of +$4C.
03:99D7   8   8   JSR $A67C         ; Call the +$4B-gated constructor.
```

### 03:9E20

Only nonzero multiples of four in a local countdown attempt this request.

```asm
; Source    M   X   Instruction       Interpretation
03:9E20   8   8   LDA $4A
03:9E22   8   8   BEQ $03:9E36      ; Zero bypasses the request and decrement.
03:9E24   8   8   AND #$03          ; Test both low bits.
03:9E26   8   8   BNE $03:9E2B      ; A nonzero remainder skips only the request.
03:9E28   8   8   JSR $A67C         ; Request parameter four, subject to +$4B and free slots.
03:9E2B   8   8   DEC $4A           ; Consume one count even if the request was skipped or failed.
```

### 03:9EBF

Transition to substate four.

```asm
; Source    M   X   Instruction       Interpretation
03:9EBF   8   8   LDA $49
03:9EC1   8   8   BNE $03:9ED8      ; A nonzero +$49 skips this transition.
03:9EC3   8   8   LDA #$04
03:9EC5   8   8   STA $03           ; Set the source substate to four.
03:9EC7   8   8   JSR $A67C         ; Attempt the same gated allocation.
```

### 03:9F50

Transition to substate ten.

```asm
; Source    M   X   Instruction       Interpretation
03:9F50   8   8   LDA $49
03:9F52   8   8   BNE $03:9F69      ; Require +$49 to be zero here too.
03:9F54   8   8   LDA #$0A
03:9F56   8   8   STA $03           ; Set the source substate to ten.
03:9F58   8   8   JSR $A67C         ; Attempt the gated allocation.
```

### 03:99CA

Word velocity setup immediately before the gated request.

```asm
; Source    M   X   Instruction       Interpretation
03:99CA  16   8   STZ $1A           ; Clear horizontal motion.
03:99CC  16   8   LDA #$0553        ; Load +$0553 into the word accumulator.
03:99CF  16   8   STA $1C           ; Store upward velocity before restoring byte A.
```

### 03:9E1A

Input gate for the periodic attempt.

```asm
; Source    M   X   Instruction       Interpretation
03:9E1A   8   8   LDA $37
03:9E1C   8   8   BIT #$80          ; Test bit seven of +$37.
03:9E1E   8   8   BEQ $03:9E36      ; A clear bit bypasses the periodic countdown branch.
```

## Sources

- `docs/parity/native-code/x3/x3-ride-dock.md`
- `XSharp/Engine/Entities/Objects/ChimeraRideArmor.cs`
- `XSharp/Engine/Entities/Objects/X3RideArmorMotion.cs`
- `XSharp.Tests/X3RideArmorMotionTests.cs`
- `MegaEDXCore/MegaEDX/MMXCore.cs`

## Open questions

- The periodic path is consistent with XSharp's Hawk motion, but no independent mapping from every +$4B producer to a named model or visual appearance is asserted. No execution, timing or rendering was tested.
- The link is an unversioned slot address. No local occupancy check guards a stale link. Source reuse during this object's lifetime is not demonstrated.
- Another writer at $04:E9D3 also assigns ID $2C, but its allocator is $02:D8DE for the separate projectile pool. Its writes are not evidence for this effect. The reviewed call sites do not rule out other creators.
