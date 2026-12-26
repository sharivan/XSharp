# X2 — Violen, linear throw velocity, floor reflection and side impact

Entry `$29:A923` at file offset `$14A923` in the unheadered image. D points to attachment $5A role two, DBR=$06 and byte registers. The action table at $29:A8DE dispatches steps 2, 4 and 8 to $A915, $A986 and $A904. Step two refreshes the attribute and a 30-count delay at $29:A920. Step eight requests a one-count delay. Both start at $A923 with horizontal speed of four pixels and a fresh vertical draw. Step four reverses the facing convention and goes straight to flight on its next visit. A floor or ceiling hit reverses the upward speed. A side hit also acknowledges the body.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor at D | +$03 | 1 | Phase offset or initial latch depending on the command. | `29:A904`, `29:A925`, `29:A945`, `29:A986`, `29:A98A` |
| Actor at D | +$08 | 2 | Weapon integer Y compared as an unsigned word. | `29:ADD8` |
| Actor at D | +$10 | 2 | Word view of status and attribute. BIT copies attribute bit six to V. | `29:A92C`, `29:A991` |
| Actor at D | +$1A | 2 | Horizontal speed in subpixels per visit. | `29:A933`, `29:A998` |
| Actor at D | +$1C | 2 | Upward speed in subpixels per visit. | `29:A966`, `29:A96C`, `29:ADE2` |
| Actor at D | +$2B | 1 | Side bits zero and one, floor and ceiling bits two and three. | `29:A958`, `29:A973` |
| Actor at D | +$33 | 1 | Number of visits before flight is armed. | `29:A911`, `29:A93F` |
| Low WRAM | $09E0 | 2 | Player Y in pixels. | `29:ADD5` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `29:A909` | `0F A9` | `29` | `29:A90F` | `29:A906` | Offset $00. Short preparation. |
| `29:A90B` | `3F A9` | `29` | `29:A93F` | `29:A906` | Offset $02. Delay decrement. |
| `29:A90D` | `48 A9` | `29` | `29:A948` | `29:A906` | Offset $04. First and subsequent movement. |
| `29:A936` | `CA AD` | `29` | `29:ADCA` | `29:A935` | Choose a signed random vertical speed with A16. |
| `29:A93D` | `4F AC` | `29` | `29:AC4F` | `29:A93C` | Enter the existing animation selector. |
| `29:A949` | `AF D9 00` | encoded | `00:D9AF` | `29:A948` | Move at current velocity. |
| `29:A94D` | `5E CD 08` | encoded | `08:CD5E` | `29:A94C` | Resolve terrain against the original foreground. |
| `29:A951` | `9A D7 08` | encoded | `08:D79A` | `29:A950` | Run the weapon receiver scan. |
| `29:A955` | `52 D7 08` | encoded | `08:D752` | `29:A954` | Check player contact. |
| `29:A961` | `1E 85 00` | encoded | `00:851E` | `29:A960` | Submit the first command. |
| `29:A971` | `0B AD` | `29` | `29:AD0B` | `29:A970` | Request vertical shake and up to five effects. |
| `29:A97C` | `1E 85 00` | encoded | `00:851E` | `29:A97B` | Submit the command independently of the first. |
| `29:A980` | `03 AD` | `29` | `29:AD03` | `29:A97F` | Request horizontal shake and up to five effects. |
| `29:A983` | `F4 AC` | `29` | `29:ACF4` | `29:A982` | Set the completion bit on the linked body. |
| `29:A99B` | `CA AD` | `29` | `29:ADCA` | `29:A99A` | Draw a new vertical component. |
| `29:ADCB` | `42 CB 08` | encoded | `08:CB42` | `29:ADCA` | Obtain a random value while preserving the caller widths. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 29:A904

Dispatch a repeat throw

```asm
; Source    M   X   Instruction       Interpretation
29:A904   8   8   LDX $03           ; Read the weapon phase.
29:A906   8   8   JMP ($A909,X)     ; Index the near-word repeat directory.
```

### 29:A90F

Repeat with a one-visit delay

```asm
; Source    M   X   Instruction       Interpretation
29:A90F   8   8   LDA #$01          ; Select one decrement.
29:A911   8   8   STA $33           ; Skip the long parent refresh.
29:A913   8   8   BRA $29:A923      ; Use the same velocity setup as the first throw.
```

### 29:A923

Set up the initial or repeat velocity

```asm
; Source    M   X   Instruction       Interpretation
29:A923   8   8   LDA #$02          ; Select the delay substep.
29:A925   8   8   STA $03           ; Publish phase two.
29:A927   8   8   REP #$20          ; Use word accumulator operations.
29:A929  16   8   LDA #$0400        ; Default to four pixels right.
29:A92C  16   8   BIT $10           ; V receives bit six of the adjacent attribute.
29:A92E  16   8   BVS $29:A933      ; A set bit keeps positive motion.
29:A930  16   8   LDA #$FC00        ; Otherwise move left at the same speed.
29:A933  16   8   STA $1A           ; Store horizontal speed.
29:A935  16   8   JSR $ADCA         ; Choose a signed random vertical speed with A16.
29:A938  16   8   SEP #$20          ; Return to byte operations.
29:A93A   8   8   LDA #$13          ; Select pose nineteen.
29:A93C   8   8   JMP $AC4F         ; Enter the existing animation selector.
```

### 29:A93F

The final decrement changes phase without moving

```asm
; Source    M   X   Instruction       Interpretation
29:A93F   8   8   DEC $33           ; Consume one delay visit.
29:A941   8   8   BNE $29:A947      ; Nonzero leaves the weapon waiting.
29:A943   8   8   LDA #$04          ; Select the flight step.
29:A945   8   8   STA $03           ; Move only on the next visit.
29:A947   8   8   RTS               ; Return short.
```

