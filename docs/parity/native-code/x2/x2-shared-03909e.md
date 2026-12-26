# X2 — Cannon Driver opening smoke, allocation order and retained fractions

In X2 USA the three opening steps $06, $08 and $0A call $03:909E before handling motion, waiting or heavy fire. It temporarily points D at zero, builds five scratch words and restores the body before the long call. $03:B5C4 attempts a small slot on ticks divisible by four. Success alone consumes two random values. Both integer coordinates use parent minus 26 plus (draw AND 28). The separate $0020 scratch word has no reader in this path. In XSharp, CannonDriverEffects.Ambient uses the same low-byte masks, ReserveCannonDriverAmbient runs before the draws, and Emit reapplies the slot fractions. I checked the existing intro actor and event captures against the previous integer origin and current tick. All 108 requests succeeded, 6 airborne, 30 waiting and 72 during opening fire. Both axes cover the eight offsets from -26 through +2 in steps of four. Of 108 initial positions, 101 retain a nonzero fractional byte on at least one axis. All 89 repeat uses of a slot in these rows matched its previous observed starting fraction pair. All 2,700 ambient rows match initialization followed by 24 upward moves of 384 subpixels per lifetime when those fractions are included.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $0000 | 2 | Tick mask 3. The burst path replaces it with -31, and a successful heavy request uses this address for the projectile pointer. | `03:90A5`, `03:90B5`, `03:B5C9`, `03:904D`, `03:9097`, `03:8E9C` |
| Low WRAM | $0002 | 2 | X mask $001C. Zeroing the high byte excludes the high accumulator byte of the generator. | `03:90A9`, `03:90B7`, `03:B5F9` |
| Low WRAM | $0004 | 2 | Y mask $001C for the second draw. | `03:90AB`, `03:90B9`, `03:B60A` |
| Low WRAM | $0006 | 2 | Shared unsigned bias subtracted from each masked draw, $001A here and $0010 for the other caller family. | `03:90AF`, `03:90BB`, `03:B5AE`, `03:B5FD`, `03:B60E` |
| Low WRAM | $0008 | 2 | Fifth parameter word $0020, unused by $B5C4. The burst overwrites it with 7 before testing it. | `03:90B3`, `03:90BD`, `03:B5B2`, `03:905F`, `08:E126` |
| Low WRAM | $09CC | 1 | Current game tick. A nonzero masked result returns before allocation, so paused or missed visits cannot be counted as emitted particles. | `03:B5C6`, `08:E10E`, `08:E123` |
| Low WRAM | $09D6 | 2 | Updated seed. If T is three times the old word modulo 65536, the new high byte is high(T). Low becomes old low plus high(T) modulo 256. Returned B is low(T). | `08:CB45`, `08:CB4A`, `08:CB50`, `08:CB54`, `08:CB57` |
| Cannon Driver direct page | +$05 | 2 | Body integer X, read with D restored before the long call. The airborne visit has not yet integrated velocity. | `03:90BF`, `03:B601`, `03:8E3C` |
| Cannon Driver direct page | +$08 | 2 | Body integer Y added to the second masked and biased draw. | `03:B612`, `03:8EAE` |
| Cannon Driver direct page | +$0B | 1 | Type 3 actor parameter. Three times this byte selects the control triple. This is independent of the published small object's subtype. | `03:8D06`, `03:8D0A`, `03:8D0D` |
| Cannon Driver direct page | +$1F | 1 | Piece counter becomes a 120-update delay on landing. Atmospheric emission runs before each ground decrement. | `03:8E0F`, `03:8E25`, `03:8E5D`, `03:8E67` |
| Cannon Driver direct page | +$2B | 1 | After the terrain call, bit 2 triggers the landing transition. | `03:8E44`, `03:8E46` |
| Cannon Driver direct page | +$34 | 1 | Primary control offset. Zero selects the opening table wrapper. | `03:8D10`, `03:8D4E`, `03:8D50` |
| Cannon Driver direct page | +$3B | 1 | Live heavy count. Exactly one inhibits only the shot timer, leaving ambient attempts enabled. | `03:8D1E`, `03:8E78`, `03:8E7A`, `03:8E94` |
| Cannon Driver direct page | +$3C | 1 | Heavy timer starts at 45. Only successful allocation reloads it in the firing step. | `03:8E6E`, `03:8E7E`, `03:8E98` |
| Cannon Driver direct page | +$3D | 1 | Even opening substate offsets 0 through $0A. The last three call the ambient wrapper. | `03:8D9F`, `03:8E33`, `03:8E61`, `03:8E72` |
| Small object at $1818 + $20 * i, i = 0 to 39 | +$00 | 1 | Activity. A zero word covering this byte and the next is required for reservation. Publishing increments the byte to 1. | `00:DA9C`, `03:B5D6`, `80:D010`, `00:DB5E` |
| Small object at $1818 + $20 * i, i = 0 to 39 | +$01 | 1 | Initialization latch. Clear at allocation and increment to 1 on the first normal visit. | `03:B5DE`, `03:EAC3`, `03:EAC7` |
| Small object at $1818 + $20 * i, i = 0 to 39 | +$02 | 2 | State $0010 stored as two byte writes. The low byte alone indexes the later state table. | `03:B5E3`, `03:B5E6`, `03:EB03` |
| Small object at $1818 + $20 * i, i = 0 to 39 | +$04 | 6 | Two three-byte positions. The leading byte of each is the fraction. Emission updates only the following integer words. XSharp applies the reserved slot's fractions in Emit. | `03:B603`, `03:B614`, `00:D9B2`, `00:D9B6`, `00:D9C8`, `00:D9CC` |
| Small object at $1818 + $20 * i, i = 0 to 39 | +$0A | 1 | Small-object family $10, doubled for the scheduler's word table. | `03:B5DB`, `80:D018`, `80:D01A` |
| Small object at $1818 + $20 * i, i = 0 to 39 | +$0B | 1 | One-use subtype $14 selects the descriptor at stride four. Initialization clears this field. | `03:B5EB`, `03:EAC9`, `03:EACB` |
| Small object at $1818 + $20 * i, i = 0 to 39 | +$0E | 1 | Submission byte, cleared on rejection and set to $81 on acceptance. The restricted scheduler uses its sign. | `00:D87B`, `00:D882`, `80:D048` |
| Small object at $1818 + $20 * i, i = 0 to 39 | +$0F | 1 | Sequence flag byte. Negative on entry releases immediately before advancing again. | `03:EBC3`, `03:EBC5`, `00:DB62` |
| Small object at $1818 + $20 * i, i = 0 to 39 | +$11 | 1 | Initial flags $34 satisfy the nonzero mask $0E test, skipping the optional merge. | `03:B5F0`, `03:EAE0`, `03:EAE2` |
| Small object at $1818 + $20 * i, i = 0 to 39 | +$1A | 4 | Signed 8.8 horizontal and upward velocities, 0 and $0180. Y decreases by 1.5 pixels per active movement visit. | `03:B617`, `03:B61D`, `00:D9B4`, `00:D9CA` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:90C1` | `C4 B5 03` | encoded | `03:B5C4` | `03:90C0` | Restore D first, then call the common emitter. |
| `03:B5D1` | `97 DA 00` | encoded | `00:DA97` | `03:B5D0` | Scan the small-object pool before drawing. |
| `03:B5F6` | `42 CB 08` | encoded | `08:CB42` | `03:B5F5` | First positional draw, used for X. |
| `03:B607` | `42 CB 08` | encoded | `08:CB42` | `03:B606` | Second positional draw, used for Y. |
| `80:FBA6` | `9E FC` | `80` | `80:FC9E` | `80:D225` | Actor $0C, independent of the later effect ID. |
| `80:FC9F` | `F7 8C 03` | encoded | `03:8CF7` | `80:FC9E` | The long bridge changes program bank to $03. |
| `03:8CFC` | `02 8D` | `03` | `03:8D02` | `03:8CF9` | Offset 0. Initialize. |
| `03:8CFE` | `4A 8D` | `03` | `03:8D4A` | `03:8CF9` | Offset 2. Active. |
| `03:8D00` | `FB 8F` | `03` | `03:8FFB` | `03:8CF9` | Offset 4. Retire. |
| `03:8D88` | `9C 8D` | `03` | `03:8D9C` | `03:8D50` | Offset 0. Opening. |
| `03:8D8A` | `C6 8E` | `03` | `03:8EC6` | `03:8D50` | Offset 2. Stationary fire. |
| `03:8D8C` | `71 8F` | `03` | `03:8F71` | `03:8D50` | Offset 4. Alternate primary 4. |
| `03:8D8E` | `76 8F` | `03` | `03:8F76` | `03:8D50` | Offset 6. Alternate primary 6. |
| `03:8DA6` | `B2 8D` | `03` | `03:8DB2` | `03:8DA1` | Offset 0. Initialize opening. |
| `03:8DA8` | `C5 8D` | `03` | `03:8DC5` | `03:8DA1` | Offset 2. Wait for signal. |
| `03:8DAA` | `D6 8D` | `03` | `03:8DD6` | `03:8DA1` | Offset 4. Attempt fragments. |
| `03:8DAC` | `36 8E` | `03` | `03:8E36` | `03:8DA1` | Offset 6. Airborne. |
| `03:8DAE` | `64 8E` | `03` | `03:8E64` | `03:8DA1` | Offset 8. Ground wait. |
| `03:8DB0` | `75 8E` | `03` | `03:8E75` | `03:8DA1` | Offset 10. Heavy fire. |
| `03:8E37` | `9E 90` | `03` | `03:909E` | `03:8E36` | Airborne calls the ambient wrapper in program bank $03. |
| `03:8E65` | `9E 90` | `03` | `03:909E` | `03:8E64` | Waiting calls the ambient wrapper in program bank $03. |
| `03:8E76` | `9E 90` | `03` | `03:909E` | `03:8E75` | Opening fire calls the ambient wrapper in program bank $03. |
| `03:8DDB` | `97 DA 00` | encoded | `00:DA97` | `03:8DDA` | Small fragment allocation. |
| `03:8E3A` | `47 90` | `03` | `03:9047` | `03:8E39` | Separate burst wrapper. |
| `03:8E3D` | `8D D9 00` | encoded | `00:D98D` | `03:8E3C` | Apply gravity and movement. |
| `03:8E41` | `5E CD 08` | encoded | `08:CD5E` | `03:8E40` | Terrain handling before the landing test. |
| `03:8E85` | `68 90` | `03` | `03:9068` | `03:8E84` | Separate allocation and parent link for the heavy shot. |
| `03:9063` | `0B E1 08` | encoded | `08:E10B` | `03:9062` | Check the separate burst schedule. |
| `08:E162` | `BE E0 08` | encoded | `08:E0BE` | `08:E161` | Publish a burst only after its two positional draws. |
| `08:E0C4` | `97 DA 00` | encoded | `00:DA97` | `08:E0C3` | Attempt a small slot for the burst. |
| `03:906F` | `1C DB 00` | encoded | `00:DB1C` | `03:906E` | Projectile allocation uses another pool. |
| `03:B4FF` | `4E B5` | `03` | `03:B54E` | `03:B4FA` | Offset 2 of the alternate table. |
| `03:B501` | `67 B5` | `03` | `03:B567` | `03:B4FA` | Offset 4 of the alternate table. |
| `03:B54F` | `9D B5` | `03` | `03:B59D` | `03:B54E` | Use the second parameter set. |
| `03:B568` | `9D B5` | `03` | `03:B59D` | `03:B567` | Use the second parameter set. |
| `03:B5C0` | `C4 B5 03` | encoded | `03:B5C4` | `03:B5BF` | Same full bank and word as at $03:90C0. |
| `80:F673` | `2B F7` | `80` | `80:F72B` | `80:D01C` | Bank $80 word at $F653 + 2 * $10. |
| `80:F673` | `2B F7` | `80` | `80:F72B` | `80:D043` | Same table on the restricted path for negative activity. |
| `80:F72C` | `C3 EA 03` | encoded | `03:EAC3` | `80:F72B` | Initialize or update this small-object kind. |
| `03:EB18` | `C3 EB` | `03` | `03:EBC3` | `03:EB05` | $EB08 + $10 identifies the upward path. |
| `03:EBC8` | `5C DB 00` | encoded | `00:DB5C` | `03:EBC7` | Release the small-object header. |
| `03:EBCC` | `73 C6 08` | encoded | `08:C673` | `03:EBCB` | Advance before integrating. |
| `03:EBD0` | `AF D9 00` | encoded | `00:D9AF` | `03:EBCF` | Integrate signed velocities into the fractional coordinates. |
| `03:EBD4` | `59 D8 00` | encoded | `00:D859` | `03:EBD3` | Tail call into the camera-relative submission test. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:909E

Build a temporary parameter area and call the shared small-object emitter.

```asm
; Source    M   X   Instruction       Interpretation
03:909E   8   8   PHD               ; Save the parent direct-page register. Caller has already selected M8/X8.
03:909F   8   8   PEA $0000         ; Push a literal zero for PLD. Subsequent direct-page stores target low WRAM.
03:90A2   8   8   PLD
03:90A3   8   8   LDA #$03
03:90A5   8   8   STA $00           ; Set tick mask 3.
03:90A7   8   8   LDA #$1C
03:90A9   8   8   STA $02           ; Both axis masks receive $1C.
03:90AB   8   8   STA $04
03:90AD   8   8   LDA #$1A
03:90AF   8   8   STA $06           ; A single bias of $1A is used for both axes.
03:90B1   8   8   LDA #$20
03:90B3   8   8   STA $08           ; Write $20 to scratch +8. The callee never reads it.
03:90B5   8   8   STZ $01           ; Clear all five high bytes while M remains 8.
03:90B7   8   8   STZ $03
03:90B9   8   8   STZ $05
03:90BB   8   8   STZ $07
03:90BD   8   8   STZ $09
03:90BF   8   8   PLD               ; Restore the parent before +$05 and +$08 become coordinate reads.
03:90C0   8   8   JSL $03B5C4       ; The JSL includes bank $03. Every exit from the callee sets M8/X8.
03:90C4   8   8   RTS               ; Short return to one of the three opening steps. No caller branches on this result.
```

### 03:B5C4

Gate the allocation before any random draw.

```asm
; Source    M   X   Instruction       Interpretation
03:B5C4   8   8   SEP #$20
03:B5C6   8   8   LDA $09CC
03:B5C9   8   8   AND $0000         ; Test the low tick byte against absolute scratch $0000 with the normal low WRAM mapping.
03:B5CC   8   8   BNE $03:B620      ; A nonzero result skips allocation and both draws.
03:B5CE   8   8   REP #$10
03:B5D0   8  16   JSL $00DA97       ; X16 holds the returned slot base. Both allocator exits leave M8/X16.
```

### 03:B5D4

Configure one reserved object and choose its integer coordinates.

```asm
; Source    M   X   Instruction       Interpretation
03:B5D4   8  16   BNE $03:B620      ; Allocation failure skips every slot write and random call.
03:B5D6   8  16   INC $0000,X       ; Increment the known zero activity byte to one.
03:B5D9   8  16   LDA #$10
03:B5DB   8  16   STA $000A,X       ; Small-object ID $10 belongs to $F653.
03:B5DE   8  16   STZ $0001,X
03:B5E1   8  16   LDA #$10
03:B5E3   8  16   STA $0002,X       ; Its independent update selector is also $10.
03:B5E6   8  16   STZ $0003,X
03:B5E9   8  16   LDA #$14
03:B5EB   8  16   STA $000B,X       ; Initializer consumes subtype $14 once.
03:B5EE   8  16   LDA #$34
03:B5F0   8  16   STA $0011,X       ; Flags $34 already have a nonzero $0E field.
03:B5F3   8  16   REP #$20
03:B5F5  16  16   JSL $08CB42       ; First draw returns M16/X16 and leaves X on the slot.
03:B5F9  16  16   AND $0002
03:B5FC  16  16   SEC
03:B5FD  16  16   SBC $0006         ; Subtract the shared $001A bias with SEC.
03:B600  16  16   CLC
03:B601  16  16   ADC $05           ; Add the parent's integer X after CLC.
03:B603  16  16   STA $0005,X
03:B606  16  16   JSL $08CB42       ; Second draw independently determines Y.
03:B60A  16  16   AND $0004
03:B60D  16  16   SEC
03:B60E  16  16   SBC $0006         ; Y also subtracts scratch $0006.
03:B611  16  16   CLC
03:B612  16  16   ADC $08           ; Direct +$08 reads parent Y. Absolute scratch $0008 is unrelated.
03:B614  16  16   STA $0008,X       ; Store the Y integer only. Neither fractional byte was initialized here.
03:B617  16  16   STZ $001A,X
03:B61A  16  16   LDA #$0180
03:B61D  16  16   STA $001C,X       ; Set upward velocity to $0180 after clearing horizontal velocity.
```

### 03:B620

Common return, shown on the successful M16/X16 path.

```asm
; Source    M   X   Instruction       Interpretation
03:B620  16  16   SEP #$30          ; Skipped tick enters M8/X8, allocation failure M8/X16. SEP forces both widths to 8 without changing arithmetic flags.
03:B622   8   8   RTL               ; Z is clear on all paths. Carry is inherited on a tick skip, set by CPX on exhaustion, or left by Y addition on success. X is truncated.
```

### 00:DA97

Reserve by finding the first free small-object header.

```asm
; Source    M   X   Instruction       Interpretation
00:DA97   8  16   REP #$30
00:DA99  16  16   LDX #$1818        ; Begin at $1818. The effect pool has 40 slots.
00:DA9C  16  16   LDA $0000,X
00:DA9F  16  16   BEQ $00:DAFF      ; Only a zero word at +0 qualifies. Branch to the common allocator success exit.
00:DAA1  16  16   TXA
00:DAA2  16  16   CLC
00:DAA3  16  16   ADC #$0020
00:DAA6  16  16   TAX
00:DAA7  16  16   CPX #$1D18        ; Step $20 until the first excluded base $1D18.
00:DAAA  16  16   BCC $00:DA9C
00:DAAC  16  16   SEP #$20
00:DAAE   8  16   LDA #$01          ; Return A=1 with Z clear and carry set, M8/X16.
00:DAB0   8  16   RTL
```

### 00:DAFF

Shared successful scan exit.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set the M and Z bits. X stays 16 bits. The caller publishes activity.
00:DB01   8  16   RTL
```

