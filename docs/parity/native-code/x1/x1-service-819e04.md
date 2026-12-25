# X1 — Dash exits, collision record timing and jump clearance

In X1 header revision $00, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1, $81:9E04 only restores the ordinary collision record. A jump edge first checks overhead materials with the outgoing dash geometry. At Y minus 20 pixels it tests center, X plus 9 and X minus 9 in order. The first masked value at least $34 terminates sampling even when equipment bit 0 permits that value ($3C). An accepted jump therefore wins over missing support. Both the jump and unsupported exits restore $A552 before requesting their actions and bypass +$52 decrement. A blocked or released grounded dash requests recovery instead. Timeout uses the same recovery request after movement. Recovery restores $A552, resets the speed magnitude and starts +$4E on its first controller call. These distinctions separate the time of a controller request from the time of the collision record switch.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player direct page $0BA8 | +$02 | 1 | Action byte. Dash $14 can request jump $06, fall $08 or recovery $20. | `81:95E8`, `81:9648`, `81:965C`, `81:970D` |
| Player direct page $0BA8 | +$03 | 1 | Substate. Each request clears this byte. The recovery handler increments it once on entry. | `81:89A0`, `81:89A4`, `81:964A`, `81:965E`, `81:970F` |
| Player direct page $0BA8 | +$20 | 2 | Little-endian record offset read with 16-bit X. The dash record is $BB38 and ordinary geometry is $A552. Absolute indexed reads assume DBR $86. | `81:8936`, `81:89B0`, `81:9E09`, `84:995A`, `84:9976`, `84:998A` |
| Player direct page $0BA8 | +$29 | 1 | Signed horizontal probe displacement from integer player X in pixels. Center, positive X, then negative X. Only the probes actually attempted update this byte. | `84:996B`, `84:997F`, `84:9993` |
| Player direct page $0BA8 | +$2A | 1 | Signed vertical displacement from integer player Y, computed once as center Y minus vertical radius minus two pixels. | `84:9966` |
| Player direct page $0BA8 | +$2F | 1 | Both airborne requests write the byte $08 here. No countdown semantics for this byte are assumed. | `81:95E6`, `81:9662` |
| Player direct page $0BA8 | +$31 | 2 | Separate word set to $A597 at dash entry. The ordinary record restoration at $81:9E04 does not write this field. | `81:893B` |
| Player direct page $0BA8 | +$3B | 1 | Upper fresh-input byte. Bit 7 requests jump before the support test. | `81:8955` |
| Player direct page $0BA8 | +$4E | 1 | Recovery countdown measured in recovery updates, seeded to eight at recovery initialization. | `81:89B6`, `81:89D0` |
| Player direct page $0BA8 | +$52 | 1 | Dash movement countdown. Decremented only after position integration. Bit 7 of the result terminates the moving dash, so zero still continues. | `81:8941`, `81:898B` |
| Player direct page $0BA8 | +$55 | 1 | Dash marker set to $10. The jump selector reads it as zero versus nonzero after ordinary collision geometry has been restored. | `81:892A`, `81:95EE` |
| Player direct page $0BA8 | +$5C | 2 | Horizontal speed magnitude in 1/256 pixel per update. Dash and marked jump write $0375. Recovery initialization writes $0178. | `81:8931`, `81:89AB`, `81:9651` |
| Player direct page $0BA8 | +$5E | 1 | Contact snapshot. Bit 2 means support. On the supported path bit 0 or bit 1 is tested against facing before continued motion. | `81:8967`, `81:897B` |
| Collision record at DBR:X, X from player +$20 | +$05 | 1 | Signed center X displacement in pixels. Zero in $86:BB38 and $86:A552. | `84:9968`, `84:9978`, `84:998C` |
| Collision record at DBR:X, X from player +$20 | +$06 | 1 | Signed center Y displacement in pixels. Both records use $FF (-1). | `84:995C` |
| Collision record at DBR:X, X from player +$20 | +$07 | 1 | Unsigned horizontal half extent. Dash uses nine pixels, ordinary geometry seven. The helper tests both signs independent of facing. | `84:997C`, `84:9990` |
| Collision record at DBR:X, X from player +$20 | +$08 | 1 | Vertical half extent in pixels. Both records store $11 (17). | `84:9960` |
| Absolute low WRAM | $1F99 | 1 | Equipment bit 0 allows material $3C when this is the first qualifying sample. Other bits do not affect this branch. | `84:99A4` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `81:895C` | `58 99 84` | encoded | `84:9958` | `81:895B` | Far call to the three-position overhead check before changing the dash record. |
| `81:8962` | `04 9E` | `81` | `81:9E04` | `81:8961` | Dash jump restores the ordinary record. |
| `81:8965` | `E2 95` | `81` | `81:95E2` | `81:8964` | After the record switch request jump. |
| `81:896E` | `04 9E` | `81` | `81:9E04` | `81:896D` | Losing support restores the same record. |
| `81:8971` | `58 96` | `81` | `81:9658` | `81:8970` | After the record switch request fall. |
| `81:8980` | `1A 9D` | `81` | `81:9D1A` | `81:897F` | Origin-dependent hold test. |
| `81:8985` | `09 97` | `81` | `81:9709` | `81:8984` | Release or forward contact enters recovery without movement. |
| `81:8988` | `3E 82 82` | encoded | `82:823E` | `81:8987` | Horizontal position integration on a continued dash. |
| `81:8990` | `09 97` | `81` | `81:9709` | `81:898F` | Expiration enters recovery after a movement. |
| `81:89D7` | `CC 95` | `81` | `81:95CC` | `81:89D6` | Request idle at the end of recovery. |
| `81:9656` | `2A 99` | `81` | `81:992A` | `81:9655` | Load the jump action vector after setting the magnitude. |
| `84:996E` | `A4 90` | `84` | `84:90A4` | `84:996D` | Sample the center from the current direct page. |
| `84:9982` | `A4 90` | `84` | `84:90A4` | `84:9981` | Sample the positive X offset. |
| `84:9996` | `A4 90` | `84` | `84:90A4` | `84:9995` | Sample the negative X offset. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 81:8928

