# X1 — Dripping lava emitter and falling drop

X1 USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. Type 3 ID $4C is the DrippingLava placement in BaseEngine. All six original stage 04 placements use subtype zero. The stationary emitter waits for script flag bit 7, counts 21 controller updates, then tries once to allocate a $1F projectile. The random cooldown runs after success or failure. On the ordinary pass the projectile pool has already run when the enemy allocates a drop. The drop samples terrain eight pixels below its integer origin before accelerating. A nonzero material changes it to a stationary impact state and suppresses body contact on that same update. Neither controller tests Shotgun Ice locally. X1 Flame Pillar is a separate ID $47. The six stage 04 events are listed as decimal index and (X, Y), followed by the original header address. 69 (5760, 591) at $8590DB, 72 (5952, 591) at $8590F3, 73 (6144, 639) at $8590FB, 78 (6592, 623) at $859123, 80 (6752, 623) at $859133, 82 (6880, 623) at $859143.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Emitter direct page at $0E68 + $40 * i, i = 0 through 14 | +$01 | 1 | Four primary byte offsets, zero for initialization, two for the script gate, four for preparation and six for cooldown. | `87:C994`, `87:C9E0`, `87:C9FD`, `87:CA35` |
| Emitter direct page at $0E68 + $40 * i, i = 0 through 14 | +$05 | 2 | Integer X in pixels, copied to the projectile without the fraction. | `87:CA68`, `87:CA6A` |
| Emitter direct page at $0E68 + $40 * i, i = 0 through 14 | +$08 | 2 | Integer Y in pixels, copied with no extra launch displacement. | `87:CA6D`, `87:CA6F` |
| Emitter direct page at $0E68 + $40 * i, i = 0 through 14 | +$0A | 1 | Type 3 selector $4C, giving a byte displacement of $98 in the bank $80 enemy table. | `80:D556`, `80:D558`, `80:D55A` |
| Emitter direct page at $0E68 + $40 * i, i = 0 through 14 | +$0C | 2 | Optional placement link supplied to the shared bank $7E rearm path when outside the wider camera window. | `87:C9A7` |
| Emitter direct page at $0E68 + $40 * i, i = 0 through 14 | +$0F | 1 | Script flags. Bit 7 starts preparation only in phase two. Neither timed phase waits on this bit. | `87:C9DA`, `87:C9DC` |
| Emitter direct page at $0E68 + $40 * i, i = 0 through 14 | +$12 | 1 | Queue displacement four, selecting the low WRAM counter $00EA and the word array at $09E0. | `87:C9C2`, `87:C99D` |
| Emitter direct page at $0E68 + $40 * i, i = 0 through 14 | +$20 | 2 | Contact pointer in DBR $86. Offset $D311 gives a signed center displacement (0, -13) and half extents (6, 5). | `87:C9CC`, `87:C9CF`, `87:C999` |
| Emitter direct page at $0E68 + $40 * i, i = 0 through 14 | +$26 | 1 | Contact damage byte two. | `87:C9BE` |
| Emitter direct page at $0E68 + $40 * i, i = 0 through 14 | +$27 | 1 | Health byte one. | `87:C9BA` |
| Emitter direct page at $0E68 + $40 * i, i = 0 through 14 | +$30 | 1 | Initialized to one after shared setup. The local tail calls body contact but has no weapon scan. | `87:C9C6`, `87:C999` |
| Emitter direct page at $0E68 + $40 * i, i = 0 through 14 | +$33 | 1 | Shared predecrement counter. Preparation uses 21 ticks. Cooldown uses 80, 60, 40, 80 for the four low-bit outcomes in ascending order. | `87:C9EA`, `87:C9F4`, `87:CA17`, `87:CA1E`, `87:CA25`, `87:CA2F` |
| Projectile direct page at $1428 + $40 * i, i = 0 through 7 | +$00 | 2 | A zero first word admits allocation. Creation increments the first byte to one and leaves the initial phase byte zero. | `82:835D`, `87:CA47`, `80:D4AB`, `82:83A5` |
| Projectile direct page at $1428 + $40 * i, i = 0 through 7 | +$01 | 1 | Phase offset zero initializes, two probes and falls, four completes the impact. | `87:858F`, `87:85C1`, `87:8605` |
| Projectile direct page at $1428 + $40 * i, i = 0 through 7 | +$02 | 1 | Temporary copy of the player health byte at $0BCF, compared after the contact call. | `87:859F`, `87:85A8`, `82:83A7` |
| Projectile direct page at $1428 + $40 * i, i = 0 through 7 | +$03 | 1 | Completion flag. The common tail reads this after the phase handler and skips contact and queue insertion when set. | `87:8594`, `87:85D1`, `87:8634` |
| Projectile direct page at $1428 + $40 * i, i = 0 through 7 | +$05 | 2 | Integer X copied from the emitter. The body has zero VX on creation. | `87:CA6A`, `80:D4EB` |
| Projectile direct page at $1428 + $40 * i, i = 0 through 7 | +$08 | 2 | Integer Y copied from the emitter. The pre-motion sample adds a separate +8 offset. | `87:CA6F`, `80:D4EF`, `87:85F1` |
| Projectile direct page at $1428 + $40 * i, i = 0 through 7 | +$0A | 1 | Projectile selector $1F. Its separate word directory is at $80F793. | `87:CA4C`, `80:D4F9`, `80:D4FD` |
| Projectile direct page at $1428 + $40 * i, i = 0 through 7 | +$0E | 1 | Camera queue flag. Zero after refresh releases the projectile. Accepted relative offsets are -32 through 287 on X and -16 through 239 on Y. | `80:D4F7`, `87:85AC`, `87:85B0`, `82:83A9` |
| Projectile direct page at $1428 + $40 * i, i = 0 through 7 | +$0F | 1 | Impact phase compares the entire byte to one for the one-shot request and separately checks bit 7 to finish. | `87:8617`, `87:8619`, `87:8627`, `87:8629` |
| Projectile direct page at $1428 + $40 * i, i = 0 through 7 | +$11 | 1 | Flag byte inherited from the emitter. | `87:CA54`, `87:CA56` |
| Projectile direct page at $1428 + $40 * i, i = 0 through 7 | +$12 | 1 | Queue displacement six, selecting the counter at $00EB and word array at $0A20. | `87:85CF`, `87:85AC` |
| Projectile direct page at $1428 + $40 * i, i = 0 through 7 | +$16 | 1 | Script-group selector copied from the emitter. The common initializer selects the parent metadata using ID minus one. | `87:CA59`, `87:CA5B`, `87:85EC` |
| Projectile direct page at $1428 + $40 * i, i = 0 through 7 | +$18 | 1 | Runtime metadata inherited as a byte, without copying an owner pointer. | `87:CA4F`, `87:CA51` |
| Projectile direct page at $1428 + $40 * i, i = 0 through 7 | +$1A | 2 | Signed horizontal velocity in 1/256 pixel units. Initialized to zero. | `87:CA72`, `87:860A` |
| Projectile direct page at $1428 + $40 * i, i = 0 through 7 | +$1C | 2 | Signed vertical velocity initially zero. The movement helper decreases it by $40 on each clear probe and subtracts it from fixed-point Y. | `87:CA75`, `87:860A` |
| Projectile direct page at $1428 + $40 * i, i = 0 through 7 | +$1E | 2 | Gravity storage initialized to $0040 as two byte writes. The integrator reads the low byte, giving 1/4 pixel per update squared. | `87:CA60`, `87:CA63`, `87:860A` |
| Projectile direct page at $1428 + $40 * i, i = 0 through 7 | +$20 | 2 | Contact pointer $C360 under DBR $86. Center displacement (0, 0), half extents (5, 5). | `87:85DD`, `87:85E0`, `87:85A1` |
| Projectile direct page at $1428 + $40 * i, i = 0 through 7 | +$26 | 1 | Contact damage byte two, tested through the common body service. | `87:85CB`, `87:85A1` |
| Projectile direct page at $1428 + $40 * i, i = 0 through 7 | +$27 | 1 | Initial health byte two. | `87:85C3` |
| Projectile direct page at $1428 + $40 * i, i = 0 through 7 | +$29 | 2 | Two signed pixel offsets (0, 8) for the X and Y probe, distinct from the contact box. | `87:85E4`, `87:85E8`, `87:85F1` |
| Projectile direct page at $1428 + $40 * i, i = 0 through 7 | +$37 | 1 | Nonzero disables body contact throughout impact while keeping the camera test active. | `87:8598`, `87:85D3`, `87:8601` |
| Projectile direct page at $1428 + $40 * i, i = 0 through 7 | +$38 | 1 | Local request latch reset on initialization and set once for the exact script flag value one. | `87:85D5`, `87:8613`, `87:861F` |
| Low WRAM | $0BCF | 1 | Sampled before and after the body call. Only a difference in this byte triggers contact-based removal. | `87:859C`, `87:85A5` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F98B` | `43 FB` | `80` | `80:FB43` | `80:D55A` | Enemy table word for ID $4C, two bytes per selector in program bank $80. |
| `80:FB44` | `94 C9 87` | encoded | `87:C994` | `80:FB43` | Long entry for the stationary emitter. |
| `80:F7D1` | `8F F8` | `80` | `80:F88F` | `80:D4FD` | Projectile table word at $80F793 + 2 * $1F. |
| `80:F890` | `8F 85 87` | encoded | `87:858F` | `80:F88F` | Long entry for the falling projectile. |
| `87:C9AC` | `B4 C9` | `87` | `87:C9B4` | `87:C996` | Bank $87 word at byte offset 0. Initialize the emitter. |
| `87:C9AE` | `DA C9` | `87` | `87:C9DA` | `87:C996` | Bank $87 word at byte offset 2. Wait for the terminal flag. |
| `87:C9B0` | `F4 C9` | `87` | `87:C9F4` | `87:C996` | Bank $87 word at byte offset 4. Prepare and release one drop. |
| `87:C9B2` | `2F CA` | `87` | `87:CA2F` | `87:C996` | Bank $87 word at byte offset 6. Wait for the random delay. |
| `87:85B9` | `BF 85` | `87` | `87:85BF` | `87:8591` | Bank $87 word at byte offset 0. Initialize the drop. |
| `87:85BB` | `F1 85` | `87` | `87:85F1` | `87:8591` | Bank $87 word at byte offset 2. Probe and fall. |
| `87:85BD` | `13 86` | `87` | `87:8613` | `87:8591` | Bank $87 word at byte offset 4. Finish impact. |
| `80:D258` | `A3 D4` | `80` | `80:D4A3` | `80:D257` | Earlier ordinary projectile sweep. |
| `80:D272` | `00 D5` | `80` | `80:D500` | `80:D271` | Later ordinary enemy sweep. |
| `80:D4B0` | `E9 D4` | `80` | `80:D4E9` | `80:D4AF` | Dispatch a live projectile. |
| `87:C99A` | `03 9B 84` | encoded | `84:9B03` | `87:C999` | Body contact test. |
| `87:85A2` | `03 9B 84` | encoded | `84:9B03` | `87:85A1` | Body contact test. |
| `87:C99E` | `B4 80 82` | encoded | `82:80B4` | `87:C99D` | Update queue eligibility within the smaller camera rectangle. |
| `87:85AD` | `B4 80 82` | encoded | `82:80B4` | `87:85AC` | Update queue eligibility within the smaller camera rectangle. |
| `87:C9A2` | `6E 80 82` | encoded | `82:806E` | `87:C9A1` | Wider parent retention test. |
| `87:C9A8` | `87 83 82` | encoded | `82:8387` | `87:C9A7` | Rearm the parent placement and clear its state. |
| `87:C9B5` | `7D 82 82` | encoded | `82:827D` | `87:C9B4` | Initialize class metadata and set parent phase two. |
| `87:C9D6` | `07 8F 84` | encoded | `84:8F07` | `87:C9D5` | Select the script indexed by A, restoring register widths. |
| `87:C9E5` | `07 8F 84` | encoded | `84:8F07` | `87:C9E4` | Select the script indexed by A, restoring register widths. |
| `87:CA02` | `07 8F 84` | encoded | `84:8F07` | `87:CA01` | Select the script indexed by A, restoring register widths. |
| `87:85ED` | `07 8F 84` | encoded | `84:8F07` | `87:85EC` | Select the script indexed by A, restoring register widths. |
| `87:85FC` | `07 8F 84` | encoded | `84:8F07` | `87:85FB` | Select the script indexed by A, restoring register widths. |
| `87:C9F0` | `EA 8E 84` | encoded | `84:8EEA` | `87:C9EF` | Advance script state once, restoring register widths. |
| `87:CA2B` | `EA 8E 84` | encoded | `84:8EEA` | `87:CA2A` | Advance script state once, restoring register widths. |
| `87:CA3B` | `EA 8E 84` | encoded | `84:8EEA` | `87:CA3A` | Advance script state once, restoring register widths. |
| `87:860F` | `EA 8E 84` | encoded | `84:8EEA` | `87:860E` | Advance script state once, restoring register widths. |
| `87:862C` | `EA 8E 84` | encoded | `84:8EEA` | `87:862B` | Advance script state once, restoring register widths. |
| `87:C9F9` | `3F CA` | `87` | `87:CA3F` | `87:C9F8` | Attempt to spawn one drop. |
| `87:CA06` | `86 90 84` | encoded | `84:9086` | `87:CA05` | Make the unconditional cooldown draw. |
| `87:CA42` | `58 83 82` | encoded | `82:8358` | `87:CA41` | Find a free projectile slot. |
| `87:85B5` | `A3 83 82` | encoded | `82:83A3` | `87:85B4` | Release the projectile directly. |
| `87:85F2` | `A0 90 84` | encoded | `84:90A0` | `87:85F1` | Read the raw foreground material. |
| `87:860B` | `E8 81 82` | encoded | `82:81E8` | `87:860A` | Integrate both axes after applying the vertical acceleration. |
| `87:8624` | `A2 88 80` | encoded | `80:88A2` | `87:8623` | One-shot impact request. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D24D

Choose the projectile sweep before the enemy sweep.

```asm
; Source    M   X   Instruction       Interpretation
80:D24D   8   8   LDX $1F14
80:D250   8   8   BEQ $80:D257      ; When $1F14 is zero, run the ordinary pass through the eight drop slots.
80:D252   8   8   JSR $D4C0         ; The alternate sweep begins earlier at $1228 and conditionally dispatches negative status bytes.
80:D255   8   8   BRA $80:D25A      ; Continue to the next pool.
```

### 80:D257

Process the projectile pool and choose the intervening item pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D257   8   8   JSR $D4A3         ; Visit the $1428 pool before this iteration can create a drop in the later enemy pass.
80:D25A   8   8   LDX $1F16
80:D25D   8   8   BEQ $80:D264      ; Use the separate item selector.
80:D25F   8   8   JSR $D316         ; Call the restricted item sweep.
80:D262   8   8   BRA $80:D267      ; Join the later enemy decision.
```

