# X1 — Factory actor $2A particle batches in the type 1 pool

X1 USA revision zero. No type 1 selector $28 or type 3 actor $2A appears directly in the supplied placement tuples. Stage $04 has nine type 2 factory events $1C. Six at Y=523 use parameter three and three at Y=265 use zero. They can create regular actor $2A, whose bank $87 helper at $9EF2 requests four type 1 effects per call. The routine at $83:F40F consumes six parallel parameter columns in bank $86. Parent variant and facing affect different properties. Variant controls the resource and sequence mapping, while facing chooses the terminal batch of indices. Motion starts on the setup visit, with acceleration applied first. Every full visit advances even when frame and index parity suppress presentation. A batch has two particles of each index parity if all four allocations succeed. The parent need not remain live after copying coordinates and flags.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 1 selector $28 direct page | +$00 | 1 | Allocation increments a zero active byte to one. The alternate scan treats that positive byte as presentation-only. | `87:9EFC`, `80:D363`, `80:D388`, `80:D38C`, `82:839A` |
| Type 1 selector $28 direct page | +$01 | 1 | One-time latch. Zero required by the allocator, incremented on first update and reset on release. | `82:82D8`, `83:F40F`, `83:F413`, `82:839A` |
| Type 1 selector $28 direct page | +$02 | 1 | Variant. Zero selects $42 and raw sequence values. Nonzero selects $45 and adjusted values. | `87:9F10`, `87:9F18`, `83:F415`, `83:F426`, `83:F434`, `82:839C` |
| Type 1 selector $28 direct page | +$04 | 3 | X position with a fractional low byte and integer word at +$05. Parent copy and initialization offset affect only the integer. | `87:9F3B`, `83:F465`, `83:F467`, `82:820D`, `82:8211` |
| Type 1 selector $28 direct page | +$07 | 3 | Y position with a fractional low byte and integer word at +$08. Parent copy and initialization offset affect only the integer. | `87:9F40`, `83:F478`, `83:F47A`, `82:8080`, `82:8225`, `82:8227`, `82:823A` |
| Type 1 selector $28 direct page | +$0A | 1 | Type 1 selector $28. Both scheduler paths double this byte. | `87:9F01`, `80:D36B`, `80:D392` |
| Type 1 selector $28 direct page | +$0B | 1 | Unsigned table index and presentation parity. Each batch assigns a base plus descending Y. | `87:9F09`, `83:F424`, `83:F43F`, `83:F48F` |
| Type 1 selector $28 direct page | +$0E | 1 | Display bit seven cleared before logic and tested during the alternate scan. | `80:D369`, `80:D390`, `80:D39B`, `82:839E` |
| Type 1 selector $28 direct page | +$11 | 1 | Flags formed by OR of parent +$34 and +$11. | `87:9F1B`, `87:9F1D`, `87:9F1F` |
| Type 1 selector $28 direct page | +$16 | 1 | Resource selector $42 or $45 assigned during setup. | `83:F41B`, `83:F422` |
| Type 1 selector $28 direct page | +$18 | 1 | Mapping byte copied from $7F8245 or $7F8247 according to parent variant. | `87:9F26`, `87:9F2A`, `87:9F30`, `87:9F34` |
| Type 1 selector $28 direct page | +$1A | 2 | Signed 8.8 X velocity built from a signed high byte and zero fraction. | `83:F449`, `83:F44B`, `82:820F` |
| Type 1 selector $28 direct page | +$1C | 2 | Signed 8.8 vertical speed. Gravity reduces this word before position integration. | `83:F450`, `83:F452`, `82:81F1`, `82:81F7` |
| Type 1 selector $28 direct page | +$1E | 1 | Unsigned acceleration byte, separated from the neighboring byte by a word mask. | `83:F441`, `83:F444`, `82:81EC`, `82:81EE` |
| Low WRAM | $0B9C | 1 | Low bit selects alternate presentation sets, leaving updates and culling active for both. | `83:F48C`, `83:F48F`, `83:F491` |
| Low WRAM | $1F17 | 1 | Scheduler mode for the type 1 pool. | `80:D293` |
| Type 3 $2A parent direct page | +$0B | 1 | Parent variant controls child mode and runtime mapping, independent of the child table index. | `83:FF30`, `87:9BED`, `87:9F0C`, `87:9F22` |
| Type 3 $2A parent direct page | +$11 | 1 | Parent facing bit six chooses the terminal batch index range. The full byte also contributes to child flags. | `87:9B89`, `87:9B8B`, `87:9F1D` |
| Type 3 $2A parent direct page | +$34 | 1 | Saved flags ORed into each child. | `87:9C09`, `87:9F1B` |
| Type 3 $2A parent direct page | +$3B | 1 | Nonzero enters the terminal burst path without the damage check. | `87:9BEB`, `87:9B75`, `87:9B77`, `87:9BA7` |
| Type 3 $2A parent direct page | +$38 | 1 | A special response inhibits the surface burst after +$2E is rechecked. | `87:9F78`, `87:9CE3`, `87:9CE5` |
| Type 3 $2A parent direct page | +$39 | 1 | Latched on the separate contact route and tested when deciding parent sequence changes. | `87:A00D`, `87:9CD6` |
| Low WRAM | $0000 | 1 | Batch base index. The free slot search leaves this byte intact. Subsequent motion code reuses scratch after the batch. | `87:9B91`, `87:9B9B`, `87:9CFA`, `87:A01B`, `87:9F06`, `82:822B` |
| Type 3 $2A parent direct page | +$35 | 1 | Phase six checks this byte for zero before the contact query, then increments it on success. | `87:9D91`, `87:9D93`, `87:A009` |
| Type 3 $2A parent direct page | +$27 | 1 | Low seven bits after a reported hit gate the terminal batch. | `87:9B79`, `87:9B83`, `87:9B85`, `87:9B87` |
| Program data in DB $86 | $86DFB1 | 17 | Sequence source. One byte per index. Observed range 5 to 8. | `83:F42A`, `83:F430` |
| Program data in DB $86 | $86DFC2 | 17 | Signed horizontal displacement in pixels. One byte per index. Observed range -31 to 21. | `83:F456`, `83:F459`, `83:F461` |
| Program data in DB $86 | $86DFD3 | 17 | Signed vertical displacement in pixels. One byte per index. Observed range -5 to 20. | `83:F469`, `83:F46C`, `83:F474` |
| Program data in DB $86 | $86DFE4 | 17 | Signed X speed in pixels per visit. One byte per index. Observed range -3 to 4. | `83:F446`, `83:F449` |
| Program data in DB $86 | $86DFF5 | 17 | Y speed in pixels per visit, positive upward. One byte per index. Observed range 0 to 5. | `83:F44D`, `83:F450` |
| Program data in DB $86 | $86E006 | 17 | Acceleration in units of 1/256 pixel per squared visit. One byte per index. Observed range 56 to 72. | `83:F441`, `83:F444` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F41F` | `13 F5` | `80` | `80:F513` | `80:D36F` | Same program-bank word at $F3CF plus twice $28, selected by this dispatch. |
| `80:F41F` | `13 F5` | `80` | `80:F513` | `80:D396` | Same program-bank word at $F3CF plus twice $28, selected by this dispatch. |
| `80:F514` | `0F F4 83` | encoded | `83:F40F` | `80:F513` | Long operand of the shared bridge in bank $80. |
| `80:F947` | `99 FA` | `80` | `80:FA99` | `80:D55A` | Regular actor selector $2A at $80:F8F3 plus $54. |
| `80:FA9A` | `70 9B 87` | encoded | `87:9B70` | `80:FA99` | Regular actor entry in bank $87. |
| `87:9EF7` | `D3 82 82` | encoded | `82:82D3` | `87:9EF6` | Correct allocator for the type 1 pool. |
| `87:9BDF` | `EB 9B` | `87` | `87:9BEB` | `87:9B72` | Initialize parent. Offset $00 in a program-bank word table. |
| `87:9BE1` | `67 9C` | `87` | `87:9C67` | `87:9B72` | Parent motion and surface event. Offset $02 in a program-bank word table. |
| `87:9BE3` | `0A 9D` | `87` | `87:9D0A` | `87:9B72` | Phase four. Offset $04 in a program-bank word table. |
| `87:9BE5` | `75 9D` | `87` | `87:9D75` | `87:9B72` | Phase six. Offset $06 in a program-bank word table. |
| `87:9BE7` | `4E 9E` | `87` | `87:9E4E` | `87:9B72` | Phase eight. Offset $08 in a program-bank word table. |
| `87:9BE9` | `96 9E` | `87` | `87:9E96` | `87:9B72` | Parent phase $0A. Offset $0A in a program-bank word table. |
| `87:9BA1` | `F2 9E` | `87` | `87:9EF2` | `87:9BA0` | Facing-specific terminal batch. |
| `87:9D00` | `F2 9E` | `87` | `87:9EF2` | `87:9CFF` | Surface response batch. |
| `87:A021` | `F2 9E` | `87` | `87:9EF2` | `87:A020` | Contact response batch. |
| `87:9CE1` | `49 9F` | `87` | `87:9F49` | `87:9CE0` | Recheck the surface response. |
| `87:9FCC` | `7E 9B 84` | encoded | `84:9B7E` | `87:9FCB` | Parent contact query. |
| `83:FF09` | `21 83 82` | encoded | `82:8321` | `83:FF08` | Regular $40-byte actor allocator, before any $20-byte particle requests. |
| `87:9D27` | `CB 9F` | `87` | `87:9FCB` | `87:9D26` | Parent contact gate before the randomized burst. |
| `87:9D99` | `CB 9F` | `87` | `87:9FCB` | `87:9D98` | Parent contact gate before the randomized burst. |
| `83:F41E` | `24 F4` | `83` | `83:F424` | `83:F41D` | Common initialization sequence selection. |
| `83:F42E` | `3B F4` | `83` | `83:F43B` | `83:F42D` | Direct base-mode sequence. |
| `83:F43C` | `07 8F 84` | encoded | `84:8F07` | `83:F43B` | Select sequence. |
| `83:F47F` | `EA 8E 84` | encoded | `84:8EEA` | `83:F47E` | Advance sequence. |
| `83:F483` | `E8 81 82` | encoded | `82:81E8` | `83:F482` | Gravity and two-axis integration. |
| `83:F487` | `6E 80 82` | encoded | `82:806E` | `83:F486` | Carry set on failure of either axis. |
| `83:F495` | `B4 80 82` | encoded | `82:80B4` | `83:F494` | Long presentation tail. |
| `83:F499` | `98 83 82` | encoded | `82:8398` | `83:F498` | Long release tail. |
| `83:F42B` | `B1 DF` | `86` | `86:DFB1` | `83:F42A` | Base sequence. Absolute indexed operand with DB=$86. Byte stride over parameter indices $00 through $10. |
| `83:F431` | `B1 DF` | `86` | `86:DFB1` | `83:F430` | Alternate source sequence. Absolute indexed operand with DB=$86. Byte stride over parameter indices $00 through $10. |
| `83:F457` | `C2 DF` | `86` | `86:DFC2` | `83:F456` | Signed X offset. Absolute indexed operand with DB=$86. Byte stride over parameter indices $00 through $10. |
| `83:F46A` | `D3 DF` | `86` | `86:DFD3` | `83:F469` | Signed Y offset. Absolute indexed operand with DB=$86. Byte stride over parameter indices $00 through $10. |
| `83:F447` | `E4 DF` | `86` | `86:DFE4` | `83:F446` | Signed horizontal speed high byte. Absolute indexed operand with DB=$86. Byte stride over parameter indices $00 through $10. |
| `83:F44E` | `F5 DF` | `86` | `86:DFF5` | `83:F44D` | Vertical speed high byte. Absolute indexed operand with DB=$86. Byte stride over parameter indices $00 through $10. |
| `83:F442` | `06 E0` | `86` | `86:E006` | `83:F441` | Unsigned gravity step. Absolute indexed operand with DB=$86. Byte stride over parameter indices $00 through $10. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:801B

Data bank setup

```asm
; Source    M   X   Instruction       Interpretation
80:801B   8   8   LDA #$86
80:801D   8   8   PHA
80:801E   8   8   PLB               ; Install $86 as default data bank for absolute reads.
```

### 80:D35B

Normal type 1 scan

```asm
; Source    M   X   Instruction       Interpretation
80:D35B   8   8   REP #$20
80:D35D  16   8   LDA #$1928
80:D360  16   8   TCD               ; Begin at direct page $1928.
80:D361  16   8   SEP #$30
80:D363   8   8   LDA $00
80:D365   8   8   BEQ $80:D372      ; Zero active byte skips the record.
80:D367   8   8   LDA #$80
80:D369   8   8   TRB $0E           ; Clear bit seven of +$0E.
80:D36B   8   8   LDA $0A           ; Read pool-local selector.
80:D36D   8   8   ASL A             ; Multiply by two in A8.
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; Indexed JSR via the program bank word table.
80:D372   8   8   REP #$21
80:D374  16   8   TDC
80:D375  16   8   ADC #$0020        ; Advance $20 bytes.
80:D378  16   8   CMP #$1D08
80:D37B  16   8   BCC $80:D360      ; Stop at $1D08 after 31 records.
80:D37D  16   8   SEP #$30
80:D37F   8   8   RTS
```

### 80:D380

Alternate scan

```asm
; Source    M   X   Instruction       Interpretation
80:D380   8   8   REP #$20
80:D382  16   8   LDA #$1928
80:D385  16   8   TCD
80:D386  16   8   SEP #$30
80:D388   8   8   LDA $00
80:D38A   8   8   BEQ $80:D3A3      ; Empty slots skip both paths.
80:D38C   8   8   BPL $80:D39B      ; Positive active bytes skip controller logic.
80:D38E   8   8   LDA #$80
80:D390   8   8   TRB $0E           ; Clear display bit before dispatching a negative header.
80:D392   8   8   LDA $0A           ; Fetch the same selector.
80:D394   8   8   ASL A
80:D395   8   8   TAX
80:D396   8   8   JSR ($F3CF,X)     ; Use the same program-bank table.
80:D399   8   8   BRA $80:D3A3      ; Continue after the alternate presentation path.
```

### 80:D39B

Alternate presentation and common stride

```asm
; Source    M   X   Instruction       Interpretation
80:D39B   8   8   LDA $0E           ; Check display flags.
80:D39D   8   8   BPL $80:D3A3
80:D39F   8   8   JSL $8280B4       ; Finalize only for negative +$0E.
80:D3A3   8   8   REP #$21          ; Advance within the same slot range.
80:D3A5  16   8   TDC
80:D3A6  16   8   ADC #$0020
80:D3A9  16   8   CMP #$1D08
80:D3AC  16   8   BCC $80:D385
80:D3AE  16   8   SEP #$30
80:D3B0   8   8   RTS
```

### 80:F513

Type 1 selector $28 bridge

```asm
; Source    M   X   Instruction       Interpretation
80:F513   8   8   JSL $83F40F       ; Enter the controller using a three-byte address.
80:F517   8   8   RTS               ; Return to the caller after the long return.
```

### 82:82D3

Type 1 free slot search

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8   8   REP #$30
82:82D5  16  16   LDX #$1928        ; Start at $1928.
82:82D8  16  16   LDA $0000,X       ; Require the whole header word to be zero.
82:82DB  16  16   BEQ $82:833B      ; Success transfers to the common Z-set exit.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020        ; Walk in $20-byte steps.
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08        ; Stop before $1D08.
82:82E6  16  16   BCC $82:82D8
82:82E8  16  16   SEP #$20
82:82EA   8  16   LDA #$01          ; Failure returns one with A8 and X16.
82:82EC   8  16   RTL
```

