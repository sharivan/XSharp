# X2 — Serges role four, two owners and a timed receiver

Entry `$29:9F81` at file offset `$149F81` in the unheadered image. The third word of the $29:9AE0 table at $29:9AE4 routes role four to $29:9F81. With DBR=$06, D on this record and byte registers on entry, it follows the platform at +$0C but checks the body at +$3A for occupancy. A mapped rising edge $4000 starts a 70-count interval. After decrement, only values 59 down to zero write body +$30 and test incoming hits. Camera submission occurs on odd values of $09CC inside that interval. This timer runs independently of the body’s 60-count action eight.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor at D | +$0C | 2 | Platform link used only for the two integer coordinates here. | `29:9FA4` |
| Actor at D | +$3A | 2 | Body link used to check occupancy and write back the countdown. | `29:9FBD` |
| Actor at D | +$20 | 2 | Near offset for the timed receiver rectangle. | `29:9F96` |
| Actor at D | +$33 | 1 | 70 on each fresh edge, 69 immediately after decrement. The final 60 decrements are active. | `29:9F9A`, `29:9FBB`, `29:9FC8`, `29:9FCC`, `29:9FDE` |
| Low WRAM | $0A13 | 1 | High byte of the mapped input edges. Bit 6 arms the count. | `29:9FB2` |
| Low WRAM | $09CC | 1 | Odd clock values admit a camera request after hit testing. | `29:9FE9` |
| Body via +$3A | +$30 | 1 | Decremented value during the active window, including terminal zero. | `29:9FE0` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `29:9F94` | `DB D8` | `06` | `06:D8DB` | `29:9F93` | Role-four receiver in bank $06. |
| `29:9F86` | `22 DA 00` | encoded | `00:DA22` | `29:9F85` | Initialize the common actor header. |
| `29:9F9F` | `86 A2` | `29` | `29:A286` | `29:9F9E` | Initialize animation. |
| `29:9FC5` | `5C DB 00` | encoded | `00:DB5C` | `29:9FC4` | Release immediately even when the platform remains live. |
| `29:9FDB` | `1E 85 00` | encoded | `00:851E` | `29:9FDA` | Request the service with word X preserved. |
| `29:9FE6` | `9A D7 08` | encoded | `08:D79A` | `29:9FE5` | Check incoming hits. This caller does not branch on the returned result. |
| `29:9FF0` | `59 D8 00` | encoded | `00:D859` | `29:9FEF` | Use the common camera and draw service. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 29:9F81

Initialize the platform companion on the first slot visit

```asm
; Source    M   X   Instruction       Interpretation
29:9F81   8   8   LDX $01           ; Read the phase byte.
29:9F83   8   8   BNE $29:9FA2      ; Any nonzero phase takes the live path.
29:9F85   8   8   JSL $00DA22       ; Initialize the common actor header.
29:9F89   8   8   STZ $28           ; Clear +$28.
29:9F8B   8   8   LDA #$7F          ; Set the receiver value to 127.
29:9F8D   8   8   STA $27           ; Store at +$27.
29:9F8F   8   8   STZ $12           ; Clear the list selector.
29:9F91   8   8   REP #$20          ; Widen A for the contact descriptor.
29:9F93  16   8   LDA #$D8DB        ; Rectangle offset (0,-29), extents (24,21).
29:9F96  16   8   STA $20           ; Set the near descriptor.
29:9F98  16   8   SEP #$20          ; Restore byte A.
29:9F9A   8   8   STZ $33           ; Disarm the timer.
29:9F9C   8   8   LDA #$0C          ; Select local sequence twelve.
29:9F9E   8   8   JSR $A286         ; Initialize animation.
29:9FA1   8   8   RTL               ; No owner check or input read on this visit.
```

### 29:9FA2

Position from the platform, then read input and check the body

```asm
; Source    M   X   Instruction       Interpretation
29:9FA2   8   8   REP #$30          ; Use word positions and links.
29:9FA4  16  16   LDX $0C           ; Platform link.
29:9FA6  16  16   LDA $0005,X       ; Read integer platform X.
29:9FA9  16  16   STA $05           ; Copy X without its fraction.
29:9FAB  16  16   LDA $0008,X       ; Read integer platform Y.
29:9FAE  16  16   STA $08           ; Copy Y without its fraction.
29:9FB0  16  16   SEP #$20          ; Narrow A only.
29:9FB2   8  16   LDA $0A13         ; High byte of the current mapped edge word.
29:9FB5   8  16   BIT #$40          ; Test $4000 via the high byte.
29:9FB7   8  16   BEQ $29:9FBD      ; No matching edge preserves the timer.
29:9FB9   8  16   LDA #$46          ; Start at 70 on every matching edge.
29:9FBB   8  16   STA $33           ; Store before checking for body release.
29:9FBD   8  16   LDX $3A           ; Second link, the original body.
29:9FBF   8  16   LDA $0000,X       ; Read the occupancy byte through word X.
29:9FC2   8  16   BNE $29:9FC8      ; Nonzero permits timer processing.
```