### 80:D264

Select the enemy pass independently of the projectile pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D264   8   8   JSR $D2F4         ; The ordinary item sweep also rejoins at $D267.
80:D267   8   8   LDX $1F15
80:D26A   8   8   BEQ $80:D271      ; A zero $1F15 takes the ordinary enemy pass.
80:D26C   8   8   JSR $D51D         ; A nonzero selector uses the restricted enemy sweep.
80:D26F   8   8   BRA $80:D274      ; Continue after the ordinary call.
```

### 80:D271

Run the normal enemy pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D271   8   8   JSR $D500         ; The enemy sweep visits fifteen $40-byte records from $0E68 through $11E8 inclusive.
```

### 80:D546

Dispatch the emitter from an enemy slot.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Save integer X before the ordinary update.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24           ; Save integer Y.
80:D550  16   8   SEP #$20
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear bit 7 of the queue flag while retaining the previous low bits.
80:D556   8   8   LDA $0A
80:D558   8   8   ASL A             ; Double ID $4C to byte displacement $98 with byte A and X.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Program bank $80 supplies the word at $F8F3 + $98.
```

### 80:FB43

Bridge enemy ID $4C to bank $87.

```asm
; Source    M   X   Instruction       Interpretation
80:FB43   8   8   JSL $87C994       ; The long call retains the current emitter direct page.
80:FB47   8   8   RTS               ; Return to the enemy pass. RTS is independent of the final index width.
```

### 87:C994

Update the emitter, check body contact and refresh its camera state.

```asm
; Source    M   X   Instruction       Interpretation
87:C994   8   8   LDX $01           ; Use the byte phase as an already doubled offset.
87:C996   8   8   JSR ($C9AC,X)     ; Call one of four little-endian addresses in bank $87. No bounds check is present.
87:C999   8   8   JSL $849B03       ; Attempt player or vehicle contact before refreshing +$0E. This tail has no weapon scan.
87:C99D   8   8   JSL $8280B4       ; The smaller queue test sets +$0E to $81 or zero. Queue selector four comes from initialization.
87:C9A1   8   8   JSL $82806E       ; The wider retention test accepts relative X from -64 through 319 and Y from -64 through 287.
87:C9A5   8   8   BCC $87:C9AB      ; Carry clear retains the parent, even if it left the smaller window.
87:C9A7   8   8   JSL $828387       ; A nonzero placement link at +$0C is rearmed in bank $7E. The shared helper clears the parent state.
```

### 87:C9AB

Return from the parent.

```asm
; Source    M   X   Instruction       Interpretation
87:C9AB   8   8   RTL               ; Retained path widths shown. The release helper leaves 16-bit indexes and RTL has no immediate operand.
```

### 87:C9B4

Initialize a stationary emitter and enter phase two.

```asm
; Source    M   X   Instruction       Interpretation
87:C9B4   8   8   JSL $82827D       ; The common initializer sets +$01 to two, clears motion and uses 2 * ($4C - 1) = $96 in the table at $86A5E4. It returns in byte mode.
87:C9B8   8   8   LDA #$01
87:C9BA   8   8   STA $27           ; Set health to one.
87:C9BC   8   8   LDA #$02
87:C9BE   8   8   STA $26           ; Set contact damage to two.
87:C9C0   8   8   LDA #$04
87:C9C2   8   8   STA $12           ; Choose queue displacement four.
87:C9C4   8   8   LDA #$01
87:C9C6   8   8   STA $30           ; Set +$30 to one. The body contact helper does not use this byte as a gate.
87:C9C8   8   8   STZ $35           ; Clear +$35. No later parent state in this dispatch reads it.
87:C9CA   8   8   REP #$20
87:C9CC  16   8   LDA #$D311
87:C9CF  16   8   STA $20           ; Install the two-byte contact record address at +$20, interpreted with DBR $86.
87:C9D1  16   8   SEP #$20
87:C9D3   8   8   LDA #$00
87:C9D5   8   8   JSL $848F07       ; Start script zero. The common script service restores status. No child is requested on initialization.
87:C9D9   8   8   RTS
```

### 87:C9DA

Wait for the current script to expose its terminal flag.

```asm
; Source    M   X   Instruction       Interpretation
87:C9DA   8   8   LDA $0F
87:C9DC   8   8   BPL $87:C9EF      ; With bit 7 clear, advance once and recheck on the next update.
87:C9DE   8   8   LDA #$04
87:C9E0   8   8   STA $01           ; Set phase four before selecting the next script.
87:C9E2   8   8   LDA #$01
87:C9E4   8   8   JSL $848F07       ; Install script one.
87:C9E8   8   8   LDA #$15
87:C9EA   8   8   STA $33           ; Start the 21-update release counter.
87:C9EC   8   8   JMP $C9F3         ; Return without decrementing the new counter on this update.
```

### 87:C9EF

Advance phase two when the terminal bit is clear.

```asm
; Source    M   X   Instruction       Interpretation
87:C9EF   8   8   JSL $848EEA       ; Update script state, then return without another terminal test.
87:C9F3   8   8   RTS
```

### 87:C9F4

Attempt one release and choose the random cooldown.

```asm
; Source    M   X   Instruction       Interpretation
87:C9F4   8   8   DEC $33           ; Predecrement the byte counter.
87:C9F6   8   8   BNE $87:CA2A      ; The first twenty updates advance script one. The twenty-first tries allocation.
87:C9F8   8   8   JSR $CA3F         ; One first-free allocation attempt. The helper returns with byte widths on both exits.
87:C9FB   8   8   LDA #$06
87:C9FD   8   8   STA $01           ; Enter phase six without testing whether the pool was full.
87:C9FF   8   8   LDA #$00
87:CA01   8   8   JSL $848F07       ; Restart script zero on both outcomes.
87:CA05   8   8   JSL $849086       ; Consume one RNG draw after the allocation attempt.
87:CA09   8   8   AND #$03          ; Use the low two bits. These select four cases, with two cases sharing a delay.
87:CA0B   8   8   BEQ $87:CA15      ; Value zero chooses eighty.
87:CA0D   8   8   CMP #$01
87:CA0F   8   8   BEQ $87:CA1C      ; Value one chooses sixty.
87:CA11   8   8   CMP #$02
87:CA13   8   8   BEQ $87:CA23      ; Value two chooses forty. Three falls through to the same path as zero.
87:CA15   8   8   LDA #$50
87:CA17   8   8   STA $33           ; Store an eighty-update delay for zero or three.
87:CA19   8   8   JMP $CA27         ; Skip the other delay writes.
```

### 87:CA1C

Set the delay for RNG residue one.

```asm
; Source    M   X   Instruction       Interpretation
87:CA1C   8   8   LDA #$3C
87:CA1E   8   8   STA $33           ; Wait sixty controller updates.
87:CA20   8   8   JMP $CA27         ; Join the common release exit.
```

### 87:CA23

Set the delay for RNG residue two and finish the release update.

```asm
; Source    M   X   Instruction       Interpretation
87:CA23   8   8   LDA #$28
87:CA25   8   8   STA $33           ; Wait forty controller updates.
87:CA27   8   8   JMP $CA2E         ; All three delay paths bypass script advancement on this release.
```

### 87:CA2A

Advance the preparation script while the release counter is nonzero.

```asm
; Source    M   X   Instruction       Interpretation
87:CA2A   8   8   JSL $848EEA       ; Advance script one without sampling the RNG.
87:CA2E   8   8   RTS
```

### 87:CA2F

Count down the random delay.

```asm
; Source    M   X   Instruction       Interpretation
87:CA2F   8   8   DEC $33
87:CA31   8   8   BNE $87:CA3A      ; While nonzero, advance script zero regardless of the terminal flag.
87:CA33   8   8   LDA #$02
87:CA35   8   8   STA $01           ; Restore phase two without restarting the current script.
87:CA37   8   8   JMP $CA3E         ; No advance or phase-two test on the expiry tick.
```

### 87:CA3A

Continue the cooldown script.

```asm
; Source    M   X   Instruction       Interpretation
87:CA3A   8   8   JSL $848EEA       ; A delay of N updates takes N minus one script advances in phase six.
87:CA3E   8   8   RTS
```

### 87:CA3F

Request a slot in the eight-record projectile pool.

```asm
; Source    M   X   Instruction       Interpretation
87:CA3F   8   8   REP #$10          ; Force word indexes before invoking the allocator.
87:CA41   8  16   JSL $828358       ; Return with M8 and X16. Z set indicates a candidate slot in X.
```

### 87:CA45

Populate a falling projectile only after a successful allocation.

```asm
; Source    M   X   Instruction       Interpretation
87:CA45   8  16   BNE $87:CA78      ; Failure jumps directly to width restoration. There is no retry or rollback.
87:CA47   8  16   INC $0000,X       ; Activate a slot whose starting word was zero by incrementing its low byte.
87:CA4A   8  16   LDA #$1F
87:CA4C   8  16   STA $000A,X       ; Set projectile ID $1F. Its table differs from the enemy table.
87:CA4F   8  16   LDA $18
87:CA51   8  16   STA $0018,X       ; Copy the parent metadata byte at +$18.
87:CA54   8  16   LDA $11
87:CA56   8  16   STA $0011,X       ; Copy flags from +$11.
87:CA59   8  16   LDA $16
87:CA5B   8  16   STA $0016,X       ; Copy the parent script group selector.
87:CA5E   8  16   LDA #$40
87:CA60   8  16   STA $001E,X       ; Set the low acceleration byte to $40.
87:CA63   8  16   STZ $001F,X       ; Clear its high byte before widening A.
87:CA66   8  16   REP #$20
87:CA68  16  16   LDA $05
87:CA6A  16  16   STA $0005,X       ; Copy the integer X word. The preceding fraction is outside this store.
87:CA6D  16  16   LDA $08
87:CA6F  16  16   STA $0008,X       ; Copy integer Y in the same way.
87:CA72  16  16   STZ $001A,X       ; Clear the horizontal velocity word.
87:CA75  16  16   STZ $001C,X       ; Clear vertical velocity. No parent address is stored.
```

### 87:CA78

Normalize the return widths after either allocation outcome.

```asm
; Source    M   X   Instruction       Interpretation
87:CA78  16  16   SEP #$30          ; The success path arrives with word A and the failure path with byte A. SEP selects both byte widths for the caller.
87:CA7A   8   8   RTS
```

### 82:8358

Search the pool without reserving the slot inside the allocator.

```asm
; Source    M   X   Instruction       Interpretation
82:8358   8  16   REP #$30          ; Use word A and indexes for the occupancy test.
82:835A  16  16   LDX #$1428        ; Restart at $1428 on each request.
82:835D  16  16   LDA $0000,X
82:8360  16  16   BEQ $82:833B      ; A zero first word branches to a shared success exit.
82:8362  16  16   TXA
82:8363  16  16   CLC
82:8364  16  16   ADC #$0040        ; Advance by $40 bytes.
82:8367  16  16   TAX
82:8368  16  16   CPX #$1628
82:836B  16  16   BCC $82:835D      ; Visit eight records up to and including $15E8.
82:836D  16  16   SEP #$20
82:836F   8  16   LDA #$01          ; Return one with Z clear on exhaustion. Indexes remain 16-bit.
82:8371   8  16   RTL
```

### 82:833B

Report a free slot to the emitter.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M and Z while preserving the 16-bit slot address in X.
82:833D   8  16   RTL
```