### 82:833B

Successful allocation

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set Z and restore A8 while preserving X16.
82:833D   8  16   RTL
```

### 82:8398

Common slot release

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20
82:839A  16   8   STZ $00           ; Clear activity and initialization flag.
82:839C  16   8   STZ $02           ; Clear mode and neighbor.
82:839E  16   8   STZ $0E           ; Clear display and animation status.
82:83A0  16   8   SEP #$20
82:83A2   8   8   RTL               ; Return to the bridge.
```

### 80:D293

Type 1 scheduler choice

```asm
; Source    M   X   Instruction       Interpretation
80:D293   8   8   LDX $1F17         ; Check $1F17 after the ordinary actor scan.
80:D296   8   8   BEQ $80:D29D
80:D298   8   8   JSR $D380         ; Nonzero selects the alternate path.
80:D29B   8   8   BRA $80:D2A0      ; Bypass the normal scan on return.
```

### 80:D29D

Normal type 1 scheduler choice

```asm
; Source    M   X   Instruction       Interpretation
80:D29D   8   8   JSR $D35B         ; Zero selects the full update.
```

### 80:D556

Producer dispatch

```asm
; Source    M   X   Instruction       Interpretation
80:D556   8   8   LDA $0A           ; Read identity in the separate type 3 pool.
80:D558   8   8   ASL A
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Type 3 ID $2A uses $80:F947.
```

