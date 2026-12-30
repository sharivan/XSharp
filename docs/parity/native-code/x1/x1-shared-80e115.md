# X1 — Boarding the stage 05 deck, clipping on the moving right edge

X1 USA v1.0, $80:E115 at headerless file offset $006115. A17. Controlled upper and lower approaches share one vertical transition. On the lower route X is at 6249 when both requested edges become 5984. The camera still follows the previous pair on this visit. On the next 63 calls the right edge closes by two pixels per visit. Three of these calls also push the rider left before the deck has any horizontal speed.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$20 | 2 | Rectangle input for the next deck visit. | `87:C12E` |
| Actor direct page | +$33 | 1 | Remaining movement calls including the transition. | `87:C157` |
| Low WRAM | $0BAD | 2 | Player integer X in pixels. | `80:E103`, `80:E115`, `80:E1E0` |
| Low WRAM | $1E5E | 2 | Requested minimum left coordinate. | `87:C133` |
| Low WRAM | $1E60 | 2 | Requested maximum left coordinate. | `87:C139` |
| Foreground camera DP $1E48 | +$05 | 2 | Current camera left coordinate. | `80:E0FA`, `80:E1E4`, `80:E215` |
| Foreground camera DP $1E48 | +$0A | 2 | Two-pixel convergence step. | `80:E218` |
| Foreground camera DP $1E48 | +$0E | 2 | Effective minimum left coordinate. | `80:E1CD`, `80:E209` |
| Foreground camera DP $1E48 | +$10 | 2 | Effective maximum left coordinate. | `80:E0F4`, `80:E20D`, `80:E249` |
| Foreground camera DP $1E48 | +$16 | 2 | Requested minimum. | `80:E1CB`, `80:E207` |
| Foreground camera DP $1E48 | +$18 | 2 | Requested maximum. | `80:E20B`, `80:E21A`, `80:E247` |
| Foreground camera DP $1E48 | +$2C | 2 | Left focus threshold of 128. | `80:E1E7` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `87:C11E` | `EA 8E 84` | encoded | `84:8EEA` | `87:C11D` | Advance the folding pose before reading its marker. |
| `87:C141` | `15 C2` | `87` | `87:C215` | `87:C140` | Enter the movement loader without moving yet. |
| `87:C15C` | `15 C2` | `87` | `87:C215` | `87:C15B` | Reload on expiry during active motion. |
| `87:C16D` | `0A 82 82` | encoded | `82:820A` | `87:C16C` | Apply the selected movement. |
| `80:DE13` | `CB E1` | `80` | `80:E1CB` | `80:DE12` | Advance all four limits after the follow pass. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 87:C11D

In the regular actor, the final folding marker launches the camera change.

```asm
; Source    M   X   Instruction       Interpretation
87:C11D   8   8   JSL $848EEA       ; Refresh the marker for this held pose.
87:C121   8   8   LDX $0F
87:C123   8   8   BPL $87:C143      ; The drop path still runs on visit 15. Visit 16 takes the negative case.
87:C125   8   8   LDA #$04
87:C127   8   8   STA $03
87:C129   8   8   REP #$20
87:C12B  16   8   LDA #$D2A0
87:C12E  16   8   STA $20           ; Next visit uses $86:D2A0 and corrects the one-pixel overlap.
87:C130  16   8   LDA #$1760
87:C133  16   8   STA $1E5E         ; Request a minimum of 5984 in place of 5584.
87:C136  16   8   LDA #$1760
87:C139  16   8   STA $1E60         ; Request the same maximum in place of 6400.
87:C13C  16   8   SEP #$20
87:C13E   8   8   STZ $35
87:C140   8   8   JMP $C215         ; Prepare motion with zero displacement on this call.
```

### 87:C157

The actor and rider move before the camera does.

```asm
; Source    M   X   Instruction       Interpretation
87:C157   8   8   DEC $33           ; The first row expires on visit 80.
87:C159   8   8   BNE $87:C16C
87:C15B   8   8   JSR $C215         ; The second row moves left on the very same call.
87:C15E   8   8   BPL $87:C16C      ; The terminal row on 228 suppresses further displacement.
87:C160   8   8   LDA #$40
87:C162   8   8   STA $0C11
87:C165   8   8   LDA #$04
87:C167   8   8   STA $02
87:C169   8   8   STZ $03
87:C16B   8   8   RTS
```

### 87:C16C

Move the deck first.

```asm
; Source    M   X   Instruction       Interpretation
87:C16C   8   8   JSL $82820A       ; The horizontal rate is still zero on visits 77 through 79.
87:C170   8   8   RTS
```

### 80:DE12

