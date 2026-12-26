# X1 — Spark Mandrill admission, fixed-color subtraction and descent to the meter

X1 USA v1.0, $88:9BEE at headerless file offset $041BEE. The type 3 ID $31 actor at the power plant enters $88:9BE1 with D at its record, DBR=$86 and byte A and indices. Phase zero uses +$02 as a latch before installation of the intro phase at $88:9C5C. This review covers the first five intro steps and reuses the meter fill and action choice in x1-spark-mandrill. The first scan in test_x1_mandrill_admission counts as visit 1. The player and camera remain fixed and the actor executes the original animation, terrain and pose services. Independent snapshots run the normal CPU register publisher. They omit live interrupt timing and external media.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Spark Mandrill direct page | +$02 | 1 | One-byte latch in the first phase. Even offset in the next phase. | `88:9BEE`, `88:9C11`, `88:9C4F`, `88:9C79`, `88:9C8E`, `88:9CCB`, `88:9CEF`, `88:9D0F` |
| Spark Mandrill direct page | +$0F | 1 | Post-advance marker. The first gate needs a nonzero value, the next three need the sign bit. | `88:9C73`, `88:9C88`, `88:9CE9`, `88:9D09` |
| Spark Mandrill direct page | +$1E | 1 | Vertical acceleration low byte, 64. | `88:9C9E` |
| Spark Mandrill direct page | +$20 | 2 | Terrain shape pointer in DBR $86. | `88:9C41` |
| Spark Mandrill direct page | +$27 | 1 | HP byte reset when the owner is published. | `88:9CFF` |
| Spark Mandrill direct page | +$2B | 1 | Floor bit 2 gates landing. | `88:9CC3` |
| Spark Mandrill direct page | +$2F | 1 | Nonzero override until the first support result. | `88:9C59`, `88:9CD3` |
| Spark Mandrill direct page | +$33 | 1 | Saved palette bits for the later combat code. | `88:9C49` |
| Spark Mandrill direct page | +$34 | 1 | Start at 60 and decrement immediately. | `88:9C15`, `88:9C22` |
| Low WRAM | $00C9 | 2 | CGWSEL and CGADSUB shadows copied to $2130 and $2131. | `88:9C09`, `88:9C0E`, `88:9C7D`, `88:9C90` |
| Low WRAM | $00CB | 3 | Fixed red, green and blue. The display publisher combines each with its channel bit and writes $2132. | `88:9C00`, `88:9C03`, `88:9C06`, `88:9C2E`, `88:9C31`, `88:9C34`, `88:9CAA`, `88:9CAD`, `88:9CB0` |
| Low WRAM | $1F0E | 2 | HP meter owner. $0E68 for the first slot. | `88:9CFA` |
| Low WRAM | $1F26 | 1 | Nonzero gates the optional initial CPU command. | `88:9C17` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `88:9BE6` | `EE 9B` | `88` | `88:9BEE` | `88:9BE3` | Admission. |
| `88:9C61` | `6F 9C` | `88` | `88:9C6F` | `88:9C5E` | Reveal. |
| `88:9C63` | `84 9C` | `88` | `88:9C84` | `88:9C5E` | Reverse ramp. |
| `88:9C65` | `B7 9C` | `88` | `88:9CB7` | `88:9C5E` | Fall. |
| `88:9C67` | `E5 9C` | `88` | `88:9CE5` | `88:9C5E` | Landing. |
| `88:9C69` | `05 9D` | `88` | `88:9D05` | `88:9C5E` | Wait for the roar marker. |
| `88:9C3F` | `B8 CF` | `86` | `86:CFB8` | `88:9C3E` | Terrain shape in the actor data bank. |
| `88:9BF3` | `D3 AA 84` | encoded | `84:AAD3` | `88:9BF2` | Stage 6 tests bit 6 of $1F92. Stages 9 and above bypass this test. |
| `88:9BF9` | `98 83 82` | encoded | `82:8398` | `88:9BF8` | Release the rejected slot after the gate has incremented $1F23. |
| `88:9BFD` | `E6 9F 84` | encoded | `84:9FE6` | `88:9BFC` | Set player action $1E in $0BAA and $0C16, clearing $0BAB. |
| `88:9C1F` | `A2 87 80` | encoded | `80:87A2` | `88:9C1E` | CPU command handoff only. Continue to the first countdown visit. |
| `88:9C39` | `7D 82 82` | encoded | `82:827D` | `88:9C38` | Load actor defaults including phase two and group $91. |
| `88:9C54` | `07 8F 84` | encoded | `84:8F07` | `88:9C53` | Select sequence 6 with initial cursor $DF3F. |
| `88:9C70` | `EA 8E 84` | encoded | `84:8EEA` | `88:9C6F` | Advance sequence 6. |
| `88:9C81` | `B4 80 82` | encoded | `82:80B4` | `88:9C80` | Submit the current pose. |
| `88:9C85` | `EA 8E 84` | encoded | `84:8EEA` | `88:9C84` | Advance the same sequence before testing the marker. |
| `88:9CA1` | `B4 80 82` | encoded | `82:80B4` | `88:9CA0` | Submit before the first movement. |
| `88:9CB4` | `B4 80 82` | encoded | `82:80B4` | `88:9CB3` | Keep submitting through the reverse ramp. |
| `88:9CB8` | `E8 81 82` | encoded | `82:81E8` | `88:9CB7` | Apply vertical acceleration and translate. |
| `88:9CBC` | `EA 8E 84` | encoded | `84:8EEA` | `88:9CBB` | Advance the animation. |
| `88:9CC0` | `BE 91 84` | encoded | `84:91BE` | `88:9CBF` | Resolve the current shape against the stage terrain. |
| `88:9CD0` | `07 8F 84` | encoded | `84:8F07` | `88:9CCF` | Select sequence 5. |
| `88:9CD8` | `A2 88 80` | encoded | `80:88A2` | `88:9CD7` | Queue the positional impact command. |
| `88:9CDE` | `33 A3 84` | encoded | `84:A333` | `88:9CDD` | Request 30 vertical shake visits, strength 3 and period 1. |
| `88:9CE2` | `B4 80 82` | encoded | `82:80B4` | `88:9CE1` | Submit the new pose on landing. |
| `88:9CE6` | `EA 8E 84` | encoded | `84:8EEA` | `88:9CE5` | Advance the landing pose. |
| `88:9CF4` | `07 8F 84` | encoded | `84:8F07` | `88:9CF3` | Start sequence 4 at $DEF0. |
| `88:9D02` | `B4 80 82` | encoded | `82:80B4` | `88:9D01` | Submit. |
| `88:9D06` | `EA 8E 84` | encoded | `84:8EEA` | `88:9D05` | Advance the roar. |
| `88:9D12` | `B4 80 82` | encoded | `82:80B4` | `88:9D11` | Return through pose submission. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 88:9BE3

