# X1 — Spark Mandrill thaw fragments and overlapping velocity lookups

X1 USA 1.0. No surveyed family 1 placement selects $06. Regular actor $31 reaches a one-shot burst through state four, action $0A and phase six. It attempts ordinals 15 down to 0, stopping on the first full-pool result. Phase eight starts even if no child fits. Using the documented $86 data bank, the Y offsets and 16 sequence selectors agree with MandrillShot.Fragment. Ordinals 4 through 7 read $FFFA at $86:DBE0, adding six pixels to X where the managed code adds ten. The remaining X groups match. The velocity operands index by byte displacement, not a word ordinal. Both masks span $00 through $3C in steps of four. The upper half of $86:DBFC,X reads from the next range at $86:DC1C, and the upper half of $86:DC1C,X crosses into adjacent bytes beginning at $86:DC3C. A static sweep of all 65536 initial seed words for two consecutive calls reached all 256 displacement pairs. Both managed speed formulas agree for 16384 seeds. Each of the other three combinations of component agreement also covers 16384 seeds. Seed $0020 gives two $20 displacements and native components 128 and 3597 versus managed 1088 and 2031 before horizontal sign and gravity. The child integrates immediately. Only odd frame XOR ordinal parity tests visibility and releases an out-of-bounds child. test_x1_effect_tables runs the phase transition at $88:A2E7 for every capacity from zero through sixteen. Before the command call at $88:A31D the boss already holds phase eight and delay 30. Ordinals 15..0 enter the ordinary small-slot pass in that order. Using one arithmetic witness per displacement pair, the test executes both RNG calls and the word reads for all 256 pairs. Sparse displacements start at $86:DBDC (file $035BDC). The largest observed second operand reads $86:DC58..DC59 (file $035C58..035C59), also an Octopus horizontal offset. With seed $066F and one free slot, ordinal 15 reads signed upward speed −17 and moves down by 65 subpixels on birth. On a full burst the fixture checks all carried fractions, both parities, offscreen retirement and 32 calls to $84:9086 before subsequent motion stops drawing new values.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Small effect at D | +$07 | 1 | Fractional Y remains in the position accumulator across the initial copy. | `82:8223`, `82:8227` |
| Small effect at D | +$00 | 1 | Status becomes one on allocation. Restricted processing skips positive statuses. | `88:A2F7`, `80:D363`, `80:D388`, `82:839A` |
| Small effect at D | +$01 | 1 | First-update latch. A nonzero value jumps directly to gravity. | `88:E939`, `88:E93D`, `82:839A` |
| Small effect at D | +$04 | 1 | Fractional X survives the integer copy. The signed velocity accumulates from this byte. | `82:820D`, `82:8211` |
| Small effect at D | +$05 | 2 | Copied integer X plus a group-specific displacement. | `88:A30E`, `88:E960`, `88:E962`, `82:80B7` |
| Small effect at D | +$08 | 2 | Copied integer Y plus a group-specific displacement. | `88:A313`, `88:E968`, `88:E96A`, `82:80C6` |
| Small effect at D | +$0A | 1 | Pool-local selector $06. Distinct from parent phase six. | `88:A2FC`, `80:D36B`, `80:D392` |
| Small effect at D | +$0B | 1 | Ordinal 15 through 0 selects position group, horizontal sign, sequence and frame parity. | `88:A307`, `88:E94B`, `88:E950`, `88:E974`, `88:E998`, `88:E9A5` |
| Small effect at D | +$0E | 1 | Queue result. The pass clears bit seven and the camera check stores zero or $81. | `80:D369`, `82:80D6`, `82:80DD`, `88:E9B1` |
| Small effect at D | +$11 | 1 | Inherit the boss facing bit before OR-ing $2B. The offset sign uses the ordinal instead. | `88:A303`, `88:E941` |
| Small effect at D | +$12 | 1 | Queue dispatch byte, initialized to class zero. | `88:E949`, `82:80E1` |
| Small effect at D | +$16 | 1 | Script family byte set to $91 before the initial selector call. | `88:E947` |
| Small effect at D | +$18 | 1 | Cleared during initialization. The wider meaning is not needed here. | `88:E943` |
| Small effect at D | +$1A | 2 | Signed horizontal velocity. Group sign comes from ordinal bit three. | `88:E983`, `82:820F` |
| Small effect at D | +$1C | 2 | Upward speed word. The final sampled word is $FFEF, meaning -17 before the first gravity step. | `88:E990`, `82:81F1`, `82:81F7` |
| Small effect at D | +$1E | 1 | Per-update downward acceleration $30. Only the low byte participates. | `88:E996`, `82:81EC` |
| Regular actor $31 at D | +$01 | 1 | Top-level state. Byte offset four selects combat. | `88:9BE1` |
| Regular actor $31 at D | +$02 | 1 | Combat action. Offset $0A is the frozen action. | `88:9D76`, `88:9E05`, `88:9E0D` |
| Regular actor $31 at D | +$03 | 1 | Nested phase byte. Six produces the burst, then eight performs recovery. | `88:9E0F`, `88:A266`, `88:A2E9` |
| Regular actor $31 at D | +$05 | 2 | Integer X copied to each successful child before offsetting. | `88:A30C` |
| Regular actor $31 at D | +$08 | 2 | Integer Y copied to each successful child before offsetting. | `88:A311` |
| Regular actor $31 at D | +$0F | 1 | Script sign bit opens the burst path. | `88:A2E3` |
| Regular actor $31 at D | +$11 | 1 | Low action flag bits are rewritten. Bit six is inherited by each child. | `88:A264`, `88:A2FF`, `88:A322`, `88:A328` |
| Regular actor $31 at D | +$34 | 1 | Thirty-update recovery countdown starts before allocation. | `88:A2ED`, `88:A32A` |
| Regular actor $31 at D | +$36 | 1 | Local latch cleared on recovery expiry. | `88:A32E` |
| Low WRAM | +$B9B | 1 | Parity source compared with each fragment ordinal after motion. | `88:E9A7` |
| Low WRAM | +$BA6 | 2 | Shared random state. The two consecutive draws consume a single evolving seed. | `84:9089`, `84:908E`, `84:9094`, `84:9098`, `84:909B` |
| Low WRAM | +$1E4D | 2 | Camera X for the integer visibility bounds. | `82:80B9` |
| Low WRAM | +$1E50 | 2 | Camera Y for the integer visibility bounds. | `82:80C8` |
| Low WRAM | +$1F1D | 1 | Hit selector compared to $0E and $17 on the freeze transition path. | `88:9DFA` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F3DB` | `75 F4` | `80` | `80:F475` | `80:D36F` | Little-endian bank $80 bridge address for this selector. |
| `80:F476` | `39 E9 88` | encoded | `88:E939` | `80:F475` | Three-byte handler address, including its program bank. |
| `80:F955` | `BC FA` | `80` | `80:FABC` | `80:D55A` | Regular actor $31 in the $F8F3 directory. |
| `80:FABD` | `E1 9B 88` | encoded | `88:9BE1` | `80:FABC` | Regular actor entry, distinct from the fragment entry. |
| `88:9BEA` | `6E 9D` | `88` | `88:9D6E` | `88:9BE3` | Combat state of the regular actor. |
| `88:9E36` | `5E A2` | `88` | `88:A25E` | `88:9D78` | Action $0A controls the freeze and thaw. |
| `88:A271` | `DF A2` | `88` | `88:A2DF` | `88:A268` | Phase six checks for the release cue. |
| `88:A273` | `22 A3` | `88` | `88:A322` | `88:A268` | Phase eight counts down after the allocation loop. |
| `80:D3A0` | `B4 80 82` | encoded | `82:80B4` | `80:D39F` | Queue a previously visible child. |
| `88:A2E0` | `EA 8E 84` | encoded | `84:8EEA` | `88:A2DF` | Advance the script before checking the release marker. |
| `88:A2F2` | `D3 82 82` | encoded | `82:82D3` | `88:A2F1` | Allocate one 32-byte small effect. |
| `88:A31E` | `A2 88 80` | encoded | `80:88A2` | `88:A31D` | Post-burst request, including exhaustion. |
| `88:A331` | `62 A3` | `88` | `88:A362` | `88:A330` | Transfer to recovery after the countdown. |
| `88:E957` | `DC DB` | `86` | `86:DBDC` | `88:E956` | Signed X offsets, sampled every fourth byte. |
| `88:E965` | `EC DB` | `86` | `86:DBEC` | `88:E964` | Signed Y offsets use the same group. |
| `88:E97B` | `FC DB` | `86` | `86:DBFC` | `88:E97A` | Horizontal speed base extends into the upward range. |
| `88:E98E` | `1C DC` | `86` | `86:DC1C` | `88:E98D` | Upward speed base extends into adjacent selector and configuration bytes. |
| `88:E99B` | `3C DC` | `86` | `86:DC3C` | `88:E99A` | One selector byte per ordinal. |
| `88:E96D` | `86 90 84` | encoded | `84:9086` | `88:E96C` | First random draw. |
| `88:E986` | `86 90 84` | encoded | `84:9086` | `88:E985` | Second random draw. |
| `88:E99E` | `07 8F 84` | encoded | `84:8F07` | `88:E99D` | Initialize the selected sequence. |
| `88:E9A2` | `E8 81 82` | encoded | `82:81E8` | `88:E9A1` | Integrate after applying acceleration. |
| `88:E9AE` | `B4 80 82` | encoded | `82:80B4` | `88:E9AD` | Test padded visibility on odd parity only. |
| `88:E9B7` | `98 83 82` | encoded | `82:8398` | `88:E9B6` | Release an out-of-bounds fragment. |
| `82:80EA` | `0B 81` | `82` | `82:810B` | `82:80E7` | Class zero is the initial queue choice. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:DBDC` | `035BDC` | `88:E956` | 1 | 2 | 2 | 2 | Horizontal offset before negation for ordinal group 0..3. Only this word is read. |
| `86:DBE0` | `035BE0` | `88:E956` | 1 | 2 | 2 | 2 | Operand `86:DBDC`, first byte index 4. Horizontal offset before negation for ordinal group 4..7. Only this word is read. |
| `86:DBE4` | `035BE4` | `88:E956` | 1 | 2 | 2 | 2 | Operand `86:DBDC`, first byte index 8. Horizontal offset before negation for ordinal group 8..11. Only this word is read. |
| `86:DBE8` | `035BE8` | `88:E956` | 1 | 2 | 2 | 2 | Operand `86:DBDC`, first byte index 12. Horizontal offset before negation for ordinal group 12..15. Only this word is read. |
| `86:DBEC` | `035BEC` | `88:E964` | 1 | 2 | 2 | 2 | Vertical offset for ordinal group 0..3. Only this word is read. |
| `86:DBF0` | `035BF0` | `88:E964` | 1 | 2 | 2 | 2 | Operand `86:DBEC`, first byte index 4. Vertical offset for ordinal group 4..7. Only this word is read. |
| `86:DBF4` | `035BF4` | `88:E964` | 1 | 2 | 2 | 2 | Operand `86:DBEC`, first byte index 8. Vertical offset for ordinal group 8..11. Only this word is read. |
| `86:DBF8` | `035BF8` | `88:E964` | 1 | 2 | 2 | 2 | Operand `86:DBEC`, first byte index 12. Vertical offset for ordinal group 12..15. Only this word is read. |
| `86:DBFC` | `035BFC` | `88:E97A` | 1 | 2 | 2 | 2 | Horizontal component before facing for masked RNG displacement $00. Only this word is read. |
| `86:DC00` | `035C00` | `88:E97A` | 1 | 2 | 2 | 2 | Operand `86:DBFC`, first byte index 4. Horizontal component before facing for masked RNG displacement $04. Only this word is read. |
| `86:DC04` | `035C04` | `88:E97A` | 1 | 2 | 2 | 2 | Operand `86:DBFC`, first byte index 8. Horizontal component before facing for masked RNG displacement $08. Only this word is read. |
| `86:DC08` | `035C08` | `88:E97A` | 1 | 2 | 2 | 2 | Operand `86:DBFC`, first byte index 12. Horizontal component before facing for masked RNG displacement $0C. Only this word is read. |
| `86:DC0C` | `035C0C` | `88:E97A` | 1 | 2 | 2 | 2 | Operand `86:DBFC`, first byte index 16. Horizontal component before facing for masked RNG displacement $10. Only this word is read. |
| `86:DC10` | `035C10` | `88:E97A` | 1 | 2 | 2 | 2 | Operand `86:DBFC`, first byte index 20. Horizontal component before facing for masked RNG displacement $14. Only this word is read. |
| `86:DC14` | `035C14` | `88:E97A` | 1 | 2 | 2 | 2 | Operand `86:DBFC`, first byte index 24. Horizontal component before facing for masked RNG displacement $18. Only this word is read. |
| `86:DC18` | `035C18` | `88:E97A` | 1 | 2 | 2 | 2 | Operand `86:DBFC`, first byte index 28. Horizontal component before facing for masked RNG displacement $1C. Only this word is read. |
| `86:DC1C` | `035C1C` | `88:E97A` | 1 | 2 | 2 | 2 | Operand `86:DBFC`, first byte index 32. Horizontal component before facing for masked RNG displacement $20. Only this word is read. |
| `86:DC20` | `035C20` | `88:E97A` | 1 | 2 | 2 | 2 | Operand `86:DBFC`, first byte index 36. Horizontal component before facing for masked RNG displacement $24. Only this word is read. |
| `86:DC24` | `035C24` | `88:E97A` | 1 | 2 | 2 | 2 | Operand `86:DBFC`, first byte index 40. Horizontal component before facing for masked RNG displacement $28. Only this word is read. |
| `86:DC28` | `035C28` | `88:E97A` | 1 | 2 | 2 | 2 | Operand `86:DBFC`, first byte index 44. Horizontal component before facing for masked RNG displacement $2C. Only this word is read. |
| `86:DC2C` | `035C2C` | `88:E97A` | 1 | 2 | 2 | 2 | Operand `86:DBFC`, first byte index 48. Horizontal component before facing for masked RNG displacement $30. Only this word is read. |
| `86:DC30` | `035C30` | `88:E97A` | 1 | 2 | 2 | 2 | Operand `86:DBFC`, first byte index 52. Horizontal component before facing for masked RNG displacement $34. Only this word is read. |
| `86:DC34` | `035C34` | `88:E97A` | 1 | 2 | 2 | 2 | Operand `86:DBFC`, first byte index 56. Horizontal component before facing for masked RNG displacement $38. Only this word is read. |
| `86:DC38` | `035C38` | `88:E97A` | 1 | 2 | 2 | 2 | Operand `86:DBFC`, first byte index 60. Horizontal component before facing for masked RNG displacement $3C. Only this word is read. |
| `86:DC1C` | `035C1C` | `88:E98D` | 1 | 2 | 2 | 2 | Upward component before gravity for masked RNG displacement $00. Only this word is read. |
| `86:DC20` | `035C20` | `88:E98D` | 1 | 2 | 2 | 2 | Operand `86:DC1C`, first byte index 4. Upward component before gravity for masked RNG displacement $04. Only this word is read. |
| `86:DC24` | `035C24` | `88:E98D` | 1 | 2 | 2 | 2 | Operand `86:DC1C`, first byte index 8. Upward component before gravity for masked RNG displacement $08. Only this word is read. |
| `86:DC28` | `035C28` | `88:E98D` | 1 | 2 | 2 | 2 | Operand `86:DC1C`, first byte index 12. Upward component before gravity for masked RNG displacement $0C. Only this word is read. |
| `86:DC2C` | `035C2C` | `88:E98D` | 1 | 2 | 2 | 2 | Operand `86:DC1C`, first byte index 16. Upward component before gravity for masked RNG displacement $10. Only this word is read. |
| `86:DC30` | `035C30` | `88:E98D` | 1 | 2 | 2 | 2 | Operand `86:DC1C`, first byte index 20. Upward component before gravity for masked RNG displacement $14. Only this word is read. |
| `86:DC34` | `035C34` | `88:E98D` | 1 | 2 | 2 | 2 | Operand `86:DC1C`, first byte index 24. Upward component before gravity for masked RNG displacement $18. Only this word is read. |
| `86:DC38` | `035C38` | `88:E98D` | 1 | 2 | 2 | 2 | Operand `86:DC1C`, first byte index 28. Upward component before gravity for masked RNG displacement $1C. Only this word is read. |
| `86:DC3C` | `035C3C` | `88:E98D` | 1 | 2 | 2 | 2 | Operand `86:DC1C`, first byte index 32. Upward component before gravity for masked RNG displacement $20. Only this word is read. |
| `86:DC40` | `035C40` | `88:E98D` | 1 | 2 | 2 | 2 | Operand `86:DC1C`, first byte index 36. Upward component before gravity for masked RNG displacement $24. Only this word is read. |
| `86:DC44` | `035C44` | `88:E98D` | 1 | 2 | 2 | 2 | Operand `86:DC1C`, first byte index 40. Upward component before gravity for masked RNG displacement $28. Only this word is read. |
| `86:DC48` | `035C48` | `88:E98D` | 1 | 2 | 2 | 2 | Operand `86:DC1C`, first byte index 44. Upward component before gravity for masked RNG displacement $2C. Only this word is read. |
| `86:DC4C` | `035C4C` | `88:E98D` | 1 | 2 | 2 | 2 | Operand `86:DC1C`, first byte index 48. Upward component before gravity for masked RNG displacement $30. Only this word is read. |
| `86:DC50` | `035C50` | `88:E98D` | 1 | 2 | 2 | 2 | Operand `86:DC1C`, first byte index 52. Upward component before gravity for masked RNG displacement $34. Only this word is read. |
| `86:DC54` | `035C54` | `88:E98D` | 1 | 2 | 2 | 2 | Operand `86:DC1C`, first byte index 56. Upward component before gravity for masked RNG displacement $38. Only this word is read. |
| `86:DC58` | `035C58` | `88:E98D` | 1 | 2 | 2 | 2 | Operand `86:DC1C`, first byte index 60. Upward component before gravity for masked RNG displacement $3C. Only this word is read. |
| `86:DC3C` | `035C3C` | `88:E99A` | 16 | 1 | 1 | 16 | Sequence selectors in ordinal order. The producer requests 15 down to zero. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D35B

