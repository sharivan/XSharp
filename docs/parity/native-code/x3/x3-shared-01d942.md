# X3 — Placed extra lives use a negative parameter to remove launch speed and expiry

$01:D942 (headerless file offset $00D942). For ordinary item dispatch, DBR=$06 and D=$1518+$30*i for i from zero through fifteen. M8 X8, binary arithmetic. ID three and four share code. All four matching kind-zero placements are ID four with parameter $80. This links their marker coordinates, foreground motion and persistence to the existing award and descriptor reviews. All visit numbers start at initialization.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Item | +$0B | 1 | A negative parameter selects persistent behavior. | `01:D970`, `01:D998`, `01:DA5D` |
| Item | +$1C | 2 | Signed upward speed in 256ths of a pixel. | `01:D996`, `01:D99C`, `01:DA03`, `01:DA0D` |
| Item | +$26 | 1 | Expiry sentinel or remaining grounded visits. | `01:D94E`, `01:D9F9`, `01:DA69` |
| Item | +$28 | 1 | Attachment suppresses terrain refresh and expiry. | `01:D94A`, `01:D614`, `01:DA59` |
| Item | +$2B | 1 | Terrain masks $08 above and $04 below. | `01:D9A7`, `01:D9E7`, `01:DA4A` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:F4A1` | `DC F4` | `00` | `00:F4DC` | `00:DB04` | ID three. |
| `00:F4A3` | `DC F4` | `00` | `00:F4DC` | `00:DB04` | ID four. |
| `01:D93C` | `42 D9` | `01` | `01:D942` | `01:D935` | Initialize. |
| `01:D93E` | `6A D9` | `01` | `01:D96A` | `01:D935` | Update. |
| `01:D940` | `9C DA` | `01` | `01:DA9C` | `01:D935` | End. |
| `01:D983` | `89 D9` | `01` | `01:D989` | `01:D980` | Ascend. |
| `01:D985` | `E7 D9` | `01` | `01:D9E7` | `01:D980` | Fall. |
| `01:D987` | `46 DA` | `01` | `01:DA46` | `01:D980` | Rest. |
| `00:F4DD` | `33 D9 01` | encoded | `01:D933` | `00:F4DC` | Life entry. |
| `01:D939` | `BD DA` | `01` | `01:DABD` | `01:D938` | Descriptor. |
| `01:D95C` | `36 D6 02` | encoded | `02:D636` | `01:D95B` | Submit. |
| `01:D966` | `67 B9 04` | encoded | `04:B967` | `01:D965` | Select script. |
| `01:D96B` | `8A D5 02` | encoded | `02:D58A` | `01:D96A` | Visibility. |
| `01:D975` | `17 D9 02` | encoded | `02:D917` | `01:D974` | Release. |
| `01:D9AE` | `F8 D6 02` | encoded | `02:D6F8` | `01:D9AD` | Integrate. |
| `01:D9C3` | `14 D6 01` | encoded | `01:D614` | `01:D9C2` | Terrain. |
| `01:D9D8` | `5C CC 04` | encoded | `04:CC5C` | `01:D9D7` | Player overlap. |
| `01:D9E0` | `A1 DA` | `01` | `01:DAA1` | `01:D9DF` | Award. |
| `01:D9FE` | `F8 D6 02` | encoded | `02:D6F8` | `01:D9FD` | Integrate. |
| `01:DA22` | `14 D6 01` | encoded | `01:D614` | `01:DA21` | Terrain. |
| `01:DA37` | `5C CC 04` | encoded | `04:CC5C` | `01:DA36` | Player overlap. |
| `01:DA47` | `14 D6 01` | encoded | `01:D614` | `01:DA46` | Terrain. |
| `01:DA8E` | `5C CC 04` | encoded | `04:CC5C` | `01:DA8D` | Player overlap. |
| `01:D61E` | `F7 C0 04` | encoded | `04:C0F7` | `01:D61D` | Terrain solver. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:DAFA

Item selector.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFA  16   8   SEP #$20
00:DAFC   8   8   LDA #$80
00:DAFE   8   8   TRB $0E           ; Clear the prior submission flag.
00:DB00   8   8   LDA $0A
00:DB02   8   8   ASL A             ; Double the selector as a byte.
00:DB03   8   8   TAX
00:DB04   8   8   JMP ($F49B,X)     ; Use a program-bank word table.
```