Shared phase jump from x1-spark-mandrill. The preceding LDX reads +$01.

```asm
; Source    M   X   Instruction       Interpretation
88:9BE3   8   8   JMP ($9BE6,X)     ; Offset zero at $88:9BE6 selects admission. Offset two reaches the second table.
```

### 88:9BEE

Admission. A stage-clear rejection exits before touching the display.

```asm
; Source    M   X   Instruction       Interpretation
88:9BEE   8   8   LDA $02           ; Read the initialization latch.
88:9BF0   8   8   BNE $88:9C22      ; A nonzero latch resumes at the countdown.
88:9BF2   8   8   JSL $84AAD3       ; Stage 6 tests bit 6 of $1F92. Stages 9 and above bypass this test.
88:9BF6   8   8   BEQ $88:9BFC      ; A zero result admits the actor.
88:9BF8   8   8   JML $828398       ; Release the rejected slot after the gate has incremented $1F23.
```

### 88:9BFC

Lock controls and select fixed-color subtraction for admission.

```asm
; Source    M   X   Instruction       Interpretation
88:9BFC   8   8   JSL $849FE6       ; Set player action $1E in $0BAA and $0C16, clearing $0BAB.
88:9C00   8   8   STZ $00CB         ; Start fixed red at zero.
88:9C03   8   8   STZ $00CC         ; Start fixed green at zero.
88:9C06   8   8   STZ $00CD         ; Start fixed blue at zero.
88:9C09   8   8   STZ $00C9         ; CGWSEL zero selects fixed color with no math-window clipping.
88:9C0C   8   8   LDA #$AF
88:9C0E   8   8   STA $00CA         ; CGADSUB $AF selects subtraction on BG and backdrop, no halving, excluding OBJ.
88:9C11   8   8   INC $02           ; Latch initialization complete.
88:9C13   8   8   LDA #$3C
88:9C15   8   8   STA $34           ; Seed 60 before the first decrement.
88:9C17   8   8   LDA $1F26
88:9C1A   8   8   BEQ $88:9C22      ; Zero bypasses the command.
88:9C1C   8   8   LDA #$2E
88:9C1E   8   8   JSL $8087A2       ; CPU command handoff only. Continue to the first countdown visit.
```

### 88:9C22

Equal fixed-channel ramp. The first published level is already one.

