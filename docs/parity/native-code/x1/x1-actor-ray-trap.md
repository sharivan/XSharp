# X1 — Ray Trap arming, failed shots and laser retirement

Static X1 USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. Type 3 ID $44 occurs eleven times in the default stage streams at $85:82C2, five in $07 and three each in $09 and $0B. A nonspecial Ray Field trip writes one latch in every active trap slot. With ordinary actor passes enabled the projectile pass precedes the enemy pass. A newly allocated laser waits until a later projectile pass to initialize. The trap snapshots aim on charge decrement 28, selects release on decrement 32 and attempts allocation on its next dispatch. The eight-slot search clears the latch only on success. Failure returns to idle with the latch set, causing a fresh charge and aim sample on a surviving trap. Body death and distance exits both rearm the placement. The laser independently checks contact before terrain, and uses different retirement rules in flight and impact.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Ray Trap slot at D | +$00 | 1 | The broadcast checks the activity byte of each $40-byte slot from $0E68 through $11E8. | `87:BA50`, `87:BA61`, `87:BA64` |
| Ray Trap slot at D | +$01 | 1 | Even trap phase. Zero initializes, 2 idles, 4 counts down and 6 attempts release. Both allocation outcomes return to 2. | `87:BA72`, `87:BADB`, `87:BB06`, `87:BBBB` |
| Ray Trap slot at D | +$0A | 1 | Trap ID $44, selected by the broadcast without an owner pointer. | `87:BA54`, `87:BA56`, `80:D556` |
| Ray Trap slot at D | +$0B | 1 | Repurposed as the future laser's script kind, in the inclusive range 2..10. | `87:BB2A`, `87:BB90` |
| Ray Trap slot at D | +$20 | 2 | Bank-$86 pointer to the centered $D221 contact record. Offsets are zero and both half-extents are 10. | `87:BAC0`, `87:BAC3` |
| Ray Trap slot at D | +$27 | 1 | Starts at 1. A reported weapon hit with the low seven bits zero follows the death path. | `87:BAB2`, `87:BA77`, `87:BA81`, `87:BA83` |
| Ray Trap slot at D | +$33 | 1 | Byte countdown loaded with 32. The snapshot occurs at 4 after decrement, and zero changes phase without firing yet. | `87:BAE5`, `87:BAE8`, `87:BAEC`, `87:BAF5` |
| Ray Trap slot at D | +$34 | 1 | Captured angle, forced even in 0..30 before script and velocity lookup. | `87:BB0D`, `87:BB13`, `87:BB23`, `87:BB2C` |
| Ray Trap slot at D | +$35 | 1 | Copy of the parent's flags with bit 6 recomputed from angle. Passed to laser +$11 on a successful shot. | `87:BB39`, `87:BB42`, `87:BB86`, `87:BB88` |
| Ray Trap slot at D | +$36 | 1 | Boolean latch. All active traps can receive it. Initialization or a successful release clears it. Pool exhaustion preserves it. | `87:BA5C`, `87:BABC`, `87:BACE`, `87:BB75`, `87:BB77` |
| Ray Trap slot at D | +$1C | 2 | Y component copied to the projectile before the parent replaces its own value with $FE00. | `87:BB6A`, `87:BBA6`, `87:BBA8`, `87:BBAE` |
| Bank $86 | $D226 + folded angle index | 1 | Nine descending script values. Index is min(angle, 32-angle) divided by two after clearing the low angle bit. | `87:BB1B`, `87:BB25`, `87:BB27` |
| Bank $86 | $EE37 + 4*angle | 4 | Two signed 16-bit components scaled by eight. For the 16 selected even angles the shifted words encode up to 16 pixels per update. | `87:BB30`, `87:BB46`, `87:BB59` |
| Laser slot at D after dispatch or X during emission | +$00 | 2 | Allocation tests the full word for zero in eight records $1428..$15E8, stride $40. Emission increments only the low activity byte. | `82:835D`, `82:8364`, `82:8368`, `87:BB79`, `82:83A5` |
| Laser slot at D after dispatch or X during emission | +$01 | 1 | Laser phase 0 initializes, 2 tries contact then terrain, 4 waits for the end of impact. | `83:AC6A`, `83:AC7A`, `83:AD1D` |
| Laser slot at D after dispatch or X during emission | +$0A | 1 | Projectile ID $1C. A separate dispatcher from the enemy ID table handles this slot. | `87:BB7E`, `80:D4F9`, `80:D4FD` |
| Laser slot at D after dispatch or X during emission | +$0B | 1 | Launch kind selects a script and the reflected table index 10 minus kind. | `87:BB92`, `83:AC89`, `83:ACA9` |
| Laser slot at D after dispatch or X during emission | +$0E | 1 | Flight reads this after movement and presentation. The standard presentation gate accepts relative X in [-32,288) and Y in [-16,240). Impact does not branch on this byte. | `80:D4F7`, `83:AD2A`, `83:AD2E`, `83:AD3F` |
| Laser slot at D after dispatch or X during emission | +$0F | 1 | Impact tests bit 7 before advancing. A set bit releases the slot. | `83:AD37`, `83:AD39`, `82:83A9` |
| Laser slot at D after dispatch or X during emission | +$11 | 1 | Inherited flags. Bit 6 mirrors the probe's X component once during initialization. | `87:BB88`, `83:ACBD`, `83:ACBF`, `83:ACC8` |
| Laser slot at D after dispatch or X during emission | +$04 | 3 | Fractional X byte followed by integer X word. Spawn and impact write only the integer part. Flight adds the signed fixed-point X speed. | `87:BB99`, `83:AD09`, `82:8211`, `82:821E` |
| Laser slot at D after dispatch or X during emission | +$07 | 3 | Fractional Y byte followed by integer Y word. Flight subtracts the signed upward-positive speed. | `87:BB9E`, `83:AD11`, `82:8227`, `82:823A` |
| Laser slot at D after dispatch or X during emission | +$1A | 4 | X and Y signed 8.8 velocity words. No velocity write occurs on the terrain impact branch. | `87:BBA3`, `87:BBA8`, `82:820F`, `82:8225` |
| Laser slot at D after dispatch or X during emission | +$20 | 2 | Computed bank-$86 contact pointer $C31D + 5*index, where index 0..8. The horizontal kind 6 selects $C331. | `83:AC94`, `83:AC9E`, `83:ACA1` |
| Laser slot at D after dispatch or X during emission | +$29 | 2 | Signed probe X and Y from $86:C34A + 2*index. Horizontal index 4 uses (-25,-5) before the facing mirror. A terrain hit adds these signed bytes to the integer origin. | `83:ACB6`, `83:ACBB`, `83:ACC8`, `83:ACD9`, `83:ACEE` |
| Laser slot at D after dispatch or X during emission | +$38 | 1 | Unscaled orientation index in 0..8. Adjacent +$37 temporarily holds five times this value for the contact record. | `83:AC8B`, `83:AC94`, `83:ACAF` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D258` | `A3 D4` | `80` | `80:D4A3` | `80:D257` | Ordinary projectile pass. |
| `80:D272` | `00 D5` | `80` | `80:D500` | `80:D271` | Normal enemy pass follows the projectile pass. |
| `80:F97B` | `1B FB` | `80` | `80:FB1B` | `80:D55A` | Enemy word at $F8F3 + 2*$44. |
| `80:FB1C` | `72 BA 87` | encoded | `87:BA72` | `80:FB1B` | Long entry for Ray Trap. |
| `87:B9E5` | `44 BA` | `87` | `87:BA44` | `87:B9E4` | Arming broadcast from the field. |
| `87:BAA4` | `AC BA` | `87` | `87:BAAC` | `87:BA74` | Trap phase table, initialize. |
| `87:BAA6` | `CE BA` | `87` | `87:BACE` | `87:BA74` | Trap phase table, idle. |
| `87:BAA8` | `E8 BA` | `87` | `87:BAE8` | `87:BA74` | Trap phase table, countdown. |
| `87:BAAA` | `6F BB` | `87` | `87:BB6F` | `87:BA74` | Trap phase table, release. |
| `87:BAA0` | `87 83 82` | encoded | `82:8387` | `87:BA9F` | Shared rearm exit for death and distance. |
| `87:BAC1` | `21 D2` | `86` | `86:D221` | `87:BAC0` | Immediate contact record word stored at +$20. DB = $86 for data. |
| `87:BAF1` | `09 BB` | `87` | `87:BB09` | `87:BAF0` | Capture the shot four counts before zero. |
| `87:BB0A` | `7C A0 84` | encoded | `84:A07C` | `87:BB09` | Integer actor-to-player angle selector. |
| `87:BB72` | `58 83 82` | encoded | `82:8358` | `87:BB71` | Enemy projectile allocation search. |
| `80:D4B0` | `E9 D4` | `80` | `80:D4E9` | `80:D4AF` | Per-projectile dispatcher. |
| `80:F7CB` | `80 F8` | `80` | `80:F880` | `80:D4FD` | Projectile word at $F793 + 2*$1C. |
| `80:F881` | `6A AC 83` | encoded | `83:AC6A` | `80:F880` | Long entry for the laser. |
| `83:AC70` | `76 AC` | `83` | `83:AC76` | `83:AC6C` | Laser phase table, initialize. |
| `83:AC72` | `CB AC` | `83` | `83:ACCB` | `83:AC6C` | Laser phase table, flight. |
| `83:AC74` | `37 AD` | `83` | `83:AD37` | `83:AC6C` | Laser phase table, impact. |
| `83:ACCC` | `03 9B 84` | encoded | `84:9B03` | `83:ACCB` | Contact service before the terrain branch. |
| `83:ACD0` | `A0 90 84` | encoded | `84:90A0` | `83:ACCF` | Terrain material sample. |
| `83:AD23` | `0A 82 82` | encoded | `82:820A` | `83:AD22` | Native X-add and Y-subtract integrator. |
| `83:AD2B` | `B4 80 82` | encoded | `82:80B4` | `83:AD2A` | Presentation and eligibility after flight movement. |
| `83:AD33` | `A3 83 82` | encoded | `82:83A3` | `83:AD32` | Offscreen flight removal. |
| `83:AD47` | `A3 83 82` | encoded | `82:83A3` | `83:AD46` | Terminal impact removal. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D24D

Choose the projectile pass before the enemy pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D24D   8   8   LDX $1F14
80:D250   8   8   BEQ $80:D257      ; Zero $1F14 selects the ordinary projectile loop.
80:D252   8   8   JSR $D4C0         ; Otherwise enter the restricted path.
80:D255   8   8   BRA $80:D25A      ; Both branches rejoin at the next object group.
```

