# X2 — A scene checks three launch counts before it visits six fixed records

Entry `$00:A652` at file offset `$002652` in the unheadered image. In the scene following stage seven point four, $D3=$D4=4 selects this inner loop. D=0, DBR=$06, M8/X8, binary arithmetic. It increments $09CC, dispatches $D5, visits records, prepares display data and waits. The loop resumes without rereading $D3 or $D4. Values 0, 2 and 4 of $D5 require $1F54 exactly 1, 2 and 3 respectively. Each equality produces an inline transfer group. The last one also starts a 75-visit counter. At offset six the seventh palette publication moves $D5 to eight, whose RTS ends only that subroutine. The enclosing loop keeps running.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| D | $D5 | 1 | Even byte displacement into the five-entry handler table. | `00:A655`, `00:A657`, `00:A67D`, `00:A68E`, `00:A6A7`, `00:A6B2` |
| Low WRAM | $09CC | 1 | Visit counter driving the last follower gate. | `00:A652` |
| Low WRAM | $1F54 | 1 | Current count. The producers require consecutive values. | `00:A66F`, `00:A680`, `00:A691` |
| Low WRAM | $1F55 | 2 | Palette step index then countdown, initialized on the third matching visit. | `00:A69D`, `00:A6A2`, `00:A6AA` |
| D | $10 | 2 | Short template pointer relative to DBR $06. | `00:8674`, `00:8679` |
| D | $A5 | 1 | End of the short inline transfer queue after template conversion. | `00:A678`, `00:A689`, `00:A69A` |
| Six records from $0D18 stride $40 | +$00 | 1 | The first call is unconditional. All other calls read this byte at their own turn. | `00:A76A`, `00:A772`, `00:A77E`, `00:A78A`, `00:A796`, `00:A7A2` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:A665` | `6F A6` | `00` | `00:A66F` | `00:A657` | Require one. |
| `00:A667` | `80 A6` | `00` | `00:A680` | `00:A657` | Require two. |
| `00:A669` | `91 A6` | `00` | `00:A691` | `00:A657` | Require three. |
| `00:A66B` | `AA A6` | `00` | `00:A6AA` | `00:A657` | Palette sequence. |
| `00:A66D` | `B4 A6` | `00` | `00:A6B4` | `00:A657` | Immediate return. |
| `06:8CFF` | `63 95` | `06` | `06:9563` | `00:8671` | Directory entry for template $48. The adjacent high byte is read at $8676. |
| `06:8D01` | `7C 95` | `06` | `06:957C` | `00:8671` | Directory entry for template $49. The adjacent high byte is read at $8676. |
| `06:8D03` | `8D 95` | `06` | `06:958D` | `00:8671` | Directory entry for template $4A. The adjacent high byte is read at $8676. |
| `00:A65B` | `65 A7` | `00` | `00:A765` | `00:A65A` | Visit the six fixed records in ascending address order. |
| `00:A65E` | `5A D2` | `00` | `00:D25A` | `00:A65D` | Pack the display and issue its device requests. |
| `00:A661` | `5F 81` | `00` | `00:815F` | `00:A660` | Yield once, including when the selector points at RTS. |
| `00:A679` | `69 86` | `00` | `00:8669` | `00:A678` | Request short inline template $48. |
| `00:A68A` | `69 86` | `00` | `00:8669` | `00:A689` | Request short inline template $49. |
| `00:A69B` | `69 86` | `00` | `00:8669` | `00:A69A` | Request short inline template $4A. |
| `00:A6AB` | `1D FD 2F` | encoded | `2F:FD1D` | `00:A6AA` | Run the palette counter and row copier. |
| `00:A76B` | `93 FB 2F` | encoded | `2F:FB93` | `00:A76A` | Visit $0D18 even if its active byte is zero. |
| `00:A777` | `72 FC 2F` | encoded | `2F:FC72` | `00:A776` | Update follower $0D58. |
| `00:A783` | `B8 FC 2F` | encoded | `2F:FCB8` | `00:A782` | Update launch slot $0D98 if the primary has just enabled it. |
| `00:A78F` | `B8 FC 2F` | encoded | `2F:FCB8` | `00:A78E` | Check $0DD8 independently. |
| `00:A79B` | `B8 FC 2F` | encoded | `2F:FCB8` | `00:A79A` | Check $0E18 independently. |
| `00:A7A7` | `94 FC 2F` | encoded | `2F:FC94` | `00:A7A6` | Last follower at $0E58 uses a parity gate. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:A652

One iteration independent of the outer phase dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:A652   8   8   INC $09CC         ; Wrap the low byte each visit, including the first.
00:A655   8   8   LDX $D5           ; The signal is read before actor processing.
00:A657   8   8   JSR ($A665,X)     ; Select a handler by byte offset 0 through 8 in steps of two.
00:A65A   8   8   JSR $A765         ; Visit the six fixed records in ascending address order.
00:A65D   8   8   JSR $D25A         ; Pack the display and issue its device requests.
00:A660   8   8   JSR $815F         ; Yield once, including when the selector points at RTS.
00:A663   8   8   BRA $00:A652      ; Resume at the counter increment.
```

