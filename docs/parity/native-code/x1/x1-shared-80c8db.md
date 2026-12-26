# X1 — Pause armor overlay selection and record lifetime

Static X1 USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. All three same-bank JSR callers use byte A, X and Y with D = $1EC8. The service saves P and D, chooses up to four 32-byte records starting at $1928, then restores D and P including carry. The callers rely on the queued addresses and make no test of a return value. A, X and Y are scratch. The low four bits of $1F99 choose legs, body, arms and a mandatory base with or without the helmet. Each selected record initializes once per opening. All five selectors resolve script $22 to $AF:A378. The later queue consumer still uses each distinct family byte. The native armor bit order differs from the live XSharp pause view.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1F99 | 1 | Native armor flags. Legs $08, body $04, arms $02 and helmet $01. Upper bits do not enter the four tests. | `80:C8E5`, `80:C8F7`, `80:C909`, `80:C919` |
| Pause at $1EC8 | +$01 | 1 | Phase offset. 0 initializes, 2 fades, 4 accepts commands, 6 closes. | `80:C433`, `80:C442`, `80:C4B2`, `80:C4EB`, `80:C56B` |
| Pause at $1EC8 | +$02 | 1 | Command offset. Both 0 and 2 run after overlay refresh. | `80:C436`, `80:C4F4`, `80:C4F6` |
| Pause at $1EC8 | +$05 | 2 | Saved camera X for restoration when the page closes. | `80:C475`, `80:C529` |
| Pause at $1EC8 | +$08 | 2 | Saved camera Y for restoration. | `80:C47A`, `80:C531` |
| Pause at $1EC8 | +$0B | 1 | Working cursor in the outer direct page. The helper restores D before navigation writes it. | `80:C923`, `80:C697` |
| WRAM bank $7F | $BB00 | 160 | Backup for $1928 through $19C7. Five 32-byte records are saved even though four are visited. | `80:C4BA`, `80:C4C0`, `80:C580`, `80:C589` |
| Low WRAM | $1928 | 128 | Four overlay records at $20-byte stride, selected by assigning D directly. No allocation or activity test occurs in the overlay routine. | `80:C8DF`, `80:C8F1`, `80:C903`, `80:C915` |
| Overlay record | +$01 | 1 | One-time latch. Opening clears all four. Omitted records retain their current value. | `80:C4CC`, `80:C4CF`, `80:C4D2`, `80:C4D5`, `80:C928`, `80:C92A` |
| Overlay record | +$05 | 2 | Integer X set to $0080 only at first use. | `80:C92C`, `80:C932`, `82:80B7` |
| Overlay record | +$08 | 2 | Integer Y set to $00A0 only at first use. | `80:C92E`, `80:C936`, `82:80C6` |
| Overlay record | +$0B | 1 | Selector written every eligible visit, but read for initialization only. Slots get 4, 3, 2, then 0 or 1. | `80:C8EC`, `80:C8FE`, `80:C910`, `80:C91E`, `80:C938` |
| Overlay record | +$0E | 1 | Status zero when rejected or $81 when in range. The latter is set before queue capacity is checked. | `82:80D6`, `82:80DD`, `82:8110` |
| Overlay record | +$0F | 1 | Initial script flags from the common record. | `84:8F44` |
| Overlay record | +$11 | 1 | Fixed attributes $33. | `80:C941` |
| Overlay record | +$12 | 1 | Offset zero chooses list $0960 through the first dispatch word. | `80:C945`, `82:80E1`, `82:80E7` |
| Overlay record | +$13 | 1 | First script timer. This refresh routine does not decrement it. | `84:8F3E` |
| Overlay record | +$14 | 2 | Temporary table base $A210 then resolved script word $A378. The bank byte $AF is loaded separately into DBR. | `84:8F20`, `84:8F29`, `84:8F34`, `84:8F38` |
| Overlay record | +$16 | 1 | Family from selector table. It stays latched while +$01 is nonzero. | `80:C93D`, `84:8F0E`, `80:D6EC` |
| Overlay record | +$17 | 1 | Third byte of the initial script state, with bit 7 forced on. | `84:8F49`, `84:8F4D` |
| Overlay record | +$18 | 1 | Cleared on initialization. | `80:C943` |
| Bank $86 | $A03A | 5 | Byte map for selectors 0 through 4. Values are $00, $18, $5D, $5E and $5F. The cursor word table immediately follows. | `80:C93A`, `80:C78C` |
| Bank $AF | $A254 | 2 | Relative word $0168 for script $22 at common base $A210 plus twice $22. The result is $AF:A378. | `84:8F32`, `84:8F34`, `84:8F36` |
| Low WRAM | $1E4D | 2 | Camera X temporarily zero while paused. | `80:C47C`, `82:80B9`, `80:C52B` |
| Low WRAM | $1E50 | 2 | Camera Y temporarily zero while paused. | `80:C47F`, `82:80C8`, `80:C533` |
| Low WRAM | $00E8 | 1 | Current list length. A value of 32 or greater suppresses insertion. | `82:810B`, `82:8110`, `82:811C`, `80:D613`, `80:D5EC` |
| Low WRAM | $0960 | 64 | Up to 32 direct-page base addresses written in submission order using a two-byte stride. | `82:8112`, `82:8117`, `80:D619` |
| Overlay record | +$19 | 1 | Signed pixel adjustment applied by the common consumer. The overlay path itself leaves the previous byte in place. | `80:D6CF`, `80:D6D3`, `80:D6DB` |
| Low WRAM | $000E | 2 | Word scratch during script selection. The later list traversal uses only its low byte as an entry index. | `84:8F0B`, `84:8F2C`, `80:D60C`, `80:D61F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:C4D9` | `DB C8` | `80` | `80:C8DB` | `80:C4D8` | Initial refresh following four latch resets. |
| `80:C4EE` | `DB C8` | `80` | `80:C8DB` | `80:C4ED` | Refresh after switching pause phase. |
| `80:C4F2` | `DB C8` | `80` | `80:C8DB` | `80:C4F1` | Refresh before interactive subdispatch. |
| `80:C8EF` | `26 C9` | `80` | `80:C926` | `80:C8EE` | Optional selector 4. |
| `80:C901` | `26 C9` | `80` | `80:C926` | `80:C900` | Optional selector 3. |
| `80:C913` | `26 C9` | `80` | `80:C926` | `80:C912` | Optional selector 2. |
| `80:C921` | `26 C9` | `80` | `80:C926` | `80:C920` | Required base selector 0 or 1. |
| `80:C93B` | `3A A0` | `86` | `86:A03A` | `80:C93A` | Five family bytes indexed by the overlay selector. |
| `80:C94A` | `07 8F 84` | encoded | `84:8F07` | `80:C949` | Initialize script $22 for this record. |
| `80:C94E` | `B4 80 82` | encoded | `82:80B4` | `80:C94D` | Submit an initialized record. |
| `80:C4E6` | `79 89` | `80` | `80:8979` | `80:C4E5` | Complete the brightness ramp. |
| `80:C500` | `95 C6` | `80` | `80:C695` | `80:C4FF` | Cursor update. |
| `80:C4F9` | `FD C4` | `80` | `80:C4FD` | `80:C4F6` | Navigation after refresh. |
| `80:C4FB` | `39 C7` | `80` | `80:C739` | `80:C4F6` | Reserve transfer after refresh. |
| `80:C44C` | `54 C4` | `80` | `80:C454` | `80:C444` | Set up the page and initialize the overlay. |
| `80:C44E` | `DC C4` | `80` | `80:C4DC` | `80:C444` | Fade in and refresh. |
| `80:C450` | `F1 C4` | `80` | `80:C4F1` | `80:C444` | Refresh before input or reserve transfer. |
| `80:C452` | `03 C5` | `80` | `80:C503` | `80:C444` | Close without another call to $C8DB. |
| `82:80EA` | `0B 81` | `82` | `82:810B` | `82:80E7` | Presentation list offset zero. |
| `80:C44A` | `85 D5` | `80` | `80:D585` | `80:C449` | Common processing after the pause phase returns. |
| `80:C4AE` | `86 C7` | `80` | `80:C786` | `80:C4AD` | Cursor directory setup before overlay initialization. |
| `80:C562` | `17 C6` | `80` | `80:C617` | `80:C561` | Gameplay restoration. |
| `AF:A000` | `10 A2 AF` | encoded | `AF:A210` | `84:8F1C` | Family $00 aliases the same script table. The bank comes from the separate read at $84:8F24. |
| `AF:A048` | `10 A2 AF` | encoded | `AF:A210` | `84:8F1C` | Family $18 aliases the same script table. The bank comes from the separate read at $84:8F24. |
| `AF:A117` | `10 A2 AF` | encoded | `AF:A210` | `84:8F1C` | Family $5D aliases the same script table. The bank comes from the separate read at $84:8F24. |
| `AF:A11A` | `10 A2 AF` | encoded | `AF:A210` | `84:8F1C` | Family $5E aliases the same script table. The bank comes from the separate read at $84:8F24. |
| `AF:A11D` | `10 A2 AF` | encoded | `AF:A210` | `84:8F1C` | Family $5F aliases the same script table. The bank comes from the separate read at $84:8F24. |
| `84:8F1D` | `00 A0 AF` | encoded | `AF:A000` | `84:8F1C` | Long indexed operand for the family directory. Each entry occupies three bytes. |
| `84:8F25` | `02 A0 AF` | encoded | `AF:A002` | `84:8F24` | Long indexed operand for the bank byte of each family entry. |
| `80:D599` | `F5 D5` | `80` | `80:D5F5` | `80:D598` | Queue traversal. |
| `80:D61D` | `BD D6` | `80` | `80:D6BD` | `80:D61C` | Read the queued slot by its word address. |
| `80:D6F9` | `00 80 8D` | encoded | `8D:8000` | `80:D6F8` | Separate family lookup in the queue consumer. |
| `80:D6FF` | `02 80 8D` | encoded | `8D:8002` | `80:D6FE` | Bank field of the separate family lookup. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:C8DB

