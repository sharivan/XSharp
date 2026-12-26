# X2 — Pause request pair, preserving close call and interrupt gates

Entry `$00:84E3` at file offset `$0004E3` in the unheadered image. The sole reviewed JSR at $00:9F96 submits ($FF,$80) after a task wait. The sibling at $00:84E9 (file $0004E9) supplies $FE. The opening sequence at $00:82CA uses it with Y=$FF. Pause close sends exactly the same ($FE,$FF) pair through the index-preserving long wrapper at $00:84FB. The CPU queue has 16 physical pairs, two even byte cursors and no full flag. The interrupt reader copied at boot sends at most one pair per invocation. Both command values force $2143=2 while $2141 still receives the original argument. This extends the $84EF queue study at the high end of its comparison chain.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| WRAM | $0040 | 1 | Peer task status polled after each scheduler yield. | `00:9F87`, `00:9F8A` |
| WRAM | $09D1 | 1 | Saved to $D6, cleared at open, restored on the later stage route. | `00:9F8C`, `00:9F91`, `00:996F` |
| D=0 | +$D6 | 1 | Temporary stage-side byte spanning the pause session. | `00:9F8F`, `00:996D` |
| Pause page $1ED8 | +$01 | 3 | Three independently cleared dispatch bytes. | `00:C0A6`, `00:C0A9`, `00:C0AC` |
| WRAM | $09A2+W | 2 | Command followed by argument Y low. | `00:850E`, `00:8512` |
| WRAM | $09D3 | 1 | Producer W. Masking occurs after the indexed stores. | `00:850B`, `00:851A` |
| WRAM | $09D4 | 1 | Reader R. Equal cursors suppress all port access. | `08:8402`, `08:8404` |
| CPU ports | $2140 | 4 | For these two commands the order is argument to port 1, zero to 2, constant two to 3, command to 0. | `08:83EC`, `08:83F1`, `08:83FC` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:9F85` | `5F 81` | `00` | `00:815F` | `00:9F84` | Suspend for one scheduler visit before testing the other slot. |
| `00:9F97` | `E3 84` | `00` | `00:84E3` | `00:9F96` | Queue the high command once when the gate clears. |
| `00:9F9A` | `A4 C0` | `00` | `00:C0A4` | `00:9F99` | Enter the page reset without a nested return address. |
| `00:C336` | `FB 84 00` | encoded | `00:84FB` | `00:C335` | Call the preserving entry. The next load uses D+$27. |
| `00:8501` | `0B 85` | `00` | `00:850B` | `00:8500` | Write the pair with the original A low and Y low. |
| `00:82CB` | `E9 84` | `00` | `00:84E9` | `00:82CA` | Same pair as $C335, but X now returns W+2. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:84E3

Short pause entry. D is irrelevant to the writer. DBR=$06 maps low WRAM.

```asm
; Source    M   X   Instruction       Interpretation
00:84E3   8   8   SEP #$30          ; Narrow A and both indexes. B and Y low survive.
00:84E5   8   8   LDA #$FF          ; Select $FF independently of incoming A.
00:84E7   8   8   BRA $00:850B      ; Join after the argument clear in $8507.
```

### 00:84E9

Sibling short entry used outside the pause page.

```asm
; Source    M   X   Instruction       Interpretation
00:84E9   8   8   SEP #$30          ; Same width contract and RTS as $84E3.
00:84EB   8   8   LDA #$FE          ; This variant selects $FE.
00:84ED   8   8   BRA $00:850B      ; Keep the caller argument.
```

### 00:850B

Common writer from the $84EF study. A valid cursor is even and below $20.

```asm
; Source    M   X   Instruction       Interpretation
00:850B   8   8   LDX $09D3         ; Use W directly, without masking it or checking R.
00:850E   8   8   STA $09A2,X       ; Store the command first.
00:8511   8   8   TYA
00:8512   8   8   STA $09A3,X       ; Store Y low second.
00:8515   8   8   INX
00:8516   8   8   INX               ; X becomes W+2, including $20 on wrap.
00:8517   8   8   TXA
00:8518   8   8   AND #$1E          ; A low becomes the next offset. C and V survive. N clears and Z marks zero.
00:851A   8   8   STA $09D3         ; Publish only after the complete pair is present.
00:851D   8   8   RTS               ; Return M8/X8 to the short caller or to the wrapper.
```

### 00:9F84

Pause opening tail, D=0. The two earlier $F1 requests and $861F fade are in x2-pause-open.

```asm
; Source    M   X   Instruction       Interpretation
00:9F84   8   8   JSR $815F         ; Suspend for one scheduler visit before testing the other slot.
00:9F87   8   8   LDA $0040
00:9F8A   8   8   BNE $00:9F84      ; A nonzero task status repeats the yield.
00:9F8C   8   8   LDA $09D1
00:9F8F   8   8   STA $D6           ; Save the byte outside the pause page.
00:9F91   8   8   STZ $09D1         ; Clear its absolute source.
00:9F94   8   8   LDY #$80          ; Set the argument to $80.
00:9F96   8   8   JSR $84E3         ; Queue the high command once when the gate clears.
00:9F99   8   8   JMP $C0A4         ; Enter the page reset without a nested return address.
```

### 00:C0A4

Reset opening dispatch bytes, preserving page byte zero.

```asm
; Source    M   X   Instruction       Interpretation
00:C0A4   8   8   SEP #$30
00:C0A6   8   8   STZ $1ED9         ; First clear at page offset one.
00:C0A9   8   8   STZ $1EDA
00:C0AC   8   8   STZ $1EDB         ; Third and last clear.
00:C0AF   8   8   RTS               ; The page primer returns with the writer cursor still in A low.
```

### 00:C331

Close handler, D=$1ED8, M8/X8. The rest of this phase is in x2-pause-return.

```asm
; Source    M   X   Instruction       Interpretation
00:C331   8   8   LDY #$FF          ; Argument $FF.
00:C333   8   8   LDA #$FE          ; Command $FE.
00:C335   8   8   JSL $0084FB       ; Call the preserving entry. The next load uses D+$27.
```

### 00:84FB

Long form saves both indexes at the incoming widths before saving status.

```asm
; Source    M   X   Instruction       Interpretation
00:84FB   8   8   PHX               ; Save the caller index.
00:84FC   8   8   PHY
00:84FD   8   8   PHP
00:84FE   8   8   SEP #$30          ; Force byte arithmetic for both queue fields.
00:8500   8   8   JSR $850B         ; Write the pair with the original A low and Y low.
00:8503   8   8   PLP               ; Restore flags and widths before pulling the indexes.
```

### 00:8504

Restored byte widths on this path.

```asm
; Source    M   X   Instruction       Interpretation
00:8504   8   8   PLY               ; Pull Y first.
00:8505   8   8   PLX               ; The last pull sets N and Z from the original X. The cursor remains in A low.
00:8506   8   8   RTL
```

### 00:996D

Later restoration, D=0 again.

```asm
; Source    M   X   Instruction       Interpretation
00:996D   8   8   LDA $D6           ; Read the stage-side copy.
00:996F   8   8   STA $09D1         ; Restore the saved byte after the page route.
```

### 00:82C8

Independent opening sequence.

```asm
; Source    M   X   Instruction       Interpretation
00:82C8   8   8   LDY #$FF          ; Argument $FF again.
00:82CA   8   8   JSR $84E9         ; Same pair as $C335, but X now returns W+2.
```

### 08:83EC

High branch of the existing $08:83C3 reader. At runtime the gate is $7E:2027 and the reader is $7E:23C3.

Executed from `7E:23EC` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:83EC  7E:23EC   8   8   STZ $2142         ; After W differs from R and $2142 matches the shadow, $2141 already holds the argument.
08:83EF  7E:23EF   8   8   LDY #$02          ; Only the final two byte codes reach this immediate.
08:83F1  7E:23F1   8   8   STY $2143         ; Write constant 2 for both high commands.
08:83F4  7E:23F4   8   8   BRA $08:83FC      ; Join at the command strobe. The complete reader and gates are listed in x2-shared-0084ef.
```

