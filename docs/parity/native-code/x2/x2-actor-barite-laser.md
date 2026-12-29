# X2 — Barite Laser mounts, firing delays and beam release

X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. Enemy $2D can arrive as a wall marker or a child of $2C. In the 13 stage streams all 32 direct markers are wall variants. Only four of the 22 $2C records request a mount. Stage 09 records 74 and 76 request a right-facing laser 14 pixels right of the parent. Records 84 and 85 request a left-facing laser 14 pixels left. Their source byte determines the side. Each mounted child follows integer Y only while its linked enemy slot has a nonzero leading word and ID $2C. Lost parents select delayed retirement. The first firing delay depends on the existing child slot byte +$33. Only later waits are explicitly loaded with 120. A single release flag attempts three projectiles in descending kind order. All update counts below assume eligible dispatches without conflicting writes or early removal. Each wall or mounted attack observes its release on firing visit 30. The wall terminal arrives on visit 46 and the mounted one on 41. Growth turns into flight on projectile visit 10. Initial speed is installed on that visit, then a full lifetime allows 59 movement calls.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Enemy slot | +$00 | 2 | Activation in the low byte and main state in the high byte. The allocator needs a zero word. The ordinary scan tests the low byte. Mount validation tests the whole word. | `00:DAEA`, `00:D1C9`, `07:DFFD`, `07:DEC1` |
| Enemy slot | +$01 | 1 | Laser state offsets 0 for attachment, 2 for active control and 4 for detached retirement. | `07:DEDA`, `07:DF14`, `07:DF30`, `07:E01A` |
| Enemy slot | +$02 | 1 | Initialization latch while seeking the wall. In active control use even offsets 0 to $0A for direction, alignment, delay, firing, recovery or mounted control. | `07:DECC`, `07:DEDC`, `07:DF18`, `07:DF46`, `07:DF9A`, `07:DFB8`, `07:DFCE`, `07:DFE4`, `07:E09A` |
| Mounted laser | +$03 | 1 | Mounted substate offset 0 waits, 2 attacks. The constructor does not explicitly clear this byte. | `07:E01D`, `07:E02C`, `07:E040` |
| Enemy slot | +$05 | 2 | Integer X. A left mount subtracts 14 at construction. A right mount adds 14. Neither mounted substate follows a later parent X. | `07:DE59`, `07:DE5E`, `07:DE85`, `07:DE8A` |
| Enemy slot | +$08 | 2 | Integer Y. Both constructors copy this word and mounted verification refreshes it. Fraction +$07 is outside each store. | `07:DE61`, `07:DE63`, `07:DE8D`, `07:DE8F`, `07:E00D`, `07:E010` |
| Enemy slot | +$0A | 1 | ID $2C selects the carrier. Child ID $2D selects the laser. Both index two-byte entries in program bank zero. | `00:D221`, `07:DE4F`, `07:DE7B`, `07:E002` |
| Parent enemy | +$0B | 1 | Bit 7 requests a left child. Bit 6 requests a right child independently. The low bits are not copied to either child. | `07:DE40`, `07:DE6C` |
| Enemy slot | +$0B | 1 | Laser source bit 7 enables the mount and bit 6 requests right facing. Bit 0 selects a fixed wall height. Parent constructors store $80 or $C0. | `07:DE54`, `07:DE80`, `07:DEE2`, `07:DF0E`, `07:DF38`, `07:E080`, `07:E093` |
| Mounted laser | +$0C | 2 | Direct-page address of the parent. This replaces the linked placement pointer used by ordinary wall enemies. The validation code has no generation counter. | `07:DE67`, `07:DE93`, `07:DFFB` |
| Enemy slot | +$0F | 1 | Current sequence flags. Bit 6 requests the release loop. Bit 7 ends the attack and schedules a wait. | `07:DFD7`, `07:DFDE`, `07:E035`, `07:E03C` |
| Enemy slot | +$11 | 1 | Body attributes include bit 6 for facing. Word BIT at +$10 reads it as V. A cached copy is restored before incoming hit checks. | `00:DA42`, `07:DEE6`, `07:DEF6`, `07:DF4D`, `07:DF6B` |
| Enemy slot | +$16 | 1 | The common family table gives ID $2D sequence family $28. Its three-byte pointer entry is $2F:A078. | `00:DA2F`, `00:DA32` |
| Enemy slot | +$1A | 2 | Signed 8.8 horizontal attachment speed. $0100 adds one pixel. $FF00 subtracts one. | `07:DEFD`, `07:DF20` |
| Enemy slot | +$1C | 2 | Signed 8.8 vertical speed. Subtracted from screen coordinates. Positive moves up. | `07:DF94`, `07:E08A`, `07:DFC3` |
| Enemy slot | +$20 | 2 | Bank $06 shape word. $CD8A describes a base X offset of -3, Y offset zero and half-extents 8 by 14. The host mirrors the offset for right facing. | `07:DEFF`, `07:DF02` |
| Enemy slot | +$26 | 1 | Body contact value 2. | `07:DF0C` |
| Enemy slot | +$27 | 1 | Body health starts at four. | `07:DF08` |
| Enemy slot | +$29 | 2 | Signed terrain probe offsets in separate bytes, X first. Take a 16-pixel offset toward the wall and 20 toward the direction of movement. | `07:E086`, `07:E090`, `07:DFAA` |
| Enemy slot | +$2B | 1 | Either low contact bit permits attachment. | `07:DF28`, `07:DF2A` |
| Enemy slot | +$33 | 1 | Multiplexed timer. Alignment starts at 24, preparation at 10, recovery and fixed wait at 60. Mounted wait begins with retained data and reloads 120 after firing. | `07:DF9E`, `07:DFB2`, `07:DFBC`, `07:DFC8`, `07:DFE8`, `07:DFEF`, `07:E026`, `07:E044`, `07:E09E` |
| Enemy slot | +$34 | 1 | Cached attributes combine the current enemy byte with player bits $30. Restored during active updates and copied into spawned projectiles. | `07:DEED`, `07:DEEF`, `07:DF4B` |
| Low WRAM | $1F27 | 1 | Enemy pass gate. The ordinary pass visits nonzero headers in order until a gate change diverts it. | `00:CEE4`, `00:D1D0` |
| Low WRAM | $09E0 | 2 | Player integer Y, compared unsigned against laser Y once at the start of each mobile alignment. | `07:DF8A`, `07:DF8D` |
| Low WRAM | $1F26 | 1 | Projectile scheduling gate consulted before this scene path reaches the enemy pass. | `00:CECA`, `00:D169` |
| Enemy pool | $0D18 | 960 | Fifteen 64-byte records with activation at offset zero. First-free allocation stops before $10D8. | `00:DAE7`, `00:DAF1`, `00:DAF5`, `00:D1C3`, `00:D1DB` |
| Projectile pool | $1318 | 512 | Eight 64-byte records. A free header is a zero word. The first failed request stops the volley. | `00:DB1E`, `00:DB21`, `00:DB2C`, `07:E058` |
| Beam slot | +$01 | 1 | Main state byte used as a word-table displacement. Zero grows. Two flies. | `02:DE81`, `02:DEB9` |
| Beam slot | +$02 | 1 | Nonzero after setup. The first growth update both initializes and advances. Flight clears this substate. | `02:DE8A`, `02:DE8E`, `02:DEBB` |
| Beam slot | +$04 | 3 | Little-endian 16.8 X. Integer seed and launch offset write +$05 only as a word, leaving the fraction at +$04 for integration. | `08:E2D6`, `02:DF2C`, `00:D9B2`, `00:D9B6`, `00:D9C3` |
| Beam slot | +$07 | 3 | Little-endian 16.8 screen Y. Integer seed and launch offset preserve +$07. Motion subtracts upward speed. | `08:E2DB`, `02:DF11`, `00:D9C8`, `00:D9CC`, `00:D9DF` |
| Beam slot | +$0A | 1 | Projectile ID $11 selects directory word $00:FA59. | `07:E05F`, `00:D1BA`, `00:D1BE` |
| Beam slot | +$0B | 1 | Kind 0 is horizontal, 1 is upward diagonal and 2 is downward diagonal. Constructors attempt them in reverse order. Sequence is kind plus nine. | `07:E051`, `07:E063`, `07:E078`, `02:DEC7`, `02:DEFC`, `02:DF33` |
| Beam slot | +$0E | 1 | Activity and prior output. Launch writes 2. Camera acceptance writes $81, rejection writes zero. Dispatch clears bit 7. The flight state tests the remaining byte before decrementing. | `02:DEBD`, `00:D882`, `00:D87B`, `00:D1B8`, `02:DED8` |
| Beam slot | +$11 | 1 | Bit 6 of the copied attributes chooses reflected X offsets and the second sector row. | `07:E068`, `02:DF21`, `02:DF38` |
| Beam slot | +$18 | 1 | Value copied from the body unchanged when each kind succeeds. | `00:DA3C`, `07:E06B`, `07:E06D` |
| Beam slot | +$1A | 2 | Signed X speed in 1/256 pixel units. Horizontal magnitude is 512 and diagonals use 361. Facing right is positive. | `02:DF42`, `02:DF45`, `00:D9B4` |
| Beam slot | +$1C | 2 | Signed upward speed in 1/256 pixel units. Kinds 0, 1 and 2 store 0, +361 and -361 respectively for either facing. | `02:DF47`, `02:DF4A`, `00:D9CA` |
| Beam slot | +$20 | 2 | The word $DFF8 selects a centered collision shape with half-extents four and four in normal data bank $06. | `02:DEA2`, `02:DEA5` |
| Beam slot | +$28 | 1 | Response byte zero during growth and two at launch. The contact field +$26 is already two during growth. Exact vulnerability depends on the surrounding collision system. | `02:DE96`, `02:DE9A`, `02:DEBF` |
| Beam slot | +$37 | 1 | Lifetime 60 begins counting only in flight. A predecrement to zero ends the beam. Counts 18, 16, through 2 skip output after movement and contact. | `02:DE9E`, `02:DEE0`, `02:DEEE`, `02:DEF3` |
| Bank $06 | $DFFC | 6 | Three signed X,Y byte pairs indexed by twice the kind. Left-facing offsets are (-28,0), (-21,-18) and (-21,18). Only X changes sign on reflection. | `02:DF00`, `02:DF13`, `02:DF25` |
| Bank $06 | $E002 | 6 | Two three-byte sector rows. Left uses $18, $1C, $14. Right starts at $E005 with $08, $04, $0C. Word reads are reduced to the low shifted byte by TAX. | `02:DF35`, `02:DF3C`, `02:DF41` |
| Bank $06 | $F324 + 4 * sector | 4 | Two signed words per selected sector, X then upward Y. The six sectors above are the verified indices here. No larger range is assumed. | `02:DF42`, `02:DF47` |
| Actor direct page | +$13 | 1 | Sequence countdown. A change to a record with bit 6 or 7 set is observed on the next flag check by the caller. | `08:C6C7`, `08:C677`, `08:C679` |
| Actor direct page | +$14 | 2 | Family base then record address in bank $2F. Selectors read relative words with stride two and records advance in strides of three. | `08:C6A9`, `08:C6BD`, `08:C6C1`, `08:C683` |
| Family $28 script | $2F:B64A | 3 | Selector 3 release record has duration one and bit 6 only. First observed on firing visit 30. Bit 7 is seen at $2F:B653 on visit 46. | `08:C6CB`, `07:DFD7`, `07:DFDE` |
| Family $28 script | $2F:B68A | 3 | Selector 8 release record similarly appears on visit 30. Terminal flags at $2F:B690 are observed on visit 41. | `08:C6CB`, `07:E035`, `07:E03C` |
| Family $28 script | $2F:B661 | 3 | Selector 4 reaches this terminal record after earlier durations 2, 3 and 4. Growth visit 10 consumes the terminal flag before the record itself counts down. | `08:C6CB`, `02:DEAF`, `02:DEB3`, `02:DEB5` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:FBE6` | `36 FD` | `00` | `00:FD36` | `00:D225` | Enemy ID $2C. Twice $2C added to $FB8E reaches the carrier veneer. |
| `00:FBE8` | `3B FD` | `00` | `00:FD3B` | `00:D225` | Enemy ID $2D selects the next veneer. |
| `07:DC5F` | `63 DC` | `07` | `07:DC63` | `07:DC5C` | Carrier zero-state entry proceeds to the mount constructor. |
| `07:DEC6` | `CC DE` | `07` | `07:DECC` | `07:DEC3` | Offset $00. Find a wall or enter mounted mode. |
| `07:DEC8` | `38 DF` | `07` | `07:DF38` | `07:DEC3` | Offset $02. Run active control. |
| `07:DECA` | `4B E0` | `07` | `07:E04B` | `07:DEC3` | Offset $04. Retire after parent loss. |
| `07:DF79` | `85 DF` | `07` | `07:DF85` | `07:DF48` | Offset $00. Choose vertical velocity. |
| `07:DF7B` | `A7 DF` | `07` | `07:DFA7` | `07:DF48` | Offset $02. Probe and align. |
| `07:DF7D` | `C8 DF` | `07` | `07:DFC8` | `07:DF48` | Offset $04. Wait before firing. |
| `07:DF7F` | `D7 DF` | `07` | `07:DFD7` | `07:DF48` | Offset $06. Wall firing flags. |
| `07:DF81` | `EF DF` | `07` | `07:DFEF` | `07:DF48` | Offset $08. Wall recovery. |
| `07:DF83` | `F9 DF` | `07` | `07:DFF9` | `07:DF48` | Offset $0A. Validate carrier. |
| `07:E022` | `26 E0` | `07` | `07:E026` | `07:E01F` | Offset $00. Count down the mounted delay. |
| `07:E024` | `35 E0` | `07` | `07:E035` | `07:E01F` | Offset $02. Run mounted firing flags. |
| `07:DF00` | `8A CD` | `06` | `06:CD8A` | `07:DEFF` | Body shape reference. The immediate word is stored at +$20. The normal data bank is $06. |
| `00:CED0` | `7C D1` | `00` | `00:D17C` | `00:CECF` | Call the restricted projectile pass. |
| `00:CED5` | `5A D1` | `00` | `00:D15A` | `00:CED4` | Scan eight projectile slots before the body can release another beam. |
| `00:CEDD` | `C3 CF` | `00` | `00:CFC3` | `00:CEDC` | Call its restricted path. |
| `00:CEE2` | `A1 CF` | `00` | `00:CFA1` | `00:CEE1` | Process the other pool. |
| `00:CEEA` | `E3 D1` | `00` | `00:D1E3` | `00:CEE9` | Use the restricted enemy pass. |
| `00:CEEF` | `C1 D1` | `00` | `00:D1C1` | `00:CEEE` | A beam created here missed the earlier projectile scan in this path. |
| `00:D1CE` | `11 D2` | `00` | `00:D211` | `00:D1CD` | Dispatch an active record. |
| `00:FD37` | `5A DC 07` | encoded | `07:DC5A` | `00:FD36` | Enter the host enemy that can attach a laser. |
| `00:FD3C` | `C1 DE 07` | encoded | `07:DEC1` | `00:FD3B` | Dispatch a wall or carried laser. |
| `07:DC64` | `22 DA 00` | encoded | `00:DA22` | `07:DC63` | Initialize common actor fields. |
| `07:DC80` | `36 DE` | `07` | `07:DE36` | `07:DC7F` | Install the parent shape. |
| `07:DC83` | `40 DE` | `07` | `07:DE40` | `07:DC82` | Attempt the laser allocations before testing the other mode bit. |
| `07:DC92` | `90 C6 08` | encoded | `08:C690` | `07:DC91` | Select the parent initial sequence. |
| `07:DE45` | `E5 DA 00` | encoded | `00:DAE5` | `07:DE44` | Find a free enemy slot. |
| `07:DE71` | `E5 DA 00` | encoded | `00:DAE5` | `07:DE70` | Independently request another enemy record. |
| `07:DED1` | `22 DA 00` | encoded | `00:DA22` | `07:DED0` | Initialize the common enemy fields. |
| `07:DED7` | `90 C6 08` | encoded | `08:C690` | `07:DED6` | Select sequence 1. |
| `07:DF1D` | `90 C6 08` | encoded | `08:C690` | `07:DF1C` | Select sequence 2 and return without seeding the first delay. |
| `07:DF21` | `E3 D9 00` | encoded | `00:D9E3` | `07:DF20` | Add horizontal speed to position. |
| `07:DF25` | `5E CD 08` | encoded | `08:CD5E` | `07:DF24` | Refresh terrain contacts. |
| `07:DF35` | `93 E0` | `07` | `07:E093` | `07:DF34` | Fixed height can instead select the timed pause. |
| `07:DF3D` | `13 D8 00` | encoded | `00:D813` | `07:DF3C` | Test the extended retention rectangle. |
| `07:DF43` | `4B DB 00` | encoded | `00:DB4B` | `07:DF42` | Clear a linked placement status and retire. |
| `07:DF50` | `9A D7 08` | encoded | `08:D79A` | `07:DF4F` | Test weapon contact. |
| `07:DF58` | `F0 E0 08` | encoded | `08:E0F0` | `07:DF57` | Negative enters the defeat effects path. |
| `07:DF5E` | `F5 DF 08` | encoded | `08:DFF5` | `07:DF5D` | Request drop class two. |
| `07:DF66` | `5C DB 00` | encoded | `00:DB5C` | `07:DF65` | Mounted defeat must skip the placement clear because the link addresses an enemy. |
| `07:DF6E` | `5E CD 08` | encoded | `08:CD5E` | `07:DF6D` | Update terrain contacts. |
| `07:DF72` | `52 D7 08` | encoded | `08:D752` | `07:DF71` | Check contact against the player or active alternative. |
| `07:DF76` | `59 D8 00` | encoded | `00:D859` | `07:DF75` | Submit through the narrower camera test. |
| `07:DFA3` | `90 C6 08` | encoded | `08:C690` | `07:DFA2` | Start sequence 1. |
| `07:DFA8` | `7E E0` | `07` | `07:E07E` | `07:DFA7` | Prepare signed probe offsets. |
| `07:DFAB` | `5C CB 08` | encoded | `08:CB5C` | `07:DFAA` | Read the terrain byte at that point. |
| `07:DFC0` | `73 C6 08` | encoded | `08:C673` | `07:DFBF` | Advance sequence 1. |
| `07:DFC4` | `02 DA 00` | encoded | `00:DA02` | `07:DFC3` | Subtract signed vertical speed. |
| `07:DFD3` | `90 C6 08` | encoded | `08:C690` | `07:DFD2` | Select sequence 3. Its first flag check is next visit. |
| `07:DFDC` | `4F E0` | `07` | `07:E04F` | `07:DFDB` | One release marker attempts the three kinds. |
| `07:DFEB` | `73 C6 08` | encoded | `08:C673` | `07:DFEA` | Advance even on the terminal visit. |
| `07:DFF6` | `93 E0` | `07` | `07:E093` | `07:DFF5` | Fixed height instead installs another 60-visit pause. |
| `07:E031` | `90 C6 08` | encoded | `08:C690` | `07:E030` | Select sequence 8 without advancing it here. |
| `07:E03A` | `4F E0` | `07` | `07:E04F` | `07:E039` | Attempt one volley. |
| `07:E047` | `73 C6 08` | encoded | `08:C673` | `07:E046` | Advance once, including the terminal visit. |
| `07:E04C` | `5C DB 00` | encoded | `00:DB5C` | `07:E04B` | Clear local headers without touching the former parent. |
| `00:FA59` | `ED FA` | `00` | `00:FAED` | `00:D1BE` | ID $11 doubled gives offset $22 in the projectile table. |
| `02:DE86` | `8A DE` | `02` | `02:DE8A` | `02:DE83` | State zero selects growth. |
| `02:DE88` | `D8 DE` | `02` | `02:DED8` | `02:DE83` | State two selects flight. |
| `02:DEA3` | `F8 DF` | `06` | `06:DFF8` | `02:DEA2` | Immediate shape word installed at +$20 for this family under DB=$06. |
| `2F:A078` | `FF B5 2F` | encoded | `2F:B5FF` | `08:C6A5` | Family $28 uses the three-byte base plus $78. This word read and the bank read at $08:C6AD give $2F:B5FF. |
| `07:E055` | `1C DB 00` | encoded | `00:DB1C` | `07:E054` | Search the eight projectile headers. |
| `07:E073` | `D4 E2 08` | encoded | `08:E2D4` | `07:E072` | Seed only the two integer coordinates. |
| `00:D167` | `AA D1` | `00` | `00:D1AA` | `00:D166` | Dispatch an active projectile. |
| `00:FAEE` | `81 DE 02` | encoded | `02:DE81` | `00:FAED` | Call the beam controller. |
| `02:DEB0` | `90 C6 08` | encoded | `08:C690` | `02:DEAF` | Select sequence 4 and immediately test its flags. |
| `02:DEC2` | `FA DE` | `02` | `02:DEFA` | `02:DEC1` | Add the muzzle offset once. |
| `02:DEC5` | `31 DF` | `02` | `02:DF31` | `02:DEC4` | Store both velocity components now. |
| `02:DECD` | `90 C6 08` | encoded | `08:C690` | `02:DECC` | Select the flight sequence and return before any motion. |
| `02:DED1` | `73 C6 08` | encoded | `08:C673` | `02:DED0` | Consume one duration unit. |
| `02:DED5` | `59 D8 00` | encoded | `00:D859` | `02:DED4` | Attempt output. Growth checks no activity byte here. |
| `02:DEDD` | `67 DB 00` | encoded | `00:DB67` | `02:DEDC` | Retire without any more movement or contact. |
| `02:DEE5` | `AF D9 00` | encoded | `00:D9AF` | `02:DEE4` | Integrate signed speed into the two 24-bit coordinates. |
| `02:DEE9` | `52 D7 08` | encoded | `08:D752` | `02:DEE8` | Run the contact service before deciding whether to output. |
| `02:DEF6` | `59 D8 00` | encoded | `00:D859` | `02:DEF5` | Visible candidates use the camera test. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:CECA

The ordinary scene checks projectile scheduling before the enemy pool.

```asm
; Source    M   X   Instruction       Interpretation
00:CECA   8   8   LDA $1F26         ; Read the projectile gate.
00:CECD   8   8   BEQ $00:CED4      ; A zero gate selects the ordinary projectile pass.
00:CECF   8   8   JSR $D17C         ; Call the restricted projectile pass.
00:CED2   8   8   BRA $00:CED7      ; Rejoin at the intervening scenery pool.
```

### 00:CED4

Select the following pool after ordinary projectile work.

```asm
; Source    M   X   Instruction       Interpretation
00:CED4   8   8   JSR $D15A         ; Scan eight projectile slots before the body can release another beam.
00:CED7   8   8   LDX $1F28         ; Read the intervening pass gate.
00:CEDA   8   8   BEQ $00:CEE1      ; Use ordinary scenery processing if clear.
00:CEDC   8   8   JSR $CFC3         ; Call its restricted path.
00:CEDF   8   8   BRA $00:CEE4      ; Rejoin for the enemy gate.
```

### 00:CEE1

Both scenery paths lead to the enemy gate.

```asm
; Source    M   X   Instruction       Interpretation
00:CEE1   8   8   JSR $CFA1         ; Process the other pool.
00:CEE4   8   8   LDA $1F27         ; Read the enemy pass gate.
00:CEE7   8   8   BEQ $00:CEEE      ; Zero admits ordinary enemy work.
00:CEE9   8   8   JSR $D1E3         ; Use the restricted enemy pass.
00:CEEC   8   8   BRA $00:CEF1      ; Bypass ordinary processing.
```

### 00:CEEE

Run the ordinary enemy pass.

```asm
; Source    M   X   Instruction       Interpretation
00:CEEE   8   8   JSR $D1C1         ; A beam created here missed the earlier projectile scan in this path.
```

### 00:D1C1

Ordinary enemy scan in ascending direct pages.

```asm
; Source    M   X   Instruction       Interpretation
00:D1C1   8   8   REP #$20
00:D1C3  16   8   LDA #$0D18        ; Start at the first enemy.
00:D1C6  16   8   TCD               ; Install this record as direct page.
00:D1C7  16   8   SEP #$30
00:D1C9   8   8   LDA $00
00:D1CB   8   8   BEQ $00:D1D0      ; Skip a zero activation byte.
00:D1CD   8   8   JSR $D211         ; Dispatch an active record.
00:D1D0   8   8   LDA $1F27
00:D1D3   8   8   BNE $00:D1FE      ; A changed gate switches continuation.
00:D1D5   8   8   REP #$21
00:D1D7  16   8   TDC
00:D1D8  16   8   ADC #$0040        ; Add 64 bytes.
00:D1DB  16   8   CMP #$10D8
00:D1DE  16   8   BCC $00:D1C6      ; Repeat below $10D8. A child in a later slot can run during this pass.
00:D1E0  16   8   SEP #$30
00:D1E2   8   8   RTS
```

### 00:D211

Save integer coordinates and resolve the type 3 event.

```asm
; Source    M   X   Instruction       Interpretation
00:D211   8   8   REP #$20
00:D213  16   8   LDA $05
00:D215  16   8   STA $22           ; Save X before the controller.
00:D217  16   8   LDA $08
00:D219  16   8   STA $24           ; Save Y.
00:D21B  16   8   SEP #$20
00:D21D   8   8   LDA #$80
00:D21F   8   8   TRB $0E           ; Clear the previous high display bit only.
00:D221   8   8   LDA $0A           ; Read the ID in byte mode.
00:D223   8   8   ASL A             ; Double the ID for a word entry.
00:D224   8   8   TAX
00:D225   8   8   JMP ($FB8E,X)     ; Jump through a program-bank word. IDs $2C and $2D use $FBE6 and $FBE8.
```

### 00:FD36

Enemy $2C veneer.

```asm
; Source    M   X   Instruction       Interpretation
00:FD36   8   8   JSL $07DC5A       ; Enter the host enemy that can attach a laser.
00:FD3A   8   8   RTS
```

### 00:FD3B

Enemy $2D veneer.

```asm
; Source    M   X   Instruction       Interpretation
00:FD3B   8   8   JSL $07DEC1       ; Dispatch a wall or carried laser.
00:FD3F   8   8   RTS
```

### 07:DC5A

Resolve the parent constructor from its zero main state.

```asm
; Source    M   X   Instruction       Interpretation
07:DC5A   8   8   LDX $01           ; Index the parent state by byte offset.
07:DC5C   8   8   JMP ($DC5F,X)     ; The zero word selects initialization.
```

### 07:DC63

The parent attempts both indicated mounts during initialization.

```asm
; Source    M   X   Instruction       Interpretation
07:DC63   8   8   JSL $00DA22       ; Initialize common actor fields.
07:DC67   8   8   LDA #$04
07:DC69   8   8   STA $12           ; Set the parent output group.
07:DC6B   8   8   STA $27           ; Give the parent four HP.
07:DC6D   8   8   LDA #$02
07:DC6F   8   8   STA $26           ; Set contact data.
07:DC71   8   8   STZ $1F           ; Clear the high byte of the local word.
07:DC73   8   8   LDA #$04
07:DC75   8   8   STA $1E           ; Set its low byte.
07:DC77   8   8   LDA $08
07:DC79   8   8   STA $35           ; Save initial Y low.
07:DC7B   8   8   LDA $09
07:DC7D   8   8   STA $36           ; Save Y high.
07:DC7F   8   8   JSR $DE36         ; Install the parent shape.
07:DC82   8   8   JSR $DE40         ; Attempt the laser allocations before testing the other mode bit.
07:DC85   8   8   LDA $0B
07:DC87   8   8   BIT #$20
07:DC89   8   8   BEQ $07:DC8F      ; Keep the ordinary state if bit 5 is clear.
07:DC8B   8   8   LDA #$0C
07:DC8D   8   8   STA $02           ; Store alternate substate $0C.
07:DC8F   8   8   LDA #$00
07:DC91   8   8   JML $08C690       ; Select the parent initial sequence.
```

### 07:DE36

Parent shape assignment leaves its source and the child timers alone.

```asm
; Source    M   X   Instruction       Interpretation
07:DE36   8   8   REP #$20
07:DE38  16   8   LDA #$CD74        ; Select parent shape word $CD74.
07:DE3B  16   8   STA $20           ; Store the shape in the parent.
07:DE3D  16   8   SEP #$20
07:DE3F   8   8   RTS
```

### 07:DE40

Order the independent left and right requests. An unsuccessful first call still reaches the second test.

```asm
; Source    M   X   Instruction       Interpretation
07:DE40   8   8   BIT $0B           ; Byte BIT copies source bits 7 and 6 to N and V.
07:DE42   8   8   BPL $07:DE6C      ; Bit 7 clear bypasses the left mount.
07:DE44   8   8   JSL $00DAE5       ; Find a free enemy slot.
```

### 07:DE48

The allocator returns M8/X16. Stage 09 marker 84 fills the left mount before narrowing at $DE6A.

```asm
; Source    M   X   Instruction       Interpretation
07:DE48   8  16   BNE $07:DE6A      ; A nonzero result skips the left writes.
07:DE4A   8  16   INC $0000,X       ; Activate the new slot.
07:DE4D   8  16   LDA #$2D
07:DE4F   8  16   STA $000A,X       ; Set enemy ID $2D.
07:DE52   8  16   LDA #$80
07:DE54   8  16   STA $000B,X       ; Child source $80 sets mounted mode only.
07:DE57   8  16   REP #$21          ; Use 16-bit A with carry clear.
07:DE59  16  16   LDA $05
07:DE5B  16  16   ADC #$FFF2        ; Add signed minus fourteen to parent X.
07:DE5E  16  16   STA $0005,X       ; Store child integer X.
07:DE61  16  16   LDA $08
07:DE63  16  16   STA $0008,X       ; Seed integer Y.
07:DE66  16  16   TDC               ; Capture the parent direct page.
07:DE67  16  16   STA $000C,X       ; Store the back link in the child. With all three carriers present D=$0D98 and X=$0E58, with M16/X16.
07:DE6A  16  16   SEP #$30
```

### 07:DE6C

Re-test bit six in byte mode after the optional left allocation.

```asm
; Source    M   X   Instruction       Interpretation
07:DE6C   8   8   BIT $0B           ; Re-read both bits after the first request.
07:DE6E   8   8   BVC $07:DE98      ; Bit 6 clear finishes.
07:DE70   8   8   JSL $00DAE5       ; Independently request another enemy record.
```

### 07:DE74

The right allocation also returns M8/X16. Marker 74 writes the parent address as a word through a word index.

```asm
; Source    M   X   Instruction       Interpretation
07:DE74   8  16   BNE $07:DE96      ; A full pool skips the right writes.
07:DE76   8  16   INC $0000,X       ; Activate the second child.
07:DE79   8  16   LDA #$2D
07:DE7B   8  16   STA $000A,X       ; Set the same ID.
07:DE7E   8  16   LDA #$C0
07:DE80   8  16   STA $000B,X       ; Child source $C0 sets mount and facing.
07:DE83   8  16   REP #$21
07:DE85  16  16   LDA $05
07:DE87  16  16   ADC #$000E        ; Add fourteen.
07:DE8A  16  16   STA $0005,X       ; Store integer X.
07:DE8D  16  16   LDA $08
07:DE8F  16  16   STA $0008,X       ; Seed integer Y.
07:DE92  16  16   TDC               ; Capture the same parent slot.
07:DE93  16  16   STA $000C,X       ; With all three carriers present D=$0D58 and X=$0E18. No write to child +$33 occurs.
07:DE96  16  16   SEP #$30          ; Restore both byte widths.
```

### 07:DE98

Both paths return to the carrier with byte registers.

```asm
; Source    M   X   Instruction       Interpretation
07:DE98   8   8   RTS               ; Return to $07:DC85.
```

### 00:DAE5

Find the first free enemy header using 16-bit comparisons.

```asm
; Source    M   X   Instruction       Interpretation
00:DAE5   8   8   REP #$30
00:DAE7  16  16   LDX #$0D18        ; Start at $0D18.
00:DAEA  16  16   LDA $0000,X       ; Read activation and state together.
00:DAED  16  16   BEQ $00:DAFF      ; A zero word wins.
00:DAEF  16  16   TXA
00:DAF0  16  16   CLC
00:DAF1  16  16   ADC #$0040        ; Advance by $40.
00:DAF4  16  16   TAX
00:DAF5  16  16   CPX #$10D8        ; Exclude $10D8 and later addresses.
00:DAF8  16  16   BCC $00:DAEA      ; Try the next entry.
00:DAFA  16  16   SEP #$20
00:DAFC   8  16   LDA #$01          ; Return failure with Z clear.
00:DAFE   8  16   RTL
```

### 00:DAFF

Enemy and projectile success return.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set byte A and the zero flag, leaving X and Y 16-bit.
00:DB01   8  16   RTL
```

