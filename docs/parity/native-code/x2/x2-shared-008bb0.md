# X2 — First opening screen, Start gate and register handoff

Entry `$00:8BB0` at file offset `$000BB0` in the unheadered image. Opening dispatch $00:8B4D indexes a short table with D+$3A. Its first entry at $00:8B58 (file $000B58) commits phase two before any request, then prepares the two scroll layers. A completed one-count input wait at $8BB0 can replace the stack and abandon the current call via $883D. The returning path runs $9248, limits NMITIMEN to bit zero, builds the VRAM pattern and requests a separate WRAM clear. It then enables NMI before setting the brightness shadow. D=0, DBR=$06 and M8/X8 are assumed. The unskipped RTS leaves A.low=15, N=Z=0. Its final helper leaves C and V unchanged.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| D | $3A | 1 | Opening dispatch byte displacement, zero on first entry, then two. | `00:8B4D`, `00:8B5E` |
| D | $D6 | 1 | Scene-local initial byte $FF. | `00:8B67` |
| Low WRAM | $00C1 | 2 | Main and sub screen-enable shadows. | `00:8B76`, `00:8B7B` |
| Low WRAM | $00C9 | 2 | CGWSEL and CGADSUB shadows, written in reverse address order. | `00:8B85`, `00:8B80` |
| Low WRAM | $00B4 | 1 | Brightness shadow, restored after the interrupt enable call. | `00:8BC7`, `08:E477` |
| PPU | $2107 | 2 | BG1SC and BG2SC, corresponding to word bases $5000 and $5800 and the same size mode. | `00:8B8A`, `00:8B8F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:8B52` | `58 8B` | `00` | `00:8B58` | `00:8B4F` | First opening setup, before the two-record motion phase. |
| `00:8B59` | `61 E4 08` | encoded | `08:E461` | `00:8B58` | Request forced blank and update the shadow. |
| `00:8B63` | `65 84` | `00` | `00:8465` | `00:8B62` | Select $1C. Only call order is considered. |
| `00:8B6C` | `B6 AF` | `00` | `00:AFB6` | `00:8B6B` | Submit list at byte displacement $46. |
| `00:8B71` | `11 80 01` | encoded | `01:8011` | `00:8B70` | Load palette descriptor $CC. |
| `00:8BB1` | `32 88 00` | encoded | `00:8832` | `00:8BB0` | Wait and check the Start edge. Only the unskipped path returns here. |
| `00:8BB5` | `48 92` | `00` | `00:9248` | `00:8BB4` | Prepare the palette, transfer queue and three VRAM regions. |
| `00:8BB8` | `84 E4 08` | encoded | `08:E484` | `00:8BB7` | Temporarily publish NMITIMEN shadow bit zero only. |
| `00:8BBC` | `C3 82 07` | encoded | `07:82C3` | `00:8BBB` | Write the patterned VRAM area plus a long zero tail. |
| `00:8BC0` | `05 83 07` | encoded | `07:8305` | `00:8BBF` | Request the existing channel-one fill of $7E:B000..D7FF. |
| `00:8BC4` | `7B E4 08` | encoded | `08:E47B` | `00:8BC3` | Restore the interrupt shadow with NMI enabled. |
| `00:8BC8` | `75 E4 08` | encoded | `08:E475` | `00:8BC7` | Only now publish brightness 15 to RAM. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:8B4D

Existing opening dispatch, repeated to anchor the first table word.

```asm
; Source    M   X   Instruction       Interpretation
00:8B4D   8   8   LDX $3A           ; Byte offset in the current scene record.
00:8B4F   8   8   JMP ($8B52,X)     ; Bank-zero target words. Offset zero enters $8B58.
```

### 00:8B58

Enter forced blank and choose the two layers.