### 80:D257

Run the ordinary projectile loop.

```asm
; Source    M   X   Instruction       Interpretation
80:D257   8   8   JSR $D4A3         ; Visit projectile slots before any trap can release in the later enemy pass.
80:D25A   8   8   LDX $1F16
80:D25D   8   8   BEQ $80:D264      ; Select the intervening group by $1F16.
80:D25F   8   8   JSR $D316         ; Call its alternate handler.
80:D262   8   8   BRA $80:D267      ; Continue to the enemy gate.
```

### 80:D264

Choose the enemy pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D264   8   8   JSR $D2F4         ; Run the ordinary intervening group.
80:D267   8   8   LDX $1F15
80:D26A   8   8   BEQ $80:D271      ; Zero $1F15 selects normal enemy AI.
80:D26C   8   8   JSR $D51D         ; The alternate pass has separate admission rules.
80:D26F   8   8   BRA $80:D274      ; Skip the ordinary call.
```

### 80:D271

Normal enemy pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D271   8   8   JSR $D500         ; Handle enemy slots, including ID $44.
```

### 80:D556

Enemy slot ID dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D556   8   8   LDA $0A
80:D558   8   8   ASL A             ; Double the byte ID to address words at $80:F8F3.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; ID $44 reaches the word at $80:F97B.
```

### 80:FB1B

Trap veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:FB1B   8   8   JSL $87BA72       ; Enter bank $87 with D at this enemy slot. The return can leave X widened on release, with no width-dependent operand before RTS.
80:FB1F   8   8   RTS
```

