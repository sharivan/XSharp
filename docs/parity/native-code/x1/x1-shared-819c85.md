# X1 — Death palette brightening, component saturation and publication order

X1 USA v1.0, $81:9C85 at headerless file offset $009C85. The periodic death helper from x1-life-cycle rewrites all 256 color words in descending order. Each five-bit component rises by one up to 31, discarding bit 15. The first pass is on the 60th long-interval visit and subsequent passes are three visits apart. An uninterrupted 160-visit interval gives 34 passes. Black reaches white on visit 150 in the absence of intervening palette writes.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| D = $0BA8 | +$03 | 1 | Death phase offset. | `81:8A45`, `81:8B25` |
| D = $0BA8 | +$4F | 1 | Palette countdown in admitted long-interval visits. | `81:8AC4`, `81:8B02`, `81:8B08` |
| D = $0BA8 | +$8B | 1 | Independent completion countdown. | `81:8AC8`, `81:8B0D`, `81:8B1F` |
| Low WRAM | $0000 | 2 | Original color. Scratch is reused by the caller. | `81:9C8D`, `81:9C9F`, `81:9CB1`, `81:8B19` |
| Low WRAM | $0002 | 2 | Reassembled word. Bits zero through four red, five through nine green and ten through fourteen blue. | `81:9C90`, `81:9C9C`, `81:9CAE`, `81:9CC0`, `81:9CC3` |
| Low WRAM | $0300 | 512 | All 256 palette shadow words from $0300 through $04FE. | `81:9C8A`, `81:9CC6`, `80:8213` |
| Low WRAM | $00A1 | 1 | Shared upload request. A consumer sees only zero versus nonzero. | `81:9CCF`, `80:8207`, `80:8224` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `81:8A4E` | `02 8B` | `81` | `81:8B02` | `81:8A47` | Long interval. |
| `81:8A50` | `30 8B` | `81` | `81:8B30` | `81:8A47` | Terminal offset six. |
| `81:8B0B` | `85 9C` | `81` | `81:9C85` | `81:8B0A` | Palette step. |
| `81:8B1D` | `D3 8A` | `81` | `81:8AD3` | `81:8B1C` | Separate effect pass. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 81:8A45

Death dispatch at action $0C. D = $0BA8, DBR $86, binary mode and byte registers.

```asm
; Source    M   X   Instruction       Interpretation
81:8A45   8   8   LDX $03
81:8A47   8   8   JMP ($8A4A,X)     ; Program-bank table. Offset four selects the long interval.
```

### 81:8AC2

Counter setup on leaving substate two.

```asm
; Source    M   X   Instruction       Interpretation
81:8AC2   8   8   LDA #$3C
81:8AC4   8   8   STA $4F           ; Seed 60.
81:8AC6   8   8   LDA #$A0
81:8AC8   8   8   STA $8B           ; Seed 160.
```

### 81:8B02

Long interval from x1-life-cycle. The separate effect requests do not gate the palette call.

```asm
; Source    M   X   Instruction       Interpretation
81:8B02   8   8   DEC $4F           ; Subtract before testing zero.
81:8B04   8   8   BNE $81:8B0D
81:8B06   8   8   LDA #$03
81:8B08   8   8   STA $4F           ; Reload three immediately before each palette call.
81:8B0A   8   8   JSR $9C85         ; Brighten the entire shadow even if all effect slots are occupied.
81:8B0D   8   8   LDA $8B           ; Read the main counter after the palette step.
81:8B0F   8   8   CMP #$01
81:8B11   8   8   BCC $81:8B1F
81:8B13   8   8   AND #$1F
81:8B15   8   8   BNE $81:8B1F
81:8B17   8   8   LDA #$08
81:8B19   8   8   STA $0000         ; Multiples of 32 may overwrite scratch zero after a palette pass.
81:8B1C   8   8   JSR $8AD3         ; Separate repeated effect launch from x1-pool-f3cf-0e.
81:8B1F   8   8   DEC $8B           ; Consume one main count per admitted visit.
81:8B21   8   8   BNE $81:8B30
81:8B23   8   8   LDA #$06
81:8B25   8   8   STA $03           ; Offset six points directly to the following RTS.
81:8B27   8   8   INC $1F0B         ; Signal completion after the last visit.
81:8B2A   8   8   STZ $1F0E
81:8B2D   8   8   STZ $1F0F
81:8B30   8   8   RTS
```

### 81:9C85

No arguments. All scratch and palette operations use absolute data-bank addresses independent of the player's D.