### 08:CB42

Random draw with caller status preserved.

```asm
; Source    M   X   Instruction       Interpretation
08:CB42  16  16   PHP
08:CB43  16  16   REP #$20
08:CB45  16  16   LDA $09D6
08:CB48  16  16   ASL A             ; Compute the low word of three times the old seed.
08:CB49  16  16   CLC
08:CB4A  16  16   ADC $09D6
08:CB4D  16  16   XBA               ; Swap product bytes. The old product low byte remains in B.
08:CB4E  16  16   SEP #$20
08:CB50   8  16   STA $09D7         ; Store the product high byte as the new high seed byte.
08:CB53   8  16   CLC
08:CB54   8  16   ADC $09D6         ; Add the old low seed byte, modulo 256.
08:CB57   8  16   STA $09D6
08:CB5A   8  16   PLP               ; Restore the caller's M16/X16 and flags. A low matches the new seed low.
```

### 08:CB5B

Generator returns without changing the slot index.

```asm
; Source    M   X   Instruction       Interpretation
08:CB5B  16  16   RTL               ; The new seed high byte can differ from returned B. Mask $001C discards it, so XSharp NextValue is sufficient.
```

### 80:D221

Actor selection, separate from small-object dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D221   8   8   LDA $0A
80:D223   8   8   ASL A
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; Actor $0C selects $FB8E + $18 in program bank $80.
```

### 80:FC9E

Actor bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FC9E   8   8   JSL $038CF7       ; Call the Cannon Driver lifecycle with the body as D.
80:FCA2   8   8   RTS
```

