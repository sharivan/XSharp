# X1 — Small $43 and the three acknowledgements in Sigma's phase change

Main $65 in stage $0C keeps the same dispatch entry as it progresses from owner state $0A through the later active state $10. Its state $0C allocates a small $43 with argument 0. State $0E coordinates that record and two more $43 records with arguments $80 and 1 through $1F3F. The zero-argument child rises 156 times. The negative-argument child waits for a script marker then counts four intervals of 32. The positive child ticks to its own marker. Each acknowledges once and then follows the owner's coordinates. In state $10, the owner also gates one child's activity for 30 or 60 visits through $1F42. The $88:CF4A path at file $044F4A runs after the regular scan. With worker completion before visit 3, the three acknowledgements occur at visits 287, 528 and 581, measured from the first $12 to $14 shared state transition at visit zero.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Small direct page | +$00 | 1 | Nonzero activity for the normal pass. The restricted pass executes this controller only if bit 7 is set. | `80:D363`, `80:D388`, `80:D38C` |
| Small direct page | +$0A | 1 | Local selector $43 doubled in byte mode to $86 for both program-bank word lookups. | `80:D36B`, `80:D392` |
| Small direct page | +$0E | 1 | Dispatch clears bit 7. A skipped positive active record may receive only the visibility service depending on this bit. | `80:D369`, `80:D390`, `80:D39B` |
| Small $43 | +$01 | 1 | Even byte displacement $00 through $0E. The three paths converge on owner tracking with different offsets or gating. | `88:CF4A`, `88:CF88`, `88:CFAE`, `88:CFD7`, `88:CFEE`, `88:D002`, `88:D015`, `88:D046` |
| Small $43 | +$05 | 2 | Integer X initialized to 128 in every path. All three final states copy the owner's integer X. | `88:CF78`, `88:CFA8`, `88:CFC7`, `88:D06F`, `88:D085`, `88:D099` |
| Small $43 | +$07 | 3 | Fractional Y and integer Y word. Zero path starts at 196, the other paths at 62. Only the first path subtracts one pixel per movement call. Final states overwrite the integer alone. | `88:CF7D`, `88:CFA3`, `88:CFCC`, `82:8265`, `82:8271`, `88:D078`, `88:D08A`, `88:D09E` |
| Small $43 | +$0B | 1 | Classify by zero, negative or positive. Owner supplies zero first, $80 second, $01 last. | `88:CF65`, `88:CF92`, `88:CA92`, `88:CB12`, `88:CB43` |
| Small $43 | +$0C | 2 | 16-bit pointer to the main slot from the producer's D. No independent ownership check in these tracking states. | `88:CA9C`, `88:CB18`, `88:CB49`, `88:D06A`, `88:D080`, `88:D094` |
| Small $43 | +$0F | 1 | Script flags. State 6 tests bit 7 after advancing. State 8 tests both before and after advancing, then holds the marker for the four steps. | `84:8F44`, `88:D00F`, `88:D01E`, `88:D05A` |
| Small $43 | +$11 | 1 | Attributes are $2B for zero, $29 for negative and $2D for positive. | `88:CF6B`, `88:CF96`, `88:CFBA` |
| Small $43 | +$12 | 1 | Display order displacement 6 for the rising record, 4 for both others. | `88:CF8C`, `88:CFB2`, `88:CFDB` |
| Small $43 | +$13 | 1 | Dwell count decremented on an explicit advance. An unarmed state $0E does not consume it. | `84:8F3E`, `84:8EEE`, `88:D0A5`, `88:D0AA` |
| Small $43 | +$14 | 2 | Script cursor. Family $3E selector 1 resolves to $AF:BF29, selector 3 to $AF:BF3F and selector $0D to $AF:BFC5. | `84:8F20`, `84:8F34`, `84:8F38` |
| Small $43 | +$16 | 1 | Common script family $3E for all variants. | `88:CF63`, `84:8F0E` |
| Small $43 | +$18 | 1 | Cleared before classifying the argument. | `88:CF5F` |
| Small $43 | +$1A | 1 | Byte timer reused between variants. Zero path sets 156. Negative path sets 32 only upon reaching a marker, then reloads 32 each time. | `88:CFF2`, `88:CFFC`, `88:D022`, `88:D028`, `88:D060` |
| Small $43 | +$1B | 1 | Step number 0 through 3. Increment to 4 acknowledges the second request. | `88:D062`, `88:D02D`, `88:D03C`, `88:D040` |
| Small $43 | +$1C | 2 | Signed vertical 8.8 speed. Set to $0100 and subtracted from Y in state 4. | `88:CF82`, `82:8263` |
| Main $65 | +$01 | 1 | Owner state routes to the preparation gate, the acknowledgement sequence and active behavior. | `88:C3B2`, `88:CA3E`, `88:CB8E`, `88:CBEE` |
| Main $65 | +$02 | 1 | Even owner substate. In state $0E, offsets 0 to $0A separate start, two allocation waits, final wait, health count and delay. | `88:CAD1`, `88:CAEB`, `88:CB22`, `88:CB55`, `88:CB61`, `88:CB7D` |
| Main $65 | +$3D | 1 | First allocation gate. Negative marks successful creation. The active phase reuses the byte for a random bit. | `88:CA52`, `88:CA58`, `88:CA97`, `88:CC63` |
| Absolute WRAM | $1F3F | 1 | Shared synchronization byte. The owner raises it three times and each successive child clears it once. The owner later repurposes it as $80. | `88:CAF9`, `88:D004`, `88:CAFD`, `88:CB26`, `88:D048`, `88:CB2E`, `88:CB50`, `88:D017`, `88:CB5A`, `88:CBF6` |
| Absolute WRAM | $1F42 | 1 | Number of update visits allowed for state $0E. Initialized by a word clear at $1F41. During the encounter the owner can load 60, load 30 or cancel. | `88:CAA2`, `88:CC78`, `88:CC88`, `88:CBFF`, `88:D0A2`, `88:D0A7` |
| Main $65 | +$03 | 1 | Nested transition selector. At $14 and above the owner may prepare the first child before leaving state $0C. | `88:C6F9`, `84:A66D`, `88:CA48`, `84:A9D8`, `84:AA02` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D299` | `80 D3` | `80` | `80:D380` | `80:D298` | Filtered update pass. |
| `80:D29E` | `5B D3` | `80` | `80:D35B` | `80:D29D` | Normal update pass. |
| `80:F455` | `9A F5` | `80` | `80:F59A` | `80:D36F` | Normal pass reads the $43 word from bank $80. |
| `80:F455` | `9A F5` | `80` | `80:F59A` | `80:D396` | Alternate pass uses the same $43 word. |
| `80:F59B` | `4A CF 88` | encoded | `88:CF4A` | `80:F59A` | Full long operand for the selected controller. |
| `88:CF4F` | `5F CF` | `88` | `88:CF5F` | `88:CF4C` | State displacement $00 in the program-bank table. |
| `88:CF51` | `E7 CF` | `88` | `88:CFE7` | `88:CF4C` | State displacement $02 in the program-bank table. |
| `88:CF53` | `F8 CF` | `88` | `88:CFF8` | `88:CF4C` | State displacement $04 in the program-bank table. |
| `88:CF55` | `0B D0` | `88` | `88:D00B` | `88:CF4C` | State displacement $06 in the program-bank table. |
| `88:CF57` | `1E D0` | `88` | `88:D01E` | `88:CF4C` | State displacement $08 in the program-bank table. |
| `88:CF59` | `68 D0` | `88` | `88:D068` | `88:CF4C` | State displacement $0A in the program-bank table. |
| `88:CF5B` | `7E D0` | `88` | `88:D07E` | `88:CF4C` | State displacement $0C in the program-bank table. |
| `88:CF5D` | `92 D0` | `88` | `88:D092` | `88:CF4C` | State displacement $0E in the program-bank table. |
| `88:CF70` | `07 8F 84` | encoded | `84:8F07` | `88:CF6F` | Parameter zero selector. |
| `88:CF9B` | `07 8F 84` | encoded | `84:8F07` | `88:CF9A` | Positive-argument selector. |
| `88:CFBF` | `07 8F 84` | encoded | `84:8F07` | `88:CFBE` | Negative-argument selector. |
| `88:CFD2` | `11 80 82` | encoded | `82:8011` | `88:CFD1` | Initial indexed control request. |
| `88:CF8F` | `B4 80 82` | encoded | `82:80B4` | `88:CF8E` | Three-byte visibility tail. |
| `88:CFF9` | `5D 82 82` | encoded | `82:825D` | `88:CFF8` | Positive-up vertical movement. |
| `88:D00C` | `EA 8E 84` | encoded | `84:8EEA` | `88:D00B` | Positive-argument script tick. |
| `88:D037` | `11 80 82` | encoded | `82:8011` | `88:D036` | Four delayed indexed requests. |
| `88:D04E` | `07 8F 84` | encoded | `84:8F07` | `88:D04D` | Load the final negative-path selector. |
| `88:D057` | `EA 8E 84` | encoded | `84:8EEA` | `88:D056` | Tick until the negative-path marker. |
| `80:D272` | `00 D5` | `80` | `80:D500` | `80:D271` | Main pass. |
| `80:D50D` | `46 D5` | `80` | `80:D546` | `80:D50C` | Normal main selector. |
| `80:F9BD` | `C0 FB` | `80` | `80:FBC0` | `80:D55A` | Main $65 word at $F8F3+$CA. |
| `80:FBC1` | `B2 C3 88` | encoded | `88:C3B2` | `80:FBC0` | Main $65 long entry. |
| `88:C3C3` | `36 CA` | `88` | `88:CA36` | `88:C3B4` | Owner preparation. |
| `88:C3C5` | `D1 CA` | `88` | `88:CAD1` | `88:C3B4` | Three acknowledgements. |
| `88:C3C7` | `C6 CB` | `88` | `88:CBC6` | `88:C3B4` | Active owner. |
| `88:CADA` | `E6 CA` | `88` | `88:CAE6` | `88:CAD3` | Start rise. |
| `88:CADC` | `FD CA` | `88` | `88:CAFD` | `88:CAD3` | Request second child. |
| `88:CADE` | `2E CB` | `88` | `88:CB2E` | `88:CAD3` | Request third child. |
| `88:CAE0` | `5A CB` | `88` | `88:CB5A` | `88:CAD3` | Wait for third child. |
| `88:CAE2` | `64 CB` | `88` | `88:CB64` | `88:CAD3` | Count health. |
| `88:CAE4` | `88 CB` | `88` | `88:CB88` | `88:CAD3` | Wait for active phase. |
| `88:CA85` | `D3 82 82` | encoded | `82:82D3` | `88:CA84` | Argument zero allocation. |
| `88:CB03` | `D3 82 82` | encoded | `82:82D3` | `88:CB02` | Argument $80 allocation. |
| `88:CB34` | `D3 82 82` | encoded | `82:82D3` | `88:CB33` | Argument 1 allocation. |
| `88:CAA9` | `21 83 82` | encoded | `82:8321` | `88:CAA8` | First companion main allocation. |
| `88:CABA` | `21 83 82` | encoded | `82:8321` | `88:CAB9` | Second companion main allocation. |
| `88:D0AB` | `EA 8E 84` | encoded | `84:8EEA` | `88:D0AA` | Tick only while allowance remains. |
| `88:CC39` | `41 CC` | `88` | `88:CC41` | `88:CBCE` | Active action word zero. |
| `AF:A0BA` | `FE BE AF` | encoded | `AF:BEFE` | `84:8F1C` | Script family $3E directory record. Bank read at $84:8F24. |
| `86:8313` | `1A 88` | `86` | `86:881A` | `82:8021` | Request word at DB=$86 for Y=$01E0. High byte at the following offset read by $82:8026. |
| `86:8315` | `23 88` | `86` | `86:8823` | `82:8021` | Request word at DB=$86 for Y=$01E2. High byte at the following offset read by $82:8026. |
| `86:8317` | `2C 88` | `86` | `86:882C` | `82:8021` | Request word at DB=$86 for Y=$01E4. High byte at the following offset read by $82:8026. |
| `86:8319` | `35 88` | `86` | `86:8835` | `82:8021` | Request word at DB=$86 for Y=$01E6. High byte at the following offset read by $82:8026. |
| `86:831D` | `43 88` | `86` | `86:8843` | `82:8021` | Request word at DB=$86 for Y=$01EA. High byte at the following offset read by $82:8026. |
| `88:C3C1` | `C0 C6` | `88` | `88:C6C0` | `88:C3B4` | Owner state $0A. Interaction branch shown from $88:C6E4. |
| `88:CA37` | `6D A6 84` | encoded | `84:A66D` | `88:CA36` | Shared transition dispatch. |
| `84:A672` | `8C A6` | `84` | `84:A68C` | `84:A66F` | Initial transition step. |
| `84:A686` | `5D A9` | `84` | `84:A95D` | `84:A66F` | Offset $14, ending shown from $84:A9CD. |
| `84:A688` | `E5 A9` | `84` | `84:A9E5` | `84:A66F` | Offset $16. |
| `80:F9C9` | `DE FB` | `80` | `80:FBDE` | `80:D55A` | Main $6B word. |
| `80:FBDF` | `3F E5 88` | encoded | `88:E53F` | `80:FBDE` | Companion entry. |
| `88:E544` | `50 E5` | `88` | `88:E550` | `88:E541` | Initial $6B state. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D293

Select the restricted small-record pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D293   8   8   LDX $1F17
80:D296   8   8   BEQ $80:D29D      ; A zero $1F17 selects the regular pass instead.
80:D298   8   8   JSR $D380         ; Use the sign-filtered pass for nonzero.
80:D29B   8   8   BRA $80:D2A0
```

