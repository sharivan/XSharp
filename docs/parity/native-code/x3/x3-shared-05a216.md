# X3 — Actor $60, paired CX4 records and the dynamic event $20 retry

$05:A216 (headerless file offset $02A216). The caller is the actor that can create event $20. D points at this actor. With DBR=$06 and byte A and indexes the routine overwrites two fixed eight-byte records, clears the destination word at $1F73 and adds 16 to the byte count at $1F69. It does so even on the event-allocation retry path. The consumer at $04:DA7E also explains the shorter publications in the actor $10 and $4F notes. The count measures bytes to consume. No store in this producer is indexed by that count.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor at D | +$02 | 2 | Action and nested step. Action zero, step four can retry event allocation. | `05:A072`, `05:A089`, `05:A0D4` |
| Actor at D | +$3D | 3 | Three channel bytes adjusted before a running publication. | `05:A1F3`, `05:A203`, `05:A213` |
| Low WRAM | $0888 | 6 | Three remaining counts followed by three independent byte increments. | `05:A1EA`, `05:A1F0`, `05:A1FA`, `05:A200`, `05:A20A`, `05:A210` |
| Low WRAM | $1E28 | 8 | First record in order 0, +$3D, +$3E, +$3F, $0880, 0, 16, $0883. | `05:A218`, `05:A21D`, `05:A233`, `05:A23E` |
| Low WRAM | $1E30 | 8 | Second record in order 4, 0, +$3E, +$3F, $0880, 0, 16, $0897. | `05:A243`, `05:A248`, `05:A25E`, `05:A269` |
| Low WRAM | $1E38 | 1 | Byte beyond the pair, included in the last word read. The producer leaves it unchanged. | `04:DA9A`, `04:DA9D` |
| Low WRAM | $1F69 | 1 | Accumulated byte count. Fixed-address publications can overwrite earlier data while still increasing the count. | `05:A272`, `05:A278`, `04:DAE5`, `04:DAF7` |
| Low WRAM | $1F67 | 1 | Transfer gate incremented once per nonempty batch. | `04:DAFA` |
| Low WRAM | $1F73 | 2 | Cleared destination word read at runtime $7E:2397 by the optional interrupt worker. | `05:A26C`, `05:A26F` |
| CX4 window | $6295 | 2 | The trailing byte plus one byte beyond each record. | `04:DA9A`, `04:DA9D` |
| CX4 window | $7F80 | 4 | Directory pointer word, bank eight and zero. | `04:DA91`, `04:DA97` |
| CX4 window | $7F86 | 3 | Channel bytes as supplied to command eight. | `04:DAA5`, `04:DAAB`, `04:DAB1` |
| CX4 window | $7F90 | 2 | Zero-extended $0880 on the actor $60 path. | `04:DABA`, `04:DAC0` |
| CX4 window | $7FA4 | 3 | Fixed bytes zero, sixteen, zero for both requests. | `04:DAC3`, `04:DAC9`, `04:DACC` |
| Low WRAM | $0882 | 2 | First initial count and its working copy. Both start at 114. | `05:A01C`, `05:A01F` |
| Low WRAM | $0896 | 2 | Second initial count and its working copy. Both start at 31. | `05:A026`, `05:A029` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `05:A067` | `16 A2` | `05` | `05:A216` | `05:A066` | Setup publication. |
| `05:A078` | `E5 A1` | `05` | `05:A1E5` | `05:A077` | Conditional adjustments. |
| `05:A07B` | `16 A2` | `05` | `05:A216` | `05:A07A` | Running publication. |
| `05:A07E` | `7C A2` | `05` | `05:A27C` | `05:A07D` | Follow-up. |
| `05:A0CA` | `A9 A2` | `05` | `05:A2A9` | `05:A0C9` | Creation attempt. |
| `05:A281` | `E7 DA 02` | encoded | `02:DAE7` | `05:A280` | Conditional camera-relative call. |
| `03:8DF1` | `7E DA 04` | encoded | `04:DA7E` | `03:8DF0` | Record consumer. |
| `04:DADC` | `A0 26 7E` | encoded | `7E:26A0` | `04:DADB` | Per-record command. |
| `04:DAEF` | `A6 26 7E` | encoded | `7E:26A6` | `04:DAEE` | Batch completion. |
| `05:A081` | `89 A0` | `05` | `05:A089` | `05:A074` | Action zero. |
| `05:A092` | `C5 A0` | `05` | `05:A0C5` | `05:A08B` | Nested offset four. |
| `08:E000` | `63 E1` | `08` | `08:E163` | `04:DA8D` | First CX4 input. Bank eight is set at $04:DA97. |
| `08:E004` | `2C E0` | `08` | `08:E02C` | `04:DA8D` | Second CX4 input. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 05:A216

