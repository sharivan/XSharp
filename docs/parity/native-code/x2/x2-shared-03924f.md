# X2 — Sea Canthller wide sweep, camera-gated acquisition and Cx4 aim inputs

Entry `$03:924F` at file offset `$01924F` in the unheadered image. This continuation follows the wide heading step, Cx4 command $22, alternate-buffer copy and HDMA enable at $03:9233. D addresses subtype-one part $2A, DBR=$06, binary arithmetic, A and indices eight bits. The branch at $03:9252 gates both the periodic command and the entire acquisition test. For ordinary camera positions the part origin must be inside (cameraX,cameraX+256] and (cameraY,cameraY+224]. A visible visit can request Cx4 command $1F with X input partX+23−playerX and Y input playerY−partY−21. For a result under 256, acquisition accepts (heading−16,heading+16].

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Child type 3 ID $2A | $03 | 1 | Narrow phase selection. | `03:92AE` |
| Child type 3 ID $2A | $05 | 2 | Integer part X before applying the separate aim offset. | `03:9274`, `03:94EB`, `03:94F3`, `03:959A` |
| Child type 3 ID $2A | $08 | 2 | Integer part Y. | `03:94FA`, `03:9502`, `03:95AB` |
| Child type 3 ID $2A | $1E | 2 | Turn and heading initialized from the player side. | `03:9269`, `03:926D`, `03:927C`, `03:9280`, `03:951B` |
| Child type 3 ID $2A | $33 | 2 | Link to the parent. | `03:92A5` |
| Child type 3 ID $2A | $37 | 1 | Reversal count reset on acquisition. | `03:9282` |
| Child type 3 ID $2A | $38 | 1 | Scratch holds only an angle accepted by the word bound. | `03:9519`, `03:9522`, `03:9529` |
| Body type 3 ID $29 | $3B | 1 | Command $40 for a new lock. | `03:92A7` |
| Low WRAM | $00CB | 3 | Live color-control triplet. | `03:9284`, `03:928A`, `03:9290`, `03:9298`, `03:929B`, `03:929E` |
| Low WRAM | $09CC | 1 | Low seven bits govern the wide sweep command. | `03:9254` |
| Low WRAM | $09DD | 2 | Player integer X, used differently for aim and initial heading. | `03:9271`, `03:95A1` |
| Low WRAM | $09E0 | 2 | Player integer Y for aim. | `03:95A7` |
| Low WRAM | $1E5D | 2 | Camera X in pixels. | `03:94E8` |
| Low WRAM | $1E60 | 2 | Camera Y in pixels. | `03:94F7` |
| Low WRAM | $1F5F | 3 | Saved triplet for later shutdown or release. | `03:9287`, `03:928D`, `03:9293` |
| Cx4 ports | $7F80 | 6 | Two low words with their third bytes cleared. | `03:95A4`, `03:95B1`, `03:95B6`, `03:95B9` |
| Cx4 ports | $7F86 | 2 | Returned angle consumed as an unsigned word. | `03:950F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:9250` | `E6 94` | `03` | `03:94E6` | `03:924F` | Test the part center against the camera references. |
| `03:925E` | `1E 85 00` | encoded | `00:851E` | `03:925D` | Submit CPU command $73 on residue zero. |
| `03:9262` | `08 95` | `03` | `03:9508` | `03:9261` | Sample the player angle regardless of whether the cue was sent. |
| `03:950B` | `96 95` | `03` | `03:9596` | `03:950A` | Issue the common Cx4 aim request. |
| `03:95C1` | `83 26 7E` | encoded | `7E:2683` | `03:95C0` | Send command $1F through the relocated service. The caller reads $7F86. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:924F

Post-draw camera gate.

```asm
; Source    M   X   Instruction       Interpretation
03:924F   8   8   JSR $94E6         ; Test the part center against the camera references.
03:9252   8   8   BNE $03:9266      ; A miss returns before the periodic cue and the angular sample.
03:9254   8   8   LDA $09CC
03:9257   8   8   AND #$7F          ; On visible visits test the low seven frame bits.
03:9259   8   8   BNE $03:9261
03:925B   8   8   LDA #$73
03:925D   8   8   JSL $00851E       ; Submit CPU command $73 on residue zero.
03:9261   8   8   JSR $9508         ; Sample the player angle regardless of whether the cue was sent.
03:9264   8   8   BEQ $03:9267      ; Z set selects capture.
03:9266   8   8   RTS
```

