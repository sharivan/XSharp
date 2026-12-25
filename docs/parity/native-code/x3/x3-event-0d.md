# X3 — Intro fixed-color pulse and camera signal

X3 USA, SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. All 35 type 2 directory words resolve to exactly one route to $39:BACE, ID $0D. Its sole placement is stage 00 Intro, native row 79 at (6272,640), subtype $00, corresponding to the seven-byte record at $3C:D0BF. The handler needs a camera-admitted 16-byte slot. It checks for another occupied slot with the same ID once and never checks the camera, coordinates or subtype itself. A separate type 0 ID $08 at (6136,679) writes $1F53. Initialization is dispatch 0. With uninterrupted updates the peak level 11 spans dispatches 88 through 103. If the signal stays set from dispatch 160, the pulse retains blue alone at 184 and clears all five shadow bytes at 185. If asserted just after the level rebounded at 160, it misses that descent and moves those last two events to 304 and 305. These are controller dispatch counts, independent of NMI presentation timing.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 2 slot (D=$1D18 + $10*n, n=0..15) | +$00 | 1 | Active byte for the regular type 2 pass. A zero byte skips dispatch. The duplicate helper separately tests the full word at +$00. | `80:DB65`, `80:DB67`, `39:BAD9` |
| Type 2 slot (D=$1D18 + $10*n, n=0..15) | +$01 | 1 | Byte offset in the $39:BAD3 state table. $00 initializes, $02 runs the pulse and $04 clears it. | `39:BACE`, `39:BAD0`, `39:BAE2`, `39:BB43` |
| Type 2 slot (D=$1D18 + $10*n, n=0..15) | +$03 | 1 | Divider in visits to state $02. Initialized to eight and reloaded on zero before updating the color. | `39:BAEA`, `39:BB13`, `39:BB15`, `39:BB19` |
| Type 2 slot (D=$1D18 + $10*n, n=0..15) | +$0A | 1 | Native ID $0D. The outer pass doubles it for the word table. The duplicate check compares the undoubled ID across all occupied records. | `80:DB69`, `80:DB6B`, `39:BAD9` |
| Type 2 slot (D=$1D18 + $10*n, n=0..15) | +$0C | 2 | Optional little-endian source-marker address in bank $7E. The tail release clears the byte there when this word is nonzero. | `39:BB0F` |
| Type 2 slot (D=$1D18 + $10*n, n=0..15) | +$0E | 1 | Signed change to the working level per divider expiry. $01 rises, $FF falls. Direction is tested with bit 7. | `39:BAE6`, `39:BB1F`, `39:BB24`, `39:BB2E`, `39:BB4F` |
| Low WRAM ($7E:0000) | +$00C9 | 1 | CGWSEL shadow. Enabled with $01, cleared on normal cleanup and preserved on duplicate rejection. | `39:BAEE`, `39:BB09` |
| Low WRAM ($7E:0000) | +$00CA | 1 | CGADSUB shadow. $83 selects subtraction for BG1 and BG2 with the half-result bit clear. | `39:BAF3`, `39:BB0C` |
| Low WRAM ($7E:0000) | +$00CB | 1 | Red fixed-color component. The ordinary value is floor(level / 2), ranging from zero to five. | `39:BAF6`, `39:BB00`, `39:BB5D` |
| Low WRAM ($7E:0000) | +$00CC | 1 | Green component and working level. Ordinary published values are zero through eleven. Threshold corrections occur after the tentative byte write. | `39:BAF9`, `39:BB03`, `39:BB21`, `39:BB32`, `39:BB53`, `39:BB56` |
| Low WRAM ($7E:0000) | +$00CD | 1 | Blue component. Matches green on normal samples but stays at one for the last dispatch before cleanup. | `39:BAFC`, `39:BB06`, `39:BB45`, `39:BB59` |
| Low WRAM ($7E:0000) | +$1F53 | 1 | Nonzero allows the descending pulse to reach zero. The Intro type 0 signal actor writes one and the pulse does not clear it. | `39:BB37`, `39:BB3A`, `01:E5CD` |
| Low WRAM ($7E:0000) | +$1E5D | 2 | Integer camera left in pixels, compared as an unsigned word with $1400 by the separate signal actor. | `01:E5C1`, `01:E5C4` |
| Type 0 signal object (separate direct page) | +$01 | 1 | State offset for the type 0 actor. It goes from $00 to $0E, then requests $0A for the post-state exit when the threshold is reached. | `01:E439`, `01:E43E`, `01:E465`, `01:E5D2` |
| Type 0 signal object (separate direct page) | +$05 | 2 | Integer stage X in pixels, copied to local +$1A on initialization. Used alongside the Y word at +$08 by the post-state presence helper. | `01:E469`, `01:E46B`, `01:E444` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F6E9` | `4D F7` | `80` | `80:F74D` | `80:DB6D` | Directory index $0D at $80:F6CF + 2*$0D. The $80 alias is used consistently for the directory, dispatch instruction and veneer. |
| `80:F74E` | `CE BA 39` | encoded | `39:BACE` | `80:F74D` | Unique long-call operand for the Intro pulse. The following RTS returns to the outer loop. |
| `39:BAD3` | `D9 BA` | `39` | `39:BAD9` | `39:BAD0` | State offset $00 selects initialization and the duplicate scan. |
| `39:BAD5` | `13 BB` | `39` | `39:BB13` | `39:BAD0` | State offset $02 selects the divider and color update. |
| `39:BAD7` | `00 BB` | `39` | `39:BB00` | `39:BAD0` | State offset $04 clears the shared shadows before retiring. |
| `39:BADA` | `E8 D3 04` | encoded | `04:D3E8` | `39:BAD9` | Count other matching small slots as a byte length in Y. |
| `39:BB10` | `17 D9 02` | encoded | `02:D917` | `39:BB0F` | Long tail jump that rearms the source and clears the controller record. |
| `01:E453` | `63 E4` | `01` | `01:E463` | `01:E43B` | Signal object state $00 initializes its own slot. |
| `01:E461` | `BF E5` | `01` | `01:E5BF` | `01:E43B` | Signal object state $0E compares camera left, beginning on its second dispatch. |
| `01:E445` | `8A D5 02` | encoded | `02:D58A` | `01:E444` | Presence check on the nonterminal signal object. Carry set means outside the accepted camera band. |
| `01:E44B` | `17 D9 02` | encoded | `02:D917` | `01:E44A` | Rearm the source marker on an out-of-band signal actor. |
| `01:E450` | `28 D9 02` | encoded | `02:D928` | `01:E44F` | Terminal signal release skips the source-marker clear. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DB65

Locate the regular type 2 call using the bank $80 mirror of $00:DB65.

```asm
; Source    M   X   Instruction       Interpretation
80:DB65   8   8   LDA $00           ; The pass starts with D=$1D18, strides $10 and stops before $1E18. SEP #$30 at $DB63 selects byte widths on every iteration.
80:DB67   8   8   BEQ $80:DB70      ; Skip slots whose active byte is zero.
80:DB69   8   8   LDA $0A           ; Use +$0A as the type 2 ID. The pulse uses $0D.
80:DB6B   8   8   ASL A             ; Double the byte to index two-byte words, yielding $1A for this ID.
80:DB6C   8   8   TAX
80:DB6D   8   8   JSR ($F6CF,X)     ; The word at $F6CF+$1A resolves to $F74D in the calling program bank. Bank $80 here is the inventory alias of bank $00.
```

### 80:F74D

Enter the pulse handler through the unique type 2 veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:F74D   8   8   JSL $39BACE       ; Pass the slot direct page and byte register widths through the long call.
80:F751   8   8   RTS               ; Return to the type 2 loop after either a normal RTL or the tail-call release.
```

