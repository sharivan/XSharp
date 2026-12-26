# X3 — Periodic defeat requests change radius before the flashes finish

$3F:E34A (headerless file offset $1FE34A). In shared worker phase 2 the same actor visit may request a moving effect and then a periodic $02/$05 burst. The periodic counter decrements independently of $09CC. The producer in x3-shared-0096f6 changes the phase before each flash group. Under a declared one-pass schedule this gives 43 periodic requests for Hell Crusher, including a wider fifth request. D is the actor, DBR=$06, M8/X8 with binary arithmetic.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor | +$36 | 1 | Decrement-first delay reloaded by current phase. | `3F:E225`, `3F:E34A`, `3F:E358` |
| Actor | +$34 | 1 | Set to 1 when the hide signal arrives. | `3F:E23D` |
| Low WRAM | $0058 | 1 | Phase from the slot $20 palette task. | `3F:E22A`, `3F:E352` |
| Low WRAM | $1FAE | 1 | Stage zero disables the optional request and selects a fixed spread. | `3F:E24D`, `3F:E35E` |
| Low WRAM | $0000 | 4 | Pair of signed minima replaced by final integer X and Y. | `3F:E368`, `3F:E36B`, `07:FE2F`, `07:FE46` |
| Low WRAM | $0004 | 4 | Pair of masks, then masked draws, then selector and subtype in the first word. | `3F:E371`, `3F:E374`, `07:FE22`, `07:FE39`, `07:FE4C` |
| Effect | +$0A | 2 | ID $02, subtype $05. | `04:D6BE`, `04:D6CA` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `3F:E20E` | `14 E2` | `3F` | `3F:E214` | `3F:E20B` | Post timer. |
| `3F:E210` | `2A E2` | `3F` | `3F:E22A` | `3F:E20B` | Active bursts. |
| `3F:E212` | `58 E2` | `3F` | `3F:E258` | `3F:E20B` | Wait for negative signal. |
| `3F:E228` | `93 E3` | `3F` | `3F:E393` | `3F:E227` | Transition to common tail. |
| `3F:E246` | `00 80 01` | encoded | `01:8000` | `3F:E245` | Hide command. |
| `3F:E253` | `FC E2` | `3F` | `3F:E2FC` | `3F:E252` | Optional moving effect. |
| `3F:E256` | `4A E3` | `3F` | `3F:E34A` | `3F:E255` | Periodic update. |
| `3F:E34F` | `09 FE 07` | encoded | `07:FE09` | `3F:E34E` | Select CPU command. |
| `3F:E390` | `19 FE 07` | encoded | `07:FE19` | `3F:E38F` | Draw two coordinates. |
| `3F:E39E` | `80 E4 00` | encoded | `00:E480` | `3F:E39D` | Special submission. |
| `3F:E3A2` | `36 D6 02` | encoded | `02:D636` | `3F:E3A1` | Ordinary submission. |
| `07:FE0A` | `35 BE 04` | encoded | `04:BE35` | `07:FE09` | Command draw. |
| `07:FE16` | `00 80 01` | encoded | `01:8000` | `07:FE15` | CPU request queue. |
| `07:FE1C` | `35 BE 04` | encoded | `04:BE35` | `07:FE1B` | X draw. |
| `07:FE33` | `35 BE 04` | encoded | `04:BE35` | `07:FE32` | Y draw. |
| `07:FE52` | `AE D6 04` | encoded | `04:D6AE` | `07:FE51` | Commit or drop effect. |
| `04:D6B4` | `59 D8 02` | encoded | `02:D859` | `04:D6B3` | Pool search. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:B7C1` | `0337C1` | `3F:E355` | 5 | 1 | 1 | 5 | Valid ordinary phases before the exact-5 exit. |
| `06:B799` | `033799` | `3F:E365`, `3F:E36E` | 5 | 4 | 2 + 2 | 20 | Five pairs of signed minimum and unsigned mask. |
| `06:B7AD` | `0337AD` | `3F:E37B`, `3F:E384` | 5 | 4 | 2 + 2 | 20 | Five pairs of signed minimum and unsigned mask. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 3F:E209

Worker subphase dispatch.

```asm
; Source    M   X   Instruction       Interpretation
3F:E209   8   8   LDX $03           ; Offsets 0,2 and 4 post the palette worker, process bursts and wait for negative status.
3F:E20B   8   8   JMP ($E20E,X)
```

### 3F:E21F

Initialize while posting.

```asm
; Source    M   X   Instruction       Interpretation
3F:E21F   8   8   LDA #$02
3F:E221   8   8   STA $03
3F:E223   8   8   LDA #$01
3F:E225   8   8   STA $36           ; Counter 1 means the first eligible processing visit expires immediately.
3F:E227   8   8   JMP $E393
```

### 3F:E22A

Exact hide signal.

```asm
; Source    M   X   Instruction       Interpretation
3F:E22A   8   8   LDA $0058
3F:E22D   8   8   CMP #$05          ; Status 5 alone selects the hide path here. The ordinary progression is 0..5.
3F:E22F   8   8   BNE $3F:E249
3F:E231   8   8   LDA $1EAA
3F:E234   8   8   BEQ $3F:E23B
3F:E236   8   8   LDA #$02
3F:E238   8   8   TRB $00C1
3F:E23B   8   8   LDA #$01
3F:E23D   8   8   STA $34           ; Post intermediate completion 1.
3F:E23F   8   8   LDA #$04
3F:E241   8   8   STA $03           ; Enter subphase 4 without decrementing the local counter or drawing either effect.
3F:E243   8   8   LDA #$29
3F:E245   8   8   JML $018000
```

### 3F:E249

Burst path.

```asm
; Source    M   X   Instruction       Interpretation
3F:E249   8   8   CMP #$03
3F:E24B   8   8   BCS $3F:E255      ; Phases 3 and 4 allow only the periodic branch.
3F:E24D   8   8   LDA $1FAE
3F:E250   8   8   BEQ $3F:E255
3F:E252   8   8   JSR $E2FC         ; Optional request first for phase below 3 with nonzero stage.
3F:E255   8   8   JMP $E34A         ; Tail jump retains the long return context.
```

### 3F:E34A

Periodic clock and normal stage dimensions.

```asm
; Source    M   X   Instruction       Interpretation
3F:E34A   8   8   DEC $36           ; An initial zero wraps to $FF. Any nonzero result bypasses all three draws.
3F:E34C   8   8   BNE $3F:E393
3F:E34E   8   8   JSL $07FE09       ; The first draw selects the CPU command before either coordinate.
3F:E352   8   8   LDX $0058         ; Reread the shared phase after the command. No bounds test for unexpected values above 5.
3F:E355   8   8   LDA $B7C1,X
3F:E358   8   8   STA $36           ; Reload delays 16,14,12,10,10 for indices 0..4.
3F:E35A   8   8   TXA
3F:E35B   8   8   ASL A             ; Multiply by four in eight bits. Each dimension row has two words.
3F:E35C   8   8   ASL A
3F:E35D   8   8   TAX
3F:E35E   8   8   LDA $1FAE
3F:E361   8   8   BEQ $3F:E379
3F:E363   8   8   REP #$20
3F:E365  16   8   LDA $B799,X       ; Minimum offsets -7,-15,-23,-31,-31 apply on both axes.
3F:E368  16   8   STA $0000
3F:E36B  16   8   STA $0002
3F:E36E  16   8   LDA $B79B,X       ; The mask sequence is $0F,$1F,$2F,$3F,$3F. $2F excludes bit 4, giving disjoint offsets -23..-8 and +9..+24.
3F:E371  16   8   STA $0004
3F:E374  16   8   STA $0006
3F:E377  16   8   BRA $3F:E38D
```

### 3F:E379

Stage zero dimensions.

```asm
; Source    M   X   Instruction       Interpretation
3F:E379   8   8   REP #$20
3F:E37B  16   8   LDA $B7AD,X       ; All five rows start at -63.
3F:E37E  16   8   STA $0000
3F:E381  16   8   STA $0002
3F:E384  16   8   LDA $B7AF,X       ; All five masks are $007F. The delay table is shared.
3F:E387  16   8   STA $0004
3F:E38A  16   8   STA $0006
```

### 3F:E38D

Coordinate request and common tail.

```asm
; Source    M   X   Instruction       Interpretation
3F:E38D  16   8   SEP #$20
3F:E38F   8   8   JSL $07FE19       ; The constructor returns even on exhaustion. Both coordinate draws happen before it.
3F:E393   8   8   LDA $1F72
3F:E396   8   8   BNE $3F:E3A5      ; A nonzero $1F72 skips both submission routes.
3F:E398   8   8   LDA $1EAA
3F:E39B   8   8   BEQ $3F:E3A1
3F:E39D   8   8   JML $00E480       ; With $1EAA nonzero use the special path.
```

### 3F:E3A1

Ordinary tail.

```asm
; Source    M   X   Instruction       Interpretation
3F:E3A1   8   8   JML $02D636       ; Dispatch the standard visibility helper.
```

### 3F:E3A5

Suppressed submission.

```asm
; Source    M   X   Instruction       Interpretation
3F:E3A5   8   8   RTL               ; Return M8/X8, D and DBR preserved. A low is the nonzero gate. N/Z describe it.
```

### 07:FE09

CPU request selection.

```asm
; Source    M   X   Instruction       Interpretation
07:FE09   8   8   JSL $04BE35
07:FE0D   8   8   LSR A             ; Use the generator low bit. Odd selects $23 and even selects $26.
07:FE0E   8   8   LDX #$23
07:FE10   8   8   BCS $07:FE14
07:FE12   8   8   LDX #$26
07:FE14   8   8   TXA
07:FE15   8   8   JML $018000       ; Use the position-aware CPU queue. No audio data is involved.
```

### 07:FE19

Periodic coordinates.

```asm
; Source    M   X   Instruction       Interpretation
07:FE19   8   8   REP #$20
07:FE1B  16   8   JSL $04BE35       ; The next two draws return A16. Only the masked low bits matter.
07:FE1F  16   8   AND $0004
07:FE22  16   8   STA $0004         ; Replace the horizontal mask with the masked horizontal draw.
07:FE25  16   8   LDA $05
07:FE27  16   8   CLC
07:FE28  16   8   ADC $0000
07:FE2B  16   8   CLC
07:FE2C  16   8   ADC $0004
07:FE2F  16   8   STA $0000         ; X integer plus signed minimum plus masked draw, wrapped to 16 bits.
07:FE32  16   8   JSL $04BE35
07:FE36  16   8   AND $0006
07:FE39  16   8   STA $0006
07:FE3C  16   8   LDA $08
07:FE3E  16   8   CLC
07:FE3F  16   8   ADC $0002
07:FE42  16   8   CLC
07:FE43  16   8   ADC $0006
07:FE46  16   8   STA $0002         ; Same operation on Y with the second draw.
07:FE49  16   8   LDA #$0508
07:FE4C  16   8   STA $0004         ; Overwrite scratch with selector 8 and subtype 5.
07:FE4F  16   8   SEP #$20
07:FE51   8   8   JML $04D6AE       ; The allocator now runs, including on a full pool. Its saved status preserves byte widths and the final Y carry and overflow.
```

### 04:D6AE

Shared effect constructor.

```asm
; Source    M   X   Instruction       Interpretation
04:D6AE   8   8   PHP
04:D6AF   8   8   REP #$10
04:D6B1   8  16   SEP #$20
04:D6B3   8  16   JSL $02D859       ; One scan of the forty-slot pool. Both bytes of the header have to be zero.
04:D6B7   8  16   BNE $04:D6DE      ; Failure still consumed the three preceding draws and reloaded the timer.
04:D6B9   8  16   INC $0000,X
04:D6BC   8  16   LDA #$02
04:D6BE   8  16   STA $000A,X
04:D6C1   8  16   LDA $0004
04:D6C4   8  16   STA $0016,X
04:D6C7   8  16   LDA $0005
04:D6CA   8  16   STA $000B,X       ; Copy subtype 5 from scratch high.
04:D6CD   8  16   STZ $0018,X
04:D6D0   8  16   REP #$20
04:D6D2  16  16   LDA $0000
04:D6D5  16  16   STA $0005,X
04:D6D8  16  16   LDA $0002
04:D6DB  16  16   STA $0008,X       ; Copy integer coordinates. The slot fractions remain unchanged.
04:D6DE  16  16   PLP
```

### 04:D6DF

Long return.

```asm
; Source    M   X   Instruction       Interpretation
04:D6DF   8   8   RTL               ; PLP restores the saved widths. X truncates to the slot low byte or $18 on exhaustion.
```

## Sources

- `docs/parity/native-code/x3/x3-boss-victory.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-actor-hell-crusher.md`
- `docs/parity/native-code/x3/x3-pool-f527-02.md`
- `XSharp.Enemies.X3/Enemies/Functional/X3RoomDefeat.cs`
- `XSharp.Enemies.X3/Enemies/Functional/HellCrusher.cs`
- `XSharp.Enemies.X3/Enemies/Functional/Hotareeca.cs`
- `XSharp/Engine/Entities/Enemies/Enemy.cs`

## Open questions

- Regression. test_room_defeat_schedule_matches_posted_worker_phases runs the complete palette task with the scheduler gate supplied, then replays only its status changes into an independent stage 7 actor fixture. Visit 1 enters $3C:A5BD after the defeat branch. One actor visit precedes one scheduler pass. The actor posts the task on visit 93. No other actors or effect consumers run. The test counts requests even after the pool fills. No elapsed-frame or rendered claim follows.
- The measured periodic requests group into four at radius 8 starting on visit 94, seven at 16 starting on 158, seven at 24 starting on 256 and twenty-five at 32 starting on 340. The last is at 580. Hide occurs at 582, and negative completion at 674. The nominal radius r describes a minimum of 1-r and bit mask 2r-1. The optional $09 requests are excluded.
- XSharp. For defeatTick and nextBurst initialized to 1, X3RoomDefeat.Advance groups each initial flash with the earlier phase. The fifth request at visit 158 therefore still uses 8 and the sixth arrives on 174. The CPU requests it on 172. Its schedule gives 42 through visit 578 with the same hide and completion visits. Enemy.EmitX3RoomDestructionBurst agrees on the periodic mask arithmetic and the ordering of the three draws before allocation. Compare independent actor scheduling and total generator consumption including the optional requests.
