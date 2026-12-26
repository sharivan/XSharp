# X2 — Road Rider correction when the player is on the opposite side

Entry `$02:AA45` at file offset `$012A45` in the unheadered image. The grounded call at $02:A986 enters with byte A and indexes, DBR=$06, binary arithmetic and D on the actor. The player integer X is compared as an unsigned word. Equality puts the player on the right. Only a mismatch with the complete facing byte permits the speed test. Signed 8.8 speeds in [-1024,1024) subpixels per update bypass correction. Otherwise add 96 for left facing or subtract 96 for right facing, using wrapping word arithmetic. The next grade and crest checks see the corrected speed.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $09DD | 2 | Integer player X. | `02:AA49` |
| Road Rider at D | +$05 | 2 | Integer actor X compared unsigned. | `02:AA4C` |
| Road Rider at D | +$33 | 1 | Facing zero for left or $40 for right. The word BIT reads this as the high byte. | `02:AA52`, `02:AA64` |
| Road Rider at D | +$1A | 2 | Signed 8.8 horizontal speed corrected before the crest check. | `02:AA56`, `02:AA6C`, `02:AA6E` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `02:A987` | `45 AA` | `02` | `02:AA45` | `02:A986` | Apply the correction before the grade and crest calls. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 02:A986

Grounded caller.

```asm
; Source    M   X   Instruction       Interpretation
02:A986   8   8   JSR $AA45         ; Apply the correction before the grade and crest calls.
```

### 02:AA45

Side, dead zone and direction-specific increment.

```asm
; Source    M   X   Instruction       Interpretation
02:AA45   8   8   REP #$20          ; Widen A only.
02:AA47  16   8   LDX #$40          ; Default to player on the right.
02:AA49  16   8   LDA $09DD
02:AA4C  16   8   CMP $05
02:AA4E  16   8   BCS $02:AA52      ; C set includes exact equality.
02:AA50  16   8   LDX #$00          ; Use zero when the player is strictly left.
02:AA52  16   8   CPX $33           ; CPX compares the entire byte despite word A.
02:AA54  16   8   BEQ $02:AA70      ; Matching side skips all speed work.
02:AA56  16   8   LDA $1A
02:AA58  16   8   CLC
02:AA59  16   8   ADC #$0400        ; Bias a signed 8.8 word by four pixels.
02:AA5C  16   8   CMP #$0800
02:AA5F  16   8   BCC $02:AA70      ; The unsigned test excludes -1024 and includes +1024 from correction.
02:AA61  16   8   LDA #$0060
02:AA64  16   8   BIT $32           ; BIT word at +$32 puts +$33 bit six into V.
02:AA66  16   8   BVC $02:AA6B
02:AA68  16   8   LDA #$FFA0        ; Right facing selects minus 96.
02:AA6B  16   8   CLC
02:AA6C  16   8   ADC $1A           ; Apply the signed increment without incoming carry.
02:AA6E  16   8   STA $1A           ; Store only after the side and magnitude gates.
02:AA70  16   8   SEP #$20
02:AA72   8   8   RTS               ; Return M8/X8 with X holding the player side. Flags come from CPX, CMP or the final word ADC.
```

## Sources

- `docs/parity/native-code/x2/x2-actor-road-rider.md`
- `docs/parity/native-code/x2/x2-shared-02a381.md`
- `docs/parity/native-code/x2/x2-shared-02a4ca.md`
- `XSharp.Enemies.X2/Enemies/Functional/RoadRiderMotion.cs`
- `tools/parity/test_x2_banks01_03.py`

## Open questions

- RoadRiderMotion.Drive matches the tested inequalities including the tie at the actor X and the asymmetric endpoints. The byte comparison at $02:AA52 uses all eight facing bits, while the arithmetic uses only bit six. The two ordinary facing values agree with the managed Direction enum. No other value has been demonstrated in play.
- Probe both facings at player X equal, one smaller and one greater. Include speeds -1025, -1024, 1023, 1024 and both word extremes. The speed adjustment depends on facing even if an artificial velocity points the other way. The tests stop before the later per-grade limits.
