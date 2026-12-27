# X3 — REX-2000, the fixed actor timer and the two window attempts

$03:B0DC (headerless file offset $01B0DC). Stage $0A event 45, main actor $51. At $3C:CAE1 (file $1E4AE1) the ordinary handoff selects fixed mode $0C. D=$0CC8, DBR=$06 and byte registers on entry. The first fixed visit restricts the later enemy scan. The owner writes $0708 as a word and then replaces only its low byte with $3C. The resulting 1852-count timer and the linked body have independent release conditions.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Fixed actor D=$0CC8 | +$00 | 1 | The $FF header survives both scan types. Final release clears the first byte only. | `03:B20F` |
| Fixed actor D=$0CC8 | +$01 | 1 | Mode $0C selects this table. | `03:A822` |
| Fixed actor D=$0CC8 | +$02 | 1 | Even substeps, advanced twice before each window attempt. Expiry alone leaves $0C selected. | `03:B0DC`, `03:B12D`, `03:B148`, `03:B165`, `03:B19F`, `03:B1EE` |
| Fixed actor D=$0CC8 | +$05 | 2 | Integer X from camera left plus 192. After crossing the right side this becomes 3000 with the old fraction, then supplies the player target minus 48. | `03:B107`, `03:B182`, `03:B1B8`, `03:B1D5` |
| Fixed actor D=$0CC8 | +$08 | 2 | Integer Y from current camera top before the shared descent. | `03:B10C` |
| Fixed actor D=$0CC8 | +$0C | 2 | Low WRAM body slot, $0D18 in the controlled event. Test only the linked low header byte. No ID or generation check. | `03:B198`, `03:B19A` |
| Fixed actor D=$0CC8 | +$0E | 1 | Previous eligibility. Zero after horizontal integration causes release without a second placement test. | `03:B15E` |
| Fixed actor D=$0CC8 | +$0F | 1 | Negative animation marker consumed at the landing. | `03:B126` |
| Fixed actor D=$0CC8 | +$11 | 1 | Orientation bit 6. Clear during landing, set during rightward departure, clear during the countdown. | `03:B124`, `03:B146`, `03:B17B` |
| Fixed actor D=$0CC8 | +$1A | 2 | Horizontal velocity $0178. The first movement is in the same visit as its initialization. | `03:B14E`, `03:B152` |
| Fixed actor D=$0CC8 | +$3C | 2 | Inactive during both the approach and first window. Replace low byte only on opening. Decrement the whole word until zero, then keep testing the body. | `03:B111`, `03:B13D`, `03:B187`, `03:B18B` |
| Fixed actor D=$0CC8 | +$43 | 1 | Pose selector $50 restored on either release by $03:BAD1. | `03:B139` |
| WRAM | $09DA | 2 | Player action $66 and exact substep 8. Any other action retries the target. Other substeps wait without retry. | `03:B1CC`, `03:B1E4` |
| WRAM | $1E5D | 2 | Current camera left at fixed initialization. | `03:B100` |
| WRAM | $1E60 | 2 | Current camera top at fixed initialization. | `03:B109` |
| WRAM | $1F27 | 1 | Restrict ordinary actors starting with this same pass. Exit writes zero irrespective of the prior value. | `03:B0FB`, `03:B176` |
| WRAM | $1F45 | 2 | Two word increments, with low-byte decrements at the first and final departures. | `03:B116`, `03:B16F`, `03:B1C2`, `03:B211` |
| WRAM | $1F4F | 2 | Increment as word in this setup, decrement low byte at end of the first restriction. Player and window services have independent updates. | `03:B113`, `03:B16C` |
| WRAM | $1F5F | 1 | Write 2 on word expiry and again if the body is inactive. The latter path also calls the bit 6 setter before the player action request. | `03:B193`, `03:B1A5`, `03:B1A8` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:A833` | `DC B0` | `03` | `03:B0DC` | `03:A824` | Mode $0C from $3C:CADF. |
| `03:B0E1` | `FB B0` | `03` | `03:B0FB` | `03:B0DE` | Reserve the early scan and initialize. |
| `03:B0E3` | `68 B0` | `03` | `03:B068` | `03:B0DE` | Shared fall and floor probe. |
| `03:B0E5` | `22 B1` | `03` | `03:B122` | `03:B0DE` | Landing marker and first window. |
| `03:B0E7` | `D1 BA` | `03` | `03:BAD1` | `03:B0DE` | First release. |
| `03:B0E9` | `44 B1` | `03` | `03:B144` | `03:B0DE` | Set horizontal velocity and move now. |
| `03:B0EB` | `5A B1` | `03` | `03:B15A` | `03:B0DE` | Continue until the visibility test fails. |
| `03:B0ED` | `85 B1` | `03` | `03:B185` | `03:B0DE` | Clock the word and check the parent. |
| `03:B0EF` | `CC B1` | `03` | `03:B1CC` | `03:B0DE` | Wait for player action $66 step 8. |
| `03:B0F1` | `D1 BA` | `03` | `03:BAD1` | `03:B0DE` | Second release. |
| `03:B0F3` | `FD B1` | `03` | `03:B1FD` | `03:B0DE` | Shared departure setup in x3-shared-03b23b. |
| `03:B0F5` | `CF A9` | `03` | `03:A9CF` | `03:B0DE` | Wait for the launch marker. |
| `03:B0F7` | `EE A9` | `03` | `03:A9EE` | `03:B0DE` | Rise and check prior visibility. |
| `03:B0F9` | `0F B2` | `03` | `03:B20F` | `03:B0DE` | Final release. |
| `03:B11A` | `37 BB` | `03` | `03:BB37` | `03:B119` | Group $4A and descriptor $D6A8. This helper restores byte widths. |
| `03:B11D` | `A9 BA` | `03` | `03:BAA9` | `03:B11C` | Enter the second half of $03:BA9D. Only the $50/$D0 request and shared setup run. |
| `03:B120` | `51 AF` | `03` | `03:AF51` | `03:B11F` | Normalize M16 at $03:AF51. Start with velocity $F55A and selector $7D. |
| `03:B12B` | `11 BB` | `03` | `03:BB11` | `03:B12A` | While clear, advance the current pose. |
| `03:B134` | `B1 FC 02` | encoded | `02:FCB1` | `03:B133` | Request selector $48 once. No child pointer retained. |
| `03:B142` | `04 BB` | `03` | `03:BB04` | `03:B141` | Choose $87. On the next pass the shared busy loop checks $1F3F. |
| `03:B157` | `04 BB 03` | encoded | `03:BB04` | `03:B156` | JSL returns after the first placement test, so this visit also reaches $03:B15A. |
| `03:B15B` | `F3 D7 02` | encoded | `02:D7F3` | `03:B15A` | Add signed 8.8 X velocity. |
| `03:B163` | `11 BB` | `03` | `03:BB11` | `03:B162` | While nonzero, advance and publish eligibility for the following pass. |
| `03:B16A` | `88 BB` | `03` | `03:BB88` | `03:B169` | Optional player palette refresh through $03:BB88. |
| `03:B173` | `EF D1 04` | encoded | `04:D1EF` | `03:B172` | Request player release under the existing action and lock gates. |
| `03:B1A9` | `BF D4 04` | encoded | `04:D4BF` | `03:B1A8` | Clear selected secondary slots. $04:D541 also sets $1F5F bit 6 and this path returns in byte widths. |
| `03:B1AF` | `67 B9 04` | encoded | `04:B967` | `03:B1AE` | Install selector $50. |
| `03:B1B3` | `A2 BC 04` | encoded | `04:BCA2` | `03:B1B2` | Issue the transfer update before requesting movement. |
| `03:B1BF` | `4B D2 04` | encoded | `04:D24B` | `03:B1BE` | Player request service returns the incoming widths through PLP. The ordinary case writes $E6 and $0A88. |
| `03:B1C8` | `36 D6 02` | encoded | `02:D636` | `03:B1C7` | Refresh fixed eligibility. |
| `03:B1DC` | `4B D2 04` | encoded | `04:D24B` | `03:B1DB` | Repeat the same movement target, including the counters in the player service when permitted. |
| `03:B1E0` | `11 BB` | `03` | `03:BB11` | `03:B1DF` | Advance the fixed pose and normalize widths. |
| `03:B1EC` | `11 BB` | `03` | `03:BB11` | `03:B1EB` | No second dialogue while +$03 differs from eight. |
| `03:B1F5` | `B1 FC 02` | encoded | `02:FCB1` | `03:B1F4` | Request selector $49. No retry on failure. |
| `03:B1FB` | `04 BB` | `03` | `03:BB04` | `03:B1FA` | Same pose and shared release as the first window. |
| `03:B215` | `88 BB` | `03` | `03:BB88` | `03:B214` | Repeat the optional palette lookup. |
| `03:B218` | `69 D1 04` | encoded | `04:D169` | `03:B217` | Use the player release service. The default path posts $80, decrements $1F4F and clears $1F1D. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:A822

Fixed ID one dispatch, reused for the $0C table binding.

```asm
; Source    M   X   Instruction       Interpretation
03:A822   8   8   LDX $01           ; Load a byte offset. The active header remains $FF during the restricted scan.
03:A824   8   8   JMP ($A827,X)     ; Table and targets in bank $03.
```

### 03:B0DC

Offset into thirteen word entries.

```asm
; Source    M   X   Instruction       Interpretation
03:B0DC   8   8   LDX $02           ; +$02 is cleared at admission and normally advances by two.
03:B0DE   8   8   JMP ($B0E1,X)     ; No range check. Shared movement at $03:B068 is listed in x3-shared-03afd5.
```

### 03:B0FB

First fixed pass after admission. The three increments have two widths.

```asm
; Source    M   X   Instruction       Interpretation
03:B0FB   8   8   INC $1F27         ; Byte INC before REP. The enemy gate at $00:D9CB sees this new value in the same scene pass.
03:B0FE   8   8   REP #$20
03:B100  16   8   LDA $1E5D         ; Integer X is camera left plus 192.
03:B103  16   8   CLC
03:B104  16   8   ADC #$00C0
03:B107  16   8   STA $05
03:B109  16   8   LDA $1E60         ; Integer Y is the camera top.
03:B10C  16   8   STA $08
03:B10E  16   8   LDA #$0708
03:B111  16   8   STA $3C           ; Write both bytes at +$3C. The value 1800 is replaced before the first decrement.
03:B113  16   8   INC $1F4F         ; Still M16. A carry from $1F4F increments $1F50.
03:B116  16   8   INC $1F45         ; Still M16. A carry from $1F45 increments $1F46.
03:B119  16   8   JSR $BB37         ; Group $4A and descriptor $D6A8. This helper restores byte widths.
03:B11C  16   8   JSR $BAA9         ; Enter the second half of $03:BA9D. Only the $50/$D0 request and shared setup run.
03:B11F  16   8   JMP $AF51         ; Normalize M16 at $03:AF51. Start with velocity $F55A and selector $7D.
```

### 03:B122

Landing wait with orientation cleared.

```asm
; Source    M   X   Instruction       Interpretation
03:B122   8   8   LDA #$40
03:B124   8   8   TRB $11           ; Clear bit 6 only. This is the opposite of the stage 00 mode $0A landing.
03:B126   8   8   LDA $0F           ; Consume bit 7 of the prior marker.
03:B128   8   8   BMI $03:B12D
03:B12A   8   8   JMP $BB11         ; While clear, advance the current pose.
```

### 03:B12D

Advance before attempting the first dialogue window.

```asm
; Source    M   X   Instruction       Interpretation
03:B12D   8   8   INC $02           ; Offset 4 becomes 6 regardless of capacity.
03:B12F   8   8   INC $02
03:B131   8   8   LDA #$48
03:B133   8   8   JSL $02FCB1       ; Request selector $48 once. No child pointer retained.
03:B137   8   8   LDA #$50
03:B139   8   8   STA $43           ; Restore selector $50 on each release.
03:B13B   8   8   LDA #$3C
03:B13D   8   8   STA $3C           ; M8. Store $3C over $08 and preserve $07 at +$3D, yielding $073C.
03:B13F   8   8   LDA #$87
03:B141   8   8   JMP $BB04         ; Choose $87. On the next pass the shared busy loop checks $1F3F.
```

### 03:B144

Begin horizontal departure in the opposite direction.

```asm
; Source    M   X   Instruction       Interpretation
03:B144   8   8   LDA #$40
03:B146   8   8   TSB $11           ; Set orientation bit 6.
03:B148   8   8   INC $02           ; Step 8 becomes $0A.
03:B14A   8   8   INC $02
03:B14C   8   8   LDA #$78
03:B14E   8   8   STA $1A           ; Write low byte $78, then high byte 1. Velocity is 376 subpixels per pass.
03:B150   8   8   LDA #$01
03:B152   8   8   STA $1B
03:B154   8   8   LDA #$5C
03:B156   8   8   JSL $03BB04       ; JSL returns after the first placement test, so this visit also reaches $03:B15A.
```

### 03:B15A

Move and sample the visibility byte already present.

```asm
; Source    M   X   Instruction       Interpretation
03:B15A   8   8   JSL $02D7F3       ; Add signed 8.8 X velocity.
03:B15E   8   8   LDA $0E           ; No fresh visibility call between motion and the test. At step 8 this reads the result of the preceding JSL.
03:B160   8   8   BEQ $03:B165
03:B162   8   8   JMP $BB11         ; While nonzero, advance and publish eligibility for the following pass.
```

### 03:B165

Zero eligibility releases the restricted scan and installs a new integer X.

```asm
; Source    M   X   Instruction       Interpretation
03:B165   8   8   INC $02           ; Advance to step $0C.
03:B167   8   8   INC $02
03:B169   8   8   JSR $BB88         ; Optional player palette refresh through $03:BB88.
03:B16C   8   8   DEC $1F4F         ; Byte decrements. No borrow into $1F50 or $1F46.
03:B16F   8   8   DEC $1F45
03:B172   8   8   JSL $04D1EF       ; Request player release under the existing action and lock gates.
03:B176   8   8   STZ $1F27         ; Clear the restriction entirely. The ordinary enemy scan can run later in this pass.
03:B179   8   8   LDA #$40
03:B17B   8   8   TRB $11           ; Clear orientation bit 6.
03:B17D   8   8   REP #$20
03:B17F  16   8   LDA #$0BB8
03:B182  16   8   STA $05           ; Replace integer X with 3000. Preserve the fraction last integrated.
03:B184  16   8   RTL               ; Return with M16. The fixed scan restores byte widths before returning.
```

### 03:B185

Only step $0C decrements the shared word.

```asm
; Source    M   X   Instruction       Interpretation
03:B185   8   8   REP #$30
03:B187  16  16   LDA $3C           ; M16/X16. Test all sixteen bits.
03:B189  16  16   BEQ $03:B196      ; A starting zero stays zero and still checks the link.
03:B18B  16  16   DEC $3C           ; Decrement before reading the body.
03:B18D  16  16   BNE $03:B196      ; Only the transition from one to zero emits this signal.
03:B18F  16  16   SEP #$20
03:B191   8  16   LDA #$02
03:B193   8  16   STA $1F5F         ; M8. Replace all of $1F5F with 2. This store alone does not change the step.
```

### 03:B196

Poll a linked low-WRAM header even on the expiry pass.

```asm
; Source    M   X   Instruction       Interpretation
03:B196  16  16   SEP #$20          ; Force byte A while keeping X16 on all incoming edges.
03:B198   8  16   LDX $0C           ; Pointer at +$0C was written from the body direct page at $3C:CAE8.
03:B19A   8  16   LDA $0000,X       ; Only the first header byte at DBR:X matters. A nonzero type or processor byte at +1 cannot keep this link alive.
03:B19D   8  16   BNE $03:B1CB      ; While active, return before the presentation tail.
03:B19F   8  16   INC $02           ; No linked body. Advance to step $0E without waiting for the timer.
03:B1A1   8  16   INC $02
03:B1A3   8  16   LDA #$02
03:B1A5   8  16   STA $1F5F         ; Can repeat the value 2 on the same pass as expiry.
03:B1A8   8  16   JSL $04D4BF       ; Clear selected secondary slots. $04:D541 also sets $1F5F bit 6 and this path returns in byte widths.
03:B1AC   8  16   LDA #$50
03:B1AE   8  16   JSL $04B967       ; Install selector $50.
03:B1B2   8  16   JSL $04BCA2       ; Issue the transfer update before requesting movement.
```

### 03:B1B6

First request to move X to a position relative to the fixed actor.

```asm
; Source    M   X   Instruction       Interpretation
03:B1B6   8   8   REP #$20
03:B1B8  16   8   LDA $05
03:B1BA  16   8   CLC
03:B1BB  16   8   ADC #$FFD0        ; X minus 48 as a word. The test targets 2952.
03:B1BE  16   8   JSL $04D24B       ; Player request service returns the incoming widths through PLP. The ordinary case writes $E6 and $0A88.
03:B1C2  16   8   INC $1F45         ; Word increment across $1F45 and $1F46 even when the request is inhibited.
03:B1C5  16   8   SEP #$20
03:B1C7   8   8   JML $02D636       ; Refresh fixed eligibility.
```

### 03:B1CB

Return while the body is still active.

```asm
; Source    M   X   Instruction       Interpretation
03:B1CB   8  16   RTL               ; M8/X16 until the fixed scan normalizes P.
```

### 03:B1CC

Reissue while the low player action differs from $66.

```asm
; Source    M   X   Instruction       Interpretation
03:B1CC   8   8   LDA $09DA
03:B1CF   8   8   CMP #$66          ; A queued request alone cannot satisfy the condition.
03:B1D1   8   8   BEQ $03:B1E2
03:B1D3   8   8   REP #$20
03:B1D5  16   8   LDA $05
03:B1D7  16   8   CLC
03:B1D8  16   8   ADC #$FFD0
03:B1DB  16   8   JSL $04D24B       ; Repeat the same movement target, including the counters in the player service when permitted.
03:B1DF  16   8   JMP $BB11         ; Advance the fixed pose and normalize widths.
```

### 03:B1E2

Wait for exact player substate 8.

```asm
; Source    M   X   Instruction       Interpretation
03:B1E2   8   8   SEP #$20
03:B1E4   8   8   LDA $09DB         ; The correct action suppresses reissue even before arrival.
03:B1E7   8   8   CMP #$08
03:B1E9   8   8   BEQ $03:B1EE
03:B1EB   8   8   JMP $BB11         ; No second dialogue while +$03 differs from eight.
```

### 03:B1EE

Second window attempt.

```asm
; Source    M   X   Instruction       Interpretation
03:B1EE   8   8   INC $02           ; Enter step $10 before checking capacity.
03:B1F0   8   8   INC $02
03:B1F2   8   8   LDA #$49
03:B1F4   8   8   JSL $02FCB1       ; Request selector $49. No retry on failure.
03:B1F8   8   8   LDA #$87
03:B1FA   8   8   JMP $BB04         ; Same pose and shared release as the first window.
```

### 03:B20F

Final cleanup after the upward visibility test.

```asm
; Source    M   X   Instruction       Interpretation
03:B20F   8   8   STZ $00           ; Clear the active byte only.
03:B211   8   8   DEC $1F45         ; Byte decrement at release.
03:B214   8   8   JSR $BB88         ; Repeat the optional palette lookup.
03:B217   8   8   JSL $04D169       ; Use the player release service. The default path posts $80, decrements $1F4F and clears $1F1D.
03:B21B   8   8   RTL
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-actor-51.md`
- `docs/parity/native-code/x3/x3-actor-3e.md`
- `docs/parity/native-code/x3/x3-shared-03bb11.md`
- `docs/parity/native-code/x3/x3-shared-03ba9d.md`
- `docs/parity/native-code/x3/x3-shared-03aef9.md`
- `docs/parity/native-code/x3/x3-shared-03b23b.md`
- `docs/parity/native-code/x3/x3-shared-04dcc5.md`
- `docs/parity/native-code/x3/x3-pool-f527-2a.md`
- `docs/parity/native-code/x3/x3-service-04c0f7.md`
- `tools/parity/test_x3_rex_events.py`
- `tools/parity/test_x3_bank03_successors.py`
- `XSharp.Bosses.X3/Module.cs`
- `XSharp.Enemies.X3/Roster.cs`
- `XSharp.LevelSandbox/Assets/Levels/X3/10.xlevel`

## Open questions

- Regression. test_x3_rex_window.py starts from the event admission and original t108 handoff of test_x3_rex_events.py. Supply the foreground from stage $0A, player at (2576,671) with action $1E step 4, initial camera limits 2304..2656 and top 512. Preserve request $9E and run $00:D957 from t109. Set camera left to min(2656,2432+t) before each actor pass, $1FB2=1 and no gameplay inputs. The task control grants held bit 7 to the text worker. Output queues drain under the same assumptions as test_x3_bank03_successors.py. No full stage controller, hardware timing, external collisions or display.
- On t109 the early fixed scan sets $1F27 before player processing and the ordinary scan switches to $00:DCE2. The three $3E timers stay at 192. The fixed actor first reaches (2733,679) on t125, accepts the prior negative marker on t133 and changes the timer from 1800 to 1852. Both window requests advance before checking small-slot availability. Synthetic full pools followed by one free slot show neither attempt retries. No busy flag means the shared step advances on the next visit.
- With --complete the first busy interval covers the ends of t133..435. The text task receives 163 admissions across t224..386. Step 8 starts t437 and the first horizontal motion is t438. At t582 $03:B176 releases the restriction before the body and all three timers run in that same pass. This costs 473 ordinary visits versus test_x3_rex_events.py. The three writers first publish 8 at t773 and publish 3 at t2273. There are 140 visits left on each child and one left on the fixed word after t2433.
- On t2434 $03:B193 overwrites 1 with 2. $3C:B47D switches the $3E owner to mode 4. All three children then take $3C:B4C9 before decrement and all four retire on t2435. Through t2697 the linked body remains active and the last publication remains 3, outside the forced defeat value 2. These bounded no-input conditions do not establish a permanent stall or an outcome with player damage to the body.
- Control only. Starting the t2434 poll with word zero instead of one suppresses the transition. All three publish 2 at t2573. The body takes $3C:CB74 at t2574 and clears at t2695. At t2696 the missing body signals first, the four companions move to removal and the player reaches $66 step 4 with target 2952. By t2697 the player has step 6. Only this artificial fork reaches those late steps in the tested interval.
- Short controls isolate prior visibility, missing body, inhibited target requests, action/substep gates and both slot failures. Synthetic $09DA=$0866 opens the second window. Supplying its release and holding camera motion to one pixel per visit exercises final cleanup. $0A7D bit 4 blocks the player request, without blocking the word increment in the fixed actor. Simultaneous expiry and missing body cause two writes of 2 followed by the bit 6 update.
- XSharp. No dedicated $51 registration was identified in the reviewed X3 boss module and enemy roster. A future comparison must count eligible actor visits, carry the high byte across the first window and distinguish the two independent release conditions. The 2101-visit enemy-only defeat is a control with no early fixed work. No comparable managed or live gameplay trace is asserted.
