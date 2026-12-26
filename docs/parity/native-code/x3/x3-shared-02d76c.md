# X3 — Unsigned vertical acceleration and the shared two-axis position update

X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. All three direct long calls to $02:D76C pass an actor record in D with byte A and indexes. The service first subtracts unsigned +$1E from the upward-positive velocity word. It then adds signed X speed and subtracts the new signed Y speed from two 24-bit positions. Its saved status supplies the return flags, so the callers inspect stored speed or contact flags. Caterkiller probes before moving. The two ID $15 sequences probe afterward and differ in how they handle simultaneous floor and wall contact. A dive from rest with uninterrupted wall support crosses the limit after 77 moving updates and 15015 subpixels.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor | +$01 | 1 | Main byte displacement. ID $15 uses 2 and $0C for its two action directories. | `07:BC3A`, `07:BDDB`, `07:BE4A` |
| Actor | +$02 | 1 | Secondary selector. Caterkiller offset 4 dives. ID $15 mode 2 needs offset 2 for its nested jump. | `07:A317`, `07:A392`, `07:BE0A`, `07:BF6D` |
| Actor $15 | +$03 | 1 | Nested jump phase. Offsets 0, 2 and 4 select launch, flight and landing. | `07:BE63`, `07:BE70`, `07:BEBC` |
| Actor | +$04 | 3 | X as fraction then two integer bytes. Add signed +$1A with sign extension and carry. | `02:D791`, `02:D795`, `02:D7A0`, `02:D7A2` |
| Actor | +$07 | 3 | Y as fraction then two integer bytes. Subtract signed +$1C with sign extension and borrow. | `02:D7A7`, `02:D7AB`, `02:D7BB`, `02:D7BE` |
| Actor | +$0A | 1 | Family-local actor ID. Table stride two. | `00:DD20`, `00:DD24` |
| Actor | +$1A | 2 | Signed horizontal subpixels per update, unchanged by the acceleration prologue. | `02:D793`, `07:BE90`, `07:BEC6`, `07:BFAB` |
| Actor | +$1C | 2 | Upward-positive signed velocity in 1/256 pixel units. Decrement before integration. No clamp in the service. | `02:D775`, `02:D77B`, `02:D7A9`, `07:A3EA`, `07:BE95` |
| Actor | +$1E | 1 | Unsigned vertical acceleration for $D76C. Five for Caterkiller and 64 on the two ID $15 setup paths. | `02:D770`, `02:D772`, `07:A38A`, `07:BEA6`, `07:BF66` |
| Actor | +$1F | 1 | Excluded from the $D76C word load by masking. Caterkiller uses it for its tread. The signed variant uses it as X acceleration. | `02:D772`, `02:D7DC`, `07:A38E`, `07:A3E6` |
| Actor | +$20 | 2 | Near collision descriptor in DB. A zero pointer bypasses refresh. | `07:A2EF`, `07:BE9A`, `04:C0FB` |
| Actor | +$22 | 4 | Previous integer X then Y, captured in the ordinary actor pass. | `00:DD14`, `00:DD18`, `04:C1EA`, `04:C128` |
| Actor | +$2B | 1 | Bits 0 and 1 for side contact, 2 for floor and 3 for ceiling. Ground takes priority only in the first ID $15 path. | `07:A3D9`, `07:A41F`, `07:BEB2`, `07:BEC2`, `07:BF8F`, `07:BFA7` |
| Actor $15 | +$2F | 1 | A nonzero value suppresses additional floor reach. | `07:BF83`, `04:C188`, `04:C18C` |
| Caterkiller | +$37 | 1 | Latch distinguishing recovery from the initial windup. | `07:A2C3`, `07:A3F7`, `07:A405`, `07:A434` |
| Caterkiller | +$38 | 1 | Two 40-update holds on the dive path, with different expiry behavior. | `07:A386`, `07:A3D1`, `07:A3FB`, `07:A401` |
| Caterkiller | +$3B | 2 | Saved cruise speed restored before sign reversal. | `07:A37E`, `07:A40B`, `07:A40D` |
| Actor $15 | +$3A | 1 | Landing countdown 30 and subsequent motion countdown 60. | `07:BFA3`, `07:BFB8`, `07:BFEF`, `07:BFFC` |
| Actor $15 | +$3C | 1 | Mode-$0C selector. Offset 6 accesses the secondary sequence. | `07:BEE2`, `07:BEFF`, `07:BF17` |
| Actor $15 | +$3D | 1 | Seven two-byte entries. Offset 4 integrates with the stored acceleration. | `07:BF37`, `07:BF73`, `07:BF99` |
| DB scratch | $0000 | 1 | Sign extension of the new Y velocity, zero or $FF. Absolute addressing leaves the active actor byte intact. | `02:D7AF`, `02:D7B6`, `02:D7BB` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:A2AB` | `B7 A2` | `07` | `07:A2B7` | `07:A2A7` | Offset $00. Establish the initial descending speed and collision record. |
| `07:A2AD` | `13 A3` | `07` | `07:A313` | `07:A2A7` | Offset $02. Select one of five actions. |
| `07:A2AF` | `4E A4` | `07` | `07:A44E` | `07:A2A7` | Offset $04. Retirement action is separate from the movement table. |
| `07:A2B1` | `FB A2` | `07` | `07:A2FB` | `07:A2A7` | Offset $06. Alternate main state checks a sign and timer. |
| `07:A2B3` | `08 A3` | `07` | `07:A308` | `07:A2A7` | Offset $08. Rejoin mode 2. |
| `07:A2B5` | `0E A3` | `07` | `07:A30E` | `07:A2A7` | Offset $0A. Delegate main mode $0A. |
| `07:A350` | `5A A3` | `07` | `07:A35A` | `07:A319` | Offset $00. Wait before normal descent. |
| `07:A352` | `C3 A3` | `07` | `07:A3C3` | `07:A319` | Offset $02. Volley countdown. |
| `07:A354` | `CF A3` | `07` | `07:A3CF` | `07:A319` | Offset $04. Dive checks terrain before applying the unsigned acceleration. |
| `07:A356` | `15 A4` | `07` | `07:A415` | `07:A319` | Offset $06. Ascent is unaccelerated. |
| `07:A358` | `41 A4` | `07` | `07:A441` | `07:A319` | Offset $08. Held reaction action. |
| `07:BC40` | `5C BC` | `07` | `07:BC5C` | `07:BC3C` | Offset $00. Initialization uses a separate table. |
| `07:BC42` | `02 BE` | `07` | `07:BE02` | `07:BC3C` | Offset $02. Main mode 2 selects the action before processing the hit result. |
| `07:BC44` | `4E BC` | `07` | `07:BC4E` | `07:BC3C` | Offset $04. Mode 4 switches to the second family of actions. |
| `07:BC46` | `57 BC` | `07` | `07:BC57` | `07:BC3C` | Offset $06. Modes 6, 8 and $0A alias this path. |
| `07:BC48` | `57 BC` | `07` | `07:BC57` | `07:BC3C` | Offset $08. Modes 6, 8 and $0A alias this path. |
| `07:BC4A` | `57 BC` | `07` | `07:BC57` | `07:BC3C` | Offset $0A. Modes 6, 8 and $0A alias this path. |
| `07:BC4C` | `E2 BE` | `07` | `07:BEE2` | `07:BC3C` | Offset $0C. Mode $0C dispatch uses +$3C independently of +$02. |
| `07:BC61` | `67 BC` | `07` | `07:BC67` | `07:BC5E` | Offset $00. Initial stage check. |
| `07:BC63` | `9F BC` | `07` | `07:BC9F` | `07:BC5E` | Offset $02. Establish position, collision and acceleration before the entrance sequence. |
| `07:BC65` | `0D BD` | `07` | `07:BD0D` | `07:BC5E` | Offset $04. Dispatch an entrance sequence separate from the two accelerating paths. |
| `07:BD17` | `27 BD` | `07` | `07:BD27` | `07:BD0F` | Offset $00. Seed a constant entrance velocity. |
| `07:BD19` | `35 BD` | `07` | `07:BD35` | `07:BD0F` | Offset $02. Entrance uses the direct integrator despite the nonzero +$1E. |
| `07:BD1B` | `60 BD` | `07` | `07:BD60` | `07:BD0F` | Offset $04. Alternate entrance phase 4. |
| `07:BD1D` | `73 BD` | `07` | `07:BD73` | `07:BD0F` | Offset $06. Alternate phase 6. |
| `07:BD1F` | `8A BD` | `07` | `07:BD8A` | `07:BD0F` | Offset $08. First timed entrance hold. |
| `07:BD21` | `9D BD` | `07` | `07:BD9D` | `07:BD0F` | Offset $0A. Second entrance hold. |
| `07:BD23` | `AC BD` | `07` | `07:BDAC` | `07:BD0F` | Offset $0C. Wait for animation bit 6. |
| `07:BD25` | `BD BD` | `07` | `07:BDBD` | `07:BD0F` | Offset $0E. Increase the low seven health bits on timer expiry. |
| `07:BE5E` | `62 BE` | `07` | `07:BE62` | `07:BE0C` | Offset $00. Inactive mode-2 action. |
| `07:BE60` | `63 BE` | `07` | `07:BE63` | `07:BE0C` | Offset $02. Dispatch the three jump phases. |
| `07:BE68` | `6E BE` | `07` | `07:BE6E` | `07:BE65` | Offset $00. Launch seeds both speeds then immediately falls through to the first update. |
| `07:BE6A` | `A4 BE` | `07` | `07:BEA4` | `07:BE65` | Offset $02. First ID $15 caller refreshes acceleration every visit. |
| `07:BE6C` | `CF BE` | `07` | `07:BECF` | `07:BE65` | Offset $04. Wait for the landing animation. |
| `07:BEE8` | `F0 BE` | `07` | `07:BEF0` | `07:BEE4` | Offset $00. First mode-$0C action. |
| `07:BEEA` | `08 BF` | `07` | `07:BF08` | `07:BEE4` | Offset $02. Second action checks a signed flag. |
| `07:BEEC` | `19 BF` | `07` | `07:BF19` | `07:BEE4` | Offset $04. Compare stage ID with $0C. |
| `07:BEEE` | `37 BF` | `07` | `07:BF37` | `07:BEE4` | Offset $06. Additional seven-word state table. |
| `07:BF3C` | `4A BF` | `07` | `07:BF4A` | `07:BF39` | Offset $00. Initialize the second sequence, then fall through to the gate. |
| `07:BF3E` | `6D BF` | `07` | `07:BF6D` | `07:BF39` | Offset $02. Gate motion on the low selector. |
| `07:BF40` | `81 BF` | `07` | `07:BF81` | `07:BF39` | Offset $04. Second ID $15 caller uses the stored acceleration. |
| `07:BF42` | `B8 BF` | `07` | `07:BFB8` | `07:BF39` | Offset $06. Decrement the 30-update landing timer. |
| `07:BF44` | `CD BF` | `07` | `07:BFCD` | `07:BF39` | Offset $08. Wait for animation completion then prepare constant motion. |
| `07:BF46` | `FC BF` | `07` | `07:BFFC` | `07:BF39` | Offset $0A. Constant motion deliberately skips acceleration. |
| `07:BF48` | `17 C0` | `07` | `07:C017` | `07:BF39` | Offset $0C. Final nested action tests the sign again. |
| `00:FA45` | `3E FB` | `00` | `00:FB3E` | `00:DD24` | Actor ID $0B uses offset $16 in $FA2F. |
| `00:FA59` | `70 FB` | `00` | `00:FB70` | `00:DD24` | Actor ID $15 uses offset $2A in $FA2F. |
| `00:DCCD` | `10 DD` | `00` | `00:DD10` | `00:DCCC` | Snapshot and dispatch. |
| `00:FB3F` | `A3 A2 07` | encoded | `07:A2A3` | `00:FB3E` | Enter Caterkiller logic in bank $07. |
| `00:FB71` | `3A BC 07` | encoded | `07:BC3A` | `00:FB70` | Enter the second controller in bank $07. |
| `04:C10F` | `E5 C1` | `04` | `04:C1E5` | `04:C10E` | Process horizontal displacement first. |
| `04:C112` | `26 C1` | `04` | `04:C126` | `04:C111` | Then inspect vertical displacement. |
| `04:C1AC` | `F7 C4` | `04` | `04:C4F7` | `04:C1AB` | Test terrain. |
| `07:A367` | `8E D7 02` | encoded | `02:D78E` | `07:A366` | Use unaccelerated movement. |
| `07:A36D` | `B8 DA 02` | encoded | `02:DAB8` | `07:A36C` | Test integer Y in the relative interval [-64,64). |
| `07:A375` | `99 DA 02` | encoded | `02:DA99` | `07:A374` | Test integer X in [-48,48). |
| `07:A3B1` | `F7 C0 04` | encoded | `04:C0F7` | `07:A3B0` | Check the current position. |
| `07:A3BB` | `94 A4` | `07` | `07:A494` | `07:A3BA` | Probe the wall farther down. |
| `07:A3C0` | `D4 A4` | `07` | `07:A4D4` | `07:A3BF` | Otherwise reverse. |
| `07:A3CA` | `D4 A4` | `07` | `07:A4D4` | `07:A3C9` | Start ascent when zero. |
| `07:A3D4` | `F7 C0 04` | encoded | `04:C0F7` | `07:A3D3` | Test the current position first. |
| `07:A3DE` | `94 A4` | `07` | `07:A494` | `07:A3DD` | Check support ahead. |
| `07:A3E3` | `6C D7 02` | encoded | `02:D76C` | `07:A3E2` | Apply acceleration five, then integrate both axes. |
| `07:A410` | `D4 A4` | `07` | `07:A4D4` | `07:A40F` | Reverse it for ascent without moving on the expiry visit. |
| `07:A416` | `8E D7 02` | encoded | `02:D78E` | `07:A415` | Move at the restored reversed speed. |
| `07:A41A` | `F7 C0 04` | encoded | `04:C0F7` | `07:A419` | Probe after motion. |
| `07:A424` | `89 A4` | `07` | `07:A489` | `07:A423` | Otherwise test support 32 pixels above. |
| `07:A4BA` | `F7 C0 04` | encoded | `04:C0F7` | `07:A4B9` | Run the same collision helper with word A here. |
| `07:BC68` | `CF D8 04` | encoded | `04:D8CF` | `07:BC67` | Compare the stage to $0C. |
| `07:BC73` | `15 BF` | `07` | `07:BF15` | `07:BC72` | Otherwise select the termination sequence. |
| `07:BC90` | `CF D8 04` | encoded | `04:D8CF` | `07:BC8F` | Repeat the stage check. |
| `07:BD36` | `8E D7 02` | encoded | `02:D78E` | `07:BD35` | Skip the acceleration prologue. |
| `07:BD3A` | `F7 C0 04` | encoded | `04:C0F7` | `07:BD39` | Probe after movement. |
| `07:BE03` | `D5 D8 04` | encoded | `04:D8D5` | `07:BE02` | Test player health. |
| `07:BEA9` | `6C D7 02` | encoded | `02:D76C` | `07:BEA8` | Update velocity before movement. With no interruptions, upward speed runs $01E1 on step 1, $0021 on 8 and $FFE1 on 9. |
| `07:BEAD` | `F7 C0 04` | encoded | `04:C0F7` | `07:BEAC` | Probe after the new position is stored. |
| `07:BF1A` | `CF D8 04` | encoded | `04:D8CF` | `07:BF19` | Compare stage ID with $0C. |
| `07:BF86` | `6C D7 02` | encoded | `02:D76C` | `07:BF85` | Apply the stored decrement. From zero and $40 the first displacement is 64 subpixels downward. |
| `07:BF8A` | `F7 C0 04` | encoded | `04:C0F7` | `07:BF89` | Check the new position. |
| `07:C00B` | `8E D7 02` | encoded | `02:D78E` | `07:C00A` | Move with unchanged speed even on timer expiry. |
| `07:C01C` | `19 BF` | `07` | `07:BF19` | `07:C01B` | A negative value rejoins stage cleanup. |
| `07:C023` | `8E D7 02` | encoded | `02:D78E` | `07:C022` | Apply both existing speeds directly. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 02:D76C

Subtract an unsigned byte from upward velocity before movement.

```asm
; Source    M   X   Instruction       Interpretation
02:D76C   8   8   PHP               ; Save caller status, including widths and carry.
02:D76D   8   8   REP #$20          ; Widen A only.
02:D76F  16   8   SEC               ; Ignore the incoming carry for subtraction.
02:D770  16   8   LDA $1E           ; Read +$1E and its neighbor as a word.
02:D772  16   8   AND #$00FF        ; Keep only the unsigned low byte. +$1F has no effect.
02:D775  16   8   SBC $1C           ; Compute acceleration minus old Y speed.
02:D777  16   8   EOR #$FFFF        ; Complement the word.
02:D77A  16   8   INC A             ; Increment to obtain old speed minus acceleration modulo 65536.
02:D77B  16   8   STA $1C           ; Store the new speed before using it.
02:D77D  16   8   BRA $02:D78F      ; Enter the common integrator after its status push.
```

### 02:D77F

Neighboring variant adds the unsigned byte to Y speed.

```asm
; Source    M   X   Instruction       Interpretation
02:D77F   8   8   PHP
02:D780   8   8   REP #$20
02:D782  16   8   CLC               ; Clear carry explicitly.
02:D783  16   8   LDA $1E
02:D785  16   8   AND #$00FF        ; Zero-extend the byte.
02:D788  16   8   ADC $1C           ; Add to the original speed.
02:D78A  16   8   STA $1C
02:D78C  16   8   BRA $02:D78F      ; Share the position update with one saved status.
```

### 02:D78E

Direct movement entry leaves both velocities unchanged.

```asm
; Source    M   X   Instruction       Interpretation
02:D78E   8   8   PHP               ; Save status here only when no acceleration prologue already did so.
```

### 02:D78F

Integrate X from the fraction through the integer high byte.

```asm
; Source    M   X   Instruction       Interpretation
02:D78F  16   8   REP #$21          ; Enter with M16 from $D77D or M8 from the direct entry. Force M16 and clear carry.
02:D791  16   8   LDA $04           ; Read the X fraction and low integer byte.
02:D793  16   8   ADC $1A           ; Add the signed velocity word modulo 65536.
02:D795  16   8   STA $04           ; Store the low two position bytes.
02:D797  16   8   SEP #$20          ; Narrow A without altering carry.
02:D799   8   8   LDA #$00
02:D79B   8   8   BIT $1B           ; The velocity high byte supplies N while retaining the addition carry.
02:D79D   8   8   BPL $02:D7A0      ; Nonnegative X displacement uses extension zero.
02:D79F   8   8   DEC A             ; Negative X displacement uses $FF.
02:D7A0   8   8   ADC $06           ; Add the extension and carry to the high position byte.
02:D7A2   8   8   STA $06           ; X wraps at 24 bits.
```

### 02:D7A4

Subtract the new Y displacement with borrow propagation.

```asm
; Source    M   X   Instruction       Interpretation
02:D7A4   8   8   REP #$20
02:D7A6  16   8   SEC               ; Start a fresh subtraction.
02:D7A7  16   8   LDA $07
02:D7A9  16   8   SBC $1C           ; Subtract speed from the fraction and low integer byte.
02:D7AB  16   8   STA $07           ; Store both bytes before changing width.
02:D7AD  16   8   SEP #$20
02:D7AF   8   8   STZ $0000         ; Zero absolute scratch in DB, independent of actor D.
02:D7B2   8   8   BIT $1D           ; Derive N from the Y speed high byte.
02:D7B4   8   8   BPL $02:D7B9      ; Positive or zero speed leaves the extension at zero.
02:D7B6   8   8   DEC $0000         ; Negative speed selects $FF, preserving carry.
02:D7B9   8   8   LDA $09
02:D7BB   8   8   SBC $0000         ; Subtract the extension plus any borrow from the position high byte.
02:D7BE   8   8   STA $09           ; The accumulator low byte now holds +$09. The hidden high byte retains +$08.
02:D7C0   8   8   PLP               ; Restore the original P, including carry. D, DB, X and Y are untouched.
```

### 02:D7C1

Return from all shared variants.

```asm
; Source    M   X   Instruction       Interpretation
02:D7C1   8   8   RTL               ; RTL consumes the saved program bank. The three callers resume with byte widths.
```

### 02:D7C2

The signed two-axis variant differs from $D76C on both axes.

```asm
; Source    M   X   Instruction       Interpretation
02:D7C2   8   8   PHP
02:D7C3   8   8   REP #$20
02:D7C5  16   8   SEC
02:D7C6  16   8   LDA $1E
02:D7C8  16   8   AND #$00FF
02:D7CB  16   8   BIT #$0080        ; Test bit 7 of the vertical byte.
02:D7CE  16   8   BEQ $02:D7D3
02:D7D0  16   8   ORA #$FF00        ; Sign-extend values $80 through $FF.
02:D7D3  16   8   SBC $1C
02:D7D5  16   8   EOR #$FFFF
02:D7D8  16   8   INC A
02:D7D9  16   8   STA $1C           ; Subtract the signed byte from Y speed.
02:D7DB  16   8   SEC
02:D7DC  16   8   LDA $1F           ; Read the horizontal byte.
02:D7DE  16   8   AND #$00FF
02:D7E1  16   8   BIT #$0080        ; Check its sign independently.
02:D7E4  16   8   BEQ $02:D7E9
02:D7E6  16   8   ORA #$FF00
02:D7E9  16   8   SBC $1A
02:D7EB  16   8   EOR #$FFFF
02:D7EE  16   8   INC A
02:D7EF  16   8   STA $1A           ; Subtract that signed byte from X speed.
02:D7F1  16   8   BRA $02:D78F      ; Join the same position update.
```

### 02:D6F8

Two-axis unsigned variant subtracts both bytes.

```asm
; Source    M   X   Instruction       Interpretation
02:D6F8   8   8   PHP
02:D6F9   8   8   REP #$20
02:D6FB  16   8   SEC
02:D6FC  16   8   LDA $1E
02:D6FE  16   8   AND #$00FF        ; Zero-extend vertical acceleration.
02:D701  16   8   SBC $1C
02:D703  16   8   EOR #$FFFF
02:D706  16   8   INC A
02:D707  16   8   STA $1C           ; Store old Y speed minus +$1E.
02:D709  16   8   SEC
02:D70A  16   8   LDA $1F
02:D70C  16   8   AND #$00FF        ; Zero-extend the horizontal byte.
02:D70F  16   8   SBC $1A
02:D711  16   8   EOR #$FFFF
02:D714  16   8   INC A
02:D715  16   8   STA $1A           ; Store old X speed minus +$1F.
02:D717  16   8   BRA $02:D78F      ; Integrate both axes.
```

### 02:D719

Unsigned minus Y and plus X variant.

```asm
; Source    M   X   Instruction       Interpretation
02:D719   8   8   PHP
02:D71A   8   8   REP #$20
02:D71C  16   8   SEC
02:D71D  16   8   LDA $1E
02:D71F  16   8   AND #$00FF
02:D722  16   8   SBC $1C
02:D724  16   8   EOR #$FFFF
02:D727  16   8   INC A
02:D728  16   8   STA $1C           ; Same Y calculation as $D76C.
02:D72A  16   8   CLC               ; Start a separate addition.
02:D72B  16   8   LDA $1F
02:D72D  16   8   AND #$00FF
02:D730  16   8   ADC $1A
02:D732  16   8   STA $1A           ; Update X speed as well.
02:D734  16   8   BRA $02:D78F
```

### 02:D736

Unsigned plus Y and minus X variant.

```asm
; Source    M   X   Instruction       Interpretation
02:D736   8   8   PHP
02:D737   8   8   REP #$20
02:D739  16   8   CLC
02:D73A  16   8   LDA $1E
02:D73C  16   8   AND #$00FF
02:D73F  16   8   ADC $1C
02:D741  16   8   STA $1C           ; Store increased Y speed.
02:D743  16   8   SEC
02:D744  16   8   LDA $1F
02:D746  16   8   AND #$00FF
02:D749  16   8   SBC $1A
02:D74B  16   8   EOR #$FFFF
02:D74E  16   8   INC A
02:D74F  16   8   STA $1A           ; Store decreased X speed.
02:D751  16   8   BRA $02:D78F
```

### 02:D753

Unsigned addition on both axes.

```asm
; Source    M   X   Instruction       Interpretation
02:D753   8   8   PHP
02:D754   8   8   REP #$20
02:D756  16   8   CLC
02:D757  16   8   LDA $1E
02:D759  16   8   AND #$00FF
02:D75C  16   8   ADC $1C
02:D75E  16   8   STA $1C           ; Increase Y speed.
02:D760  16   8   CLC
02:D761  16   8   LDA $1F
02:D763  16   8   AND #$00FF
02:D766  16   8   ADC $1A
02:D768  16   8   STA $1A           ; Increase X speed.
02:D76A  16   8   BRA $02:D78F      ; Jump over the $D76C prologue.
```

### 00:DCC0

Establish actor direct pages and byte registers.

```asm
; Source    M   X   Instruction       Interpretation
00:DCC0   8   8   REP #$20
00:DCC2  16   8   LDA #$0D18        ; First of fifteen $40-byte records.
00:DCC5  16   8   TCD               ; Install D.
00:DCC6  16   8   SEP #$30          ; Force byte widths.
00:DCC8   8   8   LDA $00
00:DCCA   8   8   BEQ $00:DCCF      ; Skip inactive slots.
00:DCCC   8   8   JSR $DD10         ; Snapshot and dispatch.
00:DCCF   8   8   LDA $1F27
00:DCD2   8   8   BNE $00:DCFD
00:DCD4   8   8   REP #$21
00:DCD6  16   8   TDC
00:DCD7  16   8   ADC #$0040        ; Advance one record.
00:DCDA  16   8   CMP #$10D8
00:DCDD  16   8   BCC $00:DCC5      ; Stop at $10D8.
00:DCDF  16   8   SEP #$30
00:DCE1   8   8   RTS
```

### 00:DD10

Preserve integer coordinates before the ordinary actor pass.

```asm
; Source    M   X   Instruction       Interpretation
00:DD10   8   8   REP #$20
00:DD12  16   8   LDA $05
00:DD14  16   8   STA $22           ; Save X for later terrain checks.
00:DD16  16   8   LDA $08
00:DD18  16   8   STA $24           ; Save Y.
00:DD1A  16   8   SEP #$20
00:DD1C   8   8   LDA #$80
00:DD1E   8   8   TRB $0E           ; Clear only submission bit 7.
00:DD20   8   8   LDA $0A           ; Load the family-local actor ID.
00:DD22   8   8   ASL A
00:DD23   8   8   TAX
00:DD24   8   8   JMP ($FA2F,X)     ; Double the ID and fetch a word in program bank $00. The $80 mirror maps the same ROM bytes.
```

### 00:FB3E

Actor $0B bridge.

```asm
; Source    M   X   Instruction       Interpretation
00:FB3E   8   8   JSL $07A2A3       ; Enter Caterkiller logic in bank $07.
00:FB42   8   8   RTS               ; Return from the actor pass.
```

### 00:FB70

Actor $15 bridge.

```asm
; Source    M   X   Instruction       Interpretation
00:FB70   8   8   JSL $07BC3A       ; Enter the second controller in bank $07.
00:FB74   8   8   RTS               ; Return to the actor pass.
```

### 07:A2A3

Caterkiller main selector.

```asm
; Source    M   X   Instruction       Interpretation
07:A2A3   8   8   SEP #$30          ; Explicit byte widths.
07:A2A5   8   8   LDX $01
07:A2A7   8   8   JSR ($A2AB,X)     ; Index an array of six words by even mode.
07:A2AA   8   8   RTL               ; Return to the bridge.
```

### 07:A2B7

Establish the initial descending speed and collision record.

```asm
; Source    M   X   Instruction       Interpretation
07:A2B7   8   8   JSL $02E15C
07:A2BB   8   8   LDA #$06
07:A2BD   8   8   STA $12
07:A2BF   8   8   LDA #$20
07:A2C1   8   8   STA $38           ; First hold is 32 updates.
07:A2C3   8   8   STZ $37           ; Clear the recovery marker.
07:A2C5   8   8   LDA #$02
07:A2C7   8   8   STA $1F
07:A2C9   8   8   LDA $0B
07:A2CB   8   8   BPL $07:A2D1      ; Placement bit 7 selects the wall orientation.
07:A2CD   8   8   LDA #$40
07:A2CF   8   8   TSB $11
07:A2D1   8   8   LDA $11
07:A2D3   8   8   STA $10
07:A2D5   8   8   STZ $30
07:A2D7   8   8   LDA #$02
07:A2D9   8   8   JSL $04B967
07:A2DD   8   8   REP #$20
07:A2DF  16   8   LDA #$FF40
07:A2E2  16   8   STA $1C           ; $FF40 represents 192 subpixels downward.
07:A2E4  16   8   STZ $1A           ; Clear horizontal speed.
07:A2E6  16   8   STZ $1E           ; Clear both +$1E and +$1F.
07:A2E8  16   8   STZ $3B
07:A2EA  16   8   STZ $39
07:A2EC  16   8   LDA #$BD1B
07:A2EF  16   8   STA $20           ; Descriptor word $BD1B.
07:A2F1  16   8   SEP #$20
07:A2F3   8   8   JSR $A571
07:A2F6   8   8   STZ $02           ; Begin the ordinary action sequence at zero.
07:A2F8   8   8   STZ $03
07:A2FA   8   8   RTS
```

### 07:A2FB

Alternate main state checks a sign and timer.

```asm
; Source    M   X   Instruction       Interpretation
07:A2FB   8   8   LDA $33
07:A2FD   8   8   BMI $07:A303      ; Negative requests the helper.
07:A2FF   8   8   DEC $30
07:A301   8   8   BNE $07:A313      ; A nonzero countdown enters ordinary actions.
07:A303   8   8   JSL $02DB3F
07:A307   8   8   RTS
```

### 07:A308

Rejoin mode 2.

```asm
; Source    M   X   Instruction       Interpretation
07:A308   8   8   LDA #$02
07:A30A   8   8   STA $01           ; Select ordinary activity.
07:A30C   8   8   BRA $07:A313
```

### 07:A30E

Delegate main mode $0A.

```asm
; Source    M   X   Instruction       Interpretation
07:A30E   8   8   JSL $02DDF6       ; Separate reaction service.
07:A312   8   8   RTS
```

### 07:A313

Select one of five actions.

```asm
; Source    M   X   Instruction       Interpretation
07:A313   8   8   LDA $10
07:A315   8   8   TSB $11
07:A317   8   8   LDX $02           ; Read +$02 as a byte displacement.
07:A319   8   8   JSR ($A350,X)     ; Offset 4 selects dive and offset 6 selects ascent.
07:A31C   8   8   JSL $04CB74       ; The contact response runs after that action returns.
```

### 07:A35A

Wait before normal descent.

```asm
; Source    M   X   Instruction       Interpretation
07:A35A   8   8   LDA $38
07:A35C   8   8   BEQ $07:A366      ; Enter movement only if the countdown was already zero.
07:A35E   8   8   LDA #$02
07:A360   8   8   STA $1F
07:A362   8   8   DEC $38           ; Decrement without moving on this visit.
07:A364   8   8   BRA $07:A3C2
```

### 07:A366

Cruise first, then select a nearby target for the dive.

```asm
; Source    M   X   Instruction       Interpretation
07:A366   8   8   JSL $02D78E       ; Use unaccelerated movement.
07:A36A   8   8   LDY #$40
07:A36C   8   8   JSL $02DAB8       ; Test integer Y in the relative interval [-64,64).
07:A370   8   8   BCS $07:A3AC      ; Carry set bypasses the attack decision.
07:A372   8   8   LDY #$30
07:A374   8   8   JSL $02DA99       ; Test integer X in [-48,48).
07:A378   8   8   BCS $07:A396      ; Carry set selects the volley.
07:A37A   8   8   REP #$20
07:A37C  16   8   LDA $1C
07:A37E  16   8   STA $3B           ; Save the current speed.
07:A380  16   8   STZ $1C           ; Stop vertical motion.
07:A382  16   8   SEP #$20
07:A384   8   8   LDA #$28
07:A386   8   8   STA $38           ; Arm a 40-update windup.
07:A388   8   8   LDA #$05
07:A38A   8   8   STA $1E           ; Store acceleration five.
07:A38C   8   8   LDA #$02
07:A38E   8   8   STA $1F           ; The adjacent tread byte is 2 before the first dive step.
07:A390   8   8   LDA #$04
07:A392   8   8   STA $02           ; Select action 4.
07:A394   8   8   BRA $07:A3C2
```

### 07:A396

Volley alternative bypasses the accelerating dive.

```asm
; Source    M   X   Instruction       Interpretation
07:A396   8   8   REP #$20
07:A398  16   8   LDA #$0120
07:A39B  16   8   STA $39           ; Set the word timer to 288.
07:A39D  16   8   SEP #$20
07:A39F   8   8   JSR $A51B
07:A3A2   8   8   LDA #$02
07:A3A4   8   8   STA $1F
07:A3A6   8   8   LDA #$02
07:A3A8   8   8   STA $02           ; Select action 2.
07:A3AA   8   8   BRA $07:A3C2
```

### 07:A3AC

Ordinary descent probes after movement.

```asm
; Source    M   X   Instruction       Interpretation
07:A3AC   8   8   SEP #$20
07:A3AE   8   8   STZ $1F
07:A3B0   8   8   JSL $04C0F7       ; Check the current position.
07:A3B4   8   8   LDA $2B
07:A3B6   8   8   BIT #$04
07:A3B8   8   8   BNE $07:A3BF      ; Floor contact starts ascent.
07:A3BA   8   8   JSR $A494         ; Probe the wall farther down.
07:A3BD   8   8   BNE $07:A3C2      ; Support keeps the current direction.
07:A3BF   8   8   JSR $A4D4         ; Otherwise reverse.
07:A3C2   8   8   RTS
```

### 07:A3C3

Volley countdown.

```asm
; Source    M   X   Instruction       Interpretation
07:A3C3   8   8   REP #$20
07:A3C5  16   8   DEC $39           ; Decrement a word.
07:A3C7  16   8   BNE $07:A3CC
07:A3C9  16   8   JSR $A4D4         ; Start ascent when zero.
07:A3CC  16   8   SEP #$20
07:A3CE   8   8   RTS
```

### 07:A3CF

Dive checks terrain before applying the unsigned acceleration.

```asm
; Source    M   X   Instruction       Interpretation
07:A3CF   8   8   LDA $38
07:A3D1   8   8   BNE $07:A401      ; A live timer prevents both probes and movement.
07:A3D3   8   8   JSL $04C0F7       ; Test the current position first.
07:A3D7   8   8   LDA $2B
07:A3D9   8   8   BIT #$04
07:A3DB   8   8   BNE $07:A3F1      ; Floor contact bypasses integration.
07:A3DD   8   8   JSR $A494         ; Check support ahead.
07:A3E0   8   8   BEQ $07:A3F1      ; Zero means the selected wall bit was clear. Stop before moving.
07:A3E2   8   8   JSL $02D76C       ; Apply acceleration five, then integrate both axes.
07:A3E6   8   8   STZ $1F           ; Clear the adjacent tread byte only after movement.
07:A3E8   8   8   REP #$20
07:A3EA  16   8   LDA $1C           ; Reload speed as a word. The service did not return comparison flags.
07:A3EC  16   8   CMP #$FE80        ; Compare as unsigned against $FE80.
07:A3EF  16   8   BCS $07:A412      ; Continue for raw words at least $FE80, including exactly -384. From rest, update 76 gives $FE84 and 77 gives $FE7F.
```

### 07:A3F1

Enter recovery without restoring or zeroing speed yet.

```asm
; Source    M   X   Instruction       Interpretation
07:A3F1   8   8   SEP #$20          ; Normalize A width for both probe and speed exits.
07:A3F3   8   8   LDA #$02
07:A3F5   8   8   STA $1F
07:A3F7   8   8   INC $37           ; Set the recovery latch by incrementing it.
07:A3F9   8   8   LDA #$28
07:A3FB   8   8   STA $38           ; Start a second hold of 40.
07:A3FD   8   8   STZ $1E           ; Clear acceleration. The speed word retains the last value.
07:A3FF   8   8   BRA $07:A412
```

### 07:A401

A shared countdown distinguishes windup and recovery.

```asm
; Source    M   X   Instruction       Interpretation
07:A401   8   8   DEC $38           ; Decrement even on the last held update.
07:A403   8   8   BNE $07:A412      ; Nonzero returns immediately.
07:A405   8   8   LDA $37
07:A407   8   8   BEQ $07:A412      ; Zero latch ends windup without movement until the next visit.
07:A409   8   8   REP #$20
07:A40B  16   8   LDA $3B           ; Read the pre-dive speed at recovery expiry.
07:A40D  16   8   STA $1C           ; Restore it.
07:A40F  16   8   JSR $A4D4         ; Reverse it for ascent without moving on the expiry visit.
```

### 07:A412

Normalize the dive return.

```asm
; Source    M   X   Instruction       Interpretation
07:A412  16   8   SEP #$20          ; Force M8 after paths arriving with either byte or word A.
07:A414   8   8   RTS
```

### 07:A415

Ascent is unaccelerated.

```asm
; Source    M   X   Instruction       Interpretation
07:A415   8   8   JSL $02D78E       ; Move at the restored reversed speed.
07:A419   8   8   JSL $04C0F7       ; Probe after motion.
07:A41D   8   8   LDA $2B
07:A41F   8   8   BIT #$08
07:A421   8   8   BNE $07:A428      ; Ceiling contact turns immediately.
07:A423   8   8   JSR $A489         ; Otherwise test support 32 pixels above.
07:A426   8   8   BNE $07:A440
07:A428   8   8   REP #$20
07:A42A  16   8   LDA $1C
07:A42C  16   8   EOR #$FFFF
07:A42F  16   8   INC A
07:A430  16   8   STA $1C           ; Reverse vertical speed.
07:A432  16   8   SEP #$20
07:A434   8   8   STZ $37           ; Clear the recovery latch.
07:A436   8   8   LDA #$02
07:A438   8   8   STA $1F
07:A43A   8   8   LDA #$10
07:A43C   8   8   STA $38           ; Wait 16 before the next descent.
07:A43E   8   8   STZ $02
07:A440   8   8   RTS
```

### 07:A441

Held reaction action.

```asm
; Source    M   X   Instruction       Interpretation
07:A441   8   8   LDA $38
07:A443   8   8   BNE $07:A44B      ; A live timer skips the health write.
07:A445   8   8   LDA #$01
07:A447   8   8   STA $27           ; Set one only after expiry.
07:A449   8   8   BRA $07:A44D
```

### 07:A44B

Count the remaining reaction hold.

```asm
; Source    M   X   Instruction       Interpretation
07:A44B   8   8   DEC $38           ; Decrement by one.
07:A44D   8   8   RTS
```

### 07:A44E

Retirement action is separate from the movement table.

```asm
; Source    M   X   Instruction       Interpretation
07:A44E   8   8   SEP #$30
07:A450   8   8   LDA $02
07:A452   8   8   BNE $07:A484      ; A nonzero substate bypasses initialization.
07:A454   8   8   INC $02           ; Advance on first entry.
07:A456   8   8   LDA #$0A
```

### 07:A489

Upward support probe.

```asm
; Source    M   X   Instruction       Interpretation
07:A489   8   8   REP #$20
07:A48B  16   8   LDA $08
07:A48D  16   8   PHA               ; Save integer Y.
07:A48E  16   8   SEC
07:A48F  16   8   SBC #$0020        ; Subtract 32 and join the shared wall probe.
07:A492  16   8   BRA $07:A49D
```

### 07:A494

Downward support probe saves both integer words.

```asm
; Source    M   X   Instruction       Interpretation
07:A494   8   8   REP #$20
07:A496  16   8   LDA $08
07:A498  16   8   PHA               ; Preserve original Y.
07:A499  16   8   CLC
07:A49A  16   8   ADC #$0020        ; Probe 32 pixels below.
07:A49D  16   8   STA $08
07:A49F  16   8   LDA $05
07:A4A1  16   8   PHA               ; Preserve integer X.
07:A4A2  16   8   LDA $0B
07:A4A4  16   8   AND #$0080
07:A4A7  16   8   BNE $07:A4B1      ; A set orientation bit uses the opposite side.
07:A4A9  16   8   LDA $05
07:A4AB  16   8   CLC
07:A4AC  16   8   ADC #$0008        ; Move the test position eight pixels right.
07:A4AF  16   8   BRA $07:A4B7
```

### 07:A4B1

Offset left or rejoin the right branch, then restore position.

```asm
; Source    M   X   Instruction       Interpretation
07:A4B1  16   8   LDA $05
07:A4B3  16   8   SEC
07:A4B4  16   8   SBC #$0008        ; Move eight pixels left.
07:A4B7  16   8   STA $05
07:A4B9  16   8   JSL $04C0F7       ; Run the same collision helper with word A here.
07:A4BD  16   8   PLA
07:A4BE  16   8   STA $05           ; Restore integer X.
07:A4C0  16   8   PLA
07:A4C1  16   8   STA $08           ; Restore integer Y.
07:A4C3  16   8   SEP #$20
07:A4C5   8   8   LDA $0B
07:A4C7   8   8   BMI $07:A4CF      ; Bit 7 selects the left-wall test.
07:A4C9   8   8   LDA $2B
07:A4CB   8   8   BIT #$01          ; Test bit 0 for the right wall.
07:A4CD   8   8   BRA $07:A4D3      ; Return with Z from BIT.
```

### 07:A4CF

Return the left support test.

```asm
; Source    M   X   Instruction       Interpretation
07:A4CF   8   8   LDA $2B
07:A4D1   8   8   BIT #$02          ; Bit 1 selects the left wall.
07:A4D3   8   8   RTS               ; RTS preserves Z from either BIT.
```

### 07:A4D4

Start ascent from the saved cruise speed.

```asm
; Source    M   X   Instruction       Interpretation
07:A4D4  16   8   PHP               ; Preserve the caller's width. Other callers can enter in byte mode.
07:A4D5  16   8   REP #$20
07:A4D7  16   8   LDA $1C
07:A4D9  16   8   EOR #$FFFF
07:A4DC  16   8   INC A
07:A4DD  16   8   STA $1C           ; Negate the word.
07:A4DF  16   8   SEP #$20
07:A4E1   8   8   LDA #$01
07:A4E3   8   8   STA $1F
07:A4E5   8   8   LDA #$06
07:A4E7   8   8   STA $02           ; Set action 6.
07:A4E9   8   8   PLP               ; Restore entry status.
```

### 07:A4EA

Return to the recovering dive.

```asm
; Source    M   X   Instruction       Interpretation
07:A4EA  16   8   RTS               ; No additional movement here.
```

### 02:DA99

Horizontal admission check uses caller Y as the radius.

```asm
; Source    M   X   Instruction       Interpretation
02:DA99   8   8   PHP
02:DA9A   8   8   REP #$20
02:DA9C  16   8   TYA
02:DA9D  16   8   AND #$00FF
02:DAA0  16   8   STA $0000
02:DAA3  16   8   ASL A
02:DAA4  16   8   STA $0002         ; Store twice the byte radius.
02:DAA7  16   8   LDA $09DD
02:DAAA  16   8   SEC
02:DAAB  16   8   SBC $05           ; Subtract the actor's integer X from player X.
02:DAAD  16   8   CLC
02:DAAE  16   8   ADC $0000         ; Bias by the radius.
02:DAB1  16   8   CMP $0002
02:DAB4  16   8   BCS $02:DAD8      ; Carry set excludes the high endpoint and out-of-range negative differences.
02:DAB6  16   8   BRA $02:DAD5
```

### 02:DAB8

Vertical counterpart with the same half-open interval.

```asm
; Source    M   X   Instruction       Interpretation
02:DAB8   8   8   PHP
02:DAB9   8   8   REP #$20
02:DABB  16   8   TYA
02:DABC  16   8   AND #$00FF
02:DABF  16   8   STA $0000
02:DAC2  16   8   ASL A
02:DAC3  16   8   STA $0002         ; Save two radii as a word.
02:DAC6  16   8   LDA $09E0
02:DAC9  16   8   SEC
02:DACA  16   8   SBC $08           ; Subtract actor Y from player Y.
02:DACC  16   8   CLC
02:DACD  16   8   ADC $0000
02:DAD0  16   8   CMP $0002
02:DAD3  16   8   BCS $02:DAD8      ; Out of range selects the carry-set return.
02:DAD5  16   8   PLP               ; Restore P before returning success.
```

### 02:DAD6

Report a point inside the interval.

```asm
; Source    M   X   Instruction       Interpretation
02:DAD6   8   8   CLC               ; Return carry clear.
02:DAD7   8   8   RTL
```

### 02:DAD8

Restore P for an excluded point.

```asm
; Source    M   X   Instruction       Interpretation
02:DAD8  16   8   PLP               ; The next instruction explicitly sets carry.
```

### 02:DAD9

Report a point outside the interval.

```asm
; Source    M   X   Instruction       Interpretation
02:DAD9   8   8   SEC               ; Return carry set.
02:DADA   8   8   RTL
```

### 07:BC3A

ID $15 main dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:BC3A   8   8   LDX $01           ; Load the mode with the actor loop's byte index width.
07:BC3C   8   8   JSR ($BC40,X)     ; Seven near words. Offset 2 selects $BE02 and $0C selects $BEE2.
07:BC3F   8   8   RTL               ; Return long to the bridge.
```

