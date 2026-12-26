# X3 — Falling ceiling section and scripted lead-in

USA X3 SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. Type 3 ID $20 routes through $80:FBA7 to $3F:E3A6. Stage 00 records 39, 40, 42 and 44 place subtype zero at integer X 4720, 4912, 5040 and 5168, all Y 1542. The placed variant waits on a one-sided X threshold. A different controller can request subtype one at (4464,1542), starting with a 60-update delay and randomized effects. Both paths shake the section, request a six-cell foreground change and fall for 21 integration steps before probing for an impact. The name here describes behavior only.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 $20 direct page | +$01 | 1 | Even primary mode offset into $3F:E3AC. Mode two processes the section and mode four handles impact or direct removal. | `3F:E3A6`, `3F:E3C2`, `3F:E408`, `3F:E4ED` |
| Type 3 $20 direct page | +$02 | 1 | Active movement offsets $00 wait, $02 shake, $04 fall, $06 delay. In mode four zero requests fragments and a nonzero value releases directly. | `3F:E3C4`, `3F:E3F2`, `3F:E41D`, `3F:E42B`, `3F:E484`, `3F:E4B3`, `3F:E4EF`, `3F:E50B` |
| Type 3 $20 direct page | +$05 | 2 | Integer X in pixels, also the basis of the one-sided trigger and the map patch origin. | `3F:E45E`, `3F:E570`, `3F:E59D`, `3F:E5CA` |
| Type 3 $20 direct page | +$08 | 2 | Integer Y. The low three bits toggle during shaking and the original word is restored before the first descent step. | `3F:E3CE`, `3F:E48D`, `3F:E492`, `3F:E4AD`, `3F:E5D3` |
| Type 3 $20 direct page | +$0B | 1 | Subtype zero is present at all four stage placements. The other verified subtype is one, explicitly supplied by the scripted producer. It suppresses the contact call and selects randomized effects. | `3F:E3D9`, `3F:E415`, `3F:E549`, `03:AC45` |
| Type 3 $20 direct page | +$12 | 1 | Submission class. Six for the placed section, $0C during the scripted delay, then four for the scripted shake and fall. | `3F:E3BE`, `3F:E3EE`, `3F:E4FF` |
| Type 3 $20 direct page | +$1E | 1 | Signed vertical acceleration in 1/256 pixel per update squared. $40 subtracts 64 units from native positive-up VY before integration. | `3F:E3CA`, `3F:E4A7`, `3F:E503`, `3F:E4F2` |
| Type 3 $20 direct page | +$20 | 2 | Bank $06 descriptor address $C176. Its first four bytes specify zero center offsets and extents 24 and five. The separate impact sample uses fixed offsets. | `3F:E3D2`, `3F:E3D5`, `3F:E4D9` |
| Type 3 $20 direct page | +$29 | 2 | Signed X and Y offsets for the single center sample at (0,+16) below the falling section. | `3F:E4D9`, `3F:E4DB`, `3F:E4DD` |
| Type 3 $20 direct page | +$34 | 1 | Per-state countdown. The scripted delay starts at 60, the two shakes at 16 or 30, and the initial descent at 21. A missed material check holds this byte at zero across calls. | `3F:E3F6`, `3F:E470`, `3F:E487`, `3F:E4A3`, `3F:E4C1`, `3F:E4D5`, `3F:E4F6`, `3F:E507` |
| Type 3 $20 direct page | +$36 | 1 | Pair index. The two calls use zero then one even if allocation fails, then restore zero. | `3F:E3C8`, `3F:E475`, `3F:E47A`, `3F:E4CC`, `3F:E4D1`, `3F:E56A` |
| Type 3 $20 direct page | +$39 | 2 | Saved integer Y. Both paths restore it when the shaking countdown reaches zero. | `3F:E3D0`, `3F:E4AB` |
| Effect X offsets $06:C180 | +$00 | 4 | Two adjacent signed word displacements, +32 at $C180 and -32 at $C182. The pair index is doubled before the indexed read. | `3F:E56A`, `3F:E56C`, `3F:E573` |
| Producer direct page $0CC8 | +$02 | 1 | The scripted constructor at substate $14 advances to $16 before calling the allocator, with no retry in the countdown branch. | `03:AA02`, `03:AC2D`, `03:AC2F`, `03:ABD5` |
| Producer direct page $0CC8 | +$3C | 1 | A separate 158-call delay seeded before attempting to spawn subtype one. | `03:AC33`, `03:ABD1` |
| Effect slot, stride $20 | +$01 | 2 | Mode one bypasses child initialization and substate $10 selects the independent motion and marker path. | `3F:E52C`, `3F:E531`, `02:F263`, `02:F2A7` |
| Effect slot, stride $20 | +$1A | 4 | Signed 8.8 VX and VY words. Fixed effects use 0 and $00E0, randomized effects use zero for both. | `3F:E585`, `3F:E588`, `3F:E5C0`, `3F:E5C3`, `02:F367` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FA6F` | `A7 FB` | `80` | `80:FBA7` | `80:DD24` | ID $20 selects byte offset $40 into the bank $80 word table. |
| `80:FBA8` | `A6 E3 3F` | encoded | `3F:E3A6` | `80:FBA7` | The three-byte operand of the assigned bridge points to the controller. |
| `3F:E3AC` | `B8 E3` | `3F` | `3F:E3B8` | `3F:E3A8` | Initialization. |
| `3F:E3AE` | `11 E4` | `3F` | `3F:E411` | `3F:E3A8` | Active processing. |
| `3F:E3B0` | `2B E4` | `3F` | `3F:E42B` | `3F:E3A8` | Impact or direct removal. |
| `3F:E3B2` | `F9 E3` | `3F` | `3F:E3F9` | `3F:E3A8` | Conditional countdown. |
| `3F:E3B4` | `06 E4` | `3F` | `3F:E406` | `3F:E3A8` | Resume active mode. |
| `3F:E3B6` | `0C E4` | `3F` | `3F:E40C` | `3F:E3A8` | Shared recovery. |
| `3F:E3E1` | `E5 E3` | `3F` | `3F:E3E5` | `3F:E3DD` | Subtype zero keeps the waiting state. |
| `3F:E3E3` | `E6 E3` | `3F` | `3F:E3E6` | `3F:E3DD` | Subtype one enters the scripted delay. |
| `3F:E423` | `5C E4` | `3F` | `3F:E45C` | `3F:E41F` | Horizontal gate. |
| `3F:E425` | `87 E4` | `3F` | `3F:E487` | `3F:E41F` | Shake. |
| `3F:E427` | `BD E4` | `3F` | `3F:E4BD` | `3F:E41F` | Fall and impact check. |
| `3F:E429` | `F9 E4` | `3F` | `3F:E4F9` | `3F:E41F` | Scripted delay. |
| `3F:E4B8` | `C8 E5` | `3F` | `3F:E5C8` | `3F:E4B7` | Apply the foreground patch when the shake timer expires. |
| `3F:E473` | `19 E5` | `3F` | `3F:E519` | `3F:E472` | First effect at activation. |
| `3F:E478` | `19 E5` | `3F` | `3F:E519` | `3F:E477` | Second independent allocation at activation. |
| `3F:E4CA` | `19 E5` | `3F` | `3F:E519` | `3F:E4C9` | First effect of a falling pair. |
| `3F:E4CF` | `19 E5` | `3F` | `3F:E519` | `3F:E4CE` | Second effect of a falling pair. |
| `3F:E516` | `19 E5` | `3F` | `3F:E519` | `3F:E515` | Conditional effect during subtype one's initial countdown. |
| `3F:E54E` | `8D E5` | `3F` | `3F:E58D` | `3F:E54D` | Randomized child placement. |
| `3F:E553` | `67 E5` | `3F` | `3F:E567` | `3F:E552` | Fixed child placement. |
| `80:DA73` | `7A DA` | `80` | `80:DA7A` | `80:DA48` | The $0CC8 controller's ID-one word. |
| `80:DA7B` | `22 A8 03` | encoded | `03:A822` | `80:DA7A` | Long operand for the scripted producer. |
| `03:A829` | `02 AA` | `03` | `03:AA02` | `03:A824` | Mode two in the producer table. |
| `03:AA1B` | `2D AC` | `03` | `03:AC2D` | `03:AA04` | Producer substate $14 allocates this enemy. |
| `03:AA1D` | `D1 AB` | `03` | `03:ABD1` | `03:AA04` | The following producer substate $16 counts down. |
| `80:F547` | `FF F5` | `80` | `80:F5FF` | `80:DB1B` | Effect ID $10 is byte offset $20 in the bank $80 effect table. |
| `80:F600` | `63 F2 02` | encoded | `02:F263` | `80:F5FF` | Bridge for the temporary effects. |
| `02:F2BC` | `5B F3` | `02` | `02:F35B` | `02:F2A9` | Effect substate $10 checks its marker before movement. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DD1A

Normal enemy pass with an eight-bit index and D set to the active $40-byte enemy slot.

```asm
; Source    M   X   Instruction       Interpretation
80:DD1A  16   8   SEP #$20          ; Narrow A after the normal scheduler's position snapshot.
80:DD1C   8   8   LDA #$80
80:DD1E   8   8   TRB $0E           ; Clear bit seven of the last submission flag.
80:DD20   8   8   LDA $0A           ; Read ID $20 from the actor record.
80:DD22   8   8   ASL A             ; Double it for a word offset of $40.
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; Read the word at $80:FA6F in the program bank.
```

### 80:FBA7

Bank $80 bridge for ID $20.

```asm
; Source    M   X   Instruction       Interpretation
80:FBA7   8   8   JSL $3FE3A6       ; Long call into bank $3F with M8 and X8.
80:FBAB   8   8   RTS               ; Resume the enemy scheduler after the controller returns.
```

### 3F:E3A6

Dispatch the primary mode using an even byte offset.

```asm
; Source    M   X   Instruction       Interpretation
3F:E3A6   8   8   LDX $01           ; The bridge leaves the scheduler's byte index intact.
3F:E3A8   8   8   JSR ($E3AC,X)     ; Six program-bank words start at $3F:E3AC, with offsets zero through $0A.
3F:E3AB   8   8   RTL               ; Return to the bank $80 bridge.
```

### 3F:E3B8

Initialize the section before choosing its subtype.

```asm
; Source    M   X   Instruction       Interpretation
3F:E3B8   8   8   JSL $02E15C       ; The shared initializer in $02:E15C uses the five-byte row at $06:E329 for ID $20. It clears velocity and acceleration and returns M8/X8. Contact starts at one, HP at five and receiver at zero.
3F:E3BC   8   8   LDA #$06
3F:E3BE   8   8   STA $12           ; Set submission class six.
3F:E3C0   8   8   LDA #$02
3F:E3C2   8   8   STA $01           ; Enter primary mode two.
3F:E3C4   8   8   STZ $02           ; Clear the movement substate.
3F:E3C6   8   8   STZ $35           ; Clear local scratch and the paired-effect index.
3F:E3C8   8   8   STZ $36
3F:E3CA   8   8   STZ $1E           ; Clear vertical acceleration.
3F:E3CC   8   8   REP #$20          ; Use word A to preserve the integer Y coordinate.
3F:E3CE  16   8   LDA $08
3F:E3D0  16   8   STA $39           ; Save the original Y word before any shake.
3F:E3D2  16   8   LDA #$C176
3F:E3D5  16   8   STA $20           ; Install the descriptor at $06:C176 under the normal DB=$06 mapping.
3F:E3D7  16   8   SEP #$20          ; Return to byte A.
3F:E3D9   8   8   LDA $0B
3F:E3DB   8   8   ASL A             ; Double the raw subtype in eight bits.
3F:E3DC   8   8   TAX
3F:E3DD   8   8   JSR ($E3E1,X)     ; Only the words for subtypes zero and one lie before the first routine. There is no range check.
3F:E3E0   8   8   RTS
```

### 3F:E3E5

Placed subtype zero.

```asm
; Source    M   X   Instruction       Interpretation
3F:E3E5   8   8   RTS               ; Leave substate zero in place to wait for horizontal proximity.
```

### 3F:E3E6

Scripted subtype one.

```asm
; Source    M   X   Instruction       Interpretation
3F:E3E6   8   8   LDA #$00
3F:E3E8   8   8   JSL $04B967       ; Initialize selector zero.
3F:E3EC   8   8   LDA #$0C
3F:E3EE   8   8   STA $12           ; Select class $0C during the preliminary delay.
3F:E3F0   8   8   LDA #$06
3F:E3F2   8   8   STA $02           ; Use substate six, bypassing the horizontal gate.
3F:E3F4   8   8   LDA #$3C
3F:E3F6   8   8   STA $34           ; Set 60 local updates.
3F:E3F8   8   8   RTS
```

### 3F:E3F9

Common mode six countdown.

```asm
; Source    M   X   Instruction       Interpretation
3F:E3F9   8   8   LDA $33
3F:E3FB   8   8   BMI $3F:E401      ; A negative +$33 skips the decrement.
3F:E3FD   8   8   DEC $30           ; Decrease the shared timer.
3F:E3FF   8   8   BNE $3F:E411      ; A nonzero remainder rejoins active processing.
3F:E401   8   8   JSL $02DB3F       ; Otherwise call the shared mode service.
3F:E405   8   8   RTS
```

### 3F:E406

Resume active behavior.

```asm
; Source    M   X   Instruction       Interpretation
3F:E406   8   8   LDA #$02
3F:E408   8   8   STA $01           ; Set primary mode two.
3F:E40A   8   8   BRA $3F:E411      ; Continue to contact testing on the same call.
```

### 3F:E40C

Primary mode $0A.

```asm
; Source    M   X   Instruction       Interpretation
3F:E40C   8   8   JSL $02DDF6       ; Delegate this mode to the shared recovery service.
3F:E410   8   8   RTS
```

### 3F:E411

Check player contact before running an active movement state.

```asm
; Source    M   X   Instruction       Interpretation
3F:E411   8   8   LDA $02
3F:E413   8   8   BEQ $3F:E41D      ; Substate zero does not perform a player contact test.
3F:E415   8   8   LDA $0B
3F:E417   8   8   BNE $3F:E41D      ; A nonzero subtype skips the test throughout this loop.
3F:E419   8   8   JSL $04CB31       ; Only the placed variant during shake or fall calls the player contact service, before current submission.
3F:E41D   8   8   LDX $02           ; Read the current movement substate.
3F:E41F   8   8   JSR ($E423,X)     ; Use the four words at $3F:E423, indexed by offsets 0, 2, 4 and 6.
3F:E422   8   8   RTS
```

### 3F:E42B

Primary mode four optionally requests four impact effects and retires.

```asm
; Source    M   X   Instruction       Interpretation
3F:E42B   8   8   LDA $02
3F:E42D   8   8   BNE $3F:E457      ; A nonzero substate goes directly to release.
3F:E42F   8   8   LDA #$02
3F:E431   8   8   STA $0000         ; Seed scratch $0000. The fragment helper refreshes this byte from +$12.
3F:E434   8   8   LDA #$2B
3F:E436   8   8   STA $0001         ; Seed scratch $0001, also rewritten by the helper.
3F:E439   8   8   LDA #$00
3F:E43B   8   8   JSL $02D96D       ; Request fragment index zero through the common per-ID table.
3F:E43F   8   8   LDA #$01
3F:E441   8   8   JSL $02D96D       ; Request index one regardless of the previous result.
3F:E445   8   8   LDA #$02
3F:E447   8   8   JSL $02D96D       ; Request index two.
3F:E44B   8   8   LDA #$03
3F:E44D   8   8   JSL $02D96D       ; Request index three. For ID $20 the four bytes at $06:A71F are 1, 2, 3 and 4, all nonnegative. The common routine then attempts effect type $2B through the same pool.
3F:E451   8   8   LDA #$23
3F:E453   8   8   JSL $01802B       ; Request shared feedback without checking allocation status.
3F:E457   8   8   JSL $02D928       ; Clear slot words at +$00, +$02 and +$0E through the direct release service. No source marker rearm is requested.
3F:E45B   8   8   RTS
```

### 3F:E45C

Placed subtype waits on a one-sided integer X comparison.

```asm
; Source    M   X   Instruction       Interpretation
3F:E45C   8   8   REP #$20          ; Use word A for the coordinate difference.
3F:E45E  16   8   LDA $05
3F:E460  16   8   SEC
3F:E461  16   8   SBC $09DD         ; Subtract the player's integer X from the section's X.
3F:E464  16   8   CMP #$0048
3F:E467  16   8   BMI $3F:E46C      ; Branch on the sign of the difference minus 72. For stage coordinates the gate opens when player X is greater than section X minus 72, including when already past the section.
3F:E469  16   8   SEP #$20          ; An exact distance of 72 still waits. Restore byte A before returning.
3F:E46B   8   8   RTS
```

### 3F:E46C

Start the placed variant's shake.

```asm
; Source    M   X   Instruction       Interpretation
3F:E46C   8   8   SEP #$20          ; Restore byte A on the accepted branch.
3F:E46E   8   8   LDA #$10
3F:E470   8   8   STA $34           ; Set a 16-call countdown.
3F:E472   8   8   JSR $E519         ; Attempt the first effect at the positive horizontal offset.
3F:E475   8   8   INC $36           ; Advance the offset even if the allocation failed.
3F:E477   8   8   JSR $E519         ; Try the second independently.
3F:E47A   8   8   STZ $36           ; Reset the pair index.
3F:E47C   8   8   LDA #$00
3F:E47E   8   8   JSL $04B967       ; Start selector zero.
3F:E482   8   8   LDA #$02
3F:E484   8   8   STA $02           ; Enter movement substate two.
3F:E486   8   8   RTS
```

### 3F:E487

Shake until the pre-decremented timer expires.

```asm
; Source    M   X   Instruction       Interpretation
3F:E487   8   8   DEC $34           ; Decrement before testing. A starting value of 16 gives 15 XOR updates. A starting value of 30 gives 29.
3F:E489   8   8   BEQ $3F:E4A1      ; At zero, restore Y and patch the map instead of toggling again.
3F:E48B   8   8   REP #$20          ; The temporary Y change uses a word.
3F:E48D  16   8   LDA $08
3F:E48F  16   8   EOR #$0007        ; Toggle the three low integer bits. For the observed Y this alternates 1542 and 1537.
3F:E492  16   8   STA $08           ; Leave fractional Y untouched.
3F:E494  16   8   JSL $02D636       ; Submit this position. The shared service returns with byte A.
```

### 3F:E498

Complete a nonterminal shake update.

```asm
; Source    M   X   Instruction       Interpretation
3F:E498   8   8   SEP #$20          ; Normalize byte A after submission.
3F:E49A   8   8   LDA #$23
3F:E49C   8   8   JSL $01802B       ; Issue the repeated feedback request.
3F:E4A0   8   8   RTS
```

### 3F:E4A1

Begin falling and patch the foreground once.

```asm
; Source    M   X   Instruction       Interpretation
3F:E4A1   8   8   LDA #$15
3F:E4A3   8   8   STA $34           ; Seed 21 integration calls before the first material test.
3F:E4A5   8   8   LDA #$40
3F:E4A7   8   8   STA $1E           ; Set the signed acceleration byte to $40, a quarter pixel per update squared.
3F:E4A9   8   8   REP #$20
3F:E4AB  16   8   LDA $39
3F:E4AD  16   8   STA $08           ; Restore the saved integer Y even if the previous XOR moved it.
3F:E4AF  16   8   SEP #$20
3F:E4B1   8   8   LDA #$04
3F:E4B3   8   8   STA $02           ; Switch to the falling substate.
3F:E4B5   8   8   LDA #$00
3F:E4B7   8   8   JSR $E5C8         ; Apply the stage patch before the first falling movement.
3F:E4BA   8   8   STZ $36           ; Clear the paired-effect index.
3F:E4BC   8   8   RTS
```

### 3F:E4BD

Submit before each fall update and emit periodic pairs during the initial descent.

```asm
; Source    M   X   Instruction       Interpretation
3F:E4BD   8   8   JSL $02D636       ; Submit the old position before probing or integrating.
3F:E4C1   8   8   LDA $34
3F:E4C3   8   8   BEQ $3F:E4D5      ; A zero count starts the impact checks.
3F:E4C5   8   8   BIT #$06          ; Test mask six on the remaining count.
3F:E4C7   8   8   BNE $3F:E4F2      ; A nonzero result skips both attempts. From 21, pairs occur at remaining counts 17, 16, 9, 8 and 1. With the initial pair, subtype zero makes twelve attempts before the first floor test.
3F:E4C9   8   8   JSR $E519         ; First independent effect attempt.
3F:E4CC   8   8   INC $36           ; Toggle the pair index.
3F:E4CE   8   8   JSR $E519         ; Second attempt. Subtype one randomizes both positions.
3F:E4D1   8   8   STZ $36           ; Return the pair index to zero.
3F:E4D3   8   8   BRA $3F:E4F2      ; Integrate after allocation attempts.
```

### 3F:E4D5

Probe below the center before further movement.

```asm
; Source    M   X   Instruction       Interpretation
3F:E4D5   8   8   INC $34           ; Increment zero to one. A miss will decrement it back to zero.
3F:E4D7   8   8   LDA #$10
3F:E4D9   8   8   STA $2A           ; Use vertical offset +16 pixels.
3F:E4DB   8   8   STZ $29           ; Set horizontal offset zero.
3F:E4DD   8   8   JSL $04BE4F       ; Sample a material through the shared map reader.
3F:E4E1   8   8   AND #$7F          ; Discard bit seven only.
3F:E4E3   8   8   BEQ $3F:E4F2      ; A zero masked value keeps falling. All subsequent misses repeat this test on the next update.
3F:E4E5   8   8   LDA #$20
3F:E4E7   8   8   JSL $04D599       ; Initialize the secondary shake request with A=$20. The service seeds X=3 and Y=1 and sets $1E88 bit one.
3F:E4EB   8   8   LDA #$04
3F:E4ED   8   8   STA $01           ; Select primary mode four.
3F:E4EF   8   8   STZ $02           ; Substate zero selects the four-fragment path on the next call. No position integration occurs on impact.
3F:E4F1   8   8   RTS
```

### 3F:E4F2

Integrate the falling section.

```asm
; Source    M   X   Instruction       Interpretation
3F:E4F2   8   8   JSL $02D7C2       ; The signed integrator subtracts $40 from native vertical speed before subtracting speed from Y. From rest, 21 consecutive steps accumulate 57.75 pixels downward.
3F:E4F6   8   8   DEC $34           ; Decrease the countdown after motion, including the temporary one used on misses.
3F:E4F8   8   8   RTS
```

### 3F:E4F9

Scripted subtype countdown.

```asm
; Source    M   X   Instruction       Interpretation
3F:E4F9   8   8   DEC $34           ; Decrement the initial 60 before deciding whether to emit an effect.
3F:E4FB   8   8   BNE $3F:E50E      ; Only a nonzero remainder checks the global clock.
3F:E4FD   8   8   LDA #$04
3F:E4FF   8   8   STA $12           ; Switch the submission class from $0C to four.
3F:E501   8   8   LDA #$40
3F:E503   8   8   STA $1E           ; Set acceleration but do not integrate in this state.
3F:E505   8   8   LDA #$1E
3F:E507   8   8   STA $34           ; The scripted shake lasts 30 state calls.
3F:E509   8   8   LDA #$02
3F:E50B   8   8   STA $02           ; Join substate two without executing the placed variant's initial pair.
3F:E50D   8   8   RTS
```

### 3F:E50E

Conditional effect during the scripted lead-in.

```asm
; Source    M   X   Instruction       Interpretation
3F:E50E   8   8   LDA $09CC
3F:E511   8   8   AND #$01          ; Test global frame parity, independent of the local countdown.
3F:E513   8   8   BNE $3F:E518      ; Odd frames skip the allocation attempt.
3F:E515   8   8   JSR $E519         ; Attempt one randomly placed effect on even frames.
3F:E518   8   8   RTS
```

### 3F:E519

Attempt to allocate one independent effect record.

```asm
; Source    M   X   Instruction       Interpretation
3F:E519   8   8   PHP               ; Save the incoming byte widths.
3F:E51A   8   8   REP #$10          ; Use a word index for the slot.
3F:E51C   8  16   JSL $02D859       ; The allocator searches 40 records of $20 bytes at $1818 through $1D17. Success leaves Z set, A byte, X word and the hidden accumulator high byte zero from the empty header.
3F:E520   8  16   BNE $3F:E563      ; Failure skips initialization, position selection and random draws.
3F:E522   8  16   INC $0000,X       ; Activate the selected record.
3F:E525   8  16   LDA #$10
3F:E527   8  16   STA $000A,X       ; Use effect ID $10 in the effect pool, separate from the parent's enemy table.
3F:E52A   8  16   LDA #$01
3F:E52C   8  16   STA $0001,X       ; A nonzero +$01 bypasses the effect's generic initializer.
3F:E52F   8  16   LDA #$10
3F:E531   8  16   STA $0002,X       ; Select effect substate $10.
3F:E534   8  16   STZ $0003,X       ; Reset the effect substate extension and +$18.
3F:E537   8  16   STZ $0018,X
3F:E53A   8  16   LDA #$24
3F:E53C   8  16   STA $0011,X       ; Set the initial attribute byte.
3F:E53F   8  16   LDA #$17
3F:E541   8  16   STA $0016,X       ; Assign the effect resource index.
3F:E544   8  16   LDA #$02
3F:E546   8  16   STA $0012,X       ; Use submission class two.
3F:E549   8  16   LDA $0B
3F:E54B   8  16   BEQ $3F:E552      ; Subtype zero selects fixed offsets.
3F:E54D   8  16   JSR $E58D         ; Other subtypes request random coordinates.
3F:E550   8  16   BRA $3F:E555      ; Join the shared child setup.
```

### 3F:E552

Set a deterministic position when applicable and initialize the child under its own direct page.

```asm
; Source    M   X   Instruction       Interpretation
3F:E552   8  16   JSR $E567         ; The fixed-offset routine returns with M8 and X16.
3F:E555   8  16   REP #$30          ; Widen A so the complete slot offset can become D.
3F:E557  16  16   PHD               ; Save the parent direct page.
3F:E558  16  16   TXA
3F:E559  16  16   TCD               ; Address the effect record directly.
3F:E55A  16  16   SEP #$30          ; Use byte widths for selector setup.
3F:E55C   8   8   LDA #$00
3F:E55E   8   8   JSL $04B967       ; Start selector zero on the child.
3F:E562   8   8   PLD               ; Restore the parent direct page before returning.
3F:E563   8   8   SEP #$10          ; Allocation failures also enter here with a word index. Narrow it before pulling status.
```

### 3F:E565

Restore the caller's saved status.

```asm
; Source    M   X   Instruction       Interpretation
3F:E565   8   8   PLP               ; Both allocation paths restore the caller's M8 and X8.
```

### 3F:E566

Effect helper return.

```asm
; Source    M   X   Instruction       Interpretation
3F:E566   8   8   RTS               ; No success test is required by the pair caller.
```

### 3F:E567

Subtype zero uses two signed offsets in bank $06.

```asm
; Source    M   X   Instruction       Interpretation
3F:E567   8  16   PHP
3F:E568   8  16   REP #$10
3F:E56A   8  16   LDA $36           ; Read pair index zero or one.
3F:E56C   8  16   ASL A             ; Double it for a two-byte offset.
3F:E56D   8  16   TAY               ; TAY uses the zero high byte retained after successful allocation.
3F:E56E   8  16   REP #$20          ; Use 16-bit position and speed writes.
3F:E570  16  16   LDA $05
3F:E572  16  16   CLC
3F:E573  16  16   ADC $C180,Y       ; DB=$06. The words at $C180 and $C182 are +32 and -32 pixels.
3F:E576  16  16   STA $0005,X       ; Write only integer X.
3F:E579  16  16   LDA $08
3F:E57B  16  16   CLC
3F:E57C  16  16   ADC #$000D        ; Add 13 pixels to the parent's current integer Y.
3F:E57F  16  16   STA $0008,X       ; Write only integer Y.
3F:E582  16  16   LDA #$00E0
3F:E585  16  16   STA $001C,X       ; Native VY is $00E0, upward by 224/256 pixel per effect update.
3F:E588  16  16   STZ $001A,X       ; Clear VX. No parent reference is assigned.
3F:E58B  16  16   PLP               ; Restore M8 and X16.
```

### 3F:E58C

Fixed-position return.

```asm
; Source    M   X   Instruction       Interpretation
3F:E58C   8  16   RTS               ; X still indexes the child slot.
```

### 3F:E58D

Subtype one consumes two random draws only after a successful allocation.

```asm
; Source    M   X   Instruction       Interpretation
3F:E58D   8  16   PHP
3F:E58E   8  16   REP #$30          ; Keep word indexes and widen A.
3F:E590  16  16   JSL $04BE35       ; Advance the shared generator. Its PHP and PLP preserve M16 and X16.
3F:E594  16  16   LDA $09D6
3F:E597  16  16   AND #$003F        ; Retain the low six bits of $09D6.
3F:E59A  16  16   STA $0000         ; Save the first sample.
3F:E59D  16  16   LDA $05
3F:E59F  16  16   SEC
3F:E5A0  16  16   SBC #$0020        ; Subtract 32 from parent X before adding the sample.
3F:E5A3  16  16   CLC
3F:E5A4  16  16   ADC $0000
3F:E5A7  16  16   STA $0005,X       ; Store integer X in the inclusive range parent X minus 32 through parent X plus 31.
3F:E5AA  16  16   JSL $04BE35       ; Advance the generator again for Y.
3F:E5AE  16  16   LDA $09D6
3F:E5B1  16  16   AND #$000F        ; Retain four bits.
3F:E5B4  16  16   STA $0000         ; Save the second sample.
3F:E5B7  16  16   LDA $08
3F:E5B9  16  16   CLC
3F:E5BA  16  16   ADC $0000
3F:E5BD  16  16   STA $0008,X       ; Store integer Y between parent Y and parent Y plus 15.
3F:E5C0  16  16   STZ $001A,X       ; Clear both velocity words.
3F:E5C3  16  16   STZ $001C,X
3F:E5C6  16  16   PLP               ; Restore M8 and X16.
```

### 3F:E5C7

Randomized-position return.

```asm
; Source    M   X   Instruction       Interpretation
3F:E5C7   8  16   RTS               ; Continue with the shared selector setup.
```

### 3F:E5C8

Apply the stage's patch zero at an origin offset from the section.

```asm
; Source    M   X   Instruction       Interpretation
3F:E5C8   8   8   REP #$21          ; Use word arithmetic for coordinates.
3F:E5CA  16   8   LDA $05
3F:E5CC  16   8   SEC
3F:E5CD  16   8   SBC #$0028        ; Subtract 40 pixels from the section's integer X.
3F:E5D0  16   8   STA $002C         ; Supply the patch X origin.
3F:E5D3  16   8   LDA $08
3F:E5D5  16   8   STA $002E         ; Supply the restored integer Y as the patch Y origin.
3F:E5D8  16   8   AND #$00FF        ; The low-byte mask is followed by a constant load. It does not choose the script.
3F:E5DB  16   8   SEP #$20
3F:E5DD   8   8   LDA #$00          ; Force patch selector zero.
3F:E5DF   8   8   JSL $02C411       ; The bank $05 directory at $E739 supplies stage-zero offset $001C. Word $05:E755 points to $05:E7EC. Header one selects foreground. Control $8C at +1 gives a horizontal run of six cells starting at displacement zero, then a terminator at +8.
3F:E5E3   8   8   RTS               ; Return with the actor's byte widths and direct page restored.
```

### 80:DA40

A separate fixed-record dispatch can create the scripted section.

```asm
; Source    M   X   Instruction       Interpretation
80:DA40   8   8   PEA $0CC8         ; Install direct page $0CC8 for the control object.
80:DA43   8   8   PLD
80:DA44   8   8   LDA $0A
80:DA46   8   8   ASL A             ; Double its ID in byte mode.
80:DA47   8   8   TAX
80:DA48   8   8   JSR ($DA71,X)     ; For ID one use the second word of the bank $80 directory.
80:DA4B   8   8   SEP #$30          ; Normalize A and indexes after the selected code returns.
80:DA4D   8   8   RTS
```

### 80:DA7A

Fixed-record controller bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:DA7A   8   8   JSL $03A822       ; Enter the bank $03 dispatch with D=$0CC8.
80:DA7E   8   8   RTS               ; Return to the fixed-record scheduler.
```

