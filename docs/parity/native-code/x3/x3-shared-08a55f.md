# X3 — Blast Hornet bee orbit, marker-gated release and missing tracker handoff

$08:A55F (headerless file offset $04255F). Projectile $21 role two samples two signed byte offsets from $06:EE9D before incrementing the independent indexes. A retained fractional pair survives every integer update. After the emergence marker the next orbit visit tests owner status. A second regression runs the previously identified capacity branch through both real dispatchers. With one failed tracker and four later successes, $39:A09F keeps substate eight until notification. D=$1318+$40*n for the projectile and $0D18+$40*n for its owner, DBR=$06, M8/X8 and binary arithmetic.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Projectile D | +$38 | 2 | Raw owner pointer used for the sample and later notification check. | `08:A586`, `08:A3EF`, `08:A436` |
| Projectile D | +$3A | 2 | X and Y phases. Normally Y=(X+32) modulo 128. | `08:A18B`, `08:A18F`, `08:A195`, `08:A199`, `08:A561`, `08:A574`, `08:A59D`, `08:A5A4` |
| Projectile D | +$11 | 1 | Bit six initially selects a seed pair and is later recomputed from the next X phase. | `08:A183`, `08:A185`, `08:A5AD`, `08:A5BB` |
| Projectile D | +$05 | 2 | Wrapped X integer without the old fractional byte. | `08:A58D`, `08:A591`, `08:A594` |
| Projectile D | +$08 | 2 | Wrapped Y integer without the old fractional byte. | `08:A588`, `08:A58B` |
| Projectile D | +$34 | 2 | Launch delay and heading, subsequently separate bytes. | `08:A403`, `08:A423`, `08:A43F`, `08:A445` |
| Projectile D | +$3C | 2 | Remaining flight lifetime. These initial 20 movement calls do not decrement it. | `08:A416`, `08:A419` |
| Owner D | +$3B | 1 | Remaining bee capacity, reset independently of tracker success. | `39:A05B`, `39:A097`, `39:A09D`, `39:A09F` |
| Owner D | +$3F | 1 | Tracker status. Both high bits release. Only bit seven controls the delay. | `39:A05D`, `39:A091`, `08:A3F1`, `08:A438` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:A0DC` | `12 A1` | `08` | `08:A112` | `08:A0D9` | Initialize by role. |
| `08:A0DE` | `DA A1` | `08` | `08:A1DA` | `08:A0D9` | Active dispatch. |
| `08:A121` | `5C A1` | `08` | `08:A15C` | `08:A11C` | Bee setup. |
| `08:A1F1` | `AB A3` | `08` | `08:A3AB` | `08:A1EC` | Bee action dispatch. |
| `08:A3CB` | `D7 A3` | `08` | `08:A3D7` | `08:A3AD` | Emergence. |
| `08:A3CD` | `EA A3` | `08` | `08:A3EA` | `08:A3AD` | Orbit and release. |
| `08:A3CF` | `26 A4` | `08` | `08:A426` | `08:A3AD` | Travel and optional lock countdown. |
| `08:A19C` | `5F A5` | `08` | `08:A55F` | `08:A19B` | First sample. |
| `08:A1A1` | `67 B9 04` | encoded | `04:B967` | `08:A1A0` | Start emergence animation. |
| `08:A3C7` | `4A B9 04` | encoded | `04:B94A` | `08:A3C6` | Advance animation. |
| `08:A3DE` | `67 B9 04` | encoded | `04:B967` | `08:A3DD` | Select orbit animation. |
| `08:A3E8` | `5F A5` | `08` | `08:A55F` | `08:A3E7` | Emergence sample. |
| `08:A3EB` | `5F A5` | `08` | `08:A55F` | `08:A3EA` | Orbit sample. |
| `08:A431` | `8E D7 02` | encoded | `02:D78E` | `08:A430` | Advance flight. |
| `39:A057` | `11 A2` | `39` | `39:A211` | `39:A056` | Attempt tracker. |
| `39:A214` | `DE D8 02` | encoded | `02:D8DE` | `39:A213` | Find a free $40-byte projectile. |
| `39:A0A2` | `A1 A1` | `39` | `39:A1A1` | `39:A0A1` | Attempt bee. |
| `39:A0AC` | `67 B9 04` | encoded | `04:B967` | `39:A0AB` | Select sequence eleven. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:EE9D` | `036E9D` | `08:A563` | 128 | 1 | 2 | 129 | Normal X phases. The final overlapping word includes the discarded byte after the 128 signed samples. |
| `06:EE9D` | `036E9D` | `08:A576` | 128 | 1 | 2 | 129 | Independent Y phase over the same samples and overread. |
| `06:E18E` | `03618E` | `08:A40A`, `08:A410` | 32 | 4 | 2 + 2 | 128 | Every 8.8 velocity pair is reachable from one of the 128 Y phases. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:A0D7

