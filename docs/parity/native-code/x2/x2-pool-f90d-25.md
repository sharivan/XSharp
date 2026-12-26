# X2 — Vehicle release creates weapon $25

The X2 USA $F90D directory has no direct placement family. One verified source of weapon $25 is vehicle ID 1 at $0CC8. Stage 07 has two type 1 ID $35 events with argument $40 at ordinal 15 (824,5520) and 68 (3544,4944), each able to seed this vehicle when free. Its ordinary release checks copied input bits. Terminal release bypasses those checks when the vehicle is occupied. Both require nonzero low seven bits of $09FF. A failed weapon allocation still allows the player state changes and clears the mounted bit. A successful request links the weapon directly to $0CC8. On admission it installs a collision descriptor, clears +$30 once, and copies the owner's integer coordinates. All four nonzero phase offsets in its table share the owner check, so responses changing the weapon phase to 4, 6 or 8 do not by themselves retire it. Only a zero owner activity byte enters the local release path here. XSharp can model the two return widths and the scheduler order separately from the vehicle's countdown. Under DBR $06 two numeric cases differ sharply. Receiver selector 5 supplies zero damage but still switches the slot to phase 8 and inhibits later scans. Selector 9 supplies $7F damage, exhausting the scanned seven-bit health, switching to phase 6 and leaving +$30 unchanged.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Weapon record at $10D8 + $40 * i | +$00 | 1 | Activity byte. Free acquisition tests a zero word, then one byte is incremented to one. Positive activity skips restricted updates. | `00:DB07`, `02:A785`, `80:D0CE`, `00:DB69` |
| Weapon direct page | +$01 | 1 | Phase offset. The local path uses zero then two. The words at four, six and eight alias the same active code. | `01:A9CA`, `01:A9DB`, `00:DB69`, `08:DB82`, `08:DB31`, `08:DB13` |
| Weapon direct page | +$05 | 2 | Integer X mirrored from owner only when its activity is nonzero. | `01:A9F8`, `01:A9FB` |
| Weapon direct page | +$08 | 2 | Integer Y mirrored without fractional movement. | `01:A9FD`, `01:AA00` |
| Weapon direct page | +$0A | 1 | ID $25 in weapon directory $F90D. | `02:A78A`, `80:D100` |
| Weapon direct page | +$0C | 2 | Raw low WRAM address copied from creator D. No owner ID, generation count or role check precedes dereference. | `02:A790`, `01:A9EA`, `01:A9EC` |
| Weapon direct page | +$0E | 2 | The scheduler clears bit 7 of the low byte before dispatch. Retirement clears both bytes. | `80:D0FE`, `00:DB6D` |
| Weapon direct page | +$20 | 2 | Little-endian descriptor offset $BAB5. The indexed reads of the collision helper use the data bank. | `01:A9E4`, `08:D86D`, `08:D89B` |
| Weapon direct page | +$22 | 2 | Prior X captured by the ordinary scheduler. | `80:D0F4` |
| Weapon direct page | +$24 | 2 | Prior Y captured by the ordinary scheduler. | `80:D0F8` |
| Weapon direct page | +$2C | 2 | A further word cleared on retirement. Its live interpretation is unresolved here. | `00:DB6F` |
| Weapon direct page | +$30 | 1 | Collision eligibility latch cleared on first admission only by this handler. | `01:A9DD`, `08:D7B6`, `08:D7B9`, `08:DB23`, `08:DB93` |
| Low WRAM | $1F25 | 1 | Chooses a pass and can switch the scheduler between records. | `80:CEB0`, `80:D0AF`, `80:D0DD` |
| Vehicle at $0CC8 | +$00 | 1 | Any nonzero low byte is sufficient for the weapon to keep following. The high byte can be any phase. | `03:F5ED`, `01:A9EC`, `01:A9EF`, `02:A2B6` |
| Vehicle at $0CC8 | +$10 | 1 | Bit 6 keeps the input words live and enables the terminal path. A successful release path clears the bit regardless of allocation. | `02:A00E`, `02:A273`, `02:A429` |
| Vehicle at $0CC8 | +$35 | 1 | Thirty-count terminal delay before action four. This timer belongs to the vehicle. | `02:A282`, `02:A288` |
| Vehicle at $0CC8 | +$37 | 4 | Two copied input words. Ordinary release needs +$38 bit 3 and +$3A bit 7. | `02:A007`, `02:A00C`, `02:A3CC`, `02:A3D2` |
| Low WRAM | $09FF | 1 | The release routine requires at least one of the low seven bits. | `02:A3D6`, `02:A3D9` |
| Low WRAM | $0A34 | 2 | Receives a bounded speed magnitude even if the weapon request fails. | `02:A3FA`, `02:A402`, `02:A40A` |
| Descriptor in DBR $06 | $BAB5 | 4 | Horizontal and vertical center offsets 0, 0 followed by unsigned half extents 19 and 14. Index is weapon +$20. | `01:A9E1`, `08:D89B`, `08:D8A9`, `08:D8B4`, `08:D8BD` |
| Receiver direct page | +$28 | 1 | Response row selector multiplied by two for a little-endian displacement from DBR:$F3A4. | `08:DAB2`, `08:DAB7`, `08:DAB9`, `08:DAD4` |
| Vehicle at $0CC8 | +$3E | 2 | Two byte counters seeded to thirty. The inner one reloads from the outer count before the outer decrement. | `02:A08D`, `02:A08F`, `02:A814`, `02:A81E`, `02:A820` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F957` | `E5 F9` | `80` | `80:F9E5` | `80:D104` | Program-bank word at $F90D + 2 * $25. |
| `80:F9E6` | `CA A9 01` | encoded | `01:A9CA` | `80:F9E5` | Three-byte handler address carried by the long call. |
| `80:CEB6` | `C2 D0` | `80` | `80:D0C2` | `80:CEB5` | Restricted pass. |
| `80:CEBB` | `A0 D0` | `80` | `80:D0A0` | `80:CEBA` | Ordinary pass. |
| `80:D0AD` | `F0 D0` | `80` | `80:D0F0` | `80:D0AC` | JSR enters the full snapshot path. |
| `80:D0D1` | `FA D0` | `80` | `80:D0FA` | `80:D0D0` | JSR into the common dispatcher without saving old coordinates. |
| `01:A9CF` | `D9 A9` | `01` | `01:A9D9` | `01:A9CC` | Offset 0 initializes and immediately follows. |
| `01:A9D1` | `E8 A9` | `01` | `01:A9E8` | `01:A9CC` | Offset 2 goes directly to the common owner test. |
| `01:A9D3` | `E8 A9` | `01` | `01:A9E8` | `01:A9CC` | Offset 4 goes directly to the common owner test. |
| `01:A9D5` | `E8 A9` | `01` | `01:A9E8` | `01:A9CC` | Offset 6 goes directly to the common owner test. |
| `01:A9D7` | `E8 A9` | `01` | `01:A9E8` | `01:A9CC` | Offset 8 goes directly to the common owner test. |
| `01:A9F5` | `67 DB 00` | encoded | `00:DB67` | `01:A9F4` | Tail transfer for an inactive owner. |
| `02:A780` | `02 DB 00` | encoded | `00:DB02` | `02:A77F` | Long call to the nine-slot allocator. |
| `80:CF74` | `7B CF` | `80` | `80:CF7B` | `80:CF5C` | Vehicle ID 1 word at $CF72 + 2. |
| `80:CF7C` | `00 A0 02` | encoded | `02:A000` | `80:CF7B` | Vehicle long call. |
| `02:A025` | `2B A0` | `02` | `02:A02B` | `02:A022` | Vehicle phase zero. |
| `02:A027` | `74 A0` | `02` | `02:A074` | `02:A022` | Vehicle phase two. |
| `02:A029` | `5F A2` | `02` | `02:A25F` | `02:A022` | Vehicle phase four. |
| `02:A264` | `6A A2` | `02` | `02:A26A` | `02:A261` | Terminal action zero. |
| `02:A266` | `88 A2` | `02` | `02:A288` | `02:A261` | Terminal action two. |
| `02:A268` | `B6 A2` | `02` | `02:A2B6` | `02:A261` | Terminal action four. |
| `02:A278` | `D6 A3` | `02` | `02:A3D6` | `02:A277` | Terminal entry after the normal input checks. |
| `02:A3F6` | `7F A7` | `02` | `02:A77F` | `02:A3F5` | Common constructor for the linked weapon. |
| `01:A9E2` | `B5 BA` | `06` | `06:BAB5` | `01:A9E1` | Immediate 16-bit descriptor offset stored at +$20. Assuming DBR $06 on collision, the four bytes are 00 00 13 0E. |
| `02:A0A4` | `CA A3` | `02` | `02:A3CA` | `02:A0A3` | Ordinary vehicle release begins at the copied-input test. |
| `02:A0D1` | `A5 A6` | `02` | `02:A6A5` | `02:A0D0` | Vehicle phase change test. |
| `08:D7BC` | `65 D8 08` | encoded | `08:D865` | `08:D7BB` | Common contact routine. |
| `08:D7C2` | `9B DA` | `08` | `08:DA9B` | `08:D7C1` | Receiver-side response dispatch on contact. |
| `80:CE9D` | `4F CF` | `80` | `80:CF4F` | `80:CE9C` | Normal fixed vehicle dispatch. |
| `80:CEFC` | `C2 D0` | `80` | `80:D0C2` | `80:CEFB` | Late restricted pass. |
| `80:CF01` | `A0 D0` | `80` | `80:D0A0` | `80:CF00` | Late ordinary pass. |
| `02:A0DA` | `10 A8` | `02` | `02:A810` | `02:A0D9` | Phase two terminal countdown. |
| `08:DB79` | `7D DB` | `08` | `08:DB7D` | `08:DADF` | The $80 control response masks to offset zero. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:CEB0

Choose which weapon pass to run.

```asm
; Source    M   X   Instruction       Interpretation
80:CEB0   8   8   LDA $1F25         ; Read the restriction byte.
80:CEB3   8   8   BEQ $80:CEBA      ; If zero, run the ordinary pass.
80:CEB5   8   8   JSR $D0C2         ; Otherwise run the restricted pass.
80:CEB8   8   8   BRA $80:CEBD
```

### 80:CEBA

Ordinary pool entry.

```asm
; Source    M   X   Instruction       Interpretation
80:CEBA   8   8   JSR $D0A0         ; Normal pass enters with byte registers.
```

### 80:D0A0

Nine direct pages in the ordinary weapon loop.

```asm
; Source    M   X   Instruction       Interpretation
80:D0A0   8   8   REP #$20
80:D0A2  16   8   LDA #$10D8        ; Start at $10D8.
80:D0A5  16   8   TCD
80:D0A6  16   8   SEP #$30          ; Ensure byte A and byte indices on each admission.
80:D0A8   8   8   LDA $00
80:D0AA   8   8   BEQ $80:D0AF      ; A zero activity byte skips the call.
80:D0AC   8   8   JSR $D0F0         ; Enter through the snapshot routine for each nonzero slot.
80:D0AF   8   8   LDA $1F25         ; A is eight bits after either $25 return. Index width can vary until the next SEP.
80:D0B2   8   8   BNE $80:D0DD      ; A newly set restriction reroutes the stride decision.
80:D0B4   8   8   REP #$21
80:D0B6  16   8   TDC
80:D0B7  16   8   ADC #$0040        ; Each stride is $40.
80:D0BA  16   8   CMP #$1318        ; Stop before $1318. Last base is $12D8.
80:D0BD  16   8   BCC $80:D0A5
80:D0BF  16   8   SEP #$30          ; Return with byte widths.
80:D0C1   8   8   RTS
```

### 80:D0C2

Restricted pass admission.

```asm
; Source    M   X   Instruction       Interpretation
80:D0C2   8   8   REP #$20
80:D0C4  16   8   LDA #$10D8
80:D0C7  16   8   TCD
80:D0C8  16   8   SEP #$30          ; Reset both widths for the slot.
80:D0CA   8   8   LDA $00
80:D0CC   8   8   BEQ $80:D0DD      ; Zero activity skips the slot.
80:D0CE   8   8   BPL $80:D0D5      ; Positive activity bypasses the update. Bit 7 is needed to keep updating.
80:D0D0   8   8   JSR $D0FA         ; Skip the coordinate snapshots and enter at the presentation-bit reset.
80:D0D3   8   8   BRA $80:D0DD      ; Shown with X8 for the live-owner case. An inactive owner returns X16 before this width-independent branch.
```

### 80:D0D5

Restricted positive-status path.

```asm
; Source    M   X   Instruction       Interpretation
80:D0D5   8   8   LDA $0E
80:D0D7   8   8   BPL $80:D0DD      ; Only an existing negative presentation byte admits the side call.
80:D0D9   8   8   JSL $00D859
```

### 80:D0DD

Recheck pass restrictions and stride.

```asm
; Source    M   X   Instruction       Interpretation
80:D0DD   8   8   LDA $1F25         ; Either index width is safe until the next SEP. A is eight bits on both weapon $25 exits.
80:D0E0   8   8   BEQ $80:D0AF      ; A clear restriction rejoins the ordinary pass at its stride gate.
80:D0E2   8   8   REP #$21
80:D0E4  16   8   TDC
80:D0E5  16   8   ADC #$0040        ; Advance by one record.
80:D0E8  16   8   CMP #$1318
80:D0EB  16   8   BCC $80:D0C7      ; Loop only below the same bound.
80:D0ED  16   8   SEP #$30
80:D0EF   8   8   RTS
```

### 80:D0F0

Snapshot previous positions when admitted normally, then dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D0F0   8   8   REP #$20
80:D0F2  16   8   LDA $05
80:D0F4  16   8   STA $22           ; Save integer X before the controller changes it.
80:D0F6  16   8   LDA $08
80:D0F8  16   8   STA $24           ; Do the same for Y.
80:D0FA  16   8   SEP #$20          ; Also the restricted entry with A already narrow. Both routes reach the following TRB in byte mode.
80:D0FC   8   8   LDA #$80
80:D0FE   8   8   TRB $0E           ; Remove bit 7 only.
80:D100   8   8   LDA $0A           ; Use the weapon ID, independent of stage placement families.
80:D102   8   8   ASL A
80:D103   8   8   TAX
80:D104   8   8   JMP ($F90D,X)     ; The byte ID doubles to an even index. The table and the veneer share program bank $80.
```

