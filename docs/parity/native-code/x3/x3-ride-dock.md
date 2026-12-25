# X3 — Ride Armor station admission, selection and rearming

In the pinned X3 USA revision, station substate zero requires Chimera and a clear failure flag. The low contact bits choose different checks for the pilot and the player on foot. Centering requires a stationary integer player X. Only the path with an active vehicle and its mounted flag set reaches the delay and shake tests. Opening clears the selected row, even though initialization can copy the vehicle model. Rearming uses the carry from the horizontal subtraction. These are static branch and data-flow findings for XSharp. After cancellation, the existing LevelSmoke case expects Hawk to remain selected and expects an on-foot shake wait. Both expectations differ from the reviewed station paths. The rearm boundaries agree with the XSharp entity update, at 39 pixels left and 73 pixels right after contact clears.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Station direct page | +$01 | 1 | Actor phase as an even byte offset. Setup writes $02 to select the recurring update. | `03:D6B3`, `02:E17D` |
| Station direct page | +$02 | 1 | Even substate offset for the table at $03:D73C. The reviewed values are $00 through $0E, with confirmation queuing $10 and the later deployment read at $1C. | `03:D6C8`, `03:D737`, `03:D78A`, `03:D818`, `03:D821`, `03:D883`, `03:D906`, `03:D924`, `03:D94B`, `03:D972`, `03:DA34` |
| Station direct page | +$03 | 1 | Deferred substate after closing. Shot stores $10 for deployment and Jump stores $0C for release. | `03:D8F8`, `03:D904`, `03:D922` |
| Station direct page | +$05 | 2 | Station center X in integer pixels, independent of the event trigger coordinate. | `03:D6FD`, `03:D79B`, `03:D7D0`, `03:D850`, `03:D95E`, `03:DA4C` |
| Station direct page | +$08 | 2 | Station center Y in integer pixels. The vehicle appears 39 pixels above this coordinate. | `03:D702`, `03:D867`, `03:DA51` |
| Station direct page | +$0E | 1 | Zero skips the player-specific contact calls before the vehicle pass. | `03:D71D` |
| Station direct page | +$20 | 2 | Collision descriptor address $C463, supplied as a 16-bit immediate. | `03:D704`, `03:D707` |
| Station direct page | +$2C | 1 | Contact and history bits. After the shifts and calls, bit 0 selects the vehicle path and bit 1 the player path. Either low bit prevents rearming. The rearm test reads a word but masks only these two bits. | `03:D6D8`, `03:D71B`, `03:D723`, `03:D72D`, `03:D731`, `03:D76A`, `03:D77C`, `03:D957`, `04:C021` |
| Station direct page | +$34 | 1 | Selected row from 0 through 3, corresponding to Chimera, Kangaroo, Hawk and Frog. Initialization can copy the active model, but the opening path clears the row before input. | `03:D6DA`, `03:D6E6`, `03:D87B`, `03:D8C6`, `03:D8D5`, `03:D8D9`, `03:D8E8`, `03:D8EC`, `03:DA45` |
| Station direct page | +$35 | 1 | Substate countdown in scheduled station updates. Loaded with 20 for centering, 52 for opening and closing, then 60 when initializing deployment. | `03:D70B`, `03:D7C9`, `03:D7FC`, `03:D800`, `03:D879`, `03:D87F`, `03:D90E`, `03:D91E`, `03:DA3A` |
| Station direct page | +$36 | 2 | Two independent scanline bytes, first upper, then lower. Both begin at station Y minus 36 minus camera Y modulo 256. | `03:D873`, `03:D875`, `03:D88C`, `03:D88E`, `03:D892`, `03:D89F`, `03:D930`, `03:D932` |
| Station direct page | +$38 | 2 | Packed left and right window bytes copied as a single word for each scanline. | `03:D865`, `03:D899`, `03:D8A6`, `03:D912`, `03:D916` |
| Station direct page | +$3A | 1 | Cleared in setup, incremented once the opening finishes and cleared when closing starts. | `03:D6DC`, `03:D887`, `03:D90A` |
| Station direct page | +$3B | 2 | Little-endian byte offset into the five-byte common actor descriptors. Type $2F gives ($2F - 1) times 5 = $00E6. | `02:E16F`, `03:D6CD`, `03:D6D2`, `03:D713` |
| Station direct page | +$3D | 2 | Saved camera bound restored by the release helper. | `03:D80E`, `03:DAAA` |
| Low WRAM | $1FD7 | 1 | Ownership bits 0 through 3 represent Chimera, Kangaroo, Hawk and Frog. Chip bits 4 through 7 do not satisfy any row mask. | `03:D75C`, `03:D8D0`, `03:D8E3` |
| Low WRAM | $1FE1 | 1 | Failure bit 2 vetoes even a valid Chimera inventory. | `03:D763`, `03:D766` |
| Low WRAM | $0CC8 | 1 | Nonzero marks an active vehicle. This blocks on-foot entry and participates in the mounted centering tests. | `03:D6DE`, `03:D782`, `03:D7EB`, `03:DA3C` |
| Low WRAM | $0CD3 | 1 | Vehicle flag bit 6 transfers to V with BIT. Set means the vehicle is piloted for these checks. | `03:D770`, `03:D7F0` |
| Low WRAM | $0CF4 | 1 | The mounted path requires bit 2 before either counting down or checking shake. Missing this bit leaves the timer unchanged. | `03:D7F5`, `03:D7F8` |
| Low WRAM | $0D13 | 1 | Vehicle model number, not a bit mask. Read when seeding the selector and written from its low row number during deployment. | `03:D6E3`, `03:DA47` |
| Low WRAM | $0A8E | 1 | Nonzero blocks the on-foot route. The mounted contact path bypasses this byte. | `03:D777` |
| Low WRAM | $09DD | 2 | Player integer X used in both centering and rearming. | `03:D7D3`, `03:D7E1`, `03:D961` |
| Low WRAM | $09FA | 2 | Saved player integer X for the stationary-position check. | `03:D7E4` |
| Low WRAM | $1E88 | 1 | Active shake mask. Any nonzero byte holds the eligible mounted path after the delay. | `03:D804` |
| Low WRAM | $1E78 | 2 | Camera bound saved, replaced by $1E60 for the interaction and restored at release. | `03:D80B`, `03:D813`, `03:DAAC` |
| Low WRAM | $0A13 | 1 | Button edges in decreasing priority here are $40 for Shot, $80 for Jump, $08 for Up and $04 for Down. | `03:D8B1`, `03:D8B4`, `03:D8B8`, `03:D8BC`, `03:D8C0` |
| ROM data bank $06 | $B0BC | 4 | Record stride is four bytes, word X then word Y. The index is 4 * (stage - 1), with no local bounds check. | `03:D6F0`, `03:D6F6`, `03:D6FA`, `03:D6FF` |
| ROM data bank $06 | $B0F4 | 1 | One signed horizontal offset per stage, indexed by stage minus one. Bit 7 also supplies a flag to the child records. | `03:D83F`, `03:D84A`, `03:DAB7`, `03:DABA` |
| ROM data bank $06 | $C46D | 4 | One ownership mask per zero-based row. Entries $01, $02, $04, $08 are checked individually. | `03:D8CD`, `03:D8E0` |
| ROM data bank $06 | $E374 | 5 | Type-$2F descriptor, base $E28E plus $00E6. The first two bytes supply an actor field and a lookup index. The trailing three refresh actor offsets +$26 through +$28. | `02:E17F`, `02:E184`, `02:E189`, `02:E18E`, `02:E193` |
| Child slot at X | +$0B | 1 | Child index 4 down to 0 with bit 7 copied from the stage offset. | `03:DAD5`, `03:DAD8` |
| Child slot at X | +$0C | 2 | Station direct-page address captured by TDC and written into the linked child. | `03:DADD`, `03:DADE` |
| Auxiliary pool at $1D18 | +$01 | 1 | One byte per 16-byte record cleared on admission only for active type $08 slots. End address $1E18 is exclusive. | `03:DBCC`, `03:DBD1`, `03:DBD8`, `03:DBDF`, `03:DBE3` |
| Vehicle slot at $0CC8 | +$20 | 2 | Collision descriptor address, temporarily advanced by five during the vehicle pass and restored afterward. | `04:BF8A`, `04:BF91`, `04:BFA2`, `04:BFA9` |
| Low WRAM | $0010 | 2 | Shared contact scratch word identifying the other body. The player base is $09D8 and the vehicle base is $0CC8. | `04:BF85`, `04:BFC4`, `04:BFD2`, `04:C023` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:D6B8` | `C4 D6` | `03` | `03:D6C4` | `03:D6B5` | Offset $00 of the program-bank word table. Initialize the station. |
| `03:D6BA` | `11 D7` | `03` | `03:D711` | `03:D6B5` | Offset $02 of the program-bank word table. Refresh contacts and dispatch the substate. |
| `03:D73C` | `5C D7` | `03` | `03:D75C` | `03:D739` | Offset $00 of the program-bank word table. Check inventory, failure and contact. |
| `03:D73E` | `CE D7` | `03` | `03:D7CE` | `03:D739` | Offset $02 of the program-bank word table. Wait for the centered player. |
| `03:D740` | `21 D8` | `03` | `03:D821` | `03:D739` | Offset $04 of the program-bank word table. Initialize the opening and reset the row. |
| `03:D742` | `7F D8` | `03` | `03:D87F` | `03:D739` | Offset $06 of the program-bank word table. Expand the window. |
| `03:D744` | `B1 D8` | `03` | `03:D8B1` | `03:D739` | Offset $08 of the program-bank word table. Handle selector input. |
| `03:D746` | `1E D9` | `03` | `03:D91E` | `03:D739` | Offset $0A of the program-bank word table. Close the window. |
| `03:D748` | `37 D9` | `03` | `03:D937` | `03:D739` | Offset $0C of the program-bank word table. Release the player and restore the camera. |
| `03:D74A` | `55 D9` | `03` | `03:D955` | `03:D739` | Offset $0E of the program-bank word table. Wait for contact clearance and separation. |
| `03:D74C` | `79 D9` | `03` | `03:D979` | `03:D739` | Offset $10 of the program-bank word table. Start the confirmation path. |
| `03:D758` | `30 DA` | `03` | `03:DA30` | `03:D739` | Offset $1C of the program-bank word table. Initialize the selected vehicle when loading ends. |
| `00:FBF3` | `B3 D6 03` | encoded | `03:D6B3` | `00:FBF2` | Station entry in the actor wrapper. |
| `03:D6C5` | `5C E1 02` | encoded | `02:E15C` | `03:D6C4` | Initialize the actor and calculate its descriptor offset. |
| `03:D716` | `7F E1 02` | encoded | `02:E17F` | `03:D715` | Refresh the previously indexed actor descriptor. |
| `03:D726` | `AE BF 04` | encoded | `04:BFAE` | `03:D725` | Run the player overlap pass. |
| `03:D72A` | `30 CA 04` | encoded | `04:CA30` | `03:D729` | Perform the additional player contact check. |
| `03:D734` | `72 BF 04` | encoded | `04:BF72` | `03:D733` | Run the vehicle overlap pass. |
| `03:D79E` | `4B D2 04` | encoded | `04:D24B` | `03:D79D` | Request player or vehicle motion using station X. |
| `03:D7A2` | `C9 D4 04` | encoded | `04:D4C9` | `03:D7A1` | Clear transient object records during admission. |
| `03:DAA5` | `11 D6 02` | encoded | `02:D611` | `03:DAA4` | Shared long tail transfer. |
| `03:D70E` | `B2 DA` | `03` | `03:DAB2` | `03:D70D` | Create station children. |
| `03:D78F` | `C5 DB` | `03` | `03:DBC5` | `03:D78E` | Clear the selected auxiliary state bytes. |
| `03:D82A` | `5E DB` | `03` | `03:DB5E` | `03:D829` | Initialize the window buffer and return with data bank $06. |
| `03:D950` | `A8 DA` | `03` | `03:DAA8` | `03:D94F` | Restore the camera bound. |
| `04:BF9D` | `CF BF 04` | encoded | `04:BFCF` | `04:BF9C` | Vehicle entry point into the common contact resolver. |
| `04:BFC8` | `5C CC 04` | encoded | `04:CC5C` | `04:BFC7` | Overlap test against the player slot. |
| `04:BF97` | `5C CC 04` | encoded | `04:CC5C` | `04:BF96` | Overlap test with the adjusted vehicle descriptor. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:FBF2

Bank-zero station wrapper. The byte-width contract follows the caller convention and the actor dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:FBF2   8   8   JSL $03D6B3       ; Long call to the station with direct page on the actor slot.
00:FBF6   8   8   RTS               ; Return to the bank-zero object dispatcher.
```

