# X1 — The live buster breaks only the second settled cave rock

X1 USA v1.0, $83:BE9D at headerless file offset $01BE9D. A single shot after both landings activates the placed scanner. It probes nine cells on each of seven visits. The fourth probe on the seventh visit edits the second rock, marks the shot and requests fragments. The other five probes still execute. The first rock remains solid.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Scanner direct page | +$05 | 2 | Scanner probe X. | `83:BDAD`, `83:BDD3`, `83:BDF4`, `83:BE20` |
| Scanner direct page | +$08 | 2 | Scanner probe Y. | `83:BDC8`, `83:BDE9`, `83:BE0A` |
| Scanner direct page | +$34 | 2 | Saved weapon address. | `83:BE4E`, `83:BE95`, `83:BEC0` |
| Weapon indexed by X | +$33 | 2 | Impact X. | `83:BEA5` |
| Weapon indexed by X | +$35 | 2 | Impact Y. | `83:BEAB` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `83:BDCB` | `4B BE` | `83` | `83:BE4B` | `83:BDCA` | First cell. |
| `83:BDEC` | `4B BE` | `83` | `83:BE4B` | `83:BDEB` | Fourth cell. |
| `83:BE23` | `4B BE` | `83` | `83:BE4B` | `83:BE22` | Ninth cell. |
| `83:BE6D` | `0E 9C 84` | encoded | `84:9C0E` | `83:BE6C` | Overlap. |
| `83:BE73` | `44 A5 84` | encoded | `84:A544` | `83:BE72` | Contact point. |
| `83:BE7E` | `56 91 84` | encoded | `84:9156` | `83:BE7D` | Resolve map address. |
| `83:BEB5` | `11 91 84` | encoded | `84:9111` | `83:BEB4` | Edit the cell. |
| `83:BEB9` | `D7 B8 80` | encoded | `80:B8D7` | `83:BEB8` | Queue visible update. |
| `83:BEBD` | `C3 BE` | `83` | `83:BEC3` | `83:BEBC` | Four fragments. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 83:BD6A

Scanner phase six. Iterate the player weapon pool.

```asm
; Source    M   X   Instruction       Interpretation
83:BD6A   8   8   REP #$10
83:BD6C   8  16   LDX #$1228        ; First slot $1228.
83:BD6F   8  16   LDA $0000,X
83:BD72   8  16   BEQ $83:BD7E      ; Require active.
83:BD74   8  16   LDA $000E,X
83:BD77   8  16   BEQ $83:BD7E      ; Require visible.
83:BD79   8  16   LDA $0030,X
83:BD7C   8  16   BEQ $83:BD81      ; Require a zero exclusion field.
83:BD7E   8  16   JMP $BE25
```

### 83:BD81

Start from the weapon box center.

```asm
; Source    M   X   Instruction       Interpretation
83:BD81   8  16   REP #$20
83:BD83  16  16   LDA $0020,X       ; Load the current descriptor.
83:BD86  16  16   TAY
83:BD87  16  16   REP #$20
83:BD89  16  16   LDA $0010,X
83:BD8C  16  16   ASL A
83:BD8D  16  16   ASL A
83:BD8E  16  16   LDA $0000,Y
83:BD91  16  16   BCC $83:BD97      ; Mirror the horizontal displacement when indicated.
83:BD93  16  16   EOR #$00FF
83:BD96  16  16   INC A
83:BD97  16  16   AND #$00FF
83:BD9A  16  16   BIT #$0080
83:BD9D  16  16   BEQ $83:BDA2      ; The sampled displacement is nonnegative.
```

### 83:BDA2

Align X and start Y.

```asm
; Source    M   X   Instruction       Interpretation
83:BDA2  16  16   CLC
83:BDA3  16  16   ADC $0005,X
83:BDA6  16  16   AND #$FFF0        ; Round down to sixteen.
83:BDA9  16  16   SEC
83:BDAA  16  16   SBC #$0008        ; Offset to the preceding center.
83:BDAD  16  16   STA $05
83:BDAF  16  16   LDA $0001,Y
83:BDB2  16  16   AND #$00FF
83:BDB5  16  16   BIT #$0080
83:BDB8  16  16   BEQ $83:BDBD      ; Nonnegative displacement.
```