### 80:D29D

Regular small-record pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D29D   8   8   JSR $D35B         ; The main scheduler chooses the full pool walk.
```

### 80:D35B

Normal pass through 31 direct pages of $20 bytes.

```asm
; Source    M   X   Instruction       Interpretation
80:D35B   8   8   REP #$20
80:D35D  16   8   LDA #$1928
80:D360  16   8   TCD               ; Start D at $1928. SEP #$30 forces byte A and indices for every slot.
80:D361  16   8   SEP #$30
80:D363   8   8   LDA $00
80:D365   8   8   BEQ $80:D372      ; Skip empty slots. Either sign of nonzero +$00 qualifies here.
80:D367   8   8   LDA #$80
80:D369   8   8   TRB $0E           ; Clear bit 7 of +$0E before dispatch.
80:D36B   8   8   LDA $0A           ; Multiply local +$0A by two in byte mode.
80:D36D   8   8   ASL A
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; Program bank $80 supplies the word at $F3CF+$86.
80:D372   8   8   REP #$21
80:D374  16   8   TDC
80:D375  16   8   ADC #$0020
80:D378  16   8   CMP #$1D08        ; Advance in ascending order to the exclusive bound $1D08.
80:D37B  16   8   BCC $80:D360
80:D37D  16   8   SEP #$30
80:D37F   8   8   RTS
```

### 80:D380

Alternate pass through the same pool.

```asm
; Source    M   X   Instruction       Interpretation
80:D380   8   8   REP #$20
80:D382  16   8   LDA #$1928
80:D385  16   8   TCD
80:D386  16   8   SEP #$30
80:D388   8   8   LDA $00
80:D38A   8   8   BEQ $80:D3A3
80:D38C   8   8   BPL $80:D39B      ; After the zero test only negative activity reaches the controller.
80:D38E   8   8   LDA #$80
80:D390   8   8   TRB $0E           ; Clear +$0E bit 7 for a dispatched slot.
80:D392   8   8   LDA $0A
80:D394   8   8   ASL A
80:D395   8   8   TAX
80:D396   8   8   JSR ($F3CF,X)     ; Same program-bank lookup and byte widths as $80:D36F.
80:D399   8   8   BRA $80:D3A3
```

### 80:D39B

Restricted pass for positive activity and common stepping.

```asm
; Source    M   X   Instruction       Interpretation
80:D39B   8   8   LDA $0E
80:D39D   8   8   BPL $80:D3A3      ; A positive active header bypasses the state routine. Only negative +$0E invokes the bounds service.
80:D39F   8   8   JSL $8280B4
80:D3A3   8   8   REP #$21
80:D3A5  16   8   TDC
80:D3A6  16   8   ADC #$0020
80:D3A9  16   8   CMP #$1D08        ; Stop before $1D08 after stepping by $20.
80:D3AC  16   8   BCC $80:D385
80:D3AE  16   8   SEP #$30
80:D3B0   8   8   RTS
```

### 80:F59A

Small $43 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F59A   8   8   JSL $88CF4A       ; Long call uses the full three-byte target in bank $88. RTL returns here for the local RTS.
80:F59E   8   8   RTS
```

