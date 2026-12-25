# X3 — Wall Shock placement, patrol reversals and retirement

X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. Type 3 ID $32 reaches $05:BB08 through $80:FA93 and $80:FC01. Nine subtype-zero rows in the 14 local X3 level packages occur in 05.xlevel. Parsing the 151 records at $3C:E06A independently confirmed the nine row indices, IDs, coordinates and flags. Decimal indices and pixel coordinates are 71 at $3C:E276 (2376,2352), 84 at $3C:E2D6 (2584,2224), 88 at $3C:E2F4 (2696,2288), 94 at $3C:E31F (2744,2416), 100 at $3C:E34C (2856,2432), 120 at $3C:E3DC (3016,2320), 142 at $3C:E47C (3256,1232), 146 at $3C:E49A (3304,1136), 147 at $3C:E4A1 (3304,1328). The producer copies whole coordinates only. The reused slot Y fraction can shift the first reversal by one movement. Over all 256 fractions, upward motion first reverses on movement 37 for fractions 0..127 or 38 for 128..255. Downward motion first reverses on movement 37 for 0..159 or 36 for 160..255. These are one-based movement calls after the separate aim update. A reversal requires integer Y below the upper limit or at least the lower limit. A failed player-range test schedules removal before movement, contact or animation. The removal routine rearms the placement when a marker is linked.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Wall Shock direct page | +$00 | 1 | Active marker. A normal stream allocation changes zero to one. The normal pass tests this byte while allocation tests the word spanning +$00 and +$01. | `80:DF75`, `02:D8AC`, `80:DCC8`, `80:DCEA`, `02:D92A` |
| Wall Shock direct page | +$01 | 1 | Even byte offset into three words in bank $05. Zero initializes, two updates and four releases the linked record. | `05:BB08`, `05:BB37`, `05:BB5F`, `02:D92A` |
| Wall Shock direct page | +$02 | 1 | Even active substate offset. Zero aims once, two patrols. | `05:BB39`, `05:BB4F`, `05:BB68` |
| Wall Shock direct page | +$05 | 2 | Integer X word. The event stores only thirteen bits and leaves fractional +$04 untouched. | `80:DF6B`, `80:DF72`, `80:DD12`, `05:BBB2`, `04:D30B` |
| Wall Shock direct page | +$07 | 1 | Y fraction in 1/256 pixel units. The stream writer begins its Y copy at +$08, leaving this byte for the first movement to consume. | `80:DF53`, `02:D815`, `02:D81A` |
| Wall Shock direct page | +$08 | 2 | Integer Y word used for spawn limits, direction and both pre-motion comparisons. | `80:DF53`, `80:DF59`, `05:BB1F`, `05:BB27`, `05:BB8C`, `05:BB96`, `05:BBC9` |
| Wall Shock direct page | +$0A | 1 | Actor ID $32. The actor directory doubles the raw ID. The descriptor instead subtracts one before multiplying by five. | `80:DF5F`, `80:DD20`, `02:E160` |
| Wall Shock direct page | +$0B | 1 | Subtype zero in all nine matched placements. The descriptor masks this byte out of the ID word. | `80:DF65`, `02:E162` |
| Wall Shock direct page | +$0C | 2 | Optional offset into bank $7E. It addresses the first byte of the marker, rather than the seven-byte bank $3C source. | `80:DF7C`, `02:D91B`, `02:D924` |
| Wall Shock direct page | +$0E | 1 | Visibility byte. Bit 7 is cleared before dispatch. The active phase resubmits before motion and contact tests the resulting byte. | `80:DD1E`, `05:BB46`, `04:CB3A`, `02:D92E` |
| Wall Shock direct page | +$12 | 1 | Visibility service index set to four on initialization. | `05:BB1A` |
| Wall Shock direct page | +$1C | 2 | Signed native velocity in 1/256 pixel units. Positive $0120 moves up and negative $FEE0 moves down. | `02:E175`, `05:BB7B`, `05:BB85`, `05:BBA6`, `02:D818` |
| Wall Shock direct page | +$20 | 2 | Near pointer $C536 in the bank $06 collision layout. Player contact uses center (0,-1) and half extents (12,11). The second five-byte half is zero. | `05:BB31`, `04:CB50`, `04:CB66` |
| Wall Shock direct page | +$22 | 4 | Previous integer X and Y captured by the normal pass before ID dispatch. The restricted entry at $80:DD1A bypasses these two writes. | `80:DD14`, `80:DD18` |
| Wall Shock direct page | +$26 | 1 | Contact amount two from descriptor byte two, used by both player and vehicle damage paths. | `02:E17F`, `02:E182`, `04:CB56`, `04:CB6C` |
| Wall Shock direct page | +$27 | 1 | Initial value five, also tested for nonzero before the contact checks. | `02:E187`, `04:CB33` |
| Wall Shock direct page | +$28 | 1 | Descriptor byte $0E copied at initialization. No direct Wall Shock weapon pass is called. | `02:E18C` |
| Wall Shock direct page | +$30 | 2 | Shared initializer clears the word. Wall Shock then writes one into its low byte. The role of this flag is unresolved here. | `02:E15E`, `05:BB3D` |
| Wall Shock direct page | +$36 | 2 | Upper integer Y limit, spawn Y minus 40. Equality does not cause reversal. | `05:BB24`, `05:BB8E` |
| Wall Shock direct page | +$38 | 2 | Lower integer Y limit, spawn Y plus 40. Equality reverses before movement. | `05:BB2C`, `05:BB98` |
| ROM bank $06 | $E383 | 5 | ID $32 descriptor at $E28E plus $F5. Byte order is group, lookup key, contact amount, initial +$27 and initial +$28. | `02:E17F`, `02:E184`, `02:E189`, `02:E18E`, `02:E193` |
| ROM bank $06 | $B42C | 64 | The direction lookup uses eight rows at byte stride eight. The last three columns in each row are not reached by the four-step loop. All 64 bytes match WallShock.OctantCodes. | `04:D379`, `04:D388`, `04:D38F` |
| Bank $7E marker array beginning at $FA02 | +$00 | 5 | One status byte, a little-endian Y word and an offset into bank $3C. The selected slot retains the address of this marker. | `80:DDF6`, `80:DDFC`, `80:DE03`, `80:DF27`, `80:DF4A`, `02:D924` |
| Bank $3C event record | +$00 | 7 | Type byte, Y word, ID, subtype, then packed X. The low 13 X bits set position. Bit 15 indicates the last event in a column. | `80:DDD4`, `80:DDDA`, `80:DE14`, `80:DF36`, `80:DF5F`, `80:DF65`, `80:DF70` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `3C:CE55` | `6A E0` | `3C` | `3C:E06A` | `80:DD8B` | Level five uses offset ten into the bank $3C event directory at $CE4B. |
| `02:D83D` | `A7 D8` | `02` | `02:D8A7` | `02:D834` | Type three selects the program-bank word at $D837 plus six. |
| `80:FA93` | `01 FC` | `80` | `80:FC01` | `80:DD24` | Program bank $80, address $FA2F plus twice actor ID $32. |
| `05:BB0E` | `14 BB` | `05` | `05:BB14` | `05:BB0A` | Primary offset zero initializes the actor. |
| `05:BB10` | `46 BB` | `05` | `05:BB46` | `05:BB0A` | Primary offset two runs the active handler. |
| `05:BB12` | `E1 BB` | `05` | `05:BBE1` | `05:BB0A` | Primary offset four releases the record. |
| `05:BB62` | `66 BB` | `05` | `05:BB66` | `05:BB51` | Active offset zero latches velocity. |
| `05:BB64` | `8A BB` | `05` | `05:BB8A` | `05:BB51` | Active offset two performs the patrol. |
| `80:DF3C` | `32 D8 02` | encoded | `02:D832` | `80:DF3B` | Choose a free slot by event type. |
| `80:DCCD` | `10 DD` | `80` | `80:DD10` | `80:DCCC` | Record integer origins before actor dispatch. |
| `80:DCF1` | `1A DD` | `80` | `80:DD1A` | `80:DCF0` | Restricted dispatcher bypasses the coordinate snapshot. |
| `80:FC02` | `08 BB 05` | encoded | `05:BB08` | `80:FC01` | Long call from the selected actor veneer. |
| `05:BB15` | `5C E1 02` | encoded | `02:E15C` | `05:BB14` | Read the five-byte descriptor. |
| `05:BB42` | `67 B9 04` | encoded | `04:B967` | `05:BB41` | Initialize selector zero. |
| `05:BB47` | `36 D6 02` | encoded | `02:D636` | `05:BB46` | Submit before motion. |
| `05:BB4B` | `AF BB` | `05` | `05:BBAF` | `05:BB4A` | Compare against the integer player origin. |
| `05:BB55` | `31 CB 04` | encoded | `04:CB31` | `05:BB54` | Resolve contact after motion. |
| `05:BB59` | `4A B9 04` | encoded | `04:B94A` | `05:BB58` | Advance animation without resetting on reversal. |
| `05:BB6B` | `08 D3 04` | encoded | `04:D308` | `05:BB6A` | Compute aim from integer origins. |
| `05:BBAB` | `12 D8 02` | encoded | `02:D812` | `05:BBAA` | Subtract velocity from 24-bit Y. |
| `05:BBE2` | `17 D9 02` | encoded | `02:D917` | `05:BBE1` | Clear the placement link and retire. |
| `04:CB51` | `5C CC 04` | encoded | `04:CC5C` | `04:CB50` | Test against the player. |
| `04:CB67` | `5C CC 04` | encoded | `04:CC5C` | `04:CB66` | Test against the vehicle. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DD7E

