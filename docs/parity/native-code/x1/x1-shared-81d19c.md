# X1 — Axe Max readiness, linked release and the promoted second log

X1 USA v1.0, $81:D19C at headerless file offset $00D19C. The complete pile permits the first throw on all three Chameleon placements. The preparation dispatch consumes its first timer unit immediately. The lower log moves one visit after the release. The upper one reaches the lower rest point eleven movement visits after promotion.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$0B | 1 | Regeneration counter. | `81:D22A`, `81:D230`, `81:D248` |
| Actor direct page | +$3B | 1 | Wait and launch timer. | `81:D130`, `81:D18A`, `81:D190` |
| Actor direct page | +$37 | 2 | Current lower slot. | `81:D196`, `81:D234`, `81:D25B` |
| Actor direct page | +$39 | 2 | Upper slot. | `81:D136`, `81:D23D`, `81:D252` |
| Projectile indexed by X | +$01 | 1 | Readiness, release and promotion. | `81:D13A`, `81:D19C`, `81:D25F` |
| Projectile direct page | +$1A | 2 | Horizontal speed. | `81:B250`, `81:B290` |
| Projectile direct page | +$3A | 2 | Lower rest height. | `81:B2A1`, `81:B2A5` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `81:D107` | `2A D2` | `81` | `81:D22A` | `81:D106` | Maintain links. |
| `81:D185` | `07 8F 84` | encoded | `84:8F07` | `81:D184` | Prepare throw sequence. |
| `81:D18D` | `EA 8E 84` | encoded | `84:8EEA` | `81:D18C` | Advance it. |
| `81:B25B` | `3E 82 82` | encoded | `82:823E` | `81:B25A` | Horizontal integration. |
| `81:B299` | `E8 81 82` | encoded | `82:81E8` | `81:B298` | Gravity and movement. |
| `81:D170` | `7E D1` | `81` | `81:D17E` | `81:D16D` | Throw substep 0. |
| `81:D172` | `8C D1` | `81` | `81:D18C` | `81:D16D` | Throw substep 2. |
| `81:D174` | `B4 D1` | `81` | `81:D1B4` | `81:D16D` | Throw substep 4. |
| `81:D176` | `7E D1` | `81` | `81:D17E` | `81:D16D` | Throw substep 6. |
| `81:D178` | `8C D1` | `81` | `81:D18C` | `81:D16D` | Throw substep 8. |
| `81:D17A` | `B4 D1` | `81` | `81:D1B4` | `81:D16D` | Throw substep 10. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 81:D106

Waiting with two links.

```asm
; Source    M   X   Instruction       Interpretation
81:D106   8   8   JSR $D22A         ; Maintenance returns X sixteen when both links are occupied.
```

### 81:D109

Read the wait substate with X sixteen.

```asm
; Source    M   X   Instruction       Interpretation
81:D109   8  16   LDX $02           ; The high byte at +$03 is zero here.
81:D10B   8  16   JSR ($D111,X)     ; Substate zero advances the standing sequence.
81:D10E   8  16   JMP $D272         ; Continue into the regeneration check.
```

### 81:D117

Standing path.

```asm
; Source    M   X   Instruction       Interpretation
81:D117   8  16   JSL $848EEA
81:D11B   8  16   LDA $3D
81:D11D   8  16   BEQ $81:D130      ; There is no laughter request before the first launch.
```

### 81:D130

Age 31. The thirtieth decrement tests the upper link.

```asm
; Source    M   X   Instruction       Interpretation
81:D130   8  16   DEC $3B
81:D132   8  16   BNE $81:D150      ; Nonzero on ages two through thirty.
81:D134   8  16   REP #$10
81:D136   8  16   LDX $39           ; Read $14A8.
81:D138   8  16   BEQ $81:D14A
81:D13A   8  16   LDA $0001,X       ; Inspect that slot's phase byte.
81:D13D   8  16   CMP #$04
81:D13F   8  16   BNE $81:D14A      ; Phase four passes.
81:D141   8  16   SEP #$10
81:D143   8   8   LDA #$04
81:D145   8   8   STA $01           ; Enter the throw controller.
81:D147   8   8   STZ $02           ; Prepare substep zero.
81:D149   8   8   RTS
```

### 81:D168

Before each throwing substep.

```asm
; Source    M   X   Instruction       Interpretation
81:D168   8   8   JSR $D22A         ; Maintenance still runs while throwing.
```

### 81:D16B

Both links active on the first preparation.

```asm
; Source    M   X   Instruction       Interpretation
81:D16B   8  16   LDX $02           ; X is sixteen until one link empties. Then this dispatch reads only +$02.
81:D16D   8  16   JMP ($D170,X)     ; Substeps zero and six share the preparation path.
```

