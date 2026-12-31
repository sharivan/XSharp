# X1 — Sky Claw player placement, facing and final release

The four bank $87 jumps belong to regular actor $49. Each reaches the same short return through the carry table. As long as the low seven player HP bits are nonzero, the service sets integer Y to body Y + 16, sets integer X to body X + 6 for $0BB9 bit six clear or body X - 6 for bit six set, then copies the low script bit to $0BC1. Both player fractions survive. The release visit after a blast clears the capture bits first and still calls placement. Recovery after a successful struggle leaves the coordinates alone for all 30 visits. The caller continues with weapon and contact tests regardless of the returned flags.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Sky Claw slot at D | +$01 | 1 | Primary offset. Four schedules destruction. | `87:C387`, `87:C595`, `87:C3EC` |
| Sky Claw slot at D | +$02 | 1 | Secondary offset. Two is dive and four is carry. Destruction distinguishes zero from nonzero. | `87:C3D5`, `87:C635`, `87:C597`, `87:C5A7`, `87:C5D9` |
| Sky Claw slot at D | +$03 | 1 | Even substate index reused by dive and carry. The carry states run from zero through eight. | `87:C462`, `87:C637`, `87:C4D1`, `87:C4E2`, `87:C507`, `87:C54F`, `87:C568`, `87:C5A9` |
| Sky Claw slot at D | +$05 | 2 | Body integer X, sampled after boundary correction. The preceding fractional byte is never copied to the player. | `87:C3B4`, `87:C6DF`, `87:C6CE` |
| Sky Claw slot at D | +$08 | 2 | Body integer Y used as both admission threshold base and attachment base. | `87:C60A`, `87:C6BA` |
| Sky Claw slot at D | +$0B | 1 | Parameter sign selects eight lifts instead of one. Bit zero chooses negative travel velocity. Neither determines the held player's horizontal offset. | `87:C4E6`, `87:C50E`, `87:C510`, `87:C6FE` |
| Sky Claw slot at D | +$0F | 1 | Script flags. Only the low bit is exported to the player. | `87:C6D5`, `87:C6D7` |
| Sky Claw slot at D | +$11 | 1 | Body attributes refreshed before dispatch and masked during the flash. The facing test reads the separate player attributes. | `87:C3D3`, `87:C539` |
| Sky Claw slot at D | +$1A | 2 | Signed X velocity in 1/256 pixel units. Initially +384 or -384 for travel. | `87:C516`, `87:C6EF`, `87:C6F5` |
| Sky Claw slot at D | +$1C | 2 | Upward velocity in 1/256 pixel units. $0200 during lift. | `87:C4F0`, `87:C4F4`, `87:C528` |
| Sky Claw slot at D | +$20 | 2 | Descriptor word changes between capture $D2ED, weapon test $D2F1 and body contact $D2E8. | `87:C61A`, `87:C61E`, `87:C63F`, `87:C643`, `87:C3DC`, `87:C3E0`, `87:C3F6`, `87:C3FA` |
| Sky Claw slot at D | +$26 | 1 | Contact value. Claim probing temporarily clears it. Carry clears it again until escape restores two. | `87:C616`, `87:C63B`, `87:C4F6`, `87:C570` |
| Sky Claw slot at D | +$33 | 1 | Visit countdown. After capture it starts at one or eight, then 60. Blast wait uses four and escape uses 30. | `87:C4EC`, `87:C501`, `87:C51C`, `87:C549`, `87:C553`, `87:C56C`, `87:C588`, `87:C59C` |
| Sky Claw slot at D | +$34 | 1 | Flash interval countdown, reloaded from the previous period. | `87:C524`, `87:C533`, `87:C53D` |
| Sky Claw slot at D | +$35 | 1 | Flash period. Falls from eight to a minimum of two. | `87:C526`, `87:C53B`, `87:C53F`, `87:C547` |
| Sky Claw slot at D | +$36 | 1 | Remaining nonzero new-input words before escape. Starts at 15. | `87:C520`, `87:C562` |
| Sky Claw slot at D | +$37 | 2 | Patrol anchor and claim bit overlap. Setting bit zero can move an even anchor up by one. Clearing it can lower an originally odd anchor by one. The bound uses the full word. | `87:C3B6`, `87:C3BA`, `87:C631`, `87:C6E2`, `87:C591`, `87:C5A5`, `87:C5E4` |
| Player at $0BA8 | +$05 | 2 | $0BAD receives body X plus six for a clear facing bit or minus six for a set bit. Preserve +$04. | `87:C6CE`, `87:C6D0` |
| Player at $0BA8 | +$08 | 2 | $0BB0 receives body Y plus 16. Preserve +$07. The earlier admission test reads it before any write. | `87:C60F`, `87:C6BF` |
| Player at $0BA8 | +$11 | 1 | $0BB9 bit six is sampled by a 16-bit BIT starting one byte earlier at $0BB8. | `87:C6C5`, `87:C6C8` |
| Player at $0BA8 | +$19 | 1 | $0BC1 is overwritten with the low body script bit when player health permits. | `87:C6D7`, `87:C6D9`, `81:818D` |
| Player at $0BA8 | +$27 | 1 | $0BCF player health. Bit seven is ignored for placement. | `87:C6B1`, `87:C6B4`, `87:C6B6` |
| Player at $0BA8 | +$2B | 1 | $0BD3 bits zero and one request the blast path after checking escape. | `87:C578`, `87:C57B`, `87:C57D` |
| Player at $0BA8 | +$3A | 2 | $0BE2 and $0BE3 newly pressed logical input. One or more bits reduce the struggle count by one. | `87:C55A`, `87:C55D`, `87:C560` |
| Player at $0BA8 | +$7E | 1 | $0C26 bit zero is tested and set at admission, then cleared on release. Placement itself does not test it. | `87:C626`, `87:C62E`, `87:C58E`, `87:C5A2`, `87:C5EB` |
| Player at $0BA8 | +$69 | 1 | Desired facing. Bit six set preserves positive walking speed and is merged into +$11. | `81:957C`, `81:9585`, `81:996B`, `81:8193`, `81:8195` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F985` | `34 FB` | `80` | `80:FB34` | `80:D55A` | Bank $80 regular directory at $F8F3 plus twice $49. |
| `80:FB35` | `87 C3 87` | encoded | `87:C387` | `80:FB34` | Long bridge into Sky Claw. |
| `87:C38C` | `92 C3` | `87` | `87:C392` | `87:C389` | Initialization. |
| `87:C38E` | `C5 C3` | `87` | `87:C3C5` | `87:C389` | Body update. |
| `87:C390` | `D9 C5` | `87` | `87:C5D9` | `87:C389` | Destruction. |
| `87:C406` | `62 C4` | `87` | `87:C462` | `87:C3D7` | Secondary offset two selects the dive. |
| `87:C408` | `D1 C4` | `87` | `87:C4D1` | `87:C3D7` | Secondary offset four selects carry and pushes the short return address. |
| `87:C467` | `6F C4` | `87` | `87:C46F` | `87:C464` | Begin descent. |
| `87:C469` | `86 C4` | `87` | `87:C486` | `87:C464` | Descend. |
| `87:C46B` | `A4 C4` | `87` | `87:C4A4` | `87:C464` | Wait and probe. |
| `87:C46D` | `C0 C4` | `87` | `87:C4C0` | `87:C464` | Retreat. |
| `87:C4D6` | `E0 C4` | `87` | `87:C4E0` | `87:C4D3` | First placement. |
| `87:C4D8` | `01 C5` | `87` | `87:C501` | `87:C4D3` | Lift. |
| `87:C4DA` | `33 C5` | `87` | `87:C533` | `87:C4D3` | Travel. |
| `87:C4DC` | `88 C5` | `87` | `87:C588` | `87:C4D3` | Blast wait. |
| `87:C4DE` | `9C C5` | `87` | `87:C59C` | `87:C4D3` | Recovery without placement. |
| `87:C4FF` | `B1 C6` | `87` | `87:C6B1` | `87:C4FE` | Carry setup uses a two-byte JMP operand in program bank $87. |
| `87:C531` | `B1 C6` | `87` | `87:C6B1` | `87:C530` | Lift uses a two-byte JMP operand in program bank $87. |
| `87:C586` | `B1 C6` | `87` | `87:C6B1` | `87:C585` | Travel uses a two-byte JMP operand in program bank $87. |
| `87:C59A` | `B1 C6` | `87` | `87:C6B1` | `87:C599` | Blast wait and final release uses a two-byte JMP operand in program bank $87. |
| `87:C4A2` | `08 C6` | `87` | `87:C608` | `87:C4A1` | Descending admission probe. |
| `87:C4BE` | `08 C6` | `87` | `87:C608` | `87:C4BD` | Stationary admission probe. |
| `87:C580` | `FF C5` | `87` | `87:C5FF` | `87:C57F` | Apply one step and one script advance. |
| `87:C583` | `DD C6` | `87` | `87:C6DD` | `87:C582` | Test the bound and correct X before placement. |
| `87:C621` | `03 9B 84` | encoded | `84:9B03` | `87:C620` | Capture contact. |
| `87:C4FB` | `07 8F 84` | encoded | `84:8F07` | `87:C4FA` | Select carry script. |
| `87:C529` | `5D 82 82` | encoded | `82:825D` | `87:C528` | Lift. |
| `87:C52D` | `EA 8E 84` | encoded | `84:8EEA` | `87:C52C` | Advance before placement. |
| `87:C556` | `45 A4 84` | encoded | `84:A445` | `87:C555` | Request one blast. |
| `87:C575` | `07 8F 84` | encoded | `84:8F07` | `87:C574` | Select recovery script. |
| `87:C600` | `3E 82 82` | encoded | `82:823E` | `87:C5FF` | Horizontal motion. |
| `87:C604` | `EA 8E 84` | encoded | `84:8EEA` | `87:C603` | Advance before the anchor check. |
| `87:C6F8` | `3E 82 82` | encoded | `82:823E` | `87:C6F7` | Undo horizontal overshoot. |
| `87:C3E3` | `43 9B 84` | encoded | `84:9B43` | `87:C3E2` | Weapon check after return. |
| `87:C3FD` | `03 9B 84` | encoded | `84:9B03` | `87:C3FC` | Normal contact. |
| `87:C401` | `B4 80 82` | encoded | `82:80B4` | `87:C400` | Visibility tail. |
| `81:845D` | `76 95` | `81` | `81:9576` | `81:845C` | Sample direction. |
| `81:8469` | `60 99` | `81` | `81:9960` | `81:8468` | Compute the signed speed. |
| `81:846C` | `3E 82 82` | encoded | `82:823E` | `81:846B` | Add that signed speed to world X. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:BA65` | `033A65` | `81:9968` | 6 | 2 | 2 | 12 | Six 8.8 magnitudes at file $033A65. M16/X8 with DBR $86, X is twice the oriented grade from $84:9ACD. A nonzero previous horizontal velocity supplies direction for the grade. At zero, bit 6 of +$11 does. A separate BIT of +$68 uses bit 6 of +$69 for the sign of the new velocity. The vertical word is untouched. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 87:C6B1

