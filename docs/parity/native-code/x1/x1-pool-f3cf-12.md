# X1 — Crusher terrain impact and the small debris pool

Static X1 USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. No type 1 ID $12 placement occurs in the thirteen stage streams. The Crusher head probes two columns and asks for at most one batch per call. It reserves up to six small records in descending subtype order. Initialization indexes the launch pairs using the shared counter and subtype. The next 120 controller calls apply gravity before translation. Odd remaining counts request a queue entry, even counts skip it and zero releases the record after translation.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Crusher head at D | +$0F | 1 | Right column latch, checked before invoking a left-side batch. | `82:89BA`, `82:89CE`, `82:8A44` |
| Crusher head at D | +$29 | 2 | Signed horizontal and vertical material probe offsets. | `82:89B4`, `82:89B8`, `82:8A2C`, `82:8A30` |
| Small effect at D | +$00 | 1 | Active byte. The restricted pass only dispatches negative values. | `82:8AB6`, `80:D363`, `80:D38C`, `82:839A` |
| Small effect at D | +$01 | 1 | Zero before setup and one after it. The allocator tests both leading bytes. | `82:82D8`, `81:F427`, `81:F42B` |
| Small effect at D | +$04 | 3 | Fraction followed by integer X. Spawning overwrites the integer word only. | `82:8AC6`, `82:8211`, `82:821E` |
| Small effect at D | +$07 | 3 | Fraction followed by integer Y. Spawning adds 32 to head Y. | `82:8ACE`, `82:8227`, `82:823A` |
| Small effect at D | +$0A | 1 | Local ID $12 in the $F3CF table. | `82:8ABB`, `80:D36B`, `80:D392` |
| Small effect at D | +$0B | 1 | Producer supplies subtype five down to zero. | `82:8ABF`, `81:F448`, `81:F464` |
| Small effect at D | +$0C | 1 | Lifetime in motion updates, initialized to 120. | `81:F45E`, `81:F471`, `81:F479` |
| Small effect at D | +$0E | 1 | Queue request marker, cleared on an out-of-range test. | `80:D369`, `82:80DD`, `82:80D6` |
| Small effect at D | +$11 | 1 | Setup byte from $7F831E. | `81:F433`, `81:F437` |
| Small effect at D | +$12 | 1 | Byte offset six into the queue dispatch table. | `81:F43B`, `82:80E1` |
| Small effect at D | +$16 | 1 | Constant $20 passed to setup. | `81:F462` |
| Small effect at D | +$18 | 1 | Setup byte from $7F821E. | `81:F42D`, `81:F431` |
| Small effect at D | +$1A | 2 | Signed VX in 1/256 pixel units. | `81:F453`, `82:8191`, `82:820F` |
| Small effect at D | +$1C | 2 | Signed upward VY in 1/256 pixel units. | `81:F458`, `82:8183`, `82:8225` |
| Small effect at D | +$1E | 2 | Unsigned vertical and horizontal acceleration bytes, 64 and zero. | `81:F441`, `81:F43D`, `82:8178`, `82:8186` |
| Low WRAM | $0B9C | 1 | Shared counter. Only its three low bits contribute to the launch row. | `81:F445`, `81:F44A` |
| Low WRAM | $00EB | 1 | Number of occupied words in the selected queue. | `82:814A`, `82:815B` |
| Low WRAM | $0A20 | 64 | Space for 32 direct-page addresses. | `82:8156` |
| ROM bank $86 | $DDDD | 6 | Six subtype selectors. Entries zero and four match, as do one and five, and two and three. | `81:F466` |
| ROM bank $86 | $DDE3 | 32 | Eight launch pairs, signed X then upward speed. CrusherDebrisMotion negates the second component because its Y axis points down. | `81:F450`, `81:F455` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F3F3` | `B1 F4` | `80` | `80:F4B1` | `80:D36F` | ID 12 selects the bank $80 word at 80F3F3. |
| `80:F4B2` | `27 F4 81` | encoded | `81:F427` | `80:F4B1` | Three-byte controller address for ID 12 selects the bank $80 word at 80F3F3. |
| `80:D3A0` | `B4 80 82` | encoded | `82:80B4` | `80:D39F` | Check the previous request without updating the effect. |
| `82:8716` | `B2 89` | `82` | `82:89B2` | `82:8715` | Detached head column check. |
| `82:87AB` | `B2 89` | `82` | `82:89B2` | `82:87AA` | Attached drill column check. |
| `82:89BF` | `A0 90 84` | encoded | `84:90A0` | `82:89BE` | Right material probe. |
| `82:8A35` | `A0 90 84` | encoded | `84:90A0` | `82:8A34` | Left material probe. |
| `82:89D1` | `A5 8A` | `82` | `82:8AA5` | `82:89D0` | Right column impact. |
| `82:8A49` | `A5 8A` | `82` | `82:8AA5` | `82:8A48` | Left-only impact. |
| `82:8AB1` | `D3 82 82` | encoded | `82:82D3` | `82:8AB0` | Find an unused small record with X sixteen bits. |
| `81:F46A` | `07 8F 84` | encoded | `84:8F07` | `81:F469` | Initialize the selected sequence. |
| `81:F46E` | `74 81 82` | encoded | `82:8174` | `81:F46D` | Apply acceleration and translate. |
| `81:F476` | `98 83 82` | encoded | `82:8398` | `81:F475` | Release at zero lifetime. |
| `81:F47F` | `B4 80 82` | encoded | `82:80B4` | `81:F47E` | Queue only on odd ticks in range. |
| `82:80F0` | `4A 81` | `82` | `82:814A` | `82:80E7` | Queue directory offset six selects the $0A20 list. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D35B

Sweep active small effects in ascending address order.

```asm
; Source    M   X   Instruction       Interpretation
80:D35B   8   8   REP #$20
80:D35D  16   8   LDA #$1928        ; First D is $1928. The exclusive bound leaves 31 records.
80:D360  16   8   TCD
80:D361  16   8   SEP #$30
80:D363   8   8   LDA $00
80:D365   8   8   BEQ $80:D372      ; Skip inactive entries even if the rest of the record is stale.
80:D367   8   8   LDA #$80
80:D369   8   8   TRB $0E           ; Clear the queue request bit before dispatch.
80:D36B   8   8   LDA $0A           ; Use the small effect ID as a word index.
80:D36D   8   8   ASL A
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; ID $12 selects $80F3F3 and enters $80F4B1.
80:D372   8   8   REP #$21
80:D374  16   8   TDC
80:D375  16   8   ADC #$0020        ; Add the $20-byte stride with carry cleared.
80:D378  16   8   CMP #$1D08
80:D37B  16   8   BCC $80:D360
80:D37D  16   8   SEP #$30
80:D37F   8   8   RTS
```

### 80:D380

Use the same directory for sign-set records during the restricted pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D380   8   8   REP #$20
80:D382  16   8   LDA #$1928
80:D385  16   8   TCD
80:D386  16   8   SEP #$30
80:D388   8   8   LDA $00
80:D38A   8   8   BEQ $80:D3A3
80:D38C   8   8   BPL $80:D39B      ; A newly allocated status $01 takes the non-updating branch.
80:D38E   8   8   LDA #$80
80:D390   8   8   TRB $0E
80:D392   8   8   LDA $0A
80:D394   8   8   ASL A
80:D395   8   8   TAX
80:D396   8   8   JSR ($F3CF,X)     ; Only a negative status reaches this indirect call.
80:D399   8   8   BRA $80:D3A3      ; Continue after the optional queue-only path.
```