### 03:A822

Select the scripted producer's mode.

```asm
; Source    M   X   Instruction       Interpretation
03:A822   8   8   LDX $01           ; Read the even mode offset from the fixed record.
03:A824   8   8   JMP ($A827,X)     ; Mode two reaches the nested table at $03:AA07 through $03:AA02.
```

### 03:AA02

Select the scripted producer's substate.

```asm
; Source    M   X   Instruction       Interpretation
03:AA02   8   8   LDX $02           ; The substate is already an even byte offset.
03:AA04   8   8   JMP ($AA07,X)     ; Offset $14 selects the constructor. Offset $16 selects a countdown.
```

### 03:AC2D

Advance the producer's state before the slot request.

```asm
; Source    M   X   Instruction       Interpretation
03:AC2D   8   8   INC $02           ; Two increments select the next word entry even if allocation fails.
03:AC2F   8   8   INC $02
03:AC31   8   8   LDA #$9E
03:AC33   8   8   STA $3C           ; Seed the producer's separate countdown to $9E.
03:AC35   8   8   JSL $02D8A7       ; Search fifteen $40-byte enemy records at $0D18 through $10D7. Both results return M8 with X16.
```

### 03:AC39

Create the subtype absent from the stage's primary placement list.

```asm
; Source    M   X   Instruction       Interpretation
03:AC39   8  16   BNE $03:AC56      ; If no slot is available, return directly. The producer already advanced its state.
03:AC3B   8  16   INC $0000,X       ; Activate the selected slot.
03:AC3E   8  16   LDA #$20
03:AC40   8  16   STA $000A,X       ; Set enemy ID $20.
03:AC43   8  16   LDA #$01
03:AC45   8  16   STA $000B,X       ; Set subtype one.
03:AC48   8  16   REP #$20          ; Copy both pixel coordinates at word width.
03:AC4A  16  16   LDA #$1170
03:AC4D  16  16   STA $0005,X       ; Write X=$1170, decimal 4464, 256 pixels before the first placed section.
03:AC50  16  16   LDA #$0606
03:AC53  16  16   STA $0008,X       ; Write Y=$0606, decimal 1542, matching the four placed sections.
03:AC56  16  16   RTL               ; An allocation miss also reaches this width-independent RTL with M8 and X16.
```