### 87:B9C7

Trip branch after the field recognizes its ID $42 parent.

```asm
; Source    M   X   Instruction       Interpretation
87:B9C7   8  16   LDA $0B
87:B9C9   8  16   AND #$20          ; Check bit 5 of the field child's parameter with byte A and word indexes.
87:B9CB   8  16   BEQ $87:B9E4      ; A clear bit selects trap arming. A set bit bypasses the broadcast.
```

### 87:B9E4

Call the arming routine from the field's ordinary trip.

```asm
; Source    M   X   Instruction       Interpretation
87:B9E4   8  16   JSR $BA44         ; Write all matching enemy latches.
87:B9E7   8  16   SEP #$10          ; Restore byte indexes.
87:B9E9   8   8   JMP $B9F9         ; Join field cleanup.
```

### 87:BA44

Arm all active ID $44 slots without a range, subtype or phase test.

```asm
; Source    M   X   Instruction       Interpretation
87:BA44   8  16   REP #$20
87:BA46  16  16   TDC
87:BA47  16  16   STA $0002         ; Save the invoking direct page in absolute scratch.
87:BA4A  16  16   LDA #$0E68        ; Begin with the first enemy.
87:BA4D  16  16   TCD               ; Use the candidate slot as D.
87:BA4E  16  16   SEP #$20
87:BA50   8  16   LDA $00
87:BA52   8  16   BEQ $87:BA5E      ; Skip an inactive slot.
87:BA54   8  16   LDA $0A
87:BA56   8  16   CMP #$44
87:BA58   8  16   BNE $87:BA5E      ; Only ID $44 is armed.
87:BA5A   8  16   LDA #$01
87:BA5C   8  16   STA $36           ; Set the latch to 1, collapsing repeated trips.
87:BA5E   8  16   REP #$21
87:BA60  16  16   TDC
87:BA61  16  16   ADC #$0040        ; Advance by $40 bytes.
87:BA64  16  16   CMP #$1228
87:BA67  16  16   BCC $87:BA4D      ; Continue up to, but excluding, $1228. This is fifteen slots.
87:BA69  16  16   REP #$20
87:BA6B  16  16   LDA $0002
87:BA6E  16  16   TCD               ; Restore the field's direct page before returning.
87:BA6F  16  16   SEP #$20
87:BA71   8  16   RTS
```

### 87:BA72

Process the trap phase before checking weapon damage.

```asm
; Source    M   X   Instruction       Interpretation
87:BA72   8   8   LDX $01
87:BA74   8   8   JSR ($BAA4,X)     ; Use the even byte offset in +1 directly.
87:BA77   8   8   LDA $27
87:BA79   8   8   BEQ $87:BA8D      ; Skip the weapon scan for zero health.
87:BA7B   8   8   JSL $849B43       ; Call the shared player-weapon hit scan.
87:BA7F   8   8   BEQ $87:BA8D      ; A zero result continues to the live body path.
87:BA81   8   8   LDA $27
87:BA83   8   8   AND #$7F          ; Ignore the high flag bit when checking remaining health.
87:BA85   8   8   BNE $87:BA8D      ; Nonzero health also continues.
87:BA87   8   8   JSL $84A4AB       ; Invoke the lethal-path service.
87:BA8B   8   8   BRA $87:BA9F      ; Death shares the placement-rearming exit with distance retirement.
```

