# X1 — Upper cave entry, camera convergence and six actual wall pieces

X1 USA v1.0, $87:FB91 at headerless file offset $03FB91. The approach admits stage 02 event $1D before the player reaches its threshold. Completing camera convergence starts six successive piece requests. All six use the first item slot and land on the changing foreground. The final request releases the player and creates RT-55J while that piece is still falling.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1E4D | 2 | Current camera left. | `87:FB96` |
| Low WRAM | $1E60 | 2 | Target right bound and convergence comparison. | `87:FB88`, `87:FB93` |
| Low WRAM | $1F49 | 1 | Convergence latch, word clear also reaches $1F4A. | `87:FB73`, `87:FBA0` |
| Room direct page | +$04 | 2 | Remaining pieces. Low byte decremented on allocation. | `87:FBA6`, `87:FBD3` |
| Room direct page | +$07 | 2 | Countdown, word initialization and byte reload. | `87:FBAB`, `87:FBAE`, `87:FC05` |
| Room direct page | +$0C | 2 | Enemy slot followed by the room. | `87:FBFB` |
| Piece direct page | +$1C | 2 | Vertical velocity, positive upward. | `87:EF37`, `87:EF62`, `87:EF8C` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `87:FB45` | `55 FB` | `87` | `87:FB55` | `87:FB42` | Wait for entry. |
| `87:FB47` | `91 FB` | `87` | `87:FB91` | `87:FB42` | Wait for the camera. |
| `87:FB49` | `AE FB` | `87` | `87:FBAE` | `87:FB42` | Build the wall. |
| `87:FB4B` | `08 FC` | `87` | `87:FC08` | `87:FB42` | Wait for the actor. |
| `87:FB4D` | `1E FC` | `87` | `87:FC1E` | `87:FB42` | Delay the capsule. |
| `87:FB4F` | `44 FC` | `87` | `87:FC44` | `87:FB42` | Check ownership. |
| `87:FB51` | `64 FC` | `87` | `87:FC64` | `87:FB42` | Remove the wall. |
| `87:FB53` | `C2 FC` | `87` | `87:FCC2` | `87:FB42` | Final delay. |
| `87:FB77` | `E6 9F 84` | encoded | `84:9FE6` | `87:FB76` | Start restricted player action. |
| `87:FBB3` | `B9 82 82` | encoded | `82:82B9` | `87:FBB2` | Find an item. |
| `87:FBD8` | `FE 9F 84` | encoded | `84:9FFE` | `87:FBD7` | Clear restricted action. |
| `87:FBDC` | `21 83 82` | encoded | `82:8321` | `87:FBDB` | Find a regular actor. |
| `87:EF47` | `E8 81 82` | encoded | `82:81E8` | `87:EF46` | Move the piece. |
| `87:EF4B` | `BE 91 84` | encoded | `84:91BE` | `87:EF4A` | Resolve the map. |
| `87:EF7F` | `11 80 84` | encoded | `84:8011` | `87:EF7E` | Apply the offset command. |
| `87:EF83` | `98 83 82` | encoded | `82:8398` | `87:EF82` | Retire the piece. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 87:FB40

Slot $1D08, DBR $86.

```asm
; Source    M   X   Instruction       Interpretation
87:FB40   8   8   LDX $01
87:FB42   8   8   JMP ($FB45,X)     ; Eight even offsets. Each handler returns directly to the scheduler.
```

### 87:FB55

Compare the player with room X plus 48.

```asm
; Source    M   X   Instruction       Interpretation
87:FB55   8   8   REP #$20
87:FB57  16   8   LDA $0BAD
87:FB5A  16   8   SEC
87:FB5B  16   8   SBC #$0030        ; Subtract 48 using word coordinates.
87:FB5E  16   8   CMP $05
87:FB60  16   8   SEP #$20
87:FB62   8   8   BCS $87:FB6F      ; Carry clear at 1582. Set at 1584.
87:FB64   8   8   JSL $82806E       ; Retirement check while waiting.
87:FB68   8   8   BCC $87:FB6E
```

### 87:FB6F

Lock the player and set equal target bounds.

