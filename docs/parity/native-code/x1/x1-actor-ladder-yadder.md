# X1 — Ladder Yadder timing, mirrored offsets and contact queues

X1 USA 1.0 SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. Regular actor $3B enters bank $87 through the word at $80:F969. Stage 07 has four subtype-zero rows. The active update samples the old attribute byte before dispatch and the new animation flags afterwards. Bit six of the new flags both suppresses combat and moves presentation from the pre-player queue to the post-player queue. The mirrored X calculation at $87:AB63 depends on carry cleared by the successful camera test and preserved by the animation services. The ordinary climb never writes phase two. The other phases are decoded for supplied states only. M and X are byte-sized at the normal dispatch. REP and SEP select word operands locally. Indexed absolute data uses the normal $86 bank and the low WRAM mirror.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Ladder Yadder direct page | +$01 | 1 | Even lifecycle byte offset. Zero initializes, two runs the active update and four releases after a lethal result. | `87:A9DF`, `82:827F`, `87:AA3F`, `82:839A` |
| Ladder Yadder direct page | +$02 | 1 | Even outer phase offset. Zero climbs normally. Two extends, four climbs on the other side and six retracts. The transition helper has no local caller supplying two. | `87:AA20`, `87:AA22`, `87:AB6E`, `82:839C` |
| Ladder Yadder direct page | +$03 | 1 | Even substate offset 0, 2 or 4 in climbs. In extension and retraction it is a one-time boolean initialization marker. | `87:AA56`, `87:AA63`, `87:AA86`, `87:AA93`, `87:AAAC`, `87:AB39`, `87:AB70` |
| Ladder Yadder direct page | +$05 | 2 | Integer X restored from the anchor or offset by the flag-indexed displacement. The fraction at +$04 remains intact. | `87:AA02`, `87:AA71`, `87:AAD6`, `87:AAEC`, `87:AAF0`, `87:AB65` |
| Ladder Yadder direct page | +$07 | 3 | Unsigned 16.8 Y position, little-endian. Speed subtraction propagates the borrow into the high byte. | `82:8260`, `82:8265`, `82:8271`, `82:8279` |
| Ladder Yadder direct page | +$0C | 2 | Low address of the linked placement state in bank $7E. A zero link bypasses rearming. | `82:838B`, `82:838D`, `82:8394` |
| Ladder Yadder direct page | +$0F | 1 | Animation flags. Bit seven ends the extension or retraction, bit six suppresses combat and changes the draw queue, and bits zero through three index the horizontal displacement. | `84:8F44`, `87:AA29`, `87:AA2B`, `87:AAB8`, `87:AAC1`, `87:AB45`, `87:AB4E` |
| Ladder Yadder direct page | +$11 | 1 | Current sprite attributes composed from the runtime low nibble and entry +$34 before phase changes. Hit feedback can clear bits one through three later. | `87:AA1A`, `87:AA1C`, `87:AA1E`, `87:AA44` |
| Ladder Yadder direct page | +$12 | 1 | Byte offset into the submission table. Two uses the pre-player group, four uses the post-player group. | `87:AA27`, `87:AA2F`, `82:80E1`, `82:80E7` |
| Ladder Yadder direct page | +$13 | 1 | Current script duration. Selecting a script and immediately advancing it consumes a tick in both extension directions. | `84:8F3E`, `84:8EEE`, `87:AAB4`, `87:AB41` |
| Ladder Yadder direct page | +$14 | 2 | Low word of the assembly script table and then the current three-byte row in bank $AF. | `84:8F20`, `84:8F34`, `84:8F38`, `84:8EF8` |
| Ladder Yadder direct page | +$16 | 1 | Assembly $78 from the one-based actor mapping, scaled by three to select a 24-bit script pointer. | `82:828A`, `82:828D`, `84:8F0E`, `84:8F18` |
| Ladder Yadder direct page | +$1C | 2 | Signed 8.8 upward speed. Initial +$0100. A timer turn reverses without moving. A terrain turn reverses and applies the new speed immediately. | `87:AA76`, `87:AB7B`, `87:AB82`, `87:AB9A`, `82:8263` |
| Ladder Yadder direct page | +$20 | 2 | Combat rectangle low address $D16F in the normal data bank $86. The four bytes are signed center offsets zero and unsigned half-extents seven and twelve. | `87:AA06`, `87:AA09` |
| Ladder Yadder direct page | +$26 | 1 | Contact damage of two when eligible. | `87:A9F8`, `87:AA46` |
| Ladder Yadder direct page | +$27 | 1 | Initial HP of three. | `87:A9F0` |
| Ladder Yadder direct page | +$28 | 1 | Weapon reaction row three. The common row directory entry at $86:EF3D is the relative value $00A0 from $86:EF37, yielding $86:EFD7. | `87:A9F4`, `87:AA31` |
| Ladder Yadder direct page | +$29 | 2 | Two signed byte offsets for the point probe. X is cleared. Y is -16 for nonnegative upward velocity or +16 for negative velocity. | `87:A9FE`, `87:AB84`, `87:AB88`, `87:AB8A` |
| Ladder Yadder direct page | +$33 | 1 | Turn timer decremented before probing. Reloaded to 32 after either form of reversal. A clear path allows 31 moves before the scheduled turn. | `87:A9FC`, `87:AA89`, `87:AA8F`, `87:AB16`, `87:AB1C`, `87:ABA0` |
| Ladder Yadder direct page | +$34 | 1 | Persistent attributes sampled before phase dispatch. Ordinary setup writes $30. Extension index two clears it. Opposite setup writes $40 and retraction index zero writes $70. Bit six controls next-update facing independently of the animation flag byte. | `87:AA1C`, `87:AA6B`, `87:AACA`, `87:AAF8`, `87:AB55` |
| Ladder Yadder direct page | +$35 | 2 | Unsigned home X word used by both side resets and displacement calculations. | `87:AA04`, `87:AA6F`, `87:AAD4`, `87:AAEA`, `87:AAEE`, `87:AB63` |
| Ladder Yadder direct page | +$37 | 1 | Hold ticks. Both side initializers immediately decrement the initial 32 to 31. A scheduled turn instead returns before the next hold decrement. | `87:AA67`, `87:AA80`, `87:AA97`, `87:AAFC`, `87:AB04`, `87:AB24` |
| Ladder Yadder direct page | +$38 | 1 | Return budget seeded to 60. Holds skip it, scheduled turns consume it, and the final decrement transitions before the turn or terrain check. | `87:AAF4`, `87:AB0D`, `87:AB13` |
| Normal data bank $86 | $D173 | 3 | Unsigned horizontal offsets 10, 15 and 14 pixels at byte stride one. Verified nonterminal script indices are zero through two. Word reads discard the neighboring high byte. No local index clamp is present. | `87:AACE`, `87:AAD1`, `87:AB59`, `87:AB5C` |
| Script bank $AF | $D7AC | 8 | Four relative little-endian words to programs at $D7B4, $D7C2, $D7D0 and $D7DE. For supplied phases two and six each nonterminal offset lasts 9, 10 and 10 advances respectively. Advance 30 changes phase without another X write. | `84:8F34`, `84:8F36`, `87:AAB4`, `87:AB41` |
| Low WRAM mirror | $09A0 | 64 | Up to 32 live 16-bit actor addresses indexed by counter $E9. Normal consumption precedes the player. | `82:8120`, `82:812C`, `82:8131`, `80:D630` |
| Low WRAM mirror | $09E0 | 64 | Up to 32 live 16-bit actor addresses indexed by counter $EA. Normal consumption follows the player. | `82:8135`, `82:8141`, `82:8146`, `80:D648` |
| Stage 07 source in bank $85 | $99B6, $99D2, $99E1, $99E8 | 7 | Each seven-byte placement is type three, ID $3B, subtype zero. Native indices 69, 73, 75 and 76 resolve to (1672,1488), (1688,2019), (1720,1731) and (1720,2255). The body dispatch uses only the ID. | `80:D556`, `80:D558`, `80:D55A` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F969` | `EE FA` | `80` | `80:FAEE` | `80:D55A` | Regular actor $3B at $F8F3 plus twice $3B in program bank $80. |
| `87:A9E4` | `EA A9` | `87` | `87:A9EA` | `87:A9E1` | Offset $00. Initialize. |
| `87:A9E6` | `0C AA` | `87` | `87:AA0C` | `87:A9E1` | Offset $02. Active update. |
| `87:A9E8` | `6A AB` | `87` | `87:AB6A` | `87:A9E1` | Offset $04. Deferred release. |
| `87:AA4E` | `56 AA` | `87` | `87:AA56` | `87:AA22` | Offset $00. Ordinary climb. |
| `87:AA50` | `A8 AA` | `87` | `87:AAA8` | `87:AA22` | Offset $02. Extension. |
| `87:AA52` | `DB AA` | `87` | `87:AADB` | `87:AA22` | Offset $04. Opposite climb. |
| `87:AA54` | `35 AB` | `87` | `87:AB35` | `87:AA22` | Offset $06. Retraction. |
| `87:AA5B` | `61 AA` | `87` | `87:AA61` | `87:AA58` | Offset $00. Anchor and start the ordinary hold. |
| `87:AA5D` | `80 AA` | `87` | `87:AA80` | `87:AA58` | Offset $02. Ordinary hold. |
| `87:AA5F` | `89 AA` | `87` | `87:AA89` | `87:AA58` | Offset $04. Turn or climb. |
| `87:AAE0` | `E6 AA` | `87` | `87:AAE6` | `87:AADD` | Offset $00. Initialize opposite side. |
| `87:AAE2` | `04 AB` | `87` | `87:AB04` | `87:AADD` | Offset $02. Opposite hold. |
| `87:AAE4` | `0D AB` | `87` | `87:AB0D` | `87:AADD` | Offset $04. Check return budget and turn. |
| `AF:A168` | `AC D7 AF` | encoded | `AF:D7AC` | `84:8F1C` | Assembly $78 uses the three-byte table at $AF:A000 plus $168. The bank is read separately at $84:8F24. |
| `82:80EC` | `20 81` | `82` | `82:8120` | `82:80E7` | Draw offset two selects the $E9 queue. |
| `82:80EE` | `35 81` | `82` | `82:8135` | `82:80E7` | Draw offset four selects the $EA queue. |
| `87:AA07` | `6F D1` | `86` | `86:D16F` | `87:AA06` | Immediate low word of the actor rectangle stored at +$20. The normal data bank supplies $86. |
| `80:FAEF` | `DF A9 87` | encoded | `87:A9DF` | `80:FAEE` | Controller veneer. |
| `87:A9EB` | `7D 82 82` | encoded | `82:827D` | `87:A9EA` | Initialize the regular actor. |
| `87:AA0D` | `6E 80 82` | encoded | `82:806E` | `87:AA0C` | Establish camera bounds and carry. |
| `87:AA13` | `87 83 82` | encoded | `82:8387` | `87:AA12` | Rearm the placement on distance failure. |
| `87:AA32` | `43 9B 84` | encoded | `84:9B43` | `87:AA31` | Shared weapon resolver. |
| `87:AA3A` | `AB A4 84` | encoded | `84:A4AB` | `87:AA39` | Common effect request on lethal hit. |
| `87:AA47` | `03 9B 84` | encoded | `84:9B03` | `87:AA46` | Player contact request. |
| `87:AA4B` | `B4 80 82` | encoded | `82:80B4` | `87:AA4A` | Normal presentation test. |
| `87:AA9A` | `73 AB` | `87` | `87:AB73` | `87:AA99` | Ordinary timed reversal. |
| `87:AA9D` | `80 AB` | `87` | `87:AB80` | `87:AA9C` | Ordinary ladder probe. |
| `87:AAA0` | `5D 82 82` | encoded | `82:825D` | `87:AA9F` | Signed vertical integration. |
| `87:AABF` | `6E AB` | `87` | `87:AB6E` | `87:AABE` | Phase four transition. |
| `87:AB14` | `6E AB` | `87` | `87:AB6E` | `87:AB13` | Phase six transition. |
| `87:AB27` | `73 AB` | `87` | `87:AB73` | `87:AB26` | Opposite timed reversal. |
| `87:AB2A` | `80 AB` | `87` | `87:AB80` | `87:AB29` | Opposite ladder probe. |
| `87:AB3E` | `07 8F 84` | encoded | `84:8F07` | `87:AB3D` | Retraction selector preserves P. |
| `87:AB42` | `EA 8E 84` | encoded | `84:8EEA` | `87:AB41` | Retraction advance preserves P. |
| `87:AB4C` | `6E AB` | `87` | `87:AB6E` | `87:AB4B` | Phase zero transition. |
| `87:AB6B` | `87 83 82` | encoded | `82:8387` | `87:AB6A` | Rearm after defeat. |
| `87:AB8B` | `A0 90 84` | encoded | `84:90A0` | `87:AB8A` | Sample foreground material. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:801B

Normal data-bank selection at startup.

```asm
; Source    M   X   Instruction       Interpretation
80:801B   8   8   LDA #$86          ; Select $86 for the absolute actor tables.
80:801D   8   8   PHA
80:801E   8   8   PLB               ; Install the bank. Animation calls temporarily switch and restore it.
```

### 80:D500

Regular pool scan supplies the actor direct page and byte widths.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20
80:D502  16   8   LDA #$0E68        ; First of fifteen $40-byte slots.
80:D505  16   8   TCD               ; D identifies the current actor.
80:D506  16   8   SEP #$30          ; Set both widths to eight before examining the active byte.
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F      ; Zero skips the controller.
80:D50C   8   8   JSR $D546         ; Dispatch the actor by its ID.
80:D50F   8   8   REP #$21          ; Widen A and clear carry after return, including the initializer that returns with word A.
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040        ; Advance by 64 bytes.
80:D515  16   8   CMP #$1228
80:D518  16   8   BCC $80:D505      ; Repeat below the exclusive upper address $1228.
80:D51A  16   8   SEP #$30          ; Restore byte widths.
80:D51C   8   8   RTS
```