### 07:DEC1

Barite Laser main state table.

```asm
; Source    M   X   Instruction       Interpretation
07:DEC1   8   8   LDX $01           ; X and A are byte-sized from the enemy dispatcher.
07:DEC3   8   8   JMP ($DEC6,X)     ; Use byte offsets 0, 2 and 4.
```

### 07:DECC

Initialize the laser exactly once before attachment or carrier mode.

```asm
; Source    M   X   Instruction       Interpretation
07:DECC   8   8   LDA $02
07:DECE   8   8   BNE $07:DF20      ; Subsequent wall probes bypass setup.
07:DED0   8   8   JSL $00DA22       ; Initialize the common enemy fields.
07:DED4   8   8   LDA #$01
07:DED6   8   8   JSL $08C690       ; Select sequence 1.
07:DEDA   8   8   STZ $01           ; Undo the common main-state increment for wall search.
07:DEDC   8   8   INC $02           ; Mark setup complete.
07:DEDE   8   8   LDA #$02
07:DEE0   8   8   STA $12           ; Select output group 2.
07:DEE2   8   8   LDA $0B
07:DEE4   8   8   AND #$40          ; Keep source bit 6.
07:DEE6   8   8   TSB $11           ; OR the facing request into the current attributes.
07:DEE8   8   8   LDA $09E9         ; Read the player attribute byte.
07:DEEB   8   8   AND #$30          ; Retain bits 4 and 5.
07:DEED   8   8   ORA $11
07:DEEF   8   8   STA $34           ; Cache the combined attributes.
07:DEF1   8   8   REP #$20
07:DEF3  16   8   LDA #$0100
07:DEF6  16   8   BIT $10           ; With A16 the overflow bit comes from +$11 bit 6.
07:DEF8  16   8   BVC $07:DEFD      ; Use +1 pixel toward the right wall when clear.
07:DEFA  16   8   LDA #$FF00        ; Use -1 pixel when facing right.
07:DEFD  16   8   STA $1A           ; Store signed fixed-point X speed.
07:DEFF  16   8   LDA #$CD8A
07:DF02  16   8   STA $20           ; Set the body shape.
07:DF04  16   8   SEP #$20
07:DF06   8   8   LDA #$04
07:DF08   8   8   STA $27           ; Set four HP.
07:DF0A   8   8   LDA #$02
07:DF0C   8   8   STA $26           ; Set contact value two.
07:DF0E   8   8   LDA $0B
07:DF10   8   8   BPL $07:DF20      ; A nonnegative source immediately runs wall movement.
07:DF12   8   8   LDA #$02
07:DF14   8   8   STA $01           ; Mounted bodies enter main state 2.
07:DF16   8   8   LDA #$0A
07:DF18   8   8   STA $02           ; Select substate $0A.
07:DF1A   8   8   LDA #$02
07:DF1C   8   8   JML $08C690       ; Select sequence 2 and return without seeding the first delay.
```