```asm
; Source    M   X   Instruction       Interpretation
87:FB6F   8   8   LDA #$02
87:FB71   8   8   STA $01
87:FB73   8   8   INC $1F49         ; Set the convergence latch.
87:FB76   8   8   JSL $849FE6       ; Player action becomes $1E.
87:FB7A   8   8   REP #$20
87:FB7C  16   8   LDA #$0100
87:FB7F  16   8   STA $1E6E
87:FB82  16   8   STA $1E68         ; Vertical targets 256.
87:FB85  16   8   LDA #$0600
87:FB88  16   8   STA $1E60
87:FB8B  16   8   STA $1E5E         ; Horizontal targets 1536.
87:FB8E  16   8   SEP #$20
87:FB90   8   8   RTL
```

### 87:FB91

Compare the camera before the next follow step.

```asm
; Source    M   X   Instruction       Interpretation
87:FB91   8   8   REP #$20
87:FB93  16   8   LDA $1E60
87:FB96  16   8   CMP $1E4D         ; Actual camera left.
87:FB99  16   8   BNE $87:FBAD      ; Stay in phase two until equal.
87:FB9B  16   8   LDA #$0004
87:FB9E  16   8   STA $01
87:FBA0  16   8   STZ $1F49         ; Clear the latch as a word.
87:FBA3  16   8   LDA #$0006
87:FBA6  16   8   STA $04           ; Initialize the counter as a word over the old room coordinates.
87:FBA8  16   8   LDA #$003C
87:FBAB  16   8   STA $07           ; Initialize the 60-visit delay.
87:FBAD  16   8   RTL
```

### 87:FBAE

Advance the piece timer.

```asm
; Source    M   X   Instruction       Interpretation
87:FBAE   8   8   DEC $07
87:FBB0   8   8   BNE $87:FC07      ; Return until expiration.
87:FBB2   8   8   JSL $8282B9       ; Find a 48-byte item slot. The index comes back at word width.
```

### 87:FBB6

Every request here succeeds.

```asm
; Source    M   X   Instruction       Interpretation
87:FBB6   8  16   BEQ $87:FBBB      ; Branch on free slot.
```

### 87:FBBB

Use the item slot and count down toward the enemy request.

```asm
; Source    M   X   Instruction       Interpretation
87:FBBB   8  16   INC $0000,X
87:FBBE   8  16   LDA #$11
87:FBC0   8  16   STA $000A,X       ; Item $11.
87:FBC3   8  16   REP #$20
87:FBC5  16  16   LDA #$0610
87:FBC8  16  16   STA $0005,X
87:FBCB  16  16   LDA #$0100
87:FBCE  16  16   STA $0008,X       ; Publish at (1552,256).
87:FBD1  16  16   SEP #$20
87:FBD3   8  16   DEC $04
87:FBD5   8  16   BNE $87:FC03      ; Five reloads of sixty.
87:FBD7   8  16   JSL $849FFE       ; Release action $1E before allocating RT-55J.
87:FBDB   8  16   JSL $828321
87:FBDF   8  16   BNE $87:FBFE
87:FBE1   8  16   INC $0000,X
87:FBE4   8  16   LDA #$09
87:FBE6   8  16   STA $000A,X       ; Selector nine.
87:FBE9   8  16   LDA #$06
87:FBEB   8  16   STA $01           ; Room phase six.
87:FBED   8  16   REP #$20
87:FBEF  16  16   LDA #$06D0
87:FBF2  16  16   STA $0005,X
87:FBF5  16  16   LDA #$00E0
87:FBF8  16  16   STA $0008,X       ; Spawn at (1744,224).
87:FBFB  16  16   STX $0C           ; The marker pointer field now holds $0E68.
87:FBFD  16  16   RTL
```

### 87:FC03

Successful nonfinal allocation.

```asm
; Source    M   X   Instruction       Interpretation
87:FC03   8  16   LDA #$3C
87:FC05   8  16   STA $07           ; Reload only the low timer byte.
87:FC07   8  16   RTL
```

### 87:EF35

Initialize the piece and resolve terrain on its own schedule.

