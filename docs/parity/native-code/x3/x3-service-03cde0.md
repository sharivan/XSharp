# X3 — Buffalo movement effects and the small-slot allocator

On the reviewed X3 US image, Buffalo requests a trail every fifth movement call. It resets the clock before trying to obtain one of 40 shared $20-byte slots. A full pool consumes the attempt. Entry creates a different attached effect through the same allocator. The trail factory selects an already initialized $10 effect, places it relative to integer body coordinates before terrain correction and supplies signed 8.8 speeds. The normal small-effect pass tests one active byte, whereas allocation requires an entire zero word. All listed executable addresses are ROM bus entries. The $1818..$1D17 pool and low scratch bytes are WRAM accessed through the low-memory mapping. No relocated code entry is needed on this path.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Buffalo direct page | +$35 | 1 | Shared movement-call counter. Reset before attempting each fifth spawn. | `03:CDE0`, `03:CDE2`, `03:CDE8` |
| Buffalo direct page | +$3D | 1 | Mode flags for the attached helper. Entry sets bit 1. | `03:C977` |
| Buffalo direct page | +$11 | 1 | Facing bit 6 controls the horizontal offset sign. | `02:DFB9` |
| Buffalo direct page | +$05 | 2 | Integer world X after movement. | `02:DFCE` |
| Buffalo direct page | +$08 | 2 | Integer world Y after movement. | `02:DFD7` |
| Low WRAM scratch | +$00 | 2 | Horizontal offset magnitude of 40 pixels, negated for rightward facing. | `03:CDEF`, `02:DFC1`, `02:DFCA` |
| Low WRAM scratch | +$02 | 2 | Vertical offset of 32 downward pixels. | `03:CDF5`, `02:DFD3` |
| Low WRAM scratch | +$04 | 2 | Signed 8.8 horizontal speed, zero for this trail. | `03:CDF8`, `02:DFDC` |
| Low WRAM scratch | +$06 | 2 | Signed 8.8 upward speed, +192/256 pixel per update. | `03:CDFE`, `02:DFE2` |
| Small effect slot at $1818 + $20 * index (0..39) | +$00 | 2 | The allocation header must be entirely zero. Dispatch examines only the low active byte. Cleanup clears both. | `02:D85E`, `00:DB0F`, `02:D92A` |
| Small effect slot at $1818 + $20 * index (0..39) | +$00 | 1 | Active byte set by the successful claimant, not the scanner. | `03:CDB9`, `02:DF92` |
| Small effect slot at $1818 + $20 * index (0..39) | +$01 | 1 | Trail state 1 bypasses generic first-time setup. | `02:DF9C`, `02:F263` |
| Small effect slot at $1818 + $20 * index (0..39) | +$02 | 1 | Byte offset $10 into the effect substate word table. | `02:DFA1`, `02:F2A7` |
| Small effect slot at $1818 + $20 * index (0..39) | +$05 | 2 | Integer X placed 40 pixels behind the current facing. | `02:DFD0` |
| Small effect slot at $1818 + $20 * index (0..39) | +$08 | 2 | Integer Y placed 32 pixels below the body. | `02:DFD9` |
| Small effect slot at $1818 + $20 * index (0..39) | +$0A | 1 | Type $1C for the attached helper or $10 for the trail. Dispatch doubles this byte. | `03:CDBE`, `02:DF97`, `00:DB17` |
| Small effect slot at $1818 + $20 * index (0..39) | +$0F | 1 | Marker bit 7 triggers retirement before the next movement. | `02:F35B`, `02:D92E` |
| Small effect slot at $1818 + $20 * index (0..39) | +$12 | 1 | Layer field 4 for the attached helper and 2 for the trail. | `03:CDCE`, `02:DFB3` |
| Small effect slot at $1818 + $20 * index (0..39) | +$16 | 1 | Group is owner group plus one for the helper or fixed $17 for the trail. | `03:CDC4`, `02:DFAE` |
| Small effect slot at $1818 + $20 * index (0..39) | +$1A | 2 | The attached helper holds an owner WRAM address here. A trail uses this word as signed 8.8 horizontal speed. | `03:CDDA`, `02:DFDF` |
| Small effect slot at $1818 + $20 * index (0..39) | +$1C | 2 | The attached helper clears its cached mode here. A trail stores signed 8.8 upward speed instead. | `03:CDD6`, `02:DFE5` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:C97E` | `B1 CD` | `03` | `03:CDB1` | `03:C97D` | Tail jump to the one-time attached effect factory. |
| `03:CDB4` | `59 D8 02` | encoded | `02:D859` | `03:CDB3` | Small-effect slot scan for the attached helper. |
| `03:C985` | `E0 CD` | `03` | `03:CDE0` | `03:C984` | Count entry movement before the brake test. |
| `03:CB57` | `E0 CD` | `03` | `03:CDE0` | `03:CB56` | Count charge movement before collision correction. |
| `03:CE04` | `8A DF 02` | encoded | `02:DF8A` | `03:CE03` | Shared factory invoked every fifth movement call. |
| `02:DF8D` | `59 D8 02` | encoded | `02:D859` | `02:DF8C` | Small-effect slot scan for the trail. |
| `02:DFF0` | `67 B9 04` | encoded | `04:B967` | `02:DFEF` | Initialize selector zero with direct page switched to the effect. |
| `00:DA21` | `07 DB` | `00` | `00:DB07` | `00:DA20` | Enter the normal small-slot loop. |
| `00:F547` | `FF F5` | `00` | `00:F5FF` | `00:DB1B` | Type $10 selects byte offset $20 in the program-bank word table at $00:F527. |
| `00:F600` | `63 F2 02` | encoded | `02:F263` | `00:F5FF` | Near dispatch wrapper enters the bank-two routine. |
| `02:F2BC` | `5B F3` | `02` | `02:F35B` | `02:F2A9` | Substate $10 selects the ninth word of the table at $02:F2AC in bank $02. |
| `02:F360` | `28 D9 02` | encoded | `02:D928` | `02:F35F` | Tail jump to cleanup on a prior terminal marker. |
| `02:F364` | `4A B9 04` | encoded | `04:B94A` | `02:F363` | Advance selector timing before integration. |
| `02:F368` | `8E D7 02` | encoded | `02:D78E` | `02:F367` | Integrate signed velocities. |
| `02:F36C` | `36 D6 02` | encoded | `02:D636` | `02:F36B` | Tail jump to submission. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:C975

Arm the attached entry helper once before movement.

```asm
; Source    M   X   Instruction       Interpretation
03:C975   8   8   LDA #$02
03:C977   8   8   TSB $3D           ; Set bit 1 of the owner's effect mode.
03:C979   8   8   LDA #$02
03:C97B   8   8   STA $03           ; Advance the entry substate before attempting allocation.
03:C97D   8   8   JMP $CDB1         ; Tail jump to the attached effect factory. Failure does not roll back the substate.
```

### 03:CDB1

Compete for one small slot for the attached effect.

```asm
; Source    M   X   Instruction       Interpretation
03:CDB1   8   8   REP #$10          ; The entry caller uses byte A and indexes. Widen indexes for the slot address.
03:CDB3   8  16   JSL $02D859       ; The allocator returns M8/X16 and uses Z to report success.
03:CDB7   8  16   BNE $03:CDDD      ; A nonzero result skips all slot writes.
03:CDB9   8  16   INC $0000,X       ; Reserve the zero header by incrementing its first byte.
03:CDBC   8  16   LDA #$1C
03:CDBE   8  16   STA $000A,X       ; Set type $1C, distinct from the periodic $10 trail.
03:CDC1   8  16   LDA $16
03:CDC3   8  16   INC A
03:CDC4   8  16   STA $0016,X       ; Use the owner's group plus one.
03:CDC7   8  16   LDA $18
03:CDC9   8  16   STA $0018,X       ; Copy the owner's byte at +$18.
03:CDCC   8  16   LDA #$04
03:CDCE   8  16   STA $0012,X       ; Set layer field 4.
03:CDD1   8  16   STZ $000B,X       ; Select role zero.
03:CDD4   8  16   REP #$20          ; Widen A for the two word writes.
03:CDD6  16  16   STZ $001C,X       ; Initialize the cached mode word.
03:CDD9  16  16   TDC               ; Read the owning actor's direct page.
03:CDDA  16  16   STA $001A,X       ; Store that WRAM address in the attached effect's +$1A word.
```

### 03:CDDD

Return to the entry dispatcher with byte registers.

```asm
; Source    M   X   Instruction       Interpretation
03:CDDD  16  16   SEP #$30          ; Success arrives M16/X16 and failure M8/X16. SEP #$30 normalizes both paths.
03:CDDF   8   8   RTS               ; Return through the entry dispatcher's saved address.
```

### 03:C980

Count movement before testing the entrance brake threshold.

```asm
; Source    M   X   Instruction       Interpretation
03:C980   8   8   JSL $02D78E       ; Integrate stored velocity. $02:D78E preserves the caller status with PHP and PLP.
03:C984   8   8   JSR $CDE0         ; Count this movement before testing camera X plus 192.
03:C987   8   8   REP #$21          ; REP #$21 widens A and clears carry.
03:C989  16   8   LDA $1E5D
03:C98C  16   8   ADC #$00C0
03:C98F  16   8   CMP $05           ; Compare that threshold with integer X.
03:C991  16   8   SEP #$20
03:C993   8   8   BMI $03:C9A1      ; A negative difference continues the entrance for the normal room coordinates.
```

### 03:CB52

Count charge movement before terrain correction.

```asm
; Source    M   X   Instruction       Interpretation
03:CB52   8   8   JSL $02D78E       ; Apply the charge speed. The following byte mask confirms the caller uses M8.
03:CB56   8   8   JSR $CDE0         ; Request the trail at the proposed position if the counter reaches five.
03:CB59   8   8   JSL $04C0F7       ; Only now correct the body against terrain.
03:CB5D   8   8   LDA $2B
03:CB5F   8   8   BIT #$03
03:CB61   8   8   BEQ $03:CB7C      ; No side bit takes the non-impact path. The trail request has already run.
```

### 03:CDE0

Consume one movement call and stage four words every fifth call.

```asm
; Source    M   X   Instruction       Interpretation
03:CDE0   8   8   INC $35           ; Increment the byte counter initialized at $03:C904. Entry, charge, grab run, carry and released run share it.
03:CDE2   8   8   LDA $35
03:CDE4   8   8   CMP #$05          ; Equality with 5 is tested after the increment, not a greater-than threshold.
03:CDE6   8   8   BNE $03:CE07      ; Any other count returns without touching scratch or scanning the pool.
03:CDE8   8   8   STZ $35           ; Reset before allocation. A failed spawn still consumes the fifth movement.
03:CDEA   8   8   REP #$20          ; Widen only A for word parameters. The incoming indexes are bytes.
03:CDEC  16   8   LDA #$0028
03:CDEF  16   8   STA $0000         ; Stage the horizontal magnitude 40 pixels.
03:CDF2  16   8   LDA #$0020
03:CDF5  16   8   STA $0002         ; Stage a downward offset of 32 pixels.
03:CDF8  16   8   STZ $0004         ; Set horizontal speed to zero.
03:CDFB  16   8   LDA #$00C0
03:CDFE  16   8   STA $0006         ; Stage upward speed $00C0, or 192/256 pixel per update.
03:CE01  16   8   REP #$20          ; This second REP #$20 leaves A wide.
03:CE03  16   8   JSL $02DF8A       ; The factory enters M16/X8 and returns M8/X8 on both allocation outcomes.
```

### 03:CE07

Return with byte registers on both paths.

```asm
; Source    M   X   Instruction       Interpretation
03:CE07   8   8   RTS               ; The counter-only branch arrives directly. The factory restores byte widths before RTL.
```

### 02:DF8A

Look for the first free slot before consuming the scratch words.

```asm
; Source    M   X   Instruction       Interpretation
02:DF8A  16   8   REP #$10          ; Widen indexes. The Buffalo caller passed M16/X8.
02:DF8C  16  16   JSL $02D859       ; Call with both widths 16. The allocator explicitly narrows A on both exits.
```

### 02:D859

Scan 40 small effect headers for a zero word.

```asm
; Source    M   X   Instruction       Interpretation
02:D859  16  16   REP #$30          ; Force M16/X16. The attached helper reaches this same entry with byte A.
02:D85B  16  16   LDX #$1818        ; Start at slot zero, WRAM $1818.
02:D85E  16  16   LDA $0000,X       ; Read both active and state bytes. A zero low byte alone does not establish availability.
02:D861  16  16   BEQ $02:D8C1      ; Zero word selects the shared success return without reserving the slot.
02:D863  16  16   TXA
02:D864  16  16   CLC
02:D865  16  16   ADC #$0020        ; Advance by $20 bytes.
02:D868  16  16   TAX
02:D869  16  16   CPX #$1D18        ; $1D18 is exclusive. Last tested base is $1CF8.
02:D86C  16  16   BCC $02:D85E      ; Unsigned lower continues the ascending first-fit scan.
02:D86E  16  16   SEP #$20          ; Exhaustion restores M8 but retains X16.
02:D870   8  16   LDA #$01          ; A = 1 clears Z so the caller skips all slot writes. X now equals $1D18.
02:D872   8  16   RTL               ; Return failure.
```

### 02:D8C1

Return the free address with Z set.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; SEP #$22 sets M and Z, leaving the free slot address in the 16-bit X register.
02:D8C3   8  16   RTL               ; Return directly to the caller that will claim the header.
```

