# X2 — Overdrive Ostrich runner projection, crossing and three submissions

Entry `$08:F152` at file offset `$047152` in the unheadered image. X2 USA. D selects type 3 ID $35 and DBR=$06. Decimal clear. For role 4, $08:E6FE selects the word at $08:E706. The role sets up and decrements its delay on the same visit. The opening reaches Run immediately, then advances on t1. A returning runner reaches Run on t119 and first advances on t120. With camera (6048,792), player X=6184 and opening X=5920, the first displayed X is 6058. The strict crossing at camera left +184 rejects X=6232 on t88 and accepts X=6234 on t89. The runner requests role 2, submits its final pose on the crossing and twice more, and retires at t92. The ascending actor pass can run the new child on t89.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 ID $35 at D | +$01 | 1 | Role 4 step displacement. | `08:F152`, `08:F162`, `08:F1F6`, `08:F2A0` |
| Type 3 ID $35 at D | +$05 | 2 | Departing, projected and post-motion integer X. | `08:F19F`, `08:F245`, `08:F263`, `08:F289` |
| Type 3 ID $35 at D | +$08 | 2 | Runner integer Y. | `08:F1B7`, `08:F28E` |
| Type 3 ID $35 at D | +$10 | 1 | Resource key. Word BIT reads bit 6 of the adjacent flags. | `08:F17F`, `08:F1DA` |
| Type 3 ID $35 at D | +$11 | 1 | Attributes and direction. | `08:F16A`, `08:F177`, `08:F19A`, `08:F1A6`, `08:F282` |
| Type 3 ID $35 at D | +$16 | 1 | Animation group. | `08:F1BD` |
| Type 3 ID $35 at D | +$1A | 2 | Signed 8.8 horizontal rate. | `08:F18E`, `08:F1A8`, `08:F1AE`, `08:F1FF`, `08:F209`, `08:F293` |
| Type 3 ID $35 at D | +$31 | 2 | Frame directory near address. | `08:F195` |
| Type 3 ID $35 at D | +$33 | 1 | Nonzero opening, zero return. | `08:F1C9`, `08:F257` |
| Type 3 ID $35 at D | +$34 | 1 | Initial delay and later the trailing submission count. | `08:F1C7`, `08:F1CF`, `08:F1D1`, `08:F29C`, `08:F2AE` |
| New slot at X | +$00 | 1 | Activation. | `08:F275` |
| New slot at X | +$0A | 2 | ID $35 and role 2. | `08:F27A`, `08:F27F` |
| New slot at X | +$1A | 2 | Transferred horizontal speed. | `08:F295` |
| Low WRAM | $09DD | 2 | Player X at setup. | `08:F19C` |
| Low WRAM | $1E5D | 2 | Camera left. | `08:F1D7`, `08:F1E5`, `08:F21D`, `08:F22A`, `08:F242`, `08:F247`, `08:F25D` |
| Low WRAM | $1E60 | 2 | Camera top. | `08:F1B0` |
| Low WRAM | $0000 | 4 | Two scratch words for the projection. | `08:F22D`, `08:F231`, `08:F235`, `08:F238`, `08:F23E` |
| Long WRAM | $7F:CD97 | 3 | Travelling X as fractional byte then integer word. | `08:F1E1`, `08:F1F0`, `08:F1FB`, `08:F201`, `08:F20E`, `08:F212`, `08:F221`, `08:F225` |
| Long WRAM | $7F:CD9A | 2 | Previous camera left. | `08:F1E8`, `08:F218`, `08:F24A` |
| Long WRAM | $7F:824F | 1 | Live tile byte. | `08:F164` |
| Long WRAM | $7F:834F | 1 | Live attribute byte. | `08:F16E` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:F158` | `60 F1` | `08` | `08:F160` | `08:F154` | Setup step for role 4. |
| `08:F15A` | `D1 F1` | `08` | `08:F1D1` | `08:F154` | Delay step for role 4. |
| `08:F15C` | `F9 F1` | `08` | `08:F1F9` | `08:F154` | Run step for role 4. |
| `08:F15E` | `AE F2` | `08` | `08:F2AE` | `08:F154` | Retirement step for role 4. |
| `08:F193` | `68 A5` | `05` | `05:A568` | `08:F192` | Bank $05 frame directory loaded into +$31. |
| `08:F1C2` | `90 C6 08` | encoded | `08:C690` | `08:F1C1` | Select script 4, initial frame 21 with duration 4. |
| `08:F251` | `38 F5` | `08` | `08:F538` | `08:F250` | Request dust only when the global logic counter is a multiple of four. |
| `08:F254` | `AF D9 00` | encoded | `00:D9AF` | `08:F253` | Ordinary X integration adds another ±8 pixels before the crossing test. |
| `08:F26C` | `25 F6 08` | encoded | `08:F625` | `08:F26B` | Carry stays set before the rightward crossing or through equality going left. |
| `08:F272` | `E5 DA 00` | encoded | `00:DAE5` | `08:F271` | Obtain M8 X16. The caller consumes X on both allocator exits. |
| `08:F2A3` | `C9 F6` | `08` | `08:F6C9` | `08:F2A2` | Advance the current animation script. |
| `08:F2A6` | `B8 C9 08` | encoded | `08:C9B8` | `08:F2A5` | Apply any dirty frame upload through the bank $05 directory. |
| `08:F2AA` | `59 D8 00` | encoded | `00:D859` | `08:F2A9` | Test the screen window and submit the actor. |
| `08:F2B3` | `5C DB 00` | encoded | `00:DB5C` | `08:F2B2` | Release only this role at zero. |
| `08:F2B8` | `59 D8 00` | encoded | `00:D859` | `08:F2B7` | Repeat the window test without advancing animation or motion. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:F152

Role 4 local dispatch

```asm
; Source    M   X   Instruction       Interpretation
08:F152   8   8   LDX $01           ; Steps are already even byte offsets.
08:F154   8   8   JSR ($F158,X)     ; Invoke setup, delay, running or retirement.
08:F157   8   8   RTS               ; Return to $08:E701.
```

### 08:F160

Load the runner and choose direction

```asm
; Source    M   X   Instruction       Interpretation
08:F160   8   8   LDA #$02
08:F162   8   8   STA $01           ; Enter delay.
08:F164   8   8   LDA $7F824F       ; Obtain resource tile and attribute bytes for key $4F.
08:F168   8   8   STA $18
08:F16A   8   8   LDA $11
08:F16C   8   8   AND #$C0
08:F16E   8   8   ORA $7F834F       ; Combine the high incoming flags and live resource attributes.
08:F172   8   8   AND #$CF
08:F174   8   8   CLC
08:F175   8   8   ADC #$04
08:F177   8   8   STA $11           ; Save the adjusted flags.
08:F179   8   8   LDA #$04
08:F17B   8   8   STA $12
08:F17D   8   8   LDA #$4F
08:F17F   8   8   STA $10           ; Install resource key $4F.
08:F181   8   8   LDA #$04
08:F183   8   8   STA $26           ; Set the two local control bytes to 4.
08:F185   8   8   STA $27
08:F187   8   8   STZ $30
08:F189   8   8   REP #$20
08:F18B  16   8   LDA #$F800
08:F18E  16   8   STA $1A           ; Default to signed speed −$0800.
08:F190  16   8   STZ $1C           ; No vertical speed.
08:F192  16   8   LDA #$A568        ; Bank $05 frame directory consumed through +$31 by $08:C9B8.
08:F195  16   8   STA $31
08:F197  16   8   LDA #$0040
08:F19A  16   8   TRB $11           ; Clear facing bit 6.
08:F19C  16   8   LDA $09DD
08:F19F  16   8   CMP $05           ; N from player X minus departing X chooses the side.
08:F1A1  16   8   BMI $08:F1B0      ; A negative difference leaves the default left motion.
08:F1A3  16   8   LDA #$0040
08:F1A6  16   8   TSB $11           ; Equality and a positive difference face right.
08:F1A8  16   8   LDA $1A
08:F1AA  16   8   EOR #$FFFF
08:F1AD  16   8   INC A
08:F1AE  16   8   STA $1A           ; Negate the speed to +$0800.
08:F1B0  16   8   LDA $1E60
08:F1B3  16   8   CLC
08:F1B4  16   8   ADC #$0086
08:F1B7  16   8   STA $08           ; Integer Y follows camera top plus 134 at setup.
08:F1B9  16   8   SEP #$20
08:F1BB   8   8   LDA #$4B
08:F1BD   8   8   STA $16           ; Use animation group $4B.
08:F1BF   8   8   LDA #$04
08:F1C1   8   8   JSL $08C690       ; Select script 4, initial frame 21 with duration 4.
08:F1C5   8   8   LDA #$01
08:F1C7   8   8   STA $34           ; Default delay 1.
08:F1C9   8   8   LDA $33
08:F1CB   8   8   BNE $08:F1D1      ; Nonzero opening flag skips the long delay.
08:F1CD   8   8   LDA #$78
08:F1CF   8   8   STA $34           ; A return requests 120 visits including this one.
```

### 08:F1D1

Decrement immediately and establish the travelling coordinate

```asm
; Source    M   X   Instruction       Interpretation
08:F1D1   8   8   DEC $34           ; Consume one delay visit before testing.
08:F1D3   8   8   BNE $08:F1F8      ; Nonzero exits without a motion or submission.
08:F1D5   8   8   REP #$20
08:F1D7  16   8   LDA $1E5D
08:F1DA  16   8   BIT $10           ; Word BIT maps facing to V.
08:F1DC  16   8   BVS $08:F1E1      ; Right starts at camera left.
08:F1DE  16   8   ADC #$0400        ; Left starts 1024 pixels farther right. ADC relies on clear carry at the normal delayed dispatch.
08:F1E1  16   8   STA $7FCD98       ; Save the integer track.
08:F1E5  16   8   LDA $1E5D
08:F1E8  16   8   STA $7FCD9A       ; Remember camera left for the next correction.
08:F1EC  16   8   SEP #$20
08:F1EE   8   8   LDA #$00
08:F1F0   8   8   STA $7FCD97       ; Clear the subpixel.
08:F1F4   8   8   LDA #$04
08:F1F6   8   8   STA $01           ; Arm Run without advancing X.
08:F1F8   8   8   RTS               ; Return to $08:F157.
```

### 08:F1F9

Move the track, project, then move the sprite

```asm
; Source    M   X   Instruction       Interpretation
08:F1F9   8   8   REP #$20
08:F1FB  16   8   LDA $7FCD97       ; Load the fractional byte and low pixel byte.
08:F1FF  16   8   ADC $1A           ; Add the signed horizontal rate. Normal dispatch ASL of ID $35 at $00:D223 supplies C=0.
08:F201  16   8   STA $7FCD97
08:F205  16   8   SEP #$20
08:F207   8   8   LDA #$00
08:F209   8   8   BIT $1B           ; Sign test preserves the carry from that addition.
08:F20B   8   8   BPL $08:F20E
08:F20D   8   8   DEC A             ; Use $FF for the negative extension.
08:F20E   8   8   ADC $7FCD99       ; Propagate carry into the high coordinate byte.
08:F212   8   8   STA $7FCD99
08:F216   8   8   REP #$20
08:F218  16   8   LDA $7FCD9A
08:F21C  16   8   SEC
08:F21D  16   8   SBC $1E5D         ; Compute previous camera minus current camera.
08:F220  16   8   CLC
08:F221  16   8   ADC $7FCD98       ; Add the integer track.
08:F225  16   8   STA $7FCD98       ; Store it before the relative projection.
08:F229  16   8   SEC
08:F22A  16   8   SBC $1E5D         ; Make the 16-bit coordinate relative to camera left.
08:F22D  16   8   STA $0000
08:F230  16   8   LSR A
08:F231  16   8   TSB $0000         ; OR its first logical shift back into scratch to retain sign information.
08:F234  16   8   LSR A
08:F235  16   8   STA $0002         ; Store the twice-shifted low part.
08:F238  16   8   LDA $0000
08:F23B  16   8   AND #$C000        ; Retain bits 14 and 15 of the combined value.
08:F23E  16   8   ORA $0002
08:F241  16   8   CLC
08:F242  16   8   ADC $1E5D         ; Return to world coordinates.
08:F245  16   8   STA $05           ; This X is also the potential dust origin.
08:F247  16   8   LDA $1E5D
08:F24A  16   8   STA $7FCD9A       ; Update the previous camera.
08:F24E  16   8   SEP #$20
08:F250   8   8   JSR $F538         ; Request dust only when the global logic counter is a multiple of four.
08:F253   8   8   JSL $00D9AF       ; Ordinary X integration adds another ±8 pixels before the crossing test.
08:F257   8   8   LDA $33
08:F259   8   8   BEQ $08:F26B      ; A returning runner compares against player X instead.
08:F25B   8   8   REP #$21          ; Widen A and clear carry together.
08:F25D  16   8   LDA $1E5D
08:F260  16   8   ADC #$00B8
08:F263  16   8   CMP $05           ; Compare camera left plus 184 against the post-motion X.
08:F265  16   8   SEP #$20
08:F267   8   8   BMI $08:F271      ; N set crosses. Equality stays in Run.
08:F269   8   8   BRA $08:F2A2      ; Submit the runner without creating a child.
```

### 08:F26B

Directional return crossing and common child request

```asm
; Source    M   X   Instruction       Interpretation
08:F26B   8   8   JSL $08F625       ; Carry stays set before the rightward crossing or through equality going left.
08:F26F   8   8   BCS $08:F2A2      ; With carry clear, accept rightward equality or a strictly lower X going left.
08:F271   8   8   JSL $00DAE5       ; Obtain M8 X16. The caller consumes X on both allocator exits.
```

### 08:F275

Pass the runner state to role 2

```asm
; Source    M   X   Instruction       Interpretation
08:F275   8  16   INC $0000,X       ; Activate at the returned slot unconditionally.
08:F278   8  16   LDA #$35
08:F27A   8  16   STA $000A,X       ; Reuse ID $35.
08:F27D   8  16   LDA #$02
08:F27F   8  16   STA $000B,X       ; Role 2 jumps and ultimately signals the primary.
08:F282   8  16   LDA $11
08:F284   8  16   STA $0011,X       ; Preserve flags.
08:F287   8  16   REP #$20
08:F289  16  16   LDA $05
08:F28B  16  16   STA $0005,X       ; Copy the post-step X.
08:F28E  16  16   LDA $08
08:F290  16  16   STA $0008,X       ; Copy integer Y.
08:F293  16  16   LDA $1A
08:F295  16  16   STA $001A,X       ; Pass horizontal speed, later cleared by role 2.
08:F298  16  16   SEP #$30          ; Restore M8 X8.
08:F29A   8   8   LDA #$03
08:F29C   8   8   STA $34           ; Three submissions remain including this visit.
08:F29E   8   8   LDA #$06
08:F2A0   8   8   STA $01           ; Enter the trailing phase.
```

### 08:F2A2

Submit the moving role

```asm
; Source    M   X   Instruction       Interpretation
08:F2A2   8   8   JSR $F6C9         ; Advance the current animation script.
08:F2A5   8   8   JSL $08C9B8       ; Apply any dirty frame upload through the bank $05 directory.
08:F2A9   8   8   JSL $00D859       ; Test the screen window and submit the actor.
08:F2AD   8   8   RTS               ; Return to the dispatcher.
```

### 08:F2AE

Retire on the third following turn

```asm
; Source    M   X   Instruction       Interpretation
08:F2AE   8   8   DEC $34           ; Decrement before testing.
08:F2B0   8   8   BNE $08:F2B7      ; Counts 2 and 1 resubmit the same pose.
08:F2B2   8   8   JSL $00DB5C       ; Release only this role at zero.
08:F2B6   8   8   RTS               ; No submission after removal.
```

### 08:F2B7

Hold the last frame

```asm
; Source    M   X   Instruction       Interpretation
08:F2B7   8   8   JSL $00D859       ; Repeat the window test without advancing animation or motion.
08:F2BB   8   8   RTS               ; Return to the dispatcher.
```

## Sources

- `docs/parity/native-code/x2/x2-overdrive-ostrich.md`
- `docs/parity/native-code/x2/x2-shared-08e9e9.md`
- `docs/parity/native-code/x2/x2-actor-tiranos.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-07.md`
- `docs/parity/native-code/x2/x2-service-00da22.md`
- `docs/bosses/review/X2-OverdriveOstrich.md`
- `XSharp.Bosses.X2/OverdriveOstrich.cs`
- `XSharp.Bosses.X2/Controllers/OverdriveOstrichControl.cs`
- `XSharp.Tests/X2OverdriveOstrichControlTests.cs`
- `docs/parity/native-code/x2/x2-shared-08ca5c.md`
- `docs/parity/native-code/x2/x2-pool-f653-24.md`
- `docs/parity/native-code/x2/x2-service-00d98d.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `XSharp.Bosses.X2/Controllers/OverdriveRunnerControl.cs`
- `XSharp.Tests/X2OverdriveRunnerControlTests.cs`
- `XSharp.Bosses.X2/OverdriveAtlas.cs`
- `tools/parity/test_x2_boss_victory.py`
- `tools/parity/test_x2_bank08_ostrich_runner.py`

## Open questions

- Let L be camera left and T the integer track. The 24-bit track adds its signed 8.8 velocity and the old camera minus L. Let u=(T−L) mod 65536. The projection adds ((u | (u >> 1)) & $C000) | (u >> 2) to L, then the normal X update adds another ±8. For ordinary signed camera distances this behaves like a signed shift. A directed +32 camera move on t1 and t2 gives X=6074,6076 and returning the camera on t3 gives 6062. Very large positive offsets with bit 14 set would preserve an extra high bit. Reachability there is unproven.
- OverdriveRunnerControl.Run tracks the common projection, horizontal step, dust phase and directional return crossing. The ROM requests dust on $09CC divisible by four, t4 through t88 in this fixture. OverdriveOstrich.OnThink displays Runner.Visible and does not directly draw the separate TrailVisible or use Runner.Dust. The ROM still submits the prior role for t89–91. Verify final OAM, effects and pixels independently.
- The allocator scans 15 words at $0040-byte intervals from $0D18. A directed capacity check reaches both edge slots and, with all 15 busy, X=$10D8 and Z clear. The caller still increments the next family’s first byte and copies the role there. Normal room occupancy at that boundary is unproven.
