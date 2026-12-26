# X2 — Violen, arc sectors, reverse rate and contact priority

Entry `$29:A9DD` at file offset `$14A9DD` in the unheadered image. D is the weapon, DBR=$06 and byte registers. Actions $0A, $0C and $10 reach $A9CF, $AA56 and $A9BE through the table at $29:A8DE. The full and repeat tables at $A9D4 and $A9C3 share phases $A9F5 and $AA04. The full entry refreshes the attribute and a 30-visit delay, then clears the sector. The repeat entry delays one visit and preserves the sector. Rotation advances once per two movement visits. The reverse command changes direction and advances once per three visits. Both stop turning at sector sixteen while motion continues.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor at D | +$03 | 1 | Arc phase offset or reverse latch. | `29:A9BE`, `29:A9E1`, `29:A9FB`, `29:AA56`, `29:AA5A` |
| Actor at D | +$11 | 1 | Bit six selects opposite signs on outward and reverse arcs. | `29:A9E5`, `29:AA64` |
| Actor at D | +$1A | 2 | Horizontal speed in subpixels per visit. | `29:ADF4` |
| Actor at D | +$1C | 2 | Upward speed in subpixels per visit. | `29:ADFB` |
| Actor at D | +$2B | 1 | Side bits zero and one take priority over floor bit two. | `29:AA2C`, `29:AA41` |
| Actor at D | +$33 | 1 | Preparation counter reused as the turn timer. | `29:A9CB`, `29:A9F5`, `29:A9FF`, `29:AA04`, `29:AA0A`, `29:AA5E` |
| Actor at D | +$39 | 1 | Sector modulo 32, terminal value sixteen. | `29:A9DD`, `29:AA0C`, `29:AA17`, `29:AA50`, `29:ADE7`, `29:AE00`, `29:AE07` |
| Actor at D | +$3A | 1 | Signed unit sector increment. | `29:A9EB`, `29:AA13`, `29:AA6A` |
| Actor at D | +$3B | 1 | Turn reload two or three. | `29:AA01`, `29:AA08`, `29:AA60` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `29:A9C3` | `C9 A9` | `29` | `29:A9C9` | `29:A9C0` | Offset $00. Retain the sector and use a single delay visit. |
| `29:A9C5` | `F5 A9` | `29` | `29:A9F5` | `29:A9C0` | Offset $02. Count down. |
| `29:A9C7` | `04 AA` | `29` | `29:AA04` | `29:A9C0` | Offset $04. Advance and test contact. |
| `29:A9EE` | `E5 AD` | `29` | `29:ADE5` | `29:A9ED` | Load scaled velocity for the current sector. |
| `29:A9F3` | `4F AC` | `29` | `29:AC4F` | `29:A9F2` | Set the animation through the existing selector. |
| `29:AA1A` | `E5 AD` | `29` | `29:ADE5` | `29:AA19` | Refresh speed for the new sector. |
| `29:AA1D` | `AF D9 00` | encoded | `00:D9AF` | `29:AA1C` | Apply current motion. |
| `29:AA21` | `5E CD 08` | encoded | `08:CD5E` | `29:AA20` | Resolve the terrain. |
| `29:AA25` | `9A D7 08` | encoded | `08:D79A` | `29:AA24` | Run the weapon receiver scan. |
| `29:AA29` | `52 D7 08` | encoded | `08:D752` | `29:AA28` | Check player contact. |
| `29:AA35` | `1E 85 00` | encoded | `00:851E` | `29:AA34` | Submit that command. |
| `29:AA39` | `03 AD` | `29` | `29:AD03` | `29:AA38` | Apply horizontal shake and request particles. |
| `29:AA3C` | `00 AE` | `29` | `29:AE00` | `29:AA3B` | Advance the sector by fifteen for the next leg. |
| `29:AA3F` | `F4 AC` | `29` | `29:ACF4` | `29:AA3E` | Acknowledge the body and bypass the floor test. |
| `29:AA4A` | `1E 85 00` | encoded | `00:851E` | `29:AA49` | Submit that command. |
| `29:AA4E` | `0B AD` | `29` | `29:AD0B` | `29:AA4D` | Apply vertical shake and request particles. |
| `29:AA53` | `F4 AC` | `29` | `29:ACF4` | `29:AA52` | Acknowledge the body. |
| `29:AA6D` | `E5 AD` | `29` | `29:ADE5` | `29:AA6C` | Refresh velocity from the retained sector and return. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:F324` | `037324` | `29:ADEF`, `29:ADF6` | 32 | 4 | 2 + 2 | 128 | Signed horizontal and upward velocity words for all 32 sectors. The weapon multiplies both components by four. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 29:A9BE

Repeat arc directory

```asm
; Source    M   X   Instruction       Interpretation
29:A9BE   8   8   LDX $03           ; Read the current phase.
29:A9C0   8   8   JMP ($A9C3,X)     ; Dispatch through the near-word table.
```

### 29:A9C9

Abbreviated entry

```asm
; Source    M   X   Instruction       Interpretation
29:A9C9   8   8   LDA #$01          ; One visit.
29:A9CB   8   8   STA $33           ; Store the short delay.
29:A9CD   8   8   BRA $29:A9DF      ; Skip the sector reset.
```

### 29:A9DD

Set the starting sector and direction

```asm
; Source    M   X   Instruction       Interpretation
29:A9DD   8   8   STZ $39           ; Clear the sector only on full preparation.
29:A9DF   8   8   LDA #$02          ; Select delay phase two.
29:A9E1   8   8   STA $03           ; Store the phase.
29:A9E3   8   8   LDA #$01          ; Default to incrementing the sector.
29:A9E5   8   8   BIT $11           ; V receives bit six of the attribute.
29:A9E7   8   8   BVS $29:A9EB      ; Keep +1 for the set bit.
29:A9E9   8   8   LDA #$FF          ; Otherwise decrement.
29:A9EB   8   8   STA $3A           ; Store signed direction.
29:A9ED   8   8   JSR $ADE5         ; Load scaled velocity for the current sector.
29:A9F0   8   8   LDA #$13          ; Select pose nineteen.
29:A9F2   8   8   JMP $AC4F         ; Set the animation through the existing selector.
```

### 29:A9F5

Transition from preparation to turning

```asm
; Source    M   X   Instruction       Interpretation
29:A9F5   8   8   DEC $33           ; Consume one delay visit.
29:A9F7   8   8   BNE $29:AA03      ; Return as long as the counter is nonzero.
29:A9F9   8   8   LDA #$04          ; Select movement phase four.
29:A9FB   8   8   STA $03           ; Store the phase.
29:A9FD   8   8   LDA #$02          ; Set the outward period to two.
29:A9FF   8   8   STA $33           ; Initialize the countdown.
29:AA01   8   8   STA $3B           ; Keep its reload value separately.
29:AA03   8   8   RTS               ; Return before the first motion.
```

### 29:AA04

Turn on expiration, move and prioritize side contact

```asm
; Source    M   X   Instruction       Interpretation
29:AA04   8   8   DEC $33           ; Consume one turn visit.
29:AA06   8   8   BNE $29:AA1C      ; Keep the current velocity until expiration.
29:AA08   8   8   LDA $3B           ; Read the saved period.
29:AA0A   8   8   STA $33           ; Reload even at the last sector.
29:AA0C   8   8   LDA $39           ; Read the current sector.
29:AA0E   8   8   CMP #$10          ; Compare with the downward direction.
29:AA10   8   8   BEQ $29:AA1C      ; Stop rotating there without stopping motion.
29:AA12   8   8   CLC               ; Clear carry before applying the signed step.
29:AA13   8   8   ADC $3A           ; Add one or minus one.
29:AA15   8   8   AND #$1F          ; Wrap modulo 32.
29:AA17   8   8   STA $39           ; Publish the new sector.
29:AA19   8   8   JSR $ADE5         ; Refresh speed for the new sector.
29:AA1C   8   8   JSL $00D9AF       ; Apply current motion.
29:AA20   8   8   JSL $08CD5E       ; Resolve the terrain.
29:AA24   8   8   JSL $08D79A       ; Run the weapon receiver scan.
29:AA28   8   8   JSL $08D752       ; Check player contact.
29:AA2C   8   8   LDA $2B           ; Reload contact flags.
29:AA2E   8   8   BIT #$03          ; Test both sides first.
29:AA30   8   8   BEQ $29:AA41      ; Without a side continue to the floor test.
29:AA32   8   8   LDA #$22          ; Load the impact command.
29:AA34   8   8   JSL $00851E       ; Submit that command.
29:AA38   8   8   JSR $AD03         ; Apply horizontal shake and request particles.
29:AA3B   8   8   JSR $AE00         ; Advance the sector by fifteen for the next leg.
29:AA3E   8   8   JMP $ACF4         ; Acknowledge the body and bypass the floor test.
```

### 29:AA41

Floor only

```asm
; Source    M   X   Instruction       Interpretation
29:AA41   8   8   LDA $2B           ; Reload the terrain flags.
29:AA43   8   8   BIT #$04          ; Test floor contact alone.
29:AA45   8   8   BEQ $29:AA55      ; Ignore an isolated ceiling.
29:AA47   8   8   LDA #$22          ; Load the impact command.
29:AA49   8   8   JSL $00851E       ; Submit that command.
29:AA4D   8   8   JSR $AD0B         ; Apply vertical shake and request particles.
29:AA50   8   8   STZ $39           ; Reset sector for the next leg without changing current speed.
29:AA52   8   8   JMP $ACF4         ; Acknowledge the body.
```

### 29:AA55

Continue flight

```asm
; Source    M   X   Instruction       Interpretation
29:AA55   8   8   RTS               ; Return with the current leg active.
```

### 29:AA56

Reverse the turning direction and slow its cadence

```asm
; Source    M   X   Instruction       Interpretation
29:AA56   8   8   LDX $03           ; Read the latch.
29:AA58   8   8   BNE $29:AA04      ; Subsequent visits go straight to the motion phase.
29:AA5A   8   8   INC $03           ; Mark this leg initialized.
29:AA5C   8   8   LDA #$03          ; Select a three-visit period.
29:AA5E   8   8   STA $33           ; Set the current timer.
29:AA60   8   8   STA $3B           ; Save its reload value.
29:AA62   8   8   LDA #$01          ; Default to +1.
29:AA64   8   8   BIT $11           ; Copy attribute bit six into V.
29:AA66   8   8   BVC $29:AA6A      ; Clear keeps +1, opposite to the outward case.
29:AA68   8   8   LDA #$FF          ; Set chooses minus one.
29:AA6A   8   8   STA $3A           ; Store signed direction.
29:AA6C   8   8   JMP $ADE5         ; Refresh velocity from the retained sector and return.
```

### 29:ADE5

Read a pair of signed components from the shared sector directory

```asm
; Source    M   X   Instruction       Interpretation
29:ADE5   8   8   REP #$20          ; Widen accumulator only.
29:ADE7  16   8   LDA $39           ; Read sector with the adjacent direction byte.
29:ADE9  16   8   AND #$00FF        ; Discard the direction.
29:ADEC  16   8   ASL A             ; Double the sector.
29:ADED  16   8   ASL A             ; Convert to a four-byte record offset.
29:ADEE  16   8   TAX               ; Transfer the low byte into X.
29:ADEF  16   8   LDA $F324,X       ; Fetch the first signed word from bank six.
29:ADF2  16   8   ASL A             ; Double the horizontal component.
29:ADF3  16   8   ASL A             ; Scale to four times the table value.
29:ADF4  16   8   STA $1A           ; Store signed horizontal speed.
29:ADF6  16   8   LDA $F326,X       ; Fetch the upward component.
29:ADF9  16   8   ASL A             ; Double it.
29:ADFA  16   8   ASL A             ; Finish the same scaling.
29:ADFB  16   8   STA $1C           ; Store signed upward speed.
29:ADFD  16   8   SEP #$20          ; Restore byte operations.
29:ADFF   8   8   RTS               ; Return to the motion command.
```

### 29:AE00

Redirect the next arc after a side impact

```asm
; Source    M   X   Instruction       Interpretation
29:AE00   8   8   LDA $39           ; Read the old sector.
29:AE02   8   8   CLC               ; Clear carry.
29:AE03   8   8   ADC #$0F          ; Add fifteen.
29:AE05   8   8   AND #$1F          ; Wrap into the 32-sector domain.
29:AE07   8   8   STA $39           ; Store the next sector without a velocity lookup.
29:AE09   8   8   RTS               ; Return to the acknowledgement path.
```

## Sources

- `docs/parity/native-code/x2/x2-pool-f653-34.md`
- `docs/parity/native-code/x2/x2-pool-fa37-28.md`
- `docs/parity/native-code/x2/x2-shared-29ae4b.md`
- `docs/parity/native-code/x2/x2-shared-08df87.md`
- `docs/bosses/X2.md`
- `XSharp.Bosses.X2/Module.cs`
- `docs/parity/native-code/x2/x2-shared-07c021.md`
- `tools/parity/test_x2_bank29_weapon.py`

## Open questions

- The stage 09 sequence begins the arc at visit 856, facing clear, with speed (0,+2048) in horizontal and upward subpixels. Visit 886 arms motion. The first floor hit at 918 places the weapon at (2610,176) with sector zero restored, body acknowledgement set and speed (0,-2048) still present. Reverse starts on 919 with period three and direction +1.
- At 954 the combined left and ceiling flags $0A at (2735,31) trigger only the side path. Adding fifteen modulo 32 leaves sector twelve for the following reverse command. Visit 955 reads that sector and sets speeds (+1444,-1444). The test walks all 32 sector records in the shared $06:F324 table, steps both directions into the terminal sector and checks simultaneous side and floor contact with empty, partial and full particle capacity.
- X2BossesModule has no Violen registration. Preserve the speed until the next command. The impact changes the sector but does not recalculate speed. The earlier sector-table reader at $07:C081 uses the same bank and layout. Here both signed components are scaled by four.
