# X2 — Player-linked effect $0B, ground and air dash sparks in the small-slot pool

X2 USA 637079014421563283cded6aeaa0604597b2e33c. No type 1 ID $0B placement occurs in the stage inventory. The two bank $80 loops can run the same controller, with different eligibility checks. The first invocation snapshots the player position, sets the high bit of its own active byte and chooses a script from an unscaled parameter. The player producer accepts 0 for state $0E, 1 for ground dash $14 and 2 for air dash $54. Only the first tracks player movement. The latter two share a stationary script, but changing dash state retires either one. XSharp and HunterBaseStudio both have the player action byte in their mmx2-usa-runtime.json research. The child takes its action directly from global WRAM rather than storing an owner pointer. The delay bytes preceding a negative marker total 16 active advances for selector 0 and 14 for selectors 1 or 2. The next update retires before submission if the player state has not changed earlier. The display queue contains a DP address and is filled before the script tick, so the timing of the rendered pose cannot be deduced solely from that order.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Small effect direct page | +$00 | 1 | Allocator checks a zero header word. Activation sets 1, then initialization ORs $80 for the selective pass. | `00:DA9C`, `08:C23B`, `01:EB15`, `80:D035` |
| Small effect direct page | +$01 | 1 | Zero selects initialization, nonzero selects live behavior. Cleared as part of the header word on retirement. | `01:EB0D`, `01:EB11`, `00:DB5E` |
| Small effect direct page | +$05 | 2 | Integer X copied at initialization and refreshed only for parameter 0. | `01:EB2A`, `01:EB49`, `00:D85C` |
| Small effect direct page | +$08 | 2 | Integer Y copied at initialization and refreshed only for parameter 0. | `01:EB2F`, `01:EB4E`, `00:D86B` |
| Small effect direct page | +$0A | 1 | Local identifier $0B for the $F653 table. | `08:C240`, `80:D018`, `80:D03F` |
| Small effect direct page | +$0B | 1 | Raw unscaled selector for two parallel byte arrays. Re-read on live ticks. | `08:C24D`, `01:EB37`, `01:EB40` |
| Small effect direct page | +$0E | 1 | Presentation marker cleared outside the bounds. Bit 7 also permits resubmission. | `80:D016`, `80:D048`, `00:D87B`, `00:D882` |
| Small effect direct page | +$0F | 1 | Script flag. High bit releases this effect before the next submission, independently of the remaining delay. | `01:EB5A`, `08:C6CD`, `00:DB62` |
| Small effect direct page | +$11 | 1 | Producer ORs two player bytes. Initialization preserves mask $70 then sets $02. | `08:C247`, `01:EB1D`, `01:EB23` |
| Small effect direct page | +$12 | 1 | Submission dispatch byte offset two. | `01:EB1B`, `00:D886` |
| Small effect direct page | +$13 | 1 | Script countdown, decremented after submission. | `08:C677`, `08:C6C7` |
| Small effect direct page | +$14 | 2 | Current record pointer under temporary DB. Group base initially, then advances by three per ordinary expiry. | `08:C6A9`, `08:C6BD`, `08:C6C1`, `08:C681` |
| Small effect direct page | +$16 | 1 | Group $60 used to locate the script offsets. | `01:EB35`, `08:C697` |
| Small effect direct page | +$17 | 1 | Current record byte two with bit 7 set. | `08:C6D2`, `08:C6D6` |
| Small effect direct page | +$18 | 1 | Cleared during first invocation. | `01:EB17` |
| Global WRAM | $1F29 | 1 | Selects the pass over small slots. A fresh slot with active byte 1 cannot initialize under the selective pass. | `80:CF2F`, `80:D039` |
| Player direct page $09D8 | +$02 | 1 | Player action byte at $09DA. It must still match the expected action on every live update. | `01:EB52`, `01:EB55` |
| Player direct page $09D8 | +$69 | 1 | Part of the flag source passed to the small slot. | `08:C245` |
| Player direct page $09D8 | +$A2 | 1 | Other flag source combined with +$69. | `08:C243` |
| ROM under DB $06 | $E7D9 | 3 | Script selector bytes 0, 1 and 1. This is a byte array, not three addresses. | `01:EB39` |
| ROM under DB $06 | $E7DC | 3 | Expected player actions $0E, $14 and $54 in the same order. | `01:EB55` |
| WRAM | $00EA | 1 | Number of priority-two entries. Full queue suppresses insertion but not advancement. | `00:D8C5`, `00:D8D6` |
| WRAM | $0780 | 64 | Up to 32 direct page pointers indexed by twice the preceding count. | `00:D8D1` |
| ROM under DB $2F | $D16A | 4 | Two little-endian group-relative offsets $0004 and $0015 resolve to $2F:D16E and $2F:D17F. They require addition, unlike an absolute address. | `08:C6BD`, `08:C6BF` |
| Player direct page $09D8 | +$0F | 1 | Bit 6 is the spark request gate on the four dash paths. | `08:9CF6`, `08:9D77`, `08:ACF1`, `08:AD53` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:CF35` | `2D D0` | `80` | `80:D02D` | `80:CF34` | Selective pass near-call operand. |
| `80:CF3A` | `08 D0` | `80` | `80:D008` | `80:CF39` | Normal pass near-call operand. |
| `2F:A120` | `6A D1 2F` | encoded | `2F:D16A` | `08:C6A5` | Group $60 uses the $120-byte displacement from $2F:A000. Separate word and bank reads form this long base. |
| `00:D891` | `C5 D8` | `00` | `00:D8C5` | `00:D88C` | Offset 2 selects the second priority queue. |
| `08:9CFD` | `32 C2` | `08` | `08:C232` | `08:9CFC` | Dash producer near call with parameter 1. |
| `08:9D7E` | `32 C2` | `08` | `08:C232` | `08:9D7D` | Dash producer near call with parameter 2. |
| `08:ACF8` | `32 C2` | `08` | `08:C232` | `08:ACF7` | Dash producer near call with parameter 1. |
| `08:AD5A` | `32 C2` | `08` | `08:C232` | `08:AD59` | Dash producer near call with parameter 2. |
| `08:9A89` | `32 C2` | `08` | `08:C232` | `08:9A88` | Variant zero is a tail jump into the shared producer. |
| `08:9642` | `CD 99` | `08` | `08:99CD` | `08:9631` | Player action $0E, distinct from both dash paths. |
| `08:9648` | `70 9C` | `08` | `08:9C70` | `08:9631` | Player action $14, ground dash. |
| `08:9688` | `04 9D` | `08` | `08:9D04` | `08:9631` | Player action $54, air dash. |
| `08:99D2` | `D6 99` | `08` | `08:99D6` | `08:99CF` | Action $0E substate byte index $00 in program bank. |
| `08:99D4` | `1A 9A` | `08` | `08:9A1A` | `08:99CF` | Action $0E substate byte index $02 in program bank. |
| `80:F669` | `12 F7` | `80` | `80:F712` | `80:D01C` | Indexed $F653 dispatch word for local ID $0B. |
| `80:F713` | `0D EB 01` | encoded | `01:EB0D` | `80:F712` | Complete 24-bit JSL operand of the bank $80 bridge. |
| `80:D04D` | `59 D8 00` | encoded | `00:D859` | `80:D04C` | Selective unticked case and stride / JSL operand. |
| `01:EB3D` | `90 C6 08` | encoded | `08:C690` | `01:EB3C` | First call for $0B / JML operand. |
| `01:EB5F` | `5C DB 00` | encoded | `00:DB5C` | `01:EB5E` | Follow or retain, then retire / JML operand. |
| `01:EB63` | `59 D8 00` | encoded | `00:D859` | `01:EB62` | Ongoing effect / JSL operand. |
| `01:EB67` | `73 C6 08` | encoded | `08:C673` | `01:EB66` | Ongoing effect / JML operand. |
| `08:C236` | `97 DA 00` | encoded | `00:DA97` | `08:C235` | Producer in player bank / JSL operand. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D008

Normal small-slot pass

```asm
; Source    M   X   Instruction       Interpretation
80:D008   8   8   REP #$20
80:D00A  16   8   LDA #$1818        ; Load the first slot address in word A.
80:D00D  16   8   TCD               ; Set D to the current record.
80:D00E  16   8   SEP #$30          ; Reassert M8/X8.
80:D010   8   8   LDA $00
80:D012   8   8   BEQ $80:D01F      ; Skip empty records.
80:D014   8   8   LDA #$80
80:D016   8   8   TRB $0E           ; Clear prior submission bit.
80:D018   8   8   LDA $0A           ; Read ID from this slot and double it.
80:D01A   8   8   ASL A
80:D01B   8   8   TAX
80:D01C   8   8   JSR ($F653,X)     ; Indexed near call in program bank $80.
80:D01F   8   8   REP #$21          ; Widen A and clear carry.
80:D021  16   8   TDC
80:D022  16   8   ADC #$0020        ; Add 32 bytes.
80:D025  16   8   CMP #$1D18        ; Stop before $1D18, giving 40 slots.
80:D028  16   8   BCC $80:D00D
80:D02A  16   8   SEP #$30
80:D02C   8   8   RTS
```

### 80:D02D

Selective small-slot pass

```asm
; Source    M   X   Instruction       Interpretation
80:D02D   8   8   REP #$20
80:D02F  16   8   LDA #$1818        ; Same initial slot and stride as the normal pass.
80:D032  16   8   TCD
80:D033  16   8   SEP #$30          ; Force M8/X8 for tests.
80:D035   8   8   LDA $00
80:D037   8   8   BEQ $80:D050      ; Skip empty records.
80:D039   8   8   BPL $80:D048      ; Only negative active bytes reach dispatch.
80:D03B   8   8   LDA #$80
80:D03D   8   8   TRB $0E           ; Clear prior submission bit.
80:D03F   8   8   LDA $0A           ; Same doubled selector.
80:D041   8   8   ASL A
80:D042   8   8   TAX
80:D043   8   8   JSR ($F653,X)     ; Call through the identical $F653 table.
80:D046   8   8   BRA $80:D050      ; Continue to the increment.
```

### 80:D048

Selective unticked case and stride

```asm
; Source    M   X   Instruction       Interpretation
80:D048   8   8   LDA $0E
80:D04A   8   8   BPL $80:D050      ; Nonnegative +$0E skips presentation.
80:D04C   8   8   JSL $00D859       ; Submit an already marked record without calling its handler.
80:D050   8   8   REP #$21          ; Restore word A with carry clear.
80:D052  16   8   TDC
80:D053  16   8   ADC #$0020
80:D056  16   8   CMP #$1D18        ; Stop before $1D18.
80:D059  16   8   BCC $80:D032
80:D05B  16   8   SEP #$30          ; Leave both widths at eight bits.
80:D05D   8   8   RTS
```

### 01:EB0D

First call for $0B

```asm
; Source    M   X   Instruction       Interpretation
01:EB0D   8   8   LDA $01
01:EB0F   8   8   BNE $01:EB40      ; A nonzero phase selects later updates.
01:EB11   8   8   INC $01           ; Change zero to one.
01:EB13   8   8   LDA #$80
01:EB15   8   8   TSB $00           ; Set active bit 7 without losing other bits, admitting this slot to the selective pass.
01:EB17   8   8   STZ $18           ; Clear +$18.
01:EB19   8   8   LDA #$02
01:EB1B   8   8   STA $12           ; Write 2 to +$12.
01:EB1D   8   8   LDA $11
01:EB1F   8   8   AND #$70
01:EB21   8   8   ORA #$02
01:EB23   8   8   STA $11           ; Keep bits 4 through 6 and set bit 1.
01:EB25   8   8   REP #$20          ; Only widen A.
01:EB27  16   8   LDA $09DD
01:EB2A  16   8   STA $05           ; Copy player integer X.
01:EB2C  16   8   LDA $09E0
01:EB2F  16   8   STA $08           ; Copy player integer Y.
01:EB31  16   8   SEP #$20          ; Restore M8.
01:EB33   8   8   LDA #$60
01:EB35   8   8   STA $16           ; Select group $60.
01:EB37   8   8   LDX $0B           ; Load raw parameter into byte X.
01:EB39   8   8   LDA $E7D9,X       ; Fetch one script selector byte per parameter.
01:EB3C   8   8   JML $08C690       ; Tail-call the initializer, bypassing later update work.
```

### 01:EB40

Follow or retain, then retire

```asm
; Source    M   X   Instruction       Interpretation
01:EB40   8   8   LDX $0B           ; Parameter reloaded on every tick.
01:EB42   8   8   BNE $01:EB52      ; Nonzero retains spawn coordinates.
01:EB44   8   8   REP #$20
01:EB46  16   8   LDA $09DD
01:EB49  16   8   STA $05           ; Parameter zero overwrites integer X and Y from player again.
01:EB4B  16   8   LDA $09E0
01:EB4E  16   8   STA $08
01:EB50  16   8   SEP #$20
01:EB52   8   8   LDA $09DA         ; Read current player state.
01:EB55   8   8   CMP $E7DC,X       ; Compare with the parallel expected-state table indexed by raw parameter.
01:EB58   8   8   BNE $01:EB5E      ; A mismatch immediately releases the effect.
01:EB5A   8   8   LDA $0F
01:EB5C   8   8   BPL $01:EB62      ; A negative script flag also ends it before submission.
01:EB5E   8   8   JML $00DB5C       ; Tail-call release with byte registers.
```

### 01:EB62

Ongoing effect

```asm
; Source    M   X   Instruction       Interpretation
01:EB62   8   8   JSL $00D859       ; Submit position before the script clock changes.
01:EB66   8   8   JML $08C673       ; Tail-call the tick even if the screen test rejected the coordinates.
```

### 08:C232

Producer in player bank

```asm
; Source    M   X   Instruction       Interpretation
08:C232   8   8   STA $0000         ; Save the input parameter to scratch before allocation.
08:C235   8   8   JSL $00DA97       ; Request a small slot. Returns M8/X16.
```

### 08:C239

Player allocation result

```asm
; Source    M   X   Instruction       Interpretation
08:C239   8  16   BNE $08:C250      ; Failure skips all stores to X.
08:C23B   8  16   INC $0000,X       ; Increment an empty header.
08:C23E   8  16   LDA #$0B
08:C240   8  16   STA $000A,X       ; Type $0B in this pool.
08:C243   8  16   LDA $A2
08:C245   8  16   ORA $69
08:C247   8  16   STA $0011,X       ; Inherit flags from the OR of +$A2 and +$69.
08:C24A   8  16   LDA $0000
08:C24D   8  16   STA $000B,X       ; Copy the saved parameter.
08:C250   8  16   SEP #$10          ; Return to byte X.
08:C252   8   8   RTS
```

### 00:DA97

Small-record search

```asm
; Source    M   X   Instruction       Interpretation
00:DA97   8   8   REP #$30
00:DA99  16  16   LDX #$1818        ; First DP $1818.
00:DA9C  16  16   LDA $0000,X       ; A zero word header makes a record free.
00:DA9F  16  16   BEQ $00:DAFF      ; Success returns X16 and Z set.
00:DAA1  16  16   TXA
00:DAA2  16  16   CLC
00:DAA3  16  16   ADC #$0020        ; Add $20.
00:DAA6  16  16   TAX
00:DAA7  16  16   CPX #$1D18        ; End exclusive $1D18.
00:DAAA  16  16   BCC $00:DA9C
00:DAAC  16  16   SEP #$20
00:DAAE   8  16   LDA #$01          ; No slot gives A=1 with Z clear.
00:DAB0   8  16   RTL
```

### 00:DAFF

Found a free record

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set M8 and Z, keeping X16.
00:DB01   8  16   RTL
```

