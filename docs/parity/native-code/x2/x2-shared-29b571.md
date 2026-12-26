# X2 — Capsule portrait allocation, slot order and mouth changes

Entry `$29:B571` at file offset `$14B571` in the unheadered image. The world hologram calls this tail at $29:B4A6 on the first visible dialogue visit. D addresses type-three $5C role zero. DBR=$06, M8/X8, binary arithmetic. $00:DAE5 returns A8, X16, Z set on the first free status word in $0D18..1098. Success claims role one, strips the high attribute bits and adds (192,56) to the current camera in independent wrapping words. The first clear carry comes from REP #$21. The second is explicit. Both outcomes force byte widths for RTS. Speaking and the previous-mouth latch are already committed on exhaustion. There is no retry here. The portrait uses action six and bypasses the world blink and $0060 gates.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type-three source | +$03 | 1 | Speaking latch. Set even when allocation later fails. | `29:B48A`, `29:B499` |
| Type-three source | +$36 | 1 | Mouth sample taken before attempting the child. | `29:B4A4` |
| Low WRAM | $1F50 | 1 | Message visibility for both creation and retirement. | `29:B48E`, `29:B540` |
| Low WRAM | $1F51 | 1 | Mouth signal sampled independently by the two roles. | `29:B4A1`, `29:B534`, `29:B54A`, `29:B567` |
| Low WRAM | $1E5D | 2 | Camera left captured once. | `29:B590` |
| Low WRAM | $1E60 | 2 | Camera top captured once. | `29:B59A` |
| Portrait X then D | +$00 | 2 | Zero word required, low byte incremented. High byte becomes state two at initialization and four on visibility loss. | `29:B571`, `29:B577`, `29:B547` |
| Portrait X then D | +$02 | 2 | Action six, substep zero then one. | `29:B3E3`, `29:B416`, `29:B52E`, `29:B532` |
| Portrait X then D | +$05 | 2 | Initial integer X. | `29:B593` |
| Portrait X then D | +$08 | 2 | Initial integer Y. | `29:B59D` |
| Portrait X then D | +$0A | 2 | ID $5C, role one. | `29:B57C`, `29:B588`, `29:B3DD`, `29:B41B` |
| Portrait X then D | +$11 | 1 | Constructor masks the parent byte. $00:DA22 later loads the child attribute from the resource index. | `29:B57F`, `29:B581`, `29:B583` |
| Portrait X then D | +$36 | 1 | Independent previous-mouth latch. | `29:B537`, `29:B54D`, `29:B551`, `29:B56A` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `29:B441` | `8A B4` | `29` | `29:B48A` | `29:B418` | Action two, ordinary hologram speaking. |
| `29:B445` | `2E B5` | `29` | `29:B52E` | `29:B418` | Action six, portrait. |
| `29:B496` | `49 85 00` | encoded | `00:8549` | `29:B495` | Issue the one-shot request. |
| `29:B49E` | `90 C6 08` | encoded | `08:C690` | `29:B49D` | Select the world speaking script. |
| `29:B4A7` | `71 B5` | `29` | `29:B571` | `29:B4A6` | The new portrait returns directly to the action dispatcher. |
| `29:B572` | `E5 DA 00` | encoded | `00:DAE5` | `29:B571` | X16 points at the free record when Z is set. |
| `29:B43C` | `59 D8 00` | encoded | `00:D859` | `29:B43B` | Tail to the common visibility and submission service. |
| `29:B53C` | `90 C6 08` | encoded | `08:C690` | `29:B53B` | Start script four. |
| `29:B558` | `90 C6 08` | encoded | `08:C690` | `29:B557` | Old zero selects three. |
| `29:B560` | `90 C6 08` | encoded | `08:C690` | `29:B55F` | Old nonzero selects four. |
| `29:B564` | `73 C6 08` | encoded | `08:C673` | `29:B563` | Advance independently of $0060. |
| `29:B56E` | `5C DB 00` | encoded | `00:DB5C` | `29:B56D` | Clear the slot on the next dispatch. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 29:B48A

