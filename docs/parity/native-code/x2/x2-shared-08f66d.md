# X2 — Overdrive Ostrich run and hop contact, player carry and simultaneous shot

Entry `$08:F66D` at file offset `$04766D` in the unheadered image. X2 USA. D selects type 3 ID $35 and DBR=$06. Decimal clear. $08:E98E forms a weapon row before calling player contact. A positive contact in a forward active charge arms 32 displacements. $08:F66D consumes one immediately if the low seven player HP bits survive. The weapon receiver runs afterwards. The listed selector uses ordinary M8 X8 action returns. A launch through $08:F644 can leave X16 and widen only the +$35 read before $08:D752 forces word indices.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 ID $35 at D | +$02 | 1 | Run four and hop six can arm a new carry. | `08:E9A4`, `08:E9AA` |
| Type 3 ID $35 at D | +$03 | 1 | Even action phase. Six is the inclusive active threshold. | `08:E9B0` |
| Type 3 ID $35 at D | +$1A | 2 | Signed 8.8 horizontal speed. | `08:E9C2`, `08:E9C5`, `08:E9CD` |
| Type 3 ID $35 at D | +$28 | 1 | Masked weapon response row. | `08:E996`, `08:E99A`, `08:E99C` |
| Type 3 ID $35 at D | +$35 | 1 | Flash timer in the ordinary byte-index path. | `08:E990` |
| Type 3 ID $35 at D | +$38 | 1 | Pending displacements, initially 32. | `08:E9BE`, `08:F674`, `08:F678` |
| Type 3 ID $35 at D | +$39 | 2 | Signed step in whole pixels after 1.5 times the fixed-point speed. | `08:E9D3`, `08:E9D7`, `08:E9DB`, `08:F67C` |
| Type 3 ID $35 at D | +$3B | 1 | Action mask for the weapon row. | `08:E998` |
| Low WRAM | $09FF | 1 | Player HP, zero in bits zero through six pauses movement. | `08:F66D` |
| Low WRAM | $09DD | 2 | Integer player world X. | `08:F67E`, `08:F681` |
| Low WRAM | $09E0 | 2 | Integer player world Y. | `08:F684`, `08:F68B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:E99F` | `52 D7 08` | encoded | `08:D752` | `08:E99E` | Run player or auxiliary contact before scanning weapon slots. This call normalizes index width on the tested returns. |
| `08:E9B7` | `25 F6 08` | encoded | `08:F625` | `08:E9B6` | Test facing against the integer player X using the current body X. |
| `08:E9E7` | `6D F6` | `08` | `08:F66D` | `08:E9E6` | Consume pending carry before the receiver at $08:E9E9. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:E98E

Ordinary post-action width, touch qualification and signed displacement setup.

```asm
; Source    M   X   Instruction       Interpretation
08:E98E   8   8   LDA #$0D          ; Begin with weapon response row 13.
08:E990   8   8   LDX $35           ; Normally a byte read. A launch returning X16 reads +$36 as the high byte too.
08:E992   8   8   BEQ $08:E996      ; Zero preserves row 13.
08:E994   8   8   LDA #$05          ; Use row five when the loaded index value is nonzero.
08:E996   8   8   STA $28           ; Save the provisional row.
08:E998   8   8   LDA $3B
08:E99A   8   8   AND $28           ; Intersect it with the action mask.
08:E99C   8   8   STA $28
08:E99E   8   8   JSL $08D752       ; Run player or auxiliary contact before scanning weapon slots. This call normalizes index width on the tested returns.
08:E9A2   8   8   BEQ $08:E9DD      ; Z set skips the new carry, leaving any prior countdown for $F66D.
08:E9A4   8   8   LDA $02
08:E9A6   8   8   CMP #$04          ; Compare the action with four.
08:E9A8   8   8   BMI $08:E9DD      ; N set excludes lower legal even actions.
08:E9AA   8   8   LDA $02
08:E9AC   8   8   CMP #$08          ; Compare again with eight.
08:E9AE   8   8   BPL $08:E9DD      ; N clear excludes eight and later actions in the legal domain.
08:E9B0   8   8   LDA $03
08:E9B2   8   8   CMP #$06          ; Test the phase against six.
08:E9B4   8   8   BMI $08:E9DD      ; Negative skips charges still preparing.
08:E9B6   8   8   JSL $08F625       ; Test facing against the integer player X using the current body X.
08:E9BA   8   8   BCC $08:E9DD      ; Carry clear is behind the charge.
08:E9BC   8   8   LDA #$20
08:E9BE   8   8   STA $38           ; Load 32 visits, including the current one when the player survives.
08:E9C0   8   8   REP #$20          ; Widen A for the signed 8.8 speed.
08:E9C2  16   8   LDA $1A
08:E9C4  16   8   LSR A             ; Shift by one, temporarily clearing the sign.
08:E9C5  16   8   BIT $1A           ; Copy the original speed sign into N.
08:E9C7  16   8   BPL $08:E9CC
08:E9C9  16   8   ORA #$8000        ; Restore the sign to implement arithmetic right shift.
08:E9CC  16   8   CLC
08:E9CD  16   8   ADC $1A           ; Add the unshifted speed modulo 65536.
08:E9CF  16   8   XBA               ; Move the integer byte into the low position.
08:E9D0  16   8   AND #$00FF
08:E9D3  16   8   STA $39           ; Store a zero-extended integer.
08:E9D5  16   8   SEP #$20
08:E9D7   8   8   BIT $39           ; With A narrow, BIT sees the sign of the integer byte.
08:E9D9   8   8   BPL $08:E9DD      ; Leave high byte zero for a nonnegative step.
08:E9DB   8   8   DEC $3A           ; Decrement the high byte to $FF for a negative step.
```

