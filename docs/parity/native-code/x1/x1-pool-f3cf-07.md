# X1 — Launch Octopus arm fragments, motion and alternating visibility

X1 USA 1.0 (SHA-1 449a00631208fbcc8d58209e66d0d488674b7fb1) creates type 1 effect $07 dynamically. There are no surveyed direct placements. The Launch Octopus hit handler counts accepted weapon columns $0D and $16. On the third qualifying hit, arm loss is committed before requesting up to four fragments in order 3, 2, 1, 0. Each successful effect applies a signed spawn offset, draws two nine-bit values, then integrates immediately. It moves and advances its script every eligible dispatch. A visibility refresh and possible retirement occur only when the fragment index and global frame byte have opposite parity. test_x1_effect_tables runs $81:CAD0 with D=$0E68 for each possible successful prefix, then $80:D35B for a full burst. The four controls at $86:DC4C..DC63 (file $035C4C..035C63) are four parallel arrays. The operand indices are ordinal and twice ordinal with DBR $86. Both owner directions give the same signs. Starting with seed 13, the first ordinal 3 retains accumulator bit eight, yielding +269 horizontal subpixels. The test carries nonzero X and Y fractions across initialization, verifies both draws per slot and checks queue membership under opposite $0B9B and $0B9C parities. After moving the camera out of range it takes two more visits to retire the entire group. The Mandrill burst in x1-pool-f3cf-06 can read words in these first three arrays as upward speeds.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Arm fragment at D | +$00 | 1 | Positive status set to one at creation. The ordinary pass executes this fragment while the negative-status pass can only refresh its queue entry. | `81:CAD8`, `80:D365`, `80:D38C` |
| Arm fragment at D | +$01 | 1 | Initialization latch. Zero performs setup and falls through to motion. Subsequent updates skip setup. | `88:E9BA`, `88:E9BC`, `88:E9BE` |
| Arm fragment at D | +$04 | 3 | Fixed-point world X. Fractional byte at +$04 and 16-bit integer at +$05. The producer and local offset write the integer only. | `81:CAE8`, `88:E9E6`, `82:8211`, `82:821E` |
| Arm fragment at D | +$07 | 3 | Fixed-point world Y. Fractional byte at +$07 and integer at +$08. Positive upward speed is subtracted. | `81:CAED`, `88:E9EE`, `82:8227`, `82:823A` |
| Arm fragment at D | +$0A | 1 | Effect ID $07 in the $80:F3CF directory. Launch Octopus also has common actor ID $07 in a separate directory. | `81:CADD`, `80:D36B`, `80:D392` |
| Arm fragment at D | +$0B | 1 | Descending fragment index from 3 through 0. Indexes byte and word tables and supplies the parity bit. | `81:CAE1`, `88:E9CC`, `88:E9DA`, `88:EA1E` |
| Arm fragment at D | +$0E | 1 | Visibility result. Zero retires the fragment only when the parity gate admits the visibility call. | `80:D369`, `88:EA26`, `88:EA2A`, `88:EA2E` |
| Arm fragment at D | +$11 | 1 | Base $29 with bit 6 added for indices 0 and 3. A word read from +$10 tests that bit as bit 14. | `88:E9C2`, `88:E9D1`, `88:E9F9`, `88:E9FD` |
| Arm fragment at D | +$12 | 1 | Visibility queue offset zero. | `88:E9C6`, `88:EA26` |
| Arm fragment at D | +$16 | 1 | Controller resource selector $76. The script byte comes independently from the subtype table. | `88:E9CA`, `88:E9D3`, `88:E9D6` |
| Arm fragment at D | +$1A | 2 | Signed horizontal speed. Nine-bit random magnitude with positive sign for 0 and 3, negative for 1 and 2, in 1/256 pixel units. | `88:E9F4`, `88:E9F7`, `88:EA05`, `82:820F` |
| Arm fragment at D | +$1C | 2 | Signed upward velocity. Raw value initially 0 through 511. The first integration uses -44 through 467 after gravity. | `88:EA0E`, `82:81F7`, `82:8225` |
| Arm fragment at D | +$1E | 1 | Gravity magnitude 44 subpixels per update squared. Only the low byte participates. | `88:EA14`, `82:81EC`, `82:81EE` |
| Launch Octopus at D | +$0C | 1 | Accepted cutter hits still required. Initialized to three. A nonzero count is decremented before testing for the severing transition. | `81:C47C`, `81:CAA7`, `81:CAAB`, `81:CAAD` |
| Launch Octopus at D | +$36 | 1 | Arm loss latch. Incremented before the effect allocation loop and used to choose the disarmed group. | `81:CAAF`, `81:CA35` |
| Launch Octopus at D | +$3D | 1 | Resume state $0A after the severing transition. | `81:CACC` |
| Low WRAM | $1F1D | 1 | Weapon column. $0D and $16 are the two cutter entries reaching the countdown after the hit gate. | `81:C580`, `81:C583`, `81:C587` |
| Low WRAM | $0B9B | 1 | Frame counter byte. Only bit zero after XOR with fragment index controls the queue check. | `88:EA20`, `88:EA23`, `88:EA24` |
| Low WRAM | $0BA6 | 2 | Shared generator seed used twice per initialized fragment. The speed mask reads the returned accumulator rather than reloading this word. | `84:9089`, `84:9094`, `84:909B`, `88:E9F0`, `88:EA07` |
| ROM data bank $86 | $DC4C | 4 | One byte per fragment. The first two entries choose $11 and the last two choose $12. | `88:E9D3` |
| ROM data bank $86 | $DC50 | 4 | Byte masks in ascending fragment order are $40, 0, 0 and $40. | `88:E9CE`, `88:E9D1` |
| ROM data bank $86 | $DC54 | 8 | Four signed X offsets at two-byte stride. Index order 0 through 3 gives 22, -22, -17 and 17 pixels. | `88:E9E0`, `88:E9E6` |
| ROM data bank $86 | $DC5C | 8 | Four signed Y offsets at two-byte stride. Index order 0 through 3 gives -14, -14, 11 and 11 pixels. | `88:E9E8`, `88:E9EE` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F3DD` | `7A F4` | `80` | `80:F47A` | `80:D36F` | Word at $F3CF plus twice type 1 ID $07. The second walker at $80:D396 uses the same table. |
| `80:F47B` | `BA E9 88` | encoded | `88:E9BA` | `80:F47A` | Long-call operand for the arm fragment. |
| `88:E9D7` | `07 8F 84` | encoded | `84:8F07` | `88:E9D6` | Initialize a selected fragment script. |
| `88:E9F1` | `86 90 84` | encoded | `84:9086` | `88:E9F0` | First random draw for horizontal magnitude. |
| `88:EA08` | `86 90 84` | encoded | `84:9086` | `88:EA07` | Second random draw for upward speed. |
| `88:EA17` | `E8 81 82` | encoded | `82:81E8` | `88:EA16` | Apply gravity and signed displacement. |
| `88:EA1B` | `EA 8E 84` | encoded | `84:8EEA` | `88:EA1A` | Advance the current script after movement. |
| `88:EA27` | `B4 80 82` | encoded | `82:80B4` | `88:EA26` | Conditional visibility and queue processing. |
| `88:EA2F` | `98 83 82` | encoded | `82:8398` | `88:EA2E` | Retire on a failed visibility check. |
| `81:C58C` | `A7 CA` | `81` | `81:CAA7` | `81:C58B` | Consume an accepted cutter column. |
| `81:CAB4` | `35 CA` | `81` | `81:CA35` | `81:CAB3` | Choose the boss's disarmed selector group. |
| `81:CA41` | `07 8F 84` | encoded | `84:8F07` | `81:CA40` | Set the boss script before issuing the fragment batch. |
| `81:CAD3` | `D3 82 82` | encoded | `82:82D3` | `81:CAD2` | Find a free type 1 slot for this fragment. |
| `81:C5A6` | `03 9B 84` | encoded | `84:9B03` | `81:C5A5` | Shared player interaction after returning from the hit path. |
| `81:C5B5` | `B4 80 82` | encoded | `82:80B4` | `81:C5B4` | Boss visibility continuation independent of the child. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:DC4C` | `035C4C` | `88:E9D3` | 4 | 1 | 1 | 4 | Sequence selector per ordinal. |
| `86:DC50` | `035C50` | `88:E9CE` | 4 | 1 | 1 | 4 | Orientation flags ORed into +$11. Only ordinals zero and three set bit six. |
| `86:DC54` | `035C54` | `88:E9E0` | 4 | 2 | 2 | 8 | Signed integer X offsets added before the first movement. |
| `86:DC5C` | `035C5C` | `88:E9E8` | 4 | 2 | 2 | 8 | Signed integer Y offsets added before the first movement. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D35B