Place a live player and publish the low script bit

```asm
; Source    M   X   Instruction       Interpretation
87:C6B1   8   8   LDA $0BCF         ; D still names Sky Claw. Read player health through the low RAM mirror.
87:C6B4   8   8   AND #$7F          ; Mask off bit seven. Both $00 and $80 give zero.
87:C6B6   8   8   BEQ $87:C6DC      ; Return directly without writing Y, X or the script byte. A is zero and C is unchanged.
87:C6B8   8   8   REP #$21          ; Widen A and clear carry. X and Y stay in byte mode.
87:C6BA  16   8   LDA $08           ; Read body integer Y, skipping its fraction.
87:C6BC  16   8   ADC #$0010        ; Add 16 in binary mode with 16-bit wrap.
87:C6BF  16   8   STA $0BB0         ; Replace player integer Y only. Player $0BAF survives.
87:C6C2  16   8   LDA #$0006        ; Default to X plus six.
87:C6C5  16   8   BIT $0BB8         ; Memory BIT in word mode copies bit 14 into V. This is bit six of $0BB9.
87:C6C8  16   8   BVC $87:C6CD      ; A clear facing bit keeps +6.
87:C6CA  16   8   LDA #$FFFA        ; A set bit selects -6.
87:C6CD  16   8   CLC               ; Discard any carry out of the Y sum.
87:C6CE  16   8   ADC $05           ; Add the chosen signed offset to the body integer X modulo 65536.
87:C6D0  16   8   STA $0BAD         ; Write only player integer X. The fraction at $0BAC is retained.
87:C6D3  16   8   SEP #$20          ; Return A to byte width before accessing the script flags.
87:C6D5   8   8   LDA $0F
87:C6D7   8   8   AND #$01          ; Keep bit zero only. Z reflects that bit and N is clear.
87:C6D9   8   8   STA $0BC1         ; Replace the entire player byte with zero or one. Carry still comes from the X addition.
87:C6DC   8   8   RTS               ; All four jumps reuse the return address pushed at $87:C3D7. Continue at $87:C3DA.
```

