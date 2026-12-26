# X3 — Room defeat restores the owner and submits the palette request before testing player health

$3F:E2D3 (headerless file offset $1FE2D3). This completes the tail of $3F:E2BA on expiration of the first 60-visit worker timer. The caller uses M8 X8 with D at the room owner and DBR=$06. It reasserts $1F4F=$7F on every entry. Removal of the seven dispatch gates and resumption of player control are separate events. The later effect scheduler is covered in its own review.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Owner | +$00 | 1 | Restore status one after the restricted sweep. | `3F:E2D1` |
| Owner | +$35 | 1 | Decremented in phases zero and four. | `3F:E1FA`, `3F:E268` |
| Low WRAM | $1F25 | 7 | Dispatch gates cleared before the palette service. | `3F:E2BA`, `3F:E2CC` |
| Low WRAM | $1F4F | 1 | Worker signal overwritten on every visit and by the player release. | `3F:E1CB`, `04:D164`, `3F:E2F5`, `3F:E286` |
| Low WRAM | $0A7B | 1 | Pending player action written once or twice according to companion flags. | `04:D138`, `04:D1DA` |
| Low WRAM | $0A7D | 1 | Companion flags, bit four selects the deferred request. | `04:D1D1`, `04:D1DF`, `04:D1EB` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `3F:E1D3` | `D9 E1` | `3F` | `3F:E1D9` | `3F:E1D0` | Initial countdown. |
| `3F:E1D5` | `09 E2` | `3F` | `3F:E209` | `3F:E1D0` | Effect scheduler. |
| `3F:E1D7` | `68 E2` | `3F` | `3F:E268` | `3F:E1D0` | Final countdown. |
| `3F:E1E1` | `E5 E1` | `3F` | `3F:E1E5` | `3F:E1DB` | Setup. |
| `3F:E1E3` | `FA E1` | `3F` | `3F:E1FA` | `3F:E1DB` | Countdown. |
| `06:8248` | `41 85` | `06` | `06:8541` | `01:806B` | Unbiased palette program at selector $C8. |
| `3F:E1FF` | `BA E2 3F` | encoded | `3F:E2BA` | `3F:E1FE` | Release. |
| `3F:E2D6` | `5B 80 01` | encoded | `01:805B` | `3F:E2D5` | Palette service. |
| `3F:E2E1` | `30 D1 04` | encoded | `04:D130` | `3F:E2E0` | Restore pending action. |
| `3F:E2F9` | `CA D1 04` | encoded | `04:D1CA` | `3F:E2F8` | Request wait. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 3F:E1C9

Worker entry.

```asm
; Source    M   X   Instruction       Interpretation
3F:E1C9   8   8   LDA #$7F
3F:E1CB   8   8   STA $1F4F         ; Overwrite $1F4F with $7F before every action, even on the last visit.
3F:E1CE   8   8   LDX $02
3F:E1D0   8   8   JMP ($E1D3,X)     ; Raw offsets zero, two and four in program bank $3F.
```

### 3F:E1D9

First phase.

```asm
; Source    M   X   Instruction       Interpretation
3F:E1D9   8   8   LDX $03
3F:E1DB   8   8   JSR ($E1E1,X)     ; Offset two counts down the timer loaded by setup.
3F:E1DE   8   8   JMP $E393         ; The test stops at the common output path.
```

### 3F:E1FA

Expiration.

```asm
; Source    M   X   Instruction       Interpretation
3F:E1FA   8   8   DEC $35
3F:E1FC   8   8   BNE $3F:E208      ; Positive remaining count returns directly. An initial zero would wrap to $FF.
3F:E1FE   8   8   JSL $3FE2BA       ; Run the release helper on the transition to zero.
3F:E202   8   8   LDA #$02
3F:E204   8   8   STA $02           ; Even zero masked player health advances the owner to phase two with zero step.
3F:E206   8   8   STZ $03
3F:E208   8   8   RTS
```

### 3F:E2BA

Release and palette.

```asm
; Source    M   X   Instruction       Interpretation
3F:E2BA   8   8   STZ $1F25
3F:E2BD   8   8   STZ $1F26
3F:E2C0   8   8   STZ $1F27
3F:E2C3   8   8   STZ $1F28
3F:E2C6   8   8   STZ $1F29
3F:E2C9   8   8   STZ $1F2A
3F:E2CC   8   8   STZ $1F2B         ; Stop after $1F2B. The adjacent $1F2C is still set by the earlier prologue.
3F:E2CF   8   8   LDA #$01
3F:E2D1   8   8   STA $00           ; Restore the owner to ordinary positive status.
3F:E2D3   8   8   LDY #$C8          ; Y=$C8 is a byte offset into the bank-six palette directory.
3F:E2D5   8   8   JSL $01805B       ; The request runs even when the player has no HP.
3F:E2D9   8   8   LDA $09FF
3F:E2DC   8   8   AND #$7F
3F:E2DE   8   8   BEQ $3F:E28D      ; Masked zero returns through $E28D without touching the pending action.
3F:E2E0   8   8   JSL $04D130       ; For a live player, first restore the saved action and clear $1F4F.
```

### 3F:E2E4

Stage override and wait request.

```asm
; Source    M   X   Instruction       Interpretation
3F:E2E4   8   8   LDA $1FAE
3F:E2E7   8   8   CMP #$0B
3F:E2E9   8   8   BNE $3F:E2F8      ; Only stage $0B with nonzero $0CC8 writes both signals to one.
3F:E2EB   8   8   LDA $0CC8
3F:E2EE   8   8   BEQ $3F:E2F8
3F:E2F0   8   8   LDA #$01
3F:E2F2   8   8   STA $1F45
3F:E2F5   8   8   STA $1F4F         ; This one is transient because the next worker entry writes $7F again.
3F:E2F8   8   8   JML $04D1CA       ; The tail jump invokes the normal player wait gate after restoration.
```

