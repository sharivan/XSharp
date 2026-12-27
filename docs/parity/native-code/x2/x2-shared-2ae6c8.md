# X2 — Neo Sigma paired palette copies with two offset sources

Entry `$2A:E6C8` at file offset `$1566C8` in the unheadered image. The inner routine runs under D=0 with DBR=$06 and both widths eight. A long pointer in $10..12 and Y select the source. X indexes the mirror of $0300. The wrappers are short calls by the mode-zero $67 intro, first $2A:DFB9 to $E6D8, later $E02D to $E6DC. The former forces offset zero. The latter reads actor +$35 before the common code saves D and temporarily switches to page zero. The offset is stored via absolute $0002, avoiding actor +$02. Both passes use that same offset with different long bases. PLD restores the actor. $00A1 is assigned one after both transfers.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor at D | +$35 | 1 | Offset source for the repeated entry only. | `2A:E6DC` |
| Low WRAM | $0000 | 1 | Inner remaining byte count. | `2A:E6CA`, `2A:E6D3` |
| Low WRAM | $0002 | 1 | Shared offset for both destinations. | `2A:E6DE`, `2A:E6F4`, `2A:E707` |
| Low WRAM | $0010 | 3 | Long pointer for the active bank-five source. | `2A:E6CC`, `2A:E6E8`, `2A:E6EC`, `2A:E6F0`, `2A:E6FB`, `2A:E6FF`, `2A:E703` |
| Low WRAM | $0300 | 256 | The routine updates only the 32-byte bands at indices $20 and $A0. | `2A:E6CE`, `2A:E6F2`, `2A:E705` |
| Low WRAM | $00A1 | 1 | Palette publication request assigned one. | `2A:E70F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `2A:E6F7` | `C8 E6` | `2A` | `2A:E6C8` | `2A:E6F6` | Copy 32 bytes. |
| `2A:E70A` | `C8 E6` | `2A` | `2A:E6C8` | `2A:E709` | Copy the second 32 bytes. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 2A:E6C8

Copy one band using a long source and a byte destination index

```asm
; Source    M   X   Instruction       Interpretation
2A:E6C8   8   8   LDA #$20          ; Load the count of 32.
2A:E6CA   8   8   STA $00           ; Save the loop counter under D=0.
2A:E6CC   8   8   LDA [$10],Y       ; Read from bank $05 via the long pointer and Y.
2A:E6CE   8   8   STA $0300,X       ; Store one byte in the WRAM palette staging area.
2A:E6D1   8   8   INX               ; Advance destination X.
2A:E6D2   8   8   INY               ; Advance source Y.
2A:E6D3   8   8   DEC $00           ; Decrement the counter, setting Z on the last byte.
2A:E6D5   8   8   BNE $2A:E6CC      ; Continue while nonzero.
2A:E6D7   8   8   RTS               ; Return with both indices advanced by 32.
```

### 2A:E6D8

Select the initial pair

```asm
; Source    M   X   Instruction       Interpretation
2A:E6D8   8   8   LDA #$00          ; Ignore any previous actor offset.
2A:E6DA   8   8   BRA $2A:E6DE      ; Enter the shared path with zero.
```

### 2A:E6DC

Use the actor offset and build both long addresses

```asm
; Source    M   X   Instruction       Interpretation
2A:E6DC   8   8   LDA $35           ; Select the current byte offset in the actor.
2A:E6DE   8   8   STA $0002         ; Preserve it in absolute WRAM before changing D.
2A:E6E1   8   8   PHD               ; Save actor D.
2A:E6E2   8   8   PEA $0000         ; Push page zero.
2A:E6E5   8   8   PLD               ; Make the scratch fields direct.
2A:E6E6   8   8   LDA #$34          ; Start the first base at low byte $34.
2A:E6E8   8   8   STA $10           ; Store pointer low.
2A:E6EA   8   8   LDA #$F1          ; Load high byte $F1.
2A:E6EC   8   8   STA $11           ; Store pointer high.
2A:E6EE   8   8   LDA #$05          ; Select bank five.
2A:E6F0   8   8   STA $12           ; Complete $05:F134.
2A:E6F2   8   8   LDX #$20          ; Target $0320.
2A:E6F4   8   8   LDY $02           ; Index the selected band.
2A:E6F6   8   8   JSR $E6C8         ; Copy 32 bytes.
2A:E6F9   8   8   LDA #$D4          ; Change the base low byte to $D4.
2A:E6FB   8   8   STA $10           ; Write the second low byte.
2A:E6FD   8   8   LDA #$F1          ; Load $F1 again.
2A:E6FF   8   8   STA $11           ; Store the high byte.
2A:E701   8   8   LDA #$05          ; Select bank five again.
2A:E703   8   8   STA $12           ; Complete $05:F1D4.
2A:E705   8   8   LDX #$A0          ; Target $03A0.
2A:E707   8   8   LDY $02           ; Reload the original offset.
2A:E709   8   8   JSR $E6C8         ; Copy the second 32 bytes.
2A:E70C   8   8   PLD               ; Restore D before setting the global flag.
2A:E70D   8   8   LDA #$01          ; Load one with N/Z clear.
2A:E70F   8   8   STA $00A1         ; Assign the dirty byte directly.
2A:E712   8   8   RTS               ; Return to the positioning action.
```

## Sources

- `docs/bosses/X2.md`
- `XSharp.Bosses.X2/Module.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/Sigma/NeoSigma.cs`
- `docs/parity/native-code/x2/x2-additional-checkpoints-05.md`
- `docs/parity/native-code/x2/x2-pool-fa37-2f.md`
- `docs/parity/native-code/x2/x2-pool-fa37-30.md`
- `docs/parity/native-code/x2/x2-service-7e2043.md`
- `tools/parity/test_x2_bank00_services.py`
- `tools/parity/test_x2_bank2a_neo.py`

## Open questions

- With the stage 05 placement, each invocation executes 64 indexed loads, 32 bytes from $05:F134+offset to $0320 and 32 from $05:F1D4+offset to $03A0. The test compares each region against the original image without exporting its contents. The first invocation on visit three and the one on visit 137 both copy offset zero. The final pair at offset $80 uses source ranges ending at $05:F1D3 and $05:F273 inclusive. No index exceeds one byte in these five bands.
- The regression preloads $00A1=250 and actor +$35=$60 for the initial entry. The result is one and both destinations still receive band zero with or without a free small-effect slot. End state is D back at $0D18, A=1, X=$C0, Y=offset+32, N/Z clear. CPU writes precede any asynchronous CGRAM transfer. Test the displayed colors, queue contention and shared dirty-byte handling separately. NeoSigma has no engine equivalent here.
