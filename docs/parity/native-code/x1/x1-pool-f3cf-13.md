# X1 — Small object $13, parameter-selected ballistic step and sequence retirement

The $80:F3CF word at offset $26 selects ID $13 from both small-slot sweeps. No type 1 placement in the supplied X1 stage tuples has this ID. This is a conditional controller path. It splits +$0B into a seven-bit sequence index and a motion flag. Initialization loads the first control record, sets acceleration and tests range without ticking or moving. Later eligible updates apply gravity and both position changes only for bit 7 set, then tick before testing completion. The shared signed 8.8 helper agrees with the X1 Creeper research in both workspaces. A negative result releases the slot even if it just moved. Range rejection or a full queue does not retire it. At $80:D293 a nonzero $1F17 selects the sweep that calls only negative headers. Positive headers can still be queued through a narrower range check while their motion and sequence timer remain unchanged.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Small object DP | +$01 | 1 | Even state offset 0 for initialization or 2 for update. | `82:EE19`, `82:EE24` |
| Small object DP | +$0A | 1 | Pool-local selector $13 in the $F3CF table, doubled by both callers. | `80:D36B`, `80:D392` |
| Small object DP | +$0B | 1 | Bits 0 through 6 choose the initial sequence. Bit 7 independently gates the service each active update. | `82:EE3A`, `82:EE4A` |
| Small object DP | +$0F | 1 | Completion in bit 7 after the sequence tick. | `82:EE56`, `84:8F44`, `84:8EFD` |
| Small object DP | +$11 | 1 | Runtime byte $7F:8323 OR $30. | `82:EE32` |
| Small object DP | +$12 | 1 | Queue selector, zeroed at setup and used as a byte offset. | `82:EE34`, `82:80E1` |
| Small object DP | +$16 | 1 | Index $27 into the three-byte control-pointer table at $AF:A000. | `82:EE38`, `84:8F0E` |
| Small object DP | +$18 | 1 | Runtime byte copied from $7F:8223. | `82:EE2A` |
| Small object DP | +$1E | 1 | Downward acceleration of 64 subpixels per active step when parameter bit 7 is set. | `82:EE44`, `82:81EC` |
| Small object DP | +$00 | 1 | Zero slots are skipped. The selective sweep only dispatches when bit 7 is set. | `80:D363`, `80:D388`, `82:839A` |
| Small object DP | +$0E | 1 | Status byte. In-range sets $81 before the append attempt. Out-of-range clears this byte only. | `80:D369`, `80:D390`, `80:D39B`, `82:80B1`, `82:80DD`, `82:839E` |
| Low WRAM | $1E4D | 2 | Camera X reference for range checks. | `82:8094` |
| Low WRAM | $1E50 | 2 | Camera Y reference for range checks. | `82:80A3` |
| Small object DP | +$04 | 3 | X fraction and little-endian integer. Only integer bytes participate in admission. | `82:820D`, `82:8211`, `82:821E`, `82:8092` |
| Small object DP | +$07 | 3 | Y fraction and integer. Movement subtracts speed. | `82:8223`, `82:8227`, `82:823A`, `82:80A1` |
| Small object DP | +$13 | 1 | Byte timer loaded from the current control record and predecremented on a tick. | `84:8F3E`, `84:8EEE` |
| Small object DP | +$14 | 2 | Near control pointer. Setup uses DBR from the three-byte entry and the tick selects bank $AF. | `84:8F20`, `84:8F34`, `84:8F38`, `84:8EF8` |
| Small object DP | +$17 | 1 | Third control byte, with bit 7 forced on load. | `84:8F49`, `84:8F4D` |
| Small object DP | +$1A | 2 | Signed X velocity in 8.8 units, used as supplied. | `82:820F` |
| Small object DP | +$1C | 2 | Signed Y velocity in 8.8 units, adjusted before movement. | `82:81F1`, `82:81F7`, `82:8225` |
| Low WRAM | $00E8 | 1 | Queue zero count. The append capacity is 32. | `82:810B`, `82:811C` |
| Low WRAM | $0960 | 64 | Queue zero holds at most 32 direct-page addresses in word slots. | `82:8117` |
| Low WRAM | $1F17 | 1 | Nonzero selects the selective sweep at this call site. | `80:D293` |
| Stage record | +$03 | 1 | Pool-local ID loaded before the write to the slot. No stage instance with this ID and type was found. | `80:DD87`, `80:DD8A` |
| Stage record | +$04 | 1 | Parameter copied to the new object. | `80:DD8D`, `80:DD90` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F3F5` | `B6 F4` | `80` | `80:F4B6` | `80:D36F` | Word for ID $13 at table offset $26. |
| `80:F3F5` | `B6 F4` | `80` | `80:F4B6` | `80:D396` | Word for ID $13 at table offset $26. |
| `80:F4B7` | `19 EE 82` | encoded | `82:EE19` | `80:F4B6` | Long target for ID $13. |
| `82:EE1E` | `22 EE` | `82` | `82:EE22` | `82:EE1B` | State zero, setup. |
| `82:EE20` | `4A EE` | `82` | `82:EE4A` | `82:EE1B` | State two, update. |
| `82:EE3F` | `07 8F 84` | encoded | `84:8F07` | `82:EE3E` | Start sequence. |
| `82:EE47` | `8F 80 82` | encoded | `82:808F` | `82:EE46` | First common tail. |
| `82:EE4F` | `E8 81 82` | encoded | `82:81E8` | `82:EE4E` | Conditional service. |
| `82:EE53` | `EA 8E 84` | encoded | `84:8EEA` | `82:EE52` | Advance sequence. |
| `82:EE5B` | `98 83 82` | encoded | `82:8398` | `82:EE5A` | Release slot. |
| `82:EE5F` | `8F 80 82` | encoded | `82:808F` | `82:EE5E` | Active common tail. |
| `82:80EA` | `0B 81` | `82` | `82:810B` | `82:80E7` | First queue routine when +$12 remains zero. |
| `AF:A075` | `25 B7 AF` | encoded | `AF:B725` | `84:8F1C` | Three-byte entry $27. The word load at $8F1C and bank load at $8F24 form the control pointer. |
| `80:D299` | `80 D3` | `80` | `80:D380` | `80:D298` | Selective gameplay sweep. |
| `80:D29E` | `5B D3` | `80` | `80:D35B` | `80:D29D` | Ordinary gameplay sweep. |
| `80:D3A0` | `B4 80 82` | encoded | `82:80B4` | `80:D39F` | Alternate admission check when the controller itself was skipped. |
| `80:DD67` | `AC 82 82` | encoded | `82:82AC` | `80:DD66` | Stage allocation, independent of the eventual object ID. |
| `82:82B3` | `D3 82` | `82` | `82:82D3` | `82:82AE` | Type 1 in the stage allocation table. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D293

Choose the gameplay sweep.

```asm
; Source    M   X   Instruction       Interpretation
80:D293   8   8   LDX $1F17
80:D296   8   8   BEQ $80:D29D      ; When $1F17 is nonzero choose selective processing. A zero value branches to ordinary processing.
80:D298   8   8   JSR $D380
80:D29B   8   8   BRA $80:D2A0
```

### 80:D29D

Ordinary gameplay sweep.

```asm
; Source    M   X   Instruction       Interpretation
80:D29D   8   8   JSR $D35B         ; Process all occupied small slots.
```

### 80:D35B

Ordinary small-slot sweep.

```asm
; Source    M   X   Instruction       Interpretation
80:D35B   8   8   REP #$20
80:D35D  16   8   LDA #$1928        ; Begin with DP $1928.
80:D360  16   8   TCD
80:D361  16   8   SEP #$30
80:D363   8   8   LDA $00
80:D365   8   8   BEQ $80:D372      ; Zero header skips the slot.
80:D367   8   8   LDA #$80
80:D369   8   8   TRB $0E           ; Clear status bit 7 before dispatch.
```

### 80:D36B

Dispatch every occupied slot in the ordinary sweep.

```asm
; Source    M   X   Instruction       Interpretation
80:D36B   8   8   LDA $0A           ; Double the local ID in a byte and transfer to X.
80:D36D   8   8   ASL A
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; The indexed word address resolves in program bank $80.
```

### 80:D372

Advance the ordinary sweep.

```asm
; Source    M   X   Instruction       Interpretation
80:D372   8   8   REP #$21
80:D374  16   8   TDC
80:D375  16   8   ADC #$0020        ; DP advances by $20. Stop before $1D08, after 31 slots.
80:D378  16   8   CMP #$1D08
80:D37B  16   8   BCC $80:D360
80:D37D  16   8   SEP #$30
80:D37F   8   8   RTS
```

### 80:D380

Selective small-slot sweep.

```asm
; Source    M   X   Instruction       Interpretation
80:D380   8   8   REP #$20
80:D382  16   8   LDA #$1928
80:D385  16   8   TCD
80:D386  16   8   SEP #$30
80:D388   8   8   LDA $00
80:D38A   8   8   BEQ $80:D3A3      ; Skip unused slots.
80:D38C   8   8   BPL $80:D39B      ; A positive header skips the local controller.
80:D38E   8   8   LDA #$80
80:D390   8   8   TRB $0E           ; Clear bit 7 in +$0E for slots that do run.
```

### 80:D392

Dispatch negative slot headers during the selective sweep.

```asm
; Source    M   X   Instruction       Interpretation
80:D392   8   8   LDA $0A           ; Double the local ID in a byte and transfer to X.
80:D394   8   8   ASL A
80:D395   8   8   TAX
80:D396   8   8   JSR ($F3CF,X)     ; The indexed word address resolves in program bank $80.
```

### 80:D399

Exit the selective dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D399   8   8   BRA $80:D3A3      ; A processed slot bypasses the alternate service.
```

