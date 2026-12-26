# X3 — Cx4 command vectors, busy polling and interrupt control in WRAM

At $00:D8BF the reset helper copies the 335 bytes at $00:D770..$00:D8BE (file $005770..$0058BE) to $7E:26A0..$7E:27EE. This table has seven three-byte BRL instructions. Its relative displacements do not encode absolute source pointers. Each JSL reaches one branch, then the selected body returns directly to the caller with RTL. All bodies require M8. They preserve the hidden B byte, both index registers and their width, D, DBR, C, V and the interrupt flag. While bit 6 at $00:7F5E is high the current poll repeats with no timeout. The first five entries temporarily publish $00:00C3 AND 1 at $00:4200, then read the shadow again and restore it via DBR:$4200. DBR must select an I/O mirror for that last write. A low and N/Z then reflect the final shadow. The last two leave $4200 alone and return A low zero, Z set and N clear. X2 loads a byte-identical block at $7E:2680 instead. Apply the $20 difference to the runtime PCs only. The device registers do not move.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| CPU bus | $7F5E | 1 | Busy flag in bit six. Masking every other bit means even $BF permits progress. | `00:D786`, `00:D7A8`, `00:D7B5`, `00:D7C6`, `00:D7E8`, `00:D81B`, `00:D83D`, `00:D870`, `00:D887`, `00:D898`, `00:D8AF`, `00:D84E`, `00:D866`, `00:D7F9`, `00:D811` |
| CPU bus | $00C3 | 1 | Read the low-WRAM control shadow at a fixed address, independent of D. | `00:D78E`, `00:D7BD`, `00:D7D9`, `00:D7F0`, `00:D823`, `00:D845`, `00:D878`, `00:D88F`, `00:D8A0`, `00:D8B7` |
| CPU bus | $4200 | 1 | First five vectors use a long store to clear all bits except bit zero, then an absolute store to restore the current shadow. No shadow write here. | `00:D794`, `00:D7C1`, `00:D7DF`, `00:D7F4`, `00:D829`, `00:D849`, `00:D87E`, `00:D893`, `00:D8A6`, `00:D8BB` |
| CPU bus | $7F4D | 1 | Write the original low byte saved by PHA. | `00:D799`, `00:D7CF`, `00:D82E`, `00:D857`, `00:D802` |
| CPU bus | $7F4E | 1 | Supply a zero high byte. | `00:D79F`, `00:D7D5`, `00:D834`, `00:D85D`, `00:D808` |
| CPU bus | $7F48 | 1 | Submit the low X byte. | `00:D7A4`, `00:D839`, `00:D862` |
| CPU bus | $7F4F | 1 | Command byte. Y supplies it on vectors zero, one and six. Vector four forwards the original A instead. | `00:D7B1`, `00:D7E4`, `00:D8AB`, `00:D80D` |
| CPU bus | $7F47 | 1 | Submit the A trigger after the descriptor registers have been programmed. | `00:D883` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:8495` | `A0 26 7E` | encoded | `7E:26A0` | `03:8494` | Vector 0. The ROM source is $00:D770. |
| `03:8316` | `A3 26 7E` | encoded | `7E:26A3` | `03:8315` | Vector 1. The ROM source is $00:D773. |
| `04:DAEF` | `A6 26 7E` | encoded | `7E:26A6` | `04:DAEE` | Vector 2. The ROM source is $00:D776. |
| `04:BD9C` | `A9 26 7E` | encoded | `7E:26A9` | `04:BD9B` | Vector 3. The ROM source is $00:D779. |
| `03:8EAA` | `AC 26 7E` | encoded | `7E:26AC` | `03:8EA9` | Vector 4. The ROM source is $00:D77C. |
| `07:80B7` | `AF 26 7E` | encoded | `7E:26AF` | `07:80B6` | Vector 5. The ROM source is $00:D77F. |
| `07:80E0` | `B2 26 7E` | encoded | `7E:26B2` | `07:80DF` | Vector 6. The ROM source is $00:D782. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:D770

Vector 0, file $005770, runtime $7E:26A0.

Executed from `7E:26A0` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
00:D770  7E:26A0   8   8   BRL $00:D785      ; BRL preserves the long return address. At runtime branch to $7E:26B5.
```