### 00:F4DC

IDs three and four.

```asm
; Source    M   X   Instruction       Interpretation
00:F4DC   8   8   JSL $01D933       ; Long call to bank one followed by a local return.
00:F4E0   8   8   RTS
```

### 01:D933

Life entry.

```asm
; Source    M   X   Instruction       Interpretation
01:D933   8   8   LDX $01
01:D935   8   8   JSR ($D93C,X)     ; Even mode offset.
01:D938   8   8   JSR $DABD         ; Refresh the descriptor after the handler. The standard unattached value is $D501.
01:D93B   8   8   RTL
```

### 01:D942

Initialize once.

```asm
; Source    M   X   Instruction       Interpretation
01:D942   8   8   LDA #$02
01:D944   8   8   STA $01           ; Mode two begins on the next item pass.
01:D946   8   8   STZ $12
01:D948   8   8   STZ $18
01:D94A   8   8   STZ $28           ; Start unattached.
01:D94C   8   8   LDA #$FF
01:D94E   8   8   STA $26           ; The negative lifetime is a sentinel until support.
01:D950   8   8   LDA $09E9         ; Keep only player attribute bits four and five.
01:D953   8   8   AND #$30
01:D955   8   8   ORA #$02
01:D957   8   8   STA $11
01:D959   8   8   STA $2F           ; Use the same byte as the initial auxiliary marker.
01:D95B   8   8   JSL $02D636       ; Submit before the new script is selected.
01:D95F   8   8   LDA #$11
01:D961   8   8   STA $16
01:D963   8   8   LDA #$00
01:D965   8   8   JSL $04B967       ; Selector zero in family $11.
01:D969   8   8   RTS
```

### 01:D96A

Visibility and release.

```asm
; Source    M   X   Instruction       Interpretation
01:D96A   8   8   JSL $02D58A
01:D96E   8   8   BCC $01:D97E      ; Carry clear admits motion.
01:D970   8   8   LDA $0B
01:D972   8   8   BPL $01:D979
01:D974   8   8   JSL $02D917       ; A negative parameter on the other path uses the persistent release service.
01:D978   8   8   RTS
```

### 01:D979

Other offscreen records.

```asm
; Source    M   X   Instruction       Interpretation
01:D979   8   8   LDA #$04          ; Move to mode four.
01:D97B   8   8   STA $01
01:D97D   8   8   RTS
```

### 01:D97E

Motion selector.

```asm
; Source    M   X   Instruction       Interpretation
01:D97E   8   8   LDX $02           ; Byte action offsets zero, two and four.
01:D980   8   8   JMP ($D983,X)
```

### 01:D989

First motion visit.

```asm
; Source    M   X   Instruction       Interpretation
01:D989   8   8   LDX $03
01:D98B   8   8   BNE $01:D9A7
01:D98D   8   8   INC $03
01:D98F   8   8   REP #$20
01:D991  16   8   STZ $1A           ; Clear horizontal speed.
01:D993  16   8   LDA #$02F5
01:D996  16   8   STA $1C           ; Initial upward impulse 757 subpixels for a tossed life.
01:D998  16   8   LDY $0B           ; Y is still eight bits. Its sign tests only +$0B.
01:D99A  16   8   BPL $01:D99E
01:D99C  16   8   STZ $1C           ; A negative parameter suppresses the impulse.
01:D99E  16   8   SEP #$20
01:D9A0   8   8   LDA #$37
01:D9A2   8   8   STA $1E           ; Gravity 55. No movement on this visit.
01:D9A4   8   8   STZ $1F
01:D9A6   8   8   RTS
```

### 01:D9A7

Ascent and apex.

```asm
; Source    M   X   Instruction       Interpretation
01:D9A7   8   8   LDA $2B
01:D9A9   8   8   BIT #$08
01:D9AB   8   8   BNE $01:D9B9      ; Ceiling contact ends ascent immediately.
01:D9AD   8   8   JSL $02D6F8       ; Integrate before testing the speed sign.
01:D9B1   8   8   JSL $02D636
01:D9B5   8   8   LDA $1D
01:D9B7   8   8   BPL $01:D9C2      ; A negative high byte selects falling. Placed lives reach this on visit three.
01:D9B9   8   8   LDA #$02
01:D9BB   8   8   STA $02
01:D9BD   8   8   STZ $1C           ; Reset speed for the first falling step.
01:D9BF   8   8   STZ $1D
01:D9C1   8   8   RTS
```