### 02:E15C

Common object initialization provides the recurring record index and phase.

```asm
; Source    M   X   Instruction       Interpretation
02:E15C   8   8   REP #$30          ; Switch both A and the index registers to word width.
02:E15E  16  16   STZ $30           ; Clear the word at +$30.
02:E160  16  16   LDA $0A
02:E162  16  16   AND #$00FF        ; Keep the actor type byte, $2F for this station.
02:E165  16  16   DEC A             ; Type indices start at one.
02:E166  16  16   STA $0000         ; Preserve type minus one for the fifth stride term.
02:E169  16  16   ASL A
02:E16A  16  16   ASL A
02:E16B  16  16   CLC
02:E16C  16  16   ADC $0000         ; Add the original index after multiplying it by four.
02:E16F  16  16   STA $0000         ; Save five times the index in scratch $0000, which is $00E6 for type $2F.
02:E172  16  16   TAX               ; Transfer the same offset to the record index.
02:E173  16  16   STZ $1A           ; Clear the three actor words at +$1A, +$1C and +$1E.
02:E175  16  16   STZ $1C
02:E177  16  16   STZ $1E
02:E179  16  16   SEP #$20          ; Return A to byte width while keeping word indexes.
02:E17B   8  16   LDA #$02
02:E17D   8  16   STA $01           ; Select the recurring actor phase, falling into the record refresh.
```