### 88:CF4A

Small $43 dispatch with byte accumulator and indices.

```asm
; Source    M   X   Instruction       Interpretation
88:CF4A   8   8   LDX $01           ; Load an even displacement directly, without scaling or validating the state. During conversion D advances through $1928, $1948 and $1968. Each record keeps +$0C=$0E68.
88:CF4C   8   8   JMP ($CF4F,X)     ; Jump within program bank $88 via one of eight words. Long returns unwind the bridge call.
```

### 88:CF5F

State 0, parameter zero.

```asm
; Source    M   X   Instruction       Interpretation
88:CF5F   8   8   STZ $18           ; Clear +$18 and set the common family to $3E.
88:CF61   8   8   LDA #$3E
88:CF63   8   8   STA $16
88:CF65   8   8   LDA $0B
88:CF67   8   8   BNE $88:CF92      ; Nonzero goes to a sign test that still sees the argument flags.
88:CF69   8   8   LDA #$2B
88:CF6B   8   8   STA $11           ; Set attributes to $2B and start selector 0.
88:CF6D   8   8   LDA #$00
88:CF6F   8   8   JSL $848F07
88:CF73   8   8   REP #$20
88:CF75  16   8   LDA #$0080
88:CF78  16   8   STA $05           ; Set X=128 and Y=196 as integer words. No fraction write here.
88:CF7A  16   8   LDA #$00C4
88:CF7D  16   8   STA $08
88:CF7F  16   8   LDA #$0100
88:CF82  16   8   STA $1C           ; Initialize positive-up vertical speed to $0100.
88:CF84  16   8   SEP #$20
88:CF86   8   8   LDA #$02
88:CF88   8   8   STA $01           ; State 2 waits for a signal. Display offset is 6.
88:CF8A   8   8   LDA #$06
88:CF8C   8   8   STA $12
88:CF8E   8   8   JML $8280B4       ; Tail-call the camera check. Its long return goes back to the bridge.
```

### 88:CF92

State 0, positive parameter.

```asm
; Source    M   X   Instruction       Interpretation
88:CF92   8   8   BMI $88:CFB8      ; Bit 7 selects the third path. The positive case observed from the producer is $01.
88:CF94   8   8   LDA #$2D
88:CF96   8   8   STA $11
88:CF98   8   8   LDA #$03
88:CF9A   8   8   JSL $848F07       ; Use attributes $2D and selector 3.
88:CF9E   8   8   REP #$20
88:CFA0  16   8   LDA #$003E
88:CFA3  16   8   STA $08           ; Y=62 then X=128.
88:CFA5  16   8   LDA #$0080
88:CFA8  16   8   STA $05
88:CFAA  16   8   SEP #$20
88:CFAC   8   8   LDA #$06
88:CFAE   8   8   STA $01           ; Set state 6, display offset 4.
88:CFB0   8   8   LDA #$04
88:CFB2   8   8   STA $12
88:CFB4   8   8   JML $8280B4
```

### 88:CFB8

State 0, negative parameter.

```asm
; Source    M   X   Instruction       Interpretation
88:CFB8   8   8   LDA #$29
88:CFBA   8   8   STA $11
88:CFBC   8   8   LDA #$01
88:CFBE   8   8   JSL $848F07       ; Use attributes $29 and selector 1 for the producer's $80 argument.
88:CFC2   8   8   REP #$10
88:CFC4   8  16   LDY #$0080
88:CFC7   8  16   STY $05           ; Use 16-bit index stores to set X=128 and Y=62.
88:CFC9   8  16   LDY #$003E
88:CFCC   8  16   STY $08
88:CFCE   8  16   LDY #$01EA
88:CFD1   8  16   JSL $828011       ; Request control-table entry at Y=$01EA. PHP/PLP restores M8/X16.
88:CFD5   8  16   LDA #$08
88:CFD7   8  16   STA $01           ; Enter state 8 with display offset 4.
88:CFD9   8  16   LDA #$04
88:CFDB   8  16   STA $12
88:CFDD   8  16   LDA #$46
88:CFDF   8  16   JSL $8088CD       ; Send a one-time cue request.
88:CFE3   8  16   JML $8280B4
```

### 88:CFE7

State 2, first child's wait.

```asm
; Source    M   X   Instruction       Interpretation
88:CFE7   8   8   LDA $1F3F
88:CFEA   8   8   BEQ $88:CFF4      ; With $1F3F zero only update visibility.
88:CFEC   8   8   LDA #$04
88:CFEE   8   8   STA $01           ; A nonzero signal starts state 4.
88:CFF0   8   8   LDA #$9C
88:CFF2   8   8   STA $1A           ; Count 156 movement visits, beginning on the next dispatch.
88:CFF4   8   8   JML $8280B4
```

### 88:CFF8

State 4, rise then acknowledge.

```asm
; Source    M   X   Instruction       Interpretation
88:CFF8   8   8   JSL $82825D       ; Subtract $0100 from the fixed-point Y coordinate first.
88:CFFC   8   8   DEC $1A           ; Consume one byte count after each move.
88:CFFE   8   8   BNE $88:D007
88:D000   8   8   LDA #$0A
88:D002   8   8   STA $01           ; After 156 moves from Y=196, Y=40. Switch to state $0A.
88:D004   8   8   STZ $1F3F         ; Clear the producer's latch on this transition. The command at t131 changes state without movement. Y reaches 40 on t287 and follows the owner at Y=39 on t288.
88:D007   8   8   JML $8280B4
```

### 88:D00B

State 6, positive argument.

```asm
; Source    M   X   Instruction       Interpretation
88:D00B   8   8   JSL $848EEA       ; Tick before checking bit 7.
88:D00F   8   8   LDA $0F
88:D011   8   8   BPL $88:D01A      ; While clear, only recompute visibility after the tick.
88:D013   8   8   LDA #$0C
88:D015   8   8   STA $01           ; On the first observed high bit switch to state $0C and acknowledge.
88:D017   8   8   STZ $1F3F         ; Request t529. The final 48+4 visits set the negative marker on t581.
88:D01A   8   8   JML $8280B4
```

### 88:D01E

State 8, negative argument after the marker.