### 29:9FC4

Missing body

```asm
; Source    M   X   Instruction       Interpretation
29:9FC4   8  16   JML $00DB5C       ; Release immediately even when the platform remains live.
```

### 29:9FC8

Run the active window and report the countdown to the body

```asm
; Source    M   X   Instruction       Interpretation
29:9FC8   8  16   LDA $33           ; Read the timer as a byte.
29:9FCA   8  16   BEQ $29:9FF3      ; Zero on entry is idle.
29:9FCC   8  16   DEC $33           ; Decrement once, including the edge visit.
29:9FCE   8  16   LDA $33           ; Reload the new value.
29:9FD0   8  16   CMP #$3C          ; Compare to 60 unsigned.
29:9FD2   8  16   BCS $29:9FF3      ; Values 69 through 60 do not publish or test hits.
29:9FD4   8  16   AND #$0F          ; Test divisibility by sixteen.
29:9FD6   8  16   BNE $29:9FDE      ; Nonmultiples skip the command only.
29:9FD8   8  16   LDA #$77          ; Supply command $77 for 48, 32, 16 and zero.
29:9FDA   8  16   JSL $00851E       ; Request the service with word X preserved.
29:9FDE   8  16   LDA $33           ; Reload the decremented count.
29:9FE0   8  16   STA $0030,X       ; Write body +$30. The body ran earlier in the measured slot order.
29:9FE3   8  16   SEP #$10          ; Narrow X before receiver processing.
```

### 29:9FE5

Test every active visit but submit on alternate visits

```asm
; Source    M   X   Instruction       Interpretation
29:9FE5   8   8   JSL $08D79A       ; Check incoming hits. This caller does not branch on the returned result.
29:9FE9   8   8   LDA $09CC         ; Sample the shared actor clock.
29:9FEC   8   8   LSR A             ; Transfer its low bit to carry.
29:9FED   8   8   BCC $29:9FF3      ; Even clock skips the camera call.
```

### 29:9FEF

Odd clock submission

```asm
; Source    M   X   Instruction       Interpretation
29:9FEF   8   8   JML $00D859       ; Use the common camera and draw service.
```

### 29:9FF3

Return without submission

```asm
; Source    M   X   Instruction       Interpretation
29:9FF3   8  16   RTL               ; Early timer branches return with X16. The even-clock return after receiver processing uses X8. RTL consumes no index-width-dependent operand.
```

## Sources

- `docs/parity/native-code/x2/x2-fortress-boss.md`
- `docs/parity/native-code/x2/x2-pool-fa37-25.md`
- `docs/parity/native-code/x2/x2-pool-fa37-26.md`
- `docs/parity/native-code/x2/x2-pool-fa37-27.md`
- `docs/parity/native-code/x2/x2-actor-1c.md`
- `XSharp.Bosses.X2/Module.cs`
- `tools/parity/test_x2_bank29_serges.py`

## Open questions

- Use the stage 01 row 116 fixture of $29:A0E3 with $09CC initially zero. D=$0DD8 points at $0D98 for position and $0D58 for lifetime and timer output. At visit 198 supply mapped current $4000, previous zero via $00:E55A. Keep it held so the edge lasts one scan. The body chooses eight at 198 and clears it at 259. The receiver stores 69 on 198, begins calling $08:D79A at 208 and calls it 60 times through 267 inclusive. The 30 camera requests run from 209 through 267 every other visit.
- Command $77 is requested at visits 219, 235, 251 and 267 when the decremented count is 48, 32, 16 and zero. The last write and test on zero occur only when entering with one. A subsequent visit with initial zero skips both. No sound data or playback timing is inferred.
- The retirement control supplies a live platform, an absent body and a simultaneous edge. Platform coordinates and the new timer 70 are stored before the release jump. No decrement occurs. The receiver rectangle and timing are consistent with protection attached to the platform. Reflection, visuals and response to each player weapon still require live contact tests. The reviewed X2BossesModule lacks an actor $56 registration.
