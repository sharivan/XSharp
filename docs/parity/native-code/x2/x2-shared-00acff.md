# X2 — Optional weapon sequence, stage substitution and two attempts

Entry `$00:ACFF` at file offset `$002CFF` in the unheadered image. The optional $0D18 record handler at $00:AA8C uses this player adapter once per visit in substates four through ten. The adapter saves D, writes stage one and checkpoint zero, calls the regular player service, forces $09E9 to $72, forces stage $0E and restores D. It never reloads the original stage or checkpoint. The usual entry has M8/X8, DBR=$06, D=$0D18 and decimal clear. The player temporarily selects D=$09D8. The adapter returns A=$0E, N and Z from PLD and the caller stack balanced. The initialization path derives the same eight weapon slots as the separate pause gate. Subsequent input and waits are controlled by this record, with up to 150 visits in each active attempt.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Record $0D18 | +$01 | 1 | Outer offset $0C, changing to $0E on completion. | `00:AA57`, `00:A7C6`, `00:AB9F` |
| Record $0D18 | +$02 | 1 | Substate offset from zero through ten. | `00:AA59`, `00:AA8C`, `00:AAB9`, `00:AAE0`, `00:AB0A`, `00:AB2B`, `00:AB6E`, `00:AB94`, `00:ABA1` |
| Record $0D18 | +$34 | 1 | Ramp, setup delay, activity ceiling or final countdown. | `00:AA9F`, `00:AABC`, `00:AACA`, `00:AB02`, `00:AB0D`, `00:AB27`, `00:AB5A`, `00:AB6A`, `00:AB90`, `00:AB99` |
| Record $0D18 | +$35 | 1 | Remaining attempts, initialized to two. | `00:AB06`, `00:AB64` |
| Record $0D18 | +$36 | 1 | Original stage before substitution. | `00:A857`, `00:AB72`, `00:AC65` |
| Record $0D18 | +$3F | 1 | Local stage copy for the weapon lookup. | `00:AC67`, `00:AC95` |
| Player $09D8 | +$05 | 2 | Integer X initialized to 64. | `00:AAF3`, `00:ACE2` |
| Player $09D8 | +$08 | 2 | Integer Y clamped only above 160. | `00:AAEB`, `00:AAF0`, `00:ACE7` |
| Player $09D8 | +$11 | 1 | Forced post-update value $72. | `00:AAD5`, `00:AD0E` |
| Player $09D8 | +$22 | 2 | Previous X updated on the clamp. | `00:AAF6` |
| Player $09D8 | +$27 | 1 | Raw health byte initialized to sixteen. | `00:AC93` |
| Player $09D8 | +$2B | 1 | Set to four on the clamp. | `00:AAFD` |
| Player $09D8 | +$33 | 1 | Weapon selector, twice the ordinary one-based slot. | `00:AC9D`, `00:ACB3`, `00:AB16`, `00:AB30`, `00:AB46`, `00:AB83` |
| Player $09D8 | +$35 | 1 | Activity gate checked before consuming the timeout. | `00:AB55` |
| Player $09D8 | +$36 | 2 | Held word. The sequence varies its upper byte. | `00:ACE9`, `00:AB1F`, `00:AB3D`, `00:AB4F`, `00:AB5E` |
| Player $09D8 | +$38 | 2 | Previous word. High bits are forced with the held word. | `00:ACEB`, `00:AB22`, `00:AB40`, `00:AB52`, `00:AB61` |
| Player $09D8 | +$3A | 2 | Edge word. High byte rises to $40 then clears. | `00:ACED`, `00:AB13`, `00:AB43` |
| Player $09D8 | +$67 | 1 | Per-slot parameter value. | `00:ACBA` |
| Low WRAM | $1FAD | 1 | Original stage saved once. Each adapter call brackets the player with one and $0E. | `00:A854`, `00:A85C`, `00:AC6B`, `00:ACFB`, `00:AD02`, `00:AD13` |
| Low WRAM | $1FB4 | 1 | Checkpoint set to zero, never restored by this adapter. | `00:AC6E`, `00:AD05` |
| Low WRAM | $1FB9 + selector | 1 | Set all bits including acquisition bit six checked by the pause gate. | `00:ACA2` |
| Low WRAM | $00CB..00CD | 3 | Three equal display shadows receiving the ramp. | `00:AAA1`, `00:AAA4`, `00:AAA7`, `00:AAC0`, `00:AAC3`, `00:AAC6` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:A7FF` | `8C AA` | `00` | `00:AA8C` | `00:A7C8` | Outer entry $0C. The following offset $0E is the terminal handler in x2-boss-victory. |
| `00:AA91` | `9D AA` | `00` | `00:AA9D` | `00:AA8E` | Set up the ramp. |
| `00:AA93` | `BC AA` | `00` | `00:AABC` | `00:AA8E` | Run the ramp and initialize the player. |
| `00:AA95` | `E3 AA` | `00` | `00:AAE3` | `00:AA8E` | Wait for unsigned Y above 160. |
| `00:AA97` | `0D AB` | `00` | `00:AB0D` | `00:AA8E` | Countdown to an input edge. |
| `00:AA99` | `30 AB` | `00` | `00:AB30` | `00:AA8E` | Hold or complete an attempt. |
| `00:AA9B` | `99 AB` | `00` | `00:AB99` | `00:AA8E` | Final countdown. |
| `00:A7CC` | `59 D8 00` | encoded | `00:D859` | `00:A7CB` | The camera service forces word A on entry and returns byte A even after the $AAEE branch. |
| `00:AAD1` | `63 AC` | `00` | `00:AC63` | `00:AAD0` | Establish player state, weapon and resource selectors. |
| `00:AADB` | `07 EA 00` | encoded | `00:EA07` | `00:AADA` | Register selector $C2 through the task helper in x2-shared-00ea07. |
| `00:AAE4` | `FF AC` | `00` | `00:ACFF` | `00:AAE3` | Run the adapter as a near subroutine, then compare the resulting player Y. |
| `00:AB2E` | `FF AC` | `00` | `00:ACFF` | `00:AB2D` | Tail-call the player adapter. |
| `00:AB7C` | `07 EA 00` | encoded | `00:EA07` | `00:AB7B` | Post the stage-specific task selector. |
| `00:AB97` | `FF AC` | `00` | `00:ACFF` | `00:AB96` | Run the player on every active-attempt route. |
| `00:ABA4` | `FF AC` | `00` | `00:ACFF` | `00:ABA3` | Tail-call the same adapter. |
| `00:AC80` | `28 94 08` | encoded | `08:9428` | `00:AC7F` | Run the normal player initialization under the substituted stage. |
| `00:ACAC` | `07 87 00` | encoded | `00:8707` | `00:ACAB` | Append the selected transfer list. |
| `00:ACC5` | `00 80 01` | encoded | `01:8000` | `00:ACC4` | Use X=$30 and Y=$40 + the player selector for this resource service. |
| `00:ACD8` | `11 80 01` | encoded | `01:8011` | `00:ACD7` | Call the second service with word Y=$0100 + the player selector. |
| `00:AD09` | `28 94 08` | encoded | `08:9428` | `00:AD08` | The ordinary player service saves D and installs $09D8 for its own work. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:9976` | `031976` | `00:AC98` | 9 | 1 | 1 | 9 | Byte offsets indexed by saved stage. The ordinary eight stages use displacements one through eight. Displacement zero is exercised only up to selector formation. |
| `06:AF56` | `032F56` | `00:ACB7` | 9 | 1 | 1 | 9 | Slot parameter indexed by half the player selector. Displacement zero is an independent synthetic boundary probe. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:A854

