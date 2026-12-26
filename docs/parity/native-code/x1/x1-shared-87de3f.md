# X1 — Storm Eagle $52, fresh pose markers before the damage scan

X1 USA v1.0, $87:DE3F at headerless file offset $03DE3F. The combat routine consumes bit seven of +$17 once, even when the pose marker is positive or its selector is ignored. Only fresh negative markers with selector five or one enqueue CPU requests $58 or $59. In combat an action can replace the selector before the check. The separate entrance check runs before landing and therefore preserves its final request.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$02 | 2 | Action and substep. | `87:D9A7`, `87:DA2A`, `87:DABA` |
| Actor direct page | +$0F | 1 | Pose marker. | `84:8F44`, `87:D912`, `87:DE47` |
| Actor direct page | +$13 | 1 | Pose row lifetime. | `84:8EEE`, `84:8F3E` |
| Actor direct page | +$17 | 1 | Image selector and freshness flag. | `84:8F49`, `84:8F4D`, `87:D90A`, `87:D910`, `87:DE3F`, `87:DE45` |
| Actor direct page | +$2F | 1 | Airborne. | `87:D8FF`, `87:D92A`, `87:DAB6` |
| Actor direct page | +$34 | 2 | Low byte entry delay, later wind duration word. | `87:D87B`, `87:D888`, `87:DB10` |
| Actor direct page | +$38 | 1 | Current pose selector mirror. | `87:D8D7`, `87:D92E`, `87:DA91`, `87:DAB0`, `87:DB1C`, `87:DE4B` |
| Low WRAM | $1F0E | 2 | Body slot on landing. | `87:D937` |
| Low WRAM | $1F23 | 1 | Increment on suppressed entry. | `84:AAE3` |
| Low WRAM | $1F90 | 1 | Bit six for stage five. | `84:AADC` |
| Group $89 at $AF:DB1B | +$0000 | 2 | Selector $00. Add the word to the group base for $AF:DB33. Initial duration 32, marker $80 and image $00. | `87:D8D9`, `87:D930`, `87:DAB2`, `87:DB1E` |
| Group $89 at $AF:DB1B | +$0002 | 2 | Selector $01. Add the word to the group base for $AF:DB38. Initial duration 6, marker $00 and image $01. | `87:D8D9`, `87:D930`, `87:DAB2`, `87:DB1E` |
| Group $89 at $AF:DB1B | +$000A | 2 | Selector $05. Add the word to the group base for $AF:DB77. Initial duration 8, marker $00 and image $0A. | `87:D8D9`, `87:D930`, `87:DAB2`, `87:DB1E` |
| Group $89 at $AF:DB1B | +$0016 | 2 | Selector $0B. Add the word to the group base for $AF:DBB9. Initial duration 24, marker $00 and image $00. | `87:D8D9`, `87:D930`, `87:DAB2`, `87:DB1E` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `87:D8B0` | `07 D4` | `86` | `86:D407` | `87:D8AF` | Body descriptor. |
| `87:D8B5` | `2E B3` | `86` | `86:B32E` | `87:D8B4` | Damage table. |
| `87:D861` | `69 D8` | `87` | `87:D869` | `87:D85E` | Offset $00. Initialize. |
| `87:D863` | `BE D8` | `87` | `87:D8BE` | `87:D85E` | Offset $02. Entrance. |
| `87:D865` | `A1 D9` | `87` | `87:D9A1` | `87:D85E` | Offset $04. Combat. |
| `87:D867` | `E0 DD` | `87` | `87:DDE0` | `87:D85E` | Offset $06. Defeat. |
| `87:D8C7` | `D1 D8` | `87` | `87:D8D1` | `87:D8C0` | Offset $00. Setup. |
| `87:D8C9` | `02 D9` | `87` | `87:D902` | `87:D8C0` | Offset $02. Descend. |
| `87:DA22` | `2A DA` | `87` | `87:DA2A` | `87:D9A7` | Offset $00. Wind. |
| `87:DA24` | `33 DB` | `87` | `87:DB33` | `87:D9A7` | Offset $02. Dive. |
| `87:DA26` | `7C DC` | `87` | `87:DC7C` | `87:D9A7` | Offset $04. Tornado. |
| `87:DA28` | `31 DD` | `87` | `87:DD31` | `87:D9A7` | Offset $06. Egg. |
| `87:DA2F` | `37 DA` | `87` | `87:DA37` | `87:DA2C` | Offset $00. Setup. |
| `87:DA31` | `98 DA` | `87` | `87:DA98` | `87:DA2C` | Offset $02. Descend. |
| `87:DA33` | `BD DA` | `87` | `87:DABD` | `87:DA2C` | Offset $04. Wind. |
| `87:DA35` | `27 DB` | `87` | `87:DB27` | `87:DA2C` | Offset $06. Rest. |
| `87:C201` | `21 83 82` | encoded | `82:8321` | `87:C200` | Allocate after group seven. |
| `80:FB62` | `5C D8 87` | encoded | `87:D85C` | `80:FB61` | Dispatch with Storm Eagle D. |
| `87:D870` | `D3 AA 84` | encoded | `84:AAD3` | `87:D86F` | Test stage completion. |
| `87:D876` | `98 83 82` | encoded | `82:8398` | `87:D875` | Suppressed actor. |
| `87:D885` | `A2 87 80` | encoded | `80:87A2` | `87:D884` | Conditional CPU request. |
| `87:D88E` | `7D 82 82` | encoded | `82:827D` | `87:D88D` | ID $52 selects group $89 and resource $82 at $86:A686. |
| `87:D8C4` | `B4 80 82` | encoded | `82:80B4` | `87:D8C3` | Present. |
| `87:D8DA` | `07 8F 84` | encoded | `84:8F07` | `87:D8D9` | Select flight pose. |
| `87:D903` | `5D 82 82` | encoded | `82:825D` | `87:D902` | Move vertically before the pose tick. |
| `87:D907` | `EA 8E 84` | encoded | `84:8EEA` | `87:D906` | Advance. |
| `87:D919` | `A2 88 80` | encoded | `80:88A2` | `87:D918` | Queue $58 before terrain. |
| `87:D91D` | `BE 91 84` | encoded | `84:91BE` | `87:D91C` | Test terrain. |
| `87:D931` | `07 8F 84` | encoded | `84:8F07` | `87:D930` | On landing replace flight with selector eleven. |
| `87:D9AB` | `3F DE` | `87` | `87:DE3F` | `87:D9AA` | Check the resulting pose. |
| `87:D9B8` | `43 9B 84` | encoded | `84:9B43` | `87:D9B7` | Damage scan follows. It does not branch on the returned cue flags. |
| `87:DA94` | `07 8F 84` | encoded | `84:8F07` | `87:DA93` | Start wind pose. |
| `87:DA99` | `EA 8E 84` | encoded | `84:8EEA` | `87:DA98` | Tick the existing selector, often flight. |
| `87:DA9D` | `5D 82 82` | encoded | `82:825D` | `87:DA9C` | Move vertically. |
| `87:DAA1` | `9B AC 84` | encoded | `84:AC9B` | `87:DAA0` | Face player. |
| `87:DAA5` | `BE 91 84` | encoded | `84:91BE` | `87:DAA4` | Test terrain. |
| `87:DAB3` | `07 8F 84` | encoded | `84:8F07` | `87:DAB2` | Landing replaces any fresh flight marker with the first wind row before $DE3F. |
| `87:DABE` | `EA 8E 84` | encoded | `84:8EEA` | `87:DABD` | Advance before displacement and timeout. |
| `87:DAC2` | `63 DE` | `87` | `87:DE63` | `87:DAC1` | Puff attempt in x1-pool-f3cf-29. |
| `87:DB1F` | `07 8F 84` | encoded | `84:8F07` | `87:DB1E` | Replace selector with zero before $DE3F. |
| `87:DE54` | `A2 88 80` | encoded | `80:88A2` | `87:DE53` | Positioned request $58. |
| `87:DE5F` | `A2 88 80` | encoded | `80:88A2` | `87:DE5E` | Positioned request $59. |
| `AF:A19B` | `1B DB AF` | encoded | `AF:DB1B` | `87:D8D9` | Group $89. Each selector addresses a relative word from this base. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 87:C1F7