### 80:D39B

Positive header during selective sweep.

```asm
; Source    M   X   Instruction       Interpretation
80:D39B   8   8   LDA $0E
80:D39D   8   8   BPL $80:D3A3      ; Bit 7 of +$0E alone permits the common service on the skipped object.
80:D39F   8   8   JSL $8280B4
```

### 80:D3A3

Advance the selective sweep.

```asm
; Source    M   X   Instruction       Interpretation
80:D3A3   8   8   REP #$21
80:D3A5  16   8   TDC
80:D3A6  16   8   ADC #$0020        ; Same $20 stride and exclusive bound as ordinary processing.
80:D3A9  16   8   CMP #$1D08
80:D3AC  16   8   BCC $80:D385
80:D3AE  16   8   SEP #$30
80:D3B0   8   8   RTS
```

### 80:DD5D

Generic stage-record allocation path.

```asm
; Source    M   X   Instruction       Interpretation
80:DD5D   8  16   REP #$20
80:DD5F  16  16   LDA ($18)
80:DD61  16  16   AND #$000F        ; Mask the low nibble and double it for the allocator table. A type value of 1 gives offset 2.
80:DD64  16  16   ASL A
80:DD65  16  16   TAX
80:DD66  16  16   JSL $8282AC       ; Return X16 and M8. The later LDY immediate uses a word.
```

