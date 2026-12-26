# X2 — Shoulder selection • conditional charge reset and shared palette copies

Entry `$08:BF56` at file offset `$043F56` in the unheadered image. X2 USA. $08:946D enters the $08:BECC switch routine before the player state calls $08:BBD1. With D=$09D8, DBR=$06, M8/X8 and binary arithmetic, a new nonzero selection reaches $08:BF56. If +$8E is zero the code restores the ordinary palette, clears both blink bytes and clears the second stock marker. It preserves the counter, phase and next selector. A nonzero first marker skips all of that. Both cases clear $1F23 before the previously reviewed transfer request. Returning to the buster enters $08:BF7D directly, preserving the display bytes. All paths through $08:BF86 issue two palette calls, notify the byte queue and fall into the bubble mask reset at $08:BFA9.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player at D | +$11 | 1 | Temporary player attributes. Later action code may reapply orientation. | `08:BF58` |
| Player at D | +$33 | 1 | Even weapon selection offset. The second load is a masked word. | `08:BF88`, `08:BF94` |
| Player at D | +$5A | 1 | Palette countdown. | `08:BF63` |
| Player at D | +$5B | 1 | Visible palette level and blink interval. | `08:BF61` |
| Player at D | +$8E | 1 | First stock marker, also a gate during selection. | `08:BF5A` |
| Player at D | +$8F | 1 | Second stock marker. | `08:BF65` |
| Low WRAM | $1F23 | 1 | Secondary HUD mode. The buster path writes 4 separately. | `08:BF67` |
| Low WRAM | $00A1 | 1 | Byte cleared after the shared copies. | `08:BFA3` |
| Low WRAM | $00A2 | 1 | Incremented palette notification byte. | `08:BFA6` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:BF5F` | `44 BD` | `08` | `08:BD44` | `08:BF5E` | Clear +$87 bit six, issue command 3 and restore the selected ordinary palette via $08:C400. |
| `08:BF8F` | `00 80 01` | encoded | `01:8000` | `08:BF8E` | Request Y=$40 plus the selection through the offset copy service. |
| `08:BF9E` | `11 80 01` | encoded | `01:8011` | `08:BF9D` | Request this word index with the ordinary destination. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:AF56` | `032F56` | `08:BF81` | 11 | 1 | 1 | 11 | Maximum active counts. Both shoulder directions exercise every selector from 0 through $14. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:BF56

New special selection. The next block at $08:BF6A is in x2-shared-008707.

```asm
; Source    M   X   Instruction       Interpretation
08:BF56   8   8   LDA #$02
08:BF58   8   8   STA $11           ; Replace the player attribute byte before testing stock.
08:BF5A   8   8   LDA $8E
08:BF5C   8   8   BNE $08:BF67      ; A nonzero first marker retains both blink bytes and the other marker.
08:BF5E   8   8   JSR $BD44         ; Clear +$87 bit six, issue command 3 and restore the selected ordinary palette via $08:C400.
08:BF61   8   8   STZ $5B           ; Reset the interval without clearing phase +$58.
08:BF63   8   8   STZ $5A           ; Reset the countdown without advancing selector +$82.
08:BF65   8   8   STZ $8F           ; Clear the second marker even when it alone was nonzero.
08:BF67   8   8   STZ $1F23         ; HUD secondary mode zero precedes the transfer request.
```

### 08:BF81

Reuse the indexed capacity load to bind all eleven selector entries. $08:BF84 stores the byte in +$67.

```asm
; Source    M   X   Instruction       Interpretation
08:BF81   8   8   LDA $AF56,X       ; X is half the even selection after LSR and TAX at $08:BF7F.
```

### 08:BF86

Common suffix after the maximum shot count. Palette services save and restore caller widths.

