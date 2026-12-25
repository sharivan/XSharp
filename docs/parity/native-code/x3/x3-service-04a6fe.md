# X3 — Ground jump speed selection and recovery input windows

The setup at $04:A6FE always commits state $06. Idle and startup tail-call it. The sustained walk caller at $04:841C returns from setup and dispatches jump at $04:841F during the same update. In active ground dash, a failed clearance query at $04:8A75 rejoins the ordinary floor test. State $04 takes priority over the dash marker. It saves the magnitude of incoming VX and recognizes exactly $01C8 and $0198 for higher impulses. Other states choose $0178 or $0375 air speed from +$55. Landing and grounded dash recovery test fresh Jump only after decrementing their timers, so expiry takes priority. The eight X3 air-dash fixture cases share the same idle launch at step 7, preserving both coordinates at VY +1363. Step 8 advances Y by -1299 at VY +1299. These repeated samples check a single launch condition.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player direct page ($09D8) | +$02 | 1 | Even player state byte. The previous value $04 selects walk-specific handling. The shared writer replaces it with $06 on every setup path. | `04:A704`, `04:A710`, `04:A71B`, `04:A74C` |
| Player direct page ($09D8) | +$03 | 1 | Byte substate. Landing uses $00 and $02 as table offsets. Ground dash and recovery increment zero to one instead. | `04:85B8`, `04:85CA`, `04:8A29`, `04:8A2D`, `04:8B30`, `04:8B34` |
| Player direct page ($09D8) | +$1A | 2 | Signed 8.8 X velocity. Walking reads both bytes before applying the absolute-value test. The two exceptional impulse stores leave it unchanged until jump dispatch. | `04:A720`, `04:A722`, `04:A724`, `04:A727` |
| Player direct page ($09D8) | +$1C | 2 | Signed 8.8 Y velocity, positive upward. Special walking launches set it directly. Ordinary and dash launches use the motion initializer. | `04:A741`, `04:A713`, `04:A758` |
| Player direct page ($09D8) | +$1E | 1 | Unsigned downward acceleration in 1/256 pixel per update squared. Special walking impulses explicitly use $40. | `04:A747` |
| Player direct page ($09D8) | +$2F | 1 | Auxiliary latch. Set to $08 before any jump selection, cleared before entering landing. | `04:A702`, `04:A76D` |
| Player direct page ($09D8) | +$37 | 1 | High held-input byte. Either horizontal bit in mask $03 resumes walking when the fresh Jump test did not match. | `04:8602`, `04:8604`, `04:8B6C`, `04:8B6E` |
| Player direct page ($09D8) | +$3B | 1 | High fresh-input byte. Bit 7 requests Jump. Landing and grounded recovery test it after decrementing the countdown. The active dash forwards the request to the clearance gate. | `04:85F9`, `04:85FB`, `04:8B63`, `04:8B65` |
| Player direct page ($09D8) | +$4E | 1 | Predecremented input-window counter in accepted player updates. Landing seeds four and dash recovery seeds eight. Zero leaves for idle before the input test. | `04:85D1`, `04:85F0`, `04:8B3E` |
| Player direct page ($09D8) | +$4F | 1 | Walking resume counter cleared when the landing or grounded recovery window expires. | `04:85F4`, `04:8B5E` |
| Player direct page ($09D8) | +$52 | 1 | Ground dash movement timer. Seeded to $20. Decrement follows the horizontal step and a negative result ends the active dash. | `04:8AA4`, `04:8AA6` |
| Player direct page ($09D8) | +$55 | 1 | Dash marker, separate from the movement timer. Ground dash writes $10. Non-walk jumps test the whole byte against zero. Walk and landing requests clear it. | `04:8A4B`, `04:A70A`, `04:A70C`, `04:A6F7`, `04:A769` |
| Player direct page ($09D8) | +$5C | 2 | Nonnegative 8.8 air-speed reference. The ordinary reset helper writes $0178. Walking keeps the incoming magnitude. A marked non-walk launch writes $0375 even after the grounded recovery reset. | `04:85CC`, `04:8B36`, `04:A716`, `04:A728`, `04:A754` |
| Player direct page ($09D8) | +$5E | 1 | Accumulated contact flags. On the supported dash path, facing selects side mask $01 or $02 before movement. | `04:8A95` |
| Player direct page ($09D8) | +$C2 | 1 | Landing sets bit 0 without clearing other bits. The X3 enhanced-boots admission gate at $04:A987 can test and clear the same bit. | `04:85C3` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:85BD` | `C1 85` | `04` | `04:85C1` | `04:85BA` | State $0A entry at substate $00. Word at the base of the landing table. |
| `04:85BF` | `E1 85` | `04` | `04:85E1` | `04:85BA` | State $0A continuation at substate $02. Skip the timer reload. |
| `04:85CD` | `05 B9` | `04` | `04:B905` | `04:85CC` | Seed ordinary air speed on landing. |
| `04:8600` | `FE A6` | `04` | `04:A6FE` | `04:85FF` | Landing Jump after the countdown test. |
| `04:8609` | `F5 A6` | `04` | `04:A6F5` | `04:8608` | Landing steering selects walking. |
| `04:860C` | `E3 83` | `04` | `04:83E3` | `04:860B` | Immediately execute the walking controller. |
| `04:8A9F` | `A8 A7` | `04` | `04:A7A8` | `04:8A9E` | Request grounded recovery without clearing the dash marker. |
| `04:8B37` | `05 B9` | `04` | `04:B905` | `04:8B36` | Reset +$5C on the first post-dash update. |
| `04:8B6A` | `FE A6` | `04` | `04:A6FE` | `04:8B69` | Fresh Jump from grounded dash recovery. |
| `04:8B73` | `F5 A6` | `04` | `04:A6F5` | `04:8B72` | Without Jump, clear the dash marker and request walking. |
| `04:A711` | `00 B9` | `04` | `04:B900` | `04:A710` | Set jump state $06 and zero its substate. |
| `04:A714` | `67 AF` | `04` | `04:AF67` | `04:A713` | Read active-state motion from a six-byte row at DB:$B272 plus three times the even state byte. |
| `04:A717` | `05 B9` | `04` | `04:B905` | `04:A716` | Finish the ordinary path by assigning $0178 to +$5C. |
| `04:A737` | `67 AF` | `04` | `04:AF67` | `04:A736` | Walk fallback resets VX and VY from the state row without replacing +$5C. |
| `04:A759` | `67 AF` | `04` | `04:AF67` | `04:A758` | Dash jump initializes the ordinary vertical impulse after setting air speed. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:85B8

Identify the two landing substates at state $0A.

```asm
; Source    M   X   Instruction       Interpretation
04:85B8   8   8   LDX $03           ; Use the byte substate. The player starts in byte mode at $04:8002 and dispatches $0A through the $04:8255 pointer.
04:85BA   8   8   JMP ($85BD,X)     ; Use the byte as an unscaled offset into two bank-$04 words. The entries before $85C1 are $00 and $02.
```

### 04:85C1

Initialize landing once and count down before examining new Jump input.

```asm
; Source    M   X   Instruction       Interpretation
04:85C1   8   8   LDA #$01
04:85C3   8   8   TSB $C2           ; Set +$C2 bit 0 while preserving the remaining flags. The airborne gate can consume this bit on an enhanced repeat.
04:85C5   8   8   JSR $A63C         ; Prepare the baseline player sheet.
04:85C8   8   8   LDA #$02
04:85CA   8   8   STA $03           ; Select the ongoing landing substate.
04:85CC   8   8   JSR $B905         ; Set the normal air-speed reference before reading input.
04:85CF   8   8   LDA #$04
04:85D1   8   8   STA $4E           ; Load four ticks. This same update decrements the counter.
04:85D3   8   8   LDA #$09
04:85D5   8   8   JSL $01802B       ; Issue the entry request before selecting the pose.
04:85D9   8   8   LDA #$0A
04:85DB   8   8   CLC
04:85DC   8   8   ADC $6F
04:85DE   8   8   JSR $B8F4         ; Start the landing animation using $0A plus +$6F.
04:85E1   8   8   LDA $59
04:85E3   8   8   BNE $04:85EB      ; Nonzero +$59 routes directly to the action helper.
04:85E5   8   8   LDA $3B
04:85E7   8   8   BIT #$40
04:85E9   8   8   BEQ $04:85F0      ; Otherwise skip that helper if fresh input bit 6 is clear.
04:85EB   8   8   LDA #$0A
04:85ED   8   8   JSR $A32F         ; Pass selector $0A to the action helper.
04:85F0   8   8   DEC $4E           ; Decrement before testing Jump. Starting from four gives three opportunities when uninterrupted.
04:85F2   8   8   BNE $04:85F9      ; Only a nonzero remainder reaches the input tests.
04:85F4   8   8   STZ $4F           ; Clear the resume counter on expiry.
04:85F6   8   8   JMP $A6EA         ; Return to idle. No Jump test occurs on the expiry path.
```

### 04:85F9

Accept a fresh landing jump without the active-dash clearance call.

```asm
; Source    M   X   Instruction       Interpretation
04:85F9   8   8   LDA $3B
04:85FB   8   8   BIT #$80          ; Check the Jump edge in the high input byte.
04:85FD   8   8   BEQ $04:8602      ; With no edge continue to horizontal input.
04:85FF   8   8   JMP $A6FE         ; Tail-call jump setup before testing steering. Normal landing cleared the dash marker at $04:A769.
```

### 04:8602

Resume sustained walking immediately if landing receives steering instead.

```asm
; Source    M   X   Instruction       Interpretation
04:8602   8   8   LDA $37
04:8604   8   8   BIT #$03
04:8606   8   8   BEQ $04:860E      ; Either horizontal direction passes. Neither continues the landing animation.
04:8608   8   8   JSR $A6F5         ; Select walk and clear the dash marker.
04:860B   8   8   JMP $83E3         ; Run the walk handler on this update.
```

### 04:860E

Advance the remaining landing animation.

```asm
; Source    M   X   Instruction       Interpretation
04:860E   8   8   LDA #$5A
04:8610   8   8   JMP $A5D9         ; Continue with selector $5A.
```

### 04:8A29

Record the grounded dash marker independently of its movement timer.

```asm
; Source    M   X   Instruction       Interpretation
04:8A29   8   8   LDX $03           ; State $14 dispatches through $04:825F. Read its byte substate with eight-bit X.
04:8A2B   8   8   BNE $04:8A5D      ; Substate one skips the initialization and resumes at $04:8A5D.
04:8A2D   8   8   INC $03           ; Set the active substate.
04:8A2F   8   8   LDA #$FF
04:8A31   8   8   STA $1D           ; Temporarily replace the high byte of VY before the state motion reload.
04:8A33   8   8   STZ $75           ; Reset the auxiliary count consulted at $04:B42F.
04:8A35   8   8   JSR $AF67         ; The $14 motion row at DB:$B2AE supplies magnitude $0375 and zero VY. Facing selects the sign of VX.
04:8A38   8   8   LDA #$0A
04:8A3A   8   8   JSL $01802B       ; Dispatch the initial request only on entry.
04:8A3E   8   8   JSR $A63C         ; Reset the player sheet.
04:8A41   8   8   LDA #$16
04:8A43   8   8   CLC
04:8A44   8   8   ADC $6F
04:8A46   8   8   JSR $B8F4         ; Select $16 plus +$6F.
04:8A49   8   8   LDA #$10
04:8A4B   8   8   STA $55           ; Set +$55 to $10. The following code sets +$5C to $0375, installs the dash descriptor at $04:8A54 and seeds movement timer +$52 separately.
```

### 04:8A8D

Continue a supported ground dash after absent or rejected Jump.

```asm
; Source    M   X   Instruction       Interpretation
04:8A8D   8   8   LDA #$01          ; The clearance call at $04:8A75 sends carry set to the floor check. Carry clear restores the normal descriptor and jumps to $A6FE. This block is the supported continuation.
04:8A8F   8   8   BIT $69
04:8A91   8   8   BVS $04:8A95      ; Facing right keeps mask $01. Left selects $02.
04:8A93   8   8   LDA #$02
04:8A95   8   8   BIT $5E
04:8A97   8   8   BNE $04:8A9E      ; A matching side contact stops movement before the input helper runs.
04:8A99   8   8   JSR $B563         ; Check the required direction or held Dash according to the source latch.
04:8A9C   8   8   BNE $04:8AA1      ; Z clear permits motion.
04:8A9E   8   8   JMP $A7A8         ; Select grounded dash recovery ($20). This route leaves +$55 intact.
```

### 04:8AA1

Move before checking the grounded dash timer.

```asm
; Source    M   X   Instruction       Interpretation
04:8AA1   8   8   JSR $B862         ; Apply the signed horizontal step.
04:8AA4   8   8   DEC $52           ; Decrement +$52. This is distinct from the +$55 marker.
04:8AA6   8   8   BMI $04:8A9E      ; Underflow selects recovery after the last motion step.
04:8AA8   8   8   BIT $0F
04:8AAA   8   8   BVC $04:8AB1      ; Skip the effect if animation flag bit 6 is clear.
04:8AAC   8   8   LDA #$01
04:8AAE   8   8   JSR $B497         ; Dispatch the ground effect request.
04:8AB1   8   8   LDA #$66
04:8AB3   8   8   JMP $A5D9         ; Continue animation with base $66.
```

### 04:8B30

Enter grounded dash recovery with ordinary reference speed but the dash marker still present.

```asm
; Source    M   X   Instruction       Interpretation
04:8B30   8   8   LDX $03
04:8B32   8   8   BNE $04:8B4B      ; State $20 dispatches through $04:826B. A nonzero byte substate skips the initialization.
04:8B34   8   8   INC $03           ; Enter substate one.
04:8B36   8   8   JSR $B905         ; Write $0178 to +$5C. This helper leaves +$55 untouched.
04:8B39   8   8   JSR $B645         ; Select the regular contact descriptor.
04:8B3C   8   8   LDA #$08
04:8B3E   8   8   STA $4E           ; Load eight ticks. After the action check, $04:8B5A decrements this countdown on the entry update too.
04:8B40   8   8   JSR $A63C         ; Prepare the player sheet.
04:8B43   8   8   LDA #$1E
04:8B45   8   8   CLC
04:8B46   8   8   ADC $6F
04:8B48   8   8   JSR $B8F4         ; Use animation $1E plus +$6F.
```

### 04:8B5C

Expire the grounded recovery before reading new Jump input.

```asm
; Source    M   X   Instruction       Interpretation
04:8B5C   8   8   BNE $04:8B63      ; Use Z from DEC +$4E at $04:8B5A. Only a nonzero result reaches the Jump test. An uninterrupted countdown allows seven checks.
04:8B5E   8   8   STZ $4F           ; Clear the resume counter on expiry.
04:8B60   8   8   JMP $A6EA         ; Return to idle. Its entry clears +$55.
```

### 04:8B63

During the open recovery window, Jump wins over steering.

```asm
; Source    M   X   Instruction       Interpretation
04:8B63   8   8   LDA $3B
04:8B65   8   8   BIT #$80          ; Test fresh Jump rather than held Jump.
04:8B67   8   8   BEQ $04:8B6C      ; If absent, allow horizontal input to leave recovery.
04:8B69   8   8   JMP $A6FE         ; Tail-call $A6FE without $C988 here. A retained +$55 causes the speed reference to be rewritten to $0375.
```

### 04:8B6C

A horizontal hold without Jump discards the dash marker.

```asm
; Source    M   X   Instruction       Interpretation
04:8B6C   8   8   LDA $37
04:8B6E   8   8   BIT #$03
04:8B70   8   8   BEQ $04:8B75      ; No horizontal input preserves the countdown.
04:8B72   8   8   JMP $A6F5         ; Request sustained walk via $A6F5, clearing +$55. Unlike landing, this is a tail jump without immediate walk dispatch.
```

### 04:8B75

Continue grounded recovery.

```asm
; Source    M   X   Instruction       Interpretation
04:8B75   8   8   LDA #$5A
04:8B77   8   8   JMP $A617         ; Use selector $5A when both input tests fall through.
```

### 04:A6F5

Leave a recovery for walking with the dash marker cleared.

```asm
; Source    M   X   Instruction       Interpretation
04:A6F5   8   8   SEP #$30          ; Normalize to byte registers.
04:A6F7   8   8   STZ $55           ; Clear +$55 before selecting sustained walk.
04:A6F9   8   8   LDA #$04
04:A6FB   8   8   JMP $B900         ; Request $04.00 through the common writer.
```

### 04:A6FE

Normalize register widths and choose jump mode from the pre-transition state.

```asm
; Source    M   X   Instruction       Interpretation
04:A6FE   8   8   SEP #$30          ; Set byte A and byte indexes before any state or flag access.
04:A700   8   8   LDA #$08
04:A702   8   8   STA $2F           ; Write $08 to the auxiliary latch for every accepted request.
04:A704   8   8   LDA $02           ; Read the old state before $B900 changes it.
04:A706   8   8   CMP #$04
04:A708   8   8   BEQ $04:A719      ; Sustained walk ($04) bypasses the +$55 test entirely.
04:A70A   8   8   LDA $55
04:A70C   8   8   BNE $04:A74A      ; Any nonzero dash marker takes the fast-air path. This is a byte test, not a bit mask.
04:A70E   8   8   LDA #$06
04:A710   8   8   JSR $B900         ; Request $06 and clear the substate.
04:A713   8   8   JSR $AF67         ; Read the $06 motion row through $AF67. At DB=$06 the row at $B284 gives VX=0, VY=$0553 and Y acceleration $40.
04:A716   8   8   JMP $B905         ; Tail-call $B905 to store the ordinary air-speed magnitude $0178. Return to the original caller.
```

### 04:A719

Save the incoming walking magnitude before any motion-table reload.

```asm
; Source    M   X   Instruction       Interpretation
04:A719   8   8   LDA #$06
04:A71B   8   8   JSR $B900         ; Select $06 using the byte state writer. It preserves incoming VX. This path bypassed the dash marker test.
04:A71E   8   8   REP #$20          ; Switch A to 16 bits, leaving X and Y indexes at eight bits.
04:A720  16   8   LDA $1A           ; Read signed 8.8 VX.
04:A722  16   8   BPL $04:A728      ; Nonnegative values already have the required magnitude.
04:A724  16   8   EOR #$FFFF        ; Invert both bytes then increment to negate a leftward velocity.
04:A727  16   8   INC A
04:A728  16   8   STA $5C           ; Save the magnitude before any jump-speed branch. The walk table at $06:B326 supplies $01C8 and $0198 for classes zero and two.
04:A72A  16   8   CMP #$01C8
04:A72D  16   8   BEQ $04:A739      ; Exactly $01C8 branches with word A to the $0621 impulse.
04:A72F  16   8   CMP #$0198
04:A732  16   8   BEQ $04:A73E      ; Exactly $0198 branches with word A to the $05C9 impulse.
04:A734  16   8   SEP #$20          ; Only the fallback narrows A here.
04:A736   8   8   JMP $AF67         ; Load the default $06 motion row. This route preserves the magnitude in +$5C and bypasses $B905.
```

### 04:A739

Choose the first special impulse with word A inherited from $04:A71E.

```asm
; Source    M   X   Instruction       Interpretation
04:A739  16   8   LDA #$0621        ; $01C8 walking speed selects upward $0621, or 1569 subpixels per update.
04:A73C  16   8   BRA $04:A741      ; Skip the second immediate and share the vertical store.
```

### 04:A73E

Load the second impulse or finish the first at $04:A741.

```asm
; Source    M   X   Instruction       Interpretation
04:A73E  16   8   LDA #$05C9        ; $0198 walking speed selects upward $05C9, or 1481 subpixels per update.
04:A741  16   8   STA $1C           ; Write only VY. Both exceptional paths leave signed VX intact at this point.
04:A743  16   8   SEP #$20          ; Restore byte A for gravity.
04:A745   8   8   LDA #$40
04:A747   8   8   STA $1E           ; Write $40 subpixels per update squared to the Y acceleration byte. Leave +$1F alone.
04:A749   8   8   RTS               ; Return to the caller before any position update.
```

### 04:A74A

Set dash air speed while retaining the standard vertical impulse.

```asm
; Source    M   X   Instruction       Interpretation
04:A74A   8   8   LDA #$06
04:A74C   8   8   JSR $B900         ; Commit the same $06.00 state as the ordinary jump.
04:A74F   8   8   REP #$20          ; Use a word for the air-speed magnitude.
04:A751  16   8   LDA #$0375
04:A754  16   8   STA $5C           ; Set +$5C to $0375. This store does not move X.
04:A756  16   8   SEP #$20          ; Restore byte mode before calling the state-table helper.
04:A758   8   8   JMP $AF67         ; Tail-call the $06 motion initializer. It preserves +$5C.
```

### 04:A767

A landing request resets the dash marker before entering state $0A.

```asm
; Source    M   X   Instruction       Interpretation
04:A767   8   8   SEP #$30          ; Use byte mode for each independent latch.
04:A769   8   8   STZ $55           ; Clear +$55 on this landing path.
04:A76B   8   8   STZ $6C           ; Clear the adjacent control field at +$6C.
04:A76D   8   8   STZ $2F           ; Clear +$2F before landing.
04:A76F   8   8   LDA #$0A
04:A771   8   8   JMP $B900         ; Commit $0A.00 through the common writer.
```

## Sources

- `docs/parity/native-code/x3/x3-player-states.md`
- `docs/parity/native-code/x3/x3-air-dash.md`
- `docs/parity/native-code/x3/x3-vertical-dash.md`
- `XSharp.Tests/Fixtures/Armor/x3-air-dash-source.json`
- `XSharp.Tests/Fixtures/Armor/x3-air-dash.csv`
- `XSharp/Engine/Entities/Player.cs`
- `XSharp.Physics/VerticalPhysics.cs`
- `XSharpShared/Engine/MegaManX3PhysicsProfile.cs`
- `XSharpShared/Engine/PlayerPhysicsProfile.cs`

## Open questions

- The fixture covers the ordinary idle impulse. The slope cases, simultaneous wall and Jump input, and timer-expiry priorities are static deductions. No new emulator run was made.
- Word motion records assume DB=$06, consistent with startup and the player-state study. The local jump setup leaves that bank unchanged. Validation does not cover arbitrary external callers or an altered data bank.
- XSharp's X3 profile enables immediate walking jumps and prepared non-walking jumps. Player.GetInitialJumpSpeed selects slope impulses from baseHSpeed. The ROM tests the magnitude of stored VX. Compare a walking update where those values differ before assuming equivalence.
- Player.UpdateOriginalPostDash and the ground-jump speed expression explicitly special-case MegaManX2PhysicsProfile for post-dash Jump priority and speed. X3 has a distinct profile. Test X3 with Dash released, fresh Jump plus steering in ticks one through seven, and an isolated Jump on tick eight. The native path tests expiry first and retains +$55 while recovering. No managed replay was run.