### 80:DD6A

Stage loader on a successful allocation.

```asm
; Source    M   X   Instruction       Interpretation
80:DD6A   8  16   BNE $80:DDAA      ; A failed allocation jumps to $DDAA before marking or copying.
80:DD6C   8  16   SEP #$20
80:DD6E   8  16   PHB
80:DD6F   8  16   LDA #$7E
80:DD71   8  16   PHA
80:DD72   8  16   PLB
80:DD73   8  16   LDA #$01
80:DD75   8  16   STA ($14)         ; Mark the event through the WRAM pointer.
80:DD77   8  16   PLB
80:DD78   8  16   LDY #$0001
80:DD7B   8  16   LDA ($18),Y
80:DD7D   8  16   INY
80:DD7E   8  16   STA $0008,X
80:DD81   8  16   LDA ($18),Y
80:DD83   8  16   INY
80:DD84   8  16   STA $0009,X
80:DD87   8  16   LDA ($18),Y
80:DD89   8  16   INY
80:DD8A   8  16   STA $000A,X       ; Copy record byte 3 to +$0A, independently of the family selector.
80:DD8D   8  16   LDA ($18),Y
80:DD8F   8  16   INY
80:DD90   8  16   STA $000B,X       ; Copy byte 4 to +$0B without masking its high bit.
80:DD93   8  16   LDA ($18),Y
80:DD95   8  16   INY
80:DD96   8  16   STA $0005,X
80:DD99   8  16   LDA ($18),Y
80:DD9B   8  16   AND #$1F          ; Keep five high X bits.
80:DD9D   8  16   STA $0006,X
80:DDA0   8  16   INC $0000,X
80:DDA3   8  16   REP #$20
80:DDA5  16  16   LDA $14
80:DDA7  16  16   STA $000C,X       ; Store the event owner pointer at +$0C.
```