### 87:BA8D

Run body services and retire outside the extended camera bounds.

```asm
; Source    M   X   Instruction       Interpretation
87:BA8D   8   8   LDA #$80
87:BA8F   8   8   STA $2C           ; Install the body flag before the next service.
87:BA91   8   8   JSL $82D7D0       ; Run the shared actor interaction service.
87:BA95   8   8   JSL $8280B4       ; Set the presentation eligibility byte.
87:BA99   8   8   JSL $82806E       ; Test relative X in [-64,320) and Y in [-64,288) using biased unsigned word comparisons.
87:BA9D   8   8   BCC $87:BAA3      ; Carry clear retains this trap.
87:BA9F   8   8   JSL $828387       ; Clear a linked placement byte and free the slot. This can return with X = 16.
87:BAA3   8   8   RTL               ; Return to the enemy veneer.
```

### 87:BAAC

Initialize the trap and clear any prior arming byte.

```asm
; Source    M   X   Instruction       Interpretation
87:BAAC   8   8   JSL $82827D       ; Common setup sets phase 2, loads shared metadata and zeros the velocity words.
87:BAB0   8   8   LDA #$01
87:BAB2   8   8   STA $27           ; Start with one health unit.
87:BAB4   8   8   STA $26           ; Write one to the damage byte.
87:BAB6   8   8   STZ $28           ; Override the common +$28 setting.
87:BAB8   8   8   LDA #$06
87:BABA   8   8   STA $12           ; Use presentation selector 6.
87:BABC   8   8   STZ $36           ; Clear the latch even if a prior field scan wrote it.
87:BABE   8   8   REP #$20
87:BAC0  16   8   LDA #$D221
87:BAC3  16   8   STA $20           ; Install the bank-$86 centered contact record.
87:BAC5  16   8   SEP #$20
87:BAC7   8   8   LDA #$00
87:BAC9   8   8   JSL $848F07       ; Select initial script zero.
87:BACD   8   8   RTS
```

### 87:BACE

Idle phase checks the arming latch.

```asm
; Source    M   X   Instruction       Interpretation
87:BACE   8   8   LDA $36
87:BAD0   8   8   BNE $87:BAD9      ; Any nonzero value enters charging.
87:BAD2   8   8   JSL $848EEA       ; Unarmed traps only advance the current script here.
87:BAD6   8   8   JMP $BAE7         ; Return without changing the phase.
```

### 87:BAD9

Start charging without consuming the latch.

```asm
; Source    M   X   Instruction       Interpretation
87:BAD9   8   8   LDA #$04
87:BADB   8   8   STA $01           ; Set phase 4.
87:BADD   8   8   LDA #$01
87:BADF   8   8   JSL $848F07       ; Select script 1.
87:BAE3   8   8   LDA #$20
87:BAE5   8   8   STA $33           ; Load 32. The first decrement occurs on a later dispatch.
87:BAE7   8   8   RTS
```

### 87:BAE8

Charge countdown and one aim snapshot.

```asm
; Source    M   X   Instruction       Interpretation
87:BAE8   8   8   DEC $33           ; Decrement first.
87:BAEA   8   8   LDA $33
87:BAEC   8   8   CMP #$04
87:BAEE   8   8   BNE $87:BAF3      ; Skip aiming except when four counts remain.
87:BAF0   8   8   JSR $BB09         ; Capture direction, script, facing and velocity.
87:BAF3   8   8   LDA $33
87:BAF5   8   8   BEQ $87:BAFE      ; Zero switches to release preparation.
87:BAF7   8   8   JSL $848EEA       ; Otherwise advance the charge script.
87:BAFB   8   8   JMP $BB08         ; Return without attempting allocation.
```

### 87:BAFE

Finish the countdown.

```asm
; Source    M   X   Instruction       Interpretation
87:BAFE   8   8   LDA #$00
87:BB00   8   8   JSL $848F07       ; Restore the idle script.
87:BB04   8   8   LDA #$06
87:BB06   8   8   STA $01           ; Select phase 6 for the next dispatch.
87:BB08   8   8   RTS
```

### 87:BB09

Quantize the player angle and fold the first half.

```asm
; Source    M   X   Instruction       Interpretation
87:BB09   8   8   JSL $84A07C       ; The shared integer helper selects an angle in 0..31 from actor and player integer coordinates.
87:BB0D   8   8   STA $34           ; Latch the result before testing bit zero.
87:BB0F   8   8   AND #$01
87:BB11   8   8   BEQ $87:BB15      ; An even code needs no adjustment.
87:BB13   8   8   DEC $34           ; Round an odd code down, leaving 16 possible even angles.
87:BB15   8   8   LDA $34
87:BB17   8   8   CMP #$10
87:BB19   8   8   BPL $87:BB20      ; Angles 16 through 30 take the reflected lookup.
87:BB1B   8   8   LSR A             ; For 0 through 14, halve the code.
87:BB1C   8   8   TAX
87:BB1D   8   8   JMP $BB27         ; Use this index for the script selector.
```