### 39:BACE

Dispatch on the local state as a byte offset into a three-word table.

```asm
; Source    M   X   Instruction       Interpretation
39:BACE   8   8   LDX $01           ; Read the slot's state without shifting it.
39:BAD0   8   8   JMP ($BAD3,X)     ; Use the bank $39 words at $BAD3, $BAD5 and $BAD7 for offsets $00, $02 and $04. No local range check is present.
```

### 39:BAD9

Reject a duplicate before enabling the fixed-color operation.

```asm
; Source    M   X   Instruction       Interpretation
39:BAD9   8   8   JSL $04D3E8       ; Scan sixteen $10-byte slots at $1D18 through $1E08. Each occupied matching +$0A other than the caller adds two to Y. The scanner returns with M8 X8.
39:BADD   8   8   TYA               ; Test the byte length returned in Y, which is zero for no other instance.
39:BADE   8   8   BNE $39:BB0F      ; Branch directly to release on a duplicate, preserving the color state of the other controller.
39:BAE0   8   8   LDA #$02
39:BAE2   8   8   STA $01           ; Select offset $02 for subsequent updates.
39:BAE4   8   8   LDA #$01
39:BAE6   8   8   STA $0E           ; Initialize the signed per-step change to +1.
39:BAE8   8   8   LDA #$08
39:BAEA   8   8   STA $03           ; Load eight without decrementing on the initialization dispatch.
39:BAEC   8   8   LDA #$01
39:BAEE   8   8   STA $00C9         ; Set the CGWSEL shadow to $01. The NMI copy writes it to $2130 at ROM source $08:8101.
39:BAF1   8   8   LDA #$83
39:BAF3   8   8   STA $00CA         ; Set CGADSUB to $83 for unhalved fixed-color subtraction on BG1 and BG2. Its transfer is at $08:8106.
39:BAF6   8   8   STZ $00CB         ; Clear red.
39:BAF9   8   8   STZ $00CC         ; Clear green, the working level.
39:BAFC   8   8   STZ $00CD         ; Clear blue before the first eight-update interval.
39:BAFF   8   8   RTL
```