### 80:F4B6

Enter the selected controller.

```asm
; Source    M   X   Instruction       Interpretation
80:F4B6   8   8   JSL $82EE19       ; JSL uses a 24-bit address. RTL returns to the bridge RTS.
80:F4BA   8   8   RTS
```

### 82:808F

Check a wide camera-relative range.

```asm
; Source    M   X   Instruction       Interpretation
82:808F   8   8   REP #$20
82:8091  16   8   SEC
82:8092  16   8   LDA $05
82:8094  16   8   SBC $1E4D
82:8097  16   8   CLC
82:8098  16   8   ADC #$0060
82:809B  16   8   CMP #$01C0
82:809E  16   8   BCS $82:80AF      ; Unsigned wrapped comparison accepts integer X relative to $1E4D from -96 to +351.
82:80A0  16   8   SEC
82:80A1  16   8   LDA $08
82:80A3  16   8   SBC $1E50
82:80A6  16   8   CLC
82:80A7  16   8   ADC #$0050
82:80AA  16   8   CMP #$0180
82:80AD  16   8   BCC $82:80D9      ; Accept integer Y relative to $1E50 from -80 to +303.
82:80AF  16   8   SEP #$20
82:80B1   8   8   STZ $0E           ; Rejection clears +$0E only, preserving the active header and state.
82:80B3   8   8   RTL
```

### 82:80B4

Selective-sweep admission for positive headers.

```asm
; Source    M   X   Instruction       Interpretation
82:80B4   8   8   REP #$20
82:80B6  16   8   SEC
82:80B7  16   8   LDA $05
82:80B9  16   8   SBC $1E4D
82:80BC  16   8   CLC
82:80BD  16   8   ADC #$0020
82:80C0  16   8   CMP #$0140
82:80C3  16   8   BCS $82:80D4      ; Accept relative X in [-32,288).
82:80C5  16   8   SEC
82:80C6  16   8   LDA $08
82:80C8  16   8   SBC $1E50
82:80CB  16   8   CLC
82:80CC  16   8   ADC #$0010
82:80CF  16   8   CMP #$0100
82:80D2  16   8   BCC $82:80D9      ; Relative Y in [-16,240) reaches the same queue logic. Otherwise clear status.
82:80D4  16   8   SEP #$20
82:80D6   8   8   STZ $0E
82:80D8   8   8   RTL
```

### 82:80D9

Admit to the queue selected by the slot.