Prepare the outgoing dash geometry, speed and movement timer.

```asm
; Source    M   X   Instruction       Interpretation
81:8928   8   8   LDA #$10
81:892A   8   8   STA $55           ; Set the dash marker to $10 before the jump and support tests.
81:892C   8   8   REP #$20          ; Widen only A. X and Y remain byte registers.
81:892E  16   8   LDA #$0375
81:8931  16   8   STA $5C           ; Write $0375 as the movement magnitude.
81:8933  16   8   LDA #$BB38
81:8936  16   8   STA $20           ; Install $BB38 in the world collision record pointer at +$20.
81:8938  16   8   LDA #$A597
81:893B  16   8   STA $31           ; Store $A597 in a separate word. The exit helper does not change +$31.
81:893D  16   8   SEP #$20          ; Restore the byte accumulator used by the controller.
81:893F   8   8   LDA #$20
81:8941   8   8   STA $52           ; Initialize +$52 to $20. This is separate from the marker at +$55.
```

### 81:8955

A fresh jump can leave dash before the support test.

```asm
; Source    M   X   Instruction       Interpretation
81:8955   8   8   LDA $3B
81:8957   8   8   BIT #$80          ; Test bit 7 of the fresh upper input byte.
81:8959   8   8   BEQ $81:8967      ; No jump edge goes straight to the floor test.
81:895B   8   8   JSL $849958       ; Call the overhead material check with the outgoing record still selected. It returns with 8-bit A and indexes.
81:895F   8   8   BCS $81:8967      ; Carry set rejects the jump, then the floor test still runs.
81:8961   8   8   JSR $9E04         ; On success restore the ordinary record before changing action.
81:8964   8   8   JMP $95E2         ; Tail-jump to the jump request. No movement or duration decrement intervenes.
```