### 80:F9E5

Weapon directory ID $25 veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:F9E5   8   8   JSL $01A9CA       ; Pass the current weapon DP through to bank $01.
80:F9E9   8   8   RTS               ; Shown for the live-owner return. The inactive-owner path returns M8/X16 here. RTS is width independent.
```

### 01:A9CA

Weapon $25 phase selection.

```asm
; Source    M   X   Instruction       Interpretation
01:A9CA   8   8   LDX $01           ; Use +$01 directly as a byte displacement. No shift and no bounds test.
01:A9CC   8   8   JMP ($A9CF,X)     ; Jump via the five adjacent bank $01 words.
```

### 01:A9D9

First admission installs the descriptor and falls through.

```asm
; Source    M   X   Instruction       Interpretation
01:A9D9   8   8   LDA #$02
01:A9DB   8   8   STA $01           ; Select phase two for the next update.
01:A9DD   8   8   STZ $30           ; Clear the one-byte collision latch once, at initialization.
01:A9DF   8   8   REP #$20
01:A9E1  16   8   LDA #$BAB5        ; Load a 16-bit descriptor offset. The bank must be supplied at consumption.
01:A9E4  16   8   STA $20           ; Install the candidate descriptor before checking the linked owner.
01:A9E6  16   8   SEP #$20          ; The next instruction immediately widens both registers.
```

### 01:A9E8

Every admitted phase checks the owner.

```asm
; Source    M   X   Instruction       Interpretation
01:A9E8   8   8   REP #$30          ; Widen A and the index registers.
01:A9EA  16  16   LDX $0C           ; Load a raw record address from +$0C.
01:A9EC  16  16   LDA $0000,X       ; Read a word from owner +$00.
01:A9EF  16  16   AND #$00FF        ; Ignore phase in its high byte. Only activity in the low byte matters.
01:A9F2  16  16   BNE $01:A9F8      ; Any nonzero activity, including a negative byte, permits the copies.
01:A9F4  16  16   JML $00DB67       ; Tail-release immediately with both widths wide. No final coordinate copy.
```

### 01:A9F8

Copy integer position from a live owner.

```asm
; Source    M   X   Instruction       Interpretation
01:A9F8  16  16   LDA $0005,X       ; Read owner integer X without its fraction.
01:A9FB  16  16   STA $05           ; Overwrite weapon integer X.
01:A9FD  16  16   LDA $0008,X       ; Read integer Y through the same link.
01:AA00  16  16   STA $08           ; Overwrite weapon integer Y without touching the fraction.
01:AA02  16  16   SEP #$30          ; Restore M8/X8 on success.
01:AA04   8   8   RTL               ; No local animation step, countdown or camera cull on this path.
```

### 00:DB67

Retire weapon on zero owner activity.

```asm
; Source    M   X   Instruction       Interpretation
00:DB67  16  16   REP #$20
00:DB69  16  16   STZ $00           ; Clear activity and phase together.
00:DB6B  16  16   STZ $02           ; Clear the next two state bytes.
00:DB6D  16  16   STZ $0E           ; Clear the presentation pair.
00:DB6F  16  16   STZ $2C           ; Clear a further word. The owner pointer and descriptor are outside these four stores.
00:DB71  16  16   SEP #$20          ; Restore only accumulator width.
00:DB73   8  16   RTL               ; Return M8/X16 to the shared RTS.
```

### 02:A77F

Vehicle requests one weapon slot.

```asm
; Source    M   X   Instruction       Interpretation
02:A77F   8   8   JSL $00DB02       ; First free header word in the $10D8 pool. Both outcomes leave X wide.
```

### 02:A783

Activate a linked weapon on success only.

```asm
; Source    M   X   Instruction       Interpretation
02:A783   8  16   BNE $02:A793      ; A nonzero result skips every candidate store.
02:A785   8  16   INC $0000,X       ; Increment a zero header low byte to one. The high byte is still zero.
02:A788   8  16   LDA #$25
02:A78A   8  16   STA $000A,X       ; Write ID $25 in the weapon pool.
02:A78D   8  16   REP #$20
02:A78F  16  16   TDC               ; Capture the current direct page, using word A.
02:A790  16  16   STA $000C,X       ; The slot receives the vehicle address. Coordinates wait for handler admission.
02:A793  16  16   SEP #$30          ; Restore byte widths after either outcome.
02:A795   8   8   RTS
```

### 00:DB02

Weapon slot search.

```asm
; Source    M   X   Instruction       Interpretation
00:DB02   8   8   REP #$30
00:DB04  16  16   LDX #$10D8
00:DB07  16  16   LDA $0000,X       ; Test the full header word rather than only the activity byte.
00:DB0A  16  16   BEQ $00:DAFF      ; A free record branches to common success.
00:DB0C  16  16   TXA
00:DB0D  16  16   CLC
00:DB0E  16  16   ADC #$0040        ; Stride is $40.
00:DB11  16  16   TAX
00:DB12  16  16   CPX #$1318        ; $1318 is the exclusive bound and the final failure index.
00:DB15  16  16   BCC $00:DB07
00:DB17  16  16   SEP #$20
00:DB19   8  16   LDA #$01          ; Return nonzero with byte A and word X.
00:DB1B   8  16   RTL
```

### 00:DAFF

Successful allocation.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set M and Z while leaving X wide. X indexes the selected record.
00:DB01   8  16   RTL
```

