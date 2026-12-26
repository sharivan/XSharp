# X3 — Spike floor depth, ordinary side damage and the two initial X3 nonlethal surfaces

$04:C8E4 (headerless file offset $0248E4). For materials $3E and $3F, three axis tables choose a two-point or $7F request. $04:C8E4 is the lower $3F branch. The $3E branch is $04:C8D8. This extends the separate wall-kick damage review through ordinary movement and the floor. In all three handlers D=0, DBR=$06, M8 X16 and binary arithmetic. $2C holds the actor address. The player context $1F2E=$80 is temporary during $00:D9F7 and the displayed HP uses the same numeric units as damage.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $09FE | 1 | Raw damage request, valid independently of actual admission. | `04:C37E`, `04:C38A`, `04:C4C0`, `04:C4CE`, `04:C8DF`, `04:C8EB` |
| Low WRAM | $0A62 | 1 | Nonzero suppresses only damage within each accepted contact. | `04:C3A5`, `04:C4E9`, `04:C91C` |
| Low WRAM | $1F2D | 1 | Facing bit copied from the player’s current attributes. | `04:C39A`, `04:C4DE`, `04:C911` |
| Low WRAM | $1F2E | 1 | Player context. Zero selects ordinary solid correction with no damage. | `04:C377`, `04:C383`, `04:C4BB`, `04:C4C7`, `04:C8D8`, `04:C8E4`, `04:C907` |
| D zero | $08 | 1 | Lower probe reach and centre-sample bit. | `04:C8EE`, `04:C613` |
| D zero | $0E | 1 | One-based local Y, decremented twice on a successful player sample. | `04:C8F4`, `04:C900`, `04:C902` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:C312` | `77 C3` | `04` | `04:C377` | `04:C265` | Side material $3E. |
| `04:C314` | `83 C3` | `04` | `04:C383` | `04:C265` | Side material $3F. |
| `04:C465` | `BB C4` | `04` | `04:C4BB` | `04:C3D0` | Upper material $3E. |
| `04:C467` | `C7 C4` | `04` | `04:C4C7` | `04:C3D0` | Upper material $3F. |
| `04:C5CF` | `D8 C8` | `04` | `04:C8D8` | `04:C537` | Lower material $3E. |
| `04:C5D1` | `E4 C8` | `04` | `04:C8E4` | `04:C537` | Lower material $3F. |
| `04:B598` | `F7 C0 04` | encoded | `04:C0F7` | `04:B597` | Actor terrain. |
| `04:C38E` | `16 C3` | `04` | `04:C316` | `04:C38D` | Side correction. |
| `04:C3AB` | `6F D0 04` | encoded | `04:D06F` | `04:C3AA` | Side damage. |
| `04:C4D2` | `81 C4` | `04` | `04:C481` | `04:C4D1` | Upper correction. |
| `04:C4EF` | `6F D0 04` | encoded | `04:D06F` | `04:C4EE` | Upper damage. |
| `04:C545` | `7C C9` | `04` | `04:C97C` | `04:C544` | Post-contact clear. |
| `04:C548` | `41 C2` | `04` | `04:C241` | `04:C547` | Conditional restoration. |
| `04:C8FE` | `16 C7` | `04` | `04:C716` | `04:C8FD` | Rejected sample. |
| `04:C905` | `EB C5` | `04` | `04:C5EB` | `04:C904` | Flat correction. |
| `04:C922` | `6F D0 04` | encoded | `04:D06F` | `04:C921` | Lower damage. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:B58A

Player terrain call.

```asm
; Source    M   X   Instruction       Interpretation
04:B58A   8   8   PHD
04:B58B   8   8   REP #$20
04:B58D  16   8   LDA #$09D8
04:B590  16   8   TCD               ; Replace D with $09D8. The inner terrain helper then changes it to zero.
04:B591  16   8   SEP #$20
04:B593   8   8   LDA $64
04:B595   8   8   BNE $04:B5AB      ; The controlled tests supply zero at $0A3C.
04:B597   8   8   JSL $04C0F7       ; The ordinary solver checks integer X changes before vertical movement.
04:B59B   8   8   REP #$21
04:B59D  16   8   LDA $08
04:B59F  16   8   ADC #$0010
04:B5A2  16   8   CMP $1E6A         ; The following top-limit adjustment is inactive in the two stage tests.
04:B5A5  16   8   BPL $04:B5A9
04:B5A7  16   8   STA $08
04:B5A9  16   8   SEP #$20
04:B5AB   8   8   PLD
04:B5AC   8   8   RTL
```

### 04:C25D

Side handler lookup.

```asm
; Source    M   X   Instruction       Interpretation
04:C25D   8  16   AND #$3F          ; Use low six material bits as a doubled offset into the program bank. Save the returned flags.
04:C25F   8  16   ASL A
04:C260   8  16   XBA
04:C261   8  16   LDA #$00
04:C263   8  16   XBA
04:C264   8  16   TAX
04:C265   8  16   JSR ($C296,X)
04:C268   8  16   PHP
```

### 04:C377

Nonlethal side.

```asm
; Source    M   X   Instruction       Interpretation
04:C377   8  16   LDA $1F2E
04:C37A   8  16   BEQ $04:C38D
04:C37C   8  16   LDA #$02
04:C37E   8  16   STA $09FE         ; The ordinary wall collision itself stages damage two without requiring a wall-kick request.
04:C381   8  16   BRA $04:C38D
```

### 04:C383

Lethal side and shared response.

```asm
; Source    M   X   Instruction       Interpretation
04:C383   8  16   LDA $1F2E
04:C386   8  16   BEQ $04:C38D
04:C388   8  16   LDA #$7F
04:C38A   8  16   STA $09FE         ; Stage $7F only for the player.
04:C38D   8  16   JSR $C316         ; Always correct integer X first.
04:C390   8  16   LDA $1F2E
04:C393   8  16   BEQ $04:C3B0
04:C395   8  16   LDA $09E9
04:C398   8  16   AND #$40
04:C39A   8  16   STA $1F2D         ; Store facing mask $40 or zero as the pending direction.
04:C39D   8  16   STZ $A7,X         ; Clear both drift words even if damage will be suppressed.
04:C39F   8  16   STZ $A8,X
04:C3A1   8  16   STZ $B4,X
04:C3A3   8  16   STZ $B5,X
04:C3A5   8  16   LDA $0A62
04:C3A8   8  16   BNE $04:C3B0      ; A nonzero player +$8A skips only the damage service.
04:C3AA   8  16   JSL $04D06F       ; The service narrows both indexes internally. The outer contact dispatcher reloads X.
04:C3AE   8  16   REP #$10
04:C3B0   8  16   LDA #$01          ; Return a blocking result with Z and N clear.
04:C3B2   8  16   RTS
```

### 04:C3C8

Ceiling lookup.

```asm
; Source    M   X   Instruction       Interpretation
04:C3C8   8  16   AND #$3F          ; Index by masked material. A positive result sets the upper contact bit in the caller.
04:C3CA   8  16   ASL A
04:C3CB   8  16   XBA
04:C3CC   8  16   LDA #$00
04:C3CE   8  16   XBA
04:C3CF   8  16   TAX
04:C3D0   8  16   JSR ($C3E9,X)
04:C3D3   8  16   BEQ $04:C3E3
```

### 04:C4BB

Nonlethal upper.

```asm
; Source    M   X   Instruction       Interpretation
04:C4BB   8  16   LDA $1F2E         ; Request two and join ordinary ceiling correction.
04:C4BE   8  16   BEQ $04:C4D1
04:C4C0   8  16   LDA #$02
04:C4C2   8  16   STA $09FE
04:C4C5   8  16   BRA $04:C4D1
```

### 04:C4C7

Lethal upper and shared response.

```asm
; Source    M   X   Instruction       Interpretation
04:C4C7   8  16   LDA $1F2E
04:C4CA   8  16   BEQ $04:C4D1
04:C4CC   8  16   LDA #$7F
04:C4CE   8  16   STA $09FE         ; Set $09FE to $7F in player context.
04:C4D1   8  16   JSR $C481         ; Correct integer Y downward by 17 minus one-based local Y.
04:C4D4   8  16   LDA $1F2E
04:C4D7   8  16   BEQ $04:C4F4
04:C4D9   8  16   LDA $09E9
04:C4DC   8  16   AND #$40
04:C4DE   8  16   STA $1F2D
04:C4E1   8  16   STZ $A7,X         ; Zero both drift words.
04:C4E3   8  16   STZ $A8,X
04:C4E5   8  16   STZ $B4,X
04:C4E7   8  16   STZ $B5,X
04:C4E9   8  16   LDA $0A62
04:C4EC   8  16   BNE $04:C4F4      ; Immunity preserves the blocking result.
04:C4EE   8  16   JSL $04D06F       ; Apply the same damage reducer as the side and floor.
04:C4F2   8  16   REP #$10
04:C4F4   8  16   LDA #$01
04:C4F6   8  16   RTS
```

### 04:C535

Floor lookup and positive return.

```asm
; Source    M   X   Instruction       Interpretation
04:C535   8  16   LDX $28
04:C537   8  16   JSR ($C553,X)     ; The doubled low-six-bit material index selects a word.
04:C53A   8  16   BEQ $04:C54D      ; Z set skips both the support bit and the follow-up clear.
04:C53C   8  16   LDX $2C
04:C53E   8  16   LDA #$04
04:C540   8  16   ORA $2B,X
04:C542   8  16   STA $2B,X         ; Set mask four.
04:C544   8  16   JSR $C97C         ; Clear $0A51 and $0A52 only for a negative player context.
04:C547   8  16   JSR $C241
04:C54A   8  16   LDA #$01
04:C54C   8  16   RTS
```

### 04:C8D8

Nonlethal floor.

```asm
; Source    M   X   Instruction       Interpretation
04:C8D8   8  16   LDA $1F2E
04:C8DB   8  16   BEQ $04:C904      ; Nonplayer records bypass the depth check as well as the request.
04:C8DD   8  16   LDA #$02
04:C8DF   8  16   STA $09FE         ; Store two even on a subsequent miss.
04:C8E2   8  16   BRA $04:C8EE
```

### 04:C8E4

Lethal floor and shared depth gate.

```asm
; Source    M   X   Instruction       Interpretation
04:C8E4   8  16   LDA $1F2E
04:C8E7   8  16   BEQ $04:C904      ; Nonplayer path directly resolves ordinary flat contact.
04:C8E9   8  16   LDA #$7F
04:C8EB   8  16   STA $09FE         ; Stage $7F before qualifying depth.
04:C8EE   8  16   LDA $08
04:C8F0   8  16   AND #$7F          ; Ignore the centre-sample bit of the reach byte.
04:C8F2   8  16   STA $00
04:C8F4   8  16   LDA $0E
04:C8F6   8  16   SEC
04:C8F7   8  16   SBC $00           ; Subtract reach from one-based local Y.
04:C8F9   8  16   CMP #$02
04:C8FB   8  16   BPL $04:C900      ; BPL after CMP requires a difference of at least two in this bounded range.
04:C8FD   8  16   JMP $C716         ; Too shallow returns zero even though the request byte was written.
```

### 04:C900

Successful lower sample.

```asm
; Source    M   X   Instruction       Interpretation
04:C900   8  16   DEC $0E           ; Reduce local depth by two for player-specific correction.
04:C902   8  16   DEC $0E
04:C904   8  16   JSR $C5EB         ; Y becomes old Y plus reach minus the adjusted depth. The fraction survives.
04:C907   8  16   LDA $1F2E
04:C90A   8  16   BEQ $04:C927      ; Nonplayer records stop after correction.
04:C90C   8  16   LDA $09E9
04:C90F   8  16   AND #$40
04:C911   8  16   STA $1F2D         ; Publish facing independently of the damage gate.
04:C914   8  16   STZ $A7,X         ; Clear +$A7 and +$B4 as two pairs of bytes.
04:C916   8  16   STZ $A8,X
04:C918   8  16   STZ $B4,X
04:C91A   8  16   STZ $B5,X
04:C91C   8  16   LDA $0A62
04:C91F   8  16   BNE $04:C927      ; A nonzero byte suppresses damage but still returns support.
04:C921   8  16   JSL $04D06F       ; Forward the staged damage. The existing reducer review covers its body and health rules.
04:C925   8  16   REP #$10
04:C927   8  16   LDA #$01          ; Return A low one, Z and N clear. Do not assume a preserved carry.
04:C929   8  16   RTS
```

### 04:C613

Correction shared with ordinary solids.

```asm
; Source    M   X   Instruction       Interpretation
04:C613  16  16   LDA $08
04:C615  16  16   AND #$007F        ; The second byte of the reach word is masked out.
04:C618  16  16   CLC
04:C619  16  16   ADC $08,X
04:C61B  16  16   SEC
04:C61C  16  16   SBC $00           ; The local depth in $00 is already adjusted on a successful player spike.
04:C61E  16  16   STA $08,X
04:C620  16  16   SEP #$20
04:C622   8  16   STZ $2F,X         ; Clear the actor-specific reach override.
04:C624   8  16   LDA #$01
04:C626   8  16   RTS
```

### 04:C716

Rejected sample.

```asm
; Source    M   X   Instruction       Interpretation
04:C716   8  16   LDA #$00          ; Return zero with Z set.
04:C718   8  16   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-service-04c0f7.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-checkpoint-loader.md`
- `docs/parity/native-code/x3/x3-service-04d06f.md`
- `docs/parity/native-code/x3/x3-armor-shield.md`
- `docs/parity/native-code/x3/x3-terrain-motion.md`
- `docs/parity/native-code/x3/x3-shared-039005.md`
- `tools/parity/native_layouts.py`
- `XSharpShared/Engine/Collision/CollisionData.cs`
- `XSharpShared/Engine/Consts.cs`
- `XSharp/Engine/Entities/Player.cs`
- `XSharp/Engine/Entities/PlayerBodyBarrier.cs`
- `XSharp/Engine/Entities/HUD/HealthHUD.cs`
- `XSharp/Engine/Players/X3BodyBarrierControl.cs`

## Open questions

- Regression. test_x3_collision_dynamic.py scans all 14 initial foreground layouts. The only $3E cells are the eight at X=4032 and Y=1088 through 1200 in stage 4 and four at Y=1200 and X=5664 through 5712 in stage 8, with 16-pixel spacing. Later room changes are outside the scan. spike_damage supplies descriptor $B404 and HP 16. Entering the stage 4 wall from (4025,1136) at X=4026 restores X=4025. Entering the stage 8 floor at (5688,1185) from Y=1184 sets support. Both run through $00:D9F7 on expanded layouts and reach the reducer once.
- Both contacts request two. Without armor HP becomes 14. With normal or enhanced body armor it becomes 15 and $1FFF is $80 or $20. A nonzero $0A62 leaves 16 and no barrier request. The meter at $03:8FED acknowledges the same numeric HP, writing the second filled Y at 52, 50 or 48 respectively. One HP thus spans two vertical units in this fixture. On a separate synthetic all-spike plane, a side hit followed by a floor hit can request two separate reductions before a later player update. The real layout probes show only one each.
- Cross-title floor probes stop before mitigation. X1 $84:98B0 requests eight, X2 $08:D509 and X3 $04:C8D8 request two. All three request $7F for $3F. With reach six, local seven misses and eight hits in player context. With the context byte zero, only X3 bypasses the two-unit depth gate and correction adjustment, so an ordinary actor can obtain support on a shallower sample.
- XSharp. Player.OnBlockedRight and OnLanded pass NON_LETHAN_SPIKE_DAMAGE, defined as four, to Hurt before armor reduction. This is a different input from the original two-point request on these ordinary routes, independent of the previously reviewed wall-kick checks. The managed comparison in docs/parity/native-spike-damage/README.md uses a synthetic $3E surface and four physics ticks per case. It finds 16 to 12 without armor, 16 to 14 for both body levels and 16 unchanged with immunity. The native cases use original stage layouts and one contact pass, so the matching immunity controls and damage deltas do not establish alignment of the movement ticks.
