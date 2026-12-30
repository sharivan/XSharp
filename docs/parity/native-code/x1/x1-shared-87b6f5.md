# X1 — Two clocks retire the airport panes before the last map change

X1 USA v1.0, $87:B6F5 at headerless file offset $03B6F5. A15, stage 05. The left and right endpoints accept a fresh pellet at distances through 12 by 52. Defeating the linked guard starts two separate tracks. Number the first controller call after the defeat zero. The projectile checks end on 48. The last terrain changes occur seven calls later.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$02 | 1 | Effect track dispatch offset. | `87:B5C6`, `87:B7E5`, `87:B5FC` |
| Actor direct page | +$03 | 1 | Map track dispatch offset. | `87:B5CB`, `87:B7E7`, `87:B605` |
| Actor direct page | +$10 | 1 | Map delay. | `87:B7EB`, `87:B5FF`, `87:B609`, `87:B62A` |
| Actor direct page | +$33 | 2 | Guard pointer. Zero after controller call zero. | `87:B688`, `87:B7D1`, `87:B7ED` |
| Actor direct page | +$35 | 1 | Number of completed map pairs. | `87:B60B`, `87:B668` |
| Actor direct page | +$36 | 1 | Effect delay. | `87:B5E4`, `87:B5E9`, `87:B5EF` |
| Actor direct page | +$37 | 1 | Number of completed outward steps. | `87:B5E0`, `87:B5F4`, `87:B6EA` |
| Low WRAM | $1F3F | 2 | Once-only contact flags, left then right. | `87:B56C`, `87:B59B`, `87:B6F5`, `87:B702` |
| Guard direct page | +$27 | 1 | Guard HP and touch bit. | `82:D9FB` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `87:B572` | `43 9B 84` | encoded | `84:9B43` | `87:B571` | Shared weapon check on the endpoint. |
| `82:D9F6` | `43 9B 84` | encoded | `84:9B43` | `82:D9F5` | Same check for the linked guard. |
| `87:B591` | `11 80 84` | encoded | `84:8011` | `87:B590` | Apply the endpoint map program. |
| `87:B59F` | `98 83 82` | encoded | `82:8398` | `87:B59E` | Retire the endpoint without releasing its placement. |
| `87:B5AD` | `75 B6` | `87` | `87:B675` | `87:B5AC` | Only one guard attempt. |
| `87:B676` | `21 83 82` | encoded | `82:8321` | `87:B675` | Allocate a regular slot. |
| `87:B5C4` | `CF B7` | `87` | `87:B7CF` | `87:B5C3` | Check for guard loss before both tracks. |
| `87:B5F2` | `EA B6` | `87` | `87:B6EA` | `87:B5F1` | Dispatch by the old effect index. |
| `87:B6FB` | `9F B6` | `87` | `87:B69F` | `87:B6FA` | Attempt the left effect. |
| `87:B708` | `9F B6` | `87` | `87:B69F` | `87:B707` | Attempt the right effect. |
| `87:B6A6` | `D3 82 82` | encoded | `82:82D3` | `87:B6A5` | Allocate a small record. |
| `87:B621` | `11 80 84` | encoded | `84:8011` | `87:B620` | Center map change. |
| `87:B64A` | `11 80 84` | encoded | `84:8011` | `87:B649` | Left map program. |
| `87:B663` | `11 80 84` | encoded | `84:8011` | `87:B662` | Right map program. |
| `87:B5D2` | `DC B5` | `87` | `87:B5DC` | `87:B5C8` | Initialize effects. |
| `87:B5D4` | `E9 B5` | `87` | `87:B5E9` | `87:B5C8` | Advance outward steps. |
| `87:B5D8` | `FF B5` | `87` | `87:B5FF` | `87:B5CD` | Advance the center timer. |
| `87:B5DA` | `2A B6` | `87` | `87:B62A` | `87:B5CD` | Advance map pairs. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 87:B560

Each waiting endpoint tests the camera before either flag.

```asm
; Source    M   X   Instruction       Interpretation
87:B560   8   8   JSL $82806E       ; Use the current position of the endpoint.
87:B564   8   8   BCC $87:B56A      ; Both original marker controls stay in range.
```

### 87:B56A

The side flag preempts the weapon test.

