# X3 — Direct pause meters, ownership and saturation before label setup

$00:D113 (headerless file offset $005113). At $00:CC5B the pause constructor has already forced blanking, disabled HDMA and set D zero. The M8/X8 meter pass programs VMAIN once, writes a full base row first, then scans ten even offsets in descending order. A special weapon needs bit six in its high byte. The five low bits select at most 28 points. Selection compares the equipped offset at $0A0B with the weapon row, independently of the later active cursor and the queue at $0600. DBR=$06 supplies both table bytes and the I/O mirror.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $0A0B | 1 | Equipped even offset. Zero highlights the base weapon. | `00:D121`, `00:D131` |
| Low WRAM | $1FBC + 2*i | 1 | Ten potential high bytes, i from zero through nine. Bit six is ownership. Display amount = min(28, byte & $1F). | `00:D139`, `00:D13C`, `00:D140`, `00:D147` |
| D zero | $00 | 1 | Temporary amount, later consumed through X. | `00:D194`, `00:D1AD` |
| D zero | $02 | 1 | Remaining groups. Early padding copies this counter into X. | `00:D1B1`, `00:D1C7`, `00:D1CF` |
| Low WRAM | $0004 | 1 | Attribute for all nine words in the current row. | `00:D11A`, `00:D191`, `00:D1A7`, `00:D1C1`, `00:D1D6`, `00:D1E4` |
| Low WRAM | $0006 | 1 | Comparison offset for the equipped special weapon. | `00:D136`, `00:D149` |
| ROM bank $06 | $9FAA | 22 | Eleven little-endian destination words. The base entry uses the last one. The ten distinct inventory offsets index directly. | `00:D196`, `00:D19C` |
| I/O mirror | $2116 | 2 | Destination word address written low byte first. | `00:D199`, `00:D19F` |
| I/O mirror | $2118 | 2 | Nine low/high write pairs per displayed row. No transfer request is queued. | `00:D1A4`, `00:D1AA`, `00:D1BE`, `00:D1C4`, `00:D1D3`, `00:D1D9`, `00:D1E1`, `00:D1E7` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:CC55` | `74 DA 04` | encoded | `04:DA74` | `00:CC54` | Interrupt mask. |
| `00:CC5C` | `13 D1` | `00` | `00:D113` | `00:CC5B` | Opening meter pass. |
| `00:CC5F` | `EB D1` | `00` | `00:D1EB` | `00:CC5E` | Later labels and icons. |
| `00:D12D` | `91 D1` | `00` | `00:D191` | `00:D12C` | Full base row. |
| `00:D156` | `91 D1` | `00` | `00:D191` | `00:D155` | One owned special row. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:CB7B

Existing setup establishes zero direct page.

```asm
; Source    M   X   Instruction       Interpretation
00:CB7B   8   8   PHB
00:CB7C   8   8   PHD
00:CB7D   8   8   PHP
00:CB7E   8   8   REP #$20
00:CB80  16   8   LDA #$0000
00:CB83  16   8   TCD               ; The meter helper mixes absolute scratch and direct-page fields. The active menu record is saved by this point.
00:CB84  16   8   SEP #$20
```

### 00:CC4F

Opening writes after the preceding yield.

```asm
; Source    M   X   Instruction       Interpretation
00:CC4F   8   8   LDA #$80
00:CC51   8   8   STA $2100         ; Force blank.
00:CC54   8   8   JSL $04DA74       ; Mask NMI via the existing control helper.
00:CC58   8   8   STZ $420C         ; Disable HDMA before direct VRAM writes.
00:CC5B   8   8   JSR $D113         ; Meter pass.
00:CC5E   8   8   JSR $D1EB         ; The label and icon pass reloads the equipped offset and scans again.
```

### 00:D113

Initialize direct writes and test the base weapon.

```asm
; Source    M   X   Instruction       Interpretation
00:D113   8   8   LDA #$80
00:D115   8   8   STA $2115         ; VMAIN high-byte increment mode.
00:D118   8   8   LDA #$28
00:D11A   8   8   STA $0004         ; Preliminary value overwritten by the first $D191 store.
00:D11D   8   8   LDY #$1C          ; Base weapon always receives 28 units.
00:D11F   8   8   LDX #$14          ; Byte displacement $14 maps to display row ten.
00:D121   8   8   LDA $0A0B
00:D124   8   8   BNE $00:D12A      ; Equipped offset zero selects the base attribute $30.
00:D126   8   8   LDA #$30
00:D128   8   8   BRA $00:D12C
```

### 00:D12A

Base inactive.

```asm
; Source    M   X   Instruction       Interpretation
00:D12A   8   8   LDA #$3C          ; Attribute $3C.
```

### 00:D12C

Write base, then consider descending weapon slots.

```asm
; Source    M   X   Instruction       Interpretation
00:D12C   8   8   JSR $D191         ; Direct helper with X=row displacement, Y=amount and A=attribute.
00:D12F   8   8   LDX #$12
00:D131   8   8   LDA $0A0B
00:D134   8   8   DEC A
00:D135   8   8   DEC A
00:D136   8   8   STA $0006         ; Equipped offset minus two modulo 256. Zero becomes $FE and cannot select a later row.
00:D139   8   8   LDA $1FBC,X       ; Visit high bytes from $1FCE through $1FBC in steps of minus two.
00:D13C   8   8   BIT #$40          ; Immediate BIT changes Z only. A negative byte alone does not authorize a row.
00:D13E   8   8   BEQ $00:D159
00:D140   8   8   AND #$1F          ; Discard bits five through seven for the amount.
00:D142   8   8   TAY
00:D143   8   8   CMP #$1D
00:D145   8   8   BCC $00:D149      ; Values 0..28 already fit.
00:D147   8   8   LDY #$1C          ; Set Y to 28 on 29..31. The source byte is unchanged.
00:D149   8   8   CPX $0006         ; Match this even inventory displacement independently of ownership in the other slots.
00:D14C   8   8   BNE $00:D152
00:D14E   8   8   LDA #$30
00:D150   8   8   BRA $00:D154
```

### 00:D152

Draw an owned row or skip to the next test.

```asm
; Source    M   X   Instruction       Interpretation
00:D152   8   8   LDA #$3C
00:D154   8   8   PHX               ; Save the outer index before the renderer uses X as a point counter.
00:D155   8   8   JSR $D191
00:D158   8   8   PLX               ; Restore the outer index.
00:D159   8   8   SEP #$20
00:D15B   8   8   DEX
00:D15C   8   8   DEX
00:D15D   8   8   BPL $00:D139      ; Stop at X=$FE with N set and Z clear. V is preserved. C is set exactly when the last displayed amount is below 24. Smaller values reach the padding CPX with X=$FF. At 24 or more the final counter exit bypasses CPX after a preceding less-than comparison.
00:D15F   8   8   RTS               ; Byte widths. D, DBR and the queue cursor survive. A/Y are scratch.
```

### 00:D191

Two end caps enclose seven groups of four.

```asm
; Source    M   X   Instruction       Interpretation
00:D191   8   8   STA $0004         ; Keep the row attribute in absolute scratch.
00:D194   8   8   STY $00           ; Save Y at D+$00.
00:D196   8   8   LDA $9FAA,X       ; Load the low byte of the VRAM word address.
00:D199   8   8   STA $2116
00:D19C   8   8   LDA $9FAB,X       ; Read its high byte separately from the next table byte.
00:D19F   8   8   STA $2117
00:D1A2   8   8   LDA #$10
00:D1A4   8   8   STA $2118         ; First cap is a low-byte write.
00:D1A7   8   8   LDA $0004
00:D1AA   8   8   STA $2119         ; The matching attribute write advances the destination.
00:D1AD   8   8   LDX $00           ; X becomes the amount.
00:D1AF   8   8   LDA #$07
00:D1B1   8   8   STA $02           ; Seven interior words.
00:D1B3   8   8   LDY #$04          ; Each consumes at most four points.
00:D1B5   8   8   LDA #$11
00:D1B7   8   8   DEX
00:D1B8   8   8   BMI $00:D1BE      ; Underflow exits before incrementing the code. A zero amount therefore gives the empty code.
00:D1BA   8   8   INC A
00:D1BB   8   8   DEY
00:D1BC   8   8   BNE $00:D1B7
00:D1BE   8   8   STA $2118         ; Interior low byte = $11 plus the consumed points in this group.
00:D1C1   8   8   LDA $0004
00:D1C4   8   8   STA $2119
00:D1C7   8   8   DEC $02
00:D1C9   8   8   BEQ $00:D1DF      ; After seven words skip any remainder handling.
00:D1CB   8   8   CPX #$FF
00:D1CD   8   8   BNE $00:D1B3      ; Continue normal groups until X has wrapped to $FF.
00:D1CF   8   8   LDX $02           ; Use the remaining group count to pad to seven with empty words.
00:D1D1   8   8   LDA #$11
00:D1D3   8   8   STA $2118
00:D1D6   8   8   LDA $0004
00:D1D9   8   8   STA $2119
00:D1DC   8   8   DEX
00:D1DD   8   8   BNE $00:D1D1
```

### 00:D1DF

Finish exactly nine words.

```asm
; Source    M   X   Instruction       Interpretation
00:D1DF   8   8   LDA #$16
00:D1E1   8   8   STA $2118         ; Right cap.
00:D1E4   8   8   LDA $0004
00:D1E7   8   8   STA $2119         ; A returns the same attribute. X and Y are not preserved.
00:D1EA   8   8   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-shared-00d415.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-shared-00c80c.md`
- `docs/parity/native-code/x3/x3-pause-open.md`
- `XSharpShared/Engine/Menus/X3PauseMenuRaster.cs`

## Open questions

- Regression. Sweep 32 low values with high bits $00, $80, $40 and $E0. Confirm the nine-word sequence and unmodified inventory. Compare the direct meter with $CA81/$CAA9 records for all ordinary rows and all ten supported equipped selections.
- X3PauseMenuRaster.Bar uses the same seven clamped groups and caps. Its view requires nine special energies in the interval -1 through 28. Native selection permits a tenth high byte and saturates 29..31 locally. The ordinary reset clears that extra slot. No observed player-visible discrepancy follows from these synthetic values.
- The tests compare CPU writes and queue payloads in memory. Verify the live forced-blank interval and the destination contents after concurrent transfers before claiming display parity.