### 00:DA22

Common setup leaves the local timer at +$33 untouched.

```asm
; Source    M   X   Instruction       Interpretation
00:DA22   8   8   LDA #$02
00:DA24   8   8   STA $01           ; Set main state 2.
00:DA26   8   8   LDA #$03
00:DA28   8   8   STA $28           ; Set the initial response byte.
00:DA2A   8   8   LDA $0A           ; Read the ID.
00:DA2C   8   8   DEC A
00:DA2D   8   8   ASL A             ; Index by twice ID minus two.
00:DA2E   8   8   TAX
00:DA2F   8   8   LDA $A34D,X       ; For $2D the byte at $06:A3A5 is $28.
00:DA32   8   8   STA $16           ; Store the sequence family.
00:DA34   8   8   LDA $A34E,X       ; Select the companion metadata index.
00:DA37   8   8   TAX
00:DA38   8   8   LDA $7F8200,X     ; Load one current property from WRAM.
00:DA3C   8   8   STA $18           ; Save it for propagation to the beams.
00:DA3E   8   8   LDA $7F8300,X     ; Read the second WRAM property.
00:DA42   8   8   STA $11           ; Set initial attributes.
00:DA44   8   8   STZ $30           ; Clear the hit timer.
00:DA46   8   8   REP #$20
00:DA48  16   8   STZ $1A           ; Clear horizontal speed.
00:DA4A  16   8   STZ $1C           ; Clear vertical speed.
00:DA4C  16   8   STZ $1E           ; Clear the next word, ending before +$33.
00:DA4E  16   8   SEP #$20
00:DA50   8   8   RTL
```

