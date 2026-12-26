# X2 — Pause reserve label queue and cursor transitions

On X2 USA, $00:C96C appends two 14-byte inline records. X=0 selects the ordinary reserve label at $5211 and clears $5A11. X=2 swaps those word destinations. Only opening and transitions across the reserve section boundary request this pair. The active cursor and label use the new selection while the separate window path first publishes the previous buffer. These are static queue and control-flow findings.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low RAM | $00A5 | 1 | Exclusive byte end of the $0600 queue. Absolute under D=$1ED8, direct under D=0 in NMI. | `00:C96C`, `00:C9BC`, `08:827F`, `08:82C6`, `08:82CA` |
| Queue plus old cursor | +$00 | 1 | First control byte $80. | `00:C971`, `08:8290` |
| Queue plus old cursor | +$01 | 2 | First destination word. $5211 for X=0, $5A11 for X=2. | `00:C979`, `00:C97C`, `08:8296` |
| Queue plus old cursor | +$03 | 1 | First payload byte count $0A. | `00:C989`, `08:82A2` |
| Queue plus old cursor | +$04 | 10 | Five words assembled from the common source and high byte $28. | `00:C995`, `00:C99A`, `00:C99F`, `08:82AF` |
| Queue plus old cursor | +$0E | 1 | Second control byte $80. | `00:C974` |
| Queue plus old cursor | +$0F | 2 | Other destination. $5A11 for X=0, $5211 for X=2. | `00:C97F`, `00:C982` |
| Queue plus old cursor | +$11 | 1 | Second payload byte count $0A. | `00:C98C` |
| Queue plus old cursor | +$12 | 10 | Five zero words. | `00:C9B2`, `00:C9B8` |
| Bank $06 | $9D5E | 6 | Three destination words form two overlapping pairs. The outer two words are equal. | `00:C979`, `00:C97F` |
| Bank $06 | $9D64 | 6 | Five nonzero bytes and a zero terminator determine the first payload length. | `00:C995`, `00:C998` |
| Pause direct page $1ED8 | +$01 | 1 | Lifecycle 0 opening, 2 active, 4 closing. | `00:C0B8`, `00:C17A`, `00:C1B1` |
| Pause direct page $1ED8 | +$02 | 1 | Opening substate initially, then section 0 weapons, 2 tanks, 4 Exit. | `00:C0C8`, `00:C1B4`, `00:C22D`, `00:C280`, `00:C324` |
| Pause direct page $1ED8 | +$03 | 1 | Within tanks, offset 0 navigation or 2 transfer. | `00:C23A`, `00:C282`, `00:C2C8`, `00:C2FE` |
| Pause direct page $1ED8 | +$0A | 1 | Logical cursor in doubled units. Weapons $00 through $14, tanks $16 through $1C, Exit $1E. | `00:C11D`, `00:C22B`, `00:C26B`, `00:C27C`, `00:C295`, `00:C31B`, `00:C698` |
| Pause direct page $1ED8 | +$28 | 1 | Saved weapon offset before leaving the list. Reloaded from tanks or Exit. | `00:C0E1`, `00:C214`, `00:C225`, `00:C269`, `00:C308` |
| Pause direct page $1ED8 | +$2A | 1 | Two-tick transfer divider. | `00:C2C2`, `00:C2CB`, `00:C2D1` |
| Pause direct page $1ED8 | +$2B | 1 | Remaining transfer steps. Full tanks start at 28. | `00:C2BE`, `00:C2E5` |
| Pause direct page $1ED8 | +$2C | 1 | Unscaled source index for reserve consumption. | `00:C2B5`, `00:C2F0` |
| Pause direct page $1ED8 | +$2D | 1 | Full tank flag enables alternating energy decrements. | `00:C2AC`, `00:C2BB`, `00:C2E7` |
| Pause direct page $1ED8 | +$2E | 1 | Window buffer parity. The independent label helper never reads it. | `00:C123`, `00:C65C`, `00:C692` |
| Pause direct page $1ED8 | +$34 | 1 | Nonzero inhibits Start during transfer. | `00:C186`, `00:C2C4`, `00:C2FC` |
| Low RAM | $0A13 | 1 | Mapped high input byte. Bits 0..3 Right, Left, Down, Up. Bit 4 Start and bit 6 transfer. | `00:C18A`, `00:C1C1`, `00:C253`, `00:C301` |
| Low RAM | $1FB6 | 4 | Tank bytes. Sign means owned. Selection checks only sign, transfer uses low five bits and the gauge uses the low nibble clamped at 14. | `00:C20F`, `00:C28B`, `00:C2AE`, `00:C314`, `00:C9F6`, `00:C9FB` |
| Low RAM | $1FD1 | 1 | HP capacity. Number of gauge body words is floor(capacity/4). | `00:C2A7`, `00:CA91`, `00:CA99`, `00:CA9E` |
| Low RAM | $0952 | 13 | Published window bytes copied from the previous buffer before rebuilding the other buffer. Included in a later 80-byte NMI move. | `00:C666`, `00:C67C`, `08:831D`, `08:8326` |
| WRAM bank $7F | $C640 | 14 | First window scratch area. Overlapping word writes run from +12 down to zero. | `00:C663`, `00:C686`, `00:C6B9` |
| WRAM bank $7F | $C740 | 14 | Alternate window scratch area. The active parity chooses which old buffer to publish. | `00:C670`, `00:C679`, `00:C6B9` |
| NMI DMA channel zero | $4302 | 3 | Source address $00:0600 plus the offset just past a four-byte header. | `08:82AF`, `08:82B4`, `08:82B7` |
| NMI DMA channel zero | $4305 | 2 | Zero-extended byte length for each inline record. | `08:82A5`, `08:82A8` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:C219` | `6C C9` | `00` | `00:C96C` | `00:C218` | Weapon to reserve, X=2. |
| `00:C287` | `6C C9` | `00` | `00:C96C` | `00:C286` | Leaving reserves, X=0. |
| `00:C320` | `6C C9` | `00` | `00:C96C` | `00:C31F` | Exit to reserve, X=2. |
| `00:C465` | `6C C9` | `00` | `00:C96C` | `00:C464` | Page setup, X=0. |
| `00:C0C2` | `C8 C0` | `00` | `00:C0C8` | `00:C0BA` | Open. |
| `00:C0C4` | `83 C1` | `00` | `00:C183` | `00:C0BA` | Active. |
| `00:C0C6` | `31 C3` | `00` | `00:C331` | `00:C0BA` | Close. |
| `00:C1B9` | `BF C1` | `00` | `00:C1BF` | `00:C1B6` | Weapon input. |
| `00:C1BB` | `3A C2` | `00` | `00:C23A` | `00:C1B6` | Reserve input or transfer. |
| `00:C1BD` | `01 C3` | `00` | `00:C301` | `00:C1B6` | Exit input. |
| `00:C248` | `4C C2` | `00` | `00:C24C` | `00:C23C` | Tank navigation. |
| `00:C24A` | `CB C2` | `00` | `00:C2CB` | `00:C23C` | Transfer ticks. |
| `00:C240` | `79 CA` | `00` | `00:CA79` | `00:C23F` | Queue HP after reserve handling. |
| `00:C243` | `F4 C9` | `00` | `00:C9F4` | `00:C242` | Queue contiguous owned tank updates. |
| `00:C457` | `F4 C9` | `00` | `00:C9F4` | `00:C456` | Opening tank pass. |
| `00:C45D` | `79 CA` | `00` | `00:CA79` | `00:C45C` | Opening HP pass. |
| `00:C468` | `5F 81` | `00` | `00:815F` | `00:C467` | Scheduler yield after opening label. |
| `00:CA05` | `0E CA` | `00` | `00:CA0E` | `00:CA04` | Per-tank pair of records. |
| `00:C0CD` | `D1 C0` | `00` | `00:C0D1` | `00:C0CA` | Page setup. |
| `00:C0CF` | `6B C1` | `00` | `00:C16B` | `00:C0CA` | Second opening phase. |
| `00:C118` | `C0 C3` | `00` | `00:C3C0` | `00:C117` | Opening page setup. |
| `00:C184` | `EC C4` | `00` | `00:C4EC` | `00:C183` | Preserve widths across pre-input work. |
| `00:C238` | `5C C6` | `00` | `00:C65C` | `00:C237` | Weapon section window tail. |
| `00:C246` | `5C C6` | `00` | `00:C65C` | `00:C245` | Reserve section window tail. |
| `00:C32F` | `5C C6` | `00` | `00:C65C` | `00:C32E` | Exit window tail. |
| `00:C674` | `95 C6` | `00` | `00:C695` | `00:C673` | Prepare alternate window. |
| `00:C68A` | `95 C6` | `00` | `00:C695` | `00:C689` | Prepare the opposite parity window. |
| `08:8025` | `E0 22` | `7E` | `7E:22E0` | `08:8024` | NMI mode selection. |
| `08:82F2` | `F8 22` | `7E` | `7E:22F8` | `08:82EF` | Offset zero, gated display work. |
| `08:82F4` | `32 23` | `7E` | `7E:2332` | `08:82EF` | Offset two handler. |
| `08:82F6` | `3F 23` | `7E` | `7E:233F` | `08:82EF` | Offset four handler. |
| `08:830F` | `9D 21` | `7E` | `7E:219D` | `08:830E` | Inline and descriptor queue service. |
| `08:81A2` | `36 22` | `7E` | `7E:2236` | `08:81A1` | Bypass fixed fills. |
| `08:8237` | `90 25` | `7E` | `7E:2590` | `08:8236` | Read-only flag probe. |
| `08:82CD` | `08 24` | `7E` | `7E:2408` | `08:82CC` | Next queue after the short records. |
| `00:C45A` | `5F 81` | `00` | `00:815F` | `00:C459` | Yield between opening tank and HP updates. |
| `00:C460` | `5F 81` | `00` | `00:815F` | `00:C45F` | Yield between opening HP and label updates. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:C96C

Append two headers and the first payload with M8 X8 on entry.

```asm
; Source    M   X   Instruction       Interpretation
00:C96C   8   8   LDY $00A5         ; Absolute $00A5 is independent of the current direct page. Y is the byte offset from $0600.
00:C96F   8   8   LDA #$80
00:C971   8   8   STA $0600,Y
00:C974   8   8   STA $060E,Y       ; Second header starts exactly 14 bytes after the first.
00:C977   8   8   REP #$20
00:C979  16   8   LDA $9D5E,X       ; M16 X8. X=0 or 2 selects an overlapping pair of word destinations in DBR $06.
00:C97C  16   8   STA $0601,Y
00:C97F  16   8   LDA $9D60,X       ; Second word starts two bytes after the first. No index scaling here.
00:C982  16   8   STA $060F,Y
00:C985  16   8   SEP #$20
00:C987   8   8   LDA #$0A
00:C989   8   8   STA $0603,Y       ; Both payload lengths are ten bytes. Headers count separately.
00:C98C   8   8   STA $0611,Y
00:C98F   8   8   LDX #$00          ; Discard the mode and restart the source byte index at zero.
00:C991   8   8   INY
00:C992   8   8   INY
00:C993   8   8   INY
00:C994   8   8   INY
00:C995   8   8   LDA $9D64,X       ; Five nonzero source bytes precede the zero terminator. The payload uses the same source for both modes.
00:C998   8   8   BEQ $00:C9A7      ; The terminator is tested, never copied.
00:C99A   8   8   STA $0600,Y
00:C99D   8   8   LDA #$28
00:C99F   8   8   STA $0601,Y       ; Every low byte is paired with the same high byte $28.
00:C9A2   8   8   INX
00:C9A3   8   8   INY
00:C9A4   8   8   INY
00:C9A5   8   8   BRA $00:C995      ; Advance X once and Y twice per output word.
```

### 00:C9A7

Skip the second header and fill its payload.

```asm
; Source    M   X   Instruction       Interpretation
00:C9A7   8   8   INY               ; Y is now original cursor plus $0E. Skip four header bytes.
00:C9A8   8   8   INY
00:C9A9   8   8   INY
00:C9AA   8   8   INY
00:C9AB   8   8   LDX #$04          ; Count down 4 through 0 inclusive.
00:C9AD   8   8   REP #$20
00:C9AF  16   8   LDA #$0000
00:C9B2  16   8   STA $0600,Y       ; Word stores clear the second destination payload.
00:C9B5  16   8   INY
00:C9B6  16   8   INY
00:C9B7  16   8   DEX
00:C9B8  16   8   BPL $00:C9B2      ; Final DEX sets X=$FF, N=1 and Z=0.
00:C9BA  16   8   SEP #$20
00:C9BC   8   8   STY $00A5         ; Publish Y=(old+$1C) modulo 256 after completing both record writes.
00:C9BF   8   8   RTS               ; M8 X8, A and B zero, C and V unchanged. No success code.
```

### 00:C0B0

Set widths and pause direct page.

```asm
; Source    M   X   Instruction       Interpretation
00:C0B0   8   8   PHP
00:C0B1   8   8   PHD
00:C0B2   8   8   SEP #$30          ; SEP #$30 fixes A, X and Y to bytes.
00:C0B4   8   8   PEA $1ED8
00:C0B7   8   8   PLD               ; Use D=$1ED8 for the selected handler.
00:C0B8   8   8   LDX $01
00:C0BA   8   8   JSR ($C0C2,X)     ; Even lifecycle offsets choose opening, active or closing. Restore caller flags after dispatch.
00:C0BD   8   8   PLD
00:C0BE   8   8   PLP
```

### 00:C183

Active pause checks Start before movement.

```asm
; Source    M   X   Instruction       Interpretation
00:C183   8   8   JSR $C4EC
00:C186   8   8   LDA $34
00:C188   8   8   BNE $00:C1B4      ; Nonzero transfer lock skips Start and dispatches the current section.
00:C18A   8   8   LDA $0A13
00:C18D   8   8   BIT #$10
00:C18F   8   8   BEQ $00:C1B4      ; No Start also routes to section logic.
00:C191   8   8   LDA $02
00:C193   8   8   CMP #$04
00:C195   8   8   BNE $00:C1AF      ; Only Exit needs the permission check.
00:C197   8   8   JSR $C622
00:C19A   8   8   BEQ $00:C1B3      ; Denied Exit stops here.
00:C19C   8   8   INC $27
00:C19E   8   8   LDA #$1D
00:C1A0   8   8   JSL $008549
00:C1A4   8   8   PHD
00:C1A5   8   8   PEA $0000
00:C1A8   8   8   PLD
00:C1A9   8   8   LDA #$3C
00:C1AB   8   8   JSR $816B
00:C1AE   8   8   PLD
00:C1AF   8   8   LDA #$04
00:C1B1   8   8   STA $01           ; Close goes to phase 4 without switching the reserve label.
00:C1B3   8   8   RTS
```

### 00:C1B4

Active section jump table.

```asm
; Source    M   X   Instruction       Interpretation
00:C1B4   8   8   LDX $02
00:C1B6   8   8   JMP ($C1B9,X)     ; Index by section +$02. Logical cursor +$0A selects within a section.
```

### 00:C1BF

Weapon list input before the reserve request.

```asm
; Source    M   X   Instruction       Interpretation
00:C1BF   8   8   LDX $0A
00:C1C1   8   8   LDA $0A13
00:C1C4   8   8   BIT #$04
00:C1C6   8   8   BEQ $00:C1DF      ; Only when Down is absent does Up get tested.
00:C1C8   8   8   INX
00:C1C9   8   8   INX
00:C1CA   8   8   CPX #$16
00:C1CC   8   8   BNE $00:C1D0
00:C1CE   8   8   LDX #$00
00:C1D0   8   8   CPX $0A
00:C1D2   8   8   BEQ $00:C237      ; A full cycle with no change goes directly to the common tail.
00:C1D4   8   8   CPX #$00
00:C1D6   8   8   BEQ $00:C1F6
00:C1D8   8   8   BIT $1FB9,X
00:C1DB   8   8   BVS $00:C1F6
00:C1DD   8   8   BRA $00:C1C8      ; Skip locked weapons.
```

### 00:C1DF

Second vertical direction.

```asm
; Source    M   X   Instruction       Interpretation
00:C1DF   8   8   BIT #$08
00:C1E1   8   8   BEQ $00:C20B      ; Horizontal navigation follows only if Up is absent.
00:C1E3   8   8   DEX
00:C1E4   8   8   DEX
00:C1E5   8   8   BPL $00:C1E9
00:C1E7   8   8   LDX #$14
00:C1E9   8   8   CPX $0A
00:C1EB   8   8   BEQ $00:C237
00:C1ED   8   8   CPX #$00
00:C1EF   8   8   BEQ $00:C1F6
00:C1F1   8   8   BIT $1FB9,X
00:C1F4   8   8   BVC $00:C1E3      ; Continue reverse search on a locked entry.
```

### 00:C1F6

Successful weapon step.

```asm
; Source    M   X   Instruction       Interpretation
00:C1F6   8   8   STX $0A
00:C1F8   8   8   TXA
00:C1F9   8   8   REP #$30
00:C1FB  16  16   AND #$00FF
00:C1FE  16  16   CLC
00:C1FF  16  16   ADC #$0100
00:C202  16  16   TAY
00:C203  16  16   JSL $018011       ; Pass the preview index in Y16.
00:C207  16  16   SEP #$30          ; Restore A8 X8. This path keeps the ordinary label.
00:C209   8   8   BRA $00:C231
```

### 00:C20B

Enter reserves from weapons.

```asm
; Source    M   X   Instruction       Interpretation
00:C20B   8   8   BIT #$01
00:C20D   8   8   BEQ $00:C221      ; Test Right before Left.
00:C20F   8   8   LDA $1FB6
00:C212   8   8   BPL $00:C225      ; Missing tank zero routes to Exit, omitting the helper.
00:C214   8   8   STX $28           ; Save weapon cursor before the helper destroys X.
00:C216   8   8   LDX #$02
00:C218   8   8   JSR $C96C         ; X=2 requests the reserve destination. Cursor and section still have their old values.
00:C21B   8   8   LDX #$16          ; Reload cursor $16 and section 2 unconditionally.
00:C21D   8   8   LDA #$02
00:C21F   8   8   BRA $00:C22B
```

### 00:C221

Enter Exit or commit the reserve request.

```asm
; Source    M   X   Instruction       Interpretation
00:C221   8   8   BIT #$02
00:C223   8   8   BEQ $00:C237      ; No horizontal move skips all cursor updates.
00:C225   8   8   STX $28           ; Left or missing tank zero selects Exit directly.
00:C227   8   8   LDX #$1E
00:C229   8   8   LDA #$04
00:C22B   8   8   STX $0A           ; Publish the new cursor and section and reset substate.
00:C22D   8   8   STA $02
00:C22F   8   8   STZ $03
00:C231   8   8   LDA #$1C
00:C233   8   8   JSL $008549
00:C237   8   8   JMP $C65C         ; Continue with common window update.
```

### 00:C23A

Reserve outer dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:C23A   8   8   LDX $03
00:C23C   8   8   JSR ($C248,X)     ; Call navigation or transfer by +$03.
00:C23F   8   8   JSR $CA79         ; Append HP then tank updates even on a just-completed departure.
00:C242   8   8   JSR $C9F4
00:C245   8   8   JMP $C65C         ; Use the final logical cursor for the common window path.
```