### 80:D546

Regular type 3 selector.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20          ; Use word A for the previous position.
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Save integer X.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24           ; Save integer Y.
80:D550  16   8   SEP #$20          ; Restore byte A before indexing.
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear the previous submission bit.
80:D556   8   8   LDA $0A           ; Read actor ID $3B.
80:D558   8   8   ASL A             ; Double the ID to byte offset $76.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Program-bank word at $80:F969 selects the local veneer.
```

### 80:FAEE

Ladder Yadder veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:FAEE   8   8   JSL $87A9DF       ; Call the controller with D still on the actor.
80:FAF2   8   8   RTS               ; Return to the normal sweep. This opcode is width-independent.
```

### 87:A9DF

Lifecycle dispatch.

```asm
; Source    M   X   Instruction       Interpretation
87:A9DF   8   8   LDX $01           ; Load the main state byte.
87:A9E1   8   8   JMP ($A9E4,X)     ; Three program-bank words at offsets zero, two and four handle setup, active work and release.
```

### 87:A9EA

Initialize health, damage, timer, anchor and combat geometry.

```asm
; Source    M   X   Instruction       Interpretation
87:A9EA   8   8   JSL $82827D       ; Common actor setup sets main state two and clears velocities.
87:A9EE   8   8   LDA #$03
87:A9F0   8   8   STA $27           ; Set three HP.
87:A9F2   8   8   LDA #$03
87:A9F4   8   8   STA $28           ; Select weapon row three.
87:A9F6   8   8   LDA #$02
87:A9F8   8   8   STA $26           ; Set two points of contact damage.
87:A9FA   8   8   LDA #$20
87:A9FC   8   8   STA $33           ; Seed the turn counter with 32.
87:A9FE   8   8   STZ $29           ; Clear the horizontal terrain sample offset.
87:AA00   8   8   REP #$20          ; Widen A for coordinate and pointer words.
87:AA02  16   8   LDA $05
87:AA04  16   8   STA $35           ; Save integer X as the anchor. The fractional byte is separate.
87:AA06  16   8   LDA #$D16F
87:AA09  16   8   STA $20           ; Install the low address of the combat descriptor in bank $86.
87:AA0B  16   8   RTL               ; Return with M at 16. No script selection, presentation or write to +$34 in this initializer.
```