```asm
; Source    M   X   Instruction       Interpretation
00:8B58   8   8   JSL $08E461       ; Request forced blank and update the shadow.
00:8B5C   8   8   LDA #$02
00:8B5E   8   8   STA $3A           ; Advance before calling the potentially blocking selector.
00:8B60   8   8   LDA #$1C
00:8B62   8   8   JSR $8465         ; Select $1C. Only call order is considered.
00:8B65   8   8   LDA #$FF
00:8B67   8   8   STA $D6           ; Initialize scene scratch to $FF.
00:8B69   8   8   LDY #$46
00:8B6B   8   8   JSR $AFB6         ; Submit list at byte displacement $46.
00:8B6E   8   8   LDY #$CC
00:8B70   8   8   JSL $018011       ; Load palette descriptor $CC.
00:8B74   8   8   LDA #$13
00:8B76   8   8   STA $00C1         ; Main-screen shadow $13.
00:8B79   8   8   LDA #$12
00:8B7B   8   8   STA $00C2         ; Subscreen shadow $12.
00:8B7E   8   8   LDA #$63
00:8B80   8   8   STA $00CA         ; CGADSUB shadow $63.
00:8B83   8   8   LDA #$02
00:8B85   8   8   STA $00C9         ; CGWSEL shadow two.
00:8B88   8   8   LDA #$52
00:8B8A   8   8   STA $2107         ; BG1SC=$52.
00:8B8D   8   8   LDA #$5A
00:8B8F   8   8   STA $2108         ; BG2SC=$5A. $8B92 then seeds scroll and clears both records.
```

### 00:8BB0

After the scroll defaults at $8B92..8BAD.

```asm
; Source    M   X   Instruction       Interpretation
00:8BB0   8   8   JSL $008832       ; Wait and check the Start edge. Only the unskipped path returns here.
00:8BB4   8   8   JSR $9248         ; Prepare the palette, transfer queue and three VRAM regions.
00:8BB7   8   8   JSL $08E484       ; Temporarily publish NMITIMEN shadow bit zero only.
00:8BBB   8   8   JSL $0782C3       ; Write the patterned VRAM area plus a long zero tail.
00:8BBF   8   8   JSL $078305       ; Request the existing channel-one fill of $7E:B000..D7FF.
00:8BC3   8   8   JSL $08E47B       ; Restore the interrupt shadow with NMI enabled.
00:8BC7   8   8   JSL $08E475       ; Only now publish brightness 15 to RAM.
00:8BCB   8   8   RTS               ; The next dispatch sees offset two.
```

### 08:E475

Brightness-only companion to the blanking and enable helpers.

```asm
; Source    M   X   Instruction       Interpretation
08:E475   8   8   LDA #$0F          ; M8 immediate, no status save.
08:E477   8   8   STA $00B4         ; Low RAM store, no direct write to INIDISP.
08:E47A   8   8   RTL               ; Return long with A.low=15.
```

## Sources

- `docs/parity/native-code/x2/x2-actor-6c.md`
- `docs/parity/native-code/x2/x2-shared-008c80.md`
- `docs/parity/native-code/x2/x2-shared-00885b.md`
- `docs/parity/native-code/x2/x2-shared-078000.md`
- `docs/parity/native-code/x2/x2-shared-0087af.md`
- `docs/parity/native-code/x2/x2-shared-008707.md`
- `docs/parity/native-code/x2/x2-interrupts.md`
- `XSharp/Engine/Entities/Logical/CameraIntro.cs`
- `XSharp.Gameplay.X2/X2NormalNmiWorkPlanner.cs`
- `XSharp.Gameplay.X2/X2SpriteGraphicsControl.cs`
- `tools/parity/test_x2_bank00_playback.py`

## Open questions

- The regression intercepts the request selector and loader calls, simulates the wait and isolates $9248. Pressing Start reaches the stack-replacement branch without either transfer helper. In the other case, the real transfer helpers run between the writes $01 and $B1 to $4200 with an initial shadow of $B1. The final call leaves the brightness shadow at 15. These checks establish CPU ordering only.
- CameraIntro.OnThink checks a gameplay skip option while moving a checkpoint camera. Here the gate tests rising Start after the phase was changed but before the remaining transfers. Test a recording with a one-count Start pulse at this boundary before using a gameplay camera skip as the equivalent.
- X2NormalNmiWorkPlanner handles ordinary NMI work. It does not model these outside-interrupt VRAM stores or the ordering between NMI enable and the new brightness shadow. Visibility depends on the later interrupt and blanking state.