### 08:E9E6

Call site between the raw player-HP gate and weapon scan.

```asm
; Source    M   X   Instruction       Interpretation
08:E9E6   8   8   JSR $F66D         ; Consume pending carry before the receiver at $08:E9E9.
```

### 08:F66D

Apply one integer displacement without consuming the fractional bytes.

```asm
; Source    M   X   Instruction       Interpretation
08:F66D   8   8   LDA $09FF         ; Read player HP including any new pending-hit bit.
08:F670   8   8   AND #$7F          ; Ignore bit seven for movement.
08:F672   8   8   BEQ $08:F690      ; Zero pauses without clearing the stored count.
08:F674   8   8   LDA $38
08:F676   8   8   BEQ $08:F690      ; Nothing to consume when the count is zero.
08:F678   8   8   DEC $38           ; Pay the first visit immediately.
08:F67A   8   8   REP #$21          ; REP clears M and carry.
08:F67C  16   8   LDA $39
08:F67E  16   8   ADC $09DD         ; Add the signed whole-pixel step to player X.
08:F681  16   8   STA $09DD         ; Write only the 16-bit integer field.
08:F684  16   8   LDA $09E0
08:F687  16   8   SEC
08:F688  16   8   SBC #$0003        ; Subtract three screen pixels with SEC.
08:F68B  16   8   STA $09E0         ; Write only integer Y.
08:F68E  16   8   SEP #$20          ; Return to byte accumulator mode.
08:F690   8   8   RTS               ; Return to the weapon receiver.
```

## Sources

- `docs/parity/native-code/x2/x2-boss-damage.md`
- `XSharp/Engine/Entities/Enemies/Bosses/Boss.cs`
- `XSharp/Engine/Entities/Sprite.cs`
- `tools/parity/test_x2_boss_victory.py`
- `docs/parity/native-code/x2/x2-overdrive-ostrich.md`
- `docs/parity/native-code/x2/x2-shared-08e9e9.md`
- `docs/parity/native-code/x2/x2-actor-tiranos.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-07.md`
- `docs/parity/native-code/x2/x2-service-00da22.md`
- `docs/bosses/review/X2-OverdriveOstrich.md`
- `XSharp.Bosses.X2/OverdriveOstrich.cs`
- `XSharp.Bosses.X2/Controllers/OverdriveOstrichControl.cs`
- `XSharp.Tests/X2OverdriveOstrichControlTests.cs`
- `tools/parity/test_x2_bank07_08_crab_ostrich.py`

## Open questions

- Regression carry_samples starts at the stage 7 event 99 position (6184,908), HP 24. Supply ground shape $A153 and place the player 96 pixels ahead through t42. Reposition at t43 before the negative animation marker launches either action. Rightward $0330 gives +4 per carry and leftward $FCD0 gives -5. Starting one whole pixel ahead with 16 HP writes $09FF=$8C, request $0A7B=$8E, decrements the carry to 31 and moves Y from 908 to 905. The next visit needs remaining HP and count, independent of a fresh overlap.
- At equal integer X, even +1/256 or +255/256 player offset satisfies the left-facing case only. $08:F625 uses N after CMP in the bounded arena. The probes preserve $09DC and $09DF, wrap both integer words and show that HP $00 or $80 pauses an existing count. Action two, action eight and phase four can take damage without arming a carry. Player immunity with no secondary target vetoes the contact. A zero +$3B masks the weapon row without suppressing ordinary touch.
- At t43 put the player one pixel in front with four HP and center the previously launched buster on the boss. The contact writes $09FF=$80 and $0A7B=$8C. The carry remains 32 with no movement. The literal-zero test at $08:E9DD does not disable the weapon and +$27 becomes $97. Starting at five HP gives $81 and a first displacement before the same boss hit. These are isolated simultaneous contacts. Stage progression after player death remains outside the test.
- OverdriveOstrich.ResolveContacts uses the full Origin.X ordering and checks Health and Dying before iterating weapons. Its carry follows that loop. Compare those three boundaries separately with identical fractional positions and overlapping projectiles. A second engine collision pass or an earlier player update can change the result. See the receiver tail and submission in x2-shared-08e9e9.
