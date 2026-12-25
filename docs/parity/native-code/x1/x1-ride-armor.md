# X1 — Ride Armor boarding, rider synchronization and ejection

In the local X1 image, vehicle state $00 initializes the vacant box before testing the rider on later grounded updates. Overlap uses integer centers, signed offsets and inclusive limits on both axes. Other gates still apply. Admission selects vehicle state $14 and player state $2C immediately. While occupied, the vehicle copies only integer coordinates and a facing byte into the player. A sampled Up plus a new jump press in the standing or falling paths requests state $16, which ejects on its next dispatch. A separate destruction path calls the same release helper directly. The launch chooses $0178 only for an exact speed-word match and $0375 otherwise. XSharp should preserve that distinction, player fractions and the order of state changes. M and X are eight bits at vehicle dispatch after the caller sets both widths. The collision call temporarily widens the index registers, and local REP/SEP pairs select word operations.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Ride Armor direct page $0E18 | +$01 | 1 | Primary byte offset. $02 selects the active handler. | `83:8016`, `83:8018` |
| Ride Armor direct page $0E18 | +$02 | 1 | Action offset in the thirteen-word table. $00 vacant, $02 standing, $14 boarding, $16 release and $18 falling. | `83:80E1`, `83:8172`, `83:84FA`, `83:86F1`, `83:8569` |
| Ride Armor direct page $0E18 | +$03 | 1 | Action entry marker. Zero means run setup on the next visit. | `83:8129`, `83:8174`, `83:850A`, `83:86F3` |
| Ride Armor direct page $0E18 | +$0A | 1 | Flags tested here include $40 occupied, $80 damage countdown active, $02 motion override and $01 pending release with $40. Bit $04 is set by destruction. | `83:80CA`, `83:814A`, `83:8521`, `83:8535`, `83:866E`, `83:86DC`, `83:8824`, `83:8876` |
| Ride Armor direct page $0E18 | +$20 | 2 | Low word of the current collision descriptor. Empty uses $BB4C and successful admission changes it to $BB42. Indexed reads use DBR. | `83:8134`, `83:817B`, `84:9C0F`, `84:9C47` |
| Ride Armor direct page $0E18 | +$2B | 1 | Contact mask. Bit $04 indicates ground contact for both boarding and selection of the release pose. | `83:813F`, `83:854A`, `83:855B` |
| Ride Armor direct page $0E18 | +$34 | 2 | Horizontal speed magnitude in 8.8 units. Standing initializes $0178. Release distinguishes only equality with $0178. | `83:8190`, `83:8194`, `83:86A2` |
| Ride Armor direct page $0E18 | +$36 | 2 | Copy of player held input $0BDE. High byte bit $08 is the Up test. | `83:8002`, `83:8005`, `83:86DF` |
| Ride Armor direct page $0E18 | +$3A | 2 | Copy of player edge input $0BE2. High byte bit $80 is the jump request. | `83:8007`, `83:800A`, `83:86E5` |
| Ride Armor direct page $0E18 | +$3E | 1 | Destruction table offset. Countdown expiry selects $02 and the first destruction pass advances to $04. | `83:883A`, `83:884C`, `83:8859` |
| Player slot $0BA8 | +$02 | 1 | Action changed to $2C on entering the armor and $06 on exit. The adjacent entry marker is cleared in both cases. | `83:8607`, `83:860A`, `83:8675`, `83:8678` |
| Player slot $0BA8 | +$05 | 2 | Integer X in pixels. Mounted synchronization leaves the preceding fraction untouched. | `84:9C21`, `83:874B` |
| Player slot $0BA8 | +$08 | 2 | Integer Y in pixels. Mounted synchronization leaves the preceding fraction untouched. | `84:9C27`, `83:8750` |
| Player slot $0BA8 | +$1A | 2 | Current horizontal velocity cleared at release, distinct from the launch magnitude. | `83:86AF` |
| Player slot $0BA8 | +$1C | 2 | Vertical velocity set to $0553 on release before the player update. | `83:86B5` |
| Player slot $0BA8 | +$1E | 1 | Vertical acceleration (gravity) restored to $40. The movement helper at $82:8178 masks to one byte before subtracting this amount from VY. | `83:86D9` |
| Player slot $0BA8 | +$1F | 1 | Horizontal acceleration cleared on release. The movement helper at $82:8186 separately masks this byte before subtracting it from VX. | `83:86D4` |
| Player slot $0BA8 | +$20 | 2 | Collision descriptor low word read as $0020,X during boarding. The rider receives $BB56, later replaced with $A552. | `84:9C16`, `84:9C44`, `83:8667`, `83:86BB` |
| Player slot $0BA8 | +$27 | 1 | HP byte. Admission requires at least one of the low seven bits. | `83:8169`, `83:816C` |
| Player slot $0BA8 | +$5C | 2 | Horizontal launch magnitude for the player. Values are $0178 or $0375 in 8.8 units. | `83:86AC` |
| Box descriptor indexed by X or Y in DBR | +$00 | 2 | Signed pixel offsets X then Y, one byte each. Each horizontal offset is negated if that actor has orientation bit $40. | `84:9C66`, `84:9C74`, `84:9C80`, `84:9C8E`, `84:9CBC`, `84:9CCE` |
| Box descriptor indexed by X or Y in DBR | +$02 | 2 | Unsigned half-width and half-height in pixels. Each axis sums the two bytes modulo 256 before comparing against absolute distance. | `84:9C4E`, `84:9C52`, `84:9C59`, `84:9C5D`, `84:9CAB`, `84:9CF2` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D22A` | `B3 D2` | `80` | `80:D2B3` | `80:D229` | Program-bank call for the normal fixed-slot update. |
| `80:D2BD` | `00 80 83` | encoded | `83:8000` | `80:D2BC` | Long call to the vehicle controller with D=$0E18. |
| `83:802A` | `6C 80` | `83` | `83:806C` | `83:8018` | Active handler. Offset $02 of three words beginning at $8028. |
| `83:810F` | `29 81` | `83` | `83:8129` | `83:80E3` | Action $00 empty vehicle. Even byte offsets $00 through $18 into program-bank words at $810F. |
| `83:8111` | `88 81` | `83` | `83:8188` | `83:80E3` | Action $02 standing. Even byte offsets $00 through $18 into program-bank words at $810F. |
| `83:8123` | `DD 84` | `83` | `83:84DD` | `83:80E3` | Action $14 boarding. Even byte offsets $00 through $18 into program-bank words at $810F. |
| `83:8125` | `0A 85` | `83` | `83:850A` | `83:80E3` | Action $16 release. Even byte offsets $00 through $18 into program-bank words at $810F. |
| `83:8127` | `7C 85` | `83` | `83:857C` | `83:80E3` | Action $18 fall. Even byte offsets $00 through $18 into program-bank words at $810F. |
| `83:8158` | `0E 9C 84` | encoded | `84:9C0E` | `83:8157` | Compare the two box descriptors with 16-bit X and Y. Return carry set for overlap. |
| `83:8185` | `05 86` | `83` | `83:8605` | `83:8184` | Install the occupied player controller. |
| `83:8671` | `47 87` | `83` | `83:8747` | `83:8670` | Tail-call the integer coordinate and facing copy on admission. |
| `83:80F2` | `47 87` | `83` | `83:8747` | `83:80F1` | Repeat the same copy after later occupied actions. |
| `83:81A2` | `DF 86` | `83` | `83:86DF` | `83:81A1` | Standing check for Up and a jump edge. |
| `83:85A5` | `DF 86` | `83` | `83:86DF` | `83:85A4` | Falling check for the same chord. |
| `83:81A9` | `F1 86` | `83` | `83:86F1` | `83:81A8` | Use the state setter with A=$16. |
| `83:8548` | `73 86` | `83` | `83:8673` | `83:8547` | Release from the main action before pose selection. |
| `83:8853` | `57 88` | `83` | `83:8857` | `83:884E` | Offset $02 in the three-word destruction table at $8851, before selector $04. |
| `83:886E` | `73 86` | `83` | `83:8673` | `83:886D` | Reuse the same player launch routine when destruction forces release. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D21A

Choose the vehicle update path after SEP #$10 at $80:D207.

```asm
; Source    M   X   Instruction       Interpretation
80:D21A  16   8   SEP #$20          ; Select eight-bit accumulator operations. The index registers are already eight bits.
80:D21C   8   8   STZ $1F0D
80:D21F   8   8   LDX $1F15
80:D222   8   8   BEQ $80:D229      ; A zero selector takes the fixed vehicle update.
80:D224   8   8   JSR $D2C1         ; The alternate handler skips $D229.
80:D227   8   8   BRA $80:D22C      ; Both paths join at the player call.
```

### 80:D229

Call the vehicle before updating the player.

```asm
; Source    M   X   Instruction       Interpretation
80:D229   8   8   JSR $D2B3         ; Enter the fixed-slot check.
80:D22C   8   8   JSL $81812E       ; The player can see state changes from this vehicle pass.
```

### 80:D2B3

Install the active vehicle direct page.

```asm
; Source    M   X   Instruction       Interpretation
80:D2B3   8   8   LDA $0E18
80:D2B6   8   8   BEQ $80:D2C0      ; An inactive fixed slot bypasses the controller.
80:D2B8   8   8   PEA $0E18
80:D2BB   8   8   PLD               ; D now points at $0E18.
80:D2BC   8   8   JSL $838000       ; Long call into bank $83 with M8/X8.
80:D2C0   8   8   RTS
```

### 83:8000

Latch two input words and the vehicle integer position before dispatch.

```asm
; Source    M   X   Instruction       Interpretation
83:8000   8   8   REP #$20
83:8002  16   8   LDA $0BDE         ; Read the player held word.
83:8005  16   8   STA $36
83:8007  16   8   LDA $0BE2         ; Read the player edge word.
83:800A  16   8   STA $3A
83:800C  16   8   LDA $05
83:800E  16   8   STA $22           ; Save the integer X coordinate for this update.
83:8010  16   8   LDA $08
83:8012  16   8   STA $24           ; Save integer Y.
83:8014  16   8   SEP #$20          ; Return to M8 before the byte selectors.
83:8016   8   8   LDX $01
83:8018   8   8   JSR ($8028,X)     ; Index the three bank-local words by the raw even selector at +$01.
```

### 83:806C

Begin the active slot handler.

```asm
; Source    M   X   Instruction       Interpretation
83:806C   8   8   JSR $8948
83:806F   8   8   BCC $83:8076      ; Carry clear continues at $8076 toward the damage and state checks.
83:8071   8   8   JSL $828398       ; The other path retires this slot.
83:8075   8   8   RTS
```

### 83:80CA

Resolve a pending release, select the current action and conditionally resynchronize the player.

```asm
; Source    M   X   Instruction       Interpretation
83:80CA   8   8   LDA $0A
83:80CC   8   8   AND #$41
83:80CE   8   8   CMP #$41
83:80D0   8   8   BNE $83:80DB      ; Only flags containing both $40 and $01 take this release route.
83:80D2   8   8   LDA #$01
83:80D4   8   8   TRB $0A           ; Acknowledge bit zero without clearing mounted bit six.
83:80D6   8   8   LDA #$16
83:80D8   8   8   JSR $86F1         ; Request $16 before this dispatch. Later helpers still run before the selector is sampled.
83:80DB   8   8   JSR $875B
83:80DE   8   8   JSR $879E
83:80E1   8   8   LDX $02           ; Sample the action byte once.
83:80E3   8   8   JSR ($810F,X)     ; Call one word entry from $810F. Changes inside that handler do not dispatch a second entry here.
83:80E6   8   8   JSR $88C4
83:80E9   8   8   JSL $8491BE
83:80ED   8   8   BIT $0A
83:80EF   8   8   BVC $83:80F4      ; Skip the integer copy when mounted bit six is clear after the call.
83:80F1   8   8   JSR $8747         ; Follow the vehicle while occupied.
83:80F4   8   8   JSR $8810
83:80F7   8   8   JSR $8824         ; Advance the destructive countdown when active.
83:80FA   8   8   LDA $0A
83:80FC   8   8   BIT #$04
83:80FE   8   8   BNE $83:8109      ; Bit two bypasses the remaining visibility test.
83:8100   8   8   LDA $26
83:8102   8   8   LSR A
83:8103   8   8   BCS $83:8109      ; Odd values also skip the call at $8105.
83:8105   8   8   JSL $82808F
83:8109   8   8   JSR $884C         ; Service the independent +$3E dispatch after the main action.
83:810C   8   8   JMP $87BB
```

### 83:8129

Initialize the empty vehicle on the first visit to state $00.

```asm
; Source    M   X   Instruction       Interpretation
83:8129   8   8   LDX $03
83:812B   8   8   BNE $83:813F      ; A nonzero entry marker permits boarding checks.
83:812D   8   8   INC $03
83:812F   8   8   REP #$20
83:8131  16   8   LDA #$BB4C
83:8134  16   8   STA $20           ; Install the vacant overlap descriptor low word $BB4C.
83:8136  16   8   SEP #$20
83:8138   8   8   LDA #$09
83:813A   8   8   JSL $848F07       ; Request vehicle pose $09 and return before checking for a rider.
83:813E   8   8   RTS
```

### 83:813F

Require ground contact for admission.

```asm
; Source    M   X   Instruction       Interpretation
83:813F   8   8   LDA $2B
83:8141   8   8   BIT #$04
83:8143   8   8   BNE $83:814A      ; Contact bit two continues to the flag tests.
83:8145   8   8   LDA #$18
83:8147   8   8   JMP $86F1         ; Without contact choose Fall, action $18.
```

### 83:814A

Test availability, overlap and player status before changing both controllers.

```asm
; Source    M   X   Instruction       Interpretation
83:814A   8   8   LDA $0A
83:814C   8   8   BMI $83:8187      ; Block admission with vehicle bit seven set.
83:814E   8   8   BIT #$02
83:8150   8   8   BNE $83:8187      ; Bit one also prevents boarding.
83:8152   8   8   REP #$10          ; Use a 16-bit X to pass the player slot at $0BA8.
83:8154   8  16   LDX #$0BA8
83:8157   8  16   JSL $849C0E       ; Both box references must be present and both axes must overlap.
83:815B   8  16   SEP #$10          ; Restore X8 without affecting carry.
83:815D   8   8   BCC $83:8187      ; Carry clear rejects the rider.
83:815F   8   8   LDA $1F9E
83:8162   8   8   BMI $83:8187      ; Require bit seven of $1F9E clear.
83:8164   8   8   LDA $1F23
83:8167   8   8   BNE $83:8187      ; Require $1F23 zero.
83:8169   8   8   LDA $0BCF
83:816C   8   8   AND #$7F
83:816E   8   8   BEQ $83:8187      ; The low seven player HP bits must be nonzero.
83:8170   8   8   LDA #$14
83:8172   8   8   STA $02           ; Accept and enter vehicle action $14.
83:8174   8   8   STZ $03           ; Reset its entry marker.
83:8176   8   8   REP #$20
83:8178  16   8   LDA #$BB42
83:817B  16   8   STA $20           ; Replace the empty descriptor with low word $BB42 after the overlap test.
83:817D  16   8   SEP #$20
83:817F   8   8   LDA #$09
83:8181   8   8   JSR $86EA         ; Request rider selector $09.
83:8184   8   8   JSR $8605         ; Enter the occupied player mode and copy the vehicle position.
83:8187   8   8   RTS
```

### 84:9C0E

Reject a null vehicle descriptor before doing any geometry.

```asm
; Source    M   X   Instruction       Interpretation
84:9C0E   8  16   PHY
84:9C0F   8  16   LDY $20           ; Y reads both bytes of the vehicle reference because the caller set X16.
84:9C11   8  16   BNE $84:9C16      ; Nonzero proceeds to the player reference.
84:9C13   8  16   PLY
84:9C14   8  16   CLC               ; Clear carry on rejection.
84:9C15   8  16   RTL
```

### 84:9C16

Reject a null player descriptor.

```asm
; Source    M   X   Instruction       Interpretation
84:9C16   8  16   LDY $0020,X       ; Read player +$20 using the slot base passed in X.
84:9C19   8  16   BNE $84:9C1E      ; A second valid reference reaches coordinate setup.
84:9C1B   8  16   PLY
84:9C1C   8  16   CLC               ; Also signal this rejection with carry clear.
84:9C1D   8  16   RTL
```

### 84:9C1E

Gather the two integer origins, orientations and descriptor indices.

```asm
; Source    M   X   Instruction       Interpretation
84:9C1E   8  16   REP #$20
84:9C20  16  16   PHX
84:9C21  16  16   LDA $0005,X       ; Read player integer X without its preceding fractional byte.
84:9C24  16  16   STA $0004
84:9C27  16  16   LDA $0008,X       ; Read player integer Y.
84:9C2A  16  16   STA $0006
84:9C2D  16  16   LDA $05           ; Read vehicle integer X from its original direct page.
84:9C2F  16  16   STA $000C
84:9C32  16  16   LDA $08           ; Read vehicle integer Y.
84:9C34  16  16   STA $000E
84:9C37  16  16   SEP #$20
84:9C39   8  16   LDA $0011,X
84:9C3C   8  16   STA $0008         ; Store the player orientation byte at scratch $08.
84:9C3F   8  16   LDA $11
84:9C41   8  16   STA $0009         ; Store vehicle orientation at scratch $09.
84:9C44   8  16   LDY $0020,X       ; Y becomes the player descriptor index.
84:9C47   8  16   LDX $20           ; X becomes the vehicle descriptor index.
84:9C49   8  16   PHD
84:9C4A   8  16   PEA $0000
84:9C4D   8  16   PLD               ; Switch D to zero for scratch calculations.
```

### 84:9C4E

Sum box half-extents as bytes before zero extension.

```asm
; Source    M   X   Instruction       Interpretation
84:9C4E   8  16   LDA $0002,X
84:9C51   8  16   CLC
84:9C52   8  16   ADC $0002,Y       ; Sum descriptor byte two from both boxes in M8.
84:9C55   8  16   STA $00
84:9C57   8  16   STZ $01           ; Clear the high byte of the horizontal limit.
84:9C59   8  16   LDA $0003,X
84:9C5C   8  16   CLC
84:9C5D   8  16   ADC $0003,Y       ; Sum descriptor byte three for the Y limit.
84:9C60   8  16   STA $02
84:9C62   8  16   STZ $03           ; Clear the high byte of the vertical limit.
84:9C64   8  16   REP #$21          ; Widen the accumulator and clear carry before computing the first coordinate.
```

### 84:9C66

Mirror signed horizontal offsets and compare absolute separation with the combined limit.

```asm
; Source    M   X   Instruction       Interpretation
84:9C66  16  16   LDA $0000,Y
84:9C69  16  16   AND #$00FF
84:9C6C  16  16   BIT #$0080
84:9C6F  16  16   BEQ $84:9C74      ; Sign-extend player byte zero if its high bit is set.
84:9C71  16  16   ORA #$FF00
84:9C74  16  16   BIT $07           ; Word BIT at scratch $07 reads V from bit six of the player flags at $08.
84:9C76  16  16   BVC $84:9C7C      ; Keep the original sign unless that facing bit requests negation.
84:9C78  16  16   EOR #$FFFF
84:9C7B  16  16   INC A
84:9C7C  16  16   STA $0A
84:9C7E  16  16   STZ $10
84:9C80  16  16   LDA $0000,X
84:9C83  16  16   AND #$00FF
84:9C86  16  16   BIT #$0080
84:9C89  16  16   BEQ $84:9C8E      ; Sign-extend the vehicle horizontal offset too.
84:9C8B  16  16   ORA #$FF00
84:9C8E  16  16   BIT $08           ; Now V reads the vehicle facing bit at scratch $09.
84:9C90  16  16   BVC $84:9C96
84:9C92  16  16   EOR #$FFFF
84:9C95  16  16   INC A
84:9C96  16  16   ADC $0C           ; Add the signed vehicle offset to the integer origin. Carry has stayed clear since REP #$21.
84:9C98  16  16   SEC
84:9C99  16  16   SBC $04
84:9C9B  16  16   SEC
84:9C9C  16  16   SBC $0A           ; Subtract the player offset after subtracting the player origin.
84:9C9E  16  16   BPL $84:9CA6      ; Use absolute X distance for the limit check.
84:9CA0  16  16   DEC $10
84:9CA2  16  16   EOR #$FFFF
84:9CA5  16  16   INC A
84:9CA6  16  16   STA $04
84:9CA8  16  16   LDA $00
84:9CAA  16  16   SEC
84:9CAB  16  16   SBC $04           ; Carry survives the following increment and sign conversion. Equality passes.
84:9CAD  16  16   INC A             ; The stored penetration includes one pixel, even for edge contact.
84:9CAE  16  16   STA $04
84:9CB0  16  16   BIT $0F
84:9CB2  16  16   BMI $84:9CB8      ; Select the sign of the reported correction using the original difference.
84:9CB4  16  16   EOR #$FFFF
84:9CB7  16  16   INC A
84:9CB8  16  16   STA $00
84:9CBA  16  16   BCC $84:9D01      ; Skip the Y test and return clear if horizontal distance exceeds the summed limit.
```

### 84:9CBC

Compare signed vertical centers and return the overlap result in carry.

```asm
; Source    M   X   Instruction       Interpretation
84:9CBC  16  16   LDA $0001,Y
84:9CBF  16  16   AND #$00FF
84:9CC2  16  16   BIT #$0080
84:9CC5  16  16   BEQ $84:9CCA      ; Sign-extend player descriptor byte one.
84:9CC7  16  16   ORA #$FF00
84:9CCA  16  16   STA $0A
84:9CCC  16  16   STZ $10
84:9CCE  16  16   LDA $0001,X
84:9CD1  16  16   AND #$00FF
84:9CD4  16  16   BIT #$0080
84:9CD7  16  16   BEQ $84:9CDC      ; Sign-extend vehicle descriptor byte one. Neither Y offset is mirrored here.
84:9CD9  16  16   ORA #$FF00
84:9CDC  16  16   CLC
84:9CDD  16  16   ADC $0E
84:9CDF  16  16   SEC
84:9CE0  16  16   SBC $06
84:9CE2  16  16   SEC
84:9CE3  16  16   SBC $0A           ; Finish subtracting the player center from the vehicle center.
84:9CE5  16  16   BPL $84:9CED      ; Use the magnitude of the vertical difference.
84:9CE7  16  16   DEC $10
84:9CE9  16  16   EOR #$FFFF
84:9CEC  16  16   INC A
84:9CED  16  16   STA $06
84:9CEF  16  16   LDA $02
84:9CF1  16  16   SEC
84:9CF2  16  16   SBC $06           ; The final carry is set for distance less than or equal to the vertical limit.
84:9CF4  16  16   INC A             ; Convert the penetration to an inclusive count without modifying carry.
84:9CF5  16  16   STA $06
84:9CF7  16  16   BIT $0F
84:9CF9  16  16   BMI $84:9CFF      ; Choose a correction sign without changing the pass result.
84:9CFB  16  16   EOR #$FFFF
84:9CFE  16  16   INC A
84:9CFF  16  16   STA $02
84:9D01  16  16   SEP #$20          ; Return to M8 on both the X rejection and completed Y comparison.
84:9D03   8  16   PLD               ; Restore the vehicle direct page.
84:9D04   8  16   PLX
84:9D05   8  16   PLY
84:9D06   8  16   RTL               ; Return with X16 still active. The caller narrows it.
```

### 83:8605

Install the mounted player state, dependent selectors and references.

```asm
; Source    M   X   Instruction       Interpretation
83:8605   8   8   LDA #$2C
83:8607   8   8   STA $0BAA         ; Replace the player action with $2C.
83:860A   8   8   STZ $0BAB         ; Start it with entry marker zero.
83:860D   8   8   STA $0BD8
83:8610   8   8   STA $0C0C
83:8613   8   8   STA $0C24         ; $0BD8, $0C0C and $0C24 also receive $2C.
83:8616   8   8   STZ $0C00
83:8619   8   8   STZ $0C03
83:861C   8   8   STZ $0C13
83:861F   8   8   STZ $0BD3         ; Clear the player contact byte after resetting three auxiliary bytes.
83:8622   8   8   LDA #$01
83:8624   8   8   STA $0BB6         ; Enable the player visibility byte.
83:8627   8   8   LDA #$17
83:8629   8   8   JSL $8088CD       ; Pass request $17 to the shared service.
83:862D   8   8   LDX #$6A
83:862F   8   8   LDA $1F99
83:8632   8   8   BIT #$01
83:8634   8   8   BEQ $83:8637      ; Choose $6A for bit zero clear or $6B for bit zero set.
83:8636   8   8   INX
83:8637   8   8   STX $0BBE         ; Set the rider assembly index.
83:863A   8   8   LDA #$6C
83:863C   8   8   STA $0C48
83:863F   8   8   STA $0C68
83:8642   8   8   STA $0C88         ; Three related selectors receive $6C.
83:8645   8   8   STZ $0C39
83:8648   8   8   STZ $0C59
83:864B   8   8   STZ $0C79
83:864E   8   8   REP #$31          ; Widen A, X and Y and clear carry.
83:8650  16  16   LDA $0BDB
83:8653  16  16   AND #$00FF
83:8656  16  16   ADC #$0100
83:8659  16  16   TAY               ; Y is $0100 plus the unsigned byte at $0BDB.
83:865A  16  16   JSL $828011       ; Call the setup helper with this index. The following word immediates require M16 on return.
83:865E  16  16   LDA #$A8A5
83:8661  16  16   STA $0BD9         ; Write the mounted dynamic reference low word.
83:8664  16  16   LDA #$BB56
83:8667  16  16   STA $0BC8         ; Install the rider box reference low word.
83:866A  16  16   SEP #$30          ; Restore byte widths.
83:866C   8   8   LDA #$40
83:866E   8   8   TSB $0A           ; Set bit six without replacing the other vehicle flags.
83:8670   8   8   JMP $8747         ; Tail-call the same synchronization routine used during occupied updates.
```

### 83:8747

Synchronize the player without writing fraction or velocity bytes.

```asm
; Source    M   X   Instruction       Interpretation
83:8747   8   8   REP #$20
83:8749  16   8   LDA $05
83:874B  16   8   STA $0BAD         ; Only the integer X word changes. $0BAC is untouched.
83:874E  16   8   LDA $08
83:8750  16   8   STA $0BB0         ; Only the integer Y word changes. $0BAF is untouched.
83:8753  16   8   SEP #$20
83:8755   8   8   LDA $33
83:8757   8   8   STA $0C11         ; Copy the vehicle facing byte separately.
83:875A   8   8   RTS
```

### 83:84DD

Handle the boarded vehicle transition in state $14.

```asm
; Source    M   X   Instruction       Interpretation
83:84DD   8   8   LDX $03
83:84DF   8   8   BNE $83:84EE      ; Subsequent visits bypass the selector setup.
83:84E1   8   8   INC $03
83:84E3   8   8   LDA #$09
83:84E5   8   8   JSR $86EA         ; Request rider selector $09 on entry.
83:84E8   8   8   LDA #$09
83:84EA   8   8   JSL $848F07       ; Request the matching vehicle selector.
83:84EE   8   8   LDA $0F
83:84F0   8   8   BPL $83:84FF      ; The unfinished path continues at $84FF, outside this block.
83:84F2   8   8   LDA $26
83:84F4   8   8   BNE $83:84F8      ; A nonzero timer keeps the current +$30.
83:84F6   8   8   STZ $30
83:84F8   8   8   LDA #$02
83:84FA   8   8   STA $02           ; When +$0F has its high bit set, choose state $02.
83:84FC   8   8   STZ $03           ; Force initialization of the new action on the next dispatch.
83:84FE   8   8   RTS
```

### 83:8188

In standing state $02, initialize walk magnitude and test for rider exit.

```asm
; Source    M   X   Instruction       Interpretation
83:8188   8   8   LDX $03
83:818A   8   8   BNE $83:81A1      ; After initialization, go straight to the input helper.
83:818C   8   8   INC $03
83:818E   8   8   LDA #$78
83:8190   8   8   STA $34
83:8192   8   8   LDA #$01
83:8194   8   8   STA $35           ; The two byte writes give +$34 the word $0178.
83:8196   8   8   LDA #$00
83:8198   8   8   JSR $86EA         ; Select rider pose zero.
83:819B   8   8   LDA #$00
83:819D   8   8   JSL $848F07       ; Select vehicle pose zero.
83:81A1   8   8   JSR $86DF         ; Test held Up and a jump edge.
83:81A4   8   8   BEQ $83:81AB      ; Z set continues normal controls outside this block.
83:81A6   8   8   LDA #$16
83:81A8   8   8   JMP $86F1         ; Queue $16 and return through the shared state setter.
```

### 83:85A0

The falling controller offers the same input check only when occupied.

```asm
; Source    M   X   Instruction       Interpretation
83:85A0   8   8   BIT $0A
83:85A2   8   8   BVC $83:85AE      ; An empty vehicle skips this request.
83:85A4   8   8   JSR $86DF         ; Read the same held and edge bytes as the standing path.
83:85A7   8   8   BEQ $83:85AE      ; No matching chord continues at the floor test.
83:85A9   8   8   LDA #$16
83:85AB   8   8   JMP $86F1         ; Set action $16 for the next dispatch.
```

### 83:86DF

Use the processor zero flag as the exit chord result.

```asm
; Source    M   X   Instruction       Interpretation
83:86DF   8   8   LDA $37
83:86E1   8   8   BIT #$08          ; Test held Up in the high byte of the first latched input word.
83:86E3   8   8   BEQ $83:86E9      ; Without Up return Z set, regardless of the edge word.
83:86E5   8   8   LDA $3B
83:86E7   8   8   BIT #$80          ; Test the jump edge in the second high byte. Only a set bit returns Z clear.
83:86E9   8   8   RTS
```

### 83:86EA

Change the mounted rider selector.

```asm
; Source    M   X   Instruction       Interpretation
83:86EA   8   8   STA $0C23         ; Store A into the rider selector.
83:86ED   8   8   STZ $0BAB         ; Restart its entry marker.
83:86F0   8   8   RTS
```

### 83:86F1

Queue one vehicle action.

```asm
; Source    M   X   Instruction       Interpretation
83:86F1   8   8   STA $02           ; A is a byte offset into the action dispatch table.
83:86F3   8   8   STZ $03           ; Clear the entry marker and return to the existing caller.
83:86F5   8   8   RTS
```

### 83:850A

Enter state $16, detach the rider once and decide whether the body must fall.

```asm
; Source    M   X   Instruction       Interpretation
83:850A   8   8   LDX $03
83:850C   8   8   BNE $83:855B      ; Later visits skip both the ejection call and the initial pose choice.
83:850E   8   8   INC $03
83:8510   8   8   INC $30
83:8512   8   8   REP #$20
83:8514  16   8   STZ $41           ; Initialize the auxiliary motion words at +$41, +$43 and +$45.
83:8516  16   8   STZ $43
83:8518  16   8   LDA #$0040
83:851B  16   8   STA $45
83:851D  16   8   SEP #$20
83:851F   8   8   LDA $0A
83:8521   8   8   BIT #$02
83:8523   8   8   BNE $83:8535      ; With bit one set, leave the current vehicle motion alone.
83:8525   8   8   REP #$20
83:8527  16   8   STZ $1A
83:8529  16   8   LDA #$01DC
83:852C  16   8   STA $1C           ; The initial +$01DC vertical impulse survives only on the unoccupied path here.
83:852E  16   8   LDA #$0040
83:8531  16   8   STA $1E           ; A word store sets vehicle gravity at +$1E to $40 and horizontal acceleration at +$1F to zero.
83:8533  16   8   SEP #$20
83:8535   8   8   BIT $0A
83:8537   8   8   BVC $83:854A      ; Bit six clear skips rider release.
83:8539   8   8   LDA $0A
83:853B   8   8   BIT #$02
83:853D   8   8   BNE $83:8547      ; Bit one set also skips clearing vehicle VY and both acceleration bytes before release.
83:853F   8   8   REP #$20
83:8541  16   8   STZ $1C           ; For the normal occupied path cancel the vehicle vertical velocity.
83:8543  16   8   STZ $1E           ; The word clear resets both vehicle acceleration bytes, gravity and horizontal acceleration.
83:8545  16   8   SEP #$20
83:8547   8   8   JSR $8673         ; Perform the player release before testing floor contact.
83:854A   8   8   LDA $2B
83:854C   8   8   BIT #$04
83:854E   8   8   BNE $83:8555      ; Ground contact reaches the pose request at $8555.
83:8550   8   8   LDA #$18
83:8552   8   8   JMP $86F1         ; An airborne body selects Fall directly and skips that pose request.
```

### 83:8555

Handle the grounded pose and the re-entry path.

```asm
; Source    M   X   Instruction       Interpretation
83:8555   8   8   LDA #$0A
83:8557   8   8   JSL $848F07       ; Start pose $0A only on the grounded entry path.
83:855B   8   8   LDA $2B
83:855D   8   8   BIT #$04
83:855F   8   8   BEQ $83:8565      ; If contact is absent, keep current vertical velocity.
83:8561   8   8   STZ $1C
83:8563   8   8   STZ $1D           ; Clear both velocity bytes on contact.
83:8565   8   8   LDA $0F
83:8567   8   8   BPL $83:856D      ; Wait for bit seven to return to the vacant state.
83:8569   8   8   STZ $02           ; Reset the action and its entry marker to zero.
83:856B   8   8   STZ $03
83:856D   8   8   LDA $0A
83:856F   8   8   BIT #$02
83:8571   8   8   BNE $83:8577      ; Bit one suppresses the movement call.
83:8573   8   8   JSL $828174       ; Apply the vehicle motion helper.
83:8577   8   8   JSL $848EEA       ; Advance animation.
83:857B   8   8   RTS
```

### 83:8673

Restore the player controller and select the ejection speed by exact comparison.

```asm
; Source    M   X   Instruction       Interpretation
83:8673   8   8   LDA #$06
83:8675   8   8   STA $0BAA         ; Change to player action $06 and restart it.
83:8678   8   8   STZ $0BAB
83:867B   8   8   STZ $0BD8
83:867E   8   8   STZ $0C0C
83:8681   8   8   STZ $0C24         ; Clear the three accompanying $2C markers set on boarding.
83:8684   8   8   LDA #$01
83:8686   8   8   STA $0BB6         ; Enable visibility.
83:8689   8   8   LDA #$5D
83:868B   8   8   STA $0C48
83:868E   8   8   STA $0C68
83:8691   8   8   STA $0C88         ; Replace the three $6C selectors with $5D.
83:8694   8   8   STZ $0C39
83:8697   8   8   STZ $0C59
83:869A   8   8   STZ $0C79
83:869D   8   8   REP #$30          ; Use full words for the movement parameters and descriptor references.
83:869F  16  16   LDA #$0178
83:86A2  16  16   LDX $34           ; Read the entire two-byte vehicle speed setting.
83:86A4  16  16   CPX #$0178
83:86A7  16  16   BEQ $83:86AC      ; Only an exact $0178 match preserves the normal magnitude. Every other value selects $0375.
83:86A9  16  16   LDA #$0375
83:86AC  16  16   STA $0C04         ; Store the horizontal launch magnitude separately from current velocity.
83:86AF  16  16   STZ $0BC2         ; Set current player VX to zero.
83:86B2  16  16   LDA #$0553
83:86B5  16  16   STA $0BC4         ; Store the upward player launch speed, $0553 in 8.8 units.
83:86B8  16  16   LDA #$A552
83:86BB  16  16   STA $0BC8         ; Restore the unmounted box reference low word.
83:86BE  16  16   LDA #$A597
83:86C1  16  16   STA $0BD9         ; Restore the unmounted dynamic reference low word.
83:86C4  16  16   SEP #$30          ; Return to M8 and X8.
83:86C6   8   8   LDX #$00
83:86C8   8   8   LDA $1F99
83:86CB   8   8   BIT #$01
83:86CD   8   8   BEQ $83:86D1      ; Choose assembly $00 or $18 from the low bit of $1F99.
83:86CF   8   8   LDX #$18
83:86D1   8   8   STX $0BBE
83:86D4   8   8   STZ $0BC7         ; Clear the separate horizontal acceleration byte at player +$1F.
83:86D7   8   8   LDA #$40
83:86D9   8   8   STA $0BC6         ; Restore the gravity byte at player +$1E to $40.
83:86DC   8   8   TRB $0A           ; Reuse A=$40 to remove mounted bit six while preserving the other vehicle flags.
83:86DE   8   8   RTS
```

### 83:8824

Schedule forced ejection when the final damage countdown expires.

```asm
; Source    M   X   Instruction       Interpretation
83:8824   8   8   LDA $0A
83:8826   8   8   BPL $83:883C      ; Vehicle bit seven enables the countdown.
83:8828   8   8   DEC $32
83:882A   8   8   BNE $83:883C      ; A nonzero inner timer defers this step.
83:882C   8   8   LDA #$0E
83:882E   8   8   TRB $11
83:8830   8   8   LDA $47
83:8832   8   8   STA $32           ; Reload the inner timer from the current outer counter.
83:8834   8   8   DEC $47
83:8836   8   8   BNE $83:883C      ; Until the outer counter expires, keep the existing selector.
83:8838   8   8   LDA #$02
83:883A   8   8   STA $3E           ; Choose destruction entry $02 for the later dispatch at $884E.
83:883C   8   8   RTS
```

### 83:884C

Dispatch the independent destruction selector after the main action.

```asm
; Source    M   X   Instruction       Interpretation
83:884C   8   8   LDX $3E
83:884E   8   8   JMP ($8851,X)     ; Index a three-word program-bank table using the raw +$3E byte.
```

### 83:8857

Destruction state $02 releases an occupied rider without scheduling action $16.

```asm
; Source    M   X   Instruction       Interpretation
83:8857   8   8   LDA #$04
83:8859   8   8   STA $3E           ; Advance the destruction selector to $04.
83:885B   8   8   LDA $7F8349
83:885F   8   8   ORA $33
83:8861   8   8   STA $11
83:8863   8   8   LDA #$FF
83:8865   8   8   STA $26           ; Set the vehicle timer to $FF.
83:8867   8   8   LDA #$0D
83:8869   8   8   BIT $0A
83:886B   8   8   BVC $83:8872      ; Skip the player helper when the vehicle is empty and retain A=$0D.
83:886D   8   8   JSR $8673         ; Release an occupied player immediately using the normal launch parameters.
83:8870   8   8   LDA #$00
83:8872   8   8   STA $10           ; Store zero following a release or $0D when no rider was present.
83:8874   8   8   LDA #$04
83:8876   8   8   TSB $0A           ; Set bit two in the vehicle flags.
83:8878   8   8   LDA #$1E
83:887A   8   8   STA $2C           ; Seed the next delay with $1E.
83:887C   8   8   JSR $CC52         ; Start the effect sequence.
83:887F   8   8   JMP $CCBD         ; Tail-call the remaining effect routine.
```

## Sources

- `docs/objects/x1-ride-armor-source.json`
- `MegaEDXCore/Research/mmx1-ride-armor.json`
- `docs/parity/penguin-stage-ride-armor/README.md`

## Open questions

- Static analysis of the SHA-1 pinned X1 ROM only. The movie in the source record has a different ROM hash. No timing, input capture or emulator run was performed here.
- The meanings of $1F9E and $1F23 beyond their tested bits, all writers of the input words and speed magnitude, and external animation and collision consumers remain outside this trace.
- The indexed box reads depend on DBR. Bank $86 is the initial selection at $80:801B and matches the recorded box data. No live DBR or complete bank-preservation trace was collected. The state tables have no local bounds check.