### 82:827D

Common setup as reached by actor $3B.

```asm
; Source    M   X   Instruction       Interpretation
82:827D   8   8   LDA #$02
82:827F   8   8   STA $01           ; Set main state two.
82:8281   8   8   LDA #$03
82:8283   8   8   STA $28           ; Initialize the damage row.
82:8285   8   8   LDA $0A
82:8287   8   8   DEC A             ; Convert the one-based ID to a zero-based index.
82:8288   8   8   ASL A             ; Double it for a two-byte record. ID $3B uses offset $74.
82:8289   8   8   TAX
82:828A   8   8   LDA $A5E4,X       ; Read $78 at $86:A658.
82:828D   8   8   STA $16           ; Store the assembly number.
82:828F   8   8   LDA $A5E5,X       ; Read mapping index $6C from the next byte.
82:8292   8   8   TAX
82:8293   8   8   LDA $7F8200,X
82:8297   8   8   STA $18           ; Save the runtime mapping byte.
82:8299   8   8   LDA $7F8300,X
82:829D   8   8   STA $11           ; Save the initial attributes from $7F:836C.
82:829F   8   8   STZ $30           ; Clear weapon suppression.
82:82A1   8   8   REP #$20
82:82A3  16   8   STZ $1A           ; Clear horizontal speed.
82:82A5  16   8   STZ $1C           ; Clear vertical speed.
82:82A7  16   8   STZ $1E           ; Clear the auxiliary movement word.
82:82A9  16   8   SEP #$20          ; Restore byte A.
82:82AB   8   8   RTL
```

