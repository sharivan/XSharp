# X1 — Scrap candidate resolves to a passenger and its attached flash

X1 USA v1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. The Scrap review found no direct enemy $32 placement. A dynamic producer is present. Carrier state $08 tries effect $2D first and then enemy $32. The carrier stores the passenger address. The passenger stores the clamp address and later tests its timer for exactly one to release in seven steps. The hit effect $2C holds a separate link back to its passenger. On this image, effect directory word $80:F427 selects $80:F527, which calls $83:F9F4. The flash uses assembly $4F with selector $0D. Enemy $32 and $67 both have the pair $52/$49 in the resource directory. Shared identifiers do not establish a Scrap actor. The XSharp variant remains generic idle.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Absolute low WRAM | $0000 | 2 | Reused scratch, first the clamp address, later the sign extension word during correction. Flash requests separately stage one selector byte here. | `88:975E`, `88:9792`, `83:D0AB`, `83:D0BB`, `83:D0C9`, `83:CD18`, `83:CD29` |
| Absolute low WRAM | $0040 | 1 | A nonzero value stalls the carrier substate before either allocation. | `88:963C` |
| Actor data bank $86 | $CFF3 | 7 | Seven signed pixel corrections in byte order. A word read followed by an eight-bit mask makes the effective stride one. Only seven low bytes feed the normal countdown. | `83:D0B0`, `83:D0B3`, `83:D0CE` |
| Carrier direct page | +$03 | 1 | Carrier substate, changed to $0A before seeking slots. | `88:9643`, `88:9558`, `88:9666` |
| Carrier direct page | +$05 | 2 | Integer carrier X copied to both new records. | `88:976B`, `88:978D` |
| Carrier direct page | +$08 | 2 | Integer carrier Y. Attachment starts 32 pixels higher and passenger 64 pixels higher. | `88:9763`, `88:9785` |
| Carrier direct page | +$1C | 2 | Vertical speed installed when the wait ends. | `88:965D` |
| Carrier direct page | +$33 | 2 | Word countdown set to 232 by two byte writes. | `88:9647`, `88:964B`, `88:9656`, `88:9662` |
| Carrier direct page | +$3B | 2 | Passenger enemy slot address. The failed enemy search skips this write. | `88:9781`, `88:955F` |
| Effect slot at X during allocation or D during update, stride $20 | +$01 | 1 | First-visit latch for effect $2C. | `83:F9F4`, `83:F9F8` |
| Effect slot at X during allocation or D during update, stride $20 | +$05 | 2 | Effect integer X. The active flash copies this word only, retaining its own fraction. | `83:FA1D` |
| Effect slot at X during allocation or D during update, stride $20 | +$08 | 2 | Effect integer Y. The final visit also performs this copy before testing the terminal bit. | `83:FA22` |
| Effect slot at X during allocation or D during update, stride $20 | +$0A | 1 | Effect ID $2D for the attachment and $2C for the flash. Both use the smaller pool. | `88:975B`, `83:CD26`, `80:D36B` |
| Effect slot at X during allocation or D during update, stride $20 | +$0B | 1 | Flash selector saved by the requester and used on first visit. The hit path supplies $0D. | `83:CD2C`, `83:FA10` |
| Effect slot at X during allocation or D during update, stride $20 | +$0C | 2 | Raw address of the passenger owning the flash, distinct from the passenger link to the clamp. | `83:CD39`, `83:FA18` |
| Effect slot at X during allocation or D during update, stride $20 | +$0F | 1 | Bit 7 indicates terminal status before the next advance. | `83:FA26` |
| Effect slot at X during allocation or D during update, stride $20 | +$11 | 1 | Initial owner flags, narrowed to bit 6 and combined with the runtime resource flags. | `83:CD33`, `83:FA00`, `83:FA08` |
| Effect slot at X during allocation or D during update, stride $20 | +$13 | 1 | Timer read through the clamp address during passenger release. | `83:D0A0` |
| Effect slot at X during allocation or D during update, stride $20 | +$16 | 1 | The attached effect initializes its own assembly selector to $4F. | `83:FA0E` |
| Passenger direct page, enemy pool stride $40 | +$01 | 1 | Primary byte offset into three words at $83:CF75. Common setup selects two. | `83:CF70`, `83:CF7B` |
| Passenger direct page, enemy pool stride $40 | +$02 | 1 | Even byte offset into the 20-word passenger substate table. Offsets zero and two control descent and release. | `83:CFB4`, `83:86F1` |
| Passenger direct page, enemy pool stride $40 | +$03 | 1 | First-entry latch reset by each secondary state change. | `83:D064`, `83:D068`, `83:D090`, `83:D094`, `83:86F3` |
| Passenger direct page, enemy pool stride $40 | +$05 | 2 | Integer X, copied from carrier X and later read through the flash owner link. | `88:978F`, `83:FA1A` |
| Passenger direct page, enemy pool stride $40 | +$08 | 2 | Integer Y, initially carrier Y minus 64. The release applies signed steps here. | `88:978A`, `83:D0C3`, `83:D0CC`, `83:FA1F` |
| Passenger direct page, enemy pool stride $40 | +$0A | 1 | Regular enemy ID $32, written only on successful passenger allocation. | `88:977E`, `80:D556` |
| Passenger direct page, enemy pool stride $40 | +$0C | 2 | Attachment address copied from absolute scratch. This points at the $2D clamp on a successful pair of allocations. The release step reads its timer without validating its identity. | `88:9795`, `83:D09E`, `83:D0A0` |
| Passenger direct page, enemy pool stride $40 | +$10 | 1 | Bit 6 gates the special branch and the optional shared request during a hit. | `83:CF95`, `83:CFDD`, `83:D00F` |
| Passenger direct page, enemy pool stride $40 | +$11 | 1 | Actor flags merged with the stored mask and copied into the new flash record. | `83:CFB2`, `83:CFF9`, `83:CD2F`, `83:D02C` |
| Passenger direct page, enemy pool stride $40 | +$1C | 2 | Signed upward velocity in units of 1/256 pixel. Minus 128 produces half a pixel downward. | `83:D075`, `83:D08B` |
| Passenger direct page, enemy pool stride $40 | +$27 | 1 | Health. The scan snapshot uses its low seven bits. | `83:CF8D`, `83:CFBD`, `83:CFCD` |
| Passenger direct page, enemy pool stride $40 | +$32 | 1 | Recoil selector set to two for eligible hits even if the flash gate is closed. | `83:CF97`, `83:D01B`, `83:D023` |
| Passenger direct page, enemy pool stride $40 | +$33 | 1 | Mask merged into the current flags. Updated from the shared hit-side byte and copied into the flash flags. | `83:CF83`, `83:CFB0`, `83:D000`, `83:CD31`, `83:D02A` |
| Passenger direct page, enemy pool stride $40 | +$34 | 1 | Initially 84 descent updates. Reused for the correction index zero through six. | `83:D080`, `83:D082`, `83:D096`, `83:D0AE`, `83:D0CE` |
| Passenger direct page, enemy pool stride $40 | +$35 | 1 | Remaining correction matches. Seven exact reads of timer value one advance the state. | `83:D09A`, `83:D0D0` |
| Passenger direct page, enemy pool stride $40 | +$3B | 1 | Pre-scan health snapshot, increased by $30 after a negative scan return. This is separate from carrier +$3B. | `83:CF8F`, `83:CFC1`, `83:CFD4` |
| Passenger direct page, enemy pool stride $40 | +$3C | 1 | Flash gate. A new request sets five before allocation and immediately decrements to four. | `83:D002`, `83:D008`, `83:D01D`, `83:D021` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F427` | `27 F5` | `80` | `80:F527` | `80:D36F` | Effect table entry $2C in bank $80. |
| `80:F528` | `F4 F9 83` | encoded | `83:F9F4` | `80:F527` | Long transfer to the attachment controller. |
| `80:F957` | `C1 FA` | `80` | `80:FAC1` | `80:D55A` | Regular enemy table entry $32 in bank $80. |
| `80:FAC2` | `70 CF 83` | encoded | `83:CF70` | `80:FAC1` | Long transfer to the passenger controller. |
| `83:CD1C` | `D3 82 82` | encoded | `82:82D3` | `83:CD1B` | Search the effect pool for the attached flash. |
| `83:CF75` | `7B CF` | `83` | `83:CF7B` | `83:CF72` | Passenger primary offset zero selects setup. |
| `83:CF77` | `AC CF` | `83` | `83:CFAC` | `83:CF72` | Primary byte offset two selects the active path. |
| `83:CF79` | `E3 D6` | `83` | `83:D6E3` | `83:CF72` | Primary offset four selects the third handler. |
| `83:CF7C` | `7D 82 82` | encoded | `82:827D` | `83:CF7B` | Initialize the common enemy fields. |
| `83:CFBA` | `B4 80 82` | encoded | `82:80B4` | `83:CFB9` | Evaluate passenger visibility and queue submission. |
| `83:CFC4` | `43 9B 84` | encoded | `84:9B43` | `83:CFC3` | Test weapon contacts before the cooldown check. |
| `83:D00D` | `18 CD` | `83` | `83:CD18` | `83:D00C` | Create an attached effect for a qualifying hit. |
| `83:D016` | `A2 88 80` | encoded | `80:88A2` | `83:D015` | Shared request service gated by actor bit 6. |
| `83:D024` | `B2 CB` | `83` | `83:CBB2` | `83:D023` | Recoil is selected independently of the attachment request. |
| `83:D035` | `03 9B 84` | encoded | `84:9B03` | `83:D034` | Optional contact service. |
| `83:D039` | `BE 91 84` | encoded | `84:91BE` | `83:D038` | Tail transfer to terrain handling. |
| `83:D03C` | `64 D0` | `83` | `83:D064` | `83:CFB6` | First of 20 secondary words before $D064. Start descent. |
| `83:D03E` | `90 D0` | `83` | `83:D090` | `83:CFB6` | Secondary offset two uses the clamp timer. |
| `83:D060` | `3B D6` | `83` | `83:D63B` | `83:CFB6` | Secondary offset $24 follows the seven-step release. |
| `83:D06D` | `07 8F 84` | encoded | `84:8F07` | `83:D06C` | Choose the arrival pose. |
| `83:D089` | `F1 86` | `83` | `83:86F1` | `83:D088` | Set the next passenger substate. |
| `83:D08C` | `5D 82 82` | encoded | `82:825D` | `83:D08B` | Apply vertical motion. |
| `83:D0D7` | `F1 86` | `83` | `83:86F1` | `83:D0D6` | Advance to secondary offset $24 after seven timer matches. |
| `83:FA13` | `07 8F 84` | encoded | `84:8F07` | `83:FA12` | Initialize the selector and return directly to the veneer. |
| `83:FA2B` | `98 83 82` | encoded | `82:8398` | `83:FA2A` | Retire the effect without clearing its owner byte. |
| `83:FA2F` | `EA 8E 84` | encoded | `84:8EEA` | `83:FA2E` | Advance the active effect once. |
| `83:FA33` | `B4 80 82` | encoded | `82:80B4` | `83:FA32` | Tail transfer to ordinary visibility and submission. |
| `88:957A` | `3C 96` | `88` | `88:963C` | `88:955A` | Carrier state $08 reaches the two independent allocations. |
| `88:957C` | `54 96` | `88` | `88:9654` | `88:955A` | Carrier state $0A waits without retrying either reservation. |
| `88:964E` | `50 97` | `88` | `88:9750` | `88:964D` | Try to create the clamp before the passenger. |
| `88:9651` | `73 97` | `88` | `88:9773` | `88:9650` | Always try to create the passenger after the clamp request. |
| `88:9751` | `D3 82 82` | encoded | `82:82D3` | `88:9750` | Reserve an effect slot for the clamp. |
| `88:9774` | `21 83 82` | encoded | `82:8321` | `88:9773` | Search regular enemies separately from effects. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 88:9558

Carrier substate dispatch and conditional passenger tracking.

```asm
; Source    M   X   Instruction       Interpretation
88:9558   8   8   LDX $03           ; Use the byte substate as an offset into the 13 words before the first target at $958C.
88:955A   8   8   JSR ($9572,X)     ; Offset eight selects the allocation sequence and offset ten selects the following wait.
88:955D   8   8   REP #$30          ; Restore both word widths for the slot link and coordinates.
88:955F  16  16   LDX $3B           ; Read the full passenger address after the substate returns.
88:9561  16  16   BEQ $88:956F      ; Zero skips tracking.
88:9563  16  16   LDA $08
88:9565  16  16   CMP #$0100
88:9568  16  16   BCS $88:956F      ; Carrier Y of 256 or more also skips tracking.
88:956A  16  16   LDA $0005,X
88:956D  16  16   STA $05           ; For lower unsigned Y values copy the passenger integer X to the carrier.
88:956F  16  16   SEP #$30          ; Return with byte registers.
88:9571   8   8   RTS
```

### 88:963C

The carrier requests a clamp and then a passenger.

```asm
; Source    M   X   Instruction       Interpretation
88:963C   8   8   LDA $0040         ; Read the low-memory work byte. This is absolute $0040, not an offset in the current carrier.
88:963F   8   8   BNE $88:9653      ; A nonzero value leaves the state and allocation sequence pending.
88:9641   8   8   LDA #$0A
88:9643   8   8   STA $03           ; Advance the carrier substate to $0A before either allocation.
88:9645   8   8   LDA #$E8
88:9647   8   8   STA $33           ; Start the low timer byte at $E8.
88:9649   8   8   LDA #$00
88:964B   8   8   STA $34           ; Clear the high timer byte, giving 232.
88:964D   8   8   JSR $9750         ; Try to allocate effect $2D first.
88:9650   8   8   JSR $9773         ; Call the passenger allocator unconditionally. The carrier does not test whether the preceding effect request succeeded.
88:9653   8   8   RTS
```

### 88:9750

Allocate the carrier attachment in the effect pool.

```asm
; Source    M   X   Instruction       Interpretation
88:9750   8   8   JSL $8282D3       ; This search is independent of the regular enemy pool. Return with A8, X16 and Z set for an available record.
```

### 88:9754

Write the attachment and publish its address in scratch.

```asm
; Source    M   X   Instruction       Interpretation
88:9754   8  16   BNE $88:9770      ; Failure skips the scratch write. Neither the caller nor this search clears the old word before the passenger call.
88:9756   8  16   INC $0000,X       ; Activate the effect slot.
88:9759   8  16   LDA #$2D
88:975B   8  16   STA $000A,X       ; Use effect selector $2D.
88:975E   8  16   STX $0000         ; Publish its 16-bit address at absolute $0000 for the next call.
88:9761   8  16   REP #$21          ; Widen A and clear carry.
88:9763  16  16   LDA $08
88:9765  16  16   ADC #$FFE0        ; Offset the carrier integer Y by minus 32.
88:9768  16  16   STA $0008,X       ; Set the initial attachment Y.
88:976B  16  16   LDA $05
88:976D  16  16   STA $0005,X       ; Copy the carrier integer X.
```

### 88:9770

Return from the attachment request.

```asm
; Source    M   X   Instruction       Interpretation
88:9770   8  16   SEP #$30          ; The failure branch has byte A and success has word A. Normalize A and indexes to bytes.
88:9772   8   8   RTS
```

### 88:9773

Allocate a regular enemy slot for the passenger.

```asm
; Source    M   X   Instruction       Interpretation
88:9773   8   8   JSL $828321       ; Search the 15 enemy slots at $0E68..$1227, stride $40. The allocator returns byte A and word indexes with Z set on success.
```

### 88:9777

Identify the dynamic $32 actor by its creation and links.

```asm
; Source    M   X   Instruction       Interpretation
88:9777   8  16   BNE $88:9798      ; If the pool is exhausted, skip all child writes and the carrier link update.
88:9779   8  16   INC $0000,X       ; Activate the low byte of the previously zero first word.
88:977C   8  16   LDA #$32          ; Use regular enemy selector $32.
88:977E   8  16   STA $000A,X       ; Write the selector to the newly allocated slot.
88:9781   8  16   STX $3B           ; Save the full passenger slot address at carrier +$3B.
88:9783   8  16   REP #$21          ; Use word A and clear carry.
88:9785  16  16   LDA $08
88:9787  16  16   ADC #$FFC0        ; Add minus 64 to carrier integer Y.
88:978A  16  16   STA $0008,X       ; Write passenger integer Y without touching fractional Y.
88:978D  16  16   LDA $05
88:978F  16  16   STA $0005,X       ; Copy integer X from the carrier. Fractional X also survives.
88:9792  16  16   LDA $0000         ; Read the absolute scratch word, not the carrier status in direct page.
88:9795  16  16   STA $000C,X       ; Store the scratch address at passenger +$0C. On successful prior effect allocation it points to effect $2D.
```

### 88:9798

Normalize widths after either passenger outcome.

```asm
; Source    M   X   Instruction       Interpretation
88:9798   8  16   SEP #$30          ; Return to byte A and indexes. The successful path arrives with word A, the failed search with byte A.
88:979A   8   8   RTS
```

### 88:9654

Observe the next carrier substate after the allocation attempts.

```asm
; Source    M   X   Instruction       Interpretation
88:9654   8   8   REP #$20          ; Use word A for the full timer.
88:9656  16   8   DEC $33           ; Count down the 232 updates seeded before either allocation.
88:9658  16   8   BNE $88:9668      ; Remain here until the timer expires.
88:965A  16   8   LDA #$0080
88:965D  16   8   STA $1C           ; Install the new vertical speed.
88:965F  16   8   LDA #$00B4
88:9662  16   8   STA $33           ; Start a 180-update timer.
88:9664  16   8   LDX #$0C
88:9666  16   8   STX $03           ; Select carrier substate $0C with byte X.
88:9668  16   8   SEP #$20          ; Restore byte A.
88:966A   8   8   RTS
```

### 80:D556

Dispatch an enemy by the regular object directory.

```asm
; Source    M   X   Instruction       Interpretation
80:D556   8   8   LDA $0A           ; Read the current enemy selector after the byte-accumulator setup at $D550.
80:D558   8   8   ASL A             ; Double it for 16-bit directory entries.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Enemy $32 indexes $F8F3 plus $64. Effect IDs are resolved through another directory.
```

### 80:FAC1

Enemy $32 dispatch veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:FAC1   8   8   JSL $83CF70       ; The regular actor table word at $80:F957 reaches this call to bank $83.
80:FAC5   8   8   RTS               ; Return to the enemy slot scan after the long return.
```