### 07:BC4E

Mode 4 switches to the second family of actions.

```asm
; Source    M   X   Instruction       Interpretation
07:BC4E   8   8   LDA #$0C
07:BC50   8   8   STA $01           ; Select mode $0C.
07:BC52   8   8   STZ $02
07:BC54   8   8   STZ $03           ; Clear the two short selectors.
07:BC56   8   8   RTS
```

### 07:BC57

Modes 6, 8 and $0A alias this path.

```asm
; Source    M   X   Instruction       Interpretation
07:BC57   8   8   LDA #$02
07:BC59   8   8   STA $01           ; Restore mode 2.
07:BC5B   8   8   RTS
```

### 07:BC5C

Initialization uses a separate table.

```asm
; Source    M   X   Instruction       Interpretation
07:BC5C   8   8   LDX $02
07:BC5E   8   8   JMP ($BC61,X)     ; Three setup entries indexed by +$02.
```

### 07:BC67

Initial stage check.

```asm
; Source    M   X   Instruction       Interpretation
07:BC67   8   8   JSL $04D8CF       ; Compare the stage to $0C.
07:BC6B   8   8   BEQ $07:BC75      ; Equality skips the bit check.
07:BC6D   8   8   BIT $1FBE
07:BC70   8   8   BVC $07:BC75      ; A clear bit 6 also takes the regular path.
07:BC72   8   8   JMP $BF15         ; Otherwise select the termination sequence.
```

