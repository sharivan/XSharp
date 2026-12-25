# X2 — Sabottein growth, collision and delayed population release

Static X2 USA headerless SHA-1 637079014421563283CDED6AEAA0604597B2E33C. None of 13 packaged X2 streams directly places type 3 ID $28. Stage 02 has seven Sky Farmer ID $21 records. A seed parameter of 1 produces $28 indirectly. The plant reads applied weather again at planting, then at state-dependent markers. Its larger residency rectangle allows invisible growth outside the narrower display rectangle. Leaving residency skips collision and drops, and only selects retirement mode 4. The shared population decrement occurs on a later mode-4 dispatch, including after a rejected planting. The ordinary enemy scan forces byte A and indexes. Allocation returns X16. Actor state and local pointer offsets use byte indexes. Absolute data references below follow the bank $06 setup at $00803B and the documented X2 data layout. Program-bank dispatch words are separate from these data references.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 Sabottein DP, $0D18 + $40 times slot | +$00 | 1 | Nonzero status admits ordinary updates. Positive 1 from the seed skips logic in the held scan. Retirement clears status and mode as a word. | `02:C0EE`, `00:D1C9`, `00:D1EB`, `00:DB5E` |
| Type 3 Sabottein DP, $0D18 + $40 times slot | +$01 | 1 | Even mode offset. Zero initializes, 2 updates, 4 decrements the shared count then clears the record. | `02:C665`, `00:DA24`, `02:C6B4`, `02:C70A` |
| Type 3 Sabottein DP, $0D18 + $40 times slot | +$02 | 1 | Growth group offset 0, 2 or 4. Combined with +$03 it determines which marker handles a script. | `02:C6B7`, `02:C6E1`, `02:C728`, `02:C78E`, `02:C79A`, `02:C828` |
| Type 3 Sabottein DP, $0D18 + $40 times slot | +$03 | 1 | Even substep within the group. Substep 4 can select either $17 or $18. A selector alone is insufficient to reconstruct the controller state. | `02:C6D4`, `02:C713`, `02:C74B`, `02:C779`, `02:C7A9`, `02:C7F7`, `02:C813` |
| Type 3 Sabottein DP, $0D18 + $40 times slot | +$05 | 2 | Integer X in pixels, inherited at seed impact. Used independently for residency, contact and display. | `02:C0FD`, `00:D816`, `00:D85C`, `08:D884` |
| Type 3 Sabottein DP, $0D18 + $40 times slot | +$08 | 2 | Integer Y in pixels, inherited before the planting probe. | `02:C102`, `00:D825`, `00:D86B`, `08:D889` |
| Type 3 Sabottein DP, $0D18 + $40 times slot | +$0A | 1 | Enemy ID $28, distinct from an effect ID in another pool. Doubled for dispatch and decremented then doubled for the family table. | `02:C0F6`, `00:D221`, `00:DA2A` |
| Type 3 Sabottein DP, $0D18 + $40 times slot | +$0E | 1 | Display status. The scan clears bit 7 before logic. A visible in-range submission writes $81 before checking capacity. | `00:D21F`, `00:D87B`, `00:D882` |
| Type 3 Sabottein DP, $0D18 + $40 times slot | +$0F | 1 | Bit 7 marks an animation transition. Each advancing phase reads the current bit, with no separate rising-edge check. | `02:C722`, `02:C767`, `02:C788`, `02:C7B8`, `02:C7DA`, `02:C806`, `02:C822` |
| Type 3 Sabottein DP, $0D18 + $40 times slot | +$11 | 1 | Attributes. Bit 6 governs reversal of the one-pixel tall X center. Positive combat feedback clears bits 1 through 3. | `00:DA42`, `02:C674`, `02:C6DF`, `02:C6F4`, `08:D896` |
| Type 3 Sabottein DP, $0D18 + $40 times slot | +$12 | 1 | Queue byte offset 4 resolves to the insertion service at $00D8DA. | `02:C68A`, `00:D886` |
| Type 3 Sabottein DP, $0D18 + $40 times slot | +$16 | 1 | Object family from the first byte of a two-byte record at $06A39B. | `00:DA2F`, `00:DA32` |
| Type 3 Sabottein DP, $0D18 + $40 times slot | +$20 | 2 | Body pointer in data bank $06. Short $CB18 has signed center (0,10) and radii (6,6). Tall $CB22 has nominal center (1,0) and radii (7,16). Zero suppresses overlap. | `02:C84F`, `02:C851`, `02:C856`, `02:C85A`, `02:C85F`, `02:C863`, `08:D866`, `08:D89E` |
| Type 3 Sabottein DP, $0D18 + $40 times slot | +$26 | 1 | Initial contact damage 2. | `02:C682` |
| Type 3 Sabottein DP, $0D18 + $40 times slot | +$27 | 1 | Initial health 21. | `02:C67E` |
| Type 3 Sabottein DP, $0D18 + $40 times slot | +$28 | 1 | Weapon response row, overridden from 3 to 2 by Sabottein. | `00:DA28`, `02:C686` |
| Type 3 Sabottein DP, $0D18 + $40 times slot | +$2E | 1 | Material checked against $3F after terrain resolution. | `02:C6A1` |
| Type 3 Sabottein DP, $0D18 + $40 times slot | +$33 | 1 | Initial attribute byte after two increments. ORed into the live attribute before state handling. | `02:C67A`, `02:C6DD` |
| Type 3 Sabottein DP, $0D18 + $40 times slot | +$34 | 1 | Local display latch, independent of body pointer and screen-relative residency. Dormancy clears it while an unarmed emergence can set it. | `02:C6B9`, `02:C6C7`, `02:C6F6`, `02:C753`, `02:C776`, `02:C7F4`, `02:C81B` |
| Seed type 3 ID $24 | +$0B | 1 | Carrier-sampled class selector. One requests Sabottein, zero requests Rightod. Planting weather is sampled separately. | `02:BD15`, `02:BD1F`, `02:C0F1` |
| WRAM | $1F53 | 1 | Applied weather. Zero permits tall growth, 1 limits growth, 2 prevents emergence and 3 additionally rejects initial planting. | `02:BD18`, `02:C6A7`, `02:C6C0`, `02:C756`, `02:C793`, `02:C80A`, `02:C82D` |
| WRAM | $1F5D | 1 | Shared byte counter for hatchlings. Equality with four suppresses the seed allocation. Reservation is undone on allocation failure or later on plant mode 4. | `02:C0DD`, `02:C0E5`, `02:C10E`, `02:C848` |
| WRAM | $1E5D | 2 | Integer scroll X. Relative residency is -64 through 319, display -32 through 287. | `00:D818`, `00:D85E` |
| WRAM | $1E60 | 2 | Integer scroll Y. Relative residency is -64 through 287, display -16 through 239. | `00:D827`, `00:D86D` |
| WRAM | $00EB | 1 | Number of word pointers already submitted to this queue, capped at 32 by the insertion check. | `00:D8DA`, `00:D8EB` |
| WRAM | $07C0 | 64 | Queue of 32 actor addresses. Store DP at base plus twice the current count. | `00:D8E6` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:FBDE` | `22 FD` | `00` | `00:FD22` | `00:D225` | Type 3 table at $00FB8E + 2 times ID $28, using the current program bank. |
| `00:FD23` | `65 C6 02` | encoded | `02:C665` | `00:FD22` | Long entry for Sabottein. |
| `02:C66A` | `70 C6` | `02` | `02:C670` | `02:C667` | Bank 02 table $C66A, byte offset 0 of 0, 2 or 4 selects initialize. |
| `02:C66C` | `D7 C6` | `02` | `02:C6D7` | `02:C667` | Bank 02 table $C66A, byte offset 2 of 0, 2 or 4 selects update. |
| `02:C66E` | `48 C8` | `02` | `02:C848` | `02:C667` | Bank 02 table $C66A, byte offset 4 of 0, 2 or 4 selects retire. |
| `02:C70D` | `13 C7` | `02` | `02:C713` | `02:C6E3` | Bank 02 table $C70D, byte offset 0 of 0, 2 or 4 selects ground group. |
| `02:C70F` | `79 C7` | `02` | `02:C779` | `02:C6E3` | Bank 02 table $C70D, byte offset 2 of 0, 2 or 4 selects short group. |
| `02:C711` | `F7 C7` | `02` | `02:C7F7` | `02:C6E3` | Bank 02 table $C70D, byte offset 4 of 0, 2 or 4 selects tall group. |
| `02:C718` | `1E C7` | `02` | `02:C71E` | `02:C715` | Bank 02 table $C718, byte offset 0 of 0, 2 or 4 selects emerge. |
| `02:C71A` | `56 C7` | `02` | `02:C756` | `02:C715` | Bank 02 table $C718, byte offset 2 of 0, 2 or 4 selects dormant. |
| `02:C71C` | `63 C7` | `02` | `02:C763` | `02:C715` | Bank 02 table $C718, byte offset 4 of 0, 2 or 4 selects direct burrow. |
| `02:C77E` | `84 C7` | `02` | `02:C784` | `02:C77B` | Bank 02 table $C77E, byte offset 0 of 0, 2 or 4 selects extend. |
| `02:C780` | `B4 C7` | `02` | `02:C7B4` | `02:C77B` | Bank 02 table $C77E, byte offset 2 of 0, 2 or 4 selects short idle. |
| `02:C782` | `D6 C7` | `02` | `02:C7D6` | `02:C77B` | Bank 02 table $C77E, byte offset 4 of 0, 2 or 4 selects interrupted retraction or post-tall burrow. |
| `02:C7FC` | `1D C8` | `02` | `02:C81D` | `02:C7F9` | Bank 02 table $C7FC, byte offset 0 of 0, 2 or 4 selects immediate return. |
| `02:C7FE` | `02 C8` | `02` | `02:C802` | `02:C7F9` | Bank 02 table $C7FC, byte offset 2 of 0, 2 or 4 selects tall idle. |
| `02:C800` | `1E C8` | `02` | `02:C81E` | `02:C7F9` | Bank 02 table $C7FC, byte offset 4 of 0, 2 or 4 selects completed tall retraction. |
| `02:C0E9` | `E5 DA 00` | encoded | `00:DAE5` | `02:C0E8` | Type 3 allocation following the population reservation. |
| `02:C671` | `22 DA 00` | encoded | `00:DA22` | `02:C670` | Shared actor initialization. |
| `02:C68F` | `54 C8` | `02` | `02:C854` | `02:C68E` | Initial short body. |
| `02:C6BC` | `4F C8` | `02` | `02:C84F` | `02:C6BB` | Clear the temporary body. |
| `02:C791` | `5D C8` | `02` | `02:C85D` | `02:C790` | Tentative tall body. |
| `02:C6D8` | `13 D8 00` | encoded | `00:D813` | `02:C6D7` | Pre-combat residency test. |
| `02:C696` | `5C CB 08` | encoded | `08:CB5C` | `02:C695` | Initial material lookup. |
| `02:C69E` | `5E CD 08` | encoded | `08:CD5E` | `02:C69D` | Initial terrain resolution. |
| `02:C6E7` | `52 D7 08` | encoded | `08:D752` | `02:C6E6` | Player contact after group handling. |
| `02:C6EB` | `9A D7 08` | encoded | `08:D79A` | `02:C6EA` | Attack processing after player contact. |
| `02:C705` | `F5 DF 08` | encoded | `08:DFF5` | `02:C704` | Drop request on negative combat result. |
| `02:C6FB` | `59 D8 00` | encoded | `00:D859` | `02:C6FA` | Long display tail call when the local latch is set. |
| `02:C84C` | `5C DB 00` | encoded | `00:DB5C` | `02:C84B` | Long retirement tail call after the population decrement. |
| `00:D893` | `DA D8` | `00` | `00:D8DA` | `00:D88C` | Bank 00 display table $D88F plus actor byte offset 4, third local word. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:8036

Bank setup supporting the actor data layout.

```asm
; Source    M   X   Instruction       Interpretation
00:8036   8   8   SEP #$30          ; Force byte A and indexes before loading a one-byte bank number.
00:8038   8   8   LDA #$06
00:803A   8   8   PHA
00:803B   8   8   PLB               ; PLB installs $06 from the stack. Actor absolute table loads use the current data bank.
```

### 00:D1C1

Normal type 3 scan.

```asm
; Source    M   X   Instruction       Interpretation
00:D1C1   8   8   REP #$20
00:D1C3  16   8   LDA #$0D18        ; First actor at $0D18.
00:D1C6  16   8   TCD               ; Use each actor address as direct page.
00:D1C7  16   8   SEP #$30          ; Restore byte A and indexes for every dispatch.
00:D1C9   8   8   LDA $00
00:D1CB   8   8   BEQ $00:D1D0      ; An empty status skips the actor.
00:D1CD   8   8   JSR $D211         ; Save old integer coordinates and dispatch the type 3 ID.
00:D1D0   8   8   LDA $1F27
00:D1D3   8   8   BNE $00:D1FE      ; Nonzero $1F27 switches to the restricted tail.
00:D1D5   8   8   REP #$21
00:D1D7  16   8   TDC
00:D1D8  16   8   ADC #$0040        ; Step $40 bytes, visiting fifteen slots below $10D8.
00:D1DB  16   8   CMP #$10D8
00:D1DE  16   8   BCC $00:D1C6      ; A newly allocated lower address must await another scan. A higher address can still be reached in this pass.
00:D1E0  16   8   SEP #$30
00:D1E2   8   8   RTS
```

### 00:D1E3

Held type 3 scan.

```asm
; Source    M   X   Instruction       Interpretation
00:D1E3   8   8   REP #$20
00:D1E5  16   8   LDA #$0D18
00:D1E8  16   8   TCD
00:D1E9  16   8   SEP #$30          ; Force byte widths for the held pass too.
00:D1EB   8   8   LDA $00
00:D1ED   8   8   BEQ $00:D1FE      ; Empty status skips both paths.
00:D1EF   8   8   BPL $00:D1F6      ; Positive status, including a newly allocated plant, skips logic while held.
00:D1F1   8   8   JSR $D21B         ; Only a negative status reaches the shortened dispatch.
00:D1F4   8   8   BRA $00:D1FE      ; Continue through the hold test.
```

### 00:D1F6

Held display and loop continuation.

```asm
; Source    M   X   Instruction       Interpretation
00:D1F6   8   8   LDA $0E
00:D1F8   8   8   BPL $00:D1FE      ; A clear display high bit skips submission.
00:D1FA   8   8   JSL $00D834       ; Run only the display service on this path.
00:D1FE   8   8   LDA $1F27
00:D201   8   8   BEQ $00:D1D0      ; A released hold rejoins the normal tail.
00:D203   8   8   REP #$21
00:D205  16   8   TDC
00:D206  16   8   ADC #$0040
00:D209  16   8   CMP #$10D8
00:D20C  16   8   BCC $00:D1E8      ; Step through the same actor range.
00:D20E  16   8   SEP #$30
00:D210   8   8   RTS
```

### 00:D211

Enemy ID table dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:D211   8   8   REP #$20
00:D213  16   8   LDA $05
00:D215  16   8   STA $22           ; Snapshot integer X for ordinary logic.
00:D217  16   8   LDA $08
00:D219  16   8   STA $24           ; Snapshot integer Y.
00:D21B  16   8   SEP #$20          ; Held logic rejoins here at byte A.
00:D21D   8   8   LDA #$80
00:D21F   8   8   TRB $0E           ; Clear just bit 7 of the display status before actor logic.
00:D221   8   8   LDA $0A
00:D223   8   8   ASL A             ; Double ID $28 to byte offset $50.
00:D224   8   8   TAX
00:D225   8   8   JMP ($FB8E,X)     ; Resolve local word $FBDE in bank 00, the low mirror of bank 80.
```