### 80:FA99

Producer bridge

```asm
; Source    M   X   Instruction       Interpretation
80:FA99   8   8   JSL $879B70       ; Call the actor that emits the four-record batches.
80:FA9D   8   8   RTS
```

### 87:9EF2

Particle batch allocator

```asm
; Source    M   X   Instruction       Interpretation
87:9EF2   8   8   REP #$10          ; Widen indices. First visit enters with byte Y, retries with word Y.
87:9EF4   8  16   SEP #$20          ; Force A8 on both paths.
87:9EF6   8  16   JSL $8282D3       ; Ask for a $20-byte record. The allocator preserves Y and absolute scratch $0000.
```

### 87:9EFA

Initialize one effect

```asm
; Source    M   X   Instruction       Interpretation
87:9EFA   8  16   BNE $87:9F46      ; Stop immediately on failure. Prior successes stay active.
87:9EFC   8  16   INC $0000,X       ; Mark the new record active.
87:9EFF   8  16   LDA #$28
87:9F01   8  16   STA $000A,X       ; Install type 1 ID $28.
87:9F04   8  16   TYA
87:9F05   8  16   CLC
87:9F06   8  16   ADC $0000         ; Add the countdown low byte to the saved base index.
87:9F09   8  16   STA $000B,X       ; Child parameter selects all six motion and sequence columns.
87:9F0C   8  16   LDA $0B
87:9F0E   8  16   BEQ $87:9F16      ; Zero parent variant takes the explicit clear path.
87:9F10   8  16   INC $0002,X       ; Otherwise increment the child variant byte in place.
87:9F13   8  16   JMP $9F1B
```

