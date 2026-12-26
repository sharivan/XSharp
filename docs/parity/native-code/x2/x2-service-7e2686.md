# X2 — Cx4 command vectors, busy polling and interrupt control in WRAM

At $00:CE41 the reset helper copies the 335 bytes at $00:CCF2..$00:CE40 (file $004CF2..$004E40) to $7E:2680..$7E:27CE. This table has seven three-byte BRL instructions. Its relative displacements do not encode absolute source pointers. Each JSL reaches one branch, then the selected body returns directly to the caller with RTL. All bodies require M8. They preserve the hidden B byte, both index registers and their width, D, DBR, C, V and the interrupt flag. While bit 6 at $00:7F5E is high the current poll repeats with no timeout. The first five entries temporarily publish $00:00C3 AND 1 at $00:4200, then read the shadow again and restore it via DBR:$4200. DBR must select an I/O mirror for that last write. A low and N/Z then reflect the final shadow. The last two leave $4200 alone and return A low zero, Z set and N clear. The existing x2-service-00d25a and x2-actor-4c reviews already cover vectors $2680 and $2683 with their bodies. This page adds the remaining five. The tests exercise all seven via WRAM, including the two earlier entries.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| CPU bus | $7F5E | 1 | Busy flag in bit six. Masking every other bit means even $BF permits progress. | `00:CD9D`, `00:CDBF`, `00:CDF2`, `00:CE09`, `00:CE1A`, `00:CE31`, `00:CDD0`, `00:CDE8`, `00:CD7B`, `00:CD93` |
| CPU bus | $00C3 | 1 | Read the low-WRAM control shadow at a fixed address, independent of D. | `00:CDA5`, `00:CDC7`, `00:CDFA`, `00:CE11`, `00:CE22`, `00:CE39` |
| CPU bus | $4200 | 1 | First five vectors use a long store to clear all bits except bit zero, then an absolute store to restore the current shadow. No shadow write here. | `00:CDAB`, `00:CDCB`, `00:CE00`, `00:CE15`, `00:CE28`, `00:CE3D` |
| CPU bus | $7F4D | 1 | Write the original low byte saved by PHA. | `00:CDB0`, `00:CDD9`, `00:CD84` |
| CPU bus | $7F4E | 1 | Supply a zero high byte. | `00:CDB6`, `00:CDDF`, `00:CD8A` |
| CPU bus | $7F48 | 1 | Submit the low X byte. | `00:CDBB`, `00:CDE4` |
| CPU bus | $7F4F | 1 | Command byte. Y supplies it on vectors zero, one and six. Vector four forwards the original A instead. | `00:CE2D`, `00:CD8F` |
| CPU bus | $7F47 | 1 | Submit the A trigger after the descriptor registers have been programmed. | `00:CE05` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:97A3` | `86 26 7E` | encoded | `7E:2686` | `00:97A2` | Vector 2. The ROM source is $00:CCF8. |
| `08:CAA9` | `89 26 7E` | encoded | `7E:2689` | `08:CAA8` | Vector 3. The ROM source is $00:CCFB. |
| `00:D364` | `8C 26 7E` | encoded | `7E:268C` | `00:D363` | Vector 4. The ROM source is $00:CCFE. |
| `07:80B8` | `8F 26 7E` | encoded | `7E:268F` | `07:80B7` | Vector 5. The ROM source is $00:CD01. |
| `07:80E1` | `92 26 7E` | encoded | `7E:2692` | `07:80E0` | Vector 6. The ROM source is $00:CD04. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:CCF8

Vector 2, file $004CF8, runtime $7E:2686.

Executed from `7E:2686` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
00:CCF8  7E:2686   8   8   BRL $00:CD9C      ; BRL preserves the long return address. At runtime branch to $7E:272A.
```

### 00:CD9C

Publish the A byte, zero high selector and X low. No Y write.