Earlier initialization retains the original stage in the record.

```asm
; Source    M   X   Instruction       Interpretation
00:A854   8   8   LDA $1FAD
00:A857   8   8   STA $0D4E         ; Save stage as $0D18+$36 before switching.
00:A85A   8   8   LDA #$0E
00:A85C   8   8   STA $1FAD         ; The intermediate context uses stage $0E.
```

### 00:AA51

The preceding handler enters outer offset $0C.

```asm
; Source    M   X   Instruction       Interpretation
00:AA51   8   8   DEC $34           ; Decrement the preceding byte timer.
00:AA53   8   8   BNE $00:AA5B
00:AA55   8   8   LDA #$0C
00:AA57   8   8   STA $01           ; Select offset $0C when it expires.
00:AA59   8   8   STZ $02           ; Restart the inner selector at zero.
00:AA5B   8   8   RTS
```

### 00:A7C6

The existing optional loop dispatches a slot handler, then runs admission.

```asm
; Source    M   X   Instruction       Interpretation
00:A7C6   8   8   LDX $01           ; D=$0D18 after the initial phase and optional input check.
00:A7C8   8   8   JSR ($A7F3,X)     ; Call through the outer table at $A7F3.
00:A7CB   8   8   JSL $00D859       ; The camera service forces word A on entry and returns byte A even after the $AAEE branch.
```