Refresh up to four fixed pause records.

```asm
; Source    M   X   Instruction       Interpretation
80:C8DB   8   8   PHP               ; Save caller status, including carry and register widths.
80:C8DC   8   8   PHD               ; Preserve the menu direct page.
80:C8DD   8   8   SEP #$30          ; Use byte A and indexes within this service.
80:C8DF   8   8   PEA $1928
80:C8E2   8   8   PLD               ; Set D to $1928 even if the first test fails.
80:C8E3   8   8   LDX #$04
80:C8E5   8   8   LDA $1F99
80:C8E8   8   8   AND #$08
80:C8EA   8   8   BEQ $80:C8F1      ; Bit 3 clear skips this entire record without clearing it.
80:C8EC   8   8   STX $0B           ; Legs use selector 4, family $5F.
80:C8EE   8   8   JSR $C926         ; Initialize if needed, then submit.
80:C8F1   8   8   PEA $1948
80:C8F4   8   8   PLD               ; D becomes $1948.
80:C8F5   8   8   LDX #$03
80:C8F7   8   8   LDA $1F99
80:C8FA   8   8   AND #$04
80:C8FC   8   8   BEQ $80:C903      ; Require bit 2 for the second record.
80:C8FE   8   8   STX $0B           ; Body uses selector 3, family $5E.
80:C900   8   8   JSR $C926         ; Submit the second record.
80:C903   8   8   PEA $1968
80:C906   8   8   PLD               ; D becomes $1968.
80:C907   8   8   LDX #$02
80:C909   8   8   LDA $1F99
80:C90C   8   8   AND #$02
80:C90E   8   8   BEQ $80:C915      ; Require bit 1 for the third record.
80:C910   8   8   STX $0B           ; Arms use selector 2, family $5D.
80:C912   8   8   JSR $C926         ; Submit the third record.
80:C915   8   8   PEA $1988
80:C918   8   8   PLD               ; D becomes $1988.
80:C919   8   8   LDA $1F99
80:C91C   8   8   AND #$01
80:C91E   8   8   STA $0B           ; Bit 0 selects family $18 with helmet or $00 without. Store selector 1 or 0 respectively.
80:C920   8   8   JSR $C926         ; Always submit the final record.
80:C923   8   8   PLD               ; Restore the caller's direct page.
80:C924   8   8   PLP               ; Restore entry status. Flags from the final submission do not escape.
```