### 00:DB5C

Release

```asm
; Source    M   X   Instruction       Interpretation
00:DB5C   8   8   REP #$20
00:DB5E  16   8   STZ $00           ; Clear the two header words at offsets zero and two.
00:DB60  16   8   STZ $02
00:DB62  16   8   STZ $0E           ; Clear visibility and script flags together.
00:DB64  16   8   SEP #$20          ; Restore byte A.
00:DB66   8   8   RTL
```

### 00:D859

Screen range test

```asm
; Source    M   X   Instruction       Interpretation
00:D859   8   8   REP #$20
00:D85B  16   8   SEC
00:D85C  16   8   LDA $05
00:D85E  16   8   SBC $1E5D
00:D861  16   8   CLC
00:D862  16   8   ADC #$0020
00:D865  16   8   CMP #$0140
00:D868  16   8   BCS $00:D879      ; Unsigned X minus camera X plus 32 must be below 320.
00:D86A  16   8   SEC
00:D86B  16   8   LDA $08
00:D86D  16   8   SBC $1E60
00:D870  16   8   CLC
00:D871  16   8   ADC #$0010
00:D874  16   8   CMP #$0100
00:D877  16   8   BCC $00:D87E      ; Unsigned Y minus camera Y plus 16 must be below 256.
00:D879  16   8   SEP #$20
00:D87B   8   8   STZ $0E           ; Out of range clears +$0E without releasing the slot.
00:D87D   8   8   RTL
```