### 00:D785

Publish the A byte, zero high selector, low X and low Y in that order. Poll before the first store and after each X or Y submission.

Executed from `7E:26B5` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
00:D785  7E:26B5   8   8   PHA               ; Save the caller byte across polling. The stack remains one byte deeper until PLA.
00:D786  7E:26B6   8   8   LDA $007F5E       ; Read device status. Only bit 6 gates continuation.
00:D78A  7E:26BA   8   8   AND #$40          ; Test busy only. Other status bits cannot prolong this wait.
00:D78C  7E:26BC   8   8   BNE $00:D786      ; Retry the read at $7E:26B6 while busy.
00:D78E  7E:26BE   8   8   LDA $0000C3       ; Read the low-WRAM control shadow at a fixed address, independent of D.
00:D792  7E:26C2   8   8   AND #$01          ; Keep automatic joypad enable only.
00:D794  7E:26C4   8   8   STA $004200       ; Write the masked NMITIMEN value in bank zero.
00:D798  7E:26C8   8   8   PLA               ; Recover the caller byte.
00:D799  7E:26C9   8   8   STA $007F4D       ; Write the original low byte saved by PHA.
00:D79D  7E:26CD   8   8   LDA #$00
00:D79F  7E:26CF   8   8   STA $007F4E       ; Supply a zero high byte.
00:D7A3  7E:26D3   8   8   TXA               ; Transfer the low index byte. M8 preserves B.
00:D7A4  7E:26D4   8   8   STA $007F48       ; Submit the low X byte.
00:D7A8  7E:26D8   8   8   LDA $007F5E       ; Read device status. Only bit 6 gates continuation.
00:D7AC  7E:26DC   8   8   AND #$40          ; Test busy only. Other status bits cannot prolong this wait.
00:D7AE  7E:26DE   8   8   BNE $00:D7A8      ; Retry the read at $7E:26D8 while busy.
00:D7B0  7E:26E0   8   8   TYA               ; Transfer the low index byte. M8 preserves B.
00:D7B1  7E:26E1   8   8   STA $007F4F       ; Submit the low Y byte.
00:D7B5  7E:26E5   8   8   LDA $007F5E       ; Read device status. Only bit 6 gates continuation.
00:D7B9  7E:26E9   8   8   AND #$40          ; Test busy only. Other status bits cannot prolong this wait.
00:D7BB  7E:26EB   8   8   BNE $00:D7B5      ; Retry the read at $7E:26E5 while busy.
00:D7BD  7E:26ED   8   8   LDA $0000C3       ; Read the low-WRAM control shadow at a fixed address, independent of D.
00:D7C1  7E:26F1   8   8   STA $4200         ; Restore the reloaded control byte via DBR. The store preserves the flags.
00:D7C4  7E:26F4   8   8   RTL               ; A low, N and Z reflect the second shadow load.
```

### 03:8494

A caller with an established instruction boundary.

```asm
; Source    M   X   Instruction       Interpretation
03:8494   8   8   JSL $7E26A0       ; Publish the A byte, zero high selector, low X and low Y in that order. Poll before the first store and after each X or Y submission.
```

### 00:D773

Vector 1, file $005773, runtime $7E:26A3.

Executed from `7E:26A3` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
00:D773  7E:26A3   8   8   BRL $00:D7C5      ; BRL preserves the long return address. At runtime branch to $7E:26F5.
```

### 00:D7C5

Publish the A byte and zero high selector before masking $4200. Submit Y low and poll again. X does not select a command.

