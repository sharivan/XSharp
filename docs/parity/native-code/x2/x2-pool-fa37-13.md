# X2 — Sea Canthller projectile $13 initial turn, periodic steering and deferred removal

X2 USA SHA1 637079014421563283CDED6AEAA0604597B2E33C. Projectile $13 dispatches through the $1318 pool directory. The assignment has no direct placement family. Stage $03 event 14 places Sea Canthller, type 3 ID $29. Its ID $2A part with parameter 2 requests the shot through $00:DB1C and uses a shared count as the new parameter. The projectile latches its initial turn, later recomputes its aim at intervals, and selects presentation by the high nibble of an eight-bit heading. A terminal state decrements the shared count separately from the update that requested removal. With uninterrupted movement the +1, -1 and -2 steps switch to tracking on active calls 130, 131 and 67 at headings $C0, $BF and $BE respectively. The first corrections follow 15 calls later.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Projectile record in D | +$00 | 1 | Nonzero enables the normal update. The allocator requires a zero word here, including state +$01. | `80:D162`, `00:DB21` |
| Projectile record in D | +$0A | 1 | Local selector $13 in the $FA37 directory. It is unrelated to an ID $13 returned through a different allocator. | `80:D1BA`, `80:D1BC`, `80:D1BE` |
| Projectile record in D | +$22 | 4 | Two word snapshots of integer X and Y taken by the ordinary scan before dispatch. | `80:D1AE`, `80:D1B2` |
| Low RAM | $1F26 | 1 | The scan tests this value after each record before deciding which path to use for the next slot. | `80:D169`, `80:D16C` |
| Projectile record in D | +$01 | 1 | Primary offsets 0, 2 and 4. On a terminal condition, the current call sets 4. The next full update decrements the count and releases this record. | `03:DDB8`, `03:DE02`, `03:DE58`, `03:DEE5` |
| Projectile record in D | +$02 | 1 | Offset 0 initializes and applies the signed turn. Offset 2 tracks at 15-call intervals. | `03:DE04`, `03:DE29`, `03:DE2B`, `03:DE8F` |
| Projectile record in D | +$03 | 1 | Turn initialization latch. The first action call increments it and still performs regular movement at the original heading. | `03:DE06`, `03:DE5F`, `03:DE61`, `03:DE6A` |
| Projectile record in D | +$05 | 2 | Integer X initialized from the part plus a signed offset. Used to compute the player-relative bearing. Fraction +$04 is not explicitly cleared by the shown producer. | `03:93CF`, `80:D1AC`, `03:DEA1` |
| Projectile record in D | +$08 | 2 | Integer Y initialized 15 pixels above the part. Bearing uses projectile Y minus player Y. | `03:93D8`, `80:D1B0`, `03:DEA6` |
| Projectile record in D | +$0B | 1 | The shared count immediately before a successful spawn, normally 0, 1 or 2. This byte is the index for the initial turn step, independent of the slot number. | `03:93BC`, `03:93BF`, `03:DE63` |
| Projectile record in D | +$11 | 1 | Live attributes. Restore the saved bits with TSB, replace the high two bits on sector changes and clear mask $0E after a positive weapon result. | `03:DDCD`, `03:DE21`, `03:DEF1`, `03:DEFE`, `03:DE46` |
| Projectile record in D | +$12 | 1 | Presentation selector 4. | `03:DDDD` |
| Projectile record in D | +$16 | 1 | Group $35, with initial sequence $17. The sector helper selects subsequent sequences. | `03:DDD3`, `03:DDD7`, `03:DF03` |
| Projectile record in D | +$18 | 1 | Parameter copied from $7F:8247. | `03:DDC3`, `03:DDC7` |
| Projectile record in D | +$1A | 2 | Signed X velocity from the command $10 result word at $7F86. The movement helper adds it to X with eight fractional bits. | `03:DF2F`, `03:DF32`, `03:DF3B` |
| Projectile record in D | +$1C | 2 | Signed Y velocity from the command $10 output at $7F89. The movement helper subtracts this velocity from fixed-point Y. | `03:DF34`, `03:DF37`, `03:DF3B` |
| Projectile record in D | +$20 | 2 | Contact descriptor word $E01C. With DB $06 its four bytes describe offsets (0,0) and radii (6,6). | `03:DDF5`, `03:DDF8` |
| Projectile record in D | +$26 | 3 | Three initialized contact bytes 1, 2 and 3. Both contact services inspect the middle byte. | `03:DDE1`, `03:DDE5`, `03:DDE9`, `03:DE3C`, `03:DE48` |
| Projectile record in D | +$29 | 2 | Both cleared before $08:CB5C. The service applies these signed X and Y offsets at $08:CB78 and $08:CB8B, so the terrain query uses the current integer center. | `03:DE13`, `03:DE15` |
| Projectile record in D | +$30 | 1 | Cleared on setup. A nonzero value inhibits the weapon scan in $08:D79A. | `03:DDEB`, `03:DE3C` |
| Projectile record in D | +$37 | 1 | Steering interval. Set to 15 on the switch and reloaded to 15 on every correction. | `03:DE8B`, `03:DE92`, `03:DE99` |
| Projectile record in D | +$38 | 1 | Saved attribute bits from $7F:8347. ORed into the live byte each moving call. | `03:DDCF`, `03:DE1F`, `03:DE21` |
| Projectile record in D | +$39 | 1 | Wrapping eight-bit heading initialized to $40. Double it to form the command $10 angle. The high nibble selects a presentation row. | `03:DDEF`, `03:DE23`, `03:DE86`, `03:DECD`, `03:DEE2`, `03:DF0E`, `03:DF13` |
| Projectile record in D | +$3A | 1 | Previous heading masked with $F0. The caller compares against the new high nibble after the current action. | `03:DDF1`, `03:DE27`, `03:DE32` |
| Projectile record in D | +$3B | 1 | Target heading derived by shifting the command $1F result right once and retaining eight bits. | `03:DEC1`, `03:DEC4`, `03:DECA` |
| Projectile record in D | +$3C | 1 | Signed turn step, applied modulo 256 only while the current heading is outside the respective stopping interval. | `03:DE68`, `03:DE6D`, `03:DE84` |
| Projectile record in D | +$3D | 1 | Seed 180. Range rejection precedes the decrement. A zero result terminates before motion, allowing at most 179 moving updates under uninterrupted normal processing. | `03:DDFE`, `03:DE0D`, `03:DE0F`, `03:DE11` |
| Low RAM | $1F59 | 1 | Live count in this encounter. Increment per successful spawn and decrement on the next terminal dispatch. A negative byte is normalized by the next accepted firing request. | `03:9399`, `03:93A0`, `03:93A7`, `03:93E9`, `03:DEE5`, `07:D7AF` |
| Type 3 part in D | +$33 | 2 | Parent pointer used to read the request and later acknowledge it. The projectile producer does not copy this address into the shot. | `03:938D`, `03:93F0`, `07:D7F0` |
| Parent record in X | +$3B | 1 | Code 2 requests a refill. Reaching the cap or failing to allocate clears the request. | `03:938F`, `03:9394`, `03:93F2`, `07:DB4E` |
| ROM bank $06 | $CCEA | 6 | Three little-endian signed word offsets -10, -4 and +3 indexed by twice the prior count. | `03:93C4`, `03:93C7`, `03:93C9` |
| ROM bank $06 | $E026 | 3 | Three signed bytes +1, -1, -2 indexed directly by the shot parameter. | `03:DE63`, `03:DE65` |
| ROM bank $06 | $E029 | 32 | Sixteen two-byte sector rows. Byte zero is the sequence and byte one gives attribute bits. Orientation masks by quadrant are $40, $00, $80 and $C0. | `03:DEF8`, `03:DEFB`, `03:DF00` |
| Cx4 registers | $7F80 | 3 | First input. Command $1F takes horizontal difference. Command $10 takes double the heading. Both have an explicitly cleared upper byte. | `03:DEA3`, `03:DEB1`, `03:DF14`, `03:DF1F` |
| Cx4 registers | $7F83 | 3 | Second input. Command $1F takes the vertically reversed difference and command $10 the constant $0200. Both clear the third byte. | `03:DEAC`, `03:DEB4`, `03:DF1A`, `03:DF22` |
| Cx4 registers | $7F86 | 2 | Heading result for command $1F or horizontal component for $10. | `03:DEC1`, `03:DF2F` |
| Cx4 registers | $7F89 | 2 | Vertical component for command $10. | `03:DF34` |
| ROM bank $06 | $CC5A | 64 | Eight rows of eight bytes. Subtype 2 starts at $CC6A with health $1E and action 2. | `03:90E6`, `03:90EE`, `03:9100`, `03:9107`, `03:910A` |
| Body in D | +$3D | 2 | Pointer to a 16-byte command table in bank $06. | `07:DB25`, `07:DB41`, `07:DB4C` |
| Parent in D | +$3C | 1 | Cooldown used after a zero command. This is separate from the projectile turn step at the same offset. Entries selecting command 2 out of 16, ordered $CB36, $CB46, $CB56, are 7, 0, 7. | `07:DB18`, `07:DB1D`, `07:DB54` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D167` | `AA D1` | `80` | `80:D1AA` | `80:D166` | Normal scan enters before the previous-position snapshots. |
| `80:FA5D` | `F7 FA` | `80` | `80:FAF7` | `80:D1BE` | Bank $80 directory word $FA37 plus twice $13. |
| `80:FAF8` | `B8 DD 03` | encoded | `03:DDB8` | `80:FAF7` | Projectile $13 long call operand. |
| `03:DDBD` | `C3 DD` | `03` | `03:DDC3` | `03:DDBA` | Primary state 0 initializes the projectile. |
| `03:DDBF` | `09 DE` | `03` | `03:DE09` | `03:DDBA` | Primary state 2 updates the projectile. |
| `03:DDC1` | `E5 DE` | `03` | `03:DEE5` | `03:DDBA` | Primary state 4 decrements the live count and releases the record. |
| `80:D18B` | `B4 D1` | `80` | `80:D1B4` | `80:D18A` | Restricted dispatch skips the early snapshots. |
| `03:DDD8` | `90 C6 08` | encoded | `08:C690` | `03:DDD7` | Initialize sequence $17. |
| `03:DE0A` | `13 D8 00` | encoded | `00:D813` | `03:DE09` | Outer range test reports out-of-bounds in carry. |
| `03:DE18` | `5C CB 08` | encoded | `08:CB5C` | `03:DE17` | Pre-motion environment query. |
| `03:DE5B` | `5F DE` | `03` | `03:DE5F` | `03:DE2B` | Initial signed turn action. |
| `03:DE5D` | `92 DE` | `03` | `03:DE92` | `03:DE2B` | Timed corrections. |
| `03:DE37` | `EC DE` | `03` | `03:DEEC` | `03:DE36` | Recalculate the presentation sector. |
| `03:DE3A` | `09 DF` | `03` | `03:DF09` | `03:DE39` | Compute components and integrate. |
| `03:DE3D` | `9A D7 08` | encoded | `08:D79A` | `03:DE3C` | Weapon contact. |
| `03:DE49` | `52 D7 08` | encoded | `08:D752` | `03:DE48` | Player contact. |
| `03:DE4F` | `59 D8 00` | encoded | `00:D859` | `03:DE4E` | Ordinary presentation when both tests allow it. |
| `03:DEBC` | `83 26 7E` | encoded | `7E:2683` | `03:DEBB` | WRAM bridge with selector $1F. |
| `03:DEE9` | `67 DB 00` | encoded | `00:DB67` | `03:DEE8` | Release the projectile. |
| `03:DF2A` | `83 26 7E` | encoded | `7E:2683` | `03:DF29` | WRAM bridge with selector $10. |
| `03:DF3C` | `AF D9 00` | encoded | `00:D9AF` | `03:DF3B` | Fixed-point position integration. |
| `03:DE53` | `F0 E0 08` | encoded | `08:E0F0` | `03:DE52` | Optional effect request. |
| `08:E0C4` | `97 DA 00` | encoded | `00:DA97` | `08:E0C3` | Allocate a small effect slot. |
| `03:93AF` | `1C DB 00` | encoded | `00:DB1C` | `03:93AE` | Request the projectile. |
| `80:FBE2` | `2C FD` | `80` | `80:FD2C` | `80:D225` | Type 3 ID $2A uses a different table from the projectile directory. |
| `80:FD2D` | `C5 90 03` | encoded | `03:90C5` | `80:FD2C` | Body controller for the multi-part source. |
| `03:90CC` | `32 91` | `03` | `03:9132` | `03:90C7` | Active state of the source part. |
| `03:91A9` | `84 93` | `03` | `03:9384` | `03:9169` | Part action 2 is the projectile request routine. |
| `03:9161` | `87 94` | `03` | `03:9487` | `03:9160` | Copy the main body position. |
| `07:D815` | `13 DB` | `07` | `07:DB13` | `07:D814` | Parent command selection. |
| `80:FBE0` | `27 FD` | `80` | `80:FD27` | `80:D225` | Body $29 directory word. |
| `80:FD28` | `62 D7 07` | encoded | `07:D762` | `80:FD27` | Sea Canthller parent. |
| `07:D769` | `0E D8` | `07` | `07:D80E` | `07:D764` | Body state 2. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D15A

Identify the full projectile scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D15A   8   8   REP #$20
80:D15C  16   8   LDA #$1318        ; Start at $1318.
80:D15F  16   8   TCD               ; Select the projectile record in D.
80:D160  16   8   SEP #$30
80:D162   8   8   LDA $00
80:D164   8   8   BEQ $80:D169      ; Skip inactive slots.
80:D166   8   8   JSR $D1AA         ; Snapshot coordinates and call the directory.
80:D169   8   8   LDA $1F26
80:D16C   8   8   BNE $80:D197      ; A nonzero $1F26 can change the scan path mid-loop.
80:D16E   8   8   REP #$21
80:D170  16   8   TDC
80:D171  16   8   ADC #$0040        ; Advance by $40.
80:D174  16   8   CMP #$1518        ; Stop before $1518 after eight slots.
80:D177  16   8   BCC $80:D15F
80:D179  16   8   SEP #$30
80:D17B   8   8   RTS
```