### 87:9F16

Common flags and first mapping

```asm
; Source    M   X   Instruction       Interpretation
87:9F16   8  16   LDA #$00
87:9F18   8  16   STA $0002,X       ; Explicitly clear mode for a base parent.
87:9F1B   8  16   LDA $34
87:9F1D   8  16   ORA $11           ; Combine parent saved flags with current flags.
87:9F1F   8  16   STA $0011,X       ; Copy flags into this child.
87:9F22   8  16   LDA $0B
87:9F24   8  16   BNE $87:9F30      ; Nonzero parent variant selects the other runtime mapping.
87:9F26   8  16   LDA $7F8245
87:9F2A   8  16   STA $0018,X       ; Copy the byte at $7F8245.
87:9F2D   8  16   JMP $9F37
```

### 87:9F30

Copy coordinates and try the next index

```asm
; Source    M   X   Instruction       Interpretation
87:9F30   8  16   LDA $7F8247
87:9F34   8  16   STA $0018,X       ; Alternate mapping comes from $7F8247.
87:9F37   8  16   REP #$20
87:9F39  16  16   LDA $05
87:9F3B  16  16   STA $0005,X       ; Copy the parent integer X word only.
87:9F3E  16  16   LDA $08
87:9F40  16  16   STA $0008,X       ; Copy its integer Y word only.
87:9F43  16  16   DEY               ; Decrement Y from three through zero to $FFFF.
87:9F44  16  16   BPL $87:9EF2      ; Try another allocation while Y is nonnegative.
87:9F46  16  16   SEP #$30          ; Restore byte widths on both completion and failure.
87:9F48   8   8   RTS
```

### 87:9B70

Parent phase dispatch and terminal burst

```asm
; Source    M   X   Instruction       Interpretation
87:9B70   8   8   LDX $01
87:9B72   8   8   JSR ($9BDF,X)     ; Regular actor dispatch via even phase bytes.
87:9B75   8   8   LDA $3B
87:9B77   8   8   BNE $87:9B89      ; A nonzero +$3B immediately requests a burst.
87:9B79   8   8   LDA $27
87:9B7B   8   8   BEQ $87:9BD0      ; A zero health byte skips the damage check.
87:9B7D   8   8   JSL $849B43
87:9B81   8   8   BEQ $87:9BBB
87:9B83   8   8   LDA $27
87:9B85   8   8   AND #$7F
87:9B87   8   8   BNE $87:9BB3      ; Nonzero low health after a reported hit avoids the burst.
87:9B89   8   8   LDA $11
87:9B8B   8   8   AND #$40          ; Facing bit six chooses the base.
87:9B8D   8   8   BNE $87:9B99
87:9B8F   8   8   LDA #$09
87:9B91   8   8   STA $0000         ; With bit clear, use base nine.
87:9B94   8   8   LDY #$03
87:9B96   8   8   JMP $9BA0         ; Jump into the shared Y=3 batch call.
```

