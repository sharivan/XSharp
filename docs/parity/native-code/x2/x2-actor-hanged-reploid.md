# X2 — Hanged Reploid defeat, drops and fragment scheduling

X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. The 13 ordinary stage streams contain 15 type 3 ID $11 placements, all variant zero in stage $01, from $29:D637 through $29:D90A. The released actor takes a two-call death route. First it requests an explosion and rolls drop row zero. Next it attempts six small $2B records in descending order $99 through $94. A headless torso enters the second phase directly with five attempts. The surviving head can instead request a drop and retire without this loop. A failed fragment allocation consumes that subtype. Only a fragment that reaches its initializer consumes the two velocity draws. The current C# sources implement the sixth subtype and the intact drop thresholds, extending the earlier review. The native actor can also stay in its setup state when no chain slot is free. HangedReploidMotion.Advance enters hanging from state zero without this capacity check.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Event $11 direct page | +$01 | 1 | Major phase 0 initializes, 2 runs actions, 4 dispatches death. | `01:BDE2`, `01:BE40`, `01:BF52`, `01:C0E7`, `01:C26B` |
| Event $11 direct page | +$02 | 1 | Even byte offset. During life it selects one of five actions. During death, 0 rolls a drop, 2 scatters, 4 retires. | `01:BE28`, `01:BE42`, `01:BE95`, `01:BF54`, `01:C0EB`, `01:C26D`, `01:C270`, `01:C28E` |
| Event $11 direct page | +$03 | 1 | Nested step byte. Surviving-head step $0C selects the direct explosion and drop path. | `01:BF3C`, `01:BF89`, `01:C0EE`, `01:C12B` |
| Event $11 direct page | +$27 | 1 | Initial one HP is replaced by eight on release. | `01:BE07`, `01:BF83` |
| Event $11 direct page | +$35 | 1 | Byte counter decremented before each small-slot search. Intact seed seven and torso seed six allow exactly six or five attempts. | `01:BDFD`, `01:C28A`, `01:C0E3`, `01:C2BD`, `01:C2D4` |
| Event $11 direct page | +$36 | 2 | Support slot offset. Zero skips clearing. Nonzero causes two word clears at the linked address and one on this link. | `01:BE59`, `01:C2AF`, `01:C2B3`, `01:C2B6`, `01:C2B9` |
| Event $11 direct page | +$20 | 2 | Collision descriptor word relative to the actor data bank. Released checks select $C2FE. | `01:BF7A`, `01:C29E`, `01:C2A1` |
| Small pool | $1818 + $20*i | 2 | First two slot bytes tested jointly. Slots 0 through 39 serve both the support and fragment requests. | `00:DA99`, `00:DA9C`, `00:DAA3`, `00:DAA7`, `01:BE4F`, `01:C2C4` |
| Pickup pool | $1518 + $30*i | 2 | Two-byte header tested for zero at each of 16 possible offsets before $1818. | `00:DA7F`, `00:DA82`, `00:DA89`, `00:DA8D` |
| Drop weights in DBR $06 | $B096 | 8 | Row zero weights in decimal are 191, 40, 0, 24, 0, 1, 0, 0. These partition the 256 possible draw bytes. They do not measure empirical frequencies. | `08:DFF5`, `08:DFF8`, `08:E000`, `08:E003` |
| Small type $2B | +$0B | 1 | Initially $99 through $94 or $98 through $94. Low seven bits select the descriptor, bit 7 requests two random draws, then the whole byte becomes slot parity encoded as zero or $20. | `01:C2D9`, `01:F085`, `01:F0BC`, `01:F0E8`, `01:F12A` |
| Small type $2B | +$0C | 2 | Optional bounce threshold in integer Y pixels. Zero suppresses the bounce path. | `01:C2DE`, `01:F0F3`, `01:F0F5` |
| Small type $2B | +$0E | 2 | Indirect pointer to the descriptor table, set to $EB38 for these records. | `01:F073`, `01:F07F`, `01:F090`, `01:F0EB` |
| Small type $2B | +$10 | 1 | Byte update counter. Its low bit must differ from the slot number low bit to request presentation. | `01:F0B8`, `01:F10A`, `01:F127`, `01:F129` |
| Small type $2B | +$11 | 1 | Parent attributes copied after masking with $F1. Setup can then merge a table nibble. | `01:C2EF`, `01:C2F1`, `01:F09B`, `01:F0A9` |
| Small type $2B | +$1A | 2 | Horizontal speed in signed 8.8 pixels per call from one of eight words. | `01:F0CD`, `01:F0D0` |
| Small type $2B | +$1C | 2 | Upward speed in signed 8.8 pixels per call from a separate draw. | `01:F0DA`, `01:F0DD` |
| Small type $2B | +$1E | 2 | Word $0030 sets downward acceleration to 48 subpixels per update squared and the adjacent horizontal term to zero. | `01:F0C0`, `01:F0C3`, `01:F11F` |
| DBR $06 descriptor records | $EB88..$EB9F | 24 | Six four-byte rows for masked indices $14 through $19. Bytes 0, 1 and 3 are $11, $0D and $02. The selectors in byte 2 are $0C, $0D, $0E, $10, $11 and $06. | `01:F085`, `01:F090`, `01:F0AE`, `01:F0B4`, `01:F0EB` |
| DBR $06 speed tables | $EE38..$EE57 | 32 | Two tables of eight little-endian words. Horizontal values are -512, -256, 128, 384, -640, -384, 256 and 512. Upward values are 768, 1024, 1408, 640, 896, 1152, 1280 and 512. | `01:F0C9`, `01:F0CD`, `01:F0D6`, `01:F0DA` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:FBB0` | `B3 FC` | `00` | `00:FCB3` | `00:D225` | Event ID $11 word in the type 3 table. |
| `01:BDE7` | `ED BD` | `01` | `01:BDED` | `01:BDE4` | Initialization. |
| `01:BDE9` | `21 BE` | `01` | `01:BE21` | `01:BDE4` | Active processing. |
| `01:BDEB` | `70 C2` | `01` | `01:C270` | `01:BDE4` | Death dispatch. |
| `01:BE45` | `4F BE` | `01` | `01:BE4F` | `01:BE2A` | Action zero requests the support. |
| `01:BE47` | `9A BE` | `01` | `01:BE9A` | `01:BE2A` | Action two sways after support allocation. |
| `01:BE49` | `3C BF` | `01` | `01:BF3C` | `01:BE2A` | Action four runs the released body. |
| `01:BE4B` | `8D C0` | `01` | `01:C08D` | `01:BE2A` | Action six runs the headless body. |
| `01:BE4D` | `EE C0` | `01` | `01:C0EE` | `01:BE2A` | Action eight runs the surviving head. |
| `01:BF63` | `71 BF` | `01` | `01:BF71` | `01:BF3E` | First released step. |
| `06:C2DE` | `FE C2` | `06` | `06:C2FE` | `01:C29E` | Fourth receiver word at byte offset six in data bank $06. |
| `01:C13A` | `5F C2` | `01` | `01:C25F` | `01:C0F0` | Head step $0C dispatches to direct defeat. |
| `01:C275` | `7B C2` | `01` | `01:C27B` | `01:C272` | Intact defeat entry. |
| `01:C277` | `91 C2` | `01` | `01:C291` | `01:C272` | Scatter the remaining pieces. |
| `01:C279` | `94 C2` | `01` | `01:C294` | `01:C272` | Bypass scatter. |
| `01:C292` | `BD C2` | `01` | `01:C2BD` | `01:C291` | Enter the predecrement loop. |
| `08:E00D` | `35 E0` | `08` | `08:E035` | `08:E00A` | Outcome zero returns directly. |
| `08:E00F` | `2A E0` | `08` | `08:E02A` | `08:E00A` | Outcome one requests type two. |
| `08:E013` | `21 E0` | `08` | `08:E021` | `08:E00A` | Outcome three requests type one. |
| `08:E017` | `2F E0` | `08` | `08:E02F` | `08:E00A` | Outcome five requests type four. |
| `00:F6A9` | `AE F7` | `00` | `00:F7AE` | `00:D01C` | Small type $2B entry at $F653 plus $56. |
| `01:F074` | `38 EB` | `06` | `06:EB38` | `01:F073` | Immediate base used indirectly through +$0E and DBR $06. |
| `00:FCB4` | `E2 BD 01` | encoded | `01:BDE2` | `00:FCB3` | Body controller. |
| `01:BE50` | `97 DA 00` | encoded | `00:DA97` | `01:BE4F` | Support search. |
| `01:C2C5` | `97 DA 00` | encoded | `00:DA97` | `01:C2C4` | Fragment search. |
| `01:C285` | `F5 DF 08` | encoded | `08:DFF5` | `01:C284` | Intact drop lookup. |
| `01:C266` | `F5 DF 08` | encoded | `08:DFF5` | `01:C265` | Head drop lookup. |
| `00:F7AF` | `68 F0 01` | encoded | `01:F068` | `00:F7AE` | Debris controller. |
| `01:F0C6` | `42 CB 08` | encoded | `08:CB42` | `01:F0C5` | Horizontal draw. |
| `01:F0D3` | `42 CB 08` | encoded | `08:CB42` | `01:F0D2` | Upward draw. |
| `01:C09F` | `A3 C0` | `01` | `01:C0A3` | `01:C08F` | First torso step. |
| `01:C0A1` | `C8 C0` | `01` | `01:C0C8` | `01:C08F` | Falling torso step. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:D221

Dispatch type 3 event $11.

```asm
; Source    M   X   Instruction       Interpretation
00:D221   8   8   LDA $0A           ; The event ID at +$0A is doubled as an eight-bit value.
00:D223   8   8   ASL A
00:D224   8   8   TAX
00:D225   8   8   JMP ($FB8E,X)     ; Offset $22 selects program-bank word $FBB0.
```

### 00:FCB3

Bridge to the enemy controller.

```asm
; Source    M   X   Instruction       Interpretation
00:FCB3   8   8   JSL $01BDE2       ; Call bank $01 with the actor direct page.
00:FCB7   8   8   RTS
```

### 01:BDE2

Select the major routine.

```asm
; Source    M   X   Instruction       Interpretation
01:BDE2   8   8   LDX $01
01:BDE4   8   8   JMP ($BDE7,X)     ; Offsets 0, 2 and 4 select setup, live processing and death.
```

### 01:BDED

Initialize the actor and save its anchor.

```asm
; Source    M   X   Instruction       Interpretation
01:BDED   8   8   JSL $00DA22       ; The common setup writes major phase two.
01:BDF1   8   8   LDA $11
01:BDF3   8   8   STA $34           ; Preserve the initial attributes.
01:BDF5   8   8   LDA #$02
01:BDF7   8   8   STA $28           ; Set damage row two.
01:BDF9   8   8   LDA #$04
01:BDFB   8   8   STA $12           ; Store four in +$12.
01:BDFD   8   8   STZ $35           ; Clear the future fragment counter and +$3C.
01:BDFF   8   8   STZ $3C
01:BE01   8   8   LDA #$02
01:BE03   8   8   STA $26           ; Set contact damage two.
01:BE05   8   8   LDA #$01
01:BE07   8   8   STA $27           ; Start at one HP.
01:BE09   8   8   LDA #$01
01:BE0B   8   8   JSL $08C690       ; Select animation one.
01:BE0F   8   8   REP #$20
01:BE11  16   8   LDA $05
01:BE13  16   8   STA $38           ; Copy integer X into the anchor word.
01:BE15  16   8   LDA #$C2F4
01:BE18  16   8   STA $20           ; Install the initial descriptor offset.
01:BE1A  16   8   SEP #$20
01:BE1C   8   8   STZ $02           ; Clear both action and step for the next dispatch.
01:BE1E   8   8   STZ $03
01:BE20   8   8   RTL
```

### 01:BE21

Run the selected action before the outer retention test.

```asm
; Source    M   X   Instruction       Interpretation
01:BE21   8   8   LDA $34
01:BE23   8   8   TSB $11           ; Set the saved attribute bits in +$11.
01:BE25   8   8   JSR $C2F6         ; Refresh the acceleration byte.
01:BE28   8   8   LDX $02
01:BE2A   8   8   JSR ($BE45,X)     ; Index five action words with the unscaled byte at +$02.
01:BE2D   8   8   JSL $08C673       ; Advance animation even after the action has selected death.
01:BE31   8   8   JSL $00D813       ; Check the current integer position against an expanded camera rectangle.
01:BE35   8   8   BCS $01:BE3B      ; Carry set selects the retirement override. This follows any earlier major phase change.
01:BE37   8   8   JML $00D859       ; Otherwise tail-call the presentation service.
```

### 01:BE3B

Override a pending death phase when out of bounds.

```asm
; Source    M   X   Instruction       Interpretation
01:BE3B   8   8   JSR $C2AC         ; Clear the support link.
01:BE3E   8   8   LDA #$04
01:BE40   8   8   STA $01           ; Enter major phase four.
01:BE42   8   8   STA $02           ; Force action four, bypassing the drop and fragment entries on the next dispatch.
01:BE44   8   8   RTL
```

### 00:D813

Compute the unsigned retention window.

```asm
; Source    M   X   Instruction       Interpretation
00:D813   8   8   REP #$20
00:D815  16   8   SEC
00:D816  16   8   LDA $05
00:D818  16   8   SBC $1E5D         ; Subtract camera X, then bias by 64.
00:D81B  16   8   CLC
00:D81C  16   8   ADC #$0040
00:D81F  16   8   CMP #$0180
00:D822  16   8   BCS $00:D831      ; Carry set rejects X outside the wrapped half-open interval [-64,320).
00:D824  16   8   SEC
00:D825  16   8   LDA $08
00:D827  16   8   SBC $1E60         ; Apply the same bias to relative Y.
00:D82A  16   8   CLC
00:D82B  16   8   ADC #$0040
00:D82E  16   8   CMP #$0160        ; The Y interval is [-64,288).
00:D831  16   8   SEP #$20          ; SEP changes width without changing the comparison carry.
00:D833   8   8   RTL
```

### 01:BE4F

Request a support record before entering sway.

```asm
; Source    M   X   Instruction       Interpretation
01:BE4F   8   8   JSL $00DA97       ; Search the same small pool later used by debris. This call returns a wide X.
01:BE53   8   8   BNE $01:BE97      ; Failure skips all setup and leaves action zero for another scheduled attempt.
```

### 01:BE55

Configure a linked type $0F support only on success.

```asm
; Source    M   X   Instruction       Interpretation
01:BE55   8  16   SEP #$20
01:BE57   8  16   REP #$10
01:BE59   8  16   STX $36           ; Retain the 16-bit child offset.
01:BE5B   8  16   LDA #$01
01:BE5D   8  16   STA $0000,X       ; Activate the selected child.
01:BE60   8  16   LDA #$0F
01:BE62   8  16   STA $000A,X       ; Set small type $0F.
01:BE65   8  16   LDA $11
01:BE67   8  16   STA $0011,X       ; Copy attributes and then +$18 from the parent.
01:BE6A   8  16   LDA $18
01:BE6C   8  16   STA $0018,X
01:BE6F   8  16   STZ $0001,X       ; Clear child state bytes one through three and +$1E.
01:BE72   8  16   STZ $0002,X
01:BE75   8  16   STZ $0003,X
01:BE78   8  16   STZ $001E,X
01:BE7B   8  16   REP #$20
01:BE7D  16  16   LDA $05
01:BE7F  16  16   STA $0005,X       ; Copy integer X without its fractional byte.
01:BE82  16  16   LDA $08
01:BE84  16  16   SEC
01:BE85  16  16   SBC #$0014
01:BE88  16  16   STA $0008,X       ; Place the support 20 pixels above the parent.
01:BE8B  16  16   SEP #$20
01:BE8D   8  16   LDA #$01
01:BE8F   8  16   JSL $08C690       ; Restart the parent selector.
01:BE93   8  16   LDA #$02
01:BE95   8  16   STA $02           ; Only this successful path selects action two.
01:BE97   8  16   SEP #$10          ; Both paths restore byte indexes.
01:BE99   8   8   RTS
```

### 01:BF3C

Run a released action before its weapon check.

```asm
; Source    M   X   Instruction       Interpretation
01:BF3C   8   8   LDX $03
01:BF3E   8   8   JSR ($BF63,X)     ; Call the current movement step.
01:BF41   8   8   LDA #$06
01:BF43   8   8   JSR $C298         ; Use byte offset six for the intact receiver.
01:BF46   8   8   BEQ $01:BF56      ; A zero result skips damage reactions.
01:BF48   8   8   BMI $01:BF50      ; A negative result requests full defeat.
01:BF4A   8   8   LDA #$0E
01:BF4C   8   8   TRB $11           ; A nonzero nonnegative result clears attribute bits 1 through 3.
01:BF4E   8   8   BRA $01:BF56      ; Join contact processing.
```

### 01:BF50

Select full defeat but finish contact processing.

```asm
; Source    M   X   Instruction       Interpretation
01:BF50   8   8   LDA #$04
01:BF52   8   8   STA $01           ; Switch to major phase four.
01:BF54   8   8   STZ $02           ; Use the first death entry on the next call if the outer retention test permits.
01:BF56   8   8   LDA #$FE
01:BF58   8   8   STA $20           ; Restore the descriptor word $C2FE as two byte writes.
01:BF5A   8   8   LDA #$C2
01:BF5C   8   8   STA $21
01:BF5E   8   8   JSL $08D752       ; The contact service is still called.
01:BF62   8   8   RTS
```

### 01:BF71

Initialize the released body and unlink its support.

```asm
; Source    M   X   Instruction       Interpretation
01:BF71   8   8   REP #$20
01:BF73  16   8   STZ $1A           ; Zero both velocity words.
01:BF75  16   8   STZ $1C
01:BF77  16   8   LDA #$C2FE
01:BF7A  16   8   STA $20           ; Set receiver offset $C2FE.
01:BF7C  16   8   SEP #$20
01:BF7E   8   8   JSR $C2AC         ; Clear the linked support now, so later cleanup can see a zero link.
01:BF81   8   8   LDA #$08
01:BF83   8   8   STA $27           ; The released body receives eight HP.
01:BF85   8   8   STZ $1F           ; Clear horizontal acceleration.
01:BF87   8   8   LDA #$02
01:BF89   8   8   STA $03           ; Select step two.
01:BF8B   8   8   RTS
```

### 01:C298

Resolve the receiver descriptor while preserving hit flags.

```asm
; Source    M   X   Instruction       Interpretation
01:C298   8   8   REP #$30
01:C29A  16  16   AND #$00FF        ; Keep only the supplied byte offset.
01:C29D  16  16   TAX
01:C29E  16  16   LDA $C2D8,X       ; The fourth word at $06:C2DE is $C2FE for the released body.
01:C2A1  16  16   STA $20           ; Install the word into +$20.
01:C2A3  16  16   SEP #$20
01:C2A5   8  16   JSL $08D79A       ; Call the weapon service with byte A and wide indexes.
01:C2A9   8  16   SEP #$30          ; Force byte widths without disturbing Z or N used by the caller.
01:C2AB   8   8   RTS
```

### 01:C08D

Dispatch the torso step before the contact pass.

```asm
; Source    M   X   Instruction       Interpretation
01:C08D   8   8   LDX $03
01:C08F   8   8   JSR ($C09F,X)     ; Choose the first or falling step by even offset.
01:C092   8   8   LDA #$F4
01:C094   8   8   STA $20           ; Restore $C2F4 as two descriptor bytes.
01:C096   8   8   LDA #$C2
01:C098   8   8   STA $21
01:C09A   8   8   JSL $08D752       ; Contact processing follows the chosen step.
01:C09E   8   8   RTS
```

### 01:C0A3

Set up the headless fall.

```asm
; Source    M   X   Instruction       Interpretation
01:C0A3   8   8   JSR $C2AC         ; Unlink the support.
01:C0A6   8   8   JSL $08E0F0       ; Request the first explosion.
01:C0AA   8   8   LDA #$13
01:C0AC   8   8   JSL $08C690       ; Select script $13.
01:C0B0   8   8   REP #$20
01:C0B2  16   8   STZ $1A           ; Clear both velocity words.
01:C0B4  16   8   STZ $1C
01:C0B6  16   8   LDA #$C2F4
01:C0B9  16   8   STA $20           ; Set the torso descriptor.
01:C0BB  16   8   SEP #$20
01:C0BD   8   8   LDA #$01
01:C0BF   8   8   STA $27           ; Reset HP to one.
01:C0C1   8   8   STZ $1F           ; Clear the horizontal acceleration byte.
01:C0C3   8   8   LDA #$02
01:C0C5   8   8   STA $03           ; Enter step two.
01:C0C7   8   8   RTS
```

### 01:C0C8

Separate the headless torso from intact defeat.

```asm
; Source    M   X   Instruction       Interpretation
01:C0C8   8   8   JSL $08D79A
01:C0CC   8   8   BNE $01:C0DD      ; Any nonzero weapon result jumps past movement.
01:C0CE   8   8   JSL $00D98D       ; Integrate velocity only on the no-hit path.
01:C0D2   8   8   JSL $08CD5E       ; Resolve terrain before checking the floor bit.
01:C0D6   8   8   LDA $2B
01:C0D8   8   8   BIT #$04
01:C0DA   8   8   BNE $01:C0DD      ; Floor contact joins the accepted-hit branch.
01:C0DC   8   8   RTS
```

### 01:C0DD

Schedule torso scattering after the second explosion.

```asm
; Source    M   X   Instruction       Interpretation
01:C0DD   8   8   JSL $08E0F0       ; Request the torso explosion. There is no drop roll here.
01:C0E1   8   8   LDA #$06
01:C0E3   8   8   STA $35           ; Seed six for five predecremented requests.
01:C0E5   8   8   LDA #$04
01:C0E7   8   8   STA $01           ; Set major phase four.
01:C0E9   8   8   LDA #$02
01:C0EB   8   8   STA $02           ; Set action two to enter the fragment loop directly.
01:C0ED   8   8   RTS
```

### 01:C0EE

Select the surviving-head step and check hit order.

```asm
; Source    M   X   Instruction       Interpretation
01:C0EE   8   8   LDX $03
01:C0F0   8   8   JSR ($C12E,X)     ; Seven step words end with the direct defeat handler.
01:C0F3   8   8   LDA $03
01:C0F5   8   8   CMP #$0A
01:C0F7   8   8   BCS $01:C100      ; Steps $0A and higher skip support testing.
01:C0F9   8   8   LDA #$00
01:C0FB   8   8   JSR $C298         ; Use receiver offset zero for the support.
01:C0FE   8   8   BNE $01:C114      ; A hit here skips the head test.
01:C100   8   8   LDA #$02
01:C102   8   8   JSR $C298         ; Use receiver offset two for the head.
01:C105   8   8   BNE $01:C126      ; A nonzero result schedules step $0C.
```

### 01:C126

Schedule the final head step after a hit.

```asm
; Source    M   X   Instruction       Interpretation
01:C126   8   8   JSR $C2AC         ; Unlink the support first.
01:C129   8   8   LDA #$0C
01:C12B   8   8   STA $03           ; Step $0C selects the last head entry.
01:C12D   8   8   RTS
```

### 01:C25F

Request an explosion and drop without fragments.

```asm
; Source    M   X   Instruction       Interpretation
01:C25F   8   8   JSL $08E0F0       ; Request the head explosion.
01:C263   8   8   LDA #$00
01:C265   8   8   JSL $08DFF5       ; Invoke row zero immediately on this live action.
01:C269   8   8   LDA #$04
01:C26B   8   8   STA $01           ; Select major phase four.
01:C26D   8   8   STA $02           ; Select the direct retirement entry, bypassing the counter loop.
01:C26F   8   8   RTS
```

### 01:C270

Separate three death actions.

```asm
; Source    M   X   Instruction       Interpretation
01:C270   8   8   LDX $02
01:C272   8   8   JMP ($C275,X)     ; The same +$02 byte now indexes three death words at $C275.
```

### 01:C27B

Perform the first intact death update.

```asm
; Source    M   X   Instruction       Interpretation
01:C27B   8   8   JSR $C2AC         ; Clear any remaining support record.
01:C27E   8   8   JSL $08E0F0       ; Request an explosion before selecting a drop.
01:C282   8   8   LDA #$00
01:C284   8   8   JSL $08DFF5       ; Roll row zero independently of explosion allocation success.
01:C288   8   8   LDA #$07
01:C28A   8   8   STA $35           ; Seed seven, one greater than the maximum fragment count.
01:C28C   8   8   LDA #$02
01:C28E   8   8   STA $02           ; Defer action two to the next dispatch. No animation call follows this path.
01:C290   8   8   RTL
```

### 01:C291

Finish scattering and retire the parent.

```asm
; Source    M   X   Instruction       Interpretation
01:C291   8   8   JSR $C2BD         ; Run every fragment attempt within this one call.
01:C294   8   8   JML $00DB4B       ; Tail-call shared removal. Direct action four enters at this jump.
```

### 01:C2AC

Unlink the small support record.

```asm
; Source    M   X   Instruction       Interpretation
01:C2AC   8   8   PHP
01:C2AD   8   8   REP #$30
01:C2AF  16  16   LDX $36           ; Read a word offset from parent +$36.
01:C2B1  16  16   BEQ $01:C2BB      ; A zero link bypasses all writes.
01:C2B3  16  16   STZ $0000,X       ; Clear the first two words of the linked slot.
01:C2B6  16  16   STZ $0002,X
01:C2B9  16  16   STZ $36           ; Clear the parent link as a word.
01:C2BB  16  16   PLP               ; Restore the incoming status before RTS.
```

### 01:C2BC

Return to the caller with restored status.

```asm
; Source    M   X   Instruction       Interpretation
01:C2BC   8   8   RTS               ; The intact death caller entered with both registers narrow.
```

### 01:C2BD

Consume one ordinal before each attempt.

```asm
; Source    M   X   Instruction       Interpretation
01:C2BD   8   8   DEC $35           ; Decrement the byte. The first entry uses X8 and subsequent attempts have X16. None of these operations depend on index width.
01:C2BF   8   8   BNE $01:C2C4      ; Only nonzero values attempt a new allocation.
01:C2C1   8   8   SEP #$10          ; Restore byte indexes after the last attempt.
01:C2C3   8   8   RTS
```

### 01:C2C4

Search for a small slot.

```asm
; Source    M   X   Instruction       Interpretation
01:C2C4   8   8   JSL $00DA97       ; The allocator forces wide indexes and returns with byte A. This JSL is independent of incoming X width.
```

### 01:C2C8

Populate each successful fragment record.

```asm
; Source    M   X   Instruction       Interpretation
01:C2C8   8  16   BNE $01:C2BD      ; On failure consume the next ordinal without initializing this one.
01:C2CA   8  16   LDA #$01
01:C2CC   8  16   STA $0000,X       ; Write one to the low active byte. The successful header test guarantees +$01 was zero.
01:C2CF   8  16   LDA #$2B
01:C2D1   8  16   STA $000A,X       ; Store type $2B.
01:C2D4   8  16   LDA $35
01:C2D6   8  16   CLC
01:C2D7   8  16   ADC #$93          ; Add $93 to the remaining ordinal. Intact starts at $99, headless at $98. Both stop after $94.
01:C2D9   8  16   STA $000B,X       ; Keep bit 7 set for the later initializer.
01:C2DC   8  16   REP #$20
01:C2DE  16  16   STZ $000C,X       ; Clear the optional bounce word.
01:C2E1  16  16   LDA $05
01:C2E3  16  16   STA $0005,X       ; Copy integer X only.
01:C2E6  16  16   LDA $08
01:C2E8  16  16   STA $0008,X       ; Copy integer Y only.
01:C2EB  16  16   SEP #$20
01:C2ED   8  16   LDA $11
01:C2EF   8  16   AND #$F1
01:C2F1   8  16   STA $0011,X       ; Copy parent attributes masked by $F1.
01:C2F4   8  16   BRA $01:C2BD      ; Return to the byte decrement without waiting for another actor call.
```

### 00:DA97

Search the forty small slots.

```asm
; Source    M   X   Instruction       Interpretation
00:DA97   8   8   REP #$30          ; The first REP handles callers with either index width.
00:DA99  16  16   LDX #$1818        ; Begin at $1818.
00:DA9C  16  16   LDA $0000,X
00:DA9F  16  16   BEQ $00:DAFF      ; Both header bytes must be zero for success.
00:DAA1  16  16   TXA
00:DAA2  16  16   CLC
00:DAA3  16  16   ADC #$0020        ; Stride is 32 bytes.
00:DAA6  16  16   TAX
00:DAA7  16  16   CPX #$1D18
00:DAAA  16  16   BCC $00:DA9C      ; Stop before $1D18.
00:DAAC  16  16   SEP #$20
00:DAAE   8  16   LDA #$01          ; Failure sets Z clear and retains a wide X.
00:DAB0   8  16   RTL
```

### 00:DA7D

Search the separate pickup pool.

```asm
; Source    M   X   Instruction       Interpretation
00:DA7D   8  16   REP #$30
00:DA7F  16  16   LDX #$1518        ; Start at $1518. This allocator also accepts X8 on the life path.
00:DA82  16  16   LDA $0000,X
00:DA85  16  16   BEQ $00:DAFF      ; Branch on an empty two-byte header.
00:DA87  16  16   TXA
00:DA88  16  16   CLC
00:DA89  16  16   ADC #$0030        ; Each of the 16 records spans $30 bytes.
00:DA8C  16  16   TAX
00:DA8D  16  16   CPX #$1818
00:DA90  16  16   BCC $00:DA82      ; Repeat below $1818.
00:DA92  16  16   SEP #$20
00:DA94   8  16   LDA #$01          ; Return nonzero on exhaustion.
00:DA96   8  16   RTL
```

### 00:DAFF

Share the successful search return.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Force byte A and set Z, retaining the word index.
00:DB01   8  16   RTL
```

