# X3 — Moving wall correction, side masks and the pressure latch

$04:DD88 (headerless file offset $025D88). Continues x3-actor-38 at the vertical branch of $04:DD5A. Stage $0A marker 32 supplies a moving wall at (2360,1727). Normal contact can change both integer coordinates and OR an entire word at player +$2C. The side mask depends on facing, separation and the inherited X register. A neutral 16-HP player at (2384,1775) on the original foreground first receives a pressure debit on t230, one visit after the opposing terrain contact.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $0000 / $0002 | 2 | Signed horizontal and vertical depths from the primary overlap. A negative value moves toward the lower coordinate. | `04:DD69`, `04:DE03` |
| Low WRAM | $0004 / $0006 | 2 | Horizontal and vertical overlap magnitudes including one boundary pixel. | `04:DD8B`, `04:DD9F`, `04:DDF7` |
| Low WRAM | $000A / $000C | 1 | Low vertical difference and player bottom offset after initial overlap. | `04:DDC2`, `04:DDCF`, `04:DDDE`, `04:DDE2` |
| Wall at D | +$08 | 2 | Integer Y used in the clearance test after shifting the player. | `04:DDB7` |
| Wall at D | +$11 | 1 | Bit six read through bit fourteen of the word at +$10. | `04:DDF0`, `04:DE08` |
| Wall at D | +$20 | 2 | Pointer to descriptor in DBR $06. Stage $0A ID $38 installs $C5DE with center X offset 54, center Y offset 0 and half extents 64 by 68. | `04:DDD2`, `04:DDD4`, `04:DDDB` |
| Player at $09D8 | +$20 | 2 | The supplied standing descriptor $B404 has X offset zero, Y offset -1 and half extents 6 by 14. | `04:DDC5`, `04:DDC8`, `04:DDCC` |
| Player at $09D8 | +$05 / +$08 | 2 | Position words. X and Y additions wrap at 16 bits, leaving subpixel bytes untouched. | `04:DDAE`, `04:DE17` |
| Player at $09D8 | +$2C | 2 | The low byte contributes to the following player sample with +$2B. A side operation can also set bits in the second byte. | `04:DDB2`, `04:DE1B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:DD6A` | `5C CC 04` | encoded | `04:CC5C` | `04:DD69` | Shared primary collision test. Carry set makes the four scratch words available. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:DD69

Input contract from the earlier listing

```asm
; Source    M   X   Instruction       Interpretation
04:DD69   8  16   JSL $04CC5C       ; At $05:BCDC the caller has D at the wall, DBR=$06, M=X=8, decimal clear. The helper saves P, widens indexes, requires nonzero low-seven-bit player HP, sets X=$09D8 and calls this overlap reader. Carry clear exits. On carry set it widens A, skips vertical correction for horizontal magnitude below eight, and sets actor +$2C bit zero for a negative signed vertical depth.
```

### 04:DD88

Support above the wall, signed vertical depth negative

```asm
; Source    M   X   Instruction       Interpretation
04:DD88  16  16   LDX #$0004        ; Select word mask four. For $C5DE against $B404, define dx and dy as wall center minus player center. Absolute contact magnitudes are 71-abs(dx) and 83-abs(dy). The support path requires abs(dx) at most 63 and dy nonnegative.
04:DD8B  16  16   LDA $0006         ; Read magnitude including the shared boundary pixel.
04:DD8E  16  16   CMP #$0006
04:DD91  16  16   BCC $04:DD96      ; Retain 1 through 5. Clamp larger values to five.
04:DD93  16  16   LDA #$0005
04:DD96  16  16   DEC A             ; Subtract one before negating. An exact edge still sets support with zero motion.
04:DD97  16  16   EOR #$FFFF
04:DD9A  16  16   INC A
04:DD9B  16  16   BRA $04:DDAA      ; Add zero to minus four pixels to player Y.
```

### 04:DD9D

Lower contact and shared Y publication

