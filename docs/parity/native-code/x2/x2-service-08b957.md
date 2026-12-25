# X2 — Shot-pose expiry, animation phase and ladder movement

The player dispatch runs these helpers in ROM bank $08 with D=$09D8 and byte A and indexes. Both test +$50 as a signed byte, skip decrement for negative values and expire only on $00 to $FF. A timer armed to $10 therefore expires on the seventeenth invocation, counting the arming update only if the helper runs on it. At $B957 expiry installs the caller's selector and returns with its fresh duration. At $B930 expiry adds the old flag nibble to the caller's base selector, saves and restores the old countdown around selection, then advances once. Both restore +$6F to $49. Ordinary ladder control reaches $B957 even at rest when the timer is active, bypassing vertical displacement until the next eligible update. The verified X2 animation event fixture at frame 566 records selector 82, restore to 3, then advance to 2. At frame 633 selector 77, restore to 1, then advance crosses a record boundary to 4. These examples corroborate the command ordering, without identifying the caller from the fixture alone.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player direct page $09D8 | +$03 | 1 | Ladder substate. Each of the four controllers distinguishes zero on first entry from nonzero on repeat. | `08:B245`, `08:B249`, `08:B282`, `08:B286`, `08:B2C1`, `08:B2C5`, `08:B2F6`, `08:B2FA` |
| Player direct page $09D8 | +$05 | 2 | Integer X in pixels. Alignment masks to a 16-pixel column and selects its center. | `08:B25A`, `08:B25C`, `08:B267`, `08:B2D1` |
| Player direct page $09D8 | +$08 | 2 | Integer Y in pixels. The two upper-ladder transitions adjust this word separately from ordinary velocity. | `08:B292`, `08:B2E7` |
| Player direct page $09D8 | +$0F | 1 | Current script record flags. Bits 0 through 3 contribute a selector offset on phase-preserving expiry. Bit 7 tests ladder sequence completion and bit 6 contributes to wall orientation. | `08:B944`, `08:B274`, `08:B2AE`, `08:B2DC`, `08:9BED` |
| Player direct page $09D8 | +$13 | 1 | Remaining script duration counted in calls to advance. The moving path reinstates the previous duration before advancing once. | `08:B93F`, `08:B952` |
| Player direct page $09D8 | +$1C | 2 | Signed vertical speed in 1/256 pixel units. Positive values move upward. Ladder integration tests the high byte only and skips movement on an active shot timer. | `08:B297`, `08:B2AA`, `08:B2AC`, `08:B324`, `08:B326`, `08:B34D`, `08:B35E`, `08:B397` |
| Player direct page $09D8 | +$37 | 1 | Held input high byte. Masks $08 and $04 select Up and Down. | `08:B328`, `08:B340`, `08:B36F` |
| Player direct page $09D8 | +$3B | 1 | Fresh input high byte. Mask $40 requests Shot and $80 requests Jump. | `08:9AD4`, `08:B316`, `08:B378` |
| Player direct page $09D8 | +$4E | 1 | State-local byte. It counts wall preparation, holds an orientation in the wall handler, selects a mount continuation, or counts four top-climb movement calls. | `08:9ACC`, `08:9BF4`, `08:B278`, `08:B29F`, `08:B2A6`, `08:B2BC` |
| Player direct page $09D8 | +$50 | 1 | Signed shot-pose timer. Negative values do not decrement. Zero remains active until the next serviced decrement yields $FF. Ladder entries explicitly store zero. | `08:B76B`, `08:B933`, `08:B937`, `08:B957`, `08:B95B`, `08:B26D`, `08:B29B`, `08:B2D5`, `08:B393` |
| Player direct page $09D8 | +$6F | 1 | Animation base offset. The moving-shot producer clears it and each expiry restores $49. Ladder entry adds it to $22. | `08:B76D`, `08:B93D`, `08:B964`, `08:B30D` |
| Player direct page $09D8 | +$73 | 1 | Additional byte offset on the direct idle selector route. | `08:9745` |
| Player direct page $09D8 | +$7E | 1 | Bit 3 enables an alternating update gate for the sustained walking timer. | `08:9815` |
| Player direct page $09D8 | +$86 | 1 | Low byte used as a sign-extended horizontal correction before ladder alignment. | `08:B24D`, `08:B24F`, `08:B252` |
| Low WRAM mirror $0000 | +$00 | 1 | Absolute scratch holding the caller's selector base. Reused for bit 6 in the wall caller after return. | `08:B930`, `08:B949`, `08:9BF1`, `08:9BF6` |
| Low WRAM mirror $0000 | +$01 | 1 | Scratch holding the prior record duration across the selector call. Distinct from player direct-page offset +$01. | `08:B941`, `08:B94F` |
| Player direct page $09D8 | +$02 | 1 | Main state byte. The ladder controllers occupy four successive word offsets $24, $26, $28 and $2A. | `08:962F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:B94D` | `5A C6` | `08` | `08:C65A` | `08:B94C` | Install the base-plus-phase selector before restoring the countdown. |
| `08:B955` | `5F C6` | `08` | `08:C65F` | `08:B954` | Tail-call ordinary advancement even after phase-preserving expiry. |
| `08:B960` | `5A C6` | `08` | `08:C65A` | `08:B95F` | Install the exact selector before returning at full duration. |
| `08:B968` | `5F C6` | `08` | `08:C65F` | `08:B967` | Inactive and still-active direct calls reach ordinary advancement. |
| `08:9748` | `57 B9` | `08` | `08:B957` | `08:9747` | Idle tail uses the variant-adjusted selector. |
| `08:97AF` | `57 B9` | `08` | `08:B957` | `08:97AE` | Walk-start tail uses $66. |
| `08:9824` | `30 B9` | `08` | `08:B930` | `08:9823` | Walking tail uses $52 plus the old phase on expiry. |
| `08:9AE2` | `57 B9` | `08` | `08:B957` | `08:9AE1` | Wall preparation uses $64 directly. |
| `08:9B94` | `30 B9` | `08` | `08:B930` | `08:9B93` | Moving wall kick uses $64 with phase preservation. |
| `08:9BEB` | `30 B9` | `08` | `08:B930` | `08:9BEA` | A non-tail wall call consumes the post-service flags at $9BED. |
| `08:B280` | `57 B9` | `08` | `08:B957` | `08:B27F` | Mount control reinstalls $68 on timer underflow. |
| `08:B2BA` | `57 B9` | `08` | `08:B957` | `08:B2B9` | Top-climb control reinstalls $69 after the four movement calls. |
| `08:B2F4` | `57 B9` | `08` | `08:B957` | `08:B2F3` | Top-descent control reinstalls $6A on timer underflow. |
| `08:B2EF` | `F6 B2` | `08` | `08:B2F6` | `08:B2EE` | A completed descent enters ordinary ladder control in the current update. |
| `08:B39C` | `15 C6` | `08` | `08:C615` | `08:B39B` | The vertical integration call is bypassed while the timer is active. |
| `08:B3A1` | `57 B9` | `08` | `08:B957` | `08:B3A0` | Ordinary ladder control restores $6B without advance on expiry. |
| `08:9658` | `45 B2` | `08` | `08:B245` | `08:9631` | State $24 mounts and aligns before timer handling. |
| `08:965A` | `82 B2` | `08` | `08:B282` | `08:9631` | State $26 performs the four top-climb movement calls. |
| `08:965C` | `C1 B2` | `08` | `08:B2C1` | `08:9631` | State $28 starts descent. |
| `08:965E` | `F6 B2` | `08` | `08:B2F6` | `08:9631` | State $2A handles ordinary ladder movement and shots. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:B930