### 80:C925

Return to the pause phase.

```asm
; Source    M   X   Instruction       Interpretation
80:C925   8   8   RTS               ; All three reviewed callers use byte A and indexes.
```

### 80:C926

Initialize a selected overlay once and submit it on each visit.

```asm
; Source    M   X   Instruction       Interpretation
80:C926   8   8   LDA $01
80:C928   8   8   BNE $80:C94D      ; Any nonzero initialization byte skips all setup, even if selector +$0B just changed.
80:C92A   8   8   INC $01           ; Change the zero latch to one.
80:C92C   8   8   STZ $06           ; Clear the high bytes of both pixel coordinates.
80:C92E   8   8   STZ $09
80:C930   8   8   LDA #$80
80:C932   8   8   STA $05           ; Set integer X to 128.
80:C934   8   8   LDA #$A0
80:C936   8   8   STA $08           ; Set integer Y to 160.
80:C938   8   8   LDX $0B           ; Selector is a byte index, not a word-table offset.
80:C93A   8   8   LDA $A03A,X       ; Read one family byte from DB:$A03A plus selector.
80:C93D   8   8   STA $16           ; Write the family only on first initialization.
80:C93F   8   8   LDA #$33
80:C941   8   8   STA $11           ; Set fixed flags $33.
80:C943   8   8   STZ $18           ; Clear +$18.
80:C945   8   8   STZ $12           ; Use presentation list offset zero.
80:C947   8   8   LDA #$22
80:C949   8   8   JSL $848F07       ; Select script $22 in this family.
80:C94D   8   8   JSL $8280B4       ; Check the window and submit. Repeated visits skip script selection and make no script advance call.
80:C951   8   8   RTS
```

### 80:C4DC

Fade phase refreshes only once after the brightness loop.

```asm
; Source    M   X   Instruction       Interpretation
80:C4DC   8   8   PHD
80:C4DD   8   8   PEA $0000
80:C4E0   8   8   PLD               ; Temporarily set D to zero for the brightness helper.
80:C4E1   8   8   LDX #$01
80:C4E3   8   8   LDY #$02
80:C4E5   8   8   JSR $8979         ; Use wait argument 1 and step 2.
80:C4E8   8   8   PLD               ; Restore D to $1EC8 before changing the pause state.
80:C4E9   8   8   LDA #$04
80:C4EB   8   8   STA $01           ; Set primary phase 4.
80:C4ED   8   8   JSR $C8DB         ; Refresh with the same latches as on opening.
80:C4F0   8   8   RTS               ; Return before processing commands.
```