### 87:C3B4

Record the patrol anchor before any capture

```asm
; Source    M   X   Instruction       Interpretation
87:C3B4   8   8   LDA $05
87:C3B6   8   8   STA $37           ; Save the low byte of integer X, including bit zero.
87:C3B8   8   8   LDA $06
87:C3BA   8   8   STA $38           ; The next byte completes the anchor word.
87:C3BC   8   8   LDA $0B
87:C3BE   8   8   BPL $87:C3C4      ; A negative parameter selects emergence rather than direct patrol.
87:C3C0   8   8   LDA #$06
87:C3C2   8   8   STA $02           ; Set secondary offset six.
87:C3C4   8   8   RTL
```

### 87:C3C5

Check range before the body can run a substate

```asm
; Source    M   X   Instruction       Interpretation
87:C3C5   8   8   JSL $82806E       ; Range service runs before holding or moving.
87:C3C9   8   8   BCC $87:C3CF      ; Clear carry enters the dispatch.
87:C3CB   8   8   JML $87C6FE       ; Outside the range, take the retirement path.
```

### 87:C3CF

Call the current secondary state and consume its side effects

```asm
; Source    M   X   Instruction       Interpretation
87:C3CF   8   8   LDA $7F8378
87:C3D3   8   8   STA $11           ; Refresh body attributes.
87:C3D5   8   8   LDX $02           ; A held player corresponds to secondary offset four.
87:C3D7   8   8   JSR ($C404,X)     ; Push the only short return address used by the carry dispatch and final placement jump.
87:C3DA   8   8   LDA #$F1          ; Overwrite the returned accumulator immediately. No branch consumes the placement flags.
87:C3DC   8   8   STA $20
87:C3DE   8   8   LDA #$D2
87:C3E0   8   8   STA $21           ; Install $D2F1.
87:C3E2   8   8   JSL $849B43       ; Check weapon interaction after any player movement.
87:C3E6   8   8   BEQ $87:C3F4      ; Zero skips the hit response.
87:C3E8   8   8   BPL $87:C3F0      ; Nonnegative nonzero changes attributes only.
87:C3EA   8   8   LDA #$04
87:C3EC   8   8   STA $01           ; A negative result selects destruction.
87:C3EE   8   8   STZ $02           ; Clear the secondary state to select ordinary destruction.
87:C3F0   8   8   LDA #$0E
87:C3F2   8   8   TRB $11           ; Clear the three marked attribute bits.
87:C3F4   8   8   LDA #$E8
87:C3F6   8   8   STA $20
87:C3F8   8   8   LDA #$D2
87:C3FA   8   8   STA $21           ; Install $D2E8 for body contact.
87:C3FC   8   8   JSL $849B03       ; Player contact follows the weapon test.
87:C400   8   8   JML $8280B4       ; Finish with visibility.
```

