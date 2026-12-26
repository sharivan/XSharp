# X1 — RT-55J capture poses and the second claw allocation failure

X1 USA v1.0, $81:CE8F at headerless file offset $00CE8F. After a captured return, the body can place the player for 23 visits before trying a second projectile. Full-pool failure reads the body's +$38. With that byte zero the call at $81:CE98 (file $00CE98) still computes a position using marker zero. Its wrapped index $FC reads two words outside the four normal pose pairs, placing the player at body X and body Y minus one. The path does not explicitly clear capture.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Group $16 at $AF:AD94 | +$0002 | 2 | Selector $01. Add the word to the group base for $AF:ADBC. Initial duration 32, marker $01 and image $00. | `81:CDCF`, `81:CE38` |
| Group $16 at $AF:AD94 | +$0016 | 2 | Selector $0B. Add the word to the group base for $AF:ADBF. Initial duration 7, marker $02 and image $04. | `81:CDCF`, `81:CE38` |
| RT-55J direct page | +$01 | 1 | Body phase. | `81:CE25`, `81:CEA6`, `81:CEC1` |
| RT-55J direct page | +$02 | 1 | Claw step. | `81:CDB4`, `81:CDC7`, `81:CE3E`, `81:CEA8` |
| RT-55J direct page | +$0F | 1 | Current pose marker. | `81:CEBB`, `81:CF74` |
| RT-55J direct page | +$34 | 1 | Idle timer. | `81:CE33`, `81:CEB4` |
| RT-55J direct page | +$36 | 1 | Claw completion status. Zero waiting, positive return, negative captured. | `81:CE1D`, `81:CEA0` |
| RT-55J direct page | +$38 | 1 | Player release guard. No set observed in this body path. | `81:CE44`, `81:CE8F` |
| RT-55J direct page | +$39 | 1 | Guard suppression while the projectile operates. | `81:CE29`, `81:CE40`, `81:CEAA` |
| Low WRAM | $0BAD | 2 | Player integer X. The fraction at $0BAC survives. | `81:CF8C` |
| Low WRAM | $0BB0 | 2 | Player integer Y. The fraction at $0BAF survives. | `81:CF95` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `81:CDCA` | `9B AC 84` | encoded | `84:AC9B` | `81:CDC9` | Face the current player. |
| `81:CDD0` | `07 8F 84` | encoded | `84:8F07` | `81:CDCF` | Pose one. Nonzero markers keep step two waiting until $81:CDDA falls through to the ordinary request. |
| `81:CE1A` | `EA 8E 84` | encoded | `84:8EEA` | `81:CE19` | Advance the body pose. |
| `81:CE2E` | `07 8F 84` | encoded | `84:8F07` | `81:CE2D` | Select pose zero. |
| `81:CE39` | `07 8F 84` | encoded | `84:8F07` | `81:CE38` | Pose eleven begins at the second cell of pose one with marker two. |
| `81:CE47` | `74 CF` | `81` | `81:CF74` | `81:CE46` | Apply the first pose displacement immediately. |
| `81:CE94` | `79 9F 84` | encoded | `84:9F79` | `81:CE93` | With nonzero +$38, release into action eight instead of moving the player. |
| `81:CE99` | `74 CF` | `81` | `81:CF74` | `81:CE98` | Read the displacement using +$0F on this same visit. |
| `81:CE9D` | `EA 8E 84` | encoded | `84:8EEA` | `81:CE9C` | Advance pose. |
| `81:CEAF` | `07 8F 84` | encoded | `84:8F07` | `81:CEAE` | Idle pose. |
| `81:CEB8` | `EA 8E 84` | encoded | `84:8EEA` | `81:CEB7` | Pose advance. |
| `81:CDB9` | `C5 CD` | `81` | `81:CDC5` | `81:CDB6` | Offset $00. Face and ready. |
| `81:CDBB` | `D4 CD` | `81` | `81:CDD4` | `81:CDB6` | Offset $02. Ordinary claw allocation. |
| `81:CDBD` | `19 CE` | `81` | `81:CE19` | `81:CDB6` | Offset $04. Wait for first result. |
| `81:CDBF` | `4A CE` | `81` | `81:CE4A` | `81:CDB6` | Offset $06. Hold and try the alternate claw. |
| `81:CDC1` | `9C CE` | `81` | `81:CE9C` | `81:CDB6` | Offset $08. Wait for second result. |
| `81:CDC3` | `B7 CE` | `81` | `81:CEB7` | `81:CDB6` | Offset $0A. Additional animation wait. |
| `AF:A042` | `94 AD AF` | encoded | `AF:AD94` | `81:CE38` | Group $16. Each selector addresses a relative word from this base. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:C70F` | `03470F` | `81:CF80` | 4 | 2 | 2 | 8 | X offsets for the four nonzero hold markers. |
| `86:C80B` | `03480B` | `81:CF80` | 1 | 2 | 2 | 2 | Operand `86:C70F`, first byte index 252. Separate X read for zero marker on failure. This single word does not extend the normal array. |
| `86:C717` | `034717` | `81:CF8F` | 4 | 2 | 2 | 8 | Y offsets for the four nonzero hold markers. |
| `86:C813` | `034813` | `81:CF8F` | 1 | 2 | 2 | 2 | Operand `86:C717`, first byte index 252. Separate Y read for zero marker on failure. This single word does not extend the normal array. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 81:CDB4

Phase eight. D the body, DBR $86, binary arithmetic and byte widths. The ordinary and alternate allocation sites are listed in x1-pool-f3cf-0d.

```asm
; Source    M   X   Instruction       Interpretation
81:CDB4   8   8   LDX $02
81:CDB6   8   8   JMP ($CDB9,X)     ; Six even byte displacements. Offset ten is present but no transition into it was confirmed.
```

### 81:CDC5

Step zero.

```asm
; Source    M   X   Instruction       Interpretation
81:CDC5   8   8   LDA #$02
81:CDC7   8   8   STA $02           ; Advance to step two.
81:CDC9   8   8   JSL $84AC9B       ; Face the current player.
81:CDCD   8   8   LDA #$01
81:CDCF   8   8   JSL $848F07       ; Pose one. Nonzero markers keep step two waiting until $81:CDDA falls through to the ordinary request.
81:CDD3   8   8   RTS
```

### 81:CE19

Step four after the ordinary allocation attempt.

```asm
; Source    M   X   Instruction       Interpretation
81:CE19   8   8   JSL $848EEA       ; Advance the body pose.
81:CE1D   8   8   LDA $36
81:CE1F   8   8   BEQ $81:CE35      ; Zero waits for a message from the claw.
81:CE21   8   8   BMI $81:CE36      ; A negative value starts the captured-player sequence.
81:CE23   8   8   LDA #$06
81:CE25   8   8   STA $01           ; A positive message, including allocation failure, returns to phase six.
81:CE27   8   8   STZ $02
81:CE29   8   8   STZ $39           ; Enable the guard.
81:CE2B   8   8   LDA #$00
81:CE2D   8   8   JSL $848F07       ; Select pose zero.
81:CE31   8   8   LDA #$3C
81:CE33   8   8   STA $34           ; Reload the idle countdown to sixty.
81:CE35   8   8   RTS
```

### 81:CE36

Captured return.

```asm
; Source    M   X   Instruction       Interpretation
81:CE36   8   8   LDA #$0B
81:CE38   8   8   JSL $848F07       ; Pose eleven begins at the second cell of pose one with marker two.
81:CE3C   8   8   LDA #$06
81:CE3E   8   8   STA $02           ; Step six.
81:CE40   8   8   STZ $39           ; Enable the guard again.
81:CE42   8   8   LDA #$01          ; The immediate one is overwritten by the next instruction.
81:CE44   8   8   LDA $38           ; LDA +$38, opcode $A5. This is a read, not a store.
81:CE46   8   8   JSR $CF74         ; Apply the first pose displacement immediately.
81:CE49   8   8   RTS
```

### 81:CE8F

Second request failed at $81:CE5E. $CE8B narrowed both registers, then $CE8D incremented +$36 to one.

```asm
; Source    M   X   Instruction       Interpretation
81:CE8F   8   8   LDA $38
81:CE91   8   8   BEQ $81:CE98      ; The zero case joins the hold path even though the current marker is zero.
81:CE93   8   8   JSL $849F79       ; With nonzero +$38, release into action eight instead of moving the player.
81:CE97   8   8   RTS
```

### 81:CE98

Step six with any nonzero marker, also the zero-byte failure path.

```asm
; Source    M   X   Instruction       Interpretation
81:CE98   8   8   JSR $CF74         ; Read the displacement using +$0F on this same visit.
81:CE9B   8   8   RTS
```

### 81:CE9C

Step eight after either outcome.

```asm
; Source    M   X   Instruction       Interpretation
81:CE9C   8   8   JSL $848EEA       ; Advance pose.
81:CEA0   8   8   LDA $36
81:CEA2   8   8   BEQ $81:CEB6      ; Zero waits. There is no second allocation attempt.
81:CEA4   8   8   LDA #$06
81:CEA6   8   8   STA $01           ; Any completion message returns to idle.
81:CEA8   8   8   STZ $02
81:CEAA   8   8   STZ $39           ; Restore the guard.
81:CEAC   8   8   LDA #$00
81:CEAE   8   8   JSL $848F07       ; Idle pose.
81:CEB2   8   8   LDA #$3C
81:CEB4   8   8   STA $34           ; Set sixty visits.
81:CEB6   8   8   RTS
```

### 81:CEB7

Directory offset ten, reachability unconfirmed.

```asm
; Source    M   X   Instruction       Interpretation
81:CEB7   8   8   JSL $848EEA
81:CEBB   8   8   LDA $0F
81:CEBD   8   8   BPL $81:CEC5      ; Wait for a negative marker.
81:CEBF   8   8   LDA #$06
81:CEC1   8   8   STA $01           ; Select phase six without writing its counter here.
81:CEC3   8   8   STZ $02
81:CEC5   8   8   RTS
```

### 81:CF74

Integer hold placement. D remains the body.

```asm
; Source    M   X   Instruction       Interpretation
81:CF74   8   8   LDA $0F
81:CF76   8   8   DEC A
81:CF77   8   8   DEC A
81:CF78   8   8   ASL A             ; Byte X becomes twice (marker - 2) modulo 256. No bounds check.
81:CF79   8   8   TAX
81:CF7A   8   8   LDA $11
81:CF7C   8   8   ASL A
81:CF7D   8   8   ASL A             ; Facing bit six to carry.
81:CF7E   8   8   REP #$20
81:CF80  16   8   LDA $C70F,X       ; Use X offsets from $86:C70F. Markers two through five use 26, 32, 26 and 17.
81:CF83  16   8   BCC $81:CF89      ; Clear carry preserves the positive offset. A set bit mirrors it.
81:CF85  16   8   EOR #$FFFF
81:CF88  16   8   INC A
81:CF89  16   8   CLC
81:CF8A  16   8   ADC $05
81:CF8C  16   8   STA $0BAD         ; Replace integer player X only.
81:CF8F  16   8   LDA $C717,X       ; Y offsets for the four markers are -45, -51, -45 and +9.
81:CF92  16   8   CLC
81:CF93  16   8   ADC $08
81:CF95  16   8   STA $0BB0         ; Replace integer player Y without mirroring.
81:CF98  16   8   SEP #$20
81:CF9A   8   8   RTS               ; Return to the phase handler with both widths eight.
```

## Sources

- `docs/parity/native-code/x1/x1-event-1d.md`
- `docs/parity/native-code/x1/x1-pool-f3cf-0d.md`
- `docs/parity/native-code/x1/x1-service-849b03.md`
- `docs/parity/native-code/x1/x1-shared-81c7cd.md`
- `docs/levels/x1-chameleon-arena.md`
- `tools/levels/hooks/chameleon.py`
- `XSharp.Bosses.X1/Module.cs`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `XSharp/Engine/Entities/Player.cs`
- `tools/parity/test_x1_rt55j.py`

## Open questions

- Regression case. Start from a negative first return. Check both facings over 7, 11, 3 and 2 visits, then compare empty and full projectile pools on visit 24. With the body at (128,128), a full pool and +$38 zero the effective reads are $86:C80B = 0 and $86:C813 = -1. The player remains in action $16 on the following idle transition in this fixture.
- The XSharp hook has no equivalent capture sequence. A host controller using Player.SetCapturedPose would need to preserve the player fractions across the hold and distinguish the low-slot and full-slot results. The latter is a conditional native observation, not a recommendation to leave input locked.
- The alternate success path and initialization clear body +$38. A nonzero release test deliberately seeds the byte. Confirm whether an external writer and an exhausted projectile pool are reachable during play. The probes do not infer permanent lock, a subsequent interruption or identical loops in X2 or X3.