```asm
; Source    M   X   Instruction       Interpretation
87:B56A   8   8   LDX $0B
87:B56C   8   8   LDA $1F3F,X       ; Use the two separate flags for the placements at X 1416 and 1912.
87:B56F   8   8   BNE $87:B59E      ; After the controller has run on 48, retire without touching a fresh pellet.
87:B571   8   8   JSL $849B43       ; At 47 this scan still sees the pellet at distance 12 from either side.
87:B575   8   8   BEQ $87:B55F      ; The successful contact leaves $81 at +$27. One point of damage is enough to open the side.
87:B577   8   8   REP #$20
87:B579  16   8   LDA $D1F3
87:B57C  16   8   LDX $0B
87:B57E  16   8   BEQ $87:B583      ; Choose the width-one program coordinate for this side.
87:B580  16   8   LDA $D203
87:B583  16   8   STA $002C
87:B586  16   8   LDA #$0230
87:B589  16   8   STA $002E         ; Initial Y is 560 for all six vertical cells.
87:B58C  16   8   SEP #$20
87:B58E   8   8   LDA $0B
87:B590   8   8   JSL $848011       ; This path updates the map before setting its own flag.
87:B594   8   8   LDA $0B
87:B596   8   8   JSR $B69F         ; Failure to reserve a small record does not suppress retirement.
87:B599   8   8   LDX $0B
87:B59B   8   8   INC $1F3F,X       ; An early shot sets only its own side.
87:B59E   8   8   JML $828398       ; Both paths end with the placement still claimed.
```

### 87:B5A2

Marker 44 attempts a linked child only on its first visit.

```asm
; Source    M   X   Instruction       Interpretation
87:B5A2   8   8   LDX $01
87:B5A4   8   8   BNE $87:B5B0
87:B5A6   8   8   INC $01           ; Become initialized even when the regular pool is full.
87:B5A8   8   8   STZ $38
87:B5AA   8   8   STZ $39
87:B5AC   8   8   JSR $B675         ; First slot after $0E68 is $0EA8 in the free control.
87:B5AF   8   8   RTL
```

### 87:B675

Call the regular allocator from byte mode.

```asm
; Source    M   X   Instruction       Interpretation
87:B675   8   8   JSL $828321       ; Both outcomes return M8 and X16.
```

### 87:B679

The child address stays a word throughout setup.

```asm
; Source    M   X   Instruction       Interpretation
87:B679   8  16   BNE $87:B69C      ; The full-pool path reaches $B69C with M8. Success reaches it with M16.
87:B67B   8  16   INC $0000,X
87:B67E   8  16   LDA #$29
87:B680   8  16   STA $000A,X       ; Select guard $29.
87:B683   8  16   LDA #$80
87:B685   8  16   STA $000B,X       ; The linked subtype is $80.
87:B688   8  16   STX $33           ; Save the full register. The high byte is $0E.
87:B68A   8  16   REP #$21
87:B68C  16  16   LDA $08
87:B68E  16  16   ADC #$FFFA        ; Signed offset minus six puts the guard at Y 626.
87:B691  16  16   STA $0008,X
87:B694  16  16   LDA $05
87:B696  16  16   STA $0005,X
87:B699  16  16   STZ $000C,X       ; The guard itself has no placement pointer.
87:B69C  16  16   SEP #$30          ; Restore byte registers on both paths.
87:B69E   8   8   RTS
```

### 87:B5B0

A null link skips the parent camera test.

```asm
; Source    M   X   Instruction       Interpretation
87:B5B0   8   8   LDA $33
87:B5B2   8   8   ORA $34
87:B5B4   8   8   BEQ $87:B5C3      ; The first failed claim and the post-defeat controller both take this branch.
87:B5B6   8   8   JSL $82806E       ; The active link still applies the earlier scroll gate.
87:B5BA   8   8   BCC $87:B5C3
```

### 82:D9F5

The guard receives sixteen contacts ten selected visits apart.

```asm
; Source    M   X   Instruction       Interpretation
82:D9F5   8   8   JSL $849B43       ; Each fresh shot is initialized at a controlled distance of 15 pixels.
82:D9F9   8   8   BEQ $82:DA13      ; The first contact is on visit 4 after the controller initialized the guard.
82:D9FB   8   8   LDA $27
82:D9FD   8   8   AND #$7F          ; Mask bit seven before comparing health to zero.
82:D9FF   8   8   BNE $82:DA0F      ; The first fifteen leave a positive remainder.
82:DA01   8   8   JSL $84A4AB       ; The sixteenth on 154 leaves exactly $80 at +$27.
82:DA05   8   8   LDA #$01
82:DA07   8   8   JSL $84A37F
82:DA0B   8   8   JML $828398       ; Release the record after the defeat calls. The parent has already run on this visit.
```

