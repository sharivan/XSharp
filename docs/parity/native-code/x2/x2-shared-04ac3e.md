# X2 — Magna Centipede arrival, tail slot order and gauge handoff

Entry `$04:AC3E` at file offset `$022C3E` in the unheadered image. X2 USA, DBR=$06, M8/X8 and binary arithmetic at the event dispatch. D selects the type 3 ID $34 body or its indicated companion. Follows the last arrival contraction in x2-shared-04b740. On changing assembly, the body reserves role one, exchanges pointers and publishes a script request. Allocation failure leaves the old pointer in place. The linked script then advances on its own visits. Only the body marker starts the gauge.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 ID $34 role 0 | +$0C | 2 | Raw tail slot address. Only replaced after a successful reservation. | `04:B308`, `04:B354` |
| Type 3 ID $34 role 1 | +$0C | 2 | Reciprocal body address installed at reservation. | `04:B30D` |
| Type 3 ID $34 role 0 | +$02 | 1 | Arrival phase in even byte offsets. | `04:AB95`, `04:AC4C`, `04:AC5A` |
| Type 3 ID $34 role 0 | +$0F | 1 | Body marker bit seven. The tail marker is independent. | `04:AC54` |
| Type 3 ID $34 role 0 | +$10 | 1 | Body wait initialized to sixty and then reused for the two-visit gauge interval. | `04:AC3C`, `04:AC46`, `04:AC5E` |
| Type 3 ID $34 role 1 | +$10 | 1 | Tail selector with bit seven indicating a pending request. | `04:B358`, `04:B213` |
| Type 3 ID $34 role 1 | +$2C | 1 | Local bit six suppresses the tail submission only. | `04:B20D`, `04:B21B` |
| Low WRAM | $1F55 | 1 | Nonzero suppresses submission after the animation update. | `04:B216` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:AB9E` | `A8 AB` | `04` | `04:ABA8` | `04:AB97` | Arrival phase offset $00. |
| `04:ABA0` | `F0 AB` | `04` | `04:ABF0` | `04:AB97` | Arrival phase offset $02. |
| `04:ABA2` | `46 AC` | `04` | `04:AC46` | `04:AB97` | Arrival phase offset $04. |
| `04:ABA4` | `54 AC` | `04` | `04:AC54` | `04:AB97` | Arrival phase offset $06. |
| `04:ABA6` | `68 AC` | `04` | `04:AC68` | `04:AB97` | Arrival phase offset $08. |
| `04:B1FF` | `05 B2` | `04` | `04:B205` | `04:B1FC` | Role one lifetime offset $00. |
| `04:B201` | `13 B2` | `04` | `04:B213` | `04:B1FC` | Role one lifetime offset $02. |
| `04:B203` | `CE B1` | `04` | `04:B1CE` | `04:B1FC` | Role one lifetime offset $04. |
| `04:AB9B` | `59 D8 00` | encoded | `00:D859` | `04:AB9A` | Submit the body after its phase returns. |
| `04:AC3F` | `F2 B2` | `04` | `04:B2F2` | `04:AC3E` | Request role one. |
| `04:AC44` | `52 B3` | `04` | `04:B352` | `04:AC43` | Always start script zero and send a request, including on failure. |
| `04:AC51` | `52 B3` | `04` | `04:B352` | `04:AC50` | Start body eight and request tail selector $24. |
| `04:AC63` | `52 B3` | `04` | `04:B352` | `04:AC62` | Start body nine and request tail selector $25. |
| `04:AC66` | `94 B3` | `04` | `04:B394` | `04:AC65` | Advance the body only. Its next visit reads the new marker. |
| `04:B2F3` | `E5 DA 00` | encoded | `00:DAE5` | `04:B2F2` | Scan the fifteen type-three header words. Return M8/X16. |
| `04:B306` | `7E B4` | `04` | `04:B47E` | `04:B305` | Copy the slot tile byte and combined attributes while X is wide. |
| `04:B311` | `D4 E2 08` | encoded | `08:E2D4` | `04:B310` | Copy only the integer coordinates. |
| `04:B360` | `90 C6 08` | encoded | `08:C690` | `04:B35F` | Initialize the body script immediately. |
| `04:B214` | `64 B3` | `04` | `04:B364` | `04:B213` | Consume a pending selector or advance before testing visibility. |
| `04:B220` | `59 D8 00` | encoded | `00:D859` | `04:B21F` | Submit only when both gates allow. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:AB95

Existing introduction dispatch.

```asm
; Source    M   X   Instruction       Interpretation
04:AB95   8   8   LDX $02           ; Read the even phase.
04:AB97   8   8   JSR ($AB9E,X)     ; Call one phase through the local word table.
04:AB9A   8   8   JML $00D859       ; Submit the body after its phase returns.
```

### 04:AC3A

First tail request after the scaled arrival.

```asm
; Source    M   X   Instruction       Interpretation
04:AC3A   8   8   LDA #$3C
04:AC3C   8   8   STA $10           ; Set the body countdown to sixty.
04:AC3E   8   8   JSR $B2F2         ; Request role one.
04:AC41   8   8   LDA #$00
04:AC43   8   8   JMP $B352         ; Always start script zero and send a request, including on failure.
```

### 04:AC46

Sixty-count wait after the allocation visit.

```asm
; Source    M   X   Instruction       Interpretation
04:AC46   8   8   DEC $10           ; Consume one body visit.
04:AC48   8   8   BNE $04:AC53      ; Take the short return until zero.
04:AC4A   8   8   LDA #$06
04:AC4C   8   8   STA $02           ; Select phase six.
04:AC4E   8   8   LDA #$08
04:AC50   8   8   JMP $B352         ; Start body eight and request tail selector $24.
```

### 04:AC53

Wait return.

```asm
; Source    M   X   Instruction       Interpretation
04:AC53   8   8   RTS               ; Leave both scripts unchanged in the body phase.
```

### 04:AC54

Body presentation gate.

```asm
; Source    M   X   Instruction       Interpretation
04:AC54   8   8   LDA $0F           ; Read the existing body marker.
04:AC56   8   8   BPL $04:AC65      ; Nonnegative advances the script and returns.
04:AC58   8   8   LDA #$08
04:AC5A   8   8   STA $02           ; Select phase eight on a negative marker.
04:AC5C   8   8   LDA #$02
04:AC5E   8   8   STA $10           ; Seed two without decrementing.
04:AC60   8   8   LDA #$09
04:AC62   8   8   JMP $B352         ; Start body nine and request tail selector $25.
```

### 04:AC65

Unfinished body pose.

```asm
; Source    M   X   Instruction       Interpretation
04:AC65   8   8   JMP $B394         ; Advance the body only. Its next visit reads the new marker.
```

### 04:B2F2

Allocate and link role one.

```asm
; Source    M   X   Instruction       Interpretation
04:B2F2   8   8   JSL $00DAE5       ; Scan the fifteen type-three header words. Return M8/X16.
```

### 04:B2F6

Commit an available role.

```asm
; Source    M   X   Instruction       Interpretation
04:B2F6   8  16   BNE $04:B314      ; Z clear leaves the old +$0C untouched.
04:B2F8   8  16   INC $0000,X       ; Occupy the first free slot.
04:B2FB   8  16   LDA #$34
04:B2FD   8  16   STA $000A,X       ; Publish ID $34.
04:B300   8  16   LDA #$01
04:B302   8  16   STA $000B,X       ; Assign role one.
04:B305   8  16   JSR $B47E         ; Copy the slot tile byte and combined attributes while X is wide.
04:B308   8  16   STX $0C           ; Install the tail address in the body.
04:B30A   8  16   REP #$20
04:B30C  16  16   TDC
04:B30D  16  16   STA $000C,X       ; Install the body address in the tail.
04:B310  16  16   JSL $08E2D4       ; Copy only the integer coordinates.
04:B314  16  16   SEP #$30          ; Restore both byte widths on either path.
04:B316   8   8   RTS
```

### 04:B352

Existing unconditional send path.

```asm
; Source    M   X   Instruction       Interpretation
04:B352   8   8   REP #$10
04:B354   8  16   LDX $0C           ; Load the cached destination.
04:B356   8  16   ORA #$80          ; Set the pending bit on the body selector.
04:B358   8  16   STA $0010,X       ; Store to the linked address without validation.
04:B35B   8  16   SEP #$10
04:B35D   8   8   AND #$7F          ; Strip the pending bit for the body.
04:B35F   8   8   JSL $08C690       ; Initialize the body script immediately.
04:B363   8   8   RTS
```

### 04:B1FA

Existing role-one dispatch.

```asm
; Source    M   X   Instruction       Interpretation
04:B1FA   8   8   LDX $01           ; The ordinary scan reaches this slot separately.
04:B1FC   8   8   JMP ($B1FF,X)     ; Select entry, update or retirement.
```

### 04:B205

Role-one initialization and visibility order.

```asm
; Source    M   X   Instruction       Interpretation
04:B205   8   8   LDA #$02
04:B207   8   8   STA $01           ; Switch to lifetime two.
04:B209   8   8   LDA #$3F
04:B20B   8   8   STA $16           ; Set assembly $3F.
04:B20D   8   8   STZ $2C           ; Clear the local hide byte.
04:B20F   8   8   LDA #$02
04:B211   8   8   STA $12           ; Set the layer class.
04:B213   8   8   JSR $B364         ; Consume a pending selector or advance before testing visibility.
04:B216   8   8   LDA $1F55
04:B219   8   8   BNE $04:B223      ; Skip submission after global tail loss.
04:B21B   8   8   BIT $2C
04:B21D   8   8   BVS $04:B223      ; Also skip for bit six of the local byte.
04:B21F   8   8   JML $00D859       ; Submit only when both gates allow.
```

### 04:B223

Hidden tail after its animation update.

```asm
; Source    M   X   Instruction       Interpretation
04:B223   8   8   RTL               ; Long return without submitting a sprite.
```

## Sources

- `docs/parity/native-code/x2/x2-magna-centipede.md`
- `docs/parity/native-code/x2/x2-shared-04b740.md`
- `docs/parity/native-code/x2/x2-service-04b394.md`
- `docs/bosses/review/X2-MagnaCentipede.md`
- `docs/bosses/review/magna-centipede/Timing.md`
- `XSharp.Bosses.X2/Controllers/MagnaCentipedeControl.cs`
- `XSharp.Bosses.X2/Controllers/MagnaCentipedeAnimation.cs`
- `XSharp.Bosses.X2/MagnaCentipedeTail.cs`
- `XSharp.Tests/X2MagnaCentipedeControlTests.cs`
- `tools/parity/test_x2_bank01_pickups.py`
- `tools/parity/test_x2_bank04_centipede.py`

## Open questions

- Run stage 5 event 118 ($29:E918) and stage 12 event 18 ($29:FDB7) at (7616,1466) and (704,1210). Use each original foreground. Place the camera 192 pixels left and 186 above the marker. Use $00:D1C1 with the body at $0D18 and all other slots initially free. Count admission as zero. Both rooms transform on 0 through 30, create and dispatch the $0D58 tail on 31 and spend the final wait count on 91. Body and tail receive script eight that visit. On 139 the body marker is $80 and the tail marker is zero. On 140 both receive nine. Health increments every even visit from 142 to 204. Release is 206. The first combat turn at 207 selects script zero and changes HP $A0 to $20.
- The serialized relative command has one pending byte. Reversing the first two slot addresses delays initialization until 32 and script eight until 92. Sending eight then nine between two visits consumes only nine. The next visit decrements duration six to five, including when hidden by either flag. MagnaCentipedeTail.Handle accepts a body step directly. The delayed and overwritten cases require a separate scheduler or explicit tests of provider order.
- Fill all fifteen header words and seed +$0C with zero or $0D98 before $04:AC0B. The failed request writes $80 to $0010 or $0DA8, then $88 when the wait expires. The later combat alignment also copies body X, Y and attributes to this unvalidated address. MagnaCentipedeTail.SpawnFor returns null when its pool is full. This is a pressure control only. No normal encounter has been shown to reach a stale target.
- Run the real relocation at $00:CE41 with idle $7F5E and zero-filled device reads for $6000..645F. Intercept $00:849D and $00:8457 at the command boundary. Reset queue cursors every visit. These tests measure CPU scheduling, excluding actual device rendering, unrelated actors and player input. Rematch results are for the event itself, independent of teleporter admission.
