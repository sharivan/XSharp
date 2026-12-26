# X1 — Two palette programs, three transfer requests and the final task suspension

X1 USA v1.0, $80:935D at headerless file offset $00135D. The two callers share the palette and transfer sequence. The routine submits one staged transfer, one direct ROM transfer and another staged transfer in that order. It requests three one-count waits, including a final tail jump. Each staged transfer adds at least one internal wait at $80:B322. Only the $80:8D26 caller then requests a clear at VRAM word $5800, waits again and edits the words left by the last worker.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $0030 | 6 | For a task at byte offset $A0, +0 is state, +1 delay, +2 entry and +4 the saved S. Final suspension writes state two and delay one. | `80:937E`, `80:80ED`, `80:80F1` |
| Low WRAM | $00A1 | 1 | Pending palette transfer set by either program. | `80:935F`, `80:9365` |
| Low WRAM | $00A2 | 1 | Pending map fills. Bit one belongs to the first caller's continuation. | `80:8D29` |
| Low WRAM | $00A3 | 1 | Queue end in bytes. Each selected list adds eight from the value it observes on entry. | `80:B30C`, `80:B383`, `80:8A90` |
| Low WRAM | $00F4 | 2 | Worker pending byte followed by the zero low byte of its source base. | `80:B325` |
| Low WRAM | $00F8 | 2 | Staging offset reset on each call, then reset to the resource start when constructing the request. | `80:B303`, `80:936B`, `80:937B` |
| Low WRAM | $0300 | 192 | Shadow color indices $00 through $5F written in three consecutive program rows, in order $00, $40, $20. | `80:935F`, `80:9365` |
| Low WRAM | $0500 | 8 | At the sampled cursor, control byte $80, VRAM word address, byte length and long source. No guaranteed lifetime across yields. | `80:936B`, `80:9373`, `80:937B` |
| Worker staging | $7F:0000 | 2048 | The final request and the first caller's subsequent map edit share this range. | `80:937B`, `80:8D2F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:8D27` | `5D 93` | `80` | `80:935D` | `80:8D26` | First caller. |
| `80:9267` | `5D 93` | `80` | `80:935D` | `80:9266` | Second caller. |
| `80:9360` | `11 80 82` | encoded | `82:8011` | `80:935F` | Standard palette loader. |
| `80:9366` | `11 80 82` | encoded | `82:8011` | `80:9365` | Second palette program. |
| `80:936C` | `01 B3` | `80` | `80:B301` | `80:936B` | First worker-backed list. |
| `80:936F` | `00 81` | `80` | `80:8100` | `80:936E` | Wait after publication. |
| `80:9374` | `87 8A` | `80` | `80:8A87` | `80:9373` | Direct list without a worker. |
| `80:9377` | `00 81` | `80` | `80:8100` | `80:9376` | Wait after direct list. |
| `80:937C` | `01 B3` | `80` | `80:B301` | `80:937B` | Final worker-backed list. |
| `80:937F` | `00 81` | `80` | `80:8100` | `80:937E` | Tail wait. |
| `80:B320` | `52 B2` | `80` | `80:B252` | `80:B31F` | Install staging task. |
| `80:B323` | `00 81` | `80` | `80:8100` | `80:B322` | Internal wait. |
| `80:8A9C` | `EA 8A` | `80` | `80:8AEA` | `80:8A9B` | Read a direct row. |
| `86:8145` | `6A 83` | `86` | `86:836A` | `82:8021` | Initial 32 words. |
| `86:8161` | `A7 83` | `86` | `86:83A7` | `82:8021` | Two rows of 32 words. |
| `86:836B` | `40 D1` | `85` | `85:D140` | `82:803E` | Source for 32 words at index $00. |
| `86:83A8` | `C0 D4` | `85` | `85:D4C0` | `82:803E` | Source for 32 words at index $40. |
| `86:83AC` | `80 D4` | `85` | `85:D480` | `82:803E` | Source for 32 words at index $20. |
| `86:F595` | `55 F6` | `86` | `86:F655` | `80:B305` | Single resource $13. |
| `86:F597` | `5B F6` | `86` | `86:F65B` | `80:B305` | Single resource $14. |
| `86:98D7` | `9F 99` | `86` | `86:999F` | `80:8A89` | Direct list at offset $12. |
| `86:99A3` | `A0 CC AC` | encoded | `AC:CCA0` | `80:8A9B` | Source for the direct request. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:8D23