### 80:D39B

Consider only an existing request for a positive status.

```asm
; Source    M   X   Instruction       Interpretation
80:D39B   8   8   LDA $0E
80:D39D   8   8   BPL $80:D3A3      ; A clear request sign skips the shared service too.
80:D39F   8   8   JSL $8280B4       ; No decrement of the effect countdown in this branch.
80:D3A3   8   8   REP #$21
80:D3A5  16   8   TDC
80:D3A6  16   8   ADC #$0020
80:D3A9  16   8   CMP #$1D08        ; Use the same exclusive end as the full sweep.
80:D3AC  16   8   BCC $80:D385
80:D3AE  16   8   SEP #$30
80:D3B0   8   8   RTS
```

### 80:F4B1

Bridge the local table to the long controller.

```asm
; Source    M   X   Instruction       Interpretation
80:F4B1   8   8   JSL $81F427       ; Long call with D on the current slot. ID 12 selects the bank $80 word at 80F3F3.
80:F4B5   8   8   RTS               ; Return to the slot sweep after the long return.
```

### 82:8715

Call the column check from detached head logic.

```asm
; Source    M   X   Instruction       Interpretation
82:8715   8   8   JSR $89B2         ; Shared impact routine in the same program bank.
```

### 82:87AA

Call the column check from attached drill logic.