Ordinary pass over small effects

```asm
; Source    M   X   Instruction       Interpretation
80:D35B   8   8   REP #$20
80:D35D  16   8   LDA #$1928        ; D starts at $1928.
80:D360  16   8   TCD
80:D361  16   8   SEP #$30
80:D363   8   8   LDA $00
80:D365   8   8   BEQ $80:D372      ; Skip free records.
80:D367   8   8   LDA #$80
80:D369   8   8   TRB $0E           ; Reset the queue bit.
80:D36B   8   8   LDA $0A
80:D36D   8   8   ASL A             ; Double the byte selector for the 16-bit directory.
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; The $06 word is at $80:F3DB.
```

### 80:D372

Advance through 31 records

```asm
; Source    M   X   Instruction       Interpretation
80:D372   8   8   REP #$21
80:D374  16   8   TDC
80:D375  16   8   ADC #$0020        ; Stride $20.
80:D378  16   8   CMP #$1D08        ; The exclusive limit is $1D08.
80:D37B  16   8   BCC $80:D360
80:D37D  16   8   SEP #$30
80:D37F   8   8   RTS
```

### 80:D380

Restricted effect pass

```asm
; Source    M   X   Instruction       Interpretation
80:D380   8   8   REP #$20
80:D382  16   8   LDA #$1928
80:D385  16   8   TCD
80:D386  16   8   SEP #$30
80:D388   8   8   LDA $00
80:D38A   8   8   BEQ $80:D3A3
80:D38C   8   8   BPL $80:D39B      ; New status-one fragments skip state processing here.
80:D38E   8   8   LDA #$80
80:D390   8   8   TRB $0E
80:D392   8   8   LDA $0A
80:D394   8   8   ASL A
80:D395   8   8   TAX
80:D396   8   8   JSR ($F3CF,X)     ; Negative status reaches the same table.
80:D399   8   8   BRA $80:D3A3
```