### 07:BC75

Prepare setup phase 2.

```asm
; Source    M   X   Instruction       Interpretation
07:BC75   8   8   LDA #$02
07:BC77   8   8   STA $02           ; Save 2 in the setup selector.
07:BC79   8   8   JSL $04D1CA
07:BC7D   8   8   LDA #$58
07:BC7F   8   8   JSL $00850F
07:BC83   8   8   LDA $001F39
07:BC87   8   8   BEQ $07:BC8F
07:BC89   8   8   LDA #$27
07:BC8B   8   8   JSL $0084BC
07:BC8F   8   8   JSL $04D8CF       ; Repeat the stage check.
07:BC93   8   8   BEQ $07:BC9E      ; Stage $0C returns directly.
07:BC95   8   8   LDA #$05
07:BC97   8   8   STA $1F18
07:BC9A   8   8   JSL $00B1DC
07:BC9E   8   8   RTS
```

### 07:BC9F

Establish position, collision and acceleration before the entrance sequence.

```asm
; Source    M   X   Instruction       Interpretation
07:BC9F   8   8   LDA $0040
07:BCA2   8   8   BNE $07:BC9E      ; Nonzero $0040 defers setup.
07:BCA4   8   8   JSL $02E15C
07:BCA8   8   8   STZ $01
07:BCAA   8   8   LDA #$04
07:BCAC   8   8   STA $02           ; Select setup phase 4.
07:BCAE   8   8   STZ $03           ; Start its nested selector at zero.
07:BCB0   8   8   STZ $3E
07:BCB2   8   8   STZ $3E
07:BCB4   8   8   LDA $11
07:BCB6   8   8   AND #$0E
07:BCB8   8   8   STA $10
07:BCBA   8   8   LDA #$05
07:BCBC   8   8   STA $26
07:BCBE   8   8   STZ $27
07:BCC0   8   8   LDA #$09
07:BCC2   8   8   STA $28
07:BCC4   8   8   LDA #$04
07:BCC6   8   8   STA $12
07:BCC8   8   8   STZ $38
07:BCCA   8   8   REP #$21
07:BCCC  16   8   LDA #$00D0
07:BCCF  16   8   LDX $1FAE
07:BCD2  16   8   CPX #$0C
07:BCD4  16   8   BNE $07:BCD9      ; Stage $0C uses a different horizontal offset.
07:BCD6  16   8   LDA #$00C0
07:BCD9  16   8   STA $0000
07:BCDC  16   8   LDA $1E5D
07:BCDF  16   8   AND #$1F00
07:BCE2  16   8   CLC
07:BCE3  16   8   ADC $0000
07:BCE6  16   8   STA $05
07:BCE8  16   8   LDA $1E60
07:BCEB  16   8   AND #$1F00
07:BCEE  16   8   STA $08
07:BCF0  16   8   STZ $1A           ; Zero both speed words.
07:BCF2  16   8   STZ $1C
07:BCF4  16   8   LDA #$C023
07:BCF7  16   8   STA $20           ; Store descriptor $C023.
07:BCF9  16   8   TDC
07:BCFA  16   8   STA $1F1F         ; Publish the actor's direct-page address.
07:BCFD  16   8   SEP #$20
07:BCFF   8   8   LDA #$40
07:BD01   8   8   STA $1E           ; Seed the vertical decrement with $40.
07:BD03   8   8   LDA #$03
07:BD05   8   8   JSL $04B967
07:BD09   8   8   LDA #$14
07:BD0B   8   8   STA $34           ; Seed the timer with 20.
```

