# X3 — Drill Waying shaft extension and the last usable descriptor

$08:C582 (headerless file offset $044582). The shaft in projectile family $14 starts advancing its script on the first integer displacement of the hub. It refreshes the collision pointer every four visits until the hub signals a stop. All 13 isolated placements on the supplied foreground stop with descriptor indices 2 through 5. An artificial empty collision map exposes two extra word reads. They are the start of the hub descriptor. D on the shaft, DBR=$06. The normal entry is M8/X8. The displacement comparison and the entry at $08:C582 are M16/X16.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Shaft | +$01 | 1 | Mode four prevents a later phase override. | `08:C541` |
| Shaft | +$03 | 1 | Phase. Zero waits, four extends, two holds and six collapses. | `08:C526`, `08:C53C`, `08:C554`, `08:C58A`, `08:C5D4` |
| Shaft | +$08 | 2 | Integer Y used for the initial equality check. | `08:C57E` |
| Shaft | +$20 | 2 | Collision descriptor address in DBR. | `08:C5C3` |
| Shaft | +$35 | 1 | Initial count three. Renewed with four on the pointer schedule and 48 on collapse. | `08:C558`, `08:C586`, `08:C5AC`, `08:C5B2` |
| Shaft | +$39 | 1 | Next index during extension, retained index after stop. | `08:C5B4`, `08:C5BC`, `08:C5D0` |
| Shaft | +$3E | 2 | Direct link to the hub record. | `08:C549`, `08:C575`, `08:C5C9` |
| Hub X | +$39 | 1 | The hub observed the bit in vibration phase eight. | `08:C5CB` |
| Hub X | +$08 | 2 | Current integer Y. | `08:C577` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:C562` | `6A C5` | `08` | `08:C56A` | `08:C53E` | Before displacement. |
| `08:C564` | `95 C5` | `08` | `08:C595` | `08:C53E` | Stopped. Submission only. |
| `08:C566` | `9F C5` | `08` | `08:C59F` | `08:C53E` | Active extension. |
| `08:C568` | `D9 C5` | `08` | `08:C5D9` | `08:C53E` | Collapse and redraw. |
| `08:C531` | `5A DD 04` | encoded | `04:DD5A` | `08:C530` | Player separation. |
| `08:C535` | `30 CA 04` | encoded | `04:CA30` | `08:C534` | Wall contact. |
| `08:C539` | `72 BF 04` | encoded | `04:BF72` | `08:C538` | Vehicle contact. |
| `08:C570` | `DA D5 02` | encoded | `02:D5DA` | `08:C56F` | Initial submission. |
| `08:C58D` | `4A B9 04` | encoded | `04:B94A` | `08:C58C` | First script step. |
| `08:C59B` | `DA D5 02` | encoded | `02:D5DA` | `08:C59A` | Stopped submission. |
| `08:C5A5` | `DA D5 02` | encoded | `02:D5DA` | `08:C5A4` | Active submission. |
| `08:C5A9` | `4A B9 04` | encoded | `04:B94A` | `08:C5A8` | Continuing script. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:D2EF` | `0352EF` | `08:C5C0` | 11 | 2 | 2 | 22 | Nine ROM descriptor addresses followed by two words of the hub's own collision record. Only the empty-map control reaches the final two reads. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:C526

Read the old collision descriptor before selecting the next one.

```asm
; Source    M   X   Instruction       Interpretation
08:C526   8   8   LDA $03
08:C528   8   8   CMP #$06
08:C52A   8   8   BEQ $08:C53C      ; Collapse phase six bypasses all three contact calls.
08:C52C   8   8   LDA #$80
08:C52E   8   8   STA $2C
08:C530   8   8   JSL $04DD5A       ; Check player separation first.
08:C534   8   8   JSL $04CA30       ; Recheck wall contact.
08:C538   8   8   JSL $04BF72       ; Check vehicle contact before this visit can grow the shaft.
08:C53C   8   8   LDX $03
08:C53E   8   8   JSR ($C562,X)     ; Use the even byte offset in +$03.
```

### 08:C541

Disabled-hub handling follows the selected phase.

```asm
; Source    M   X   Instruction       Interpretation
08:C541   8   8   LDA $01
08:C543   8   8   CMP #$04
08:C545   8   8   BEQ $08:C561      ; An already retiring shaft skips the hub read.
08:C547   8   8   REP #$10
08:C549   8  16   LDX $3E
08:C54B   8  16   LDA $0001,X       ; Mode four on the hub forces phase six and a count of 48.
08:C54E   8  16   CMP #$04
08:C550   8  16   BNE $08:C55A
08:C552   8  16   LDA #$06
08:C554   8  16   STA $03
08:C556   8  16   LDA #$30
08:C558   8  16   STA $35
08:C55A   8  16   LDA $0011,X
08:C55D   8  16   STA $11           ; Copy the hub flags even on that change.
08:C55F   8  16   SEP #$10
08:C561   8   8   RTS
```

### 08:C56A

Wait for the integer gap to differ from 59 pixels.

```asm
; Source    M   X   Instruction       Interpretation
08:C56A   8   8   LDA #$01
08:C56C   8   8   XBA               ; Supply B:A=$0140 to the existing range service.
08:C56D   8   8   LDA #$40
08:C56F   8   8   JSL $02D5DA
08:C573   8   8   REP #$30
08:C575  16  16   LDX $3E
08:C577  16  16   LDA $0008,X
08:C57A  16  16   SEC
08:C57B  16  16   SBC #$003B        ; Subtract 59 from the linked hub Y modulo 65536.
08:C57E  16  16   CMP $08
08:C580  16  16   BEQ $08:C592      ; Z=1 leaves the current script untouched and rejoins the width restore.
```