### 08:C690

Initial script selection

```asm
; Source    M   X   Instruction       Interpretation
08:C690   8   8   PHP               ; Save widths and DB.
08:C691   8   8   PHB
08:C692   8   8   REP #$30
08:C694  16  16   STA $000E         ; Temporary selector word, later masked to the low byte.
08:C697  16  16   LDA $16
08:C699  16  16   AND #$00FF
08:C69C  16  16   STA $000C         ; Save group $60.
08:C69F  16  16   ASL A
08:C6A0  16  16   CLC
08:C6A1  16  16   ADC $000C         ; Compute three times the group.
08:C6A4  16  16   TAX
08:C6A5  16  16   LDA $2FA000,X     ; Fetch group address word via $2F:A000 plus $120.
08:C6A9  16  16   STA $14
08:C6AB  16  16   SEP #$20
08:C6AD   8  16   LDA $2FA002,X     ; Fetch its bank byte.
08:C6B1   8  16   PHA
08:C6B2   8  16   PLB               ; Set DB for the indexed word lookup.
08:C6B3   8  16   REP #$20
08:C6B5  16  16   LDA $000E
08:C6B8  16  16   AND #$00FF
08:C6BB  16  16   ASL A             ; Double masked script selector.
08:C6BC  16  16   TAY
08:C6BD  16  16   LDA ($14),Y       ; Read a relative word via the group base.
08:C6BF  16  16   ADC $14           ; Add the group base to the relative word.
```