### 80:D4A3

Run active projectiles in ascending slot order.

```asm
; Source    M   X   Instruction       Interpretation
80:D4A3   8   8   REP #$20
80:D4A5  16   8   LDA #$1428        ; The normal pass begins at the same $1428 base as allocation.
80:D4A8  16   8   TCD               ; Install the slot as the direct page.
80:D4A9  16   8   SEP #$30
80:D4AB   8   8   LDA $00
80:D4AD   8   8   BEQ $80:D4B2      ; Skip only inactive slots.
80:D4AF   8   8   JSR $D4E9         ; Call the local dispatcher with both widths set to eight.
80:D4B2   8   8   REP #$21
80:D4B4  16   8   TDC
80:D4B5  16   8   ADC #$0040        ; Advance by $40 bytes.
80:D4B8  16   8   CMP #$1628
80:D4BB  16   8   BCC $80:D4A8      ; Stop before $1628.
80:D4BD  16   8   SEP #$30
80:D4BF   8   8   RTS
```

### 80:D4E9

Select the falling projectile from its own directory.

```asm
; Source    M   X   Instruction       Interpretation
80:D4E9   8   8   REP #$20
80:D4EB  16   8   LDA $05
80:D4ED  16   8   STA $22           ; Snapshot integer X into the projectile record.
80:D4EF  16   8   LDA $08
80:D4F1  16   8   STA $24           ; Snapshot integer Y.
80:D4F3  16   8   SEP #$20
80:D4F5   8   8   LDA #$80
80:D4F7   8   8   TRB $0E           ; Clear bit 7 of +$0E before the contact gate.
80:D4F9   8   8   LDA $0A
80:D4FB   8   8   ASL A             ; Double projectile ID $1F in byte A.
80:D4FC   8   8   TAX
80:D4FD   8   8   JMP ($F793,X)     ; Use byte offset $3E in the word directory at $80F793.
```

