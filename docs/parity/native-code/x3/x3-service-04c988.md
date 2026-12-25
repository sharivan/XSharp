# X3 — Ordered headroom probes and jump priority across airborne actions

The X3 USA headroom test at $04:C988 is called directly in ROM (unheadered LoROM offset $024988). It returns carry clear for admission and set for rejection. It probes the current descriptor at center, right, then left, two pixels above its top. The first masked code at least $33 ends sampling, even if it is then exempted as $3F or as $3C with $1FD1 bit 0. Thus a center $3F followed by a solid right edge passes this test. A center $33 followed by $3F fails. Ordinary fall and airborne charge actions can bypass the map test on a latched contact. Charge actions prioritize landing and accepted Up transitions over fresh Jump. The airborne saber continuation runs the gate after release processing even without a fresh Jump. Direct page is the player at $09D8. The callers enter with byte A and indices. The gate widens indices only, calls the status-preserving sampler and explicitly restores byte indices before returning.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player direct page (D=$09D8) | +$03 | 1 | Even charge substate byte. Index $02 selects the active path in either of the two three-word dispatch tables. | `04:98AB`, `04:99F4` |
| Player direct page (D=$09D8) | +$0F | 1 | Animation flags. Each airborne charge landing preserves the low three bits for the new action. | `04:98DB`, `04:9A30` |
| Player direct page (D=$09D8) | +$1A | 2 | Signed Q8 horizontal velocity. Both bytes are cleared before reapplying steering. | `04:98EE`, `04:98F0`, `04:9A43`, `04:9A45`, `04:9B9F`, `04:9BA1` |
| Player direct page (D=$09D8) | +$1C | 2 | Signed Q8 vertical velocity, positive upward. With Jump released the nonnegative branch clears the entire word. A negative high byte retains descent. | `04:98EA`, `04:98EC`, `04:98F7`, `04:9901`, `04:9903`, `04:9A4C`, `04:9BA8`, `04:9BB2`, `04:9BB4` |
| Player direct page (D=$09D8) | +$1F | 1 | Horizontal deceleration byte cleared before the three steering calls. | `04:98F2`, `04:9A47`, `04:9BA3` |
| Player direct page (D=$09D8) | +$20 | 2 | Little-endian pointer read into X for absolute indexing in DB. The four reviewed ten-byte records are spaced by $0A in bank $06. The ordinary and dash pairs $B404/$B418 and $B40E/$B422 have matching head samples. This gate checks no pointer bounds. | `04:C98A`, `04:C9A6`, `04:C9BA` |
| Player direct page (D=$09D8) | +$26 | 1 | Response parameter set to two on the enabled $3E side-contact path. | `04:8556`, `04:995C`, `04:9AB1`, `04:9BD4` |
| Player direct page (D=$09D8) | +$29 | 1 | Signed horizontal sample displacement in pixels. The center or center plus or minus extent is computed modulo 256, then sign-extended by the sampler. The exact-$0E fallback uses zero. | `04:C99B`, `04:C9AF`, `04:C9C3`, `04:A30F`, `04:A31D` |
| Player direct page (D=$09D8) | +$2A | 1 | Signed vertical displacement in pixels shared across all three overhead samples. This is a separate byte from +$29. | `04:C996`, `04:A313`, `04:A321` |
| Player direct page (D=$09D8) | +$2C | 1 | A negative byte in the falling and charge handlers takes the contact-assisted kick path before map headroom. Bit 6 supplies direction. | `04:8529`, `04:852D`, `04:9923`, `04:9927`, `04:9A78`, `04:9A7C` |
| Player direct page (D=$09D8) | +$2D | 1 | Side code $36 suppresses charge-to-slide transfer even with a matching side bit. | `04:998C`, `04:9AE1` |
| Player direct page (D=$09D8) | +$2F | 1 | Cleared on each charge landing before the corresponding grounded request. | `04:98E1`, `04:9A36` |
| Player direct page (D=$09D8) | +$33 | 1 | Selection byte. On saber ceiling contact, values zero and $12 continue after clearing vertical speed, while other values exit to fall. | `04:9B94`, `04:9B98` |
| Player direct page (D=$09D8) | +$37 | 1 | Held input. Bits 0 and 1 select horizontal directions, bit 3 Up and bit 7 Jump. | `04:98FB`, `04:9905`, `04:9984`, `04:9A50`, `04:9A5A`, `04:9AD9`, `04:9BAC` |
| Player direct page (D=$09D8) | +$3B | 1 | Fresh input, with bit 6 for Shot and bit 7 for Jump. The dash checks the shot route before Jump. | `04:8A64`, `04:8A6F`, `04:991D`, `04:9A72` |
| Player direct page (D=$09D8) | +$3C | 1 | A nonzero value after a failed side probe enables ordinary jump setup. The airborne saber path reaches it without checking fresh Jump here. | `04:8564`, `04:996F`, `04:9AC4`, `04:9BE7` |
| Player direct page (D=$09D8) | +$4E | 1 | Set to $2A before an accepted alternate Up transition from either airborne charge action. | `04:9918`, `04:9A6D` |
| Player direct page (D=$09D8) | +$59 | 1 | A nonzero retained request enables the shot service before a fresh dash Jump. | `04:8A60` |
| Player direct page (D=$09D8) | +$5E | 1 | Combined contact flags. Low two bits are side contacts, bit 2 floor and bit 3 ceiling. | `04:8A81`, `04:98D5`, `04:9988`, `04:9A2A`, `04:9ADD`, `04:9B8C` |
| Player direct page (D=$09D8) | +$7E | 1 | The shared exit hook clears bit 0 without disturbing other bits. | `04:9CF9` |
| Player direct page (D=$09D8) | +$81 | 1 | The direct contact shortcut sets this byte to one before a wall kick. | `04:8530`, `04:8532`, `04:992A`, `04:992C`, `04:9A7F`, `04:9A81` |
| Player direct page (D=$09D8) | +$8A | 1 | Nonzero suppresses exceptional $3E and $3F side responses. Charge and fall then allow a kick, while the saber path continues its current action. | `04:8550`, `04:855D`, `04:9956`, `04:9965`, `04:9AAB`, `04:9ABA`, `04:9BCE`, `04:9BDD` |
| Player direct page (D=$09D8) | +$90 | 1 | Three-bit animation phase carried from airborne charge to the corresponding grounded action. | `04:98DF`, `04:9A34` |
| Collision descriptor at DB:(player +$20) | +$05 | 1 | Horizontal center offset in pixels. All four reviewed descriptors use zero. | `04:C998`, `04:C9A8`, `04:C9BC` |
| Collision descriptor at DB:(player +$20) | +$06 | 1 | Vertical center byte. The $B404/$B418 pair encodes -1 and $B40E/$B422 encodes +3. | `04:C98C` |
| Collision descriptor at DB:(player +$20) | +$07 | 1 | Horizontal probe extent, six pixels in each of the four records. The order for these records is 0, +6, -6. | `04:C9AC`, `04:C9C0` |
| Collision descriptor at DB:(player +$20) | +$08 | 1 | Vertical probe extent, 17 pixels for the first pair or 21 for the second. Subtracting it and two from the corresponding center yields -20 pixels in all four records. | `04:C990` |
| Low WRAM mirror | $1FD1 | 1 | Armor inventory. Only bit 0, the helmet flag, is consulted, and only when the first overhead candidate is $3C. | `04:C9D8`, `04:C9DB` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:98B2` | `D5 98` | `04` | `04:98D5` | `04:98AD` | Substate $02 of action $4E. Two-byte little-endian entries at $98B0 with observed displacements $00, $02 and $04. |
| `04:99FB` | `2A 9A` | `04` | `04:9A2A` | `04:99F6` | Substate $02 of action $50. The analogous three-entry table begins at $99F9. |
| `04:C99E` | `53 BE` | `04` | `04:BE53` | `04:C99D` | Center sample in the current program bank. The sampler preserves the calling widths. |
| `04:C9B2` | `53 BE` | `04` | `04:BE53` | `04:C9B1` | Second sample, conditional on a low center code. |
| `04:C9C6` | `53 BE` | `04` | `04:BE53` | `04:C9C5` | Final sample, conditional on two earlier low codes. |
| `04:856C` | `0F A3` | `04` | `04:A30F` | `04:856B` | Ordinary fall material fallback. |
| `04:9911` | `31 9C` | `04` | `04:9C31` | `04:9910` | Action $4E exit service before an admitted Up transition. |
| `04:9A66` | `51 9C` | `04` | `04:9C51` | `04:9A65` | Action $50 uses its own exit service on the same transition. |
| `04:9BDB` | `F7 9C` | `04` | `04:9CF7` | `04:9BDA` | Shared flag clear reached by the special saber contact response. |
| `04:A8C6` | `00 B9` | `04` | `04:B900` | `04:A8C5` | Action $48 request through the common action and substate writer. |
| `04:8538` | `88 C9 04` | encoded | `04:C988` | `04:8537` | Fall path after ruling out latched wall contact. |
| `04:8A76` | `88 C9 04` | encoded | `04:C988` | `04:8A75` | Action $14 jump test before the floor check. |
| `04:9938` | `88 C9 04` | encoded | `04:C988` | `04:9937` | Action $4E headroom check after a fresh Jump. |
| `04:9A8D` | `88 C9 04` | encoded | `04:C988` | `04:9A8C` | Action $50 headroom check after a fresh Jump. |
| `04:9BB7` | `88 C9 04` | encoded | `04:C988` | `04:9BB6` | Airborne saber path after steering and the release clamp. |
| `04:A316` | `4F BE 04` | encoded | `04:BE4F` | `04:A315` | Long-call sampler wrapper for the first exact-$0E test. |
| `04:A324` | `4F BE 04` | encoded | `04:BE4F` | `04:A323` | Same wrapper at the player origin if the first test misses. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:8529

On a fresh fall-state Jump, give latched contact priority over the map.

```asm
; Source    M   X   Instruction       Interpretation
04:8529   8   8   LDA $2C           ; Reached after the edge test at $04:8523 in the fall handler.
04:852B   8   8   BPL $04:8537      ; A clear sign bit requires the normal map headroom check.
04:852D   8   8   AND #$40          ; Otherwise retain only bit 6 in Y as the input to the kick request.
04:852F   8   8   TAY
04:8530   8   8   STZ $81           ; Clear then increment +$81 to one.
04:8532   8   8   INC $81
04:8534   8   8   JMP $A77D         ; Request a wall kick without calling $C988 or $CA52.
```

### 04:8537

Use headroom before the ordinary side probe.

```asm
; Source    M   X   Instruction       Interpretation
04:8537   8   8   JSL $04C988       ; A direct long call enters the ROM gate with byte registers.
04:853B   8   8   BCS $04:8573      ; Blocked headroom resumes the ordinary wall-slide checks. It bypasses both the side probe and the +$3C fallback.
04:853D   8   8   JSL $04CA52       ; Probe for side contact only after a clear result.
04:8541   8   8   BCC $04:8564      ; No admitted side reaches the +$3C test.
04:8543   8   8   CMP #$3E
04:8545   8   8   BEQ $04:8550      ; Handle side result $3E separately from the overhead material.
04:8547   8   8   CMP #$3F
04:8549   8   8   BEQ $04:855D      ; Side result $3F also has a special branch.
04:854B   8   8   BVC $04:854D      ; The relative displacement is zero. Both overflow outcomes reach the same instruction.
04:854D   8   8   JMP $A77D         ; Use the side direction in Y to request a kick.
```

### 04:8550

Resolve a $3E side result during ordinary fall.

```asm
; Source    M   X   Instruction       Interpretation
04:8550   8   8   LDA $8A
04:8552   8   8   BNE $04:854D      ; Nonzero +$8A routes back to the kick request.
04:8554   8   8   LDA #$02
04:8556   8   8   STA $26           ; Select response two.
04:8558   8   8   JSL $04D06F       ; Call the damage handler, then return from this action.
04:855C   8   8   RTS
```

### 04:855D

Resolve a $3F side result during ordinary fall.

```asm
; Source    M   X   Instruction       Interpretation
04:855D   8   8   LDA $8A
04:855F   8   8   BNE $04:854D      ; Nonzero +$8A again permits the kick route.
04:8561   8   8   JMP $A85D         ; The other path requests action $0C.
```

### 04:8564

Use the fallback jump only after a failed side probe.

```asm
; Source    M   X   Instruction       Interpretation
04:8564   8   8   LDA $3C
04:8566   8   8   BEQ $04:856B      ; A zero +$3C leads to two exact material checks.
04:8568   8   8   JMP $A6FE         ; Nonzero +$3C transfers to normal jump setup.
```

### 04:856B

Allow a separate action when a material sample equals $0E.

```asm
; Source    M   X   Instruction       Interpretation
04:856B   8   8   JSR $A30F         ; Check Y+16 then Y+0, both at the player X coordinate.
04:856E   8   8   BNE $04:8573      ; A mismatch continues at the ordinary wall-slide checks.
04:8570   8   8   JMP $A8C1         ; A match selects action $48.
```

### 04:8A60

In action $14, handle the shot path before fresh Jump.

```asm
; Source    M   X   Instruction       Interpretation
04:8A60   8   8   LDA $59
04:8A62   8   8   BNE $04:8A6A      ; A retained request enters shot handling without needing a fresh Shot edge.
04:8A64   8   8   LDA $3B
04:8A66   8   8   BIT #$40
04:8A68   8   8   BEQ $04:8A6F      ; With no retained request, skip the call unless fresh Shot is set.
04:8A6A   8   8   LDA #$16
04:8A6C   8   8   JSR $A32F         ; Pass dash selector $16 to the shot service.
04:8A6F   8   8   LDA $3B
04:8A71   8   8   BIT #$80          ; Test the fresh Jump edge after the shot service returns.
04:8A73   8   8   BEQ $04:8A81      ; No Jump proceeds to the floor check.
04:8A75   8   8   JSL $04C988       ; The headroom test runs before restoring the ordinary descriptor. Initialization installed the dash descriptor at $04:8A54.
04:8A79   8   8   BCS $04:8A81      ; Rejected headroom proceeds to the same floor check as an absent edge.
04:8A7B   8   8   JSR $B645         ; Only on admission, restore the ordinary descriptor first. The selector returns with byte A.
04:8A7E   8   8   JMP $A6FE         ; Transfer to jump setup before reading the floor bit.
```

### 04:8A81

Check floor support only after no admitted dash jump.

```asm
; Source    M   X   Instruction       Interpretation
04:8A81   8   8   LDA $5E
04:8A83   8   8   BIT #$04          ; Combined contact bit 2 denotes the floor.
04:8A85   8   8   BNE $04:8A8D      ; Supported dashes continue into their forward obstruction checks.
04:8A87   8   8   JSR $B645         ; Restore the ordinary descriptor when losing the floor.
04:8A8A   8   8   JMP $A75B         ; Request action $08 for falling.
```

### 04:98AB

Locate action $4E continued airborne firing.

```asm
; Source    M   X   Instruction       Interpretation
04:98AB   8   8   LDX $03           ; Use the even substate byte after the action-specific input prelude.
04:98AD   8   8   JMP ($98B0,X)     ; Index the bank-$04 word table at $98B0. The active displacement $02 selects $98D5.
```

### 04:98D5

Action $4E. Land before testing airborne controls.

```asm
; Source    M   X   Instruction       Interpretation
04:98D5   8   8   LDA $5E
04:98D7   8   8   BIT #$04          ; Test the floor bit first.
04:98D9   8   8   BEQ $04:98E6      ; When absent, keep A unchanged for the ceiling test.
04:98DB   8   8   LDA $0F
04:98DD   8   8   AND #$07          ; Keep the low three animation marker bits.
04:98DF   8   8   STA $90           ; Save this subphase for the grounded transition.
04:98E1   8   8   STZ $2F           ; Clear +$2F before requesting the grounded action.
04:98E3   8   8   JMP $A873         ; Enter grounded charge action $4A without checking fresh Jump.
```

### 04:98E6

Action $4E. Apply release and test held Up before a fresh Jump.

```asm
; Source    M   X   Instruction       Interpretation
04:98E6   8   8   BIT #$08          ; A still holds the combined contact bits from the floor test.
04:98E8   8   8   BEQ $04:98EE      ; No ceiling bypasses the vertical speed reset.
04:98EA   8   8   STZ $1C           ; Zero both vertical velocity bytes on ceiling contact.
04:98EC   8   8   STZ $1D
04:98EE   8   8   STZ $1A           ; Reset horizontal velocity and +$1F before reading direction.
04:98F0   8   8   STZ $1B
04:98F2   8   8   STZ $1F
04:98F4   8   8   JSR $AFA6         ; Reapply steering through the status-preserving helper.
04:98F7   8   8   LDA $1D
04:98F9   8   8   BMI $04:9905      ; A negative velocity high byte skips the release clamp.
04:98FB   8   8   LDA $37
04:98FD   8   8   BIT #$80          ; Test held Jump, separately from the fresh edge below.
04:98FF   8   8   BNE $04:9905      ; Held Jump keeps the nonnegative vertical velocity.
04:9901   8   8   STZ $1C           ; On release, clear both vertical velocity bytes.
04:9903   8   8   STZ $1D
04:9905   8   8   LDA $37
04:9907   8   8   BIT #$08          ; Held Up has priority over the later fresh Jump check.
04:9909   8   8   BEQ $04:991D      ; Skip the vertical transition service when Up is absent.
04:990B   8   8   JSR $B723         ; Test the vertical transition. Its comparison status survives the service return.
04:990E   8   8   BNE $04:991D      ; A failed match continues to fresh Jump.
04:9910   8   8   JSR $9C31         ; Call $9C31 for this charge path before taking the Up exit.
04:9913   8   8   JSR $9CF7         ; Clear bit 0 of +$7E.
04:9916   8   8   LDA #$2A
04:9918   8   8   STA $4E           ; Write $2A into +$4E for the alternate action.
04:991A   8   8   JMP $A89D         ; Exit via the action $24 request.
```

### 04:991D

Action $4E. Prefer latched wall contact over map checks.

```asm
; Source    M   X   Instruction       Interpretation
04:991D   8   8   LDA $3B
04:991F   8   8   BIT #$80          ; Read the fresh Jump bit only after the preceding Up opportunity.
04:9921   8   8   BEQ $04:9984      ; An absent edge reaches the slide eligibility test.
04:9923   8   8   LDA $2C
04:9925   8   8   BPL $04:9937      ; Without the sign flag in +$2C, test map headroom instead.
04:9927   8   8   AND #$40          ; Use bit 6 of the latched contact as the incoming side in Y.
04:9929   8   8   TAY
04:992A   8   8   STZ $81           ; Set +$81 to one via a clear and increment.
04:992C   8   8   INC $81
04:992E   8   8   JSR $9C31         ; Call the action-specific helper $9C31.
04:9931   8   8   JSR $9CF7         ; Clear bit 0 of +$7E before leaving.
04:9934   8   8   JMP $A77D         ; Request a kick without map headroom or side sampling.
```

### 04:9937

Action $4E. Apply the ordered map test before probing a side.

```asm
; Source    M   X   Instruction       Interpretation
04:9937   8   8   JSL $04C988       ; Test overhead material with byte A and indices on entry.
04:993B   8   8   BCS $04:9984      ; A rejection skips the side probe and every fallback Jump, but still allows the slide check.
04:993D   8   8   JSL $04CA52       ; Use the side probe after a clear headroom result.
04:9941   8   8   BCC $04:996F      ; No admitted side reaches the +$3C fallback.
04:9943   8   8   CMP #$3E
04:9945   8   8   BEQ $04:9956      ; Handle side code $3E separately.
04:9947   8   8   CMP #$3F
04:9949   8   8   BEQ $04:9965      ; Handle side code $3F separately.
04:994B   8   8   BVC $04:994D      ; Zero branch displacement makes both overflow outcomes equivalent.
04:994D   8   8   JSR $9C31         ; Use $9C31 on the ordinary kick path.
04:9950   8   8   JSR $9CF7         ; Clear +$7E bit 0.
04:9953   8   8   JMP $A77D         ; Request a wall kick.
```

### 04:9956

Action $4E. Resolve a $3E side response.

```asm
; Source    M   X   Instruction       Interpretation
04:9956   8   8   LDA $8A
04:9958   8   8   BNE $04:994D      ; Nonzero +$8A redirects to the ordinary kick path.
04:995A   8   8   LDA #$02
04:995C   8   8   STA $26           ; Write response value two.
04:995E   8   8   JSL $04D06F       ; Call the damage routine.
04:9962   8   8   JMP $9CF7         ; Clear the shared bit on return, then leave.
```

### 04:9965

Action $4E. Resolve a $3F side response.

```asm
; Source    M   X   Instruction       Interpretation
04:9965   8   8   LDA $8A
04:9967   8   8   BNE $04:994D      ; Nonzero +$8A again redirects to the kick path.
04:9969   8   8   JSR $9CF7         ; Clear the shared flag before the alternate response.
04:996C   8   8   JMP $A85D         ; Request action $0C.
```

### 04:996F

Action $4E. Allow the no-side jump fallback.

```asm
; Source    M   X   Instruction       Interpretation
04:996F   8   8   LDA $3C
04:9971   8   8   BEQ $04:9979      ; Zero +$3C moves to a two-point material check.
04:9973   8   8   JSR $9CF7         ; Clear the shared bit when accepting the fallback.
04:9976   8   8   JMP $A6FE         ; Transfer to normal jump setup.
```

### 04:9979

Action $4E. Check for a separate material exit.

```asm
; Source    M   X   Instruction       Interpretation
04:9979   8   8   JSR $A30F         ; Test for exact material $0E at two vertical offsets.
04:997C   8   8   BNE $04:9984      ; No match resumes the slide eligibility test.
04:997E   8   8   JSR $9CF7         ; Clear the shared bit on a match.
04:9981   8   8   JMP $A8C1         ; Request action $48.
```

### 04:9984

Action $4E. Test wall sliding after an absent or rejected jump.

```asm
; Source    M   X   Instruction       Interpretation
04:9984   8   8   LDA $37
04:9986   8   8   AND #$03          ; Isolate held horizontal directions.
04:9988   8   8   BIT $5E           ; Check overlap with the combined side contacts.
04:998A   8   8   BEQ $04:999B      ; No overlap continues the existing charge action.
04:998C   8   8   LDA $2D
04:998E   8   8   CMP #$36          ; Side code $36 excludes a slide.
04:9990   8   8   BEQ $04:999B      ; On that exclusion, continue the current charge action.
04:9992   8   8   JSR $9C31         ; Use $9C31 before a supported slide exit.
04:9995   8   8   JSR $9CF7         ; Clear the shared airborne flag.
04:9998   8   8   JMP $A78D         ; Request slide action $12.
```

### 04:99F4

Locate action $50 continued airborne firing.

```asm
; Source    M   X   Instruction       Interpretation
04:99F4   8   8   LDX $03           ; Use the corresponding even substate byte for the second airborne path.
04:99F6   8   8   JMP ($99F9,X)     ; Index the bank-$04 word table at $99F9. The active displacement $02 selects $9A2A.
```

### 04:9A2A

Action $50. Land before testing airborne controls.

```asm
; Source    M   X   Instruction       Interpretation
04:9A2A   8   8   LDA $5E
04:9A2C   8   8   BIT #$04          ; Test the floor bit first.
04:9A2E   8   8   BEQ $04:9A3B      ; When absent, keep A unchanged for the ceiling test.
04:9A30   8   8   LDA $0F
04:9A32   8   8   AND #$07          ; Keep the low three animation marker bits.
04:9A34   8   8   STA $90           ; Save this subphase for the grounded transition.
04:9A36   8   8   STZ $2F           ; Clear +$2F before requesting the grounded action.
04:9A38   8   8   JMP $A87A         ; Enter grounded charge action $4C without checking fresh Jump.
```

### 04:9A3B

Action $50. Apply release and test held Up before a fresh Jump.

```asm
; Source    M   X   Instruction       Interpretation
04:9A3B   8   8   BIT #$08          ; A still holds the combined contact bits from the floor test.
04:9A3D   8   8   BEQ $04:9A43      ; No ceiling bypasses the vertical speed reset.
04:9A3F   8   8   STZ $1C           ; Zero both vertical velocity bytes on ceiling contact.
04:9A41   8   8   STZ $1D
04:9A43   8   8   STZ $1A           ; Reset horizontal velocity and +$1F before reading direction.
04:9A45   8   8   STZ $1B
04:9A47   8   8   STZ $1F
04:9A49   8   8   JSR $AFA6         ; Reapply steering through the status-preserving helper.
04:9A4C   8   8   LDA $1D
04:9A4E   8   8   BMI $04:9A5A      ; A negative velocity high byte skips the release clamp.
04:9A50   8   8   LDA $37
04:9A52   8   8   BIT #$80          ; Test held Jump, separately from the fresh edge below.
04:9A54   8   8   BNE $04:9A5A      ; Held Jump keeps the nonnegative vertical velocity.
04:9A56   8   8   STZ $1C           ; On release, clear both vertical velocity bytes.
04:9A58   8   8   STZ $1D
04:9A5A   8   8   LDA $37
04:9A5C   8   8   BIT #$08          ; Held Up has priority over the later fresh Jump check.
04:9A5E   8   8   BEQ $04:9A72      ; Skip the vertical transition service when Up is absent.
04:9A60   8   8   JSR $B723         ; Test the vertical transition. Its comparison status survives the service return.
04:9A63   8   8   BNE $04:9A72      ; A failed match continues to fresh Jump.
04:9A65   8   8   JSR $9C51         ; Call $9C51 for this charge path before taking the Up exit.
04:9A68   8   8   JSR $9CF7         ; Clear bit 0 of +$7E.
04:9A6B   8   8   LDA #$2A
04:9A6D   8   8   STA $4E           ; Write $2A into +$4E for the alternate action.
04:9A6F   8   8   JMP $A89D         ; Exit via the action $24 request.
```

### 04:9A72

Action $50. Prefer latched wall contact over map checks.

```asm
; Source    M   X   Instruction       Interpretation
04:9A72   8   8   LDA $3B
04:9A74   8   8   BIT #$80          ; Read the fresh Jump bit only after the preceding Up opportunity.
04:9A76   8   8   BEQ $04:9AD9      ; An absent edge reaches the slide eligibility test.
04:9A78   8   8   LDA $2C
04:9A7A   8   8   BPL $04:9A8C      ; Without the sign flag in +$2C, test map headroom instead.
04:9A7C   8   8   AND #$40          ; Use bit 6 of the latched contact as the incoming side in Y.
04:9A7E   8   8   TAY
04:9A7F   8   8   STZ $81           ; Set +$81 to one via a clear and increment.
04:9A81   8   8   INC $81
04:9A83   8   8   JSR $9C51         ; Call the action-specific helper $9C51.
04:9A86   8   8   JSR $9CF7         ; Clear bit 0 of +$7E before leaving.
04:9A89   8   8   JMP $A77D         ; Request a kick without map headroom or side sampling.
```

### 04:9A8C

Action $50. Apply the ordered map test before probing a side.

```asm
; Source    M   X   Instruction       Interpretation
04:9A8C   8   8   JSL $04C988       ; Test overhead material with byte A and indices on entry.
04:9A90   8   8   BCS $04:9AD9      ; A rejection skips the side probe and every fallback Jump, but still allows the slide check.
04:9A92   8   8   JSL $04CA52       ; Use the side probe after a clear headroom result.
04:9A96   8   8   BCC $04:9AC4      ; No admitted side reaches the +$3C fallback.
04:9A98   8   8   CMP #$3E
04:9A9A   8   8   BEQ $04:9AAB      ; Handle side code $3E separately.
04:9A9C   8   8   CMP #$3F
04:9A9E   8   8   BEQ $04:9ABA      ; Handle side code $3F separately.
04:9AA0   8   8   BVC $04:9AA2      ; Zero branch displacement makes both overflow outcomes equivalent.
04:9AA2   8   8   JSR $9C51         ; Use $9C51 on the ordinary kick path.
04:9AA5   8   8   JSR $9CF7         ; Clear +$7E bit 0.
04:9AA8   8   8   JMP $A77D         ; Request a wall kick.
```

### 04:9AAB

Action $50. Resolve a $3E side response.

```asm
; Source    M   X   Instruction       Interpretation
04:9AAB   8   8   LDA $8A
04:9AAD   8   8   BNE $04:9AA2      ; Nonzero +$8A redirects to the ordinary kick path.
04:9AAF   8   8   LDA #$02
04:9AB1   8   8   STA $26           ; Write response value two.
04:9AB3   8   8   JSL $04D06F       ; Call the damage routine.
04:9AB7   8   8   JMP $9CF7         ; Clear the shared bit on return, then leave.
```

### 04:9ABA

Action $50. Resolve a $3F side response.

```asm
; Source    M   X   Instruction       Interpretation
04:9ABA   8   8   LDA $8A
04:9ABC   8   8   BNE $04:9AA2      ; Nonzero +$8A again redirects to the kick path.
04:9ABE   8   8   JSR $9CF7         ; Clear the shared flag before the alternate response.
04:9AC1   8   8   JMP $A85D         ; Request action $0C.
```

### 04:9AC4

Action $50. Allow the no-side jump fallback.

```asm
; Source    M   X   Instruction       Interpretation
04:9AC4   8   8   LDA $3C
04:9AC6   8   8   BEQ $04:9ACE      ; Zero +$3C moves to a two-point material check.
04:9AC8   8   8   JSR $9CF7         ; Clear the shared bit when accepting the fallback.
04:9ACB   8   8   JMP $A6FE         ; Transfer to normal jump setup.
```

### 04:9ACE

Action $50. Check for a separate material exit.

```asm
; Source    M   X   Instruction       Interpretation
04:9ACE   8   8   JSR $A30F         ; Test for exact material $0E at two vertical offsets.
04:9AD1   8   8   BNE $04:9AD9      ; No match resumes the slide eligibility test.
04:9AD3   8   8   JSR $9CF7         ; Clear the shared bit on a match.
04:9AD6   8   8   JMP $A8C1         ; Request action $48.
```

### 04:9AD9

Action $50. Test wall sliding after an absent or rejected jump.

```asm
; Source    M   X   Instruction       Interpretation
04:9AD9   8   8   LDA $37
04:9ADB   8   8   AND #$03          ; Isolate held horizontal directions.
04:9ADD   8   8   BIT $5E           ; Check overlap with the combined side contacts.
04:9ADF   8   8   BEQ $04:9AF0      ; No overlap continues the existing charge action.
04:9AE1   8   8   LDA $2D
04:9AE3   8   8   CMP #$36          ; Side code $36 excludes a slide.
04:9AE5   8   8   BEQ $04:9AF0      ; On that exclusion, continue the current charge action.
04:9AE7   8   8   JSR $9C51         ; Use $9C51 before a supported slide exit.
04:9AEA   8   8   JSR $9CF7         ; Clear the shared airborne flag.
04:9AED   8   8   JMP $A78D         ; Request slide action $12.
```

### 04:9B8C

Continue airborne saber action $5E after the floor test.

```asm
; Source    M   X   Instruction       Interpretation
04:9B8C   8   8   BIT #$08          ; The no-floor branch at $9B74 preserves A from +$5E. Test ceiling bit 3 immediately.
04:9B8E   8   8   BEQ $04:9B9F      ; With no ceiling, proceed directly to steering.
04:9B90   8   8   STZ $1C           ; Clear both vertical velocity bytes on ceiling contact.
04:9B92   8   8   STZ $1D
04:9B94   8   8   LDA $33
04:9B96   8   8   BEQ $04:9B9F      ; Selection zero still continues after the speed reset.
04:9B98   8   8   CMP #$12
04:9B9A   8   8   BEQ $04:9B9F      ; Selection $12 also continues.
04:9B9C   8   8   JMP $A75B         ; Other selections transfer to the fall action.
```

### 04:9B9F

Reapply steering and cancel upward motion on release.

```asm
; Source    M   X   Instruction       Interpretation
04:9B9F   8   8   STZ $1A           ; Clear both horizontal velocity bytes and +$1F before steering.
04:9BA1   8   8   STZ $1B
04:9BA3   8   8   STZ $1F
04:9BA5   8   8   JSR $AFA6         ; The steering helper restores the incoming status on return.
04:9BA8   8   8   LDA $1D
04:9BAA   8   8   BMI $04:9BB6      ; A negative velocity high byte denotes descent, so skip the release clamp.
04:9BAC   8   8   LDA $37
04:9BAE   8   8   BIT #$80          ; Use held Jump here. This continuation does not require a fresh edge before calling the map test.
04:9BB0   8   8   BNE $04:9BB6      ; Keep a nonnegative velocity when held.
04:9BB2   8   8   STZ $1C           ; Otherwise zero the whole upward velocity before probing.
04:9BB4   8   8   STZ $1D
```

### 04:9BB6

Test headroom and exceptional side results without the usual kick path.

```asm
; Source    M   X   Instruction       Interpretation
04:9BB6   8   8   JSL $04C988       ; Both release outcomes reach this call. There is no intervening test of +$3B or +$2C.
04:9BBA   8   8   BCS $04:9BEE      ; Blocked headroom goes to the saber continuation at $9BEE.
04:9BBC   8   8   JSL $04CA52       ; Probe the side after headroom succeeds.
04:9BC0   8   8   BCC $04:9BE7      ; No admitted side checks +$3C.
04:9BC2   8   8   CMP #$3E
04:9BC4   8   8   BEQ $04:9BCE      ; Only $3E and $3F select the following exceptional side handlers.
04:9BC6   8   8   CMP #$3F
04:9BC8   8   8   BEQ $04:9BDD      ; Route the $3F case separately.
04:9BCA   8   8   BRA $04:9BEE      ; Other admitted sides continue the saber action without requesting a kick.
```

### 04:9BCC

Bypass exceptional saber contact responses.

```asm
; Source    M   X   Instruction       Interpretation
04:9BCC   8   8   BRA $04:9BEE      ; Both nonzero +$8A cases branch here to rejoin the continuation at $9BEE.
```

### 04:9BCE

Handle saber contact $3E.

```asm
; Source    M   X   Instruction       Interpretation
04:9BCE   8   8   LDA $8A
04:9BD0   8   8   BNE $04:9BCC      ; Nonzero +$8A suppresses the response.
04:9BD2   8   8   LDA #$02
04:9BD4   8   8   STA $26           ; Select response two.
04:9BD6   8   8   JSL $04D06F       ; Invoke the damage handler.
04:9BDA   8   8   JMP $9CF7         ; Tail-call the common +$7E bit reset.
```

### 04:9BDD

Handle saber contact $3F.

```asm
; Source    M   X   Instruction       Interpretation
04:9BDD   8   8   LDA $8A
04:9BDF   8   8   BNE $04:9BCC      ; Nonzero +$8A suppresses this response too.
04:9BE1   8   8   JSR $9CF7         ; Clear +$7E bit 0.
04:9BE4   8   8   JMP $A85D         ; Request action $0C.
```

### 04:9BE7

Test the saber no-side fallback.

```asm
; Source    M   X   Instruction       Interpretation
04:9BE7   8   8   LDA $3C
04:9BE9   8   8   BEQ $04:9BEE      ; Zero +$3C returns to the normal continuation without the $0E probes used by fall and charge.
04:9BEB   8   8   JMP $A6FE         ; Nonzero +$3C requests normal jump setup.
```

### 04:9CF7

Clear the shared airborne flag on selected exits.

```asm
; Source    M   X   Instruction       Interpretation
04:9CF7   8   8   LDA #$01          ; Load mask one in byte mode.
04:9CF9   8   8   TRB $7E           ; Clear bit 0 of +$7E while keeping its other flags.
04:9CFB   8   8   RTS
```

### 04:A30F

Check the exact material below and then at the player origin.

```asm
; Source    M   X   Instruction       Interpretation
04:A30F   8   8   STZ $29           ; Use zero horizontal offset rather than a side or descriptor-relative endpoint.
04:A311   8   8   LDA #$10
04:A313   8   8   STA $2A           ; Set vertical offset to positive 16 pixels.
04:A315   8   8   JSL $04BE4F       ; Use the long-call wrapper of the same sampler that supplied the headroom test.
04:A319   8   8   CMP #$0E          ; Compare the entire returned byte against $0E. No six-bit mask is applied here.
04:A31B   8   8   BEQ $04:A329      ; A first match returns immediately with Z set.
04:A31D   8   8   STZ $29           ; Prepare a second sample with both offsets zero.
04:A31F   8   8   LDA #$00
04:A321   8   8   STA $2A
04:A323   8   8   JSL $04BE4F       ; Sample at the player position.
04:A327   8   8   CMP #$0E          ; Return the comparison flags from this second sample.
04:A329   8   8   RTS
```

### 04:A8C1

Request the separate material-dependent action.

```asm
; Source    M   X   Instruction       Interpretation
04:A8C1   8   8   SEP #$30          ; Normalize both widths to eight bits.
04:A8C3   8   8   LDA #$48          ; Select action $48.
04:A8C5   8   8   JMP $B900         ; Tail-call the common action writer which clears the substate.
```

### 04:C988

Build the first sample and test the center column.

```asm
; Source    M   X   Instruction       Interpretation
04:C988   8   8   REP #$10          ; The caller has M=8. Widen X and Y to index the full descriptor pointer.
04:C98A   8  16   LDX $20           ; Read the player descriptor word. Absolute indexed loads use DB, with $06 for the reviewed records.
04:C98C   8  16   LDA $0006,X       ; Load the descriptor Y center displacement as a byte.
04:C98F   8  16   SEC
04:C990   8  16   SBC $0008,X       ; Subtract the vertical extent, keeping the low byte.
04:C993   8  16   SEC               ; Set carry again so the second subtraction is exactly two even if the first borrowed.
04:C994   8  16   SBC #$02
04:C996   8  16   STA $2A           ; Store centerY minus extentY minus two. The sampler sign-extends this byte relative to player Y.
04:C998   8  16   LDA $0005,X
04:C99B   8  16   STA $29           ; Use the descriptor center displacement for the first X sample.
04:C99D   8  16   JSR $BE53         ; The near sampler preserves status, X and D. Its path at $BE69 sign-extends +$29 and +$2A and adds them to the player integer coordinates.
04:C9A0   8  16   AND #$3F          ; Discard the two upper bits of the returned map code.
04:C9A2   8  16   CMP #$33
04:C9A4   8  16   BCS $04:C9CC      ; The first unsigned code at least $33 ends sampling before any exception test.
```

### 04:C9A6

Probe the right endpoint only if the center was below threshold.

```asm
; Source    M   X   Instruction       Interpretation
04:C9A6   8  16   LDX $20           ; Reload the same descriptor. Y remains at the first probe height.
04:C9A8   8  16   LDA $0005,X
04:C9AB   8  16   CLC
04:C9AC   8  16   ADC $0007,X       ; Add the horizontal extent to the descriptor X center.
04:C9AF   8  16   STA $29           ; Store the byte offset for the right endpoint.
04:C9B1   8  16   JSR $BE53         ; Sample with byte A and 16-bit indices as above.
04:C9B4   8  16   AND #$3F
04:C9B6   8  16   CMP #$33
04:C9B8   8  16   BCS $04:C9CC      ; A masked code at least $33 skips the left endpoint, including a later-exempted code.
```

### 04:C9BA

Probe the left endpoint last.

```asm
; Source    M   X   Instruction       Interpretation
04:C9BA   8  16   LDX $20           ; Use the same descriptor word a third time.
04:C9BC   8  16   LDA $0005,X
04:C9BF   8  16   SEC
04:C9C0   8  16   SBC $0007,X       ; Subtract horizontal extent from center X with no incoming borrow.
04:C9C3   8  16   STA $29           ; Replace the horizontal sample offset only.
04:C9C5   8  16   JSR $BE53         ; Sample that point. The final comparison supplies carry even on the clear path.
04:C9C8   8  16   AND #$3F
04:C9CA   8  16   CMP #$33          ; Unsigned threshold on the low six bits. No additional samples remain.
```

### 04:C9CC

Return the decision for the first candidate or the final low code.

```asm
; Source    M   X   Instruction       Interpretation
04:C9CC   8  16   SEP #$10          ; Restore byte indices while preserving the comparison carry. A stayed byte-sized throughout.
04:C9CE   8   8   BCC $04:C9E2      ; A final result below $33 reaches the RTL at $C9E2 with carry already clear.
04:C9D0   8   8   CMP #$3F
04:C9D2   8   8   BEQ $04:C9DF      ; Masked $3F always takes the explicit clear-carry exit.
04:C9D4   8   8   CMP #$3C
04:C9D6   8   8   BNE $04:C9E1      ; Reject every other candidate except $3C.
04:C9D8   8   8   LDA $1FD1         ; For $3C alone, replace A with the armor byte. Callers use carry for the decision.
04:C9DB   8   8   BIT #$01          ; Test the X3 helmet flag in bit 0, independent of the other equipment bits.
04:C9DD   8   8   BEQ $04:C9E1      ; Without the flag, reject. With it, fall through to success.
04:C9DF   8   8   CLC               ; Clear carry without sampling any skipped endpoint.
04:C9E0   8   8   RTL
```

### 04:C9E1

Reject disallowed material or return the earlier clear comparison.

```asm
; Source    M   X   Instruction       Interpretation
04:C9E1   8   8   SEC               ; This explicit set-carry instruction runs only for a blocked candidate.
04:C9E2   8   8   RTL               ; Also entered directly on a below-threshold final sample, bypassing SEC.
```

## Sources

- `docs/parity/native-code/x3/x3-player-states.md`
- `docs/parity/native-code/x3/x3-wall-contact.md`
- `docs/parity/native-code/x3/x3-air-dash.md`
- `docs/parity/native-code/x3/x3-z-saber.md`
- `docs/development/player-armors.md`
- `tools/parity/extract_armor_source.py`
- `XSharp/Engine/Entities/Player.cs`

## Open questions

- Static control flow only. The repository documents prior hooks at $04:C988 and $04:A6FE. No new emulator capture, runtime test or evidence of a reachable mixed-material corner is supplied here.
- Player.HasWallJumpHeadroom in XSharp/Engine/Entities/Player.cs recognizes the solid-object bypass. It explicitly exempts breakable headroom for the X1 helmet and combines three per-point checks. X3 tests $1FD1 bit 0 on code $3C and stops at the first code at least $33, even when that code admits the jump. Exercise $3F then $33 and helmet-enabled $3C then $33 as separate ordered cases. The frequency and gameplay effect of either difference remain unmeasured.
- The descriptor examples assume the player data bank $06. The other routines supply descriptor selection, map addressing, side-contact classification and shot state cleanup. This note does not resolve all producers of +$3C, +$8A or the precise meaning of action $48.
- The three earlier grounded callers at $04:8319, $04:83AD and $04:8416 and the active kick caller at $04:88F5 are in the related player and wall notes. Idle and walk startup transfer to jump setup on clear carry. Sustained walk calls setup and enters the jump handler immediately. Active kick instead proceeds to a side probe.