Publish at fixed addresses.

```asm
; Source    M   X   Instruction       Interpretation
05:A216   8   8   LDA #$00
05:A218   8   8   STA $1E28         ; Header zero is a byte displacement into a pointer directory.
05:A21B   8   8   LDA $3D
05:A21D   8   8   STA $1E29         ; Only the first record gets the first channel.
05:A220   8   8   LDA $3E
05:A222   8   8   STA $1E2A         ; The other two channels are shared.
05:A225   8   8   LDA $3F
05:A227   8   8   STA $1E2B
05:A22A   8   8   LDA $0880
05:A22D   8   8   STA $1E2C         ; Low parameter byte from $0880.
05:A230   8   8   LDA $0881
05:A233   8   8   STZ $1E2D         ; Force the high byte to zero. The preceding read of $0881 does not supply this store.
05:A236   8   8   LDA #$10
05:A238   8   8   STA $1E2E         ; Constant $10.
05:A23B   8   8   LDA $0883
05:A23E   8   8   STA $1E2F         ; First record’s trailing byte.
05:A241   8   8   LDA #$04
05:A243   8   8   STA $1E30         ; Second header is four.
05:A246   8   8   LDA $3D
05:A248   8   8   STZ $1E31         ; Discard the preceding +$3D load and force the first channel to zero.
05:A24B   8   8   LDA $3E
05:A24D   8   8   STA $1E32
05:A250   8   8   LDA $3F
05:A252   8   8   STA $1E33
05:A255   8   8   LDA $0880
05:A258   8   8   STA $1E34
05:A25B   8   8   LDA $0881
05:A25E   8   8   STZ $1E35         ; Again discard $0881.
05:A261   8   8   LDA #$10
05:A263   8   8   STA $1E36
05:A266   8   8   LDA $0897
05:A269   8   8   STA $1E37         ; Second trailing byte comes from $0897.
05:A26C   8   8   STZ $1F73         ; Reset both bytes of the transfer destination.
05:A26F   8   8   STZ $1F74
05:A272   8   8   LDA $1F69
05:A275   8   8   CLC               ; Ignore incoming carry.
05:A276   8   8   ADC #$10          ; Binary byte addition, modulo 256. C, V, N and Z from this sum survive RTS.
05:A278   8   8   STA $1F69
05:A27B   8   8   RTS               ; Low A is the updated count. B, X, Y, D and DBR are unchanged.
```

### 05:A066

End of setup.

```asm
; Source    M   X   Instruction       Interpretation
05:A066   8   8   JSR $A216         ; Publish before selecting primary two.
05:A069   8   8   LDA #$02
05:A06B   8   8   STA $01
05:A06D   8   8   STZ $02           ; Clear the action and nested step after the publication.
05:A06F   8   8   STZ $03
05:A071   8   8   RTL
```

### 05:A072

Running visit.

```asm
; Source    M   X   Instruction       Interpretation
05:A072   8   8   LDX $02
05:A074   8   8   JSR ($A081,X)     ; Call the current action first.
05:A077   8   8   JSR $A1E5         ; Apply each enabled adjustment before publishing.
05:A07A   8   8   JSR $A216         ; This call does not branch on the action result.
05:A07D   8   8   JSR $A27C         ; The follow-up depends on +$3C.
05:A080   8   8   RTL
```

### 05:A089

Action zero dispatch.

```asm
; Source    M   X   Instruction       Interpretation
05:A089   8   8   LDX $03           ; Use the nested byte displacement.
05:A08B   8   8   JMP ($A08E,X)
```

### 05:A0C5

Creation gate in the prior event analysis.

```asm
; Source    M   X   Instruction       Interpretation
05:A0C5   8   8   LDA $3A
05:A0C7   8   8   BNE $05:A0D9      ; A nonzero timer goes to one decrement.
05:A0C9   8   8   JSR $A2A9         ; When zero attempt one event allocation.
05:A0CC   8   8   BEQ $05:A0DB      ; On failure return with timer zero and action unchanged.
05:A0CE   8   8   JSL $04D1EF
05:A0D2   8   8   LDA #$02
05:A0D4   8   8   STA $02           ; Only success advances the action.
05:A0D6   8   8   STZ $03
05:A0D8   8   8   RTS
```

### 05:A0D9

Wait or retry.

```asm
; Source    M   X   Instruction       Interpretation
05:A0D9   8   8   DEC $3A
05:A0DB   8   8   RTS               ; Return to $05:A077 even after allocation failure.
```