### 08:C582

First displacement. Initialize once and do the first script step.

```asm
; Source    M   X   Instruction       Interpretation
08:C582  16  16   SEP #$20          ; Narrow A only. X still holds a 16-bit hub address.
08:C584   8  16   LDA #$03
08:C586   8  16   STA $35           ; Three decrements remain before the first table read.
08:C588   8  16   LDA #$04
08:C58A   8  16   STA $03           ; Select extension for the next visit.
08:C58C   8  16   JSL $04B94A       ; Consume the first script tick immediately.
08:C590   8  16   BRA $08:C592
```

### 08:C592

Both the equality branch and the start path restore byte widths.

```asm
; Source    M   X   Instruction       Interpretation
08:C592  16  16   SEP #$30          ; Entry from $08:C580 uses M16/X16. The branch from $08:C590 uses M8/X16. SEP has the same two bytes on both paths.
08:C594   8   8   RTS
```

### 08:C595

A stopped shaft only requests submission.

```asm
; Source    M   X   Instruction       Interpretation
08:C595   8   8   LDA #$01
08:C597   8   8   XBA
08:C598   8   8   LDA #$40
08:C59A   8   8   JSL $02D5DA       ; No script step, index change or decrement in this phase.
08:C59E   8   8   RTS
```

### 08:C59F

Active extension advances the script even between pointer writes.

```asm
; Source    M   X   Instruction       Interpretation
08:C59F   8   8   LDA #$01
08:C5A1   8   8   XBA
08:C5A2   8   8   LDA #$40
08:C5A4   8   8   JSL $02D5DA
08:C5A8   8   8   JSL $04B94A       ; The visual script and collision countdown advance separately.
08:C5AC   8   8   DEC $35
08:C5AE   8   8   BNE $08:C5C5      ; Z=0 still tests for a stop signal.
```

### 08:C5B0

Refresh the descriptor on the fourth visit and every four thereafter.

```asm
; Source    M   X   Instruction       Interpretation
08:C5B0   8   8   LDA #$04
08:C5B2   8   8   STA $35           ; Reload even at the guard value.
08:C5B4   8   8   LDA $39
08:C5B6   8   8   CMP #$0B
08:C5B8   8   8   BEQ $08:C5C5      ; The guard tests equality to eleven. Indices nine and ten can still load words.
08:C5BA   8   8   ASL A
08:C5BB   8   8   TAY               ; Y holds the old index times two. Increment the byte in memory only afterwards.
08:C5BC   8   8   INC $39
08:C5BE   8   8   REP #$20
08:C5C0  16   8   LDA $D2EF,Y       ; M16/X8 loads the selected word. The first nine words point at $D31F through $D36F. The next two are $0000 and $0409.
08:C5C3  16   8   STA $20           ; A low address here aliases WRAM under DBR=$06. Do not treat those words as verified ROM boxes.
```

### 08:C5C5

Freeze the selected descriptor on a nonzero hub signal.

```asm
; Source    M   X   Instruction       Interpretation
08:C5C5  16   8   SEP #$20          ; Fallthrough is M16/X8. Both skip branches arrive with byte widths. SEP reconciles the two paths.
08:C5C7   8   8   REP #$10
08:C5C9   8  16   LDX $3E
08:C5CB   8  16   LDA $0039,X       ; Read hub +$39, distinct from this shaft's +$39.
08:C5CE   8  16   BEQ $08:C5D6
08:C5D0   8  16   DEC $39           ; Retain the just-used index for collapse effects.
08:C5D2   8  16   LDA #$02
08:C5D4   8  16   STA $03           ; Substep two will submit without extending.
08:C5D6   8  16   SEP #$30
08:C5D8   8   8   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-actor-drill-waying.md`
- `docs/parity/native-code/x3/x3-shared-02d5da.md`
- `XSharp.Enemies.X3/Enemies/Functional/DrillWaying.cs`
- `XSharp/Engine/Entities/SnesObjectPoolController.cs`
- `XSharp.Tests/X3DrillWayingReviewTests.cs`

## Open questions

- Regression. test_x3_drill_shaft.py isolates type three $2B in each original stage 7 through 10 foreground. Supply a centered camera and no active player. Start with projectile then enemy sweeps at t0. The shaft starts on t28, rewrites descriptor zero at t31 and selects one at t35. First ceiling contacts at t33, t37, t41 or t45 lock the shaft eight visits later. All locks preserve +$35=2.
- The empty-map control redirects the collision attribute base to zeroed WRAM. Index 9 on t67 loads zero and index 10 on t71 loads $0409. The guard at t75 holds the last value and reloads the timer. No supplied placement reached these words in the static room check. No claim of use during play follows from the synthetic control.
- XSharp. DrillWayingPart.Extend clamps its extent at eight. Its nine boxes match the usable prefix in DrillWayingMatchesShaftDescriptorsAndContactOrderInTheSourceImage. The two further reads make a difference only in the tested artificial condition. Revisit moving terrain, alternate slot orders and interrupted extension before deciding whether the clamp needs attention.
