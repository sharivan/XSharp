# X3 — Carry Arm arena and scripted player centering

USA X3 SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. Enemy $0F dispatches through $00:FA4D to a bank-$07 encounter with twelve active phases. The documented stage $01 placement at ($1390,$0580) matches the C# automatic binding condition. On exit, an unmounted player must reach action $66 and substate $08. The native handler accepts integer X of $142F, $1430 or $1431 without snapping or clearing stored velocity. It tests that tolerance before floor contact. A mounted actor instead requires ride state $28. The encounter reapplies the player command if the expected player action is absent. These are specific control and timing differences from the managed direction overlay.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Carry Arm direct page | +$01 | 1 | Outer lifetime byte. The normal sequence is initialization $00, active $02, final delay $04. | `07:B030`, `07:B2A1` |
| Carry Arm direct page | +$02 | 1 | Active phase in two-byte steps from $00 through $16. The entry resets it to zero. | `07:B081`, `07:B050`, `07:B0C5`, `07:B172`, `07:B1BF`, `07:B226`, `07:B24C`, `07:B266`, `07:B28A` |
| Carry Arm direct page | +$05 | 2 | Integer body X, written without clearing +$04. | `07:B147` |
| Carry Arm direct page | +$08 | 2 | Integer body Y. The threshold checks precede movement and preserve fractional +$07. | `07:B14C`, `07:B159`, `07:B231` |
| Carry Arm direct page | +$12 | 1 | Body byte alternates between $0C and $08. The companion has its own value. | `07:B04C`, `07:B137`, `07:B252` |
| Carry Arm direct page | +$1C | 2 | Signed native vertical speed, initially -128 subpixels per pass. Position subtracts speed. Exit negates the stored value. | `07:B06F`, `07:B1F6`, `07:B1FC` |
| Carry Arm direct page | +$20 | 2 | Descriptor offset $BD79. Reads depend on the data bank, ordinarily $06. | `07:B065` |
| Carry Arm direct page | +$34 | 2 | Camera-top word plus 96 at initialization. Lower and raise operations update all sixteen bits but test only the low byte. | `07:B060`, `07:B129`, `07:B12D`, `07:B259`, `07:B25D`, `07:B327` |
| Carry Arm direct page | +$36 | 1 | Wrapping request counter while deployed. Later reused for independent 60 and 120 update delays. | `07:B0E1`, `07:B198`, `07:B1B0`, `07:B1BB`, `07:B290`, `07:B297`, `07:B2C8`, `07:B2CB` |
| Carry Arm direct page | +$38 | 2 | Remaining deployment updates, initially 2400. Child gates are checked only at zero on entry. | `07:B06A`, `07:B17F`, `07:B183` |
| Carry Arm direct page | +$3A | 2 | Companion record base. Used as a direct page during movement and cleared after raising. | `07:B3E9`, `07:B13B`, `07:B161`, `07:B200`, `07:B239`, `07:B248` |
| Carry Arm direct page | +$3C | 1 | Full saved player flag byte. | `07:B10E`, `07:B212` |
| Carry Arm direct page | +$3D | 1 | Only bits $30 of the ride byte are saved when a ride is present. | `07:B11F`, `07:B221` |
| Carry Arm direct page | +$3E | 2 | Previous vertical camera bound saved before replacement. | `07:B0B4`, `07:B2D2` |
| Companion record reached through +$3A | +$0C | 2 | Absolute low-RAM offset to the owning body pointer word, computed as body D plus $003A. | `07:B3DD`, `07:B3E0` |
| Companion record reached through +$3A | +$1C | 2 | Signed Q8 vertical speed, initially -80 and reversed independently of the body. | `07:B3E6`, `07:B202`, `07:B209` |
| Low WRAM | $1FC6 | 1 | Bit 6 suppresses initialization. The writer and campaign mapping remain unestablished. | `07:B03B` |
| Low WRAM | $1F54 | 1 | Bits zero and one track occupied payload bays. Bit two tracks the capsule. The expired gate requires the full byte to be zero. | `07:B054`, `07:B18E`, `07:B19C`, `07:B3F6` |
| Low WRAM | $1E6E | 4 | Consecutive camera-left minimum and maximum words. Lock both to $1400, later restore the hard-coded pair $0C00 and $1600. | `07:B0AB`, `07:B0AE`, `07:B2BB`, `07:B2C1` |
| Low WRAM | $1E78 | 2 | Vertical camera bound. Saved and restored separately from the two horizontal limits. | `07:B0B1`, `07:B0B9`, `07:B2D4` |
| Low WRAM | $0A7A | 1 | The player byte is saved whole before the arena sets bits $30. Restore overwrites the entire byte. | `07:B10B`, `07:B112`, `07:B214` |
| Low WRAM | $0CFB | 1 | Only ride bits $30 are replaced during restoration. | `07:B11A`, `07:B123`, `07:B21E`, `07:B223` |
| Low WRAM | $0CD3 | 1 | Bit 6 selects the ride target and release routes. The arena additionally checks $0CC8 for ride readiness. | `07:B1D6`, `04:D25A`, `04:D16C` |
| Low WRAM | $0CCA | 1 | Ride action $26 is submitted for centering. Readiness tests $28. Release selects $02. | `04:D28E`, `07:B1DB`, `04:D18A` |
| Low WRAM | $0D04 | 2 | Ride target X, set with two byte stores. | `04:D297`, `04:D29D` |
| Low WRAM | $0A7D | 1 | Player +$A5. Bit four vetoes command submission. Bit seven is cleared for normal submission. | `04:D253`, `04:D266` |
| Low WRAM | $0A7B | 1 | Player +$A3. The command service queues $E6 for centering and $80 for idle. | `04:D261`, `04:D175` |
| Player direct page $09D8 | +$02 | 1 | Current action. The arena waits for $66 on the player route. | `04:823F`, `07:B1E4` |
| Player direct page $09D8 | +$03 | 1 | Player action phase. The arena accepts $08. The action sets this phase when the integer target error is less than two. | `04:A1BA`, `04:A1EB`, `04:A227`, `07:B1EB` |
| Player direct page $09D8 | +$1A | 2 | Signed Q8 centering speed, selected in phase four and used in phase six. | `04:A202`, `04:A23D` |
| Player direct page $09D8 | +$B0 | 2 | Integer goal X at $0A88, set to $1430 by both arena calls. | `04:D27B`, `04:D281`, `04:A1FB`, `04:A216` |
| Projectile pool $1318 through $1517, stride $40 | +$0A | 1 | ID must be $0A and the active byte at offset zero must be nonzero to delay exit. | `07:B41E`, `07:B425` |
| Transport or capsule enemy slot, stride $40 | +$0A | 2 | ID and subtype bytes. Transport uses $0A and $00. Capsule uses $16 and $03. | `07:B3A4`, `07:B3A7`, `07:B3FE`, `07:B403` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:FA4D` | `52 FB` | `00` | `00:FB52` | `00:DD24` | Enemy $0F at word offset $1E of $FA2F. |
| `00:FB53` | `30 B0 07` | encoded | `07:B030` | `00:FB52` | Long call to the arena root. |
| `07:B035` | `3B B0` | `07` | `07:B03B` | `07:B032` | Initialize. |
| `07:B037` | `81 B0` | `07` | `07:B081` | `07:B032` | Dispatch active phases. |
| `07:B039` | `CB B2` | `07` | `07:B2CB` | `07:B032` | Finish restoration. |
| `07:B0C0` | `4B D2 04` | encoded | `04:D24B` | `07:B0BF` | Entrance target. |
| `07:B1C9` | `4B D2 04` | encoded | `04:D24B` | `07:B1C8` | Exit target and retries. |
| `07:B177` | `69 D1 04` | encoded | `04:D169` | `07:B176` | Release for deployment. |
| `07:B2DA` | `69 D1 04` | encoded | `04:D169` | `07:B2D9` | Release at retirement. |
| `07:B074` | `AD B3` | `07` | `07:B3AD` | `07:B073` | Create the companion link. |
| `07:B3AE` | `59 D8 02` | encoded | `02:D859` | `07:B3AD` | Small-effect slot search. |
| `07:B18A` | `17 B4` | `07` | `07:B417` | `07:B189` | Projectile exit gate. |
| `07:B1AA` | `EE B3` | `07` | `07:B3EE` | `07:B1A9` | Request a capsule. |
| `07:B1B9` | `99 B3` | `07` | `07:B399` | `07:B1B8` | Request a transport. |
| `07:B39A` | `A7 D8 02` | encoded | `02:D8A7` | `07:B399` | Enemy allocator for a transport. |
| `07:B3EF` | `A7 D8 02` | encoded | `02:D8A7` | `07:B3EE` | Enemy allocator for a capsule. |
| `07:B165` | `12 D8 02` | encoded | `02:D812` | `07:B164` | Lower the companion. |
| `07:B16A` | `12 D8 02` | encoded | `02:D812` | `07:B169` | Lower the body. |
| `07:B23D` | `12 D8 02` | encoded | `02:D812` | `07:B23C` | Raise the companion. |
| `07:B242` | `12 D8 02` | encoded | `02:D812` | `07:B241` | Raise the body. |
| `07:B151` | `25 B3` | `07` | `07:B325` | `07:B150` | Update the screen coordinate. |
| `04:82B1` | `BA A1` | `04` | `04:A1BA` | `04:8241` | Player action $66 at word table base $824B plus $66. |
| `04:A1BF` | `C9 A1` | `04` | `04:A1C9` | `04:A1BC` | Initialize centering. |
| `04:A1C1` | `51 A1` | `04` | `04:A151` | `04:A1BC` | Wait for floor. |
| `04:A1C3` | `E9 A1` | `04` | `04:A1E9` | `04:A1BC` | Choose velocity. |
| `04:A1C5` | `11 A2` | `04` | `04:A211` | `04:A1BC` | Check arrival and move. |
| `04:A1C7` | `43 A2` | `04` | `04:A243` | `04:A1BC` | Stay at arrival. |
| `07:B086` | `9E B0` | `07` | `07:B09E` | `07:B083` | Phase $00. Arena threshold. |
| `07:B088` | `CC B0` | `07` | `07:B0CC` | `07:B083` | Phase $02. Scroll threshold. |
| `07:B08A` | `E4 B0` | `07` | `07:B0E4` | `07:B083` | Phase $04. Entrance request. |
| `07:B08C` | `00 B1` | `07` | `07:B100` | `07:B083` | Phase $06. Save protection bits. |
| `07:B08E` | `27 B1` | `07` | `07:B127` | `07:B083` | Phase $08. Lower screen. |
| `07:B090` | `57 B1` | `07` | `07:B157` | `07:B083` | Phase $0A. Lower body. |
| `07:B092` | `7D B1` | `07` | `07:B17D` | `07:B083` | Phase $0C. Deployment. |
| `07:B094` | `D1 B1` | `07` | `07:B1D1` | `07:B083` | Phase $0E. Exit readiness. |
| `07:B096` | `2F B2` | `07` | `07:B22F` | `07:B083` | Phase $10. Raise body. |
| `07:B098` | `57 B2` | `07` | `07:B257` | `07:B083` | Phase $12. Raise screen. |
| `07:B09A` | `85 B2` | `07` | `07:B285` | `07:B083` | Phase $14. Exit transition. |
| `07:B09C` | `93 B2` | `07` | `07:B293` | `07:B083` | Phase $16. Unlock delay. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:DCC0

Find active enemy records and set the direct page.

```asm
; Source    M   X   Instruction       Interpretation
00:DCC0   8   8   REP #$20          ; Widen A before loading the initial slot base. Index width is normalized by SEP before dispatch.
00:DCC2  16   8   LDA #$0D18
00:DCC5  16   8   TCD               ; Each record is the direct page for its own controller.
00:DCC6  16   8   SEP #$30          ; Select byte accumulator and indexes.
00:DCC8   8   8   LDA $00
00:DCCA   8   8   BEQ $00:DCCF      ; Ignore an empty active byte.
00:DCCC   8   8   JSR $DD10         ; Save the old integer coordinates and select the enemy handler.
00:DCCF   8   8   LDA $1F27
00:DCD2   8   8   BNE $00:DCFD      ; A nonzero $1F27 diverts to the alternate loop tail.
00:DCD4   8   8   REP #$21
00:DCD6  16   8   TDC
00:DCD7  16   8   ADC #$0040        ; Step by $40 bytes.
00:DCDA  16   8   CMP #$10D8
00:DCDD  16   8   BCC $00:DCC5      ; Continue up to the exclusive $10D8 bound, fifteen candidate records.
00:DCDF  16   8   SEP #$30
00:DCE1   8   8   RTS
```

### 00:DD10

Resolve enemy ID $0F to the Carry Arm veneer.

```asm
; Source    M   X   Instruction       Interpretation
00:DD10   8   8   REP #$20
00:DD12  16   8   LDA $05
00:DD14  16   8   STA $22           ; Copy integer X to +$22 and Y to +$24.
00:DD16  16   8   LDA $08
00:DD18  16   8   STA $24
00:DD1A  16   8   SEP #$20          ; Restore byte A. The alternate pass can also enter here.
00:DD1C   8   8   LDA #$80
00:DD1E   8   8   TRB $0E           ; Clear bit 7 of +$0E.
00:DD20   8   8   LDA $0A
00:DD22   8   8   ASL A             ; Double the ID to select a two-byte directory entry.
00:DD23   8   8   TAX
00:DD24   8   8   JMP ($FA2F,X)     ; Read bank-$00 word $FB52 at $FA2F + $1E for ID $0F.
```

### 00:FB52

Bridge the enemy directory to the long controller.

```asm
; Source    M   X   Instruction       Interpretation
00:FB52   8   8   JSL $07B030       ; Call the bank-$07 root and resume at the short return.
00:FB56   8   8   RTS               ; Return to the enemy loop.
```

### 07:B030

Dispatch the arena lifetime.

```asm
; Source    M   X   Instruction       Interpretation
07:B030   8   8   LDX $01           ; Load the unscaled mode byte.
07:B032   8   8   JMP ($B035,X)     ; The three words select initialization, the active phase table and delayed removal.
```

### 07:B03B

Reject a disabled encounter.

```asm
; Source    M   X   Instruction       Interpretation
07:B03B   8   8   LDA $1FC6
07:B03E   8   8   BIT #$40
07:B040   8   8   BEQ $07:B046      ; Only a clear $1FC6 bit 6 continues to setup.
07:B042   8   8   JML $02D928       ; Tail-call the shared local record clear without preparing the arena.
```

### 07:B046

Initialize the arena and attempt the separate link allocation.

```asm
; Source    M   X   Instruction       Interpretation
07:B046   8   8   JSL $02E15C       ; The common initializer writes mode $02, restores byte widths and clears the velocity words.
07:B04A   8   8   LDA #$0C
07:B04C   8   8   STA $12           ; Seed +$12 with $0C.
07:B04E   8   8   INC $30
07:B050   8   8   STZ $02           ; Clear both local phase bytes.
07:B052   8   8   STZ $03
07:B054   8   8   STZ $1F54         ; Clear the full global occupancy byte.
07:B057   8   8   REP #$20
07:B059  16   8   LDA $1E60
07:B05C  16   8   CLC
07:B05D  16   8   ADC #$0060        ; Add 96 to camera top as a 16-bit word.
07:B060  16   8   STA $34           ; Seed the moving screen coordinate.
07:B062  16   8   LDA #$BD79
07:B065  16   8   STA $20           ; Install descriptor offset $BD79.
07:B067  16   8   LDA #$0960
07:B06A  16   8   STA $38           ; Give deployment $0960 or 2400 updates.
07:B06C  16   8   LDA #$FF80
07:B06F  16   8   STA $1C           ; Store body speed -128 in native Q8. The position adder subtracts this speed.
07:B071  16   8   SEP #$20
07:B073   8   8   JSR $B3AD         ; Allocate the separately moving link. No success branch follows this call.
07:B076   8   8   LDA #$80
07:B078   8   8   STA $37           ; Set +$37 to $80 until retraction.
07:B07A   8   8   LDA #$00
07:B07C   8   8   JSL $04B967       ; Request the initial pose.
07:B080   8   8   RTL
```

### 07:B081

Select one of twelve active phases.

```asm
; Source    M   X   Instruction       Interpretation
07:B081   8   8   LDX $02           ; Use +$02 as an even offset from $00 to $16 on this path.
07:B083   8   8   JMP ($B086,X)     ; Select a bank-$07 word. Transition pairs increment by two and return without an implicit second dispatch.
```

### 07:B09E

Constrain the arena and request centering when the camera arrives.

```asm
; Source    M   X   Instruction       Interpretation
07:B09E   8   8   REP #$20
07:B0A0  16   8   LDA $1E5D
07:B0A3  16   8   CMP #$1380
07:B0A6  16   8   BCC $07:B0C9      ; Wait for integer camera left at least $1380.
07:B0A8  16   8   LDA #$1400
07:B0AB  16   8   STA $1E6E         ; Set both horizontal camera bounds to $1400.
07:B0AE  16   8   STA $1E70
07:B0B1  16   8   LDA $1E78
07:B0B4  16   8   STA $3E           ; Save the previous vertical bound.
07:B0B6  16   8   LDA #$0500
07:B0B9  16   8   STA $1E78         ; Set its arena replacement to $0500.
07:B0BC  16   8   LDA #$1430
07:B0BF  16   8   JSL $04D24B       ; Pass the 16-bit goal $1430 to the player or ride service.
07:B0C3  16   8   SEP #$20
07:B0C5   8   8   INC $02           ; Advance to the final scroll check.
07:B0C7   8   8   INC $02
07:B0C9   8   8   SEP #$20
07:B0CB   8   8   RTL
```

### 07:B0CC

Wait until the camera reaches the fixed left edge.

```asm
; Source    M   X   Instruction       Interpretation
07:B0CC   8   8   REP #$20
07:B0CE  16   8   LDA $1E5D
07:B0D1  16   8   CMP #$1400
07:B0D4  16   8   BCC $07:B14E      ; Below $1400 branch to the common screen update without progressing.
07:B0D6  16   8   SEP #$20
07:B0D8   8   8   INC $02           ; Select phase $04.
07:B0DA   8   8   INC $02
07:B0DC   8   8   JSR $B2EE         ; Prepare screen-control records and update the position.
07:B0DF   8   8   LDA #$78
07:B0E1   8   8   STA $36           ; Start the request counter at $78, well before it is first incremented.
07:B0E3   8   8   RTL
```

### 07:B0E4

Request the entrance transition.

```asm
; Source    M   X   Instruction       Interpretation
07:B0E4   8   8   LDA $0040
07:B0E7   8   8   BNE $07:B0FF      ; A busy $0040 postpones the change.
07:B0E9   8   8   PHD
07:B0EA   8   8   PEA $0000
07:B0ED   8   8   PLD               ; Temporarily set D to zero.
07:B0EE   8   8   LDA #$6C
07:B0F0   8   8   STA $00F2
07:B0F3   8   8   STA $1F61         ; Write the entrance selector to the retained stage byte.
07:B0F6   8   8   JSL $00B4FF       ; Call the transfer service. Only the control transfer is reviewed here.
07:B0FA   8   8   PLD               ; Restore the enemy direct page.
07:B0FB   8   8   INC $02           ; Advance to the second busy check.
07:B0FD   8   8   INC $02
07:B0FF   8   8   RTL
```

### 07:B100

Save player flags and optional ride bits.

```asm
; Source    M   X   Instruction       Interpretation
07:B100   8   8   LDA $0040
07:B103   8   8   BNE $07:B126      ; Wait again for a clear transition flag.
07:B105   8   8   SEP #$20
07:B107   8   8   INC $02
07:B109   8   8   INC $02
07:B10B   8   8   LDA $0A7A
07:B10E   8   8   STA $3C           ; Save the entire player byte at $0A7A, not only bits $30.
07:B110   8   8   LDA #$30
07:B112   8   8   TSB $0A7A         ; Set both bits on the player.
07:B115   8   8   LDA $0CC8
07:B118   8   8   BEQ $07:B126      ; No ride skips the second save.
07:B11A   8   8   LDA $0CFB
07:B11D   8   8   AND #$30
07:B11F   8   8   STA $3D           ; Save only mask $30 of $0CFB.
07:B121   8   8   LDA #$30
07:B123   8   8   TSB $0CFB         ; Set those bits on the ride.
07:B126   8   8   RTL
```

### 07:B127

Lower the screen, switching on the low-byte boundary.

```asm
; Source    M   X   Instruction       Interpretation
07:B127   8   8   REP #$20
07:B129  16   8   DEC $34           ; Decrement the 16-bit coordinate.
07:B12B  16   8   SEP #$20
07:B12D   8   8   LDA $34           ; The test reads only its low byte.
07:B12F   8   8   BNE $07:B14E      ; Keep updating the screen until that byte is zero.
07:B131   8   8   INC $02
07:B133   8   8   INC $02
07:B135   8   8   LDA #$08
07:B137   8   8   STA $12           ; Set the body byte +$12 to eight.
07:B139   8   8   REP #$10
07:B13B   8  16   LDX $3A           ; Load the wide companion pointer from +$3A.
07:B13D   8  16   LDA #$06
07:B13F   8  16   STA $0012,X       ; Set companion byte +$12 to six.
07:B142   8  16   REP #$20
07:B144  16  16   LDA #$14C0
07:B147  16  16   STA $05           ; Set integer body X to $14C0.
07:B149  16  16   LDA #$0548
07:B14C  16  16   STA $08           ; Set integer body Y to $0548. These word writes leave both fractional bytes as found.
```

### 07:B14E

Common screen and actor tail.

```asm
; Source    M   X   Instruction       Interpretation
07:B14E  16  16   SEP #$30          ; Normalize both widths even when entered from a wide movement path.
07:B150   8   8   JSR $B325         ; Apply the screen coordinate.
07:B153   8   8   JML $02D636       ; Tail-call the shared actor update. No additional vertical integration appears here.
```

### 07:B157

Lower the link and body, in that order.

```asm
; Source    M   X   Instruction       Interpretation
07:B157   8   8   REP #$30
07:B159  16  16   LDA $08
07:B15B  16  16   CMP #$058E
07:B15E  16  16   BPL $07:B170      ; Use the sign of the 16-bit subtraction Y minus $058E. At the threshold choose deployment before integration.
07:B160  16  16   PHD
07:B161  16  16   LDA $3A           ; Fetch the link address while D still points at the body.
07:B163  16  16   TCD               ; Change D to the link slot.
07:B164  16  16   JSL $02D812       ; Subtract its signed Q8 vertical speed from position.
07:B168  16  16   PLD               ; Restore the body direct page.
07:B169  16  16   JSL $02D812       ; Integrate body speed separately.
07:B16D  16  16   JMP $B14E         ; Finish through the screen path.
```

### 07:B170

Enter deployment.

```asm
; Source    M   X   Instruction       Interpretation
07:B170  16  16   SEP #$30
07:B172   8   8   INC $02           ; Advance phase to $0C.
07:B174   8   8   INC $02
07:B176   8   8   JSL $04D169       ; Release the scripted command. The first timer decrement occurs on the next deployment pass.
07:B17A   8   8   JMP $B14E         ; Join shared processing.
```

### 07:B17D

Distinguish expiration from the last decrement.

```asm
; Source    M   X   Instruction       Interpretation
07:B17D   8   8   REP #$20
07:B17F  16   8   LDA $38
07:B181  16   8   BEQ $07:B187      ; Zero at entry goes to the exit gates.
07:B183  16   8   DEC $38           ; A value of one still permits this update to evaluate a spawn request.
07:B185  16   8   BRA $07:B196      ; Keep the request path separate from expiration.
```

### 07:B187

Wait for projectile and occupancy gates after expiration.

```asm
; Source    M   X   Instruction       Interpretation
07:B187  16   8   SEP #$20
07:B189   8   8   JSR $B417         ; Scan all eight projectile records for active type $0A.
07:B18C   8   8   BCS $07:B193      ; Set carry postpones departure.
07:B18E   8   8   LDA $1F54         ; Read the entire occupancy byte here. The spawn path masks it to three bits.
07:B191   8   8   BEQ $07:B1BF      ; Enter the exit command only if every bit is clear.
07:B193   8   8   JMP $B14E         ; Remain deployed without advancing the request counter.
```

### 07:B196

Request a child only when the counter starts at zero.

```asm
; Source    M   X   Instruction       Interpretation
07:B196  16   8   SEP #$20
07:B198   8   8   LDA $36
07:B19A   8   8   BNE $07:B1BB      ; A nonzero counter takes the shared increment directly.
07:B19C   8   8   LDA $1F54
07:B19F   8   8   AND #$07          ; Mask to the two bays and capsule bit.
07:B1A1   8   8   CMP #$07
07:B1A3   8   8   BEQ $07:B1AE      ; All three set takes the short retry route.
07:B1A5   8   8   CMP #$03
07:B1A7   8   8   BNE $07:B1B4      ; Only $03 requests a capsule.
07:B1A9   8   8   JSR $B3EE         ; Create the ceiling capsule if an enemy slot is available.
07:B1AC   8   8   BRA $07:B1BB      ; Increment even after allocation failure.
```

### 07:B1AE

Schedule the shortened retry.

```asm
; Source    M   X   Instruction       Interpretation
07:B1AE   8   8   LDA #$C4
07:B1B0   8   8   STA $36           ; Load $C4. The common increment immediately makes this $C5.
07:B1B2   8   8   BRA $07:B1BB      ; The next zero-at-entry check is sixty deployment passes later.
```

### 07:B1B4

Request a transport when the capsule and at least one bay are absent.

```asm
; Source    M   X   Instruction       Interpretation
07:B1B4   8   8   BIT #$04
07:B1B6   8   8   BNE $07:B1AE      ; An occupied capsule bit also takes the short retry when either bay is free.
07:B1B8   8   8   JSR $B399         ; Ask the ordinary enemy pool for event $0A. No bay flag is set by this call.
```

### 07:B1BB

Advance the wrapping byte counter.

```asm
; Source    M   X   Instruction       Interpretation
07:B1BB   8   8   INC $36           ; Starting at $78, the first zero-at-entry test succeeds on deployment pass 137. An ordinary attempt then recurs after 256 passes.
07:B1BD   8   8   BRA $07:B14E      ; Continue through the common tail.
```

### 07:B1BF

Latch the exit wait once.

```asm
; Source    M   X   Instruction       Interpretation
07:B1BF   8   8   INC $02           ; Advance to phase $0E and fall through to the command. Retries at $B1C3 skip these increments.
07:B1C1   8   8   INC $02
```

### 07:B1C3

Issue or reissue the exit target.

```asm
; Source    M   X   Instruction       Interpretation
07:B1C3   8   8   REP #$20
07:B1C5  16   8   LDA #$1430        ; Always use the same integer X goal as the entrance.
07:B1C8  16   8   JSL $04D24B       ; Submit the player command, or request the ride command.
07:B1CC  16   8   SEP #$20
07:B1CE   8   8   JMP $B14E         ; Return through the common tail without waiting inline.
```

### 07:B1D1

Read ride readiness before considering the player action.

```asm
; Source    M   X   Instruction       Interpretation
07:B1D1   8   8   LDA $0CC8
07:B1D4   8   8   BEQ $07:B1E4      ; No active ride selects the player check.
07:B1D6   8   8   BIT $0CD3
07:B1D9   8   8   BVC $07:B1E4      ; A ride also needs $0CD3 bit 6 to use its own gate.
07:B1DB   8   8   LDA $0CCA
07:B1DE   8   8   CMP #$28
07:B1E0   8   8   BEQ $07:B1F4      ; Ride state $28 allows retraction.
07:B1E2   8   8   BRA $07:B22A      ; Other ride states wait without another target request.
```

### 07:B1E4

Require player action $66 and substate $08.

```asm
; Source    M   X   Instruction       Interpretation
07:B1E4   8   8   LDA $09DA
07:B1E7   8   8   CMP #$66
07:B1E9   8   8   BNE $07:B1C3      ; A different action reissues the command instead of advancing.
07:B1EB   8   8   LDA $09DB
07:B1EE   8   8   CMP #$08
07:B1F0   8   8   BEQ $07:B1F4      ; Only substate eight of action $66 allows retraction.
07:B1F2   8   8   BRA $07:B22A      ; Keep waiting while the expected action is in progress.
```

### 07:B1F4

Reverse both velocities and restore different player and ride flag scopes.

```asm
; Source    M   X   Instruction       Interpretation
07:B1F4   8   8   REP #$20
07:B1F6  16   8   LDA $1C
07:B1F8  16   8   EOR #$FFFF
07:B1FB  16   8   INC A
07:B1FC  16   8   STA $1C           ; Store the two's complement of the body velocity.
07:B1FE  16   8   REP #$10
07:B200  16  16   LDX $3A           ; Look up the companion slot again.
07:B202  16  16   LDA $001C,X
07:B205  16  16   EOR #$FFFF
07:B208  16  16   INC A
07:B209  16  16   STA $001C,X       ; Store its independently negated speed.
07:B20C  16  16   SEP #$30
07:B20E   8   8   STZ $37           ; Clear +$37 and +$2C.
07:B210   8   8   STZ $2C
07:B212   8   8   LDA $3C
07:B214   8   8   STA $0A7A         ; Restore the full saved player byte.
07:B217   8   8   LDA $0CC8
07:B21A   8   8   BEQ $07:B226      ; Test ride presence at restore time.
07:B21C   8   8   LDA #$30
07:B21E   8   8   TRB $0CFB         ; Clear just bits $30 in the current ride byte.
07:B221   8   8   LDA $3D
07:B223   8   8   TSB $0CFB         ; Merge the saved bits while keeping all other live ride flags.
07:B226   8   8   INC $02           ; Advance to raising, phase $10.
07:B228   8   8   INC $02
07:B22A   8   8   SEP #$20          ; The two wait branches also join here, with no reversal on those paths.
07:B22C   8   8   JMP $B14E
```

### 07:B22F

Raise until integer body Y falls below $0530.

```asm
; Source    M   X   Instruction       Interpretation
07:B22F   8   8   REP #$30
07:B231  16  16   LDA $08
07:B233  16  16   CMP #$0530
07:B236  16  16   BMI $07:B248      ; BMI tests the signed subtraction result before movement. At equality the movement still executes.
07:B238  16  16   PHD
07:B239  16  16   LDA $3A
07:B23B  16  16   TCD               ; Use the companion as D for the first integration.
07:B23C  16  16   JSL $02D812       ; Subtract its now-positive velocity.
07:B240  16  16   PLD
07:B241  16  16   JSL $02D812       ; The body moves only after its direct page is restored.
07:B245  16  16   JMP $B14E         ; Continue to the shared tail.
```

### 07:B248

Drop the body link before raising the screen.

```asm
; Source    M   X   Instruction       Interpretation
07:B248  16  16   STZ $3A           ; Clear the full pointer, not the companion record itself.
07:B24A  16  16   SEP #$30
07:B24C   8   8   INC $02           ; Advance to phase $12.
07:B24E   8   8   INC $02
07:B250   8   8   LDA #$0C
07:B252   8   8   STA $12           ; Restore the body byte +$12 to $0C.
07:B254   8   8   JMP $B14E
```

### 07:B257

Raise the screen until the low byte is $60.

```asm
; Source    M   X   Instruction       Interpretation
07:B257   8   8   REP #$20
07:B259  16   8   INC $34           ; Increment the full word.
07:B25B  16   8   SEP #$20
07:B25D   8   8   LDA $34
07:B25F   8   8   CMP #$60
07:B261   8   8   BEQ $07:B266      ; Only compare the low byte with $60.
07:B263   8   8   JMP $B14E         ; While unequal, continue to the screen service.
```

### 07:B266

Issue the exit transfer and fall into its busy check.

```asm
; Source    M   X   Instruction       Interpretation
07:B266   8   8   INC $02           ; Advance to $14.
07:B268   8   8   INC $02
07:B26A   8   8   PHD
07:B26B   8   8   PEA $0000
07:B26E   8   8   PLD               ; The service uses temporary D zero.
07:B26F   8   8   LDA #$60
07:B271   8   8   STA $00F2
07:B274   8   8   JSL $00B4FF       ; Request the exit transition.
07:B278   8   8   PLD               ; Return D to the arena.
07:B279   8   8   LDA $1E60
07:B27C   8   8   STA $0973         ; Copy the camera top into $0973 and $0974 byte by byte. The next check executes on this pass.
07:B27F   8   8   LDA $1E61
07:B282   8   8   STA $0974
```

### 07:B285

Start the release delay once the exit transition is free.

```asm
; Source    M   X   Instruction       Interpretation
07:B285   8   8   LDA $0040
07:B288   8   8   BNE $07:B292      ; Wait while busy.
07:B28A   8   8   INC $02           ; Enter phase $16.
07:B28C   8   8   INC $02
07:B28E   8   8   LDA #$3C
07:B290   8   8   STA $36           ; Seed the byte at +$36 with sixty.
07:B292   8   8   RTL
```

### 07:B293

Wait sixty decrement passes.

```asm
; Source    M   X   Instruction       Interpretation
07:B293   8   8   LDA $36
07:B295   8   8   BEQ $07:B29A      ; Only a zero already present at entry advances.
07:B297   8   8   DEC $36           ; The decrement from one to zero still returns for this pass.
07:B299   8   8   RTL
```

### 07:B29A

Remove the arena bounds and start the final timer.

```asm
; Source    M   X   Instruction       Interpretation
07:B29A   8   8   LDA $0040
07:B29D   8   8   BNE $07:B2CA      ; A busy transition extends the wait even after the counter expires.
07:B29F   8   8   LDA #$04
07:B2A1   8   8   STA $01           ; Set outer mode $04.
07:B2A3   8   8   STZ $08D1         ; Disable both temporary screen controls.
07:B2A6   8   8   STZ $08D8
07:B2A9   8   8   LDA #$00
07:B2AB   8   8   STA $00C5
07:B2AE   8   8   LDA #$00          ; Clear the retained arena screen flag and its register mirror.
07:B2B0   8   8   STA $1FA9
07:B2B3   8   8   STA $212E
07:B2B6   8   8   REP #$20
07:B2B8  16   8   LDA #$0C00
07:B2BB  16   8   STA $1E6E         ; Set camera left minimum $0C00.
07:B2BE  16   8   LDA #$1600
07:B2C1  16   8   STA $1E70         ; Set camera left maximum $1600. These are constants.
07:B2C4  16   8   SEP #$20
07:B2C6   8   8   LDA #$78
07:B2C8   8   8   STA $36           ; Reload +$36 with 120.
07:B2CA   8   8   RTL
```

### 07:B2CB

Count down in outer mode four.

```asm
; Source    M   X   Instruction       Interpretation
07:B2CB   8   8   DEC $36           ; Unlike phase $16, this path decrements before testing for zero.
07:B2CD   8   8   BEQ $07:B2D0      ; The 120th decrement runs final restoration immediately.
07:B2CF   8   8   RTL
```

### 07:B2D0

Restore the vertical camera bound and retire.

```asm
; Source    M   X   Instruction       Interpretation
07:B2D0   8   8   REP #$20
07:B2D2  16   8   LDA $3E
07:B2D4  16   8   STA $1E78         ; Restore the word saved during arena lock.
07:B2D7  16   8   SEP #$20
07:B2D9   8   8   JSL $04D169       ; Release the scripted command again.
07:B2DD   8   8   LDA #$51
07:B2DF   8   8   STA $2107         ; Restore the two fixed screen register values.
07:B2E2   8   8   LDA #$59
07:B2E4   8   8   STA $2108
07:B2E7   8   8   STZ $1F61         ; Clear the retained entrance selector.
07:B2EA   8   8   JML $02D928       ; The shared clear removes local words +$00, +$02 and +$0E.
```

### 07:B325

Update the screen coordinate without advancing either movement timer.

```asm
; Source    M   X   Instruction       Interpretation
07:B325   8   8   REP #$20          ; Force a word read of the local screen coordinate.
07:B327  16   8   LDA $34
07:B329  16   8   STA $0973         ; Refresh the current coordinate.
07:B32C  16   8   LDA $1E60
07:B32F  16   8   STA $0976         ; Keep the camera top in its separate word.
07:B332  16   8   STZ $0002
07:B335  16   8   LDA #$00FF
07:B338  16   8   STA $0004
07:B33B  16   8   LDA $34
07:B33D  16   8   AND #$00FF        ; Isolate the low eight bits for the subtraction.
07:B340  16   8   STA $0006
07:B343  16   8   LDA #$0060
07:B346  16   8   SEC
07:B347  16   8   SBC $0006         ; Compute $0060 minus the masked coordinate.
07:B34A  16   8   STA $0006
07:B34D  16   8   LDA #$006E
07:B350  16   8   STA $0008
07:B353  16   8   PHD
07:B354  16   8   PEA $0002
07:B357  16   8   PLD               ; Temporarily use the control block at $0002 as direct page.
07:B358  16   8   JSL $03B97C       ; Invoke the shared screen service. Transfer contents are outside this review.
07:B35C  16   8   PLD               ; Restore D to the arena slot.
07:B35D  16   8   SEP #$20          ; Restore byte A before returning.
07:B35F   8   8   RTS
```

### 07:B399

Request an ordinary enemy slot for the transport.

```asm
; Source    M   X   Instruction       Interpretation
07:B399   8   8   JSL $02D8A7       ; $02:D8A7 scans $0D18 through $1098 at stride $40. The helper returns byte A, wide indexes and Z set on a free header word.
```

### 07:B39D

Initialize the transport only on successful allocation.

```asm
; Source    M   X   Instruction       Interpretation
07:B39D   8  16   BNE $07:B3AA      ; A full pool bypasses all writes.
07:B39F   8  16   INC $0000,X       ; Increment the free header byte.
07:B3A2   8  16   LDA #$0A
07:B3A4   8  16   STA $000A,X       ; Set enemy type $0A.
07:B3A7   8  16   STZ $000B,X       ; Set the transport subtype to zero. This is separate from projectile type $0A.
07:B3AA   8  16   SEP #$30          ; Normalize both widths.
07:B3AC   8   8   RTS
```

### 07:B3AD

Search the smaller effect records for the link.

```asm
; Source    M   X   Instruction       Interpretation
07:B3AD   8   8   JSL $02D859       ; $02:D859 returns a wide index with Z set on the first vacant word among forty slots starting at $1818 with $20 stride.
```

### 07:B3B1

Construct the reciprocal link during initialization.

```asm
; Source    M   X   Instruction       Interpretation
07:B3B1   8  16   BNE $07:B3EB      ; Failure skips both pointer stores. This path does not install a replacement slot.
07:B3B3   8  16   INC $0000,X       ; Set the first byte of the chosen empty record.
07:B3B6   8  16   LDA #$10
07:B3B8   8  16   STA $000A,X       ; Use effect type $10.
07:B3BB   8  16   LDA #$1E
07:B3BD   8  16   STA $0002,X       ; Use $1E for both +$02 and +$03.
07:B3C0   8  16   STA $0003,X
07:B3C3   8  16   LDA #$20
07:B3C5   8  16   STA $000B,X       ; Use subtype $20.
07:B3C8   8  16   LDA $11
07:B3CA   8  16   STA $0011,X       ; Copy the body flags.
07:B3CD   8  16   REP #$20
07:B3CF  16  16   LDA #$14C0
07:B3D2  16  16   STA $0005,X       ; Write link integer X.
07:B3D5  16  16   LDA #$0560
07:B3D8  16  16   STA $0008,X       ; Write link integer Y = $0560.
07:B3DB  16  16   TDC
07:B3DC  16  16   CLC
07:B3DD  16  16   ADC #$003A        ; Compute body direct page plus $003A.
07:B3E0  16  16   STA $000C,X       ; The backlink points to the word containing the effect base, not the body base itself.
07:B3E3  16  16   LDA #$FFB0
07:B3E6  16  16   STA $001C,X       ; Write signed Q8 vertical speed -80.
07:B3E9  16  16   STX $3A           ; Store the effect base in the body link.
07:B3EB  16  16   SEP #$30          ; Both return paths restore byte registers.
07:B3ED   8   8   RTS
```

### 07:B3EE

Search the same enemy pool for the capsule.

```asm
; Source    M   X   Instruction       Interpretation
07:B3EE   8   8   JSL $02D8A7       ; As with the transport request, X returns wide and Z signals success.
```

### 07:B3F2

Mark the capsule only after successful allocation.

```asm
; Source    M   X   Instruction       Interpretation
07:B3F2   8  16   BNE $07:B414      ; Pool exhaustion leaves occupancy unchanged.
07:B3F4   8  16   LDA #$04
07:B3F6   8  16   TSB $1F54         ; Set bit two of the shared occupancy byte.
07:B3F9   8  16   INC $0000,X       ; Mark the new record active.
07:B3FC   8  16   LDA #$16
07:B3FE   8  16   STA $000A,X       ; Write enemy ID $16.
07:B401   8  16   LDA #$03
07:B403   8  16   STA $000B,X       ; Write subtype three.
07:B406   8  16   REP #$20
07:B408  16  16   LDA #$1484
07:B40B  16  16   STA $0005,X       ; Set integer X to $1484.
07:B40E  16  16   LDA #$0562
07:B411  16  16   STA $0008,X       ; Set integer Y to $0562.
07:B414  16  16   SEP #$30          ; Return to byte registers, including on failure.
07:B416   8   8   RTS
```

### 07:B417

Search projectile records for an active type $0A.

```asm
; Source    M   X   Instruction       Interpretation
07:B417   8   8   REP #$30
07:B419  16  16   LDY #$1318        ; Start at projectile base $1318.
07:B41C  16  16   SEP #$20          ; Only the ID and active byte are tested. Y stays 16 bits.
07:B41E   8  16   LDA $000A,Y
07:B421   8  16   CMP #$0A
07:B423   8  16   BNE $07:B42A      ; Ignore nonmatching IDs.
07:B425   8  16   LDA $0000,Y
07:B428   8  16   BNE $07:B43D      ; Any nonzero active byte on a match blocks exit. No phase or owner test follows.
07:B42A   8  16   REP #$20
07:B42C  16  16   TYA
07:B42D  16  16   CLC
07:B42E  16  16   ADC #$0040        ; Step by $40 bytes.
07:B431  16  16   CMP #$1518
07:B434  16  16   BCS $07:B439      ; Stop before $1518, after at most eight records.
07:B436  16  16   TAY
07:B437  16  16   BRA $07:B41C      ; Re-enter the byte test with the next base.
```

### 07:B439

No active matching projectile.

```asm
; Source    M   X   Instruction       Interpretation
07:B439  16  16   SEP #$30
07:B43B   8   8   CLC               ; Return carry clear and both register widths at eight bits.
07:B43C   8   8   RTS
```

### 07:B43D

An active matching projectile remains.

```asm
; Source    M   X   Instruction       Interpretation
07:B43D   8  16   SEP #$31          ; SEP #$31 sets carry and restores byte widths at once.
07:B43F   8   8   RTS
```

### 04:D24B

Queue the player target unless commands are blocked or redirected to a ride.

```asm
; Source    M   X   Instruction       Interpretation
04:D24B  16   8   PHP
04:D24C  16   8   REP #$20
04:D24E  16   8   STA $0000         ; Keep the incoming integer goal as a word in scratch.
04:D251  16   8   SEP #$30          ; Select byte registers for the player flag tests.
04:D253   8   8   LDA $0A7D
04:D256   8   8   BIT #$10
04:D258   8   8   BNE $04:D287      ; If $0A7D bit 4 is set, restore status and return without queueing a command.
04:D25A   8   8   BIT $0CD3
04:D25D   8   8   BVS $04:D289      ; Ride bit 6 redirects the target to its own controller.
04:D25F   8   8   LDA #$E6
04:D261   8   8   STA $0A7B         ; Write $E6, a pending player action $66 at player +$A3.
04:D264   8   8   LDA #$80
04:D266   8   8   TRB $0A7D         ; Clear the pending explicit substate override.
04:D269   8   8   STA $0A46         ; Write $80 to player +$6E.
04:D26C   8   8   STZ $0A60
04:D26F   8   8   INC $1F1D         ; Increment the global command byte.
04:D272   8   8   STZ $0A08
04:D275   8   8   STZ $0A62
04:D278   8   8   LDA $0000
04:D27B   8   8   STA $0A88         ; Copy the low goal byte into player +$B0.
04:D27E   8   8   LDA $0001
04:D281   8   8   STA $0A89         ; Complete the target with the high byte.
04:D284   8   8   INC $1F4F         ; Increment $1F4F only on an accepted command.
04:D287   8   8   PLP               ; Restore the caller flags and widths.
```

### 04:D288

Return to the entrance or exit command site.

```asm
; Source    M   X   Instruction       Interpretation
04:D288  16   8   RTL               ; Both arena calls supplied a 16-bit target and byte indexes.
```

### 04:D289

Queue the target for a ride.

```asm
; Source    M   X   Instruction       Interpretation
04:D289   8   8   INC $0CF8         ; Increment the ride command byte.
04:D28C   8   8   LDA #$26
04:D28E   8   8   STA $0CCA         ; Write ride action $26. The arena later waits for $28.
04:D291   8   8   STZ $0CCB         ; Zero its substate.
04:D294   8   8   LDA $0000
04:D297   8   8   STA $0D04         ; Copy the target into the word at $0D04.
04:D29A   8   8   LDA $0001
04:D29D   8   8   STA $0D05
04:D2A0   8   8   INC $1F4F         ; Account for an accepted ride command.
04:D2A3   8   8   PLP               ; Restore the original status.
```

### 04:D2A4

Return from ride submission.

```asm
; Source    M   X   Instruction       Interpretation
04:D2A4  16   8   RTL               ; Resume the same arena caller.
```

### 04:D169

Release an unmounted player at deployment or removal.

```asm
; Source    M   X   Instruction       Interpretation
04:D169   8   8   PHP
04:D16A   8   8   SEP #$30
04:D16C   8   8   BIT $0CD3
04:D16F   8   8   BVS $04:D188      ; The current ride flag determines which release path runs.
04:D171   8   8   LDA #$00
04:D173   8   8   ORA #$80
04:D175   8   8   STA $0A7B         ; Request action zero using the pending bit.
04:D178   8   8   LDA #$80
04:D17A   8   8   TRB $0A7D         ; Clear the explicit substate override.
04:D17D   8   8   STZ $0A46         ; Clear player +$6E.
04:D180   8   8   DEC $1F4F         ; Decrement $1F4F.
04:D183   8   8   STZ $1F1D         ; Clear the global command byte.
04:D186   8   8   PLP               ; Restore the caller status.
```

### 04:D187

Return after player command release.

```asm
; Source    M   X   Instruction       Interpretation
04:D187   8   8   RTL               ; Restore control to the arena.
```

### 04:D188

Release the mounted actor.

```asm
; Source    M   X   Instruction       Interpretation
04:D188   8   8   LDA #$02
04:D18A   8   8   STA $0CCA         ; Set ride action two.
04:D18D   8   8   STZ $0CCB         ; Clear the ride substate.
04:D190   8   8   STZ $0A46         ; Clear player +$6E.
04:D193   8   8   DEC $1F4F         ; Decrement the command count.
04:D196   8   8   STZ $0CF8         ; Clear the ride and global command bytes.
04:D199   8   8   STZ $1F1D
04:D19C   8   8   PLP               ; Restore the caller status.
```

### 04:D19D

Return after ride release.

```asm
; Source    M   X   Instruction       Interpretation
04:D19D   8   8   RTL               ; Both release paths return via RTL.
```

### 04:823F

Resolve the accepted command through the player dispatch.

```asm
; Source    M   X   Instruction       Interpretation
04:823F   8   8   LDX $02           ; After the player request consumer masks away bit seven, the action byte is $66.
04:8241   8   8   JSR ($824B,X)     ; The indexed word at $04:82B1 selects $04:A1BA.
```

### 04:A1BA

Choose the action $66 centering phase.

```asm
; Source    M   X   Instruction       Interpretation
04:A1BA   8   8   LDX $03           ; Use player +$03 as the raw byte offset.
04:A1BC   8   8   JMP ($A1BF,X)     ; Five words select setup, airborne wait, direction selection, movement and arrival.
```

### 04:A1C9

Initialize scripted motion and defer direction selection.

```asm
; Source    M   X   Instruction       Interpretation
04:A1C9   8   8   LDA #$50
04:A1CB   8   8   STA $6F           ; Write the default pose base.
04:A1CD   8   8   JSR $A63C         ; Prepare the player pose.
04:A1D0   8   8   LDA $5E
04:A1D2   8   8   BIT #$04
04:A1D4   8   8   BNE $04:A1E4      ; Existing floor support bypasses airborne initialization.
04:A1D6   8   8   LDA #$02
04:A1D8   8   8   STA $03           ; Select phase two for airborne waiting.
04:A1DA   8   8   LDA #$57
04:A1DC   8   8   JSR $B8F4         ; Use selector $57.
04:A1DF   8   8   LDX #$AE
04:A1E1   8   8   JMP $AF72         ; Offset $AE at $06:B272 gives zero initial velocities and gravity $40 at $06:B320 through $06:B324.
```

### 04:A1E4

Start the grounded route.

```asm
; Source    M   X   Instruction       Interpretation
04:A1E4   8   8   LDA #$04
04:A1E6   8   8   STA $03           ; Write phase four and return without moving.
04:A1E8   8   8   RTS
```

### 04:A151

Wait for floor in the shared airborne phase.

```asm
; Source    M   X   Instruction       Interpretation
04:A151   8   8   LDA $5E
04:A153   8   8   BIT #$04
04:A155   8   8   BEQ $04:A15C      ; Without floor contact, use the air mover.
04:A157   8   8   LDA #$04
04:A159   8   8   STA $03           ; On landing select phase four, again without moving this pass.
04:A15B   8   8   RTS
```

### 04:A15C

Advance the player in air.

```asm
; Source    M   X   Instruction       Interpretation
04:A15C   8   8   JMP $B86C         ; Tail-call the normal air mover via $04:B86C.
```

### 04:A1E9

Choose a signed approach velocity once.

```asm
; Source    M   X   Instruction       Interpretation
04:A1E9   8   8   LDA #$06
04:A1EB   8   8   STA $03           ; Select phase six.
04:A1ED   8   8   STZ $2F
04:A1EF   8   8   LDA #$5C
04:A1F1   8   8   JSR $B8F4         ; Select the walking pose.
04:A1F4   8   8   REP #$30          ; Widen both A and X for coordinate and speed words.
04:A1F6  16  16   LDX #$0178        ; Start with +376 subpixels per movement call.
04:A1F9  16  16   LDA $05
04:A1FB  16  16   CMP $B0
04:A1FD  16  16   BCC $04:A202      ; Only X strictly below the target keeps positive speed.
04:A1FF  16  16   LDX #$FE88        ; X at or above the target chooses -376, even on equality.
04:A202  16  16   STX $1A           ; Set the stored velocity without integrating it.
04:A204  16  16   SEP #$30
04:A206   8   8   LDA #$00
04:A208   8   8   BIT $1B
04:A20A   8   8   BMI $04:A20E      ; Negative speed keeps facing zero.
04:A20C   8   8   LDA #$40
04:A20E   8   8   STA $69           ; Use bit 6 for positive speed.
04:A210   8   8   RTS
```

### 04:A211

Accept three adjacent integer X values before checking support.

```asm
; Source    M   X   Instruction       Interpretation
04:A211   8   8   REP #$20
04:A213  16   8   LDA $05
04:A215  16   8   SEC
04:A216  16   8   SBC $B0           ; Subtract the player target from integer X as a wrapping word.
04:A218  16   8   BPL $04:A21E      ; Negate a negative difference to obtain the magnitude.
04:A21A  16   8   EOR #$FFFF
04:A21D  16   8   INC A
04:A21E  16   8   CMP #$0002        ; Compare the magnitude with two.
04:A221  16   8   SEP #$20
04:A223   8   8   BCS $04:A233      ; Carry set means at least two pixels away. Only this branch checks the floor.
04:A225   8   8   LDA #$08
04:A227   8   8   STA $03           ; Distances zero or one set phase eight. No target snap or velocity clear is performed here.
04:A229   8   8   LDA #$50
04:A22B   8   8   JSR $B8F4         ; Set the idle pose.
04:A22E   8   8   LDA #$40
04:A230   8   8   STA $69           ; Set facing right on arrival.
04:A232   8   8   RTS
```

### 04:A233

Check for loss of floor only outside the arrival interval.

```asm
; Source    M   X   Instruction       Interpretation
04:A233   8   8   LDA $5E
04:A235   8   8   BIT #$04
04:A237   8   8   BNE $04:A23D      ; A supported player can move horizontally.
04:A239   8   8   STZ $03           ; On lost support, restore the setup phase.
04:A23B   8   8   BRA $04:A240      ; Skip horizontal integration and continue animation.
```

### 04:A23D

Perform the actual horizontal step.

```asm
; Source    M   X   Instruction       Interpretation
04:A23D   8   8   JSR $B862         ; The helper adds the previously selected Q8 speed to horizontal position.
04:A240   8   8   JMP $B8FB         ; Advance animation. The distance check repeats on the next player pass.
```

### 04:A243

Hold the arrived pose.

```asm
; Source    M   X   Instruction       Interpretation
04:A243   8   8   JMP $B90F         ; Phase eight tails to the idle selector service until another command is accepted.
```

## Sources

- `docs/enemies/native/review/X3-CarryArm.md`
- `EnemyExtractor/Data/catalog.json`
- `XSharp.Enemies.X3/Enemies/Functional/CarryArm.cs`
- `XSharp.Enemies.X3/Enemies/Functional/CarryArmArena.cs`
- `XSharp.Enemies.X3/Enemies/Functional/CarryArmPayload.cs`
- `XSharp.Tests/X3CarryArmReviewTests.cs`

## Open questions

- This is static code evidence. The event location comes from the existing Carry Arm review and binding. The level stream and actual controller scheduling were not replayed. The $1FC6 bit 6 campaign writer remains open.
- CarryArmArena.SampleArena sets PlayerReady from a neutral scripted overlay, including crossing, blocked movement and input lock. It does not run the native $66 phase machine. For example, from integer X=$142F, the native grounded route sets positive speed, then accepts the one-pixel gap before a move. DirectPlayer initially requests Right there. The resulting frame divergence has not been measured.
- The ride command and readiness bytes are identified, but the internal ride transition from $26 to $28 has not been established here. The local player and ride status writes are more specific than testing only for a mounted actor.
- The native link allocation can fail without assigning +$3A. Later uses of this word have no local success check. Whether the slot is guaranteed available is unresolved. The managed encounter tracks LinkY and linkSpeed without a separate companion allocation.
- Camera transitions and service calls are traced at the control level. Transfer contents, rendering, subsequent transport and payload behavior, independent slot contention and full gameplay equivalence remain outside this pass. No emulator or managed tests were run.
