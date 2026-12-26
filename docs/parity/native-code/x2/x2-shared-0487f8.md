# X2 — Pararoid S-38 landing priority and long-jump limb release

Entry `$04:87F8` at file offset `$0207F8` in the unheadered image. X2 USA, D at the type 3 ID $14 chassis, DBR=$06, M8/X8 and binary arithmetic on entry. The long jump inserts one additional reaction visit between landing and recovery. Other jump actions enter the same countdown immediately on their next visit. A floor contact requests vertical shake before the landing command and bypasses the horizontal stop. The single reaction draw can request a pair of limbs, fall through to a different pair, try the front part or finish without a request. The cached-target helpers are already decoded in x2-actor-15.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 ID $14 chassis | +$18 | 1 | Landing delay 64. A long jump retains the full count on the separate reaction visit. | `04:8804`, `04:8818` |
| Type 3 ID $14 chassis | +$1A | 2 | Horizontal velocity retained when floor and side coincide. | `04:87F2`, `04:87F4` |
| Type 3 ID $14 chassis | +$27 | 1 | Step index. Long-jump descent 8, reaction 10, recovery 12, advance 14. Other descents use 6, recovery 8 and advance 10. | `04:869D`, `04:8806`, `04:8808`, `04:881C`, `04:881E`, `04:884F`, `04:8851` |
| Type 3 ID $14 chassis | +$2B | 1 | Current contact mask. Bit two is floor, low pair are sides. | `04:87E6`, `04:87EC` |
| Type 3 ID $14 chassis | +$2F | 1 | $FF during descent, then zero on recovery. | `04:87D2`, `04:8816` |
| Low WRAM | $0000 | 1 | Saved low nibble of the reaction draw. The fall-through helper paths use carry directly. | `04:8827`, `04:8837`, `04:8845` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:86A2` | `B2 86` | `04` | `04:86B2` | `04:869F` | Long jump offset $00. |
| `04:86A4` | `49 87` | `04` | `04:8749` | `04:869F` | Long jump offset $02. |
| `04:86A6` | `5D 87` | `04` | `04:875D` | `04:869F` | Long jump offset $04. |
| `04:86A8` | `93 87` | `04` | `04:8793` | `04:869F` | Long jump offset $06. |
| `04:86AA` | `CB 87` | `04` | `04:87CB` | `04:869F` | Long jump offset $08. |
| `04:86AC` | `21 88` | `04` | `04:8821` | `04:869F` | Long jump offset $0A. |
| `04:86AE` | `11 88` | `04` | `04:8811` | `04:869F` | Long jump offset $0C. |
| `04:86B0` | `48 89` | `04` | `04:8948` | `04:869F` | Long jump offset $0E. |
| `04:87CE` | `42 8B` | `04` | `04:8B42` | `04:87CD` | Record the new pose eight. |
| `04:87D9` | `19 D9 00` | encoded | `00:D919` | `04:87D8` | Apply leftward acceleration and vertical gravity. |
| `04:87DF` | `3A D9 00` | encoded | `00:D93A` | `04:87DE` | Apply rightward acceleration and vertical gravity. |
| `04:87E3` | `5E CD 08` | encoded | `08:CD5E` | `04:87E2` | Resolve terrain and update the current contact byte. |
| `04:87FF` | `B2 DF 08` | encoded | `08:DFB2` | `04:87FE` | Request vertical shake with these three parameters. |
| `04:880D` | `1E 85 00` | encoded | `00:851E` | `04:880C` | Request command $32 with horizontal position. |
| `04:8814` | `42 8B` | `04` | `04:8B42` | `04:8813` | Record pose ten. |
| `04:8822` | `42 CB 08` | encoded | `08:CB42` | `04:8821` | Draw exactly once for this reaction. |
| `04:8831` | `6D 88` | `04` | `04:886D` | `04:8830` | Ask the existing $02/$04 helper to detach both. |
| `04:883F` | `AB 88` | `04` | `04:88AB` | `04:883E` | Test the cached $06 record before writing $06 and $08. |
| `04:884D` | `54 88` | `04` | `04:8854` | `04:884C` | Ask the existing $00 helper to detach. Its carry is ignored. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:869D

Existing long-jump table selecting the extra visit.

```asm
; Source    M   X   Instruction       Interpretation
04:869D   8   8   LDX $27           ; Load the current step.
04:869F   8   8   JMP ($86A2,X)     ; Dispatch on its even byte offset.
```

### 04:87CB

Existing descent entry, left-facing route.

```asm
; Source    M   X   Instruction       Interpretation
04:87CB   8   8   LDA #$08
04:87CD   8   8   JSR $8B42         ; Record the new pose eight.
04:87D0   8   8   LDA #$FF
04:87D2   8   8   STA $2F           ; Store the descending marker.
04:87D4   8   8   BIT $11           ; Test facing bit six through V.
04:87D6   8   8   BVS $04:87DE
04:87D8   8   8   JSL $00D919       ; Apply leftward acceleration and vertical gravity.
04:87DC   8   8   BRA $04:87E2      ; Join the shared terrain pass.
```

### 04:87DE

Existing lower and lateral contact branches.

```asm
; Source    M   X   Instruction       Interpretation
04:87DE   8   8   JSL $00D93A       ; Apply rightward acceleration and vertical gravity.
04:87E2   8   8   JSL $08CD5E       ; Resolve terrain and update the current contact byte.
04:87E6   8   8   LDA $2B
04:87E8   8   8   AND #$04
04:87EA   8   8   BNE $04:87F8      ; A floor result bypasses the side test.
04:87EC   8   8   LDA $2B
04:87EE   8   8   AND #$03
04:87F0   8   8   BEQ $04:8810      ; No side contact returns directly.
04:87F2   8   8   STZ $1A           ; Zero both horizontal velocity bytes on a side hit.
04:87F4   8   8   STZ $1B
04:87F6   8   8   BRA $04:8810      ; A lateral stop alone does not change the jump step.
```

### 04:87F8

First floor result of the descent.

```asm
; Source    M   X   Instruction       Interpretation
04:87F8   8   8   LDA #$20          ; Set A to 32.
04:87FA   8   8   LDX #$02          ; Set X to two.
04:87FC   8   8   LDY #$01          ; Set Y to one.
04:87FE   8   8   JSL $08DFB2       ; Request vertical shake with these three parameters.
04:8802   8   8   LDA #$40
04:8804   8   8   STA $18           ; Store 64 before the step changes.
04:8806   8   8   INC $27
04:8808   8   8   INC $27           ; Advance by two to either the reaction or recovery.
04:880A   8   8   LDA #$32
04:880C   8   8   JSL $00851E       ; Request command $32 with horizontal position.
04:8810   8   8   RTS               ; Shared short return, also used by both nonlanding paths.
```

### 04:8811

Recovery visits.

```asm
; Source    M   X   Instruction       Interpretation
04:8811   8   8   LDA #$0A
04:8813   8   8   JSR $8B42         ; Record pose ten.
04:8816   8   8   STZ $2F           ; Clear the direction marker.
04:8818   8   8   DEC $18           ; Decrement the 64-count delay.
04:881A   8   8   BNE $04:8820      ; A nonzero result repeats this step.
04:881C   8   8   INC $27
04:881E   8   8   INC $27           ; Advance to $8948 on the next dispatch.
04:8820   8   8   RTS
```

### 04:8821

Once per long-jump landing, first release candidate.

```asm
; Source    M   X   Instruction       Interpretation
04:8821   8   8   JSL $08CB42       ; Draw exactly once for this reaction.
04:8825   8   8   AND #$0F          ; Keep the low nibble.
04:8827   8   8   STA $0000         ; Save it in shared scratch.
04:882A   8   8   BEQ $04:8830      ; Zero or one starts with the first pair.
04:882C   8   8   CMP #$01
04:882E   8   8   BNE $04:8837
04:8830   8   8   JSR $886D         ; Ask the existing $02/$04 helper to detach both.
04:8833   8   8   BCC $04:883E      ; Carry clear tries $06/$08 immediately.
04:8835   8   8   BRA $04:884F      ; Carry set skips the remaining requests.
```

### 04:8837

Second release candidate.

```asm
; Source    M   X   Instruction       Interpretation
04:8837   8   8   LDA $0000
04:883A   8   8   CMP #$02          ; Draw two starts here.
04:883C   8   8   BNE $04:8845
04:883E   8   8   JSR $88AB         ; Test the cached $06 record before writing $06 and $08.
04:8841   8   8   BCC $04:884C      ; Carry clear attempts the front part.
04:8843   8   8   BRA $04:884F      ; Carry set completes the reaction.
```

### 04:8845

Last candidate and unconditional transition.

```asm
; Source    M   X   Instruction       Interpretation
04:8845   8   8   LDA $0000
04:8848   8   8   CMP #$03          ; Draw three attempts only the front part.
04:884A   8   8   BNE $04:884F      ; Larger residues bypass all helpers.
04:884C   8   8   JSR $8854         ; Ask the existing $00 helper to detach. Its carry is ignored.
04:884F   8   8   INC $27           ; All paths advance to step twelve.
04:8851   8   8   INC $27
04:8853   8   8   RTS               ; No part update occurs inside this call.
```

## Sources

- `docs/parity/native-code/x2/x2-actor-pararoid-s38.md`
- `docs/parity/native-code/x2/x2-actor-15.md`
- `XSharp.Tests/PararoidS38JunkMotionTests.cs`
- `docs/enemies/native/pararoid-s38-source.json`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38Junk.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38JunkMotion.cs`
- `XSharp.Tests/Fixtures/Enemies/pararoid-s38-junk.csv`
- `XSharp.Tests/Fixtures/Enemies/pararoid-s38-second-junk.csv`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38Components.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38ComponentMotion.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38Limb.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38.cs`
- `tools/parity/test_x2_bank04_pararoid.py`

## Open questions

- All sixteen contact masks at the shared descent gate isolate priority. A simultaneous floor and side result retains horizontal velocity 140. With only the side, both bytes are zeroed. Landing records $1E8A=32, $1E93=2, $1E8F=$1E91=1 and $1E95=0, setting bit one at $1E88 before command $32. The real room passes also reach the shake call on eight and seven landings respectively. This is a request count, without inferring a camera displacement or duration from it.
- With the usual $15 ID at the cached subtype-six address, residues zero or one first try $02 and $04. That pair is refused if the $06 slot header is nonzero or if the $02 header is zero. A changed ID bypasses both checks. The second pair tests only the $06 header. Its $08 partner and the first pair’s $04 partner can receive state writes with zero occupancy. A refusal on the second pair falls through to $00. Residues four through fifteen perform no request. The 128-case matrix varies three occupancy flags and all low nibbles.
- limb_samples seeds the first room from fixture rows 3656 through 3659 and the recorded draw at 3664. It keeps only the chassis and two newly initialized $15/06 and $15/08 actors in their normal scan order. Camera top is 256. At 3663 both delayed samples are (2852,398). At 3664 the captured draw 46288 has low nibble zero. The first request fails and the second changes both later slots. They move immediately to Y=398.25. After n detach visits each has fallen 32n(n+1) subpixels with upward speed −64n. On visit 34 at 3697 both pass Y=544 and retire at 546.75. The two common tails still call $08:D752 on that visit. Changing only draw bit two holds each on its delayed path at Y=406 from 3665 onward.
- PararoidS38JunkMotion.Jump consumes the reaction draw and advances unconditionally. PararoidS38Components.Advance keeps the limbs on their delayed positions, and PlayJunkCue forwards the command. These call paths do not issue the paired fall or the shake request. The child run is a controlled reconstruction. The CSV captures the chassis and draw, without proving the limb occupancy, contact damage, screen output or capacity in that original recording.