### 03:8CF7

Body lifecycle.

```asm
; Source    M   X   Instruction       Interpretation
03:8CF7   8   8   LDX $01
03:8CF9   8   8   JMP ($8CFC,X)     ; The program bank supplies these three two-byte targets.
```

### 03:8D02

Choose the control triple at initialization.

```asm
; Source    M   X   Instruction       Interpretation
03:8D02   8   8   JSL $00DA22
03:8D06   8   8   LDA $0B           ; Multiply the event parameter by three for the data-bank lookup.
03:8D08   8   8   ASL A
03:8D09   8   8   CLC
03:8D0A   8   8   ADC $0B
03:8D0C   8   8   TAX
03:8D0D   8   8   LDA $C29D,X       ; Normal DBR $06 selects rows (0,0,0), (2,0,0) or (2,2,0).
03:8D10   8   8   STA $34           ; Of the five type 3 ID $0C placements, only stage 0 index 4 has parameter zero and selects the opening.
03:8D12   8   8   LDA $C29E,X
03:8D15   8   8   STA $35
03:8D17   8   8   LDA $C29F,X
03:8D1A   8   8   STA $36
03:8D1C   8   8   STZ $37
03:8D1E   8   8   STZ $3B           ; Initialize the live heavy count to zero.
03:8D20   8   8   LDA #$01
03:8D22   8   8   STA $38
03:8D24   8   8   STA $3C
03:8D26   8   8   LDA #$02
03:8D28   8   8   STA $26
03:8D2A   8   8   LDA #$04
03:8D2C   8   8   STA $12
03:8D2E   8   8   LDA $11
03:8D30   8   8   STA $33
03:8D32   8   8   LDA #$00
03:8D34   8   8   JSL $08C690
03:8D38   8   8   REP #$20
03:8D3A  16   8   LDA #$C2A6
03:8D3D  16   8   STA $20
03:8D3F  16   8   SEP #$20
03:8D41   8   8   STZ $39
03:8D43   8   8   STZ $3A
03:8D45   8   8   STZ $3D           ; Begin at opening offset zero.
03:8D47   8   8   STZ $3E
03:8D49   8   8   RTL
```