```asm
; Source    M   X   Instruction       Interpretation
82:80D9  16   8   SEP #$20
82:80DB   8   8   LDA #$81
82:80DD   8   8   STA $0E           ; Set +$0E to $81 for an in-range slot.
82:80DF   8   8   SEP #$30
82:80E1   8   8   LDX $12           ; The initializer sets +$12 to zero. Negative selectors in the common helper default to $0A.
82:80E3   8   8   BPL $82:80E7
82:80E5   8   8   LDX #$0A
82:80E7   8   8   JMP ($80EA,X)     ; Select a program-bank queue routine by even byte offset.
```

### 82:810B

Enqueue the current direct-page address if space remains.

```asm
; Source    M   X   Instruction       Interpretation
82:810B   8   8   LDA $00E8
82:810E   8   8   CMP #$20
82:8110   8   8   BCS $82:811F      ; A queue count of 32 or more skips the store. +$0E remains $81.
82:8112   8   8   ASL A
82:8113   8   8   TAX
82:8114   8   8   REP #$20
82:8116  16   8   TDC
82:8117  16   8   STA $0960,X       ; Append one 16-bit slot address at $0960 plus twice the count.
82:811A  16   8   SEP #$20
82:811C   8   8   INC $00E8         ; Increment the byte count only on success.
82:811F   8   8   RTL
```

### 82:81E8

Apply a downward acceleration before integrating.

```asm
; Source    M   X   Instruction       Interpretation
82:81E8   8   8   PHP               ; Save the original flags for the shared movement exit.
82:81E9   8   8   REP #$20
82:81EB  16   8   SEC
82:81EC  16   8   LDA $1E
82:81EE  16   8   AND #$00FF        ; Use only the low byte of +$1E.
82:81F1  16   8   SBC $1C
82:81F3  16   8   EOR #$FFFF
82:81F6  16   8   INC A
82:81F7  16   8   STA $1C           ; Negating (acceleration minus speed) gives signed vertical speed minus $0040 for ID $13.
82:81F9  16   8   BRA $82:820B      ; Enter shared integration after its PHP, with A16 and the saved flags already on the stack.
```

### 82:820B

Integrate fractional coordinates and restore caller flags.

```asm
; Source    M   X   Instruction       Interpretation
82:820B  16   8   REP #$21          ; Clear carry for X addition.
82:820D  16   8   LDA $04
82:820F  16   8   ADC $1A
82:8211  16   8   STA $04           ; Store fraction and low integer byte together.
82:8213  16   8   SEP #$20
82:8215   8   8   LDA #$00
82:8217   8   8   BIT $1B
82:8219   8   8   BPL $82:821C
82:821B   8   8   DEC A
82:821C   8   8   ADC $06           ; Propagate carry with sign extension into the high integer byte.
82:821E   8   8   STA $06
82:8220   8   8   REP #$20
82:8222  16   8   SEC
82:8223  16   8   LDA $07
82:8225  16   8   SBC $1C           ; Y subtracts signed speed, so the negative acceleration drives downward.
82:8227  16   8   STA $07
82:8229  16   8   SEP #$20
82:822B   8   8   STZ $0000
82:822E   8   8   BIT $1D
82:8230   8   8   BPL $82:8235
82:8232   8   8   DEC $0000
82:8235   8   8   LDA $09
82:8237   8   8   SBC $0000         ; Propagate borrow with signed extension.
82:823A   8   8   STA $09
82:823C   8   8   PLP               ; Restore the status saved at $81E8.
```

### 82:823D

Complete the optional step.

```asm
; Source    M   X   Instruction       Interpretation
82:823D   8   8   RTL               ; Return to $82:EE52 with original byte widths.
```

### 82:82AC

Stage allocator dispatch.

```asm
; Source    M   X   Instruction       Interpretation
82:82AC  16  16   REP #$30
82:82AE  16  16   JMP ($82B1,X)     ; Use the doubled selector for a bank $82 word.
```