### 83:CF70

Select the primary state of enemy $32.

```asm
; Source    M   X   Instruction       Interpretation
83:CF70   8   8   LDX $01           ; Read the primary byte as an even byte displacement.
83:CF72   8   8   JMP ($CF75,X)     ; Jump through three program-bank words at $CF75. The first handler starts at $CF7B.
```

### 83:CF7B

Initialize the passenger slot.

```asm
; Source    M   X   Instruction       Interpretation
83:CF7B   8   8   JSL $82827D       ; Common setup selects primary phase two and clears the motion words.
83:CF7F   8   8   LDA #$04
83:CF81   8   8   STA $12           ; Set actor byte +$12 to four.
83:CF83   8   8   STZ $33           ; Clear the mask merged into actor flags.
83:CF85   8   8   STZ $2F           ; Clear the actor byte at +$2F.
83:CF87   8   8   LDA #$02
83:CF89   8   8   STA $26           ; Write two to +$26.
83:CF8B   8   8   LDA #$7F
83:CF8D   8   8   STA $27           ; Set the health byte to $7F.
83:CF8F   8   8   STA $3B           ; Initialize the previous-health snapshot to the same value.
83:CF91   8   8   LDA #$03
83:CF93   8   8   STA $28           ; Set +$28 to three.
83:CF95   8   8   STZ $10           ; Clear local mode flags.
83:CF97   8   8   STZ $32           ; Select the idle recoil handler.
83:CF99   8   8   REP #$20          ; Use word fields for the descriptor and motion parameters.
83:CF9B  16   8   LDA #$CF3B
83:CF9E  16   8   STA $20           ; Store the descriptor offset $CF3B.
83:CFA0  16   8   STZ $36           ; Clear the first recoil word.
83:CFA2  16   8   STZ $38           ; Clear the second word.
83:CFA4  16   8   LDA #$0040
83:CFA7  16   8   STA $1E           ; Set the acceleration word to $0040.
83:CFA9  16   8   SEP #$20          ; Return with byte A.
83:CFAB   8   8   RTL
```