### 87:B5C3

Effect dispatch precedes the independent map dispatch.

```asm
; Source    M   X   Instruction       Interpretation
87:B5C3   8   8   JSR $B7CF         ; On 155 the controller detects the guard loss. Count this call as zero for the two tracks.
87:B5C6   8   8   LDX $02
87:B5C8   8   8   JSR ($B5D0,X)     ; The effect side reaches the endpoint case on 48.
87:B5CB   8   8   LDX $03
87:B5CD   8   8   JMP ($B5D6,X)     ; The map side still has seven further visits before the last pair.
```

### 87:B7CF

The guard death byte is checked before identity.

```asm
; Source    M   X   Instruction       Interpretation
87:B7CF   8   8   REP #$10
87:B7D1   8  16   LDX $33           ; Read the near pointer with X16.
87:B7D3   8  16   BEQ $87:B7F1      ; A null link never starts this transition.
87:B7D5   8  16   LDA $0027,X
87:B7D8   8  16   CMP #$80
87:B7DA   8  16   BEQ $87:B7E3      ; The measured zero-HP result takes this branch.
87:B7DC   8  16   LDA $000A,X
87:B7DF   8  16   CMP #$29
87:B7E1   8  16   BEQ $87:B7F1
87:B7E3   8  16   LDA #$02
87:B7E5   8  16   STA $02           ; Arm the effect track.
87:B7E7   8  16   STA $03           ; Arm the map track separately.
87:B7E9   8  16   LDA #$08
87:B7EB   8  16   STA $10           ; Eight becomes seven on this same call.
87:B7ED   8  16   STZ $33
87:B7EF   8  16   STZ $34           ; The vacant child slot can now be used by either endpoint.
87:B7F1   8  16   SEP #$10
87:B7F3   8   8   RTS
```

### 87:B5DC

Controller call zero initializes the first six-visit interval.

```asm
; Source    M   X   Instruction       Interpretation
87:B5DC   8   8   LDA #$04
87:B5DE   8   8   STA $02
87:B5E0   8   8   STZ $37           ; Start the outward step at zero.
87:B5E2   8   8   LDA #$06
87:B5E4   8   8   STA $36           ; The first predecrement occurs on call one.
87:B5E6   8   8   JMP $B77F
```

### 87:B5E9

Every sixth call dispatches the old effect index.

```asm
; Source    M   X   Instruction       Interpretation
87:B5E9   8   8   DEC $36
87:B5EB   8   8   BNE $87:B5FE      ; Calls 5, 11 and 47 still have one visit remaining.
87:B5ED   8   8   LDA #$06
87:B5EF   8   8   STA $36
87:B5F1   8   8   JSR $B6EA         ; Step seven runs on call 48.
87:B5F4   8   8   INC $37           ; Count the completed step even on a full pool.
87:B5F6   8   8   LDA $37
87:B5F8   8   8   CMP #$08
87:B5FA   8   8   BNE $87:B5FE
87:B5FC   8   8   STZ $02           ; Disable only the effect path.
87:B5FE   8   8   RTS
```

### 87:B6EA

Step seven changes the two flags independently.

```asm
; Source    M   X   Instruction       Interpretation
87:B6EA   8   8   LDA $37
87:B6EC   8   8   CMP #$07
87:B6EE   8   8   BNE $87:B70A      ; Steps zero through six handle intermediate positions.
87:B6F0   8   8   LDA $1F3F
87:B6F3   8   8   BNE $87:B6FD      ; An earlier left shot skips the left increment.
87:B6F5   8   8   INC $1F3F         ; Without a prior shot, disable left contact before attempting the small allocation.
87:B6F8   8   8   LDA #$00
87:B6FA   8   8   JSR $B69F
87:B6FD   8   8   LDA $1F40         ; Read the other side even after a failed attempt.
87:B700   8   8   BNE $87:B6E9      ; An earlier right shot returns without incrementing it again.
87:B702   8   8   INC $1F40         ; Disable right contact before the second attempt.
87:B705   8   8   LDA #$01
87:B707   8   8   JMP $B69F         ; The helper returns to the common effect counter.
```

### 87:B69F

Attempt a small record after selecting a side.

