# X1 — Action $36 waits for a rebound before consuming the boss stagger timer

X1 USA. $81:923F is at headerless file offset $00923F. $84:A008 takes an eight-bit count, writes it to $0C2D, sets action $36 and clears its substate. This is a request to the next player visit. No actor calls the movement code directly. Player phase 2 dispatches via $81:829E, with D=$0BA8, DBR=$86, PBR=$81, M8, X8 and decimal mode clear. All paths return to the phase caller with both widths 8. The indexed jumps push no additional return address. A, X and flags are scratch. The six pointer words and the five parameter bytes below have separate read sites. The repeated outer jump and shared loads tie new data to existing readers.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player direct page | +$02 | 1 | Action byte. The request writes $36 and the shared exit clears it. | `81:829E`, `81:925E`, `81:92C6` |
| Player direct page | +$03 | 1 | Even substate. Zero sets up, 2 waits for ground, 4 finishes the arc, 6 counts down, 8 waits for launch. | `81:923F`, `81:9269`, `81:926E`, `81:9279`, `81:92A5`, `81:92D4` |
| Player direct page | +$0F | 1 | Script status. Only its sign is consumed here. | `81:92CE`, `81:92D0`, `81:92E4` |
| Player direct page | +$1A | 2 | Signed horizontal velocity in 1/256 pixel per integration. | `81:9937`, `81:9294`, `81:92B5` |
| Player direct page | +$1C | 2 | Signed vertical velocity, upward positive. The two entry paths replace it differently. | `81:9944`, `81:9289`, `81:9290`, `81:92DE`, `81:92E2` |
| Player direct page | +$1E | 1 | Acceleration low byte loaded as 64. The measured entry has a zero high byte. | `81:994B`, `81:9294`, `81:92B5` |
| Player direct page | +$2F | 1 | Cleared at the second floor transition and at the common release. | `81:92AD`, `81:92C6` |
| Player direct page | +$5E | 1 | Snapshot of current terrain and secondary contacts. Bit 2 means grounded. | `81:9261`, `81:9271`, `81:929D` |
| Player direct page | +$69 | 1 | Bit 6 determines whether the original horizontal word is retained by the shared helper. | `81:925E`, `81:9937` |
| Player direct page | +$85 | 1 | Offered count from the actor, unchanged through the launch, both arcs and landing. | `81:92BE`, `81:92C0` |
| Player direct page | +$87 | 1 | Bit 7 is set on setup and cleared on expiry. Other bits survive both operations. | `81:925C`, `81:92C4` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `81:82D7` | `3F 92` | `81` | `81:923F` | `81:829E` | Action $36. |
| `81:9244` | `4E 92` | `81` | `81:924E` | `81:9241` | Step 0. Select launch path. |
| `81:9246` | `71 92` | `81` | `81:9271` | `81:9241` | Step 2. Integrate and check first contact. |
| `81:9248` | `9D 92` | `81` | `81:929D` | `81:9241` | Step 4. End the rebound. |
| `81:924A` | `BE 92` | `81` | `81:92BE` | `81:9241` | Step 6. Consume the supplied count. |
| `81:924C` | `CE 92` | `81` | `81:92CE` | `81:9241` | Step 8. Wait for the launch marker. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:BA53` | `033A53` | `81:9937`, `81:9944`, `81:994B` | 1 | 5 | 2 + 2 + 1 | 5 | Operand `86:B9B1`, first byte index 162. Action $36 reads two signed words and one acceleration byte at $86:BA53..BA57. The observed first index is a byte displacement. No adjacent action is inferred. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 81:829E

Bind action $36 at byte offset $36 in the player table.

```asm
; Source    M   X   Instruction       Interpretation
81:829E   8   8   JMP ($82A1,X)     ; LDX +$02 immediately before this jump selects the PBR-relative word $81:82D7.
```

### 81:923F

Dispatch one of five steps. The even byte index is not checked here.

```asm
; Source    M   X   Instruction       Interpretation
81:923F   8   8   LDX $03           ; X is 8-bit. Zero enters only the setup.
81:9241   8   8   JMP ($9244,X)     ; Read a little-endian target word in bank $81 and keep the phase caller's return address.
```

### 81:924E

Set the initial script, flag and motion parameters. A saved floor bit chooses the delayed launch.

```asm
; Source    M   X   Instruction       Interpretation
81:924E   8   8   LDA #$09
81:9250   8   8   JSL $8088CD       ; Queue command $09 at the standard CPU interface.
81:9254   8   8   LDA #$4A
81:9256   8   8   JSL $848F07       ; Select player script $4A.
81:925A   8   8   LDA #$80
81:925C   8   8   TSB $87           ; Set bit 7 without clearing other status bits. The wall senders test this bit.
81:925E   8   8   JSR $992A         ; $81:992A derives byte index 3 * $36 = $A2. Horizontal sign depends on bit 6 of +$69.
81:9261   8   8   LDA $5E           ; $81:813C..8140 copied +$2B OR +$2C earlier in this visit.
81:9263   8   8   BIT #$04
81:9265   8   8   BEQ $81:926C      ; Z set means no saved floor bit. This decision does not reuse the sending actor's snapshot.
81:9267   8   8   LDA #$08
81:9269   8   8   STA $03           ; Enter step 8. No integration or script advance in this visit.
81:926B   8   8   RTS
```

### 81:926C

The airborne entry returns without integrating either.

```asm
; Source    M   X   Instruction       Interpretation
81:926C   8   8   LDA #$02
81:926E   8   8   STA $03           ; Enter step 2 and wait for the first floor snapshot.
81:9270   8   8   RTS
```

### 81:9271

Integrate every airborne visit. The first floor snapshot changes the velocity before this same integration.

```asm
; Source    M   X   Instruction       Interpretation
81:9271   8   8   LDA $5E
81:9273   8   8   BIT #$04
81:9275   8   8   BEQ $81:9294      ; Z set keeps the existing speed and script for the motion call.
81:9277   8   8   LDA #$04
81:9279   8   8   STA $03           ; Enter step 4 before the first rebound.
81:927B   8   8   LDA #$4B
81:927D   8   8   JSL $848F07       ; Change to script $4B.
81:9281   8   8   LDA #$07
81:9283   8   8   JSL $8088CD       ; Queue command $07.
81:9287   8   8   REP #$20          ; Use a 16-bit accumulator with eight-bit index registers.
81:9289  16   8   LDA $1C
81:928B  16   8   EOR #$FFFF        ; Negate the input word using complement and increment. Positive synthetic inputs are not clamped.
81:928E  16   8   INC A
81:928F  16   8   LSR A             ; Logical right shift. C gets the discarded bit. N clears and Z reflects the shifted result.
81:9290  16   8   STA $1C           ; Store ((0 - VY) mod 65536) >> 1 before applying gravity.
81:9292  16   8   SEP #$20          ; Restore M8. X remains eight bits.
81:9294   8   8   JSL $828174       ; Apply acceleration and move now, including on floor contact.
81:9298   8   8   JSL $848EEA       ; Advance the selected script once.
81:929C   8   8   RTS
```

### 81:929D

Step 4 continues the arc. The next floor snapshot starts the recovery script.

```asm
; Source    M   X   Instruction       Interpretation
81:929D   8   8   LDA $5E
81:929F   8   8   BIT #$04
81:92A1   8   8   BEQ $81:92B5      ; Missing ground goes directly to integration.
81:92A3   8   8   LDA #$06
81:92A5   8   8   STA $03           ; Step 6 starts decrementing on the next visit, not this one.
81:92A7   8   8   LDA #$07
81:92A9   8   8   JSL $8088CD       ; Queue command $07 for this landing.
81:92AD   8   8   STZ $2F           ; Clear the player byte before selecting script $4C.
81:92AF   8   8   LDA #$4C
81:92B1   8   8   JSL $848F07
81:92B5   8   8   JSL $828174       ; Integrate even after changing steps. The floor pass runs later in this fixture.
81:92B9   8   8   JSL $848EEA       ; Advance the script once.
81:92BD   8   8   RTS
```

### 81:92BE

Only step 6 consumes the supplied timer.

```asm
; Source    M   X   Instruction       Interpretation
81:92BE   8   8   DEC $85           ; DEC is eight bits. An isolated initial zero becomes $FF.
81:92C0   8   8   BNE $81:92C9      ; BNE retains the lock and ticks the recovery script.
81:92C2   8   8   LDA #$80
81:92C4   8   8   TRB $87           ; TRB clears only bit 7. Its Z result does not gate the exit.
81:92C6   8   8   JMP $95CC         ; Tail jump to $81:95CC. SEP #$30, clear +$55, +$2F, action and substate, then RTS. No normal movement dispatch yet.
```

### 81:92C9

A pending timer permits script advancement only.

```asm
; Source    M   X   Instruction       Interpretation
81:92C9   8   8   JSL $848EEA       ; The actor does not integrate here. A separate conveyor pass still moves the player.
81:92CD   8   8   RTS
```

### 81:92CE

Step 8 waits for the sign of the old script marker, then sets a fixed launch speed.

```asm
; Source    M   X   Instruction       Interpretation
81:92CE   8   8   LDA $0F
81:92D0   8   8   BPL $81:92E4      ; N clear goes straight to the script advance, so a marker produced there waits for another visit.
81:92D2   8   8   LDA #$04
81:92D4   8   8   STA $03           ; Enter step 4 directly, skipping the airborne half-speed calculation.
81:92D6   8   8   LDA #$4B
81:92D8   8   8   JSL $848F07       ; Select script $4B.
81:92DC   8   8   LDA #$60
81:92DE   8   8   STA $1C           ; Low byte of the upward impulse.
81:92E0   8   8   LDA #$03
81:92E2   8   8   STA $1D           ; High byte. The complete value is $0360 in units of 1/256 pixel.
81:92E4   8   8   JSL $848EEA       ; Advance only. Motion starts on the following visit.
81:92E8   8   8   RTS
```

### 81:9937

Horizontal word in the shared action table.

```asm
; Source    M   X   Instruction       Interpretation
81:9937  16   8   LDA $B9B1,X       ; Read $86:BA53 at X=$A2. BIT +$68 tests bit 14 of the word. V set retains −138, V clear negates it.
```

### 81:9944

Vertical word from the same index.

```asm
; Source    M   X   Instruction       Interpretation
81:9944  16   8   LDA $B9B3,X       ; Read $86:BA55. Initial speed is +512 upward.
```

### 81:994B

Only the acceleration low byte is fetched.

```asm
; Source    M   X   Instruction       Interpretation
81:994B   8   8   LDA $B9B5,X       ; Read $86:BA57. The next store changes +$1E alone. Do not include $86:BA58.
```

## Sources

- `docs/bosses/review/X1-FlameMammoth.md`
- `docs/bosses/review/X1-SparkMandrill.md`
- `docs/parity/native-code/x1/x1-flame-mammoth.md`
- `docs/parity/native-code/x1/x1-shared-88a068.md`
- `docs/parity/native-code/x1/x1-actor-62.md`
- `docs/parity/native-code/x1/x1-airborne-movement.md`
- `docs/parity/native-code/x1/x1-shared-849ff2.md`
- `tools/parity/test_x1_boss_victory.py`
- `tools/parity/test_x1_player_stagger.py`
- `tools/parity/native_mammoth_stun.py`
- `XSharp.Bosses.X1/Mammoth.cs`
- `XSharp.Bosses.X1/Controllers/FlameMammothControl.cs`
- `XSharp/Engine/Entities/Player.cs`
- `XSharp.Tests/X1FlameMammothControlTests.cs`

## Open questions

- Flame Mammoth tests a positive remaining count in +$3A, a clear player +$8A and $1F0C, and saved floor bit 4 at player +$5E. $87:9732 sends the remaining count. Spark Mandrill at $88:A159 sends 32 for saved side contact, even with the saved floor bit set. D-Rex at $88:C1C9 sends 30 for current +$2B side contact without floor. Both side senders require +$8A clear and +$87 nonnegative. Only their final gates are exercised here. The two drop tests place X at (7879,640) in stage 04 to isolate the consumer. They do not establish those bosses' room trajectories.
- The stage 04 control reuses event 94, seed $1234 and fixed camera (7807,656). After 209 visits of the entrance fixture, join a grounded player at (7879,687), press Right on visits 232 through 272 and release it. Each subsequent visit samples the mapped inputs, runs $81:8136 up to $81:8167, then $80:D267 up to $80:D285, including the enemy and final terrain passes. Refresh previous integer positions, logic clock and empty queues at the visit boundary. This is a CPU schedule with controlled entry, not video timing.
- Landing at t285 requests 30. Step 8 starts at t286 and script $4A produces the marker on t290. At t291 VY becomes +864. Motion starts on t292, apex Y is 665 + 224/256 on t304, and the floor pass sets +$2B on t316. Only t317 sees this bit in +$5E. The first decrement is t318, the thirtieth is t347 and normal action runs at t348. The belt continues to displace X during the count. Supply $1F0C for 1 or 29 visits at landing and the sender passes 29 or 1 respectively. Both expire at t347. Blocking all 30 visits gives no request.
- Press Jump only on t285. The actor still sees the old saved floor bit, but the current floor result is clear. At t286 action $36 takes step 2. The first floor snapshot at t303 changes VY from −512 to +256 before gravity yields +192. Step 6 begins at t307. The final decrement occurs at t337. This reaches the airborne branch without writing the action or lifting the player directly.
- The 3f93d11e .NET fixture in native_mammoth_stun.py starts the real Mammoth actor at the last airborne sample with a supplied grounded player. Its boss coordinates, attack step and offered timer match across the four gate histories. BeginEncounterHold receives 30, 29 or 1 and Mammoth.OnThink decrements its private stun on each following call, releasing all three at t315. The CPU starts the player count only after recovery. Compare that ownership window independently of pose, player integration, campaign entry and other titles, which were not replayed in the managed fixture.
