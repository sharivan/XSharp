# X3 — Victoroid subtype, evasion and horizontal shot records

Static X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. All fifteen physical stage streams yielded eight type-three ID $1E records, each confirmed in its package and original_object registration data. Stage 4 has subtype zero at $3C:DCA0 and $3C:DCA8, coordinates (704,1968) and (928,1952). Stage 11 decimal has subtype one at $3C:F5DC, $F5EC, $F628, $F630, $F731 and $F758. Both use one dispatch word and one five-byte initial-value row. A horizontal child receives selector two at +$0B and the raw body subtype at +$37. The ordinary jump preserves the remaining wait. At recovery it reloads three shots and resumes the inherited arm delay without testing the charge latch again.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| ROM bank $3C | Placement +$00 | 7 | First byte $03 for these records, Y word, ID $1E, subtype, then packed X. X uses thirteen bits. Source bit 15 ends the column group. | `00:DF34`, `00:DF50`, `00:DF5C`, `00:DF62`, `00:DF68`, `00:DF70` |
| WRAM bank $7E | Marker +$03 | 2 | Bank-$3C source record offset in a camera marker. The initial byte of the marker records occupancy. | `00:DF27`, `00:DF29`, `00:DF4A` |
| Enemy D, 64-byte slot | +$01 | 1 | Outer state displacement. Zero initializes, two updates, four distinguishes retirement from timed defeat via +$02. | `07:D41D`, `07:D439`, `07:D4EC`, `07:D4F7` |
| Enemy D, 64-byte slot | +$02 | 1 | Live action offset. Zero arms, two special, four evasion, six wait. Defeat reuses this byte as an exit flag. | `07:D43D`, `07:D4BF`, `07:D715`, `07:D6FA`, `07:D4EE`, `07:D4F9` |
| Enemy D, 64-byte slot | +$03 | 1 | Arm substate offset zero for a delay or two for pose markers. | `07:D576`, `07:D5AA`, `07:D5E4` |
| Enemy D, 64-byte slot | +$05 / +$08 | 2 | Integer X and Y words at stride three. Snapshots use +$22 and +$24. Muzzle arithmetic uses only these integer words. | `00:DD12`, `00:DD16`, `07:D7BF`, `07:D7C8` |
| Enemy D, 64-byte slot | +$0A | 1 | Event ID indexes the logic directory directly but the five-byte initial-value table uses ID minus one. | `00:DF5F`, `00:DD20`, `02:E160` |
| Enemy D, 64-byte slot | +$0B | 1 | Full placement subtype. Zero selects the standard body, nonzero selects the auxiliary route. Passed to shot +$37. | `00:DF65`, `07:D45A`, `07:D4C4`, `07:D70A`, `07:D7A8` |
| Enemy D, 64-byte slot | +$0F | 1 | Arm phases compare the entire byte to one. Jump waits instead inspect bit seven. | `07:D5AF`, `07:D5B3`, `07:D6A8`, `07:D6C8` |
| Enemy D, 64-byte slot | +$11 | 1 | Facing bit six. Equality sets it. Bits one through three can be cleared on an impact. | `02:E14E`, `02:E154`, `07:D4DF`, `07:D7B2` |
| Enemy D, 64-byte slot | +$1C | 2 | Positive-up signed velocity in 1/256 pixel units. Takeoff loads $0640. The falling test uses the sign after movement. | `07:D698`, `07:D6B2`, `07:D827` |
| Enemy D, 64-byte slot | +$1E | 1 | Vertical change subtracted by the signed movement routine. $40 is one quarter pixel per update of velocity. | `07:D69E`, `07:D821` |
| Enemy D, 64-byte slot | +$20 | 2 | Data-bank-relative pointer to two five-byte records at $06:C129. Both center at (0,-9) with radii (19,25) and (19,30). | `07:D456` |
| Enemy D, 64-byte slot | +$26 | 3 | The three bytes give contact damage eight, HP thirty and receiver index two. | `02:E182`, `02:E187`, `02:E18C` |
| Enemy D, 64-byte slot | +$2F | 1 | Local flag set on launch and cleared upon floor contact before checking the end pose. | `07:D6A2`, `07:D6C6` |
| Enemy D, 64-byte slot | +$35 | 1 | Alternating arm number. The regular volley uses zero and one. XOR one preserves the alternation across waits. | `07:D443`, `07:D5CD`, `07:D7AD` |
| Enemy D, 64-byte slot | +$36 | 1 | Shared countdown. Wait starts at 48. An evasion preserves the post-decrement value as the subsequent arm delay. | `07:D44F`, `07:D6DC`, `07:D580`, `07:D5D1`, `07:D5D9`, `07:D4F3` |
| Enemy D, 64-byte slot | +$37 | 1 | Phase within arm animation or evasion. Not the same meaning as the projectile field at this offset. | `07:D5AC`, `07:D611`, `07:D66C`, `07:D6D9` |
| Enemy D, 64-byte slot | +$38 | 1 | Volley budget. Reloaded to three on the ordinary route and consumed only when an arm finishes recovery. | `07:D6FF`, `07:D68C`, `07:D5C7` |
| Enemy D, 64-byte slot | +$39 | 1 | Set upon entering the first arm windup. Only nonzero subtype tests this byte at expiry. | `07:D43F`, `07:D5A6`, `07:D6E4` |
| Enemy D, 64-byte slot | +$3E | 2 | Address of the nonzero subtype's receiver slot. The active body reads byte +$3A through the address. | `07:D4CA`, `07:D4CC` |
| Absolute memory | $0A55 | 1 | Nonzero admits an ordinary jump only while the decremented wait remains nonzero. | `07:D70E` |
| ROM bank $06 | $E28E + 5 * (ID - 1) | 5 | Shared record $E31F has assembly $28, runtime index $20, damage $08, HP $1E, receiver $02. | `02:E17F`, `02:E184`, `02:E189`, `02:E18E`, `02:E193` |
| ROM bank $06 | $C143 + 4 * arm + facing bias | 4 | Signed integer X and Y words. Left rows (-49,-18), (-40,-2), (-5,-17). Right bias twelve selects (49,-18), (40,-2), (4,-17). The normal arm toggle uses the first two rows only. | `07:D7AD`, `07:D7BA`, `07:D7C2`, `07:D7CB` |
| Projectile slot X at creation, D on child update | +$0B | 1 | Own initializer displacement two, independent of the copied body subtype. | `07:D7A0`, `04:FB4A` |
| Projectile slot X at creation, D on child update | +$37 | 1 | Raw body subtype. Zero selects three pixels per update and 96 ticks. Nonzero selects four and 80. | `07:D7AA`, `04:FB9D`, `04:FBB1`, `04:FBCE` |
| Projectile slot X at creation, D on child update | +$1A | 2 | Signed horizontal speed in 1/256 pixel units. Facing determines the sign. | `04:FBBF` |
| Projectile slot X at creation, D on child update | +$36 | 1 | Horizontal lifetime starts at $60 with a conditional subtraction of $10. | `04:FBCC`, `04:FBD7` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `3C:CE53` | `90 DC` | `3C` | `3C:DC90` | `00:DD8B` | Stage 4 stream in data bank $3C. |
| `3C:CE61` | `BE F5` | `3C` | `3C:F5BE` | `00:DD8B` | Stage 11 decimal stream in data bank $3C. |
| `02:D83D` | `A7 D8` | `02` | `02:D8A7` | `02:D834` | Type three enemy pool. |
| `00:FA6B` | `9D FB` | `00` | `00:FB9D` | `00:DD24` | Enemy ID $1E at $FA2F + $3C. |
| `07:D423` | `2F D4` | `07` | `07:D42F` | `07:D41F` | Outer zero initializes either form. |
| `07:D425` | `A9 D4` | `07` | `07:D4A9` | `07:D41F` | Outer two runs the action. |
| `07:D427` | `04 D5` | `07` | `07:D504` | `07:D41F` | Outer four handles defeat or retirement. |
| `07:D4FC` | `76 D5` | `07` | `07:D576` | `07:D4C1` | Arm action. |
| `07:D4FE` | `14 D6` | `07` | `07:D614` | `07:D4C1` | Auxiliary special action, outside the ordinary route. |
| `07:D500` | `68 D6` | `07` | `07:D668` | `07:D4C1` | Evasion. |
| `07:D502` | `DC D6` | `07` | `07:D6DC` | `07:D4C1` | Wait. |
| `07:D57C` | `80 D5` | `07` | `07:D580` | `07:D578` | Arm delay. |
| `07:D57E` | `AF D5` | `07` | `07:D5AF` | `07:D578` | Arm markers. |
| `00:F8F4` | `7F F9` | `00` | `00:F97F` | `00:DCBD` | Enemy projectile ID $0E. |
| `04:FB2A` | `36 FB` | `04` | `04:FB36` | `04:FB26` | Projectile initial state. |
| `04:FB52` | `81 FB` | `04` | `04:FB81` | `04:FB4C` | Subtype two horizontal launch. |
| `00:DF3C` | `32 D8 02` | encoded | `02:D832` | `00:DF3B` | Allocate by record type. |
| `00:DCCD` | `10 DD` | `00` | `00:DD10` | `00:DCCC` | Enemy dispatch. |
| `00:FB9E` | `1D D4 07` | encoded | `07:D41D` | `00:FB9D` | Both body variants. |
| `07:D430` | `5C E1 02` | encoded | `02:E15C` | `07:D42F` | Load common row. |
| `07:D446` | `3F E1 02` | encoded | `02:E13F` | `07:D445` | Face the player. |
| `07:D479` | `DA D7` | `07` | `07:D7DA` | `07:D478` | Nonzero subtype receiver request. |
| `07:D47E` | `13 D8` | `07` | `07:D813` | `07:D47D` | Adjust idle. |
| `07:D4D6` | `74 CB 04` | encoded | `04:CB74` | `07:D4D5` | Normal weapon scan. |
| `07:D572` | `17 D9 02` | encoded | `02:D917` | `07:D571` | Release slot. |
| `07:D71E` | `1F D8` | `07` | `07:D81F` | `07:D71D` | Clear prior motion. |
| `07:D669` | `C2 D7 02` | encoded | `02:D7C2` | `07:D668` | Signed velocity update and movement. |
| `07:D6BD` | `F7 C0 04` | encoded | `04:C0F7` | `07:D6BC` | Terrain check. |
| `07:D6D1` | `1F D8` | `07` | `07:D81F` | `07:D6D0` | Recovery reset. |
| `07:D5B8` | `84 D7` | `07` | `07:D784` | `07:D5B7` | Horizontal shot. |
| `07:D785` | `DE D8 02` | encoded | `02:D8DE` | `07:D784` | Allocate projectile. |
| `00:F980` | `24 FB 04` | encoded | `04:FB24` | `00:F97F` | Projectile dispatch. |
| `07:D454` | `29 C1` | `06` | `06:C129` | `07:D453` | Immediate body bounds offset, used through the common data bank. |
| `04:FBC4` | `9F D2` | `06` | `06:D29F` | `04:FBC3` | Immediate horizontal shot bounds offset, used through the common data bank. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:DD7E

