# X1 — Passenger stun round and rescue actor allocation

For X1 USA 1.0 the packet behind the ScrapRobo placeholder selects the intro passenger, actor $32. Its action $18 launches an enemy round $16 at the end of a retreat. Action $1A instead waits for the dialogue sign bit to clear and then requests regular actor $33. Both allocations are one-shot attempts. The passenger changes its action or step even if the relevant pool is full. The active paths do not establish a separate patrol, beam or scrap-pile controller. The support controller at $88:A382 has a separate stage-nine admission rule. Its ordinary charge can request weapon $1C from a third pool. That request stores the support slot address in the weapon. The two projectile directories resolve to different controllers at $81:B3D9 for the stun round and $81:A5AC for the rescue weapon. IntroArmorCombat.Retreat agrees on the random horizontal gate, the landing integration and the firing offset. IntroRescueMotion uses a fixed rightward rescue offset for its authored route, while the native support request also has a leftward branch.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Passenger direct page | +$02 | 1 | Byte offset into the action word table. Action $18 retreats and fires. Action $1A runs the capture handoff. | `83:CFB4`, `83:CFB6`, `83:86F1` |
| Passenger direct page | +$03 | 1 | Action-local offset in bytes. Capture step $0A is a passive return even if no actor slot was free. | `83:D3C5`, `83:D426`, `83:D4D2`, `83:D50D`, `83:D512` |
| Passenger direct page | +$0F | 1 | Animation flags. Bit 7 ends the current pose. On the capture path bit 6 gates attachment, and bits 0 through 1 select offsets. | `83:D415`, `83:D4CC`, `83:D4FC`, `83:D762`, `83:D764` |
| Passenger direct page | +$33 | 1 | Facing bit 6. Word BIT starting at +$32 places this bit in V. The value also supplies the projectile attribute. | `83:D3E7`, `83:D481`, `83:D733`, `83:D73D`, `83:D76E` |
| Passenger direct page | +$1A | 2 | Signed horizontal speed in 1/256 pixel per update. The retreat and approach can both select a magnitude of 376. | `83:D3EE`, `83:D45A` |
| Passenger direct page | +$1C | 2 | Upward launch speed $0553, or 1363 subpixels. | `83:D3F3` |
| Passenger direct page | +$34 | 1 | Capture countdown, initialized to 120 and decremented only in step two. | `83:D460`, `83:D469` |
| Low WRAM | $0BCF | 1 | Low seven health bits below four override the action candidate with $18. | `83:D716`, `83:D719`, `83:D71B`, `83:D71F` |
| Low WRAM | $1F2C | 1 | Dialogue wait byte. Only its high bit gates actor $33. A nonzero value with bit 7 clear is sufficient to proceed. | `83:D506`, `83:D509` |
| Low WRAM | $1E5E | 4 | Minimum and maximum requested horizontal scroll words set to player X minus 128. The support actor uses actual scroll. | `83:D443`, `83:D446`, `83:D79A` |
| Low WRAM | $0BAD | 2 | Player integer X. Used to pin the camera and aim the approach. Attachment changes the pixel word only. | `83:D43D`, `83:D44C`, `83:D475`, `83:D48E`, `83:D778` |
| Low WRAM | $0BB0 | 2 | Player integer Y updated on attachment. | `83:D784` |
| Enemy projectile in X | +$0A | 1 | Enemy projectile $16 dispatches separately from both the regular actors and player weapons. | `83:D730`, `80:D4F9`, `80:D4FD` |
| Enemy projectile in X | +$05 | 2 | Integer X equals passenger X plus 22 when facing bit 6 is set, otherwise minus 22. | `83:D73D`, `83:D744`, `83:D746` |
| Enemy projectile in X | +$08 | 2 | Integer Y equals passenger Y minus 30. Neither fraction is overwritten by this request. | `83:D749`, `83:D74C`, `83:D74F` |
| Regular child in X | +$0A | 1 | The two requests in the capture chain select $3C and $33 on different updates. | `83:D851`, `83:D795` |
| Regular child in X | +$05 | 2 | For actor $33 only, use camera left minus 48 as the horizontal pixel word. | `83:D79A`, `83:D79D`, `83:D7A0` |
| Regular child in X | +$08 | 2 | For actor $33 only, write the fixed integer Y $01AF. | `83:D7A3`, `83:D7A6` |
| Regular actor initializers | +$01 | 1 | Phase byte. Common setup writes two. On stage nine support initialization can override this with four. | `82:827F`, `83:CF70`, `88:A382`, `88:A3E0` |
| Bank $86 actor pairs | $A5E4 + 2 * (ID - 1) | 2 | First byte selects a group and second byte indexes two WRAM arrays. With startup DB $86, IDs $32 and $33 resolve to distinct pairs at $A646 and $A648. | `80:801E`, `82:8285`, `82:8287`, `82:8288`, `82:828A`, `82:828F` |
| Support direct page | +$02 | 1 | Action byte. Zero selects the rescue charge. Stage nine has paths that select $0C. The allocator tests only +$00 and +$01, so a fresh zero action is a separate precondition. | `88:A3EA`, `88:A3ED`, `88:A3EF`, `88:A78E` |
| Support direct page | +$03 | 1 | Charge step zero initializes the sequence. The action setter clears the step. | `88:A567`, `88:A56B`, `88:A790` |
| Support direct page | +$0F | 1 | Current animation flags. Bit 7 controls completion and takes priority over bit 6, the support shot marker. | `88:A57E`, `88:A580`, `88:A598` |
| Support direct page | +$33 | 1 | Facing byte initialized to $40. Its bit 6 determines the shot direction, and the tail merges it into +$11. | `88:A3AC`, `88:A38F`, `88:A391`, `88:A75C` |
| Support direct page | +$3B | 1 | Bit zero set before the weapon request and cleared on charge completion. Bit 6 separately selects action $06 or $0A at completion. | `88:A3B4`, `88:A584`, `88:A586`, `88:A588`, `88:A59C` |
| Low WRAM | $1F7A | 1 | Stage index. Only nine enters the alternate initialization branch. | `88:A3CB`, `88:A3CE`, `88:A3D0` |
| Low WRAM | $00D3 | 1 | Value $0A bypasses the stage-nine latch check and selects support action $0C. | `88:A3D2`, `88:A3D5`, `88:A3D7` |
| Low WRAM | $1F7C | 1 | Stage-nine bit 7 latch when $00D3 is not $0A. An already set bit selects cleanup. A clear bit is set before entering the alternate action. | `88:A3D9`, `88:A3DC`, `88:A3E0`, `88:A3E5` |
| Regular enemy, weapon or projectile record | +$00 | 2 | The pool scans use the leading word as the availability test and stride by $40. Successful callers increment only the status byte. | `82:8326`, `82:8343`, `82:835D`, `83:D72B`, `83:D790`, `88:A74A` |
| Player weapon in X | +$0A | 1 | Weapon $1C belongs to the player weapon pool. | `88:A74D`, `88:A74F`, `80:D449`, `80:D44D` |
| Player weapon in X | +$0C | 2 | Direct-page address of the support actor, stored as a word on weapon creation. Neither passenger allocation writes this link. | `88:A771`, `88:A772` |
| Player weapon in X | +$05 | 2 | Horizontal pixel word equals support X plus or minus 22, selected by facing. | `88:A75C`, `88:A763`, `88:A765` |
| Player weapon in X | +$08 | 2 | Vertical pixel word equals support Y minus three. | `88:A768`, `88:A76B`, `88:A76E` |
| Player weapon direct page | +$1A | 2 | Signed 8.8 horizontal velocity. Weapon $1C initializes to plus or minus five pixels per integration based on the high attribute facing bit. | `81:A5EE`, `81:A5F0`, `81:A5F2`, `81:A5F5` |
| Low WRAM | $0BAA | 2 | Two separate bytes for player main state and substate. The grip path selects $30 and the conditional support path selects $32. Both reset the substate. | `84:A063`, `84:A066`, `84:A072`, `84:A075` |
| Enemy projectile direct page | +$01 | 1 | At publication the matched leading word had zero phase. Initialization increments it once. Subsequent nonzero phases enter the active camera test. | `82:835D`, `83:D72B`, `81:B3D9`, `81:B3DB`, `81:B3DD`, `81:B444` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F6DD` | `6D F7` | `80` | `80:F76D` | `80:D44D` | Weapon $1C selects the bank-$80 word at $F6A5 + $38. |
| `80:F76E` | `AC A5 81` | encoded | `81:A5AC` | `80:F76D` | Phase dispatcher for player weapon $1C. |
| `80:F7BF` | `62 F8` | `80` | `80:F862` | `80:D4FD` | Enemy projectile $16 uses $F793 + 2 * $16 in bank $80. |
| `80:F863` | `D9 B3 81` | encoded | `81:B3D9` | `80:F862` | The $16 projectile reaches the stun controller documented in the intro review. |
| `80:F957` | `C1 FA` | `80` | `80:FAC1` | `80:D55A` | Actor $32 indexes byte $64 of the regular enemy table. |
| `80:F959` | `C6 FA` | `80` | `80:FAC6` | `80:D55A` | Actor $33 indexes byte $66 of the same directory. |
| `80:FAC2` | `70 CF 83` | encoded | `83:CF70` | `80:FAC1` | Long call to the passenger controller for ID $32. |
| `80:FAC7` | `82 A3 88` | encoded | `88:A382` | `80:FAC6` | Separate bank-$88 controller for the requested support actor. |
| `81:A5B6` | `C0 A5` | `81` | `81:A5C0` | `81:A5AE` | Weapon phase zero selects the initializer. |
| `83:CF75` | `7B CF` | `83` | `83:CF7B` | `83:CF72` | Phase zero initializes the passenger. |
| `83:CF77` | `AC CF` | `83` | `83:CFAC` | `83:CF72` | Phase two dispatches its active action. |
| `83:CF79` | `E3 D6` | `83` | `83:D6E3` | `83:CF72` | Phase four discards the slot. |
| `83:CF7C` | `7D 82 82` | encoded | `82:827D` | `83:CF7B` | Shared initialization using regular actor ID $32. |
| `83:D054` | `C5 D3` | `83` | `83:D3C5` | `83:CFB6` | Passenger action $18 selects retreat and stun fire. |
| `83:D056` | `26 D4` | `83` | `83:D426` | `83:CFB6` | Passenger action $1A selects capture and rescue. |
| `83:D3CA` | `D0 D3` | `83` | `83:D3D0` | `83:D3C7` | Step zero initializes launch velocities. |
| `83:D3CC` | `FE D3` | `83` | `83:D3FE` | `83:D3C7` | Step two waits for floor contact. |
| `83:D3CE` | `15 D4` | `83` | `83:D415` | `83:D3C7` | Step four waits for the terminal animation flag. |
| `83:D3DC` | `86 90 84` | encoded | `84:9086` | `83:D3DB` | One generator call for the horizontal choice. |
| `83:D411` | `74 81 82` | encoded | `82:8174` | `83:D410` | Shared movement helper also called on the landing update. |
| `83:D41A` | `25 D7` | `83` | `83:D725` | `83:D419` | Fire the passenger stun round through the enemy projectile pool. |
| `83:D41F` | `F1 86` | `83` | `83:86F1` | `83:D41E` | Return to action four even if the projectile request failed. |
| `83:D42B` | `37 D4` | `83` | `83:D437` | `83:D428` | Pin the camera and choose approach velocity. |
| `83:D42D` | `69 D4` | `83` | `83:D469` | `83:D428` | Count down the initial wait. |
| `83:D42F` | `8C D4` | `83` | `83:D48C` | `83:D428` | Approach the player. |
| `83:D431` | `C8 D4` | `83` | `83:D4C8` | `83:D428` | Consume capture markers and request dialogue. |
| `83:D433` | `06 D5` | `83` | `83:D506` | `83:D428` | Wait for dialogue before requesting actor $33. |
| `83:D435` | `12 D5` | `83` | `83:D512` | `83:D428` | Passive return after that single request. |
| `83:D4FA` | `46 D8` | `83` | `83:D846` | `83:D4F9` | A distinct actor request on the transition to the dialogue wait. |
| `83:D4FF` | `61 A0 84` | encoded | `84:A061` | `83:D4FE` | Grip marker requests player state $30. |
| `83:D503` | `60 D7` | `83` | `83:D760` | `83:D502` | Player attachment coordinate helper. |
| `83:D510` | `8A D7` | `83` | `83:D78A` | `83:D50F` | Regular actor $33 request after the sign bit clears. |
| `83:D6E4` | `98 83 82` | encoded | `82:8398` | `83:D6E3` | Clear the passenger slot and return through the long call frame. |
| `83:D723` | `F1 86` | `83` | `83:86F1` | `83:D722` | Shared action setter in bank $83. |
| `83:D726` | `58 83 82` | encoded | `82:8358` | `83:D725` | Allocate from the enemy projectile pool at $1428. |
| `83:D78B` | `21 83 82` | encoded | `82:8321` | `83:D78A` | Allocate a regular actor, distinct from the projectile pool. |
| `83:D847` | `21 83 82` | encoded | `82:8321` | `83:D846` | Regular actor allocation before the dialogue wait. |
| `88:A394` | `9C A3` | `88` | `88:A39C` | `88:A384` | Initialize actor $33. |
| `88:A396` | `ED A3` | `88` | `88:A3ED` | `88:A384` | Dispatch an active support action. |
| `88:A398` | `3A A7` | `88` | `88:A73A` | `88:A384` | Phase four clears the slot. |
| `88:A39A` | `3F A7` | `88` | `88:A73F` | `88:A384` | Phase six reaches an equivalent clear through a separate entry. |
| `88:A39D` | `7D 82 82` | encoded | `82:827D` | `88:A39C` | Shared initialization with regular actor ID $33. |
| `88:A3FB` | `67 A5` | `88` | `88:A567` | `88:A3EF` | Support action zero is the charge and shot handler when the slot enters with +$02 clear. |
| `88:A407` | `1C A5` | `88` | `88:A51C` | `88:A3EF` | Support action $0C enters the alternate stage-nine sequence. |
| `88:A521` | `27 A5` | `88` | `88:A527` | `88:A51E` | Alternate step zero in program bank $88. |
| `88:A58B` | `70 A0 84` | encoded | `84:A070` | `88:A58A` | Player request reached with support +$3B bit 6 set at charge completion. |
| `88:A591` | `8E A7` | `88` | `88:A78E` | `88:A590` | Charge completion with support +$3B bit 6 set. |
| `88:A596` | `8E A7` | `88` | `88:A78E` | `88:A595` | Charge completion with support +$3B bit 6 clear. |
| `88:A5A5` | `44 A7` | `88` | `88:A744` | `88:A5A4` | Support shot producer, separate from the passenger round. |
| `88:A73B` | `98 83 82` | encoded | `82:8398` | `88:A73A` | Clear active state after the stage-nine latch selected phase four. |
| `88:A740` | `98 83 82` | encoded | `82:8398` | `88:A73F` | Clear the support slot on phase six. |
| `88:A745` | `3E 83 82` | encoded | `82:833E` | `88:A744` | Search the player weapon pool at $1228. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:801B

Startup establishes the data bank used by the reviewed record lookups.

```asm
; Source    M   X   Instruction       Interpretation
80:801B   8   8   LDA #$86          ; The two-byte immediate form supplies bank $86.
80:801D   8   8   PHA
80:801E   8   8   PLB               ; Load DB from the stack. Later bank-relative reads assume the normal gameplay bank has been retained or restored.
```

### 80:D439

Player weapons use a third bank-$80 directory, distinct from regular actors and enemy projectiles.

```asm
; Source    M   X   Instruction       Interpretation
80:D439   8   8   REP #$20
80:D43B  16   8   LDA $05
80:D43D  16   8   STA $22           ; Snapshot weapon X.
80:D43F  16   8   LDA $08
80:D441  16   8   STA $24           ; Snapshot weapon Y.
80:D443  16   8   SEP #$20          ; Return to byte A.
80:D445   8   8   LDA #$80
80:D447   8   8   TRB $0E           ; Clear the submission bit.
80:D449   8   8   LDA $0A           ; Read the weapon ID.
80:D44B   8   8   ASL A             ; Double the byte ID.
80:D44C   8   8   TAX
80:D44D   8   8   JMP ($F6A5,X)     ; Weapon $1C indexes the word at $80:F6DD.
```

### 80:D4E9

Enemy projectile dispatcher uses a separate table from regular actors.

```asm
; Source    M   X   Instruction       Interpretation
80:D4E9   8   8   REP #$20
80:D4EB  16   8   LDA $05
80:D4ED  16   8   STA $22           ; Save projectile X.
80:D4EF  16   8   LDA $08
80:D4F1  16   8   STA $24           ; Save projectile Y.
80:D4F3  16   8   SEP #$20          ; Use byte A for the selector.
80:D4F5   8   8   LDA #$80
80:D4F7   8   8   TRB $0E           ; Clear the prior submission bit.
80:D4F9   8   8   LDA $0A           ; Load projectile ID.
80:D4FB   8   8   ASL A             ; Double the selector for the two-byte table.
80:D4FC   8   8   TAX
80:D4FD   8   8   JMP ($F793,X)     ; Selector $16 reads $80:F7BF.
```

### 80:D546

Normal enemy dispatch in bank $80. The outer actor loop supplies byte indices.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Save integer actor X.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24           ; Save integer actor Y.
80:D550  16   8   SEP #$20          ; Return to byte A before reading flags and ID.
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear the previous submission flag.
80:D556   8   8   LDA $0A           ; Read the actor selector.
80:D558   8   8   ASL A             ; Double it to a byte displacement.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Use the word at $F8F3 plus the doubled selector in the current program bank.
```