Restore the normal animation while preserving the moving phase.

```asm
; Source    M   X   Instruction       Interpretation
08:B930   8   8   STA $0000         ; Save the incoming selector base in absolute scratch. This instruction precedes even an inactive return.
08:B933   8   8   LDA $50           ; Load the signed timer as a byte.
08:B935   8   8   BMI $08:B954      ; A negative timer skips all state changes and reaches the advance veneer.
08:B937   8   8   DEC $50           ; Decrement once only when the timer was nonnegative.
08:B939   8   8   BPL $08:B954      ; A result of zero is still active. Only underflow from zero reaches the selector switch.
08:B93B   8   8   LDA #$49          ; Load the normal selector offset.
08:B93D   8   8   STA $6F           ; Restore the offset before the new animation is selected.
08:B93F   8   8   LDA $13           ; Read the remaining duration from the current record.
08:B941   8   8   STA $0001         ; Save it in the adjacent scratch byte.
08:B944   8   8   LDA $0F           ; Read the old record flags before the selector call changes them.
08:B946   8   8   AND #$0F          ; Use just the low four phase bits.
08:B948   8   8   CLC               ; Clear carry independently of preceding tests.
08:B949   8   8   ADC $0000         ; Add the caller's base, in byte arithmetic. There is no selector bounds check here.
08:B94C   8   8   JSR $C65A         ; Install the new script record through $C65A. Its underlying service preserves processor status.
08:B94F   8   8   LDA $0001         ; Reload the saved duration, independent of the newly loaded record's own duration.
08:B952   8   8   STA $13           ; Replace only the remaining duration, retaining the new script pointer and flags.
08:B954   8   8   JMP $C65F         ; Tail-call $C65F on every path. A restored count of one can advance to another record immediately.
```