### 02:E17F

Refresh the five-byte actor descriptor with a word offset in X.

```asm
; Source    M   X   Instruction       Interpretation
02:E17F   8  16   LDA $E290,X       ; Read byte 2 of the record whose base is $06:E28E plus X.
02:E182   8  16   STA $26           ; Store the first of three actor attributes.
02:E184   8  16   LDA $E291,X
02:E187   8  16   STA $27           ; Store the second attribute.
02:E189   8  16   LDA $E292,X
02:E18C   8  16   STA $28           ; Store the third attribute.
02:E18E   8  16   LDA $E28E,X
02:E191   8  16   STA $16           ; Store record byte 0 at +$16.
02:E193   8  16   LDA $E28F,X       ; Load byte 1 as a lookup index.
02:E196   8  16   XBA
02:E197   8  16   LDA #$00
02:E199   8  16   XBA               ; The XBA pair zero-extends the byte before TAX.
02:E19A   8  16   TAX
02:E19B   8  16   LDA $7F8200,X     ; Read the first bank-$7F lookup.
02:E19F   8  16   STA $18           ; Store the result at +$18.
02:E1A1   8  16   LDA $7F8300,X     ; Read the second bank-$7F lookup.
02:E1A5   8  16   STA $11           ; Store the result at +$11.
02:E1A7   8  16   STZ $10           ; Clear the adjacent low byte.
02:E1A9   8  16   SEP #$30          ; Return to byte indexes and byte A.
02:E1AB   8   8   RTL
```

### 03:D6B3

Choose the actor phase using an even offset into program-bank words. The later $02:E1A9 and $03:D719 width resets corroborate the actor byte-index convention.

```asm
; Source    M   X   Instruction       Interpretation
03:D6B3   8   8   LDX $01           ; Load +$01 as a byte offset, without multiplying.
03:D6B5   8   8   JMP ($D6B8,X)     ; Offset $00 enters initialization. Offset $02 enters the recurring station update.
```

### 03:D6C4

Initialize the contact history and selector seed. Only the seed depends on the existing vehicle.

```asm
; Source    M   X   Instruction       Interpretation
03:D6C4   8   8   JSL $02E15C       ; Initialize the actor and leave five times the zero-based type index in scratch $0000.
03:D6C8   8   8   STZ $02           ; Start in the admission substate.
03:D6CA   8   8   LDA $0000
03:D6CD   8   8   STA $3B           ; Save scratch $0000 as the low byte of the word used by the update.
03:D6CF   8   8   LDA $0001
03:D6D2   8   8   STA $3C           ; Save scratch $0001 as its high byte.
03:D6D4   8   8   INC $30           ; Increment +$30 during setup.
03:D6D6   8   8   STZ $12           ; Clear +$12.
03:D6D8   8   8   STZ $2C           ; Clear contact history.
03:D6DA   8   8   STZ $34           ; Initialize the row to zero. The operand byte is at $03:D6DB.
03:D6DC   8   8   STZ $3A           ; Start with the selector inactive.
03:D6DE   8   8   LDA $0CC8
03:D6E1   8   8   BEQ $03:D6E8      ; Skip the model read when the vehicle slot is empty.
03:D6E3   8   8   LDA $0D13
03:D6E6   8   8   STA $34           ; Seed +$34 from $0D13 before the later opening reset.
03:D6E8   8   8   LDA #$00
03:D6EA   8   8   JSL $04B967       ; Pass selector zero to the common setup call.
```

### 03:D6EE

Place the station at its stage-specific center. REP changes only the accumulator to word width.

```asm
; Source    M   X   Instruction       Interpretation
03:D6EE   8   8   REP #$20
03:D6F0  16   8   LDA $1FAE
03:D6F3  16   8   AND #$00FF        ; Keep the low stage byte.
03:D6F6  16   8   DEC A             ; Convert the one-based stage to a zero-based index.
03:D6F7  16   8   ASL A
03:D6F8  16   8   ASL A
03:D6F9  16   8   TAX               ; X receives four times the index, selecting a pair of little-endian words.
03:D6FA  16   8   LDA $B0BC,X       ; Read center X using the expected actor data bank $06.
03:D6FD  16   8   STA $05           ; Replace the activation coordinate with the station center X.
03:D6FF  16   8   LDA $B0BE,X       ; Read the center Y word two bytes into the same record.
03:D702  16   8   STA $08           ; Store the center Y.
03:D704  16   8   LDA #$C463
03:D707  16   8   STA $20           ; Set the collision descriptor to $C463 in the data bank.
03:D709  16   8   SEP #$20          ; Restore byte accumulator width.
03:D70B   8   8   STZ $35           ; Clear the phase timer.
03:D70D   8   8   JSR $DAB2         ; Attempt to allocate the station children.
03:D710   8   8   RTL
```

### 03:D711

Refresh the actor record and evaluate the two contact paths before dispatching +$02.

```asm
; Source    M   X   Instruction       Interpretation
03:D711   8   8   REP #$10          ; Set X and Y to word width for the saved resource index.
03:D713   8  16   LDX $3B           ; Reload the five-byte resource record offset from +$3B.
03:D715   8  16   JSL $02E17F       ; Refresh actor fields through the common entry point.
03:D719   8  16   SEP #$30          ; The following contact and dispatch code uses byte registers.
03:D71B   8   8   ASL $2C           ; Shift the previous contact bits once before the player checks.
03:D71D   8   8   LDA $0E
03:D71F   8   8   BEQ $03:D72D      ; When +$0E is zero, skip both player calls.
03:D721   8   8   LDA #$80
03:D723   8   8   TSB $2C           ; Set the high bit for the first contact pass.
03:D725   8   8   JSL $04BFAE       ; Run player overlap handling. Its entry tests $0CD3 bit 6.
03:D729   8   8   JSL $04CA30       ; Run the separate player contact flag update.
03:D72D   8   8   ASL $2C           ; Shift again before checking the vehicle.
03:D72F   8   8   LDA #$80
03:D731   8   8   TSB $2C           ; Set the high bit for the second contact pass.
03:D733   8   8   JSL $04BF72       ; Run vehicle overlap handling, which tests slot $0CC8.
03:D737   8   8   LDX $02           ; Substate is already a byte offset into the word table.
03:D739   8   8   JMP ($D73C,X)     ; Dispatch in program bank $03 through $D73C plus X.
```