```asm
; Source    M   X   Instruction       Interpretation
88:D01E   8   8   LDA $0F
88:D020   8   8   BPL $88:D056      ; If the marker is clear take the tick path instead of decrementing.
88:D022   8   8   DEC $1A           ; Consume one of 32 visits per step. The marked script stays on its current entry.
88:D024   8   8   BNE $88:D052
88:D026   8   8   LDA #$20
88:D028   8   8   STA $1A           ; Reload the delay before the indexed request.
88:D02A   8   8   LDA #$F0
88:D02C   8   8   CLC
88:D02D   8   8   ADC $1B           ; Add the step to $F0 as a byte, then zero-extend and double it.
88:D02F   8   8   REP #$30
88:D031  16  16   AND #$00FF
88:D034  16  16   ASL A
88:D035  16  16   TAY
88:D036  16  16   JSL $828011       ; Y runs $01E0, $01E2, $01E4, $01E6. Both register widths are 16 here. The marker arrives after 48+16+16+32 updates at t400. Requests then run at t432,464,496,528.
88:D03A  16  16   SEP #$30
88:D03C   8   8   INC $1B           ; Increment the step after each request.
88:D03E   8   8   LDA $1B
88:D040   8   8   CMP #$04
88:D042   8   8   BCC $88:D052      ; The first three requests take the visibility tail.
88:D044   8   8   LDA #$0E
88:D046   8   8   STA $01           ; Fourth request selects state $0E and clears the latch.
88:D048   8   8   STZ $1F3F         ; The owner first sees the cleared byte on t529.
88:D04B   8   8   LDA #$0D
88:D04D   8   8   JSL $848F07       ; Load selector $0D and return directly, bypassing visibility this visit.
88:D051   8   8   RTL
```

### 88:D052

Common state 8 countdown exit.

```asm
; Source    M   X   Instruction       Interpretation
88:D052   8   8   JML $8280B4       ; Jump to the bounds service when a countdown or step remains.
```

### 88:D056

State 8 before the marker.

```asm
; Source    M   X   Instruction       Interpretation
88:D056   8   8   JSL $848EEA       ; Advance the script once.
88:D05A   8   8   LDA $0F
88:D05C   8   8   BPL $88:D064      ; A newly reached terminal flag initializes both counters.
88:D05E   8   8   LDA #$20
88:D060   8   8   STA $1A           ; Prime 32 visits and step zero. No decrement on this visit.
88:D062   8   8   STZ $1B
88:D064   8   8   JML $8280B4
```

### 88:D068

State $0A, follow with a vertical offset.

```asm
; Source    M   X   Instruction       Interpretation
88:D068   8   8   REP #$30
88:D06A  16  16   LDX $0C           ; Read the owner pointer with X16.
88:D06C  16  16   LDA $0005,X
88:D06F  16  16   STA $05           ; Copy owner integer X.
88:D071  16  16   LDA $0008,X
88:D074  16  16   SEC
88:D075  16  16   SBC #$0017        ; Owner integer Y less 23 replaces the rising coordinate.
88:D078  16  16   STA $08
88:D07A  16  16   JML $8280B4       ; Tail call starts with M16/X16.
```

### 88:D07E

State $0C, follow exactly.

```asm
; Source    M   X   Instruction       Interpretation
88:D07E   8   8   REP #$30
88:D080  16  16   LDX $0C           ; Fetch the same owner pointer.
88:D082  16  16   LDA $0005,X
88:D085  16  16   STA $05
88:D087  16  16   LDA $0008,X
88:D08A  16  16   STA $08           ; Copy both integer coordinates without offsets. Only A is narrowed before the tail call.
88:D08C  16  16   SEP #$20
88:D08E   8  16   JML $8280B4
```

### 88:D092

State $0E, follow with conditional updates.

```asm
; Source    M   X   Instruction       Interpretation
88:D092   8   8   REP #$30
88:D094  16  16   LDX $0C           ; Read the owner's 16-bit address. Copy X and Y before testing the global byte.
88:D096  16  16   LDA $0005,X
88:D099  16  16   STA $05
88:D09B  16  16   LDA $0008,X
88:D09E  16  16   STA $08
88:D0A0  16  16   SEP #$20
88:D0A2   8  16   LDA $1F42
88:D0A5   8  16   BEQ $88:D0B2      ; When $1F42 is zero return without advancing the script or updating visibility.
88:D0A7   8  16   DEC $1F42         ; Otherwise consume one count, including the 1 to 0 visit.
88:D0AA   8  16   JSL $848EEA       ; Tick selector $0D before the visibility tail.
88:D0AE   8  16   JML $8280B4
```

### 88:D0B2

Inactive follow return.

```asm
; Source    M   X   Instruction       Interpretation
88:D0B2   8  16   RTL               ; Even with a zero count the coordinate copy has already occurred.
```

### 80:D267

Select the main pass before the small-record pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D267   8   8   LDX $1F15
80:D26A   8   8   BEQ $80:D271      ; $1F15 zero selects ordinary main updates.
80:D26C   8   8   JSR $D51D
80:D26F   8   8   BRA $80:D274
```

### 80:D271

Normal main update.

```asm
; Source    M   X   Instruction       Interpretation
80:D271   8   8   JSR $D500         ; Run main actors before the later small-pool selection at $80:D293.
```

### 80:D500

Main slots are distinct from small records.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20
80:D502  16   8   LDA #$0E68
80:D505  16   8   TCD               ; Begin at $0E68. Each occupied slot becomes the direct page with byte registers.
80:D506  16   8   SEP #$30
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F
80:D50C   8   8   JSR $D546         ; Call the main dispatcher.
80:D50F   8   8   REP #$21
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040
80:D515  16   8   CMP #$1228        ; Use stride $40, end $1228 exclusive.
80:D518  16   8   BCC $80:D505
80:D51A  16   8   SEP #$30
80:D51C   8   8   RTS
```

### 80:D546

Main dispatch uses a different table.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24
80:D550  16   8   SEP #$20
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E
80:D556   8   8   LDA $0A           ; For ID $65 doubling yields $CA.
80:D558   8   8   ASL A
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; In program bank $80 this selects word $F9BD.
```

### 80:FBC0

Main $65 call bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FBC0   8   8   JSL $88C3B2       ; This is the owner. Its own +$01 selects both earlier and later phases.
80:FBC4   8   8   RTS
```

### 88:C3B2

Stage $0C main $65 controller entry.

```asm
; Source    M   X   Instruction       Interpretation
88:C3B2   8   8   LDX $01
88:C3B4   8   8   JMP ($C3B7,X)     ; Use bank $88 words. Offsets $0C and $0E lead to distinct small $43 allocation paths.
```

### 88:CA36

Main state $0C tests an external gate.

```asm
; Source    M   X   Instruction       Interpretation
88:CA36   8   8   JSL $84A66D
88:CA3A   8   8   BPL $88:CA48      ; A nonnegative return takes the local preparation path.
88:CA3C   8   8   LDA #$0E
88:CA3E   8   8   STA $01           ; A negative result selects state $0E and clears +$02 and +$03.
88:CA40   8   8   STZ $02
88:CA42   8   8   STZ $03
88:CA44   8   8   JML $8280B4       ; Return through the visibility service.
```

### 88:CA48

Preparation threshold.

```asm
; Source    M   X   Instruction       Interpretation
88:CA48   8   8   LDA $03
88:CA4A   8   8   CMP #$14
88:CA4C   8   8   BCS $88:CA52      ; Require +$03 at least $14 for the next preparation step.
88:CA4E   8   8   JML $8280B4
```

### 88:CA52

Main preparation latch.

```asm
; Source    M   X   Instruction       Interpretation
88:CA52   8   8   LDA $3D
88:CA54   8   8   BMI $88:CACD      ; A negative +$3D already completed the first child request and goes directly to visibility.
88:CA56   8   8   BNE $88:CA61      ; A positive byte resumes at the $0040 gate.
88:CA58   8   8   INC $3D
88:CA5A   8   8   INC $1F08         ; The zero case increments +$3D and $1F08 before a long jump.
88:CA5D   8   8   JML $80B087
```

### 88:CA61

Set owner coordinates and request the first small record.

