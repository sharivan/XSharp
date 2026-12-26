# X2 — Sigma Virus hit response, temporary damage row and mosaic clock

Entry `$2A:DCB8` at file offset `$155CB8` in the unheadered image. The active $5E handler checks contacts at $2A:D1D6 and immediately runs this countdown at $2A:D1D9. A nonzero result from $08:D79A installs receiver row five, initializes $088F to 30 and schedules the health palette through $2A:DD14 (file $155D14). The same visit consumes one count. Only the transition from one to zero restores row $1C. The outer handler calls $2A:DCC7 (file $155CC7) after mode dispatch. That independent clock consumes $0891 only when $09CB is divisible by four. Registers are byte-wide with D on the body and DBR=$06. The palette helper widens A only for three word copies and returns with N/Z from the byte increment of $00A1. The countdown and mosaic helpers return short without preserving flags.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Sigma Virus D | +$01 | 3 | Primary mode and two subordinate bytes. Negative response selects 4,0,0. | `2A:DCA7`, `2A:DCA9`, `2A:DCAB` |
| Sigma Virus D | +$0E | 1 | Initial admission flag. | `2A:D138` |
| Sigma Virus D | +$20 | 2 | Near collision descriptor $06:DADE. | `2A:D14E`, `2A:D152` |
| Sigma Virus D | +$26 | 1 | Contact amount two. | `2A:D140`, `2A:D156` |
| Sigma Virus D | +$27 | 1 | Starting health 64. Mask the high hit bit before classifying. | `2A:D13C`, `2A:DC6F`, `2A:DC71` |
| Sigma Virus D | +$28 | 1 | Damage row $1C switches to five until the timer expires. | `2A:D144`, `2A:DC68`, `2A:DCC4` |
| Low WRAM | $088F | 1 | Timer seeded to 30 before its first decrement. | `2A:DC6C`, `2A:DCB8`, `2A:DCBD` |
| Low WRAM | $0891 | 1 | Number of pending mosaic values read in reverse order. | `2A:DC99`, `2A:DCC7`, `2A:DCD3`, `2A:DCD6` |
| Low WRAM | $0895 | 1 | Global contact gate. | `2A:D15F`, `2A:DC56` |
| Low WRAM | $09CB | 1 | Shared scheduler clock used by the independent mosaic gate. | `2A:DCCC` |
| Low WRAM | $1FAC | 1 | MOSAIC shadow. The high nibble selects size, bit one of the low nibble enables BG2. | `2A:DCDC` |
| Low WRAM | $0302 | 6 | Three WRAM palette words. | `2A:DD1D`, `2A:DD23`, `2A:DD29` |
| Low WRAM | $00A1 | 1 | Full 512-byte palette DMA request when nonzero. | `2A:DD2E` |
| Low WRAM | $1F72 | 1 | Negative defeat signal for other actors. | `2A:DCB4` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `2A:D15B` | `14 DD` | `2A` | `2A:DD14` | `2A:D15A` | Use palette row zero during setup. |
| `2A:D1D7` | `56 DC` | `2A` | `2A:DC56` | `2A:D1D6` | Contact and hit response come first. |
| `2A:D1DA` | `B8 DC` | `2A` | `2A:DCB8` | `2A:D1D9` | Spend one response count even on an accepted hit. |
| `2A:DC5C` | `52 D7 08` | encoded | `08:D752` | `2A:DC5B` | Attempt player contact. |
| `2A:DC60` | `9A D7 08` | encoded | `08:D79A` | `2A:DC5F` | Scan eligible weapons. |
| `2A:DC95` | `14 DD` | `2A` | `2A:DD14` | `2A:DC94` | Publish three health-dependent words. |
| `2A:DC9F` | `1E 85 00` | encoded | `00:851E` | `2A:DC9E` | Queue a spatial control request. |
| `2A:D0DA` | `C7 DC` | `2A` | `2A:DCC7` | `2A:D0D9` | Run the mosaic counter after the active or defeat handler. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:DB1B` | `035B1B` | `2A:DCD9` | 8 | 1 | 1 | 8 | Mosaic shadow values selected by the descending counter. |
| `06:DAE3` | `035AE3` | `2A:DD1A`, `2A:DD20`, `2A:DD26` | 1 | 6 | 2 + 2 + 2 | 6 | Three words read for masked health 53..64. |
| `06:DAEB` | `035AEB` | `2A:DD1A`, `2A:DD20`, `2A:DD26` | 1 | 6 | 2 + 2 + 2 | 6 | Operand `06:DAE3`, first byte index 8. Three words read for masked health 45..52. |
| `06:DAF3` | `035AF3` | `2A:DD1A`, `2A:DD20`, `2A:DD26` | 1 | 6 | 2 + 2 + 2 | 6 | Operand `06:DAE3`, first byte index 16. Three words read for masked health 33..44. |
| `06:DAFB` | `035AFB` | `2A:DD1A`, `2A:DD20`, `2A:DD26` | 1 | 6 | 2 + 2 + 2 | 6 | Operand `06:DAE3`, first byte index 24. Three words read for masked health 25..32. |
| `06:DB03` | `035B03` | `2A:DD1A`, `2A:DD20`, `2A:DD26` | 1 | 6 | 2 + 2 + 2 | 6 | Operand `06:DAE3`, first byte index 32. Three words read for masked health 17..24. |
| `06:DB0B` | `035B0B` | `2A:DD1A`, `2A:DD20`, `2A:DD26` | 1 | 6 | 2 + 2 + 2 | 6 | Operand `06:DAE3`, first byte index 40. Three words read for masked health 9..16. |
| `06:DB13` | `035B13` | `2A:DD1A`, `2A:DD20`, `2A:DD26` | 1 | 6 | 2 + 2 + 2 | 6 | Operand `06:DAE3`, first byte index 48. Three words read for masked health 0..8. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 2A:D127

Initialization after the $1F72 write in x2-actor-fishern.

```asm
; Source    M   X   Instruction       Interpretation
2A:D127   8   8   LDA $05
2A:D129   8   8   STA $08A2         ; Save low X.
2A:D12C   8   8   LDA $08
2A:D12E   8   8   STA $08A3         ; Save low Y.
2A:D131   8   8   LDA #$13
2A:D133   8   8   STA $00C1         ; Initial TM shadow.
2A:D136   8   8   LDA #$01
2A:D138   8   8   STA $0E           ; Enable the contact gate.
2A:D13A   8   8   LDA #$40
2A:D13C   8   8   STA $27           ; Start at 64 health.
2A:D13E   8   8   LDA #$02
2A:D140   8   8   STA $26           ; Contact value two.
2A:D142   8   8   LDA #$1C
2A:D144   8   8   STA $28           ; Initial receiver row 28.
2A:D146   8   8   STZ $1F1F
2A:D149   8   8   STZ $1F20
2A:D14C   8   8   LDA #$DE
2A:D14E   8   8   STA $20           ; Low descriptor byte.
2A:D150   8   8   LDA #$DA
2A:D152   8   8   STA $21           ; Complete the near pointer $06:DADE.
2A:D154   8   8   LDA #$02
2A:D156   8   8   STA $26           ; Repeat the contact value.
2A:D158   8   8   LDA #$00
2A:D15A   8   8   JSR $DD14         ; Use palette row zero during setup.
2A:D15D   8   8   LDA #$01
2A:D15F   8   8   STA $0895         ; Inhibit the later scan until another state clears $0895.
```

### 2A:D1D6

Active tail immediately after the scene and mask work.

```asm
; Source    M   X   Instruction       Interpretation
2A:D1D6   8   8   JSR $DC56         ; Contact and hit response come first.
2A:D1D9   8   8   JSR $DCB8         ; Spend one response count even on an accepted hit.
2A:D1DC   8   8   RTS
```

### 2A:DC56

Response path already identified in x2-actor-fishern, now followed into both publishers.

```asm
; Source    M   X   Instruction       Interpretation
2A:DC56   8   8   LDA $0895
2A:DC59   8   8   BNE $2A:DCB7      ; A nonzero guard skips both checks.
2A:DC5B   8   8   JSL $08D752       ; Attempt player contact.
2A:DC5F   8   8   JSL $08D79A       ; Scan eligible weapons.
2A:DC63   8   8   BEQ $2A:DCB7      ; Zero stops before changing the response row.
2A:DC65   8   8   PHP               ; Preserve the scan result including N.
2A:DC66   8   8   LDA #$05
2A:DC68   8   8   STA $28           ; Switch to receiver row five.
2A:DC6A   8   8   LDA #$1E
2A:DC6C   8   8   STA $088F         ; Seed 30 before the same-visit decrement.
2A:DC6F   8   8   LDA $27
2A:DC71   8   8   AND #$7F          ; Ignore the hit marker in health bit seven.
2A:DC73   8   8   LDX #$00
2A:DC75   8   8   CMP #$35          ; At least 53 gives index zero.
2A:DC77   8   8   BCS $2A:DC93
2A:DC79   8   8   INX
2A:DC7A   8   8   CMP #$2D          ; 45..52 gives one.
2A:DC7C   8   8   BCS $2A:DC93
2A:DC7E   8   8   INX
2A:DC7F   8   8   CMP #$21          ; 33..44 gives two.
2A:DC81   8   8   BCS $2A:DC93
2A:DC83   8   8   INX
2A:DC84   8   8   CMP #$19          ; 25..32 gives three.
2A:DC86   8   8   BCS $2A:DC93
2A:DC88   8   8   INX
2A:DC89   8   8   CMP #$11          ; 17..24 gives four.
2A:DC8B   8   8   BCS $2A:DC93
2A:DC8D   8   8   INX
2A:DC8E   8   8   CMP #$09          ; 9..16 gives five.
2A:DC90   8   8   BCS $2A:DC93
2A:DC92   8   8   INX               ; 0..8 gives six.
2A:DC93   8   8   TXA
2A:DC94   8   8   JSR $DD14         ; Publish three health-dependent words.
2A:DC97   8   8   LDA #$08
2A:DC99   8   8   STA $0891         ; Reload eight mosaic values.
2A:DC9C   8   8   LDA #$21
2A:DC9E   8   8   JSL $00851E       ; Queue a spatial control request.
2A:DCA2   8   8   PLP               ; Restore the scan result before the lethal test.
```

### 2A:DCA3

Preserved scan sign determines the mode change.

```asm
; Source    M   X   Instruction       Interpretation
2A:DCA3   8   8   BPL $2A:DCB7      ; Nonnegative returns without a change.
2A:DCA5   8   8   LDA #$04
2A:DCA7   8   8   STA $01           ; Negative selects defeat mode.
2A:DCA9   8   8   STZ $02           ; Reset action and substep.
2A:DCAB   8   8   STZ $03
2A:DCAD   8   8   LDA #$01
2A:DCAF   8   8   STA $1F1D         ; Inhibit ordinary contact.
2A:DCB2   8   8   LDA #$FF
2A:DCB4   8   8   STA $1F72         ; Write the negative global observed by Fishern.
2A:DCB7   8   8   RTS
```

### 2A:DCB8

Receiver row countdown.

```asm
; Source    M   X   Instruction       Interpretation
2A:DCB8   8   8   LDA $088F
2A:DCBB   8   8   BEQ $2A:DCC6      ; Already zero stays zero without forcing a row.
2A:DCBD   8   8   DEC $088F         ; Spend one count.
2A:DCC0   8   8   BNE $2A:DCC6      ; A positive remainder leaves row five in place.
2A:DCC2   8   8   LDA #$1C
2A:DCC4   8   8   STA $28           ; Restore row 28 on the one-to-zero transition.
2A:DCC6   8   8   RTS
```

### 2A:D0D9

Outer handler after selected mode.

```asm
; Source    M   X   Instruction       Interpretation
2A:D0D9   8   8   JSR $DCC7         ; Run the mosaic counter after the active or defeat handler.
2A:D0DC   8   8   RTL
```

### 2A:DCC7

Independent mosaic phase.

```asm
; Source    M   X   Instruction       Interpretation
2A:DCC7   8   8   LDA $0891
2A:DCCA   8   8   BEQ $2A:DCDF      ; Stop at zero.
2A:DCCC   8   8   LDA $09CB         ; Read the scheduler byte, distinct from the gameplay tick.
2A:DCCF   8   8   AND #$03
2A:DCD1   8   8   BNE $2A:DCDF      ; Consume a value only for a multiple of four.
2A:DCD3   8   8   DEC $0891
2A:DCD6   8   8   LDX $0891         ; Post-decrement index seven down to zero.
2A:DCD9   8   8   LDA $DB1B,X       ; Read the next byte from DBR $06.
2A:DCDC   8   8   STA $1FAC         ; MOSAIC shadow, published at runtime $7E:213A.
2A:DCDF   8   8   RTS
```

### 2A:DD14

Palette writer for the seven health tiers.

```asm
; Source    M   X   Instruction       Interpretation
2A:DD14   8   8   ASL A             ; Triple shift computes eight times A modulo 256.
2A:DD15   8   8   ASL A
2A:DD16   8   8   ASL A
2A:DD17   8   8   TAX               ; Byte index into eight-byte records.
2A:DD18   8   8   REP #$20          ; Only A widens.
2A:DD1A  16   8   LDA $DAE3,X       ; Word zero of the selected record.
2A:DD1D  16   8   STA $0302
2A:DD20  16   8   LDA $DAE5,X       ; Word one.
2A:DD23  16   8   STA $0304
2A:DD26  16   8   LDA $DAE7,X       ; Word two. The fourth word is never loaded here.
2A:DD29  16   8   STA $0306
2A:DD2C  16   8   SEP #$20          ; Return to byte A.
2A:DD2E   8   8   INC $00A1         ; Increment the pending full-transfer byte with wrap.
2A:DD31   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-actor-fishern.md`
- `docs/parity/native-code/x2/x2-shared-2ada71.md`
- `docs/parity/native-code/x2/x2-shared-2add04.md`
- `docs/parity/native-code/x2/x2-boss-damage.md`
- `docs/parity/native-code/x2/x2-pool-f90d-04.md`
- `docs/parity/native-code/x2/x2-service-08d865.md`
- `docs/parity/native-code/x2/x2-service-7e2043.md`
- `docs/parity/native-code/x2/x2-shared-0085f7.md`
- `docs/bosses/X2.md`
- `XSharp/Engine/Entities/Enemies/Bosses/Sigma/SigmaVirus.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/Boss.cs`
- `XSharp/Engine/Entities/Weapons/X2ShoryukenWeapon.cs`
- `XSharp.Bosses.X2/Module.cs`
- `XSharp.Gameplay.X2/X2NormalNmiWorkPlanner.cs`
- `tools/parity/test_x2_bank2a_services.py`

## Open questions

- test_dcb8_shoryuken_reenters_damage_row_five_on_even_ticks runs the actual $01:8C34 weapon and the $2A:D1D6 response tail. With player action $42, zero vertical speed, fixed integer origins (128,128), no player body descriptor and $0895 cleared, the native weapon descriptor is $06:B690 and the receiver uses $06:DADE. The initial row $1C gives damage two at $06:F79D. Row five gives damage eight at $06:F434. The even visits starting at tick zero leave 62,54,46,38,30,22,14,6,0 masked health. Odd visits inhibit the weapon scan for this slot. The last hit sets mode four and $1F72=$FF. The experiment holds the two actors together. Verify natural overlap, vertical velocity and action duration before inferring a possible fight outcome.
- A separate synthetic column-two contact on the expiry visit still reads row five and deals zero damage. The counter restores row $1C only afterward, so the next eligible scan deals one. Boss.OnDamaged requests the generic invincibility interval. X2ShoryukenWeapon exposes native column four but a global exclusion would lose repeated hits on row five. SigmaVirus has no local implementation and is absent from the X2 boss module. Separate the receiver table, weapon eligibility and presentation clocks.
- For health zero through 64 a controlled scan result verifies the seven thresholds and retained flags. The copied palette data consist of three words from each eight-byte record. The receipts exclude the final two bytes of each row. The actual relocated NMI publishes the full 512-byte request and the $2106 byte. X2NormalNmiWorkPlanner accepts a palette-pending input. Its caller must account for byte wrap of $00A1. A repeated scheduler byte divisible by four can advance mosaic twice on two calls. Check scheduler and NMI interleaving independently of $09CC.