### 80:D1AA

Save integer position and resolve projectile ID $13.

```asm
; Source    M   X   Instruction       Interpretation
80:D1AA   8   8   REP #$20
80:D1AC  16   8   LDA $05           ; Read integer X.
80:D1AE  16   8   STA $22           ; Save previous X.
80:D1B0  16   8   LDA $08           ; Read integer Y.
80:D1B2  16   8   STA $24           ; Save previous Y.
80:D1B4  16   8   SEP #$20          ; The restricted scan can enter here without the snapshots.
80:D1B6   8   8   LDA #$80
80:D1B8   8   8   TRB $0E           ; Clear status bit 7.
80:D1BA   8   8   LDA $0A           ; Read the projectile ID.
80:D1BC   8   8   ASL A             ; Double the byte for the bank $80 table.
80:D1BD   8   8   TAX
80:D1BE   8   8   JMP ($FA37,X)     ; ID $13 selects word $FA5D.
```

### 80:FAF7

Bridge projectile ID $13 into bank $03.

```asm
; Source    M   X   Instruction       Interpretation
80:FAF7   8   8   JSL $03DDB8       ; Long call with the selected projectile in D.
80:FAFB   8   8   RTS               ; Return to the calling scan.
```

### 03:DDB8

Dispatch the primary state by even byte offset.

