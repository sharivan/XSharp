# X1 — Checkpoint-gated emitter and small effect lifetime

X1 USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. Type 2 ID $09 appears once in the reviewed packages, stage 2 index 1 at (128, 544) with parameter zero. Only the first visit tests checkpoint zero. The emitter makes up to three allocations on each of ten visits, abandoning a batch on its first failure. With all attempts successful it produces 30 children and consumes 120 random draws. X is centered at 128. Integer Y is $0200 plus the wrapped low byte of the increasing low-byte base and signed draw, independent of the placement coordinates. Thus a first-batch displacement of -1 initializes Y to 767. The last visit calls the terminal service and retires the parent even after allocation failure. Children have independent motion and retirement.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1F81 | 1 | Checkpoint selector. Only zero admits an uninitialized emitter. This byte is never reread on the subsequent batch path. | `81:FDFF`, `81:FE02`, `81:FDFB` |
| Low WRAM | $1F18 | 1 | Selects the full or sign-filtered type 2 pass in the illustrated scheduler. | `80:D2A0`, `80:D2A3` |
| Low WRAM | $0BA6 | 2 | Shared random seed. Each allocated child consumes four steps in the order lifetime, speed, Y and X. A failed attempt consumes none. | `84:9089`, `84:9094`, `84:909B`, `81:FE20`, `81:FE2C`, `81:FE38`, `81:FE51` |
| Low WRAM | $0B9C | 1 | The child uses only bit zero of this counter to alternate its display-service requests by slot parity. | `81:EEFF`, `81:EF02` |
| Type 2 record, $1D08 + $10 * i for i = 0 through 15 | +$00 | 1 | Occupancy. The full pass accepts nonzero values and the filtered pass requires bit 7. | `80:D3B9`, `80:D3DA`, `80:D3DC` |
| Type 2 record, $1D08 + $10 * i for i = 0 through 15 | +$01 | 1 | Initialization byte. A nonzero value skips the checkpoint and timer initialization. | `81:FDF9`, `81:FDFB`, `81:FDFD` |
| Type 2 record, $1D08 + $10 * i for i = 0 through 15 | +$03 | 1 | Unsigned Y base in low-byte pixels. The ten batches use 0, 6, 6, 12, 12, 18, 18, 24, 24 and 30. | `81:FE0C`, `81:FE45`, `81:FE7E`, `81:FE83` |
| Type 2 record, $1D08 + $10 * i for i = 0 through 15 | +$0A | 1 | Type 2 ID $09 doubled by the scheduler to form a byte offset. | `80:D3BD`, `80:D3BF`, `80:D3DE` |
| Type 2 record, $1D08 + $10 * i for i = 0 through 15 | +$0B | 1 | Remaining batch count. The source parameter is replaced with ten on admission. Each visit consumes one, regardless of success count. | `81:FE0A`, `81:FE6B`, `81:FE79` |
| Small record, $1928 + $20 * i for i = 0 through 30 | +$00 | 1 | Low occupancy byte incremented from zero. The allocator also requires +$01 to be zero when scanning for a free word. | `82:82D8`, `81:FE18`, `80:D363` |
| Small record, $1928 + $20 * i for i = 0 through 30 | +$01 | 1 | Initialization byte set on the first child visit. | `82:82D8`, `81:EEB7`, `81:EEBB` |
| Small record, $1928 + $20 * i for i = 0 through 30 | +$03 | 1 | Zero-based pool index calculated from the direct page, used for display parity. | `81:EEE1`, `81:EEE4`, `81:EEEB`, `81:EEFD` |
| Small record, $1928 + $20 * i for i = 0 through 30 | +$04 | 3 | Horizontal fixed-point position. The emitter writes only the integer word at +$05, centered at 128 with signed displacement from -31 through 31. | `81:FE60`, `81:FE63`, `82:820D`, `82:8211`, `82:821E` |
| Small record, $1928 + $20 * i for i = 0 through 30 | +$07 | 3 | Vertical fixed-point position. The integer low byte at +$08 wraps after base plus signed displacement from -15 through 15. The integer high byte at +$09 is always initialized to two. | `81:FE45`, `81:FE47`, `81:FE4C`, `82:8223`, `82:8227`, `82:823A` |
| Small record, $1928 + $20 * i for i = 0 through 30 | +$0A | 1 | Small-object selector $03, independent of the type 2 event ID. | `81:FE1D`, `80:D36B`, `80:D36D` |
| Small record, $1928 + $20 * i for i = 0 through 30 | +$0B | 1 | Lifetime of 16 through 79 child visits. Motion and animation run on the terminal visit before retirement. | `81:FE29`, `81:EEF5`, `81:EEF7` |
| Small record, $1928 + $20 * i for i = 0 through 30 | +$1A | 2 | Signed 8.8 horizontal speed, initialized to zero by the child. | `81:EEDD`, `82:820F` |
| Small record, $1928 + $20 * i for i = 0 through 30 | +$1C | 2 | Signed 8.8 vertical speed. The parent seeds a nonnegative word from 0 through 127. Gravity is subtracted before displacement. | `81:FE32`, `81:FE35`, `82:81F1`, `82:81F7`, `82:8225` |
| Small record, $1928 + $20 * i for i = 0 through 30 | +$1E | 1 | Gravity of four speed units per scheduled child visit. Only the low byte enters the subtraction. | `81:EED7`, `82:81EC`, `82:81EE` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D29E` | `5B D3` | `80` | `80:D35B` | `80:D29D` | Ordinary small-object pass before event scheduling. |
| `80:D2A6` | `D2 D3` | `80` | `80:D3D2` | `80:D2A5` | Sign-filtered type 2 scheduler. |
| `80:D2AB` | `B1 D3` | `80` | `80:D3B1` | `80:D2AA` | Full type 2 scheduler. |
| `80:F624` | `F9 FD 81` | encoded | `81:FDF9` | `80:F623` | Type 2 ID $09 long-call operand. |
| `81:FE05` | `98 83 82` | encoded | `82:8398` | `81:FE04` | Reject the event when the initial checkpoint is nonzero. |
| `81:FE13` | `D3 82 82` | encoded | `82:82D3` | `81:FE12` | Allocate one small record per attempt. |
| `81:FE21` | `86 90 84` | encoded | `84:9086` | `81:FE20` | Draw child lifetime. |
| `81:FE2D` | `86 90 84` | encoded | `84:9086` | `81:FE2C` | Draw initial vertical speed. |
| `81:FE39` | `86 90 84` | encoded | `84:9086` | `81:FE38` | Draw low-byte Y displacement. |
| `81:FE52` | `86 90 84` | encoded | `84:9086` | `81:FE51` | Draw word X displacement. |
| `81:FE72` | `CD 88 80` | encoded | `80:88CD` | `81:FE71` | Final command service, reached even after allocation exhaustion. |
| `81:FE76` | `98 83 82` | encoded | `82:8398` | `81:FE75` | Retire the parent on its tenth visit. |
| `80:F467` | `B7 EE 81` | encoded | `81:EEB7` | `80:F466` | Small child ID $03 long-call operand. |
| `81:EED2` | `07 8F 84` | encoded | `84:8F07` | `81:EED1` | Initialize the child animation. |
| `81:EEEE` | `E8 81 82` | encoded | `82:81E8` | `81:EEED` | Apply gravity and integrate the child position. |
| `81:EEF2` | `EA 8E 84` | encoded | `84:8EEA` | `81:EEF1` | Advance the child animation. |
| `81:EEFA` | `98 83 82` | encoded | `82:8398` | `81:EEF9` | Retire an expired child. |
| `81:EF06` | `B4 80 82` | encoded | `82:80B4` | `81:EF05` | Conditional camera-relative display service. |
| `80:F5C2` | `23 F6` | `80` | `80:F623` | `80:D3C1` | Type 2 entry $09 at $F5B0 + 2 * 9. The 35-word X1 directory is indexed without a local range guard. |
| `80:F3D5` | `66 F4` | `80` | `80:F466` | `80:D36F` | Small child ID $03 at $F3CF + 2 * 3. This bank-$80 word belongs to the small-object table. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D293

One scheduler sequence runs the small-object pass before selecting the type 2 pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D293   8   8   LDX $1F17         ; Read the small-pool scheduling selector.
80:D296   8   8   BEQ $80:D29D      ; Zero selects the ordinary small-object pass.
80:D298   8   8   JSR $D380         ; Otherwise use the filtered pass.
80:D29B   8   8   BRA $80:D2A0      ; Both choices converge at the type 2 selector.
```

