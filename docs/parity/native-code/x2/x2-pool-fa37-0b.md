# X2 — Crystal Snail burst, capture latch and escape timing

X2 USA 637079014421563283CDED6AEAA0604597B2E33C. Projectile ID $0B is local to the eight-slot $FA37 table and has no separate level event. Crystal Snail is type 3 $1D at stage 06 index 125 and stage $0C index 2. A single random pattern selects up to three shots in reverse row order. An active shot runs its state, attempts contact if the shared capture latch is clear, optionally sweeps terrain and finally requests display. The latch feeds back into two boss decisions. During airborne capture, player Y receives the projectile integer Y before the next motion update. Even the second landing performs a final integration after entering hold. Only newly asserted input bits spend escape counts. Program-bank $80 labels use the LoROM mirror of $00. Absolute tables assume DBR $06. The ordinary scan snapshots integer positions before dispatch. With $1F26 active an alternate pass restricts logic to negative activity bytes. The burst sets activity to one, so freshly activated shots skip logic there. Neither the projectile clear routine nor the muzzle or flight setup resets fractional position bytes. Fractional carryover on slot reuse is therefore possible.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low RAM | $1318 through $1517 | 512 | Eight $40-byte records. Allocation tests a zero leading word. The scan uses the activity byte. | `00:DB1E`, `00:DB21`, `00:DB28`, `00:DB2C`, `80:D15C`, `80:D162`, `80:D171`, `80:D174` |
| Boss direct page | +$39 | 1 | Copied flags. BIT on the word at +$38 reads bit six here to select a muzzle offset of plus or minus 37. | `07:BEE5`, `07:BEEF`, `07:BEF1` |
| Boss direct page | +$02 | 1 | Selector six takes priority during capture, subject to the timer override. | `07:B6FC`, `07:B6FF`, `07:B71B` |
| Boss direct page | +$33 | 1 | Decision timer spent after the capture test. It reloads to thirty and may override the immediate choice. | `07:B703`, `07:B709`, `07:B711`, `07:B717` |
| Boss direct page | +$34 | 1 | Local direction compared with the adjusted or unadjusted scratch direction according to the capture latch and +$35. | `07:B932`, `07:B93A`, `07:B94B` |
| Low RAM | $0000 | 1 | Burst row offset zero, four, eight or twelve. Reused as scratch for the facing bit during capture. | `07:BED1`, `07:BF08`, `02:DB29`, `02:DB30` |
| ROM assuming DBR $06 | $C634 | 16 | Four records at stride four. Ordinals two through zero select directions (2,1,0), (3,2,1), (0,3,2) or (1,0,3). The final $FF of each record is skipped. | `07:BED4`, `07:BF0C`, `07:BF14` |
| ROM assuming DBR $06 | $DEE8 | 16 | Four pairs of horizontal magnitude and upward velocity in units of 1/256 pixel per update. The pairs are (256,1024), (512,768), (768,512) and (1280,256). | `02:D9E7`, `02:D9E8`, `02:D9F5` |
| ROM assuming DBR $06 | $DEF8 | 4 | One unsigned acceleration byte per selector, all sixteen. | `02:DA01`, `02:DA03` |
| Projectile direct page | +$00 | 1 | The burst activates the slot by incrementing the leading zero. Retirement clears activity and phase together. | `07:BEDD`, `80:D162`, `00:DB69` |
| Projectile direct page | +$01 | 1 | Main phase offsets zero for initialization, two for active and four for cleanup. | `02:D9AD`, `02:D9CA`, `02:DA88`, `02:DC14` |
| Projectile direct page | +$02 | 1 | Active offsets zero for flight, two for floor, four and six for walls, eight for capture and ten for shatter. | `02:DA24`, `02:DA36`, `02:DC1B`, `02:DB0B`, `02:DBCF` |
| Projectile direct page | +$03 | 1 | Single-use impact latch or nested capture step zero, two, four or six. | `02:DA38`, `02:DB11`, `02:DB20`, `02:DB7B`, `02:DBA1`, `02:DC1D` |
| Projectile direct page | +$05 | 2 | Integer X. Wall offsets and the hold nudge affect only the low byte, unlike the initial muzzle and player copies. | `07:BEF8`, `02:DABB`, `02:DAE0`, `02:DB3E`, `02:DBBE`, `02:DBC7` |
| Projectile direct page | +$08 | 2 | Integer Y. Floor impact adds eight to its low byte. Bounce reads the word before integration for the player anchor. | `07:BEFD`, `02:DA96`, `02:DB43`, `02:DBAB` |
| Projectile direct page | +$0A | 1 | ID $0B within the $FA37 projectile table. | `07:BEE2`, `80:D1BA` |
| Projectile direct page | +$0B | 1 | Direction zero to three. Scales by four for the velocity pair and by one for acceleration. | `07:BF0F`, `02:D9E0`, `02:DA01` |
| Projectile direct page | +$0F | 1 | Marker sign controls impact retirement and completion of the growth script. | `02:DA9F`, `02:DAC4`, `02:DAE9`, `02:DB53` |
| Projectile direct page | +$11 | 1 | Combined flags. Facing bit six signs horizontal velocity, changes on wall contact and adopts the player bit on capture. | `07:BEE7`, `02:D9DA`, `02:D9EB`, `02:DAB4`, `02:DAD9`, `02:DB33` |
| Projectile direct page | +$1A | 2 | Signed horizontal speed, cleared before the first airborne bounce. | `02:D9F3`, `02:DB6D`, `00:D930`, `00:D936` |
| Projectile direct page | +$1C | 2 | Signed upward speed. The airborne path starts at zero and applies a logical half of the negated word on rebound. The post-motion limit changes only the high byte. | `02:D9F8`, `02:DB6F`, `02:DB97`, `02:DC2A`, `00:D922`, `00:D928` |
| Projectile direct page | +$1E | 1 | Unsigned vertical acceleration sixteen in flight and 64 during capture. | `02:DA06`, `02:DB37`, `00:D91D`, `00:D91F` |
| Projectile direct page | +$1F | 1 | Horizontal acceleration is zero throughout this controller. | `02:DA08`, `00:D92B`, `00:D92D` |
| Projectile direct page | +$20 | 2 | Data-bank descriptor offset $DEDE during flight and $A153 after attachment. | `02:D9FA`, `02:D9FD`, `02:DB45`, `02:DB48` |
| Projectile direct page | +$26 | 1 | Direct damage initialized to zero. | `02:DA0E` |
| Projectile direct page | +$27 | 1 | Contact eligibility starts at two. Capture and terrain impact both disable it. Zero causes an immediate no-contact return. | `02:D9CC`, `02:DA3F`, `02:DC1F`, `08:D754`, `08:D756` |
| Projectile direct page | +$28 | 1 | Response byte initialized with group $30 and cleared on capture. | `02:DA18`, `02:DA3D` |
| Projectile direct page | +$2B | 1 | Terrain results from the previous sweep. Ground bit two takes precedence over wall bits zero and one. | `02:DA0A`, `02:DA5D`, `02:DA5F`, `02:DA68`, `02:DA71`, `02:DB65`, `02:DB82` |
| Projectile direct page | +$37 | 1 | Nonzero suppresses the sweep on impact or hold. The value need not be one. The second landing writes fifty. | `02:DA0C`, `02:DA45`, `02:DC21`, `02:DB22`, `02:DB63`, `02:DB77`, `02:DBA7` |
| Projectile direct page | +$38 | 1 | Two airborne landings or fifty hold inputs according to the nested step. The second landing immediately reloads fifty. | `02:DB61`, `02:DB75`, `02:DB9B`, `02:DBA5`, `02:DBC9` |
| Projectile direct page | +$39 | 1 | Initial lifetime 240. Only a free movement update spends a count. | `02:DA12`, `02:DA82` |
| Low RAM | $1F55 | 1 | Shared capture latch. Active contact publishes eight. Interrupt and escape clear it. Other shots skip capture while the boss decision and direction adjustment both consult the latch. | `02:DA29`, `02:DA3A`, `02:DB0D`, `02:DBD1`, `07:B6E2`, `07:B92D` |
| Low RAM | $1F36 | 1 | A nonzero value breaks capture before the nested step. | `02:DAF6`, `02:DAF9` |
| Low RAM | $09FF | 1 | Player HP low seven bits. Zero forces interrupted capture. | `02:DAFB`, `02:DAFE`, `02:DB00` |
| Low RAM | $09DA | 1 | Player state $0E interrupts capture. | `02:DB02`, `02:DB05`, `02:DB07` |
| Low RAM | $09DD | 2 | Player integer X. Attachment and each hold update copy this word into the trap. | `02:DB3B`, `02:DBBB` |
| Low RAM | $09E0 | 2 | Player integer Y read on attachment and written from crystal Y before airborne movement. | `02:DB40`, `02:DBAD`, `02:DBB2` |
| Low RAM | $0A12 | 2 | Word of newly asserted mapped inputs. Any nonzero word spends exactly one count even if multiple bits are set. | `02:DBC0`, `02:DBC5`, `02:DBC9` |
| Low RAM | $0A07 | 1 | Capture request sets this byte to eight. | `08:DBCB` |
| Low RAM | $0A7B | 1 | Player state request $96 on capture or $88 on successful escape. | `08:DBD0`, `08:DC5A` |
| Low RAM | $0A7D | 1 | Both request helpers clear bit seven. | `08:DBD5`, `08:DC5F` |
| Low RAM | $1E8A | 1 | The landing request writes thirty and raises bit one at $1E88. | `02:DB88`, `02:DB8A`, `08:DFB5`, `08:DFC6` |
| Small object at X | +$0A | 1 | Shatter allocates up to nine ID $2B slots in a separate pool at $1818 with stride $20. | `00:DA99`, `00:DAA3`, `02:DBDB`, `02:DBDE`, `02:DBE2`, `02:DBE9`, `02:DC0E` |
| Small object at X | +$0B | 1 | A single random bit per admitted fragment selects $B4 or $B5. | `02:DBEC`, `02:DBF0`, `02:DBF3`, `02:DBF5`, `02:DBF7` |
| Projectile direct page | +$04 | 1 | Fractional X participates in 24-bit integration. The reviewed cleanup and muzzle writes leave it untouched. | `00:D9B2`, `00:D9B4`, `00:D9B6`, `00:D9C1`, `00:D9C3`, `07:BEF8` |
| Projectile direct page | +$07 | 1 | Fractional Y participates in signed velocity subtraction and survives integer-only attachment. | `00:D9C8`, `00:D9CA`, `00:D9CC`, `00:D9DC`, `00:D9DF`, `02:DB43` |
| Projectile direct page | +$22 | 4 | Two previous integer coordinates, X then Y, saved by normal dispatch only. Alternate negative slots enter after both writes. | `80:D1AE`, `80:D1B2`, `80:D18A` |
| Low RAM | $1F26 | 1 | Switch between ordinary processing and the sign-gated alternate scan at each slot boundary. | `80:D169`, `80:D16C`, `80:D197`, `80:D19A` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `02:D9B2` | `B8 D9` | `02` | `02:D9B8` | `02:D9AF` | Test material at the spawn point. Program-bank word at byte offset $00. |
| `02:D9B4` | `24 DA` | `02` | `02:DA24` | `02:D9AF` | Active state, contact, terrain and display in order. Program-bank word at byte offset $02. |
| `02:D9B6` | `17 DC` | `02` | `02:DC17` | `02:D9AF` | Projectile retirement. Program-bank word at byte offset $04. |
| `02:DA51` | `5D DA` | `02` | `02:DA5D` | `02:DA26` | Flight first tests the previous ground flag. Program-bank word at byte offset $00. |
| `02:DA53` | `8B DA` | `02` | `02:DA8B` | `02:DA26` | Floor impact. Program-bank word at byte offset $02. |
| `02:DA55` | `AC DA` | `02` | `02:DAAC` | `02:DA26` | First wall impact. Program-bank word at byte offset $04. |
| `02:DA57` | `D1 DA` | `02` | `02:DAD1` | `02:DA26` | Opposite wall impact. Program-bank word at byte offset $06. |
| `02:DA59` | `F6 DA` | `02` | `02:DAF6` | `02:DA26` | Check for interrupted capture before every nested state. Program-bank word at byte offset $08. |
| `02:DA5B` | `D9 DB` | `02` | `02:DBD9` | `02:DA26` | Shatter into small-pool fragments. Program-bank word at byte offset $0A. |
| `02:DB16` | `1E DB` | `02` | `02:DB1E` | `02:DB13` | Attach to the player. Program-bank word at byte offset $00. |
| `02:DB18` | `53 DB` | `02` | `02:DB53` | `02:DB13` | Choose hold or bounce at the growth marker. Program-bank word at byte offset $02. |
| `02:DB1A` | `82 DB` | `02` | `02:DB82` | `02:DB13` | Bounce and update the player anchor. Program-bank word at byte offset $04. |
| `02:DB1C` | `B9 DB` | `02` | `02:DBB9` | `02:DB13` | Follow X and spend newly pressed input edges. Program-bank word at byte offset $06. |
| `80:D167` | `AA D1` | `80` | `80:D1AA` | `80:D166` | Projectile ID dispatch. |
| `80:FAD0` | `AD D9 02` | encoded | `02:D9AD` | `80:FACF` | Main projectile phase dispatch. |
| `07:BAA9` | `C7 BE` | `07` | `07:BEC7` | `07:BAA8` | Choose a four-byte row and attempt up to three projectile allocations. |
| `07:BED8` | `1C DB 00` | encoded | `00:DB1C` | `07:BED7` | Bounded projectile allocation. |
| `02:D9C5` | `67 DB 00` | encoded | `00:DB67` | `02:D9C4` | Clear projectile state. |
| `02:DA2F` | `52 D7 08` | encoded | `08:D752` | `02:DA2E` | Check contact eligibility. |
| `02:DA42` | `C6 DB 08` | encoded | `08:DBC6` | `02:DA41` | Request player capture. |
| `02:DA66` | `1B DC` | `02` | `02:DC1B` | `02:DA65` | Enter the selected impact mode. |
| `02:DA6F` | `1B DC` | `02` | `02:DC1B` | `02:DA6E` | Enter the selected impact mode. |
| `02:DA78` | `1B DC` | `02` | `02:DC1B` | `02:DA77` | Enter the selected impact mode. |
| `02:DA7B` | `19 D9 00` | encoded | `00:D919` | `02:DA7A` | Apply unsigned byte accelerations to signed velocity words. |
| `02:DB8B` | `A9 DF 08` | encoded | `08:DFA9` | `02:DB8A` | Set up a landing shake. |
| `02:DBB3` | `19 D9 00` | encoded | `00:D919` | `02:DBB2` | Apply unsigned byte accelerations to signed velocity words. |
| `02:DBB7` | `24 DC` | `02` | `02:DC24` | `02:DBB6` | Bound downward speed after integration. |
| `02:DBD5` | `55 DC 08` | encoded | `08:DC55` | `02:DBD4` | Request release after fifty input edges. |
| `02:DBDF` | `97 DA 00` | encoded | `00:DA97` | `02:DBDE` | Allocate one of forty small-object records. |
| `02:DC18` | `67 DB 00` | encoded | `00:DB67` | `02:DC17` | Clear projectile state. |
| `80:FA4D` | `CF FA` | `80` | `80:FACF` | `80:D1BE` | Trap projectile veneer. Program-bank word at byte offset $16. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D15A

