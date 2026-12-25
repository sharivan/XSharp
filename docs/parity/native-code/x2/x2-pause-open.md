# X2 — Pause opening, cursor routing and deferred equipment changes

X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. Start admission resets three dispatch bytes. Two separate opening handlers prepare the page and finish its fade before active input. The logical cursor uses even byte offsets, with distinct weapon, reserve and Exit routing. The preview can change immediately while a previous window is published. On close, any different cursor triggers a filtered slot cleanup before the weapon-range check. Closing from a reserve therefore preserves the equipped weapon but can still clear slot fields. A separate evaluation of the decoded direction rules matched all 288 rows of the local X2 navigation CSV using the fixture inventory definitions. The 430-byte navigation span also matches the recorded SHA-256.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Pause direct page $1ED8 | +$01 | 1 | Phase offsets 0 opening, 2 active and 4 close. | `00:C0A6`, `00:C0B8`, `00:C17A`, `00:C1B1` |
| Pause direct page $1ED8 | +$02 | 1 | Opening index 0 or 2. During active input the same field selects weapons 0, reserves 2 or Exit 4. | `00:C0A9`, `00:C0C8`, `00:C166`, `00:C17C`, `00:C191`, `00:C1B4`, `00:C22D`, `00:C280`, `00:C324` |
| Pause direct page $1ED8 | +$03 | 1 | Reserve substate. Zero handles navigation and two continues a transfer. | `00:C0AC`, `00:C17E`, `00:C23A`, `00:C2C8`, `00:C2FE` |
| Pause direct page $1ED8 | +$05 | 2 | Saved integer camera X. | `00:C0E6` |
| Pause direct page $1ED8 | +$08 | 2 | Saved integer camera Y. | `00:C0EB` |
| Pause direct page $1ED8 | +$0A | 1 | Even cursor offsets $00..14 for weapons, $16..1C for reserves and $1E for Exit. Divide by two for the managed cursor. | `00:C11D`, `00:C1BF`, `00:C1F6`, `00:C22B`, `00:C24C`, `00:C295`, `00:C30A`, `00:C698`, `00:CB81` |
| Pause direct page $1ED8 | +$27 | 1 | Exit marker cleared together with +$28, then incremented only on accepted Exit. | `00:C0E1`, `00:C19C` |
| Pause direct page $1ED8 | +$28 | 1 | Saved weapon row for a horizontal return. Distinct from the entry weapon and from +$28 of the filtered slots. | `00:C0E1`, `00:C214`, `00:C225`, `00:C269`, `00:C308` |
| Pause direct page $1ED8 | +$2A | 1 | Two-update reserve countdown. | `00:C2C2`, `00:C2CB`, `00:C2D1` |
| Pause direct page $1ED8 | +$2B | 1 | Remaining transfer ticks, doubled only for a full reserve. | `00:C2BE`, `00:C2E5`, `00:C2F5` |
| Pause direct page $1ED8 | +$2C | 1 | Source tank index 0..3. | `00:C2B5`, `00:C2F0` |
| Pause direct page $1ED8 | +$2D | 1 | Full-reserve latch that selects alternate debits. | `00:C2AC`, `00:C2BB`, `00:C2E7` |
| Pause direct page $1ED8 | +$2E | 1 | Window buffer selector toggled after publishing and rebuilding. | `00:C123`, `00:C65C`, `00:C692` |
| Pause direct page $1ED8 | +$34 | 1 | Nonzero suppresses the active Start branch during transfer. | `00:C121`, `00:C186`, `00:C2C4`, `00:C2FC` |
| Pause direct page $1ED8 | +$35 | 1 | Weapon offset on admission, independent of later cursor motion. | `00:C11F`, `00:CBAA` |
| Low WRAM | $1F4F | 1 | Opening lock. Nonzero rejects the request. | `00:9F3E` |
| Low WRAM | $0A56 | 1 | Bit 0 inhibits opening. | `00:9F43`, `00:9F46` |
| Low WRAM | $09FF | 1 | HP byte. Opening and transfer admission mask off bit 7. | `00:9F49`, `00:C2A2`, `00:C2D9` |
| Low WRAM | $0A13 | 1 | Mapped rising edges, high byte. Right 1, Left 2, Down 4, Up 8, Start $10 and reserve use $40. | `00:9F50`, `00:C18A`, `00:C1C1`, `00:C253`, `00:C301` |
| Low WRAM | $0A0B | 1 | Equipped weapon offset read for opening and written only after the close-time range test in this path. | `00:C11A`, `00:C426`, `00:CB7E`, `00:CB8E`, `00:CBC8` |
| Low WRAM | $1F37 | 1 | Pause routing byte. Bit 6 is added on equipment change. | `00:9F6C`, `00:CBC3` |
| Low WRAM | $1FAD | 1 | Stage byte. Only 1..8 qualify for Exit. | `00:C3F9`, `00:C622` |
| Low WRAM | $1FAE | 1 | Stage variant, consulted for stage five. | `00:C62F` |
| Low WRAM | $1FB6 + tank | 1 | Four bytes. Bit 7 marks ownership and bits 0..4 give energy. | `00:C20F`, `00:C28B`, `00:C2AE`, `00:C314` |
| Low WRAM | $1FBB + 2*(slot-1) | 1 | Inventory flag byte. Weapon navigation indexes the same field from $1FB9 with twice the slot. Bit 6 permits selection and stage Exit. | `00:C1D8`, `00:C1F1`, `00:C63A`, `00:C63D` |
| $06:9BA2 Exit map | +stage | 1 | For stages 1..8 the bytes are offsets 4, 10, 2, 14, 12, 0, 8 and 6 in decimal. | `00:C636` |
| $06:9BAB window directory | +cursor | 2 | Sixteen little-endian source pointers indexed by the even cursor with data bank $06. | `00:C6A7`, `00:C6AA`, `00:C6B7` |
| $7F:C640 or $7F:C740 | +$00 | 14 | Overlapping word writes touch offsets 0..13. Only bytes 0..12 are subsequently published. | `00:C6B4`, `00:C6B9`, `00:C6BB`, `00:C66C`, `00:C682` |
| Low WRAM | $0952 | 13 | Active window buffer copied before the alternate buffer is rebuilt. | `00:C66C`, `00:C682` |
| Slot at $1518 + $30*n | +$0A | 1 | Type byte filtered to 1, 2, 4, 5 or $0B after the nonzero header test. | `04:817F`, `04:8184`, `04:8188`, `04:818C` |
| Slot at $1518 + $30*n | +$28 | 1 | Field cleared for each collected slot before checking whether the new cursor represents a weapon. | `00:CBE8`, `00:CBEB` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:C0C2` | `C8 C0` | `00` | `00:C0C8` | `00:C0BA` | Open the page. |
| `00:C0C4` | `83 C1` | `00` | `00:C183` | `00:C0BA` | Process active input. |
| `00:C0C6` | `31 C3` | `00` | `00:C331` | `00:C0BA` | Begin the closing pass. |
| `00:C0CD` | `D1 C0` | `00` | `00:C0D1` | `00:C0CA` | Prepare the main page. |
| `00:C0CF` | `6B C1` | `00` | `00:C16B` | `00:C0CA` | Finish the opening fade. |
| `00:C1B9` | `BF C1` | `00` | `00:C1BF` | `00:C1B6` | Weapon navigation. |
| `00:C1BB` | `3A C2` | `00` | `00:C23A` | `00:C1B6` | Reserve dispatch and display tail. |
| `00:C1BD` | `01 C3` | `00` | `00:C301` | `00:C1B6` | Exit navigation. |
| `00:C248` | `4C C2` | `00` | `00:C24C` | `00:C23C` | Reserve navigation. |
| `00:C24A` | `CB C2` | `00` | `00:C2CB` | `00:C23C` | Reserve transfer. |
| `00:9F9A` | `A4 C0` | `00` | `00:C0A4` | `00:9F99` | Initialize all three phase bytes. |
| `00:C118` | `C0 C3` | `00` | `00:C3C0` | `00:C117` | Run page setup. |
| `00:C126` | `4B C6` | `00` | `00:C64B` | `00:C125` | Prime both buffers. |
| `00:C129` | `5C C6` | `00` | `00:C65C` | `00:C128` | Publish the initial window. |
| `00:C175` | `FD 85` | `00` | `00:85FD` | `00:C174` | Fade into the page. |
| `00:C198` | `22 C6` | `00` | `00:C622` | `00:C197` | Check Exit eligibility. |
| `00:C204` | `11 80 01` | encoded | `01:8011` | `00:C203` | Request a new preview. |
| `00:C238` | `5C C6` | `00` | `00:C65C` | `00:C237` | Publish after weapon navigation. |
| `00:C246` | `5C C6` | `00` | `00:C65C` | `00:C245` | Publish after reserve updates. |
| `00:C32F` | `5C C6` | `00` | `00:C65C` | `00:C32E` | Publish from Exit. |
| `00:C3A6` | `7E CB` | `00` | `00:CB7E` | `00:C3A5` | Commit after restoration. |
| `00:C674` | `95 C6` | `00` | `00:C695` | `00:C673` | Rebuild the second buffer. |
| `00:C68A` | `95 C6` | `00` | `00:C695` | `00:C689` | Rebuild the first buffer. |
| `00:CB86` | `DA CB` | `00` | `00:CBDA` | `00:CB85` | Process live slots on a different cursor. |
| `00:CBDB` | `70 81 04` | encoded | `04:8170` | `00:CBDA` | Collect the filtered slot addresses. |
| `06:9BAB` | `D2 9B` | `06` | `06:9BD2` | `00:C6A7` | Window source for weapon 0 at cursor $00. |
| `06:9BAD` | `DC 9B` | `06` | `06:9BDC` | `00:C6A7` | Window source for weapon 1 at cursor $02. |
| `06:9BAF` | `E6 9B` | `06` | `06:9BE6` | `00:C6A7` | Window source for weapon 2 at cursor $04. |
| `06:9BB1` | `F0 9B` | `06` | `06:9BF0` | `00:C6A7` | Window source for weapon 3 at cursor $06. |
| `06:9BB3` | `FA 9B` | `06` | `06:9BFA` | `00:C6A7` | Window source for weapon 4 at cursor $08. |
| `06:9BB5` | `04 9C` | `06` | `06:9C04` | `00:C6A7` | Window source for weapon 5 at cursor $0A. |
| `06:9BB7` | `0E 9C` | `06` | `06:9C0E` | `00:C6A7` | Window source for weapon 6 at cursor $0C. |
| `06:9BB9` | `18 9C` | `06` | `06:9C18` | `00:C6A7` | Window source for weapon 7 at cursor $0E. |
| `06:9BBB` | `25 9C` | `06` | `06:9C25` | `00:C6A7` | Window source for weapon 8 at cursor $10. |
| `06:9BBD` | `32 9C` | `06` | `06:9C32` | `00:C6A7` | Window source for weapon 9 at cursor $12. |
| `06:9BBF` | `3F 9C` | `06` | `06:9C3F` | `00:C6A7` | Window source for weapon 10 at cursor $14. |
| `06:9BC1` | `4C 9C` | `06` | `06:9C4C` | `00:C6A7` | Window source for reserve 0 at cursor $16. |
| `06:9BC3` | `56 9C` | `06` | `06:9C56` | `00:C6A7` | Window source for reserve 1 at cursor $18. |
| `06:9BC5` | `60 9C` | `06` | `06:9C60` | `00:C6A7` | Window source for reserve 2 at cursor $1A. |
| `06:9BC7` | `6A 9C` | `06` | `06:9C6A` | `00:C6A7` | Window source for reserve 3 at cursor $1C. |
| `06:9BC9` | `74 9C` | `06` | `06:9C74` | `00:C6A7` | Window source for Exit at cursor $1E. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:9F3E

Check the stage-side admission gates before scheduling the page.

```asm
; Source    M   X   Instruction       Interpretation
00:9F3E   8   8   LDA $1F4F
00:9F41   8   8   BNE $00:9F9C      ; Reject a nonzero $1F4F.
00:9F43   8   8   LDA $0A56
00:9F46   8   8   LSR A
00:9F47   8   8   BCS $00:9F9C      ; Bit 0 of $0A56 was shifted into carry. Set blocks opening.
00:9F49   8   8   LDA $09FF
00:9F4C   8   8   AND #$7F
00:9F4E   8   8   BEQ $00:9F9C      ; The low seven HP bits must be nonzero.
00:9F50   8   8   LDA $0A13
00:9F53   8   8   AND #$10
00:9F55   8   8   BEQ $00:9F9C      ; Require bit 4 of the high mapped edge byte, equivalent to $1000.
00:9F57   8   8   LDA $1FAD
00:9F5A   8   8   CMP #$02
00:9F5C   8   8   BNE $00:9F65      ; Only stage 2 saves the brightness nibble.
00:9F5E   8   8   LDA $B4
00:9F60   8   8   AND #$0F
00:9F62   8   8   STA $1F5B         ; Preserve the current low nibble for the return path.
00:9F65   8   8   LDA #$F1
00:9F67   8   8   JSR $8507
00:9F6A   8   8   LDA #$01
00:9F6C   8   8   STA $1F37         ; Set the positive pause route before the fade.
00:9F6F   8   8   STZ $1F24         ; Enable mapped input sampling on the stage path.
00:9F72   8   8   JSR $9F9D         ; Back up stage ranges.
00:9F75   8   8   JSR $D25A
00:9F78   8   8   LDA #$F1
00:9F7A   8   8   JSR $8507
00:9F7D   8   8   LDX #$01
00:9F7F   8   8   LDY #$02
00:9F81   8   8   JSR $861F         ; Request the fade with byte X=1 and Y=2.
00:9F84   8   8   JSR $815F         ; Yield before the first status test.
00:9F87   8   8   LDA $0040
00:9F8A   8   8   BNE $00:9F84      ; Repeat the yield while $0040 remains busy.
00:9F8C   8   8   LDA $09D1
00:9F8F   8   8   STA $D6           ; Save $09D1 in stage direct-page scratch.
00:9F91   8   8   STZ $09D1         ; Clear the live byte.
00:9F94   8   8   LDY #$80
00:9F96   8   8   JSR $84E3
00:9F99   8   8   JMP $C0A4         ; Finish by initializing the three menu dispatch bytes.
```

### 00:9F9C

Reject admission before any setup writes.

```asm
; Source    M   X   Instruction       Interpretation
00:9F9C   8   8   RTS               ; Return on the first failed gate.
```

### 00:C0A4

Initialize the three state levels.

```asm
; Source    M   X   Instruction       Interpretation
00:C0A4   8   8   SEP #$30          ; Force both byte widths before these adjacent stores.
00:C0A6   8   8   STZ $1ED9         ; Phase zero selects opening.
00:C0A9   8   8   STZ $1EDA         ; Section zero selects its first step.
00:C0AC   8   8   STZ $1EDB         ; Clear the nested state independently.
00:C0AF   8   8   RTS               ; Return to the stage path. The opening handler runs on a later dispatch.
```

### 00:C0B0

Temporarily use the pause state as direct page.

```asm
; Source    M   X   Instruction       Interpretation
00:C0B0   8   8   PHP
00:C0B1   8   8   PHD
00:C0B2   8   8   SEP #$30          ; Force 8-bit A, X and Y.
00:C0B4   8   8   PEA $1ED8
00:C0B7   8   8   PLD               ; Set D=$1ED8.
00:C0B8   8   8   LDX $01           ; Fetch a byte offset from the phase field.
00:C0BA   8   8   JSR ($C0C2,X)     ; Call through three program-bank words at $C0C2. Valid offsets are 0, 2 and 4.
00:C0BD   8   8   PLD               ; Restore the caller direct page.
00:C0BE   8   8   PLP               ; Restore the saved widths.
```

### 00:C0BF

Continue after a phase returns.

```asm
; Source    M   X   Instruction       Interpretation
00:C0BF   8   8   JMP $D25A         ; Tail transfer to the shared service with the previous direct page.
```

### 00:C0C8

Dispatch the two opening steps.

```asm
; Source    M   X   Instruction       Interpretation
00:C0C8   8   8   LDX $02           ; The section byte serves as the opening step while phase is zero.
00:C0CA   8   8   JMP ($C0CD,X)     ; Jump via the program-bank table at $C0CD using byte offsets 0 and 2.
```

### 00:C0D1

Back up the old page and viewport.

```asm
; Source    M   X   Instruction       Interpretation
00:C0D1   8   8   REP #$30          ; Use word registers for block moves and coordinate saves.
00:C0D3  16  16   PHB
00:C0D4  16  16   LDX #$0300
00:C0D7  16  16   LDY #$BC00
00:C0DA  16  16   LDA #$01FF
00:C0DD  16  16   MVN $00,$7F       ; Move $0200 bytes from $00:0300 to $7F:BC00. The encoded destination bank comes first.
00:C0E0  16  16   PLB               ; Restore DBR after MVN.
00:C0E1  16  16   STZ $27           ; Word STZ clears the Exit flag and the following return-weapon byte together.
00:C0E3  16  16   LDA $1E5D
00:C0E6  16  16   STA $05           ; Save camera X in the menu record.
00:C0E8  16  16   LDA $1E60
00:C0EB  16  16   STA $08           ; Save camera Y separately.
00:C0ED  16  16   STZ $1E5D         ; Reset the live X word.
00:C0F0  16  16   STZ $1E60         ; Reset the live Y word.
00:C0F3  16  16   STZ $00B5         ; Clear the first horizontal scroll word.
00:C0F6  16  16   STZ $00B9         ; Clear the second horizontal scroll word.
00:C0F9  16  16   LDA #$0006
00:C0FC  16  16   STA $00B7         ; Set the first vertical scroll word to six.
00:C0FF  16  16   STA $00BB         ; Set the second to six as well.
00:C102  16  16   SEP #$30          ; Return to byte loads for the page state.
```

### 00:C104

Prepare the page before seeding cursor state.

```asm
; Source    M   X   Instruction       Interpretation
00:C104   8   8   JSR $C6C0         ; Back up the window configuration.
00:C107   8   8   JSR $C718         ; Prepare the display state.
00:C10A   8   8   LDA #$04
00:C10C   8   8   STA $1F22         ; Set $1F22 and then $1F23 to four.
00:C10F   8   8   STA $1F23
00:C112   8   8   LDA #$06
00:C114   8   8   STA $1F21         ; Set $1F21 to six.
00:C117   8   8   JSR $C3C0         ; Complete the page load before copying the current weapon.
00:C11A   8   8   LDA $0A0B         ; Read the equipped byte offset.
00:C11D   8   8   STA $0A           ; Seed the logical cursor.
00:C11F   8   8   STA $35           ; Keep the original weapon separate from the return row.
00:C121   8   8   STZ $34           ; Clear the Start suppression flag.
00:C123   8   8   STZ $2E           ; Begin with buffer selector zero.
00:C125   8   8   JSR $C64B         ; Initialize both cursor buffers.
00:C128   8   8   JSR $C65C         ; Publish the first buffer, rebuild the other and toggle the selector.
```

### 00:C12B

Preserve seven workspace slots and advance opening.

```asm
; Source    M   X   Instruction       Interpretation
00:C12B   8   8   REP #$30
00:C12D  16  16   PHB
00:C12E  16  16   LDX #$9BCB
00:C131  16  16   LDY #$08D1
00:C134  16  16   LDA #$0006
00:C137  16  16   MVN $06,$00       ; Copy seven bytes from $06:9BCB to $00:08D1.
00:C13A  16  16   LDX #$1818
00:C13D  16  16   LDY #$C840
00:C140  16  16   LDA #$00DF
00:C143  16  16   MVN $00,$7F       ; Save $00:1818..18F7 in $7F:C840..C91F, seven $20-byte records.
00:C146  16  16   PLB               ; Restore the pre-move data bank.
00:C147  16  16   SEP #$30
00:C149   8   8   LDY #$14
00:C14B   8   8   JSL $008707       ; Call the setup service with byte Y=$14.
00:C14F   8   8   STZ $1819         ; Clear byte 1 in the first workspace record.
00:C152   8   8   STZ $1839
00:C155   8   8   STZ $1859
00:C158   8   8   STZ $1879
00:C15B   8   8   STZ $1899
00:C15E   8   8   STZ $18B9
00:C161   8   8   STZ $18D9         ; Finish the seven clears at stride $20.
00:C164   8   8   LDA #$02
00:C166   8   8   STA $02           ; Set opening step two without advancing the outer phase.
00:C168   8   8   JMP $C4EC         ; Use the same maintenance routine as the active page.
```

### 00:C16B

Finish the brightness ramp and enter the weapon list.

```asm
; Source    M   X   Instruction       Interpretation
00:C16B   8   8   PHD
00:C16C   8   8   PEA $0000
00:C16F   8   8   PLD               ; Temporarily select direct page zero for the fade.
00:C170   8   8   LDX #$01
00:C172   8   8   LDY #$02
00:C174   8   8   JSR $85FD         ; Run the brightness service with X=1, Y=2.
00:C177   8   8   PLD               ; Restore D=$1ED8 before writing state.
00:C178   8   8   LDA #$02
00:C17A   8   8   STA $01           ; Advance to active phase $02.
00:C17C   8   8   STZ $02           ; Reuse the section byte for weapon navigation.
00:C17E   8   8   STZ $03           ; Reset the nested state.
00:C180   8   8   JMP $C4EC         ; Run maintenance and return without reading navigation input here.
```

### 00:C183

Give Start priority unless a transfer is active.

```asm
; Source    M   X   Instruction       Interpretation
00:C183   8   8   JSR $C4EC         ; Run page maintenance first.
00:C186   8   8   LDA $34
00:C188   8   8   BNE $00:C1B4      ; A nonzero busy byte bypasses the Start test but still dispatches the section.
00:C18A   8   8   LDA $0A13
00:C18D   8   8   BIT #$10
00:C18F   8   8   BEQ $00:C1B4      ; Without the mapped Start edge, continue to ordinary section handling.
00:C191   8   8   LDA $02
00:C193   8   8   CMP #$04
00:C195   8   8   BNE $00:C1AF      ; Only section $04 requires an Exit eligibility check.
00:C197   8   8   JSR $C622         ; Resolve the current stage and ownership gate.
00:C19A   8   8   BEQ $00:C1B3      ; A denial returns without navigation, closure or a cursor-buffer rotation.
00:C19C   8   8   INC $27           ; Record a successful stage exit.
00:C19E   8   8   LDA #$1D
00:C1A0   8   8   JSL $008549
00:C1A4   8   8   PHD
00:C1A5   8   8   PEA $0000
00:C1A8   8   8   PLD               ; Use D=0 for the scheduler delay.
00:C1A9   8   8   LDA #$3C
00:C1AB   8   8   JSR $816B         ; Request a $3C-count wait before selecting close.
00:C1AE   8   8   PLD               ; Restore D=$1ED8.
00:C1AF   8   8   LDA #$04
00:C1B1   8   8   STA $01           ; Select close phase $04. The common return skips the cursor publisher.
00:C1B3   8   8   RTS
```

### 00:C1B4

Select a navigation section.

```asm
; Source    M   X   Instruction       Interpretation
00:C1B4   8   8   LDX $02           ; Read the current section after maintenance.
00:C1B6   8   8   JMP ($C1B9,X)     ; Choose weapons, reserves or Exit by byte offsets 0, 2 or 4.
```

### 00:C1BF

Check Down first and cycle through unlocked weapons.

```asm
; Source    M   X   Instruction       Interpretation
00:C1BF   8   8   LDX $0A
00:C1C1   8   8   LDA $0A13         ; Read the mapped pressed high byte, independent of raw button bindings.
00:C1C4   8   8   BIT #$04
00:C1C6   8   8   BEQ $00:C1DF      ; Only a missing Down edge allows Up to be tested.
00:C1C8   8   8   INX
00:C1C9   8   8   INX
00:C1CA   8   8   CPX #$16          ; Each weapon takes two cursor units. $16 wraps to zero.
00:C1CC   8   8   BNE $00:C1D0
00:C1CE   8   8   LDX #$00
00:C1D0   8   8   CPX $0A
00:C1D2   8   8   BEQ $00:C237      ; A full cycle with no change reaches the window update directly.
00:C1D4   8   8   CPX #$00
00:C1D6   8   8   BEQ $00:C1F6      ; The basic weapon needs no ownership bit.
00:C1D8   8   8   BIT $1FB9,X       ; BIT copies bit 6 of the addressed inventory byte into V.
00:C1DB   8   8   BVS $00:C1F6      ; Accept the row when acquired, including zero energy.
00:C1DD   8   8   BRA $00:C1C8      ; Skip another locked row.
```

### 00:C1DF

Scan in reverse when Up is pressed.

```asm
; Source    M   X   Instruction       Interpretation
00:C1DF   8   8   BIT #$08
00:C1E1   8   8   BEQ $00:C20B      ; If neither vertical bit is set, test horizontal movement.
00:C1E3   8   8   DEX
00:C1E4   8   8   DEX
00:C1E5   8   8   BPL $00:C1E9      ; Detect the byte underflow after subtracting two.
00:C1E7   8   8   LDX #$14          ; Wrap to the last weapon at $14.
00:C1E9   8   8   CPX $0A
00:C1EB   8   8   BEQ $00:C237      ; Return to the current cursor without a preview change if the scan cycles.
00:C1ED   8   8   CPX #$00
00:C1EF   8   8   BEQ $00:C1F6      ; Accept the basic weapon.
00:C1F1   8   8   BIT $1FB9,X
00:C1F4   8   8   BVC $00:C1E3      ; Repeat while the candidate lacks bit 6.
```

### 00:C1F6

Update the preview without changing actual equipment.

```asm
; Source    M   X   Instruction       Interpretation
00:C1F6   8   8   STX $0A           ; Publish the new logical cursor.
00:C1F8   8   8   TXA
00:C1F9   8   8   REP #$30          ; Widen the selector computation.
00:C1FB  16  16   AND #$00FF
00:C1FE  16  16   CLC
00:C1FF  16  16   ADC #$0100        ; Add the zero-extended cursor to $0100.
00:C202  16  16   TAY
00:C203  16  16   JSL $018011       ; Request the corresponding preview via word Y.
00:C207  16  16   SEP #$30          ; Return to byte widths.
00:C209   8   8   BRA $00:C231      ; Join the change path before the window update.
```

### 00:C20B

Try Right before Left on the weapon list.

```asm
; Source    M   X   Instruction       Interpretation
00:C20B   8   8   BIT #$01
00:C20D   8   8   BEQ $00:C221      ; Test Left only if Right is absent.
00:C20F   8   8   LDA $1FB6
00:C212   8   8   BPL $00:C225      ; Without ownership bit 7 on tank zero, go directly to Exit.
00:C214   8   8   STX $28           ; Remember the exact weapon offset before entering reserves.
00:C216   8   8   LDX #$02
00:C218   8   8   JSR $C96C         ; Switch the reserve label with X=2.
00:C21B   8   8   LDX #$16          ; Select the first reserve at $16.
00:C21D   8   8   LDA #$02
00:C21F   8   8   BRA $00:C22B      ; Commit section two through the common path.
```

### 00:C221

Save the return row and route to Exit or reserves.

```asm
; Source    M   X   Instruction       Interpretation
00:C221   8   8   BIT #$02
00:C223   8   8   BEQ $00:C237      ; No horizontal edge leaves the current selection untouched.
00:C225   8   8   STX $28           ; Save the return weapon for Left or unavailable reserves.
00:C227   8   8   LDX #$1E          ; Exit has cursor offset $1E.
00:C229   8   8   LDA #$04
00:C22B   8   8   STX $0A           ; Store the selected cursor.
00:C22D   8   8   STA $02           ; Write section two or four.
00:C22F   8   8   STZ $03           ; Reset its nested state.
00:C231   8   8   LDA #$1C
00:C233   8   8   JSL $008549       ; Request movement feedback only along the change path.
00:C237   8   8   JMP $C65C         ; Rotate the window buffers even when a navigation scan made no change.
```

### 00:C23A

Run the nested reserve handler before the common display work.

```asm
; Source    M   X   Instruction       Interpretation
00:C23A   8   8   LDX $03
00:C23C   8   8   JSR ($C248,X)     ; Use offset zero for reserve navigation or two for the ongoing transfer.
00:C23F   8   8   JSR $CA79         ; Refresh the first indicator group after the nested handler.
00:C242   8   8   JSR $C9F4         ; Refresh the second group.
00:C245   8   8   JMP $C65C         ; Publish the previous window before preparing the next.
```

### 00:C24C

Translate reserve cursor offsets to a two-by-two grid.

```asm
; Source    M   X   Instruction       Interpretation
00:C24C   8   8   LDA $0A
00:C24E   8   8   SEC
00:C24F   8   8   SBC #$16          ; Subtract $16 and halve to form index 0..3.
00:C251   8   8   LSR A
00:C252   8   8   TAX
00:C253   8   8   LDA $0A13
00:C256   8   8   BIT #$0C
00:C258   8   8   BEQ $00:C260      ; Either vertical direction takes precedence over horizontal movement and activation.
00:C25A   8   8   TXA
00:C25B   8   8   EOR #$02          ; Toggle row bit 1 while preserving the column.
00:C25D   8   8   TAX
00:C25E   8   8   BRA $00:C28B      ; Validate ownership of the new row.
```

### 00:C260

Check Left before Right inside reserves.

```asm
; Source    M   X   Instruction       Interpretation
00:C260   8   8   BIT #$02
00:C262   8   8   BEQ $00:C271      ; No Left edge permits the Right test.
00:C264   8   8   DEX
00:C265   8   8   TXA
00:C266   8   8   LSR A
00:C267   8   8   BCC $00:C28B      ; Even decremented index means movement from the right column into the left column.
00:C269   8   8   LDA $28           ; The left edge of either row restores the saved weapon. Underflow never indexes the tank array.
00:C26B   8   8   STA $0A           ; Restore that cursor.
00:C26D   8   8   LDA #$00
00:C26F   8   8   BRA $00:C280      ; Commit section zero and restore the ordinary label.
```

### 00:C271

Move right or leave the reserve pane.

```asm
; Source    M   X   Instruction       Interpretation
00:C271   8   8   BIT #$01
00:C273   8   8   BEQ $00:C29E      ; Only an input with no direction reaches the activation test.
00:C275   8   8   INX
00:C276   8   8   TXA
00:C277   8   8   LSR A
00:C278   8   8   BCS $00:C28B      ; Odd incremented index stays in the grid and needs an ownership check.
00:C27A   8   8   LDA #$1E
00:C27C   8   8   STA $0A           ; Moving past the right edge or hitting a missing destination selects Exit.
00:C27E   8   8   LDA #$04
00:C280   8   8   STA $02           ; Set the destination section, also used by the return-to-weapon path.
00:C282   8   8   STZ $03           ; Clear the reserve substate.
00:C284   8   8   LDX #$00
00:C286   8   8   JSR $C96C         ; Return the label to its ordinary mode with X=0.
00:C289   8   8   BRA $00:C297      ; Join the movement feedback path.
```

### 00:C28B

Accept an owned destination even if its energy is zero.

```asm
; Source    M   X   Instruction       Interpretation
00:C28B   8   8   LDA $1FB6,X
00:C28E   8   8   BPL $00:C27A      ; A clear sign bit redirects to Exit, without searching for another occupied cell.
00:C290   8   8   TXA
00:C291   8   8   ASL A
00:C292   8   8   CLC
00:C293   8   8   ADC #$16          ; Compute $16 + 2*index.
00:C295   8   8   STA $0A           ; Write only the cursor because the section remains reserves.
00:C297   8   8   LDA #$1C
00:C299   8   8   JSL $008549       ; Request movement feedback.
00:C29D   8   8   RTS               ; Return to the common reserve tail.
```

### 00:C29E

Suppress Start only for an accepted reserve transfer.

```asm
; Source    M   X   Instruction       Interpretation
00:C29E   8   8   BIT #$40
00:C2A0   8   8   BEQ $00:C2CA      ; Require bit $40 of the mapped high byte.
00:C2A2   8   8   LDA $09FF
00:C2A5   8   8   AND #$7F
00:C2A7   8   8   CMP $1FD1
00:C2AA   8   8   BEQ $00:C2CA      ; Deny activation when masked HP equals capacity.
00:C2AC   8   8   STZ $2D           ; Clear the full-reserve latch before evaluating energy.
00:C2AE   8   8   LDA $1FB6,X
00:C2B1   8   8   AND #$1F
00:C2B3   8   8   BEQ $00:C2CA      ; Zero energy leaves the cursor idle.
00:C2B5   8   8   STX $2C           ; Remember the source tank index.
00:C2B7   8   8   CMP #$0E
00:C2B9   8   8   BNE $00:C2BE      ; Exactly 14 stored units take the doubled transfer path.
00:C2BB   8   8   INC $2D           ; Mark the full-reserve case.
00:C2BD   8   8   ASL A
00:C2BE   8   8   STA $2B           ; Save the count after any doubling.
00:C2C0   8   8   LDA #$02
00:C2C2   8   8   STA $2A           ; Set a two-update countdown.
00:C2C4   8   8   STA $34           ; Suppress Start while the transfer runs.
00:C2C6   8   8   LDA #$02
00:C2C8   8   8   STA $03           ; Select reserve action two for subsequent updates.
00:C2CA   8   8   RTS
```

### 00:C2CB

Return the active cursor to navigation only after the final transfer tick.

```asm
; Source    M   X   Instruction       Interpretation
00:C2CB   8   8   DEC $2A
00:C2CD   8   8   BNE $00:C300      ; Wait until the two-update countdown expires.
00:C2CF   8   8   LDA #$02
00:C2D1   8   8   STA $2A           ; Reload two before processing the tick.
00:C2D3   8   8   LDA #$15
00:C2D5   8   8   JSL $008549
00:C2D9   8   8   LDA $09FF
00:C2DC   8   8   CMP $1FD1
00:C2DF   8   8   BEQ $00:C2E5      ; A full HP byte skips the increment but still advances the transfer.
00:C2E1   8   8   INC A
00:C2E2   8   8   STA $09FF         ; Write one more HP when the byte differs from capacity.
00:C2E5   8   8   DEC $2B           ; Decrement remaining ticks.
00:C2E7   8   8   LDA $2D
00:C2E9   8   8   BEQ $00:C2F0      ; Ordinary transfers debit one unit each tick.
00:C2EB   8   8   LDA $2B
00:C2ED   8   8   LSR A
00:C2EE   8   8   BCC $00:C2F5      ; A full tank skips the debit on even remaining counts.
00:C2F0   8   8   LDX $2C
00:C2F2   8   8   DEC $1FB6,X       ; Debit the selected tank.
00:C2F5   8   8   LDA $2B
00:C2F7   8   8   BNE $00:C300      ; Remain in the busy section until zero.
00:C2F9   8   8   JSR $C5DA         ; Repack reserves before reopening input.
00:C2FC   8   8   STZ $34           ; Re-enable Start for a later active dispatch.
00:C2FE   8   8   STZ $03           ; Restore the navigation substate.
00:C300   8   8   RTS
```

### 00:C301

Prefer Right on Exit.

```asm
; Source    M   X   Instruction       Interpretation
00:C301   8   8   LDA $0A13
00:C304   8   8   BIT #$01
00:C306   8   8   BEQ $00:C310      ; No Right edge allows Left to be checked.
00:C308   8   8   LDA $28
00:C30A   8   8   STA $0A           ; Restore the last weapon cursor from +$28.
00:C30C   8   8   LDA #$00
00:C30E   8   8   BRA $00:C324      ; Select section zero.
```

### 00:C310

Return from Exit to the first tank or the saved weapon.

```asm
; Source    M   X   Instruction       Interpretation
00:C310   8   8   BIT #$02
00:C312   8   8   BEQ $00:C32E      ; No horizontal movement still rotates the window buffers.
00:C314   8   8   LDA $1FB6
00:C317   8   8   BPL $00:C308      ; An unowned first tank makes Left restore the weapon.
00:C319   8   8   LDA #$16
00:C31B   8   8   STA $0A           ; Choose reserve zero.
00:C31D   8   8   LDX #$02
00:C31F   8   8   JSR $C96C         ; Set the reserve label mode.
00:C322   8   8   LDA #$02
00:C324   8   8   STA $02           ; Commit section zero or two.
00:C326   8   8   STZ $03           ; Clear the nested state.
00:C328   8   8   LDA #$1C
00:C32A   8   8   JSL $008549       ; Request movement feedback on a section change.
00:C32E   8   8   JMP $C65C         ; Run the window publisher.
```

### 00:C3A5

Commit equipment late in the closing sequence.

```asm
; Source    M   X   Instruction       Interpretation
00:C3A5   8   8   JSR $CB7E         ; Evaluate the final cursor after the prior restoration calls.
00:C3A8   8   8   LDA #$01
00:C3AA   8   8   TSB $00A1         ; Set bit zero in the pending update byte.
00:C3AD   8   8   PHB
00:C3AE   8   8   REP #$30
00:C3B0  16  16   LDX #$C840
00:C3B3  16  16   LDY #$1818
00:C3B6  16  16   LDA #$00DF
00:C3B9  16  16   MVN $7F,$00       ; Restore all seven saved workspace records from bank $7F.
00:C3BC  16  16   SEP #$30
00:C3BE   8   8   PLB               ; Restore DBR before returning.
00:C3BF   8   8   RTS
```

### 00:C3C0

Sequence page setup and initial preview requests.

```asm
; Source    M   X   Instruction       Interpretation
00:C3C0   8   8   PHB
00:C3C1   8   8   PHD
00:C3C2   8   8   PHP               ; Save the caller status along with DBR and D.
00:C3C3   8   8   REP #$20
00:C3C5  16   8   LDA #$0000
00:C3C8  16   8   TCD               ; Use D=0 for the setup services.
00:C3C9  16   8   SEP #$20
00:C3CB   8   8   LDA #$80
00:C3CD   8   8   STA $2100         ; Force blank before the page load.
00:C3D0   8   8   STA $B4           ; Mirror blanking in the brightness byte.
00:C3D2   8   8   JSR $CB05
00:C3D5   8   8   LDA #$03
00:C3D7   8   8   TSB $00A3         ; Set the low two bits of $00A3.
00:C3DA   8   8   STZ $B4
00:C3DC   8   8   JSR $815F         ; Yield after clearing the brightness shadow.
00:C3DF   8   8   LDY #$7C
00:C3E1   8   8   JSR $AFB6         ; The first of three setup requests uses Y=$7C.
00:C3E4   8   8   JSR $815F
00:C3E7   8   8   LDY #$7E
00:C3E9   8   8   JSR $AFB6         ; The second uses Y=$7E after another yield.
00:C3EC   8   8   JSR $815F
00:C3EF   8   8   LDY #$5A
00:C3F1   8   8   JSR $AFB6         ; The third uses Y=$5A.
00:C3F4   8   8   JSR $815F
00:C3F7   8   8   REP #$21          ; Widen A and clear carry while retaining byte indexes.
00:C3F9  16   8   LDA $1FAD
00:C3FC  16   8   AND #$00FF
00:C3FF  16   8   ASL A
00:C400  16   8   ADC #$0004        ; Calculate four plus twice the unsigned stage byte.
00:C403  16   8   TAY
00:C404  16   8   LDA $F831,Y       ; Read the stage-dependent pointer from $06:F831+Y under the menu data-bank convention.
00:C407  16   8   STA $10
00:C409  16   8   LDA ($10)
00:C40B  16   8   SEP #$20
00:C40D   8   8   STA $98           ; Publish only the low byte of the indirect word.
00:C40F   8   8   REP #$20
00:C411  16   8   STZ $F9           ; Clear the staging cursor as a word.
00:C413  16   8   JSR $B23F         ; Invoke the loading service before selecting the initial preview.
00:C416  16   8   SEP #$30
00:C418   8   8   LDY #$F8
00:C41A   8   8   JSL $018011       ; Apply the common selector with byte Y.
00:C41E   8   8   REP #$30
00:C420  16  16   LDA $0324
00:C423  16  16   STA $0300         ; Copy one word within the working buffer.
00:C426  16  16   LDA $0A0B
00:C429  16  16   AND #$00FF
00:C42C  16  16   CLC
00:C42D  16  16   ADC #$0100        ; Use the equipped weapon offset plus $0100, the same calculation used by navigation.
00:C430  16  16   TAY
00:C431  16  16   JSL $018011       ; Issue the initial preview request with word Y.
00:C435  16  16   SEP #$30
00:C437   8   8   JSR $815F         ; Yield before the final setup pass.
00:C43A   8   8   LDA #$80
00:C43C   8   8   STA $2100
00:C43F   8   8   JSL $08E484
00:C443   8   8   STZ $420C         ; Clear the HDMA enable register before rebuilding page components.
00:C446   8   8   JSR $C838         ; Start the page update calls.
00:C449   8   8   JSR $C8C8
00:C44C   8   8   JSR $C9C0
00:C44F   8   8   JSR $C8E7
00:C452   8   8   JSL $08E47B
00:C456   8   8   JSR $C9F4
00:C459   8   8   JSR $815F         ; Yield between indicator updates.
00:C45C   8   8   JSR $CA79
00:C45F   8   8   JSR $815F
00:C462   8   8   LDX #$00
00:C464   8   8   JSR $C96C         ; Initialize the ordinary reserve label using X=0.
00:C467   8   8   JSR $815F         ; Yield before restoring caller state.
00:C46A   8   8   PLP               ; Restore saved byte widths.
```

### 00:C46B

Restore the opening context.

```asm
; Source    M   X   Instruction       Interpretation
00:C46B   8   8   PLD               ; Recover the pause direct page.
00:C46C   8   8   PLB               ; Recover the incoming DBR.
00:C46D   8   8   RTS               ; Resume at $00:C11A to seed the cursor.
```

### 00:C622

Resolve native Exit eligibility from the stage and weapon flag.

```asm
; Source    M   X   Instruction       Interpretation
00:C622   8   8   LDX $1FAD
00:C625   8   8   BEQ $00:C642      ; Deny the introductory stage.
00:C627   8   8   CPX #$09
00:C629   8   8   BCS $00:C642      ; Unsigned stages nine and above are denied.
00:C62B   8   8   CPX #$05
00:C62D   8   8   BNE $00:C636      ; Only stage five checks the variant.
00:C62F   8   8   LDA $1FAE
00:C632   8   8   CMP #$04
00:C634   8   8   BEQ $00:C642      ; Deny stage five variant four.
00:C636   8   8   LDA $9BA2,X       ; Read $06:9BA2 + stage. The eight offsets translate to weapon slots 3, 6, 2, 8, 7, 1, 5, 4.
00:C639   8   8   TAX
00:C63A   8   8   LDA $1FBB,X       ; Apply that byte offset to $1FBB.
00:C63D   8   8   AND #$40          ; Test acquisition bit 6 alone.
00:C63F   8   8   BEQ $00:C642      ; Deny a missing weapon. Otherwise return nonzero.
00:C641   8   8   RTS
```

### 00:C642

Return a denied Exit with Z set.

```asm
; Source    M   X   Instruction       Interpretation
00:C642   8   8   LDA #$5A
00:C644   8   8   JSL $008549       ; Request denial feedback.
00:C648   8   8   LDA #$00          ; Explicitly return zero so the caller keeps the active phase.
00:C64A   8   8   RTS
```

### 00:C64B

Seed both cursor buffers.

```asm
; Source    M   X   Instruction       Interpretation
00:C64B   8   8   REP #$30          ; Use word A and indexes.
00:C64D  16  16   LDA #$C640
00:C650  16  16   JSR $C695         ; Build the first window at $7F:C640.
00:C653  16  16   LDA #$C740
00:C656  16  16   JSR $C695         ; Build the second at $7F:C740 from the same cursor.
00:C659  16  16   SEP #$30          ; Restore byte widths.
00:C65B   8   8   RTS
```

### 00:C65C

Publish the first window and rebuild its partner.

```asm
; Source    M   X   Instruction       Interpretation
00:C65C   8   8   LDA $2E           ; Read the selector as a byte.
00:C65E   8   8   REP #$30
00:C660  16  16   BNE $00:C678      ; REP changes widths without changing the prior zero test. Nonzero selects the opposite order.
00:C662  16  16   PHB
00:C663  16  16   LDX #$C640
00:C666  16  16   LDY #$0952
00:C669  16  16   LDA #$000C
00:C66C  16  16   MVN $7F,$00       ; MVN count $000C publishes 13 bytes from $7F:C640 to $00:0952.
00:C66F  16  16   PLB               ; Restore the data bank before reading pointers.
00:C670  16  16   LDA #$C740
00:C673  16  16   JSR $C695         ; Rebuild $7F:C740 for the current cursor.
00:C676  16  16   BRA $00:C68C      ; Join the selector toggle.
```

### 00:C678

Publish the second window and exchange roles.

```asm
; Source    M   X   Instruction       Interpretation
00:C678  16  16   PHB
00:C679  16  16   LDX #$C740
00:C67C  16  16   LDY #$0952
00:C67F  16  16   LDA #$000C
00:C682  16  16   MVN $7F,$00       ; Copy 13 bytes from $7F:C740 to the active window.
00:C685  16  16   PLB               ; Restore the data bank.
00:C686  16  16   LDA #$C640
00:C689  16  16   JSR $C695         ; Rebuild $7F:C640 with the current cursor.
00:C68C  16  16   SEP #$30          ; Restore byte widths for both paths.
00:C68E   8   8   LDA $2E
00:C690   8   8   EOR #$01
00:C692   8   8   STA $2E           ; Toggle only bit zero of the buffer selector.
00:C694   8   8   RTS
```

### 00:C695

Construct the next window via overlapping word writes.

```asm
; Source    M   X   Instruction       Interpretation
00:C695  16  16   STA $0014         ; Keep the destination word in absolute scratch before changing D.
00:C698  16  16   LDA $0A
00:C69A  16  16   AND #$00FF        ; Use only the low cursor byte from the word read.
00:C69D  16  16   STA $0000         ; Save it as a zero-extended offset.
00:C6A0  16  16   PHD
00:C6A1  16  16   LDA #$0000
00:C6A4  16  16   TCD               ; Switch to D=0 to address the pointer scratch.
00:C6A5  16  16   LDX $00
00:C6A7  16  16   LDA $9BAB,X       ; Read one of 16 program-independent data words at $06:9BAB + cursor. No extra doubling occurs.
00:C6AA  16  16   STA $10           ; Save the source address in the data bank.
00:C6AC  16  16   LDA #$007F
00:C6AF  16  16   AND #$00FF
00:C6B2  16  16   STA $16           ; Complete the long destination pointer with bank $7F.
00:C6B4  16  16   LDY #$000C        ; Start at byte offset 12.
00:C6B7  16  16   LDA ($10),Y       ; Read a word with DBR $06.
00:C6B9  16  16   STA [$14],Y       ; Store a word using the bank $7F pointer.
00:C6BB  16  16   DEY               ; Decrement Y by one byte, so neighboring writes overlap.
00:C6BC  16  16   BPL $00:C6B7      ; Offsets 12 through 0 touch 14 bytes. The publisher copies only the first 13.
00:C6BE  16  16   PLD               ; Restore D=$1ED8.
00:C6BF  16  16   RTS
```

### 00:CB7E

Separate the changed-cursor cleanup from the actual weapon write.

```asm
; Source    M   X   Instruction       Interpretation
00:CB7E   8   8   LDA $0A0B
00:CB81   8   8   CMP $0A
00:CB83   8   8   BEQ $00:CBC6      ; An unchanged equipped cursor skips both cleanup and the weapon store.
00:CB85   8   8   JSR $CBDA         ; Process filtered live slots before checking whether the cursor is a weapon.
00:CB88   8   8   LDA $0A
00:CB8A   8   8   CMP #$16
00:CB8C   8   8   BCS $00:CBC6      ; Offsets $16 and above preserve the existing weapon after cleanup.
00:CB8E   8   8   STA $0A0B         ; Commit a different weapon offset below $16.
00:CB91   8   8   CMP #$00
00:CB93   8   8   BEQ $00:CB9D      ; Skip the extra request for the basic weapon.
00:CB95   8   8   CLC
00:CB96   8   8   ADC #$3E
00:CB98   8   8   TAY
00:CB99   8   8   JSL $008707       ; Request setup for a nonzero selection.
00:CB9D   8   8   LDX #$30
00:CB9F   8   8   LDA $0A0B
00:CBA2   8   8   CLC
00:CBA3   8   8   ADC #$40
00:CBA5   8   8   TAY
00:CBA6   8   8   JSL $018000       ; Use the new weapon plus $40 for the equipment update.
00:CBAA   8   8   JSR $CBF3         ; Run the special cleanup keyed by the original weapon in +$35.
00:CBAD   8   8   JSL $08DF21       ; Call the player-side follow-up.
00:CBB1   8   8   LDA $0A
00:CBB3   8   8   LSR A             ; Convert the even cursor to its ordinal.
00:CBB4   8   8   TAX
00:CBB5   8   8   LDA $AF56,X
00:CBB8   8   8   STA $0A3F         ; Copy the corresponding $06:AF56 entry into $0A3F.
00:CBBB   8   8   STZ $0A0D         ; Reset $0A0D and then $0A3B.
00:CBBE   8   8   STZ $0A3B
00:CBC1   8   8   LDA #$40
00:CBC3   8   8   TSB $1F37         ; Set the extra restore bit in the pause marker only on the weapon-change path.
00:CBC6   8   8   REP #$30          ; All paths rebuild the preview from the equipped weapon.
00:CBC8  16  16   LDA $0A0B
00:CBCB  16  16   AND #$00FF
00:CBCE  16  16   CLC
00:CBCF  16  16   ADC #$0100
00:CBD2  16  16   TAY
00:CBD3  16  16   JSL $018011       ; Use word Y=$0100 plus the equipped byte.
00:CBD7  16  16   SEP #$30          ; Restore both byte widths.
00:CBD9   8   8   RTS
```

### 00:CBDA

Clear selected slot fields when the cursor differs.

```asm
; Source    M   X   Instruction       Interpretation
00:CBDA   8   8   JSL $048170       ; Build a compact list of slot base words. Y returns its byte count.
00:CBDE   8   8   CPY #$00
00:CBE0   8   8   BEQ $00:CBF2      ; Return immediately for an empty list.
00:CBE2   8   8   REP #$10          ; Widen indexes while keeping A at eight bits.
00:CBE4   8  16   DEY
00:CBE5   8  16   DEY
00:CBE6   8  16   BMI $00:CBF0      ; Consume word addresses backwards until Y underflows.
00:CBE8   8  16   LDX $0000,Y       ; Read a slot address from low RAM.
00:CBEB   8  16   STZ $0028,X       ; Clear only byte +$28 of the selected slot.
00:CBEE   8  16   BRA $00:CBE4      ; Continue with the previous address.
```

### 00:CBF0

Restore byte indexes after the slot loop.

```asm
; Source    M   X   Instruction       Interpretation
00:CBF0   8  16   SEP #$10          ; Normalize the index width for the nonempty path.
00:CBF2   8   8   RTS               ; Return to the cursor range check.
```

### 04:8170

Collect nonempty slots with qualifying type bytes.

```asm
; Source    M   X   Instruction       Interpretation
04:8170   8   8   REP #$30          ; Widen registers before the header test.
04:8172  16  16   LDY #$0000
04:8175  16  16   LDX #$1518        ; Begin at slot $1518.
04:8178  16  16   LDA $0000,X
04:817B  16  16   BEQ $04:8198      ; Skip a zero header word.
04:817D  16  16   SEP #$20
04:817F   8  16   LDA $000A,X
04:8182   8  16   BEQ $04:8198      ; Skip type zero.
04:8184   8  16   CMP #$03
04:8186   8  16   BEQ $04:8198      ; Skip type three.
04:8188   8  16   CMP #$06
04:818A   8  16   BCC $04:8190      ; Accept remaining types below six, namely 1, 2, 4 and 5.
04:818C   8  16   CMP #$0B
04:818E   8  16   BNE $04:8198      ; Only type $0B also qualifies above that range.
04:8190   8  16   REP #$20
04:8192  16  16   TXA
04:8193  16  16   STA $0000,Y       ; Append the slot address as a word in low RAM.
04:8196  16  16   INY
04:8197  16  16   INY
04:8198  16  16   REP #$20          ; Normalize A after both byte and word tests.
04:819A  16  16   TXA
04:819B  16  16   CLC
04:819C  16  16   ADC #$0030        ; Advance by $30 bytes.
04:819F  16  16   TAX
04:81A0  16  16   CMP #$1818
04:81A3  16  16   BCC $04:8178      ; Stop at exclusive $1818, giving sixteen candidate records and at most $20 output bytes.
04:81A5  16  16   SEP #$30          ; Return byte widths. The byte count in Y fits without truncation.
04:81A7   8   8   RTL
```

## Sources

- `docs/parity/native-code/x2/x2-pause-return.md`
- `docs/native-pause-menus.md`
- `docs/parity/pause-menus/x2-runtime.json`
- `docs/parity/pause-menus/x2-navigation.csv`
- `XSharpShared/Engine/Menus/X2PauseMenuController.cs`
- `XSharpShared/Engine/Menus/NativePauseMenuVideo.cs`
- `XSharp.Tests/X2PauseMenuTests.cs`
- `XSharp.Tests/PauseNavigationCapture.cs`

## Open questions

- Static instruction review and independent cursor arithmetic on existing captures only. No emulator, rendering, managed tests or new timing observations. The CSV has four distinct mapped directional masks. Opposing inputs were filtered before mapping, so combined-mask priorities come from branch order.
- The bank $06 table interpretation uses the X2 runtime record and locally verified operand targets. The dispatcher preserves the surrounding bank convention. This review does not trace DBR from reset. The opening lock bytes and filtered actor type numbers are left numeric where an exact gameplay interpretation is unproven.
- X2PauseMenuController.Open initializes ReturnWeapon from the current weapon. Native opening clears +$28 and fills it on departure from the weapon list. Ordinary paths overwrite the saved row before consuming it. The controller returns a UseTank request before native HP and energy gates would be applied. Transfer policy is a separate host responsibility.
- The managed controller reports Close with slot -1 on a reserve. That matches the absence of a weapon write. Whether the host also mirrors the independent +$28 slot clears at $00:CBEB was not established. Their downstream impact and timing require separate tests. Detailed resource restoration, the special old-weapon cleanup at $00:CBF3 and reserve repacking are outside this review.