### 80:D29D

The ordinary small-object pass also precedes the event selector.

```asm
; Source    M   X   Instruction       Interpretation
80:D29D   8   8   JSR $D35B         ; Dispatch occupied small slots before events can create more in this sequence.
80:D2A0   8   8   LDX $1F18         ; Read the separate type 2 scheduling selector.
80:D2A3   8   8   BEQ $80:D2AA      ; Zero selects all occupied events.
80:D2A5   8   8   JSR $D3D2         ; Nonzero selects the sign-filtered event scan.
80:D2A8   8   8   BRA $80:D2AD      ; Skip the other event pass.
```

### 80:D2AA

Call the normal type 2 scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D2AA   8   8   JSR $D3B1         ; New children created by this pass have missed the preceding small-object scan.
```

### 80:D3B1

Dispatch type 2 records. Sixteen $10-byte records start at $1D08, separate from the child pool.

```asm
; Source    M   X   Instruction       Interpretation
80:D3B1   8   8   REP #$20
80:D3B3  16   8   LDA #$1D08        ; Start at the first event record.
80:D3B6  16   8   TCD               ; Use the current record as the direct page.
80:D3B7  16   8   SEP #$30          ; Select byte A and byte indexes before calling the wrapper.
80:D3B9   8   8   LDA $00
80:D3BB   8   8   BEQ $80:D3C4      ; Skip a zero occupancy byte.
80:D3BD   8   8   LDA $0A
80:D3BF   8   8   ASL A             ; Double the event ID. ID $09 yields byte offset $12.
80:D3C0   8   8   TAX
80:D3C1   8   8   JSR ($F5B0,X)     ; Read the program-bank word at $F5B0 + $12 = $F5C2.
80:D3C4   8   8   REP #$21
80:D3C6  16   8   TDC
80:D3C7  16   8   ADC #$0010        ; Step by 16 bytes.
80:D3CA  16   8   CMP #$1E08
80:D3CD  16   8   BCC $80:D3B6      ; Continue below the exclusive end $1E08.
80:D3CF  16   8   SEP #$30
80:D3D1   8   8   RTS
```

### 80:D3D2

The filtered pass uses the same event records and directory.

```asm
; Source    M   X   Instruction       Interpretation
80:D3D2   8   8   REP #$20
80:D3D4  16   8   LDA #$1D08
80:D3D7  16   8   TCD
80:D3D8  16   8   SEP #$30          ; Select byte operands before the occupancy test.
80:D3DA   8   8   LDA $00
80:D3DC   8   8   BPL $80:D3E5      ; Only occupancy values with bit 7 set reach the handler.
80:D3DE   8   8   LDA $0A
80:D3E0   8   8   ASL A
80:D3E1   8   8   TAX
80:D3E2   8   8   JSR ($F5B0,X)     ; Dispatch through the same program-bank word table.
80:D3E5   8   8   REP #$21
80:D3E7  16   8   TDC
80:D3E8  16   8   ADC #$0010
80:D3EB  16   8   CMP #$1E08
80:D3EE  16   8   BCC $80:D3D7      ; Use the same stride and exclusive end as the normal pass.
80:D3F0  16   8   SEP #$30
80:D3F2   8   8   RTS
```

### 80:F623

Type 2 ID $09 veneer. The indexed JSR entered with both widths at eight bits.

```asm
; Source    M   X   Instruction       Interpretation
80:F623   8   8   JSL $81FDF9       ; Call the timed emitter in bank $81. Its RTL resumes at the local RTS.
80:F627   8   8   RTS               ; Return to the selected type 2 scan.
```

### 81:FDF9

Check the checkpoint only on the first visit.

```asm
; Source    M   X   Instruction       Interpretation
81:FDF9   8   8   LDA $01           ; Read the event initialization byte.
81:FDFB   8   8   BNE $81:FE0E      ; A nonzero state goes directly to the next batch, skipping the checkpoint and both initializers.
81:FDFD   8   8   INC $01           ; Mark the first visit before testing the checkpoint.
81:FDFF   8   8   LDA $1F81         ; Read the global checkpoint selector once.
81:FE02   8   8   BEQ $81:FE08      ; Checkpoint zero permits initialization and the first allocation batch now.
81:FE04   8   8   JML $828398       ; Any other checkpoint clears the event record without a request or RNG call.
```

### 81:FE08

Initialize the event timer once, then set a fresh three-child limit on each visit.

```asm
; Source    M   X   Instruction       Interpretation
81:FE08   8   8   LDA #$0A
81:FE0A   8   8   STA $0B           ; Replace the source parameter with ten remaining event visits.
81:FE0C   8   8   STZ $03           ; Set the low-byte vertical base to zero.
81:FE0E   8   8   LDY #$03          ; Reload Y with three, including on the first visit. The inner loop returns below this instruction.
```

### 81:FE10

Start an allocation attempt. First entry is M8/X8, subsequent attempts arrive M16/X16. SEP changes only A and neither instruction depends on index width.

```asm
; Source    M   X   Instruction       Interpretation
81:FE10   8   8   SEP #$20          ; Narrow A before each attempt. The allocator itself forces both widths to 16 bits for its scan.
81:FE12   8   8   JSL $8282D3       ; Find the first zero child header. Both exits return M8/X16 and preserve the attempt count in Y.
```

### 81:FE16

Initialize a successful child in place. All four RNG calls preserve X and Y and restore caller status.

```asm
; Source    M   X   Instruction       Interpretation
81:FE16   8  16   BNE $81:FE69      ; Z clear means no slot. Skip all four draws, stop the batch and still consume this event visit.
81:FE18   8  16   INC $0000,X       ; Mark the formerly zero header occupied by incrementing its first byte.
81:FE1B   8  16   LDA #$03
81:FE1D   8  16   STA $000A,X       ; Assign small-pool ID $03. This is a different directory from the parent event.
81:FE20   8  16   JSL $849086       ; First draw supplies the child lifetime.
81:FE24   8  16   AND #$3F
81:FE26   8  16   CLC
81:FE27   8  16   ADC #$10          ; Add 16 to the masked six-bit value for a lifetime of 16 through 79 child visits.
81:FE29   8  16   STA $000B,X       ; Write the lifetime in the child, leaving the parent timer independent.
81:FE2C   8  16   JSL $849086       ; Second draw supplies the initial vertical speed.
81:FE30   8  16   AND #$7F
81:FE32   8  16   STA $001C,X       ; Write the low seven bits, 0 through 127.
81:FE35   8  16   STZ $001D,X       ; Clear the high speed byte. Movement subtracts this signed fixed-point word from Y after applying gravity.
81:FE38   8  16   JSL $849086       ; Third draw supplies a signed vertical displacement.
81:FE3C   8  16   AND #$1F
81:FE3E   8  16   LSR A             ; Bit 0 goes to carry, bits 1 through 4 give magnitude 0 through 15.
81:FE3F   8  16   BCC $81:FE44      ; Even values keep positive magnitude. Odd values use the following byte negation.
81:FE41   8  16   EOR #$FF
81:FE43   8  16   INC A
81:FE44   8  16   CLC
81:FE45   8  16   ADC $03           ; Add the event base modulo 256. Carry into the high position byte is discarded.
81:FE47   8  16   STA $0008,X       ; Write only the integer Y low byte.
81:FE4A   8  16   LDA #$02
81:FE4C   8  16   STA $0009,X       ; Force the integer Y high byte to $02 even on a low-byte underflow.
81:FE4F   8  16   REP #$20          ; Widen A for the horizontal coordinate. Indexes are still 16-bit.
81:FE51  16  16   JSL $849086       ; Fourth draw supplies the horizontal displacement.
81:FE55  16  16   AND #$003F
81:FE58  16  16   LSR A             ; Bit 0 selects sign and bits 1 through 5 give magnitude 0 through 31.
81:FE59  16  16   BCC $81:FE5F      ; Even values skip the 16-bit negation.
81:FE5B  16  16   EOR #$FFFF
81:FE5E  16  16   INC A
81:FE5F  16  16   CLC
81:FE60  16  16   ADC #$0080        ; Center the signed result at 128 independently of the event X coordinate.
81:FE63  16  16   STA $0005,X       ; Store integer X in the range 97 through 159 as a word.
81:FE66  16  16   DEY               ; Consume one successful iteration. Y began at three.
81:FE67  16  16   BNE $81:FE10      ; Repeat while Y is nonzero. A new attempt first narrows the accumulator.
```

### 81:FE69

End of batch. The third success arrives M16/X16, exhaustion arrives M8/X16. SEP makes subsequent operations identical.

```asm
; Source    M   X   Instruction       Interpretation
81:FE69  16  16   SEP #$30          ; Restore both byte widths regardless of how the batch ended.
81:FE6B   8   8   DEC $0B           ; Consume one event visit even when the first allocation failed.
81:FE6D   8   8   BNE $81:FE79      ; Only nonterminal visits test the remaining count for odd parity.
81:FE6F   8   8   LDA #$2F
81:FE71   8   8   JSL $8088CD       ; Call the terminal command service once. Its downstream behavior is outside the emitter.
81:FE75   8   8   JML $828398       ; Clear the parent record without iterating over its independently allocated children.
```

### 81:FE79

Step the emitter base after selected batches.

```asm
; Source    M   X   Instruction       Interpretation
81:FE79   8   8   LDA $0B
81:FE7B   8   8   LSR A             ; Shift a copy of the remaining timer so carry receives its low bit.
81:FE7C   8   8   BCC $81:FE85      ; An even remainder leaves the base unchanged.
81:FE7E   8   8   LDA $03
81:FE80   8   8   CLC
81:FE81   8   8   ADC #$06          ; Add six when the remaining count is 9, 7, 5, 3 or 1.
81:FE83   8   8   STA $03           ; The base used on the next visit changes even if this batch was allocation-limited.
81:FE85   8   8   RTL               ; Return to the type 2 veneer.
```

### 82:82D3

Small-pool allocation. The first call has byte indexes, retries may already have wide indexes. REP forces both widths wide.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8   8   REP #$30
82:82D5  16  16   LDX #$1928        ; Initialize X at $1928 and leave Y untouched.
82:82D8  16  16   LDA $0000,X       ; Read both the occupancy and initialization bytes in one word.
82:82DB  16  16   BEQ $82:833B      ; A zero header branches to the shared success exit.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020        ; Advance in $20-byte steps.
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08
82:82E6  16  16   BCC $82:82D8      ; Continue below $1D08, for 31 candidates ending at $1CE8.
82:82E8  16  16   SEP #$20
82:82EA   8  16   LDA #$01          ; Return A = 1 and Z clear on exhaustion. Only A has been narrowed.
82:82EC   8  16   RTL
```