Executed from `7E:26F5` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
00:D7C5  7E:26F5   8   8   PHA               ; Save the caller byte across polling. The stack remains one byte deeper until PLA.
00:D7C6  7E:26F6   8   8   LDA $007F5E       ; Read device status. Only bit 6 gates continuation.
00:D7CA  7E:26FA   8   8   AND #$40          ; Test busy only. Other status bits cannot prolong this wait.
00:D7CC  7E:26FC   8   8   BNE $00:D7C6      ; Retry the read at $7E:26F6 while busy.
00:D7CE  7E:26FE   8   8   PLA               ; Recover the caller byte.
00:D7CF  7E:26FF   8   8   STA $007F4D       ; Write the original low byte saved by PHA.
00:D7D3  7E:2703   8   8   LDA #$00
00:D7D5  7E:2705   8   8   STA $007F4E       ; Supply a zero high byte.
00:D7D9  7E:2709   8   8   LDA $0000C3       ; Read the low-WRAM control shadow at a fixed address, independent of D.
00:D7DD  7E:270D   8   8   AND #$01          ; Keep automatic joypad enable only.
00:D7DF  7E:270F   8   8   STA $004200       ; Write the masked NMITIMEN value in bank zero.
00:D7E3  7E:2713   8   8   TYA               ; Transfer the low index byte. M8 preserves B.
00:D7E4  7E:2714   8   8   STA $007F4F       ; Submit the low Y byte.
00:D7E8  7E:2718   8   8   LDA $007F5E       ; Read device status. Only bit 6 gates continuation.
00:D7EC  7E:271C   8   8   AND #$40          ; Test busy only. Other status bits cannot prolong this wait.
00:D7EE  7E:271E   8   8   BNE $00:D7E8      ; Retry the read at $7E:2718 while busy.
00:D7F0  7E:2720   8   8   LDA $0000C3       ; Read the low-WRAM control shadow at a fixed address, independent of D.
00:D7F4  7E:2724   8   8   STA $4200         ; Restore the reloaded control byte via DBR. The store preserves the flags.
00:D7F7  7E:2727   8   8   RTL               ; A low, N and Z reflect the second shadow load.
```

### 03:8315

A caller with an established instruction boundary.

```asm
; Source    M   X   Instruction       Interpretation
03:8315   8   8   JSL $7E26A3       ; Publish the A byte and zero high selector before masking $4200. Submit Y low and poll again. X does not select a command.
```

### 00:D776

Vector 2, file $005776, runtime $7E:26A6.

Executed from `7E:26A6` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
00:D776  7E:26A6   8   8   BRL $00:D81A      ; BRL preserves the long return address. At runtime branch to $7E:274A.
```

### 00:D81A

Publish the A byte, zero high selector and X low. No Y write.

Executed from `7E:274A` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
00:D81A  7E:274A   8   8   PHA               ; Save the caller byte across polling. The stack remains one byte deeper until PLA.
00:D81B  7E:274B   8   8   LDA $007F5E       ; Read device status. Only bit 6 gates continuation.
00:D81F  7E:274F   8   8   AND #$40          ; Test busy only. Other status bits cannot prolong this wait.
00:D821  7E:2751   8   8   BNE $00:D81B      ; Retry the read at $7E:274B while busy.
00:D823  7E:2753   8   8   LDA $0000C3       ; Read the low-WRAM control shadow at a fixed address, independent of D.
00:D827  7E:2757   8   8   AND #$01          ; Keep automatic joypad enable only.
00:D829  7E:2759   8   8   STA $004200       ; Write the masked NMITIMEN value in bank zero.
00:D82D  7E:275D   8   8   PLA               ; Recover the caller byte.
00:D82E  7E:275E   8   8   STA $007F4D       ; Write the original low byte saved by PHA.
00:D832  7E:2762   8   8   LDA #$00
00:D834  7E:2764   8   8   STA $007F4E       ; Supply a zero high byte.
00:D838  7E:2768   8   8   TXA               ; Transfer the low index byte. M8 preserves B.
00:D839  7E:2769   8   8   STA $007F48       ; Submit the low X byte.
00:D83D  7E:276D   8   8   LDA $007F5E       ; Read device status. Only bit 6 gates continuation.
00:D841  7E:2771   8   8   AND #$40          ; Test busy only. Other status bits cannot prolong this wait.
00:D843  7E:2773   8   8   BNE $00:D83D      ; Retry the read at $7E:276D while busy.
00:D845  7E:2775   8   8   LDA $0000C3       ; Read the low-WRAM control shadow at a fixed address, independent of D.
00:D849  7E:2779   8   8   STA $4200         ; Restore the reloaded control byte via DBR. The store preserves the flags.
00:D84C  7E:277C   8   8   RTL               ; A low, N and Z reflect the second shadow load.
```

### 04:DAEE

A caller with an established instruction boundary.

```asm
; Source    M   X   Instruction       Interpretation
04:DAEE   8   8   JSL $7E26A6       ; Publish the A byte, zero high selector and X low. No Y write.
```

### 00:D779

Vector 3, file $005779, runtime $7E:26A9.

Executed from `7E:26A9` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
00:D779  7E:26A9   8  16   BRL $00:D86F      ; BRL preserves the long return address. At runtime branch to $7E:279F.
```