### 82:82D3

Type 1 free-slot search.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3  16  16   REP #$30
82:82D5  16  16   LDX #$1928
82:82D8  16  16   LDA $0000,X       ; Check the entire first word before accepting a slot.
82:82DB  16  16   BEQ $82:833B
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08        ; Stop at $1D08 exclusive. Exhaustion returns A8=1 with Z clear.
82:82E6  16  16   BCC $82:82D8
82:82E8  16  16   SEP #$20
82:82EA   8  16   LDA #$01
82:82EC   8  16   RTL
```

### 82:833B

Common allocation success.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Return a byte accumulator with Z set and leave X16 pointing at the slot.
82:833D   8  16   RTL
```

### 82:8398

Release the small slot.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20
82:839A  16   8   STZ $00           ; Clear the words at offsets 0, 2 and $0E. Position and velocity remain in memory.
82:839C  16   8   STZ $02
82:839E  16   8   STZ $0E
82:83A0  16   8   SEP #$20
82:83A2   8   8   RTL
```

### 82:EE19

State dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
82:EE19   8   8   LDX $01
82:EE1B   8   8   JMP ($EE1E,X)     ; State is already a byte offset into two bank $82 words. No range check.
```

### 82:EE22

Initialize the slot and tail out.

```asm
; Source    M   X   Instruction       Interpretation
82:EE22   8   8   LDA #$02
82:EE24   8   8   STA $01           ; Set state 2 without falling through to the active update.
82:EE26   8   8   LDA $7F8223       ; Read the runtime byte at resource offset $23.
82:EE2A   8   8   STA $18
82:EE2C   8   8   LDA $7F8323
82:EE30   8   8   ORA #$30          ; Force attribute bits 4 and 5.
82:EE32   8   8   STA $11
82:EE34   8   8   STZ $12           ; Clear +$12 and set +$16 to $27.
82:EE36   8   8   LDA #$27
82:EE38   8   8   STA $16
82:EE3A   8   8   LDA $0B
82:EE3C   8   8   AND #$7F          ; Pass only the low seven parameter bits to sequence setup.
82:EE3E   8   8   JSL $848F07
82:EE42   8   8   LDA #$40
82:EE44   8   8   STA $1E           ; Set +$1E to $40 as a byte. No high byte store here.
82:EE46   8   8   JML $82808F       ; The shared tail returns through the bridge.
```

### 82:EE4A

Conditional step, sequence tick and termination.

```asm
; Source    M   X   Instruction       Interpretation
82:EE4A   8   8   LDA $0B
82:EE4C   8   8   BPL $82:EE52      ; Bit 7 clear skips the optional service.
82:EE4E   8   8   JSL $8281E8       ; Subtract acceleration then integrate both axes, including on an update that terminates.
82:EE52   8   8   JSL $848EEA       ; Advance the sequence in both cases.
82:EE56   8   8   LDA $0F
82:EE58   8   8   BPL $82:EE5E      ; Test status after advancing. Nonnegative values keep the slot.
82:EE5A   8   8   JML $828398       ; Negative status selects the shared release immediately.
```

### 82:EE5E

Active tail.

```asm
; Source    M   X   Instruction       Interpretation
82:EE5E   8   8   JML $82808F       ; Reuse the same common service as initialization.
```

### 84:8EEA

Countdown and step through three-byte control records.

```asm
; Source    M   X   Instruction       Interpretation
84:8EEA   8   8   PHP
84:8EEB   8   8   PHB
84:8EEC   8   8   SEP #$30
84:8EEE   8   8   DEC $13           ; Predecrement a byte. An initial zero wraps to $FF.
84:8EF0   8   8   BNE $84:8F4F      ; When nonzero, keep the prior flags and restore the banks and status.
84:8EF2   8   8   LDA #$AF          ; Use bank $AF during the tick.
84:8EF4   8   8   PHA
84:8EF5   8   8   PLB
84:8EF6   8   8   REP #$21
84:8EF8  16   8   LDA $14
84:8EFA  16   8   ADC #$0003        ; Compute current pointer plus three.
84:8EFD  16   8   LDY $0F
84:8EFF  16   8   BPL $84:8F38      ; If prior status is negative, take the extra relative-word step before loading the record.
84:8F01  16   8   STA $14
84:8F03  16   8   ADC ($14)
84:8F05  16   8   BRA $84:8F38
```

