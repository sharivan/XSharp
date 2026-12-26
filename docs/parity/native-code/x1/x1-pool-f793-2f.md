# X1 — Type 3 actor $69, hostile projectile $2F and the player-following effect $3F

X1 USA SHA1 449A00631208FBCC8D58209E66D0D488674B7FB1. Type 3 actor $69 caches aim before firing. The $1428 pool dispatches ID $2F through $80:F7F1. A local state runs before three global gates and the overlap call. A successful overlap requests a separate family 1 record at the player position. Only successful allocation changes the player state and retires the shot immediately. A failed allocation, skipped test or missed overlap lets the sequence advance and a presentation check determine retention. Effect $3F clears player state on the first negative timer result with $0C32 clear. With both retention guards satisfied and no other changes, this takes 301 countdown calls at one unit per call or 28 when $0BE3 is continuously nonzero.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Projectile in D | +$00 | 1 | Activation checked by the dispatcher. The allocator tests a word and therefore also requires zero primary state. | `80:D4AB`, `82:835D` |
| Projectile in D | +$0A | 1 | ID $2F doubled for the $F793 directory. The effect requested on contact uses a different pool. | `80:D4F9`, `80:D4FB`, `80:D4FD`, `88:DF11` |
| Projectile in D | +$22 | 4 | Ordinary scan copies integer X and Y here before the state update. | `80:D4ED`, `80:D4F1` |
| Low RAM | $0C16 | 1 | First gate suppressing player overlap while nonzero. | `88:84B7`, `88:84BA`, `84:9FEE`, `88:E370`, `84:A004` |
| Low RAM | $1F0C | 1 | Second nonzero gate bypasses contact without canceling the preceding state action. | `88:84BC`, `88:84BF` |
| Low RAM | $0C32 | 1 | Final nonzero gate before the player pointer is set up. | `88:84C1`, `88:84C4`, `88:E3CB`, `88:E3CE` |
| Projectile in D | +$01 | 1 | Unscaled primary offsets 0 and 2. Setup returns to the player checks without moving. State 2 integrates before those checks. | `88:84B0`, `88:84B2`, `88:852B`, `88:8539` |
| Projectile in D | +$04 | 3 | X fraction at +$04 followed by a two-byte integer. The creator writes the integer only. | `82:820D`, `82:8211`, `82:821E`, `80:D4EB` |
| Projectile in D | +$07 | 3 | Y fraction at +$07 followed by a two-byte integer. Vertical speed is subtracted. | `82:8223`, `82:8227`, `82:823A`, `80:D4EF` |
| Projectile in D | +$0E | 1 | Status bit 7 is cleared before dispatch. Presentation rejection clears this byte. The ordinary post-state path releases only a zero status. | `80:D4F7`, `82:80D6`, `82:80DD`, `88:8516`, `88:8518` |
| Projectile in D | +$20 | 2 | Overlap descriptor offset $C3FF. With data bank $86 the descriptor has signed offsets (0,0) and radii (8,8). The player uses its own descriptor. | `88:852F`, `88:8532`, `88:84C9` |
| Projectile in D | +$28 | 1 | Cleared once in initialization before the first overlap test. | `88:8536` |
| Player $0BA8 | +$02 | 2 | The player-state service writes $1E and zero to these neighboring bytes. It does not perform an HP subtraction in this path. | `84:9FE8`, `84:9FEB` |
| Player $0BA8 | +$05 | 2 | Integer player X copied into the effect on successful overlap and allocation. | `88:84F7`, `88:84FA` |
| Player $0BA8 | +$08 | 2 | Integer player Y copied to the effect when it is created. | `88:84FD`, `88:8500` |
| Effect in X | +$00 | 1 | The allocator requires a zero word. The projectile increments only the low activation byte. | `82:82D8`, `88:84DE` |
| Effect in X | +$0A | 1 | Family 1 selector $3F. The small pool has its own $F3CF directory. | `88:84E1`, `88:84E3` |
| Projectile in D | +$11 | 1 | Inherited attributes equal to producer +$11 OR +$34. These are passed to the effect on successful overlap. | `88:DF52`, `88:DF54`, `88:DF56`, `88:84EB`, `88:84ED` |
| Projectile in D | +$16 | 1 | Inherit the group from the firing actor, use it for sequence $0E and pass it to the effect for sequence $0D. | `88:DF4D`, `88:DF4F`, `88:8525`, `88:84E6`, `88:84E8`, `88:E383` |
| Projectile in D | +$18 | 1 | Second producer parameter passed through unchanged to family 1 ID $3F. | `88:DF59`, `88:DF5B`, `88:84F0`, `88:84F2` |
| Projectile in D | +$1A | 2 | Signed 8.8 X step copied from the firing actor. Added to the projectile position from the second update onward. | `88:DF41`, `88:DF43`, `82:820F` |
| Projectile in D | +$1C | 2 | Signed 8.8 Y step copied from the firing actor. Subtracted by the integrator. | `88:DF46`, `88:DF48`, `82:8225` |
| Firing actor in D | +$03 | 1 | Even offset 0 aims, 2 waits, 4 checks the sequence marker and 6 waits for completion. Failure to allocate leaves the producer in phase 4. | `88:DEAD`, `88:DEC3`, `88:DEF9`, `88:DF0D`, `88:DF60`, `88:DF6F` |
| Firing actor in D | +$0F | 1 | Bit zero permits the creation attempt. Bit 7 terminates phase 6 on a subsequent invocation. | `88:DF01`, `88:DF03`, `88:DF67`, `88:DF69` |
| Firing actor in D | +$11 | 1 | Bit 6 selects the horizontal spawn offset. Clear gives -24 and set gives +24. This is independent of the earlier direction calculation. | `88:DF19`, `88:DF1B`, `88:DF20`, `88:DF29` |
| Firing actor in D | +$3C | 4 | Cached signed X and Y steps. The actor samples the player position when aiming. At creation it copies those saved steps without aiming a second time. | `88:DEDB`, `88:DF41`, `88:DF43`, `88:DF46`, `88:DF48`, `88:DEEA` |
| Effect in D | +$01 | 1 | Even state offsets 0 and 2. Both states run before the checks that determine whether to retain the effect. | `88:E364`, `88:E366`, `88:E389` |
| Effect in D | +$1A | 2 | Countdown starting at $012C. Nonzero $0BE3 subtracts ten first. The normal decrement is one. Each test checks the sign bit, allowing a result of zero to survive. | `88:E39A`, `88:E3B7`, `88:E3BC`, `88:E3C0`, `88:E3C4` |
| Player $0BA8 | +$27 | 1 | Low seven health bits at $0BCF must be nonzero for the effect to continue. | `88:E369`, `88:E36C`, `88:E36E` |
| Player $0BA8 | +$3B | 1 | Any nonzero value at $0BE3 accelerates the effect countdown. The input source of this byte is separate from the timer logic. | `88:E3AD`, `88:E3B0`, `88:E3B7` |
| Firing actor in D | +$01 | 1 | Type 3 actor $69 primary offset 4 reaches the four-action dispatcher. | `88:DAD3`, `88:DAD5`, `88:DC8E` |
| Firing actor in D | +$02 | 1 | Action 2 calls the shot phases. The final phase restores action 4. | `88:DC8E`, `88:DC90`, `88:DF6D` |
| Firing actor in D | +$0C | 1 | Set to one after aiming. The next phase uses one decrement and a separate zero-on-entry transition before the first marker check. | `88:DEF0`, `88:DEF3`, `88:DEFE`, `88:DF71` |
| ROM data bank $86 | $EE37 | 128 | 32 signed (X,Y) word pairs, stride four. Each stored component is doubled. The negative path forces the top nibble high after shifting. | `88:DEC9`, `88:DECA`, `88:DECE`, `88:DEDD`, `88:DEEA` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D4B0` | `E9 D4` | `80` | `80:D4E9` | `80:D4AF` | Ordinary prelude before snapshot copies. |
| `80:D4CF` | `F3 D4` | `80` | `80:D4F3` | `80:D4CE` | Alternate entry after the copies. |
| `80:F7F1` | `DF F8` | `80` | `80:F8DF` | `80:D4FD` | Bank $80 table word $F793 plus twice ID $2F. |
| `80:F8E0` | `B0 84 88` | encoded | `88:84B0` | `80:F8DF` | Three-byte operand identifying the projectile controller. |
| `88:851F` | `23 85` | `88` | `88:8523` | `88:84B2` | State zero sets up the projectile. |
| `88:8521` | `39 85` | `88` | `88:8539` | `88:84B2` | State two updates the position. |
| `88:84CA` | `0E 9C 84` | encoded | `84:9C0E` | `88:84C9` | Overlap test called with X equal to $0BA8. |
| `88:84D0` | `D8 84` | `88` | `88:84D8` | `88:84CF` | Successful overlap enters the effect request with X wide. |
| `88:84D5` | `A3 83 82` | encoded | `82:83A3` | `88:84D4` | Immediate release following successful contact and effect creation. |
| `88:84D9` | `D3 82 82` | encoded | `82:82D3` | `88:84D8` | Allocate one family 1 slot. |
| `88:8506` | `E6 9F 84` | encoded | `84:9FE6` | `88:8505` | Set player +$02 and the gate byte to $1E. |
| `88:850A` | `D2 84` | `88` | `88:84D2` | `88:8509` | Jump after the player writes. |
| `88:850F` | `EA 8E 84` | encoded | `84:8EEA` | `88:850E` | Advance the current sequence. |
| `88:8513` | `B4 80 82` | encoded | `82:80B4` | `88:8512` | Camera-relative presentation. |
| `88:851B` | `A3 83 82` | encoded | `82:83A3` | `88:851A` | Ordinary release when presentation status is zero. |
| `88:8526` | `07 8F 84` | encoded | `84:8F07` | `88:8525` | Set sequence $0E. |
| `88:853A` | `0A 82 82` | encoded | `82:820A` | `88:8539` | Integrate the inherited velocity pair. |
| `80:F44D` | `86 F5` | `80` | `80:F586` | `80:D36F` | Family 1 ID $3F selects the word at $F3CF plus $7E. |
| `80:F587` | `64 E3 88` | encoded | `88:E364` | `80:F586` | Long call for the independently scheduled effect. |
| `88:E37D` | `81 E3` | `88` | `88:E381` | `88:E366` | Initial player-following state. |
| `88:E37F` | `9F E3` | `88` | `88:E39F` | `88:E366` | Follow the player and process the timer. |
| `88:E376` | `98 83 82` | encoded | `82:8398` | `88:E375` | Release the small effect. |
| `88:E37A` | `B4 80 82` | encoded | `82:80B4` | `88:E379` | Presentation for the retained effect. |
| `88:DEB3` | `BB DE` | `88` | `88:DEBB` | `88:DEAF` | Prepare the shot. |
| `88:DEB5` | `F3 DE` | `88` | `88:DEF3` | `88:DEAF` | Delay the request. |
| `88:DEB7` | `01 DF` | `88` | `88:DF01` | `88:DEAF` | Check the marker and attempt allocation. |
| `88:DEB9` | `67 DF` | `88` | `88:DF67` | `88:DEAF` | Return to the next action on sequence completion. |
| `88:DEC6` | `7C A0 84` | encoded | `84:A07C` | `88:DEC5` | Quantize the player direction at the beginning of the action. |
| `88:DF0A` | `58 83 82` | encoded | `82:8358` | `88:DF09` | Request a hostile projectile record. |
| `88:E3D1` | `FE 9F 84` | encoded | `84:9FFE` | `88:E3D0` | Reset the player when the effect countdown is negative and the gate permits it. |
| `80:F9C5` | `D4 FB` | `80` | `80:FBD4` | `80:D55A` | Type 3 ID $69 selects the body directory word at offset $D2. |
| `80:FBD5` | `D3 DA 88` | encoded | `88:DAD3` | `80:FBD4` | Firing actor long call. |
| `88:DADC` | `8E DC` | `88` | `88:DC8E` | `88:DAD5` | Primary state 4 of the firing actor. |
| `88:DD09` | `AD DE` | `88` | `88:DEAD` | `88:DC90` | Action 2 aims and fires the shot. |
| `88:DD0B` | `58 E0` | `88` | `88:E058` | `88:DC90` | Action 4 is selected after firing. |
| `83:E808` | `08 D8 88` | encoded | `88:D808` | `83:E807` | Actor $67 requests actor $69. |
| `88:D809` | `21 83 82` | encoded | `82:8321` | `88:D808` | Type 3 actor allocator. |
| `80:F9C1` | `CA FB` | `80` | `80:FBCA` | `80:D55A` | Placed type 3 $67. |
| `80:FBCB` | `E1 E7 83` | encoded | `83:E7E1` | `80:FBCA` | Long call for actor $67. |
| `83:E7E6` | `EC E7` | `83` | `83:E7EC` | `83:E7E3` | Encounter check. |
| `88:D66E` | `08 D8 88` | encoded | `88:D808` | `88:D66D` | Second call site for $69 creation. |
| `88:D542` | `61 D6` | `88` | `88:D661` | `88:D533` | Phase $0C request. |
| `88:E08C` | `86 90 84` | encoded | `84:9086` | `88:E08B` | Update the shared random state. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D4A3

Select the ordinary hostile projectile pool.

```asm
; Source    M   X   Instruction       Interpretation
80:D4A3   8   8   REP #$20
80:D4A5  16   8   LDA #$1428        ; Start at $1428.
80:D4A8  16   8   TCD               ; Point D at the current projectile.
80:D4A9  16   8   SEP #$30
80:D4AB   8   8   LDA $00
80:D4AD   8   8   BEQ $80:D4B2      ; Skip inactive slots.
80:D4AF   8   8   JSR $D4E9         ; Call the coordinate and dispatch prelude.
80:D4B2   8   8   REP #$21
80:D4B4  16   8   TDC
80:D4B5  16   8   ADC #$0040        ; Advance by $40.
80:D4B8  16   8   CMP #$1628        ; Stop at $1628 exclusive after eight slots.
80:D4BB  16   8   BCC $80:D4A8
80:D4BD  16   8   SEP #$30
80:D4BF   8   8   RTS
```

### 80:D4C0

Distinguish the alternate scan using the same directory.

```asm
; Source    M   X   Instruction       Interpretation
80:D4C0   8   8   REP #$20
80:D4C2  16   8   LDA #$1228        ; This scan starts at $1228.
80:D4C5  16   8   TCD
80:D4C6  16   8   SEP #$30
80:D4C8   8   8   LDA $00
80:D4CA   8   8   BEQ $80:D4DB      ; Inactive slots are skipped.
80:D4CC   8   8   BPL $80:D4D3      ; Positive active flags bypass the controller.
80:D4CE   8   8   JSR $D4F3         ; Negative flags enter the prelude after the coordinate copies.
80:D4D1   8   8   BRA $80:D4DB      ; Continue to the step logic.
```

### 80:D4E9

Save integer coordinates and resolve ID $2F in bank $80.

```asm
; Source    M   X   Instruction       Interpretation
80:D4E9   8   8   REP #$20
80:D4EB  16   8   LDA $05
80:D4ED  16   8   STA $22           ; Save integer X at +$22.
80:D4EF  16   8   LDA $08
80:D4F1  16   8   STA $24           ; Save integer Y at +$24.
80:D4F3  16   8   SEP #$20          ; The alternate scan enters here.
80:D4F5   8   8   LDA #$80
80:D4F7   8   8   TRB $0E           ; Clear status bit 7.
80:D4F9   8   8   LDA $0A           ; Read the local ID.
80:D4FB   8   8   ASL A             ; Double to a word offset.
80:D4FC   8   8   TAX
80:D4FD   8   8   JMP ($F793,X)     ; Index the program-bank table at $F793. ID $2F gives byte offset $5E.
```

### 80:F8DF

Bridge projectile $2F into bank $88.

```asm
; Source    M   X   Instruction       Interpretation
80:F8DF   8   8   JSL $8884B0       ; Long call with the selected slot in D.
80:F8E3   8   8   RTS               ; Return to the projectile loop.
```

### 88:84B0

Run the active state and then test for player overlap.

```asm
; Source    M   X   Instruction       Interpretation
88:84B0   8   8   LDX $01           ; Use the state byte as an unscaled table offset.
88:84B2   8   8   JSR ($851F,X)     ; The current state returns here before any blocking checks.
88:84B5   8   8   REP #$10          ; Select wide indexes for the player pointer.
88:84B7   8  16   LDA $0C16
88:84BA   8  16   BNE $88:850C      ; Nonzero $0C16 bypasses contact.
88:84BC   8  16   LDA $1F0C
88:84BF   8  16   BNE $88:850C      ; Nonzero $1F0C also bypasses contact.
88:84C1   8  16   LDA $0C32
88:84C4   8  16   BNE $88:850C      ; Require $0C32 to be zero as well.
88:84C6   8  16   LDX #$0BA8        ; Point X at the player record.
88:84C9   8  16   JSL $849C0E       ; Test the two records using the overlap service.
88:84CD   8  16   BCC $88:850C      ; Clear carry takes the ordinary sequence and presentation path.
88:84CF   8  16   JMP $84D8         ; Set carry requests the contact effect.
```

### 82:8358

Confirm that the creator allocates from the ordinary projectile pool.

```asm
; Source    M   X   Instruction       Interpretation
82:8358   8  16   REP #$30
82:835A  16  16   LDX #$1428        ; Begin a wide search at $1428.
82:835D  16  16   LDA $0000,X       ; Test the first word of each slot.
82:8360  16  16   BEQ $82:833B      ; A zero word returns with Z set and byte A, leaving X wide.
82:8362  16  16   TXA
82:8363  16  16   CLC
82:8364  16  16   ADC #$0040        ; Step $40 bytes.
82:8367  16  16   TAX
82:8368  16  16   CPX #$1628        ; Stop at $1628 exclusive.
82:836B  16  16   BCC $82:835D
82:836D  16  16   SEP #$20
82:836F   8  16   LDA #$01          ; Failure returns 1 with Z clear.
82:8371   8  16   RTL
```

### 80:D4D3

Advance the alternate scan over the wider address range.

```asm
; Source    M   X   Instruction       Interpretation
80:D4D3   8   8   LDA $0E
80:D4D5   8   8   BPL $80:D4DB      ; Bypass presentation unless the status bit is set.
80:D4D7   8   8   JSL $8280B4       ; Present without updating.
80:D4DB   8   8   REP #$21
80:D4DD  16   8   TDC
80:D4DE  16   8   ADC #$0040        ; Step by $40 bytes.
80:D4E1  16   8   CMP #$1628        ; Stop at $1628, covering both adjacent ranges.
80:D4E4  16   8   BCC $80:D4C5
80:D4E6  16   8   SEP #$30
80:D4E8   8   8   RTS
```

### 88:84D2

Retire after successful effect creation.

```asm
; Source    M   X   Instruction       Interpretation
88:84D2   8  16   SEP #$10          ; Restore byte indexes.
88:84D4   8   8   JML $8283A3       ; Tail-call the projectile release service.
```

### 88:84D8

Require a free family 1 slot before calling the player-state service.

```asm
; Source    M   X   Instruction       Interpretation
88:84D8   8  16   JSL $8282D3       ; Allocate one small effect slot.
88:84DC   8  16   BNE $88:850C      ; A failed allocation branches to ordinary presentation and bypasses the player writes.
88:84DE   8  16   INC $0000,X       ; Activate the returned slot.
88:84E1   8  16   LDA #$3F
88:84E3   8  16   STA $000A,X       ; Assign family 1 ID $3F.
88:84E6   8  16   LDA $16
88:84E8   8  16   STA $0016,X       ; Copy the projectile group.
88:84EB   8  16   LDA $11
88:84ED   8  16   STA $0011,X       ; Copy the live attributes.
88:84F0   8  16   LDA $18
88:84F2   8  16   STA $0018,X       ; Copy the secondary parameter.
88:84F5   8  16   REP #$20
88:84F7  16  16   LDA $0BAD         ; Read integer player X, independently of the projectile position.
88:84FA  16  16   STA $0005,X       ; Store effect X.
88:84FD  16  16   LDA $0BB0         ; Read integer player Y.
88:8500  16  16   STA $0008,X       ; Store effect Y.
88:8503  16  16   SEP #$20
88:8505   8  16   JSL $849FE6       ; Set the player state only after the new effect is committed.
88:8509   8  16   JMP $84D2         ; Jump to the immediate projectile release.
```

### 88:850C

Present after blocked contact, missed overlap or allocation failure.

```asm
; Source    M   X   Instruction       Interpretation
88:850C   8  16   SEP #$10          ; Restore byte indexes on all ordinary paths.
88:850E   8   8   JSL $848EEA       ; Advance the projectile sequence even on a failed impact allocation.
88:8512   8   8   JSL $8280B4       ; Check and present the current coordinates.
88:8516   8   8   LDA $0E           ; Read the resulting status.
88:8518   8   8   BNE $88:851E      ; A nonzero result retains the shot for another update.
88:851A   8   8   JSL $8283A3       ; Zero releases it here without changing the player state.
88:851E   8   8   RTL               ; Return to the bridge.
```

### 88:8523

Initialize the shot without integrating on the first update.

```asm
; Source    M   X   Instruction       Interpretation
88:8523   8   8   LDA #$0E
88:8525   8   8   JSL $848F07       ; Request sequence $0E using the inherited group.
88:8529   8   8   LDA #$02
88:852B   8   8   STA $01           ; Set primary state 2.
88:852D   8   8   REP #$20
88:852F  16   8   LDA #$C3FF
88:8532  16   8   STA $20           ; Set the collision descriptor word to $C3FF.
88:8534  16   8   SEP #$20
88:8536   8   8   STZ $28           ; Clear +$28.
88:8538   8   8   RTS               ; Return to the same-update gate and overlap checks.
```

### 88:8539

Primary state 2 integrates before testing player overlap.

```asm
; Source    M   X   Instruction       Interpretation
88:8539   8   8   JSL $82820A       ; Update both coordinates without acceleration.
88:853D   8   8   RTS               ; Return directly to the gate checks.
```

### 82:82D3

Identify the separate allocation pool for family 1 ID $3F.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8  16   REP #$30
82:82D5  16  16   LDX #$1928        ; Search from $1928.
82:82D8  16  16   LDA $0000,X       ; Check the activation and primary state word.
82:82DB  16  16   BEQ $82:833B      ; A free slot takes the same allocator success exit as the projectile request.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020        ; Advance by $20.
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08        ; Stop at $1D08 after 31 slots.
82:82E6  16  16   BCC $82:82D8
82:82E8  16  16   SEP #$20
82:82EA   8  16   LDA #$01          ; Return a nonzero byte when no free slot exists.
82:82EC   8  16   RTL
```