```asm
; Source    M   X   Instruction       Interpretation
82:87AA   8   8   JSR $89B2         ; The second caller uses the same per-call latch.
```

### 82:89B2

Test the right column and reserve the batch before editing the column.

```asm
; Source    M   X   Instruction       Interpretation
82:89B2   8   8   LDA #$18          ; Signed probe offset is (+8,+24) from the head.
82:89B4   8   8   STA $2A
82:89B6   8   8   LDA #$08
82:89B8   8   8   STA $29
82:89BA   8   8   STZ $0F           ; Reset the one-batch latch for both columns.
82:89BC   8   8   STZ $1F
82:89BE   8   8   JSL $8490A0       ; Read the material through the shared point probe.
82:89C2   8   8   CMP #$34
82:89C4   8   8   BCC $82:8A2A      ; A value below $34 skips ahead to the left probe.
82:89C6   8   8   CMP #$35
82:89C8   8   8   BNE $82:89CE      ; Only $35 sets the special column offset.
82:89CA   8   8   LDA #$08
82:89CC   8   8   STA $1F
82:89CE   8   8   INC $0F           ; Latch before allocation, including when the pool is already full.
82:89D0   8   8   JSR $8AA5         ; The subsequent map writes run independently of the number accepted.
```

### 82:8A2A

Probe the left column after any right-side terrain writes.

```asm
; Source    M   X   Instruction       Interpretation
82:8A2A   8   8   LDA #$18
82:8A2C   8   8   STA $2A
82:8A2E   8   8   LDA #$F8          ; Use (-8,+24) and retain the right-side latch.
82:8A30   8   8   STA $29
82:8A32   8   8   STZ $1F
82:8A34   8   8   JSL $8490A0
82:8A38   8   8   CMP #$34
82:8A3A   8   8   BCC $82:8AA2      ; Values below $34 skip this column.
82:8A3C   8   8   CMP #$35
82:8A3E   8   8   BNE $82:8A44      ; Handle the same $35 special case on the left.
82:8A40   8   8   LDA #$08
82:8A42   8   8   STA $1F
82:8A44   8   8   LDA $0F
82:8A46   8   8   BNE $82:8A4B      ; If the right side qualified, even an empty or partial batch is final.
82:8A48   8   8   JSR $8AA5         ; Left qualifies on its own. Enter the same emitter.
```

### 82:8AA5

Request the impact event and reserve up to six records independently.

