# X1 — Player phase dispatch, retained floor contact and landing priority

The X1 ROM with SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1 selects direct page $0BA8, combines two contact bytes before phase dispatch, and uses byte offsets at +$01, +$02 and +$03 for bank $81 word tables. Here the action table starts at $81:82A1. The Intro notes describe another revision and supply behavioral context only. The wrapper forces 8-bit A and index registers at $81:8130. Byte immediates and the request helpers support that convention at controller boundaries, with local word writes bracketed by REP and SEP. A missing floor bit requests fall and returns on the traced grounded paths. A set floor bit in fall can chain through landing into walk in one call. A blocked walking direction wins over lost support at the side test. A neutral stop with support instead arms a ten-count resume window. XSharp comparisons should distinguish the requested action from the controller that actually initialized and ran during that update.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player direct page $0BA8 | +$01 | 1 | Player phase. Byte offsets $00 and $02 address the two phase words at $81:819A. Initialization installs $02. | `81:8160`, `81:81C5` |
| Player direct page $0BA8 | +$02 | 1 | Action byte offset into $81:82A1. The reviewed locomotion entries are $00 idle, $02 pre-walk, $04 walk, $06 jump, $08 fall and $0A landing. | `81:829C`, `81:835B`, `81:83F5`, `81:95D2`, `81:95DD`, `81:965C`, `81:9675` |
| Player direct page $0BA8 | +$03 | 1 | Substate byte offset into the table for the current action. $00 enters, $02 continues on the reviewed two-word tables. | `81:82E9`, `81:8398`, `81:8403`, `81:851D`, `81:85F6`, `81:8601`, `81:95D4`, `81:95DF`, `81:965E`, `81:9677`, `81:9A84` |
| Player direct page $0BA8 | +$2B | 1 | First source of the contact mask. The snapshot ORs this byte with +$2C before either dispatch. | `81:813C` |
| Player direct page $0BA8 | +$2C | 1 | Second contact source. The player wrapper clears this byte after the indirect phase call returns. | `81:813E`, `81:8165` |
| Player direct page $0BA8 | +$5E | 1 | Snapshot of +$2B OR +$2C. Bits 0 and 1 are tested against held directions. Bit 2 indicates support. Falling consumes the same bit with opposite branch sense to the grounded controllers. | `81:8140`, `81:831E`, `81:83D7`, `81:83DE`, `81:844A`, `81:8453`, `81:8561` |
| Player direct page $0BA8 | +$37 | 1 | Held input. Bits 0 and 1 select horizontal motion and intersect the side mask. The facing helper prefers bit 1 if both are set. | `81:815A`, `81:815E`, `81:83D3`, `81:8446`, `81:8640`, `81:9576` |
| Player direct page $0BA8 | +$3B | 1 | Input events used on landing. Bit 6 can request the optional helper and bit 7 selects the jump request before horizontal input. | `81:8623`, `81:8637` |
| Player direct page $0BA8 | +$4E | 1 | Action-local countdown in controller updates. Pre-walk starts at five and landing starts at four. Landing decrements this value during initialization by falling through to the continuation. | `81:83AA`, `81:83EF`, `81:860E`, `81:862E` |
| Player direct page $0BA8 | +$4F | 1 | Walk resume window on these paths. Releasing direction while supported writes ten. Blocked walking and landing expiration clear it. Eligible idle passes decrement before deciding whether to bypass pre-walk. | `81:8348`, `81:834C`, `81:835F`, `81:844E`, `81:8463`, `81:8632` |
| Player direct page $0BA8 | +$5C | 2 | Word initialized to $0178 on the walk and landing entry paths. Physical units are not derived here. | `81:8415`, `81:8608` |
| Player direct page $0BA8 | +$2F | 1 | Action-related byte set to $08 by the fall request and cleared by idle and landing requests. Its other uses are outside this trace. | `81:95D0`, `81:9662`, `81:9679` |
| Player direct page $0BA8 | +$69 | 1 | Facing value requested by the horizontal direction helper. Bit 1 of +$37 selects $00, bit 0 alone selects $40. | `81:957C`, `81:9585` |
| Player direct page $0BA8 | +$73 | 1 | Variant modifier. The quarter-threshold helper sets $1D or clears a previously active value, sometimes also resetting the substate. | `81:9A71`, `81:9A74`, `81:9A86` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `81:819A` | `9E 81` | `81` | `81:819E` | `81:8162` | Player phase $00 selects initialization. |
| `81:819C` | `58 82` | `81` | `81:8258` | `81:8162` | Player phase $02 selects the active controller. |
| `81:829A` | `66 9A` | `81` | `81:9A66` | `81:8299` | Update the idle variant before action selection. |
| `81:82A1` | `E9 82` | `81` | `81:82E9` | `81:829E` | Action $00 selects idle. |
| `81:82A3` | `98 83` | `81` | `81:8398` | `81:829E` | Action $02 selects pre-walk. |
| `81:82A5` | `03 84` | `81` | `81:8403` | `81:829E` | Action $04 selects walk. |
| `81:82A7` | `81 84` | `81` | `81:8481` | `81:829E` | Action $06 selects jump. |
| `81:82A9` | `1D 85` | `81` | `81:851D` | `81:829E` | Action $08 selects fall. |
| `81:82AB` | `F6 85` | `81` | `81:85F6` | `81:829E` | Action $0A selects landing. |
| `81:82C3` | `F0 89` | `81` | `81:89F0` | `81:829E` | Action $22 selects the default initialization choice. |
| `81:82E5` | `51 90` | `81` | `81:9051` | `81:829E` | Action $44 selects the alternate initialization choice. |
| `81:82EE` | `F2 82` | `81` | `81:82F2` | `81:82EB` | Idle entry ($00). |
| `81:82F0` | `1B 83` | `81` | `81:831B` | `81:82EB` | Idle continuation ($02). |
| `81:8325` | `58 96` | `81` | `81:9658` | `81:8324` | Idle support loss. |
| `81:839D` | `A1 83` | `81` | `81:83A1` | `81:839A` | Pre-walk entry ($00). |
| `81:839F` | `B5 83` | `81` | `81:83B5` | `81:839A` | Pre-walk continuation ($02). |
| `81:83E5` | `58 96` | `81` | `81:9658` | `81:83E4` | Pre-walk support loss. |
| `81:8408` | `0C 84` | `81` | `81:840C` | `81:8405` | Walk entry ($00). |
| `81:840A` | `25 84` | `81` | `81:8425` | `81:8405` | Walk continuation ($02). |
| `81:8451` | `CC 95` | `81` | `81:95CC` | `81:8450` | Blocked walking requests idle. |
| `81:845A` | `58 96` | `81` | `81:9658` | `81:8459` | Walking support loss. |
| `81:845D` | `76 95` | `81` | `81:9576` | `81:845C` | Sample the held direction before the release decision. |
| `81:8466` | `CC 95` | `81` | `81:95CC` | `81:8465` | Released walking requests idle. |
| `81:8522` | `26 85` | `81` | `81:8526` | `81:851F` | Fall entry ($00). |
| `81:8524` | `52 85` | `81` | `81:8552` | `81:851F` | Fall continuation ($02). |
| `81:8568` | `65 96` | `81` | `81:9665` | `81:8567` | Call landing request locally. |
| `81:856B` | `F6 85` | `81` | `81:85F6` | `81:856A` | Enter landing now. |
| `81:85FB` | `FF 85` | `81` | `81:85FF` | `81:85F8` | Landing entry ($00). |
| `81:85FD` | `1F 86` | `81` | `81:861F` | `81:85F8` | Landing continuation ($02). |
| `81:8635` | `CC 95` | `81` | `81:95CC` | `81:8634` | Expired landing requests idle. |
| `81:8647` | `D7 95` | `81` | `81:95D7` | `81:8646` | Call walking request locally. |
| `81:864A` | `03 84` | `81` | `81:8403` | `81:8649` | Enter walking now. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 81:8130

