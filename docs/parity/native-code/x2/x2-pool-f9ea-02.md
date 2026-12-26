# X2 — Ordinary Sonic Slicer history followers, pool $0B48 ID $02

This $F9EA entry belongs to the twelve-slot $0B48 player-effect pool. It has no stage-placement family. The default XSharp menu labels slot five Sonic Slicer. Native selection $0A maps through $06:AF66 to ordinary weapon $0B, while charged selects $14. Weapon $0B reserves one of four $80-byte WRAM histories, attempts to create followers in variant order one then zero, then fills all 32 coordinate pairs with $7F00. Each successful child gets the parent's record address and bank $7F history base. The moving parent publishes X and Y after collision and increments the next-write cursor by four. The subsequent effect pass samples cursor minus 32 bytes for variant one or minus 16 for zero, wrapped to seven bits. These are the eighth and fourth most recent entries, not an eight- or four-frame delay from the latest write. Initialization also samples and advances the cursor immediately. The parent can allocate another weapon with its own pair. Pool exhaustion can leave only variant one or no followers.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player effect D=$0B48+$20*slot | +$00 | 1 | Occupancy byte. A successful allocation increments zero to one, so these followers run logic only in the ordinary scan. | `01:97DC`, `80:D10F`, `80:D12C`, `80:D130`, `00:DB5E` |
| Player effect D=$0B48+$20*slot | +$01 | 1 | Initialization latch. Nonzero skips attribute and cursor setup. | `01:844B`, `01:844F` |
| Player effect D=$0B48+$20*slot | +$05 | 2 | Integer X from the sampled history record. The fraction at +$04 is untouched. | `01:847E`, `01:8480`, `01:848A` |
| Player effect D=$0B48+$20*slot | +$08 | 2 | Integer Y from the word after X. No sentinel test is applied to Y. | `01:848E`, `01:8490` |
| Player effect D=$0B48+$20*slot | +$0A | 1 | Local $F9EA selector $02. This directory has no stage-event family. | `01:97E1`, `80:D153` |
| Player effect D=$0B48+$20*slot | +$0B | 1 | Pair index one or zero. Adds two to choose animation three or two and doubles for the history displacement table. | `01:97EA`, `01:845B`, `01:845E`, `01:8466`, `01:846B`, `01:8473` |
| Player effect D=$0B48+$20*slot | +$0C | 2 | Parent actor base copied from D, used as an absolute pointer for the producer's +$3D word. | `01:97F0`, `01:846D`, `01:846F` |
| Player effect D=$0B48+$20*slot | +$0E | 1 | Prior visibility controls redraw in the restricted pass. The ordinary controller samples history regardless of visibility. | `80:D151`, `80:D137`, `01:8499` |
| Player effect D=$0B48+$20*slot | +$11 | 1 | Inherited attribute byte from the parent. | `01:97E4`, `01:97E6` |
| Player effect D=$0B48+$20*slot | +$12 | 1 | Draw selector zero. | `01:8455`, `01:8499` |
| Player effect D=$0B48+$20*slot | +$16 | 1 | Animation family $41, written before selecting the variant cursor. | `01:8459`, `01:8460` |
| Player effect D=$0B48+$20*slot | +$18 | 1 | Attribute byte initialized to two. Its downstream meaning is not established in this routine. | `01:8453` |
| Player effect D=$0B48+$20*slot | +$1A | 2 | Copy of the parent history base. The callee uses bank $7F with this word and a wrapped Y index. | `01:97F5`, `01:847A`, `01:847E`, `01:848E` |
| Data bank $06 | +$B59A | 4 | Two signed little-endian offsets, -16 and -32 bytes. Given four bytes per history entry these lag the cursor by four and eight entries. | `01:8473`, `01:8476` |
| Player weapon D=$10D8+$40*slot | +$01 | 1 | Even lifecycle offset. Zero initializes, two handles launch and movement, four and six route to impact, eight continues it, ten drains the trail. | `01:9565`, `01:9578`, `01:9610`, `01:96C1`, `01:96F5`, `01:973A` |
| Player weapon D=$10D8+$40*slot | +$02 | 1 | Launch and motion offsets zero and two. Impact also uses offsets zero and two. Shutdown increments the byte from zero to distinguish the armed state. | `01:95EE`, `01:9615`, `01:9628`, `01:96F7`, `01:96FB`, `01:970A`, `01:9743`, `01:9747` |
| Player weapon D=$10D8+$40*slot | +$0B | 1 | Weapon variant, separate from the two effect variants. Zero requests one sibling at launch. Variant one bypasses launch. | `01:95A2`, `01:95E6`, `01:9647`, `01:9771` |
| Player weapon D=$10D8+$40*slot | +$11 | 1 | Horizontal facing is bit six. Copied into the child when created. No later follower-side copy was found. | `01:95AD`, `01:964C`, `01:969D`, `01:97E4` |
| Player weapon D=$10D8+$40*slot | +$1A | 2 | Signed 8.8 X velocity. The two movement rows at $06:B784 give $0300 and $0380 before the facing sign. | `01:95BE`, `01:95C9`, `01:96A1`, `01:96A7` |
| Player weapon D=$10D8+$40*slot | +$1C | 2 | Initial -$0080 upward-axis velocity. Vertical contacts reflect and halve it before integration unless the third contact requests shutdown. | `01:95CE`, `01:96C8`, `01:96D3`, `01:96DB` |
| Player weapon D=$10D8+$40*slot | +$1E | 2 | Movement coefficients at $06:B786 and $06:B78A. The low bytes four and eight add to Y speed through $00:D957. Both high bytes are zero. | `01:95B9`, `01:95BC`, `01:96DB` |
| Player weapon D=$10D8+$40*slot | +$2B | 1 | Prior collision bits $03 request horizontal reflection. Bits $0C count vertical contacts. The sweep updates contacts before publishing a sample. | `01:959E`, `01:9667`, `01:96AB`, `01:96EB` |
| Player weapon D=$10D8+$40*slot | +$37 | 1 | Vertical-contact counter reused as the 30-update drain countdown. | `01:95A0`, `01:96B7`, `01:96BB`, `01:974B`, `01:9767` |
| Player weapon D=$10D8+$40*slot | +$38 | 1 | One-hot reservation mask released at shutdown. | `01:979D`, `01:9778`, `01:977A` |
| Player weapon D=$10D8+$40*slot | +$39 | 2 | Bank $7F history base, $B800 plus $80 times the chosen index. Copied to each child before filling all 64 words. | `01:97AE`, `01:97F3`, `01:980C`, `01:97BD`, `01:97C3` |
| Player weapon D=$10D8+$40*slot | +$3D | 1 | Next write offset. Cleared and advanced as a byte, wrapped modulo $80. The follower reads a word and masks the sum to seven bits so +$3E does not contribute. | `01:959C`, `01:97B9`, `01:97CE`, `01:9732`, `01:9765`, `01:846F`, `01:8476` |
| Global WRAM | +$1F64 | 1 | Reservation mask. This controller tests the entire byte against $0F, then takes the lowest free bit among the first four. | `01:9580`, `01:9788`, `01:979F`, `01:977A` |
| WRAM bank $7F | +$B800 | 512 | Four histories of 128 bytes, each 32 records of X and Y words. Fill word $7F00 is distinct from the terminal X word $FFFF. | `01:97AB`, `01:980C`, `01:97BD`, `01:97C3`, `01:9725`, `01:9758`, `01:847E` |
| Data bank $06 | +$AF66 | 1 | Ordinary menu slot five selects weapon $0B. The default X2MenuWeaponIds array identifies this slot as Sonic Slicer. | `08:B90C`, `08:B923` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F9EE` | `0A FA` | `80` | `80:FA0A` | `80:D157` | Selector two in the $F9EA table. This is a separate pool from type 1 ID $02. |
| `80:FA0B` | `4B 84 01` | encoded | `01:844B` | `80:FA0A` | Long call includes bank $01. |
| `01:8461` | `90 C6 08` | encoded | `08:C690` | `01:8460` | Initialize a family $41 cursor. |
| `01:8487` | `5C DB 00` | encoded | `00:DB5C` | `01:8486` | Release on a sentinel in the X word. |
| `01:8496` | `73 C6 08` | encoded | `08:C673` | `01:8495` | Advance a valid record's cursor. |
| `01:849A` | `59 D8 00` | encoded | `00:D859` | `01:8499` | Request a draw if the position is in the visibility window. |
| `01:97D7` | `B1 DA 00` | encoded | `00:DAB1` | `01:97D6` | Try the first free slot in the $0B48 pool. |
| `80:F923` | `90 F9` | `80` | `80:F990` | `80:D104` | Weapon pool $F90D, selector $0B. |
| `80:F991` | `65 95 01` | encoded | `01:9565` | `80:F990` | Call the weapon controller. |
| `01:956A` | `76 95` | `01` | `01:9576` | `01:9567` | Offset zero initializes a history and two followers. |
| `01:956C` | `0A 96` | `01` | `01:960A` | `01:9567` | Offset two activates the motion substate. |
| `01:956E` | `F3 96` | `01` | `01:96F3` | `01:9567` | Offset four selects the impact path. |
| `01:9570` | `F3 96` | `01` | `01:96F3` | `01:9567` | Offset six aliases the same impact path. |
| `01:9572` | `FB 96` | `01` | `01:96FB` | `01:9567` | Offset eight continues impact processing. |
| `01:9574` | `43 97` | `01` | `01:9743` | `01:9567` | Offset ten arms or drains the history before release. |
| `01:961E` | `22 96` | `01` | `01:9622` | `01:9617` | Launch and request a second weapon record. |
| `01:9620` | `67 96` | `01` | `01:9667` | `01:9617` | Process movement and publish a coordinate. |
| `01:9704` | `08 97` | `01` | `01:9708` | `01:96FD` | Place the termination marker. |
| `01:9706` | `2B 97` | `01` | `01:972B` | `01:96FD` | Move the cursor and test completion. |
| `01:958C` | `81 97` | `01` | `01:9781` | `01:958B` | Reserve a history bit. |
| `01:95DD` | `D1 97` | `01` | `01:97D1` | `01:95DC` | Create paired followers. |
| `01:95E4` | `00 98` | `01` | `01:9800` | `01:95E3` | Fill the reserved history. |
| `01:96F0` | `B3 97` | `01` | `01:97B3` | `01:96EF` | Publish a new sample. |
| `80:CF01` | `A0 D0` | `80` | `80:D0A0` | `80:CF00` | Ordinary weapon pass. |
| `80:CF09` | `24 D1` | `80` | `80:D124` | `80:CF08` | Restricted effect pass. |
| `80:CF0E` | `07 D1` | `80` | `80:D107` | `80:CF0D` | Ordinary effect pass. |
| `01:9636` | `02 DB 00` | encoded | `00:DB02` | `01:9635` | Try to allocate a second weapon in $10D8..$1317. |
| `01:9674` | `B1 DA 00` | encoded | `00:DAB1` | `01:9673` | Wall effect contends for the same twelve slots. |
| `01:977E` | `67 DB 00` | encoded | `00:DB67` | `01:977D` | Release the weapon after the drain. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D14D

Shared dispatch for the $0B48 pool.

```asm
; Source    M   X   Instruction       Interpretation
80:D14D   8   8   SEP #$20          ; Normalize A8. The scan supplies X8.
80:D14F   8   8   LDA #$80
80:D151   8   8   TRB $0E           ; Clear visibility bit seven.
80:D153   8   8   LDA $0A           ; Read the local ID.
80:D155   8   8   ASL A
80:D156   8   8   TAX
80:D157   8   8   JMP ($F9EA,X)     ; Doubled selector $02 gives byte offset four into the bank $80 word table.
```

### 80:FA0A

ID $02 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FA0A   8   8   JSL $01844B       ; Enter bank $01 in M8/X8, retaining D.
80:FA0E   8   8   RTS               ; Return to the calling pass.
```

