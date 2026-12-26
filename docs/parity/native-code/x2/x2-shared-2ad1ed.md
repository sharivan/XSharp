# X2 — Sigma Virus activation ramp, receiver release and first action

Entry `$2A:D1ED` at file offset `$1551ED` in the unheadered image. The active-mode dispatcher at $2A:D1C7 selects this routine when +$02 is zero, then selects $D242 when +$02 is two. D is the $5E actor, DBR=$06, A8 and X8 with binary arithmetic. The indirect jump reads a word in bank $2A at byte offset +$03. The first step adds three modulo 128 to +$3D while the scale low byte rises to 136. Step two advances by three until the byte reaches or exceeds 128, then writes zero, enables $089D and arms a fresh 126-visit wait. Its expiration requests player control, reopens damage and selects the next action. Each RTS resumes at $D1CA. The follow-up calls include $DB72 before $DC56, so each latch has an effect during the same actor visit.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor at D | +$02 | 1 | Action byte offset for $D1DD. | `2A:D23B`, `2A:D23D`, `2A:D24A`, `2A:D259` |
| Actor at D | +$03 | 1 | Secondary offset 0, 2 or 4. | `2A:D1ED`, `2A:D20B`, `2A:D20D`, `2A:D227`, `2A:D229`, `2A:D23F`, `2A:D24C`, `2A:D25B` |
| Actor at D | +$27 | 1 | Raw HP at the next-action branch. | `2A:D242` |
| Actor at D | +$39 | 1 | Release delay, separately reloaded after rotation. | `2A:D22D`, `2A:D230` |
| Actor at D | +$3D | 1 | Angle byte, wraps by masking in step zero and clears on threshold in step two. | `2A:D1F9`, `2A:D1FF`, `2A:D216`, `2A:D21A`, `2A:D220` |
| Low WRAM | $0880 | 1 | Scale low byte. | `2A:D202`, `2A:D211` |
| Low WRAM | $0895 | 1 | A zero permits $DC5B on the caller tail. | `2A:D238` |
| Low WRAM | $089E | 1 | Enable $DB72 modulo-64 clock. | `2A:D224` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `2A:D1F2` | `F8 D1` | `2A` | `2A:D1F8` | `2A:D1EF` | Scale and angle |
| `2A:D1F4` | `15 D2` | `2A` | `2A:D215` | `2A:D1EF` | Angle completion |
| `2A:D1F6` | `30 D2` | `2A` | `2A:D230` | `2A:D1EF` | Second delay |
| `2A:D235` | `02 DD 08` | encoded | `08:DD02` | `2A:D234` | Post player action $80 and clear the lock bits. |
| `2A:D250` | `42 CB 08` | encoded | `08:CB42` | `2A:D24F` | Advance the shared generator at $09D6 once. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:DB23` | `035B23` | `2A:D256` | 4 | 1 | 1 | 4 | Four byte offsets selected by the two low bits of the draw. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 2A:D1ED

Dispatch the three startup steps

```asm
; Source    M   X   Instruction       Interpretation
2A:D1ED   8   8   LDX $03           ; Use the raw even byte offset in X.
2A:D1EF   8   8   JMP ($D1F2,X)     ; Jump within bank $2A through the three-word table. The parent's JSR supplies the return.
```

### 2A:D1F8

Rotate modulo 128 while increasing scale

```asm
; Source    M   X   Instruction       Interpretation
2A:D1F8   8   8   CLC               ; Exclude incoming carry from the angle.
2A:D1F9   8   8   LDA $3D           ; Read the current angle byte.
2A:D1FB   8   8   ADC #$03          ; Add three.
2A:D1FD   8   8   AND #$7F          ; Wrap to seven bits.
2A:D1FF   8   8   STA $3D           ; Publish it before testing scale.
2A:D201   8   8   CLC               ; Restart carry for the scale.
2A:D202   8   8   LDA $0880         ; Read the low scale byte.
2A:D205   8   8   ADC #$01          ; Add one in eight bits.
2A:D207   8   8   CMP #$88          ; Compare the byte result with 136.
2A:D209   8   8   BCC $2A:D211      ; Unsigned lower values go straight to the write.
2A:D20B   8   8   INC $03           ; Begin selecting the next step.
2A:D20D   8   8   INC $03           ; Finish at offset two.
2A:D20F   8   8   LDA #$88          ; Use 136 on the transition visit.
2A:D211   8   8   STA $0880         ; Leave the adjacent high byte untouched.
2A:D214   8   8   RTS               ; Return with N/Z from the selected byte path.
```

### 2A:D215

Finish one rotation and arm the release timer

```asm
; Source    M   X   Instruction       Interpretation
2A:D215   8   8   CLC               ; Clear carry.
2A:D216   8   8   LDA $3D           ; Read the current angle.
2A:D218   8   8   ADC #$03          ; Add three without masking to seven bits.
2A:D21A   8   8   STA $3D           ; Temporarily expose the unmasked byte.
2A:D21C   8   8   CMP #$80          ; Test whether bit seven is now set.
2A:D21E   8   8   BCC $2A:D22F      ; Keep the result below 128.
2A:D220   8   8   STZ $3D           ; Clear at or above the limit, discarding excess.
2A:D222   8   8   LDA #$01          ; Prepare the clock enable.
2A:D224   8   8   STA $089E         ; Allow $DB72 to increment $089D this visit.
2A:D227   8   8   INC $03           ; Advance one.
2A:D229   8   8   INC $03           ; Finish at offset four.
2A:D22B   8   8   LDA #$7E          ; Load the second count of 126.
2A:D22D   8   8   STA $39           ; Arm without decrementing yet.
2A:D22F   8   8   RTS               ; Return to the active tail.
```

### 2A:D230

Allow a receiver check before the next player scan

```asm
; Source    M   X   Instruction       Interpretation
2A:D230   8   8   DEC $39           ; Consume one visit.
2A:D232   8   8   BNE $2A:D241      ; Continue waiting unless the byte becomes zero.
2A:D234   8   8   JSL $08DD02       ; Post player action $80 and clear the lock bits.
2A:D238   8   8   STZ $0895         ; Remove the receiver inhibit before $D1D6.
2A:D23B   8   8   INC $02           ; Advance the main action.
2A:D23D   8   8   INC $02           ; Select offset two for the following dispatch.
2A:D23F   8   8   STZ $03           ; Initialize its substep to zero.
2A:D241   8   8   RTS               ; Resume the remainder of this active scan.
```

### 2A:D242

Prefer action four at or above 16

```asm
; Source    M   X   Instruction       Interpretation
2A:D242   8   8   LDA $27           ; Read the full HP byte.
2A:D244   8   8   CMP #$10          ; Compare to 16 without a sign mask.
2A:D246   8   8   BCC $2A:D24F      ; Unsigned less enters the random branch.
2A:D248   8   8   LDA #$04          ; Choose action offset four.
2A:D24A   8   8   STA $02           ; Store the action.
2A:D24C   8   8   STZ $03           ; Reset the substep.
2A:D24E   8   8   RTS               ; Return without touching the RNG.
```

### 2A:D24F

One draw for the two low-HP choices

```asm
; Source    M   X   Instruction       Interpretation
2A:D24F   8   8   JSL $08CB42       ; Advance the shared generator at $09D6 once.
2A:D253   8   8   AND #$03          ; Use two result bits.
2A:D255   8   8   TAX               ; Index four bytes in DBR.
2A:D256   8   8   LDA $DB23,X       ; Read action 6 or 8.
2A:D259   8   8   STA $02           ; Install the selected action.
2A:D25B   8   8   STZ $03           ; Reset the substep.
2A:D25D   8   8   RTS               ; Return with N/Z from the selected byte.
```

## Sources

- `docs/bosses/X2.md`
- `XSharp.Bosses.X2/Module.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/Sigma/SigmaVirus.cs`
- `tools/parity/test_x2_room_effects.py`
- `docs/parity/native-code/x2/x2-shared-2ad674.md`
- `docs/parity/native-code/x2/x2-shared-2ada71.md`
- `docs/parity/native-code/x2/x2-shared-2add04.md`
- `docs/parity/native-code/x2/x2-shared-2adcb8.md`
- `tools/parity/test_x2_bank2a_sigma.py`

## Open questions

- With the player scan running from the normal replacement in virus_opening, visit 186 enters mode two. The scale is 1..136 on 187..322. The angle ends that interval at 24. It then takes 35 more visits to reach 129 and clear. On 357, $089E enables the modulo-64 increment of $089D, which ends the scan at one. The timer reaches zero on 483. $08:DD02 first queues $80 in $0A7B and clears the player lock fields. $0895 then becomes zero and $DC5B runs immediately. The player consumes the command on 484, by which time $089D wraps to zero and HP 64 selects action four. The held-step control in test_x2_room_effects reaches the same receiver release 56 visits earlier.
- At $D242 the compare uses the raw health field. Values 16, 17 and even synthetic $81 select four without drawing. One or 15 calls $08:CB42 once. Seeds 0..3 produce indices 0..3, selecting 6,6,6,8 from $06:DB23. The direct control exercises a possible low-life return without assuming the opening can normally lose HP before its release. Both paths reset +$03.
- SigmaVirus has no equivalent activation in this checkout. For a future controller compare the angle at the scale plateau, the enabled counter on that same update and the first actual damage call. The checks use seeded coprocessor outputs, a fixed camera and no external player attacks during the ramp. Combat distributions, displayed scale and natural hit timing remain open.