### 08:DFF5

Choose one row-zero drop using the random low byte.

```asm
; Source    M   X   Instruction       Interpretation
08:DFF5   8   8   ASL A             ; Three shifts multiply the row by eight.
08:DFF6   8   8   ASL A
08:DFF7   8   8   ASL A
08:DFF8   8   8   DEC A             ; Row zero starts at $FF before the first byte increment.
08:DFF9   8   8   TAX
08:DFFA   8   8   JSL $08CB42       ; One draw, with X preserved.
08:DFFE   8   8   INX               ; First increment wraps X to zero.
08:DFFF   8   8   SEC
08:E000   8   8   SBC $B096,X       ; Subtract the next weight from $06:B096 plus X. SEC prevents a previous borrow from carrying into this step.
08:E003   8   8   BCS $08:DFFE      ; Continue while no borrow occurred. Row zero sums to 256, so this path always exits by index five.
08:E005   8   8   TXA
08:E006   8   8   AND #$07          ; Use the low three index bits.
08:E008   8   8   ASL A
08:E009   8   8   TAX
08:E00A   8   8   JMP ($E00D,X)     ; Double the result for the eight-word jump table. Only 0, 1, 3 and 5 have positive weights in this row.
```

### 08:E035

Return without an item.

```asm
; Source    M   X   Instruction       Interpretation
08:E035   8   8   RTL               ; Draws $00 through $BE reach this empty outcome.
```

