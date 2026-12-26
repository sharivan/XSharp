# X3 — Charged Triad Thunder field and ground arcs

Static X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. Weapon pool $F7A8 is independent of stage placements. The $06:B38B player directory selects ID $12 at byte index $0E for selection $06 and ordinary charge value 4. The bank-$80 word at $F7CC leads through $F84E to $01:B167. Each successful side allocation uses ID $0F in the same pool and runs $01:B230. Both attempts are independent and only successful children affect the allocation count. The field accepts player action $72 and latches marker bit $20. On the next update it centers at camera plus (128,112), sets +0E before checking cancellation, and requests shake every eighth enabled tick starting at zero. Arcs wait for bit $40 and subsequently move without consulting the parent. The grounded vertical branch at $01:B396 jumps directly to $B400, preserving both velocities. XSharp's X3TriadGround.Vertical restores initial X speed and negates Y on that path. A side turn followed by vertical support can therefore leave different signed speeds.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Weapon slot D, $40 bytes | +$00 | 1 | Active byte. Zero skips normal dispatch. Alternate mode updates negative records only. | `80:DBA7`, `80:DBC9`, `01:B214`, `02:D935` |
| Weapon slot D, $40 bytes | +$01 | 1 | Primary byte displacement. Parent 02/04/06/08 share one handler. Arc 04/06/08 instead queue release. Both clean up at 0A. | `01:B167`, `01:B17A`, `01:B1BA`, `01:B227`, `01:B230`, `01:B40E` |
| Weapon slot D, $40 bytes | +$02 | 1 | Secondary displacement. Field 00 wait and 02 active. Arc 00 attachment, 02 horizontal and 04 vertical. Release clears this as part of a word. | `01:B1A6`, `01:B1C8`, `01:B29A`, `01:B2DE`, `01:B370`, `01:B402`, `02:D937` |
| Weapon slot D, $40 bytes | +$04 | 3 | 8 fractional bits followed by integer X at +05. The integrator propagates carry into +06. | `01:B181`, `01:B1D4`, `01:B2B6`, `02:D7FA`, `02:D806` |
| Weapon slot D, $40 bytes | +$07 | 3 | 8 fractional bits followed by integer Y at +08. Subtract signed speed including borrow into +09. | `01:B183`, `01:B1DD`, `01:B2C1`, `02:D81A`, `02:D826` |
| Weapon slot D, $40 bytes | +$0A | 1 | Selector in the $80:F7A8 directory. Parent $12, arc $0F. Neither is a placement family ID. | `04:A547`, `80:DBFF`, `01:B219` |
| Weapon slot D, $40 bytes | +$0B | 1 | Arc side copied from scratch $0001. Zero negates the speed, nonzero retains it. | `01:B206`, `01:B224`, `01:B279` |
| Weapon slot D, $40 bytes | +$0E | 1 | Field writes 1. Arc submission returns $81 in range or zero out of range. The ordinary dispatcher first clears bit 7. | `80:DBFD`, `01:B1E3`, `01:B2E9`, `01:B37A`, `02:D658`, `02:D65F` |
| Weapon slot D, $40 bytes | +$11 | 1 | Arc seed $11 is replaced during initialization by (player +11 & $30) \| 6. | `01:B21E`, `01:B258`, `01:B25F` |
| Weapon slot D, $40 bytes | +$12 | 1 | Submission table displacement. Arc initialization sets zero. | `01:B251`, `02:D663` |
| Weapon slot D, $40 bytes | +$16 | 1 | Arc animation group $0B supplied to the setup helper with index $0A. | `01:B263`, `01:B267` |
| Weapon slot D, $40 bytes | +$1A | 2 | Signed 8.8 X speed, magnitude $0400. Side contact negates current velocity. | `01:B28C`, `01:B32A`, `01:B3F4`, `02:D7F8` |
| Weapon slot D, $40 bytes | +$1C | 2 | Signed 8.8 vertical speed with positive up. Initially $FC00. The direct support branch leaves this unchanged. | `01:B297`, `01:B317`, `01:B322`, `01:B3FC`, `02:D818` |
| Weapon slot D, $40 bytes | +$20 | 2 | Box offset. Parent assembles $BA72 from separate byte stores. Arc stores $BA76 as a word. DB $06 gives radii 127/95 and 13/15 respectively. | `01:B19F`, `01:B1A3`, `01:B272` |
| Weapon slot D, $40 bytes | +$22 | 2 | Previous integer X. Arc attachment explicitly overwrites the snapshot with the player's X. | `80:DBF3`, `01:B2B8` |
| Weapon slot D, $40 bytes | +$24 | 2 | Previous integer Y in the ordinary update. | `80:DBF7` |
| Weapon slot D, $40 bytes | +$29 | 1 | Signed material probe X offset. With speed magnitude four pixels, the sample is eight pixels behind current X motion. | `01:B39A`, `01:B3A0` |
| Weapon slot D, $40 bytes | +$2A | 1 | Signed material probe Y offset, +2 then -2 if the first read was below $33. | `01:B3A5`, `01:B3B4` |
| Weapon slot D, $40 bytes | +$2B | 1 | Contact low byte. Bit 3 stops, bits 0-1 control side turns, bit 2 tests support. Word reads mask only these low bits. | `01:B2F5`, `01:B30D`, `01:B32C`, `01:B389` |
| Weapon slot D, $40 bytes | +$30 | 1 | Contact inhibit byte. Incremented on initialization, cleared after the respective marker path and incremented on field cancellation. | `01:B17F`, `01:B1B6`, `01:B1EC`, `01:B253`, `01:B2DA` |
| Weapon slot D, $40 bytes | +$31 | 2 | Arc-specific word initialized to $E076. Consumer and interpretation are outside this controller. | `01:B277` |
| Weapon slot D, $40 bytes | +$37 | 2 | Saved initial X speed, restored by the unsupported ascending snap only. | `01:B28E`, `01:B3F2` |
| Weapon slot D, $40 bytes | +$39 | 1 | Field clock tested before increment. Low three bits zero request shake on the first enabled pass and every eighth thereafter. | `01:B185`, `01:B1EE`, `01:B1FE` |
| Player D=$09D8 | +$02 | 1 | Action at $09DA must equal $72 for the field and attached arcs. Moving arcs drop that dependency. | `01:B1AF`, `01:B1E5`, `01:B2C5` |
| Player D=$09D8 | +$0F | 1 | Marker bits at $09E7. The field tests $20 and the arc tests $40. | `01:B1BF`, `01:B1C2`, `01:B2D3`, `01:B2D6` |
| Player D=$09D8 | +$33 | 1 | Even weapon selection. Value 6 indexes byte 3 after LSR. Normal and charged rows select $09 and $12. | `04:A4D2`, `04:A53A`, `04:A53C`, `04:A542` |
| Player D=$09D8 | +$35 | 1 | Weapon record count at $0A0D. Player activation and successful arc allocations increment separately. Teardown decrements per record. | `04:A474`, `01:B20F`, `01:B419` |
| Player D=$09D8 | +$59 | 1 | Charge input on the ordinary debit path. Four selects the second cost and additional eleven-byte row offset. | `04:A52D`, `04:A52F`, `04:A59F`, `04:A5CD` |
| Low WRAM | $0A55 | 1 | Count incremented on each field or arc initialization and decremented on each release. | `01:B17C`, `01:B255`, `01:B41C` |
| Low WRAM | $1E5D | 2 | Camera X used for field centering and arc range checks. | `01:B1CD`, `02:D63B` |
| Low WRAM | $1E60 | 2 | Camera Y used for field centering and arc range checks. | `01:B1D6`, `02:D64A` |
| Low WRAM | $0004 | 2 | Row displacement on the ordinary cost path. Zero for the default row, eleven for charge 4. Selector uses its low byte. | `04:A596`, `04:A5CD`, `04:A53E` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F7CC` | `4E F8` | `80` | `80:F84E` | `80:DC03` | ID $12 in the $F7A8 directory. The bridge is bank-local. |
| `80:F84F` | `67 B1 01` | encoded | `01:B167` | `80:F84E` | Three-byte controller address embedded in the long call. |
| `01:B16C` | `78 B1` | `01` | `01:B178` | `01:B169` | Displacement $00. Initialize the field and attempt both arcs. |
| `01:B16E` | `A6 B1` | `01` | `01:B1A6` | `01:B169` | Displacement $02. Use field substate +02. |
| `01:B170` | `A6 B1` | `01` | `01:B1A6` | `01:B169` | Displacement $04. Use field substate +02. |
| `01:B172` | `A6 B1` | `01` | `01:B1A6` | `01:B169` | Displacement $06. Use field substate +02. |
| `01:B174` | `A6 B1` | `01` | `01:B1A6` | `01:B169` | Displacement $08. Use field substate +02. |
| `01:B176` | `13 B4` | `01` | `01:B413` | `01:B169` | Displacement $0A. Send the closing request and release the slot. |
| `01:B1AB` | `AF B1` | `01` | `01:B1AF` | `01:B1A8` | Displacement $00. Wait for player marker bit 5. |
| `01:B1AD` | `CB B1` | `01` | `01:B1CB` | `01:B1A8` | Displacement $02. Center and test the active field. |
| `01:B196` | `01 B2` | `01` | `01:B201` | `01:B195` | Create the first arc. |
| `01:B19B` | `01 B2` | `01` | `01:B201` | `01:B19A` | Create the second arc. |
| `01:B20A` | `C4 D8 02` | encoded | `02:D8C4` | `01:B209` | Claim a weapon slot if available. |
| `01:B1FB` | `A2 D5 04` | encoded | `04:D5A2` | `01:B1FA` | Record shake parameters. |
| `80:F7C6` | `3F F8` | `80` | `80:F83F` | `80:DC03` | Same $F7A8 table, byte displacement $1E from child ID $0F. |
| `80:F840` | `30 B2 01` | encoded | `01:B230` | `80:F83F` | Arc controller selected by the second bank-$80 bridge. |
| `01:B235` | `41 B2` | `01` | `01:B241` | `01:B232` | Displacement $00. Initialize an arc. |
| `01:B237` | `9A B2` | `01` | `01:B29A` | `01:B232` | Displacement $02. Dispatch its phase. |
| `01:B239` | `0C B4` | `01` | `01:B40C` | `01:B232` | Displacement $04. Queue a stop. |
| `01:B23B` | `0C B4` | `01` | `01:B40C` | `01:B232` | Displacement $06. Queue a stop. |
| `01:B23D` | `0C B4` | `01` | `01:B40C` | `01:B232` | Displacement $08. Queue a stop. |
| `01:B23F` | `19 B4` | `01` | `01:B419` | `01:B232` | Displacement $0A. Release without the field closing request. |
| `01:B270` | `76 BA` | `06` | `06:BA76` | `01:B26F` | Bank $06 box offset passed through +20, radii 13 and 15. |
| `01:B29F` | `B1 B2` | `01` | `01:B2B1` | `01:B29C` | Displacement $00. Follow the player until release. |
| `01:B2A1` | `E9 B2` | `01` | `01:B2E9` | `01:B29C` | Displacement $02. Advance on X. |
| `01:B2A3` | `7A B3` | `01` | `01:B37A` | `01:B29C` | Displacement $04. Advance on Y. |
| `01:B37F` | `CC B2` | `01` | `01:B2CC` | `01:B37E` | Queue shutdown on zero visibility. |
| `01:B390` | `CC B2` | `01` | `01:B2CC` | `01:B38F` | Queue shutdown on bit 3. |
| `01:B3C3` | `CC B2` | `01` | `01:B2CC` | `01:B3C2` | Queue shutdown after descending misses. |
| `80:DBAC` | `EF DB` | `80` | `80:DBEF` | `80:DBAB` | Ordinary update of a nonzero slot. |
| `80:DBD0` | `F9 DB` | `80` | `80:DBF9` | `80:DBCF` | Alternate controller path enters after the coordinate snapshot. |
| `02:D66C` | `8F D6` | `02` | `02:D68F` | `02:D669` | Displacement $00. Presentation path for this selector. |
| `02:D66E` | `A4 D6` | `02` | `02:D6A4` | `02:D669` | Displacement $02. Presentation path for this selector. |
| `02:D670` | `B9 D6` | `02` | `02:D6B9` | `02:D669` | Displacement $04. Presentation path for this selector. |
| `02:D672` | `CE D6` | `02` | `02:D6CE` | `02:D669` | Displacement $06. Presentation path for this selector. |
| `02:D674` | `E3 D6` | `02` | `02:D6E3` | `02:D669` | Displacement $08. Presentation path for this selector. |
| `02:D676` | `7A D6` | `02` | `02:D67A` | `02:D669` | Displacement $0A. Presentation path for this selector. |
| `04:A44B` | `C4 D8 02` | encoded | `02:D8C4` | `04:A44A` | Reserve a parent before committing the launch. |
| `04:A451` | `CA A4` | `04` | `04:A4CA` | `04:A450` | Compute the actor selector. |
| `04:A45A` | `29 B8` | `04` | `04:B829` | `04:A459` | Set up the selected weapon. |
| `04:A530` | `5A A5` | `04` | `04:A55A` | `04:A52F` | Compute cost and row on the normal path. |
| `04:A508` | `36 B3` | `06` | `06:B336` | `04:A507` | Default selector bytes. |
| `04:A543` | `8B B3` | `06` | `06:B38B` | `04:A542` | Two rows of eleven local actor selectors. |
| `04:A56C` | `52 B3` | `06` | `06:B352` | `04:A56B` | Base cost indexed by the even weapon value. |
| `04:A5A5` | `68 B3` | `06` | `06:B368` | `04:A5A4` | Additional charge cost. |
| `01:B281` | `80 BA` | `06` | `06:BA80` | `01:B280` | Unsigned magnitude to negate for side zero. |
| `01:B28A` | `80 BA` | `06` | `06:BA80` | `01:B289` | Initial positive speed. |
| `01:B344` | `7D BA` | `06` | `06:BA7D` | `01:B343` | Low byte holds the X probe radius. |
| `01:B3A3` | `7E BA` | `06` | `06:BA7E` | `01:B3A2` | Y probe radius. |
| `01:B18A` | `2B 80 01` | encoded | `01:802B` | `01:B189` | Long call using the bank encoded in the instruction. |
| `01:B190` | `2F 87 00` | encoded | `00:872F` | `01:B18F` | Long call using the bank encoded in the instruction. |
| `01:B268` | `67 B9 04` | encoded | `04:B967` | `01:B267` | Long call using the bank encoded in the instruction. |
| `01:B2E1` | `F7 C0 04` | encoded | `04:C0F7` | `01:B2E0` | Long call using the bank encoded in the instruction. |
| `01:B2E5` | `36 D6 02` | encoded | `02:D636` | `01:B2E4` | Long call using the bank encoded in the instruction. |
| `01:B2EE` | `F3 D7 02` | encoded | `02:D7F3` | `01:B2ED` | Long call using the bank encoded in the instruction. |
| `01:B2F2` | `F7 C0 04` | encoded | `04:C0F7` | `01:B2F1` | Long call using the bank encoded in the instruction. |
| `01:B304` | `4A B9 04` | encoded | `04:B94A` | `01:B303` | Long call using the bank encoded in the instruction. |
| `01:B308` | `36 D6 02` | encoded | `02:D636` | `01:B307` | Long tail transfer using the encoded bank. |
| `01:B373` | `4A B9 04` | encoded | `04:B94A` | `01:B372` | Long call using the bank encoded in the instruction. |
| `01:B377` | `36 D6 02` | encoded | `02:D636` | `01:B376` | Long tail transfer using the encoded bank. |
| `01:B382` | `12 D8 02` | encoded | `02:D812` | `01:B381` | Long call using the bank encoded in the instruction. |
| `01:B386` | `F7 C0 04` | encoded | `04:C0F7` | `01:B385` | Long call using the bank encoded in the instruction. |
| `01:B3A8` | `4F BE 04` | encoded | `04:BE4F` | `01:B3A7` | Long call using the bank encoded in the instruction. |
| `01:B3B7` | `4F BE 04` | encoded | `04:BE4F` | `01:B3B6` | Long call using the bank encoded in the instruction. |
| `01:B405` | `4A B9 04` | encoded | `04:B94A` | `01:B404` | Long call using the bank encoded in the instruction. |
| `01:B409` | `36 D6 02` | encoded | `02:D636` | `01:B408` | Long tail transfer using the encoded bank. |
| `01:B416` | `2B 80 01` | encoded | `01:802B` | `01:B415` | Long call using the bank encoded in the instruction. |
| `01:B420` | `33 D9 02` | encoded | `02:D933` | `01:B41F` | Long tail transfer using the encoded bank. |
| `80:DBD9` | `36 D6 02` | encoded | `02:D636` | `80:DBD8` | Long call using the bank encoded in the instruction. |
| `04:A46D` | `2B 80 01` | encoded | `01:802B` | `04:A46C` | Long call using the bank encoded in the instruction. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DBFF

ID lookup in the inventory's bank-$80 ROM mirror.

```asm
; Source    M   X   Instruction       Interpretation
80:DBFF   8   8   LDA $0A           ; Read the current slot's local selector.
80:DC01   8   8   ASL A             ; Double the byte to index little-endian words.
80:DC02   8   8   TAX
80:DC03   8   8   JMP ($F7A8,X)     ; Use the program-bank directory at $F7A8 with byte displacement $24.
```

### 80:F84E

Short bridge into the selected controller.

```asm
; Source    M   X   Instruction       Interpretation
80:F84E   8   8   JSL $01B167       ; The full long-call operand selects the execution bank.
80:F852   8   8   RTS               ; Return to the slot pass after RTL.
```

### 80:DBEF

Save integer coordinates and clear the high submission bit before dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:DBEF   8   8   REP #$20
80:DBF1  16   8   LDA $05
80:DBF3  16   8   STA $22           ; Snapshot X.
80:DBF5  16   8   LDA $08
80:DBF7  16   8   STA $24           ; Snapshot Y.
80:DBF9  16   8   SEP #$20
80:DBFB   8   8   LDA #$80
80:DBFD   8   8   TRB $0E           ; Only bit 7 is cleared here.
```