### 03:9267

Commit acquisition and save color state.

```asm
; Source    M   X   Instruction       Interpretation
03:9267   8   8   LDA #$E0
03:9269   8   8   STA $1F           ; Default to heading 224 and turn −2 for a player to the left.
03:926B   8   8   LDA #$FE
03:926D   8   8   STA $1E
03:926F   8   8   REP #$20
03:9271  16   8   LDA $09DD
03:9274  16   8   CMP $05           ; Use the two integer X coordinates without the aim offset.
03:9276  16   8   SEP #$20
03:9278   8   8   BCC $03:9282      ; Carry clear keeps the default pair.
03:927A   8   8   LDA #$20
03:927C   8   8   STA $1F           ; Equality or greater selects heading 32 and turn +2.
03:927E   8   8   LDA #$02
03:9280   8   8   STA $1E
03:9282   8   8   STZ $37           ; Reset reversal count even if the wide pass had already bounced.
03:9284   8   8   LDA $00CB
03:9287   8   8   STA $1F5F         ; Copy three color bytes into the shared backup.
03:928A   8   8   LDA $00CC
03:928D   8   8   STA $1F60
03:9290   8   8   LDA $00CD
03:9293   8   8   STA $1F61
03:9296   8   8   LDA #$FF
03:9298   8   8   STA $00CB         ; Set the live triplet to $FF, $FF, zero.
03:929B   8   8   STA $00CC
03:929E   8   8   STZ $00CD
03:92A1   8   8   REP #$10
03:92A3   8  16   LDA #$40
03:92A5   8  16   LDX $33           ; Index the parent with the complete link word.
03:92A7   8  16   STA $003B,X       ; Write parent command $40.
03:92AA   8  16   SEP #$10
03:92AC   8   8   LDA #$04
03:92AE   8   8   STA $03           ; Enter narrow phase four without executing it this visit.
03:92B0   8   8   RTS
```

### 03:94E6

Camera comparisons use unsigned carry on 16-bit values.

```asm
; Source    M   X   Instruction       Interpretation
03:94E6   8   8   REP #$20
03:94E8  16   8   LDA $1E5D
03:94EB  16   8   CMP $05
03:94ED  16   8   BCS $03:955C      ; The left edge is excluded, including equality.
03:94EF  16   8   CLC
03:94F0  16   8   ADC #$0100        ; Add 256 to camera X as a word.
03:94F3  16   8   CMP $05
03:94F5  16   8   BCC $03:955C      ; The right edge is included.
03:94F7  16   8   LDA $1E60
03:94FA  16   8   CMP $08
03:94FC  16   8   BCS $03:955C      ; The top edge is excluded.
03:94FE  16   8   CLC
03:94FF  16   8   ADC #$00E0        ; Add 224 to camera Y.
03:9502  16   8   CMP $08
03:9504  16   8   BCC $03:955C      ; The bottom edge is included.
03:9506  16   8   BRA $03:9559      ; Return via the shared Z-set path.
```

### 03:9508

Wide angular interval.

```asm
; Source    M   X   Instruction       Interpretation
03:9508   8   8   SEP #$20
03:950A   8   8   JSR $9596         ; Issue the common Cx4 aim request.
03:950D   8   8   REP #$20
03:950F  16   8   LDA $7F86         ; Read the result as a word.
03:9512  16   8   CMP #$0100
03:9515  16   8   BCS $03:955C      ; Reject every value at least 256 before writing the byte scratch.
03:9517  16   8   SEP #$20
03:9519   8   8   STA $38           ; Retain the accepted low byte for both comparisons.
03:951B   8   8   LDA $1F
03:951D   8   8   AND #$FF
03:951F   8   8   SEC
03:9520   8   8   SBC #$10          ; Subtract sixteen from the updated heading.
03:9522   8   8   CMP $38
03:9524   8   8   BCS $03:955C      ; Equality with the lower bound fails.
03:9526   8   8   CLC
03:9527   8   8   ADC #$20          ; Add 32 to reach the upper bound.
03:9529   8   8   CMP $38
03:952B   8   8   BCC $03:955C      ; Equality with the upper bound succeeds.
03:952D   8   8   BRA $03:9559      ; Use Z as the answer, independently of the carry comparisons.
```