After the phase and pulse, advance the limits for the next follow.

```asm
; Source    M   X   Instruction       Interpretation
80:DE12  16   8   JSR $E1CB         ; Use the actor request and current clipped origin.
80:DE15  16   8   LDX $00
80:DE17  16   8   BEQ $80:DE1C      ; The independent check leaves optional processing disabled.
80:DE19  16   8   JSR $B5E6
```

### 80:E0F4

During phase two, cap the tentative origin first, then test the player.

```asm
; Source    M   X   Instruction       Interpretation
80:E0F4  16   8   LDA $10
80:E0F6  16   8   CMP $05
80:E0F8  16   8   BPL $80:E118      ; The original maximum is still 6400 during visit 16. On 17 it has already moved inside the tentative view.
80:E0FA  16   8   STA $05           ; On the lower route the first three values that move the player are 5999, 5997 and 5995.
80:E0FC  16   8   CLC
80:E0FD  16   8   ADC #$0100
80:E100  16   8   STA $0000         ; Store the exclusive right edge.
80:E103  16   8   LDA $0BAD
80:E106  16   8   CLC
80:E107  16   8   ADC #$0008
80:E10A  16   8   CMP $0000
80:E10D  16   8   BMI $80:E118      ; Equality also performs the store. Visit 76 rewrites 6249 unchanged.
80:E10F  16   8   LDA $10
80:E111  16   8   CLC
80:E112  16   8   ADC #$00F8
80:E115  16   8   STA $0BAD         ; The next three stores replace only integer X with 6247, 6245 and 6243. The $8C fraction survives.
```

### 80:E1CB

The two requested edges advance independently.

```asm
; Source    M   X   Instruction       Interpretation
80:E1CB  16   8   LDA $16
80:E1CD  16   8   CMP $0E
80:E1CF  16   8   BEQ $80:E20B      ; The existing minimum already matches on every call after 16.
80:E1D1  16   8   CMP $05
80:E1D3  16   8   BMI $80:E1E0      ; The request lies left of the current scroll on 16.
```

### 80:E1E0

In both samples the rider is centered when the release test runs.

```asm
; Source    M   X   Instruction       Interpretation
80:E1E0  16   8   LDA $0BAD
80:E1E3  16   8   SEC
80:E1E4  16   8   SBC $05
80:E1E6  16   8   SEC
80:E1E7  16   8   SBC $2C           ; Integer X minus scroll is 128. Subtracting the focus distance gives zero with carry set.
80:E1E9  16   8   ADC #$0002        ; Adding two with that carry yields three.
80:E1EC  16   8   CMP #$0004
80:E1EF  16   8   BCC $80:E207      ; Take the requested minimum immediately.
```

### 80:E207

Close the opposite edge from the current left coordinate.

```asm
; Source    M   X   Instruction       Interpretation
80:E207  16   8   LDA $16
80:E209  16   8   STA $0E           ; This changes only the effective minimum.
80:E20B  16   8   LDA $18
80:E20D  16   8   CMP $10
80:E20F  16   8   BEQ $80:E24B      ; Once the effective maximum reaches 5984, the next call skips this calculation.
80:E211  16   8   CMP $05
80:E213  16   8   BPL $80:E220      ; The moving right edge is still beyond its request.
80:E215  16   8   LDA $05
80:E217  16   8   SEC
80:E218  16   8   SBC $0A           ; Subtract the two-pixel step after moving and clipping.
80:E21A  16   8   CMP $18
80:E21C  16   8   BPL $80:E249      ; An even distance can land exactly on 5984.
80:E21E  16   8   BRA $80:E247      ; An odd distance ends with a single-pixel change.
```

### 80:E247

Use the new maximum on the next visit.

```asm
; Source    M   X   Instruction       Interpretation
80:E247  16   8   LDA $18           ; Clamp the last odd step at the request.
80:E249  16   8   STA $10           ; After 16 the first effective maxima are 6082 and 6119.
```

## Sources

- `docs/parity/native-code/x1/x1-camera-scroll.md`
- `docs/parity/native-code/x1/x1-shared-87c242.md`
- `tools/parity/test_x1_boarding_overlap.py`
- `tools/parity/test_x1_boarding_camera.py`

## Open questions

- The focused checks run the actor and foreground camera from selected contact conditions. No input, terrain, region updates, interrupts, jobs or presentation. The optional replay checks the two real approaches in separate scheduler windows.
- With starting X 6232 the moving edge never changes the rider position. At 6233 it pushes once by a pixel. At 6237 the three changes total five. From 6238 through the tested rightmost contact at 6262 the maximum adjustment is six. The deck starts moving left at the same speed as the camera one visit later, on 80.