### 00:FD22

Type 3 ID $28 veneer.

```asm
; Source    M   X   Instruction       Interpretation
00:FD22   8   8   JSL $02C665       ; Call the bank 02 plant controller with its slot in DP.
00:FD26   8   8   RTS
```

### 02:BD10

Sky Farmer selects the future seed result.

```asm
; Source    M   X   Instruction       Interpretation
02:BD10   8  16   LDA #$24
02:BD12   8  16   STA $000A,X       ; Tag the allocated type 3 slot as WeatherSeed $24. X is the word address returned by $00DAE5.
02:BD15   8  16   STZ $000B,X       ; Initialize the selector to zero.
02:BD18   8  16   LDA $1F53
02:BD1B   8  16   CMP #$03
02:BD1D   8  16   BEQ $02:BD22      ; Weather 3 leaves zero, selecting Rightod later.
02:BD1F   8  16   INC $000B,X       ; Other admitted weather increments to 1, selecting Sabottein later.
02:BD22   8  16   JSR $BF4A         ; The local setup helper activates the seed. This does not yet allocate the plant.
```

### 02:C0DD

Seed impact reserves a shared population unit.

```asm
; Source    M   X   Instruction       Interpretation
02:C0DD   8   8   LDA $1F5D         ; The preceding effect helper restores both widths to bytes at $02C15E.
02:C0E0   8   8   CMP #$04
02:C0E2   8   8   BEQ $02:C111      ; Reject exactly 4. This is a byte equality check, without an unsigned greater-than test.
02:C0E4   8   8   INC A
02:C0E5   8   8   STA $1F5D         ; Reserve before checking the free actor pool.
02:C0E8   8   8   JSL $00DAE5       ; Call the first-free service. It returns A8 and X16.
```