### 02:DF90

Initialize an active trail and mirror its horizontal offset.

```asm
; Source    M   X   Instruction       Interpretation
02:DF90   8  16   BNE $02:DFF4      ; Nonzero skips the complete factory, including the direct-page switch.
02:DF92   8  16   INC $0000,X       ; Increment the zero active byte to claim this slot.
02:DF95   8  16   LDA #$10
02:DF97   8  16   STA $000A,X       ; Set effect type $10.
02:DF9A   8  16   LDA #$01
02:DF9C   8  16   STA $0001,X       ; Start in state 1, bypassing generic setup at $02:F267.
02:DF9F   8  16   LDA #$10
02:DFA1   8  16   STA $0002,X       ; Select substate byte offset $10 in the table at $02:F2AC.
02:DFA4   8  16   STZ $0003,X       ; Clear the secondary step.
02:DFA7   8  16   LDA #$24
02:DFA9   8  16   STA $0011,X       ; Install fixed flags $24. The owner's facing is used separately for placement.
02:DFAC   8  16   LDA #$17
02:DFAE   8  16   STA $0016,X       ; Group $17 selects the three-byte descriptor at $3F:8045.
02:DFB1   8  16   LDA #$02
02:DFB3   8  16   STA $0012,X       ; Set layer field 2.
02:DFB6   8  16   STZ $0018,X       ; Clear the slot's +$18 byte.
02:DFB9   8  16   LDA $11
02:DFBB   8  16   BIT #$40          ; Test bit 6 of the owning body's flags.
02:DFBD   8  16   REP #$20          ; Widen A without changing the test result.
02:DFBF  16  16   BEQ $02:DFCA      ; Left-facing body uses the positive offset at $02:DFCA.
02:DFC1  16  16   LDA $0000
02:DFC4  16  16   EOR #$FFFF        ; On the right-facing path complement the entire magnitude.
02:DFC7  16  16   INC A             ; Add one to produce -40.
02:DFC8  16  16   BRA $02:DFCD      ; Skip the positive reload.
```