```asm
; Source    M   X   Instruction       Interpretation
82:8AA5   8   8   REP #$10
82:8AA7   8  16   LDA #$26
82:8AA9   8  16   JSL $8088A2       ; Issue the event before looking for a free slot.
82:8AAD   8  16   LDY #$0005        ; Y counts down from five through zero.
82:8AB0   8  16   JSL $8282D3       ; Search from the front of the $20-byte pool on every attempt.
82:8AB4   8  16   BNE $82:8AD6      ; Failure ends the batch. Previously initialized records stay active.
82:8AB6   8  16   INC $0000,X       ; Set the low active byte in the free word.
82:8AB9   8  16   LDA #$12
82:8ABB   8  16   STA $000A,X       ; Install local pool ID $12.
82:8ABE   8  16   TYA
82:8ABF   8  16   STA $000B,X       ; Copy the low byte of Y as the subtype.
82:8AC2   8  16   REP #$21
82:8AC4  16  16   LDA $05
82:8AC6  16  16   STA $0005,X       ; Copy the head integer X. The preceding fractional byte is untouched.
82:8AC9  16  16   LDA $08
82:8ACB  16  16   ADC #$0020        ; Spawn at integer Y plus 32 with no write to the fractional byte.
82:8ACE  16  16   STA $0008,X
82:8AD1  16  16   SEP #$20
82:8AD3   8  16   DEY
82:8AD4   8  16   BPL $82:8AB0      ; Stop after subtype zero. A partial batch always keeps the higher subtypes.
82:8AD6   8  16   SEP #$10
82:8AD8   8   8   RTS
```

### 82:82D3

Find the first zero status word in the small pool.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8  16   REP #$30
82:82D5  16  16   LDX #$1928
82:82D8  16  16   LDA $0000,X       ; Test both activation and controller state in a single word.
82:82DB  16  16   BEQ $82:833B      ; Branch to the shared success return with the free address in X.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08        ; Stop before $1D08.
82:82E6  16  16   BCC $82:82D8
82:82E8  16  16   SEP #$20
82:82EA   8  16   LDA #$01          ; One returns with Z clear, aborting emission.
82:82EC   8  16   RTL
```

### 82:833B

Signal success in the processor flags.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M and Z together and keep X sixteen bits.
82:833D   8  16   RTL
```

### 81:F427

Initialize debris once and tail-call the setup service.

```asm
; Source    M   X   Instruction       Interpretation
81:F427   8   8   LDA $01
81:F429   8   8   BNE $81:F46D      ; Any nonzero state goes directly to the motion step.
81:F42B   8   8   INC $01           ; The allocator checked a zero word, so the first state becomes one.
81:F42D   8   8   LDA $7F821E       ; Load two setup bytes from the same index in parallel WRAM pages.
81:F431   8   8   STA $18
81:F433   8   8   LDA $7F831E
81:F437   8   8   STA $11
81:F439   8   8   LDA #$06
81:F43B   8   8   STA $12           ; Byte offset six selects the fourth queue service.
81:F43D   8   8   STZ $1F           ; No horizontal acceleration.
81:F43F   8   8   LDA #$40
81:F441   8   8   STA $1E           ; Subtract $40 from the upward velocity on every later update.
81:F443   8   8   REP #$21
81:F445  16   8   LDA $0B9C         ; The shared counter supplies the phase without a random call.
81:F448  16   8   ADC $0B           ; This word overlaps the old lifetime byte. The mask drops that high byte.
81:F44A  16   8   AND #$0007        ; Multiply the low three sum bits by four for a pair of words.
81:F44D  16   8   ASL A
81:F44E  16   8   ASL A
81:F44F  16   8   TAX
81:F450  16   8   LDA $DDE3,X       ; Signed X velocity at DBR $86, base $DDE3.
81:F453  16   8   STA $1A
81:F455  16   8   LDA $DDE5,X       ; Upward velocity follows at row offset two.
81:F458  16   8   STA $1C
81:F45A  16   8   SEP #$20
81:F45C   8   8   LDA #$78
81:F45E   8   8   STA $0C           ; Set 120 before returning. No motion or decrement on setup.
81:F460   8   8   LDA #$20
81:F462   8   8   STA $16
81:F464   8   8   LDX $0B           ; The selector uses the subtype alone, independent of the clock.
81:F466   8   8   LDA $DDDD,X
81:F469   8   8   JML $848F07       ; Tail transfer to the setup service. Return to the bank $80 bridge.
```