### 01:844B

Initialize and look up a coordinate in the parent's history.

```asm
; Source    M   X   Instruction       Interpretation
01:844B   8   8   LDX $01
01:844D   8   8   BNE $01:8464      ; A nonzero phase skips setup.
01:844F   8   8   INC $01           ; Mark initialized.
01:8451   8   8   LDA #$02
01:8453   8   8   STA $18           ; Set attribute two.
01:8455   8   8   STZ $12           ; Select draw queue zero.
01:8457   8   8   LDA #$41
01:8459   8   8   STA $16           ; Use family $41.
01:845B   8   8   LDA $0B
01:845D   8   8   CLC
01:845E   8   8   ADC #$02          ; Selector is child variant plus two.
01:8460   8   8   JSL $08C690       ; Set the cursor and restore M8/X8. Continue immediately.
01:8464   8   8   REP #$30          ; All subsequent address arithmetic is word sized.
01:8466  16  16   LDA $0B
01:8468  16  16   AND #$00FF        ; Mask off the neighboring byte of the owner pointer.
01:846B  16  16   ASL A
01:846C  16  16   TAY
01:846D  16  16   LDX $0C           ; Load the full parent slot address.
01:846F  16  16   LDA $003D,X       ; The high byte at +$3E has no effect after the seven-bit mask. There is no active-state check.
01:8472  16  16   CLC
01:8473  16  16   ADC $B59A,Y       ; Data bank $06 supplies -16 or -32 at $B59A indexed by twice the variant.
01:8476  16  16   AND #$007F        ; Wrap at 128 bytes.
01:8479  16  16   TAY
01:847A  16  16   PEA $067F         ; Push $067F. The first PLB selects $7F and leaves $06 on the stack.
01:847D  16  16   PLB
01:847E  16  16   LDA ($1A),Y       ; Read X through the child's +$1A pointer in bank $7F.
01:8480  16  16   CMP #$FFFF        ; $FFFF is the end sentinel.
01:8483  16  16   BNE $01:848A
01:8485  16  16   PLB               ; Restore data bank $06.
01:8486  16  16   JML $00DB5C       ; Tail release without advancing the cursor or drawing.
```

