# X2 — Rideroid G armor arbitration and mounted recoil

X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C routes type 3 ID $2F through $00:FBEC to $03:9790. The 13 stage streams indexed by $29:D3D1 contain six such records. Stage 06 has subtype 1 at $29:E975. Stage 08 has subtype 0 at $29:F115, subtype 1 at $29:F169 and subtype $80 at $29:F170, $29:F19F and $29:F1F8. Admission depends on other slots and the separate vehicle at $0CC8. A free vehicle is placed 32 pixels right or 31 left of the pilot because the left path retains comparison carry. An occupied slot sends subtype zero directly to the mounted setup. The mounted damage path changes the resistance row for five subsequent receiver checks and integrates an independent recoil velocity after the action update. Static analysis assumes the normal data bank $06 selected at $00:8038..803B and binary arithmetic.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Rideroid direct page, 64 bytes | +$01 | 1 | Main byte offset 0 initializes, 2 runs actions, 4 processes death. | `03:9790`, `03:9864` |
| Rideroid direct page, 64 bytes | +$02 | 1 | Active action table offset. The death state reuses the byte as an entry latch. | `03:9827`, `03:984B`, `03:9866`, `03:9C9B`, `03:9E2E` |
| Rideroid direct page, 64 bytes | +$03 | 1 | Action phase. Zero allows the first-call takeoff or pause setup. The common action setter resets it. | `03:9935`, `03:9939`, `03:99C5`, `03:99C9`, `03:9E30` |
| Rideroid direct page, 64 bytes | +$0B | 1 | Placement subtype. Exact 1 bypasses duplicate counting, bit 7 requests pre-mounted setup and zero can be either pilot or mounted according to vehicle occupancy. | `03:979B`, `03:979F`, `03:97DA`, `03:9817`, `03:981F` |
| Rideroid direct page, 64 bytes | +$10 | 1 | Bit 6 marks the mounted state for reaction and death. Initialization clears it. Boarding or first pause sets it. | `03:97C4`, `03:986A`, `03:9878`, `03:9973`, `03:99CD`, `03:9CA5` |
| Rideroid direct page, 64 bytes | +$1A | 2 | Signed 8.8 horizontal velocity. Temporarily replaced with the recoil word during a reaction. | `03:9953`, `03:9DD5`, `03:9DD9`, `03:9E20` |
| Rideroid direct page, 64 bytes | +$1C | 2 | Signed upward velocity in 1/256 pixel units. Temporarily zeroed before applying recoil acceleration. | `03:9958`, `03:9DDD`, `03:9DE1`, `03:9E24` |
| Rideroid direct page, 64 bytes | +$1E..1F | 2 | Vertical and horizontal acceleration bytes. The reaction installs $4040, then writes $0040 when finished. | `03:97D6`, `03:9DE6`, `03:9E29` |
| Rideroid direct page, 64 bytes | +$20 | 2 | Collision record address in bank $06. Pilot $CD94 becomes $CD9E upon boarding or during the first mounted pause. | `03:97CD`, `03:9991`, `03:99D4` |
| Rideroid direct page, 64 bytes | +$27 | 1 | HP in the low seven bits, with bit 7 used by the hit path. Initial HP is 3 or 48. | `03:97BE`, `03:982B`, `03:9977`, `03:9DAB`, `08:DB36` |
| Rideroid direct page, 64 bytes | +$28 | 1 | Receiver row. Row 3 is the normal choice and row 5 handles the short post-hit interval. | `03:98A3`, `03:9D97`, `08:DAB2` |
| Rideroid direct page, 64 bytes | +$31 | 1 | Count of successfully allocated grounded effects during the current reaction. Phase 2 resets it. | `03:9DA9`, `03:8C66`, `03:8C79` |
| Rideroid direct page, 64 bytes | +$32 | 1 | Recoil dispatch offset 0 returns, 2 computes the impulse and 4 integrates until the residual speed is below $0040. | `03:97C6`, `03:98A7`, `03:9D9A`, `03:9DA7`, `03:9E16` |
| Rideroid direct page, 64 bytes | +$33 | 1 | Facing bit 6. The boarding phase derives it from the vehicle comparison. The reaction overwrites it with the stored hit direction. | `03:993D`, `03:994E`, `03:9881`, `03:9DF5` |
| Rideroid direct page, 64 bytes | +$34 | 1 | Action timer shared by the random pause and the death countdown. The former decrements on initialization, the latter on the next call. | `03:99DE`, `03:99E6`, `03:9CA3`, `03:9CAB`, `03:9CB7` |
| Rideroid direct page, 64 bytes | +$35 | 1 | Resistance timer. Without a replacement hit, a value of six at the write becomes five before returning from this update. | `03:989F`, `03:9D8D`, `03:9D91`, `03:9D97` |
| Rideroid direct page, 64 bytes | +$36 | 2 | Signed 8.8 recoil speed. During the extra movement pass this word holds the saved normal X velocity instead. For a three-HP loss, an uninterrupted reaction subtracts a quarter pixel from the speed magnitude before each integration. The twelve steps from 2.75 through zero total 16.5 pixels horizontally before any other motion or collision correction. | `03:9DCE`, `03:9DD7`, `03:9DDB`, `03:9E1E` |
| Rideroid direct page, 64 bytes | +$38 | 2 | Ordinary vertical speed saved during the extra movement pass. | `03:9DDF`, `03:9E22` |
| Rideroid direct page, 64 bytes | +$3A | 1 | Recoil direction 0 or $40. Word BIT at +$39 observes this byte as the high half. | `03:987F`, `03:9DC6`, `03:9DF3`, `03:9DF7` |
| Rideroid direct page, 64 bytes | +$3B | 1 | Masked HP saved just before the weapon receiver. The impulse uses its difference from post-hit HP. | `03:9858`, `03:9DB2`, `03:9DB5` |
| Vehicle record at $0CC8 | +$00 | 1 | Standalone vehicle active flag. Independent of the bit tested during boarding. | `03:97DE`, `03:97E3`, `03:9979` |
| Vehicle record at $0CC8 | +$05 | 2 | Vehicle integer X. At the stage 08 pilot X of 592, a free vehicle would be at 624 when the player is left, or 561 otherwise. Boarding re-reads the current value. | `03:97F4`, `03:9801`, `03:9803`, `03:9944` |
| Vehicle record at $0CC8 | +$08 | 2 | Vehicle integer Y is the placement Y minus sixteen. | `03:9809`, `03:980C` |
| Vehicle record at $0CC8 | +$10 | 1 | Bit 6 indicates the claimed path. The landing code does not use vehicle +$00 for this decision. | `03:996C`, `03:9CE8`, `03:9CEB` |
| Vehicle record at $0CC8 | +$33 | 1 | Facing byte at $0CFB. Initialized to zero. The left-side placement sets bit 6 through a 16-bit read-modify-write that leaves +$34 unchanged. | `03:97E9`, `03:97FB` |
| Low WRAM | $1F2D | 1 | Hit direction from the weapon speed or the relative X of a stationary weapon. | `03:987C`, `08:DB3A`, `08:DB46`, `08:DB50` |
| Data bank $06 | $F3A4 + 2 * row | 2 | Little-endian byte displacement from $F3A4 to a per-weapon byte table. Rows 3 and 5 resolve to $06:F4C8 and $06:F430 respectively. | `08:DAB9`, `08:DABD`, `08:DAD4` |
| Data bank $06 | ($F4C8 or $F430) + weapon ID | 1 | Weapon ID zero reads 3 normally and 0 during recoil protection. ID 4 reads 48 and 8 respectively. High-bit entries take a different handler, so row 5 is not universal immunity. | `08:DAD4`, `08:DAD7`, `08:DAE9`, `08:DB02` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:FBEC` | `45 FD` | `00` | `00:FD45` | `00:D225` | Type 3 table at $FB8E plus twice $2F. |
| `00:FD46` | `90 97 03` | encoded | `03:9790` | `00:FD45` | Long call from the Rideroid veneer. |
| `03:9795` | `9B 97` | `03` | `03:979B` | `03:9792` | Main state 0 checks other records. |
| `03:9797` | `39 98` | `03` | `03:9839` | `03:9792` | Main state 2 checks the camera before action dispatch. |
| `03:9799` | `9B 9C` | `03` | `03:9C9B` | `03:9792` | Main state 4 starts the death sequence. |
| `03:97A2` | `15 DE 08` | encoded | `08:DE15` | `03:97A1` | Scan the fifteen enemy records. |
| `03:97AD` | `22 DA 00` | encoded | `00:DA22` | `03:97AC` | Initialize shared actor fields. |
| `03:983A` | `13 D8 00` | encoded | `00:D813` | `03:9839` | Evaluate the standard retention rectangle. |
| `03:98C1` | `35 99` | `03` | `03:9935` | `03:984D` | Action 2 starts boarding. |
| `03:98C5` | `C5 99` | `03` | `03:99C5` | `03:984D` | Action 6 enters the mounted pause. |
| `03:98D3` | `D6 9B` | `03` | `03:9BD6` | `03:984D` | Action $14 selects the stranded pilot path. |
| `03:985B` | `9A D7 08` | encoded | `08:D79A` | `03:985A` | Check player weapons after taking the HP snapshot. |
| `03:9886` | `D1 8B` | `03` | `03:8BD1` | `03:9885` | Near call to the linked effect request. |
| `03:996D` | `E8 9C` | `03` | `03:9CE8` | `03:996C` | Check the vehicle claim on landing. |
| `03:98AA` | `8D 9D` | `03` | `03:9D8D` | `03:98A9` | Update the temporary resistance row. |
| `03:98AD` | `9A 9D` | `03` | `03:9D9A` | `03:98AC` | Dispatch the recoil phase. |
| `03:9D9F` | `D2 9D` | `03` | `03:9DD2` | `03:9D9C` | Offset 0 shares the setup return. |
| `03:9DA1` | `A5 9D` | `03` | `03:9DA5` | `03:9D9C` | Offset 2 computes impulse from HP loss. |
| `03:9DA3` | `D3 9D` | `03` | `03:9DD3` | `03:9D9C` | Offset 4 applies the secondary motion pass. |
| `03:9DF1` | `66 8C` | `03` | `03:8C66` | `03:9DF0` | Request the grounded effect. |
| `03:9DFC` | `3A D9 00` | encoded | `00:D93A` | `03:9DFB` | Increase a negative velocity toward zero before moving. |
| `03:9E02` | `19 D9 00` | encoded | `00:D919` | `03:9E01` | Decrease a positive velocity toward zero before moving. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:D211

Dispatch a regular enemy slot after the M8 and X8 setup at $00:D1C7.

```asm
; Source    M   X   Instruction       Interpretation
00:D211   8   8   REP #$20
00:D213  16   8   LDA $05
00:D215  16   8   STA $22           ; Save the prior integer X and Y at +$22 and +$24.
00:D217  16   8   LDA $08
00:D219  16   8   STA $24
00:D21B  16   8   SEP #$20
00:D21D   8   8   LDA #$80
00:D21F   8   8   TRB $0E           ; Clear bit 7 of the presentation byte.
00:D221   8   8   LDA $0A           ; Fetch the type 3 ID, then double it in M8.
00:D223   8   8   ASL A
00:D224   8   8   TAX
00:D225   8   8   JMP ($FB8E,X)     ; Index the program-bank word table at $FB8E. ID $2F gives offset $5E.
```

### 00:FD45

Enter the actor with D pointing to its 64-byte record.

```asm
; Source    M   X   Instruction       Interpretation
00:FD45   8   8   JSL $039790       ; This is the ROM equivalent of the $80:FD45 high mirror.
```

### 00:FD49

Return to the enemy loop.

```asm
; Source    M   X   Instruction       Interpretation
00:FD49   8   8   RTS               ; The listing uses the normal M8 X8 path. Release may return with X16 and RTS does not depend on the widths.
```

### 03:9790

Select initialization, active processing or death by even state.

```asm
; Source    M   X   Instruction       Interpretation
03:9790   8   8   LDX $01
03:9792   8   8   JMP ($9795,X)     ; Use the byte at +$01 as a direct offset into the three bank-$03 words.
```

### 03:979B

Suppress duplicates except for subtype one.

```asm
; Source    M   X   Instruction       Interpretation
03:979B   8   8   LDA $0B
03:979D   8   8   CMP #$01
03:979F   8   8   BEQ $03:97AC      ; Only exact selector 1 bypasses the other-slot scan.
03:97A1   8   8   JSL $08DE15       ; Count other occupied records with this ID in units of two.
03:97A5   8   8   TYA
03:97A6   8   8   BEQ $03:97AC      ; Zero allows initialization.
03:97A8   8   8   JML $00DB4B       ; A matching record retires this one via the camera-link release path.
```

### 08:DE15

Collect matching enemy slots and exclude the caller from the count.

```asm
; Source    M   X   Instruction       Interpretation
08:DE15   8   8   REP #$30
08:DE17  16  16   LDY #$0000
08:DE1A  16  16   LDX #$0D18        ; Start at the first of fifteen slots.
08:DE1D  16  16   LDA $0000,X
08:DE20  16  16   BEQ $08:DE3C      ; Skip only an empty first word. A pending record can count.
08:DE22  16  16   SEP #$20
08:DE24   8  16   LDA $000A,X
08:DE27   8  16   CMP $0A           ; Compare the ID byte alone. Subtype does not participate.
08:DE29   8  16   REP #$20
08:DE2B  16  16   BNE $08:DE3C
08:DE2D  16  16   TXA
08:DE2E  16  16   STA $0000,Y       ; Write a slot address to global scratch at Y before checking for self.
08:DE31  16  16   TDC
08:DE32  16  16   STA $002C
08:DE35  16  16   CPX $002C
08:DE38  16  16   BEQ $08:DE3C      ; Do not advance the cursor for the current direct page.
08:DE3A  16  16   INY               ; Two increments count a matching other slot in bytes.
08:DE3B  16  16   INY
08:DE3C  16  16   TXA
08:DE3D  16  16   CLC
08:DE3E  16  16   ADC #$0040        ; Advance by $40 bytes.
08:DE41  16  16   TAX
08:DE42  16  16   CMP #$10D8
08:DE45  16  16   BCC $08:DE1D      ; Stop before $10D8. The last base is $1098.
08:DE47  16  16   SEP #$30          ; Return byte registers. At most fourteen other matches give Y = 28.
08:DE49   8   8   RTL
```

### 03:97AC

Initialize the unmounted baseline before deciding who gets the armor.

```asm
; Source    M   X   Instruction       Interpretation
03:97AC   8   8   JSL $00DA22       ; Common initializer sets state 2 and receiver row 3. The ID-minus-one entry at $06:A3A9 gives $86 for +$16 and index $25 for the WRAM descriptor lookup.
03:97B0   8   8   LDA #$04
03:97B2   8   8   STA $12
03:97B4   8   8   STZ $33           ; Clear local facing, followed by the separate byte at +$2F.
03:97B6   8   8   STZ $2F
03:97B8   8   8   LDA #$02
03:97BA   8   8   STA $26           ; Initial contact damage is two.
03:97BC   8   8   LDA #$03
03:97BE   8   8   STA $27           ; Seed HP and the saved HP byte with three.
03:97C0   8   8   STA $3B
03:97C2   8   8   STZ $35           ; Reset the resistance timer, actor flags and recoil selector.
03:97C4   8   8   STZ $10
03:97C6   8   8   STZ $32
03:97C8   8   8   REP #$20
03:97CA  16   8   LDA #$CD94
03:97CD  16   8   STA $20           ; Install the pilot collision record at $06:CD94.
03:97CF  16   8   STZ $36           ; Clear both recoil scratch words.
03:97D1  16   8   STZ $38
03:97D3  16   8   LDA #$0040
03:97D6  16   8   STA $1E           ; Set the acceleration bytes to $40 and zero.
03:97D8  16   8   SEP #$20
```

### 03:97DA

Check the shared vehicle slot and compute a side-dependent offset.

```asm
; Source    M   X   Instruction       Interpretation
03:97DA   8   8   LDA $0B
03:97DC   8   8   BMI $03:981F      ; Bit 7 skips the empty vehicle creation path.
03:97DE   8   8   LDA $0CC8
03:97E1   8   8   BNE $03:981F      ; An occupied $0CC8 also bypasses creation, even when the subtype is zero.
03:97E3   8   8   INC $0CC8         ; Change the free vehicle byte to one.
03:97E6   8   8   STZ $0CD2         ; Clear the vehicle ID and then its facing byte.
03:97E9   8   8   STZ $0CFB
03:97EC   8   8   REP #$31          ; Select word registers and clear carry. CPX below replaces this carry.
03:97EE  16  16   LDA #$0020
03:97F1  16  16   LDX $09DD
03:97F4  16  16   CPX $05           ; Compare player X against the placement X as unsigned words.
03:97F6  16  16   BCC $03:9801      ; Player left takes the branch with carry clear and A = $0020.
03:97F8  16  16   LDA #$0040
03:97FB  16  16   TSB $0CFB         ; Set vehicle facing bit 6 using a word TSB. This preserves the set comparison carry.
03:97FE  16  16   LDA #$FFE0        ; The negative literal is -32. LDA also preserves carry.
```

### 03:9801

Publish vehicle coordinates and decide whether a pilot remains.

```asm
; Source    M   X   Instruction       Interpretation
03:9801  16  16   ADC $05           ; ADC adds the retained carry. Effective X offsets are +32 for player left and -31 for player at or right.
03:9803  16  16   STA $0CCD         ; Store the vehicle integer X at base $0CC8 plus five.
03:9806  16  16   LDA $08
03:9808  16  16   CLC               ; Explicitly clear carry for Y, giving Y minus 16 on both paths.
03:9809  16  16   ADC #$FFF0
03:980C  16  16   STA $0CD0         ; Publish the vehicle Y word.
03:980F  16  16   STZ $0CC9         ; Clear vehicle bytes +1 through +4 with two word stores.
03:9812  16  16   STZ $0CCB
03:9815  16  16   SEP #$30
03:9817   8   8   LDA $0B
03:9819   8   8   BEQ $03:9838      ; Zero leaves the pilot waiting.
03:981B   8   8   JML $00DB4B       ; A nonzero positive subtype retires the enemy after creating the vehicle or when the slot was already busy.
```

### 03:981F

Resolve occupied and pre-mounted cases.

```asm
; Source    M   X   Instruction       Interpretation
03:981F   8   8   LDA $0B
03:9821   8   8   BMI $03:9825      ; Every negative subtype takes the mounted path.
03:9823   8   8   BNE $03:981B      ; Positive subtypes exit. Zero with a busy vehicle falls through to the mounted path.
03:9825   8   8   LDA #$06
03:9827   8   8   STA $02           ; Select action 6. The mounted flag itself is set by the first pause update.
03:9829   8   8   LDA #$30
03:982B   8   8   STA $27           ; Set HP to 48.
03:982D   8   8   REP #$21          ; Use M16 and clear carry before adding -16.
03:982F  16   8   LDA $08
03:9831  16   8   ADC #$FFF0
03:9834  16   8   STA $08           ; Lift the enemy integer Y. The shared vehicle bytes are untouched on this path.
03:9836  16   8   SEP #$20
03:9838   8   8   RTL
```

### 03:9839

Cull before running the selected action.

```asm
; Source    M   X   Instruction       Interpretation
03:9839   8   8   JSL $00D813       ; The common check at $00:D813 accepts marker-relative coordinates X in [-64, 320) and Y in [-64, 288) from foreground scroll for ordinary stage positions.
03:983D   8   8   BCC $03:9843      ; Carry clear retains the actor.
03:983F   8   8   JML $00DB4B       ; Otherwise release through the common camera marker path.
```

### 03:9843

Run the action before the receiver and latch pre-hit health.

```asm
; Source    M   X   Instruction       Interpretation
03:9843   8   8   LDA $7F8325
03:9847   8   8   ORA $33
03:9849   8   8   STA $11           ; Combine the descriptor attribute byte and facing.
03:984B   8   8   LDX $02
03:984D   8   8   JSR ($98BF,X)     ; Index fourteen action words at $03:98BF. The action offset is already doubled.
03:9850   8   8   JSL $00D859       ; Update the presentation eligibility used by the receiver.
03:9854   8   8   LDA $27
03:9856   8   8   AND #$7F
03:9858   8   8   STA $3B           ; Save the low seven HP bits immediately before the weapon check.
03:985A   8   8   JSL $08D79A       ; The common receiver tests active player weapon records.
03:985E   8   8   BEQ $03:98A9      ; Zero skips new-hit setup but still updates an existing recoil.
03:9860   8   8   BPL $03:9874      ; Positive takes the nonlethal path. Negative enters death.
03:9862   8   8   LDA #$04
03:9864   8   8   STA $01           ; Set main state 4 and clear the action byte.
03:9866   8   8   STZ $02
03:9868   8   8   LDA #$06
03:986A   8   8   BIT $10
03:986C   8   8   BVC $03:9870      ; Mounted bit 6 changes the argument from 6 to 4.
03:986E   8   8   LDA #$04
03:9870   8   8   JML $08DFF5       ; Hand the selected argument to the shared death service.
```

### 03:9874

Process a nonlethal hit.

```asm
; Source    M   X   Instruction       Interpretation
03:9874   8   8   LDA #$0E
03:9876   8   8   TRB $11           ; Clear attribute bits $0E.
03:9878   8   8   BIT $10
03:987A   8   8   BVC $03:98A9      ; An unmounted pilot skips the mounted reaction.
03:987C   8   8   LDA $1F2D
03:987F   8   8   STA $3A           ; Save the weapon-derived direction for recoil and copy it to facing.
03:9881   8   8   STA $33
03:9883   8   8   LDA #$13
03:9885   8   8   JSR $8BD1         ; Attempt a type 1 effect $2C with parameter $13 and a link back to this record.
03:9888   8   8   LDA $1F2F
03:988B   8   8   CMP #$19
03:988D   8   8   BEQ $03:9893      ; Weapon IDs $19 and $1A take the alternate request branch.
03:988F   8   8   CMP #$1A
03:9891   8   8   BNE $03:9897      ; Other weapon IDs select the default branch.
03:9893   8   8   LDA #$34
03:9895   8   8   BRA $03:9899      ; Rejoin the common request call.
```

### 03:9897

Start a resistance interval and a recoil reaction, then continue ordinary body processing.

```asm
; Source    M   X   Instruction       Interpretation
03:9897   8   8   LDA #$0D
03:9899   8   8   JSL $00851E       ; Submit the selected request.
03:989D   8   8   LDA #$06
03:989F   8   8   STA $35           ; Write six before the same-update decrement.
03:98A1   8   8   LDA #$05
03:98A3   8   8   STA $28           ; Use receiver row 5 instead of 3.
03:98A5   8   8   LDA #$02
03:98A7   8   8   STA $32           ; Select the impulse calculation at byte offset 2.
03:98A9   8   8   JSR $9D8D         ; Run the timer immediately, reducing six to five on the hit update.
03:98AC   8   8   JSR $9D9A         ; Execute one recoil state.
03:98AF   8   8   LDA $11
03:98B1   8   8   AND #$3F
03:98B3   8   8   ORA $33
03:98B5   8   8   STA $11           ; Refresh the visible facing bits.
03:98B7   8   8   JSL $08D752       ; Check body contact after the reaction.
03:98BB   8   8   JML $08CD5E       ; Continue through the common actor tail.
```

### 03:9935

Choose the takeoff direction from the actual vehicle position.

```asm
; Source    M   X   Instruction       Interpretation
03:9935   8   8   LDX $03
03:9937   8   8   BNE $03:9966      ; Skip the initial impulse on later calls.
03:9939   8   8   INC $03
03:993B   8   8   LDA #$40
03:993D   8   8   STA $33           ; Default facing to bit 6 set.
03:993F   8   8   REP #$30
03:9941  16  16   LDA #$0100
03:9944  16  16   LDX $0CCD
03:9947  16  16   CPX $05           ; Compare the current shared vehicle X to the pilot X.
03:9949  16  16   BCS $03:9953      ; Vehicle at or right keeps velocity +$0100.
03:994B  16  16   LDA #$0040
03:994E  16  16   TRB $33           ; Vehicle left clears the facing bit and chooses -$0100.
03:9950  16  16   LDA #$FF00
03:9953  16  16   STA $1A           ; Set horizontal speed to one pixel per update.
03:9955  16  16   LDA #$0500
03:9958  16  16   STA $1C           ; Set upward velocity to five pixels per update.
03:995A  16  16   SEP #$30
03:995C   8   8   LDA #$04
03:995E   8   8   TRB $2B           ; Clear floor bit 2 before the same-call floor test.
03:9960   8   8   LDA #$1F
03:9962   8   8   JSL $08C690       ; Request the takeoff animation.
```

### 03:9966

On landing, check whether the shared vehicle is still claimable.

```asm
; Source    M   X   Instruction       Interpretation
03:9966   8   8   LDA $2B
03:9968   8   8   BIT #$04
03:996A   8   8   BEQ $03:999A      ; No floor contact goes straight to the arc integrator.
03:996C   8   8   JSR $9CE8         ; Test bit 6 in vehicle +$10, separate from its active byte.
03:996F   8   8   BNE $03:999A      ; A claimed vehicle selects action $14 and still executes the arc helper on this update.
03:9971   8   8   LDA #$40
03:9973   8   8   TSB $10           ; The unclaimed branch sets mounted bit 6.
03:9975   8   8   LDA #$30
03:9977   8   8   STA $27           ; Give the enemy 48 HP.
03:9979   8   8   STZ $0CC8         ; Clear four bytes at $0CC8..0CCB to remove the separate vehicle.
03:997C   8   8   STZ $0CC9
03:997F   8   8   STZ $0CCA
03:9982   8   8   STZ $0CCB
03:9985   8   8   REP #$21
03:9987  16   8   LDA $08
03:9989  16   8   ADC #$FFF8
03:998C  16   8   STA $08           ; Lift the pilot by eight pixels.
03:998E  16   8   LDA #$CD9E
03:9991  16   8   STA $20           ; Use the mounted body record.
03:9993  16   8   SEP #$20
03:9995   8   8   LDA #$04
03:9997   8   8   JMP $9E2E         ; Select action 4 and reset its phase.
```

### 03:999A

Finish a board attempt in flight or after a claim.

```asm
; Source    M   X   Instruction       Interpretation
03:999A   8   8   JSL $00D919       ; Apply the normal arc step, including the occupied landing branch.
03:999E   8   8   RTS
```

### 03:99C5

First mounted pause installs the mounted receiver.

```asm
; Source    M   X   Instruction       Interpretation
03:99C5   8   8   LDX $03
03:99C7   8   8   BNE $03:99E6      ; A nonzero phase skips setup.
03:99C9   8   8   INC $03
03:99CB   8   8   LDA #$40
03:99CD   8   8   TSB $10           ; Set mounted bit 6 even on the pre-mounted initialization branch.
03:99CF   8   8   REP #$20
03:99D1  16   8   LDA #$CD9E
03:99D4  16   8   STA $20           ; Install the mounted collision record.
03:99D6  16   8   SEP #$20
03:99D8   8   8   JSL $08CB42       ; Request a random byte and keep the low six bits.
03:99DC   8   8   AND #$3F
03:99DE   8   8   STA $34           ; Start the pause timer.
03:99E0   8   8   LDA #$00
03:99E2   8   8   JSL $08C690       ; Initialize the pause animation.
03:99E6   8   8   DEC $34           ; Immediately decrement the byte. Initial zero wraps to 255.
03:99E8   8   8   BNE $03:99EF      ; A remaining count continues to the floor check.
03:99EA   8   8   LDA #$0A
03:99EC   8   8   JMP $9E2E         ; Expiry selects the walk action.
```

### 03:99EF

Check support during a non-expired pause.

```asm
; Source    M   X   Instruction       Interpretation
03:99EF   8   8   LDA $2B
03:99F1   8   8   BIT #$04
03:99F3   8   8   BNE $03:99FE      ; Grounded returns with the timer running.
03:99F5   8   8   STZ $1C           ; Clear both bytes of upward speed for an unsupported fall.
03:99F7   8   8   STZ $1D
03:99F9   8   8   LDA #$16
03:99FB   8   8   JMP $9E2E         ; Select action $16.
```

### 03:99FE

Return to the active wrapper.

```asm
; Source    M   X   Instruction       Interpretation
03:99FE   8   8   RTS               ; Keep the current pause.
```

### 03:9CE8

Check the vehicle claim bit.

```asm
; Source    M   X   Instruction       Interpretation
03:9CE8   8   8   BIT $0CD8         ; In M8, BIT moves bit 6 of $0CD8 to V.
03:9CEB   8   8   BVC $03:9CF2      ; Clear means still available.
03:9CED   8   8   LDA #$14
03:9CEF   8   8   JMP $9E2E         ; Set action $14 with Z clear from the immediate load. The state setter uses only stores, preserving this result.
```

### 03:9CF2

Return the unclaimed result.

```asm
; Source    M   X   Instruction       Interpretation
03:9CF2   8   8   LDA #$00          ; Return A = 0 and Z set.
03:9CF4   8   8   RTS
```

### 03:9E2E

Set an action without disturbing condition flags.

```asm
; Source    M   X   Instruction       Interpretation
03:9E2E   8   8   STA $02           ; Store the even action offset.
03:9E30   8   8   STZ $03           ; Reset the phase to zero and preserve Z for the claim test.
03:9E32   8   8   RTS
```

### 03:9D8D

Count the temporary receiver row after the weapon check.

```asm
; Source    M   X   Instruction       Interpretation
03:9D8D   8   8   LDA $35
03:9D8F   8   8   BEQ $03:9D99      ; Zero leaves the row untouched.
03:9D91   8   8   DEC $35           ; The first decrement is on the same update that wrote six.
03:9D93   8   8   BNE $03:9D99      ; Keep row 5 until the last decrement.
03:9D95   8   8   LDA #$03
03:9D97   8   8   STA $28           ; Restore row 3 after the fifth later check in the absence of another qualifying hit.
03:9D99   8   8   RTS
```

### 03:9D9A

Dispatch the independent recoil phase.

```asm
; Source    M   X   Instruction       Interpretation
03:9D9A   8   8   LDX $32
03:9D9C   8   8   JMP ($9D9F,X)     ; Use byte offsets 0, 2 and 4. Zero jumps to the RTS shared with the setup path.
```

### 03:9DA5

Convert HP lost into a capped signed recoil velocity.

```asm
; Source    M   X   Instruction       Interpretation
03:9DA5   8   8   LDA #$04
03:9DA7   8   8   STA $32           ; Schedule integration for the next update.
03:9DA9   8   8   STZ $31           ; Reset the count of grounded secondary effects.
03:9DAB   8   8   LDA $27
03:9DAD   8   8   AND #$7F
03:9DAF   8   8   STA $0000         ; Save current HP without bit 7.
03:9DB2   8   8   LDA $3B
03:9DB4   8   8   SEC
03:9DB5   8   8   SBC $0000         ; Subtract it from the pre-hit byte in M8.
03:9DB8   8   8   REP #$20
03:9DBA  16   8   AND #$00FF
03:9DBD  16   8   XBA               ; Move the unsigned difference into the high byte of the fixed-point word.
03:9DBE  16   8   CMP #$0800
03:9DC1  16   8   BCC $03:9DC6      ; Magnitudes below eight pixels per update pass through.
03:9DC3  16   8   LDA #$0700        ; Cap at seven pixels per update.
03:9DC6  16   8   BIT $39           ; M16 BIT at +$39 tests bit 6 of +$3A through V.
03:9DC8  16   8   BVC $03:9DCE      ; Direction zero retains a positive impulse. Direction $40 negates it.
03:9DCA  16   8   EOR #$FFFF
03:9DCD  16   8   INC A
03:9DCE  16   8   STA $36           ; Store the pending impulse. The setup update performs no recoil integration.
03:9DD0  16   8   SEP #$20
03:9DD2   8   8   RTS               ; Also the phase-zero return. It enters with M8 from either route.
```

### 03:9DD3

Temporarily replace the action velocities and accelerations for recoil.

```asm
; Source    M   X   Instruction       Interpretation
03:9DD3   8   8   REP #$30
03:9DD5  16  16   LDX $1A           ; Save ordinary horizontal speed in X.
03:9DD7  16  16   LDA $36
03:9DD9  16  16   STA $1A           ; Swap recoil speed into the active velocity.
03:9DDB  16  16   STX $36           ; Keep the ordinary X speed in +$36 for restoration.
03:9DDD  16  16   LDA $1C
03:9DDF  16  16   STA $38           ; Save and then clear ordinary vertical velocity.
03:9DE1  16  16   STZ $1C
03:9DE3  16  16   LDA #$4040
03:9DE6  16  16   STA $1E           ; Set both acceleration bytes to $40.
03:9DE8  16  16   SEP #$30
03:9DEA   8   8   LDA $2B
03:9DEC   8   8   BIT #$04          ; Test floor contact bit 2.
```

### 03:9DEE

Handle grounded effects and the negative recoil direction.

```asm
; Source    M   X   Instruction       Interpretation
03:9DEE   8   8   BEQ $03:9DF3      ; Off the ground, skip the secondary request.
03:9DF0   8   8   JSR $8C66         ; Attempt effect $09 on eligible global frames.
03:9DF3   8   8   LDA $3A
03:9DF5   8   8   STA $33           ; Override facing with the saved direction.
03:9DF7   8   8   BIT $3A
03:9DF9   8   8   BVC $03:9E01      ; Bit 6 clear chooses horizontal subtraction.
03:9DFB   8   8   JSL $00D93A       ; For negative recoil add $40 to the signed speed, then integrate.
03:9DFF   8   8   BRA $03:9E05      ; Rejoin the shared magnitude check.
```

### 03:9E01

Decay positive horizontal recoil.

```asm
; Source    M   X   Instruction       Interpretation
03:9E01   8   8   JSL $00D919       ; Subtract $40 from the horizontal word and integrate. Both helpers also subtract $40 from the temporary upward speed.
```

### 03:9E05

Test the decayed magnitude and restore ordinary action velocities.

```asm
; Source    M   X   Instruction       Interpretation
03:9E05   8   8   REP #$20
03:9E07  16   8   LDA $1A
03:9E09  16   8   BPL $03:9E0F      ; Use absolute magnitude for the stop check.
03:9E0B  16   8   EOR #$FFFF
03:9E0E  16   8   INC A
03:9E0F  16   8   CMP #$0040
03:9E12  16   8   BCS $03:9E18      ; At exactly $0040 the reaction remains scheduled. A smaller result ends it.
03:9E14  16   8   LDX #$00
03:9E16  16   8   STX $32           ; Clear the phase with a byte index before widening X.
03:9E18  16   8   REP #$10
03:9E1A  16  16   LDX $36           ; Recover the original horizontal speed.
03:9E1C  16  16   LDA $1A
03:9E1E  16  16   STA $36           ; Save the decayed recoil speed for the next update.
03:9E20  16  16   STX $1A           ; Restore horizontal action speed.
03:9E22  16  16   LDA $38
03:9E24  16  16   STA $1C           ; Restore upward speed. The position displacement remains.
03:9E26  16  16   LDA #$0040
03:9E29  16  16   STA $1E           ; Reset both acceleration bytes to the fixed word $0040.
03:9E2B  16  16   SEP #$30
03:9E2D   8   8   RTS
```

### 03:8C66

Admit up to four grounded effects per reaction.

```asm
; Source    M   X   Instruction       Interpretation
03:8C66   8   8   LDA $31
03:8C68   8   8   CMP #$04
03:8C6A   8   8   BCS $03:8C95      ; Stop after four successful allocations.
03:8C6C   8   8   LDA $09CC
03:8C6F   8   8   BIT #$03
03:8C71   8   8   BNE $03:8C95      ; Require the low two bits of $09CC to be zero.
03:8C73   8   8   JSL $00DA97       ; The common effect allocator returns X16 on both success and failure.
```

### 03:8C77

Initialize a successful grounded effect.

```asm
; Source    M   X   Instruction       Interpretation
03:8C77   8  16   BNE $03:8C95      ; A full pool does not consume the count.
03:8C79   8  16   INC $31           ; Increment the count only after finding a free slot.
03:8C7B   8  16   INC $0000,X       ; Activate the slot.
03:8C7E   8  16   LDA #$09
03:8C80   8  16   STA $000A,X       ; Install type 1 ID $09.
03:8C83   8  16   STZ $000B,X       ; Set its parameter to zero.
03:8C86   8  16   REP #$21
03:8C88  16  16   LDA $08
03:8C8A  16  16   ADC #$001C
03:8C8D  16  16   STA $0008,X       ; Place its Y 28 pixels below the actor before recoil integration.
03:8C90  16  16   LDA $05
03:8C92  16  16   STA $0005,X       ; Copy the integer X word.
```

### 03:8C95

Return from the optional effect request.

```asm
; Source    M   X   Instruction       Interpretation
03:8C95  16  16   SEP #$30          ; Force both widths to eight. Early exits may arrive with M8 or X8 already set.
03:8C97   8   8   RTS
```

### 03:8BD1

Start the optional mounted-hit effect.

```asm
; Source    M   X   Instruction       Interpretation
03:8BD1   8   8   STA $0000         ; Save the caller argument in scratch.
03:8BD4   8   8   JSL $00DA97       ; Allocate from the type 1 pool, returning X16.
```

### 03:8BD8

Link a successful hit effect to this enemy.

```asm
; Source    M   X   Instruction       Interpretation
03:8BD8   8  16   BNE $03:8BFC      ; Failure bypasses all effect writes.
03:8BDA   8  16   INC $0000,X       ; Activate the selected slot.
03:8BDD   8  16   LDA #$2C
03:8BDF   8  16   STA $000A,X       ; Assign effect ID $2C.
03:8BE2   8  16   LDA $0000
03:8BE5   8  16   STA $000B,X       ; Copy the saved parameter, $13 on this path.
03:8BE8   8  16   LDA #$04
03:8BEA   8  16   STA $0012,X       ; Select local draw offset 4.
03:8BED   8  16   LDA $11
03:8BEF   8  16   ORA $33
03:8BF1   8  16   STA $0011,X       ; Combine attributes with facing.
03:8BF4   8  16   REP #$20
03:8BF6  16  16   TDC
03:8BF7  16  16   STA $000C,X       ; Write the caller direct-page address into effect +$0C as a word.
03:8BFA  16  16   SEP #$20
03:8BFC   8  16   SEP #$10          ; Restore byte indices.
03:8BFE   8   8   RTS
```

### 08:DA9B

Resolve the current damage row on the shared weapon-hit path from $08:D7C1.

```asm
; Source    M   X   Instruction       Interpretation
08:DA9B   8  16   REP #$20
08:DA9D  16  16   STX $1F30         ; Remember the weapon record. X is a word index.
08:DAA0  16  16   LDA $000A,X
08:DAA3  16  16   AND #$00FF
08:DAA6  16  16   STA $0000         ; Cache its one-byte weapon ID in word scratch.
08:DAA9  16  16   CMP #$0007
08:DAAC  16  16   BNE $08:DAB2      ; Only ID 7 also captures the target direct page at weapon +$38.
08:DAAE  16  16   TDC
08:DAAF  16  16   STA $0038,X
08:DAB2  16  16   LDA $28
08:DAB4  16  16   AND #$00FF        ; Keep the low byte of the enemy resistance index.
08:DAB7  16  16   ASL A
08:DAB8  16  16   TAY
08:DAB9  16  16   LDA $F3A4,Y       ; Read a displacement at $06:F3A4 plus twice the row. Rows 3 and 5 give $0124 and $008C.
08:DABC  16  16   CLC
08:DABD  16  16   ADC $0000         ; Add the weapon ID as a byte displacement, not a word index.
08:DAC0  16  16   TAY
08:DAC1  16  16   SEP #$20
08:DAC3   8  16   STZ $0005
08:DAC6   8  16   LDA $0000
08:DAC9   8  16   STA $1F2F         ; Save the weapon ID for the actor response.
08:DACC   8  16   LDA #$01
08:DACE   8  16   STA $0004         ; Default to a positive return code.
08:DAD1   8  16   LDA #$00
08:DAD3   8  16   XBA
08:DAD4   8  16   LDA $F3A4,Y       ; Read the row entry relative to $06:F3A4 again.
08:DAD7   8  16   BPL $08:DAE7      ; Nonnegative values take the direct damage path. High-bit values use a separate policy.
```

### 08:DAE7

Interpret ordinary nonnegative resistance entries.

```asm
; Source    M   X   Instruction       Interpretation
08:DAE7   8  16   BNE $08:DAEC      ; A positive entry keeps the return code.
08:DAE9   8  16   STZ $0004         ; Zero substitutes a no-reaction result.
08:DAEC   8  16   LDA $1F2F
08:DAEF   8  16   CMP #$19
08:DAF1   8  16   BEQ $08:DAF7      ; Weapon $19 uses the same request path as $1A.
08:DAF3   8  16   CMP #$1A
08:DAF5   8  16   BNE $08:DAFD      ; Other weapon IDs skip that request.
08:DAF7   8  16   LDA #$34
08:DAF9   8  16   JSL $00851E
08:DAFD   8  16   LDA $27
08:DAFF   8  16   AND #$7F
08:DB01   8  16   SEC
08:DB02   8  16   SBC $F3A4,Y       ; Subtract the damage byte from masked HP.
08:DB05   8  16   BMI $08:DB28      ; Negative or zero HP takes the lethal return path.
08:DB07   8  16   BEQ $08:DB28
08:DB09   8  16   STA $27           ; Retain positive HP for the subsequent recoil calculation.
```

### 08:DB28

Encode lethal damage and mark the receiver.

```asm
; Source    M   X   Instruction       Interpretation
08:DB28   8  16   STZ $27           ; Clear HP before setting the hit bit.
08:DB2A   8  16   LDA #$FF
08:DB2C   8  16   STA $0004         ; Return $FF through the saved result byte.
08:DB2F   8  16   LDA #$06
08:DB31   8  16   STA $0001,X       ; Set weapon state 6.
08:DB34   8  16   LDA #$80
08:DB36   8  16   TSB $27           ; Set target HP bit 7. The recoil arithmetic masks this bit.
```

### 08:DB38

Derive recoil direction from weapon horizontal velocity.

```asm
; Source    M   X   Instruction       Interpretation
08:DB38   8  16   LDA #$00
08:DB3A   8  16   STA $1F2D         ; Default to zero for positive horizontal velocity.
08:DB3D   8  16   LDY $001A,X
08:DB40   8  16   BEQ $08:DB4B      ; A zero velocity needs a position comparison.
08:DB42   8  16   BPL $08:DB54      ; A positive word keeps direction zero.
08:DB44   8  16   LDA #$40
08:DB46   8  16   STA $1F2D         ; A negative word sets direction $40.
08:DB49   8  16   BRA $08:DB54      ; Continue into the common receiver tail.
```

### 08:DB4B

Handle a stationary weapon.

```asm
; Source    M   X   Instruction       Interpretation
08:DB4B   8  16   LDY $0005,X
08:DB4E   8  16   CPY $05
08:DB50   8  16   BCC $08:DB54      ; Weapon left of the target preserves direction zero.
08:DB52   8  16   BRA $08:DB44      ; Equal or greater X selects direction $40.
```

### 03:9C9B

Start a death interval based on mounted bit 6.

```asm
; Source    M   X   Instruction       Interpretation
03:9C9B   8   8   LDX $02
03:9C9D   8   8   BNE $03:9CB7      ; An existing death counter proceeds to the decrement.
03:9C9F   8   8   INC $02
03:9CA1   8   8   LDA #$01
03:9CA3   8   8   STA $34           ; Use one update for the pilot.
03:9CA5   8   8   BIT $10
03:9CA7   8   8   BVC $03:9CB6      ; Skip the three additional effect requests for an unmounted death.
03:9CA9   8   8   LDA #$1E
03:9CAB   8   8   STA $34           ; Use thirty updates when mounted.
03:9CAD   8   8   JSR $8B11         ; Invoke the first mounted effect group.
03:9CB0   8   8   JSR $8B02         ; Invoke the second request.
03:9CB3   8   8   JSR $8B7C         ; Invoke the final group. Initialization does not decrement the counter.
03:9CB6   8   8   RTL
```

### 03:9CB7

Finish the death sequence when the countdown reaches zero.

```asm
; Source    M   X   Instruction       Interpretation
03:9CB7   8   8   DEC $34
03:9CB9   8   8   BNE $03:9CC3      ; Nonzero continues the delayed effects.
03:9CBB   8   8   JSL $08E0F0       ; Call the final effect service.
03:9CBF   8   8   JML $00DB4B       ; Tail-call the camera-link release path.
```

### 03:9CC3

Prepare death-effect arguments on each remaining update.

```asm
; Source    M   X   Instruction       Interpretation
03:9CC3   8   8   REP #$20
03:9CC5  16   8   LDA #$FFF0
03:9CC8  16   8   STA $0000         ; Set the first scratch word to -16.
03:9CCB  16   8   LDA #$FFE0
03:9CCE  16   8   STA $0002         ; Set the second to -32.
03:9CD1  16   8   LDA #$001F
03:9CD4  16   8   STA $0004         ; Set the third to 31.
03:9CD7  16   8   LDA #$003F
03:9CDA  16   8   STA $0006         ; Set the fourth to 63.
03:9CDD  16   8   SEP #$20
03:9CDF   8   8   LDA #$07
03:9CE1   8   8   STA $0008         ; Set the trailing byte to seven.
03:9CE4   8   8   JML $08E10B       ; Tail-call the shared effect service with these arguments.
```

## Sources

- `docs/enemies/native/review/X2-RideroidG.md`
- `XSharp.Enemies.X2/Enemies/Functional/RideroidG.cs`
- `XSharp.Enemies.X2/Enemies/Functional/RideroidGMotion.cs`
- `XSharp.Enemies.X2/Roster.cs`
- `XSharp.Tests/X2RideroidGReviewTests.cs`
- `XSharp.Enemies.X2/X2ActorDispatcher.cs`
- `XSharp.Enemies.X2/X2ActorDispatcher.Rabbit.cs`
- `XSharp.Objects.X2/RabbitRideArmor.cs`
- `XSharp.Tests/RabbitRideArmorIntegrationTests.cs`
- `XSharp.Tests/X2RabbitCameraSlotTests.cs`
- `tools/parity/test_x2_bank03_rabbit_slots.py`
- `docs/parity/x2-rabbit-ride-armor.md`
- `MegaEDXCore/MegaEDX/MMXCore.cs`

## Open questions

- The X2 objects module handles subtype 1. With original slots enabled, the enemy module reserves its transient record in the camera pass and resolves duplicate pilots in native slot order. Controlled tests cover saturation, pending competitors and live or imported opponents. Actual route occupancy, interleaving with unrelated child allocations and the singleton’s residual vertical fraction still need comparison.
- The driver and fist have separate collision records, and a full player-weapon pool suppresses the fist. Debris timing, exact terrain corner corrections and stage-specific lifetime still require complete route comparisons.
- RideroidGMotion has no corresponding temporary resistance row, recoil velocity swap or grounded effect counter. Shared host damage, terrain responses, all attack-specific handlers and visible timing were not compared in play. The reviewed activation paths do not establish which placements coexist.
