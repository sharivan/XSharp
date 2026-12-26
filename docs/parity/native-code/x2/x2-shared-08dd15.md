# X2 — Capsule celebration request, action $38 and crystal allocation

Entry `$08:DD15` at file offset `$045D15` in the unheadered image. The capsule caller sets phase $0C with a delay of 60 before the long request. With byte registers and DBR=$06 the helper stores $B8 to $0A7B and clears bit seven at $0A7D. It returns without changing the capsule direct page or selecting the animation. An eligible player pass strips the request bit, resets the phase and dispatches action $38 at $08:B613. The first visit selects sequence $76. Later visits test the negative end marker before the low event bit. On that bit the caller requests event $1D and runs the $08:BFD0 crystal constructor before advancing the sequence. This review completes the successful allocation tail after the existing transfer note.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Capsule actor at D | +$33 | 1 | Delay before the request, then 60 to the next transition. | `29:9623`, `29:962D` |
| Low WRAM | $0A7B | 1 | Pending player action $B8. | `08:DD17` |
| Low WRAM | $0A7D | 1 | Phase restore disabled by clearing bit seven. | `08:DD1C` |
| Player at $09D8 | +$03 | 1 | First-visit gate. | `08:B613`, `08:B617` |
| Player at $09D8 | +$0F | 1 | Animation flags. Sign wins over bit zero. | `08:B61E`, `08:B625` |
| Small slot at X | +$00 | 1 | Low status one on success. | `08:BFDC` |
| Small slot at X | +$05 | 2 | Current integer player X. | `08:C000` |
| Small slot at X | +$08 | 2 | Current integer player Y. | `08:C005` |
| Small slot at X | +$0A | 2 | Effect and subtype $10/$22. | `08:BFE1`, `08:BFE6` |
| Small slot at X | +$11 | 1 | Attribute masked by $70. | `08:BFED` |
| Bank $7F | $839B | 1 | First byte staged after allocation. | `08:BFF2` |
| Bank $7F | $829B | 1 | Second byte staged after allocation. | `08:BFF8` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:966C` | `13 B6` | `08` | `08:B613` | `08:9631` | Offset $38 in the player table. |
| `29:9630` | `15 DD 08` | encoded | `08:DD15` | `29:962F` | Queue action $38. |
| `08:B61C` | `5A C6` | `08` | `08:C65A` | `08:B61B` | Tail-select sequence $76. |
| `08:B623` | `B4 B9` | `08` | `08:B9B4` | `08:B622` | On a negative marker clear the action and return to standing. |
| `08:B62B` | `49 85 00` | encoded | `00:8549` | `08:B62A` | Issue event $1D. |
| `08:B62F` | `D0 BF` | `08` | `08:BFD0` | `08:B62E` | Request the transfer then try to construct the crystal. |
| `08:B632` | `5F C6` | `08` | `08:C65F` | `08:B631` | Tail-call sequence advancement. |
| `08:BFD3` | `07 87 00` | encoded | `00:8707` | `08:BFD2` | Request the transfer before testing pool capacity. |
| `08:BFD7` | `97 DA 00` | encoded | `00:DA97` | `08:BFD6` | The small-slot allocator returns X16 and M8. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 29:9623

Existing capsule delay at phase $0A.

```asm
; Source    M   X   Instruction       Interpretation
29:9623   8   8   DEC $33           ; Predecrement the body timer.
29:9625   8   8   BNE $29:9633      ; Skip the request until it expires.
29:9627   8   8   LDA #$0C
29:9629   8   8   STA $03           ; Advance to phase $0C.
29:962B   8   8   LDA #$3C
29:962D   8   8   STA $33           ; Start the 60-update release delay.
29:962F   8   8   JSL $08DD15       ; Queue action $38.
29:9633   8   8   RTS
```

### 08:DD15

Pending action writer with the capsule still in D.

```asm
; Source    M   X   Instruction       Interpretation
08:DD15   8   8   LDA #$B8
08:DD17   8   8   STA $0A7B         ; Publish $80 plus $38.
08:DD1A   8   8   LDA #$80
08:DD1C   8   8   TRB $0A7D         ; Clear phase restore. Z reports whether the bit was previously clear.
08:DD1F   8   8   RTL               ; Long return with A.low=$80 and X and Y intact.
```

### 08:962F

Player dispatch after admission.

```asm
; Source    M   X   Instruction       Interpretation
08:962F   8   8   LDX $02           ; Load the accepted action byte.
08:9631   8   8   JMP ($9634,X)     ; Use a bank-$08 short pointer.
```

### 08:B613

Action $38, first visit.

```asm
; Source    M   X   Instruction       Interpretation
08:B613   8   8   LDX $03           ; Phase zero starts the sequence.
08:B615   8   8   BNE $08:B61E
08:B617   8   8   INC $03           ; Set phase one once.
08:B619   8   8   LDA #$76
08:B61B   8   8   JMP $C65A         ; Tail-select sequence $76.
```

### 08:B61E

Later visits test the terminal marker first.

```asm
; Source    M   X   Instruction       Interpretation
08:B61E   8   8   LDA $0F           ; Read the current flags before advancing time.
08:B620   8   8   BPL $08:B625
08:B622   8   8   JMP $B9B4         ; On a negative marker clear the action and return to standing.
```

### 08:B625

Nonterminal marker and sequence advance.

```asm
; Source    M   X   Instruction       Interpretation
08:B625   8   8   LSR A             ; Extract bit zero as carry.
08:B626   8   8   BCC $08:B631      ; A clear bit skips both requests.
08:B628   8   8   LDA #$1D
08:B62A   8   8   JSL $008549       ; Issue event $1D.
08:B62E   8   8   JSR $BFD0         ; Request the transfer then try to construct the crystal.
08:B631   8   8   JMP $C65F         ; Tail-call sequence advancement.
```

### 08:BFD0

Transfer prefix from the existing queue review.

```asm
; Source    M   X   Instruction       Interpretation
08:BFD0   8   8   LDY #$16          ; List selector $16.
08:BFD2   8   8   JSL $008707       ; Request the transfer before testing pool capacity.
08:BFD6   8   8   JSL $00DA97       ; The small-slot allocator returns X16 and M8.
```

### 08:BFDA

Small effect initialization.

```asm
; Source    M   X   Instruction       Interpretation
08:BFDA   8  16   BNE $08:C008      ; A failed scan skips every remaining write.
08:BFDC   8  16   INC $0000,X       ; Activate a free slot.
08:BFDF   8  16   LDA #$10
08:BFE1   8  16   STA $000A,X       ; Family-one effect ID $10.
08:BFE4   8  16   LDA #$22
08:BFE6   8  16   STA $000B,X       ; Subtype $22.
08:BFE9   8  16   LDA $11
08:BFEB   8  16   AND #$70          ; Retain player attribute bits four through six only.
08:BFED   8  16   STA $0011,X
08:BFF0   8  16   LDA #$30
08:BFF2   8  16   STA $7F839B       ; Set the first effect control byte to 48.
08:BFF6   8  16   LDA #$10
08:BFF8   8  16   STA $7F829B       ; Set the second to 16.
```

### 08:BFFC

Origin and common return.

```asm
; Source    M   X   Instruction       Interpretation
08:BFFC   8  16   REP #$21          ; Widen A and clear carry on success.
08:BFFE  16  16   LDA $05
08:C000  16  16   STA $0005,X       ; Integer X only.
08:C003  16  16   LDA $08
08:C005  16  16   STA $0008,X       ; Integer Y only.
08:C008  16  16   SEP #$30          ; Force byte widths. Failure reaches this instruction with M8.
08:C00A   8   8   RTS               ; Return to the caller before sequence advancement.
```

## Sources

- `docs/parity/native-code/x2/x2-capsule.md`
- `docs/parity/native-code/x2/x2-actor-4d.md`
- `docs/parity/native-code/x2/x2-player-states.md`
- `docs/parity/native-code/x2/x2-shared-008707.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `docs/parity/native-code/x2/x2-service-08b97c.md`
- `XSharp/Engine/Players/X2ArmorCapsuleAcquisitionControl.cs`
- `XSharp/Engine/Players/X2CapsulePlayerAnimation.cs`
- `XSharp/Engine/Entities/Objects/X2CapsulePlayerScene.cs`
- `tools/parity/test_x2_bank08_objects.py`

## Open questions

- Exercise the actual pending-action check with live actions $0C and $58. Both defer this request. Action $1C consumes it. With player sequence groups zero and $18, the first event arrives on visit ten and the action resets on visit 59. The capsule body’s 60-update delay is an independent clock. The test runs the real sequence and transfer code with a hook for the event request.
- With no free small records the transfer request and event still occur. Only successful allocation produces $10/$22, masked attributes, integer coordinates and the two bank-$7F control bytes. Test $81 in the control flags to distinguish the terminating branch from bit zero alone.
- X2ArmorCapsuleAcquisitionControl exposes RequestExitPose with a 60-update release delay. X2CapsulePlayerAnimation checks the end marker first and X2CapsulePlayerScene sends its event before TryCreate. Compare a blocked player request and a saturated shared pool in an integrated host run. The two bank-$7F writes and transfer ordering are protocol observations, not a rendering measurement.