### 80:C4F1

Active phase refreshes before both navigation and reserve transfer.

```asm
; Source    M   X   Instruction       Interpretation
80:C4F1   8   8   JSR $C8DB         ; Run the overlay service first.
80:C4F4   8   8   LDX $02           ; Reload the substate from the restored pause page.
80:C4F6   8   8   JMP ($C4F9,X)     ; Use the even byte offset directly in the two-entry program-bank table.
```

### 80:C4FD

Active substate 0.

```asm
; Source    M   X   Instruction       Interpretation
80:C4FD   8   8   SEP #$30
80:C4FF   8   8   JSR $C695         ; Process navigation after the overlay refresh.
80:C502   8   8   RTS
```

### 80:C739

Active substate 2.

```asm
; Source    M   X   Instruction       Interpretation
80:C739   8   8   DEC $10           ; Count down the transfer interval after refreshing the overlay.
80:C73B   8   8   BNE $80:C785      ; Even a waiting turn has already called $C8DB.
80:C73D   8   8   LDA #$04
80:C73F   8   8   STA $10           ; Reload four on expiry.
```

### 80:C695

Active substate 0 starts by copying the cursor.

```asm
; Source    M   X   Instruction       Interpretation
80:C695   8   8   LDA $0A
80:C697   8   8   STA $0B           ; This +$0B belongs to the pause page. It is independent of all four overlay selectors.
80:C699   8   8   LDA $0BE3
80:C69C   8   8   BIT #$03
80:C69E   8   8   BEQ $80:C6A3      ; Skip horizontal navigation without a horizontal input.
80:C6A0   8   8   JSR $C79D
80:C6A3   8   8   LDA $0BE3
80:C6A6   8   8   BIT #$0C
80:C6A8   8   8   BEQ $80:C6B6      ; Skip vertical navigation when neither bit is set.
80:C6AA   8   8   BIT #$08
80:C6AC   8   8   BEQ $80:C6B3      ; Distinguish the two vertical directions.
80:C6AE   8   8   JSR $C80C
80:C6B1   8   8   BRA $80:C6B6
```

### 82:80B4

Check the integer position against the camera.

```asm
; Source    M   X   Instruction       Interpretation
82:80B4   8   8   REP #$20
82:80B6  16   8   SEC
82:80B7  16   8   LDA $05
82:80B9  16   8   SBC $1E4D
82:80BC  16   8   CLC
82:80BD  16   8   ADC #$0020
82:80C0  16   8   CMP #$0140
82:80C3  16   8   BCS $82:80D4      ; Reject unsigned X minus camera X plus 32 at or above 320.
82:80C5  16   8   SEC
82:80C6  16   8   LDA $08
82:80C8  16   8   SBC $1E50
82:80CB  16   8   CLC
82:80CC  16   8   ADC #$0010
82:80CF  16   8   CMP #$0100
82:80D2  16   8   BCC $82:80D9      ; Accept unsigned Y minus camera Y plus 16 below 256.
82:80D4  16   8   SEP #$20
82:80D6   8   8   STZ $0E           ; Clear +$0E on rejection. No list insertion on this branch.
82:80D8   8   8   RTL
```

### 82:80D9

In-window submission.

```asm
; Source    M   X   Instruction       Interpretation
82:80D9  16   8   SEP #$20
82:80DB   8   8   LDA #$81
82:80DD   8   8   STA $0E           ; Set status $81. The initialized pause coordinates qualify when the camera is zero.
82:80DF   8   8   SEP #$30
82:80E1   8   8   LDX $12           ; Load the presentation list offset.
82:80E3   8   8   BPL $82:80E7      ; A negative offset would fall back to $0A. The normal pause path sets zero.
82:80E5   8   8   LDX #$0A
82:80E7   8   8   JMP ($80EA,X)     ; Branch through program-bank words.
```

### 80:C431

Enter pause with clear state offsets.

```asm
; Source    M   X   Instruction       Interpretation
80:C431   8   8   SEP #$30
80:C433   8   8   STZ $1EC9         ; Clear the main selector.
80:C436   8   8   STZ $1ECA         ; Clear the active substate.
80:C439   8   8   RTS
```

### 80:C43A

Install the pause direct page and dispatch the current phase.

```asm
; Source    M   X   Instruction       Interpretation
80:C43A   8   8   PHP
80:C43B   8   8   PHD
80:C43C   8   8   SEP #$30          ; Force byte A and byte indexes.
80:C43E   8   8   PEA $1EC8
80:C441   8   8   PLD               ; D becomes $1EC8 for the phase handler.
80:C442   8   8   LDX $01           ; The state already contains an even byte offset.
80:C444   8   8   JSR ($C44C,X)     ; Use the four program-bank words at $C44C.
80:C447   8   8   PLD               ; Recover the enclosing direct page.
80:C448   8   8   PLP               ; Restore the status saved on dispatcher entry.
```

### 80:C449

Join the common presentation path.

```asm
; Source    M   X   Instruction       Interpretation
80:C449   8   8   JMP $D585         ; The short jump is independent of the restored widths.
```