### 81:F46D

Integrate before testing lifetime.

```asm
; Source    M   X   Instruction       Interpretation
81:F46D   8   8   JSL $828174       ; Apply both acceleration fields, then write both 24-bit positions.
81:F471   8   8   DEC $0C           ; First post-setup result is 119. The last motion still executes.
81:F473   8   8   BNE $81:F479
81:F475   8   8   JML $828398       ; On zero, release immediately without a queue attempt.
```

### 81:F479

Check the parity of the remaining count.

```asm
; Source    M   X   Instruction       Interpretation
81:F479   8   8   LDA $0C
81:F47B   8   8   LSR A             ; Carry is the low bit of the countdown. The stored value is unchanged.
81:F47C   8   8   BCC $81:F482      ; Even counts bypass the camera test.
81:F47E   8   8   JML $8280B4       ; The 60 odd values from 119 to 1 reach the camera test.
```

### 81:F482

Return without queuing.

```asm
; Source    M   X   Instruction       Interpretation
81:F482   8   8   RTL               ; A skipped request leaves the object allocated.
```

### 82:8174

Subtract unsigned accelerations from signed velocities.

```asm
; Source    M   X   Instruction       Interpretation
82:8174   8   8   PHP
82:8175   8   8   REP #$20
82:8177  16   8   SEC
82:8178  16   8   LDA $1E
82:817A  16   8   AND #$00FF        ; Isolate the low vertical acceleration byte.
82:817D  16   8   SBC $1C           ; Negating acceleration minus velocity gives the new upward velocity.
82:817F  16   8   EOR #$FFFF
82:8182  16   8   INC A
82:8183  16   8   STA $1C
82:8185  16   8   SEC
82:8186  16   8   LDA $1F
82:8188  16   8   AND #$00FF        ; Ignore the adjacent byte outside this $20-byte record.
82:818B  16   8   SBC $1A
82:818D  16   8   EOR #$FFFF
82:8190  16   8   INC A
82:8191  16   8   STA $1A           ; The zero horizontal acceleration leaves VX constant.
82:8193  16   8   BRA $82:820B      ; Enter the shared position update with the saved processor flags on stack.
```

### 82:820B

Translate fractional coordinates and propagate signed carry or borrow.

```asm
; Source    M   X   Instruction       Interpretation
82:820B  16   8   REP #$21
82:820D  16   8   LDA $04           ; Begin at the X fraction, eight bits below the integer coordinate.
82:820F  16   8   ADC $1A
82:8211  16   8   STA $04
82:8213  16   8   SEP #$20
82:8215   8   8   LDA #$00
82:8217   8   8   BIT $1B           ; Sign-extend VX while retaining the low-word carry.
82:8219   8   8   BPL $82:821C
82:821B   8   8   DEC A
82:821C   8   8   ADC $06
82:821E   8   8   STA $06           ; Write the high byte of the 24-bit sum.
82:8220   8   8   REP #$20
82:8222  16   8   SEC
82:8223  16   8   LDA $07
82:8225  16   8   SBC $1C           ; Subtract the upward velocity from Y.
82:8227  16   8   STA $07
82:8229  16   8   SEP #$20
82:822B   8   8   STZ $0000
82:822E   8   8   BIT $1D           ; Choose zero or minus one for the high byte without changing carry.
82:8230   8   8   BPL $82:8235
82:8232   8   8   DEC $0000
82:8235   8   8   LDA $09
82:8237   8   8   SBC $0000
82:823A   8   8   STA $09           ; Finish the 24-bit difference before restoring processor state.
82:823C   8   8   PLP
```

### 82:823D

Return after restoring caller widths.

```asm
; Source    M   X   Instruction       Interpretation
82:823D   8   8   RTL               ; The debris caller resumes with eight-bit A and X.
```

