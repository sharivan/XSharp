# X2 — Crystal Snail attached and detached falls, floor-latched landing and idle return

Entry `$07:BA2D` at file offset `$03BA2D` in the unheadered image. X2 USA. D selects type 3 ID $1D and DBR=$06. The actor wrapper at $00:D211 copies integer X and Y to +$22 and +$24 and clears the display sign before each byte-width dispatch. The shared $07:BE9B gate chooses action twelve when the previous collision byte has no floor. Setup clears horizontal velocity. Every falling turn reads the prior floor flag before deciding to integrate. The first grounded turn changes programs and queues command nine without another movement. The attached and detached forms use different animation pairs.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 ID $1D at D | +$02 | 1 | Even action reset to idle. | `07:BA77` |
| Type 3 ID $1D at D | +$03 | 1 | Setup, falling and landing phase. | `07:BA2D`, `07:BA3A`, `07:BA57`, `07:BA79` |
| Type 3 ID $1D at D | +$0F | 1 | Bit seven completes landing. | `07:BA73` |
| Type 3 ID $1D at D | +$1A | 2 | Horizontal velocity stopped on setup. | `07:BA3E` |
| Type 3 ID $1D at D | +$2B | 1 | Prior floor flag in bit two. | `07:BA4F` |
| Type 3 ID $1D at D | +$3A | 1 | Separation sign selects both programs independently. | `07:BA44`, `07:BA61` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:B6B2` | `2D BA` | `07` | `07:BA2D` | `07:B5E5` | Combat offset $0C selects fall. |
| `07:BA32` | `38 BA` | `07` | `07:BA38` | `07:BA2F` | Fall offset $00. |
| `07:BA34` | `4F BA` | `07` | `07:BA4F` | `07:BA2F` | Fall offset $02. |
| `07:BA36` | `73 BA` | `07` | `07:BA73` | `07:BA2F` | Fall offset $04. |
| `07:BA4B` | `90 C6 08` | encoded | `08:C690` | `07:BA4A` | Initialize the chosen program without movement. |
| `07:BA5C` | `1E 85 00` | encoded | `00:851E` | `07:BA5B` | Queue landing command nine. |
| `07:BA68` | `90 C6 08` | encoded | `08:C690` | `07:BA67` | Start the landing animation and return immediately. |
| `07:BA6D` | `19 D9 00` | encoded | `00:D919` | `07:BA6C` | Apply acceleration and advance position. |
| `07:BA71` | `8E BD` | `07` | `07:BD8E` | `07:BA70` | Tail call the high-byte vertical speed limiter. |
| `07:BA7C` | `73 C6 08` | encoded | `08:C673` | `07:BA7B` | Advance the current animation even on the idle transition. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:B5E5

Connect the reviewed action word to the existing combat dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
07:B5E5   8   8   JSR ($B6A6,X)     ; X holds the even action byte. The body returns to the common contact pass.
```

### 07:BA2D

Dispatch the three fall phases.

```asm
; Source    M   X   Instruction       Interpretation
07:BA2D   8   8   LDX $03           ; Load the even phase.
07:BA2F   8   8   JMP ($BA32,X)     ; Jump through the local words.
```

### 07:BA38

Clear horizontal speed and select the falling program.

```asm
; Source    M   X   Instruction       Interpretation
07:BA38   8   8   LDA #$02
07:BA3A   8   8   STA $03           ; Store phase two.
07:BA3C   8   8   REP #$20          ; Widen A.
07:BA3E  16   8   STZ $1A           ; Stop the full horizontal component.
07:BA40  16   8   SEP #$20          ; Restore byte A.
07:BA42   8   8   LDA #$03          ; Default to animation three.
07:BA44   8   8   BIT $3A           ; Separation is bit seven.
07:BA46   8   8   BPL $07:BA4A      ; An attached body keeps the default.
07:BA48   8   8   LDA #$0F          ; A detached body selects fifteen.
07:BA4A   8   8   JSL $08C690       ; Initialize the chosen program without movement.
07:BA4E   8   8   RTS
```

### 07:BA4F

Landing consumes the prior floor bit before gravity.