### 08:E02A

Request item type two.

```asm
; Source    M   X   Instruction       Interpretation
08:E02A   8   8   LDA #$02          ; Draws $BF through $E6 pass subtype two.
08:E02C   8   8   JMP $E036         ; Tail-call the type-two creator.
```

### 08:E021

Request item type one.

```asm
; Source    M   X   Instruction       Interpretation
08:E021   8   8   LDA #$01          ; Draws $E7 through $FE pass subtype one.
08:E023   8   8   JMP $DFCB         ; Tail-call the type-one creator.
```

### 08:E02F

Request item type four.

```asm
; Source    M   X   Instruction       Interpretation
08:E02F   8   8   JMP $E060         ; Only $FF reaches the life branch.
```

### 08:E036

Allocate the type-two drop.

```asm
; Source    M   X   Instruction       Interpretation
08:E036   8   8   REP #$10
08:E038   8  16   STA $0000         ; Save subtype before the search.
08:E03B   8  16   JSL $00DA7D       ; Search the pickup pool.
08:E03F   8  16   BNE $08:E05D      ; On failure skip all item writes.
08:E041   8  16   INC $0000,X       ; Activate the free slot.
08:E044   8  16   LDA #$02
08:E046   8  16   STA $000A,X       ; Store type two.
08:E049   8  16   LDA $0000
08:E04C   8  16   STA $000B,X       ; Restore subtype from scratch.
08:E04F   8  16   REP #$20
08:E051  16  16   LDA $05
08:E053  16  16   STA $0005,X       ; Copy integer X and Y to the new record.
08:E056  16  16   LDA $08
08:E058  16  16   STA $0008,X
08:E05B  16  16   SEP #$20
08:E05D   8  16   SEP #$10          ; Restore byte indexes.
08:E05F   8   8   RTL
```