### 81:8967

The unsupported exit shares only the record restoration with the jump exit.

```asm
; Source    M   X   Instruction       Interpretation
81:8967   8   8   LDA $5E
81:8969   8   8   BIT #$04          ; Test the retained floor bit.
81:896B   8   8   BNE $81:8973      ; With support, proceed to the forward-contact and hold tests.
81:896D   8   8   JSR $9E04         ; Without support, restore the ordinary record on this same controller call.
81:8970   8   8   JMP $9658         ; Transfer to the fall request, bypassing the movement countdown.
```

### 81:8973

The grounded exit takes a different path.

```asm
; Source    M   X   Instruction       Interpretation
81:8973   8   8   LDA #$01
81:8975   8   8   BIT $69
81:8977   8   8   BVS $81:897B      ; Facing bit $40 keeps the Right mask $01. Otherwise use Left $02.
81:8979   8   8   LDA #$02
81:897B   8   8   BIT $5E           ; Compare the chosen direction with the contact snapshot.
81:897D   8   8   BNE $81:8984      ; A matching side contact bypasses the input check.
81:897F   8   8   JSR $9D1A         ; Evaluate the hold rule for the current dash origin.
81:8982   8   8   BNE $81:8987      ; A nonzero result allows movement.
81:8984   8   8   JMP $9709         ; Blocked or released dash requests recovery directly. There is no call to $81:9E04 on this branch.
```

### 81:8987

Only a moving dash spends one count of +$52.

```asm
; Source    M   X   Instruction       Interpretation
81:8987   8   8   JSL $82823E       ; Integrate signed horizontal velocity before testing duration.
81:898B   8   8   DEC $52           ; Decrement the byte after movement.
81:898D   8   8   BPL $81:8992      ; A nonnegative result, including zero, continues the dash.
81:898F   8   8   JMP $9709         ; A negative result requests recovery. Starting at $20, uninterrupted motion reaches $FF on step 33.
```

### 81:89A0

The first recovery call restores the record separately and starts its own timer.

```asm
; Source    M   X   Instruction       Interpretation
81:89A0   8   8   LDX $03
81:89A2   8   8   BNE $81:89C1      ; Any nonzero substate skips these initialization writes.
81:89A4   8   8   INC $03           ; Mark initialization complete.
81:89A6   8   8   REP #$20          ; Use word stores for the magnitude and record.
81:89A8  16   8   LDA #$0178
81:89AB  16   8   STA $5C           ; Reset the magnitude to $0178.
81:89AD  16   8   LDA #$A552
81:89B0  16   8   STA $20           ; Install $A552 directly. Unlike the two airborne exits, recovery changes the record at initialization.
81:89B2  16   8   SEP #$20          ; Use bytes again.
81:89B4   8   8   LDA #$08
81:89B6   8   8   STA $4E           ; Start the separate recovery countdown at eight.
```

### 81:89D0

Recovery expiration consumes its own timer.

```asm
; Source    M   X   Instruction       Interpretation
81:89D0   8   8   DEC $4E           ; This decrement is reached on the entry update as well.
81:89D2   8   8   BNE $81:89D9      ; A nonzero remainder permits further input checks.
81:89D4   8   8   STZ $4F           ; Expiration clears the walking resume window.
81:89D6   8   8   JMP $95CC         ; Request idle on expiration.
```

### 81:95E2

Jump selection distinguishes the dash marker from the current action.

```asm
; Source    M   X   Instruction       Interpretation
81:95E2   8   8   SEP #$30          ; Force 8-bit widths.
81:95E4   8   8   LDA #$08
81:95E6   8   8   STA $2F           ; Set +$2F to eight.
81:95E8   8   8   LDA $02
81:95EA   8   8   CMP #$04
81:95EC   8   8   BEQ $81:9614      ; Walking ($04) has a separate branch. The outgoing dash action is $14.
81:95EE   8   8   LDA $55           ; Read the marker left intact by $81:9E04.
81:95F0   8   8   BNE $81:9646      ; A nonzero marker selects the $0375 air speed branch.
```