### 03:8D4A

First active control.

```asm
; Source    M   X   Instruction       Interpretation
03:8D4A   8   8   LDA $33
03:8D4C   8   8   TSB $11
03:8D4E   8   8   LDX $34
03:8D50   8   8   JSR ($8D88,X)     ; The primary selector uses a word table. Zero calls the opening.
```

### 03:8D9C

Opening dispatch saves P and forces byte widths.

```asm
; Source    M   X   Instruction       Interpretation
03:8D9C   8   8   PHP
03:8D9D   8   8   SEP #$30          ; M8/X8 applies to all three callers of $909E.
03:8D9F   8   8   LDX $3D
03:8DA1   8   8   JSR ($8DA6,X)     ; Use +$3D without scaling as the byte offset.
03:8DA4   8   8   PLP               ; Restore the outer handler's P.
```

### 03:8DA5

Return after restoring status.

```asm
; Source    M   X   Instruction       Interpretation
03:8DA5   8   8   RTS               ; Resume the active controller.
```

### 03:8DB2

Opening setup.

```asm
; Source    M   X   Instruction       Interpretation
03:8DB2   8   8   SEP #$20
03:8DB4   8   8   LDA #$B0
03:8DB6   8   8   STA $20
03:8DB8   8   8   LDA #$C2
03:8DBA   8   8   STA $21
03:8DBC   8   8   LDA #$0A
03:8DBE   8   8   STA $27           ; Set health to ten.
03:8DC0   8   8   LDA #$02
03:8DC2   8   8   STA $3D           ; Proceed to the signal wait.
03:8DC4   8   8   RTS
```

### 03:8DC5

Wait for the external scene signal.

```asm
; Source    M   X   Instruction       Interpretation
03:8DC5   8   8   LDA $1F53
03:8DC8   8   8   BNE $03:8DCB      ; Only a nonzero $1F53 leaves this wait.
03:8DCA   8   8   RTS
```

### 03:8DCB

Prepare fragment allocation.

```asm
; Source    M   X   Instruction       Interpretation
03:8DCB   8   8   LDA #$0E
03:8DCD   8   8   TRB $11
03:8DCF   8   8   STZ $1F           ; Clear the counter before step 4.
03:8DD1   8   8   LDA #$04
03:8DD3   8   8   STA $3D
03:8DD5   8   8   RTS
```

### 03:8DD6

Eight fragment attempts precede the first ambient request.

```asm
; Source    M   X   Instruction       Interpretation
03:8DD6   8   8   SEP #$20
03:8DD8   8   8   REP #$10
03:8DDA   8  16   JSL $00DA97       ; These allocations compete for the same 40 small slots.
03:8DDE   8  16   BNE $03:8E0A      ; On failure still advance the index.
03:8DE0   8  16   LDA #$01
03:8DE2   8  16   STA $0000,X
03:8DE5   8  16   LDA #$2B
03:8DE7   8  16   STA $000A,X
03:8DEA   8  16   LDA $1F
03:8DEC   8  16   CLC
03:8DED   8  16   ADC #$0B
03:8DEF   8  16   ORA #$80
03:8DF1   8  16   STA $000B,X
03:8DF4   8  16   LDA $11
03:8DF6   8  16   AND #$F1
03:8DF8   8  16   STA $0011,X
03:8DFB   8  16   REP #$20
03:8DFD  16  16   LDA $05
03:8DFF  16  16   STA $0005,X
03:8E02  16  16   LDA $08
03:8E04  16  16   STA $0008,X
03:8E07  16  16   STZ $000C,X
03:8E0A  16  16   SEP #$20
03:8E0C   8  16   LDA $1F
03:8E0E   8  16   INC A
03:8E0F   8  16   STA $1F
03:8E11   8  16   CMP #$08
03:8E13   8  16   BCC $03:8DDA      ; Repeat until eight attempts have been made.
```