Scan the projectile records.

```asm
; Source    M   X   Instruction       Interpretation
80:D15A   8   8   REP #$20
80:D15C  16   8   LDA #$1318        ; Select the first of eight slots.
80:D15F  16   8   TCD               ; TCD makes this slot the direct page.
80:D160  16   8   SEP #$30          ; Restore both byte widths.
80:D162   8   8   LDA $00
80:D164   8   8   BEQ $80:D169      ; Skip inactive slots.
80:D166   8   8   JSR $D1AA         ; Dispatch the current projectile.
80:D169   8   8   LDA $1F26
80:D16C   8   8   BNE $80:D197      ; The global gate can divert the rest of the pass.
80:D16E   8   8   REP #$21
80:D170  16   8   TDC
80:D171  16   8   ADC #$0040        ; Step through $40-byte records.
80:D174  16   8   CMP #$1518
80:D177  16   8   BCC $80:D15F      ; Loop below $1518.
80:D179  16   8   SEP #$30
80:D17B   8   8   RTS
```

### 80:D1AA

Projectile ID dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D1AA   8   8   REP #$20
80:D1AC  16   8   LDA $05
80:D1AE  16   8   STA $22           ; Save the previous integer X for terrain resolution.
80:D1B0  16   8   LDA $08
80:D1B2  16   8   STA $24           ; Save integer Y.
80:D1B4  16   8   SEP #$20
80:D1B6   8   8   LDA #$80
80:D1B8   8   8   TRB $0E           ; Clear bit seven of the previous display byte.
80:D1BA   8   8   LDA $0A           ; Load the projectile ID.
80:D1BC   8   8   ASL A
80:D1BD   8   8   TAX
80:D1BE   8   8   JMP ($FA37,X)     ; Index the word table by twice the ID.
```

### 80:FACF

Trap projectile veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:FACF   8   8   JSL $02D9AD       ; Call the bank $02 controller and return to the slot scan.
80:FAD3   8   8   RTS
```