### 07:DF20

Find the wall before beginning normal behavior.

```asm
; Source    M   X   Instruction       Interpretation
07:DF20   8   8   JSL $00D9E3       ; Add horizontal speed to position.
07:DF24   8   8   JSL $08CD5E       ; Refresh terrain contacts.
07:DF28   8   8   LDA $2B           ; Read the contact result.
07:DF2A   8   8   BIT #$03
07:DF2C   8   8   BEQ $07:DF37      ; Continue searching when both low bits are clear.
07:DF2E   8   8   LDA #$02
07:DF30   8   8   STA $01           ; Switch to main state 2.
07:DF32   8   8   STZ $02           ; Start at substate zero.
07:DF34   8   8   JSR $E093         ; Fixed height can instead select the timed pause.
07:DF37   8   8   RTL
```

### 07:DF38

Camera retirement applies only to the ordinary wall mode here.

```asm
; Source    M   X   Instruction       Interpretation
07:DF38   8   8   LDA $0B
07:DF3A   8   8   BMI $07:DF46      ; A mounted source bypasses the body camera test.
07:DF3C   8   8   JSL $00D813       ; Test the extended retention rectangle.
07:DF40   8   8   BCC $07:DF46      ; Carry clear stays active.
07:DF42   8   8   JML $00DB4B       ; Clear a linked placement status and retire.
```