Ordinary type 1 pass iterates 31 slots of 32 bytes at $1928 through $1CE8.

```asm
; Source    M   X   Instruction       Interpretation
80:D35B   8   8   REP #$20
80:D35D  16   8   LDA #$1928        ; First slot base.
80:D360  16   8   TCD               ; Make D the current record address.
80:D361  16   8   SEP #$30          ; Use byte widths before each status and ID load.
80:D363   8   8   LDA $00
80:D365   8   8   BEQ $80:D372      ; Skip an unoccupied record.
80:D367   8   8   LDA #$80
80:D369   8   8   TRB $0E           ; Clear bit 7 of the visibility byte before executing this controller.
80:D36B   8   8   LDA $0A           ; Read the type 1 selector.
80:D36D   8   8   ASL A             ; Multiply by two for the program-bank word table.
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; Call the bridge indexed through $80:F3CF.
80:D372   8   8   REP #$21          ; Restore word accumulator and clear carry.
80:D374  16   8   TDC
80:D375  16   8   ADC #$0020        ; Next record is 32 bytes later.
80:D378  16   8   CMP #$1D08
80:D37B  16   8   BCC $80:D360      ; Loop below the exclusive $1D08 limit.
80:D37D  16   8   SEP #$30
80:D37F   8   8   RTS
```

