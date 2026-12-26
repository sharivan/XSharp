# X2 — Saving and restoring a VRAM window through DMA channel zero

Entry `$00:CB05` at file offset `$004B05` in the unheadered image. The opening call at $00:C3D2 prepares a readback from VRAM word $5800 to $7F:A400. Its counterpart at $00:CB43 (file $004B43) requests the reverse direction on close. Both bracket one 4096-byte mode-one channel-zero request with writes to $4200, disable HDMA and select VMAIN $80. Only readback accesses $213A once after loading the VRAM address and before starting DMA. Both use M8/X8, DBR=$06 and a mirrored register bank. D=0 on these paths but the helpers do not use direct-page storage. B:A returns with B=$58 and low byte $C3 shadow OR $80, N set, Z clear and C/V unchanged.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $00C3 | 1 | Source of both NMITIMEN values. | `08:E47B`, `08:E484` |
| Bank $7F | $A400 | 4096 | Backup interval through $B3FF inclusive. A request alone does not prove the transfer completed. | `00:CB18`, `00:CB25`, `00:CB2B`, `00:CB56`, `00:CB63`, `00:CB69` |
| VRAM word | $5800 | 4096 | Programmed transfer start and byte count. | `00:CB31`, `00:CB36`, `00:CB6F` |
| DMA channel zero | $4300 | 7 | Direction, B-bus port, A-bus address and bank, length in bytes. | `00:CB13`, `00:CB18`, `00:CB1D`, `00:CB25`, `00:CB2B`, `00:CB51`, `00:CB56`, `00:CB5B`, `00:CB63`, `00:CB69` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:C3D3` | `05 CB` | `00` | `00:CB05` | `00:C3D2` | Save the existing VRAM window before the menu setup requests. |
| `00:C47F` | `43 CB` | `00` | `00:CB43` | `00:C47E` | Restore the same window before rebuilding the foreground. |
| `00:CB06` | `84 E4 08` | encoded | `08:E484` | `00:CB05` | Write only bit zero of the interrupt shadow to $4200. |
| `00:CB3F` | `7B E4 08` | encoded | `08:E47B` | `00:CB3E` | Reenable interrupt-shadow bits plus NMI through $4200. |
| `00:CB44` | `84 E4 08` | encoded | `08:E484` | `00:CB43` | Select only the controller bit in $4200. |
| `00:CB7A` | `7B E4 08` | encoded | `08:E47B` | `00:CB79` | Restore the shadow OR $80 to $4200. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:C3D2

Forced-blank pause setup under the system direct page.

```asm
; Source    M   X   Instruction       Interpretation
00:C3D2   8   8   JSR $CB05         ; Save the existing VRAM window before the menu setup requests.
```

### 00:C47E

Forced-blank pause close.

```asm
; Source    M   X   Instruction       Interpretation
00:C47E   8   8   JSR $CB43         ; Restore the same window before rebuilding the foreground.
```

### 00:CB05

Readback. The address is in words while the DMA length is in bytes.

```asm
; Source    M   X   Instruction       Interpretation
00:CB05   8   8   JSL $08E484       ; Write only bit zero of the interrupt shadow to $4200.
00:CB09   8   8   STZ $420C         ; Disable HDMA channels together.
00:CB0C   8   8   LDA #$80
00:CB0E   8   8   STA $2115         ; Use high-byte increment for the VRAM read ports.
00:CB11   8   8   LDA #$39
00:CB13   8   8   STA $4301         ; Target the $2139/$213A read pair.
00:CB16   8   8   LDA #$7F
00:CB18   8   8   STA $4304         ; A-bus destination bank $7F.
00:CB1B   8   8   LDA #$81
00:CB1D   8   8   STA $4300         ; Mode one, B-bus to A-bus.
00:CB20   8   8   REP #$20
00:CB22  16   8   LDA #$A400
00:CB25  16   8   STA $4302         ; Start the A-bus pointer at $A400.
00:CB28  16   8   LDA #$1000
00:CB2B  16   8   STA $4305         ; Set the transfer length to $1000 bytes.
00:CB2E  16   8   LDA #$5800
00:CB31  16   8   STA $2116         ; Write the VRAM word address to $2116 and $2117.
00:CB34  16   8   SEP #$20
00:CB36   8   8   LDA $213A         ; Read the high data port once. The following immediate discards its value.
00:CB39   8   8   LDA #$01
00:CB3B   8   8   STA $420B         ; Request channel zero only.
00:CB3E   8   8   JSL $08E47B       ; Reenable interrupt-shadow bits plus NMI through $4200.
00:CB42   8   8   RTS               ; Return with byte A and unchanged indexes.
```

### 00:CB43

Reverse transfer. The fixed window and length are identical.

```asm
; Source    M   X   Instruction       Interpretation
00:CB43   8   8   JSL $08E484       ; Select only the controller bit in $4200.
00:CB47   8   8   STZ $420C         ; Clear HDMAEN before changing channel zero.
00:CB4A   8   8   LDA #$80
00:CB4C   8   8   STA $2115         ; Advance VRAM after the high-byte write.
00:CB4F   8   8   LDA #$18
00:CB51   8   8   STA $4301         ; Use $2118/$2119 for the write pair.
00:CB54   8   8   LDA #$7F
00:CB56   8   8   STA $4304         ; A-bus source bank $7F.
00:CB59   8   8   LDA #$01
00:CB5B   8   8   STA $4300         ; Mode one, A-bus to B-bus.
00:CB5E   8   8   REP #$20
00:CB60  16   8   LDA #$A400
00:CB63  16   8   STA $4302         ; Use the same $A400 start.
00:CB66  16   8   LDA #$1000
00:CB69  16   8   STA $4305         ; Request $1000 bytes.
00:CB6C  16   8   LDA #$5800
00:CB6F  16   8   STA $2116         ; Install the same VRAM word base.
00:CB72  16   8   SEP #$20
00:CB74   8   8   LDA #$01
00:CB76   8   8   STA $420B         ; Start channel zero directly without reading a VRAM port.
00:CB79   8   8   JSL $08E47B       ; Restore the shadow OR $80 to $4200.
00:CB7D   8   8   RTS               ; Return without touching the saved shadow or HDMAEN again.
```

### 08:E47B

Final interrupt-mask write.

```asm
; Source    M   X   Instruction       Interpretation
08:E47B   8   8   LDA $00C3         ; Read the full unmodified shadow.
08:E47E   8   8   ORA #$80          ; Force NMI enable. This determines final N and Z.
08:E480   8   8   STA $4200         ; Write NMITIMEN without changing the shadow.
08:E483   8   8   RTL
```

### 08:E484

Initial interrupt-mask write.

```asm
; Source    M   X   Instruction       Interpretation
08:E484   8   8   LDA $00C3         ; Read the same shadow.
08:E487   8   8   AND #$01          ; Retain only automatic controller read enable.
08:E489   8   8   STA $4200         ; Write NMITIMEN. This is a device write and does not set the CPU I flag.
08:E48C   8   8   RTL
```

## Sources

- `docs/parity/native-code/x2/x2-pause-open.md`
- `docs/parity/native-code/x2/x2-pause-return.md`
- `docs/parity/native-code/x2/x2-shared-00885b.md`
- `docs/parity/native-code/x2/x2-service-7e2043.md`
- `docs/parity/native-code/x2/x2-service-7e219d.md`
- `docs/native-pause-menus.md`
- `XSharpShared/Engine/Menus/NativePauseMenuVideo.cs`
- `XSharpShared/Engine/Menus/X2PauseMenuRaster.cs`
- `tools/parity/test_x2_bank00_high.py`

## Open questions

- NativePauseMenuVideo maintains front and queued views. X2PauseMenuRaster restores host template cells independently. This CPU path instead programs a 4096-byte backup and restore using the same WRAM window. View-level agreement alone does not establish which original VRAM contents survive the transition.
- Verify the exact twelve register setup bytes through $2117, the single read only on save, the channel-zero request and the final $4200 write. The test uses four different interrupt shadows and explicitly supplies the $213A read. Neither helper writes the old HDMA mask back.
- The probes cover the two transfer requests. No VRAM buffer hardware, transfer progress, data value, NMI race or display interval was simulated. A capture must verify the actual read buffer state and the first and last words restored.