```asm
; Source    M   X   Instruction       Interpretation
88:CA61   8   8   LDA $0040
88:CA64   8   8   BNE $88:CACC      ; If absolute $0040 remains nonzero, return.
88:CA66   8   8   LDA #$3E
88:CA68   8   8   STA $16
88:CA6A   8   8   LDA #$02
88:CA6C   8   8   JSL $848F07       ; The owner starts family $3E selector 2.
88:CA70   8   8   LDA #$2D
88:CA72   8   8   STA $11
88:CA74   8   8   LDA #$06
88:CA76   8   8   STA $12
88:CA78   8   8   REP #$20
88:CA7A  16   8   LDA #$0080
88:CA7D  16   8   STA $05           ; Set X=128 and Y=62.
88:CA7F  16   8   LDA #$003E
88:CA82  16   8   STA $08
88:CA84  16   8   JSL $8282D3       ; Enter the small allocator with M16/X8. It returns M8/X16.
```

### 88:CA88

First small $43 has argument zero.

```asm
; Source    M   X   Instruction       Interpretation
88:CA88   8  16   BNE $88:CACC      ; Failure returns without marking +$3D negative. An eligible later pass can retry.
88:CA8A   8  16   INC $0000,X
88:CA8D   8  16   LDA #$43
88:CA8F   8  16   STA $000A,X       ; Set the small ID and explicitly clear the argument.
88:CA92   8  16   STZ $000B,X
88:CA95   8  16   LDA #$80
88:CA97   8  16   STA $3D           ; Mark first creation with $80.
88:CA99   8  16   REP #$20
88:CA9B  16  16   TDC
88:CA9C  16  16   STA $000C,X       ; Store the owner's D as the child link.
88:CA9F  16  16   STZ $1F3F         ; Three consecutive word clears initialize $1F3F through $1F44, including $1F42.
88:CAA2  16  16   STZ $1F41
88:CAA5  16  16   STZ $1F43
88:CAA8  16  16   JSL $828321       ; Independent main allocator request returns M8/X16.
```

### 88:CAAC

Two accompanying main $6B requests.

```asm
; Source    M   X   Instruction       Interpretation
88:CAAC   8  16   BNE $88:CACC      ; If the first main allocation fails, skip both. The small $43 remains allocated.
88:CAAE   8  16   INC $0000,X
88:CAB1   8  16   LDA #$6B
88:CAB3   8  16   STA $000A,X       ; First $6B gets argument zero.
88:CAB6   8  16   STZ $000B,X
88:CAB9   8  16   JSL $828321       ; Try a second main slot after the first succeeds.
88:CABD   8  16   BNE $88:CACC
88:CABF   8  16   INC $0000,X
88:CAC2   8  16   LDA #$6B
88:CAC4   8  16   STA $000A,X       ; Second $6B gets $80. No rollback of the first on failure.
88:CAC7   8  16   LDA #$80
88:CAC9   8  16   STA $000B,X
88:CACC   8  16   RTL               ; Early returns also arrive with X8 from $CA64.
```

### 88:CACD

First child already created.

```asm
; Source    M   X   Instruction       Interpretation
88:CACD   8   8   JML $8280B4       ; Only update visibility on this path.
```

### 88:CAD1

Owner state $0E uses a six-word substate table.

```asm
; Source    M   X   Instruction       Interpretation
88:CAD1   8   8   LDX $02
88:CAD3   8   8   JSR ($CADA,X)     ; The owner selects an even +$02 offset. Each subroutine uses RTS.
88:CAD6   8   8   JML $8280B4       ; Return to the main bridge via the visibility service.
```

### 88:CAE6

Substate 0 starts the first synchronization.

```asm
; Source    M   X   Instruction       Interpretation
88:CAE6   8   8   INC $1F3B
88:CAE9   8   8   LDA #$02
88:CAEB   8   8   STA $02           ; Select substate 2 and display offset 8.
88:CAED   8   8   LDA #$08
88:CAEF   8   8   STA $12
88:CAF1   8   8   LDA #$2F
88:CAF3   8   8   JSL $8087A2       ; One control request is made before setting the latch.
88:CAF7   8   8   LDA #$01
88:CAF9   8   8   STA $1F3F         ; Set $1F3F=1. The parameter-zero child consumes this signal and acknowledges after the rise.
88:CAFC   8   8   RTS
```

### 88:CAFD

Substate 2 waits before requesting the second child.

```asm
; Source    M   X   Instruction       Interpretation
88:CAFD   8   8   LDA $1F3F
88:CB00   8   8   BNE $88:CB2D      ; While the latch is nonzero, skip the request.
88:CB02   8   8   JSL $8282D3       ; A cleared latch allows another small-pool allocation.
```

### 88:CB06

Second small $43 has argument $80.

```asm
; Source    M   X   Instruction       Interpretation
88:CB06   8  16   BNE $88:CB2B      ; Failure preserves substate 2 and the cleared latch for retry. Three consecutive failures preserve the step. Releasing only $1CE8 on the fourth attempt installs the negative subtype there.
88:CB08   8  16   INC $0000,X
88:CB0B   8  16   LDA #$43
88:CB0D   8  16   STA $000A,X
88:CB10   8  16   LDA #$80
88:CB12   8  16   STA $000B,X       ; Set the sign-bit parameter.
88:CB15   8  16   REP #$20
88:CB17  16  16   TDC
88:CB18  16  16   STA $000C,X       ; Store owner D to child +$0C and to absolute $1F0E.
88:CB1B  16  16   STA $1F0E
88:CB1E  16  16   SEP #$20
88:CB20   8  16   LDA #$04
88:CB22   8  16   STA $02           ; Select owner substate 4.
88:CB24   8  16   LDA #$01
88:CB26   8  16   STA $1F3F         ; Raise the latch again, then clear owner +$27.
88:CB29   8  16   STZ $27
88:CB2B   8  16   SEP #$10
88:CB2D   8   8   RTS
```

### 88:CB2E

Substate 4 waits before the third child.

```asm
; Source    M   X   Instruction       Interpretation
88:CB2E   8   8   LDA $1F3F
88:CB31   8   8   BNE $88:CB59      ; Require the second child's acknowledgement.
88:CB33   8   8   JSL $8282D3       ; Attempt another small allocation.
```

### 88:CB37

Third small $43 has argument 1.

```asm
; Source    M   X   Instruction       Interpretation
88:CB37   8  16   BNE $88:CB57      ; Failure leaves the owner in substate 4. The positive subtype also retries and can use the final small slot.
88:CB39   8  16   INC $0000,X
88:CB3C   8  16   LDA #$43
88:CB3E   8  16   STA $000A,X
88:CB41   8  16   LDA #$01
88:CB43   8  16   STA $000B,X       ; Positive nonzero argument selects the state 6 path.
88:CB46   8  16   REP #$20
88:CB48  16  16   TDC
88:CB49  16  16   STA $000C,X       ; Store the same D pointer.
88:CB4C  16  16   SEP #$20
88:CB4E   8  16   LDA #$01
88:CB50   8  16   STA $1F3F         ; Raise the latch and select substate 6.
88:CB53   8  16   LDA #$06
88:CB55   8  16   STA $02
88:CB57   8  16   SEP #$10
88:CB59   8   8   RTS
```

### 88:CB5A

Substate 6 awaits the last acknowledgement.

```asm
; Source    M   X   Instruction       Interpretation
88:CB5A   8   8   LDA $1F3F
88:CB5D   8   8   BNE $88:CB63      ; The state 6 child clears $1F3F at its script marker.
88:CB5F   8   8   LDA #$08
88:CB61   8   8   STA $02           ; On a later owner visit enter substate 8.
88:CB63   8   8   RTS
```

### 88:CB64

Substate 8 counts to 32 on alternating visits.