### 87:BB20

Reflect the other half into the same table.

```asm
; Source    M   X   Instruction       Interpretation
87:BB20   8   8   LDA #$20
87:BB22   8   8   SEC
87:BB23   8   8   SBC $34           ; Subtract the even angle from 32.
87:BB25   8   8   LSR A             ; Divide by two. The maximum index of 8 occurs at angle 16.
87:BB26   8   8   TAX
```

### 87:BB27

Look up the shot kind and choose facing from the full angle.

```asm
; Source    M   X   Instruction       Interpretation
87:BB27   8   8   LDA $D226,X       ; Nine selector bytes at $86:D226 give kinds 10 through 2 in descending order.
87:BB2A   8   8   STA $0B           ; Reuse the trap parameter byte for the launch kind.
87:BB2C   8   8   LDA $34
87:BB2E   8   8   ASL A
87:BB2F   8   8   ASL A
87:BB30   8   8   TAX               ; X = four times the full quantized angle, a byte offset into signed word pairs.
87:BB31   8   8   CMP #$40
87:BB33   8   8   BMI $87:BB3E      ; Offsets below $40 take the set-bit path.
87:BB35   8   8   LDA $11
87:BB37   8   8   AND #$BF          ; Clear bit 6 and retain the remaining flag bits for angles 16 through 30.
87:BB39   8   8   STA $35           ; Save the future child flags without turning the body.
87:BB3B   8   8   JMP $BB44         ; Join the velocity lookup.
```

### 87:BB3E

Set the mirrored flag for angles below 16 and scale the X component.

```asm
; Source    M   X   Instruction       Interpretation
87:BB3E   8   8   LDA $11
87:BB40   8   8   ORA #$40          ; Set bit 6 for the right-facing half.
87:BB42   8   8   STA $35           ; Latch flags at +$35.
87:BB44   8   8   REP #$20          ; Use word A but retain byte X for the table offset.
87:BB46  16   8   LDA $EE37,X       ; Read the signed horizontal component at $86:EE37 + 4*angle.
87:BB49  16   8   BPL $87:BB54      ; A nonnegative value needs only the three shifts.
87:BB4B  16   8   ASL A
87:BB4C  16   8   ASL A
87:BB4D  16   8   ASL A
87:BB4E  16   8   ORA #$F000        ; After shifting a negative component left three times, force the high nibble to $F.
87:BB51  16   8   JMP $BB57         ; Join the signed X store.
```

### 87:BB54

Save horizontal speed and scale vertical speed.

```asm
; Source    M   X   Instruction       Interpretation
87:BB54  16   8   ASL A
87:BB55  16   8   ASL A
87:BB56  16   8   ASL A
87:BB57  16   8   STA $1A           ; Store signed 8.8 X speed in the parent.
87:BB59  16   8   LDA $EE39,X       ; The adjacent word supplies native upward-positive Y speed.
87:BB5C  16   8   BPL $87:BB67      ; A nonnegative Y skips sign fill.
87:BB5E  16   8   ASL A
87:BB5F  16   8   ASL A
87:BB60  16   8   ASL A
87:BB61  16   8   ORA #$F000        ; Restore the high nibble on a negative shifted value.
87:BB64  16   8   JMP $BB6A         ; Join the vertical store.
```

### 87:BB67

Finish the launch vector.

```asm
; Source    M   X   Instruction       Interpretation
87:BB67  16   8   ASL A
87:BB68  16   8   ASL A
87:BB69  16   8   ASL A
87:BB6A  16   8   STA $1C           ; Store native Y speed. The motion helper subtracts it from screen Y.
87:BB6C  16   8   SEP #$20          ; Restore byte A.
87:BB6E   8   8   RTS
```

### 87:BB6F

Reserve a projectile and copy the snapshot to it on success only.

```asm
; Source    M   X   Instruction       Interpretation
87:BB6F   8   8   REP #$10          ; Widen indexes for the slot pointer.
87:BB71   8  16   JSL $828358       ; Request the first vacant record in the eight-slot enemy projectile pool.
87:BB75   8  16   BNE $87:BBB7      ; Z clear skips all child writes, leaving the latch set.
87:BB77   8  16   STZ $36           ; Consume the latch only on success.
87:BB79   8  16   INC $0000,X       ; Set the vacant slot's activity byte to 1.
87:BB7C   8  16   LDA #$1C
87:BB7E   8  16   STA $000A,X       ; Set the child ID to $1C.
87:BB81   8  16   LDA $18
87:BB83   8  16   STA $0018,X       ; Copy parent +$18.
87:BB86   8  16   LDA $35
87:BB88   8  16   STA $0011,X       ; Transfer the prepared flags from parent +$35.
87:BB8B   8  16   LDA $16
87:BB8D   8  16   STA $0016,X       ; Copy parent +$16.
87:BB90   8  16   LDA $0B
87:BB92   8  16   STA $000B,X       ; Copy the launch kind into the child's parameter.
87:BB95   8  16   REP #$20
87:BB97  16  16   LDA $05
87:BB99  16  16   STA $0005,X       ; Copy integer X only.
87:BB9C  16  16   LDA $08
87:BB9E  16  16   STA $0008,X       ; Copy integer Y only. The parent does not write the child's fractions.
87:BBA1  16  16   LDA $1A
87:BBA3  16  16   STA $001A,X       ; Copy the X velocity word.
87:BBA6  16  16   LDA $1C
87:BBA8  16  16   STA $001C,X       ; Copy Y velocity before altering the parent's word.
87:BBAB  16  16   LDA #$FE00
87:BBAE  16  16   STA $1C           ; Set the parent's own +$1C to $FE00, leaving the copied child word unchanged.
87:BBB0  16  16   LDA #$0055
87:BBB3  16  16   JSL $8088A2       ; Post the success-only command after all slot writes.
```

