# X2 — Detached Pararoid script selection, jump launch and wait

Entry `$01:C48F` at file offset `$00C48F` in the unheadered image. X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. Type 3 ID $12, D=$0D58 in the second-room replay, DBR=$06, M8/X8, decimal clear. After the release at $01:C918 the dispatcher at $01:C477 selects action four. Script offset seven survives, so the first landing advances to index eight and returns to action zero. The next action uses the high-byte low nibble of the returned accumulator. The two committed RNG bytes alone do not give that nibble. All these actions return to a shared animation advance at $01:C47A.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| ID $12 direct page | +$02 | 1 | Even action selector for $01:C477. | `01:C4B5`, `01:C97A` |
| ID $12 direct page | +$03 | 1 | Step offset within the chosen action. | `01:C4B8`, `01:C4EF`, `01:C526`, `01:C726`, `01:C97C` |
| ID $12 direct page | +$05 | 2 | Body integer X used for facing. | `01:C498` |
| ID $12 direct page | +$11 | 1 | Bit six selects positive horizontal movement. | `01:C491`, `01:C4A0`, `01:C4C9`, `01:C500`, `01:C535` |
| ID $12 direct page | +$1A | 2 | Signed horizontal velocity, 320 in either direction. | `01:C4D7`, `01:C50E`, `01:C543` |
| ID $12 direct page | +$1C | 2 | Signed upward velocity, 1024 for two and 1280 for four and six. | `01:C4DC`, `01:C513`, `01:C548` |
| ID $12 direct page | +$1E | 1 | Gravity per integration. | `01:C4E8`, `01:C51F`, `01:C554` |
| ID $12 direct page | +$2F | 1 | Terrain behavior byte during launch. | `01:C4C7`, `01:C4FE`, `01:C533` |
| ID $12 direct page | +$36 | 1 | Action ten delay byte. | `01:C73B`, `01:C73D` |
| ID $12 direct page | +$39 | 1 | Subordinate animation and motion gate. | `01:C97E` |
| ID $12 direct page | +$3A | 1 | Base byte index into $06:C37A. | `01:C4AF`, `01:C974` |
| ID $12 direct page | +$3B | 1 | Byte cursor relative to the base. | `01:C4A2`, `01:C96F`, `01:C971` |
| Low WRAM | $09DD | 2 | Player X. | `01:C495` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `01:C4BD` | `C5 C4` | `01` | `01:C4C5` | `01:C4BA` | Byte offset $00. Initialize movement. |
| `01:C4BF` | `B5 C7` | `01` | `01:C7B5` | `01:C4BA` | Byte offset $02. Wait for the marker, then rise. |
| `01:C4C1` | `45 C7` | `01` | `01:C745` | `01:C4BA` | Byte offset $04. Fall and test landing. |
| `01:C4C3` | `89 C7` | `01` | `01:C789` | `01:C4BA` | Byte offset $06. Wait for the landing marker. |
| `01:C4F4` | `FC C4` | `01` | `01:C4FC` | `01:C4F1` | Byte offset $00. Initialize movement. |
| `01:C4F6` | `B5 C7` | `01` | `01:C7B5` | `01:C4F1` | Byte offset $02. Wait for the marker, then rise. |
| `01:C4F8` | `45 C7` | `01` | `01:C745` | `01:C4F1` | Byte offset $04. Fall and test landing. |
| `01:C4FA` | `89 C7` | `01` | `01:C789` | `01:C4F1` | Byte offset $06. Wait for the landing marker. |
| `01:C52B` | `31 C5` | `01` | `01:C531` | `01:C528` | Byte offset $00. Initialize movement. |
| `01:C52D` | `B5 C7` | `01` | `01:C7B5` | `01:C528` | Byte offset $02. Wait for the marker, then rise. |
| `01:C52F` | `5B C5` | `01` | `01:C55B` | `01:C528` | Byte offset $04. Wait at the apex, then move towards the exit. |
| `01:C72B` | `2F C7` | `01` | `01:C72F` | `01:C728` | Byte offset $00. Initialize. |
| `01:C72D` | `3D C7` | `01` | `01:C73D` | `01:C728` | Byte offset $02. Count down. |
| `01:C4A5` | `42 CB 08` | encoded | `08:CB42` | `01:C4A4` | Advance the common RNG. B holds the low byte of three times the old word. |
| `01:C4E3` | `90 C6 08` | encoded | `08:C690` | `01:C4E2` | Select animation $0D for the marker wait. |
| `01:C51A` | `90 C6 08` | encoded | `08:C690` | `01:C519` | Select animation $0D for the marker wait. |
| `01:C54F` | `90 C6 08` | encoded | `08:C690` | `01:C54E` | Select animation $0D for the marker wait. |
| `01:C732` | `90 C6 08` | encoded | `08:C690` | `01:C731` | Select animation $18. |
| `01:C742` | `6F C9` | `01` | `01:C96F` | `01:C741` | Move to the next program byte on zero. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:C36A` | `03436A` | `01:C4AC` | 16 | 1 | 1 | 16 | All starting nibbles, mapped to four program offsets. |
| `06:C37A` | `03437A` | `01:C4B2` | 1 | 1 | 1 | 1 | First byte of the program 2, 2, 4, 0. |
| `06:C37B` | `03437B` | `01:C977` | 3 | 1 | 1 | 3 | Operand `06:C37A`, first byte index 1. Continuation through the zero terminator of 2, 2, 4, 0. |
| `06:C37E` | `03437E` | `01:C4B2` | 1 | 1 | 1 | 1 | Operand `06:C37A`, first byte index 4. First byte of the program 2, 0. |
| `06:C37F` | `03437F` | `01:C977` | 1 | 1 | 1 | 1 | Operand `06:C37A`, first byte index 5. Continuation through the zero terminator of 2, 0. |
| `06:C380` | `034380` | `01:C4B2` | 1 | 1 | 1 | 1 | Operand `06:C37A`, first byte index 6. First byte of the program 6, 8, 0. |
| `06:C381` | `034381` | `01:C977` | 2 | 1 | 1 | 2 | Operand `06:C37A`, first byte index 7. Continuation through the zero terminator of 6, 8, 0. |
| `06:C383` | `034383` | `01:C4B2` | 1 | 1 | 1 | 1 | Operand `06:C37A`, first byte index 9. First byte of the program 10, 0. |
| `06:C384` | `034384` | `01:C977` | 1 | 1 | 1 | 1 | Operand `06:C37A`, first byte index 10. Continuation through the zero terminator of 10, 0. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 01:C48F

Face the player, reset the cursor and select a script using the returned B byte.

```asm
; Source    M   X   Instruction       Interpretation
01:C48F   8   8   LDA #$40
01:C491   8   8   TSB $11           ; Preset bit six to face right.
01:C493   8   8   REP #$20
01:C495  16   8   LDA $09DD
01:C498  16   8   CMP $05           ; Unsigned player X minus integer body X. SEP preserves carry.
01:C49A  16   8   SEP #$20
01:C49C   8   8   BCS $01:C4A2      ; Equality remains rightward.
01:C49E   8   8   LDA #$40
01:C4A0   8   8   TRB $11           ; Clear bit six for a strictly smaller player X.
01:C4A2   8   8   STZ $3B           ; Reset the script-relative cursor.
01:C4A4   8   8   JSL $08CB42       ; Advance the common RNG. B holds the low byte of three times the old word.
01:C4A8   8   8   XBA               ; Swap B into the active low byte without widening M.
01:C4A9   8   8   AND #$0F          ; Use all sixteen nibble values.
01:C4AB   8   8   TAX
01:C4AC   8   8   LDA $C36A,X       ; DBR=$06. Select base 0, 4, 6 or 9 with multiplicities 4, 2, 8 and 2.
01:C4AF   8   8   STA $3A           ; Retain the base for $C96F.
01:C4B1   8   8   TAX
01:C4B2   8   8   LDA $C37A,X       ; Load the initial action at this base.
01:C4B5   8   8   STA $02           ; Store the even byte offset for the next dispatch.
01:C4B7   8   8   RTS
```

### 01:C4B8

Dispatch the short jump by step.

```asm
; Source    M   X   Instruction       Interpretation
01:C4B8   8   8   LDX $03           ; X is the byte offset in the step table.
01:C4BA   8   8   JMP ($C4BD,X)     ; Tail dispatch. No extra return address is pushed.
```

### 01:C4EF

Dispatch the high jump by step.

```asm
; Source    M   X   Instruction       Interpretation
01:C4EF   8   8   LDX $03           ; Action four also follows the first release.
01:C4F1   8   8   JMP ($C4F4,X)     ; Share all three later steps with the short jump.
```

### 01:C526

Dispatch the jump leading to flight.

```asm
; Source    M   X   Instruction       Interpretation
01:C526   8   8   LDX $03           ; Use step zero, two or four.
01:C528   8   8   JMP ($C52B,X)     ; Step four changes to the exit path at $C55B.
```

### 01:C4C5

Set up the 1024-unit jump without integrating on the launch call.

```asm
; Source    M   X   Instruction       Interpretation
01:C4C5   8   8   LDA #$01
01:C4C7   8   8   STA $2F           ; Set the actor terrain mode byte to one.
01:C4C9   8   8   LDA $11
01:C4CB   8   8   ASL A
01:C4CC   8   8   ASL A             ; The second shift puts facing bit six into carry.
01:C4CD   8   8   REP #$20
01:C4CF  16   8   LDA #$0140
01:C4D2  16   8   BCS $01:C4D7      ; REP changes only M. Preserve positive $0140 on carry set.
01:C4D4  16   8   LDA #$FEC0
01:C4D7  16   8   STA $1A           ; Write signed horizontal speed +320 or -320.
01:C4D9  16   8   LDA #$0400
01:C4DC  16   8   STA $1C           ; Write upward speed 1024 in 1/256 pixels.
01:C4DE  16   8   SEP #$20
01:C4E0   8   8   LDA #$0D
01:C4E2   8   8   JSL $08C690       ; Select animation $0D for the marker wait.
01:C4E6   8   8   LDA #$30
01:C4E8   8   8   STA $1E           ; Use gravity 48 on subsequent moves.
01:C4EA   8   8   INC $03
01:C4EC   8   8   INC $03           ; Finish incrementing the step byte to two.
01:C4EE   8   8   RTS
```

### 01:C4FC

Set up the 1280-unit jump without integrating on the launch call.

```asm
; Source    M   X   Instruction       Interpretation
01:C4FC   8   8   LDA #$01
01:C4FE   8   8   STA $2F           ; Set the actor terrain mode byte to one.
01:C500   8   8   LDA $11
01:C502   8   8   ASL A
01:C503   8   8   ASL A             ; The second shift puts facing bit six into carry.
01:C504   8   8   REP #$20
01:C506  16   8   LDA #$0140
01:C509  16   8   BCS $01:C50E      ; REP changes only M. Preserve positive $0140 on carry set.
01:C50B  16   8   LDA #$FEC0
01:C50E  16   8   STA $1A           ; Write signed horizontal speed +320 or -320.
01:C510  16   8   LDA #$0500
01:C513  16   8   STA $1C           ; Write upward speed 1280 in 1/256 pixels.
01:C515  16   8   SEP #$20
01:C517   8   8   LDA #$0D
01:C519   8   8   JSL $08C690       ; Select animation $0D for the marker wait.
01:C51D   8   8   LDA #$30
01:C51F   8   8   STA $1E           ; Use gravity 48 on subsequent moves.
01:C521   8   8   INC $03
01:C523   8   8   INC $03           ; Finish incrementing the step byte to two.
01:C525   8   8   RTS
```

### 01:C531

Set up the 1280-unit jump without integrating on the launch call.

```asm
; Source    M   X   Instruction       Interpretation
01:C531   8   8   LDA #$01
01:C533   8   8   STA $2F           ; Set the actor terrain mode byte to one.
01:C535   8   8   LDA $11
01:C537   8   8   ASL A
01:C538   8   8   ASL A             ; The second shift puts facing bit six into carry.
01:C539   8   8   REP #$20
01:C53B  16   8   LDA #$0140
01:C53E  16   8   BCS $01:C543      ; REP changes only M. Preserve positive $0140 on carry set.
01:C540  16   8   LDA #$FEC0
01:C543  16   8   STA $1A           ; Write signed horizontal speed +320 or -320.
01:C545  16   8   LDA #$0500
01:C548  16   8   STA $1C           ; Write upward speed 1280 in 1/256 pixels.
01:C54A  16   8   SEP #$20
01:C54C   8   8   LDA #$0D
01:C54E   8   8   JSL $08C690       ; Select animation $0D for the marker wait.
01:C552   8   8   LDA #$30
01:C554   8   8   STA $1E           ; Use gravity 48 on subsequent moves.
01:C556   8   8   INC $03
01:C558   8   8   INC $03           ; Finish incrementing the step byte to two.
01:C55A   8   8   RTS
```

### 01:C726

Dispatch action ten by step.

```asm
; Source    M   X   Instruction       Interpretation
01:C726   8   8   LDX $03           ; Step zero initializes. Step two decrements.
01:C728   8   8   JMP ($C72B,X)     ; Tail dispatch into the delay.
```

### 01:C72F

Wait exactly forty calls without an RNG request.

```asm
; Source    M   X   Instruction       Interpretation
01:C72F   8   8   LDA #$18
01:C731   8   8   JSL $08C690       ; Select animation $18.
01:C735   8   8   INC $03
01:C737   8   8   INC $03           ; Advance the step by two.
01:C739   8   8   LDA #$28
01:C73B   8   8   STA $36           ; Load 40.
01:C73D   8   8   DEC $36           ; Fall through to the first decrement immediately.
01:C73F   8   8   BNE $01:C744
01:C741   8   8   JSR $C96F         ; Move to the next program byte on zero.
01:C744   8   8   RTS
```

### 01:C96F

Advance one script byte and clear both subordinate dispatch indices.

```asm
; Source    M   X   Instruction       Interpretation
01:C96F   8   8   INC $3B           ; Increment the cursor before forming the index.
01:C971   8   8   LDA $3B
01:C973   8   8   CLC
01:C974   8   8   ADC $3A           ; Add the saved base in byte mode with carry explicitly clear.
01:C976   8   8   TAX
01:C977   8   8   LDA $C37A,X       ; Read the next action byte under DBR=$06.
01:C97A   8   8   STA $02           ; A zero action schedules a fresh choice on the following visit.
01:C97C   8   8   STZ $03           ; Reset step.
01:C97E   8   8   STZ $39           ; Reset gate.
01:C980   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-actor-pararoid-s38.md`
- `docs/parity/native-code/x2/x2-shared-01c918.md`
- `docs/parity/native-code/x2/x2-pool-f653-16.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `docs/parity/native-code/x2/x2-shared-01c9d9.md`
- `docs/enemies/native/pararoid-s38-source.json`
- `tools/bizhawk/MMX2_PararoidS38_Capture.lua`
- `docs/enemies/native/captures/pararoid-s38-free-body.csv`
- `docs/enemies/native/captures/pararoid-s38-free-body-rng.csv`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38Free.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38FreeMotion.cs`
- `XSharp.Tests/PararoidS38FreeMotionTests.cs`
- `tools/parity/native_pararoid_choice.py`
- `XSharp/Engine/RNG.cs`
- `tools/parity/test_x2_pararoid_release.py`
- `tools/parity/test_x2_pararoid_free.py`

## Open questions

- test_x2_pararoid_free.py starts from the archived second-room detachment at frame 19040 and executes the ordinary type 3 dispatcher and following small-object scan. The fixture reproduces 16 body fields on all 551 visits through 19591, including all ten recorded body draw values and sites. It supplies archived player coordinates and the original foreground, without replaying player attacks or damage. The RNG runs continuously through 19188. Starting at the end of 19189, 26 frame boundaries require the observed seed for the following pass. No caller attribution is inferred for those extra advances.
- At 19124 the native draw returns $31BE while WRAM stores $03BE. Both nibbles select script 0, action 2. Removing the $15/0A emitter changes the accumulator to $2995 and WRAM to $3295. These select different scripts, 6 and 0 respectively. At 19342 with synchronized entry state the real values $16F6 and $44F6 select scripts 6 and 4, hence actions 6 and 2.
- PararoidS38Free.Advance passes NextValue to the controller. PararoidS38FreeMotionTests supplies captured accumulator words and thus bypasses this distinction. native_pararoid_choice.py separately tests the controller with both return conventions and the terminal emission schedule. On 19343 the short jump has upward speed 1024 instead of 1280. The supplied schedule and isolated controller do not measure whole-engine RNG or the live entity order.
- The first-room release probes already exercise the index-four route. Controlled seed inputs cover all 16 starting nibbles and the otherwise absent 40-call wait. x2-shared-01c745 covers the common motion and landing predicate. x2-shared-01c55b covers action six after reaching its apex. Bytes beyond the tested program endings are not assigned to additional random paths.
