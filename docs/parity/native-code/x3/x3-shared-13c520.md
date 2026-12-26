# X3 — Capsule beam palette clock, stage classification and paired destinations

$13:C520 (headerless file offset $09C520). The capsule parent passes D on the actor, DBR=$06, M8 and X8. X zero selects charge and X one selects recession. This fills the gap between the overlay wait in the actor $4E review and the shared $01:805B transfer analysis. Reload precedes changing the period, so the first four palette calls are eight eligible updates apart. The stage table chooses one of two four-phase directories. Phases one and three share pointers within each directory. The final beam request on loss of the child is a separate, unclocked base selection.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Capsule at D | +$34 | 1 | Charge countdown distinct from the palette countdown. | `13:C315`, `13:C335`, `13:C33F` |
| Capsule at D | +$38 | 1 | Eligible visits to next pulse. Reloaded from the old period. | `13:C31B`, `13:C520`, `13:C526` |
| Capsule at D | +$39 | 1 | Period from one to eight for normal initialization. | `13:C319`, `13:C524`, `13:C57C`, `13:C585` |
| Capsule at D | +$3A | 1 | Phase modulo four. The pointer for phase three aliases phase one. | `13:C321`, `13:C53B`, `13:C540` |
| Capsule at D | +$3B | 1 | Pulses to the next period adjustment, reloaded to three. | `13:C31F`, `13:C528`, `13:C52E` |
| WRAM | $1FAE | 1 | Stage. Stages 2, 5, 7 and 8 choose the ordinary base. | `13:C376`, `13:C548` |
| ROM bank $06 | $CCFA | 15 | The capsule review identifies IDs 4, 3, 5, 7, 2, 6, 0, 1 at stages 1 through 8 and 8 at stage 10. Other entries through stage 14 are $FF. | `13:C37D`, `13:C54B` |
| WRAM | $0000 | 4 | Phase and base, overwritten by the loader’s count and zero displacement. | `13:C542`, `13:C560`, `01:8061`, `01:8064`, `01:80AB` |
| WRAM | $04E0 | 32 | First sixteen words, beam row at palette index $F0. | `01:80A4` |
| WRAM | $0420 | 32 | Next sixteen words, player row at palette index $90. | `01:80A4` |
| WRAM | $00A1 | 1 | Pending transfer set to one after both spans. | `01:80B3` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `13:C350` | `20 C5` | `13` | `13:C520` | `13:C34F` | Charge tail. |
| `13:C3A0` | `20 C5` | `13` | `13:C520` | `13:C39F` | Recession tail. |
| `13:C534` | `7F C5` | `13` | `13:C57F` | `13:C533` | Increase period. |
| `13:C539` | `76 C5` | `13` | `13:C576` | `13:C538` | Decrease period. |
| `13:C570` | `5B 80 01` | encoded | `01:805B` | `13:C56F` | Load selected phase. |
| `13:C391` | `5B 80 01` | encoded | `01:805B` | `13:C390` | Unclocked base request. |
| `13:C395` | `D0 B6 04` | encoded | `04:B6D0` | `13:C394` | Restore player row. |
| `06:8256` | `B3 86` | `06` | `06:86B3` | `01:806B` | Enhanced phase 0. |
| `06:8258` | `BC 86` | `06` | `06:86BC` | `01:806B` | Enhanced phase 1. |
| `06:825A` | `C5 86` | `06` | `06:86C5` | `01:806B` | Enhanced phase 2. |
| `06:825C` | `BC 86` | `06` | `06:86BC` | `01:806B` | Enhanced phase 3. Alias of phase one. |
| `06:82E2` | `93 86` | `06` | `06:8693` | `01:806B` | Ordinary phase 0. |
| `06:82E4` | `9C 86` | `06` | `06:869C` | `01:806B` | Ordinary phase 1. |
| `06:82E6` | `A5 86` | `06` | `06:86A5` | `01:806B` | Ordinary phase 2. |
| `06:82E8` | `9C 86` | `06` | `06:869C` | `01:806B` | Ordinary phase 3. Alias of phase one. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:CCFA` | `034CFA` | `13:C54B` | 15 | 1 | 1 | 15 | One reward ID for each reviewed stage. The helper does not check the stage bound. |
| `06:CCFA` | `034CFA` | `13:C37D` | 15 | 1 | 2 | 16 | The exit path fetches an extra byte with its final word load and masks that high byte away. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 13:C520

Test this visit and choose the direction of a period change.

```asm
; Source    M   X   Instruction       Interpretation
13:C520   8   8   DEC $38           ; Subtract with byte wrap. An initial zero becomes 255.
13:C522   8   8   BNE $13:C575      ; If still running, return with N/Z from DEC, C/V unchanged and all registers preserved.
13:C524   8   8   LDA $39
13:C526   8   8   STA $38           ; Latch the old period before updating the divider.
13:C528   8   8   DEC $3B
13:C52A   8   8   BNE $13:C53B      ; Only every third pulse can adjust the period.
13:C52C   8   8   LDA #$03
13:C52E   8   8   STA $3B           ; Reload the divider even at a period bound.
13:C530   8   8   TXA
13:C531   8   8   BEQ $13:C538      ; Zero chooses the charging path. Any nonzero X chooses recession.
13:C533   8   8   JSR $C57F         ; Lengthen the next interval.
13:C536   8   8   BRA $13:C53B
```

### 13:C538

Charge adjustment and common resource selection.

```asm
; Source    M   X   Instruction       Interpretation
13:C538   8   8   JSR $C576         ; Shorten the next interval.
13:C53B   8   8   LDA $3A
13:C53D   8   8   INC A             ; Advance before choosing. The first resource uses phase one.
13:C53E   8   8   AND #$03
13:C540   8   8   STA $3A           ; The stored frame is always zero through three.
13:C542   8   8   STA $0000         ; Form a zero-extended phase in shared scratch.
13:C545   8   8   STZ $0001
13:C548   8   8   LDX $1FAE         ; A byte stage index replaces direction in X. There is no range guard here.
13:C54B   8   8   LDA $CCFA,X       ; Read the reviewed reward row in data bank $06.
13:C54E   8   8   REP #$31
13:C550  16  16   AND #$00FF        ; Discard B. Even $FF becomes a positive word.
13:C553  16  16   CMP #$0004
13:C556  16  16   BMI $13:C55D      ; For zero-extended bytes the sign of value minus four separates ordinary IDs zero through three.
13:C558  16  16   LDA #$00D6        ; Select the enhanced directory for chips, Hyper Chip and any $FF entry reaching this service.
13:C55B  16  16   BRA $13:C560
```

### 13:C55D

Ordinary directory and common transfer.

```asm
; Source    M   X   Instruction       Interpretation
13:C55D  16  16   LDA #$0162        ; Ordinary part base.
13:C560  16  16   STA $0002         ; Store only the base in $0002. The loader will erase it.
13:C563  16  16   LDA $0000
13:C566  16  16   AND #$00FF
13:C569  16  16   ASL A             ; Double the phase for a word directory.
13:C56A  16  16   CLC
13:C56B  16  16   ADC $0002
13:C56E  16  16   TAY               ; Y contains the byte offset into $06:8180.
13:C56F  16  16   JSL $01805B       ; Each selected program has two records before its terminator. Here both widths are 16 on entry and on return.
13:C573  16  16   SEP #$30          ; Restore byte widths after loading.
13:C575   8   8   RTS               ; Pulse return has A low one, B from the last source word high, X=$40 and Y zero. PLP preserved N/Z clear from TAY and C/V clear from the sum. D and DBR survive.
```

### 13:C576

Shorten only if the byte differs from one.

```asm
; Source    M   X   Instruction       Interpretation
13:C576   8   8   LDA $39
13:C578   8   8   CMP #$01
13:C57A   8   8   BEQ $13:C57E      ; Equality guard only. Invalid zero would underflow.
13:C57C   8   8   DEC $39
13:C57E   8   8   RTS
```

### 13:C57F

Lengthen only if the byte differs from eight.

```asm
; Source    M   X   Instruction       Interpretation
13:C57F   8   8   LDA $39
13:C581   8   8   CMP #$08
13:C583   8   8   BEQ $13:C587      ; Values greater than eight would still advance.
13:C585   8   8   INC $39
13:C587   8   8   RTS
```

### 13:C313

Warmup exit.

```asm
; Source    M   X   Instruction       Interpretation
13:C313   8   8   LDA #$FF
13:C315   8   8   STA $34           ; 255 charge visits.
13:C317   8   8   LDA #$08
13:C319   8   8   STA $39
13:C31B   8   8   STA $38           ; Initial period and countdown are eight.
13:C31D   8   8   LDA #$03
13:C31F   8   8   STA $3B           ; Three transfers before the first adjustment.
13:C321   8   8   STZ $3A           ; Initial phase zero.
```

### 13:C335

Charge after the particle service.

```asm
; Source    M   X   Instruction       Interpretation
13:C335   8   8   DEC $34
13:C337   8   8   BNE $13:C342      ; 254 nonterminal visits can reach the clock.
13:C339   8   8   LDA #$06
13:C33B   8   8   STA $03           ; The transition to phase six skips the palette clock.
13:C33D   8   8   LDA #$80
13:C33F   8   8   STA $34
13:C341   8   8   RTS
```

### 13:C342

Still charging.

```asm
; Source    M   X   Instruction       Interpretation
13:C342   8   8   LDA $34
13:C344   8   8   CMP #$14
13:C346   8   8   BNE $13:C34D
13:C348   8   8   LDA #$00
13:C34A   8   8   JSR $C4F3         ; One incoming request at 20 remaining.
13:C34D   8   8   LDX #$00          ; The pulse follows the request regardless of allocation outcome.
13:C34F   8   8   JMP $C520
```

### 13:C357

Recession after the particle service.

```asm
; Source    M   X   Instruction       Interpretation
13:C357   8   8   REP #$30
13:C359  16  16   LDA $7FCFFC       ; The retained overlay slot address is a word.
13:C35D  16  16   TAX
13:C35E  16  16   SEP #$20
13:C360   8  16   LDA $0000,X
13:C363   8  16   BEQ $13:C36C      ; An empty status ends recession.
13:C365   8  16   LDA $0001,X
13:C368   8  16   CMP #$02
13:C36A   8  16   BEQ $13:C39B      ; Only a live slot in mode two reaches the clock.
13:C36C   8  16   LDA #$08
13:C36E   8  16   STA $03
13:C370   8  16   LDA #$1E
13:C372   8  16   STA $34           ; The other path begins a 30-visit wait.
13:C374   8  16   REP #$30
13:C376  16  16   LDA $1FAE
13:C379  16  16   AND #$00FF
13:C37C  16  16   TAX
13:C37D  16  16   LDA $CCFA,X
13:C380  16  16   AND #$00FF        ; Recompute the same classification with a masked word.
13:C383  16  16   CMP #$0004
13:C386  16  16   BMI $13:C38D
13:C388  16  16   LDY #$00D6        ; No phase offset on beam exit.
13:C38B  16  16   BRA $13:C390
```

### 13:C38D

Finish recession.

```asm
; Source    M   X   Instruction       Interpretation
13:C38D  16  16   LDY #$0162
13:C390  16  16   JSL $01805B       ; Apply the base immediately without touching the four timing bytes.
13:C394  16  16   JSL $04B6D0       ; Then restore the player palette.
13:C398  16  16   SEP #$30
13:C39A   8   8   RTS
```

### 13:C39B

Still receding.

```asm
; Source    M   X   Instruction       Interpretation
13:C39B   8  16   SEP #$30
13:C39D   8   8   LDX #$01          ; One selects the increasing period.
13:C39F   8   8   JMP $C520
```

### 01:805B

Unbiased loader entry from the existing transfer review.

```asm
; Source    M   X   Instruction       Interpretation
01:805B  16  16   PHP               ; Save status at the call site.
01:805C  16  16   PHD
01:805D  16  16   SEP #$20
01:805F   8  16   REP #$10
01:8061   8  16   STZ $0002         ; Clear the low byte of the caller’s base.
01:8064   8  16   STZ $0003         ; Clear its high byte as well.
01:8067   8  16   PEA $0000
01:806A   8  16   PLD               ; D becomes zero for the transfer.
01:806B   8  16   LDA $8180,Y       ; These eight offsets select six distinct two-record programs.
01:806E   8  16   STA $10
01:8070   8  16   LDA $8181,Y
01:8073   8  16   STA $11
01:8075   8  16   LDA #$0C
01:8077   8  16   STA $16           ; Long source bank $0C.
```

### 01:80A2

Relevant word stores.

```asm
; Source    M   X   Instruction       Interpretation
01:80A2  16  16   LDA [$14],Y
01:80A4  16  16   STA $0300,X       ; The first span starts at $04E0. The second starts at $0420.
01:80A7  16  16   INY
01:80A8  16  16   INY
01:80A9  16  16   INX
01:80AA  16  16   INX
01:80AB  16  16   DEC $00           ; Each count starts at sixteen.
01:80AD  16  16   BNE $01:80A2
01:80AF  16  16   BRA $01:807B      ; Read another header. The third header is zero.
```

### 01:80B1

End of both records.

```asm
; Source    M   X   Instruction       Interpretation
01:80B1   8   8   LDA #$01
01:80B3   8   8   STA $A1           ; Mark the palette buffer pending once per program.
01:80B5   8   8   PLD               ; Recover the actor direct page.
01:80B6   8   8   PLP               ; Recover word widths and status.
```

### 01:80B7

Return to the caller.

```asm
; Source    M   X   Instruction       Interpretation
01:80B7  16  16   RTL               ; The caller narrows both widths.
```

## Sources

- `docs/parity/native-code/x3/x3-actor-4e.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-capsule.md`
- `docs/parity/native-code/x3/x3-service-04b6d0.md`
- `docs/parity/native-code/x3/x3-shared-13e3bf.md`
- `docs/parity/armor-capsules.md`
- `docs/parity/x1-capsule-acquisition.md`
- `docs/parity/x2-capsule-world.md`
- `XSharp/Engine/Players/ArmorCapsulePulseClock.cs`
- `XSharp/Engine/Players/X3ArmorCapsulePulseControl.cs`
- `XSharp/Engine/Players/X3ArmorCapsuleAcquisitionControl.cs`
- `XSharp.Tests/X3ArmorCapsulePulseTests.cs`

## Open questions

- Regression. Compare the first seven transfer visits with X3ArmorCapsulePulseTests. Sweep all 15 stage entries, four phases, both normal direction values and the two period limits. Distinguish the terminal charge skip from the unclocked base request at beam exit.
- ArmorCapsulePulseClock.Palette preserves the native order for initialized states. X3ArmorCapsuleAcquisitionControl receives Enhanced separately from Stage. The host must supply a consistent pair. Restore rejects invalid counters that the CPU would wrap. X1 uses base $0160 and X2 uses $0162 with a different beam row.
- The stage sweep directly invokes the helper. It does not establish accessibility of capsules on $FF rows. Check ownership of the two rows at the actual display transfer if another effect updates the player palette later in the frame.