### 03:8E15

Arm the airborne step.

```asm
; Source    M   X   Instruction       Interpretation
03:8E15   8  16   REP #$20
03:8E17  16  16   LDA #$0200
03:8E1A  16  16   STA $1A
03:8E1C  16  16   STA $1C
03:8E1E  16  16   LDA #$C2B0
03:8E21  16  16   STA $20
03:8E23  16  16   SEP #$30          ; Restore M8/X8 after the last allocation.
03:8E25   8   8   STZ $1F
03:8E27   8   8   LDA #$40
03:8E29   8   8   STA $1E           ; Acceleration is $40. Initial velocities are both $0200.
03:8E2B   8   8   LDA #$01
03:8E2D   8   8   JSL $08C690
03:8E31   8   8   LDA #$06
03:8E33   8   8   STA $3D           ; Write step 6 and return. Ambient emission begins next visit.
03:8E35   8   8   RTS
```

### 03:8E36

Airborne step 6 emits before moving.

```asm
; Source    M   X   Instruction       Interpretation
03:8E36   8   8   JSR $909E         ; Ambient eligibility uses the pre-motion position.
03:8E39   8   8   JSR $9047         ; A separate burst pass overwrites scratch after ambient returns.
03:8E3C   8   8   JSL $00D98D       ; Apply acceleration and then integrate.
03:8E40   8   8   JSL $08CD5E
03:8E44   8   8   LDA $2B
03:8E46   8   8   BIT #$04
03:8E48   8   8   BNE $03:8E4B      ; Only bit 2 of +$2B selects the landing path after terrain handling.
03:8E4A   8   8   RTS
```

### 03:8E4B

Land and enter the wait.

```asm
; Source    M   X   Instruction       Interpretation
03:8E4B   8   8   REP #$20
03:8E4D  16   8   STZ $1A
03:8E4F  16   8   STZ $1C
03:8E51  16   8   STZ $1E           ; Clear acceleration and the adjacent byte together after zeroing both velocities.
03:8E53  16   8   SEP #$20
03:8E55   8   8   LDA #$1E
03:8E57   8   8   JSL $08DFA9
03:8E5B   8   8   LDA #$78
03:8E5D   8   8   STA $1F           ; Arm 120 visits.
03:8E5F   8   8   LDA #$08
03:8E61   8   8   STA $3D           ; Select step 8.
03:8E63   8   8   RTS
```

### 03:8E64

Ground wait, step 8.

```asm
; Source    M   X   Instruction       Interpretation
03:8E64   8   8   JSR $909E         ; Run the emitter before counting down, including on the last visit.
03:8E67   8   8   DEC $1F
03:8E69   8   8   BEQ $03:8E6C      ; Zero selects the transition.
03:8E6B   8   8   RTS
```

### 03:8E6C

Arm the first opening shot.

```asm
; Source    M   X   Instruction       Interpretation
03:8E6C   8   8   LDA #$2D
03:8E6E   8   8   STA $3C           ; Set 45 without decrementing yet.
03:8E70   8   8   LDA #$0A
03:8E72   8   8   STA $3D           ; Select step $0A.
03:8E74   8   8   RTS
```

### 03:8E75

Opening fire, step $0A.

```asm
; Source    M   X   Instruction       Interpretation
03:8E75   8   8   JSR $909E         ; Ambient processing continues even while the heavy counter is frozen.
03:8E78   8   8   LDA $3B
03:8E7A   8   8   CMP #$01
03:8E7C   8   8   BEQ $03:8E89      ; Exactly one live heavy suppresses the decrement.
03:8E7E   8   8   DEC $3C
03:8E80   8   8   BNE $03:8E89
03:8E82   8   8   LDA #$01
03:8E84   8   8   JSR $9068         ; A zero timer requests projectile ID 1 via a different allocator.
03:8E87   8   8   BEQ $03:8E94      ; Only this second helper supplies the Z flag for successful heavy allocation.
03:8E89   8   8   LDA $0F
03:8E8B   8   8   BPL $03:8E93      ; If the fire path did not succeed, test the current end marker for a sequence restart.
03:8E8D   8   8   LDA #$01
03:8E8F   8   8   JSL $08C690
03:8E93   8   8   RTS
```

### 03:8E94

Configure an independent heavy shot.

```asm
; Source    M   X   Instruction       Interpretation
03:8E94   8   8   INC $3B           ; Count the shot and reload 45 on success only.
03:8E96   8   8   LDA #$2D
03:8E98   8   8   STA $3C
03:8E9A   8   8   REP #$30
03:8E9C  16  16   LDX $0000         ; Scratch now contains a projectile slot, replacing the ambient tick mask.
03:8E9F  16  16   LDA $05
03:8EA1  16  16   SEC
03:8EA2  16  16   SBC #$0020
03:8EA5  16  16   STA $0005,X       ; X is body X minus 32.
03:8EA8  16  16   LDA #$FD80
03:8EAB  16  16   STA $001A,X
03:8EAE  16  16   LDA $08
03:8EB0  16  16   SEC
03:8EB1  16  16   SBC #$000F
03:8EB4  16  16   STA $0008,X       ; Y is body Y minus 15.
03:8EB7  16  16   SEP #$30
03:8EB9   8   8   LDA #$02
03:8EBB   8   8   JSL $08C690
03:8EBF   8   8   LDA #$24
03:8EC1   8   8   JSL $00851E       ; Issue a control request after the successful shot.
03:8EC5   8   8   RTS
```

### 03:9047

Airborne burst rewrites all five scratch words.

```asm
; Source    M   X   Instruction       Interpretation
03:9047   8   8   PHP
03:9048   8   8   REP #$20
03:904A  16   8   LDA #$FFE1
03:904D  16   8   STA $0000         ; Both origin adjustments are -31.
03:9050  16   8   STA $0002
03:9053  16   8   LDA #$001F
03:9056  16   8   STA $0004         ; Both masks are $001F.
03:9059  16   8   STA $0006
03:905C  16   8   LDA #$0007
03:905F  16   8   STA $0008         ; Here scratch +8 is a timing mask of 7.
03:9062  16   8   JSL $08E10B       ; The burst draws before reserving a slot.
03:9066  16   8   PLP
```