### 08:B957

Restore an exact selector with its full initial duration.

```asm
; Source    M   X   Instruction       Interpretation
08:B957   8   8   LDX $50           ; Use byte X for the timer, preserving the caller's selector in A.
08:B959   8   8   BMI $08:B967      ; Negative timer values go directly to the ordinary advance.
08:B95B   8   8   DEC $50           ; Decrement memory without changing the selector in A.
08:B95D   8   8   BPL $08:B967      ; Nonnegative results, including zero, still advance the existing script.
08:B95F   8   8   JSR $C65A         ; Only $00 to $FF selects the caller's exact value. No flag nibble is added.
08:B962   8   8   LDA #$49          ; Load the normal selector offset after the selector call.
08:B964   8   8   STA $6F           ; Restore +$6F after the new record is installed.
08:B966   8   8   RTS               ; Return without restoring the old duration and without an advance on this expiry update.
```

### 08:B967

Handle an inactive or still-running timer.

```asm
; Source    M   X   Instruction       Interpretation
08:B967   8   8   JMP $C65F         ; Share the ordinary advance veneer with $B954.
```

### 08:B769

Arm the moving-shot timer after the allocation and pose checks.

```asm
; Source    M   X   Instruction       Interpretation
08:B769   8  16   LDA #$10          ; The allocation path leaves A byte-sized and the slot index word-sized. Load sixteen.
08:B76B   8  16   STA $50           ; Start or refresh +$50 before the movement handler reaches its animation tail.
08:B76D   8  16   STZ $6F           ; Clear the normal selector offset while the shot pose is active.
```

### 08:9742

Neutral control supplies a variant-dependent exact selector.

```asm
; Source    M   X   Instruction       Interpretation
08:9742   8   8   LDA #$49          ; Start at the normal idle selector.
08:9744   8   8   CLC               ; Clear carry for the byte addition.
08:9745   8   8   ADC $73           ; Include the current variant, even if +$6F was cleared for a shot.
08:9747   8   8   JMP $B957         ; Exit through direct replacement on expiry.
```

### 08:97AC

Walk startup uses exact replacement after moving.