### 83:BDBD

Visit the grid across, back and across again.

```asm
; Source    M   X   Instruction       Interpretation
83:BDBD  16  16   CLC
83:BDBE  16  16   ADC $0008,X
83:BDC1  16  16   AND #$FFF0
83:BDC4  16  16   SEC
83:BDC5  16  16   SBC #$0008
83:BDC8  16  16   STA $08           ; Y at the first row.
83:BDCA  16  16   JSR $BE4B         ; Top left.
83:BDCD  16  16   LDA $05
83:BDCF  16  16   CLC
83:BDD0  16  16   ADC #$0010
83:BDD3  16  16   STA $05
83:BDD5  16  16   JSR $BE4B
83:BDD8  16  16   LDA $05
83:BDDA  16  16   CLC
83:BDDB  16  16   ADC #$0010
83:BDDE  16  16   STA $05
83:BDE0  16  16   JSR $BE4B         ; Top right.
83:BDE3  16  16   LDA $08
83:BDE5  16  16   CLC
83:BDE6  16  16   ADC #$0010
83:BDE9  16  16   STA $08
83:BDEB  16  16   JSR $BE4B         ; Middle right. Accepted on 1726.
83:BDEE  16  16   LDA $05
83:BDF0  16  16   SEC
83:BDF1  16  16   SBC #$0010
83:BDF4  16  16   STA $05
83:BDF6  16  16   JSR $BE4B
83:BDF9  16  16   LDA $05
83:BDFB  16  16   SEC
83:BDFC  16  16   SBC #$0010
83:BDFF  16  16   STA $05
83:BE01  16  16   JSR $BE4B         ; Middle left.
83:BE04  16  16   LDA $08
83:BE06  16  16   CLC
83:BE07  16  16   ADC #$0010
83:BE0A  16  16   STA $08
83:BE0C  16  16   JSR $BE4B         ; Bottom left.
83:BE0F  16  16   LDA $05
83:BE11  16  16   CLC
83:BE12  16  16   ADC #$0010
83:BE15  16  16   STA $05
83:BE17  16  16   JSR $BE4B
83:BE1A  16  16   LDA $05
83:BE1C  16  16   CLC
83:BE1D  16  16   ADC #$0010
83:BE20  16  16   STA $05
83:BE22  16  16   JSR $BE4B         ; Bottom right.
```

### 83:BE4B

Per-cell test and backing edit.

```asm
; Source    M   X   Instruction       Interpretation
83:BE4B  16  16   PHP
83:BE4C  16  16   REP #$30
83:BE4E  16  16   STX $34           ; Save the weapon address.
83:BE50  16  16   LDA $0005,X
83:BE53  16  16   CMP #$0C50        ; Raw X below 3152.
83:BE56  16  16   BCS $83:BEBF
83:BE58  16  16   CMP #$05B0        ; Raw X at least 1456.
83:BE5B  16  16   BCC $83:BEBF
83:BE5D  16  16   LDA $0008,X
83:BE60  16  16   CMP #$02F0        ; Raw Y below 752.
83:BE63  16  16   BCS $83:BEBF
83:BE65  16  16   CMP #$0250        ; Raw Y at least 592.
83:BE68  16  16   BCC $83:BEBF
83:BE6A  16  16   SEP #$20
83:BE6C   8  16   JSL $849C0E
83:BE70   8  16   BCC $83:BEBF      ; Test overlap before computing a contact point.
83:BE72   8  16   JSL $84A544       ; Compute impact coordinates.
83:BE76   8  16   PHD
83:BE77   8  16   REP #$20
83:BE79  16  16   LDA #$0000
83:BE7C  16  16   TCD
83:BE7D  16  16   JSL $849156       ; Resolve the foreground address.
83:BE81  16  16   LDA $7E2000,X     ; Load the map index from the backing plane.
83:BE85  16  16   TAY
83:BE86  16  16   LDA $0B92
83:BE89  16  16   STA $10
83:BE8B  16  16   LDA $0B94
83:BE8E  16  16   STA $12
83:BE90  16  16   LDA [$10],Y       ; Index the material table.
83:BE92  16  16   SEP #$20
83:BE94   8  16   PLD
83:BE95   8  16   LDX $34
83:BE97   8  16   CMP #$34
83:BE99   8  16   BNE $83:BEBF      ; Only $34 admits the edit.
83:BE9B   8  16   LDA #$06
83:BE9D   8  16   STA $0001,X       ; Set weapon phase six before the remaining probes.
83:BEA0   8  16   REP #$20
83:BEA2  16  16   LDA $0000
83:BEA5  16  16   STA $0033,X       ; Store X 1729.
83:BEA8  16  16   LDA $0002
83:BEAB  16  16   STA $0035,X       ; Store Y 716.
83:BEAE  16  16   LDA #$0226
83:BEB1  16  16   STA $0008
83:BEB4  16  16   JSL $849111       ; Replace $0227 with $0226.
83:BEB8  16  16   JSL $80B8D7
83:BEBC  16  16   JSR $BEC3         ; Start the burst before the next probe.
83:BEBF  16  16   PLP
```