### 00:A66F

Require exactly 1 before issuing the next request.

```asm
; Source    M   X   Instruction       Interpretation
00:A66F   8   8   LDA $1F54         ; Read the number of launches before this pass.
00:A672   8   8   CMP #$01
00:A674   8   8   BNE $00:A67F      ; Reject both smaller and larger values. C distinguishes them.
00:A676   8   8   LDA #$48
00:A678   8   8   JSR $8669         ; Request short inline template $48.
00:A67B   8   8   LDA #$02
00:A67D   8   8   STA $D5           ; Advance D5 by selecting offset 2.
00:A67F   8   8   RTS
```

### 00:A680

Require exactly 2 before issuing the next request.

```asm
; Source    M   X   Instruction       Interpretation
00:A680   8   8   LDA $1F54         ; Read the number of launches before this pass.
00:A683   8   8   CMP #$02
00:A685   8   8   BNE $00:A690      ; Reject both smaller and larger values. C distinguishes them.
00:A687   8   8   LDA #$49
00:A689   8   8   JSR $8669         ; Request short inline template $49.
00:A68C   8   8   LDA #$04
00:A68E   8   8   STA $D5           ; Advance D5 by selecting offset 4.
00:A690   8   8   RTS
```

### 00:A691

Require exactly 3 before issuing the next request.

```asm
; Source    M   X   Instruction       Interpretation
00:A691   8   8   LDA $1F54         ; Read the number of launches before this pass.
00:A694   8   8   CMP #$03
00:A696   8   8   BNE $00:A6A9      ; Reject both smaller and larger values. C distinguishes them.
00:A698   8   8   LDA #$4A
00:A69A   8   8   JSR $8669         ; Request short inline template $4A.
00:A69D   8   8   STZ $1F55         ; Start palette indexing at zero.
00:A6A0   8   8   LDA #$4B
00:A6A2   8   8   STA $1F56         ; Delay the first copy by 75 later visits.
00:A6A5   8   8   LDA #$06
00:A6A7   8   8   STA $D5           ; Advance D5 by selecting offset 6.
00:A6A9   8   8   RTS
```

### 00:A6AA

The final selector points directly to this RTS.

```asm
; Source    M   X   Instruction       Interpretation
00:A6AA   8   8   JSL $2FFD1D       ; Run the palette counter and row copier.
00:A6AE   8   8   BEQ $00:A6B4      ; A.low=0 means keep offset six.
00:A6B0   8   8   LDA #$08
00:A6B2   8   8   STA $D5           ; Completion changes D5 to eight.
00:A6B4   8   8   RTS               ; Return to the record pass even after the last copy.
```

### 00:A765

Use each record as the direct page for its long call.