### 07:DF46

A substate return always reaches the shared hit processing tail.

```asm
; Source    M   X   Instruction       Interpretation
07:DF46   8   8   LDX $02           ; Read the current substate.
07:DF48   8   8   JSR ($DF79,X)     ; Use the six program-bank words, stride two.
07:DF4B   8   8   LDA $34
07:DF4D   8   8   STA $11           ; Restore cached attributes, including after a failed parent check.
07:DF4F   8   8   JSL $08D79A       ; Test weapon contact.
07:DF53   8   8   BEQ $07:DF6D      ; Zero continues to terrain.
07:DF55   8   8   BPL $07:DF69      ; A positive result performs the attribute mask.
07:DF57   8   8   JSL $08E0F0       ; Negative enters the defeat effects path.
07:DF5B   8   8   LDA #$02
07:DF5D   8   8   JSL $08DFF5       ; Request drop class two.
07:DF61   8   8   LDA $0B
07:DF63   8   8   BPL $07:DF42      ; For a wall actor release linked placement status.
07:DF65   8   8   JML $00DB5C       ; Mounted defeat must skip the placement clear because the link addresses an enemy.
```

### 07:DF69

Complete the nonlethal body update.

```asm
; Source    M   X   Instruction       Interpretation
07:DF69   8   8   LDA #$0E
07:DF6B   8   8   TRB $11           ; Clear bits 1 through 3.
07:DF6D   8   8   JSL $08CD5E       ; Update terrain contacts.
07:DF71   8   8   JSL $08D752       ; Check contact against the player or active alternative.
07:DF75   8   8   JML $00D859       ; Submit through the narrower camera test.
```

### 07:DF85

Choose a signed vertical direction and start a bounded alignment.

```asm
; Source    M   X   Instruction       Interpretation
07:DF85   8   8   REP #$30
07:DF87  16  16   LDX #$0100        ; Default to one pixel upward.
07:DF8A  16  16   LDA $09E0
07:DF8D  16  16   CMP $08           ; Compare unsigned player Y to integer body Y.
07:DF8F  16  16   BCC $07:DF94      ; When player Y is smaller keep the upward default.
07:DF91  16  16   LDX #$FF00        ; Equal or greater selects one pixel downward.
07:DF94  16  16   STX $1C           ; Store vertical speed, subtracted from screen Y.
07:DF96  16  16   SEP #$30
07:DF98   8   8   LDA #$02
07:DF9A   8   8   STA $02           ; Select alignment.
07:DF9C   8   8   LDA #$18
07:DF9E   8   8   STA $33           ; Initialize 24 tests.
07:DFA0   8   8   LDA #$01
07:DFA2   8   8   JSL $08C690       ; Start sequence 1.
07:DFA6   8   8   RTS
```

### 07:DFA7

Stop alignment before movement on either terminating condition.

```asm
; Source    M   X   Instruction       Interpretation
07:DFA7   8   8   JSR $E07E         ; Prepare signed probe offsets.
07:DFAA   8   8   JSL $08CB5C       ; Read the terrain byte at that point.
07:DFAE   8   8   CMP #$33
07:DFB0   8   8   BCC $07:DFB6      ; Values below $33 stop without decrementing.
07:DFB2   8   8   DEC $33           ; Otherwise predecrement the remaining tests.
07:DFB4   8   8   BNE $07:DFBF      ; A nonzero result moves. At most 23 moves occur.
07:DFB6   8   8   LDA #$04
07:DFB8   8   8   STA $02           ; Select preparation.
07:DFBA   8   8   LDA #$0A
07:DFBC   8   8   STA $33           ; Set a ten-update pause.
07:DFBE   8   8   RTS
```

### 07:DFBF

Move one vertical step only after a continuing probe.

```asm
; Source    M   X   Instruction       Interpretation
07:DFBF   8   8   JSL $08C673       ; Advance sequence 1.
07:DFC3   8   8   JSL $00DA02       ; Subtract signed vertical speed.
07:DFC7   8   8   RTS
```

### 07:DFC8

Start a wall firing cycle after the wait.

```asm
; Source    M   X   Instruction       Interpretation
07:DFC8   8   8   DEC $33           ; Decrement first.
07:DFCA   8   8   BNE $07:DFD6      ; Wait if still nonzero.
07:DFCC   8   8   LDA #$06
07:DFCE   8   8   STA $02           ; Enter substate 6.
07:DFD0   8   8   LDA #$03
07:DFD2   8   8   JSL $08C690       ; Select sequence 3. Its first flag check is next visit.
07:DFD6   8   8   RTS
```

### 07:DFD7

Single release opportunity during a wall firing cycle.

```asm
; Source    M   X   Instruction       Interpretation
07:DFD7   8   8   BIT $0F           ; Inspect the current flags without advancing.
07:DFD9   8   8   BVC $07:DFDE      ; Skip allocation when bit 6 is clear.
07:DFDB   8   8   JSR $E04F         ; One release marker attempts the three kinds.
07:DFDE   8   8   LDA $0F
07:DFE0   8   8   BPL $07:DFEA      ; Keep firing state until bit 7 is observed.
07:DFE2   8   8   LDA #$08
07:DFE4   8   8   STA $02           ; Select recovery.
07:DFE6   8   8   LDA #$3C
07:DFE8   8   8   STA $33           ; Set 60 visits.
07:DFEA   8   8   JSL $08C673       ; Advance even on the terminal visit.
07:DFEE   8   8   RTS
```

### 07:DFEF

Finish recovery and reapply the source policy.

```asm
; Source    M   X   Instruction       Interpretation
07:DFEF   8   8   DEC $33
07:DFF1   8   8   BNE $07:DFF8      ; Return until the 60th decrement.
07:DFF3   8   8   STZ $02           ; Default to fresh targeting.
07:DFF5   8   8   JMP $E093         ; Fixed height instead installs another 60-visit pause.
```

### 07:DFF8

Remain in recovery.

```asm
; Source    M   X   Instruction       Interpretation
07:DFF8   8   8   RTS               ; No change to animation on this path.
```

### 07:DFF9

Validate the carrier on every mounted visit.

```asm
; Source    M   X   Instruction       Interpretation
07:DFF9   8   8   REP #$30
07:DFFB  16  16   LDX $0C           ; Read the 16-bit parent slot address.
07:DFFD  16  16   LDA $0000,X       ; Inspect its leading word.
07:E000  16  16   BEQ $07:E016      ; A zero header schedules retirement.
07:E002  16  16   LDA $000A,X       ; Read the word containing ID and source.
07:E005  16  16   AND #$00FF        ; Ignore the source byte.
07:E008  16  16   CMP #$002C
07:E00B  16  16   BNE $07:E016      ; An ID other than $2C also schedules retirement.
07:E00D  16  16   LDA $0008,X       ; Read integer parent Y only.
07:E010  16  16   STA $08           ; Preserve the child Y fraction and its entire X position.
07:E012  16  16   SEP #$30
07:E014   8   8   BRA $07:E01D      ; Continue into the mounted phase table.
```

### 07:E016

Loss of the mount schedules main state 4.

```asm
; Source    M   X   Instruction       Interpretation
07:E016  16  16   SEP #$30          ; Return to byte widths.
07:E018   8   8   LDA #$04
07:E01A   8   8   STA $01           ; Select state 4 without clearing the slot.
07:E01C   8   8   RTS               ; Return to $07:DF4B for the common tail.
```

### 07:E01D

Dispatch the mounted phase.

```asm
; Source    M   X   Instruction       Interpretation
07:E01D   8   8   LDX $03           ; Phase comes from +$03, normally zero after prior cleanup.
07:E01F   8   8   JMP ($E022,X)     ; Offsets zero and two select wait and attack.
```

### 07:E026

Mounted countdown consumes the byte already in this slot.

```asm
; Source    M   X   Instruction       Interpretation
07:E026   8   8   DEC $33           ; A zero initial value wraps to $FF before testing.
07:E028   8   8   BNE $07:E034      ; Only a transition to zero starts the shot sequence.
07:E02A   8   8   LDA #$02
07:E02C   8   8   STA $03           ; Enter the attack phase.
07:E02E   8   8   LDA #$08
07:E030   8   8   JSL $08C690       ; Select sequence 8 without advancing it here.
07:E034   8   8   RTS
```

### 07:E035

A mounted attack uses the same release helper and seeds its later delay.

```asm
; Source    M   X   Instruction       Interpretation
07:E035   8   8   BIT $0F           ; Inspect bit 6 before advancing.
07:E037   8   8   BVC $07:E03C      ; Skip release on other visits.
07:E039   8   8   JSR $E04F         ; Attempt one volley.
07:E03C   8   8   LDA $0F
07:E03E   8   8   BPL $07:E046      ; Bit 7 clear leaves the phase unchanged.
07:E040   8   8   STZ $03           ; Return to wait.
07:E042   8   8   LDA #$78
07:E044   8   8   STA $33           ; Only this completion path explicitly sets 120.
07:E046   8   8   JSL $08C673       ; Advance once, including the terminal visit.
07:E04A   8   8   RTS
```