### 80:C454

Opening saves stage and effect-slot state before the first refresh.

```asm
; Source    M   X   Instruction       Interpretation
80:C454   8   8   REP #$30
80:C456  16  16   PHB
80:C457  16  16   LDX #$0300
80:C45A  16  16   LDY #$C000
80:C45D  16  16   LDA #$00FF
80:C460  16  16   MVN $00,$7F       ; Save $100 bytes from $00:0300 to $7F:C000.
80:C463  16  16   PLB
80:C464  16  16   STZ $21
80:C466  16  16   STZ $00B4
80:C469  16  16   STZ $00B6
80:C46C  16  16   STZ $00B8
80:C46F  16  16   STZ $00BA
80:C472  16  16   LDA $1E4D
80:C475  16  16   STA $05           ; Keep the prior camera X in the pause record.
80:C477  16  16   LDA $1E50
80:C47A  16  16   STA $08           ; Keep the prior camera Y.
80:C47C  16  16   STZ $1E4D         ; Zero camera X and Y for the absolute menu positions.
80:C47F  16  16   STZ $1E50
80:C482  16  16   SEP #$30          ; Restore byte widths.
80:C484   8   8   JSR $C96E
80:C487   8   8   JSR $C9AE
80:C48A   8   8   LDA #$04
80:C48C   8   8   STA $1F11
80:C48F   8   8   STA $1F12
80:C492   8   8   LDA #$06
80:C494   8   8   STA $1F10
80:C497   8   8   JSR $C590         ; Complete the page setup.
80:C49A   8   8   LDA $0BDB
80:C49D   8   8   LSR A
80:C49E   8   8   STA $0A           ; Use half the equipped offset as the cursor.
80:C4A0   8   8   INC $0AA1
80:C4A3   8   8   LDA #$01
80:C4A5   8   8   STA $0AA2
80:C4A8   8   8   LDA #$26
80:C4AA   8   8   STA $0AA3
80:C4AD   8   8   JSR $C786         ; Resolve the adjacent cursor table.
80:C4B0   8   8   LDA #$02
80:C4B2   8   8   STA $01           ; Next phase is fade-in.
80:C4B4   8   8   PHB
80:C4B5   8   8   REP #$30
80:C4B7  16  16   LDX #$1928        ; Source is $00:1928.
80:C4BA  16  16   LDY #$BB00        ; Destination is $7F:BB00.
80:C4BD  16  16   LDA #$009F
80:C4C0  16  16   MVN $00,$7F       ; MVN copies A + 1 = 160 bytes. This spans five $20-byte records, one more than $C8DB visits.
80:C4C3  16  16   SEP #$30
80:C4C5   8   8   PLB               ; Restore the original data bank after the move.
80:C4C6   8   8   LDY #$14
80:C4C8   8   8   JSL $808A7B
80:C4CC   8   8   STZ $1929         ; Clear +$01 at $1928.
80:C4CF   8   8   STZ $1949         ; Clear +$01 at $1948.
80:C4D2   8   8   STZ $1969         ; Clear +$01 at $1968.
80:C4D5   8   8   STZ $1989         ; Clear +$01 at $1988. These four writes leave the rest of the saved space untouched.
80:C4D8   8   8   JSR $C8DB         ; Call with M8, X8 and D = $1EC8. No return flag is tested.
80:C4DB   8   8   RTS
```

### 80:C786

The cursor directory begins immediately after the five family bytes.

```asm
; Source    M   X   Instruction       Interpretation
80:C786   8   8   LDA $0A
80:C788   8   8   ASL A             ; Double the cursor index for word entries.
80:C789   8   8   TAX
80:C78A   8   8   REP #$20
80:C78C  16   8   LDA $A03F,X       ; Read from $A03F + 2 times the cursor.
80:C78F  16   8   STA $0AA4         ; Store the word in the cursor record.
80:C792  16   8   SEP #$20
80:C794   8   8   LDA #$86
80:C796   8   8   STA $0AA6         ; Set its bank byte to $86. This agrees with interpreting the preceding family list in bank $86.
80:C799   8   8   STA $0AA7
80:C79C   8   8   RTS
```

### 80:8979

Fade-in loop finishes before the second overlay call.

```asm
; Source    M   X   Instruction       Interpretation
80:8979   8   8   SEP #$30
80:897B   8   8   LDA $B3
80:897D   8   8   CMP #$0F
80:897F   8   8   BEQ $80:8994      ; Exit when the brightness byte already equals 15.
80:8981   8   8   TYA
80:8982   8   8   ADC $B3           ; For a value below 15, CMP left carry clear so the increment here is exactly Y.
80:8984   8   8   AND #$7F
80:8986   8   8   CMP #$0F
80:8988   8   8   BCC $80:898C      ; Below 15, store the computed brightness.
80:898A   8   8   LDA #$0F          ; Clamp the ordinary rising sequence at 15.
80:898C   8   8   STA $B3
80:898E   8   8   TXA
80:898F   8   8   JSR $810C         ; Wait with A from X.
80:8992   8   8   BRA $80:8979      ; Loop here, without another $C8DB call between steps.
```

