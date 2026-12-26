# X2 — Alarm and proximity paths for falling floor blocks

X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. Type 3 ID $54 has two routes. Four placed blocks wait for a nonzero spotlight alarm. Farther along stage $05, four type 1 controllers with ID $3C can create $54 actors with subtype $80, bypassing the alarm. Both routes allow player contact, wait through 30 countdown updates, replace a single foreground map cell and start falling on the following update. A check before each active step retires the block only after it passes its Y limit. The indirect calls use byte offsets in the executing bank. The words at $80:FC36 and $80:F6CB select the two long-call bridges, and the handlers run in bank $05. Absolute low-memory fields assume the normal WRAM mirror. The $06 data bank selected at $00:8038..803B supplies the actor descriptor and constructor counts. The map writer independently selects bank $04. Stage $05 type 3 stream indices 15, 16, 17 and 18 at $29:E610, E617, E61F and E626 contain (subtype, X, Y) tuples (1,1080,439), (0,1064,439), (3,1112,439) and (2,1096,439). These are all the $54 placements across thirteen primary streams. The X2/05 package stores each as original_object. The four type 1 records at $29:E89C, E8B4, E8CC and E8D4 are indices 102, 105, 108 and 109. Tuples are (0,6216,1495), (1,6456,1495), (2,6680,1495) and (3,6840,1495). Their attempts are separate from the $54 placement count.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 $54 direct page | +$01 | 1 | Lifetime byte offset. Zero initializes, two processes contact and four releases on the next call. | `05:9485`, `05:94AD`, `05:950C` |
| Type 3 $54 direct page | +$02 | 1 | Action byte offset. Zero waits for the shared byte and two runs the limit and phase checks. | `05:94AF`, `05:94B7`, `05:94C6`, `05:94D6` |
| Type 3 $54 direct page | +$03 | 1 | Active motion step. Offsets zero, two and four mean setup, delay and falling. | `05:94D8`, `05:94F7`, `05:9532`, `05:9568` |
| Type 3 $54 direct page | +$05 | 2 | Integer X used for the relative map origin and saved by the ordinary dispatcher. | `80:D213`, `05:9543` |
| Type 3 $54 direct page | +$08 | 2 | Integer Y checked before each step and used in the relative map origin. | `80:D217`, `05:94F1`, `05:954C` |
| Type 3 $54 direct page | +$0A | 1 | Type 3 selector $54, doubled for the word dispatch. | `80:D221` |
| Type 3 $54 direct page | +$0B | 1 | Bit 7 selects the immediate alarm bypass, higher Y threshold and relative patch. Placed values zero through three choose fixed patches. | `05:94B1`, `05:94EA`, `05:953D` |
| Type 3 $54 direct page | +$11 | 1 | Inherit attributes from the type 3 defaults and force bits 4 and 5. | `05:949C` |
| Type 3 $54 direct page | +$1A | 2 | Signed horizontal velocity, cleared in setup. | `05:9517` |
| Type 3 $54 direct page | +$1C | 2 | Signed upward velocity in 1/256 pixel per update, starting at -1024. | `05:951C`, `05:956F` |
| Type 3 $54 direct page | +$1E | 2 | Acceleration byte $40 followed by zero. Movement uses the low byte as a positive magnitude. | `05:9522`, `05:952E`, `05:956F` |
| Type 3 $54 direct page | +$20 | 2 | Hitbox address $D886 in the normal data bank. | `05:94A7` |
| Type 3 $54 direct page | +$22 | 4 | Saved integer X and Y words used for player transport after motion. | `80:D215`, `80:D219`, `05:94E0`, `05:9502` |
| Type 3 $54 direct page | +$2C | 1 | Set to $80 before contact. Low seven bits are checked for passenger transport, independent of the absolute origin scratch. | `05:94BC`, `05:94DA`, `05:94FC` |
| Type 3 $54 direct page | +$33 | 1 | Thirty-step countdown. It starts during setup and does not decrement until the following visit. | `05:9526`, `05:9539` |
| Type 1 $3C constructor direct page | +$01 | 1 | Lifetime byte offset, with four scheduling release. | `05:958A`, `05:959E`, `05:95F9` |
| Type 1 $3C constructor direct page | +$02 | 1 | Byte offset for proximity, allocation and cooldown. | `05:95A0`, `05:95A3`, `05:95BF`, `05:95F1`, `05:9602` |
| Type 1 $3C constructor direct page | +$05 | 2 | Constructor X, initially the trigger position, then a cursor advancing by 16 on each successful allocation. | `05:95B0`, `05:95D9`, `05:95E2` |
| Type 1 $3C constructor direct page | +$08 | 2 | Fixed constructor integer Y copied to each successful child. | `05:95E4` |
| Type 1 $3C constructor direct page | +$0B | 1 | Unscaled attempt-count selector, zero to three for the observed records. | `05:9595` |
| Type 1 $3C constructor direct page | +$11 | 1 | Remaining attempts, decremented on success or failure. | `05:959A`, `05:95F3` |
| Type 1 $3C constructor direct page | +$12 | 1 | Ten-update cooldown between attempts. | `05:95ED`, `05:95FC` |
| Allocated type 3 base in X | +$0A | 2 | Separate ID and subtype bytes $54 and $80. | `05:95CF`, `05:95D4` |
| Data bank $06 | $D88B | 4 | Attempt counts $05, $04, $08 and $0B. All four constructors together can attempt 28 allocations. | `05:9597` |
| WRAM low mirror | $1F57 | 1 | Shared alarm. Any nonzero value permanently advances a waiting block to the active path. | `05:94CF`, `05:94D2` |
| WRAM low mirror | $002C | 4 | Two absolute word offsets for the map edit, distinct from the slot-relative contact field. | `05:9549`, `05:9552`, `2A:A803`, `2A:A809`, `2A:A896`, `2A:A89F` |
| Bank $04 map directory | $DE2E | 2 | Stage five directory displacement $008E, measured in bytes from $DE24. | `2A:A82F` |
| Bank $04 script | +$01 | 8 | One-byte command, X and Y words, relative payload word, then terminator. Each selected command has count one and points to a replacement word at +$09. | `2A:A873`, `2A:A893`, `2A:A89C`, `2A:A8A5`, `2A:A8C2` |
| WRAM bank $7E | $2800 + X | 2 | Foreground map word indexed by the offset returned from the coordinate lookup. | `2A:A8B3`, `2A:A8C4` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FC36` | `FE FD` | `80` | `80:FDFE` | `80:D225` | Type 3 directory slot $FB8E + 2*$54. |
| `80:FDFF` | `85 94 05` | encoded | `05:9485` | `80:FDFE` | Long operand for the block entry. |
| `80:F6CB` | `03 F8` | `80` | `80:F803` | `80:D01C` | Type 1 directory slot $F653 + 2*$3C. |
| `80:F804` | `8A 95 05` | encoded | `05:958A` | `80:F803` | Long operand for the constructor. |
| `05:948A` | `90 94` | `05` | `05:9490` | `05:9487` | Offset $00. Initialize the block. |
| `05:948C` | `BA 94` | `05` | `05:94BA` | `05:9487` | Offset $02. Process contact and choose the action. |
| `05:948E` | `74 95` | `05` | `05:9574` | `05:9487` | Offset $04. Release the block. |
| `05:94CB` | `CF 94` | `05` | `05:94CF` | `05:94C8` | Offset $00. Wait for the alarm. |
| `05:94CD` | `E5 94` | `05` | `05:94E5` | `05:94C8` | Offset $02. Check the active Y range. |
| `05:950F` | `15 95` | `05` | `05:9515` | `05:94F9` | Offset $00. Set up falling motion. |
| `05:9511` | `35 95` | `05` | `05:9535` | `05:94F9` | Offset $02. Delay and edit the map. |
| `05:9513` | `6B 95` | `05` | `05:956B` | `05:94F9` | Offset $04. Apply acceleration and motion. |
| `05:958F` | `95 95` | `05` | `05:9595` | `05:958C` | Offset $00. Initialize the type 1 spawner. |
| `05:9591` | `A3 95` | `05` | `05:95A3` | `05:958C` | Offset $02. Run the spawner. |
| `05:9593` | `05 96` | `05` | `05:9605` | `05:958C` | Offset $04. Release the spawner. |
| `05:95A8` | `AE 95` | `05` | `05:95AE` | `05:95A5` | Offset $00. Gate on horizontal proximity. |
| `05:95AA` | `C4 95` | `05` | `05:95C4` | `05:95A5` | Offset $02. Attempt one allocation. |
| `05:95AC` | `FC 95` | `05` | `05:95FC` | `05:95A5` | Offset $04. Wait between attempts. |
| `05:9491` | `22 DA 00` | encoded | `00:DA22` | `05:9490` | Initialize the current actor. |
| `05:94BF` | `7F CC 08` | encoded | `08:CC7F` | `05:94BE` | Resolve solid contact. |
| `05:94C3` | `51 D6 08` | encoded | `08:D651` | `05:94C2` | Retest player overlap and side. |
| `05:94E1` | `2E CD 08` | encoded | `08:CD2E` | `05:94E0` | Transport while waiting. |
| `05:9503` | `2E CD 08` | encoded | `08:CD2E` | `05:9502` | Transport after the motion phase. |
| `05:9507` | `59 D8 00` | encoded | `00:D859` | `05:9506` | Submit within the camera bounds. |
| `05:955A` | `11 A8 2A` | encoded | `2A:A811` | `05:9559` | Relative patch entry. |
| `05:9563` | `00 A8 2A` | encoded | `2A:A800` | `05:9562` | Fixed patch entry. |
| `05:9570` | `8D D9 00` | encoded | `00:D98D` | `05:956F` | Subtract acceleration before motion. |
| `05:9575` | `5C DB 00` | encoded | `00:DB5C` | `05:9574` | Release the block. |
| `05:95C5` | `E5 DA 00` | encoded | `00:DAE5` | `05:95C4` | Allocate a child in the type 3 pool. |
| `05:9606` | `5C DB 00` | encoded | `00:DB5C` | `05:9605` | Release the constructor. |
| `04:DEB8` | `AD E3` | `04` | `04:E3AD` | `2A:A833` | Selector 3. Write $0064 at (1056,432). |
| `04:DEBA` | `B8 E3` | `04` | `04:E3B8` | `2A:A833` | Selector 4. Write $0025 at (1072,432). |
| `04:DEBC` | `C3 E3` | `04` | `04:E3C3` | `2A:A833` | Selector 5. Write $0025 at (1088,432). |
| `04:DEBE` | `CE E3` | `04` | `04:E3CE` | `2A:A833` | Selector 6. Write $006A at (1104,432). |
| `04:DEC0` | `D9 E3` | `04` | `04:E3D9` | `2A:A833` | Selector seven. Add caller origins to (0,0) and write $0000. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D211

Save the type 3 position and dispatch by actor ID.

```asm
; Source    M   X   Instruction       Interpretation
80:D211   8   8   REP #$20
80:D213  16   8   LDA $05
80:D215  16   8   STA $22           ; Save integer X at +$22 before movement.
80:D217  16   8   LDA $08
80:D219  16   8   STA $24           ; Save integer Y at +$24. The restricted loop can enter at $D21B without these saves.
80:D21B  16   8   SEP #$20          ; The pool loops set X to byte mode. The normal entry has a $40-byte record in D, starting at $0D18 and ending before $10D8.
80:D21D   8   8   LDA #$80
80:D21F   8   8   TRB $0E           ; Clear the high submission bit.
80:D221   8   8   LDA $0A           ; Read the type 3 ID.
80:D223   8   8   ASL A             ; Double $54 to a byte offset of $A8.
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; The word at $FB8E+$A8 selects $FDFE in the same bank.
```

### 80:FDFE

Type 3 bridge for $54.

```asm
; Source    M   X   Instruction       Interpretation
80:FDFE   8   8   JSL $059485       ; Call the block with byte accumulator and indexes and the current slot in D.
80:FE02   8   8   RTS               ; Return to the slot scheduler.
```

### 05:9485

Dispatch the block lifetime.

```asm
; Source    M   X   Instruction       Interpretation
05:9485   8   8   LDX $01           ; Use the state as a byte offset, not a word index.
05:9487   8   8   JMP ($948A,X)     ; Three program-bank words implement initialization, contact and delayed retirement.
```

### 05:9490

Set up the solid actor and decide whether it waits for an alarm.

```asm
; Source    M   X   Instruction       Interpretation
05:9490   8   8   JSL $00DA22       ; Use the common defaults for an existing type 3 slot. $00:DA22..DA50 returns in byte mode.
05:9494   8   8   LDA #$01
05:9496   8   8   STA $27           ; Set health to one.
05:9498   8   8   STA $26           ; Store one in the contact damage field. This does not prove an actual damage event.
05:949A   8   8   LDA #$30
05:949C   8   8   TSB $11           ; OR $30 into inherited attributes.
05:949E   8   8   STZ $12           ; Select submission queue zero.
05:94A0   8   8   STZ $2F           ; Clear +$2F.
05:94A2   8   8   REP #$20
05:94A4  16   8   LDA #$D886
05:94A7  16   8   STA $20           ; Write the word $D886. In data bank $06 the descriptor has zero center offsets and half extents of eleven on both axes.
05:94A9  16   8   SEP #$20
05:94AB   8   8   LDA #$02
05:94AD   8   8   STA $01           ; Use lifetime $02 starting with the next call.
05:94AF   8   8   STZ $02           ; Default action zero waits.
05:94B1   8   8   LDA $0B
05:94B3   8   8   BPL $05:94B9      ; A clear subtype sign bit retains the waiting action.
05:94B5   8   8   LDA #$02
05:94B7   8   8   STA $02           ; A set sign bit chooses action $02 directly. This branch does not explicitly clear +$03.
05:94B9   8   8   RTL
```

### 05:94BA

Test player contact before either active action.

```asm
; Source    M   X   Instruction       Interpretation
05:94BA   8   8   LDA #$80
05:94BC   8   8   STA $2C           ; Set the high bit and reset the low contact flags at the start of this update.
05:94BE   8   8   JSL $08CC7F       ; $08:CC7F preserves P. A shallow upper contact can set bit zero at +$2C. Bit 7 bypasses the lower squeeze request.
05:94C2   8   8   JSL $08D651       ; $08:D651 saves P, retests overlap and on a hit updates player $0A04 bits 7 and 6. It restores P before returning.
05:94C6   8   8   LDX $02           ; Fetch the action after both tests.
05:94C8   8   8   JMP ($94CB,X)     ; Dispatch through the two bank-$05 words.
```

### 05:94CF

Latch the alarm once while maintaining platform contact.

```asm
; Source    M   X   Instruction       Interpretation
05:94CF   8   8   LDA $1F57         ; The shared byte is incremented at $29:99FF by a type 3 spotlight. No source pointer is compared.
05:94D2   8   8   BEQ $05:94DA      ; Zero retains the waiting action.
05:94D4   8   8   LDA #$02
05:94D6   8   8   STA $02           ; Select active behavior without entering it on this update. Later alarm clearing cannot undo this choice.
05:94D8   8   8   STZ $03           ; Reset the local motion step.
05:94DA   8   8   LDA $2C
05:94DC   8   8   AND #$7F          ; Ignore the preset high bit.
05:94DE   8   8   BEQ $05:94E4      ; Skip passenger motion if the low seven bits are clear.
05:94E0   8   8   JSL $08CD2E       ; Add the platform integer displacement to player X and Y. The helper at $08:CD2E saves and restores P. The waiting path then returns without calling $00:D859.
05:94E4   8   8   RTL
```

### 05:94E5

Test the Y limit, run one step and submit the block.

```asm
; Source    M   X   Instruction       Interpretation
05:94E5   8   8   REP #$20
05:94E7  16   8   LDA #$0210        ; Default maximum integer Y is $0210, or 528.
05:94EA  16   8   LDX $0B           ; With M=16 and X=8 the sign comes from the subtype byte.
05:94EC  16   8   BPL $05:94F1      ; Keep the low limit for placed subtypes $00..$03.
05:94EE  16   8   LDA #$0610        ; Use $0610, or 1552, for negative subtypes.
05:94F1  16   8   CMP $08           ; Compare limit minus current integer Y as unsigned words.
05:94F3  16   8   SEP #$20
05:94F5   8   8   BCC $05:950A      ; Carry clear means Y exceeds the limit. Equality permits the step.
05:94F7   8   8   LDX $03
05:94F9   8   8   JSR ($950F,X)     ; Use +$03 as an even byte offset into three phase words. Each target returns in byte mode.
05:94FC   8   8   LDA $2C
05:94FE   8   8   AND #$7F          ; Check low contact flags from before the step.
05:9500   8   8   BEQ $05:9506      ; Without a passenger, go straight to submission.
05:9502   8   8   JSL $08CD2E       ; Apply current minus saved integer position to the player after the step.
05:9506   8   8   JML $00D859       ; Tail-call the normal narrow submission test. A missed submission does not itself retire this controller.
```

### 05:950A

Defer removal by one dispatch.

```asm
; Source    M   X   Instruction       Interpretation
05:950A   8   8   LDA #$04
05:950C   8   8   STA $01           ; Select state $04. This update skips the phase, passenger displacement and submission after already doing the contact tests.
05:950E   8   8   RTL
```

### 05:9515

Prime velocity and the delay without moving.

```asm
; Source    M   X   Instruction       Interpretation
05:9515   8   8   REP #$20
05:9517  16   8   STZ $1A           ; Clear the horizontal speed word.
05:9519  16   8   LDA #$FC00
05:951C  16   8   STA $1C           ; Set signed upward speed to -1024 in 1/256 pixels per update.
05:951E  16   8   SEP #$20
05:9520   8   8   LDA #$40
05:9522   8   8   STA $1E           ; Set acceleration magnitude 64 in the same subpixel units per update squared.
05:9524   8   8   LDA #$1E
05:9526   8   8   STA $33           ; Initialize the countdown to 30.
05:9528   8   8   LDA #$01
05:952A   8   8   JSL $08C690       ; Select animation one. $08:C690 restores the saved P at $08:C6D9.
05:952E   8   8   STZ $1F           ; Zero the byte following the acceleration.
05:9530   8   8   LDA #$02
05:9532   8   8   STA $03           ; Choose the countdown for the next call.
05:9534   8   8   RTS
```

### 05:9535

Count down and prepare a position-relative map edit for spawned blocks.

```asm
; Source    M   X   Instruction       Interpretation
05:9535   8   8   JSL $08C673       ; Advance animation with caller status preserved.
05:9539   8   8   DEC $33
05:953B   8   8   BNE $05:956A      ; Count once per visit and return while nonzero.
05:953D   8   8   LDA $0B
05:953F   8   8   BPL $05:955F      ; Branch to a fixed edit for a nonnegative subtype.
05:9541   8   8   REP #$20
05:9543  16   8   LDA $05
05:9545  16   8   SEC
05:9546  16   8   SBC #$0008
05:9549  16   8   STA $002C         ; For negative subtypes put integer X minus eight in absolute scratch $002C.
05:954C  16   8   LDA $08
05:954E  16   8   SEC
05:954F  16   8   SBC #$0007
05:9552  16   8   STA $002E         ; Put integer Y minus seven in $002E. These addresses are distinct from actor fields.
05:9555  16   8   SEP #$20
05:9557   8   8   LDA #$07
05:9559   8   8   JSL $2AA811       ; Selector seven enters the map writer after the origin clears. The writer restores DBR, D and P.
05:955D   8   8   BRA $05:9566      ; Continue to the common falling-state store.
```

### 05:955F

Apply the fixed stage edit and arm falling.

```asm
; Source    M   X   Instruction       Interpretation
05:955F   8   8   CLC
05:9560   8   8   ADC #$03          ; Use the low subtype plus three. Placed values zero through three map to edit selectors three through six.
05:9562   8   8   JSL $2AA800       ; The ordinary map writer clears both origin words before resolving the selector.
05:9566   8   8   LDA #$04
05:9568   8   8   STA $03           ; Set step four. This path returns before applying velocity.
05:956A   8   8   RTS
```

### 05:956B

Integrate downward motion.

```asm
; Source    M   X   Instruction       Interpretation
05:956B   8   8   JSL $08C673       ; Advance the animation before motion.
05:956F   8   8   JSL $00D98D       ; $00:D98D subtracts the acceleration magnitude from the upward velocity, then subtracts that velocity from Y. The first movement is 4.25 pixels downward. PHP and PLP preserve the byte widths.
05:9573   8   8   RTS
```

### 05:9574

Release without clearing a backing event byte.

```asm
; Source    M   X   Instruction       Interpretation
05:9574   8   8   JML $00DB5C       ; Enter $00:DB5C directly. It zeros the three words at +$00, +$02 and +$0E, skipping the event-link handling at $00:DB4B.
```

### 80:D00E

Dispatch the separate type 1 constructor.

```asm
; Source    M   X   Instruction       Interpretation
80:D00E  16   8   SEP #$30          ; Set byte registers. This loop visits $20-byte slots at $1818 through $1CF8.
80:D010   8   8   LDA $00
80:D012   8   8   BEQ $80:D01F      ; Skip inactive slots.
80:D014   8   8   LDA #$80
80:D016   8   8   TRB $0E           ; Clear submission bit 7.
80:D018   8   8   LDA $0A
80:D01A   8   8   ASL A             ; Double the type 1 selector. ID $3C becomes $78.
80:D01B   8   8   TAX
80:D01C   8   8   JSR ($F653,X)     ; The word at $F653+$78 selects a different bridge from type 3 ID $54.
```

### 80:F803

Type 1 bridge for $3C.

```asm
; Source    M   X   Instruction       Interpretation
80:F803   8   8   JSL $05958A       ; Enter the constructor in bank $05 with D still on the smaller type 1 slot.
80:F807   8   8   RTS               ; Return to the caller after RTL.
```

### 05:958A

Dispatch the constructor lifetime.

```asm
; Source    M   X   Instruction       Interpretation
05:958A   8   8   LDX $01
05:958C   8   8   JMP ($958F,X)     ; Choose initialization, update or retirement using +$01 directly.
```

### 05:9595

Load the number of allocation attempts.

```asm
; Source    M   X   Instruction       Interpretation
05:9595   8   8   LDX $0B           ; Read the subtype as an unscaled byte index. No range check is present here.
05:9597   8   8   LDA $D88B,X       ; For placed indices zero through three the four bytes at $06:D88B are five, four, eight and eleven.
05:959A   8   8   STA $11           ; Store this as an attempt count in the parent, separate from the child attribute field.
05:959C   8   8   LDA #$02
05:959E   8   8   STA $01           ; Select the active lifetime.
05:95A0   8   8   STZ $02           ; Start in the approach test.
05:95A2   8   8   RTL
```

### 05:95A3

Choose approach, allocation or cooldown.

```asm
; Source    M   X   Instruction       Interpretation
05:95A3   8   8   LDX $02
05:95A5   8   8   JMP ($95A8,X)     ; Use the byte offset +$02 to select one of three words in bank $05.
```

### 05:95AE

Trigger when the player reaches the interval ending at the constructor.

```asm
; Source    M   X   Instruction       Interpretation
05:95AE   8   8   REP #$20
05:95B0  16   8   LDA $05
05:95B2  16   8   SEC
05:95B3  16   8   SBC $09DD         ; Compute constructor X minus player X. No Y or alarm test occurs here.
05:95B6  16   8   BMI $05:95C1      ; Reject a negative word difference.
05:95B8  16   8   CMP #$0030
05:95BB  16   8   BCS $05:95C1      ; Reject 48 or more. The accepted interval is player X from constructor X minus 47 through constructor X inclusive.
05:95BD  16   8   LDX #$02
05:95BF  16   8   STX $02           ; Schedule a first allocation attempt for the next call. The comparison is not repeated during the burst.
05:95C1  16   8   SEP #$20          ; Return to an eight-bit accumulator on every branch.
05:95C3   8   8   RTL
```

### 05:95C4

Request an actor slot with byte registers.

```asm
; Source    M   X   Instruction       Interpretation
05:95C4   8   8   JSL $00DAE5       ; $00:DAE5 searches fifteen $40-byte type 3 records for a zero header word. Both exits use byte A and word indexes. Success sets Z at $00:DAFF.
```

### 05:95C8

Consume an allocation attempt on both exits. Both enter with 16-bit indexes.

```asm
; Source    M   X   Instruction       Interpretation
05:95C8   8  16   BNE $05:95E9      ; Both allocator exits leave M=8 and X=16. Failure skips the child writes and reaches $05:95E9 without advancing the parent cursor.
05:95CA   8  16   INC $0000,X       ; Activate the free slot.
05:95CD   8  16   LDA #$54
05:95CF   8  16   STA $000A,X       ; Set its type 3 ID to $54.
05:95D2   8  16   LDA #$80
05:95D4   8  16   STA $000B,X       ; Set subtype $80, enabling the immediate path and the 1552-pixel limit.
05:95D7   8  16   REP #$20
05:95D9  16  16   LDA $05
05:95DB  16  16   STA $0005,X       ; Give the child the current integer X.
05:95DE  16  16   CLC
05:95DF  16  16   ADC #$0010
05:95E2  16  16   STA $05           ; Move the parent cursor 16 pixels right only on success.
05:95E4  16  16   LDA $08
05:95E6  16  16   STA $0008,X       ; Copy integer Y. No parent or child pointer is written.
05:95E9  16  16   SEP #$30          ; SEP #$30 accepts M=16 on success or M=8 on failure. Both have X=16 here and both continue with byte registers.
05:95EB   8   8   LDA #$0A
05:95ED   8   8   STA $12           ; Start a ten-call cooldown.
05:95EF   8   8   LDA #$04
05:95F1   8   8   STA $02           ; Select the cooldown action.
05:95F3   8   8   DEC $11           ; Decrement remaining attempts unconditionally.
05:95F5   8   8   BNE $05:95FB      ; If any remain, keep the constructor active.
05:95F7   8   8   LDA #$04
05:95F9   8   8   STA $01           ; When the last attempt is spent, select the release state instead.
05:95FB   8   8   RTL
```

### 05:95FC

Space consecutive attempts by eleven constructor updates.

```asm
; Source    M   X   Instruction       Interpretation
05:95FC   8   8   DEC $12           ; Count ten cooldown visits after each nonfinal attempt.
05:95FE   8   8   BNE $05:9604      ; Stay in cooldown until zero.
05:9600   8   8   LDA #$02
05:9602   8   8   STA $02           ; Return to allocation for the next update, skipping the initial proximity comparison.
05:9604   8   8   RTL
```

### 05:9605

End the constructor independently of its children.

```asm
; Source    M   X   Instruction       Interpretation
05:9605   8   8   JML $00DB5C       ; Use the same no-link retirement entry as the spawned block.
```

### 2A:A800

Clear the stage edit origin for fixed blocks.

```asm
; Source    M   X   Instruction       Interpretation
2A:A800   8   8   PHP               ; Save the byte-mode caller status.
2A:A801   8   8   SEP #$30
2A:A803   8   8   STZ $002C         ; Clear the low X offset.
2A:A806   8   8   STZ $002D         ; Clear the high X offset.
2A:A809   8   8   STZ $002E         ; Clear the low Y offset.
2A:A80C   8   8   STZ $002F         ; Clear the high Y offset.
2A:A80F   8   8   BRA $2A:A814      ; Skip the second entry and keep the selector in A.
```

### 2A:A811

Resolve a stage-relative directory and an absolute script word.

```asm
; Source    M   X   Instruction       Interpretation
2A:A811   8   8   PHP               ; Relative entry preserves the two origin words already written by the caller.
2A:A812   8   8   SEP #$30
2A:A814   8   8   XBA
2A:A815   8   8   LDA #$00
2A:A817   8   8   XBA
2A:A818   8   8   ASL A             ; Double the byte selector for the per-stage word list.
2A:A819   8   8   TAY
2A:A81A   8   8   PHD               ; Save the actor direct page.
2A:A81B   8   8   PHB
2A:A81C   8   8   LDA #$04
2A:A81E   8   8   PHA
2A:A81F   8   8   PLB               ; Use data bank $04 for both levels of the table.
2A:A820   8   8   PEA $0000
2A:A823   8   8   PLD               ; Set D to zero for the map writer scratch.
2A:A824   8   8   REP #$31          ; Widen A and indexes and clear carry.
2A:A826  16  16   LDA $1FAD         ; Stage comes from $1FAD. The mask and shift keep the following addition free of incoming carry.
2A:A829  16  16   AND #$00FF
2A:A82C  16  16   ASL A
2A:A82D  16  16   TAX
2A:A82E  16  16   TYA
2A:A82F  16  16   ADC $DE24,X       ; For stage five, $04:DE2E holds relative offset $008E from $DE24. Add the doubled selector to that offset.
2A:A832  16  16   TAX
2A:A833  16  16   LDA $DE24,X       ; Read the absolute script address at $04:DEB2 plus twice the selector.
2A:A836  16  16   STA $20           ; Save that word in direct-page scratch $20, with DBR still $04.
2A:A838  16  16   LDX #$5000
2A:A83B  16  16   STX $1FDE         ; Initialize the default destination base.
2A:A83E  16  16   LDX $09C5
2A:A841  16  16   STX $1FEA         ; Copy the default layout parameter.
2A:A844  16  16   LDX #$0000
2A:A847  16  16   LDA ($20)         ; Load the first word. The five scripts start with $8201.
2A:A849  16  16   BNE $2A:A84E      ; A nonzero header proceeds to layout selection.
2A:A84B  16  16   JMP $A8EB         ; A zero word would skip directly to restoration.
```

### 2A:A84E

Select the foreground path for the five stage scripts.

```asm
; Source    M   X   Instruction       Interpretation
2A:A84E  16  16   LSR A
2A:A84F  16  16   BCS $2A:A860      ; The low bit of the header is set, retaining X zero and bypassing the alternate layout setup.
2A:A851  16  16   LDX #$5800
2A:A854  16  16   STX $1FDE
2A:A857  16  16   LDX $09C8
2A:A85A  16  16   STX $1FEA
2A:A85D  16  16   LDX #$7E00
2A:A860  16  16   STX $28           ; Save zero for the normal layout.
2A:A862  16  16   LDY #$0001        ; Begin reading at script byte one.
```

### 2A:A865

Decode a one-cell map edit.

```asm
; Source    M   X   Instruction       Interpretation
2A:A865  16  16   REP #$20
2A:A867  16  16   STZ $1FE2         ; Clear per-command counters.
2A:A86A  16  16   STZ $1FE0
2A:A86D  16  16   LDX #$0020
2A:A870  16  16   STZ $1FE6         ; Start with a horizontal cursor.
2A:A873  16  16   LDA ($20),Y       ; Read the command byte as part of a word.
2A:A875  16  16   AND #$007F
2A:A878  16  16   BEQ $2A:A8EB      ; Stop if the low seven bits are zero. The next command in each selected script is a terminator.
2A:A87A  16  16   LSR A
2A:A87B  16  16   BCC $2A:A886      ; The masked command $02 shifts to count one with carry clear.
2A:A87D  16  16   LDX #$0001
2A:A880  16  16   INC $1FE6
2A:A883  16  16   INC $1FE6
2A:A886  16  16   STX $08
2A:A888  16  16   STA $0A           ; Set the number of cells for the command.
2A:A88A  16  16   LDA ($20),Y
2A:A88C  16  16   AND #$0081
2A:A88F  16  16   STA $1FE4         ; Preserve command bits 7 and 0 separately from the count.
2A:A892  16  16   INY
2A:A893  16  16   LDA ($20),Y       ; Read the X word at script offset two.
2A:A895  16  16   CLC
2A:A896  16  16   ADC $2C           ; Add the fixed or caller-provided X origin.
2A:A898  16  16   STA $00           ; Publish the target X to the lookup scratch.
2A:A89A  16  16   INY
2A:A89B  16  16   INY
2A:A89C  16  16   LDA ($20),Y       ; Read Y at script offset four.
2A:A89E  16  16   CLC
2A:A89F  16  16   ADC $2E           ; Add the Y origin.
2A:A8A1  16  16   STA $02           ; Publish the target Y.
2A:A8A3  16  16   INY
2A:A8A4  16  16   INY
2A:A8A5  16  16   LDA ($20),Y       ; Read the relative value offset, nine in each selected script.
2A:A8A7  16  16   CLC
2A:A8A8  16  16   ADC $20           ; Add the script base, still in data bank $04.
2A:A8AA  16  16   STA $24           ; Save the resolved word address at scratch $24.
2A:A8AC  16  16   INY
2A:A8AD  16  16   INY
2A:A8AE  16  16   PHY
2A:A8AF  16  16   LDA $28
2A:A8B1  16  16   BNE $2A:A8B9      ; Nonzero layout would take the other lookup.
2A:A8B3  16  16   JSL $08CC28       ; $08:CC28 computes the foreground cell offset using the $7E:E800 scene layout. It returns with M=16 and X=16.
2A:A8B7  16  16   BRA $2A:A8BD      ; Join the cell write.
```

### 2A:A8BD

Commit the selected cell in WRAM.

```asm
; Source    M   X   Instruction       Interpretation
2A:A8BD  16  16   PLY
2A:A8BE  16  16   CLC
2A:A8BF  16  16   ADC $28           ; Add the saved layout base, zero here.
2A:A8C1  16  16   TAX
2A:A8C2  16  16   LDA ($24)         ; Read the replacement word from the script-relative pointer.
2A:A8C4  16  16   STA $7E2800,X     ; Write the map cell at $7E:2800 plus the resolved byte offset. Follow-up display bookkeeping is outside this block.
```

### 2A:A8EB

Restore the actor context after the script terminator.

```asm
; Source    M   X   Instruction       Interpretation
2A:A8EB  16  16   PLB               ; Restore the incoming data bank.
2A:A8EC  16  16   PLD               ; Restore the slot direct page.
2A:A8ED  16  16   PLP               ; Recover the caller status including M and X.
```

### 2A:A8EE

Return to the block controller.

```asm
; Source    M   X   Instruction       Interpretation
2A:A8EE   8   8   RTL               ; Both reviewed call sites expect byte A and byte indexes after PLP.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `MegaEDXCore/Research/mmx2-usa-runtime.json`
- `XSharp.LevelSandbox/Assets/Levels/X2/05.xlevel`
- `docs/enemies/native/review/X2-BleckerSpotlight.md`
- `XSharp.Enemies.X2/Module.cs`
- `XSharp.Enemies.X2/Roster.cs`
- `XSharp.Enemies.X2/Enemies/Functional/BleckerSpotlight.cs`
- `XSharp.Enemies.X2/Enemies/Functional/Blecker.cs`

## Open questions

- The alarm is shared, subject to residency and update order. No live evidence confirms player entry into each proximity interval, slot availability or simultaneous activations.
- For uninterrupted falling with a zero initial Y fraction, the displacement after n moves is 4n + n(n+1)/8 pixels. Y=439 first exceeds 528 on move 15, and Y=1495 first exceeds 1552 on move 11. The next active call schedules release. This calculation assumes step zero at activation. The negative-subtype initializer does not clear +$03 itself. Fresh slot initialization and $00:DB5C cleanup are relevant to reuse.
- The X2 module explicitly registers spotlight $55 and Blecker reads its alarm. Neither fact demonstrates a working $54 controller or type 1 constructor in the host. The roster also uses metadata-driven registration. No actor name, rendered effect, map refresh timing or runtime parity is inferred from these static findings.
