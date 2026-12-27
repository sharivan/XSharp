# X2 — Targeting Scanner assembly and dispersal through type 0 ID $14

X2 USA 637079014421563283CDED6AEAA0604597B2E33C. The 1,427 placement tuples include 145 type 0 records, none selecting $14. The bank $80 directory still contains its five-byte bridge. The X2 catalog names enemy $3D Targeting Scanner. Its bridge and three child call sites establish the association with $14. Stage $05 stream $29E59E and package 05 both place $3D/00 at record 78, $29E7E7, group $84, at (4240,1608). The parent requests two batches of four inward pieces and later one outward batch of eight. The ordering permits a partial batch and makes the sign of the surviving parent byte significant.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 0 slot | +$01 | 1 | Even offset zero, two or four into the main table. | `03:C609` |
| Type 0 slot | +$02 | 1 | Inward step zero moves, two waits. In the delayed outward path zero waits, one admits movement. | `03:C668`, `03:C672`, `03:C698`, `03:C6B8`, `03:C6C7` |
| Type 0 slot | +$0B | 1 | Bit seven selects outward motion. The low seven bits select a vector and a sequence. | `03:C614`, `03:C638`, `03:C659`, `03:C66E`, `03:C6B4` |
| Type 0 slot | +$29 | 4 | Integer X and Y of the center, stored as two little-endian words. These values remain the inward target. | `03:C61D`, `03:C624`, `03:C683`, `03:C689`, `03:C5EB`, `03:C5F0` |
| Type 0 slot | +$2D | 2 | Owner address in low RAM, used without a generation or ID check. | `03:C69C`, `03:C6A6`, `03:C6BE`, `03:C6F5`, `03:C5F4` |
| Owner slot | +$35 | 1 | The incoming pieces decrement on exact arrival. The outgoing pieces decrement on window exit. The sign bit also controls waiting. | `03:C69E`, `03:C6A8`, `03:C6C0`, `03:C6F7`, `03:C5CC`, `03:C27D`, `03:C2AB`, `03:C2D3`, `03:C433`, `03:C45D`, `03:C465` |
| Type 0 slot | +$1A | 4 | Signed 8.8 horizontal and upward velocity words. | `03:C62F`, `03:C634`, `03:C64A`, `03:C64F` |
| Low RAM | $1E5D | 2 | Camera X for outward culling. | `03:C6D6` |
| Low RAM | $1E60 | 2 | Camera Y for outward culling. | `03:C6E5` |
| Type 0 slot | +$0A | 1 | Pool-local selector $14 set by the shared constructor. | `03:C5D3`, `80:D001` |
| Type 0 slot | +$11 | 1 | Owner flags with bit six cleared. | `03:C5E0`, `03:C5E2`, `03:C5E4` |
| Type 0 slot | +$04 | 3 | Fraction followed by the X word. The initial stores change the integer bytes only. | `03:C622`, `03:C641`, `00:D9B2`, `00:D9C3` |
| Type 0 slot | +$07 | 3 | Fraction followed by the Y word. Upward speed is subtracted. | `03:C62A`, `03:C645`, `00:D9C8`, `00:D9DF` |
| Type 0 slot | +$0E | 1 | Window status. A negative owner counter and this flag have independent roles. | `00:D87B`, `80:CFFF` |
| Inward positions | $86D491 | 32 | Eight integer X,Y pairs. Rows zero through three select the corners of a square centered on the saved coordinates with half-span 264. The remaining rows select top, left, bottom and right. | `03:C61F`, `03:C627` |
| Inward velocities | $86D4B1 | 32 | Eight signed X,up pairs at stride four. Every displaced axis moves twelve pixels per step toward the anchor. Fixed integer steps preserve the initial fractions. | `03:C62C`, `03:C631` |
| Outward velocities | $86D4D1 | 32 | Eight four-byte vectors negate the corresponding inward vectors. The first four move diagonally and the last four move along a single axis. | `03:C647`, `03:C64C` |
| Enemy $3D | +$0B | 1 | The only direct placement uses zero. The chain increments this argument until two. | `03:C1E7`, `03:C204`, `03:C412`, `03:C429` |
| Enemy $3D | +$33 | 1 | Descriptor and sequence progression. A successor receives its current byte. | `03:C221`, `03:C2F6`, `03:C3C4`, `03:C42E` |
| Enemy $3D | +$36 | 1 | Outer countdown of 24 or 32 updates. | `03:C232`, `03:C253`, `03:C264`, `03:C3CF`, `03:C3E1`, `03:C3EF` |
| Enemy $3D | +$37 | 1 | Outer phase mask. Shifts toward zero during assembly and sets bit seven during scattering. | `03:C236`, `03:C257`, `03:C3D3`, `03:C3EB` |
| Enemy $3D | +$38 | 4 | Player X and Y sampled once per approach. | `03:C347`, `03:C34C`, `03:C5A2`, `03:C5A7` |
| Enemy $3D | +$3C | 2 | Player X limit for entering the end step. The three subtype values are 4464, 4864 and 5344. | `03:C20C`, `03:C20F`, `03:C3A8` |
| Low RAM | $1F28 | 1 | Zero selects the ordinary type zero scan. The contact action can set $7F until it restores the pass. | `80:CED7`, `80:CFB0`, `03:C490`, `03:C555` |
| Low RAM | $1F59 | 1 | Cleared on producer subtype zero and incremented by the contact action while it differs from three. | `03:C223`, `03:C523`, `03:C52B` |
| Site table | $86D479 | 12 | Subtype-indexed X,Y words are (4240,1608), (4560,1608) and (4912,1608). The last two are possible chained locations. | `03:C211`, `03:C216` |
| Player X thresholds | $86D485 | 6 | Three unsigned entry limits 4184, 4496 and 4856. Each arms setup on a later update. | `03:C1E7`, `03:C1F0` |
| Enemy $3D | +$34 | 1 | Five-step movement extension, fifteen-step delay or sixty-step contact hold. | `03:C37E`, `03:C391`, `03:C39D`, `03:C508`, `03:C51F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F5C2` | `30 F6` | `80` | `80:F630` | `80:D005` | Type zero directory word at $F59A plus $28. |
| `80:F631` | `09 C6 03` | encoded | `03:C609` | `80:F630` | Long call to the controller. |
| `03:C60E` | `14 C6` | `03` | `03:C614` | `03:C60B` | Initialize position and speed. |
| `03:C610` | `6E C6` | `03` | `03:C66E` | `03:C60B` | Move or wait. |
| `03:C612` | `07 C7` | `03` | `03:C707` | `03:C60B` | Clear this slot. |
| `03:C67B` | `7F C6` | `03` | `03:C67F` | `03:C674` | Approach the center. |
| `03:C67D` | `A4 C6` | `03` | `03:C6A4` | `03:C674` | Wait for the owner signal. |
| `80:CFAE` | `F1 CF` | `80` | `80:CFF1` | `80:CFAD` | Snapshot and dispatch an occupied record. |
| `03:C708` | `5C DB 00` | encoded | `00:DB5C` | `03:C707` | Retire a piece. |
| `03:C690` | `AF D9 00` | encoded | `00:D9AF` | `03:C68F` | Move inward. |
| `03:C6CE` | `AF D9 00` | encoded | `00:D9AF` | `03:C6CD` | Move outward. |
| `03:C66B` | `59 D8 00` | encoded | `00:D859` | `03:C66A` | Initial position check. |
| `03:C678` | `59 D8 00` | encoded | `00:D859` | `03:C677` | Inward tail including the wait. |
| `03:C6CA` | `59 D8 00` | encoded | `00:D859` | `03:C6C9` | Delayed outward tail. |
| `03:C704` | `59 D8 00` | encoded | `00:D859` | `03:C703` | Outward in-window tail. |
| `80:CEE2` | `A1 CF` | `80` | `80:CFA1` | `80:CEE1` | Run active type zero slots. |
| `80:CEEF` | `C1 D1` | `80` | `80:D1C1` | `80:CEEE` | Run active enemies. |
| `80:FC08` | `8B FD` | `80` | `80:FD8B` | `80:D225` | Enemy directory plus twice $3D. |
| `80:FD8C` | `D8 C1 03` | encoded | `03:C1D8` | `80:FD8B` | Producer controller. |
| `03:C1DD` | `E3 C1` | `03` | `03:C1E3` | `03:C1DA` | Wait and initialize. |
| `03:C1DF` | `41 C2` | `03` | `03:C241` | `03:C1DA` | Run the four actions. |
| `03:C1E1` | `92 C5` | `03` | `03:C592` | `03:C1DA` | Release the producer. |
| `03:C246` | `4E C2` | `03` | `03:C24E` | `03:C243` | Assemble. |
| `03:C248` | `10 C3` | `03` | `03:C310` | `03:C243` | Operate and test player contact. |
| `03:C24A` | `DC C3` | `03` | `03:C3DC` | `03:C243` | Create the next producer and scatter. |
| `03:C24C` | `6C C4` | `03` | `03:C46C` | `03:C243` | Handle player contact. |
| `03:C271` | `7D C2` | `03` | `03:C27D` | `03:C250` | Request four axial pieces. |
| `03:C273` | `A2 C2` | `03` | `03:C2A2` | `03:C250` | Wait for the axial count. |
| `03:C275` | `AB C2` | `03` | `03:C2AB` | `03:C250` | Request four diagonal pieces. |
| `03:C277` | `CD C2` | `03` | `03:C2CD` | `03:C250` | Wait for the diagonal count. |
| `03:C279` | `E3 C2` | `03` | `03:C2E3` | `03:C250` | Install a descriptor. |
| `03:C27B` | `0F C3` | `03` | `03:C30F` | `03:C250` | Wait for outer expiry. |
| `03:C40C` | `12 C4` | `03` | `03:C412` | `03:C3DE` | Attempt a successor and create outward pieces. |
| `03:C40E` | `5D C4` | `03` | `03:C45D` | `03:C3DE` | Check the count. |
| `03:C410` | `6B C4` | `03` | `03:C46B` | `03:C3DE` | Wait for outer expiry. |
| `03:C285` | `7D DA 00` | encoded | `00:DA7D` | `03:C284` | Request a type zero slot. |
| `03:C2B3` | `7D DA 00` | encoded | `00:DA7D` | `03:C2B2` | Request a type zero slot. |
| `03:C43B` | `7D DA 00` | encoded | `00:DA7D` | `03:C43A` | Request a type zero slot. |
| `03:C28B` | `CC C5` | `03` | `03:C5CC` | `03:C28A` | Count and seed this child. |
| `03:C2B9` | `CC C5` | `03` | `03:C5CC` | `03:C2B8` | Count and seed this child. |
| `03:C441` | `CC C5` | `03` | `03:C5CC` | `03:C440` | Count and seed this child. |
| `80:CEDD` | `C3 CF` | `80` | `80:CFC3` | `80:CEDC` | Run the restricted scan. |
| `80:CFD2` | `FB CF` | `80` | `80:CFFB` | `80:CFD1` | Restricted entry after the snapshot. |
| `80:D1CE` | `11 D2` | `80` | `80:D211` | `80:D1CD` | Run one enemy slot. |
| `03:C356` | `96 C5` | `03` | `03:C596` | `03:C355` | Advance toward the saved point. |
| `03:C389` | `96 C5` | `03` | `03:C596` | `03:C388` | Continue approaching. |
| `03:C5C4` | `AF D9 00` | encoded | `00:D9AF` | `03:C5C3` | Integrate producer motion. |
| `03:C338` | `42 C3` | `03` | `03:C342` | `03:C312` | Capture a target. |
| `03:C33A` | `55 C3` | `03` | `03:C355` | `03:C312` | Approach it. |
| `03:C33C` | `88 C3` | `03` | `03:C388` | `03:C312` | Continue briefly. |
| `03:C33E` | `99 C3` | `03` | `03:C399` | `03:C312` | Wait before recapturing. |
| `03:C340` | `BC C3` | `03` | `03:C3BC` | `03:C312` | Begin the scatter transition. |
| `03:C475` | `81 C4` | `03` | `03:C481` | `03:C46E` | Freeze ordinary passes. |
| `03:C477` | `B5 C4` | `03` | `03:C4B5` | `03:C46E` | Align. |
| `03:C479` | `F5 C4` | `03` | `03:C4F5` | `03:C46E` | Count up. |
| `03:C47B` | `18 C5` | `03` | `03:C518` | `03:C46E` | Hold. |
| `03:C47D` | `33 C5` | `03` | `03:C533` | `03:C46E` | Count down. |
| `03:C47F` | `7B C5` | `03` | `03:C57B` | `03:C46E` | Enter scatter. |
| `03:C51D` | `FA C5` | `03` | `03:C5FA` | `03:C51C` | Check the event marker. |
| `01:FA85` | `7D DA 00` | encoded | `00:DA7D` | `01:FA84` | Allocate in the same pool. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:F630