### 80:F88F

Bridge projectile ID $1F to bank $87.

```asm
; Source    M   X   Instruction       Interpretation
80:F88F   8   8   JSL $87858F       ; Call the falling-drop controller with D on its own slot.
80:F893   8   8   RTS               ; Return to the ordinary projectile sweep.
```

### 87:858F

Update the drop, test contact and release it when necessary.

```asm
; Source    M   X   Instruction       Interpretation
87:858F   8   8   LDX $01           ; Use the primary phase byte as an even offset.
87:8591   8   8   JSR ($85B9,X)     ; Select one of three local handlers in bank $87.
87:8594   8   8   LDA $03
87:8596   8   8   BNE $87:85B4      ; A nonzero completion byte takes the direct release path immediately.
87:8598   8   8   LDA $37
87:859A   8   8   BNE $87:85AC      ; Impact suppresses body contact but can still enter the queue.
87:859C   8   8   LDA $0BCF
87:859F   8   8   STA $02           ; Save the player health byte at +$02 before body contact.
87:85A1   8   8   JSL $849B03       ; Call the shared body helper. It can choose the player or the vehicle.
87:85A5   8   8   LDA $0BCF
87:85A8   8   8   CMP $02           ; Compare the player byte after the call with the saved value.
87:85AA   8   8   BNE $87:85B4      ; Any byte change causes release. The test does not use the contact return value.
87:85AC   8   8   JSL $8280B4       ; Refresh the queue flag only if the preceding checks allowed it.
87:85B0   8   8   LDA $0E
87:85B2   8   8   BNE $87:85B8      ; Retain on a nonzero +$0E. The drop lacks the separate wide parent lifetime test.
87:85B4   8   8   JSL $8283A3       ; Clear local projectile state directly without following a placement link.
87:85B8   8   8   RTL               ; Retained and released paths both return to the projectile veneer.
```