### 80:F76D

Rescue weapon veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:F76D   8   8   JSL $81A5AC       ; Call the weapon controller.
80:F771   8   8   RTS               ; Return to the weapon loop.
```

### 80:F862

Enemy round veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:F862   8   8   JSL $81B3D9       ; Enter the controller for the passenger round.
80:F866   8   8   RTS               ; Return through the projectile pass.
```

### 80:FAC1

Passenger veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:FAC1   8   8   JSL $83CF70       ; Select the controller used by the packet attached to the placeholder.
80:FAC5   8   8   RTS               ; Return through the actor loop.
```

### 80:FAC6

Support actor veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:FAC6   8   8   JSL $88A382       ; Enter the controller for ID $33.
80:FACA   8   8   RTS               ; Return through the actor loop.
```

### 81:A5AC

The rescue weapon dispatches before its common service.

```asm
; Source    M   X   Instruction       Interpretation
81:A5AC   8   8   LDX $01           ; Read the weapon phase offset.
81:A5AE   8   8   JSR ($A5B6,X)     ; Dispatch through a bank-$81 word. The five words end at $A5C0.
81:A5B1   8   8   JSL $848FCA       ; Run the shared service after the selected phase returns.
81:A5B5   8   8   RTL
```

### 81:A5C0