Executed from `7E:272A` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
00:CD9C  7E:272A   8   8   PHA               ; Save the caller byte across polling. The stack remains one byte deeper until PLA.
00:CD9D  7E:272B   8   8   LDA $007F5E       ; Read device status. Only bit 6 gates continuation.
00:CDA1  7E:272F   8   8   AND #$40          ; Test busy only. Other status bits cannot prolong this wait.
00:CDA3  7E:2731   8   8   BNE $00:CD9D      ; Retry the read at $7E:272B while busy.
00:CDA5  7E:2733   8   8   LDA $0000C3       ; Read the low-WRAM control shadow at a fixed address, independent of D.
00:CDA9  7E:2737   8   8   AND #$01          ; Keep automatic joypad enable only.
00:CDAB  7E:2739   8   8   STA $004200       ; Write the masked NMITIMEN value in bank zero.
00:CDAF  7E:273D   8   8   PLA               ; Recover the caller byte.
00:CDB0  7E:273E   8   8   STA $007F4D       ; Write the original low byte saved by PHA.
00:CDB4  7E:2742   8   8   LDA #$00
00:CDB6  7E:2744   8   8   STA $007F4E       ; Supply a zero high byte.
00:CDBA  7E:2748   8   8   TXA               ; Transfer the low index byte. M8 preserves B.
00:CDBB  7E:2749   8   8   STA $007F48       ; Submit the low X byte.
00:CDBF  7E:274D   8   8   LDA $007F5E       ; Read device status. Only bit 6 gates continuation.
00:CDC3  7E:2751   8   8   AND #$40          ; Test busy only. Other status bits cannot prolong this wait.
00:CDC5  7E:2753   8   8   BNE $00:CDBF      ; Retry the read at $7E:274D while busy.
00:CDC7  7E:2755   8   8   LDA $0000C3       ; Read the low-WRAM control shadow at a fixed address, independent of D.
00:CDCB  7E:2759   8   8   STA $4200         ; Restore the reloaded control byte via DBR. The store preserves the flags.
00:CDCE  7E:275C   8   8   RTL               ; A low, N and Z reflect the second shadow load.
```

### 00:97A2

A caller with an established instruction boundary.

```asm
; Source    M   X   Instruction       Interpretation
00:97A2   8   8   JSL $7E2686       ; Publish the A byte, zero high selector and X low. No Y write.
```

### 00:CCFB

Vector 3, file $004CFB, runtime $7E:2689.

Executed from `7E:2689` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
00:CCFB  7E:2689   8  16   BRL $00:CDF1      ; BRL preserves the long return address. At runtime branch to $7E:277F.
```

### 00:CDF1

Use A for the $7F47 trigger. Both index registers survive. The descriptor cursor remains wide on the continuing-list path.

Executed from `7E:277F` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
00:CDF1  7E:277F   8  16   PHA               ; Save the caller byte across polling. The stack remains one byte deeper until PLA.
00:CDF2  7E:2780   8  16   LDA $007F5E       ; Read device status. Only bit 6 gates continuation.
00:CDF6  7E:2784   8  16   AND #$40          ; Test busy only. Other status bits cannot prolong this wait.
00:CDF8  7E:2786   8  16   BNE $00:CDF2      ; Retry the read at $7E:2780 while busy.
00:CDFA  7E:2788   8  16   LDA $0000C3       ; Read the low-WRAM control shadow at a fixed address, independent of D.
00:CDFE  7E:278C   8  16   AND #$01          ; Keep automatic joypad enable only.
00:CE00  7E:278E   8  16   STA $004200       ; Write the masked NMITIMEN value in bank zero.
00:CE04  7E:2792   8  16   PLA               ; Recover the caller byte.
00:CE05  7E:2793   8  16   STA $007F47       ; Submit the A trigger after the descriptor registers have been programmed.
00:CE09  7E:2797   8  16   LDA $007F5E       ; Read device status. Only bit 6 gates continuation.
00:CE0D  7E:279B   8  16   AND #$40          ; Test busy only. Other status bits cannot prolong this wait.
00:CE0F  7E:279D   8  16   BNE $00:CE09      ; Retry the read at $7E:2797 while busy.
00:CE11  7E:279F   8  16   LDA $0000C3       ; Read the low-WRAM control shadow at a fixed address, independent of D.
00:CE15  7E:27A3   8  16   STA $4200         ; Restore the reloaded control byte via DBR. The store preserves the flags.
00:CE18  7E:27A6   8  16   RTL               ; A low, N and Z reflect the second shadow load.
```

### 08:CAA8

A caller with an established instruction boundary.

```asm
; Source    M   X   Instruction       Interpretation
08:CAA8   8  16   JSL $7E2689       ; Use A for the $7F47 trigger. Both index registers survive. The descriptor cursor remains wide on the continuing-list path.
```

### 00:CCFE

Vector 4, file $004CFE, runtime $7E:268C.

Executed from `7E:268C` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
00:CCFE  7E:268C   8   8   BRL $00:CE19      ; BRL preserves the long return address. At runtime branch to $7E:27A7.
```

### 00:CE19

Use A as the only command write to $7F4F. A later immediate write of $81 by this caller supersedes the restored shadow.