First visible branch in the existing dialogue review.

```asm
; Source    M   X   Instruction       Interpretation
29:B48A   8   8   LDX $03
29:B48C   8   8   BNE $29:B4AA      ; A nonzero speaking substep bypasses the allocator.
29:B48E   8   8   LDA $1F50
29:B491   8   8   BEQ $29:B4A9      ; Wait until $1F50 is nonzero.
29:B493   8   8   LDA #$5B
29:B495   8   8   JSL $008549       ; Issue the one-shot request.
29:B499   8   8   INC $03           ; Latch speaking before allocation.
29:B49B   8   8   LDA #$02
29:B49D   8   8   JSL $08C690       ; Select the world speaking script.
29:B4A1   8   8   LDA $1F51
29:B4A4   8   8   STA $36           ; Keep the current mouth byte.
29:B4A6   8   8   JMP $B571         ; The new portrait returns directly to the action dispatcher.
```

### 29:B4A9

Invisible dialogue.

```asm
; Source    M   X   Instruction       Interpretation
29:B4A9   8   8   RTS               ; Wait without starting a request.
```

### 29:B571

First free type-three slot.

```asm
; Source    M   X   Instruction       Interpretation
29:B571   8   8   JSL $00DAE5       ; X16 points at the free record when Z is set.
```

### 29:B575

Portrait record, preserving both fraction bytes.

```asm
; Source    M   X   Instruction       Interpretation
29:B575   8  16   BNE $29:B5A0      ; On failure skip every record write.
29:B577   8  16   INC $0000,X       ; Claim status one.
29:B57A   8  16   LDA #$5C
29:B57C   8  16   STA $000A,X       ; Reuse the hologram ID.
29:B57F   8  16   LDA $11
29:B581   8  16   AND #$3F          ; Keep low six attribute bits until the common initializer.
29:B583   8  16   STA $0011,X
29:B586   8  16   LDA #$01
29:B588   8  16   STA $000B,X       ; Role one selects the portrait.
29:B58B   8  16   REP #$21          ; Clear carry and widen A.
29:B58D  16  16   LDA #$00C0
29:B590  16  16   ADC $1E5D         ; Camera left plus 192.
29:B593  16  16   STA $0005,X       ; Store integer X only.
29:B596  16  16   LDA #$0038
29:B599  16  16   CLC               ; Ignore horizontal overflow.
29:B59A  16  16   ADC $1E60         ; Camera top plus 56.
29:B59D  16  16   STA $0008,X       ; Store integer Y only.
```

### 29:B5A0

Common exit. The failure edge arrives M8 and success M16.

```asm
; Source    M   X   Instruction       Interpretation
29:B5A0  16  16   SEP #$30          ; The fixed-size SEP forces M8/X8 in either case.
29:B5A2   8   8   RTS
```

### 29:B3DD

Role check after the common initializer covered in x2-actor-4d.

```asm
; Source    M   X   Instruction       Interpretation
29:B3DD   8   8   LDA $0B
29:B3DF   8   8   BEQ $29:B3E6      ; Zero selects world presentation.
29:B3E1   8   8   LDA #$06
29:B3E3   8   8   STA $02           ; A portrait takes action six.
29:B3E5   8   8   RTL
```

### 29:B416

Action dispatch.

```asm
; Source    M   X   Instruction       Interpretation
29:B416   8   8   LDX $02
29:B418   8   8   JSR ($B43F,X)     ; Select by byte action.
29:B41B   8   8   LDA $0B
29:B41D   8   8   BNE $29:B43B      ; The portrait always takes the separate submission tail.
```

### 29:B43B

Portrait submission.

```asm
; Source    M   X   Instruction       Interpretation
29:B43B   8   8   JML $00D859       ; Tail to the common visibility and submission service.
```

### 29:B52E

Initialize the portrait animation on its first active visit.