Projectile $21 dispatch.

```asm
; Source    M   X   Instruction       Interpretation
08:A0D7   8   8   LDX $01
08:A0D9   8   8   JMP ($A0DC,X)     ; Primary offsets zero and two route to setup and active dispatch.
```

### 08:A112

Initialize by role.

```asm
; Source    M   X   Instruction       Interpretation
08:A112   8   8   LDA #$02
08:A114   8   8   STA $12
08:A116   8   8   STA $01
08:A118   8   8   STZ $02           ; Start the local phase at zero. The bee role is two.
08:A11A   8   8   LDX $37
08:A11C   8   8   JMP ($A11F,X)
```

### 08:A15C

Bee configuration and bit-six clear.

```asm
; Source    M   X   Instruction       Interpretation
08:A15C   8   8   REP #$20
08:A15E  16   8   LDA #$EE89
08:A161  16   8   STA $20           ; Descriptor $06:EE89.
08:A163  16   8   SEP #$20
08:A165   8   8   LDA #$03
08:A167   8   8   STA $28
08:A169   8   8   STZ $30
08:A16B   8   8   LDA $11
08:A16D   8   8   STA $10           ; Keep the incoming attributes in +$10 before any facing change.
08:A16F   8   8   LDA #$02
08:A171   8   8   STA $26
08:A173   8   8   LDA #$06
08:A175   8   8   STA $27
08:A177   8   8   LDA #$01
08:A179   8   8   STA $2F           ; Seed +$2F. The two timer bytes at +$34 and +$35 are reused when released.
08:A17B   8   8   LDA #$0A
08:A17D   8   8   STA $34
08:A17F   8   8   LDA #$18
08:A181   8   8   STA $35
08:A183   8   8   LDA $11
08:A185   8   8   BIT #$40
08:A187   8   8   BNE $08:A193
08:A189   8   8   LDA #$30
08:A18B   8   8   STA $3A           ; First X phase $30, first Y phase $50.
08:A18D   8   8   LDA #$50
08:A18F   8   8   STA $3B
08:A191   8   8   BRA $08:A19B
```

### 08:A193

Bit-six set and first sample.

```asm
; Source    M   X   Instruction       Interpretation
08:A193   8   8   LDA #$50
08:A195   8   8   STA $3A           ; Alternative phases $50 and $70.
08:A197   8   8   LDA #$70
08:A199   8   8   STA $3B
08:A19B   8   8   JSR $A55F         ; Overwrite both integer spawn coordinates before selecting the script.
08:A19E   8   8   LDA #$03
08:A1A0   8   8   JML $04B967       ; Initialize assembly $53 sequence three.
```

### 08:A1EA

Active roles.

```asm
; Source    M   X   Instruction       Interpretation
08:A1EA   8   8   LDX $37
08:A1EC   8   8   JMP ($A1EF,X)     ; The earlier owner defeat check can force cleanup. A normal role two dispatch reaches $A3AB.
```

### 08:A3AB

Active update and marker timing.

```asm
; Source    M   X   Instruction       Interpretation
08:A3AB   8   8   LDX $02
08:A3AD   8   8   JSR ($A3CB,X)     ; Offset zero is emerging, two orbiting and four launched.
08:A3B0   8   8   JSL $04CB74       ; Contact is tested after the phase routine.
08:A3B4   8   8   BEQ $08:A3BE
08:A3B6   8   8   JSL $04D6E0
08:A3BA   8   8   LDA #$04
08:A3BC   8   8   STA $01
08:A3BE   8   8   JSL $04CB31
08:A3C2   8   8   JSL $02D636
08:A3C6   8   8   JSL $04B94A       ; The next visit sees markers produced here.
08:A3CA   8   8   RTL
```

### 08:A3D7

Emergence.

```asm
; Source    M   X   Instruction       Interpretation
08:A3D7   8   8   LDA $0F
08:A3D9   8   8   BPL $08:A3E7      ; Skip the script change while the previous marker is nonnegative.
08:A3DB   8   8   LDA #$04
08:A3DD   8   8   JSL $04B967
08:A3E1   8   8   STZ $3F
08:A3E3   8   8   LDA #$02
08:A3E5   8   8   STA $02           ; A negative marker switches to offset two. This visit still samples without testing tracker status.
08:A3E7   8   8   JMP $A55F         ; Tail-call the same sampling worker as initialization.
```

### 08:A55F

Wrapped samples then next-phase facing.

