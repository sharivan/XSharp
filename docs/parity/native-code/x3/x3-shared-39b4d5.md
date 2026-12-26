# X3 — Vertical drill links can abort the lift before Hell Crusher reaches the ceiling

$39:B4D5 (headerless file offset $1CB4D5). The $39:B4C5 path of projectile $2F uses the body DP at +$3E and six absolute Y thresholds from DBR=$06. Entry and exit use M8/X8, with D on the projectile. Terrain bit 3 starts the normal ceiling wait. A failed $35 link allocation before contact writes step $0A straight into the body and reverses the projectile without the lift signal. The projectile sweep precedes the enemy sweep, so the body sees either decision immediately.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Projectile | +$03 | 1 | Extend 0, hold 2, return 4. | `39:B4C9`, `39:B4E5`, `39:B521`, `39:B53C` |
| Projectile | +$1C | 2 | Positive up, negative down, 256 units per pixel. | `39:B3DD`, `39:B51B`, `39:B536` |
| Projectile | +$34 | 2 | Launch Y in integer pixels. | `39:B3D8`, `39:B547` |
| Projectile | +$37 | 1 | Next link index or release countdown. | `39:B3E8`, `39:B4F4`, `39:B508`, `39:B565`, `39:B57C` |
| Body via +$3E | +$35 | 1 | Read during a normal hold, forced on allocation failure. | `39:B511`, `39:B528` |
| WRAM | $7F:CD91 | 1 | Ceiling signal 2 and return signal 4. | `39:B4E9`, `39:B54F` |
| WRAM | $7F:CDA0 + X | 1 | Per-link status shared with effect $35. | `39:B578`, `39:B5CF` |
| WRAM | $7F:CDC2 | 2 | Pointer cleared only on normal return in this motion path. | `39:B55B`, `39:B55F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `39:B3A7` | `CC B3` | `39` | `39:B3CC` | `39:B383` | Vertical initializer. |
| `39:B42C` | `C5 B4` | `39` | `39:B4C5` | `39:B41C` | Vertical update. |
| `39:B4CF` | `D5 B4` | `39` | `39:B4D5` | `39:B4CB` | Extend. |
| `39:B4D1` | `24 B5` | `39` | `39:B524` | `39:B4CB` | Hold. |
| `39:B4D3` | `3F B5` | `39` | `39:B53F` | `39:B4CB` | Return. |
| `39:B4D6` | `12 D8 02` | encoded | `02:D812` | `39:B4D5` | Integrate Y. |
| `39:B4DA` | `F7 C0 04` | encoded | `04:C0F7` | `39:B4D9` | Terrain check. |
| `39:B4F0` | `77 D5 04` | encoded | `04:D577` | `39:B4EF` | Horizontal shake. |
| `39:B504` | `9D B5` | `39` | `39:B59D` | `39:B503` | Try a link. |
| `39:B540` | `12 D8 02` | encoded | `02:D812` | `39:B53F` | Integrate return. |
| `39:B5A0` | `59 D8 02` | encoded | `02:D859` | `39:B59F` | Reserve effect slot. |
| `39:B5A6` | `23 B6` | `39` | `39:B623` | `39:B5A5` | Base link fields. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:F375` | `037375` | `39:B4FC` | 6 | 2 | 2 | 12 | Six Y comparisons reached in the controlled ceiling run. The following words belong to the horizontal thresholds. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 39:B381

Initialization dispatch.

```asm
; Source    M   X   Instruction       Interpretation
39:B381   8   8   LDX $0B           ; Axis offset 2 chooses the vertical initializer.
39:B383   8   8   JSR ($B3A5,X)
```

### 39:B3CC

Initialize vertical trajectory.

```asm
; Source    M   X   Instruction       Interpretation
39:B3CC   8   8   LDA #$06
39:B3CE   8   8   STA $12
39:B3D0   8   8   LDA #$02
39:B3D2   8   8   STA $02
39:B3D4   8   8   REP #$20
39:B3D6  16   8   LDA $08
39:B3D8  16   8   STA $34           ; Save the launch integer Y for the return test.
39:B3DA  16   8   LDA #$0280        ; $02:D812 subtracts this positive 8.8 speed to move up by 2.5 pixels.
39:B3DD  16   8   STA $1C
39:B3DF  16   8   STZ $1A
39:B3E1  16   8   LDA #$F361
39:B3E4  16   8   STA $20           ; Descriptor in bank $06.
39:B3E6  16   8   SEP #$20
39:B3E8   8   8   STZ $37           ; First link index zero.
39:B3EA   8   8   LDA #$0D
39:B3EC   8   8   JSL $04B967
39:B3F0   8   8   RTS
```