### 08:DFCB

Allocate the type-one drop.

```asm
; Source    M   X   Instruction       Interpretation
08:DFCB   8   8   REP #$10
08:DFCD   8  16   STA $0000         ; Save subtype one.
08:DFD0   8  16   JSL $00DA7D       ; Search the same pickup pool.
08:DFD4   8  16   BNE $08:DFF2      ; A full pool discards the outcome.
08:DFD6   8  16   INC $0000,X       ; Activate the selected record.
08:DFD9   8  16   LDA #$01
08:DFDB   8  16   STA $000A,X       ; Store type one.
08:DFDE   8  16   LDA $0000
08:DFE1   8  16   STA $000B,X       ; Write the saved subtype.
08:DFE4   8  16   REP #$20
08:DFE6  16  16   LDA $05
08:DFE8  16  16   STA $0005,X       ; Copy both integer coordinates.
08:DFEB  16  16   LDA $08
08:DFED  16  16   STA $0008,X
08:DFF0  16  16   SEP #$20
08:DFF2   8  16   SEP #$10          ; Restore byte indexes.
08:DFF4   8   8   RTL
```

### 08:E060

Search for the type-four drop.

```asm
; Source    M   X   Instruction       Interpretation
08:E060   8   8   JSL $00DA7D       ; This call enters with narrow indexes and returns X16.
```