```asm
; Source    M   X   Instruction       Interpretation
03:DDB8   8   8   LDX $01           ; Read +$01 directly.
03:DDBA   8   8   JMP ($DDBD,X)     ; Resolve the initialization, active or terminal handler in bank $03.
```

### 00:DB1C

Determine projectile allocation and failure semantics.

```asm
; Source    M   X   Instruction       Interpretation
00:DB1C   8   8   REP #$30
00:DB1E  16  16   LDX #$1318        ; Begin at $1318.
00:DB21  16  16   LDA $0000,X       ; Test the first word, including the primary state.
00:DB24  16  16   BEQ $00:DAFF      ; A free record branches to $00:DAFF, setting Z and byte A while leaving X wide.
00:DB26  16  16   TXA
00:DB27  16  16   CLC
00:DB28  16  16   ADC #$0040        ; Step by $40.
00:DB2B  16  16   TAX
00:DB2C  16  16   CPX #$1518        ; Stop at $1518 exclusive.
00:DB2F  16  16   BCC $00:DB21
00:DB31  16  16   SEP #$20
00:DB33   8  16   LDA #$01          ; Failure returns 1 with Z clear.
00:DB35   8  16   RTL
```

### 80:D17C

Update only negative active flags on the restricted scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D17C   8   8   REP #$20
80:D17E  16   8   LDA #$1318        ; Begin at the same $1318 slot.
80:D181  16   8   TCD
80:D182  16   8   SEP #$30
80:D184   8   8   LDA $00
80:D186   8   8   BEQ $80:D197      ; Bypass an inactive slot.
80:D188   8   8   BPL $80:D18F      ; Positive active flags take the presentation-only branch.
80:D18A   8   8   JSR $D1B4         ; Negative active flags enter the dispatch prelude after the coordinate copies.
80:D18D   8   8   BRA $80:D197      ; Proceed to the mode check.
```

### 80:D18F

Check visibility and the scan flag without ticking skipped controllers.

```asm
; Source    M   X   Instruction       Interpretation
80:D18F   8   8   LDA $0E
80:D191   8   8   BPL $80:D197      ; Bypass presentation when bit 7 of +$0E is clear.
80:D193   8   8   JSL $00D859       ; Present only.
80:D197   8   8   LDA $1F26
80:D19A   8   8   BEQ $80:D169      ; Return to the ordinary mode check when $1F26 clears.
80:D19C   8   8   REP #$21
80:D19E  16   8   TDC
80:D19F  16   8   ADC #$0040        ; Advance by $40.
80:D1A2  16   8   CMP #$1518        ; Compare against $1518.
80:D1A5  16   8   BCC $80:D181
80:D1A7  16   8   SEP #$30
80:D1A9   8   8   RTS
```

### 03:DDC3

Set up the projectile and return without movement.

```asm
; Source    M   X   Instruction       Interpretation
03:DDC3   8   8   LDA $7F8247
03:DDC7   8   8   STA $18           ; Copy the parameter at $7F:8247.
03:DDC9   8   8   LDA $7F8347
03:DDCD   8   8   STA $11           ; Assign attributes from $7F:8347.
03:DDCF   8   8   STA $38           ; Keep a second copy for active updates.
03:DDD1   8   8   LDA #$35
03:DDD3   8   8   STA $16           ; Select group $35.
03:DDD5   8   8   LDA #$17
03:DDD7   8   8   JSL $08C690       ; Initialize sequence $17.
03:DDDB   8   8   LDA #$04
03:DDDD   8   8   STA $12           ; Set presentation selector 4.
03:DDDF   8   8   LDA #$03
03:DDE1   8   8   STA $28           ; Store 3 at +$28.
03:DDE3   8   8   LDA #$02
03:DDE5   8   8   STA $27           ; Initialize +$27 to 2.
03:DDE7   8   8   LDA #$01
03:DDE9   8   8   STA $26           ; Store 1 at +$26.
03:DDEB   8   8   STZ $30           ; Clear the contact gate.
03:DDED   8   8   LDA #$40
03:DDEF   8   8   STA $39           ; Set heading $40.
03:DDF1   8   8   STA $3A           ; Initialize its sector copy to the same value.
03:DDF3   8   8   REP #$20
03:DDF5  16   8   LDA #$E01C
03:DDF8  16   8   STA $20           ; Set the descriptor word to $E01C.
03:DDFA  16   8   SEP #$20
03:DDFC   8   8   LDA #$B4
03:DDFE   8   8   STA $3D           ; Seed 180 active updates.
03:DE00   8   8   LDA #$02
03:DE02   8   8   STA $01           ; Select primary state 2.
03:DE04   8   8   STZ $02           ; Select the initial turn action.
03:DE06   8   8   STZ $03           ; Clear its setup latch.
03:DE08   8   8   RTL               ; Return before any position integration.
```

### 03:DE09

Apply range, lifetime and environment gates before steering and contact.

```asm
; Source    M   X   Instruction       Interpretation
03:DE09   8   8   JSL $00D813       ; Check the camera-relative range X -64 to 319 and Y -64 to 287 before moving.
03:DE0D   8   8   BCS $03:DE56      ; Set carry goes directly to state 4 selection without the common effect call.
03:DE0F   8   8   DEC $3D           ; Decrement the remaining lifetime.
03:DE11   8   8   BEQ $03:DE52      ; The update reaching zero takes the effect path without movement.
03:DE13   8   8   STZ $29           ; Clear +$29.
03:DE15   8   8   STZ $2A           ; Clear +$2A.
03:DE17   8   8   JSL $08CB5C       ; Query the current position before steering.
03:DE1B   8   8   CMP #$33
03:DE1D   8   8   BCS $03:DE52      ; Unsigned results at least $33 terminate through the effect path.
03:DE1F   8   8   LDA $38
03:DE21   8   8   TSB $11           ; OR the saved attributes into the live byte.
03:DE23   8   8   LDA $39
03:DE25   8   8   AND #$F0          ; Mask the high nibble of the old heading.
03:DE27   8   8   STA $3A           ; Preserve the previous sector.
03:DE29   8   8   LDX $02
03:DE2B   8   8   JSR ($DE5B,X)     ; Select the initial turn or timed tracking action.
03:DE2E   8   8   LDA $39
03:DE30   8   8   AND #$F0
03:DE32   8   8   CMP $3A           ; Compare the new high nibble to the saved sector.
03:DE34   8   8   BEQ $03:DE39      ; Skip reselection if the sector is unchanged.
03:DE36   8   8   JSR $DEEC         ; Select a new sequence and orientation on sector changes.
03:DE39   8   8   JSR $DF09         ; Recompute speed and move even when the steering action returned immediately.
03:DE3C   8   8   JSL $08D79A       ; Sample weapon contact after motion.
03:DE40   8   8   BEQ $03:DE48      ; A zero result continues to the player test.
03:DE42   8   8   BMI $03:DE52      ; A negative result selects the terminal effect.
03:DE44   8   8   LDA #$0E
03:DE46   8   8   TRB $11           ; Positive results clear live attribute mask $0E, then still test the player.
03:DE48   8   8   JSL $08D752       ; Sample player contact.
03:DE4C   8   8   BNE $03:DE52      ; Any nonzero result requests the terminal effect.
03:DE4E   8   8   JML $00D859       ; Otherwise use the regular presentation window.
```

### 03:DE5F

Latch one initial heading increment from the spawn parameter.

```asm
; Source    M   X   Instruction       Interpretation
03:DE5F   8   8   LDX $03
03:DE61   8   8   BNE $03:DE6D      ; A set latch bypasses initialization.
03:DE63   8   8   LDX $0B           ; Use the byte parameter without an extra bounds check.
03:DE65   8   8   LDA $E026,X       ; The three producer values index steps +1, -1 and -2 in DB $06.
03:DE68   8   8   STA $3C           ; Record the step.
03:DE6A   8   8   INC $03           ; Set the latch.
03:DE6C   8   8   RTS               ; The first action call leaves the heading unchanged.
```

### 03:DE6D

Positive steps advance until the old angle enters $C0 through $FF.

```asm
; Source    M   X   Instruction       Interpretation
03:DE6D   8   8   LDA $3C           ; Read the signed step.
03:DE6F   8   8   BMI $03:DE7B      ; Negative increments use a different stopping interval.
03:DE71   8   8   LDA $39
03:DE73   8   8   BPL $03:DE83      ; A nonnegative angle still advances.
03:DE75   8   8   CMP #$C0
03:DE77   8   8   BCS $03:DE89      ; Unsigned angle at least $C0 selects timed tracking.
03:DE79   8   8   BRA $03:DE83      ; Angles $80 through $BF continue advancing.
```

### 03:DE7B

The negative step tests the opposite side of the $C0 boundary.

```asm
; Source    M   X   Instruction       Interpretation
03:DE7B   8   8   LDA $39
03:DE7D   8   8   BPL $03:DE83      ; Advance for a heading with clear sign bit.
03:DE7F   8   8   CMP #$C0          ; Compare negative headings to $C0.
03:DE81   8   8   BCC $03:DE89      ; Stop for $80 through $BF. Equality at $C0 still advances.
03:DE83   8   8   CLC               ; Clear carry for byte addition.
03:DE84   8   8   ADC $3C           ; Apply the signed increment modulo 256.
03:DE86   8   8   STA $39           ; Store the new heading.
03:DE88   8   8   RTS
```

### 03:DE89

Switch to periodic tracking without applying another step.

```asm
; Source    M   X   Instruction       Interpretation
03:DE89   8   8   LDA #$0F
03:DE8B   8   8   STA $37           ; Seed the tracker with 15.
03:DE8D   8   8   LDA #$02
03:DE8F   8   8   STA $02           ; Select action 2.
03:DE91   8   8   RTS               ; Return without a correction on this call.
```

### 03:DE92

Correct only on each fifteenth tracking action call.

```asm
; Source    M   X   Instruction       Interpretation
03:DE92   8   8   DEC $37           ; Decrement before testing.
03:DE94   8   8   BEQ $03:DE97      ; At zero recalculate the target and reload 15.
03:DE96   8   8   RTS               ; A nonzero result leaves the current heading alone.
```

### 03:DE97

Request a target bearing and cap the positive side of the signed error.

```asm
; Source    M   X   Instruction       Interpretation
03:DE97   8   8   LDA #$0F
03:DE99   8   8   STA $37           ; Reload the 15-call interval before computing a correction.
03:DE9B   8   8   REP #$20
03:DE9D  16   8   LDA $09DD         ; Read player integer X.
03:DEA0  16   8   SEC
03:DEA1  16   8   SBC $05           ; Form player X minus projectile X.
03:DEA3  16   8   STA $7F80         ; Supply the low word to the first command input.
03:DEA6  16   8   LDA $08
03:DEA8  16   8   SEC
03:DEA9  16   8   SBC $09E0         ; Form projectile Y minus player Y, reversing the vertical axis.
03:DEAC  16   8   STA $7F83         ; Supply the second input word.
03:DEAF  16   8   SEP #$20
03:DEB1   8   8   STZ $7F82         ; Clear the first upper byte.
03:DEB4   8   8   STZ $7F85         ; Clear the second upper byte.
03:DEB7   8   8   LDA #$02
03:DEB9   8   8   LDY #$1F          ; Select command $1F with A equal to 2.
03:DEBB   8   8   JSL $7E2683       ; Call the work RAM command bridge.
03:DEBF   8   8   REP #$20
03:DEC1  16   8   LDA $7F86         ; Read the returned word.
03:DEC4  16   8   LSR A             ; Shift right by one.
03:DEC5  16   8   AND #$00FF        ; Keep just an eight-bit heading.
03:DEC8  16   8   SEP #$20
03:DECA   8   8   STA $3B           ; Save the target.
03:DECC   8   8   SEC
03:DECD   8   8   SBC $39           ; Subtract current heading modulo 256.
03:DECF   8   8   BMI $03:DED9      ; Treat errors $80 through $FF as negative.
03:DED1   8   8   CMP #$20
03:DED3   8   8   BCC $03:DEDF      ; Keep small positive corrections.
03:DED5   8   8   LDA #$20          ; Clamp the positive side to $20.
03:DED7   8   8   BRA $03:DEDF      ; Merge with the signed addition.
```

### 03:DED9

Cap the negative side and wrap the corrected heading.

```asm
; Source    M   X   Instruction       Interpretation
03:DED9   8   8   CMP #$E0          ; Compare to the representation of -32.
03:DEDB   8   8   BCS $03:DEDF      ; Keep errors from -32 through -1.
03:DEDD   8   8   LDA #$E0          ; Clamp larger negative errors to -32, including the $80 tie.
03:DEDF   8   8   CLC               ; Clear carry.
03:DEE0   8   8   ADC $39           ; Add the correction to the old heading.
03:DEE2   8   8   STA $39           ; Save only the low byte.
03:DEE4   8   8   RTS
```

### 03:DEE5

Retire on the next actual primary state call.

```asm
; Source    M   X   Instruction       Interpretation
03:DEE5   8   8   DEC $1F59         ; Decrement the shared count without a prior zero test.
03:DEE8   8   8   JML $00DB67       ; Tail-call the release service which clears four words.
```

### 03:DEEC

Select a presentation row only after a change of sector.

```asm
; Source    M   X   Instruction       Interpretation
03:DEEC   8   8   PHP               ; Preserve the caller status.
03:DEED   8   8   SEP #$30
03:DEEF   8   8   LDA #$C0
03:DEF1   8   8   TRB $11           ; Clear orientation mask $C0 while retaining the lower bits.
03:DEF3   8   8   LDA $39           ; Read the heading.
03:DEF5   8   8   LSR A
03:DEF6   8   8   LSR A
03:DEF7   8   8   LSR A
03:DEF8   8   8   AND #$FE          ; Three right shifts and mask $FE produce twice the high nibble.
03:DEFA   8   8   TAX
03:DEFB   8   8   LDA $E02A,X       ; Read the second byte of the selected pair in data bank $06.
03:DEFE   8   8   TSB $11           ; Set the requested orientation.
03:DF00   8   8   LDA $E029,X       ; Read the sequence from the first byte.
03:DF03   8   8   JSL $08C690       ; Reset to that sequence.
03:DF07   8   8   PLP               ; Restore the incoming processor status.
```

### 03:DF08

Return from presentation row selection.

```asm
; Source    M   X   Instruction       Interpretation
03:DF08   8   8   RTS               ; Return with the caller widths.
```

### 03:DF09

Request velocity components for the current heading every moving update.

```asm
; Source    M   X   Instruction       Interpretation
03:DF09   8   8   PHP               ; Preserve caller flags.
03:DF0A   8   8   REP #$20
03:DF0C  16   8   SEP #$10
03:DF0E  16   8   LDA $39
03:DF10  16   8   AND #$00FF        ; Isolate the one-byte heading.
03:DF13  16   8   ASL A             ; Double to the input angle scale.
03:DF14  16   8   STA $7F80         ; Supply the angle word.
03:DF17  16   8   LDA #$0200
03:DF1A  16   8   STA $7F83         ; Supply magnitude $0200.
03:DF1D  16   8   SEP #$20
03:DF1F   8   8   STZ $7F82         ; Clear the first upper byte.
03:DF22   8   8   STZ $7F85         ; Clear the second upper byte.
03:DF25   8   8   LDA #$02
03:DF27   8   8   LDY #$10          ; Select command $10 with A equal to 2.
03:DF29   8   8   JSL $7E2683       ; Call the work RAM bridge.
03:DF2D   8   8   REP #$20
03:DF2F  16   8   LDA $7F86         ; Read the first returned word.
03:DF32  16   8   STA $1A           ; Assign horizontal velocity.
03:DF34  16   8   LDA $7F89
03:DF37  16   8   STA $1C           ; Assign vertical velocity from the second result.
03:DF39  16   8   SEP #$20
03:DF3B   8   8   JSL $00D9AF       ; Integrate signed X and subtract signed vertical speed from Y without acceleration.
03:DF3F   8   8   PLP               ; Restore the saved flags.
```

### 03:DF40

Return from the velocity update.

```asm
; Source    M   X   Instruction       Interpretation
03:DF40   8   8   RTS               ; Resume the active path at the weapon-contact test.
```

### 00:DB67

Check the terminal cleanup mask.

```asm
; Source    M   X   Instruction       Interpretation
00:DB67   8   8   REP #$20
00:DB69  16   8   STZ $00           ; Clear activation and primary state.
00:DB6B  16   8   STZ $02           ; Clear action and latch.
00:DB6D  16   8   STZ $0E           ; Clear status word.
00:DB6F  16   8   STZ $2C           ; Clear +$2C and +$2D. Heading and lifetime are reset only by the next initialization.
00:DB71  16   8   SEP #$20
00:DB73   8   8   RTL
```

### 03:DE52

Request an optional terminal effect, then mark the shot for retirement.

```asm
; Source    M   X   Instruction       Interpretation
03:DE52   8   8   JSL $08E0F0       ; Expiry, terrain and terminating contacts request an effect at the current position.
03:DE56   8   8   LDA #$04          ; An outer-range failure joins here and skips that request.
03:DE58   8   8   STA $01           ; Select primary state 4. No counter decrement occurs until the next full dispatch.
03:DE5A   8   8   RTL               ; Return without ordinary presentation.
```

### 08:E0F0

Identify what the projectile requests on an effect-producing exit.

```asm
; Source    M   X   Instruction       Interpretation
08:E0F0   8   8   PHP
08:E0F1   8   8   LDA #$23
08:E0F3   8   8   JSL $00851E       ; Issue command $23.
08:E0F7   8   8   REP #$20
08:E0F9  16   8   LDA $05
08:E0FB  16   8   STA $0000         ; Save the current integer X in absolute scratch.
08:E0FE  16   8   LDA $08
08:E100  16   8   STA $0002         ; Save integer Y.
08:E103  16   8   LDA #$0508
08:E106  16   8   STA $0004         ; Write group and parameter bytes 8 and 5 in scratch.
08:E109  16   8   BRA $08:E0BF      ; Continue through the common effect allocator.
```

### 08:E0BF

Confirm that a failed effect request cannot block state 4.

```asm
; Source    M   X   Instruction       Interpretation
08:E0BF   8   8   REP #$10
08:E0C1   8  16   SEP #$20
08:E0C3   8  16   JSL $00DA97       ; Request an independent $20-byte slot from the $1818 pool.
08:E0C7   8  16   BNE $08:E0EE      ; Failure bypasses the stores and restores the saved flags.
08:E0C9   8  16   INC $0000,X       ; Mark the effect active.
08:E0CC   8  16   LDA #$02
08:E0CE   8  16   STA $000A,X       ; Set local ID 2.
08:E0D1   8  16   LDA $0004
08:E0D4   8  16   STA $0016,X       ; Assign the group from scratch.
08:E0D7   8  16   LDA $0005
08:E0DA   8  16   STA $000B,X       ; Set the parameter from the next byte.
08:E0DD   8  16   STZ $0018,X       ; Clear its +$18 byte.
08:E0E0   8  16   REP #$20
08:E0E2  16  16   LDA $0000
08:E0E5  16  16   STA $0005,X       ; Copy integer X.
08:E0E8  16  16   LDA $0002
08:E0EB  16  16   STA $0008,X       ; Copy integer Y.
08:E0EE  16  16   PLP               ; Restore caller flags.
```

### 08:E0EF

Return from the optional effect service.

```asm
; Source    M   X   Instruction       Interpretation
08:E0EF   8   8   RTL               ; Both allocation results return through the same instruction.
```

### 03:9384

An active child with nonzero +$27 can service a projectile request.

```asm
; Source    M   X   Instruction       Interpretation
03:9384   8   8   SEP #$20          ; Select byte A.
03:9386   8   8   LDA $27           ; Test the firing part at +$27.
03:9388   8   8   BNE $03:938B      ; Nonzero proceeds to the parent check.
03:938A   8   8   RTS               ; Zero returns before allocation.
```

### 03:938B

Require request code 2 in the linked parent.

```asm
; Source    M   X   Instruction       Interpretation
03:938B   8   8   REP #$10          ; Widen indexes for the parent pointer.
03:938D   8  16   LDX $33           ; Read the parent address from part +$33.
03:938F   8  16   LDA $003B,X       ; Read its command at +$3B.
03:9392   8  16   CMP #$02
03:9394   8  16   BEQ $03:9397      ; Equality to 2 selects the firing path.
03:9396   8  16   RTS               ; Otherwise return without clearing the command.
```

### 03:9397

Normalize the signed shared counter before the refill loop.

```asm
; Source    M   X   Instruction       Interpretation
03:9397   8  16   SEP #$10          ; Restore byte indexes.
03:9399   8   8   LDA $1F59         ; Read the shared live count.
03:939C   8   8   BPL $03:93A0      ; Nonnegative values survive unchanged.
03:939E   8   8   LDA #$00          ; A negative byte is normalized to zero.
03:93A0   8   8   STA $1F59         ; Write the normalized count.
```

### 03:93A3

Fill available projectile slots until the shared count reaches three.

```asm
; Source    M   X   Instruction       Interpretation
03:93A3   8   8   SEP #$20
03:93A5   8   8   REP #$10          ; Select wide indexes on both the first byte-index path and the wide-index retry.
03:93A7   8  16   LDA $1F59         ; Read the current count.
03:93AA   8  16   CMP #$03
03:93AC   8  16   BCS $03:93EE      ; Stop when it is already at least 3.
03:93AE   8  16   JSL $00DB1C       ; Request a projectile slot.
03:93B2   8  16   BNE $03:93EE      ; On failure leave all successful earlier requests intact.
03:93B4   8  16   INC $0000,X       ; Increment the new activation byte.
03:93B7   8  16   LDA #$13
03:93B9   8  16   STA $000A,X       ; Assign projectile ID $13.
03:93BC   8  16   LDA $1F59
03:93BF   8  16   STA $000B,X       ; Store the current count as the parameter before incrementing it.
03:93C2   8  16   REP #$20
03:93C4  16  16   AND #$007F        ; Mask to seven bits and double for signed word offsets.
03:93C7  16  16   ASL A
03:93C8  16  16   TAY
03:93C9  16  16   LDA $CCEA,Y       ; Read the X offset from DB:$CCEA plus twice the count.
03:93CC  16  16   CLC
03:93CD  16  16   ADC $05           ; Add the integer X of the firing part.
03:93CF  16  16   STA $0005,X       ; Assign the resulting integer X.
03:93D2  16  16   LDA $08
03:93D4  16  16   SEC
03:93D5  16  16   SBC #$000F        ; Subtract 15 from the part integer Y.
03:93D8  16  16   STA $0008,X       ; Store the projectile integer Y.
03:93DB  16  16   STZ $0002,X       ; Clear both action and latch as one word.
03:93DE  16  16   SEP #$20
03:93E0   8  16   STZ $0001,X       ; Clear the primary state.
03:93E3   8  16   LDA #$13
03:93E5   8  16   JSL $00851E       ; Issue command $13.
03:93E9   8  16   INC $1F59         ; Increment the count only after successful allocation.
03:93EC   8  16   BRA $03:93A3      ; Repeat in the same call until full or blocked.
```

### 03:93EE

Acknowledge the request even when only a partial refill succeeded.

```asm
; Source    M   X   Instruction       Interpretation
03:93EE   8  16   REP #$10
03:93F0   8  16   LDX $33           ; Reload the parent pointer.
03:93F2   8  16   STZ $003B,X       ; Clear the parent command on capacity or allocation failure.
03:93F5   8  16   SEP #$10          ; Restore byte indexes.
03:93F7   8   8   RTS               ; Return to the firing part.
```

### 80:D211

Use the separate body directory to identify the firing part.

```asm
; Source    M   X   Instruction       Interpretation
80:D211   8   8   REP #$20
80:D213  16   8   LDA $05
80:D215  16   8   STA $22           ; Snapshot body X.
80:D217  16   8   LDA $08
80:D219  16   8   STA $24           ; Snapshot body Y.
80:D21B  16   8   SEP #$20
80:D21D   8   8   LDA #$80
80:D21F   8   8   TRB $0E           ; Clear the high status bit.
80:D221   8   8   LDA $0A           ; Read the body ID.
80:D223   8   8   ASL A             ; Double this selector.
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; Type 3 ID $2A selects $FB8E plus $54.
```

### 80:FD2C

Type 3 ID $2A firing part bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FD2C   8   8   JSL $0390C5       ; Enter the part controller in bank $03.
80:FD30   8   8   RTS               ; Resume the body scan.
```