### 03:9559

Successful comparison.

```asm
; Source    M   X   Instruction       Interpretation
03:9559   8   8   SEP #$22          ; Explicitly set Z and restore byte A.
03:955B   8   8   RTS
```

### 03:955C

Shared rejection for word and byte paths.

```asm
; Source    M   X   Instruction       Interpretation
03:955C   8   8   SEP #$20          ; Normalize A after short-circuit failure.
03:955E   8   8   REP #$02          ; Clear Z explicitly.
03:9560   8   8   RTS
```

### 03:9596

Assemble the two command inputs with zero extension bytes.

```asm
; Source    M   X   Instruction       Interpretation
03:9596   8   8   REP #$20
03:9598  16   8   SEP #$10
03:959A  16   8   LDA $05
03:959C  16   8   CLC
03:959D  16   8   ADC #$0017        ; Aim X uses the same +23 offset as the drawn origin.
03:95A0  16   8   SEC
03:95A1  16   8   SBC $09DD         ; Subtract integer player X.
03:95A4  16   8   STA $7F80         ; Write the low word, allowing modular negative values.
03:95A7  16   8   LDA $09E0
03:95AA  16   8   SEC
03:95AB  16   8   SBC $08           ; Subtract part Y from player Y.
03:95AD  16   8   SEC
03:95AE  16   8   SBC #$0015        ; Subtract 21. The drawing request uses part Y+24.
03:95B1  16   8   STA $7F83         ; Write the low Y word.
03:95B4  16   8   SEP #$20
03:95B6   8   8   STZ $7F82         ; Clear both third bytes, even for a negative low word.
03:95B9   8   8   STZ $7F85
03:95BC   8   8   LDA #$02          ; Select mode two.
03:95BE   8   8   LDY #$1F
03:95C0   8   8   JSL $7E2683       ; Send command $1F through the relocated service. The caller reads $7F86.
03:95C4   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-actor-sea-canthller.md`
- `docs/parity/native-code/x2/x2-shared-03963f.md`
- `docs/parity/native-code/x2/x2-shared-039671.md`
- `XSharp.Enemies.X2/Enemies/Functional/SeaCanthllerSearchlight.cs`
- `XSharp.Enemies.X2/Enemies/Functional/SeaCanthllerPart.cs`
- `XSharp.Tests/SeaCanthllerSearchlightTests.cs`
- `XSharp.Tests/Fixtures/Enemies/sea-canthller-searchlight.csv`
- `XSharpShared/Engine/Parity/X2Cx4Geometry.cs`
- `tools/parity/test_x2_bank03_sea_canthller.py`

## Open questions

- The two public fixture segments reproduce all 976 pre-action phase, heading, turn and reversal samples without reseeding the child state. The CPU test uses X2Cx4Geometry.Heading as a controlled response, intercepts the already tested buffer copy and ordinary command sink, and matches the supplied cues, hits, next commands and draw counts. There are 470 angular requests and two acquisitions. These traces alone cannot test acquisition outside the visible window.
- The camera regression uses part (400,400), player (523,463), an initial reset and one sweep at tick zero. At relative X=0, Y=100 the native code keeps phase two at heading 223 and skips the angular request. At X=1 it requests aim, accepts the controlled result 224, enters phase four, sets heading 32 and issues parent command $40. Repeat at X=256 and 257 and Y=0, 1, 224 and 225. For the mirrored case warm up 191 active sweeps with player (323,379) then test player (323,463) at heading 32 and aim 32. The accepted direction is then −2 from heading 224.
- SeaCanthllerSearchlightControl.Advance applies the camera predicate to the sweep cue and still evaluates WithinAim outside that area. Restrict new locks after the wide draw setup. The narrow path at $03:9331 has no equivalent camera gate. The probe does not emulate the Cx4 calculation or final color output. The direct angle edge tests supply the returned word explicitly.