### 01:848A

Transfer the selected coordinate pair.

```asm
; Source    M   X   Instruction       Interpretation
01:848A  16  16   STA $05           ; Copy X as an integer word.
01:848C  16  16   INY
01:848D  16  16   INY
01:848E  16  16   LDA ($1A),Y       ; Fetch Y from the next word in the same record.
01:8490  16  16   STA $08           ; Copy Y without writing the fractional bytes.
01:8492  16  16   PLB               ; Restore DB=$06.
01:8493  16  16   SEP #$30          ; Normalize to M8/X8.
01:8495   8   8   JSL $08C673       ; Advance even on the initial valid sample.
01:8499   8   8   JML $00D859       ; Visibility test only. The end marker does not control this lifetime.
```

### 01:97D1

Begin paired child creation.

```asm
; Source    M   X   Instruction       Interpretation
01:97D1   8   8   REP #$10          ; Set X and Y to 16 bits.
01:97D3   8  16   LDY #$0001        ; Attempt variant one before variant zero.
```

### 01:97D6

Request a small effect record.

```asm
; Source    M   X   Instruction       Interpretation
01:97D6   8  16   JSL $00DAB1       ; The allocator returns M8/X16 and uses Z for success.
```

### 01:97DA

Initialize the two effect slots.

```asm
; Source    M   X   Instruction       Interpretation
01:97DA   8  16   BNE $01:97FD      ; Failure stops immediately. No rollback of an already created child.
01:97DC   8  16   INC $0000,X       ; Activate the free record using byte one.
01:97DF   8  16   LDA #$02
01:97E1   8  16   STA $000A,X       ; Select local ID $02.
01:97E4   8  16   LDA $11
01:97E6   8  16   STA $0011,X       ; Inherit the parent's attribute byte.
01:97E9   8  16   TYA
01:97EA   8  16   STA $000B,X       ; Variant equals the low byte of descending Y.
01:97ED   8  16   REP #$20
01:97EF  16  16   TDC
01:97F0  16  16   STA $000C,X       ; Store the parent direct-page address.
01:97F3  16  16   LDA $39
01:97F5  16  16   STA $001A,X       ; Copy the parent's +$39 history pointer.
01:97F8  16  16   SEP #$20
01:97FA   8  16   DEY
01:97FB   8  16   BPL $01:97D6      ; Repeat only for the remaining nonnegative Y value.
01:97FD   8  16   SEP #$10          ; Restore byte indexes before returning.
01:97FF   8   8   RTS
```

### 00:DAB1

First-free effect allocation.

```asm
; Source    M   X   Instruction       Interpretation
00:DAB1   8  16   REP #$30          ; Use 16-bit accumulator and index registers.
00:DAB3  16  16   LDX #$0B48        ; First record at $0B48.
00:DAB6  16  16   LDA $0000,X
00:DAB9  16  16   BEQ $00:DAFF      ; A zero first word denotes a free slot.
00:DABB  16  16   TXA
00:DABC  16  16   CLC
00:DABD  16  16   ADC #$0020        ; Advance by $20.
00:DAC0  16  16   TAX
00:DAC1  16  16   CPX #$0CC8
00:DAC4  16  16   BCC $00:DAB6      ; Stop before $0CC8.
00:DAC6  16  16   SEP #$20
00:DAC8   8  16   LDA #$01          ; Failure returns one with Z clear.
00:DACA   8  16   RTL
```