The rescue weapon initializes with a horizontal speed of five pixels per integration.

```asm
; Source    M   X   Instruction       Interpretation
81:A5C0   8   8   LDA #$02
81:A5C2   8   8   STA $01           ; Enter phase two.
81:A5C4   8   8   STZ $18           ; Clear the local resource byte.
81:A5C6   8   8   LDA $11
81:A5C8   8   8   AND #$0E          ; Extract the source attribute bits 1 through 3.
81:A5CA   8   8   CLC
81:A5CB   8   8   ADC #$02          ; Add two and preserve the result in scratch.
81:A5CD   8   8   STA $0000
81:A5D0   8   8   LDA $11
81:A5D2   8   8   AND #$F1          ; Preserve all other original bits before merging the incremented value.
81:A5D4   8   8   ORA $0000
81:A5D7   8   8   STA $11           ; Write the recombined attribute.
81:A5D9   8   8   STZ $30           ; Clear +$30.
81:A5DB   8   8   LDA #$FF
81:A5DD   8   8   STA $10           ; Initialize +$10 to $FF.
81:A5DF   8   8   REP #$20          ; Widen A for the parameter and velocity words.
81:A5E1  16   8   LDA #$C03A
81:A5E4  16   8   STA $20           ; Store $C03A at +$20.
81:A5E6  16   8   LDA #$AAF3
81:A5E9  16   8   STA $31           ; Store $AAF3 at +$31.
81:A5EB  16   8   LDA #$0500
81:A5EE  16   8   BIT $10           ; Word BIT beginning at +$10 samples bit 6 of +$11 as V.
81:A5F0  16   8   BVS $81:A5F5      ; Set V keeps positive $0500.
81:A5F2  16   8   LDA #$FB00        ; Otherwise select negative $0500.
81:A5F5  16   8   STA $1A           ; Store signed horizontal velocity.
81:A5F7  16   8   STZ $1C           ; Start with zero vertical velocity.
81:A5F9  16   8   SEP #$20          ; Restore byte A.
81:A5FB   8   8   JSL $8280B4       ; Call the submission helper.
81:A5FF   8   8   LDA #$0E
81:A601   8   8   STA $16           ; Select group $0E.
81:A603   8   8   LDA #$00
81:A605   8   8   JSL $848F07       ; Initialize sequence zero.
81:A609   8   8   RTS
```

### 81:B3D9

The enemy round has a different first dispatch. This prefix stops before its targeting call.

```asm
; Source    M   X   Instruction       Interpretation
81:B3D9   8   8   LDX $01           ; Read the enemy projectile phase.
81:B3DB   8   8   BNE $81:B444      ; Any nonzero phase enters the active lifetime check.
81:B3DD   8   8   INC $01           ; Initial phase zero becomes one.
81:B3DF   8   8   STZ $30           ; Clear +$30.
81:B3E1   8   8   LDA $7F8250
81:B3E5   8   8   STA $18           ; Copy the byte from the first resource array.
81:B3E7   8   8   LDA $11
81:B3E9   8   8   AND #$40          ; Retain only the facing bit from the passenger-supplied byte.
81:B3EB   8   8   ORA $7F8350
81:B3EF   8   8   STA $11           ; Merge the second array byte into the projectile attribute.
81:B3F1   8   8   STZ $12           ; Reset +$12 and +$26.
81:B3F3   8   8   STZ $26
81:B3F5   8   8   LDA #$01
81:B3F7   8   8   STA $27           ; Set +$27 to one.
```

### 81:B444

The active enemy round checks lifetime before substate processing.

