# X2 — Morph Moth release vectors on the ordinary drop and transformation

Entry `$03:B06F` at file offset `$01B06F` in the unheadered image. X2 USA type 3 ID $3B with D at the cocoon, DBR=$06, M8, X8 and binary arithmetic on dispatch. The base script call at $03:B06B returns to gravity setup and the shared $03:B432 projection. The normal swing countdown also calls that projection after clearing the strand list. Both paths send the high byte of the live angle and radius $0400 to Cx4 command $13. The transformation can replace the horizontal result with a one-subpixel velocity from a prior wall contact. Only then does it reset the angle words.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 ID $3B | $02 | 1 | Action byte for normal landing or the transformation fall. | `03:ACF1`, `03:B0AA` |
| Type 3 ID $3B | $03 | 1 | Swing phase, reset on ordinary landing. | `03:AC17`, `03:ACBB`, `03:ACF3` |
| Type 3 ID $3B | $1A | 2 | Signed horizontal velocity in Q8, overridden by walls during transformation. | `03:B459`, `03:B088`, `03:B08A`, `03:B096`, `03:B098` |
| Type 3 ID $3B | $1C | 2 | Signed upward velocity in Q8. | `03:B45E` |
| Type 3 ID $3B | $1E | 2 | Gravity then horizontal acceleration, both unsigned bytes. | `03:ACAF`, `03:ACB3`, `03:B071`, `03:B073` |
| Type 3 ID $3B | $2B | 1 | Low two prior contact bits gate horizontal override. | `03:B080`, `03:B08E` |
| Type 3 ID $3B | $34 | 1 | Coast counter, replaced by twelve at ordinary release. | `03:AC95`, `03:ACB7` |
| Type 3 ID $3B | $38 | 2 | Angular increment before release. | `03:AC9F`, `03:B0A4` |
| Type 3 ID $3B | $3A | 2 | Snapshot used by the Cx4 display pass. | `03:B0A2` |
| Low WRAM | $1F53 | 2 | Live swing angle. Only its high byte selects the release vector. | `03:AC9B`, `03:ACA1`, `03:B434`, `03:B09F` |
| Cx4 | $7F80 | 6 | Two three-byte arguments. | `03:B43B`, `03:B441`, `03:B446`, `03:B449` |
| Cx4 | $7F87 | 2 | First component low word. | `03:B456` |
| Cx4 | $7F8A | 2 | Second component low word. | `03:B45B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:AC22` | `95 AC` | `03` | `03:AC95` | `03:AC19` | Swing phase $06. |
| `03:AC24` | `BE AC` | `03` | `03:ACBE` | `03:AC19` | Swing phase $08. |
| `03:ACA7` | `09 B3` | `03` | `03:B309` | `03:ACA6` | Copy the selected link position through the existing anchor service. |
| `03:ACAA` | `63 B4` | `03` | `03:B463` | `03:ACA9` | Clear live heads and all pointer words. Returns with X16. |
| `03:ACAD` | `32 B4` | `03` | `03:B432` | `03:ACAC` | Request the release vector. The shared projector narrows X and Y before its first indexed operand. |
| `03:ACBF` | `19 D9 00` | encoded | `00:D919` | `03:ACBE` | Integrate the arc. |
| `03:ACC3` | `5E CD 08` | encoded | `08:CD5E` | `03:ACC2` | Resolve terrain on the moved body. |
| `03:ACD3` | `87 DF 08` | encoded | `08:DF87` | `03:ACD2` | Request horizontal shake. |
| `03:ACD9` | `1E 85 00` | encoded | `00:851E` | `03:ACD8` | Queue command $22. |
| `03:ACE6` | `A9 DF 08` | encoded | `08:DFA9` | `03:ACE5` | Request vertical shake. |
| `03:ACEC` | `1E 85 00` | encoded | `00:851E` | `03:ACEB` | Queue command $22 again if the wall path also ran. |
| `03:B06C` | `90 C6 08` | encoded | `08:C690` | `03:B06B` | Select pose zero. |
| `03:B07E` | `32 B4` | `03` | `03:B432` | `03:B07D` | Obtain both release velocities before testing terrain bits. |
| `03:B451` | `83 26 7E` | encoded | `7E:2683` | `03:B450` | Issue command $13 through the relocated service with A=2. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:AC17

Existing substate dispatcher anchoring the selected bank-$03 words.

```asm
; Source    M   X   Instruction       Interpretation
03:AC17   8   8   LDX $03           ; Read the even substate byte.
03:AC19   8   8   JMP ($AC1C,X)     ; Jump through the bank-$03 local table indexed by bytes.
```

### 03:AC95

Coasting retains the last usable anchor until expiry.