### 08:E064

Finish the type-four request.

```asm
; Source    M   X   Instruction       Interpretation
08:E064   8  16   BNE $08:E07C      ; Return without an item on failure.
08:E066   8  16   INC $0000,X       ; Activate the slot.
08:E069   8  16   LDA #$04
08:E06B   8  16   STA $000A,X       ; Set type four. No subtype is assigned here.
08:E06E   8  16   REP #$20
08:E070  16  16   LDA $05
08:E072  16  16   STA $0005,X       ; Copy integer X and Y.
08:E075  16  16   LDA $08
08:E077  16  16   STA $0008,X
08:E07A  16  16   SEP #$20
08:E07C   8  16   SEP #$10          ; Restore byte indexes.
08:E07E   8   8   RTL
```

### 00:D008

Dispatch active small records in ascending address order.

```asm
; Source    M   X   Instruction       Interpretation
00:D008   8   8   REP #$20
00:D00A  16   8   LDA #$1818
00:D00D  16   8   TCD               ; Set D to the current small slot.
00:D00E  16   8   SEP #$30
00:D010   8   8   LDA $00
00:D012   8   8   BEQ $00:D01F      ; Skip inactive entries.
00:D014   8   8   LDA #$80
00:D016   8   8   TRB $0E           ; Clear bit 7 of +$0E before dispatch.
00:D018   8   8   LDA $0A
00:D01A   8   8   ASL A
00:D01B   8   8   TAX
00:D01C   8   8   JSR ($F653,X)     ; Offset $56 selects the fragment handler for $2B.
00:D01F   8   8   REP #$21          ; REP clears carry and widens A.
00:D021  16   8   TDC
00:D022  16   8   ADC #$0020        ; Add the 32-byte stride to D in A.
00:D025  16   8   CMP #$1D18
00:D028  16   8   BCC $00:D00D      ; Continue while below $1D18.
00:D02A  16   8   SEP #$30
00:D02C   8   8   RTS
```