```asm
; Source    M   X   Instruction       Interpretation
87:B69F   8   8   STA $0000
87:B6A2   8   8   STZ $0001
87:B6A5   8   8   JSL $8282D3       ; As with the regular allocator, return with a full-width slot index.
```

### 87:B6A9

Only successful attempts activate a record.

```asm
; Source    M   X   Instruction       Interpretation
87:B6A9   8  16   BNE $87:B6E7      ; Both flags are set even when all 31 slots are occupied.
87:B6AB   8  16   INC $0000,X       ; Store through the 16-bit slot pointer.
```

### 87:B5FF

Center map step on call seven.

```asm
; Source    M   X   Instruction       Interpretation
87:B5FF   8   8   DEC $10           ; This is also the first map instruction on call zero.
87:B601   8   8   BNE $87:B674
87:B603   8   8   LDA #$04
87:B605   8   8   STA $03           ; Future calls select the paired map track.
87:B607   8   8   LDA #$06
87:B609   8   8   STA $10           ; Request the next update after six visits.
87:B60B   8   8   STZ $35
87:B60D   8   8   REP #$20
87:B60F  16   8   LDA #$0670
87:B612  16   8   STA $002C
87:B615  16   8   LDA #$0230
87:B618  16   8   STA $002E
87:B61B  16   8   SEP #$20
87:B61D   8   8   LDA $D1DC
87:B620   8   8   JSL $848011       ; Write two columns at the center before any pair.
87:B624   8   8   LDA #$14
87:B626   8   8   JML $84A311       ; Tail-call the separate camera request.
```

### 87:B62A

Paired map updates run from 13 to 55 in steps of six.

```asm
; Source    M   X   Instruction       Interpretation
87:B62A   8   8   DEC $10
87:B62C   8   8   BNE $87:B674      ; The timer is one on call 48. No map cell changes during the endpoint flag writes.
87:B62E   8   8   LDA #$06
87:B630   8   8   STA $10
87:B632   8   8   REP #$20
87:B634  16   8   LDA $35
87:B636  16   8   ASL A
87:B637  16   8   TAX
87:B638  16   8   LDA $D1E5,X       ; Read one of eight left coordinates.
87:B63B  16   8   STA $002C
87:B63E  16   8   LDA #$0230
87:B641  16   8   STA $002E
87:B644  16   8   LDX $35
87:B646  16   8   LDA $D1D4,X
87:B649  16   8   JSL $848011       ; A word accumulator survives the first program call.
87:B64D  16   8   LDA $35
87:B64F  16   8   ASL A
87:B650  16   8   TAX
87:B651  16   8   LDA $D1F5,X       ; The final right coordinate is not symmetric about the center program origin.
87:B654  16   8   STA $002C
87:B657  16   8   LDA #$0230
87:B65A  16   8   STA $002E
87:B65D  16   8   LDX $35
87:B65F  16   8   LDA $D1DD,X
87:B662  16   8   JSL $848011       ; Apply the second program even if the first endpoint was broken earlier.
87:B666  16   8   SEP #$20
87:B668   8   8   INC $35           ; Count a pair after both calls.
87:B66A   8   8   LDA $35
87:B66C   8   8   CMP #$08
87:B66E   8   8   BNE $87:B674      ; At 49 only seven pairs are complete.
87:B670   8   8   JML $828398       ; At 55 all twelve endpoint cells have changed collision from $3B to zero.
```

## Sources

- `docs/parity/native-code/x1/x1-actor-41.md`
- `docs/parity/native-code/x1/x1-pool-f793-0e.md`
- `docs/parity/native-code/x1/x1-proximity.md`
- `tools/parity/test_x1_eagle_scroll.py`
- `tools/parity/test_x1_cave_path.py`
- `tools/parity/native_x1_cave.py`
- `tools/parity/test_x1_airport_glass.py`

## Open questions

- The tests use controlled marker scans, fresh pellets, camera samples and isolated actor visits. The linked guard starts at its original HP. No player approach, full weapon flight, concurrent effect processing, interrupts or display timing.
- At XSharp revision 999a448e642383ac27becbd99b747a622864db12, XSharp.Objects.X1/X1AirportGlass.cs marks the endpoints after applying the eighth pair. In an isolated .NET 9 test of both sides at delays corresponding to calls 48 and 54, each endpoint accepts damage from two HP to one before the first map program read. The CPU stops testing the projectile on 48.