### 81:9646

The marked jump path requests action $06 with the dash magnitude.

```asm
; Source    M   X   Instruction       Interpretation
81:9646   8   8   LDA #$06
81:9648   8   8   STA $02           ; Select jump.
81:964A   8   8   STZ $03           ; Reset its substate.
81:964C   8   8   REP #$20          ; Widen A for the magnitude.
81:964E  16   8   LDA #$0375
81:9651  16   8   STA $5C           ; Preserve dash-scale movement by writing $0375 explicitly.
81:9653  16   8   SEP #$20          ; Restore byte A before the next call.
81:9655   8   8   JMP $992A         ; Tail-jump to the action vector loader. The jump controller itself has not been dispatched here.
```

### 81:9658

The unsupported exit requests fall without replacing the movement magnitude.

```asm
; Source    M   X   Instruction       Interpretation
81:9658   8   8   SEP #$30          ; Normalize both widths to eight bits.
81:965A   8   8   LDA #$08
81:965C   8   8   STA $02           ; Set action $08.
81:965E   8   8   STZ $03           ; Reset its substate for later initialization.
81:9660   8   8   LDA #$08
81:9662   8   8   STA $2F           ; Set +$2F to eight. This path leaves +$52 and +$55 untouched.
81:9664   8   8   RTS
```

### 81:9709

Grounded recovery request changes the controller before the hull.

```asm
; Source    M   X   Instruction       Interpretation
81:9709   8   8   SEP #$30          ; Use byte stores.
81:970B   8   8   LDA #$20
81:970D   8   8   STA $02           ; Select action $20.
81:970F   8   8   STZ $03           ; Clear the substate and return without rewriting +$20, +$52 or +$4E.
81:9711   8   8   RTS
```

### 81:9E04

The common airborne dash-exit helper has one memory write.

```asm
; Source    M   X   Instruction       Interpretation
81:9E04   8   8   REP #$20          ; REP widens A only. Both reviewed callers arrive with 8-bit X and Y.
81:9E06  16   8   LDA #$A552        ; Load the ordinary collision record offset $A552.
81:9E09  16   8   STA $20           ; Overwrite the whole little-endian pointer at +$20 and +$21. There are no action, timer or speed writes here.
81:9E0B  16   8   SEP #$20          ; Return A to byte mode without changing index width.
81:9E0D   8   8   RTS               ; Return to the caller that chooses jump or fall.
```

### 84:9958

Test the center two pixels above the current world collision box.

```asm
; Source    M   X   Instruction       Interpretation
84:9958   8   8   REP #$10          ; Widen only the indexes for the pointer read. A remains a byte.
84:995A   8  16   LDX $20           ; Read the word at player +$20. Indexed absolute loads use DBR, assumed $86 for these player records.
84:995C   8  16   LDA $0006,X       ; Start with the signed vertical center offset at record +$06.
84:995F   8  16   SEC
84:9960   8  16   SBC $0008,X       ; Subtract the vertical half extent at record +$08.
84:9963   8  16   SEC               ; Set carry again so the extra two-pixel subtraction has no incoming borrow.
84:9964   8  16   SBC #$02
84:9966   8  16   STA $2A           ; Store the signed vertical sample offset. Both reviewed records yield $EC, or -20 pixels.
84:9968   8  16   LDA $0005,X       ; Read the horizontal center offset from record +$05.
84:996B   8  16   STA $29           ; Store the center X sample offset.
84:996D   8  16   JSR $90A4         ; Sample using the player direct page. The sampler saves and restores status, X and D. All three calls enter with 8-bit A and 16-bit indexes.
84:9970   8  16   AND #$3F          ; Retain the low six material bits.
84:9972   8  16   CMP #$34
84:9974   8  16   BCS $84:999C      ; Unsigned material $34 or higher skips both remaining probes. Carry and A survive SEP at the common decision.
```

### 84:9976

Only a center material below $34 permits the positive X sample.