### 83:CFAC

Perform the passenger substate, presentation and weapon scan before testing the flash cooldown.

```asm
; Source    M   X   Instruction       Interpretation
83:CFAC   8   8   LDA $7F8349       ; Read the runtime flag byte for resource $49.
83:CFB0   8   8   ORA $33
83:CFB2   8   8   STA $11           ; Store it combined with the actor mask.
83:CFB4   8   8   LDX $02           ; Use the secondary state as a byte displacement.
83:CFB6   8   8   JSR ($D03C,X)     ; Call the selected movement or encounter routine through program-bank words at $D03C.
83:CFB9   8   8   JSL $8280B4       ; Request ordinary object visibility and submission before the weapon scan.
83:CFBD   8   8   LDA $27
83:CFBF   8   8   AND #$7F          ; Retain the low seven health bits.
83:CFC1   8   8   STA $3B           ; Cache the pre-scan value in this passenger slot.
83:CFC3   8   8   JSL $849B43       ; Scan weapon contact. The following branches distinguish zero, positive and negative returns.
83:CFC7   8   8   BEQ $83:D01D      ; Zero skips flash allocation and goes straight to timer maintenance.
83:CFC9   8   8   BPL $83:CFD6      ; A positive result bypasses the special health rewrite.
83:CFCB   8   8   LDA #$30
83:CFCD   8   8   STA $27           ; A negative result resets this actor health byte to $30.
83:CFCF   8   8   LDA $3B
83:CFD1   8   8   CLC
83:CFD2   8   8   ADC #$30
83:CFD4   8   8   STA $3B           ; Add $30 to the cached pre-scan value on the same path.
83:CFD6   8   8   LDA $1F1D
83:CFD9   8   8   CMP #$1C          ; Test the shared byte at $1F1D against $1C.
83:CFDB   8   8   BNE $83:CFF7      ; Other values go directly to common hit handling.
83:CFDD   8   8   BIT $10           ; Read actor flag bit 6 into V.
83:CFDF   8   8   BVS $83:CFF7      ; A set bit skips the separate one-time sequence at $CFE1..$CFF6, which is outside this review.
```