### 87:C462

Dive dispatch before the capture attempt

```asm
; Source    M   X   Instruction       Interpretation
87:C462   8   8   LDX $03           ; Read the dive substate as an even byte offset.
87:C464   8   8   JMP ($C467,X)     ; Select from four program-bank words.
```

### 87:C46F

Begin descent

```asm
; Source    M   X   Instruction       Interpretation
87:C46F   8   8   LDA #$02
87:C471   8   8   STA $03           ; Select descending updates.
87:C473   8   8   LDA #$00
87:C475   8   8   STA $1C
87:C477   8   8   LDA #$FE
87:C479   8   8   STA $1D           ; Upward speed $FE00 means two pixels downward.
87:C47B   8   8   LDA #$15
87:C47D   8   8   STA $33           ; Initialize a 21-visit countdown.
87:C47F   8   8   LDA #$01
87:C481   8   8   JSL $848F07       ; Set selector one.
87:C485   8   8   RTS
```

### 87:C486

Test the descent clock before moving

```asm
; Source    M   X   Instruction       Interpretation
87:C486   8   8   DEC $33
87:C488   8   8   BNE $87:C499      ; Twenty nonterminal visits move and test capture.
87:C48A   8   8   LDA #$04
87:C48C   8   8   STA $03           ; The terminal visit changes to the stationary window.
87:C48E   8   8   LDA #$02
87:C490   8   8   JSL $848F07       ; Set selector two.
87:C494   8   8   LDA #$1E
87:C496   8   8   STA $33           ; Load 30 and return without attempting capture.
87:C498   8   8   RTS
```

### 87:C499

Try capture after descending

```asm
; Source    M   X   Instruction       Interpretation
87:C499   8   8   JSL $82825D       ; Advance vertical position.
87:C49D   8   8   JSL $848EEA       ; Advance script.
87:C4A1   8   8   JMP $C608         ; Use the body-phase return address for the capture test.
```

### 87:C4A4

Stationary window and retreat setup

```asm
; Source    M   X   Instruction       Interpretation
87:C4A4   8   8   DEC $33
87:C4A6   8   8   BNE $87:C4B9      ; Only nonterminal visits call the admission helper. A full countdown gives 29 such probes.
87:C4A8   8   8   LDA #$06
87:C4AA   8   8   STA $03           ; Begin retreat.
87:C4AC   8   8   LDA #$15
87:C4AE   8   8   STA $33           ; Prepare 21 upward movements.
87:C4B0   8   8   LDA #$00
87:C4B2   8   8   STA $1C
87:C4B4   8   8   LDA #$02
87:C4B6   8   8   STA $1D           ; Set +$0200 upward and skip capture.
87:C4B8   8   8   RTS
```

### 87:C4B9

Try capture while stationary

```asm
; Source    M   X   Instruction       Interpretation
87:C4B9   8   8   JSL $848EEA       ; Only the script advances.
87:C4BD   8   8   JMP $C608         ; Jump to the same admission helper as descent.
```

### 87:C4C0

Retreat bypasses admission

```asm
; Source    M   X   Instruction       Interpretation
87:C4C0   8   8   DEC $33
87:C4C2   8   8   BNE $87:C4C8      ; Keep retreat active through the penultimate update.
87:C4C4   8   8   STZ $02
87:C4C6   8   8   STZ $03           ; Return to patrol on expiry.
87:C4C8   8   8   JSL $82825D       ; Include the final movement even on expiry.
87:C4CC   8   8   JSL $848EEA       ; Advance the script without placing the player.
87:C4D0   8   8   RTS
```