```asm
; Source    M   X   Instruction       Interpretation
88:9C22   8   8   DEC $34           ; Consume the timer on every visit.
88:9C24   8   8   BEQ $88:9C38      ; Zero bypasses the increment and starts the actor.
88:9C26   8   8   LDA $00CB
88:9C29   8   8   INC A             ; Prepare the next level.
88:9C2A   8   8   CMP #$20
88:9C2C   8   8   BCS $88:9C37      ; Unsigned 32 or above leaves the old channels untouched.
88:9C2E   8   8   STA $00CB         ; Update red.
88:9C31   8   8   STA $00CC         ; Copy to green.
88:9C34   8   8   STA $00CD         ; Copy to blue.
88:9C37   8   8   RTL
```

### 88:9C38

Install the body at visit 60 and retain the dark background.

```asm
; Source    M   X   Instruction       Interpretation
88:9C38   8   8   JSL $82827D       ; Load actor defaults including phase two and group $91.
88:9C3C   8   8   REP #$20
88:9C3E  16   8   LDA #$CFB8
88:9C41  16   8   STA $20           ; Use $86:CFB8 for the landing terrain pass.
88:9C43  16   8   SEP #$20
88:9C45   8   8   LDA $11
88:9C47   8   8   AND #$0E          ; Keep only the palette bits.
88:9C49   8   8   STA $33           ; Save the normal palette mask for combat.
88:9C4B   8   8   LDA #$04
88:9C4D   8   8   STA $12           ; Set the presentation field.
88:9C4F   8   8   STZ $02           ; Start the intro table at offset zero.
88:9C51   8   8   LDA #$06
88:9C53   8   8   JSL $848F07       ; Select sequence 6 with initial cursor $DF3F.
88:9C57   8   8   LDA #$FF
88:9C59   8   8   STA $2F           ; Suppress the extra floor reach until landing.
88:9C5B   8   8   RTL
```

### 88:9C5E

Shared intro jump from x1-spark-mandrill. The preceding LDX reads +$02.

```asm
; Source    M   X   Instruction       Interpretation
88:9C5E   8   8   JMP ($9C61,X)     ; Even offsets 0 through 8 select the five steps here. $0A and $0C already lead to the reviewed meter fill and ready delay.
```

### 88:9C6F

Intro offset zero. Any nonzero marker changes the layer mask.

```asm
; Source    M   X   Instruction       Interpretation
88:9C6F   8   8   JSL $848EEA       ; Advance sequence 6.
88:9C73   8   8   LDA $0F
88:9C75   8   8   BEQ $88:9C80      ; A zero marker skips the mask change.
88:9C77   8   8   LDA #$02
88:9C79   8   8   STA $02           ; Select the reverse ramp on the next visit.
88:9C7B   8   8   LDA #$9F
88:9C7D   8   8   STA $00CA         ; CGADSUB $9F keeps the BG mask and includes eligible OBJ in place of the backdrop.
88:9C80   8   8   JML $8280B4       ; Submit the current pose.
```

### 88:9C84

Intro offset two. Decrement after a nonnegative marker, release on a negative marker.

```asm
; Source    M   X   Instruction       Interpretation
88:9C84   8   8   JSL $848EEA       ; Advance the same sequence before testing the marker.
88:9C88   8   8   LDA $0F
88:9C8A   8   8   BPL $88:9CA4      ; A positive low marker still reduces the level.
88:9C8C   8   8   LDA #$04
88:9C8E   8   8   STA $02           ; Switch to falling.
88:9C90   8   8   STZ $00CA         ; Disable all color math.
88:9C93   8   8   STZ $00CB         ; Clear fixed red.
88:9C96   8   8   STZ $00CC         ; Clear fixed green.
88:9C99   8   8   STZ $00CD         ; Clear fixed blue.
88:9C9C   8   8   LDA #$40
88:9C9E   8   8   STA $1E           ; Set the low acceleration byte to 64 subpixels per visit.
88:9CA0   8   8   JML $8280B4       ; Submit before the first movement.
```

### 88:9CA4

Lower the fixed color until all three components reach zero.

```asm
; Source    M   X   Instruction       Interpretation
88:9CA4   8   8   LDA $00CB
88:9CA7   8   8   DEC A             ; Prepare one level less.
88:9CA8   8   8   BMI $88:9CB3      ; Skip the stores if subtracting from zero gave $FF.
88:9CAA   8   8   STA $00CB         ; Write red.
88:9CAD   8   8   STA $00CC         ; Write green.
88:9CB0   8   8   STA $00CD         ; Write blue.
88:9CB3   8   8   JML $8280B4       ; Keep submitting through the reverse ramp.
```

### 88:9CB7

Intro offset four. The first real floor result switches to the landing pose.