### 87:85BF

Initialize the projectile on its first own dispatch.

```asm
; Source    M   X   Instruction       Interpretation
87:85BF   8   8   LDA #$02
87:85C1   8   8   STA $01           ; Select phase two, without probing or moving yet.
87:85C3   8   8   STA $27           ; Set local health to two.
87:85C5   8   8   LDA #$01
87:85C7   8   8   STA $28           ; Initialize +$28 to one.
87:85C9   8   8   LDA #$02
87:85CB   8   8   STA $26           ; Set body damage to two.
87:85CD   8   8   LDA #$06
87:85CF   8   8   STA $12           ; Queue selector six differs from the emitter selector four.
87:85D1   8   8   STZ $03           ; Clear completion.
87:85D3   8   8   STZ $37           ; Enable body contact.
87:85D5   8   8   STZ $38           ; Clear the impact request latch.
87:85D7   8   8   LDA #$01
87:85D9   8   8   STA $28           ; Repeat the write to +$28.
87:85DB   8   8   REP #$20
87:85DD  16   8   LDA #$C360
87:85E0  16   8   STA $20           ; Install the contact address $C360 in the usual data bank.
87:85E2  16   8   SEP #$20
87:85E4   8   8   STZ $29           ; No horizontal probe displacement.
87:85E6   8   8   LDA #$08
87:85E8   8   8   STA $2A           ; The sample is eight pixels below projectile integer Y.
87:85EA   8   8   LDA #$02
87:85EC   8   8   JSL $848F07       ; Start script two and return through the common contact checks.
87:85F0   8   8   RTS
```