### 29:A948

Move and check vertical contact before the side test

```asm
; Source    M   X   Instruction       Interpretation
29:A948   8   8   JSL $00D9AF       ; Move at current velocity.
29:A94C   8   8   JSL $08CD5E       ; Resolve terrain against the original foreground.
29:A950   8   8   JSL $08D79A       ; Run the weapon receiver scan.
29:A954   8   8   JSL $08D752       ; Check player contact.
29:A958   8   8   LDA $2B           ; Load the terrain flags.
29:A95A   8   8   BIT #$0C          ; Floor or ceiling.
29:A95C   8   8   BEQ $29:A973      ; Without either, skip directly to the side test.
29:A95E   8   8   LDA #$22          ; Load the impact command.
29:A960   8   8   JSL $00851E       ; Submit the first command.
29:A964   8   8   REP #$20          ; Use word memory operations.
29:A966  16   8   LDA $1C           ; Read upward speed.
29:A968  16   8   EOR #$FFFF        ; Complement both bytes.
29:A96B  16   8   INC A             ; Complete two's-complement negation.
29:A96C  16   8   STA $1C           ; Store the reversed speed.
29:A96E  16   8   SEP #$20          ; Restore byte operations.
29:A970   8   8   JSR $AD0B         ; Request vertical shake and up to five effects.
29:A973   8   8   LDA $2B           ; Reload the flags even after a vertical impact.
29:A975   8   8   BIT #$03          ; Either side counts.
29:A977   8   8   BEQ $29:A985      ; No side leaves the current leg active.
29:A979   8   8   LDA #$22          ; Load the side impact command.
29:A97B   8   8   JSL $00851E       ; Submit the command independently of the first.
29:A97F   8   8   JSR $AD03         ; Request horizontal shake and up to five effects.
29:A982   8   8   JMP $ACF4         ; Set the completion bit on the linked body.
```

### 29:A985

No side contact

```asm
; Source    M   X   Instruction       Interpretation
29:A985   8   8   RTS               ; Continue the leg next visit.
```

### 29:A986

Reverse leg starts immediately without a countdown

```asm
; Source    M   X   Instruction       Interpretation
29:A986   8   8   LDX $03           ; Read the phase.
29:A988   8   8   BNE $29:A948      ; After initialization join common motion.
29:A98A   8   8   INC $03           ; Set the one-time latch.
29:A98C   8   8   REP #$20          ; Use word accumulator operations.
29:A98E  16   8   LDA #$0400        ; Default to four pixels right.
29:A991  16   8   BIT $10           ; V receives bit six of the attribute.
29:A993  16   8   BVC $29:A998      ; Keep positive when clear, reversing the initial convention.
29:A995  16   8   LDA #$FC00        ; A set bit selects left.
29:A998  16   8   STA $1A           ; Store reverse horizontal speed.
29:A99A  16   8   JSR $ADCA         ; Draw a new vertical component.
29:A99D  16   8   SEP #$20          ; Restore byte accumulator.
29:A99F   8   8   RTS               ; Return without moving yet.
```

### 29:ADCA

One random draw sets a whole-pixel vertical magnitude

```asm
; Source    M   X   Instruction       Interpretation
29:ADCA  16   8   JSL $08CB42       ; Obtain a random value while preserving the caller widths.
29:ADCE  16   8   AND #$0003        ; Keep two low bits.
29:ADD1  16   8   INC A             ; Map zero through three to one through four.
29:ADD2  16   8   XBA               ; Multiply the magnitude by 256.
29:ADD3  16   8   REP #$10          ; Use word indexes for absolute Y.
29:ADD5  16  16   LDX $09E0         ; Load player Y.
29:ADD8  16  16   CPX $08           ; Compare with the weapon Y.
29:ADDA  16  16   SEP #$10          ; Narrow indexes without changing carry.
29:ADDC  16   8   BCC $29:ADE2      ; Player above retains positive upward motion.
29:ADDE  16   8   EOR #$FFFF        ; Equal or below complements the chosen magnitude.
29:ADE1  16   8   INC A             ; Complete negation.
29:ADE2  16   8   STA $1C           ; Write the signed upward velocity.
29:ADE4  16   8   RTS               ; Return in word accumulator mode.
```

## Sources

- `docs/parity/native-code/x2/x2-pool-f653-34.md`
- `docs/parity/native-code/x2/x2-pool-fa37-28.md`
- `docs/parity/native-code/x2/x2-shared-29ae4b.md`
- `docs/parity/native-code/x2/x2-shared-08df87.md`
- `docs/bosses/X2.md`
- `XSharp.Bosses.X2/Module.cs`
- `tools/parity/test_x2_bank29_weapon.py`

## Open questions

- For the stage 09 fixture the first launch is on visit 257 with (-1024,+768) in horizontal and upward subpixels. Decrements run through 287 and first motion reaches (2764,162) at 288. Contact on the left at (2655,78) on 316 sets body bit six, consumed on 317. Floor contact on 349 at (2783,176) reverses upward speed to +768 without completion. Right contact at (2784,173) on 350 sets completion again.
- BIT in word mode tests bit six of +$11 via the high byte of +$10. The vertical helper uses (draw & 3)+1 whole pixels. The unsigned player Y comparison selects negative even on equality. A direct matrix varies both facings, three relative player heights and all four magnitudes. A supplied floor and wall on the same visit requests the vertical response first and then the horizontal one, even with no particle slots free.
- The test isolates the actor and small pools, leaving camera timing and autonomous player motion outside the scan. X2BossesModule lacks a Violen actor. Keep the separate, ordered contact tests and the saved facing convention. The arc route instead gives the side test priority.