### 01:805B

Directory access at byte index $C8.

```asm
; Source    M   X   Instruction       Interpretation
01:805B   8   8   PHP
01:805C   8   8   PHD
01:805D   8   8   SEP #$20
01:805F   8   8   REP #$10          ; Widen the supplied zero-extended Y.
01:8061   8  16   STZ $0002
01:8064   8  16   STZ $0003
01:8067   8  16   PEA $0000
01:806A   8  16   PLD
01:806B   8  16   LDA $8180,Y       ; Reads at $06:8248 and $06:8249 select $06:8541.
01:806E   8  16   STA $10
01:8070   8  16   LDA $8181,Y
01:8073   8  16   STA $11
01:8075   8  16   LDA #$0C
01:8077   8  16   STA $16           ; Source bank $0C. The program loads 16 words at destination index $A0. Only destination addresses are checked here.
```

### 04:D130

Restore current pending action.

```asm
; Source    M   X   Instruction       Interpretation
04:D130   8   8   PHP
04:D131   8   8   SEP #$30
04:D133   8   8   LDA $0A42
04:D136   8   8   ORA #$80          ; Set bit seven of the saved action for the pending request.
04:D138   8   8   STA $0A7B
04:D13B   8   8   AND #$7F
04:D13D   8   8   CMP #$0E          ; The test value $0E also selects bit seven in the companion flags.
```

### 04:D161

Restoration tail.

```asm
; Source    M   X   Instruction       Interpretation
04:D161   8   8   STZ $0A46         ; Clear the player hold and global signal, then restore the previous processor status.
04:D164   8   8   STZ $1F4F
04:D167   8   8   PLP
```

### 04:D1CA

Normal wait request.

```asm
; Source    M   X   Instruction       Interpretation
04:D1CA   8   8   LDA $09FF
04:D1CD   8   8   AND #$7F
04:D1CF   8   8   BEQ $04:D1EE
04:D1D1   8   8   LDA $0A7D
04:D1D4   8   8   BIT #$10
04:D1D6   8   8   BNE $04:D1E9      ; Bit four selects a deferred change instead.
04:D1D8   8   8   LDA #$9E
04:D1DA   8   8   STA $0A7B         ; Otherwise replace the restored pending action with $9E.
04:D1DD   8   8   LDA #$80
04:D1DF   8   8   TRB $0A7D
04:D1E2   8   8   STA $0A46         ; Set hold $80 and clear the player inhibition byte.
04:D1E5   8   8   STZ $0A08
04:D1E8   8   8   RTL
```

### 04:D1E9

Deferred wait request.

```asm
; Source    M   X   Instruction       Interpretation
04:D1E9   8   8   LDA #$20          ; Set bit five without replacing the restored action. The zero-health branch uses the RTL directly.
04:D1EB   8   8   TSB $0A7D
04:D1EE   8   8   RTL
```

### 3F:E268

Final countdown, independently selected in the test.

```asm
; Source    M   X   Instruction       Interpretation
3F:E268   8   8   DEC $35
3F:E26A   8   8   BNE $3F:E28D
3F:E26C   8   8   LDA $09FF
3F:E26F   8   8   AND #$7F
3F:E271   8   8   BEQ $3F:E289      ; Zero masked player HP, zero owner variant or stage $0B with a live fixed slot preserve the signals.
3F:E273   8   8   LDA $0B
3F:E275   8   8   BEQ $3F:E289
3F:E277   8   8   LDA $1FAE
3F:E27A   8   8   CMP #$0B
3F:E27C   8   8   BNE $3F:E283
3F:E27E   8   8   LDA $0CC8
3F:E281   8   8   BNE $3F:E289
3F:E283   8   8   STZ $1F45         ; Only the admitted path clears both.
3F:E286   8   8   STZ $1F4F
3F:E289   8   8   LDA #$FF
3F:E28B   8   8   STA $34           ; Completion is always $FF at countdown zero.
3F:E28D   8   8   RTL
```

## Sources

- `docs/parity/native-code/x3/x3-boss-victory.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-pool-f527-1d.md`
- `docs/parity/native-code/x3/x3-service-04b6d6.md`
- `docs/parity/native-code/x3/x3-service-04d8cf.md`
- `docs/parity/native-code/x3/x3-shared-0096f6.md`
- `tools/parity/test_x3_banks3c_3f.py`
- `XSharp.Enemies.X3/Enemies/Functional/X3RoomDefeat.cs`
- `XSharp.Enemies.X3/Enemies/Functional/HellCrusher.cs`

## Open questions

- Regression. test_x3_collision_dynamic.py crosses stage seven and eleven, zero and nonzero fixed slot, HP $00, $10, $80 and $90, and both wait gates. Start at timer two. Only the second call writes 32 consecutive bytes at $06:0440 through $06:045F, then checks HP. Dead cases leave the pending action unchanged. With saved action $0E and a live player the ordinary case writes $8E then $9E. With flag $10 set, it retains $8E and leaves flags $B0.
- The final-countdown probe supplies a nonzero variant and timer one separately. $1F45 and $1F4F become zero for an ordinary living case. Stage $0B with active fixed slot instead ends at one and $7F. This does not assume either signal stayed constant between the two isolated phases.
- XSharp. X3RoomDefeat.Advance returns Active, Hide or Done plus a burst radius. HellCrusher.AdvanceDefeat consumes that timing but does not express this seven-gate release, palette selection and successive player requests. Check room-specific scene ownership before inferring a gameplay discrepancy from a matching burst schedule.