### 07:BD0D

Dispatch an entrance sequence separate from the two accelerating paths.

```asm
; Source    M   X   Instruction       Interpretation
07:BD0D   8   8   LDX $03
07:BD0F   8   8   JSR ($BD17,X)     ; Use the nested +$03 selector.
07:BD12   8   8   JSL $02D636       ; Submit after the local action.
07:BD16   8   8   RTS
```

### 07:BD27

Seed a constant entrance velocity.

```asm
; Source    M   X   Instruction       Interpretation
07:BD27   8   8   LDA #$02
07:BD29   8   8   STA $03           ; Set nested phase 2.
07:BD2B   8   8   REP #$20
07:BD2D  16   8   LDA #$FE00
07:BD30  16   8   STA $1C           ; Store $FE00, two pixels downward.
07:BD32  16   8   SEP #$20
07:BD34   8   8   RTS
```

### 07:BD35

Entrance uses the direct integrator despite the nonzero +$1E.

```asm
; Source    M   X   Instruction       Interpretation
07:BD35   8   8   JSL $02D78E       ; Skip the acceleration prologue.
07:BD39   8   8   JSL $04C0F7       ; Probe after movement.
07:BD3D   8   8   LDA $2B
07:BD3F   8   8   AND #$04
07:BD41   8   8   BEQ $07:BD55      ; Floor bit clear bypasses landing.
07:BD43   8   8   LDA $34
07:BD45   8   8   BNE $07:BD55      ; Wait for timer zero before accepting it.
07:BD47   8   8   STZ $1C
07:BD49   8   8   STZ $1D
07:BD4B   8   8   LDA #$0D
07:BD4D   8   8   JSL $04B967
07:BD51   8   8   LDA #$08
07:BD53   8   8   STA $03           ; Advance to offset 8.
07:BD55   8   8   DEC $34
07:BD57   8   8   BPL $07:BD5B      ; Clamp an underflowing timer by incrementing back.
07:BD59   8   8   INC $34
07:BD5B   8   8   JSL $04B94A
07:BD5F   8   8   RTS
```