### 08:C673

Script countdown

```asm
; Source    M   X   Instruction       Interpretation
08:C673   8   8   PHP
08:C674   8   8   PHB
08:C675   8   8   SEP #$30
08:C677   8   8   DEC $13           ; Decrement delay before testing.
08:C679   8   8   BNE $08:C6D8      ; Keep the same record until zero.
08:C67B   8   8   LDA #$2F
08:C67D   8   8   PHA
08:C67E   8   8   PLB               ; Use bank $2F.
08:C67F   8   8   REP #$21
08:C681  16   8   LDA $14
08:C683  16   8   ADC #$0003        ; Advance by three bytes.
08:C686  16   8   LDY $0F
08:C688  16   8   BPL $08:C6C1      ; Normally select the next record. This effect checks the previous sign before calling.
08:C68A  16   8   STA $14
08:C68C  16   8   ADC ($14)         ; The signed-marker route adds an indirect displacement.
08:C68E  16   8   BRA $08:C6C1
```

### 80:CF2F

Scheduler selection

```asm
; Source    M   X   Instruction       Interpretation
80:CF2F   8   8   LDX $1F29         ; Global $1F29 distinguishes ordinary from selective scheduling.
80:CF32   8   8   BEQ $80:CF39      ; Zero selects the ordinary pass.
80:CF34   8   8   JSR $D02D         ; Nonzero runs the selective pass only.
80:CF37   8   8   BRA $80:CF3C
```

