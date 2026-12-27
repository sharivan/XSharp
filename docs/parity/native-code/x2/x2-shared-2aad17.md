# X2 — Stage Select short transfers copy literal bytes using a masked selector

Entry `$2A:AD17` at file offset `$152D17` in the unheadered image. The six direct callers in $00:BD71..BDD4 use D=$1E58, DBR=$06, binary mode and byte registers. The helper forces M8/X8 and temporarily installs D=0. It stores the input selector in $02 but uses only the low seven bits to read a DBR-relative word pointer. From the current queue end at $A5 each positive length emits a four-byte header and exactly that many source bytes. A zero length publishes the final cursor. The function restores D and returns long with X at the end, Y on the terminator, A.low=0 and N/Z from the restored D.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| System D | $00 | 1 | Current byte count. | `2A:AD36`, `2A:AD58` |
| System D | $02 | 1 | Original selector before masking. | `2A:AD1E`, `2A:AD20` |
| System D | $10 | 2 | Source pointer relative to DBR. | `2A:AD27`, `2A:AD2C`, `2A:AD32`, `2A:AD51` |
| System D | $A5 | 1 | Byte cursor published once after all rows. | `2A:AD2E`, `2A:AD5E` |
| Short queue | $0600+X | 4 | Increment mode, little-endian word address and literal byte length. | `2A:AD38`, `2A:AD3E`, `2A:AD44`, `2A:AD4B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `06:998C` | `A0 99` | `06` | `06:99A0` | `2A:AD24` | Template 0. High byte read by $AD29. |
| `06:998E` | `DD 99` | `06` | `06:99DD` | `2A:AD24` | Template 1. High byte read by $AD29. |
| `06:9990` | `38 9A` | `06` | `06:9A38` | `2A:AD24` | Template 2. High byte read by $AD29. |
| `06:9992` | `6E 9A` | `06` | `06:9A6E` | `2A:AD24` | Template 3. High byte read by $AD29. |
| `06:9994` | `97 9A` | `06` | `06:9A97` | `2A:AD24` | Template 4. High byte read by $AD29. |
| `06:9996` | `D1 9A` | `06` | `06:9AD1` | `2A:AD24` | Template 5. High byte read by $AD29. |
| `06:9998` | `E5 9A` | `06` | `06:9AE5` | `2A:AD24` | Template 6. High byte read by $AD29. |
| `06:999A` | `1E 9B` | `06` | `06:9B1E` | `2A:AD24` | Template 7. High byte read by $AD29. |
| `06:999C` | `43 9B` | `06` | `06:9B43` | `2A:AD24` | Template 8. High byte read by $AD29. |
| `06:999E` | `6D 9B` | `06` | `06:9B6D` | `2A:AD24` | Template 9. High byte read by $AD29. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 2A:AD17

Read and append literal records.

```asm
; Source    M   X   Instruction       Interpretation
2A:AD17   8   8   SEP #$30          ; Force byte widths before saving D.
2A:AD19   8   8   PHD
2A:AD1A   8   8   PEA $0000
2A:AD1D   8   8   PLD               ; Use D=0 for scratch and the cursor.
2A:AD1E   8   8   STA $02           ; Save the unmasked selector.
2A:AD20   8   8   AND #$7F          ; Discard its high bit for lookup.
2A:AD22   8   8   ASL A
2A:AD23   8   8   TAY
2A:AD24   8   8   LDA $998C,Y       ; Read the pointer low byte.
2A:AD27   8   8   STA $10
2A:AD29   8   8   LDA $998D,Y       ; Read its high byte.
2A:AD2C   8   8   STA $11
2A:AD2E   8   8   LDX $A5           ; Start at the published queue end.
2A:AD30   8   8   LDY #$00
2A:AD32   8   8   LDA ($10),Y       ; Y points to a length or terminator.
2A:AD34   8   8   BEQ $2A:AD5E      ; Only the terminator publishes the new end.
2A:AD36   8   8   STA $00
2A:AD38   8   8   STA $0603,X       ; Store the original byte count.
2A:AD3B   8   8   INY
2A:AD3C   8   8   LDA #$80
2A:AD3E   8   8   STA $0600,X       ; Set increment mode $80.
2A:AD41   8   8   INX
2A:AD42   8   8   LDA ($10),Y       ; Read the destination low byte.
2A:AD44   8   8   STA $0600,X
2A:AD47   8   8   INY
2A:AD48   8   8   INX
2A:AD49   8   8   LDA ($10),Y       ; Read the destination high byte.
2A:AD4B   8   8   STA $0600,X
2A:AD4E   8   8   INY
2A:AD4F   8   8   INX
2A:AD50   8   8   INX               ; Skip the prewritten count.
2A:AD51   8   8   LDA ($10),Y       ; Copy one byte literally.
2A:AD53   8   8   STA $0600,X
2A:AD56   8   8   INY
2A:AD57   8   8   INX
2A:AD58   8   8   DEC $00           ; Repeat for the positive length.
2A:AD5A   8   8   BNE $2A:AD51
2A:AD5C   8   8   BRA $2A:AD32      ; Read another header.
```

### 2A:AD5E

Finish and restore D.

```asm
; Source    M   X   Instruction       Interpretation
2A:AD5E   8   8   STX $A5           ; Publish the final byte offset.
2A:AD60   8   8   PLD               ; N and Z are set from the restored D.
2A:AD61   8   8   RTL
```

## Sources

- `docs/parity/native-code/x2/x2-stage-select.md`
- `docs/parity/native-code/x2/x2-hunter-rotation.md`
- `docs/parity/native-code/x2/x2-pool-f653-25.md`
- `docs/parity/native-code/x2/x2-pool-f653-3d.md`
- `XSharp/Engine/Games/GameManager.cs`
- `XSharpShared/Engine/Menus/NativeStageExitRules.cs`
- `docs/parity/native-code/x2/x2-service-7e219d.md`
- `docs/parity/native-code/x2/x2-interrupts.md`
- `XSharp.Gameplay.X2/X2NormalNmiWorkPlanner.cs`
- `tools/parity/test_x2_bank00_select.py`
- `tools/parity/native_select_packets.py`
- `tools/parity/test_x3_select_packets.py`

## Open questions

- Direct probes run all ten contiguous ROM pointers with both values of bit seven and a nonzero initial cursor. Group lengths including headers are 64,96,58,44,64,22,64,40,46,46. Template two is verified independently. No request for it was found in this phase. The template at $06:99A0 begins immediately after the tenth pointer. A forced fifth variant request reads the first two template bytes as another address.
- The $00:8669 helper expands words. This routine takes lengths in bytes and retains every source byte regardless of selector bit seven. A malformed cursor or source can wrap either byte index. X2NormalNmiWorkPlanner accounts for the separate $7E:F000 inline path. The real $7E:227F reader is exercised after the stage-select groups. The probes do not model device transfers or establish that an arbitrary append fits. In docs/parity/native-select-packets, six directly invoked lists total 256 bytes and publish zero. Their 26 requests all run in the separate word-cursor control, matching the planner's tile count. No screen path combining those six calls is known.