### 00:D86F

Use A for the $7F47 trigger. Both index registers survive. The descriptor cursor remains wide on the continuing-list path.

Executed from `7E:279F` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
00:D86F  7E:279F   8  16   PHA               ; Save the caller byte across polling. The stack remains one byte deeper until PLA.
00:D870  7E:27A0   8  16   LDA $007F5E       ; Read device status. Only bit 6 gates continuation.
00:D874  7E:27A4   8  16   AND #$40          ; Test busy only. Other status bits cannot prolong this wait.
00:D876  7E:27A6   8  16   BNE $00:D870      ; Retry the read at $7E:27A0 while busy.
00:D878  7E:27A8   8  16   LDA $0000C3       ; Read the low-WRAM control shadow at a fixed address, independent of D.
00:D87C  7E:27AC   8  16   AND #$01          ; Keep automatic joypad enable only.
00:D87E  7E:27AE   8  16   STA $004200       ; Write the masked NMITIMEN value in bank zero.
00:D882  7E:27B2   8  16   PLA               ; Recover the caller byte.
00:D883  7E:27B3   8  16   STA $007F47       ; Submit the A trigger after the descriptor registers have been programmed.
00:D887  7E:27B7   8  16   LDA $007F5E       ; Read device status. Only bit 6 gates continuation.
00:D88B  7E:27BB   8  16   AND #$40          ; Test busy only. Other status bits cannot prolong this wait.
00:D88D  7E:27BD   8  16   BNE $00:D887      ; Retry the read at $7E:27B7 while busy.
00:D88F  7E:27BF   8  16   LDA $0000C3       ; Read the low-WRAM control shadow at a fixed address, independent of D.
00:D893  7E:27C3   8  16   STA $4200         ; Restore the reloaded control byte via DBR. The store preserves the flags.
00:D896  7E:27C6   8  16   RTL               ; A low, N and Z reflect the second shadow load.
```

### 04:BD9B

A caller with an established instruction boundary.

```asm
; Source    M   X   Instruction       Interpretation
04:BD9B   8  16   JSL $7E26A9       ; Use A for the $7F47 trigger. Both index registers survive. The descriptor cursor remains wide on the continuing-list path.
```

### 00:D77C

Vector 4, file $00577C, runtime $7E:26AC.

Executed from `7E:26AC` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
00:D77C  7E:26AC   8   8   BRL $00:D897      ; BRL preserves the long return address. At runtime branch to $7E:27C7.
```

### 00:D897

Use A as the only command write to $7F4F. A later immediate write of $81 by this caller supersedes the restored shadow.