Stage directory used for the physical placement check.

```asm
; Source    M   X   Instruction       Interpretation
00:DD7E  16   8   SEP #$30          ; Force byte registers.
00:DD80   8   8   LDA #$3C
00:DD82   8   8   PHA
00:DD83   8   8   PLB               ; Set DB to $3C.
00:DD84   8   8   LDA $1FAE         ; Read the stage number.
00:DD87   8   8   ASL A             ; Form a two-byte displacement.
00:DD88   8   8   TAX
00:DD89   8   8   REP #$20          ; Read the selected bank-relative word with byte X.
00:DD8B  16   8   LDA $CE4B,X       ; Stages 4 and 11 decimal use rows at $3C:CE53 and $3C:CE61.
00:DD8E  16   8   STA $10           ; Save the stream offset.
```

### 00:DF1E

Admit an unclaimed marker and copy the original subtype without a mask.

```asm
; Source    M   X   Instruction       Interpretation
00:DF1E  16  16   LDA ($14)
00:DF20  16  16   AND #$00FF        ; Test the low byte of the current marker.
00:DF23  16  16   BNE $00:DF82      ; An occupied marker skips allocation.
00:DF25  16  16   INY
00:DF26  16  16   INY
00:DF27  16  16   LDA ($14),Y       ; Y has advanced from one to three for the record pointer.
00:DF29  16  16   STA $18           ; Save the original ROM record offset.
00:DF2B  16  16   PHB
00:DF2C  16  16   SEP #$20
00:DF2E   8  16   LDA #$3C
00:DF30   8  16   PHA
00:DF31   8  16   PLB               ; Switch from WRAM to source bank $3C.
00:DF32   8  16   REP #$20
00:DF34  16  16   LDA ($18)
00:DF36  16  16   AND #$000F        ; The live allocator takes a low nibble. All eight checked records have first byte $03.
00:DF39  16  16   ASL A             ; Double the type for a word table.
00:DF3A  16  16   TAX
00:DF3B  16  16   JSL $02D832       ; Type three selects the large enemy pool. Return A in bytes and X in words.
```

### 00:DF3F

The type-three search returns with byte A and word indexes on either exit.