### 87:AA0C

Lifetime check also establishes the carry used by retraction.

```asm
; Source    M   X   Instruction       Interpretation
87:AA0C   8   8   JSL $82806E       ; Compare both biased coordinates with the camera limits.
87:AA10   8   8   BCC $87:AA16      ; Only clear carry enters the phase dispatcher. BCC preserves the carry bit.
87:AA12   8   8   JML $828387       ; Outside the window, rearm the placement and release the actor before any movement.
```

### 82:806E

The accepted edge returns with C clear.

```asm
; Source    M   X   Instruction       Interpretation
82:806E   8   8   REP #$20          ; Use word A for pixel arithmetic.
82:8070  16   8   SEC
82:8071  16   8   LDA $05
82:8073  16   8   SBC $1E4D         ; Subtract camera left.
82:8076  16   8   CLC
82:8077  16   8   ADC #$0040        ; Bias the wrapped result by 64.
82:807A  16   8   CMP #$0180
82:807D  16   8   BCS $82:808C      ; Reject relative X outside -64 through +319.
82:807F  16   8   SEC
82:8080  16   8   LDA $08
82:8082  16   8   SBC $1E50         ; Subtract camera top.
82:8085  16   8   CLC
82:8086  16   8   ADC #$0040        ; Apply the same bias.
82:8089  16   8   CMP #$0160        ; Relative Y in -64 through +287 returns C clear.
82:808C  16   8   SEP #$20          ; SEP changes M without disturbing carry.
82:808E   8   8   RTL
```

### 87:AA16

Sample facing before phase logic and select combat and queue after it.

```asm
; Source    M   X   Instruction       Interpretation
87:AA16   8   8   LDA $7F836C       ; Read the live attribute mapping.
87:AA1A   8   8   AND #$0F          ; Keep its low nibble.
87:AA1C   8   8   ORA $34           ; Merge the previous persistent attributes.
87:AA1E   8   8   STA $11           ; Commit the current sprite flags before any phase changes.
87:AA20   8   8   LDX $02           ; Load the phase as an even offset.
87:AA22   8   8   JSR ($AA4E,X)     ; Dispatch without altering the carry from the camera gate.
87:AA25   8   8   LDA #$04
87:AA27   8   8   STA $12           ; Default to queue selector four.
87:AA29   8   8   BIT $0F           ; BIT copies flag bit six to V after the phase has updated the script.
87:AA2B   8   8   BVS $87:AA4A      ; Set V skips both combat calls and keeps queue four.
87:AA2D   8   8   LDA #$02
87:AA2F   8   8   STA $12           ; Otherwise choose queue two.
87:AA31   8   8   JSL $849B43       ; Request a weapon check.
87:AA35   8   8   BEQ $87:AA46      ; A zero result goes to contact handling.
87:AA37   8   8   BPL $87:AA42      ; A positive result clears highlight bits before contact.
87:AA39   8   8   JSL $84A4AB       ; A negative result requests the common effect at the current actor position.
87:AA3D   8   8   LDA #$04
87:AA3F   8   8   STA $01           ; Defer release by selecting state four.
87:AA41   8   8   RTL               ; The lethal path skips both body contact and presentation on this update.
```

### 87:AA42

Resolve ordinary contact and submit the current state.

```asm
; Source    M   X   Instruction       Interpretation
87:AA42   8   8   LDA #$0E
87:AA44   8   8   TRB $11           ; Clear bits one through three on the positive weapon result.
87:AA46   8   8   JSL $849B03       ; Request body contact when the post-phase flag gate allows it.
87:AA4A   8   8   JML $8280B4       ; Tail-submit the current actor using the post-phase queue.
```

### 87:AA56

Ordinary side substate dispatch.

```asm
; Source    M   X   Instruction       Interpretation
87:AA56   8   8   LDX $03           ; Read the even substate byte.
87:AA58   8   8   JMP ($AA5B,X)     ; Select initial setup, hold or motion by program-bank word.
```

### 87:AA61

Ordinary setup falls straight into the first hold tick.

```asm
; Source    M   X   Instruction       Interpretation
87:AA61   8   8   LDA #$02
87:AA63   8   8   STA $03           ; Choose hold substate two.
87:AA65   8   8   LDA #$20
87:AA67   8   8   STA $37           ; Seed a 32-update hold.
87:AA69   8   8   LDA #$30
87:AA6B   8   8   STA $34           ; Set persistent attributes $30 for subsequent sampling.
87:AA6D   8   8   REP #$20          ; Use word A for the anchor and initial speed.
87:AA6F  16   8   LDA $35
87:AA71  16   8   STA $05           ; Restore only integer X.
87:AA73  16   8   LDA #$0100
87:AA76  16   8   STA $1C           ; Store upward speed +$0100 in 8.8 units.
87:AA78  16   8   SEP #$20          ; Return to byte operations.
87:AA7A   8   8   LDA #$00
87:AA7C   8   8   JSL $848F07       ; Select script zero.
87:AA80   8   8   DEC $37           ; Decrement the hold on this same update, leaving 31 initially.
87:AA82   8   8   BNE $87:AA88      ; Nonzero holds return without probes or animation advancement.
87:AA84   8   8   LDA #$04
87:AA86   8   8   STA $03           ; On zero select motion for the next update.
87:AA88   8   8   RTS
```

### 87:AA89

Time-based turn consumes the update without moving.

