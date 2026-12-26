# X2 — Type 3 actor $0F player displacement, channel response and two launch profiles

X2 USA SHA1 637079014421563283CDED6AEAA0604597B2E33C. Type 3 selector $0F reaches $01:B8EF through the normal body directory. The low seven subtype bits directly index two words. Index zero can move the player by eight pixels per update. Index two services channel 1 or 2 of $1F5B according to the sign of the original subtype. A nonzero $1F5A takes both forms out of normal contact processing. They use distinct launch velocities, acceleration, bounce and visibility tests. None of the 550 supplied type 3 placements selects $0F. The code identifies possible behavior if instantiated. A live instance, actor name, stage association and intended visual effect remain unconfirmed. XSharp comparisons should preserve the final push addition even on cancellation and account for a consumed random value on a deferred launch.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 record in D | +$00 | 1 | Nonzero enables routine dispatch. The allocator checks a full word here, including primary state. | `80:D1C9`, `00:DAEA` |
| Type 3 record in D | +$01 | 1 | Byte offsets 0, 2 and 4 for setup, normal processing and launch. No local transition back to normal processing appears. | `01:B8FB`, `01:B908`, `01:B92C`, `01:BA68`, `01:BA75`, `01:BA99` |
| Type 3 record in D | +$02 | 1 | Normal action offset 0 or 2. Repurposed during launch as waiting 0, accelerated flight 2 or final flight 4. | `01:B92E`, `01:B954`, `01:B956`, `01:B9A1`, `01:B9E2`, `01:BA3D`, `01:BA9B`, `01:BAC0`, `01:BAEA`, `01:BAF3`, `01:BB34`, `01:BB8F` |
| Type 3 record in D | +$03 | 1 | First form push latch. A nonzero value bypasses setup. The initialization routine does not clear it. | `01:B963`, `01:B967`, `01:B992` |
| Type 3 record in D | +$04 | 3 | Horizontal position with fraction at +$04, integer at +$05. The second form zeros the fraction on active updates that start with no motion budget. | `80:D213`, `01:B9BE`, `01:BAAF`, `01:BB10` |
| Type 3 record in D | +$07 | 3 | Vertical position with fraction at +$07, integer at +$08. Reposition and floor correction overwrite only the integer. | `80:D217`, `01:B9C7`, `01:BA2E`, `01:BA32`, `01:BB19`, `01:BB84` |
| Type 3 record in D | +$0A | 1 | ID doubled for the bank $80 directory. Validating the pool is essential when following other writes with the same literal. | `80:D221`, `80:D223`, `80:D225`, `07:9403` |
| Type 3 record in D | +$0B | 1 | Unscaled subtype index after masking off bit 7. The second form reads the original byte again to distinguish $02 and $82. | `01:B8EF`, `01:B8F1`, `01:BAB3`, `01:BAE1` |
| Type 3 record in D | +$0E | 1 | Visibility status. The slot loop clears bit 7. The common window paths write $81 for an accepted position or zero on rejection. Final flight tests the remaining bits before moving. | `80:D21F`, `01:BA52`, `01:BBA4` |
| Type 3 record in D | +$0F | 1 | Sequence status examined after $08:C673. Bit 7 permits acknowledgement and resetting the normal channel action. | `01:BAD7`, `01:BADB`, `01:BADD` |
| Type 3 record in D | +$10 | 1 | Remaining normal motion calls to $00:D9AF. No local seed was found in either setup. | `01:B936`, `01:B93A`, `01:BAA3`, `01:BAA7` |
| Type 3 record in D | +$11 | 1 | Live attribute byte. A launch ORs in $B0 or $30. Waiting clears mask $0E when $1F5A is negative. | `01:B930`, `01:BA04`, `01:BA09`, `01:BA12`, `01:BB56`, `01:BB64` |
| Type 3 record in D | +$16 | 1 | Group 9 on setup, $2A at launch. $08:C690 selects a sequence using this group and the A argument and seeds +$13, +$0F and +$17. | `01:B91D`, `01:B921`, `01:B9D8`, `01:B9DC`, `01:BA8A`, `01:BB2A`, `01:BB2E` |
| Type 3 record in D | +$18 | 1 | Parameter copied from long address $7F:822A on successful launches. | `01:B9D0`, `01:B9D4`, `01:BB22`, `01:BB26` |
| Type 3 record in D | +$19 | 1 | First form skips contact if bit 7 is set. Selecting a push requires both a nonzero contact return and bit 6 set after the call. | `01:B940`, `01:B942`, `01:B94E`, `01:B950` |
| Type 3 record in D | +$1A | 2 | Signed horizontal velocity with eight fractional bits. The first form derives push direction from the high byte. Launch speeds are 1/4 and 1/2 pixel per integration. | `01:B972`, `01:B9E9`, `01:BB3B` |
| Type 3 record in D | +$1C | 2 | Signed vertical velocity with eight fractional bits. The integrator subtracts this word from Y. Only the high byte is limited in phase 2. Bounce replaces both bytes. | `01:B9F7`, `01:BA23`, `01:BA27`, `01:BA37`, `01:BB49`, `01:BB75`, `01:BB79`, `01:BB89` |
| Type 3 record in D | +$1E | 2 | $00:D919 subtracts the low acceleration byte from +$1C and the high byte from +$1A before integrating. Launch writes $0050 or $0080 so horizontal speed is constant in this path. | `01:B9FC`, `01:BA1D`, `01:BB4E`, `01:BB6F` |
| Type 3 record in D | +$20 | 2 | Collision descriptor offset. Assuming DB $06, $C2C6 gives offsets (0,0) and radii (12,12), $C2CA gives raw signed offsets (-9,18) and radii (28,18). The overlap helper at $08:D865 uses each record's word and attributes. | `01:B90F`, `01:BA7C` |
| Type 3 record in D | +$26 | 3 | Three bytes initialized to 2, 2 and 0. Both contact services inspect the middle byte. $08:D79A first clears its high bit. | `01:B915`, `01:B917`, `01:B919`, `01:BA82`, `01:BA84`, `01:BA86` |
| Type 3 record in D | +$34 | 1 | Snapshot of +$11 taken once when leaving the active state. The wait path can repeatedly restore it. | `01:B932`, `01:BA00`, `01:BA07`, `01:BA9F`, `01:BB52`, `01:BB59` |
| Type 3 record in D | +$35 | 1 | Push duration seeded at 60. The two early stop checks bypass the decrement without preventing that update's displacement. | `01:B96B`, `01:B98C` |
| Type 3 record in D | +$36 | 2 | Signed integer player step, +8 or -8. Sixty local additions contribute +480 or -480 before any external adjustments. | `01:B979`, `01:B999` |
| Player $09D8 | +$05 | 2 | Player integer X at $09DD. Direct word addition leaves fractional X untouched. | `01:B996`, `01:B99B` |
| Player $09D8 | +$27 | 1 | The push cancels if the low seven bits at $09FF are zero. | `01:B97E`, `01:B981` |
| Player $09D8 | +$2B | 1 | Either low bit at $0A03 cancels the push. Their separate directional meanings are unnecessary to this test. | `01:B985`, `01:B988` |
| Low RAM | $1F5A | 1 | Any nonzero value starts the transition. Bit 6 enables the reposition attempt and bit 7 affects restored attributes while waiting. | `01:B925`, `01:B9AC`, `01:BA0B`, `01:BA92`, `01:BAFE`, `01:BB5D`, `07:9429`, `07:99FA` |
| Low RAM | $1F5B | 1 | Masks 1 and 2 request the second form's action. Completion clears the chosen bit with TRB. The first form never acknowledges either bit. | `01:BAB9`, `01:BAE7`, `07:9426`, `07:9553` |
| Low RAM | $0040 | 1 | Nonzero defers arming after the position random draw. Each retry with bit 6 still set can move the actor and consume another draw. | `01:B9CB`, `01:BB1D` |
| Low RAM | $00CB | 1 | Nonzero freezes phase-2 integration and the floor check. Phase 4 bypasses this test. | `01:BA18`, `01:BB6A` |
| Low RAM | $09CC | 1 | Bit 0 gates presentation during both phases of flight. Even values still permit position updates. | `01:BA47`, `01:BA5E`, `01:BB99` |
| Low RAM | $1E5D | 2 | Camera integer X. The first random low byte is added before launching. | `01:B9BB`, `01:BB0D` |
| Low RAM | $1E60 | 2 | Camera integer Y. The entry position is 48 pixels above this value. | `01:B9C0`, `01:BB12` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FBAC` | `A9 FC` | `80` | `80:FCA9` | `80:D225` | Directory word at $FB8E + 2 * $0F. |
| `80:FCAA` | `EF B8 01` | encoded | `01:B8EF` | `80:FCA9` | Body ID $0F long call operand. |
| `01:B8F7` | `FB B8` | `01` | `01:B8FB` | `01:B8F4` | Low seven bits zero. |
| `01:B8F9` | `68 BA` | `01` | `01:BA68` | `01:B8F4` | Low seven bits two. |
| `01:B900` | `06 B9` | `01` | `01:B906` | `01:B8FD` | First form initializes. |
| `01:B902` | `25 B9` | `01` | `01:B925` | `01:B8FD` | First form active. |
| `01:B904` | `A1 B9` | `01` | `01:B9A1` | `01:B8FD` | First form launch. |
| `01:B95F` | `A0 B9` | `01` | `01:B9A0` | `01:B958` | Idle return. |
| `01:B961` | `63 B9` | `01` | `01:B963` | `01:B958` | Arm or apply a player step. |
| `01:B9A6` | `AC B9` | `01` | `01:B9AC` | `01:B9A3` | First launch wait. |
| `01:B9A8` | `18 BA` | `01` | `01:BA18` | `01:B9A3` | First launch fall. |
| `01:B9AA` | `52 BA` | `01` | `01:BA52` | `01:B9A3` | First launch final flight. |
| `01:BA6D` | `73 BA` | `01` | `01:BA73` | `01:BA6A` | Second form initializes. |
| `01:BA6F` | `92 BA` | `01` | `01:BA92` | `01:BA6A` | Second form active. |
| `01:BA71` | `F3 BA` | `01` | `01:BAF3` | `01:BA6A` | Second form launch. |
| `01:BAD3` | `F2 BA` | `01` | `01:BAF2` | `01:BAC4` | Idle return. |
| `01:BAD5` | `D7 BA` | `01` | `01:BAD7` | `01:BAC4` | Advance and acknowledge the chosen channel. |
| `01:BAF8` | `FE BA` | `01` | `01:BAFE` | `01:BAF5` | Second launch wait. |
| `01:BAFA` | `6A BB` | `01` | `01:BB6A` | `01:BAF5` | Second launch fall. |
| `01:BAFC` | `A4 BB` | `01` | `01:BBA4` | `01:BAF5` | Second launch final flight. |
| `01:B93D` | `AF D9 00` | encoded | `00:D9AF` | `01:B93C` | Integrate signed X and inverted Y without applying acceleration. |
| `01:B945` | `9A D7 08` | encoded | `08:D79A` | `01:B944` | Weapon contact service scans the $10D8 pool. |
| `01:B949` | `52 D7 08` | encoded | `08:D752` | `01:B948` | Player contact service can select the player at $09D8 or a separate record at $0CC8. The caller tests Z. |
| `01:B95C` | `59 D8 00` | encoded | `00:D859` | `01:B95B` | Regular camera-relative window X -32 through 287, Y -16 through 239. |
| `01:BAD0` | `34 D8 00` | encoded | `00:D834` | `01:BACF` | Extended camera-relative window X -96 through 351, Y -80 through 303. |
| `01:B9B4` | `42 CB 08` | encoded | `08:CB42` | `01:B9B3` | Update the common random state at $09D6 with the accumulator width preserved. |
| `01:BAD8` | `73 C6 08` | encoded | `08:C673` | `01:BAD7` | Decrement sequence delay +$13 and advance the sequence on expiry. |
| `01:BAEF` | `90 C6 08` | encoded | `08:C690` | `01:BAEE` | Reset the sequence to 5. |
| `01:BA1E` | `19 D9 00` | encoded | `00:D919` | `01:BA1D` | Apply acceleration before position integration. |
| `01:BA57` | `5C DB 00` | encoded | `00:DB5C` | `01:BA56` | Release the body record. |
| `80:FBAA` | `A4 FC` | `80` | `80:FCA4` | `80:D225` | Adjacent ID $0E separate directory word. |
| `80:FCA5` | `29 93 07` | encoded | `07:9329` | `80:FCA4` | Long call for the placed neighboring ID. |
| `07:932E` | `3C 93` | `07` | `07:933C` | `07:932B` | ID $0E subtype 0 parent. |
| `07:9349` | `EA 93` | `07` | `07:93EA` | `07:933E` | Parent primary state 8. |
| `07:93F9` | `E5 DA 00` | encoded | `00:DAE5` | `07:93F8` | Allocate a type 3 child. |
| `07:941C` | `D4 E2 08` | encoded | `08:E2D4` | `07:941B` | Copy the parent integer X and Y to the new record. |
| `01:BE50` | `97 DA 00` | encoded | `00:DA97` | `01:BE4F` | Separate pool with $20-byte stride. |
| `01:F9BD` | `7D DA 00` | encoded | `00:DA7D` | `01:F9BC` | Separate pool with $30-byte stride. |
| `07:E4E9` | `1C DB 00` | encoded | `00:DB1C` | `07:E4E8` | Separate $1318 pool. |
| `08:A1B7` | `02 DB 00` | encoded | `00:DB02` | `08:A1B6` | Separate $10D8 pool. |
| `07:9DF4` | `05 C7 08` | encoded | `08:C705` | `07:9DF3` | The adjacent actor uses $0F as an argument at this call site. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D1C1

Select active $40-byte body records.

```asm
; Source    M   X   Instruction       Interpretation
80:D1C1   8   8   REP #$20
80:D1C3  16   8   LDA #$0D18        ; Start at $0D18.
80:D1C6  16   8   TCD               ; Point D at this record.
80:D1C7  16   8   SEP #$30
80:D1C9   8   8   LDA $00
80:D1CB   8   8   BEQ $80:D1D0      ; Skip an inactive slot.
80:D1CD   8   8   JSR $D211         ; Call the type 3 dispatch path.
80:D1D0   8   8   LDA $1F27
80:D1D3   8   8   BNE $80:D1FE      ; A global flag can interrupt the normal scan.
80:D1D5   8   8   REP #$21
80:D1D7  16   8   TDC
80:D1D8  16   8   ADC #$0040        ; Advance by $40.
80:D1DB  16   8   CMP #$10D8        ; Stop at $10D8 exclusive.
80:D1DE  16   8   BCC $80:D1C6
80:D1E0  16   8   SEP #$30
80:D1E2   8   8   RTS
```

### 80:D211

Snapshot the integer coordinates and enter the body directory.

```asm
; Source    M   X   Instruction       Interpretation
80:D211   8   8   REP #$20
80:D213  16   8   LDA $05           ; Read integer X.
80:D215  16   8   STA $22           ; Save X at +$22.
80:D217  16   8   LDA $08
80:D219  16   8   STA $24           ; Save Y at +$24.
80:D21B  16   8   SEP #$20
80:D21D   8   8   LDA #$80
80:D21F   8   8   TRB $0E           ; Clear bit 7 of status before dispatch.
80:D221   8   8   LDA $0A           ; Read the actor ID.
80:D223   8   8   ASL A             ; Double only this directory selector.
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; ID $0F selects $80:FBAC.
```

### 80:FCA9

Cross-bank veneer for type 3 ID $0F.

```asm
; Source    M   X   Instruction       Interpretation
80:FCA9   8   8   JSL $01B8EF       ; Enter bank $01 with the selected actor in D.
80:FCAD   8   8   RTS               ; Return to the slot loop.
```

### 01:B8EF

Dispatch on the unscaled low seven bits of subtype.

```asm
; Source    M   X   Instruction       Interpretation
01:B8EF   8   8   LDA $0B           ; Read +$0B without modifying the stored value.
01:B8F1   8   8   AND #$7F          ; Remove the sign bit from the index.
01:B8F3   8   8   TAX
01:B8F4   8   8   JMP ($B8F7,X)     ; Read a bank $01 word. No shift or bounds test precedes this jump.
```

### 01:B8FB

Index the first form by primary state.

```asm
; Source    M   X   Instruction       Interpretation
01:B8FB   8   8   LDX $01           ; +$01 is an even byte offset.
01:B8FD   8   8   JMP ($B900,X)     ; Select initialization, active contact or launch.
```

### 01:B906

Initialize the first form and tail-call the sequence setter.

```asm
; Source    M   X   Instruction       Interpretation
01:B906   8   8   LDA #$02
01:B908   8   8   STA $01           ; Select primary state 2.
01:B90A   8   8   REP #$20
01:B90C  16   8   LDA #$C2C6
01:B90F  16   8   STA $20           ; Set the descriptor word to $C2C6.
01:B911  16   8   SEP #$20
01:B913   8   8   LDA #$02
01:B915   8   8   STA $26           ; Write 2 at +$26.
01:B917   8   8   STA $27           ; Set +$27 to 2.
01:B919   8   8   STZ $28           ; Clear +$28.
01:B91B   8   8   LDA #$09
01:B91D   8   8   STA $16           ; Select group 9.
01:B91F   8   8   LDA #$02
01:B921   8   8   JML $08C690       ; Pass sequence 2 to the common setter.
```

### 01:B925

Give the global transition priority over motion and contacts.

```asm
; Source    M   X   Instruction       Interpretation
01:B925   8   8   LDA $1F5A         ; Any nonzero $1F5A requests primary state 4.
01:B928   8   8   BEQ $01:B936
01:B92A   8   8   LDA #$04
01:B92C   8   8   STA $01           ; Enter the launch controller.
01:B92E   8   8   STZ $02           ; Clear its phase index.
01:B930   8   8   LDA $11
01:B932   8   8   STA $34           ; Save the current attributes from +$11.
01:B934   8   8   BRA $01:B956      ; Run the phase-zero local no-op before the regular visibility test.
```

### 01:B936

Apply optional motion and sample contacts before the first form's local action.

```asm
; Source    M   X   Instruction       Interpretation
01:B936   8   8   LDA $10
01:B938   8   8   BEQ $01:B940      ; Skip the motion step for a zero count.
01:B93A   8   8   DEC $10           ; Count down once per motion step.
01:B93C   8   8   JSL $00D9AF       ; Integrate position without acceleration.
01:B940   8   8   LDA $19
01:B942   8   8   BMI $01:B956      ; Negative +$19 skips both contact calls.
01:B944   8   8   JSL $08D79A       ; Run the weapon contact service first.
01:B948   8   8   JSL $08D752       ; Then test player contact.
01:B94C   8   8   BEQ $01:B956      ; A zero result leaves the action index unchanged.
01:B94E   8   8   BIT $19
01:B950   8   8   BVC $01:B956      ; Require bit 6 of +$19 as well.
01:B952   8   8   LDA #$02
01:B954   8   8   STA $02           ; Select action 2 without resetting its latch.
01:B956   8   8   LDX $02
01:B958   8   8   JSR ($B95F,X)     ; Call a local action in bank $01.
01:B95B   8   8   JML $00D859       ; Tail-call the regular visibility path.
```

### 01:B963

Latch a signed player step on the first action update.

```asm
; Source    M   X   Instruction       Interpretation
01:B963   8   8   LDX $03
01:B965   8   8   BNE $01:B97E      ; A nonzero +$03 resumes the existing push.
01:B967   8   8   INC $03           ; Mark setup complete.
01:B969   8   8   LDA #$3C
01:B96B   8   8   STA $35           ; Seed $3C updates.
01:B96D   8   8   REP #$20
01:B96F  16   8   LDA #$0008
01:B972  16   8   LDX $1B           ; Read the sign of the horizontal velocity high byte.
01:B974  16   8   BPL $01:B979      ; Use +8 when nonnegative.
01:B976  16   8   LDA #$FFF8        ; Otherwise use -8.
01:B979  16   8   STA $36           ; Save the signed word. This setup update does not move the player.
01:B97B  16   8   SEP #$20
01:B97D   8   8   RTS
```

### 01:B97E

Check stop conditions before an unconditional final addition.

```asm
; Source    M   X   Instruction       Interpretation
01:B97E   8   8   LDA $09FF         ; Mask bit 7 from the player's +$27 byte.
01:B981   8   8   AND #$7F
01:B983   8   8   BEQ $01:B990      ; A zero low-seven-bit value stops the action.
01:B985   8   8   LDA $0A03
01:B988   8   8   BIT #$03          ; Test the player's low two +$2B bits.
01:B98A   8   8   BNE $01:B990      ; Either bit also stops the action before counting down.
01:B98C   8   8   DEC $35           ; Otherwise consume one update.
01:B98E   8   8   BNE $01:B994
01:B990   8   8   STZ $02           ; Clear the local action index.
01:B992   8   8   STZ $03           ; Clear its setup latch. Execution still falls through to the addition.
01:B994   8   8   REP #$21          ; Set a 16-bit accumulator and clear carry.
01:B996  16   8   LDA $09DD
01:B999  16   8   ADC $36           ; Add the latched step to player integer X.
01:B99B  16   8   STA $09DD         ; Write back even on the update that stops the action. An uninterrupted run makes 60 additions.
01:B99E  16   8   SEP #$20
01:B9A0   8   8   RTS               ; This return is also the idle action.
```

### 01:B9A1

Select a phase of the first launch profile.

```asm
; Source    M   X   Instruction       Interpretation
01:B9A1   8   8   LDX $02           ; Read the reused +$02 phase.
01:B9A3   8   8   JMP ($B9A6,X)     ; Dispatch to wait, fall or post-bounce flight.
```

### 01:B9AC

Test the launch flag, reposition and conditionally arm profile one.

```asm
; Source    M   X   Instruction       Interpretation
01:B9AC   8   8   BIT $1F5A         ; Test bit 6 of the global transition byte.
01:B9AF   8   8   BVC $01:BA07      ; Skip repositioning if that bit is clear.
01:B9B1   8   8   REP #$20
01:B9B3  16   8   JSL $08CB42       ; Draw a random value in 16-bit mode.
01:B9B7  16   8   AND #$00FF
01:B9BA  16   8   CLC
01:B9BB  16   8   ADC $1E5D         ; Add its low byte to camera X.
01:B9BE  16   8   STA $05           ; Store integer X without clearing its fraction.
01:B9C0  16   8   LDA $1E60
01:B9C3  16   8   SEC
01:B9C4  16   8   SBC #$0030        ; Compute camera Y minus 48.
01:B9C7  16   8   STA $08           ; Store integer Y.
01:B9C9  16   8   SEP #$20
01:B9CB   8   8   LDA $0040
01:B9CE   8   8   BNE $01:BA07      ; Nonzero $0040 defers the launch after the random draw and both coordinate writes.
01:B9D0   8   8   LDA $7F822A
01:B9D4   8   8   STA $18           ; Save the byte at $7F:822A.
01:B9D6   8   8   LDA #$2A
01:B9D8   8   8   STA $16           ; Switch to group $2A.
01:B9DA   8   8   LDA #$02
01:B9DC   8   8   JSL $08C690       ; Request sequence 2.
01:B9E0   8   8   LDA #$02
01:B9E2   8   8   STA $02           ; Enter phase 2.
01:B9E4   8   8   REP #$20
01:B9E6  16   8   LDA #$0040
01:B9E9  16   8   STA $1A           ; Set horizontal speed to +$0040.
01:B9EB  16   8   JSL $08CB42       ; Take a second random draw only on success.
01:B9EF  16   8   AND #$0007
01:B9F2  16   8   XBA
01:B9F3  16   8   CLC
01:B9F4  16   8   ADC #$0200
01:B9F7  16   8   STA $1C           ; Set upward speed to (2 + (draw & 7)) * $100.
01:B9F9  16   8   LDA #$0050
01:B9FC  16   8   STA $1E           ; Store $0050 across both acceleration bytes.
01:B9FE  16   8   SEP #$20
01:BA00   8   8   LDA $34
01:BA02   8   8   ORA #$B0          ; Set attribute bits $B0 in the saved copy.
01:BA04   8   8   STA $11
01:BA06   8   8   RTL               ; Return without a visibility call.
```

### 01:BA07

Restore attributes while profile one waits.

```asm
; Source    M   X   Instruction       Interpretation
01:BA07   8   8   LDA $34
01:BA09   8   8   STA $11           ; Copy saved attributes back each time.
01:BA0B   8   8   LDA $1F5A
01:BA0E   8   8   BPL $01:BA14      ; Skip bit removal if $1F5A is nonnegative.
01:BA10   8   8   LDA #$0E
01:BA12   8   8   TRB $11           ; Clear mask $0E in the live byte only.
01:BA14   8   8   JML $00D859       ; Use the regular window.
```

### 01:BA18

Advance profile one until the first strict floor crossing.

```asm
; Source    M   X   Instruction       Interpretation
01:BA18   8   8   LDA $00CB
01:BA1B   8   8   BNE $01:BA45      ; Nonzero $00CB skips both motion and the floor test.
01:BA1D   8   8   JSL $00D919       ; Apply acceleration then integrate X and Y.
01:BA21   8   8   LDA #$FA
01:BA23   8   8   CMP $1D           ; Check the sign of $FA minus the vertical velocity high byte.
01:BA25   8   8   BMI $01:BA29
01:BA27   8   8   STA $1D           ; Replace only the high byte and retain fractional speed after this update's movement.
01:BA29   8   8   REP #$20
01:BA2B  16   8   LDA #$05B0
01:BA2E  16   8   CMP $08
01:BA30  16   8   BCS $01:BA45      ; Skip the bounce for unsigned integer Y less than or equal to $05B0.
01:BA32  16   8   STA $08           ; Clamp the integer part only.
01:BA34  16   8   LDA #$0600
01:BA37  16   8   STA $1C           ; Set upward speed $0600.
01:BA39  16   8   SEP #$20
01:BA3B   8   8   LDA #$04
01:BA3D   8   8   STA $02           ; Select final phase 4.
01:BA3F   8   8   LDA #$34
01:BA41   8   8   JSL $00851E       ; Pass command $34 to the common service.
```

### 01:BA45

Merge width paths and apply the odd-update visibility test.

```asm
; Source    M   X   Instruction       Interpretation
01:BA45   8   8   SEP #$20          ; Normalize M after both 8-bit and 16-bit entries.
01:BA47   8   8   LDA $09CC
01:BA4A   8   8   LSR A             ; Shift bit 0 of $09CC into carry.
01:BA4B   8   8   BCC $01:BA51      ; Return on even values.
01:BA4D   8   8   JML $00D859       ; Use the regular window on odd values.
```

### 01:BA51

Skip visibility for even values.

```asm
; Source    M   X   Instruction       Interpretation
01:BA51   8   8   RTL               ; Shared return also used after the bounce.
```

### 01:BA52

Check incoming status before the final flight.

```asm
; Source    M   X   Instruction       Interpretation
01:BA52   8   8   LDA $0E           ; Read the remaining +$0E bits after the slot prelude.
01:BA54   8   8   BNE $01:BA5A
01:BA56   8   8   JML $00DB5C       ; Zero tail-calls the release routine, which clears words +$00, +$02 and +$0E.
```

### 01:BA5A

Advance final flight without the earlier pause or floor test.

```asm
; Source    M   X   Instruction       Interpretation
01:BA5A   8   8   JSL $00D919       ; Integrate with acceleration unconditionally on this path.
01:BA5E   8   8   LDA $09CC
01:BA61   8   8   LSR A
01:BA62   8   8   BCC $01:BA51      ; Skip visibility when $09CC is even.
01:BA64   8   8   JML $00D859       ; Recheck the regular window when odd.
```

### 01:BA68

Index the second form by primary state.

```asm
; Source    M   X   Instruction       Interpretation
01:BA68   8   8   LDX $01           ; Read +$01.
01:BA6A   8   8   JMP ($BA6D,X)     ; Use the parallel bank $01 state table.
```

### 01:BA73

Initialize the second form.

```asm
; Source    M   X   Instruction       Interpretation
01:BA73   8   8   LDA #$02
01:BA75   8   8   STA $01           ; Select state 2.
01:BA77   8   8   REP #$20
01:BA79  16   8   LDA #$C2CA
01:BA7C  16   8   STA $20           ; Assign the wider descriptor at $C2CA.
01:BA7E  16   8   SEP #$20
01:BA80   8   8   LDA #$02
01:BA82   8   8   STA $26           ; Set +$26 to 2.
01:BA84   8   8   STA $27           ; Set +$27 to 2.
01:BA86   8   8   STZ $28           ; Clear +$28.
01:BA88   8   8   LDA #$09
01:BA8A   8   8   STA $16           ; Assign group 9.
01:BA8C   8   8   LDA #$05
01:BA8E   8   8   JML $08C690       ; Pass sequence 5 to the common setter.
```

### 01:BA92

Interrupt the channel action on any global transition.

```asm
; Source    M   X   Instruction       Interpretation
01:BA92   8   8   LDA $1F5A
01:BA95   8   8   BEQ $01:BAA3      ; Zero continues normal operation.
01:BA97   8   8   LDA #$04
01:BA99   8   8   STA $01           ; Enter primary state 4.
01:BA9B   8   8   STZ $02           ; Reset its phase to zero.
01:BA9D   8   8   LDA $11
01:BA9F   8   8   STA $34           ; Preserve live attributes.
01:BAA1   8   8   BRA $01:BACF      ; Skip the channel action and both contact calls this update.
```

### 01:BAA3

Move for a limited number of active updates.

```asm
; Source    M   X   Instruction       Interpretation
01:BAA3   8   8   LDA $10
01:BAA5   8   8   BEQ $01:BAAF      ; A zero count branches to the fraction reset.
01:BAA7   8   8   DEC $10           ; Consume one motion update.
01:BAA9   8   8   JSL $00D9AF       ; Integrate without acceleration.
01:BAAD   8   8   BRA $01:BAB1      ; Keep the horizontal fraction for this update.
```

### 01:BAAF

Select a channel from the stored subtype and run its action before both contact calls.

```asm
; Source    M   X   Instruction       Interpretation
01:BAAF   8   8   STZ $04           ; Clear the X fraction only when the count was zero on entry.
01:BAB1   8   8   LDA #$01
01:BAB3   8   8   LDX $0B           ; Re-read the full subtype.
01:BAB5   8   8   BPL $01:BAB9      ; Positive or zero keeps mask 1.
01:BAB7   8   8   LDA #$02          ; A negative subtype selects mask 2.
01:BAB9   8   8   BIT $1F5B         ; Test that bit in $1F5B.
01:BABC   8   8   BEQ $01:BAC2      ; A clear bit leaves a previously started action running.
01:BABE   8   8   LDA #$02
01:BAC0   8   8   STA $02           ; Otherwise select action 2.
01:BAC2   8   8   LDX $02
01:BAC4   8   8   JSR ($BAD3,X)     ; Call the local action.
01:BAC7   8   8   JSL $08D79A       ; Check weapons.
01:BACB   8   8   JSL $08D752       ; Check player contact. No local test consumes its return here.
01:BACF   8   8   JML $00D834       ; Tail-call the extended visibility path.
```

### 01:BAD7

Advance the channel action until its status byte becomes negative.

```asm
; Source    M   X   Instruction       Interpretation
01:BAD7   8   8   JSL $08C673       ; Advance the current sequence.
01:BADB   8   8   LDA $0F
01:BADD   8   8   BPL $01:BAF2      ; Wait while +$0F has bit 7 clear.
01:BADF   8   8   LDA #$01
01:BAE1   8   8   LDX $0B           ; Reload the subtype to choose the acknowledgement mask.
01:BAE3   8   8   BPL $01:BAE7
01:BAE5   8   8   LDA #$02
01:BAE7   8   8   TRB $1F5B         ; Clear just the selected bit of $1F5B, preserving the other channel and bit 7.
01:BAEA   8   8   STZ $02           ; Return to idle.
01:BAEC   8   8   LDA #$05
01:BAEE   8   8   JSL $08C690       ; Request sequence 5 again.
01:BAF2   8   8   RTS               ; Idle actions also return here.
```

### 01:BAF3

Dispatch the second launch profile.

```asm
; Source    M   X   Instruction       Interpretation
01:BAF3   8   8   LDX $02           ; Read the reused phase offset.
01:BAF5   8   8   JMP ($BAF8,X)     ; Select wait, fall or post-bounce flight.
```

### 01:BAFE

Reposition and arm the second launch profile.

```asm
; Source    M   X   Instruction       Interpretation
01:BAFE   8   8   BIT $1F5A
01:BB01   8   8   BVC $01:BB59      ; Require bit 6 of $1F5A before consuming randomness.
01:BB03   8   8   REP #$20
01:BB05  16   8   JSL $08CB42       ; First random draw.
01:BB09  16   8   AND #$00FF
01:BB0C  16   8   CLC
01:BB0D  16   8   ADC $1E5D
01:BB10  16   8   STA $05           ; Store camera X plus the low random byte.
01:BB12  16   8   LDA $1E60
01:BB15  16   8   SEC
01:BB16  16   8   SBC #$0030
01:BB19  16   8   STA $08           ; Store camera Y minus 48.
01:BB1B  16   8   SEP #$20
01:BB1D   8   8   LDA $0040
01:BB20   8   8   BNE $01:BB59      ; Defer on nonzero $0040 after both stores.
01:BB22   8   8   LDA $7F822A
01:BB26   8   8   STA $18           ; Copy $7F:822A.
01:BB28   8   8   LDA #$2A
01:BB2A   8   8   STA $16           ; Switch to group $2A.
01:BB2C   8   8   LDA #$01
01:BB2E   8   8   JSL $08C690       ; Set sequence 1.
01:BB32   8   8   LDA #$02
01:BB34   8   8   STA $02           ; Select phase 2.
01:BB36   8   8   REP #$20
01:BB38  16   8   LDA #$0080
01:BB3B  16   8   STA $1A           ; Horizontal speed is +$0080.
01:BB3D  16   8   JSL $08CB42       ; Draw again.
01:BB41  16   8   AND #$000F
01:BB44  16   8   XBA
01:BB45  16   8   CLC
01:BB46  16   8   ADC #$0400
01:BB49  16   8   STA $1C           ; Upward speed is (4 + (draw & 15)) * $100.
01:BB4B  16   8   LDA #$0080
01:BB4E  16   8   STA $1E           ; Set vertical acceleration to $80 and horizontal acceleration to zero.
01:BB50  16   8   SEP #$20
01:BB52   8   8   LDA $34
01:BB54   8   8   ORA #$30          ; Set attribute mask $30 in the saved copy.
01:BB56   8   8   STA $11
01:BB58   8   8   RTL               ; Return before any visibility call.
```

### 01:BB59

Restore attributes while profile two waits.

```asm
; Source    M   X   Instruction       Interpretation
01:BB59   8   8   LDA $34
01:BB5B   8   8   STA $11           ; Restore +$11 from +$34.
01:BB5D   8   8   LDA $1F5A
01:BB60   8   8   BPL $01:BB66      ; Check the sign of $1F5A.
01:BB62   8   8   LDA #$0E
01:BB64   8   8   TRB $11           ; For negative values clear mask $0E.
01:BB66   8   8   JML $00D834       ; Use the extended window.
```

### 01:BB6A

Move profile two and handle its single floor crossing.

```asm
; Source    M   X   Instruction       Interpretation
01:BB6A   8   8   LDA $00CB
01:BB6D   8   8   BNE $01:BB97      ; Nonzero $00CB skips both motion and the floor test.
01:BB6F   8   8   JSL $00D919       ; Advance via the accelerated integrator.
01:BB73   8   8   LDA #$F8
01:BB75   8   8   CMP $1D           ; Compare the velocity high byte against $F8.
01:BB77   8   8   BMI $01:BB7B
01:BB79   8   8   STA $1D           ; Replace only the high byte if the subtraction was nonnegative.
01:BB7B   8   8   REP #$20
01:BB7D  16   8   LDA #$05B0
01:BB80  16   8   CMP $08
01:BB82  16   8   BCS $01:BB97      ; Bounce only on unsigned integer Y greater than $05B0.
01:BB84  16   8   STA $08           ; Clamp integer Y to $05B0.
01:BB86  16   8   LDA #$0800
01:BB89  16   8   STA $1C           ; Write upward velocity $0800.
01:BB8B  16   8   SEP #$20
01:BB8D   8   8   LDA #$04
01:BB8F   8   8   STA $02           ; Enter final phase 4.
01:BB91   8   8   LDA #$34
01:BB93   8   8   JSL $00851E       ; Issue command $34.
```

### 01:BB97

Perform the extended visibility test on odd counts.

```asm
; Source    M   X   Instruction       Interpretation
01:BB97   8   8   SEP #$20          ; Normalize M for both branches and the final-flight entry.
01:BB99   8   8   LDA $09CC
01:BB9C   8   8   LSR A
01:BB9D   8   8   BCC $01:BBA3      ; Even values return immediately.
01:BB9F   8   8   JML $00D834       ; Odd values take the extended visibility path.
```

### 01:BBA3

Skip visibility for even counts.

```asm
; Source    M   X   Instruction       Interpretation
01:BBA3   8   8   RTL               ; Return to the bridge.
```

### 01:BBA4

Release the second form on zero incoming status.

```asm
; Source    M   X   Instruction       Interpretation
01:BBA4   8   8   LDA $0E
01:BBA6   8   8   BNE $01:BBAC      ; A nonzero +$0E permits another step.
01:BBA8   8   8   JML $00DB5C       ; Tail-call the same release as profile one.
```

### 01:BBAC

Advance post-bounce flight for the second form.

```asm
; Source    M   X   Instruction       Interpretation
01:BBAC   8   8   JSL $00D919       ; Apply acceleration with no local $00CB test.
01:BBB0   8   8   BRA $01:BB97      ; Reuse the parity gate and extended visibility test.
```

### 00:DAE5

Identify the allocation pool counted by the same directory scan.

```asm
; Source    M   X   Instruction       Interpretation
00:DAE5   8   8   REP #$30
00:DAE7  16  16   LDX #$0D18        ; Search from $0D18 in 16-bit mode.
00:DAEA  16  16   LDA $0000,X       ; Read the first word.
00:DAED  16  16   BEQ $00:DAFF      ; Return a free slot with Z set.
00:DAEF  16  16   TXA
00:DAF0  16  16   CLC
00:DAF1  16  16   ADC #$0040        ; Advance by $40.
00:DAF4  16  16   TAX
00:DAF5  16  16   CPX #$10D8        ; The upper bound $10D8 matches the slot loop.
00:DAF8  16  16   BCC $00:DAEA
00:DAFA  16  16   SEP #$20
00:DAFC   8  16   LDA #$01          ; Failure returns 1 in byte A with Z clear.
00:DAFE   8  16   RTL
```

### 00:DAFF

Shared successful allocation return.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set M and Z, leaving X and Y wide.
00:DB01   8  16   RTL               ; X addresses the selected slot.
```