### 82:833B

Return the child slot address in wide X.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M and Z. Caller receives byte A, wide indexes and the success flag.
82:833D   8  16   RTL
```

### 82:8398

Clear the current direct-page record on rejection, completion or child expiry.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20          ; Widen memory writes to words.
82:839A  16   8   STZ $00           ; Clear occupancy and initialization state.
82:839C  16   8   STZ $02           ; Clear the next two state bytes, including the parent vertical base.
82:839E  16   8   STZ $0E           ; Clear the word at +$0E. Coordinates and other fields are not cleared by this service.
82:83A0  16   8   SEP #$20          ; Return to byte A before the long return.
82:83A2   8   8   RTL
```

### 84:9086

The shared random step preserves index registers. Three calls start with byte A and the fourth starts with word A.

```asm
; Source    M   X   Instruction       Interpretation
84:9086   8  16   PHP               ; Save caller widths before selecting word A.
84:9087   8  16   REP #$20
84:9089  16  16   LDA $0BA6
84:908C  16  16   ASL A
84:908D  16  16   CLC
84:908E  16  16   ADC $0BA6         ; Compute three times the current seed modulo 65536 after clearing carry.
84:9091  16  16   XBA               ; Move the high product byte into the low accumulator.
84:9092  16  16   SEP #$20
84:9094   8  16   STA $0BA7         ; Replace the high seed byte with that product byte.
84:9097   8  16   CLC
84:9098   8  16   ADC $0BA6         ; Add it to the old low seed byte modulo 256.
84:909B   8  16   STA $0BA6         ; The new low byte supplies every masked field in the emitter.
84:909E   8  16   PLP               ; Restore the original widths. The fourth draw keeps only six low bits of the word result.
```