### 00:DAFF

Successful allocation.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Return M8/X16, Z set, with the slot in X.
00:DB01   8  16   RTL
```

### 00:DB5C

Sentinel release.

```asm
; Source    M   X   Instruction       Interpretation
00:DB5C  16  16   REP #$20
00:DB5E  16  16   STZ $00           ; Clear active byte and phase.
00:DB60  16  16   STZ $02           ; Clear +$02 and +$03.
00:DB62  16  16   STZ $0E           ; Clear both visibility and control flags.
00:DB64  16  16   SEP #$20          ; The sentinel enters X16. Only A is narrowed before returning.
00:DB66   8  16   RTL
```

### 80:D107

Ordinary player-effect pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D107   8   8   REP #$20
80:D109  16   8   LDA #$0B48        ; Start of twelve $20-byte effect slots.
80:D10C  16   8   TCD               ; D becomes the current slot.
80:D10D  16   8   SEP #$30          ; Normalize M8/X8 before reading the record.
80:D10F   8   8   LDA $00
80:D111   8   8   BEQ $80:D116      ; Skip inactive slots.
80:D113   8   8   JSR $D14D         ; Dispatch all nonzero active bytes.
80:D116   8   8   REP #$21          ; A sentinel exit may leave X16. The loop uses the accumulator until SEP #$30.
80:D118  16   8   TDC
80:D119  16   8   ADC #$0020        ; Advance by $20.
80:D11C  16   8   CMP #$0CC8
80:D11F  16   8   BCC $80:D10C      ; Stop before $0CC8.
80:D121  16   8   SEP #$30
80:D123   8   8   RTS
```

### 80:D124

Restricted player-effect pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D124   8   8   REP #$20
80:D126  16   8   LDA #$0B48        ; Same effect pool.
80:D129  16   8   TCD
80:D12A  16   8   SEP #$30          ; M8/X8 for dispatch.
80:D12C   8   8   LDA $00
80:D12E   8   8   BEQ $80:D13F      ; Empty slots skip directly to the loop advance.
80:D130   8   8   BPL $80:D137      ; Positive active bytes skip logic. The pair producer writes one.
80:D132   8   8   JSR $D14D         ; Only a negative active byte reaches the controller here.
80:D135   8   8   BRA $80:D13F
```

### 80:D137

Restricted redraw and iteration.

```asm
; Source    M   X   Instruction       Interpretation
80:D137   8   8   LDA $0E
80:D139   8   8   BPL $80:D13F      ; Only a negative visibility byte requests redraw.
80:D13B   8   8   JSL $00D859       ; Draw from stored position without sampling the parent.
80:D13F   8   8   REP #$21
80:D141  16   8   TDC
80:D142  16   8   ADC #$0020        ; Advance by one record.
80:D145  16   8   CMP #$0CC8
80:D148  16   8   BCC $80:D129      ; Stop before $0CC8.
80:D14A  16   8   SEP #$30
80:D14C   8   8   RTS
```

### 01:9800

Fill the parent's history buffer.

```asm
; Source    M   X   Instruction       Interpretation
01:9800   8   8   REP #$30          ; Use 16-bit data and index registers.
01:9802  16  16   PEA $067F         ; Arrange to select bank $7F and then restore $06.
01:9805  16  16   PLB
01:9806  16  16   LDY #$007E        ; Start at the final word, byte offset 126.
01:9809  16  16   LDA #$7F00        ; Initialize every coordinate to $7F00, distinct from the $FFFF release sentinel.
01:980C  16  16   STA ($39),Y       ; Write one word via the parent's +$39.
01:980E  16  16   DEY
01:980F  16  16   DEY
01:9810  16  16   BPL $01:980C      ; Run backwards through offset zero.
01:9812  16  16   PLB               ; Restore data bank $06.
01:9813  16  16   SEP #$30
01:9815   8   8   RTS
```

### 80:D0A0

Weapon pass before the player-effect pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D0A0   8   8   REP #$20
80:D0A2  16   8   LDA #$10D8        ; Start of nine $40-byte slots.
80:D0A5  16   8   TCD               ; D becomes the current parent record.
80:D0A6  16   8   SEP #$30          ; Normalize M8/X8 for handler entry.
80:D0A8   8   8   LDA $00
80:D0AA   8   8   BEQ $80:D0AF      ; Skip empty slots.
80:D0AC   8   8   JSR $D0F0         ; Snapshot the position before dispatch.
80:D0AF   8   8   LDA $1F25
80:D0B2   8   8   BNE $80:D0DD      ; A pass change can redirect the rest of the scan.
80:D0B4   8   8   REP #$21
80:D0B6  16   8   TDC
80:D0B7  16   8   ADC #$0040        ; Step by $40.
80:D0BA  16   8   CMP #$1318
80:D0BD  16   8   BCC $80:D0A5      ; Stop before $1318.
80:D0BF  16   8   SEP #$30
80:D0C1   8   8   RTS
```

### 80:D0F0

Player weapon dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
80:D0F0   8   8   REP #$20
80:D0F2  16   8   LDA $05
80:D0F4  16   8   STA $22           ; Previous X word.
80:D0F6  16   8   LDA $08
80:D0F8  16   8   STA $24           ; Previous Y word.
80:D0FA  16   8   SEP #$20          ; Restricted dispatch can also enter here.
80:D0FC   8   8   LDA #$80
80:D0FE   8   8   TRB $0E           ; Reset bit seven of the visibility byte.
80:D100   8   8   LDA $0A           ; Read local weapon ID.
80:D102   8   8   ASL A
80:D103   8   8   TAX
80:D104   8   8   JMP ($F90D,X)     ; Weapon ID $0B uses byte offset $16.
```

### 80:F990

Parent weapon bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F990   8   8   JSL $019565       ; Select the parent at $01:9565.
80:F994   8   8   RTS               ; Return to the weapon pass.
```