### 83:D064

Descend before evaluating the attachment timing.

```asm
; Source    M   X   Instruction       Interpretation
83:D064   8   8   LDX $03           ; Read the tertiary state in the passenger slot.
83:D066   8   8   BNE $83:D082      ; Later calls continue with the timer.
83:D068   8   8   INC $03           ; Mark entry setup complete.
83:D06A   8   8   LDA #$02
83:D06C   8   8   JSL $848F07       ; Select the initial passenger pose.
83:D070   8   8   REP #$20          ; Widen A for the movement words.
83:D072  16   8   LDA #$FF80
83:D075  16   8   STA $1C           ; Set upward-positive speed to minus 128 subpixels, a half-pixel descent.
83:D077  16   8   LDA #$0040
83:D07A  16   8   STA $1E           ; Set the acceleration word to $0040.
83:D07C  16   8   SEP #$20          ; Resume byte A.
83:D07E   8   8   LDA #$54
83:D080   8   8   STA $34           ; Start an 84-update countdown.
83:D082   8   8   DEC $34           ; Consume the first update immediately.
83:D084   8   8   BNE $83:D08B      ; While nonzero, proceed straight to movement.
83:D086   8   8   LDA #$02
83:D088   8   8   JSR $86F1         ; Request secondary state two at expiration.
83:D08B   8   8   JSL $82825D       ; Apply vertical movement on the transition update as well.
83:D08F   8   8   RTS
```