Type zero bridge for $14.

```asm
; Source    M   X   Instruction       Interpretation
80:F630   8   8   JSL $03C609       ; Call the bank $03 controller with D on the selected record. RTL returns to this bridge's RTS.
80:F634   8   8   RTS
```

### 03:C609

Dispatch the controller by phase.

```asm
; Source    M   X   Instruction       Interpretation
03:C609   8   8   LDX $01
03:C60B   8   8   JMP ($C60E,X)     ; Use the raw phase as a byte offset into three words in program bank $03.
```

### 80:CFF1

Snapshot the type 0 record and dispatch by local ID.

```asm
; Source    M   X   Instruction       Interpretation
80:CFF1   8   8   REP #$20
80:CFF3  16   8   LDA $05
80:CFF5  16   8   STA $22           ; Save integer X and Y before calling the controller.
80:CFF7  16   8   LDA $08
80:CFF9  16   8   STA $24
80:CFFB  16   8   SEP #$20
80:CFFD   8   8   LDA #$80
80:CFFF   8   8   TRB $0E
80:D001   8   8   LDA $0A
80:D003   8   8   ASL A
80:D004   8   8   TAX
80:D005   8   8   JMP ($F59A,X)     ; Twice ID $14 is $28. This is a bank $80 indexed jump.
```

### 03:C614

Start an inward piece.

```asm
; Source    M   X   Instruction       Interpretation
03:C614   8   8   LDA $0B
03:C616   8   8   BMI $03:C638      ; A negative parameter takes the other constructor.
03:C618   8   8   ASL A
03:C619   8   8   ASL A
03:C61A   8   8   TAX               ; Use a four-byte row, selected in byte X.
03:C61B   8   8   REP #$21
03:C61D  16   8   LDA $29
03:C61F  16   8   ADC $D491,X       ; Add integer X and Y offsets to the saved center. REP also cleared carry for the first add.
03:C622  16   8   STA $05
03:C624  16   8   LDA $2B
03:C626  16   8   CLC
03:C627  16   8   ADC $D493,X
03:C62A  16   8   STA $08
03:C62C  16   8   LDA $D4B1,X       ; Load two signed velocity words from the parallel table.
03:C62F  16   8   STA $1A
03:C631  16   8   LDA $D4B3,X
03:C634  16   8   STA $1C
03:C636  16   8   BRA $03:C651
```

### 03:C638

Start an outward piece at its saved center.

```asm
; Source    M   X   Instruction       Interpretation
03:C638   8   8   AND #$7F          ; Remove the top bit before forming a byte index at stride four.
03:C63A   8   8   ASL A
03:C63B   8   8   ASL A
03:C63C   8   8   TAX
03:C63D   8   8   REP #$20
03:C63F  16   8   LDA $29
03:C641  16   8   STA $05
03:C643  16   8   LDA $2B
03:C645  16   8   STA $08
03:C647  16   8   LDA $D4D1,X       ; Select the outward vector table.
03:C64A  16   8   STA $1A
03:C64C  16   8   LDA $D4D3,X
03:C64F  16   8   STA $1C
```