```asm
; Source    M   X   Instruction       Interpretation
08:97AC   8   8   LDA #$66          ; The entry animation uses base $1D plus the normal offset $49, giving $66.
08:97AE   8   8   JMP $B957         ; This caller selects $B957, without a phase restoration on expiry.
```

### 08:9815

Sustained walk can bypass both the timer and animation advance.

```asm
; Source    M   X   Instruction       Interpretation
08:9815   8   8   LDA $7E
08:9817   8   8   BIT #$08          ; Test bit 3 after horizontal movement.
08:9819   8   8   BEQ $08:9821      ; With the bit clear, call the helper unconditionally.
08:981B   8   8   LDA $09CC         ; Read the update counter.
08:981E   8   8   LSR A             ; Move bit 0 to carry.
08:981F   8   8   BCC $08:9826      ; Even values bypass the helper if bit 3 was set.
08:9821   8   8   LDA #$52          ; Use $52 as the normal selector base for walking.
08:9823   8   8   JMP $B930         ; Expiry adds the old low flag nibble before selecting and advancing.
```

### 08:9826

Return from the walk bypass.

```asm
; Source    M   X   Instruction       Interpretation
08:9826   8   8   RTS               ; This update spends no timer count.
```

### 08:9ACC

Wall-kick preparation uses the exact selector route.

```asm
; Source    M   X   Instruction       Interpretation
08:9ACC   8   8   DEC $4E           ; The phase timer is separate from the shot-pose timer.
08:9ACE   8   8   BMI $08:9AE4      ; Leave preparation on underflow before invoking this helper.
08:9AD0   8   8   LDA $59
08:9AD2   8   8   BNE $08:9ADA      ; A pending request enters the firing path.
08:9AD4   8   8   LDA $3B
08:9AD6   8   8   BIT #$40          ; Test fresh Shot.
08:9AD8   8   8   BEQ $08:9ADF      ; With no request, skip directly to the exact selector.
08:9ADA   8   8   LDA #$1B          ; Pass the shooting pose base to the admission code.
08:9ADC   8   8   JSR $B79A         ; The request helper returns to byte indexes before the selector tail.
08:9ADF   8   8   LDA #$64          ; Load normal selector $64.
08:9AE1   8   8   JMP $B957         ; Expiry installs $64 without an immediate advance.
```

### 08:9B91

Moving wall kick uses phase restoration with the same base.

```asm
; Source    M   X   Instruction       Interpretation
08:9B91   8   8   LDA #$64          ; Use $64 again for this phase.
08:9B93   8   8   JMP $B930         ; The branch target differs from $9AE1. Expiry restores the old duration and advances.
```

### 08:9BE8

A wall handler consumes the updated flags after a non-tail call.

```asm
; Source    M   X   Instruction       Interpretation
08:9BE8   8   8   LDA #$61          ; Load selector base $61.
08:9BEA   8   8   JSR $B930         ; JSR permits post-advance work in the caller. The veneer returns here via RTS.
08:9BED   8   8   LDA $0F           ; Read flags after the service finishes.
08:9BEF   8   8   AND #$40          ; Isolate bit 6.
08:9BF1   8   8   STA $0000         ; Reuse absolute scratch only after the helper returns.
08:9BF4   8   8   LDA $4E           ; Load the saved orientation byte.
08:9BF6   8   8   EOR $0000         ; Toggle its bit 6 according to the new flags.
08:9BF9   8   8   STA $69           ; Store the resulting facing request.
```

### 08:B245

State $24 aligns the player for ladder entry and sets up direct expiry.

