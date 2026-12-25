# X2 — Player release requests and Flame Stag impact ordering

In X2 USA, $08:DC3C is a conditional action request writer. With $0A7D bit 4 clear it zeroes $0A08, queues $88 and drops the saved-phase flag. Bit 4 set skips all three writes. Crystal Snail instead uses $08:DC55, which omits both the guard and the $0A08 clear. A Flame Stag slam makes the release call before setting damage to five and calling $08:DBE4. This immediately replaces $88 with $8E, or $8C on lethal damage. A pending value is not a dispatched state. The next eligible player pass filters it, strips bit 7, resets the phase and dispatches through a bank $08 word table. The boss and projectile routes use byte A and indices. The release and hit helpers explicitly select byte widths and restore the saved processor status. The player pass uses direct page $09D8. The player movement table is interpreted with the startup DBR $06 set by $00:8036 through $00:803B. The indexed jumps use the program bank. These are static CPU observations.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player RAM | $0A7B | 1 | Pending player action at direct-page +$A3. Bit 7 marks a request and bits 0 through 6 hold an even action offset. Each writer replaces the whole byte. | `08:DC4B`, `08:DC5A`, `08:DBBC`, `08:DBD0`, `08:DBF1`, `08:DC20` |
| Player RAM | $0A7D | 1 | Flags at +$A5. Bit 4 suppresses the guarded release. Bit 7 requests restoration of the saved phase and is cleared by the capture, release and hurt request writers. | `08:DC3F`, `08:DC50`, `08:DC5F`, `08:DBF6` |
| Player RAM | $0A07 | 1 | Player +$2F, set to eight by the two capture paths and hit entry. | `08:DBB1`, `08:DBCB`, `08:DBEC` |
| Player RAM | $0A08 | 1 | Player +$30. Full capture writes eight, admitted release clears it and the hit writer increments it modulo 256. | `08:DBB4`, `08:DC46`, `08:DBE7` |
| Player RAM | $09FE | 1 | Requested damage before armor, in integer HP. | `08:DBF9` |
| Player RAM | $09FF | 1 | Player HP in bits 0 through 6. Bit 7 is set on the reviewed hit exits, including zero remaining HP. | `08:DC0B`, `08:DC14`, `08:DC1B`, `08:DC2A`, `08:DC31` |
| Equipment RAM | $1FD0 | 1 | Bit 2 selects damage reduction and also changes hurt motion setup. | `08:DC01` |
| Absolute scratch | $0000 | 1 | Byte damage argument before and after the optional adjustment. This access is absolute, independent of actor direct page. | `08:DBFE`, `08:DA15`, `08:DA24`, `08:DC11` |
| Flame Stag body | +$3B | 1 | Signed lift countdown. Positive means lift, zero triggers a single release, negative suppresses both. | `04:CB40`, `04:CB46`, `04:CB59` |
| Flame Stag body | +$3C | 1 | Signed attachment latch. Zero is unattached, positive enables impact testing and negative suppresses reattachment. | `04:C84C`, `04:C86C`, `04:CB60`, `04:CB6A` |
| Magna Centipede throw child | +$0C | 2 | Owner slot base used as a 16-bit index in the current data bank. | `04:B2CC`, `04:B2CE`, `04:B2D3` |
| Magna Centipede body | +$36 | 1 | Bit zero records pending cleanup. Both the child and the body clear it before calling the guarded player writer. | `04:B70D`, `04:B2D3` |
| Crystal trap room RAM | $1F55 | 1 | Capture claim written as $08 and cleared on struggle completion. | `02:DA29`, `02:DA3A`, `02:DBD1` |
| Player direct page $09D8 | +$02 | 1 | Current action as an even byte offset. An incoming $88 selects $08, $8E selects $0E and $8C selects $0C if admitted. | `08:962F`, `08:B99E`, `08:C664`, `08:B509` |
| Player direct page $09D8 | +$03 | 1 | Current phase. A normal state request resets it before dispatch. | `08:C666`, `08:962B`, `08:99CD`, `08:99D8` |
| Player direct page $09D8 | +$A5 | 1 | Same $0A7D byte as the release guard. Action $42 sets bit 4 on entry. On terminal exit it clears bit 4 and consumes bit 5, which can be set by the closing helper. | `08:B451`, `08:B4FB`, `08:B4FD`, `08:B505`, `08:DCFE` |
| Player direct page $09D8 | +$1A | 2 | Horizontal velocity in signed units of 1/256 pixel per dispatched visit. Facing controls whether the table value is negated. | `08:BE8C` |
| Player direct page $09D8 | +$1C | 2 | Positive-up 8.8 velocity initialized from the hurt row and shifted right once for armor. | `08:BE91`, `08:9A0F` |
| Movement table under DBR $06 | $AE5D + 3 * action | 6 | Row for an even action offset. Two little-endian speed words followed by an acceleration byte. The sixth byte is not read by this helper. No bound check in the loader. | `08:BE7B`, `08:BE81`, `08:BE8E`, `08:BE95` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:DC09` | `15 DA` | `08` | `08:DA15` | `08:DC08` | Apply armor to the pending nonzero damage byte. |
| `04:C6DE` | `B9 C7` | `04` | `04:C7B9` | `04:C6D5` | Phase offset $06, capture marker. |
| `04:C6E6` | `48 C8` | `04` | `04:C848` | `04:C6D5` | Phase offset $0E, slam. |
| `04:C7C6` | `AC DB 08` | encoded | `08:DBAC` | `04:C7C5` | Queue full capture. |
| `04:C86F` | `3C DC 08` | encoded | `08:DC3C` | `04:C86E` | Guarded release before slam damage. |
| `04:C878` | `E4 DB 08` | encoded | `08:DBE4` | `04:C877` | Queue and resolve the impact response. |
| `04:C8AD` | `39 CB` | `04` | `04:CB39` | `04:C8AC` | Run lift logic after the slam. |
| `04:C8B0` | `60 CB` | `04` | `04:CB60` | `04:C8AF` | Run attachment after lift. |
| `04:CB5C` | `3C DC 08` | encoded | `08:DC3C` | `04:CB5B` | Release after the lift countdown. |
| `04:C119` | `3C DC 08` | encoded | `08:DC3C` | `04:C118` | Guarded release on defeat. |
| `04:C11D` | `DD DC 08` | encoded | `08:DCDD` | `04:C11C` | Conditional lock request after the release. |
| `04:C1AA` | `3C DC 08` | encoded | `08:DC3C` | `04:C1A9` | Guarded release on recoil. |
| `04:B710` | `3C DC 08` | encoded | `08:DC3C` | `04:B70F` | Owner-side Magna Centipede release. |
| `04:B295` | `BB B2` | `04` | `04:B2BB` | `04:B290` | Active throw lifetime offset $02. |
| `04:B2D9` | `3C DC 08` | encoded | `08:DC3C` | `04:B2D8` | Child-side Magna Centipede release via JML. |
| `02:DA42` | `C6 DB 08` | encoded | `08:DBC6` | `02:DA41` | Crystal capture variant. |
| `02:DB1C` | `B9 DB` | `02` | `02:DBB9` | `02:DB13` | Crystal phase $06, struggle. |
| `02:DBD5` | `55 DC 08` | encoded | `08:DC55` | `02:DBD4` | Unguarded crystal release. |
| `08:9616` | `9E B9` | `08` | `08:B99E` | `08:9615` | Filter pending action. |
| `08:961F` | `64 C6` | `08` | `08:C664` | `08:961E` | Store the admitted action and reset the phase. |
| `08:963C` | `A2 98` | `08` | `08:98A2` | `08:9631` | Release request $88 selects action $08. |
| `08:9640` | `32 A6` | `08` | `08:A632` | `08:9631` | Lethal request $8C selects action $0C. |
| `08:9642` | `CD 99` | `08` | `08:99CD` | `08:9631` | Hurt request $8E selects action $0E. |
| `08:964A` | `26 A7` | `08` | `08:A726` | `08:9631` | Capture request $96 selects action $16. |
| `08:9652` | `3E A7` | `08` | `08:A73E` | `08:9631` | Closing request $9E selects action $1E. |
| `08:99D2` | `D6 99` | `08` | `08:99D6` | `08:99CF` | Hurt phase $00, setup. |
| `08:99D4` | `1A 9A` | `08` | `08:9A1A` | `08:99CF` | Hurt phase $02, continued motion. |
| `08:9A02` | `74 BE` | `08` | `08:BE74` | `08:9A01` | Initialize the selected action's movement. |
| `08:9676` | `3A B4` | `08` | `08:B43A` | `08:9631` | Action $42 controls the release guard. |
| `08:B43F` | `4B B4` | `08` | `08:B44B` | `08:B43C` | Guard phase $00. |
| `08:B449` | `E4 B4` | `08` | `08:B4E4` | `08:B43C` | Guard phase $0A. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:DC3C

Request release unless player flag $10 is set.

```asm
; Source    M   X   Instruction       Interpretation
08:DC3C   8   8   PHP               ; Save caller status before forcing byte A and index widths.
08:DC3D   8   8   SEP #$30
08:DC3F   8   8   LDA $0A7D         ; Read the player flags without depending on the caller's direct page.
08:DC42   8   8   BIT #$10
08:DC44   8   8   BNE $08:DC53      ; Bit 4 set bypasses every player write. There is no HP or owner test here.
08:DC46   8   8   STZ $0A08         ; Clear the player byte at +$30.
08:DC49   8   8   LDA #$88
08:DC4B   8   8   STA $0A7B         ; Set request valid and select action $08.
08:DC4E   8   8   LDA #$80
08:DC50   8   8   TRB $0A7D         ; Clear only bit 7, disabling saved-phase restoration.
08:DC53   8   8   PLP               ; Restore caller flags and widths. Z is not a release result.
```

### 08:DC54

Return from guarded release.

```asm
; Source    M   X   Instruction       Interpretation
08:DC54   8   8   RTL               ; The reviewed callers entered with byte A and indices.
```

### 08:DC55

Request release unconditionally for the crystal trap.

```asm
; Source    M   X   Instruction       Interpretation
08:DC55   8   8   PHP
08:DC56   8   8   SEP #$30          ; Force byte widths after saving status.
08:DC58   8   8   LDA #$88
08:DC5A   8   8   STA $0A7B         ; Queue $88 without the $0A7D bit 4 test or the $0A08 clear.
08:DC5D   8   8   LDA #$80
08:DC5F   8   8   TRB $0A7D         ; Disable saved-phase restoration.
08:DC62   8   8   PLP               ; Restore caller status.
```

### 08:DC63

Return to the trap update.

```asm
; Source    M   X   Instruction       Interpretation
08:DC63   8   8   RTL               ; Return with the saved byte widths.
```

### 08:DBAC

Queue the capture state used by Flame Stag.

```asm
; Source    M   X   Instruction       Interpretation
08:DBAC   8   8   PHP
08:DBAD   8   8   SEP #$30          ; Select byte accumulator and index registers.
08:DBAF   8   8   LDA #$08
08:DBB1   8   8   STA $0A07         ; Set player +$2F to eight.
08:DBB4   8   8   STA $0A08         ; Set +$30 to eight as well.
08:DBB7   8   8   STZ $0A60         ; Clear player +$88.
08:DBBA   8   8   LDA #$96
08:DBBC   8   8   STA $0A7B         ; Queue action $16 with bit 7 set.
08:DBBF   8   8   LDA #$80
08:DBC1   8   8   TRB $0A7D         ; Discard any saved-phase override.
08:DBC4   8   8   PLP               ; Restore caller status.
```

### 08:DBC5

Return from the capture writer.

```asm
; Source    M   X   Instruction       Interpretation
08:DBC5   8   8   RTL               ; Return to the boss in byte mode.
```

### 08:DBC6

Queue the crystal capture variant.

```asm
; Source    M   X   Instruction       Interpretation
08:DBC6   8   8   PHP
08:DBC7   8   8   SEP #$30          ; Select byte widths.
08:DBC9   8   8   LDA #$08
08:DBCB   8   8   STA $0A07         ; Write +$2F only. This variant leaves +$30 and +$88 unchanged.
08:DBCE   8   8   LDA #$96
08:DBD0   8   8   STA $0A7B         ; Queue the same action $16.
08:DBD3   8   8   LDA #$80
08:DBD5   8   8   TRB $0A7D         ; Drop the saved-phase flag.
08:DBD8   8   8   PLP               ; Restore caller status.
```

### 08:DBD9

Return from the crystal capture writer.

```asm
; Source    M   X   Instruction       Interpretation
08:DBD9   8   8   RTL               ; Return to the projectile in byte mode.
```

### 08:DBE4

Replace any earlier release request, then debit player HP.

```asm
; Source    M   X   Instruction       Interpretation
08:DBE4   8   8   PHP
08:DBE5   8   8   SEP #$30          ; Force byte A and indices.
08:DBE7   8   8   INC $0A08         ; Increment +$30. After an unblocked release, zero becomes one.
08:DBEA   8   8   LDA #$08
08:DBEC   8   8   STA $0A07         ; Set +$2F to eight.
08:DBEF   8   8   LDA #$8E
08:DBF1   8   8   STA $0A7B         ; Replace the pending byte with hurt request $8E even when the release writer was blocked.
08:DBF4   8   8   LDA #$80
08:DBF6   8   8   TRB $0A7D         ; Remove the saved-phase override.
08:DBF9   8   8   LDA $09FE
08:DBFC   8   8   BEQ $08:DC2F      ; Zero requested damage bypasses subtraction but keeps the hurt request.
08:DBFE   8   8   STA $0000         ; Save the requested damage in an absolute scratch byte.
08:DC01   8   8   LDA $1FD0
08:DC04   8   8   BIT #$04
08:DC06   8   8   BEQ $08:DC0B      ; With armor bit 2 clear use the full amount.
08:DC08   8   8   JSR $DA15         ; Armor scales the nonzero amount in scratch. Five becomes four.
08:DC0B   8   8   LDA $09FF
08:DC0E   8   8   AND #$7F          ; Discard the old HP marker before subtracting.
08:DC10   8   8   SEC
08:DC11   8   8   SBC $0000
08:DC14   8   8   STA $09FF         ; Store the byte result before classifying it.
08:DC17   8   8   BEQ $08:DC1B      ; Zero goes to defeat.
08:DC19   8   8   BPL $08:DC2F      ; Only a nonzero result with N clear reaches the nonlethal exit.
08:DC1B   8   8   STZ $09FF         ; Clamp the lethal result to zero.
08:DC1E   8   8   LDA #$8C
08:DC20   8   8   STA $0A7B         ; Replace $8E with defeat request $8C.
08:DC23   8   8   LDA #$80
08:DC25   8   8   TRB $0A7D         ; Clear the saved-phase flag.
08:DC28   8   8   LDA #$80
08:DC2A   8   8   TSB $09FF         ; Mark the new HP byte by setting bit 7. Lethal HP reads as $80.
08:DC2D   8   8   PLP               ; Restore saved status.
```

### 08:DC2E

Return from the lethal HP path.

```asm
; Source    M   X   Instruction       Interpretation
08:DC2E   8   8   RTL               ; The caller resumes with byte A and indices.
```

### 08:DC2F

Mark HP on the nonlethal or zero-amount path.

```asm
; Source    M   X   Instruction       Interpretation
08:DC2F   8   8   LDA #$80
08:DC31   8   8   TSB $09FF         ; Set bit 7 and preserve the low seven HP bits.
08:DC34   8   8   LDA #$0D
08:DC36   8   8   JSL $008549       ; Submit the common feedback request.
08:DC3A   8   8   PLP               ; Restore caller status.
```

### 08:DC3B

Return from the nonlethal HP path.

```asm
; Source    M   X   Instruction       Interpretation
08:DC3B   8   8   RTL               ; The earlier $8E action request is still present locally.
```

### 08:DA15

Adjust positive byte damage for player armor.

```asm
; Source    M   X   Instruction       Interpretation
08:DA15   8   8   LDA $0000
08:DA18   8   8   DEC A             ; Reduce the incoming positive amount by one.
08:DA19   8   8   CMP #$01
08:DA1B   8   8   BCS $08:DA1F      ; Keep results of one or greater.
08:DA1D   8   8   LDA #$01          ; Floor the zero result at one.
08:DA1F   8   8   CMP #$05
08:DA21   8   8   BCC $08:DA24      ; Skip the second decrement when the first result is below five.
08:DA23   8   8   DEC A             ; Original values of at least six lose one more point.
08:DA24   8   8   STA $0000         ; Return the adjusted byte in scratch.
08:DA27   8   8   RTS
```

### 04:C6D3

Dispatch Flame Stag carry phases with byte indices.

```asm
; Source    M   X   Instruction       Interpretation
04:C6D3   8   8   LDX $03           ; Read an even action phase.
04:C6D5   8   8   JMP ($C6D8,X)     ; Select one of eleven bank $04 words. Offsets $06 and $0E reach capture and slam.
```

### 04:C7B9

Capture on the animation marker.

```asm
; Source    M   X   Instruction       Interpretation
04:C7B9   8   8   BIT $0F
04:C7BB   8   8   BVC $04:C7C9      ; Without marker bit 6, only advance the script.
04:C7BD   8   8   LDA #$08
04:C7BF   8   8   STA $03           ; Select phase $08.
04:C7C1   8   8   LDA #$0F
04:C7C3   8   8   STA $34           ; Seed the wait byte to fifteen.
04:C7C5   8   8   JSL $08DBAC       ; Queue capture before the later slam.
04:C7C9   8   8   JSL $08C673       ; Advance the script.
04:C7CD   8   8   RTS
```

### 04:C848

Probe below the attached player before checking the boss landing.

```asm
; Source    M   X   Instruction       Interpretation
04:C848   8   8   JSL $00D98D       ; Apply the movement helper before testing the attachment.
04:C84C   8   8   LDA $3C
04:C84E   8   8   BMI $04:C881      ; A negative latch marks an earlier release.
04:C850   8   8   BEQ $04:C881      ; Zero also skips the impact probe.
04:C852   8   8   STZ $29           ; Probe at horizontal offset zero.
04:C854   8   8   LDA #$28
04:C856   8   8   STA $2A           ; Probe 40 integer pixels below the actor center.
04:C858   8   8   JSL $08CB5C       ; Sample the terrain material.
04:C85C   8   8   CMP #$00
04:C85E   8   8   BEQ $04:C881      ; A zero material skips release and damage.
04:C860   8   8   LDA #$20
04:C862   8   8   LDX #$02
04:C864   8   8   LDY #$01
04:C866   8   8   JSL $08DFB2       ; Start the first shake.
04:C86A   8   8   LDA #$FF
04:C86C   8   8   STA $3C           ; Set the local latch to $FF before the player calls.
04:C86E   8   8   JSL $08DC3C       ; Try to queue $88. A later write can replace this even before returning to the player scheduler.
04:C872   8   8   LDA #$05
04:C874   8   8   STA $09FE         ; Set the raw player damage request to five.
04:C877   8   8   JSL $08DBE4       ; Queue hurt and debit HP, potentially replacing hurt with defeat.
04:C87B   8   8   LDA #$22
04:C87D   8   8   JSL $00851E       ; Submit impact feedback.
04:C881   8   8   REP #$20
04:C883  16   8   LDA #$F400
04:C886  16   8   CMP $1C
04:C888  16   8   BMI $04:C88C      ; Use the sign of $F400 minus upward speed to select the downward limit.
04:C88A  16   8   STA $1C           ; Limit the downward component to twelve pixels per visit in the expected speed range.
04:C88C  16   8   SEP #$20
04:C88E   8   8   JSL $08CD5E       ; Correct the actor position after the contact test.
04:C892   8   8   LDA $2B
04:C894   8   8   AND #$04
04:C896   8   8   BEQ $04:C8AC      ; No floor bit skips the separate landing response.
04:C898   8   8   LDA #$10
04:C89A   8   8   STA $03           ; Select phase $10.
04:C89C   8   8   LDA #$12
04:C89E   8   8   JSL $08C690       ; Select the landing script.
04:C8A2   8   8   LDA #$20
04:C8A4   8   8   LDX #$02
04:C8A6   8   8   LDY #$01
04:C8A8   8   8   JSL $08DFB2       ; Restart the shake on body landing without a second debit.
04:C8AC   8   8   JSR $CB39         ; Check the separate lift countdown, another possible release writer.
04:C8AF   8   8   JSR $CB60         ; Re-evaluate attachment. A negative +$3C skips this update.
04:C8B2   8   8   JSL $08C673       ; Advance the animation.
04:C8B6   8   8   RTS
```

### 04:CB39

Lift a live player while the signed countdown is positive.

```asm
; Source    M   X   Instruction       Interpretation
04:CB39   8   8   LDA $09FF
04:CB3C   8   8   AND #$7F
04:CB3E   8   8   BEQ $04:CB5F      ; Skip if low seven HP bits are zero.
04:CB40   8   8   LDA $3B
04:CB42   8   8   BMI $04:CB5F      ; Negative counts suppress further lifting and release.
04:CB44   8   8   BEQ $04:CB57      ; A count already zero selects release instead of movement.
04:CB46   8   8   DEC $3B           ; Decrement before moving the player.
04:CB48   8   8   REP #$20
04:CB4A  16   8   LDA $09E0
04:CB4D  16   8   SEC
04:CB4E  16   8   SBC #$0007
04:CB51  16   8   STA $09E0         ; Subtract seven from integer player Y in 16-bit arithmetic.
04:CB54  16   8   SEP #$20
04:CB56   8   8   RTS
```

### 04:CB57

Consume the lift release exactly once.

```asm
; Source    M   X   Instruction       Interpretation
04:CB57   8   8   SEP #$20
04:CB59   8   8   DEC $3B           ; Zero becomes $FF, inhibiting further attempts until reset.
04:CB5B   8   8   JSL $08DC3C       ; Try guarded release, with no local damage call.
04:CB5F   8   8   RTS
```

### 04:CB60

Attach once and update the held player coordinates.

```asm
; Source    M   X   Instruction       Interpretation
04:CB60   8   8   LDA $3C
04:CB62   8   8   BMI $04:CB8D      ; A negative attachment latch suppresses all writes.
04:CB64   8   8   BNE $04:CB70      ; A positive latch skips acquisition and updates the coordinates.
04:CB66   8   8   LDA $3A
04:CB68   8   8   BEQ $04:CB8D      ; With zero latch, require prior contact.
04:CB6A   8   8   INC $3C           ; Latch attachment before queuing the action.
04:CB6C   8   8   JSL $08DBAC       ; Queue capture when attaching for the first time.
04:CB70   8   8   REP #$20
04:CB72  16   8   LDA $08
04:CB74  16   8   CLC
04:CB75  16   8   ADC #$002C
04:CB78  16   8   STA $09E0         ; Player integer Y becomes body Y plus 44.
04:CB7B  16   8   LDA #$0006
04:CB7E  16   8   BIT $10
04:CB80  16   8   BVC $04:CB85      ; Bit 6 of +$11 selects -6 when set and +6 when clear.
04:CB82  16   8   LDA #$FFFA
04:CB85  16   8   CLC
04:CB86  16   8   ADC $05
04:CB88  16   8   STA $09DD         ; Write the offset player X without touching the fractional byte.
04:CB8B  16   8   SEP #$20
04:CB8D   8   8   RTS
```

### 04:C113

Flame Stag lethal exit chains two player requests.

```asm
; Source    M   X   Instruction       Interpretation
04:C113   8   8   LDA #$01
04:C115   8   8   STA $1F1D         ; Set the input lock byte before the calls.
04:C118   8   8   JSL $08DC3C       ; Try the guarded release.
04:C11C   8   8   JSL $08DCDD       ; The closing helper can overwrite $88 with $9E for a living player when flag $10 is clear.
04:C120   8   8   JSL $00D859       ; Finish the actor update.
04:C124   8   8   RTS
```

### 04:C1A9

Flame Stag recoil calls release before its own phase change.

```asm
; Source    M   X   Instruction       Interpretation
04:C1A9   8   8   JSL $08DC3C       ; Try the same guarded release even before loading the recoil status.
04:C1AD   8   8   LDA #$01
04:C1AF   8   8   STA $7FCD92       ; Publish the body status.
04:C1B3   8   8   INC $3E           ; Increment the reversal latch.
04:C1B5   8   8   LDA #$02
04:C1B7   8   8   STA $26           ; Write the contact damage byte.
04:C1B9   8   8   LDA #$02
04:C1BB   8   8   STA $03           ; Commit recoil phase $02.
```

### 04:B70B

Magna Centipede tail-break cleanup.

```asm
; Source    M   X   Instruction       Interpretation
04:B70B   8   8   LDA #$01
04:B70D   8   8   TRB $36           ; Clear bit zero of the owner's +$36 first.
04:B70F   8   8   JSL $08DC3C       ; Call guarded release after local cleanup. Its internal guard cannot undo that clear.
04:B713   8   8   RTS
```

### 04:B28E

Dispatch Magna Centipede throw lifetime.

```asm
; Source    M   X   Instruction       Interpretation
04:B28E   8   8   LDX $01
04:B290   8   8   JMP ($B293,X)     ; Select the active child at byte offset $02.
```

### 04:B2BB

The throw child can release by a long tail jump.

```asm
; Source    M   X   Instruction       Interpretation
04:B2BB   8   8   LDA $0A03
04:B2BE   8   8   AND #$07
04:B2C0   8   8   BNE $04:B2C6      ; Any low three player contact bits bypass the countdown.
04:B2C2   8   8   DEC $33           ; Otherwise decrement the remaining throw visits.
04:B2C4   8   8   BNE $04:B2DC      ; A nonzero remainder takes the motion path.
04:B2C6   8   8   LDA #$04
04:B2C8   8   8   STA $01           ; Schedule child retirement.
04:B2CA   8   8   REP #$10
04:B2CC   8  16   LDX $0C           ; Load the 16-bit owner reference from the child.
04:B2CE   8  16   LDA $0036,X
04:B2D1   8  16   AND #$FE
04:B2D3   8  16   STA $0036,X       ; Clear only bit zero of the referenced owner's +$36.
04:B2D6   8  16   SEP #$10          ; Restore byte indices before the long jump.
04:B2D8   8   8   JML $08DC3C       ; Tail jump to the release writer. Its RTL returns directly to the child caller.
```

### 04:B2DC

Continue the throw if no release condition was met.

```asm
; Source    M   X   Instruction       Interpretation
04:B2DC   8   8   JSL $00D919       ; Advance child movement.
04:B2E0   8   8   JSR $B538         ; Run the child update helper.
04:B2E3   8   8   RTL
```

### 02:DA24

Crystal Snail requests a separate capture variant.

```asm
; Source    M   X   Instruction       Interpretation
02:DA24   8   8   LDX $02
02:DA26   8   8   JSR ($DA51,X)     ; Dispatch the crystal movement first.
02:DA29   8   8   LDA $1F55
02:DA2C   8   8   BNE $02:DA45      ; The room latch suppresses a competing capture.
02:DA2E   8   8   JSL $08D752       ; Resolve player contact.
02:DA32   8   8   BEQ $02:DA45      ; No contact skips the request.
02:DA34   8   8   LDA #$08
02:DA36   8   8   STA $02           ; Select capture state $08.
02:DA38   8   8   STZ $03           ; Reset the inner phase.
02:DA3A   8   8   STA $1F55         ; Claim the room latch.
02:DA3D   8   8   STZ $28           ; Clear the damage row.
02:DA3F   8   8   STZ $27           ; Clear the projectile health byte.
02:DA41   8   8   JSL $08DBC6       ; This variant queues $96 without writing player +$30.
02:DA45   8   8   LDA $37
02:DA47   8   8   BNE $02:DA4D      ; A nonzero projectile flag bypasses terrain.
02:DA49   8   8   JSL $08CD5E       ; Resolve terrain.
02:DA4D   8   8   JML $00D859       ; Tail-call the common actor finalizer.
```

### 02:DB11

Select a crystal capture phase.

```asm
; Source    M   X   Instruction       Interpretation
02:DB11   8   8   LDX $03
02:DB13   8   8   JMP ($DB16,X)     ; The fourth bank $02 word points at the struggle countdown.
```

### 02:DBB9

Exit the crystal trap through the unconditional release writer.

```asm
; Source    M   X   Instruction       Interpretation
02:DBB9   8   8   REP #$20
02:DBBB  16   8   LDA $09DD
02:DBBE  16   8   STA $05           ; Copy player integer X into the projectile.
02:DBC0  16   8   LDA $0A12
02:DBC3  16   8   SEP #$20
02:DBC5   8   8   BEQ $02:DBD8      ; A zero word at $0A12 bypasses both the offset and countdown.
02:DBC7   8   8   INC $05           ; Increment only the low X byte of the crystal.
02:DBC9   8   8   DEC $38
02:DBCB   8   8   BNE $02:DBD8      ; Keep the trap active while the countdown is nonzero.
02:DBCD   8   8   LDA #$0A
02:DBCF   8   8   STA $02           ; Select the shatter path.
02:DBD1   8   8   STZ $1F55         ; Release the room claim before writing the player request.
02:DBD4   8   8   JSL $08DC55       ; Call $DC55 directly. It neither tests flag $10 nor clears player +$30.
02:DBD8   8   8   RTS
```

### 08:DCDD

A second writer can replace release on Flame Stag defeat.

```asm
; Source    M   X   Instruction       Interpretation
08:DCDD   8   8   LDA $09FF
08:DCE0   8   8   AND #$7F
08:DCE2   8   8   BEQ $08:DD01      ; Zero low-seven-bit player HP leaves any earlier request in place.
08:DCE4   8   8   LDA $0A7D
08:DCE7   8   8   BIT #$10
08:DCE9   8   8   BNE $08:DCFC      ; When bit 4 is set, defer the transition instead.
08:DCEB   8   8   LDA #$9E
08:DCED   8   8   STA $0A7B         ; For a living unguarded player, replace $88 with $9E.
08:DCF0   8   8   LDA #$80
08:DCF2   8   8   TRB $0A7D         ; Clear the saved-phase flag.
08:DCF5   8   8   STA $0A46         ; The still-loaded $80 goes to player +$6E.
08:DCF8   8   8   STZ $0A08         ; Clear +$30.
08:DCFB   8   8   RTL
```

### 08:DCFC

Defer a closing transition while bit 4 is active.

```asm
; Source    M   X   Instruction       Interpretation
08:DCFC   8   8   LDA #$20
08:DCFE   8   8   TSB $0A7D         ; Set bit 5 and leave the pending action byte untouched.
08:DD01   8   8   RTL               ; Return also serves the zero-HP case.
```

### 08:9611

Process a pending action in the player direct page at $09D8.

```asm
; Source    M   X   Instruction       Interpretation
08:9611   8   8   LDA $A3
08:9613   8   8   BPL $08:962F      ; With request bit 7 clear, dispatch the current action.
08:9615   8   8   JSR $B99E         ; Filter the request against the current action.
08:9618   8   8   BEQ $08:962F      ; If rejected, branch around the clear too. The request remains pending.
08:961A   8   8   LDA $A3
08:961C   8   8   AND #$7F          ; Remove bit 7 and keep the even byte offset.
08:961E   8   8   JSR $C664         ; Store the action and reset its phase.
08:9621   8   8   LDA $A5
08:9623   8   8   BPL $08:962D      ; The reviewed capture, release and hit writers cleared the saved-phase bit.
08:9625   8   8   LDA #$80
08:9627   8   8   TRB $A5           ; For other writers, consume that bit once.
08:9629   8   8   LDA $A6
08:962B   8   8   STA $03           ; Override the reset phase from +$A6 if requested.
08:962D   8   8   STZ $A3           ; Clear only an accepted request.
08:962F   8   8   LDX $02
08:9631   8   8   JMP ($9634,X)     ; Jump through the word at program bank $08, $9634 plus the action byte. There is no explicit bounds check here.
```

### 08:B99E

Return acceptance through Z, not carry.

```asm
; Source    M   X   Instruction       Interpretation
08:B99E   8   8   LDA $02
08:B9A0   8   8   CMP #$0C
08:B9A2   8   8   BEQ $08:B9B0      ; Current action $0C returns with Z set and refuses the request.
08:B9A4   8   8   CMP #$58
08:B9A6   8   8   BNE $08:B9B0      ; Other than $0C and $58 the comparison leaves Z clear, accepting the request.
08:B9A8   8   8   LDA $A3
08:B9AA   8   8   CMP #$8C
08:B9AC   8   8   BEQ $08:B9B1      ; Current action $58 admits only pending byte $8C.
08:B9AE   8   8   LDA #$00          ; Set Z for every other request while in $58.
08:B9B0   8   8   RTS
```

### 08:B9B1

Accept defeat from action $58.

```asm
; Source    M   X   Instruction       Interpretation
08:B9B1   8   8   LDA #$01          ; Return with Z clear.
08:B9B3   8   8   RTS
```

### 08:C664

Commit an action without running it yet.

```asm
; Source    M   X   Instruction       Interpretation
08:C664   8   8   STA $02           ; Store the unmarked action byte.
08:C666   8   8   STZ $03           ; Reset the phase to zero.
08:C668   8   8   RTS
```

### 08:99CD

Dispatch the two phases of hurt action $0E.

```asm
; Source    M   X   Instruction       Interpretation
08:99CD   8   8   LDX $03
08:99CF   8   8   JMP ($99D2,X)     ; A freshly accepted $8E with no phase override enters the first word.
```

### 08:99D6

Initialize player hurt on acceptance of the impact request.

```asm
; Source    M   X   Instruction       Interpretation
08:99D6   8   8   LDA #$02
08:99D8   8   8   STA $03           ; Advance to phase $02 before initializing movement.
08:99DA   8   8   LDA $7E
08:99DC   8   8   LSR A
08:99DD   8   8   BCC $08:99E1      ; Skip the +$8E clear if +$7E bit 0 was clear.
08:99DF   8   8   STZ $8E
08:99E1   8   8   JSR $B0A7         ; Clear bit 0 of +$7E.
08:99E4   8   8   LDA #$08
08:99E6   8   8   STA $2F           ; Restore +$2F to eight.
08:99E8   8   8   STA $30           ; Overwrite the interim +$30 value with eight.
08:99EA   8   8   STZ $88           ; Clear +$88.
08:99EC   8   8   LDA #$80
08:99EE   8   8   TRB $87           ; Clear bit 7 at +$87.
08:99F0   8   8   REP #$20
08:99F2  16   8   STZ $79           ; Clear both bytes at +$79.
08:99F4  16   8   LDA #$A153
08:99F7  16   8   STA $20           ; Install descriptor offset $A153.
08:99F9  16   8   SEP #$20
08:99FB   8   8   STZ $6E           ; Clear +$6E.
08:99FD   8   8   STZ $64
08:99FF   8   8   STZ $50
08:9A01   8   8   JSR $BE74         ; Load movement for action $0E from a six-byte row.
08:9A04   8   8   LDX #$6C
08:9A06   8   8   LDA $1FD0
08:9A09   8   8   BIT #$04
08:9A0B   8   8   BEQ $08:9A15      ; Without armor bit 2 keep upward speed and selector $6C.
08:9A0D   8   8   REP #$20
08:9A0F  16   8   LSR $1C           ; With armor halve the unsigned upward word, $0200 to $0100 for the normal bank $06 row.
08:9A11  16   8   SEP #$20
08:9A13   8   8   LDX #$75          ; Select the armored hurt script instead.
08:9A15   8   8   TXA
08:9A16   8   8   JSR $C65A         ; Start the selected script.
08:9A19   8   8   RTS
```

### 08:BE74

Load signed movement for the current player action.

```asm
; Source    M   X   Instruction       Interpretation
08:BE74   8   8   LDA $02
08:BE76   8   8   STA $0000
08:BE79   8   8   ASL A
08:BE7A   8   8   CLC
08:BE7B   8   8   ADC $0000         ; Three times the even action offset gives a six-byte stride. $0E yields $2A.
08:BE7E   8   8   TAX
08:BE7F   8   8   REP #$20
08:BE81  16   8   LDA $AE5D,X       ; Under DBR $06 the horizontal word at $AE87 is $FF76, signed -138 in units of 1/256 pixel per visit.
08:BE84  16   8   BIT $68           ; In word mode, V samples bit 6 of +$69.
08:BE86  16   8   BVS $08:BE8C      ; Keep the table sign when set, otherwise negate the word.
08:BE88  16   8   EOR #$FFFF
08:BE8B  16   8   INC A
08:BE8C  16   8   STA $1A           ; Write horizontal velocity, -138 or +138 in raw 8.8 units.
08:BE8E  16   8   LDA $AE5F,X
08:BE91  16   8   STA $1C           ; Store upward speed $0200 from $AE89 before the optional armor shift.
08:BE93  16   8   SEP #$20
08:BE95   8   8   LDA $AE61,X
08:BE98   8   8   STA $1E           ; Store only the low acceleration byte, $40 from $AE8B.
08:BE9A   8   8   RTS
```

### 08:B43A

Locate the bit 4 guard in player action $42.

```asm
; Source    M   X   Instruction       Interpretation
08:B43A   8   8   LDX $03
08:B43C   8   8   JMP ($B43F,X)     ; Six bank $08 phase words. Entry sets the guard and the terminal phase releases it.
```

### 08:B44B

Set the guard that inhibits ordinary release.

```asm
; Source    M   X   Instruction       Interpretation
08:B44B   8   8   LDA #$02
08:B44D   8   8   STA $03           ; Select phase $02.
08:B44F   8   8   LDA #$10
08:B451   8   8   TSB $A5           ; Set +$A5 bit 4, the same byte tested at $08:DC42.
08:B453   8   8   STA $88           ; Copy $10 to +$88.
08:B455   8   8   LDA #$81
08:B457   8   8   JMP $C65A         ; Start the phase script.
```

### 08:B4E4

At action $42 completion, consume a deferred transition.

```asm
; Source    M   X   Instruction       Interpretation
08:B4E4   8   8   LDA $0F
08:B4E6   8   8   BPL $08:B50E      ; A nonterminal script continues at $B50E.
08:B4E8   8   8   JSR $B9B4         ; Reset the current action and phase.
08:B4EB   8   8   LDA #$01
08:B4ED   8   8   TRB $7E           ; Clear bit 0 of +$7E.
08:B4EF   8   8   STZ $88           ; Clear +$88.
08:B4F1   8   8   LDX #$30
08:B4F3   8   8   LDY #$40
08:B4F5   8   8   JSL $018000       ; Call the shared setup service. PLD and PLP at $01:806B restore the player direct page and byte widths.
08:B4F9   8   8   LDA #$10
08:B4FB   8   8   TRB $A5           ; Remove the guard before testing the deferred flag.
08:B4FD   8   8   LDA $A5
08:B4FF   8   8   BIT #$20
08:B501   8   8   BEQ $08:B50D      ; No pending bit 5 leaves the reset action intact.
08:B503   8   8   LDA #$20
08:B505   8   8   TRB $A5           ; Consume bit 5 once.
08:B507   8   8   LDA #$1E
08:B509   8   8   STA $02           ; Set action $1E directly, without going through +$A3.
08:B50B   8   8   STA $6E           ; Write $1E to +$6E as well.
08:B50D   8   8   RTS
```

### 08:B50E

Advance the incomplete guard phase.

```asm
; Source    M   X   Instruction       Interpretation
08:B50E   8   8   JMP $C65F         ; Tail-call the script advance wrapper.
```

## Sources

- `docs/bosses/review/flame-stag/Contact.md`
- `MegaEDXCore/Research/mmx2-flame-stag.json`
- `MegaEDXCore/Research/mmx2-magna-centipede.json`
- `MegaEDXCore/Research/mmx2-crystal-snail.json`
- `docs/parity/player-armor-source.json`
- `XSharp.Bosses.X2/Controllers/FlameStagControl.cs`
- `XSharp.Bosses.X2/FlameStag.cs`
- `XSharp/Engine/Entities/PlayerCaptureDamage.cs`
- `XSharp/Engine/Entities/Player.cs`
- `docs/parity/x2-wall-kick-input-source.json`

## Open questions

- The managed FlameStag.ApplyCapture calls DamageCaptured before ReleaseCaptureIntoFall. PlayerCaptureDamage.cs applies owner-checked HP damage without a hurt pose, then Player.cs selects FALL with zero velocity where allowed. The reviewed native slam instead queues hurt or defeat after release. Compare the next accepted player state, phase, HP and velocities before drawing a whole-frame parity conclusion.
- Request acceptance can be deferred and another producer can overwrite the byte. The final live state also depends on later lift or attachment logic and the scheduler. No emulator or movie was run.
- Hurt velocities assume the normal data bank at $08:BE81. The setup record is verified in bank $06, but data-bank continuity was not measured during a live fight.
