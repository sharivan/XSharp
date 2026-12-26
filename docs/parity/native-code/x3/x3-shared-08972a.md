# X3 — Dr. Doppler defeat uses a retained two-bit trail phase before the completion test

$08:972A (headerless file offset $04172A). The short bridge shares $08:972E (file $04172E) with actor $5B. Every fourth visit spends two draws even with no vacant slot. Dr. Doppler uses +$39 as a general countdown elsewhere. The defeat entry writes +$3B=60 without restarting +$39. A visit beginning with +$3B=0 still runs the effect before examining the two completion bits. D is actor $48 at $0D18+$40*n, DBR=$06, native M8/X8 with binary arithmetic.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor D | +$39 | 1 | Previous countdown now read modulo four after increment. | `08:972E`, `08:9731`, `08:9733` |
| Actor D | +$3A | 2 | Defeat phase and separate byte timer. | `13:DA4E`, `13:DAAA`, `13:DAAE`, `13:DABD` |
| Actor D | +$11 | 1 | Mirror the signed X draw once on bit six. | `13:DA57`, `02:DFB9`, `02:DFBB` |
| Page zero | $0000 | 4 | Offset words. Y is independent of orientation. | `08:9740`, `08:974A`, `08:975C`, `08:976E`, `02:DFCA`, `02:DFD3` |
| Page zero | $0004 | 4 | Zero X and 192 upward, consumed by the shared allocator. | `08:9771`, `08:9777`, `02:DFDC`, `02:DFE2` |
| Low WRAM | $1F57 | 1 | Low two bits permit progress only on a visit beginning with zero delay. | `13:DAA1`, `13:DAB2`, `13:DAB5` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `13:DAA7` | `2A 97 08` | encoded | `08:972A` | `13:DAA6` | Defeat effect bridge. |
| `13:DAC5` | `DC B1 00` | encoded | `00:B1DC` | `13:DAC4` | Begin the resource step. |
| `13:DAC9` | `FD E1 02` | encoded | `02:E1FD` | `13:DAC8` | Continue palette progression. |
| `13:DACD` | `36 D6 02` | encoded | `02:D636` | `13:DACC` | Submit. |
| `13:DAD1` | `4A B9 04` | encoded | `04:B94A` | `13:DAD0` | Body script. |
| `13:DAD5` | `A2 BC 04` | encoded | `04:BCA2` | `13:DAD4` | Apply frame changes. |
| `08:972B` | `2E 97` | `08` | `08:972E` | `08:972A` | Near entry for both actors. |
| `08:973A` | `35 BE 04` | encoded | `04:BE35` | `08:9739` | First roll. |
| `08:9744` | `35 BE 04` | encoded | `04:BE35` | `08:9743` | Second roll. |
| `08:977D` | `8A DF 02` | encoded | `02:DF8A` | `08:977C` | Attempt the trail. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 13:DA4C

Separate countdown setup.

```asm
; Source    M   X   Instruction       Interpretation
13:DA4C   8   8   LDA #$3C
13:DA4E   8   8   STA $3B           ; Set the delay independently of the earlier patrol or recovery value at +$39.
13:DA50   8   8   LDA #$80
13:DA52   8   8   TSB $1F5F
13:DA55   8   8   LDA $38
13:DA57   8   8   TSB $11           ; Facing can affect horizontal displacement during later emissions.
```

### 13:DA9F

Before the first scheduled visit.

```asm
; Source    M   X   Instruction       Interpretation
13:DA9F  16  16   SEP #$30
13:DAA1   8   8   STZ $1F57         ; Clear the completion mask before the animation tail.
13:DAA4   8   8   BRA $13:DACC
```

### 13:DAA6

Mandatory call before countdown.

```asm
; Source    M   X   Instruction       Interpretation
13:DAA6   8   8   JSL $08972A       ; Even when the current delay is zero the helper runs first.
13:DAAA   8   8   LDA $3B
13:DAAC   8   8   BEQ $13:DAB2
13:DAAE   8   8   DEC $3B           ; A decrement reaching zero still defers completion to the next visit.
13:DAB0   8   8   BRA $13:DACC
```

### 13:DAB2

Completion gate.

```asm
; Source    M   X   Instruction       Interpretation
13:DAB2   8   8   LDA $1F57
13:DAB5   8   8   AND #$03          ; Only the low two bits matter. Either missing bit routes to the palette pass.
13:DAB7   8   8   CMP #$03
13:DAB9   8   8   BNE $13:DAC8
13:DABB   8   8   LDA #$04
13:DABD   8   8   STA $3A           ; On completion set phase four. Stop the probe at the tail destination.
13:DABF   8   8   LDA #$11
13:DAC1   8   8   STA $1F18
13:DAC4   8   8   JML $00B1DC       ; Resource ID $11. The resource loader does not form part of the effect itself.
```

### 13:DAC8

Continue waiting or simply update.

```asm
; Source    M   X   Instruction       Interpretation
13:DAC8   8   8   JSL $02E1FD       ; On incomplete palette work the wait can extend beyond the initial 60 visits.
13:DACC   8   8   JSL $02D636       ; Submission and body animation are separate from this emission test.
13:DAD0   8   8   JSL $04B94A
13:DAD4   8   8   JML $04BCA2
```