```asm
; Source    M   X   Instruction       Interpretation
88:CB64   8   8   LDA $0B9C
88:CB67   8   8   LSR A
88:CB68   8   8   BCC $88:CB83      ; Only odd $0B9C values take the update path.
88:CB6A   8   8   LDA #$0C
88:CB6C   8   8   JSL $8088CD
88:CB70   8   8   LDA $27
88:CB72   8   8   AND #$7F
88:CB74   8   8   INC A
88:CB75   8   8   STA $27           ; Increment low seven health bits.
88:CB77   8   8   CMP #$20
88:CB79   8   8   BCC $88:CB83      ; At 32 enter substate $0A with a 30-visit delay.
88:CB7B   8   8   LDA #$0A
88:CB7D   8   8   STA $02
88:CB7F   8   8   LDA #$1E
88:CB81   8   8   STA $33
88:CB83   8   8   LDA #$80
88:CB85   8   8   TSB $27           ; Restore the high bit even on a skipped count.
88:CB87   8   8   RTS
```

### 88:CB88

Substate $0A enters the owner's active state.

```asm
; Source    M   X   Instruction       Interpretation
88:CB88   8   8   DEC $33
88:CB8A   8   8   BNE $88:CBC5      ; On zero switch main state to $10 and clear substates.
88:CB8C   8   8   LDA #$10
88:CB8E   8   8   STA $01
88:CB90   8   8   STZ $02
88:CB92   8   8   STZ $03
88:CB94   8   8   LDA #$2B
88:CB96   8   8   JSL $8087A2
88:CB9A   8   8   REP #$20
88:CB9C  16   8   LDA #$0040
88:CB9F  16   8   STA $1A
88:CBA1  16   8   SEP #$20
88:CBA3   8   8   LDA #$10
88:CBA5   8   8   STA $33
88:CBA7   8   8   STZ $1F3F         ; Clear the latch for the active phase.
88:CBAA   8   8   STZ $35
88:CBAC   8   8   STZ $30
88:CBAE   8   8   INC $1F43         ; Increment $1F43 after initializing owner timers and flags.
88:CBB1   8   8   LDA $11
88:CBB3   8   8   AND #$0E
88:CBB5   8   8   STA $34
88:CBB7   8   8   LDA #$0A
88:CBB9   8   8   STA $26
88:CBBB   8   8   JSL $849FFE
88:CBBF   8   8   DEC $1F3B
88:CBC2   8   8   INC $1F08
88:CBC5   8   8   RTS
```

### 88:CBC6

Owner state $10 action dispatch and one interaction exit.

```asm
; Source    M   X   Instruction       Interpretation
88:CBC6   8   8   LDA $34
88:CBC8   8   8   TSB $11
88:CBCA   8   8   STZ $30
88:CBCC   8   8   LDX $02
88:CBCE   8   8   JSR ($CC39,X)     ; Action offset 0 can arm the second child's $1F42 display interval.
88:CBD1   8   8   REP #$20
88:CBD3  16   8   LDA #$D79D
88:CBD6  16   8   STA $20
88:CBD8  16   8   SEP #$20
88:CBDA   8   8   LDA #$13
88:CBDC   8   8   LDX $35
88:CBDE   8   8   BEQ $88:CBE2
88:CBE0   8   8   LDA #$00
88:CBE2   8   8   STA $28
88:CBE4   8   8   JSL $849B43       ; Call the shared interaction service.
88:CBE8   8   8   BEQ $88:CC19
88:CBEA   8   8   BPL $88:CC0F      ; A negative result takes the state $12 transition.
88:CBEC   8   8   LDA #$12
88:CBEE   8   8   STA $01
88:CBF0   8   8   STZ $02
88:CBF2   8   8   STZ $03
88:CBF4   8   8   LDA #$80
88:CBF6   8   8   STA $1F3F         ; This path repurposes $1F3F as $80 and clears the next four bytes.
88:CBF9   8   8   STZ $1F40
88:CBFC   8   8   STZ $1F41
88:CBFF   8   8   STZ $1F42         ; Cancel the state $0E child's update allowance.
88:CC02   8   8   STZ $1F43
88:CC05   8   8   INC $0BD8
88:CC08   8   8   INC $1F0C
88:CC0B   8   8   JML $8280B4
```

### 88:CC41

Active owner action 0, choose a branch on timer expiry.

```asm
; Source    M   X   Instruction       Interpretation
88:CC41   8   8   DEC $33
88:CC43   8   8   BNE $88:CC8B      ; While the timer is nonzero, do not set any new allowance.
88:CC45   8   8   JSL $849086
88:CC49   8   8   LSR A
88:CC4A   8   8   BCC $88:CC5D      ; The low random bit decides whether to take the $1F42 setup branch.
88:CC4C   8   8   JSL $849086
88:CC50   8   8   AND #$01
88:CC52   8   8   TAX
88:CC53   8   8   LDA #$01
88:CC55   8   8   STA $1F40,X       ; The other path targets $1F40 or $1F41, distinct from the child's allowance.
88:CC58   8   8   LDA #$02
88:CC5A   8   8   STA $02
88:CC5C   8   8   RTS
```

### 88:CC5D

Long allowance.

```asm
; Source    M   X   Instruction       Interpretation
88:CC5D   8   8   JSL $849086
88:CC61   8   8   AND #$40
88:CC63   8   8   STA $3D           ; Store a random direction bit in the reused +$3D byte.
88:CC65   8   8   JSL $849086
88:CC69   8   8   ASL A
88:CC6A   8   8   BCC $88:CC7C      ; A separate random high bit selects the interval.
88:CC6C   8   8   LDA #$06
88:CC6E   8   8   STA $02
88:CC70   8   8   LDA #$3F
88:CC72   8   8   STA $38
88:CC74   8   8   LDA #$3C
88:CC76   8   8   STA $33
88:CC78   8   8   STA $1F42         ; Action 6 sets both owner +$33 and absolute $1F42 to 60.
88:CC7B   8   8   RTS
```

### 88:CC7C

Short allowance.

```asm
; Source    M   X   Instruction       Interpretation
88:CC7C   8   8   LDA #$04
88:CC7E   8   8   STA $02
88:CC80   8   8   LDA #$08
88:CC82   8   8   STA $38
88:CC84   8   8   LDA #$1E
88:CC86   8   8   STA $33
88:CC88   8   8   STA $1F42         ; Action 4 sets +$33 and $1F42 to 30.
88:CC8B   8   8   RTS
```

### 82:82D3

Small allocator for all three requests.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3  16   8   REP #$30          ; Force both registers wide, including when the other two callers enter M8.
82:82D5  16  16   LDX #$1928
82:82D8  16  16   LDA $0000,X       ; Test the two-byte header for zero.
82:82DB  16  16   BEQ $82:833B      ; First free record exits through the shared success path.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08        ; Stride $20, end $1D08 excluded. Exhaustion returns A=1 with Z clear.
82:82E6  16  16   BCC $82:82D8
82:82E8  16  16   SEP #$20
82:82EA   8  16   LDA #$01
82:82EC   8  16   RTL
```

### 82:833B

Allocation success.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set Z and return M8/X16 with a slot base in X.
82:833D   8  16   RTL
```

### 82:825D

Signed fixed-point vertical movement, positive-speed path.

```asm
; Source    M   X   Instruction       Interpretation
82:825D   8   8   PHP
82:825E   8   8   REP #$20
82:8260  16   8   LDA $07
82:8262  16   8   SEC
82:8263  16   8   SBC $1C           ; Subtract the speed word from the low two bytes beginning at Y fraction.
82:8265  16   8   STA $07
82:8267  16   8   SEP #$20
82:8269   8   8   BIT $1D
82:826B   8   8   BMI $82:8275      ; For the observed +$0100 speed take the nonnegative fallthrough.
82:826D   8   8   LDA $09
82:826F   8   8   SBC #$00          ; Propagate the borrow into the high byte.
82:8271   8   8   STA $09
82:8273   8   8   PLP               ; Restore the caller's flags.
```

### 82:8274

Return after moving.

```asm
; Source    M   X   Instruction       Interpretation
82:8274   8   8   RTL               ; The caller decrements its timer after this return.
```

### 82:8275

Negative-speed path.

```asm
; Source    M   X   Instruction       Interpretation
82:8275   8   8   LDA $09
82:8277   8   8   SBC #$FF          ; The high-byte subtraction sign-extends a negative velocity. This child initializes a positive value.
82:8279   8   8   STA $09
82:827B   8   8   PLP
```