### 03:C651

Common initialization.

```asm
; Source    M   X   Instruction       Interpretation
03:C651  16   8   SEP #$20
03:C653   8   8   STZ $12           ; Clear the local selector and both acceleration bytes.
03:C655   8   8   STZ $1F
03:C657   8   8   STZ $1E
03:C659   8   8   LDA $0B
03:C65B   8   8   AND #$7F
03:C65D   8   8   CLC
03:C65E   8   8   ADC #$0B          ; Choose sequence $0B plus the low seven parameter bits.
03:C660   8   8   JSL $08C690
03:C664   8   8   LDA #$02
03:C666   8   8   STA $01           ; Start the movement phase with step zero. No displacement occurs on this visit.
03:C668   8   8   STZ $02
03:C66A   8   8   JML $00D859
```

### 03:C66E

Select the active path by parameter sign.

```asm
; Source    M   X   Instruction       Interpretation
03:C66E   8   8   LDA $0B
03:C670   8   8   BMI $03:C6B4      ; High-bit parameters bypass the inward step table.
03:C672   8   8   LDX $02
03:C674   8   8   JSR ($C67B,X)     ; Both inward steps return to the same position service.
03:C677   8   8   JML $00D859
```

### 03:C67F

Test both integer coordinates before moving.

```asm
; Source    M   X   Instruction       Interpretation
03:C67F   8   8   REP #$20
03:C681  16   8   LDA $05
03:C683  16   8   CMP $29
03:C685  16   8   BNE $03:C68D      ; Any X mismatch skips the Y test.
03:C687  16   8   LDA $08
03:C689  16   8   CMP $2B
03:C68B  16   8   BEQ $03:C694      ; Only exact integer equality on both axes acknowledges arrival.
03:C68D  16   8   SEP #$20
03:C68F   8   8   JSL $00D9AF       ; Otherwise move once without snapping.
03:C693   8   8   RTS
```

### 03:C694

Acknowledge arrival exactly once.

```asm
; Source    M   X   Instruction       Interpretation
03:C694  16   8   SEP #$20
03:C696   8   8   LDA #$02
03:C698   8   8   STA $02           ; Switch steps before decrementing the owner byte.
03:C69A   8   8   REP #$10
03:C69C   8  16   LDX $2D
03:C69E   8  16   DEC $0035,X       ; The child remains active and stops moving.
03:C6A1   8  16   SEP #$10
03:C6A3   8   8   RTS
```

### 03:C6A4

Wait in place after arrival.

```asm
; Source    M   X   Instruction       Interpretation
03:C6A4   8   8   REP #$10
03:C6A6   8  16   LDX $2D
03:C6A8   8  16   LDA $0035,X
03:C6AB   8  16   SEP #$10
03:C6AD   8   8   BPL $03:C6B3      ; Nonnegative values include zero. A negative owner byte queues phase four, and this visit still returns to the normal tail.
03:C6AF   8   8   LDA #$04
03:C6B1   8   8   STA $01
03:C6B3   8   8   RTS
```

### 03:C6B4

Delay a subset of the outward pieces.

```asm
; Source    M   X   Instruction       Interpretation
03:C6B4   8   8   CMP #$84
03:C6B6   8   8   BCC $03:C6CD      ; Parameters $80 through $83 begin moving immediately.
03:C6B8   8   8   LDA $02
03:C6BA   8   8   BNE $03:C6CD      ; A nonzero local step bypasses further waits.
03:C6BC   8   8   REP #$10
03:C6BE   8  16   LDX $2D
03:C6C0   8  16   LDA $0035,X
03:C6C3   8  16   SEP #$10
03:C6C5   8   8   BPL $03:C6C9
03:C6C7   8   8   INC $02           ; The first negative owner sample arms movement. The current visit still goes straight to the tail.
03:C6C9   8   8   JML $00D859
```

### 03:C6CD

Advance an outward piece before testing its window.

```asm
; Source    M   X   Instruction       Interpretation
03:C6CD   8   8   JSL $00D9AF
03:C6D1   8   8   REP #$20
03:C6D3  16   8   LDA $05
03:C6D5  16   8   SEC
03:C6D6  16   8   SBC $1E5D
03:C6D9  16   8   CLC
03:C6DA  16   8   ADC #$0020
03:C6DD  16   8   CMP #$0140
03:C6E0  16   8   BCS $03:C6F1      ; The unsigned X comparison accepts offsets -32 through 287 relative to the camera.
03:C6E2  16   8   LDA $08
03:C6E4  16   8   SEC
03:C6E5  16   8   SBC $1E60
03:C6E8  16   8   CLC
03:C6E9  16   8   ADC #$0010
03:C6EC  16   8   CMP #$0100
03:C6EF  16   8   BCC $03:C701      ; Y offsets -16 through 239 pass. Either failed test goes to the acknowledgement path.
```

### 03:C6F1

Acknowledge leaving the window.

```asm
; Source    M   X   Instruction       Interpretation
03:C6F1  16   8   SEP #$20
03:C6F3   8   8   REP #$10
03:C6F5   8  16   LDX $2D
03:C6F7   8  16   DEC $0035,X       ; Decrement the linked byte and queue phase four without another position-service call.
03:C6FA   8  16   SEP #$10
03:C6FC   8   8   LDA #$04
03:C6FE   8   8   STA $01
03:C700   8   8   RTL
```

### 03:C701

Still within the window.

```asm
; Source    M   X   Instruction       Interpretation
03:C701  16   8   SEP #$20
03:C703   8   8   JML $00D859       ; Submit the updated position.
```

### 03:C707

Final phase.

```asm
; Source    M   X   Instruction       Interpretation
03:C707   8   8   JML $00DB5C       ; Release only on the next dispatch.
```

### 80:CFA1

Ordinary type 0 sweep.

```asm
; Source    M   X   Instruction       Interpretation
80:CFA1   8   8   REP #$20
80:CFA3  16   8   LDA #$1518
80:CFA6  16   8   TCD               ; D addresses one record. SEP narrows A and the indices before testing occupancy.
80:CFA7  16   8   SEP #$30
80:CFA9   8   8   LDA $00
80:CFAB   8   8   BEQ $80:CFB0
80:CFAD   8   8   JSR $CFF1         ; Only nonzero status calls the ordinary dispatcher.
80:CFB0   8   8   LDA $1F28
80:CFB3   8   8   BNE $80:CFDE
80:CFB5   8   8   REP #$21
80:CFB7  16   8   TDC
80:CFB8  16   8   ADC #$0030
80:CFBB  16   8   CMP #$1818        ; Stride $30 from $1518 to exclusive $1818 gives sixteen records.
80:CFBE  16   8   BCC $80:CFA6
80:CFC0  16   8   SEP #$30
80:CFC2   8   8   RTS
```

### 00:DA7D

Search for a type zero slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DA7D   8   8   REP #$30
00:DA7F  16  16   LDX #$1518
00:DA82  16  16   LDA $0000,X       ; The allocator tests the full header word for zero.
00:DA85  16  16   BEQ $00:DAFF
00:DA87  16  16   TXA
00:DA88  16  16   CLC
00:DA89  16  16   ADC #$0030
00:DA8C  16  16   TAX
00:DA8D  16  16   CPX #$1818        ; The same stride and exclusive end apply as in the scheduler.
00:DA90  16  16   BCC $00:DA82
00:DA92  16  16   SEP #$20
00:DA94   8  16   LDA #$01          ; On exhaustion return A one and Z clear.
00:DA96   8  16   RTL
```

### 00:DAFF

Successful allocation.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set Z and narrow the accumulator. X remains a sixteen-bit address.
00:DB01   8  16   RTL
```

### 00:DB5C