Locate the stage stream and initialize the WRAM marker directory.

```asm
; Source    M   X   Instruction       Interpretation
80:DD7E  16   8   SEP #$30          ; Normalize to byte registers after setting direct page zero.
80:DD80   8   8   LDA #$3C
80:DD82   8   8   PHA
80:DD83   8   8   PLB               ; Set DBR to $3C.
80:DD84   8   8   LDA $1FAE         ; Load the selected directory number. Directory five contains these placements.
80:DD87   8   8   ASL A             ; Double for a word table.
80:DD88   8   8   TAX
80:DD89   8   8   REP #$20
80:DD8B  16   8   LDA $CE4B,X       ; Row five reads $3C:CE55, selecting $3C:E06A.
80:DD8E  16   8   STA $10           ; Save the stream pointer.
80:DD90  16   8   LDA #$F800
80:DD93  16   8   STA $14           ; The WRAM column directory begins at $F800.
80:DD95  16   8   LDA #$FA02
80:DD98  16   8   STA $18           ; Marker records begin at $FA02.
80:DD9A  16   8   STZ $00
80:DD9C  16   8   DEC $00           ; Start the previous column at $FFFF.
80:DD9E  16   8   REP #$30          ; Widen both register classes for the row parser.
```

### 80:DDCD

Build the five-byte marker from a seven-byte placement.