```asm
; Source    M   X   Instruction       Interpretation
08:B245   8   8   LDX $03           ; Use substate as a one-time initialization flag.
08:B247   8   8   BNE $08:B274      ; Subsequent calls go directly to the animation flag test.
08:B249   8   8   INC $03           ; Mark entry complete.
08:B24B   8   8   REP #$21          ; Widen A and clear carry.
08:B24D  16   8   LDA $86
08:B24F  16   8   AND #$00FF        ; Isolate the alignment byte.
08:B252  16   8   BIT #$0080        ; Inspect its sign bit.
08:B255  16   8   BEQ $08:B25A      ; Nonnegative offsets need no sign extension.
08:B257  16   8   ORA #$FF00        ; Set the high byte for a negative alignment offset.
08:B25A  16   8   ADC $05           ; Add the signed offset to integer X.
08:B25C  16   8   STA $05           ; Save the adjusted coordinate.
08:B25E  16   8   LDA $05
08:B260  16   8   AND #$FFF0        ; Align X to a sixteen-pixel column.
08:B263  16   8   CLC
08:B264  16   8   ADC #$0008        ; Select its center.
08:B267  16   8   STA $05           ; Store integer X, leaving the fractional byte untouched.
08:B269  16   8   STZ $79           ; Clear the word at +$79.
08:B26B  16   8   SEP #$20          ; Restore byte A.
08:B26D   8   8   STZ $50           ; Make the next eligible timer call take the expiry path.
08:B26F   8   8   LDA #$68          ; Select the mount animation.
08:B271   8   8   JSR $C65A         ; Install the script before reading its flags.
08:B274   8   8   LDA $0F           ; Read the active record flags.
08:B276   8   8   BPL $08:B27D      ; A clear sign bit leads to the direct timer service.
08:B278   8   8   LDA $4E           ; A set bit uses the continuation state stored in +$4E.
08:B27A   8   8   JMP $C664         ; Exit through the state setter without spending a timer count.
```

### 08:B27D

Mount control supplies its initial selector again.

```asm
; Source    M   X   Instruction       Interpretation
08:B27D   8   8   LDA #$68          ; Select $68 for direct expiry.
08:B27F   8   8   JMP $B957         ; With the freshly cleared timer this reinstalls $68 and returns at full duration.
```

### 08:B282

State $26 delays the timer service while moving upward.

```asm
; Source    M   X   Instruction       Interpretation
08:B282   8   8   LDX $03           ; Read the substate.
08:B284   8   8   BNE $08:B2A6      ; Repeated calls resume with the movement counter.
08:B286   8   8   INC $03           ; Mark initialization complete.
08:B288   8   8   REP #$21          ; Widen A and clear carry.
08:B28A  16   8   LDA $08
08:B28C  16   8   AND #$FFF0        ; Mask integer Y to a sixteen-pixel boundary.
08:B28F  16   8   ADC #$FFF9        ; Add signed minus seven to the aligned value.
08:B292  16   8   STA $08           ; Replace integer Y only.
08:B294  16   8   LDA #$0200        ; Load $0200, two pixels upward per vertical update.
08:B297  16   8   STA $1C           ; Store the vertical velocity word.
08:B299  16   8   SEP #$20          ; Restore byte A before writing counters.
08:B29B   8   8   STZ $50           ; Arm immediate expiry for the next time the timer helper actually runs.
08:B29D   8   8   LDA #$04
08:B29F   8   8   STA $4E           ; Store four vertical updates.
08:B2A1   8   8   LDA #$69          ; Choose the top-climb animation.
08:B2A3   8   8   JSR $C65A         ; Install its first record before moving.
08:B2A6   8   8   LDA $4E           ; Check the remaining vertical updates.
08:B2A8   8   8   BNE $08:B2BC      ; While nonzero, bypass both shot countdown and animation advancement.
08:B2AA   8   8   STZ $1C           ; Clear the low speed byte.
08:B2AC   8   8   STZ $1D           ; Clear the high speed byte.
08:B2AE   8   8   LDA $0F           ; Test the current record flags.
08:B2B0   8   8   BPL $08:B2B7      ; A clear sign bit enters the direct timer path.
08:B2B2   8   8   STZ $64           ; Clear the ladder marker on completion.
08:B2B4   8   8   JMP $B9B4         ; Transfer to neutral without another selector call.
```

### 08:B2B7