### 82:827C

Alternate movement return.

```asm
; Source    M   X   Instruction       Interpretation
82:827C   8   8   RTL               ; Restore the same caller convention.
```

### 84:8F07

Resolve script timing and flags independently of dispatch.

```asm
; Source    M   X   Instruction       Interpretation
84:8F07   8   8   PHP
84:8F08   8   8   PHB
84:8F09   8   8   REP #$30
84:8F0B  16  16   STA $000E
84:8F0E  16  16   LDA $16           ; Read the family at +$16.
84:8F10  16  16   AND #$00FF
84:8F13  16  16   STA $000C
84:8F16  16  16   ASL A
84:8F17  16  16   CLC
84:8F18  16  16   ADC $000C         ; Multiply by three to find the directory record at $AF:A0BA for family $3E.
84:8F1B  16  16   TAX
84:8F1C  16  16   LDA $AFA000,X     ; Read its low word and then its bank at $84:8F24.
84:8F20  16  16   STA $14
84:8F22  16  16   SEP #$20
84:8F24   8  16   LDA $AFA002,X
84:8F28   8  16   PHA
84:8F29   8  16   PLB
84:8F2A   8  16   REP #$20
84:8F2C  16  16   LDA $000E
84:8F2F  16  16   AND #$00FF
84:8F32  16  16   ASL A
84:8F33  16  16   TAY
84:8F34  16  16   LDA ($14),Y       ; Use the selector doubled as an index of relative words from $AF:BEFE.
84:8F36  16  16   ADC $14
84:8F38  16  16   STA $14           ; Common entry also reached on a timing advance.
84:8F3A  16  16   SEP #$30
84:8F3C   8   8   LDA ($14)
84:8F3E   8   8   STA $13           ; Store dwell count.
84:8F40   8   8   LDY #$01
84:8F42   8   8   LDA ($14),Y
84:8F44   8   8   STA $0F           ; Store the flags tested in states 6 and 8.
84:8F46   8   8   INY
84:8F47   8   8   LDA ($14),Y
84:8F49   8   8   STA $17
84:8F4B   8   8   LDA #$80
84:8F4D   8   8   TSB $17
84:8F4F   8   8   PLB
84:8F50   8   8   PLP               ; Restore processor flags after DB. One caller enters with X16.
```

### 84:8F51

Script service return.

```asm
; Source    M   X   Instruction       Interpretation
84:8F51   8   8   RTL               ; The ordinary calls restore M8/X8, while the state $0E tick restores M8/X16.
```

### 84:8EEA

Tick a script exactly once.

```asm
; Source    M   X   Instruction       Interpretation
84:8EEA   8   8   PHP
84:8EEB   8   8   PHB
84:8EEC   8   8   SEP #$30
84:8EEE   8   8   DEC $13
84:8EF0   8   8   BNE $84:8F4F      ; No change to the flag byte until the dwell count reaches zero.
84:8EF2   8   8   LDA #$AF
84:8EF4   8   8   PHA
84:8EF5   8   8   PLB
84:8EF6   8   8   REP #$21
84:8EF8  16   8   LDA $14
84:8EFA  16   8   ADC #$0003        ; A timing entry uses three bytes.
84:8EFD  16   8   LDY $0F
84:8EFF  16   8   BPL $84:8F38      ; Without bit 7 use the next entry directly.
84:8F01  16   8   STA $14
84:8F03  16   8   ADC ($14)         ; At bit 7 use the relative loop word after the timing entry.
84:8F05  16   8   BRA $84:8F38
```

### 82:8011

Index the request table without inspecting the payload.

```asm
; Source    M   X   Instruction       Interpretation
82:8011   8  16   PHP               ; Save P and D, set byte A and 16-bit indices.
82:8012   8  16   PHD
82:8013   8  16   SEP #$20
82:8015   8  16   REP #$10
82:8017   8  16   STZ $0002
82:801A   8  16   STZ $0003
82:801D   8  16   PEA $0000
82:8020   8  16   PLD               ; Temporarily set D to zero, so +$10 below is scratch.
82:8021   8  16   LDA $8133,Y       ; Y is already a byte displacement into two-byte words at DB:$8133.
82:8024   8  16   STA $10
82:8026   8  16   LDA $8134,Y       ; Read the high byte into scratch +$11.
82:8029   8  16   STA $11
82:802B   8  16   LDA #$85
82:802D   8  16   STA $16
82:802F   8  16   STZ $01
```

### 82:8067

Indexed service restores the caller context.

```asm
; Source    M   X   Instruction       Interpretation
82:8067   8   8   LDA #$01
82:8069   8   8   STA $A1
82:806B   8   8   PLD               ; Restore the actor's direct page.
82:806C   8   8   PLP               ; Restore P. At $88:CFD1 this gives M8/X16 and at $88:D036 it gives M16/X16.
```

### 82:806D

Return to the request site.

```asm
; Source    M   X   Instruction       Interpretation
82:806D   8  16   RTL               ; Long return. Widths shown for the first small $43 request.
```

### 80:801B

Startup data bank.

```asm
; Source    M   X   Instruction       Interpretation
80:801B   8   8   LDA #$86
80:801D   8   8   PHA
80:801E   8   8   PLB               ; DB=$86 supports the absolute word lookup at $82:8021, distinct from the bank $88 state table.
```

### 88:C6E4

Owner state $0A can enter the next phase in the same slot.

```asm
; Source    M   X   Instruction       Interpretation
88:C6E4   8   8   LDA $0BCF
88:C6E7   8   8   AND #$7F
88:C6E9   8   8   BEQ $88:C722      ; The transition test is skipped when the masked player byte is zero.
88:C6EB   8   8   JSL $849B43       ; Shared interaction service. A zero or positive result branches away.
88:C6EF   8   8   BEQ $88:C722
88:C6F1   8   8   BPL $88:C718
88:C6F3   8   8   LDA #$0C
88:C6F5   8   8   STA $01           ; A negative result writes owner state $0C and clears both nested selectors.
88:C6F7   8   8   STZ $02
88:C6F9   8   8   STZ $03
88:C6FB   8   8   INC $0BD8
88:C6FE   8   8   INC $1F0C
88:C701   8   8   LDA #$0A
88:C703   8   8   JSL $848F07
88:C707   8   8   REP #$10
88:C709   8  16   LDY #$01E8
88:C70C   8  16   JSL $828011       ; Issue the indexed control request with Y=$01E8.
88:C710   8  16   SEP #$10
88:C712   8   8   STZ $3D           ; Clear the owner's +$3D latch for the pending first-child preparation.
88:C714   8   8   JML $8280B4
```

### 84:A66D

Shared transition dispatch.

```asm
; Source    M   X   Instruction       Interpretation
84:A66D   8   8   LDX $03
84:A66F   8   8   JMP ($A672,X)     ; Owner +$03 indexes program-bank words here. Offset $14 can still return zero while the owner prepares its children.
```

### 84:A68C

Initial transition step restricts several update passes.

```asm
; Source    M   X   Instruction       Interpretation
84:A68C   8   8   INC $03
84:A68E   8   8   INC $03
84:A690   8   8   LDA #$FF
84:A692   8   8   STA $00           ; Activity $FF keeps the owner eligible in sign-filtered main updates.
84:A694   8   8   LDA #$3C
84:A696   8   8   STA $7FE000
84:A69A   8   8   INC $1F13
84:A69D   8   8   INC $1F14
84:A6A0   8   8   INC $1F15         ; Increment the main filter.
84:A6A3   8   8   INC $1F16
84:A6A6   8   8   INC $1F17         ; Increment the small filter. Positive small records cannot dispatch through the restricted pass.
84:A6A9   8   8   INC $1F18
84:A6AC   8   8   INC $1F1A
84:A6AF   8   8   INC $1F3B
84:A6B2   8   8   INC $1F31
84:A6B5   8   8   LDA $0BCF
84:A6B8   8   8   AND #$7F
84:A6BA   8   8   BEQ $84:A6C0
84:A6BC   8   8   JSL $849F85
84:A6C0   8   8   LDA #$F6
84:A6C2   8   8   LDY #$03
84:A6C4   8   8   JSL $80887F
84:A6C8   8   8   LDA #$00          ; Return zero.
84:A6CA   8   8   RTL
```