```asm
; Source    M   X   Instruction       Interpretation
81:B444   8   8   JSL $82806E       ; Test camera bounds on the previous position.
81:B448   8   8   BCC $81:B44E      ; Carry clear selects the active substate.
81:B44A   8   8   JML $8283A3       ; Outside the window tail-transfer to projectile cleanup.
```

### 81:B44E

Active enemy round dispatch.

```asm
; Source    M   X   Instruction       Interpretation
81:B44E   8   8   LDX $02           ; Read the projectile substate.
81:B450   8   8   JSR ($B457,X)     ; Select the bank-$81 handler by byte displacement.
81:B453   8   8   JML $8280B4       ; Tail-call the display helper after it returns.
```

### 82:827D

Both regular actors use the common initializer before their individual overrides.

```asm
; Source    M   X   Instruction       Interpretation
82:827D   8   8   LDA #$02
82:827F   8   8   STA $01           ; Store phase two.
82:8281   8   8   LDA #$03
82:8283   8   8   STA $28           ; Initialize byte +$28 to three.
82:8285   8   8   LDA $0A           ; Read the regular enemy ID.
82:8287   8   8   DEC A             ; Records are one-based.
82:8288   8   8   ASL A             ; Double ID minus one to index pairs at DB:$A5E4.
82:8289   8   8   TAX
82:828A   8   8   LDA $A5E4,X       ; Read the first byte for the selected actor.
82:828D   8   8   STA $16           ; Store the group byte.
82:828F   8   8   LDA $A5E5,X       ; Read the second byte as a resource index.
82:8292   8   8   TAX
82:8293   8   8   LDA $7F8200,X     ; Use that byte to select the first WRAM array entry.
82:8297   8   8   STA $18           ; Save the resulting byte in +$18.
82:8299   8   8   LDA $7F8300,X     ; Use the same index in the second array.
82:829D   8   8   STA $11           ; Save the resulting attribute in +$11.
82:829F   8   8   STZ $30           ; Reset +$30.
82:82A1   8   8   REP #$20          ; Clear the three word fields that start at +$1A, +$1C and +$1E.
82:82A3  16   8   STZ $1A
82:82A5  16   8   STZ $1C
82:82A7  16   8   STZ $1E
82:82A9  16   8   SEP #$20          ; Restore byte A.
82:82AB   8   8   RTL
```

### 82:8321

Regular actor allocator.

```asm
; Source    M   X   Instruction       Interpretation
82:8321   8   8   REP #$30          ; Use 16-bit A and indices.
82:8323  16  16   LDX #$0E68        ; Start at $0E68.
82:8326  16  16   LDA $0000,X       ; Read the entire leading word.
82:8329  16  16   BEQ $82:833B      ; A zero word succeeds.
82:832B  16  16   TXA
82:832C  16  16   CLC
82:832D  16  16   ADC #$0040        ; Advance by $40 bytes.
82:8330  16  16   TAX
82:8331  16  16   CPX #$1228        ; Exclusive end $1228 gives fifteen candidates through $11E8.
82:8334  16  16   BCC $82:8326      ; Continue while below the bound.
82:8336  16  16   SEP #$20          ; Narrow A only.
82:8338   8  16   LDA #$01          ; Return one with Z clear on exhaustion.
82:833A   8  16   RTL
```

### 82:833B

Shared success return for all three allocation loops.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; SEP sets M and Z together while keeping word X.
82:833D   8  16   RTL               ; Return the free address in X without initializing the record.
```

### 82:833E

Player weapon allocator.

```asm
; Source    M   X   Instruction       Interpretation
82:833E   8   8   REP #$30          ; Use word widths.
82:8340  16  16   LDX #$1228        ; Begin at $1228.
82:8343  16  16   LDA $0000,X
82:8346  16  16   BEQ $82:833B      ; A zero leading word takes the shared success return.
82:8348  16  16   TXA
82:8349  16  16   CLC
82:834A  16  16   ADC #$0040        ; Advance by $40.
82:834D  16  16   TAX
82:834E  16  16   CPX #$1428        ; The exclusive limit $1428 gives eight slots through $13E8.
82:8351  16  16   BCC $82:8343      ; Continue below the limit.
82:8353  16  16   SEP #$20          ; Narrow A only.
82:8355   8  16   LDA #$01          ; Failure returns one with Z clear.
82:8357   8  16   RTL
```

### 82:8358

Enemy projectile allocator.

```asm
; Source    M   X   Instruction       Interpretation
82:8358   8   8   REP #$30          ; Use word widths.
82:835A  16  16   LDX #$1428        ; Begin at $1428.
82:835D  16  16   LDA $0000,X
82:8360  16  16   BEQ $82:833B      ; A zero leading word takes the shared success return.
82:8362  16  16   TXA
82:8363  16  16   CLC
82:8364  16  16   ADC #$0040        ; Advance by $40.
82:8367  16  16   TAX
82:8368  16  16   CPX #$1628        ; The exclusive limit $1628 gives eight slots through $15E8.
82:836B  16  16   BCC $82:835D      ; Continue below the limit.
82:836D  16  16   SEP #$20          ; Narrow A only.
82:836F   8  16   LDA #$01          ; Failure returns one with Z clear.
82:8371   8  16   RTL
```

### 82:8398

Direct entry into shared cleanup without a linked-address operation.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20          ; Widen A.
82:839A  16   8   STZ $00           ; Clear status and phase.
82:839C  16   8   STZ $02           ; Clear the action and step bytes.
82:839E  16   8   STZ $0E           ; Clear +$0E and +$0F only. Coordinates remain in the retired slot.
82:83A0  16   8   SEP #$20          ; Restore byte A.
82:83A2   8   8   RTL
```

### 83:86F1

Commit passenger action.

```asm
; Source    M   X   Instruction       Interpretation
83:86F1   8   8   STA $02           ; Store the requested action.
83:86F3   8   8   STZ $03           ; Reset its local step to zero.
83:86F5   8   8   RTS
```

### 83:CF70

Passenger phase selection.

```asm
; Source    M   X   Instruction       Interpretation
83:CF70   8   8   LDX $01           ; Read a byte offset from the passenger direct page.
83:CF72   8   8   JMP ($CF75,X)     ; Dispatch through bank $83. The three phase words precede the first handler.
```

### 83:CF7B

Actor $32 initialization follows the common setup with passenger-specific values.

```asm
; Source    M   X   Instruction       Interpretation
83:CF7B   8   8   JSL $82827D       ; Select group $52 and resource index $49 from the pair at $86:A646.
83:CF7F   8   8   LDA #$04
83:CF81   8   8   STA $12           ; Set +$12 to four.
83:CF83   8   8   STZ $33           ; Start with facing zero.
83:CF85   8   8   STZ $2F           ; Clear airborne state.
83:CF87   8   8   LDA #$02
83:CF89   8   8   STA $26           ; Set +$26 to two.
83:CF8B   8   8   LDA #$7F
83:CF8D   8   8   STA $27           ; Initialize +$27 and +$3B to $7F.
83:CF8F   8   8   STA $3B
83:CF91   8   8   LDA #$03
83:CF93   8   8   STA $28           ; Set +$28 to three.
83:CF95   8   8   STZ $10           ; Clear +$10 and +$32.
83:CF97   8   8   STZ $32
83:CF99   8   8   REP #$20          ; Widen A for the parameter and movement words.
83:CF9B  16   8   LDA #$CF3B
83:CF9E  16   8   STA $20           ; Store $CF3B in the actor record.
83:CFA0  16   8   STZ $36           ; Reset both words at +$36 and +$38.
83:CFA2  16   8   STZ $38
83:CFA4  16   8   LDA #$0040
83:CFA7  16   8   STA $1E           ; Set +$1E to $0040.
83:CFA9  16   8   SEP #$20          ; Return to byte A before exiting.
83:CFAB   8   8   RTL
```