### 00:C24C

Convert native cursor to tank index.

```asm
; Source    M   X   Instruction       Interpretation
00:C24C   8   8   LDA $0A
00:C24E   8   8   SEC
00:C24F   8   8   SBC #$16
00:C251   8   8   LSR A             ; Subtract $16 from the cursor and divide by two.
00:C252   8   8   TAX
00:C253   8   8   LDA $0A13
00:C256   8   8   BIT #$0C
00:C258   8   8   BEQ $00:C260      ; Either vertical direction toggles the row and wins over horizontal movement.
00:C25A   8   8   TXA
00:C25B   8   8   EOR #$02
00:C25D   8   8   TAX
00:C25E   8   8   BRA $00:C28B      ; Check target ownership before committing.
```

### 00:C260

Left in the tank grid.

```asm
; Source    M   X   Instruction       Interpretation
00:C260   8   8   BIT #$02
00:C262   8   8   BEQ $00:C271      ; Left wins over Right.
00:C264   8   8   DEX
00:C265   8   8   TXA
00:C266   8   8   LSR A
00:C267   8   8   BCC $00:C28B      ; Even decremented index stays in the grid if owned. Odd wraps to the saved weapon.
00:C269   8   8   LDA $28
00:C26B   8   8   STA $0A
00:C26D   8   8   LDA #$00
00:C26F   8   8   BRA $00:C280      ; Join the ordinary label path with section 0.
```