### 39:B3F1

Before owner checks.

```asm
; Source    M   X   Instruction       Interpretation
39:B3F1   8   8   LDA $10
39:B3F3   8   8   TSB $11           ; The cached initial bits are ORed into the current drill attribute before testing owner activity. A previous palette clear can be overwritten here.
39:B3F5   8   8   JSL $02D636
39:B3F9   8   8   REP #$10
39:B3FB   8  16   LDX $3E
39:B3FD   8  16   LDA $0000,X
39:B400   8  16   BEQ $39:B410      ; A missing owner schedules retirement before motion.
```

### 39:B41A

Active dispatch.

```asm
; Source    M   X   Instruction       Interpretation
39:B41A   8   8   LDX $02           ; Axis step 2 uses $B4C5, then tests weapon and player contact.
39:B41C   8   8   JSR ($B42A,X)
39:B41F   8   8   JSL $04CB74
39:B423   8   8   JSL $04CB31
```

### 39:B4C5

Vertical step table.

```asm
; Source    M   X   Instruction       Interpretation
39:B4C5   8   8   JSL $02D636       ; Use the projectile step, independent of the owner substep at +$35.
39:B4C9   8   8   LDX $03
39:B4CB   8   8   JSR ($B4CF,X)
39:B4CE   8   8   RTS
```

### 39:B4D5

Extension and ceiling hit.

```asm
; Source    M   X   Instruction       Interpretation
39:B4D5   8   8   JSL $02D812
39:B4D9   8   8   JSL $04C0F7       ; Resolve terrain after integrating Y.
39:B4DD   8   8   LDA $2B
39:B4DF   8   8   BIT #$08          ; Bit 3 short-circuits the link test on this visit.
39:B4E1   8   8   BEQ $39:B4F4
39:B4E3   8   8   LDA #$02
39:B4E5   8   8   STA $03           ; Hold at the corrected position.
39:B4E7   8   8   LDA #$02
39:B4E9   8   8   STA $7FCD91       ; Signal 2 is visible to the body before the attached track changes it to 5.
39:B4ED   8   8   LDA #$3C
39:B4EF   8   8   JSL $04D577       ; Request a 60-count horizontal pulse.
39:B4F3   8   8   RTS
```

### 39:B4F4

Link thresholds.

```asm
; Source    M   X   Instruction       Interpretation
39:B4F4   8   8   LDA $37
39:B4F6   8   8   ASL A
39:B4F7   8   8   TAX
39:B4F8   8   8   REP #$20
39:B4FA  16   8   LDA $08
39:B4FC  16   8   CMP $F375,X       ; Absolute Y thresholds $0563,$0553,$0543,$0533,$0523,$0513. BPL retains equality. Only a negative difference attempts a link.
39:B4FF  16   8   SEP #$20
39:B501   8   8   BPL $39:B50A
39:B503   8   8   JSR $B59D
39:B506   8   8   BNE $39:B50B      ; Z clear from allocator failure selects reversal.
39:B508   8   8   INC $37           ; Advance at most once per successful visit.
39:B50A   8   8   RTS
```

### 39:B50B

Failed link bypasses the lift.

```asm
; Source    M   X   Instruction       Interpretation
39:B50B   8   8   REP #$10
39:B50D   8  16   LDX $3E           ; Read body DP in full.
39:B50F   8  16   LDA #$0A
39:B511   8  16   STA $0035,X       ; Force body +$35 to $0A, the wait for return signal 4.
39:B514   8  16   SEP #$10
39:B516   8   8   REP #$20
39:B518  16   8   LDA #$FF00        ; Set speed -256, which advances Y by one next visit.
39:B51B  16   8   STA $1C
39:B51D  16   8   SEP #$20
39:B51F   8   8   LDA #$04
39:B521   8   8   STA $03           ; Start return with no ceiling acknowledgment.
39:B523   8   8   RTS
```

### 39:B524

Normal ceiling wait.

```asm
; Source    M   X   Instruction       Interpretation
39:B524   8   8   REP #$10
39:B526   8  16   LDX $3E
39:B528   8  16   LDA $0035,X       ; Hold until the owner reaches +$35=$0A after descending.
39:B52B   8  16   SEP #$10
39:B52D   8   8   CMP #$0A
39:B52F   8   8   BNE $39:B53E
39:B531   8   8   REP #$20          ; The first downward integration occurs one visit after recognition.
39:B533  16   8   LDA #$FF00
39:B536  16   8   STA $1C
39:B538  16   8   SEP #$20
39:B53A   8   8   LDA #$04
39:B53C   8   8   STA $03
39:B53E   8   8   RTS
```