### 39:BB00

Clear the shared shadows and release the local slot.

```asm
; Source    M   X   Instruction       Interpretation
39:BB00   8   8   STZ $00CB         ; State $04 clears the red shadow.
39:BB03   8   8   STZ $00CC         ; Clear the working green level.
39:BB06   8   8   STZ $00CD         ; Remove the one remaining blue unit.
39:BB09   8   8   STZ $00C9         ; Clear the color-math selection shadow.
39:BB0C   8   8   STZ $00CA         ; Clear the subtraction and plane mask.
39:BB0F   8   8   JML $02D917       ; The duplicate path enters here too. $02:D917 clears the linked $7E source byte when +$0C is nonzero, then clears slot words +$00, +$02 and +$0E and returns long.
```

### 39:BB13

Run the eight-dispatch divider and clamp the rising edge.

```asm
; Source    M   X   Instruction       Interpretation
39:BB13   8   8   DEC $03           ; Count down once per state-$02 visit.
39:BB15   8   8   BNE $39:BB60      ; Skip all color and signal operations while the remaining byte is nonzero.
39:BB17   8   8   LDA #$08
39:BB19   8   8   STA $03           ; Reload eight before computing the next level.
39:BB1B   8   8   LDA $00CC
39:BB1E   8   8   CLC
39:BB1F   8   8   ADC $0E           ; Add signed byte +$0E to the green shadow with carry cleared. $FF subtracts one modulo 256.
39:BB21   8   8   STA $00CC         ; Write the tentative level before testing direction.
39:BB24   8   8   BIT $0E           ; Memory BIT supplies N from bit 7 of the step, leaving the tentative level in A.
39:BB26   8   8   BMI $39:BB37      ; Only the descending path reads the signal.
39:BB28   8   8   CMP #$0C
39:BB2A   8   8   BCC $39:BB56      ; On an increase below 12, publish the level directly.
39:BB2C   8   8   LDA #$FF
39:BB2E   8   8   STA $0E           ; At the upper threshold switch to a step of minus one.
39:BB30   8   8   LDA #$0B
39:BB32   8   8   STA $00CC         ; Clamp 12 back to 11. The peak persists for a second full interval.
39:BB35   8   8   BRA $39:BB56      ; Publish the corrected level rather than the tentative 12.
```

### 39:BB37

Sample the independent signal only while decreasing.

```asm
; Source    M   X   Instruction       Interpretation
39:BB37   8   8   LDA $1F53         ; Read the whole $1F53 byte without a bit mask.
39:BB3A   8   8   BEQ $39:BB46      ; With no signal, take the bouncing path.
39:BB3C   8   8   LDA $00CC
39:BB3F   8   8   BNE $39:BB56      ; For a signaled nonzero level, publish the descending color normally.
39:BB41   8   8   LDA #$04
39:BB43   8   8   STA $01           ; On reaching zero select cleanup for the following dispatch.
39:BB45   8   8   RTL               ; Return before blue and red are recomputed. The previous level one left blue at one and red at zero.
```

### 39:BB46

Bounce back to five when no signal has arrived.

```asm
; Source    M   X   Instruction       Interpretation
39:BB46   8   8   LDA $00CC
39:BB49   8   8   CMP #$04          ; Compare the new green level against four as an unsigned byte.
39:BB4B   8   8   BCS $39:BB56      ; Keep level four on the descent. Only a lower value reverses direction.
39:BB4D   8   8   LDA #$01
39:BB4F   8   8   STA $0E           ; Set the next step to +1.
39:BB51   8   8   LDA #$05
39:BB53   8   8   STA $00CC         ; Replace the tentative three with five on the ordinary unsignaled trajectory.
```

### 39:BB56

Update the other two color components and return.

```asm
; Source    M   X   Instruction       Interpretation
39:BB56   8   8   LDA $00CC         ; Reload the final working level after any clamp or reversal.
39:BB59   8   8   STA $00CD         ; Copy green to blue.
39:BB5C   8   8   LSR A             ; Divide the unsigned level by two, discarding the low bit.
39:BB5D   8   8   STA $00CB         ; Use that half-level for red. ROM sources $08:8118 through $08:812A select the three components for separate $2132 writes.
39:BB60   8   8   RTL               ; Also the direct return for the seven intervening divider visits.
```

### 01:E439

Dispatch the separate type 0 signal actor and perform the post-state check.