Clear a record.

```asm
; Source    M   X   Instruction       Interpretation
00:DB5C   8   8   REP #$20
00:DB5E  16   8   STZ $00           ; Clear header, local actions and the +$0E word. Anchor, owner pointer and fractions survive these stores.
00:DB60  16   8   STZ $02
00:DB62  16   8   STZ $0E
00:DB64  16   8   SEP #$20
00:DB66   8   8   RTL
```

### 00:D9AF

Apply signed 8.8 displacement.

```asm
; Source    M   X   Instruction       Interpretation
00:D9AF   8   8   PHP
00:D9B0   8   8   REP #$21
00:D9B2  16   8   LDA $04
00:D9B4  16   8   ADC $1A           ; Add horizontal speed beginning at the fraction, then sign-extend to +$06.
00:D9B6  16   8   STA $04
00:D9B8  16   8   SEP #$20
00:D9BA   8   8   LDA #$00
00:D9BC   8   8   BIT $1B
00:D9BE   8   8   BPL $00:D9C1
00:D9C0   8   8   DEC A
00:D9C1   8   8   ADC $06
00:D9C3   8   8   STA $06
00:D9C5   8   8   REP #$20
00:D9C7  16   8   SEC
00:D9C8  16   8   LDA $07
00:D9CA  16   8   SBC $1C           ; Subtract upward speed, including the borrow into +$09. This routine applies no gravity.
00:D9CC  16   8   STA $07
00:D9CE  16   8   SEP #$20
00:D9D0   8   8   STZ $0000
00:D9D3   8   8   BIT $1D
00:D9D5   8   8   BPL $00:D9DA
00:D9D7   8   8   DEC $0000
00:D9DA   8   8   LDA $09
00:D9DC   8   8   SBC $0000
00:D9DF   8   8   STA $09
00:D9E1   8   8   PLP
```

### 00:D9E2

Movement return.

```asm
; Source    M   X   Instruction       Interpretation
00:D9E2   8   8   RTL               ; The previous PLP restored the caller's register widths.
```

### 00:D859

Common position check.

```asm
; Source    M   X   Instruction       Interpretation
00:D859   8   8   REP #$20
00:D85B  16   8   SEC
00:D85C  16   8   LDA $05
00:D85E  16   8   SBC $1E5D
00:D861  16   8   CLC
00:D862  16   8   ADC #$0020
00:D865  16   8   CMP #$0140
00:D868  16   8   BCS $00:D879      ; Use the same horizontal window as outward motion.
00:D86A  16   8   SEC
00:D86B  16   8   LDA $08
00:D86D  16   8   SBC $1E60
00:D870  16   8   CLC
00:D871  16   8   ADC #$0010
00:D874  16   8   CMP #$0100
00:D877  16   8   BCC $00:D87E
00:D879  16   8   SEP #$20
00:D87B   8   8   STZ $0E           ; An outside result only clears the window flag here. The separate outward test is what schedules retirement.
00:D87D   8   8   RTL
```

### 03:C5CC

Initialize a child of enemy $3D.

```asm
; Source    M   X   Instruction       Interpretation
03:C5CC   8  16   INC $35           ; Advance the owner's byte only on the successful constructor path.
03:C5CE   8  16   INC $0000,X
03:C5D1   8  16   LDA #$14
03:C5D3   8  16   STA $000A,X       ; Write ID $14 into the allocated type 0 record.
03:C5D6   8  16   LDA $18
03:C5D8   8  16   STA $0018,X
03:C5DB   8  16   LDA $16
03:C5DD   8  16   STA $0016,X
03:C5E0   8  16   LDA $11
03:C5E2   8  16   AND #$BF          ; Clear bit six of the copied attributes.
03:C5E4   8  16   STA $0011,X
03:C5E7   8  16   REP #$20
03:C5E9  16  16   LDA $05
03:C5EB  16  16   STA $0029,X       ; Copy integer X and Y as persistent anchor words.
03:C5EE  16  16   LDA $08
03:C5F0  16  16   STA $002B,X
03:C5F3  16  16   TDC
03:C5F4  16  16   STA $002D,X       ; Store the direct page address as a backlink. The caller sets the parameter.
03:C5F7  16  16   SEP #$20
03:C5F9   8  16   RTS
```

### 80:CEE1

Ordinary type zero update precedes the enemy update.

```asm
; Source    M   X   Instruction       Interpretation
80:CEE1   8   8   JSR $CFA1         ; Updates finish here before the later enemy pass. The selected enemy pass depends on $1F27.
80:CEE4   8   8   LDA $1F27
80:CEE7   8   8   BEQ $80:CEEE
80:CEE9   8   8   JSR $D1E3
80:CEEC   8   8   BRA $80:CEF1
```

### 80:CEEE

Call the ordinary enemy pass.

```asm
; Source    M   X   Instruction       Interpretation
80:CEEE   8   8   JSR $D1C1         ; An enemy-created type zero record cannot run in the earlier pass of this update.
```

### 80:D1C1

Ordinary enemy sweep.

```asm
; Source    M   X   Instruction       Interpretation
80:D1C1   8   8   REP #$20
80:D1C3  16   8   LDA #$0D18
80:D1C6  16   8   TCD               ; The fifteen enemy slots start at $0D18.
80:D1C7  16   8   SEP #$30
80:D1C9   8   8   LDA $00
80:D1CB   8   8   BEQ $80:D1D0
80:D1CD   8   8   JSR $D211
80:D1D0   8   8   LDA $1F27
80:D1D3   8   8   BNE $80:D1FE
80:D1D5   8   8   REP #$21
80:D1D7  16   8   TDC
80:D1D8  16   8   ADC #$0040        ; Stride $40 up to exclusive $10D8.
80:D1DB  16   8   CMP #$10D8
80:D1DE  16   8   BCC $80:D1C6
80:D1E0  16   8   SEP #$30
80:D1E2   8   8   RTS
```

### 80:D221

Enemy ID dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D221   8   8   LDA $0A
80:D223   8   8   ASL A
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; The producer uses a separate bank $80 directory at $FB8E.
```

### 80:FD8B

Enemy $3D bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FD8B   8   8   JSL $03C1D8       ; Call the placed producer.
80:FD8F   8   8   RTS
```

### 03:C1D8

Producer phase dispatch.

```asm
; Source    M   X   Instruction       Interpretation
03:C1D8   8   8   LDX $01
03:C1DA   8   8   JMP ($C1DD,X)     ; Use the even phase byte in bank $03.
```

### 03:C1E3

Wait for a horizontal player threshold.

```asm
; Source    M   X   Instruction       Interpretation
03:C1E3   8   8   LDA $02
03:C1E5   8   8   BNE $03:C1FA
03:C1E7   8   8   LDA $0B
03:C1E9   8   8   ASL A
03:C1EA   8   8   TAX
03:C1EB   8   8   REP #$20
03:C1ED  16   8   LDA $09DD         ; The unsigned word threshold uses twice the producer subtype. Equality arms the next update.
03:C1F0  16   8   CMP $D485,X
03:C1F3  16   8   SEP #$20
03:C1F5   8   8   BCC $03:C1F9
03:C1F7   8   8   INC $02
03:C1F9   8   8   RTL
```

### 03:C1FA

Initialize the placed or chained producer.