### 03:D75C

Idle admission. The vehicle-contact route takes precedence, even if both low bits are set.

```asm
; Source    M   X   Instruction       Interpretation
03:D75C   8   8   LDA $1FD7         ; Load the model and chip inventory.
03:D75F   8   8   BIT #$01
03:D761   8   8   BEQ $03:D787      ; Reject if bit 0 is clear. Other models alone cannot enable the station.
03:D763   8   8   LDA $1FE1
03:D766   8   8   BIT #$04
03:D768   8   8   BNE $03:D787      ; Reject if the failure mask $04 is set in $1FE1.
03:D76A   8   8   LDA $2C
03:D76C   8   8   BIT #$01
03:D76E   8   8   BEQ $03:D777      ; Without contact bit 0, try the on-foot checks.
03:D770   8   8   BIT $0CD3         ; BIT memory copies vehicle flag bit 6 to V independently of A.
03:D773   8   8   BVC $03:D787      ; If the vehicle is unpiloted, reject without falling back to bit 1.
03:D775   8   8   BRA $03:D78A      ; Accept the mounted route without testing $0A8E or reading $0CC8 again.
```

### 03:D777

On-foot admission or common rejection.

```asm
; Source    M   X   Instruction       Interpretation
03:D777   8   8   LDA $0A8E
03:D77A   8   8   BNE $03:D787      ; A nonzero $0A8E vetoes this route.
03:D77C   8   8   LDA $2C
03:D77E   8   8   BIT #$02
03:D780   8   8   BEQ $03:D787      ; Require contact bit 1.
03:D782   8   8   LDA $0CC8
03:D785   8   8   BEQ $03:D78A      ; Accept on foot only if the vehicle slot is empty.
03:D787   8   8   JMP $DAA4         ; Every rejection goes to the shared tail without advancing +$02.
```

### 03:D78A

Begin centering, clear transient state and preload the mounted delay.

```asm
; Source    M   X   Instruction       Interpretation
03:D78A   8   8   INC $02
03:D78C   8   8   INC $02           ; The two increments advance substate $00 to $02.
03:D78E   8   8   JSR $DBC5         ; Reset +$01 on active type-$08 records in the $1D18 pool.
03:D791   8   8   LDA #$80
03:D793   8   8   STA $1F3F         ; Write $80 to $1F3F.
03:D796   8   8   STZ $00C8         ; Clear the $00C8 mirror.
03:D799   8   8   REP #$20          ; Use a word for the station X target.
03:D79B  16   8   LDA $05
03:D79D  16   8   JSL $04D24B       ; Request centering through the player or vehicle movement helper.
03:D7A1  16   8   JSL $04D4C9       ; Run the transient-slot clearing routine.
```

### 03:D7A5

Finish the admission setup and load the delay after transient slots are cleared.

```asm
; Source    M   X   Instruction       Interpretation
03:D7A5   8   8   SEP #$20
03:D7A7   8   8   LDA $0A0B
03:D7AA   8   8   CMP #$12
03:D7AC   8   8   BEQ $03:D7B9      ; Value $12 skips the following increment and both helper calls.
03:D7AE   8   8   INC $0A54         ; Increment the player-side flag or counter at $0A54.
03:D7B1   8   8   JSL $048E81       ; Run the first conditional preparation helper.
03:D7B5   8   8   JSL $04B6D0       ; Request the player palette update.
03:D7B9   8   8   SEP #$20
03:D7BB   8   8   STZ $0300         ; Clear the four bytes at $0300 through $0303.
03:D7BE   8   8   STZ $0301
03:D7C1   8   8   STZ $0302
03:D7C4   8   8   STZ $0303
03:D7C7   8   8   LDA #$14
03:D7C9   8   8   STA $35           ; Store $14, or twenty eligible countdown updates.
03:D7CB   8   8   JMP $DAA4         ; Finish the admission update.
```

### 03:D7CE

Centering gate. Integer X must be near the target and unchanged. Only an active mounted vehicle takes the extra delay.

```asm
; Source    M   X   Instruction       Interpretation
03:D7CE   8   8   REP #$20
03:D7D0  16   8   LDA $05
03:D7D2  16   8   SEC
03:D7D3  16   8   SBC $09DD         ; Subtract player X from the station X in word width.
03:D7D6  16   8   BPL $03:D7DC      ; Keep a nonnegative difference. Otherwise form the two's complement magnitude.
03:D7D8  16   8   EOR #$FFFF
03:D7DB  16   8   INC A
03:D7DC  16   8   CMP #$0002
03:D7DF  16   8   BPL $03:D81C      ; For ordinary map distances, stall at a magnitude of at least two pixels.
03:D7E1  16   8   LDA $09DD
03:D7E4  16   8   CMP $09FA         ; Compare current and saved integer X.
03:D7E7  16   8   SEP #$20          ; Switch to byte A without disturbing the comparison result.
03:D7E9   8   8   BNE $03:D81C      ; Wait if the player still moved on this update.
03:D7EB   8   8   LDA $0CC8
03:D7EE   8   8   BEQ $03:D809      ; An empty vehicle slot goes straight to the camera save, bypassing the timer and shake.
03:D7F0   8   8   BIT $0CD3
03:D7F3   8   8   BVC $03:D809      ; An unmounted vehicle also bypasses these checks.
03:D7F5   8   8   LDA $0CF4
03:D7F8   8   8   BIT #$04
03:D7FA   8   8   BEQ $03:D81C      ; For an active pilot, wait until $0CF4 bit 2 is set.
03:D7FC   8   8   LDA $35
03:D7FE   8   8   BEQ $03:D804      ; Only a timer that was already zero reaches the shake check.
03:D800   8   8   DEC $35           ; Decrement once per eligible mounted update.
03:D802   8   8   BRA $03:D81C      ; Even a decrement to zero still waits this update.
```

### 03:D804

Test active shake only on the delayed mounted route.

```asm
; Source    M   X   Instruction       Interpretation
03:D804   8   8   LDA $1E88         ; Read the active shake byte, independently of visible displacement.
03:D807   8   8   BNE $03:D81C      ; A nonzero mask keeps the station in centering.
```

### 03:D809

Save the previous camera bound and advance to opening.