### 00:AA8C

Six local substates.

```asm
; Source    M   X   Instruction       Interpretation
00:AA8C   8   8   LDX $02
00:AA8E   8   8   JMP ($AA91,X)     ; Tail-dispatch using the even byte offset at slot +$02.
```

### 00:AA9D

Seed the display shadows and the descending byte ramp.

```asm
; Source    M   X   Instruction       Interpretation
00:AA9D   8   8   LDA #$1F
00:AA9F   8   8   STA $34           ; Use 31 as both countdown and first value.
00:AAA1   8   8   STA $00CB         ; Start three consecutive shadows at 31.
00:AAA4   8   8   STA $00CC
00:AAA7   8   8   STA $00CD
00:AAAA   8   8   STZ $00C9         ; Clear $C9.
00:AAAD   8   8   LDA #$81
00:AAAF   8   8   STA $00CA         ; Set $CA to $81.
00:AAB2   8   8   LDA #$15
00:AAB4   8   8   STA $00C1         ; Select $15 in $C1.
00:AAB7   8   8   LDA #$02
00:AAB9   8   8   STA $02           ; Advance to the ramp.
00:AABB   8   8   RTS
```

### 00:AABC

Write values 31 through zero on 32 successive visits.

```asm
; Source    M   X   Instruction       Interpretation
00:AABC   8   8   LDA $34
00:AABE   8   8   BMI $00:AACD      ; The following visit sees $FF and leaves this path.
00:AAC0   8   8   STA $00CB         ; Replicate the current value in three shadow bytes.
00:AAC3   8   8   STA $00CC
00:AAC6   8   8   STA $00CD
00:AAC9   8   8   DEC A             ; Decrement after writing, including zero to $FF.
00:AACA   8   8   STA $34
00:AACC   8   8   RTS
```

### 00:AACD

First negative value initializes the player.

```asm
; Source    M   X   Instruction       Interpretation
00:AACD   8   8   STZ $00CA         ; Disable the prior $CA setting.
00:AAD0   8   8   JSR $AC63         ; Establish player state, weapon and resource selectors.
00:AAD3   8   8   LDA #$72
00:AAD5   8   8   STA $09E9         ; Override player +$11 after initialization.
00:AAD8   8   8   LDA #$C2
00:AADA   8   8   JSL $00EA07       ; Register selector $C2 through the task helper in x2-shared-00ea07.
00:AADE   8   8   LDA #$04
00:AAE0   8   8   STA $02           ; Begin the Y threshold wait on the next visit.
00:AAE2   8   8   RTS
```

### 00:AAE3

Substate four. Its branch to RTS skips SEP.

```asm
; Source    M   X   Instruction       Interpretation
00:AAE3   8   8   JSR $ACFF         ; Run the adapter as a near subroutine, then compare the resulting player Y.
00:AAE6   8   8   REP #$20
00:AAE8  16   8   LDA #$00A0
00:AAEB  16   8   CMP $09E0         ; Compare 160 against the unsigned 16-bit Y.
00:AAEE  16   8   BCS $00:AB0C      ; Y at or below 160 returns with M16 and C set. Equality also sets Z.
00:AAF0  16   8   STA $09E0         ; Clamp only if Y is greater.
00:AAF3  16   8   LDA $09DD
00:AAF6  16   8   STA $09FA         ; Retain the current player X in the previous-position field.
00:AAF9  16   8   SEP #$20
00:AAFB   8   8   LDA #$04          ; After SEP write four into player +$2B.
00:AAFD   8   8   STA $0A03
00:AB00   8   8   LDA #$3C
00:AB02   8   8   STA $34           ; Initial countdown of sixty visits.
00:AB04   8   8   LDA #$02
00:AB06   8   8   STA $35           ; Two completions are required.
00:AB08   8   8   LDA #$06
00:AB0A   8   8   STA $02           ; Select substate six.
00:AB0C   8   8   RTS               ; Return to $A7CB with M8 on the clamped path or M16 on the waiting path.
```