### 01:BE4F

Disambiguate the first ID match in the Hanged Reploid handler.

```asm
; Source    M   X   Instruction       Interpretation
01:BE4F   8   8   JSL $00DA97       ; $00:DA97 starts at $1818 and steps by $20.
```

### 01:BE53

Inspect the ID write with X wide after the allocator.

```asm
; Source    M   X   Instruction       Interpretation
01:BE53   8  16   BNE $01:BE97      ; Abort on failure.
01:BE55   8  16   SEP #$20
01:BE57   8  16   REP #$10
01:BE59   8  16   STX $36           ; Save the resulting wide slot address.
01:BE5B   8  16   LDA #$01
01:BE5D   8  16   STA $0000,X
01:BE60   8  16   LDA #$0F
01:BE62   8  16   STA $000A,X       ; The $0F ID goes to the $1818 pool.
```

### 01:F9BC

Disambiguate an ID write in the $1518 pool.

```asm
; Source    M   X   Instruction       Interpretation
01:F9BC   8   8   JSL $00DA7D       ; $00:DA7D selects a $30-byte slot starting at $1518.
```

### 01:F9C0

Inspect the ID write with X wide after the allocator.

```asm
; Source    M   X   Instruction       Interpretation
01:F9C0   8  16   BNE $01:F9D1      ; Failure skips the writes. Success leaves indexes wide.
01:F9C2   8  16   INC $0000,X
01:F9C5   8  16   LDA #$0F
01:F9C7   8  16   STA $000A,X       ; Assign $0F in that pool.
01:F9CA   8  16   TYA
01:F9CB   8  16   STA $000B,X       ; Use Y as the subtype.
```