### 03:90C5

Follow the active state of the firing part.

```asm
; Source    M   X   Instruction       Interpretation
03:90C5   8   8   LDX $01           ; Read its primary state.
03:90C7   8   8   JMP ($90CA,X)     ; State 2 selects the active request dispatcher.
```

### 07:D7A7

Reset the encounter count before creating the parts.

```asm
; Source    M   X   Instruction       Interpretation
07:D7A7   8   8   STZ $3B           ; Clear pending command.
07:D7A9   8   8   STZ $3C           ; Clear delay.
07:D7AB   8   8   LDA #$06
07:D7AD   8   8   STA $3F
07:D7AF   8   8   STZ $1F59         ; Clear the shared live count.
07:D7B2   8   8   LDA #$01
07:D7B4   8   8   STA $1F5C
07:D7B7   8   8   STZ $1F5D
07:D7BA   8   8   LDA #$02
07:D7BC   8   8   STA $02           ; Select the part-creation action.
07:D7BE   8   8   RTL
```

### 07:D7BF

Begin the body part allocation loop.

```asm
; Source    M   X   Instruction       Interpretation
07:D7BF   8   8   SEP #$20
07:D7C1   8   8   REP #$10
07:D7C3   8  16   LDA #$07
07:D7C5   8  16   STA $34           ; Start at subtype 7.
07:D7C7   8  16   JSL $00DAE5       ; Request a type 3 slot.
07:D7CB   8  16   BEQ $07:D7D0      ; Continue on success.
07:D7CD   8  16   SEP #$10
07:D7CF   8   8   RTL               ; Failure returns with earlier allocations retained.
```