First caller in the bank-$80 task, D zero, DBR $86 and M8/X8.

```asm
; Source    M   X   Instruction       Interpretation
80:8D23   8   8   JSR $8100         ; Separate suspension preceding the common sequence.
80:8D26   8   8   JSR $935D         ; Return address on the stack is $8D28.
80:8D29   8   8   JSR $8A71         ; Request map clear bit one after resumption.
80:8D2C   8   8   JSR $8100         ; Additional wait belongs to this caller.
80:8D2F   8   8   JSR $9390         ; Modify the last staged map before queueing it again.
```

### 80:924D

Second caller after player, camera and display preparation.

```asm
; Source    M   X   Instruction       Interpretation
80:924D  16   8   SEP #$20          ; Back to M8 before the calls.
80:924F   8   8   LDA #$06
80:9251   8   8   STA $1F11
80:9254   8   8   LDA #$04
80:9256   8   8   STA $1F12
80:9259   8   8   JSR $D585         ; Build display output first.
80:925C   8   8   LDA #$04
80:925E   8   8   JSR $89E1
80:9261   8   8   LDA #$10
80:9263   8   8   JSR $89E1
80:9266   8   8   JSR $935D         ; Return address on the stack is $9268.
80:9269   8   8   JSR $8973         ; This path proceeds to the transition without invoking $9390 here.
80:926C   8   8   LDA #$FF
80:926E   8   8   STA $3B           ; Set the task's next state byte to $FF.
80:9270   8   8   RTS
```

### 80:935D

No incoming register argument. Byte indexes are required by the immediate selectors. D zero, DBR $86, binary arithmetic and an active scheduler record are required by the callees.

```asm
; Source    M   X   Instruction       Interpretation
80:935D   8   8   LDY #$12          ; Palette program at $86:836A. Fill indices $00..$1F.
80:935F   8   8   JSL $828011       ; Use the standard loader with zero displacement.
80:9363   8   8   LDY #$2E          ; Second program at $86:83A7. Its two rows fill $40..$5F then $20..$3F.
80:9365   8   8   JSL $828011       ; The rows cover 96 shadow words together with the first program.
80:9369   8   8   LDY #$26          ; Transfer list $86:F655. Resource $13 occupies $3200 bytes.
80:936B   8   8   JSR $B301         ; Stage from offset zero, wait on the worker, then queue VRAM word $1100.
80:936E   8   8   JSR $8100         ; Suspend after publication. A queue drain can occur before the next append.
80:9371   8   8   LDY #$12          ; Selector $12 now belongs to the separate direct transfer directory.
80:9373   8   8   JSR $8A87         ; Queue $0F80 bytes to VRAM word $5800. Source $AC:CCA0 does not cross its bank.
80:9376   8   8   JSR $8100         ; Second explicit suspension.
80:9379   8   8   LDY #$28          ; List $86:F65B. Resource $14 stages $0800 bytes at the same starting offset.
80:937B   8   8   JSR $B301         ; Queue to VRAM word $5000. The staged words remain accessible at $7F:0000.
80:937E   8   8   JMP $8100         ; Tail suspension. The scheduler returns to the original caller. The status it saves has C set from the sentinel compare.
```

### 82:8021

Program pointer read in x1-service-828011.

```asm
; Source    M   X   Instruction       Interpretation
82:8021   8  16   LDA $8133,Y       ; Read the low byte via the inherited data bank.
82:8024   8  16   STA $10
82:8026   8  16   LDA $8134,Y       ; Read the high byte from the following address.
82:8029   8  16   STA $11
82:802B   8  16   LDA #$85
82:802D   8  16   STA $16           ; Set the explicit source bank.
```

### 82:803C

Palette row after the nonzero word count.

```asm
; Source    M   X   Instruction       Interpretation
82:803C   8   8   REP #$31
82:803E  16  16   LDA ($10),Y       ; Read the source word from row offset one.
82:8040  16  16   STA $14           ; Combine with bank $85.
```

### 80:B301

Each call begins a new staged list. The full loop and worker are in x1-shared-80b301.