### 83:D090

Read the linked attachment timer to drive the seven vertical corrections.

```asm
; Source    M   X   Instruction       Interpretation
83:D090   8   8   LDX $03           ; This substate uses its own entry latch.
83:D092   8   8   BNE $83:D09C      ; Skip initialization on repeated visits.
83:D094   8   8   INC $03           ; Mark setup complete.
83:D096   8   8   STZ $34           ; Start at correction byte zero.
83:D098   8   8   LDA #$07
83:D09A   8   8   STA $35           ; Request seven correction steps.
83:D09C   8   8   REP #$10          ; Use word X for the attachment pointer.
83:D09E   8  16   LDX $0C           ; Follow the word stored at passenger +$0C during creation.
83:D0A0   8  16   LDA $0013,X       ; Read the linked slot timer directly. There is no status, pool or selector check here.
83:D0A3   8  16   CMP #$01          ; Require a timer value of exactly one.
83:D0A5   8  16   SEP #$10          ; Restore byte indexes while retaining Z.
83:D0A7   8   8   BNE $83:D0D9      ; Any other value leaves both correction counters unchanged.
83:D0A9   8   8   REP #$21          ; Select word A and clear carry for the signed correction.
83:D0AB  16   8   STZ $0000         ; Initialize the sign correction word in absolute scratch.
83:D0AE  16   8   LDX $34           ; Load the byte index 0..6 with byte X.
83:D0B0  16   8   LDA $CFF3,X       ; Read a word at DB:$CFF3 plus the byte index. The ordinary actor-bank interpretation is $86, matching the seven signed steps in RoadAttackerArrival.
83:D0B3  16   8   AND #$00FF        ; Mask away the next table byte.
83:D0B6  16   8   BIT #$0080
83:D0B9  16   8   BEQ $83:D0C1      ; A clear sign bit leaves the low byte zero-extended.
83:D0BB  16   8   DEC $0000         ; Set the sign correction word to $FFFF.
83:D0BE  16   8   ORA #$FF00        ; Sign-extend the negative correction.
83:D0C1  16   8   ADC $08           ; Add to the passenger integer Y, with carry still clear from $D0A9.
83:D0C3  16   8   STA $08           ; Commit the 16-bit integer Y sum.
83:D0C5  16   8   SEP #$20          ; Restore byte A without changing the carry from the word addition.
83:D0C7   8   8   LDA $08
83:D0C9   8   8   ADC $0000         ; Add the scratch sign byte and the preceding carry to the low Y byte. In ordinary nonwrapping moves these cancel for a negative offset.
83:D0CC   8   8   STA $08           ; Write only the low Y byte. A wrapped word sum can therefore differ from simple signed addition.
83:D0CE   8   8   INC $34           ; Advance the correction index.
83:D0D0   8   8   DEC $35           ; Consume one of seven corrections.
83:D0D2   8   8   BNE $83:D0D9      ; Stay in this phase until the seventh timer match.
83:D0D4   8   8   LDA #$24
83:D0D6   8   8   JSR $86F1         ; Set secondary state $24 and reset the tertiary latch.
```