### 01:9565

Parent lifecycle table.

```asm
; Source    M   X   Instruction       Interpretation
01:9565   8   8   LDX $01           ; Even lifecycle byte offset.
01:9567   8   8   JMP ($956A,X)     ; Dispatch using a bank $01 word.
```

### 01:9576

Initialize the parent or reject a full history mask.

```asm
; Source    M   X   Instruction       Interpretation
01:9576   8   8   LDA #$02
01:9578   8   8   STA $01           ; Choose active phase two.
01:957A   8   8   LDA #$FF
01:957C   8   8   STA $10
01:957E   8   8   STA $3B
01:9580   8   8   LDA $1F64
01:9583   8   8   CMP #$0F          ; The full check compares the entire byte with $0F.
01:9585   8   8   BNE $01:958B      ; Otherwise look for a free low bit.
01:9587   8   8   JML $00DB67       ; With exactly $0F occupied, release before creating followers.
```

### 01:958B

Reserve the history before publishing the child links.

```asm
; Source    M   X   Instruction       Interpretation
01:958B   8   8   JSR $9781         ; Reserve one of four 128-byte buffers.
01:958E   8   8   STZ $30
01:9590   8   8   INC $0A0D         ; Increment counters $0A0D and $0A3F.
01:9593   8   8   INC $0A3F
01:9596   8   8   LDA #$02
01:9598   8   8   STA $18
01:959A   8   8   STZ $12
01:959C   8   8   STZ $3D           ; Clear the low cursor byte.
01:959E   8   8   STZ $2B
01:95A0   8   8   STZ $37           ; Initialize the bounce counter.
01:95A2   8   8   LDA $0B
01:95A4   8   8   BNE $01:95AF      ; The nonzero variant retains its producer-supplied attributes.
01:95A6   8   8   LDA $09E9
01:95A9   8   8   AND #$70
01:95AB   8   8   ORA #$06
01:95AD   8   8   STA $11           ; Variant zero derives attributes from player +$11.
01:95AF   8   8   REP #$20
01:95B1  16   8   LDA $0B
01:95B3  16   8   AND #$00FF
01:95B6  16   8   ASL A
01:95B7  16   8   ASL A
01:95B8  16   8   TAX               ; Four-byte movement row selected by parent variant.
01:95B9  16   8   LDA $B786,X
01:95BC  16   8   STA $1E           ; Store the row's second word.
01:95BE  16   8   LDA $B784,X
01:95C1  16   8   BIT $10           ; Bit six of +$11 controls the signed X velocity.
01:95C3  16   8   BVS $01:95C9
01:95C5  16   8   EOR #$FFFF
01:95C8  16   8   INC A
01:95C9  16   8   STA $1A
01:95CB  16   8   LDA #$FF80
01:95CE  16   8   STA $1C           ; Initial Y velocity $FF80.
01:95D0  16   8   LDA #$B77A
01:95D3  16   8   STA $20           ; Collision definition at $06:B77A.
01:95D5  16   8   LDA #$9F83
01:95D8  16   8   STA $31
01:95DA  16   8   SEP #$20
01:95DC   8   8   JSR $97D1         ; The pair receives the reserved buffer pointer before the fill loop.
01:95DF   8   8   LDA #$41
01:95E1   8   8   STA $16           ; Parent and followers both use family $41.
01:95E3   8   8   JSR $9800         ; Fill the entire buffer with $7F00 before the later effect pass.
01:95E6   8   8   LDA $0B
01:95E8   8   8   BEQ $01:95F8      ; Variant zero has a separate launch phase.
01:95EA   8   8   LDA #$02
01:95EC   8   8   STA $01
01:95EE   8   8   STA $02           ; Nonzero variant starts in motion substate two.
01:95F0   8   8   LDA #$01
01:95F2   8   8   JSL $08C690       ; Select animation one.
01:95F6   8   8   BRA $01:9606
```

### 01:95F8

Parent variant zero setup.

```asm
; Source    M   X   Instruction       Interpretation
01:95F8   8   8   JSL $01892B       ; Use shared launch setup.
01:95FC   8   8   LDA #$00
01:95FE   8   8   JSL $08C690       ; Select animation zero.
01:9602   8   8   JSL $08C9B8
01:9606   8   8   JML $00D859       ; Both variants request visibility.
```

### 01:960A

Parent visibility test.

```asm
; Source    M   X   Instruction       Interpretation
01:960A   8   8   LDA $0E
01:960C   8   8   BNE $01:9615      ; Retained visibility permits active processing.
01:960E   8   8   LDA #$0A
01:9610   8   8   STA $01           ; Otherwise enter lifecycle $0A.
01:9612   8   8   STZ $02           ; Zero substate arms the termination write.
01:9614   8   8   RTL
```

### 01:9615

Parent launch or motion.

```asm
; Source    M   X   Instruction       Interpretation
01:9615   8   8   LDX $02
01:9617   8   8   JSR ($961E,X)     ; Program-bank word indexed by +$02.
01:961A   8   8   JML $00D859       ; Refresh the parent's visibility after either routine.
```

### 01:9667

Motion handles prior lateral contact first.

```asm
; Source    M   X   Instruction       Interpretation
01:9667   8   8   LDA $2B
01:9669   8   8   BIT #$03
01:966B   8   8   BEQ $01:96AB      ; No side contact skips the impact effect and reflection.
01:966D   8   8   LDA #$2A
01:966F   8   8   JSL $00851E       ; Issue the collision cue request.
01:9673   8   8   JSL $00DAB1       ; Try to allocate an auxiliary effect, with M8/X16 on return.
```

### 01:9677

Side response and vertical contact limit.