Additional stage five actor $48 source from x1-shared-87c242. DBR $86, M8/X8, binary mode.

```asm
; Source    M   X   Instruction       Interpretation
87:C1F7   8   8   LDA $0040
87:C1FA   8   8   BNE $87:C210
87:C1FC   8   8   LDA #$04
87:C1FE   8   8   STA $01
87:C200   8   8   JSL $828321       ; Allocate after group seven.
```

### 87:C204

On success set ID only after activating.

```asm
; Source    M   X   Instruction       Interpretation
87:C204   8  16   BNE $87:C20E
87:C206   8  16   INC $0000,X
87:C209   8  16   LDA #$52
87:C20B   8  16   STA $000A,X       ; Main actor $52.
87:C20E   8  16   SEP #$10
```

### 80:FB61

Main actor relay as in x1-pool-f3cf-29.

```asm
; Source    M   X   Instruction       Interpretation
80:FB61   8   8   JSL $87D85C       ; Dispatch with Storm Eagle D.
80:FB65   8   8   RTS
```

### 87:D85C

Primary phases.

```asm
; Source    M   X   Instruction       Interpretation
87:D85C   8   8   LDX $01
87:D85E   8   8   JMP ($D861,X)     ; Initialize, enter, fight, defeat.
```

### 87:D869