Top climb reaches the selector only after motion ends.

```asm
; Source    M   X   Instruction       Interpretation
08:B2B7   8   8   LDA #$69          ; Load normal selector $69.
08:B2B9   8   8   JMP $B957         ; The deferred zero timer now selects it without immediate advancement.
```

### 08:B2BC

Spend one top-climb movement tick.

```asm
; Source    M   X   Instruction       Interpretation
08:B2BC   8   8   DEC $4E           ; Decrement +$4E, keeping +$50 unchanged even on the last motion update.
08:B2BE   8   8   JMP $C615         ; Apply the vertical displacement and return through the wrapper.
```

### 08:B2C1

State $28 initializes a descent and transfers to the ordinary ladder controller.

```asm
; Source    M   X   Instruction       Interpretation
08:B2C1   8   8   LDX $03
08:B2C3   8   8   BNE $08:B2DC      ; On repeat, inspect the current record directly.
08:B2C5   8   8   INC $03           ; Mark initialization complete.
08:B2C7   8   8   REP #$21          ; Use a word accumulator with cleared carry.
08:B2C9  16   8   LDA $05
08:B2CB  16   8   AND #$FFF0        ; Align integer X to a sixteen-pixel boundary.
08:B2CE  16   8   ADC #$0008        ; Add eight pixels.
08:B2D1  16   8   STA $05           ; Keep the fractional coordinate untouched.
08:B2D3  16   8   SEP #$20          ; Restore byte A.
08:B2D5   8   8   STZ $50           ; Set +$50 to zero for direct expiry.
08:B2D7   8   8   LDA #$6A          ; Select the descent sequence.
08:B2D9   8   8   JSR $C65A         ; Install it before checking flags.
08:B2DC   8   8   LDA $0F           ; Read the current record flags.
08:B2DE   8   8   BPL $08:B2F1      ; A clear sign bit reaches the timer service.
08:B2E0   8   8   REP #$21          ; Widen A and clear carry for coordinate arithmetic.
08:B2E2  16   8   LDA $08
08:B2E4  16   8   ADC #$0018        ; Add 24 pixels to integer Y.
08:B2E7  16   8   STA $08           ; Store the adjusted height.
08:B2E9  16   8   SEP #$20          ; Restore byte A.
08:B2EB   8   8   JSR $BAD9         ; Set state $2A and clear its substate.
08:B2EE   8   8   JMP $B2F6         ; Enter that controller on this same update.
```

### 08:B2F1

Top descent calls the exact selector service.

```asm
; Source    M   X   Instruction       Interpretation
08:B2F1   8   8   LDA #$6A          ; Supply the descent selector $6A.
08:B2F3   8   8   JMP $B957         ; Use the direct timer path.
```

### 08:B2F6

Ordinary ladder control checks requests and prepares movement before the timer gate.

