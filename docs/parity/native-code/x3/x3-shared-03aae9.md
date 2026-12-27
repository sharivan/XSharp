# X3 — Intro actor $62, paired effects and release of the parent

$03:AAE9 (headerless file offset $01AAE9). Stage 00 placement 37 reaches mode two at D=$0CC8 through actor $62 and its $1C projectile. After overlap, the first effect alternates during a 120-visit delay and a text wait. A second effect approaches from the upper right. The owner waits 60 then 120, rises and leaves to the right with both effects attached. Losing visibility advances the parent and arms a separate 180-count delay before the ceiling request. This extends the collision and ceiling notes between their existing listings.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Fixed D=$0CC8 | +$02 | 1 | Even substate, shifted by two on transitions. | `03:AA02`, `03:AAF0`, `03:AB05`, `03:AB82`, `03:AB99`, `03:ABC5`, `03:ABE8`, `03:AC1A` |
| Fixed D=$0CC8 | +$05 | 2 | Owner X, compared by absolute address with D borrowed. | `03:AB66`, `03:ABFC` |
| Fixed D=$0CC8 | +$08 | 2 | Owner Y, tested before the final subtraction. | `03:ABDF`, `03:AC04` |
| Fixed D=$0CC8 | +$0E | 1 | Presentation result. A zero releases the parent. | `03:AC16` |
| Fixed D=$0CC8 | +$1A | 2 | X velocity in signed 8.8. | `03:ABB1` |
| Fixed D=$0CC8 | +$1C | 2 | Y velocity in signed 8.8. Positive rises. | `03:ABB6` |
| Fixed D=$0CC8 | +$1E | 2 | Parent address. The scenario uses $0D18. | `03:AC24`, `03:AC26`, `03:AC29` |
| Fixed D=$0CC8 | +$3C | 1 | Shared wait byte. The bridge consumes 120, 60 and 120 then writes 180. | `03:AAEC`, `03:AB88`, `03:AB90`, `03:ABAA`, `03:ABBE`, `03:AC22` |
| Fixed D=$0CC8 | +$3D | 1 | First latch cleared before the second long wait. | `03:AB9D` |
| Fixed D=$0CC8 | +$3E | 1 | Second latch cleared only at the exit. | `03:AC1E` |
| Fixed D=$0CC8 | +$3F | 2 | Earlier effect pointer used for blinking and attachment. | `03:ABF8`, `03:AD02` |
| Fixed D=$0CC8 | +$41 | 2 | Second effect pointer. No fallback when capacity is exhausted. | `03:AB52`, `03:AB5F`, `03:ABA1`, `03:ABFA` |
| Fixed D=$0CC8 | +$43 | 1 | Three-visit divider before this byte becomes the saved route. | `03:ACFA`, `03:AD00` |
| Effects at $1818 + 32*i | +$03 | 1 | Bit zero toggles on the first effect. The second starts at $1E. | `03:AD04`, `03:AD09`, `03:AB1C` |
| Second effect | +$0A | 2 | ID $10, parameter $1A then $80. | `03:AB14`, `03:AB21`, `03:ABA5` |
| Second effect | +$1A | 4 | Signed velocity pair. X can stop while Y continues. | `03:AB42`, `03:AB48`, `03:AB6D` |
| WRAM | +$1F3F | 1 | Window sign latch. Only bit 7 controls the wait. | `03:AB00` |
| WRAM | +$1F22 | 1 | Set to four here and cleared during the identity change. | `03:AB96` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:AA0B` | `E9 AA` | `03` | `03:AAE9` | `03:AA04` | After contact. |
| `03:AA0D` | `FD AA` | `03` | `03:AAFD` | `03:AA04` | Window and allocation. |
| `03:AA0F` | `59 AB` | `03` | `03:AB59` | `03:AA04` | Approach. |
| `03:AA11` | `8D AB` | `03` | `03:AB8D` | `03:AA04` | Short wait. |
| `03:AA13` | `BB AB` | `03` | `03:ABBB` | `03:AA04` | Long wait. |
| `03:AA15` | `DA AB` | `03` | `03:ABDA` | `03:AA04` | Vertical departure. |
| `03:AA17` | `F2 AB` | `03` | `03:ABF2` | `03:AA04` | Horizontal departure. |
| `03:AA19` | `D1 AB` | `03` | `03:ABD1` | `03:AA04` | Countdown before the constructor in x3-actor-20. |
| `03:AAEA` | `F8 AC` | `03` | `03:ACF8` | `03:AAE9` | First effect blink. |
| `03:AAFE` | `F8 AC` | `03` | `03:ACF8` | `03:AAFD` | First effect blink. |
| `03:AB5A` | `F8 AC` | `03` | `03:ACF8` | `03:AB59` | First effect blink. |
| `03:AB8E` | `F8 AC` | `03` | `03:ACF8` | `03:AB8D` | First effect blink. |
| `03:ABBC` | `F8 AC` | `03` | `03:ACF8` | `03:ABBB` | First effect blink. |
| `03:ABDB` | `F8 AC` | `03` | `03:ACF8` | `03:ABDA` | First effect blink. |
| `03:AAFB` | `11 BB` | `03` | `03:BB11` | `03:AAFA` | Shared animation and visibility. |
| `03:AB57` | `11 BB` | `03` | `03:BB11` | `03:AB56` | Shared animation and visibility. |
| `03:AB78` | `11 BB` | `03` | `03:BB11` | `03:AB77` | Shared animation and visibility. |
| `03:AB8B` | `11 BB` | `03` | `03:BB11` | `03:AB8A` | Shared animation and visibility. |
| `03:ABB9` | `11 BB` | `03` | `03:BB11` | `03:ABB8` | Shared animation and visibility. |
| `03:ABC3` | `11 BB` | `03` | `03:BB11` | `03:ABC2` | Shared animation and visibility. |
| `03:AC11` | `11 BB 03` | encoded | `03:BB11` | `03:AC10` | Shared animation and visibility. |
| `03:AAF7` | `B1 FC 02` | encoded | `02:FCB1` | `03:AAF6` | Window $31. |
| `03:AB0A` | `59 D8 02` | encoded | `02:D859` | `03:AB09` | Try the effect pool once. |
| `03:AB63` | `8E D7 02` | encoded | `02:D78E` | `03:AB62` | Both axes on the effect. |
| `03:ABCA` | `66 BB` | `03` | `03:BB66` | `03:ABC9` | Animation setup. |
| `03:ABCF` | `04 BB` | `03` | `03:BB04` | `03:ABCE` | Animation initialization. |
| `03:ABED` | `12 D8 02` | encoded | `02:D812` | `03:ABEC` | Owner Y only. |
| `03:ABF3` | `F3 D7 02` | encoded | `02:D7F3` | `03:ABF2` | Owner X only. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:AA02

Reuse the mode-two dispatch for the seven intermediate words and the pre-constructor wait.

```asm
; Source    M   X   Instruction       Interpretation
03:AA02   8   8   LDX $02           ; D=$0CC8, DBR=$06, M=X=8. Load an even byte offset.
03:AA04   8   8   JMP ($AA07,X)     ; PB=$03 supplies both pointer and target bank. Offsets zero and two already belong to x3-pool-f8d8-1c.
```

### 03:AAE9

Offset $04. A shared delay after the first contact.

```asm
; Source    M   X   Instruction       Interpretation
03:AAE9   8   8   JSR $ACF8         ; Blink the first effect before the test.
03:AAEC   8   8   DEC $3C           ; Initial $78 comes from $03:AA98. Z after DEC controls the transition.
03:AAEE   8   8   BNE $03:AAFA
03:AAF0   8   8   INC $02
03:AAF2   8   8   INC $02
03:AAF4   8   8   LDA #$31
03:AAF6   8   8   JSL $02FCB1       ; Request window $31 once on expiration.
03:AAFA   8   8   JMP $BB11         ; Tail to animation and visibility on both paths.
```

### 03:AAFD

Offset $06. Poll the window sign latch before attempting a new effect.

```asm
; Source    M   X   Instruction       Interpretation
03:AAFD   8   8   JSR $ACF8         ; The blink continues even if the window stays open.
03:AB00   8   8   LDA $1F3F
03:AB03   8   8   BMI $03:AB56      ; Only bit 7 holds. The branch bypasses the allocator.
03:AB05   8   8   INC $02           ; Advance before checking capacity.
03:AB07   8   8   INC $02
03:AB09   8   8   JSL $02D859       ; Scan 40 status words at $1818 + 32*i. Returns M8/X16 and Z set for a free slot.
```

### 03:AB0D

On success X is the second effect address. Failure skips all stores through $AB52.

```asm
; Source    M   X   Instruction       Interpretation
03:AB0D   8  16   BNE $03:AB54      ; Z clear means the address at +$41 is not refreshed.
03:AB0F   8  16   INC $0000,X       ; Claim the slot with a byte increment.
03:AB12   8  16   LDA #$10
03:AB14   8  16   STA $000A,X       ; ID $10. State and secondary selector both receive $1E.
03:AB17   8  16   LDA #$1E
03:AB19   8  16   STA $0002,X
03:AB1C   8  16   STA $0003,X
03:AB1F   8  16   LDA #$1A
03:AB21   8  16   STA $000B,X       ; Parameter $1A is replaced after the approach.
03:AB24   8  16   LDA #$21
03:AB26   8  16   STA $0011,X       ; Fixed attribute $21.
03:AB29   8  16   REP #$20
03:AB2B  16  16   LDA $1E5D
03:AB2E  16  16   CLC
03:AB2F  16  16   ADC #$0100
03:AB32  16  16   STA $0005,X       ; Integer X = camera left + 256 modulo 65536.
03:AB35  16  16   LDA $1E60
03:AB38  16  16   CLC
03:AB39  16  16   ADC #$0040
03:AB3C  16  16   STA $0008,X       ; Integer Y = camera top + 64.
03:AB3F  16  16   LDA #$FC00
03:AB42  16  16   STA $001A,X       ; Signed 8.8 speed -4 pixels on X.
03:AB45  16  16   LDA #$FF00
03:AB48  16  16   STA $001C,X       ; Subtracting -1 advances screen Y downward.
03:AB4B  16  16   LDA #$0D06
03:AB4E  16  16   STA $000C,X       ; Little-endian payload $0D06. Compare $0D05 for the first effect.
03:AB51  16  16   TXA
03:AB52  16  16   STA $41           ; Save the address only after a successful allocation.
03:AB54  16  16   SEP #$30          ; Normalize M and index widths without repairing a missed request.
03:AB56   8   8   JMP $BB11
```

### 03:AB59

Offset $08. Move the second effect using its own direct page.

```asm
; Source    M   X   Instruction       Interpretation
03:AB59   8   8   JSR $ACF8
03:AB5C   8   8   REP #$20
03:AB5E  16   8   PHD               ; Preserve the fixed owner on the hardware stack.
03:AB5F  16   8   LDA $41
03:AB61  16   8   TCD               ; Unconditional TCD. No active-word check for a stale +$41.
03:AB62  16   8   JSL $02D78E       ; Integrate the 16.8 positions with horizontal addition and vertical subtraction.
03:AB66  16   8   LDA $0CCD         ; Absolute comparison against owner integer X, while D points at the effect.
03:AB69  16   8   CMP $05
03:AB6B  16   8   BMI $03:AB6F      ; BMI uses N of (owner X minus effect X) modulo $10000.
03:AB6D  16   8   STZ $1A           ; Stop at or past the target without snapping X. For 4640 toward 4415 this leaves 4412.
03:AB6F  16   8   LDA $08
03:AB71  16   8   CMP #$068F
03:AB74  16   8   BPL $03:AB7A      ; Hold below 1679 in the tested range. BPL includes equality.
03:AB76  16   8   PLD               ; Pop D on every early return.
03:AB77  16   8   JMP $BB11
```

### 03:AB7A

Clip the effect on landing and arm the next delay on the owner.

```asm
; Source    M   X   Instruction       Interpretation
03:AB7A  16   8   LDA #$068F
03:AB7D  16   8   STA $08           ; Overwrite integer Y only.
03:AB7F  16   8   PLD               ; Restore D=$0CC8 before touching the substate.
03:AB80  16   8   SEP #$20
03:AB82   8   8   INC $02
03:AB84   8   8   INC $02
03:AB86   8   8   LDA #$3C
03:AB88   8   8   STA $3C           ; 60 visits at offset $0A.
03:AB8A   8   8   JMP $BB11
```

### 03:AB8D

Offset $0A. On expiry change the effect and prime motion on the owner.

```asm
; Source    M   X   Instruction       Interpretation
03:AB8D   8   8   JSR $ACF8
03:AB90   8   8   DEC $3C           ; DEC/BNE counts through one. Zero on entry would wrap.
03:AB92   8   8   BNE $03:ABB8
03:AB94   8   8   LDA #$04
03:AB96   8   8   STA $1F22         ; Publish four before advancing.
03:AB99   8   8   INC $02
03:AB9B   8   8   INC $02
03:AB9D   8   8   STZ $3D           ; Clear the owner latch between the two counters.
03:AB9F   8   8   REP #$10
03:ABA1   8  16   LDX $41
03:ABA3   8  16   LDA #$80
03:ABA5   8  16   STA $000B,X       ; Change the second effect parameter from $1A to $80.
03:ABA8   8  16   LDA #$78
03:ABAA   8  16   STA $3C           ; 120 visits at offset $0C.
03:ABAC   8  16   REP #$20
03:ABAE  16  16   LDA #$0300
03:ABB1  16  16   STA $1A           ; Owner speed +3 on X. This visit performs no integration.
03:ABB3  16  16   LDA #$0200
03:ABB6  16  16   STA $1C           ; Native +2 is upward on screen.
03:ABB8  16  16   JMP $BB11         ; Also reached in M8/X8 on an early BNE. Absolute JMP is width independent. The target starts SEP #$30.
```

### 03:ABBB

Offset $0C. Blink and wait 120 visits before changing animation.

```asm
; Source    M   X   Instruction       Interpretation
03:ABBB   8   8   JSR $ACF8
03:ABBE   8   8   DEC $3C
03:ABC0   8   8   BEQ $03:ABC5      ; No motion during the delay.
03:ABC2   8   8   JMP $BB11         ; Hold and update the presentation.
```

### 03:ABC5

Publish offset $0E and animation $7B.

```asm
; Source    M   X   Instruction       Interpretation
03:ABC5   8   8   INC $02
03:ABC7   8   8   INC $02
03:ABC9   8   8   JSR $BB66         ; Reset the animation inputs.
03:ABCC   8   8   LDA #$7B
03:ABCE   8   8   JMP $BB04         ; Jump through the animation initializer.
```

### 03:ABDA

Offset $0E. Compare Y before the last upward step.

```asm
; Source    M   X   Instruction       Interpretation
03:ABDA   8   8   JSR $ACF8         ; Last state to call the blink helper.
03:ABDD   8   8   REP #$30
03:ABDF  16  16   LDA $08
03:ABE1  16  16   CMP #$0680
03:ABE4  16  16   BPL $03:ABEC      ; BPL keeps $0E for Y at or above numerical 1664. Check N of the 16-bit difference.
03:ABE6  16  16   SEP #$20
03:ABE8   8  16   INC $02           ; If Y=1663 in the scenario, advance to $10 first.
03:ABEA   8  16   INC $02
03:ABEC   8  16   JSL $02D812       ; Always integrate Y. Entry M16/X16 on BPL and M8/X16 after advancing. The callee establishes M16 internally.
03:ABF0   8  16   BRA $03:ABF6      ; The test at 1663 therefore publishes 1661.
```

### 03:ABF2

Offset $10 integrates only X. Both axes then share the two attachments.

```asm
; Source    M   X   Instruction       Interpretation
03:ABF2   8   8   JSL $02D7F3       ; No further blink or upward integration in offset $10.
03:ABF6   8   8   REP #$30          ; Normalize all incoming widths, including the branch from $ABF0.
03:ABF8  16  16   LDX $3F           ; First effect address.
03:ABFA  16  16   LDY $41           ; Second effect address.
03:ABFC  16  16   LDA $05
03:ABFE  16  16   STA $0005,X
03:AC01  16  16   STA $0005,Y       ; Both integer X fields follow the owner.
03:AC04  16  16   LDA $08
03:AC06  16  16   STA $0008,X       ; First effect uses unadjusted Y.
03:AC09  16  16   CLC
03:AC0A  16  16   ADC #$FFE0        ; The second is 32 pixels above, wrapping at 16 bits.
03:AC0D  16  16   STA $0008,Y
03:AC10  16  16   JSL $03BB11       ; The shared presentation path establishes byte widths before returning.
```

### 03:AC14

After the shared visibility step advance the parent on exit.

```asm
; Source    M   X   Instruction       Interpretation
03:AC14   8   8   REP #$10
03:AC16   8  16   LDA $0E
03:AC18   8  16   BNE $03:AC2C      ; Any nonzero visibility byte returns with M8/X16.
03:AC1A   8  16   INC $02           ; Advance the current state by two. The ordinary exit is $10 to $12.
03:AC1C   8  16   INC $02
03:AC1E   8  16   STZ $3E           ; Drop the remaining owner latch.
03:AC20   8  16   LDA #$B4
03:AC22   8  16   STA $3C           ; The incoming 180 is consumed by $03:ABD1 on subsequent visits.
03:AC24   8  16   LDX $1E           ; Parent actor address. No occupancy or ID guard here.
03:AC26   8  16   INC $0002,X       ; Two byte increments on parent +2. The parent can run again later in the same game pass.
03:AC29   8  16   INC $0002,X
03:AC2C   8  16   RTL
```

### 03:ACF8

Pulse one effect bit every third visit.

```asm
; Source    M   X   Instruction       Interpretation
03:ACF8   8   8   REP #$10
03:ACFA   8  16   DEC $43           ; The overlap proxy set this byte to three. Decrement is modulo 256.
03:ACFC   8  16   BNE $03:AD0C
03:ACFE   8  16   LDA #$03
03:AD00   8  16   STA $43           ; Reload before following the first effect address.
03:AD02   8  16   LDX $3F
03:AD04   8  16   LDA $0003,X
03:AD07   8  16   EOR #$01          ; XOR changes bit zero only, preserving the other seven.
03:AD09   8  16   STA $0003,X
03:AD0C   8  16   SEP #$10          ; Index width back to eight on both paths. RTS to a local JSR.
03:AD0E   8   8   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-pool-f8d8-1c.md`
- `docs/parity/native-code/x3/x3-actor-20.md`
- `docs/parity/native-code/x3/x3-shared-03bb11.md`
- `docs/parity/native-code/x3/x3-shared-04c8e4.md`
- `XSharp.Enemies.X3/Roster.cs`
- `XSharp/Engine/Entities/Logical/X3IntroPulse.cs`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `tools/parity/test_x3_maoh_exit.py`

## Open questions

- Regression. test_x3_intro_identity starts a synthetic post-contact owner with one live effect and releases a held window after five extra ticks. Relative to tick zero, text posts at 119, effect two appears at 125, landing is 204 and parent release 495. Occupying all 40 effects proves a stale +$41 reaches TCD. The probe stops before integrating through that supplied address. No natural exhaustion is inferred.
- Optional --complete starts with stage 00 placement 37 in the column reader. Camera, player and prior inventory are fixtures. With text grants and no reader interruption, fixed record admission is 398, contact 418, second effect 956, parent advance 1326 and the subtype-one ceiling request 1507. The parent advances again later in the same pass. This clock is local to the supplied route.
- XSharp. The roster and the distinct type-two intro signal and pulse code do not establish this type-three $62 owner and two-effect sequence. Compare owner ordering and conditional publication independently of the visible pulse. X1 and X2 are outside this stage-specific proof.