### 80:8994

Ramp complete.

```asm
; Source    M   X   Instruction       Interpretation
80:8994   8   8   RTS               ; Return to the fade caller.
```

### 80:C503

Select the close path.

```asm
; Source    M   X   Instruction       Interpretation
80:C503   8   8   LDY #$FF
80:C505   8   8   LDA #$FE
80:C507   8   8   JSL $80887F
80:C50B   8   8   LDA $21
80:C50D   8   8   BEQ $80:C51A      ; Zero requests the ordinary fade.
80:C50F   8   8   PHD
80:C510   8   8   PEA $0000
80:C513   8   8   PLD
80:C514   8   8   JSR $8995         ; Run the alternative fade with D zero.
80:C517   8   8   PLD
80:C518   8   8   BRA $80:C527      ; Continue to camera restoration.
```

### 80:C51A

Restore camera and close state without reinitializing the overlays.

```asm
; Source    M   X   Instruction       Interpretation
80:C51A   8   8   PHD
80:C51B   8   8   PEA $0000
80:C51E   8   8   PLD
80:C51F   8   8   LDX #$01
80:C521   8   8   LDY #$02
80:C523   8   8   JSR $899B         ; Run the ordinary fade.
80:C526   8   8   PLD
80:C527   8   8   REP #$20
80:C529  16   8   LDA $05
80:C52B  16   8   STA $1E4D         ; Restore the camera X used by the window test.
80:C52E  16   8   STA $00B4
80:C531  16   8   LDA $08
80:C533  16   8   STA $1E50         ; Restore camera Y.
80:C536  16   8   STA $00B6
80:C539  16   8   LDA $1E8D
80:C53C  16   8   STA $00B8
80:C53F  16   8   LDA $1E90
80:C542  16   8   STA $00BA
80:C545  16   8   SEP #$20
80:C547   8   8   LDA #$04
80:C549   8   8   STA $1F11
80:C54C   8   8   STA $1F12
80:C54F   8   8   PHD
80:C550   8   8   PEA $0000
80:C553   8   8   PLD
80:C554   8   8   JSR $D585         ; Use the common presentation service with D zero.
80:C557   8   8   PLD
80:C558   8   8   STZ $1F11
80:C55B   8   8   STZ $1F12
80:C55E   8   8   STZ $1F10
80:C561   8   8   JSR $C617         ; Restore the gameplay page.
80:C564   8   8   LDA $21
80:C566   8   8   ORA #$80
80:C568   8   8   STA $1F24
80:C56B   8   8   STZ $01           ; Clear both pause state selectors.
80:C56D   8   8   STZ $02
80:C56F   8   8   JSR $C99B         ; Begin restoring the saved context.
```

### 82:810B

Presentation list zero holds word addresses of records.

```asm
; Source    M   X   Instruction       Interpretation
82:810B   8   8   LDA $00E8
82:810E   8   8   CMP #$20          ; Capacity is 32 addresses.
82:8110   8   8   BCS $82:811F      ; A full list silently skips insertion after the $81 status write.
82:8112   8   8   ASL A             ; Double the count for a word offset.
82:8113   8   8   TAX
82:8114   8   8   REP #$20
82:8116  16   8   TDC               ; Read D as a word.
82:8117  16   8   STA $0960,X       ; Save the actual overlay slot address at $0960 + 2 times count.
82:811A  16   8   SEP #$20
82:811C   8   8   INC $00E8         ; Increment only after successful insertion.
82:811F   8   8   RTL               ; Return with byte A and indexes.
```

### 84:8F07

First visit selects a script through a banked directory.

```asm
; Source    M   X   Instruction       Interpretation
84:8F07   8   8   PHP
84:8F08   8   8   PHB
84:8F09   8   8   REP #$30
84:8F0B  16  16   STA $000E         ; Save the incoming A word in absolute scratch. Only its low byte is later used.
84:8F0E  16  16   LDA $16
84:8F10  16  16   AND #$00FF        ; Mask the family to one byte.
84:8F13  16  16   STA $000C
84:8F16  16  16   ASL A
84:8F17  16  16   CLC
84:8F18  16  16   ADC $000C         ; Compute three times family for the long pointer directory.
84:8F1B  16  16   TAX
84:8F1C  16  16   LDA $AFA000,X     ; Read the base word.
84:8F20  16  16   STA $14           ; Store the low word temporarily at +$14.
84:8F22  16  16   SEP #$20
84:8F24   8  16   LDA $AFA002,X     ; Read the corresponding bank byte separately.
84:8F28   8  16   PHA
84:8F29   8  16   PLB               ; Use that bank for the indirect word lookup.
84:8F2A   8  16   REP #$20
84:8F2C  16  16   LDA $000E
84:8F2F  16  16   AND #$00FF
84:8F32  16  16   ASL A             ; Double the masked script number. $22 becomes offset $44 and leaves carry clear.
84:8F33  16  16   TAY
84:8F34  16  16   LDA ($14),Y       ; Read a relative word from family base plus $44.
84:8F36  16  16   ADC $14
84:8F38  16  16   STA $14           ; Replace +$14 with the base plus the relative word.
84:8F3A  16  16   SEP #$30
84:8F3C   8   8   LDA ($14)
84:8F3E   8   8   STA $13           ; Load the first script timer.
84:8F40   8   8   LDY #$01
84:8F42   8   8   LDA ($14),Y
84:8F44   8   8   STA $0F           ; Copy initial flags.
84:8F46   8   8   INY
84:8F47   8   8   LDA ($14),Y
84:8F49   8   8   STA $17
84:8F4B   8   8   LDA #$80
84:8F4D   8   8   TSB $17           ; Set bit 7 in the state byte.
84:8F4F   8   8   PLB               ; Restore the caller's data bank.
84:8F50   8   8   PLP               ; Restore caller status.
```