### 05:A1E5

Three independent counter and delta pairs.

```asm
; Source    M   X   Instruction       Interpretation
05:A1E5   8   8   LDA $0888
05:A1E8   8   8   BEQ $05:A1F5
05:A1EA   8   8   DEC $0888         ; Decrement a nonzero counter, including one.
05:A1ED   8   8   LDA $3D
05:A1EF   8   8   CLC
05:A1F0   8   8   ADC $088B         ; Add the matching byte modulo 256 even on the decrement to zero.
05:A1F3   8   8   STA $3D
05:A1F5   8   8   LDA $0889
05:A1F8   8   8   BEQ $05:A205
05:A1FA   8   8   DEC $0889         ; The second channel has its own count.
05:A1FD   8   8   LDA $3E
05:A1FF   8   8   CLC               ; Each addition starts with C clear.
05:A200   8   8   ADC $088C
05:A203   8   8   STA $3E
05:A205   8   8   LDA $088A
05:A208   8   8   BEQ $05:A215
05:A20A   8   8   DEC $088A         ; Third counter.
05:A20D   8   8   LDA $3F
05:A20F   8   8   CLC
05:A210   8   8   ADC $088D
05:A213   8   8   STA $3F           ; The three stored bytes are sampled immediately by $05:A216.
05:A215   8   8   RTS
```

### 05:A27C

Running follow-up.

```asm
; Source    M   X   Instruction       Interpretation
05:A27C   8   8   LDA $3C
05:A27E   8   8   BEQ $05:A285
05:A280   8   8   JSL $02DAE7       ; Nonzero +$3C invokes a camera-relative helper.
05:A284   8   8   RTS
```

### 05:A285

Zero-flag follow-up.

```asm
; Source    M   X   Instruction       Interpretation
05:A285   8   8   LDA #$13
05:A287   8   8   STA $00C1         ; Write layer mask $13.
05:A28A   8   8   RTS
```

### 03:8DE3

Caller inside the $00:DD55 rendering path.

```asm
; Source    M   X   Instruction       Interpretation
03:8DE3   8  16   PHP
03:8DE4   8  16   SEP #$30          ; Force both widths to eight before the WRAM entry and the record consumer.
03:8DE6   8   8   LDA #$00
03:8DE8   8   8   LDX #$01
03:8DEA   8   8   LDY #$00
03:8DEC   8   8   JSL $7E26A0
03:8DF0   8   8   JSL $04DA7E       ; Consume the current count after the first command.
03:8DF4   8   8   PLP
```

### 04:DA7D

Zero-count exit.

```asm
; Source    M   X   Instruction       Interpretation
04:DA7D   8   8   RTL               ; Return without changing the pending transfer byte.
```

### 04:DA7E

Consumer with byte indexes throughout.