### 00:C271

Right in the tank grid or commit either departure.

```asm
; Source    M   X   Instruction       Interpretation
00:C271   8   8   BIT #$01
00:C273   8   8   BEQ $00:C29E      ; No direction reaches the independent transfer gate.
00:C275   8   8   INX
00:C276   8   8   TXA
00:C277   8   8   LSR A
00:C278   8   8   BCS $00:C28B      ; Odd incremented index stays in the grid if owned.
00:C27A   8   8   LDA #$1E          ; Off the right edge or unowned target selects Exit.
00:C27C   8   8   STA $0A
00:C27E   8   8   LDA #$04
00:C280   8   8   STA $02           ; After cursor update commit section and reset substate.
00:C282   8   8   STZ $03
00:C284   8   8   LDX #$00
00:C286   8   8   JSR $C96C         ; X=0 switches back to ordinary. No result test.
00:C289   8   8   BRA $00:C297
```

### 00:C28B

Accept owned tank or route to Exit.

```asm
; Source    M   X   Instruction       Interpretation
00:C28B   8   8   LDA $1FB6,X
00:C28E   8   8   BPL $00:C27A      ; Test sign alone. Empty owned tanks still keep the reserve label.
00:C290   8   8   TXA
00:C291   8   8   ASL A
00:C292   8   8   CLC
00:C293   8   8   ADC #$16
00:C295   8   8   STA $0A           ; Store the new cursor without another label call.
00:C297   8   8   LDA #$1C
00:C299   8   8   JSL $008549       ; Common movement request also handles the ordinary-label return.
00:C29D   8   8   RTS
```