```asm
; Source    M   X   Instruction       Interpretation
87:AA89   8   8   DEC $33           ; Decrement the turn clock before testing the ladder.
87:AA8B   8   8   BNE $87:AA9C      ; Nonzero reaches the probe and movement path.
87:AA8D   8   8   LDA #$20
87:AA8F   8   8   STA $33           ; Reload 32 for the next turn.
87:AA91   8   8   LDA #$02
87:AA93   8   8   STA $03           ; Select hold substate two. This writes +$03 and leaves the outer phase +$02 unchanged.
87:AA95   8   8   LDA #$20
87:AA97   8   8   STA $37           ; Seed the next 32 holds.
87:AA99   8   8   JMP $AB73         ; Tail-call the negation helper and return directly to the dispatcher.
```

### 87:AA9C

Normal movement order.

```asm
; Source    M   X   Instruction       Interpretation
87:AA9C   8   8   JSR $AB80         ; Test the ladder and possibly reverse first.
87:AA9F   8   8   JSL $82825D       ; Apply the resulting vertical speed immediately.
87:AAA3   8   8   JSL $848EEA       ; Advance animation last. A full clear run yields 31 moves before the timer-only turn.
87:AAA7   8   8   RTS
```

### 87:AAA8

Extension entry for a supplied phase two.

```asm
; Source    M   X   Instruction       Interpretation
87:AAA8   8   8   LDX $03           ; Here the substate is a boolean initialization marker.
87:AAAA   8   8   BNE $87:AAB4      ; A nonzero marker skips selection.
87:AAAC   8   8   INC $03           ; Mark the first update.
87:AAAE   8   8   LDA #$01
87:AAB0   8   8   JSL $848F07       ; Select script one.
87:AAB4   8   8   JSL $848EEA       ; Advance even on the first update.
87:AAB8   8   8   LDA $0F
87:AABA   8   8   BPL $87:AAC1      ; A clear high flag bit selects an X offset.
87:AABC   8   8   LDA #$04
87:AABE   8   8   JMP $AB6E         ; Otherwise enter phase four without assigning a fresh X on this update.
```

### 87:AAC1

Apply a positive anchor offset.

```asm
; Source    M   X   Instruction       Interpretation
87:AAC1   8   8   AND #$0F          ; Use the flag low nibble, observed as 0, 1 or 2 before termination.
87:AAC3   8   8   TAX
87:AAC4   8   8   CMP #$02
87:AAC6   8   8   BNE $87:AACC      ; Only index two clears the persistent attributes.
87:AAC8   8   8   LDA #$00
87:AACA   8   8   STA $34           ; Clear +$34 after +$11 has already been sampled.
87:AACC   8   8   REP #$21          ; Widen A and explicitly clear carry after CMP.
87:AACE  16   8   LDA $D173,X       ; Read a word at the byte index into $86:D173.
87:AAD1  16   8   AND #$00FF        ; Retain just the low unsigned byte.
87:AAD4  16   8   ADC $35           ; Add the saved anchor.
87:AAD6  16   8   STA $05           ; Write integer X without disturbing the fraction.
87:AAD8  16   8   SEP #$20          ; Restore byte A.
87:AADA   8   8   RTS
```

### 87:AADB

Opposite-side substate dispatch.

```asm
; Source    M   X   Instruction       Interpretation
87:AADB   8   8   LDX $03           ; Load the even substate.
87:AADD   8   8   JMP ($AAE0,X)     ; Select setup, hold or active return motion.
```

### 87:AAE6

The opposite side has a separate active-time budget.

```asm
; Source    M   X   Instruction       Interpretation
87:AAE6   8   8   LDA #$02
87:AAE8   8   8   STA $03           ; Select the hold.
87:AAEA   8   8   LDA $35
87:AAEC   8   8   STA $05           ; Restore the low integer X byte.
87:AAEE   8   8   LDA $36
87:AAF0   8   8   STA $06           ; Restore the high byte separately.
87:AAF2   8   8   LDA #$3C
87:AAF4   8   8   STA $38           ; Seed 60 active dispatches.
87:AAF6   8   8   LDA #$40
87:AAF8   8   8   STA $34           ; Set facing bit six for the next attribute sample.
87:AAFA   8   8   LDA #$20
87:AAFC   8   8   STA $37           ; Seed 32 holds without resetting the existing turn counter or vertical speed.
87:AAFE   8   8   LDA #$02
87:AB00   8   8   JSL $848F07       ; Select script two.
87:AB04   8   8   DEC $37           ; Count the first hold immediately.
87:AB06   8   8   BNE $87:AB0C      ; Skip motion until zero.
87:AB08   8   8   LDA #$04
87:AB0A   8   8   STA $03           ; Select active motion for the following update.
87:AB0C   8   8   RTS
```

### 87:AB0D

Consume the return budget before considering a timed turn.

```asm
; Source    M   X   Instruction       Interpretation
87:AB0D   8   8   DEC $38           ; Holds never enter this decrement.
87:AB0F   8   8   BNE $87:AB16      ; A nonzero result continues to the turn timer.
87:AB11   8   8   LDA #$06
87:AB13   8   8   JMP $AB6E         ; On the sixtieth active dispatch enter phase six without moving or decrementing the turn clock.
```

### 87:AB16

Opposite-side scheduled turn.

```asm
; Source    M   X   Instruction       Interpretation
87:AB16   8   8   DEC $33           ; Consume the ordinary turn clock after the return budget.
87:AB18   8   8   BNE $87:AB29      ; A nonzero count proceeds to terrain.
87:AB1A   8   8   LDA #$20
87:AB1C   8   8   STA $33           ; Reload the turn clock.
87:AB1E   8   8   LDA #$02
87:AB20   8   8   STA $03           ; Select the hold.
87:AB22   8   8   LDA #$20
87:AB24   8   8   STA $37           ; Seed 32 holds.
87:AB26   8   8   JMP $AB73         ; Reverse and return without translating.
```

### 87:AB29

Opposite-side motion shares the terrain probe.

