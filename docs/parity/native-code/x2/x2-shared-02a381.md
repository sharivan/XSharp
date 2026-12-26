# X2 — Road Rider and vehicle crest launch before ground integration

Entry `$02:A381` at file offset `$012381` in the unheadered image. Two byte-width callers in bank $02 share the same crest test. D is the Road Rider type 3 slot ($47) or the vehicle singleton ($0CC8). The sampled class must change to four and the previous drive must have set bit 2 of +$10. The helper supplies the absolute horizontal speed and a divisor selected by the previous class to Cx4 program 2, command 5. It copies the result word into the upward velocity and selects substate six. The current dispatch still runs the ground integrator. A vehicle jump edge can replace that result before integration.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Vehicle or Road Rider D | +$02 | 2 | Movement offset followed by the entry latch. A launch writes 06,00, without changing +$01. | `02:A42C`, `02:A42E`, `02:A0AC`, `02:A927` |
| Vehicle or Road Rider D | +$10 | 1 | Incoming bit 2 remembers the previous uphill branch. On the vehicle, bit 1 marks the jump override and bit 6 permits player writes. | `02:A38B`, `02:A38D`, `02:A68B`, `02:A431` |
| Vehicle or Road Rider D | +$1A | 2 | Signed 8.8 horizontal velocity, possibly modified by the caller before this read. | `02:A3A0` |
| Vehicle or Road Rider D | +$1C | 2 | Upward velocity. The later vehicle input path has priority. | `02:A3C0`, `02:A685` |
| Vehicle or Road Rider D | +$35 | 2 | Current and previous grade classes in byte order. Class four includes a zero terrain code. | `02:A381`, `02:A383`, `02:A393` |
| Vehicle D=$0CC8 | +$34 | 1 | Base selector used by the weapon pose service immediately after this call. | `02:A695`, `02:A188` |
| Vehicle D=$0CC8 | +$3A | 1 | Bit 7 of the high byte of fresh input. The vehicle input copier clears both words when unoccupied. | `02:A67A`, `02:A67C` |
| Vehicle D=$0CC8 | +$3C | 1 | Remaining weapon pose ticks. Nonzero adds three to the selected base. | `02:A68F`, `02:A691` |
| DBR $06 | $B324 | 8 | Divisors for prior classes 0 through 3 are 236, 236, 251, 251. The code has no independent table-length check. | `02:A398`, `02:A39A` |
| Cx4 window | $7F80 | 3 | Magnitude shifted left by eight before submission. The low two bytes become the returned upward speed. | `02:A3A8`, `02:A3AD`, `02:A3BD` |
| Cx4 window | $7F83 | 3 | Previous-class divisor, zero-extended. | `02:A39D`, `02:A3B0` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `02:A39B` | `24 B3` | `06` | `06:B324` | `02:A39A` | Two-byte table base in DBR $06, byte indexed by twice the prior grade. |
| `02:A0F2` | `8E A1` | `02` | `02:A18E` | `02:A0AE` | Vehicle ascent at offset six. |
| `02:A972` | `A1 A9` | `02` | `02:A9A1` | `02:A929` | Rider ascent at offset two. |
| `02:A976` | `A1 A9` | `02` | `02:A9A1` | `02:A929` | Alias at offset six selected by a crest. |
| `02:A98D` | `81 A3` | `02` | `02:A381` | `02:A98C` | Check the crest without exiting the ground dispatch on a state change. |
| `02:A180` | `39 A3` | `02` | `02:A339` | `02:A17F` | Read boost input and possibly change horizontal speed before sampling it. |
| `02:A183` | `81 A3` | `02` | `02:A381` | `02:A182` | Run the same crest test on the singleton record. |
| `02:A186` | `7A A6` | `02` | `02:A67A` | `02:A185` | A fresh jump can replace the crest result. |
| `02:A189` | `E4 A2` | `02` | `02:A2E4` | `02:A188` | Service the weapon pose timer before moving. |
| `02:A18C` | `CA A4` | `02` | `02:A4CA` | `02:A18B` | Ground integration still runs in this dispatch. |
| `02:A3B8` | `83 26 7E` | encoded | `7E:2683` | `02:A3B7` | Run the copied Cx4 command entry at $7E:2683 with byte A and Y. |
| `02:A3C7` | `2C A4` | `02` | `02:A42C` | `02:A3C6` | Write substate six and clear +$03. The ordinary setter preserves flags. |
| `02:A698` | `19 A6` | `02` | `02:A619` | `02:A697` | Select the vehicle animation through $08:C690. |
| `02:A69D` | `31 A4` | `02` | `02:A431` | `02:A69C` | Publish $7F to the player only for the occupied vehicle. |
| `02:A6A2` | `2C A4` | `02` | `02:A42C` | `02:A6A1` | Select the vehicle ascent state, rearming entry even if already set by the crest. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 02:A98C