Initialization.

```asm
; Source    M   X   Instruction       Interpretation
87:D869   8   8   LDA $02
87:D86B   8   8   BNE $87:D888      ; First visit only.
87:D86D   8   8   INC $02
87:D86F   8   8   JSL $84AAD3       ; Test stage completion.
87:D873   8   8   BEQ $87:D879
87:D875   8   8   JML $828398       ; Suppressed actor.
```

### 84:AAD3

Suppression.

```asm
; Source    M   X   Instruction       Interpretation
84:AAD3   8   8   LDA $1F7A
84:AAD6   8   8   CMP #$09
84:AAD8   8   8   BCS $84:AAE9      ; Stage nine or above bypasses.
84:AADA   8   8   ASL A
84:AADB   8   8   TAX
84:AADC   8   8   LDA $1F86,X       ; Stage five reads $1F90.
84:AADF   8   8   AND #$40
84:AAE1   8   8   BEQ $84:AAE9      ; Zero bit six admits.
84:AAE3   8   8   INC $1F23         ; Increment $1F23 and reject.
84:AAE6   8   8   LDA #$01
84:AAE8   8   8   RTL
```

### 84:AAE9

Admitted.

```asm
; Source    M   X   Instruction       Interpretation
84:AAE9   8   8   LDA #$00
84:AAEB   8   8   RTL               ; Return Z set.
```

### 87:D879

Delay.

```asm
; Source    M   X   Instruction       Interpretation
87:D879   8   8   LDA #$3C
87:D87B   8   8   STA $34           ; Seed 60.
87:D87D   8   8   LDA $1F26
87:D880   8   8   BEQ $87:D888
87:D882   8   8   LDA #$2E
87:D884   8   8   JSL $8087A2       ; Conditional CPU request.
87:D888   8   8   DEC $34           ; First visit also decrements.
87:D88A   8   8   BEQ $87:D88D
87:D88C   8   8   RTL
```

### 87:D88D

On visit 60.