### 01:B167

Charged Triad Thunder field. Use the routine as a byte displacement.

```asm
; Source    M   X   Instruction       Interpretation
01:B167   8   8   LDX $01           ; Load slot +01 directly.
01:B169   8   8   JMP ($B16C,X)     ; Six program-bank words follow. No additional ASL.
```

### 01:B178

Initialize a non-damaging field and try two independent child allocations.

```asm
; Source    M   X   Instruction       Interpretation
01:B178   8   8   LDA #$02
01:B17A   8   8   STA $01           ; Select routine 02.
01:B17C   8   8   INC $0A55         ; Count this actor separately from each arc.
01:B17F   8   8   INC $30           ; Inhibit contact until the active phase.
01:B181   8   8   STZ $04
01:B183   8   8   STZ $07
01:B185   8   8   STZ $39           ; Start the shake clock at zero.
01:B187   8   8   LDA #$48
01:B189   8   8   JSL $01802B       ; Submit opening request $48.
01:B18D   8   8   LDY #$3A
01:B18F   8   8   JSL $00872F       ; Issue the separate Y=$3A request.
01:B193   8   8   LDA #$00
01:B195   8   8   JSR $B201         ; Side zero. Carry is ignored.
01:B198   8   8   LDA #$01
01:B19A   8   8   JSR $B201         ; Side one is attempted even if the first allocation failed.
01:B19D   8   8   LDA #$72
01:B19F   8   8   STA $20           ; Store the low byte of the field box offset.
01:B1A1   8   8   LDA #$BA
01:B1A3   8   8   STA $21           ; High byte completes $BA72. Bank $06 data starts 00 00 7F 5F.
01:B1A5   8   8   RTL
```