### 03:9067

Return from the burst wrapper.

```asm
; Source    M   X   Instruction       Interpretation
03:9067   8   8   RTS               ; P restored to the opening caller's byte widths.
```

### 08:E10B

Independent airborne burst timing and order.

```asm
; Source    M   X   Instruction       Interpretation
08:E10B  16   8   PHP
08:E10C  16   8   SEP #$30
08:E10E   8   8   LDA $09CC
08:E111   8   8   BIT #$0F
08:E113   8   8   BNE $08:E123      ; When the low nibble is zero an extra control draw precedes the position test.
08:E115   8   8   JSL $08CB42
08:E119   8   8   AND #$01
08:E11B   8   8   TAX
08:E11C   8   8   LDA $B094,X
08:E11F   8   8   JSL $00851E
08:E123   8   8   LDA $09CC
08:E126   8   8   BIT $0008         ; Mask 7 tests the current tick independently.
08:E129   8   8   BNE $08:E165
08:E12B   8   8   REP #$20
08:E12D  16   8   JSL $08CB42       ; Draw X before any burst allocation.
08:E131  16   8   AND $0004
08:E134  16   8   STA $0004
08:E137  16   8   LDA $05
08:E139  16   8   CLC
08:E13A  16   8   ADC $0000
08:E13D  16   8   CLC
08:E13E  16   8   ADC $0004
08:E141  16   8   STA $0000
08:E144  16   8   JSL $08CB42       ; Draw Y before allocation as well.
08:E148  16   8   AND $0006
08:E14B  16   8   STA $0006
08:E14E  16   8   LDA $08
08:E150  16   8   CLC
08:E151  16   8   ADC $0002
08:E154  16   8   CLC
08:E155  16   8   ADC $0006
08:E158  16   8   STA $0002
08:E15B  16   8   LDA #$0508
08:E15E  16   8   STA $0004
08:E161  16   8   JSL $08E0BE       ; Only now pass the integer coordinates to the allocator wrapper.
08:E165  16   8   PLP
```

### 08:E166

Return to the burst wrapper.

```asm
; Source    M   X   Instruction       Interpretation
08:E166  16   8   RTL               ; PLP restored M16/X8.
```

### 08:E0BE

Small burst allocation can fail after the position draws.

```asm
; Source    M   X   Instruction       Interpretation
08:E0BE  16   8   PHP
08:E0BF  16   8   REP #$10
08:E0C1  16  16   SEP #$20
08:E0C3   8  16   JSL $00DA97       ; Use the same pool as the ambient effect.
08:E0C7   8  16   BNE $08:E0EE      ; An exhausted pool skips publishing the burst.
08:E0C9   8  16   INC $0000,X
08:E0CC   8  16   LDA #$02
08:E0CE   8  16   STA $000A,X       ; Successful burst ID is 2.
08:E0D1   8  16   LDA $0004
08:E0D4   8  16   STA $0016,X
08:E0D7   8  16   LDA $0005
08:E0DA   8  16   STA $000B,X
08:E0DD   8  16   STZ $0018,X
08:E0E0   8  16   REP #$20
08:E0E2  16  16   LDA $0000
08:E0E5  16  16   STA $0005,X
08:E0E8  16  16   LDA $0002
08:E0EB  16  16   STA $0008,X
08:E0EE  16  16   PLP
```

### 08:E0EF

Return to the burst timing path.

```asm
; Source    M   X   Instruction       Interpretation
08:E0EF  16   8   RTL               ; Caller widths restored.
```

### 03:9068

Heavy allocator wrapper saves status and requested ID.

```asm
; Source    M   X   Instruction       Interpretation
03:9068   8   8   PHP
03:9069   8   8   SEP #$20
03:906B   8   8   REP #$10
03:906D   8  16   PHA
03:906E   8  16   JSL $00DB1C       ; Use the separate $1318 projectile pool.
03:9072   8  16   BEQ $03:9079      ; Branch to initialization only when a slot was found.
03:9074   8  16   PLA
03:9075   8  16   PLP               ; Restore the caller's widths after retrieving the saved ID.
```

### 03:9076

Heavy failure return.

```asm
; Source    M   X   Instruction       Interpretation
03:9076   8   8   REP #$02          ; Force Z clear. The opening fire timer remains zero and can wrap to $FF on the next allowed decrement.
03:9078   8   8   RTS
```

### 03:9079

Heavy allocation publishes the saved ID and owner.

```asm
; Source    M   X   Instruction       Interpretation
03:9079   8  16   SEP #$20
03:907B   8  16   LDA #$01
03:907D   8  16   STA $0000,X
03:9080   8  16   PLA
03:9081   8  16   STA $000A,X       ; Use the saved requested ID.
03:9084   8  16   LDA $11
03:9086   8  16   STA $0011,X
03:9089   8  16   LDA $18
03:908B   8  16   STA $0018,X
03:908E   8  16   STZ $0001,X
03:9091   8  16   REP #$20
03:9093  16  16   TDC
03:9094  16  16   STA $0037,X       ; Link +$37 to the body.
03:9097  16  16   STX $0000         ; Publish the full slot pointer over scratch $0000.
03:909A  16  16   PLP
```

### 03:909B

Heavy success return.

```asm
; Source    M   X   Instruction       Interpretation
03:909B   8   8   SEP #$02          ; Force Z set for the caller's BEQ.
03:909D   8   8   RTS
```

### 03:B4F8

A separate four-word dispatch reaches the alternate bias wrapper.

```asm
; Source    M   X   Instruction       Interpretation
03:B4F8   8   8   LDX $0C
03:B4FA   8   8   JMP ($B4FD,X)     ; Select by +$0C, independent of Cannon Driver's +$3D.
```

### 03:B54E

Alternate call from substate 2.

```asm
; Source    M   X   Instruction       Interpretation
03:B54E   8   8   JSR $B59D         ; Call $B59D instead of $909E.
03:B551   8   8   LDA $37
03:B553   8   8   CMP #$05
03:B555   8   8   BEQ $03:B558      ; Follow the separate +$37 test.
03:B557   8   8   RTS
```

### 03:B558

Advance to substate 4.

