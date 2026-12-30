# X1 — Thunder Slimer release by ordinary zero and by an edge after wrap

X1 USA v1.0, $83:AA94 at headerless file offset $01AA94. Two controller histories share nineteen events. Continued holding reaches zero on DEC. The twentieth edge instead reaches zero after SBC and placement continues. The next two ordinary visits wrap the byte and the next edge takes BMI.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$10 | 1 | Hold timer. | `83:AA80`, `83:AA94`, `83:AAA5`, `83:AAAA` |
| Actor direct page | +$0F | 1 | Command flags. | `83:AB02` |
| Actor direct page | +$0C | 2 | Parent direct page. | `83:AB11` |
| Parent at X | +$37 | 1 | Outstanding goo. | `83:AB13` |
| Low WRAM | $0BCF | 1 | Player HP. | `83:AA88` |
| Low WRAM | $0BD4 | 1 | Posted hold status. | `83:AA91` |
| Low WRAM | $0BE2 | 2 | New edges. | `83:AA9D`, `83:AAA0` |
| Low WRAM | $0BAD | 2 | Player integer X. | `83:AA77`, `83:AB44` |
| Low WRAM | $0BB0 | 2 | Player integer Y. | `83:AB3F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `83:AA85` | `07 8F 84` | encoded | `84:8F07` | `83:AA84` | Start hold. |
| `83:AA9B` | `F1 86` | `83` | `83:86F1` | `83:AA9A` | Action store. |
| `83:AAAF` | `EA 8E 84` | encoded | `84:8EEA` | `83:AAAE` | Advance while waiting. |
| `83:AAB3` | `38 AB` | `83` | `83:AB38` | `83:AAB2` | Place. |
| `83:AAFF` | `07 8F 84` | encoded | `84:8F07` | `83:AAFE` | Start burst. |
| `83:AB0B` | `EA 8E 84` | encoded | `84:8EEA` | `83:AB0A` | Step burst. |
| `83:AB17` | `A3 83 82` | encoded | `82:83A3` | `83:AB16` | Retire child. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 83:AA6A

Grounded action $0C and ordinary expiry.

```asm
; Source    M   X   Instruction       Interpretation
83:AA6A   8   8   LDX $03
83:AA6C   8   8   BNE $83:AA88      ; One initialization per grounded claim.
83:AA6E   8   8   INC $03
83:AA70   8   8   REP #$20
83:AA72  16   8   LDA #$C307
83:AA75  16   8   STA $20           ; Use descriptor $C307.
83:AA77  16   8   LDA $0BAD         ; Sample X only on entry.
83:AA7A  16   8   STA $05
83:AA7C  16   8   SEP #$20
83:AA7E   8   8   LDA #$78
83:AA80   8   8   STA $10           ; 120 before the first decrement.
83:AA82   8   8   LDA #$07
83:AA84   8   8   JSL $848F07
83:AA88   8   8   LDA $0BCF         ; Test the raw player HP byte.
83:AA8B   8   8   BEQ $83:AA98
83:AA8D   8   8   BMI $83:AA98      ; A negative value also releases.
83:AA8F   8   8   LDA #$08
83:AA91   8   8   TSB $0BD4         ; Post bit three before testing the counter.
83:AA94   8   8   DEC $10           ; Byte decrement. Zero goes directly to burst.
83:AA96   8   8   BNE $83:AA9D
83:AA98   8   8   LDA #$10
83:AA9A   8   8   JMP $86F1         ; Select $10 and reset the substate.
```

### 83:AA9D

Newly pressed bits from either controller byte.

```asm
; Source    M   X   Instruction       Interpretation
83:AA9D   8   8   LDA $0BE2
83:AAA0   8   8   ORA $0BE3         ; Fold both bytes.
83:AAA3   8   8   BEQ $83:AAAE      ; Held inputs without any edge cost only the ordinary decrement.
83:AAA5   8   8   LDA $10
83:AAA7   8   8   SEC
83:AAA8   8   8   SBC #$05          ; One subtraction for a nonempty mask.
83:AAAA   8   8   STA $10
83:AAAC   8   8   BMI $83:AA98      ; Test bit seven after storing. Zero continues.
83:AAAE   8   8   JSL $848EEA
83:AAB2   8   8   JMP $AB38         ; Repeat placement only if the hold continued.
```

### 83:AB38

Integer placement.

```asm
; Source    M   X   Instruction       Interpretation
83:AB38   8   8   REP #$21          ; Use a word and clear carry.
83:AB3A  16   8   LDA $08
83:AB3C  16   8   ADC #$FFF8
83:AB3F  16   8   STA $0BB0         ; Player Y becomes the projectile's integer Y minus eight.
83:AB42  16   8   LDA $05
83:AB44  16   8   STA $0BAD         ; Copy integer X with the player's fraction left alone.
83:AB47  16   8   SEP #$20
83:AB49   8   8   RTS
```

### 83:AAF6

Burst selection and end flag.

```asm
; Source    M   X   Instruction       Interpretation
83:AAF6   8   8   LDX $03
83:AAF8   8   8   BNE $83:AB02
83:AAFA   8   8   INC $03
83:AAFC   8   8   LDA #$09
83:AAFE   8   8   JSL $848F07       ; Use selector nine once.
83:AB02   8   8   LDA $0F
83:AB04   8   8   BPL $83:AB0A      ; Wait for bit seven.
83:AB06   8   8   LDA #$04
83:AB08   8   8   STA $01           ; Dispatch state four on the next slot visit.
83:AB0A   8   8   JSL $848EEA
83:AB0E   8   8   RTS
```

### 83:AB0F

Delayed return of ownership.

```asm
; Source    M   X   Instruction       Interpretation
83:AB0F   8   8   REP #$10
83:AB11   8  16   LDX $0C           ; Word pointer into the enemy pool.
83:AB13   8  16   DEC $0037,X       ; Lower the parent count once.
83:AB16   8  16   JML $8283A3       ; Then clear the child.
```

## Sources

- `docs/parity/native-code/x1/x1-actor-03.md`
- `docs/parity/native-code/x1/x1-pool-f793-19.md`
- `docs/parity/native-code/x1/x1-pool-f793-18.md`
- `docs/parity/native-code/x1/x1-event-00.md`
- `docs/parity/native-code/x1/x1-event-0d.md`
- `docs/parity/native-code/x1/x1-shared-818167.md`
- `docs/parity/native-code/x1/x1-airborne-movement.md`
- `tools/parity/test_x1_chameleon_axemax.py`
- `tools/parity/test_x1_sky_claw_capture.py`
- `tools/parity/test_x1_slimer_anchor.py`
- `XSharp/Engine/Entities/Enemies/Minibosses/ThunderSlimer/SlimerProjectile.cs`
- `XSharp/Engine/Entities/Enemies/Minibosses/ThunderSlimer/ThunderSlimer.cs`
- `XSharpShared/Engine/Enemies/X1/ThunderSlimerControl.cs`
- `XSharp/Engine/Entities/Player.cs`
- `XSharp/Engine/Entities/PlayerCaptureDamage.cs`
- `tools/parity/test_x1_slimer_goo.py`

## Open questions

- Stage 06, checkpoint zero. Use the foreground and READY sequence from test_x1_chameleon_axemax and right through visit 215. Run the reset seed store and align once on the upper corridor at (2846,591), camera (2718,512) with horizontal bounds 0 and 2816 and vertical bounds 512. Only raw input and queue consumption follow. Visit numbers count scheduler calls. The route to that starting alignment, cartridge checks, device responses, interrupts and presentation remain outside the probes.
- Use right through 333, down through 425, left through 523, right through 727 and no input through 747. The shared action and facing windows keep WRAM. Fall entry stops at $81:8526 and a separate suffix starts at $81:8542 with the CPU return stack intact. This occurs on visits 223, 268, 313, 418, 514 and 537 during the approach.
- Real overlap stops before $84:9D07. Continue independently at $84:9D23 with the same WRAM and CPU return stack. No device read or counter update is supplied. The scheduler tests only the sign of $1F9F. Two increments from zero would still leave this clear. The suffix checks that no other reader consults that counter. Later observations are conditional on these windows.
- Alternate right and left from 748 through 767. Hold jump from 756. Add shot on 748, 756 and 765. Keep left on 768 and 769, then resume alternating from 770 through 792. An additional fall-entry suffix is used on 758.
- At 748 no input leaves 119 in a separate continuation. The main input mask $4100 leaves 114. At the room release on 755 the value is 72. Nineteen edge visits leave six on 766. A branch holding right and jump gives six empty edge words, selection of $10 on visit 772 and no placement on that last visit.
- In the main run the twentieth event leaves exactly zero on 767. Held inputs on 768 and 769 leave 255 and 254. On 770 a new direction leaves 248, selects $10 and skips placement. The status bit remains set at that return, clears on 771 and stays clear. The end flag posts state four on 791. On 792 the parent count falls from four to three and the child slot clears.
- A04 in docs/parity/cloud-reviews/field-reports-2026-12-27.md. Source comparison to XSharp master 999a448e642383ac27becbd99b747a622864db12. SlimerProjectile.AdvanceGoo uses byte arithmetic and distinguishes the ordinary equality test from the sign after the extra subtraction at this revision. The two controller histories provide timing checks. These paths do not test loss of the owner or a zero HP interruption.