### 02:DFCA

Write integer anchors and signed speeds, then initialize selector zero.

```asm
; Source    M   X   Instruction       Interpretation
02:DFCA  16  16   LDA $0000         ; Left-facing body loads +40. The opposite branch joins at $02:DFCD with -40.
02:DFCD  16  16   CLC               ; Discard incoming carry before adding integer body X.
02:DFCE  16  16   ADC $05
02:DFD0  16  16   STA $0005,X       ; Write the two integer X bytes only. The fractional byte at +$04 is untouched.
02:DFD3  16  16   LDA $0002
02:DFD6  16  16   CLC
02:DFD7  16  16   ADC $08
02:DFD9  16  16   STA $0008,X       ; Write integer Y plus 32. The fractional byte at +$07 is untouched.
02:DFDC  16  16   LDA $0004
02:DFDF  16  16   STA $001A,X       ; Copy the zero horizontal speed.
02:DFE2  16  16   LDA $0006
02:DFE5  16  16   STA $001C,X       ; Copy +$00C0. Integration subtracts this word from Y.
02:DFE8  16  16   PHD               ; Save the owner direct page.
02:DFE9  16  16   TXA
02:DFEA  16  16   TCD               ; Install the full slot address as direct page while X is still wide.
02:DFEB  16  16   SEP #$30          ; Narrow both registers after the direct-page switch.
02:DFED   8   8   LDA #$00
02:DFEF   8   8   JSL $04B967       ; Selector zero uses the group $17 base $3F:A97E and relative offset $0010 to reach $3F:A98E. The selector helper preserves caller status.
02:DFF3   8   8   PLD               ; Restore the owning body's direct page before returning.
```