### 87:C608

Admit a capture without placing the player yet

```asm
; Source    M   X   Instruction       Interpretation
87:C608   8   8   REP #$21          ; Clear carry and widen A.
87:C60A  16   8   LDA $08
87:C60C  16   8   ADC #$0010        ; Use the same +16 offset as the placement service.
87:C60F  16   8   CMP $0BB0         ; Unsigned compare against the player integer Y.
87:C612  16   8   SEP #$20
87:C614   8   8   BCS $87:C645      ; Reject equality as well as a player above the threshold.
87:C616   8   8   STZ $26           ; Zero the contact value temporarily.
87:C618   8   8   LDA #$ED
87:C61A   8   8   STA $20
87:C61C   8   8   LDA #$D2
87:C61E   8   8   STA $21           ; Use descriptor $D2ED for the mouth.
87:C620   8   8   JSL $849B03       ; Require a nonzero result from the common contact routine.
87:C624   8   8   BEQ $87:C639      ; Failure skips the capture writes.
87:C626   8   8   LDA $0C26
87:C629   8   8   LSR A
87:C62A   8   8   BCS $87:C639      ; Skip if another claim has already set player bit zero.
87:C62C   8   8   LDA #$01
87:C62E   8   8   TSB $0C26         ; Set the player capture bit without changing other bits.
87:C631   8   8   TSB $37           ; OR one into the low anchor byte. This also shifts an even anchor one pixel to the right.
87:C633   8   8   LDA #$04
87:C635   8   8   STA $02           ; Request carry for the next secondary dispatch.
87:C637   8   8   STZ $03           ; Begin that state at substate zero.
87:C639   8   8   LDA #$02
87:C63B   8   8   STA $26           ; Restore contact value two, even on a successful claim.
87:C63D   8   8   LDA #$E8
87:C63F   8   8   STA $20
87:C641   8   8   LDA #$D2
87:C643   8   8   STA $21           ; Restore descriptor $D2E8 before returning.
87:C645   8   8   RTS
```

### 87:C4D1

Carry dispatch retains the caller stack

```asm
; Source    M   X   Instruction       Interpretation
87:C4D1   8   8   LDX $03           ; Select zero, two, four, six or eight directly.
87:C4D3   8   8   JMP ($C4D6,X)     ; Indexed JMP pushes nothing. The selected routine shares the return to $C3DA.
```

### 87:C4E0

First placement on carry initialization

```asm
; Source    M   X   Instruction       Interpretation
87:C4E0   8   8   LDA #$02
87:C4E2   8   8   STA $03           ; Next update lifts.
87:C4E4   8   8   LDA #$01
87:C4E6   8   8   LDX $0B
87:C4E8   8   8   BPL $87:C4EC      ; A clear parameter sign bit keeps one lift.
87:C4EA   8   8   LDA #$08
87:C4EC   8   8   STA $33           ; Negative parameters instead select eight lifts.
87:C4EE   8   8   LDA #$00
87:C4F0   8   8   STA $1C
87:C4F2   8   8   LDA #$02
87:C4F4   8   8   STA $1D           ; Set upward velocity to $0200.
87:C4F6   8   8   STZ $26           ; Disable body contact damage during the hold.
87:C4F8   8   8   LDA #$02
87:C4FA   8   8   JSL $848F07       ; Select script two before reading its flags.
87:C4FE   8   8   JMP $C6B1         ; First placement occurs before any lifting movement.
```

### 87:C501

Place after every lift, including the transition to travel

```asm
; Source    M   X   Instruction       Interpretation
87:C501   8   8   DEC $33
87:C503   8   8   BNE $87:C528      ; While time remains, skip horizontal setup but still move up.
87:C505   8   8   LDA #$04
87:C507   8   8   STA $03           ; The final lift prepares substate four.
87:C509   8   8   REP #$31          ; Use word A and indexes for the velocity choice.
87:C50B  16  16   LDX #$0180
87:C50E  16  16   LDA $0B
87:C510  16  16   LSR A             ; Only bit zero of the parameter reaches carry.
87:C511  16  16   BCC $87:C516      ; A clear bit selects +384 subpixels per update.
87:C513  16  16   LDX #$FE80
87:C516  16  16   STX $1A           ; A set bit gives -384.
87:C518  16  16   SEP #$30          ; Restore byte widths before counters and services.
87:C51A   8   8   LDA #$3C
87:C51C   8   8   STA $33           ; Start 60 travel visits.
87:C51E   8   8   LDA #$0F
87:C520   8   8   STA $36           ; Require 15 input edges.
87:C522   8   8   LDA #$08
87:C524   8   8   STA $34
87:C526   8   8   STA $35           ; Both flash counters start at eight.
87:C528   8   8   JSL $82825D       ; Subtract the upward velocity before placement.
87:C52C   8   8   JSL $848EEA       ; Advance the script before sampling its low flag.
87:C530   8   8   JMP $C6B1         ; Jump with byte A and indexes.
```

