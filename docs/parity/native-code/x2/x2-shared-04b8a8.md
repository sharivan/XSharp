# X2 — Roaming Agile arrival, the seen bit and the thirty-third HP check

Entry `$04:B8A8` at file offset `$0238A8` in the unheadered image. X2 USA, DBR=$06, binary arithmetic and M8/X8 at dispatch. D selects the type 3 ID $36 body or its indicated companion. The resource request and selector retry in x2-fortress-boss lead here when the first assignment byte wins. The body moves before its first twenty skipped terrain checks, plants a history sentinel on landing and spends 32 visits waiting. The seen flag skips a dialogue. Two animation markers lead to 32 two-visit HP additions and another two visits to observe full HP. The body then requests player release and enters combat.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 ID $36 role 0 | +$01 | 1 | Phase two selects combat after observing masked HP 32. | `04:BE5B` |
| Type 3 ID $36 role 0 | +$02 | 1 | Arrival step. Reset to zero on combat admission. | `04:B7A9`, `04:B8AA`, `04:B8E2`, `04:B8F6`, `04:BE5D` |
| Type 3 ID $36 role 0 | +$03 | 1 | Action substep cleared along with the initial action. | `04:BE5F` |
| Type 3 ID $36 role 0 | +$0F | 1 | Animation marker sampled before advancement on both waits. | `04:B8DC`, `04:B8F0` |
| Type 3 ID $36 role 0 | +$27 | 1 | Seven-bit HP plus high display bit, zero initially, then $81 through $A0. | `04:BE44`, `04:BE4F` |
| Type 3 ID $36 role 0 | +$2B | 1 | Ground support on bit two. | `04:B881` |
| Type 3 ID $36 role 0 | +$33 | 1 | Twenty checks suppressed after initialization. Later reloaded with two at each health test. | `04:B875`, `04:B879`, `04:B8FA`, `04:BE3C`, `04:BE42` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:B7B4` | `71 B8` | `04` | `04:B871` | `04:B7AB` | Agile arrival step 6. |
| `04:B7B6` | `A4 B8` | `04` | `04:B8A4` | `04:B7AB` | Agile arrival step 8. |
| `04:B7B8` | `CF B8` | `04` | `04:B8CF` | `04:B7AB` | Agile arrival step 10. |
| `04:B7BA` | `DC B8` | `04` | `04:B8DC` | `04:B7AB` | Agile arrival step 12. |
| `04:B7BC` | `F0 B8` | `04` | `04:B8F0` | `04:B7AB` | Agile arrival step 14. |
| `04:B7BE` | `03 B9` | `04` | `04:B903` | `04:B7AB` | Agile arrival step 16. |
| `04:B872` | `19 D9 00` | encoded | `00:D919` | `04:B871` | Subtract acceleration from velocity and apply both axes. |
| `04:B87E` | `5E CD 08` | encoded | `08:CD5E` | `04:B87D` | Run terrain contact only with an already zero count. |
| `04:B89E` | `81 BC` | `04` | `04:BC81` | `04:B89D` | Append integer Y and advance the byte cursor twice. |
| `04:B8A1` | `59 D8 00` | encoded | `00:D859` | `04:B8A0` | Submit the body. The supported path bypasses the writer after storing $FFFF. |
| `04:B8E7` | `2D BC` | `04` | `04:BC2D` | `04:B8E6` | Select animation one. |
| `04:B8EA` | `32 BC` | `04` | `04:BC32` | `04:B8E9` | Tick even on the visit that selects animation one. |
| `04:B8ED` | `59 D8 00` | encoded | `00:D859` | `04:B8EC` | Submit and return long. |
| `04:B8FD` | `32 BC` | `04` | `04:BC32` | `04:B8FC` | Tick the animation. |
| `04:B900` | `59 D8 00` | encoded | `00:D859` | `04:B8FF` | Submit the body. |
| `04:B904` | `3C BE` | `04` | `04:BE3C` | `04:B903` | Enter the common two-visit HP step. |
| `04:BE54` | `1E 85 00` | encoded | `00:851E` | `04:BE53` | Queue the per-addition command. |
| `04:BE62` | `02 DD 08` | encoded | `08:DD02` | `04:BE61` | Request player release through $0A7B. |
| `04:BE66` | `59 D8 00` | encoded | `00:D859` | `04:BE65` | Submit on the final fill visit too. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:B7A9

Existing phase-zero entry, now following offsets six to sixteen.

```asm
; Source    M   X   Instruction       Interpretation
04:B7A9   8   8   LDX $02           ; The even step is already a byte offset.
04:B7AB   8   8   JMP ($B7AE,X)     ; Jump through the bank-local introduction directory.
```

### 04:B871

Motion precedes the countdown.

```asm
; Source    M   X   Instruction       Interpretation
04:B871   8   8   JSL $00D919       ; Subtract acceleration from velocity and apply both axes.
04:B875   8   8   LDA $33           ; Test the old countdown, so one still suppresses the floor test.
04:B877   8   8   BEQ $04:B87D
04:B879   8   8   DEC $33           ; Decrement once per motion visit.
04:B87B   8   8   BRA $04:B89D      ; Continue to the Y history writer.
```

### 04:B87D

Grounded condition.

```asm
; Source    M   X   Instruction       Interpretation
04:B87D   8   8   JSL $08CD5E       ; Run terrain contact only with an already zero count.
04:B881   8   8   LDA $2B
04:B883   8   8   BIT #$04          ; Z clear denotes support on bit two.
04:B885   8   8   BEQ $04:B89D      ; Keep recording Y while airborne.
```

### 04:B89D

Moving and supported tails.

```asm
; Source    M   X   Instruction       Interpretation
04:B89D   8   8   JSR $BC81         ; Append integer Y and advance the byte cursor twice.
04:B8A0   8   8   JML $00D859       ; Submit the body. The supported path bypasses the writer after storing $FFFF.
```

### 04:B8A8

Expiry default before the already reviewed dialogue request.

```asm
; Source    M   X   Instruction       Interpretation
04:B8A8   8   8   LDA #$0C          ; Preselect step 12 before the $1FD6 bit-five check.
04:B8AA   8   8   STA $02           ; The first visit overrides this to ten and sets the seen bit before allocation.
```

### 04:B8DC

Wait for the initial animation marker.

```asm
; Source    M   X   Instruction       Interpretation
04:B8DC   8   8   LDA $0F           ; Bit seven from the preceding pose update is sampled before ticking.
04:B8DE   8   8   BPL $04:B8E9
04:B8E0   8   8   LDA #$0E
04:B8E2   8   8   STA $02           ; Arm the second animation wait.
04:B8E4   8   8   LDA #$01
04:B8E6   8   8   JSR $BC2D         ; Select animation one.
04:B8E9   8   8   JSR $BC32         ; Tick even on the visit that selects animation one.
04:B8EC   8   8   JML $00D859       ; Submit and return long.
```

### 04:B8F0

Wait for the second marker.

```asm
; Source    M   X   Instruction       Interpretation
04:B8F0   8   8   LDA $0F           ; Sample the same sign again.
04:B8F2   8   8   BPL $04:B8FC
04:B8F4   8   8   LDA #$10
04:B8F6   8   8   STA $02           ; Switch to step sixteen.
04:B8F8   8   8   LDA #$02
04:B8FA   8   8   STA $33           ; Start a two-visit HP cadence.
04:B8FC   8   8   JSR $BC32         ; Tick the animation.
04:B8FF   8   8   JML $00D859       ; Submit the body.
```

### 04:B903

Fill trampoline.

```asm
; Source    M   X   Instruction       Interpretation
04:B903   8   8   JMP $BE3C         ; Enter the common two-visit HP step.
```

### 04:BE3C

Add one HP on expiry.

```asm
; Source    M   X   Instruction       Interpretation
04:BE3C   8   8   DEC $33           ; Nonzero after decrement bypasses all HP work.
04:BE3E   8   8   BNE $04:BE65
04:BE40   8   8   LDA #$02
04:BE42   8   8   STA $33           ; Reload the timer before testing HP.
04:BE44   8   8   LDA $27
04:BE46   8   8   AND #$7F          ; Ignore the display bit for the equality check.
04:BE48   8   8   CMP #$20
04:BE4A   8   8   BEQ $04:BE59      ; Only equality with 32 changes phase.
04:BE4C   8   8   INC A
04:BE4D   8   8   ORA #$80          ; Set the high bit for each newly written value.
04:BE4F   8   8   STA $27
04:BE51   8   8   LDA #$15
04:BE53   8   8   JSL $00851E       ; Queue the per-addition command.
04:BE57   8   8   BRA $04:BE65      ; Return through the same submit tail.
```

### 04:BE59

Enter combat only after a full-value check.

```asm
; Source    M   X   Instruction       Interpretation
04:BE59   8   8   LDA #$02          ; Set phase two.
04:BE5B   8   8   STA $01
04:BE5D   8   8   STZ $02           ; Clear both action bytes.
04:BE5F   8   8   STZ $03
04:BE61   8   8   JSL $08DD02       ; Request player release through $0A7B.
04:BE65   8   8   JML $00D859       ; Submit on the final fill visit too.
```

## Sources

- `docs/parity/native-code/x2/x2-fortress-boss.md`
- `docs/parity/native-code/x2/x2-hunter-rotation.md`
- `docs/parity/native-code/x2/x2-shared-04bc6b.md`
- `docs/parity/native-code/x2/x2-shared-04bbe8.md`
- `docs/parity/native-code/x2/x2-shared-04bc3c.md`
- `docs/parity/native-code/x2/x2-shared-02e7b4.md`
- `docs/parity/native-code/x2/x2-service-08dc3c.md`
- `docs/bosses/X2.md`
- `XSharp.Bosses.X2/Module.cs`
- `docs/parity/native-code/x2/x2-event-15.md`
- `docs/parity/native-code/x2/x2-shared-00c46e.md`
- `tools/parity/test_x2_bank04_hunters.py`

## Open questions

- The original stage and event pairs are 01#116, 02#69, 04#54, 05#96, 06#44, 07#28 and 08#95. Each placement is admitted separately with its own foreground. The test supplies the assignment, camera at the arena origin, player at local (48,176), HP 16, previous resource three and no free movement. In that order Agile requests selector 16,9,6,9,9,5,3. Stage 01 independently executes the loader under immediate decode and queue drain per poll. Eleven polls reach $00:ADC6, with two visits each to $00:B25E and $00:AE17. The poll count describes this scheduler fixture.
- Count the first $00:D1C1 scan as t0. Supply a clear $0040 for t1. At t2 the body moves to local (208,0), acquires two history readers and fills 128 words. Motion starts t3. Terrain starts t23. In stages 05 and 07 landing is t39 at local Y=177+192/256. Else it is t38 at Y=161+128/256. At landing plus 32 the first dialogue receives $1A and $1F3F becomes $81. The fixture runs the final close and retirement immediately. Stage 01 selects steps 12,14,16 on t71,117,145, reaches $A0 HP on t209 and starts combat on t211. Add one for stages 05 and 07.
- The seen path goes to step 12 immediately. A full dialogue pool with a clear sign still sets the seen bit and writes bit zero of $1F3F, so the next poll succeeds. Keeping the sign set delays the poll. Controls include no matching assignment, duplicates with high bits, loss of all matches between reads stopped at X=$FE before dispatch, and a new match after a full actor pool frees its last slot. Assignment mutation is a synthetic boundary. The seven tests of each child selector follow allocation through the byte-only parent poll with supplied child retirement.
- The X2 boss module has no roaming $36 encounter. Keep these stage-specific controls separate from the fortress $59 Agile Flyer. The trigger that admitted the placement, persistence across stage changes and actual dialogue duration are outside this test.