```asm
; Source    M   X   Instruction       Interpretation
03:C1FA   8   8   JSL $00DA22
03:C1FE   8   8   STZ $12
03:C200   8   8   LDA #$01
03:C202   8   8   STA $2F
03:C204   8   8   LDA $0B
03:C206   8   8   ASL A
03:C207   8   8   TAX
03:C208   8   8   ASL A
03:C209   8   8   TAY
03:C20A   8   8   REP #$20
03:C20C  16   8   LDA $D48B,X
03:C20F  16   8   STA $3C           ; Select a per-subtype X limit, then replace both integer coordinates.
03:C211  16   8   LDA $D479,Y
03:C214  16   8   STA $05
03:C216  16   8   LDA $D47B,Y
03:C219  16   8   STA $08
03:C21B  16   8   SEP #$20
03:C21D   8   8   LDA $0B
03:C21F   8   8   BNE $03:C226
03:C221   8   8   STZ $33           ; Only subtype zero resets the local progression byte and the global byte.
03:C223   8   8   STZ $1F59
03:C226   8   8   STZ $1F
03:C228   8   8   STZ $1E
03:C22A   8   8   LDA #$0A
03:C22C   8   8   JSL $08C690
03:C230   8   8   LDA #$18
03:C232   8   8   STA $36           ; Set period 24 and mask seven before selecting action zero.
03:C234   8   8   LDA #$07
03:C236   8   8   STA $37
03:C238   8   8   LDA #$02
03:C23A   8   8   STA $01
03:C23C   8   8   STZ $02
03:C23E   8   8   STZ $03
03:C240   8   8   RTL
```

### 03:C241

Producer action dispatch.

```asm
; Source    M   X   Instruction       Interpretation
03:C241   8   8   LDX $02
03:C243   8   8   JMP ($C246,X)     ; Action offset zero contains the inward requests. Offset four contains the outward requests.
```

### 03:C24E

Count assembly visits independently of child success.

```asm
; Source    M   X   Instruction       Interpretation
03:C24E   8   8   LDX $03
03:C250   8   8   JSR ($C271,X)     ; Run the current step before decrementing the outer timer.
03:C253   8   8   DEC $36
03:C255   8   8   BNE $03:C266
03:C257   8   8   LSR $37           ; Shift the mask from seven to three, one and then zero. Visit 72 advances the action even if a nested step has not completed.
03:C259   8   8   BNE $03:C262
03:C25B   8   8   LDA #$02
03:C25D   8   8   STA $02
03:C25F   8   8   STZ $03
03:C261   8   8   RTL
```

### 03:C262

Reload and test the clock.

```asm
; Source    M   X   Instruction       Interpretation
03:C262   8   8   LDA #$18
03:C264   8   8   STA $36
03:C266   8   8   LDA $09CC
03:C269   8   8   AND $37           ; The clock and remaining mask gate the position service, not the child requests.
03:C26B   8   8   BEQ $03:C261
03:C26D   8   8   JML $00D859
```

### 03:C27D

Begin the axial batch.

```asm
; Source    M   X   Instruction       Interpretation
03:C27D   8   8   STZ $35           ; Reset the live count and put three into absolute scratch $0000 before the first search.
03:C27F   8   8   LDA #$03
03:C281   8   8   STA $0000
03:C284   8   8   JSL $00DA7D
```

### 03:C288

Issue parameters seven down to four.

```asm
; Source    M   X   Instruction       Interpretation
03:C288   8  16   BNE $03:C29B      ; First failure ends the loop without retry or rollback.
03:C28A   8  16   JSR $C5CC
03:C28D   8  16   LDA $0000
03:C290   8  16   CLC
03:C291   8  16   ADC #$04
03:C293   8  16   STA $000B,X       ; The low scratch byte plus four selects a row.
03:C296   8  16   DEC $0000
03:C299   8  16   BPL $03:C284
03:C29B   8  16   SEP #$10
03:C29D   8   8   LDA #$02
03:C29F   8   8   STA $03           ; Advance even when every allocation failed.
03:C2A1   8   8   RTS
```

### 03:C2A2

Wait on the first count.

```asm
; Source    M   X   Instruction       Interpretation
03:C2A2   8   8   LDA $35
03:C2A4   8   8   BNE $03:C2AA      ; Zero selects the second batch for the next visit.
03:C2A6   8   8   LDA #$04
03:C2A8   8   8   STA $03
03:C2AA   8   8   RTS
```

### 03:C2AB

Begin the diagonal batch.

```asm
; Source    M   X   Instruction       Interpretation
03:C2AB   8   8   STZ $35           ; Reset the count again. The earlier group remains stationary.
03:C2AD   8   8   LDA #$03
03:C2AF   8   8   STA $0000
03:C2B2   8   8   JSL $00DA7D
```

### 03:C2B6

Issue parameters three down to zero.

```asm
; Source    M   X   Instruction       Interpretation
03:C2B6   8  16   BNE $03:C2C6      ; A partial batch stops at the first shortage.
03:C2B8   8  16   JSR $C5CC
03:C2BB   8  16   LDA $0000
03:C2BE   8  16   STA $000B,X       ; Use the scratch byte directly.
03:C2C1   8  16   DEC $0000
03:C2C4   8  16   BPL $03:C2B2
03:C2C6   8  16   SEP #$10
03:C2C8   8   8   LDA #$06
03:C2CA   8   8   STA $03
03:C2CC   8   8   RTS
```

### 03:C2CD

Release both inward batches.

```asm
; Source    M   X   Instruction       Interpretation
03:C2CD   8   8   LDA $35
03:C2CF   8   8   BNE $03:C2E2
03:C2D1   8   8   LDA #$FF
03:C2D3   8   8   STA $35           ; Write $FF only after the second count reaches zero. Both groups observe this same sign.
03:C2D5   8   8   LDA $33
03:C2D7   8   8   CLC
03:C2D8   8   8   ADC #$04
03:C2DA   8   8   JSL $08C690
03:C2DE   8   8   LDA #$08
03:C2E0   8   8   STA $03
03:C2E2   8   8   RTS
```

### 03:C2E3

Wait for a negative event byte.

```asm
; Source    M   X   Instruction       Interpretation
03:C2E3   8   8   JSL $08C673
03:C2E7   8   8   LDA $0F
03:C2E9   8   8   BPL $03:C30F
03:C2EB   8   8   LDA $33
03:C2ED   8   8   CLC
03:C2EE   8   8   ADC #$00
03:C2F0   8   8   JSL $08C690
03:C2F4   8   8   REP #$20
03:C2F6  16   8   LDA $33
03:C2F8  16   8   AND #$00FF        ; Compute $D46A plus five times the progression byte and store it as descriptor +$20.
03:C2FB  16   8   STA $0000
03:C2FE  16   8   ASL A
03:C2FF  16   8   ASL A
03:C300  16   8   CLC
03:C301  16   8   ADC $0000
03:C304  16   8   ADC #$D46A
03:C307  16   8   STA $20
03:C309  16   8   SEP #$20
03:C30B   8   8   LDA #$0A
03:C30D   8   8   STA $03
```

### 03:C30F

No additional requests.

```asm
; Source    M   X   Instruction       Interpretation
03:C30F   8   8   RTS               ; Return to the independent 24-count timer.
```

### 03:C310

Allow a player-contact override.

```asm
; Source    M   X   Instruction       Interpretation
03:C310   8   8   LDX $03
03:C312   8   8   JSR ($C338,X)
03:C315   8   8   LDA $1F1D
03:C318   8   8   BNE $03:C334
03:C31A   8   8   LDA $09FF
03:C31D   8   8   AND #$7F
03:C31F   8   8   BEQ $03:C334      ; Only when $1F1D is clear and masked player health nonzero can this check switch to action six.
03:C321   8   8   REP #$10
03:C323   8  16   LDX #$09D8
03:C326   8  16   JSL $08D865
03:C32A   8  16   SEP #$10
03:C32C   8   8   BCC $03:C334
03:C32E   8   8   LDA #$06
03:C330   8   8   STA $02
03:C332   8   8   STZ $03
03:C334   8   8   JML $00D859
```

### 03:C3BC

Enter scattering after the event marker.

