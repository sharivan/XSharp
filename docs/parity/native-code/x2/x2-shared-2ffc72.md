# X2 — Two followers track the same actor but draw on different visits

Entry `$2F:FC72` at file offset `$17FC72` in the unheadered image. The fixed scene at $00:A765 calls this entry with D=$0D58 and calls $2F:FC94 (file $17FC94) with D=$0E58. DBR=$06, M8/X8 and binary arithmetic. Each first visit binds sheet $3A and returns via the long selector. Neither copies the position on that visit. Both later call $2F:FD67 (file $17FD67) to copy the same integer position words and advance. The first follower always enters $00:D859. The last follower enters the same tail on odd values of $09CC. The even path returns with C=0 from LSR and A.low equal to half the counter rounded down.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Follower D | +$01 | 1 | Each first visit increments its own initialization byte. | `2F:FC72`, `2F:FC85`, `2F:FC94`, `2F:FCA6` |
| Follower D | +$11 | 2 | Attribute and draw group. $0D58 inherits the first byte from $0D29. | `2F:FC7A`, `2F:FC7D`, `2F:FC81`, `2F:FC9E`, `2F:FCA2` |
| Follower D | +$16 | 1 | Common sheet with different selectors. | `2F:FC78`, `2F:FC89`, `2F:FC9A`, `2F:FCAA` |
| Follower D | +$05 | 2 | Copy of $0D1D after the primary moved. | `2F:FD69`, `2F:FD6C` |
| Follower D | +$08 | 2 | Copy of $0D20. | `2F:FD6E`, `2F:FD71` |
| Low WRAM | $09CC | 1 | Low bit gates the last follower draw attempt. | `2F:FCB1`, `2F:FCB4`, `2F:FCB5` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `2F:FC8A` | `90 C6 08` | encoded | `08:C690` | `2F:FC89` | Select script seven and return long. |
| `2F:FC8E` | `67 FD` | `2F` | `2F:FD67` | `2F:FC8D` | Copy both coordinates and advance. |
| `2F:FC91` | `59 D8 00` | encoded | `00:D859` | `2F:FC90` | Enter the small draw window. The last follower shares this jump. |
| `2F:FCAB` | `90 C6 08` | encoded | `08:C690` | `2F:FCAA` | Select script fourteen and return long. |
| `2F:FCAF` | `67 FD` | `2F` | `2F:FD67` | `2F:FCAE` | Always update position and animation before the gate. |
| `2F:FD76` | `73 C6 08` | encoded | `08:C673` | `2F:FD75` | Advance this follower once and return to its own gate. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 2F:FC72

Initialize the first follower.

```asm
; Source    M   X   Instruction       Interpretation
2F:FC72   8   8   LDA $01           ; Skip setup when +1 is nonzero.
2F:FC74   8   8   BNE $2F:FC8D
2F:FC76   8   8   LDA #$3A
2F:FC78   8   8   STA $16
2F:FC7A   8   8   LDA $0D29         ; Read the primary attribute after its inventory test.
2F:FC7D   8   8   STA $11
2F:FC7F   8   8   LDA #$02
2F:FC81   8   8   STA $12           ; Draw group byte two.
2F:FC83   8   8   STZ $18
2F:FC85   8   8   INC $01           ; Mark initialized.
2F:FC87   8   8   LDA #$07
2F:FC89   8   8   JML $08C690       ; Select script seven and return long.
```

### 2F:FC8D

Common submission tail.

```asm
; Source    M   X   Instruction       Interpretation
2F:FC8D   8   8   JSR $FD67         ; Copy both coordinates and advance.
2F:FC90   8   8   JML $00D859       ; Enter the small draw window. The last follower shares this jump.
```

### 2F:FC94

Initialize the last follower.

```asm
; Source    M   X   Instruction       Interpretation
2F:FC94   8   8   LDA $01           ; Test its own initialization byte.
2F:FC96   8   8   BNE $2F:FCAE
2F:FC98   8   8   LDA #$3A
2F:FC9A   8   8   STA $16
2F:FC9C   8   8   LDA #$34          ; Constant attribute independent of the part bytes.
2F:FC9E   8   8   STA $11
2F:FCA0   8   8   LDA #$02
2F:FCA2   8   8   STA $12           ; Use the same draw group as the first follower.
2F:FCA4   8   8   STZ $18
2F:FCA6   8   8   INC $01
2F:FCA8   8   8   LDA #$0E
2F:FCAA   8   8   JML $08C690       ; Select script fourteen and return long.
```

### 2F:FCAE

Submission uses the already incremented counter.

```asm
; Source    M   X   Instruction       Interpretation
2F:FCAE   8   8   JSR $FD67         ; Always update position and animation before the gate.
2F:FCB1   8   8   LDA $09CC         ; Read the low counter byte.
2F:FCB4   8   8   LSR A             ; Copy bit zero to C.
2F:FCB5   8   8   BCS $2F:FC90      ; Odd reaches the shared draw tail.
2F:FCB7   8   8   RTL               ; Even returns early.
```

### 2F:FD67

Only integer position words are copied.

```asm
; Source    M   X   Instruction       Interpretation
2F:FD67   8   8   REP #$20          ; Set M16 with byte indexes.
2F:FD69  16   8   LDA $0D1D         ; Read primary integer X.
2F:FD6C  16   8   STA $05
2F:FD6E  16   8   LDA $0D20         ; Read primary integer Y.
2F:FD71  16   8   STA $08
2F:FD73  16   8   SEP #$20          ; M8 before advancement.
2F:FD75   8   8   JSL $08C673       ; Advance this follower once and return to its own gate.
2F:FD79   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-shared-29c7a7.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `docs/parity/native-code/x2/x2-service-00851e.md`
- `docs/parity/native-code/x2/x2-service-00d25a.md`
- `tools/parity/test_x2_shared_services.py`
- `XSharpShared/Engine/Players/X2/NativeAnimation.cs`
- `XSharp.Enemies.X2/X2ActorCulling.cs`
- `XSharp/Engine/Games/GameManager.cs`
- `tools/parity/test_x2_bank00_scenes.py`

## Open questions

- The eight-mask probe supplies mixed high and low bits, confirming that the first follower inherits $30 or $32 from the primary. The last follower keeps $34. The integrated scene verifies copied positions and parity on visits 2 through 71. The primary clears both enable bytes on visit 72 and the walker omits them immediately.
- X2ActorCulling.IsInsideDrawWindow reproduces the arithmetic of the final gate. An entity implementation that skips the entire even update for the last follower would also skip position synchronization and animation. Capture actual sprite packing and device output to test whether the alternating gate produces visible flicker.
