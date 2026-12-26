# X3 — Player action $5A, a moving actor and a detaching effect

X3 USA, SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. No type 3 placement in the fifteen stage streams uses ID $17. The producer is player action $5A. At substate $0A it requests a $40-byte enemy slot and retains its address in $1F57. The next state waits for the referenced integer X to reach $0840. Later player logic follows that record with offsets -32 and -16. Failure still advances to the wait without replacing $1F57. The selector also occurs in two unrelated allocation pools, which cannot establish a second entry into this routine. The body starts 128 pixels left of camera left and 128 below camera top, moving right by three pixels per update. If it has outrun camera left plus 128, the handler first replaces X with that bound and speed with two, then moves. Camera left at least $0A00 starts the falling phase on the next visit. The fall limits the old upward-positive speed to at least -1408 subpixels, then subtracts 64 before integrating. A sustained fall therefore moves down by 1472 subpixels per update. A linked effect follows the body until it observes the falling state. Ground contact requests up to 15 fragments, stopping after the first rejected allocation. The mode-4 body remains occupied for one more dispatch before release.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player direct page | +$03 | 1 | Even action $5A substate offsets. The slot request increments twice regardless of allocation. | `04:956B`, `04:9646`, `04:9666`, `04:969D` |
| Player direct page | +$05 | 2 | Integer X first placed relative to the camera, later relative to the actor. | `04:9662`, `04:96BB` |
| Player direct page | +$08 | 2 | Integer Y follows the actor with a -16 offset. | `04:96C4` |
| Player direct page | +$4E | 1 | Sixty-visit timer in the later position follower. | `04:96A3`, `04:96A7` |
| Low WRAM | $1F57 | 2 | Raw slot address. Failed allocation bypasses the only write on this request path. | `04:9641`, `04:9650`, `04:96B1` |
| Low WRAM | $1E5D | 2 | Camera left drives initial X, the catch-up limit and the falling trigger. | `07:C328`, `07:C390`, `07:C3BC` |
| Low WRAM | $1E60 | 2 | Camera top contributes to the initial Y. | `07:C331` |
| Type 3 actor, $40-byte slot | +$01 | 1 | Mode offset. Four different values enter the same active routine. | `07:C2FC`, `07:C357`, `07:C3EF` |
| Type 3 actor, $40-byte slot | +$02 | 1 | Horizontal 0 or falling 2. Reused as the retirement delay marker. | `07:C385`, `07:C3CA`, `07:C3F1`, `07:C438` |
| Type 3 actor, $40-byte slot | +$05 | 2 | Integer X read by the player through the retained address. | `07:C32F`, `07:C397`, `07:C39B`, `04:9653`, `04:96B4` |
| Type 3 actor, $40-byte slot | +$08 | 2 | Integer Y supplied to the scripted player. | `07:C338`, `04:96BD` |
| Type 3 actor, $40-byte slot | +$0A | 1 | Selector $17 in the enemy pool, distinct from a projectile or player weapon. | `04:963E`, `80:DD20` |
| Type 3 actor, $40-byte slot | +$10 | 1 | Saved flags including mask $40. | `07:C315`, `07:C381` |
| Type 3 actor, $40-byte slot | +$11 | 1 | Current flags copied to the linked effect and selectively cleared by hit response. | `07:C311`, `07:C365`, `07:C383`, `07:C3B8` |
| Type 3 actor, $40-byte slot | +$1A | 2 | Signed 8.8 horizontal velocity starts at three pixels, then two or zero. | `07:C33D`, `07:C3A0`, `02:D715` |
| Type 3 actor, $40-byte slot | +$1C | 2 | Signed native vertical speed. Positive means up. | `07:C3D7`, `07:C3DB`, `02:D707` |
| Type 3 actor, $40-byte slot | +$1E | 2 | The initial word $0040 supplies vertical acceleration 64 and zero horizontal acceleration. | `07:C342`, `02:D6FC` |
| Type 3 actor, $40-byte slot | +$20 | 2 | Bank-$06 descriptor pair at $C08B. | `07:C326` |
| Type 3 actor, $40-byte slot | +$27 | 1 | HP refreshed to $7F before the horizontal weapon scan. | `07:C3AA` |
| Type 3 actor, $40-byte slot | +$2B | 1 | Terrain mask. Bit 2 requests retirement and a fragment sequence. | `07:C3E7` |
| Effect $13, $20-byte slot | +$01 | 1 | Mode offset 0, 2, 4 or 6. | `02:F5E2`, `02:F5FB`, `02:F64F`, `02:F652` |
| Effect $13, $20-byte slot | +$02 | 1 | Follow until the owner's falling action is detected. Nonzero selects detached motion. | `02:F61C` |
| Effect $13, $20-byte slot | +$05 | 2 | Copy the current parent integer X while attached. | `02:F60C` |
| Effect $13, $20-byte slot | +$08 | 2 | Copy integer Y until the transition, then integrate independently. | `02:F611` |
| Effect $13, $20-byte slot | +$0C | 2 | Parent direct-page address, unrelated to camera marker pointers in other objects. | `07:C37C`, `02:F607`, `02:F636` |
| Effect $13, $20-byte slot | +$0E | 1 | The last submission status is tested before the next submission on detached updates. | `02:F645` |
| Effect $13, $20-byte slot | +$1C | 2 | Detached Y speed +$0400 means four pixels upward. | `02:F623` |
| Data bank $06 | $C08B | 10 | Two five-byte records. Contact half-extents 16 by 36 and terrain half-extents 58 by 41. Both centers are zero. Last terrain byte 5. | `07:C323`, `07:C326` |
| Data bank $06 | $E2FC | 5 | Row $E28E plus five times 22. The initializer reads set $27, lookup index $1F, damage 1, HP 5 and receiver 3. | `07:C30D` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FA5D` | `7A FB` | `80` | `80:FB7A` | `80:DD24` | Type 3 selector $17, word displacement $2E. |
| `80:F54D` | `0E F6` | `80` | `80:F60E` | `80:DB1B` | Type 1 selector $13, word displacement $26. |
| `04:957A` | `33 96` | `04` | `04:9633` | `04:956D` | Player substate $0A. Allocate and retain the actor. |
| `04:957C` | `4E 96` | `04` | `04:964E` | `04:956D` | Player substate $0C. Wait for the recorded X threshold. |
| `04:9580` | `99 96` | `04` | `04:9699` | `04:956D` | Player substate $10. Follow and test the script sign. |
| `04:9582` | `A7 96` | `04` | `04:96A7` | `04:956D` | Player substate $12. Follow and count down. |
| `07:C301` | `0D C3` | `07` | `07:C30D` | `07:C2FE` | Offset $00. Initialize. |
| `07:C303` | `81 C3` | `07` | `07:C381` | `07:C2FE` | Offset $02. Run the movement handler. |
| `07:C305` | `34 C4` | `07` | `07:C434` | `07:C2FE` | Offset $04. Retire. |
| `07:C307` | `81 C3` | `07` | `07:C381` | `07:C2FE` | Offset $06. Alias of active motion. |
| `07:C309` | `81 C3` | `07` | `07:C381` | `07:C2FE` | Offset $08. Alias of active motion. |
| `07:C30B` | `81 C3` | `07` | `07:C381` | `07:C2FE` | Offset $0A. Alias of active motion. |
| `07:C38A` | `8E C3` | `07` | `07:C38E` | `07:C387` | Offset $00. Horizontal motion. |
| `07:C38C` | `D2 C3` | `07` | `07:C3D2` | `07:C387` | Offset $02. Falling motion. |
| `02:F5E7` | `EF F5` | `02` | `02:F5EF` | `02:F5E4` | Offset $00. Initialize. |
| `02:F5E9` | `FE F5` | `02` | `02:F5FE` | `02:F5E4` | Offset $02. Attached or detached update. |
| `02:F5EB` | `52 F6` | `02` | `02:F652` | `02:F5E4` | Offset $04. Delay release. |
| `02:F5ED` | `57 F6` | `02` | `02:F657` | `02:F5E4` | Offset $06. Free the record. |
| `07:C324` | `8B C0` | `06` | `06:C08B` | `07:C323` | Immediate descriptor offset $C08B, resolved under ordinary DBR $06. |
| `04:9634` | `A7 D8 02` | encoded | `02:D8A7` | `04:9633` | The allocator scans fifteen records from $0D18 in $40-byte steps. It returns byte A and word X. |
| `04:964B` | `C6 97` | `04` | `04:97C6` | `04:964A` | Continue the common scripted-player update. |
| `80:FB7B` | `FC C2 07` | encoded | `07:C2FC` | `80:FB7A` | Call the dynamically created actor. |
| `07:C30E` | `5C E1 02` | encoded | `02:E15C` | `07:C30D` | ID minus one times five selects $06:E2FC in the shared initializer. Return with byte A and indices. |
| `07:C31E` | `67 B9 04` | encoded | `04:B967` | `07:C31D` | Select the initial script. |
| `07:C347` | `59 D8 02` | encoded | `02:D859` | `07:C346` | The small-effect pool has forty $20-byte slots from $1818. Return with word X. |
| `07:C351` | `5A C3` | `07` | `07:C35A` | `07:C350` | Link the child to the current D register. |
| `07:C3A5` | `F3 D7 02` | encoded | `02:D7F3` | `07:C3A4` | Integrate only X, even after repositioning. |
| `07:C3AD` | `74 CB 04` | encoded | `04:CB74` | `07:C3AC` | Check the player weapon pool. |
| `07:C3CF` | `11 D6 02` | encoded | `02:D611` | `07:C3CE` | Submit through the expanded window. |
| `07:C3E0` | `F8 D6 02` | encoded | `02:D6F8` | `07:C3DF` | Subtract acceleration and integrate the updated speed. |
| `07:C3E4` | `F7 C0 04` | encoded | `04:C0F7` | `07:C3E3` | Resolve terrain. |
| `07:C3FE` | `C0 D9 02` | encoded | `02:D9C0` | `07:C3FD` | Request a small fragment. Success returns the requested parameter in byte A and carry clear. |
| `07:C42B` | `FB D6 04` | encoded | `04:D6FB` | `07:C42A` | Apply the frame gate, random masks and allocation attempt. |
| `07:C431` | `11 D6 02` | encoded | `02:D611` | `07:C430` | Submit the body after the effect request. |
| `07:C43C` | `28 D9 02` | encoded | `02:D928` | `07:C43B` | Release without rearming a placement marker. |
| `80:F60F` | `E2 F5 02` | encoded | `02:F5E2` | `80:F60E` | Enter the linked effect controller. |
| `02:F5F6` | `67 B9 04` | encoded | `04:B967` | `02:F5F5` | Select script zero. |
| `02:F62D` | `4A B9 04` | encoded | `04:B94A` | `02:F62C` | Advance the script. |
| `02:F631` | `36 D6 02` | encoded | `02:D636` | `02:F630` | Submit without yet adding the stored vertical velocity. |
| `02:F63E` | `12 D8 02` | encoded | `02:D812` | `02:F63D` | Integrate Y only. |
| `02:F642` | `4A B9 04` | encoded | `04:B94A` | `02:F641` | Advance the script before examining past visibility. |
| `02:F64A` | `36 D6 02` | encoded | `02:D636` | `02:F649` | Otherwise resubmit and refresh visibility. |
| `02:F658` | `28 D9 02` | encoded | `02:D928` | `02:F657` | Call the generic release routine by tail jump. |
| `04:D752` | `AE D6 04` | encoded | `04:D6AE` | `04:D751` | Request the shared effect allocation. |
| `02:D9CE` | `59 D8 02` | encoded | `02:D859` | `02:D9CD` | Search forty entries in the small-effect pool. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:956B

Player action $5A uses an even substate byte.

```asm
; Source    M   X   Instruction       Interpretation
04:956B   8   8   LDX $03           ; Read player +$03, without doubling it.
04:956D   8   8   JMP ($9570,X)     ; The $0A word leads to the actor request.
```

### 04:9633

Request a record in the enemy pool.

```asm
; Source    M   X   Instruction       Interpretation
04:9633   8   8   JSL $02D8A7       ; The allocator scans fifteen records from $0D18 in $40-byte steps. It returns byte A and word X.
```

### 04:9637

Advance the script even when no slot was available.

```asm
; Source    M   X   Instruction       Interpretation
04:9637   8  16   BNE $04:9644      ; Failure skips the link store as well as the allocation writes.
04:9639   8  16   INC $0000,X       ; Set activity in the returned record.
04:963C   8  16   LDA #$17
04:963E   8  16   STA $000A,X       ; Assign type 3 selector $17 to the new enemy.
04:9641   8  16   STX $1F57         ; Keep the low-WRAM address as a word.
04:9644   8  16   SEP #$20
04:9646   8  16   INC $03           ; Increment the player substate twice on both outcomes.
04:9648   8  16   INC $03
04:964A   8  16   JSR $97C6         ; Continue the common scripted-player update.
```

### 04:964D

Return after the recurring player service.

```asm
; Source    M   X   Instruction       Interpretation
04:964D   8   8   RTS               ; $07:FD20 inside $04:97C6 selects byte indexes. Confirmed in test_x3_bank07.py by test_scripted_player_continuation_always_uses_byte_indexes.
```

### 04:964E

Wait at substate $0C for horizontal progress.

```asm
; Source    M   X   Instruction       Interpretation
04:964E   8   8   REP #$30
04:9650  16  16   LDX $1F57         ; Reload the address with word X.
04:9653  16  16   LDA $0005,X       ; Read integer actor X without checking the slot ID or activity.
04:9656  16  16   CMP #$0840
04:9659  16  16   BMI $04:966C      ; Stay in the wait while ordinary X is below $0840.
04:965B  16  16   LDA $1E5D
04:965E  16  16   CLC
04:965F  16  16   ADC #$0020
04:9662  16  16   STA $05           ; Set player X to camera left plus 32.
04:9664  16  16   SEP #$20
04:9666   8  16   INC $03           ; Advance the script on reaching the threshold.
04:9668   8  16   INC $03
04:966A   8  16   INC $0E           ; Increment the player submission byte.
04:966C   8  16   SEP #$20          ; Normalize A on the waiting and advance paths.
04:966E   8  16   JSR $97C6
```

### 04:9671

Return after the recurring player service.

```asm
; Source    M   X   Instruction       Interpretation
04:9671   8   8   RTS               ; $07:FD20 inside $04:97C6 selects byte indexes. Confirmed in test_x3_bank07.py by test_scripted_player_continuation_always_uses_byte_indexes.
```

### 04:96AF

Follow the retained actor in later player substates.

```asm
; Source    M   X   Instruction       Interpretation
04:96AF   8   8   REP #$30
04:96B1  16  16   LDX $1F57         ; Reuse the same word pointer.
04:96B4  16  16   LDA $0005,X
04:96B7  16  16   CLC
04:96B8  16  16   ADC #$FFE0        ; Add -32 to the actor X.
04:96BB  16  16   STA $05           ; Write player integer X.
04:96BD  16  16   LDA $0008,X
04:96C0  16  16   CLC
04:96C1  16  16   ADC #$FFF0        ; Add -16 to the actor Y.
04:96C4  16  16   STA $08           ; Write player integer Y. The record fractions are not copied.
04:96C6  16  16   SEP #$20
04:96C8   8  16   JSL $04B94A       ; Advance the player script.
04:96CC   8  16   JSR $97C6
04:96CF   8  16   RTS
```

### 80:DD10

Ordinary enemy dispatch indexes words in bank $80.

```asm
; Source    M   X   Instruction       Interpretation
80:DD10   8   8   REP #$20
80:DD12  16   8   LDA $05
80:DD14  16   8   STA $22           ; Preserve integer X before the visit.
80:DD16  16   8   LDA $08
80:DD18  16   8   STA $24           ; Preserve integer Y before the visit.
80:DD1A  16   8   SEP #$20          ; Byte indices were selected by the slot loop.
80:DD1C   8   8   LDA #$80
80:DD1E   8   8   TRB $0E
80:DD20   8   8   LDA $0A           ; Read the actor ID.
80:DD22   8   8   ASL A             ; Double $17 to byte offset $2E.
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; Use $FA2F plus that displacement.
```

### 80:FB7A

Selected bridge to bank $07.

```asm
; Source    M   X   Instruction       Interpretation
80:FB7A   8   8   JSL $07C2FC       ; Call the dynamically created actor.
80:FB7E   8   8   RTS               ; Return to the enemy walker.
```

### 07:C2FC

Dispatch the main actor mode.

```asm
; Source    M   X   Instruction       Interpretation
07:C2FC   8   8   LDX $01
07:C2FE   8   8   JMP ($C301,X)     ; The six raw mode offsets are even, zero through ten.
```

### 07:C30D

Set up the body in camera coordinates and attempt to reserve one effect.

```asm
; Source    M   X   Instruction       Interpretation
07:C30D   8   8   JSL $02E15C       ; ID minus one times five selects $06:E2FC in the shared initializer. Return with byte A and indices.
07:C311   8   8   LDA $11
07:C313   8   8   ORA #$40
07:C315   8   8   STA $10           ; Save flags with bit 6 set.
07:C317   8   8   LDA #$04
07:C319   8   8   STA $12           ; Use class four for submission.
07:C31B   8   8   LDA #$01
07:C31D   8   8   JSL $04B967       ; Select the initial script.
07:C321   8   8   REP #$20
07:C323  16   8   LDA #$C08B
07:C326  16   8   STA $20           ; Store the bank-$06 descriptor offset.
07:C328  16   8   LDA $1E5D
07:C32B  16   8   CLC
07:C32C  16   8   ADC #$FF80        ; Set integer X to camera left minus 128.
07:C32F  16   8   STA $05
07:C331  16   8   LDA $1E60
07:C334  16   8   CLC
07:C335  16   8   ADC #$0080        ; Set integer Y to camera top plus 128.
07:C338  16   8   STA $08
07:C33A  16   8   LDA #$0300
07:C33D  16   8   STA $1A           ; Set velocity to +$0300 horizontally.
07:C33F  16   8   LDA #$0040
07:C342  16   8   STA $1E           ; Store the pair of acceleration bytes $40 and zero.
07:C344  16   8   SEP #$20
07:C346   8   8   JSL $02D859       ; The small-effect pool has forty $20-byte slots from $1818. Return with word X.
```

### 07:C34A

Effect allocation does not control activation.

```asm
; Source    M   X   Instruction       Interpretation
07:C34A   8  16   BNE $07:C353      ; A full pool skips the attachment.
07:C34C   8  16   SEP #$20
07:C34E   8  16   LDA #$13          ; Supply effect selector $13.
07:C350   8  16   JSR $C35A         ; Link the child to the current D register.
07:C353   8  16   SEP #$20
07:C355   8  16   LDA #$02
07:C357   8  16   STA $01           ; Enter mode 2 on either path.
07:C359   8  16   RTL
```

### 07:C35A

Build a short effect record. Its link is at +$0C.

```asm
; Source    M   X   Instruction       Interpretation
07:C35A   8  16   PHP
07:C35B   8  16   SEP #$20
07:C35D   8  16   REP #$10
07:C35F   8  16   STA $000A,X       ; Write the selector to the effect pool record.
07:C362   8  16   INC $0000,X       ; Set activity without overwriting its mode.
07:C365   8  16   LDA $11
07:C367   8  16   STA $0011,X       ; Copy current flags before the saved bit is reapplied by the active actor.
07:C36A   8  16   LDA $18
07:C36C   8  16   STA $0018,X       ; Copy the lookup byte.
07:C36F   8  16   LDA $16
07:C371   8  16   STA $0016,X       ; Copy the script set.
07:C374   8  16   LDA $12
07:C376   8  16   STA $0012,X       ; Copy the priority class.
07:C379   8  16   REP #$20
07:C37B  16  16   TDC               ; Capture D while it still identifies the actor.
07:C37C  16  16   STA $000C,X       ; Store the owner address as a word.
07:C37F  16  16   PLP               ; Restore caller widths.
```

### 07:C380

Return to the allocation handler.

```asm
; Source    M   X   Instruction       Interpretation
07:C380   8  16   RTS               ; The caller still has a word slot index.
```

### 07:C381

Normal and three auxiliary modes share this action dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:C381   8   8   LDA $10
07:C383   8   8   TSB $11           ; Reapply saved flags by OR.
07:C385   8   8   LDX $02           ; Load the raw substate.
07:C387   8   8   JMP ($C38A,X)     ; Select one of two word targets.
```