### 87:85F1

Probe the foreground before any falling step.

```asm
; Source    M   X   Instruction       Interpretation
87:85F1   8   8   JSL $8490A0       ; The actor sampler uses integer coordinates plus signed offsets +$29 and +$2A and returns the material byte in A.
87:85F5   8   8   CMP #$00          ; Explicitly compare the entire byte with zero after the sampler restores D. There is no six-bit material mask here.
87:85F7   8   8   BEQ $87:860A      ; Only zero takes the acceleration and motion path.
87:85F9   8   8   LDA #$03
87:85FB   8   8   JSL $848F07       ; A nonzero result immediately selects script three.
87:85FF   8   8   LDA #$01
87:8601   8   8   STA $37           ; Suppress body contact on this same update.
87:8603   8   8   LDA #$04
87:8605   8   8   STA $01           ; Set phase four for the stationary impact.
87:8607   8   8   JMP $8612         ; Skip motion and script advancement. No integer correction to the terrain is performed.
```

### 87:860A

Apply gravity on a zero sample.

```asm
; Source    M   X   Instruction       Interpretation
87:860A   8   8   JSL $8281E8       ; The helper subtracts the low acceleration byte from signed VY, adds VX to X and subtracts VY from Y. From rest the first downward displacement is $40/256 pixel.
87:860E   8   8   JSL $848EEA       ; Advance the falling script after motion. No second terrain probe occurs this update.
87:8612   8   8   RTS
```