```asm
; Source    M   X   Instruction       Interpretation
01:9677   8  16   BNE $01:9697      ; A failed allocation still permits reflection.
01:9679   8  16   INC $0000,X
01:967C   8  16   LDA #$0A
01:967E   8  16   STA $000A,X       ; Successful side response uses local effect $0A, separate from the two followers.
01:9681   8  16   LDA #$0B
01:9683   8  16   STA $000B,X       ; Effect parameter $0B.
01:9686   8  16   LDA $11
01:9688   8  16   STA $0011,X
01:968B   8  16   REP #$20
01:968D  16  16   LDA $05
01:968F  16  16   STA $0005,X
01:9692  16  16   LDA $08
01:9694  16  16   STA $0008,X
01:9697  16  16   SEP #$30          ; Allocation failure reaches SEP in M8/X16, success in M16/X16. Normalize to M8/X8.
01:9699   8   8   LDA $11
01:969B   8   8   EOR #$40
01:969D   8   8   STA $11           ; Toggle facing even when the impact effect could not be allocated.
01:969F   8   8   REP #$20
01:96A1  16   8   LDA $1A
01:96A3  16   8   EOR #$FFFF
01:96A6  16   8   INC A
01:96A7  16   8   STA $1A           ; Negate X velocity.
01:96A9  16   8   SEP #$20
01:96AB   8   8   LDA $2B
01:96AD   8   8   BIT #$0C
01:96AF   8   8   BEQ $01:96D7      ; Skip the vertical counter when neither floor nor ceiling is indicated.
01:96B1   8   8   LDA #$2A
01:96B3   8   8   JSL $00851E
01:96B7   8   8   INC $37           ; Increment the vertical-contact count.
01:96B9   8   8   LDA $37
01:96BB   8   8   CMP #$03
01:96BD   8   8   BCC $01:96C6      ; The first two contacts reflect. The third selects shutdown.
01:96BF   8   8   LDA #$0A
01:96C1   8   8   STA $01           ; Set lifecycle $0A and reset the substate.
01:96C3   8   8   STZ $02
01:96C5   8   8   RTS
```

### 01:96C6

Reflect vertical speed and publish a new position.

```asm
; Source    M   X   Instruction       Interpretation
01:96C6   8   8   REP #$20
01:96C8  16   8   LDA $1C           ; Negate the velocity word.
01:96CA  16   8   EOR #$FFFF
01:96CD  16   8   INC A
01:96CE  16   8   CLC
01:96CF  16   8   BPL $01:96D2
01:96D1  16   8   SEC
01:96D2  16   8   ROR A             ; Use its sign as incoming carry to halve arithmetically.
01:96D3  16   8   STA $1C
01:96D5  16   8   SEP #$20
01:96D7   8   8   JSL $08C673       ; Advance the parent's cursor.
01:96DB   8   8   JSL $00D957       ; Move the parent.
01:96DF   8   8   LDA $1D
01:96E1   8   8   BMI $01:96EB      ; Negative vertical speeds bypass the high-byte limit.
01:96E3   8   8   LDA #$03
01:96E5   8   8   CMP $1D
01:96E7   8   8   BCS $01:96EB
01:96E9   8   8   STA $1D           ; Restrict positive high bytes to three, retaining the low byte.
01:96EB   8   8   JSL $08CD5E       ; Resolve terrain before writing history.
01:96EF   8   8   JSR $97B3         ; Write a complete X,Y pair and advance the producer cursor.
01:96F2   8   8   RTS
```

### 01:96F3

Shared impact entry and continuation.

```asm
; Source    M   X   Instruction       Interpretation
01:96F3   8   8   LDA #$08
01:96F5   8   8   STA $01           ; Offsets four and six switch to eight.
01:96F7   8   8   STZ $02           ; Start impact processing at offset zero.
01:96F9   8   8   STA $30
01:96FB   8   8   LDX $02           ; Offset eight can enter here directly.
01:96FD   8   8   JSR ($9704,X)     ; Dispatch on the impact substate.
01:9700   8   8   JML $00D859       ; Request parent visibility.
```

### 01:972B

Impact continuation.

```asm
; Source    M   X   Instruction       Interpretation
01:972B   8   8   LDA $3D
01:972D   8   8   CLC
01:972E   8   8   ADC #$04          ; Advance four bytes without recording a fresh position.
01:9730   8   8   AND #$7F
01:9732   8   8   STA $3D           ; Wrap in the same 128-byte history.
01:9734   8   8   LDA $0F
01:9736   8   8   BPL $01:973E      ; Test the end marker before advancing the animation.
01:9738   8   8   LDA #$0A
01:973A   8   8   STA $01           ; Select phase ten and reset substate on completion.
01:973C   8   8   STZ $02
01:973E   8   8   JSL $08C673
01:9742   8   8   RTS
```

### 01:9743

First shutdown update.

```asm
; Source    M   X   Instruction       Interpretation
01:9743   8   8   LDX $02
01:9745   8   8   BNE $01:975E      ; Subsequent calls go directly to the countdown.
01:9747   8   8   INC $02
01:9749   8   8   LDA #$1E
01:974B   8   8   STA $37           ; Arm a 30-update drain.
01:974D   8   8   REP #$20
01:974F  16   8   PEA $067F
01:9752  16   8   PLB               ; Select DB=$7F.
01:9753  16   8   LDY $3D
01:9755  16   8   LDA #$FFFF
01:9758  16   8   STA ($39),Y       ; Write $FFFF only to the current X word.
01:975A  16   8   PLB               ; Restore data bank $06.
01:975B  16   8   SEP #$20
01:975D   8   8   RTL               ; Return without decrementing on the arming call.
```

### 01:975E

Drain and release.