### 84:8F07

Resolve the initial control pointer.

```asm
; Source    M   X   Instruction       Interpretation
84:8F07   8   8   PHP
84:8F08   8   8   PHB
84:8F09   8   8   REP #$30
84:8F0B  16  16   STA $000E
84:8F0E  16  16   LDA $16           ; The low byte of +$16 selects a three-byte entry.
84:8F10  16  16   AND #$00FF
84:8F13  16  16   STA $000C
84:8F16  16  16   ASL A
84:8F17  16  16   CLC
84:8F18  16  16   ADC $000C
84:8F1B  16  16   TAX
84:8F1C  16  16   LDA $AFA000,X     ; Index $27 addresses $AF:A075, with the bank byte two bytes later.
84:8F20  16  16   STA $14
84:8F22  16  16   SEP #$20
84:8F24   8  16   LDA $AFA002,X
84:8F28   8  16   PHA
84:8F29   8  16   PLB               ; Override DBR for the indirect lookup.
84:8F2A   8  16   REP #$20
84:8F2C  16  16   LDA $000E
84:8F2F  16  16   AND #$00FF
84:8F32  16  16   ASL A             ; Twice the masked parameter selects a word offset.
84:8F33  16  16   TAY
84:8F34  16  16   LDA ($14),Y
84:8F36  16  16   ADC $14           ; Add the base to the relative word.
```

### 84:8F38

Load the current control record and restore DBR.

```asm
; Source    M   X   Instruction       Interpretation
84:8F38  16  16   STA $14           ; Both X16 from setup and X8 from ticking immediately converge at SEP #$30 after this unindexed STA.
84:8F3A  16  16   SEP #$30
84:8F3C   8   8   LDA ($14)
84:8F3E   8   8   STA $13           ; Load the duration byte.
84:8F40   8   8   LDY #$01
84:8F42   8   8   LDA ($14),Y
84:8F44   8   8   STA $0F           ; Record byte one sets +$0F, tested immediately after active updates.
84:8F46   8   8   INY
84:8F47   8   8   LDA ($14),Y
84:8F49   8   8   STA $17
84:8F4B   8   8   LDA #$80
84:8F4D   8   8   TSB $17           ; Mark the new third byte with bit 7.
84:8F4F   8   8   PLB               ; Also reached directly on non-expiry with byte widths.
```

### 84:8F50

Restore the saved status.

```asm
; Source    M   X   Instruction       Interpretation
84:8F50   8   8   PLP               ; Both sequence entry points save flags before changing widths.
```

### 84:8F51

Return to the slot.

```asm
; Source    M   X   Instruction       Interpretation
84:8F51   8   8   RTL               ; The reviewed callers both entered with M8 and X8.
```

## Sources

- `tools/parity/native_dispatch.py`
- `tools/parity/extract_x1_snowball_controller.py`
- `tools/parity/extract_x1_hotarion_source.py`
- `docs/enemies/native/review/X1-Creeper.md`

## Open questions

- No verified live producer or gameplay name. A focused search for LDA #$13 followed by STA $000A,X found different pools. Examples include $81:FB89 after $82:82B9, $83:9F47 after $82:833E and $87:9DDD after $82:8358. Table-driven or indirect producers remain possible.
- Sequence contents and exact lifetimes were not enumerated. Neither velocity is initialized by this handler. A caller must supply meaningful values for a moving instance. No live scheduling or occupied-slot behavior was tested.