```asm
; Source    M   X   Instruction       Interpretation
84:9976   8  16   LDX $20           ; Reload the same record. A is still a byte and indexes remain 16-bit.
84:9978   8  16   LDA $0005,X
84:997B   8  16   CLC
84:997C   8  16   ADC $0007,X       ; Add record +$07 to +$05 without mirroring for facing.
84:997F   8  16   STA $29           ; Set the horizontal sample to +9 for dash or +7 for ordinary geometry. Reuse the same Y.
84:9981   8  16   JSR $90A4         ; Read material at the positive X sample.
84:9984   8  16   AND #$3F          ; Discard both upper material bits.
84:9986   8  16   CMP #$34
84:9988   8  16   BCS $84:999C      ; The first value reaching $34 or above decides the result. Skip negative X in that case.
```

### 84:998A

If both earlier samples were below the threshold, test negative X.

```asm
; Source    M   X   Instruction       Interpretation
84:998A   8  16   LDX $20           ; Reload the record with 16-bit X.
84:998C   8  16   LDA $0005,X
84:998F   8  16   SEC
84:9990   8  16   SBC $0007,X       ; Subtract the horizontal radius from the center.
84:9993   8  16   STA $29           ; Set the offset to -9 pixels for dash or -7 for ordinary geometry.
84:9995   8  16   JSR $90A4         ; Perform the third and last read.
84:9998   8  16   AND #$3F          ; Reduce to six bits.
84:999A   8  16   CMP #$34          ; Carry reports whether this final material is at least $34.
```

### 84:999C

Classify the first threshold hit, with one equipment exception.

```asm
; Source    M   X   Instruction       Interpretation
84:999C   8  16   SEP #$10          ; Restore 8-bit X and Y without changing carry. A is already 8-bit.
84:999E   8   8   BCC $84:99AE      ; If every sample was below $34, return carry clear directly.
84:99A0   8   8   CMP #$3C          ; Only hit material $3C can be accepted.
84:99A2   8   8   BNE $84:99AD      ; Other hits go to the explicit carry-set return.
84:99A4   8   8   LDA $1F99         ; Read the equipment byte only on a $3C hit.
84:99A7   8   8   BIT #$01
84:99A9   8   8   BEQ $84:99AD      ; A clear bit 0 rejects the jump.
84:99AB   8   8   CLC               ; With bit 0 set accept this hit without sampling any remaining positions.
84:99AC   8   8   RTL               ; Return carry clear to the dash controller.
```

### 84:99AD

Reject a blocking material, or share the final return with the all-clear path.

```asm
; Source    M   X   Instruction       Interpretation
84:99AD   8   8   SEC               ; Set carry for a rejected hit.
84:99AE   8   8   RTL               ; A branch from $84:999E enters here directly and retains clear carry.
```

## Sources

- `docs/parity/x1-collision-regression/source.json`
- `docs/parity/iceless/ground-jump-source.json`
- `docs/parity/iceless/ceiling-source.json`
- `docs/parity/command-dash/README.md`
- `MegaEDXCore/Research/mmx1-slope-contact.json`
- `XSharp/Engine/Entities/Player.cs`

## Open questions

- Static analysis only. The ordinary player data bank is assumed to be $86 from reset setup at $80:801E. The two record layouts were read at $86:BB38 and $86:A552. Dynamic bank changes and competing writes by other actors were not traced.
- Player.OnThink in XSharp/Engine/Entities/Player.cs uses !BlockedUp in jumpBeforeSupportLoss. That property combines contact sources. This review has not established that it reproduces the native order or the early exit on permitted material $3C. For a discriminating test place $3C at center with bit 0 set and $34 at X plus 9, then interchange the two materials. Only the first arrangement permits the dash jump under this native check.
- The pre-jump check at $84:9958 is distinct from the later collision pass described in docs/parity/iceless/ceiling-source.json. No claim is made about the eventual collision result, actual movement in a stage, or a measured XSharp discrepancy.