### 00:F7AE

Call the shared debris behavior.

```asm
; Source    M   X   Instruction       Interpretation
00:F7AE   8   8   JSL $01F068       ; Type $2B uses the bank-one entry at $F068.
00:F7B2   8   8   RTS
```

### 01:F068

Choose debris setup or flight.

```asm
; Source    M   X   Instruction       Interpretation
01:F068   8   8   LDA $01
01:F06A   8   8   BEQ $01:F06F      ; A fresh zero +$01 initializes motion.
01:F06C   8   8   JMP $F0F1         ; Later calls jump to flight.
```

### 01:F06F

Resolve the subtype and initialize independent velocity components.

```asm
; Source    M   X   Instruction       Interpretation
01:F06F   8   8   INC $01           ; Mark setup complete.
01:F071   8   8   REP #$20
01:F073  16   8   LDA #$EB38
01:F076  16   8   LDX $0A
01:F078  16   8   CPX #$37
01:F07A  16   8   BNE $01:F07F      ; Type $2B keeps $EB38. Only type $37 substitutes another table.
01:F07C  16   8   LDA #$ED34
01:F07F  16   8   STA $0E           ; The indirect pointer uses DBR $06 for descriptor reads.
01:F081  16   8   REP #$10
01:F083  16  16   LDA $0B
01:F085  16  16   AND #$007F        ; Mask to seven bits. Two shifts give a four-byte record stride.
01:F088  16  16   ASL A
01:F089  16  16   ASL A
01:F08A  16  16   TAY
01:F08B  16  16   SEP #$20
01:F08D   8  16   LDA #$00
01:F08F   8  16   XBA
01:F090   8  16   LDA ($0E),Y       ; Read record byte zero using the word displacement in Y.
01:F092   8  16   TAX
01:F093   8  16   LDA $7F8200,X
01:F097   8  16   STA $18           ; Transfer the resolved lookup byte into +$18.
01:F099   8  16   LDA $11
01:F09B   8  16   BIT #$0E
01:F09D   8  16   BNE $01:F0AB      ; The producer cleared bits 1 through 3, so the parent-derived cases use the default attribute path.
01:F09F   8  16   AND #$70
01:F0A1   8  16   STA $11           ; Retain bits 4 through 6.
01:F0A3   8  16   LDA $7F8300,X
01:F0A7   8  16   AND #$0F
01:F0A9   8  16   TSB $11           ; Merge the low attribute nibble.
01:F0AB   8  16   INY
01:F0AC   8  16   INY
01:F0AD   8  16   INY
01:F0AE   8  16   LDA ($0E),Y
01:F0B0   8  16   STA $12           ; Record byte three goes to +$12.
01:F0B2   8  16   DEY
01:F0B3   8  16   DEY
01:F0B4   8  16   LDA ($0E),Y
01:F0B6   8  16   STA $16           ; Record byte one goes to group +$16.
01:F0B8   8  16   STZ $10           ; Start the flight counter at zero.
01:F0BA   8  16   REP #$20
01:F0BC  16  16   BIT $0A           ; Word BIT on +$0A tests bit 7 of subtype +$0B through N.
01:F0BE  16  16   BPL $01:F0DF      ; These six subtypes all set N, so the velocity initialization runs.
01:F0C0  16  16   LDA #$0030
01:F0C3  16  16   STA $1E           ; Store $0030 as a word. This also clears horizontal acceleration at +$1F.
01:F0C5  16  16   JSL $08CB42       ; Draw once for horizontal speed.
01:F0C9  16  16   AND #$000E
01:F0CC  16  16   TAX
01:F0CD  16  16   LDA $EE38,X       ; Use even byte offset 0 through 14 into eight signed words at $06:EE38.
01:F0D0  16  16   STA $1A           ; Set signed horizontal 8.8 velocity.
01:F0D2  16  16   JSL $08CB42       ; Draw independently for upward speed.
01:F0D6  16  16   AND #$000E
01:F0D9  16  16   TAX
01:F0DA  16  16   LDA $EE48,X       ; Read a second eight-word table at $06:EE48.
01:F0DD  16  16   STA $1C           ; Set signed upward 8.8 velocity.
01:F0DF  16  16   TDC               ; Recover the small-slot base from D.
01:F0E0  16  16   SEC
01:F0E1  16  16   SBC #$1818
01:F0E4  16  16   SEP #$20
01:F0E6   8  16   AND #$20
01:F0E8   8  16   STA $0B           ; Replace the original subtype with bit 5 of slot offset from $1818, alternating zero and $20.
01:F0EA   8  16   INY
01:F0EB   8  16   LDA ($0E),Y       ; Read descriptor byte two before selecting the initial animation. Subtype $99 selects six.
01:F0ED   8  16   JML $08C690       ; Tail-call selection. No movement occurs on this branch.
```

