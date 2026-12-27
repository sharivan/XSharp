# X3 — Intro handoff to Zero, ordered player requests and a deferred load

$03:AC7C (headerless file offset $01AC7C). Mode two at D=$0CC8 continues the stage 00 actor $62 sequence after its ceiling request. At $03:AC57 the fixed slot changes character, directly sets capacity and HP to 28 and sends two player requests in order on the ordinary path. The later player pass already sees the second request. A saved route then spans the loader, a separate map request, 60 visits of delay and a floor gate. Measured resource yields explain 17 extra scheduler grants in one no-input run.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Fixed D=$0CC8 | +$02 | 1 | Offsets $18, $1A, $1C, $1E and $20. The alternate at $04:D188 can write $02 instead. | `03:AA02`, `03:AC57`, `03:ACC4`, `03:ACCE`, `03:ACAE` |
| Fixed D=$0CC8 | +$3C | 1 | Seeded to 60 at the handoff, consumed only in $1E. | `03:AC69` |
| Fixed D=$0CC8 | +$43 | 1 | Saved $1F18 from offset $1A until the floor release. | `03:ACB9`, `03:ACE9` |
| Fixed D=$0CC8 | +$00 | 1 | Byte clear at retirement. | `03:ACF5` |
| Player $09D8 | +$02 | 2 | Immediate player action and substate. $04/$00 becomes $1E/$02 after player dispatch. | `03:AC7E`, `03:AC81` |
| Player $09D8 | +$05 | 2 | Integer X above retained fraction +$04. | `03:AC94` |
| Player $09D8 | +$08 | 2 | Integer Y above retained fraction +$07. | `03:AC9A` |
| Player $09D8 | +$0E | 1 | Increment after the earlier hide operation. | `03:AC6E` |
| Player $09D8 | +$20 | 2 | Installed player pointer word. | `03:ACA0` |
| Player $09D8 | +$27 | 1 | Current HP. A literal 28 independent of prior injury. | `03:AC89` |
| Player $09D8 | +$2B | 1 | Clear bit 2 at entry and require it at release. | `03:ACA7`, `03:ACDC` |
| Player $09D8 | +$7C | 1 | Counter paired with the earlier collision increment. | `03:AC71` |
| WRAM | +$0040 | 1 | Slot $10 status. Zero admits the map request. | `03:ACC9` |
| WRAM | +$1F18 | 2 | Save low route, force $0F, later set high companion to one. Restore low and clear high on release. | `03:ACB6`, `03:ACBD`, `03:ACD4`, `03:ACEB`, `03:ACEE` |
| WRAM | +$1F1D | 1 | Cleared before the requests. | `03:AC6B` |
| WRAM | +$1F22 | 1 | Earlier scene value cleared together with the two HP writes. | `03:AC8C` |
| WRAM | +$1F45 | 1 | Hold count decremented at release. | `03:ACE3` |
| WRAM | +$1F4F | 1 | Release decrement after a previous one inside $04:D169. | `03:ACAE`, `03:ACE6` |
| WRAM | +$1FD2 | 1 | Max HP set directly without the ordinary Heart Tank path. | `03:AC86` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:AA1F` | `57 AC` | `03` | `03:AC57` | `03:AA04` | Character and health change. |
| `03:AA21` | `B6 AC` | `03` | `03:ACB6` | `03:AA04` | Queue the resource request. |
| `03:AA23` | `C9 AC` | `03` | `03:ACC9` | `03:AA04` | Wait then post the map job. |
| `03:AA25` | `D1 AB` | `03` | `03:ABD1` | `03:AA04` | Shared decrement at offset $1E. |
| `03:AA27` | `DC AC` | `03` | `03:ACDC` | `03:AA04` | Release on the floor. |
| `03:AC5E` | `2F 87 00` | encoded | `00:872F` | `03:AC5D` | First list. |
| `03:AC64` | `5B 80 01` | encoded | `01:805B` | `03:AC63` | Second list. |
| `03:ACAB` | `49 8E 04` | encoded | `04:8E49` | `03:ACAA` | Palette bridge. |
| `03:ACAF` | `69 D1 04` | encoded | `04:D169` | `03:ACAE` | Initial player request. |
| `03:ACB3` | `CA D1 04` | encoded | `04:D1CA` | `03:ACB2` | Second request, long tail. |
| `03:ACC1` | `DC B1 00` | encoded | `00:B1DC` | `03:ACC0` | Object loader. |
| `03:ACD8` | `A5 B5 00` | encoded | `00:B5A5` | `03:ACD7` | Map task. |
| `03:ACF2` | `EF D1 04` | encoded | `04:D1EF` | `03:ACF1` | Release if still in the expected action. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:AA02

Reuse the existing mode-two dispatch to resolve the final five words.

```asm
; Source    M   X   Instruction       Interpretation
03:AA02   8   8   LDX $02           ; D=$0CC8, DBR=$06 in the game pass. M and X are eight bits.
03:AA04   8   8   JMP ($AA07,X)     ; Even byte offsets in PB=$03. State $16 in x3-actor-20 decrements 158 times before $18.
```

### 03:AC57

Offset $18. Advance and prepare the character resources.

```asm
; Source    M   X   Instruction       Interpretation
03:AC57   8   8   INC $02           ; Advance early. The $04:D169 alternate can still overwrite +2.
03:AC59   8   8   INC $02
03:AC5B   8   8   LDY #$5C
03:AC5D   8   8   JSL $00872F       ; Request the list selected by Y=$5C.
03:AC61   8   8   LDY #$D0
03:AC63   8   8   JSL $01805B       ; Call the second loader with Y=$D0.
03:AC67   8   8   LDA #$3C
03:AC69   8   8   STA $3C           ; Seed 60 now. The loader gate below preserves it.
03:AC6B   8   8   STZ $1F1D         ; Clear this global before the player pass.
03:AC6E   8   8   INC $09E6         ; Restore the player byte cleared at $03:AA41 by incrementing it.
03:AC71   8   8   DEC $0A54         ; Pair the contact increment at $03:AA8C. The next three instructions already appear in x3-shared-049c31. They set $0A8E=2 and TSB $1FFF with bit 1.
```

### 03:AC7C

Reset the player and hand control to two independent request helpers.

```asm
; Source    M   X   Instruction       Interpretation
03:AC7C   8   8   LDA #$04
03:AC7E   8   8   STA $09DA         ; Write action four immediately. The later player visit changes this action again in the same pass.
03:AC81   8   8   STZ $09DB         ; Clear the secondary byte independently.
03:AC84   8   8   LDA #$1C
03:AC86   8   8   STA $1FD2         ; Replace capacity with 28 regardless of previous capacity or inventory.
03:AC89   8   8   STA $09FF         ; Fill current HP even if previously injured.
03:AC8C   8   8   STZ $1F22         ; Clear the earlier scene byte.
03:AC8F   8   8   REP #$20          ; M16, indexes stay eight bits.
03:AC91  16   8   LDA #$1170
03:AC94  16   8   STA $09DD         ; X=4464. Integer word only, leaving $09DC unchanged.
03:AC97  16   8   LDA #$05E0
03:AC9A  16   8   STA $09E0         ; Y=1504. Fraction $09DF survives. In this room $04:B58A later raises the numerical Y to 1520.
03:AC9D  16   8   LDA #$B40E
03:ACA0  16   8   STA $09F8         ; Player pointer word $B40E. The use bank must come from the reader.
03:ACA3  16   8   SEP #$20
03:ACA5   8   8   LDA #$04
03:ACA7   8   8   TRB $0A03         ; Clear only floor bit 2. TRB sets Z from the old masked value, which is not tested here.
03:ACAA   8   8   JSL $048E49       ; Select the character palette through the existing long bridge.
03:ACAE   8   8   JSL $04D169       ; For $0CD3 bit 6 clear, request $80 at $0A7B. With the bit set, write owner step $02 instead. Both paths decrement $1F4F.
03:ACB2   8   8   JML $04D1CA       ; Tail transfer. The fresh HP passes the nonzero gate. With $0A7D bit 4 clear, write $9E over the request. If set, OR $20 into $0A7D instead.
```

### 03:ACB6

Offset $1A. Save the route and enqueue the loader.

```asm
; Source    M   X   Instruction       Interpretation
03:ACB6   8   8   LDA $1F18
03:ACB9   8   8   STA $43           ; The former effect divider now holds the route byte.
03:ACBB   8   8   LDA #$0F
03:ACBD   8   8   STA $1F18         ; Select $0F without changing the stage.
03:ACC0   8   8   JSL $00B1DC       ; $00:B1DC posts $00:B1FC in slot $10. No resource bytes have been consumed on return.
03:ACC4   8   8   INC $02           ; Advance even before the first load grant.
03:ACC6   8   8   INC $02
03:ACC8   8   8   RTL               ; Return to the fixed-slot caller.
```

### 03:ACC9

Offset $1C. Poll the first task only.

```asm
; Source    M   X   Instruction       Interpretation
03:ACC9   8   8   LDA $0040         ; Absolute WRAM $0040, independent of D.
03:ACCC   8   8   BNE $03:ACDB      ; Any nonzero status returns without consuming the delay.
03:ACCE   8   8   INC $02           ; Select offset $1E, a second use of the shared countdown at $03:ABD1.
03:ACD0   8   8   INC $02
03:ACD2   8   8   LDA #$01
03:ACD4   8   8   STA $1F19         ; Set the companion route byte.
03:ACD7   8   8   JSL $00B5A5       ; Post $00:B5CC in slot $20. No analogous $0050 poll in the following substates.
03:ACDB   8   8   RTL
```

### 03:ACDC

Offset $20. Only after the full countdown, require floor bit 2.

```asm
; Source    M   X   Instruction       Interpretation
03:ACDC   8   8   LDA $0A03
03:ACDF   8   8   BIT #$04          ; Immediate BIT changes Z from the masked player byte.
03:ACE1   8   8   BEQ $03:ACF7      ; If clear, keep both counters and the saved route. The state remains $20.
03:ACE3   8   8   DEC $1F45         ; Two independent byte decrements. No saturation and no forced zero.
03:ACE6   8   8   DEC $1F4F
03:ACE9   8   8   LDA $43           ; Read this owner’s saved route.
03:ACEB   8   8   STA $1F18
03:ACEE   8   8   STZ $1F19         ; The companion byte resets to zero, regardless of its previous value.
03:ACF1   8   8   JSL $04D1EF       ; Player release helper checks the current action and flag bit again.
03:ACF5   8   8   STZ $00           ; Only the low active byte is cleared. The mode byte survives in the tested pass.
03:ACF7   8   8   RTL               ; Long return, including the floor-wait branch.
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-pool-f8d8-1c.md`
- `docs/parity/native-code/x3/x3-actor-20.md`
- `docs/parity/native-code/x3/x3-shared-049c31.md`
- `docs/parity/native-code/x3/x3-shared-048e49.md`
- `docs/parity/native-code/x3/x3-shared-04c8e4.md`
- `docs/parity/native-code/x3/x3-actor-carry-arm.md`
- `docs/parity/native-code/x3/x3-actor-01.md`
- `docs/parity/native-code/x3/x3-service-00b1dc.md`
- `docs/parity/native-code/x3/x3-resource-worker.md`
- `docs/parity/native-code/x3/x3-event-03.md`
- `XSharp/Engine/PlayerHealth.cs`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `tools/parity/test_x3_maoh_exit.py`

## Open questions

- Regression. test_x3_intro_identity isolates both request guards, four nonzero loader statuses, the 60-visit delay and a blocked floor release. Separately, handoff_start supplies the post-ceiling state at (4415,1711), fractions $05/$C2, speed ($0178,0), gravity zero and the actual $3F:E5C8 foreground patch. Leaving the ceiling intact changes the next Y from 1521 to 1527 with immediate floor contact.
- For stage 00 route $0F, $08:8623 resolves via $08:8665 to $08:8879, one record for resource $81. $06:F9B7 supplies the address $27:8799 and size $1960. Both runs make 392 calls at $00:B762 and 1175 at $00:B7DD. A continuously available reader needs three grants. Replaying 17 supplied $8189 high-bit samples needs 20, with 17 remaining lengths from 6130 down to 10. The $10 and $60 tasks yield with separate stack, status, indexes and checked return destinations. The supplied observations index CPU polls and do not predict interrupt cycles.
- Handoff-relative tick zero is the actor pass containing $03:AC7C. In the replay the loader runs at 1 through 20 and the map task at 21 through 28. The first floor bit arrives at 42, ground substate at 43, offset $20 at 81 and owner release at 82. Compare post-grant task statuses to the next $00:8BE1 entry. The no-input BSNESv115+ observation used frame 16242 as origin. Poll indices and initial player fields are supplied test inputs. Other scene and inventory fields remain synthetic.
- The optional --complete path instead starts at placement 37 with zero fraction and an uninterrupted reader. It reaches handoff at 1666, release at 1731 and stops at $00:84BC after the parent command tail. Tick differences between the two fixtures alone do not establish a natural session duration.
- XSharp. PlayerMaxHealthOverride preserves HP for an injured live player. That general override alone would leave an injured 13 HP unchanged where the native script fills 28. Verify the dedicated character handoff, the two writes to $0A7B and route restoration separately. No X1 or X2 character-switch equivalence is assumed.