### 83:CFAC

Start of the active phase through action dispatch.

```asm
; Source    M   X   Instruction       Interpretation
83:CFAC   8   8   LDA $7F8349       ; Read the active resource attribute at $7F:8349.
83:CFB0   8   8   ORA $33
83:CFB2   8   8   STA $11           ; Combine it with the passenger facing byte.
83:CFB4   8   8   LDX $02           ; Use the action directly as a byte displacement.
83:CFB6   8   8   JSR ($D03C,X)     ; The terminal stun and rescue paths select distinct handlers. The subsequent hit pass lies outside these actions.
```

### 83:D3C5

Action $18 selects a retreat substep.

```asm
; Source    M   X   Instruction       Interpretation
83:D3C5   8   8   LDX $03           ; Read the byte substep.
83:D3C7   8   8   JMP ($D3CA,X)     ; Use the three consecutive words for steps zero, two and four.
```

### 83:D3D0

Start the retreat. Horizontal motion uses one random test and the facing bit.

```asm
; Source    M   X   Instruction       Interpretation
83:D3D0   8   8   LDA #$02
83:D3D2   8   8   STA $03           ; Select step two.
83:D3D4   8   8   STA $2F           ; Store two in the airborne byte as well.
83:D3D6   8   8   REP #$30          ; Use 16-bit A and indices for random testing and velocities.
83:D3D8  16  16   LDX #$0000        ; Default horizontal velocity to zero.
83:D3DB  16  16   JSL $849086       ; The generator preserves X and restores both widths.
83:D3DF  16  16   BIT #$0007
83:D3E2  16  16   BEQ $83:D3EE      ; If the low three result bits are zero, retain zero horizontal speed.
83:D3E4  16  16   LDX #$0178        ; Otherwise start at positive 376 subpixels.
83:D3E7  16  16   BIT $32           ; With word A, BIT at +$32 puts bit 6 of +$33 in V.
83:D3E9  16  16   BVC $83:D3EE      ; Clear facing bit retains positive speed.
83:D3EB  16  16   LDX #$FE88        ; Set facing bit gives -376 subpixels.
83:D3EE  16  16   STX $1A           ; Save the horizontal word.
83:D3F0  16  16   LDA #$0553
83:D3F3  16  16   STA $1C           ; Save upward speed $0553, or 1363 subpixels.
83:D3F5  16  16   SEP #$30          ; Restore byte widths.
83:D3F7   8   8   LDA #$03
83:D3F9   8   8   JSL $848F07       ; Initialize sequence three.
83:D3FD   8   8   RTS
```

### 83:D3FE

Landing commits the next substep before the shared movement call.

```asm
; Source    M   X   Instruction       Interpretation
83:D3FE   8   8   LDA $2B
83:D400   8   8   BIT #$04          ; Test contact bit 2.
83:D402   8   8   BEQ $83:D410      ; Without it, skip the landing transition.
83:D404   8   8   LDA #$04
83:D406   8   8   STA $03           ; Select step four.
83:D408   8   8   STZ $2F           ; Clear the airborne byte.
83:D40A   8   8   LDA #$0F
83:D40C   8   8   JSL $848F07       ; Select sequence $0F.
83:D410   8   8   JSL $828174       ; The movement call runs even on the contact update.
83:D414   8   8   RTS
```

### 83:D415

The terminal flag is sampled before advancing the sequence.

```asm
; Source    M   X   Instruction       Interpretation
83:D415   8   8   LDA $0F
83:D417   8   8   BPL $83:D421      ; Bit 7 clear goes to the animation tick only.
83:D419   8   8   JSR $D725         ; Request a single enemy round.
83:D41C   8   8   LDA #$04          ; Select action four without testing allocation success.
83:D41E   8   8   JMP $86F1         ; The setter resets +$03 on both success and exhaustion.
```

### 83:D421

Nonterminal firing pose.

```asm
; Source    M   X   Instruction       Interpretation
83:D421   8   8   JSL $848EEA       ; Tick the animation and return without testing its new flags until another dispatch.
83:D425   8   8   RTS
```

### 83:D426

Capture action $1A has six substep words.

```asm
; Source    M   X   Instruction       Interpretation
83:D426   8   8   LDX $03           ; Read the substep byte.
83:D428   8   8   JMP ($D42B,X)     ; Indirect jump in bank $83. Offsets $00 through $0A are used in steps of two.
```

### 83:D437

Initialize capture relative to the player.

```asm
; Source    M   X   Instruction       Interpretation
83:D437   8   8   LDA #$02
83:D439   8   8   STA $03           ; Enter step two.
83:D43B   8   8   REP #$31          ; Widen both registers and clear carry.
83:D43D  16  16   LDA $0BAD
83:D440  16  16   ADC #$FF80        ; Subtract 128 from player X.
83:D443  16  16   STA $1E5E         ; Write the same left scroll to both horizontal limits.
83:D446  16  16   STA $1E60         ; The second limit fixes the requested range to a point.
83:D449  16  16   LDX #$0178
83:D44C  16  16   LDA $0BAD
83:D44F  16  16   CLC
83:D450  16  16   ADC #$0020        ; Form player X plus 32.
83:D453  16  16   CMP $05
83:D455  16  16   BCS $83:D45A      ; If this target is at or right of the passenger retain +376.
83:D457  16  16   LDX #$FE88        ; Otherwise choose -376.
83:D45A  16  16   STX $1A           ; Write the horizontal speed word.
83:D45C  16  16   SEP #$30          ; Restore byte widths.
83:D45E   8   8   LDA #$78
83:D460   8   8   STA $34           ; Set the wait to 120 updates.
83:D462   8   8   LDA #$02
83:D464   8   8   JSL $848F07       ; Select sequence two.
83:D468   8   8   RTS
```

### 83:D469

At wait expiry recompute facing from the current target.

```asm
; Source    M   X   Instruction       Interpretation
83:D469   8   8   DEC $34           ; Decrement the wait byte.
83:D46B   8   8   BNE $83:D48B      ; Nonzero returns without moving.
83:D46D   8   8   LDA #$04
83:D46F   8   8   STA $03           ; Enter step four.
83:D471   8   8   REP #$21          ; Widen A while X remains a byte.
83:D473  16   8   LDX #$40
83:D475  16   8   LDA $0BAD
83:D478  16   8   ADC #$0020
83:D47B  16   8   CMP $05
83:D47D  16   8   BCS $83:D481      ; Target at or right of the passenger keeps $40, otherwise use zero.
83:D47F  16   8   LDX #$00
83:D481  16   8   STX $33           ; Write facing independently of the previously selected speed.
83:D483  16   8   SEP #$20
83:D485   8   8   LDA #$00
83:D487   8   8   JSL $848F07       ; Select sequence zero.
83:D48B   8   8   RTS
```

### 83:D48C

The approach accepts a sixteen-pixel horizontal interval.

```asm
; Source    M   X   Instruction       Interpretation
83:D48C   8   8   REP #$21
83:D48E  16   8   LDA $0BAD
83:D491  16   8   ADC #$0020        ; Compute the target at player X plus 32.
83:D494  16   8   SEC
83:D495  16   8   SBC $05           ; Subtract passenger X.
83:D497  16   8   CLC
83:D498  16   8   ADC #$0008        ; Bias by eight.
83:D49B  16   8   CMP #$0010
83:D49E  16   8   SEP #$20
83:D4A0   8   8   BCS $83:D4B3      ; Unsigned values at least sixteen keep approaching. Accepted target minus passenger X is -8 through +7.
83:D4A2   8   8   STZ $33           ; Clear facing on entry to the capture pose.
83:D4A4   8   8   LDA #$06
83:D4A6   8   8   STA $03           ; Select step six.
83:D4A8   8   8   LDA #$02
83:D4AA   8   8   STA $12           ; Write two to +$12.
83:D4AC   8   8   LDA #$14
83:D4AE   8   8   JSL $848F07       ; Select sequence $14.
83:D4B2   8   8   RTS
```

