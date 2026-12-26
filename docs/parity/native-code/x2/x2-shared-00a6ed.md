# X2 — Preparing two indirect HDMA pages and waiting for role zero

Entry `$00:A6ED` at file offset `$0026ED` in the unheadered image. In the stage $05 checkpoint-seven continuation, $00:A294 calls this initializer even when the actor request fails. It fills all 256 bytes of each of $7F:E000 and $7F:E100 with $FF. The next long call installs two seven-byte descriptors and two ten-byte indirect lists. The first successful type $6B role zero posts $1F54 on its 38th visit under uninterrupted dispatch. The scene checks that signal before the actor pass, so the first admission is on the following visit. The scene has D=0, DBR=$06, M8/X8. Role zero has D on the allocated slot. The fill itself needs M8, temporarily forces X16 and returns with byte indexes.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Direct page $0000 | $D3 | 2 | Group phase and substep set to two and zero after setup. | `00:A266`, `00:A2A2`, `00:A2A4` |
| Low WRAM | $0000 | 1 | Temporary role selector. | `00:A6C6`, `00:A6D7` |
| Low WRAM | $1E5D | 2 | Camera integer X. | `00:A6DE` |
| Low WRAM | $1E60 | 2 | Camera integer Y. | `00:A6E4` |
| Low WRAM | $00B4 | 1 | Brightness shadow. | `00:A29D` |
| Low WRAM | $00C5 | 1 | Window selection shadow. | `15:F933` |
| Low WRAM | $00C8 | 1 | Window logic shadow. | `15:F938` |
| Low WRAM | $00C9..00CD | 5 | Role-zero shadows. The $CA byte alternates between $20 and $A0. | `2F:F8A5`, `2F:F8AA`, `2F:F8AF`, `2F:F8B2`, `2F:F8B5`, `2F:F8DE`, `2F:F8F0` |
| Low WRAM | $08D1 | 14 | Channel seven and channel six descriptors at a seven-byte stride. | `15:F941`, `15:F947` |
| Low WRAM | $0952 | 20 | Staging area for two ten-byte lists. NMI publishes them to $0902 and $090C. | `15:F94D`, `15:F953` |
| Low WRAM | $1F54 | 1 | Set to one by the first role-zero handshake. | `2F:F90D` |
| Bank $7F | $E000 | 256 | Indirect bytes for $2126. | `00:A6F4` |
| Bank $7F | $E100 | 256 | Indirect bytes for $2127. | `00:A6F8` |
| Type 3 slot | +$00 | 1 | Claimed low header byte. | `00:A6CF` |
| Type 3 slot | +$01 | 1 | Main actor offset. | `2F:F89A`, `2F:F8BA` |
| Type 3 slot | +$02 | 1 | Pulse number times two, then signal offset six. | `2F:F8BC`, `2F:F8C1`, `2F:F900`, `2F:F902` |
| Type 3 slot | +$03 | 1 | Pulse substep offset, then a boolean for the signal writer. | `2F:F8BE`, `2F:F8D1`, `2F:F8E7`, `2F:F8F9`, `2F:F904`, `2F:F907`, `2F:F914` |
| Type 3 slot | +$05 | 2 | Initial integer X. | `00:A6E1` |
| Type 3 slot | +$08 | 2 | Initial integer Y. | `00:A6E7` |
| Type 3 slot | +$0A | 1 | Actor type $6B. | `00:A6D4` |
| Type 3 slot | +$0B | 1 | Role byte. | `00:A6DA`, `2F:F887` |
| Type 3 slot | +$33 | 1 | Shared 3, 8 and 120 countdown byte. | `2F:F8E3`, `2F:F8EA`, `2F:F8F5`, `2F:F8FC`, `2F:F912`, `2F:F917` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `06:DD12` | `02 09 00` | encoded | `00:0902` | `15:F947` | Channel 7 live pointer list in low WRAM. |
| `06:DD33` | `00 E0` | `7F` | `7F:E000` | `15:F953` | Channel 7 segment 1. The descriptor supplies indirect bank $7F. |
| `06:DD36` | `78 E0` | `7F` | `7F:E078` | `15:F953` | Channel 7 segment 2. The descriptor supplies indirect bank $7F. |
| `06:DD39` | `F0 E0` | `7F` | `7F:E0F0` | `15:F953` | Channel 7 segment 3. The descriptor supplies indirect bank $7F. |
| `06:DD19` | `0C 09 00` | encoded | `00:090C` | `15:F947` | Channel 6 live pointer list in low WRAM. |
| `06:DD3D` | `00 E1` | `7F` | `7F:E100` | `15:F953` | Channel 6 segment 1. The descriptor supplies indirect bank $7F. |
| `06:DD40` | `78 E1` | `7F` | `7F:E178` | `15:F953` | Channel 6 segment 2. The descriptor supplies indirect bank $7F. |
| `06:DD43` | `F0 E1` | `7F` | `7F:E1F0` | `15:F953` | Channel 6 segment 3. The descriptor supplies indirect bank $7F. |
| `2F:F88C` | `9A F8` | `2F` | `2F:F89A` | `2F:F889` | Role zero enters the controller. |
| `2F:F89F` | `A5 F8` | `2F` | `2F:F8A5` | `2F:F89C` | Initialize the role. |
| `2F:F8A1` | `C1 F8` | `2F` | `2F:F8C1` | `2F:F89C` | Dispatch once per actor visit. |
| `2F:F8C7` | `D1 F8` | `2F` | `2F:F8D1` | `2F:F8C3` | Pulse 1 of three. |
| `2F:F8C9` | `D1 F8` | `2F` | `2F:F8D1` | `2F:F8C3` | Pulse 2 of three. |
| `2F:F8CB` | `D1 F8` | `2F` | `2F:F8D1` | `2F:F8C3` | Pulse 3 of three. |
| `2F:F8CD` | `07 F9` | `2F` | `2F:F907` | `2F:F8C3` | Signal writer. |
| `2F:F8D6` | `DC F8` | `2F` | `2F:F8DC` | `2F:F8D3` | Begin a pulse. |
| `2F:F8D8` | `EA F8` | `2F` | `2F:F8EA` | `2F:F8D3` | First countdown. |
| `2F:F8DA` | `FC F8` | `2F` | `2F:F8FC` | `2F:F8D3` | Second countdown. |
| `00:A292` | `C6 A6` | `00` | `00:A6C6` | `00:A291` | Try to create a type $6B actor with role zero at the camera position. |
| `00:A295` | `ED A6` | `00` | `00:A6ED` | `00:A294` | Fill both indirect pages, whether or not there is a new actor. |
| `00:A298` | `2C F9 15` | encoded | `15:F92C` | `00:A297` | Install the two channel records and their pointer lists. |
| `00:A6CA` | `E5 DA 00` | encoded | `00:DAE5` | `00:A6C9` | Search fifteen $40-byte records starting at $0D18. A zero header word returns Z set with X16 and M8. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:DD0F` | `035D0F` | `15:F947` | 14 | 1 | 1 | 14 | Two records with enable one, DMAP $40, BBAD $26 and $27, lists in bank zero and indirect bank $7F. |
| `06:DD32` | `035D32` | `15:F953` | 20 | 1 | 1 | 20 | Two terminated lists. Counts $F8,$F8,$90 request 120,120,16 single-byte indirect transfers at page offsets $00,$78,$F0. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:A266

Checkpoint-seven continuation from the existing mode-six review.

```asm
; Source    M   X   Instruction       Interpretation
00:A266   8   8   LDA $D4           ; D4 was incremented after loading the initial checkpoint.
00:A268   8   8   BNE $00:A28F      ; Nonzero skips all of that preparation on this visit.
```

### 00:A28F

The setup continues independently of allocation success.

```asm
; Source    M   X   Instruction       Interpretation
00:A28F   8   8   LDA #$00
00:A291   8   8   JSR $A6C6         ; Try to create a type $6B actor with role zero at the camera position.
00:A294   8   8   JSR $A6ED         ; Fill both indirect pages, whether or not there is a new actor.
00:A297   8   8   JSL $15F92C       ; Install the two channel records and their pointer lists.
00:A29B   8   8   LDA #$0F
00:A29D   8   8   STA $00B4         ; Set the brightness shadow to fifteen.
00:A2A0   8   8   LDA #$02
00:A2A2   8   8   STA $D3           ; Select the waiting phase.
00:A2A4   8   8   STZ $D4           ; Reset the substate offset before the next dispatch.
00:A2A6   8   8   RTS
```

### 00:A6C6

First-free allocation. The same helper receives three further roles later.

```asm
; Source    M   X   Instruction       Interpretation
00:A6C6   8   8   STA $0000         ; Remember the role across allocation.
00:A6C9   8   8   JSL $00DAE5       ; Search fifteen $40-byte records starting at $0D18. A zero header word returns Z set with X16 and M8.
```

### 00:A6CD

The allocator returns a word index on both paths.

```asm
; Source    M   X   Instruction       Interpretation
00:A6CD   8  16   BNE $00:A6EA      ; Failure leaves A=1, Z clear and no slot to initialize.
00:A6CF   8  16   INC $0000,X       ; Claim the first free word by incrementing its low byte.
00:A6D2   8  16   LDA #$6B
00:A6D4   8  16   STA $000A,X       ; Write ID $6B to slot offset $0A.
00:A6D7   8  16   LDA $0000
00:A6DA   8  16   STA $0B,X         ; Store the role at D + X + $0B. This access requires D=0.
00:A6DC   8  16   REP #$20
00:A6DE  16  16   LDA $1E5D
00:A6E1  16  16   STA $0005,X       ; Use the camera integer X as the starting coordinate.
00:A6E4  16  16   LDA $1E60
00:A6E7  16  16   STA $0008,X       ; Use the camera integer Y as the second coordinate.
```

### 00:A6EA

Both routes return with byte widths. Only success arrives with M16.

```asm
; Source    M   X   Instruction       Interpretation
00:A6EA  16  16   SEP #$30          ; Force byte A and indexes. The caller ignores the flags.
00:A6EC   8   8   RTS               ; Resume setup.
```

### 00:A6ED

Descending paired fill. D and DBR are irrelevant to the two long destinations.

```asm
; Source    M   X   Instruction       Interpretation
00:A6ED   8   8   REP #$10          ; Widen both indexes while retaining byte A.
00:A6EF   8  16   LDA #$FF
00:A6F1   8  16   LDX #$00FF        ; Start with offset 255.
00:A6F4   8  16   STA $7FE000,X     ; Set the first window byte for this offset.
00:A6F8   8  16   STA $7FE100,X     ; Write the matching second byte before decrementing.
00:A6FC   8  16   DEX
00:A6FD   8  16   BPL $00:A6F4      ; Branch on the signed 16-bit result. The final DEX leaves X=$FFFF, N set and Z clear.
00:A6FF   8  16   SEP #$10          ; Truncate X and Y to bytes.
00:A701   8   8   RTS               ; Return A=X=$FF, Y low unchanged, C and V preserved.
```

### 15:F92C

Indirect HDMA setup after the page fill.

```asm
; Source    M   X   Instruction       Interpretation
15:F92C   8   8   LDA #$13
15:F92E   8   8   STA $212E         ; Write main-screen window mask $13 to TMW now.
15:F931   8   8   LDA #$33
15:F933   8   8   STA $00C5         ; Set window selection shadow $C5 to $33.
15:F936   8   8   LDA #$03
15:F938   8   8   STA $00C8         ; Set window logic shadow $C8 to three.
15:F93B   8   8   REP #$30
15:F93D  16  16   PHB               ; Preserve the data bank across both block moves.
15:F93E  16  16   LDX #$DD0F
15:F941  16  16   LDY #$08D1
15:F944  16  16   LDA #$000D
15:F947  16  16   MVN $06,$00       ; Copy 14 bytes from $06:DD0F to $00:08D1. Two mode-zero indirect channels target $2126 and $2127.
15:F94A  16  16   LDX #$DD32
15:F94D  16  16   LDY #$0952
15:F950  16  16   LDA #$0013
15:F953  16  16   MVN $06,$00       ; Copy 20 bytes from $06:DD32 to $00:0952. The live addresses are $0902 and $090C after NMI publication.
15:F956  16  16   PLB               ; Restore DBR before narrowing the registers.
15:F957  16  16   SEP #$30
15:F959   8   8   RTL               ; Return to bank zero. X=$46 and Y=$66 are the low bytes of the post-copy addresses.
```

### 2F:F887

Role dispatch under the allocated direct page.

```asm
; Source    M   X   Instruction       Interpretation
2F:F887   8   8   LDX $0B           ; The continuation requested role zero.
2F:F889   8   8   JMP ($F88C,X)     ; Index the program-bank word table by this byte offset.
```

### 2F:F89A

Main actor phase.

```asm
; Source    M   X   Instruction       Interpretation
2F:F89A   8   8   LDX $01           ; The allocation leaves the high header byte zero.
2F:F89C   8   8   JMP ($F89F,X)     ; Offset zero initializes, offset two runs the signal sequence.
```

### 2F:F8A5

First role-zero visit initializes five shadows.

```asm
; Source    M   X   Instruction       Interpretation
2F:F8A5   8   8   STZ $00C9         ; Clear the first global shadow regardless of D.
2F:F8A8   8   8   LDA #$A0
2F:F8AA   8   8   STA $00CA         ; Start $CA at $A0.
2F:F8AD   8   8   LDA #$1F
2F:F8AF   8   8   STA $00CB         ; Write $1F to all three following shadows.
2F:F8B2   8   8   STA $00CC
2F:F8B5   8   8   STA $00CD
2F:F8B8   8   8   LDA #$02
2F:F8BA   8   8   STA $01           ; Select the active phase and zero both nested offsets.
2F:F8BC   8   8   STZ $02
2F:F8BE   8   8   STZ $03
2F:F8C0   8   8   RTL               ; Return without advancing a pulse yet.
```

### 2F:F8C1

Nested action dispatch.

```asm
; Source    M   X   Instruction       Interpretation
2F:F8C1   8   8   LDX $02
2F:F8C3   8   8   JSR ($F8C7,X)     ; Offsets zero, two and four share the same pulse handler. Six reaches the gate writer.
2F:F8C6   8   8   RTL               ; Return after one substep.
```

### 2F:F8D1

Each pulse has three substeps.

```asm
; Source    M   X   Instruction       Interpretation
2F:F8D1   8   8   LDX $03
2F:F8D3   8   8   JMP ($F8D6,X)     ; Jump indirectly, retaining the short return address.
```

### 2F:F8DC

One visit begins the pulse.

```asm
; Source    M   X   Instruction       Interpretation
2F:F8DC   8   8   LDA #$20
2F:F8DE   8   8   STA $00CA         ; Set the global shadow to $20.
2F:F8E1   8   8   LDA #$03
2F:F8E3   8   8   STA $33           ; Start a three-visit wait.
2F:F8E5   8   8   LDA #$02
2F:F8E7   8   8   STA $03           ; Select the first decrement.
2F:F8E9   8   8   RTS
```

### 2F:F8EA

Three visits.

```asm
; Source    M   X   Instruction       Interpretation
2F:F8EA   8   8   DEC $33
2F:F8EC   8   8   BNE $2F:F8FB      ; Preserve the phase while the byte remains nonzero.
2F:F8EE   8   8   LDA #$A0
2F:F8F0   8   8   STA $00CA         ; Restore $A0 to the shadow.
2F:F8F3   8   8   LDA #$08
2F:F8F5   8   8   STA $33           ; Load eight visits for the second countdown.
2F:F8F7   8   8   LDA #$04
2F:F8F9   8   8   STA $03           ; Select the second decrement.
2F:F8FB   8   8   RTS
```

### 2F:F8FC

Eight visits. The final visit advances the outer selector.

```asm
; Source    M   X   Instruction       Interpretation
2F:F8FC   8   8   DEC $33
2F:F8FE   8   8   BNE $2F:F906      ; Only the final decrement advances.
2F:F900   8   8   INC $02           ; Increment twice to move by one word.
2F:F902   8   8   INC $02
2F:F904   8   8   STZ $03           ; Restart the nested selector at zero.
2F:F906   8   8   RTS
```

### 2F:F907

Following the third pulse, visit 38 signals the scene.

```asm
; Source    M   X   Instruction       Interpretation
2F:F907   8   8   LDA $03
2F:F909   8   8   BNE $2F:F917      ; A later visit runs the new countdown.
2F:F90B   8   8   LDA #$01
2F:F90D   8   8   STA $1F54         ; Post one after the current scene gate was already tested.
2F:F910   8   8   LDA #$78
2F:F912   8   8   STA $33           ; Set the subsequent wait to 120.
2F:F914   8   8   INC $03           ; Increment the nested byte once, used here as a boolean.
2F:F916   8   8   RTS
```

### 2F:F917

The admission visit also runs the actor again.

```asm
; Source    M   X   Instruction       Interpretation
2F:F917   8   8   DEC $33           ; Decrement 120 to 119 on the observed handoff.
2F:F919   8   8   BNE $2F:F925      ; The nonzero path returns. Later actor phases are outside this gate review.
```

## Sources

- `docs/parity/native-code/x2/x2-additional-checkpoints-05.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-03.md`
- `docs/parity/native-code/x2/x2-shared-0085f7.md`
- `docs/parity/native-code/x2/x2-service-7e2043.md`
- `docs/parity/native-code/x2/x2-shared-008a8d.md`
- `docs/parity/native-dispatch/x2.md`
- `XSharpShared/Graphics/Snes/SnesHdmaTable.cs`
- `XSharpShared/Engine/Players/X2/X2GigaWindowControl.cs`
- `tools/parity/test_x2_bank00_services.py`

## Open questions

- SnesHdmaTable.Decode consumes direct data following each line count. Both channel records here set the indirect bit. The next two bytes are a pointer into bank $7F. X2GigaWindowControl.Step uses a separate set of window buffers and configurations. Passing the indirect lists straight to the direct decoder would misinterpret pointer bytes as register values.
- Regression with all 15 header words nonzero still fills the pages and stages the descriptors. Two further visits with a clear signal remain in the wait. There is no local retry. With an empty pool, the first slot runs the three 12-visit intervals after initialization. Its 38th call sets the signal and the next scene visit seeds height two. This test inhibits the player and stops before display packing.
- The NMI probes execute the reset copy, $7E:2156 and $7E:2314 separately. They verify channel and pointer writes with other channels disabled. Visible lines, partial initialization on interruption and full-pool recovery require live evidence. See x2-shared-00a702 for the subsequent page edits and phase durations.