```asm
; Source    M   X   Instruction       Interpretation
03:D809   8   8   REP #$20          ; Restore word A for camera coordinates.
03:D80B  16   8   LDA $1E78
03:D80E  16   8   STA $3D           ; Keep the prior $1E78 word for restoration.
03:D810  16   8   LDA $1E60
03:D813  16   8   STA $1E78         ; Copy camera Y from $1E60 to $1E78.
03:D816  16   8   SEP #$20          ; Switch A back to eight bits.
03:D818   8   8   INC $02
03:D81A   8   8   INC $02           ; Two increments select the $04 opening substate.
```

### 03:D81C

Centering exit. A can also be word-sized on the early distance branch. The first SEP normalizes both inputs.

```asm
; Source    M   X   Instruction       Interpretation
03:D81C   8   8   SEP #$20          ; Normalize accumulator width on both success and wait paths.
03:D81E   8   8   JMP $DAA4         ; Finish without repeating the admission checks.
```

### 03:D821

Prepare the selector. The unconditional row reset here occurs after the initialization seed.

```asm
; Source    M   X   Instruction       Interpretation
03:D821   8   8   INC $02
03:D823   8   8   INC $02           ; Advance from $04 to $06 for the opening animation.
03:D825   8   8   JSL $048C7F       ; Save window and display mirrors before changing them.
03:D829   8   8   JSR $DB5E         ; Fill the window buffer. This helper leaves data bank $06 selected.
03:D82C   8   8   JSR $DAE7         ; Configure selector window registers.
03:D82F   8   8   JSR $DB3D         ; Copy the selector transfer records and restore bank $06.
03:D832   8   8   INC $08D1         ; Increment the first transfer-control byte.
03:D835   8   8   REP #$20          ; Read word coordinates with byte indexes.
03:D837  16   8   LDA $1FAE
03:D83A  16   8   AND #$00FF
03:D83D  16   8   DEC A             ; Switch the stage to a zero-based index.
03:D83E  16   8   TAX
03:D83F  16   8   LDA $B0F4,X       ; Read the signed horizontal offset from $06:B0F4 plus stage minus one.
03:D842  16   8   AND #$00FF        ; Discard the adjacent table byte.
03:D845  16   8   BIT #$0080
03:D848  16   8   BEQ $03:D84D      ; Skip sign extension for nonnegative offsets.
03:D84A  16   8   ORA #$FF00        ; Sign-extend a negative offset into the high byte.
03:D84D  16   8   STA $0000         ; Save the signed offset temporarily.
03:D850  16   8   LDA $05
03:D852  16   8   CLC
03:D853  16   8   ADC $0000
03:D856  16   8   SEC
03:D857  16   8   SBC $1E5D         ; Convert the shifted center to screen X.
03:D85A  16   8   STA $0000         ; Save the left coordinate.
03:D85D  16   8   CLC
03:D85E  16   8   ADC #$0020        ; Form the other boundary 32 pixels farther right.
03:D861  16   8   XBA
03:D862  16   8   ORA $0000
03:D865  16   8   STA $38           ; Save the packed window pair.
03:D867  16   8   LDA $08
03:D869  16   8   SEC
03:D86A  16   8   SBC #$0024        ; Start the window 36 pixels above the station center.
03:D86D  16   8   SEC
03:D86E  16   8   SBC $1E60         ; Convert the starting scanline to screen Y.
03:D871  16   8   SEP #$20          ; Use byte-sized window state.
03:D873   8   8   STA $36           ; Initialize the upper scanline.
03:D875   8   8   STA $37           ; The lower scanline starts at the same position.
03:D877   8   8   LDA #$34
03:D879   8   8   STA $35           ; Load 52 update counts.
03:D87B   8   8   STZ $34           ; Clear the selected row unconditionally, including on a mounted reopening. This supersedes the earlier seed at $03:D6DA through $03:D6E6.
03:D87D   8   8   BRA $03:D890      ; Write the initial boundaries before the first decrement.
```

### 03:D87F

Advance the opening countdown before accepting input.

```asm
; Source    M   X   Instruction       Interpretation
03:D87F   8   8   DEC $35           ; Decrement the byte timer.
03:D881   8   8   BNE $03:D88C      ; Expand the boundaries if time remains.
03:D883   8   8   INC $02
03:D885   8   8   INC $02           ; The two increments change $06 to $08, which handles input on the next dispatch.
03:D887   8   8   INC $3A           ; Increment the selector-active byte.
03:D889   8   8   JMP $DAA4         ; Return via the shared station tail.
```

### 03:D88C

Expand the window vertically.

```asm
; Source    M   X   Instruction       Interpretation
03:D88C   8   8   DEC $36           ; Move the upper edge up by one scanline.
03:D88E   8   8   INC $37           ; Move the lower edge down by one scanline.
```

### 03:D890

Write the current edge pair at two scanline indexes and exit.

```asm
; Source    M   X   Instruction       Interpretation
03:D890   8   8   REP #$30          ; Both A and the index registers become words.
03:D892  16  16   LDA $36
03:D894  16  16   AND #$00FF        ; Use only the upper scanline byte.
03:D897  16  16   ASL A             ; Each scanline occupies two bytes.
03:D898  16  16   TAX
03:D899  16  16   LDA $38
03:D89B  16  16   STA $7FB800,X     ; Store both horizontal boundaries in bank $7F.
03:D89F  16  16   LDA $37
03:D8A1  16  16   AND #$00FF        ; Use only the lower scanline byte.
03:D8A4  16  16   ASL A
03:D8A5  16  16   TAX
03:D8A6  16  16   LDA $38
03:D8A8  16  16   STA $7FB800,X     ; Repeat the boundary pair at the second scanline.
03:D8AC  16  16   SEP #$30          ; Restore byte registers.
03:D8AE   8   8   JMP $DAA4         ; Return via the station tail.
```

### 03:D8B1

Read the input edge byte in priority order.

```asm
; Source    M   X   Instruction       Interpretation
03:D8B1   8   8   LDA $0A13         ; Sample the player input edge byte once.
03:D8B4   8   8   BIT #$40
03:D8B6   8   8   BNE $03:D8F6      ; Shot confirms before any other button is considered.
03:D8B8   8   8   BIT #$80
03:D8BA   8   8   BNE $03:D902      ; Jump cancels before cursor motion.
03:D8BC   8   8   BIT #$08
03:D8BE   8   8   BNE $03:D8C6      ; Up takes precedence over Down.
03:D8C0   8   8   BIT #$04
03:D8C2   8   8   BNE $03:D8D9      ; Down attempts a higher row number.
03:D8C4   8   8   BRA $03:D91B      ; With none of those edges, leave the row unchanged.
```

### 03:D8C6

Search toward row zero without wrapping.

