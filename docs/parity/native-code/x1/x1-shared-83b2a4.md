# X1 — Armored Armadillo, admission, map request and odd-tick HP fill

X1 USA v1.0, $83:B2A4 at headerless file offset $01B2A4. The first accepted visit spends one delay count immediately. Activation on visit 60 issues four rock bursts and runs stage program zero. The two original placements reach the same relative positions and states through visit 480 with identical inputs. On a first odd tick, filling starts at visit 213 and the first combat action is selected at 285. This connects admission and the missing HP update to the intervening script and terrain logic in x1-service-83b9c8.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| D = regular actor, $0E68 in the probe | +$01 | 1 | Primary state. | `83:B144`, `83:B17F` |
| D = regular actor, $0E68 in the probe | +$02 | 1 | Delay latch then entrance offset. | `83:B151`, `83:B15F`, `83:B1A0`, `83:B1FC`, `83:B2BA` |
| D = regular actor, $0E68 in the probe | +$05 | 2 | Integer X. | `83:B1AE`, `83:B1BA`, `83:B1D2` |
| D = regular actor, $0E68 in the probe | +$08 | 2 | Integer Y. | `83:B1A9`, `83:B1C6` |
| D = regular actor, $0E68 in the probe | +$0F | 1 | Script control. High bit gates filling. | `83:B294` |
| D = regular actor, $0E68 in the probe | +$11 | 1 | Base attributes. | `83:B192` |
| D = regular actor, $0E68 in the probe | +$1E | 1 | Gravity. | `83:B1E7` |
| D = regular actor, $0E68 in the probe | +$20 | 2 | Contact and terrain descriptor. | `83:B1E1` |
| D = regular actor, $0E68 in the probe | +$26 | 1 | Contact damage. | `83:B1F3` |
| D = regular actor, $0E68 in the probe | +$27 | 1 | HP and pending flag. | `83:B2AA`, `83:B2AE`, `83:B2B0` |
| D = regular actor, $0E68 in the probe | +$2F | 1 | Terrain flag. | `83:B1EB` |
| D = regular actor, $0E68 in the probe | +$33 | 1 | Armor-loss flag. | `83:B198` |
| D = regular actor, $0E68 in the probe | +$34 | 1 | Delay then ready count. | `83:B167`, `83:B17A`, `83:B2BE` |
| D = regular actor, $0E68 in the probe | +$35 | 1 | Saved attribute mask. | `83:B196` |
| D = regular actor, $0E68 in the probe | +$37 | 1 | Protection flags. | `83:B19A` |
| D = regular actor, $0E68 in the probe | +$38 | 1 | Immunity count. | `83:B19C` |
| D = regular actor, $0E68 in the probe | +$3C | 1 | Push visits. | `83:B19E` |
| Low WRAM | $0000 | 2 | Burst X. | `83:B1B4`, `83:B1C0`, `83:B1D8` |
| Low WRAM | $0002 | 2 | Burst Y. | `83:B1AB`, `83:B1CC` |
| Low WRAM | $0B9C | 1 | Gameplay count, only bit zero used. | `83:B29D` |
| Low WRAM | $1F26 | 1 | Optional command gate. | `83:B16F` |
| DBR $86 | $C945 | 10 | Two centered boxes with half sizes 15 and 13. The terrain half also ends in five. | `83:B1DE`, `83:B1E1` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `83:B156` | `D3 AA 84` | encoded | `84:AAD3` | `83:B155` | Detect stage bit $40 below stage nine. A prior clear increments $1F23 and returns Z clear. |
| `83:B15C` | `98 83 82` | encoded | `82:8398` | `83:B15B` | Discard the regular actor. |
| `83:B162` | `E6 9F 84` | encoded | `84:9FE6` | `83:B161` | Select player action $1E. |
| `83:B16C` | `33 A3 84` | encoded | `84:A333` | `83:B16B` | Start vertical camera request with the same duration. |
| `83:B177` | `A2 87 80` | encoded | `80:87A2` | `83:B176` | Enqueue a control command only. |
| `83:B180` | `7D 82 82` | encoded | `82:827D` | `83:B17F` | Regular initialization sets primary two, resource fields and zero motion. |
| `83:B189` | `11 80 82` | encoded | `82:8011` | `83:B188` | Use the zero-offset setup of the palette request service. |
| `83:B1A5` | `C8 B9` | `83` | `83:B9C8` | `83:B1A4` | Select ball group $63 and selector zero. |
| `83:B1B8` | `38 BB` | `83` | `83:BB38` | `83:B1B7` | Rock burst at (-8,0). |
| `83:B1C4` | `38 BB` | `83` | `83:BB38` | `83:B1C3` | Rock burst at (+8,0). |
| `83:B1D0` | `38 BB` | `83` | `83:BB38` | `83:B1CF` | Rock burst at (+8,+8). |
| `83:B1DC` | `38 BB` | `83` | `83:BB38` | `83:B1DB` | Rock burst at (-8,+8). |
| `83:B1F8` | `00 80 84` | encoded | `84:8000` | `83:B1F7` | Execute stage-local map program zero at its encoded origin. |
| `83:B202` | `B4 80 82` | encoded | `82:80B4` | `83:B201` | Finish through the shared camera-relative presentation service. |
| `83:B299` | `EA 8E 84` | encoded | `84:8EEA` | `83:B298` | Advance once, then return without filling. |
| `83:B2A7` | `CD 88 80` | encoded | `80:88CD` | `83:B2A6` | Queue command $0C with zero lateral parameter. |
| `83:B2C3` | `C8 B9` | `83` | `83:B9C8` | `83:B2C2` | Restore idle via request zero. |
| `83:B149` | `51 B1` | `83` | `83:B151` | `83:B146` | Offset $00. Admission and delay. |
| `83:B14B` | `FC B1` | `83` | `83:B1FC` | `83:B146` | Offset $02. Entrance. |
| `83:B14D` | `E8 B2` | `83` | `83:B2E8` | `83:B146` | Offset $04. Active. |
| `83:B14F` | `08 B9` | `83` | `83:B908` | `83:B146` | Offset $06. Defeat. |
| `83:B205` | `0F B2` | `83` | `83:B20F` | `83:B1FE` | Offset $00. Drop. |
| `83:B207` | `3D B2` | `83` | `83:B23D` | `83:B1FE` | Offset $02. Rebound. |
| `83:B209` | `77 B2` | `83` | `83:B277` | `83:B1FE` | Offset $04. Settle. |
| `83:B20B` | `94 B2` | `83` | `83:B294` | `83:B1FE` | Offset $06. Fill. |
| `83:B20D` | `C6 B2` | `83` | `83:B2C6` | `83:B1FE` | Offset $08. Ready. |
| `83:B1DF` | `45 C9` | `86` | `86:C945` | `83:B1DE` | Round descriptor. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 83:B144