### 83:D0D9

Return from the attachment timing step.

```asm
; Source    M   X   Instruction       Interpretation
83:D0D9   8   8   RTS               ; Resume passenger processing whether or not a correction was applied.
```

### 83:86F1

Change passenger secondary state.

```asm
; Source    M   X   Instruction       Interpretation
83:86F1   8   8   STA $02           ; Store the requested even table offset.
83:86F3   8   8   STZ $03           ; Clear the tertiary state so the next phase sees first entry.
83:86F5   8   8   RTS
```

### 83:CFF7

Gate one visual attachment independently of the recoil request.

```asm
; Source    M   X   Instruction       Interpretation
83:CFF7   8   8   LDA #$0E
83:CFF9   8   8   TRB $11           ; Clear bits 1 through 3 of the current actor flags.
83:CFFB   8   8   LDA $1F1B         ; Read the shared hit-side value.
83:CFFE   8   8   STA $3A           ; Keep a copy for the recoil path.
83:D000   8   8   STA $33           ; Use that same value as the owner flag mask.
83:D002   8   8   LDA $3C           ; Read the passenger flash cooldown.
83:D004   8   8   BNE $83:D00F      ; A pending cooldown skips only the allocation request.
83:D006   8   8   LDA #$05
83:D008   8   8   STA $3C           ; Load five before trying to allocate any effect.
83:D00A   8   8   LDA #$0D          ; Pass selector $0D to the attachment routine.
83:D00C   8   8   JSR $CD18         ; Request effect $2C, even if the pool search will fail.
83:D00F   8   8   BIT $10
83:D011   8   8   BVS $83:D019      ; Bit 6 of the actor mode byte bypasses the additional service call.
83:D013   8   8   LDA #$13
83:D015   8   8   JSL $8088A2       ; Call the shared request service on the clear-bit path. Its internals are outside this review.
83:D019   8   8   LDA #$02
83:D01B   8   8   STA $32           ; Select recoil offset two even when no new flash was created.
83:D01D   8   8   LDA $3C           ; Both hit and no-hit paths reach timer maintenance.
83:D01F   8   8   BEQ $83:D023      ; Skip decrement at zero to avoid wraparound.
83:D021   8   8   DEC $3C           ; Decrement on the request update itself, leaving four after a new request.
83:D023   8   8   JSR $CBB2         ; Run the independent recoil dispatcher.
83:D026   8   8   LDA $11
83:D028   8   8   AND #$3F          ; Clear the two high flag bits before merging the current mask.
83:D02A   8   8   ORA $33
83:D02C   8   8   STA $11           ; Store the recombined actor flags.
83:D02E   8   8   LDA $0C2F
83:D031   8   8   LSR A
83:D032   8   8   BCS $83:D038      ; Skip the optional contact service when bit 0 of $0C2F is set.
83:D034   8   8   JSL $849B03       ; Call the common contact service before the final terrain pass.
```