### 84:8F51

Return to the first submission.

```asm
; Source    M   X   Instruction       Interpretation
84:8F51   8   8   RTL               ; The pause caller immediately enters $82:80B4.
```

### 80:C572

Restore all five saved records before returning to gameplay.

```asm
; Source    M   X   Instruction       Interpretation
80:C572   8   8   JSR $CA31
80:C575   8   8   JSR $CE3E         ; Apply close selection before the block move.
80:C578   8   8   LDA #$01
80:C57A   8   8   TSB $00A1
80:C57D   8   8   PHB               ; Preserve the permanent data bank.
80:C57E   8   8   REP #$30
80:C580  16  16   LDX #$BB00        ; Read the saved block from $7F:BB00.
80:C583  16  16   LDY #$1928        ; Destination is $00:1928.
80:C586  16  16   LDA #$009F
80:C589  16  16   MVN $7F,$00       ; Restore $A0 bytes through $00:19C7, including all four overlay records and an extra saved record.
80:C58C  16  16   SEP #$30
80:C58E   8   8   PLB               ; Restore the prior data bank.
80:C58F   8   8   RTS
```

### 80:801B

Normal data-bank setup.

```asm
; Source    M   X   Instruction       Interpretation
80:801B   8   8   LDA #$86
80:801D   8   8   PHA
80:801E   8   8   PLB               ; Install DBR $86. The pause table reads below assume this ordinary bank on entry.
```

### 80:D585