### 87:9B99

Other facing and burst exit

```asm
; Source    M   X   Instruction       Interpretation
87:9B99   8   8   LDA #$0D
87:9B9B   8   8   STA $0000         ; Set base thirteen for bit six set.
87:9B9E   8   8   LDY #$03          ; Ask for four particles.
87:9BA0   8   8   JSR $9EF2         ; Emit descending indices 12..9 or 16..13 in decimal.
87:9BA3   8   8   JSL $84A4AB
87:9BA7   8   8   LDA $3B
87:9BA9   8   8   BNE $87:9BB1      ; The +$3B route skips the following service.
87:9BAB   8   8   LDA #$01
87:9BAD   8   8   JSL $84A37F
87:9BB1   8   8   BRA $87:9BDA      ; Branch to parent release.
```

### 87:9BDA

Destroy actor after burst

```asm
; Source    M   X   Instruction       Interpretation
87:9BDA   8   8   JSL $828398       ; Release the parent slot regardless of batch completeness. The children received values, with no owner address installed by this path.
87:9BDE   8   8   RTL
```

### 87:9CC4

Surface response batch

```asm
; Source    M   X   Instruction       Interpretation
87:9CC4   8   8   JSL $8491BE
87:9CC8   8   8   LDA $2E
87:9CCA   8   8   CMP #$00
87:9CCC   8   8   BEQ $87:9D05      ; Zero +$2E skips this branch.
87:9CCE   8   8   LDA #$08
87:9CD0   8   8   STA $01           ; Initially select phase eight.
87:9CD2   8   8   LDA $0B
87:9CD4   8   8   BNE $87:9CE0
87:9CD6   8   8   LDA $39
87:9CD8   8   8   BNE $87:9CE0
87:9CDA   8   8   LDA #$01
87:9CDC   8   8   JSL $848F07
87:9CE0   8   8   JSR $9F49         ; Recheck response codes.
87:9CE3   8   8   LDA $38
87:9CE5   8   8   BNE $87:9D09      ; A nonzero +$38 suppresses the ordinary burst.
87:9CE7   8   8   REP #$20
87:9CE9  16   8   LDA #$0300
87:9CEC  16   8   STA $1C           ; Set parent vertical velocity to $0300.
87:9CEE  16   8   SEP #$20
87:9CF0   8   8   LDA #$C0
87:9CF2   8   8   STA $1E           ; Set parent acceleration $C0.
87:9CF4   8   8   JSL $849086
87:9CF8   8   8   AND #$07          ; Use the random low three bits as base zero through seven.
87:9CFA   8   8   STA $0000
87:9CFD   8   8   LDY #$03          ; Request four.
87:9CFF   8   8   JSR $9EF2         ; Emit base+3 down to base, giving possible indices 0..10.
87:9D02   8   8   JMP $9D09
```

### 87:9D05

No surface response

```asm
; Source    M   X   Instruction       Interpretation
87:9D05   8   8   JSL $848EEA       ; Advance sequence.
87:9D09   8   8   RTS               ; Return to the parent phase caller.
```

### 87:9F49

Special response filter

```asm
; Source    M   X   Instruction       Interpretation
87:9F49   8   8   STZ $2F
87:9F4B   8   8   JSL $8491BE
87:9F4F   8   8   LDA $2E
87:9F51   8   8   CMP #$00
87:9F53   8   8   BEQ $87:9F7D      ; Zero takes a separate path.
87:9F55   8   8   CMP #$3E          ; Codes $3E, $33 or $3F set the suppression flag.
87:9F57   8   8   BEQ $87:9F61
87:9F59   8   8   CMP #$33
87:9F5B   8   8   BEQ $87:9F61
87:9F5D   8   8   CMP #$3F
87:9F5F   8   8   BNE $87:9F7A
87:9F61   8   8   LDA #$0A
87:9F63   8   8   STA $01           ; Override parent phase with $0A.
87:9F65   8   8   REP #$20
87:9F67  16   8   LDA #$FFA0
87:9F6A  16   8   STA $1C
87:9F6C  16   8   SEP #$20
87:9F6E   8   8   LDA #$10
87:9F70   8   8   STA $1E
87:9F72   8   8   LDA #$07
87:9F74   8   8   STA $33
87:9F76   8   8   LDA #$01
87:9F78   8   8   STA $38           ; Mark the special response before the caller checks +$38.
87:9F7A   8   8   LDA #$01
87:9F7C   8   8   RTS
```

### 87:9FCB

Contact gate for the other randomized batch

```asm
; Source    M   X   Instruction       Interpretation
87:9FCB   8   8   JSL $849B7E
87:9FCF   8   8   BEQ $87:A024      ; Require a nonzero service result.
87:9FD1   8   8   CMP #$39          ; Require code $39.
87:9FD3   8   8   BNE $87:A024
87:9FD5   8   8   REP #$10
87:9FD7   8  16   LDX $0000         ; Read the returned slot address.
87:9FDA   8  16   LDA $0001,X
87:9FDD   8  16   CMP #$06          ; Its +$01 byte must be six.
87:9FDF   8  16   BNE $87:A024
87:9FE1   8  16   SEP #$10
87:9FE3   8   8   LDA $0B
87:9FE5   8   8   BNE $87:9FEC
87:9FE7   8   8   LDA #$04
87:9FE9   8   8   JMP $9FEE         ; Base variant selects sequence four.
```