```asm
; Source    M   X   Instruction       Interpretation
87:AB29   8   8   JSR $AB80         ; Reverse before moving if necessary.
87:AB2C   8   8   JSL $82825D       ; Apply current vertical speed.
87:AB30   8   8   JSL $848EEA       ; Advance script two only on a movement update.
87:AB34   8   8   RTS
```

### 87:AB35

Retraction entry and terminal handling.

```asm
; Source    M   X   Instruction       Interpretation
87:AB35   8   8   LDX $03
87:AB37   8   8   BNE $87:AB41      ; An initialized retraction skips script selection.
87:AB39   8   8   INC $03           ; Set the one-time marker.
87:AB3B   8   8   LDA #$03
87:AB3D   8   8   JSL $848F07       ; Script selection preserves the incoming clear carry through PHP and PLP.
87:AB41   8   8   JSL $848EEA       ; Animation advance preserves it too.
87:AB45   8   8   LDA $0F
87:AB47   8   8   BPL $87:AB4E      ; Continue with the low nibble if bit seven is clear.
87:AB49   8   8   LDA #$00
87:AB4B   8   8   JMP $AB6E         ; The terminal marker returns to phase zero and preserves the prior integer X until phase setup.
```

### 87:AB4E

Mirrored offset deliberately inherits clear carry.

```asm
; Source    M   X   Instruction       Interpretation
87:AB4E   8   8   AND #$0F          ; Index by the low flag nibble.
87:AB50   8   8   TAX
87:AB51   8   8   BNE $87:AB57      ; TAX sets Z without changing C. A nonzero index keeps the old persistent bits.
87:AB53   8   8   LDA #$70
87:AB55   8   8   STA $34           ; Index zero sets persistent attributes $70.
87:AB57   8   8   REP #$20          ; REP widens A without clearing carry here.
87:AB59  16   8   LDA $D173,X       ; Read the same byte-stride table as extension.
87:AB5C  16   8   AND #$00FF        ; Discard the neighboring byte.
87:AB5F  16   8   EOR #$FFFF        ; Complement the zero-extended displacement.
87:AB62  16   8   INC A             ; INC completes the 16-bit negation and leaves C untouched.
87:AB63  16   8   ADC $35           ; With C still zero from $87:AA10 the sum is anchor minus offset, with no extra pixel.
87:AB65  16   8   STA $05           ; Preserve fractional X.
87:AB67  16   8   SEP #$20          ; Return to byte A.
87:AB69   8   8   RTS
```

### 87:AB6A

Deferred defeat state.

```asm
; Source    M   X   Instruction       Interpretation
87:AB6A   8   8   JML $828387       ; Reuse the same rearm and release service as the camera exit.
```

### 87:AB6E

Only explicit outer phase write in this actor body.

```asm
; Source    M   X   Instruction       Interpretation
87:AB6E   8   8   STA $02           ; Reviewed local callers supply four, six or zero. None supplies two.
87:AB70   8   8   STZ $03           ; Clear the nested substate for next dispatch.
87:AB72   8   8   RTS
```

### 87:AB73

Scheduled speed reversal.

```asm
; Source    M   X   Instruction       Interpretation
87:AB73   8   8   REP #$20          ; Use word operations.
87:AB75  16   8   LDA $1C
87:AB77  16   8   EOR #$FFFF        ; Complement the vertical speed and increment to negate it.
87:AB7A  16   8   INC A
87:AB7B  16   8   STA $1C           ; Save the reversed speed without movement.
87:AB7D  16   8   SEP #$20          ; Restore byte A.
87:AB7F   8   8   RTS
```

### 87:AB80

Probe sixteen pixels ahead of vertical motion.

```asm
; Source    M   X   Instruction       Interpretation
87:AB80   8   8   LDA #$10          ; Start with a positive 16-pixel Y offset.
87:AB82   8   8   LDX $1D           ; Test the high speed byte for sign.
87:AB84   8   8   BMI $87:AB88      ; Negative upward speed selects the positive Y offset.
87:AB86   8   8   LDA #$F0          ; Otherwise choose signed -16.
87:AB88   8   8   STA $2A           ; Save the signed point offset.
87:AB8A   8   8   JSL $8490A0       ; Fetch raw foreground collision.
87:AB8E   8   8   CMP #$12          ; Compare the material byte explicitly to $12.
87:AB90   8   8   BEQ $87:ABA2      ; Only equality preserves direction and remaining clock.
87:AB92   8   8   REP #$20          ; Widen A for the speed word.
87:AB94  16   8   LDA $1C
87:AB96  16   8   EOR #$FFFF
87:AB99  16   8   INC A
87:AB9A  16   8   STA $1C           ; Reverse before returning to the movement caller.
87:AB9C  16   8   SEP #$20          ; Restore byte A.
87:AB9E   8   8   LDA #$20
87:ABA0   8   8   STA $33           ; Reload 32 without creating a hold. The same update still moves.
87:ABA2   8   8   RTS
```

### 82:825D

Vertical integration preserves the fractional position.

```asm
; Source    M   X   Instruction       Interpretation
82:825D   8   8   PHP               ; Save entry P.
82:825E   8   8   REP #$20
82:8260  16   8   LDA $07           ; Load the low 16 bits of the 24-bit position.
82:8262  16   8   SEC
82:8263  16   8   SBC $1C           ; Subtract the signed 8.8 speed.
82:8265  16   8   STA $07           ; Store the fraction and low integer byte.
82:8267  16   8   SEP #$20
82:8269   8   8   BIT $1D           ; Test the original speed sign without disturbing subtraction carry.
82:826B   8   8   BMI $82:8275      ; Negative velocity requires high-byte sign extension.
82:826D   8   8   LDA $09
82:826F   8   8   SBC #$00          ; Propagate the low-word borrow against zero.
82:8271   8   8   STA $09           ; Commit the high Y byte.
82:8273   8   8   PLP               ; Restore caller flags.
```