```asm
; Source    M   X   Instruction       Interpretation
08:A55F   8   8   REP #$20
08:A561  16   8   LDX $3A           ; X and Y are still byte indexes. The first word load uses the raw phase.
08:A563  16   8   LDA $EE9D,X
08:A566  16   8   AND #$00FF        ; Discard the following byte. The word read at index 127 reaches $06:EF1D.
08:A569  16   8   BIT #$0080
08:A56C  16   8   BEQ $08:A571
08:A56E  16   8   ORA #$FF00        ; Extend the signed X byte to a word.
08:A571  16   8   STA $0000
08:A574  16   8   LDX $3B
08:A576  16   8   LDA $EE9D,X       ; Use an independent index for Y. Its usual +32 phase difference is set by initialization.
08:A579  16   8   AND #$00FF
08:A57C  16   8   BIT #$0080
08:A57F  16   8   BEQ $08:A584
08:A581  16   8   ORA #$FF00
08:A584  16   8   REP #$11          ; Clear carry and widen indexes. Keep word A.
08:A586  16  16   LDX $38           ; No occupancy or ID validation on the retained owner address.
08:A588  16  16   ADC $0008,X
08:A58B  16  16   STA $08           ; Write owner integer Y plus the signed displacement. The child fraction remains as found.
08:A58D  16  16   LDA $0005,X
08:A590  16  16   CLC
08:A591  16  16   ADC $0000
08:A594  16  16   STA $05           ; Likewise for integer X.
08:A596  16  16   SEP #$30
08:A598   8   8   LDA $3A
08:A59A   8   8   INC A
08:A59B   8   8   AND #$7F
08:A59D   8   8   STA $3A           ; Increment X phase modulo 128 after the sample.
08:A59F   8   8   LDA $3B
08:A5A1   8   8   INC A
08:A5A2   8   8   AND #$7F
08:A5A4   8   8   STA $3B           ; Advance the Y phase independently. An injected mismatch persists.
08:A5A6   8   8   LDA $3A
08:A5A8   8   8   SEC
08:A5A9   8   8   SBC #$20
08:A5AB   8   8   AND #$7F
08:A5AD   8   8   BIT #$40          ; Set facing for next X phase 32 through 95 inclusive. The subtraction supplies carry for phases at least 32 and clears overflow on this range.
08:A5AF   8   8   BNE $08:A5B7
08:A5B1   8   8   LDA $11
08:A5B3   8   8   ORA #$40
08:A5B5   8   8   BRA $08:A5BB      ; All other attribute bits are retained.
```

### 08:A5B7

Opposite facing and return.

```asm
; Source    M   X   Instruction       Interpretation
08:A5B7   8   8   LDA $11
08:A5B9   8   8   AND #$BF          ; Clear bit six outside the middle half of the cycle.
08:A5BB   8   8   STA $11
08:A5BD   8   8   RTS               ; A low equals the written byte, N/Z reflect it. X low is the owner address low. M8/X8, D, DBR and Y preserved.
```

### 08:A3EA

Launch decision after sampling.

```asm
; Source    M   X   Instruction       Interpretation
08:A3EA   8   8   JSR $A55F         ; The current position uses the pre-increment phases.
08:A3ED   8   8   REP #$10
08:A3EF   8  16   LDX $38
08:A3F1   8  16   LDA $003F,X
08:A3F4   8  16   SEP #$10
08:A3F6   8   8   BIT #$C0          ; Expiry $40 or lock $80 permits launch.
08:A3F8   8   8   BEQ $08:A425
08:A3FA   8   8   LDA $3B
08:A3FC   8   8   LSR A
08:A3FD   8   8   LSR A
08:A3FE   8   8   EOR #$FF
08:A400   8   8   INC A
08:A401   8   8   AND #$1F          ; Heading = negative floor(next Y phase / 4) modulo 32.
08:A403   8   8   STA $35
08:A405   8   8   ASL A
08:A406   8   8   ASL A
08:A407   8   8   TAX
08:A408   8   8   REP #$20
08:A40A  16   8   LDA $06E18E,X     ; Horizontal 8.8 velocity. Each table row is four bytes.
08:A40E  16   8   STA $1A
08:A410  16   8   LDA $06E190,X     ; Second word is upward speed. Negate it for downward-positive host coordinates.
08:A414  16   8   STA $1C
08:A416  16   8   LDA #$012C
08:A419  16   8   STA $3C           ; Initialize the 300-count lifetime independent of launch delay.
08:A41B  16   8   SEP #$20
08:A41D   8   8   LDA #$04
08:A41F   8   8   STA $02
08:A421   8   8   LDA #$14
08:A423   8   8   STA $34           ; Seed the 20-step delay.
08:A425   8   8   RTS
```

### 08:A426

Launch while unsubmitted.

```asm
; Source    M   X   Instruction       Interpretation
08:A426   8   8   LDA $0E
08:A428   8   8   BNE $08:A430      ; A missing prior submission queues retirement before movement.
08:A42A   8   8   LDA #$04
08:A42C   8   8   STA $01
08:A42E   8   8   BRA $08:A44B
```

### 08:A430

Launch while submitted.