### 00:C29E

No direction and possible transfer.

```asm
; Source    M   X   Instruction       Interpretation
00:C29E   8   8   BIT #$40
00:C2A0   8   8   BEQ $00:C2CA      ; Require the transfer input.
00:C2A2   8   8   LDA $09FF
00:C2A5   8   8   AND #$7F
00:C2A7   8   8   CMP $1FD1
00:C2AA   8   8   BEQ $00:C2CA      ; Reject full health.
00:C2AC   8   8   STZ $2D
00:C2AE   8   8   LDA $1FB6,X
00:C2B1   8   8   AND #$1F
00:C2B3   8   8   BEQ $00:C2CA      ; Require a nonzero reserve amount.
00:C2B5   8   8   STX $2C
00:C2B7   8   8   CMP #$0E
00:C2B9   8   8   BNE $00:C2BE
00:C2BB   8   8   INC $2D
00:C2BD   8   8   ASL A             ; Exactly fourteen units prepare 28 steps.
00:C2BE   8   8   STA $2B
00:C2C0   8   8   LDA #$02
00:C2C2   8   8   STA $2A
00:C2C4   8   8   STA $34
00:C2C6   8   8   LDA #$02
00:C2C8   8   8   STA $03           ; Transfer remains in section 2. No label update.
00:C2CA   8   8   RTS
```

### 00:C301

Right from Exit.

```asm
; Source    M   X   Instruction       Interpretation
00:C301   8   8   LDA $0A13
00:C304   8   8   BIT #$01
00:C306   8   8   BEQ $00:C310      ; Right wins. Only its absence allows Left.
00:C308   8   8   LDA $28
00:C30A   8   8   STA $0A
00:C30C   8   8   LDA #$00
00:C30E   8   8   BRA $00:C324      ; Return to the saved weapon without changing the ordinary label.
```

### 00:C310

Left from Exit.

```asm
; Source    M   X   Instruction       Interpretation
00:C310   8   8   BIT #$02
00:C312   8   8   BEQ $00:C32E
00:C314   8   8   LDA $1FB6
00:C317   8   8   BPL $00:C308      ; If tank zero is missing use the rightward return path.
00:C319   8   8   LDA #$16
00:C31B   8   8   STA $0A           ; The logical cursor is set before the label call here.
00:C31D   8   8   LDX #$02
00:C31F   8   8   JSR $C96C         ; X=2. The section changes only after return.
00:C322   8   8   LDA #$02          ; Ignore result and reload section 2.
00:C324   8   8   STA $02
00:C326   8   8   STZ $03
00:C328   8   8   LDA #$1C
00:C32A   8   8   JSL $008549
00:C32E   8   8   JMP $C65C
```

### 00:C3C0

Opening temporarily uses direct page zero.

```asm
; Source    M   X   Instruction       Interpretation
00:C3C0   8   8   PHB
00:C3C1   8   8   PHD
00:C3C2   8   8   PHP
00:C3C3   8   8   REP #$20
00:C3C5  16   8   LDA #$0000
00:C3C8  16   8   TCD               ; D=$0000 only during page setup. The queue cursor always uses absolute addressing.
00:C3C9  16   8   SEP #$20
00:C3CB   8   8   LDA #$80
00:C3CD   8   8   STA $2100
00:C3D0   8   8   STA $B4
00:C3D2   8   8   JSR $CB05
00:C3D5   8   8   LDA #$03
00:C3D7   8   8   TSB $00A3
00:C3DA   8   8   STZ $B4
```

### 00:C435

Opening finishes setup with an ordinary label.

```asm
; Source    M   X   Instruction       Interpretation
00:C435   8   8   SEP #$30          ; Both widths byte-sized after the preview request.
00:C437   8   8   JSR $815F
00:C43A   8   8   LDA #$80
00:C43C   8   8   STA $2100
00:C43F   8   8   JSL $08E484
00:C443   8   8   STZ $420C
00:C446   8   8   JSR $C838
00:C449   8   8   JSR $C8C8
00:C44C   8   8   JSR $C9C0
00:C44F   8   8   JSR $C8E7
00:C452   8   8   JSL $08E47B
00:C456   8   8   JSR $C9F4         ; Populate tank data before the HP pass.
00:C459   8   8   JSR $815F
00:C45C   8   8   JSR $CA79
00:C45F   8   8   JSR $815F         ; Yield before setting the label mode.
00:C462   8   8   LDX #$00
00:C464   8   8   JSR $C96C         ; X=0 regardless of owned tank count.
00:C467   8   8   JSR $815F         ; Yield once more. No test of the helper result.
00:C46A   8   8   PLP               ; Restore saved flags.
```

### 00:C46B

Restore opening context.

```asm
; Source    M   X   Instruction       Interpretation
00:C46B   8   8   PLD               ; Recover the pause direct page and data bank.
00:C46C   8   8   PLB
00:C46D   8   8   RTS
```

### 00:C2CB

Reserve transfer retains label mode.

```asm
; Source    M   X   Instruction       Interpretation
00:C2CB   8   8   DEC $2A
00:C2CD   8   8   BNE $00:C300      ; Only every second visit performs a step.
00:C2CF   8   8   LDA #$02
00:C2D1   8   8   STA $2A
00:C2D3   8   8   LDA #$15
00:C2D5   8   8   JSL $008549
00:C2D9   8   8   LDA $09FF
00:C2DC   8   8   CMP $1FD1
00:C2DF   8   8   BEQ $00:C2E5      ; At full HP skip the increment and continue counting down.
00:C2E1   8   8   INC A
00:C2E2   8   8   STA $09FF
00:C2E5   8   8   DEC $2B
00:C2E7   8   8   LDA $2D
00:C2E9   8   8   BEQ $00:C2F0
00:C2EB   8   8   LDA $2B
00:C2ED   8   8   LSR A
00:C2EE   8   8   BCC $00:C2F5      ; For the full-tank path, an even remaining count skips the energy decrement.
00:C2F0   8   8   LDX $2C
00:C2F2   8   8   DEC $1FB6,X
00:C2F5   8   8   LDA $2B
00:C2F7   8   8   BNE $00:C300
00:C2F9   8   8   JSR $C5DA         ; Repack on completion, then clear lock and substate. The outer reserve path still appends gauges.
00:C2FC   8   8   STZ $34
00:C2FE   8   8   STZ $03
00:C300   8   8   RTS
```

### 00:C9F4

Queue tank records up to the first ownership gap.

