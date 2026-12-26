# X1 — Jump requests from pre-walk, full walk and a four-column contact

X1 USA v1.0, $81:83C4 at headerless file offset $0083C4. A fresh Jump checks headroom after the shot decision. Pre-walk prepares the impulse. Full walking at $81:8438 (file $008438) instead dispatches the jump immediately. During descent, the fallback at $81:85AD (file $0085AD) can prepare the same jump after a failed wall lookup. Its input is the separate player byte $0BE4 written by the stage one short controller $16. $81:9602 (file $009602) completes the ordinary preparation path.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| D = $0BA8 | +$02 | 2 | Action and substep. | `81:95E8`, `81:95F4`, `81:95F6`, `81:9616`, `81:9618` |
| D = $0BA8 | +$1A | 2 | Signed horizontal rate. | `81:961C`, `81:9942` |
| D = $0BA8 | +$1C | 2 | Upward-positive velocity. | `81:963D`, `81:9947`, `81:F5AB` |
| D = $0BA8 | +$1E | 1 | Gravity. | `81:9643`, `81:994E` |
| D = $0BA8 | +$2C | 1 | Temporary contact can preempt the terrain probes. | `81:8573`, `81:8575` |
| D = $0BA8 | +$2F | 1 | Airborne flag. | `81:95E6`, `81:F5D4` |
| D = $0BA8 | +$3B | 1 | Fresh Jump bit seven and shot bit six. | `81:83B9`, `81:83C4`, `81:8434`, `81:856D` |
| D = $0BA8 | +$3C | 1 | Column contact at $0BE4, independently of mapped input. | `81:85AD`, `81:F5CF` |
| D = $0BA8 | +$55 | 1 | Dash marker. | `81:95EE` |
| D = $0BA8 | +$5C | 2 | Unsigned air speed. | `81:9600`, `81:9624`, `81:9651` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `81:839D` | `A1 83` | `81` | `81:83A1` | `81:839A` | Offset $00. Pre-walk initialization. |
| `81:839F` | `B5 83` | `81` | `81:83B5` | `81:839A` | Offset $02. Pre-walk continuation. |
| `81:8408` | `0C 84` | `81` | `81:840C` | `81:8405` | Offset $00. Walk initialization. |
| `81:840A` | `25 84` | `81` | `81:8425` | `81:8405` | Offset $02. Walk continuation. |
| `81:8486` | `8C 84` | `81` | `81:848C` | `81:8483` | Offset $00. Jump initialization. |
| `81:8488` | `A2 84` | `81` | `81:84A2` | `81:8483` | Offset $02. Jump continuation. |
| `81:848A` | `14 85` | `81` | `81:8514` | `81:8483` | Offset $04. Ceiling hold. |
| `81:8522` | `26 85` | `81` | `81:8526` | `81:851F` | Offset $00. Fall initialization. |
| `81:8524` | `52 85` | `81` | `81:8552` | `81:851F` | Offset $02. Fall continuation. |
| `81:83C2` | `2B 94` | `81` | `81:942B` | `81:83C1` | Try firing with base $1C. |
| `81:83CB` | `58 99 84` | encoded | `84:9958` | `81:83CA` | Check overhead clearance. |
| `81:83D1` | `E2 95` | `81` | `81:95E2` | `81:83D0` | Tail-call the jump preparer. Its short return ends this controller update. |
| `81:8432` | `A8 93` | `81` | `81:93A8` | `81:8431` | Variable-pose shot request. |
| `81:843B` | `58 99 84` | encoded | `84:9958` | `81:843A` | Same clearance test. |
| `81:8441` | `E2 95` | `81` | `81:95E2` | `81:8440` | Call and retain the return address. Preparation can preserve the incoming horizontal magnitude. |
| `81:8444` | `81 84` | `81` | `81:8481` | `81:8443` | On return, start the jump immediately. |
| `81:857F` | `87 96` | `81` | `81:9687` | `81:857E` | Request a wall kick. |
| `81:8582` | `58 99 84` | encoded | `84:9958` | `81:8581` | Test headroom first. |
| `81:8588` | `24 9A 84` | encoded | `84:9A24` | `81:8587` | Test positive and negative sides. |
| `81:85B2` | `E2 95` | `81` | `81:95E2` | `81:85B1` | Nonzero prepares jump and returns without integrating. |
| `81:95F9` | `2A 99` | `81` | `81:992A` | `81:95F8` | Load the standard jump vector. |
| `81:9633` | `2A 99` | `81` | `81:992A` | `81:9632` | Other values share the standard vector. |
| `81:9656` | `2A 99` | `81` | `81:992A` | `81:9655` | Use the standard vertical impulse. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:B9C3` | `0339C3` | `81:9937`, `81:9944`, `81:994B` | 1 | 5 | 2 + 2 + 1 | 5 | Operand `86:B9B1`, first byte index 18. Five bytes read from the six-byte action-six record. VX zero, VY 1363, gravity 64. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 81:8398

Player D=$0BA8, DBR $86, binary arithmetic, M8/X8. Action two from x1-player-states.

```asm
; Source    M   X   Instruction       Interpretation
81:8398   8   8   LDX $03
81:839A   8   8   JMP ($839D,X)     ; Offset two enters pre-walk continuation.
```

### 81:83B5

Pre-walk shot and jump.

```asm
; Source    M   X   Instruction       Interpretation
81:83B5   8   8   LDA $59
81:83B7   8   8   BNE $81:83BF      ; A pending release takes the shot path.
81:83B9   8   8   LDA $3B
81:83BB   8   8   BIT #$40
81:83BD   8   8   BEQ $81:83C4      ; Otherwise skip the shot on zero.
81:83BF   8   8   LDA #$1C
81:83C1   8   8   JSR $942B         ; Try firing with base $1C.
81:83C4   8   8   LDA $3B           ; Read the mapped presses again on both paths.
81:83C6   8   8   BIT #$80
81:83C8   8   8   BEQ $81:83D3      ; Without a fresh Jump continue with the side test.
81:83CA   8   8   JSL $849958       ; Check overhead clearance.
81:83CE   8   8   BCS $81:83D3      ; Carry set rejects this jump.
81:83D0   8   8   JMP $95E2         ; Tail-call the jump preparer. Its short return ends this controller update.
```

### 81:8403

Action four.

```asm
; Source    M   X   Instruction       Interpretation
81:8403   8   8   LDX $03
81:8405   8   8   JMP ($8408,X)     ; Offset two enters full walking continuation.
```

### 81:8425

Walking shot and jump.

```asm
; Source    M   X   Instruction       Interpretation
81:8425   8   8   LDA $59
81:8427   8   8   BNE $81:842F
81:8429   8   8   LDA $3B
81:842B   8   8   BIT #$40
81:842D   8   8   BEQ $81:8434
81:842F   8   8   LDA #$09          ; Another firing base.
81:8431   8   8   JSR $93A8         ; Variable-pose shot request.
81:8434   8   8   LDA $3B
81:8436   8   8   BIT #$80          ; Z from bit seven of mapped fresh input.
81:8438   8   8   BEQ $81:8446      ; Without it continue walking.
81:843A   8   8   JSL $849958       ; Same clearance test.
81:843E   8   8   BCS $81:8446      ; Carry set resumes the support checks.
81:8440   8   8   JSR $95E2         ; Call and retain the return address. Preparation can preserve the incoming horizontal magnitude.
81:8443   8   8   JMP $8481         ; On return, start the jump immediately.
```

### 81:8481

Jump dispatch from x1-airborne-movement.

```asm
; Source    M   X   Instruction       Interpretation
81:8481   8   8   LDX $03
81:8483   8   8   JMP ($8486,X)     ; Offset zero initializes and falls through to the active controller.
```

### 81:851D

Action eight.

```asm
; Source    M   X   Instruction       Interpretation
81:851D   8   8   LDX $03
81:851F   8   8   JMP ($8522,X)     ; Offset two enters active fall, bypassing the separate fall initializer.
```

### 81:856D

Falling with no prior floor support, from x1-service-849a24.

```asm
; Source    M   X   Instruction       Interpretation
81:856D   8   8   LDA $3B
81:856F   8   8   BIT #$80
81:8571   8   8   BEQ $81:85B4      ; No fresh edge continues falling.
81:8573   8   8   LDA $2C
81:8575   8   8   BPL $81:8581      ; Nonnegative temporary contact reaches headroom. A negative byte directly requests a kick.
81:8577   8   8   AND #$40
81:8579   8   8   TAY
81:857A   8   8   STZ $81
81:857C   8   8   INC $81
81:857E   8   8   JMP $9687         ; Request a wall kick.
```

### 81:8581

No supplied wall contact.

```asm
; Source    M   X   Instruction       Interpretation
81:8581   8   8   JSL $849958       ; Test headroom first.
81:8585   8   8   BCS $81:85B4      ; A blocked head resumes fall without testing the contact byte at +$3C.
81:8587   8   8   JSL $849A24       ; Test positive and negative sides.
81:858B   8   8   BCC $81:85AD      ; No wall reaches a separate jump gate.
```

### 81:85AD

No wall.

```asm
; Source    M   X   Instruction       Interpretation
81:85AD   8   8   LDA $3C           ; Read the whole byte at $0BE4. This is immediately after the mapped press word.
81:85AF   8   8   BEQ $81:85B4      ; Zero resumes fall and movement.
81:85B1   8   8   JMP $95E2         ; Nonzero prepares jump and returns without integrating.
```

### 81:95E2

Jump preparer from x1-airborne-movement.

```asm
; Source    M   X   Instruction       Interpretation
81:95E2   8   8   SEP #$30
81:95E4   8   8   LDA #$08
81:95E6   8   8   STA $2F           ; Mark airborne.
81:95E8   8   8   LDA $02
81:95EA   8   8   CMP #$04
81:95EC   8   8   BEQ $81:9614      ; Full walk takes priority over the dash marker.
81:95EE   8   8   LDA $55
81:95F0   8   8   BNE $81:9646      ; Other actions check the marker.
81:95F2   8   8   LDA #$06
81:95F4   8   8   STA $02           ; Set action six.
81:95F6   8   8   STZ $03           ; Next substep zero.
81:95F8   8   8   JSR $992A         ; Load the standard jump vector.
81:95FB   8   8   REP #$20
81:95FD  16   8   LDA #$0178
81:9600  16   8   STA $5C           ; Remember horizontal magnitude 376 before the final word read.
81:9602  16   8   LDA $81853B       ; Read an embedded word of the pinned image. This is a ROM data access, with no execution transfer.
81:9606  16   8   CMP #$1F9E
81:9609  16   8   BEQ $81:9611      ; The pinned word compares equal. Z and C remain set on this path.
81:960B  16   8   LDA #$0080
81:960E  16   8   TSB $1F9E         ; Conditional word flag update.
81:9611  16   8   SEP #$20          ; Restore byte A. No integrator here.
81:9613   8   8   RTS
```

### 81:9614

Walk-specific setup.

```asm
; Source    M   X   Instruction       Interpretation
81:9614   8   8   LDA #$06
81:9616   8   8   STA $02
81:9618   8   8   STZ $03           ; Jump substep zero.
81:961A   8   8   REP #$20
81:961C  16   8   LDA $1A
81:961E  16   8   BPL $81:9624      ; Select magnitude by the sign of incoming VX.
81:9620  16   8   EOR #$FFFF
81:9623  16   8   INC A
81:9624  16   8   STA $5C           ; Retain that magnitude even on an ordinary jump.
81:9626  16   8   CMP #$01C8
81:9629  16   8   BEQ $81:9635      ; 456 subpixels selects the stronger slope impulse.
81:962B  16   8   CMP #$0198
81:962E  16   8   BEQ $81:963A      ; 408 selects the other slope impulse.
81:9630  16   8   SEP #$20
81:9632   8   8   JMP $992A         ; Other values share the standard vector.
```

### 81:9635

First exact comparison.

```asm
; Source    M   X   Instruction       Interpretation
81:9635  16   8   LDA #$0621        ; Upward impulse 1569.
81:9638  16   8   BRA $81:963D
```

### 81:963A

Second comparison and shared slope tail.

```asm
; Source    M   X   Instruction       Interpretation
81:963A  16   8   LDA #$05C9        ; Upward impulse 1481.
81:963D  16   8   STA $1C           ; Store either word without changing VX.
81:963F  16   8   SEP #$20
81:9641   8   8   LDA #$40
81:9643   8   8   STA $1E           ; Gravity 64.
81:9645   8   8   RTS
```

### 81:9646

Nonwalking dash case.

```asm
; Source    M   X   Instruction       Interpretation
81:9646   8   8   LDA #$06
81:9648   8   8   STA $02
81:964A   8   8   STZ $03
81:964C   8   8   REP #$20
81:964E  16   8   LDA #$0375
81:9651  16   8   STA $5C           ; Air magnitude 885.
81:9653  16   8   SEP #$20
81:9655   8   8   JMP $992A         ; Use the standard vertical impulse.
```

### 81:992A

Table reader with DBR $86 as in x1-shared-849ff2.

```asm
; Source    M   X   Instruction       Interpretation
81:992A   8   8   LDA $02
81:992C   8   8   STA $0000
81:992F   8   8   ASL A
81:9930   8   8   CLC
81:9931   8   8   ADC $0000         ; Triple the even action byte.
81:9934   8   8   TAX
81:9935   8   8   REP #$20
81:9937  16   8   LDA $B9B1,X       ; Read horizontal speed.
81:993A  16   8   BIT $68
81:993C  16   8   BVS $81:9942      ; V from +$69 bit six chooses sign.
81:993E  16   8   EOR #$FFFF
81:9941  16   8   INC A
81:9942  16   8   STA $1A
81:9944  16   8   LDA $B9B3,X       ; Read upward-positive impulse.
81:9947  16   8   STA $1C
81:9949  16   8   SEP #$20
81:994B   8   8   LDA $B9B5,X       ; Read gravity byte. No read of the sixth record byte here.
81:994E   8   8   STA $1E
81:9950   8   8   LDA $818533       ; Pinned ROM byte comparison follows the last vector write.
81:9954   8   8   CMP $81966A
81:9958   8   8   BEQ $81:995F
81:995A   8   8   LDA #$80
81:995C   8   8   TSB $1F9E
81:995F   8   8   RTS
```

### 81:F5A4

Producer in x1-pool-f3cf-16. D on an independent short slot, X16. This path is reached after overlap succeeds.

```asm
; Source    M   X   Instruction       Interpretation
81:F5A4   8  16   REP #$21
81:F5A6  16  16   LDA $0BC4
81:F5A9  16  16   BPL $81:F5AE
81:F5AB  16  16   STZ $0BC4         ; Discard a downward rate.
81:F5AE  16  16   LDA $0006
81:F5B1  16  16   CMP #$0005
81:F5B4  16  16   BCC $81:F5C0      ; Unsigned overlap below five skips Y adjustment.
81:F5B6  16  16   LDA $0BB0
81:F5B9  16  16   CLC
81:F5BA  16  16   ADC #$FFFF
81:F5BD  16  16   STA $0BB0         ; Otherwise move player up one pixel.
81:F5C0  16  16   LDA $0BAD
81:F5C3  16  16   CLC
81:F5C4  16  16   ADC $0BCA
81:F5C7  16  16   LSR A
81:F5C8  16  16   STA $0BAD         ; Average the current and saved integer X after word wrapping.
81:F5CB  16  16   SEP #$20
81:F5CD   8  16   LDA #$01
81:F5CF   8  16   STA $0BE4         ; Publish one to the byte later tested in fall.
81:F5D2   8  16   LDA #$08
81:F5D4   8  16   STA $0BD7         ; Also mark airborne.
81:F5D7   8  16   BRA $81:F5DF      ; Stop scanning other columns.
```

## Sources

- `docs/parity/native-code/x1/x1-player-states.md`
- `docs/parity/native-code/x1/x1-airborne-movement.md`
- `docs/parity/native-code/x1/x1-service-849a24.md`
- `docs/parity/native-code/x1/x1-service-819e97.md`
- `docs/parity/native-code/x1/x1-dash-command.md`
- `docs/parity/native-code/x1/x1-pool-f3cf-16.md`
- `docs/parity/native-code/x1/x1-pool-f793-1a.md`
- `docs/parity/native-code/x1/x1-shared-819ffa.md`
- `docs/parity/native-code/x1/x1-shared-849ff2.md`
- `XSharp/Engine/Entities/Player.cs`
- `XSharp.Physics/VerticalPhysics.cs`
- `XSharpShared/Engine/Consts.cs`
- `XSharpShared/Engine/StrictMegaManXPhysicsProfile.cs`
- `tools/parity/extract_x1_ground_jump_source.py`
- `docs/parity/iceless/ground-jump-source.json`
- `tools/parity/test_x1_bank81_successors.py`

## Open questions

- Regression case. Start with pre-walk and an optional isolated firing request. Player coordinates stay fixed through jump preparation. Then compare full walking with input speeds 375, 376, 408, 409, 455 and 456. The first upward displacements are 1299, 1299, 1417, 1299, 1299 and 1505 subpixels. In a separate fixture, run $81:F567 under short-slot D before the falling controller. Contact at ($1650,$0238) permits a jump with no wall. The noncontact case at X=$1700 continues falling.
- StrictMegaManXPhysicsProfile and GroundJumpPhysics.GetAction distinguish immediate walking from prepared jumps. The constants reproduce both exact slope impulses, but Player.GetInitialJumpSpeed checks baseHSpeed where this walking path reads the magnitude of stored VX. Compare transitions with unequal stored and requested speeds. Player's jump admission also tests TouchingWaterSurface when no wall is available. The four-column byte has a verified producer distinct from a tile-only surface predicate.
- The column fixture starts inside the active controller and transfers its WRAM result directly to a later player call. It does not establish contact persistence over skipped slots or the equivalent authored geometry. The airborne code is from USA 1.0. The ground-jump extraction records the separate relocation of the long read in Rev 1. No X2 or X3 slope constants are inferred.