```asm
; Source    M   X   Instruction       Interpretation
00:A765   8   8   PHD               ; Preserve the caller D, including a nonzero one.
00:A766   8   8   PEA $0D18
00:A769   8   8   PLD
00:A76A   8   8   JSL $2FFB93       ; Visit $0D18 even if its active byte is zero.
00:A76E   8   8   PEA $0D58
00:A771   8   8   PLD
00:A772   8   8   LDA $00           ; Five following records require a nonzero active byte.
00:A774   8   8   BEQ $00:A77A
00:A776   8   8   JSL $2FFC72       ; Update follower $0D58.
00:A77A   8   8   PEA $0D98
00:A77D   8   8   PLD
00:A77E   8   8   LDA $00
00:A780   8   8   BEQ $00:A786
00:A782   8   8   JSL $2FFCB8       ; Update launch slot $0D98 if the primary has just enabled it.
00:A786   8   8   PEA $0DD8
00:A789   8   8   PLD
00:A78A   8   8   LDA $00
00:A78C   8   8   BEQ $00:A792
00:A78E   8   8   JSL $2FFCB8       ; Check $0DD8 independently.
00:A792   8   8   PEA $0E18
00:A795   8   8   PLD
00:A796   8   8   LDA $00
00:A798   8   8   BEQ $00:A79E
00:A79A   8   8   JSL $2FFCB8       ; Check $0E18 independently.
00:A79E   8   8   PEA $0E58
00:A7A1   8   8   PLD
00:A7A2   8   8   LDA $00
00:A7A4   8   8   BEQ $00:A7AA
00:A7A6   8   8   JSL $2FFC94       ; Last follower at $0E58 uses a parity gate.
00:A7AA   8   8   PLD               ; Restore D. N and Z reflect the restored word, not the last actor.
00:A7AB   8   8   RTS
```

### 00:8669

Reuse the producer prefix to identify its three DBR-relative directory entries.

```asm
; Source    M   X   Instruction       Interpretation
00:8669   8   8   SEP #$30
00:866B   8   8   STA $02
00:866D   8   8   AND #$7F          ; All three selectors have their high bit clear.
00:866F   8   8   ASL A
00:8670   8   8   TAY
00:8671   8   8   LDA $8C6F,Y       ; Load the low byte of the word pointer from bank $06.
00:8674   8   8   STA $10
00:8676   8   8   LDA $8C70,Y       ; The second load supplies its high byte.
00:8679   8   8   STA $11
```

## Sources

- `docs/parity/native-code/x2/x2-additional-checkpoints-07.md`
- `docs/parity/native-code/x2/x2-shared-008641.md`
- `docs/parity/native-code/x2/x2-shared-0085f7.md`
- `docs/parity/native-code/x2/x2-service-00d25a.md`
- `docs/parity/native-code/x2/x2-service-018011.md`
- `docs/parity/native-code/x2/x2-service-7e219d.md`
- `docs/parity/native-code/x2/x2-interrupts.md`
- `XSharp.Gameplay.X2/X2NormalNmiWorkPlanner.cs`
- `docs/parity/native-code/x2/x2-shared-0084f5.md`
- `tools/parity/test_x2_bank00_scenes.py`

## Open questions

- The integrated test starts with zero counters and active first, second and sixth slots. We count the first INC as visit one. The primary raises $1F54 on visits 84, 111 and 131. The corresponding calls to $8669 occur on visits 85, 112 and 132. A forced signal larger than the expected value stalls the selector. Visit 231 selects offset eight and visit 232 still runs both actor and packing passes.
- Starting from empty $A5, template $48 produces one 40-byte payload for VRAM word $08E6. Template $49 produces 24 bytes at $09AA. Template $4A produces three 24-byte payloads at $51EA, $520A and $522A. Including four header bytes per item gives end offsets 44, 28 and 84. The regression executes the relocated $7E:227F reader after each group and checks DMA requests and cursor reset. Placement on a real NMI and visible results remain open.
- X2NormalNmiWorkPlanner.Run accounts for $0500 and $7E:F000 work in its documented ordinary mode. Its tileUploadByteCounts path models the latter with a limit of $0800 and a $7E:2451 transfer. The measured producer uses $0600, byte indexes and $7E:22BC. Keep that shorter path distinct in any extension of the planner to this scene. No elapsed time follows from this CPU-only test.