```asm
; Source    M   X   Instruction       Interpretation
00:C9F4   8   8   LDX #$00
00:C9F6   8   8   LDA $1FB6,X
00:C9F9   8   8   BPL $00:CA0D      ; An unowned slot terminates the scan even if later slots are owned.
00:C9FB   8   8   AND #$0F
00:C9FD   8   8   CMP #$0F
00:C9FF   8   8   BCC $00:CA03      ; Clamp low nibble 15 to 14.
00:CA01   8   8   LDA #$0E
00:CA03   8   8   PHX
00:CA04   8   8   JSR $CA0E         ; Save the tank index across the two-record producer.
00:CA07   8   8   PLX
00:CA08   8   8   INX
00:CA09   8   8   CPX #$04
00:CA0B   8   8   BNE $00:C9F6      ; At most four calls.
00:CA0D   8   8   RTS
```

### 00:CA0E

Two short inline packets per owned tank.

```asm
; Source    M   X   Instruction       Interpretation
00:CA0E   8   8   STA $0000
00:CA11   8   8   TXA
00:CA12   8   8   ASL A
00:CA13   8   8   TAX               ; Double slot index for the destination word.
00:CA14   8   8   LDY $00A5         ; Continue at the shared cursor, after any HP or label packet.
00:CA17   8   8   LDA #$80
00:CA19   8   8   STA $0600,Y
00:CA1C   8   8   STA $0608,Y
00:CA1F   8   8   REP #$20
00:CA21  16   8   LDA $9C7E,X
00:CA24  16   8   STA $0601,Y
00:CA27  16   8   CLC
00:CA28  16   8   ADC #$0020        ; Lower destination is $20 words later.
00:CA2B  16   8   STA $0609,Y
00:CA2E  16   8   SEP #$20
00:CA30   8   8   LDA #$04
00:CA32   8   8   STA $0603,Y       ; Each payload has four bytes.
00:CA35   8   8   STA $060B,Y
00:CA38   8   8   LDA #$2C
00:CA3A   8   8   STA $0605,Y
00:CA3D   8   8   STA $060D,Y
00:CA40   8   8   LDA #$6C
00:CA42   8   8   STA $0607,Y
00:CA45   8   8   STA $060F,Y
00:CA48   8   8   LDA $0000
00:CA4B   8   8   CMP #$06
00:CA4D   8   8   BCC $00:CA53      ; The lower amount saturates at six units.
00:CA4F   8   8   LDA #$26
00:CA51   8   8   BRA $00:CA56
```

### 00:CA53

Split the amount at six.

```asm
; Source    M   X   Instruction       Interpretation
00:CA53   8   8   CLC
00:CA54   8   8   ADC #$20
00:CA56   8   8   STA $060C,Y       ; Store the same lower value twice.
00:CA59   8   8   STA $060E,Y
00:CA5C   8   8   LDA $0000
00:CA5F   8   8   SEC
00:CA60   8   8   SBC #$06
00:CA62   8   8   BMI $00:CA69      ; Negative remaining amount goes to the empty upper value.
00:CA64   8   8   CLC
00:CA65   8   8   ADC #$27
00:CA67   8   8   BRA $00:CA6B
```

### 00:CA69

Finish tank packets.

```asm
; Source    M   X   Instruction       Interpretation
00:CA69   8   8   LDA #$27
00:CA6B   8   8   STA $0604,Y       ; Write upper value to both columns.
00:CA6E   8   8   STA $0606,Y
00:CA71   8   8   TYA
00:CA72   8   8   CLC
00:CA73   8   8   ADC #$10
00:CA75   8   8   STA $00A5         ; Advance shared cursor by two eight-byte records.
00:CA78   8   8   RTS
```

### 00:CA79

HP record starts at the same cursor.

```asm
; Source    M   X   Instruction       Interpretation
00:CA79   8   8   LDX $00A5
00:CA7C   8   8   LDA #$80
00:CA7E   8   8   STA $0600,X
00:CA81   8   8   REP #$20
00:CA83  16   8   LDA #$5912
00:CA86  16   8   STA $0601,X       ; Destination $5912.
00:CA89  16   8   LDA #$2810
00:CA8C  16   8   STA $0604,X
00:CA8F  16   8   SEP #$20
00:CA91   8   8   LDA $1FD1
00:CA94   8   8   AND #$02
00:CA96   8   8   STA $0000
00:CA99   8   8   LDA $1FD1
00:CA9C   8   8   LSR A
00:CA9D   8   8   LSR A
00:CA9E   8   8   STA $0002         ; Body word count q = capacity >> 2.
00:CAA1   8   8   ASL A
00:CAA2   8   8   CLC
00:CAA3   8   8   ADC #$04
00:CAA5   8   8   STA $0603,X       ; Payload length 2*q + 4 covers both end words.
00:CAA8   8   8   INX
00:CAA9   8   8   INX
00:CAAA   8   8   INX
00:CAAB   8   8   INX
00:CAAC   8   8   INX
00:CAAD   8   8   INX
00:CAAE   8   8   LDA $09FF
00:CAB1   8   8   STA $0004
00:CAB4   8   8   LDA $0004
00:CAB7   8   8   BEQ $00:CAC5      ; Zero health selects empty body.
00:CAB9   8   8   CMP #$04
00:CABB   8   8   BCS $00:CAC9      ; At least four units selects a full group.
00:CABD   8   8   STZ $0004
00:CAC0   8   8   CLC
00:CAC1   8   8   ADC #$11
00:CAC3   8   8   BRA $00:CAD1
```

### 00:CAC5

Empty HP group.

```asm
; Source    M   X   Instruction       Interpretation
00:CAC5   8   8   LDA #$11
00:CAC7   8   8   BRA $00:CAD1      ; No units consumed.
```

### 00:CAC9

Full group and loop control.

```asm
; Source    M   X   Instruction       Interpretation
00:CAC9   8   8   SEC
00:CACA   8   8   SBC #$04
00:CACC   8   8   STA $0004         ; Remove four units from remaining HP.
00:CACF   8   8   LDA #$15
00:CAD1   8   8   STA $0600,X
00:CAD4   8   8   LDA #$28
00:CAD6   8   8   STA $0601,X
00:CAD9   8   8   INX
00:CADA   8   8   INX
00:CADB   8   8   DEC $0002
00:CADE   8   8   BNE $00:CAB4      ; Write q body words for normal positive capacity groups.
00:CAE0   8   8   LDA $0000
00:CAE3   8   8   BNE $00:CAF1      ; Capacity bit 1 selects the final word rule.
00:CAE5   8   8   LDA #$16
00:CAE7   8   8   STA $0600,X
00:CAEA   8   8   LDA #$28
00:CAEC   8   8   STA $0601,X
00:CAEF   8   8   BRA $00:CAFF
```

### 00:CAF1

Finish HP packet.

```asm
; Source    M   X   Instruction       Interpretation
00:CAF1   8   8   LDA #$17
00:CAF3   8   8   CLC
00:CAF4   8   8   ADC $0004
00:CAF7   8   8   STA $0600,X
00:CAFA   8   8   LDA #$28
00:CAFC   8   8   STA $0601,X
00:CAFF   8   8   INX
00:CB00   8   8   INX
00:CB01   8   8   STX $00A5         ; End cursor advances by 8 + 2*q bytes including the header.
00:CB04   8   8   RTS
```

### 00:C65C

Common window update, first parity.