Select player RAM and snapshot the two contact bytes.

```asm
; Source    M   X   Instruction       Interpretation
81:8130   8   8   SEP #$30          ; Force 8-bit accumulator and index registers. The incoming widths do not affect SEP.
81:8132   8   8   PEA $0BA8         ; Push the literal $0BA8 for the direct-page register.
81:8135   8   8   PLD               ; D now addresses the player. For example +$5E is $0C06.
81:8136   8   8   JSL $849ACD       ; Call the helper at $84:9ACD before combining contacts.
81:813A   8   8   STA $65           ; Save its byte result separately from the contact mask.
81:813C   8   8   LDA $2B           ; Read the first contact source.
81:813E   8   8   ORA $2C           ; Combine the second source by bitwise OR. Either can set the floor bit.
81:8140   8   8   STA $5E           ; Latch the combined mask before any controller dispatch.
81:8142   8   8   LDA $1F0C
81:8145   8   8   ORA $30
81:8147   8   8   ORA $89
81:8149   8   8   STA $8A           ; The independent OR of $1F0C, +$30 and +$89 goes to +$8A.
```

### 81:814B

Finish input preparation, call one player phase and clear the transient contact source.

```asm
; Source    M   X   Instruction       Interpretation
81:814B   8   8   JSR $9AC2         ; Three bank-local helpers run after the snapshot and before the phase selection.
81:814E   8   8   JSR $9B23
81:8151   8   8   JSR $9FD7
81:8154   8   8   LDA $02           ; Check the current action before combining held inputs.
81:8156   8   8   CMP #$40
81:8158   8   8   BNE $81:815C      ; Only action $40 clears the previous contents of +$37 here.
81:815A   8   8   STZ $37           ; Clear held bits for that case.
81:815C   8   8   LDA $8C
81:815E   8   8   TSB $37           ; OR +$8C into +$37, including after the clear.
81:8160   8   8   LDX $01           ; Use the phase as an unscaled byte index.
81:8162   8   8   JSR ($819A,X)     ; Indirect JSR through two adjacent program-bank words. An action reached by tail jumps returns here.
81:8165   8   8   STZ $2C           ; Clear +$2C after the selected phase returns. This store does not touch +$2B or +$5E.
```