### 82:833B

Shared success return for both allocations.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set byte A and Z without narrowing X.
82:833D   8  16   RTL               ; Return the free record address in X.
```

### 82:83A3

Confirm the projectile release mask.

```asm
; Source    M   X   Instruction       Interpretation
82:83A3   8   8   REP #$20
82:83A5  16   8   STZ $00           ; Clear activation and primary state.
82:83A7  16   8   STZ $02           ; Clear actions and phases.
82:83A9  16   8   STZ $0E           ; Clear status and the adjacent byte.
82:83AB  16   8   STZ $2C           ; Clear the extra word at +$2C. The position and velocity words survive this cleanup.
82:83AD  16   8   SEP #$20
82:83AF   8   8   RTL
```

### 84:9FE6

Confirm the exact player changes on successful contact.

```asm
; Source    M   X   Instruction       Interpretation
84:9FE6   8   8   LDA #$1E
84:9FE8   8   8   STA $0BAA         ; Set player +$02 to $1E.
84:9FEB   8   8   STZ $0BAB         ; Clear player +$03.
84:9FEE   8   8   STA $0C16         ; Set the first overlap gate $0C16 to $1E.
84:9FF1   8   8   RTL
```

### 82:820A

Verify velocity signs and position fractions for the moving shot.

```asm
; Source    M   X   Instruction       Interpretation
82:820A   8   8   PHP               ; Save caller flags.
82:820B   8   8   REP #$21
82:820D  16   8   LDA $04
82:820F  16   8   ADC $1A           ; Add signed horizontal velocity to the fractional and low integer X bytes.
82:8211  16   8   STA $04
82:8213  16   8   SEP #$20
82:8215   8   8   LDA #$00
82:8217   8   8   BIT $1B           ; Test the sign of the high velocity byte.
82:8219   8   8   BPL $82:821C
82:821B   8   8   DEC A
82:821C   8   8   ADC $06
82:821E   8   8   STA $06           ; Propagate the signed carry into the high byte of X.
82:8220   8   8   REP #$20
82:8222  16   8   SEC
82:8223  16   8   LDA $07
82:8225  16   8   SBC $1C           ; Subtract signed vertical velocity from the fractional and low integer Y bytes.
82:8227  16   8   STA $07
82:8229  16   8   SEP #$20
82:822B   8   8   STZ $0000
82:822E   8   8   BIT $1D           ; Check vertical velocity sign for extension.
82:8230   8   8   BPL $82:8235
82:8232   8   8   DEC $0000
82:8235   8   8   LDA $09
82:8237   8   8   SBC $0000         ; Apply the borrow and sign extension.
82:823A   8   8   STA $09           ; Write the high byte of Y.
82:823C   8   8   PLP               ; Restore the entry flags.
```

### 82:823D

Return from the position integrator.

```asm
; Source    M   X   Instruction       Interpretation
82:823D   8   8   RTL               ; Return to the projectile state in bank $88.
```

### 82:80B4

Calculate the regular presentation window used for ordinary retention.

```asm
; Source    M   X   Instruction       Interpretation
82:80B4   8   8   REP #$20
82:80B6  16   8   SEC
82:80B7  16   8   LDA $05
82:80B9  16   8   SBC $1E4D         ; Subtract camera X.
82:80BC  16   8   CLC
82:80BD  16   8   ADC #$0020
82:80C0  16   8   CMP #$0140        ; Compare unsigned X plus 32 with 320.
82:80C3  16   8   BCS $82:80D4      ; Reject X values outside the local range -32 through 287.
82:80C5  16   8   SEC
82:80C6  16   8   LDA $08
82:80C8  16   8   SBC $1E50         ; Subtract camera Y.
82:80CB  16   8   CLC
82:80CC  16   8   ADC #$0010
82:80CF  16   8   CMP #$0100        ; Compare unsigned Y plus 16 against 256.
82:80D2  16   8   BCC $82:80D9      ; Accept Y values from -16 through 239.
82:80D4  16   8   SEP #$20
82:80D6   8   8   STZ $0E           ; Clear the status on either failed axis.
82:80D8   8   8   RTL               ; Return before presentation.
```

### 82:80D9

Set status when both coordinates pass.

```asm
; Source    M   X   Instruction       Interpretation
82:80D9  16   8   SEP #$20          ; Restore byte A.
82:80DB   8   8   LDA #$81
82:80DD   8   8   STA $0E           ; Write $81 before continuing into the presentation selector.
```

### 80:D35B

Confirm the family 1 directory for the newly created contact effect.

```asm
; Source    M   X   Instruction       Interpretation
80:D35B   8   8   REP #$20
80:D35D  16   8   LDA #$1928        ; Begin at $1928, matching the allocator.
80:D360  16   8   TCD
80:D361  16   8   SEP #$30
80:D363   8   8   LDA $00
80:D365   8   8   BEQ $80:D372      ; Skip inactive records.
80:D367   8   8   LDA #$80
80:D369   8   8   TRB $0E           ; Clear the high status bit.
80:D36B   8   8   LDA $0A           ; Read family 1 ID $3F.
80:D36D   8   8   ASL A
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; Program-bank word $F44D selects the effect bridge.
80:D372   8   8   REP #$21
80:D374  16   8   TDC
80:D375  16   8   ADC #$0020        ; Step one $20-byte record.
80:D378  16   8   CMP #$1D08        ; Stop before $1D08.
80:D37B  16   8   BCC $80:D360
80:D37D  16   8   SEP #$30
80:D37F   8   8   RTS
```

### 80:F586

Bridge family 1 ID $3F to its own controller.

```asm
; Source    M   X   Instruction       Interpretation
80:F586   8   8   JSL $88E364       ; The projectile creates this independently scheduled effect.
80:F58A   8   8   RTS               ; Return to the small-slot loop.
```

### 88:E364

Run the effect state before checking its two retention conditions.

```asm
; Source    M   X   Instruction       Interpretation
88:E364   8   8   LDX $01           ; Read the small effect state.
88:E366   8   8   JSR ($E37D,X)     ; Call its local subroutine.
88:E369   8   8   LDA $0BCF         ; Read the player health byte.
88:E36C   8   8   AND #$7F          ; Ignore its high bit.
88:E36E   8   8   BEQ $88:E375      ; A zero low-seven-bit value releases the effect.
88:E370   8   8   LDA $0C16         ; Check the player-state gate set by the projectile.
88:E373   8   8   BNE $88:E379      ; A nonzero gate with remaining health allows presentation.
88:E375   8   8   JML $828398       ; Otherwise clear this small slot.
```

### 88:E379

Present the player-following effect.

```asm
; Source    M   X   Instruction       Interpretation
88:E379   8   8   JML $8280B4       ; Tail-call regular presentation. This path contains no local test of the resulting status.
```

### 88:E381

The effect starts with a separate player-following countdown.

```asm
; Source    M   X   Instruction       Interpretation
88:E381   8   8   LDA #$0D
88:E383   8   8   JSL $848F07       ; Set sequence $0D on the inherited group.
88:E387   8   8   LDA #$02
88:E389   8   8   STA $01           ; Select effect state 2.
88:E38B   8   8   REP #$20
88:E38D  16   8   LDA $0BAD
88:E390  16   8   STA $05           ; Refresh integer X from the player.
88:E392  16   8   LDA $0BB0
88:E395  16   8   STA $08           ; Refresh integer Y from the player.
88:E397  16   8   LDA #$012C
88:E39A  16   8   STA $1A           ; Use +$1A as a 300-count word in this small slot.
88:E39C  16   8   SEP #$20
88:E39E   8   8   RTS               ; Return to the health and gate checks before the first decrement.
```

### 88:E39F

Refresh the effect position and consume the countdown.

```asm
; Source    M   X   Instruction       Interpretation
88:E39F   8   8   REP #$20
88:E3A1  16   8   LDA $0BAD
88:E3A4  16   8   STA $05           ; Track the current player integer X.
88:E3A6  16   8   LDA $0BB0
88:E3A9  16   8   STA $08           ; Track integer Y.
88:E3AB  16   8   SEP #$20
88:E3AD   8   8   LDA $0BE3
88:E3B0   8   8   BEQ $88:E3BE      ; A zero player byte $0BE3 skips the extra subtraction.
88:E3B2   8   8   REP #$20
88:E3B4  16   8   LDA $1A
88:E3B6  16   8   SEC
88:E3B7  16   8   SBC #$000A        ; Otherwise subtract ten as a word.
88:E3BA  16   8   STA $1A
88:E3BC  16   8   BMI $88:E3C9      ; A negative result expires immediately, skipping the ordinary decrement.
88:E3BE  16   8   REP #$20
88:E3C0  16   8   DEC $1A           ; Consume one unit on every other call.
88:E3C2  16   8   LDA $1A
88:E3C4  16   8   BMI $88:E3C9      ; Only a negative word expires. Zero survives this update.
88:E3C6  16   8   JMP $E3D7         ; A nonnegative result continues to the local sequence path.
```

### 88:DEAD

Select a firing phase by the producer substate.

```asm
; Source    M   X   Instruction       Interpretation
88:DEAD   8   8   LDX $03           ; Read +$03 in the main actor.
88:DEAF   8   8   JSR ($DEB3,X)     ; Call one of four local phases through bank $88.
88:DEB2   8   8   RTS               ; Return to the higher-level action.
```

### 88:DEBB

Aim once at the start of the firing action.

```asm
; Source    M   X   Instruction       Interpretation
88:DEBB   8   8   LDA #$01
88:DEBD   8   8   JSL $848F07       ; Request producer sequence 1.
88:DEC1   8   8   LDA #$02
88:DEC3   8   8   STA $03           ; Select phase 2.
88:DEC5   8   8   JSL $84A07C       ; Get an actor-to-player direction based on integer positions.
88:DEC9   8   8   ASL A
88:DECA   8   8   ASL A             ; Two shifts convert the returned sector to a four-byte row offset.
88:DECB   8   8   TAX
88:DECC   8   8   REP #$20
88:DECE  16   8   LDA $EE37,X       ; Read the signed X component from DB:$EE37 plus X.
88:DED1  16   8   BPL $88:DEDA      ; Nonnegative values take the short doubling path.
88:DED3  16   8   ASL A             ; Double a negative component.
88:DED4  16   8   ORA #$F000        ; Force the top nibble to $F.
88:DED7  16   8   JMP $DEDB         ; Merge at the velocity store.
```

### 88:DEDA

Cache both velocity words on the producer before the delay.

```asm
; Source    M   X   Instruction       Interpretation
88:DEDA  16   8   ASL A             ; Double nonnegative X.
88:DEDB  16   8   STA $3C           ; Store the signed projectile X step in the producer at +$3C.
88:DEDD  16   8   LDA $EE39,X       ; Read the signed Y component two bytes into the same row.
88:DEE0  16   8   BPL $88:DEE9      ; Use the short path for nonnegative values.
88:DEE2  16   8   ASL A             ; Double negative Y.
88:DEE3  16   8   ORA #$F000        ; Force the top nibble to $F.
88:DEE6  16   8   JMP $DEEA         ; Merge at the vertical step store.
```

### 88:DEF3

Wait for a zero-on-entry counter before polling the firing marker.

```asm
; Source    M   X   Instruction       Interpretation
88:DEF3   8   8   LDA $0C
88:DEF5   8   8   BNE $88:DEFE      ; Nonzero counter takes the decrement path.
88:DEF7   8   8   LDA #$04
88:DEF9   8   8   STA $03           ; Zero selects phase 4.
88:DEFB   8   8   JMP $DF00         ; Return without testing the marker in this invocation.
```

### 88:DEFE

Decrement the firing delay.

```asm
; Source    M   X   Instruction       Interpretation
88:DEFE   8   8   DEC $0C           ; Consume one delay unit.
88:DF00   8   8   RTS               ; Return even on the update that reaches zero.
```

### 88:DF01

Require the low sequence bit and a free projectile slot.

```asm
; Source    M   X   Instruction       Interpretation
88:DF01   8   8   LDA $0F           ; Read the current producer sequence status.
88:DF03   8   8   AND #$01          ; Isolate bit zero.
88:DF05   8   8   BEQ $88:DF62      ; Skip the request when the marker is absent.
88:DF07   8   8   REP #$10          ; Select wide indexes.
88:DF09   8  16   JSL $828358       ; Request an ordinary hostile projectile record.
88:DF0D   8  16   BNE $88:DF62      ; On failure leave phase 4 unchanged and advance the sequence.
88:DF0F   8  16   LDA #$2F
88:DF11   8  16   STA $000A,X       ; Assign ID $2F.
88:DF14   8  16   INC $0000,X       ; Activate the returned record.
88:DF17   8  16   REP #$20
88:DF19  16  16   LDA $11           ; Read a word starting at producer attributes.
88:DF1B  16  16   AND #$0040        ; Isolate bit 6 of the low byte.
88:DF1E  16  16   BNE $88:DF29      ; A set bit takes the positive X offset.
88:DF20  16  16   LDA #$FFE8        ; Otherwise use -24.
88:DF23  16  16   STA $0000         ; Save the signed offset in scratch.
88:DF26  16  16   JMP $DF2F         ; Merge at the position calculation.
```

### 88:DF29

Seed coordinates, velocities and appearance parameters only on success.

```asm
; Source    M   X   Instruction       Interpretation
88:DF29  16  16   LDA #$0018        ; Select +24 for bit 6 set.
88:DF2C  16  16   STA $0000         ; Save this offset.
88:DF2F  16  16   LDA $05
88:DF31  16  16   CLC
88:DF32  16  16   ADC $0000         ; Add the signed offset to current producer X.
88:DF35  16  16   STA $0005,X       ; Store integer projectile X.
88:DF38  16  16   LDA $08
88:DF3A  16  16   SEC
88:DF3B  16  16   SBC #$0007        ; Subtract 7 from current producer Y.
88:DF3E  16  16   STA $0008,X       ; Store integer projectile Y.
88:DF41  16  16   LDA $3C
88:DF43  16  16   STA $001A,X       ; Copy the earlier horizontal step at +$3C.
88:DF46  16  16   LDA $3E
88:DF48  16  16   STA $001C,X       ; Copy the earlier vertical step at +$3E.
88:DF4B  16  16   SEP #$20
88:DF4D   8  16   LDA $16
88:DF4F   8  16   STA $0016,X       ; Copy the producer group to the projectile.
88:DF52   8  16   LDA $11
88:DF54   8  16   ORA $34           ; Combine producer attributes with +$34.
88:DF56   8  16   STA $0011,X       ; Store the result in shot +$11.
88:DF59   8  16   LDA $18
88:DF5B   8  16   STA $0018,X       ; Copy the secondary parameter.
88:DF5E   8  16   LDA #$06
88:DF60   8  16   STA $03           ; Select phase 6 on the producer only after all the writes.
```

### 88:DF62

Advance the producer sequence on all marker paths.

```asm
; Source    M   X   Instruction       Interpretation
88:DF62   8   8   JSL $848EEA       ; This service preserves incoming flags. The no-marker path has short indexes while allocation paths have wide indexes.
88:DF66   8   8   RTS               ; Return without an additional allocation attempt.
```

### 88:DF67

End the firing action when sequence status becomes negative.

```asm
; Source    M   X   Instruction       Interpretation
88:DF67   8   8   LDA $0F
88:DF69   8   8   BPL $88:DF7E      ; A clear sign bit keeps advancing the current sequence.
88:DF6B   8   8   LDA #$04
88:DF6D   8   8   STA $02           ; A negative value selects producer action 4.
88:DF6F   8   8   STZ $03           ; Reset its phase.
88:DF71   8   8   LDA #$1E
88:DF73   8   8   STA $0C           ; Set the next delay to 30.
88:DF75   8   8   LDA #$00
88:DF77   8   8   JSL $848F07       ; Set sequence zero.
88:DF7B   8   8   JMP $DF82         ; Bypass the ordinary advance on this transition.
```

### 88:DF7E

Advance the producer sequence while awaiting completion.

```asm
; Source    M   X   Instruction       Interpretation
88:DF7E   8   8   JSL $848EEA       ; Advance the current sequence.
88:DF82   8   8   RTS               ; Return to the producer action wrapper.
```

### 88:E3C9

Process a negative effect countdown before the retention checks.

```asm
; Source    M   X   Instruction       Interpretation
88:E3C9  16   8   SEP #$20          ; Return to byte A.
88:E3CB   8   8   LDA $0C32
88:E3CE   8   8   BNE $88:E3D7      ; Nonzero $0C32 skips the player reset and takes the sequence path.
88:E3D0   8   8   JSL $849FFE       ; Otherwise clear the player-state bytes and $0C16.
88:E3D4   8   8   JMP $E3DD         ; Return to the wrapper without a separate sequence advance.
```

### 88:E3D7

Advance the sequence when unexpired or blocked from resetting the player.

```asm
; Source    M   X   Instruction       Interpretation
88:E3D7  16   8   SEP #$20          ; Normalize byte A on both entries.
88:E3D9   8   8   JSL $848EEA       ; Advance the current effect sequence.
88:E3DD   8   8   RTS               ; Recheck health and $0C16 in the wrapper.
```

### 84:9FFE

Player release called when the countdown expires with $0C32 clear.

```asm
; Source    M   X   Instruction       Interpretation
84:9FFE   8   8   STZ $0BAA         ; Clear player +$02.
84:A001   8   8   STZ $0BAB         ; Clear player +$03.
84:A004   8   8   STZ $0C16         ; Clear $0C16, so the subsequent effect guard releases the effect.
84:A007   8   8   RTL
```

### 88:DEE9

Complete the velocity cache and seed the one-count delay.

```asm
; Source    M   X   Instruction       Interpretation
88:DEE9  16   8   ASL A             ; Double nonnegative Y.
88:DEEA  16   8   STA $3E           ; Store the vertical step at producer +$3E.
88:DEEC  16   8   SEP #$20
88:DEEE   8   8   LDA #$01
88:DEF0   8   8   STA $0C           ; Set the byte counter to one.
88:DEF2   8   8   RTS               ; Return before the first delay update.
```

### 80:D546

Identify the independent type 3 dispatch for the producer.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Save actor integer X.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24           ; Save actor integer Y.
80:D550  16   8   SEP #$20
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear status bit 7.
80:D556   8   8   LDA $0A           ; Read the type 3 actor ID.
80:D558   8   8   ASL A             ; Double for its directory.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Actor $69 selects $80:F9C5 in the $F8F3 table.
```