### 07:D7D0

Connect each part to the body.

```asm
; Source    M   X   Instruction       Interpretation
07:D7D0   8  16   INC $0000,X
07:D7D3   8  16   LDA #$2A
07:D7D5   8  16   STA $000A,X       ; Assign body ID $2A.
07:D7D8   8  16   LDA $34
07:D7DA   8  16   STA $000B,X       ; Store the subtype.
07:D7DD   8  16   STZ $0001,X       ; Clear state.
07:D7E0   8  16   REP #$20
07:D7E2  16  16   STZ $0002,X       ; Clear action and phase.
07:D7E5  16  16   LDA $05
07:D7E7  16  16   STA $0005,X
07:D7EA  16  16   LDA $08
07:D7EC  16  16   STA $0008,X
07:D7EF  16  16   TDC
07:D7F0  16  16   STA $0033,X       ; Copy the parent address from D to part +$33.
07:D7F3  16  16   SEP #$20
07:D7F5   8  16   DEC $34
07:D7F7   8  16   BPL $07:D7C7      ; Repeat down to subtype zero.
```

### 07:D80E

Identify the producer of the parent firing command.

```asm
; Source    M   X   Instruction       Interpretation
07:D80E   8   8   LDA $3F
07:D810   8   8   BEQ $07:D833      ; A zero budget bypasses the command update.
07:D812   8   8   BMI $07:D833      ; Negative values also bypass it.
07:D814   8   8   JSR $DB13         ; Check the pending command before the body movement action.
07:D817   8   8   LDX $02
```