### 81:81C3

Initialization selects the active phase and the first action.

```asm
; Source    M   X   Instruction       Interpretation
81:81C3   8   8   LDA #$02
81:81C5   8   8   STA $01           ; Install phase $02 for a later dispatch.
81:81C7   8   8   LDA #$22
81:81C9   8   8   STA $02           ; Default to action $22.
81:81CB   8   8   LDA $1F7F
81:81CE   8   8   BEQ $81:81D4      ; Keep $22 if the absolute byte $1F7F is zero.
81:81D0   8   8   LDA #$44
81:81D2   8   8   STA $02           ; Otherwise select $44. Neither path is an immediate jump to the action.
```

### 81:8258

Active phase has a conditional exit before the action table.

```asm
; Source    M   X   Instruction       Interpretation
81:8258   8   8   LDA $1F23
81:825B   8   8   BEQ $81:826C      ; Zero bypasses the special path.
81:825D   8   8   BMI $81:826C      ; A negative byte also bypasses it.
81:825F   8   8   LDA $02
81:8261   8   8   CMP #$1A
81:8263   8   8   BEQ $81:826C      ; Action $1A bypasses it even for a positive byte.
81:8265   8   8   LDA $27
81:8267   8   8   BEQ $81:826C      ; Zero at +$27 bypasses it too.
81:8269   8   8   JMP $96DC         ; The remaining case tail-jumps outside ordinary action selection.
```

