# X1 — Boss gauge reservation, dirty health and five display phases

X1 USA v1.0, $80:DA31 at headerless file offset $005A31. A nonzero tracked record pointer expands the reservation to 24 entries and six high-table bytes. Initialization switches to phase two before marking +$27 dirty and writing the first bar. Phase two consumes that flag. A second visit with clean health leaves every gauge entry untouched. The two hide paths both suppress seven entries, but only phase four clears the tracked pointer.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $0000 | 2 | Remaining points and current Y. | `80:DA97`, `80:DA9B`, `80:DAA7`, `80:DACD`, `80:DAE6`, `80:DB13` |
| Low WRAM | $00E4 | 2 | Next low-table entry and high-table index. | `80:DA2B`, `80:DA2F` |
| Low WRAM | $0740 | 32 | Eight four-byte descriptors, X, Y, tile and attributes. | `80:DA5A`, `80:DA5F`, `80:DA64`, `80:DA69`, `80:DB25`, `80:DB2E`, `80:DB46` |
| Low WRAM | $0903 | 3 | Packed high bytes, four records per byte. | `80:DA4C`, `80:DA4F`, `80:DA52` |
| Low WRAM | $1F0E | 2 | Low-memory actor pointer. | `80:DA24`, `80:DA7F`, `80:DA8A`, `80:DB3A`, `80:DB3D` |
| Low WRAM | $1F10 | 1 | Even gauge selector. | `80:C494`, `80:C55E`, `84:AA5D`, `80:DA34`, `80:DA47`, `80:DB37`, `80:DB51` |
| Record selected by $1F0E | +$27 | 1 | Health and pending-update bit. | `80:DA82`, `80:DA87`, `80:DA8D`, `80:DADD` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:DA3B` | `45 DA` | `80` | `80:DA45` | `80:DA38` | Offset $00. Initialize. |
| `80:DA3D` | `8A DA` | `80` | `80:DA8A` | `80:DA38` | Offset $02. Update dirty value. |
| `80:DA3F` | `29 DB` | `80` | `80:DB29` | `80:DA38` | Offset $04. Hide and release. |
| `80:DA41` | `41 DB` | `80` | `80:DB41` | `80:DA38` | Offset $06. Hide and hold. |
| `80:DA43` | `23 DA` | `80` | `80:DA23` | `80:DA38` | Offset $08. Return. |
| `80:D58C` | `E4 D7` | `80` | `80:D7E4` | `80:D58B` | Player gauge reserves 16 entries. |
| `80:D58F` | `0B D9` | `80` | `80:D90B` | `80:D58E` | Weapon gauge. |
| `80:D592` | `24 DA` | `80` | `80:DA24` | `80:D591` | Optional gauge before the display bank switch. |
| `80:DA93` | `28 DB` | `80` | `80:DB28` | `80:DA92` | Clean value returns without component writes. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:C48A

Pause open in x1-pause-open. D = $1EC8.

```asm
; Source    M   X   Instruction       Interpretation
80:C48A   8   8   LDA #$04
80:C48C   8   8   STA $1F11         ; Player and weapon selectors become four.
80:C48F   8   8   STA $1F12
80:C492   8   8   LDA #$06
80:C494   8   8   STA $1F10         ; Hide but retain this third owner.
```

### 80:C558

Pause close.

```asm
; Source    M   X   Instruction       Interpretation
80:C558   8   8   STZ $1F11
80:C55B   8   8   STZ $1F12
80:C55E   8   8   STZ $1F10         ; All three selectors receive zero for reinitialization.
```

### 84:AA5B

High-stage completion in x1-boss-victory.

```asm
; Source    M   X   Instruction       Interpretation
84:AA5B   8   8   LDA #$04
84:AA5D   8   8   STA $1F10         ; Request hide with release.
84:AA60   8   8   LDA #$80
84:AA62   8   8   RTL
```

### 80:D585

Display pass, D zero, DBR $86 and binary arithmetic.

```asm
; Source    M   X   Instruction       Interpretation
80:D585   8   8   PHP
80:D586   8   8   PHB
80:D587   8   8   SEP #$20
80:D589   8   8   REP #$10          ; Keep A at eight bits and widen indexes.
80:D58B   8  16   JSR $D7E4         ; Player gauge reserves 16 entries.
80:D58E   8  16   JSR $D90B         ; Weapon gauge.
80:D591   8  16   JSR $DA24         ; Optional gauge before the display bank switch.
```

### 80:DA23

Shared return for no owner and hold.

```asm
; Source    M   X   Instruction       Interpretation
80:DA23   8  16   RTS               ; RTS, no writes here.
```

### 80:DA24

Tracked owner and dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:DA24   8  16   LDX $1F0E         ; Read full word, including when the low byte is zero.
80:DA27   8  16   BEQ $80:DA23      ; Null owner preserves existing reservation and skips selector dispatch.
80:DA29   8  16   LDA #$18
80:DA2B   8  16   STA $E4           ; Low table index 24.
80:DA2D   8  16   LDA #$06
80:DA2F   8  16   STA $E5           ; Packed index six.
80:DA31   8  16   LDA #$00
80:DA33   8  16   XBA               ; Clear hidden high byte B.
80:DA34   8  16   LDA $1F10
80:DA37   8  16   TAX               ; Zero-extend the phase to X16.
80:DA38   8  16   JMP ($DA3B,X)     ; No doubling. Use even byte offsets in the five-word table.
```