Grounded Road Rider after facing correction and pose selection.

```asm
; Source    M   X   Instruction       Interpretation
02:A98C   8   8   JSR $A381         ; Check the crest without exiting the ground dispatch on a state change.
02:A98F   8   8   STZ $3D           ; Reset the ground speed column even on a successful launch.
```

### 02:A17F

Grounded vehicle after the weapon and reversal checks.

```asm
; Source    M   X   Instruction       Interpretation
02:A17F   8   8   JSR $A339         ; Read boost input and possibly change horizontal speed before sampling it.
02:A182   8   8   JSR $A381         ; Run the same crest test on the singleton record.
02:A185   8   8   JSR $A67A         ; A fresh jump can replace the crest result.
02:A188   8   8   JSR $A2E4         ; Service the weapon pose timer before moving.
02:A18B   8   8   JMP $A4CA         ; Ground integration still runs in this dispatch.
```

### 02:A381

Three early exits keep both registers at byte width. No incoming flag is required.

```asm
; Source    M   X   Instruction       Interpretation
02:A381   8   8   LDA $35           ; Current class from the preceding terrain sample.
02:A383   8   8   CMP $36           ; Compare against the earlier sample.
02:A385   8   8   BEQ $02:A3C9      ; An unchanged class returns with Z and C set.
02:A387   8   8   CMP #$04          ; Only a transition to class four qualifies.
02:A389   8   8   BNE $02:A3C9      ; Other destinations return with Z clear and C from this comparison.
02:A38B   8   8   LDA $10
02:A38D   8   8   BIT #$04          ; Immediate BIT affects Z only. The previous uphill flag is required.
02:A38F   8   8   BEQ $02:A3C9      ; A clear latch returns with Z and C set, A holding +$10.
```

### 02:A391

DBR $06 supplies the divisor table and the cartridge registers. Only A widens.

```asm
; Source    M   X   Instruction       Interpretation
02:A391   8   8   REP #$20
02:A393  16   8   LDA $36           ; The high byte belongs to +$37. Remove it before indexing.
02:A395  16   8   AND #$00FF
02:A398  16   8   ASL A             ; The masked word cannot set carry when doubled.
02:A399  16   8   TAX               ; X stays eight bits. For the four expected previous classes X is 0, 2, 4 or 6.
02:A39A  16   8   LDA $B324,X       ; Read a little-endian divisor at $06:B324+X.
02:A39D  16   8   STA $7F83         ; Write the low two bytes of the second operand.
02:A3A0  16   8   LDA $1A           ; Read signed vx in subpixels.
02:A3A2  16   8   BPL $02:A3A8      ; Zero and positive use the original word.
02:A3A4  16   8   EOR #$FFFF
02:A3A7  16   8   INC A             ; Two’s complement modulo 65536 leaves $8000 unchanged.
02:A3A8  16   8   STA $7F81         ; Store magnitude at offsets 1 and 2 of the first operand.
02:A3AB  16   8   SEP #$20
02:A3AD   8   8   STZ $7F80         ; Clear its low byte to form magnitude << 8.
02:A3B0   8   8   STZ $7F85         ; Zero-extend the divisor.
02:A3B3   8   8   LDA #$02          ; Program 2 leaves the X setup path unused.
02:A3B5   8   8   LDY #$05          ; Command 5.
```

### 02:A3B7

The RAM bridge waits for completion. The ordinary success path returns A=$06, X=twice the prior class, Y=$05 and N=Z=C=0.

```asm
; Source    M   X   Instruction       Interpretation
02:A3B7   8   8   JSL $7E2683       ; Run the copied Cx4 command entry at $7E:2683 with byte A and Y.
02:A3BB   8   8   REP #$20
02:A3BD  16   8   LDA $7F80         ; Sample just the returned low word.
02:A3C0  16   8   STA $1C           ; Replace upward speed. No position is changed here.
02:A3C2  16   8   SEP #$20
02:A3C4   8   8   LDA #$06          ; Six selects ascent at $02:A9A1 for the rider or $02:A18E for the vehicle.
02:A3C6   8   8   JSR $A42C         ; Write substate six and clear +$03. The ordinary setter preserves flags.
02:A3C9   8   8   RTS               ; All gates return through this RTS with byte A and indices. D, DBR and V survive.
```

### 02:A42C

Shared substate setter, also used by the rider and vehicle air paths.