### 84:A9CD

Completion of transition step $14.

```asm
; Source    M   X   Instruction       Interpretation
84:A9CD   8   8   LDA $7FE001
84:A9D1   8   8   DEC A
84:A9D2   8   8   STA $7FE001
84:A9D6   8   8   BNE $84:A9E2      ; When the remaining count becomes zero advance by two and seed a 30-visit timer.
84:A9D8   8   8   INC $03
84:A9DA   8   8   INC $03
84:A9DC   8   8   LDA #$1E
84:A9DE   8   8   STA $7FE000
84:A9E2   8   8   LDA #$00          ; Return nonnegative, allowing +$03 >= $14 preparation.
84:A9E4   8   8   RTL
```

### 84:A9E5

Transition step $16.

```asm
; Source    M   X   Instruction       Interpretation
84:A9E5   8   8   LDA $7FE000
84:A9E9   8   8   DEC A
84:A9EA   8   8   STA $7FE000
84:A9EE   8   8   BNE $84:AA3B      ; While the global countdown remains nonzero take the zero result.
84:A9F0   8   8   LDA $0BDB
84:A9F3   8   8   CMP #$04
84:A9F5   8   8   BNE $84:AA02
84:A9F7   8   8   REP #$10
84:A9F9   8  16   LDY #$0104
84:A9FC   8  16   JSL $828011
84:AA00   8  16   SEP #$10
84:AA02   8   8   INC $03           ; Advance the nested selector on expiry.
84:AA04   8   8   INC $03
84:AA06   8   8   LDA $1F7A
84:AA09   8   8   CMP #$09
84:AA0B   8   8   BCS $84:AA3E      ; The stage $0C value passes the comparison against 9.
```

### 84:AA3B

Nonterminal return.

```asm
; Source    M   X   Instruction       Interpretation
84:AA3B   8   8   LDA #$00          ; The caller takes BPL.
84:AA3D   8   8   RTL
```

### 84:AA3E

High-stage completion.

```asm
; Source    M   X   Instruction       Interpretation
84:AA3E   8   8   LDA $1F7A
84:AA41   8   8   CMP #$0C
84:AA43   8   8   BEQ $84:AA49      ; At $1F7A=$0C skip the shared call.
84:AA45   8   8   JSL $849FFE
84:AA49   8   8   STZ $1F49
84:AA4C   8   8   STZ $1F0C
84:AA4F   8   8   STZ $0BD8
84:AA52   8   8   DEC $1F31
84:AA55   8   8   DEC $1F3B
84:AA58   8   8   DEC $1F1A
84:AA5B   8   8   LDA #$04
84:AA5D   8   8   STA $1F10
84:AA60   8   8   LDA #$80          ; Return $80. This selects state $0E back in the owner.
84:AA62   8   8   RTL
```

### 80:FBDE

Companion $6B bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FBDE   8   8   JSL $88E53F       ; Both parameter variants enter the same routine.
80:FBE2   8   8   RTS
```

### 88:E53F

Companion main dispatch.

```asm
; Source    M   X   Instruction       Interpretation
88:E53F   8   8   LDX $01
88:E541   8   8   JMP ($E544,X)     ; The two independently allocated $6B slots use another table in bank $88.
```

### 88:C6C0

Owner phase $0A.

```asm
; Source    M   X   Instruction       Interpretation
88:C6C0   8   8   LDA $34
88:C6C2   8   8   TSB $11
88:C6C4   8   8   STZ $30
88:C6C6   8   8   LDX $02
88:C6C8   8   8   JSR ($C73D,X)     ; Call the current action before setting receiver and collider for the interaction test.
88:C6CB   8   8   LDA #$12
88:C6CD   8   8   LDX $35
88:C6CF   8   8   BEQ $88:C6D3
88:C6D1   8   8   LDA #$05
88:C6D3   8   8   STA $28
88:C6D5   8   8   REP #$20
88:C6D7  16   8   LDA $36
88:C6D9  16   8   AND #$00FF
88:C6DC  16   8   CLC
88:C6DD  16   8   ADC #$D787
88:C6E0  16   8   STA $20
88:C6E2  16   8   SEP #$20
```

### 84:A73F

Shared gate offset 2 resumes normal passes before setup.

```asm
; Source    M   X   Instruction       Interpretation
84:A73F   8   8   STZ $1F13
84:A742   8   8   STZ $1F14
84:A745   8   8   STZ $1F15         ; Clear the main filter.
84:A748   8   8   STZ $1F16
84:A74B   8   8   STZ $1F17         ; Clear the small filter.
84:A74E   8   8   STZ $1F18
```

### 88:E550

Companion $6B starts on the left or right.

```asm
; Source    M   X   Instruction       Interpretation
88:E550   8   8   LDA #$2D
88:E552   8   8   STA $11
88:E554   8   8   STZ $18
88:E556   8   8   REP #$20
88:E558  16   8   LDA $0A
88:E55A  16   8   ASL A             ; Shift the ID/argument word to test argument bit 7 in carry.
88:E55B  16   8   LDA #$002A
88:E55E  16   8   LDX #$0C
88:E560  16   8   BCS $88:E567      ; Set gives X=42 and +$33=12. Clear gives X=214 and +$33=0.
88:E562  16   8   LDA #$00D6
88:E565  16   8   LDX #$00
88:E567  16   8   STA $05
88:E569  16   8   STA $35
88:E56B  16   8   STX $33
88:E56D  16   8   LDA #$0070
88:E570  16   8   STA $08           ; Both use Y=112.
88:E572  16   8   SEP #$20
88:E574   8   8   STZ $37
88:E576   8   8   STZ $2C
88:E578   8   8   LDA #$3E
88:E57A   8   8   STA $16
88:E57C   8   8   LDA #$04
88:E57E   8   8   JSL $848F07
88:E582   8   8   LDA #$02
88:E584   8   8   STA $01
88:E586   8   8   LDA #$04
88:E588   8   8   STA $12
88:E58A   8   8   STZ $04
88:E58C   8   8   LDA #$08
88:E58E   8   8   STA $27
88:E590   8   8   STA $26
88:E592   8   8   STA $30
88:E594   8   8   JML $8280B4
```

## Sources

- `docs/enemies/native/x1-small-explosion-slots.md`
- `XSharp/Engine/X1SmallEffectSlots.cs`
- `docs/levels/x1-event-review.md`
- `docs/bosses/X1.md`
- `XSharp/Engine/Entities/Enemies/Bosses/Sigma/JediSigma.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/Sigma/WolfSigma.cs`
- `docs/parity/native-code/x1/x1-actor-65.md`
- `docs/parity/native-code/x1/x1-actor-6b.md`
- `tools/parity/test_x1_sigma_handoff.py`

## Open questions

- X1 USA SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. No type 1 $43 among 1,147 tuples. Stage $0C index 1 is type 3 $65, parameter 0 at (128,176). HunterBaseStudio's event category and ObjectId are distinct. Keep these children dynamic. The $87:B8F5 writer uses the main allocator instead.
- The first allocation can retry through t129. Failure through this deadline, even if caused only by a busy worker, leaves the owner waiting after t131 in the controlled cohort. The later two allocations retry until capacity returns. Verify actual occupancy, worker latency and admission gates in play.
- The tests use the $65 owner in the first regular slot. They confirm selection, coordinates and marker timing under consecutive scans. Visual identity, lifetime after owner retirement and managed parity with the empty WolfSigma class remain open.
