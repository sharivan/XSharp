# X3 — Landing shake resets one camera axis and its phase clock

In the X3 USA image, $04:D5A2 replaces the global vertical shake using byte arguments A for duration, X for amplitude and Y for interval. $04:D599 overrides X and Y with three and one, even where a caller loaded X with two. $04:D580 independently sets the horizontal fields. Commands reset phase and preserve the opposite axis. The camera consumes duration before phase. With interval one, the first increment is zero. Uninterrupted Catfish landing duration 10 adds one pixel on updates 2, 4, 6 and 8. An uninterrupted duration 40 group adds three pixels on even updates 2 through 38. Expiry contributes nothing. These are per-call additions to the current scroll, not absolute displayed displacements. Horizontal duration separately gates ice contact and a player-wait request. Widths follow the command SEP, adjacent byte immediates and the camera dispatcher using word A and byte indexes.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Camera direct page $1E58 | +$30 | 1 | Enable flags at $1E88. Bit 0 enables the horizontal timer and bit 1 enables the vertical timer. The tests use a word, but each command sets and clears only its own bit. | `04:D594`, `04:D5B6`, `00:DFD5`, `00:DFDF`, `00:E343`, `00:E374` |
| Camera direct page $1E58 | +$31 | 2 | Two individual duration bytes at $1E89 and $1E8A, horizontal then vertical. Each is decremented once per enabled camera invocation. While enabled, zero wraps to 255 on its first decrement. | `04:D583`, `04:D5A5`, `00:E319`, `00:E34A`, `08:9E34` |
| Camera direct page $1E58 | +$36 | 2 | Period bytes $1E8E and $1E8F. A period of one toggles every nonterminal update. Zero takes 256 decrements to reach zero again. | `04:D589`, `04:D5AB`, `00:E327`, `00:E358` |
| Camera direct page $1E58 | +$38 | 2 | Per-axis phase countdowns $1E90 and $1E91. Both commands seed their own countdown with the period. Expiration leaves the phase countdown untouched. | `04:D58C`, `04:D5AE`, `00:E31D`, `00:E329`, `00:E34E`, `00:E35A` |
| Camera direct page $1E58 | +$3A | 2 | Two unsigned byte amplitudes at $1E92 and $1E93, measured in pixels. The camera widens the selected byte before adding it. | `04:D586`, `04:D5A8`, `00:E32F`, `00:E360` |
| Camera direct page $1E58 | +$3C | 2 | Phase bytes $1E94 and $1E95. Bit 7 set suppresses the increment. Each request resets the selected byte to zero. | `04:D58F`, `04:D5B1`, `00:E325`, `00:E356`, `00:E32D`, `00:E35E` |
| Camera direct page $1E58 | +$05 | 2 | Horizontal integer scroll at $1E5D. The horizontal command can add a nonnegative pixel offset after camera mode handling. | `00:E339`, `00:E33E` |
| Camera direct page $1E58 | +$08 | 2 | Vertical integer scroll at $1E60. The vertical command adds its unsigned amplitude only on the active phase. | `00:E36A`, `00:E36F` |
| Low WRAM mirror | $1F2B | 1 | Nonzero skips the primary camera call at this particular scheduler site. Other call sites must be assessed separately. | `00:DA08`, `00:DA0B`, `00:DA0D` |
| Volt Catfish direct page | +$39 | 1 | Actor pulse timer. The same literal 40 is passed separately to the camera, so the two timers can count different admitted updates. | `13:EFBD`, `13:EFDF` |
| Volt Catfish direct page | +$3A | 1 | Group count initialized to eight. After the first command, a new command is issued only for the seven nonzero decrements. | `13:EFB9`, `13:EFE1`, `13:EFE3` |
| Actor at $3C:A884 | +$3C | 1 | Local wait request latch. It is not camera +$3C. It records an attempted request and clears before the release helper. | `3C:A884`, `3C:A88D`, `3C:A8A2` |
| Low WRAM mirror | $09DA | 1 | Current player action. The unlatched horizontal-shake observer requires value $12. | `3C:A899`, `3C:A89C` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:CB72` | `80 D5 04` | encoded | `04:D580` | `03:CB71` | The horizontal impact enters the X-axis writer. |
| `13:EF4A` | `A2 D5 04` | encoded | `04:D5A2` | `13:EF49` | The landing uses the variable-amplitude Y-axis writer. |
| `13:EFC6` | `A2 D5 04` | encoded | `04:D5A2` | `13:EFC5` | First group selects the same Y-axis writer. |
| `13:EFEC` | `A2 D5 04` | encoded | `04:D5A2` | `13:EFEB` | Later groups issue independent replacements. |
| `00:DA0E` | `C6 DF` | `00` | `00:DFC6` | `00:DA0D` | Program-bank call into the primary camera pass. |
| `00:DFDB` | `17 E3` | `00` | `00:E317` | `00:DFDA` | Program-bank call for horizontal timing. |
| `00:DFE5` | `48 E3` | `00` | `00:E348` | `00:DFE4` | Program-bank call for vertical timing. |
| `05:9114` | `99 D5 04` | encoded | `04:D599` | `05:9113` | Fixed vertical entry bypasses the variable argument setup. |
| `05:9C9A` | `99 D5 04` | encoded | `04:D599` | `05:9C99` | Second long call using the fixed vertical entry. |
| `01:B1FB` | `A2 D5 04` | encoded | `04:D5A2` | `01:B1FA` | Periodic caller uses supplied vertical arguments. |
| `39:9817` | `80 D5 04` | encoded | `04:D580` | `39:9816` | Horizontal caller tests duration before entering the shared writer. |
| `3C:A211` | `84 A8` | `3C` | `3C:A884` | `3C:A210` | Program-bank word selecting the actor wait predicate. |
| `3C:A890` | `EF D1 04` | encoded | `04:D1EF` | `3C:A88F` | Conditional player wait release when horizontal duration reaches zero. |
| `3C:A8A5` | `CA D1 04` | encoded | `04:D1CA` | `3C:A8A4` | Player wait entry on horizontal shake with action $12. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:DA08

Admit or skip a gameplay camera pass.

```asm
; Source    M   X   Instruction       Interpretation
00:DA08   8   8   LDX $1F2B
00:DA0B   8   8   BNE $00:DA16      ; A nonzero mask skips this call, so a request cannot be timed by actor updates alone.
00:DA0D   8   8   JSR $DFC6         ; Run the camera dispatcher, which owns the shake countdowns.
```

### 00:DFC6

Select the camera direct page and test the independent command bits.

```asm
; Source    M   X   Instruction       Interpretation
00:DFC6   8   8   PHP
00:DFC7   8   8   PHD
00:DFC8   8   8   REP #$20          ; Word accumulator with byte indexes in the normal camera pass.
00:DFCA  16   8   LDA #$1E58
00:DFCD  16   8   TCD               ; D = $1E58 through both shake calls.
00:DFCE  16   8   LDX $01
00:DFD0  16   8   JSR ($DFFE,X)     ; Resolve camera mode first. Its word-width return is required by both BIT immediates.
00:DFD3  16   8   LDA $30
00:DFD5  16   8   BIT #$0001
00:DFD8  16   8   BEQ $00:DFDD      ; Skip the horizontal clock if bit 0 is clear.
00:DFDA  16   8   JSR $E317         ; Consume horizontal duration first.
00:DFDD  16   8   LDA $30           ; Read the flags again after any horizontal expiration.
00:DFDF  16   8   BIT #$0002
00:DFE2  16   8   BEQ $00:DFE7      ; Test only bit 1 even though the word load also includes the horizontal duration.
00:DFE4  16   8   JSR $E348         ; Consume vertical duration independently.
00:DFE7  16   8   JSR $E379         ; Both offsets precede the boundary calculations.
```

### 00:E317

Advance the horizontal command.

```asm
; Source    M   X   Instruction       Interpretation
00:E317  16   8   SEP #$20          ; Switch to byte fields.
00:E319   8   8   DEC $31           ; Predecrement horizontal duration, wrapping modulo 256.
00:E31B   8   8   BEQ $00:E341      ; Expiration wins over any phase change.
00:E31D   8   8   DEC $38
00:E31F   8   8   BNE $00:E32B      ; A nonzero phase countdown holds the current phase.
00:E321   8   8   LDA $3C
00:E323   8   8   EOR #$80
00:E325   8   8   STA $3C           ; Toggle bit 7 only when the countdown reaches zero.
00:E327   8   8   LDA $36
00:E329   8   8   STA $38           ; Reload the interval.
00:E32B   8   8   LDA $3C
00:E32D   8   8   BMI $00:E345      ; Negative phase suppresses the addition.
00:E32F   8   8   LDA $3A
00:E331   8   8   STA $0000
00:E334   8   8   STZ $0001         ; Clear the high byte of the scratch word, keeping amplitude unsigned.
00:E337   8   8   REP #$21          ; Select word A and clear carry.
00:E339  16   8   LDA $05
00:E33B  16   8   ADC $0000
00:E33E  16   8   STA $05           ; Write horizontal scroll plus amplitude, modulo 65536.
00:E340  16   8   RTS
```

### 00:E341

Expire horizontal duration or skip its zero-offset phase.

```asm
; Source    M   X   Instruction       Interpretation
00:E341   8   8   LDA #$01
00:E343   8   8   TRB $30           ; Clear only bit 0 on expiration.
00:E345   8   8   REP #$20          ; A suppressed phase joins here without clearing the flag. Return to word A.
00:E347  16   8   RTS
```

### 00:E348

Advance vertical duration, then its phase timer, then the scroll.

```asm
; Source    M   X   Instruction       Interpretation
00:E348  16   8   SEP #$20          ; The dispatcher supplied word A. Use bytes for duration, phase and amplitude.
00:E34A   8   8   DEC $32           ; Decrement duration first, including unsigned wrap from zero to $FF.
00:E34C   8   8   BEQ $00:E372      ; At zero, skip both the countdown and the amplitude write.
00:E34E   8   8   DEC $39           ; Decrement the current phase interval with the same byte arithmetic.
00:E350   8   8   BNE $00:E35C      ; Remain in the previous phase until this count becomes zero.
00:E352   8   8   LDA $3D
00:E354   8   8   EOR #$80
00:E356   8   8   STA $3D           ; Flip bit 7. Starting from zero with period one suppresses the first increment.
00:E358   8   8   LDA $37
00:E35A   8   8   STA $39           ; Reload the interval from the original Y argument.
00:E35C   8   8   LDA $3D
00:E35E   8   8   BMI $00:E376      ; A set sign bit bypasses the addition without disabling the command.
00:E360   8   8   LDA $3B
00:E362   8   8   STA $0000         ; Write the amplitude to the low byte of scratch.
00:E365   8   8   STZ $0001         ; Zero extension means $FF adds 255, never minus one.
00:E368   8   8   REP #$21          ; Clear carry and use a 16-bit accumulator.
00:E36A  16   8   LDA $08
00:E36C  16   8   ADC $0000
00:E36F  16   8   STA $08           ; Add pixels to the current integer scroll. This helper never subtracts the previous offset.
00:E371  16   8   RTS
```

### 00:E372

Disable only the expired vertical axis.

```asm
; Source    M   X   Instruction       Interpretation
00:E372   8   8   LDA #$02
00:E374   8   8   TRB $30           ; TRB clears bit 1, preserving bit 0 and the other flags.
00:E376   8   8   REP #$20          ; The suppressed phase also restores word A here.
00:E378  16   8   RTS
```

### 01:B1EE

A separate periodic requester uses the parameterized vertical command.

```asm
; Source    M   X   Instruction       Interpretation
01:B1EE   8   8   LDA $39
01:B1F0   8   8   AND #$07          ; Sample the low three bits of the actor byte before incrementing.
01:B1F2   8   8   BNE $01:B1FE      ; If any bit is set, skip the call but still increment.
01:B1F4   8   8   LDA #$06
01:B1F6   8   8   LDX #$03
01:B1F8   8   8   LDY #$01
01:B1FA   8   8   JSL $04D5A2       ; On every eighth visit starting at zero, request duration six, amplitude three, period one.
01:B1FE   8   8   INC $39           ; Increment the caller counter regardless of the branch.
01:B200   8   8   RTL
```

### 03:CB5D

Distinguish the actor delay from the horizontal command duration.

```asm
; Source    M   X   Instruction       Interpretation
03:CB5D   8   8   LDA $2B
03:CB5F   8   8   BIT #$03
03:CB61   8   8   BEQ $03:CB7C      ; Both lateral-contact bits clear skip the shake request.
03:CB63   8   8   LDA #$04
03:CB65   8   8   STA $03           ; Advance to substate four.
03:CB67   8   8   LDA #$3C
03:CB69   8   8   STA $39           ; Load the actor timer with 60. This is separate from the 40 camera updates requested next.
```

### 03:CB6B

Horizontal comparison at the Buffalo wall impact.

```asm
; Source    M   X   Instruction       Interpretation
03:CB6B   8   8   LDA #$28          ; The adjacent byte immediates give duration 40, amplitude 2 and period 1.
03:CB6D   8   8   LDX #$02
03:CB6F   8   8   LDY #$01
03:CB71   8   8   JSL $04D580       ; Select the horizontal writer, leaving vertical duration unchanged.
```

### 04:D580

Start or replace a horizontal shake.

```asm
; Source    M   X   Instruction       Interpretation
04:D580   8   8   PHP
04:D581   8   8   SEP #$30          ; Set eight-bit accumulator and indexes for all parameter stores.
04:D583   8   8   STA $1E89         ; A supplies horizontal duration in camera updates.
04:D586   8   8   STX $1E92         ; X supplies an unsigned pixel increment.
04:D589   8   8   STY $1E8E         ; Y supplies both the reload period and the initial countdown.
04:D58C   8   8   STY $1E90
04:D58F   8   8   STZ $1E94         ; Reset phase on every request, including a replacement.
04:D592   8   8   LDA #$01
04:D594   8   8   TSB $1E88         ; Set bit 0 and leave any vertical shake enabled.
04:D597   8   8   PLP               ; Restore the caller status before returning.
```

### 04:D598

Return after arming the horizontal axis.

```asm
; Source    M   X   Instruction       Interpretation
04:D598   8   8   RTL               ; PLP restored the original widths. The cited callers use byte arguments.
```

### 04:D599

Select a fixed vertical amplitude and period while retaining the requested duration.

```asm
; Source    M   X   Instruction       Interpretation
04:D599   8   8   PHP
04:D59A   8   8   SEP #$30          ; Restrict registers to byte width.
04:D59C   8   8   LDX #$03          ; Replace any supplied X with three.
04:D59E   8   8   LDY #$01          ; Replace any supplied Y with one.
04:D5A0   8   8   BRA $04:D5A5      ; Enter the shared store sequence after its PHP and SEP. Only one saved status is on the stack.
```

### 04:D5A2

Start or replace the vertical shake with supplied parameters.

```asm
; Source    M   X   Instruction       Interpretation
04:D5A2   8   8   PHP
04:D5A3   8   8   SEP #$30          ; Explicit byte widths make each write independent of the adjacent field.
04:D5A5   8   8   STA $1E8A         ; Store duration without checking for zero or comparing with the old duration.
04:D5A8   8   8   STX $1E93         ; Capture unsigned vertical amplitude from X.
04:D5AB   8   8   STY $1E8F         ; Store Y as the phase reload interval.
04:D5AE   8   8   STY $1E91         ; Seed the countdown with that same interval.
04:D5B1   8   8   STZ $1E95         ; Force phase zero even if the previous shake was active.
04:D5B4   8   8   LDA #$02
04:D5B6   8   8   TSB $1E88         ; Set bit 1 only, preserving horizontal activity.
04:D5B9   8   8   PLP               ; Both vertical entries restore processor status here.
```

### 04:D5BA

Return from either vertical entry.

```asm
; Source    M   X   Instruction       Interpretation
04:D5BA   8   8   RTL               ; Restoring status does not restore argument register values.
```

### 05:910B

A caller supplies X = 2 but selects the fixed-amplitude entry.

```asm
; Source    M   X   Instruction       Interpretation
05:910B  16   8   SEP #$20          ; Switch from word to byte A. The adjacent X and Y loads each have one operand byte.
05:910D   8   8   LDA #$1E
05:910F   8   8   LDX #$02          ; The apparent two-pixel argument will be replaced.
05:9111   8   8   LDY #$01
05:9113   8   8   JSL $04D599       ; The effective request is 30 camera updates, three pixels and period one.
```

### 05:9C93

A second caller uses the same fixed entry.

```asm
; Source    M   X   Instruction       Interpretation
05:9C93   8   8   LDA #$14          ; Request duration 20.
05:9C95   8   8   LDX #$02          ; X = 2 is again superseded.
05:9C97   8   8   LDY #$01
05:9C99   8   8   JSL $04D599       ; The branch inside $04:D599 forces amplitude three and period one.
```

### 08:9E28

Observe horizontal activity at an embedded ice contact.

```asm
; Source    M   X   Instruction       Interpretation
08:9E28   8   8   REP #$10          ; Use a word index for the owner object address.
08:9E2A   8  16   LDX $38
08:9E2C   8  16   JSL $04CC5C       ; Check overlap with that object.
08:9E30   8  16   SEP #$10          ; Return to byte indexes.
08:9E32   8   8   BCS $08:9E3C      ; Overlap already selects the break path.
08:9E34   8   8   LDA $1E89         ; Otherwise test horizontal duration directly. A nonzero vertical timer is insufficient.
08:9E37   8   8   BNE $08:9E3C      ; Nonzero duration branches even on a phase with no visible X increment.
08:9E39   8   8   JMP $9D9C         ; Resume ordinary processing if neither condition applies.
```

### 08:9E3C

Enter the common break path.

```asm
; Source    M   X   Instruction       Interpretation
08:9E3C   8   8   LDA #$04
08:9E3E   8   8   STA $01           ; Select mode four.
08:9E40   8   8   STZ $02           ; Start its substate at zero.
```

### 13:EF3D

Require floor contact before requesting the landing shake.

```asm
; Source    M   X   Instruction       Interpretation
13:EF3D   8   8   LDA $2B
13:EF3F   8   8   BIT #$04          ; Test bit 2 of the collision flags after the movement and collision calls.
13:EF41   8   8   BEQ $13:EF59      ; Skip the command while no floor is reported.
```

### 13:EF43

Volt Catfish landing request.

```asm
; Source    M   X   Instruction       Interpretation
13:EF43   8   8   LDA #$0A          ; Request 10 camera updates with X = 1 pixel and Y = 1 update. Consecutive immediate loads require eight-bit registers.
13:EF45   8   8   LDX #$01
13:EF47   8   8   LDY #$01
13:EF49   8   8   JSL $04D5A2       ; Select the parameterized vertical entry.
```

### 13:EFB3

Keep the pulse group counter in the boss object.

```asm
; Source    M   X   Instruction       Interpretation
13:EFB3   8   8   LDA #$0C
13:EFB5   8   8   STA $03           ; Enter substate $0C.
13:EFB7   8   8   LDA #$08
13:EFB9   8   8   STA $3A           ; Initialize eight groups.
13:EFBB   8   8   LDA #$28
13:EFBD   8   8   STA $39           ; Set local timer 40 independently of camera duration.
```

### 13:EFBF

First pulse group.

```asm
; Source    M   X   Instruction       Interpretation
13:EFBF   8   8   LDA #$28          ; Use duration 40, amplitude 3 and period 1.
13:EFC1   8   8   LDX #$03
13:EFC3   8   8   LDY #$01
13:EFC5   8   8   JSL $04D5A2       ; Replace any earlier vertical command and reset its phase.
```

### 13:EFDD

Exclude the last group boundary from shake rearming.

```asm
; Source    M   X   Instruction       Interpretation
13:EFDD   8   8   LDA #$28
13:EFDF   8   8   STA $39           ; Reload the local timer before testing the remaining group count.
13:EFE1   8   8   DEC $3A           ; Decrement the actor counter first.
13:EFE3   8   8   BEQ $13:EFFC      ; If it reaches zero, skip the next shake request.
```

### 13:EFE5

Subsequent group boundary.

```asm
; Source    M   X   Instruction       Interpretation
13:EFE5   8   8   LDA #$28          ; Reload the same 40, 3, 1 parameters.
13:EFE7   8   8   LDX #$03
13:EFE9   8   8   LDY #$01
13:EFEB   8   8   JSL $04D5A2       ; This repeats initialization instead of extending the previous timer.
```

### 39:980B

Another caller explicitly checks horizontal duration before arming.

```asm
; Source    M   X   Instruction       Interpretation
39:980B   8   8   LDA $1E89         ; Read $1E89, without consulting the phase or vertical timer.
39:980E   8   8   BNE $39:981A      ; Any nonzero horizontal duration skips the request.
39:9810   8   8   LDX #$01
39:9812   8   8   LDA #$10
39:9814   8   8   LDY #$01
39:9816   8   8   JSL $04D580       ; Request 16 updates at one pixel with period one. The guard is caller policy.
```

### 3C:A210

Use a horizontal countdown to coordinate a player wait.

```asm
; Source    M   X   Instruction       Interpretation
3C:A210   8   8   JSR $A884         ; Call a local actor helper that tracks a wait request with one byte.
```

### 3C:A884

Hold an existing wait while the horizontal timer is active.

```asm
; Source    M   X   Instruction       Interpretation
3C:A884   8   8   LDA $3C
3C:A886   8   8   BEQ $3C:A894      ; No local latch branches to the entry predicate.
3C:A888   8   8   LDA $1E89
3C:A88B   8   8   BNE $3C:A8A9      ; A nonzero horizontal duration leaves the latch alone.
3C:A88D   8   8   STZ $3C           ; Clear the latch before asking for release.
3C:A88F   8   8   JSL $04D1EF       ; Call the conditional player wait release. It can return without changing the pending action.
3C:A893   8   8   RTS
```

### 3C:A894

Admit a new wait request only for player action $12.

```asm
; Source    M   X   Instruction       Interpretation
3C:A894   8   8   LDA $1E89
3C:A897   8   8   BEQ $3C:A8A9      ; No horizontal duration means no new request.
3C:A899   8   8   LDA $09DA
3C:A89C   8   8   CMP #$12
3C:A89E   8   8   BNE $3C:A8A9      ; Only action $12 goes through.
3C:A8A0   8   8   LDA #$01
3C:A8A2   8   8   STA $3C           ; Set the local latch before calling the player helper.
3C:A8A4   8   8   JSL $04D1CA       ; Request player wait. A set latch alone cannot prove that action $1E was entered.
3C:A8A8   8   8   RTS
```

### 3C:A8A9

Finish without changing the wait latch.

```asm
; Source    M   X   Instruction       Interpretation
3C:A8A9   8   8   RTS               ; All ineligible cases return to the actor.
```

## Sources

- `docs/bosses/review/volt-catfish/Timing.md`
- `XSharp.Bosses.X3/Controllers/VoltCatfishControl.cs`
- `XSharp.Bosses.X3/VoltCatfish.cs`
- `docs/bosses/review/X3-BlizzardBuffalo-details.md`
- `XSharp.Bosses.X3/BlizzardBuffalo.cs`
- `XSharpShared/Engine/Levels/SteppedShakeControl.cs`
- `docs/parity/native-code/x3/x3-camera-scroll.md`
- `docs/parity/native-code/x3/x3-volt-catfish.md`
- `XSharp.Tests/CameraShakeSourceTests.cs`

## Open questions

- The CPU traces are static. Neither camera scheduling during gameplay nor resulting visible offsets have been measured here. A skipped camera site is not proof that no other camera pass ran.
- SteppedShakeControl.Advance matches the decrement order for ordinary nonzero requests. Begin rejects period zero and treats zero duration as inactive. Native byte arithmetic instead permits wrap. The cited callers supply positive values.
- VoltCatfish and BlizzardBuffalo advance separate host clocks from their actor updates. CameraShakeSourceTests checks a rendering transform without changing Camera.Origin. The native code writes integer scroll before updating limits. Shared-axis replacement across actors and the consequences for camera boundaries remain unverified.
- The bank $3C actor is identified by code location only. Whether its conditional player request succeeds and when the player consumes it depend on separate player logic.