```asm
; Source    M   X   Instruction       Interpretation
00:DF3F   8  16   BNE $00:DF7F      ; Failure at $02:D8BC returns Z clear. Skip marker and actor writes. Success at $02:D8C1 sets Z.
00:DF41   8  16   SEP #$20          ; Reassert byte A on success. X still holds the full actor address.
00:DF43   8  16   PHB
00:DF44   8  16   LDA #$7E
00:DF46   8  16   PHA
00:DF47   8  16   PLB               ; Temporarily select WRAM bank $7E.
00:DF48   8  16   LDA #$01
00:DF4A   8  16   STA ($14)         ; Set the marker to one.
00:DF4C   8  16   PLB               ; Restore DB=$3C for the placement fields.
00:DF4D   8  16   LDY #$0001
00:DF50   8  16   LDA ($18),Y
00:DF52   8  16   INY
00:DF53   8  16   STA $0008,X       ; Copy integer Y low.
00:DF56   8  16   LDA ($18),Y
00:DF58   8  16   INY
00:DF59   8  16   STA $0009,X       ; Copy integer Y high.
00:DF5C   8  16   LDA ($18),Y
00:DF5E   8  16   INY
00:DF5F   8  16   STA $000A,X       ; Copy event ID $1E from source byte three.
00:DF62   8  16   LDA ($18),Y
00:DF64   8  16   INY
00:DF65   8  16   STA $000B,X       ; Copy all eight bits of source byte four into +$0B.
00:DF68   8  16   LDA ($18),Y
00:DF6A   8  16   INY
00:DF6B   8  16   STA $0005,X       ; Copy integer X low.
00:DF6E   8  16   LDA ($18),Y
00:DF70   8  16   AND #$1F          ; Retain the high five X bits only.
00:DF72   8  16   STA $0006,X       ; Write integer X high.
00:DF75   8  16   INC $0000,X       ; Activate the selected slot.
00:DF78   8  16   REP #$20
00:DF7A  16  16   LDA $14
00:DF7C  16  16   STA $000C,X       ; Preserve the marker pointer at +$0C.
```

### 02:D832

Class allocation dispatch.

```asm
; Source    M   X   Instruction       Interpretation
02:D832  16  16   REP #$30          ; Select word A and indexes.
02:D834  16  16   JMP ($D837,X)     ; Use the doubled type in X. Displacement six is the fourth word.
```

### 02:D8A7

Find a free enemy record, testing its entire first word.

```asm
; Source    M   X   Instruction       Interpretation
02:D8A7  16  16   REP #$30
02:D8A9  16  16   LDX #$0D18        ; First record at $0D18.
02:D8AC  16  16   LDA $0000,X
02:D8AF  16  16   BEQ $02:D8C1      ; A zero word branches to success with X still naming the slot.
02:D8B1  16  16   TXA
02:D8B2  16  16   CLC
02:D8B3  16  16   ADC #$0040        ; Advance 64 bytes.
02:D8B6  16  16   TAX
02:D8B7  16  16   CPX #$10D8        ; The end at $10D8 excludes that address. Capacity is fifteen.
02:D8BA  16  16   BCC $02:D8AC      ; Repeat below the limit.
02:D8BC  16  16   SEP #$20
02:D8BE   8  16   LDA #$01          ; Exhaustion returns a nonzero byte.
02:D8C0   8  16   RTL
```

### 02:D8C1

Common allocation success return.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Set M and Z together. X stays 16-bit.
02:D8C3   8  16   RTL
```

### 00:DCC0

Regular enemy pass sets D to each record in turn.

```asm
; Source    M   X   Instruction       Interpretation
00:DCC0   8   8   REP #$20
00:DCC2  16   8   LDA #$0D18        ; Seed the same pool base used by the allocator.
00:DCC5  16   8   TCD               ; D becomes the actor base.
00:DCC6  16   8   SEP #$30          ; Use byte registers for dispatch.
00:DCC8   8   8   LDA $00
00:DCCA   8   8   BEQ $00:DCCF      ; Skip a zero active byte.
00:DCCC   8   8   JSR $DD10         ; Save integer coordinates and invoke the actor.
00:DCCF   8   8   LDA $1F27         ; A is a byte. X can still be a word after release or receiver creation. Neither this load nor the loop arithmetic uses X.
00:DCD2   8   8   BNE $00:DCFD      ; An active global condition transfers to another loop path.
00:DCD4   8   8   REP #$21
00:DCD6  16   8   TDC
00:DCD7  16   8   ADC #$0040        ; Otherwise advance one record.
00:DCDA  16   8   CMP #$10D8
00:DCDD  16   8   BCC $00:DCC5      ; Loop while the new base remains below $10D8.
00:DCDF  16   8   SEP #$30
00:DCE1   8   8   RTS
```

### 00:DD10

Select by event ID independently of subtype.

```asm
; Source    M   X   Instruction       Interpretation
00:DD10   8   8   REP #$20
00:DD12  16   8   LDA $05
00:DD14  16   8   STA $22           ; Snapshot integer X.
00:DD16  16   8   LDA $08
00:DD18  16   8   STA $24           ; Snapshot integer Y.
00:DD1A  16   8   SEP #$20
00:DD1C   8   8   LDA #$80
00:DD1E   8   8   TRB $0E           ; Clear bit 7 in the prior flag byte.
00:DD20   8   8   LDA $0A           ; Read only the ID.
00:DD22   8   8   ASL A             ; Compute the word displacement.
00:DD23   8   8   TAX
00:DD24   8   8   JMP ($FA2F,X)     ; The bank-local directory at $FA2F uses offset $3C for ID $1E.
```

### 00:FB9D

Both forms use the same enemy veneer.

```asm
; Source    M   X   Instruction       Interpretation
00:FB9D   8   8   JSL $07D41D       ; Enter the body routine in bank $07.
00:FBA1   8   8   RTS               ; Return with the handler's index width. The next regular record reselects byte registers at $00:DCC6.
```

### 07:D41D

Body outer dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:D41D   8   8   LDX $01           ; Read an even byte offset, not a pointer index.
07:D41F   8   8   JSR ($D423,X)     ; Six bank-local words occupy $D423 through $D42E. No local bounds guard.
07:D422   8   8   RTL               ; Long return. Byte indexes are shown for ordinary initialization. Release or receiver creation can return with word indexes.
```

### 07:D42F

Shared initialization before the subtype branch.

```asm
; Source    M   X   Instruction       Interpretation
07:D42F   8   8   JSL $02E15C       ; Initialize one shared five-byte enemy row. The helper leaves byte registers.
07:D433   8   8   LDA #$06
07:D435   8   8   STA $12           ; Set +$12 to six.
07:D437   8   8   LDA #$02
07:D439   8   8   STA $01           ; Next outer update uses the active handler.
07:D43B   8   8   LDA #$06
07:D43D   8   8   STA $02           ; Start in action displacement six, the wait.
07:D43F   8   8   STZ $39           ; Clear the volley-started marker.
07:D441   8   8   STZ $37           ; Reset the phase byte.
07:D443   8   8   STZ $35           ; Start with arm zero.
07:D445   8   8   JSL $02E13F       ; Set facing using a word subtraction.
07:D449   8   8   LDA $11
07:D44B   8   8   STA $10           ; Cache the updated attributes.
07:D44D   8   8   LDA #$30
07:D44F   8   8   STA $36           ; Initialize the 48-visit delay.
07:D451   8   8   REP #$20
07:D453  16   8   LDA #$C129
07:D456  16   8   STA $20           ; Store DB-relative bounds pointer $C129.
07:D458  16   8   SEP #$20
07:D45A   8   8   LDA $0B
07:D45C   8   8   BEQ $07:D47B      ; Any nonzero +$0B enters the extra setup. Zero skips it.
```