```asm
; Source    M   X   Instruction       Interpretation
02:A42C   8   8   STA $02           ; Store the even table offset exactly.
02:A42E   8   8   STZ $03           ; Ensure the next state performs its entry work.
02:A430   8   8   RTS
```

### 02:A67A

Vehicle override in the same dispatch as the crest. A missing edge leaves the tested speed intact.

```asm
; Source    M   X   Instruction       Interpretation
02:A67A   8   8   LDA $3A           ; High byte of the copied fresh input word.
02:A67C   8   8   BIT #$80
02:A67E   8   8   BEQ $02:A6A4      ; Return if bit 7 is clear.
02:A680   8   8   REP #$20
02:A682  16   8   LDA #$056A        ; Fixed upward speed of 1386 subpixels.
02:A685  16   8   STA $1C           ; This store follows any Cx4 result installed by the crest.
02:A687  16   8   SEP #$20
02:A689   8   8   LDA #$02
02:A68B   8   8   TSB $10           ; Set bit 1 without changing the control or prior uphill bits.
02:A68D   8   8   LDA #$10
02:A68F   8   8   LDX $3C           ; Keep the shot variant if its countdown is still live.
02:A691   8   8   BEQ $02:A695
02:A693   8   8   LDA #$13
02:A695   8   8   STA $34           ; Store $10 for zero timer or $13 otherwise.
02:A697   8   8   JSR $A619         ; Select the vehicle animation through $08:C690.
02:A69A   8   8   LDA #$7F
02:A69C   8   8   JSR $A431         ; Publish $7F to the player only for the occupied vehicle.
02:A69F   8   8   LDA #$06
02:A6A1   8   8   JSR $A42C         ; Select the vehicle ascent state, rearming entry even if already set by the crest.
02:A6A4   8   8   RTS               ; Return to weapon pose processing.
```

### 02:A431

Only a controlled vehicle can publish the jump marker.

```asm
; Source    M   X   Instruction       Interpretation
02:A431   8   8   BIT $10           ; BIT exposes bit 6 in V.
02:A433   8   8   BVC $02:A43B      ; Skip both player writes when clear.
02:A435   8   8   STA $0A53         ; Write the requested player marker.
02:A438   8   8   STZ $09DB         ; Clear the player’s entry latch.
02:A43B   8   8   RTS
```

### 02:A0AC

Vehicle dispatch words are byte-indexed in PBR $02.

```asm
; Source    M   X   Instruction       Interpretation
02:A0AC   8   8   LDX $02
02:A0AE   8   8   JSR ($A0EC,X)     ; The next vehicle dispatch sees +$02=$06 after a launch.
```

### 02:A927

Rider dispatch words are independent of the vehicle table.

```asm
; Source    M   X   Instruction       Interpretation
02:A927   8   8   LDX $02
02:A929   8   8   JSR ($A970,X)     ; Offsets 2 and 6 both enter the rider ascent.
```

## Sources

- `docs/parity/native-code/x2/x2-actor-road-rider.md`
- `docs/parity/native-code/x2/x2-pool-f90d-24.md`
- `docs/parity/native-code/x2/x2-player-states.md`
- `docs/enemies/native/review/X2-RoadRider.md`
- `XSharp.Enemies.X2/Enemies/Functional/RoadRiderMotion.cs`
- `XSharp.Tests/X2RoadRiderReviewTests.cs`
- `docs/parity/native-code/x2/x2-boot-scheduler.md`
- `docs/parity/native-code/x2/x2-shared-2ada71.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `tools/parity/test_x2_shared_queue.py`

## Open questions

- With +$35=4, +$36=2, +$10=$04 and vx=$FC80, the test expects magnitude $0380 and divisor $00FB. A controlled $7F80 result reaches +$1C and clears the entry latch. Repeat with equal grades, a non-flat destination or bit 2 clear. All three suppress the command and state writes. A simultaneous vehicle +$3A=$80 replaces even a successful crest result with $056A.
- RoadRiderMotion.Drive models the normal uphill transition, computes (65536 / divisor * abs(horizontal)) >> 8 and selects Rising. The tested ROM contract concerns the CPU inputs and the result copy. Hardware rounding, signed extremes, interrupt timing and active vehicle input need separate measurement. The byte at +$3A is a vehicle input here, with no analogous input test in the $47 path.
- The caller uses the gameplay DBR $06 installed at $00:803B. The copy at $00:CE41 maps $00:CCF5 to $7E:2683 and the branch reaches $7E:26D5. See x2-shared-2ada71 for the polling loop. Arithmetic assumes binary mode. No dynamic reachability or whole-scene comparison follows from the register setup.