```asm
; Source    M   X   Instruction       Interpretation
08:A430   8   8   JSL $02D78E       ; Move before checking owner status.
08:A434   8   8   REP #$10
08:A436   8  16   LDX $38
08:A438   8  16   LDA $003F,X
08:A43B   8  16   SEP #$10
08:A43D   8   8   BPL $08:A44B      ; Only lock decrements the delay. Expiry alone still allows movement.
08:A43F   8   8   DEC $34
08:A441   8   8   BNE $08:A44B
08:A443   8   8   LDA #$04
08:A445   8   8   STA $34
08:A447   8   8   LDA #$06          ; After 20 locked visits enter offset six with a four-count timer.
08:A449   8   8   STA $02
08:A44B   8   8   RTS
```

### 39:A052

Owner countdown expiry.

```asm
; Source    M   X   Instruction       Interpretation
39:A052   8   8   DEC $39
39:A054   8   8   BNE $39:A067
39:A056   8   8   JSR $A211         ; Attempt a tracker in the projectile pool.
39:A059   8   8   LDA #$04
39:A05B   8   8   STA $3B           ; Reset bee capacity to four even on allocation failure.
39:A05D   8   8   STZ $3F           ; Clear both tracker notifications unconditionally.
39:A05F   8   8   LDA #$28
39:A061   8   8   STA $39           ; Start 40 active visits of windup.
39:A063   8   8   LDA #$02
39:A065   8   8   STA $03
39:A067   8   8   RTS
```

### 39:A211

Owner allocation gate.

```asm
; Source    M   X   Instruction       Interpretation
39:A211   8   8   REP #$10
39:A213   8  16   JSL $02D8DE
39:A217   8  16   BNE $39:A242      ; Branch to $A242 on failure, without creating a tracker.
```

### 39:A242

Common short return.

```asm
; Source    M   X   Instruction       Interpretation
39:A242   8  16   SEP #$30          ; Narrow indexes. No synthetic notification.
39:A244   8   8   RTS
```

### 39:A091

Owner dispatch with empty or nonempty capacity.

```asm
; Source    M   X   Instruction       Interpretation
39:A091   8   8   LDA $3F
39:A093   8   8   BIT #$C0
39:A095   8   8   BEQ $39:A09D      ; No expiry or lock goes directly to the capacity test.
39:A097   8   8   LDA $3B
39:A099   8   8   CMP #$04          ; Even after notification raw byte four can still request a bee.
39:A09B   8   8   BNE $39:A0A9
39:A09D   8   8   LDA $3B
39:A09F   8   8   BEQ $39:A0A8      ; Capacity zero and no notification returns without writing +$03. Repeated visits stay at eight.
39:A0A1   8   8   JSR $A1A1         ; Otherwise attempt one bee, then select the delay phase.
39:A0A4   8   8   LDA #$0A
39:A0A6   8   8   STA $03
39:A0A8   8   8   RTS
```

### 39:A0A9

Notification with capacity different from four.

```asm
; Source    M   X   Instruction       Interpretation
39:A0A9   8   8   LDA #$0B
39:A0AB   8   8   JSL $04B967
39:A0AF   8   8   LDA #$0C
39:A0B1   8   8   STA $03           ; Select $0C with sequence eleven. A later expiry notification can release the stalled dispatch.
39:A0B3   8   8   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-blast-hornet.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-actor-hell-crusher.md`
- `XSharp.Bosses.X3/Controllers/BlastHornetControl.cs`
- `XSharp.Bosses.X3/Controllers/BlastHornetBeeControl.cs`
- `XSharp.Bosses.X3/BlastHornetProjectile.cs`
- `XSharp.Tests/X3BlastHornetBeeControlTests.cs`
- `XSharp.Tests/X3BlastHornetControlTests.cs`

## Open questions

- Regression. Exercise both initial orientations in $08:A0D7 with a moving owner and retained fractions. Compare all 128 offsets, all 32 launch headings and lock versus expiry. Assembly $53 sequence three permits offset two on the fourth active visit after initialization. Release first occurs on the fifth.
- BlastHornetBeeControl reconstructs the signed samples with a reflected 65-entry array. All 128 positions agree, as do the launch examples in X3BlastHornetBeeControlTests. Its constructor resets the fractional origin. Native writes preserve child fractions. Check whether reserved projectile records can retain nonzero fractions at this point in an actual stage.
- The failed-tracker test in test_x3_banks08_3f.py starts with eight occupied headers at tick zero and frees them before tick one. The real projectile pass precedes the enemy pass. Spawns occur at ticks 66, 93, 120 and 147. Dispatch resumes at 173 and waits through 199. Injecting $40 then selects $0C. BlastHornetControl.AdvanceTracker has an independent BeesRemaining == 0 exit. The synthetic occupancy change does not establish stage frequency or a permanent stall.