### 07:D45E

Nonzero subtypes alone request the auxiliary receiver.

```asm
; Source    M   X   Instruction       Interpretation
07:D45E   8   8   REP #$10
07:D460   8  16   LDA $11
07:D462   8  16   AND #$0E          ; Keep bits 1 through 3 of the attributes.
07:D464   8  16   ASL A             ; Three shifts multiply this field by eight.
07:D465   8  16   ASL A
07:D466   8  16   ASL A
07:D467   8  16   REP #$20
07:D469  16  16   AND #$00FF        ; Clear the hidden accumulator byte before transferring to 16-bit X.
07:D46C  16  16   TAX
07:D46D  16  16   LDY #$01D0        ; Use word argument $01D0.
07:D470  16  16   SEP #$20
07:D472   8  16   JSL $01804A       ; Invoke the extra setup with word indexes.
07:D476   8  16   SEP #$10          ; Return to byte indexes.
07:D478   8   8   JSR $D7DA         ; Call the receiver allocator. Only this path links the auxiliary slot.
```

### 07:D47B

Idle selection on the ordinary zero-subtype path.

```asm
; Source    M   X   Instruction       Interpretation
07:D47B   8   8   LDA #$00          ; Selector zero is the unmodified idle. The auxiliary path can join with 16-bit indexes, unused by this code.
07:D47D   8   8   JSR $D813         ; Adjust only for nonzero subtype.
07:D480   8   8   JSL $04B967       ; Commit the selector before returning.
07:D484   8   8   RTS
```

### 02:E15C

The common enemy initializer uses (ID minus one) times five, independently of the logic directory.

```asm
; Source    M   X   Instruction       Interpretation
02:E15C   8   8   REP #$30          ; Widen both register groups.
02:E15E  16  16   STZ $30           ; Clear a word at +$30.
02:E160  16  16   LDA $0A
02:E162  16  16   AND #$00FF        ; Discard subtype from the high byte.
02:E165  16  16   DEC A             ; Convert ID $1E to row number $1D.
02:E166  16  16   STA $0000         ; Keep the original row number.
02:E169  16  16   ASL A             ; Two shifts form four times the row number.
02:E16A  16  16   ASL A
02:E16B  16  16   CLC
02:E16C  16  16   ADC $0000         ; Add the saved row to get byte displacement $0091.
02:E16F  16  16   STA $0000         ; Retain the byte displacement in scratch.
02:E172  16  16   TAX
02:E173  16  16   STZ $1A           ; Clear VX.
02:E175  16  16   STZ $1C           ; Clear VY.
02:E177  16  16   STZ $1E           ; Clear both acceleration bytes.
02:E179  16  16   SEP #$20
02:E17B   8  16   LDA #$02
02:E17D   8  16   STA $01           ; Set the actor's active outer state.
02:E17F   8  16   LDA $E290,X
02:E182   8  16   STA $26           ; Store contact damage eight from row byte two.
02:E184   8  16   LDA $E291,X
02:E187   8  16   STA $27           ; Store HP thirty from byte three.
02:E189   8  16   LDA $E292,X
02:E18C   8  16   STA $28           ; Store receiver two from byte four.
02:E18E   8  16   LDA $E28E,X
02:E191   8  16   STA $16           ; Store the common assembly selector $28.
02:E193   8  16   LDA $E28F,X       ; Fetch row byte one, $20.
02:E196   8  16   XBA               ; Zero-extend that resource index with two XBA operations and a zero load.
02:E197   8  16   LDA #$00
02:E199   8  16   XBA
02:E19A   8  16   TAX
02:E19B   8  16   LDA $7F8200,X     ; Read $7F:8220 at this index.
02:E19F   8  16   STA $18           ; Copy the first runtime resource byte.
02:E1A1   8  16   LDA $7F8300,X     ; Read $7F:8320 at the same index.
02:E1A5   8  16   STA $11           ; Copy the attribute byte.
02:E1A7   8  16   STZ $10           ; Reset cached attributes.
02:E1A9   8  16   SEP #$30          ; Return byte A, X and Y.
02:E1AB   8   8   RTL
```

### 02:E13F

Facing uses the sign of the wrapped word difference.

```asm
; Source    M   X   Instruction       Interpretation
02:E13F   8   8   PHP
02:E140   8   8   REP #$20
02:E142  16   8   LDA $09DD         ; Read the player's integer X.
02:E145  16   8   SEC
02:E146  16   8   SBC $05           ; Compute player X minus actor X in 16 bits.
02:E148  16   8   SEP #$20          ; Narrow A without replacing the word sign.
02:E14A   8   8   BPL $02:E152      ; Nonnegative wrapped difference includes equality.
02:E14C   8   8   LDA #$40
02:E14E   8   8   TRB $11           ; Negative clears bit 6.
02:E150   8   8   BRA $02:E156      ; Join the status restore.
```

### 02:E152

Face right when the subtraction is nonnegative.

```asm
; Source    M   X   Instruction       Interpretation
02:E152   8   8   LDA #$40
02:E154   8   8   TSB $11           ; Set bit 6.
02:E156   8   8   PLP               ; Restore saved status.
```

### 02:E157

Return to the byte-mode caller.

```asm
; Source    M   X   Instruction       Interpretation
02:E157   8   8   RTL               ; Resume initialization or the live pass.
```

### 07:D4A9

Shared live pass dispatches the action before choosing the collision route.

```asm
; Source    M   X   Instruction       Interpretation
07:D4A9   8   8   LDA $10
07:D4AB   8   8   TSB $11           ; Merge the cached bits.
07:D4AD   8   8   JSL $02E13F       ; Face the player again.
07:D4B1   8   8   LDA $11
07:D4B3   8   8   STA $10           ; Retain the result.
07:D4B5   8   8   JSL $02D636       ; Perform the submission test.
07:D4B9   8   8   JSL $02D58A       ; Check the larger live window.
07:D4BD   8   8   BCS $07:D4EA      ; Outside it, skip the action and queue silent removal.
07:D4BF   8   8   LDX $02
07:D4C1   8   8   JSR ($D4FC,X)     ; Use the even action displacement at +$02.
07:D4C4   8   8   LDA $0B           ; A is a byte. After a failed release X can be a word. The subtype test is independent of X.
07:D4C6   8   8   BEQ $07:D4D5      ; Zero subtype selects the body's weapon scan.
07:D4C8   8   8   REP #$10
07:D4CA   8  16   LDX $3E           ; Otherwise read the linked receiver's 16-bit slot address.
07:D4CC   8  16   LDA $003A,X       ; Read +$3A of that slot without a null or occupancy check here.
07:D4CF   8  16   SEP #$10
07:D4D1   8   8   BNE $07:D4DD      ; Nonzero clears body attribute bits before contact.
07:D4D3   8   8   BRA $07:D4E1      ; Zero skips the clear and proceeds to contact.
```

### 07:D4D5