### 82:8274

Positive-speed return after PLP.

```asm
; Source    M   X   Instruction       Interpretation
82:8274   8   8   RTL               ; Restore the byte-mode caller.
```

### 82:8275

Negative-speed high-byte subtraction.

```asm
; Source    M   X   Instruction       Interpretation
82:8275   8   8   LDA $09
82:8277   8   8   SBC #$FF          ; Use $FF as the sign extension and retain the low-word borrow.
82:8279   8   8   STA $09           ; Commit high Y.
82:827B   8   8   PLP               ; Restore the entry status.
```

### 82:827C

Negative-speed return after PLP.

```asm
; Source    M   X   Instruction       Interpretation
82:827C   8   8   RTL               ; Return to the moving substate.
```

### 84:8EEA

Animation advance preserves the caller carry on all exits.

```asm
; Source    M   X   Instruction       Interpretation
84:8EEA   8   8   PHP               ; Save the full caller P before timer arithmetic.
84:8EEB   8   8   PHB               ; Preserve the data bank.
84:8EEC   8   8   SEP #$30
84:8EEE   8   8   DEC $13           ; Decrement duration.
84:8EF0   8   8   BNE $84:8F4F      ; If time remains jump directly to the common bank and flag restoration.
84:8EF2   8   8   LDA #$AF
84:8EF4   8   8   PHA
84:8EF5   8   8   PLB               ; Set DB to $AF.
84:8EF6   8   8   REP #$21          ; Widen A and clear the internal carry.
84:8EF8  16   8   LDA $14
84:8EFA  16   8   ADC #$0003        ; Advance by three bytes.
84:8EFD  16   8   LDY $0F
84:8EFF  16   8   BPL $84:8F38      ; A nonterminal row goes straight to the next entry.
84:8F01  16   8   STA $14           ; Store the loop operand address.
84:8F03  16   8   ADC ($14)         ; Apply the relative loop delta.
84:8F05  16   8   BRA $84:8F38      ; Join the common row reader.
```

### 84:8F07

Selector resolution saves the same caller state.

```asm
; Source    M   X   Instruction       Interpretation
84:8F07   8   8   PHP               ; Save P, including the clear carry on the phase-six path.
84:8F08   8   8   PHB               ; Save DB.
84:8F09   8   8   REP #$30          ; Use word A and indexes.
84:8F0B  16  16   STA $000E         ; Preserve the requested selector.
84:8F0E  16  16   LDA $16
84:8F10  16  16   AND #$00FF
84:8F13  16  16   STA $000C         ; Store the zero-extended assembly ID.
84:8F16  16  16   ASL A
84:8F17  16  16   CLC
84:8F18  16  16   ADC $000C         ; Form three times the assembly ID.
84:8F1B  16  16   TAX
84:8F1C  16  16   LDA $AFA000,X     ; Read the low address for assembly $78 at $AF:A168.
84:8F20  16  16   STA $14           ; Install its word in the actor.
84:8F22  16  16   SEP #$20
84:8F24   8  16   LDA $AFA002,X     ; Read the following bank byte.
84:8F28   8  16   PHA
84:8F29   8  16   PLB               ; Select DB $AF for this assembly.
84:8F2A   8  16   REP #$20
84:8F2C  16  16   LDA $000E
84:8F2F  16  16   AND #$00FF
84:8F32  16  16   ASL A             ; Double the selector to a word offset.
84:8F33  16  16   TAY
84:8F34  16  16   LDA ($14),Y       ; Fetch the relative program displacement from $AF:D7AC.
84:8F36  16  16   ADC $14           ; Add the table base. The preceding eight-bit selector mask and shift leave carry clear.
```

### 84:8F38

Install the current row and restore the saved carry.

```asm
; Source    M   X   Instruction       Interpretation
84:8F38  16  16   STA $14           ; Write the current row pointer. Index width is 16 after selection and 8 after advance.
84:8F3A  16  16   SEP #$30          ; Normalize both widths.
84:8F3C   8   8   LDA ($14)
84:8F3E   8   8   STA $13           ; Load the remaining duration.
84:8F40   8   8   LDY #$01
84:8F42   8   8   LDA ($14),Y
84:8F44   8   8   STA $0F           ; Install the flag byte tested by contact and offset logic.
84:8F46   8   8   INY
84:8F47   8   8   LDA ($14),Y
84:8F49   8   8   STA $17           ; Update the current frame code.
84:8F4B   8   8   LDA #$80
84:8F4D   8   8   TSB $17           ; Set the changed-frame bit in a separate field.
84:8F4F   8   8   PLB               ; Restore the normal data bank.
84:8F50   8   8   PLP               ; Restore the caller carry and both widths.
```

### 84:8F51

Animation return after PLP.

```asm
; Source    M   X   Instruction       Interpretation
84:8F51   8   8   RTL               ; Both Ladder Yadder animation calls use byte mode.
```

### 82:80D9

Presentation after the separate draw-window test succeeds.

```asm
; Source    M   X   Instruction       Interpretation
82:80D9  16   8   SEP #$20          ; Normalize A after the word comparison.
82:80DB   8   8   LDA #$81
82:80DD   8   8   STA $0E           ; Mark $81 before checking queue capacity.
82:80DF   8   8   SEP #$30          ; Use byte indexes.
82:80E1   8   8   LDX $12           ; Read the selector chosen after phase dispatch.
82:80E3   8   8   BPL $82:80E7      ; Both selectors two and four use the direct table path.
82:80E5   8   8   LDX #$0A
82:80E7   8   8   JMP ($80EA,X)     ; Index bank $82 by the already scaled byte displacement.
```

### 82:8120

Interactive submission.

