# X2 — Pararoid S-38 last body blast and independent effect lifetime

X2 USA, $08:E0C9 at headerless file offset $0460C9. The final effect gate can coincide with the last body submission or precede it by several updates. In both measured encounters the separately allocated type-one ID $02 record is submitted on its creation visit and for 21 more visits, surviving the actor clear.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Effect | +$0A | 2 | ID $02 and subtype $05. | `08:E0CE`, `08:E0DA`, `01:E6A0` |
| Effect | +$16 | 1 | Parameter $08. | `08:E0D4` |
| Effect | +$0E | 2 | Display flag and end marker. | `00:D016`, `01:E6AA`, `01:E6B2` |
| Effect | +$01 | 1 | Activation phase. One until clear. | `01:E68F`, `01:E693` |
| Low WRAM | $09CC | 1 | Frame byte. Separate masks for preceding draw and effect. | `08:E10E`, `08:E123` |
| Low WRAM | $0000 | 4 | Caller offsets become absolute effect coordinates. | `08:E13A`, `08:E141`, `08:E151`, `08:E158`, `08:E0E2`, `08:E0E8` |
| Low WRAM | $0004 | 4 | Position masks. After the draws $0004 becomes the parameter pair. | `08:E131`, `08:E148`, `08:E15E`, `08:E0D1`, `08:E0D7` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:E12E` | `42 CB 08` | encoded | `08:CB42` | `08:E12D` | Horizontal draw. |
| `08:E145` | `42 CB 08` | encoded | `08:CB42` | `08:E144` | Vertical draw. |
| `08:E162` | `BE E0 08` | encoded | `08:E0BE` | `08:E161` | Allocate the blast. |
| `08:E0C4` | `97 DA 00` | encoded | `00:DA97` | `08:E0C3` | Find a free slot. |
| `00:F6E6` | `8F E6 01` | encoded | `01:E68F` | `00:F6E5` | ID two. |
| `01:E6A3` | `90 C6 08` | encoded | `08:C690` | `01:E6A2` | Initialize selector. |
| `01:E6A7` | `59 D8 00` | encoded | `00:D859` | `01:E6A6` | First submission. |
| `01:E6AF` | `73 C6 08` | encoded | `08:C673` | `01:E6AE` | Advance. |
| `01:E6B7` | `59 D8 00` | encoded | `00:D859` | `01:E6B6` | Later submission. |
| `01:E6BB` | `5C DB 00` | encoded | `00:DB5C` | `01:E6BA` | Release. |
| `00:F657` | `E5 F6` | `00` | `00:F6E5` | `00:D01C` | Type one ID two bridge. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:E10B

Effect clock, position draws and type-one parameters. D=$0D18.

```asm
; Source    M   X   Instruction       Interpretation
08:E10B   8   8   PHP
08:E10C   8   8   SEP #$30
08:E10E   8   8   LDA $09CC
08:E111   8   8   BIT #$0F          ; A low nibble of zero admits the preceding draw.
08:E113   8   8   BNE $08:E123
08:E115   8   8   JSL $08CB42
08:E119   8   8   AND #$01
08:E11B   8   8   TAX
08:E11C   8   8   LDA $B094,X
08:E11F   8   8   JSL $00851E
08:E123   8   8   LDA $09CC
08:E126   8   8   BIT $0008         ; Test the caller mask $0F against the same logic clock.
08:E129   8   8   BNE $08:E165      ; Other visits skip the position and allocation path.
08:E12B   8   8   REP #$20
08:E12D  16   8   JSL $08CB42
08:E131  16   8   AND $0004         ; Here both masks are $0010.
08:E134  16   8   STA $0004
08:E137  16   8   LDA $05
08:E139  16   8   CLC
08:E13A  16   8   ADC $0000         ; Add the supplied -4 offset.
08:E13D  16   8   CLC
08:E13E  16   8   ADC $0004
08:E141  16   8   STA $0000         ; In this fixture the masked displacement is zero.
08:E144  16   8   JSL $08CB42
08:E148  16   8   AND $0006
08:E14B  16   8   STA $0006
08:E14E  16   8   LDA $08
08:E150  16   8   CLC
08:E151  16   8   ADC $0002
08:E154  16   8   CLC
08:E155  16   8   ADC $0006
08:E158  16   8   STA $0002         ; The vertical offset and masked displacement are also zero.
08:E15B  16   8   LDA #$0508
08:E15E  16   8   STA $0004         ; Supply $08 for local +$16 and five for the subtype.
08:E161  16   8   JSL $08E0BE       ; Request a new effect.
08:E165  16   8   PLP
```

### 08:E166

Return to the countdown.

```asm
; Source    M   X   Instruction       Interpretation
08:E166   8   8   RTL               ; Status has been restored.
```

### 08:E0BE

Reserve and populate an independent 32-byte effect slot.

```asm
; Source    M   X   Instruction       Interpretation
08:E0BE  16   8   PHP
08:E0BF  16   8   REP #$10
08:E0C1  16  16   SEP #$20
08:E0C3   8  16   JSL $00DA97       ; The final successful allocations return $1838 and $1818 respectively.
08:E0C7   8  16   BNE $08:E0EE
08:E0C9   8  16   INC $0000,X       ; Mark the free slot active with M8 and X16.
08:E0CC   8  16   LDA #$02
08:E0CE   8  16   STA $000A,X       ; ID two.
08:E0D1   8  16   LDA $0004
08:E0D4   8  16   STA $0016,X       ; Local parameter eight.
08:E0D7   8  16   LDA $0005
08:E0DA   8  16   STA $000B,X       ; Subtype five.
08:E0DD   8  16   STZ $0018,X
08:E0E0   8  16   REP #$20
08:E0E2  16  16   LDA $0000
08:E0E5  16  16   STA $0005,X       ; Store computed X.
08:E0E8  16  16   LDA $0002
08:E0EB  16  16   STA $0008,X       ; Store computed Y.
08:E0EE  16  16   PLP
```

### 08:E0EF

Return to the masked caller.

```asm
; Source    M   X   Instruction       Interpretation
08:E0EF  16   8   RTL               ; M16 and X8 restored.
```

### 00:D00E

Effect pool runs after the enemy pass.

```asm
; Source    M   X   Instruction       Interpretation
00:D00E  16   8   SEP #$30
00:D010   8   8   LDA $00
00:D012   8   8   BEQ $00:D01F
00:D014   8   8   LDA #$80
00:D016   8   8   TRB $0E           ; Clear the high display bit before the effect handler.
00:D018   8   8   LDA $0A
00:D01A   8   8   ASL A
00:D01B   8   8   TAX
00:D01C   8   8   JSR ($F653,X)     ; ID two takes the entry at $F657.
00:D01F   8   8   REP #$21
00:D021  16   8   TDC
00:D022  16   8   ADC #$0020        ; The next slot is 32 bytes later.
00:D025  16   8   CMP #$1D18
00:D028  16   8   BCC $00:D00D
```

### 00:F6E5

Near bridge.

```asm
; Source    M   X   Instruction       Interpretation
00:F6E5   8   8   JSL $01E68F       ; Pass the new direct page to bank one.
00:F6E9   8   8   RTS
```

### 01:E68F

New effect. Initialize and submit without advancing.

```asm
; Source    M   X   Instruction       Interpretation
01:E68F   8   8   LDA $01
01:E691   8   8   BNE $01:E6AA      ; The next visit branches to the continuing path.
01:E693   8   8   INC $01
01:E695   8   8   LDA $09E9
01:E698   8   8   AND #$30
01:E69A   8   8   ORA #$04
01:E69C   8   8   STA $11
01:E69E   8   8   STZ $12           ; Use group zero.
01:E6A0   8   8   LDA $0B           ; Select subtype five.
01:E6A2   8   8   JSL $08C690
01:E6A6   8   8   JML $00D859       ; Submit in the creation visit.
```

### 01:E6AA

Continuing effect.

```asm
; Source    M   X   Instruction       Interpretation
01:E6AA   8   8   LDA $0E
01:E6AC   8   8   BEQ $01:E6BA      ; Both observed final effects stay in the display window.
01:E6AE   8   8   JSL $08C673       ; Advance independently of the old body header.
01:E6B2   8   8   LDA $0F
01:E6B4   8   8   BMI $01:E6BA      ; The end marker skips the next display request.
01:E6B6   8   8   JML $00D859       ; Another ordinary submission.
```

### 01:E6BA

Clear and return.

```asm
; Source    M   X   Instruction       Interpretation
01:E6BA   8   8   JML $00DB5C       ; First visit without the final effect pointer.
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
- `docs/parity/native-code/x2/x2-pool-f653-02.md`
- `tools/parity/test_x2_pararoid_tube.py`
- `tools/parity/test_x2_pararoid_receivers.py`
- `tools/parity/test_x2_pararoid_release.py`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38Components.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38CenterVisual.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38Armor.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38Junk.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38Arena.cs`
- `XSharp.Enemies.X2/X2EnemyExplosion.cs`
- `XSharp.Enemies.X2/X2ExplosionControl.cs`
- `tools/parity/test_x2_pararoid_teardown.py`

## Open questions

- Stage 01 markers 62 and 118 independently, using the aligned single-encounter test_x2_pararoid_tube fixture. Start at visit 2197. Use the test_x2_pararoid_receivers approaches. Keep the pad mapper, $00:CE73 scheduler and camera motion through cleanup. The main runs change only center HP 30 to 3 before launching on 2726 or 2492 and saved body HP 36 to 1 before launching on 3037 or 2806. Both attacks are one-visit held $4000 inputs. Clock and queue setup are supplied every visit. These controls isolate the last hit of each phase. They omit the preceding damage history, other room actors and display hardware.
- T is the center hit on 2743 or 2507. The chassis still has to signal acceptance at G, observed on 2923 or 2690. Body action $0E is requested at G+130. The first free body visit F is G+131, on 3054 or 2821. The second shot is timed to hit on F.
- B98. The first room admits 12 body effects at F+3, +19 and every 16 through +179. The last is at visit 3233, (2995,426), slot $1838. Age 179 is also the final body submission. The body clears at 3234. The last effect remains submitted through 3254, then clears at 3255.
- The second room admits 11 effects from F+12 through +172 by sixteens. The last is at visit 2993, (4007,1962), slot $1818. The body still submits through F+178 and clears at 3001. The effect remains submitted through 3014, then clears at 3015. These slot choices, draw outcomes and item types depend on the initial zero state, other records and timing.
- XSharp master 999a448e642383ac27becbd99b747a622864db12, docs/parity/cloud-reviews/field-reports-2026-12-27.md. Source comparison only. PararoidS38Arena.AdvanceDefeat calls DefeatEffect before decrementing and spawns a separate effect. X2EnemyExplosion.OnThink and X2ExplosionControl.Step use previous visibility and the script end marker. Check body visibility independently from the longer-lived final effect. Neither this test nor the source comparison measures managed draw order or final pixels.