### 07:BD60

Alternate entrance phase 4.

```asm
; Source    M   X   Instruction       Interpretation
07:BD60   8   8   BIT $0F
07:BD62   8   8   BPL $07:BD6E      ; Nonnegative animation flags delay the change.
07:BD64   8   8   LDA #$02
07:BD66   8   8   JSL $04B967
07:BD6A   8   8   LDA #$06
07:BD6C   8   8   STA $03           ; Select phase 6.
07:BD6E   8   8   JSL $04B94A
07:BD72   8   8   RTS
```

### 07:BD73

Alternate phase 6.

```asm
; Source    M   X   Instruction       Interpretation
07:BD73   8   8   BIT $0F
07:BD75   8   8   BPL $07:BD85      ; Wait for the sign bit.
07:BD77   8   8   LDA #$08
07:BD79   8   8   STA $03           ; Select phase 8.
07:BD7B   8   8   LDA #$10
07:BD7D   8   8   JSL $04B967
07:BD81   8   8   LDA #$14
07:BD83   8   8   STA $34           ; Set a 20-count hold.
07:BD85   8   8   JSL $04B94A
07:BD89   8   8   RTS
```

### 07:BD8A

First timed entrance hold.

```asm
; Source    M   X   Instruction       Interpretation
07:BD8A   8   8   DEC $34
07:BD8C   8   8   BNE $07:BD9C      ; Continue until zero.
07:BD8E   8   8   LDA #$0A
07:BD90   8   8   STA $03           ; Select $0A.
07:BD92   8   8   LDA #$0B
07:BD94   8   8   JSL $04B967
07:BD98   8   8   LDA #$3C
07:BD9A   8   8   STA $34           ; Load 60.
07:BD9C   8   8   RTS
```