### 80:FBD4

Type 3 $69 long-call bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FBD4   8   8   JSL $88DAD3       ; Enter the firing actor controller.
80:FBD8   8   8   RTS               ; Return to the body scan.
```

### 88:DAD3

Actor $69 primary dispatch.

```asm
; Source    M   X   Instruction       Interpretation
88:DAD3   8   8   LDX $01           ; Read the main actor state.
88:DAD5   8   8   JMP ($DAD8,X)     ; State 4 selects the action dispatcher at $DC8E.
```

### 88:DC8E

Select the main actor action before its contact handling.

```asm
; Source    M   X   Instruction       Interpretation
88:DC8E   8   8   LDX $02           ; Read producer +$02.
88:DC90   8   8   JSR ($DD07,X)     ; Action 2 selects the four-phase shot sequence at $DEAD.
```

### 83:E7EC

Follow an encounter request for the firing actor.

```asm
; Source    M   X   Instruction       Interpretation
83:E7EC   8   8   LDA $1F7D         ; The placed actor $67 checks encounter progress.
83:E7EF   8   8   CMP #$03
83:E7F1   8   8   BEQ $83:E80B      ; State 3 releases the caller.
83:E7F3   8   8   CMP #$02
83:E7F5   8   8   BNE $83:E80F      ; Only progress 2 reaches the requests on this branch.
83:E7F7   8   8   REP #$20
83:E7F9  16   8   LDA #$0A80
83:E7FC  16   8   STA $1E5E         ; Set $1E5E and $1E60 to $0A80.
83:E7FF  16   8   STA $1E60
83:E802  16   8   SEP #$20
83:E804   8   8   JSR $EF1F         ; First request actor $66.
83:E807   8   8   JSL $88D808       ; Separately request actor $69.
83:E80B   8   8   JML $828398       ; Retire the original actor after the requests.
```

### 88:D808

Allocate actor $69 in the main body pool.

```asm
; Source    M   X   Instruction       Interpretation
88:D808   8   8   JSL $828321       ; Request a $40-byte slot through the type 3 allocator.
```

### 88:D80C

Initialize the actor only on allocation success.

```asm
; Source    M   X   Instruction       Interpretation
88:D80C   8  16   BNE $88:D824      ; Failure returns without creating the actor.
88:D80E   8  16   INC $0000,X       ; Activate the returned record.
88:D811   8  16   LDA #$69
88:D813   8  16   STA $000A,X       ; Set ID $69.
88:D816   8  16   REP #$20
88:D818  16  16   LDA #$0B30
88:D81B  16  16   STA $0005,X       ; Set integer X $0B30.
88:D81E  16  16   LDA #$059B
88:D821  16  16   STA $0008,X       ; Set integer Y $059B.
88:D824  16  16   SEP #$30          ; Restore byte widths on both paths.
88:D826   8   8   RTL
```

### 84:A07C

Determine the exact coordinates sampled by the firing actor.

```asm
; Source    M   X   Instruction       Interpretation
84:A07C   8   8   PHP
84:A07D   8   8   REP #$20
84:A07F  16   8   LDA $05
84:A081  16   8   STA $0000         ; Save actor integer X in scratch.
84:A084  16   8   LDA $08
84:A086  16   8   STA $0002         ; Save actor integer Y.
84:A089  16   8   LDA $0BAD
84:A08C  16   8   STA $0004         ; Save player integer X.
84:A08F  16   8   LDA $0BB0
84:A092  16   8   STA $0006         ; Save player integer Y.
84:A095  16   8   BRA $84:A09A      ; Continue to the direction quantizer.
```

### 80:FBCA

Placed type 3 actor $67.

```asm
; Source    M   X   Instruction       Interpretation
80:FBCA   8   8   JSL $83E7E1       ; Stage $09 index 48 at (2864,1422) uses this bridge.
80:FBCE   8   8   RTS
```

### 83:E7E1

Check the placed actor initial state.

```asm
; Source    M   X   Instruction       Interpretation
83:E7E1   8   8   LDX $01
83:E7E3   8   8   JMP ($E7E6,X)     ; Offset zero selects the encounter check.
```

### 88:D661

Second call site for the same actor request.

```asm
; Source    M   X   Instruction       Interpretation
88:D661   8   8   LDA $0040         ; Wait for $0040 to clear.
88:D664   8   8   BNE $88:D671
88:D666   8   8   LDA #$08
88:D668   8   8   STA $03
88:D66A   8   8   INC $1F42
88:D66D   8   8   JSL $88D808       ; Request actor $69 through the same allocator.
88:D671   8   8   RTS
```

### 88:E058

Action 4 waits before selecting a new attack.

```asm
; Source    M   X   Instruction       Interpretation
88:E058   8   8   REP #$20
88:E05A  16   8   LDA #$D820
88:E05D  16   8   STA $20           ; Restore descriptor $D820.
88:E05F  16   8   SEP #$20
88:E061   8   8   JSL $879ED4
88:E065   8   8   LDA $0C
88:E067   8   8   BEQ $88:E06E      ; Zero permits selection.
88:E069   8   8   DEC $0C           ; Otherwise decrement and skip selection.
88:E06B   8   8   JMP $E0EE
```

### 88:E06E

Suppress firing while the first player gate is set.

```asm
; Source    M   X   Instruction       Interpretation
88:E06E   8   8   LDA $0C16
88:E071   8   8   BEQ $88:E076      ; Zero permits the distance calculation.
88:E073   8   8   JMP $E0DF         ; Nonzero selects a different action.
```

### 88:E0CD

Commit to firing.

```asm
; Source    M   X   Instruction       Interpretation
88:E0CD   8   8   LDA #$02
88:E0CF   8   8   STA $02           ; Set action 2.
88:E0D1   8   8   STZ $03           ; Reset its phase for aiming.
88:E0D3   8   8   JMP $E0EE         ; Jump to the sequence advance.
```

### 88:E076

The first selector takes a negated separation into the sign test.

```asm
; Source    M   X   Instruction       Interpretation
88:E076   8   8   REP #$20
88:E078  16   8   LDA $0BAD
88:E07B  16   8   SEC
88:E07C  16   8   SBC $05           ; Subtract actor X from player X.
88:E07E  16   8   BCC $88:E084      ; A borrow keeps the negative difference.
88:E080  16   8   EOR #$FFFF        ; Otherwise negate it, producing minus the unsigned separation modulo $10000.
88:E083  16   8   INC A
88:E084  16   8   CMP #$0050
88:E087  16   8   BPL $88:E09E      ; Branch on N clear after comparing with 80. For every separation through 32688 this falls through, including values above 80.
88:E089  16   8   SEP #$20
88:E08B   8   8   JSL $849086       ; Draw a byte.
88:E08F   8   8   AND #$07          ; Retain three low bits.
88:E091   8   8   BEQ $88:E0DF
88:E093   8   8   CMP #$01
88:E095   8   8   BEQ $88:E0E6
88:E097   8   8   CMP #$05
88:E099   8   8   BMI $88:E0D6      ; Values 2 through 4 select action 6.
88:E09B   8   8   JMP $E0CD         ; Values 5 through 7 select firing.
```

### 88:E09E

Second selector compares the same word with 160.

```asm
; Source    M   X   Instruction       Interpretation
88:E09E  16   8   REP #$20
88:E0A0  16   8   CMP #$00A0
88:E0A3  16   8   BPL $88:E0BA      ; N clear selects the last branch.
88:E0A5  16   8   SEP #$20
88:E0A7   8   8   JSL $849086
88:E0AB   8   8   AND #$07
88:E0AD   8   8   BEQ $88:E0E6
88:E0AF   8   8   CMP #$04
88:E0B1   8   8   BMI $88:E0CD      ; After excluding zero, low bits 1 through 3 select firing.
88:E0B3   8   8   CMP #$06
88:E0B5   8   8   BMI $88:E0D6
88:E0B7   8   8   JMP $E0DF
```

### 88:E0BA

Last selector.

```asm
; Source    M   X   Instruction       Interpretation
88:E0BA  16   8   SEP #$20
88:E0BC   8   8   JSL $849086
88:E0C0   8   8   AND #$07
88:E0C2   8   8   CMP #$02
88:E0C4   8   8   BMI $88:E0CD      ; Low bits 0 and 1 select firing.
88:E0C6   8   8   CMP #$04
88:E0C8   8   8   BMI $88:E0D6
88:E0CA   8   8   JMP $E0DF
```

### 88:E0D6

Select a competing action.

```asm
; Source    M   X   Instruction       Interpretation
88:E0D6   8   8   LDA #$06
88:E0D8   8   8   STA $02           ; Set action 6.
88:E0DA   8   8   STZ $03           ; Reset phase.
88:E0DC   8   8   JMP $E0EE
```

### 88:E0DF

Set the alternate action-zero flag.

```asm
; Source    M   X   Instruction       Interpretation
88:E0DF   8   8   LDA #$01
88:E0E1   8   8   STA $38           ; Mark +$38.
88:E0E3   8   8   JMP $E0E8
```

### 88:E0E6

Action zero and the shared sequence advance.

```asm
; Source    M   X   Instruction       Interpretation
88:E0E6   8   8   STZ $38
88:E0E8   8   8   LDA #$00
88:E0EA   8   8   STA $02           ; Select action zero.
88:E0EC   8   8   STZ $03
88:E0EE   8   8   JSL $848EEA       ; Advance the sequence after all choices.
88:E0F2   8   8   RTS
```

### 88:D531

Actor $66 request path.

```asm
; Source    M   X   Instruction       Interpretation
88:D531   8   8   LDX $03
88:D533   8   8   JMP ($D536,X)     ; Phase $0C selects the other caller of $D808.
```

## Sources

- `docs/parity/native-code/x1/x1-actor-amenhopper.md`
- `docs/parity/native-code/x1/x1-actor-armor-soldier.md`
- `docs/parity/native-code/x1/x1-actor-lift-cannon.md`
- `docs/parity/native-code/x1/x1-actor-compressor.md`
- `docs/parity/native-code/x1/x1-event-0c.md`
- `docs/parity/native-code/x1/x1-actor-batton-m501.md`
- `docs/parity/native-code/x1/x1-actor-sky-claw.md`
- `docs/parity/native-code/x1/x1-actor-batton-bone.md`

## Open questions

- The projectile pool has no directly placed family. The listing follows a producer and the host dispatch. It does not establish an observed player contact, effect lifetime in real time or full encounter timing.
- An uninterrupted countdown is a local timing example. The health and $0C16 checks can end the effect earlier. A nonzero $0C32 suppresses the timeout reset. The controller reads the full $0BE3 byte, so the extra subtraction is not restricted to one button.
- The producer writes only integer positions, the two speed words and selected parameters. It does not explicitly clear the projectile fractions or every status field. An allocator success only guarantees the first word was zero.
- Creation and release are verified local branches. The actor introduction, competing actions and precise availability of free slots in a live encounter were not replayed. The same actor setup is also requested at $88:D66D.