### 00:AB0D

Substate six. Request the edge on timer expiry.

```asm
; Source    M   X   Instruction       Interpretation
00:AB0D   8   8   DEC $34
00:AB0F   8   8   BNE $00:AB2D      ; A nonzero result skips the input update but still calls the player.
00:AB11   8   8   LDA #$40
00:AB13   8   8   STA $0A13         ; Write $40 to the high edge byte.
00:AB16   8   8   LDA $0A0B
00:AB19   8   8   CMP #$02
00:AB1B   8   8   BNE $00:AB25      ; Only selector two adds the extra held bit here.
00:AB1D   8   8   LDA #$08
00:AB1F   8   8   TSB $0A0F         ; Set bit three in held and previous high bytes without clearing other bits.
00:AB22   8   8   TSB $0A11
00:AB25   8   8   LDA #$96
00:AB27   8   8   STA $34           ; Load the 150-visit ceiling.
00:AB29   8   8   LDA #$08
00:AB2B   8   8   STA $02           ; Enter the active attempt.
00:AB2D   8   8   JMP $ACFF         ; Tail-call the player adapter.
```

### 00:AB30

Substate eight. Hold input while both the activity byte and countdown permit it.

```asm
; Source    M   X   Instruction       Interpretation
00:AB30   8   8   LDA $0A0B
00:AB33   8   8   CMP #$0C
00:AB35   8   8   BEQ $00:AB3B      ; Selector $0C follows the same overwrite as $04.
00:AB37   8   8   CMP #$04
00:AB39   8   8   BNE $00:AB43
00:AB3B   8   8   LDA #$40
00:AB3D   8   8   STA $0A0F         ; Overwrite both high held bytes with $40.
00:AB40   8   8   STA $0A11
00:AB43   8   8   STZ $0A13         ; Clear the high edge every time.
00:AB46   8   8   LDA $0A0B
00:AB49   8   8   CMP #$02
00:AB4B   8   8   BNE $00:AB55
00:AB4D   8   8   LDA #$08          ; Selector $02 preserves other held bits when setting bit three.
00:AB4F   8   8   TSB $0A0F
00:AB52   8   8   TSB $0A11
00:AB55   8   8   LDA $0A0D
00:AB58   8   8   BEQ $00:AB5E      ; A zero activity byte completes immediately, without decrementing the timer.
00:AB5A   8   8   DEC $34
00:AB5C   8   8   BNE $00:AB96      ; If active and time remains, jump to the adapter.
00:AB5E   8   8   STZ $0A0F         ; Clear both held high bytes on either completion path.
00:AB61   8   8   STZ $0A11
00:AB64   8   8   DEC $35           ; Consume one of the two attempts.
00:AB66   8   8   BNE $00:AB72      ; One remaining requests another preparation.
00:AB68   8   8   LDA #$78
00:AB6A   8   8   STA $34           ; The second completion installs a 120-visit final countdown.
00:AB6C   8   8   LDA #$0A
00:AB6E   8   8   STA $02           ; Select the final phase.
00:AB70   8   8   BRA $00:AB96      ; Even the transition visit runs the adapter.
```

### 00:AB72

One retry. Select a new task and countdown.

```asm
; Source    M   X   Instruction       Interpretation
00:AB72   8   8   LDA $36
00:AB74   8   8   CLC
00:AB75   8   8   ADC #$C2          ; Add the saved stage to $C2 in byte arithmetic.
00:AB77   8   8   PEA $0000
00:AB7A   8   8   PLD               ; Use the system direct page for registration.
00:AB7B   8   8   JSL $00EA07       ; Post the stage-specific task selector.
00:AB7F   8   8   PEA $0D18
00:AB82   8   8   PLD               ; Reinstall D=$0D18 before touching the record.
00:AB83   8   8   LDA $0A0B
00:AB86   8   8   CMP #$04
00:AB88   8   8   BEQ $00:AB8E      ; Only player selector $04 doubles the delay.
00:AB8A   8   8   LDA #$3C
00:AB8C   8   8   BRA $00:AB90      ; All others use sixty.
```