```asm
; Source    M   X   Instruction       Interpretation
82:8120   8   8   LDA $00E9         ; Read the queue count.
82:8123   8   8   CMP #$20
82:8125   8   8   BCS $82:8134      ; Reject a 33rd pointer without clearing the prior $81 mark.
82:8127   8   8   ASL A             ; Convert count to a word offset.
82:8128   8   8   TAX
82:8129   8   8   REP #$20
82:812B  16   8   TDC               ; Capture the current direct page.
82:812C  16   8   STA $09A0,X       ; Append the slot address to the pre-player queue.
82:812F  16   8   SEP #$20
82:8131   8   8   INC $00E9         ; Increment its count.
82:8134   8   8   RTL
```

### 82:8135

Noninteractive submission.

```asm
; Source    M   X   Instruction       Interpretation
82:8135   8   8   LDA $00EA         ; Read the independent queue count.
82:8138   8   8   CMP #$20
82:813A   8   8   BCS $82:8149      ; Skip insertion when already at 32.
82:813C   8   8   ASL A             ; Form a word offset.
82:813D   8   8   TAX
82:813E   8   8   REP #$20
82:8140  16   8   TDC               ; Capture D.
82:8141  16   8   STA $09E0,X       ; Append the pointer to the post-player queue.
82:8144  16   8   SEP #$20
82:8146   8   8   INC $00EA         ; Increment its count.
82:8149   8   8   RTL
```

### 80:D598

Normal consumer order on the display path with byte A and word indexes.

```asm
; Source    M   X   Instruction       Interpretation
80:D598   8  16   JSR $D5F5         ; Consume the queue group ending with $E9.
80:D59B   8  16   JSR $D681         ; Visit the fixed records.
80:D59E   8  16   JSR $D6B2         ; Visit the player.
80:D5A1   8  16   JSR $D63B         ; Start the following group with $EA.
```

### 80:D623

Last queue loop before fixed and player records.

```asm
; Source    M   X   Instruction       Interpretation
80:D623   8  16   STZ $0E           ; Reset the local pointer index.
80:D625   8  16   LDA #$00
80:D627   8  16   XBA
80:D628   8  16   LDA $0E
80:D62A   8  16   CMP $E9
80:D62C   8  16   BCS $80:D63A      ; Return once the $E9 count has been exhausted.
80:D62E   8  16   ASL A
80:D62F   8  16   TAY
80:D630   8  16   LDX $09A0,Y       ; Read a slot address from $09A0.
80:D633   8  16   JSR $D6BD         ; Process this live actor pointer.
80:D636   8  16   INC $0E           ; Advance one record.
80:D638   8  16   BRA $80:D625      ; Continue the loop.
```

### 80:D63B

First queue loop after the player.

```asm
; Source    M   X   Instruction       Interpretation
80:D63B   8  16   STZ $0E           ; Reset the local pointer index.
80:D63D   8  16   LDA #$00
80:D63F   8  16   XBA
80:D640   8  16   LDA $0E
80:D642   8  16   CMP $EA
80:D644   8  16   BCS $80:D652      ; Move on when the $EA count is exhausted.
80:D646   8  16   ASL A
80:D647   8  16   TAY
80:D648   8  16   LDX $09E0,Y       ; Read a slot address from $09E0.
80:D64B   8  16   JSR $D6BD         ; Process this live pointer.
80:D64E   8  16   INC $0E           ; Advance one record.
80:D650   8  16   BRA $80:D63D      ; Continue the loop.
```

### 82:8387

Rearm the placement and free the actor slot.

```asm
; Source    M   X   Instruction       Interpretation
82:8387   8   8   SEP #$20
82:8389   8   8   REP #$10          ; Use 16-bit indexes.
82:838B   8  16   LDX $0C           ; Read the event link.
82:838D   8  16   BEQ $82:8398      ; Skip rearming if unlinked.
82:838F   8  16   PHB
82:8390   8  16   LDA #$7E
82:8392   8  16   PHA
82:8393   8  16   PLB               ; Install bank $7E.
82:8394   8  16   STZ $0000,X       ; Clear the linked placement state byte.
82:8397   8  16   PLB               ; Restore DB.
82:8398   8  16   REP #$20          ; Use word clears.
82:839A  16  16   STZ $00           ; Reset active and lifecycle bytes.
82:839C  16  16   STZ $02           ; Clear both phase fields.
82:839E  16  16   STZ $0E           ; Clear presentation and animation flags. These stores leave +$34 intact.
82:83A0  16  16   SEP #$20          ; Restore byte A.
82:83A2   8  16   RTL
```

## Sources

- `docs/enemies/native/review/X1-LadderYadder.md`
- `docs/enemies/native/ladder-yadder-controller.md`
- `docs/enemies/native/ladder-yadder-controller-source.json`
- `XSharpShared/Engine/Enemies/X1/X1LadderYadderControl.cs`
- `XSharp.Enemies.X1/Enemies/Functional/LadderYadder.cs`
- `XSharp.Tests/X1LadderYadderControlTests.cs`
- `XSharp.Tests/X1LadderYadderReviewTests.cs`
- `XSharp.LevelSandbox/Assets/Levels/X1/07.xlevel`
- `docs/parity/native-code/x1/x1-proximity.md`

## Open questions

- No normal path from the initial climb to phase two was found. The integration test injects extension states. Existing stage placements and the presence of state pointers alone cannot establish live activation. No player-side trigger, direct projectile or RNG draw appears in the reviewed body.
- The C# control selects script zero on Initialize and explicitly clears Attributes. The native initializer returns before selecting the first script or writing +$34. The first active dispatch samples +$34 before writing $30. The common release shown here does not clear +$34. Previous contents and any visible effect on reuse need a trace.
- LadderYadder.Sync applies the pre-dispatch facing and post-dispatch contact decision. It has no explicit counterpart of the two native presentation queues. CPU submission order alone cannot determine visible overlap with the player, background priority or output saturation. The native fixed windows also differ from configurable camera dimensions and optional offscreen removal in the adapter.
- Static review only. The shared hit resolver, rendering and actual placement activation were not exercised. No conclusion for other revisions.