```asm
; Source    M   X   Instruction       Interpretation
87:D88D   8   8   JSL $82827D       ; ID $52 selects group $89 and resource $82 at $86:A686.
87:D891   8   8   LDA $11
87:D893   8   8   ORA #$30
87:D895   8   8   STA $11
87:D897   8   8   AND #$0E
87:D899   8   8   STA $33           ; Preserve resource bits one to three separately.
87:D89B   8   8   LDA #$83
87:D89D   8   8   STA $10
87:D89F   8   8   LDA #$02
87:D8A1   8   8   STA $12
87:D8A3   8   8   STZ $27
87:D8A5   8   8   STZ $36
87:D8A7   8   8   STZ $37
87:D8A9   8   8   LDA #$04
87:D8AB   8   8   STA $26           ; Body value four.
87:D8AD   8   8   REP #$20
87:D8AF  16   8   LDA #$D407
87:D8B2  16   8   STA $20           ; Body descriptor.
87:D8B4  16   8   LDA #$B32E
87:D8B7  16   8   STA $31
87:D8B9  16   8   SEP #$20
87:D8BB   8   8   STZ $02           ; Reset secondary state.
87:D8BD   8   8   RTL
```

### 87:D8BE

Entrance.

```asm
; Source    M   X   Instruction       Interpretation
87:D8BE   8   8   LDX $02
87:D8C0   8   8   JSR ($D8C7,X)     ; Call entry handler.
87:D8C3   8   8   JML $8280B4       ; Present.
```

### 87:D8D1

Entrance setup.

```asm
; Source    M   X   Instruction       Interpretation
87:D8D1   8   8   LDA #$02
87:D8D3   8   8   STA $02
87:D8D5   8   8   LDA #$05
87:D8D7   8   8   STA $38           ; Selector five mirror.
87:D8D9   8   8   JSL $848F07       ; Select flight pose.
87:D8DD   8   8   LDA #$01
87:D8DF   8   8   TSB $11
87:D8E1   8   8   REP #$20
87:D8E3  16   8   LDA $1E4D
87:D8E6  16   8   CLC
87:D8E7  16   8   ADC #$00D0
87:D8EA  16   8   STA $05           ; Camera X plus 208.
87:D8EC  16   8   LDA $1E50
87:D8EF  16   8   STA $08           ; Camera Y.
87:D8F1  16   8   LDA #$FF00
87:D8F4  16   8   STA $1C           ; Down one pixel per visit.
87:D8F6  16   8   LDA #$D407
87:D8F9  16   8   STA $20
87:D8FB  16   8   SEP #$20
87:D8FD   8   8   LDA #$FF
87:D8FF   8   8   STA $2F           ; Airborne.
87:D901   8   8   RTS
```

### 87:D902

Entrance descent.

```asm
; Source    M   X   Instruction       Interpretation
87:D902   8   8   JSL $82825D       ; Move vertically before the pose tick.
87:D906   8   8   JSL $848EEA       ; Advance.
87:D90A   8   8   LDA $17
87:D90C   8   8   BPL $87:D91C      ; No newly published row.
87:D90E   8   8   AND #$7F
87:D910   8   8   STA $17           ; Clear freshness even on a nonnegative marker.
87:D912   8   8   LDA $0F
87:D914   8   8   BPL $87:D91C
87:D916   8   8   LDA #$58
87:D918   8   8   JSL $8088A2       ; Queue $58 before terrain.
87:D91C   8   8   JSL $8491BE       ; Test terrain.
87:D920   8   8   LDA $2B
87:D922   8   8   AND #$04
87:D924   8   8   BEQ $87:D93C      ; Continue airborne without bit two.
87:D926   8   8   LDA #$04
87:D928   8   8   STA $02
87:D92A   8   8   STZ $2F
87:D92C   8   8   LDA #$0B
87:D92E   8   8   STA $38
87:D930   8   8   JSL $848F07       ; On landing replace flight with selector eleven.
87:D934   8   8   REP #$20
87:D936  16   8   TDC
87:D937  16   8   STA $1F0E         ; Publish boss direct page.
87:D93A  16   8   SEP #$20
87:D93C   8   8   RTS
```

### 87:D9A1

Combat from x1-storm-eagle.