### 81:826C

Update counters and select the action in the active phase.

```asm
; Source    M   X   Instruction       Interpretation
81:826C   8   8   LDA $6B
81:826E   8   8   BEQ $81:8287      ; Skip the alternating flag when +$6B is zero.
81:8270   8   8   LDA $0B9C
81:8273   8   8   AND #$01
81:8275   8   8   STA $0E           ; Copy the low bit of $0B9C to +$0E.
81:8277   8   8   LDA $02
81:8279   8   8   CMP #$18
81:827B   8   8   BEQ $81:8287      ; Action $18 skips the decrement.
81:827D   8   8   DEC $6B           ; Otherwise count down the nonzero byte.
81:827F   8   8   BNE $81:8287      ; Only the zero transition forces +$0E to one and clears +$30.
81:8281   8   8   LDA #$01
81:8283   8   8   STA $0E
81:8285   8   8   STZ $30
81:8287   8   8   LDA $56
81:8289   8   8   BEQ $81:828D      ; Skip the second decrement when +$56 is zero.
81:828B   8   8   DEC $56
81:828D   8   8   JSR $A058         ; Run five bank-local calls before sampling +$02.
81:8290   8   8   JSR $97C8
81:8293   8   8   JSR $9712
81:8296   8   8   JSR $9789
81:8299   8   8   JSR $9A66         ; The last helper can change the idle variant before dispatch.
81:829C   8   8   LDX $02           ; Read the action as an even byte offset. There is no multiply or range check here.
81:829E   8   8   JMP ($82A1,X)     ; Use little-endian words in bank $81. The $48 bytes before idle fit 36 entries at offsets $00 through $46.
```

### 81:82E9

Idle substate dispatch.

```asm
; Source    M   X   Instruction       Interpretation
81:82E9   8   8   LDX $03           ; Read +$03 directly as a byte offset.
81:82EB   8   8   JMP ($82EE,X)     ; Jump through $81:82EE plus X. The two words select entry ($00) or continuation ($02).
```

### 81:831B

Idle tests the latched floor before handling direction.

```asm
; Source    M   X   Instruction       Interpretation
81:831B   8   8   JSR $9E45         ; Run the idle helper before testing support.
81:831E   8   8   LDA $5E           ; Read the player snapshot, not a new terrain sample.
81:8320   8   8   BIT #$04
81:8322   8   8   BNE $81:8327      ; Bit 2 set continues idle processing at $81:8327.
81:8324   8   8   JMP $9658         ; Bit 2 clear requests fall through the shared return path.
```

### 81:8348

Idle can request pre-walk or resume walking directly.

```asm
; Source    M   X   Instruction       Interpretation
81:8348   8   8   LDA $4F
81:834A   8   8   BEQ $81:834E      ; Zero has no countdown remaining.
81:834C   8   8   DEC $4F           ; Decrement before the test that chooses a walking resume.
81:834E   8   8   JSR $9576         ; Test horizontal input and update the desired facing.
81:8351   8   8   BEQ $81:8368      ; No direction continues the idle path.
81:8353   8   8   JSL $8499AF       ; Test obstruction before the action write.
81:8357   8   8   BCS $81:8368      ; Carry set leaves the current action in place here.
81:8359   8   8   LDA #$02
81:835B   8   8   STA $02           ; Request pre-walk first.
81:835D   8   8   STZ $03           ; Reset the substate for the chosen action.
81:835F   8   8   LDA $4F
81:8361   8   8   BEQ $81:8368      ; If the decremented window is zero, keep pre-walk and continue at $81:8368.
81:8363   8   8   LDA #$04
81:8365   8   8   STA $02           ; A still-live window replaces pre-walk with walk.
81:8367   8   8   RTS               ; Return without executing the walking initializer.
```

### 81:8398

Pre-walk substate dispatch.