### 80:D380

Restricted pass dispatches only records with negative status bytes.

```asm
; Source    M   X   Instruction       Interpretation
80:D380   8   8   REP #$20
80:D382  16   8   LDA #$1928
80:D385  16   8   TCD               ; Install this slot as D.
80:D386  16   8   SEP #$30          ; Select byte register widths.
80:D388   8   8   LDA $00
80:D38A   8   8   BEQ $80:D3A3      ; An empty slot does no work.
80:D38C   8   8   BPL $80:D39B      ; Positive status bypasses controller execution.
80:D38E   8   8   LDA #$80
80:D390   8   8   TRB $0E           ; Clear visibility bit 7 for a negative status.
80:D392   8   8   LDA $0A           ; Read the same selector as the ordinary pass.
80:D394   8   8   ASL A
80:D395   8   8   TAX
80:D396   8   8   JSR ($F3CF,X)     ; Call through the same table after doubling the ID.
80:D399   8   8   BRA $80:D3A3      ; Advance without also taking the positive-status branch.
```

### 80:D39B

Restricted positive-status path and loop tail.

```asm
; Source    M   X   Instruction       Interpretation
80:D39B   8   8   LDA $0E
80:D39D   8   8   BPL $80:D3A3      ; A clear sign bit in +$0E suppresses even the visibility refresh.
80:D39F   8   8   JSL $8280B4       ; Refresh the common actor queue without advancing the local phase.
80:D3A3   8   8   REP #$21
80:D3A5  16   8   TDC
80:D3A6  16   8   ADC #$0020        ; Advance by one 32-byte slot.
80:D3A9  16   8   CMP #$1D08
80:D3AC  16   8   BCC $80:D385      ; Use the same exclusive bound as the ordinary pass.
80:D3AE  16   8   SEP #$30
80:D3B0   8   8   RTS
```

### 80:F47A