### 01:D9C2

Rising contact.

```asm
; Source    M   X   Instruction       Interpretation
01:D9C2   8   8   JSL $01D614
01:D9C6   8   8   LDA $09FF         ; Require living player and zero $0A8E.
01:D9C9   8   8   AND #$7F
01:D9CB   8   8   BEQ $01:D9E2
01:D9CD   8   8   LDA $0A8E
01:D9D0   8   8   BNE $01:D9E2
01:D9D2   8   8   REP #$10
01:D9D4   8  16   LDX #$09D8
01:D9D7   8  16   JSL $04CC5C       ; Carry set admits the existing award routine. No $1F1D check.
01:D9DB   8  16   SEP #$10
01:D9DD   8   8   BCC $01:D9E2
01:D9DF   8   8   JMP $DAA1
```

### 01:D9E2

Rise continuation.

```asm
; Source    M   X   Instruction       Interpretation
01:D9E2   8   8   JSL $04B94A       ; Advance the active script.
01:D9E6   8   8   RTS
```

### 01:D9E7

Falling and first support.

```asm
; Source    M   X   Instruction       Interpretation
01:D9E7   8   8   LDA $2B
01:D9E9   8   8   BIT #$04
01:D9EB   8   8   BEQ $01:D9FD      ; Ground mask four from the prior terrain pass latches action four.
01:D9ED   8   8   STZ $2F
01:D9EF   8   8   LDA #$04
01:D9F1   8   8   STA $02
01:D9F3   8   8   LDA $26
01:D9F5   8   8   BPL $01:D9FB      ; Preserve any nonnegative remaining lifetime.
01:D9F7   8   8   LDA #$F0
01:D9F9   8   8   STA $26           ; A negative initial value becomes 240.
01:D9FB   8   8   STZ $27
01:D9FD   8   8   JSL $02D6F8       ; Still integrate once on this transition.
01:DA01   8   8   REP #$20
01:DA03  16   8   LDA $1C
01:DA05  16   8   CMP #$FB00        ; Clamp upward velocity at a minimum of minus five pixels after integration, within normal velocity bounds.
01:DA08  16   8   BPL $01:DA0F
01:DA0A  16   8   LDA #$FB00
01:DA0D  16   8   STA $1C
01:DA0F  16   8   SEP #$20
01:DA11   8   8   LDA $26
01:DA13   8   8   CMP #$3C
01:DA15   8   8   BCS $01:DA1D
01:DA17   8   8   LDA $09CC
01:DA1A   8   8   LSR A
01:DA1B   8   8   BCC $01:DA21      ; Below 60 use odd gameplay visits for submission.
01:DA1D   8   8   JSL $02D636
01:DA21   8   8   JSL $01D614       ; Refresh terrain before the player test.
01:DA25   8   8   LDA $0A8E
01:DA28   8   8   BNE $01:DA41
01:DA2A   8   8   LDA $09FF
01:DA2D   8   8   AND #$7F
01:DA2F   8   8   BEQ $01:DA41
01:DA31   8   8   REP #$10
01:DA33   8  16   LDX #$09D8
01:DA36   8  16   JSL $04CC5C       ; Carry set reaches the same award path as ascent.
01:DA3A   8  16   SEP #$10
01:DA3C   8   8   BCC $01:DA41
01:DA3E   8   8   JMP $DAA1
```

### 01:DA41

Fall continuation.

```asm
; Source    M   X   Instruction       Interpretation
01:DA41   8   8   JSL $04B94A       ; Advance the script.
01:DA45   8   8   RTS
```

### 01:DA46

Ground support lost.

```asm
; Source    M   X   Instruction       Interpretation
01:DA46   8   8   JSL $01D614       ; Test the fresh terrain result. Loss of support restores falling and clears speed.
01:DA4A   8   8   LDA $2B
01:DA4C   8   8   BIT #$04
01:DA4E   8   8   BNE $01:DA59
01:DA50   8   8   LDA #$02
01:DA52   8   8   STA $02
01:DA54   8   8   STZ $1C
01:DA56   8   8   STZ $1D
01:DA58   8   8   RTS
```