```asm
; Source    M   X   Instruction       Interpretation
03:B558   8   8   LDA $11
03:B55A   8   8   AND #$F1
03:B55C   8   8   ORA #$0C
03:B55E   8   8   STA $11
03:B560   8   8   STA $33
03:B562   8   8   LDA #$04
03:B564   8   8   STA $0C           ; The next alternate caller also uses $B59D.
03:B566   8   8   RTS
```

### 03:B567

Alternate call from substate 4.

```asm
; Source    M   X   Instruction       Interpretation
03:B567   8   8   JSR $B59D         ; Use the alternate bias again.
03:B56A   8   8   LDA $0F
03:B56C   8   8   BMI $03:B56F      ; The subsequent sign branch comes from +$0F.
03:B56E   8   8   RTS
```

### 03:B56F

Leave the alternate wrapper states.

```asm
; Source    M   X   Instruction       Interpretation
03:B56F   8   8   LDA $3C
03:B571   8   8   JSL $08C690
03:B575   8   8   STZ $35
03:B577   8   8   LDA #$06
03:B579   8   8   STA $0C           ; Set substate 6.
03:B57B   8   8   RTS
```

### 03:B59D

Another wrapper for the same common emitter.

```asm
; Source    M   X   Instruction       Interpretation
03:B59D   8   8   PHD               ; Temporarily select direct page zero as at $909E.
03:B59E   8   8   PEA $0000
03:B5A1   8   8   PLD
03:B5A2   8   8   LDA #$03
03:B5A4   8   8   STA $00
03:B5A6   8   8   LDA #$1C
03:B5A8   8   8   STA $02
03:B5AA   8   8   STA $04
03:B5AC   8   8   LDA #$10
03:B5AE   8   8   STA $06           ; Both coordinate biases here use $10. Possible offsets are -16 through +12 in steps of four.
03:B5B0   8   8   LDA #$0C
03:B5B2   8   8   STA $08           ; This fifth word is $000C, also unused by the emitter.
03:B5B4   8   8   STZ $01
03:B5B6   8   8   STZ $03
03:B5B8   8   8   STZ $05
03:B5BA   8   8   STZ $07
03:B5BC   8   8   STZ $09
03:B5BE   8   8   PLD
03:B5BF   8   8   JSL $03B5C4       ; Restore the current owner before the same full long call.
03:B5C3   8   8   RTS
```

### 80:D008

Normal small-object update.

```asm
; Source    M   X   Instruction       Interpretation
80:D008   8   8   REP #$20
80:D00A  16   8   LDA #$1818
80:D00D  16   8   TCD               ; Each record becomes D. The scheduler forces byte widths.
80:D00E  16   8   SEP #$30
80:D010   8   8   LDA $00
80:D012   8   8   BEQ $80:D01F
80:D014   8   8   LDA #$80
80:D016   8   8   TRB $0E
80:D018   8   8   LDA $0A
80:D01A   8   8   ASL A
80:D01B   8   8   TAX
80:D01C   8   8   JSR ($F653,X)     ; ID $10 selects $F653 + $20.
80:D01F   8   8   REP #$21
80:D021  16   8   TDC
80:D022  16   8   ADC #$0020
80:D025  16   8   CMP #$1D18        ; Stop before $1D18.
80:D028  16   8   BCC $80:D00D
80:D02A  16   8   SEP #$30
80:D02C   8   8   RTS
```

### 80:D02D

Restricted small-object update.

```asm
; Source    M   X   Instruction       Interpretation
80:D02D   8   8   REP #$20
80:D02F  16   8   LDA #$1818
80:D032  16   8   TCD
80:D033  16   8   SEP #$30
80:D035   8   8   LDA $00
80:D037   8   8   BEQ $80:D050
80:D039   8   8   BPL $80:D048      ; Positive activity, including the ambient value 1, bypasses logic.
80:D03B   8   8   LDA #$80
80:D03D   8   8   TRB $0E
80:D03F   8   8   LDA $0A
80:D041   8   8   ASL A
80:D042   8   8   TAX
80:D043   8   8   JSR ($F653,X)     ; Negative activity can still use the same word table.
80:D046   8   8   BRA $80:D050
```

### 80:D048

Restricted visibility and record advance.

```asm
; Source    M   X   Instruction       Interpretation
80:D048   8   8   LDA $0E
80:D04A   8   8   BPL $80:D050      ; If the prior submission bit was clear, skip this request too.
80:D04C   8   8   JSL $00D859
80:D050   8   8   REP #$21
80:D052  16   8   TDC
80:D053  16   8   ADC #$0020        ; Advance by $20.
80:D056  16   8   CMP #$1D18
80:D059  16   8   BCC $80:D032
80:D05B  16   8   SEP #$30
80:D05D   8   8   RTS
```

### 80:F72B

Bridge for small-object ID $10.

```asm
; Source    M   X   Instruction       Interpretation
80:F72B   8   8   JSL $03EAC3       ; Call bank $03 with D now pointing to the small object.
80:F72F   8   8   RTS               ; Return to the pool loop.
```

### 03:EAC3

First consumer visit takes ownership of the subtype.

```asm
; Source    M   X   Instruction       Interpretation
03:EAC3   8   8   LDA $01
03:EAC5   8   8   BNE $03:EB03      ; With +$01 nonzero, dispatch by +$02 instead.
03:EAC7   8   8   INC $01
03:EAC9   8   8   LDA $0B
03:EACB   8   8   STZ $0B           ; Clear subtype after loading it.
03:EACD   8   8   ASL A
03:EACE   8   8   ASL A
03:EACF   8   8   TAY               ; Four-byte descriptor index $14 times four is $50, locating $06:E83F under normal DBR $06.
03:EAD0   8   8   LDA $E7EF,Y
03:EAD3   8   8   TAX
03:EAD4   8   8   LDA #$02
03:EAD6   8   8   STA $7F82FE
03:EADA   8   8   LDA $7F8200,X
03:EADE   8   8   STA $18
03:EAE0   8   8   LDA $11
03:EAE2   8   8   BIT #$0E
03:EAE4   8   8   BNE $03:EAF2      ; The published $34 flags bypass the optional merge.
03:EAE6   8   8   AND #$70
03:EAE8   8   8   STA $11
03:EAEA   8   8   LDA $7F8300,X
03:EAEE   8   8   AND #$0F
03:EAF0   8   8   TSB $11
03:EAF2   8   8   LDA $E7F2,Y
03:EAF5   8   8   STA $12
03:EAF7   8   8   LDA $E7F0,Y
03:EAFA   8   8   STA $16
03:EAFC   8   8   LDA $E7F1,Y
03:EAFF   8   8   JML $08C690       ; Tail initialization returns through the long bridge without motion or submission.
```