Executed from `7E:27A7` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
00:CE19  7E:27A7   8   8   PHA               ; Save the caller byte across polling. The stack remains one byte deeper until PLA.
00:CE1A  7E:27A8   8   8   LDA $007F5E       ; Read device status. Only bit 6 gates continuation.
00:CE1E  7E:27AC   8   8   AND #$40          ; Test busy only. Other status bits cannot prolong this wait.
00:CE20  7E:27AE   8   8   BNE $00:CE1A      ; Retry the read at $7E:27A8 while busy.
00:CE22  7E:27B0   8   8   LDA $0000C3       ; Read the low-WRAM control shadow at a fixed address, independent of D.
00:CE26  7E:27B4   8   8   AND #$01          ; Keep automatic joypad enable only.
00:CE28  7E:27B6   8   8   STA $004200       ; Write the masked NMITIMEN value in bank zero.
00:CE2C  7E:27BA   8   8   PLA               ; Recover the caller byte.
00:CE2D  7E:27BB   8   8   STA $007F4F       ; Submit the restored A byte.
00:CE31  7E:27BF   8   8   LDA $007F5E       ; Read device status. Only bit 6 gates continuation.
00:CE35  7E:27C3   8   8   AND #$40          ; Test busy only. Other status bits cannot prolong this wait.
00:CE37  7E:27C5   8   8   BNE $00:CE31      ; Retry the read at $7E:27BF while busy.
00:CE39  7E:27C7   8   8   LDA $0000C3       ; Read the low-WRAM control shadow at a fixed address, independent of D.
00:CE3D  7E:27CB   8   8   STA $4200         ; Restore the reloaded control byte via DBR. The store preserves the flags.
00:CE40  7E:27CE   8   8   RTL               ; A low, N and Z reflect the second shadow load.
```

### 00:D361

Tail of the DMA setup after the previous channel-zero start.

```asm
; Source    M   X   Instruction       Interpretation
00:D361   8   8   LDA #$00          ; Pass zero.
00:D363   8   8   JSL $7E268C       ; Dispatch through WRAM.
00:D367   8   8   LDA #$81
00:D369   8   8   STA $4200         ; Request $81 even if the shadow differs.
00:D36C   8   8   RTS               ; Local return.
```

### 00:CD01

Vector 5, file $004D01, runtime $7E:268F.

Executed from `7E:268F` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
00:CD01  7E:268F   8   8   BRL $00:CDCF      ; BRL preserves the long return address. At runtime branch to $7E:275D.
```

### 00:CDCF

Publish A and zero high selector, then X low. Leave interrupt control to the caller.

Executed from `7E:275D` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
00:CDCF  7E:275D   8   8   PHA               ; Save the caller byte across polling. The stack remains one byte deeper until PLA.
00:CDD0  7E:275E   8   8   LDA $007F5E       ; Read device status. Only bit 6 gates continuation.
00:CDD4  7E:2762   8   8   AND #$40          ; Test busy only. Other status bits cannot prolong this wait.
00:CDD6  7E:2764   8   8   BNE $00:CDD0      ; Retry the read at $7E:275E while busy.
00:CDD8  7E:2766   8   8   PLA               ; Recover the caller byte.
00:CDD9  7E:2767   8   8   STA $007F4D       ; Write the original low byte saved by PHA.
00:CDDD  7E:276B   8   8   LDA #$00
00:CDDF  7E:276D   8   8   STA $007F4E       ; Supply a zero high byte.
00:CDE3  7E:2771   8   8   TXA               ; Transfer the low index byte. M8 preserves B.
00:CDE4  7E:2772   8   8   STA $007F48       ; Submit the low X byte.
00:CDE8  7E:2776   8   8   LDA $007F5E       ; Read device status. Only bit 6 gates continuation.
00:CDEC  7E:277A   8   8   AND #$40          ; Test busy only. Other status bits cannot prolong this wait.
00:CDEE  7E:277C   8   8   BNE $00:CDE8      ; Retry the read at $7E:2776 while busy.
00:CDF0  7E:277E   8   8   RTL               ; The final AND produced zero. N clear, Z set.
```

### 07:80AD

Caller owns the hardware mask and CPU interrupt flag.

```asm
; Source    M   X   Instruction       Interpretation
07:80AD   8   8   LDA #$31          ; Select $31 at NMITIMEN outside the service.
07:80AF   8   8   STA $4200
07:80B2   8   8   SEI               ; Mask the CPU IRQ during the call.
07:80B3   8   8   LDA #$05          ; Program selector five.
07:80B5   8   8   LDX #$00          ; X zero.
07:80B7   8   8   JSL $7E268F       ; The callee neither masks nor restores $4200.
07:80BB   8   8   CLI               ; Explicit CLI. A and Z still describe the final poll.
```

### 00:CD04

Vector 6, file $004D04, runtime $7E:2692.

Executed from `7E:2692` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
00:CD04  7E:2692   8   8   BRL $00:CD7A      ; BRL preserves the long return address. At runtime branch to $7E:2708.
```