### 02:DFF4

Normalize the factory's return widths.

```asm
; Source    M   X   Instruction       Interpretation
02:DFF4   8  16   SEP #$10          ; Failure arrives M8/X16. Success already has M8/X8. Both leave byte indexes.
02:DFF6   8   8   RTL               ; Return to $03:CE07 with byte A and byte indexes.
```

### 00:DA16

Choose the ordinary or alternate small-effect pass.

```asm
; Source    M   X   Instruction       Interpretation
00:DA16   8   8   LDX $1F29         ; Read the pass selector at $1F29. The next pool uses adjacent $1F2A.
00:DA19   8   8   BEQ $00:DA20      ; Zero selects the normal pass at $00:DA20.
00:DA1B   8   8   JSR $DB2C         ; Nonzero invokes the alternate pass, outside this review.
00:DA1E   8   8   BRA $00:DA23      ; Skip the normal pass.
```

### 00:DA20

Enter the normal small-effect pass.

```asm
; Source    M   X   Instruction       Interpretation
00:DA20   8   8   JSR $DB07         ; JSR reaches the loop over the same address range as the allocator.
```

### 00:DB07

Dispatch active small slots in ascending WRAM order.

```asm
; Source    M   X   Instruction       Interpretation
00:DB07   8   8   REP #$20
00:DB09  16   8   LDA #$1818        ; Start at WRAM $1818.
00:DB0C  16   8   TCD               ; Set direct page to the current slot.
00:DB0D  16   8   SEP #$30          ; Use byte A and indexes for every slot callback.
00:DB0F   8   8   LDA $00           ; Only the active byte is tested here, unlike the allocator's word test.
00:DB11   8   8   BEQ $00:DB1E      ; Skip inactive entries.
00:DB13   8   8   LDA #$80
00:DB15   8   8   TRB $0E           ; Clear bit 7 of +$0E before dispatch.
00:DB17   8   8   LDA $0A
00:DB19   8   8   ASL A             ; Double the type byte. Type $10 becomes byte offset $20.
00:DB1A   8   8   TAX
00:DB1B   8   8   JSR ($F527,X)     ; JSR through the bank-zero word at $00:F547 for the Buffalo trail.
00:DB1E   8   8   REP #$21          ; Widen A and clear carry for direct-page arithmetic.
00:DB20  16   8   TDC
00:DB21  16   8   ADC #$0020        ; Advance by one $20-byte slot.
00:DB24  16   8   CMP #$1D18        ; Stop at the exclusive address $1D18.
00:DB27  16   8   BCC $00:DB0C      ; Continue while below the bound.
00:DB29  16   8   SEP #$30          ; Restore byte registers.
00:DB2B   8   8   RTS
```