### 80:CF39

Ordinary scheduler branch

```asm
; Source    M   X   Instruction       Interpretation
80:CF39   8   8   JSR $D008         ; Call the normal scan once.
```

### 08:C6C1

Install or advance script record

```asm
; Source    M   X   Instruction       Interpretation
08:C6C1  16  16   STA $14           ; Write the new record pointer. X16 on installation and X8 on advancement, both reset next.
08:C6C3  16  16   SEP #$30
08:C6C5   8   8   LDA ($14)
08:C6C7   8   8   STA $13           ; Record byte zero is the countdown.
08:C6C9   8   8   LDY #$01
08:C6CB   8   8   LDA ($14),Y
08:C6CD   8   8   STA $0F           ; Record byte one supplies the flag tested by $01:EB5C.
08:C6CF   8   8   INY
08:C6D0   8   8   LDA ($14),Y
08:C6D2   8   8   STA $17           ; Record byte two is stored separately.
08:C6D4   8   8   LDA #$80
08:C6D6   8   8   TSB $17
08:C6D8   8   8   PLB
08:C6D9   8   8   PLP               ; Restore caller widths.
```

### 08:C6DA

Script helper return

```asm
; Source    M   X   Instruction       Interpretation
08:C6DA   8   8   RTL               ; Both paths return via the original long call from $80:F712.
```

