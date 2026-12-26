# X2 — Zero dash, temporary grab profile and attachment before wall correction

Entry `$29:BEF6` at file offset `$14BEF6` in the unheadered image. The action-six and action-eight tables at $29:BEE0 and $29:BFAD share $29:BEE6 and $29:BF1C. After pose four, D is still on the $68 actor with DBR=$06 and byte A/X/Y. Facing determines signed velocity ±$0380. The dash clears vertical velocity and the carry latch. The negative animation marker installs $DC89, step four and pose five. Action six then dispatches to $29:BF3E. Only while $0A62 is clear does it try the $06:DC93 grab descriptor against player $09D8. It restores $06:DC89 before movement. Carry placement runs after horizontal motion but before terrain correction. Floor contact alone cannot end the dash.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor at D | +$05 | 2 | Post-motion, pre-correction body X. | `29:C58E` |
| Actor at D | +$08 | 2 | Body Y used before correction. | `29:C597` |
| Actor at D | +$11 | 1 | Facing, also read by word BIT at +$10. | `29:BEFC`, `29:BF00`, `29:BF07`, `29:BF66`, `29:C57A`, `29:C586` |
| Actor at D | +$1A | 2 | Initial horizontal velocity in 1/256 pixels. | `29:BF0E` |
| Actor at D | +$1C | 2 | Initial vertical velocity cleared. | `29:BF10` |
| Actor at D | +$1E | 2 | Motion parameter initialized to $3800. | `29:BF16`, `29:BF18` |
| Actor at D | +$20 | 2 | Temporary $DC93 then ordinary $DC89. | `29:BF48`, `29:BF62` |
| Actor at D | +$2B | 1 | Wall or ceiling bits end the dash. | `29:BF7B` |
| Actor at D | +$3B | 1 | Carry survives a skipped contact test and clears on wall release. | `29:BF1A`, `29:BF5B`, `29:BF87`, `29:BF8B`, `29:C571` |
| Low WRAM | $0A62 | 1 | Nonzero suppresses new acquisition. | `29:BF3E` |
| Low WRAM | $09DD | 2 | Player X before wall correction. | `29:C590` |
| Low WRAM | $09E0 | 2 | Player Y before wall correction. | `29:C599` |
| Low WRAM | $0A41 | 1 | Opposite facing while carried. | `29:C577`, `29:C57E` |
| Low WRAM | $09FE | 1 | Raw five points before reduction. | `29:BF93` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `29:BEF7` | `25 F6 08` | encoded | `08:F625` | `29:BEF6` | Check target side. |
| `29:BF4E` | `65 D8 08` | encoded | `08:D865` | `29:BF4D` | Test the actual overlap. |
| `29:BF56` | `AC DB 08` | encoded | `08:DBAC` | `29:BF55` | Enter player command $96. |
| `29:BF6B` | `3A D9 00` | encoded | `00:D93A` | `29:BF6A` | Apply rightward motion. |
| `29:BF71` | `19 D9 00` | encoded | `00:D919` | `29:BF70` | Apply leftward motion. |
| `29:BF75` | `71 C5` | `29` | `29:C571` | `29:BF74` | Position any carried player before resolving terrain. |
| `29:BF78` | `5E CD 08` | encoded | `08:CD5E` | `29:BF77` | Correct the actor against the stage. |
| `29:BF8E` | `3C DC 08` | encoded | `08:DC3C` | `29:BF8D` | Release player control first. |
| `29:BF97` | `E4 DB 08` | encoded | `08:DBE4` | `29:BF96` | Apply player damage with armor handling. |
| `29:BF9D` | `1E 85 00` | encoded | `00:851E` | `29:BF9C` | Queue it before resetting both action bytes. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 29:BEF6

Select signed dash velocity from facing after the shared pose setup