### 87:BBB7

Both outcomes return the trap to idle.

```asm
; Source    M   X   Instruction       Interpretation
87:BBB7  16  16   SEP #$30          ; Normalize widths. A failed allocation arrives with byte A and word X.
87:BBB9   8   8   LDA #$02
87:BBBB   8   8   STA $01           ; Set phase 2. With a retained latch the next idle dispatch starts another full charge.
87:BBBD   8   8   RTS
```

### 82:8358

Find the first free projectile in ascending address order.

```asm
; Source    M   X   Instruction       Interpretation
82:8358   8  16   REP #$30          ; Use word A and indexes for the occupancy test.
82:835A  16  16   LDX #$1428        ; Start at $1428.
82:835D  16  16   LDA $0000,X       ; Check the activity and phase bytes together.
82:8360  16  16   BEQ $82:833B      ; A zero word selects this record without writing it.
82:8362  16  16   TXA
82:8363  16  16   CLC
82:8364  16  16   ADC #$0040        ; Advance by 64 bytes.
82:8367  16  16   TAX
82:8368  16  16   CPX #$1628
82:836B  16  16   BCC $82:835D      ; Search through $15E8, excluding $1628.
82:836D  16  16   SEP #$20
82:836F   8  16   LDA #$01          ; Exhaustion returns 1, clearing Z.
82:8371   8  16   RTL
```

### 82:833B

Return the selected projectile address.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set both M and Z. X remains the 16-bit slot pointer.
82:833D   8  16   RTL
```

### 80:D4A3

Visit eight normal projectile records in the same order as allocation.

```asm
; Source    M   X   Instruction       Interpretation
80:D4A3   8   8   REP #$20
80:D4A5  16   8   LDA #$1428        ; Set the first projectile address.
80:D4A8  16   8   TCD               ; Use that address as D.
80:D4A9  16   8   SEP #$30
80:D4AB   8   8   LDA $00
80:D4AD   8   8   BEQ $80:D4B2      ; Inactive records are skipped.
80:D4AF   8   8   JSR $D4E9         ; Dispatch the live projectile.
80:D4B2   8   8   REP #$21
80:D4B4  16   8   TDC
80:D4B5  16   8   ADC #$0040        ; Advance by one $40-byte record.
80:D4B8  16   8   CMP #$1628
80:D4BB  16   8   BCC $80:D4A8      ; Stop at the exclusive bound $1628.
80:D4BD  16   8   SEP #$30
80:D4BF   8   8   RTS
```

### 80:D4E9

Save the pre-update position and dispatch by projectile ID.

```asm
; Source    M   X   Instruction       Interpretation
80:D4E9   8   8   REP #$20
80:D4EB  16   8   LDA $05
80:D4ED  16   8   STA $22           ; Save integer X.
80:D4EF  16   8   LDA $08
80:D4F1  16   8   STA $24           ; Save integer Y.
80:D4F3  16   8   SEP #$20
80:D4F5   8   8   LDA #$80
80:D4F7   8   8   TRB $0E           ; Clear only bit 7 of the previous eligibility byte.
80:D4F9   8   8   LDA $0A
80:D4FB   8   8   ASL A             ; Double the ID for the program-bank word table.
80:D4FC   8   8   TAX
80:D4FD   8   8   JMP ($F793,X)     ; ID $1C selects $80:F7CB.
```

### 80:F880

Laser veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:F880   8   8   JSL $83AC6A       ; Call the bank-$83 projectile routine.
80:F884   8   8   RTS
```

### 83:AC6A

Laser phase dispatch.

```asm
; Source    M   X   Instruction       Interpretation
83:AC6A   8   8   LDX $01           ; Load a byte offset 0, 2 or 4.
83:AC6C   8   8   JSR ($AC70,X)     ; Select initialization, flight or impact in program bank $83.
83:AC6F   8   8   RTL
```

### 83:AC76

Initialize laser contact and sample offsets without integrating movement.

