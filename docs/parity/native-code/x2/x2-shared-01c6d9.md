# X2 — Pararoid S-38 one-update reflection during dismantling and the free-body hit

X2 USA, $01:C6D9 at headerless file offset $00C6D9. A byte increment, followed by a zero test, briefly reopens the assembled body receiver at center-hit age 256. In both rooms a jump and a timed player shot make it reflect. On the later free-body visit the same ordinary weapon instead debits three points from the restored HP.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$33 | 1 | Body-local byte. Incremented while attached, tested as zero or nonzero, cleared explicitly at release. | `01:C6D9`, `01:C329`, `01:C941` |
| Actor direct page | +$3C | 2 | Chassis pointer. | `01:C66D`, `01:C6C9` |
| Chassis indexed by X | +$39 | 1 | Bit zero is set by the later center's lethal signal. | `01:C6D2` |
| Actor direct page | +$20 | 2 | Interaction record changes before the incoming attack. | `01:C91D` |
| Actor direct page | +$27 | 1 | Restored HP and transient damage bit. | `01:C925`, `01:C337` |
| Actor direct page | +$28 | 1 | Response selection row. | `01:C92D`, `08:DAB2` |
| WRAM bank $7F | $CDB7 | 1 | Saved body HP. | `01:C921` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `01:C32E` | `9A D7 08` | encoded | `08:D79A` | `01:C32D` | Weapon. |
| `01:C344` | `52 D7 08` | encoded | `08:D752` | `01:C343` | Player. |
| `01:C47B` | `73 C6 08` | encoded | `08:C673` | `01:C47A` | Advance. |
| `01:C932` | `90 C6 08` | encoded | `08:C690` | `01:C931` | Free pose. |
| `01:C91B` | `20 C3` | `06` | `06:C320` | `01:C91A` | Free-body descriptor. |
| `01:C35D` | `75 C4` | `01` | `01:C475` | `01:C320` | Active. |
| `01:C35F` | `81 C9` | `01` | `01:C981` | `01:C320` | Defeat. |
| `01:C680` | `C3 C6` | `01` | `01:C6C3` | `01:C668` | Attached. |
| `01:C48D` | `18 C9` | `01` | `01:C918` | `01:C477` | Release. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:F3A4` | `0373A4` | `08:DAB9` | 1 | 2 | 2 | 2 | Assembled body directory. |
| `06:F3A8` | `0373A8` | `08:DAB9` | 1 | 2 | 2 | 2 | Operand `06:F3A4`, first byte index 4. Free body directory. |
| `06:F456` | `037456` | `08:DAD4` | 1 | 1 | 1 | 1 | Operand `06:F3A4`, first byte index 178. Assembled body, weapon zero. |
| `06:F4A2` | `0374A2` | `08:DAD4` | 1 | 1 | 1 | 1 | Operand `06:F3A4`, first byte index 254. Free body, weapon zero. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 01:C666

Body at $0D18 follows the separate chassis.

```asm
; Source    M   X   Instruction       Interpretation
01:C666   8   8   LDX $39
01:C668   8   8   JSR ($C67C,X)     ; Attachment step four selects $C6C3.
01:C66B   8   8   REP #$30
01:C66D  16  16   LDX $3C           ; Load the chassis pointer.
01:C66F  16  16   LDA $0005,X
01:C672  16  16   STA $05           ; Copy the previous chassis X before the later slot runs.
01:C674  16  16   LDA $0008,X
01:C677  16  16   STA $08           ; Copy Y on the same basis.
01:C679  16  16   SEP #$30
01:C67B   8   8   RTS
```

### 01:C6C3

Propagate facing and advance the local contact gate.

```asm
; Source    M   X   Instruction       Interpretation
01:C6C3   8   8   REP #$10
01:C6C5   8  16   LDA #$40
01:C6C7   8  16   TRB $11
01:C6C9   8  16   LDX $3C
01:C6CB   8  16   LDA $0011,X       ; Read owner direction.
01:C6CE   8  16   AND #$40
01:C6D0   8  16   TSB $11
01:C6D2   8  16   LDA $0039,X       ; Read the chassis release signal.
01:C6D5   8  16   AND #$01          ; Isolate bit zero.
01:C6D7   8  16   BEQ $01:C6DB
01:C6D9   8  16   INC $33           ; M8, X16. Increment one byte. T+255 gives $FF, T+256 gives zero, T+257 gives one.
01:C6DB   8  16   SEP #$10
01:C6DD   8   8   LDX $3E
01:C6DF   8   8   JMP ($C6E2,X)     ; Continue the pose path.
```

### 01:C31A

Inspect the resulting body state on the same turn.

```asm
; Source    M   X   Instruction       Interpretation
01:C31A   8   8   LDA $35
01:C31C   8   8   TSB $11
01:C31E   8   8   LDX $01
01:C320   8   8   JSR ($C35B,X)     ; Run lifecycle logic first.
01:C323   8   8   LDA $01
01:C325   8   8   CMP #$04
01:C327   8   8   BEQ $01:C347      ; Defeat mode bypasses both contact calls until its own clear.
01:C329   8   8   LDA $33
01:C32B   8   8   BNE $01:C347      ; Any nonzero byte skips both. The wrapped zero lasts one visit.
01:C32D   8   8   JSL $08D79A       ; Weapon scan is eligible on the wrap and again on the free-body visit.
01:C331   8   8   BEQ $01:C343      ; The reflector returns without a numeric damage result.
01:C333   8   8   LDA #$0E
01:C335   8   8   TRB $11
01:C337   8   8   LDA $27
01:C339   8   8   AND #$7F
01:C33B   8   8   BNE $01:C343      ; Retained HP continues to player contact.
01:C33D   8   8   LDA #$04
01:C33F   8   8   STA $01           ; On zero remaining HP select defeat.
01:C341   8   8   STZ $02           ; Start defeat substep zero on the next visit.
01:C343   8   8   JSL $08D752       ; Player contact still runs on the lethal visit.
```

### 01:C475

Active body dispatch.

```asm
; Source    M   X   Instruction       Interpretation
01:C475   8   8   LDX $02
01:C477   8   8   JSR ($C47F,X)     ; Owner posts action $0E after the body pass at G+130.
01:C47A   8   8   JSL $08C673       ; Advance before the weapon scan.
01:C47E   8   8   RTS
```

### 01:C918

F replaces the interaction state before the incoming shot.

```asm
; Source    M   X   Instruction       Interpretation
01:C918   8   8   REP #$20
01:C91A  16   8   LDA #$C320        ; Free descriptor in bank $06.
01:C91D  16   8   STA $20
01:C91F  16   8   SEP #$20
01:C921   8   8   LDA $7FCDB7       ; Read saved HP. The current body slot still had 36.
01:C925   8   8   STA $27
01:C927   8   8   LDA #$02
01:C929   8   8   STA $26
01:C92B   8   8   LDA #$02
01:C92D   8   8   STA $28           ; Response row two for the free body.
01:C92F   8   8   LDA #$18
01:C931   8   8   JSL $08C690       ; Pose selector $18 gives frame index $B2.
01:C935   8   8   LDA #$00
01:C937   8   8   STA $12           ; Change from queue group six to zero.
01:C939   8   8   LDA #$04
01:C93B   8   8   STA $02           ; Select free action four before any subsequent lethal response.
01:C93D   8   8   STZ $03
01:C93F   8   8   STZ $39
01:C941   8   8   STZ $33           ; Explicitly reopen weapon and player contact.
01:C943   8   8   RTS
```

### 08:DAB2

Response lookup with DBR=$06.

```asm
; Source    M   X   Instruction       Interpretation
08:DAB2  16  16   LDA $28
08:DAB4  16  16   AND #$00FF
08:DAB7  16  16   ASL A
08:DAB8  16  16   TAY
08:DAB9  16  16   LDA $F3A4,Y       ; Directory byte offsets 0 and 4 select $00B2 and $00FE.
08:DABC  16  16   CLC
08:DABD  16  16   ADC $0000         ; Ordinary Buster column zero.
08:DAC0  16  16   TAY
08:DAC1  16  16   SEP #$20
08:DAC3   8  16   STZ $0005
08:DAC6   8  16   LDA $0000
08:DAC9   8  16   STA $1F2F
08:DACC   8  16   LDA #$01
08:DACE   8  16   STA $0004
08:DAD1   8  16   LDA #$00
08:DAD3   8  16   XBA
08:DAD4   8  16   LDA $F3A4,Y       ; At T+256 the body reads $80. At F it reads $03.
08:DAD7   8  16   BPL $08:DAE7      ; The second response is numeric.
```

## Sources

- `docs/parity/native-code/x2/x2-actor-pararoid-s38.md`
- `docs/parity/native-code/x2/x2-actor-15.md`
- `docs/parity/native-code/x2/x2-shared-0489e9.md`
- `docs/parity/native-code/x2/x2-shared-048994.md`
- `docs/parity/native-code/x2/x2-shared-01c666.md`
- `docs/parity/native-code/x2/x2-shared-01c918.md`
- `docs/parity/native-code/x2/x2-shared-01c9b1.md`
- `docs/parity/native-code/x2/x2-service-00d834.md`
- `docs/parity/native-code/x2/x2-boss-damage.md`
- `tools/parity/test_x2_pararoid_tube.py`
- `tools/parity/test_x2_pararoid_receivers.py`
- `tools/parity/test_x2_pararoid_release.py`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38Components.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38CenterVisual.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38Armor.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38Junk.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38Arena.cs`
- `tools/parity/test_x2_pararoid_teardown.py`