```asm
; Source    M   X   Instruction       Interpretation
29:BEF6   8   8   JSL $08F625       ; Check target side.
29:BEFA   8   8   BCS $29:BF02      ; Carry keeps the current facing.
29:BEFC   8   8   LDA $11           ; Load attributes.
29:BEFE   8   8   EOR #$40          ; Reverse bit six.
29:BF00   8   8   STA $11           ; Save the corrected direction.
29:BF02   8   8   REP #$20          ; Widen A for velocity.
29:BF04  16   8   LDA #$FC80        ; Start with -896.
29:BF07  16   8   BIT $10           ; Read facing bit six through the high byte in V.
29:BF09  16   8   BVC $29:BF0E      ; Clear V keeps leftward motion.
29:BF0B  16   8   LDA #$0380        ; Otherwise select +896.
29:BF0E  16   8   STA $1A           ; Set horizontal velocity.
29:BF10  16   8   STZ $1C           ; Clear vertical velocity.
29:BF12  16   8   SEP #$20          ; Restore byte A.
29:BF14   8   8   LDA #$38          ; Set the high motion parameter to 56.
29:BF16   8   8   STA $1F           ; Publish it.
29:BF18   8   8   STZ $1E           ; Clear the low parameter.
29:BF1A   8   8   STZ $3B           ; Clear any prior carry before the shared pose-marker wait.
```

### 29:BF3E

Action six step four, optional capture and right-facing movement

```asm
; Source    M   X   Instruction       Interpretation
29:BF3E   8   8   LDA $0A62         ; Read the player-side exclusion byte.
29:BF41   8   8   BNE $29:BF5D      ; Any nonzero value skips the overlap test.
29:BF43   8   8   REP #$10          ; Widen X and Y.
29:BF45   8  16   LDX #$DC93        ; Select the temporary grab descriptor.
29:BF48   8  16   STX $20           ; Replace the ordinary descriptor.
29:BF4A   8  16   LDX #$09D8        ; Target the player record.
29:BF4D   8  16   JSL $08D865       ; Test the actual overlap.
29:BF51   8  16   SEP #$10          ; Restore byte indices and preserve carry.
29:BF53   8   8   BCC $29:BF5D      ; A miss skips acquisition.
29:BF55   8   8   JSL $08DBAC       ; Enter player command $96.
29:BF59   8   8   LDA #$01          ; Set the carry latch.
29:BF5B   8   8   STA $3B           ; Save it.
29:BF5D   8   8   REP #$10          ; Widen indices on every route.
29:BF5F   8  16   LDX #$DC89        ; Select the dash descriptor.
29:BF62   8  16   STX $20           ; Restore it before moving.
29:BF64   8  16   SEP #$10          ; Return to byte indices.
29:BF66   8   8   BIT $11           ; Use bit six as V.
29:BF68   8   8   BVC $29:BF70      ; Clear V takes the left service.
29:BF6A   8   8   JSL $00D93A       ; Apply rightward motion.
29:BF6E   8   8   BRA $29:BF74      ; Join the attachment step.
```

### 29:BF70

Attach before collision correction, release before damage

```asm
; Source    M   X   Instruction       Interpretation
29:BF70   8   8   JSL $00D919       ; Apply leftward motion.
29:BF74   8   8   JSR $C571         ; Position any carried player before resolving terrain.
29:BF77   8   8   JSL $08CD5E       ; Correct the actor against the stage.
29:BF7B   8   8   LDA $2B           ; Read the resulting contact mask.
29:BF7D   8   8   AND #$0B          ; Check both sides and ceiling while excluding floor.
29:BF7F   8   8   BEQ $29:BFA4      ; With no such contact continue the dash animation.
29:BF81   8   8   LDA #$00          ; Prepare zero.
29:BF83   8   8   STA $7FCD90       ; Clear the effect flag.
29:BF87   8   8   LDA $3B           ; Check the carry byte.
29:BF89   8   8   BEQ $29:BFA0      ; With no passenger only reset the action.
29:BF8B   8   8   STZ $3B           ; Drop the local latch.
29:BF8D   8   8   JSL $08DC3C       ; Release player control first.
29:BF91   8   8   LDA #$05          ; Request five points.
29:BF93   8   8   STA $09FE         ; Publish the raw damage.
29:BF96   8   8   JSL $08DBE4       ; Apply player damage with armor handling.
29:BF9A   8   8   LDA #$0D          ; Load the command ID.
29:BF9C   8   8   JSL $00851E       ; Queue it before resetting both action bytes.
```