### 87:9FEC

Parent change on contact

```asm
; Source    M   X   Instruction       Interpretation
87:9FEC   8   8   LDA #$01          ; Alternate variant selects sequence one.
87:9FEE   8   8   JSL $848F07
87:9FF2   8   8   LDA $0B
87:9FF4   8   8   BNE $87:A000
87:9FF6   8   8   REP #$20
87:9FF8  16   8   LDA #$CE20
87:9FFB  16   8   STA $20           ; Base variant uses descriptor $CE20.
87:9FFD  16   8   JMP $A007
```

### 87:A000

Contact batch

```asm
; Source    M   X   Instruction       Interpretation
87:A000   8   8   REP #$20
87:A002  16   8   LDA #$CE34
87:A005  16   8   STA $20           ; Alternate variant uses descriptor $CE34.
87:A007  16   8   SEP #$20
87:A009   8   8   INC $35           ; Increment parent +$35.
87:A00B   8   8   LDA #$01
87:A00D   8   8   STA $39           ; Set parent +$39.
87:A00F   8   8   LDA #$3E
87:A011   8   8   JSL $8088A2
87:A015   8   8   JSL $849086
87:A019   8   8   AND #$07          ; Draw another base in 0..7.
87:A01B   8   8   STA $0000
87:A01E   8   8   LDY #$03          ; Request four.
87:A020   8   8   JSR $9EF2         ; Share the descending allocation loop.
87:A023   8   8   RTS
```

### 80:D271

Regular actor scan precedes the effect pass

```asm
; Source    M   X   Instruction       Interpretation
80:D271   8   8   JSR $D500         ; The ordinary actor path can populate the effect pool before $80:D293 chooses how to visit it.
```

### 83:FF06

Stage $04 event $1C requests a parent

```asm
; Source    M   X   Instruction       Interpretation
83:FF06  16   8   SEP #$20          ; Restore byte A after the event countdown reload.
83:FF08   8   8   JSL $828321       ; Request a regular actor with X16 on return.
```

### 83:FF0C

Factory event builds the producer

```asm
; Source    M   X   Instruction       Interpretation
83:FF0C   8  16   BNE $83:FF33      ; No free regular slot skips creation and the variant draw.
83:FF0E   8  16   REP #$20
83:FF10  16  16   LDA $05
83:FF12  16  16   STA $0005,X       ; Copy event integer X.
83:FF15  16  16   LDA $08
83:FF17  16  16   STA $0008,X       ; Copy event integer Y.
83:FF1A  16  16   SEP #$20
83:FF1C   8  16   LDA #$2A
83:FF1E   8  16   STA $000A,X       ; Install regular actor ID $2A.
83:FF21   8  16   INC $0000,X       ; Activate the slot.
83:FF24   8  16   PHX
83:FF25   8  16   JSL $849086
83:FF29   8  16   AND #$02          ; Use bit one of the new draw.
83:FF2B   8  16   BEQ $83:FF2F
83:FF2D   8  16   LDA #$01
83:FF2F   8  16   PLX
83:FF30   8  16   STA $000B,X       ; Write zero or one to the actor variant, independent of the original event parameter.
83:FF33   8  16   SEP #$30          ; Restore byte widths.
83:FF35   8   8   RTS
```

### 87:9BEB

Prepare alternate parent

```asm
; Source    M   X   Instruction       Interpretation
87:9BEB   8   8   STZ $3B           ; Clear the terminal trigger.
87:9BED   8   8   LDA $0B
87:9BEF   8   8   BEQ $87:9BF7      ; Zero variant uses common setup.
87:9BF1   8   8   JSR $9FAA         ; Nonzero variant has a separate initializer.
87:9BF4   8   8   JMP $9BFB
```

### 87:9BF7

Parent setup

```asm
; Source    M   X   Instruction       Interpretation
87:9BF7   8   8   JSL $82827D       ; Initialize zero variant.
87:9BFB   8   8   LDA #$2A
87:9BFD   8   8   STA $0A           ; Reassert ID $2A.
87:9BFF   8   8   LDA $11
87:9C01   8   8   AND #$F1
87:9C03   8   8   ORA #$08
87:9C05   8   8   STA $11
87:9C07   8   8   AND #$0E
87:9C09   8   8   STA $34           ; Save flags for the child copies.
87:9C0B   8   8   LDA $0B
87:9C0D   8   8   BNE $87:9C16      ; Nonzero variant selects the other health branch.
87:9C0F   8   8   LDA #$08
87:9C11   8   8   STA $27
```

### 87:9D1E

Parent phase four contact gate

```asm
; Source    M   X   Instruction       Interpretation
87:9D1E   8   8   JSR $9F49
87:9D21   8   8   BNE $87:9D26      ; Nonzero response reaches the contact test.
87:9D23   8   8   JMP $9D6A
```

### 87:9D26

Phase four contact call

```asm
; Source    M   X   Instruction       Interpretation
87:9D26   8   8   JSR $9FCB         ; Call the code $39 test.
```

### 87:9D89

Parent phase six contact gate

```asm
; Source    M   X   Instruction       Interpretation
87:9D89   8   8   JSR $9F49
87:9D8C   8   8   BNE $87:9D91      ; Only nonzero response continues.
87:9D8E   8   8   JMP $9E43
```

### 87:9D91

Additional phase six guard