```asm
; Source    M   X   Instruction       Interpretation
80:B301   8   8   REP #$20
80:B303  16   8   STZ $F8           ; Reset the staging offset independently of queue length.
80:B305  16   8   LDA $F56F,Y       ; Use Y as a byte displacement.
80:B308  16   8   STA $10
80:B30A  16   8   LDY #$00
80:B30C  16   8   LDX $A3           ; Resume appending at the existing byte cursor.
80:B30E  16   8   LDA ($10),Y
80:B310  16   8   INY
80:B311  16   8   AND #$00FF
80:B314  16   8   CMP #$00FF        ; End the list only when the next resource ID is $FF.
80:B317  16   8   BEQ $80:B381
```

### 80:B31F

One or more internal waits per selected list.

```asm
; Source    M   X   Instruction       Interpretation
80:B31F  16   8   JSR $B252         ; Install worker slot $60.
80:B322  16   8   JSR $8100         ; Wait at least once even when the first wake sees completion.
80:B325  16   8   LDA $F4           ; Word check. A nonzero neighbor at $F5 would also keep this loop pending.
80:B327  16   8   BNE $80:B322
```

### 80:B381

List end.

```asm
; Source    M   X   Instruction       Interpretation
80:B381  16   8   SEP #$20          ; Return to byte A.
80:B383   8   8   STX $A3           ; Commit the exclusive cursor. X holds it. Y = 6 after either one-resource, one-pair list.
80:B385   8   8   RTS
```

### 80:8A87

Direct transfer admission. The existing x1-pool-f336-12 listing covers the record assembly.

```asm
; Source    M   X   Instruction       Interpretation
80:8A87   8   8   REP #$20
80:8A89  16   8   LDA $98C5,Y       ; Read the word at $86:98D7 for Y = $12.
80:8A8C  16   8   STA $10
80:8A8E  16   8   LDY #$00
80:8A90  16   8   LDX $A3
80:8A92  16   8   REP #$21
80:8A94  16   8   LDA ($10),Y
80:8A96  16   8   BIT #$0001        ; Odd count terminates the list.
80:8A99  16   8   BNE $80:8AE5
80:8A9B  16   8   JSR $8AEA         ; Read count, destination and long source. Split only on a nonzero bank overrun.
```

### 80:80E9

Resuming the sleeping task after the final JMP. The ordinary path in x1-shared-808a45 explains the stack switch.

```asm
; Source    M   X   Instruction       Interpretation
80:80E9   8   8   STX $A0
80:80EB   8   8   LDA #$03
80:80ED   8   8   STA $30,X
80:80EF   8   8   REP #$30
80:80F1  16  16   LDA $34,X         ; Load the saved stack pointer, replacing A.
80:80F3  16  16   TCS
80:80F4  16  16   PLP               ; Restore byte widths and C from the final staged call.
```

### 80:80F5

Last saved values on resumption.

```asm
; Source    M   X   Instruction       Interpretation
80:80F5   8   8   PLY               ; Y = 6.
80:80F6   8   8   PLX               ; Restore the previously published cursor. N and Z follow X, even if the live queue has since been drained.
80:80F7   8   8   RTS               ; RTS to $80:8D29 or $80:9269. B:A contains the saved stack pointer and V has no result contract.
```

## Sources

- `docs/parity/native-code/x1/x1-shared-808a45.md`
- `docs/parity/native-code/x1/x1-shared-80b301.md`
- `docs/parity/native-code/x1/x1-service-828011.md`
- `docs/parity/native-code/x1/x1-pool-f336-12.md`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `XSharp/Engine/Games/GameManager.cs`
- `docs/physics-graphics-scheduler.md`
- `tools/parity/test_x1_shared_services.py`

## Open questions

- Regression case. Admit both callers with an empty queue. Model completion while intercepting only short scheduler calls, with no intervening drains. The three VRAM destinations must be $1100, $5800 and $5000. Verify cursor $18, Y = 6, a final task save and the two distinct stack continuations. Repeat with the first worker still pending at one wake.
- MMXCore.LoadGFXs resolves a level-derived selector and decodes into a VRAM cache. That path cannot alone express this fixed pair of staged selectors, the interleaved direct list or reuse of a pending source range. GameManager.InitialLevel selects a managed level. Verify entry into each native presentation route separately from the level importer.
- Five scheduler handoffs are a lower bound for a completed call, including two worker waits. Determine the actual queue drains and display timing in a task trace. No fixed frame count or X2/X3 selector equivalence follows from these instructions.