### 83:BEC0

Restore the weapon index.

```asm
; Source    M   X   Instruction       Interpretation
83:BEC0  16  16   LDX $34           ; Continue with the same weapon.
83:BEC2  16  16   RTS
```

## Sources

- `docs/parity/native-code/x1/x1-actor-18.md`
- `docs/parity/native-code/x1/x1-pool-f336-0d.md`
- `docs/parity/native-code/x1/x1-service-84a4ab.md`
- `docs/parity/native-code/x1/x1-shared-818167.md`
- `tools/parity/test_x1_chameleon_axemax.py`
- `tools/parity/test_x1_sky_claw_capture.py`
- `tools/parity/native_x1_cave.py`
- `tools/parity/test_x1_cave.py`
- `docs/levels/x1-chameleon-arena.md`
- `tools/parity/test_x1_cave_path.py`

## Open questions

- Stage 02 checkpoint zero, no armor. Use the foreground and READY setup from test_x1_chameleon_axemax. Execute the reset seed store. From visit 175 use only raw controls and queue consumption. No alignment, manual slot placement, terrain edits, inventory change or selected RNG draw. Visit numbers count scheduler calls. The probe excludes cartridge operations, interrupt delivery, concurrent transfers and presentation.
- Hold right through 1711. Use the fifteen jump intervals listed in JUMPS and press shot every twelfth visit with remainder one from 1001 through 1299. At 1000 the player is at (870,655) with six HP. At 1325 the player has three HP at (1176,687). The wall kick on 1360, arrival on the ledge by 1440 and last jump from 1475 through 1518 carry the camera past the pair of markers. Press shot alone on 1720. Otherwise idle after 1711.
- Use the reviewed action and facing windows. Stop at $81:8526 on the sixteen specified falls and use $81:8542 independently. The six contacts on 362, 454, 546, 751, 842 and 1128 stop at $84:9D07 and continue at $84:9D23. Five effect allocations stop at $84:A46D and continue at $84:A484. Retain WRAM and the return stack without supplying readbacks or counter updates. Only the scheduler sign test can read the omitted contact counter. Six increments from zero would still leave that bit clear. The probe rejects effect-counter reads.
- At (1682,719) press shot on 1720 immediately after the second landing. Weapon X runs through 1696, 1701, 1705, 1710, 1715, 1720 and 1726 at Y 716. On 1726 the impact at (1729,716) changes $7E:6398 from collision class $34 to zero. $7E:63A0 stays $0227 and class $34 through 1732. The weapon is clear on 1727.
- A08 in docs/parity/cloud-reviews/field-reports-2026-12-27.md. Source comparison to XSharp master 999a448e642383ac27becbd99b747a622864db12 under XSharp.Objects.X1. X1CaveScanner.cs checks the same raw bounds and reverses the middle row. The CPU assigns phase six before the remaining five probes. Scan calls weapon.Hit after all nine. A single accepted cell does not establish a difference in the final position. A simultaneous second accepted cell would provide an additional control.