### 01:F0F1

Check the optional bounce and retention before moving.

```asm
; Source    M   X   Instruction       Interpretation
01:F0F1   8   8   REP #$20
01:F0F3  16   8   LDA $0C
01:F0F5  16   8   BEQ $01:F108      ; The producer wrote zero to +$0C, bypassing the entire bounce calculation.
01:F0F7  16   8   CMP $08
01:F0F9  16   8   BCS $01:F108      ; For other users, a stored limit at or above current Y also skips the bounce.
01:F0FB  16   8   STA $08           ; The optional path clamps Y and clears the limit.
01:F0FD  16   8   STZ $0C
01:F0FF  16   8   LDA $1C
01:F101  16   8   EOR #$FFFF
01:F104  16   8   INC A
01:F105  16   8   LSR A
01:F106  16   8   STA $1C           ; Store the negated, logically halved vertical velocity on that path.
01:F108  16   8   SEP #$20
01:F10A   8   8   INC $10           ; Increment the byte counter before testing retention.
01:F10C   8   8   JSL $00D813       ; Use the same expanded camera window as the parent.
01:F110   8   8   BCC $01:F11F      ; A retained fragment proceeds to movement.
01:F112   8   8   LDA $0A
01:F114   8   8   CMP #$08
01:F116   8   8   BNE $01:F11B      ; Type $2B skips the special type-eight decrement.
01:F118   8   8   DEC $0A0D
01:F11B   8   8   JML $00DB5C       ; Out-of-range fragments retire before integration.
```