### 87:C533

Prioritize timeout over travel and escape

```asm
; Source    M   X   Instruction       Interpretation
87:C533   8   8   DEC $34
87:C535   8   8   BNE $87:C549      ; Skip the attribute pulse while the flash count remains nonzero.
87:C537   8   8   LDA #$0E
87:C539   8   8   TRB $11           ; Clear attribute bits one to three.
87:C53B   8   8   LDA $35
87:C53D   8   8   STA $34           ; Reload the old period before shortening it.
87:C53F   8   8   DEC $35
87:C541   8   8   LDA $35
87:C543   8   8   CMP #$01
87:C545   8   8   BNE $87:C549      ; Leave values other than one unchanged.
87:C547   8   8   INC $35           ; Clamp the period back to two on reaching one.
87:C549   8   8   DEC $33
87:C54B   8   8   BNE $87:C55A      ; Only the first 59 visits can move and test escape when starting at 60.
87:C54D   8   8   LDA #$06
87:C54F   8   8   STA $03           ; On expiry or a side obstruction, enter the blast wait.
87:C551   8   8   LDA #$04
87:C553   8   8   STA $33           ; Start four visits even if no child slot is available.
87:C555   8   8   JSL $84A445       ; Request the blast once.
87:C559   8   8   RTS               ; Bypass placement and return to the common weapon check.
```

### 87:C55A

Travel and the escape selection visit

```asm
; Source    M   X   Instruction       Interpretation
87:C55A   8   8   LDA $0BE2
87:C55D   8   8   ORA $0BE3         ; Combine both newly pressed input bytes.
87:C560   8   8   BEQ $87:C578      ; Zero input preserves the struggle counter.
87:C562   8   8   DEC $36
87:C564   8   8   BNE $87:C578      ; A nonzero word counts once regardless of how many bits changed.
87:C566   8   8   LDA #$08
87:C568   8   8   STA $03           ; The fifteenth qualifying visit selects recovery.
87:C56A   8   8   LDA #$1E
87:C56C   8   8   STA $33           ; Initialize 30 recovery visits.
87:C56E   8   8   LDA #$02
87:C570   8   8   STA $26           ; Restore body contact now.
87:C572   8   8   LDA #$01
87:C574   8   8   JSL $848F07       ; Initialize script one before testing side flags.
87:C578   8   8   LDA $0BD3
87:C57B   8   8   BIT #$03
87:C57D   8   8   BNE $87:C54D      ; Either side bit overrides a newly selected recovery and bypasses placement.
87:C57F   8   8   JSR $C5FF         ; Move and advance the script even on a successful escape selection.
87:C582   8   8   JSR $C6DD         ; Apply the anchor limit before using body X.
87:C585   8   8   JMP $C6B1         ; Place once more before the first recovery visit.
```

### 87:C588

Post-blast attachment through the release visit

```asm
; Source    M   X   Instruction       Interpretation
87:C588   8   8   DEC $33
87:C58A   8   8   BNE $87:C599      ; The first three visits go straight to placement.
87:C58C   8   8   LDA #$01
87:C58E   8   8   TRB $0C26         ; Visit four clears player claim bit zero before placement.
87:C591   8   8   TRB $37           ; Clear the same bit in the anchor.
87:C593   8   8   LDA #$04
87:C595   8   8   STA $01           ; Request primary destruction.
87:C597   8   8   STA $02           ; A nonzero secondary suppresses the ordinary explosion.
87:C599   8   8   JMP $C6B1         ; Even after clearing both bits, jump to placement. Only masked health can veto the writes here.
```

### 87:C59C

Recovery does not call the held-position service

```asm
; Source    M   X   Instruction       Interpretation
87:C59C   8   8   DEC $33
87:C59E   8   8   BNE $87:C5AB      ; For 29 visits keep both claim bits set and continue the script.
87:C5A0   8   8   LDA #$01
87:C5A2   8   8   TRB $0C26         ; On visit 30 clear player bit zero.
87:C5A5   8   8   TRB $37           ; Clear the low anchor bit.
87:C5A7   8   8   STZ $02
87:C5A9   8   8   STZ $03           ; Reset both dispatch levels to patrol.
87:C5AB   8   8   JSL $848EEA       ; Advance on the release visit too, without writing player X or Y.
87:C5AF   8   8   RTS
```

### 87:C5FF

Horizontal step shared by travel and patrol

```asm
; Source    M   X   Instruction       Interpretation
87:C5FF   8   8   JSL $82823E       ; Apply signed velocity to the 24-bit X position.
87:C603   8   8   JSL $848EEA       ; Advance script once before testing the bound.
87:C607   8   8   RTS
```

### 87:C6DD

Correct the travel position before attaching the player

