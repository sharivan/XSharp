# X2 — Player health records, capacity clamp and shared reservation

Entry `$00:D4BB` at file offset `$0054BB` in the unheadered image. The $00:D4A7 dispatch is already covered by the life-cycle and C4 surveys. This extends its initialization and segment writes through the pending ranges at $00:D525, $00:D56C and $00:D590. The $00:D25F caller uses D=0, DBR=$06, byte A, word indexes and binary arithmetic. Initialization reserves sixteen entries, seeds both HUD regions, marks health and falls through to mode two. A redraw consumes bit seven and limits the player byte to the current capacity. The active and empty regions use overlapping eight-point segments at two pixels per point. The final empty write occurs even at a multiple of eight.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1F22 | 1 | Even player HUD mode zero through eight. | `00:D4AA`, `00:D5C3` |
| Low WRAM | $09FF | 1 | Health and request bit seven. | `00:D4C7`, `00:D50E`, `00:D520`, `00:D566`, `00:D56D` |
| Low WRAM | $1FD1 | 1 | Current maximum health. | `00:D518`, `00:D51D`, `00:D569` |
| Direct page zero | $E4 | 3 | Low-table count word and high-table count byte. | `00:D4BD`, `00:D4BF`, `00:D4C3`, `00:D506`, `00:D50C`, `00:D5C8`, `00:D5CE` |
| Direct page zero | $00 | 1 | Remaining count, then doubled negative remainder. | `00:D523`, `00:D533`, `00:D54C`, `00:D570`, `00:D577`, `00:D590` |
| Direct page zero | $01 | 1 | Current vertical position. | `00:D527`, `00:D53F`, `00:D559`, `00:D583`, `00:D59D` |
| C4 area | $6200 | 4 | Four high-table bytes set to $AA during initialization. | `00:D4CC`, `00:D4CF`, `00:D4D2`, `00:D4D7` |
| C4 at $6000 + X | +$00 | 4 | Initial X, Y, tile and attribute. Sixteen records at four-byte spacing. | `00:D4DF`, `00:D4E4`, `00:D4E9`, `00:D4EE` |
| C4 at $6000 + X | +$01 | 2 | Y and tile for active, empty and top components. Hide writes Y only. | `00:D539`, `00:D543`, `00:D553`, `00:D55D`, `00:D57D`, `00:D587`, `00:D597`, `00:D5A1`, `00:D5AA`, `00:D5AF`, `00:D5B8` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:D4B1` | `BB D4` | `00` | `00:D4BB` | `00:D4AE` | Initialize both regions and redraw. |
| `00:D4B3` | `04 D5` | `00` | `00:D504` | `00:D4AE` | Refresh marked health only. |
| `00:D4B5` | `B3 D5` | `00` | `00:D5B3` | `00:D4AE` | Hide eight records. |
| `00:D4B7` | `C6 D5` | `00` | `00:D5C6` | `00:D4AE` | Reserve without drawing. |
| `00:D4B9` | `D0 D5` | `00` | `00:D5D0` | `00:D4AE` | Leave the reservation unchanged. |
| `00:D514` | `C6 D5` | `00` | `00:D5C6` | `00:D513` | A clean byte joins the reservation-only exit. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:D4A7

Existing player HUD dispatch for the five mode entries.

```asm
; Source    M   X   Instruction       Interpretation
00:D4A7   8  16   LDA #$00
00:D4A9   8  16   XBA               ; Clear the hidden accumulator byte before TAX.
00:D4AA   8  16   LDA $1F22         ; Use an even byte offset without scaling.
00:D4AD   8  16   TAX
00:D4AE   8  16   JMP ($D4B1,X)     ; Read the destination word in program bank zero.
```

### 00:D4BB

Reserve and initialize both regions.

```asm
; Source    M   X   Instruction       Interpretation
00:D4BB   8  16   LDA #$10
00:D4BD   8  16   STA $E4           ; Write the low byte of the sixteen-entry reservation.
00:D4BF   8  16   STZ $E5
00:D4C1   8  16   LDA #$04
00:D4C3   8  16   STA $E6           ; Reserve four high-table bytes.
00:D4C5   8  16   LDA #$80
00:D4C7   8  16   TSB $09FF         ; Force the first redraw even for zero health.
00:D4CA   8  16   LDA #$AA
00:D4CC   8  16   STA $6200         ; Mark all four high-table bytes with $AA.
00:D4CF   8  16   STA $6201
00:D4D2   8  16   STA $6202
00:D4D5   8  16   LDA #$AA
00:D4D7   8  16   STA $6203
00:D4DA   8  16   LDX #$0000
00:D4DD   8  16   LDA #$08
00:D4DF   8  16   STA $6000,X       ; Set X=8 for every low-table record.
00:D4E2   8  16   LDA #$E0
00:D4E4   8  16   STA $6001,X       ; Hide each initial Y at $E0.
00:D4E7   8  16   LDA #$80
00:D4E9   8  16   STA $6002,X
00:D4EC   8  16   LDA #$34
00:D4EE   8  16   STA $6003,X       ; Tile $80 and attribute $34 complete the four bytes.
00:D4F1   8  16   INX
00:D4F2   8  16   INX
00:D4F3   8  16   INX
00:D4F4   8  16   INX
00:D4F5   8  16   CPX #$0040        ; Finish after offset $3C. The next HUD may overwrite the last nine records.
00:D4F8   8  16   BNE $00:D4DD
00:D4FA   8  16   LDA #$50
00:D4FC   8  16   STA $6001         ; Put the first icon at Y=80.
00:D4FF   8  16   LDA #$86
00:D501   8  16   STA $6002         ; Use tile $86. Fall into the refresh path without changing the selector.
```

### 00:D504

Previously reviewed refresh gate.

```asm
; Source    M   X   Instruction       Interpretation
00:D504   8  16   LDA #$10
00:D506   8  16   STA $E4           ; Reassert the reservation even on a clean visit.
00:D508   8  16   STZ $E5
00:D50A   8  16   LDA #$04
00:D50C   8  16   STA $E6
00:D50E   8  16   LDA $09FF
00:D511   8  16   BMI $00:D516      ; N set requests the clamp and redraw.
00:D513   8  16   JMP $D5C6         ; A clean byte joins the reservation-only exit.
```

### 00:D516

Clamp, then post full active segments.

```asm
; Source    M   X   Instruction       Interpretation
00:D516   8  16   AND #$7F          ; Strip the request bit from A.
00:D518   8  16   CMP $1FD1
00:D51B   8  16   BCC $00:D523      ; Unsigned below skips the capacity store. Equality writes it.
00:D51D   8  16   LDA $1FD1
00:D520   8  16   STA $09FF
00:D523   8  16   STA $00           ; Save the clamped count.
00:D525   8  16   LDA #$40
00:D527   8  16   STA $01           ; Initial Y=64.
00:D529   8  16   LDX #$0004        ; Start four bytes past the icon.
00:D52C   8  16   LDA $00
00:D52E   8  16   BEQ $00:D564      ; Zero suppresses any partial active record.
00:D530   8  16   SEC
00:D531   8  16   SBC #$08
00:D533   8  16   STA $00
00:D535   8  16   BMI $00:D54C      ; Negative residual selects a partial component.
00:D537   8  16   LDA $01
00:D539   8  16   STA $6001,X       ; Full component Y decreases by sixteen pixels per iteration.
00:D53C   8  16   SEC
00:D53D   8  16   SBC #$10
00:D53F   8  16   STA $01
00:D541   8  16   LDA #$80
00:D543   8  16   STA $6002,X       ; Use the active tile.
00:D546   8  16   INX
00:D547   8  16   INX
00:D548   8  16   INX
00:D549   8  16   INX
00:D54A   8  16   BRA $00:D52C      ; Loop after advancing X by four.
```

### 00:D54C

Partial active component, acknowledgement and full empty components.

```asm
; Source    M   X   Instruction       Interpretation
00:D54C   8  16   ASL $00           ; Double the negative residual in byte arithmetic.
00:D54E   8  16   LDA $01
00:D550   8  16   SEC
00:D551   8  16   SBC $00
00:D553   8  16   STA $6001,X       ; Place the partial component at 80 minus twice health.
00:D556   8  16   SEC
00:D557   8  16   SBC #$10
00:D559   8  16   STA $01           ; The next Y is 64 minus twice health.
00:D55B   8  16   LDA #$80
00:D55D   8  16   STA $6002,X       ; Partial and full active segments use the same tile.
00:D560   8  16   INX
00:D561   8  16   INX
00:D562   8  16   INX
00:D563   8  16   INX
00:D564   8  16   LDA #$80
00:D566   8  16   TRB $09FF         ; Clear the request marker in memory.
00:D569   8  16   LDA $1FD1
00:D56C   8  16   SEC
00:D56D   8  16   SBC $09FF         ; Subtract acknowledged health from capacity.
00:D570   8  16   STA $00
00:D572   8  16   LDA $00
00:D574   8  16   SEC
00:D575   8  16   SBC #$08          ; Subtract eight even at zero.
00:D577   8  16   STA $00
00:D579   8  16   BMI $00:D590      ; Every ordinary empty run ends with a negative residual.
00:D57B   8  16   LDA $01
00:D57D   8  16   STA $6001,X       ; Emit the current Y and step up sixteen.
00:D580   8  16   SEC
00:D581   8  16   SBC #$10
00:D583   8  16   STA $01
00:D585   8  16   LDA #$82
00:D587   8  16   STA $6002,X       ; Use tile $82 for empty segments.
00:D58A   8  16   INX
00:D58B   8  16   INX
00:D58C   8  16   INX
00:D58D   8  16   INX
00:D58E   8  16   BRA $00:D572      ; Advance to the next record.
```

### 00:D590

Final empty record and top.

```asm
; Source    M   X   Instruction       Interpretation
00:D590   8  16   ASL $00           ; Double the last signed remainder.
00:D592   8  16   LDA $01
00:D594   8  16   SEC
00:D595   8  16   SBC $00
00:D597   8  16   STA $6001,X       ; For ordinary capacities this Y is 80 minus twice capacity.
00:D59A   8  16   SEC
00:D59B   8  16   SBC #$10
00:D59D   8  16   STA $01
00:D59F   8  16   LDA #$82
00:D5A1   8  16   STA $6002,X       ; Always write one final empty record.
00:D5A4   8  16   INX
00:D5A5   8  16   INX
00:D5A6   8  16   INX
00:D5A7   8  16   INX
00:D5A8   8  16   LDA $01
00:D5AA   8  16   STA $6001,X       ; Top Y equals 64 minus twice capacity.
00:D5AD   8  16   LDA #$84
00:D5AF   8  16   STA $6002,X       ; Write tile $84. N set and Z clear.
00:D5B2   8  16   RTS               ; Return with word X on the top component and byte A=$84.
```

### 00:D5B3

Existing hide and reservation exits.

```asm
; Source    M   X   Instruction       Interpretation
00:D5B3   8  16   LDX #$001C        ; Start on the weapon icon record.
00:D5B6   8  16   LDA #$E0
00:D5B8   8  16   STA $6001,X       ; Hide Y at offsets $1D through one in reverse steps of four.
00:D5BB   8  16   DEX
00:D5BC   8  16   DEX
00:D5BD   8  16   DEX
00:D5BE   8  16   DEX
00:D5BF   8  16   BPL $00:D5B6
00:D5C1   8  16   LDA #$04
00:D5C3   8  16   STA $1F22         ; Leave mode four selected.
00:D5C6   8  16   LDA #$10          ; Mode six and a clean refresh also enter here.
00:D5C8   8  16   STA $E4
00:D5CA   8  16   STZ $E5
00:D5CC   8  16   LDA #$04
00:D5CE   8  16   STA $E6           ; Maintain the standard reservation.
00:D5D0   8  16   RTS               ; Mode eight jumps here directly without reserving.
```

## Sources

- `docs/parity/native-code/x2/x2-life-cycle.md`
- `docs/parity/native-code/x2/x2-service-00d25a.md`
- `tools/parity/native_notes/x2-shared-00d7e6.json`
- `docs/parity/native-code/x2/x2-pause-return.md`
- `tools/parity/native_notes/x1-shared-80d902.json`
- `XSharp/Engine/Entities/HUD/HealthHUD.cs`
- `XSharp/Engine/Entities/HUD/PlayerHealthHUD.cs`
- `tools/parity/test_x1_bank80_services.py`
- `tools/parity/test_x2_banks01_03.py`

## Open questions

- PlayerHealthHUD.OnPostThink projects Engine.HealthCapacity and Player.Health. HealthHUD.GetHeight uses the same two-pixel unit, but neither this sizing rule nor a visually matching gauge verifies native byte writeback, shared reservation or queue order.
- Probe each of nine capacities from 16 through 32 against every low-seven-bit health value. Verify the write on equality, the final empty component, a clean second visit and offsets four, six and eight. The maximum normal component offset is $18, immediately before the weapon icon at $1C.
- The first X2 hide includes Y at $601D and leaves mode four. The X1 comparison ends one record earlier and advances to mode six. X3 also hides eight entries and retains four. Tests observe posted C4 bytes only. Capture composition and clipping before drawing conclusions about visible overlap.