### 01:B1A6

Field substate dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
01:B1A6   8   8   LDX $02
01:B1A8   8   8   JMP ($B1AB,X)     ; Two offsets select waiting or active behavior.
```

### 01:B1AF

Check the player action. Both phases share this deferred stop.

```asm
; Source    M   X   Instruction       Interpretation
01:B1AF   8   8   LDA $09DA
01:B1B2   8   8   CMP #$72
01:B1B4   8   8   BEQ $01:B1BF      ; Require player action $72.
01:B1B6   8   8   INC $30           ; Also entered on active phase cancellation.
01:B1B8   8   8   LDA #$0A
01:B1BA   8   8   STA $01           ; Routine $0A runs on the next dispatch.
01:B1BC   8   8   STZ $02           ; Reset substate before returning.
01:B1BE   8   8   RTL
```

### 01:B1BF

Latch the first marker.

```asm
; Source    M   X   Instruction       Interpretation
01:B1BF   8   8   LDA $09E7
01:B1C2   8   8   BIT #$20          ; Test bit $20, allowing other bits.
01:B1C4   8   8   BEQ $01:B1CA
01:B1C6   8   8   INC $02           ; Two increments advance to offset 02.
01:B1C8   8   8   INC $02
01:B1CA   8   8   RTL               ; Do not center or shake on the transition tick.
```

### 01:B1CB

Center the active field before rechecking player state.

```asm
; Source    M   X   Instruction       Interpretation
01:B1CB   8   8   REP #$20
01:B1CD  16   8   LDA $1E5D
01:B1D0  16   8   CLC
01:B1D1  16   8   ADC #$0080        ; Camera X plus 128.
01:B1D4  16   8   STA $05
01:B1D6  16   8   LDA $1E60
01:B1D9  16   8   CLC
01:B1DA  16   8   ADC #$0070        ; Camera Y plus 112.
01:B1DD  16   8   STA $08
01:B1DF  16   8   SEP #$20
01:B1E1   8   8   LDA #$01
01:B1E3   8   8   STA $0E           ; Set +0E to one even on the final active pass.
01:B1E5   8   8   LDA $09DA
01:B1E8   8   8   CMP #$72
01:B1EA   8   8   BNE $01:B1B6      ; Mismatch branches to the same inhibit and deferred cleanup path.
01:B1EC   8   8   STZ $30           ; Allow contact only after this check.
01:B1EE   8   8   LDA $39
01:B1F0   8   8   AND #$07          ; Request on counter values 0, 8, ... 248.
01:B1F2   8   8   BNE $01:B1FE
01:B1F4   8   8   LDA #$06
01:B1F6   8   8   LDX #$03
01:B1F8   8   8   LDY #$01
01:B1FA   8   8   JSL $04D5A2       ; A=6, X=3, Y=1.
01:B1FE   8   8   INC $39           ; Increment once per accepted update, including shake ticks.
01:B200   8   8   RTL
```

### 04:D5A2

Record the shake parameters.

```asm
; Source    M   X   Instruction       Interpretation
04:D5A2   8   8   PHP
04:D5A3   8   8   SEP #$30
04:D5A5   8   8   STA $1E8A         ; A to $1E8A.
04:D5A8   8   8   STX $1E93         ; X to $1E93.
04:D5AB   8   8   STY $1E8F         ; Y to $1E8F and $1E91.
04:D5AE   8   8   STY $1E91
04:D5B1   8   8   STZ $1E95
04:D5B4   8   8   LDA #$02
04:D5B6   8   8   TSB $1E88         ; Set bit 1 of $1E88.
04:D5B9   8   8   PLP               ; Restore incoming status.
```

### 04:D5BA

Return to the counter increment.

```asm
; Source    M   X   Instruction       Interpretation
04:D5BA   8   8   RTL               ; Field caller uses M8, X8.
```

### 01:B201

Build one arc record, preserving the caller status.

```asm
; Source    M   X   Instruction       Interpretation
01:B201   8   8   PHP
01:B202   8   8   SEP #$20
01:B204   8   8   REP #$10
01:B206   8  16   STA $0001         ; Save the side byte at absolute $0001.
01:B209   8  16   JSL $02D8C4       ; Scan $40-byte weapon slots with 16-bit X.
01:B20D   8  16   BNE $01:B22D      ; Z clear means the pool is full. Skip all counter and child stores.
01:B20F   8  16   INC $0A0D         ; Increment the shared count for this successful allocation.
01:B212   8  16   LDA #$01
01:B214   8  16   STA $0000,X       ; Activate the record at X.
01:B217   8  16   LDA #$0F
01:B219   8  16   STA $000A,X       ; Child selector $0F is local to the same pool.
01:B21C   8  16   LDA $11
01:B21E   8  16   STA $0011,X       ; Seed +11 with $11.
01:B221   8  16   LDA $0001
01:B224   8  16   STA $000B,X       ; Pass side in +0B. No owner address is written here.
01:B227   8  16   STZ $0001,X       ; Start at primary offset zero.
01:B22A   8  16   PLP               ; Restore byte indexes.
```

### 01:B22B

Report success.

```asm
; Source    M   X   Instruction       Interpretation
01:B22B   8   8   CLC               ; Clear carry before RTS.
01:B22C   8   8   RTS
```

### 01:B22D

Restore status on allocation failure.

```asm
; Source    M   X   Instruction       Interpretation
01:B22D   8  16   PLP               ; The allocator returns with a word index.
```

### 01:B22E

Report failure.

```asm
; Source    M   X   Instruction       Interpretation
01:B22E   8   8   SEC               ; Set carry. The parent does not retry this side.
01:B22F   8   8   RTS
```

### 02:D8C4

Find a free weapon record.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C4   8  16   REP #$30
02:D8C6  16  16   LDX #$10D8        ; First candidate at $10D8.
02:D8C9  16  16   LDA $0000,X       ; Both +00 and +01 must read zero as a word.
02:D8CC  16  16   BEQ $02:D8C1      ; Branch to the shared success epilogue.
02:D8CE  16  16   TXA
02:D8CF  16  16   CLC
02:D8D0  16  16   ADC #$0040        ; Stride $40.
02:D8D3  16  16   TAX
02:D8D4  16  16   CPX #$1318        ; Exclusive limit $1318 gives nine candidates.
02:D8D7  16  16   BCC $02:D8C9
02:D8D9  16  16   SEP #$20
02:D8DB   8  16   LDA #$01          ; Return one with Z clear.
02:D8DD   8  16   RTL
```