### 80:D39B

A queued record can be tested again during a restricted pass

```asm
; Source    M   X   Instruction       Interpretation
80:D39B   8   8   LDA $0E
80:D39D   8   8   BPL $80:D3A3      ; Skip even the submission when the old high bit is clear.
80:D39F   8   8   JSL $8280B4       ; Resubmit without advancing the trajectory.
80:D3A3   8   8   REP #$21
80:D3A5  16   8   TDC
80:D3A6  16   8   ADC #$0020
80:D3A9  16   8   CMP #$1D08
80:D3AC  16   8   BCC $80:D385
80:D3AE  16   8   SEP #$30
80:D3B0   8   8   RTS
```

### 82:82D3

Allocation uses the first empty status word

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8   8   REP #$30          ; Normalize both widths on entry. The loop calls again with a word accumulator.
82:82D5  16  16   LDX #$1928
82:82D8  16  16   LDA $0000,X       ; Both status and the initialization byte must be zero.
82:82DB  16  16   BEQ $82:833B      ; A match carries X to the common success exit.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020        ; Next candidate is 32 bytes later.
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08
82:82E6  16  16   BCC $82:82D8
82:82E8  16  16   SEP #$20
82:82EA   8  16   LDA #$01          ; On exhaustion A8 becomes one.
82:82EC   8  16   RTL
```

### 82:833B

Success keeps the zero flag from the candidate test

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Return an 8-bit accumulator with the slot index still 16 bits wide.
82:833D   8  16   RTL
```