### 07:BA97

Boss attack marker.

```asm
; Source    M   X   Instruction       Interpretation
07:BA97   8   8   BIT $0F
07:BA99   8   8   BVS $07:BAA2      ; Bit six takes priority over bit seven and triggers the burst.
07:BA9B   8   8   BPL $07:BAAB      ; Without bit seven simply advance the script.
07:BA9D   8   8   STZ $02           ; The remaining terminal case resets the boss action and substate.
07:BA9F   8   8   STZ $03
07:BAA1   8   8   RTS
```

### 07:BAA2

Issue the shot request before allocation.

```asm
; Source    M   X   Instruction       Interpretation
07:BAA2   8   8   LDA #$42
07:BAA4   8   8   JSL $00851E       ; Notify the shared service even when the projectile pool is full.
07:BAA8   8   8   JSR $BEC7         ; Call the burst constructor once.
07:BAAB   8   8   JSL $08C673       ; Advance the boss script after the burst.
07:BAAF   8   8   RTS
```

### 07:BEC7

Choose a four-byte row and attempt up to three projectile allocations.

```asm
; Source    M   X   Instruction       Interpretation
07:BEC7   8   8   REP #$10          ; Widen indexes to retain both slot address and ordinal.
07:BEC9   8  16   JSL $08CB42       ; One random draw covers this entire burst.
07:BECD   8  16   AND #$03          ; Keep the low two bits.
07:BECF   8  16   ASL A
07:BED0   8  16   ASL A
07:BED1   8  16   STA $0000         ; Save four times the pattern in absolute scratch.
07:BED4   8  16   LDY #$0002        ; Start at row byte two, skipping byte three.
07:BED7   8  16   JSL $00DB1C       ; Request a $40-byte projectile slot. A returns narrow and X wide.
07:BEDB   8  16   BNE $07:BF16      ; Stop at the first failed allocation without rolling back earlier shots.
07:BEDD   8  16   INC $0000,X       ; Mark the slot active.
07:BEE0   8  16   LDA #$0B
07:BEE2   8  16   STA $000A,X       ; Set ID $0B.
07:BEE5   8  16   LDA $39
07:BEE7   8  16   STA $0011,X       ; Copy caller flags from +$39.
07:BEEA   8  16   REP #$21
07:BEEC  16  16   LDA #$FFDB
07:BEEF  16  16   BIT $38           ; Word BIT sees facing in bit six of the high byte at +$39.
07:BEF1  16  16   BVC $07:BEF6      ; If clear keep -37 pixels, else use +37.
07:BEF3  16  16   LDA #$0025
07:BEF6  16  16   ADC $05
07:BEF8  16  16   STA $0005,X       ; Store the muzzle X word.
07:BEFB  16  16   LDA $08
07:BEFD  16  16   STA $0008,X       ; Copy the boss integer Y.
07:BF00  16  16   SEP #$20
07:BF02   8  16   PHY               ; Save the ordinal.
07:BF03   8  16   LDA #$00
07:BF05   8  16   XBA               ; Zero the hidden accumulator high byte before transferring into wide Y.
07:BF06   8  16   TYA
07:BF07   8  16   CLC
07:BF08   8  16   ADC $0000
07:BF0B   8  16   TAY               ; Index the row by pattern base plus current ordinal.
07:BF0C   8  16   LDA $C634,Y       ; Fetch a direction selector, zero to three.
07:BF0F   8  16   STA $000B,X       ; Store the projectile subtype.
07:BF12   8  16   PLY
07:BF13   8  16   DEY
07:BF14   8  16   BPL $07:BED7      ; Iterate downward through zero.
07:BF16   8  16   SEP #$10          ; Restore byte indexes on both exits.
07:BF18   8   8   RTS
```