```asm
; Source    M   X   Instruction       Interpretation
03:C3BC   8   8   JSL $08C673
03:C3C0   8   8   LDA $0F
03:C3C2   8   8   BPL $03:C3DB
03:C3C4   8   8   LDA $33
03:C3C6   8   8   CMP #$02
03:C3C8   8   8   BEQ $03:C3CD      ; Advance the progression byte unless it is already two.
03:C3CA   8   8   INC A
03:C3CB   8   8   STA $33
03:C3CD   8   8   LDA #$20
03:C3CF   8   8   STA $36           ; Load 32 and mask three before selecting action four.
03:C3D1   8   8   LDA #$03
03:C3D3   8   8   STA $37
03:C3D5   8   8   LDA #$04
03:C3D7   8   8   STA $02
03:C3D9   8   8   STZ $03
03:C3DB   8   8   RTS
```

### 03:C3DC

Count scatter visits independently of the shared byte.

```asm
; Source    M   X   Instruction       Interpretation
03:C3DC   8   8   LDX $03
03:C3DE   8   8   JSR ($C40C,X)     ; Call the scatter step first.
03:C3E1   8   8   DEC $36
03:C3E3   8   8   BNE $03:C3F1
03:C3E5   8   8   LDA $37
03:C3E7   8   8   BMI $03:C407
03:C3E9   8   8   ORA #$80          ; The first timer expiry sets the mask sign bit and reloads 32.
03:C3EB   8   8   STA $37
03:C3ED   8   8   LDA #$20
03:C3EF   8   8   STA $36
03:C3F1   8   8   LDA $37
03:C3F3   8   8   BMI $03:C3FC
03:C3F5   8   8   AND $09CC
03:C3F8   8   8   BEQ $03:C40B
03:C3FA   8   8   BRA $03:C403      ; Positive and negative masks admit opposite clock conditions.
```

### 03:C3FC

Position tail for the second interval.

```asm
; Source    M   X   Instruction       Interpretation
03:C3FC   8   8   AND #$0F
03:C3FE   8   8   AND $09CC
03:C401   8   8   BNE $03:C40B      ; The low-nibble mask now requires a zero result.
03:C403   8   8   JML $00D859
```

### 03:C407

Retire the producer.

```asm
; Source    M   X   Instruction       Interpretation
03:C407   8   8   LDA #$04
03:C409   8   8   STA $01           ; The second expiry selects phase four even if the nested count never equaled four.
03:C40B   8   8   RTL
```

### 03:C412

Check whether another producer can be requested.

```asm
; Source    M   X   Instruction       Interpretation
03:C412   8   8   LDA $0B
03:C414   8   8   CMP #$02
03:C416   8   8   BEQ $03:C433      ; Subtype two skips the successor.
03:C418   8   8   JSL $00DAE5
```

### 03:C41C

Pass the progression to a successor.

```asm
; Source    M   X   Instruction       Interpretation
03:C41C   8  16   BNE $03:C431      ; Failure still reaches the independent scatter requests.
03:C41E   8  16   INC $0000,X
03:C421   8  16   LDA #$3D
03:C423   8  16   STA $000A,X       ; Publish another enemy $3D, increment the subtype, and copy the progression byte.
03:C426   8  16   LDA $0B
03:C428   8  16   INC A
03:C429   8  16   STA $000B,X
03:C42C   8  16   LDA $33
03:C42E   8  16   STA $0033,X
03:C431   8  16   SEP #$10
```

### 03:C433

Begin a descending series of eight.

```asm
; Source    M   X   Instruction       Interpretation
03:C433   8   8   STZ $35           ; Reset the accepted count before requesting slot seven.
03:C435   8   8   LDA #$07
03:C437   8   8   STA $0000
03:C43A   8   8   JSL $00DA7D
```

### 03:C43E

Set bit seven on each outward parameter.

```asm
; Source    M   X   Instruction       Interpretation
03:C43E   8  16   BNE $03:C450      ; First failure exits the loop.
03:C440   8  16   JSR $C5CC
03:C443   8  16   LDA $0000
03:C446   8  16   ORA #$80
03:C448   8  16   STA $000B,X       ; Descending order requests $87 through $84 before $83 through $80.
03:C44B   8  16   DEC $0000
03:C44E   8  16   BPL $03:C43A
03:C450   8  16   SEP #$10
03:C452   8   8   LDA #$0A
03:C454   8   8   JSL $08C690
03:C458   8   8   LDA #$02
03:C45A   8   8   STA $03
03:C45C   8   8   RTS
```

### 03:C45D

Signal the four delayed pieces.

```asm
; Source    M   X   Instruction       Interpretation
03:C45D   8   8   LDA $35
03:C45F   8   8   CMP #$04          ; Equality to four is required, even in a partial batch.
03:C461   8   8   BNE $03:C46B
03:C463   8   8   LDA #$FF
03:C465   8   8   STA $35           ; Store $FF and switch to an empty step.
03:C467   8   8   LDA #$04
03:C469   8   8   STA $03
```

### 03:C46B

No more scatter requests.

```asm
; Source    M   X   Instruction       Interpretation
03:C46B   8   8   RTS               ; The outer countdown continues.
```

### 03:C46C

Alternate player-contact action.

```asm
; Source    M   X   Instruction       Interpretation
03:C46C   8   8   LDX $03
03:C46E   8   8   JSR ($C475,X)     ; The selected step can eventually enter the same scatter action.
03:C471   8   8   JML $00D859
```

### 03:C57B

Alternate entry to scatter.

```asm
; Source    M   X   Instruction       Interpretation
03:C57B   8   8   JSL $08C673
03:C57F   8   8   LDA $0F
03:C581   8   8   BPL $03:C591
03:C583   8   8   LDA #$20
03:C585   8   8   STA $36
03:C587   8   8   LDA #$03
03:C589   8   8   STA $37
03:C58B   8   8   LDA #$04
03:C58D   8   8   STA $02           ; Reload 32 and three and start the same action four at step zero.
03:C58F   8   8   STZ $03
03:C591   8   8   RTS
```

### 03:C592

Clear the producer header.

```asm
; Source    M   X   Instruction       Interpretation
03:C592   8   8   JML $00DB5C       ; This service leaves +$35 intact.
```

### 80:CED7

Choose the type zero update pass.

```asm
; Source    M   X   Instruction       Interpretation
80:CED7   8   8   LDX $1F28
80:CEDA   8   8   BEQ $80:CEE1      ; Zero permits ordinary dispatch before the enemy pass.
80:CEDC   8   8   JSR $CFC3
80:CEDF   8   8   BRA $80:CEE4
```

### 80:CFC3

Restricted sweep.

```asm
; Source    M   X   Instruction       Interpretation
80:CFC3   8   8   REP #$20
80:CFC5  16   8   LDA #$1518
80:CFC8  16   8   TCD
80:CFC9  16   8   SEP #$30
80:CFCB   8   8   LDA $00
80:CFCD   8   8   BEQ $80:CFDE
80:CFCF   8   8   BPL $80:CFD6      ; Only status bit seven admits controller execution on this branch.
80:CFD1   8   8   JSR $CFFB
80:CFD4   8   8   BRA $80:CFDE
```

### 80:CFD6

Position-only path.

```asm
; Source    M   X   Instruction       Interpretation
80:CFD6   8   8   LDA $0E
80:CFD8   8   8   BPL $80:CFDE      ; An ordinary positive header may still use a position service, without advancing the controller.
80:CFDA   8   8   JSL $00D834
```

### 80:CFDE

Advance the restricted scan.

```asm
; Source    M   X   Instruction       Interpretation
80:CFDE   8   8   LDA $1F28
80:CFE1   8   8   BEQ $80:CFB0      ; The global can also switch back to the ordinary tail during a scan.
80:CFE3   8   8   REP #$21
80:CFE5  16   8   TDC
80:CFE6  16   8   ADC #$0030
80:CFE9  16   8   CMP #$1818
80:CFEC  16   8   BCC $80:CFC8
80:CFEE  16   8   SEP #$30
80:CFF0   8   8   RTS
```

### 80:D211