```asm
; Source    M   X   Instruction       Interpretation
87:EF35   8   8   REP #$20
87:EF37  16   8   STZ $1C           ; Clear velocity.
87:EF39  16   8   STZ $1A
87:EF3B  16   8   LDA #$DB4E
87:EF3E  16   8   STA $20
87:EF40  16   8   SEP #$20
87:EF42   8   8   LDA #$40
87:EF44   8   8   STA $1E           ; Vertical decrement 64.
87:EF46   8   8   JSL $8281E8
87:EF4A   8   8   JSL $8491BE
87:EF4E   8   8   LDA $2B
87:EF50   8   8   AND #$04
87:EF52   8   8   BEQ $87:EF8E      ; Wait for floor contact.
87:EF54   8   8   LDA #$10
87:EF56   8   8   JSL $84A333
87:EF5A   8   8   LDA #$1A
87:EF5C   8   8   JSL $8088CD
87:EF60   8   8   REP #$20
87:EF62  16   8   LDA $1C
87:EF64  16   8   CMP #$FE00
87:EF67  16   8   BMI $87:EF86      ; A sufficiently negative signed difference takes the rebound path.
87:EF69  16   8   LDA $05
87:EF6B  16   8   SEC
87:EF6C  16   8   SBC #$0008
87:EF6F  16   8   STA $002C         ; Supply piece X minus eight.
87:EF72  16   8   LDA $08
87:EF74  16   8   SEC
87:EF75  16   8   SBC #$0008
87:EF78  16   8   STA $002E         ; Supply piece Y minus eight.
87:EF7B  16   8   LDA #$0000
87:EF7E  16   8   JSL $848011       ; Foreground command zero with the supplied offset.
87:EF82  16   8   JML $828398       ; Free before the next request.
```

### 87:EF86

Reflect and reduce the incoming velocity.

```asm
; Source    M   X   Instruction       Interpretation
87:EF86  16   8   EOR #$FFFF
87:EF89  16   8   INC A             ; Negate the word.
87:EF8A  16   8   LSR A
87:EF8B  16   8   LSR A
87:EF8C  16   8   STA $1C           ; Store one quarter of the magnitude.
87:EF8E  16   8   JML $8280B4       ; Shared tail.
```

## Sources

- `docs/parity/native-code/x1/x1-event-1d.md`
- `docs/parity/native-code/x1/x1-shared-81cc0c.md`
- `docs/parity/native-code/x1/x1-shared-81cd5c.md`
- `docs/parity/native-code/x1/x1-pool-f3cf-0d.md`
- `docs/parity/native-code/x1/x1-pool-f6a5-04.md`
- `docs/parity/native-code/x1/x1-service-84a4ab.md`
- `docs/parity/native-code/x1/x1-life-cycle.md`
- `docs/parity/native-code/x1/x1-actor-18.md`
- `docs/parity/native-code/x1/x1-pool-f336-0d.md`
- `tools/parity/test_x1_chameleon_axemax.py`
- `tools/parity/test_x1_sky_claw_capture.py`
- `tools/parity/test_x1_rt55j.py`
- `tools/parity/native_x1_cave.py`
- `docs/levels/x1-chameleon-arena.md`
- `tools/parity/test_x1_cave_body.py`

## Open questions

- Use stage 02 checkpoint zero with Body already owned, maximum health 32, the full-health command enabled and one spare. Use the foreground, READY and player windows from test_x1_chameleon_axemax. Execute the reset seed store. Hold right from visit 175 through 250, then align once in the upper corridor with player (1510,431) and camera (1278,256), before marker 23. The route to this alignment and acquisition are open. Visit numbers count scheduler calls. Omit cartridge operations, interrupts, concurrent uploads and presentation.
- Right through 369, idle through 769, right through 828, left through 879, right through 882. Start the four-visit attack commands on 883 and 1085. Jump from 1038 through 1082, adding right through 1060. Otherwise idle until 1858. Use the separate fall suffix at $81:8542 after stopping at $81:8526 on visit 1061, retaining WRAM and the CPU return stack.
- The marker at $7E:FA75 is claimed on 251. Player X reaches 1584 on 300. Camera X stays 1456 on 300 and 301 before moving two pixels per visit to 1536 on 341. The item spawns on 401, 461, 521, 581, 641 and 701. Command zero executes on 454, 508, 562, 615, 665 and 714. Enemy HP first initializes on 702 and landing is visible on 747.
- The room allocator succeeds throughout this approach. Exhaustion and the fallback exits remain separate from this timing.