### 00:DB1C

Bounded projectile allocation.

```asm
; Source    M   X   Instruction       Interpretation
00:DB1C   8  16   REP #$30          ; Widen both register classes.
00:DB1E  16  16   LDX #$1318        ; Start at $1318.
00:DB21  16  16   LDA $0000,X       ; Require a zero leading word for a free slot.
00:DB24  16  16   BEQ $00:DAFF      ; The shared success path retains X and sets Z.
00:DB26  16  16   TXA
00:DB27  16  16   CLC
00:DB28  16  16   ADC #$0040        ; Advance one record.
00:DB2B  16  16   TAX
00:DB2C  16  16   CPX #$1518
00:DB2F  16  16   BCC $00:DB21      ; Stop at $1518 exclusive.
00:DB31  16  16   SEP #$20
00:DB33   8  16   LDA #$01          ; On exhaustion return one with Z clear.
00:DB35   8  16   RTL
```

### 00:DAFF

Return the free projectile slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set M and Z while leaving X wide.
00:DB01   8  16   RTL
```

### 02:D9AD

Main projectile phase dispatch.

```asm
; Source    M   X   Instruction       Interpretation
02:D9AD   8   8   LDX $01
02:D9AF   8   8   JMP ($D9B2,X)     ; Use offsets 0, 2 and 4 as byte offsets into the three program-bank words.
```

### 02:D9B8

Test material at the spawn point.

```asm
; Source    M   X   Instruction       Interpretation
02:D9B8   8   8   STZ $29           ; Clear both contact sample offsets.
02:D9BA   8   8   STZ $2A
02:D9BC   8   8   JSL $08CB5C       ; Read material at the current center.
02:D9C0   8   8   CMP #$33
02:D9C2   8   8   BCC $02:D9C8      ; Only unsigned values below $33 enter flight initialization.
02:D9C4   8   8   JML $00DB67       ; Remove immediately on rejection.
```

### 02:D9C8

Initialize a flying trap.

```asm
; Source    M   X   Instruction       Interpretation
02:D9C8   8   8   LDA #$02
02:D9CA   8   8   STA $01           ; Select active phase two.
02:D9CC   8   8   STA $27           ; Set the contact eligibility byte to two.
02:D9CE   8   8   LDA $7F8230
02:D9D2   8   8   STA $18           ; Store the shared selector byte.
02:D9D4   8   8   LDA $7F8330
02:D9D8   8   8   ORA $11
02:D9DA   8   8   STA $11           ; Combine common flags with the inherited facing.
02:D9DC   8   8   STZ $12           ; Clear display class.
02:D9DE   8   8   REP #$20
02:D9E0  16   8   LDA $0B
02:D9E2  16   8   AND #$00FF
02:D9E5  16   8   ASL A
02:D9E6  16   8   ASL A
02:D9E7  16   8   TAX               ; Twice-shifted subtype indexes a four-byte velocity row.
02:D9E8  16   8   LDA $DEE8,X       ; Read horizontal speed magnitude.
02:D9EB  16   8   BIT $10
02:D9ED  16   8   BVS $02:D9F3      ; Facing set preserves positive speed. Otherwise negate the word.
02:D9EF  16   8   EOR #$FFFF
02:D9F2  16   8   INC A
02:D9F3  16   8   STA $1A           ; Save signed horizontal velocity.
02:D9F5  16   8   LDA $DEEA,X
02:D9F8  16   8   STA $1C           ; Save native upward velocity.
02:D9FA  16   8   LDA #$DEDE
02:D9FD  16   8   STA $20           ; Use the flight descriptor at DBR:$DEDE.
02:D9FF  16   8   SEP #$20
02:DA01   8   8   LDX $0B
02:DA03   8   8   LDA $DEF8,X       ; Read the acceleration byte from the same direction index.
02:DA06   8   8   STA $1E           ; All four entries give sixteen.
02:DA08   8   8   STZ $1F           ; Clear horizontal acceleration, contact flags, terrain suppression and direct damage.
02:DA0A   8   8   STZ $2B
02:DA0C   8   8   STZ $37
02:DA0E   8   8   STZ $26
02:DA10   8   8   LDA #$F0
02:DA12   8   8   STA $39           ; Arm a 240-move lifetime.
02:DA14   8   8   LDA #$30
02:DA16   8   8   STA $16           ; Set group $30.
02:DA18   8   8   STA $28           ; Write the same value to the response byte.
02:DA1A   8   8   LDA #$00
02:DA1C   8   8   JSL $08C690       ; Start script zero.
02:DA20   8   8   JML $00D859       ; Request display without integrating on this visit.
```

### 02:DA24

Active state, contact, terrain and display in order.

```asm
; Source    M   X   Instruction       Interpretation
02:DA24   8   8   LDX $02
02:DA26   8   8   JSR ($DA51,X)     ; Execute one of six handlers before the contact checks.
02:DA29   8   8   LDA $1F55
02:DA2C   8   8   BNE $02:DA45      ; A nonzero global latch skips further capture attempts.
02:DA2E   8   8   JSL $08D752       ; Test contact. The helper also requires nonzero +$27.
02:DA32   8   8   BEQ $02:DA45      ; No accepted hit leaves the current state alone.
02:DA34   8   8   LDA #$08
02:DA36   8   8   STA $02           ; Select capture mode eight.
02:DA38   8   8   STZ $03           ; Reset the capture substate.
02:DA3A   8   8   STA $1F55         ; Publish eight in the shared latch.
02:DA3D   8   8   STZ $28           ; Clear the response byte and contact eligibility.
02:DA3F   8   8   STZ $27
02:DA41   8   8   JSL $08DBC6       ; Request player capture.
02:DA45   8   8   LDA $37
02:DA47   8   8   BNE $02:DA4D      ; Suppress terrain while +$37 is nonzero.
02:DA49   8   8   JSL $08CD5E       ; Update terrain after the state and contact logic.
02:DA4D   8   8   JML $00D859       ; Request display last.
```

### 02:DA5D

Flight first tests the previous ground flag.

```asm
; Source    M   X   Instruction       Interpretation
02:DA5D   8   8   LDA $2B
02:DA5F   8   8   BIT #$04
02:DA61   8   8   BEQ $02:DA68      ; A clear ground bit permits wall tests.
02:DA63   8   8   LDA #$02
02:DA65   8   8   JMP $DC1B         ; Floor selects mode two, winning ties against walls.
```

### 02:DA68

Inspect the first wall bit.

```asm
; Source    M   X   Instruction       Interpretation
02:DA68   8   8   BIT #$01
02:DA6A   8   8   BEQ $02:DA71      ; If absent test the remaining side.
02:DA6C   8   8   LDA #$04
02:DA6E   8   8   JMP $DC1B         ; Bit zero selects mode four.
```

### 02:DA71

Inspect the second wall bit.

```asm
; Source    M   X   Instruction       Interpretation
02:DA71   8   8   BIT #$02
02:DA73   8   8   BEQ $02:DA7A      ; No collision allows free motion.
02:DA75   8   8   LDA #$06
02:DA77   8   8   JMP $DC1B         ; Bit one selects mode six.
```

### 02:DA7A

Free flight.

```asm
; Source    M   X   Instruction       Interpretation
02:DA7A   8   8   JSL $00D919       ; Subtract acceleration before integrating both velocity words.
02:DA7E   8   8   JSL $08C673       ; Advance the script.
02:DA82   8   8   DEC $39           ; Spend exactly one lifetime count on this path.
02:DA84   8   8   BNE $02:DA8A      ; Continue while nonzero.
02:DA86   8   8   LDA #$04
02:DA88   8   8   STA $01           ; Select main phase four on exhaustion.
02:DA8A   8   8   RTS
```

### 02:DC1B

Enter the selected impact mode.

```asm
; Source    M   X   Instruction       Interpretation
02:DC1B   8   8   STA $02           ; Save mode two, four or six.
02:DC1D   8   8   STZ $03           ; Reset the local impact latch.
02:DC1F   8   8   STZ $27           ; Disable capture eligibility.
02:DC21   8   8   INC $37           ; Set terrain suppression. Position correction waits until the next dispatch.
02:DC23   8   8   RTS
```

### 02:DA8B

Floor impact.

```asm
; Source    M   X   Instruction       Interpretation
02:DA8B   8   8   LDX $03
02:DA8D   8   8   BNE $02:DA9F      ; Subsequent visits inspect the marker.
02:DA8F   8   8   INC $03           ; Mark the first visit complete.
02:DA91   8   8   LDA $08
02:DA93   8   8   CLC
02:DA94   8   8   ADC #$08
02:DA96   8   8   STA $08           ; Add eight to integer Y low byte only, leaving $09 unchanged.
02:DA98   8   8   LDA #$02
02:DA9A   8   8   JSL $08C690       ; Start script two.
02:DA9E   8   8   RTS
```

### 02:DA9F

Floor impact lifetime.

```asm
; Source    M   X   Instruction       Interpretation
02:DA9F   8   8   LDA $0F
02:DAA1   8   8   BPL $02:DAA7      ; Nonterminal markers only advance the script.
02:DAA3   8   8   LDA #$04
02:DAA5   8   8   STA $01           ; A terminal marker selects retirement.
02:DAA7   8   8   JSL $08C673       ; Advance even after choosing retirement.
02:DAAB   8   8   RTS
```

### 02:DAAC

First wall impact.

```asm
; Source    M   X   Instruction       Interpretation
02:DAAC   8   8   LDX $03
02:DAAE   8   8   BNE $02:DAC4      ; Branch on later visits.
02:DAB0   8   8   INC $03           ; Mark setup complete.
02:DAB2   8   8   LDA #$40
02:DAB4   8   8   TSB $11           ; Set facing bit six.
02:DAB6   8   8   LDA $05
02:DAB8   8   8   CLC
02:DAB9   8   8   ADC #$08
02:DABB   8   8   STA $05           ; Add eight to integer X low byte without carry propagation.
02:DABD   8   8   LDA #$03
02:DABF   8   8   JSL $08C690       ; Start script three.
02:DAC3   8   8   RTS
```

### 02:DAC4

First wall lifetime.

```asm
; Source    M   X   Instruction       Interpretation
02:DAC4   8   8   LDA $0F
02:DAC6   8   8   BPL $02:DACC      ; Nonnegative markers continue.
02:DAC8   8   8   LDA #$04
02:DACA   8   8   STA $01           ; Mark retirement on a negative marker.
02:DACC   8   8   JSL $08C673       ; Advance the current script.
02:DAD0   8   8   RTS
```

### 02:DAD1

Opposite wall impact.

```asm
; Source    M   X   Instruction       Interpretation
02:DAD1   8   8   LDX $03
02:DAD3   8   8   BNE $02:DAE9      ; Branch on later visits.
02:DAD5   8   8   INC $03           ; Mark setup complete.
02:DAD7   8   8   LDA #$40
02:DAD9   8   8   TRB $11           ; Clear facing bit six.
02:DADB   8   8   LDA $05
02:DADD   8   8   CLC
02:DADE   8   8   ADC #$F8
02:DAE0   8   8   STA $05           ; Add $F8 to integer X low byte, a wrapping subtraction of eight.
02:DAE2   8   8   LDA #$03
02:DAE4   8   8   JSL $08C690       ; Start script three.
02:DAE8   8   8   RTS
```

### 02:DAE9

Opposite wall lifetime.

```asm
; Source    M   X   Instruction       Interpretation
02:DAE9   8   8   LDA $0F
02:DAEB   8   8   BPL $02:DAF1      ; Nonnegative markers continue.
02:DAED   8   8   LDA #$04
02:DAEF   8   8   STA $01           ; Select retirement on a terminal marker.
02:DAF1   8   8   JSL $08C673       ; Advance the script.
02:DAF5   8   8   RTS
```

### 02:DAF6

Check for interrupted capture before every nested state.

```asm
; Source    M   X   Instruction       Interpretation
02:DAF6   8   8   LDA $1F36
02:DAF9   8   8   BNE $02:DB09      ; A nonzero global aborts capture.
02:DAFB   8   8   LDA $09FF
02:DAFE   8   8   AND #$7F
02:DB00   8   8   BEQ $02:DB09      ; Zero masked player HP also aborts.
02:DB02   8   8   LDA $09DA
02:DB05   8   8   CMP #$0E
02:DB07   8   8   BNE $02:DB11      ; Continue unless player state is $0E.
02:DB09   8   8   LDA #$0A
02:DB0B   8   8   STA $02           ; Interrupted capture selects shatter mode $0A.
02:DB0D   8   8   STZ $1F55         ; Clear the shared latch immediately. This branch skips the normal escape service.
02:DB10   8   8   RTS
```

### 02:DB11

Nested capture dispatch.

```asm
; Source    M   X   Instruction       Interpretation
02:DB11   8   8   LDX $03
02:DB13   8   8   JMP ($DB16,X)     ; Byte offsets 0, 2, 4 and 6 select attachment, growth, bounce and hold.
```

### 02:DB1E

Attach to the player.

```asm
; Source    M   X   Instruction       Interpretation
02:DB1E   8   8   LDA #$02
02:DB20   8   8   STA $03           ; Select growth for the next visit.
02:DB22   8   8   STZ $37           ; Allow the terrain sweep.
02:DB24   8   8   LDA $09E9
02:DB27   8   8   AND #$40
02:DB29   8   8   STA $0000         ; Save only the player facing bit.
02:DB2C   8   8   LDA $11
02:DB2E   8   8   AND #$3F
02:DB30   8   8   ORA $0000
02:DB33   8   8   STA $11           ; Keep the low six flag bits and replace the top two with the masked facing.
02:DB35   8   8   LDA #$40
02:DB37   8   8   STA $1E           ; Increase vertical acceleration to 64.
02:DB39   8   8   REP #$20
02:DB3B  16   8   LDA $09DD
02:DB3E  16   8   STA $05           ; Copy integer player X, preserving the projectile fraction.
02:DB40  16   8   LDA $09E0
02:DB43  16   8   STA $08           ; Copy integer player Y. The prior speed is still present.
02:DB45  16   8   LDA #$A153
02:DB48  16   8   STA $20           ; Switch the descriptor to DBR:$A153.
02:DB4A  16   8   SEP #$20
02:DB4C   8   8   LDA #$01
02:DB4E   8   8   JSL $08C690       ; Begin script one.
02:DB52   8   8   RTS
```

### 02:DB53

Choose hold or bounce at the growth marker.

```asm
; Source    M   X   Instruction       Interpretation
02:DB53   8   8   LDA $0F
02:DB55   8   8   BPL $02:DB7D      ; A clear high bit skips directly to script advancement.
02:DB57   8   8   LDA #$1D
02:DB59   8   8   JSL $008549       ; Send the completion request.
02:DB5D   8   8   LDX #$06
02:DB5F   8   8   LDA #$32
02:DB61   8   8   STA $38           ; Default to fifty escape inputs.
02:DB63   8   8   STA $37           ; Suppress terrain by default.
02:DB65   8   8   LDA $2B
02:DB67   8   8   BIT #$04
02:DB69   8   8   BNE $02:DB7B      ; A floor flag keeps the default hold state.
02:DB6B   8   8   REP #$20
02:DB6D  16   8   STZ $1A           ; Without a floor clear both velocity words.
02:DB6F  16   8   STZ $1C
02:DB71  16   8   SEP #$20
02:DB73   8   8   LDA #$02
02:DB75   8   8   STA $38           ; Replace the count with two landings.
02:DB77   8   8   STZ $37           ; Enable the sweep in air.
02:DB79   8   8   LDX #$04
02:DB7B   8   8   STX $03           ; Select step six on ground or four in air.
02:DB7D   8   8   JSL $08C673       ; Advance the script last.
02:DB81   8   8   RTS
```

### 02:DB82

Bounce and update the player anchor.

```asm
; Source    M   X   Instruction       Interpretation
02:DB82   8   8   LDA $2B
02:DB84   8   8   BIT #$04
02:DB86   8   8   BEQ $02:DBA9      ; Skip bounce response without a floor flag.
02:DB88   8   8   LDA #$1E
02:DB8A   8   8   JSL $08DFA9       ; Request a thirty-count shake.
02:DB8E   8   8   REP #$20
02:DB90  16   8   LDA $1C
02:DB92  16   8   EOR #$FFFF
02:DB95  16   8   INC A
02:DB96  16   8   LSR A             ; Logically halve the negated 16-bit vertical speed.
02:DB97  16   8   STA $1C           ; Store the rebound before acceleration.
02:DB99  16   8   SEP #$20
02:DB9B   8   8   DEC $38           ; Spend one landing.
02:DB9D   8   8   BNE $02:DBA9      ; A remaining landing continues to the movement step.
02:DB9F   8   8   LDA #$06
02:DBA1   8   8   STA $03           ; At zero select hold step six.
02:DBA3   8   8   LDA #$32
02:DBA5   8   8   STA $38           ; Reload fifty escape inputs.
02:DBA7   8   8   STA $37           ; Suppress terrain from this visit onward.
02:DBA9   8   8   REP #$20
02:DBAB  16   8   LDA $08
02:DBAD  16   8   STA $09E0         ; Copy crystal Y to the player before movement even on the transition into hold.
02:DBB0  16   8   SEP #$20
02:DBB2   8   8   JSL $00D919       ; Accelerate and integrate once more.
02:DBB6   8   8   JMP $DC24         ; Tail-jump to the high-byte speed limit.
```

### 02:DC24

Bound downward speed after integration.

```asm
; Source    M   X   Instruction       Interpretation
02:DC24   8   8   LDA #$FB
02:DC26   8   8   CMP $1D
02:DC28   8   8   BMI $02:DC2C      ; Test the sign of the wrapped byte subtraction $FB minus the speed high byte.
02:DC2A   8   8   STA $1D           ; For ordinary downward speeds beyond the threshold write $FB to the high byte only, retaining the fraction.
02:DC2C   8   8   RTS
```

### 02:DBB9

Follow X and spend newly pressed input edges.

```asm
; Source    M   X   Instruction       Interpretation
02:DBB9   8   8   REP #$20
02:DBBB  16   8   LDA $09DD
02:DBBE  16   8   STA $05           ; Copy the player integer X word at the start of every hold update.
02:DBC0  16   8   LDA $0A12         ; Load the complete two-byte mapped input edge word.
02:DBC3  16   8   SEP #$20
02:DBC5   8   8   BEQ $02:DBD8      ; SEP preserved the word zero result. No edge leaves the count unchanged.
02:DBC7   8   8   INC $05           ; Increment only +$05, so the nudge wraps within the integer low byte.
02:DBC9   8   8   DEC $38           ; Spend one count regardless of how many bits were set.
02:DBCB   8   8   BNE $02:DBD8      ; Continue until fifty qualifying visits have elapsed.
02:DBCD   8   8   LDA #$0A
02:DBCF   8   8   STA $02           ; Select shatter for the next update.
02:DBD1   8   8   STZ $1F55         ; Release the shared latch.
02:DBD4   8   8   JSL $08DC55       ; Call the successful escape service.
02:DBD8   8   8   RTS
```

### 02:DBD9

Shatter into small-pool fragments.

```asm
; Source    M   X   Instruction       Interpretation
02:DBD9   8   8   REP #$10
02:DBDB   8  16   LDY #$0008        ; Start at eight and include zero for nine attempts.
02:DBDE   8  16   JSL $00DA97       ; Use the separate $1818 scene pool, not the projectile allocator.
02:DBE2   8  16   BNE $02:DC10      ; Stop on the first unavailable slot.
02:DBE4   8  16   INC $0000,X       ; Activate a successful slot.
02:DBE7   8  16   LDA #$2B
02:DBE9   8  16   STA $000A,X       ; Set small-object ID $2B.
02:DBEC   8  16   JSL $08CB42       ; Draw a random bit for this successful fragment.
02:DBF0   8  16   AND #$01
02:DBF2   8  16   CLC
02:DBF3   8  16   ADC #$34
02:DBF5   8  16   ORA #$80
02:DBF7   8  16   STA $000B,X       ; Store subtype $B4 or $B5.
02:DBFA   8  16   LDA $11
02:DBFC   8  16   STA $0011,X       ; Copy the trap flags.
02:DBFF   8  16   REP #$20
02:DC01  16  16   LDA $05
02:DC03  16  16   STA $0005,X       ; Copy integer X.
02:DC06  16  16   LDA $08
02:DC08  16  16   STA $0008,X       ; Copy integer Y.
02:DC0B  16  16   SEP #$20
02:DC0D   8  16   DEY
02:DC0E   8  16   BPL $02:DBDE      ; Iterate through zero.
02:DC10   8  16   SEP #$10          ; Restore byte indexes.
02:DC12   8   8   LDA #$04
02:DC14   8   8   STA $01           ; Retire even if allocation stopped early.
02:DC16   8   8   RTS
```

### 02:DC17

Projectile retirement.

```asm
; Source    M   X   Instruction       Interpretation
02:DC17   8   8   JML $00DB67       ; Tail-call the projectile slot clearing service.
```

### 00:DB67

Clear projectile state.

```asm
; Source    M   X   Instruction       Interpretation
00:DB67   8   8   REP #$20
00:DB69  16   8   STZ $00           ; Reset activity and phase.
00:DB6B  16   8   STZ $02           ; Clear mode and nested step.
00:DB6D  16   8   STZ $0E           ; Clear range and marker.
00:DB6F  16   8   STZ $2C           ; Clear the extra pair at +$2C.
00:DB71  16   8   SEP #$20
00:DB73   8   8   RTL
```

### 08:DBC6

Request player capture.

```asm
; Source    M   X   Instruction       Interpretation
08:DBC6   8   8   PHP
08:DBC7   8   8   SEP #$30
08:DBC9   8   8   LDA #$08
08:DBCB   8   8   STA $0A07         ; Set $0A07 to eight.
08:DBCE   8   8   LDA #$96
08:DBD0   8   8   STA $0A7B         ; Request state $96.
08:DBD3   8   8   LDA #$80
08:DBD5   8   8   TRB $0A7D         ; Clear bit seven in $0A7D.
08:DBD8   8   8   PLP               ; Restore caller status.
```

### 08:DBD9

Return to projectile processing.

```asm
; Source    M   X   Instruction       Interpretation
08:DBD9   8   8   RTL               ; Continue with the terrain gate.
```

### 08:DC55

Request release after fifty input edges.

```asm
; Source    M   X   Instruction       Interpretation
08:DC55   8   8   PHP
08:DC56   8   8   SEP #$30
08:DC58   8   8   LDA #$88
08:DC5A   8   8   STA $0A7B         ; Request $88 in $0A7B.
08:DC5D   8   8   LDA #$80
08:DC5F   8   8   TRB $0A7D         ; Clear bit seven of $0A7D.
08:DC62   8   8   PLP               ; Restore caller status.
```

### 08:DC63

Return after normal escape.

```asm
; Source    M   X   Instruction       Interpretation
08:DC63   8   8   RTL               ; Continue with the shatter transition.
```

### 07:B6E2

Boss decision influenced by the capture latch.

```asm
; Source    M   X   Instruction       Interpretation
07:B6E2   8   8   LDA $1F55
07:B6E5   8   8   BNE $07:B6FC      ; A nonzero latch jumps straight to selector six.
07:B6E7   8   8   LDA $1F1E
07:B6EA   8   8   BEQ $07:B703      ; A separate zero global can divert the normal decision.
07:B6EC   8   8   LDA $27
07:B6EE   8   8   CMP #$0A
07:B6F0   8   8   BCC $07:B6FC      ; Boss HP below ten also selects six.
07:B6F2   8   8   LDX #$02
07:B6F4   8   8   JSL $08CB42       ; Sample the random state.
07:B6F8   8   8   AND #$03
07:B6FA   8   8   BNE $07:B6FE      ; A nonzero low pair keeps selector two.
07:B6FC   8   8   LDX #$06          ; Choose six.
07:B6FE   8   8   TXA
07:B6FF   8   8   STA $02           ; Store the selected boss step.
07:B701   8   8   STZ $03
07:B703   8   8   DEC $33           ; The timer still runs after choosing six.
07:B705   8   8   BNE $07:B71F
07:B707   8   8   LDA #$1E
07:B709   8   8   STA $33           ; Reload thirty on expiry.
07:B70B   8   8   JSL $08CB42
07:B70F   8   8   AND #$03
07:B711   8   8   BEQ $07:B6FC      ; A zero random pair re-enters the write of six.
07:B713   8   8   LDA $3F
07:B715   8   8   CMP #$04
07:B717   8   8   BCS $07:B6FC      ; A local count of four or higher also forces six.
07:B719   8   8   LDA #$0E
07:B71B   8   8   STA $02           ; Otherwise overwrite the step with fourteen.
07:B71D   8   8   STZ $03
07:B71F   8   8   RTS
```

### 07:B92D

Boss target angle adjustment.

```asm
; Source    M   X   Instruction       Interpretation
07:B92D   8   8   LDA $1F55
07:B930   8   8   BNE $07:B948      ; Skip the adjustment while the capture latch is set.
07:B932   8   8   LDA $35
07:B934   8   8   BNE $07:B948      ; Another local flag can suppress it independently.
07:B936   8   8   LDA $0000
07:B939   8   8   CLC
07:B93A   8   8   ADC #$03          ; Otherwise add three to the scratch direction.
07:B93C   8   8   STA $0000
07:B93F   8   8   CMP #$20
07:B941   8   8   BCC $07:B948      ; Skip subtraction below 32.
07:B943   8   8   SBC #$20
07:B945   8   8   STA $0000         ; Store the wrapped angle.
07:B948   8   8   LDA $0000
07:B94B   8   8   CMP $34           ; Compare the result with the local target angle.
```

### 00:D919

Apply unsigned byte accelerations to signed velocity words.

```asm
; Source    M   X   Instruction       Interpretation
00:D919   8   8   PHP
00:D91A   8   8   REP #$20
00:D91C  16   8   SEC
00:D91D  16   8   LDA $1E
00:D91F  16   8   AND #$00FF        ; Use only the vertical acceleration byte.
00:D922  16   8   SBC $1C           ; Subtract speed from acceleration and negate to obtain speed minus acceleration.
00:D924  16   8   EOR #$FFFF
00:D927  16   8   INC A
00:D928  16   8   STA $1C           ; Store the new upward velocity.
00:D92A  16   8   SEC
00:D92B  16   8   LDA $1F
00:D92D  16   8   AND #$00FF        ; Use only horizontal acceleration.
00:D930  16   8   SBC $1A
00:D932  16   8   EOR #$FFFF
00:D935  16   8   INC A
00:D936  16   8   STA $1A           ; Store the new X velocity.
00:D938  16   8   BRA $00:D9B0      ; Enter common motion code.
```

### 08:DFA9

Set up a landing shake.

```asm
; Source    M   X   Instruction       Interpretation
08:DFA9   8   8   PHP
08:DFAA   8   8   SEP #$30
08:DFAC   8   8   LDX #$03
08:DFAE   8   8   LDY #$01          ; Select one in Y.
08:DFB0   8   8   BRA $08:DFB5      ; Forward A unchanged to the request writer.
```

### 08:DFB5

Write the landing shake request.

```asm
; Source    M   X   Instruction       Interpretation
08:DFB5   8   8   STA $1E8A         ; Copy the thirty-count request.
08:DFB8   8   8   STX $1E93         ; Store three.
08:DFBB   8   8   STY $1E8F         ; Store one in both selectors.
08:DFBE   8   8   STY $1E91
08:DFC1   8   8   STZ $1E95
08:DFC4   8   8   LDA #$02
08:DFC6   8   8   TSB $1E88         ; Set bit one in the global request mask.
08:DFC9   8   8   PLP               ; Restore caller status.
```

### 08:DFCA

Return to the rebound calculation.

```asm
; Source    M   X   Instruction       Interpretation
08:DFCA   8   8   RTL               ; Continue with the velocity word.
```

### 08:D752

Check contact eligibility.

```asm
; Source    M   X   Instruction       Interpretation
08:D752   8   8   REP #$10
08:D754   8  16   LDA $27           ; Read projectile eligibility with byte A and word X.
08:D756   8  16   BEQ $08:D7D0      ; Zero returns immediately even when the global capture latch has just cleared.
```

### 08:D7D0

Ineligible contact.

```asm
; Source    M   X   Instruction       Interpretation
08:D7D0   8  16   SEP #$30          ; Restore both byte widths.
08:D7D2   8   8   LDA #$00          ; Return zero.
08:D7D4   8   8   RTL
```

### 00:DA97

Allocate one of forty small-object records.

```asm
; Source    M   X   Instruction       Interpretation
00:DA97   8  16   REP #$30          ; Widen both registers.
00:DA99  16  16   LDX #$1818        ; Begin at $1818.
00:DA9C  16  16   LDA $0000,X       ; Check activity and phase as one word.
00:DA9F  16  16   BEQ $00:DAFF      ; A zero word returns this address.
00:DAA1  16  16   TXA
00:DAA2  16  16   CLC
00:DAA3  16  16   ADC #$0020        ; Move to the next record at stride $20.
00:DAA6  16  16   TAX
00:DAA7  16  16   CPX #$1D18
00:DAAA  16  16   BCC $00:DA9C      ; Continue below $1D18 exclusive.
00:DAAC  16  16   SEP #$20
00:DAAE   8  16   LDA #$01          ; Failure returns one with Z clear.
00:DAB0   8  16   RTL
```

### 00:D9B0

Integrate the signed velocities into two 24-bit positions.

```asm
; Source    M   X   Instruction       Interpretation
00:D9B0  16   8   REP #$21
00:D9B2  16   8   LDA $04
00:D9B4  16   8   ADC $1A           ; Add horizontal velocity to fraction and integer low byte.
00:D9B6  16   8   STA $04
00:D9B8  16   8   SEP #$20
00:D9BA   8   8   LDA #$00
00:D9BC   8   8   BIT $1B           ; Test the sign of velocity without disturbing the carry.
00:D9BE   8   8   BPL $00:D9C1
00:D9C0   8   8   DEC A
00:D9C1   8   8   ADC $06           ; Add zero or minus one with the retained carry to the X high byte.
00:D9C3   8   8   STA $06
00:D9C5   8   8   REP #$20
00:D9C7  16   8   SEC
00:D9C8  16   8   LDA $07
00:D9CA  16   8   SBC $1C           ; Subtract positive-up velocity from the Y coordinate.
00:D9CC  16   8   STA $07
00:D9CE  16   8   SEP #$20
00:D9D0   8   8   STZ $0000
00:D9D3   8   8   BIT $1D           ; Check the vertical sign while retaining the borrow.
00:D9D5   8   8   BPL $00:D9DA
00:D9D7   8   8   DEC $0000
00:D9DA   8   8   LDA $09
00:D9DC   8   8   SBC $0000         ; Finish the high-byte subtraction with sign extension.
00:D9DF   8   8   STA $09
00:D9E1   8   8   PLP               ; Restore saved status.
```

### 00:D9E2

Return from both forms of projectile movement.

```asm
; Source    M   X   Instruction       Interpretation
00:D9E2   8   8   RTL               ; Resume flight script or bounce limiting.
```

### 80:D17C

Alternate projectile scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D17C   8   8   REP #$20
80:D17E  16   8   LDA #$1318        ; Use the same pool.
80:D181  16   8   TCD               ; Install D while A is still wide.
80:D182  16   8   SEP #$30
80:D184   8   8   LDA $00
80:D186   8   8   BEQ $80:D197      ; Skip empty slots.
80:D188   8   8   BPL $80:D18F      ; Positive slots skip logic.
80:D18A   8   8   JSR $D1B4         ; Negative slots enter the shared dispatch after the position snapshot.
80:D18D   8   8   BRA $80:D197      ; Recheck the alternate gate.
```