### 80:F475

Pool F3CF selector $06

```asm
; Source    M   X   Instruction       Interpretation
80:F475   8   8   JSL $88E939       ; Long call to the assigned handler preserves this relay as the short return site.
80:F479   8   8   RTS               ; Return from the bank $80 dispatcher call.
```

### 80:D556

Regular actor selector is in a different pool

```asm
; Source    M   X   Instruction       Interpretation
80:D556   8   8   LDA $0A           ; Spark Mandrill is actor $31 in the regular directory.
80:D558   8   8   ASL A
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; The word at $80:F955 points at the boss relay.
```

### 80:FABC

Regular actor $31 relay

```asm
; Source    M   X   Instruction       Interpretation
80:FABC   8   8   JSL $889BE1       ; Enter the boss state machine.
80:FAC0   8   8   RTS
```

### 88:9BE1

Boss state selector

```asm
; Source    M   X   Instruction       Interpretation
88:9BE1   8   8   LDX $01           ; State is a byte offset into the adjacent word directory.
88:9BE3   8   8   JMP ($9BE6,X)     ; Offset four selects combat.
```

### 88:9D6E

Dispatch the current combat action

```asm
; Source    M   X   Instruction       Interpretation
88:9D6E   8   8   LDA #$0E
88:9D70   8   8   TRB $11
88:9D72   8   8   LDA $33
88:9D74   8   8   TSB $11
88:9D76   8   8   LDX $02           ; Load action offset.
88:9D78   8   8   JSR ($9E2C,X)     ; The sixth word enters the frozen action.
```