```asm
; Source    M   X   Instruction       Interpretation
07:BA4F   8   8   LDA $2B           ; Read the preceding collision byte.
07:BA51   8   8   BIT #$04          ; Test bit two.
07:BA53   8   8   BEQ $07:BA6C      ; A clear floor flag allows integration.
07:BA55   8   8   LDA #$04
07:BA57   8   8   STA $03           ; Select phase four.
07:BA59   8   8   LDA #$09
07:BA5B   8   8   JSL $00851E       ; Queue landing command nine.
07:BA5F   8   8   LDA #$01          ; Default to animation one.
07:BA61   8   8   BIT $3A           ; Test separation again.
07:BA63   8   8   BPL $07:BA67      ; An attached body keeps the default.
07:BA65   8   8   LDA #$0D          ; Select thirteen for the detached form.
07:BA67   8   8   JSL $08C690       ; Start the landing animation and return immediately.
07:BA6B   8   8   RTS
```

### 07:BA6C

No floor. Integrate before limiting speed.

```asm
; Source    M   X   Instruction       Interpretation
07:BA6C   8   8   JSL $00D919       ; Apply acceleration and advance position.
07:BA70   8   8   JMP $BD8E         ; Tail call the high-byte vertical speed limiter.
```

### 07:BA73

Consume the landing marker and advance once.

```asm
; Source    M   X   Instruction       Interpretation
07:BA73   8   8   LDA $0F           ; Read the current marker.
07:BA75   8   8   BPL $07:BA7B      ; A nonnegative marker only advances animation.
07:BA77   8   8   STZ $02           ; Select idle.
07:BA79   8   8   STZ $03           ; Reset local phase.
07:BA7B   8   8   JSL $08C673       ; Advance the current animation even on the idle transition.
07:BA7F   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-boss-damage.md`
- `docs/parity/native-code/x2/x2-shared-07bd72.md`
- `docs/parity/native-code/x2/x2-shared-07bd97.md`
- `docs/parity/native-code/x2/x2-shared-07bdb4.md`
- `docs/parity/native-code/x2/x2-crystal-snail.md`
- `docs/parity/native-code/x2/x2-service-07bdc6.md`
- `docs/parity/native-code/x2/x2-service-00da22.md`
- `docs/parity/native-code/x2/x2-shared-07be83.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-12.md`
- `docs/parity/native-code/x2/x2-terrain-slopes.md`
- `MegaEDXCore/Research/mmx2-crystal-snail.json`
- `docs/bosses/encounters/X2-CrystalSnail.md`
- `docs/bosses/review/X2-CrystalSnail.md`
- `docs/bosses/review/crystal-snail/README.md`
- `docs/bosses/review/crystal-snail/Contact.md`
- `docs/bosses/review/crystal-snail/Timing.md`
- `docs/bosses/review/crystal-snail/Shell.md`
- `XSharp.Bosses.X2/Controllers/CrystalSnailContact.cs`
- `XSharp.Tests/X2CrystalSnailContactTests.cs`
- `XSharp.Bosses.X2/Controllers/CrystalSnailControl.cs`
- `XSharp.Bosses.X2/Controllers/CrystalSnailTerrain.cs`
- `XSharp.Bosses.X2/CrystalSnail.cs`
- `XSharp.Tests/X2CrystalSnailTerrainTests.cs`
- `XSharp.Tests/X2CrystalSnailControlTests.cs`
- `docs/parity/native-code/x2/x2-pool-fa37-0b.md`
- `docs/parity/native-code/x2/x2-pool-fa37-0c.md`
- `docs/parity/native-code/x2/x2-service-08c9b8.md`
- `docs/parity/native-code/x2/x2-shared-07c021.md`
- `docs/bosses/review/crystal-snail/Projectiles.md`
- `XSharp.Bosses.X2/CrystalSnailShot.cs`
- `docs/parity/native-code/x2/x2-shared-07be9b.md`
- `tools/parity/test_x2_bank07_snail_actions.py`

## Open questions

- The normal slow-time trace leaves $07:BB45 in action twelve on t189 and enters phase two at t190. A separate phase test starts group $2E directly at Y=640 and incident horizontal speed one. It injects the floor flag after one gravity step to compare both forms. With a vertical acceleration of 64, the first move leaves Y=640+64/256, speed −64. Setting the previous floor flag leaves that fraction and speed untouched on landing.
- In the direct test the initial pose indices are 131 and 163, landing 129 and 161 for attached and detached respectively. Twelve further program visits assert bit seven in both cases. The following call clears action and phase, then advances once. CrystalSnailControl.Fight uses the same program pairs and pre-movement check. Timing a floor contact against a moving player or a modified foreground remains outside these controls.