```asm
; Source    M   X   Instruction       Interpretation
80:DDCD  16  16   LDX $10           ; Preserve the current bank $3C record address in X.
80:DDCF  16  16   LDA ($10)
80:DDD1  16  16   AND #$00FF
80:DDD4  16  16   STA $04           ; Save the first byte. All nine Wall Shock records begin with $03.
80:DDD6  16  16   INC $10
80:DDD8  16  16   LDA ($10)
80:DDDA  16  16   STA $06           ; Save the integer Y word.
80:DDDC  16  16   INC $10
80:DDDE  16  16   INC $10
80:DDE0  16  16   PHB
80:DDE1  16  16   SEP #$20
80:DDE3   8  16   LDA #$7E
80:DDE5   8  16   PHA
80:DDE6   8  16   PLB               ; Switch to WRAM bank $7E.
80:DDE7   8  16   REP #$20
80:DDE9  16  16   LDA ($18)
80:DDEB  16  16   AND #$00FF
80:DDEE  16  16   CMP #$0087
80:DDF1  16  16   BEQ $80:DDF8      ; Preserve an existing marker byte of $87.
80:DDF3  16  16   LDA #$0000
80:DDF6  16  16   STA ($18)         ; Otherwise clear the leading word before writing the coordinates.
80:DDF8  16  16   INC $18
80:DDFA  16  16   LDA $06
80:DDFC  16  16   STA ($18)         ; Write Y at marker offset one.
80:DDFE  16  16   INC $18
80:DE00  16  16   INC $18
80:DE02  16  16   TXA
80:DE03  16  16   STA ($18)         ; Write the ROM record address at marker offset three.
80:DE05  16  16   INC $18
80:DE07  16  16   INC $18           ; The next marker is five bytes later.
80:DE09  16  16   PLB               ; Restore the stream bank.
80:DE0A  16  16   INC $10
80:DE0C  16  16   INC $10
80:DE0E  16  16   INC $10
80:DE10  16  16   LDA ($10)         ; Read at the packed high X byte.
80:DE12  16  16   INC $10
80:DE14  16  16   AND #$0080
80:DE17  16  16   BEQ $80:DDCD      ; Bit 7 clear continues the current column with another seven-byte record.
80:DE19  16  16   BRA $80:DDA0      ; Otherwise read another column identifier.
```

### 80:DF1E

Use an admitted marker to select the type-three allocator.

```asm
; Source    M   X   Instruction       Interpretation
80:DF1E  16  16   LDA ($14)
80:DF20  16  16   AND #$00FF
80:DF23  16  16   BNE $80:DF82      ; Already marked records bypass this allocation.
80:DF25  16  16   INY
80:DF26  16  16   INY
80:DF27  16  16   LDA ($14),Y       ; Y has advanced from one to three. Read the bank-relative event pointer.
80:DF29  16  16   STA $18           ; Save the stream address.
80:DF2B  16  16   PHB
80:DF2C  16  16   SEP #$20
80:DF2E   8  16   LDA #$3C
80:DF30   8  16   PHA
80:DF31   8  16   PLB               ; Select bank $3C for the source event.
80:DF32   8  16   REP #$20
80:DF34  16  16   LDA ($18)
80:DF36  16  16   AND #$000F        ; Mask the low nibble. The nine records have value three.
80:DF39  16  16   ASL A             ; Double the type to obtain offset six.
80:DF3A  16  16   TAX
80:DF3B  16  16   JSL $02D832       ; Dispatch the pool search with M16/X16.
```

### 02:D832

Select the actor pool.

```asm
; Source    M   X   Instruction       Interpretation
02:D832  16  16   REP #$30          ; Force both widths to 16 bits.
02:D834  16  16   JMP ($D837,X)     ; Type three reads the fourth word at $02:D83D. No bounds check appears in this dispatch.
```

### 02:D8A7

Find a free actor record in ascending address order.

```asm
; Source    M   X   Instruction       Interpretation
02:D8A7  16  16   REP #$30
02:D8A9  16  16   LDX #$0D18        ; Start at $0D18.
02:D8AC  16  16   LDA $0000,X       ; Read the whole occupancy word.
02:D8AF  16  16   BEQ $02:D8C1      ; Zero branches to success. A zero first byte alone does not suffice.
02:D8B1  16  16   TXA
02:D8B2  16  16   CLC
02:D8B3  16  16   ADC #$0040        ; Advance by $40 bytes.
02:D8B6  16  16   TAX
02:D8B7  16  16   CPX #$10D8
02:D8BA  16  16   BCC $02:D8AC      ; Repeat below $10D8, an exclusive bound giving 15 slots.
02:D8BC  16  16   SEP #$20
02:D8BE   8  16   LDA #$01          ; Exhaustion returns A equal to one and Z clear.
02:D8C0   8  16   RTL               ; Return with M8/X16.
```

### 02:D8C1