### 02:C0EC

Initialize the type 3 hatchling.

```asm
; Source    M   X   Instruction       Interpretation
02:C0EC   8  16   BNE $02:C10C      ; Z clear means no slot. Undo the reservation.
02:C0EE   8  16   INC $0000,X       ; Increment the previously zero status to one.
02:C0F1   8  16   LDA $0B
02:C0F3   8  16   CLC
02:C0F4   8  16   ADC #$27          ; Add $27 to the saved selector. Value 1 gives ID $28 even if weather changed after selection.
02:C0F6   8  16   STA $000A,X       ; Write the new type 3 ID.
02:C0F9   8  16   REP #$20
02:C0FB  16  16   LDA $05
02:C0FD  16  16   STA $0005,X       ; Copy integer seed X, leaving the fractional byte untouched.
02:C100  16  16   LDA $08
02:C102  16  16   STA $0008,X       ; Copy integer seed Y the same way.
02:C105  16  16   SEP #$30          ; Restore byte A and indexes.
02:C107   8   8   LDA #$04
02:C109   8   8   STA $01           ; The seed itself enters retirement mode 4.
02:C10B   8   8   RTS
```

### 02:C10C

Failed allocation or full population.

```asm
; Source    M   X   Instruction       Interpretation
02:C10C   8  16   SEP #$10          ; Only the allocator failure path arrives with word indexes.
02:C10E   8   8   DEC $1F5D         ; Undo the prior increment. The count-equal-four branch skips this decrement.
02:C111   8   8   JSL $08E0F0       ; Request an explosion for either refusal.
02:C115   8   8   BRA $02:C107      ; The seed retires even without a hatchling.
```