Ordinary destruction bypasses player contact on this pass.

```asm
; Source    M   X   Instruction       Interpretation
07:D4D5   8   8   JSL $04CB74       ; Run the body's weapon check. Its REP #$50 selects word indexes on both ordinary and failed-allocation paths.
07:D4D9   8   8   BMI $07:D4F1      ; A result with its sign bit set selects the defeat countdown.
07:D4DB   8   8   BEQ $07:D4E1      ; A zero result bypasses the attribute clear.
07:D4DD   8   8   LDA #$0E
07:D4DF   8   8   TRB $11           ; Clear bits 1 through 3 of +$11.
07:D4E1   8   8   JSL $04CB31       ; Check the player or vehicle after the weapon route.
07:D4E5   8   8   JSL $04B94A       ; Advance the animation after the action examined the old marker.
07:D4E9   8   8   RTS
```

### 07:D4EA

Offscreen termination.

```asm
; Source    M   X   Instruction       Interpretation
07:D4EA   8   8   LDA #$04
07:D4EC   8   8   STA $01           ; Use the defeat outer state.
07:D4EE   8   8   STA $02           ; A nonzero inner selector skips the burst countdown.
07:D4F0   8   8   RTS
```

### 07:D4F1

Lethal weapon response.

```asm
; Source    M   X   Instruction       Interpretation
07:D4F1   8   8   LDA #$40
07:D4F3   8   8   STA $36           ; Start a 64-visit countdown.
07:D4F5   8   8   LDA #$04
07:D4F7   8   8   STA $01           ; Select outer state four.
07:D4F9   8   8   STZ $02           ; Zero inner state enables the defeat sequence.
07:D4FB   8   8   RTS
```

### 07:D504

Defeat gate.

```asm
; Source    M   X   Instruction       Interpretation
07:D504   8   8   LDA $02
07:D506   8   8   BNE $07:D571      ; A nonzero +$02 enters release immediately. The zero route performs the defeat sequence reviewed separately.
```

### 07:D571

Release and rearm.

```asm
; Source    M   X   Instruction       Interpretation
07:D571   8   8   JSL $02D917       ; Invoke the common marker-aware release. Both paths eventually reach this call.
```

### 07:D575

The release helper restores byte A while keeping word indexes.

```asm
; Source    M   X   Instruction       Interpretation
07:D575   8  16   RTS               ; Return after $02:D919 widened the indexes and $02:D930 narrowed only A.
```

### 07:D6DC

The wait decrements before testing the charge latch.

```asm
; Source    M   X   Instruction       Interpretation
07:D6DC   8   8   DEC $36           ; Predecrement remaining wait visits.
07:D6DE   8   8   BNE $07:D70A      ; Only a nonzero remainder can enter the evasion test.
07:D6E0   8   8   LDA $0B
07:D6E2   8   8   BEQ $07:D6FD      ; At expiry zero subtype always selects an arm volley.
07:D6E4   8   8   LDA $39
07:D6E6   8   8   BEQ $07:D6FD      ; Nonzero subtype also selects arms until the volley marker has been set.
07:D6E8   8   8   LDA #$04
07:D6EA   8   8   STA $38           ; Only after a volley seed four special releases.
07:D6EC   8   8   LDA #$10
07:D6EE   8   8   STA $36           ; Use a delay of sixteen.
07:D6F0   8   8   STZ $37           ; Clear the action phase.
07:D6F2   8   8   LDA #$18
07:D6F4   8   8   JSL $04B967       ; Select the special pose.
07:D6F8   8   8   LDA #$02
07:D6FA   8   8   STA $02           ; Enter the Customer-specific action.
07:D6FC   8   8   RTS
```

### 07:D6FD

Wait expiry without the special branch.

```asm
; Source    M   X   Instruction       Interpretation
07:D6FD   8   8   LDA #$03
07:D6FF   8   8   STA $38           ; Load a three-shot arm budget.
07:D701   8   8   LDA #$01
07:D703   8   8   STA $36           ; Use a one-visit initial delay.
07:D705   8   8   STZ $02           ; Set action to arms.
07:D707   8   8   STZ $03           ; Set arm substate zero.
07:D709   8   8   RTS
```

### 07:D70A

Only ordinary bodies interrupt a nonexpired wait.

```asm
; Source    M   X   Instruction       Interpretation
07:D70A   8   8   LDA $0B
07:D70C   8   8   BNE $07:D722      ; Any nonzero subtype bypasses the charge test.
07:D70E   8   8   LDA $0A55         ; Read the shared charged-shot ownership byte.
07:D711   8   8   BEQ $07:D722      ; Zero keeps the current countdown.
07:D713   8   8   LDA #$04
07:D715   8   8   STA $02           ; Select jump action four.
07:D717   8   8   LDA #$09
07:D719   8   8   JSL $04B967       ; Set pose nine.
07:D71D   8   8   JSR $D81F         ; Zero both velocities and both acceleration bytes.
07:D720   8   8   STZ $37           ; Enter jump phase zero without resetting the remaining wait at +$36.
07:D722   8   8   RTS
```

### 07:D668

Every jump phase, including launch setup and reset, first runs the signed movement helper.

```asm
; Source    M   X   Instruction       Interpretation
07:D668   8   8   JSL $02D7C2       ; Integrate before reading the phase. At entry all motion fields were just cleared.
07:D66C   8   8   LDA $37
07:D66E   8   8   BEQ $07:D693      ; Phase zero sets up takeoff after the stationary integration.
07:D670   8   8   CMP #$01
07:D672   8   8   BEQ $07:D6A8      ; Phase one waits for the pose sign.
07:D674   8   8   CMP #$02
07:D676   8   8   BEQ $07:D6B0      ; Phase two checks the new vertical velocity.
07:D678   8   8   CMP #$03
07:D67A   8   8   BEQ $07:D6BC      ; Phase three requires terrain contact.
07:D67C   8   8   CMP #$04
07:D67E   8   8   BEQ $07:D6D0      ; Phase four clears motion after this call's integration.
07:D680   8   8   LDA $0F
07:D682   8   8   BPL $07:D6DB      ; Later phases wait for bit 7 of +$0F.
07:D684   8   8   LDA #$00
07:D686   8   8   JSL $04B967       ; Select ordinary idle.
07:D68A   8   8   LDA #$03
07:D68C   8   8   STA $38           ; Reload the arm budget with three.
07:D68E   8   8   STZ $02           ; Resume the arm action without writing +$36.
07:D690   8   8   STZ $03           ; The pending arm substate consumes that retained delay.
07:D692   8   8   RTS
```

### 07:D693

Launch writes a positive-up word and a positive acceleration byte.

```asm
; Source    M   X   Instruction       Interpretation
07:D693   8   8   REP #$20
07:D695  16   8   LDA #$0640
07:D698  16   8   STA $1C           ; Set +$0640, or 6.25 pixels up per update.
07:D69A  16   8   SEP #$20
07:D69C   8   8   LDA #$40
07:D69E   8   8   STA $1E           ; Set the amount subtracted per update to $40 subpixels.
07:D6A0   8   8   LDA #$01
07:D6A2   8   8   STA $2F           ; Set the local terrain flag.
07:D6A4   8   8   LDA #$0A
07:D6A6   8   8   BRA $07:D6D5      ; Join the common pose and phase update.
```