### 07:BD9D

Second entrance hold.

```asm
; Source    M   X   Instruction       Interpretation
07:BD9D   8   8   DEC $34
07:BD9F   8   8   BNE $07:BDAB      ; Wait until zero.
07:BDA1   8   8   LDA #$0C
07:BDA3   8   8   STA $03           ; Select $0C.
07:BDA5   8   8   LDA #$02
07:BDA7   8   8   JSL $04B967
07:BDAB   8   8   RTS
```

### 07:BDAC

Wait for animation bit 6.

```asm
; Source    M   X   Instruction       Interpretation
07:BDAC   8   8   BIT $0F
07:BDAE   8   8   BVC $07:BDB8      ; Bit clear skips the transition.
07:BDB0   8   8   LDA #$0E
07:BDB2   8   8   STA $03           ; Select $0E.
07:BDB4   8   8   LDA #$02
07:BDB6   8   8   STA $34           ; Set the two-count interval.
07:BDB8   8   8   JSL $04B94A
07:BDBC   8   8   RTS
```

### 07:BDBD

Increase the low seven health bits on timer expiry.

```asm
; Source    M   X   Instruction       Interpretation
07:BDBD   8   8   DEC $34
07:BDBF   8   8   BNE $07:BE01      ; Nonzero returns.
07:BDC1   8   8   LDA #$02
07:BDC3   8   8   STA $34           ; Reload two.
07:BDC5   8   8   LDA $27
07:BDC7   8   8   AND #$7F
07:BDC9   8   8   CMP #$20
07:BDCB   8   8   BEQ $07:BDD9      ; Raw health 32 triggers activation.
07:BDCD   8   8   INC A
07:BDCE   8   8   ORA #$80
07:BDD0   8   8   STA $27           ; Set bit 7 alongside the incremented value.
07:BDD2   8   8   LDA #$15
07:BDD4   8   8   JSL $018000
07:BDD8   8   8   RTS
```

### 07:BDD9

Enter main mode 2 with both local selectors reset.

```asm
; Source    M   X   Instruction       Interpretation
07:BDD9   8   8   LDA #$02
07:BDDB   8   8   STA $01           ; Store mode 2.
07:BDDD   8   8   STZ $02           ; Offset zero in the next secondary directory returns immediately.
07:BDDF   8   8   STZ $03           ; Reset +$03.
07:BDE1   8   8   JSL $04D1EF
07:BDE5   8   8   LDA #$00
07:BDE7   8   8   JSL $04B967
07:BDEB   8   8   LDA $001F39
07:BDEF   8   8   BEQ $07:BDF7
07:BDF1   8   8   LDA #$1A
07:BDF3   8   8   JSL $0084BC
07:BDF7   8   8   REP #$21
07:BDF9  16   8   LDA $1E5D
07:BDFC  16   8   ADC #$0010
07:BDFF  16   8   STA $36           ; Store the camera's integer X plus 16.
07:BE01  16   8   RTS
```

### 07:BE02

Main mode 2 selects the action before processing the hit result.

```asm
; Source    M   X   Instruction       Interpretation
07:BE02   8   8   JSL $04D8D5       ; Test player health.
07:BE06   8   8   LDA $10
07:BE08   8   8   TSB $11
07:BE0A   8   8   LDX $02
07:BE0C   8   8   JSR ($BE5E,X)     ; A +$02 value of 2 is required for the jump sequence.
07:BE0F   8   8   JSL $04CB31
07:BE13   8   8   LDA $09FF
07:BE16   8   8   BNE $07:BE1C
07:BE18   8   8   LDA #$01
07:BE1A   8   8   STA $30
07:BE1C   8   8   JSL $04CB74
07:BE20   8   8   BEQ $07:BE37      ; A zero result skips hit processing.
07:BE22   8   8   LDA #$21
07:BE24   8   8   JSL $018000
07:BE28   8   8   LDA $1F2F
07:BE2B   8   8   STA $3E
07:BE2D   8   8   LDA $27
07:BE2F   8   8   AND #$7F
07:BE31   8   8   BEQ $07:BE3F      ; Zero low health bits select mode $0C.
07:BE33   8   8   LDA #$3C
07:BE35   8   8   STA $38           ; Otherwise set a 60-count timer.
07:BE37   8   8   JSR $C02B
07:BE3A   8   8   JSL $02D636
07:BE3E   8   8   RTS
```

### 07:BE3F

Reset both action directories on mode change.

```asm
; Source    M   X   Instruction       Interpretation
07:BE3F   8   8   LDA #$40
07:BE41   8   8   TRB $11
07:BE43   8   8   LDA $1F2D
07:BE46   8   8   TSB $11
07:BE48   8   8   LDA #$0C
07:BE4A   8   8   STA $01           ; Set mode $0C.
07:BE4C   8   8   STZ $02           ; Reset +$02.
07:BE4E   8   8   STZ $03           ; Reset +$03.
07:BE50   8   8   STZ $3C           ; Clear +$3C.
07:BE52   8   8   STZ $3D           ; Clear +$3D.
07:BE54   8   8   LDA #$01
07:BE56   8   8   STA $1F1D
07:BE59   8   8   JSL $02D636
07:BE5D   8   8   RTS
```

### 07:BE62

Inactive mode-2 action.

```asm
; Source    M   X   Instruction       Interpretation
07:BE62   8   8   RTS               ; Offset zero returns directly.
```

### 07:BE63

Dispatch the three jump phases.

```asm
; Source    M   X   Instruction       Interpretation
07:BE63   8   8   LDX $03
07:BE65   8   8   JMP ($BE68,X)     ; Offsets 0, 2 and 4 select launch, motion and animation completion.
```

### 07:BE6E

Launch seeds both speeds then immediately falls through to the first update.