```asm
; Source    M   X   Instruction       Interpretation
87:9D91   8   8   LDA $35
87:9D93   8   8   BEQ $87:9D98      ; Require +$35 equal to zero for this path.
87:9D95   8   8   JMP $9E3F
```

### 87:9D98

Phase six contact call

```asm
; Source    M   X   Instruction       Interpretation
87:9D98   8   8   JSR $9FCB         ; Reach the same code $39 test.
```

### 87:A024

Contact test failure

```asm
; Source    M   X   Instruction       Interpretation
87:A024   8  16   SEP #$10          ; Normalize X whether failure occurred before or after widening, with no particle request.
87:A026   8   8   RTS
```

### 83:F40F

Initialization latch and base resource

```asm
; Source    M   X   Instruction       Interpretation
83:F40F   8   8   LDA $01
83:F411   8   8   BNE $83:F47E      ; Any nonzero initialization byte bypasses setup.
83:F413   8   8   INC $01           ; Increment once before any service calls.
83:F415   8   8   LDA $02
83:F417   8   8   BNE $83:F420      ; Nonzero mode uses the alternate resource.
83:F419   8   8   LDA #$42
83:F41B   8   8   STA $16           ; Install selector $42 in base mode.
83:F41D   8   8   JMP $F424         ; Continue at the shared sequence dispatch.
```

### 83:F420

Alternate resource and sequence lookup

```asm
; Source    M   X   Instruction       Interpretation
83:F420   8   8   LDA #$45
83:F422   8   8   STA $16           ; Install selector $45 on the alternate path.
83:F424   8   8   LDX $0B           ; Use child parameter as a byte index without scaling.
83:F426   8   8   LDA $02
83:F428   8   8   BNE $83:F430      ; Nonzero mode remaps sequence numbers.
83:F42A   8   8   LDA $DFB1,X       ; Base mode uses the sequence value directly.
83:F42D   8   8   JMP $F43B         ; Both modes share the selector call.
```

### 83:F430

Sequence remapping, velocity, displacement and per-visit processing

```asm
; Source    M   X   Instruction       Interpretation
83:F430   8   8   LDA $DFB1,X       ; Read the same indexed sequence.
83:F433   8   8   SEC
83:F434   8   8   SBC #$04          ; Subtract four in A8.
83:F436   8   8   CMP #$01
83:F438   8   8   BNE $83:F43B      ; Only a difference of one is adjusted further.
83:F43A   8   8   INC A             ; Map that result to two. Original values five and six therefore converge.
83:F43B   8   8   JSL $848F07       ; Select the sequence.
83:F43F   8   8   LDX $0B           ; Reload parameter after the external call.
83:F441   8   8   LDA $E006,X
83:F444   8   8   STA $1E           ; Store the unsigned gravity step.
83:F446   8   8   LDA $DFE4,X
83:F449   8   8   STA $1B           ; Store horizontal speed as the high byte.
83:F44B   8   8   STZ $1A           ; Clear the fractional part of horizontal speed.
83:F44D   8   8   LDA $DFF5,X
83:F450   8   8   STA $1D           ; Store initial vertical speed as the high byte.
83:F452   8   8   STZ $1C           ; Clear its fractional part.
83:F454   8   8   REP #$20
83:F456  16   8   LDA $DFC2,X       ; Fetch at byte stride with A16.
83:F459  16   8   AND #$00FF        ; Discard the adjacent byte before testing the sign.
83:F45C  16   8   BIT #$0080
83:F45F  16   8   BEQ $83:F464
83:F461  16   8   ORA #$FF00        ; Extend a negative X byte to a signed word.
83:F464  16   8   CLC
83:F465  16   8   ADC $05
83:F467  16   8   STA $05           ; Apply the offset to inherited integer X.
83:F469  16   8   LDA $DFD3,X
83:F46C  16   8   AND #$00FF        ; Keep only the low Y byte as well.
83:F46F  16   8   BIT #$0080
83:F472  16   8   BEQ $83:F477
83:F474  16   8   ORA #$FF00        ; Sign extend negative Y.
83:F477  16   8   CLC
83:F478  16   8   ADC $08
83:F47A  16   8   STA $08           ; Apply the offset to inherited integer Y.
83:F47C  16   8   SEP #$20
83:F47E   8   8   JSL $848EEA       ; First and later visits all advance the sequence.
83:F482   8   8   JSL $8281E8       ; Update vertical speed and position before the window test.
83:F486   8   8   JSL $82806E       ; Compare against the camera window.
83:F48A   8   8   BCS $83:F498      ; A failed window test releases immediately.
83:F48C   8   8   LDA $0B9C
83:F48F   8   8   EOR $0B           ; Frame parity XOR parameter parity.
83:F491   8   8   LSR A
83:F492   8   8   BCC $83:F49C      ; Equal parity skips presentation only.
83:F494   8   8   JML $8280B4       ; Opposite parity uses the common finalizer.
```

### 83:F498

Outside the window

```asm
; Source    M   X   Instruction       Interpretation
83:F498   8   8   JML $828398       ; Release this slot through a long tail call.
```

### 83:F49C

Equal parity

```asm
; Source    M   X   Instruction       Interpretation
83:F49C   8   8   RTL               ; Return directly, preserving activity and motion for the next visit.
```

### 82:806E

Post-motion camera window