### 83:D4B3

Continue advancing while outside the accepted interval.

```asm
; Source    M   X   Instruction       Interpretation
83:D4B3   8   8   JSL $82823E       ; Integrate X.
83:D4B7   8   8   JSL $848EEA       ; Advance the animation.
83:D4BB   8   8   LDA $0F
83:D4BD   8   8   AND #$03
83:D4BF   8   8   BEQ $83:D4C7      ; Zero low marker bits skip the optional command.
83:D4C1   8   8   ORA #$38
83:D4C3   8   8   JSL $8088A2       ; Submit the marker-dependent command.
83:D4C7   8   8   RTS
```

### 83:D4C8

Capture tests the newly advanced flags, in contrast to the earlier stun action.

```asm
; Source    M   X   Instruction       Interpretation
83:D4C8   8   8   JSL $848EEA       ; Advance the animation first.
83:D4CC   8   8   BIT $0F           ; Byte BIT takes N and V from the flag byte.
83:D4CE   8   8   BPL $83:D4FC      ; A clear terminal bit selects the attachment check.
83:D4D0   8   8   LDA #$08
83:D4D2   8   8   STA $03           ; Commit step eight before opening dialogue.
83:D4D4   8   8   LDY #$02
83:D4D6   8   8   LDA #$F6
83:D4D8   8   8   JSL $80887F       ; Call the supporting command service.
83:D4DC   8   8   LDA #$80
83:D4DE   8   8   STA $0000         ; Start a five-byte argument set stored at even scratch offsets.
83:D4E1   8   8   LDA #$48
83:D4E3   8   8   STA $0002
83:D4E6   8   8   LDA #$58
83:D4E8   8   8   STA $0004
83:D4EB   8   8   LDA #$28
83:D4ED   8   8   STA $0006
83:D4F0   8   8   LDA #$01
83:D4F2   8   8   STA $0008         ; The final parameter is one.
83:D4F5   8   8   JSL $83F74A       ; Request the dialogue service.
83:D4F9   8   8   JMP $D846         ; Tail-call the separate actor $3C request.
```

### 83:D4FC

Nonterminal pose may attach the player.

```asm
; Source    M   X   Instruction       Interpretation
83:D4FC   8   8   BVC $83:D505      ; V still reflects bit 6 of +$0F. Clear skips attachment.
83:D4FE   8   8   JSL $84A061       ; Call the player-state helper.
83:D502   8   8   JSR $D760         ; Apply the indexed position offsets.
83:D505   8   8   RTS
```

### 83:D506

Step eight waits for the dialogue sign bit. Step ten reuses the final return.

```asm
; Source    M   X   Instruction       Interpretation
83:D506   8   8   LDA $1F2C
83:D509   8   8   BMI $83:D512      ; Remain in step eight while bit 7 of $1F2C is set.
83:D50B   8   8   LDA #$0A
83:D50D   8   8   STA $03           ; Select the passive step $0A before requesting the supporting actor.
83:D50F   8   8   JSR $D78A         ; Make one allocation attempt. No success test follows.
83:D512   8   8   RTS               ; Return directly on the next step $0A dispatch.
```

### 83:D6E3

Phase four cleanup.

```asm
; Source    M   X   Instruction       Interpretation
83:D6E3   8   8   JML $828398       ; Tail-transfer to the local slot clear routine.
```

### 83:D716

Shared action-selection suffix. The incoming X is the previously selected action.

```asm
; Source    M   X   Instruction       Interpretation
83:D716   8   8   LDA $0BCF         ; Read the player health byte.
83:D719   8   8   AND #$7F          ; Ignore the top bit.
83:D71B   8   8   CMP #$04
83:D71D   8   8   BCS $83:D721      ; Four or more preserves the proposed action.
83:D71F   8   8   LDX #$18          ; Health below four substitutes action $18.
83:D721   8   8   TXA
83:D722   8   8   JMP $86F1         ; Commit the action and reset its substep.
```

### 83:D725

Enemy projectile request.

```asm
; Source    M   X   Instruction       Interpretation
83:D725   8   8   JSL $828358       ; Scan eight slots. Both outcomes leave byte A, word X and a result in Z.
```

### 83:D729

On success write only the projectile status, ID, facing and integer coordinates.

```asm
; Source    M   X   Instruction       Interpretation
83:D729   8  16   BNE $83:D752      ; Z clear skips all writes on exhaustion.
83:D72B   8  16   INC $0000,X       ; Claim the zero leading byte.
83:D72E   8  16   LDA #$16
83:D730   8  16   STA $000A,X       ; Set projectile selector $16.
83:D733   8  16   LDA $33
83:D735   8  16   STA $0011,X       ; Pass the facing byte from parent +$33.
83:D738   8  16   REP #$21          ; Use 16-bit A and clear carry.
83:D73A  16  16   LDA #$0016
83:D73D  16  16   BIT $32           ; Word BIT reads bit 6 of +$33 into V.
83:D73F  16  16   BVS $83:D744      ; Set V keeps +22 pixels.
83:D741  16  16   LDA #$FFEA        ; Otherwise use -22 pixels.
83:D744  16  16   ADC $05           ; Add the signed offset to the parent X word.
83:D746  16  16   STA $0005,X       ; Write child integer X without touching fraction +$04.
83:D749  16  16   LDA $08
83:D74B  16  16   CLC
83:D74C  16  16   ADC #$FFE2        ; Add -30 pixels to the parent Y word.
83:D74F  16  16   STA $0008,X       ; Write child integer Y without touching fraction +$07.
```

### 83:D752

Return from the projectile attempt. The success path has word A, failure has byte A.

```asm
; Source    M   X   Instruction       Interpretation
83:D752  16  16   SEP #$30          ; Normalize both widths before returning to the unconditional action change.
83:D754   8   8   RTS
```

### 83:D760

Use the low two marker bits as a byte offset, without doubling them.

```asm
; Source    M   X   Instruction       Interpretation
83:D760   8   8   REP #$21          ; Widen A and clear carry.
83:D762  16   8   LDA $0F
83:D764  16   8   AND #$0003        ; Limit the offset to zero through three.
83:D767  16   8   TAX
83:D768  16   8   LDA $D016,X       ; Load the horizontal magnitude from DB:$D016 + X.
83:D76B  16   8   AND #$00FF        ; Keep only its low byte.
83:D76E  16   8   BIT $32
83:D770  16   8   BVS $83:D776      ; Test bit 6 of parent +$33 through word BIT. A set bit retains positive X.
83:D772  16   8   EOR #$FFFF
83:D775  16   8   INC A             ; Complete negation for the opposite facing.
83:D776  16   8   ADC $05
83:D778  16   8   STA $0BAD         ; Write player integer X.
83:D77B  16   8   LDA $D017,X       ; Take the next byte for Y.
83:D77E  16   8   AND #$00FF
83:D781  16   8   CLC               ; Clear carry before adding the vertical magnitude.
83:D782  16   8   ADC $08
83:D784  16   8   STA $0BB0         ; Write player integer Y, retaining both fractions.
83:D787  16   8   SEP #$20
83:D789   8   8   RTS
```

### 83:D78A

Support actor request.