```asm
; Source    M   X   Instruction       Interpretation
00:C65C   8   8   LDA $2E           ; The reserve label queue has already been written when a transition calls the helper.
00:C65E   8   8   REP #$30
00:C660  16  16   BNE $00:C678
00:C662  16  16   PHB
00:C663  16  16   LDX #$C640
00:C666  16  16   LDY #$0952
00:C669  16  16   LDA #$000C
00:C66C  16  16   MVN $7F,$00       ; Copy thirteen bytes from old $7F:C640 to $00:0952.
00:C66F  16  16   PLB
00:C670  16  16   LDA #$C740
00:C673  16  16   JSR $C695         ; Build the other buffer from the new cursor.
00:C676  16  16   BRA $00:C68C
```

### 00:C678

Common window update, other parity and return.

```asm
; Source    M   X   Instruction       Interpretation
00:C678  16  16   PHB
00:C679  16  16   LDX #$C740
00:C67C  16  16   LDY #$0952
00:C67F  16  16   LDA #$000C
00:C682  16  16   MVN $7F,$00       ; This parity copies from $7F:C740 instead.
00:C685  16  16   PLB
00:C686  16  16   LDA #$C640
00:C689  16  16   JSR $C695         ; Build $7F:C640.
00:C68C  16  16   SEP #$30
00:C68E   8   8   LDA $2E
00:C690   8   8   EOR #$01
00:C692   8   8   STA $2E           ; Toggle the selector for the next visit.
00:C694   8   8   RTS
```

### 00:C695

Prepare the next window from the logical cursor.

```asm
; Source    M   X   Instruction       Interpretation
00:C695  16  16   STA $0014
00:C698  16  16   LDA $0A           ; Use even cursor +$0A to index the word table at DBR:$9BAB.
00:C69A  16  16   AND #$00FF
00:C69D  16  16   STA $0000
00:C6A0  16  16   PHD
00:C6A1  16  16   LDA #$0000
00:C6A4  16  16   TCD
00:C6A5  16  16   LDX $00
00:C6A7  16  16   LDA $9BAB,X       ; Read window pointer after changing D to zero.
00:C6AA  16  16   STA $10
00:C6AC  16  16   LDA #$007F
00:C6AF  16  16   AND #$00FF
00:C6B2  16  16   STA $16
00:C6B4  16  16   LDY #$000C
00:C6B7  16  16   LDA ($10),Y
00:C6B9  16  16   STA [$14],Y       ; Thirteen overlapping 16-bit writes with Y=$0C down to zero build fourteen distinct bytes. The earlier block move publishes thirteen bytes.
00:C6BB  16  16   DEY
00:C6BC  16  16   BPL $00:C6B7
00:C6BE  16  16   PLD               ; Restore pause direct page.
00:C6BF  16  16   RTS
```

### 08:827F

NMI short-queue consumer at runtime $7E:227F.

