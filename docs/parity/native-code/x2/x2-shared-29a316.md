# X2 — Violen, delayed floor test and stage-dependent opening

Entry `$29:A316` at file offset `$14A316` in the unheadered image. Body ID $5A, role zero, +$01=0. With D on the body, DBR=$06 and byte registers, $29:A2AF dispatches on +$02 through words at $29:A2B2. The setup enters step two with +$33=30, position from the stage row and an attached weapon. Motion runs even when the timer suppresses terrain resolution. The first floor sets step four. The control marker then selects an optional conversation and steps eight and ten. A completed meter starts action $10 only where the stage is exactly nine.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor at D | +$02 | 1 | Opening step or, once +$01 advances, current combat action. | `29:A32E`, `29:A345`, `29:A35C`, `29:A377`, `29:A388`, `29:A3A6` |
| Actor at D | +$0F | 1 | Negative markers advance both animation waits. | `29:A33F`, `29:A382` |
| Actor at D | +$2B | 1 | Bit 2 is checked on every descent, including before the first collision service. | `29:A326` |
| Actor at D | +$33 | 1 | First 30 decrements suppress terrain. Step eight later initializes a two-visit interval. | `29:A31A`, `29:A31E`, `29:A38C` |
| Low WRAM | $1FD8 | 1 | Roaming Violen assignment and seen bit $20. | `29:A34E`, `29:A357` |
| Low WRAM | $1F3F | 1 | Negative holds the conversation wait. | `29:A370` |
| Low WRAM | $1FAD | 1 | Unsigned stage boundary for the optional request, exact equality for the special action. | `29:A347`, `29:A39D` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `29:A317` | `19 D9 00` | encoded | `00:D919` | `29:A316` | Integrate the signed velocities after applying both deceleration bytes. |
| `29:A323` | `5E CD 08` | encoded | `08:CD5E` | `29:A322` | Resolve the current position against the active foreground. |
| `29:A333` | `40 AC` | `29` | `29:AC40` | `29:A332` | Initialize the body animation cursor. |
| `29:A338` | `A9 DF 08` | encoded | `08:DFA9` | `29:A337` | Request the vertical camera disturbance. |
| `29:A33C` | `59 D8 00` | encoded | `00:D859` | `29:A33B` | Tail to visibility and submission. |
| `29:A37C` | `40 AC` | `29` | `29:AC40` | `29:A37B` | Initialize that sequence on acknowledgement. |
| `29:A37F` | `59 D8 00` | encoded | `00:D859` | `29:A37E` | Tail to camera handling in either case. |
| `29:A38F` | `54 AC` | `29` | `29:AC54` | `29:A38E` | Advance animation even on the transition visit. |
| `29:A392` | `59 D8 00` | encoded | `00:D859` | `29:A391` | Submit conditionally by camera position. |
| `29:A396` | `3C BE 04` | encoded | `04:BE3C` | `29:A395` | Increment the meter every two visits until its masked value is already 32. |
| `29:A3AB` | `57 84 00` | encoded | `00:8457` | `29:A3AA` | Issue the service request. The regression intercepts it. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 29:A316

Descend before testing the counter

```asm
; Source    M   X   Instruction       Interpretation
29:A316   8   8   JSL $00D919       ; Integrate the signed velocities after applying both deceleration bytes.
29:A31A   8   8   LDA $33           ; Read the remaining protected motion visits.
29:A31C   8   8   BEQ $29:A322      ; Already zero permits terrain resolution now.
29:A31E   8   8   DEC $33           ; Decrement even when this makes the result zero.
29:A320   8   8   BRA $29:A326      ; The last decrement still skips terrain.
```

### 29:A322

Resolve terrain and enter the landed sequence

```asm
; Source    M   X   Instruction       Interpretation
29:A322   8   8   JSL $08CD5E       ; Resolve the current position against the active foreground.
29:A326   8   8   LDA $2B           ; Read the stored contact byte even on visits which bypassed resolution.
29:A328   8   8   BIT #$04          ; Bit two is floor contact.
29:A32A   8   8   BEQ $29:A33B      ; Without support go directly to camera admission.
29:A32C   8   8   LDA #$04          ; Select step four.
29:A32E   8   8   STA $02           ; Save the next dispatch offset.
29:A330   8   8   LDA #$02          ; Choose sequence two.
29:A332   8   8   JSR $AC40         ; Initialize the body animation cursor.
29:A335   8   8   LDA #$1E          ; Request a duration of 30.
29:A337   8   8   JSL $08DFA9       ; Request the vertical camera disturbance.
29:A33B   8   8   JML $00D859       ; Tail to visibility and submission.
```

### 29:A33F

Choose the direct or first-meeting branch on a negative control byte