```asm
; Source    M   X   Instruction       Interpretation
81:8398   8   8   LDX $03           ; Read +$03 directly as a byte offset.
81:839A   8   8   JMP ($839D,X)     ; Jump through $81:839D plus X. The two words select entry ($00) or continuation ($02).
```

### 81:83A1

Pre-walk entry sets up a five-count delay.

```asm
; Source    M   X   Instruction       Interpretation
81:83A1   8   8   LDA #$02
81:83A3   8   8   STA $03           ; Select continuation on the next dispatch.
81:83A5   8   8   JSR $992A         ; Run the action-dependent motion helper.
81:83A8   8   8   LDA #$05
81:83AA   8   8   STA $4E           ; Initialize +$4E to five.
81:83AC   8   8   LDA #$1C
81:83AE   8   8   CLC
81:83AF   8   8   ADC $6F
81:83B1   8   8   JSL $848F07       ; Select script $1C plus the modifier and fall through into the continuation.
```

### 81:83D3

Pre-walk checks directed side contact first.

```asm
; Source    M   X   Instruction       Interpretation
81:83D3   8   8   LDA $37
81:83D5   8   8   AND #$03          ; Keep only the low two directional bits.
81:83D7   8   8   BIT $5E           ; Test whether any held direction matches a latched contact bit.
81:83D9   8   8   BEQ $81:83DE      ; No overlap reaches the floor test.
81:83DB   8   8   JMP $95CC         ; An overlap requests idle, even if support is absent.
```

### 81:83DE

Pre-walk checks support after the side test.

```asm
; Source    M   X   Instruction       Interpretation
81:83DE   8   8   LDA $5E
81:83E0   8   8   BIT #$04
81:83E2   8   8   BNE $81:83E7      ; Bit 2 set reaches the direction helper.
81:83E4   8   8   JMP $9658         ; A clear bit requests fall before advancing the timer.
```

### 81:83E7

Pre-walk requires continued direction.

```asm
; Source    M   X   Instruction       Interpretation
81:83E7   8   8   JSR $9576         ; Set facing and return Z according to the horizontal input.
81:83EA   8   8   BNE $81:83EF      ; A held direction reaches the countdown.
81:83EC   8   8   JMP $95CC         ; Otherwise request idle.
```

### 81:83EF

Pre-walk completion requests walk without dispatching its entry.

```asm
; Source    M   X   Instruction       Interpretation
81:83EF   8   8   DEC $4E           ; Decrement the delay only after the three preceding tests pass.
81:83F1   8   8   BNE $81:83FA      ; Nonzero continues the pre-walk work at $81:83FA.
81:83F3   8   8   LDA #$04
81:83F5   8   8   STA $02           ; Write action $04 on expiration.
81:83F7   8   8   STZ $03           ; Request the initial walking substate.
81:83F9   8   8   RTS               ; The action changes before the walking initializer runs.
```

### 81:8403

Walk substate dispatch.

```asm
; Source    M   X   Instruction       Interpretation
81:8403   8   8   LDX $03           ; Read +$03 directly as a byte offset.
81:8405   8   8   JMP ($8408,X)     ; Jump through $81:8408 plus X. The two words select entry ($00) or continuation ($02).
```

### 81:840C

Walking entry is also reachable directly from landing.

```asm
; Source    M   X   Instruction       Interpretation
81:840C   8   8   LDA #$02
81:840E   8   8   STA $03           ; Select continuation.
81:8410   8   8   REP #$20          ; Use a word for the +$5C assignment.
81:8412  16   8   LDA #$0178
81:8415  16   8   STA $5C           ; Set the same $0178 word used by landing.
81:8417  16   8   SEP #$20          ; Restore an 8-bit accumulator.
81:8419   8   8   JSR $992A         ; Call the action-dependent motion helper.
81:841C   8   8   LDA #$09
81:841E   8   8   CLC
81:841F   8   8   ADC $6F
81:8421   8   8   JSL $848F07       ; Select script $09 plus the modifier and continue at $81:8425.
```