### 07:C38E

Catch up horizontally, check weapons and then test the camera trigger.

```asm
; Source    M   X   Instruction       Interpretation
07:C38E   8   8   REP #$20
07:C390  16   8   LDA $1E5D
07:C393  16   8   CLC
07:C394  16   8   ADC #$0080        ; Add 128 to camera left.
07:C397  16   8   CMP $05
07:C399  16   8   BPL $07:C3A2      ; BPL keeps the existing velocity when the bound is at or ahead of integer X.
07:C39B  16   8   STA $05           ; Otherwise replace integer X with the bound before movement.
07:C39D  16   8   LDA #$0200
07:C3A0  16   8   STA $1A           ; Reduce horizontal speed to two pixels per visit.
07:C3A2  16   8   SEP #$20
07:C3A4   8   8   JSL $02D7F3       ; Integrate only X, even after repositioning.
07:C3A8   8   8   LDA #$7F
07:C3AA   8   8   STA $27           ; Reset HP to $7F on every horizontal visit.
07:C3AC   8   8   JSL $04CB74       ; Check the player weapon pool.
07:C3B0   8   8   BEQ $07:C3BA      ; A miss skips flag correction.
07:C3B2   8   8   BVS $07:C3BA      ; The overflow-set response also bypasses it.
07:C3B4   8   8   BMI $07:C3BA      ; A negative response does not start a local defeat path.
07:C3B6   8   8   LDA #$0E
07:C3B8   8   8   TRB $11           ; Clear mask $0E only on the remaining response.
07:C3BA   8   8   REP #$20
07:C3BC  16   8   LDA $1E5D
07:C3BF  16   8   CMP #$0A00        ; Compare camera left, not the actor coordinate, to $0A00.
07:C3C2  16   8   SEP #$20
07:C3C4   8   8   BMI $07:C3CE      ; Stay horizontal below the ordinary camera threshold.
07:C3C6   8   8   STZ $1A           ; Clear the low velocity byte.
07:C3C8   8   8   STZ $1B           ; Clear the high velocity byte.
07:C3CA   8   8   INC $02           ; Advance to action 2 for the next dispatch.
07:C3CC   8   8   INC $02
07:C3CE   8   8   JML $02D611       ; Submit through the expanded window.
```