### 80:DA45

Phase zero.

```asm
; Source    M   X   Instruction       Interpretation
80:DA45   8  16   LDA #$02
80:DA47   8  16   STA $1F10         ; Select phase two before initializing.
80:DA4A   8  16   LDA #$AA
80:DA4C   8  16   STA $0903         ; Set three high-table bytes beginning at $0903, also touching the byte for slots 12..15.
80:DA4F   8  16   STA $0904
80:DA52   8  16   STA $0905
80:DA55   8  16   LDX #$0000
80:DA58   8  16   LDA #$E8
80:DA5A   8  16   STA $0740,X       ; Eight records. X = 232.
80:DA5D   8  16   LDA #$E0
80:DA5F   8  16   STA $0741,X       ; Start hidden, Y = $E0.
80:DA62   8  16   LDA #$80
80:DA64   8  16   STA $0742,X       ; Initial tile $80.
80:DA67   8  16   LDA #$34
80:DA69   8  16   STA $0743,X       ; Attributes $34.
80:DA6C   8  16   INX
80:DA6D   8  16   INX
80:DA6E   8  16   INX
80:DA6F   8  16   INX
80:DA70   8  16   CPX #$0020        ; Stop after 32 bytes.
80:DA73   8  16   BNE $80:DA58
80:DA75   8  16   LDA #$50
80:DA77   8  16   STA $0741         ; Base Y = 80.
80:DA7A   8  16   LDA #$AA
80:DA7C   8  16   STA $0742         ; Base tile $AA.
80:DA7F   8  16   LDY $1F0E
80:DA82   8  16   LDA $0027,Y
80:DA85   8  16   ORA #$80
80:DA87   8  16   STA $0027,Y       ; Mark the tracked health dirty and continue.
```

### 80:DA8A

Phase two.

```asm
; Source    M   X   Instruction       Interpretation
80:DA8A   8  16   LDY $1F0E
80:DA8D   8  16   LDA $0027,Y       ; Bit seven indicates a pending update.
80:DA90   8  16   BMI $80:DA95
80:DA92   8  16   JMP $DB28         ; Clean value returns without component writes.
```

### 80:DA95

Full portions.