```asm
; Source    M   X   Instruction       Interpretation
01:975E   8   8   LDA $3D
01:9760   8   8   CLC
01:9761   8   8   ADC #$04          ; Advance one four-byte record per active call.
01:9763   8   8   AND #$7F
01:9765   8   8   STA $3D           ; Wrap the cursor.
01:9767   8   8   DEC $37
01:9769   8   8   BNE $01:975D      ; Return until 30 decrements have elapsed.
01:976B   8   8   DEC $0A0D         ; Balance parent counters.
01:976E   8   8   DEC $0A3F
01:9771   8   8   LDA $0B
01:9773   8   8   BNE $01:9778
01:9775   8   8   DEC $0A0D         ; Variant zero also decrements $0A0D a second time.
01:9778   8   8   LDA $38
01:977A   8   8   TRB $1F64         ; Clear only the reserved buffer bit.
01:977D   8   8   JML $00DB67       ; Release the weapon record.
```

### 01:9781

Search for a free history bit.

```asm
; Source    M   X   Instruction       Interpretation
01:9781   8   8   LDA #$01          ; Begin at mask one.
01:9783   8   8   STA $0000
01:9786   8   8   LDY #$00
01:9788   8   8   LDA $1F64         ; Load the global reservation byte.
01:978B   8   8   LSR A
01:978C   8   8   BCC $01:979A      ; The first clear bit selects the buffer.
01:978E   8   8   ASL $0000         ; An occupied bit advances the mask.
01:9791   8   8   INY
01:9792   8   8   CPY #$04          ; Scan only four low bits.
01:9794   8   8   BCC $01:9798
01:9796   8   8   BRA $01:9796      ; The normal full value $0F exits at $9587. This self-branch lies outside the expected four-bit domain.
```

### 01:9798

Continue the low-bit scan.

```asm
; Source    M   X   Instruction       Interpretation
01:9798   8   8   BRA $01:978B      ; Shift the next bit into carry.
```

### 01:979A

Reserve the chosen buffer.

```asm
; Source    M   X   Instruction       Interpretation
01:979A   8   8   LDA $0000
01:979D   8   8   STA $38           ; Store the one-hot mask for later release.
01:979F   8   8   TSB $1F64         ; Set the same global bit.
01:97A2   8   8   REP #$20
01:97A4  16   8   TYA
01:97A5  16   8   AND #$00FF
01:97A8  16   8   XBA               ; Compute slot times $80 via byte exchange and shift.
01:97A9  16   8   LSR A
01:97AA  16   8   CLC
01:97AB  16   8   ADC #$B800        ; Add base $B800.
01:97AE  16   8   STA $39           ; Save the 16-bit bank $7F offset.
01:97B0  16   8   SEP #$20
01:97B2   8   8   RTS
```

### 01:97B3

Publish the post-collision sample.

```asm
; Source    M   X   Instruction       Interpretation
01:97B3   8   8   REP #$20
01:97B5  16   8   PEA $067F
01:97B8  16   8   PLB               ; Set DB to $7F via the low byte of $067F.
01:97B9  16   8   LDY $3D           ; Y holds the current byte offset.
01:97BB  16   8   LDA $05
01:97BD  16   8   STA ($39),Y       ; Store integer X.
01:97BF  16   8   INY
01:97C0  16   8   INY
01:97C1  16   8   LDA $08
01:97C3  16   8   STA ($39),Y       ; Store integer Y two bytes later.
01:97C5  16   8   PLB               ; Restore bank $06 from the other stacked byte.
01:97C6  16   8   SEP #$20
01:97C8   8   8   TYA
01:97C9   8   8   CLC
01:97CA   8   8   ADC #$02          ; Add two more after the previous two increments.
01:97CC   8   8   AND #$7F
01:97CE   8   8   STA $3D           ; The parent cursor points to the next write.
01:97D0   8   8   RTS
```

### 80:CEF1

Choose the weapon pass.

```asm
; Source    M   X   Instruction       Interpretation
80:CEF1   8   8   LDA $1F35
80:CEF4   8   8   BEQ $80:CF10      ; A zero $1F35 skips both weapon and player-effect scans.
80:CEF6   8   8   LDA $1F25         ; Use $1F25 as the ordinary or restricted switch.
80:CEF9   8   8   BEQ $80:CF00      ; Zero selects the ordinary pass.
80:CEFB   8   8   JSR $D0C2         ; Nonzero selects the restricted weapon pass.
80:CEFE   8   8   BRA $80:CF03      ; Recheck the switch after the scan.
```

### 80:CF00

Weapon processing precedes effect sampling.

```asm
; Source    M   X   Instruction       Interpretation
80:CF00   8   8   JSR $D0A0         ; Ordinary player weapon pass.
80:CF03   8   8   LDA $1F25         ; Sample the same switch again.
80:CF06   8   8   BEQ $80:CF0D      ; Zero selects ordinary effects.
80:CF08   8   8   JSR $D124         ; Otherwise use restricted effects.
80:CF0B   8   8   BRA $80:CF10
```

### 80:CF0D

Ordinary player effects.

```asm
; Source    M   X   Instruction       Interpretation
80:CF0D   8   8   JSR $D107         ; Sample positions after weapon processing.
```

### 01:9622

Variant zero launch requests a second weapon.

```asm
; Source    M   X   Instruction       Interpretation
01:9622   8   8   LDA $0F
01:9624   8   8   BPL $01:9662      ; Until the current marker is set just advance the cursor.
01:9626   8   8   LDA #$02
01:9628   8   8   STA $02           ; Enter motion substate two.
01:962A   8   8   LDA #$01
01:962C   8   8   JSL $08C690       ; Use animation one.
01:9630   8   8   REP #$10
01:9632   8  16   LDY #$0001        ; Seed Y16 with one.
01:9635   8  16   JSL $00DB02       ; Try the weapon pool. This request is separate from the effect pool.
```

### 01:9639

Populate the sibling weapon record.