Return the free record address.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Set Z and restore byte A while retaining word X.
02:D8C3   8  16   RTL               ; Return the slot base in X.
```

### 80:DF3F

Copy the placement into the selected slot without replacing its fractions.

```asm
; Source    M   X   Instruction       Interpretation
80:DF3F   8  16   BNE $80:DF7F      ; A failed allocation skips both marker and actor writes.
80:DF41   8  16   SEP #$20
80:DF43   8  16   PHB
80:DF44   8  16   LDA #$7E
80:DF46   8  16   PHA
80:DF47   8  16   PLB               ; Use bank $7E for the marker.
80:DF48   8  16   LDA #$01
80:DF4A   8  16   STA ($14)         ; Mark the placement active.
80:DF4C   8  16   PLB               ; Return to the source bank.
80:DF4D   8  16   LDY #$0001        ; Skip the type byte.
80:DF50   8  16   LDA ($18),Y
80:DF52   8  16   INY
80:DF53   8  16   STA $0008,X       ; Copy low integer Y to slot +$08, leaving +$07 untouched.
80:DF56   8  16   LDA ($18),Y
80:DF58   8  16   INY
80:DF59   8  16   STA $0009,X       ; Copy high Y to +$09.
80:DF5C   8  16   LDA ($18),Y
80:DF5E   8  16   INY
80:DF5F   8  16   STA $000A,X       ; Set actor ID $32.
80:DF62   8  16   LDA ($18),Y
80:DF64   8  16   INY
80:DF65   8  16   STA $000B,X       ; Copy subtype zero.
80:DF68   8  16   LDA ($18),Y
80:DF6A   8  16   INY
80:DF6B   8  16   STA $0005,X       ; Copy integer X low byte, leaving +$04 untouched.
80:DF6E   8  16   LDA ($18),Y
80:DF70   8  16   AND #$1F          ; Strip the three placement flags from the upper X byte.
80:DF72   8  16   STA $0006,X       ; Store the remaining five X bits.
80:DF75   8  16   INC $0000,X       ; Set active byte to one. The adjacent phase remains zero.
80:DF78   8  16   REP #$20
80:DF7A  16  16   LDA $14
80:DF7C  16  16   STA $000C,X       ; Save the bank $7E marker offset for retirement.
```

### 80:DCC0

Visit active records in the ordinary actor pass.

```asm
; Source    M   X   Instruction       Interpretation
80:DCC0   8   8   REP #$20
80:DCC2  16   8   LDA #$0D18        ; Start at $0D18.
80:DCC5  16   8   TCD               ; Make the actor record the direct page.
80:DCC6  16   8   SEP #$30          ; Force M8/X8 at each record, including after wide-index retirement.
80:DCC8   8   8   LDA $00
80:DCCA   8   8   BEQ $80:DCCF      ; A zero active byte skips dispatch.
80:DCCC   8   8   JSR $DD10         ; Call the ordinary coordinate snapshot and dispatcher.
80:DCCF   8   8   LDA $1F27
80:DCD2   8   8   BNE $80:DCFD      ; A nonzero $1F27 changes the continuation to the restricted loop.
80:DCD4   8   8   REP #$21
80:DCD6  16   8   TDC
80:DCD7  16   8   ADC #$0040        ; Advance by $40 using the direct page, independent of the returned X value.
80:DCDA  16   8   CMP #$10D8
80:DCDD  16   8   BCC $80:DCC5      ; Continue while the next base is below $10D8.
80:DCDF  16   8   SEP #$30          ; Restore byte widths on exit.
80:DCE1   8   8   RTS
```

### 80:DCE2

Distinguish restricted dispatch from normal initialization.

```asm
; Source    M   X   Instruction       Interpretation
80:DCE2   8   8   REP #$20
80:DCE4  16   8   LDA #$0D18
80:DCE7  16   8   TCD               ; Select the record.
80:DCE8  16   8   SEP #$30          ; Narrow A and indices.
80:DCEA   8   8   LDA $00
80:DCEC   8   8   BEQ $80:DCFD      ; Skip empty records.
80:DCEE   8   8   BPL $80:DCF5      ; A new positive $01 slot skips actor logic. Its visibility can be refreshed separately.
80:DCF0   8   8   JSR $DD1A         ; High-bit slots use the dispatcher without a coordinate snapshot.
80:DCF3   8   8   BRA $80:DCFD      ; Continue at the mode check.
```

### 80:DD10

Convert the actor ID to a program-bank directory offset.

```asm
; Source    M   X   Instruction       Interpretation
80:DD10   8   8   REP #$20
80:DD12  16   8   LDA $05
80:DD14  16   8   STA $22           ; Save the prior integer X at +$22.
80:DD16  16   8   LDA $08
80:DD18  16   8   STA $24           ; Save integer Y at +$24.
80:DD1A  16   8   SEP #$20          ; Both scheduler entries converge with byte A after this instruction.
80:DD1C   8   8   LDA #$80
80:DD1E   8   8   TRB $0E           ; Clear bit 7 of the previous visibility field.
80:DD20   8   8   LDA $0A           ; Read the actor ID.
80:DD22   8   8   ASL A             ; Double the byte. ID $32 gives $64.
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; Resolve the word at $80:FA2F plus $64 with no local bounds check.
```

### 80:FC01

Enter the Wall Shock controller.

```asm
; Source    M   X   Instruction       Interpretation
80:FC01   8   8   JSL $05BB08       ; Call bank $05 with the slot as direct page.
80:FC05   8   8   RTS               ; Return through the scheduler call. RTS has no width-dependent operand.
```

### 05:BB08

Select initialization, active update or retirement.

```asm
; Source    M   X   Instruction       Interpretation
05:BB08   8   8   LDX $01           ; Read the even primary offset using X8 from the scheduler.
05:BB0A   8   8   JSR ($BB0E,X)     ; Offsets zero, two and four address three words at $05:BB0E.
05:BB0D   8   8   RTL               ; Return to the bank $80 stub. The removal branch returns with X16.
```

### 05:BB14

Initialize a patrol centered on integer spawn Y.

```asm
; Source    M   X   Instruction       Interpretation
05:BB14   8   8   JSL $02E15C       ; Populate the five-byte descriptor and zero both speeds.
05:BB18   8   8   LDA #$04
05:BB1A   8   8   STA $12           ; Set visibility service index four.
05:BB1C   8   8   REP #$20          ; Widen A only for the patrol words.
05:BB1E  16   8   SEC
05:BB1F  16   8   LDA $08
05:BB21  16   8   SBC #$0028
05:BB24  16   8   STA $36           ; Store spawn Y minus 40 pixels.
05:BB26  16   8   CLC
05:BB27  16   8   LDA $08
05:BB29  16   8   ADC #$0028
05:BB2C  16   8   STA $38           ; Store spawn Y plus 40 pixels.
05:BB2E  16   8   LDA #$C536
05:BB31  16   8   STA $20           ; Select the bank $06 contact record $C536.
05:BB33  16   8   SEP #$20
05:BB35   8   8   LDA #$02
05:BB37   8   8   STA $01           ; Set primary phase two.
05:BB39   8   8   STZ $02           ; Select aim for the next active call.
05:BB3B   8   8   LDA #$01
05:BB3D   8   8   STA $30           ; Write one to the low byte of +$30.
05:BB3F   8   8   LDA #$00
05:BB41   8   8   JSL $04B967       ; Install selector zero.
05:BB45   8   8   RTS               ; Return without aiming, moving or contacting a target.
```

### 02:E15C

Resolve the exact Wall Shock descriptor and initialize shared fields.

```asm
; Source    M   X   Instruction       Interpretation
02:E15C   8   8   REP #$30
02:E15E  16  16   STZ $30           ; Clear +$30 and +$31.
02:E160  16  16   LDA $0A
02:E162  16  16   AND #$00FF        ; Exclude subtype when loading the ID word.
02:E165  16  16   DEC A             ; Subtract one from $32.
02:E166  16  16   STA $0000
02:E169  16  16   ASL A
02:E16A  16  16   ASL A
02:E16B  16  16   CLC
02:E16C  16  16   ADC $0000         ; Multiply by five using four times the index plus itself. The result is $00F5.
02:E16F  16  16   STA $0000
02:E172  16  16   TAX
02:E173  16  16   STZ $1A           ; Clear VX, VY and the acceleration pair in three word writes.
02:E175  16  16   STZ $1C
02:E177  16  16   STZ $1E
02:E179  16  16   SEP #$20          ; Use byte stores with word X.
02:E17B   8  16   LDA #$02
02:E17D   8  16   STA $01           ; Set primary phase two.
02:E17F   8  16   LDA $E290,X
02:E182   8  16   STA $26           ; Load +$26 from $06:E385, giving two.
02:E184   8  16   LDA $E291,X
02:E187   8  16   STA $27           ; Load +$27 from $06:E386, giving five.
02:E189   8  16   LDA $E292,X
02:E18C   8  16   STA $28           ; Load +$28 from $06:E387, giving $0E.
02:E18E   8  16   LDA $E28E,X
02:E191   8  16   STA $16           ; Assign group $80 from $06:E383.
02:E193   8  16   LDA $E28F,X       ; Read key $A8 from $06:E384.
02:E196   8  16   XBA
02:E197   8  16   LDA #$00
02:E199   8  16   XBA
02:E19A   8  16   TAX               ; The XBA sequence zero-extends the byte into the word index.
02:E19B   8  16   LDA $7F8200,X
02:E19F   8  16   STA $18           ; Copy the dynamic byte from $7F:82A8.
02:E1A1   8  16   LDA $7F8300,X
02:E1A5   8  16   STA $11           ; Copy the dynamic byte from $7F:83A8.
02:E1A7   8  16   STZ $10           ; Clear +$10.
02:E1A9   8  16   SEP #$30          ; Return to byte widths.
02:E1AB   8   8   RTL
```

### 05:BB46

Sample visibility before motion and contact after it.

```asm
; Source    M   X   Instruction       Interpretation
05:BB46   8   8   JSL $02D636       ; Update the draw flag using the pre-motion origin.
05:BB4A   8   8   JSR $BBAF         ; Compare player distances separately.
05:BB4D   8   8   BEQ $05:BB5D      ; Zero schedules removal before substate dispatch.
05:BB4F   8   8   LDX $02           ; Use the even secondary offset.
05:BB51   8   8   JSR ($BB62,X)     ; The two words at $05:BB62 select aim or patrol.
05:BB54   8   8   JSL $04CB31       ; Check player or vehicle contact after the state handler. No separate weapon pass occurs here.
05:BB58   8   8   JSL $04B94A       ; Advance animation after contact.
05:BB5C   8   8   RTS               ; Return without restarting animation on a reversal.
```

### 05:BB5D

Defer removal for one actor dispatch.

```asm
; Source    M   X   Instruction       Interpretation
05:BB5D   8   8   LDA #$04
05:BB5F   8   8   STA $01           ; Write phase four. The next dispatch skips the range test even if the player has returned.
05:BB61   8   8   RTS               ; Do not step motion or the animation on this branch.
```

### 05:BB66

Latch aim once and choose upward velocity outside the downward sectors.

```asm
; Source    M   X   Instruction       Interpretation
05:BB66   8   8   LDA #$02
05:BB68   8   8   STA $02           ; Advance to patrol before querying the player.
05:BB6A   8   8   JSL $04D308       ; Get the integer direction code.
05:BB6E   8   8   CMP #$18
05:BB70   8   8   BPL $05:BB76      ; Codes 24 through 31 select upward travel.
05:BB72   8   8   CMP #$08
05:BB74   8   8   BPL $05:BB80      ; Of the remaining codes, 8 through 23 select downward travel.
05:BB76   8   8   REP #$20
05:BB78  16   8   LDA #$0120
05:BB7B  16   8   STA $1C           ; Store native positive $0120, or 288 subpixels upward per movement.
05:BB7D  16   8   SEP #$20
05:BB7F   8   8   RTS               ; Return before integration.
```

### 05:BB80

Latch downward velocity.

```asm
; Source    M   X   Instruction       Interpretation
05:BB80   8   8   REP #$20
05:BB82  16   8   LDA #$FEE0
05:BB85  16   8   STA $1C           ; The native negative word $FEE0 yields 288 subpixels downward when subtracted from Y.
05:BB87  16   8   SEP #$20
05:BB89   8   8   RTS               ; The next patrol call performs the first displacement.
```

### 05:BB8A

Reverse before integrating, with different equality rules at the two limits.

```asm
; Source    M   X   Instruction       Interpretation
05:BB8A   8   8   REP #$20
05:BB8C  16   8   LDA $08
05:BB8E  16   8   CMP $36           ; Compare integer Y with the upper bound. SEP changes width while preserving N.
05:BB90  16   8   SEP #$20
05:BB92   8   8   BMI $05:BB9E      ; A negative difference reverses. Exact equality continues toward smaller Y.
05:BB94   8   8   REP #$20
05:BB96  16   8   LDA $08
05:BB98  16   8   CMP $38           ; Compare with the lower bound.
05:BB9A  16   8   SEP #$20
05:BB9C   8   8   BMI $05:BBAA      ; A negative difference continues unchanged. Exact equality reverses here.
05:BB9E   8   8   REP #$20
05:BBA0  16   8   LDA $1C
05:BBA2  16   8   EOR #$FFFF        ; Complement and increment the signed velocity word.
05:BBA5  16   8   INC A
05:BBA6  16   8   STA $1C           ; Store the reversed velocity without clamping position or changing the animation.
05:BBA8  16   8   SEP #$20
05:BBAA   8   8   JSL $02D812       ; Integrate the full coordinate once.
05:BBAE   8   8   RTS               ; Return to the shared contact and animation path.
```

### 05:BBAF

Reject removal while the horizontal distance is small.

```asm
; Source    M   X   Instruction       Interpretation
05:BBAF   8   8   REP #$20
05:BBB1  16   8   SEC
05:BBB2  16   8   LDA $05
05:BBB4  16   8   SBC $09DD         ; Subtract the integer player X from the actor X.
05:BBB7  16   8   BPL $05:BBBD      ; Nonnegative differences bypass negation.
05:BBB9  16   8   EOR #$FFFF        ; Complement all 16 bits and increment for negative X.
05:BBBC  16   8   INC A
05:BBBD  16   8   CMP #$0150        ; Compare against 336 pixels.
05:BBC0  16   8   SEP #$20
05:BBC2   8   8   BPL $05:BBC6      ; Only a nonnegative comparison result proceeds to the Y test.
05:BBC4   8   8   BRA $05:BBDE      ; Otherwise return one immediately.
```

### 05:BBC6

Apply the asymmetric vertical test after the horizontal gate.

```asm
; Source    M   X   Instruction       Interpretation
05:BBC6   8   8   REP #$20
05:BBC8  16   8   SEC
05:BBC9  16   8   LDA $08
05:BBCB  16   8   SBC $09E0         ; Form actor Y minus player Y as a word.
05:BBCE  16   8   BPL $05:BBD4      ; A nonnegative difference reaches the comparison unchanged.
05:BBD0  16   8   EOR #$0FFF        ; Only the low twelve bits are inverted. For example, minus 336 becomes $F150 after increment.
05:BBD3  16   8   INC A
05:BBD4  16   8   CMP #$0150        ; Compare against $0150. The next branch uses N, not unsigned carry.
05:BBD7  16   8   SEP #$20
05:BBD9   8   8   BMI $05:BBDE      ; A negative comparison result retains the actor.
05:BBDB   8   8   LDA #$00          ; Return zero to schedule removal when both gates pass.
05:BBDD   8   8   RTS
```

### 05:BBDE

Keep the current active phase.

```asm
; Source    M   X   Instruction       Interpretation
05:BBDE   8   8   LDA #$01          ; Return one with Z clear to permit the active substate.
05:BBE0   8   8   RTS
```

### 05:BBE1

Release the marker and record.

```asm
; Source    M   X   Instruction       Interpretation
05:BBE1   8   8   JSL $02D917       ; Call the linked retirement service without a second visibility or range check.
```

### 05:BBE5

Return after retirement.

```asm
; Source    M   X   Instruction       Interpretation
05:BBE5   8  16   RTS               ; The retirement service leaves M8/X16. The scheduler normalizes indices for the next record.
```

### 02:D917

Rearm one linked placement and free the actor slot.

```asm
; Source    M   X   Instruction       Interpretation
02:D917   8   8   SEP #$20
02:D919   8   8   REP #$10          ; Read the marker offset as a word.
02:D91B   8  16   LDX $0C
02:D91D   8  16   BEQ $02:D928      ; An unlinked actor skips the WRAM write.
02:D91F   8  16   PHB
02:D920   8  16   LDA #$7E
02:D922   8  16   PHA
02:D923   8  16   PLB               ; Install bank $7E temporarily.
02:D924   8  16   STZ $0000,X       ; Clear only the first byte of the linked five-byte marker.
02:D927   8  16   PLB               ; Restore DBR.
02:D928   8  16   REP #$20
02:D92A  16  16   STZ $00           ; Clear occupancy and primary phase together.
02:D92C  16  16   STZ $02           ; Clear the next word without touching either position fraction.
02:D92E  16  16   STZ $0E           ; Clear visibility and animation flags.
02:D930  16  16   SEP #$20          ; Narrow A only.
02:D932   8  16   RTL               ; Return with X16.
```

### 04:D308

Stage four integer coordinates for the one-time direction decision.

```asm
; Source    M   X   Instruction       Interpretation
04:D308   8   8   PHP               ; Save the M8/X8 caller status.
04:D309   8   8   REP #$20
04:D30B  16   8   LDA $05
04:D30D  16   8   STA $0000         ; Save source X in absolute scratch.
04:D310  16   8   LDA $08
04:D312  16   8   STA $0002         ; Save source Y.
04:D315  16   8   LDA $09DD
04:D318  16   8   STA $0004         ; Save player X.
04:D31B  16   8   LDA $09E0
04:D31E  16   8   STA $0006         ; Save player Y.
04:D321  16   8   BRA $04:D326      ; Jump over the alternate entry into the integer selector.
```

### 04:D326

Select a direction using the wrapped minor-to-major ratio.

```asm
; Source    M   X   Instruction       Interpretation
04:D326  16   8   SEP #$10          ; Use byte X and Y while A remains a word.
04:D328  16   8   PHD               ; Preserve the actor direct page.
04:D329  16   8   LDA #$0000
04:D32C  16   8   TCD               ; Make scratch page zero the direct page.
04:D32D  16   8   LDX #$00
04:D32F  16   8   LDA $04
04:D331  16   8   SEC
04:D332  16   8   SBC $00           ; Compute player X minus actor X.
04:D334  16   8   STA $08
04:D336  16   8   BPL $04:D344      ; Nonnegative horizontal delta omits the sign contribution.
04:D338  16   8   EOR #$FFFF
04:D33B  16   8   INC A
04:D33C  16   8   STA $08           ; Save the negated magnitude when negative.
04:D33E  16   8   TXA
04:D33F  16   8   CLC
04:D340  16   8   ADC #$0020        ; Negative X contributes $20.
04:D343  16   8   TAX
04:D344  16   8   LDA $02
04:D346  16   8   SEC
04:D347  16   8   SBC $06           ; Compute actor Y minus player Y, reversing the vertical convention.
04:D349  16   8   STA $0A
04:D34B  16   8   BPL $04:D359      ; Nonnegative vertical delta skips negation.
04:D34D  16   8   EOR #$FFFF
04:D350  16   8   INC A
04:D351  16   8   STA $0A           ; Save the vertical magnitude.
04:D353  16   8   TXA
04:D354  16   8   CLC
04:D355  16   8   ADC #$0010        ; Negative Y contributes $10.
04:D358  16   8   TAX
04:D359  16   8   LDA $0A
04:D35B  16   8   CMP $08
04:D35D  16   8   BCS $04:D36D      ; If vertical magnitude is at least horizontal, keep this order. Ties do not swap.
04:D35F  16   8   PHA
04:D360  16   8   LDA $08
04:D362  16   8   STA $0A           ; Save the larger horizontal magnitude as major.
04:D364  16   8   PLA
04:D365  16   8   STA $08           ; Store the smaller vertical magnitude as minor.
04:D367  16   8   TXA
04:D368  16   8   CLC
04:D369  16   8   ADC #$0008        ; Swapping contributes eight to the table index.
04:D36C  16   8   TAX
04:D36D  16   8   LDA $08
04:D36F  16   8   ASL A
04:D370  16   8   ASL A
04:D371  16   8   ASL A
04:D372  16   8   STA $08           ; Store eight times the minor as a wrapped word.
04:D374  16   8   LDA $0A
04:D376  16   8   ASL A
04:D377  16   8   STA $0C           ; Store twice the major as a wrapped word.
04:D379  16   8   LDY #$04          ; Permit at most four increments.
04:D37B  16   8   LDA $0A
04:D37D  16   8   CMP $08
04:D37F  16   8   BCS $04:D38C      ; Stop when the unsigned accumulator reaches the scaled minor, including equality.
04:D381  16   8   LDA $0A
04:D383  16   8   CLC
04:D384  16   8   ADC $0C
04:D386  16   8   STA $0A           ; Save the next odd multiple of the major, wrapping at 16 bits.
04:D388  16   8   INX               ; Increment the direction index within this row.
04:D389  16   8   DEY
04:D38A  16   8   BNE $04:D37B      ; Repeat with the remaining budget.
04:D38C  16   8   PLD               ; Recover the actor direct page.
04:D38D  16   8   SEP #$20
04:D38F   8   8   LDA $B42C,X       ; Read one byte from $06:B42C plus X. Each of eight rows has stride eight and reachable columns 0 through 4.
04:D392   8   8   PLP               ; Restore the caller status without overwriting the returned direction.
```

### 04:D393

Return the direction to Wall Shock.

```asm
; Source    M   X   Instruction       Interpretation
04:D393   8   8   RTL               ; The caller compares the result in byte mode.
```

### 02:D812

Integrate native vertical speed while preserving the low fraction.

```asm
; Source    M   X   Instruction       Interpretation
02:D812   8   8   PHP               ; Preserve caller status.
02:D813   8   8   REP #$20
02:D815  16   8   LDA $07           ; Read the fraction and low integer Y together.
02:D817  16   8   SEC
02:D818  16   8   SBC $1C           ; Subtract signed velocity from the low word of the 24-bit position.
02:D81A  16   8   STA $07           ; Save the result including the fractional byte.
02:D81C  16   8   SEP #$20
02:D81E   8   8   BIT $1D
02:D820   8   8   BMI $02:D82A      ; For a negative speed extend the sign through the final subtraction.
02:D822   8   8   LDA $09
02:D824   8   8   SBC #$00          ; For nonnegative speed subtract zero plus any borrow.
02:D826   8   8   STA $09           ; Save high integer Y.
02:D828   8   8   PLP               ; Restore status.
```

### 02:D829

Return after the positive speed path.

```asm
; Source    M   X   Instruction       Interpretation
02:D829   8   8   RTL               ; The caller resumes in M8/X8.
```

### 02:D82A

Sign extend a downward speed.

```asm
; Source    M   X   Instruction       Interpretation
02:D82A   8   8   LDA $09
02:D82C   8   8   SBC #$FF          ; Subtract $FF and propagate the low-word borrow.
02:D82E   8   8   STA $09           ; Save the high Y byte.
02:D830   8   8   PLP               ; Restore caller status.
```

### 02:D831

Return after the negative speed path.

```asm
; Source    M   X   Instruction       Interpretation
02:D831   8   8   RTL               ; Return to the patrol handler with the full position updated.
```

### 04:CB31

Enter the shared contact gate.

```asm
; Source    M   X   Instruction       Interpretation
04:CB31   8   8   REP #$10          ; Widen indices only.
04:CB33   8  16   LDA $27
04:CB35   8  16   BNE $04:CB3A      ; The descriptor initializes +$27 to five. Nonzero enters the visibility test.
04:CB37   8  16   JMP $CBBF         ; A zero field bypasses the normal check.
```

### 04:CB3A

Select the player contact test when both routing bytes are clear.

```asm
; Source    M   X   Instruction       Interpretation
04:CB3A   8  16   LDA $0E
04:CB3C   8  16   BEQ $04:CB6F      ; Zero visibility suppresses the contact check, using the submission before patrol motion.
04:CB3E   8  16   LDA $1F1D
04:CB41   8  16   BNE $04:CB6F      ; A nonzero global guard also suppresses it.
04:CB43   8  16   LDA $0A62
04:CB46   8  16   BNE $04:CB59      ; Nonzero $0A62 redirects to the vehicle test.
04:CB48   8  16   LDA $0A60
04:CB4B   8  16   BNE $04:CB59      ; The second routing byte $0A60 can also redirect.
04:CB4D   8  16   LDX #$09D8        ; Choose the player record at $09D8.
04:CB50   8  16   JSL $04CC5C       ; Test the current post-motion contact box.
04:CB54   8  16   BCC $04:CB6F      ; A miss skips the hit path.
04:CB56   8  16   JMP $CD6A         ; Continue to the ordinary hit service, which reads +$26 at $04:CD6E.
```

### 04:CB59

Test the occupied vehicle as an alternate target.

```asm
; Source    M   X   Instruction       Interpretation
04:CB59   8  16   LDA $0CC8
04:CB5C   8  16   BEQ $04:CB6F      ; Require a live vehicle byte at $0CC8.
04:CB5E   8  16   LDA $0CF8
04:CB61   8  16   BNE $04:CB6F      ; Reject a nonzero vehicle guard at $0CF8.
04:CB63   8  16   LDX #$0CC8        ; Use X equal to the vehicle base.
04:CB66   8  16   JSL $04CC5C       ; Test the same actor bounds against the vehicle.
04:CB6A   8  16   BCC $04:CB6F      ; A miss bypasses the hit service.
04:CB6C   8  16   JMP $CE8F         ; Enter the vehicle hit path, which reads +$26 at $04:CE8F.
```

### 04:CB6F

Return without submitting a hit.

```asm
; Source    M   X   Instruction       Interpretation
04:CB6F   8  16   SEP #$10          ; Restore byte indices.
04:CB71   8   8   LDA #$00          ; Return zero.
04:CB73   8   8   RTL
```

## Sources

- `docs/enemies/native/review/X3-WallShock.md`
- `docs/enemies/native/direct-control-source.json`
- `docs/enemies/native/conversion-progress.json`
- `XSharp.Enemies.X3/Enemies/Functional/WallShock.cs`
- `XSharp.Enemies.X3/Roster.cs`
- `XSharpShared/Engine/Enemies/Native/NativeAim32.cs`
- `XSharp.Tests/X3WallShockReviewTests.cs`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `docs/levels/x3-event-review.md`

## Open questions

- The package scan proves recorded placements in the 14 checked exports. It does not prove every camera approach, slot allocation, marker reactivation or a simultaneous live population. Alternate configurations and other revisions were not run.
- WallShock.cs uses the reviewed comparison order and NativeAim32.Select matches the wrapped integer ratio. Existing reversal tests start with integer coordinates. Actual slot history, fractional Y on reuse and transfer to the host placement adapter still require a runtime trace.
- For ordinary stage deltas a negative actor-minus-player Y remains retained even beyond 336 pixels. Exhaustively checking negative word inputs shows that the masked inversion and N test accept magnitudes 28673 through 29007 for removal if X also passes. Such offsets are not established for these placements.
- The implementation falls back to coincident coordinates when there is no player. The ROM reads the fixed player words. Empty-player behavior, simultaneous attackers, rendering and complete stage parity have not been confirmed.