### 07:C3D2

Apply the fall limit before acceleration and check the stored floor flag.

```asm
; Source    M   X   Instruction       Interpretation
07:C3D2   8   8   REP #$20
07:C3D4  16   8   LDA #$FA80        ; Negative $0580 is the lower bound before acceleration.
07:C3D7  16   8   CMP $1C
07:C3D9  16   8   BMI $07:C3DD      ; Skip the replacement when the current native velocity is greater than -1408.
07:C3DB  16   8   STA $1C           ; Restore the lower bound when equal or more negative.
07:C3DD  16   8   SEP #$20
07:C3DF   8   8   JSL $02D6F8       ; Subtract acceleration and integrate the updated speed.
07:C3E3   8   8   JSL $04C0F7       ; Resolve terrain.
07:C3E7   8   8   LDA $2B           ; Read the stored result independently of the returned accumulator.
07:C3E9   8   8   BIT #$04
07:C3EB   8   8   BEQ $07:C40D      ; No floor bit selects the periodic airborne effect path.
07:C3ED   8   8   LDA #$04
07:C3EF   8   8   STA $01           ; Enter release mode 4.
07:C3F1   8   8   STZ $02           ; Start the two-visit release sequence at zero.
07:C3F3   8   8   LDA $12
07:C3F5   8   8   STA $0000         ; Pass the body's submission class in shared scratch.
07:C3F8   8   8   STZ $0001         ; Clear the scratch orientation mask.
07:C3FB   8   8   LDA #$02          ; Begin with parameter two.
07:C3FD   8   8   JSL $02D9C0       ; Request a small fragment. Success returns the requested parameter in byte A and carry clear.
07:C401   8   8   BCS $07:C40A      ; Stop immediately when no effect slot is available.
07:C403   8   8   CMP #$10
07:C405   8   8   BPL $07:C40A      ; Stop after parameter 16 has been attempted.
07:C407   8   8   INC A
07:C408   8   8   BRA $07:C3FD      ; Repeat for each consecutive parameter from 2 through 16.
```