```asm
; Source    M   X   Instruction       Interpretation
87:D9A1   8   8   LDA $33
87:D9A3   8   8   TSB $11
87:D9A5   8   8   LDX $02
87:D9A7   8   8   JSR ($DA22,X)     ; Complete one action.
87:D9AA   8   8   JSR $DE3F         ; Check the resulting pose.
87:D9AD   8   8   LDA #$07
87:D9AF   8   8   LDX $37           ; Invulnerability countdown selects seven or five.
87:D9B1   8   8   BEQ $87:D9B5
87:D9B3   8   8   LDA #$05
87:D9B5   8   8   STA $28
87:D9B7   8   8   JSL $849B43       ; Damage scan follows. It does not branch on the returned cue flags.
```

### 87:DA2A

Wind substeps in x1-pool-f3cf-29.

```asm
; Source    M   X   Instruction       Interpretation
87:DA2A   8   8   LDX $03
87:DA2C   8   8   JMP ($DA2F,X)     ; Offsets zero through six.
```

### 87:DA8F

Grounded wind.

```asm
; Source    M   X   Instruction       Interpretation
87:DA8F   8   8   LDA #$01
87:DA91   8   8   STA $38           ; Mirror one.
87:DA93   8   8   JSL $848F07       ; Start wind pose.
87:DA97   8   8   RTS
```

### 87:DA98

Wind descent.

```asm
; Source    M   X   Instruction       Interpretation
87:DA98   8   8   JSL $848EEA       ; Tick the existing selector, often flight.
87:DA9C   8   8   JSL $82825D       ; Move vertically.
87:DAA0   8   8   JSL $84AC9B       ; Face player.
87:DAA4   8   8   JSL $8491BE       ; Test terrain.
87:DAA8   8   8   LDA $2B
87:DAAA   8   8   AND #$04
87:DAAC   8   8   BEQ $87:DABC      ; No landing leaves the ticked pose intact.
87:DAAE   8   8   LDA #$01
87:DAB0   8   8   STA $38
87:DAB2   8   8   JSL $848F07       ; Landing replaces any fresh flight marker with the first wind row before $DE3F.
87:DAB6   8   8   STZ $2F
87:DAB8   8   8   LDA #$04
87:DABA   8   8   STA $03           ; Advance to wind.
87:DABC   8   8   RTS
```

### 87:DABD

Wind tick.

```asm
; Source    M   X   Instruction       Interpretation
87:DABD   8   8   JSL $848EEA       ; Advance before displacement and timeout.
87:DAC1   8   8   JSR $DE63         ; Puff attempt in x1-pool-f3cf-29.
```

### 87:DB0E

Wind timeout after player displacement.

```asm
; Source    M   X   Instruction       Interpretation
87:DB0E   8   8   REP #$20
87:DB10  16   8   DEC $34           ; Decrement duration word.
87:DB12  16   8   SEP #$20
87:DB14   8   8   BNE $87:DB26
87:DB16   8   8   LDA #$28
87:DB18   8   8   STA $34           ; Seed 40.
87:DB1A   8   8   LDA #$00
87:DB1C   8   8   STA $38
87:DB1E   8   8   JSL $848F07       ; Replace selector with zero before $DE3F.
87:DB22   8   8   LDA #$06
87:DB24   8   8   STA $03           ; Wind rest.
87:DB26   8   8   RTS
```

### 84:8EEA

Pose advance.

```asm
; Source    M   X   Instruction       Interpretation
84:8EEA   8   8   PHP
84:8EEB   8   8   PHB
84:8EEC   8   8   SEP #$30
84:8EEE   8   8   DEC $13           ; Unexpired row goes to restore without setting freshness.
84:8EF0   8   8   BNE $84:8F4F
84:8EF2   8   8   LDA #$AF
84:8EF4   8   8   PHA
84:8EF5   8   8   PLB
84:8EF6   8   8   REP #$21
84:8EF8  16   8   LDA $14
84:8EFA  16   8   ADC #$0003        ; Next triple.
84:8EFD  16   8   LDY $0F
84:8EFF  16   8   BPL $84:8F38      ; Nonnegative marker reads the next triple directly.
84:8F01  16   8   STA $14
84:8F03  16   8   ADC ($14)         ; Otherwise add the loop displacement.
84:8F05  16   8   BRA $84:8F38      ; Publish.
```