### 88:9DFA

Combat path that arms the frozen action

```asm
; Source    M   X   Instruction       Interpretation
88:9DFA   8   8   LDA $1F1D
88:9DFD   8   8   CMP #$0E          ; Compare the hit selector to $0E.
88:9DFF   8   8   BEQ $88:9E05
88:9E01   8   8   CMP #$17          ; Selector $17 also qualifies.
88:9E03   8   8   BNE $88:9E11
88:9E05   8   8   LDA $02
88:9E07   8   8   CMP #$0A
88:9E09   8   8   BEQ $88:9E11      ; Stay in the current phase on repeated matches.
88:9E0B   8   8   LDA #$0A
88:9E0D   8   8   STA $02           ; Select the frozen action.
88:9E0F   8   8   STZ $03           ; Reset its nested phase only on a new transition.
```

### 88:A25E

Frozen action dispatch

```asm
; Source    M   X   Instruction       Interpretation
88:A25E   8   8   LDA $11
88:A260   8   8   AND #$F1
88:A262   8   8   ORA #$0A
88:A264   8   8   STA $11
88:A266   8   8   LDX $03           ; Load the local even phase.
88:A268   8   8   JMP ($A26B,X)     ; Phase six produces the dynamic $06 effects. Phase eight is the recovery timer.
```