```asm
; Source    M   X   Instruction       Interpretation
01:9639   8  16   BNE $01:9660      ; On exhaustion still continue with the original parent.
01:963B   8  16   INC $0000,X       ; Activate a single sibling.
01:963E   8  16   LDA #$0B
01:9640   8  16   STA $000A,X       ; Sibling weapon ID $0B has its own history and possible followers.
01:9643   8  16   STA $0030,X
01:9646   8  16   TYA
01:9647   8  16   STA $000B,X       ; Variant is one, which skips this launch path.
01:964A   8  16   LDA $11
01:964C   8  16   STA $0011,X       ; Copy the heading and attributes.
01:964F   8  16   REP #$20
01:9651  16  16   LDA $05
01:9653  16  16   STA $0005,X       ; Copy integer X and Y only.
01:9656  16  16   LDA $08
01:9658  16  16   STA $0008,X
01:965B  16  16   SEP #$20
01:965D   8  16   DEY
01:965E   8  16   BNE $01:9635      ; Y starts at one so a successful request ends the loop.
01:9660   8  16   SEP #$10          ; Restore byte index width.
```

### 01:9662

Launch update tail.

```asm
; Source    M   X   Instruction       Interpretation
01:9662   8   8   JSL $08C673       ; Advance on pending launch or after the spawn attempt.
01:9666   8   8   RTS
```

### 01:9708

Impact starts a termination wave in the history.

```asm
; Source    M   X   Instruction       Interpretation
01:9708   8   8   LDA #$02
01:970A   8   8   STA $02           ; Next call enters the advance path.
01:970C   8   8   LDA #$3D
01:970E   8   8   JSL $00851E       ; Issue the impact cue request.
01:9712   8   8   LDA #$04
01:9714   8   8   JSL $08C690       ; Use animation four.
01:9718   8   8   STZ $3B
01:971A   8   8   REP #$20
01:971C  16   8   PEA $067F
01:971F  16   8   PLB               ; Set DB to $7F.
01:9720  16   8   LDY $3D
01:9722  16   8   LDA #$FFFF
01:9725  16   8   STA ($39),Y       ; Replace the X word at the current write position with $FFFF.
01:9727  16   8   PLB               ; Restore bank $06.
01:9728  16   8   SEP #$20
01:972A   8   8   RTS
```

### 00:DB67

Weapon-specific release.

```asm
; Source    M   X   Instruction       Interpretation
00:DB67   8   8   REP #$20
00:DB69  16   8   STZ $00           ; Clear activation and lifecycle words.
00:DB6B  16   8   STZ $02
00:DB6D  16   8   STZ $0E           ; Clear visibility and animation flags.
00:DB6F  16   8   STZ $2C           ; Also clear the word at +$2C. The history is not erased.
00:DB71  16   8   SEP #$20
00:DB73   8   8   RTL
```

### 08:B8C9

Ordinary weapon route.

```asm
; Source    M   X   Instruction       Interpretation
08:B8C9  16  16   STZ $0004         ; Default to table offset zero.
08:B8CC  16  16   LDA $59
08:B8CE  16  16   AND #$00FF
08:B8D1  16  16   CMP #$0004
08:B8D4  16  16   BNE $08:B902      ; Charge byte other than four skips the additional cost and charged offset.
```

### 08:B8FC

Map player selection to weapon ID.

```asm
; Source    M   X   Instruction       Interpretation
08:B8FC  16  16   LDA #$000B        ; The charged path adds eleven to the table index.
08:B8FF  16  16   STA $0004
08:B902  16  16   SEP #$20          ; Ordinary requests join with zero extra offset.
08:B904   8  16   LDA $33
08:B906   8  16   LSR A             ; Halve the even player selection. $0A yields menu index five.
08:B907   8  16   CLC
08:B908   8  16   ADC $0004
08:B90B   8  16   TAX
08:B90C   8  16   LDA $AF61,X       ; $06:AF66 contains $0B. The charged row at $06:AF71 gives $14.
08:B90F   8  16   BMI $08:B92D
08:B911   8  16   CMP #$20
08:B913   8  16   BNE $08:B923      ; ID $0B proceeds to record assignment.
```

### 08:B923

Write the weapon ID.

```asm
; Source    M   X   Instruction       Interpretation
08:B923   8  16   STA $000A,Y       ; Y16 addresses the allocated weapon slot. Store the selected byte at +$0A.
```

## Sources

- `docs/parity/x2-speed-burner/README.md`
- `docs/parity/x2-spin-wheel/README.md`
- `docs/parity/x2-bubble-splash/README.md`
- `tools/parity/extract_x2_strike_chain_source.py`
- `MegaEDXCore/Research/mmx2-crystal-snail.json`
- `XSharp.Tests/X2SpecialWeaponSlotTests.cs`
- `XSharp/Engine/NativeBubbleSplash.cs`
- `XSharp/Engine/NativeSpeedBurner.cs`
- `XSharp/Engine/NativePauseMenu.cs`
- `docs/parity/x2-strike-chain/README.md`

## Open questions

- The end condition is an X word of $FFFF. Offscreen history fill $7F00 and a negative cursor animation flag do not retire the child. With a stationary marker and ordinary passes, four or eight parent cursor advances expose it to the corresponding follower. The parent's first shutdown update writes a marker, then 30 subsequent updates advance the cursor before releasing its bit. Restricted passes and impact processing affect the elapsed frame count.
- The child trusts the parent slot and history base. This static trace did not establish behavior for stale parent links, cleanup outside the reviewed lifecycle or concurrent users of the same history. The $1F64 mask is also used by Bubble Splash. The inspected low-nibble scanner assumes its normal four-bit domain. Runtime high-bit coexistence was not tested.
- The XSharp and HunterBaseStudio mmx2-crystal-snail.json profiles both locate the restricted $0B48 scan at $00:D124. XSharp's slot tests exercise this pool for other weapons. Their coverage does not establish parity for this follower. No matching $01:844B implementation was identified in the reviewed native weapon paths. This review used static ROM and source evidence only.