### 29:C571

Attach the player 32 pixels ahead and ten down

```asm
; Source    M   X   Instruction       Interpretation
29:C571   8   8   LDA $3B           ; Read the local carry flag.
29:C573   8   8   BEQ $29:C59E      ; Skip all writes when unoccupied.
29:C575   8   8   LDA #$40          ; Load the facing mask.
29:C577   8   8   TSB $0A41         ; Set player orientation bit six.
29:C57A   8   8   LDA $11           ; Read body attributes.
29:C57C   8   8   AND #$40          ; Isolate the same bit.
29:C57E   8   8   TRB $0A41         ; Clear it on the player only for a right-facing body.
29:C581   8   8   REP #$20          ; Widen A for coordinates.
29:C583  16   8   LDA #$FFE0        ; Default to -32.
29:C586  16   8   BIT $10           ; Load the facing bit into V.
29:C588  16   8   BVC $29:C58D      ; Clear V retains the negative displacement.
29:C58A  16   8   LDA #$0020        ; Right-facing uses +32.
29:C58D  16   8   CLC               ; Clear carry.
29:C58E  16   8   ADC $05           ; Add the moved actor X.
29:C590  16   8   STA $09DD         ; Publish player X.
29:C593  16   8   LDA #$000A        ; Load ten.
29:C596  16   8   CLC               ; Clear carry again.
29:C597  16   8   ADC $08           ; Add actor Y.
29:C599  16   8   STA $09E0         ; Publish player Y.
29:C59C  16   8   SEP #$20          ; Restore byte A.
29:C59E   8   8   RTS               ; Return before collision correction.
```

## Sources

- `docs/bosses/X2.md`
- `XSharp.Bosses.X2/Module.cs`
- `docs/parity/native-code/x2/x2-shared-298083.md`
- `docs/parity/native-code/x2/x2-shared-29c7a7.md`
- `docs/parity/native-code/x2/x2-pool-f653-3f.md`
- `docs/parity/native-code/x2/x2-pool-fa37-2e.md`
- `docs/parity/native-code/x2/x2-service-08d865.md`
- `docs/parity/native-code/x2/x2-service-08dc3c.md`
- `docs/parity/native-code/x2/x2-shared-08dbdf.md`
- `tools/parity/test_x2_bank01_pickups.py`
- `tools/parity/test_x2_bank29_fortress.py`

## Open questions

- Against the standing $06:A153 descriptor the inclusive capture range is 13..47 pixels in front and player Y minus body Y from -10 through +40. The regression checks the adjacent misses on both facings. After admission, forcing $0A62=1 suppresses another overlap test without dropping +$3B. Player control command $96 starts the attachment. The orientation bit at $0A41 is opposite to the actor's facing.
- The motion trial runs the stage 05 opening through visit 18 so that the wall cells have changed. It places the body at (3704,441), the player 30 pixels ahead at Y=440, and supplies the negative marker. Counting step-four moves from one, the left branch contacts the wall on 13 with final body X=3642, player X=3606 and contact $06. The right branch ends on 15 at X=3781, player X=3814 and contact $05. Both leave player Y=451. The offsets differ from 32 because only the actor receives the later correction.
- With a passenger the wall releases control before requesting five damage. From 16 HP this leaves $8B without armor or $8C with $1FD0 bit two. Suppression from the first visit leaves 16 and no damage request. The engine's missing $68 controller would need both a top-level carry flag and this precise ordering. The player physics loop, full acquisition timing and real ceiling contacts are still untested.