### 81:D17E

Ages 32–67. The preparation entry also runs at age 97 with byte indexes.

```asm
; Source    M   X   Instruction       Interpretation
81:D17E   8  16   INC $02
81:D180   8  16   INC $02
81:D182   8  16   LDA #$01
81:D184   8  16   JSL $848F07       ; Set the throw sequence.
81:D188   8  16   LDA #$24
81:D18A   8  16   STA $3B           ; Store 36.
81:D18C   8  16   JSL $848EEA
81:D190   8  16   DEC $3B           ; The first preparation ends with 35 remaining.
81:D192   8  16   BNE $81:D1B3
81:D194   8  16   REP #$10          ; The release always needs word indexes.
81:D196   8  16   LDX $37           ; Read the lower link, first $1468 and later $14A8.
81:D198   8  16   BEQ $81:D1AD
81:D19A   8  16   LDA #$06
81:D19C   8  16   STA $0001,X       ; Post phase six after the child scan.
81:D19F   8  16   STZ $0002,X       ; Request movement initialization.
81:D1A2   8  16   SEP #$10
81:D1A4   8   8   INC $02
81:D1A6   8   8   INC $02
81:D1A8   8   8   STZ $37           ; Discard the low link byte.
81:D1AA   8   8   STZ $38           ; Discard the high byte as well.
81:D1AC   8   8   RTS
```

### 81:D1B4

Advance the throw between launches.

```asm
; Source    M   X   Instruction       Interpretation
81:D1B4   8   8   JSL $848EEA
81:D1B8   8   8   LDA $0F
81:D1BA   8   8   BPL $81:D1C6      ; Wait for the sign flag.
81:D1BC   8   8   LDA $13
81:D1BE   8   8   CMP #$02          ; Also require two ticks remaining. The first marked visit is too early.
81:D1C0   8   8   BNE $81:D1C6
81:D1C2   8   8   INC $02
81:D1C4   8   8   INC $02           ; Age 96 selects substep six.
81:D1C6   8   8   RTS
```

### 81:D22A

Maintain the two addresses.

```asm
; Source    M   X   Instruction       Interpretation
81:D22A   8   8   LDA $0B
81:D22C   8   8   BNE $81:D232
81:D22E   8   8   LDA #$10
81:D230   8   8   STA $0B           ; A previously empty countdown tentatively becomes sixteen.
81:D232   8   8   REP #$10
81:D234   8  16   LDX $37
81:D236   8  16   BEQ $81:D252      ; The lower link is absent the visit after each release.
81:D238   8  16   LDA $0000,X
81:D23B   8  16   BEQ $81:D252
81:D23D   8  16   LDX $39
81:D23F   8  16   BEQ $81:D24B      ; The upper link is absent after promotion.
81:D241   8  16   LDA $0000,X
81:D244   8  16   BEQ $81:D24B
81:D246   8  16   REP #$10
81:D248   8  16   STZ $0B           ; With both links occupied cancel the countdown and retain X sixteen.
81:D24A   8  16   RTS
```

### 81:D24B

The upper address is absent.

```asm
; Source    M   X   Instruction       Interpretation
81:D24B   8  16   STZ $39
81:D24D   8  16   STZ $3A
81:D24F   8  16   SEP #$10          ; Missing upper alone returns X eight.
81:D251   8   8   RTS
```

### 81:D252

Age 68. Promote the survivor.

```asm
; Source    M   X   Instruction       Interpretation
81:D252   8  16   LDX $39
81:D254   8  16   BEQ $81:D267      ; After the second release there is no survivor.
81:D256   8  16   LDA $0000,X
81:D259   8  16   BEQ $81:D267
81:D25B   8  16   STX $37           ; Move the $14A8 address to the lower link.
81:D25D   8  16   LDA #$08
81:D25F   8  16   STA $0001,X       ; Ask that slot to fall on its next scan.
81:D262   8  16   STZ $0002,X
81:D265   8  16   BRA $81:D26B
```

### 81:D267

Clear unused links.

```asm
; Source    M   X   Instruction       Interpretation
81:D267   8  16   STZ $37           ; No survivor at age 133.
81:D269   8  16   STZ $38
81:D26B   8  16   STZ $39           ; Clear the upper link after promotion as well.
81:D26D   8  16   STZ $3A
81:D26F   8  16   SEP #$10
81:D271   8   8   RTS
```

### 81:B236

Child phase six. The parent is to the right.