### 81:8446

Walking checks direction-matched side contact before support.

```asm
; Source    M   X   Instruction       Interpretation
81:8446   8   8   LDA $37
81:8448   8   8   AND #$03          ; Mask held input to bits 0 and 1.
81:844A   8   8   BIT $5E           ; Intersect with the contact snapshot.
81:844C   8   8   BEQ $81:8453      ; No matching side contact proceeds to the floor test.
81:844E   8   8   STZ $4F           ; A blocked direction clears the resume window.
81:8450   8   8   JMP $95CC         ; Request idle immediately, skipping the floor test.
```

### 81:8453

Walking loses support before a neutral-input stop can arm the resume window.

```asm
; Source    M   X   Instruction       Interpretation
81:8453   8   8   LDA $5E
81:8455   8   8   BIT #$04
81:8457   8   8   BNE $81:845C      ; Bit 2 set reaches the direction test.
81:8459   8   8   JMP $9658         ; Missing support requests fall, leaving +$4F alone here.
```

### 81:845C

Walking release opens a different idle transition from a blocked stop.

```asm
; Source    M   X   Instruction       Interpretation
81:845C   8   8   JSR $9576         ; Check held direction.
81:845F   8   8   BNE $81:8468      ; A held direction reaches $81:8468.
81:8461   8   8   LDA #$0A
81:8463   8   8   STA $4F           ; Release initializes +$4F to ten. Eligible idle passes decrement before testing it.
81:8465   8   8   JMP $95CC         ; Request idle without calling its initializer.
```

### 81:851D

Fall substate dispatch.

```asm
; Source    M   X   Instruction       Interpretation
81:851D   8   8   LDX $03           ; Read +$03 directly as a byte offset.
81:851F   8   8   JMP ($8522,X)     ; Jump through $81:8522 plus X. The two words select entry ($00) or continuation ($02).
```

### 81:8561

Fall can enter landing on the same controller pass.

```asm
; Source    M   X   Instruction       Interpretation
81:8561   8   8   LDA $5E           ; Use the same combined contact byte as the ground controllers.
81:8563   8   8   BIT #$04
81:8565   8   8   BEQ $81:856D      ; A clear floor bit continues airborne handling outside this block.
81:8567   8   8   JSR $9665         ; With support, request $0A/$00 and return locally.
81:856A   8   8   JMP $85F6         ; Jump straight to the landing dispatch. Its initialization does not wait for another phase call.
```

### 81:85F6

Landing substate dispatch.

```asm
; Source    M   X   Instruction       Interpretation
81:85F6   8   8   LDX $03           ; Read +$03 directly as a byte offset.
81:85F8   8   8   JMP ($85FB,X)     ; Jump through $81:85FB plus X. The two words select entry ($00) or continuation ($02).
```

### 81:85FF

Landing entry sets a four-count timer and falls straight into its first tick.

```asm
; Source    M   X   Instruction       Interpretation
81:85FF   8   8   LDA #$02
81:8601   8   8   STA $03           ; Set +$03 to $02 for later calls.
81:8603   8   8   REP #$20          ; Widen A for one word assignment.
81:8605  16   8   LDA #$0178
81:8608  16   8   STA $5C           ; Write $0178 to +$5C.
81:860A  16   8   SEP #$20          ; Restore byte operations.
81:860C   8   8   LDA #$04
81:860E   8   8   STA $4E           ; Initialize +$4E to four.
81:8610   8   8   LDA #$07
81:8612   8   8   JSL $8088CD       ; Call the bank $80 helper with A equal to seven.
81:8616   8   8   LDA #$07
81:8618   8   8   CLC
81:8619   8   8   ADC $6F
81:861B   8   8   JSL $848F07       ; Select script $07 plus the modifier. Execution continues into $81:861F.
```

### 81:861F

