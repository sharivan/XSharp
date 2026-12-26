# X2 — Searchlight shutdown, mask restoration and inactive refresh

Entry `$03:963F` at file offset `$01963F` in the unheadered image. The Sea Canthller searchlight calls this short service with D on the linked actor, byte A and indexes and DBR=$06. It disables two HDMA headers, clears three window selection shadows and the top nibble of a fourth control byte, resets the left and right window-one edges, restores the main and sub screen masks and clears the global sign bit. Two local stop paths restore three saved color bytes directly. The outer retirement path first runs the parity-dependent copy at $03:9671 even though both channels have already been disabled.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $08ED | 1 | Channel three activity. | `03:963F` |
| Low WRAM | $08F4 | 1 | Channel two activity. | `03:9642` |
| Low WRAM | $00C5 | 2 | Two selection shadows reset to zero. | `03:9645`, `03:9648` |
| Low WRAM | $00C8 | 2 | Zero first byte. Preserve low nibble of second byte. | `03:964B`, `03:9650` |
| Low WRAM | $1FA8 | 2 | Main and sub screen window-mask shadows after the direct writes. | `03:9660`, `03:9668` |
| Low WRAM | $1F3F | 1 | Bit seven cleared on shutdown. | `03:966D` |
| Low WRAM | $1F5F | 3 | Saved colors restored to $00CB through $00CD. | `03:9143`, `03:9149`, `03:914F`, `03:921C`, `03:92D2` |
| Searchlight at D | +$03 | 1 | Six on either local stop. | `03:9230`, `03:92E6` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:913E` | `3F 96` | `03` | `03:963F` | `03:913D` | Disable both headers before touching the staged rows. |
| `03:9141` | `71 96` | `03` | `03:9671` | `03:9140` | Refresh the staging tables while the activity flags remain clear. |
| `03:921A` | `3F 96` | `03` | `03:963F` | `03:9219` | Disable both headers and restore the hardware masks. |
| `03:92D0` | `3F 96` | `03` | `03:963F` | `03:92CF` | Disable both headers and restore the hardware masks. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:913D

Outer stop with a final parity copy.

```asm
; Source    M   X   Instruction       Interpretation
03:913D   8   8   JSR $963F         ; Disable both headers before touching the staged rows.
03:9140   8   8   JSR $9671         ; Refresh the staging tables while the activity flags remain clear.
03:9143   8   8   LDA $1F5F
03:9146   8   8   STA $00CB         ; Restore the first saved color.
03:9149   8   8   LDA $1F60
03:914C   8   8   STA $00CC         ; Restore the second saved color.
03:914F   8   8   LDA $1F61
03:9152   8   8   STA $00CD         ; Restore the third saved color.
```

### 03:9219

Local exit from the sweep phase.

```asm
; Source    M   X   Instruction       Interpretation
03:9219   8   8   JSR $963F         ; Disable both headers and restore the hardware masks.
03:921C   8   8   LDA $1F5F         ; Read three saved colors without an intervening copy.
03:921F   8   8   STA $00CB
03:9222   8   8   LDA $1F60
03:9225   8   8   STA $00CC
03:9228   8   8   LDA $1F61
03:922B   8   8   STA $00CD
03:922E   8   8   LDA #$06
03:9230   8   8   STA $03           ; Set the local phase to six.
03:9232   8   8   RTS               ; Return from this phase.
```

### 03:92CF

Local exit from the capture phase.

```asm
; Source    M   X   Instruction       Interpretation
03:92CF   8   8   JSR $963F         ; Disable both headers and restore the hardware masks.
03:92D2   8   8   LDA $1F5F         ; Read three saved colors without an intervening copy.
03:92D5   8   8   STA $00CB
03:92D8   8   8   LDA $1F60
03:92DB   8   8   STA $00CC
03:92DE   8   8   LDA $1F61
03:92E1   8   8   STA $00CD
03:92E4   8   8   LDA #$06
03:92E6   8   8   STA $03           ; Set the local phase to six.
03:92E8   8   8   RTS               ; Return from this phase.
```

### 03:963F

Channel release and direct PPU writes.

```asm
; Source    M   X   Instruction       Interpretation
03:963F   8   8   STZ $08ED         ; Disable the channel-three descriptor.
03:9642   8   8   STZ $08F4         ; Disable channel two independently.
03:9645   8   8   STZ $00C5         ; Clear three low WRAM shadows, skipping $00C7.
03:9648   8   8   STZ $00C6
03:964B   8   8   STZ $00C8
03:964E   8   8   LDA #$F0
03:9650   8   8   TRB $00C9         ; Clear only bits four through seven.
03:9653   8   8   STZ $2127         ; Right edge first, zero.
03:9656   8   8   LDA #$FF
03:9658   8   8   STA $2126         ; Left edge next, 255.
03:965B   8   8   LDA #$17
03:965D   8   8   STA $212E         ; Write TMW=$17.
03:9660   8   8   STA $1FA8         ; Update the matching shadow.
03:9663   8   8   LDA #$13
03:9665   8   8   STA $212F         ; Write TSW=$13.
03:9668   8   8   STA $1FA9         ; Update the sub-screen shadow.
03:966B   8   8   LDA #$80
03:966D   8   8   TRB $1F3F         ; Clear the global sign bit and set Z from its previous intersection with $80.
03:9670   8   8   RTS               ; Return A=$80 with N set. C, V, D and indexes are preserved.
```

## Sources

- `docs/parity/native-code/x2/x2-actor-sea-canthller.md`
- `docs/parity/native-code/x2/x2-sea-canthller.md`
- `docs/parity/native-code/x2/x2-shared-0087fc.md`
- `docs/parity/native-code/x2/x2-shared-008a8d.md`
- `docs/parity/native-code/x2/x2-shared-00a6ed.md`
- `docs/parity/native-code/x2/x2-shared-2ada71.md`
- `XSharp.Enemies.X2/Enemies/Functional/SeaCanthllerSearchlight.cs`
- `tools/parity/test_x2_banks01_03.py`

## Open questions

- SeaCanthllerSearchlight.Stop hides the sprite and calls Kill. Advance can also suppress visibility during phase six. Check reset of the shared mask and color state separately from the visibility flag. The native outer stop still stages a fresh inactive table.
- Seed nonzero channel and color controls, including low bits unrelated to this effect. Test all three stop sites through their color restoration, then invoke the relocated channel uploader. With other headers clear, the probe sees two writes of zero to $420C. No hardware raster timing has been measured.
- The helper leaves $00CA unchanged and preserves the low nibble at $00C9. A new effect using these registers can therefore inherit state. Capture the next owner and actual frame order before interpreting any residual color.