```asm
; Source    M   X   Instruction       Interpretation
07:BE6E   8   8   LDA #$02
07:BE70   8   8   STA $03           ; Select offset 2 for later updates.
07:BE72   8   8   REP #$20
07:BE74  16   8   LDA #$0040
07:BE77  16   8   TRB $11
07:BE79  16   8   LDA $05
07:BE7B  16   8   SEC
07:BE7C  16   8   SBC $09DD         ; Compare integer X with player X by subtraction.
07:BE7F  16   8   BPL $07:BE86      ; N clear leaves facing bit 6 clear.
07:BE81  16   8   LDA #$0040
07:BE84  16   8   TSB $11           ; Set that bit when the result is negative.
07:BE86  16   8   LDA #$0100
07:BE89  16   8   BIT $10           ; Word BIT at +$10 tests +$11 bit 6 through V.
07:BE8B  16   8   BVC $07:BE90
07:BE8D  16   8   LDA #$FF00
07:BE90  16   8   STA $1A           ; Store $0100 or $FF00 for horizontal speed.
07:BE92  16   8   LDA #$0221
07:BE95  16   8   STA $1C           ; Start upward speed at $0221.
07:BE97  16   8   LDA #$C023
07:BE9A  16   8   STA $20           ; Install descriptor $C023.
07:BE9C  16   8   SEP #$20
07:BE9E   8   8   LDA #$0A
07:BEA0   8   8   JSL $04B967       ; Select animation $0A.
```

### 07:BEA4

First ID $15 caller refreshes acceleration every visit.

```asm
; Source    M   X   Instruction       Interpretation
07:BEA4   8   8   LDA #$40
07:BEA6   8   8   STA $1E           ; Set +$1E to 64 subpixels per update squared.
07:BEA8   8   8   JSL $02D76C       ; Update velocity before movement. With no interruptions, upward speed runs $01E1 on step 1, $0021 on 8 and $FFE1 on 9.
07:BEAC   8   8   JSL $04C0F7       ; Probe after the new position is stored.
07:BEB0   8   8   LDA $2B
07:BEB2   8   8   AND #$04
07:BEB4   8   8   BEQ $07:BEC0      ; No floor leads to the side test.
07:BEB6   8   8   STZ $1C
07:BEB8   8   8   STZ $1D           ; Zero both vertical speed bytes on floor contact.
07:BEBA   8   8   LDA #$04
07:BEBC   8   8   STA $03           ; Select phase 4.
07:BEBE   8   8   BRA $07:BECA      ; Skip the side test even if floor and wall coincided.
```

### 07:BEC0

Side response when the floor was absent.

```asm
; Source    M   X   Instruction       Interpretation
07:BEC0   8   8   LDA $2B
07:BEC2   8   8   AND #$03
07:BEC4   8   8   BEQ $07:BECA      ; Neither side bit set skips the stop.
07:BEC6   8   8   STZ $1A
07:BEC8   8   8   STZ $1B           ; Finish clearing horizontal speed.
07:BECA   8   8   JSL $04B94A       ; Advance animation after either response.
07:BECE   8   8   RTS
```

### 07:BECF

Wait for the landing animation.

```asm
; Source    M   X   Instruction       Interpretation
07:BECF   8   8   LDA $0F
07:BED1   8   8   BPL $07:BEDD      ; A nonnegative flag keeps advancing.
07:BED3   8   8   STZ $02           ; Clear the parent selector.
07:BED5   8   8   STZ $03           ; Clear the nested selector.
07:BED7   8   8   LDA #$09
07:BED9   8   8   JSL $04B967       ; Select animation 9.
07:BEDD   8   8   JSL $04B94A
07:BEE1   8   8   RTS
```

### 07:BEE2

Mode $0C dispatch uses +$3C independently of +$02.

```asm
; Source    M   X   Instruction       Interpretation
07:BEE2   8   8   LDX $3C
07:BEE4   8   8   JSR ($BEE8,X)     ; Offset 6 selects the additional nested table.
07:BEE7   8   8   RTS               ; Return to the main dispatcher.
```

### 07:BEF0

First mode-$0C action.

```asm
; Source    M   X   Instruction       Interpretation
07:BEF0   8   8   STZ $34
07:BEF2   8   8   STZ $3D           ; Reset +$3D.
07:BEF4   8   8   STZ $00CB
07:BEF7   8   8   STZ $00CC
07:BEFA   8   8   STZ $00CD
07:BEFD   8   8   LDA #$02
07:BEFF   8   8   STA $3C           ; Set +$3C to 2.
07:BF01   8   8   LDA #$0A
07:BF03   8   8   JSL $04B967
07:BF07   8   8   RTS
```

### 07:BF08

Second action checks a signed flag.

```asm
; Source    M   X   Instruction       Interpretation
07:BF08   8   8   LDA $34
07:BF0A   8   8   BMI $07:BF15      ; Negative +$34 enters the next action.
07:BF0C   8   8   JSL $3FE1C9       ; Otherwise call the shared state service.
07:BF10   8   8   JSL $04B94A       ; Advance animation.
07:BF14   8   8   RTS
```

### 07:BF15

Stage-dependent cleanup.

```asm
; Source    M   X   Instruction       Interpretation
07:BF15   8   8   LDA #$04
07:BF17   8   8   STA $3C           ; Store offset 4.
07:BF19   8   8   JSL $04D8CF       ; Compare stage ID with $0C.
07:BF1D   8   8   BEQ $07:BF2C      ; Equality takes the special stage path.
07:BF1F   8   8   LDA #$FF
07:BF21   8   8   STA $1FBE
07:BF24   8   8   INC $1F36         ; Increment global scene status on the ordinary path.
07:BF27   8   8   JSL $02D928       ; Release the record.
07:BF2B   8   8   RTS
```

### 07:BF2C

Additional stage-$0C side effects.

```asm
; Source    M   X   Instruction       Interpretation
07:BF2C   8   8   JSL $04D8E1
07:BF30   8   8   LDA #$01
07:BF32   8   8   TSB $1FDA         ; Set bit 0.
07:BF35   8   8   BRA $07:BF27      ; Rejoin record cleanup.
```

### 07:BF37

Additional seven-word state table.

```asm
; Source    M   X   Instruction       Interpretation
07:BF37   8   8   LDX $3D
07:BF39   8   8   JMP ($BF3C,X)     ; The two-byte entry at offset 4 leads directly to the second movement call path.
```

### 07:BF4A

Initialize the second sequence, then fall through to the gate.

```asm
; Source    M   X   Instruction       Interpretation
07:BF4A   8   8   LDA #$02
07:BF4C   8   8   STA $3D           ; Select phase 2.
07:BF4E   8   8   LDA #$0A
07:BF50   8   8   JSL $04B967
07:BF54   8   8   REP #$20
07:BF56  16   8   LDA $1A
07:BF58  16   8   EOR #$FFFF
07:BF5B  16   8   INC A
07:BF5C  16   8   STA $1A           ; Negate horizontal velocity.
07:BF5E  16   8   STZ $1C           ; Zero vertical velocity.
07:BF60  16   8   SEP #$20
07:BF62   8   8   STZ $1F           ; Reset the adjacent horizontal byte.
07:BF64   8   8   LDA #$40
07:BF66   8   8   STA $1E           ; Set +$1E to $40 once rather than on every movement call.
07:BF68   8   8   LDA #$01
07:BF6A   8   8   STA $1F1D
```

### 07:BF6D

Gate motion on the low selector.

```asm
; Source    M   X   Instruction       Interpretation
07:BF6D   8   8   LDA $02
07:BF6F   8   8   BEQ $07:BF7C      ; A zero +$02 defers the first move.
07:BF71   8   8   LDA #$04
07:BF73   8   8   STA $3D           ; Otherwise select phase 4.
07:BF75   8   8   LDA #$01
07:BF77   8   8   STA $1F1D
07:BF7A   8   8   BRA $07:BF81      ; Continue to motion on this visit.
```

### 07:BF7C

Deferred path.

```asm
; Source    M   X   Instruction       Interpretation
07:BF7C   8   8   JSL $3FE1C9       ; Invoke the shared state service without applying this movement helper.
07:BF80   8   8   RTS
```

### 07:BF81

Second ID $15 caller uses the stored acceleration.

```asm
; Source    M   X   Instruction       Interpretation
07:BF81   8   8   LDA #$FF
07:BF83   8   8   STA $2F           ; Set +$2F to $FF before the probe to suppress the floor reach extension.
07:BF85   8   8   JSL $02D76C       ; Apply the stored decrement. From zero and $40 the first displacement is 64 subpixels downward.
07:BF89   8   8   JSL $04C0F7       ; Check the new position.
07:BF8D   8   8   LDA $2B
07:BF8F   8   8   AND #$04
07:BF91   8   8   BEQ $07:BFA5      ; With no floor, go directly to side handling.
07:BF93   8   8   STZ $1C
07:BF95   8   8   STZ $1D           ; A floor clears vertical speed.
07:BF97   8   8   LDA #$06
07:BF99   8   8   STA $3D           ; Set offset 6.
07:BF9B   8   8   LDA #$00
07:BF9D   8   8   JSL $04B967       ; Select animation 0.
07:BFA1   8   8   LDA #$1E
07:BFA3   8   8   STA $3A           ; Set a 30-update timer and continue into the side test.
```

### 07:BFA5

Both ground outcomes test the side bits here.

```asm
; Source    M   X   Instruction       Interpretation
07:BFA5   8   8   LDA $2B
07:BFA7   8   8   AND #$03
07:BFA9   8   8   BEQ $07:BFAF      ; Skip a horizontal stop if both bits are clear.
07:BFAB   8   8   STZ $1A
07:BFAD   8   8   STZ $1B           ; Finish clearing horizontal velocity, including on simultaneous floor contact.
07:BFAF   8   8   JSL $04B94A       ; Advance animation.
07:BFB3   8   8   JSL $02D636       ; Submit the result.
07:BFB7   8   8   RTS
```

### 07:BFB8

Decrement the 30-update landing timer.

```asm
; Source    M   X   Instruction       Interpretation
07:BFB8   8   8   DEC $3A
07:BFBA   8   8   BNE $07:BFC6      ; A nonzero count only submits.
07:BFBC   8   8   LDA #$08
07:BFBE   8   8   STA $3D           ; Zero selects offset 8.
07:BFC0   8   8   LDA #$09
07:BFC2   8   8   JSL $04B967
07:BFC6   8   8   SEP #$10
07:BFC8   8   8   JSL $02D636
07:BFCC   8   8   RTS
```

### 07:BFCD

Wait for animation completion then prepare constant motion.

