# X3 — Neon Tiger actor bridge, entrance gates and handoff to combat

$00:FCB5 (headerless file offset $007CB5). The enemy scan calls this veneer through the word at $00:FADB. The $56 actor keeps primary phase zero through the entrance. Its setup gate, Y movement, landing, roar and meter all precede the first combat update. This joins the existing admission, reaction and combat reviews.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor DP | +$01 | 1 | Primary phase. Setup restores zero. Completion sets two. | `13:DCA2`, `13:DD90`, `13:DE22` |
| Actor DP | +$02 | 1 | Entrance stage 0, 2 or 4. | `13:DCD5`, `13:DD0D`, `13:DD8C`, `13:DE27` |
| Actor DP | +$03 | 1 | Animation substep 0, 2, 4, 6 or 8. | `13:DD8E`, `13:DD93`, `13:DDB6`, `13:DDD7`, `13:DDF4`, `13:DDFD`, `13:DE29` |
| Actor DP | +$05 | 2 | World X after the facing test. | `13:DD68` |
| Actor DP | +$08 | 2 | World Y after relocation, then tested against the probe threshold. | `13:DD71`, `13:DDC5` |
| Actor DP | +$0F | 1 | Negative marker read before animation advancement. | `13:DDE8`, `13:DDF7` |
| Actor DP | +$1C | 2 | Vertical speed $FD00. | `13:DD76` |
| Actor DP | +$20 | 2 | Descriptor offset $ECA1. | `13:DD82` |
| Actor DP | +$27 | 1 | Low seven HP bits, high display flag. | `13:DD46`, `13:DE0C`, `13:DE17` |
| Actor DP | +$30 | 1 | Conditional countdown in phase 06. | `13:DCB7` |
| Actor DP | +$31 | 2 | Transfer table offset. | `13:DD7D` |
| Actor DP | +$33 | 1 | Bit 7 bypasses the countdown. | `13:DCB3` |
| Actor DP | +$39 | 1 | Timer initialized first to ten, then to two for the meter. | `13:DDDB`, `13:DE01`, `13:DE04`, `13:DE0A` |
| WRAM | $0040 | 1 | Busy gate before the floor test. | `13:DD31` |
| WRAM | $0A03 | 1 | Player contact bit 2. | `13:DD36` |
| WRAM | $1F1F | 2 | Current boss slot DP. | `13:DD85` |
| WRAM | $1F54 | 3 | Admission clears three bytes. Completion writes only the first one here. | `13:DD02`, `13:DD05`, `13:DD08`, `13:DE24` |
| WRAM | $1F57 | 1 | Receiver copy from +$28. | `13:DD43` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:FADB` | `B5 FC` | `00` | `00:FCB5` | `00:DD24` | Neon Tiger target at $FA2F + $AC. |
| `00:FCB6` | `A0 DC 13` | encoded | `13:DCA0` | `00:FCB5` | Primary actor dispatcher. |
| `13:DCA7` | `D5 DC` | `13` | `13:DCD5` | `13:DCA4` | 00 entrance. |
| `13:DCA9` | `40 DE` | `13` | `13:DE40` | `13:DCA4` | 02 combat. |
| `13:DCAB` | `8D E3` | `13` | `13:E38D` | `13:DCA4` | 04 defeat. |
| `13:DCAD` | `B3 DC` | `13` | `13:DCB3` | `13:DCA4` | 06 conditional reaction. |
| `13:DCAF` | `BF DC` | `13` | `13:DCBF` | `13:DCA4` | 08 restore combat. |
| `13:DCB1` | `C5 DC` | `13` | `13:DCC5` | `13:DCA4` | 0A reaction bypass. |
| `13:DCDA` | `E0 DC` | `13` | `13:DCE0` | `13:DCD7` | 00 stage and room gate. |
| `13:DCDC` | `31 DD` | `13` | `13:DD31` | `13:DCD7` | 02 wait for task and floor. |
| `13:DCDE` | `93 DD` | `13` | `13:DD93` | `13:DCD7` | 04 presentation and meter. |
| `13:DDA4` | `AE DD` | `13` | `13:DDAE` | `13:DD95` | 00 choose sequence 0B. |
| `13:DDA6` | `B9 DD` | `13` | `13:DDB9` | `13:DD95` | 02 descend. |
| `13:DDA8` | `E8 DD` | `13` | `13:DDE8` | `13:DD95` | 04 landing. |
| `13:DDAA` | `F7 DD` | `13` | `13:DDF7` | `13:DD95` | 06 roar. |
| `13:DDAC` | `04 DE` | `13` | `13:DE04` | `13:DD95` | 08 HP fill. |
| `13:DCBC` | `3F DB 02` | encoded | `02:DB3F` | `13:DCBB` | Reaction consumer. |
| `13:DD3E` | `5C E1 02` | encoded | `02:E15C` | `13:DD3D` | Actor initialization. |
| `13:DD5D` | `3F E1 02` | encoded | `02:E13F` | `13:DD5C` | Face the player. |
| `13:DD99` | `36 D6 02` | encoded | `02:D636` | `13:DD98` | Viewport check. |
| `13:DD9D` | `4A B9 04` | encoded | `04:B94A` | `13:DD9C` | Advance script. |
| `13:DDA1` | `A2 BC 04` | encoded | `04:BCA2` | `13:DDA0` | Submit actor. |
| `13:DDB1` | `67 B9 04` | encoded | `04:B967` | `13:DDB0` | Select falling sequence. |
| `13:DDBA` | `8E D7 02` | encoded | `02:D78E` | `13:DDB9` | Integrate velocity. |
| `13:DDCC` | `F7 C0 04` | encoded | `04:C0F7` | `13:DDCB` | Terrain check. |
| `13:DDE4` | `67 B9 04` | encoded | `04:B967` | `13:DDE3` | Select landing. |
| `13:DDEF` | `67 B9 04` | encoded | `04:B967` | `13:DDEE` | Select roar. |
| `13:DE1C` | `2B 80 01` | encoded | `01:802B` | `13:DE1B` | Post meter tick. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:DD20

Ordinary enemy scan, after previous-position maintenance

```asm
; Source    M   X   Instruction       Interpretation
00:DD20   8   8   LDA $0A           ; M=X=8, D is the current actor ($0D18 tested), DBR=$06. ID $56 produces byte offset $AC.
00:DD22   8   8   ASL A
00:DD23   8   8   TAX
00:DD24   8   8   JMP ($FA2F,X)     ; Jump through a local word. The outer JSR already left a near return address.
```

### 00:FCB5

Bridge between banks

```asm
; Source    M   X   Instruction       Interpretation
00:FCB5   8   8   JSL $13DCA0       ; Long call into bank $13. The actor can tail-call a service that returns long.
00:FCB9   8   8   RTS               ; Return to the enemy scan. It reasserts byte widths before reading the next record.
```

### 13:DCA0

Phase table edges

```asm
; Source    M   X   Instruction       Interpretation
13:DCA0   8   8   SEP #$30          ; Byte widths are forced here. The primary index at +$01 is distinct from the entrance step.
13:DCA2   8   8   LDX $01
13:DCA4   8   8   JMP ($DCA7,X)
```

### 13:DCB3

Injected phase 06 branch

```asm
; Source    M   X   Instruction       Interpretation
13:DCB3   8   8   LDA $33
13:DCB5   8   8   BMI $13:DCBB      ; Negative +$33 reaches the reaction directly without consuming the timer.
13:DCB7   8   8   DEC $30
13:DCB9   8   8   BNE $13:DCD2      ; A still-positive countdown after DEC runs combat code without rewriting the phase.
13:DCBB   8   8   JML $02DB3F       ; The control stops at this destination. No claim that every synthetic flag combination is a valid reaction.
```

### 13:DCBF

Injected phase 08

```asm
; Source    M   X   Instruction       Interpretation
13:DCBF   8   8   LDA #$02          ; Restore phase two before the common combat jump.
13:DCC1   8   8   STA $01
13:DCC3   8   8   BRA $13:DCD2
```

### 13:DCD5

Entrance phases

```asm
; Source    M   X   Instruction       Interpretation
13:DCD5   8   8   LDX $02           ; This table uses +$02 until the meter completion switches primary phase.
13:DCD7   8   8   JMP ($DCDA,X)
```

### 13:DD02

Accepted, after $04:D1CA

```asm
; Source    M   X   Instruction       Interpretation
13:DD02   8   8   STZ $1F54         ; Only accepted paths clear this triplet. The normal live-player branch already posted $9E in $0A7B.
13:DD05   8   8   STZ $1F55
13:DD08   8   8   STZ $1F56
13:DD0B   8   8   LDA #$02
13:DD0D   8   8   STA $02           ; Select preparation before the separate command and possible rematch task at $13:DD0F..DD30.
```

### 13:DD31

Preparation gate and base record

```asm
; Source    M   X   Instruction       Interpretation
13:DD31   8   8   LDA $0040
13:DD34   8   8   BNE $13:DD30      ; While the low byte of $0040 is nonzero, return before the player check.
13:DD36   8   8   LDA $0A03
13:DD39   8   8   BIT #$04          ; Check bit 2 at $0A03, independent of player action $09DA.
13:DD3B   8   8   BEQ $13:DD30
13:DD3D   8   8   JSL $02E15C       ; Read the $56 actor row. The call also temporarily changes primary phase to two.
13:DD41   8   8   LDA $28
13:DD43   8   8   STA $1F57         ; Save the receiver ($19) before the earlier reviewed attribute reset at $13:DD48.
13:DD46   8   8   STZ $27           ; Start the HP display from zero.
```

### 13:DD5C

Facing then relocation

```asm
; Source    M   X   Instruction       Interpretation
13:DD5C   8   8   JSL $02E13F       ; Compare player X minus original marker X as a 16-bit subtraction. N clear sets facing bit 6, including equality.
13:DD60   8   8   REP #$21          ; Word A, byte indices and clear carry.
13:DD62  16   8   LDA #$00D0
13:DD65  16   8   ADC $1E5D         ; Camera left plus 208. Stage 0C can move the actor to the opposite side of the player after the facing test.
13:DD68  16   8   STA $05
13:DD6A  16   8   LDA #$FFE0
13:DD6D  16   8   CLC
13:DD6E  16   8   ADC $1E60         ; Camera top minus 32.
13:DD71  16   8   STA $08
13:DD73  16   8   LDA #$FD00
13:DD76  16   8   STA $1C           ; Negative velocity moves downward at three pixels per visit.
13:DD78  16   8   STZ $1A
13:DD7A  16   8   LDA #$F23C
13:DD7D  16   8   STA $31           ; Install transfer offset $F23C.
13:DD7F  16   8   LDA #$ECA1
13:DD82  16   8   STA $20           ; Install descriptor $06:ECA1.
13:DD84  16   8   TDC
13:DD85  16   8   STA $1F1F         ; Save the actual actor DP.
13:DD88  16   8   SEP #$20
13:DD8A   8   8   LDA #$04
13:DD8C   8   8   STA $02
13:DD8E   8   8   STZ $03
13:DD90   8   8   STZ $01           ; Undo the base primary phase. Remain in entrance, step four, substep zero.
13:DD92   8   8   RTL
```

### 13:DD93

Common presentation pass

```asm
; Source    M   X   Instruction       Interpretation
13:DD93   8   8   LDX $03
13:DD95   8   8   JSR ($DDA4,X)     ; +$03 selects a near subroutine in this bank.
13:DD98   8   8   JSL $02D636       ; Run the common viewport check, then advance the current animation and tail to submission.
13:DD9C   8   8   JSL $04B94A       ; Marker bits loaded here become available to the subroutine on the next pass.
13:DDA0   8   8   JML $04BCA2
```

### 13:DDAE

Start descent sequence

```asm
; Source    M   X   Instruction       Interpretation
13:DDAE   8   8   LDA #$0B          ; This visit selects $0B and increments the substep. No descent yet.
13:DDB0   8   8   JSL $04B967
13:DDB4   8   8   LDA #$02
13:DDB6   8   8   STA $03
13:DDB8   8   8   RTS
```

### 13:DDB9

Motion and landing

```asm
; Source    M   X   Instruction       Interpretation
13:DDB9   8   8   JSL $02D78E       ; Integrate velocity before checking the camera-relative threshold.
13:DDBD   8   8   REP #$21
13:DDBF  16   8   LDA $1E60
13:DDC2  16   8   ADC #$0098
13:DDC5  16   8   CMP $08           ; Take N from camera Y + 152 minus current integer Y.
13:DDC7  16   8   SEP #$20
13:DDC9   8   8   BPL $13:DDE7      ; At equality skip the terrain probe. Normal descent first reaches it at relative Y=154.
13:DDCB   8   8   JSL $04C0F7
13:DDCF   8   8   LDA $2B
13:DDD1   8   8   BIT #$04          ; The adjusted body must report a floor.
13:DDD3   8   8   BEQ $13:DDE7
13:DDD5   8   8   LDA #$04
13:DDD7   8   8   STA $03
13:DDD9   8   8   LDA #$0A
13:DDDB   8   8   STA $39           ; Store ten and four. The later meter transition replaces +$39 with two.
13:DDDD   8   8   LDA #$04
13:DDDF   8   8   STA $3A
13:DDE1   8   8   LDA #$0C
13:DDE3   8   8   JSL $04B967       ; Load sequence $0C before the common animation step.
13:DDE7   8   8   RTS
```

### 13:DDE8

Wait for landing marker

```asm
; Source    M   X   Instruction       Interpretation
13:DDE8   8   8   LDA $0F           ; Negative +$0F changes to sequence two and substep six.
13:DDEA   8   8   BPL $13:DDF6
13:DDEC   8   8   LDA #$02
13:DDEE   8   8   JSL $04B967
13:DDF2   8   8   LDA #$06
13:DDF4   8   8   STA $03
13:DDF6   8   8   RTS
```

### 13:DDF7

Wait for roar marker

```asm
; Source    M   X   Instruction       Interpretation
13:DDF7   8   8   LDA $0F
13:DDF9   8   8   BPL $13:DE03      ; Terminal bit must already be visible on entry.
13:DDFB   8   8   LDA #$08
13:DDFD   8   8   STA $03
13:DDFF   8   8   LDA #$02
13:DE01   8   8   STA $39           ; Initialize the two-visit interval. No HP increase in the same subroutine.
13:DE03   8   8   RTS
```

### 13:DE04

Meter increment

```asm
; Source    M   X   Instruction       Interpretation
13:DE04   8   8   DEC $39           ; Decrement the interval first. Nonzero returns via $13:DE3F.
13:DE06   8   8   BNE $13:DE3F
13:DE08   8   8   LDA #$02
13:DE0A   8   8   STA $39
13:DE0C   8   8   LDA $27
13:DE0E   8   8   AND #$7F
13:DE10   8   8   CMP #$20
13:DE12   8   8   BEQ $13:DE20      ; The low seven bits must already equal 32 for completion.
13:DE14   8   8   INC A
13:DE15   8   8   ORA #$80
13:DE17   8   8   STA $27           ; Store the incremented count with bit 7 set.
13:DE19   8   8   LDA #$15
13:DE1B   8   8   JSL $01802B       ; Queue one command per increment. Command timing only.
13:DE1F   8   8   RTS
```

### 13:DE20

Meter completion before $04:D1EF

```asm
; Source    M   X   Instruction       Interpretation
13:DE20   8   8   LDA #$02
13:DE22   8   8   STA $01
13:DE24   8   8   STA $1F54         ; Primary phase and $1F54 both become two, two visits after displaying $A0.
13:DE27   8   8   STZ $02           ; Clear both substeps. The common tail still executes before combat can begin on another visit.
13:DE29   8   8   STZ $03
13:DE2B   8   8   STZ $3B
13:DE2D   8   8   STZ $3D           ; $13:DE2F then asks $04:D1EF to release the player if it is still in action $1E.
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-neon-tiger.md`
- `docs/parity/native-code/x3/x3-service-04d8cf.md`
- `docs/parity/native-code/x3/x3-event-13.md`
- `docs/parity/native-code/x3/x3-shared-13e3bf.md`
- `docs/parity/native-code/x3/x3-shared-00850f.md`
- `docs/parity/native-code/x3/x3-shared-0084bc.md`
- `docs/parity/native-code/x3/x3-shared-02ddfe.md`
- `docs/bosses/review/neon-tiger/README.md`
- `XSharp.Bosses.X3/NeonTiger.cs`
- `XSharp.Bosses.X3/Controllers/NeonTigerControl.cs`
- `XSharp.Tests/X3NeonTigerControlTests.cs`

## Open questions

- Regression. test_x3_dispatch_boundaries.py admits stage 08 marker 107 at (7632,1408) into $0D18 with camera (7424,1280). t0 posts $9E, t1 relocates to Y=1248 and t2 begins the falling sequence. Floor checks run t64..68. On t68 the native map resolves to Y=1447. Landing and roar show negative markers at t77 and t127, acted on at t78 and t128. The 32 increments occur t130..192 on even visits. t194 enters combat and requests $80. Player visits consuming the two requests give action words $041E and $0200.
- The actor scan runs with no competing entities. The player only visits on each request and its floor is supplied. $00:83D5 is intercepted at the command boundary. Transfer duration, real task scheduling, path to the room, graphics and audio are outside this count.
- Admission controls. An already cleared ordinary room completes immediately. Stage 0C marker 61 at (2944,1152) ignores the ordinary clear flag but checks $1FE0=$0B and action zero. With those conditions met, manually release the task and then supply floor contact. Equality with player X sets facing bit 6 before relocation to X=3024. Separate injected phase 06 and 08 records stop before the reaction or combat consumer.
- XSharp. The recorded Neon Tiger smoke places admission, descent, filling and combat at 296, 298, 424 and 490, the same 0, 2, 128 and 194 relative visits. NeonTigerControl also accepts IntroBusy and rematch fields. The reviewed NeonTiger actor input initializer does not populate them. The controls test those native branches directly. Verify the runtime owner of the rematch and resource waits before inferring a visible difference.