### 03:90E6

Identify the subtype that reaches the projectile action.

```asm
; Source    M   X   Instruction       Interpretation
03:90E6   8   8   LDA $0B           ; Read the child subtype.
03:90E8   8   8   ASL A
03:90E9   8   8   ASL A
03:90EA   8   8   ASL A
03:90EB   8   8   TAX               ; Three shifts select an eight-byte row in data bank $06.
03:90EC   8   8   REP #$20
03:90EE  16   8   LDA $CC5A,X       ; Read the row descriptor.
03:90F1  16   8   STA $20
03:90F3  16   8   SEP #$20
03:90F5   8   8   STZ $28
03:90F7   8   8   LDA #$03
03:90F9   8   8   STA $26
03:90FB   8   8   STZ $30
03:90FD   8   8   LDA $CC5C,X
03:9100   8   8   STA $27           ; Store the row health byte.
03:9102   8   8   LDA $CC5D,X
03:9105   8   8   STA $12
03:9107   8   8   LDA $CC60,X       ; Only subtype 2 supplies action 2 at $06:CC70.
03:910A   8   8   STA $02           ; Assign that action.
03:910C   8   8   LDA $CC5E,X
03:910F   8   8   JSL $08C690       ; Select the row sequence.
```

### 03:9132

Check the shutdown gate before the part can fire.

