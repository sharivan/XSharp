# X2 — Item Tracer target activation and camera release

X2 type 1 ID $3B is the passive Item Tracer marker. The handler checks whether it is still inside the outer camera window and otherwise frees the slot and rearms its placement. A separate weapon copies the first matching slot position once. The 31 source rows and packaged hints agree across ten stages. The reviewed XSharp target query sorts by entity index even when the camera spawner has assigned physical small-pool addresses.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Small marker D | +$00 | 1 | Active byte initialized to one on admission. A negative value is required to run on the restricted pass. Release zeros the first word. | `00:DD8B`, `80:D010`, `80:D035`, `80:D039`, `00:DB5E` |
| Small marker D | +$01 | 1 | Second byte of the occupancy word. Zero is required along with +$00 for an available slot. The marker does not dispatch by this field. | `00:DA9C`, `08:DEBC`, `00:DB5E` |
| Small marker D | +$05 | 2 | Integer X. High five bits of the coordinate come from the masked final byte. +$04 retains the previous fractional byte. | `00:DD81`, `00:DD86`, `00:DD88`, `00:D816`, `01:89EF` |
| Small marker D | +$08 | 2 | Integer Y copied from the packed row. +$07 retains the previous fraction. | `00:DD69`, `00:DD6F`, `00:D825`, `01:89F4` |
| Small marker D | +$0A | 1 | Family-local ID $3B is the table selector and the marker search key. | `00:DD75`, `80:D018`, `80:D03F`, `08:DEC3` |
| Small marker D | +$0B | 1 | Entire parameter byte copied from offset four. All 31 values are zero. Neither the marker nor cursor lookup tests it. | `00:DD78`, `00:DD7B` |
| Small marker D | +$0C | 2 | Address of the five-byte placement row in bank $7E. Zero suppresses the external rearm write. | `00:DD92`, `00:DB4F`, `00:DB58` |
| Small marker D | +$0E | 1 | Visibility bit 7 is removed on dispatch. The marker does not draw or set it. | `80:D016`, `80:D03D`, `80:D048`, `00:DB62` |
| WRAM column index | $7E:F800 | 514 | 257 word boundaries for 256 columns. Adjacent words bound a range of status rows. | `00:DBA6`, `00:DBCD`, `00:DC3D`, `00:DD04`, `00:DD09`, `00:DD11` |
| WRAM placement list | $7E:FA02 | 5 | Per row, one status byte followed by Y and a pointer in bank $29. A nonzero status prevents another claim. | `00:DBAB`, `00:DC12`, `00:DC19`, `00:DD34`, `00:DD60` |
| Shared WRAM | $1F29 | 1 | Select restricted small-slot processing when nonzero. | `80:CF2F`, `80:CF32` |
| Shared WRAM | $1E5D | 2 | Camera left used both for column scans and the later release comparison. | `00:DC5C`, `00:D818` |
| Shared WRAM | $1E60 | 2 | Camera top used for vertical admission and release. | `00:DC8F`, `00:D827` |
| Item Tracer weapon D | +$0A | 1 | Set to $3B for the duration of the lookup. Restore weapon ID $02 on success or miss. | `01:89DD`, `08:DEC6`, `01:89FD` |
| Item Tracer weapon D | +$02 | 1 | Weapon phase goes from zero to two only after the search has found at least one slot. | `01:89B5`, `01:89E8` |
| Item Tracer weapon D | +$37 | 4 | Two integer target words copied from the first eligible small slot. No persistent link to that slot. | `01:89F2`, `01:89F7` |
| Item Tracer weapon D | +$3B | 1 | Search delay of 60 horizontal movement updates. Unrelated to the equal numerical value of the marker ID. | `01:89A0`, `01:89D3`, `01:89D7` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D04D` | `59 D8 00` | encoded | `00:D859` | `80:D04C` | The draw service does not call the controller. |
| `80:F7FF` | `95 8A 01` | encoded | `01:8A95` | `80:F7FE` | The long operand selects bank $01 regardless of the near directory mirror. |
| `01:8A96` | `13 D8 00` | encoded | `00:D813` | `01:8A95` | M8/X8 from either dispatch. D identifies a small slot. The predicate returns M8/X8 with carry describing the outer bounds. |
| `01:8A9C` | `4B DB 00` | encoded | `00:DB4B` | `01:8A9B` | Transfer directly to linked release. Its RTL returns to the bridge. |
| `00:DCFD` | `B3 DD` | `00` | `00:DDB3` | `00:DCFC` | Select the requested camera column. |
| `00:DD1F` | `B3 DD` | `00` | `00:DDB3` | `00:DD1E` | Read consecutive start and end pointers for the column. |
| `00:DD52` | `70 DA 00` | encoded | `00:DA70` | `00:DD51` | The allocator returns M8/X16 with Z set on success for this family. |
| `00:DDB1` | `34 DD` | `00` | `00:DD34` | `00:DDB0` | Advance after the allocation attempt. |
| `01:89D0` | `E3 D9 00` | encoded | `00:D9E3` | `01:89CF` | The motion helper saves and restores status. |
| `01:89E0` | `B4 DE 08` | encoded | `08:DEB4` | `01:89DF` | Y returns the size in bytes of the matching address list. |
| `00:DC9E` | `E9 DC` | `00` | `00:DCE9` | `00:DC9D` | Read the entering column and test for vertical movement. |
| `00:DCD7` | `E9 DC` | `00` | `00:DCE9` | `00:DCD6` | Test ten columns for a vertical strip. |
| `80:CF35` | `2D D0` | `80` | `80:D02D` | `80:CF34` | A nonzero value calls the restricted pass instead. |
| `80:CF3A` | `08 D0` | `80` | `80:D008` | `80:CF39` | Both versions of the small-slot loop finish with M8/X8. |
| `80:CF42` | `7F D0` | `80` | `80:D07F` | `80:CF41` | Run the ordinary scan and continue to the controller pool. |
| `80:CF47` | `5E D0` | `80` | `80:D05E` | `80:CF46` | Process the next pool and finish the scheduler. |
| `80:CF4A` | `80 CF` | `80` | `80:CF80` | `80:CF49` | After the next pool, run the common tail and restore the saved status. |
| `80:F6C9` | `FE F7` | `80` | `80:F7FE` | `80:D01C` | Ordinary scan. Word at $F653 + 2*$3B selects this same-bank bridge. |
| `80:F6C9` | `FE F7` | `80` | `80:F7FE` | `80:D043` | Restricted scan. Word at $F653 + 2*$3B selects this same-bank bridge. |
| `00:DA77` | `97 DA` | `00` | `00:DA97` | `00:DA72` | Second word in the allocator directory points to the small-slot scan. |
| `01:89C7` | `CF 89` | `01` | `01:89CF` | `01:89B7` | Weapon phase zero moves horizontally and then tests its search counter. |
| `00:DBA2` | `D1 D3` | `29` | `29:D3D1` | `00:DBA1` | Table of word offsets indexed by stage, DB=$29. |
| `29:D3D3` | `26 D6` | `29` | `29:D626` | `00:DBA1` | Packed event stream for decimal stage 1. Seven-byte rows are grouped in numbered columns. |
| `29:D3D5` | `CD DA` | `29` | `29:DACD` | `00:DBA1` | Packed event stream for decimal stage 2. Seven-byte rows are grouped in numbered columns. |
| `29:D3D7` | `05 DE` | `29` | `29:DE05` | `00:DBA1` | Packed event stream for decimal stage 3. Seven-byte rows are grouped in numbered columns. |
| `29:D3DB` | `9E E5` | `29` | `29:E59E` | `00:DBA1` | Packed event stream for decimal stage 5. Seven-byte rows are grouped in numbered columns. |
| `29:D3DD` | `20 E9` | `29` | `29:E920` | `00:DBA1` | Packed event stream for decimal stage 6. Seven-byte rows are grouped in numbered columns. |
| `29:D3DF` | `D6 EC` | `29` | `29:ECD6` | `00:DBA1` | Packed event stream for decimal stage 7. Seven-byte rows are grouped in numbered columns. |
| `29:D3E1` | `B0 F0` | `29` | `29:F0B0` | `00:DBA1` | Packed event stream for decimal stage 8. Seven-byte rows are grouped in numbered columns. |
| `29:D3E5` | `0F F8` | `29` | `29:F80F` | `00:DBA1` | Packed event stream for decimal stage 10. Seven-byte rows are grouped in numbered columns. |
| `29:D3E7` | `21 FA` | `29` | `29:FA21` | `00:DBA1` | Packed event stream for decimal stage 11. Seven-byte rows are grouped in numbered columns. |
| `29:D3E9` | `30 FD` | `29` | `29:FD30` | `00:DBA1` | Packed event stream for decimal stage 12. Seven-byte rows are grouped in numbered columns. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D008

Visit occupied small slots in increasing direct-page order.

```asm
; Source    M   X   Instruction       Interpretation
80:D008   8   8   REP #$20          ; This listing uses the bank $80 mirror of bank $00. First direct page $1818.
80:D00A  16   8   LDA #$1818
80:D00D  16   8   TCD
80:D00E  16   8   SEP #$30          ; Normalize both widths before testing each slot.
80:D010   8   8   LDA $00
80:D012   8   8   BEQ $80:D01F      ; Skip zero. The ordinary pass accepts either sign for a nonzero activation byte.
80:D014   8   8   LDA #$80
80:D016   8   8   TRB $0E           ; Remove bit 7 of the previous visibility value before updating.
80:D018   8   8   LDA $0A
80:D01A   8   8   ASL A
80:D01B   8   8   TAX
80:D01C   8   8   JSR ($F653,X)     ; The byte ID is doubled to index the program-bank word table at $F653.
```

### 80:D01F

Advance after a small-slot return.

```asm
; Source    M   X   Instruction       Interpretation
80:D01F   8   8   REP #$21          ; Word A and clear carry independently of the incoming index width. No use of X until after SEP.
80:D021  16   8   TDC
80:D022  16   8   ADC #$0020
80:D025  16   8   CMP #$1D18
80:D028  16   8   BCC $80:D00D      ; The last of 40 slots begins at $1CF8. $1D18 is exclusive.
80:D02A  16   8   SEP #$30
80:D02C   8   8   RTS
```

### 80:D02D

Use the restricted scan for the same pool.

```asm
; Source    M   X   Instruction       Interpretation
80:D02D   8   8   REP #$20
80:D02F  16   8   LDA #$1818
80:D032  16   8   TCD
80:D033  16   8   SEP #$30
80:D035   8   8   LDA $00
80:D037   8   8   BEQ $80:D050      ; An empty slot is skipped.
80:D039   8   8   BPL $80:D048      ; Nonnegative occupied slots bypass the controller. Only an activation byte with bit 7 set reaches the call.
80:D03B   8   8   LDA #$80
80:D03D   8   8   TRB $0E
80:D03F   8   8   LDA $0A
80:D041   8   8   ASL A
80:D042   8   8   TAX
80:D043   8   8   JSR ($F653,X)     ; Use the same word directory and skip the redraw path after the call.
80:D046   8   8   BRA $80:D050
```

### 80:D048

Redraw selected positive slots without updating.

```asm
; Source    M   X   Instruction       Interpretation
80:D048   8   8   LDA $0E
80:D04A   8   8   BPL $80:D050      ; Test visibility bit 7. A clear bit skips even the inner draw.
80:D04C   8   8   JSL $00D859       ; The draw service does not call the controller.
```

### 80:D050

Advance the restricted pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D050   8   8   REP #$21          ; Normalize word A and clear carry before adding $20. Either index width works.
80:D052  16   8   TDC
80:D053  16   8   ADC #$0020
80:D056  16   8   CMP #$1D18
80:D059  16   8   BCC $80:D032      ; Loop to the direct-page transfer or finish with byte registers.
80:D05B  16   8   SEP #$30
80:D05D   8   8   RTS
```

