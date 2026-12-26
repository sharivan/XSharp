# X2 — Crystal Snail jumping pursuit from ground selection to the landing marker

Entry `$07:BCBF` at file offset `$03BCBF` in the unheadered image. X2 USA. D selects type 3 ID $1D and DBR=$06. The actor wrapper at $00:D211 copies integer X and Y to +$22 and +$24 and clears the display sign before each byte-width dispatch. Separation gives priority to $07:BEAA. Only a shell with the floor bit on an even clock selects the run. The jump uses the low byte of the signed displacement and its original sign to set a horizontal velocity. Facing compares the full unsigned X words independently. $07:BCBF is the nonterminal arm of the existing landing test in x2-crystal-snail. The test follows the shell projectile before the boss on every turn.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 ID $1D at D | +$02 | 1 | Even action $14 or $16, selected in the previous action. | `07:BEC2` |
| Type 3 ID $1D at D | +$03 | 1 | Even local phase. | `07:BEC4`, `07:BC08`, `07:BC15`, `07:BC61`, `07:BC76` |
| Type 3 ID $1D at D | +$05 | 2 | Body integer X. | `07:BC29`, `07:BFD8` |
| Type 3 ID $1D at D | +$0F | 1 | Negative marker permits launch. | `07:BC5B` |
| Type 3 ID $1D at D | +$1A | 2 | Signed 8.8 horizontal velocity. | `07:BC4F` |
| Type 3 ID $1D at D | +$1C | 2 | Signed upward velocity before movement. | `07:BC54` |
| Type 3 ID $1D at D | +$1D | 1 | High byte of vertical velocity after movement. | `07:BD90`, `07:BD94` |
| Type 3 ID $1D at D | +$2B | 1 | Body terrain bit two is floor. | `07:BC6E` |
| Type 3 ID $1D at D | +$39 | 1 | Pending orientation. Bit six faces right. | `07:BFE1` |
| Low WRAM | $0000 | 2 | Sign-fill mask, zero or $8000. | `07:BC22`, `07:BC30`, `07:BC38`, `07:BC4C` |
| Low WRAM | $09CC | 1 | Clock low bit breaks a grounded tie. | `07:BEBA` |
| Low WRAM | $1F56 | 2 | Projectile slot base. No occupancy test. | `07:BEAC`, `07:BC1F`, `07:BFCF` |
| Linked shell at X | +$05 | 2 | Integer X sampled at pursuit setup. | `07:BC25`, `07:BFD5` |
| Linked shell at X | +$2B | 1 | Floor flag sampled before choosing the action. | `07:BEAF` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:BC0B` | `13 BC` | `07` | `07:BC13` | `07:BC08` | Jumping pursuit offset $00. |
| `07:BC0D` | `5B BC` | `07` | `07:BC5B` | `07:BC08` | Jumping pursuit offset $02. |
| `07:BC0F` | `6E BC` | `07` | `07:BC6E` | `07:BC08` | Jumping pursuit offset $04. |
| `07:BC1A` | `90 C6 08` | encoded | `08:C690` | `07:BC19` | Initialize animation fourteen. |
| `07:BC59` | `CD BF` | `07` | `07:BFCD` | `07:BC58` | Tail call the common facing comparison. |
| `07:BC66` | `90 C6 08` | encoded | `08:C690` | `07:BC65` | Start animation fifteen. |
| `07:BC6A` | `73 C6 08` | encoded | `08:C673` | `07:BC69` | Advance even when the program just changed. |
| `07:BC7B` | `1E 85 00` | encoded | `00:851E` | `07:BC7A` | Queue command nine. |
| `07:BC81` | `90 C6 08` | encoded | `08:C690` | `07:BC80` | Initialize animation thirteen. |
| `07:BC85` | `19 D9 00` | encoded | `00:D919` | `07:BC84` | Subtract acceleration and integrate both components before limiting. |
| `07:BC89` | `8E BD` | `07` | `07:BD8E` | `07:BC88` | Limit the high byte of the vertical speed. |
| `07:BCC0` | `73 C6 08` | encoded | `08:C673` | `07:BCBF` | Advance animation thirteen. The shell is tested on a later visit when +$0F becomes negative. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:BEAA

Choose pursuit and reset its phase.

```asm
; Source    M   X   Instruction       Interpretation
07:BEAA   8   8   REP #$10          ; Widen only indexes.
07:BEAC   8  16   LDX $1F56         ; Load the stored projectile base without checking its ID.
07:BEAF   8  16   LDA $002B,X       ; Read the linked shell terrain byte.
07:BEB2   8  16   BIT #$04          ; Isolate bit two in Z.
07:BEB4   8  16   SEP #$10          ; Restore byte indexes without changing Z.
07:BEB6   8   8   BEQ $07:BEC0      ; An airborne shell forces jump.
07:BEB8   8   8   LDX #$16          ; Assume run.
07:BEBA   8   8   LDA $09CC         ; Read the clock low byte.
07:BEBD   8   8   LSR A             ; Move parity into carry.
07:BEBE   8   8   BCC $07:BEC2      ; Even clock keeps run.
07:BEC0   8   8   LDX #$14          ; Jump offset $14.
07:BEC2   8   8   STX $02           ; Store the even combat offset.
07:BEC4   8   8   STZ $03           ; Begin setup on the next body call.
07:BEC6   8   8   RTS
```

### 07:BC08

Link the three setup words to the established jumping dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
07:BC08   8   8   JMP ($BC0B,X)     ; X is the current phase. The offset-six word and its decision are in x2-crystal-snail.
```