### 02:D8C1

Return with a free slot in X.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; SEP #$22 forces M8 and Z set, preserving X16.
02:D8C3   8  16   RTL
```

### 80:F83F

Invoke the ground controller.

```asm
; Source    M   X   Instruction       Interpretation
80:F83F   8   8   JSL $01B230       ; The field created this selector via $01:B219.
```

### 80:F843

Return to the pool pass.

```asm
; Source    M   X   Instruction       Interpretation
80:F843   8   8   RTS               ; Ordinary M8 path shown. Initialization returns M16, which does not affect RTS.
```

### 01:B230

Dispatch the ground arc by primary offset.

```asm
; Source    M   X   Instruction       Interpretation
01:B230   8   8   LDX $01
01:B232   8   8   JMP ($B235,X)     ; Use +01 directly as the word displacement.
```

### 01:B241

Initialize arc records and derive the leftward speed.

```asm
; Source    M   X   Instruction       Interpretation
01:B241   8   8   LDA #$02
01:B243   8   8   STA $01           ; Advance to routine 02.
01:B245   8   8   LDA #$FF
01:B247   8   8   STA $10
01:B249   8   8   STA $27
01:B24B   8   8   STZ $04
01:B24D   8   8   STZ $07
01:B24F   8   8   STZ $18
01:B251   8   8   STZ $12           ; Clear the presentation selector.
01:B253   8   8   INC $30           ; Inhibit until the release marker.
01:B255   8   8   INC $0A55         ; Count each initialized arc separately.
01:B258   8   8   LDA $09E9
01:B25B   8   8   AND #$30
01:B25D   8   8   ORA #$06
01:B25F   8   8   STA $11           ; Keep player bits $30 and set bits $06.
01:B261   8   8   LDA #$0B
01:B263   8   8   STA $16
01:B265   8   8   LDA #$0A
01:B267   8   8   JSL $04B967       ; Initialize animation $0A in group $0B.
01:B26B   8   8   STZ $2F
01:B26D   8   8   REP #$20
01:B26F  16   8   LDA #$BA76
01:B272  16   8   STA $20           ; Ground box offset $BA76, four bytes beyond the parent box.
01:B274  16   8   LDA #$E076
01:B277  16   8   STA $31           ; Store a separate word at +31. Its consumer is outside this trace.
01:B279  16   8   LDA $0B
01:B27B  16   8   AND #$00FF        ; Only the side byte participates.
01:B27E  16   8   BNE $01:B289      ; Nonzero takes the positive branch.
01:B280  16   8   LDA $BA80         ; Negate $0400 for side zero.
01:B283  16   8   EOR #$FFFF
01:B286  16   8   INC A
01:B287  16   8   BRA $01:B28C      ; Join the shared velocity stores.
```

### 01:B289

Initialize current and saved horizontal velocity and a downward vertical step.

```asm
; Source    M   X   Instruction       Interpretation
01:B289  16   8   LDA $BA80         ; Nonzero side loads positive $0400.
01:B28C  16   8   STA $1A           ; Both paths store the signed word.
01:B28E  16   8   STA $37           ; Preserve original direction for one of the return paths.
01:B290  16   8   LDA $BA80
01:B293  16   8   EOR #$FFFF
01:B296  16   8   INC A
01:B297  16   8   STA $1C           ; Initial $FC00 is subtracted from Y by $02:D812.
01:B299  16   8   RTL               ; RTL with M16. The next dispatch starts M8.
```

### 01:B29A

Dispatch ground phases.

```asm
; Source    M   X   Instruction       Interpretation
01:B29A   8   8   LDX $02
01:B29C   8   8   JMP ($B29F,X)     ; Read one of three words. $B2A5 is outside these six table bytes.
```

### 01:B2B1

Track player coordinates before checking the action.

```asm
; Source    M   X   Instruction       Interpretation
01:B2B1   8   8   REP #$20
01:B2B3  16   8   LDA $09DD
01:B2B6  16   8   STA $05
01:B2B8  16   8   STA $22           ; Synchronize previous X to the new integer X.
01:B2BA  16   8   LDA $09E0
01:B2BD  16   8   CLC
01:B2BE  16   8   ADC #$0010        ; Player Y plus sixteen.
01:B2C1  16   8   STA $08
01:B2C3  16   8   SEP #$20
01:B2C5   8   8   LDA $09DA
01:B2C8   8   8   CMP #$72
01:B2CA   8   8   BEQ $01:B2D3      ; Continue only while $09DA equals $72.
01:B2CC   8   8   LDA #$0A
01:B2CE   8   8   STA $01           ; The shared exit delays release by selecting routine $0A.
01:B2D0   8   8   STZ $02           ; Reset phase.
01:B2D2   8   8   RTL
```

### 01:B2D3

Release on player flag $40.

```asm
; Source    M   X   Instruction       Interpretation
01:B2D3   8   8   LDA $09E7
01:B2D6   8   8   BIT #$40
01:B2D8   8   8   BEQ $01:B2E8      ; Stay hidden while bit 6 is clear.
01:B2DA   8   8   STZ $30           ; Allow contact.
01:B2DC   8   8   INC $02
01:B2DE   8   8   INC $02           ; Next update enters phase 02.
01:B2E0   8   8   JSL $04C0F7       ; Resolve at the release coordinates before motion.
01:B2E4   8   8   JSL $02D636       ; Refresh +0E on the release pass.
01:B2E8   8   8   RTL
```

### 01:B2E9

Move horizontally with contact bits in priority order.

```asm
; Source    M   X   Instruction       Interpretation
01:B2E9   8   8   LDA $0E
01:B2EB   8   8   BEQ $01:B2CC      ; Stop if the previous submission cleared +0E.
01:B2ED   8   8   JSL $02D7F3       ; Add signed X velocity.
01:B2F1   8   8   JSL $04C0F7       ; Recompute contact.
01:B2F5   8   8   LDA $2B
01:B2F7   8   8   BIT #$08
01:B2F9   8   8   BNE $01:B2CC      ; Bit 3 ends the arc before any turn.
01:B2FB   8   8   BIT #$03
01:B2FD   8   8   BNE $01:B30B      ; Either side bit takes precedence over support.
01:B2FF   8   8   BIT #$04
01:B301   8   8   BEQ $01:B341      ; With no side and no support, snap to the edge.
01:B303   8   8   JSL $04B94A       ; Otherwise keep moving horizontally.
01:B307   8   8   JML $02D636       ; Tail-submit the current frame.
```

### 01:B30B

Turn at a side contact with support.

```asm
; Source    M   X   Instruction       Interpretation
01:B30B   8   8   REP #$20
01:B30D  16   8   LDA $2B
01:B30F  16   8   BIT #$0004
01:B312  16   8   BEQ $01:B31B      ; Bit 2 clear selects the opposite vertical sign.
01:B314  16   8   LDA $BA80
01:B317  16   8   STA $1C           ; Positive vertical speed moves up.
01:B319  16   8   BRA $01:B324      ; Join the horizontal reversal.
```

### 01:B31B

Choose downward motion without support and reverse X for either wall case.

```asm
; Source    M   X   Instruction       Interpretation
01:B31B  16   8   LDA $BA80
01:B31E  16   8   EOR #$FFFF
01:B321  16   8   INC A
01:B322  16   8   STA $1C           ; Store -$0400.
01:B324  16   8   LDA $1A
01:B326  16   8   EOR #$FFFF
01:B329  16   8   INC A
01:B32A  16   8   STA $1A           ; Negate current X speed without changing +37.
01:B32C  16   8   LDA $2B
01:B32E  16   8   BIT #$0002
01:B331  16   8   BEQ $01:B33A      ; Bit 1 selects the positive X correction.
01:B333  16   8   LDA $05
01:B335  16   8   INC A
01:B336  16   8   STA $05           ; Move one pixel right.
01:B338  16   8   BRA $01:B36C      ; Enter vertical phase.
```

### 01:B33A

Other side correction.

```asm
; Source    M   X   Instruction       Interpretation
01:B33A  16   8   LDA $05
01:B33C  16   8   DEC A
01:B33D  16   8   STA $05           ; Move one pixel left.
01:B33F  16   8   BRA $01:B36C
```

### 01:B341

Turn at an unsupported horizontal edge.

```asm
; Source    M   X   Instruction       Interpretation
01:B341   8   8   REP #$20
01:B343  16   8   LDA $BA7D
01:B346  16   8   AND #$00FF        ; Isolate the two-pixel X probe radius.
01:B349  16   8   STA $0000
01:B34C  16   8   BIT $1A
01:B34E  16   8   BPL $01:B360      ; BIT memory copies the sign of +1A into N. Nonnegative goes to $B360.
01:B350  16   8   LDA $05
01:B352  16   8   CLC
01:B353  16   8   ADC #$0010
01:B356  16   8   AND #$FFF0
01:B359  16   8   SEC
01:B35A  16   8   SBC $0000
01:B35D  16   8   DEC A
01:B35E  16   8   BRA $01:B36A      ; Leftward X becomes ((X+16) & $FFF0) - radius - 1.
```

### 01:B360

Finish the X snap and select vertical phase.

```asm
; Source    M   X   Instruction       Interpretation
01:B360  16   8   LDA $05
01:B362  16   8   AND #$FFF0
01:B365  16   8   CLC
01:B366  16   8   ADC $0000
01:B369  16   8   INC A             ; Rightward X becomes (X & $FFF0) + radius + 1.
01:B36A  16   8   STA $05           ; Both edge paths store X here.
01:B36C  16   8   SEP #$20          ; Side cases rejoin after the store.
01:B36E   8   8   LDA #$04
01:B370   8   8   STA $02           ; Use phase offset 04.
01:B372   8   8   JSL $04B94A       ; Advance animation before the tail submission.
01:B376   8   8   JML $02D636
```

### 01:B37A

Vertical visibility gate.

```asm
; Source    M   X   Instruction       Interpretation
01:B37A   8   8   LDA $0E
01:B37C   8   8   BNE $01:B381
01:B37E   8   8   JMP $B2CC         ; Unsubmitted arcs queue teardown.
```

### 01:B381

Move vertically and resolve contact.

```asm
; Source    M   X   Instruction       Interpretation
01:B381   8   8   JSL $02D812       ; Subtract signed +1C from the vertical coordinate.
01:B385   8   8   JSL $04C0F7
01:B389   8   8   LDA $2B
01:B38B   8   8   BIT #$08
01:B38D   8   8   BEQ $01:B392      ; Bit 3 clear allows further checks.
01:B38F   8   8   JMP $B2CC         ; Otherwise stop.
```

### 01:B392

Test support.

```asm
; Source    M   X   Instruction       Interpretation
01:B392   8   8   BIT #$04
01:B394   8   8   BEQ $01:B398
01:B396   8   8   BRA $01:B400      ; Directly select horizontal phase. Skip both velocity stores at $B3F4 and $B3FC.
```

### 01:B398

Sample the wall at two heights before deciding whether to exit.

```asm
; Source    M   X   Instruction       Interpretation
01:B398   8   8   SEP #$20
01:B39A   8   8   LDA $1B
01:B39C   8   8   ASL A
01:B39D   8   8   EOR #$FF
01:B39F   8   8   INC A
01:B3A0   8   8   STA $29           ; Signed probe X is -2 times the high byte of X speed.
01:B3A2   8   8   LDA $BA7E
01:B3A5   8   8   STA $2A           ; Start at Y + 2.
01:B3A7   8   8   JSL $04BE4F
01:B3AB   8   8   CMP #$33
01:B3AD   8   8   BCS $01:B404      ; Unsigned material >= $33 keeps vertical motion and skips sample two.
01:B3AF   8   8   LDA $2A
01:B3B1   8   8   EOR #$FF
01:B3B3   8   8   INC A
01:B3B4   8   8   STA $2A           ; Negate probe Y for the second sample.
01:B3B6   8   8   JSL $04BE4F
01:B3BA   8   8   CMP #$33
01:B3BC   8   8   BCS $01:B404      ; Same inclusive threshold.
01:B3BE   8   8   LDA $1D
01:B3C0   8   8   BPL $01:B3C5      ; If both miss, only nonnegative vertical speed can reach the snap.
01:B3C2   8   8   JMP $B2CC         ; Negative speed ends the arc.
```

### 01:B3C5

Align Y after a clear ascending probe.

```asm
; Source    M   X   Instruction       Interpretation
01:B3C5   8   8   REP #$20
01:B3C7  16   8   LDA $BA7E
01:B3CA  16   8   AND #$00FF
01:B3CD  16   8   STA $0000         ; Save the two-pixel height.
01:B3D0  16   8   BIT $1C
01:B3D2  16   8   BMI $01:B3E3      ; Repeated sign test. The preceding BPL excludes the negative case on this path.
01:B3D4  16   8   LDA $08
01:B3D6  16   8   CLC
01:B3D7  16   8   ADC #$0010
01:B3DA  16   8   AND #$FFF0
01:B3DD  16   8   SEC
01:B3DE  16   8   SBC $0000
01:B3E1  16   8   BRA $01:B3F0      ; Use ((Y+16) & $FFF0) - height.
```

### 01:B3E3

Alternate sign arm, with no demonstrated predecessor satisfying the test.

```asm
; Source    M   X   Instruction       Interpretation
01:B3E3  16   8   LDA $08
01:B3E5  16   8   SEC
01:B3E6  16   8   SBC #$0010
01:B3E9  16   8   AND #$FFF0
01:B3EC  16   8   CLC
01:B3ED  16   8   ADC $0000         ; Compute ((Y-16) & $FFF0) + height.
```

### 01:B3F0

Recover horizontal motion after an ascending snap, or rejoin at the direct support branch.

```asm
; Source    M   X   Instruction       Interpretation
01:B3F0  16   8   STA $08
01:B3F2  16   8   LDA $37
01:B3F4  16   8   STA $1A           ; Restore original X velocity.
01:B3F6  16   8   LDA $1C
01:B3F8  16   8   EOR #$FFFF
01:B3FB  16   8   INC A
01:B3FC  16   8   STA $1C           ; Negate Y velocity.
01:B3FE  16   8   SEP #$20
01:B400   8   8   LDA #$02          ; Direct bit-2 branch enters here with both velocities unchanged.
01:B402   8   8   STA $02           ; Next phase is horizontal.
01:B404   8   8   JSL $04B94A       ; Also reached directly from either material hit, leaving the phase vertical.
01:B408   8   8   JML $02D636       ; Tail submission.
```

### 01:B40C

Ground primary offsets 04, 06 and 08 defer release.

```asm
; Source    M   X   Instruction       Interpretation
01:B40C   8   8   LDA #$0A
01:B40E   8   8   STA $01           ; Select primary $0A.
01:B410   8   8   STZ $02           ; Clear the phase byte.
01:B412   8   8   RTL
```

### 01:B413

Field-only shutdown.

```asm
; Source    M   X   Instruction       Interpretation
01:B413   8   8   LDA #$4A
01:B415   8   8   JSL $01802B       ; Send $4A then fall through.
```

### 01:B419

Shared teardown for parent and arcs.

```asm
; Source    M   X   Instruction       Interpretation
01:B419   8   8   DEC $0A0D         ; Decrement one count per slot.
01:B41C   8   8   DEC $0A55         ; Balance that slot's initialization.
01:B41F   8   8   JML $02D933       ; Tail-clear the current record.
```

### 02:D933

Shared record release.

```asm
; Source    M   X   Instruction       Interpretation
02:D933   8   8   REP #$20
02:D935  16   8   STZ $00           ; Clear +00 and +01 as a word.
02:D937  16   8   STZ $02           ; This also zeros +02 for reuse.
02:D939  16   8   STZ $0E           ; Reset +0E and +0F.
02:D93B  16   8   STZ $2C           ; Clear +2C and +2D. This is a partial record reset.
02:D93D  16   8   SEP #$20
02:D93F   8   8   RTL
```

### 80:DB9F

Weapon pass in the bank-$80 mirror.

```asm
; Source    M   X   Instruction       Interpretation
80:DB9F   8   8   REP #$20
80:DBA1  16   8   LDA #$10D8
80:DBA4  16   8   TCD               ; Set D to the current slot.
80:DBA5  16   8   SEP #$30          ; Reset M and X before each call.
80:DBA7   8   8   LDA $00
80:DBA9   8   8   BEQ $80:DBAE      ; Skip inactive records.
80:DBAB   8   8   JSR $DBEF         ; The ordinary pass saves both previous coordinates.
```

### 80:DBAE

Ordinary loop tail. Entry shown for the common byte return.

```asm
; Source    M   X   Instruction       Interpretation
80:DBAE   8   8   LDA $1F25         ; Ground initialization instead returns M16 and reads $1F25-$1F26 here. REP later normalizes both paths.
80:DBB1   8   8   BNE $80:DBDC      ; A nonzero result uses the other loop tail.
80:DBB3   8   8   REP #$21
80:DBB5  16   8   TDC
80:DBB6  16   8   ADC #$0040        ; Visit ascending slots, so later slots created here can still initialize on this pass.
80:DBB9  16   8   CMP #$1318
80:DBBC  16   8   BCC $80:DBA4      ; Stop before $1318.
80:DBBE  16   8   SEP #$30
80:DBC0   8   8   RTS
```

### 80:DBC1

Alternate weapon pass.

```asm
; Source    M   X   Instruction       Interpretation
80:DBC1   8   8   REP #$20
80:DBC3  16   8   LDA #$10D8
80:DBC6  16   8   TCD
80:DBC7  16   8   SEP #$30          ; Force byte accumulator and indexes.
80:DBC9   8   8   LDA $00
80:DBCB   8   8   BEQ $80:DBDC      ; Skip empty slots.
80:DBCD   8   8   BPL $80:DBD4      ; Positive active records bypass the controller.
80:DBCF   8   8   JSR $DBF9         ; A negative slot runs the ID dispatch without snapshotting positions.
80:DBD2   8   8   BRA $80:DBDC      ; Skip the submission-only path.
```

### 80:DBD4

Conditional resubmission and alternate tail.

```asm
; Source    M   X   Instruction       Interpretation
80:DBD4   8   8   LDA $0E
80:DBD6   8   8   BPL $80:DBDC      ; Only a negative +0E is resubmitted.
80:DBD8   8   8   JSL $02D636
80:DBDC   8   8   LDA $1F25
80:DBDF   8   8   BEQ $80:DBAE      ; Return to the ordinary tail if the mode clears.
80:DBE1   8   8   REP #$21
80:DBE3  16   8   TDC
80:DBE4  16   8   ADC #$0040
80:DBE7  16   8   CMP #$1318        ; Same exclusive slot bound.
80:DBEA  16   8   BCC $80:DBC6
80:DBEC  16   8   SEP #$30
80:DBEE   8   8   RTS
```

### 02:D636

Test a submitted arc against camera bounds.

```asm
; Source    M   X   Instruction       Interpretation
02:D636   8   8   REP #$20
02:D638  16   8   SEC
02:D639  16   8   LDA $05
02:D63B  16   8   SBC $1E5D
02:D63E  16   8   CLC
02:D63F  16   8   ADC #$0020
02:D642  16   8   CMP #$0140        ; Unsigned (X - cameraX + 32) must be below 320.
02:D645  16   8   BCS $02:D656
02:D647  16   8   SEC
02:D648  16   8   LDA $08
02:D64A  16   8   SBC $1E60
02:D64D  16   8   CLC
02:D64E  16   8   ADC #$0020
02:D651  16   8   CMP #$0120
02:D654  16   8   BCC $02:D65B      ; Unsigned (Y - cameraY + 32) must be below 288.
02:D656  16   8   SEP #$20
02:D658   8   8   STZ $0E           ; A miss clears +0E. The next motion pass can then stop the arc.
02:D65A   8   8   RTL
```

### 02:D65B

Mark an in-range arc for the presentation pass.

```asm
; Source    M   X   Instruction       Interpretation
02:D65B  16   8   SEP #$20
02:D65D   8   8   LDA #$81
02:D65F   8   8   STA $0E           ; Store $81. The next ordinary pass clears bit 7 only.
02:D661   8   8   SEP #$30
02:D663   8   8   LDX $12
02:D665   8   8   BPL $02:D669      ; Use nonnegative +12 directly.
02:D667   8   8   LDX #$0A          ; Negative selector falls back to $0A.
02:D669   8   8   JMP ($D66C,X)     ; Dispatch by byte offset. The arc seeded +12 with zero.
```

### 02:D7F3

Shared X integration, nonnegative velocity branch.

```asm
; Source    M   X   Instruction       Interpretation
02:D7F3   8   8   PHP
02:D7F4   8   8   REP #$21
02:D7F6  16   8   LDA $04
02:D7F8  16   8   ADC $1A           ; Add 8.8 speed at the fractional byte.
02:D7FA  16   8   STA $04
02:D7FC  16   8   SEP #$20
02:D7FE   8   8   BIT $1B
02:D800   8   8   BMI $02:D80A      ; Sign-extend velocity using +1B.
02:D802   8   8   LDA $06
02:D804   8   8   ADC #$00          ; Propagate carry into the top coordinate byte.
02:D806   8   8   STA $06
02:D808   8   8   PLP               ; Restore incoming flags.
```

### 02:D809

Return from positive X motion.

```asm
; Source    M   X   Instruction       Interpretation
02:D809   8   8   RTL               ; Byte caller.
```

### 02:D80A

Shared X integration, negative branch.

```asm
; Source    M   X   Instruction       Interpretation
02:D80A   8   8   LDA $06
02:D80C   8   8   ADC #$FF          ; Add $FF plus the incoming carry.
02:D80E   8   8   STA $06
02:D810   8   8   PLP               ; Restore caller status.
```

### 02:D811

Return from negative X motion.

```asm
; Source    M   X   Instruction       Interpretation
02:D811   8   8   RTL               ; Byte caller.
```

### 02:D812

Shared Y integration, nonnegative velocity branch.

```asm
; Source    M   X   Instruction       Interpretation
02:D812   8   8   PHP
02:D813   8   8   REP #$20
02:D815  16   8   LDA $07
02:D817  16   8   SEC
02:D818  16   8   SBC $1C           ; Y uses subtraction, opposite to X.
02:D81A  16   8   STA $07
02:D81C  16   8   SEP #$20
02:D81E   8   8   BIT $1D
02:D820   8   8   BMI $02:D82A      ; Negative +1D selects signed extension.
02:D822   8   8   LDA $09
02:D824   8   8   SBC #$00          ; Subtract the remaining borrow.
02:D826   8   8   STA $09
02:D828   8   8   PLP               ; Restore caller status.
```

### 02:D829

Return from nonnegative vertical motion.

```asm
; Source    M   X   Instruction       Interpretation
02:D829   8   8   RTL               ; Byte caller.
```

### 02:D82A

Shared Y integration, negative velocity branch.

```asm
; Source    M   X   Instruction       Interpretation
02:D82A   8   8   LDA $09
02:D82C   8   8   SBC #$FF          ; Subtract $FF with borrow.
02:D82E   8   8   STA $09
02:D830   8   8   PLP               ; Restore caller status.
```

### 02:D831

Return from negative vertical motion.

```asm
; Source    M   X   Instruction       Interpretation
02:D831   8   8   RTL               ; Byte caller.
```

### 00:8036

Establish the bank used for absolute data references.

```asm
; Source    M   X   Instruction       Interpretation
00:8036   8   8   SEP #$30          ; Startup forces byte registers.
00:8038   8   8   LDA #$06
00:803A   8   8   PHA
00:803B   8   8   PLB               ; Load DB with $06, used here as the data-bank assumption.
```

### 04:A44A

Reserve the player weapon record.

```asm
; Source    M   X   Instruction       Interpretation
04:A44A   8   8   JSL $02D8C4       ; Entry with byte registers. Allocator normalizes to M8, X16 on return.
```

### 04:A44E

Player launch path after allocation.

```asm
; Source    M   X   Instruction       Interpretation
04:A44E   8  16   BNE $04:A4C5      ; Failure exits before the selector routine.
04:A450   8  16   JSR $A4CA         ; Derive the weapon ID in the candidate slot.
04:A453   8  16   BEQ $04:A4C5      ; Zero result aborts activation.
04:A455   8  16   INC A
04:A456   8  16   STA $1F1E         ; Store the one-based ID.
04:A459   8  16   JSR $B829         ; Run weapon setup.
04:A45C   8  16   BIT $87
04:A45E   8  16   BVC $04:A470
04:A460   8  16   LDA #$40
04:A462   8  16   TRB $87
04:A464   8  16   LDA $33
04:A466   8  16   CMP #$12
04:A468   8  16   BEQ $04:A470
04:A46A   8  16   LDA #$03
04:A46C   8  16   JSL $01802B
04:A470   8  16   LDA $3D
04:A472   8  16   BNE $04:A4C5      ; Another guard before activation.
04:A474   8  16   INC $35           ; Player +35 coincides with $0A0D for D=$09D8.
04:A476   8  16   INC $0000,X       ; Activate the chosen slot.
04:A479   8  16   STZ $0018,X
04:A47C   8  16   LDA $59
04:A47E   8  16   BEQ $04:A485
04:A480   8  16   LDA $A9
04:A482   8  16   STA $0018,X
04:A485   8  16   LDY #$0000
04:A488   8  16   LDA $33
04:A48A   8  16   BNE $04:A48E      ; Special weapons keep the zero parameter.
04:A48C   8  16   LDY $B6
04:A48E   8  16   TYA
04:A48F   8  16   STA $000B,X       ; Store the parent parameter in +0B.
```

### 04:A4C5

Finish or abort the launch.

```asm
; Source    M   X   Instruction       Interpretation
04:A4C5   8  16   SEP #$10          ; Restore byte indexes after the allocator.
04:A4C7   8   8   STZ $59           ; Clear the charge input.
04:A4C9   8   8   RTS
```

### 04:A4CA

Select a player shot with a dedicated Triad gate.

```asm
; Source    M   X   Instruction       Interpretation
04:A4CA   8  16   LDA $59
04:A4CC   8  16   BEQ $04:A4F7
04:A4CE   8  16   CMP #$01
04:A4D0   8  16   BEQ $04:A4F7
04:A4D2   8  16   LDA $33
04:A4D4   8  16   BEQ $04:A4F7      ; Zero weapon selection uses the default path.
04:A4D6   8  16   CMP #$04
04:A4D8   8  16   BEQ $04:A4F0
04:A4DA   8  16   CMP #$10
04:A4DC   8  16   BEQ $04:A4F0
04:A4DE   8  16   CMP #$06
04:A4E0   8  16   BEQ $04:A4F3      ; Selection $06 goes to the +3C guard.
04:A4E2   8  16   CMP #$12
04:A4E4   8  16   BEQ $04:A4F3
04:A4E6   8  16   LDA $35
04:A4E8   8  16   BNE $04:A4F0
04:A4EA   8  16   LDA $7D
04:A4EC   8  16   ORA $AA
04:A4EE   8  16   BEQ $04:A4F7      ; Alternate route to selection.
04:A4F0   8  16   LDA #$00          ; Return zero on rejection.
04:A4F2   8  16   RTS
```

### 04:A4F3

Choose a candidate, then override from the special-weapon directory.

```asm
; Source    M   X   Instruction       Interpretation
04:A4F3   8  16   LDA $3C
04:A4F5   8  16   BNE $04:A4F0      ; Reject a nonzero +3C for the guarded path.
04:A4F7   8  16   TXY               ; Preserve the reserved slot in Y.
04:A4F8   8  16   LDA $B6
04:A4FA   8  16   ASL A
04:A4FB   8  16   ASL A
04:A4FC   8  16   STA $0006
04:A4FF   8  16   LDA $59
04:A501   8  16   LSR A
04:A502   8  16   CLC
04:A503   8  16   ADC $0006
04:A506   8  16   TAX
04:A507   8  16   LDA $B336,X       ; First compute a default selector.
04:A50A   8  16   STA $000A,Y
04:A50D   8  16   BNE $04:A51C
04:A50F   8  16   LDA $55
04:A511   8  16   BEQ $04:A51C
04:A513   8  16   LDA $63
04:A515   8  16   BNE $04:A51C
04:A517   8  16   LDA #$06
04:A519   8  16   STA $000A,Y
04:A51C   8  16   LDA #$00
04:A51E   8  16   STA $0012,Y
04:A521   8  16   LDA $33
04:A523   8  16   BEQ $04:A54A      ; No special weapon skips the override.
04:A525   8  16   SEP #$20
04:A527   8  16   LDA $AC
04:A529   8  16   BIT #$08
04:A52B   8  16   BNE $04:A534      ; Bit 3 bypasses the debit helper.
04:A52D   8  16   LDA $59
04:A52F   8  16   JSR $A55A         ; Normal debit path supplies the row offset.
04:A532   8  16   BCS $04:A553      ; Carry set aborts.
04:A534   8  16   LDA $33
04:A536   8  16   CMP #$12
04:A538   8  16   BEQ $04:A54A      ; Selection $12 itself bypasses the table. That player value differs from the actor ID.
04:A53A   8  16   LDA $33
04:A53C   8  16   LSR A             ; Use half the player selection as a byte index.
04:A53D   8  16   CLC
04:A53E   8  16   ADC $0004         ; Add the row displacement.
04:A541   8  16   TAX
04:A542   8  16   LDA $B38B,X       ; For player +33=$06 and row $0B, $06:B399 contains $12. Row zero gives $09.
04:A545   8  16   BMI $04:A553      ; Negative entries reject.
04:A547   8  16   STA $000A,Y       ; Write the local actor ID.
04:A54A   8  16   LDA #$00
04:A54C   8  16   STA $0012,Y
04:A54F   8  16   LDA $000A,Y
04:A552   8  16   TYX               ; Restore the slot to X.
04:A553   8  16   SEP #$20
04:A555   8  16   RTS
```

### 04:A55A

Compute the row on the ordinary spending path.

```asm
; Source    M   X   Instruction       Interpretation
04:A55A   8  16   PHY
04:A55B   8  16   PHP
04:A55C   8  16   REP #$20
04:A55E  16  16   SEP #$10
04:A560  16   8   AND #$00FF
04:A563  16   8   STA $0006         ; Save the charge input.
04:A566  16   8   LDX $0A0B
04:A569  16   8   BEQ $04:A5D0      ; A zero weapon index skips both charges.
04:A56B  16   8   LDA $B352,X
04:A56E  16   8   STA $0002
04:A571  16   8   LDA $1FD1
04:A574  16   8   AND #$0005
04:A577  16   8   CMP #$0005
04:A57A  16   8   BNE $04:A57F      ; Only the exact masked result 5 halves this first cost.
04:A57C  16   8   LSR $0002
04:A57F  16   8   LDA $1FB9,X
04:A582  16   8   AND #$3FFF
04:A585  16   8   BEQ $04:A5D4      ; Zero masked energy rejects.
04:A587  16   8   SEC
04:A588  16   8   SBC $0002
04:A58B  16   8   BPL $04:A590      ; BPL tests bit 15 of the subtraction. Clamp a negative result to zero.
04:A58D  16   8   LDA #$0000
04:A590  16   8   ORA #$C000
04:A593  16   8   STA $1FB9,X
04:A596  16   8   STZ $0004         ; Default row starts at offset zero.
04:A599  16   8   LDA $0006
04:A59C  16   8   AND #$00FF
04:A59F  16   8   CMP #$0004
04:A5A2  16   8   BNE $04:A5D0      ; Only charge value 4 selects the additional cost.
04:A5A4  16   8   LDA $B368,X
04:A5A7  16   8   STA $0002
04:A5AA  16   8   LDA $1FD1
04:A5AD  16   8   BIT #$0001
04:A5B0  16   8   BEQ $04:A5B5      ; Bit 0 halves this component.
04:A5B2  16   8   LSR $0002
04:A5B5  16   8   LDA $1FB9,X
04:A5B8  16   8   AND #$3FFF
04:A5BB  16   8   SEC
04:A5BC  16   8   SBC $0002
04:A5BF  16   8   BPL $04:A5C4      ; Clamp on N set again.
04:A5C1  16   8   LDA #$0000
04:A5C4  16   8   ORA #$C000
04:A5C7  16   8   STA $1FB9,X
04:A5CA  16   8   LDA #$000B
04:A5CD  16   8   STA $0004         ; Select the second eleven-byte row.
04:A5D0  16   8   PLP               ; Restore the selector caller's M8, X16.
```

### 04:A5D1

Resume the selector.

```asm
; Source    M   X   Instruction       Interpretation
04:A5D1   8  16   PLY
04:A5D2   8  16   CLC               ; Clear carry to continue.
04:A5D3   8  16   RTS
```

### 04:A5D4

Restore the status on the zero-energy path.

```asm
; Source    M   X   Instruction       Interpretation
04:A5D4  16   8   PLP               ; Pop the flags saved before widening A.
```

### 04:A5D5

Signal zero energy.

```asm
; Source    M   X   Instruction       Interpretation
04:A5D5   8  16   PLY
04:A5D6   8  16   SEP #$03          ; Set Z and carry to reject the request.
04:A5D8   8  16   RTS
```

## Sources

- `EnemyExtractor/PlayerWeaponExtractor.TriadThunder.cs`
- `docs/parity/x3-triad-thunder/README.md`
- `XSharp/Engine/Entities/Weapons/X3TriadThunderWeapon.cs`
- `XSharp/Engine/Players/X3TriadCharged.cs`
- `XSharp.Tests/TriadThunderChargedTests.cs`

## Open questions

- Static review only. No live trace of partially occupied slots, interruption, corner collisions, or subsequent motion after support. The relevant check is a reversed X speed entering vertical contact with bit 2 set and bit 3 clear.
- The arc dispatch at $01:B29F starts at $B2B1. The adjacent code at $B2A5 is absent from those three words. XSharp's extra Phase 0 update before attachment may affect ordering. Establish actual slot timing before changing it.
- XSharp compares complete cast flags to $20 and $40. The ROM uses bit tests, but the reviewed pose sequence supplies those markers separately. No combined-marker case is established.
- Bank $06 is the startup data bank. The effect of a word read at $80:DBAE following the M16 arc initialization return, the $AC bit-3 debit bypass, other users of the $E076 word, external collision response and final damage consumers are outside this trace. The parent box offset consists of two separate byte writes.