Executed from `7E:27C7` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
00:D897  7E:27C7   8   8   PHA               ; Save the caller byte across polling. The stack remains one byte deeper until PLA.
00:D898  7E:27C8   8   8   LDA $007F5E       ; Read device status. Only bit 6 gates continuation.
00:D89C  7E:27CC   8   8   AND #$40          ; Test busy only. Other status bits cannot prolong this wait.
00:D89E  7E:27CE   8   8   BNE $00:D898      ; Retry the read at $7E:27C8 while busy.
00:D8A0  7E:27D0   8   8   LDA $0000C3       ; Read the low-WRAM control shadow at a fixed address, independent of D.
00:D8A4  7E:27D4   8   8   AND #$01          ; Keep automatic joypad enable only.
00:D8A6  7E:27D6   8   8   STA $004200       ; Write the masked NMITIMEN value in bank zero.
00:D8AA  7E:27DA   8   8   PLA               ; Recover the caller byte.
00:D8AB  7E:27DB   8   8   STA $007F4F       ; Submit the restored A byte.
00:D8AF  7E:27DF   8   8   LDA $007F5E       ; Read device status. Only bit 6 gates continuation.
00:D8B3  7E:27E3   8   8   AND #$40          ; Test busy only. Other status bits cannot prolong this wait.
00:D8B5  7E:27E5   8   8   BNE $00:D8AF      ; Retry the read at $7E:27DF while busy.
00:D8B7  7E:27E7   8   8   LDA $0000C3       ; Read the low-WRAM control shadow at a fixed address, independent of D.
00:D8BB  7E:27EB   8   8   STA $4200         ; Restore the reloaded control byte via DBR. The store preserves the flags.
00:D8BE  7E:27EE   8   8   RTL               ; A low, N and Z reflect the second shadow load.
```

### 03:8EA7

Tail of the DMA setup after the previous channel-zero start.

```asm
; Source    M   X   Instruction       Interpretation
03:8EA7   8   8   LDA #$00          ; Pass zero.
03:8EA9   8   8   JSL $7E26AC       ; Dispatch through WRAM.
03:8EAD   8   8   LDA #$81
03:8EAF   8   8   STA $4200         ; Request $81 even if the shadow differs.
03:8EB2   8   8   RTS               ; Local return.
```

### 00:D77F

Vector 5, file $00577F, runtime $7E:26AF.

Executed from `7E:26AF` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
00:D77F  7E:26AF   8   8   BRL $00:D84D      ; BRL preserves the long return address. At runtime branch to $7E:277D.
```

### 00:D84D

Publish A and zero high selector, then X low. Leave interrupt control to the caller.

Executed from `7E:277D` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
00:D84D  7E:277D   8   8   PHA               ; Save the caller byte across polling. The stack remains one byte deeper until PLA.
00:D84E  7E:277E   8   8   LDA $007F5E       ; Read device status. Only bit 6 gates continuation.
00:D852  7E:2782   8   8   AND #$40          ; Test busy only. Other status bits cannot prolong this wait.
00:D854  7E:2784   8   8   BNE $00:D84E      ; Retry the read at $7E:277E while busy.
00:D856  7E:2786   8   8   PLA               ; Recover the caller byte.
00:D857  7E:2787   8   8   STA $007F4D       ; Write the original low byte saved by PHA.
00:D85B  7E:278B   8   8   LDA #$00
00:D85D  7E:278D   8   8   STA $007F4E       ; Supply a zero high byte.
00:D861  7E:2791   8   8   TXA               ; Transfer the low index byte. M8 preserves B.
00:D862  7E:2792   8   8   STA $007F48       ; Submit the low X byte.
00:D866  7E:2796   8   8   LDA $007F5E       ; Read device status. Only bit 6 gates continuation.
00:D86A  7E:279A   8   8   AND #$40          ; Test busy only. Other status bits cannot prolong this wait.
00:D86C  7E:279C   8   8   BNE $00:D866      ; Retry the read at $7E:2796 while busy.
00:D86E  7E:279E   8   8   RTL               ; The final AND produced zero. N clear, Z set.
```

### 07:80AC

Caller owns the hardware mask and CPU interrupt flag.

```asm
; Source    M   X   Instruction       Interpretation
07:80AC   8   8   LDA #$31          ; Select $31 at NMITIMEN outside the service.
07:80AE   8   8   STA $4200
07:80B1   8   8   SEI               ; Mask the CPU IRQ during the call.
07:80B2   8   8   LDA #$05          ; Program selector five.
07:80B4   8   8   LDX #$00          ; X zero.
07:80B6   8   8   JSL $7E26AF       ; The callee neither masks nor restores $4200.
07:80BA   8   8   CLI               ; Explicit CLI. A and Z still describe the final poll.
```

### 00:D782

Vector 6, file $005782, runtime $7E:26B2.

Executed from `7E:26B2` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
00:D782  7E:26B2   8   8   BRL $00:D7F8      ; BRL preserves the long return address. At runtime branch to $7E:2728.
```