### 07:C40A

Restore byte widths and return without another body submission.

```asm
; Source    M   X   Instruction       Interpretation
07:C40A   8   8   SEP #$30          ; Restore byte widths and return without another body submission.
07:C40C   8   8   RTL
```

### 07:C40D

Request intermittent effects while airborne.

```asm
; Source    M   X   Instruction       Interpretation
07:C40D   8   8   REP #$20
07:C40F  16   8   LDA #$FFC1
07:C412  16   8   STA $0000         ; Horizontal origin bias is -63.
07:C415  16   8   STZ $0002         ; Vertical bias is zero.
07:C418  16   8   LDA #$007F
07:C41B  16   8   STA $0004         ; Random X mask $007F.
07:C41E  16   8   LDA #$002F
07:C421  16   8   STA $0006         ; Random Y mask $002F admits 0..15 and 32..47.
07:C424  16   8   LDA #$0003
07:C427  16   8   STA $0008         ; Use frame mask 3.
07:C42A  16   8   JSL $04D6FB       ; Apply the frame gate, random masks and allocation attempt.
07:C42E  16   8   SEP #$20
07:C430   8   8   JML $02D611       ; Submit the body after the effect request.
```

### 07:C434

Cleanup consumes two mode-4 visits after a normal floor hit.

```asm
; Source    M   X   Instruction       Interpretation
07:C434   8   8   LDA $02
07:C436   8   8   BNE $07:C43B      ; A nonzero substate releases immediately.
07:C438   8   8   INC $02           ; Otherwise increment zero to one.
07:C43A   8   8   RTL               ; Keep the slot for this visit.
```