### 00:CD7A

Publish A and zero high selector, then Y low. Leave interrupt control to the caller.

Executed from `7E:2708` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
00:CD7A  7E:2708   8   8   PHA               ; Save the caller byte across polling. The stack remains one byte deeper until PLA.
00:CD7B  7E:2709   8   8   LDA $007F5E       ; Read device status. Only bit 6 gates continuation.
00:CD7F  7E:270D   8   8   AND #$40          ; Test busy only. Other status bits cannot prolong this wait.
00:CD81  7E:270F   8   8   BNE $00:CD7B      ; Retry the read at $7E:2709 while busy.
00:CD83  7E:2711   8   8   PLA               ; Recover the caller byte.
00:CD84  7E:2712   8   8   STA $007F4D       ; Write the original low byte saved by PHA.
00:CD88  7E:2716   8   8   LDA #$00
00:CD8A  7E:2718   8   8   STA $007F4E       ; Supply a zero high byte.
00:CD8E  7E:271C   8   8   TYA               ; Transfer the low index byte. M8 preserves B.
00:CD8F  7E:271D   8   8   STA $007F4F       ; Submit the low Y byte.
00:CD93  7E:2721   8   8   LDA $007F5E       ; Read device status. Only bit 6 gates continuation.
00:CD97  7E:2725   8   8   AND #$40          ; Test busy only. Other status bits cannot prolong this wait.
00:CD99  7E:2727   8   8   BNE $00:CD93      ; Retry the read at $7E:2721 while busy.
00:CD9B  7E:2729   8   8   RTL               ; The final AND produced zero. N clear, Z set.
```

### 07:80D6

Caller owns the hardware mask and CPU interrupt flag.

```asm
; Source    M   X   Instruction       Interpretation
07:80D6   8   8   LDA #$31          ; Select $31 at NMITIMEN outside the service.
07:80D8   8   8   STA $4200
07:80DB   8   8   SEI               ; Mask the CPU IRQ during the call.
07:80DC   8   8   LDA #$05          ; Program selector five.
07:80DE   8   8   LDY #$00          ; Y zero.
07:80E0   8   8   JSL $7E2692       ; The callee neither masks nor restores $4200.
07:80E4   8   8   CLI               ; Explicit CLI. A and Z still describe the final poll.
```

## Sources

- `docs/parity/native-code/x2/x2-boot-scheduler.md`
- `docs/parity/native-code/x2/x2-interrupts.md`
- `tools/parity/test_native_relocation.py`
- `XSharpShared/Engine/Parity/X2Cx4Geometry.cs`
- `docs/parity/native-code/x2/x2-service-00d25a.md`
- `docs/parity/native-code/x2/x2-actor-4c.md`
- `docs/parity/native-code/x2/x2-shared-08ca5c.md`
- `docs/parity/native-code/x2/x2-shared-04cb8e.md`
- `XSharp.Gameplay.X2/X2SpriteGraphicsControl.cs`

## Open questions

- The regression connects each two-row producer to the corresponding consumer and the relocated transfer worker. A status fixture reports ready. The executed wrappers write selectors 8, 8, 2 and X values 1, 1, 0. Only the first two also submit Y values 1, 0. Starting at $1F67=$FF suppresses the transfer by wrapping to zero. A prior value of five still requests only one transfer. The test invokes each stage in turn, without modeling interrupt arrival.
- The X2 and X3 USA copies match byte for byte. Their callers, input registers and subsequent consumers differ. X1 does not install these copies. No comparable X1 device timing is implied.
- X2SpriteGraphicsControl handles higher-level request selection. X2Cx4Geometry computes geometry. Compare projection results independently of the poll count and interrupt state, especially the wide X preserved at $08:CAA8.
- The probes execute the real loader and copied instructions against explicit status inputs. They check polling, register preservation and ordered writes. No device computation, interrupt timing, transfer contents or duration is simulated. Confirm caller reach and the control shadow on the relevant console paths.