### 08:83FC

Reader publication point and early return target.

Executed from `7E:23FC` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:83FC  7E:23FC   8   8   STA $2140         ; Write the saved command after all argument and auxiliary ports.
08:83FF  7E:23FF   8   8   INX
08:8400  7E:2400   8   8   INX
08:8401  7E:2401   8   8   TXA
08:8402  7E:2402   8   8   AND #$1E          ; Wrap R independently of the producer.
08:8404  7E:2404   8   8   STA $09D4         ; Publish R only on acceptance.
08:8407  7E:2407   8   8   RTS               ; Empty and unacknowledged calls take this return directly.
```

## Sources

- `docs/parity/native-code/x2/x2-shared-0084ef.md`
- `docs/parity/native-code/x2/x2-service-008549.md`
- `docs/parity/native-code/x2/x2-service-008457.md`
- `docs/parity/native-code/x2/x2-pause-open.md`
- `docs/parity/native-code/x2/x2-pause-return.md`
- `docs/parity/native-code/x2/x2-boot-scheduler.md`
- `docs/parity/native-code/x2/x2-interrupts.md`
- `docs/native-pause-menus.md`
- `XSharp/Engine/NativePauseMenu.cs`
- `XSharp/Engine/BaseEngine.cs`
- `XSharpShared/Engine/Menus/NativePauseMusicEnvelope.cs`
- `XSharp.Tests/NativePauseMusicTests.cs`
- `XSharp.Gameplay.X2/X2NormalNmiWorkPlanner.cs`
- `tools/parity/test_x2_scene_services.py`

## Open questions

- XSharp calls Reduce(OpeningLoadInputAt) and Resume(). Its targets 128 and 255 agree with the two pause arguments. The managed envelope schedules a delay (X2 opening baseline 11, resume 2) without reading either cursor or $2142. Capture both sides of the handoff with $0040 busy and a pending reader acknowledgment before treating those delays as universal.
- X2NmiAudioState.AdditionalMasterCycles distinguishes these two accepted commands at 510 from the $F0..$FD class at 478. This branch distinction agrees with the constant load for $2143. The cycle counts are outside the CPU probe.
- The CPU regression releases $0040 on the third simulated resume and checks the pair, the saved $09D1 and the cleared page. It also fills all sixteen slots without draining. W then equals R, a reader sees no work and the next request replaces the first pair. Reachability of this overflow during normal play is unverified.
- The reader test performs the real boot copy, sets both gate bytes and supplies explicit acknowledgments, including wrap from $FF. It measures CPU writes only. The command receiver, interrupt chronology and behavior across game revisions need separate observations.