### 00:D87E

Submission path

```asm
; Source    M   X   Instruction       Interpretation
00:D87E  16   8   SEP #$20
00:D880   8   8   LDA #$81
00:D882   8   8   STA $0E           ; Set marker $81.
00:D884   8   8   SEP #$30
00:D886   8   8   LDX $12           ; Use the local priority byte, here 2.
00:D888   8   8   BPL $00:D88C
00:D88A   8   8   LDX #$0A
00:D88C   8   8   JMP ($D88F,X)     ; Program-bank dispatch by byte offset.
```

### 00:D8C5

Priority-two queue

```asm
; Source    M   X   Instruction       Interpretation
00:D8C5   8   8   LDA $00EA
00:D8C8   8   8   CMP #$20
00:D8CA   8   8   BCS $00:D8D9      ; Skip insertion when the list already has 32 entries.
00:D8CC   8   8   ASL A             ; Double the count for a word index.
00:D8CD   8   8   TAX
00:D8CE   8   8   REP #$20
00:D8D0  16   8   TDC
00:D8D1  16   8   STA $0780,X       ; Insert the effect DP, not the pose, at $0780+2*count.
00:D8D4  16   8   SEP #$20
00:D8D6   8   8   INC $00EA         ; Increment only after insertion.
00:D8D9   8   8   RTL
```

### 08:9CF6

Dash emission variant 1

```asm
; Source    M   X   Instruction       Interpretation
08:9CF6   8   8   BIT $0F           ; Test player script flags.
08:9CF8   8   8   BVC $08:9CFF      ; V clear skips the request.
08:9CFA   8   8   LDA #$01          ; Pass selector 1.
08:9CFC   8   8   JSR $C232         ; Attempt a small slot once.
08:9CFF   8   8   LDA #$5C
08:9D01   8   8   JMP $B930
```

### 08:9D77

Dash emission variant 2

```asm
; Source    M   X   Instruction       Interpretation
08:9D77   8   8   BIT $0F           ; Test player script flags.
08:9D79   8   8   BVC $08:9D80      ; V clear skips the request.
08:9D7B   8   8   LDA #$02          ; Pass selector 2.
08:9D7D   8   8   JSR $C232         ; Attempt a small slot once.
08:9D80   8   8   LDA #$5C
08:9D82   8   8   JMP $B930
```

### 08:ACF1

Dash emission variant 1