### 80:F7FE

Call across banks and return to the near scan.

```asm
; Source    M   X   Instruction       Interpretation
80:F7FE   8   8   JSL $018A95       ; The long operand selects bank $01 regardless of the near directory mirror.
80:F802   8   8   RTS               ; The in-window path returns M8/X8. The linked release path returns M8/X16. RTS itself is independent of X.
```

### 01:8A95

Retain or release the camera marker.

```asm
; Source    M   X   Instruction       Interpretation
01:8A95   8   8   JSL $00D813       ; M8/X8 from either dispatch. D identifies a small slot. The predicate returns M8/X8 with carry describing the outer bounds.
01:8A99   8   8   BCC $01:8A9F      ; Carry clear skips release and reaches one RTL.
01:8A9B   8   8   JML $00DB4B       ; Transfer directly to linked release. Its RTL returns to the bridge.
```

### 01:8A9F

Return with the marker intact.

```asm
; Source    M   X   Instruction       Interpretation
01:8A9F   8   8   RTL               ; No state dispatch, subtype test, timer, movement, draw call or child spawn. $01:8AA0 belongs to the $3E bridge at $00:F80D.
```

### 00:D813

Test unsigned differences from the camera origin.

```asm
; Source    M   X   Instruction       Interpretation
00:D813   8   8   REP #$20          ; Switch A to word width without changing X.
00:D815  16   8   SEC
00:D816  16   8   LDA $05
00:D818  16   8   SBC $1E5D
00:D81B  16   8   CLC
00:D81C  16   8   ADC #$0040
00:D81F  16   8   CMP #$0180        ; Accept (X - left + 64) modulo 65536 below 384.
00:D822  16   8   BCS $00:D831      ; Carry set rejects X and bypasses Y.
00:D824  16   8   SEC
00:D825  16   8   LDA $08
00:D827  16   8   SBC $1E60
00:D82A  16   8   CLC
00:D82B  16   8   ADC #$0040
00:D82E  16   8   CMP #$0160        ; Accept (Y - top + 64) modulo 65536 below 352. Relative X is -64 through 319 and Y is -64 through 287.
00:D831  16   8   SEP #$20          ; Restore M8 without altering carry.
00:D833   8   8   RTL
```