### 07:D6A8

First airborne pose check.

```asm
; Source    M   X   Instruction       Interpretation
07:D6A8   8   8   LDA $0F
07:D6AA   8   8   BPL $07:D6DB      ; Wait while bit 7 is clear.
07:D6AC   8   8   LDA #$0B
07:D6AE   8   8   BRA $07:D6D5      ; Select pose $0B and advance.
```

### 07:D6B0

The apex test uses the sign of the entire velocity word.

```asm
; Source    M   X   Instruction       Interpretation
07:D6B0   8   8   REP #$20
07:D6B2  16   8   LDA $1C           ; Read VY in word mode.
07:D6B4  16   8   SEP #$20          ; SEP changes M without changing N.
07:D6B6   8   8   BPL $07:D6DB      ; Zero still waits. Only a negative native word advances.
07:D6B8   8   8   LDA #$0C
07:D6BA   8   8   BRA $07:D6D5      ; Select descent pose $0C.
```

### 07:D6BC

Descent checks terrain before the pose marker.

```asm
; Source    M   X   Instruction       Interpretation
07:D6BC   8   8   JSL $04C0F7       ; Resolve the moved position against terrain.
07:D6C0   8   8   LDA $2B
07:D6C2   8   8   BIT #$04          ; Check floor bit two.
07:D6C4   8   8   BEQ $07:D6DB      ; Without contact do not clear +$2F.
07:D6C6   8   8   STZ $2F           ; Clear +$2F on contact even if the pose is still ongoing.
07:D6C8   8   8   LDA $0F
07:D6CA   8   8   BPL $07:D6DB      ; A clear marker sign delays recovery.
07:D6CC   8   8   LDA #$0D
07:D6CE   8   8   BRA $07:D6D5      ; Select pose $0D on a qualifying visit.
```

### 07:D6D0

Recovery and shared pose transition.

```asm
; Source    M   X   Instruction       Interpretation
07:D6D0   8   8   JSR $D81F         ; Phase four invokes motion reset after the common integration.
07:D6D3   8   8   LDA #$0E
07:D6D5   8   8   JSL $04B967       ; Apply the selected pose before advancing the phase.
07:D6D9   8   8   INC $37           ; Increment +$37.
07:D6DB   8   8   RTS
```

### 07:D81F

Reset motion without changing the delay.

```asm
; Source    M   X   Instruction       Interpretation
07:D81F   8   8   STZ $1F           ; Clear horizontal acceleration.
07:D821   8   8   STZ $1E           ; Clear vertical acceleration.
07:D823   8   8   REP #$20
07:D825  16   8   STZ $1A           ; Clear both bytes of horizontal velocity.
07:D827  16   8   STZ $1C           ; Clear both bytes of vertical velocity.
07:D829  16   8   SEP #$20          ; Restore byte A.
07:D82B   8   8   RTS
```

### 07:D576