### 03:F5E8

Stage event producing the linked owner.

```asm
; Source    M   X   Instruction       Interpretation
03:F5E8   8   8   LDA $0CC8         ; Stage 07 type 1 ID $35 has two placements. Both test this fixed vehicle slot.
03:F5EB   8   8   BNE $03:F611      ; Occupied slots skip initialization and still release the event.
03:F5ED   8   8   INC $0CC8
03:F5F0   8   8   LDA #$01
03:F5F2   8   8   STA $0CD2         ; Select vehicle ID 1.
03:F5F5   8   8   STZ $0CC9         ; Clear phase, action and substate.
03:F5F8   8   8   STZ $0CCA
03:F5FB   8   8   STZ $0CCB
03:F5FE   8   8   LDA $0B
03:F600   8   8   STA $0CFB         ; Inherit the event argument as vehicle +$33.
03:F603   8   8   REP #$20
03:F605  16   8   LDA $05
03:F607  16   8   STA $0CCD         ; Seed vehicle X and Y from the event.
03:F60A  16   8   LDA $08
03:F60C  16   8   STA $0CD0
03:F60F  16   8   SEP #$20
03:F611   8   8   JML $00DB4B       ; The vehicle outlives the event record.
```

### 80:CF54

Fixed vehicle dispatch after admission.