### 83:D038

Finish the passenger update.

```asm
; Source    M   X   Instruction       Interpretation
83:D038   8   8   JML $8491BE       ; Tail-call the terrain service after hit and recoil processing.
```

### 83:CD18

Save the selector before a separate effect allocation.

```asm
; Source    M   X   Instruction       Interpretation
83:CD18   8   8   STA $0000         ; Stage the requested selector in absolute low WRAM.
83:CD1B   8   8   JSL $8282D3       ; Search the 31 effect records at $1928..$1D07, stride $20. Both returns use byte A and word indexes.
```

### 83:CD1F

Initialize the effect header and parent link only.

```asm
; Source    M   X   Instruction       Interpretation
83:CD1F   8  16   BNE $83:CD3E      ; On exhaustion, return without clearing the parent cooldown.
83:CD21   8  16   INC $0000,X       ; Activate the chosen empty effect record.
83:CD24   8  16   LDA #$2C
83:CD26   8  16   STA $000A,X       ; Write effect ID $2C. This uses the effect pool and its own dispatch table.
83:CD29   8  16   LDA $0000         ; Recover the caller-supplied selector from scratch.
83:CD2C   8  16   STA $000B,X       ; Copy the requested selector to the effect parameter.
83:CD2F   8  16   LDA $11
83:CD31   8  16   ORA $33           ; Combine the armor flags with the owner mask.
83:CD33   8  16   STA $0011,X       ; Store that combined byte in the child.
83:CD36   8  16   REP #$20          ; Use word A to capture D.
83:CD38  16  16   TDC               ; Read the owner direct-page address.
83:CD39  16  16   STA $000C,X       ; Save the full owner address. No X or Y field is initialized on this path.
83:CD3C  16  16   SEP #$20          ; Return to byte A.
```

### 83:CD3E

End the effect request.

```asm
; Source    M   X   Instruction       Interpretation
83:CD3E   8  16   SEP #$10          ; Restore byte indexes regardless of allocation outcome.
83:CD40   8   8   RTS
```

### 80:D36B