```asm
; Source    M   X   Instruction       Interpretation
83:D78A   8   8   JSL $828321       ; Search the regular actor pool, returning 16-bit X.
```

### 83:D78E

On success publish the support actor off the left edge.

```asm
; Source    M   X   Instruction       Interpretation
83:D78E   8  16   BNE $83:D7A9      ; On exhaustion skip every child write.
83:D790   8  16   INC $0000,X       ; Mark the slot active.
83:D793   8  16   LDA #$33
83:D795   8  16   STA $000A,X       ; Set ID $33 independently of the passenger facing byte at the same numeric offset.
83:D798   8  16   REP #$21          ; Widen A and clear carry.
83:D79A  16  16   LDA $1E4D         ; Read the actual camera left.
83:D79D  16  16   ADC #$FFD0        ; Add -48 modulo 65536.
83:D7A0  16  16   STA $0005,X       ; Write integer X.
83:D7A3  16  16   LDA #$01AF
83:D7A6  16  16   STA $0008,X       ; Write the constant integer Y of 431. Neither coordinate fraction nor a parent link is written.
```

### 83:D7A9

Support return merges word A on success and byte A on failure.

```asm
; Source    M   X   Instruction       Interpretation
83:D7A9  16  16   SEP #$30          ; Restore both widths with SEP before the caller returns.
83:D7AB   8   8   RTS
```

### 83:D846

Dialogue entry issues a distinct regular actor allocation.

```asm
; Source    M   X   Instruction       Interpretation
83:D846   8   8   JSL $828321       ; Search the regular pool. Both outcomes return word X.
```

### 83:D84A

Issue object $3C with subtype one at the start of the dialogue wait.

```asm
; Source    M   X   Instruction       Interpretation
83:D84A   8  16   BNE $83:D859      ; Failure skips the writes.
83:D84C   8  16   INC $0000,X       ; Claim the slot.
83:D84F   8  16   LDA #$3C
83:D851   8  16   STA $000A,X       ; Write ID $3C.
83:D854   8  16   LDA #$01
83:D856   8  16   STA $000B,X       ; Set its subtype to one.
83:D859   8  16   SEP #$10          ; Restore byte indices.
83:D85B   8   8   RTS
```

### 84:A061

A passenger grip marker changes the player state before the coordinate writes.

```asm
; Source    M   X   Instruction       Interpretation
84:A061   8   8   LDA #$30
84:A063   8   8   STA $0BAA         ; Select player state $30.
84:A066   8   8   STZ $0BAB         ; Clear the player substate.
84:A069   8   8   STA $0BD8         ; Mirror the state in $0BD8.
84:A06C   8   8   STA $0C16         ; Also publish it to $0C16.
84:A06F   8   8   RTL
```

### 84:A070

Support completion can request a separate player state.

```asm
; Source    M   X   Instruction       Interpretation
84:A070   8   8   LDA #$32
84:A072   8   8   STA $0BAA         ; Select player state $32.
84:A075   8   8   STZ $0BAB         ; Clear its substate.
84:A078   8   8   STA $0C16         ; Mirror state $32 in $0C16.
84:A07B   8   8   RTL
```

### 88:A382

Support actor phase dispatch and shared tail.

```asm
; Source    M   X   Instruction       Interpretation
88:A382   8   8   LDX $01           ; Load the phase byte from the support slot.
88:A384   8   8   JSR ($A394,X)     ; Use a word at $88:A394 plus the phase. Four words precede the first state.
88:A387   8   8   JSL $848FCA       ; Every returning phase rejoins this service, including the two cleanup phases.
88:A38B   8   8   LDA $11
88:A38D   8   8   AND #$3F          ; Clear the upper two attribute bits.
88:A38F   8   8   ORA $33           ; Merge the current facing byte.
88:A391   8   8   STA $11           ; Write the resulting actor attribute.
88:A393   8   8   RTL
```

### 88:A39C

Actor $33 initializes a distinct resource pair and tests a stage-specific alternate route.

```asm
; Source    M   X   Instruction       Interpretation
88:A39C   8   8   JSL $82827D       ; Common setup writes phase two and selects the pair $53, $51 at $86:A648.
88:A3A0   8   8   LDA #$51
88:A3A2   8   8   STA $10           ; Set +$10 to $51.
88:A3A4   8   8   STZ $18           ; Clear the inherited +$18 byte.
88:A3A6   8   8   LDA #$04
88:A3A8   8   8   STA $12           ; Set +$12 to four.
88:A3AA   8   8   LDA #$40
88:A3AC   8   8   STA $33           ; Initialize facing to $40.
88:A3AE   8   8   STZ $2F           ; Reset +$2F.
88:A3B0   8   8   LDA #$7F
88:A3B2   8   8   STA $27           ; Set +$27 to $7F.
88:A3B4   8   8   STZ $3B           ; Clear +$3B and +$17.
88:A3B6   8   8   STZ $17
88:A3B8   8   8   REP #$20          ; Widen A for word setup.
88:A3BA  16   8   LDA #$D01A
88:A3BD  16   8   STA $20           ; Store the parameter $D01A.
88:A3BF  16   8   LDA #$A96E
88:A3C2  16   8   STA $31           ; Initialize the word at +$31 to $A96E.
88:A3C4  16   8   LDA #$0040
88:A3C7  16   8   STA $1E           ; Set +$1E to $0040.
88:A3C9  16   8   SEP #$20          ; Restore byte A.
88:A3CB   8   8   LDA $1F7A
88:A3CE   8   8   CMP #$09
88:A3D0   8   8   BNE $88:A3EC      ; Stage indices other than nine return with phase two and no explicit action write here.
88:A3D2   8   8   LDA $00D3
88:A3D5   8   8   CMP #$0A
88:A3D7   8   8   BEQ $88:A3E8      ; On stage nine, $00D3 equal to $0A selects action $0C without testing or setting the latch.
88:A3D9   8   8   LDA $1F7C
88:A3DC   8   8   BPL $88:A3E3      ; A clear bit 7 takes the latch-setting path.
88:A3DE   8   8   LDA #$04
88:A3E0   8   8   STA $01           ; If bit 7 was already set and $00D3 differed from $0A, select phase four for cleanup on a later dispatch.
88:A3E2   8   8   RTS
```

### 88:A3E3

Stage-nine latch path and shared initialization return.

```asm
; Source    M   X   Instruction       Interpretation
88:A3E3   8   8   LDA #$80
88:A3E5   8   8   TSB $1F7C         ; Set only bit 7 of $1F7C.
88:A3E8   8   8   LDA #$0C          ; The direct $00D3 match also enters here.
88:A3EA   8   8   STA $02           ; Select support action $0C.
88:A3EC   8   8   RTS               ; Return to the shared actor tail.
```

### 88:A3ED

Support phase two dispatches by action.

```asm
; Source    M   X   Instruction       Interpretation
88:A3ED   8   8   LDX $02           ; Read the support action byte.
88:A3EF   8   8   JSR ($A3FB,X)     ; Use the eight words from $88:A3FB through $88:A40A. The paths below cover action zero and entry to $0C.
88:A3F2   8   8   JSL $8280B4       ; Submit the support actor after its action.
88:A3F6   8   8   JSL $8491BE       ; Run the common post-action service before returning.
88:A3FA   8   8   RTS
```

### 88:A51C

Alternate action $0C has a nested step table.

```asm
; Source    M   X   Instruction       Interpretation
88:A51C   8   8   LDX $03           ; Read the alternate step byte.
88:A51E   8   8   JMP ($A521,X)     ; Step zero enters $88:A527. Later alternate steps are outside the rescue trace.
```

### 88:A527