```asm
; Source    M   X   Instruction       Interpretation
82:806E   8   8   REP #$20
82:8070  16   8   SEC
82:8071  16   8   LDA $05
82:8073  16   8   SBC $1E4D         ; Subtract camera X and add 64 modulo 65536.
82:8076  16   8   CLC
82:8077  16   8   ADC #$0040
82:807A  16   8   CMP #$0180
82:807D  16   8   BCS $82:808C      ; Unsigned result at least 384 returns carry set immediately.
82:807F  16   8   SEC
82:8080  16   8   LDA $08
82:8082  16   8   SBC $1E50         ; Subtract camera Y and add 64.
82:8085  16   8   CLC
82:8086  16   8   ADC #$0040
82:8089  16   8   CMP #$0160        ; Unsigned result at least 352 also sets carry.
82:808C  16   8   SEP #$20          ; Return in A8, leaving comparison carry intact.
82:808E   8   8   RTL
```

### 82:81E8

Gravity before displacement

```asm
; Source    M   X   Instruction       Interpretation
82:81E8   8   8   PHP               ; Save caller widths.
82:81E9   8   8   REP #$20
82:81EB  16   8   SEC
82:81EC  16   8   LDA $1E
82:81EE  16   8   AND #$00FF        ; Isolate the one-byte acceleration.
82:81F1  16   8   SBC $1C           ; Form acceleration minus old vertical speed.
82:81F3  16   8   EOR #$FFFF
82:81F6  16   8   INC A             ; Negate to obtain old speed minus acceleration.
82:81F7  16   8   STA $1C
82:81F9  16   8   BRA $82:820B      ; Join the common integration path.
```

### 82:820B

Fixed-point position update

```asm
; Source    M   X   Instruction       Interpretation
82:820B   8   8   REP #$21
82:820D  16   8   LDA $04
82:820F  16   8   ADC $1A           ; Add signed 8.8 velocity to fraction and low integer byte.
82:8211  16   8   STA $04
82:8213  16   8   SEP #$20
82:8215   8   8   LDA #$00
82:8217   8   8   BIT $1B
82:8219   8   8   BPL $82:821C
82:821B   8   8   DEC A
82:821C   8   8   ADC $06           ; Propagate carry and velocity sign to the high integer byte.
82:821E   8   8   STA $06
82:8220   8   8   REP #$20
82:8222  16   8   SEC
82:8223  16   8   LDA $07
82:8225  16   8   SBC $1C           ; Subtract vertical speed from fraction and low Y byte, so positive goes up.
82:8227  16   8   STA $07
82:8229  16   8   SEP #$20
82:822B   8   8   STZ $0000
82:822E   8   8   BIT $1D
82:8230   8   8   BPL $82:8235
82:8232   8   8   DEC $0000         ; Form the negative sign extension in scratch.
82:8235   8   8   LDA $09
82:8237   8   8   SBC $0000         ; Propagate sign and borrow to high Y.
82:823A   8   8   STA $09
82:823C   8   8   PLP               ; Restore caller widths.
```

### 82:823D

Motion service return

```asm
; Source    M   X   Instruction       Interpretation
82:823D   8   8   RTL               ; Return long after restoring the original status.
```

### 82:80B4

Presentation has a narrower camera window

```asm
; Source    M   X   Instruction       Interpretation
82:80B4   8   8   REP #$20
82:80B6  16   8   SEC
82:80B7  16   8   LDA $05
82:80B9  16   8   SBC $1E4D
82:80BC  16   8   CLC
82:80BD  16   8   ADC #$0020
82:80C0  16   8   CMP #$0140
82:80C3  16   8   BCS $82:80D4      ; Require camera-relative integer X in [-32,288) for ordinary differences.
82:80C5  16   8   SEC
82:80C6  16   8   LDA $08
82:80C8  16   8   SBC $1E50
82:80CB  16   8   CLC
82:80CC  16   8   ADC #$0010
82:80CF  16   8   CMP #$0100
82:80D2  16   8   BCC $82:80D9      ; Also require Y in [-16,240).
82:80D4  16   8   SEP #$20
82:80D6   8   8   STZ $0E           ; Clear the display byte on failure without releasing the slot.
82:80D8   8   8   RTL
```

### 82:80D9

Inside presentation window

```asm
; Source    M   X   Instruction       Interpretation
82:80D9   8   8   SEP #$20
82:80DB   8   8   LDA #$81
82:80DD   8   8   STA $0E           ; Mark the record with $81 before priority processing.
```

## Sources

- `docs/parity/native-code/x1/x1-event-1c.md`
- `docs/parity/native-code/x1/x1-actor-mole-borer.md`
- `docs/parity/native-code/x1/x1-actor-flamer.md`
- `docs/parity/native-code/x1/x1-drop-motion.md`
- `MegaEDXCore/MegaEDX/MMXCore.cs`

## Open questions

- Static evidence links a factory encounter to a particle controller. No particular depicted object or observed gameplay frequency is inferred. HunterBaseStudio Mmx1StageCodec identifies family 1 generically. Direct stage import alone misses this nested spawn chain.
- The immediate selector search also found $82:EBE7 via $82:8321 and $88:9EAE and $88:9ED9 via $82:8358. Those pools are distinct. Other computed producers may exist. No local mask protects a malformed particle index.
- The allocator tests a two-byte header only. The alternate mode increments the previous +$02. Normal release clears that byte. Fractional positions are neither copied nor explicitly reset on this creation path, so recovery from nonstandard slot reuse needs a trace.
- No local lifetime countdown or sequence-end release was found. Time to retirement depends on initial motion, camera movement, scheduler mode and external slot management. The full semantics of the $84:9B7E contact category and surrounding parent states remain open.
