# X2 — Agile Y history fill, rolling writes and sentinel clock

Entry `$04:BC6B` at file offset `$023C6B` in the unheadered image. After either child allocation call the body fills all 128 history words from +$08 and the caller clears +$10. D selects the body. Byte A and indexes and DBR=$06 are the normal caller context. The fill saves no input DBR. PEA $067F supplies $7F for the stores and then $06 for return. The independent writer $04:BC81 (file $023C81) writes the current integer Y at the byte cursor, advancing it twice. Both exits write $FFFF at the current offset without advancing. Their countdowns continue advancing the cursor without replacing the sentinel, allowing the two children to retire.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Body at D | +$08 | 2 | Current integer Y both for fill and rolling samples. | `04:BC74`, `04:BC85` |
| Body at D | +$10 | 1 | Even cursor into a page of word samples. The exit advances without writing. | `04:B856`, `04:BB32`, `04:BC83`, `04:BC8D`, `04:BC8F`, `04:B8C7`, `04:BB81` |
| Body at D | +$2B | 1 | Bit two terminates the first sequence. | `04:B881`, `04:B883` |
| Body at D | +$0E | 1 | Zero terminates the second sequence. | `04:BB40` |
| Body at D | +$02 | 1 | Exit offset eight or ten. | `04:B889`, `04:BB46` |
| Body at D | +$33 | 1 | Countdown initialized to 32 in both exit branches. | `04:B88D`, `04:B8A4`, `04:BB4A`, `04:BB60` |
| Long WRAM | $7F:D000 | 256 | 128 words. $FFFF retires a child when selected by the lagged sample. | `04:BC76`, `04:BC87`, `04:B893`, `04:B897`, `04:BB50`, `04:BB54` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:B854` | `6B BC` | `04` | `04:BC6B` | `04:B853` | Fill the complete ring. |
| `04:BB30` | `6B BC` | `04` | `04:BC6B` | `04:BB2F` | Fill the complete ring. |
| `04:B89E` | `81 BC` | `04` | `04:BC81` | `04:B89D` | Append a sample and advance twice. |
| `04:B8A1` | `59 D8 00` | encoded | `00:D859` | `04:B8A0` | Submit the body to the camera gate. |
| `04:B8CC` | `59 D8 00` | encoded | `00:D859` | `04:B8CB` | Check the body against the camera. |
| `04:BB5A` | `02 DA 00` | encoded | `00:DA02` | `04:BB59` | Advance native vertical position using +$1C. |
| `04:BB5E` | `81 BC` | `04` | `04:BC81` | `04:BB5D` | Tail-call the Y writer. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:B853

Initialize even if no child was allocated.

```asm
; Source    M   X   Instruction       Interpretation
04:B853   8   8   JSR $BC6B         ; Fill the complete ring.
04:B856   8   8   STZ $10           ; Only the caller clears the cursor.
```

### 04:BB2F

Initialize even if no child was allocated.

```asm
; Source    M   X   Instruction       Interpretation
04:BB2F   8   8   JSR $BC6B         ; Fill the complete ring.
04:BB32   8   8   STZ $10           ; Only the caller clears the cursor.
```

### 04:B881

First body branch tests contact bit two.

```asm
; Source    M   X   Instruction       Interpretation
04:B881   8   8   LDA $2B
04:B883   8   8   BIT #$04
04:B885   8   8   BEQ $04:B89D      ; Without contact append the current Y.
04:B887   8   8   LDA #$08
04:B889   8   8   STA $02           ; Use action offset eight for the exit.
04:B88B   8   8   LDA #$20
04:B88D   8   8   STA $33           ; Arm 32 countdown visits.
04:B88F   8   8   LDX $10
04:B891   8   8   LDA #$FF
04:B893   8   8   STA $7FD000,X     ; Write the low sentinel byte.
04:B897   8   8   STA $7FD001,X     ; Write the high sentinel byte and leave the cursor unchanged.
04:B89B   8   8   BRA $04:B8A0      ; Bypass the ordinary writer.
```

### 04:B89D

First path appends and returns through admission.

```asm
; Source    M   X   Instruction       Interpretation
04:B89D   8   8   JSR $BC81         ; Append a sample and advance twice.
04:B8A0   8   8   JML $00D859       ; Submit the body to the camera gate.
```

### 04:B8A4

First countdown branch.

```asm
; Source    M   X   Instruction       Interpretation
04:B8A4   8   8   DEC $33
04:B8A6   8   8   BNE $04:B8C7      ; Nonzero selects a cursor-only advance.
```

### 04:B8C7

First countdown continuation.

```asm
; Source    M   X   Instruction       Interpretation
04:B8C7   8   8   INC $10           ; Advance the byte cursor by two, preserving all history words.
04:B8C9   8   8   INC $10
04:B8CB   8   8   JML $00D859       ; Check the body against the camera.
```

### 04:BB40

Second body branch tests the current admission byte.

```asm
; Source    M   X   Instruction       Interpretation
04:BB40   8   8   LDA $0E
04:BB42   8   8   BNE $04:BB59      ; Visible takes the motion path.
04:BB44   8   8   LDA #$0A
04:BB46   8   8   STA $02           ; Use action offset ten for this exit.
04:BB48   8   8   LDA #$20
04:BB4A   8   8   STA $33           ; Arm another 32-count wait.
04:BB4C   8   8   LDX $10
04:BB4E   8   8   LDA #$FF
04:BB50   8   8   STA $7FD000,X     ; Write the low sentinel byte.
04:BB54   8   8   STA $7FD001,X     ; Write the high sentinel byte without moving the cursor.
04:BB58   8   8   RTS
```

### 04:BB59

Second path integrates vertical speed before appending.

```asm
; Source    M   X   Instruction       Interpretation
04:BB59   8   8   JSL $00DA02       ; Advance native vertical position using +$1C.
04:BB5D   8   8   JMP $BC81         ; Tail-call the Y writer.
```

### 04:BB60

Second countdown branch.

```asm
; Source    M   X   Instruction       Interpretation
04:BB60   8   8   DEC $33
04:BB62   8   8   BNE $04:BB81      ; Nonzero skips the event requests.
```

### 04:BB81

Second countdown continuation.

```asm
; Source    M   X   Instruction       Interpretation
04:BB81   8   8   INC $10           ; Advance two bytes without overwriting prior words.
04:BB83   8   8   INC $10
04:BB85   8   8   RTS
```

### 04:BC6B

Prefill descending word addresses.

```asm
; Source    M   X   Instruction       Interpretation
04:BC6B   8   8   REP #$30          ; Force word A and indexes.
04:BC6D  16  16   PEA $067F         ; Push $06 then $7F onto the CPU stack.
04:BC70  16  16   PLB               ; Use $7F for the absolute indexed stores.
04:BC71  16  16   LDX #$00FE        ; Begin with the last aligned word.
04:BC74  16  16   LDA $08           ; Source Y is a direct-page word, independent of DBR.
04:BC76  16  16   STA $D000,X
04:BC79  16  16   DEX
04:BC7A  16  16   DEX
04:BC7B  16  16   BPL $04:BC76      ; After writing offset zero, X=$FFFE ends the loop.
04:BC7D  16  16   PLB               ; Set DBR to $06 from the remaining immediate byte.
04:BC7E  16  16   SEP #$30          ; Narrow A and both indexes. X becomes $FE.
04:BC80   8   8   RTS
```

### 04:BC81

Ordinary single sample.

```asm
; Source    M   X   Instruction       Interpretation
04:BC81   8   8   REP #$20          ; Keep byte indexes and load the cursor without +$11.
04:BC83  16   8   LDX $10
04:BC85  16   8   LDA $08
04:BC87  16   8   STA $7FD000,X     ; Write only the integer Y word.
04:BC8B  16   8   SEP #$20          ; Return to byte A before incrementing the cursor.
04:BC8D   8   8   INC $10
04:BC8F   8   8   INC $10           ; The second increment wraps $FF to zero within +$10.
04:BC91   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-fortress-boss.md`
- `docs/parity/native-code/x2/x2-service-00da22.md`
- `docs/parity/native-code/x2/x2-service-00d834.md`
- `XSharp.Bosses.X2/Module.cs`
- `docs/parity/native-code/x2/x2-service-00d98d.md`
- `tools/parity/test_x2_banks04_07.py`

## Open questions

- X2BossesModule has no $36 implementation. A moving trail based on a current sprite pose would miss the history prefill, the word sentinel and the independent 32-count exit. Preserve an even byte cursor so its wrap cannot touch the neighboring attribute.
- Probe both callers with all fifteen headers occupied. Check the exact descending sequence of 256 byte writes and both guard bytes. Invoke the fill from DBR=$05 to expose the explicit $06 return bank. Advance from $FE to zero, then exercise both terminal branches and compare the child retirements after 8 and 16 advances.
- The countdown continuations here stop before their zero-count event requests. The two writer sites and the lag reader establish cursor order, not an encounter-wide guarantee that no other body can share this global buffer.