### 00:D7F8

Publish A and zero high selector, then Y low. Leave interrupt control to the caller.

Executed from `7E:2728` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
00:D7F8  7E:2728   8   8   PHA               ; Save the caller byte across polling. The stack remains one byte deeper until PLA.
00:D7F9  7E:2729   8   8   LDA $007F5E       ; Read device status. Only bit 6 gates continuation.
00:D7FD  7E:272D   8   8   AND #$40          ; Test busy only. Other status bits cannot prolong this wait.
00:D7FF  7E:272F   8   8   BNE $00:D7F9      ; Retry the read at $7E:2729 while busy.
00:D801  7E:2731   8   8   PLA               ; Recover the caller byte.
00:D802  7E:2732   8   8   STA $007F4D       ; Write the original low byte saved by PHA.
00:D806  7E:2736   8   8   LDA #$00
00:D808  7E:2738   8   8   STA $007F4E       ; Supply a zero high byte.
00:D80C  7E:273C   8   8   TYA               ; Transfer the low index byte. M8 preserves B.
00:D80D  7E:273D   8   8   STA $007F4F       ; Submit the low Y byte.
00:D811  7E:2741   8   8   LDA $007F5E       ; Read device status. Only bit 6 gates continuation.
00:D815  7E:2745   8   8   AND #$40          ; Test busy only. Other status bits cannot prolong this wait.
00:D817  7E:2747   8   8   BNE $00:D811      ; Retry the read at $7E:2741 while busy.
00:D819  7E:2749   8   8   RTL               ; The final AND produced zero. N clear, Z set.
```

### 07:80D5

Caller owns the hardware mask and CPU interrupt flag.

```asm
; Source    M   X   Instruction       Interpretation
07:80D5   8   8   LDA #$31          ; Select $31 at NMITIMEN outside the service.
07:80D7   8   8   STA $4200
07:80DA   8   8   SEI               ; Mask the CPU IRQ during the call.
07:80DB   8   8   LDA #$05          ; Program selector five.
07:80DD   8   8   LDY #$00          ; Y zero.
07:80DF   8   8   JSL $7E26B2       ; The callee neither masks nor restores $4200.
07:80E3   8   8   CLI               ; Explicit CLI. A and Z still describe the final poll.
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-interrupts.md`
- `tools/parity/test_native_relocation.py`
- `XSharpShared/Engine/Parity/X2Cx4Geometry.cs`
- `docs/parity/native-code/x3/x3-shared-03822d.md`
- `docs/parity/native-code/x3/x3-shared-05a216.md`
- `docs/parity/native-code/x3/x3-shared-00dd55.md`
- `XSharp/Engine/BaseEngine.cs`

## Open questions

- The regression connects each two-row producer to the corresponding consumer and the relocated transfer worker. A status fixture reports ready. The executed wrappers write selectors 8, 8, 2 and X values 1, 1, 0. Only the first two also submit Y values 1, 0. Starting at $1F67=$FF suppresses the transfer by wrapping to zero. A prior value of five still requests only one transfer. The test invokes each stage in turn, without modeling interrupt arrival.
- The X2 and X3 USA copies match byte for byte. Their callers, input registers and subsequent consumers differ. X1 does not install these copies. No comparable X1 device timing is implied.
- BaseEngine.UpdateSpriteLayer can describe a managed list. It does not establish the register traffic at $04:DADB or the $03:8315 projection delay. Test the device result separately from the queue drain and the preview cursor.
- The probes execute the real loader and copied instructions against explicit status inputs. They check polling, register preservation and ordered writes. No device computation, interrupt timing, transfer contents or duration is simulated. Confirm caller reach and the control shadow on the relevant console paths.