```asm
; Source    M   X   Instruction       Interpretation
87:C6DD   8   8   REP #$20
87:C6DF  16   8   LDA $05           ; Use integer X only.
87:C6E1  16   8   SEC
87:C6E2  16   8   SBC $37           ; Subtract the full anchor word, including its capture bit.
87:C6E4  16   8   BPL $87:C6EA      ; If negative, take the two's complement magnitude.
87:C6E6  16   8   EOR #$FFFF
87:C6E9  16   8   INC A
87:C6EA  16   8   CMP #$0040        ; Compare the magnitude to 64.
87:C6ED  16   8   BCC $87:C6FB      ; Accept only distances below 64.
87:C6EF  16   8   LDA $1A
87:C6F1  16   8   EOR #$FFFF
87:C6F4  16   8   INC A
87:C6F5  16   8   STA $1A           ; At or beyond the boundary reverse the signed velocity.
87:C6F7  16   8   JSL $82823E       ; Undo the outward step with a second integration, without a second script advance.
87:C6FB  16   8   SEP #$20          ; Both exits restore byte A.
87:C6FD   8   8   RTS
```

### 87:C5D9

Destruction checks the low anchor bit independently

```asm
; Source    M   X   Instruction       Interpretation
87:C5D9   8   8   LDX $02
87:C5DB   8   8   BNE $87:C5E1      ; Skip the ordinary explosion after the post-blast wait.
87:C5DD   8   8   JSL $84A4AB       ; Request the ordinary effect on the zero secondary path.
87:C5E1   8   8   JSR $C646         ; Attempt fragments before testing the anchor.
87:C5E4   8   8   LDA $37
87:C5E6   8   8   LSR A
87:C5E7   8   8   BCC $87:C5EE      ; Only a set low bit requests player cleanup here.
87:C5E9   8   8   LDA #$01
87:C5EB   8   8   TRB $0C26         ; Clear player bit zero without calling placement.
87:C5EE   8   8   JML $87C6FE       ; Release via the parameter-dependent path.
```

### 87:C6FE

Release selector

```asm
; Source    M   X   Instruction       Interpretation
87:C6FE   8   8   LDA $0B           ; Use placement bit seven.
87:C700   8   8   BPL $87:C706      ; Clear chooses the alternate release.
87:C702   8   8   JML $828398       ; Negative parameters take this tail.
```

### 87:C706

Release with clear parameter sign

```asm
; Source    M   X   Instruction       Interpretation
87:C706   8   8   JML $828387       ; Long jump to the other release entry.
```

### 80:D500

Ordinary regular-slot loop establishes byte widths

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20
80:D502  16   8   LDA #$0E68        ; Base of the regular array.
80:D505  16   8   TCD               ; Install each live record as the direct page.
80:D506  16   8   SEP #$30          ; Set both widths to eight before reading status.
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F      ; Skip an unoccupied slot.
80:D50C   8   8   JSR $D546         ; Call the directory path.
80:D50F   8   8   REP #$21          ; Widen A and clear carry regardless of the preceding return width.
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040
80:D515  16   8   CMP #$1228
80:D518  16   8   BCC $80:D505      ; Fifteen records of $40 bytes end below $1228.
80:D51A  16   8   SEP #$30
80:D51C   8   8   RTS
```

### 80:D546

Dispatch regular actor ID $49

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Snapshot integer X.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24           ; Snapshot integer Y.
80:D550  16   8   SEP #$20          ; Return A to byte width.
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Remove the prior high visibility bit.
80:D556   8   8   LDA $0A
80:D558   8   8   ASL A             ; Use twice the regular actor ID.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Fetch the bank $80 bridge word.
```

### 80:FB34

Sky Claw bridge

```asm
; Source    M   X   Instruction       Interpretation
80:FB34   8   8   JSL $87C387       ; Enter bank $87 with D still naming the regular slot.
80:FB38   8   8   RTS               ; Return to the regular walker.
```

### 87:C387

Primary dispatch

```asm
; Source    M   X   Instruction       Interpretation
87:C387   8   8   LDX $01           ; Use a byte offset into the primary table.
87:C389   8   8   JMP ($C38C,X)     ; Offset two selects the active body, four selects destruction.
```

### 81:845C

Establish what the player facing bit means during walking

```asm
; Source    M   X   Instruction       Interpretation
81:845C   8   8   JSR $9576         ; Update the desired facing from horizontal input.
81:845F   8   8   BNE $81:8468      ; With direction held, continue to signed movement.
81:8461   8   8   LDA #$0A
81:8463   8   8   STA $4F
81:8465   8   8   JMP $95CC         ; Without direction enter the idle request.
```

### 81:8468

Apply the signed walking velocity