```asm
; Source    M   X   Instruction       Interpretation
03:AC95   8   8   DEC $34           ; Decrement before integrating angle.
03:AC97   8   8   BEQ $03:ACA9      ; The terminal visit skips the angle step and anchor copy.
03:AC99   8   8   REP #$20
03:AC9B  16   8   LDA $1F53
03:AC9E  16   8   CLC
03:AC9F  16   8   ADC $38           ; Add the signed angular increment modulo 65536.
03:ACA1  16   8   STA $1F53
03:ACA4  16   8   SEP #$20
03:ACA6   8   8   JMP $B309         ; Copy the selected link position through the existing anchor service.
```

### 03:ACA9

Clear the thirty linked records.

```asm
; Source    M   X   Instruction       Interpretation
03:ACA9   8   8   JSR $B463         ; Clear live heads and all pointer words. Returns with X16.
```

### 03:ACAC

The ordinary caller enters the projector with word indices.

```asm
; Source    M   X   Instruction       Interpretation
03:ACAC   8  16   JSR $B432         ; Request the release vector. The shared projector narrows X and Y before its first indexed operand.
```

### 03:ACAF

Enter the free fall without moving this visit.

```asm
; Source    M   X   Instruction       Interpretation
03:ACAF   8   8   STZ $1F           ; Clear horizontal acceleration.
03:ACB1   8   8   LDA #$40
03:ACB3   8   8   STA $1E           ; Install gravity 64 in Q8.
03:ACB5   8   8   LDA #$0C
03:ACB7   8   8   STA $34           ; Store twelve in the reused timer.
03:ACB9   8   8   LDA #$08
03:ACBB   8   8   STA $03           ; Set ordinary drop phase eight.
03:ACBD   8   8   RTS
```

### 03:ACBE

Existing drop contact checks before the landing continuation.

```asm
; Source    M   X   Instruction       Interpretation
03:ACBE   8   8   JSL $00D919       ; Integrate the arc.
03:ACC2   8   8   JSL $08CD5E       ; Resolve terrain on the moved body.
03:ACC6   8   8   LDA $2B
03:ACC8   8   8   BIT #$03
03:ACCA   8   8   BEQ $03:ACDC      ; A wall clears horizontal speed.
03:ACCC   8   8   STZ $1A
03:ACCE   8   8   STZ $1B
03:ACD0   8   8   LDA #$10
03:ACD2   8   8   JSL $08DF87       ; Request horizontal shake.
03:ACD6   8   8   LDA #$22
03:ACD8   8   8   JSL $00851E       ; Queue command $22.
03:ACDC   8   8   LDA $2B
03:ACDE   8   8   BIT #$04
03:ACE0   8   8   BNE $03:ACE3      ; Test ground independently of either wall bit.
03:ACE2   8   8   RTS
```

### 03:ACE3

The landing continuation starts a new action.

```asm
; Source    M   X   Instruction       Interpretation
03:ACE3   8   8   LDA #$10
03:ACE5   8   8   JSL $08DFA9       ; Request vertical shake.
03:ACE9   8   8   LDA #$22
03:ACEB   8   8   JSL $00851E       ; Queue command $22 again if the wall path also ran.
03:ACEF   8   8   LDA #$02
03:ACF1   8   8   STA $02           ; Select the rolling family.
03:ACF3   8   8   STZ $03           ; Reset its substate.
03:ACF5   8   8   RTS
```

### 03:B05D

Transformation fallback after the existing HP floor and selector.

```asm
; Source    M   X   Instruction       Interpretation
03:B05D   8   8   LDA #$0C
03:B05F   8   8   CMP $27
03:B061   8   8   BCC $03:B065      ; If current raw HP exceeds 12, keep it.
03:B063   8   8   STA $27
03:B065   8   8   LDA $33
03:B067   8   8   TSB $11           ; Merge retained direction into attributes.
03:B069   8   8   LDA #$00
03:B06B   8   8   JSL $08C690       ; Select pose zero.
03:B06F   8   8   LDA #$40
03:B071   8   8   STA $1E           ; Gravity becomes 64.
03:B073   8   8   STZ $1F           ; Clear horizontal acceleration.
03:B075   8   8   STZ $1A           ; Clear old velocities before the projection.
03:B077   8   8   STZ $1B
03:B079   8   8   STZ $1C
03:B07B   8   8   STZ $1D
03:B07D   8   8   JSR $B432         ; Obtain both release velocities before testing terrain bits.
03:B080   8   8   LDA $2B
03:B082   8   8   BIT #$02          ; Contact bit one has priority.
03:B084   8   8   BEQ $03:B08E
03:B086   8   8   LDA #$FF
03:B088   8   8   STA $1A           ; Force horizontal speed to minus one Q8 unit.
03:B08A   8   8   STA $1B
03:B08C   8   8   BRA $03:B09A      ; Skip the opposite test.
```