### 07:BC13

Project a jump from the current integer shell position.

```asm
; Source    M   X   Instruction       Interpretation
07:BC13   8   8   LDA #$02
07:BC15   8   8   STA $03           ; Select offset two before touching the linked projectile.
07:BC17   8   8   LDA #$0E
07:BC19   8   8   JSL $08C690       ; Initialize animation fourteen.
07:BC1D   8   8   REP #$30          ; Work in word widths.
07:BC1F  16  16   LDX $1F56         ; Index the detached shell.
07:BC22  16  16   STZ $0000         ; Clear the sign-fill mask in low WRAM.
07:BC25  16  16   LDA $0005,X       ; Load its integer X.
07:BC28  16  16   SEC
07:BC29  16  16   SBC $05           ; Subtract the body integer X with carry set.
07:BC2B  16  16   BPL $07:BC33      ; Keep a zero mask for nonnegative word differences.
07:BC2D  16  16   LDY #$8000        ; Use bit fifteen on each right shift of a negative difference.
07:BC30  16  16   STY $0000         ; Publish the mask.
07:BC33  16  16   AND #$00FF        ; Discard the high byte after sampling the sign.
07:BC36  16  16   XBA               ; Shift the retained byte into the high half.
07:BC37  16  16   LSR A             ; First logical shift.
07:BC38  16  16   ORA $0000         ; Restore the sign on every one of six shifts.
07:BC3B  16  16   LSR A
07:BC3C  16  16   ORA $0000
07:BC3F  16  16   LSR A
07:BC40  16  16   ORA $0000
07:BC43  16  16   LSR A
07:BC44  16  16   ORA $0000
07:BC47  16  16   LSR A
07:BC48  16  16   ORA $0000
07:BC4B  16  16   LSR A
07:BC4C  16  16   ORA $0000         ; Complete the sixth sign fill.
07:BC4F  16  16   STA $1A           ; Store the resulting horizontal velocity.
07:BC51  16  16   LDA #$0800
07:BC54  16  16   STA $1C           ; Begin with upward speed eight pixels per turn.
07:BC56  16  16   SEP #$30          ; Restore both byte widths.
07:BC58   8   8   JMP $BFCD         ; Tail call the common facing comparison.
```

### 07:BC5B

Wait for the launch program and advance the selected script immediately.

```asm
; Source    M   X   Instruction       Interpretation
07:BC5B   8   8   LDA $0F           ; Read marker sign.
07:BC5D   8   8   BPL $07:BC69      ; While clear, advance the current program.
07:BC5F   8   8   LDA #$04
07:BC61   8   8   STA $03           ; Select phase four.
07:BC63   8   8   LDA #$0F
07:BC65   8   8   JSL $08C690       ; Start animation fifteen.
07:BC69   8   8   JSL $08C673       ; Advance even when the program just changed.
07:BC6D   8   8   RTS
```

### 07:BC6E

Move through the first grounded visit.

```asm
; Source    M   X   Instruction       Interpretation
07:BC6E   8   8   LDA $2B           ; Read the prior body collision byte.
07:BC70   8   8   BIT #$04          ; Isolate floor.
07:BC72   8   8   BEQ $07:BC84      ; Without it, only integrate and limit.
07:BC74   8   8   LDA #$06
07:BC76   8   8   STA $03           ; Select landing offset six.
07:BC78   8   8   LDA #$09
07:BC7A   8   8   JSL $00851E       ; Queue command nine.
07:BC7E   8   8   LDA #$0D
07:BC80   8   8   JSL $08C690       ; Initialize animation thirteen.
07:BC84   8   8   JSL $00D919       ; Subtract acceleration and integrate both components before limiting.
07:BC88   8   8   JMP $BD8E         ; Limit the high byte of the vertical speed.
```

### 07:BCBF

Wait for the landing marker.

```asm
; Source    M   X   Instruction       Interpretation
07:BCBF   8   8   JSL $08C673       ; Advance animation thirteen. The shell is tested on a later visit when +$0F becomes negative.
07:BCC3   8   8   RTS
```

### 07:BD8E

Limit only the vertical high byte after movement.