```asm
; Source    M   X   Instruction       Interpretation
01:E439   8   8   LDX $01           ; The stage 00 type 0 row 75 at $3C:D0A1 has ID $08 and uses a separate object record from the pulse. Its $00:F4F0 veneer enters here.
01:E43B   8   8   JSR ($E453,X)     ; Call the state word indexed by the byte offset at +$01 in program bank $01.
01:E43E   8   8   LDA $01
01:E440   8   8   CMP #$0A
01:E442   8   8   BEQ $01:E44F      ; Terminal offset $0A skips the proximity test and releases without clearing the source marker.
01:E444   8   8   JSL $02D58A       ; On other returns, including initialization, test unsigned (x - camera left + 64) < 384 and (y - camera top + 64) < 352.
01:E448   8   8   BCC $01:E44E      ; Clear carry retains the object. At (6136,679), integer left must lie in [5817,6201) and top in [392,744).
01:E44A   8   8   JML $02D917       ; An out-of-band actor exits through the source-rearming release.
```

### 01:E44E

Retain the signal actor for another dispatch.

```asm
; Source    M   X   Instruction       Interpretation
01:E44E   8   8   RTL               ; Return to its own type 0 veneer.
```

### 01:E44F

Release a completed signal actor without rearming.

```asm
; Source    M   X   Instruction       Interpretation
01:E44F   8   8   JML $02D928       ; Jump past the source-link clear at $02:D917. The global signal is left set.
```

### 01:E463

Initialize the stage object without testing the camera threshold yet.

```asm
; Source    M   X   Instruction       Interpretation
01:E463   8   8   LDA #$0E
01:E465   8   8   STA $01           ; Set state offset $0E for the next dispatch. The current dispatch still performs the outer proximity check.
01:E467   8   8   REP #$20          ; Switch only A to word width for the three setup writes.
01:E469  16   8   LDA $05
01:E46B  16   8   STA $1A           ; Save the integer placement X in +$1A.
01:E46D  16   8   LDA #$D7F7
01:E470  16   8   STA $20           ; Set object word +$20 to $D7F7. The signal check does not read this word.
01:E472  16   8   LDA #$00B4
01:E475  16   8   STA $1E           ; Set object word +$1E to $00B4.
01:E477  16   8   SEP #$20          ; Return to byte accumulator mode before the state dispatcher resumes.
01:E479   8   8   RTS
```

### 01:E5BF

Set the separate signal at an unsigned camera-left threshold.

```asm
; Source    M   X   Instruction       Interpretation
01:E5BF   8   8   REP #$20          ; Use a 16-bit accumulator to compare the integer scroll position.
01:E5C1  16   8   LDA $1E5D
01:E5C4  16   8   CMP #$1400        ; Threshold $1400 is 5120 pixels. Equality qualifies.
01:E5C7  16   8   SEP #$20          ; Restore byte A without changing comparison carry.
01:E5C9   8   8   BCC $01:E5D4      ; Below the threshold return for the post-state proximity test.
01:E5CB   8   8   LDA #$01
01:E5CD   8   8   STA $1F53         ; Write one to the shared signal tested at $39:BB37. This can precede pulse admission.
01:E5D0   8   8   LDA #$0A
01:E5D2   8   8   STA $01           ; Request the terminal path at $01:E44F, so the proximity check cannot undo the write.
01:E5D4   8   8   RTS               ; Return to the post-state decision in $01:E43E.
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/type2-runtime-coverage.md`
- `docs/levels/x3-event-review.md`
- `docs/parity/native-code/x3/x3-interrupts.md`
- `docs/parity/native-code/x3/x3-fortress-boss.md`
- `docs/parity/native-code/x3/x3-proximity.md`
- `XSharp.LevelSandbox/Assets/Levels/X3/00.xlevel`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `XSharp/Engine/Entities/Logical/X3IntroPulse.cs`
- `XSharp/Engine/HighwayLighting.cs`
- `XSharp.Tests/X3IntroPulseTests.cs`

## Open questions

- The package native-event array matches the source inventory hash. MMXCoreLoader exports the pulse and signal separately. X3IntroPulse models the held peak and final blue residue. HighwayLighting applies subtraction to private tile palettes. This static comparison establishes neither the actual admission frame nor the PPU output on a specific frame. No runtime tests or emulator traces were run.
- The ROM rereads a global byte only on downward steps. XSharp uses a per-layout SignalReceived latch that survives OnSpawn. A later external clear of $1F53 or another same-ID slot in a different layout could distinguish these representations. No such occurrence was established in Intro.
- The observed type 0 path uses states $00 and $0E. Other object states, unrelated writers to the color shadows and the exact interleaving of camera admission, signal dispatch, pulse dispatch and NMI transfers remain outside this review.