## Open questions

- Stage 01 markers 62 and 118 independently, using the aligned single-encounter test_x2_pararoid_tube fixture. Start at visit 2197. Use the test_x2_pararoid_receivers approaches. Keep the pad mapper, $00:CE73 scheduler and camera motion through cleanup. The main runs change only center HP 30 to 3 before launching on 2726 or 2492 and saved body HP 36 to 1 before launching on 3037 or 2806. Both attacks are one-visit held $4000 inputs. Clock and queue setup are supplied every visit. These controls isolate the last hit of each phase. They omit the preceding damage history, other room actors and display hardware.
- T is the center hit on 2743 or 2507. The chassis still has to signal acceptance at G, observed on 2923 or 2690. Body action $0E is requested at G+130. The first free body visit F is G+131, on 3054 or 2821. The second shot is timed to hit on F.
- B96 and B97. Independent controls fork after T+226. In the first room hold Jump on T+235 through +238 and fire on +239. In the second hold Jump on +237 through +240 and fire on +241. The approaching pellet overlaps the assembled body on +255. The body skips the scan. At T+256 the positions are (3012,411) against (2999,406) and (4024,1946) against (4011,1942). The ordinary Buster reflects with phase four. Body HP stays 36. On +257 the pellet is back in phase two. Move both inputs three visits earlier or later and the same zero gate occurs with no hit on these visits.
- In the two main runs, F is the first visit with the free descriptor. The player pellet reaches (3003,428) or (4015,1964), against (2999,426) or (4011,1962). Three controls share each trajectory. Preserving 36 saved HP leaves 33 plus the temporary high bit in active mode. Restoring three or one HP leaves the high bit alone and sets defeat mode. The lethal ordinary Buster reaches phase six. Preserving 36 instead gives phase eight. These distinguish the numeric hit from a scripted release or an unconditional death.
- XSharp master 999a448e642383ac27becbd99b747a622864db12, docs/parity/cloud-reviews/field-reports-2026-12-27.md. Source comparison only. A managed implementation that disables all touching through the entire detachment timer should also be checked at T+256 when the native wait extends that far. The assembled and released body paths in PararoidS38 use different Invincible and CheckTouchingEntities states. Whether XSharp dispatches either contact at the measured positions remains open.
