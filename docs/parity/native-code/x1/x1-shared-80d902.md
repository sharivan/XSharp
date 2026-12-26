# X1 — Sixteen reserved OAM entries, player HP segments and the idle HUD phase

X1 USA v1.0, $80:D902 at headerless file offset $005902. This five-instruction return is both the fourth destination of the player HUD table at $80:D7EE and the continuation of its hide and clean-value paths. It reserves 16 low-table entries and four high-table bytes even when the gauge is idle. The active path in x1-life-cycle is extended here through all segment writes, the extra empty record emitted even for exact eight-point boundaries, and the subsequent transition from hide to idle.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1F11 | 1 | Player HUD phase. Zero initializes, two refreshes conditionally, four hides and six idles. | `80:9DD8`, `80:D7E7`, `80:D7F8`, `80:D8FF` |
| Low WRAM | $1F0E | 2 | Optional pointer for the following HUD pass. | `80:9DE0`, `80:9DE3`, `80:DA24` |
| Low WRAM | $0BCF | 1 | HP with pending refresh in bit seven. | `80:9DDD`, `80:D805`, `80:D84A`, `80:D85C`, `80:D8A2`, `80:D8A9` |
| Low WRAM | $1F9A | 1 | HP capacity. | `80:D854`, `80:D859`, `80:D8A5` |
| Low WRAM | $0000 | 1 | Scratch. Filled remainder, then missing remainder. Negative values scale partial offsets. | `80:D85F`, `80:D86F`, `80:D888`, `80:D8AC`, `80:D8CC` |
| Low WRAM | $0001 | 1 | Running Y, decreasing by two pixels per health unit. | `80:D863`, `80:D87B`, `80:D895`, `80:D8D9` |
| Low WRAM | $00E4 | 1 | First available OAM entry. Initially 16. | `80:D7FD`, `80:D844`, `80:D904`, `80:DA2B` |
| Low WRAM | $00E5 | 1 | High-table byte index, initially four. | `80:D801`, `80:D848`, `80:D908`, `80:DA2F` |
| Low WRAM | $0700 | 28 | Seven player records. X, Y, tile and attributes occupy one byte each. Only Y and tile change during refresh. | `80:D81D`, `80:D822`, `80:D827`, `80:D82C`, `80:D8D3`, `80:D8EB`, `80:D8F4` |
| Low WRAM | $0900 | 4 | Packed upper bits of the first sixteen entries. | `80:D80A`, `80:D80D`, `80:D810`, `80:D815` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D7EE` | `F6 D7` | `80` | `80:D7F6` | `80:D7EB` | Offset $00. Initialize and refresh. |
| `80:D7F0` | `42 D8` | `80` | `80:D842` | `80:D7EB` | Offset $02. Check flag. |
| `80:D7F2` | `EF D8` | `80` | `80:D8EF` | `80:D7EB` | Offset $04. Hide. |
| `80:D7F4` | `02 D9` | `80` | `80:D902` | `80:D7EB` | Offset $06. Reserve only. |
| `80:D58C` | `E4 D7` | `80` | `80:D7E4` | `80:D58B` | HP. |
| `80:D58F` | `0B D9` | `80` | `80:D90B` | `80:D58E` | Weapon. |
| `80:D592` | `24 DA` | `80` | `80:DA24` | `80:D591` | Optional HUD. |
| `80:D850` | `02 D9` | `80` | `80:D902` | `80:D84F` | Clean value skips the rebuild. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:9DD3

Initial stage state in x1-life-cycle.

```asm
; Source    M   X   Instruction       Interpretation
80:9DD3   8   8   LDA #$04
80:9DD5   8   8   STA $1F12         ; Weapon display will hide.
80:9DD8   8   8   STZ $1F11         ; Player gauge starts at initialization.
80:9DDB   8   8   LDA #$A0
80:9DDD   8   8   STA $0BCF         ; Flag a refresh with 32 before the capacity clamp.
80:9DE0   8   8   STZ $1F0E
80:9DE3   8   8   STZ $1F0F         ; No third HUD record pointer here.
```

### 80:D585

Shared caller. D zero, DBR $86. Each service sees M8/X16 before the later display bank switch.

```asm
; Source    M   X   Instruction       Interpretation
80:D585   8   8   PHP
80:D586   8   8   PHB
80:D587   8   8   SEP #$20
80:D589   8   8   REP #$10
80:D58B   8  16   JSR $D7E4         ; First reserve space and handle player HP.
80:D58E   8  16   JSR $D90B         ; Weapon processing shares this reservation.
80:D591   8  16   JSR $DA24         ; The next preparation pass can enlarge it.
```

### 80:D7E4

Player dispatch at file offset $0057E4. Binary arithmetic and D zero. No range check on the byte offset.

```asm
; Source    M   X   Instruction       Interpretation
80:D7E4   8  16   LDA #$00
80:D7E6   8  16   XBA               ; XBA puts zero in B.
80:D7E7   8  16   LDA $1F11
80:D7EA   8  16   TAX               ; TAX widens the byte offset without inheriting the caller's B.
80:D7EB   8  16   JMP ($D7EE,X)     ; Four program-bank words, offsets zero through six.
```

### 80:D7F6

Offset zero initializes and falls through without a wait.

```asm
; Source    M   X   Instruction       Interpretation
80:D7F6   8  16   LDA #$02
80:D7F8   8  16   STA $1F11         ; Advance to offset two.
80:D7FB   8  16   LDA #$10
80:D7FD   8  16   STA $E4
80:D7FF   8  16   LDA #$04
80:D801   8  16   STA $E5           ; Initialize both reservation counters.
80:D803   8  16   LDA #$80
80:D805   8  16   TSB $0BCF         ; Set the pending refresh bit in HP.
80:D808   8  16   LDA #$AA
80:D80A   8  16   STA $0900
80:D80D   8  16   STA $0901
80:D810   8  16   STA $0902
80:D813   8  16   LDA #$AA
80:D815   8  16   STA $0903         ; $AA in four high-table bytes sets the size bit and clears the upper X bit for all 16 reserved entries.
80:D818   8  16   LDX #$0000
80:D81B   8  16   LDA #$08
80:D81D   8  16   STA $0700,X       ; X coordinate eight in each of seven low-table records.
80:D820   8  16   LDA #$E0
80:D822   8  16   STA $0701,X       ; Start with Y = $E0.
80:D825   8  16   LDA #$80
80:D827   8  16   STA $0702,X
80:D82A   8  16   LDA #$34
80:D82C   8  16   STA $0703,X       ; Default tile $80 and attributes $34.
80:D82F   8  16   INX
80:D830   8  16   INX
80:D831   8  16   INX
80:D832   8  16   INX
80:D833   8  16   CPX #$001C        ; Seven records occupy $0700..071B. The weapon base is next.
80:D836   8  16   BNE $80:D81B
80:D838   8  16   LDA #$50
80:D83A   8  16   STA $0701         ; Base record Y = 80.
80:D83D   8  16   LDA #$86
80:D83F   8  16   STA $0702         ; Base tile $86.
```

### 80:D842

Offset two. This gate was already present in x1-life-cycle.

```asm
; Source    M   X   Instruction       Interpretation
80:D842   8  16   LDA #$10
80:D844   8  16   STA $E4
80:D846   8  16   LDA #$04
80:D848   8  16   STA $E5           ; Repeat the reservation even before testing HP.
80:D84A   8  16   LDA $0BCF
80:D84D   8  16   BMI $80:D852      ; Only a negative HP byte needs a rebuild.
80:D84F   8  16   JMP $D902         ; Clean HP jumps to $80:D902. No record write on this path.
```

### 80:D852

Refresh initialization.

```asm
; Source    M   X   Instruction       Interpretation
80:D852   8  16   AND #$7F          ; Mask off bit seven.
80:D854   8  16   CMP $1F9A
80:D857   8  16   BCC $80:D85F      ; Below capacity retain the masked value and leave the raw refresh bit until TRB.
80:D859   8  16   LDA $1F9A
80:D85C   8  16   STA $0BCF         ; Equal or higher replaces HP with capacity immediately.
80:D85F   8  16   STA $00           ; Remaining filled units.
80:D861   8  16   LDA #$40
80:D863   8  16   STA $01           ; Start the running Y at 64.
80:D865   8  16   LDX #$0004        ; Skip the base record.
```

### 80:D868

Filled runs.

```asm
; Source    M   X   Instruction       Interpretation
80:D868   8  16   LDA $00
80:D86A   8  16   BEQ $80:D8A0      ; An exact zero emits no partial filled record.
80:D86C   8  16   SEC
80:D86D   8  16   SBC #$08
80:D86F   8  16   STA $00
80:D871   8  16   BMI $80:D888      ; Subtraction underflow chooses partial fill in the reviewed HP range.
80:D873   8  16   LDA $01
80:D875   8  16   STA $0701,X       ; Each full eight HP emits one record at the current Y.
80:D878   8  16   SEC
80:D879   8  16   SBC #$10
80:D87B   8  16   STA $01           ; Advance 16 pixels upward.
80:D87D   8  16   LDA #$80
80:D87F   8  16   STA $0702,X       ; Filled tile $80.
80:D882   8  16   INX
80:D883   8  16   INX
80:D884   8  16   INX
80:D885   8  16   INX
80:D886   8  16   BRA $80:D868      ; Four-byte stride.
```

### 80:D888

Partial fill for remainder r = 1..7.

```asm
; Source    M   X   Instruction       Interpretation
80:D888   8  16   ASL $00           ; Double the negative remainder r minus eight.
80:D88A   8  16   LDA $01
80:D88C   8  16   SEC
80:D88D   8  16   SBC $00
80:D88F   8  16   STA $0701,X       ; Place at the current Y plus twice (eight minus r).
80:D892   8  16   SEC
80:D893   8  16   SBC #$10
80:D895   8  16   STA $01           ; The running Y now equals 64 minus twice the filled HP.
80:D897   8  16   LDA #$80
80:D899   8  16   STA $0702,X       ; Same filled tile.
80:D89C   8  16   INX
80:D89D   8  16   INX
80:D89E   8  16   INX
80:D89F   8  16   INX
```

### 80:D8A0

Commit and begin empty runs.

```asm
; Source    M   X   Instruction       Interpretation
80:D8A0   8  16   LDA #$80
80:D8A2   8  16   TRB $0BCF         ; Clear HP bit seven before subtracting.
80:D8A5   8  16   LDA $1F9A
80:D8A8   8  16   SEC
80:D8A9   8  16   SBC $0BCF         ; Compute capacity minus HP.
80:D8AC   8  16   STA $00
80:D8AE   8  16   LDA $00
80:D8B0   8  16   SEC
80:D8B1   8  16   SBC #$08          ; This loop subtracts before checking zero.
80:D8B3   8  16   STA $00
80:D8B5   8  16   BMI $80:D8CC      ; Underflow always leads to one final empty tile.
80:D8B7   8  16   LDA $01
80:D8B9   8  16   STA $0701,X       ; Fulfilled groups of eight missing units each write a Y.
80:D8BC   8  16   SEC
80:D8BD   8  16   SBC #$10
80:D8BF   8  16   STA $01
80:D8C1   8  16   LDA #$82
80:D8C3   8  16   STA $0702,X       ; Empty tile $82.
80:D8C6   8  16   INX
80:D8C7   8  16   INX
80:D8C8   8  16   INX
80:D8C9   8  16   INX
80:D8CA   8  16   BRA $80:D8AE      ; Continue even from an exact multiple.
```

### 80:D8CC

Empty tail and cap. Ordinary capacity c is 16..32.

```asm
; Source    M   X   Instruction       Interpretation
80:D8CC   8  16   ASL $00           ; A remainder of zero enters with minus eight.
80:D8CE   8  16   LDA $01
80:D8D0   8  16   SEC
80:D8D1   8  16   SBC $00
80:D8D3   8  16   STA $0701,X       ; Final empty record Y = 80 minus 2c, including when the gauge is full.
80:D8D6   8  16   SEC
80:D8D7   8  16   SBC #$10
80:D8D9   8  16   STA $01           ; Next Y = 64 minus 2c.
80:D8DB   8  16   LDA #$82
80:D8DD   8  16   STA $0702,X
80:D8E0   8  16   INX
80:D8E1   8  16   INX
80:D8E2   8  16   INX
80:D8E3   8  16   INX
80:D8E4   8  16   LDA $01
80:D8E6   8  16   STA $0701,X       ; Place the cap. Records beyond it are not reset during an active refresh.
80:D8E9   8  16   LDA #$84
80:D8EB   8  16   STA $0702,X       ; Tile $84.
80:D8EE   8  16   RTS               ; B:A = $0084, X points to the cap relative to $0700. N set, Z and V clear, C set for the normal capacity range.
```

### 80:D8EF

Offset four, hide once.

```asm
; Source    M   X   Instruction       Interpretation
80:D8EF   8  16   LDX #$0018        ; Start with the last of the seven player records.
80:D8F2   8  16   LDA #$E0
80:D8F4   8  16   STA $0701,X       ; Hide by writing Y alone.
80:D8F7   8  16   DEX
80:D8F8   8  16   DEX
80:D8F9   8  16   DEX
80:D8FA   8  16   DEX
80:D8FB   8  16   BPL $80:D8F2      ; Finish at X = $FFFC.
80:D8FD   8  16   LDA #$06
80:D8FF   8  16   STA $1F11         ; Select six then fall through to its body.
```

### 80:D902

Offset six, also reached from offsets two and four. No stack or data bank change.

```asm
; Source    M   X   Instruction       Interpretation
80:D902   8  16   LDA #$10
80:D904   8  16   STA $E4           ; Output starts after sixteen reserved entries.
80:D906   8  16   LDA #$04
80:D908   8  16   STA $E5           ; The next packed high-table byte is index four.
80:D90A   8  16   RTS               ; A low = 4, N and Z clear. B zero through the dispatcher. X, Y, C, V and widths unchanged by this tail. No HP read here.
```

### 80:DA24

Following reservation decision, previously noted in x1-service-8280b4.

```asm
; Source    M   X   Instruction       Interpretation
80:DA24   8  16   LDX $1F0E         ; Read the entire pointer with X16.
80:DA27   8  16   BEQ $80:DA23      ; Zero uses the existing 16 and four.
80:DA29   8  16   LDA #$18
80:DA2B   8  16   STA $E4
80:DA2D   8  16   LDA #$06
80:DA2F   8  16   STA $E5           ; Nonzero replaces them with 24 and six.
```

### 80:DA23

Shared RTS at the end of the weapon hide path.

```asm
; Source    M   X   Instruction       Interpretation
80:DA23   8  16   RTS               ; A zero pointer at $80:DA24 also returns here.
```

## Sources

- `docs/parity/native-code/x1/x1-life-cycle.md`
- `docs/parity/native-code/x1/x1-service-8280b4.md`
- `docs/parity/native-code/x1/x1-service-819588.md`
- `docs/parity/native-code/x1/x1-pause-open.md`
- `tools/parity/native_notes/x2-service-00d25a.json`
- `tools/parity/native_notes/x3-shared-00dd55.json`
- `XSharp/Engine/Entities/HUD/HealthHUD.cs`
- `XSharp/Engine/Entities/HUD/PlayerHealthHUD.cs`
- `XSharpShared/Engine/Consts.cs`
- `tools/parity/test_x1_bank80_services.py`

## Open questions

- Regression case. Sweep HP zero through each capacity 16..32 and check the exact emitted Y and tile writes, including the repeated final empty position. Then run a clean step and the hide-to-idle transition. A clean step writes both counters twice while idle reserves only once.
- PlayerHealthHUD gets its position from Consts.HP_LEFT = 9 and HealthHUD repeats two-pixel middle rows. The native X byte is eight. Both use a two-pixel increment. Compare the visible bounds before changing alignment because a raw OAM origin can include transparent margins. The native update also clears bit seven before the death test in x1-life-cycle.
- At offset four X2 $00:D4A7 and X3 $03:8FED hide eight entries beginning at low address $6001 and retain phase four. X1 hides seven at $0701 and advances to six. The later titles store the packed index in $E6. Their hardware windows are observed here only as CPU writes.
- An active rewrite can emit fewer records than the previous one. Confirm any visible contribution of the retained tail, sprite priority and hardware clipping with an OAM and frame trace.
