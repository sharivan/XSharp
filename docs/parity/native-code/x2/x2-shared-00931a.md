# X2 — Opening task at slot one, fixed-color rise, hold and descent

Entry `$00:931A` at file offset `$00131A` in the unheadered image. The final timer at $07:820C installs $931A with X=$10 via the long registration entry $00:81AC. It clears $0A5E only after registration. This task uses D=0, DBR=$06, M8/X8, incrementing three fixed-color bytes together from zero to 31. It yields before checking the first component on every step. After a label and one palette and transfer request it changes the main-screen mask and requests 31 counts at peak. The descending loop yields even after writing zero. Its final branch tail-jumps to task retirement at $8157 with A.low=0, N=0 and Z=1 on the uninterrupted path.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $0040 | 4 | Slot-one header and task address installed by the long registration entry. | `07:821E`, `07:8221`, `07:8223` |
| Low WRAM | $0A5E | 1 | Cleared after slot registration. | `07:8229` |
| Low WRAM | $00C9 | 2 | CGWSEL and CGADSUB shadows initialized to zero and $3F. | `00:9330`, `00:9333` |
| Low WRAM | $00CB | 3 | Fixed-color components, published later with distinct component masks. Only the first controls iteration. | `00:9325`, `00:9328`, `00:932B`, `00:9336`, `00:9339`, `00:933C`, `00:9342`, `00:935D`, `00:9360`, `00:9363`, `00:9369` |
| Low WRAM | $00C1 | 1 | TM shadow, changed to $13 just before the long hold. | `00:9355` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:821F` | `1A 93` | `00` | `00:931A` | `07:821E` | Bank-zero task entry published by $00:81AC. |
| `07:8224` | `AC 81 00` | encoded | `00:81AC` | `07:8223` | Store the entry at $0042 and initialize $0040..41. |
| `00:931D` | `1E 85 00` | encoded | `00:851E` | `00:931C` | Submit CPU-side spatial request $1D. |
| `00:9321` | `5F 81` | `00` | `00:815F` | `00:9320` | Yield before changing the color state. |
| `00:9340` | `5F 81` | `00` | `00:815F` | `00:933F` | Yield after the write, including at level 31. |
| `00:934C` | `65 86 00` | encoded | `00:8665` | `00:934B` | Request text selector one. |
| `00:9350` | `51 92 00` | encoded | `00:9251` | `00:934F` | Short palette and transfer adapter with one embedded yield. |
| `00:935B` | `6B 81` | `00` | `00:816B` | `00:935A` | Hold for 31 scheduler counts. |
| `00:9367` | `5F 81` | `00` | `00:815F` | `00:9366` | Yield even for the final zero. |
| `00:936F` | `57 81` | `00` | `00:8157` | `00:936E` | Release the current task with a tail transfer. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:821C

Existing timer continuation, included to verify the installed task word.

```asm
; Source    M   X   Instruction       Interpretation
07:821C   8   8   REP #$20          ; Widen A for the full bank-zero task address.
07:821E  16   8   LDA #$931A        ; Word $931A.
07:8221  16   8   LDX #$10          ; Byte index $10 selects task one.
07:8223  16   8   JSL $0081AC       ; Store the entry at $0042 and initialize $0040..41.
07:8227  16   8   SEP #$20          ; Restore M8.
07:8229   8   8   STZ $0A5E         ; Clear the opening handoff byte after registration.
```

### 00:931A

Setup and synchronized rising components.

```asm
; Source    M   X   Instruction       Interpretation
00:931A   8   8   LDA #$1D
00:931C   8   8   JSL $00851E       ; Submit CPU-side spatial request $1D.
00:9320   8   8   JSR $815F         ; Yield before changing the color state.
00:9323   8   8   LDA #$E0          ; Load $E0, but the next three STZ instructions store zero independently of A.
00:9325   8   8   STZ $00CB         ; Clear all three COLDATA component shadows.
00:9328   8   8   STZ $00CC
00:932B   8   8   STZ $00CD
00:932E   8   8   LDA #$3F
00:9330   8   8   STA $00CA         ; Select $3F in CGADSUB.
00:9333   8   8   STZ $00C9         ; Clear CGWSEL.
00:9336   8   8   INC $00CB         ; Advance all components once per iteration.
00:9339   8   8   INC $00CC
00:933C   8   8   INC $00CD
00:933F   8   8   JSR $815F         ; Yield after the write, including at level 31.
00:9342   8   8   LDA $00CB         ; Reload only the first component.
00:9345   8   8   CMP #$1F
00:9347   8   8   BNE $00:9336      ; Equality with $1F ends the loop.
```

### 00:9349

Peak setup, timed hold, descent and retirement.

```asm
; Source    M   X   Instruction       Interpretation
00:9349   8   8   LDA #$01
00:934B   8   8   JSL $008665       ; Request text selector one.
00:934F   8   8   JSL $009251       ; Short palette and transfer adapter with one embedded yield.
00:9353   8   8   LDA #$13
00:9355   8   8   STA $00C1         ; Publish main-screen mask $13.
00:9358   8   8   LDA #$1F
00:935A   8   8   JSR $816B         ; Hold for 31 scheduler counts.
00:935D   8   8   DEC $00CB         ; Decrement all three components.
00:9360   8   8   DEC $00CC
00:9363   8   8   DEC $00CD
00:9366   8   8   JSR $815F         ; Yield even for the final zero.
00:9369   8   8   LDA $00CB         ; Test the first component directly.
00:936C   8   8   BNE $00:935D
00:936E   8   8   JMP $8157         ; Release the current task with a tail transfer.
```

## Sources

- `docs/parity/native-code/x2/x2-shared-00885b.md`
- `docs/parity/native-code/x2/x2-shared-078000.md`
- `docs/parity/native-code/x2/x2-shared-0081bd.md`
- `docs/parity/native-code/x2/x2-service-00851e.md`
- `docs/parity/native-code/x2/x2-interrupts.md`
- `tools/parity/native_notes/x2-shared-009248.json`
- `XSharp.Gameplay.X2/X2NormalNmiWorkPlanner.cs`
- `XSharp/Engine/Demos/X2StageOpening.cs`
- `tools/parity/test_x2_bank00_title.py`

## Open questions

- Regression registers the real task, starts it through the installed word and logs the three shadows at every intercepted wait. The first wait precedes setup. Thirty-one rising steps are followed by one yield inside the transfer adapter, a 31-count hold and 31 descending steps. The uninterrupted sum is 95 scheduler counts including the initial one. The request, text and palette calls are intercepted. The list selector and the three color stores run natively.
- The X2StageOpening brightness ramp represents a normal stage entrance. This earlier opening task changes the three COLDATA shadows and CGADSUB separately from INIDISP. X2NormalNmiWorkPlanner accounts for ordinary interrupt work, without determining which scheduler visits reach the display.
- Only the first component controls both loops. If a competing writer changes it across a wait, the following equality test can change the iteration count. Confirm ownership and interrupt sampling before treating 95 as a video-frame duration.