### 03:ABD1

Producer delay reached through substate $16.

```asm
; Source    M   X   Instruction       Interpretation
03:ABD1   8   8   DEC $3C           ; Decrement the producer's +$3C, independent of the child countdown.
03:ABD3   8   8   BNE $03:ABD9      ; Until zero, leave the current substate in place.
03:ABD5   8   8   INC $02           ; At zero advance again by two.
03:ABD7   8   8   INC $02
03:ABD9   8   8   RTL
```

### 80:DB17

Effect pool dispatch for the temporary children.

```asm
; Source    M   X   Instruction       Interpretation
80:DB17   8   8   LDA $0A           ; Read the child's ID in byte mode.
80:DB19   8   8   ASL A
80:DB1A   8   8   TAX
80:DB1B   8   8   JSR ($F527,X)     ; The doubled ID $10 selects the word at $80:F547.
```

### 80:F5FF

Effect ID $10 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F5FF   8   8   JSL $02F263       ; Call the common effect dispatcher.
80:F603   8   8   RTS               ; Resume the effect scheduler.
```

### 02:F263

These children bypass default initialization.

```asm
; Source    M   X   Instruction       Interpretation
02:F263   8   8   LDA $01
02:F265   8   8   BNE $02:F2A7      ; The explicit +$01 value of one skips to the active effect state table.
```

### 02:F2A7

Resolve the child's active movement.

```asm
; Source    M   X   Instruction       Interpretation
02:F2A7   8   8   LDX $02           ; Read the substate already written by the section.
02:F2A9   8   8   JMP ($F2AC,X)     ; Offset $10 selects the word at $02:F2BC.
```

### 02:F35B

Release a completed child.

```asm
; Source    M   X   Instruction       Interpretation
02:F35B   8   8   LDA $0F
02:F35D   8   8   BPL $02:F363      ; A clear marker bit keeps the effect moving.
02:F35F   8   8   JML $02D928       ; A terminal marker goes directly to record release.
```

### 02:F363

Advance an independent child while its marker is clear.

```asm
; Source    M   X   Instruction       Interpretation
02:F363   8   8   JSL $04B94A       ; Advance the effect's selector.
02:F367   8   8   JSL $02D78E       ; Add signed VX and subtract native VY without re-reading the parent position.
02:F36B   8   8   JML $02D636       ; Submit the new position through the common service.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `XSharp.LevelSandbox/Assets/Levels/X3/00.xlevel`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `ROMExporter/MegaEDX/MMXCoreLoader.Breakables.cs`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/StageProgress.cs`
- `XSharp.Enemies.X3/Roster.cs`
- `docs/levels/native-spatial-triggers.md`

## Open questions

- The stage package records all four placements as original_object with id 32 and subid zero. LevelEntityLoader forwards them to AddObjectEvent. Its explicit $20 case belongs to X1. No matching X3 registration was identified in the checked roster. Other optional registrations and live gameplay were not tested.
- The secondary spawn is a static route through the $0CC8 controller. No trace confirms which scene invokes mode $02 and substate $14, or whether a slot is free at that point. The placed subtype and the dynamic subtype have different admission and contact paths.
- The X test uses the sign bit after a 16-bit comparison, so the simpler threshold expression assumes ordinary stage coordinates. Timer counts refer to uninterrupted active state calls. Camera admission, culling, actual material samples, hardware display timing and the actor's proper name remain unconfirmed.