### 07:E4E8

Disambiguate the $1318 pool ID match.

```asm
; Source    M   X   Instruction       Interpretation
07:E4E8   8   8   JSL $00DB1C       ; $00:DB1C selects a $40-byte slot starting at $1318.
```

### 07:E4EC

Inspect the ID write with X wide after the allocator.

```asm
; Source    M   X   Instruction       Interpretation
07:E4EC   8  16   BNE $07:E506      ; Branch away if full.
07:E4EE   8  16   INC $0000,X
07:E4F1   8  16   LDA #$0F
07:E4F3   8  16   STA $000A,X       ; Store $0F into this separate pool.
```

### 08:A1B6

Disambiguate the $10D8 pool ID match.

```asm
; Source    M   X   Instruction       Interpretation
08:A1B6   8   8   JSL $00DB02       ; $00:DB02 searches from $10D8, precisely the body pool's exclusive end.
```

### 08:A1BA

Inspect the ID write with X wide after the allocator.

```asm
; Source    M   X   Instruction       Interpretation
08:A1BA   8  16   BNE $08:A1C4      ; Branch on unavailable slot.
08:A1BC   8  16   INC $0000,X
08:A1BF   8  16   LDA #$0F
08:A1C1   8  16   STA $000A,X       ; Assign $0F within that pool.
08:A1C4   8  16   SEP #$10          ; Restore short indexes.
08:A1C6   8   8   RTS
```