### 00:DB4B

Rearm a linked placement and free its slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DB4B   8   8   SEP #$20
00:DB4D   8   8   REP #$10          ; Use a word X for the status pointer and keep it wide.
00:DB4F   8  16   LDX $0C
00:DB51   8  16   BEQ $00:DB5C      ; An absent link skips only the WRAM write.
00:DB53   8  16   PHB
00:DB54   8  16   LDA #$7E
00:DB56   8  16   PHA
00:DB57   8  16   PLB
00:DB58   8  16   STZ $0000,X       ; Temporarily use DB=$7E to clear the status byte linked at +$0C.
00:DB5B   8  16   PLB
00:DB5C   8  16   REP #$20          ; Zero three words at +$00, +$02 and +$0E. Stale coordinates, ID and link can survive.
00:DB5E  16  16   STZ $00
00:DB60  16  16   STZ $02
00:DB62  16  16   STZ $0E
00:DB64  16  16   SEP #$20          ; Both paths return M8/X16.
00:DB66   8  16   RTL
```

### 00:DA70

Route a packed event family to its allocator.

```asm
; Source    M   X   Instruction       Interpretation
00:DA70  16  16   REP #$30
00:DA72  16  16   JMP ($DA75,X)     ; The caller doubles the low nibble before this word lookup. Family one selects $DA77.
```

### 00:DA97

Find the first free small slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DA97  16  16   REP #$30
00:DA99  16  16   LDX #$1818
00:DA9C  16  16   LDA $0000,X
00:DA9F  16  16   BEQ $00:DAFF      ; A zero leading word selects a free slot. No data has been written yet.
00:DAA1  16  16   TXA
00:DAA2  16  16   CLC
00:DAA3  16  16   ADC #$0020
00:DAA6  16  16   TAX
00:DAA7  16  16   CPX #$1D18
00:DAAA  16  16   BCC $00:DA9C      ; Step by $20 over the 40 pages.
00:DAAC  16  16   SEP #$20
00:DAAE   8  16   LDA #$01          ; Failure gives Z clear and X=$1D18 with M8/X16.
00:DAB0   8  16   RTL
```