```asm
; Source    M   X   Instruction       Interpretation
29:A33F   8   8   LDA $0F           ; Check control flags before advancing them.
29:A341   8   8   BPL $29:A369      ; Nonnegative skips the transition.
29:A343   8   8   LDA #$08          ; Default next offset.
29:A345   8   8   STA $02           ; Commit step eight before considering the override.
29:A347   8   8   LDA $1FAD         ; Read stage number.
29:A34A   8   8   CMP #$09          ; Compare unsigned with nine.
29:A34C   8   8   BCS $29:A369      ; Stage nine and higher skip the override.
29:A34E   8   8   LDA $1FD8         ; Violen’s roaming marker.
29:A351   8   8   BIT #$20          ; Check bit five independently of the low stage nibble.
29:A353   8   8   BNE $29:A369      ; A repeat meeting bypasses the message.
29:A355   8   8   LDA #$20          ; Select bit five.
29:A357   8   8   TSB $1FD8         ; Record the first meeting while preserving other bits.
29:A35A   8   8   LDA #$06          ; Choose the pending-message state.
29:A35C   8   8   STA $02           ; Continue at $29:A35E for the request and the common cursor step.
```

### 29:A370

Leave the message barrier only after acknowledgement

```asm
; Source    M   X   Instruction       Interpretation
29:A370   8   8   LDA $1F3F         ; Read the shared pending byte.
29:A373   8   8   BMI $29:A37E      ; Its sign bit blocks this transition.
29:A375   8   8   LDA #$08          ; Advance to the second marker wait.
29:A377   8   8   STA $02           ; Store offset eight.
29:A379   8   8   LDA #$01          ; Choose sequence one.
29:A37B   8   8   JSR $AC40         ; Initialize that sequence on acknowledgement.
29:A37E   8   8   JML $00D859       ; Tail to camera handling in either case.
```

### 29:A382

Second marker arms the health meter

```asm
; Source    M   X   Instruction       Interpretation
29:A382   8   8   LDA $0F           ; Test the current flags.
29:A384   8   8   BPL $29:A38E      ; While nonnegative, advance the cursor and return.
29:A386   8   8   LDA #$0A          ; Next offset is ten.
29:A388   8   8   STA $02           ; Hand over to the meter on the next dispatch.
29:A38A   8   8   LDA #$02          ; Initial two-visit interval.
29:A38C   8   8   STA $33           ; Set the current delay.
29:A38E   8   8   JSR $AC54         ; Advance animation even on the transition visit.
29:A391   8   8   JML $00D859       ; Submit conditionally by camera position.
```

### 29:A395

Distinguish completed meter and fortress-only preparation

```asm
; Source    M   X   Instruction       Interpretation
29:A395   8   8   JSL $04BE3C       ; Increment the meter every two visits until its masked value is already 32.
29:A399   8   8   LDA $01           ; Test the outer state, which changes to two on completion.
29:A39B   8   8   BEQ $29:A3AE      ; Return during the remaining fill.
29:A39D   8   8   LDA $1FAD         ; Sample the stage again.
29:A3A0   8   8   CMP #$09          ; Compare with nine.
29:A3A2   8   8   BNE $29:A3AE      ; A different stage keeps the action chosen by the common helper.
29:A3A4   8   8   LDA #$10          ; Choose action $10.
29:A3A6   8   8   STA $02           ; Its first visit will clear the receiver row.
29:A3A8   8   8   LDA #$1B          ; Provide command identifier $1B.
29:A3AA   8   8   JSL $008457       ; Issue the service request. The regression intercepts it.
29:A3AE   8   8   RTL               ; Long return to the dispatcher.
```

## Sources

- `docs/parity/native-code/x2/x2-fortress-boss.md`
- `docs/parity/native-code/x2/x2-pool-f653-34.md`
- `docs/parity/native-code/x2/x2-pool-fa37-28.md`
- `docs/parity/native-code/x2/x2-shared-29ae6d.md`
- `docs/parity/native-code/x2/x2-shared-02e7b4.md`
- `docs/parity/native-code/x2/x2-shared-04bcd1.md`
- `XSharp.Bosses.X2/Module.cs`
- `tools/parity/native_placements.py`
- `tools/parity/test_x2_bank01_pickups.py`
- `tools/parity/test_x2_bank29_violen.py`

## Open questions

- Regression uses stage 09 event 103 ($29:F807) at (2768,16) and stage 01 event 116 ($29:D989) at (3968,560). The latter routes through ID $36 with $1FD8=$21. The loader is acknowledged with $0040 clear. Body and attachment addresses are $0D18/$0D58 at stage 09 and $0D58/$0D98 at stage 01. Both tests run initialization until the two audio requests and count the next visit as one. They use the original foreground and seeded targets. Camera, resource and player movement outside the requested calls remain controlled inputs.
- The floor test first runs at 31 and contact occurs at 36. Landed Y is 165 at stage 09 and 677 at stage 01. Marker visits 55 and 56 install steps eight and ten. The meter exits on 122 with +$27=$A0. Stage 09 starts the special preparation. The seen roaming encounter can select an attack on 123. The separate $1FD8=1 trial sets bit five on 55 and stays in step six while $1F3F is negative. Clearing the pending byte on 57 resumes step eight.
- Only the stage comparison at $29:A34C includes higher values. The later action test is equality. No playable higher-stage placement is claimed. X2BossesModule has no $5A registration. Preserve the room-dependent spawn origin, the 30 motion visits before testing floor and the two distinct conditions in a future X2 controller.
