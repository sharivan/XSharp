# X2 — Pararoid S-38 live gate and ordered detachment requests

X2 USA, $04:85DE at headerless file offset $0205DE. A center kill during emergence leaves an entire action ahead of the release gate. Both deployments defer the first detached body visit beyond 300 updates. The first dismantling request waits until the next chassis visit. Each successful release writes a word at child offset one.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Chassis | +$39 | 1 | Chassis combination of lethal signal and acceptance. | `04:8A7B`, `04:8959`, `04:85D6`, `04:85E4` |
| Child indexed by X | +$01 | 2 | Release lifecycle and local action in the selected part. | `04:88BA`, `04:88C5`, `04:8896`, `04:88A1`, `04:8863` |
| Chassis | +$18 | 1 | Chassis countdown reused for each interval. | `04:8970`, `04:8976`, `04:897F`, `04:8986`, `04:89AC`, `04:89B2`, `04:89C9` |
| Body indexed by X | +$02 | 1 | Next body action $0E. | `04:89BC` |
| WRAM bank $7F | $CDA1 | 12 | Ordered slot cache used by the release routines. These passes use only the upper and paired slots. | `04:8856`, `04:886F`, `04:8884`, `04:888E`, `04:8899`, `04:88AD`, `04:88BD` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:8A69` | `F0 E0 08` | encoded | `08:E0F0` | `04:8A68` | Initial effect. |
| `04:8A81` | `52 D7 08` | encoded | `08:D752` | `04:8A80` | Player contact. |
| `04:896C` | `AB 88` | `04` | `04:88AB` | `04:896B` | Delayed pair. |
| `04:897B` | `6D 88` | `04` | `04:886D` | `04:897A` | Intermediate pair. |
| `04:898B` | `54 88` | `04` | `04:8854` | `04:898A` | Upper. |
| `04:89D0` | `AF D9 00` | encoded | `00:D9AF` | `04:89CF` | Move the chassis. |
| `04:89D4` | `73 C6 08` | encoded | `08:C673` | `04:89D3` | Advance. |
| `04:8961` | `69 89` | `04` | `04:8969` | `04:895E` | Start. |
| `04:8963` | `76 89` | `04` | `04:8976` | `04:895E` | First wait. |
| `04:8965` | `86 89` | `04` | `04:8986` | `04:895E` | Second wait. |
| `04:8967` | `94 89` | `04` | `04:8994` | `04:895E` | Sink. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:8A5E

Lethal center hit with D=$0E58. DBR=$06.

```asm
; Source    M   X   Instruction       Interpretation
04:8A5E   8   8   LDA #$0E
04:8A60   8   8   TRB $11
04:8A62   8   8   LDA $27
04:8A64   8   8   AND #$7F          ; Mask off the temporary hit bit. A three-point hit on three HP leaves zero.
04:8A66   8   8   BNE $04:8A80
04:8A68   8   8   JSL $08E0F0       ; Request the local effect before posting to the chassis.
04:8A6C   8   8   LDA #$24
04:8A6E   8   8   JSL $00851E
04:8A72   8   8   REP #$10
04:8A74   8  16   LDX $33           ; The owner is $0D58.
04:8A76   8  16   LDA $0039,X
04:8A79   8  16   ORA #$01
04:8A7B   8  16   STA $0039,X       ; Set bit zero in the chassis signal. The earlier body slot already ran.
04:8A7E   8  16   SEP #$10
04:8A80   8   8   JSL $08D752       ; Still call player contact. The HP test belongs to the shared service.
```

### 04:8948

Close this chassis action at G.

```asm
; Source    M   X   Instruction       Interpretation
04:8948   8   8   INC $36
04:894A   8   8   LDA $36
04:894C   8   8   CLC
04:894D   8   8   ADC $35
04:894F   8   8   TAX
04:8950   8   8   LDA $C3EA,X
04:8953   8   8   STA $03           ; Fetch the next local action before testing for disassembly.
04:8955   8   8   STZ $27
04:8957   8   8   LDA #$02
04:8959   8   8   TSB $39           ; Set bit one, now both low bits are present.
04:895B   8   8   RTS
```

### 04:85D1

Run the chassis action first, then consume the acceptance bit.

```asm
; Source    M   X   Instruction       Interpretation
04:85D1   8   8   LDX $03
04:85D3   8   8   JSR ($85F7,X)     ; Local substep decides when to post bit one.
04:85D6   8   8   LDA $39
04:85D8   8   8   CMP #$03          ; Exact byte comparison to three.
04:85DA   8   8   BNE $04:85E2
04:85DC   8   8   LDA #$04
04:85DE   8   8   STA $01           ; G changes the chassis lifecycle to four.
04:85E0   8   8   STZ $02           ; Action zero is pending for G+1.
04:85E2   8   8   LDA #$02
04:85E4   8   8   TRB $39           ; Clear only bit one. Bit zero remains set.
04:85E6   8   8   REP #$30
04:85E8  16  16   LDX $33
04:85EA  16  16   LDA $05
04:85EC  16  16   STA $0005,X       ; Final active X to the earlier body slot.
04:85EF  16  16   LDA $08
04:85F1  16  16   STA $0008,X       ; Final active Y.
04:85F4  16  16   SEP #$30
04:85F6   8   8   RTS
```

### 04:895C

Dispatch the dismantling action.

```asm
; Source    M   X   Instruction       Interpretation
04:895C   8   8   LDX $02
04:895E   8   8   JMP ($8961,X)     ; Byte offsets 0, 2, 4 and 6 into the near table.
```

### 04:8969

Start the delayed pair, then the intermediate pair.

```asm
; Source    M   X   Instruction       Interpretation
04:8969   8   8   STZ $0E           ; G+1 clears the chassis flag.
04:896B   8   8   JSR $88AB         ; Request both delayed limbs.
04:896E   8   8   LDA #$3C
04:8970   8   8   STA $18           ; Seed 60 and decrement immediately.
04:8972   8   8   LDA #$02
04:8974   8   8   STA $02
04:8976   8   8   DEC $18
04:8978   8   8   BNE $04:8985
04:897A   8   8   JSR $886D         ; G+60 requests both intermediate pieces.
04:897D   8   8   LDA #$1E
04:897F   8   8   STA $18           ; Start a separate 30-update wait.
04:8981   8   8   LDA #$04
04:8983   8   8   STA $02
04:8985   8   8   RTS
```

### 04:8986

Release the upper part and select the sink.

```asm
; Source    M   X   Instruction       Interpretation
04:8986   8   8   DEC $18
04:8988   8   8   BNE $04:8993
04:898A   8   8   JSR $8854         ; G+90 selects subtype zero.
04:898D   8   8   LDA #$06
04:898F   8   8   STA $02           ; Action six will start on G+91.
04:8991   8   8   STZ $03
04:8993   8   8   RTS
```

### 04:88AB

Both delayed limbs are present.

```asm
; Source    M   X   Instruction       Interpretation
04:88AB   8   8   REP #$30
04:88AD  16  16   LDA $7FCDA7       ; First slot $0E18.
04:88B1  16  16   TAX
04:88B2  16  16   LDA $0000,X
04:88B5  16  16   BEQ $04:88CB      ; Only the present path is used.
04:88B7  16  16   LDA #$0004
04:88BA  16  16   STA $0001,X       ; Set lifecycle four and clear the local action together.
04:88BD  16  16   LDA $7FCDA9       ; Second slot $0ED8.
04:88C1  16  16   TAX
04:88C2  16  16   LDA #$0004
04:88C5  16  16   STA $0001,X       ; Same word write.
04:88C8  16  16   SEP #$31
04:88CA   8   8   RTS
```

### 04:886D

Intermediate pair after the first limbs have left.

```asm
; Source    M   X   Instruction       Interpretation
04:886D   8   8   REP #$30
04:886F  16  16   LDA $7FCDA7
04:8873  16  16   TAX
04:8874  16  16   LDA $000A,X
04:8877  16  16   AND #$00FF
04:887A  16  16   CMP #$0015        ; The old ID remains $15.
04:887D  16  16   BNE $04:888E
04:887F  16  16   LDA $0000,X
04:8882  16  16   BNE $04:88A7      ; The first delayed header is now zero.
04:8884  16  16   LDA $7FCDA5
04:8888  16  16   TAX
04:8889  16  16   LDA $0000,X
04:888C  16  16   BEQ $04:88A7      ; The first intermediate header is still present.
04:888E  16  16   LDA $7FCDA5
04:8892  16  16   TAX
04:8893  16  16   LDA #$0004
04:8896  16  16   STA $0001,X       ; Release $0DD8.
04:8899  16  16   LDA $7FCDAB
04:889D  16  16   TAX
04:889E  16  16   LDA #$0004
04:88A1  16  16   STA $0001,X       ; Release $0E98.
04:88A4  16  16   SEP #$31
04:88A6   8   8   RTS
```

### 04:8854

Release the remaining upper piece.

```asm
; Source    M   X   Instruction       Interpretation
04:8854   8   8   REP #$30
04:8856  16  16   LDA $7FCDA1       ; Slot $0D98.
04:885A  16  16   TAX
04:885B  16  16   LDA $0000,X
04:885E  16  16   BEQ $04:8869
04:8860  16  16   LDA #$0004
04:8863  16  16   STA $0001,X       ; Word $0004 at +$01.
04:8866  16  16   SEP #$31
04:8868   8   8   RTS
```

### 04:899F

Delay the parasite handoff another 40 updates.

```asm
; Source    M   X   Instruction       Interpretation
04:899F   8   8   REP #$20
04:89A1  16   8   STZ $1A
04:89A3  16   8   LDA #$FF80
04:89A6  16   8   STA $1C           ; An upward velocity of -128 advances downward by half a pixel.
04:89A8  16   8   SEP #$20
04:89AA   8   8   LDA #$28
04:89AC   8   8   STA $18           ; Start 40 at G+91.
04:89AE   8   8   LDA #$02
04:89B0   8   8   STA $03
04:89B2   8   8   DEC $18           ; First decrement is immediate.
04:89B4   8   8   BNE $04:89CF
04:89B6   8   8   REP #$10
04:89B8   8  16   LDX $33
04:89BA   8  16   LDA #$0E
04:89BC   8  16   STA $0002,X       ; G+130 writes the next body action.
04:89BF   8  16   STZ $0003,X
04:89C2   8  16   STZ $0039,X       ; Clear the body attachment step.
04:89C5   8  16   SEP #$10
04:89C7   8   8   LDA #$80
04:89C9   8   8   STA $18           ; Start a further 128 for the chassis.
04:89CB   8   8   LDA #$04
04:89CD   8   8   STA $03
04:89CF   8   8   JSL $00D9AF
04:89D3   8   8   JSL $08C673
04:89D7   8   8   RTS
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
- B96. Both approaches hit during emergence. The signal immediately suppresses the later limb and lower scans. The chassis completes the next movement before the acceptance signal. The vertical camera origin changes from 256 to 286 and from 1792 to 1822. In these simulations the release visit is T+311 or T+314. The earlier isolated $04:8994 tests used action-specific timing. Neither delay is a fixed general duration.
- T runs weapon scans in body, upper, center order and player contact calls in body, upper, first delayed limb twice, center order. From T+1 through G+258 the center still calls both common services with zero HP. The earlier body also calls both at T+256 and F. The test checks caller order separately from successful contact or damage.
- XSharp master 999a448e642383ac27becbd99b747a622864db12, docs/parity/cloud-reviews/field-reports-2026-12-27.md. Source comparison only. PararoidS38Armor.OnBreak sets detachmentRemaining to 225 and Advance skips the destruction update. PararoidS38.DetachArmor kills the junk and assembly together. Compare a hit during emergence with a hit late in the action. The acceptance condition and three child requests are separate from the body handoff.