### 88:A2DF

A negative script marker triggers one burst

```asm
; Source    M   X   Instruction       Interpretation
88:A2DF   8   8   JSL $848EEA       ; Advance the script.
88:A2E3   8   8   LDA $0F
88:A2E5   8   8   BPL $88:A321      ; No burst while the sign bit is clear.
88:A2E7   8   8   LDA #$08
88:A2E9   8   8   STA $03           ; Advance before any allocation attempt.
88:A2EB   8   8   LDA #$1E
88:A2ED   8   8   STA $34           ; Set the following phase to 30 updates.
88:A2EF   8   8   LDY #$0F          ; Start with ordinal 15.
88:A2F1   8   8   JSL $8282D3       ; The allocator sets both registers to 16 bits internally.
```

### 88:A2F5

Stop on failure and initialize successful fragments

```asm
; Source    M   X   Instruction       Interpretation
88:A2F5   8  16   BNE $88:A319      ; No retry this burst if allocation fails.
88:A2F7   8  16   INC $0000,X       ; Claim the empty record.
88:A2FA   8  16   LDA #$06
88:A2FC   8  16   STA $000A,X       ; Write small effect selector $06.
88:A2FF   8  16   LDA $11
88:A301   8  16   AND #$40
88:A303   8  16   STA $0011,X       ; Only facing bit six is copied here.
88:A306   8  16   TYA
88:A307   8  16   STA $000B,X       ; The descending loop index is the child ordinal.
```

### 88:A30A

Copy only integer origins and continue down to zero

```asm
; Source    M   X   Instruction       Interpretation
88:A30A   8  16   REP #$20
88:A30C  16  16   LDA $05
88:A30E  16  16   STA $0005,X       ; Copy the parent X word.
88:A311  16  16   LDA $08
88:A313  16  16   STA $0008,X       ; Copy the parent Y word.
88:A316  16  16   DEY
88:A317  16  16   BPL $88:A2F1      ; First failure or 16 successes ends this loop.
```

### 88:A319

Completion and partial bursts share an exit

```asm
; Source    M   X   Instruction       Interpretation
88:A319  16  16   SEP #$30          ; Restore byte widths.
88:A31B   8   8   LDA #$4C
88:A31D   8   8   JSL $8088A2       ; Signal the control event after the last attempt.
88:A321   8   8   RTS
```

### 88:A322

Post-burst countdown

```asm
; Source    M   X   Instruction       Interpretation
88:A322   8   8   LDA $11
88:A324   8   8   AND #$F1
88:A326   8   8   ORA #$08
88:A328   8   8   STA $11
88:A32A   8   8   DEC $34           ; Decrement the 30-update timer.
88:A32C   8   8   BNE $88:A333      ; Return while nonzero.
88:A32E   8   8   STZ $36           ; Clear the local latch on expiry.
88:A330   8   8   JMP $A362         ; Continue recovery.
```

### 88:A333

Recovery remains pending

```asm
; Source    M   X   Instruction       Interpretation
88:A333   8   8   RTS               ; Wait for another update.
```

### 88:E939

Initialize exactly once, then reuse the same motion path

```asm
; Source    M   X   Instruction       Interpretation
88:E939   8   8   LDA $01
88:E93B   8   8   BNE $88:E9A1      ; A nonzero latch bypasses both random calls and all table setup.
88:E93D   8   8   INC $01           ; Claim initialization before changing the child.
88:E93F   8   8   LDA #$2B
88:E941   8   8   TSB $11           ; Merge constant flags into the inherited bit.
88:E943   8   8   STZ $18
88:E945   8   8   LDA #$91
88:E947   8   8   STA $16           ; Set the script family byte.
88:E949   8   8   STZ $12           ; Reset queue class.
88:E94B   8   8   LDA $0B
88:E94D   8   8   AND #$1C          ; Ordinals 0 through 15 yield byte offsets 0, 4, 8, 12.
88:E94F   8   8   TAX
88:E950   8   8   LDA $0B
88:E952   8   8   ASL A
88:E953   8   8   ASL A             ; Carry now holds ordinal bit six, clear for this producer.
```

### 88:E954

Offset the copied origin in four groups

```asm
; Source    M   X   Instruction       Interpretation
88:E954   8   8   REP #$20
88:E956  16   8   LDA $DBDC,X       ; Read signed horizontal word by byte displacement.
88:E959  16   8   BCS $88:E95F      ; The observed producer always takes the negation path.
88:E95B  16   8   EOR #$FFFF
88:E95E  16   8   INC A
88:E95F  16   8   CLC
88:E960  16   8   ADC $05
88:E962  16   8   STA $05           ; Net X adjustments are +21, +6, +9, +7.
88:E964  16   8   LDA $DBEC,X       ; Use the same byte displacement for Y.
88:E967  16   8   CLC
88:E968  16   8   ADC $08
88:E96A  16   8   STA $08           ; Y adjustments are -27, -27, -11, +16.
```