### 01:F11F

Alternate presentation requests by counter and slot parity.

```asm
; Source    M   X   Instruction       Interpretation
01:F11F   8   8   JSL $00D919       ; Update velocity and position.
01:F123   8   8   JSL $08C673       ; Advance animation before the draw decision.
01:F127   8   8   LDA $10
01:F129   8   8   LSR A             ; Save the low counter bit in carry.
01:F12A   8   8   LDX $0B
01:F12C   8   8   BEQ $01:F132      ; Even slot numbers use the branch at $F132. LDX preserves carry.
01:F12E   8   8   BCS $01:F138      ; An odd slot skips an odd counter.
01:F130   8   8   BRA $01:F134      ; Odd slot and even counter request presentation.
```

### 01:F132

Handle even slots.

```asm
; Source    M   X   Instruction       Interpretation
01:F132   8   8   BCC $01:F138      ; An even slot skips an even counter.
01:F134   8   8   JML $00D859       ; Only differing parity reaches the presentation helper.
```

### 01:F138

Return without presentation.

```asm
; Source    M   X   Instruction       Interpretation
01:F138   8   8   RTL               ; The fragment remains active.
```

## Sources

- `docs/enemies/native/review/X2-HangedReploid.md`
- `docs/enemies/native/hanged-reploid-source.json`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `XSharp.Enemies.X2/Enemies/Functional/HangedReploid.cs`
- `XSharp.Enemies.X2/Enemies/Functional/HangedReploidMotion.cs`
- `XSharp.Enemies.X2/X2ActorDispatcher.cs`
- `XSharp.Enemies.X2/X2DebrisMotion.cs`
- `XSharp.Enemies.X2/X2EnemyDebris.cs`
- `XSharp.Tests/X2HangedReploidReviewTests.cs`

## Open questions

- Static analysis establishes placements and branch behavior. No runtime test established chain starvation, pool occupancy, scheduling across slots or the exact first update of a new fragment. The chain is referenced by slot offset alone here. No ownership check appears in the unlink helper.
- HangedReploid.AdvanceDefeat uses the reviewed row-zero selection thresholds and queues six intact subtypes. X2ActorDispatcher stops at the first full-pool or entity-limit check. The native loop consumes all remaining attempts on exhaustion. These can produce the same successful prefix, but the timing of allocations and random draws still depends on host scheduling. The native item search can also fail after a winning draw. Equivalence of the engine item factories under pressure was not established.
- The existing X2HangedReploidReviewTests exercise the headless sequence with supplied hits and terrain. They do not establish the intact drop transaction, the post-action offscreen override or native slot contention. The complete attack cycle, collision service internals and behavior of the separate support actor remain outside this trace.