### 00:DAFF

Indicate successful allocation.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; SEP sets Z and selects byte A while retaining the word X address.
00:DB01   8  16   RTL
```

### 00:DB8B

Index the packed stage rows for camera admission.

```asm
; Source    M   X   Instruction       Interpretation
00:DB8B   8   8   PHB
00:DB8C   8   8   PHD
00:DB8D   8   8   PHP
00:DB8E   8   8   REP #$20
00:DB90  16   8   LDA #$0000
00:DB93  16   8   TCD               ; Use D=0 and DB=$29 for stage offsets.
00:DB94  16   8   SEP #$30
00:DB96   8   8   LDA #$29
00:DB98   8   8   PHA
00:DB99   8   8   PLB
00:DB9A   8   8   LDA $1FAD
00:DB9D   8   8   ASL A
00:DB9E   8   8   TAX
00:DB9F   8   8   REP #$20
00:DBA1  16   8   LDA $D3D1,X       ; Read the stage stream word at $29:D3D1 + twice the stage number.
00:DBA4  16   8   STA $10
00:DBA6  16   8   LDA #$F800
00:DBA9  16   8   STA $14           ; Prepare a directory of word addresses at $7E:F800 and five-byte indexed rows beginning at $7E:FA02.
00:DBAB  16   8   LDA #$FA02
00:DBAE  16   8   STA $18
00:DBB0  16   8   STZ $00
00:DBB2  16   8   DEC $00
00:DBB4  16   8   REP #$30
00:DBB6  16  16   LDA ($10)
00:DBB8  16  16   AND #$00FF
00:DBBB  16  16   STA $02
00:DBBD  16  16   INC $10
00:DBBF  16  16   CMP $00
00:DBC1  16  16   BEQ $00:DC31      ; A repeated column closes the stage.
00:DBC3  16  16   SEP #$20
00:DBC5   8  16   LDA #$7E
00:DBC7   8  16   PHA
00:DBC8   8  16   PLB
00:DBC9   8  16   REP #$20
00:DBCB  16  16   LDA $18
00:DBCD  16  16   STA ($14)         ; Set the starting row pointer for each column through the new index.
00:DBCF  16  16   INC $14
00:DBD1  16  16   INC $14
00:DBD3  16  16   INC $00
00:DBD5  16  16   LDA $00
00:DBD7  16  16   CMP $02
00:DBD9  16  16   BNE $00:DBCB
00:DBDB  16  16   SEP #$20
00:DBDD   8  16   LDA #$29
00:DBDF   8  16   PHA
00:DBE0   8  16   PLB
00:DBE1   8  16   REP #$20
00:DBE3  16  16   LDX $10           ; X remembers the bank $29 address of the seven-byte packed row.
00:DBE5  16  16   LDA ($10)
00:DBE7  16  16   AND #$00FF
00:DBEA  16  16   STA $04
00:DBEC  16  16   INC $10
00:DBEE  16  16   LDA ($10)
00:DBF0  16  16   STA $06
00:DBF2  16  16   INC $10
00:DBF4  16  16   INC $10
00:DBF6  16  16   PHB
00:DBF7  16  16   SEP #$20
00:DBF9   8  16   LDA #$7E
00:DBFB   8  16   PHA
00:DBFC   8  16   PLB
00:DBFD   8  16   REP #$20
00:DBFF  16  16   LDA ($18)
00:DC01  16  16   AND #$00FF
00:DC04  16  16   CMP #$0087
00:DC07  16  16   BEQ $00:DC0E      ; Preserve status $87. Other rows get a zero status before their coordinates are installed.
00:DC09  16  16   LDA #$0000
00:DC0C  16  16   STA ($18)
00:DC0E  16  16   INC $18
00:DC10  16  16   LDA $06
00:DC12  16  16   STA ($18)         ; Write Y at indexed-row offset one.
00:DC14  16  16   INC $18
00:DC16  16  16   INC $18
00:DC18  16  16   TXA
00:DC19  16  16   STA ($18)         ; Write the original source pointer at indexed-row offset three.
00:DC1B  16  16   INC $18
00:DC1D  16  16   INC $18
00:DC1F  16  16   PLB
00:DC20  16  16   INC $10
00:DC22  16  16   INC $10
00:DC24  16  16   INC $10
00:DC26  16  16   LDA ($10)
00:DC28  16  16   INC $10
00:DC2A  16  16   AND #$0080        ; Bit 7 of the packed X high byte ends this column. It accounts for flag four on 11 of the 31 hints.
00:DC2D  16  16   BEQ $00:DBE3      ; A clear bit continues at the next seven-byte row.
00:DC2F  16  16   BRA $00:DBB6
```

### 00:DC31

Finish the WRAM column directory.

```asm
; Source    M   X   Instruction       Interpretation
00:DC31  16  16   SEP #$20
00:DC33   8  16   LDA #$7E
00:DC35   8  16   PHA
00:DC36   8  16   PLB
00:DC37   8  16   REP #$20
00:DC39  16  16   LDA $00
00:DC3B  16  16   LDA $18
00:DC3D  16  16   STA ($14)         ; Fill trailing entries with the final row pointer.
00:DC3F  16  16   INC $14
00:DC41  16  16   INC $14
00:DC43  16  16   INC $00
00:DC45  16  16   LDA $00
00:DC47  16  16   CMP #$0100
00:DC4A  16  16   BNE $00:DC3B
00:DC4C  16  16   PLP               ; Restore saved entry widths. The epilogue contains no width-sensitive operands.
```

### 00:DC4D

Return with the original direct page and bank.

```asm
; Source    M   X   Instruction       Interpretation
00:DC4D   8   8   PLD               ; PLD, PLB and RTS do not depend on the incoming widths.
00:DC4E   8   8   PLB
00:DC4F   8   8   RTS
```

### 00:DCE9

Select the requested camera column.

```asm
; Source    M   X   Instruction       Interpretation
00:DCE9  16  16   PHB
00:DCEA  16  16   SEP #$20
00:DCEC   8  16   LDA #$7E
00:DCEE   8  16   PHA
00:DCEF   8  16   PLB
00:DCF0   8  16   REP #$20
00:DCF2  16  16   LDA $00
00:DCF4  16  16   AND #$FFE0        ; Align X to 32 pixels.
00:DCF7  16  16   BIT #$E000
00:DCFA  16  16   BEQ $00:DCFF      ; Only unsigned coordinates below $2000 address the column map.
00:DCFC  16  16   JMP $DDB3
```

### 00:DCFF

Read consecutive start and end pointers for the column.

```asm
; Source    M   X   Instruction       Interpretation
00:DCFF  16  16   LSR A
00:DD00  16  16   LSR A
00:DD01  16  16   LSR A
00:DD02  16  16   LSR A
00:DD03  16  16   CLC
00:DD04  16  16   ADC #$F800        ; Dividing the aligned X by 16 yields a two-byte directory offset.
00:DD07  16  16   STA $10
00:DD09  16  16   LDA ($10)
00:DD0B  16  16   STA $14
00:DD0D  16  16   INC $10
00:DD0F  16  16   INC $10
00:DD11  16  16   LDA ($10)
00:DD13  16  16   STA $10
00:DD15  16  16   LDY #$0001
00:DD18  16  16   LDA $14
00:DD1A  16  16   CMP $10
00:DD1C  16  16   BNE $00:DD21      ; An empty range returns without examining any rows.
00:DD1E  16  16   JMP $DDB3
```

### 00:DD21

Locate the first Y in the exposed band.

```asm
; Source    M   X   Instruction       Interpretation
00:DD21  16  16   LDA ($14),Y
00:DD23  16  16   SEC
00:DD24  16  16   SBC $02
00:DD26  16  16   CMP $04
00:DD28  16  16   BCC $00:DD34      ; Unsigned (row Y minus band start) must be below the requested height.
00:DD2A  16  16   LDA $14
00:DD2C  16  16   CLC
00:DD2D  16  16   ADC #$0005        ; Advance by one status byte and two words.
00:DD30  16  16   STA $14
00:DD32  16  16   BRA $00:DD1A
```

### 00:DD34

Skip claimed rows and select the family allocator.

```asm
; Source    M   X   Instruction       Interpretation
00:DD34  16  16   LDA ($14)
00:DD36  16  16   AND #$00FF
00:DD39  16  16   BNE $00:DD98      ; Nonzero status advances without allocating.
00:DD3B  16  16   INY
00:DD3C  16  16   INY
00:DD3D  16  16   LDA ($14),Y       ; Read the packed source pointer at offset three.
00:DD3F  16  16   STA $18
00:DD41  16  16   PHB
00:DD42  16  16   SEP #$20
00:DD44   8  16   LDA #$29
00:DD46   8  16   PHA
00:DD47   8  16   PLB
00:DD48   8  16   REP #$20
00:DD4A  16  16   LDA ($18)
00:DD4C  16  16   AND #$000F        ; Mask the header to a family number. All 31 matching headers are $01.
00:DD4F  16  16   ASL A
00:DD50  16  16   TAX
00:DD51  16  16   JSL $00DA70       ; The allocator returns M8/X16 with Z set on success for this family.
```

### 00:DD55

Claim and populate a newly admitted marker.

```asm
; Source    M   X   Instruction       Interpretation
00:DD55   8  16   BNE $00:DD95      ; No free slot leaves the status unchanged. Continue scanning other rows.
00:DD57   8  16   SEP #$20
00:DD59   8  16   PHB
00:DD5A   8  16   LDA #$7E
00:DD5C   8  16   PHA
00:DD5D   8  16   PLB
00:DD5E   8  16   LDA #$01
00:DD60   8  16   STA ($14)         ; Mark the linked byte in bank $7E with one before restoring DB=$29.
00:DD62   8  16   PLB
00:DD63   8  16   LDY #$0001
00:DD66   8  16   LDA ($18),Y
00:DD68   8  16   INY
00:DD69   8  16   STA $0008,X       ; Copy little-endian Y from source offsets one and two.
00:DD6C   8  16   LDA ($18),Y
00:DD6E   8  16   INY
00:DD6F   8  16   STA $0009,X
00:DD72   8  16   LDA ($18),Y
00:DD74   8  16   INY
00:DD75   8  16   STA $000A,X       ; Source byte three supplies the ID in this family.
00:DD78   8  16   LDA ($18),Y
00:DD7A   8  16   INY
00:DD7B   8  16   STA $000B,X       ; The entire parameter byte at source offset four goes to +$0B. All markers use zero.
00:DD7E   8  16   LDA ($18),Y
00:DD80   8  16   INY
00:DD81   8  16   STA $0005,X
00:DD84   8  16   LDA ($18),Y
00:DD86   8  16   AND #$1F          ; Retain only the five coordinate bits of the X high byte. Neither fractional byte is overwritten.
00:DD88   8  16   STA $0006,X
00:DD8B   8  16   INC $0000,X       ; Increment the zero low byte to one. Ordinary admission alone cannot pass the restricted update gate.
00:DD8E   8  16   REP #$20
00:DD90  16  16   LDA $14
00:DD92  16  16   STA $000C,X       ; The link is the WRAM row address used by $00:DB4B on release.
```

### 00:DD95

Advance after the allocation attempt.

```asm
; Source    M   X   Instruction       Interpretation
00:DD95  16  16   REP #$20          ; A failed allocation reaches REP with M8. Success already has M16. Both restore DB=$7E.
00:DD97  16  16   PLB
00:DD98  16  16   LDA $14
00:DD9A  16  16   CLC
00:DD9B  16  16   ADC #$0005
00:DD9E  16  16   STA $14
00:DDA0  16  16   CMP $10
00:DDA2  16  16   BEQ $00:DDB3      ; Stop at the next column.
00:DDA4  16  16   LDY #$0001
00:DDA7  16  16   LDA ($14),Y
00:DDA9  16  16   SEC
00:DDAA  16  16   SBC $02
00:DDAC  16  16   CMP $04
00:DDAE  16  16   BCS $00:DDB3      ; After finding the first in-band row, stop at the first later out-of-band Y.
00:DDB0  16  16   JMP $DD34
```

### 00:DDB3

Restore the bank and return from a column scan.

```asm
; Source    M   X   Instruction       Interpretation
00:DDB3  16  16   PLB               ; No direct marker update occurs in the admission routine.
00:DDB4  16  16   RTS
```

### 01:899C

Set the independent weapon search delay.

```asm
; Source    M   X   Instruction       Interpretation
01:899C  16   8   SEP #$20          ; The weapon initialization has word A and byte indices here.
01:899E   8   8   LDA #$3C
01:89A0   8   8   STA $3B           ; Set the search counter to 60. It belongs to the weapon.
```

### 01:89B5

Select the active weapon phase.

```asm
; Source    M   X   Instruction       Interpretation
01:89B5   8   8   LDX $02
01:89B7   8   8   JSR ($89C7,X)     ; Follow only phase zero into the small-slot lookup.
```

### 01:89CF

Move before testing the search delay.

```asm
; Source    M   X   Instruction       Interpretation
01:89CF   8   8   JSL $00D9E3       ; The motion helper saves and restores status.
01:89D3   8   8   LDA $3B
01:89D5   8   8   BEQ $01:89DB      ; A zero value on entry permits the lookup. Earliest search is motion update 61.
01:89D7   8   8   DEC $3B
01:89D9   8   8   BRA $01:89FF      ; A decrement to zero still postpones the search.
```

### 01:89DB

Snapshot the first matching position.

```asm
; Source    M   X   Instruction       Interpretation
01:89DB   8   8   LDA #$3B
01:89DD   8   8   STA $0A           ; Temporarily set the cursor ID to $3B for a comparison against small-slot IDs.
01:89DF   8   8   JSL $08DEB4       ; Y returns the size in bytes of the matching address list.
01:89E3   8   8   TYA
01:89E4   8   8   BEQ $01:89FB      ; An empty result leaves phase and counter at zero for another attempt.
01:89E6   8   8   LDA #$02
01:89E8   8   8   STA $02           ; Begin pursuit phase two.
01:89EA   8   8   REP #$30
01:89EC  16  16   LDX $0000         ; Take only the first address in physical slot order. There is no nearest-target comparison.
01:89EF  16  16   LDA $0005,X
01:89F2  16  16   STA $37           ; Copy the integer X once.
01:89F4  16  16   LDA $0008,X
01:89F7  16  16   STA $39           ; Copy the integer Y without saving a parent link.
01:89F9  16  16   SEP #$30
01:89FB   8   8   LDA #$02
01:89FD   8   8   STA $0A           ; Restore weapon ID $02 on both outcomes.
01:89FF   8   8   RTS
```

### 08:DEB4

Collect matching small-slot addresses.

```asm
; Source    M   X   Instruction       Interpretation
08:DEB4   8   8   REP #$30
08:DEB6  16  16   LDY #$0000
08:DEB9  16  16   LDX #$1818
08:DEBC  16  16   LDA $0000,X
08:DEBF  16  16   BEQ $08:DEDB      ; A nonzero first word qualifies for comparison. The update gate tests only one byte.
08:DEC1  16  16   SEP #$20
08:DEC3   8  16   LDA $000A,X
08:DEC6   8  16   CMP $0A           ; Only the ID is compared. No parameter or visibility gate.
08:DEC8   8  16   REP #$20
08:DECA  16  16   BNE $08:DEDB
08:DECC  16  16   TXA
08:DECD  16  16   STA $0000,Y       ; Write a word at scratch $0000 plus Y.
08:DED0  16  16   TDC
08:DED1  16  16   STA $002C
08:DED4  16  16   CPX $002C         ; Exclude the caller from the count. The weapon is in a different pool.
08:DED7  16  16   BEQ $08:DEDB
08:DED9  16  16   INY               ; Two count bytes per accepted slot.
08:DEDA  16  16   INY
08:DEDB  16  16   TXA
08:DEDC  16  16   CLC
08:DEDD  16  16   ADC #$0020
08:DEE0  16  16   TAX
08:DEE1  16  16   CMP #$1D18
08:DEE4  16  16   BCC $08:DEBC      ; Check all 40 slots in ascending order.
08:DEE6  16  16   SEP #$30          ; Restore M8/X8. The count fits in byte Y.
08:DEE8   8   8   RTL
```

### 00:DC50

Derive newly exposed camera columns.

```asm
; Source    M   X   Instruction       Interpretation
00:DC50   8   8   PHB
00:DC51   8   8   PHD
00:DC52   8   8   PHP
00:DC53   8   8   REP #$30          ; Use D=0 and 16-bit registers for the camera calculations.
00:DC55  16  16   LDA #$0000
00:DC58  16  16   TCD
00:DC59  16  16   LDA $1E7A
00:DC5C  16  16   CMP $1E5D
00:DC5F  16  16   BMI $00:DC77      ; A negative previous-left minus current-left takes the rightward path.
00:DC61  16  16   AND #$FFE0
00:DC64  16  16   STA $00
00:DC66  16  16   LDA $1E5D
00:DC69  16  16   AND #$FFE0
00:DC6C  16  16   CMP $00
00:DC6E  16  16   BEQ $00:DCA0      ; Skip if both positions still select the same 32-pixel column.
00:DC70  16  16   LDA $1E5D
00:DC73  16  16   STA $00           ; Moving left selects the column at current left.
00:DC75  16  16   BRA $00:DC8F
```

### 00:DC77

Read the entering column and test for vertical movement.

```asm
; Source    M   X   Instruction       Interpretation
00:DC77  16  16   AND #$FFE0
00:DC7A  16  16   STA $00
00:DC7C  16  16   LDA $1E5D
00:DC7F  16  16   AND #$FFE0
00:DC82  16  16   CMP $00
00:DC84  16  16   BEQ $00:DCA0      ; No column change skips horizontal admission.
00:DC86  16  16   LDA $1E5D
00:DC89  16  16   CLC
00:DC8A  16  16   ADC #$0100        ; Moving right selects left plus 256.
00:DC8D  16  16   STA $00
00:DC8F  16  16   LDA $1E60
00:DC92  16  16   SEC
00:DC93  16  16   SBC #$0020        ; Start 32 pixels above the camera.
00:DC96  16  16   STA $02
00:DC98  16  16   LDA #$0120        ; Scan a vertical span of 288 pixels.
00:DC9B  16  16   STA $04
00:DC9D  16  16   JSR $DCE9
00:DCA0  16  16   LDA $1E60
00:DCA3  16  16   CMP $1E7C
00:DCA6  16  16   BEQ $00:DCE5      ; Unchanged Y skips the second pass.
00:DCA8  16  16   BPL $00:DCBA
00:DCAA  16  16   LDA $1E60
00:DCAD  16  16   SEC
00:DCAE  16  16   SBC #$0020        ; Upward movement requests a 32-pixel strip above the camera.
00:DCB1  16  16   STA $02
00:DCB3  16  16   LDA #$0020
00:DCB6  16  16   STA $04
00:DCB8  16  16   BRA $00:DCC8
```

### 00:DCBA

Test ten columns for a vertical strip.

```asm
; Source    M   X   Instruction       Interpretation
00:DCBA  16  16   LDA $1E60
00:DCBD  16  16   CLC
00:DCBE  16  16   ADC #$00F0        ; Downward movement requests the strip starting at top plus 240.
00:DCC1  16  16   STA $02
00:DCC3  16  16   LDA #$0020
00:DCC6  16  16   STA $04
00:DCC8  16  16   LDA $1E5D
00:DCCB  16  16   SEC
00:DCCC  16  16   SBC #$0020        ; Start one column to the left.
00:DCCF  16  16   STA $00
00:DCD1  16  16   LDA #$000A
00:DCD4  16  16   STA $06           ; Ten columns, each 32 pixels wide.
00:DCD6  16  16   JSR $DCE9
00:DCD9  16  16   LDA $00
00:DCDB  16  16   CLC
00:DCDC  16  16   ADC #$0020
00:DCDF  16  16   STA $00
00:DCE1  16  16   DEC $06
00:DCE3  16  16   BNE $00:DCD6
00:DCE5  16  16   PLP               ; Restore caller status after all requested strips.
```

### 00:DCE6

Return after the camera strip pass.

```asm
; Source    M   X   Instruction       Interpretation
00:DCE6   8   8   PLD               ; The saved direct page and bank are restored independently of the previous widths.
00:DCE7   8   8   PLB
00:DCE8   8   8   RTS
```

### 80:CF2F

Choose the restricted or ordinary small-slot pass in the object scheduler.

```asm
; Source    M   X   Instruction       Interpretation
80:CF2F   8   8   LDX $1F29
80:CF32   8   8   BEQ $80:CF39      ; A zero $1F29 selects the normal pass.
80:CF34   8   8   JSR $D02D         ; A nonzero value calls the restricted pass instead.
80:CF37   8   8   BRA $80:CF3C
```

### 80:CF39

Run the ordinary scan and continue to the controller pool.

```asm
; Source    M   X   Instruction       Interpretation
80:CF39   8   8   JSR $D008         ; Both versions of the small-slot loop finish with M8/X8.
80:CF3C   8   8   LDX $1F2A         ; The next pool has its own independent restriction byte.
80:CF3F   8   8   BEQ $80:CF46
80:CF41   8   8   JSR $D07F
80:CF44   8   8   BRA $80:CF49
```

### 80:CF46

Process the next pool and finish the scheduler.

```asm
; Source    M   X   Instruction       Interpretation
80:CF46   8   8   JSR $D05E
80:CF49   8   8   JSR $CF80         ; After the next pool, run the common tail and restore the saved status.
80:CF4C   8   8   PLD
80:CF4D   8   8   PLP
```

## Sources

- `docs/parity/x2-item-tracer/README.md`
- `docs/parity/native-code/x2/x2-item-tracer.md`
- `docs/levels/native-spatial-triggers.md`
- `XSharp/Engine/NativeItemTracer.cs`
- `XSharp/Engine/Entities/Logical/ItemTracerTarget.cs`
- `XSharp/Engine/Entities/Weapons/X2ItemTracerWeapon.cs`
- `XSharp/Engine/Entities/CameraEventSpawner.cs`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `XSharp.Tests/X2ItemTracerTests.cs`
- `XSharp.LevelSandbox/Assets/Levels/X2/01.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X2/02.xlevel`
- `XSharpShared/Engine/Players/X2/X2ItemTracerControl.cs`
- `XSharp/Engine/Entities/Entity.cs`
- `XSharp/Engine/Entities/Camera.cs`

## Open questions

- The X2 USA packed streams, 13 native event arrays and authored info_item_tracer_target origins agree. Stage counts in hexadecimal stage order are $01 (5), $02 (1), $03 (6), $05 (2), $06 (3), $07 (5), $08 (5), $0A (1), $0B (2), $0C (1). All have match zero. Of 31 packed rows, 20 carry flag zero and 11 carry flag four. The latter closes a column and never reaches +$0B.
- Stage $01 rows 23 and 24 at (1392,928) and (1393,932) share column 43. The stage $02 reference at (32,808) is row 2, source $29:DADD. A useful test would expose the pair in the same sweep after different prior slot usage, then compare the selected target with FirstItemTracerTarget. No actual mismatch was observed in play.
- With original slots enabled, CameraEventSpawner reserves the $1818 pool and applies retained fractions. NativeItemTracer.FirstItemTracerTarget filters alive, enabled markers and orders by entity Index. The ROM scans physical addresses. The two orders could diverge after slot reuse. X2ItemTracerControl floors both coordinates, preserves a chosen position and repeats after misses, consistent with the copied words and X2ItemTracerTests.
- LevelEntityLoader can reconstruct markers from native rows when native controllers are enabled, giving authored positions priority. ItemTracerTarget also supports explicit enabling and uses the engine live box via KillOnOffscreen. Custom camera sizes and generic retirement timing need separate comparison with the fixed camera test. The static occupancy predicates differ for a stale nonzero +$01 paired with zero activation. No such active marker is demonstrated.
- The HunterBaseStudio X2 runtime and shared research guides distinguish imported metadata from executed controllers. This review confirms code and data relationships only. It does not establish Studio runtime behavior or new emulator results.