### 87:8613

Process the impact latch and the script terminal bit separately.

```asm
; Source    M   X   Instruction       Interpretation
87:8613   8   8   LDA $38
87:8615   8   8   BNE $87:8627      ; Skip the one-shot check after the latch is set.
87:8617   8   8   LDA $0F
87:8619   8   8   CMP #$01
87:861B   8   8   BNE $87:8627      ; Require the entire script flag byte to equal one. A set low bit with other flags is insufficient.
87:861D   8   8   LDA #$01
87:861F   8   8   STA $38           ; Set the latch before calling the external service.
87:8621   8   8   LDA #$56
87:8623   8   8   JSL $8088A2       ; Submit a single CPU-side request. No output data is interpreted.
87:8627   8   8   LDA $0F
87:8629   8   8   BMI $87:8632      ; Bit 7 selects completion independently of the one-shot latch.
87:862B   8   8   JSL $848EEA       ; Advance the impact script once with no position update.
```

### 87:862F

Wait for a subsequent terminal test.

```asm
; Source    M   X   Instruction       Interpretation
87:862F   8   8   JMP $8636         ; A terminal flag newly set by advancement is checked on the next phase-four update.
```

### 87:8632

Mark the drop for immediate release by its common tail.

```asm
; Source    M   X   Instruction       Interpretation
87:8632   8   8   LDA #$01
87:8634   8   8   STA $03           ; Set +$03 to one. The next instruction after state dispatch tests this byte before contact or queue processing.
87:8636   8   8   RTS
```