### 00:F5FF

Bridge the near dispatcher to the bank-two effect routine.

```asm
; Source    M   X   Instruction       Interpretation
00:F5FF   8   8   JSL $02F263       ; Long call to effect type $10 with the active slot as direct page.
00:F603   8   8   RTS               ; Return to the near caller after the long routine returns.
```

### 02:F263

Dispatch a trail that the owner has already initialized.

```asm
; Source    M   X   Instruction       Interpretation
02:F263   8   8   LDA $01           ; Read the state written at $02:DF9C.
02:F265   8   8   BNE $02:F2A7      ; State 1 bypasses generic first-time initialization and selects the substate dispatcher.
```

### 02:F2A7

Select the active behavior from the effect substate.

```asm
; Source    M   X   Instruction       Interpretation
02:F2A7   8   8   LDX $02           ; Load the raw byte offset $10.
02:F2A9   8   8   JMP ($F2AC,X)     ; Use the program-bank word at $02:F2BC. No additional shift is applied.
```

### 02:F35B

Retire on an incoming terminal marker.

```asm
; Source    M   X   Instruction       Interpretation
02:F35B   8   8   LDA $0F           ; Read the marker before advancing the clock.
02:F35D   8   8   BPL $02:F363      ; A clear high bit permits one more advance and movement.
02:F35F   8   8   JML $02D928       ; A set high bit tail-jumps to cleanup without another movement or submission.
```