### 80:D18F

Positive slots during the alternate pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D18F   8   8   LDA $0E           ; Check display status before skipping to the gate.
80:D191   8   8   BPL $80:D197
80:D193   8   8   JSL $00D859
```

### 80:D197

Recheck the alternate scan gate.

```asm
; Source    M   X   Instruction       Interpretation
80:D197   8   8   LDA $1F26
80:D19A   8   8   BEQ $80:D169      ; If clear, resume ordinary iteration after the current slot.
80:D19C   8   8   REP #$21
80:D19E  16   8   TDC
80:D19F  16   8   ADC #$0040        ; Otherwise advance by the same $40-byte stride.
80:D1A2  16   8   CMP #$1518
80:D1A5  16   8   BCC $80:D181      ; Continue until $1518.
80:D1A7  16   8   SEP #$30
80:D1A9   8   8   RTS
```

## Sources

- `docs/bosses/review/crystal-snail/Projectiles.md`
- `docs/bosses/encounters/X2-CrystalSnail.md`
- `docs/parity/native-code/x2/x2-crystal-snail.md`
- `XSharp.Bosses.X2/Controllers/CrystalSnailControl.cs`
- `XSharp.Bosses.X2/Controllers/CrystalSnailProjectile.cs`
- `XSharp.Bosses.X2/CrystalSnailShot.cs`
- `XSharp.Tests/X2CrystalSnailProjectileTests.cs`
- `EnemyExtractor/RomImage.cs`

## Open questions

- This is static controller evidence. Stage $0C placement alone does not prove admission. The mapped input word, terrain service and damage resolver have not been compared in a live encounter. Fractional carryover depends on other slot writers between retirement and first integration.
- CrystalSnailProjectile.Advance applies full fixed-point increments to impact X or Y and the escape nudge. The ROM writes only the low integer byte. At $xxFF the hold nudge wraps to $xx00, not the next page. Similar differences occur at floor or wall offsets crossing a page. It remains unknown which cases are reachable in play.
- CrystalSnailShot anchors the player after Advance. The native bounce writes player Y before moving the crystal. The net visible order depends on other player updates. Native bounce uses a logical right shift after negation, whereas C# uses a signed shift. They agree for the expected nonpositive incoming velocities. Unexpected floor flags during ascent were not measured.
- The capture latch is cleared during the transition to shatter. The contact service may then be called again, but +$27 is zero on that path. Fragment lifetimes and the later screen effects are outside this review.