### 88:E96C

Horizontal speed uses an unrestricted masked byte displacement

```asm
; Source    M   X   Instruction       Interpretation
88:E96C  16   8   JSL $849086       ; Draw from the shared seed.
88:E970  16   8   AND #$003C        ; Use the low-byte mask directly, without another doubling.
88:E973  16   8   TAX
88:E974  16   8   LDA $0B
88:E976  16   8   LSR A
88:E977  16   8   LSR A
88:E978  16   8   LSR A
88:E979  16   8   LSR A             ; The fourth shift places ordinal bit three in carry.
88:E97A  16   8   LDA $DBFC,X       ; Offsets $20..$3C overlap words starting at $86:DC1C.
88:E97D  16   8   BCS $88:E983      ; Ordinals eight through fifteen keep the positive word.
88:E97F  16   8   EOR #$FFFF
88:E982  16   8   INC A
88:E983  16   8   STA $1A           ; Store signed horizontal speed after optional negation.
```

### 88:E985

The next random word can index past the nominal upward speed range

```asm
; Source    M   X   Instruction       Interpretation
88:E985  16   8   JSL $849086       ; Second independent call in sequence.
88:E989  16   8   AND #$003C        ; Sixteen possible displacements, still in bytes.
88:E98C  16   8   TAX
88:E98D  16   8   LDA $DC1C,X       ; At displacement $20 the first word comes from the selector bytes at $86:DC3C. At $3C it is $FFEF.
88:E990  16   8   STA $1C           ; Store the upward component before applying gravity.
```

### 88:E992

Finish setup and fall directly into movement

```asm
; Source    M   X   Instruction       Interpretation
88:E992  16   8   SEP #$20
88:E994   8   8   LDA #$30
88:E996   8   8   STA $1E           ; Subtract $30 from the upward speed each active update.
88:E998   8   8   LDX $0B           ; Use the unscaled ordinal for the selector byte.
88:E99A   8   8   LDA $DC3C,X
88:E99D   8   8   JSL $848F07       ; Start the sequence and continue into the first movement.
```

### 88:E9A1

Motion precedes parity, visibility and removal

```asm
; Source    M   X   Instruction       Interpretation
88:E9A1   8   8   JSL $8281E8       ; Gravity and position update run even during initialization.
88:E9A5   8   8   LDA $0B
88:E9A7   8   8   EOR $0B9B         ; Compare the frame byte with the ordinal.
88:E9AA   8   8   LSR A
88:E9AB   8   8   BCC $88:E9B5      ; Equal parity skips both submission and retirement.
88:E9AD   8   8   JSL $8280B4       ; Check the new origin and queue when in bounds.
88:E9B1   8   8   LDA $0E
88:E9B3   8   8   BEQ $88:E9B6      ; A zero result retires the child.
88:E9B5   8   8   RTL               ; A skipped parity never tests the stale visibility field.
```

### 88:E9B6

Release tail

```asm
; Source    M   X   Instruction       Interpretation
88:E9B6   8   8   JML $828398       ; Tail-call the common partial record reset.
```

### 84:9086

Random state and returned accumulator differ in the high byte

```asm
; Source    M   X   Instruction       Interpretation
84:9086  16   8   PHP               ; Preserve original widths.
84:9087  16   8   REP #$20
84:9089  16   8   LDA $0BA6
84:908C  16   8   ASL A
84:908D  16   8   CLC
84:908E  16   8   ADC $0BA6         ; Triple the old seed modulo 65536.
84:9091  16   8   XBA               ; Move the product low byte to B.
84:9092  16   8   SEP #$20
84:9094   8   8   STA $0BA7         ; Commit the product high byte as the next seed high byte.
84:9097   8   8   CLC
84:9098   8   8   ADC $0BA6         ; Add the previous seed low byte, discarding carry out.
84:909B   8   8   STA $0BA6         ; The new low byte supplies both masks on successive draws.
84:909E   8   8   PLP               ; Restore the caller status.
```

### 84:909F

Return to a word accumulator here

```asm
; Source    M   X   Instruction       Interpretation
84:909F  16   8   RTL               ; The retained B byte drops out under $003C.
```

### 82:81E8

Subtract byte acceleration from the upward component

```asm
; Source    M   X   Instruction       Interpretation
82:81E8   8   8   PHP
82:81E9   8   8   REP #$20
82:81EB  16   8   SEC
82:81EC  16   8   LDA $1E
82:81EE  16   8   AND #$00FF        ; Ignore the neighboring high byte.
82:81F1  16   8   SBC $1C           ; Compute acceleration minus old upward speed.
82:81F3  16   8   EOR #$FFFF
82:81F6  16   8   INC A
82:81F7  16   8   STA $1C           ; Negating the difference yields old speed minus acceleration.
82:81F9  16   8   BRA $82:820B      ; Continue into shared position integration.
```