### 02:F363

Advance, move and submit the active trail.

```asm
; Source    M   X   Instruction       Interpretation
02:F363   8   8   JSL $04B94A       ; Advance the selector clock. A newly produced terminal marker is checked next pass.
02:F367   8   8   JSL $02D78E       ; Integrate velocity with subtraction on Y. No gravity update occurs here.
02:F36B   8   8   JML $02D636       ; Tail-jump to the common submission service.
```

### 02:D928

Free the small slot by clearing three words.

```asm
; Source    M   X   Instruction       Interpretation
02:D928   8   8   REP #$20          ; Use word stores.
02:D92A  16   8   STZ $00           ; Clear active and state together, satisfying the allocator's word test.
02:D92C  16   8   STZ $02           ; Clear the substate and secondary step.
02:D92E  16   8   STZ $0E           ; Clear +$0E and the marker at +$0F. Neither fractional position byte is cleared here.
02:D930  16   8   SEP #$20          ; Restore byte A for the caller.
02:D932   8   8   RTL               ; Return through the long call at $00:F5FF.
```

## Sources

- `docs/bosses/review/X3-BlizzardBuffalo-details.md`
- `XSharp.Bosses.X3/Controllers/BlizzardBuffaloControl.cs`
- `XSharp.Bosses.X3/Controllers/BlizzardMovementControl.cs`
- `XSharp.Bosses.X3/BlizzardMovementEffect.cs`
- `XSharp.Tests/X3BlizzardMovementControlTests.cs`

## Open questions

- The trail factory writes only the integer parts of the position. Neither the reviewed allocator nor $02:D928 clears the position fractions at +$04 and +$07. BlizzardBuffaloControl.Move emits a floored TrailOrigin. BlizzardMovementControl.InitializeTrail also rounds down at line 44. A previously used native slot might retain nonzero fractions. Whether this occurs during the encounter requires a slot history. No observed position discrepancy is claimed.
- Allocation rejects a zero active byte paired with a nonzero state byte, while ordinary dispatch skips that slot. BlizzardMovementEffect.OccupiedSlots builds a mask for BlizzardMovementEffect and BlizzardFragment. The ROM allocator tests every header regardless of type. Other active effect types could reduce native capacity. Whether the mixed header or additional types occur here remains unverified.
- The alternate effect pass at $00:DB2C and the attached helper's later role dispatch were not followed. No emulator or managed tests ran. Call ordering, field writes and pointer targets are static evidence only.