```asm
; Source    M   X   Instruction       Interpretation
88:9CB7   8   8   JSL $8281E8       ; Apply vertical acceleration and translate.
88:9CBB   8   8   JSL $848EEA       ; Advance the animation.
88:9CBF   8   8   JSL $8491BE       ; Resolve the current shape against the stage terrain.
88:9CC3   8   8   LDA $2B
88:9CC5   8   8   AND #$04          ; Read only the support bit.
88:9CC7   8   8   BEQ $88:9CE1      ; No floor skips impact setup.
88:9CC9   8   8   LDA #$06
88:9CCB   8   8   STA $02           ; Schedule the landing wait.
88:9CCD   8   8   LDA #$05
88:9CCF   8   8   JSL $848F07       ; Select sequence 5.
88:9CD3   8   8   STZ $2F           ; Clear the reach override.
88:9CD5   8   8   LDA #$4D
88:9CD7   8   8   JSL $8088A2       ; Queue the positional impact command.
88:9CDB   8   8   LDA #$1E
88:9CDD   8   8   JSL $84A333       ; Request 30 vertical shake visits, strength 3 and period 1.
88:9CE1   8   8   JML $8280B4       ; Submit the new pose on landing.
```

### 88:9CE5

Intro offset six. Publish the HP owner only on the terminal landing marker.

```asm
; Source    M   X   Instruction       Interpretation
88:9CE5   8   8   JSL $848EEA       ; Advance the landing pose.
88:9CE9   8   8   LDA $0F
88:9CEB   8   8   BPL $88:9D01      ; Nonnegative markers continue waiting.
88:9CED   8   8   LDA #$08
88:9CEF   8   8   STA $02           ; Select the roar wait.
88:9CF1   8   8   LDA #$04
88:9CF3   8   8   JSL $848F07       ; Start sequence 4 at $DEF0.
88:9CF7   8   8   REP #$20          ; Widen A for the full direct-page base.
88:9CF9  16   8   TDC               ; Read the live actor pointer.
88:9CFA  16   8   STA $1F0E         ; Write both bytes to the meter owner.
88:9CFD  16   8   SEP #$20          ; Restore byte A.
88:9CFF   8   8   STZ $27           ; Initialize displayed HP to zero.
88:9D01   8   8   JML $8280B4       ; Submit.
```

### 88:9D05

Intro offset eight. Wait for the end of sequence 4.

```asm
; Source    M   X   Instruction       Interpretation
88:9D05   8   8   JSL $848EEA       ; Advance the roar.
88:9D09   8   8   LDA $0F
88:9D0B   8   8   BPL $88:9D11      ; Nonnegative markers defer the transition.
88:9D0D   8   8   LDA #$0A
88:9D0F   8   8   STA $02           ; Offset $0A reaches the meter service on the next visit.
88:9D11   8   8   JML $8280B4       ; Return through pose submission.
```

## Sources

- `docs/parity/native-code/x1/x1-spark-mandrill.md`
- `docs/parity/native-code/x1/x1-event-07.md`
- `docs/parity/native-code/x1/x1-shared-849ff2.md`
- `docs/parity/native-code/x1/x1-shared-8087a2.md`
- `docs/parity/native-code/x1/x1-shared-808a45.md`
- `docs/parity/native-code/x1/x1-service-84a333.md`
- `docs/parity/native-code/x1/x1-service-8280b4.md`
- `tools/parity/test_x1_boss_victory.py`
- `XSharp.Bosses.X1/Mandrill.cs`
- `XSharp.Bosses.X1/Controllers/SparkMandrillControl.cs`
- `XSharp/Engine/FadingControl.cs`
- `XSharp/PixelShader.hlsl`
- `XSharp/PaletteShader.hlsl`
- `tools/parity/test_x1_mandrill_admission.py`

## Open questions

- Regression case. The power-plant slot begins at Y=840. Visits 1, 31, 180, 211 and 212 write fixed levels 1, 31, 31, 0 and 0. At 180 marker 1 switches the mask from $AF to $9F, which terminal marker $80 clears at 212. The first movement is 213. The floor corrects the position to Y=930 plus 128 subpixels at 239. The meter pointer appears at 251. The last roar marker is 335. HP reaches $A0 at 399 and the delay hands off to the opening punch at 429.
- The fixed-color operand is subtracted from each eligible five-bit channel. At visit 31 even a white BG input therefore projects to black. Mandrill.cs writes Color.White with FadingLevel equal to Brightness/31. FadingControl.Apply and the two HLSL paths interpolate toward white, which reverses the direction for that input. The managed actor also lacks the observed mask swap in its local fade logic. Verify the final renderer, object palette eligibility and layer order separately.
- The rematch control changes the stage-check byte in the same isolated fixture. It establishes the skip of the power-plant clear test, without asserting the entrance geometry of the fortress. The queue and display probes establish CPU requests, with no device output or real-time synchronization.