```asm
; Source    M   X   Instruction       Interpretation
83:AC76   8   8   INC $28           ; Increment the existing +$28 byte.
83:AC78   8   8   LDA #$02
83:AC7A   8   8   STA $01           ; Select flight for the next dispatch.
83:AC7C   8   8   STA $27           ; Set the health byte to 2.
83:AC7E   8   8   LDA #$02
83:AC80   8   8   STA $26           ; Set contact damage to 2.
83:AC82   8   8   LDA #$06
83:AC84   8   8   STA $12           ; Select presentation group 6.
83:AC86   8   8   LDA #$0A
83:AC88   8   8   SEC
83:AC89   8   8   SBC $0B           ; Compute index 10 minus kind, in 0..8 for the parent's nine kinds.
83:AC8B   8   8   STA $38           ; Keep the unscaled index for the probe.
83:AC8D   8   8   STA $37
83:AC8F   8   8   ASL A
83:AC90   8   8   ASL A
83:AC91   8   8   CLC
83:AC92   8   8   ADC $37
83:AC94   8   8   STA $37           ; Store five times that index.
83:AC96   8   8   REP #$20
83:AC98  16   8   LDA $37
83:AC9A  16   8   AND #$00FF        ; Drop the neighboring byte from the word read.
83:AC9D  16   8   CLC
83:AC9E  16   8   ADC #$C31D        ; Add the stride offset to $C31D.
83:ACA1  16   8   STA $20           ; Set the contact pointer in bank $86.
83:ACA3  16   8   SEP #$20
83:ACA5   8   8   JSL $8280B4       ; Compute initial eligibility before choosing the script.
83:ACA9   8   8   LDA $0B
83:ACAB   8   8   JSL $848F07       ; Select the script from the launch kind.
83:ACAF   8   8   LDA $38
83:ACB1   8   8   ASL A             ; Double the retained index for the two-byte probe table.
83:ACB2   8   8   TAX
83:ACB3   8   8   LDA $C34A,X
83:ACB6   8   8   STA $29           ; Save signed probe X from $86:C34A + 2*index.
83:ACB8   8   8   LDA $C34B,X
83:ACBB   8   8   STA $2A           ; Save signed probe Y from the adjacent byte.
83:ACBD   8   8   LDA $11
83:ACBF   8   8   AND #$40
83:ACC1   8   8   BEQ $83:ACCA      ; If bit 6 is clear, keep the stored X value.
83:ACC3   8   8   LDA $29
83:ACC5   8   8   EOR #$FF
83:ACC7   8   8   INC A
83:ACC8   8   8   STA $29           ; Otherwise negate the X byte in two's complement. The contact record remains unchanged.
83:ACCA   8   8   RTS
```

### 83:ACCB

Test body contact and terrain at the current origin before any clear movement.

```asm
; Source    M   X   Instruction       Interpretation
83:ACCB   8   8   JSL $849B03       ; Call the shared player or vehicle contact service before the terrain probe.
83:ACCF   8   8   JSL $8490A0       ; Sample the terrain using the offset pair in +$29 and +$2A.
83:ACD3   8   8   CMP #$00          ; Compare the returned material byte explicitly.
83:ACD5   8   8   BEQ $83:AD22      ; A zero material takes the movement path.
83:ACD7   8   8   REP #$20
83:ACD9  16   8   LDA $29
83:ACDB  16   8   AND #$00FF
83:ACDE  16   8   STA $0000         ; Initialize a zero-extended X word in scratch.
83:ACE1  16   8   AND #$0080
83:ACE4  16   8   BEQ $83:ACEE      ; Keep that word if X is nonnegative.
83:ACE6  16   8   LDA $29
83:ACE8  16   8   ORA #$FF00
83:ACEB  16   8   STA $0000         ; Otherwise sign-extend the negative offset.
83:ACEE  16   8   LDA $2A
83:ACF0  16   8   AND #$00FF
83:ACF3  16   8   STA $0002         ; Initialize the Y scratch word.
83:ACF6  16   8   AND #$0080
83:ACF9  16   8   BEQ $83:AD03      ; Skip sign fill for nonnegative Y.
83:ACFB  16   8   LDA $2A
83:ACFD  16   8   ORA #$FF00
83:AD00  16   8   STA $0002         ; Replace it with a signed negative Y word.
83:AD03  16   8   LDA $05
83:AD05  16   8   CLC
83:AD06  16   8   ADC $0000
83:AD09  16   8   STA $05           ; Move integer X to the sample point.
83:AD0B  16   8   LDA $08
83:AD0D  16   8   CLC
83:AD0E  16   8   ADC $0002
83:AD11  16   8   STA $08           ; Move integer Y to the sample point. Neither velocity word is cleared.
83:AD13  16   8   SEP #$20
83:AD15   8   8   LDA #$0B
83:AD17   8   8   JSL $848F07       ; Select impact script 11.
83:AD1B   8   8   LDA #$04
83:AD1D   8   8   STA $01           ; Select phase 4, ending the flight contact path.
83:AD1F   8   8   JMP $AD36         ; Return directly, skipping movement, ordinary animation advance and the flight visibility check.
```

### 83:AD22

Clear flight advances first and then tests eligibility.