Stage 03 record $85:8D95 and stage $0B record $85:A2F3 both use selector $14. The $80:F91B word leads to $80:FA2B. D selects a regular actor, DBR $86, M8/X8, binary mode.

```asm
; Source    M   X   Instruction       Interpretation
83:B144   8   8   LDX $01           ; Even primary state.
83:B146   8   8   JMP ($B149,X)     ; State zero checks admission. State two handles the remaining entrance sequence.
```

### 83:B151

One-time gate on the secondary byte.

```asm
; Source    M   X   Instruction       Interpretation
83:B151   8   8   LDA $02
83:B153   8   8   BNE $83:B17A      ; Subsequent visits bypass admission.
83:B155   8   8   JSL $84AAD3       ; Detect stage bit $40 below stage nine. A prior clear increments $1F23 and returns Z clear.
83:B159   8   8   BEQ $83:B15F      ; Admit on Z set, including the fortress rematch.
83:B15B   8   8   JML $828398       ; Discard the regular actor.
```

### 83:B15F

Lock player, start shake and count from sixty.

```asm
; Source    M   X   Instruction       Interpretation
83:B15F   8   8   INC $02           ; The secondary byte is a latch during this delay.
83:B161   8   8   JSL $849FE6       ; Select player action $1E.
83:B165   8   8   LDA #$3C
83:B167   8   8   STA $34           ; Set the delay.
83:B169   8   8   LDA #$3C
83:B16B   8   8   JSL $84A333       ; Start vertical camera request with the same duration.
83:B16F   8   8   LDA $1F26
83:B172   8   8   BEQ $83:B17A      ; Zero skips the optional command.
83:B174   8   8   LDA #$2E
83:B176   8   8   JSL $8087A2       ; Enqueue a control command only.
83:B17A   8   8   DEC $34           ; First execution leaves 59.
83:B17C   8   8   BEQ $83:B17F      ; Zero proceeds without waiting another visit.
83:B17E   8   8   RTL
```