### 39:B53F

Return to the launch coordinate.

```asm
; Source    M   X   Instruction       Interpretation
39:B53F   8   8   JSL $02D812
39:B543   8   8   REP #$20
39:B545  16   8   LDA $08
39:B547  16   8   CMP $34           ; Test integer Y against the saved launch position.
39:B549  16   8   SEP #$20
39:B54B   8   8   BMI $39:B565
39:B54D   8   8   LDA #$04
39:B54F   8   8   STA $7FCD91       ; Post 4, distinct from the horizontal return value 2.
39:B553   8   8   LDA #$04
39:B555   8   8   STA $01
39:B557   8   8   STA $02           ; Schedule retirement on the next projectile sweep.
39:B559   8   8   LDA #$00
39:B55B   8   8   STA $7FCDC2       ; Clear the vertical pointer one byte at a time.
39:B55F   8   8   STA $7FCDC3
39:B563   8   8   BRA $39:B574
```

### 39:B565

Release one link command.

```asm
; Source    M   X   Instruction       Interpretation
39:B565   8   8   LDA $37
39:B567   8   8   ASL A
39:B568   8   8   TAX
39:B569   8   8   REP #$20
39:B56B  16   8   LDA $08
39:B56D  16   8   CMP $F375,X       ; Use the current count directly, initially the next unused index.
39:B570  16   8   SEP #$20
39:B572   8   8   BMI $39:B57E      ; On the way down equality releases.
39:B574   8   8   LDX $37
39:B576   8   8   LDA #$01
39:B578   8   8   STA $7FCDA0,X     ; Set command 1 even on the final return branch.
39:B57C   8   8   DEC $37           ; The last release can decrement zero to $FF just before retirement.
39:B57E   8   8   RTS
```

### 39:B59D

Allocate an independent effect $35.

```asm
; Source    M   X   Instruction       Interpretation
39:B59D   8   8   REP #$10
39:B59F   8  16   JSL $02D859       ; Search forty 32-byte records. A failed scan keeps Z clear through SEP and RTS.
39:B5A3   8  16   BNE $39:B5D5
39:B5A5   8  16   JSR $B623         ; Common link fields include the projectile DP and integer X.
39:B5A8   8  16   LDA #$08
39:B5AA   8  16   STA $0012,X
39:B5AD   8  16   LDA #$29
39:B5AF   8  16   STA $0011,X
39:B5B2   8  16   LDA #$0A
39:B5B4   8  16   STA $0003,X       ; Use script $0A for vertical links.
39:B5B7   8  16   LDA $37
39:B5B9   8  16   STA $0002,X       ; No horizontal $10 bias in the command index.
39:B5BC   8  16   ASL A
39:B5BD   8  16   REP #$20
39:B5BF  16  16   AND #$00FF        ; Mask B before transferring the doubled byte to word Y.
39:B5C2  16  16   TAY
39:B5C3  16  16   LDA $F375,Y
39:B5C6  16  16   STA $0008,X       ; Snap the new link Y to the crossed threshold.
39:B5C9  16  16   SEP #$30
39:B5CB   8   8   LDX $37
39:B5CD   8   8   LDA #$00
39:B5CF   8   8   STA $7FCDA0,X     ; Open its shared command byte.
39:B5D3   8   8   LDA #$00          ; The success path sets Z explicitly.
39:B5D5   8   8   SEP #$10
39:B5D7   8   8   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-actor-hell-crusher.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/enemies/native/review/X3-HellCrusher.md`
- `XSharp.Enemies.X3/Enemies/Functional/HellCrusherDrill.cs`
- `XSharp.Enemies.X3/Enemies/Functional/HellCrusher.cs`

## Open questions

- Regression. test_x3_hell_crusher.py starts counting at the attack choice. In the loaded stage with player (4160,1350), first launch occurs at 34, initialization at 35 and link requests on 36,40,46,53,59. The terrain hit on 63 leaves Y=1306. The body lifts before the second shot, then descends. Vertical completion is at 583, body idle at 616.
- With all effect headers reserved but the projectile pool free, the first link request on 36 skips the lift. Return signal 4 arrives at 39 and idle at 72. Slot pressure is imposed for the test. Its frequency in live gameplay remains unknown.
- XSharp. HellCrusherDrill.OnThink probes terrain and implements an extra missing-ceiling guard. It never requests the intermediate link slots or forces the owner into the final wait on link failure. A separate launcher fallback handles a missing projectile slot in HellCrusher.Launch. These are independent capacity limits.