```asm
; Source    M   X   Instruction       Interpretation
03:9132   8   8   LDA $1F5A         ; Read the shared shutdown flag.
03:9135   8   8   BEQ $03:9160      ; Zero permits normal processing.
03:9137   8   8   LDA $02
03:9139   8   8   CMP #$08
03:913B   8   8   BNE $03:9155      ; A nonzero flag with firing action 2 skips to the state-4 setup.
```

### 03:9155

Nonzero shutdown flag suppresses further part actions.

```asm
; Source    M   X   Instruction       Interpretation
03:9155   8   8   LDA $35
03:9157   8   8   TSB $11
03:9159   8   8   LDA #$04
03:915B   8   8   STA $30
03:915D   8   8   STA $01           ; Select shutdown state 4.
03:915F   8   8   RTL               ; Return before action selection.
```

### 03:9487

The firing part copies the parent position before computing offsets.

```asm
; Source    M   X   Instruction       Interpretation
03:9487   8   8   REP #$30
03:9489  16  16   LDX $33           ; Load the parent pointer.
03:948B  16  16   LDA $0005,X
03:948E  16  16   STA $05           ; Copy integer X.
03:9490  16  16   LDA $0008,X
03:9493  16  16   STA $08           ; Copy integer Y.
03:9495  16  16   SEP #$30
03:9497   8   8   RTS
```