### 03:EB03

Subsequent visits use the update-state table.

```asm
; Source    M   X   Instruction       Interpretation
03:EB03   8   8   LDX $02
03:EB05   8   8   JMP ($EB08,X)     ; Raw byte offset $10 selects the ninth word in program bank $03.
```

### 03:EBC3

Retire on the prior end marker.

```asm
; Source    M   X   Instruction       Interpretation
03:EBC3   8   8   LDA $0F
03:EBC5   8   8   BPL $03:EBCB      ; If clear, update once more.
03:EBC7   8   8   JML $00DB5C       ; Release on the visit after the marker appeared.
```

### 03:EBCB

Active upward update.

```asm
; Source    M   X   Instruction       Interpretation
03:EBCB   8   8   JSL $08C673       ; Advance, then move even if that advance produces the end marker.
03:EBCF   8   8   JSL $00D9AF       ; Add zero to X and subtract $0180 from Y with fractional carry.
03:EBD3   8   8   JML $00D859       ; Request submission. There is no independent offscreen deletion test in this state.
```

### 00:DB5C

Clear a small-object header.

```asm
; Source    M   X   Instruction       Interpretation
00:DB5C   8   8   REP #$20
00:DB5E  16   8   STZ $00           ; Clear only words +$00, +$02 and +$0E. The fractions at +$04 and +$07 survive.
00:DB60  16   8   STZ $02
00:DB62  16   8   STZ $0E
00:DB64  16   8   SEP #$20
00:DB66   8   8   RTL
```

### 00:D9AF

Position integrator on the upward path.

```asm
; Source    M   X   Instruction       Interpretation
00:D9AF   8   8   PHP
00:D9B0   8   8   REP #$21
00:D9B2  16   8   LDA $04
00:D9B4  16   8   ADC $1A           ; Add horizontal speed to the fractional byte and low integer byte.
00:D9B6  16   8   STA $04
00:D9B8  16   8   SEP #$20
00:D9BA   8   8   LDA #$00
00:D9BC   8   8   BIT $1B
00:D9BE   8   8   BPL $00:D9C1
00:D9C0   8   8   DEC A
00:D9C1   8   8   ADC $06           ; Propagate signed carry to the high integer byte.
00:D9C3   8   8   STA $06
00:D9C5   8   8   REP #$20
00:D9C7  16   8   SEC
00:D9C8  16   8   LDA $07
00:D9CA  16   8   SBC $1C           ; Subtract upward velocity from the Y pair.
00:D9CC  16   8   STA $07
00:D9CE  16   8   SEP #$20
00:D9D0   8   8   STZ $0000         ; Prepare scratch for sign extension without changing carry.
00:D9D3   8   8   BIT $1D
00:D9D5   8   8   BPL $00:D9DA
00:D9D7   8   8   DEC $0000
00:D9DA   8   8   LDA $09
00:D9DC   8   8   SBC $0000         ; Propagate the borrow to Y's high byte.
00:D9DF   8   8   STA $09
00:D9E1   8   8   PLP               ; Restore the caller's status.
```

### 00:D9E2

Return to the upward update.

```asm
; Source    M   X   Instruction       Interpretation
00:D9E2   8   8   RTL               ; Byte widths restored.
```

### 00:D859

Camera-relative visibility gate.

```asm
; Source    M   X   Instruction       Interpretation
00:D859   8   8   REP #$20
00:D85B  16   8   SEC
00:D85C  16   8   LDA $05
00:D85E  16   8   SBC $1E5D
00:D861  16   8   CLC
00:D862  16   8   ADC #$0020
00:D865  16   8   CMP #$0140        ; Unsigned test admits relative X from -32 through 287.
00:D868  16   8   BCS $00:D879
00:D86A  16   8   SEC
00:D86B  16   8   LDA $08
00:D86D  16   8   SBC $1E60
00:D870  16   8   CLC
00:D871  16   8   ADC #$0010
00:D874  16   8   CMP #$0100        ; Relative Y must be -16 through 239.
00:D877  16   8   BCC $00:D87E
00:D879  16   8   SEP #$20
00:D87B   8   8   STZ $0E           ; On rejection clear the submission byte, leaving activity intact.
00:D87D   8   8   RTL
```

### 00:D87E

Accepted submission.

```asm
; Source    M   X   Instruction       Interpretation
00:D87E  16   8   SEP #$20
00:D880   8   8   LDA #$81
00:D882   8   8   STA $0E           ; Mark the object with $81.
00:D884   8   8   SEP #$30
00:D886   8   8   LDX $12
00:D888   8   8   BPL $00:D88C
00:D88A   8   8   LDX #$0A
00:D88C   8   8   JMP ($D88F,X)     ; Dispatch according to +$12 after normalizing a negative index.
```

## Sources

- `docs/parity/native-code/x2/x2-actor-cannon-driver.md`
- `docs/enemies/native/cannon-driver-validation.md`
- `XSharp.Enemies.X2/X2ActorDispatcher.cs`
- `XSharp/Engine/RNG.cs`
- `XSharp.Enemies.X2/Enemies/Functional/CannonDriver.cs`
- `XSharp.Enemies.X2/Enemies/Functional/CannonDriverIntroMotion.cs`
- `XSharp.Enemies.X2/Enemies/Functional/CannonDriverEffects.cs`
- `XSharp.Enemies.X2/Enemies/Functional/CannonDriverAmbient.cs`
- `XSharp.Enemies.X2/Enemies/Functional/CannonDriverAmbientMotion.cs`
- `XSharp.Tests/CannonDriverIntroCaptureTests.cs`
- `docs/enemies/native/captures/cannon-driver-intro-actors.csv`
- `docs/enemies/native/captures/cannon-driver-intro-events.csv`
- `docs/enemies/native/captures/cannon-driver-ambient.csv`

## Open questions

- Static decoding and read-only comparisons of existing captures. No new game run or test execution. These successful requests do not measure the full-pool branch or XSharp's extra entity-capacity check.
- Each lifetime's starting fractional bytes were read from the capture. The first use of each of 19 distinct slots and any intervening use by unrelated effects cannot be reconstructed from these rows alone.
- The low-bit masks make the global generator's returned high byte irrelevant here. The schedule of other actors' draws and placement activation in a full stage remain independent questions. No purpose is established for the unused fifth scratch word.
