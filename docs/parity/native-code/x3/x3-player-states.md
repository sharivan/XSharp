# X3 — Player dispatch, walk startup and direction-dependent ground speed

Static review of the USA X3 revision. Player phase +$01 selects the action dispatcher. Action +$02 and phase +$03 are already byte offsets into word tables. Idle writes a requested walk state without calling the mover. On an uninterrupted start, action $02 loads a five-count timer and decrements it immediately, making four horizontal moves of magnitude $0100 before a fifth pass selects action $04 without moving. Releasing direction during $04 loads a ten-count resume window, whereas contact in the held direction clears it. Idle initialization leaves the counter alone. Decision passes decrement it before checking for a fast resume. On $04, the prior velocity sign or stationary facing determines the speed class, while current input determines the new sign. In XSharp compare state, stored speed and displacement independently, especially at reversal and the no-move transitions.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player direct page ($09D8) | +$01 | 1 | Outer phase. Offset $02 selects ordinary active-player processing. | `04:8054` |
| Player direct page ($09D8) | +$02 | 1 | Even action byte, also multiplied by three for the motion record. Ground actions are $00 idle, $02 walk startup and $04 sustained walk. | `04:823F`, `04:B900`, `04:A6F0`, `04:AF67` |
| Player direct page ($09D8) | +$03 | 1 | Unscaled phase offset. Ground tables use $00 for initialization and $02 for decisions. | `04:8238`, `04:B902`, `04:82C7`, `04:82D2`, `04:8379`, `04:8384`, `04:83E3`, `04:83EE`, `04:A6F2` |
| Player direct page ($09D8) | +$04 | 3 | Little-endian horizontal position in 1/256 pixel units. Byte +$04 is fractional and +$05..+$06 are the integer portion. | `02:D7F6`, `02:D7FA`, `02:D806`, `02:D80E` |
| Player direct page ($09D8) | +$11 | 1 | Bit 6 selects the leading-side sign during idle admission and the remap direction at zero stored speed. | `04:C9EB`, `04:CB21`, `04:CB28` |
| Player direct page ($09D8) | +$1A | 2 | Signed horizontal displacement per movement call in 1/256 pixel units. The old high byte carries the orientation used by the speed table. | `04:AF7F`, `04:AFA1`, `04:CAFB`, `04:CAFD`, `04:CB09`, `02:D7F8` |
| Player direct page ($09D8) | +$1C | 2 | Vertical velocity copied from the current action record. The three reviewed ground entries are zero. | `04:AF84` |
| Player direct page ($09D8) | +$1E | 1 | Gravity byte loaded from motion record offset four. Zero here. | `04:AF8B` |
| Player direct page ($09D8) | +$20 | 2 | Descriptor offset read with 16-bit X. Indexed bytes at offsets five through nine parameterize the side samples in the data bank. | `04:C9E5`, `04:CA11` |
| Player direct page ($09D8) | +$29 | 1 | Signed horizontal sample offset. The second sample retains it. | `04:C9F5`, `04:8347` |
| Player direct page ($09D8) | +$2A | 1 | Vertical sample offset, recomputed for each side probe. | `04:CA02`, `04:CA1E`, `04:8353` |
| Player direct page ($09D8) | +$2B | 2 | Two adjacent one-byte contact masks combined by OR into +$5E. | `04:800E`, `04:8010` |
| Player direct page ($09D8) | +$2E | 1 | Raw class input. On values 0 through 13, the base class is 4 for 0 or 13, 0 for 1..2, 1 for 3..4, 2 for 5..8 and 3 for 9..12. | `04:CADB` |
| Player direct page ($09D8) | +$37 | 1 | Held directions in the high byte of the control word. Horizontal Right $01 and Left $02 can both participate in contact detection. Down $04 and Up $08 reach the vertical paths. | `04:A62A`, `04:83B6`, `04:8422`, `04:8341`, `04:835F` |
| Player direct page ($09D8) | +$3B | 1 | Action input high byte. Bit 7 requests the jump check. Bit 6 can enter the pose service. | `04:8305`, `04:8313`, `04:83A7`, `04:8410` |
| Player direct page ($09D8) | +$4E | 1 | Shared action counter. Startup writes five and decrements on that same pass. A different vertical path stores $2A. | `04:838B`, `04:83D2`, `04:836C` |
| Player direct page ($09D8) | +$4F | 1 | Fast resume countdown. Walk release stores ten. A held-direction collision clears it. Idle tests the remaining value after its optional decrement. | `04:843F`, `04:842A`, `04:8322`, `04:8326`, `04:8338` |
| Player direct page ($09D8) | +$5C | 2 | Horizontal reference magnitude initialized to $0178 in idle and walk. The actual position add reads +$1A. | `04:B90A` |
| Player direct page ($09D8) | +$5E | 1 | Combined contact bits. The low two overlap held directions. Bit 2 indicates floor support. | `04:8012`, `04:82F8`, `04:83BA`, `04:83C1`, `04:8426`, `04:842F` |
| Player direct page ($09D8) | +$69 | 1 | Requested facing. Left writes zero and Right writes $40. A 16-bit BIT starting at +$68 sees this bit in V. | `04:A630`, `04:A639`, `04:AF77`, `04:AF99` |
| Player direct page ($09D8) | +$A3 | 1 | Pending request. Bit 7 marks a request and low seven bits normally supply the action. $EC is special. | `04:8213`, `04:821C`, `04:8227`, `04:823A`, `04:A6DE` |
| Player direct page ($09D8) | +$A5 | 1 | Bit 7 enables the one-shot substate override. Idle initialization separately clears bit 4. | `04:822E`, `04:8234`, `04:82DC` |
| Player direct page ($09D8) | +$A6 | 1 | Initial substate when pending override is admitted. | `04:8236` |
| Player direct page ($09D8) | +$9C | 2 | Auxiliary input bits merged into the held word at +$36. | `04:8032`, `04:8041` |
| Player direct page ($09D8) | +$9E | 2 | Auxiliary input bits merged into the action word at +$3A. | `04:8034`, `04:8045` |
| Player direct page ($09D8) | +$A0 | 2 | Snapshot of +$3A before the auxiliary merge, subject to the same conditional $4000 clear. | `04:8030`, `04:803F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:80C1` | `D0 81` | `04` | `04:81D0` | `04:8056` | Active player handler at offset $02 of the two-word outer table. |
| `04:824B` | `C7 82` | `04` | `04:82C7` | `04:8241` | Action $00, idle dispatcher. |
| `04:824D` | `79 83` | `04` | `04:8379` | `04:8241` | Action $02, walk startup dispatcher. |
| `04:824F` | `E3 83` | `04` | `04:83E3` | `04:8241` | Action $04, sustained walk dispatcher. |
| `04:82CC` | `D0 82` | `04` | `04:82D0` | `04:82C9` | Idle phase $00. |
| `04:82CE` | `F8 82` | `04` | `04:82F8` | `04:82C9` | Idle phase $02. |
| `04:837E` | `82 83` | `04` | `04:8382` | `04:837B` | Startup phase $00. |
| `04:8380` | `98 83` | `04` | `04:8398` | `04:837B` | Startup phase $02. |
| `04:83E8` | `EC 83` | `04` | `04:83EC` | `04:83E5` | Walk phase $00. |
| `04:83EA` | `01 84` | `04` | `04:8401` | `04:83E5` | Walk phase $02. |
| `04:8218` | `D4 A6` | `04` | `04:A6D4` | `04:8217` | Current-action request filter. |
| `04:8329` | `2A A6` | `04` | `04:A62A` | `04:8328` | Held direction and requested facing. |
| `04:832E` | `E3 C9 04` | encoded | `04:C9E3` | `04:832D` | Long call to the leading-side admission gate. |
| `04:8387` | `67 AF` | `04` | `04:AF67` | `04:8386` | Load the startup motion record. |
| `04:83D9` | `00 B9` | `04` | `04:B900` | `04:83D8` | Tail call to install walk after startup. |
| `04:83DC` | `62 B8` | `04` | `04:B862` | `04:83DB` | Integrate startup motion. |
| `04:8442` | `EA A6` | `04` | `04:A6EA` | `04:8441` | Walk release tail call to idle setup selection. |
| `04:8445` | `8E AF` | `04` | `04:AF8E` | `04:8444` | Refresh signed walk speed. |
| `04:8448` | `62 B8` | `04` | `04:B862` | `04:8447` | Integrate sustained motion. |
| `04:AF8F` | `FB CA 04` | encoded | `04:CAFB` | `04:AF8E` | Long call to orient the movement class. |
| `04:CB02` | `D9 CA 04` | encoded | `04:CAD9` | `04:CB01` | Long call for the base class while moving. |
| `04:CB1A` | `D9 CA 04` | encoded | `04:CAD9` | `04:CB19` | Long call for the base class while stationary. |
| `04:B863` | `F3 D7 02` | encoded | `02:D7F3` | `04:B862` | Long call to the signed horizontal adder. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:B278` | `033278` | `04:AF74`, `04:AF81`, `04:AF88` | 1 | 5 | 2 + 2 + 1 | 5 | Operand `06:B272`, first byte index 6. Action $02, byte displacement $06, file $033278. Under DBR $06 the two words give horizontal magnitude 256 and positive-up velocity 0 in 8.8 units. Gravity is 0. Only five bytes of the six-byte record are read. A widens for the words, X stays short. |
| `06:B27E` | `03327E` | `04:AF74`, `04:AF81`, `04:AF88` | 1 | 5 | 2 + 2 + 1 | 5 | Operand `06:B272`, first byte index 12. Action $04, byte displacement $0C, file $03327E. Under DBR $06 the two words give horizontal magnitude 376 and positive-up velocity 0 in 8.8 units. Gravity is 0. Only five bytes of the six-byte record are read. A widens for the words, X stays short. |
| `06:B284` | `033284` | `04:AF74`, `04:AF81`, `04:AF88` | 1 | 5 | 2 + 2 + 1 | 5 | Operand `06:B272`, first byte index 18. Action $06, byte displacement $12, file $033284. Under DBR $06 the two words give horizontal magnitude 0 and positive-up velocity 1363 in 8.8 units. Gravity is 64. Only five bytes of the six-byte record are read. A widens for the words, X stays short. |
| `06:B28A` | `03328A` | `04:AF74`, `04:AF81`, `04:AF88` | 1 | 5 | 2 + 2 + 1 | 5 | Operand `06:B272`, first byte index 24. Action $08, byte displacement $18, file $03328A. Under DBR $06 the two words give horizontal magnitude 0 and positive-up velocity 0 in 8.8 units. Gravity is 64. Only five bytes of the six-byte record are read. A widens for the words, X stays short. |
| `06:B2A2` | `0332A2` | `04:AF74`, `04:AF81`, `04:AF88` | 1 | 5 | 2 + 2 + 1 | 5 | Operand `06:B272`, first byte index 48. Action $10, byte displacement $30, file $0332A2. Under DBR $06 the two words give horizontal magnitude 376 and positive-up velocity 1363 in 8.8 units. Gravity is 64. Only five bytes of the six-byte record are read. A widens for the words, X stays short. |
| `06:B2A8` | `0332A8` | `04:AF74`, `04:AF81`, `04:AF88` | 1 | 5 | 2 + 2 + 1 | 5 | Operand `06:B272`, first byte index 54. Action $12, byte displacement $36, file $0332A8. Under DBR $06 the two words give horizontal magnitude 256 and positive-up velocity -512 in 8.8 units. Gravity is 0. Only five bytes of the six-byte record are read. A widens for the words, X stays short. |
| `06:B2AE` | `0332AE` | `04:AF74`, `04:AF81`, `04:AF88` | 1 | 5 | 2 + 2 + 1 | 5 | Operand `06:B272`, first byte index 60. Action $14, byte displacement $3C, file $0332AE. Under DBR $06 the two words give horizontal magnitude 885 and positive-up velocity 0 in 8.8 units. Gravity is 0. Only five bytes of the six-byte record are read. A widens for the words, X stays short. |
| `06:B320` | `033320` | `04:AF74`, `04:AF81`, `04:AF88` | 1 | 5 | 2 + 2 + 1 | 5 | Operand `06:B272`, first byte index 174. Action $3A, byte displacement $AE, file $033320. Under DBR $06 the two words give horizontal magnitude 0 and positive-up velocity 0 in 8.8 units. Gravity is 64. Only five bytes of the six-byte record are read. A widens for the words, X stays short. |
| `06:B326` | `033326` | `04:AF96` | 6 | 2 | 2 | 12 | At file $033326, the six 8.8 walk magnitudes are 456, 376, 408, 376, 376 and 376. A16, X8, DBR $06. The old velocity and pose determine X. Bit 6 of +$69 independently determines the new sign through the word BIT at $04:AF99. Y velocity is preserved. |
| `06:B46C` | `03346C` | `04:CB15` | 4 | 1 | 1 | 4 | DBR $06, A8/X8. At file $03346C a positive prior VX maps surface classes 0, 1, 2, 3 to 1, 0, 3, 2. When stationary the same four bytes are fetched at $04:CB2D if +$11 bit 6 is set. Base class four bypasses both table reads. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:8000

Establish player direct page and collect contact bits.

```asm
; Source    M   X   Instruction       Interpretation
04:8000   8   8   PHP               ; Save status, then the caller direct page. Initial widths are immaterial to PHP and PHD.
04:8001   8   8   PHD
04:8002   8   8   SEP #$30          ; SEP sets 8-bit accumulator and indexes for player dispatch.
04:8004   8   8   PEA $09D8         ; Push the player base $09D8 for PLD.
04:8007   8   8   PLD
04:8008   8   8   JSL $04CAFB       ; Compute the movement class before this pass, separately from the later walk refresh.
04:800C   8   8   STA $65
04:800E   8   8   LDA $2B           ; Combine two contact bytes.
04:8010   8   8   ORA $2C
04:8012   8   8   STA $5E           ; Publish their union to +$5E.
```

### 04:8014

Combine control words before choosing the player handler.

```asm
; Source    M   X   Instruction       Interpretation
04:8014   8   8   LDA $1F1D         ; Combine the global byte with +$30 and +$88.
04:8017   8   8   ORA $30
04:8019   8   8   ORA $88
04:801B   8   8   STA $8A           ; Save the combined flags in +$8A.
04:801D   8   8   JSR $B162         ; Run the five preliminary player services before merging input.
04:8020   8   8   JSR $B1A8
04:8023   8   8   JSR $B209
04:8026   8   8   JSR $B264
04:8029   8   8   JSR $B332
04:802C   8   8   REP #$20          ; Widen A to operate on complete control words.
04:802E  16   8   LDA $3A
04:8030  16   8   STA $A0           ; Save +$3A to +$A0 before the merge.
04:8032  16   8   LDA $9C
04:8034  16   8   ORA $9E           ; Combine the two auxiliary input masks.
04:8036  16   8   AND #$4000
04:8039  16   8   BEQ $04:8041      ; When bit $4000 is absent, skip clearing it in the three destination words.
04:803B  16   8   TRB $36           ; Clear only $4000 in +$36, +$3A and +$A0.
04:803D  16   8   TRB $3A
04:803F  16   8   TRB $A0
04:8041  16   8   LDA $9C
04:8043  16   8   TSB $36           ; Set auxiliary +$9C bits in the held control word.
04:8045  16   8   LDA $9E
04:8047  16   8   TSB $3A           ; Set auxiliary +$9E bits in the action input word.
```

### 04:8049

Choose the outer player handler after input preparation.

```asm
; Source    M   X   Instruction       Interpretation
04:8049  16   8   SEP #$20          ; Restore 8-bit accumulator after the control-word merge. Indexes remain 8-bit.
04:804B   8   8   JSR $AFBF
04:804E   8   8   JSR $B753
04:8051   8   8   JSR $B7C5
04:8054   8   8   LDX $01           ; Use the phase byte as an unscaled table offset.
04:8056   8   8   JSR ($80BF,X)     ; Call the bank-$04 word at $80BF+X. Offset $02 enters the active pass.
```

### 04:81D0

Test an early diversion before ordinary player actions.

```asm
; Source    M   X   Instruction       Interpretation
04:81D0   8   8   LDA $1F36
04:81D3   8   8   BEQ $04:81E4      ; Zero or negative values bypass this diversion.
04:81D5   8   8   BMI $04:81E4
04:81D7   8   8   LDA $02
04:81D9   8   8   CMP #$1A
04:81DB   8   8   BEQ $04:81E4      ; Action $1A skips the diversion too.
04:81DD   8   8   LDA $27
04:81DF   8   8   BEQ $04:81E4      ; A zero +$27 continues to the main pass.
04:81E1   8   8   JMP $A86C         ; Tail transfer outside this review.
```

### 04:81E4

Advance counters and run the pre-dispatch services.

```asm
; Source    M   X   Instruction       Interpretation
04:81E4   8   8   LDA $6B
04:81E6   8   8   BEQ $04:81FE      ; Skip the +$6B countdown when zero.
04:81E8   8   8   LDA $6B
04:81EA   8   8   AND #$01
04:81EC   8   8   STA $0E           ; Copy the low bit to +$0E.
04:81EE   8   8   LDA $02
04:81F0   8   8   CMP #$18
04:81F2   8   8   BEQ $04:81FE      ; Action $18 bypasses the countdown after that copy.
04:81F4   8   8   DEC $6B
04:81F6   8   8   BNE $04:81FE      ; Only expiration forces +$0E to one and clears +$30.
04:81F8   8   8   LDA #$01
04:81FA   8   8   STA $0E
04:81FC   8   8   STZ $30
04:81FE   8   8   LDA $56
04:8200   8   8   BEQ $04:8204      ; Do not wrap an already zero +$56.
04:8202   8   8   DEC $56
04:8204   8   8   JSR $AA46         ; Run the preliminary action and input services before consuming requests.
04:8207   8   8   JSR $AB61
04:820A   8   8   JSR $A8C8
04:820D   8   8   JSR $A994
04:8210   8   8   JSR $B104         ; Update +$73 before checking +$A3. This service can also clear the idle substate.
```

### 04:8213

Admit a pending request or keep the current action.

```asm
; Source    M   X   Instruction       Interpretation
04:8213   8   8   LDA $A3
04:8215   8   8   BPL $04:823C      ; Bit 7 clear skips pending action processing.
04:8217   8   8   JSR $A6D4         ; Check current-action exclusions.
04:821A   8   8   BEQ $04:823C      ; A rejection leaves the pending byte intact.
04:821C   8   8   LDA $A3
04:821E   8   8   CMP #$EC
04:8220   8   8   BNE $04:8227      ; Only $EC uses the special handler.
04:8222   8   8   JSR $A7D0         ; Handle $EC outside the normal low-seven-bit setter.
04:8225   8   8   BRA $04:823A      ; Join the request-clear path.
```

### 04:8227

Install a normal request and optional initial substate.

```asm
; Source    M   X   Instruction       Interpretation
04:8227   8   8   LDA $A3
04:8229   8   8   AND #$7F          ; Strip the pending marker.
04:822B   8   8   JSR $B900         ; Write +$02 and zero +$03.
04:822E   8   8   LDA $A5
04:8230   8   8   BPL $04:823A      ; Only +$A5 bit 7 overrides the initial substate.
04:8232   8   8   LDA #$80
04:8234   8   8   TRB $A5           ; Consume just the override flag.
04:8236   8   8   LDA $A6
04:8238   8   8   STA $03           ; Copy +$A6 into +$03.
04:823A   8   8   STZ $A3           ; Clear an accepted request.
```

### 04:823C

Dispatch a single action, then perform common cleanup.

```asm
; Source    M   X   Instruction       Interpretation
04:823C   8   8   JSR $A9E0         ; Helmet recovery runs before action selection.
04:823F   8   8   LDX $02           ; Load the raw action byte.
04:8241   8   8   JSR ($824B,X)     ; JSR through the bank-$04 word table. Its three first slots are idle, startup and sustained walk.
04:8244   8   8   LDA #$29
04:8246   8   8   TRB $AC           ; Clear bits $29 of +$AC after the action returns.
04:8248   8   8   JMP $A600         ; Tail transfer to the shared post-action service.
```

### 04:A6D4

Check whether a pending action may be consumed.

```asm
; Source    M   X   Instruction       Interpretation
04:A6D4   8   8   LDA $02
04:A6D6   8   8   CMP #$0C
04:A6D8   8   8   BEQ $04:A6E6      ; An equal comparison for current $0C returns Z set.
04:A6DA   8   8   CMP #$58
04:A6DC   8   8   BNE $04:A6E6      ; Other actions except $58 return Z clear.
04:A6DE   8   8   LDA $A3
04:A6E0   8   8   CMP #$8C
04:A6E2   8   8   BEQ $04:A6E7      ; For current $58 only request $8C branches to the nonzero result.
04:A6E4   8   8   LDA #$00          ; Reject the other requests for $58.
04:A6E6   8   8   RTS
```

### 04:A6E7

Accept the $58 to $0C request.

```asm
; Source    M   X   Instruction       Interpretation
04:A6E7   8   8   LDA #$01          ; Return Z clear for the $8C exception.
04:A6E9   8   8   RTS
```

### 04:B900

Replace action and reset its entry phase.

```asm
; Source    M   X   Instruction       Interpretation
04:B900   8   8   STA $02           ; The caller supplies an even byte offset.
04:B902   8   8   STZ $03           ; Select the new action initializer, with no implicit redispatch.
04:B904   8   8   RTS
```

### 04:82C7

Select the idle phase.

```asm
; Source    M   X   Instruction       Interpretation
04:82C7   8   8   LDX $03           ; Use +$03 as a word-table byte offset.
04:82C9   8   8   JMP ($82CC,X)     ; Tail-dispatch to idle entry or idle decision.
```

### 04:82D0

Initialize idle on its own update.

```asm
; Source    M   X   Instruction       Interpretation
04:82D0   8   8   LDA #$02
04:82D2   8   8   STA $03           ; Select the decision path for the next dispatch.
04:82D4   8   8   LDA #$01
04:82D6   8   8   TRB $7E           ; Clear +$7E bit 0.
04:82D8   8   8   TSB $C2           ; Set +$C2 bit 0.
04:82DA   8   8   LDA #$10
04:82DC   8   8   TRB $A5           ; Clear bit 4 in +$A5.
04:82DE   8   8   JSR $B645         ; Run the player setup service.
04:82E1   8   8   JSR $AF67         ; Load the action $00 zero-velocity record.
04:82E4   8   8   SEP #$20
04:82E6   8   8   JSR $B905         ; Seed +$5C with $0178, separate from actual horizontal speed.
04:82E9   8   8   JSR $A63C         ; Prepare the player pose.
04:82EC   8   8   LDA #$00
04:82EE   8   8   CLC
04:82EF   8   8   ADC $6F
04:82F1   8   8   CLC
04:82F2   8   8   ADC $73
04:82F4   8   8   JSR $B8F4         ; Install the selector derived from +$6F and +$73.
04:82F7   8   8   RTS               ; Return without testing direction or decrementing the resume timer.
```

### 04:82F8

Require floor contact before idle decisions.

```asm
; Source    M   X   Instruction       Interpretation
04:82F8   8   8   LDA $5E
04:82FA   8   8   BIT #$04
04:82FC   8   8   BNE $04:8301      ; Bit $04 of the contact union admits grounded processing.
04:82FE   8   8   JMP $A75B         ; No floor sends the player to action $08.
```

### 04:8301

Check pose and jump conditions before horizontal input.

```asm
; Source    M   X   Instruction       Interpretation
04:8301   8   8   LDA $59
04:8303   8   8   BNE $04:830B      ; Nonzero +$59 forces the pose service.
04:8305   8   8   LDA $3B
04:8307   8   8   BIT #$40
04:8309   8   8   BEQ $04:8313      ; Otherwise skip it when +$3B bit 6 is clear.
04:830B   8   8   LDA #$00
04:830D   8   8   CLC
04:830E   8   8   ADC $73
04:8310   8   8   JSR $A407         ; Use the idle pose variant.
04:8313   8   8   LDA $3B
04:8315   8   8   BIT #$80
04:8317   8   8   BEQ $04:8322      ; Skip the jump probe unless bit 7 is set.
04:8319   8   8   JSL $04C988       ; Consult the jump gate.
04:831D   8   8   BCS $04:8322      ; Carry set continues grounded processing.
04:831F   8   8   JMP $A6FE         ; Carry clear leaves via the jump setup.
```

### 04:8322

Choose startup or direct walk using the post-decrement timer.

```asm
; Source    M   X   Instruction       Interpretation
04:8322   8   8   LDA $4F
04:8324   8   8   BEQ $04:8328      ; Do not decrement a zero resume counter.
04:8326   8   8   DEC $4F           ; A value of one expires before this decision.
04:8328   8   8   JSR $A62A         ; Set requested facing and test held horizontal direction.
04:832B   8   8   BEQ $04:8341      ; No direction continues to the vertical-input checks.
04:832D   8   8   JSL $04C9E3       ; Sample the leading side before admitting movement.
04:8331   8   8   BCS $04:8341      ; A blocked result bypasses both action writes.
04:8333   8   8   LDA #$02
04:8335   8   8   JSR $B900         ; Install startup $02 with +$03 zero.
04:8338   8   8   LDA $4F
04:833A   8   8   BEQ $04:8341      ; At zero, retain $02 unless later vertical-input processing redirects it.
04:833C   8   8   LDA #$04
04:833E   8   8   JMP $B900         ; A surviving timer replaces $02 with $04 and returns directly.
```

### 04:8341

Check held Down after the ordinary direction path.

```asm
; Source    M   X   Instruction       Interpretation
04:8341   8   8   LDA $37
04:8343   8   8   BIT #$04
04:8345   8   8   BEQ $04:835F      ; No Down skips the lower probe.
04:8347   8   8   STZ $29           ; Set the horizontal probe offset to zero.
04:8349   8   8   LDA $B6
04:834B   8   8   BEQ $04:8351      ; Choose the lower probe distance from +$B6.
04:834D   8   8   LDA #$1C
04:834F   8   8   BRA $04:8353      ; Use $1C when +$B6 is nonzero.
```

### 04:8351

Test the lower sample result.

```asm
; Source    M   X   Instruction       Interpretation
04:8351   8   8   LDA #$18          ; Default the vertical offset to $18.
04:8353   8   8   STA $2A           ; Both branches write the chosen offset.
04:8355   8   8   JSR $B5AD         ; Sample with the configured offsets.
04:8358   8   8   CMP #$13
04:835A   8   8   BNE $04:835F      ; Only result $13 takes this transition.
04:835C   8   8   JMP $A8B3         ; Leave the grounded action path.
```

### 04:835F

Test the alternative Up transition.

```asm
; Source    M   X   Instruction       Interpretation
04:835F   8   8   LDA $37
04:8361   8   8   BIT #$08
04:8363   8   8   BEQ $04:8371      ; Without Up continue to pose handling.
04:8365   8   8   JSR $B723         ; Ask the vertical transition service.
04:8368   8   8   BNE $04:8371      ; A nonzero result keeps the current selection.
04:836A   8   8   LDA #$2A
04:836C   8   8   STA $4E           ; This alternate transition reuses +$4E for $2A.
04:836E   8   8   JMP $A89D         ; Tail transfer to the alternate action.
```

### 04:8371

Finish the decision pass without a horizontal move.

```asm
; Source    M   X   Instruction       Interpretation
04:8371   8   8   LDA #$50
04:8373   8   8   CLC
04:8374   8   8   ADC $73           ; Add the pose variant to $50.
04:8376   8   8   JMP $A617         ; Tail transfer to the animation service even if startup was just selected.
```

### 04:8379

Select the walk startup phase.

```asm
; Source    M   X   Instruction       Interpretation
04:8379   8   8   LDX $03           ; Read the phase byte.
04:837B   8   8   JMP ($837E,X)     ; Offsets $00 and $02 select setup and ongoing startup.
```

### 04:8382

Initialize startup and fall straight into its decision code.

```asm
; Source    M   X   Instruction       Interpretation
04:8382   8   8   LDA #$02
04:8384   8   8   STA $03           ; Mark the next pass as active.
04:8386   8   8   JSR $AF67         ; The action $02 record seeds signed speed of magnitude $0100 once.
04:8389   8   8   LDA #$05
04:838B   8   8   STA $4E           ; Set five before the first decrement.
04:838D   8   8   JSR $A63C         ; Prepare the player pose.
04:8390   8   8   LDA #$24
04:8392   8   8   CLC
04:8393   8   8   ADC $6F
04:8395   8   8   JSR $B8F4         ; Install selector $24 plus +$6F. Fall through to $8398.
```

### 04:8398

Apply startup pose and jump gates.

```asm
; Source    M   X   Instruction       Interpretation
04:8398   8   8   LDA $59
04:839A   8   8   BNE $04:83A2      ; An active +$59 forces the pose service.
04:839C   8   8   LDA $3B
04:839E   8   8   BIT #$40
04:83A0   8   8   BEQ $04:83A7      ; Otherwise bit 6 determines whether to run the service.
04:83A2   8   8   LDA #$24
04:83A4   8   8   JSR $A407         ; Use the startup variant.
04:83A7   8   8   LDA $3B
04:83A9   8   8   BIT #$80
04:83AB   8   8   BEQ $04:83B6      ; Only bit 7 requests the jump gate.
04:83AD   8   8   JSL $04C988       ; Check jump eligibility before contact.
04:83B1   8   8   BCS $04:83B6      ; Carry set resumes startup.
04:83B3   8   8   JMP $A6FE         ; Transfer to jump setup.
```

### 04:83B6

Stop startup for contact in a held direction.

```asm
; Source    M   X   Instruction       Interpretation
04:83B6   8   8   LDA $37
04:83B8   8   8   AND #$03          ; Keep both horizontal bits for the contact test.
04:83BA   8   8   BIT $5E
04:83BC   8   8   BEQ $04:83C1      ; No overlap continues to the floor test.
04:83BE   8   8   JMP $A6EA         ; Return to idle without a resume-counter write here.
```

### 04:83C1

Test floor after the side check.

```asm
; Source    M   X   Instruction       Interpretation
04:83C1   8   8   LDA $5E
04:83C3   8   8   BIT #$04
04:83C5   8   8   BNE $04:83CA      ; A floor continues startup.
04:83C7   8   8   JMP $A75B         ; No floor selects action $08.
```

### 04:83CA

Require held horizontal input throughout startup.

```asm
; Source    M   X   Instruction       Interpretation
04:83CA   8   8   JSR $A62A         ; Refresh facing without reloading the startup velocity.
04:83CD   8   8   BNE $04:83D2      ; A held direction admits the countdown.
04:83CF   8   8   JMP $A6EA         ; Release returns to idle without loading $0A.
```

### 04:83D2

Decrement even on the setup pass and leave before moving at zero.

```asm
; Source    M   X   Instruction       Interpretation
04:83D2   8   8   DEC $4E           ; The uninterrupted counter sequence is 4, 3, 2, 1, 0.
04:83D4   8   8   BNE $04:83DB      ; Only nonzero counts take the movement path.
04:83D6   8   8   LDA #$04
04:83D8   8   8   JMP $B900         ; Select action $04 for its own next dispatch without integrating on this pass.
```

### 04:83DB

Integrate the saved startup speed.

```asm
; Source    M   X   Instruction       Interpretation
04:83DB   8   8   JSR $B862         ; Add stored +$1A to the horizontal position.
04:83DE   8   8   LDA #$74
04:83E0   8   8   JMP $A617         ; Finish through the animation service with selector $74.
```

### 04:83E3

Select the sustained walk phase.

```asm
; Source    M   X   Instruction       Interpretation
04:83E3   8   8   LDX $03           ; Load the phase byte.
04:83E5   8   8   JMP ($83E8,X)     ; Offsets $00 and $02 select setup and active walk.
```

### 04:83EC

Initialize sustained walk and fall through to the active gates.

```asm
; Source    M   X   Instruction       Interpretation
04:83EC   8   8   LDA #$02
04:83EE   8   8   STA $03           ; Select the active phase.
04:83F0   8   8   JSR $B905         ; Initialize +$5C independently of +$1A.
04:83F3   8   8   JSR $AF67         ; Load the action $04 base speed before the direction-dependent refresh.
04:83F6   8   8   JSR $A63C         ; Prepare the player pose.
04:83F9   8   8   LDA #$0C
04:83FB   8   8   CLC
04:83FC   8   8   ADC $6F
04:83FE   8   8   JSR $B8F4         ; Install selector $0C plus +$6F and continue immediately.
```

### 04:8401

Resolve pose and jump before sustained walk motion.

```asm
; Source    M   X   Instruction       Interpretation
04:8401   8   8   LDA $59
04:8403   8   8   BNE $04:840B      ; An active +$59 forces the pose service.
04:8405   8   8   LDA $3B
04:8407   8   8   BIT #$40
04:8409   8   8   BEQ $04:8410      ; Otherwise bit 6 determines whether to call it.
04:840B   8   8   LDA #$0C
04:840D   8   8   JSR $A32F         ; Use the sustained walk pose variant.
04:8410   8   8   LDA $3B
04:8412   8   8   BIT #$80
04:8414   8   8   BEQ $04:8422      ; Bit 7 clear skips the jump gate.
04:8416   8   8   JSL $04C988       ; Probe for jump admission.
04:841A   8   8   BCS $04:8422      ; Carry set continues walking.
04:841C   8   8   JSR $A6FE         ; Initialize jumping.
04:841F   8   8   JMP $845C         ; Unlike the startup tail call, the walk path enters the jump handler immediately.
```

### 04:8422

A directional block cancels fast resume.

```asm
; Source    M   X   Instruction       Interpretation
04:8422   8   8   LDA $37
04:8424   8   8   AND #$03          ; Mask held directions to left and right.
04:8426   8   8   BIT $5E
04:8428   8   8   BEQ $04:842F      ; Only a matching low contact bit blocks this path.
04:842A   8   8   STZ $4F           ; Clear the resume counter before idling.
04:842C   8   8   JMP $A6EA         ; Return through the common idle setter.
```

### 04:842F

Require continuing floor support.

```asm
; Source    M   X   Instruction       Interpretation
04:842F   8   8   LDA $5E
04:8431   8   8   BIT #$04
04:8433   8   8   BNE $04:8438      ; With floor, process input.
04:8435   8   8   JMP $A75B         ; Without floor, set action $08.
```

### 04:8438

A direction release arms fast resume.

```asm
; Source    M   X   Instruction       Interpretation
04:8438   8   8   JSR $A62A         ; Update the requested facing and direction result.
04:843B   8   8   BNE $04:8444      ; A nonzero direction continues walking.
04:843D   8   8   LDA #$0A
04:843F   8   8   STA $4F           ; Store ten on release.
04:8441   8   8   JMP $A6EA         ; Select idle, leaving +$4F intact.
```

### 04:8444

Refresh signed speed and move before testing presentation flags.

```asm
; Source    M   X   Instruction       Interpretation
04:8444   8   8   JSR $AF8E         ; Select speed by previous motion and current facing.
04:8447   8   8   JSR $B862         ; Integrate horizontal position before either animation branch.
04:844A   8   8   LDA $7E
04:844C   8   8   BIT #$08
04:844E   8   8   BEQ $04:8456      ; When bit $08 is clear, update the pose unconditionally.
04:8450   8   8   LDA $09CC
04:8453   8   8   LSR A
04:8454   8   8   BCC $04:845B      ; With bit $08 set and an even $09CC, skip the pose path only.
04:8456   8   8   LDA #$5C
04:8458   8   8   JMP $A5D9         ; Pass $5C to the animation service.
```

### 04:845B

Return after movement with no further pose call.

```asm
; Source    M   X   Instruction       Interpretation
04:845B   8   8   RTS               ; The horizontal add already occurred.
```

### 04:A62A

Resolve left before right.

```asm
; Source    M   X   Instruction       Interpretation
04:A62A   8   8   LDA $37
04:A62C   8   8   BIT #$02          ; Test Left first, including a simultaneous Left and Right.
04:A62E   8   8   BEQ $04:A633      ; If absent, test Right.
04:A630   8   8   STZ $69           ; Clear +$69, preserving the nonzero result from BIT for the caller.
04:A632   8   8   RTS
```

### 04:A633

Resolve right or no direction.

```asm
; Source    M   X   Instruction       Interpretation
04:A633   8   8   BIT #$01
04:A635   8   8   BEQ $04:A63B      ; With neither direction, return Z set and leave +$69 unchanged.
04:A637   8   8   LDA #$40
04:A639   8   8   STA $69           ; Right writes $40 and returns Z clear.
04:A63B   8   8   RTS
```

### 04:A6EA

Return to idle without clearing the stored speed or resume counter.

```asm
; Source    M   X   Instruction       Interpretation
04:A6EA   8   8   SEP #$30          ; Reassert 8-bit A and indexes.
04:A6EC   8   8   STZ $55           ; Clear +$55 and +$2F.
04:A6EE   8   8   STZ $2F
04:A6F0   8   8   STZ $02           ; Set action $00.
04:A6F2   8   8   STZ $03           ; Select idle setup on the next pass.
04:A6F4   8   8   RTS
```

### 04:A75B

Select falling after a lost floor.

```asm
; Source    M   X   Instruction       Interpretation
04:A75B   8   8   SEP #$30
04:A75D   8   8   LDA #$08          ; Use action $08.
04:A75F   8   8   JSR $B900         ; Reset the substate via the common setter.
04:A762   8   8   LDA #$08
04:A764   8   8   STA $2F           ; Write $08 to +$2F before returning.
04:A766   8   8   RTS
```

### 04:B905

Seed the separate horizontal reference word.

```asm
; Source    M   X   Instruction       Interpretation
04:B905   8   8   REP #$20          ; Temporarily widen A.
04:B907  16   8   LDA #$0178
04:B90A  16   8   STA $5C           ; Write $0178 to +$5C, including during idle.
04:B90C  16   8   SEP #$20          ; Restore 8-bit A.
04:B90E   8   8   RTS
```

### 04:AF67

Fetch the action motion record using an unscaled even action byte.

```asm
; Source    M   X   Instruction       Interpretation
04:AF67   8   8   LDA $02
04:AF69   8   8   STA $0000         ; Save the raw action byte in absolute scratch $0000.
04:AF6C   8   8   ASL A
04:AF6D   8   8   CLC
04:AF6E   8   8   ADC $0000         ; Compute three times the action byte, giving six bytes between adjacent even actions.
04:AF71   8   8   TAX
04:AF72   8   8   REP #$20          ; Widen A for both speed words.
04:AF74  16   8   LDA $B272,X       ; Read horizontal magnitude from DBR:$B272+X. For DBR $06, offsets $00, $06 and $0C yield $0000, $0100 and $0178.
04:AF77  16   8   BIT $68           ; A 16-bit BIT makes V reflect bit 6 of +$69.
04:AF79  16   8   BVS $04:AF7F      ; Keep the magnitude for right, otherwise form the two's complement.
04:AF7B  16   8   EOR #$FFFF
04:AF7E  16   8   INC A
04:AF7F  16   8   STA $1A           ; Store signed horizontal speed.
04:AF81  16   8   LDA $B274,X       ; Fetch the vertical speed word.
04:AF84  16   8   STA $1C           ; All three ground records store zero vertical speed.
04:AF86  16   8   SEP #$20          ; Return to 8-bit A.
04:AF88   8   8   LDA $B276,X       ; Fetch only the record byte at offset four.
04:AF8B   8   8   STA $1E           ; Write zero gravity for these three records.
04:AF8D   8   8   RTS
```

### 04:AF8E

Refresh walk speed using the source movement class.

```asm
; Source    M   X   Instruction       Interpretation
04:AF8E   8   8   JSL $04CAFB       ; Determine the class before replacing stored velocity.
04:AF92   8   8   ASL A             ; Double the bounded class index for a word lookup.
04:AF93   8   8   TAX
04:AF94   8   8   REP #$20          ; Use 16-bit magnitudes.
04:AF96  16   8   LDA $B326,X       ; DBR $06 gives words $01C8, $0178, $0198, $0178, $0178, $0178 for classes 0 through 5.
04:AF99  16   8   BIT $68           ; Read the newly selected sign from +$69 bit 6.
04:AF9B  16   8   BVS $04:AFA1      ; V set keeps the positive magnitude. V clear negates the word.
04:AF9D  16   8   EOR #$FFFF
04:AFA0  16   8   INC A
04:AFA1  16   8   STA $1A           ; Write the signed speed used by the following mover.
04:AFA3  16   8   SEP #$20          ; Restore 8-bit A.
04:AFA5   8   8   RTS
```

### 04:B862

Call the horizontal-only position adder.

```asm
; Source    M   X   Instruction       Interpretation
04:B862   8   8   JSL $02D7F3       ; Long call into bank $02 without changing the player direct page.
04:B866   8   8   RTS
```

### 02:D7F3

Add Q8 speed to the low position word and propagate positive carry.

```asm
; Source    M   X   Instruction       Interpretation
02:D7F3   8   8   PHP               ; Preserve caller flags for both exits.
02:D7F4   8   8   REP #$21          ; Clear carry and widen A.
02:D7F6  16   8   LDA $04
02:D7F8  16   8   ADC $1A           ; Add speed to the fractional and low integer bytes.
02:D7FA  16   8   STA $04           ; Write the wrapped low word.
02:D7FC  16   8   SEP #$20
02:D7FE   8   8   BIT $1B           ; Check the velocity sign while retaining carry.
02:D800   8   8   BMI $02:D80A      ; Negative speeds use the $FF sign extension.
02:D802   8   8   LDA $06
02:D804   8   8   ADC #$00          ; For nonnegative speeds add only the low-word carry.
02:D806   8   8   STA $06           ; Commit the high byte.
02:D808   8   8   PLP               ; Restore caller status before RTL.
```

### 02:D809

Positive-speed exit after restoring the saved 8-bit flags.

```asm
; Source    M   X   Instruction       Interpretation
02:D809   8   8   RTL               ; Return to $04:B866.
```

### 02:D80A

Propagate negative speed into the high position byte.

```asm
; Source    M   X   Instruction       Interpretation
02:D80A   8   8   LDA $06
02:D80C   8   8   ADC #$FF          ; Add $FF plus carry to implement the signed borrow.
02:D80E   8   8   STA $06           ; Commit the wrapped high byte.
02:D810   8   8   PLP               ; Restore caller flags.
```

### 02:D811

Negative-speed exit after restoring the saved 8-bit flags.

```asm
; Source    M   X   Instruction       Interpretation
02:D811   8   8   RTL               ; Return to $04:B866.
```

### 04:CAD9

Reduce the surface byte to a base class.

```asm
; Source    M   X   Instruction       Interpretation
04:CAD9   8   8   LDA #$00
04:CADB   8   8   LDX $2E           ; Read the player byte +$2E as an 8-bit index register.
04:CADD   8   8   BNE $04:CAE2      ; Nonzero values enter the comparison chain.
04:CADF   8   8   LDA #$04          ; A zero input returns base class four.
04:CAE1   8   8   RTL
```

### 04:CAE2

Base class zero.

```asm
; Source    M   X   Instruction       Interpretation
04:CAE2   8   8   CPX #$03
04:CAE4   8   8   BPL $04:CAE7      ; Branch by the sign of the 8-bit subtraction from X, not by unsigned carry. For ordinary small values, 1 and 2 return zero.
04:CAE6   8   8   RTL
```

### 04:CAE7

Base class one.

```asm
; Source    M   X   Instruction       Interpretation
04:CAE7   8   8   INC A             ; Advance the class accumulator.
04:CAE8   8   8   CPX #$05
04:CAEA   8   8   BPL $04:CAED      ; Values 3 and 4 return one.
04:CAEC   8   8   RTL
```

### 04:CAED

Base class two.

```asm
; Source    M   X   Instruction       Interpretation
04:CAED   8   8   INC A             ; Advance the class accumulator.
04:CAEE   8   8   CPX #$09
04:CAF0   8   8   BPL $04:CAF3      ; Values 5 through 8 return two.
04:CAF2   8   8   RTL
```

### 04:CAF3

Base class three.

```asm
; Source    M   X   Instruction       Interpretation
04:CAF3   8   8   INC A             ; Advance the class accumulator.
04:CAF4   8   8   CPX #$0D
04:CAF6   8   8   BPL $04:CAF9      ; Values 9 through 12 return three.
04:CAF8   8   8   RTL
```

### 04:CAF9

Base class four after the last threshold.

```asm
; Source    M   X   Instruction       Interpretation
04:CAF9   8   8   INC A             ; The last successful BPL advances to four.
04:CAFA   8   8   RTL
```

### 04:CAFB

Orient the class from the stored velocity when nonzero.

```asm
; Source    M   X   Instruction       Interpretation
04:CAFB   8   8   LDA $1B
04:CAFD   8   8   ORA $1A           ; OR both velocity bytes to test the full word.
04:CAFF   8   8   BEQ $04:CB19      ; When stationary use the previous pose flags instead.
04:CB01   8   8   JSL $04CAD9       ; Get the base class from +$2E.
04:CB05   8   8   CMP #$04
04:CB07   8   8   BNE $04:CB10      ; Classes below four take the direction remap.
04:CB09   8   8   BIT $1B
04:CB0B   8   8   BPL $04:CB0F      ; For base four, nonnegative velocity keeps four.
04:CB0D   8   8   LDA #$05          ; Negative velocity changes it to five.
04:CB0F   8   8   RTL
```

### 04:CB10

Moving remap for classes below four.

```asm
; Source    M   X   Instruction       Interpretation
04:CB10   8   8   BIT $1B
04:CB12   8   8   BMI $04:CB18      ; A negative velocity preserves the base class.
04:CB14   8   8   TAX
04:CB15   8   8   LDA $B46C,X       ; Positive velocity reads $06:B46C+X under DBR $06, mapping 0,1,2,3 to 1,0,3,2.
04:CB18   8   8   RTL
```

### 04:CB19

Stationary orientation uses +$11 bit 6.

```asm
; Source    M   X   Instruction       Interpretation
04:CB19   8   8   JSL $04CAD9       ; Get the base class with zero stored velocity.
04:CB1D   8   8   CMP #$04
04:CB1F   8   8   BNE $04:CB28      ; Classes below four use the second remap.
04:CB21   8   8   BIT $11
04:CB23   8   8   BVS $04:CB27      ; Bit 6 set keeps four.
04:CB25   8   8   LDA #$05          ; Bit 6 clear selects five.
04:CB27   8   8   RTL
```

### 04:CB28

Stationary remap for classes below four.

```asm
; Source    M   X   Instruction       Interpretation
04:CB28   8   8   BIT $11
04:CB2A   8   8   BVC $04:CB30      ; Bit 6 clear preserves the base class.
04:CB2C   8   8   TAX
04:CB2D   8   8   LDA $B46C,X       ; Bit 6 set uses the same paired swap as positive movement.
04:CB30   8   8   RTL
```

### 04:C9E3

Gate walk entry on two leading-side samples.

```asm
; Source    M   X   Instruction       Interpretation
04:C9E3   8   8   REP #$11          ; Clear carry and widen X only. The accumulator remains 8-bit.
04:C9E5   8  16   LDX $20           ; Read the 16-bit descriptor offset.
04:C9E7   8  16   LDA $0007,X
04:C9EA   8  16   INC A             ; Increase the horizontal extent by one.
04:C9EB   8  16   BIT $11
04:C9ED   8  16   BVS $04:C9F2      ; Use bit 6 of +$11 for this probe, separately from the direction just written to +$69.
04:C9EF   8  16   EOR #$FF
04:C9F1   8  16   INC A
04:C9F2   8  16   ADC $0005,X       ; Add the descriptor horizontal origin to the signed extent.
04:C9F5   8  16   STA $29           ; Save the horizontal sample offset.
04:C9F7   8  16   LDA $0006,X
04:C9FA   8  16   CLC
04:C9FB   8  16   ADC $0008,X
04:C9FE   8  16   SEC
04:C9FF   8  16   SBC $0009,X
04:CA02   8  16   STA $2A           ; Use descriptor byte 6 plus byte 8 minus byte 9 for the first vertical offset.
04:CA04   8  16   JSR $BE53         ; Read the first sample via the map service.
04:CA07   8  16   AND #$3F
04:CA09   8  16   CMP #$3F
04:CA0B   8  16   BEQ $04:CA2C      ; First result $3F after masking is an explicit carry-clear exception.
04:CA0D   8  16   CMP #$33
04:CA0F   8  16   BCS $04:CA29      ; First values $33 through $3E return carry set without the second sample.
04:CA11   8  16   LDX $20
04:CA13   8  16   LDA $0006,X
04:CA16   8  16   SEC
04:CA17   8  16   SBC $0008,X
04:CA1A   8  16   CLC
04:CA1B   8  16   ADC $0009,X
04:CA1E   8  16   STA $2A           ; Use byte 6 minus byte 8 plus byte 9 for the second offset.
04:CA20   8  16   JSR $BE53         ; Sample again at the same horizontal offset.
04:CA23   8  16   AND #$3F
04:CA25   8  16   CMP #$33          ; Second masked values $33 through $3F return carry set.
04:CA27   8  16   BCS $04:CA29      ; The branch targets the next instruction, preserving comparison carry on both paths.
04:CA29   8  16   SEP #$10          ; Restore 8-bit indexes without changing carry.
04:CA2B   8   8   RTL
```

### 04:CA2C

Exempt a first masked sample of $3F.

```asm
; Source    M   X   Instruction       Interpretation
04:CA2C   8  16   SEP #$10          ; Restore 8-bit indexes.
04:CA2E   8   8   CLC               ; Explicitly admit entry without reading the second sample.
04:CA2F   8   8   RTL
```

## Sources

- `docs/parity/x3-player-wait.md`
- `docs/parity/x3-player-wait-source.json`
- `tools/parity/extract_armor_source.py`
- `XSharp/Engine/Entities/Player.cs`
- `tools/parity/test_x3_motion_rows.py`

## Open questions

- Static source analysis only. No emulator timing, captured room, runtime collision resolution or engine parity test was performed. The uninterrupted walk counts assume no early diversion, action replacement, jump, lost support or vertical transition.
- Data reads assume DBR $06, matching the setup at $00:8036 through $00:803B and the existing X3 motion receipt. The review does not prove every caller preserves DBR. Program-bank indexed jump tables use bank $04 independently.
- The class thresholds and remaps are decoded. The full producer and legal range of +$2E, geometric slope names and external adjustments to motion are outside this pass. The first and second map-sample comparisons are distinct. The map reader itself and the descriptor producer were not traced end to end.
- The wider action table, exceptional request $EC, jump, weapon, pose and vertical-transition services are not expanded. Contact and jump gates can return before movement.
- The eight actions in the motion check were selected from prior intro and Sigma visits. Timings of their transitions are separate. At $04:CAD9 the CPX and BPL chain maps surface zero or $0D through $82 to base 4. Values 1, 2 and $83 through $FF give 0, then 3 to 4 give 1, 5 to 8 give 2, and 9 to 12 give 3. Tests cover every byte with two motion signs, both stationary poses and two independent new headings. This is a classifier test. It does not imply that every surface value occurs in a stage.
