# X2 — Ostrich wall conversion, map changes and ramp contact

X2 USA SHA-1 637079014421563283cded6aeaa0604597b2e33c. ID $52 uses the four-state wall and ramp controller in bank $29. The type 3 pass scans fifteen $40-byte records from $0D18 to $10D8 exclusive. Byte A and indexes follow the dispatcher SEP #$30. The $80 table mirrors bank $00. Indexed descriptor and damage reads use DBR $06. The map helper temporarily uses bank $04. The six stage 07 records have decimal index, subtype in hex and original X,Y as follows. 1/$00 (351,5056), 65/$80 (3168,5024), 71/$80 (3936,5024), 76/$80 (4448,5024), 81/$01 (4959,4960), 85/$02 (5343,4832). Three high-bit records start as ramps. The others can be damaged unless a shared flag already selects the ramp. A lethal hit still tests contact on the hit update. Four subsequent eligible updates decrement the timer and the fifth applies the map changes. Contact with the resulting ramp starts on a later update. Its target player Y is actor Y minus 24 minus floor((player X minus adjusted X)/2). The controller has no independent child allocation.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 actor at D | +$01 | 1 | Even main offset. Zero initializes, two is intact, four is converting or a ramp, and six retires on the next eligible dispatch. | `29:97E7`, `29:9824`, `29:983E`, `29:984B`, `29:9872`, `29:98A8` |
| Type 3 actor at D | +$02 | 1 | State four secondary offset. Zero delays, two enters the map operation directly, four runs the ramp. This controller normally reaches the map by branching from zero, without writing two. | `29:9826`, `29:9840`, `29:9874`, `29:98AB`, `29:98F4` |
| Type 3 actor at D | +$03 | 1 | Companion byte cleared at initialization and at the lethal transition. No local branch reads it. | `29:9828`, `29:9876` |
| Type 3 actor at D | +$05 | 2 | Integer origin X shifted left 16 pixels on initialization. Queuing the completed ramp temporarily adds 32. | `29:97FC`, `29:98C6`, `29:9912`, `29:9922`, `29:992D` |
| Type 3 actor at D | +$08 | 2 | Integer Y in pixels. The map origin uses Y minus 32. Ramp height starts from Y minus 24. | `29:98C9`, `29:9947` |
| Type 3 actor at D | +$0A | 1 | Type 3 selector $52, decimal 82 in the stage package. | `80:D221`, `00:DA2A` |
| Type 3 actor at D | +$0B | 1 | Bit seven starts in ramp mode regardless of persistence. With bit seven clear this byte indexes $1F54 and distinguishes recipe seven from ten. | `29:982C`, `29:98D4`, `29:98E2` |
| Type 3 actor at D | +$11 | 1 | Initial flags are ORed back on intact updates. A positive hit clears bits one through three. | `00:DA42`, `29:9804`, `29:9850`, `29:985C` |
| Type 3 actor at D | +$12 | 1 | Queue selector two, used by $00:D884 after the wider visibility test. | `29:980A` |
| Type 3 actor at D | +$20 | 2 | Bank-relative descriptor $D852 assembled with separate low and high byte stores. | `29:9816`, `29:981A` |
| Type 3 actor at D | +$26 | 1 | Raw contact field set to $FF. The explicit wall path uses solid correction and a distinct ride overlap test. | `29:9812` |
| Type 3 actor at D | +$27 | 1 | Health starts at fifteen. The ordinary damage path masks bit seven before subtraction and marks the result with bit seven. | `29:980E`, `08:DAFD`, `08:DB09`, `08:DB28`, `08:DB36` |
| Type 3 actor at D | +$28 | 1 | Default damage selector $03 is read by the common response table. It is separate from the HP value $0F. | `00:DA28`, `08:DAB2` |
| Type 3 actor at D | +$2C | 1 | Local contact bitmask seeded with $80, unlike the absolute scratch coordinate at $002C. | `29:988C`, `29:9892` |
| Type 3 actor at D | +$33 | 1 | Saved OR mask for intact object flags. | `29:9806`, `29:984E` |
| Type 3 actor at D | +$34 | 1 | Remaining delay count in eligible state-four updates. Four decrements and then a zero-entry check. | `29:982A`, `29:9868`, `29:98BA`, `29:98BF` |
| Low WRAM | $1F54 | 3 | Observed stage-seven persistence bytes for nonnegative subtypes zero, one and two. A nonzero value starts the slot directly as a ramp. Subtype $80 never reads or writes index zero under normal control flow. | `29:9831`, `29:98E9` |
| Low WRAM | $0CF4 | 1 | Bitwise OR with $03 on overlap against the fixed record at $0CC8. The main routine does not allocate that record. | `29:987A`, `29:9887` |
| Player at $09D8 | +$05 | 2 | Current integer X. With adjusted origin X the accepted span is X+1 through X+56 inclusive. | `29:992F`, `29:9938`, `29:993D` |
| Player at $09D8 | +$08 | 2 | Current integer Y. A value from target+1 through target+64 is replaced by the computed target without a fractional write. | `29:9951`, `29:995D`, `29:9965` |
| Player at $09D8 | +$24 | 2 | Previous integer Y is synchronized after snapping. | `29:9968` |
| Player at $09D8 | +$2C | 1 | Set bit two on a valid ramp correction without clearing the other contact bits. | `29:996F` |
| Low WRAM | $002C | 4 | Two absolute origin words for the foreground command. They are addressed in direct page zero inside the map service. | `29:98C6`, `29:98CF`, `2A:A896`, `2A:A89F` |
| Low WRAM | $1FAD | 1 | Low byte gives the stage index. Stage seven selects the word at $04:DE32. | `2A:A826`, `2A:A829` |
| ROM bank $06 | $D852 | 4 | Signed center offsets (0,-32), unsigned half extents (8,35). The top and bottom are at actor Y minus 67 and actor Y plus three. | `29:9816`, `29:981A`, `29:987D` |
| ROM bank $06 | $F3AA | 2 | Row three directory word $0124, relative to $06:F3A4. It leads to $06:F4C8 before adding the weapon ID. | `08:DAB7`, `08:DAB9`, `08:DABD`, `08:DAD4` |
| ROM bank $04 | $DE32 | 2 | Relative displacement $00AA from $04:DE24 to stage-seven directory $04:DECE. The recipe selector supplies a second doubled index. | `2A:A818`, `2A:A82F`, `2A:A833` |
| Map recipe in bank $04 | +$00 | 1 | Both rows start with layer one. The following commands have seven-byte stride and finish with zero. | `2A:A847`, `2A:A84E`, `2A:A84F`, `2A:A862` |
| Map command in bank $04 | +$00 | 1 | The run count is (control AND $7F) shifted right once. Bit zero selects vertical instead of horizontal. $86, $8A and $84 make three horizontal runs of three, five and two cells. | `2A:A873`, `2A:A875`, `2A:A87A`, `2A:A888`, `2A:A88F` |
| Map command in bank $04 | +$01 | 4 | Signed X and Y offsets in pixels, respectively (32,0), (0,16) and (0,32) for both wall recipes. | `2A:A893`, `2A:A896`, `2A:A89C`, `2A:A89F` |
| Map command in bank $04 | +$05 | 2 | Relative displacement to a sequence of word map entries. The three offsets from the recipe start are $17, $1D and $27. | `2A:A8A5`, `2A:A8A8`, `2A:A8AA`, `2A:A8C2` |
| Foreground storage | $7E:2800 + X | 2 | One word per cell. The placement addresses come from the current scene layout and local pixel positions. The loop advances sixteen pixels between cells. | `2A:A8B3`, `2A:A8C4`, `2A:A8D6`, `2A:A8D9` |
| Type 3 actor at D | +$0C | 2 | Optional offset in bank $7E of the placement latch cleared by the shared retirement path at $00:DB4B. The local status clears cover +$00..+$03 and +$0E..+$0F. | `29:98FA` |
| Type 3 actor at D | +$22 | 4 | Previous integer X and Y, saved before normal dispatch. The displacement helper can add the object movement to the player when the low contact bits are nonzero. | `80:D215`, `80:D219`, `29:9898` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:DEDC` | `18 E5` | `04` | `04:E518` | `2A:A833` | Stage seven selector seven. DBR is explicitly $04. The stage directory displacement $00AA at $04:DE32 plus twice seven indexes this entry. |
| `04:DEE2` | `73 E5` | `04` | `04:E573` | `2A:A833` | Stage seven selector ten, used by placed nonzero, nonnegative subtypes one and two on conversion. |
| `08:D7BC` | `65 D8 08` | encoded | `08:D865` | `08:D7BB` | The common overlap service receives D as receiver and X as candidate. |
| `08:D7C2` | `9B DA` | `08` | `08:DA9B` | `08:D7C1` | Carry set enters shared damage resolution. |
| `08:DAFA` | `1E 85 00` | encoded | `00:851E` | `08:DAF9` | Shared command call. |
| `08:DB0E` | `1E 85 00` | encoded | `00:851E` | `08:DB0D` | Shared feedback call. |
| `08:DB5E` | `91 E1 08` | encoded | `08:E191` | `08:DB5D` | Compute impact coordinates. |
| `29:97EC` | `F4 97` | `29` | `29:97F4` | `29:97E9` | Main state +$00, program-bank word. |
| `29:97EE` | `43 98` | `29` | `29:9843` | `29:97E9` | Main state +$02, program-bank word. |
| `29:97F0` | `A0 98` | `29` | `29:98A0` | `29:97E9` | Main state +$04, program-bank word. |
| `29:97F2` | `FA 98` | `29` | `29:98FA` | `29:97E9` | Main state +$06, program-bank word. |
| `29:9801` | `22 DA 00` | encoded | `00:DA22` | `29:9800` | Common initialization sets response selector three at +$28. |
| `29:981F` | `90 C6 08` | encoded | `08:C690` | `29:981E` | Initialize local sequence zero. |
| `29:9839` | `90 C6 08` | encoded | `08:C690` | `29:9838` | Select sequence two for either preconverted path. |
| `29:9844` | `13 D8 00` | encoded | `00:D813` | `29:9843` | Carry clear requires camera-relative integer X in [-64,319] and Y in [-64,287] using wrapped word arithmetic. |
| `29:9853` | `9A D7 08` | encoded | `08:D79A` | `29:9852` | Run the shared weapon scan. |
| `29:9863` | `90 C6 08` | encoded | `08:C690` | `29:9862` | Select sequence one. |
| `29:986D` | `1E 85 00` | encoded | `00:851E` | `29:986C` | Submit the shared command. |
| `29:987E` | `65 D8 08` | encoded | `08:D865` | `29:987D` | Check overlap against its nonzero descriptor. |
| `29:988F` | `7F CC 08` | encoded | `08:CC7F` | `29:988E` | Run shared solid player correction. |
| `29:9899` | `2E CD 08` | encoded | `08:CD2E` | `29:9898` | Apply current minus previous object integer movement to the player. |
| `29:989D` | `FE 98 29` | encoded | `29:98FE` | `29:989C` | Use the common visibility and queue tail. |
| `29:98A1` | `13 D8 00` | encoded | `00:D813` | `29:98A0` | Check the adjusted origin, before the later temporary X shift. |
| `29:98B1` | `FE 98 29` | encoded | `29:98FE` | `29:98B0` | The queue tail observes any new +$02 written on this same update. |
| `29:98B4` | `BA 98` | `29` | `29:98BA` | `29:98AD` | Converted substate +$00, program-bank word. |
| `29:98B6` | `C2 98` | `29` | `29:98C2` | `29:98AD` | Converted substate +$02, program-bank word. |
| `29:98B8` | `F7 98` | `29` | `29:98F7` | `29:98AD` | Converted substate +$04, program-bank word. |
| `29:98DF` | `11 A8 2A` | encoded | `2A:A811` | `29:98DE` | Apply the selected stage-relative recipe using the two scratch coordinates. |
| `29:98EF` | `90 C6 08` | encoded | `08:C690` | `29:98EE` | Select the converted sequence. |
| `29:98F8` | `2B 99` | `29` | `29:992B` | `29:98F7` | Tail-call the slope contact check, returning to $98B0. |
| `29:98FB` | `4B DB 00` | encoded | `00:DB4B` | `29:98FA` | Release the backing placement latch if present, then clear the local activation, state and trailing words. There is no dedicated persistence-table clear here. |
| `29:9917` | `34 D8 00` | encoded | `00:D834` | `29:9916` | The wider queue window accepts relative X in [-96,351] and Y in [-80,303]. This path uses temporarily shifted X. |
| `29:9928` | `34 D8 00` | encoded | `00:D834` | `29:9927` | Use the normal actor origin when not in state four, substate four. |
| `2A:A84C` | `EB A8` | `2A` | `2A:A8EB` | `2A:A84B` | Empty recipe exits after restoring the caller state. |
| `2A:A8B4` | `28 CC 08` | encoded | `08:CC28` | `2A:A8B3` | For these two recipes obtain the foreground cell offset. |
| `2A:A8C9` | `EF A8` | `2A` | `2A:A8EF` | `2A:A8C8` | Call the shared transfer bookkeeping helper. |
| `2A:A8E6` | `5A A9` | `2A` | `2A:A95A` | `2A:A8E5` | Submit pending transfer work. |
| `2A:A8E9` | `67 A8` | `2A` | `2A:A867` | `2A:A8E8` | Read the next seven-byte command. |
| `80:FC32` | `F4 FD` | `80` | `80:FDF4` | `80:D225` | Type 3 ID $52 gives word offset $A4 in the $80:FB8E directory. Bank $00 is the corresponding LoROM mirror. |
| `80:FDF5` | `E7 97 29` | encoded | `29:97E7` | `80:FDF4` | Long call with the active actor in D and both register widths at eight bits. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:DA22

Shared type 3 initialization used by the wall.

```asm
; Source    M   X   Instruction       Interpretation
00:DA22   8   8   LDA #$02
00:DA24   8   8   STA $01           ; Set the common active state.
00:DA26   8   8   LDA #$03
00:DA28   8   8   STA $28           ; Default weapon response selector is $03. Health is assigned separately by the wall.
00:DA2A   8   8   LDA $0A
00:DA2C   8   8   DEC A
00:DA2D   8   8   ASL A
00:DA2E   8   8   TAX               ; The byte offset is twice (ID minus one), here $A2.
00:DA2F   8   8   LDA $A34D,X
00:DA32   8   8   STA $16           ; The $06:A3EF byte selects local sequence metadata.
00:DA34   8   8   LDA $A34E,X
00:DA37   8   8   TAX               ; The next byte indexes the shared lookup arrays.
00:DA38   8   8   LDA $7F8200,X
00:DA3C   8   8   STA $18           ; Save the first resolved metadata byte.
00:DA3E   8   8   LDA $7F8300,X
00:DA42   8   8   STA $11           ; Store initial flags later copied at $29:9806.
00:DA44   8   8   STZ $30           ; Clear the weapon gate.
00:DA46   8   8   REP #$20
00:DA48  16   8   STZ $1A           ; Clear all three movement words with word A.
00:DA4A  16   8   STZ $1C
00:DA4C  16   8   STZ $1E
00:DA4E  16   8   SEP #$20          ; Return with both widths at eight.
00:DA50   8   8   RTL
```

### 08:D7BB

Weapon overlap dispatch with the candidate in X.

```asm
; Source    M   X   Instruction       Interpretation
08:D7BB   8  16   JSL $08D865       ; The common overlap service receives D as receiver and X as candidate.
08:D7BF   8  16   BCC $08:D7C4      ; Carry clear continues scanning.
08:D7C1   8  16   JMP $DA9B         ; Carry set enters shared damage resolution.
```

### 08:DA9B

Capture the weapon number before the table lookup.

```asm
; Source    M   X   Instruction       Interpretation
08:DA9B   8  16   REP #$20          ; Use word A with the candidate record in X.
08:DA9D  16  16   STX $1F30         ; Save its address.
08:DAA0  16  16   LDA $000A,X
08:DAA3  16  16   AND #$00FF
08:DAA6  16  16   STA $0000         ; Save its zero-extended weapon number.
08:DAA9  16  16   CMP #$0007
08:DAAC  16  16   BNE $08:DAB2      ; Only ID seven receives the receiver pointer.
08:DAAE  16  16   TDC
08:DAAF  16  16   STA $0038,X       ; Publish the receiver address in candidate +$38.
```

### 08:DAB2

Resolve a shared collision response with indexes still at word width.

```asm
; Source    M   X   Instruction       Interpretation
08:DAB2  16  16   LDA $28           ; Load the receiver row selected by +$28.
08:DAB4  16  16   AND #$00FF        ; Mask away the high byte.
08:DAB7  16  16   ASL A             ; Double it for a relative word lookup.
08:DAB8  16  16   TAY
08:DAB9  16  16   LDA $F3A4,Y       ; For row three the word at $06:F3AA is $0124.
08:DABC  16  16   CLC
08:DABD  16  16   ADC $0000         ; Add the candidate weapon ID saved in absolute scratch.
08:DAC0  16  16   TAY
08:DAC1  16  16   SEP #$20
08:DAC3   8  16   STZ $0005         ; Clear the secondary return flag.
08:DAC6   8  16   LDA $0000
08:DAC9   8  16   STA $1F2F         ; Save the weapon ID.
08:DACC   8  16   LDA #$01
08:DACE   8  16   STA $0004         ; Initialize the main result to one.
08:DAD1   8  16   LDA #$00
08:DAD3   8  16   XBA
08:DAD4   8  16   LDA $F3A4,Y       ; Read at table base plus offset plus ID, giving $06:F4C8 plus ID for this wall.
08:DAD7   8  16   BPL $08:DAE7      ; Values with bit seven set use a separate response path. The ordinary debit is below $80.
```

### 08:DAE7

Resolve an ordinary weapon column.

```asm
; Source    M   X   Instruction       Interpretation
08:DAE7   8  16   BNE $08:DAEC      ; Nonzero ordinary values keep the initial positive result.
08:DAE9   8  16   STZ $0004         ; Zero suppresses it.
08:DAEC   8  16   LDA $1F2F
08:DAEF   8  16   CMP #$19
08:DAF1   8  16   BEQ $08:DAF7      ; Weapon numbers $19 and $1A use an extra command before subtraction.
08:DAF3   8  16   CMP #$1A
08:DAF5   8  16   BNE $08:DAFD      ; Other numbers proceed directly to the debit.
08:DAF7   8  16   LDA #$34
08:DAF9   8  16   JSL $00851E       ; Shared command call.
```

### 08:DAFD

Ordinary positive weapon entry against the receiver.

```asm
; Source    M   X   Instruction       Interpretation
08:DAFD   8  16   LDA $27
08:DAFF   8  16   AND #$7F          ; Mask the high HP flag.
08:DB01   8  16   SEC
08:DB02   8  16   SBC $F3A4,Y       ; Subtract the row value at this weapon index.
08:DB05   8  16   BMI $08:DB28      ; A negative result reaches the lethal path.
08:DB07   8  16   BEQ $08:DB28      ; Exact depletion is also lethal.
08:DB09   8  16   STA $27           ; Otherwise retain the positive remainder.
08:DB0B   8  16   LDA #$20
08:DB0D   8  16   JSL $00851E       ; Shared feedback call.
08:DB11   8  16   LDA #$08
08:DB13   8  16   STA $0001,X       ; Set projectile state eight and clear its nested state.
08:DB16   8  16   STZ $0002,X
08:DB19   8  16   STZ $0003,X
08:DB1C   8  16   LDA $000A,X
08:DB1F   8  16   CMP #$0F
08:DB21   8  16   BEQ $08:DB34      ; Projectile ID $0F skips the gate increment.
08:DB23   8  16   INC $0030,X       ; Increment the other projectile gates.
08:DB26   8  16   BRA $08:DB34      ; Join the hit-flag path.
```

### 08:DB28

Ordinary lethal response.

```asm
; Source    M   X   Instruction       Interpretation
08:DB28   8  16   STZ $27           ; Clear the actor health byte.
08:DB2A   8  16   LDA #$FF
08:DB2C   8  16   STA $0004         ; Set the primary return value to $FF.
08:DB2F   8  16   LDA #$06
08:DB31   8  16   STA $0001,X       ; Set projectile state six.
08:DB34   8  16   LDA #$80
08:DB36   8  16   TSB $27           ; Set the health flag bit after either ordinary hit result.
```

### 08:DB54

Save the result around contact point calculation.

```asm
; Source    M   X   Instruction       Interpretation
08:DB54   8  16   LDA $0004
08:DB57   8  16   PHA               ; Push the primary weapon result.
08:DB58   8  16   LDA $0005
08:DB5B   8  16   PHA               ; Save the secondary return value independently.
08:DB5C   8  16   PHX
08:DB5D   8  16   JSL $08E191       ; Compute impact coordinates.
08:DB61   8  16   PLX
08:DB62   8  16   REP #$20
08:DB64  16  16   LDA $0000
08:DB67  16  16   STA $0033,X       ; Store impact X on the weapon.
08:DB6A  16  16   LDA $0002
08:DB6D  16  16   STA $0035,X       ; Store impact Y on the weapon.
```

### 08:DB70

Final hit return after contact-point processing.

```asm
; Source    M   X   Instruction       Interpretation
08:DB70  16  16   SEP #$30          ; Restore both byte widths.
08:DB72   8   8   PLA
08:DB73   8   8   BEQ $08:DB77      ; Only a nonzero secondary result forces V set.
08:DB75   8   8   SEP #$40
08:DB77   8   8   PLA               ; Restore the primary result and its N/Z flags, consumed by the wall branch at $29:9856.
08:DB78   8   8   RTL               ; Return to the caller of the shared weapon test.
```

### 29:97E7

Choose an even byte offset in the four-word main table.

```asm
; Source    M   X   Instruction       Interpretation
29:97E7   8   8   LDX $01           ; Read state without multiplying it.
29:97E9   8   8   JMP ($97EC,X)     ; Offsets zero, two, four and six select initialization, intact wall, conversion or ramp, and retirement.
```

### 29:97F4

Shift the event origin once and decide whether the wall is initially intact.

```asm
; Source    M   X   Instruction       Interpretation
29:97F4   8   8   REP #$20          ; Widen A only.
29:97F6  16   8   LDA $05
29:97F8  16   8   SEC
29:97F9  16   8   SBC #$0010        ; Subtract sixteen pixels from the integer X word.
29:97FC  16   8   STA $05           ; Store the adjusted X without changing the fractional byte.
29:97FE  16   8   SEP #$20
29:9800   8   8   JSL $00DA22       ; Common initialization sets response selector three at +$28.
29:9804   8   8   LDA $11
29:9806   8   8   STA $33           ; Remember the initial flags for later OR restoration.
29:9808   8   8   LDA #$02
29:980A   8   8   STA $12           ; Set queue selector two.
29:980C   8   8   LDA #$0F
29:980E   8   8   STA $27           ; Set health to fifteen. This writes +$27.
29:9810   8   8   LDA #$FF
29:9812   8   8   STA $26           ; Set +$26 to $FF.
29:9814   8   8   LDA #$52
29:9816   8   8   STA $20           ; Begin constructing descriptor $D852.
29:9818   8   8   LDA #$D8
29:981A   8   8   STA $21           ; Complete the pointer to a rectangle centered 32 pixels above the adjusted origin.
29:981C   8   8   LDA #$00
29:981E   8   8   JSL $08C690       ; Initialize local sequence zero.
29:9822   8   8   LDA #$02
29:9824   8   8   STA $01           ; Choose state two by default.
29:9826   8   8   STZ $02           ; Reset both subordinate bytes.
29:9828   8   8   STZ $03
29:982A   8   8   STZ $34           ; Clear the conversion timer.
29:982C   8   8   LDA $0B
29:982E   8   8   BMI $29:9836      ; Any subtype with bit seven set bypasses both the intact state and the persistence read.
29:9830   8   8   TAX
29:9831   8   8   LDA $1F54,X       ; Read the flag at $1F54 plus the nonnegative subtype.
29:9834   8   8   BEQ $29:9842      ; A zero flag returns in the intact state.
29:9836   8   8   LDA #$02
29:9838   8   8   JSL $08C690       ; Select sequence two for either preconverted path.
29:983C   8   8   LDA #$04
29:983E   8   8   STA $01           ; Enter state four.
29:9840   8   8   STA $02           ; Set substate four too. This bypasses map writes and the delay.
29:9842   8   8   RTL
```

### 29:9843

Cull the intact state before testing weapons.

```asm
; Source    M   X   Instruction       Interpretation
29:9843   8   8   JSL $00D813       ; Carry clear requires camera-relative integer X in [-64,319] and Y in [-64,287] using wrapped word arithmetic.
29:9847   8   8   BCC $29:984E      ; Carry clear continues the intact interaction.
29:9849   8   8   LDA #$06
29:984B   8   8   STA $01           ; Schedule state six. No direct cleanup on this update.
29:984D   8   8   RTL
```

### 29:984E

Check the shared weapon result.

```asm
; Source    M   X   Instruction       Interpretation
29:984E   8   8   LDA $33
29:9850   8   8   TSB $11           ; OR saved bits into +$11, retaining any other bits already set.
29:9852   8   8   JSL $08D79A       ; Run the shared weapon scan.
29:9856   8   8   BEQ $29:9878      ; Zero skips hit-specific changes.
29:9858   8   8   BMI $29:9860      ; A negative result starts the conversion.
29:985A   8   8   LDA #$0E
29:985C   8   8   TRB $11           ; Clear bits $0E on a positive result.
29:985E   8   8   BRA $29:9878      ; Continue through the common interaction even after this hit.
```

### 29:9860

Latch a lethal hit but retain same-update collision.

```asm
; Source    M   X   Instruction       Interpretation
29:9860   8   8   LDA #$01
29:9862   8   8   JSL $08C690       ; Select sequence one.
29:9866   8   8   LDA #$04
29:9868   8   8   STA $34           ; Initialize a four-count wait.
29:986A   8   8   LDA #$22
29:986C   8   8   JSL $00851E       ; Submit the shared command.
29:9870   8   8   LDA #$04
29:9872   8   8   STA $01           ; Switch main state to four.
29:9874   8   8   STZ $02           ; Clear the substate and its companion. The next normal update enters the delay.
29:9876   8   8   STZ $03
```

### 29:9878

Finish the intact update, including the frame of a lethal hit.

```asm
; Source    M   X   Instruction       Interpretation
29:9878   8   8   REP #$10          ; Use sixteen-bit indexes to address the secondary record.
29:987A   8  16   LDX #$0CC8        ; Candidate X is the fixed record at $0CC8.
29:987D   8  16   JSL $08D865       ; Check overlap against its nonzero descriptor.
29:9881   8  16   SEP #$10          ; Narrow indexes without disturbing carry.
29:9883   8   8   BCC $29:988A      ; No overlap skips the secondary flags.
29:9885   8   8   LDA #$03
29:9887   8   8   TSB $0CF4         ; OR bits zero and one into $0CF4 on contact.
29:988A   8   8   LDA #$80
29:988C   8   8   STA $2C           ; Initialize +$2C with $80.
29:988E   8   8   JSL $08CC7F       ; Run shared solid player correction.
29:9892   8   8   LDA $2C
29:9894   8   8   AND #$7F
29:9896   8   8   BEQ $29:989C      ; Require a low-seven-bit result before applying displacement.
29:9898   8   8   JSL $08CD2E       ; Apply current minus previous object integer movement to the player.
29:989C   8   8   JML $2998FE       ; Use the common visibility and queue tail.
```

### 29:98A0

Repeat retention before both the conversion delay and ramp.

```asm
; Source    M   X   Instruction       Interpretation
29:98A0   8   8   JSL $00D813       ; Check the adjusted origin, before the later temporary X shift.
29:98A4   8   8   BCC $29:98AB      ; Inside the window permits substate processing.
29:98A6   8   8   LDA #$06
29:98A8   8   8   STA $01           ; Schedule cleanup even if a conversion timer is pending.
29:98AA   8   8   RTL
```

### 29:98AB

Run the conversion or contact subroutine.

```asm
; Source    M   X   Instruction       Interpretation
29:98AB   8   8   LDX $02
29:98AD   8   8   JSR ($98B4,X)     ; Index three local program-bank words by +$02.
29:98B0   8   8   JML $2998FE       ; The queue tail observes any new +$02 written on this same update.
```

### 29:98BA

The timer tests its incoming value.

```asm
; Source    M   X   Instruction       Interpretation
29:98BA   8   8   LDA $34
29:98BC   8   8   BEQ $29:98C2      ; Only zero on entry branches to the map operation.
29:98BE   8   8   DEC A
29:98BF   8   8   STA $34           ; A positive count is decremented once and returns even if it just reached zero.
29:98C1   8   8   RTS               ; Four such updates precede the fifth eligible update that applies the recipe.
```

### 29:98C2

Prepare map origin and choose the recipe.

```asm
; Source    M   X   Instruction       Interpretation
29:98C2   8   8   REP #$20
29:98C4  16   8   LDA $05
29:98C6  16   8   STA $002C         ; Absolute scratch $002C receives adjusted X, distinct from actor +$2C.
29:98C9  16   8   LDA $08
29:98CB  16   8   SEC
29:98CC  16   8   SBC #$0020        ; Subtract 32 from actor Y.
29:98CF  16   8   STA $002E         ; Write the vertical origin to absolute scratch.
29:98D2  16   8   SEP #$20
29:98D4   8   8   LDA $0B
29:98D6   8   8   BNE $29:98DC      ; Any nonzero subtype reaching this path uses selector ten.
29:98D8   8   8   LDA #$07
29:98DA   8   8   BRA $29:98DE      ; Subtype zero selects recipe seven.
```

### 29:98DC

Write the map before setting persistence and enabling the ramp.

```asm
; Source    M   X   Instruction       Interpretation
29:98DC   8   8   LDA #$0A          ; Select recipe $0A.
29:98DE   8   8   JSL $2AA811       ; Apply the selected stage-relative recipe using the two scratch coordinates.
29:98E2   8   8   LDA $0B
29:98E4   8   8   AND #$7F          ; Mask subtype to seven bits for the persistence index.
29:98E6   8   8   TAX
29:98E7   8   8   LDA #$FF
29:98E9   8   8   STA $1F54,X       ; Write $FF to $1F54 plus index. This occurs after the map service.
29:98EC   8   8   LDA #$02
29:98EE   8   8   JSL $08C690       ; Select the converted sequence.
29:98F2   8   8   LDA #$04
29:98F4   8   8   STA $02           ; Switch to substate four without calling the slope helper yet.
29:98F6   8   8   RTS
```

### 29:98F7

Converted substate four.

```asm
; Source    M   X   Instruction       Interpretation
29:98F7   8   8   JMP $992B         ; Tail-call the slope contact check, returning to $98B0.
```

### 29:98FA

Main state six.

```asm
; Source    M   X   Instruction       Interpretation
29:98FA   8   8   JML $00DB4B       ; Release the backing placement latch if present, then clear the local activation, state and trailing words. There is no dedicated persistence-table clear here.
```

### 29:98FE

Shift X only while queuing the fully converted object.

```asm
; Source    M   X   Instruction       Interpretation
29:98FE   8   8   LDA $01
29:9900   8   8   CMP #$04
29:9902   8   8   BNE $29:9927      ; Other main states use the unshifted tail.
29:9904   8   8   LDA $02
29:9906   8   8   CMP #$04
29:9908   8   8   BNE $29:9927      ; The delay also uses the unshifted tail.
29:990A   8   8   REP #$20
29:990C  16   8   LDA $05
29:990E  16   8   CLC
29:990F  16   8   ADC #$0020        ; Temporarily add 32 to the adjusted X.
29:9912  16   8   STA $05           ; Queue origin is now 16 pixels right of the original placement.
29:9914  16   8   SEP #$20
29:9916   8   8   JSL $00D834       ; The wider queue window accepts relative X in [-96,351] and Y in [-80,303]. This path uses temporarily shifted X.
29:991A   8   8   REP #$20
29:991C  16   8   LDA $05
29:991E  16   8   SEC
29:991F  16   8   SBC #$0020        ; Undo the temporary offset.
29:9922  16   8   STA $05           ; Restore the position used for later culling and player contact.
29:9924  16   8   SEP #$20
29:9926   8   8   RTL
```

### 29:9927

Default visibility tail.

```asm
; Source    M   X   Instruction       Interpretation
29:9927   8   8   JML $00D834       ; Use the normal actor origin when not in state four, substate four.
```

### 29:992B

Snap the player to a rising one-in-two ramp without a velocity check.

```asm
; Source    M   X   Instruction       Interpretation
29:992B   8   8   REP #$20          ; Use word A for all position and range comparisons.
29:992D  16   8   LDA $05
29:992F  16   8   CMP $09DD
29:9932  16   8   BCS $29:9972      ; Reject player X at or left of adjusted X.
29:9934  16   8   CLC
29:9935  16   8   ADC #$0038        ; Add 56 pixels.
29:9938  16   8   CMP $09DD
29:993B  16   8   BCC $29:9972      ; Right edge equality is accepted.
29:993D  16   8   LDA $09DD
29:9940  16   8   SEC
29:9941  16   8   SBC $05
29:9943  16   8   LSR A             ; Truncate positive horizontal distance divided by two.
29:9944  16   8   STA $0000         ; Use absolute scratch for this rise.
29:9947  16   8   LDA $08
29:9949  16   8   SEC
29:994A  16   8   SBC $0000         ; Subtract rise from the actor Y.
29:994D  16   8   SEC
29:994E  16   8   SBC #$0018        ; Subtract a further 24 pixels to obtain the target player Y.
29:9951  16   8   CMP $09E0
29:9954  16   8   BCS $29:9972      ; Reject player Y at or above the target.
29:9956  16   8   STA $0000         ; Retain the computed target.
29:9959  16   8   CLC
29:995A  16   8   ADC #$0040        ; Permit up to 64 pixels below it.
29:995D  16   8   CMP $09E0
29:9960  16   8   BCC $29:9972      ; Reject greater depth. Equality at 64 passes.
29:9962  16   8   LDA $0000
29:9965  16   8   STA $09E0         ; Snap current player integer Y.
29:9968  16   8   STA $09FC         ; Synchronize the previous Y word with the same target.
29:996B  16   8   SEP #$20
29:996D   8   8   LDA #$04
29:996F   8   8   TSB $0A04         ; Set contact bit $04 in player +$2C, preserving other bits.
29:9972   8   8   SEP #$20          ; Restore byte A on every path.
29:9974   8   8   RTS
```

### 2A:A811

Resolve the stage and recipe using DBR $04 and temporary D zero.

```asm
; Source    M   X   Instruction       Interpretation
2A:A811   8   8   PHP               ; Save caller widths and flags.
2A:A812   8   8   SEP #$30
2A:A814   8   8   XBA               ; Zero the hidden accumulator byte through XBA, byte load and XBA.
2A:A815   8   8   LDA #$00
2A:A817   8   8   XBA
2A:A818   8   8   ASL A             ; Double the supplied recipe index.
2A:A819   8   8   TAY
2A:A81A   8   8   PHD               ; Save the caller direct page and data bank.
2A:A81B   8   8   PHB
2A:A81C   8   8   LDA #$04
2A:A81E   8   8   PHA
2A:A81F   8   8   PLB               ; Set DBR to $04.
2A:A820   8   8   PEA $0000
2A:A823   8   8   PLD               ; Temporarily select scratch in direct page zero.
2A:A824   8   8   REP #$31          ; Widen A and both indexes, clear carry.
2A:A826  16  16   LDA $1FAD
2A:A829  16  16   AND #$00FF
2A:A82C  16  16   ASL A             ; Stage seven gives word offset $0E.
2A:A82D  16  16   TAX
2A:A82E  16  16   TYA
2A:A82F  16  16   ADC $DE24,X       ; Add the $00AA stage displacement to the doubled recipe selector.
2A:A832  16  16   TAX
2A:A833  16  16   LDA $DE24,X       ; Read the bank-relative recipe pointer.
2A:A836  16  16   STA $20           ; Install the pointer in scratch.
2A:A838  16  16   LDX #$5000
2A:A83B  16  16   STX $1FDE         ; Prepare the primary map target.
2A:A83E  16  16   LDX $09C5
2A:A841  16  16   STX $1FEA
2A:A844  16  16   LDX #$0000        ; Use a zero additional map offset for the primary target.
2A:A847  16  16   LDA ($20)
2A:A849  16  16   BNE $2A:A84E      ; A nonempty recipe proceeds to the layer test.
2A:A84B  16  16   JMP $A8EB         ; Empty recipe exits after restoring the caller state.
```

### 2A:A84E

Read recipe layer, row counts, signed offsets and data references.

```asm
; Source    M   X   Instruction       Interpretation
2A:A84E  16  16   LSR A
2A:A84F  16  16   BCS $2A:A860      ; Both wall recipes begin with one. Carry set skips the alternate map target.
2A:A851  16  16   LDX #$5800
2A:A854  16  16   STX $1FDE
2A:A857  16  16   LDX $09C8
2A:A85A  16  16   STX $1FEA
2A:A85D  16  16   LDX #$7E00
2A:A860  16  16   STX $28           ; Store the added map offset, zero for these two recipes.
2A:A862  16  16   LDY #$0001        ; The first command follows the layer byte.
2A:A865  16  16   REP #$20
2A:A867  16  16   STZ $1FE2
2A:A86A  16  16   STZ $1FE0
2A:A86D  16  16   LDX #$0020        ; Start with row stride $20.
2A:A870  16  16   STZ $1FE6
2A:A873  16  16   LDA ($20),Y
2A:A875  16  16   AND #$007F        ; The low seven command bits encode twice the run length plus orientation.
2A:A878  16  16   BEQ $2A:A8EB      ; Zero terminates the command list.
2A:A87A  16  16   LSR A
2A:A87B  16  16   BCC $2A:A886      ; Even commands use horizontal progression.
2A:A87D  16  16   LDX #$0001        ; Odd commands select the vertical axis.
2A:A880  16  16   INC $1FE6
2A:A883  16  16   INC $1FE6
2A:A886  16  16   STX $08           ; Keep the transfer stride.
2A:A888  16  16   STA $0A           ; Store the number of cells in this run.
2A:A88A  16  16   LDA ($20),Y
2A:A88C  16  16   AND #$0081
2A:A88F  16  16   STA $1FE4         ; Retain bits seven and zero separately.
2A:A892  16  16   INY
2A:A893  16  16   LDA ($20),Y
2A:A895  16  16   CLC
2A:A896  16  16   ADC $2C           ; Add the signed X offset to scratch $002C.
2A:A898  16  16   STA $00
2A:A89A  16  16   INY
2A:A89B  16  16   INY
2A:A89C  16  16   LDA ($20),Y
2A:A89E  16  16   CLC
2A:A89F  16  16   ADC $2E           ; Add the signed Y offset to scratch $002E.
2A:A8A1  16  16   STA $02
2A:A8A3  16  16   INY
2A:A8A4  16  16   INY
2A:A8A5  16  16   LDA ($20),Y
2A:A8A7  16  16   CLC
2A:A8A8  16  16   ADC $20           ; Add the command data displacement to the start of the recipe.
2A:A8AA  16  16   STA $24           ; Store the resulting near pointer.
2A:A8AC  16  16   INY
2A:A8AD  16  16   INY
2A:A8AE  16  16   PHY               ; Preserve the command cursor during each map write.
2A:A8AF  16  16   LDA $28
2A:A8B1  16  16   BNE $2A:A8B9      ; Nonzero offset selects the alternate plane.
2A:A8B3  16  16   JSL $08CC28       ; For these two recipes obtain the foreground cell offset.
2A:A8B7  16  16   BRA $2A:A8BD      ; Join the map write loop.
```

### 2A:A8BD

Commit each cell and advance sixteen pixels along the chosen axis.

```asm
; Source    M   X   Instruction       Interpretation
2A:A8BD  16  16   PLY               ; Restore command cursor.
2A:A8BE  16  16   CLC
2A:A8BF  16  16   ADC $28
2A:A8C1  16  16   TAX
2A:A8C2  16  16   LDA ($24)
2A:A8C4  16  16   STA $7E2800,X     ; Write the source word to the placed map at $7E:2800 plus the cell offset.
2A:A8C8  16  16   JSR $A8EF         ; Call the shared transfer bookkeeping helper.
2A:A8CB  16  16   INC $24
2A:A8CD  16  16   INC $24           ; Advance the data pointer by two bytes total.
2A:A8CF  16  16   PHX
2A:A8D0  16  16   LDX $1FE6         ; Axis offset zero means X. Two means Y.
2A:A8D3  16  16   LDA $00,X
2A:A8D5  16  16   CLC
2A:A8D6  16  16   ADC #$0010
2A:A8D9  16  16   STA $00,X         ; Store the next coordinate after adding sixteen.
2A:A8DB  16  16   PLX
2A:A8DC  16  16   DEC $0A
2A:A8DE  16  16   BNE $2A:A8AE      ; Repeat while the run has unprocessed cells.
2A:A8E0  16  16   LDA $1FE0
2A:A8E3  16  16   BEQ $2A:A8E8      ; Skip the transfer when no work is queued.
2A:A8E5  16  16   JSR $A95A         ; Submit pending transfer work.
2A:A8E8  16  16   JMP $A867         ; Read the next seven-byte command.
```

### 2A:A8EB

Restore caller environment after map writes.

```asm
; Source    M   X   Instruction       Interpretation
2A:A8EB  16  16   PLB               ; Restore DBR and the original actor direct page.
2A:A8EC  16  16   PLD
2A:A8ED  16  16   PLP               ; Restore the caller flags.
```

### 2A:A8EE

Return to the actor.

```asm
; Source    M   X   Instruction       Interpretation
2A:A8EE   8   8   RTL               ; Byte widths on the wall path.
```

### 80:D211

Common type 3 dispatch, shown with the bank $80 directory mirror.

```asm
; Source    M   X   Instruction       Interpretation
80:D211   8   8   REP #$20
80:D213  16   8   LDA $05
80:D215  16   8   STA $22           ; Save previous integer X before dispatch.
80:D217  16   8   LDA $08
80:D219  16   8   STA $24           ; Save previous Y.
80:D21B  16   8   SEP #$20
80:D21D   8   8   LDA #$80
80:D21F   8   8   TRB $0E           ; Clear visibility bit seven.
80:D221   8   8   LDA $0A           ; Read the actor selector.
80:D223   8   8   ASL A             ; Double the selector as a byte.
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; The indexed word at $FC32 enters the assigned veneer.
```

### 80:FDF4

Call the wall controller in bank $29.

```asm
; Source    M   X   Instruction       Interpretation
80:FDF4   8   8   JSL $2997E7       ; Long call with the active actor in D and both register widths at eight bits.
80:FDF8   8   8   RTS               ; Return to the slot pass after the long return.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `docs/parity/x2-spin-wheel/drillable-blocks.md`
- `tools/parity/extract_breakable_source.py`
- `XSharp.LevelSandbox/Assets/Levels/X2/07.xlevel`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp.Enemies.X2/Module.cs`
- `XSharpShared/Engine/Levels/NativeBreakableCatalog.cs`
- `XSharp.Enemies.X2/Roster.cs`
- `tools/levels/x2-breakables.json`
- `docs/parity/native-code/x2/x2-proximity.md`
- `docs/parity/native-code/x2/x2-boss-damage.md`
- `docs/parity/native-code/x2/x2-dynamic-trigger.md`

## Open questions

- The existing drillable-blocks review and extract_breakable_source.py associate this wall with row $0F at $06:F643. The initialization and shared debit path instead show HP $0F at +$27 and selector $03 at +$28. Row three resolves to $06:F4C8. For example, weapon column zero is three there and one at $06:F643. No intervening selector override was identified in this controller or its normal sequence initialization. A runtime trace at $08:DAB2 could check for any external writer.
- All six placements appear as original_object in entities/entities.json. NativeBreakableCatalog and the fallback in BaseEngine.AddObjectEvent cover $64 and $66 for native X2 breakables. No matching $52 content definition or dedicated wall, persistence and slope implementation was found in the inspected X2 roster and module. Preservation in a package does not establish an active controller.
- The two stage-seven foreground recipes write ten cells each at adjusted X and actor Y minus 32 plus run offsets. In hex the three map runs for selector $07 are (1C,1D,1B), (23,24,25,26,0314), (21,22). Selector $0A uses (1C,1D,2F), (27,28,29,2A,0313), (2B,2C). The immediate placed-map writes are verified. Display transfer scheduling and any map rebuild when revisiting an area were not tested.
- The main routine does not clear the three persistence flags on retirement or reconstruct a preconverted map. The lifetime of those bytes across stage loads is open. The ride overlap, weapon special handlers and player movement order were not tested in an emulator. No host execution was performed.
