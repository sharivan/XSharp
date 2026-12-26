# X2 — Vehicle contact clears an eight-cell strip

X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. The sole type 3 ID $4F tuple in the thirteen stage streams is (stage $06, event 17, ID $4F, parameter $00, X 1472, Y 1208). It is the final seven-byte record of column $2E at $29:E9A3. The trigger checks a rectangle against the vehicle slot at $0CC8. Overlap runs stage selector three with zero anchor, writing eight zero map words at Y 1200, X 1408 through 1520 in steps of 16. Only then does it attempt up to thirteen transient children, starting at X 1504 and moving left by eight pixels per success. This order lets the foreground change complete even if no effect slot is free. Program-bank words use the matching $00 or $80 LoROM mirror. Data reads assume DBR $06 as installed at $00:8038..803B unless a routine changes it explicitly.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 actor DP | +$01 | 1 | Zero means initialize. Every later nonzero value reuses the descriptor and repeats both gates. | `05:9145`, `05:9149` |
| Type 3 actor DP | +$20 | 2 | Little-endian pointer $D7E3 in the conventional data bank. It remains installed while the actor waits. | `05:9150`, `05:9163` |
| ROM $06 | $D7E3 | 4 | Signed center offsets (0,0), horizontal radius 64 and vertical radius 16 in integer pixels. At the observed placement the trigger center is (1472,1208). | `05:914D`, `05:9163` |
| Vehicle record $0CC8 | +$20 | 2 | Candidate descriptor word. A null pointer fails the helper at $08:D86D. Its offsets and radii determine the final inclusive contact window. | `05:9160`, `05:9163` |
| Type 3 actor DP | +$0C | 2 | Source status address consumed by $00:DB4B when nonzero. The successful path skips this link. | `05:915A`, `05:917A` |
| Type 3 actor DP | +$08 | 2 | Current integer Y copied to every successful child. Only the recipe Y is fixed independently. | `05:91B2` |
| Allocated type 1 slot | +$00 | 1 | Activity byte incremented from zero after the allocator confirms a zero header word. | `05:9184`, `05:918A` |
| Allocated type 1 slot | +$05 | 2 | Integer X = 1408 + 8 * index with index descending from 12 through zero. | `05:91A7`, `05:91AC`, `05:91AF` |
| Allocated type 1 slot | +$08 | 2 | Integer Y inherited from the parent. The fractional byte at +$07 is not part of this store. | `05:91B4` |
| Allocated type 1 slot | +$0A | 1 | Effect controller ID $37. Together with the parameter high byte it forms the word tested by the child. | `05:918F`, `01:F076`, `01:F0BC` |
| Allocated type 1 slot | +$0B | 1 | Parameter = $80 OR (5 + (random byte AND 3)). Low bits choose four possible records. Bit 7 enables the additional velocity draws. | `05:9196`, `05:919B`, `05:919D`, `01:F085`, `01:F0BC` |
| Allocated type 1 slot | +$11 | 1 | Attribute byte initialized to $30 on the parent side. | `05:91A2` |
| WRAM | $1FAD | 1 | Stage ID. The map resolver reads a word then masks to one byte. | `2A:A826`, `2A:A829` |
| ROM $04 | $DE30 | 2 | Relative stage-six directory displacement $0040 from the base $DE24. Selector three adds another six bytes before the pointer read. | `2A:A82F`, `2A:A833` |
| ROM $04 | $E620 | 25 | One foreground byte, one seven-byte strip descriptor, a zero terminator and eight little-endian zero map words. The data pointer is relative to the recipe start. | `2A:A847`, `2A:A873`, `2A:A8A5`, `2A:A8C2` |
| Map scratch DP zero | +$00 | 4 | Two integer word coordinates X and Y. The active strip advances X by 16 each iteration. | `2A:A898`, `2A:A8A1`, `2A:A8D9` |
| Map scratch DP zero | +$24 | 2 | Word pointer to the next map ID in DBR $04. Starts at $E629 and advances by two bytes. | `2A:A8AA`, `2A:A8C2`, `2A:A8CB`, `2A:A8CD` |
| WRAM $7E | $2800 + X | 2 | Each foreground cell stores one little-endian map ID. For this row X equals $0200 times the live layout byte at $7E:E885 plus $0170, $0172, through $017E. | `2A:A8B3`, `2A:A8C4` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FC2C` | `E5 FD` | `80` | `80:FDE5` | `80:D225` | Little-endian type 3 entry at $FB8E + twice $4F. The bridge is in the same program bank. |
| `80:FDE6` | `45 91 05` | encoded | `05:9145` | `80:FDE5` | Long operand for the only ID $4F controller. |
| `05:9155` | `13 D8 00` | encoded | `00:D813` | `05:9154` | Integer camera distance test, carry clear inside. |
| `05:915B` | `4B DB 00` | encoded | `00:DB4B` | `05:915A` | Distance rejection releases the source claim before local retirement. |
| `05:914E` | `E3 D7` | `06` | `06:D7E3` | `05:914D` | Immediate descriptor address installed at +$20 and used under the usual data bank by the later overlap test. |
| `05:9164` | `65 D8 08` | encoded | `08:D865` | `05:9163` | Inclusive two-rectangle test using DP for this event and X for the candidate vehicle. |
| `05:9174` | `00 A8 2A` | encoded | `2A:A800` | `05:9173` | Map entry that resets both anchors. |
| `05:9178` | `7F 91` | `05` | `05:917F` | `05:9177` | Local fragment allocation subroutine. |
| `05:917B` | `5C DB 00` | encoded | `00:DB5C` | `05:917A` | Success clears the local slot without rearming the origin record. |
| `05:9185` | `97 DA 00` | encoded | `00:DA97` | `05:9184` | First-free allocation in the type 1 pool. |
| `05:9193` | `42 CB 08` | encoded | `08:CB42` | `05:9192` | One parameter draw per successful allocation. |
| `00:F6C1` | `EA F7` | `00` | `00:F7EA` | `00:D01C` | Type 1 child ID $37 uses the word at $F653 + $6E. |
| `00:F7EB` | `68 F0 01` | encoded | `01:F068` | `00:F7EA` | Long call to the shared child logic. |
| `01:F07D` | `34 ED` | `06` | `06:ED34` | `01:F07C` | Immediate base selected specifically for ID $37. The masked low seven bits of the parameter index four-byte records. |
| `04:DE6A` | `20 E6` | `04` | `04:E620` | `2A:A833` | Absolute bank-$04 pointer word for stage six selector three after applying the relative directory offset. |
| `2A:A8B4` | `28 CC 08` | encoded | `08:CC28` | `2A:A8B3` | Foreground layout and cell displacement lookup. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D221

Select the type 3 handler by the current actor ID.

```asm
; Source    M   X   Instruction       Interpretation
80:D221   8   8   LDA $0A           ; The ordinary 15-slot pass at $00:D1C1 uses DP values $0D18 through $1098 in $40-byte steps and forces byte widths at $D1C7.
80:D223   8   8   ASL A             ; ID $4F becomes word offset $9E.
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; Index $FB8E in the current program bank. This listing uses the $80 mirror from the extractor profile.
```

### 80:FDE5

Bridge from the type 3 table to program bank $05.

```asm
; Source    M   X   Instruction       Interpretation
80:FDE5   8   8   JSL $059145       ; The word at $80:FC2C selects this five-byte veneer.
80:FDE9   8   8   RTS               ; Return to the scheduler after the handler returns long. RTS is width independent.
```

### 05:9145

Install one fixed rectangle and enforce the camera admission window.

```asm
; Source    M   X   Instruction       Interpretation
05:9145   8   8   LDX $01           ; Only a zero byte at +$01 needs setup.
05:9147   8   8   BNE $05:9154      ; Every nonzero value goes directly to the distance test.
05:9149   8   8   INC $01           ; Advance from zero to one on the first visit.
05:914B   8   8   REP #$20          ; Use a word accumulator for the pointer.
05:914D  16   8   LDA #$D7E3
05:9150  16   8   STA $20           ; Store $D7E3. Under DBR $06 the four-byte record has center offsets (0,0) and radii (64,16).
05:9152  16   8   SEP #$20          ; Restore M8. X remains eight bits.
05:9154   8   8   JSL $00D813       ; $00:D813 admits integer camera-relative X in [-64,320) and Y in [-64,288). It returns M8 with carry clear inside.
05:9158   8   8   BCC $05:915E      ; Only admitted actors test vehicle overlap.
05:915A   8   8   JML $00DB4B       ; Out of range, $00:DB4B clears the linked event status if +$0C is nonzero, then clears the local actor.
```

### 05:915E

Test the vehicle, apply the map change and retire locally.

```asm
; Source    M   X   Instruction       Interpretation
05:915E   8   8   REP #$10          ; Widen X and Y to pass the full slot address.
05:9160   8  16   LDX #$0CC8        ; The candidate is the separate vehicle record. No active-byte test precedes the rectangle helper.
05:9163   8  16   JSL $08D865       ; $08:D865 needs nonzero descriptor words at both +$20 fields. It uses integer centers and inclusive radii, returning M8/X16 and carry set on overlap.
05:9167   8  16   SEP #$10          ; Narrow the indexes. SEP #$10 preserves carry.
05:9169   8   8   BCC $05:917E      ; No overlap returns without changing state or applying the map action.
05:916B   8   8   LDA #$2C
05:916D   8   8   JSL $00851E       ; Issue the position-dependent system request before the map update. The helper restores the caller's status.
05:9171   8   8   LDA #$03          ; Choose selector three independently of placement parameter +$0B.
05:9173   8   8   JSL $2AA800       ; The $2A:A800 entry clears both anchor words, applies the current stage's recipe and restores DBR, DP and P.
05:9177   8   8   JSR $917F         ; Request the descending child series after the map writes.
05:917A   8   8   JML $00DB5C       ; $00:DB5C clears the local header and activity words. It bypasses the source status release at $00:DB4B.
```

### 05:917E

Wait for a later admitted visit.

```asm
; Source    M   X   Instruction       Interpretation
05:917E   8   8   RTL               ; Neither the event link nor the local slot is cleared on a miss.
```

### 05:917F

Start the descending allocation loop.

```asm
; Source    M   X   Instruction       Interpretation
05:917F   8   8   REP #$10          ; Widen indexes before setting the loop counter.
05:9181   8  16   LDY #$000C        ; Y starts at twelve and includes zero, for at most thirteen attempts.
05:9184   8  16   JSL $00DA97       ; $00:DA97 scans forty $20-byte slots from $1818 to below $1D18. It preserves Y and returns M8/X16 with Z set on success.
```

### 05:9188

Activate each available effect slot and stop on the first allocation failure.

```asm
; Source    M   X   Instruction       Interpretation
05:9188   8  16   BNE $05:91BC      ; Z clear returns immediately with no random draw for this attempt and no retry.
05:918A   8  16   INC $0000,X       ; The successful allocator returned a zero header word. Increment just the activity byte.
05:918D   8  16   LDA #$37
05:918F   8  16   STA $000A,X       ; Set type 1 ID $37.
05:9192   8  16   JSL $08CB42       ; Draw once per allocated slot. $08:CB42 restores status and does not change X or Y.
05:9196   8  16   AND #$03          ; Keep the low two bits.
05:9198   8  16   CLC
05:9199   8  16   ADC #$05          ; Add five, producing values five through eight.
05:919B   8  16   ORA #$80          ; Set bit 7 to request randomized child movement.
05:919D   8  16   STA $000B,X       ; Store one of $85,$86,$87,$88.
05:91A0   8  16   LDA #$30
05:91A2   8  16   STA $0011,X       ; Set initial attributes to $30.
05:91A5   8  16   REP #$20          ; Widen A before transferring the 16-bit loop index.
05:91A7  16  16   TYA
05:91A8  16  16   ASL A
05:91A9  16  16   ASL A
05:91AA  16  16   ASL A
05:91AB  16  16   CLC
05:91AC  16  16   ADC #$0580        ; After three left shifts add $0580. This uses absolute world X, independent of the actor's X.
05:91AF  16  16   STA $0005,X       ; Write integer child X from $05E0 down to $0580. A partly exhausted pool creates the rightmost positions first.
05:91B2  16  16   LDA $08           ; Read the parent's current integer Y.
05:91B4  16  16   STA $0008,X       ; Copy Y without overwriting the fractional byte. The stage placement supplies $04B8.
05:91B7  16  16   SEP #$20
05:91B9   8  16   DEY               ; Decrement word Y.
05:91BA   8  16   BPL $05:9184      ; Index zero is included. After it, $FFFF ends the loop.
05:91BC   8  16   SEP #$10          ; Both outcomes restore byte indexes before the near return.
05:91BE   8   8   RTS
```

### 00:D018

Resolve the child ID in the ordinary type 1 pass.

```asm
; Source    M   X   Instruction       Interpretation
00:D018   8   8   LDA $0A           ; The $00:D008 walker starts with DP $1818 and selects byte widths at $D00E.
00:D01A   8   8   ASL A
00:D01B   8   8   TAX
00:D01C   8   8   JSR ($F653,X)     ; Index $F653 by twice $37, selecting the pointer at $F6C1.
```

### 00:F7EA

Route the children to the shared type 1 controller.

```asm
; Source    M   X   Instruction       Interpretation
00:F7EA   8   8   JSL $01F068       ; ID $37 shares $01:F068 with other effects. Its record base is selected by ID during initialization.
00:F7EE   8   8   RTS               ; Return to the type 1 walker.
```

### 01:F06F

Distinguish this child's record table from the default.

```asm
; Source    M   X   Instruction       Interpretation
01:F06F   8   8   INC $01           ; Entered when $01:F068 reads zero in child +$01. The allocator required a zero header and the parent changed only +$00.
01:F071   8   8   REP #$20          ; Widen A for a data-bank pointer while X remains a byte.
01:F073  16   8   LDA #$EB38
01:F076  16   8   LDX $0A
01:F078  16   8   CPX #$37
01:F07A  16   8   BNE $01:F07F      ; ID $37 takes the alternative base.
01:F07C  16   8   LDA #$ED34        ; Select $06:ED34 using the normal data bank.
01:F07F  16   8   STA $0E           ; Save the pointer in child DP.
01:F081  16   8   REP #$10          ; Widen the index registers before forming a record offset.
01:F083  16  16   LDA $0B
01:F085  16  16   AND #$007F        ; Mask off the high parameter bit. Two shifts multiply the low seven bits by the four-byte stride.
01:F088  16  16   ASL A
01:F089  16  16   ASL A
01:F08A  16  16   TAY               ; These children select offsets $14,$18,$1C,$20.
01:F08B  16  16   SEP #$20          ; Subsequent record reads use byte A and word indexes.
```

### 01:F0BA

Use parameter bit 7 to enable the two additional random velocity draws.

```asm
; Source    M   X   Instruction       Interpretation
01:F0BA   8  16   REP #$20          ; Widen A for a word test. X and Y are still words on this path.
01:F0BC  16  16   BIT $0A           ; Word BIT at +$0A reads N from bit 7 of the adjacent +$0B parameter.
01:F0BE  16  16   BPL $01:F0DF      ; All four requested parameters have this bit set and enter the motion path.
01:F0C0  16  16   LDA #$0030
01:F0C3  16  16   STA $1E           ; Initialize the acceleration word to $0030.
01:F0C5  16  16   JSL $08CB42       ; A new draw selects the horizontal speed independently of the parent's parameter draw.
01:F0C9  16  16   AND #$000E        ; Mask to one of eight even byte offsets.
01:F0CC  16  16   TAX
01:F0CD  16  16   LDA $EE38,X       ; Read one signed 8.8 word in bank $06.
01:F0D0  16  16   STA $1A           ; Store horizontal speed.
01:F0D2  16  16   JSL $08CB42       ; Select vertical speed from a second independent call.
01:F0D6  16  16   AND #$000E
01:F0D9  16  16   TAX
01:F0DA  16  16   LDA $EE48,X       ; Read the matching vertical table with the same two-byte stride.
01:F0DD  16  16   STA $1C           ; Store upward speed. These draws require actual child initialization, unlike the earlier parent draws.
```

### 2A:A800

Use the map entry with absolute coordinates.

```asm
; Source    M   X   Instruction       Interpretation
2A:A800   8   8   PHP               ; Save the calling flags. This entry receives A=$03.
2A:A801   8   8   SEP #$30
2A:A803   8   8   STZ $002C         ; Clear both bytes of the absolute X anchor at $002C.
2A:A806   8   8   STZ $002D
2A:A809   8   8   STZ $002E         ; Clear both bytes of the Y anchor at $002E.
2A:A80C   8   8   STZ $002F
2A:A80F   8   8   BRA $2A:A814      ; Bypass the alternate entry that preserves caller-supplied anchors.
```

### 2A:A814

Resolve stage six and selector three through the bank-$04 directory.

```asm
; Source    M   X   Instruction       Interpretation
2A:A814   8   8   XBA
2A:A815   8   8   LDA #$00
2A:A817   8   8   XBA
2A:A818   8   8   ASL A             ; Double the byte selector to six before widening the index registers.
2A:A819   8   8   TAY
2A:A81A   8   8   PHD               ; Preserve the actor direct page and data bank.
2A:A81B   8   8   PHB
2A:A81C   8   8   LDA #$04
2A:A81E   8   8   PHA
2A:A81F   8   8   PLB               ; Select DBR $04 explicitly for the stage and recipe tables.
2A:A820   8   8   PEA $0000
2A:A823   8   8   PLD               ; Use $0000 as the scratch direct page.
2A:A824   8   8   REP #$31          ; Set word widths and clear carry.
2A:A826  16  16   LDA $1FAD
2A:A829  16  16   AND #$00FF
2A:A82C  16  16   ASL A             ; Masked stage six becomes offset $000C. The shift of a zero-extended byte cannot set word carry.
2A:A82D  16  16   TAX
2A:A82E  16  16   TYA
2A:A82F  16  16   ADC $DE24,X       ; Read $0040 from $04:DE30. Adding the selector offset produces $0046.
2A:A832  16  16   TAX
2A:A833  16  16   LDA $DE24,X       ; Read the pointer word at $04:DE6A. Its value is $E620, interpreted in bank $04.
2A:A836  16  16   STA $20           ; Store that word at scratch +$20.
2A:A838  16  16   LDX #$5000
2A:A83B  16  16   STX $1FDE         ; Set the foreground destination base to $5000.
2A:A83E  16  16   LDX $09C5
2A:A841  16  16   STX $1FEA         ; Copy the foreground layout setting.
2A:A844  16  16   LDX #$0000        ; Initialize the layer displacement to zero.
2A:A847  16  16   LDA ($20)         ; The first word is $9001, combining the layer byte and first strip control.
2A:A849  16  16   BNE $2A:A84E      ; This nonempty record continues to the layer test.
2A:A84B  16  16   JMP $A8EB         ; Only an empty record takes the early return.
```

### 2A:A84E

Take the foreground branch for this record.

```asm
; Source    M   X   Instruction       Interpretation
2A:A84E  16  16   LSR A
2A:A84F  16  16   BCS $2A:A860      ; The low bit of $01 is set, retaining zero layer displacement and bypassing the alternate layer setup.
```

### 2A:A860

Derive the horizontal count from control byte $90.

```asm
; Source    M   X   Instruction       Interpretation
2A:A860  16  16   STX $28           ; Save the layer displacement at scratch +$28.
2A:A862  16  16   LDY #$0001        ; The first strip starts at recipe +1.
2A:A865  16  16   REP #$20
2A:A867  16  16   STZ $1FE2         ; Reset the per-strip counters.
2A:A86A  16  16   STZ $1FE0
2A:A86D  16  16   LDX #$0020
2A:A870  16  16   STZ $1FE6         ; Zero selects coordinate X for the 16-pixel increment.
2A:A873  16  16   LDA ($20),Y
2A:A875  16  16   AND #$007F        ; Mask $90 to $10. The next strip header at $04:E628 instead yields zero.
2A:A878  16  16   BEQ $2A:A8EB      ; Zero ends processing.
2A:A87A  16  16   LSR A             ; Divide $10 by two to get eight writes.
2A:A87B  16  16   BCC $2A:A886      ; The low control bit was clear, so this is a horizontal strip.
```

### 2A:A886

Resolve the single stage-six strip and its relative map pointer.

```asm
; Source    M   X   Instruction       Interpretation
2A:A886  16  16   STX $08
2A:A888  16  16   STA $0A           ; Store the eight-cell counter.
2A:A88A  16  16   LDA ($20),Y
2A:A88C  16  16   AND #$0081        ; Keep the two control flags separately from the count.
2A:A88F  16  16   STA $1FE4
2A:A892  16  16   INY
2A:A893  16  16   LDA ($20),Y
2A:A895  16  16   CLC
2A:A896  16  16   ADC $2C
2A:A898  16  16   STA $00           ; The little-endian X start at $04:E622 is $0580. The anchor is zero.
2A:A89A  16  16   INY
2A:A89B  16  16   INY
2A:A89C  16  16   LDA ($20),Y
2A:A89E  16  16   CLC
2A:A89F  16  16   ADC $2E
2A:A8A1  16  16   STA $02           ; The Y start at $04:E624 is $04B0, eight pixels above the event center.
2A:A8A3  16  16   INY
2A:A8A4  16  16   INY
2A:A8A5  16  16   LDA ($20),Y       ; Fetch relative displacement $0009 from $04:E626.
2A:A8A7  16  16   CLC
2A:A8A8  16  16   ADC $20           ; Add the recipe base to obtain $E629.
2A:A8AA  16  16   STA $24           ; Store the resulting bank-$04 word pointer.
2A:A8AC  16  16   INY
2A:A8AD  16  16   INY
2A:A8AE  16  16   PHY               ; Preserve the cursor for the next seven-byte strip header.
2A:A8AF  16  16   LDA $28
2A:A8B1  16  16   BNE $2A:A8B9      ; Zero displacement selects the foreground lookup.
2A:A8B3  16  16   JSL $08CC28       ; $08:CC28 resolves the active layout index through $7E:E885 for all eight positions.
2A:A8B7  16  16   BRA $2A:A8BD      ; Join the store with the returned byte displacement.
```

### 2A:A8BD

Write foreground words before testing for display work.

```asm
; Source    M   X   Instruction       Interpretation
2A:A8BD  16  16   PLY
2A:A8BE  16  16   CLC
2A:A8BF  16  16   ADC $28           ; Add zero layer displacement for this recipe.
2A:A8C1  16  16   TAX
2A:A8C2  16  16   LDA ($24)         ; Read the next of eight zero words at $04:E629..E638.
2A:A8C4  16  16   STA $7E2800,X     ; Write to $7E:2800 + $0200 * layout index + $0170..$017E in two-byte steps.
2A:A8C8  16  16   JSR $A8EF         ; The visibility and queue helper runs after the WRAM write.
2A:A8CB  16  16   INC $24           ; Advance the source by two bytes.
2A:A8CD  16  16   INC $24
2A:A8CF  16  16   PHX
2A:A8D0  16  16   LDX $1FE6         ; Use the saved zero index to choose scratch X.
2A:A8D3  16  16   LDA $00,X
2A:A8D5  16  16   CLC
2A:A8D6  16  16   ADC #$0010
2A:A8D9  16  16   STA $00,X         ; Store X plus 16. Y stays at 1200.
2A:A8DB  16  16   PLX
2A:A8DC  16  16   DEC $0A
2A:A8DE  16  16   BNE $2A:A8AE      ; Repeat until X=1520 has been processed.
2A:A8E0  16  16   LDA $1FE0         ; Inspect the accumulated display count.
```

### 2A:A8EB

Restore the caller at the terminating strip.

```asm
; Source    M   X   Instruction       Interpretation
2A:A8EB  16  16   PLB               ; Restore the original data bank.
2A:A8EC  16  16   PLD               ; Restore the event slot direct page.
2A:A8ED  16  16   PLP               ; Restore byte A and indexes for this caller.
```

### 2A:A8EE

Return to the fragment loop caller.

```asm
; Source    M   X   Instruction       Interpretation
2A:A8EE   8   8   RTL               ; The next actor instruction at $05:9177 calls the allocator loop.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `XSharp.LevelSandbox/Assets/Levels/X2/06.xlevel`
- `XSharp.Enemies.X2/X2ActorDispatcher.cs`
- `MegaEDXCore/MegaEDX/Mmx2MapRecipes.cs`
- `MegaEDXCore/MegaEDX/Mmx2SlidameExitMaps.cs`
- `docs/parity/native-code/x2/x2-proximity.md`
- `docs/parity/native-code/x2/x2-actor-rideroid-g.md`
- `docs/parity/native-code/x2/x2-service-08d865.md`
- `docs/parity/native-code/x2/x2-service-04b2eb.md`
- `docs/parity/native-code/x2/x2-actor-beetron.md`

## Open questions

- Static decode only. The vehicle rectangle is read indirectly. Neither vehicle occupancy nor a specific ride or attack state is tested by this controller. The earlier type 3 ID $2F placement at stage 06 event 11 is a possible vehicle source. No live contact or required route is established.
- The exported entity array retains item 13 as original_object with id 79, subid 0 at this coordinate. X2ActorDispatcher provides the corresponding slot capacities and Mmx2MapRecipes supports the foreground record format. Neither the generic package entry nor those services proves a dedicated runtime implementation of this trigger.
- A zero foreground map word is the verified write. The subsequent collision behavior, visible refresh, appearance of the child actors and persistence through room reloads were not tested. No canonical actor name is assigned.