### 01:DA59

Grounded expiry.

```asm
; Source    M   X   Instruction       Interpretation
01:DA59   8   8   LDA $28
01:DA5B   8   8   BNE $01:DA78      ; Attachment suppresses expiry.
01:DA5D   8   8   LDA $0B
01:DA5F   8   8   BMI $01:DA78      ; A negative parameter also bypasses both decrements.
01:DA61   8   8   LDA $26
01:DA63   8   8   CMP #$3C
01:DA65   8   8   BCS $01:DA69
01:DA67   8   8   DEC $27           ; Below sixty toggle by decrementing the phase byte.
01:DA69   8   8   DEC $26           ; Lifetime counts down only on eligible visits.
01:DA6B   8   8   BNE $01:DA72
01:DA6D   8   8   LDA #$04
01:DA6F   8   8   STA $01           ; Select end mode at zero.
01:DA71   8   8   RTS
```

### 01:DA72

Ground contact.

```asm
; Source    M   X   Instruction       Interpretation
01:DA72   8   8   LDA $27
01:DA74   8   8   BIT #$01
01:DA76   8   8   BNE $01:DA7C      ; A skipped submission does not skip collision.
01:DA78   8   8   JSL $02D636
01:DA7C   8   8   LDA $0A8E
01:DA7F   8   8   BNE $01:DA97
01:DA81   8   8   LDA $09FF
01:DA84   8   8   AND #$7F
01:DA86   8   8   BEQ $01:DA97
01:DA88   8   8   REP #$10
01:DA8A   8  16   LDX #$09D8
01:DA8D   8  16   JSL $04CC5C       ; Test the player descriptor unless disabled or dead.
01:DA91   8  16   SEP #$10
01:DA93   8   8   BCC $01:DA97
01:DA95   8   8   BRA $01:DAA1      ; Branch to the award code already traced in the life review.
```

### 01:DA97

Standing continuation.

```asm
; Source    M   X   Instruction       Interpretation
01:DA97   8   8   JSL $04B94A       ; Advance the script.
01:DA9B   8   8   RTS
```

### 01:D614

Shared terrain wrapper.

```asm
; Source    M   X   Instruction       Interpretation
01:D614   8   8   LDA $28
01:D616   8   8   BNE $01:D624      ; Nonzero attachment bypasses sampling.
01:D618   8   8   LDA $30           ; Offset $30 can belong to the next item record. Save its original value.
01:D61A   8   8   PHA
01:D61B   8   8   STZ $30           ; Clear it temporarily.
01:D61D   8   8   JSL $04C0F7
01:D621   8   8   PLA
01:D622   8   8   STA $30           ; Restore the saved byte after terrain.
01:D624   8   8   RTL
```

## Sources

- `docs/parity/native-code/x3/x3-shared-01dabd.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-life-cycle.md`
- `docs/parity/native-code/x3/x3-sub-tanks.md`
- `XSharp/Engine/Entities/Items/Item.cs`
- `XSharp/Engine/Entities/Items/LifeUp.cs`
- `XSharp/Engine/BaseEngine.cs`
- `tools/parity/native_placements.py`
- `tools/parity/native_layouts.py`

## Open questions

- Regression. test_x3_bank01_03_hud.py reads every item marker and runs the ordinary item scheduler over the corresponding expanded foreground. For stage 3 event 67 ($3C:DAB6), first rest is visit 11 at Y=1992+243/256. Stage 6 events 101 and 102 ($3C:E7BA and $3C:E7C1) reach Y=2456+93/256 on visit 7. Stage 9 event 48 ($3C:F132) reaches Y=1032+243/256 on visit 11. All four retain 240 through visit 17. A separate ID three parameter-zero control starts with speed $02F5.
- XSharp. BaseEngine.AddLifeUp assigns DurationFrames zero, consistent with permanent placed lives. Check the positions and contact order independently of that persistence choice. Item uses shared movement logic and the supplied nearby camera and player state are controlled inputs. No natural drop frequency or rendered visibility follows from these probes.