### 82:8398

Release the record without clearing positions.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20
82:839A  16   8   STZ $00           ; Zero the whole word checked by the allocator.
82:839C  16   8   STZ $02
82:839E  16   8   STZ $0E           ; Remove request flags. Coordinates and launch words are outside the cleared ranges.
82:83A0  16   8   SEP #$20
82:83A2   8   8   RTL
```

### 82:80B4

Check integer coordinates against the expanded camera rectangle.

```asm
; Source    M   X   Instruction       Interpretation
82:80B4   8   8   REP #$20
82:80B6  16   8   SEC
82:80B7  16   8   LDA $05
82:80B9  16   8   SBC $1E4D
82:80BC  16   8   CLC
82:80BD  16   8   ADC #$0020
82:80C0  16   8   CMP #$0140        ; Unsigned X delta plus 32 must be below 320, allowing -32 through 287.
82:80C3  16   8   BCS $82:80D4
82:80C5  16   8   SEC
82:80C6  16   8   LDA $08
82:80C8  16   8   SBC $1E50
82:80CB  16   8   CLC
82:80CC  16   8   ADC #$0010
82:80CF  16   8   CMP #$0100        ; Unsigned Y delta plus 16 must be below 256, allowing -16 through 239.
82:80D2  16   8   BCC $82:80D9
82:80D4  16   8   SEP #$20
82:80D6   8   8   STZ $0E           ; Out of range clears the request without releasing the slot.
82:80D8   8   8   RTL
```

### 82:80D9

Mark the request and index the queue service directory.

```asm
; Source    M   X   Instruction       Interpretation
82:80D9  16   8   SEP #$20
82:80DB   8   8   LDA #$81
82:80DD   8   8   STA $0E           ; The in-range marker is written even if the downstream queue is full.
82:80DF   8   8   SEP #$30
82:80E1   8   8   LDX $12           ; Read a byte offset, already doubled.
82:80E3   8   8   BPL $82:80E7
82:80E5   8   8   LDX #$0A
82:80E7   8   8   JMP ($80EA,X)     ; Offset six selects the word at $8280F0.
```

### 82:814A

Append the slot address if the selected list is below capacity.

```asm
; Source    M   X   Instruction       Interpretation
82:814A   8   8   LDA $00EB
82:814D   8   8   CMP #$20
82:814F   8   8   BCS $82:815E      ; At 32 requests there is no write, rollback or deallocation.
82:8151   8   8   ASL A             ; Double the old count to address a word.
82:8152   8   8   TAX
82:8153   8   8   REP #$20
82:8155  16   8   TDC
82:8156  16   8   STA $0A20,X       ; Store D itself, retaining a reference to the current object.
82:8159  16   8   SEP #$20
82:815B   8   8   INC $00EB         ; Increase the count only after a successful append.
82:815E   8   8   RTL
```

## Sources

- `docs/parity/native-code/x1/x1-service-8490a0.md`
- `docs/parity/native-code/x1/x1-actor-metal-wing.md`
- `docs/parity/native-code/x1/x1-airborne-movement.md`
- `XSharp.Enemies.X1/Enemies/Functional/CrusherDebris.cs`
- `XSharp.Enemies.X1/Enemies/Functional/CrusherParts.cs`
- `XSharp.Enemies.X1/Enemies/Functional/CrusherMotion.cs`
- `XSharp.Tests/CrusherMotionTests.cs`
- `XSharp.Tests/CrusherTerrainTests.cs`
- `EnemyExtractor/RomImage.cs`

## Open questions

- No runtime trace. The elapsed time until the first effect pass, the frequency of restricted passes, and contention with other occupants need live verification.
- The launch table interpretation assumes DBR $86. Other producers with out-of-range subtypes have not been established. This review treats the external setup and request routines as calls only.
- The column edits between the two probes are covered separately in the terrain service review. Zero static placements cannot exclude a different dynamic caller.