Save integer coordinates before enemy dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D211   8   8   REP #$20
80:D213  16   8   LDA $05
80:D215  16   8   STA $22           ; Store the pre-action position.
80:D217  16   8   LDA $08
80:D219  16   8   STA $24
80:D21B  16   8   SEP #$20
80:D21D   8   8   LDA #$80
80:D21F   8   8   TRB $0E
```

### 00:D87E

Position accepted.

```asm
; Source    M   X   Instruction       Interpretation
00:D87E  16   8   SEP #$20
00:D880   8   8   LDA #$81
00:D882   8   8   STA $0E           ; Write $81 and dispatch by the local selector.
00:D884   8   8   SEP #$30
00:D886   8   8   LDX $12
00:D888   8   8   BPL $00:D88C
00:D88A   8   8   LDX #$0A
00:D88C   8   8   JMP ($D88F,X)
```

### 03:C342

Capture an aim target.

```asm
; Source    M   X   Instruction       Interpretation
03:C342   8   8   REP #$20
03:C344  16   8   LDA $09DD
03:C347  16   8   STA $38           ; Copy both player coordinates once per approach.
03:C349  16   8   LDA $09E0
03:C34C  16   8   STA $3A
03:C34E  16   8   SEP #$20
03:C350   8   8   LDA #$02
03:C352   8   8   STA $03
03:C354   8   8   RTS
```

### 03:C355

Move toward the captured point.

```asm
; Source    M   X   Instruction       Interpretation
03:C355   8   8   JSR $C596
03:C358   8   8   REP #$20
03:C35A  16   8   LDA $05
03:C35C  16   8   SEC
03:C35D  16   8   SBC $38
03:C35F  16   8   BPL $03:C365
03:C361  16   8   EOR #$FFFF
03:C364  16   8   INC A
03:C365  16   8   CMP #$0018
03:C368  16   8   BCS $03:C384      ; Require absolute integer X and Y deltas below 24.
03:C36A  16   8   LDA $08
03:C36C  16   8   SEC
03:C36D  16   8   SBC $3A
03:C36F  16   8   BPL $03:C375
03:C371  16   8   EOR #$FFFF
03:C374  16   8   INC A
03:C375  16   8   CMP #$0018
03:C378  16   8   BCS $03:C384
03:C37A  16   8   SEP #$20
03:C37C   8   8   LDA #$05
03:C37E   8   8   STA $34           ; Then continue tracking the saved point for five more visits.
03:C380   8   8   LDA #$04
03:C382   8   8   STA $03
03:C384   8   8   SEP #$20
03:C386   8   8   BRA $03:C3A3
```

### 03:C388

Hold the approach.

```asm
; Source    M   X   Instruction       Interpretation
03:C388   8   8   JSR $C596
03:C38B   8   8   DEC $34
03:C38D   8   8   BNE $03:C397
03:C38F   8   8   LDA #$0F
03:C391   8   8   STA $34           ; Reload fifteen before stepping into the delay.
03:C393   8   8   LDA #$06
03:C395   8   8   STA $03
03:C397   8   8   BRA $03:C3A3
```

### 03:C399

Delay and rearm.

```asm
; Source    M   X   Instruction       Interpretation
03:C399   8   8   JSL $08C673
03:C39D   8   8   DEC $34
03:C39F   8   8   BNE $03:C3A3
03:C3A1   8   8   STZ $03           ; At zero, sample the player again on the next approach.
```

### 03:C3A3

Check for the next scanner site.

```asm
; Source    M   X   Instruction       Interpretation
03:C3A3   8   8   REP #$20
03:C3A5  16   8   LDA $09DD
03:C3A8  16   8   CMP $3C
03:C3AA  16   8   SEP #$20
03:C3AC   8   8   BCC $03:C3BB      ; An unsigned player X at least the stored limit selects the end step.
03:C3AE   8   8   LDA $33
03:C3B0   8   8   CLC
03:C3B1   8   8   ADC #$13
03:C3B3   8   8   JSL $08C690
03:C3B7   8   8   LDA #$08
03:C3B9   8   8   STA $03
03:C3BB   8   8   RTS
```

### 03:C596

Produce movement from saved player coordinates.

```asm
; Source    M   X   Instruction       Interpretation
03:C596   8   8   REP #$20
03:C598  16   8   LDA $05
03:C59A  16   8   STA $0000
03:C59D  16   8   LDA $08
03:C59F  16   8   STA $0002
03:C5A2  16   8   LDA $38
03:C5A4  16   8   STA $0004
03:C5A7  16   8   LDA $3A
03:C5A9  16   8   STA $0006
03:C5AC  16   8   SEP #$20
03:C5AE   8   8   JSL $08DD85       ; Supply four coordinate words to the direction service.
03:C5B2   8   8   ASL A
03:C5B3   8   8   ASL A
03:C5B4   8   8   TAX
03:C5B5   8   8   REP #$20
03:C5B7  16   8   LDA $F324,X       ; The direction times four selects two signed velocities before the same integrator used by the pieces.
03:C5BA  16   8   STA $1A
03:C5BC  16   8   LDA $F326,X
03:C5BF  16   8   STA $1C
03:C5C1  16   8   SEP #$20
03:C5C3   8   8   JSL $00D9AF
03:C5C7   8   8   JSL $08C673
03:C5CB   8   8   RTS
```

### 03:C481

Player contact selects restricted scans.

```asm
; Source    M   X   Instruction       Interpretation
03:C481   8   8   JSL $08DC64
03:C485   8   8   LDA #$7F
03:C487   8   8   STA $1F25
03:C48A   8   8   STA $1F26
03:C48D   8   8   STA $1F27
03:C490   8   8   STA $1F28         ; Write $7F to the type zero sweep switch. Set the producer header to $80 so it can continue in restricted mode.
03:C493   8   8   STA $1F29
03:C496   8   8   STA $1F2A
03:C499   8   8   STA $1F2B
03:C49C   8   8   STA $1F2C
03:C49F   8   8   LDA #$80
03:C4A1   8   8   STA $00
03:C4A3   8   8   LDA #$01
03:C4A5   8   8   STA $09E6
03:C4A8   8   8   LDY #$80
03:C4AA   8   8   LDA #$FF
03:C4AC   8   8   JSL $0084FB
03:C4B0   8   8   LDA #$02
03:C4B2   8   8   STA $03
03:C4B4   8   8   RTS
```

### 03:C4B5

Approach the player by integer X.

```asm
; Source    M   X   Instruction       Interpretation
03:C4B5   8   8   REP #$20
03:C4B7  16   8   LDX #$00
03:C4B9  16   8   LDA $05
03:C4BB  16   8   CMP $09DD
03:C4BE  16   8   BEQ $03:C4C9
03:C4C0  16   8   BCS $03:C4C5      ; Change X by at most one pixel until equal.
03:C4C2  16   8   INC A
03:C4C3  16   8   BRA $03:C4C6
```

### 03:C4C5

Update X and test Y.

```asm
; Source    M   X   Instruction       Interpretation
03:C4C5  16   8   DEC A
03:C4C6  16   8   INX
03:C4C7  16   8   STA $05
03:C4C9  16   8   LDA $08
03:C4CB  16   8   CMP $09E0
03:C4CE  16   8   BEQ $03:C4D9      ; If Y differs, apply the same one-pixel approach.
03:C4D0  16   8   BCS $03:C4D5
03:C4D2  16   8   INC A
03:C4D3  16   8   BRA $03:C4D6
```

### 03:C4D5

Wait for exact alignment.

```asm
; Source    M   X   Instruction       Interpretation
03:C4D5  16   8   DEC A
03:C4D6  16   8   INX
03:C4D7  16   8   STA $08
03:C4D9  16   8   SEP #$20
03:C4DB   8   8   CPX #$00
03:C4DD   8   8   BNE $03:C4F4      ; Any movement defers the next step by a visit.
03:C4DF   8   8   STZ $00C9
03:C4E2   8   8   LDA #$83
03:C4E4   8   8   STA $00CA
03:C4E7   8   8   STZ $00CB
03:C4EA   8   8   STZ $00CC
03:C4ED   8   8   STZ $00CD
03:C4F0   8   8   LDA #$04
03:C4F2   8   8   STA $03
03:C4F4   8   8   RTS
```

### 03:C4F5

Advance three linked counters.

```asm
; Source    M   X   Instruction       Interpretation
03:C4F5   8   8   LDA $00CB
03:C4F8   8   8   INC A
03:C4F9   8   8   STA $00CB
03:C4FC   8   8   STA $00CC
03:C4FF   8   8   STA $00CD
03:C502   8   8   CMP #$10          ; At sixteen, set a sixty-visit hold.
03:C504   8   8   BNE $03:C517
03:C506   8   8   LDA #$3C
03:C508   8   8   STA $34
03:C50A   8   8   LDA $33
03:C50C   8   8   CLC
03:C50D   8   8   ADC #$07
03:C50F   8   8   JSL $08C690
03:C513   8   8   LDA #$06
03:C515   8   8   STA $03
03:C517   8   8   RTS
```

### 03:C518

Update the shared progression.

```asm
; Source    M   X   Instruction       Interpretation
03:C518   8   8   JSL $08C673
03:C51C   8   8   JSR $C5FA
03:C51F   8   8   DEC $34
03:C521   8   8   BNE $03:C532
03:C523   8   8   LDA $1F59
03:C526   8   8   CMP #$03
03:C528   8   8   BEQ $03:C52E      ; The normal sequence increments the global until it equals three.
03:C52A   8   8   INC A
03:C52B   8   8   STA $1F59
03:C52E   8   8   LDA #$08
03:C530   8   8   STA $03
03:C532   8   8   RTS
```

### 03:C533

Restore ordinary passes.

```asm
; Source    M   X   Instruction       Interpretation
03:C533   8   8   LDA $00CB
03:C536   8   8   DEC A
03:C537   8   8   STA $00CB
03:C53A   8   8   STA $00CC
03:C53D   8   8   STA $00CD
03:C540   8   8   BNE $03:C57A      ; The decremented byte must reach zero before restoring the scan switches.
03:C542   8   8   STZ $00C9
03:C545   8   8   STZ $00CA
03:C548   8   8   JSL $08DC9C
03:C54C   8   8   STZ $1F25
03:C54F   8   8   STZ $1F26
03:C552   8   8   STZ $1F27
03:C555   8   8   STZ $1F28         ; Clear the type zero restriction and resume the ordinary producer status.
03:C558   8   8   STZ $1F29
03:C55B   8   8   STZ $1F2A
03:C55E   8   8   STZ $1F2B
03:C561   8   8   STZ $1F2C
03:C564   8   8   LDA #$01
03:C566   8   8   STA $00
03:C568   8   8   LDY #$FF
03:C56A   8   8   LDA #$FE
03:C56C   8   8   JSL $0084FB
03:C570   8   8   LDA #$15
03:C572   8   8   JSL $08C690
03:C576   8   8   LDA #$0A
03:C578   8   8   STA $03
03:C57A   8   8   RTS
```

### 03:C5FA

Consume a pending low event value.

```asm
; Source    M   X   Instruction       Interpretation
03:C5FA   8   8   LDA $0F
03:C5FC   8   8   AND #$7F
03:C5FE   8   8   BEQ $03:C608      ; A nonzero low seven bits clear the byte before the service.
03:C600   8   8   STZ $0F
03:C602   8   8   LDA #$75
03:C604   8   8   JSL $00851E
03:C608   8   8   RTS
```

### 01:FA5E

Separate candidate for the same local selector.

```asm
; Source    M   X   Instruction       Interpretation
01:FA5E   8   8   REP #$30
01:FA60  16  16   LDX #$1518
01:FA63  16  16   LDA $0000,X       ; Check occupied header words in the same $1518 pool.
01:FA66  16  16   BEQ $01:FA74
01:FA68  16  16   LDA $000A,X
01:FA6B  16  16   AND #$00FF
01:FA6E  16  16   CMP #$0014        ; Return on an existing $14.
01:FA71  16  16   BNE $01:FA74
01:FA73  16  16   RTS
```

### 01:FA74

Scan remaining records.

```asm
; Source    M   X   Instruction       Interpretation
01:FA74  16  16   TXA
01:FA75  16  16   CLC
01:FA76  16  16   ADC #$0030
01:FA79  16  16   TAX
01:FA7A  16  16   CMP #$1818
01:FA7D  16  16   BCC $01:FA63
01:FA7F  16  16   LDY #$0002        ; After the last record, load a word index of two before narrowing both registers.
01:FA82  16  16   SEP #$30
```

### 01:FA84

Request a candidate slot.

```asm
; Source    M   X   Instruction       Interpretation
01:FA84   8   8   JSL $00DA7D       ; The allocator changes the index width.
```

### 01:FA88

A second static ID writer.

```asm
; Source    M   X   Instruction       Interpretation
01:FA88   8  16   BNE $01:FA9B
01:FA8A   8  16   INC $0000,X
01:FA8D   8  16   LDA #$14
01:FA8F   8  16   STA $000A,X       ; Publish type zero ID $14.
01:FA92   8  16   LDA $F16D,Y
01:FA95   8  16   STA $000B,X       ; Store only the table argument here. This path lacks the scanner constructor's anchor and backlink stores.
01:FA98   8  16   DEY
01:FA99   8  16   BPL $01:FA84
01:FA9B   8  16   RTS
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `XSharp.Enemies.X2/X2ActorDispatcher.cs`
- `docs/levels/entity-proximity-activation.md`
- `XSharp.LevelSandbox/Assets/Levels/X2/05.xlevel`
- `XSharp.Enemies.X2/X2ActorMotion.cs`
- `EnemyExtractor/Data/catalog.json`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `docs/bosses/X2.md`
- `tools/parity/test_x2_scanner_route.py`