```asm
; Source    M   X   Instruction       Interpretation
80:DA95   8  16   AND #$7F          ; Keep seven bits, no 32-point clamp.
80:DA97   8  16   STA $00
80:DA99   8  16   LDA #$40
80:DA9B   8  16   STA $01           ; Current Y starts at 64.
80:DA9D   8  16   LDX #$0004        ; First writable component is record one.
80:DAA0   8  16   LDA $00
80:DAA2   8  16   BEQ $80:DAD8      ; No filled portion left.
80:DAA4   8  16   SEC
80:DAA5   8  16   SBC #$08
80:DAA7   8  16   STA $00
80:DAA9   8  16   BMI $80:DAC0      ; A negative remainder after subtracting eight needs a partial component.
80:DAAB   8  16   LDA $01
80:DAAD   8  16   STA $0741,X       ; Filled tile Y.
80:DAB0   8  16   SEC
80:DAB1   8  16   SBC #$10
80:DAB3   8  16   STA $01           ; Next Y is 16 pixels earlier.
80:DAB5   8  16   LDA #$80
80:DAB7   8  16   STA $0742,X       ; Filled tile $80.
80:DABA   8  16   INX
80:DABB   8  16   INX
80:DABC   8  16   INX
80:DABD   8  16   INX
80:DABE   8  16   BRA $80:DAA0      ; Repeat with X advanced by four.
```

### 80:DAC0

Partial filled portion.

```asm
; Source    M   X   Instruction       Interpretation
80:DAC0   8  16   ASL $00           ; Double the negative remainder.
80:DAC2   8  16   LDA $01
80:DAC4   8  16   SEC
80:DAC5   8  16   SBC $00
80:DAC7   8  16   STA $0741,X       ; Subtracting it places the partial tile at 80 minus twice HP.
80:DACA   8  16   SEC
80:DACB   8  16   SBC #$10
80:DACD   8  16   STA $01           ; Next Y is 64 minus twice HP.
80:DACF   8  16   LDA #$80
80:DAD1   8  16   STA $0742,X       ; Same filled tile.
80:DAD4   8  16   INX
80:DAD5   8  16   INX
80:DAD6   8  16   INX
80:DAD7   8  16   INX
```

### 80:DAD8

Complement.

```asm
; Source    M   X   Instruction       Interpretation
80:DAD8   8  16   LDA $0027,Y
80:DADB   8  16   AND #$7F
80:DADD   8  16   STA $0027,Y       ; Consume the dirty bit on the actual owner.
80:DAE0   8  16   LDA #$20
80:DAE2   8  16   SEC
80:DAE3   8  16   SBC $0027,Y       ; Empty points = 32 minus health.
80:DAE6   8  16   STA $00
80:DAE8   8  16   LDA $00
80:DAEA   8  16   SEC
80:DAEB   8  16   SBC #$08
80:DAED   8  16   STA $00
80:DAEF   8  16   BMI $80:DB06      ; A negative result selects the final empty component, even if all points were filled.
80:DAF1   8  16   LDA $01
80:DAF3   8  16   STA $0741,X       ; Empty tile Y.
80:DAF6   8  16   SEC
80:DAF7   8  16   SBC #$10
80:DAF9   8  16   STA $01
80:DAFB   8  16   LDA #$82
80:DAFD   8  16   STA $0742,X       ; Use tile $82.
80:DB00   8  16   INX
80:DB01   8  16   INX
80:DB02   8  16   INX
80:DB03   8  16   INX
80:DB04   8  16   BRA $80:DAE8      ; Repeat in chunks of eight.
```

### 80:DB06

Empty tail, cap and common return.