```asm
; Source    M   X   Instruction       Interpretation
04:DD9D  16  16   REP #$20          ; The other branch retains X=$0008 from $04:DD7B and does not set the actor rider bit.
04:DD9F  16  16   LDA $0006
04:DDA2  16  16   CMP #$0006
04:DDA5  16  16   BCC $04:DDAA      ; Magnitudes 1 through 5 are added without the support path decrement.
04:DDA7  16  16   LDA #$0000        ; From six onward add zero, retaining contact bit three.
04:DDAA  16  16   CLC
04:DDAB  16  16   ADC $09E0         ; Use the player integer center field. Neither path changes its fractional byte.
04:DDAE  16  16   STA $09E0
04:DDB1  16  16   TXA
04:DDB2  16  16   TSB $0A04         ; TSB ORs the mask into $0A04..05. Ignore its zero result.
```

### 04:DDB5

Distance from the player bottom after any Y correction

```asm
; Source    M   X   Instruction       Interpretation
04:DDB5  16  16   REP #$30          ; Also entered directly on a narrow horizontal overlap.
04:DDB7  16  16   LDA $08
04:DDB9  16  16   LDX #$09D8        ; Keep the full player slot address in X throughout the descriptor reads.
04:DDBC  16  16   SEC
04:DDBD  16  16   SBC $0008,X       ; Subtract the corrected integer player Y from actor Y.
04:DDC0  16  16   SEP #$20
04:DDC2   8  16   STA $000A         ; Retain only the low byte.
04:DDC5   8  16   LDY $0020,X       ; Load the player descriptor word from +$20 in the mirrored player record.
04:DDC8   8  16   LDA $0001,Y
04:DDCB   8  16   CLC
04:DDCC   8  16   ADC $0003,Y       ; Byte offset Y plus half height. $06:B404 gives -1+14=13.
04:DDCF   8  16   STA $000C
04:DDD2   8  16   LDY $20           ; Read the actor descriptor through D. $06:C5DE supplies offset zero and half height 68.
04:DDD4   8  16   LDA $0001,Y
04:DDD7   8  16   EOR #$FF          ; Form the low-byte negation of the actor offset.
04:DDD9   8  16   INC A
04:DDDA   8  16   CLC
04:DDDB   8  16   ADC $0003,Y       ; Add the actor half height after clearing carry.
04:DDDE   8  16   ADC $000C         ; Include carry from the preceding ADC. This matters for a supplied offset of +1 with height 68.
04:DDE1   8  16   SEC
04:DDE2   8  16   SBC $000A         ; For the standard pair compute 81 minus the low byte of the updated actor-player Y difference.
04:DDE5   8  16   BPL $04:DDEA      ; Take the magnitude of that signed byte. The $80 case remains $80.
04:DDE7   8  16   EOR #$FF
04:DDE9   8  16   INC A
04:DDEA   8  16   CMP #$05
04:DDEC   8  16   BCC $04:DE1E      ; Below five, omit both X movement and the horizontal word write.
```

### 04:DDEE

Signed horizontal correction and inherited mask

```asm
; Source    M   X   Instruction       Interpretation
04:DDEE   8  16   REP #$20
04:DDF0  16  16   BIT $10           ; A16 BIT copies actor +$11 bit six into V. When clear the branch leaves X=$09D8.
04:DDF2  16  16   BVC $04:DDF7
04:DDF4  16  16   LDX #$0002        ; When set, replace X with two for either side.
04:DDF7  16  16   LDA $0004         ; Read the absolute horizontal overlap from the initial contact even if Y moved.
04:DDFA  16  16   CMP #$0006
04:DDFD  16  16   BCC $04:DE02      ; Clamp to five before the decrement, yielding a shift of 0..4.
04:DDFF  16  16   LDA #$0005
04:DE02  16  16   DEC A
04:DE03  16  16   LDY $0000         ; Load the signed horizontal depth into Y. A wall center strictly left of the player gives a positive value.
04:DE06  16  16   BPL $04:DE13      ; When the player lies to the right, skip the second mask choice and keep X. This includes exact edge contact.
04:DE08  16  16   BIT $10
04:DE0A  16  16   BVS $04:DE0F      ; On a negative depth preserve mask two for bit six set.
04:DE0C  16  16   LDX #$0001        ; Only the bit-clear, negative-depth case assigns one.
04:DE0F  16  16   EOR #$FFFF        ; Negate to move the player left.
04:DE12  16  16   INC A
04:DE13  16  16   CLC
04:DE14  16  16   ADC $09DD
04:DE17  16  16   STA $09DD         ; Write the wrapped integer X and preserve its fraction.
04:DE1A  16  16   TXA
04:DE1B  16  16   TSB $0A04         ; TSB operates on a word. The bit-clear, positive-depth path ORs $09D8, including $09 into player +$2D. A later $04:CA30 overlap check may change low bits independently.
```