### 03:B08E

Alternative side and angle reset.

```asm
; Source    M   X   Instruction       Interpretation
03:B08E   8   8   LDA $2B
03:B090   8   8   BIT #$01          ; Test contact bit zero.
03:B092   8   8   BEQ $03:B09A      ; No side leaves the projected horizontal word intact.
03:B094   8   8   LDA #$01
03:B096   8   8   STA $1A           ; Force horizontal speed to plus one Q8 unit.
03:B098   8   8   STZ $1B
03:B09A   8   8   REP #$20
03:B09C  16   8   LDA #$8000
03:B09F  16   8   STA $1F53         ; Reset the live angle after consuming it.
03:B0A2  16   8   STA $3A           ; Reset the display angle and angular increment.
03:B0A4  16   8   STA $38
03:B0A6  16   8   SEP #$20
03:B0A8   8   8   LDA #$02
03:B0AA   8   8   STA $02           ; Schedule transformation fall.
03:B0AC   8   8   RTS
```

### 03:B432

Shared projector, showing the transformation X8 entry. The coast caller arrives X16 through $03:B444.

```asm
; Source    M   X   Instruction       Interpretation
03:B432   8   8   REP #$20
03:B434  16   8   LDA $1F53         ; Sample the live angle before resetting it.
03:B437  16   8   XBA               ; Move the high byte into the low position.
03:B438  16   8   AND #$00FF
03:B43B  16   8   STA $7F80         ; Write the zero-extended high byte of the angle.
03:B43E  16   8   LDA #$0400
03:B441  16   8   STA $7F83         ; Write length 1024.
03:B444  16   8   SEP #$30          ; Normalize A and both indices to eight bits on both paths.
03:B446   8   8   STZ $7F82         ; Zero the third bytes of the arguments.
03:B449   8   8   STZ $7F85
03:B44C   8   8   LDA #$02
03:B44E   8   8   LDY #$13
03:B450   8   8   JSL $7E2683       ; Issue command $13 through the relocated service with A=2.
03:B454   8   8   REP #$20
03:B456  16   8   LDA $7F87         ; Read the low word of the first result.
03:B459  16   8   STA $1A           ; Save horizontal velocity.
03:B45B  16   8   LDA $7F8A         ; Read the low word of the second result.
03:B45E  16   8   STA $1C           ; Save upward velocity.
03:B460  16   8   SEP #$20
03:B462   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-morph-moth.md`
- `docs/parity/native-code/x2/x2-shared-03b364.md`
- `docs/parity/native-code/x2/x2-shared-03b4ac.md`
- `docs/parity/native-code/x2/x2-shared-03b650.md`
- `XSharp.Bosses.X2/MorphMoth.cs`
- `XSharp.Bosses.X2/Controllers/MorphMothControl.cs`
- `XSharp.Bosses.X2/Controllers/MorphMothThread.cs`
- `XSharp.Tests/X2MorphMothControlTests.cs`
- `tools/parity/test_x2_bank01_pickups.py`
- `docs/parity/native-code/x2/x2-pool-f653-2d.md`
- `docs/parity/native-code/x2/x2-pool-f59a-13.md`
- `docs/parity/native-code/x2/x2-shared-08df87.md`
- `tools/parity/test_x2_shared_queue.py`
- `tools/parity/test_x2_bank03_moth.py`

## Open questions

- Give the projection an angle of $A3FE and synthetic result words ($FF30,$02A1). The actual relocated uploader writes angle $0000A3 and radius $000400 before $7F4F=$13. At $03:B05D contact bytes 0,1,2,3 result in horizontal words $FF30,$0001,$FFFF,$FFFF. Vertical speed remains $02A1. Ordinary $03:ACA9 retains both values in every case. HP 11 and 17 at transformation become 12 and 17. The normal release does not change HP.
- The nonterminal coast test starts at angle $FF10 with angular increment $0270 and two visits remaining. It wraps to $0180 and copies all three position bytes per axis from the last pointer among the first twelve, excluding entry thirteen. On expiry the clear loop visits all thirty words, including that thirteenth record. The release leaves gravity 64 and no horizontal acceleration. The drop controls give both wall and floor together and observe two $22 commands in X then Y shake order.
- MorphMothThread.Apply also projects the high angle byte with radius $0400. MorphMothControl.Transform uses the same contact priority and MorphMothControl.Drop handles the axes separately. Device result words are supplied at the CPU interface. No hardware direction or rounding equivalence follows. Contact combinations in the direct drop control are injected. The independent room roll test runs the actual floor resolver.
