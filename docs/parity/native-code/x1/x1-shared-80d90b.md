# X1 — Weapon HUD, packed energy writeback and the zero-selection guard

X1 USA v1.0, $80:D90B at headerless file offset $00590B. The second OAM preparation pass shares the player HUD reservation. Initialization checks the equipped offset, seeds nine records and forces an energy refresh for a nonzero selection. A refresh clears bit seven, sets bit six and limits the integer energy to 28 without touching the fractional byte. The active handler has no zero-selection guard. Its address formula would alias the fourth reserve if a caller left the phase at two when clearing the equipped offset.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1F12 | 1 | Even phase. Initialize zero, active two, hide four, idle six. | `81:9A0E`, `81:9A32`, `80:C54C`, `80:C55B`, `80:D90E`, `80:D91F`, `80:D929`, `80:DA20` |
| Low WRAM | $0BDB | 1 | Player +$33. Doubled selection offset. | `81:9A0A`, `81:9A35`, `80:D922`, `80:D960` |
| Low WRAM | $1F86 | 1 | Fourth packed sub-tank byte. At zero offset the active index would alias this location. | `80:D964`, `80:D9C1` |
| Low WRAM | $1F87 | 16 | Packed weapon words. Read the high byte at $1F86 plus an even nonzero offset. The low eight fractional bits survive every branch. | `80:D92E`, `80:D933`, `80:D964`, `80:D974`, `80:D9BA`, `80:D9C1` |
| Low WRAM | $0000 | 1 | Filled and empty group countdowns. | `80:D979`, `80:D989`, `80:D9CD`, `80:D9D4` |
| Low WRAM | $0001 | 1 | Running Y in pixels. | `80:D97D`, `80:D995`, `80:D9AF`, `80:D9E0`, `80:D9FA` |
| Low WRAM | $0002 | 1 | Clamped integer energy. | `80:D9C6`, `80:D9CB` |
| Low WRAM | $071C | 36 | Nine low-table sprite records. X and attributes are set only during initialization. The refresh updates a prefix of the Y and tile pairs and does not clear the tail. | `80:D93B`, `80:D940`, `80:D945`, `80:D94A`, `80:D958`, `80:D95D`, `80:D98F`, `80:DA0C`, `80:DA15` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D915` | `1D D9` | `80` | `80:D91D` | `80:D912` | Offset $00. Initialize. |
| `80:D917` | `60 D9` | `80` | `80:D960` | `80:D912` | Offset $02. Refresh on sign. |
| `80:D919` | `10 DA` | `80` | `80:DA10` | `80:D912` | Offset $04. Hide. |
| `80:D91B` | `0F DA` | `80` | `80:DA0F` | `80:D912` | Offset $06. Idle. |
| `81:9A3C` | `7B 8A 80` | encoded | `80:8A7B` | `81:9A3B` | Direct transfer. |
| `80:C555` | `85 D5` | `80` | `80:D585` | `80:C554` | Display pass. |
| `80:D58C` | `E4 D7` | `80` | `80:D7E4` | `80:D58B` | Player HUD. |
| `80:D58F` | `0B D9` | `80` | `80:D90B` | `80:D58E` | Weapon HUD. |
| `80:D592` | `24 DA` | `80` | `80:DA24` | `80:D591` | Additional HUD. |
| `80:D96A` | `0F DA` | `80` | `80:DA0F` | `80:D969` | Clean-value return. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 81:9A0A

Player weapon cycling, D = $0BA8 and M8/X8.

```asm
; Source    M   X   Instruction       Interpretation
81:9A0A   8   8   STZ $33           ; Set equipped offset zero.
81:9A0C   8   8   LDA #$04
81:9A0E   8   8   STA $1F12         ; Choose hide before a later display update.
81:9A11   8   8   BRA $81:9A3F      ; Skip the ordinary weapon resource request.
```

### 81:9A28

Nonzero player selection in x1-pool-f6a5-07.

```asm
; Source    M   X   Instruction       Interpretation
81:9A28   8   8   LDX $1F7A
81:9A2B   8   8   LDA #$02
81:9A2D   8   8   ORA $BAC2,X
81:9A30   8   8   STA $11           ; Player display attributes.
81:9A32   8   8   STZ $1F12         ; Choose HUD initialization.
81:9A35   8   8   LDA $33
81:9A37   8   8   CLC
81:9A38   8   8   ADC #$3E
81:9A3A   8   8   TAY
81:9A3B   8   8   JSL $808A7B       ; Also request the selected weapon data.
```

### 80:C547

Pause close in x1-pause-open.

```asm
; Source    M   X   Instruction       Interpretation
80:C547   8   8   LDA #$04
80:C549   8   8   STA $1F11
80:C54C   8   8   STA $1F12         ; Both HUD selectors receive four.
80:C54F   8   8   PHD
80:C550   8   8   PEA $0000
80:C553   8   8   PLD
80:C554   8   8   JSR $D585         ; Run the hide pass under D zero.
80:C557   8   8   PLD
80:C558   8   8   STZ $1F11
80:C55B   8   8   STZ $1F12         ; Request initialization before the eventual selection commit.
```

### 80:D585

Caller preserves P and DBR before forcing M8/X16. D zero, DBR $86 and binary arithmetic.

```asm
; Source    M   X   Instruction       Interpretation
80:D585   8   8   PHP
80:D586   8   8   PHB
80:D587   8   8   SEP #$20
80:D589   8   8   REP #$10
80:D58B   8  16   JSR $D7E4         ; Player HUD reserves the first 16 records.
80:D58E   8  16   JSR $D90B         ; Weapon HUD uses the last nine of those records.
80:D591   8  16   JSR $DA24         ; Next HUD preparation can replace the reservation.
```

### 80:D90B

Four program-bank words indexed by the byte at $1F12.

```asm
; Source    M   X   Instruction       Interpretation
80:D90B   8  16   LDA #$00
80:D90D   8  16   XBA               ; Clear B for word transfers from a byte accumulator.
80:D90E   8  16   LDA $1F12
80:D911   8  16   TAX               ; X16 receives a zero-extended offset.
80:D912   8  16   JMP ($D915,X)     ; No validation or local stack change.
```

### 80:D91D

Offset zero, initialization gate.

```asm
; Source    M   X   Instruction       Interpretation
80:D91D   8  16   LDA #$02
80:D91F   8  16   STA $1F12         ; Choose active phase two first.
80:D922   8  16   LDA $0BDB
80:D925   8  16   BNE $80:D92D      ; Nonzero offset continues with the weapon record.
80:D927   8  16   LDA #$06
80:D929   8  16   STA $1F12         ; Zero instead selects idle, leaving all OAM and packed bytes untouched.
80:D92C   8  16   RTS               ; A = 6, N/Z clear.
```

### 80:D92D

Initialization for a selected weapon.

```asm
; Source    M   X   Instruction       Interpretation
80:D92D   8  16   TAY               ; Y16 = equipped byte. Ordinary values are two through 16 in steps of two.
80:D92E   8  16   LDA $1F86,Y
80:D931   8  16   ORA #$80
80:D933   8  16   STA $1F86,Y       ; Force the pending bit in the selected high byte.
80:D936   8  16   LDX #$0000
80:D939   8  16   LDA #$18
80:D93B   8  16   STA $071C,X       ; X coordinate 24.
80:D93E   8  16   LDA #$E0
80:D940   8  16   STA $071D,X       ; Initialize Y to $E0.
80:D943   8  16   LDA #$80
80:D945   8  16   STA $071E,X
80:D948   8  16   LDA #$36
80:D94A   8  16   STA $071F,X       ; Tile $80 and attributes $36.
80:D94D   8  16   INX
80:D94E   8  16   INX
80:D94F   8  16   INX
80:D950   8  16   INX
80:D951   8  16   CPX #$0024        ; Nine records fill $071C..073F.
80:D954   8  16   BNE $80:D939
80:D956   8  16   LDA #$50
80:D958   8  16   STA $071D         ; Base record Y = 80.
80:D95B   8  16   LDA #$20
80:D95D   8  16   STA $071E         ; Base tile $20. Fall through immediately into the active check.
```

### 80:D960

Offset two. The normal route must keep a weapon selected until the phase changes.

```asm
; Source    M   X   Instruction       Interpretation
80:D960   8  16   LDA $0BDB         ; Read the current equipped byte again. No test for zero here.
80:D963   8  16   TAY
80:D964   8  16   LDA $1F86,Y       ; Y can address $1F86 directly if this contract is violated.
80:D967   8  16   BMI $80:D96C      ; Refresh only for a negative packed byte.
80:D969   8  16   JMP $DA0F         ; A clean value returns unchanged without a single write.
```

### 80:D96C

Refresh. High-byte integer energy only.

```asm
; Source    M   X   Instruction       Interpretation
80:D96C   8  16   AND #$3F          ; Mask the two flags.
80:D96E   8  16   CMP #$1C
80:D970   8  16   BCC $80:D979      ; Below 28, defer the high-byte write.
80:D972   8  16   LDA #$5C
80:D974   8  16   STA $1F86,Y       ; At 28 or above, immediately replace it with $5C. No low-byte store.
80:D977   8  16   LDA #$1C
80:D979   8  16   STA $00           ; Save the clamped amount.
80:D97B   8  16   LDA #$40
80:D97D   8  16   STA $01           ; Running Y = 64.
80:D97F   8  16   LDX #$0004        ; First segment starts one record beyond the base.
80:D982   8  16   LDA $00
80:D984   8  16   BEQ $80:D9BA      ; Exact zero skips the partial filled segment.
80:D986   8  16   SEC
80:D987   8  16   SBC #$08
80:D989   8  16   STA $00
80:D98B   8  16   BMI $80:D9A2      ; Underflow selects the partial record.
80:D98D   8  16   LDA $01
80:D98F   8  16   STA $071D,X       ; One filled tile $80 per eight points.
80:D992   8  16   SEC
80:D993   8  16   SBC #$10
80:D995   8  16   STA $01           ; Move upward by 16.
80:D997   8  16   LDA #$80
80:D999   8  16   STA $071E,X
80:D99C   8  16   INX
80:D99D   8  16   INX
80:D99E   8  16   INX
80:D99F   8  16   INX
80:D9A0   8  16   BRA $80:D982      ; Advance by one four-byte record.
```

### 80:D9A2

Partial fill.

```asm
; Source    M   X   Instruction       Interpretation
80:D9A2   8  16   ASL $00           ; Double the negative result from subtracting eight.
80:D9A4   8  16   LDA $01
80:D9A6   8  16   SEC
80:D9A7   8  16   SBC $00
80:D9A9   8  16   STA $071D,X       ; For remainder r, place the tile 2(8 minus r) below the running Y.
80:D9AC   8  16   SEC
80:D9AD   8  16   SBC #$10
80:D9AF   8  16   STA $01           ; The new running Y is 64 minus twice the clamped energy.
80:D9B1   8  16   LDA #$80
80:D9B3   8  16   STA $071E,X
80:D9B6   8  16   INX
80:D9B7   8  16   INX
80:D9B8   8  16   INX
80:D9B9   8  16   INX
```

### 80:D9BA

Commit high byte and emit empty records.

```asm
; Source    M   X   Instruction       Interpretation
80:D9BA   8  16   LDA $1F86,Y
80:D9BD   8  16   AND #$7F          ; Clear refresh.
80:D9BF   8  16   ORA #$40          ; Set availability even if initially clear.
80:D9C1   8  16   STA $1F86,Y       ; Always store on a refresh, including a second $5C write on the clamped path.
80:D9C4   8  16   AND #$3F
80:D9C6   8  16   STA $02           ; Save the remaining low six bits.
80:D9C8   8  16   LDA #$1C
80:D9CA   8  16   SEC
80:D9CB   8  16   SBC $02           ; Missing points = 28 minus the stored integer amount.
80:D9CD   8  16   STA $00
80:D9CF   8  16   LDA $00
80:D9D1   8  16   SEC
80:D9D2   8  16   SBC #$08          ; Subtract before checking for underflow.
80:D9D4   8  16   STA $00
80:D9D6   8  16   BMI $80:D9ED
80:D9D8   8  16   LDA $01
80:D9DA   8  16   STA $071D,X       ; Full empty group at the running Y.
80:D9DD   8  16   SEC
80:D9DE   8  16   SBC #$10
80:D9E0   8  16   STA $01
80:D9E2   8  16   LDA #$82
80:D9E4   8  16   STA $071E,X       ; Tile $82.
80:D9E7   8  16   INX
80:D9E8   8  16   INX
80:D9E9   8  16   INX
80:D9EA   8  16   INX
80:D9EB   8  16   BRA $80:D9CF      ; Even an exact multiple reaches one more empty record.
```

### 80:D9ED

Mandatory final empty tile, cap and return. Offset six enters at the RTS.

```asm
; Source    M   X   Instruction       Interpretation
80:D9ED   8  16   ASL $00           ; Scale the negative remainder, including minus eight.
80:D9EF   8  16   LDA $01
80:D9F1   8  16   SEC
80:D9F2   8  16   SBC $00
80:D9F4   8  16   STA $071D,X       ; At fixed capacity 28 this Y is always 24.
80:D9F7   8  16   SEC
80:D9F8   8  16   SBC #$10
80:D9FA   8  16   STA $01
80:D9FC   8  16   LDA #$82
80:D9FE   8  16   STA $071E,X       ; One more $82 even at full energy.
80:DA01   8  16   INX
80:DA02   8  16   INX
80:DA03   8  16   INX
80:DA04   8  16   INX
80:DA05   8  16   LDA $01
80:DA07   8  16   STA $071D,X       ; Cap Y = 8.
80:DA0A   8  16   LDA #$84
80:DA0C   8  16   STA $071E,X       ; Cap tile $84.
80:DA0F   8  16   RTS               ; After refresh B:A = $0084, X is the cap byte displacement, Y the selected offset, N and C set, Z and V clear. Idle returns the dispatcher value six. All paths retain D zero and M8/X16.
```

### 80:DA10

Offset four, hide.

```asm
; Source    M   X   Instruction       Interpretation
80:DA10   8  16   LDX #$001C        ; Start at displacement $1C, one slot before the last initialized record.
80:DA13   8  16   LDA #$E0
80:DA15   8  16   STA $071D,X       ; Hide eight Y bytes from $0739 down to $071D. The ninth at $073D is not written.
80:DA18   8  16   DEX
80:DA19   8  16   DEX
80:DA1A   8  16   DEX
80:DA1B   8  16   DEX
80:DA1C   8  16   BPL $80:DA13      ; Signed X16 loop ends at $FFFC.
80:DA1E   8  16   LDA #$06
80:DA20   8  16   STA $1F12         ; Choose idle six. N/Z clear from LDA, C/V unchanged.
80:DA23   8  16   RTS
```

## Sources

- `docs/parity/native-code/x1/x1-life-cycle.md`
- `docs/parity/native-code/x1/x1-pause-open.md`
- `docs/parity/native-code/x1/x1-sub-tanks.md`
- `docs/parity/native-code/x1/x1-shared-809f0f.md`
- `docs/parity/native-code/x1/x1-service-819588.md`
- `docs/parity/native-code/x1/x1-service-8280b4.md`
- `docs/parity/native-code/x1/x1-pool-f6a5-07.md`
- `tools/parity/native_notes/x1-shared-80d902.json`
- `tools/parity/native_notes/x2-service-00d25a.json`
- `tools/parity/native_notes/x3-shared-00dd55.json`
- `XSharp/Engine/Entities/HUD/WeaponEnergyHUD.cs`
- `XSharp/Engine/Entities/HUD/HealthHUD.cs`
- `XSharp/Engine/PlayerWeapons.cs`
- `XSharpShared/Engine/Consts.cs`
- `tools/parity/test_x1_bank80_services.py`

## Open questions

- Regression case. With offset two, pending high byte $FF and fraction $73, verify two writes of $5C and final word $5C73. The next clean refresh leaves both the word and the display untouched. Contrast offset zero at initialization with a synthetic active offset zero and reserve $8E. Only the latter overwrites that reserve with $4E.
- WeaponEnergyHUD.FilledSegments scales managed energy to 28, OnPostThink reads the selected weapon, and the left anchor is HP_LEFT + 16 = 25. The ROM uses X = 24 and mutates the selected high byte while leaving the fraction alone. Check visible margins and normalized balances separately. The zero-offset alias requires a mismatched phase and has not been observed during play.
- The comparison probes cover X2 $00:D5D1 and X3 $03:919F. Initialization uses icon tile $28 or $AC there and the raw meters are based at low address $601C. Their hide loops start at $603D and finish at $6021, leaving the base Y intact, and store phase four. X1 hides the base and leaves the final Y intact, then selects six.
- Measure a live switch between weapons, any clamping before display, and visibility of retained records. No hardware compositing or controller-to-frame parity follows from these CPU writes.