### 83:B17F

Initialize the actor and choose ball mode.

```asm
; Source    M   X   Instruction       Interpretation
83:B17F   8   8   JSL $82827D       ; Regular initialization sets primary two, resource fields and zero motion.
83:B183   8   8   REP #$10          ; Keep X16 through this activation. The helper at $83:B9C8 saves and restores status.
83:B185   8  16   LDY #$01F0        ; Byte offset into the transfer request directory.
83:B188   8  16   JSL $828011       ; Use the zero-offset setup of the palette request service.
83:B18C   8  16   LDA $7F835D       ; Attributes for resource $5D.
83:B190   8  16   AND #$FE          ; Clear the body-mode bit.
83:B192   8  16   STA $11
83:B194   8  16   AND #$0E
83:B196   8  16   STA $35           ; Save bits one to three for the combat update.
83:B198   8  16   STZ $33           ; Armor initially present.
83:B19A   8  16   STZ $37           ; Clear protection.
83:B19C   8  16   STZ $38           ; Clear immunity.
83:B19E   8  16   STZ $3C           ; Clear push count.
83:B1A0   8  16   STZ $02           ; Select initial drop on the following visit.
83:B1A2   8  16   LDA #$0B
83:B1A4   8  16   JSR $B9C8         ; Select ball group $63 and selector zero.
```

### 83:B1A7

Rock bursts at four integer offsets. Each request preserves M16/X16. A full effect pool shortens an individual burst.

```asm
; Source    M   X   Instruction       Interpretation
83:B1A7   8  16   REP #$20
83:B1A9  16  16   LDA $08
83:B1AB  16  16   STA $0002         ; Start with the current Y.
83:B1AE  16  16   LDA $05
83:B1B0  16  16   SEC
83:B1B1  16  16   SBC #$0008
83:B1B4  16  16   STA $0000
83:B1B7  16  16   JSR $BB38         ; Rock burst at (-8,0).
83:B1BA  16  16   LDA $05
83:B1BC  16  16   CLC
83:B1BD  16  16   ADC #$0008
83:B1C0  16  16   STA $0000
83:B1C3  16  16   JSR $BB38         ; Rock burst at (+8,0).
83:B1C6  16  16   LDA $08
83:B1C8  16  16   CLC
83:B1C9  16  16   ADC #$0008
83:B1CC  16  16   STA $0002
83:B1CF  16  16   JSR $BB38         ; Rock burst at (+8,+8).
83:B1D2  16  16   LDA $05
83:B1D4  16  16   SEC
83:B1D5  16  16   SBC #$0008
83:B1D8  16  16   STA $0000
83:B1DB  16  16   JSR $BB38         ; Rock burst at (-8,+8).
83:B1DE  16  16   LDA #$C945        ; Round contact and terrain descriptor at $86:C945.
83:B1E1  16  16   STA $20
83:B1E3  16  16   SEP #$20
83:B1E5   8  16   LDA #$40
83:B1E7   8  16   STA $1E           ; Gravity 64 subpixels per visit squared.
83:B1E9   8  16   LDA #$FF
83:B1EB   8  16   STA $2F           ; Set the terrain flag byte.
83:B1ED   8  16   LDA #$04
83:B1EF   8  16   STA $12
83:B1F1   8  16   LDA #$06
83:B1F3   8  16   STA $26           ; Contact damage six.
83:B1F5   8  16   LDA #$00
83:B1F7   8  16   JSL $848000       ; Execute stage-local map program zero at its encoded origin.
83:B1FB   8  16   RTL               ; Return M8/X16 to the short bridge.
```