Executed from `7E:227F` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:827F  7E:227F   8   8   LDA $A5
08:8281  7E:2281   8   8   BEQ $08:82CC      ; An empty end cursor bypasses the queue. D is zero here.
08:8283  7E:2283   8   8   LDA #$01
08:8285  7E:2285   8   8   STA $4300         ; DMA mode 1, target pair begins at $2118.
08:8288  7E:2288   8   8   LDA #$18
08:828A  7E:228A   8   8   STA $4301
08:828D  7E:228D   8   8   CLC               ; Initial carry clear. Subsequent valid CPX below the cursor also clears carry.
08:828E  7E:228E   8   8   LDX #$00
08:8290  7E:2290   8   8   LDA $0600,X
08:8293  7E:2293   8   8   STA $2115         ; Write packet control to $2115.
08:8296  7E:2296   8   8   LDA $0601,X
08:8299  7E:2299   8   8   STA $2116         ; Write destination low and high to $2116 and $2117.
08:829C  7E:229C   8   8   LDA $0602,X
08:829F  7E:229F   8   8   STA $2117
08:82A2  7E:22A2   8   8   LDA $0603,X
08:82A5  7E:22A5   8   8   STA $4305         ; Transfer length is the fourth byte with zero high byte.
08:82A8  7E:22A8   8   8   STZ $4306
08:82AB  7E:22AB   8   8   INX
08:82AC  7E:22AC   8   8   INX
08:82AD  7E:22AD   8   8   INX
08:82AE  7E:22AE   8   8   INX
08:82AF  7E:22AF   8   8   STX $4302         ; X now addresses the payload. Source is $00:0600+X.
08:82B2  7E:22B2   8   8   LDA #$06
08:82B4  7E:22B4   8   8   STA $4303
08:82B7  7E:22B7   8   8   STZ $4304
08:82BA  7E:22BA   8   8   LDA #$01
08:82BC  7E:22BC   8   8   STA $420B         ; Launch channel zero for this packet.
08:82BF  7E:22BF   8   8   TXA
08:82C0  7E:22C0   8   8   ADC $05FF,X       ; Add preceding length to the payload offset. The label advances by $0E twice.
08:82C3  7E:22C3   8   8   BCS $08:82C3      ; An addition carry takes a self-branch. Valid queue offsets remain below $100.
08:82C5  7E:22C5   8   8   TAX
08:82C6  7E:22C6   8   8   CPX $A5
08:82C8  7E:22C8   8   8   BNE $08:8290      ; Repeat until equal to the published end cursor.
08:82CA  7E:22CA   8   8   STZ $A5           ; Reset the short queue length.
08:82CC  7E:22CC   8   8   JMP $2408         ; The short jump runs in bank $7E and reaches $7E:2408, source $08:8408.
```

### 00:801A

Startup establishes the RAM copy and normal data bank.

```asm
; Source    M   X   Instruction       Interpretation
00:801A   8   8   LDA #$08
00:801C   8   8   PHA
00:801D   8   8   PLB               ; Read copy source under DBR $08.
00:801E   8   8   REP #$30
00:8020  16  16   LDA #$85DD
00:8023  16  16   SEC
00:8024  16  16   SBC #$8000
00:8027  16  16   AND #$FFFE
00:802A  16  16   TAX
00:802B  16  16   LDA $8000,X
00:802E  16  16   STA $7E2000,X     ; Copy $08:8000..85DD to $7E:2000..25DD backwards by words.
00:8032  16  16   DEX
00:8033  16  16   DEX
00:8034  16  16   BPL $00:802B
00:8036  16  16   SEP #$30
00:8038   8   8   LDA #$06
00:803A   8   8   PHA
00:803B   8   8   PLB               ; Establish DBR $06 for ordinary subsequent absolute ROM accesses.
00:803C   8   8   LDX #$0B
00:803E   8   8   LDA $8075,X
00:8041   8   8   STA $1FEF,X       ; Install the NMI trampoline from $06:8075 into low RAM starting at $1FEF.
00:8044   8   8   DEX
00:8045   8   8   BPL $00:803E
```

### 00:C0C8

Opening substate selector.

```asm
; Source    M   X   Instruction       Interpretation
00:C0C8   8   8   LDX $02
00:C0CA   8   8   JMP ($C0CD,X)     ; The first opening substate prepares the default label.
```

### 00:C0D1

Preserve the old page before setup.

```asm
; Source    M   X   Instruction       Interpretation
00:C0D1   8   8   REP #$30
00:C0D3  16  16   PHB
00:C0D4  16  16   LDX #$0300
00:C0D7  16  16   LDY #$BC00
00:C0DA  16  16   LDA #$01FF
00:C0DD  16  16   MVN $00,$7F
00:C0E0  16  16   PLB               ; Restore DBR after the block move.
00:C0E1  16  16   STZ $27           ; Word clear also clears the saved return cursor +$28.
00:C0E3  16  16   LDA $1E5D
00:C0E6  16  16   STA $05
00:C0E8  16  16   LDA $1E60
00:C0EB  16  16   STA $08
00:C0ED  16  16   STZ $1E5D
00:C0F0  16  16   STZ $1E60
00:C0F3  16  16   STZ $00B5
00:C0F6  16  16   STZ $00B9
00:C0F9  16  16   LDA #$0006
00:C0FC  16  16   STA $00B7
00:C0FF  16  16   STA $00BB
00:C102  16  16   SEP #$30          ; Byte widths for the setup calls.
```

### 00:C104

Run opening page initialization.

```asm
; Source    M   X   Instruction       Interpretation
00:C104   8   8   JSR $C6C0
00:C107   8   8   JSR $C718
00:C10A   8   8   LDA #$04
00:C10C   8   8   STA $1F22
00:C10F   8   8   STA $1F23
00:C112   8   8   LDA #$06
00:C114   8   8   STA $1F21
00:C117   8   8   JSR $C3C0         ; The ordinary label request comes before cursor seeding.
00:C11A   8   8   LDA $0A0B
00:C11D   8   8   STA $0A           ; Then take the equipped weapon as cursor.
00:C11F   8   8   STA $35
00:C121   8   8   STZ $34
00:C123   8   8   STZ $2E           ; Reset the window buffer selector.
00:C125   8   8   JSR $C64B
00:C128   8   8   JSR $C65C
```

### 00:C16B

Enter active mode after the opening work.

```asm
; Source    M   X   Instruction       Interpretation
00:C16B   8   8   PHD
00:C16C   8   8   PEA $0000
00:C16F   8   8   PLD
00:C170   8   8   LDX #$01
00:C172   8   8   LDY #$02
00:C174   8   8   JSR $85FD
00:C177   8   8   PLD
00:C178   8   8   LDA #$02
00:C17A   8   8   STA $01           ; Set phase 2, weapon section and substate zero.
00:C17C   8   8   STZ $02
00:C17E   8   8   STZ $03
00:C180   8   8   JMP $C4EC
```

### 00:C3DC

Opening task and preview requests.

```asm
; Source    M   X   Instruction       Interpretation
00:C3DC   8   8   JSR $815F
00:C3DF   8   8   LDY #$7C
00:C3E1   8   8   JSR $AFB6
00:C3E4   8   8   JSR $815F
00:C3E7   8   8   LDY #$7E
00:C3E9   8   8   JSR $AFB6
00:C3EC   8   8   JSR $815F
00:C3EF   8   8   LDY #$5A
00:C3F1   8   8   JSR $AFB6
00:C3F4   8   8   JSR $815F
00:C3F7   8   8   REP #$21          ; Use A16 with X8 for the page table access.
00:C3F9  16   8   LDA $1FAD
00:C3FC  16   8   AND #$00FF
00:C3FF  16   8   ASL A
00:C400  16   8   ADC #$0004
00:C403  16   8   TAY
00:C404  16   8   LDA $F831,Y
00:C407  16   8   STA $10
00:C409  16   8   LDA ($10)
00:C40B  16   8   SEP #$20
00:C40D   8   8   STA $98
00:C40F   8   8   REP #$20
00:C411  16   8   STZ $F9
00:C413  16   8   JSR $B23F
00:C416  16   8   SEP #$30          ; Explicitly normalize byte widths.
00:C418   8   8   LDY #$F8
00:C41A   8   8   JSL $018011
00:C41E   8   8   REP #$30          ; Use Y16 for the next preview index.
00:C420  16  16   LDA $0324
00:C423  16  16   STA $0300
00:C426  16  16   LDA $0A0B
00:C429  16  16   AND #$00FF
00:C42C  16  16   CLC
00:C42D  16  16   ADC #$0100
00:C430  16  16   TAY
00:C431  16  16   JSL $018011
```

### 00:C4EC

Common pre-input wrapper.

```asm
; Source    M   X   Instruction       Interpretation
00:C4EC   8   8   PHP               ; Save incoming flags and D. Work inside the wrapper uses a separate direct page.
00:C4ED   8   8   PHD
00:C4EE   8   8   SEP #$30
00:C4F0   8   8   PEA $1818
00:C4F3   8   8   PLD
```

### 00:C57A

End of the common wrapper.

```asm
; Source    M   X   Instruction       Interpretation
00:C57A   8   8   PLD
00:C57B   8   8   PLP               ; Restore the pause caller status after PLD.
```

### 00:C57C

Wrapper return.

```asm
; Source    M   X   Instruction       Interpretation
00:C57C   8   8   RTS               ; Active caller resumes M8 X8 with D=$1ED8.
```

### 08:8000

NMI source entry, executed at $7E:2000.

Executed from `7E:2000` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8000  7E:2000   8   8   REP #$38          ; Initial M8 X8 shown for a byte-mode interruption. REP #$38 forces word widths and binary arithmetic for all incoming widths.
08:8002  7E:2002  16  16   PHA
08:8003  7E:2003  16  16   PHX
08:8004  7E:2004  16  16   PHY
08:8005  7E:2005  16  16   PHD
08:8006  7E:2006  16  16   PHB
08:8007  7E:2007  16  16   LDA #$0000
08:800A  7E:200A  16  16   TCD               ; D=0 for direct access to $A5.
08:800B  7E:200B  16  16   SEP #$30          ; Select M8 X8 before loading DBR $06.
08:800D  7E:200D   8   8   LDA #$06
08:800F  7E:200F   8   8   PHA
08:8010  7E:2010   8   8   PLB
08:8011  7E:2011   8   8   STZ $1E18
08:8014  7E:2014   8   8   INC $09CF
08:8017  7E:2017   8   8   LDA $4210
08:801A  7E:201A   8   8   LDA #$01
08:801C  7E:201C   8   8   STA $4200
08:801F  7E:201F   8   8   LDA #$80
08:8021  7E:2021   8   8   STA $2100
08:8024  7E:2024   8   8   JSR $22E0         ; Short call executes within bank $7E.
```

### 08:82E0

Select NMI work, runtime $7E:22E0.