```asm
; Source    M   X   Instruction       Interpretation
80:DB06   8  16   ASL $00           ; Double the final negative remainder.
80:DB08   8  16   LDA $01
80:DB0A   8  16   SEC
80:DB0B   8  16   SBC $00
80:DB0D   8  16   STA $0741,X       ; For HP zero through 32, this Y is always 16.
80:DB10   8  16   SEC
80:DB11   8  16   SBC #$10
80:DB13   8  16   STA $01
80:DB15   8  16   LDA #$82
80:DB17   8  16   STA $0742,X       ; Final empty tile. Exact multiples of eight can duplicate an earlier Y.
80:DB1A   8  16   INX
80:DB1B   8  16   INX
80:DB1C   8  16   INX
80:DB1D   8  16   INX
80:DB1E   8  16   LDA $01
80:DB20   8  16   STA $0741,X       ; Cap Y is zero.
80:DB23   8  16   LDA #$84
80:DB25   8  16   STA $0742,X       ; Tile $84. For ordinary HP, X=$18, Y retains the owner word, N set and Z clear.
80:DB28   8  16   RTS               ; RTS, M8/X16. Clean path skips all writes after the reservation.
```

### 80:DB29

Phase four.

```asm
; Source    M   X   Instruction       Interpretation
80:DB29   8  16   LDX #$0018
80:DB2C   8  16   LDA #$E0
80:DB2E   8  16   STA $0741,X       ; Hide entries six through zero by changing only Y.
80:DB31   8  16   DEX
80:DB32   8  16   DEX
80:DB33   8  16   DEX
80:DB34   8  16   DEX
80:DB35   8  16   BPL $80:DB2C      ; Stop after X underflows.
80:DB37   8  16   STZ $1F10         ; Clear selector.
80:DB3A   8  16   STZ $1F0E         ; Clear both bytes of pointer.
80:DB3D   8  16   STZ $1F0F
80:DB40   8  16   RTS               ; Reservation persists through this visit. Next null call skips it.
```

### 80:DB41

Phase six.

```asm
; Source    M   X   Instruction       Interpretation
80:DB41   8  16   LDX #$0018
80:DB44   8  16   LDA #$E0
80:DB46   8  16   STA $0741,X       ; Hide the same seven entries.
80:DB49   8  16   DEX
80:DB4A   8  16   DEX
80:DB4B   8  16   DEX
80:DB4C   8  16   DEX
80:DB4D   8  16   BPL $80:DB44
80:DB4F   8  16   LDA #$08
80:DB51   8  16   STA $1F10         ; Hold at offset eight, retaining the owner and the reservation.
80:DB54   8  16   RTS
```

## Sources

- `docs/parity/native-code/x1/x1-shared-80d902.md`
- `docs/parity/native-code/x1/x1-shared-80d90b.md`
- `docs/parity/native-code/x1/x1-service-8280b4.md`
- `docs/parity/native-code/x1/x1-pause-open.md`
- `docs/parity/native-code/x1/x1-boss-victory.md`
- `XSharp/Engine/Entities/Enemies/Bosses/Boss.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/BossHealthHUD.cs`
- `XSharp/Engine/Entities/HUD/HealthHUD.cs`
- `tools/parity/native_notes/x2-shared-00d7e6.json`
- `tools/parity/native_notes/x3-shared-00dd55.json`
- `tools/parity/test_x1_bank80_returns.py`

## Open questions

- Regression case. Sweep health zero through 32 on initialization and on the dirty phase-two path. Verify six Y and tile pairs, then a clean visit without any component write. Exercise phase six followed by eight and four. A pointer with only its high byte set still reserves 24 entries.
- For the same 27-point fixture, X2 $00:D6E5 and X3 $03:92BF produce the same 46 low-table writes by relative offset on initialization. Both still have selector zero at $1F21 afterward, so an immediate second call repeats all 46 writes. X1 changes to two and emits none on the second visit. The comparison excludes changes by other routines between visits.
- BossHealthHUD.OnPostThink reads Boss.MaxHealth and Boss.Health. Boss starts at capacity 32 and BOSS_HP_LEFT is 233. HealthHUD repeats two-pixel rows. Native uses a fixed complement of 32 and X byte 232. Compare visible bounds and update ownership before treating the origin difference as a host defect.
- Artificial values 33 and 127 reach final offsets $1C and $48. The latter exceeds the initialized region. Verify valid live inputs. CPU writes alone do not establish clipping, overlap priority or a reachable display defect.