```asm
; Source    M   X   Instruction       Interpretation
08:BF86   8   8   LDX #$30          ; Use X=$30 as the first destination selector.
08:BF88   8   8   LDA $33
08:BF8A   8   8   CLC
08:BF8B   8   8   ADC #$40          ; Add $40 to the even selection in byte mode.
08:BF8D   8   8   TAY
08:BF8E   8   8   JSL $018000       ; Request Y=$40 plus the selection through the offset copy service.
08:BF92   8   8   REP #$31          ; Widen A and indexes, clearing carry for the later ADC.
08:BF94  16  16   LDA $33           ; Read +$33 and its neighbor.
08:BF96  16  16   AND #$00FF        ; Exclude the high byte from the next request.
08:BF99  16  16   ADC #$0100        ; Add $0100. The intervening instructions preserved carry clear.
08:BF9C  16  16   TAY
08:BF9D  16  16   JSL $018011       ; Request this word index with the ordinary destination.
08:BFA1  16  16   SEP #$30          ; Return to M8/X8 before publishing.
08:BFA3   8   8   STZ $00A1         ; Clear only byte $00A1.
08:BFA6   8   8   INC $00A2         ; Increment only byte $00A2. Continue to $08:BFA9.
```

## Sources

- `docs/parity/native-code/x2/x2-wheel-gator.md`
- `docs/parity/native-code/x2/x2-weapon-slots.md`
- `docs/parity/native-code/x2/x2-shared-008707.md`
- `docs/parity/native-code/x2/x2-shared-00acff.md`
- `docs/parity/native-code/x2/x2-shared-00d5e3.md`
- `docs/parity/native-code/x2/x2-pool-f90d-08.md`
- `docs/parity/native-code/x2/x2-shared-08be18.md`
- `XSharp/Engine/Entities/PlayerWeaponChargeSwitch.cs`
- `XSharp/Engine/Entities/PlayerSpecialWeaponCharge.cs`
- `XSharp/Engine/Players/SnesBusterChargeControl.cs`
- `XSharp/Engine/Entities/PlayerSaber.cs`
- `XSharp.Tests/WeaponChargeSwitchingTests.cs`
- `tools/parity/test_x2_bank08_charge_switch.py`

## Open questions

- Regression cycles L and R from zero with exactly one special available, then repeats with no ownership. Even selectors 0..20 produce limits [3,1,7,1,1,2,2,1,1,1,1]. This reaches two more capacity entries than the nine tested at $00:ACB7. Each nonzero destination adds 32 to $1F38 modulo 256. The actual writes to the $0500 queue occupy 16, 24 or 32 bytes depending on the selector. Returning to zero bypasses the transfer. A shoulder edge while both are held also returns to zero, subject to the earlier +$35 gate.
- With +$8E=0 the extra palette restore causes two byte increments at $00A2. Starting at $FF gives 1. With +$8E nonzero only the common increment occurs, giving 0. Both preserve the adjacent byte. The final STZ $1F64 is independent of the number of transfer records.
- For the charge-switch comparison, build counter 49 with 50 held calls and arm mask $02, then press R with Shot held. On the first player visit the ROM ends at (counter, phase, level, timer, next) = (50,4,0,0,2). The historical managed result is (50,4,4,2,0). Starting instead at 79 takes the new 80 threshold on that visit. The level and timer then agree, while the old ROM selector survives the reset. At 140 the initial first marker prevents the reset.
- ChangeWeaponSelection preserves the active same-game palette fields in the reference checkout. Its stored markers and StepSpecial use separate buster policy. The recorded eighteen cases all agree on counter, phase and ordinary versus charged emission at release. Marker differences alone do not establish an available buster shot while a special remains selected. See native-charge-switch for the exact inputs and first differences.
- The setup isolates the initial charge clock. The subsequent seven visits execute the player dispatcher including the actual admission route. The C# comparison uses registered charge-capable test weapons and the real player input handler. Hardware publication, rendered colors, a normal stage route and analogous X1 or X3 behavior remain untested.