```asm
; Source    M   X   Instruction       Interpretation
29:B52E   8   8   LDX $03
29:B530   8   8   BNE $29:B540      ; Subsequent visits use the dialogue gate.
29:B532   8   8   INC $03           ; Set the substep to one.
29:B534   8   8   LDA $1F51
29:B537   8   8   STA $36           ; Latch the current mouth byte.
29:B539   8   8   LDA #$04
29:B53B   8   8   JSL $08C690       ; Start script four.
29:B53F   8   8   RTS
```

### 29:B540

Visibility gate.

```asm
; Source    M   X   Instruction       Interpretation
29:B540   8   8   LDA $1F50
29:B543   8   8   BNE $29:B54A      ; Keep animating while visible.
29:B545   8   8   LDA #$04
29:B547   8   8   STA $01           ; Select retirement for the next dispatch.
29:B549   8   8   RTS
```

### 29:B54A

Choose the next script from the previous mouth byte.

```asm
; Source    M   X   Instruction       Interpretation
29:B54A   8   8   LDA $1F51
29:B54D   8   8   CMP $36
29:B54F   8   8   BEQ $29:B563      ; Unchanged only advances.
29:B551   8   8   LDA $36
29:B553   8   8   BNE $29:B55D      ; An old nonzero byte selects four.
29:B555   8   8   LDA #$03
29:B557   8   8   JSL $08C690       ; Old zero selects three.
29:B55B   8   8   BRA $29:B563      ; Advance in the same visit.
```

### 29:B55D

Alternate restart and common advance.

```asm
; Source    M   X   Instruction       Interpretation
29:B55D   8   8   LDA #$04
29:B55F   8   8   JSL $08C690       ; Old nonzero selects four.
29:B563   8   8   JSL $08C673       ; Advance independently of $0060.
29:B567   8   8   LDA $1F51
29:B56A   8   8   STA $36           ; Latch the new mouth after the step.
29:B56C   8   8   RTS
```

### 29:B56D

Retirement via state four.

```asm
; Source    M   X   Instruction       Interpretation
29:B56D   8   8   JML $00DB5C       ; Clear the slot on the next dispatch.
```

## Sources

- `docs/parity/native-code/x2/x2-actor-4d.md`
- `docs/parity/native-code/x2/x2-shared-02e7b4.md`
- `docs/parity/native-code/x2/x2-fortress-boss.md`
- `docs/parity/native-code/x2/x2-service-00da22.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `XSharp/Engine/Players/X2ArmorCapsuleHologramControl.cs`
- `XSharp/Engine/Entities/Objects/ArmorCapsule.X2.cs`
- `XSharp/Engine/Entities/HUD/X2CapsulePortraitHUD.cs`
- `XSharp.Tests/X2CapsuleHologramTests.cs`
- `tools/parity/test_x2_banks15_29.py`

## Open questions

- test_b571_portrait_initialization_depends_on_relative_slot_order runs the complete ordinary $00:D1C1 pass. With source $0D18 and child $0D58, the child initializes during the request pass and submits on the next. With source $0D58 and child $0D18, initialization moves to the next pass and the first submission to the one after that. Both start action six, select script four and reach +$14=$D7DD, +$13=3 on first submission. The $1F50 clear visit selects release but still submits. The following visit clears the record.
- X2ArmorCapsuleHologramControl.Advance agrees on visibility, previous-mouth selection and the one-shot portrait request. ArmorCapsule.x2OnHologramRequest creates a HUD through the host entity pool. X2CapsulePortraitHUD.OnSpawn calls Advance immediately, then skips that frame in OnThink. The HUD has no low-WRAM slot-order input. Verify an earlier free slot before assuming the same first visible update in all scenes.
- At camera ($1200,$0340), the native center is ($12C0,$0378). Changing camera left to $1208 later leaves that world X unchanged. The HUD instead recomputes a centered viewport offset with native base (192,56). Camera movement is synthetic here. Confirm whether natural capsule constraints allow it. Test also covers both sums wrapping, retained fractions and a newly free slot after the missed allocation.