### 00:DAE5

Type 3 allocator used by seed impact.

```asm
; Source    M   X   Instruction       Interpretation
00:DAE5   8   8   REP #$30          ; Force 16-bit A and indexes.
00:DAE7  16  16   LDX #$0D18
00:DAEA  16  16   LDA $0000,X
00:DAED  16  16   BEQ $00:DAFF      ; Free means the combined status and mode word is zero.
00:DAEF  16  16   TXA
00:DAF0  16  16   CLC
00:DAF1  16  16   ADC #$0040        ; Advance by one $40-byte record.
00:DAF4  16  16   TAX
00:DAF5  16  16   CPX #$10D8
00:DAF8  16  16   BCC $00:DAEA      ; Fifteen records in [$0D18,$10D8).
00:DAFA  16  16   SEP #$20
00:DAFC   8  16   LDA #$01          ; Return A = 1 and Z clear after exhausting the pool.
00:DAFE   8  16   RTL
```

### 00:DAFF

Allocator success.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; SEP sets Z and selects byte A, keeping X16 for the allocated address.
00:DB01   8  16   RTL
```

### 02:C665

Three outer modes.

```asm
; Source    M   X   Instruction       Interpretation
02:C665   8   8   LDX $01           ; Read the byte mode at +$01. Values 0, 2 and 4 are already byte offsets.
02:C667   8   8   JMP ($C66A,X)     ; Tail-dispatch via bank 02 words. The controller has no local bounds check.
```

### 02:C670

Initialize a tentative short body and reject invalid planting.

```asm
; Source    M   X   Instruction       Interpretation
02:C670   8   8   JSL $00DA22       ; Common setup writes mode 2, selects the object family and zeroes motion.
02:C674   8   8   INC $11           ; Increment the attribute twice before retaining a copy.
02:C676   8   8   INC $11
02:C678   8   8   LDA $11
02:C67A   8   8   STA $33           ; Preserve the adjusted attribute mask for active updates.
02:C67C   8   8   LDA #$15
02:C67E   8   8   STA $27           ; Initialize HP to 21.
02:C680   8   8   LDA #$02
02:C682   8   8   STA $26           ; Set contact damage to 2.
02:C684   8   8   LDA #$02
02:C686   8   8   STA $28           ; Override the default weapon response row with row 2.
02:C688   8   8   LDA #$04
02:C68A   8   8   STA $12           ; Select display queue offset 4.
02:C68C   8   8   STZ $2F           ; Clear the local +$2F byte.
02:C68E   8   8   JSR $C854         ; The first terrain checks always start with the short descriptor.
02:C691   8   8   STZ $29           ; Clear both probe offsets.
02:C693   8   8   STZ $2A
02:C695   8   8   JSL $08CB5C       ; Sample the material at the root position.
02:C699   8   8   CMP #$33
02:C69B   8   8   BCS $02:C6AE      ; An unsigned material code at least $33 takes the rejection branch.
02:C69D   8   8   JSL $08CD5E       ; Resolve body terrain before reading the applied weather.
02:C6A1   8   8   LDA $2E
02:C6A3   8   8   CMP #$3F
02:C6A5   8   8   BEQ $02:C6AE      ; Post-probe material $3F also rejects the root.
02:C6A7   8   8   LDA $1F53
02:C6AA   8   8   CMP #$03
02:C6AC   8   8   BNE $02:C6B7      ; Only weather exactly 3 rejects at this stage. Other values continue to the unsigned growth split.
02:C6AE   8   8   JSL $08E0F0       ; Rejected roots request the explosion service without the combat drop call.
02:C6B2   8   8   LDA #$04
02:C6B4   8   8   STA $01           ; Select retirement mode 4. The population remains reserved until that handler runs.
02:C6B6   8   8   RTL
```

### 02:C6B7

Choose immediate emergence or hidden dormancy.

```asm
; Source    M   X   Instruction       Interpretation
02:C6B7   8   8   STZ $02           ; Start in group zero.
02:C6B9   8   8   STZ $34           ; Suppress display until growth succeeds.
02:C6BB   8   8   JSR $C84F         ; Clear the temporary terrain descriptor.
02:C6BE   8   8   LDX #$02
02:C6C0   8   8   LDA $1F53
02:C6C3   8   8   CMP #$02
02:C6C5   8   8   BCS $02:C6D4      ; Values at least 2 retain substep 2 and no collision. Weather 3 was already rejected.
02:C6C7   8   8   INC $34           ; Enable display for weather 0 or 1.
02:C6C9   8   8   JSR $C854         ; An immediately emerging plant has the short descriptor from the start.
02:C6CC   8   8   LDA #$0E
02:C6CE   8   8   JSL $08C690       ; Select script $0E.
02:C6D2   8   8   LDX #$00
02:C6D4   8   8   STX $03           ; Use substep zero for emergence or 2 for dormancy.
02:C6D6   8   8   RTL
```

### 02:C6D7

Active update order and visibility gate.

```asm
; Source    M   X   Instruction       Interpretation
02:C6D7   8   8   JSL $00D813       ; Test the larger residency rectangle before growth or combat.
02:C6DB   8   8   BCS $02:C708      ; Outside the rectangle, jump directly to mode 4 selection without explosion or drop.
02:C6DD   8   8   LDA $33
02:C6DF   8   8   TSB $11           ; Set the saved attribute bits in +$11.
02:C6E1   8   8   LDX $02
02:C6E3   8   8   JSR ($C70D,X)     ; Run the group handler first. Descriptor changes affect the combat calls immediately.
02:C6E6   8   8   JSL $08D752       ; Run the player-contact service, including on a hidden update.
02:C6EA   8   8   JSL $08D79A       ; Process attack contact before looking at +$34.
02:C6EE   8   8   BEQ $02:C6F6      ; Zero result bypasses the attribute clear.
02:C6F0   8   8   BMI $02:C6FE      ; A negative result selects explosion and drop.
02:C6F2   8   8   LDA #$0E
02:C6F4   8   8   TRB $11           ; On a positive nonzero result clear bits 1 through 3.
02:C6F6   8   8   LDA $34
02:C6F8   8   8   BEQ $02:C70C      ; A zero display latch skips only the final display service.
02:C6FA   8   8   JML $00D859       ; Tail-call the narrower scroll-relative submission test.
```

### 02:C6FE

Combat removal and shared mode transition.

```asm
; Source    M   X   Instruction       Interpretation
02:C6FE   8   8   JSL $08E0F0       ; Request an explosion.
02:C702   8   8   LDA #$02
02:C704   8   8   JSL $08DFF5       ; Pass argument 2 to the drop helper. Rejection and culling bypass this call.
02:C708   8   8   LDA #$04
02:C70A   8   8   STA $01           ; All active removal paths set mode 4 and return before releasing the slot.
02:C70C   8   8   RTL
```

### 02:C713

Group 0 dispatch.

```asm
; Source    M   X   Instruction       Interpretation
02:C713   8   8   LDX $03
02:C715   8   8   JMP ($C718,X)     ; Select emergence, dormancy or burrowing by the even substep.
```

### 02:C71E

Emergence marker.

```asm
; Source    M   X   Instruction       Interpretation
02:C71E   8   8   JSL $08C673       ; Advance the script first.
02:C722   8   8   LDA $0F
02:C724   8   8   BPL $02:C755      ; While marker bit 7 is clear, retain the current collision state.
02:C726   8   8   LDA #$02
02:C728   8   8   STA $02           ; Tentatively select group 2.
02:C72A   8   8   JSR $C854         ; Install the short descriptor now, including after dormant emergence.
02:C72D   8   8   LDA $1F53
02:C730   8   8   BEQ $02:C73C      ; Weather 0 selects extension.
02:C732   8   8   CMP #$02
02:C734   8   8   BCS $02:C742      ; Weather at least 2 selects the unarmed burrow path.
02:C736   8   8   LDX #$02
02:C738   8   8   LDA #$0F
02:C73A   8   8   BRA $02:C74B      ; Weather 1 chooses substep 2 with script $0F.
```

### 02:C73C

Full growth requested.

```asm
; Source    M   X   Instruction       Interpretation
02:C73C   8   8   LDX #$00
02:C73E   8   8   LDA #$10
02:C740   8   8   BRA $02:C74B      ; Choose group 2 substep zero and script $10.
```

### 02:C742

Burrow from emergence and shared script selection.

```asm
; Source    M   X   Instruction       Interpretation
02:C742   8   8   STZ $02           ; Return to group zero for direct burrowing.
02:C744   8   8   JSR $C84F         ; Clear collision before script $17.
02:C747   8   8   LDX #$04
02:C749   8   8   LDA #$17
02:C74B   8   8   STX $03           ; Store the chosen substep. The shared entry also serves a dormant restart.
02:C74D   8   8   JSL $08C690       ; Load the selected script.
02:C751   8   8   LDA #$01
02:C753   8   8   STA $34           ; Enable display, independently of collision.
02:C755   8   8   RTS
```

### 02:C756

Dormancy has no script advancement.

```asm
; Source    M   X   Instruction       Interpretation
02:C756   8   8   LDA $1F53
02:C759   8   8   CMP #$02
02:C75B   8   8   BCS $02:C755      ; Remain dormant while weather is at least 2.
02:C75D   8   8   LDX #$00
02:C75F   8   8   LDA #$0E
02:C761   8   8   BRA $02:C74B      ; Restart emergence without installing a short box. Only the future marker does that.
```

### 02:C763

Burrow from group zero.

```asm
; Source    M   X   Instruction       Interpretation
02:C763   8   8   JSL $08C673       ; Advance the existing script.
02:C767   8   8   LDA $0F
02:C769   8   8   BPL $02:C778      ; Wait for bit 7.
02:C76B   8   8   LDA $1F53
02:C76E   8   8   CMP #$02
02:C770   8   8   BCC $02:C75D      ; Weather below 2 restarts unarmed emergence.
02:C772   8   8   LDA #$02
02:C774   8   8   STA $03           ; Otherwise choose the dormant substep.
02:C776   8   8   STZ $34           ; Suppress display.
02:C778   8   8   RTS
```

### 02:C779

Group 2 dispatch.

```asm
; Source    M   X   Instruction       Interpretation
02:C779   8   8   LDX $03
02:C77B   8   8   JMP ($C77E,X)     ; Select extension, short idle or the interrupted retraction path.
```

### 02:C784

Extension completion and interruption.

```asm
; Source    M   X   Instruction       Interpretation
02:C784   8   8   JSL $08C673       ; Advance the current script.
02:C788   8   8   LDA $0F
02:C78A   8   8   BPL $02:C7B3      ; Return while unmarked.
02:C78C   8   8   LDA #$04
02:C78E   8   8   STA $02           ; Tentatively switch to group 4.
02:C790   8   8   JSR $C85D         ; Tentatively assign the tall descriptor.
02:C793   8   8   LDA $1F53
02:C796   8   8   BEQ $02:C7A5      ; Only weather zero retains the tall state.
02:C798   8   8   LDA #$02
02:C79A   8   8   STA $02           ; Any other weather restores group 2 within this call.
02:C79C   8   8   JSR $C854         ; Restore short collision before the subsequent contact service.
02:C79F   8   8   LDX #$04
02:C7A1   8   8   LDA #$18
02:C7A3   8   8   BRA $02:C7A9      ; Select script $18 with substep 4 in group 2.
```

### 02:C7A5

Tall idle selection and common group-2 script entry.

```asm
; Source    M   X   Instruction       Interpretation
02:C7A5   8   8   LDX #$02
02:C7A7   8   8   LDA #$11
02:C7A9   8   8   STX $03           ; Save substep 2 for tall idle or the alternate substep supplied by another branch.
02:C7AB   8   8   JSL $08C690       ; Load the selected script.
02:C7AF   8   8   LDA #$01
02:C7B1   8   8   STA $34           ; Enable display.
02:C7B3   8   8   RTS
```

### 02:C7B4

Short idle weather response.

```asm
; Source    M   X   Instruction       Interpretation
02:C7B4   8   8   JSL $08C673       ; Advance short idle.
02:C7B8   8   8   LDA $0F
02:C7BA   8   8   BPL $02:C7B3      ; Do nothing before the marker.
02:C7BC   8   8   LDA $1F53
02:C7BF   8   8   BEQ $02:C7D0      ; Weather 0 restarts extension.
02:C7C1   8   8   CMP #$01
02:C7C3   8   8   BEQ $02:C7B3      ; Weather 1 stays on the running short script without reloading it.
02:C7C5   8   8   STZ $02           ; Otherwise select group zero.
02:C7C7   8   8   JSR $C84F         ; Cancel collision before burrowing.
02:C7CA   8   8   LDX #$04
02:C7CC   8   8   LDA #$17
02:C7CE   8   8   BRA $02:C7A9      ; Start $17 at group zero substep 4.
```

### 02:C7D0

Extend from short idle.

```asm
; Source    M   X   Instruction       Interpretation
02:C7D0   8   8   LDX #$00
02:C7D2   8   8   LDA #$10
02:C7D4   8   8   BRA $02:C7A9      ; Keep the short descriptor for the new extension.
```

### 02:C7D6

Finish interrupted extension or a post-tall burrow.

```asm
; Source    M   X   Instruction       Interpretation
02:C7D6   8   8   JSL $08C673       ; Advance either $18 or $17, depending on the path into group 2 substep 4.
02:C7DA   8   8   LDA $0F
02:C7DC   8   8   BPL $02:C7F6      ; Wait until bit 7 is set.
02:C7DE   8   8   STZ $02           ; Return to group zero.
02:C7E0   8   8   JSR $C84F         ; Clear the short descriptor before checking weather.
02:C7E3   8   8   LDA $1F53
02:C7E6   8   8   CMP #$02
02:C7E8   8   8   BCS $02:C7F0      ; Values at least 2 select dormancy.
02:C7EA   8   8   LDX #$00
02:C7EC   8   8   LDA #$0E
02:C7EE   8   8   BRA $02:C7A9      ; Lower values restart visible emergence with no collision.
```

### 02:C7F0

Return to dormancy.

```asm
; Source    M   X   Instruction       Interpretation
02:C7F0   8   8   LDA #$02
02:C7F2   8   8   STA $03           ; Set substep 2.
02:C7F4   8   8   STZ $34           ; Suppress display.
02:C7F6   8   8   RTS
```

### 02:C7F7

Group 4 dispatch.

```asm
; Source    M   X   Instruction       Interpretation
02:C7F7   8   8   LDX $03
02:C7F9   8   8   JMP ($C7FC,X)     ; Substep zero maps to a bare RTS. The other words select tall idle and tall retraction.
```

### 02:C802

Tall idle and retained tall retraction.

```asm
; Source    M   X   Instruction       Interpretation
02:C802   8   8   JSL $08C673       ; Advance the tall loop.
02:C806   8   8   LDA $0F
02:C808   8   8   BPL $02:C81D      ; Wait while bit 7 is clear.
02:C80A   8   8   LDA $1F53
02:C80D   8   8   BEQ $02:C81D      ; Weather 0 leaves the tall script running.
02:C80F   8   8   LDX #$04
02:C811   8   8   LDA #$18
02:C813   8   8   STX $03           ; A nonzero weather value selects substep 4 without replacing the tall descriptor.
02:C815   8   8   JSL $08C690       ; Start script $18 for this transition or the next script from the retraction marker.
02:C819   8   8   LDA #$01
02:C81B   8   8   STA $34           ; Keep display enabled.
02:C81D   8   8   RTS
```

### 02:C81E

Completed tall retraction.

```asm
; Source    M   X   Instruction       Interpretation
02:C81E   8   8   JSL $08C673       ; Advance the tall-to-short script.
02:C822   8   8   LDA $0F
02:C824   8   8   BPL $02:C81D      ; Keep tall collision until the marker.
02:C826   8   8   LDA #$02
02:C828   8   8   STA $02           ; Set group 2 for every outcome.
02:C82A   8   8   JSR $C854         ; Install the short body before any weather branch.
02:C82D   8   8   LDA $1F53
02:C830   8   8   BEQ $02:C83C      ; Weather 0 selects extension.
02:C832   8   8   CMP #$01
02:C834   8   8   BEQ $02:C842      ; Weather 1 selects short idle.
02:C836   8   8   LDX #$04
02:C838   8   8   LDA #$17
02:C83A   8   8   BRA $02:C813      ; Higher values select $17 while retaining the short descriptor. Its marker now runs $02C7D6.
```

### 02:C83C

Regrow after tall retraction.

```asm
; Source    M   X   Instruction       Interpretation
02:C83C   8   8   LDX #$00
02:C83E   8   8   LDA #$10
02:C840   8   8   BRA $02:C813      ; Substep zero chooses extension in group 2.
```

### 02:C842

Short idle after tall retraction.

```asm
; Source    M   X   Instruction       Interpretation
02:C842   8   8   LDX #$02
02:C844   8   8   LDA #$0F
02:C846   8   8   BRA $02:C813      ; Substep 2 chooses short idle in group 2.
```

### 02:C848

Retirement dispatch.

```asm
; Source    M   X   Instruction       Interpretation
02:C848   8   8   DEC $1F5D         ; Decrement the shared byte once on this dispatch. There is no zero guard.
02:C84B   8   8   JML $00DB5C       ; Clear the current slot through the common long helper.
```

### 02:C84F

Remove collision.

```asm
; Source    M   X   Instruction       Interpretation
02:C84F   8   8   STZ $20           ; Zero both bytes of the body pointer.
02:C851   8   8   STZ $21
02:C853   8   8   RTS
```

### 02:C854

Short descriptor.

```asm
; Source    M   X   Instruction       Interpretation
02:C854   8   8   LDA #$18
02:C856   8   8   STA $20           ; Low byte $18.
02:C858   8   8   LDA #$CB
02:C85A   8   8   STA $21           ; High byte $CB gives $CB18 in the actor data bank.
02:C85C   8   8   RTS
```

### 02:C85D

Tall descriptor.

```asm
; Source    M   X   Instruction       Interpretation
02:C85D   8   8   LDA #$22
02:C85F   8   8   STA $20           ; Low byte $22.
02:C861   8   8   LDA #$CB
02:C863   8   8   STA $21           ; High byte $CB gives $CB22.
02:C865   8   8   RTS
```

### 00:DA22

Common object setup applied to ID $28.

```asm
; Source    M   X   Instruction       Interpretation
00:DA22   8   8   LDA #$02
00:DA24   8   8   STA $01           ; Select mode 2 before testing whether the plant can survive.
00:DA26   8   8   LDA #$03
00:DA28   8   8   STA $28           ; Write the default response row. This actor later replaces it with 2.
00:DA2A   8   8   LDA $0A
00:DA2C   8   8   DEC A
00:DA2D   8   8   ASL A             ; Use twice (ID minus one). For $28 the offset is $4E.
00:DA2E   8   8   TAX
00:DA2F   8   8   LDA $A34D,X       ; In data bank $06 the first byte of $A39B is family $2D.
00:DA32   8   8   STA $16           ; Publish the family index.
00:DA34   8   8   LDA $A34E,X       ; The second byte selects long-address attribute entries.
00:DA37   8   8   TAX
00:DA38   8   8   LDA $7F8200,X
00:DA3C   8   8   STA $18           ; Store the first attribute.
00:DA3E   8   8   LDA $7F8300,X
00:DA42   8   8   STA $11           ; Store the second attribute, which the plant subsequently increments twice.
00:DA44   8   8   STZ $30           ; Clear the +$30 response gate.
00:DA46   8   8   REP #$20
00:DA48  16   8   STZ $1A           ; Clear both signed velocities and both acceleration bytes with three word stores.
00:DA4A  16   8   STZ $1C
00:DA4C  16   8   STZ $1E
00:DA4E  16   8   SEP #$20          ; Restore byte A.
00:DA50   8   8   RTL
```

### 00:D813

Residency predicate, evaluated before every active growth update.

```asm
; Source    M   X   Instruction       Interpretation
00:D813   8   8   REP #$20
00:D815  16   8   SEC
00:D816  16   8   LDA $05
00:D818  16   8   SBC $1E5D         ; Compute integer X relative to scroll X.
00:D81B  16   8   CLC
00:D81C  16   8   ADC #$0040        ; Bias the word by 64 for an unsigned comparison.
00:D81F  16   8   CMP #$0180
00:D822  16   8   BCS $00:D831      ; Carry set excludes X outside [-64,320), skipping the Y test.
00:D824  16   8   SEC
00:D825  16   8   LDA $08
00:D827  16   8   SBC $1E60         ; Compute integer Y relative to scroll Y.
00:D82A  16   8   CLC
00:D82B  16   8   ADC #$0040
00:D82E  16   8   CMP #$0160        ; With the same bias, unsigned $0160 keeps Y in [-64,288).
00:D831  16   8   SEP #$20          ; Restore byte A without changing carry. No display or retirement byte is written here.
00:D833   8   8   RTL
```

### 00:D859

Narrower display test for active visible phases.

```asm
; Source    M   X   Instruction       Interpretation
00:D859   8   8   REP #$20
00:D85B  16   8   SEC
00:D85C  16   8   LDA $05
00:D85E  16   8   SBC $1E5D         ; Use the same scroll origin as residency.
00:D861  16   8   CLC
00:D862  16   8   ADC #$0020
00:D865  16   8   CMP #$0140
00:D868  16   8   BCS $00:D879      ; After adding 32, unsigned $0140 admits only X in [-32,288).
00:D86A  16   8   SEC
00:D86B  16   8   LDA $08
00:D86D  16   8   SBC $1E60         ; Check relative Y independently.
00:D870  16   8   CLC
00:D871  16   8   ADC #$0010
00:D874  16   8   CMP #$0100
00:D877  16   8   BCC $00:D87E      ; After adding 16, unsigned $0100 admits only Y in [-16,240).
00:D879  16   8   SEP #$20
00:D87B   8   8   STZ $0E           ; Clear the display status outside this inner rectangle. The actor stays resident.
00:D87D   8   8   RTL
```

### 00:D87E

Choose a display queue.

```asm
; Source    M   X   Instruction       Interpretation
00:D87E  16   8   SEP #$20
00:D880   8   8   LDA #$81
00:D882   8   8   STA $0E           ; Set +$0E to $81 before the queue capacity check.
00:D884   8   8   SEP #$30
00:D886   8   8   LDX $12
00:D888   8   8   BPL $00:D88C      ; Nonnegative +$12 goes directly to the table. The plant supplied 4.
00:D88A   8   8   LDX #$0A
00:D88C   8   8   JMP ($D88F,X)     ; Read the bank 00 word at $D88F plus the byte offset.
```

### 00:D8DA

Plant queue at offset 4.

```asm
; Source    M   X   Instruction       Interpretation
00:D8DA   8   8   LDA $00EB
00:D8DD   8   8   CMP #$20
00:D8DF   8   8   BCS $00:D8EE      ; Count 32 or higher skips insertion. This branch does not undo the prior $81.
00:D8E1   8   8   ASL A             ; Double the entry count for word addresses.
00:D8E2   8   8   TAX
00:D8E3   8   8   REP #$20
00:D8E5  16   8   TDC               ; Use the current actor DP as the queued value.
00:D8E6  16   8   STA $07C0,X       ; Store one little-endian address at $07C0 plus twice the count.
00:D8E9  16   8   SEP #$20
00:D8EB   8   8   INC $00EB         ; Increment only after the store.
00:D8EE   8   8   RTL
```

### 00:DB5C

Release the slot after the population debit.

```asm
; Source    M   X   Instruction       Interpretation
00:DB5C   8   8   REP #$20
00:DB5E  16   8   STZ $00           ; Zero status and mode together. The allocator can now reuse the first word.
00:DB60  16   8   STZ $02           ; Clear group and substep.
00:DB62  16   8   STZ $0E           ; Clear display status and marker. Other bytes are not scrubbed by this helper.
00:DB64  16   8   SEP #$20
00:DB66   8   8   RTL
```

### 08:D865

Null collision descriptor on an unarmed plant.

```asm
; Source    M   X   Instruction       Interpretation
08:D865   8  16   PHY
08:D866   8  16   LDY $20           ; Use word Y for the direct-page descriptor.
08:D868   8  16   BNE $08:D86D      ; A nonzero descriptor continues to the other participant.
08:D86A   8  16   PLY
08:D86B   8  16   CLC               ; A zero plant pointer returns clear carry before any overlap calculation.
08:D86C   8  16   RTL
```

### 08:D86D

Second descriptor guard.

```asm
; Source    M   X   Instruction       Interpretation
08:D86D   8  16   LDY $0020,X
08:D870   8  16   BNE $08:D875      ; Both participants require a descriptor.
08:D872   8  16   PLY
08:D873   8  16   CLC               ; Return no contact if the second pointer is null.
08:D874   8  16   RTL
```

### 08:D875

Height-dependent horizontal center in the shared overlap check.

```asm
; Source    M   X   Instruction       Interpretation
08:D875   8  16   REP #$20
08:D877  16  16   PHX
08:D878  16  16   LDA $0005,X
08:D87B  16  16   STA $0004         ; Save other integer X and Y at scratch $0004 and $0006.
08:D87E  16  16   LDA $0008,X
08:D881  16  16   STA $0006
08:D884  16  16   LDA $05
08:D886  16  16   STA $000C         ; Save plant integer X and Y at $000C and $000E.
08:D889  16  16   LDA $08
08:D88B  16  16   STA $000E
08:D88E  16  16   SEP #$20
08:D890   8  16   LDA $0011,X
08:D893   8  16   STA $0008         ; Save the other attribute at scratch $0008.
08:D896   8  16   LDA $11
08:D898   8  16   STA $0009         ; Save plant +$11 at $0009, the upper byte of the later BIT word.
08:D89B   8  16   LDY $0020,X       ; Y addresses the other descriptor.
08:D89E   8  16   LDX $20           ; X addresses the plant descriptor in the data bank.
08:D8A0   8  16   PHD
08:D8A1   8  16   PEA $0000
08:D8A4   8  16   PLD               ; Use DP zero for the following scratch accesses.
08:D8A5   8  16   LDA $0002,X       ; Plant X radius is 6 for $CB18 and 7 for $CB22.
08:D8A8   8  16   CLC
08:D8A9   8  16   ADC $0002,Y
08:D8AC   8  16   STA $00           ; Store the sum of both X radii.
08:D8AE   8  16   STZ $01
08:D8B0   8  16   LDA $0003,X       ; Plant Y radius is 6 or 16.
08:D8B3   8  16   CLC
08:D8B4   8  16   ADC $0003,Y
08:D8B7   8  16   STA $02           ; Store the summed Y radii.
08:D8B9   8  16   STZ $03
08:D8BB   8  16   REP #$21          ; Word A and clear carry prepare the signed center arithmetic.
08:D8BD  16  16   LDA $0000,Y
08:D8C0  16  16   AND #$00FF
08:D8C3  16  16   BIT #$0080
08:D8C6  16  16   BEQ $08:D8CB      ; Sign-extend a negative X offset from the other descriptor.
08:D8C8  16  16   ORA #$FF00
08:D8CB  16  16   BIT $07
08:D8CD  16  16   BVC $08:D8D3      ; Flip the other offset only when its attribute bit 6 is set.
08:D8CF  16  16   EOR #$FFFF
08:D8D2  16  16   INC A
08:D8D3  16  16   STA $0A           ; Preserve that signed offset.
08:D8D5  16  16   STZ $10
08:D8D7  16  16   LDA $0000,X       ; Read plant center X. Its low byte is zero for short and +1 for tall.
08:D8DA  16  16   AND #$00FF
08:D8DD  16  16   BIT #$0080
08:D8E0  16  16   BEQ $08:D8E5      ; Extend the signed byte if necessary.
08:D8E2  16  16   ORA #$FF00
08:D8E5  16  16   BIT $08           ; Word BIT against $0008 copies bit 6 of plant attribute $0009 into V.
08:D8E7  16  16   BVC $08:D8ED      ; V clear preserves +1 on the tall body. V set negates it to -1. Zero is invariant.
08:D8E9  16  16   EOR #$FFFF
08:D8EC  16  16   INC A
08:D8ED  16  16   ADC $0C           ; Add the selected offset to the plant integer X.
08:D8EF  16  16   SEC
08:D8F0  16  16   SBC $04
08:D8F2  16  16   SEC
08:D8F3  16  16   SBC $0A           ; Subtract the other center offset after its integer coordinate.
08:D8F5  16  16   BPL $08:D8FD      ; Retain magnitude directly if nonnegative.
08:D8F7  16  16   DEC $10           ; Record negative direction and negate for magnitude.
08:D8F9  16  16   EOR #$FFFF
08:D8FC  16  16   INC A
08:D8FD  16  16   STA $04           ; Save absolute center separation.
08:D8FF  16  16   LDA $00
08:D901  16  16   SEC
08:D902  16  16   SBC $04
08:D904  16  16   INC A
08:D905  16  16   STA $04           ; Store the sum of X radii minus separation plus one. Remaining collision resolution is outside this excerpt.
```

## Sources

- `docs/enemies/native/review/X2-Sabottein.md`
- `docs/enemies/native/review/X2-WeatherSeed.md`
- `docs/enemies/native/review/X2-SkyFarmer.md`
- `XSharp.Enemies.X2/Enemies/Functional/Sabottein.cs`
- `XSharp.Enemies.X2/Enemies/Functional/WeatherSeed.cs`
- `XSharp.Enemies.X2/Enemies/Functional/SkyFarmer.cs`
- `XSharp.Tests/X2SabotteinReviewTests.cs`
- `XSharp.LevelSandbox/Assets/Levels/X2/02.xlevel`

## Open questions

- The managed seed counts live or spawning Rightod and Sabottein instances excluding those marked for removal. The ROM compares $1F5D for equality with 4, reserves before allocation and releases a planted or rejected slot at its later retirement dispatch. The timing implications under real slot pressure remain unmeasured.
- SkyFarmer.OnSpawn passes Rainy to WeatherSeed, whose impact chooses a class. That spawn call supplies no Sabottein.Weather value. The managed plant defaults to FullGrowth. The original plant samples $1F53 independently. External weather wiring and the actual value at each spawn are unverified.
- Sabottein.UpdateController contains no explicit native residency and submission rectangles. Engine-level culling, any mirroring of the managed hitbox, uncommon terrain, weapon interactions and live frame parity were not tested. The bank setup and static descriptor reads do not constitute a runtime DBR trace.