The $07 directory word selects this two-instruction bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F47A   8   8   JSL $88E9BA       ; Enter bank $88 with the effect slot at D and M8/X8.
80:F47E   8   8   RTS               ; Return from the long call to whichever slot pass invoked it.
```

### 88:E9BA

Initialize exactly once and choose the control bytes indexed by the cutter fragment number.

```asm
; Source    M   X   Instruction       Interpretation
88:E9BA   8   8   LDA $01           ; Read a flag rather than a table index.
88:E9BC   8   8   BNE $88:EA16      ; Any nonzero value skips all setup and both random draws.
88:E9BE   8   8   INC $01           ; Mark initialized.
88:E9C0   8   8   LDA #$29
88:E9C2   8   8   STA $11           ; Start with attribute byte $29.
88:E9C4   8   8   STZ $18           ; Clear +$18.
88:E9C6   8   8   STZ $12           ; Choose visibility queue zero.
88:E9C8   8   8   LDA #$76
88:E9CA   8   8   STA $16           ; Store the controller resource selector $76.
88:E9CC   8   8   LDX $0B           ; Read the fragment index 0 through 3 as supplied by the boss.
88:E9CE   8   8   LDA $DC50,X       ; Read the orientation flag at DBR:$DC50 plus the index.
88:E9D1   8   8   TSB $11           ; Set bit 6 for fragments 0 and 3. Fragments 1 and 2 retain the base byte.
88:E9D3   8   8   LDA $DC4C,X       ; Choose selector $11 for indices 0 and 1 or $12 for indices 2 and 3.
88:E9D6   8   8   JSL $848F07       ; Initialize the selected script. The service saves and restores the register widths.
88:E9DA   8   8   LDA $0B           ; Reload the index after the call.
88:E9DC   8   8   ASL A
88:E9DD   8   8   TAX               ; Double it for two-byte coordinate entries.
```

### 88:E9DE

Apply integer offsets, draw a horizontal speed and select its sign from attribute bit 6.

```asm
; Source    M   X   Instruction       Interpretation
88:E9DE   8   8   REP #$20
88:E9E0  16   8   LDA $DC54,X       ; Read signed word at $86:DC54 plus twice the index.
88:E9E3  16   8   CLC
88:E9E4  16   8   ADC $05
88:E9E6  16   8   STA $05           ; Add the offset to integer X without changing the fractional byte.
88:E9E8  16   8   LDA $DC5C,X       ; Read the corresponding word from $86:DC5C.
88:E9EB  16   8   CLC
88:E9EC  16   8   ADC $08
88:E9EE  16   8   STA $08           ; Add the signed Y offset.
88:E9F0  16   8   JSL $849086       ; Advance the shared generator with a word accumulator. The helper restores P.
88:E9F4  16   8   AND #$01FF        ; Use the low nine returned bits for magnitude, 0 through 511 subpixels per update.
88:E9F7  16   8   STA $1A           ; Store the provisional positive value.
88:E9F9  16   8   LDA $10           ; Read the word at +$10. Its bit 14 is bit 6 of +$11.
88:E9FB  16   8   ASL A
88:E9FC  16   8   ASL A
88:E9FD  16   8   BCS $88:EA07      ; Two shifts place that bit in carry. A set bit retains the positive magnitude.
88:E9FF  16   8   LDA $1A
88:EA01  16   8   EOR #$FFFF        ; Complement the word, then increment to negate it.
88:EA04  16   8   INC A
88:EA05  16   8   STA $1A           ; Store nonpositive horizontal speed for indices 1 and 2.
```

### 88:EA07

Draw upward velocity and install the acceleration byte.

```asm
; Source    M   X   Instruction       Interpretation
88:EA07  16   8   JSL $849086       ; Advance the same generator a second time.
88:EA0B  16   8   AND #$01FF        ; Mask the new return value to nine bits.
88:EA0E  16   8   STA $1C           ; Initial upward speed is nonnegative before gravity.
88:EA10  16   8   SEP #$20
88:EA12   8   8   LDA #$2C
88:EA14   8   8   STA $1E           ; Only byte +$1E is required. The gravity helper masks the word to its low byte.
```

### 88:EA16

Both fresh and established fragments move before the parity filter.

```asm
; Source    M   X   Instruction       Interpretation
88:EA16   8   8   JSL $8281E8       ; Subtract 44 subpixels from upward velocity before integrating X and Y, including the first visit.
88:EA1A   8   8   JSL $848EEA       ; Advance the script regardless of the subsequent parity check.
88:EA1E   8   8   LDA $0B
88:EA20   8   8   EOR $0B9B         ; XOR the fragment index with the global frame byte.
88:EA23   8   8   LSR A             ; Carry receives the low parity bit.
88:EA24   8   8   BCC $88:EA32      ; Equal parity returns directly. No visibility refresh or release happens on this branch.
88:EA26   8   8   JSL $8280B4       ; For opposite parity, run the common visibility and queue service.
88:EA2A   8   8   LDA $0E           ; Test its visibility result.
88:EA2C   8   8   BNE $88:EA32      ; A nonzero result retains the fragment.
88:EA2E   8   8   JML $828398       ; On a miss, clear words at +$00, +$02 and +$0E via the local release entry and return to the bridge.
```

### 88:EA32

Shared retained exit.

```asm
; Source    M   X   Instruction       Interpretation
88:EA32   8   8   RTL               ; Return on equal parity or a successful visibility refresh.
```

### 81:C580

The boss tests weapon columns on the accepted-hit path.

```asm
; Source    M   X   Instruction       Interpretation
81:C580   8   8   LDA $1F1D         ; Read the current weapon column from low WRAM.
81:C583   8   8   CMP #$0D
81:C585   8   8   BEQ $81:C58B      ; Column $0D qualifies.
81:C587   8   8   CMP #$16
81:C589   8   8   BNE $81:C58E      ; All remaining columns except $16 skip the arm counter.
81:C58B   8   8   JSR $CAA7         ; Both cutter columns call the same countdown and allocation path.
```

### 81:CAA7

Commit arm loss and save the selected animation state before trying to allocate effects.

```asm
; Source    M   X   Instruction       Interpretation
81:CAA7   8   8   LDA $0C
81:CAA9   8   8   BEQ $81:CAF5      ; A zero count prevents repeated arm loss.
81:CAAB   8   8   DEC $0C           ; Consume one accepted cutter hit.
81:CAAD   8   8   BNE $81:CAF5      ; Only the transition to zero attempts the burst.
81:CAAF   8   8   INC $36           ; Set the disarmed state by incrementing +$36.
81:CAB1   8   8   LDA #$04
81:CAB3   8   8   JSR $CA35         ; Resolve selector index 4 with the new disarmed bank of five entries already selected.
81:CAB6   8   8   LDA $17
81:CAB8   8   8   STA $2C           ; Save the selected +$17 byte at +$2C.
81:CABA   8   8   LDA $0F
81:CABC   8   8   STA $10           ; Save flags +$0F in +$10.
81:CABE   8   8   LDA $13
81:CAC0   8   8   STA $3E           ; Save timer +$13 in +$3E.
81:CAC2   8   8   LDA $14
81:CAC4   8   8   STA $31           ; Save the low script pointer byte.
81:CAC6   8   8   LDA $15
81:CAC8   8   8   STA $32           ; Save the high script pointer byte.
81:CACA   8   8   LDA #$0A
81:CACC   8   8   STA $3D           ; Set the resume state to $0A.
81:CACE   8   8   STZ $03           ; Reset the local substate.
81:CAD0   8   8   LDY #$03          ; Start Y at three. The allocator widens indexes and preserves the numeric Y value.
```

### 81:CAD2

First allocation enters with byte registers. Subsequent iterations can enter with both widths wide.

```asm
; Source    M   X   Instruction       Interpretation
81:CAD2   8   8   JSL $8282D3       ; The first instruction in $82:82D3 forces M16/X16, scans from $1928 in $20-byte strides and returns M8/X16 with Z set for a free word. JSL itself is width-independent.
```

### 81:CAD6

Assign one type 1 slot and copy the boss integer coordinates.

```asm
; Source    M   X   Instruction       Interpretation
81:CAD6   8  16   BNE $81:CAF3      ; Allocator failure stops the burst, retaining earlier successes and the disarmed state.
81:CAD8   8  16   INC $0000,X       ; Increment the slot status from zero to one.
81:CADB   8  16   LDA #$07
81:CADD   8  16   STA $000A,X       ; Write ID $07 into the small-effect pool, independent of other $07 selectors.
81:CAE0   8  16   TYA               ; Transfer the low byte of the descending Y index.
81:CAE1   8  16   STA $000B,X       ; Store the fragment parameter.
81:CAE4   8  16   REP #$20
81:CAE6  16  16   LDA $05
81:CAE8  16  16   STA $0005,X       ; Copy whole-pixel X.
81:CAEB  16  16   LDA $08
81:CAED  16  16   STA $0008,X       ; Copy whole-pixel Y. Neither fraction is touched by this producer.
```

### 81:CAF0

Repeat with word registers until the signed index becomes negative.

```asm
; Source    M   X   Instruction       Interpretation
81:CAF0  16  16   DEY
81:CAF1  16  16   BPL $81:CAD2      ; Y values following the decrement are 2, 1, 0 and $FFFF. The last ends the loop.
```

### 81:CAF3

Restore byte widths and return to the hit handler.

```asm
; Source    M   X   Instruction       Interpretation
81:CAF3  16  16   SEP #$30          ; SEP sets M8/X8 after either the exhausted-pool or completed-loop exit. The early count checks jump directly to RTS in byte mode.
81:CAF5   8   8   RTS
```

### 81:C47A

Initial cutter count in the boss setup.

```asm
; Source    M   X   Instruction       Interpretation
81:C47A   8   8   LDA #$03
81:C47C   8   8   STA $0C           ; The producer's +$0C starts at three. This byte belongs to the boss, not the 32-byte child slot.
```

### 81:CA35

The caller at $81:CAB3 passes four to the boss's two-group selector.

```asm
; Source    M   X   Instruction       Interpretation
81:CA35   8   8   LDX $36           ; Read the arm-loss latch.
81:CA37   8   8   BEQ $81:CA3C      ; Zero uses the intact group.
81:CA39   8   8   CLC
81:CA3A   8   8   ADC #$05          ; With lost arms add five to the supplied index.
81:CA3C   8   8   TAX
81:CA3D   8   8   LDA $C61B,X       ; Index nine at $86:C624 yields $0E in this image.
81:CA40   8   8   JSL $848F07       ; Select the boss script before preserving the new script state.
81:CA44   8   8   RTS
```

### 81:C58E

Common boss continuation for both weapon columns and noncutters.

```asm
; Source    M   X   Instruction       Interpretation
81:C58E   8   8   LDA $3C
81:C590   8   8   BEQ $81:C59D      ; Skip the recoil countdown when zero.
81:C592   8   8   DEC A
81:C593   8   8   STA $3C           ; Store the decremented count.
81:C595   8   8   AND #$03
81:C597   8   8   BNE $81:C59D      ; Clear the attribute bits only on the masked zero result.
81:C599   8   8   LDA #$0E
81:C59B   8   8   TRB $11           ; Clear bits 1 through 3 of the boss attribute.
81:C59D   8   8   LDA #$80
81:C59F   8   8   TSB $27           ; Set bit 7 in the boss health byte.
81:C5A1   8   8   LDA $3B
81:C5A3   8   8   BNE $81:C5A9      ; Nonzero +$3B suppresses this contact call.
81:C5A5   8   8   JSL $849B03       ; Run the ordinary player-contact service.
81:C5A9   8   8   LDA $0BCF
81:C5AC   8   8   AND #$7F
81:C5AE   8   8   BNE $81:C5B4      ; A nonzero low-seven-bit player health value bypasses inhibition.
81:C5B0   8   8   LDA #$01
81:C5B2   8   8   STA $30           ; Set +$30 if player health tested zero.
81:C5B4   8   8   JML $8280B4       ; Tail transfer to the common visibility path.
```

### 84:9086

The two random calls each save the caller status. For incoming word seed S let P be three times S modulo 65536.

```asm
; Source    M   X   Instruction       Interpretation
84:9086  16   8   PHP               ; Preserve the caller's word accumulator mode.
84:9087  16   8   REP #$20
84:9089  16   8   LDA $0BA6         ; Read the previous seed word.
84:908C  16   8   ASL A
84:908D  16   8   CLC
84:908E  16   8   ADC $0BA6         ; Add S after doubling with carry cleared, producing P.
84:9091  16   8   XBA               ; After swapping bytes the hidden high byte is the low byte of P.
84:9092  16   8   SEP #$20
84:9094   8   8   STA $0BA7         ; Write the high byte of P to the seed high byte.
84:9097   8   8   CLC
84:9098   8   8   ADC $0BA6         ; Add the original seed low byte to the current low accumulator byte without carry.
84:909B   8   8   STA $0BA6         ; Store this wrapped sum as the new seed low byte.
84:909E   8   8   PLP               ; Restore M16. The caller masks nine bits of A, so bit 8 is the low bit of P, equal to the low bit of the previous seed.
```

### 84:909F

Return the accumulator value with caller widths restored.

```asm
; Source    M   X   Instruction       Interpretation
84:909F  16   8   RTL               ; Both effect call sites use M16. The ninth bit need not match bit 8 of the stored seed.
```

### 82:81E8

Gravity entry to the signed motion helper.

```asm
; Source    M   X   Instruction       Interpretation
82:81E8   8   8   PHP               ; Save caller P before using M16.
82:81E9   8   8   REP #$20
82:81EB  16   8   SEC
82:81EC  16   8   LDA $1E
82:81EE  16   8   AND #$00FF        ; Mask the gravity parameter to eight bits.
82:81F1  16   8   SBC $1C           ; Subtract the prior upward velocity from gravity.
82:81F3  16   8   EOR #$FFFF
82:81F6  16   8   INC A
82:81F7  16   8   STA $1C           ; After complement and increment the result is previous upward speed minus gravity, modulo 65536.
82:81F9  16   8   BRA $82:820B      ; Enter the integrator after its separate status-save instruction.
```

### 82:820B

Integrate one horizontal and vertical displacement with signed carry propagation.

```asm
; Source    M   X   Instruction       Interpretation
82:820B  16   8   REP #$21          ; Widen A and clear carry for X.
82:820D  16   8   LDA $04
82:820F  16   8   ADC $1A
82:8211  16   8   STA $04           ; Add signed X velocity to the fraction and low integer byte.
82:8213  16   8   SEP #$20
82:8215   8   8   LDA #$00
82:8217   8   8   BIT $1B
82:8219   8   8   BPL $82:821C      ; For a negative velocity decrement zero to form sign extension $FF.
82:821B   8   8   DEC A
82:821C   8   8   ADC $06
82:821E   8   8   STA $06           ; Propagate the X carry to the high integer byte.
82:8220   8   8   REP #$20
82:8222  16   8   SEC
82:8223  16   8   LDA $07
82:8225  16   8   SBC $1C
82:8227  16   8   STA $07           ; Subtract updated upward speed from Y fraction and low integer byte.
82:8229  16   8   SEP #$20
82:822B   8   8   STZ $0000
82:822E   8   8   BIT $1D
82:8230   8   8   BPL $82:8235      ; A nonnegative upward word uses zero sign extension.
82:8232   8   8   DEC $0000         ; A negative upward word uses $FF for the high-byte subtraction.
82:8235   8   8   LDA $09
82:8237   8   8   SBC $0000
82:823A   8   8   STA $09           ; Finish Y with borrow propagation.
82:823C   8   8   PLP               ; Restore the caller's byte widths.
```

### 82:823D

Return to the fragment after its movement.

```asm
; Source    M   X   Instruction       Interpretation
82:823D   8   8   RTL               ; RTL resumes at $88:EA1A.
```

## Sources

- `docs/bosses/encounters/X1-LaunchOctopus.md`
- `docs/bosses/review/X1-LaunchOctopus.md`
- `docs/parity/native-code/x1/x1-launch-octopus.md`
- `XSharp.Bosses.X1/Controllers/LaunchOctopusControl.cs`
- `XSharp.Bosses.X1/OctopusShot.cs`
- `XSharp.Bosses.X1/Octopus.cs`
- `docs/parity/native-code/x1/x1-service-8198f2.md`
- `XSharp.Tests/X1LaunchOctopusControlTests.cs`
- `tools/parity/test_x1_effect_tables.py`

## Open questions

- The controller proves a dynamic producer, not a fixed number of live fragments. The allocator can return early and leaves previous successes intact. The children keep the fractions already in each slot. Live slot contents and actual order of random draws across other actors are unresolved.
- The signed descriptor offsets assume DBR $86 as in the local Launch Octopus review. The producer supplies indices 0 through 3. There is no local bound check for arbitrary other indices. No image, display timing or runtime replay comparison was performed.
- The C# OctopusFragment.OnThink in OctopusShot.cs checks its camera box before moving on every call. In this ROM the visibility and retirement test follows integration and is skipped on equal parity. Present sets Visible on equal parity against Engine.FrameCounter, whereas the CPU invokes its queue service on opposite parity against $0B9B. Counter alignment and any resulting visible difference are unverified.