### 80:FCA4

Check the adjacent directory entry against the supplied placement.

```asm
; Source    M   X   Instruction       Interpretation
80:FCA4   8   8   JSL $079329       ; Stage 00 event 72 at (7296,864) names ID $0E subtype 0. Its directory word at $80:FBAA calls this separate controller.
80:FCA8   8   8   RTS               ; Return to the same slot loop.
```

### 07:9329

Follow the adjacent actor's subtype-zero entry.

```asm
; Source    M   X   Instruction       Interpretation
07:9329   8   8   LDX $0B           ; Read the neighboring record's subtype.
07:932B   8   8   JMP ($932E,X)     ; Zero selects the first bank $07 word.
```

### 07:933C

Locate the neighboring parent's child setup state.

```asm
; Source    M   X   Instruction       Interpretation
07:933C   8   8   LDX $01           ; Index by even primary state.
07:933E   8   8   JMP ($9341,X)     ; The word for byte index 8 points to $93EA.
```

### 07:93EA

Rule out the neighboring parent's six allocation attempts as a source of $0F.

```asm
; Source    M   X   Instruction       Interpretation
07:93EA   8   8   LDA #$0A
07:93EC   8   8   STA $01           ; Advance the parent to $0A before allocation.
07:93EE   8   8   LDA #$02
07:93F0   8   8   JSR $A2D3         ; Set the local action through $A2D3.
07:93F3   8   8   REP #$10
07:93F5   8  16   LDY #$0006        ; Iterate Y from 6 down to 1.
07:93F8   8  16   JSL $00DAE5       ; Request the same type 3 pool.
07:93FC   8  16   BNE $07:9424      ; A failed allocation leaves earlier children intact and ends the loop.
07:93FE   8  16   INC $0000,X       ; Activate the new record.
07:9401   8  16   LDA #$0E
07:9403   8  16   STA $000A,X       ; Write literal ID $0E to the child.
07:9406   8  16   TYA
07:9407   8  16   ASL A
07:9408   8  16   STA $000B,X       ; Assign subtype twice Y, descending from $0C to 2 if all six succeed.
07:940B   8  16   LDA $18
07:940D   8  16   STA $0018,X
07:9410   8  16   LDA $11
07:9412   8  16   STA $0011,X
07:9415   8  16   REP #$20
07:9417  16  16   TDC
07:9418  16  16   STA $000C,X       ; Store the parent address from D in child +$0C.
07:941B  16  16   JSL $08E2D4       ; Copy integer position into the child.
07:941F  16  16   SEP #$20
07:9421   8  16   DEY
07:9422   8  16   BNE $07:93F8      ; Continue with the next subtype.
07:9424   8  16   SEP #$10
07:9426   8   8   STZ $1F5B         ; Clear the shared channel byte even after partial success.
07:9429   8   8   STZ $1F5A         ; Also clear the global transition byte.
```