```asm
; Source    M   X   Instruction       Interpretation
07:BD8E   8   8   LDA #$FB          ; Use −5 as the high-byte limit.
07:BD90   8   8   CMP $1D           ; Compare $FB with the current high byte.
07:BD92   8   8   BMI $07:BD96      ; N set skips the write. This is the sign of the wrapped difference.
07:BD94   8   8   STA $1D           ; Keep the low fraction untouched.
07:BD96   8   8   RTS
```

### 07:BFCD

Face the shell on the setup visit of either pursuit.

```asm
; Source    M   X   Instruction       Interpretation
07:BFCD   8   8   REP #$30          ; Widen A and indexes.
07:BFCF  16  16   LDX $1F56         ; Reload the pointer independently of the projection.
07:BFD2  16  16   LDY #$0040        ; Default to right.
07:BFD5  16  16   LDA $0005,X       ; Read the integer shell coordinate.
07:BFD8  16  16   CMP $05           ; Compare absolute unsigned X values.
07:BFDA  16  16   BCS $07:BFDF      ; Equality keeps right facing.
07:BFDC  16  16   LDY #$0000        ; Choose left for a smaller shell X.
07:BFDF  16  16   SEP #$30          ; Restore byte widths.
07:BFE1   8   8   STY $39           ; Update pending facing without changing the displayed orientation here.
07:BFE3   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-boss-damage.md`
- `docs/parity/native-code/x2/x2-shared-07bd72.md`
- `docs/parity/native-code/x2/x2-shared-07bd97.md`
- `docs/parity/native-code/x2/x2-shared-07bdb4.md`
- `docs/parity/native-code/x2/x2-crystal-snail.md`
- `docs/parity/native-code/x2/x2-service-07bdc6.md`
- `docs/parity/native-code/x2/x2-service-00da22.md`
- `docs/parity/native-code/x2/x2-shared-07be83.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-12.md`
- `docs/parity/native-code/x2/x2-terrain-slopes.md`
- `MegaEDXCore/Research/mmx2-crystal-snail.json`
- `docs/bosses/encounters/X2-CrystalSnail.md`
- `docs/bosses/review/X2-CrystalSnail.md`
- `docs/bosses/review/crystal-snail/README.md`
- `docs/bosses/review/crystal-snail/Contact.md`
- `docs/bosses/review/crystal-snail/Timing.md`
- `docs/bosses/review/crystal-snail/Shell.md`
- `XSharp.Bosses.X2/Controllers/CrystalSnailContact.cs`
- `XSharp.Tests/X2CrystalSnailContactTests.cs`
- `XSharp.Bosses.X2/Controllers/CrystalSnailControl.cs`
- `XSharp.Bosses.X2/Controllers/CrystalSnailTerrain.cs`
- `XSharp.Bosses.X2/CrystalSnail.cs`
- `XSharp.Tests/X2CrystalSnailTerrainTests.cs`
- `XSharp.Tests/X2CrystalSnailControlTests.cs`
- `docs/parity/native-code/x2/x2-pool-f90d-0d.md`
- `XSharp.Bosses.X2/CrystalSnailShell.cs`
- `XSharp.Bosses.X2/Controllers/CrystalSnailShellControl.cs`
- `XSharp.Tests/X2CrystalSnailShellTests.cs`
- `tools/parity/test_x2_bank07_snail_recovery.py`

## Open questions

- Stage six actor fixture, camera (5376,512), first exposed body (5584,681+76/256), HP 32. An admitted pose-two mine from (5547,687) dislodges it at t0. Clock zero here counts actor passes from the mine hit. $00:CEAB through the stop at $00:CF10 executes the weapon and enemy projectile passes, the boss, contacts and terrain. Player motion and pad history are outside this probe. The foreground, shell script and animation markers come from the unmodified image.
- At t173 the shell at X=5541 is on the floor. Clock 173 selects jump. The same bit test with clock 174 instead selects run. At t174 the body at X=5410 starts with velocity (524,2048) in 8.8 units, positive vertical upward. The script changes phase again at t183. At t251 the prior floor flag starts landing with command nine and animation thirteen. The same visit still moves to X=5549 and limits the vertical velocity to −1280. At t264 distance −8 qualifies and the body clears separation, selects animation eleven and clears the shell header. The first rejoin visit repeats that animation setup at t265. Ascent follows at t308.
- The projection for word delta d is 4 × (d & 255) minus 1024 when its sign is set. Directed controls at −257 and −1 both give −4. At −256 it gives −1024 and at +256 it gives zero. Equal positions face right. CrystalSnailControl.Retrieve and SeekShell use the same projection and floor/parity rules. Its Gravity method matches the high-byte limit in the measured speed domain. A directed input high byte $7C sets $FB on CPU because the CMP result wraps to $7F. Such a speed has no demonstrated producer here.