```asm
; Source    M   X   Instruction       Interpretation
03:D8C6   8   8   LDX $34           ; Start from the current row number.
03:D8C8   8   8   CPX #$00
03:D8CA   8   8   BEQ $03:D91B      ; Stop at row zero without modifying the selection.
03:D8CC   8   8   DEX               ; Move one row toward the top.
03:D8CD   8   8   LDA $C46D,X       ; Read a one-byte model mask from $06:C46D plus the candidate index.
03:D8D0   8   8   BIT $1FD7
03:D8D3   8   8   BEQ $03:D8C8      ; Skip unowned rows by testing the next lower index.
03:D8D5   8   8   STX $34           ; Commit only a row that passed the ownership check.
03:D8D7   8   8   BRA $03:D8EA      ; Join the successful move handler.
```

### 03:D8D9

Search toward row three without wrapping.

```asm
; Source    M   X   Instruction       Interpretation
03:D8D9   8   8   LDX $34           ; Start at the selected index.
03:D8DB   8   8   CPX #$03
03:D8DD   8   8   BPL $03:D91B      ; For the valid range 0 through 3, stop at row three.
03:D8DF   8   8   INX               ; Move one row toward the bottom.
03:D8E0   8   8   LDA $C46D,X       ; Read the candidate model mask from the same four-byte table.
03:D8E3   8   8   BIT $1FD7
03:D8E6   8   8   BEQ $03:D8DB      ; Skip a missing model and continue searching.
03:D8E8   8   8   STX $34           ; Commit the owned row.
```

### 03:D8EA

Finish a successful cursor move.

```asm
; Source    M   X   Instruction       Interpretation
03:D8EA   8   8   LDA #$FC
03:D8EC   8   8   TRB $34           ; Clear all but the two row bits.
03:D8EE   8   8   LDA #$1C
03:D8F0   8   8   JSL $01802B       ; Issue command $1C only on a successful move.
03:D8F4   8   8   BRA $03:D91B      ; End the selection update.
```

### 03:D8F6

Confirmation queues the deployment path.

```asm
; Source    M   X   Instruction       Interpretation
03:D8F6   8   8   LDA #$10
03:D8F8   8   8   STA $03           ; Save target offset $10 for dispatch after closing.
03:D8FA   8   8   LDA #$11
03:D8FC   8   8   JSL $01802B       ; Issue the confirmation command $11.
03:D900   8   8   BRA $03:D906      ; Join the closing sequence.
```

### 03:D902

Cancellation queues the release path.

```asm
; Source    M   X   Instruction       Interpretation
03:D902   8   8   LDA #$0C
03:D904   8   8   STA $03           ; Save target offset $0C. Cancellation does not clear the row here.
```

### 03:D906

Both outcomes begin a 52-count close.

```asm
; Source    M   X   Instruction       Interpretation
03:D906   8   8   INC $02
03:D908   8   8   INC $02           ; Advance +$02 from $08 to $0A.
03:D90A   8   8   STZ $3A           ; Clear the active selector byte.
03:D90C   8   8   LDA #$34
03:D90E   8   8   STA $35           ; Reuse the phase timer for closing.
03:D910   8   8   LDA #$FF
03:D912   8   8   STA $38           ; Set the left window boundary to $FF.
03:D914   8   8   LDA #$00
03:D916   8   8   STA $39           ; Set the right boundary to zero.
03:D918   8   8   JMP $D890         ; Apply the boundary pair before returning.
```

### 03:D91B

No selection transition.

```asm
; Source    M   X   Instruction       Interpretation
03:D91B   8   8   JMP $DAA4         ; End this update without changing substate.
```

### 03:D91E

Consume the post-close destination once the timer reaches zero.

```asm
; Source    M   X   Instruction       Interpretation
03:D91E   8   8   DEC $35           ; Decrement the closing timer.
03:D920   8   8   BNE $03:D930      ; For nonzero time, keep closing.
03:D922   8   8   LDA $03
03:D924   8   8   STA $02           ; Transfer the chosen destination from +$03 to the dispatch byte.
03:D926   8   8   JSL $048CD4       ; Restore window and display mirrors.
03:D92A   8   8   JSR $DB5E         ; Reset the window buffer.
03:D92D   8   8   JMP $DAA4         ; Return with the destination queued for the next update.
```

### 03:D930

Contract the opening window.

```asm
; Source    M   X   Instruction       Interpretation
03:D930   8   8   INC $36           ; Move the upper boundary down.
03:D932   8   8   DEC $37           ; Move the lower boundary up.
03:D934   8   8   JMP $D890         ; Write the new boundaries.
```

### 03:D937

Release the interaction after cancellation and advance to the rearm check.

```asm
; Source    M   X   Instruction       Interpretation
03:D937   8   8   JSL $04D169       ; Call the common release helper.
03:D93B   8   8   LDA $0A54
03:D93E   8   8   BEQ $03:D943      ; Do not decrement a zero counter.
03:D940   8   8   DEC $0A54         ; Decrease $0A54 if positive.
03:D943   8   8   LDA #$80
03:D945   8   8   TRB $1F3F         ; Clear the $80 bit set during admission.
03:D948   8   8   STZ $08D1         ; Clear transfer control.
03:D94B   8   8   INC $02
03:D94D   8   8   INC $02           ; Two increments select $0E, the exit check.
03:D94F   8   8   JSR $DAA8         ; Restore the saved camera bound.
03:D952   8   8   JMP $DAA4         ; Return via the shared tail.
```

### 03:D955

Rearm only after both low contact bits clear and the player leaves the asymmetric interval.

```asm
; Source    M   X   Instruction       Interpretation
03:D955   8   8   REP #$20          ; Read words for contact mask and separation.
03:D957  16   8   LDA $2C
03:D959  16   8   BIT #$0003
03:D95C  16   8   BNE $03:D974      ; Either low bit blocks rearming.
03:D95E  16   8   LDA $05
03:D960  16   8   SEC
03:D961  16   8   SBC $09DD         ; Compute center X minus player X. Carry records whether there was no borrow.
03:D964  16   8   ADC #$0048        ; Add 72 plus the preceding carry, which is one when center X is at least player X. For normal map coordinates the unchanged interval is player X minus center X from -38 through +72.
03:D967  16   8   BMI $03:D96E      ; A negative result rearms the station on the right side, beginning at +73.
03:D969  16   8   CMP #$0070
03:D96C  16   8   BCC $03:D974      ; Values below $70 stay locked. Values at or above $70 rearm on the left, beginning at -39.
03:D96E  16   8   SEP #$20
03:D970   8   8   LDA #$00
03:D972   8   8   STA $02           ; Write zero to +$02 to admit a new visit on a later update.
03:D974   8   8   SEP #$20          ; Normalize A to byte width on all paths.
03:D976   8   8   JMP $DAA4         ; Take the shared station tail.
```