Executed from `7E:22E0` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:82E0  7E:22E0   8   8   LDX #$04
08:82E2  7E:22E2   8   8   LDA $09D5
08:82E5  7E:22E5   8   8   BNE $08:82EF      ; Nonzero $09D5 forces offset 4.
08:82E7  7E:22E7   8   8   LDA $C3
08:82E9  7E:22E9   8   8   STA $4200
08:82EC  7E:22EC   8   8   LDX $09D1
08:82EF  7E:22EF   8   8   JMP ($22F2,X)     ; Follow offset 0 here as a concrete queue path.
```

### 08:82F8

Offset zero NMI pass, runtime $7E:22F8.

Executed from `7E:22F8` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:82F8  7E:22F8   8   8   STZ $09D2
08:82FB  7E:22FB   8   8   LDA #$60
08:82FD  7E:22FD   8   8   STA $4207
08:8300  7E:2300   8   8   STA $4209
08:8303  7E:2303   8   8   LDA $09CE
08:8306  7E:2306   8   8   ORA $09D0
08:8309  7E:2309   8   8   BNE $08:832B      ; If either $09CE or $09D0 is nonzero, bypass the queue service on this path.
08:830B  7E:230B   8   8   JSR $2043
08:830E  7E:230E   8   8   JSR $219D         ; Call $7E:219D before the later window transfer.
08:8311  7E:2311   8   8   JSR $2388
08:8314  7E:2314   8   8   LDA $C4
08:8316  7E:2316   8   8   STA $420C
08:8319  7E:2319   8   8   BEQ $08:832B      ; No active channel mask skips the staging copy.
08:831B  7E:231B   8   8   REP #$30
08:831D  7E:231D  16  16   LDX #$0952
08:8320  7E:2320  16  16   LDY #$0902
08:8323  7E:2323  16  16   LDA #$004F
08:8326  7E:2326  16  16   MVN $00,$00       ; Copy $50 bytes from $0952 to $0902.
08:8329  7E:2329  16  16   SEP #$30
08:832B  7E:232B   8   8   LDA $B4
08:832D  7E:232D   8   8   STA $2100
08:8330  7E:2330   8   8   BRA $08:8334
```

### 08:819D

Start of queue service at $7E:219D.

Executed from `7E:219D` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:819D  7E:219D   8   8   LDA $A3
08:819F  7E:219F   8   8   BNE $08:81A4      ; The optional fill path restores byte widths at $7E:2234.
08:81A1  7E:21A1   8   8   JMP $2236         ; Zero skips the fills and enters $7E:2236.
```

### 08:8234

Descriptor queue precedes the short inline queue.

Executed from `7E:2234` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8234  7E:2234   8  16   SEP #$30          ; Fills finish in M8 X8 after this SEP.
08:8236  7E:2236   8   8   JSR $2590
08:8239  7E:2239   8   8   LDA $A4
08:823B  7E:223B   8   8   BEQ $08:827F      ; No descriptors enters the short queue directly.
08:823D  7E:223D   8   8   LDA #$18
08:823F  7E:223F   8   8   STA $4301
08:8242  7E:2242   8   8   LDA #$01
08:8244  7E:2244   8   8   STA $4300
08:8247  7E:2247   8   8   LDX #$00
08:8249  7E:2249   8   8   LDA $0500,X
08:824C  7E:224C   8   8   STA $2115
08:824F  7E:224F   8   8   REP #$21
08:8251  7E:2251  16   8   LDA $0501,X
08:8254  7E:2254  16   8   STA $2116
08:8257  7E:2257  16   8   LDA $0503,X
08:825A  7E:225A  16   8   STA $4305
08:825D  7E:225D  16   8   LDA $0505,X
08:8260  7E:2260  16   8   STA $4302
08:8263  7E:2263  16   8   SEP #$20          ; Return to A8 after word descriptor fields.
08:8265  7E:2265   8   8   LDA $0507,X
08:8268  7E:2268   8   8   STA $4304
08:826B  7E:226B   8   8   LDA #$01
08:826D  7E:226D   8   8   STA $420B
08:8270  7E:2270   8   8   TXA
08:8271  7E:2271   8   8   ADC #$08
08:8273  7E:2273   8   8   BCS $08:8273
08:8275  7E:2275   8   8   TAX
08:8276  7E:2276   8   8   CPX $A4
08:8278  7E:2278   8   8   BNE $08:8249
08:827A  7E:227A   8   8   STZ $A4           ; A finished descriptor list falls through to the same short queue.
08:827C  7E:227C   8   8   STZ $1F38
```

### 08:8590

Flag read at runtime $7E:2590.

Executed from `7E:2590` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8590  7E:2590   8   8   LDA $1F66
08:8593  7E:2593   8   8   BEQ $08:8595      ; Both outcomes reach RTS. The next queue probe reloads A.
08:8595  7E:2595   8   8   RTS
```

### 00:815F

Opening yield primitive.

```asm
; Source    M   X   Instruction       Interpretation
00:815F   8   8   PHX
00:8160   8   8   PHY
00:8161   8   8   PHP               ; Save caller status before changing widths for the scheduler.
00:8162   8   8   REP #$20
00:8164  16   8   SEP #$10
00:8166  16   8   LDA #$0102
00:8169  16   8   BRA $00:8175
```

## Sources

- `docs/parity/native-code/x2/x2-pause-open.md`
- `docs/parity/native-code/x2/x2-sub-tanks.md`
- `docs/parity/pause-menus/x2-runtime.json`
- `XSharpShared/Engine/Menus/X2PauseMenuController.cs`
- `XSharpShared/Engine/Menus/X2PauseMenuRaster.cs`
- `XSharpShared/Engine/Menus/NativePauseMenuComposition.cs`
- `XSharpShared/Engine/Menus/NativePauseMenuVideo.cs`
- `XSharp.Tests/X2PauseMenuTests.cs`
- `docs/parity/native-code/x2/x2-boot-scheduler.md`
- `docs/parity/native-code/x2/x2-service-7e219d.md`
- `docs/parity/pause-menus/x2-navigation.csv`
- `XSharp/Engine/NativePauseMenu.cs`
- `docs/native-pause-menus.md`

## Open questions

- Four bank $00 JSR sites use M8 X8. The helper uses absolute addressing independently of D. REP and SEP change only M. Its normal return leaves C and V unchanged and sets N=1 Z=0 from the last DEX, with no caller branching on the result. DBR $06 follows startup and the local X2 source record. NMI code listed in bank $08 runs at $7E with $6000 subtracted from each source offset, including relative branch destinations.
- The first header, second header and second payload assume exactly five nonzero source bytes before the terminator. The selected ROM has that length. The helper does not check capacity or verify X. Assuming no intervening consumer, a reserve departure appends 28 + (8 + 2*floor(HP capacity/4)) + 16*n bytes for n consecutive owned tanks. With capacity 32 and four tanks this is 116 bytes. Opening separates these producers with yields. Other pending work can increase occupancy.
- The X2 runtime record matches the three local source spans by SHA-256. Independent cursor arithmetic matched all 288 rows of x2-navigation.csv. The mapped inputs predict 22 weapon entries, 4 Exit entries, 36 departures and 226 rows with no label call. These are inferred calls, including forced initial cursors in the no-tanks layout. The fixture records cursor outcomes only.
- X2PauseMenuController and X2PauseMenuRaster use undoubled cursors 11..14 for reserves. The raster validates six position bytes and five source bytes, then uses overlapping word indices 0/1 or 1/2. It computes the two final ranges from the logical cursor when composing a view. NativePauseMenuVideo keeps the separate HdmaCursor, normally taking the previous queued cursor during active updates. This path projects final state without replaying the native queue.
- A noncontiguous ownership pattern distinguishes the adjacent gauge producers. Native $C9F9 stops at the first missing tank. The composition list visits all four slots and X2PauseMenuRaster skips only the absent slot. The sparse navigation fixture uses four owned tanks, including two empty ones. No claim that such a gap arises naturally or that the managed campaign preserves raw gaps.
- Static review only. No queue execution, timing trace, asset extraction, image comparison or managed test run. The offset-zero interrupt route demonstrates consumption when enabled. The code alone does not establish the first visible frame or that every NMI processes pending records.