### 84:909F

Return to the emitter after the random step.

```asm
; Source    M   X   Instruction       Interpretation
84:909F   8  16   RTL               ; RTL has the same encoding on the fourth call with word A.
```

### 80:D35B

Ordinary occupied-child scan with 32-byte records.

```asm
; Source    M   X   Instruction       Interpretation
80:D35B   8   8   REP #$20
80:D35D  16   8   LDA #$1928        ; Use the same pool base as the allocator.
80:D360  16   8   TCD               ; D now selects the small child record.
80:D361  16   8   SEP #$30          ; Use byte widths for the child veneer.
80:D363   8   8   LDA $00
80:D365   8   8   BEQ $80:D372      ; Skip a zero occupancy byte.
80:D367   8   8   LDA #$80
80:D369   8   8   TRB $0E           ; Clear bit 7 of the child display byte before dispatch.
80:D36B   8   8   LDA $0A
80:D36D   8   8   ASL A             ; Double child ID $03 into byte offset six.
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; Read the program-bank word at $F3D5.
80:D372   8   8   REP #$21
80:D374  16   8   TDC
80:D375  16   8   ADC #$0020
80:D378  16   8   CMP #$1D08
80:D37B  16   8   BCC $80:D360      ; Continue while the next record address is below $1D08.
80:D37D  16   8   SEP #$30
80:D37F   8   8   RTS
```