## Open questions

- The vector tables use DBR $06 and low RAM uses the usual mirrors. With no interruption or competing writer the 264-pixel offsets divide by twelve into 22 movement visits. The twenty-third active visit tests equality and acknowledges arrival. This is not a display-frame observation.
- test_x2_scanner_route.py supplies a stationary outbound owner at (4912,1608), camera (4784,1500), with exactly zero through eight free type 0 records. Count the scatter request as zero. With four successes the equality signal fires on visit one, with five through eight on visit twelve. At one through three successes all pieces wait. They survive the owner's slot clear on visit 64 and still read its +$35. In a prepared reuse control, a new waiting owner in that slot is given $80 at +$35. The pieces advance their phase, leave the screen and decrement that same field to $80 minus the surviving count. The forced reservations and replacement are controlled tests. No exhaustion is inferred on the CP1 route.
- Under the ordinary schedule with space for all requests, take the first assembly request as visit zero. Group one initializes on visit 1 and acknowledges on 24. Group two is requested on 25 and acknowledges on 49. The parent writes $FF on 49, the children queue release on 50 and clear on 51. Pauses, restricted scans and other writers can invalidate these visit counts.
- At $01FA5E a second routine checks this pool and could request ID $14 without seeding the usual anchor or owner fields. It uses parameters $84, $82 and zero under DBR $06. No caller or execution of this routine was established. The scanner association is supported by its separate direct constructor.
- X2ActorMotion.Step includes gravity in its ordinary actor path. The child uses the direct $00D9AF velocity integrator and preserves both velocity words. The generic projectile slots at $1318 and small effects at $1818 in X2ActorDispatcher are separate from this $1518 pool. These source comparisons do not establish a managed implementation or runtime parity.
- The CP1 route reaches the two assembly requests on t422 and 447, then 696 and 721, 957 and 982, 2232 and 2257, 2546 and 2571. The first three pairs belong to scanner stations. The last two serve Raider Killer's intro. The parent release signal at $03:C2D3 follows the second request by 24 visits in all five cases. The separately measured outbound signals at $03:C465 occur at 650, 967, 1607, 2433 and 2747.