### 03:DA30

Consume the zero-based selection when the deployment wait expires.

```asm
; Source    M   X   Instruction       Interpretation
03:DA30   8   8   DEC $35           ; Decrement the load timer.
03:DA32   8   8   BNE $03:DA65      ; Skip slot initialization until the counter reaches zero.
03:DA34   8   8   INC $02
03:DA36   8   8   INC $02           ; Advance the station substate by two.
03:DA38   8   8   LDA #$3C
03:DA3A   8   8   STA $35           ; Set the next counter to 60.
03:DA3C   8   8   INC $0CC8         ; Mark the vehicle slot active.
03:DA3F   8   8   STZ $0CD2         ; Clear $0CD2 in the vehicle record.
03:DA42   8   8   STZ $0CFC         ; Clear $0CFC in the vehicle record.
03:DA45   8   8   LDA $34           ; Read the selected row directly. No conversion to an ownership mask occurs.
03:DA47   8   8   STA $0D13         ; Write this row as the deployed vehicle model.
03:DA4A   8   8   REP #$31          ; Clear carry and switch both A and indexes to words.
03:DA4C  16  16   LDA $05
03:DA4E  16  16   STA $0CCD         ; Place the vehicle at the station center X.
03:DA51  16  16   LDA $08
03:DA53  16  16   CLC
03:DA54  16  16   ADC #$FFD9        ; Subtract 39 pixels from station Y.
03:DA57  16  16   STA $0CD0         ; Store the resulting integer Y.
03:DA5A  16  16   LDA #$2A00
03:DA5D  16  16   STA $0CC9         ; Set $0CC9 to zero and $0CCA to action $2A.
03:DA60  16  16   STZ $0CCB         ; Clear the next vehicle state word.
03:DA63  16  16   SEP #$30          ; Restore byte widths.
03:DA65   8   8   JSR $DB75         ; Update the deployment effect.
03:DA68   8   8   BRA $03:DAA4      ; Finish via the common exit.
```

### 03:DAA4

Shared station exit.

```asm
; Source    M   X   Instruction       Interpretation
03:DAA4   8   8   JML $02D611       ; Tail-transfer to the common bank-$02 routine.
```

### 03:DAA8

Restore the saved camera word.

```asm
; Source    M   X   Instruction       Interpretation
03:DAA8   8   8   REP #$20          ; Use word-width A to restore the complete bound.
03:DAAA  16   8   LDA $3D           ; Read the saved value from +$3D.
03:DAAC  16   8   STA $1E78         ; Restore $1E78.
03:DAAF  16   8   SEP #$20          ; Restore byte-width A.
03:DAB1   8   8   RTS
```

### 03:DAB2

Create up to five station-linked records. Their allocation result does not change the admission substate here.

```asm
; Source    M   X   Instruction       Interpretation
03:DAB2   8   8   LDA $1FAE
03:DAB5   8   8   DEC A             ; Convert the stage to a zero-based offset.
03:DAB6   8   8   TAX
03:DAB7   8   8   LDA $B0F4,X       ; Read the offset byte from the same signed table used for the window.
03:DABA   8   8   AND #$80
03:DABC   8   8   STA $0000         ; Save just bit 7, used as a side flag.
03:DABF   8   8   REP #$10          ; Enable word indexes for object pointers and the loop counter.
03:DAC1   8  16   LDY #$0004        ; Process child numbers 4, 3, 2, 1 and 0 in that order.
03:DAC4   8  16   SEP #$20          ; Ensure byte A on each allocation attempt.
03:DAC6   8  16   JSL $02D859       ; Request a slot through the common allocator.
03:DACA   8  16   BNE $03:DAE4      ; A nonzero result stops the loop early.
03:DACC   8  16   INC $0000,X       ; Mark the returned slot active.
03:DACF   8  16   LDA #$11
03:DAD1   8  16   STA $000A,X       ; Set type $11.
03:DAD4   8  16   TYA
03:DAD5   8  16   ORA $0000
03:DAD8   8  16   STA $000B,X       ; Combine the child number with the stored high bit.
03:DADB   8  16   REP #$20
03:DADD  16  16   TDC               ; Read the station direct-page base as a word.
03:DADE  16  16   STA $000C,X       ; Store the parent address at child +$0C.
03:DAE1  16  16   DEY
03:DAE2  16  16   BPL $03:DAC4      ; Attempt another slot while the decremented counter is nonnegative.
03:DAE4  16  16   SEP #$30          ; Rejoin with byte registers even after an early exit.
03:DAE6   8   8   RTS
```

### 03:DB5E

Initialize the window table, explicitly returning to data bank $06.

```asm
; Source    M   X   Instruction       Interpretation
03:DB5E   8   8   REP #$30          ; Use word A and word indexes.
03:DB60  16  16   PEA $067F         ; Push bank bytes $06 and $7F for the two successive pulls.
03:DB63  16  16   PLB               ; Select data bank $7F for the window buffer.
03:DB64  16  16   LDX #$01FE
03:DB67  16  16   LDA #$00FF
03:DB6A  16  16   STA $B800,X       ; Store a boundary word in descending two-byte steps.
03:DB6D  16  16   DEX
03:DB6E  16  16   DEX
03:DB6F  16  16   BPL $03:DB6A      ; Continue through offset zero.
03:DB71  16  16   PLB               ; Select bank $06 for later absolute reads, including the selector offset table.
03:DB72  16  16   SEP #$30          ; Restore byte register widths.
03:DB74   8   8   RTS
```

### 03:DBC5

Admission scans sixteen auxiliary slots and clears one byte in each active type-$08 record.

```asm
; Source    M   X   Instruction       Interpretation
03:DBC5   8   8   REP #$10          ; Use 16-bit index registers.
03:DBC7   8  16   LDX #$1D18        ; Start with the record at $1D18.
03:DBCA   8  16   SEP #$20          ; Read the two record flags as bytes.
03:DBCC   8  16   LDA $0000,X
03:DBCF   8  16   BEQ $03:DBDB      ; Skip an inactive slot.
03:DBD1   8  16   LDA $000A,X
03:DBD4   8  16   CMP #$08
03:DBD6   8  16   BNE $03:DBDB      ; Skip records whose type at +$0A differs from $08.
03:DBD8   8  16   STZ $0001,X       ; Clear +$01 without clearing the active byte.
03:DBDB   8  16   REP #$20          ; Perform word arithmetic on the slot address.
03:DBDD  16  16   TXA
03:DBDE  16  16   CLC
03:DBDF  16  16   ADC #$0010        ; Advance by the fixed 16-byte stride.
03:DBE2  16  16   TAX
03:DBE3  16  16   CMP #$1E18
03:DBE6  16  16   BMI $03:DBCA      ; Repeat up to but excluding $1E18.
03:DBE8  16  16   SEP #$30          ; Restore byte register widths before returning.
03:DBEA   8   8   RTS
```