Common list consumption after the pause dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
80:D585   8   8   PHP
80:D586   8   8   PHB
80:D587   8   8   SEP #$20
80:D589   8   8   REP #$10          ; Widen indexes for record addresses.
80:D58B   8  16   JSR $D7E4
80:D58E   8  16   JSR $D90B
80:D591   8  16   JSR $DA24
80:D594   8  16   LDA #$8D
80:D596   8  16   PHA
80:D597   8  16   PLB               ; Temporarily install DBR $8D.
80:D598   8  16   JSR $D5F5         ; Process queued records including the list at $0960.
80:D59B   8  16   JSR $D681         ; Other armor records are handled by another pass.
80:D59E   8  16   JSR $D6B2
80:D5A1   8  16   JSR $D63B
80:D5A4   8  16   SEP #$30          ; Narrow both registers.
```

### 80:D5F5

The $0920 list precedes the pause records.

```asm
; Source    M   X   Instruction       Interpretation
80:D5F5   8  16   STZ $0E
80:D5F7   8  16   LDA #$00
80:D5F9   8  16   XBA
80:D5FA   8  16   LDA $0E
80:D5FC   8  16   CMP $E7
80:D5FE   8  16   BCS $80:D60C      ; When this earlier list is exhausted, restart the index at $D60C.
80:D600   8  16   ASL A
80:D601   8  16   TAY
80:D602   8  16   LDX $0920,Y
80:D605   8  16   JSR $D6BD         ; Pass its word record address in X.
80:D608   8  16   INC $0E
80:D60A   8  16   BRA $80:D5F7
```

### 80:D60C

Read the $0960 queue in insertion order with direct page zero.

```asm
; Source    M   X   Instruction       Interpretation
80:D60C   8  16   STZ $0E           ; Clear the low RAM iterator, distinct from an overlay's own +$0E.
80:D60E   8  16   LDA #$00
80:D610   8  16   XBA               ; Zero the high accumulator byte for transfer to word Y.
80:D611   8  16   LDA $0E
80:D613   8  16   CMP $E8
80:D615   8  16   BCS $80:D623      ; Advance to the next list only after all entries.
80:D617   8  16   ASL A
80:D618   8  16   TAY
80:D619   8  16   LDX $0960,Y       ; Read the next overlay address as a word.
80:D61C   8  16   JSR $D6BD         ; Pass this record address to the common consumer.
80:D61F   8  16   INC $0E           ; Increment the entry index by one.
80:D621   8  16   BRA $80:D60E
```

### 80:D6BD

Interpret a queued record at X.

```asm
; Source    M   X   Instruction       Interpretation
80:D6BD   8  16   LDA $11,X
80:D6BF   8  16   AND #$40          ; Separate the facing bit.
80:D6C1   8  16   STA $0B
80:D6C3   8  16   LDA $11,X
80:D6C5   8  16   AND #$3F
80:D6C7   8  16   STA $0F
80:D6C9   8  16   LDA $18,X
80:D6CB   8  16   STA $10           ; Use the overlay's cleared +$18.
80:D6CD   8  16   STZ $19
80:D6CF   8  16   LDA $19,X         ; Read its signed +$19 vertical offset. The overlay initializer does not explicitly reset it.
80:D6D1   8  16   BPL $80:D6D5
80:D6D3   8  16   DEC $19
80:D6D5   8  16   STA $18
80:D6D7   8  16   REP #$21
80:D6D9  16  16   LDA $08,X
80:D6DB  16  16   ADC $18           ; Apply this offset to the integer Y before subtracting the camera.
80:D6DD  16  16   SEC
80:D6DE  16  16   SBC $1E50
80:D6E1  16  16   STA $02
80:D6E3  16  16   LDA $05,X
80:D6E5  16  16   SEC
80:D6E6  16  16   SBC $1E4D
80:D6E9  16  16   STA $00           ; Keep camera-relative X.
80:D6EB  16  16   PHX
80:D6EC  16  16   LDA $16,X         ; Use the stored family from +$16. The submission selector at +$0B does not enter this lookup.
80:D6EE  16  16   AND #$00FF
80:D6F1  16  16   STA $14
80:D6F3  16  16   ASL A
80:D6F4  16  16   CLC
80:D6F5  16  16   ADC $14           ; Multiply the family byte by three for a separate lookup.
80:D6F7  16  16   TAX
80:D6F8  16  16   LDA $8D8000,X     ; Read the low address word for this specific family. The script aliases do not merge the families here.
80:D6FC  16  16   STA $1C
80:D6FE  16  16   LDA $8D8002,X     ; Read the bank byte via a second word load.
80:D702  16  16   STA $1E
80:D704  16  16   PLX
80:D705  16  16   LDA $17,X
80:D707  16  16   AND #$007F        ; Mask off bit 7 of the script state.
```

### 80:D5E2

Reset consumed presentation queues.

```asm
; Source    M   X   Instruction       Interpretation
80:D5E2   8  16   LDA $E4
80:D5E4   8  16   STA $E3
80:D5E6   8  16   REP #$20          ; Select word stores.
80:D5E8  16  16   STZ $E4
80:D5EA  16  16   STZ $E6
80:D5EC  16  16   STZ $E8           ; Clear the $E8 and $E9 lengths together. The old pointer words remain in memory.
80:D5EE  16  16   STZ $EA
80:D5F0  16  16   STZ $EB
80:D5F2  16  16   PLB               ; Restore DBR.
80:D5F3  16  16   PLP               ; Restore status.
```

### 80:D5F4

Return from common processing.

```asm
; Source    M   X   Instruction       Interpretation
80:D5F4   8   8   RTS               ; Byte mode shown for the pause path.
```

## Sources

- `docs/parity/native-code/x1/x1-pause-open.md`
- `docs/parity/native-code/x1/x1-sub-tanks.md`
- `docs/parity/native-code/x1/x1-service-819588.md`
- `tools/parity/extract_native_armor_pose_layers.py`
- `tools/parity/build_pause_menu_fixtures.py`
- `tools/parity/capture_pause_menu.py`
- `XSharp/Engine/NativePauseMenu.cs`
- `XSharpShared/Engine/Menus/X1PauseMenuRaster.cs`
- `XSharpShared/Graphics/Snes/SnesMenuPackage.cs`
- `XSharp.Tests/X1PauseMenuTests.cs`
- `XSharp.Tests/Fixtures/Profiles/x1-native-menu-views.json`
- `tools/PauseMenuExtractor/Program.cs`
- `tools/PauseMenuRasterProbe/Program.cs`

## Open questions

- GetNativePauseView in NativePauseMenu.cs assigns helmet 8, arms 4, body 2 and legs 1. The ROM and extract_native_armor_pose_layers.py use helmet 1, arms 2, body 4 and legs 8. X1PauseMenuRaster forwards the view mask to ArmorObjects, which uses it directly. Reversing the four native bits changes 12 of 16 mask numbers. Only 0, 6, 9 and 15 coincide. A helmet-only inventory selects mask 8 at the host boundary instead of native mask 1.
- The 72 checked-in X1 view fixtures include a case for every raw mask. The capture and package extractor preserve the mask in the case name. The fixture generator reads the low nibble of $1F99 and the raster test takes its view directly from a fixture. That path bypasses host inventory mapping. No live rendering, state transition or managed test was run here.
- The native helper skips missing optional records without clearing their latches. Changing the helmet bit while open changes base +$0B but leaves an initialized +$16 unchanged. No normal mid-menu acquisition is established. The downstream consumer reads +$19 even though this initializer does not set it. Its usual prior contents, list saturation during pause and resulting on-screen effects remain unverified.
