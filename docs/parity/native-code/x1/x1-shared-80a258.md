# X1 — Moving scene record and the four random draws after each successful allocation

X1 USA v1.0, $80:A258 at headerless file offset $002258. The second companion submits a pointer to $0E68 before moving, then samples its updated integer position for new small records. With the transient clear, 720 updates move it from (112,112) to (89.5,202). A 60-visit stationary period follows. Only clock residues zero modulo four attempt allocation. Only a successful reservation consumes four random draws and emits a command. The next main-loop call scans the same pool immediately.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| D = $0E68 | +$01 | 1 | Local phase 0, 2, 4, 6. | `80:A25C`, `80:A26B`, `80:A2B5`, `80:A2C9` |
| D = $0E68 | +$04 | 3 | Horizontal 16.8 position. Only the integer word is sampled by the child. | `80:A286`, `80:A2A7`, `80:A35A` |
| D = $0E68 | +$07 | 3 | Vertical 16.8 position, low byte first. | `80:A28B`, `80:A2A7`, `80:A346` |
| D = $0E68 | +$0C | 2 | Motion count, then a byte timer in the same storage. | `80:A29A`, `80:A2AD`, `80:A2B9`, `80:A2C3` |
| D = $0E68 | +$12 | 1 | Queue displacement four. | `80:A27F`, `80:A29E` |
| D = $0E68 | +$16 | 1 | Pose group. | `80:A275`, `80:A279` |
| D = $0E68 | +$1A | 2 | Signed horizontal speed. | `80:A290`, `80:A2A7` |
| D = $0E68 | +$1C | 2 | Signed vertical speed. | `80:A295`, `80:A2A7` |
| Low WRAM | $0B9B | 1 | One attempt per admitted movement visit. Clock zero is eligible. | `80:A316`, `80:A319` |
| Low WRAM | $0BA6 | 2 | Shared generator state. Each draw updates the high byte to the high byte of three times the old word modulo 65536, then adds that high byte to the old low byte modulo 256. That sum supplies the sampled low bits. | `80:A326`, `80:A33A`, `80:A34B`, `80:A361` |
| Low WRAM | $0000 | 1 | Scratch holding two times the first sampled bit. | `80:A32D`, `80:A332` |
| Child at X16 | +$00 | 2 | Status and phase word. Success reserves the slot by setting the low byte to one. | `80:A323` |
| Child at X16 | +$05 | 2 | Child integer X. | `80:A35C` |
| Child at X16 | +$08 | 2 | Child integer Y. | `80:A348` |
| Child at X16 | +$0A | 1 | Pose selector zero or six, consumed in the scene-specific pool scan. | `80:A335` |
| Group $AD at $AF:E88C | +$000E | 2 | Selector $07. Add the word to the group base for $AF:E933. Initial duration 16, marker $80 and image $20. | `80:A279` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:A052` | `58 A2` | `80` | `80:A258` | `80:A051` | Call the companion. |
| `80:A261` | `69 A2` | `80` | `80:A269` | `80:A25E` | Offset $00. Setup. |
| `80:A263` | `A3 A2` | `80` | `80:A2A3` | `80:A25E` | Offset $02. Movement. |
| `80:A265` | `BF A2` | `80` | `80:A2BF` | `80:A25E` | Offset $04. Hold. |
| `80:A267` | `CC A2` | `80` | `80:A2CC` | `80:A25E` | Offset $06. Idle. |
| `80:A27A` | `07 8F 84` | encoded | `84:8F07` | `80:A279` | Choose pose. |
| `80:A29F` | `B4 80 82` | encoded | `82:80B4` | `80:A29E` | Initial pointer. |
| `80:A2A4` | `B4 80 82` | encoded | `82:80B4` | `80:A2A3` | Pre-move pointer. |
| `80:A2A8` | `0A 82 82` | encoded | `82:820A` | `80:A2A7` | Two-axis motion. |
| `80:A2BC` | `16 A3` | `80` | `80:A316` | `80:A2BB` | Attempt allocation. |
| `80:A2C0` | `B4 80 82` | encoded | `82:80B4` | `80:A2BF` | Stationary pointer. |
| `80:A31E` | `D3 82 82` | encoded | `82:82D3` | `80:A31D` | Find vacancy. |
| `80:A327` | `86 90 84` | encoded | `84:9086` | `80:A326` | Selector draw. |
| `80:A33B` | `86 90 84` | encoded | `84:9086` | `80:A33A` | Vertical draw. |
| `80:A34C` | `86 90 84` | encoded | `84:9086` | `80:A34B` | Horizontal draw. |
| `80:A362` | `86 90 84` | encoded | `84:9086` | `80:A361` | Command draw. |
| `80:A36B` | `CD 88 80` | encoded | `80:88CD` | `80:A36A` | Zero-parameter command. |
| `AF:A207` | `8C E8 AF` | encoded | `AF:E88C` | `80:A279` | Group $AD. Each selector addresses a relative word from this base. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:A051

One of the five short calls in x1-shared-80891b. The outer dispatcher and its companions are in program bank $80.

```asm
; Source    M   X   Instruction       Interpretation
80:A051   8   8   JSR $A258         ; After the first record and immediately before $80:A2CD.
```

### 80:A258

M8/X8 dispatch under DBR $86. Binary arithmetic. The preceding D = $1428 is discarded.

```asm
; Source    M   X   Instruction       Interpretation
80:A258   8   8   PEA $0E68
80:A25B   8   8   PLD               ; D = $0E68 throughout this routine.
80:A25C   8   8   LDX $01           ; Byte offset at $0E69.
80:A25E   8   8   JMP ($A261,X)     ; Jump to one of four handlers. No active byte or range check.
```

### 80:A269

Setup, counted as visit one.

```asm
; Source    M   X   Instruction       Interpretation
80:A269   8   8   LDA #$02
80:A26B   8   8   STA $01           ; Choose motion on the following visit.
80:A26D   8   8   LDA #$2B
80:A26F   8   8   STA $11           ; Display attributes $2B.
80:A271   8   8   STZ $18
80:A273   8   8   LDA #$AD
80:A275   8   8   STA $16           ; Pose group $AD.
80:A277   8   8   LDA #$07
80:A279   8   8   JSL $848F07       ; Selector seven starts on a negative marker. There is no animation tick here.
80:A27D   8   8   LDA #$04
80:A27F   8   8   STA $12           ; Queue displacement four means $09E0 with count $EA.
80:A281   8   8   REP #$20
80:A283  16   8   LDA #$0070
80:A286  16   8   STA $05           ; Integer X starts at 112. The fraction comes from the transient reset.
80:A288  16   8   LDA #$0070
80:A28B  16   8   STA $08           ; Same integer Y.
80:A28D  16   8   LDA #$FFF8
80:A290  16   8   STA $1A           ; Horizontal 8.8 step $FFF8, minus 8/256 pixel.
80:A292  16   8   LDA #$FFE0
80:A295  16   8   STA $1C           ; Vertical 8.8 step $FFE0, subtracted to move down 32/256 pixel.
80:A297  16   8   LDA #$02D0
80:A29A  16   8   STA $0C           ; 720 updates use the word at +$0C.
80:A29C  16   8   SEP #$20
80:A29E   8   8   JSL $8280B4       ; Test and submit the initial position once.
80:A2A2   8   8   RTS
```

### 80:A2A3

Motion. Gate the pointer at the pre-move origin. The consumer can see the later coordinates.

```asm
; Source    M   X   Instruction       Interpretation
80:A2A3   8   8   JSL $8280B4       ; Visibility rejection does not suppress movement or child creation.
80:A2A7   8   8   JSL $82820A       ; Add X velocity and subtract Y velocity at 16.8 precision.
80:A2AB   8   8   REP #$20
80:A2AD  16   8   DEC $0C           ; Spend one full word count.
80:A2AF  16   8   SEP #$20
80:A2B1   8   8   BNE $80:A2BB      ; SEP retained the word decrement's Z flag.
80:A2B3   8   8   LDA #$04
80:A2B5   8   8   STA $01           ; At zero enter phase four.
80:A2B7   8   8   LDA #$3C
80:A2B9   8   8   STA $0C           ; Only the low byte becomes 60. The high byte is already zero.
80:A2BB   8   8   JSR $A316         ; Even the final moving visit may create a child.
80:A2BE   8   8   RTS
```

### 80:A2BF

Stationary phase four.

```asm
; Source    M   X   Instruction       Interpretation
80:A2BF   8   8   JSL $8280B4       ; Continue submitting for 60 visits.
80:A2C3   8   8   DEC $0C           ; Byte countdown, no motion or child creation.
80:A2C5   8   8   BNE $80:A2CB
80:A2C7   8   8   LDA #$06
80:A2C9   8   8   STA $01           ; Switch to the terminal handler on visit 781 with uninterrupted updates.
80:A2CB   8   8   RTS
```

### 80:A2CC

Phase six.

```asm
; Source    M   X   Instruction       Interpretation
80:A2CC   8   8   RTS               ; Idle with D = $0E68, M8/X8 and N/Z clear from the index load. No general register result is consumed.
```

### 80:A316

Local producer at file offset $002316. The existing x1-actor-death-rogumer-cannon listing describes the shared vacancy search.

```asm
; Source    M   X   Instruction       Interpretation
80:A316   8   8   LDA $0B9B
80:A319   8   8   AND #$03          ; Gate by the low two bits of the scheduler counter.
80:A31B   8   8   BNE $80:A36E      ; Skip allocation on three residues.
80:A31D   8   8   JSL $8282D3       ; Search the first zero word at $1928 + 32*n for n = 0..30. Returns M8/X16. Z set on success.
80:A321   8   8   BNE $80:A36E      ; A full pool skips all four draws and the command. The exit resets index width.
```

### 80:A323

Successful allocation. X is the absolute low-WRAM address of the selected record. D remains the moving parent.

```asm
; Source    M   X   Instruction       Interpretation
80:A323   8  16   INC $0000,X       ; Increment only the low activity byte, leaving child phase zero.
80:A326   8  16   JSL $849086       ; First draw.
80:A32A   8  16   AND #$01
80:A32C   8  16   ASL A
80:A32D   8  16   STA $0000         ; Keep twice its low bit in absolute scratch.
80:A330   8  16   ASL A
80:A331   8  16   CLC
80:A332   8  16   ADC $0000
80:A335   8  16   STA $000A,X       ; Six times the bit gives selector zero or six.
80:A338   8  16   REP #$20
80:A33A  16  16   JSL $849086       ; Second draw. Use five low bits from the result.
80:A33E  16  16   AND #$001F
80:A341  16  16   EOR #$FFFF
80:A344  16  16   INC A
80:A345  16  16   CLC
80:A346  16  16   ADC $08           ; Parent integer Y minus 0..31 modulo 65536.
80:A348  16  16   STA $0008,X       ; Do not touch the retained fractional byte.
80:A34B  16  16   JSL $849086       ; Third draw.
80:A34F  16  16   AND #$003F
80:A352  16  16   LSR A             ; Magnitude bits 1..5. Bit zero enters C.
80:A353  16  16   BCC $80:A359      ; Even leaves the offset positive. Odd negates it. Magnitude zero has two encodings.
80:A355  16  16   EOR #$FFFF
80:A358  16  16   INC A
80:A359  16  16   CLC
80:A35A  16  16   ADC $05           ; Add to the parent's updated integer X.
80:A35C  16  16   STA $0005,X
80:A35F  16  16   SEP #$30          ; Truncate X after both word writes.
80:A361   8   8   JSL $849086       ; Fourth draw.
80:A365   8   8   AND #$03
80:A367   8   8   CLC
80:A368   8   8   ADC #$93          ; Command in $93..$96.
80:A36A   8   8   JSL $8088CD       ; Issue once with parameter zero.
80:A36E   8   8   SEP #$10          ; M8/X8 on all exits. The command path can leave N/Z from its restored index. No caller branches on the result.
80:A370   8   8   RTS
```

## Sources

- `docs/parity/native-code/x1/x1-shared-80891b.md`
- `docs/parity/native-code/x1/x1-shared-808bcb.md`
- `docs/parity/native-code/x1/x1-shared-8088a2.md`
- `docs/parity/native-code/x1/x1-actor-08.md`
- `docs/parity/native-code/x1/x1-actor-death-rogumer-cannon.md`
- `docs/parity/native-code/x1/x1-service-8280b4.md`
- `docs/parity/native-code/x1/x1-service-848fca.md`
- `XSharp/Engine/X1SmallEffectSlots.cs`
- `XSharp/Engine/Entities/Effects/X1SmallExplosionEffect.cs`
- `XSharp.Tests/X1ExplosionSlotTests.cs`
- `tools/parity/test_x1_scene_services.py`

## Open questions

- Regression case. With D = $0E68, integer parent (100,130), clock zero, first slot vacant and generator $1A2B, the four draws produce selector six, child (119,126), command $93 and final state $466C. Repeat with the pool full. Neither generator nor command cursor should advance.
- FindFreeX1SmallEffectSlot supports a 31-slot search before random draws. X1ExplosionSlotTests verifies a separate generic explosion still queues its command on failure. This scene suppresses the command on failure and initializes a different pose group. Keep these allocation contracts separate.
- At one clock increment per uninterrupted update there are 180 eligible movement visits. Measure scheduler omissions and competing allocations before treating that as the number of live spawns. The same algorithm has not been established for X2 or X3.