### 04:DE1E

Restore status

```asm
; Source    M   X   Instruction       Interpretation
04:DE1E  16  16   SEP #$30          ; All correction paths normalize register widths. An early clearance exit already has M=8. Index high bytes clear.
04:DE20   8   8   PLP               ; Pop the original status saved at $04:DD5A, including the incoming carry. A, X and Y are scratch.
```

### 04:DE21

Return to the wall controller

```asm
; Source    M   X   Instruction       Interpretation
04:DE21   8   8   RTL               ; For this caller M=X=8, DBR=$06 and D remains the wall. $05:BCE0 next evaluates pressure before the second overlap check.
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-actor-38.md`
- `docs/parity/native-code/x3/x3-actor-trapper.md`
- `docs/parity/native-code/x3/x3-service-04d06f.md`
- `docs/parity/native-code/x3/x3-player-states.md`
- `docs/parity/native-code/x3/x3-armor-shield.md`
- `docs/parity/native-code/x3/x3-shared-07d312.md`
- `docs/parity/native-code/x2/x2-actor-bar-waying.md`
- `docs/parity/native-code/x2/x2-pool-f59a-03.md`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp.Enemies.X3/Roster.cs`
- `XSharp.LevelSandbox/Assets/Levels/X3/10.xlevel`

## Open questions

- Regression. test_x3_moving_walls.py checks both facing values across 612 boundary cases. The X2 $01:D822 and X3 $04:DD5A spans of 200 bytes differ only in the JSL operand for $08:D865 versus $04:CC5C. Forty supplied equal geometries agree in each title, including the $09D8 side word. X2 uses synthetic WRAM copies of four scalar fields. No matching X1 wall controller is inferred.
- With no player descriptor, dispatch from $00:D9CB creates generations 0..4 on t0,61,122,183,244. At fixed player Y=1710 and zero initial fractions, the actor walker issues 48 calls to $02:C411 and releases the walls on t260,320,382,442,504. At Y=1711 a t259 root completion stops the other four in that pass, giving 28 calls and a common t260 release. Initial root X fraction $80 reduces those last figures to 27 calls and t259 release. When the pool is full at t61, freeing one record next visit produces no retry.
- The side-mask control supplies player (2592,1599) across the solid column, with the actor walker alone. At t63 the first successor moves to (2503,1599) and $04:DE1B publishes $09DC after vertical support. The visible consequence of the high byte and an actual route to that side of the wall remain open.
- The separate $00:D957 pressure test uses original foreground cells, camera (2304,1584), neutral input and only the supplied wall placement. At t229 X=2489, player +$2B=5 and +$2C=$C2. At t230 $04:8012 caches $C7 at +$5E. Four actors request $7F through $05:BD27 and $04:D065, including three without a new X correction. HP 16 depletes, $8C is posted, and action $0C/02 runs on t231. Clearing either contact before t230 prevents the requests. With armor, 63 or 61 also depletes 16 HP. The test does not reproduce room entry, camera travel, transfer timing or rendering.
- The historical 10.xlevel includes an original_object for $38. BaseEngine.AddObjectEvent has no explicit fallback here. The separate native_wall_admission.py trial observes an enabled event, zero registered factories for this pair and no new entity in the recorded sandbox host. Recheck that admission independently of contact or scheduling after content changes.