Stage-nine alternate entry with a zero step.

```asm
; Source    M   X   Instruction       Interpretation
88:A527   8   8   LDA #$02
88:A529   8   8   STA $03           ; Advance to step two.
88:A52B   8   8   REP #$20          ; Use word A for the movement and coordinate writes.
88:A52D  16   8   LDA #$F800
88:A530  16   8   STA $1C           ; Set the vertical word to signed $F800, or -2048.
88:A532  16   8   LDA #$0060
88:A535  16   8   STA $0BAD         ; Set the player integer X to 96 pixels.
88:A538  16   8   SEP #$20          ; Restore byte A.
88:A53A   8   8   STZ $33           ; Clear the actor facing byte.
88:A53C   8   8   LDA #$0E
88:A53E   8   8   JSL $848F07       ; Select sequence $0E.
88:A542   8   8   RTS
```

### 88:A567

Support charge state samples flags before the animation tick.

```asm
; Source    M   X   Instruction       Interpretation
88:A567   8   8   LDX $03
88:A569   8   8   BNE $88:A573      ; A nonzero step skips sequence initialization.
88:A56B   8   8   INC $03           ; Set the initial step to one.
88:A56D   8   8   LDA #$03
88:A56F   8   8   JSL $848F07       ; Start sequence three.
88:A573   8   8   LDA $0F
88:A575   8   8   LSR A
88:A576   8   8   BCC $88:A57E      ; The low flag bit gates an optional command.
88:A578   8   8   LDA #$03
88:A57A   8   8   JSL $8088A2       ; Call the command service.
88:A57E   8   8   BIT $0F           ; Load N and V from the current animation flags.
88:A580   8   8   BPL $88:A598      ; A clear terminal bit permits the separate shot-marker test.
88:A582   8   8   LDA #$01
88:A584   8   8   TRB $3B           ; At the terminal record clear bit zero of +$3B.
88:A586   8   8   BIT $3B           ; Sample bit 6 of +$3B, independent of the earlier animation marker.
88:A588   8   8   BVC $88:A593      ; If clear select action $0A.
88:A58A   8   8   JSL $84A070       ; Invoke the player service on the bit-set path.
88:A58E   8   8   LDA #$06
88:A590   8   8   JMP $A78E         ; Select action six and reset its step.
```

### 88:A593

Other charge completion path.

```asm
; Source    M   X   Instruction       Interpretation
88:A593   8   8   LDA #$0A
88:A595   8   8   JMP $A78E         ; Select action $0A and reset its step when bit 6 of +$3B is clear.
```

### 88:A598

Only a nonterminal record with flag bit 6 set requests the support shot.

```asm
; Source    M   X   Instruction       Interpretation
88:A598   8   8   BVC $88:A5A7      ; V comes from BIT +$0F. Clear skips the request.
88:A59A   8   8   LDA #$01
88:A59C   8   8   TSB $3B           ; Set bit zero of support +$3B before testing weapon capacity.
88:A59E   8   8   LDA #$02
88:A5A0   8   8   JSL $8088A2       ; Invoke the control service.
88:A5A4   8   8   JSR $A744         ; Attempt one player weapon allocation for this marker.
88:A5A7   8   8   JSL $848EEA       ; Advance the sequence whether capacity was available or not.
88:A5AB   8   8   RTS
```

### 88:A73A

Support phase four retirement.

```asm
; Source    M   X   Instruction       Interpretation
88:A73A   8   8   JSL $828398       ; Clear slot words through the common routine. The local RTS rejoins the support tail.
88:A73E   8   8   RTS
```

### 88:A73F

Support phase six retirement.

```asm
; Source    M   X   Instruction       Interpretation
88:A73F   8   8   JSL $828398       ; Call the same slot clear from a separate entry.
88:A743   8   8   RTS
```

### 88:A744

Support shot uses the player weapon pool.

```asm
; Source    M   X   Instruction       Interpretation
88:A744   8   8   JSL $82833E       ; The scan returns byte A and word X on both outcomes.
```

### 88:A748

A successful rescue shot carries an explicit link to the support actor.

```asm
; Source    M   X   Instruction       Interpretation
88:A748   8  16   BNE $88:A775      ; Z clear skips all weapon writes.
88:A74A   8  16   INC $0000,X       ; Increment status to one.
88:A74D   8  16   LDA #$1C
88:A74F   8  16   STA $000A,X       ; Write weapon ID $1C.
88:A752   8  16   LDA $11
88:A754   8  16   STA $0011,X       ; Copy the full attribute from +$11, unlike the passenger shot that copies +$33.
88:A757   8  16   REP #$21          ; Widen A and clear carry.
88:A759  16  16   LDA #$0016
88:A75C  16  16   BIT $32           ; Word BIT samples bit 6 of support +$33 as V.
88:A75E  16  16   BVS $88:A763      ; A set bit retains positive 22 pixels.
88:A760  16  16   LDA #$FFEA        ; A clear bit uses negative 22 pixels.
88:A763  16  16   ADC $05
88:A765  16  16   STA $0005,X       ; Write the horizontal pixel word after adding support X.
88:A768  16  16   LDA $08
88:A76A  16  16   CLC
88:A76B  16  16   ADC #$FFFD        ; Subtract three from support Y.
88:A76E  16  16   STA $0008,X       ; Write the vertical pixel word.
88:A771  16  16   TDC               ; Copy the current 16-bit direct page into A.
88:A772  16  16   STA $000C,X       ; Store the support record address in the weapon at +$0C.
```

### 88:A775

Successful requests reach this instruction with word A and failures with byte A.

```asm
; Source    M   X   Instruction       Interpretation
88:A775  16  16   SEP #$30          ; Restore byte widths on both exits.
88:A777   8   8   RTS
```

### 88:A78E

Set the next support action.

```asm
; Source    M   X   Instruction       Interpretation
88:A78E   8   8   STA $02           ; Write the next selector.
88:A790   8   8   STZ $03           ; Clear its substep.
88:A792   8   8   RTS
```

## Sources

- `docs/enemies/native/review/X1-ScrapRobo.md`
- `XSharp.Tests/X1ScrapRoboReviewTests.cs`
- `XSharp.Enemies.X1/Enemies/Functional/ScrapRobo.cs`
- `XSharp.Enemies.X1/Enemies/Functional/IntroArmorCombat.cs`
- `XSharp.Enemies.X1/Enemies/Functional/IntroArmorEncounter.cs`
- `XSharp.Enemies.X1/Enemies/Functional/IntroRescue.cs`
- `XSharp.Enemies.X1/Enemies/Functional/IntroRescueMotion.cs`
- `docs/parity/x1-intro/rescue-shot.md`
- `docs/parity/x1-intro/vile-poses.md`
- `tools/parity/x1_vile_poses.py`
- `docs/parity/x1-intro/README.md`

## Open questions

- There is no confirmed independent ScrapRobo parent, placement or native controller in this trace. X1ScrapRoboReviewTests checks the generic placeholder and the absence of child bindings. The dormant patrol and beam settings do not identify the two request routines.
- The local failure policy differs. Native actor $32 commits step $0A before asking for actor $33 and returns without a retry on exhaustion. IntroRescue.cs calls Kill() on the carrier when TryReserveUntilDeath for the ally fails, before constructing IntroRescueMotion. The effect of later systems on either outcome has not been tested.
- This is a static ROM and C# comparison. The existing intro captures do not establish full-pool behavior, all actor transitions or other revisions.
- The enemy round is traced through the start of initialization and its active dispatch, not its targeting math or attachment controller. The support actor review stops after the charge and alternate-route entry. The stage-nine branch does not establish how that actor was created on that stage.