### 07:C43B

Release without rearming a placement marker.

```asm
; Source    M   X   Instruction       Interpretation
07:C43B   8   8   JML $02D928       ; Release without rearming a placement marker.
```

### 04:9699

Player phases $10 and $12 converge on the position follower.

```asm
; Source    M   X   Instruction       Interpretation
04:9699   8   8   LDA $0F
04:969B   8   8   BPL $04:96AF      ; Wait for the previous high script flag before changing phase.
04:969D   8   8   INC $03
04:969F   8   8   INC $03
04:96A1   8   8   LDA #$3C
04:96A3   8   8   STA $4E           ; Seed a 60-visit timer on transition.
04:96A5   8   8   BRA $04:96AF      ; Transfer the position even while waiting.
```

### 04:96A7

Countdown on subsequent visits.

```asm
; Source    M   X   Instruction       Interpretation
04:96A7   8   8   DEC $4E           ; Countdown on subsequent visits.
04:96A9   8   8   BNE $04:96AF      ; Reuse the same parent link before expiry.
04:96AB   8   8   INC $03           ; Advance by two and fall through to one last transfer here.
04:96AD   8   8   INC $03
```

### 80:DB17

Index the small-effect directory by its own ID.

```asm
; Source    M   X   Instruction       Interpretation
80:DB17   8   8   LDA $0A
80:DB19   8   8   ASL A             ; Double $13, giving displacement $26.
80:DB1A   8   8   TAX
80:DB1B   8   8   JSR ($F527,X)     ; The effect slot table is independent of the enemy directory.
```

