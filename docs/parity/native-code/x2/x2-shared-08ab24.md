# X2 — Stage 07 checkpoint 4 • action $64 window, message gates and exit

Entry `$08:AB24` at file offset `$042B24` in the unheadered image. X2 USA. $00:A561 selects stage 7 and checkpoint 4, clears $1FAE at $00:A57D and gives the player one initializer visit before setup. The second $00:A59D pass reaches $08:AAB1 with D=$09D8, DBR=$06, M8/X8, binary arithmetic, player (7952,1174) and camera (7680,1040). The three direct actors already listed in the $44 and $28 reviews initialize in the following $00:D008 scan within that pass. After $08:AB08, both success and failure start a main-screen window. Action setup invokes the reviewed $08:AB58 message registration and overrides $1F48 to one. Every later active visit runs $08:A9D9 once, including both polling states and the last visit. With initial velocity ($FF00,0), $00:D9AF moves one pixel left before camera clamping. The closing compare continues on equality and signals $1F36 on the first crossing.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player at D | +$03 | 1 | Even action step. The dispatch index is the raw byte. | `08:AB82`, `08:AB96`, `08:ABB9`, `08:ABC5`, `08:ABE0` |
| Player at D | +$1A | 2 | Signed horizontal increment in 1/256 pixel units. | `08:AB33` |
| Player at D | +$1C | 2 | Signed vertical increment. Negation every second visit preserves the initialized zero. | `08:AB28` |
| Player at D | +$8B | 1 | Two-visit vertical phase counter at $08:A9D9. | `08:AB56` |
| Player at D | +$91 | 1 | Left edge in screen pixels. | `08:AB48`, `08:AB68`, `08:AB7A`, `08:AB87`, `08:ABAC`, `08:ABAE`, `08:ABCA`, `08:ABCC`, `08:ABDA` |
| Player at D | +$92 | 1 | Right edge in screen pixels. | `08:AB4F`, `08:AB6E`, `08:AB75`, `08:ABA5`, `08:ABA7`, `08:ABD1`, `08:ABD3`, `08:ABD8` |
| Low WRAM | $0060 | 1 | Task slot 3. Zero indicates retirement. | `08:ABBE` |
| Low WRAM | $00C5 | 1 | First selection shadow published at $7E:210B. | `08:AB39` |
| Low WRAM | $00C8 | 1 | Third selection shadow published at $7E:2115. | `08:AB3E` |
| Low WRAM | $1E84 | 2 | Player offset used by the camera. | `08:AB2D`, `08:AB9D` |
| Low WRAM | $1F50 | 1 | Message command value. The worker also clears it at retirement. | `08:AB8F` |
| Low WRAM | $1F36 | 1 | Scene exit sign bit sampled at $00:A59D before the next object pass. | `08:ABE4` |
| PPU | $212E | 1 | TMW selects main-screen layers for window masking. | `08:AB43` |
| PPU | $2126 | 1 | WH0 left boundary of window 1. | `08:AB4A`, `08:AB89`, `08:ABB0`, `08:ABCE` |
| PPU | $2127 | 1 | WH1 right boundary of window 1. | `08:AB51`, `08:AB77`, `08:ABA9`, `08:ABD5` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:AAB8` | `68 AB` | `08` | `08:AB68` | `08:AAB3` | Offset $02. Raise the left edge and reduce the right. |
| `08:AABA` | `8F AB` | `08` | `08:AB8F` | `08:AAB3` | Offset $04. Await a nonzero message signal. |
| `08:AABC` | `A5 AB` | `08` | `08:ABA5` | `08:AAB3` | Offset $06. Translate both edges. |
| `08:AABE` | `BE AB` | `08` | `08:ABBE` | `08:AAB3` | Offset $08. Await worker retirement. |
| `08:AAC0` | `CA AB` | `08` | `08:ABCA` | `08:AAB3` | Offset $0A. Close to a strict crossing. |
| `08:AAC2` | `EA AB` | `08` | `08:ABEA` | `08:AAB3` | Offset $0C. Return idle. |
| `08:AB8D` | `D9 A9` | `08` | `08:A9D9` | `08:AB8C` | Continue through oscillator and motion, with no next-phase fallthrough. |
| `08:ABA3` | `D9 A9` | `08` | `08:A9D9` | `08:ABA2` | Polling still consumes a movement. |
| `08:ABBC` | `D9 A9` | `08` | `08:A9D9` | `08:ABBB` | Continue even on the last translation. |
| `08:ABC8` | `D9 A9` | `08` | `08:A9D9` | `08:ABC7` | Keep moving throughout the wait. |
| `08:ABE8` | `D9 A9` | `08` | `08:A9D9` | `08:ABE7` | Finish the crossing visit with the usual movement. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:AAB3

One shared dispatch instruction anchors the six continuation words. The preceding LDX +$03 and offset zero are in x2-pool-f653-44.

```asm
; Source    M   X   Instruction       Interpretation
08:AAB3   8   8   JMP ($AAB6,X)     ; Use byte offsets in bank $08. No bounds check or scaling occurs here.
```

### 08:AB24

Normalize the allocator exit. Success enters M16/X16 and exhaustion M8/X16. Both encodings converge after REP.

```asm
; Source    M   X   Instruction       Interpretation
08:AB24  16  16   SEP #$10          ; Truncate both index registers on either path.
08:AB26  16   8   REP #$20          ; Force word stores even on the failure edge.
08:AB28  16   8   STZ $1C           ; Clear the vertical increment before the phase oscillator.
08:AB2A  16   8   LDA #$00C0
08:AB2D  16   8   STA $1E84         ; First camera offset in pixels.
08:AB30  16   8   LDA #$FF00
08:AB33  16   8   STA $1A           ; Signed 8.8 horizontal rate of minus one.
08:AB35  16   8   SEP #$20          ; Resume M8/X8.
08:AB37   8   8   LDA #$33
08:AB39   8   8   STA $00C5         ; W12SEL shadow enables inverted window 1 for BG1 and BG2.
08:AB3C   8   8   LDA #$03
08:AB3E   8   8   STA $00C8         ; WOBJSEL shadow selects the same OBJ window.
08:AB41   8   8   LDA #$13
08:AB43   8   8   STA $212E         ; TMW selects BG1, BG2 and OBJ directly.
08:AB46   8   8   LDA #$00
08:AB48   8   8   STA $91
08:AB4A   8   8   STA $2126         ; WH0 receives zero after the player copy.
08:AB4D   8   8   LDA #$FF
08:AB4F   8   8   STA $92
08:AB51   8   8   STA $2127         ; WH1 receives 255 after the player copy.
08:AB54   8   8   LDA #$02
08:AB56   8   8   STA $8B           ; Reload the two-visit oscillator and fall into $08:AB58.
```

### 08:AB68

Phase 2 samples both old edges before moving the left edge.

```asm
; Source    M   X   Instruction       Interpretation
08:AB68   8   8   LDA $91
08:AB6A   8   8   CMP #$60
08:AB6C   8   8   BCC $08:AB7A      ; Carry clear skips the right edge while the old left is under 96.
08:AB6E   8   8   LDA $92
08:AB70   8   8   CMP #$E0
08:AB72   8   8   BEQ $08:AB7A      ; Equality alone stops right motion. An injected 223 still decrements.
08:AB74   8   8   DEC A
08:AB75   8   8   STA $92
08:AB77   8   8   STA $2127         ; Publish WH1 before any WH0 change.
08:AB7A   8   8   LDA $91
08:AB7C   8   8   CMP #$80
08:AB7E   8   8   BNE $08:AB86      ; Advance phase only on exact old left 128.
08:AB80   8   8   LDA #$04
08:AB82   8   8   STA $03           ; Leave WH0 unchanged on this visit.
08:AB84   8   8   BRA $08:AB8C      ; Join the motion tail.
```

### 08:AB86

Ordinary left-edge increment and shared phase 2 exit.

```asm
; Source    M   X   Instruction       Interpretation
08:AB86   8   8   INC A
08:AB87   8   8   STA $91
08:AB89   8   8   STA $2126         ; Publish the new left coordinate.
08:AB8C   8   8   JMP $A9D9         ; Continue through oscillator and motion, with no next-phase fallthrough.
```

### 08:AB8F

Phase 4 holds the edges until the worker sets a nonzero value.

```asm
; Source    M   X   Instruction       Interpretation
08:AB8F   8   8   LDA $1F50
08:AB92   8   8   BEQ $08:ABA2      ; Z=1 skips the phase and camera writes.
08:AB94   8   8   LDA #$06
08:AB96   8   8   STA $03           ; Phase 6 starts next visit.
08:AB98   8   8   REP #$20
08:AB9A  16   8   LDA #$0060
08:AB9D  16   8   STA $1E84         ; Replace 192 with 96 in one word.
08:ABA0  16   8   SEP #$20
08:ABA2   8   8   JMP $A9D9         ; Polling still consumes a movement.
```

### 08:ABA5

Phase 6 translates both edges left by one.

```asm
; Source    M   X   Instruction       Interpretation
08:ABA5   8   8   DEC $92
08:ABA7   8   8   LDA $92
08:ABA9   8   8   STA $2127         ; Publish the decremented right first.
08:ABAC   8   8   DEC $91
08:ABAE   8   8   LDA $91
08:ABB0   8   8   STA $2126         ; Then publish the decremented left.
08:ABB3   8   8   CMP #$20
08:ABB5   8   8   BNE $08:ABBB      ; Test the new low byte for equality to 32.
08:ABB7   8   8   LDA #$08
08:ABB9   8   8   STA $03           ; Enter phase 8 for the next call.
08:ABBB   8   8   JMP $A9D9         ; Continue even on the last translation.
```

### 08:ABBE

Phase 8 polls an absolute address under a nonzero direct page.

```asm
; Source    M   X   Instruction       Interpretation
08:ABBE   8   8   LDA $0060         ; Read task state at $0060, independent of the player base.
08:ABC1   8   8   BNE $08:ABC7      ; Every nonzero state holds.
08:ABC3   8   8   LDA #$0A
08:ABC5   8   8   STA $03           ; Advance after worker retirement.
08:ABC7   8   8   JMP $A9D9         ; Keep moving throughout the wait.
```

### 08:ABCA

Phase $0A closes in the opposite write order.

```asm
; Source    M   X   Instruction       Interpretation
08:ABCA   8   8   INC $91
08:ABCC   8   8   LDA $91
08:ABCE   8   8   STA $2126         ; Publish the incremented left first.
08:ABD1   8   8   DEC $92
08:ABD3   8   8   LDA $92
08:ABD5   8   8   STA $2127         ; Then publish the decremented right.
08:ABD8   8   8   LDA $92
08:ABDA   8   8   CMP $91
08:ABDC   8   8   BCS $08:ABE7      ; Carry set includes equality. Compare right against left unsigned.
08:ABDE   8   8   LDA #$0C
08:ABE0   8   8   STA $03           ; Select the idle suffix on the first strict crossing.
08:ABE2   8   8   LDA #$80
08:ABE4   8   8   STA $1F36         ; Signal the outer phase before this final movement.
08:ABE7   8   8   JMP $A9D9         ; Finish the crossing visit with the usual movement.
```

### 08:ABEA

Phase $0C local idle exit. The enclosing scene normally changes first.

```asm
; Source    M   X   Instruction       Interpretation
08:ABEA   8   8   RTS               ; Return without another motion call.
```

## Sources

- `docs/parity/native-code/x2/x2-additional-checkpoints-07.md`
- `docs/parity/native-code/x2/x2-shared-00a58e.md`
- `docs/parity/native-code/x2/x2-pool-f653-44.md`
- `docs/parity/native-code/x2/x2-pool-f653-28.md`
- `docs/parity/native-code/x2/x2-shared-00ea07.md`
- `docs/parity/native-code/x2/x2-shared-00859d.md`
- `docs/parity/native-code/x2/x2-pool-f653-0a.md`
- `docs/parity/native-code/x2/x2-camera-scroll.md`
- `tools/parity/native_dialogue_programs.py`
- `tools/parity/test_x2_crab_rematch.py`
- `XSharp.Tests/X2CheckpointTeleportTests.cs`
- `XSharp.LevelSandbox/Assets/Levels/X2/07.xlevel`
- `tools/parity/test_x2_bank08_window.py`

## Open questions

- Regression starts at $00:A556 with $D1=6, $D2=4. $1FAE=5 injected after the clear selects action $44, checkpoint 3 injected at startup selects $22. The normal pair selects $64. With room in the pool, $14/04, $44/00 and $28 occupy $1818, $1838 and $1858. Nonzero ownership in both $1FD0 nibbles plus nonzero $1FD3 suppresses the middle actor on the same scan. Varying free space from zero through three preserves the window and the untouched +$0B of the third allocation.
- Count movements from one after setup. The right edge changes on 97..127. Left reaches 128 on 128 and phase 4 starts on 129. A nonzero $1F50 starts phase 6. Its 96 decrements leave [32,128]. A zero task byte starts phase $0A. Move 48 of that phase produces [80,80]. Move 49 writes [81,79] and then $1F36=$80 before motion. $00:A59D sees that sign on the next pass, clears $B4 and switches to phase 4 without $CE73 or $D25A.
- The isolated $00:E6B3 worker runs selector $E0 at scroll increment 1. $00:E99E assigns zero after one wait and one after 4272 waits without buttons, 3000 with $0A0E word $0080 or $1000. Retirement takes 8049, 5033 or 4594 waits respectively. These are worker wait units with the queue drained. The ordinary dialogue catalogue uses increment 2.
- One bounded pairing assumes one player call per wait and slot $30 before $60. Feed only the no-button worker gates on movements 4273 and 8050. The probe executes each action visit and samples full object and camera passes near boundaries, recentering the camera before each group. The primary $44 sees equality at player X=3840 and creates its linked slot at X=3839 on movement 4113. The new $1878 runs in that scan. On movements 5137, 5138 and 5139 primary X reaches zero, wraps to $FFFC and the primary retires. The linked slot remains active with X=$FFFC in the sampled retirement pass. $00:E0CC clamps player X at 8 before the crossing on movement 8099.
- The loader uses decoded foreground data and the same presentation and command hooks as test_x2_crab_rematch. The probe runs the relocated selector publication $7E:2109 and records CPU writes. Scheduler wall time, interruptions, final pixels, unsampled scene objects and a route to the initial scene from reset remain open.
- XSharp.Tests/X2CheckpointTeleportTests.cs checks the delay in each shipped checkpoint record. The reviewed 07.xlevel directory exposes 0..2. Checkpoint 4 is an explicit scene input. Preserve its startup action, actor order and message-driven exit when implementing this sequence. This test supplies no evidence for a new playable restart or for matching behavior in X1 or X3.