### 80:F466

Small-pool ID $03 veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:F466   8   8   JSL $81EEB7       ; Call the child controller in bank $81.
80:F46A   8   8   RTS
```

### 81:EEB7

Child initialization and lifetime. Initialization falls through to motion and countdown on the same child visit.

```asm
; Source    M   X   Instruction       Interpretation
81:EEB7   8   8   LDA $01
81:EEB9   8   8   BNE $81:EEED      ; Subsequent visits bypass the per-child setup.
81:EEBB   8   8   INC $01           ; Mark this child initialized.
81:EEBD   8   8   LDA $7F8289
81:EEC1   8   8   STA $18           ; Copy the first shared presentation byte into the child.
81:EEC3   8   8   LDA $7F8389
81:EEC7   8   8   STA $11           ; Copy the second shared presentation byte.
81:EEC9   8   8   STZ $12           ; Reset the adjacent attribute byte.
81:EECB   8   8   LDA #$90
81:EECD   8   8   STA $16           ; Set the child selector for the animation service.
81:EECF   8   8   LDA #$00
81:EED1   8   8   JSL $848F07       ; Initialize animation zero.
81:EED5   8   8   LDA #$04
81:EED7   8   8   STA $1E           ; Set gravity to four fixed-point units.
81:EED9   8   8   STZ $1F           ; Clear the adjacent high byte.
81:EEDB   8   8   REP #$20
81:EEDD  16   8   STZ $1A           ; Clear horizontal speed as a word. The vertical speed seeded by the event is retained.
81:EEDF  16   8   TDC
81:EEE0  16   8   SEC
81:EEE1  16   8   SBC #$1928        ; Subtract pool base $1928 from the direct page.
81:EEE4  16   8   LSR A             ; Five right shifts divide by the 32-byte record stride.
81:EEE5  16   8   LSR A
81:EEE6  16   8   LSR A
81:EEE7  16   8   LSR A
81:EEE8  16   8   LSR A
81:EEE9  16   8   SEP #$20
81:EEEB   8   8   STA $03           ; Store the zero-based slot index for the later parity test.
81:EEED   8   8   JSL $8281E8       ; Update speed and position before testing lifetime.
81:EEF1   8   8   JSL $848EEA       ; Advance animation before decrementing the child timer.
81:EEF5   8   8   DEC $0B           ; Consume a child visit, including the initialization visit.
81:EEF7   8   8   BNE $81:EEFD      ; Nonzero lifetime continues to the parity check.
81:EEF9   8   8   JML $828398       ; On expiry clear this child before any display request.
```

### 81:EEFD

Alternate the display-service request using the pool index.

```asm
; Source    M   X   Instruction       Interpretation
81:EEFD   8   8   LDA $03
81:EEFF   8   8   EOR $0B9C         ; XOR the saved index with the global counter byte.
81:EF02   8   8   LSR A
81:EF03   8   8   BCC $81:EF09      ; Equal low bits return immediately.
81:EF05   8   8   JML $8280B4       ; Opposite low bits tail-call the camera-relative display service. This does not prove visibility.
```

### 81:EF09

Return on equal parity.

```asm
; Source    M   X   Instruction       Interpretation
81:EF09   8   8   RTL               ; Resume the child veneer without a display-service call.
```

### 82:81E8

Apply the child gravity before displacement.

```asm
; Source    M   X   Instruction       Interpretation
82:81E8   8   8   PHP
82:81E9   8   8   REP #$20          ; Read and update the speed as a word.
82:81EB  16   8   SEC
82:81EC  16   8   LDA $1E
82:81EE  16   8   AND #$00FF        ; Keep only the gravity byte.
82:81F1  16   8   SBC $1C           ; Compute gravity minus the prior vertical speed.
82:81F3  16   8   EOR #$FFFF
82:81F6  16   8   INC A
82:81F7  16   8   STA $1C           ; The negated difference is old speed minus gravity, wrapping to 16 bits.
82:81F9  16   8   BRA $82:820B      ; Continue into the shared motion path with A wide.
```

### 82:820B

Integrate signed 8.8 speeds into three-byte positions with eight fractional bits.

```asm
; Source    M   X   Instruction       Interpretation
82:820B  16   8   REP #$21
82:820D  16   8   LDA $04
82:820F  16   8   ADC $1A           ; Add horizontal speed to the fraction and low pixel byte.
82:8211  16   8   STA $04           ; Store the low two horizontal position bytes.
82:8213  16   8   SEP #$20
82:8215   8   8   LDA #$00
82:8217   8   8   BIT $1B
82:8219   8   8   BPL $82:821C      ; Choose a zero or negative sign extension for the high-byte addition.
82:821B   8   8   DEC A
82:821C   8   8   ADC $06
82:821E   8   8   STA $06           ; Store the high horizontal pixel byte with propagated carry.
82:8220   8   8   REP #$20
82:8222  16   8   SEC
82:8223  16   8   LDA $07
82:8225  16   8   SBC $1C           ; Subtract vertical speed from the fraction and low pixel byte, so positive speed moves upward.
82:8227  16   8   STA $07           ; Store the low two vertical position bytes.
82:8229  16   8   SEP #$20
82:822B   8   8   STZ $0000
82:822E   8   8   BIT $1D
82:8230   8   8   BPL $82:8235      ; Use zero for a nonnegative speed or $FF for a negative high extension.
82:8232   8   8   DEC $0000
82:8235   8   8   LDA $09
82:8237   8   8   SBC $0000         ; Propagate the low-word borrow into the high pixel byte.
82:823A   8   8   STA $09           ; Commit the high vertical byte.
82:823C   8   8   PLP               ; Restore caller status.
```

### 82:823D

Return from motion to the child controller.

```asm
; Source    M   X   Instruction       Interpretation
82:823D   8   8   RTL               ; The child entered with both operands at byte width.
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/type2-runtime-coverage.md`
- `docs/levels/x1-event-review.md`
- `tools/parity/extract_native_event_handlers.py`
- `XSharp.LevelSandbox/Assets/Levels/X1/02.xlevel`
- `XSharp/Engine/IO/LevelEntityLoader.cs`

## Open questions

- The XSharp type 2 coverage report lists this selector as open. The stage package proves placement. It does not prove that a controller executes the emitter in XSharp.
- The handler has no player-coordinate test and does not read its own placement coordinates. The upstream admission threshold, actual checkpoint value and pool occupancy at activation remain unmeasured.
- The emitter writes neither fractional position byte. The reviewed retirement service does not clear them. Their values on slot reuse require a separate trace.
- The ordinary small-pool scan precedes the event scan in the illustrated sequence. The first visible child update, subsequent display decisions and the downstream effect of the terminal command were not measured. No behavior is inferred for another ROM revision.