### 83:B1FC

Subsequent entrance visits. The phase bodies are in x1-service-83b9c8 and x1-armored-armadillo.

```asm
; Source    M   X   Instruction       Interpretation
83:B1FC   8   8   LDX $02
83:B1FE   8   8   JSR ($B205,X)     ; Call the current phase by byte offset.
83:B201   8   8   JML $8280B4       ; Finish through the shared camera-relative presentation service.
```

### 83:B294

Fill entry from the phase table. Test the script marker before advancing.

```asm
; Source    M   X   Instruction       Interpretation
83:B294   8   8   LDA $0F
83:B296   8   8   BMI $83:B29D      ; Only a marker already set at entry permits the parity test.
83:B298   8   8   JSL $848EEA       ; Advance once, then return without filling.
83:B29C   8   8   RTS
```

### 83:B29D

Fill the low seven bits. The high bit indicates pending health processing.

```asm
; Source    M   X   Instruction       Interpretation
83:B29D   8   8   LDA $0B9C         ; Current gameplay count.
83:B2A0   8   8   AND #$01
83:B2A2   8   8   BEQ $83:B2C5      ; Even values do nothing.
83:B2A4   8   8   LDA #$0C
83:B2A6   8   8   JSL $8088CD       ; Queue command $0C with zero lateral parameter.
83:B2AA   8   8   INC $27           ; Increment the full HP byte.
83:B2AC   8   8   LDA #$80
83:B2AE   8   8   ORA $27
83:B2B0   8   8   STA $27           ; Reassert its high bit.
83:B2B2   8   8   AND #$7F
83:B2B4   8   8   CMP #$20          ; Compare the low seven bits with 32.
83:B2B6   8   8   BCC $83:B2C5      ; Below target leaves the current phase.
83:B2B8   8   8   LDA #$08
83:B2BA   8   8   STA $02           ; Select the final entrance step.
83:B2BC   8   8   LDA #$0A
83:B2BE   8   8   STA $34           ; Ten visits until combat selection.
83:B2C0   8   8   LDA #$00
83:B2C2   8   8   JSR $B9C8         ; Restore idle via request zero.
83:B2C5   8   8   RTS
```

## Sources

- `docs/parity/native-code/x1/x1-armored-armadillo.md`
- `docs/parity/native-code/x1/x1-service-83b9c8.md`
- `docs/parity/native-code/x1/x1-shared-83b3c7.md`
- `docs/parity/native-code/x1/x1-boss-victory.md`
- `docs/parity/native-code/x1/x1-pool-f3cf-22.md`
- `docs/parity/native-code/x1/x1-service-848000.md`
- `docs/parity/native-code/x1/x1-shared-8088a2.md`
- `XSharp.Bosses.X1/Controllers/ArmoredArmadilloControl.cs`
- `XSharp.Bosses.X1/Armadillo.cs`
- `XSharp.Bosses.X1/ArmadilloShot.cs`
- `XSharp.Tests/X1ArmoredArmadilloControlTests.cs`
- `tools/parity/native_layouts.py`
- `tools/parity/native_placements.py`
- `tools/parity/test_x1_armadillo.py`

## Open questions

- Regression case. From (5328,2568) and (464,520), first floor contact is visit 95. The next floor is at 127 and fill setup at 152 publishes the actor address in $1F0E. The pose reaches its sign marker at 212. With visit one odd, HP rises on odd visits 213 through 275, then ten ready visits select combat. Reversing the parity yields 214 through 276 and selects combat at 286.
- ArmoredArmadilloControl.EnterRoom spends the admission tick and tests odd ticks after pose age 60. Armadillo.OnThink uses FrameCounter parity for this input. The stage fixtures have only 32 rebound updates, so they never reach the delayed selector change discussed in x1-service-83b9c8. The recorded equality between stages does not test a longer descent.
- The camera stays at a fixed origin. The fixture suppresses player contact, sets no optional control request, starts with free effect slots and retains all allocations. The four bursts consume 36 draws on visit 60. Four foreground bytes are written by the map service in the stage 03 test. Camera delivery, audio and effect updates are separate.