```asm
; Source    M   X   Instruction       Interpretation
08:B2F6   8   8   LDX $03
08:B2F8   8   8   BNE $08:B312      ; Subsequent calls bypass the initial animation request.
08:B2FA   8   8   INC $03           ; Mark initialization complete.
08:B2FC   8   8   INC $64           ; Increment the ladder marker.
08:B2FE   8   8   STZ $5E           ; Clear the combined contact byte.
08:B300   8   8   STZ $2B           ; Clear the first source contact byte.
08:B302   8   8   STZ $2C           ; Clear the second source contact byte.
08:B304   8   8   JSR $BE74         ; Load the movement record for this state.
08:B307   8   8   JSR $C669         ; Restore the separate speed word.
08:B30A   8   8   LDA #$22          ; Start at the ladder animation base.
08:B30C   8   8   CLC
08:B30D   8   8   ADC $6F           ; Add +$6F, yielding $6B when the normal offset is $49.
08:B30F   8   8   JSR $C65A         ; Install the selected script.
08:B312   8   8   LDA $59
08:B314   8   8   BNE $08:B31C      ; A pending action enters the request path.
08:B316   8   8   LDA $3B
08:B318   8   8   BIT #$40          ; Otherwise test fresh Shot.
08:B31A   8   8   BEQ $08:B324      ; Without an edge, skip the request.
08:B31C   8   8   JSR $B96A         ; Resolve held facing before firing.
08:B31F   8   8   LDA #$22          ; Supply ladder shot base $22.
08:B321   8   8   JSR $B79A         ; Attempt the firing request. The subsequent code runs with byte indexes.
08:B324   8   8   STZ $1C           ; Clear the low velocity byte.
08:B326   8   8   STZ $1D           ; Clear the high velocity byte.
08:B328   8   8   LDA $37
08:B32A   8   8   BIT #$08          ; Test Up.
08:B32C   8   8   BEQ $08:B33B      ; When clear, proceed directly to directional velocity selection.
08:B32E   8   8   STZ $29           ; Center the horizontal probe.
08:B330   8   8   LDA #$EA
08:B332   8   8   STA $2A           ; Use vertical offset minus 22.
08:B334   8   8   JSR $C327         ; Read the material code.
08:B337   8   8   CMP #$33
08:B339   8   8   BCS $08:B351      ; Results at least $33 bypass velocity selection, retaining zero.
08:B33B   8   8   REP #$10          ; Widen indexes only.
08:B33D   8  16   LDX #$FE88        ; Prepare downward velocity, signed minus $0178.
08:B340   8  16   LDA $37
08:B342   8  16   BIT #$0C          ; Test either vertical direction.
08:B344   8  16   BEQ $08:B34F      ; With neither direction, skip writing the speed.
08:B346   8  16   BIT #$04          ; Test Down before Up.
08:B348   8  16   BNE $08:B34D      ; Down retains the negative speed.
08:B34A   8  16   LDX #$0178        ; Otherwise use positive $0178 for Up.
08:B34D   8  16   STX $1C           ; Commit the selected vertical speed word.
08:B34F   8  16   SEP #$10          ; Restore byte indexes.
08:B351   8   8   REP #$20          ; Widen A only.
08:B353  16   8   LDA $1FD0
08:B356  16   8   AND #$000A        ; Isolate mask $000A in the word at $1FD0.
08:B359  16   8   CMP #$000A
08:B35C  16   8   BNE $08:B360      ; Only an exact masked match doubles the speed.
08:B35E  16   8   ASL $1C           ; Double the signed vertical speed.
08:B360  16   8   SEP #$20          ; Restore byte A.
08:B362   8   8   STZ $2A           ; Reset the vertical probe offset.
08:B364   8   8   JSR $C327         ; Query the material at this offset.
08:B367   8   8   CMP #$00
08:B369   8   8   BEQ $08:B37E      ; A zero result exits through the fall path before the animation helper.
08:B36B   8   8   CMP #$13
08:B36D   8   8   BNE $08:B378      ; A result other than $13 goes to Jump handling.
08:B36F   8   8   LDA $37
08:B371   8   8   BIT #$08          ; Check held Up on material $13.
08:B373   8   8   BEQ $08:B378      ; Without Up, process Jump.
08:B375   8   8   JMP $BACB         ; Transfer to the top-climb request without calling the animation timer.
```

### 08:B378

Jump or loss of support exits before the timer helper.

```asm
; Source    M   X   Instruction       Interpretation
08:B378   8   8   LDA $3B
08:B37A   8   8   BIT #$80          ; Test fresh Jump.
08:B37C   8   8   BEQ $08:B383      ; With no Jump edge, continue the ladder checks.
08:B37E   8   8   STZ $64           ; Clear the ladder marker on either exit.
08:B380   8   8   JMP $BA25         ; Request the fall state.
```

### 08:B383

A lower probe can exit to neutral before timer processing.