### 80:F60E

Small-effect $13 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F60E   8   8   JSL $02F5E2       ; Enter the linked effect controller.
80:F612   8   8   RTS
```

### 02:F5E2

Select the attached effect mode.

```asm
; Source    M   X   Instruction       Interpretation
02:F5E2   8   8   LDX $01
02:F5E4   8   8   JMP ($F5E7,X)     ; Four word entries handle setup, tracking and a staged release.
```

### 02:F5EF

Initialize without resetting the per-effect action byte here.

```asm
; Source    M   X   Instruction       Interpretation
02:F5EF   8   8   LDA #$04
02:F5F1   8   8   STA $12           ; Set submission class 4.
02:F5F3   8   8   LDA #$00
02:F5F5   8   8   JSL $04B967       ; Select script zero.
02:F5F9   8   8   LDA #$02
02:F5FB   8   8   STA $01           ; Enable ordinary tracking next visit.
02:F5FD   8   8   RTL
```

### 02:F5FE

Follow the current actor until action two is seen.

```asm
; Source    M   X   Instruction       Interpretation
02:F5FE   8   8   REP #$30
02:F600  16  16   LDA $02
02:F602  16  16   AND #$00FF        ; Inspect only the low action byte.
02:F605  16  16   BNE $02:F634      ; A nonzero action goes directly to independent vertical motion.
02:F607  16  16   LDX $0C           ; Load the raw parent address without an activity test.
02:F609  16  16   LDA $0005,X
02:F60C  16  16   STA $05           ; Copy current integer X.
02:F60E  16  16   LDA $0008,X
02:F611  16  16   STA $08           ; Copy current integer Y.
02:F613  16  16   SEP #$20
02:F615   8  16   LDA $0002,X
02:F618   8  16   CMP #$02          ; Detect the actor's falling state.
02:F61A   8  16   BNE $02:F627
02:F61C   8  16   INC $02           ; Latch independent motion for later visits.
02:F61E   8  16   REP #$20
02:F620  16  16   LDA #$0400
02:F623  16  16   STA $1C           ; Set four pixels of upward velocity.
02:F625  16  16   SEP #$20
02:F627   8  16   LDA $0011,X       ; Copy the parent flags even on the transition visit.
02:F62A   8  16   STA $11
02:F62C   8  16   JSL $04B94A       ; Advance the script.
02:F630   8  16   JML $02D636       ; Submit without yet adding the stored vertical velocity.
```

### 02:F634

Detached motion still samples the parent flags.

```asm
; Source    M   X   Instruction       Interpretation
02:F634  16  16   SEP #$20
02:F636   8  16   LDX $0C           ; The retained address still points into the enemy pool.
02:F638   8  16   LDA $0011,X       ; Read flags without a type or generation comparison.
02:F63B   8  16   STA $11
02:F63D   8  16   JSL $02D812       ; Integrate Y only.
02:F641   8  16   JSL $04B94A       ; Advance the script before examining past visibility.
02:F645   8  16   LDA $0E
02:F647   8  16   BEQ $02:F64D      ; A zero prior submission requests mode 4.
02:F649   8  16   JML $02D636       ; Otherwise resubmit and refresh visibility.
```

### 02:F64D

Request the first cleanup step.

```asm
; Source    M   X   Instruction       Interpretation
02:F64D   8  16   LDA #$04          ; Request the first cleanup step.
02:F64F   8  16   STA $01
02:F651   8  16   RTL
```

### 02:F652

Advance from effect mode 4 to 6, then free the effect on the next dispatch.

```asm
; Source    M   X   Instruction       Interpretation
02:F652   8   8   INC $01           ; Increment mode twice.
02:F654   8   8   INC $01
02:F656   8   8   RTL
```

### 02:F657

Call the generic release routine by tail jump.

```asm
; Source    M   X   Instruction       Interpretation
02:F657   8   8   JML $02D928       ; Call the generic release routine by tail jump.
```

### 02:D6F8

Unsigned acceleration bytes are subtracted from signed native speeds.

```asm
; Source    M   X   Instruction       Interpretation
02:D6F8   8   8   PHP
02:D6F9   8   8   REP #$20
02:D6FB  16   8   SEC
02:D6FC  16   8   LDA $1E
02:D6FE  16   8   AND #$00FF        ; Isolate vertical acceleration $40.
02:D701  16   8   SBC $1C           ; Compute acceleration minus vertical speed.
02:D703  16   8   EOR #$FFFF
02:D706  16   8   INC A
02:D707  16   8   STA $1C           ; Store the negated result as the new upward-positive velocity.
02:D709  16   8   SEC
02:D70A  16   8   LDA $1F
02:D70C  16   8   AND #$00FF        ; Isolate horizontal acceleration zero.
02:D70F  16   8   SBC $1A
02:D711  16   8   EOR #$FFFF
02:D714  16   8   INC A
02:D715  16   8   STA $1A           ; Store the adjusted horizontal component.
02:D717  16   8   BRA $02:D78F      ; Proceed to the common signed fixed-point integrator.
```

### 04:D6FB

Frame-dependent allocation request and random position construction.

```asm
; Source    M   X   Instruction       Interpretation
04:D6FB  16   8   PHP
04:D6FC  16   8   SEP #$30          ; Save word A at entry, then switch to byte widths.
04:D6FE   8   8   LDA $09CC
04:D701   8   8   BIT #$0F
04:D703   8   8   BNE $04:D713      ; Only every sixteenth frame reaches the cue choice.
04:D705   8   8   JSL $04BE35
04:D709   8   8   AND #$01
04:D70B   8   8   TAX
04:D70C   8   8   LDA $B471,X
04:D70F   8   8   JSL $018000
04:D713   8   8   LDA $09CC         ; The position gate also runs on non-cue visits.
04:D716   8   8   BIT $0008         ; Test frame bits against the supplied low mask byte.
04:D719   8   8   BNE $04:D755      ; If any masked bit is set, skip position construction.
04:D71B   8   8   REP #$20
04:D71D  16   8   JSL $04BE35
04:D721  16   8   AND $0004         ; Restrict the first draw with the caller mask.
04:D724  16   8   STA $0004
04:D727  16   8   LDA $05
04:D729  16   8   CLC
04:D72A  16   8   ADC $0000
04:D72D  16   8   CLC
04:D72E  16   8   ADC $0004         ; Add masked X to body X plus bias.
04:D731  16   8   STA $0000
04:D734  16   8   JSL $04BE35
04:D738  16   8   AND $0006         ; Restrict the second draw with the independent Y mask.
04:D73B  16   8   STA $0006
04:D73E  16   8   LDA $08
04:D740  16   8   CLC
04:D741  16   8   ADC $0002
04:D744  16   8   CLC
04:D745  16   8   ADC $0006         ; Add it to body Y plus bias.
04:D748  16   8   STA $0002
04:D74B  16   8   LDA #$0508
04:D74E  16   8   STA $0004
04:D751  16   8   JSL $04D6AE       ; Request the shared effect allocation.
04:D755  16   8   PLP               ; Restore the caller's word A even on the skip path.
```

### 02:D9C0

Common fragment request returns a distinct success flag.

```asm
; Source    M   X   Instruction       Interpretation
02:D9C0   8   8   PHP
02:D9C1   8   8   SEP #$20
02:D9C3   8   8   REP #$10
02:D9C5   8  16   STA $0002         ; Save the caller byte before finding a slot.
02:D9C8   8  16   LDA #$2B
02:D9CA   8  16   STA $0003         ; Select small-effect $2B.
02:D9CD   8  16   JSL $02D859       ; Search forty entries in the small-effect pool.
02:D9D1   8  16   BNE $02:DA18      ; A miss skips every child write and returns carry set.
```

### 02:DA0D

Preserve the request byte across the slot-address return.

```asm
; Source    M   X   Instruction       Interpretation
02:DA0D  16  16   SEP #$20
02:DA0F   8  16   LDA $0002         ; Reload the requested parameter.
02:DA12   8  16   STX $0002         ; Return the new slot through the same scratch word after loading A.
02:DA15   8  16   PLP               ; Restore the fragment caller status.
```

### 02:DA16

Success returns to the parameter loop.

```asm
; Source    M   X   Instruction       Interpretation
02:DA16   8   8   CLC               ; Clear carry explicitly.
02:DA17   8   8   RTL
```

### 02:DA18

Restore caller status after exhaustion.

```asm
; Source    M   X   Instruction       Interpretation
02:DA18   8  16   PLP               ; The allocator returned byte A and word X.
```

### 02:DA19

Skip the rest of the burst on a failed allocation.

```asm
; Source    M   X   Instruction       Interpretation
02:DA19   8   8   SEC               ; Carry set indicates failure.
02:DA1A   8   8   RTL
```

## Sources

- `docs/parity/native-code/x3/x3-service-04a407.md`
- `docs/parity/native-code/x3/x3-actor-hanging-rock.md`
- `EnemyExtractor/RomImage.cs`
- `docs/levels/entity-proximity-activation.md`

## Open questions

- The direct player producer and the actor behavior were verified statically. The original name, exact scene that admits action $5A, managed binding, rider synchronization and live timing remain unverified.
- Allocation failure leaves the player pointer unchanged. An earlier record could still occupy the referenced address. The child also reads a raw parent pointer without checking identity, and its creation code does not set +$02. The ordinary attach path assumes a cleared child action.
- All sign-branch inequalities here refer to ordinary stage coordinates. The machine tests the sign of the wrapped subtraction and does not correct signed overflow.