### 84:8F38

Common publication after selection or advancement. M16/X16, temporary data bank for the pose.

```asm
; Source    M   X   Instruction       Interpretation
84:8F38  16  16   STA $14
84:8F3A  16  16   SEP #$30
84:8F3C   8   8   LDA ($14)
84:8F3E   8   8   STA $13           ; Duration.
84:8F40   8   8   LDY #$01
84:8F42   8   8   LDA ($14),Y
84:8F44   8   8   STA $0F           ; Marker.
84:8F46   8   8   INY
84:8F47   8   8   LDA ($14),Y
84:8F49   8   8   STA $17           ; Image selector.
84:8F4B   8   8   LDA #$80
84:8F4D   8   8   TSB $17           ; Set freshness.
```

### 84:8F4F

Restore.

```asm
; Source    M   X   Instruction       Interpretation
84:8F4F   8   8   PLB
84:8F50   8   8   PLP               ; Restore caller P.
```

### 84:8F51

Pose exit.

```asm
; Source    M   X   Instruction       Interpretation
84:8F51   8   8   RTL               ; Return with caller widths.
```

### 87:DE3F

Combat request gate, M8/X8.

```asm
; Source    M   X   Instruction       Interpretation
87:DE3F   8   8   LDA $17
87:DE41   8   8   BPL $87:DE62      ; Nonnegative +$17 skips.
87:DE43   8   8   AND #$7F
87:DE45   8   8   STA $17           ; Consume the bit before either remaining test.
87:DE47   8   8   LDA $0F
87:DE49   8   8   BPL $87:DE62      ; Accept any negative marker.
87:DE4B   8   8   LDA $38
87:DE4D   8   8   CMP #$05          ; Check selector five.
87:DE4F   8   8   BNE $87:DE58
87:DE51   8   8   LDA #$58
87:DE53   8   8   JSL $8088A2       ; Positioned request $58.
87:DE57   8   8   RTS               ; JSL restores X and Y but returns flags from PLX. Low A receives the new ring cursor.
```

### 87:DE58

Other selectors.

```asm
; Source    M   X   Instruction       Interpretation
87:DE58   8   8   CMP #$01          ; Selector one only.
87:DE5A   8   8   BNE $87:DE62
87:DE5C   8   8   LDA #$59
87:DE5E   8   8   JSL $8088A2       ; Positioned request $59.
87:DE62   8   8   RTS               ; M8/X8. Preserves D, DBR, X and Y. Skips leave flags from the final load or comparison. A is scratch.
```

## Sources

- `docs/parity/native-code/x1/x1-storm-eagle.md`
- `docs/parity/native-code/x1/x1-pool-f3cf-29.md`
- `docs/parity/native-code/x1/x1-pool-f793-24.md`
- `docs/parity/native-code/x1/x1-actor-55.md`
- `docs/parity/native-code/x1/x1-shared-8088a2.md`
- `XSharp.Bosses.X1/Controllers/StormEagleControl.cs`
- `tools/parity/native_notes/x1-shared-87c242.json`
- `tools/parity/test_x1_banks07_08.py`

## Open questions

- Regression case. After selection, count advances, starting at one. Group $89 selector five requests $58 on 26, 58 and 90. Selector one requests $59 on 18, 40, 62 and 84. Group $8A selector two has signed markers but queues neither. Inject a landing on tick 26 in entrance and combat descent. Only entrance should queue $58.
- StormEagleControl.AdvancePose uses the same periods and command ticks. Landing in WindDescent clears the managed output while Descending retains it, matching the distinct native order. Wind expiry replaces the native selector before the check. The managed path keeps the just-computed output. No collision with a request occurs for the authored lengths 120, 240 and 360, tested from selector one tick zero.
- The tests substitute landing responses and end combat before the damage scan. Confirm scheduling, actual terrain, pose replacement during damage and host command submission in gameplay. The $48 to $52 handoff and type-two event $20 are different producers. No timing transfer to another game is established.