Landing expiration takes priority over the jump and walk tests below.

```asm
; Source    M   X   Instruction       Interpretation
81:861F   8   8   LDA $59
81:8621   8   8   BNE $81:8629      ; A nonzero +$59 enters the optional call directly.
81:8623   8   8   LDA $3B
81:8625   8   8   BIT #$40
81:8627   8   8   BEQ $81:862E      ; Otherwise skip it if bit 6 of +$3B is clear.
81:8629   8   8   LDA #$07
81:862B   8   8   JSR $93A8         ; Call the shared action helper with selector $07.
81:862E   8   8   DEC $4E           ; Decrement on the entry pass too. Four becomes three before input selection.
81:8630   8   8   BNE $81:8637      ; Only a nonzero remainder reaches the next input tests.
81:8632   8   8   STZ $4F           ; On expiration clear the walk resume window.
81:8634   8   8   JMP $95CC         ; Return through the idle request helper.
```

### 81:8637

Landing checks the jump input first while its timer remains live.

```asm
; Source    M   X   Instruction       Interpretation
81:8637   8   8   LDA $3B
81:8639   8   8   BIT #$80
81:863B   8   8   BEQ $81:8640      ; Bit 7 clear proceeds to horizontal input.
81:863D   8   8   JMP $95E2         ; Bit 7 set takes the jump request path instead.
```

### 81:8640

Landing with horizontal input enters walk during this pass.

```asm
; Source    M   X   Instruction       Interpretation
81:8640   8   8   LDA $37
81:8642   8   8   BIT #$03
81:8644   8   8   BEQ $81:864C      ; Neither direction held reaches the landing presentation path.
81:8646   8   8   JSR $95D7         ; Request walk with substate zero directly, skipping pre-walk.
81:8649   8   8   JMP $8403         ; Tail-jump to the walking dispatcher immediately.
```

### 81:864C

Landing with no selected input continues its pose.

```asm
; Source    M   X   Instruction       Interpretation
81:864C   8   8   LDA #$29
81:864E   8   8   JMP $9536         ; Pass $29 to the shared pose update.
```

### 81:9576

Direction helper gives bit 1 priority.

```asm
; Source    M   X   Instruction       Interpretation
81:9576   8   8   LDA $37
81:9578   8   8   BIT #$02
81:957A   8   8   BEQ $81:957F      ; If bit 1 is clear, inspect bit 0 instead.
81:957C   8   8   STZ $69           ; Set desired facing to zero. STZ leaves the nonzero BIT result in Z.
81:957E   8   8   RTS
```

### 81:957F

Direction helper returns Z set when both bits were clear.

```asm
; Source    M   X   Instruction       Interpretation
81:957F   8   8   BIT #$01
81:9581   8   8   BEQ $81:9587      ; No direction returns Z set without writing the facing byte.
81:9583   8   8   LDA #$40
81:9585   8   8   STA $69           ; Bit 0 alone selects $40 and returns Z clear.
81:9587   8   8   RTS
```

### 81:95CC

Common idle request.

```asm
; Source    M   X   Instruction       Interpretation
81:95CC   8   8   SEP #$30          ; Set both register widths to eight bits.
81:95CE   8   8   STZ $55           ; Clear +$55 and +$2F before writing the idle pair.
81:95D0   8   8   STZ $2F
81:95D2   8   8   STZ $02           ; Action zero requests idle.
81:95D4   8   8   STZ $03           ; Substate zero selects entry. This helper does not write +$4F.
81:95D6   8   8   RTS
```

### 81:95D7

Direct walking request used by landing.

```asm
; Source    M   X   Instruction       Interpretation
81:95D7   8   8   SEP #$30          ; Set both register widths to eight bits.
81:95D9   8   8   STZ $55           ; Clear +$55.
81:95DB   8   8   LDA #$04
81:95DD   8   8   STA $02           ; Select action $04.
81:95DF   8   8   STZ $03           ; Set initial substate before returning to the explicit jump.
81:95E1   8   8   RTS
```