```asm
; Source    M   X   Instruction       Interpretation
07:BFCD   8   8   LDA $0F
07:BFCF   8   8   BPL $07:BFF3      ; A clear sign skips setup.
07:BFD1   8   8   LDA #$0A
07:BFD3   8   8   STA $3D           ; Select offset $0A.
07:BFD5   8   8   LDA #$0B
07:BFD7   8   8   JSL $04B967
07:BFDB   8   8   REP #$20
07:BFDD  16   8   STZ $1C           ; Clear vertical speed.
07:BFDF  16   8   LDA #$0010
07:BFE2  16   8   BIT $10
07:BFE4  16   8   BVC $07:BFE9
07:BFE6  16   8   LDA #$FFF0
07:BFE9  16   8   STA $1A           ; Store horizontal speed plus or minus 16.
07:BFEB  16   8   SEP #$20
07:BFED   8   8   LDA #$3C
07:BFEF   8   8   STA $3A           ; Wait 60 updates.
07:BFF1   8   8   SEP #$10
07:BFF3   8   8   JSL $04B94A
07:BFF7   8   8   JSL $02D636
07:BFFB   8   8   RTS
```

### 07:BFFC

Constant motion deliberately skips acceleration.

```asm
; Source    M   X   Instruction       Interpretation
07:BFFC   8   8   DEC $3A
07:BFFE   8   8   BNE $07:C00A      ; A nonzero count bypasses the animation change only.
07:C000   8   8   LDA #$0A
07:C002   8   8   JSL $04B967
07:C006   8   8   LDA #$0C
07:C008   8   8   STA $3D           ; Enter offset $0C.
07:C00A   8   8   JSL $02D78E       ; Move with unchanged speed even on timer expiry.
07:C00E   8   8   JSL $04B94A
07:C012   8   8   JSL $02D636
07:C016   8   8   RTS
```

### 07:C017

Final nested action tests the sign again.

```asm
; Source    M   X   Instruction       Interpretation
07:C017   8   8   LDA $34
07:C019   8   8   BPL $07:C01E      ; Nonnegative continues movement.
07:C01B   8   8   JMP $BF19         ; A negative value rejoins stage cleanup.
```

### 07:C01E

Continue with no acceleration.

```asm
; Source    M   X   Instruction       Interpretation
07:C01E   8   8   JSL $3FE1C9
07:C022   8   8   JSL $02D78E       ; Apply both existing speeds directly.
07:C026   8   8   JSL $04B94A
07:C02A   8   8   RTS
```

### 04:D8CF

Stage check used by both initialization and cleanup.

```asm
; Source    M   X   Instruction       Interpretation
04:D8CF   8   8   LDA $1FAE
04:D8D2   8   8   CMP #$0C          ; Z reports whether the stage is $0C.
04:D8D4   8   8   RTL
```

### 04:D8D5

Neighboring health gate used before mode-2 dispatch.

```asm
; Source    M   X   Instruction       Interpretation
04:D8D5   8   8   LDA $09FF
04:D8D8   8   8   AND #$7F          ; Ignore bit 7.
04:D8DA   8   8   BNE $04:D8E0      ; Nonzero skips the local marker.
04:D8DC   8   8   LDA #$01
04:D8DE   8   8   STA $30           ; Set +$30 on zero low health bits.
04:D8E0   8   8   RTL
```

### 04:C0F7

Contact service used before or after motion.

```asm
; Source    M   X   Instruction       Interpretation
04:C0F7   8   8   PHP               ; Save caller widths. The offset support probe enters with M16, the three primary checks with M8.
04:C0F8   8   8   PHD
04:C0F9   8   8   REP #$30
04:C0FB  16  16   LDA $20
04:C0FD  16  16   BEQ $04:C114      ; No descriptor means no contact refresh.
04:C0FF  16  16   TDC
04:C100  16  16   TAX               ; Keep actor D in X.
04:C101  16  16   LDA #$0000
04:C104  16  16   TCD               ; Switch D to zero.
04:C105  16  16   STZ $14
04:C107  16  16   LDA $2B,X
04:C109  16  16   AND #$FF00
04:C10C  16  16   STA $2B,X         ; Clear only the contact byte, preserving +$2C.
04:C10E  16  16   JSR $C1E5         ; Process horizontal displacement first.
04:C111  16  16   JSR $C126         ; Then inspect vertical displacement.
04:C114  16  16   PLD               ; Restore the actor D.
04:C115  16  16   PLP               ; Restore P.
```

### 04:C116

Return with contacts in memory.

```asm
; Source    M   X   Instruction       Interpretation
04:C116   8   8   RTL               ; Callers inspect +$2B explicitly.
```

### 04:C1E5

Horizontal contact gate.

```asm
; Source    M   X   Instruction       Interpretation
04:C1E5  16  16   REP #$30
04:C1E7  16  16   LDA $05,X
04:C1E9  16  16   SEC
04:C1EA  16  16   SBC $22,X         ; Subtract the previous integer X.
04:C1EC  16  16   STA $00
04:C1EE  16  16   SEP #$20
04:C1F0   8  16   BEQ $04:C23E      ; No integer displacement skips the side pass.
```

### 04:C117

Stationary vertical fallback.

```asm
; Source    M   X   Instruction       Interpretation
04:C117  16  16   LDA $14
04:C119  16  16   BEQ $04:C17B      ; A zero scratch word selects the lower probe.
04:C11B  16  16   SEP #$30
04:C11D   8   8   RTS
```

### 04:C11E

Choose a direction from speed if integer Y did not change.

```asm
; Source    M   X   Instruction       Interpretation
04:C11E  16  16   LDA $1C,X
04:C120  16  16   BEQ $04:C117      ; Zero speed uses the fallback.
04:C122  16  16   BPL $04:C12E      ; Positive speed checks above.
04:C124  16  16   BRA $04:C17B      ; Negative speed checks below.
```

### 04:C126

Vertical gate tests current versus previous integer Y.

```asm
; Source    M   X   Instruction       Interpretation
04:C126  16  16   LDA $08,X
04:C128  16  16   CMP $24,X
04:C12A  16  16   BEQ $04:C11E      ; Equality consults speed.
04:C12C  16  16   BPL $04:C17B      ; Test N clear after CMP to select the lower probe.
```

### 04:C17B

Prepare the first lower probe.

```asm
; Source    M   X   Instruction       Interpretation
04:C17B  16  16   SEP #$20
04:C17D   8  16   LDY #$0004        ; Default extra reach is four.
04:C180   8  16   LDA $1F2E
04:C183   8  16   BEQ $04:C188      ; A nonzero global permits six.
04:C185   8  16   LDY #$0006
04:C188   8  16   LDA $2F,X
04:C18A   8  16   BEQ $04:C18F      ; A zero actor override retains this default.
04:C18C   8  16   LDY #$0000        ; Nonzero +$2F forces zero extra reach.
04:C18F   8  16   TYA
04:C190   8  16   ORA #$80
04:C192   8  16   STA $08           ; Save the probe mode with its high bit set.
04:C194   8  16   LDY $20,X
04:C196   8  16   LDA $0006,Y
04:C199   8  16   CLC
04:C19A   8  16   ADC $0008,Y       ; Add the descriptor's lower extent.
04:C19D   8  16   STA $2A,X
04:C19F   8  16   LDA $0005,Y
04:C1A2   8  16   BIT $11,X
04:C1A4   8  16   BVC $04:C1A9
04:C1A6   8  16   EOR #$FF
04:C1A8   8  16   INC A
04:C1A9   8  16   STA $29,X
04:C1AB   8  16   JSR $C4F7         ; Test terrain.
04:C1AE   8  16   BNE $04:C1E2      ; A hit skips further probes.
```

### 04:C4F7

Apply reach when sampling the floor.

```asm
; Source    M   X   Instruction       Interpretation
04:C4F7   8  16   LDA $2A,X
04:C4F9   8  16   PHA
04:C4FA   8  16   LDA $08
04:C4FC   8  16   AND #$7F          ; Keep the low seven reach bits.
04:C4FE   8  16   CLC
04:C4FF   8  16   ADC $2A,X         ; Add the probe offset.
04:C501   8  16   STA $2A,X
04:C503   8  16   JSR $BE62         ; Look up the terrain.
04:C506   8  16   STA $2E,X
04:C508   8  16   STA $18
04:C50A   8  16   AND #$3F
04:C50C   8  16   ASL A
04:C50D   8  16   XBA
04:C50E   8  16   LDA #$00
04:C510   8  16   XBA
04:C511   8  16   TAY
04:C512   8  16   STY $28
04:C514   8  16   STX $2C
04:C516   8  16   PLA
04:C517   8  16   STA $2A,X         ; Restore the unexpanded offset.
04:C519   8  16   LDX $2C
04:C51B   8  16   LDA #$FB
04:C51D   8  16   AND $2B,X
04:C51F   8  16   STA $2B,X         ; Clear floor bit 2 before classifying the hit.
```

## Sources

- `docs/parity/native-code/x3/x3-actor-caterkiller.md`
- `docs/parity/native-code/x3/x3-terrain-motion.md`
- `docs/enemies/native/review/X3-Caterkiller.md`
- `XSharp.Enemies.X3/Enemies/Functional/Caterkiller.cs`
- `XSharp.Tests/X3CaterkillerReviewTests.cs`

## Open questions

- Caterkiller.Dive uses positive downward speed. Adding five before moving and continuing through $0180 matches the reachable native negative-speed range. The source tests cover the 40-update hold, early 5 and 50 subpixel displacements, wall loss and recovery. They were read only. Terrain equivalence outside those fixtures and the uninterrupted dive limit were not tested in play.
- The local ID $15 is identified by its bank-zero directory and bridge. Family 3 placements contain no direct ID $15 record on this revision. The caller traces establish code paths without establishing the creator, a character name or a matching XSharp implementation.
- The $BF85 path requires +$3C=6 for the nested dispatch. The reviewed local sequence clears it and writes 2 or 4. A producer for 6 remains unresolved. Similarly, the ordinary mode starts with +$02 zero and requires an additional transition to 2 before the $BEA8 jump. Static arithmetic examples assume the relevant state is reached without intervening writes.
- Calculations assume binary arithmetic and ordinary low-WRAM mirroring for absolute scratch $0000. The service leaves decimal mode unchanged. Other entries sharing $D78F are distinguished by their arithmetic, without claiming all are reached by these callers.