```asm
; Source    M   X   Instruction       Interpretation
81:8468   8   8   JSR $9960         ; Select the speed sign from the requested facing.
81:846B   8   8   JSL $82823E       ; Add this speed to X.
81:846F   8   8   LDA $7E
81:8471   8   8   BIT #$08
81:8473   8   8   BEQ $81:847B      ; A clear bit three takes the ordinary tail.
81:8475   8   8   LDA $0B9C
81:8478   8   8   LSR A
81:8479   8   8   BCC $81:8480      ; Otherwise test parity for the optional early return.
81:847B   8   8   LDA #$2B
81:847D   8   8   JMP $9536         ; Continue to the walking pose helper.
```

### 81:8480

Alternate walk exit

```asm
; Source    M   X   Instruction       Interpretation
81:8480   8   8   RTS               ; Return without a pose request.
```

### 81:9576

Direction priority

```asm
; Source    M   X   Instruction       Interpretation
81:9576   8   8   LDA $37
81:9578   8   8   BIT #$02
81:957A   8   8   BEQ $81:957F      ; If bit one is clear, try bit zero.
81:957C   8   8   STZ $69           ; Bit one wins when both are set and clears the requested facing.
81:957E   8   8   RTS
```

### 81:957F

Positive facing request

```asm
; Source    M   X   Instruction       Interpretation
81:957F   8   8   BIT #$01
81:9581   8   8   BEQ $81:9587      ; No input leaves the facing unchanged.
81:9583   8   8   LDA #$40
81:9585   8   8   STA $69           ; Bit zero alone requests $40.
81:9587   8   8   RTS
```

### 81:9960

Resolve the facing sign independently of the capture code

```asm
; Source    M   X   Instruction       Interpretation
81:9960   8   8   JSL $849ACD       ; Choose the speed row.
81:9964   8   8   ASL A
81:9965   8   8   TAX
81:9966   8   8   REP #$20
81:9968  16   8   LDA $BA65,X       ; The first six words at $86:BA65 are positive magnitudes of 456, 376, 408, 376, 376 and 376 subpixels.
81:996B  16   8   BIT $68           ; V receives bit six of player +$69.
81:996D  16   8   BVS $81:9973      ; Keep the positive velocity for a set bit.
81:996F  16   8   EOR #$FFFF        ; Negate it for a clear bit.
81:9972  16   8   INC A
81:9973  16   8   STA $1A           ; Write the signed velocity before X integration.
81:9975  16   8   SEP #$20
81:9977   8   8   RTS
```

### 81:818D

Player epilogue commits facing

```asm
; Source    M   X   Instruction       Interpretation
81:818D   8   8   STZ $19           ; Clear player +$19 on this path. The Sky Claw output is transient.
81:818F   8   8   LDA $11
81:8191   8   8   AND #$3F          ; Remove old facing bits from +$11.
81:8193   8   8   ORA $69           ; Merge the same +$69 that controls walking direction.
81:8195   8   8   STA $11           ; Publish the result at $0BB9 before restoring D and P.
81:8197   8   8   PLD
81:8198   8   8   PLP
```

## Sources

- `docs/parity/native-code/x1/x1-actor-sky-claw.md`
- `docs/parity/native-code/x1/x1-player-states.md`
- `docs/parity/native-code/x1/x1-rolling-shield.md`
- `docs/enemies/native/sky-claw-controller.md`
- `docs/player-capture.md`
- `XSharpShared/Engine/Enemies/X1/X1SkyClawControl.cs`
- `XSharp.Enemies.X1/Enemies/Functional/SkyClaw.cs`
- `XSharp.Tests/X1SkyClawControlTests.cs`
- `tools/parity/test_x1_motion_rows.py`

## Open questions

- A horizontal sign discrepancy is visible in source. Player +$69 bit six set retains positive walking speed and becomes $0BB9 bit six. The same set bit produces positive launch velocity in the Rolling Shield initializer at $83:9315. Sky Claw instead puts that player six pixels to the left of the body. X1SkyClawControl.Place adds six for PlayerFacesRight, and its host maps that property to Direction.RIGHT. For body X = 100, the native set-bit case gives 94 and the managed right-facing case gives 106. The managed fraction test expects 94 for false. Confirm the captured orientation mapping with a trace before changing the implementation.
- The XSharp control preserves fractions and checks player life. Its host additionally checks ownership, death and removal conditions. On the fourth blast wait the managed Carry calls Place before Release. The ROM clears both claim bits before jumping to placement. The managed host selects a hurt pose and later requests falling. Full pose and collision timing needs a gameplay trace.
- The 20 type 3 ID $49 placement records counted in the local input cover stages $04 and $05 and all have parameter zero. The eight-lift and negative-velocity alternatives are code paths. Their use by dynamic spawners remains open. The counters here count body dispatches, which can differ from rendered frames.
- The original writes one bit as a full byte to player +$19. The player epilogue clears this field and $81:A151 copies it to a second record on another path. The managed adapter passes the value to animation Start. The static writes alone do not prove that these uses have the same visible result. All arithmetic assumes normal binary mode and low RAM mirrors under DBR $86.