### 81:9658

Common loss-of-support request.

```asm
; Source    M   X   Instruction       Interpretation
81:9658   8   8   SEP #$30          ; Force byte operations.
81:965A   8   8   LDA #$08
81:965C   8   8   STA $02           ; Set action $08.
81:965E   8   8   STZ $03           ; Reset substate to zero.
81:9660   8   8   LDA #$08
81:9662   8   8   STA $2F           ; Write $08 to +$2F.
81:9664   8   8   RTS               ; Return to the caller of the player phase on the three ground tail-jump paths. No fall initializer runs here.
```

### 81:9665

Landing request called from the fall controller.

```asm
; Source    M   X   Instruction       Interpretation
81:9665   8   8   SEP #$30          ; Force byte operations.
81:9667   8   8   LDA $1F9E
81:966A   8   8   BPL $81:966F      ; Skip the absolute clear when bit 7 is clear.
81:966C   8   8   STZ $1F81         ; Conditionally clear $1F81. Its broader purpose is outside this review.
81:966F   8   8   STZ $55           ; Clear +$55 and +$6C.
81:9671   8   8   STZ $6C
81:9673   8   8   LDA #$0A
81:9675   8   8   STA $02           ; Select action $0A.
81:9677   8   8   STZ $03           ; Reset the substate.
81:9679   8   8   STZ $2F           ; Clear +$2F before returning to the fall controller.
81:967B   8   8   RTS
```

### 81:9A66

The final pre-dispatch helper computes an idle modifier threshold.

```asm
; Source    M   X   Instruction       Interpretation
81:9A66   8   8   LDA $1F9A
81:9A69   8   8   LSR A
81:9A6A   8   8   LSR A             ; Compare the unsigned quarter of the byte at $1F9A with +$27.
81:9A6B   8   8   CMP $27
81:9A6D   8   8   BCC $81:9A74      ; If +$27 exceeds the quarter value, take the modifier removal path.
81:9A6F   8   8   LDA #$1D
81:9A71   8   8   STA $73           ; Otherwise write $1D to +$73 and return.
81:9A73   8   8   RTS
```

### 81:9A74

Removing a nonzero modifier can restart a substate before action dispatch.

```asm
; Source    M   X   Instruction       Interpretation
81:9A74   8   8   LDA $73
81:9A76   8   8   BEQ $81:9A88      ; A zero modifier has nothing to remove.
81:9A78   8   8   LDA $02
81:9A7A   8   8   BEQ $81:9A84      ; Idle goes directly to the substate reset.
81:9A7C   8   8   CMP #$18
81:9A7E   8   8   BNE $81:9A86      ; Actions other than $00 or $18 keep their substates.
81:9A80   8   8   LDA $6A
81:9A82   8   8   BNE $81:9A86      ; Action $18 resets its substate only if +$6A is zero.
81:9A84   8   8   STZ $03           ; Force the entry substate before the caller samples the action.
81:9A86   8   8   STZ $73           ; Clear the modifier on all removal paths.
81:9A88   8   8   RTS
```

## Sources

- `docs/parity/x1-collision-regression/source.json`
- `docs/parity/x1-intro/player-request.md`
- `docs/parity/x1-intro/player-air.md`
- `docs/parity/x1-intro/README.md`

## Open questions

- Static analysis only. No emulator, controller replay or XSharp execution was performed. The complete set of producers of +$2B and +$2C and their timing relative to collision sampling require a separate trace.
- Only selected action words are classified. $00 through $46 is the physical extent up to idle code, not a claim that every even value is reachable. The call sites assume the normal byte-width return convention for helpers outside these blocks.
- Side and floor priority applies after earlier branches have reached the indicated tests. Shot handling, jumping, animation internals, special phases and absolute-byte side effects outside the documented path were not exhaustively followed.