```asm
; Source    M   X   Instruction       Interpretation
08:ACF1   8   8   BIT $0F           ; Test player script flags.
08:ACF3   8   8   BVC $08:ACFA      ; V clear skips the request.
08:ACF5   8   8   LDA #$01          ; Pass selector 1.
08:ACF7   8   8   JSR $C232         ; Attempt a small slot once.
08:ACFA   8   8   JMP $C65F
```

### 08:AD53

Dash emission variant 2

```asm
; Source    M   X   Instruction       Interpretation
08:AD53   8   8   BIT $0F           ; Test player script flags.
08:AD55   8   8   BVC $08:AD5C      ; V clear skips the request.
08:AD57   8   8   LDA #$02          ; Pass selector 2.
08:AD59   8   8   JSR $C232         ; Attempt a small slot once.
08:AD5C   8   8   JMP $C65F
```

### 08:9A8B

No emission

```asm
; Source    M   X   Instruction       Interpretation
08:9A8B   8   8   RTS               ; Return without allocating.
```

### 08:962F

Player state dispatch

```asm
; Source    M   X   Instruction       Interpretation
08:962F   8   8   LDX $02           ; +$02 addresses $09DA with D=$09D8.
08:9631   8   8   JMP ($9634,X)     ; Use an even offset directly.
```

### 08:99CD

Action $0E selector

```asm
; Source    M   X   Instruction       Interpretation
08:99CD   8   8   LDX $03
08:99CF   8   8   JMP ($99D2,X)     ; Separate player substates from the small-slot parameter.
```

### 08:9A7A

Moving effect request

```asm
; Source    M   X   Instruction       Interpretation
08:9A7A   8   8   LDA $0F
08:9A7C   8   8   LSR A
08:9A7D   8   8   BCC $08:9A8B      ; Require player script bit 0.
08:9A7F   8   8   LDA $1FD0
08:9A82   8   8   BIT #$04
08:9A84   8   8   BNE $08:9A8B      ; Inhibit while global $1FD0 bit 2 is set.
08:9A86   8   8   LDA #$00          ; Pass selector zero.
08:9A88   8   8   JMP $C232         ; Tail-jump to the shared small allocator wrapper.
```

### 80:F712

Bank $80 trampoline

```asm
; Source    M   X   Instruction       Interpretation
80:F712   8   8   JSL $01EB0D       ; Long call into bank $01.
80:F716   8   8   RTS               ; Return to the pool caller.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `docs/parity/native-code/x2/x2-player-states.md`
- `docs/parity/native-code/x2/x2-air-dash.md`
- `docs/parity/native-code/x2/x2-actor-jelly-seeker.md`
- `MegaEDXCore/Research/mmx2-usa-runtime.json`
- `XSharp.Gameplay.X2/NativeDashEffects.cs`
- `XSharp.Gameplay.X2/NativeWallSlideDust.cs`
- `XSharp.Gameplay.X2/X2DashEffectControl.cs`
- `XSharp.Tests/X2DashEffectTests.cs`
- `XSharp.Gameplay.X2/PlayerWeaponController.cs`

## Open questions

- X2DashEffectControl.Step requests a spark at age four while still dashing. The native trigger is player script bit 6 on four distinct paths, with a separate small-slot capacity check at $08:C239. A fixed age is not proof of equivalent timing when scripts or scheduling differ.
- NativeDashSpark uses group 96, script 1 and a PlayerOwner.Dashing check. This describes the stationary effect but does not itself test the exact action $14 versus $54 or implement the moving parameter zero path. No assumption about all other host classes is required.
- No emulator trace. The source tables use the normal DB $06 convention. No bounds check is visible for other parameter values. Slot pressure, dispatch order relative to a state change and screen queue consumption remain runtime checks.
- PlayerWeaponController supplies current dashing qualified by !AirborneDash(player) to dashEffects.Step. Compare the native $08:9D7D and $08:AD59 variant-two calls against that path. Existing ground schedule fixtures alone do not settle the air case. NativeWallSlideDust already initializes without a tick and retires at a pre-advance marker.