```asm
; Source    M   X   Instruction       Interpretation
08:B383   8   8   LDA #$10
08:B385   8   8   STA $2A           ; Probe sixteen pixels below.
08:B387   8   8   JSR $C327         ; Read the material code.
08:B38A   8   8   CMP #$3B
08:B38C   8   8   BNE $08:B393      ; All results except $3B proceed to the timer gate.
08:B38E   8   8   STZ $64           ; Clear the ladder marker.
08:B390   8   8   JMP $B9B4         ; Return to neutral without consuming a timer count.
```

### 08:B393

Active shot time takes precedence over ordinary vertical integration.

```asm
; Source    M   X   Instruction       Interpretation
08:B393   8   8   LDA $50           ; Load the signed shooting timer.
08:B395   8   8   BPL $08:B39E      ; Nonnegative values reach the selector unconditionally, skipping the velocity test and displacement.
08:B397   8   8   LDA $1D           ; With a negative timer, inspect the high speed byte only.
08:B399   8   8   BEQ $08:B3A3      ; A zero high byte returns without advancing the animation.
08:B39B   8   8   JSR $C615         ; Otherwise integrate vertical movement before the ordinary advance.
08:B39E   8   8   LDA #$6B          ; Supply exact selector $6B, even when vertical input is absent on an active timer.
08:B3A0   8   8   JMP $B957         ; Underflow restores the normal ladder animation. Other serviced updates advance the current script.
```

### 08:B3A3

Stationary ladder return when the shot timer is inactive.

```asm
; Source    M   X   Instruction       Interpretation
08:B3A3   8   8   RTS               ; No selector or advance runs here.
```

### 08:962F

Identify the four adjacent ladder handlers in the main player table.

```asm
; Source    M   X   Instruction       Interpretation
08:962F   8   8   LDX $02           ; Read the main state as a byte offset into a table of little-endian words.
08:9631   8   8   JMP ($9634,X)     ; Program bank $08 supplies the high byte. Even offsets $24 through $2A select the four reviewed ladder callers.
```

## Sources

- `XSharp.Gameplay.X2/X2PlayerAnimationControl.cs`
- `XSharp.Gameplay.X2/X2PlayerAnimationClock.cs`
- `XSharp.Tests/X2PlayerAnimationControlTests.cs`
- `XSharp.Tests/X2PlayerAnimationClockTests.cs`
- `XSharp.Tests/Fixtures/X2/x2-player-animation-source.json`
- `XSharp.Tests/Fixtures/X2/player-animation-graphics-events-gap.csv`
- `XSharp.Tests/Fixtures/X2/x2-player-animation-control-source.json`
- `docs/parity/x2-wall-kick-input-source.json`
- `docs/parity/native-code/x2/x2-player-states.md`
- `docs/parity/native-code/x2/x2-weapon-slots.md`

## Open questions

- X2PlayerAnimationControl.Step suppresses advancement when Mode.Ladder has LadderMoving false, before its shooting decrement. The ROM instead takes $B395 to $B39E whenever +$50 is nonnegative, even with +$1D zero. Check how the host supplies LadderMoving for stationary shots and whether horizontal or vertical input changes that mapping. This is a static branch difference, not an observed playback failure.
- Step's expiry switch sends Mode.Turn and Mode.WallKick through phase restoration and advancement. The startup caller at $97AE and wall-kick preparation at $9AE1 use direct replacement. Active wall kick at $9B93 uses phase restoration. Compare zero-timer inputs during each phase before changing the host. Reachability in ordinary play is unverified.
- Step resets shooting to -1 and bias to 73 when entering Mount, TopUp and TopDown. The ROM explicitly stores zero first. In particular, TopUp performs four vertical updates before the direct selector can expire. This difference in intermediate state can converge at the first eligible call. The cited fixture does not cover every entry condition.
- This is a static ROM review and a read of retained fixture events. No new emulator run or host execution was performed. The effect of other sprite sets, exceptional state exits and all combinations of shot allocation and ladder material remains unverified.