### 03:9160

Select the part action before contact processing.

```asm
; Source    M   X   Instruction       Interpretation
03:9160   8   8   JSR $9487         ; Copy body coordinates.
03:9163   8   8   LDA $35
03:9165   8   8   TSB $11
03:9167   8   8   LDX $02           ; Load the row action.
03:9169   8   8   JSR ($91A7,X)     ; Offset 2 selects the projectile producer.
03:916C   8   8   SEP #$30          ; Restore byte registers even on a wide-index return.
```

### 07:DB13

Hold any pending parent command.

```asm
; Source    M   X   Instruction       Interpretation
07:DB13   8   8   LDA $3B
07:DB15   8   8   BEQ $07:DB18      ; Zero checks the cooldown.
07:DB17   8   8   RTS               ; Otherwise wait for acknowledgement.
```

### 07:DB18

Delay another random choice.

```asm
; Source    M   X   Instruction       Interpretation
07:DB18   8   8   LDA $3C
07:DB1A   8   8   BEQ $07:DB20      ; Only zero on entry rolls again.
07:DB1C   8   8   DEC A
07:DB1D   8   8   STA $3C           ; Store the decremented timer.
07:DB1F   8   8   RTS
```

### 07:DB20

Choose the table by signed player X minus body X.

```asm
; Source    M   X   Instruction       Interpretation
07:DB20   8   8   REP #$20
07:DB22  16   8   LDA #$CB46
07:DB25  16   8   STA $3D           ; Default to $CB46.
07:DB27  16   8   LDA $09DD
07:DB2A  16   8   SEC
07:DB2B  16   8   SBC $05           ; Subtract body X.
07:DB2D  16   8   BMI $07:DB39      ; Test negative deltas separately.
07:DB2F  16   8   CMP #$0040
07:DB32  16   8   BCC $07:DB43      ; Keep default below 64.
07:DB34  16   8   LDA #$CB56        ; Select $CB56 from +64.
07:DB37  16   8   BRA $07:DB41      ; Save this choice.
```

### 07:DB39

Resolve a negative delta.

```asm
; Source    M   X   Instruction       Interpretation
07:DB39  16   8   CMP #$FFC0
07:DB3C  16   8   BCS $07:DB43      ; Keep default for -64 through -1.
07:DB3E  16   8   LDA #$CB36        ; Select $CB36 below -64.
07:DB41  16   8   STA $3D           ; Set the pointer.
```

### 07:DB43

Select a command.

```asm
; Source    M   X   Instruction       Interpretation
07:DB43  16   8   SEP #$30
07:DB45   8   8   JSL $08CB42       ; Get a random byte.
07:DB49   8   8   AND #$0F          ; Use its low nibble.
07:DB4B   8   8   TAY
07:DB4C   8   8   LDA ($3D),Y       ; Read a byte via DB and the indirect pointer.
07:DB4E   8   8   STA $3B           ; Publish the command. The firing part responds to 2.
07:DB50   8   8   BNE $07:DB56
07:DB52   8   8   LDA #$28
07:DB54   8   8   STA $3C           ; A zero choice defers another draw for 40 decrements.
07:DB56   8   8   RTS
```

### 80:FD27

Stage $03 event 14 parent bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FD27   8   8   JSL $07D762       ; Type 3 ID $29 invokes the parent controller.
80:FD2B   8   8   RTS               ; Return to the scan.
```

### 07:D762

Locate the active parent state.

```asm
; Source    M   X   Instruction       Interpretation
07:D762   8   8   LDX $01           ; Use the primary offset.
07:D764   8   8   JMP ($D767,X)     ; State 2 selects the budget and command checks.
```

## Sources

- `docs/parity/native-code/x2/x2-actor-cannon-driver.md`
- `docs/parity/native-code/x2/x2-actor-blecker.md`
- `docs/parity/native-code/x2/x2-actor-sea-canthller.md`
- `docs/parity/native-code/x2/x2-actor-chop-register.md`
- `docs/parity/native-code/x2/x2-item-tracer.md`

## Open questions

- The listing describes local controller calls. Wall-clock lifetime, target trajectories and actual hit outcomes have not been observed. The projectile pool is outside the directly placed families.
- The Cx4 interface is verified at the two command sites. Exact component rounding, angle conventions at coincident positions and the runtime contents of the $7E:2683 bridge remain outside this static review. Tables assume data bank $06.
- The normal heading progression assumes all earlier range, terrain and contact gates permit the update. Lifetime and correction timings count active state calls from one and exclude setup and terminal calls.
- The shared count tracks population without keeping a free-parameter bitmap. If one of three shots retires, the next refill uses parameter 2 regardless of which one was lost. Simultaneous shots can therefore reuse an increment and launch offset.