### 08:972A

Long entry to the shared short routine.

```asm
; Source    M   X   Instruction       Interpretation
08:972A   8   8   JSR $972E         ; JSR and RTL add no status changes. The two calls at $08:9675 and $08:96B8 in actor $5B bypass this bridge.
08:972D   8   8   RTL
```

### 08:972E

Reuse the signed-offset generation documented for $5B.

```asm
; Source    M   X   Instruction       Interpretation
08:972E   8   8   LDA $39
08:9730   8   8   INC A
08:9731   8   8   AND #$03          ; Increment then mask. If the starting residue is three, emit on the very first visit.
08:9733   8   8   STA $39
08:9735   8   8   BNE $08:9780      ; Skipped calls return low A=1..3, N/Z clear, C/V unchanged.
08:9737   8   8   REP #$20
08:9739  16   8   JSL $04BE35       ; First draw, X. The two state updates precede the first pool test.
08:973D  16   8   AND #$001F
08:9740  16   8   STA $0000
08:9743  16   8   JSL $04BE35       ; Second draw, Y.
08:9747  16   8   AND #$001F
08:974A  16   8   STA $0002
08:974D  16   8   LDA $0000
08:9750  16   8   AND #$0001
08:9753  16   8   BEQ $08:975F
08:9755  16   8   LDA $0000
08:9758  16   8   EOR #$FFFF        ; Negate only odd values of the first five-bit sample.
08:975B  16   8   INC A
08:975C  16   8   STA $0000
08:975F  16   8   LDA $0002
08:9762  16   8   AND #$0001
08:9765  16   8   BEQ $08:9771
08:9767  16   8   LDA $0002
08:976A  16   8   EOR #$FFFF        ; Apply the same parity operation independently to Y. The signed set is 0, +2..+30 even and -1..-31 odd.
08:976D  16   8   INC A
08:976E  16   8   STA $0002
08:9771  16   8   STZ $0004
08:9774  16   8   LDA #$00C0
08:9777  16   8   STA $0006         ; Horizontal velocity zero, upward velocity 192 subpixels.
08:977A  16   8   SEP #$20
08:977C   8   8   JSL $02DF8A       ; The allocator additionally reflects X about the source when +$11 bit six is set. Y has no such reflection.
08:9780   8   8   RTS               ; M8/X8 and D/DBR restored on all paths. The caller reloads A before branching.
```

### 02:DFB9

Shared allocator after the status and assembly fields.

```asm
; Source    M   X   Instruction       Interpretation
02:DFB9   8  16   LDA $11
02:DFBB   8  16   BIT #$40          ; BIT supplies Z for the branch immediately after widening.
02:DFBD   8  16   REP #$20
02:DFBF  16  16   BEQ $02:DFCA
02:DFC1  16  16   LDA $0000
02:DFC4  16  16   EOR #$FFFF
02:DFC7  16  16   INC A             ; Negate the entire scratch X word for the mirrored case.
02:DFC8  16  16   BRA $02:DFCD      ; Join the direct addition.
```

### 02:DFCA

Position and velocity for this caller.

```asm
; Source    M   X   Instruction       Interpretation
02:DFCA  16  16   LDA $0000
02:DFCD  16  16   CLC
02:DFCE  16  16   ADC $05
02:DFD0  16  16   STA $0005,X       ; Integer owner X plus the reflected or original delta. +$04 remains intact.
02:DFD3  16  16   LDA $0002
02:DFD6  16  16   CLC
02:DFD7  16  16   ADC $08
02:DFD9  16  16   STA $0008,X       ; Integer owner Y plus the signed draw. +$07 remains intact. This sum supplies C/V on the success path.
02:DFDC  16  16   LDA $0004
02:DFDF  16  16   STA $001A,X
02:DFE2  16  16   LDA $0006
02:DFE5  16  16   STA $001C,X       ; The active effect receives $00C0 upward. The previous factory review documents the remaining animation setup and full-pool exit.
```

## Sources

- `docs/parity/native-code/x3/x3-actor-48.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-actor-5b.md`
- `docs/parity/native-code/x3/x3-shared-05b02b.md`
- `XSharp.Enemies.X3/Enemies/Functional/X3MovementTrail.cs`
- `XSharp.Bosses.X3/Module.cs`

## Open questions

- Regression. Stop at submission or the resource jump. Hold both completion bits high and run 61 visits. With no other draws, seed $1273 becomes $186F after 15 attempts or $DD95 after 16 when the initial residue is three. Empty and exhausted pools produce the same final RNG state. Test all 32 low samples and both orientations.
- X3MovementTrail.Emit defaults to the matching rise speed and retains slot fractions with native slots enabled. The caller must supply the reflected offset and spend both draws before calling Emit. The reviewed X3BossesModule has no dedicated registration for $48.
- The actor $5B review already lists the short routine. This test isolates $48, gives no timing for the palette handoff and makes no claim that a natural defeat begins with any particular inherited residue.