```asm
; Source    M   X   Instruction       Interpretation
81:9C85   8   8   REP #$30          ; Use word data and word indexes.
81:9C87  16  16   LDX #$01FE        ; Start at byte offset 510.
81:9C8A  16  16   LDA $0300,X       ; Load the unmodified packed color.
81:9C8D  16  16   STA $0000         ; Keep the original for green and blue.
81:9C90  16  16   STZ $0002         ; Clear the accumulator in scratch before reassembling.
81:9C93  16  16   AND #$001F
81:9C96  16  16   CMP #$001F
81:9C99  16  16   BEQ $81:9C9C      ; Preserve red exactly at 31.
81:9C9B  16  16   INC A             ; Otherwise raise red by one.
81:9C9C  16  16   STA $0002
81:9C9F  16  16   LDA $0000
81:9CA2  16  16   AND #$03E0
81:9CA5  16  16   CMP #$03E0
81:9CA8  16  16   BEQ $81:9CAE      ; Green saturation is independent of red.
81:9CAA  16  16   CLC
81:9CAB  16  16   ADC #$0020        ; Add one at bit five.
81:9CAE  16  16   TSB $0002         ; Merge only the middle component. The TSB zero result has no consumer.
81:9CB1  16  16   LDA $0000
81:9CB4  16  16   AND #$7C00        ; Blue mask omits bit 15.
81:9CB7  16  16   CMP #$7C00
81:9CBA  16  16   BEQ $81:9CC0      ; Skip the addition when blue is already at its limit.
81:9CBC  16  16   CLC
81:9CBD  16  16   ADC #$0400        ; Add one at bit ten.
81:9CC0  16  16   TSB $0002         ; Complete the 15-bit word.
81:9CC3  16  16   LDA $0002
81:9CC6  16  16   STA $0300,X       ; Store even an unchanged white value.
81:9CC9  16  16   DEX
81:9CCA  16  16   DEX
81:9CCB  16  16   BPL $81:9C8A      ; Last iteration is X zero. X becomes $FFFE.
81:9CCD  16  16   SEP #$30          ; Return to byte widths, truncating X to $FE.
81:9CCF   8   8   INC $00A1         ; Increment one byte modulo 256. N/Z describe this result. C is set exactly when the original blue component of entry zero was 31.
81:9CD2   8   8   RTS               ; B:A contains updated color zero. Y, D and DBR survive. Binary additions cannot overflow signed range, so V clears if any ADC ran, otherwise it retains the incoming bit.
```

### 80:81E3

Interrupt consumer from x1-map-animation with D zero, M8/X8 and DBR $80.

```asm
; Source    M   X   Instruction       Interpretation
80:81E3   8   8   REP #$10
80:81E5   8  16   STZ $4300         ; Channel zero, single destination port.
80:81E8   8  16   STZ $4304         ; Source bank zero for both requests.
80:81EB   8  16   STZ $2102
80:81EE   8  16   STZ $2103
80:81F1   8  16   LDA #$04
80:81F3   8  16   STA $4301
80:81F6   8  16   LDY #$0700
80:81F9   8  16   STY $4302
80:81FC   8  16   LDY #$0220
80:81FF   8  16   STY $4305
80:8202   8  16   LDA #$01
80:8204   8  16   STA $420B         ; Separate OAM request first.
80:8207   8  16   LDA $A1
80:8209   8  16   BEQ $80:8226      ; Zero bypasses the optional color transfer.
80:820B   8  16   STZ $2121         ; Start at color address zero.
80:820E   8  16   LDA #$22
80:8210   8  16   STA $4301         ; Target CGDATA.
80:8213   8  16   LDY #$0300
80:8216   8  16   STY $4302         ; Source $00:0300.
80:8219   8  16   LDY #$0200
80:821C   8  16   STY $4305         ; Request 512 bytes.
80:821F   8  16   LDA #$01
80:8221   8  16   STA $420B
80:8224   8  16   STZ $A1           ; Clear the publication byte after the channel start.
```

## Sources

- `docs/parity/native-code/x1/x1-life-cycle.md`
- `docs/parity/native-code/x1/x1-pool-f3cf-0e.md`
- `docs/parity/native-code/x1/x1-map-animation.md`
- `docs/parity/native-code/x1/x1-service-828011.md`
- `XSharp/Engine/Entities/Player.cs`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/FadingControl.cs`
- `tools/parity/native_notes/x2-pool-f653-0e.json`
- `tools/parity/test_x1_control_transfers.py`

## Open questions

- Regression case. Track a zeroed palette through the actual 160 visits with the independent burst call intercepted. Assert first increment at 60, saturation at 150, last increment at 159 and completion at 160. A seeded $FF request wraps to zero even when the colors changed. The interrupt then omits the color request.
- Player's dying animation completion calls BaseEngine.StartDyingEffect, which starts a 132-frame fade to white. FadingControl.OnFrame advances a normalized level every eligible frame and Apply blends channels. The ROM's shadow stays unchanged by this helper for 59 long-interval visits, then rises by integer steps independent of each component's distance to white. Correlate both timelines at the first visible death frame.
- X2 $08:C253 and X3 $04:B4C0 run the same component step with the same shadow and request addresses. Their callers and transfer schedules need independent checks.
- CPU write order and the channel request are covered. Live display timing, competing palette writers and a possible interrupt during the loop remain unmeasured.