### 07:E04B

Retire a detached child on the next main-state dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:E04B   8   8   JML $00DB5C       ; Clear local headers without touching the former parent.
```

### 07:E07E

Probe the wall side and leading vertical edge.

```asm
; Source    M   X   Instruction       Interpretation
07:E07E   8   8   LDA #$10
07:E080   8   8   BIT $0B           ; Test request bit 6 in the source itself.
07:E082   8   8   BVC $07:E086      ; When clear, add 16 to X.
07:E084   8   8   LDA #$F0          ; Otherwise use signed minus sixteen.
07:E086   8   8   STA $29           ; Save probe X.
07:E088   8   8   LDA #$14
07:E08A   8   8   BIT $1D           ; Use the sign of vertical velocity.
07:E08C   8   8   BMI $07:E090      ; A negative speed probes 20 pixels below.
07:E08E   8   8   LDA #$EC          ; Otherwise use minus twenty.
07:E090   8   8   STA $2A           ; Save probe Y.
07:E092   8   8   RTS
```

### 07:E093

Select fixed-height delay after attachment and after recovery.

```asm
; Source    M   X   Instruction       Interpretation
07:E093   8   8   LDA $0B
07:E095   8   8   LSR A             ; Move source bit zero into carry.
07:E096   8   8   BCC $07:E0A0      ; A clear bit retains fresh targeting.
07:E098   8   8   LDA #$04
07:E09A   8   8   STA $02           ; Bypass alignment.
07:E09C   8   8   LDA #$3C
07:E09E   8   8   STA $33           ; Start another 60-visit wait.
07:E0A0   8   8   RTS
```

### 07:E04F

Attempt kinds 2, 1 and 0 in order. Preserve Y through each successful allocator and coordinate copy.

```asm
; Source    M   X   Instruction       Interpretation
07:E04F   8   8   REP #$10          ; Widen both index registers while keeping byte A.
07:E051   8  16   LDY #$0002        ; Start with the downward diagonal.
07:E054   8  16   JSL $00DB1C       ; Search the eight projectile headers.
07:E058   8  16   BNE $07:E07B      ; On failure abandon this and all lower kinds.
07:E05A   8  16   INC $0000,X       ; Activate the projectile without a whole-record reset.
07:E05D   8  16   LDA #$11
07:E05F   8  16   STA $000A,X       ; Set projectile ID $11.
07:E062   8  16   TYA               ; Use the low byte of Y.
07:E063   8  16   STA $000B,X       ; Write kind 2, 1 or 0.
07:E066   8  16   LDA $34
07:E068   8  16   STA $0011,X       ; Copy the cached body attributes, including facing.
07:E06B   8  16   LDA $18
07:E06D   8  16   STA $0018,X       ; Copy the property at +$18.
07:E070   8  16   REP #$20
07:E072  16  16   JSL $08E2D4       ; Seed only the two integer coordinates.
07:E076  16  16   SEP #$20
07:E078   8  16   DEY               ; Decrement a 16-bit kind counter.
07:E079   8  16   BPL $07:E054      ; Another iteration until the counter wraps negative.
07:E07B   8  16   SEP #$10          ; Restore byte indexes.
07:E07D   8   8   RTS
```

### 00:DB1C

The projectile allocator looks for a zero leading word.

```asm
; Source    M   X   Instruction       Interpretation
00:DB1C   8  16   REP #$30          ; Widen A and indexes.
00:DB1E  16  16   LDX #$1318        ; First projectile header.
00:DB21  16  16   LDA $0000,X
00:DB24  16  16   BEQ $00:DAFF      ; Return with Z set through the common success exit.
00:DB26  16  16   TXA
00:DB27  16  16   CLC
00:DB28  16  16   ADC #$0040        ; Add $40 to the candidate.
00:DB2B  16  16   TAX
00:DB2C  16  16   CPX #$1518        ; Stop before $1518.
00:DB2F  16  16   BCC $00:DB21      ; Test another slot below the exclusive end.
00:DB31  16  16   SEP #$20
00:DB33   8  16   LDA #$01          ; Failure returns A=1 with Z clear.
00:DB35   8  16   RTL
```

### 08:E2D4

The caller widens A and indexes before the integer copy.

```asm
; Source    M   X   Instruction       Interpretation
08:E2D4  16  16   LDA $05
08:E2D6  16  16   STA $0005,X       ; Store X at child +$05 and +$06, preserving fraction +$04.
08:E2D9  16  16   LDA $08
08:E2DB  16  16   STA $0008,X       ; Store Y at +$08 and +$09, preserving +$07.
08:E2DE  16  16   RTL               ; Y still holds the kind.
```

### 00:D15A

Ordinary projectile scheduler.

```asm
; Source    M   X   Instruction       Interpretation
00:D15A   8   8   REP #$20
00:D15C  16   8   LDA #$1318        ; Start at the first of eight projectile slots.
00:D15F  16   8   TCD               ; Set direct page.
00:D160  16   8   SEP #$30
00:D162   8   8   LDA $00
00:D164   8   8   BEQ $00:D169      ; Skip inactive bytes.
00:D166   8   8   JSR $D1AA         ; Dispatch an active projectile.
00:D169   8   8   LDA $1F26
00:D16C   8   8   BNE $00:D197      ; A changed gate switches continuation.
00:D16E   8   8   REP #$21
00:D170  16   8   TDC
00:D171  16   8   ADC #$0040        ; Add one $40-byte record.
00:D174  16   8   CMP #$1518
00:D177  16   8   BCC $00:D15F      ; Keep stepping below $1518.
00:D179  16   8   SEP #$30
00:D17B   8   8   RTS
```

### 00:D1AA

Save projectile position, clear the previous output bit and index by ID.

```asm
; Source    M   X   Instruction       Interpretation
00:D1AA   8   8   REP #$20
00:D1AC  16   8   LDA $05
00:D1AE  16   8   STA $22           ; Save integer X.
00:D1B0  16   8   LDA $08
00:D1B2  16   8   STA $24           ; Save integer Y.
00:D1B4  16   8   SEP #$20
00:D1B6   8   8   LDA #$80
00:D1B8   8   8   TRB $0E           ; Clear bit 7 while retaining the low activity bits.
00:D1BA   8   8   LDA $0A           ; Read projectile ID.
00:D1BC   8   8   ASL A             ; Double the ID as a byte.
00:D1BD   8   8   TAX
00:D1BE   8   8   JMP ($FA37,X)     ; For ID $11 the program-bank table word is at $FA59.
```

### 00:FAED

Projectile $11 veneer.

```asm
; Source    M   X   Instruction       Interpretation
00:FAED   8   8   JSL $02DE81       ; Call the beam controller.
00:FAF1   8   8   RTS
```

### 02:DE81

Select beam growth or flight.

```asm
; Source    M   X   Instruction       Interpretation
02:DE81   8   8   LDX $01           ; Use the active state byte.
02:DE83   8   8   JMP ($DE86,X)     ; Dispatch by offsets 0 and 2.
```

### 02:DE8A

Initialize beam growth, test for launch, then install offsets and speed without moving.

```asm
; Source    M   X   Instruction       Interpretation
02:DE8A   8   8   LDX $02
02:DE8C   8   8   BNE $02:DEB3      ; Initialized growth enters the flag test directly.
02:DE8E   8   8   INC $02           ; Mark setup complete.
02:DE90   8   8   LDA #$02
02:DE92   8   8   STA $12           ; Set output group.
02:DE94   8   8   STA $27           ; Set projectile health to two.
02:DE96   8   8   STZ $28           ; Clear the response byte during growth.
02:DE98   8   8   LDA #$02
02:DE9A   8   8   STA $26           ; Set contact value two, but the growth branch skips the flight contact routine.
02:DE9C   8   8   LDA #$3C
02:DE9E   8   8   STA $37           ; Set lifetime to 60.
02:DEA0   8   8   REP #$20
02:DEA2  16   8   LDA #$DFF8
02:DEA5  16   8   STA $20           ; Install shape $DFF8.
02:DEA7  16   8   SEP #$20
02:DEA9   8   8   LDA #$28
02:DEAB   8   8   STA $16           ; Use the same sequence family $28.
02:DEAD   8   8   LDA #$04
02:DEAF   8   8   JSL $08C690       ; Select sequence 4 and immediately test its flags.
02:DEB3   8   8   LDA $0F
02:DEB5   8   8   BPL $02:DED0      ; Bit 7 clear advances growth.
02:DEB7   8   8   LDA #$02
02:DEB9   8   8   STA $01           ; Enter main state 2.
02:DEBB   8   8   STZ $02           ; Clear the setup byte.
02:DEBD   8   8   STA $0E           ; Mark flight active with value two.
02:DEBF   8   8   STA $28           ; Store response 2.
02:DEC1   8   8   JSR $DEFA         ; Add the muzzle offset once.
02:DEC4   8   8   JSR $DF31         ; Store both velocity components now.
02:DEC7   8   8   LDA $0B
02:DEC9   8   8   CLC
02:DECA   8   8   ADC #$09          ; Select kind plus nine.
02:DECC   8   8   JML $08C690       ; Select the flight sequence and return before any motion.
```

### 02:DED0

Advance growth independently of the lifetime counter.

```asm
; Source    M   X   Instruction       Interpretation
02:DED0   8   8   JSL $08C673       ; Consume one duration unit.
02:DED4   8   8   JML $00D859       ; Attempt output. Growth checks no activity byte here.
```

### 02:DED8

Flight retires on a cleared activity byte or the terminal decrement.

```asm
; Source    M   X   Instruction       Interpretation
02:DED8   8   8   LDA $0E
02:DEDA   8   8   BNE $02:DEE0      ; Nonzero enters the timer path.
02:DEDC   8   8   JML $00DB67       ; Retire without any more movement or contact.
```

### 02:DEE0

Each surviving flight update moves, tests contact and then considers flicker.

```asm
; Source    M   X   Instruction       Interpretation
02:DEE0   8   8   DEC $37           ; Predecrement lifetime.
02:DEE2   8   8   BEQ $02:DEDC      ; Zero retires without a sixtieth step.
02:DEE4   8   8   JSL $00D9AF       ; Integrate signed speed into the two 24-bit coordinates.
02:DEE8   8   8   JSL $08D752       ; Run the contact service before deciding whether to output.
02:DEEC   8   8   LDA $37
02:DEEE   8   8   CMP #$14          ; Compare remaining count to 20.
02:DEF0   8   8   BCS $02:DEF5      ; At least 20 always reaches output.
02:DEF2   8   8   LSR A             ; Move count bit zero into carry.
02:DEF3   8   8   BCC $02:DEF9      ; Even counts below 20 skip the camera and output helper.
02:DEF5   8   8   JML $00D859       ; Visible candidates use the camera test.
```

### 02:DEF9

Skip output on the dark part of a flicker cycle.

```asm
; Source    M   X   Instruction       Interpretation
02:DEF9   8   8   RTL               ; The position update already ran.
```

### 02:DEFA

Apply signed byte muzzle offsets once, using data bank $06.

```asm
; Source    M   X   Instruction       Interpretation
02:DEFA   8   8   REP #$20
02:DEFC  16   8   LDA $0B           ; The accumulator reads two bytes but TAX retains only the low byte after ASL.
02:DEFE  16   8   ASL A
02:DEFF  16   8   TAX               ; Index each pair by twice the kind.
02:DF00  16   8   LDA $DFFD,X       ; Read Y first.
02:DF03  16   8   AND #$00FF        ; Discard the adjacent data byte.
02:DF06  16   8   BIT #$0080
02:DF09  16   8   BEQ $02:DF0E      ; Positive or zero keeps a zero high byte.
02:DF0B  16   8   ORA #$FF00        ; Sign-extend negative Y.
02:DF0E  16   8   CLC
02:DF0F  16   8   ADC $08
02:DF11  16   8   STA $08           ; Add to integer Y without changing the fraction.
02:DF13  16   8   LDA $DFFC,X       ; Read X at pair start.
02:DF16  16   8   AND #$00FF        ; Keep a byte.
02:DF19  16   8   BIT #$0080
02:DF1C  16   8   BEQ $02:DF21      ; Zero extension is sufficient if bit 7 is clear.
02:DF1E  16   8   ORA #$FF00        ; Sign-extend the X offset.
02:DF21  16   8   BIT $10           ; Word BIT reads facing from +$11 bit 6.
02:DF23  16   8   BVC $02:DF29      ; A clear bit keeps the left-facing negative X.
02:DF25  16   8   EOR #$FFFF        ; Complement then increment to reflect X.
02:DF28  16   8   INC A
02:DF29  16   8   CLC
02:DF2A  16   8   ADC $05
02:DF2C  16   8   STA $05           ; Store integer X without changing the fraction.
02:DF2E  16   8   SEP #$20
02:DF30   8   8   RTS
```

### 02:DF31

Use the low byte of a sector lookup and four bytes per speed pair.

```asm
; Source    M   X   Instruction       Interpretation
02:DF31   8   8   REP #$20
02:DF33  16   8   LDX $0B           ; X stays 8-bit, selecting one of three kinds.
02:DF35  16   8   LDA $E002,X       ; Read a word whose low byte is the left sector.
02:DF38  16   8   BIT $10
02:DF3A  16   8   BVC $02:DF3F      ; Facing clear uses this sector.
02:DF3C  16   8   LDA $E005,X       ; Read the right sector instead.
02:DF3F  16   8   ASL A             ; Multiply by four across both shifts.
02:DF40  16   8   ASL A
02:DF41  16   8   TAX               ; TAX trims the shifted high byte.
02:DF42  16   8   LDA $F324,X       ; Read signed 8.8 X speed.
02:DF45  16   8   STA $1A           ; Store it before returning.
02:DF47  16   8   LDA $F326,X       ; Read signed upward speed.
02:DF4A  16   8   STA $1C           ; Store it for subtraction during movement.
02:DF4C  16   8   SEP #$20
02:DF4E   8   8   RTS
```

### 00:D9AF

Integrate a beam with independent carry and borrow across each 24-bit coordinate.

```asm
; Source    M   X   Instruction       Interpretation
00:D9AF   8   8   PHP
00:D9B0   8   8   REP #$21          ; Widen A and clear carry.
00:D9B2  16   8   LDA $04
00:D9B4  16   8   ADC $1A           ; Add X speed to fraction and low integer byte.
00:D9B6  16   8   STA $04           ; Store both low position bytes.
00:D9B8  16   8   SEP #$20
00:D9BA   8   8   LDA #$00
00:D9BC   8   8   BIT $1B
00:D9BE   8   8   BPL $00:D9C1      ; Keep high extension zero for nonnegative X speed.
00:D9C0   8   8   DEC A             ; Use $FF for a negative speed.
00:D9C1   8   8   ADC $06           ; Include carry in the high byte.
00:D9C3   8   8   STA $06           ; Finish X.
00:D9C5   8   8   REP #$20
00:D9C7  16   8   SEC
00:D9C8  16   8   LDA $07
00:D9CA  16   8   SBC $1C           ; Subtract upward speed from the lower Y word.
00:D9CC  16   8   STA $07           ; Store it.
00:D9CE  16   8   SEP #$20
00:D9D0   8   8   STZ $0000         ; Clear absolute scratch byte zero.
00:D9D3   8   8   BIT $1D
00:D9D5   8   8   BPL $00:D9DA      ; A nonnegative upward speed needs no sign extension.
00:D9D7   8   8   DEC $0000         ; Build the negative extension byte.
00:D9DA   8   8   LDA $09
00:D9DC   8   8   SBC $0000         ; Subtract extension with borrow.
00:D9DF   8   8   STA $09           ; Finish Y.
00:D9E1   8   8   PLP               ; Restore caller flags.
```

### 00:D9E2

Return from beam movement.

```asm
; Source    M   X   Instruction       Interpretation
00:D9E2   8   8   RTL               ; The beam caller used byte A and indexes.
```

### 00:D813

Test wall retention using unsigned, wrapped coordinate differences.

```asm
; Source    M   X   Instruction       Interpretation
00:D813   8   8   REP #$20
00:D815  16   8   SEC
00:D816  16   8   LDA $05
00:D818  16   8   SBC $1E5D         ; Subtract camera X.
00:D81B  16   8   CLC
00:D81C  16   8   ADC #$0040
00:D81F  16   8   CMP #$0180
00:D822  16   8   BCS $00:D831      ; After adding 64, reject unsigned values at least 384.
00:D824  16   8   SEC
00:D825  16   8   LDA $08
00:D827  16   8   SBC $1E60         ; Subtract camera Y.
00:D82A  16   8   CLC
00:D82B  16   8   ADC #$0040
00:D82E  16   8   CMP #$0160        ; After adding 64, require less than 352.
00:D831  16   8   SEP #$20          ; Return byte A without disturbing carry.
00:D833   8   8   RTL               ; In ordinary coordinates retain X from -64 through 319 and Y from -64 through 287.
```

### 00:D859

Camera test shared by growth, visible flight calls and the active body.

```asm
; Source    M   X   Instruction       Interpretation
00:D859   8   8   REP #$20
00:D85B  16   8   SEC
00:D85C  16   8   LDA $05
00:D85E  16   8   SBC $1E5D         ; Subtract camera X.
00:D861  16   8   CLC
00:D862  16   8   ADC #$0020
00:D865  16   8   CMP #$0140
00:D868  16   8   BCS $00:D879      ; Reject X outside -32 through 287 after the bias.
00:D86A  16   8   SEC
00:D86B  16   8   LDA $08
00:D86D  16   8   SBC $1E60         ; Subtract camera Y.
00:D870  16   8   CLC
00:D871  16   8   ADC #$0010
00:D874  16   8   CMP #$0100
00:D877  16   8   BCC $00:D87E      ; Accept Y from -16 through 239 after the bias.
00:D879  16   8   SEP #$20
00:D87B   8   8   STZ $0E           ; Out of bounds clears the activity and output byte.
00:D87D   8   8   RTL
```

### 00:D87E

On camera acceptance set the output flag and dispatch by group.

```asm
; Source    M   X   Instruction       Interpretation
00:D87E  16   8   SEP #$20
00:D880   8   8   LDA #$81
00:D882   8   8   STA $0E           ; Store $81 for the next pass.
00:D884   8   8   SEP #$30
00:D886   8   8   LDX $12
00:D888   8   8   BPL $00:D88C      ; A nonnegative group indexes the table directly.
00:D88A   8   8   LDX #$0A          ; Map negative selectors to $0A.
00:D88C   8   8   JMP ($D88F,X)     ; Continue to the output service.
```

### 00:DB4B

Only linked wall actors release the placement here.

```asm
; Source    M   X   Instruction       Interpretation
00:DB4B   8   8   SEP #$20
00:DB4D   8   8   REP #$10
00:DB4F   8  16   LDX $0C           ; Load the placement pointer in 16-bit X.
00:DB51   8  16   BEQ $00:DB5C      ; No link skips the status write.
00:DB53   8  16   PHB
00:DB54   8  16   LDA #$7E
00:DB56   8  16   PHA
00:DB57   8  16   PLB               ; Temporarily set bank $7E.
00:DB58   8  16   STZ $0000,X       ; Clear one status byte.
00:DB5B   8  16   PLB               ; Restore the inherited data bank.
```

### 00:DB5C

Mounted retirement clears headers without interpreting the parent pointer as a marker.

```asm
; Source    M   X   Instruction       Interpretation
00:DB5C   8   8   REP #$20          ; Detached children enter with byte indexes. After a marker clear the unused indexes can be 16-bit.
00:DB5E  16   8   STZ $00           ; Clear activation and state.
00:DB60  16   8   STZ $02           ; Clear both substates.
00:DB62  16   8   STZ $0E           ; Clear activity and flags. Timer +$33 survives this routine.
00:DB64  16   8   SEP #$20          ; Only A is narrowed.
00:DB66   8   8   RTL
```

### 00:DB67

Projectile retirement clears selected words only.

```asm
; Source    M   X   Instruction       Interpretation
00:DB67   8   8   REP #$20
00:DB69  16   8   STZ $00           ; Clear activation and main state.
00:DB6B  16   8   STZ $02           ; Clear both substates.
00:DB6D  16   8   STZ $0E           ; Clear activity and flags.
00:DB6F  16   8   STZ $2C           ; Clear the extra word at +$2C. Neither coordinate fraction is cleared.
00:DB71  16   8   SEP #$20
00:DB73   8   8   RTL
```

### 08:C690

Resolve the Barite family and the selector-relative displacement.

```asm
; Source    M   X   Instruction       Interpretation
08:C690   8   8   PHP
08:C691   8   8   PHB
08:C692   8   8   REP #$30
08:C694  16  16   STA $000E         ; Save the incoming selector in absolute scratch.
08:C697  16  16   LDA $16           ; Read the family byte and its neighbor.
08:C699  16  16   AND #$00FF
08:C69C  16  16   STA $000C         ; Save the masked family index.
08:C69F  16  16   ASL A
08:C6A0  16  16   CLC
08:C6A1  16  16   ADC $000C         ; Form three times the family.
08:C6A4  16  16   TAX
08:C6A5  16  16   LDA $2FA000,X     ; Family $28 gives $2F:A078. Read the low word of its pointer.
08:C6A9  16  16   STA $14           ; Store it as the temporary base.
08:C6AB  16  16   SEP #$20
08:C6AD   8  16   LDA $2FA002,X     ; Read the bank byte at $2F:A07A.
08:C6B1   8  16   PHA
08:C6B2   8  16   PLB               ; Set DB to that bank.
08:C6B3   8  16   REP #$20
08:C6B5  16  16   LDA $000E
08:C6B8  16  16   AND #$00FF
08:C6BB  16  16   ASL A             ; Double the masked selector.
08:C6BC  16  16   TAY
08:C6BD  16  16   LDA ($14),Y       ; Read a relative word at the selector offset.
```

### 08:C6BF

For these selectors the shifted byte has cleared carry, so adding the relative word gives the live record.

```asm
; Source    M   X   Instruction       Interpretation
08:C6BF  16  16   ADC $14           ; Add the family base to the selector displacement.
08:C6C1  16  16   STA $14           ; Update the record pointer. When reached from the advance path X is 8-bit. The selector path has X16. The next instruction normalizes both.
08:C6C3  16  16   SEP #$30
08:C6C5   8   8   LDA ($14)         ; Read the duration.
08:C6C7   8   8   STA $13           ; Set the countdown.
08:C6C9   8   8   LDY #$01
08:C6CB   8   8   LDA ($14),Y       ; Read the flags at record byte one.
08:C6CD   8   8   STA $0F           ; Install the flags examined by the firing branches.
08:C6CF   8   8   INY
08:C6D0   8   8   LDA ($14),Y
08:C6D2   8   8   STA $17           ; Store the frame request.
08:C6D4   8   8   LDA #$80
08:C6D6   8   8   TSB $17           ; Mark the request pending.
08:C6D8   8   8   PLB               ; Restore DB.
08:C6D9   8   8   PLP               ; Restore caller widths.
```

### 08:C6DA

Animation return to these byte-mode callers.

```asm
; Source    M   X   Instruction       Interpretation
08:C6DA   8   8   RTL               ; Resume the controller.
```

### 08:C673

Establish which update first sees a script flag.

```asm
; Source    M   X   Instruction       Interpretation
08:C673   8   8   PHP
08:C674   8   8   PHB
08:C675   8   8   SEP #$30
08:C677   8   8   DEC $13           ; Decrement the active duration first.
08:C679   8   8   BNE $08:C6D8      ; If still positive the current flags remain until another visit.
08:C67B   8   8   LDA #$2F          ; Select bank $2F for the next record.
08:C67D   8   8   PHA
08:C67E   8   8   PLB
08:C67F   8   8   REP #$21
08:C681  16   8   LDA $14
08:C683  16   8   ADC #$0003        ; Advance three bytes.
08:C686  16   8   LDY $0F
08:C688  16   8   BPL $08:C6C1      ; With no terminal bit install the next record.
08:C68A  16   8   STA $14           ; Otherwise point at the relative loop displacement.
08:C68C  16   8   ADC ($14)         ; Add that displacement to its own address.
08:C68E  16   8   BRA $08:C6C1      ; Install the resolved record.
```

## Sources

- `docs/enemies/native/review/X2-BariteLaser.md`
- `docs/enemies/native/review/X2-SemanticPlacement.md`
- `docs/enemies/native/direct-control-source.json`
- `docs/enemies/native/direct-control-batches.md`
- `docs/enemies/native/projectile-source.json`
- `docs/enemies/projectile-review.md`
- `XSharp.Enemies.X2/Enemies/Functional/BariteLaser.cs`
- `XSharp.Enemies.X2/Roster.cs`
- `XSharp.Enemies.X2/Module.cs`
- `XSharp.Enemies.X2/X2ActorDispatcher.cs`
- `XSharp.Enemies.Common/Native/OriginalAnimatedEnemy.cs`
- `XSharpShared/Engine/Enemies/Native/NativeSpriteAnimation.cs`
- `XSharp.Tests/X2BariteLaserReviewTests.cs`
- `XSharp.Tests/X2SemanticPlacementReviewTests.cs`
- `XSharp.LevelSandbox/Assets/Levels/X2/09.xlevel`
- `tools/parity/test_x2_strike_receivers.py`

## Open questions

- The documented SHA-256 spans for the 480-byte body and 206-byte projectile agree with this image. The matching ROM stream and package counts establish available sources. Camera admission, actual free slots, prior slot contents and game timing were not observed. Stage and index numbers are decimal.
- All 54 relevant native records and their ordered original_object entries matched the image in the 13 packages. Direct $2D counts for stages 03, 04, 05, 09 and 10 are 7, 4, 4, 8 and 9. Source bytes $00, $01, $40 and $41 occur 2, 13, 4 and 13 times. At unchanged parent coordinates, the four mounted child seeds would be (1862,1200), (1878,1424), (1946,1168) and (1962,1392). No source requests both mounts. The two-request case follows from code alone.
- Stage 09 uses original_object for all four relevant $2C rows. Their source values are $40, $40, $80 and $80. The reviewed X2 module and roster register BariteLaser but show no corresponding Probe 8201-U constructor assigning Carrier. The placement test injects the mounted source bits without a parent. That test cannot establish attachment or firing in the packaged stage.
- BariteLaser initializes CarrierInitialDelay to 120. Neither the native enemy allocator, the parent constructor, the common setup nor the mounted branch writes +$33 before its first decrement. With initial byte t, selector 8 starts on valid mounted visit t for 1..255 or visit 256 for zero. This is a conditional result. Unrelated prior writes or bulk clears could change t. It is unsafe to prescribe 256 as an unconditional replacement.
- The native parent check accepts a replacement $2C in the same slot. Managed code uses a live ContentEnemy reference and tests MarkedToRemove without checking ID. It copies the full Y position and calls Kill on the first invalid check. Native code copies only the integer word, retains fractions and sets main state 4 on failure. Its common hit and output tail can still run before next-dispatch cleanup. No visible discrepancy has been measured.
- FireLasers checks global entity capacity per child. X2ActorDispatcher has a separate eight-slot projectile pool, but this method does not call it. Native capacity zero, one, two or at least three gives no beams, kind 2, kinds 2 and 1, or all three respectively. Integer-only coordinate copying can preserve prior slot fractions, while the C# method copies Origin. No crowded-room comparison was run.
- The script timing below counts local visits, not display frames. Native movement, terrain contact, weapon hits, drops, sprite submission and restricted-pass scheduling have additional external conditions. Full combat parity and frame-visible output remain unverified.
- The selector timing is counted from the first visit that checks flags. Sequence 3 has 29 ordinary decrements before the one-visit release, then 15 before its terminal check. Sequence 8 has the same lead-in and ten later decrements. With uninterrupted calls an established mount attempts releases 161 visits apart. A fixed-height wall cycle takes 166 between releases because 60 visits of recovery precede another 60 of waiting. Variable-height alignment adds between one and 24 probes, at most 23 steps. These results count eligible visits only.
- The XSharp beam regression disables automatic offscreen removal. The native camera test can clear +$0E during output, causing retirement before the next flight decrement. Flicker skips that output call on even counts below 20, leaving the earlier movement and contact call intact. No visible frame or hit outcome follows from the camera predicate alone.
- B51. The original allocator returns with X16 at both mount constructors. See the new $07:DF4F review for the camera, marker order, damage and pull tests. Slot identities there assume one wall slot followed by three occupied carrier records.