Dispatch the occupied effect record in the regular scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D36B   8   8   LDA $0A           ; The scan has D on the current $20-byte effect record, with byte registers selected at $D361.
80:D36D   8   8   ASL A             ; Double the effect ID for two-byte entries.
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; Effect $2C uses word $F427 at $F3CF plus $58. The alternate scan at $D396 reads the same table.
```

### 80:F527

Effect $2C dispatch veneer on USA v1.0.

```asm
; Source    M   X   Instruction       Interpretation
80:F527   8   8   JSL $83F9F4       ; Call the attached effect controller. The USA Rev 1 impact notes give a different veneer address.
80:F52B   8   8   RTS               ; Return to the near effect scanner.
```

### 83:F9F4

Initialize the attached effect on its first visit.

```asm
; Source    M   X   Instruction       Interpretation
83:F9F4   8   8   LDA $01           ; Read the effect phase byte, separate from the passenger phase.
83:F9F6   8   8   BNE $83:FA16      ; Nonzero skips initialization and proceeds to the owner copy.
83:F9F8   8   8   INC $01           ; Mark this record initialized.
83:F9FA   8   8   LDA $7F8249
83:F9FE   8   8   STA $18           ; Copy the runtime byte indexed by resource $49.
83:FA00   8   8   LDA $11
83:FA02   8   8   AND #$40          ; Preserve bit 6 of the inherited flags.
83:FA04   8   8   ORA $7F8349       ; Merge the resource flags from $7F:8349.
83:FA08   8   8   STA $11           ; Replace the effect flags.
83:FA0A   8   8   STZ $12           ; Clear effect +$12.
83:FA0C   8   8   LDA #$4F
83:FA0E   8   8   STA $16           ; Select assembly $4F for this effect. The enemy $32 association in the catalog uses $52.
83:FA10   8   8   LDA $0B           ; Read the parameter, $0D on the passenger impact path.
83:FA12   8   8   JML $848F07       ; Tail-call initialization with that selector. There is no owner-coordinate copy or draw request on this first visit.
```

### 83:FA16

Copy integer coordinates before checking terminal status.

```asm
; Source    M   X   Instruction       Interpretation
83:FA16   8   8   REP #$30          ; Use word A and indexes for the slot link and integer coordinates.
83:FA18  16  16   LDX $0C           ; Use the saved parent slot directly. This block has no owner selector or active-byte guard.
83:FA1A  16  16   LDA $0005,X       ; Read current parent integer X.
83:FA1D  16  16   STA $05           ; Replace only integer X, preserving the effect fraction at +$04.
83:FA1F  16  16   LDA $0008,X       ; Read current parent integer Y.
83:FA22  16  16   STA $08           ; Keep the effect fraction at +$07 as well.
83:FA24  16  16   SEP #$30          ; Return to byte A and indexes.
83:FA26   8   8   LDA $0F           ; Read the previously stored playback flags after both coordinate writes.
83:FA28   8   8   BPL $83:FA2E      ; A clear sign bit selects the advance-and-submit path.
83:FA2A   8   8   JML $828398       ; Bit 7 set retires the effect at the slot-only entry, bypassing the parent-byte clear at $82:8394.
```

### 83:FA2E

Advance and submit nonterminal effects.

```asm
; Source    M   X   Instruction       Interpretation
83:FA2E   8   8   JSL $848EEA       ; Advance once after the terminal test.
83:FA32   8   8   JML $8280B4       ; Tail-call the visibility and submission helper without retesting the new flags.
```

## Sources

- `docs/enemies/native/review/X1-Scrap.md`
- `docs/enemies/native/review/X1-ScrapRobo.md`
- `XSharp.Enemies.X1/Enemies/Functional/Scrap.cs`
- `XSharp.Enemies.X1/Roster.cs`
- `XSharp.Tests/X1ScrapReviewTests.cs`
- `tools/parity/x1_vile_poses.py`
- `docs/parity/x1-intro/vile-impact.md`
- `docs/parity/x1-intro/README.md`
- `XSharp.Enemies.X1/Enemies/Functional/RoadAttackerCarrier.cs`
- `XSharp.Enemies.X1/Enemies/Functional/IntroArmorEncounter.cs`
- `XSharp.Enemies.X1/Enemies/Functional/IntroArmorEffects.cs`
- `XSharp.Tests/IntroArmorFlashTests.cs`
- `XSharp.Enemies.X1/Enemies/Functional/RoadAttackerArrival.cs`
- `docs/parity/native-code/x1/x1-proximity.md`
- `docs/parity/native-code/x1/x1-armored-armadillo.md`

## Open questions

- The two reservations are independent. Failed clamp allocation leaves absolute $0000 unwritten by that request, yet successful passenger creation copies it. The eventual scratch value and occurrence in gameplay are unverified. The managed carrier instead creates its passenger before deploying the clamp and stops on passenger failure. RoadAttackerArrival uses local delays in place of the raw link.
- IntroArmorFlash rejects a dead or missing owner. The native copy checks neither owner status nor selector. Whether an owner disappears or its slot is reused during this effect is unknown. The USA Rev 1 impact captures are a different image and do not establish timing here.
- The $86 data-bank assumption for the signed offsets agrees with the pinned bytes and the managed table. The low-byte carry correction can matter at 16-bit Y wrap. No live bank trace, full boss behavior, distinct Scrap mapping, placement or gameplay comparison is claimed.