```asm
; Source    M   X   Instruction       Interpretation
83:AD22   8   8   JSL $82820A       ; Integrate signed 8.8 velocity into the 24-bit positions.
83:AD26   8   8   JSL $848EEA       ; Advance the flight script.
83:AD2A   8   8   JSL $8280B4       ; Evaluate the moved origin against the presentation rectangle.
83:AD2E   8   8   LDA $0E
83:AD30   8   8   BNE $83:AD36      ; A nonzero eligibility byte keeps the laser.
83:AD32   8   8   JSL $8283A3       ; A zero value releases the laser without touching an event marker.
83:AD36   8   8   RTS
```

### 83:AD37

Impact advances while the terminal bit is clear.

```asm
; Source    M   X   Instruction       Interpretation
83:AD37   8   8   LDA $0F
83:AD39   8   8   BMI $83:AD46      ; Bit 7 set before this update enters release.
83:AD3B   8   8   JSL $848EEA       ; Advance the impact script only.
83:AD3F   8   8   JSL $8280B4       ; Run presentation without checking +$0E afterward.
83:AD43   8   8   JMP $AD4A         ; Skip release until the terminal test succeeds.
```

### 83:AD46

Release the completed impact.

```asm
; Source    M   X   Instruction       Interpretation
83:AD46   8   8   JSL $8283A3       ; Release this slot through the transient actor exit.
83:AD4A   8   8   RTS
```

### 82:820A

Integrate horizontal and vertical velocity with carry propagation.

```asm
; Source    M   X   Instruction       Interpretation
82:820A   8   8   PHP
82:820B   8   8   REP #$21          ; Select word A and clear carry.
82:820D  16   8   LDA $04
82:820F  16   8   ADC $1A
82:8211  16   8   STA $04           ; Add X speed to the fractional and low integer bytes.
82:8213  16   8   SEP #$20
82:8215   8   8   LDA #$00
82:8217   8   8   BIT $1B
82:8219   8   8   BPL $82:821C      ; Use zero as the high byte unless X speed is negative.
82:821B   8   8   DEC A
82:821C   8   8   ADC $06
82:821E   8   8   STA $06           ; Apply sign extension and carry to the high X byte.
82:8220   8   8   REP #$20
82:8222  16   8   SEC
82:8223  16   8   LDA $07
82:8225  16   8   SBC $1C
82:8227  16   8   STA $07           ; Subtract positive-up Y speed from fractional and low integer Y.
82:8229  16   8   SEP #$20
82:822B   8   8   STZ $0000
82:822E   8   8   BIT $1D
82:8230   8   8   BPL $82:8235      ; Use a zero extension for nonnegative Y speed.
82:8232   8   8   DEC $0000         ; Use $FF for a negative velocity's high byte.
82:8235   8   8   LDA $09
82:8237   8   8   SBC $0000
82:823A   8   8   STA $09           ; Propagate subtraction and borrow into high Y.
82:823C   8   8   PLP               ; Restore entry status.
```

### 82:823D

Resume laser flight in byte mode.

```asm
; Source    M   X   Instruction       Interpretation
82:823D   8   8   RTL               ; Return to the flight animation update.
```

### 82:83A3

Clear the transient slot's active and control words.

```asm
; Source    M   X   Instruction       Interpretation
82:83A3   8   8   REP #$20
82:83A5  16   8   STZ $00           ; Clear activity and phase together.
82:83A7  16   8   STZ $02           ; Clear local +2 and +3.
82:83A9  16   8   STZ $0E           ; Clear visibility and the script flags.
82:83AB  16   8   STZ $2C           ; Clear +$2C and +$2D. Position and velocity fields survive.
82:83AD  16   8   SEP #$20
82:83AF   8   8   RTL
```

## Sources

- `docs/enemies/native/review/X1-RayTrap.md`
- `docs/enemies/native/review/X1-RayField.md`
- `XSharp.Enemies.X1/Enemies/Functional/RayTrap.cs`
- `XSharp.Enemies.X1/Enemies/Functional/RayField.cs`
- `XSharp.Enemies.Common/Native/OriginalAnimatedEnemy.cs`
- `XSharp.Tests/X1RayTrapReviewTests.cs`

## Open questions

- RayTrap.ThinkOriginalControl gates a shot on Engine.Entities.Count < Consts.MAX_ENTITIES - 8. Global entity capacity and the eight native projectile slots can admit different launches. Both paths keep the latch after rejection. The C# class assigns its aim to the shot but has no equivalent of the parent's post-copy $FE00 store.
- RayField.Trip filters live, unmarked traps. Native arming tests the activity byte and ID alone. A trap reached before initialization can have its latch cleared by initialization. No capture was used to establish whether such ordering occurs.
- RayTrapLaser.ThinkOriginalControl probes before its movement and impact preserves the reported velocity in the focused tests. Engine-wide contact timing, actual slot contention, preexisting subpixels, offscreen behavior and complete scene parity remain unverified.
- Ordinary bank $86 data addressing is assumed. This note follows the standard, nonrestricted dispatch paths. It does not infer a parent pointer in the laser or a distinct launch origin from the aim offsets.