### 07:9551

Identify an adjacent controller request for both channels.

```asm
; Source    M   X   Instruction       Interpretation
07:9551   8   8   LDA #$83          ; Load mask $83.
07:9553   8   8   TSB $1F5B         ; Set both low bits and bit 7 of the channel byte. Shared flags alone do not prove that actor $0F is present.
```

### 07:99F8

Identify an adjacent controller write to the launch flag.

```asm
; Source    M   X   Instruction       Interpretation
07:99F8   8   8   LDA #$40          ; Select bit 6.
07:99FA   8   8   TSB $1F5A         ; Set $1F5A bit 6 without clearing existing bits.
```

### 07:9DF1

Distinguish a neighboring immediate argument from an ID assignment.

```asm
; Source    M   X   Instruction       Interpretation
07:9DF1   8   8   LDA #$0F          ; Load the literal $0F.
07:9DF3   8   8   JSL $08C705       ; Pass it to $08:C705. The callee saves the argument at $000E and indexes its table via +$16.
07:9DF7   8   8   RTS               ; Return without a store to child +$0A here.
```

## Sources

- `docs/parity/native-code/x2/x2-actor-sea-canthller.md`
- `docs/parity/native-code/x2/x2-actor-hanged-reploid.md`
- `docs/parity/native-code/x2/x2-actor-cannon-driver.md`

## Open questions

- No ID $0F row occurs in the supplied X2 stage tuples. The neighboring ID $0E parent uses the same global bytes but its six-child loop explicitly assigns ID $0E. All four consecutive byte-mode LDA #$0F, STA $000A,X patterns found in banks $00 through $08 use other allocation pools. At $07:9DF1 the immediate $0F is an argument to $08:C705. Computed creation and writes through aliases remain open.
- Only aligned subtype indexes $00 and $02 feed ordinary table entries here. Invalid or odd indexes are unchecked. No player input, in-game execution, graphics identification or observed trajectories were used.
- Position deltas describe the local stores. Other controllers can update the player, hit flags, camera or pause bytes within a frame. The visibility tests use incoming status on alternate updates. Actual lifetime depends on that status and the update schedule.
- The two forms assume valid record state on entry. The X2 data bank $06 is assumed for the collision descriptors. The exact caller width before each unrelated allocator is less important than its unconditional REP #$30 and byte-A, wide-index return.