```asm
; Source    M   X   Instruction       Interpretation
80:CF54   8   8   PEA $0CC8         ; Install the single $0CC8 record as direct page.
80:CF57   8   8   PLD
80:CF58   8   8   LDA $0A           ; Read vehicle ID one and double it.
80:CF5A   8   8   ASL A
80:CF5B   8   8   TAX
80:CF5C   8   8   JSR ($CF72,X)     ; Select a program-bank vehicle bridge, independent of the weapon directory.
80:CF5F   8   8   RTS
```

### 80:CF7B

Vehicle ID 1 veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:CF7B   8   8   JSL $02A000       ; Pass the vehicle direct page to bank $02.
80:CF7F   8   8   RTS               ; Return to the scheduler.
```

### 02:A000

Vehicle input and phase dispatch.

```asm
; Source    M   X   Instruction       Interpretation
02:A000   8   8   REP #$20
02:A002  16   8   SEP #$10
02:A004  16   8   LDA $0A0E         ; Copy the word at $0A0E to +$37. Its high byte supplies the first ordinary release test.
02:A007  16   8   STA $37
02:A009  16   8   LDA $0A12         ; Copy a second word from $0A12 to +$39.
02:A00C  16   8   STA $39
02:A00E  16   8   BIT $0F           ; With A wide, V comes from bit 6 of +$10, the high byte of the tested word.
02:A010  16   8   BVS $02:A016
02:A012  16   8   STZ $37           ; Clear both copied words unless that bit is set.
02:A014  16   8   STZ $39
02:A016  16   8   LDA $05
02:A018  16   8   STA $22
02:A01A  16   8   LDA $08
02:A01C  16   8   STA $24
02:A01E  16   8   SEP #$20
02:A020   8   8   LDX $01           ; Select the normal or terminal phase using an unscaled byte.
02:A022   8   8   JMP ($A025,X)     ; Bank $02 supplies the vehicle phase words.
```

### 02:A25F

Vehicle terminal phase.

```asm
; Source    M   X   Instruction       Interpretation
02:A25F   8   8   LDX $02           ; Use an unscaled action byte.
02:A261   8   8   JMP ($A264,X)     ; Three near targets select setup, countdown and local release.
```

### 02:A26A

Terminal release bypasses the two input checks.

```asm
; Source    M   X   Instruction       Interpretation
02:A26A   8   8   LDA #$02
02:A26C   8   8   STA $02           ; Select action two before requesting any weapon.
02:A26E   8   8   STZ $0E           ; Clear vehicle presentation independently of activity.
02:A270   8   8   JSR $A6B2         ; Request type 1 $2B slots before testing bit 6. The two loops end at $02:A719 with byte widths restored.
02:A273   8   8   BIT $10
02:A275   8   8   BVC $02:A27A      ; Bit 6 clear skips the shared release routine.
02:A277   8   8   JSR $A3D6         ; Direct entry starts at the $09FF test, bypassing the two input tests.
02:A27A   8   8   LDA #$29
02:A27C   8   8   JSL $00851E
02:A280   8   8   LDA #$1E
02:A282   8   8   STA $35           ; Initialize a count of thirty independently of the allocation result.
02:A284   8   8   JML $08DF87       ; Tail transfer after the request.
```

### 02:A288

Vehicle terminal countdown.

```asm
; Source    M   X   Instruction       Interpretation
02:A288   8   8   DEC $35           ; Decrement once per visit.
02:A28A   8   8   BNE $02:A290      ; A nonzero result leaves action two in place.
02:A28C   8   8   LDA #$04
02:A28E   8   8   STA $02           ; On the thirtieth decrement select action four. Finish this visit through the same tail.
02:A290   8   8   REP #$20
02:A292  16   8   LDA #$FFF0
02:A295  16   8   STA $0000
02:A298  16   8   LDA #$FFF0
02:A29B  16   8   STA $0002
02:A29E  16   8   LDA #$000F
02:A2A1  16   8   STA $0004
02:A2A4  16   8   LDA #$000F
02:A2A7  16   8   STA $0006
02:A2AA  16   8   LDA #$0003
02:A2AD  16   8   STA $0008
02:A2B0  16   8   SEP #$20
02:A2B2   8   8   JML $08E10B       ; Transfer to the common service on both zero and nonzero results.
```

### 02:A2B6

Clear the vehicle activity on the following terminal visit.

```asm
; Source    M   X   Instruction       Interpretation
02:A2B6   8   8   JML $00DB5C       ; The weapon sees the cleared activity on its next admitted check.
```

### 02:A3CA

Ordinary release requires both copied input bits.

```asm
; Source    M   X   Instruction       Interpretation
02:A3CA   8   8   LDA $38
02:A3CC   8   8   BIT #$08          ; Require bit 3 in the high byte copied from $0A0E.
02:A3CE   8   8   BEQ $02:A42B      ; A missing bit takes the common RTS without a request.
02:A3D0   8   8   LDA $3A
02:A3D2   8   8   BIT #$80          ; Require bit 7 in the high byte copied from $0A12.
02:A3D4   8   8   BEQ $02:A42B      ; The terminal caller enters after these two gates.
```

### 02:A3D6

Shared release path, including the unsuccessful allocation case.

```asm
; Source    M   X   Instruction       Interpretation
02:A3D6   8   8   LDA $09FF
02:A3D9   8   8   AND #$7F          ; Ignore bit 7 of $09FF.
02:A3DB   8   8   BEQ $02:A42B      ; Zero in the remaining seven bits suppresses the entire release path.
02:A3DD   8   8   LDA #$86
02:A3DF   8   8   STA $0A7B         ; Begin updating player state before attempting allocation.
02:A3E2   8   8   LDA #$80
02:A3E4   8   8   TRB $0A7D
02:A3E7   8   8   STZ $0A08
02:A3EA   8   8   STZ $0A3C
02:A3ED   8   8   STZ $0A54
02:A3F0   8   8   LDA #$01
02:A3F2   8   8   STA $09E6         ; Store one in $09E6.
02:A3F5   8   8   JSR $A77F         ; Request the linked weapon. No success branch follows this call.
02:A3F8   8   8   REP #$30
02:A3FA  16  16   LDA $1A
02:A3FC  16  16   BPL $02:A402      ; Keep nonnegative values and negate negative ones as words.
02:A3FE  16  16   EOR #$FFFF
02:A401  16  16   INC A
02:A402  16  16   CMP #$0178        ; Unsigned lower bound on the speed magnitude.
02:A405  16  16   BCS $02:A40A
02:A407  16  16   LDA #$0178
02:A40A  16  16   STA $0A34         ; Store max(abs16(vehicle +$1A), $0178).
02:A40D  16  16   STZ $09F2
02:A410  16  16   STZ $09F2         ; The ROM clears the same word twice.
02:A413  16  16   LDA #$0553
02:A416  16  16   STA $09F4
02:A419  16  16   LDA #$A153
02:A41C  16  16   STA $09F8         ; Both wide player-state stores also occur on allocator exhaustion.
02:A41F  16  16   SEP #$30
02:A421   8   8   STZ $09F7
02:A424   8   8   LDA #$40
02:A426   8   8   STA $09F6
02:A429   8   8   TRB $10           ; Clear vehicle bit 6 after the request, on success or failure.
02:A42B   8   8   RTS               ; The failed input and health gates also return here.
```

### 80:CF4F

Only active vehicles use the normal vehicle directory.

```asm
; Source    M   X   Instruction       Interpretation
80:CF4F   8   8   LDA $0CC8
80:CF52   8   8   BEQ $80:CF5F      ; Inactive slots return at $80:CF5F.
```

### 02:A074

Vehicle phase two checks its range first.

```asm
; Source    M   X   Instruction       Interpretation
02:A074   8   8   JSR $A4A9
02:A077   8   8   BCC $02:A07D      ; Carry clear retains the vehicle and admits the ordinary logic.
02:A079   8   8   JML $00DB5C       ; An out-of-range vehicle can release before requesting a weapon.
```

### 02:A0A3

Ordinary vehicle release precedes the motion action.

```asm
; Source    M   X   Instruction       Interpretation
02:A0A3   8   8   JSR $A3CA         ; Test both copied input conditions before entering the common release code.
02:A0A6   8   8   LDA $2B           ; Motion processing resumes even on failed allocation.
02:A0A8   8   8   ORA $2C
02:A0AA   8   8   STA $19
```

### 02:A0D0

Vehicle terminal condition check.

```asm
; Source    M   X   Instruction       Interpretation
02:A0D0   8   8   JSR $A6A5         ; Call the condition that tests bits 0 and 1.
```

### 02:A6A5

One source of terminal phase four.

```asm
; Source    M   X   Instruction       Interpretation
02:A6A5   8   8   LDA $19
02:A6A7   8   8   BIT #$03          ; Test the low two bits of +$19.
02:A6A9   8   8   BEQ $02:A6B1      ; If neither is set, keep the previous phase.
02:A6AB   8   8   LDA #$04
02:A6AD   8   8   STA $01           ; Select terminal phase four and reset action.
02:A6AF   8   8   STZ $02
02:A6B1   8   8   RTS
```

### 08:D79A

Example receiver-side scan of the weapon pool.

```asm
; Source    M   X   Instruction       Interpretation
08:D79A   8   8   REP #$50
08:D79C   8  16   LDA $27
08:D79E   8  16   AND #$7F          ; Strip the previous high flag from receiver +$27.
08:D7A0   8  16   STA $27
08:D7A2   8  16   BEQ $08:D7D0      ; No remaining value skips the scan.
08:D7A4   8  16   LDA $30
08:D7A6   8  16   BNE $08:D7D0      ; The receiver also needs zero +$30.
08:D7A8   8  16   LDA $0E
08:D7AA   8  16   BEQ $08:D7D0      ; Zero receiver presentation exits early.
08:D7AC   8  16   LDX #$10D8
08:D7AF   8  16   SEP #$20
08:D7B1   8  16   LDA $0000,X       ; The candidate needs a nonzero activity byte.
08:D7B4   8  16   BEQ $08:D7C4
08:D7B6   8  16   LDA $0030,X       ; A latched candidate is skipped independently of phase.
08:D7B9   8  16   BNE $08:D7C4
08:D7BB   8  16   JSL $08D865       ; Compare the two descriptors with X addressing the potential weapon.
08:D7BF   8  16   BCC $08:D7C4      ; Carry clear means continue the scan.
08:D7C1   8  16   JMP $DA9B         ; Carry set routes this slot to the response table.
```

### 08:D7C4

Failed contact or rejected candidate.

```asm
; Source    M   X   Instruction       Interpretation
08:D7C4   8  16   REP #$21
08:D7C6  16  16   TXA
08:D7C7  16  16   ADC #$0040        ; Advance by the weapon stride.
08:D7CA  16  16   TAX
08:D7CB  16  16   CMP #$1318        ; End at the same exclusive limit.
08:D7CE  16  16   BCC $08:D7AF
08:D7D0  16  16   SEP #$30          ; Return byte widths and zero when no contact wins.
08:D7D2   8   8   LDA #$00
08:D7D4   8   8   RTL
```

### 08:D865

Collision helper checks the receiver first.

```asm
; Source    M   X   Instruction       Interpretation
08:D865   8  16   PHY
08:D866   8  16   LDY $20           ; No receiver descriptor returns carry clear.
08:D868   8  16   BNE $08:D86D      ; Otherwise check the candidate.
08:D86A   8  16   PLY
08:D86B   8  16   CLC
08:D86C   8  16   RTL
```

### 08:D86D

Candidate descriptor gate.

```asm
; Source    M   X   Instruction       Interpretation
08:D86D   8  16   LDY $0020,X       ; For initialized weapon $25 this is $BAB5.
08:D870   8  16   BNE $08:D875      ; Reject zero. A nonzero offset admits the geometry test.
08:D872   8  16   PLY
08:D873   8  16   CLC
08:D874   8  16   RTL
```

### 08:D875

Resolve the descriptor through the current data bank.

```asm
; Source    M   X   Instruction       Interpretation
08:D875   8  16   REP #$20
08:D877  16  16   PHX
08:D878  16  16   LDA $0005,X       ; Read the weapon position most recently copied from the owner.
08:D87B  16  16   STA $0004
08:D87E  16  16   LDA $0008,X
08:D881  16  16   STA $0006
08:D884  16  16   LDA $05
08:D886  16  16   STA $000C
08:D889  16  16   LDA $08
08:D88B  16  16   STA $000E
08:D88E  16  16   SEP #$20
08:D890   8  16   LDA $0011,X
08:D893   8  16   STA $0008
08:D896   8  16   LDA $11
08:D898   8  16   STA $0009
08:D89B   8  16   LDY $0020,X       ; Use candidate +$20 as the Y index.
08:D89E   8  16   LDX $20
08:D8A0   8  16   PHD
08:D8A1   8  16   PEA $0000
08:D8A4   8  16   PLD               ; D becomes zero for scratch. DBR still governs indexed descriptor reads.
08:D8A5   8  16   LDA $0002,X
08:D8A8   8  16   CLC
08:D8A9   8  16   ADC $0002,Y       ; Candidate byte two adds $13 to the horizontal half extent under DBR $06.
08:D8AC   8  16   STA $00
08:D8AE   8  16   STZ $01
08:D8B0   8  16   LDA $0003,X
08:D8B3   8  16   CLC
08:D8B4   8  16   ADC $0003,Y       ; Candidate byte three contributes $0E vertically.
08:D8B7   8  16   STA $02
08:D8B9   8  16   STZ $03
08:D8BB   8  16   REP #$21
08:D8BD  16  16   LDA $0000,Y       ; Load the candidate offset bytes. Both are zero for this descriptor under DBR $06.
```

### 80:CE92

Vehicle updates precede weapon scans.

```asm
; Source    M   X   Instruction       Interpretation
80:CE92   8   8   LDX $1F27
80:CE95   8   8   BEQ $80:CE9C      ; Zero $1F27 admits the normal vehicle dispatch.
80:CE97   8   8   JSR $CF60         ; Otherwise use the vehicle presentation route.
80:CE9A   8   8   BRA $80:CE9F
```

### 80:CE9C

Ordinary scheduler and early weapon window.

```asm
; Source    M   X   Instruction       Interpretation
80:CE9C   8   8   JSR $CF4F         ; The vehicle can allocate the linked slot here.
80:CE9F   8   8   LDX $1F24
80:CEA2   8   8   BNE $80:CEA8      ; Skip the intervening player service if restricted.
80:CEA4   8   8   JSL $089428
80:CEA8   8   8   STZ $0A04
80:CEAB   8   8   LDA $1F35         ; The early weapon window requires $1F35 zero.
80:CEAE   8   8   BNE $80:CECA      ; Nonzero skips this window. The scheduler tests the opposite condition later.
```

### 80:CEF1

Late weapon window.

```asm
; Source    M   X   Instruction       Interpretation
80:CEF1   8   8   LDA $1F35
80:CEF4   8   8   BEQ $80:CF10      ; Zero bypasses the later window.
80:CEF6   8   8   LDA $1F25         ; Choose restricted or ordinary admission again.
80:CEF9   8   8   BEQ $80:CF00
80:CEFB   8   8   JSR $D0C2         ; Restricted pass in the late window.
80:CEFE   8   8   BRA $80:CF03
```

### 80:CF00

Late ordinary pass.

```asm
; Source    M   X   Instruction       Interpretation
80:CF00   8   8   JSR $D0A0         ; Call the same $10D8 loop.
```

### 02:A07D

Vehicle phase two reaches the release tests.

```asm
; Source    M   X   Instruction       Interpretation
02:A07D   8   8   LDA $7F8323
02:A081   8   8   STA $11
02:A083   8   8   LDA $27
02:A085   8   8   BPL $02:A0A0      ; A nonnegative status reaches the pre-release helper immediately.
02:A087   8   8   CMP #$80
02:A089   8   8   BNE $02:A093
02:A08B   8   8   LDA #$1E
02:A08D   8   8   STA $3F           ; Status $80 seeds two counters with thirty.
02:A08F   8   8   STA $3E
02:A091   8   8   STZ $26
02:A093   8   8   LDA #$0E
02:A095   8   8   TRB $11
02:A097   8   8   LDA #$0D
02:A099   8   8   JSL $008549
02:A09D   8   8   JSR $A7C1
02:A0A0   8   8   JSR $A305         ; The ordinary release call follows this helper.
```

### 02:A810

Second path into terminal phase four.

```asm
; Source    M   X   Instruction       Interpretation
02:A810   8   8   LDA $3E
02:A812   8   8   BEQ $02:A82A      ; A zero inner count disables this path.
02:A814   8   8   DEC $3E
02:A816   8   8   BNE $02:A82A      ; Wait until decrement reaches zero.
02:A818   8   8   LDA #$0E
02:A81A   8   8   TRB $11
02:A81C   8   8   LDA $3F
02:A81E   8   8   STA $3E           ; Reload from the current outer count before decrementing it.
02:A820   8   8   DEC $3F
02:A822   8   8   BNE $02:A82A      ; With both initialized to thirty, intervals are 30, 30, 29 down through 2. This totals 494 visits without interruption or reseeding.
02:A824   8   8   LDA #$04
02:A826   8   8   STA $01           ; On the last decrement schedule phase four and action zero.
02:A828   8   8   STZ $02
02:A82A   8   8   RTS
```

### 02:A0D9

Vehicle nested counter call.

```asm
; Source    M   X   Instruction       Interpretation
02:A0D9   8   8   JSR $A810         ; Run the paired countdown before presentation.
```

### 00:8038

Evidence for the usual data bank.

```asm
; Source    M   X   Instruction       Interpretation
00:8038   8   8   LDA #$06          ; Reset path selects $06.
00:803A   8   8   PHA
00:803B   8   8   PLB               ; PLB installs it. This is separate from the program bank of the jumps.
```

### 08:D958

Common collision return.

```asm
; Source    M   X   Instruction       Interpretation
08:D958  16  16   SEP #$20          ; Byte A and word indexes on return, preserving overlap carry.
08:D95A   8  16   PLD
08:D95B   8  16   PLX               ; Restore the candidate slot address.
08:D95C   8  16   PLY
08:D95D   8  16   RTL
```

### 08:DA9B

Read the weapon column in the receiver response table.

```asm
; Source    M   X   Instruction       Interpretation
08:DA9B   8  16   REP #$20
08:DA9D  16  16   STX $1F30
08:DAA0  16  16   LDA $000A,X
08:DAA3  16  16   AND #$00FF        ; Use only the weapon ID, here $25.
08:DAA6  16  16   STA $0000
08:DAA9  16  16   CMP #$0007
08:DAAC  16  16   BNE $08:DAB2      ; Bypass the $07-specific link write.
08:DAAE  16  16   TDC
08:DAAF  16  16   STA $0038,X
08:DAB2  16  16   LDA $28
08:DAB4  16  16   AND #$00FF
08:DAB7  16  16   ASL A
08:DAB8  16  16   TAY
08:DAB9  16  16   LDA $F3A4,Y       ; Fetch a row displacement indexed by twice receiver +$28.
08:DABC  16  16   CLC
08:DABD  16  16   ADC $0000         ; Add column $25 to the displacement.
08:DAC0  16  16   TAY
08:DAC1  16  16   SEP #$20
08:DAC3   8  16   STZ $0005
08:DAC6   8  16   LDA $0000
08:DAC9   8  16   STA $1F2F
08:DACC   8  16   LDA #$01
08:DACE   8  16   STA $0004
08:DAD1   8  16   LDA #$00
08:DAD3   8  16   XBA
08:DAD4   8  16   LDA $F3A4,Y       ; Under DBR $06, selectors 0, 5 and 9 give bytes $80, $00 and $7F at $06:F47B, $06:F455 and $06:F585.
08:DAD7   8  16   BPL $08:DAE7      ; Nonnegative cells select the arithmetic path.
08:DAD9   8  16   STX $0000
08:DADC   8  16   AND #$7F
08:DADE   8  16   TAX
08:DADF   8  16   JSR ($DB79,X)     ; The $80 case uses entry zero in the program-bank control table.
08:DAE2   8  16   LDX $0000
08:DAE5   8  16   BRA $08:DB38
```

### 08:DAE7

Numeric response with health remaining.

```asm
; Source    M   X   Instruction       Interpretation
08:DAE7   8  16   BNE $08:DAEC
08:DAE9   8  16   STZ $0004         ; Zero changes the reported result, but still reaches the weapon state writes.
08:DAEC   8  16   LDA $1F2F
08:DAEF   8  16   CMP #$19
08:DAF1   8  16   BEQ $08:DAF7
08:DAF3   8  16   CMP #$1A
08:DAF5   8  16   BNE $08:DAFD
08:DAF7   8  16   LDA #$34
08:DAF9   8  16   JSL $00851E
08:DAFD   8  16   LDA $27
08:DAFF   8  16   AND #$7F
08:DB01   8  16   SEC
08:DB02   8  16   SBC $F3A4,Y       ; Subtract the cell from positive seven-bit health.
08:DB05   8  16   BMI $08:DB28      ; A negative or zero result reaches the lethal case.
08:DB07   8  16   BEQ $08:DB28
08:DB09   8  16   STA $27
08:DB0B   8  16   LDA #$20
08:DB0D   8  16   JSL $00851E
08:DB11   8  16   LDA #$08
08:DB13   8  16   STA $0001,X       ; State 8 rejoins the same owner check as phase 2.
08:DB16   8  16   STZ $0002,X
08:DB19   8  16   STZ $0003,X
08:DB1C   8  16   LDA $000A,X
08:DB1F   8  16   CMP #$0F
08:DB21   8  16   BEQ $08:DB34
08:DB23   8  16   INC $0030,X       ; ID $25 has no exemption. Future scans skip this slot while the latch stays nonzero.
08:DB26   8  16   BRA $08:DB34
```

### 08:DB28

Numeric response exhausting health.

```asm
; Source    M   X   Instruction       Interpretation
08:DB28   8  16   STZ $27           ; Clear remaining health.
08:DB2A   8  16   LDA #$FF
08:DB2C   8  16   STA $0004
08:DB2F   8  16   LDA #$06
08:DB31   8  16   STA $0001,X       ; Set weapon phase 6 without incrementing +$30.
08:DB34   8  16   LDA #$80
08:DB36   8  16   TSB $27           ; Both numeric outcomes set the high flag on the receiver.
```

### 08:DB7D

Control byte $80 response.

```asm
; Source    M   X   Instruction       Interpretation
08:DB7D   8  16   LDX $0000         ; Recover the weapon address.
08:DB80   8  16   LDA #$04
08:DB82   8  16   STA $0001,X       ; Set phase 4, also an alias.
08:DB85   8  16   STZ $0002,X
08:DB88   8  16   LDA $000A,X
08:DB8B   8  16   CMP #$04
08:DB8D   8  16   BEQ $08:DB96
08:DB8F   8  16   CMP #$0F
08:DB91   8  16   BEQ $08:DB96
08:DB93   8  16   INC $0030,X       ; Neither exemption applies to ID $25, so this path also inhibits further scans.
```

## Sources

- `docs/parity/native-code/x2/x2-weapon-slots.md`
- `docs/parity/native-code/x2/x2-item-tracer.md`
- `docs/parity/native-code/x2/x2-service-08d865.md`
- `docs/parity/native-code/x2/x2-boss-damage.md`
- `docs/parity/native-code/x2/x2-boot-scheduler.md`
- `XSharp.LevelSandbox/Assets/Levels/X2/07.xlevel`
- `MegaEDXCore/Research/mmx2-usa-runtime.json`

## Open questions

- No emulator observation confirms input timing, slot reuse, or the result of a specific collision. A reused $0CC8 with a nonzero entry byte is accepted, regardless of its ID. No generation check or independent lifetime limit is visible here.
- DBR $06 for the collision descriptor and response rows follows the reset setup and existing X2 collision studies. The indexed reads depend on the actual data bank, whose value was not proven across every intervening call.
- Phase offsets 4, 6 and 8 are confirmed aliases. Their generic writers do not guarantee that a given receiver or stage can produce every response. The two direct events belong to the owner chain only.