### 82:820B

Horizontal fixed-point addition

```asm
; Source    M   X   Instruction       Interpretation
82:820B  16   8   REP #$21
82:820D  16   8   LDA $04           ; Load fractional X and the low integer byte.
82:820F  16   8   ADC $1A           ; Add the signed velocity.
82:8211  16   8   STA $04           ; Write the low position word.
82:8213  16   8   SEP #$20
```

### 82:80B4

Padded visibility test uses the integer origin

```asm
; Source    M   X   Instruction       Interpretation
82:80B4   8   8   REP #$20
82:80B6  16   8   SEC
82:80B7  16   8   LDA $05
82:80B9  16   8   SBC $1E4D         ; Subtract camera X.
82:80BC  16   8   CLC
82:80BD  16   8   ADC #$0020
82:80C0  16   8   CMP #$0140        ; Require unsigned (X - camera X + 32) below 320.
82:80C3  16   8   BCS $82:80D4
82:80C5  16   8   SEC
82:80C6  16   8   LDA $08
82:80C8  16   8   SBC $1E50         ; Subtract camera Y.
82:80CB  16   8   CLC
82:80CC  16   8   ADC #$0010
82:80CF  16   8   CMP #$0100        ; Require unsigned (Y - camera Y + 16) below 256.
82:80D2  16   8   BCC $82:80D9
82:80D4  16   8   SEP #$20
82:80D6   8   8   STZ $0E           ; Outside clears the result byte.
82:80D8   8   8   RTL
```

### 82:80D9

Visible origin enters the selected queue

```asm
; Source    M   X   Instruction       Interpretation
82:80D9   8   8   SEP #$20
82:80DB   8   8   LDA #$81
82:80DD   8   8   STA $0E           ; Set the visible result before queue dispatch.
82:80DF   8   8   SEP #$30
82:80E1   8   8   LDX $12           ; The fragment initialized this class to zero.
82:80E3   8   8   BPL $82:80E7
82:80E5   8   8   LDX #$0A
82:80E7   8   8   JMP ($80EA,X)     ; Use an even byte offset into the near directory.
```

### 82:8398

Free the slot without clearing all payload bytes

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20
82:839A  16   8   STZ $00           ; Clear both status and initialization latch.
82:839C  16   8   STZ $02           ; Clear remaining local state bytes.
82:839E  16   8   STZ $0E           ; Clear visibility pair. Positions and velocities are left in the record.
82:83A0  16   8   SEP #$20
82:83A2   8   8   RTL
```

### 82:8215

Propagate the X carry and update vertical position

```asm
; Source    M   X   Instruction       Interpretation
82:8215   8   8   LDA #$00          ; Finish the signed horizontal addition before updating the other axis.
82:8217   8   8   BIT $1B
82:8219   8   8   BPL $82:821C
82:821B   8   8   DEC A
82:821C   8   8   ADC $06
82:821E   8   8   STA $06
82:8220   8   8   REP #$20
82:8222  16   8   SEC
82:8223  16   8   LDA $07
82:8225  16   8   SBC $1C           ; The stored vertical component is positive upward.
82:8227  16   8   STA $07
82:8229  16   8   SEP #$20
82:822B   8   8   STZ $0000
82:822E   8   8   BIT $1D
82:8230   8   8   BPL $82:8235
82:8232   8   8   DEC $0000
82:8235   8   8   LDA $09
82:8237   8   8   SBC $0000
82:823A   8   8   STA $09
82:823C   8   8   PLP
```

### 82:823D

Return from motion

```asm
; Source    M   X   Instruction       Interpretation
82:823D   8   8   RTL               ; Continue the parity test with caller widths restored.
```

## Sources

- `docs/parity/native-code/x1/x1-spark-mandrill.md`
- `docs/bosses/encounters/X1-SparkMandrill.md`
- `docs/bosses/review/X1-SparkMandrill.md`
- `XSharp.Bosses.X1/Mandrill.cs`
- `XSharp.Bosses.X1/MandrillShot.cs`
- `XSharp/Engine/RNG.cs`
- `tools/parity/test_x1_effect_tables.py`

## Open questions

- Arithmetic selects representative seeds. The CPU executes each selected pair. It does not measure live seed frequencies, global draw ordering or timing. The $86 data bank follows the local X1 mapping. The handler does not set DBR itself.
- The producer writes integer origins only. Fixtures supply the retained fractions and the free-slot count. Live values and simultaneous allocation by other controllers remain open.
- The original test uses a padded integer camera rectangle. AdvanceIce calls the managed camera bounding box. Exact equivalence of that box, frame parity and restricted passes still requires runtime comparison.