### 00:AB8E

Return to substate six after the first attempt.

```asm
; Source    M   X   Instruction       Interpretation
00:AB8E   8   8   LDA #$78          ; Use 120 for selector four.
00:AB90   8   8   STA $34           ; Save the selected delay.
00:AB92   8   8   LDA #$06
00:AB94   8   8   STA $02           ; Return to offset six.
00:AB96   8   8   JMP $ACFF         ; Run the player on every active-attempt route.
```

### 00:AB99

Substate ten. The final player call occurs even after terminal selection.

```asm
; Source    M   X   Instruction       Interpretation
00:AB99   8   8   DEC $34
00:AB9B   8   8   BNE $00:ABA3      ; Keep calling the adapter until the countdown reaches zero.
00:AB9D   8   8   LDA #$0E
00:AB9F   8   8   STA $01           ; Select terminal outer offset $0E for the next dispatch.
00:ABA1   8   8   STZ $02           ; Clear the inner state.
00:ABA3   8   8   JMP $ACFF         ; Tail-call the same adapter.
```

### 00:AC63

One-time initialization. Absolute slot fields and player-relative operands alternate.

```asm
; Source    M   X   Instruction       Interpretation
00:AC63   8   8   SEP #$20
00:AC65   8   8   LDA $36
00:AC67   8   8   STA $3F           ; Copy the saved stage from $0D4E to $0D57.
00:AC69   8   8   LDA #$01
00:AC6B   8   8   STA $1FAD         ; Present stage one and checkpoint zero to the ordinary player.
00:AC6E   8   8   STZ $1FB4
00:AC71   8   8   PEA $09D8
00:AC74   8   8   PLD               ; Install D=$09D8.
00:AC75   8   8   STZ $01           ; Clear three player phase bytes.
00:AC77   8   8   STZ $02
00:AC79   8   8   STZ $03
00:AC7B   8   8   LDA #$10
00:AC7D   8   8   TSB $7E           ; Set bit four of player +$7E.
00:AC7F   8   8   JSL $089428       ; Run the normal player initialization under the substituted stage.
00:AC83   8   8   PEA $09D8
00:AC86   8   8   PLD
00:AC87   8   8   LDA #$40
00:AC89   8   8   STA $69           ; Set player +$69 to $40.
00:AC8B   8   8   STZ $2F           ; Clear player +$2F.
00:AC8D   8   8   LDA #$01
00:AC8F   8   8   STA $64           ; Set player +$64 to one.
00:AC91   8   8   LDA #$10
00:AC93   8   8   STA $27           ; Initialize the raw health byte to sixteen.
00:AC95   8   8   LDX $0D57         ; Index the stage table using the saved stage, independent of the active stage.
00:AC98   8   8   LDA $9976,X       ; Read the offset byte at $06:9976 + stage.
00:AC9B   8   8   INC A
00:AC9C   8   8   INC A
00:AC9D   8   8   STA $33           ; Store that byte plus two as the player weapon selector.
00:AC9F   8   8   TAX
00:ACA0   8   8   LDA #$FF
00:ACA2   8   8   STA $1FB9,X       ; Write $FF at $1FB9 + selector, equivalent to $1FBB + the original offset.
00:ACA5   8   8   LDA $33
00:ACA7   8   8   CLC
00:ACA8   8   8   ADC #$3E          ; Build transfer selector $3E + weapon selector.
00:ACAA   8   8   TAY
00:ACAB   8   8   JSL $008707       ; Append the selected transfer list.
00:ACAF   8   8   PEA $09D8
00:ACB2   8   8   PLD
00:ACB3   8   8   LDA $33
00:ACB5   8   8   LSR A             ; Halve the selector to obtain the one-based slot on the eight ordinary stages.
00:ACB6   8   8   TAX
00:ACB7   8   8   LDA $AF56,X       ; Read the slot parameter from $06:AF56.
00:ACBA   8   8   STA $67           ; Publish it at player +$67.
00:ACBC   8   8   LDX #$30
00:ACBE   8   8   LDA $33
00:ACC0   8   8   CLC
00:ACC1   8   8   ADC #$40
00:ACC3   8   8   TAY
00:ACC4   8   8   JSL $018000       ; Use X=$30 and Y=$40 + the player selector for this resource service.
00:ACC8   8   8   PEA $09D8
00:ACCB   8   8   PLD
00:ACCC   8   8   REP #$31          ; Widen both registers and clear carry before extracting the selector.
00:ACCE  16  16   LDA $33
00:ACD0  16  16   AND #$00FF
00:ACD3  16  16   ADC #$0100
00:ACD6  16  16   TAY
00:ACD7  16  16   JSL $018011       ; Call the second service with word Y=$0100 + the player selector.
00:ACDB  16  16   PEA $09D8
00:ACDE  16  16   PLD
00:ACDF  16  16   LDA #$0040
00:ACE2  16  16   STA $05           ; Place player X at 64.
00:ACE4  16  16   LDA #$0000
00:ACE7  16  16   STA $08           ; Set player Y to zero.
00:ACE9  16  16   STZ $36           ; Clear the three input words.
00:ACEB  16  16   STZ $38
00:ACED  16  16   STZ $3A
00:ACEF  16  16   SEP #$30
00:ACF1   8   8   LDA #$01
00:ACF3   8   8   STA $7C           ; Set player +$7C to one.
00:ACF5   8   8   PEA $0D18
00:ACF8   8   8   PLD               ; Reinstall the intermediate record direct page.
00:ACF9   8   8   LDA #$0E
00:ACFB   8   8   STA $1FAD         ; Force stage $0E. Checkpoint remains zero.
00:ACFE   8   8   RTS
```