```asm
; Source    M   X   Instruction       Interpretation
81:B236   8   8   LDA $02
81:B238   8   8   BNE $81:B25A      ; Only the first movement visit selects speed.
81:B23A   8   8   INC $02
81:B23C   8   8   REP #$30
81:B23E  16  16   LDX $37
81:B240  16  16   LDA $0005,X
81:B243  16  16   SEC
81:B244  16  16   SBC $05           ; Subtract the log X from its owner X.
81:B246  16  16   BCC $81:B24D
81:B248  16  16   LDA #$FD00        ; Leftward three pixels per visit.
81:B24B  16  16   BRA $81:B250
```

### 81:B250

First movement with X sixteen.

```asm
; Source    M   X   Instruction       Interpretation
81:B250  16  16   STA $1A           ; Store $FD00.
81:B252  16  16   SEP #$20
81:B254   8  16   LDA #$04
81:B256   8  16   JSL $848F07       ; Select the moving pose.
81:B25A   8  16   JSL $82823E       ; Move on the same child scan. Later scans enter here with X eight.
81:B25E   8  16   JSR $B2B6
```

### 81:B286

Child phase eight. Settle the former upper log.

```asm
; Source    M   X   Instruction       Interpretation
81:B286   8   8   LDA $02
81:B288   8   8   BNE $81:B298
81:B28A   8   8   INC $02
81:B28C   8   8   REP #$20
81:B28E  16   8   STZ $1C           ; Clear vertical speed once.
81:B290  16   8   STZ $1A
81:B292  16   8   SEP #$20
81:B294   8   8   LDA #$40
81:B296   8   8   STA $1E           ; Use acceleration $40.
81:B298   8   8   JSL $8281E8       ; Integrate at ages 69 through 79 inclusive.
81:B29C   8   8   REP #$20
81:B29E  16   8   LDA $08
81:B2A0  16   8   SEC
81:B2A1  16   8   SBC $3A
81:B2A3  16   8   BCC $81:B2B1      ; Compare integer Y with the lower height.
81:B2A5  16   8   LDA $3A
81:B2A7  16   8   STA $08           ; Clamp the integer coordinate.
81:B2A9  16   8   LDX #$04
81:B2AB  16   8   STX $01           ; Return to phase four.
81:B2AD  16   8   LDX #$00
81:B2AF  16   8   STX $02
81:B2B1  16   8   SEP #$20
81:B2B3   8   8   JMP $B2B6
```

## Sources

- `docs/parity/native-code/x1/x1-actor-0b.md`
- `docs/parity/native-code/x1/x1-pool-f793-08.md`
- `docs/parity/native-code/x1/x1-event-dispatch.md`
- `docs/parity/native-code/x1/x1-proximity.md`
- `docs/parity/native-code/x1/x1-shared-818167.md`
- `docs/parity/native-code/x1/x1-shared-8189f0.md`
- `tools/parity/test_x1_stage_admission.py`
- `tools/parity/test_x1_spawn_delay.py`
- `XSharpShared/Engine/Enemies/X1/X1AxeMaxCycle.cs`
- `XSharp/Engine/Entities/Enemies/AxeMax/AxeMax.cs`
- `XSharp/Engine/Entities/Enemies/AxeMax/AxeMaxLumberjack.cs`
- `XSharp/Engine/Entities/Enemies/AxeMax/AxeMaxTrunkBase.cs`
- `XSharp/Engine/Entities/Enemies/AxeMax/AxeMaxTrunk.cs`
- `tools/parity/test_x1_chameleon_axemax.py`

## Open questions

- Stage 02. Preload checkpoint zero and use the READY sequence. The phase-zero player call ends before $81:8246. Start the ordinary phase-two scheduler tests at visit 175. Supply the held controller and consume the previous queues each visit. The $81:8136 and $81:817F windows share WRAM, leaving the cartridge interval untested. No external feedback, asynchronous asset jobs, interrupts or presentation are modeled.
- Age zero is the camera claim. Marker 5 starts at the checkpoint and holds right through visit 317. Markers 6 and 9 have independent alignments (524,655) and (795,607) after the initial descent. Use 16 or 6 right inputs. They omit the intervening terrain and other actor history. The earlier-release control for each approach stops one input before the claim and leaves the marker absent.
- The first approach retreats left at ages 91–119 and adds held jump at 113. The second and third remain stationary after the claim. All arms of the test verify a stationary first release at age 67, displacement −3 on 68, the upper Y at every age through 79 and the next preparation at 97. The first and second verify a second release at 132 and movement at 133. The third stops at age 104 before a separate effect boundary.
- Source comparison to XSharp master 999a448e642383ac27becbd99b747a622864db12 for docs/parity/cloud-reviews/field-reports-2026-12-27.md A06. X1AxeMaxCycle.Advance uses the same 30 and 36 countdowns. These complete piles satisfy both the upper test and AxeMaxTrunkBase.IsReady. No difference between the two predicates is established under allocation pressure or damage here.
