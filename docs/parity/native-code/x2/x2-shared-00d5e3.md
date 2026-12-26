# X2 — Packed weapon meter, icon sharing and zero-selection behavior

Entry `$00:D5E3` at file offset `$0055E3` in the unheadered image. The $00:D5D1 dispatch follows the player HUD in $00:D25A with D=0, DBR=$06, byte A, word indexes and binary arithmetic. This extends the existing dispatch and hide listing through the observed $00:D5E8, $00:D5EE, $00:D62D and $00:D6AE ranges. A zero selection during initialization advances to mode six. Every other initialization forces a writeback on the selected packed byte. Refresh mode two does not test for zero selection. A marked byte becomes $40 OR the smaller of its low six bits and 28. The fractional byte survives. The weapon icon occupies the final record hidden by the player HUD.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1F23 | 1 | Even mode zero through six. | `00:D5D4`, `00:D5EA`, `00:D6E1` |
| Low WRAM | $0A0B | 1 | Weapon selection used directly as a byte displacement. | `00:D5E3`, `00:D621` |
| Low WRAM | $1FB9 + Y | 1 | Energy, ownership and update request in bits zero through five, six and seven. | `00:D5EF`, `00:D5F4`, `00:D625`, `00:D635`, `00:D67B`, `00:D682` |
| Direct page zero | $00 | 1 | Residual fill or empty amount. | `00:D63A`, `00:D64A`, `00:D663`, `00:D68E`, `00:D695`, `00:D6AE` |
| Direct page zero | $01 | 1 | Vertical position in pixels. | `00:D63E`, `00:D656`, `00:D670`, `00:D6A1`, `00:D6BB` |
| Direct page zero | $02 | 1 | Clamped integer amount without the ownership bit. | `00:D687`, `00:D68C` |
| C4 at $601C + X | +$00 | 4 | Nine initial records with X, Y, tile and attribute. | `00:D5FC`, `00:D601`, `00:D606`, `00:D60B` |
| C4 at $601C + X | +$01 | 2 | Y and tile for components, starting with X=4. | `00:D650`, `00:D65A`, `00:D66A`, `00:D674`, `00:D69B`, `00:D6A5`, `00:D6B5`, `00:D6BF`, `00:D6C8`, `00:D6CD` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:D5DB` | `E3 D5` | `00` | `00:D5E3` | `00:D5D8` | Guard selection and initialize. |
| `00:D5DD` | `21 D6` | `00` | `00:D621` | `00:D5D8` | Refresh if marked. |
| `00:D5DF` | `D1 D6` | `00` | `00:D6D1` | `00:D5D8` | Hide the eight records after the icon. |
| `00:D5E1` | `D0 D6` | `00` | `00:D6D0` | `00:D5D8` | Return without writes. |
| `00:D62B` | `D0 D6` | `00` | `00:D6D0` | `00:D62A` | Return directly for a clean byte. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:D5D1

Existing dispatcher, showing why selection can be transferred to word Y.

```asm
; Source    M   X   Instruction       Interpretation
00:D5D1   8  16   LDA #$00
00:D5D3   8  16   XBA               ; Clear hidden B with XBA before the byte load.
00:D5D4   8  16   LDA $1F23
00:D5D7   8  16   TAX               ; Transfer the zero-extended even offset to X.
00:D5D8   8  16   JMP ($D5DB,X)     ; Use a program-bank word table.
```

### 00:D5E3

No selection during initialization.

```asm
; Source    M   X   Instruction       Interpretation
00:D5E3   8  16   LDA $0A0B         ; Read a raw weapon offset.
00:D5E6   8  16   BNE $00:D5EE      ; Skip the early return when nonzero.
00:D5E8   8  16   LDA #$06
00:D5EA   8  16   STA $1F23         ; Move to mode six without modifying any energy.
00:D5ED   8  16   RTS               ; The next mode-six call goes directly to $D6D0.
```

### 00:D5EE

Force update and seed nine records.

```asm
; Source    M   X   Instruction       Interpretation
00:D5EE   8  16   TAY               ; Y receives a zero-extended offset.
00:D5EF   8  16   LDA $1FB9,Y
00:D5F2   8  16   ORA #$80
00:D5F4   8  16   STA $1FB9,Y       ; Set the packed byte request marker without touching the preceding fraction.
00:D5F7   8  16   LDX #$0000
00:D5FA   8  16   LDA #$18
00:D5FC   8  16   STA $601C,X       ; Record zero begins at offset $1C within the shared area.
00:D5FF   8  16   LDA #$E0
00:D601   8  16   STA $601D,X       ; Hide the initial Y.
00:D604   8  16   LDA #$80
00:D606   8  16   STA $601E,X
00:D609   8  16   LDA #$36
00:D60B   8  16   STA $601F,X       ; Use attribute $36 and tile $80.
00:D60E   8  16   INX
00:D60F   8  16   INX
00:D610   8  16   INX
00:D611   8  16   INX
00:D612   8  16   CPX #$0024        ; Nine records fill $601C through $603F.
00:D615   8  16   BNE $00:D5FA
00:D617   8  16   LDA #$50
00:D619   8  16   STA $601D         ; Set the icon Y to 80.
00:D61C   8  16   LDA #$28
00:D61E   8  16   STA $601E         ; Write the X2 icon tile and fall through with the selector unchanged.
```

### 00:D621

Refresh gate.

```asm
; Source    M   X   Instruction       Interpretation
00:D621   8  16   LDA $0A0B         ; Mode two reads the selection with no zero guard.
00:D624   8  16   TAY
00:D625   8  16   LDA $1FB9,Y       ; Read the high byte at $1FB9 plus Y.
00:D628   8  16   BMI $00:D62D      ; Bit seven requests redraw.
00:D62A   8  16   JMP $D6D0         ; Return directly for a clean byte.
```

### 00:D62D

Clamp and draw complete active components.

```asm
; Source    M   X   Instruction       Interpretation
00:D62D   8  16   AND #$3F          ; Drop both status bits for the amount.
00:D62F   8  16   CMP #$1C
00:D631   8  16   BCC $00:D63A      ; Strictly below 28 skips the first writeback.
00:D633   8  16   LDA #$5C
00:D635   8  16   STA $1FB9,Y       ; Set ownership and full energy on equality or excess.
00:D638   8  16   LDA #$1C
00:D63A   8  16   STA $00
00:D63C   8  16   LDA #$40
00:D63E   8  16   STA $01           ; Start vertically at 64.
00:D640   8  16   LDX #$0004        ; X=4 skips the icon.
00:D643   8  16   LDA $00
00:D645   8  16   BEQ $00:D67B      ; Zero active units begin the empty region immediately.
00:D647   8  16   SEC
00:D648   8  16   SBC #$08
00:D64A   8  16   STA $00
00:D64C   8  16   BMI $00:D663      ; Negative residual selects a partial fill.
00:D64E   8  16   LDA $01
00:D650   8  16   STA $601D,X       ; Store Y then step upward by sixteen.
00:D653   8  16   SEC
00:D654   8  16   SBC #$10
00:D656   8  16   STA $01
00:D658   8  16   LDA #$80
00:D65A   8  16   STA $601E,X       ; Write the active tile.
00:D65D   8  16   INX
00:D65E   8  16   INX
00:D65F   8  16   INX
00:D660   8  16   INX
00:D661   8  16   BRA $00:D643      ; Increment X by four before looping.
```

### 00:D663

Partial fill, energy writeback and complete empty components.

```asm
; Source    M   X   Instruction       Interpretation
00:D663   8  16   ASL $00           ; Double the negative residual.
00:D665   8  16   LDA $01
00:D667   8  16   SEC
00:D668   8  16   SBC $00
00:D66A   8  16   STA $601D,X       ; The partial fill sits at 80 minus twice the amount.
00:D66D   8  16   SEC
00:D66E   8  16   SBC #$10
00:D670   8  16   STA $01
00:D672   8  16   LDA #$80
00:D674   8  16   STA $601E,X       ; Use the same tile as a complete fill.
00:D677   8  16   INX
00:D678   8  16   INX
00:D679   8  16   INX
00:D67A   8  16   INX
00:D67B   8  16   LDA $1FB9,Y       ; Read the possibly normalized high byte again.
00:D67E   8  16   AND #$7F
00:D680   8  16   ORA #$40
00:D682   8  16   STA $1FB9,Y       ; Always clear bit seven and set bit six on a redraw.
00:D685   8  16   AND #$3F
00:D687   8  16   STA $02           ; Save the integer amount without either status bit.
00:D689   8  16   LDA #$1C
00:D68B   8  16   SEC
00:D68C   8  16   SBC $02           ; Subtract the saved amount from 28.
00:D68E   8  16   STA $00
00:D690   8  16   LDA $00
00:D692   8  16   SEC
00:D693   8  16   SBC #$08
00:D695   8  16   STA $00
00:D697   8  16   BMI $00:D6AE      ; A negative residual always reaches the final empty component.
00:D699   8  16   LDA $01
00:D69B   8  16   STA $601D,X       ; Write a complete empty component Y.
00:D69E   8  16   SEC
00:D69F   8  16   SBC #$10
00:D6A1   8  16   STA $01
00:D6A3   8  16   LDA #$82
00:D6A5   8  16   STA $601E,X       ; Write tile $82.
00:D6A8   8  16   INX
00:D6A9   8  16   INX
00:D6AA   8  16   INX
00:D6AB   8  16   INX
00:D6AC   8  16   BRA $00:D690      ; Continue in groups of eight points.
```

### 00:D6AE

Final empty component and common return.

```asm
; Source    M   X   Instruction       Interpretation
00:D6AE   8  16   ASL $00           ; Double the final negative residual, including minus eight at exact boundaries.
00:D6B0   8  16   LDA $01
00:D6B2   8  16   SEC
00:D6B3   8  16   SBC $00
00:D6B5   8  16   STA $601D,X       ; The remaining empty component is always at Y=24 for the admitted range.
00:D6B8   8  16   SEC
00:D6B9   8  16   SBC #$10
00:D6BB   8  16   STA $01
00:D6BD   8  16   LDA #$82
00:D6BF   8  16   STA $601E,X       ; Write one more empty tile even for a full gauge.
00:D6C2   8  16   INX
00:D6C3   8  16   INX
00:D6C4   8  16   INX
00:D6C5   8  16   INX
00:D6C6   8  16   LDA $01
00:D6C8   8  16   STA $601D,X       ; Top Y is eight.
00:D6CB   8  16   LDA #$84
00:D6CD   8  16   STA $601E,X       ; On update A=$84, N set and Z clear.
00:D6D0   8  16   RTS               ; Mode six and clean returns also use this RTS without a final tile write.
```

### 00:D6D1

Reused mode-four hide.

```asm
; Source    M   X   Instruction       Interpretation
00:D6D1   8  16   LDX #$001C
00:D6D4   8  16   LDA #$E0
00:D6D6   8  16   STA $6021,X       ; Hide Y from $603D down to $6021. The previous HUD hides $601D.
00:D6D9   8  16   DEX
00:D6DA   8  16   DEX
00:D6DB   8  16   DEX
00:D6DC   8  16   DEX
00:D6DD   8  16   BPL $00:D6D4
00:D6DF   8  16   LDA #$04
00:D6E1   8  16   STA $1F23         ; Leave the mode set to four.
00:D6E4   8  16   RTS               ; The tracked-actor null path shares this return.
```

## Sources

- `docs/parity/native-code/x2/x2-service-00d25a.md`
- `docs/parity/native-code/x2/x2-weapon-slots.md`
- `docs/parity/native-code/x2/x2-sub-tanks.md`
- `docs/parity/native-code/x2/x2-pause-open.md`
- `tools/parity/native_notes/x2-shared-00e4d5.json`
- `tools/parity/native_notes/x1-shared-80d90b.json`
- `tools/parity/native_notes/x3-shared-039005.json`
- `XSharp/Engine/Entities/HUD/WeaponEnergyHUD.cs`
- `tools/parity/test_x1_bank80_services.py`
- `tools/parity/test_x2_banks01_03.py`

## Open questions

- WeaponEnergyHUD.FilledSegments scales clamped inventory energy to 28 and OnPostThink projects the selected weapon. This display code has no packed-byte writeback. Check the separate inventory layer for the forced ownership bit and normalization before treating the visible number as a complete match.
- Probe all 256 raw high bytes with rotating even selectors, varying the fractional byte too. Verify clean returns, clamp stores on equality, and the last empty segment at Y=24 before the top at Y=8. A synthetic zero selection in mode two reaches the fourth reserve byte at $1FB9. Its occurrence during real weapon changes remains unverified.
- X1 advances from hide to six and hides its icon. X2 and X3 leave four and start their hide one record after their icon. Their initial tiles are $28 and $AC, compared to $20 in X1. CPU writes alone do not demonstrate device-side visibility.