### 04:BF72

Vehicle contact pass from the station. Save status before using a word index into the vehicle record.

```asm
; Source    M   X   Instruction       Interpretation
04:BF72   8   8   PHP               ; Preserve caller status.
04:BF73   8   8   SEP #$20
04:BF75   8   8   REP #$10          ; Force 16-bit indexes.
04:BF77   8  16   LDA $0CC8
04:BF7A   8  16   AND #$FF
04:BF7C   8  16   BEQ $04:BFAC      ; Skip the pass for an empty vehicle slot.
04:BF7E   8  16   LDA $0CEF
04:BF81   8  16   AND #$7F
04:BF83   8  16   BEQ $04:BFAC      ; Skip if the low seven bits of $0CEF are zero.
04:BF85   8  16   LDX #$0CC8        ; Use the vehicle record as the other body.
04:BF88   8  16   REP #$20          ; Work in words to adjust its descriptor.
04:BF8A  16  16   LDA $0CE8
04:BF8D  16  16   CLC
04:BF8E  16  16   ADC #$0005
04:BF91  16  16   STA $0CE8         ; Temporarily shift the descriptor address by five bytes.
04:BF94  16  16   SEP #$20          ; Use a byte accumulator for the overlap call.
04:BF96   8  16   JSL $04CC5C       ; Test collision against the station.
04:BF9A   8  16   BCC $04:BFA0      ; A missed overlap skips the shared resolver.
04:BF9C   8  16   JSL $04BFCF       ; The vehicle enters the resolver at its status-saving prefix.
04:BFA0   8  16   REP #$20          ; Restore the descriptor on both overlap outcomes.
04:BFA2  16  16   LDA $0CE8
04:BFA5  16  16   SEC
04:BFA6  16  16   SBC #$0005
04:BFA9  16  16   STA $0CE8         ; Undo the five-byte adjustment.
04:BFAC  16  16   PLP               ; Restore caller status. Early exits can arrive with byte A.
```

### 04:BFAD

Status restored to the station caller's byte register widths.

```asm
; Source    M   X   Instruction       Interpretation
04:BFAD   8   8   RTL               ; Return from the vehicle pass.
```

### 04:BFAE

Player contact pass from the station.

```asm
; Source    M   X   Instruction       Interpretation
04:BFAE   8   8   PHP               ; Preserve caller status.
04:BFAF   8   8   SEP #$20
04:BFB1   8   8   REP #$10          ; Set word indexes for the player record.
04:BFB3   8  16   BIT $0CD3
04:BFB6   8  16   BVS $04:BFCD      ; Skip the player pass if vehicle bit 6 is set.
04:BFB8   8  16   LDA $0A3C
04:BFBB   8  16   BNE $04:BFCD      ; Also skip for nonzero $0A3C.
04:BFBD   8  16   LDA $09FF
04:BFC0   8  16   AND #$7F
04:BFC2   8  16   BEQ $04:BFCD      ; Reject zero remaining low seven bits of player HP.
04:BFC4   8  16   LDX #$09D8        ; Use the player slot at $09D8.
04:BFC7   8  16   JSL $04CC5C       ; Run the overlap check.
04:BFCB   8  16   BCS $04:BFD0      ; On overlap enter the resolver after the redundant PHP, using the status already saved here.
04:BFCD   8  16   PLP               ; Restore caller status on the no-contact exit.
```

### 04:BFCE

Return to the station with preserved status.

```asm
; Source    M   X   Instruction       Interpretation
04:BFCE   8   8   RTL               ; End this player pass.
```

### 04:BFCF

Entry for the vehicle pass.

```asm
; Source    M   X   Instruction       Interpretation
04:BFCF   8  16   PHP               ; Push status for the shared resolver. The player route enters on the next instruction.
```

### 04:BFD0

Shared contact resolver. The previously selected record remains in X.

```asm
; Source    M   X   Instruction       Interpretation
04:BFD0   8  16   REP #$20          ; Use word A with word indexes.
04:BFD2  16  16   STX $0010         ; Save the player or vehicle base for later identification.
04:BFD5  16  16   TXY
04:BFD6  16  16   LDA $0005,Y
04:BFD9  16  16   SEC
04:BFDA  16  16   SBC $0022,Y
04:BFDD  16  16   STA $0008         ; Keep the difference of the other body's +$05 and +$22 coordinates.
04:BFE0  16  16   LDA $0006
04:BFE3  16  16   CMP #$0008
04:BFE6  16  16   BCC $04:C016      ; A scratch value below eight enters the vertical response. The other branch handles lateral separation.
```

### 04:C016

Vertical overlap path that marks the standing contact.

```asm
; Source    M   X   Instruction       Interpretation
04:C016  16  16   LDX #$0008        ; Begin with the alternative vertical response mask.
04:C019  16  16   LDY $0002
04:C01C  16  16   BPL $04:C046      ; A nonnegative vertical sign skips the standing-bit write.
04:C01E  16  16   LDA #$0001
04:C021  16  16   TSB $2C           ; Set direct-page +$2C bit 0. The station shifts the player result to bit 1 before calling the vehicle pass.
04:C023  16  16   LDA $0010
04:C026  16  16   CMP #$09D8        ; Compare the saved other-body reference with the player base.
04:C029  16  16   BNE $04:C031      ; Skip the player-only stores when processing a vehicle.
```

## Sources

- `docs/levels/native-spatial-triggers.md`
- `XSharp/Engine/Entities/Objects/RideArmorStation.cs`
- `XSharp.Tests/RideArmorStationTests.cs`
- `tests/XSharp.LevelSmoke/LevelAnimationSmoke.cs`
- `XSharp.Tests/X3LegacyRideArmorStationTests.cs`

## Open questions

- Static disassembly only. No new emulator traces, frame counts, controller runs or gameplay tests were used. Check a cancel and reopen after moving to Hawk, then compare on-foot and mounted approaches while $1E88 is active.
- The exact meaning of $0A8E and the wider effects of the entry helpers remain open. A local bypass of the shake test does not rule out an independent movement or scheduler delay.
- Data bank $06 at actor entry is inferred from the matching stage centers, masks and descriptor tables. The opening helper explicitly selects that bank. Startup and the full actor scheduler were not traced.
- The reviewed selector paths cover admission, opening, closing, cancellation, rearming and the selected model write. The intermediate beam and loading effects, the full collision resolver and child scheduling were not reviewed.