### 00:ACFF

Per-visit player adapter.

```asm
; Source    M   X   Instruction       Interpretation
00:ACFF   8   8   PHD               ; Save the entire caller direct page.
00:AD00   8   8   LDA #$01
00:AD02   8   8   STA $1FAD         ; Force stage one.
00:AD05   8   8   STZ $1FB4         ; Force checkpoint zero.
00:AD08   8   8   JSL $089428       ; The ordinary player service saves D and installs $09D8 for its own work.
00:AD0C   8   8   LDA #$72
00:AD0E   8   8   STA $09E9         ; Force player +$11 to $72 even if the player wrote something else.
00:AD11   8   8   LDA #$0E
00:AD13   8   8   STA $1FAD         ; Install stage $0E unconditionally. The previous stage was never saved here.
00:AD16   8   8   PLD               ; Restore D and derive N and Z from its word value.
00:AD17   8   8   RTS               ; Return with A=$0E. C and V depend on the player call. No index save in this adapter.
```

## Sources

- `docs/parity/native-code/x2/x2-boss-victory.md`
- `docs/parity/native-code/x2/x2-shared-00ea07.md`
- `docs/parity/native-code/x2/x2-player-states.md`
- `docs/parity/native-code/x2/x2-shared-0081bd.md`
- `docs/parity/native-code/x2/x2-service-00d834.md`
- `docs/parity/native-code/x2/x2-shared-008707.md`
- `docs/parity/native-code/x2/x2-pause-return.md`
- `XSharpShared/Engine/Menus/NativeStageExitRules.cs`
- `XSharp/Engine/NativePauseMenu.cs`
- `XSharp/Engine/BaseEngine.cs`
- `tools/parity/test_x2_bank00_services.py`

## Open questions

- For saved stages one through eight the selector divided by two is 3,6,2,8,7,1,5,4. This matches NativeStageExitRules.RequiredWeaponSlot for X2. X1 uses the stage number directly and X3 uses 2,7,6,1,3,4,8,5 in that host helper. HasNativeStageExitWeapon tests ownership. Those checks do not implement this temporary player context, forced inputs or display sequence.
- Each stage regression executes the real initialization, then runs the separate $C622 pause test with the resulting flag and variant zero. For stage three a synthetic blank start reaches Y=160 on call 21 and is clamped on call 22. On equality the substate returns with M16. The next $D859 call normalizes M8 before +$33 is read. Test both sides of the unsigned comparison independently with player motion intercepted.
- The table at $06:9976 has a different byte at displacement zero from the pause table. Synthetic index-zero probes stop before using its odd selector or explicitly force player selector zero. Neither is claimed as a live stage. The timeout tests intercept the player to hold $0A0D steady. Verify actual drain, exit input, resource timing and other actors before treating those bounds as presentation durations.