Arm substate dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:D576   8   8   LDX $03           ; Use +$03 as an even offset.
07:D578   8   8   JSR ($D57C,X)     ; Substate zero handles delays. Substate two examines animation markers.
07:D57B   8   8   RTS               ; The arm caller preserves the index width returned by the child request.
```

### 07:D580

The gap after the third arm recovery still counts down before the next idle wait.

```asm
; Source    M   X   Instruction       Interpretation
07:D580   8   8   DEC $36           ; Consume one stored delay tick, including a delay inherited from evasion.
07:D582   8   8   BNE $07:D5AE      ; Keep waiting until zero.
07:D584   8   8   LDA $38
07:D586   8   8   BNE $07:D592      ; A remaining shot starts a windup.
07:D588   8   8   LDA #$06
07:D58A   8   8   STA $02           ; With none left, return to the wait action.
07:D58C   8   8   LDA #$30
07:D58E   8   8   STA $36           ; Reload 48 visits.
07:D590   8   8   BRA $07:D5AE      ; Return without a new windup.
```

### 07:D592

Select the arm's first pose.

```asm
; Source    M   X   Instruction       Interpretation
07:D592   8   8   LDA #$01
07:D594   8   8   XBA               ; Park selector one in the hidden high byte.
07:D595   8   8   LDA $35
07:D597   8   8   BEQ $07:D59C      ; Arm zero keeps the parked selector.
07:D599   8   8   LDA #$05
07:D59B   8   8   XBA               ; Park five instead for the other arm.
07:D59C   8   8   XBA               ; Recover the selected byte.
07:D59D   8   8   JSR $D813         ; Add the Customer bias when needed.
07:D5A0   8   8   JSL $04B967       ; Start the pose.
07:D5A4   8   8   LDA #$01
07:D5A6   8   8   STA $39           ; Set the marker at windup, before the first release.
07:D5A8   8   8   LDA #$02
07:D5AA   8   8   STA $03           ; Select the marker-driven arm substate.
07:D5AC   8   8   STZ $37           ; Reset its local phase.
07:D5AE   8   8   RTS
```

### 07:D5AF

An exact one releases without advancing the phase.

```asm
; Source    M   X   Instruction       Interpretation
07:D5AF   8   8   LDA $0F
07:D5B1   8   8   BEQ $07:D613      ; Zero bypasses both release and phase change.
07:D5B3   8   8   CMP #$01
07:D5B5   8   8   BNE $07:D5BB      ; Every other nonzero value goes to phase handling.
07:D5B7   8   8   JSR $D784         ; Attempt one horizontal child. A failed allocation still returns directly.
07:D5BA   8   8   RTS               ; Success returns with byte indexes, failure with word indexes. RTS preserves both possibilities.
```

### 07:D5BB

Only the fourth non-release phase marker consumes a shot.

```asm
; Source    M   X   Instruction       Interpretation
07:D5BB   8   8   LDA $37
07:D5BD   8   8   BEQ $07:D5E7      ; Phase zero selects the hold.
07:D5BF   8   8   CMP #$01
07:D5C1   8   8   BEQ $07:D5F3      ; Phase one selects recoil.
07:D5C3   8   8   CMP #$02
07:D5C5   8   8   BEQ $07:D5FF      ; Phase two selects recovery.
07:D5C7   8   8   DEC $38           ; Consume one arm slot in the volley.
07:D5C9   8   8   LDA $35
07:D5CB   8   8   EOR #$01          ; Toggle the arm with XOR one.
07:D5CD   8   8   STA $35           ; Save it across later waits.
07:D5CF   8   8   LDA #$10
07:D5D1   8   8   STA $36           ; Default the next gap to sixteen.
07:D5D3   8   8   LDA $0B
07:D5D5   8   8   BNE $07:D5DB      ; Nonzero subtype keeps sixteen.
07:D5D7   8   8   LDA #$40
07:D5D9   8   8   STA $36           ; Ordinary subtype overwrites the gap with 64.
07:D5DB   8   8   LDA #$00
07:D5DD   8   8   JSR $D813         ; Adjust idle for the subtype.
07:D5E0   8   8   JSL $04B967       ; Restore idle.
07:D5E4   8   8   STZ $03           ; Re-enter delay substate zero.
07:D5E6   8   8   RTS
```

### 07:D5E7

Hold selectors.

```asm
; Source    M   X   Instruction       Interpretation
07:D5E7   8   8   LDA #$02
07:D5E9   8   8   XBA
07:D5EA   8   8   LDA $35
07:D5EC   8   8   BEQ $07:D609      ; Arm zero keeps two.
07:D5EE   8   8   LDA #$06
07:D5F0   8   8   XBA
07:D5F1   8   8   BRA $07:D609      ; The other arm parks six before joining the common swap.
```

### 07:D5F3

Recoil selectors.

```asm
; Source    M   X   Instruction       Interpretation
07:D5F3   8   8   LDA #$03
07:D5F5   8   8   XBA
07:D5F6   8   8   LDA $35
07:D5F8   8   8   BEQ $07:D609      ; Arm zero keeps three.
07:D5FA   8   8   LDA #$07
07:D5FC   8   8   XBA
07:D5FD   8   8   BRA $07:D609      ; The other arm parks seven.
```

### 07:D5FF

Recovery selectors and common phase change.

```asm
; Source    M   X   Instruction       Interpretation
07:D5FF   8   8   LDA #$04
07:D601   8   8   XBA
07:D602   8   8   LDA $35
07:D604   8   8   BEQ $07:D609      ; Arm zero keeps four. Otherwise park eight.
07:D606   8   8   LDA #$08
07:D608   8   8   XBA
07:D609   8   8   XBA               ; Recover the selected byte for all three transitions.
07:D60A   8   8   JSR $D813         ; Adjust the base selector for the subtype.
07:D60D   8   8   JSL $04B967       ; Install the pose.
07:D611   8   8   INC $37           ; Advance the phase only here.
07:D613   8   8   RTS
```

### 07:D813

Pose bias is a zero versus nonzero test.

```asm
; Source    M   X   Instruction       Interpretation
07:D813   8   8   XBA               ; Park the incoming pose in the hidden accumulator byte.
07:D814   8   8   LDA $0B
07:D816   8   8   BEQ $07:D81D      ; Zero subtype restores it without adjustment.
07:D818   8   8   XBA
07:D819   8   8   CLC
07:D81A   8   8   ADC #$0F          ; Add fifteen for all other subtype values.
07:D81C   8   8   XBA
07:D81D   8   8   XBA               ; Return the chosen pose in the low byte.
07:D81E   8   8   RTS
```

### 07:D784

Horizontal release asks the separate projectile pool for a slot.

```asm
; Source    M   X   Instruction       Interpretation
07:D784   8   8   JSL $02D8DE       ; The allocator returns byte A and word indexes on either exit.
```

### 07:D788

A successful child inherits the raw subtype separately from its own action selector.

```asm
; Source    M   X   Instruction       Interpretation
07:D788   8  16   BNE $07:D7D9      ; Allocation failure returns before any child write. X remains word-sized on that exit.
07:D78A   8  16   REP #$10
07:D78C   8  16   INC $0000,X       ; Activate the free slot.
07:D78F   8  16   LDA #$0E
07:D791   8  16   STA $000A,X       ; Set the child ID to $0E.
07:D794   8  16   LDA $18
07:D796   8  16   STA $0018,X       ; Copy the body resource byte.
07:D799   8  16   LDA $16
07:D79B   8  16   STA $0016,X       ; Copy the assembly selector.
07:D79E   8  16   LDA #$02
07:D7A0   8  16   STA $000B,X       ; Child +$0B selects horizontal initialization at displacement two.
07:D7A3   8  16   LDA $11
07:D7A5   8  16   STA $0011,X       ; Copy facing and attributes.
07:D7A8   8  16   LDA $0B
07:D7AA   8  16   STA $0037,X       ; Child +$37 receives the entire parent subtype.
07:D7AD   8  16   LDA $35
07:D7AF   8  16   ASL A             ; Two byte shifts compute four times the arm number.
07:D7B0   8  16   ASL A
07:D7B1   8  16   TAY               ; The allocator's zero occupancy word left the hidden accumulator byte zero, so TAY can use a word index.
07:D7B2   8  16   LDA $11
07:D7B4   8  16   BIT #$40
07:D7B6   8  16   BEQ $07:D7BD      ; With facing bit 6 clear, keep the first three-row group.
07:D7B8   8  16   TYA
07:D7B9   8  16   CLC
07:D7BA   8  16   ADC #$0C          ; Otherwise add twelve bytes for the other direction.
07:D7BC   8  16   TAY               ; Transfer the adjusted index to Y.
07:D7BD   8  16   REP #$20
07:D7BF  16  16   LDA $05
07:D7C1  16  16   CLC
07:D7C2  16  16   ADC $C143,Y       ; Add the signed integer X displacement modulo 65536.
07:D7C5  16  16   STA $0005,X       ; Set child integer X, leaving +$04 untouched here.
07:D7C8  16  16   LDA $08
07:D7CA  16  16   CLC
07:D7CB  16  16   ADC $C145,Y       ; Add the paired signed Y displacement.
07:D7CE  16  16   STA $0008,X       ; Set integer Y without changing +$07 here.
07:D7D1  16  16   SEP #$30          ; Restore both byte widths for the successful exit.
07:D7D3   8   8   LDA #$2E
07:D7D5   8   8   JSL $01802B       ; Only a successful release reaches this notification.
07:D7D9   8   8   RTS               ; A failed search branches here with word indexes. The successful path has already selected byte indexes.
```

### 02:D8DE

Search eight projectile records by occupancy word.

```asm
; Source    M   X   Instruction       Interpretation
02:D8DE   8   8   REP #$30          ; Widen both register groups.
02:D8E0  16  16   LDX #$1318        ; Start at $1318.
02:D8E3  16  16   LDA $0000,X
02:D8E6  16  16   BEQ $02:D8F8      ; A zero header branches with the entire accumulator zero.
02:D8E8  16  16   TXA
02:D8E9  16  16   CLC
02:D8EA  16  16   ADC #$0040        ; Each slot spans $40 bytes.
02:D8ED  16  16   TAX
02:D8EE  16  16   CPX #$1518
02:D8F1  16  16   BCC $02:D8E3      ; Continue below exclusive end $1518.
02:D8F3  16  16   SEP #$20
02:D8F5   8  16   LDA #$01          ; Exhaustion returns a nonzero byte, X still 16-bit.
02:D8F7   8  16   RTL
```

### 02:D8F8

Successful projectile allocation preserves the zero hidden high byte.

```asm
; Source    M   X   Instruction       Interpretation
02:D8F8  16  16   SEP #$20          ; Narrow only the accumulator.
02:D8FA   8  16   LDA #$03
02:D8FC   8  16   STA $0028,X       ; Set default receiver byte three.
02:D8FF   8  16   SEP #$22          ; Force Z set to report success independently of that nonzero value.
02:D901   8  16   RTL
```

### 00:DCB9

The child uses the projectile directory.

```asm
; Source    M   X   Instruction       Interpretation
00:DCB9   8   8   LDA $0A
00:DCBB   8   8   ASL A             ; Double child ID $0E to $1C.
00:DCBC   8   8   TAX
00:DCBD   8   8   JMP ($F8D8,X)     ; Read a program-bank word at $F8F4.
```

### 00:F97F

Projectile $0E veneer.

```asm
; Source    M   X   Instruction       Interpretation
00:F97F   8   8   JSL $04FB24       ; Enter the child dispatcher in bank $04.
00:F983   8   8   RTS
```

### 04:FB24

Child outer dispatch.

```asm
; Source    M   X   Instruction       Interpretation
04:FB24   8   8   LDX $01
04:FB26   8   8   JSR ($FB2A,X)     ; Fresh records use byte displacement zero.
04:FB29   8   8   RTL
```

### 04:FB36

Child initialization has its own three-way dispatch.

```asm
; Source    M   X   Instruction       Interpretation
04:FB36   8   8   LDA #$04
04:FB38   8   8   STA $12           ; Set the local mode byte to four.
04:FB3A   8   8   LDA #$02
04:FB3C   8   8   STA $01           ; Use outer state two on the next pass.
04:FB3E   8   8   STZ $02           ; Reset the action.
04:FB40   8   8   STZ $03           ; Reset the substate.
04:FB42   8   8   STZ $1E           ; Clear vertical acceleration.
04:FB44   8   8   STZ $1F           ; Clear horizontal acceleration.
04:FB46   8   8   LDA $11
04:FB48   8   8   STA $10           ; Cache the inherited attributes.
04:FB4A   8   8   LDX $0B
04:FB4C   8   8   JSR ($FB50,X)     ; Child +$0B is an even byte offset. The horizontal release sets it to two.
04:FB4F   8   8   RTS
```

### 04:FB81

Initialize rightward horizontal motion.

```asm
; Source    M   X   Instruction       Interpretation
04:FB81   8   8   LDA #$04
04:FB83   8   8   STA $26           ; Set the contact byte to four.
04:FB85   8   8   STA $27           ; Set the health byte to four.
04:FB87   8   8   STA $30           ; Set local +$30 to four.
04:FB89   8   8   LDA #$01
04:FB8B   8   8   STA $2F           ; Enable the local +$2F flag.
04:FB8D   8   8   LDA #$01
04:FB8F   8   8   STA $28           ; Replace the default receiver with one.
04:FB91   8   8   LDA $11
04:FB93   8   8   BIT #$40          ; Test facing in byte mode before widening A.
04:FB95   8   8   REP #$20
04:FB97  16   8   BEQ $04:FBAD      ; Clear bit 6 chooses left.
04:FB99  16   8   LDA #$0300
04:FB9C  16   8   PHA
04:FB9D  16   8   LDA $37
04:FB9F  16   8   AND #$00FF        ; The low byte of the word at +$37 is the parent subtype.
04:FBA2  16   8   BEQ $04:FBAA      ; Zero keeps +$0300.
04:FBA4  16   8   PLA
04:FBA5  16   8   CLC
04:FBA6  16   8   ADC #$0100        ; Otherwise raise the speed to +$0400.
04:FBA9  16   8   PHA
04:FBAA  16   8   PLA
04:FBAB  16   8   BRA $04:FBBF      ; Join at the velocity store.
```

### 04:FBAD

Leftward speed and lifetime use the child's inherited subtype, independent of its fixed selector.

```asm
; Source    M   X   Instruction       Interpretation
04:FBAD  16   8   LDA #$FD00
04:FBB0  16   8   PHA
04:FBB1  16   8   LDA $37
04:FBB3  16   8   AND #$00FF        ; Mask off the adjacent byte.
04:FBB6  16   8   BEQ $04:FBBE      ; Zero keeps -$0300.
04:FBB8  16   8   PLA
04:FBB9  16   8   SEC
04:FBBA  16   8   SBC #$0100        ; Otherwise subtract $0100 to reach -$0400.
04:FBBD  16   8   PHA
04:FBBE  16   8   PLA
04:FBBF  16   8   STA $1A           ; Store signed VX.
04:FBC1  16   8   STZ $1C           ; Horizontal shots clear VY.
04:FBC3  16   8   LDA #$D29F
04:FBC6  16   8   STA $20           ; Set the child collision record pointer.
04:FBC8  16   8   SEP #$20
04:FBCA   8   8   LDA #$60
04:FBCC   8   8   STA $36           ; Initial lifetime is 96.
04:FBCE   8   8   LDA $37
04:FBD0   8   8   BEQ $04:FBD9      ; Zero subtype keeps 96.
04:FBD2   8   8   LDA $36
04:FBD4   8   8   SEC
04:FBD5   8   8   SBC #$10          ; Subtract sixteen for any nonzero subtype.
04:FBD7   8   8   STA $36           ; Commit the shortened lifetime.
04:FBD9   8   8   LDA #$19
04:FBDB   8   8   JSL $04B967       ; Install the horizontal projectile pose.
04:FBDF   8   8   LDA #$02
04:FBE1   8   8   STA $02           ; Set action displacement two.
04:FBE3   8   8   RTS
```

## Sources

- `docs/enemies/native/review/X3-Victoroid.md`
- `EnemyExtractor/RomImage.cs`
- `EnemyExtractor/Data/catalog.json`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `XSharp.Enemies.X3/Roster.cs`
- `XSharp.Enemies.X3/Enemies/Functional/Victoroid.cs`
- `XSharp.Enemies.X3/Enemies/Functional/VictoroidCustomer.cs`
- `XSharp.Tests/X3VictoroidReviewTests.cs`
- `XSharp.Tests/X3VictoroidCombatTests.cs`
- `XSharp.LevelSandbox/Assets/Levels/X3/04.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X3/11.xlevel`

## Open questions

- Roster.cs tests subtype == 1. The ROM treats every nonzero byte as the auxiliary form. The observed eight entries contain only zero and one, so this difference predicts no mismatch for those records. Placement alone does not show successful admission during play.
- The signed native movement call precedes the phase switch even in phase four. VictoroidBase.Jump integrates only phases one through three, then clears velocity in phase four. Whether a floor correction leaves residual displacement needs a landing trace. The ownership byte and collision scheduling also need live comparison.
- The bank-$06 assumption follows $00:8038. Facing uses the sign of a wrapped 16-bit difference. A shared return line shows the ordinary byte-index route when both widths are possible. The failed projectile request keeps word indexes until the weapon helper selects word indexes itself. These mixed-width joins do not change instruction lengths.
- The nonzero subtype's detailed armor and grenade paths, special outer states, destruction effects and drop selection are outside this ordinary-body trace. No new live execution was performed.