### 82:83A3

Clear the projectile slot without rearming an enemy placement.

```asm
; Source    M   X   Instruction       Interpretation
82:83A3   8   8   REP #$20
82:83A5  16   8   STZ $00           ; Clear status and phase as a word.
82:83A7  16   8   STZ $02           ; Clear saved health and completion.
82:83A9  16   8   STZ $0E           ; Clear the queue and script flag bytes.
82:83AB  16   8   STZ $2C           ; Clear the word at +$2C. The two position fractions are outside these stores.
82:83AD  16   8   SEP #$20          ; Restore byte A before returning.
82:83AF   8   8   RTL
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `XSharp.LevelSandbox/Assets/Levels/X1/04.xlevel`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/Entities/Enemies/DrippingLava.cs`
- `XSharp/Engine/StageProgress.cs`
- `XSharp.Enemies.X1/Roster.cs`
- `docs/enemies/native/review/X1-FlamePillar.md`
- `docs/parity/native-code/x1/x1-service-8490a0.md`
- `docs/parity/native-code/x1/x1-service-849b03.md`
- `docs/parity/native-code/x1/x1-service-80d2c1.md`

## Open questions

- The six stage 04 source events and package rows establish placement, not guaranteed admission, pool availability or timing during a live run. This static review does not cover another ROM revision.
- The package uses original_object entries. The loader calls StageObjectEnabled, which gates $47 on Shotgun Ice but has no $4C rule. AddObjectEvent can consult registered content before falling back to AddDrippingLava. The reviewed X1 roster has no dedicated registration and the legacy DrippingLava subclass is empty. The inspected fallback has no emitter or drop controller. No live module configuration was tested.
- Allocation copies integer coordinates without initializing +$04 or +$07. The direct release path does not clear these fractions either. Other pool initialization could affect their initial values. No owner pointer is assigned or consulted by these local paths.
- Script lengths, exact first-release and impact durations and visual or sound output were not measured. The impact request is documented only as a CPU-side one-shot condition. Collision damage and the effects of different stage terrain configurations require separate testing.