```asm
; Source    M   X   Instruction       Interpretation
04:DA7E   8   8   LDA $1F69
04:DA81   8   8   BEQ $04:DA7D      ; Zero count skips even the $7F4C writes.
04:DA83   8   8   STZ $7F4C         ; Store zero to the CX4 control register.
04:DA86   8   8   LDY #$00          ; Y starts at offset zero, independently of the last producer.
04:DA88   8   8   REP #$20
04:DA8A  16   8   LDX $1E28,Y       ; X is eight bits. Only the header byte is the index.
04:DA8D  16   8   LDA $08E000,X     ; Long directory read. Headers zero and four load $E163 and $E02C respectively.
04:DA91  16   8   STA $7F80
04:DA94  16   8   LDA #$0008
04:DA97  16   8   STA $7F82         ; Write bank $08 and a following zero as a word.
04:DA9A  16   8   LDA $1E2F,Y       ; Word read begins at offset seven. Its high byte is the next header, or $1E38 for the second record.
04:DA9D  16   8   STA $6295         ; Both bytes are written to $6295 and $6296.
04:DAA0  16   8   SEP #$20
04:DAA2   8   8   LDA $1E29,Y
04:DAA5   8   8   STA $7F86         ; Copy three channels to $7F86..88.
04:DAA8   8   8   LDA $1E2A,Y
04:DAAB   8   8   STA $7F87
04:DAAE   8   8   LDA $1E2B,Y
04:DAB1   8   8   STA $7F88
04:DAB4   8   8   STZ $7F8F         ; Clear the byte before the two-byte parameter.
04:DAB7   8   8   LDA $1E2C,Y
04:DABA   8   8   STA $7F90         ; First byte from $0880.
04:DABD   8   8   LDA $1E2D,Y
04:DAC0   8   8   STA $7F91         ; Second byte forced to zero by this producer.
04:DAC3   8   8   STZ $7FA4
04:DAC6   8   8   LDA $1E2E,Y
04:DAC9   8   8   STA $7FA5         ; Write $10 at $7FA5 between zero stores.
04:DACC   8   8   STZ $7FA6
04:DACF   8   8   PHY               ; Save the record offset across the WRAM service.
04:DAD0   8   8   TYX
04:DAD1   8   8   LDY #$01
04:DAD3   8   8   TXA
04:DAD4   8   8   BEQ $04:DAD7      ; Only offset zero retains Y=1. Every subsequent record gets Y=0.
04:DAD6   8   8   DEY
04:DAD7   8   8   LDA #$08
04:DAD9   8   8   LDX #$01
04:DADB   8   8   JSL $7E26A0       ; Command eight with X=1. Treat the relocated routine as an external service.
04:DADF   8   8   PLY
04:DAE0   8   8   CLC
04:DAE1   8   8   TYA
04:DAE2   8   8   ADC #$08          ; Advance by eight, modulo 256.
04:DAE4   8   8   TAY
04:DAE5   8   8   CPY $1F69         ; Compare for exact equality. A nonzero count not divisible by eight cannot terminate this loop while stable.
04:DAE8   8   8   BNE $04:DA88
04:DAEA   8   8   LDA #$02
04:DAEC   8   8   LDX #$00
04:DAEE   8   8   JSL $7E26A6       ; One final call with A=2, X=0 and Y equal to the byte count.
04:DAF2   8   8   LDA #$01
04:DAF4   8   8   STA $7F4C         ; Restore $7F4C to one.
04:DAF7   8   8   STZ $1F69         ; Reset count after the last call.
04:DAFA   8   8   INC $1F67         ; Increment the transfer gate once for the entire batch. N/Z are from this byte increment.
04:DAFD   8   8   RTL
```

### 05:A018

Initial CX4 list counts in the two live producer records. DBR 06 selects low WRAM. The long reads do not depend on DBR or D. Neither register width changes.

```asm
; Source    M   X   Instruction       Interpretation
05:A018   8   8   LDA $08E002       ; Load 114 from the count byte at 08:E002. N and Z clear.
05:A01C   8   8   STA $0882         ; Save the initial count for the first row.
05:A01F   8   8   STA $0883         ; The producer later reads this copy into $1E2F.
05:A022   8   8   LDA $08E006       ; Load 31 from 08:E006. N and Z clear. Carry is preserved.
05:A026   8   8   STA $0896         ; Retain the initial count for the second row.
05:A029   8   8   STA $0897         ; Copy 31 to $0897 for $1E37. A remains 31 at the fragment boundary.
```

## Sources

- `docs/parity/native-code/x3/x3-event-20.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-actor-10.md`
- `docs/parity/native-code/x3/x3-actor-4f.md`
- `docs/parity/native-code/x3/x3-interrupts.md`
- `XSharp.Bosses.X3/Module.cs`
- `XSharp.Enemies.X3/Module.cs`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/Sigma/SigmaVirus.cs`
- `tools/parity/native_cx4_inputs.py`
- `tools/parity/test_native_cx4_inputs.py`
- `docs/parity/native-cx4-inputs/README.md`
- `docs/parity/native-cx4-programs/segments.md`

## Open questions

- Regression. Fill all 16 event headers and force action zero, step four and timer zero. Confirm publication and unchanged retry state. Give $0881 and $1E38 distinct nonzero values. Verify the two $6296 writes use four then $1E38. Exercise an initial count $F0, which wraps to zero and suppresses consumption.
- The optional interrupt worker at $7E:2388, copied from $08:8388, tests $1F67 and uses $1F73 as the VRAM word destination for a $0900-byte DMA from $00:6300. Whether this route runs after each publication and what the CX4 produces require an interrupt and hardware trace.
- Neither the reviewed X3 registrations nor the SigmaVirus shell establish this two-record update in XSharp. Compare the actor $60 counters, admission of event $20 and the consumption order of simultaneous producers before assigning a visible effect to each channel.
- The paired CX4 input study joins this seed fragment to the two-row producer and its consumer in isolation. The X2 actor 5E and X3 actor 60 lists have matching normalized record hashes. The live count can be changed independently of the directory pointer. Intervening gameplay and device output are separate questions.
- Under the command 08 interpreter, 08:58 and 08:5C read and write only the count at $6295. Inverting $6296 leaves every visited word, record address, projected endpoint and remaining internal RAM byte unchanged in the test. The adjacent byte is outside the counter on this path.
