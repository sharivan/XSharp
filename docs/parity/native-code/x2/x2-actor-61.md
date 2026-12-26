# X2 — Serges Tank body, four guns and linked parts

X2 USA type 3 actor $61 is the Serges Tank in the boss index and catalog. Stage $0A has one placement, event #69, subtype $00 at (2624,368). The stage word at $29:D3E5 leads to $29:F80F and its final record at $29:FA19 agrees with the level package. This marks the trigger location. After loading, the body moves from (3040,352), creates linked guns, two followers and a separate $63 actor. Gun losses advance the tank and the final loss triggers a delayed map change. The X2 boss module has no explicit $61 registration. These are static observations, separate from the $56 encounter.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor D | +$00 | 1 | Active marker. Allocation checks the word including +$01. | `00:D1C9`, `03:D1C6`, `03:D3FD` |
| Actor D | +$01 | 1 | Even phase index into the table for the current role. | `03:D0DC`, `03:D37D`, `03:D542`, `03:D5B1` |
| Body D | +$02 | 1 | Even substep, using different tables for entrance and active movement. | `03:D0E7`, `03:D2B3`, `03:D30A`, `03:D35F` |
| Actor D | +$05 | 2 | Integer X. The fractional byte is at +$04. | `03:D173`, `03:D3CD`, `03:D40E`, `03:D569` |
| Actor D | +$08 | 2 | Integer Y. The fractional byte is at +$07. | `03:D17C`, `03:D3D6`, `03:D413`, `03:D572` |
| Actor D | +$0A | 1 | Type 3 ID. Setup also writes IDs into the other object pools. | `00:D221`, `03:D1A1`, `03:D1CB`, `03:D221`, `03:D402` |
| Actor D | +$0B | 1 | $61 role, with 0 for body, 2 for guns and 4 or 6 for followers. | `03:D0CE`, `03:D1D0`, `03:D1F4`, `03:D20D`, `03:D59E` |
| Actor D | +$0E | 1 | Activity and visibility flags tested by contact services. The dispatcher clears bit 7. | `00:D21F`, `03:D131`, `03:D396` |
| Follower D | +$11 | 1 | Attribute byte. Role 4 forces bits 4 and 5. | `03:D557` |
| Follower D | +$12 | 1 | Follower value 4 or 6, separate from the body word at this offset. | `03:D551`, `03:D5C0` |
| Body D | +$12 | 4 | Two reference words for the scroll calculation at $00:D228. | `03:D169`, `03:D16E`, `03:D25E` |
| Body D | +$1A | 4 | Signed 8.8 velocities X and Y. Each motion call adds X and subtracts Y. | `03:D18D`, `03:D18F`, `03:D263`, `03:D357` |
| Gun D | +$1A | 2 | Saved integer X during a paired explosion request. | `03:D4E4`, `03:D4F3`, `03:D51B`, `03:D52A` |
| Gun D | +$1C | 1 | Last gun delay in eligible phase 6 calls. | `03:D48D`, `03:D498` |
| Actor D | +$20 | 2 | Collision descriptor in DBR $06. The gun address is constructed from its ordinal. | `03:D164`, `03:D29A`, `03:D33D`, `03:D368`, `03:D3AB` |
| Actor D | +$22 | 4 | Previous X and Y words captured before dispatch for movement transfer. | `00:D215`, `00:D219`, `03:D2BE` |
| Actor D | +$26 | 1 | Player contact value 4 for the body and guns. | `03:D129`, `03:D39E` |
| Actor D | +$27 | 1 | HP, with the low seven bits tested on gun hits. | `03:D125`, `03:D39A`, `03:D3E4`, `03:D3E6` |
| Actor D | +$28 | 1 | Weapon response index, initially 0 on body and guns. Guns select $1D when activated. | `03:D12B`, `03:D390`, `03:D3B9` |
| Body D | +$2C | 1 | Contact flags. The player transfer test ignores bit 7. | `03:D2A0`, `03:D2B8`, `03:D2BA`, `03:D36E` |
| Actor D | +$30 | 1 | Nonzero suppresses the $08:D79A weapon scan. | `03:D12D`, `03:D392`, `03:D3DE` |
| Actor D | +$33 | 1 | Body movement timer or gun sweep timer. Also reused for the final loop. | `03:D31A`, `03:D348`, `03:D35B`, `03:D480`, `03:D4B7`, `03:D504`, `03:D50F` |
| Body D | +$34 | 1 | Shadow count from the low byte of the initial word 4. | `03:D188`, `03:D2FC`, `03:D34A` |
| Body D | +$35 | 2 | Entrance countdown overwrites the earlier high count byte. | `03:D22C`, `03:D279` |
| Gun or follower D | +$34 | 2 | Parent direct-page address copied from TDC. These reads have no local lifetime check. | `03:D1DA`, `03:D1FA`, `03:D213`, `03:D3C4`, `03:D4AA`, `03:D561` |
| Gun D | +$36 | 1 | Twice the gun ordinal. Double again to select four-byte records or halve for the map selector. | `03:D1D4`, `03:D3A2`, `03:D3BD`, `03:D3F3`, `03:D405`, `03:D45C` |
| WRAM | $1E5D | 2 | Camera X compared against the upper limit set by the body. | `03:D242`, `03:D245`, `03:D237` |
| WRAM | $1F53 | 2 | Initialized as a word. The count comparison and both gun decrements use only its low byte. | `03:D185`, `03:D2FE`, `03:D473`, `03:D490`, `03:D53A` |
| WRAM $7F | $CD90 | 4 | Body X and Y mirror words. | `03:D175`, `03:D17E`, `03:D26F`, `03:D275`, `03:D2D2`, `03:D2D8`, `03:D2EF` |
| WRAM $7F | $CD94 | 1 | Shared progression. Body writes 0, 1 and 3. Guns test nonzero. | `03:D13D`, `03:D289`, `03:D30E`, `03:D3B1` |
| WRAM $7F | $CD95 | 1 | Requested gun ordinal from $63. Matching requests clear to $FF even on failure. | `02:CE8D`, `03:D15B`, `03:D3EE`, `03:D426` |
| WRAM $7F | $CD96 | 1 | Shared state set to 4 on the zero-count path. | `03:D314` |
| WRAM $7F | $CD97 | 1 | Single gun-loss notification to $63. Additional writes before acknowledgment can coalesce. | `03:D141`, `03:D465`, `02:CD8F`, `02:CDA9` |
| WRAM $7F | $CD98 | 4 | Four byte flags indexed by gun ordinal, set on break even before the last decrement. | `03:D145`, `03:D149`, `03:D14D`, `03:D151`, `03:D46F`, `02:CE92` |
| WRAM $7F | $CD9C | 1 | Zero at setup. Peer writes $0A. Any nonzero value changes the body phase and releases both followers. | `03:D155`, `02:D0E3`, `03:D2DE`, `03:D590` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FC50` | `36 FE` | `80` | `80:FE36` | `00:D225` | ID $61. Same-bank word in the $80 mirror of $00:FC50. |
| `80:FE37` | `CE D0 03` | encoded | `03:D0CE` | `80:FE36` | Long operand of the $61 bridge. |
| `03:D0D4` | `DC D0` | `03` | `03:D0DC` | `03:D0D0` | Role 0. Body. |
| `03:D0D6` | `7D D3` | `03` | `03:D37D` | `03:D0D0` | Role 2. Gun. |
| `03:D0D8` | `42 D5` | `03` | `03:D542` | `03:D0D0` | Role 4. First follower. |
| `03:D0DA` | `B1 D5` | `03` | `03:D5B1` | `03:D0D0` | Role 6. Second follower. |
| `03:D0E1` | `E7 D0` | `03` | `03:D0E7` | `03:D0DE` | Body phase 0. Entrance. |
| `03:D0E3` | `8E D2` | `03` | `03:D28E` | `03:D0DE` | Body phase 2. Active. |
| `03:D0E5` | `63 D3` | `03` | `03:D363` | `03:D0DE` | Body phase 4. Solid body. |
| `03:D0EC` | `F4 D0` | `03` | `03:D0F4` | `03:D0E9` | Entrance step 0. Request load. |
| `03:D0EE` | `14 D1` | `03` | `03:D114` | `03:D0E9` | Entrance step 2. Build encounter. |
| `03:D0F0` | `40 D2` | `03` | `03:D240` | `03:D0E9` | Entrance step 4. Camera wait. |
| `03:D0F2` | `63 D2` | `03` | `03:D263` | `03:D0E9` | Entrance step 6. Approach. |
| `03:D2F6` | `FC D2` | `03` | `03:D2FC` | `03:D2B5` | Movement step 0. Compare counts. |
| `03:D2F8` | `57 D3` | `03` | `03:D357` | `03:D2B5` | Movement step 2. Integrate. |
| `03:D2FA` | `62 D3` | `03` | `03:D362` | `03:D2B5` | Movement step 4. Hold. |
| `03:D382` | `8C D3` | `03` | `03:D38C` | `03:D37F` | Gun phase 0. Initialize. |
| `03:D384` | `B1 D3` | `03` | `03:D3B1` | `03:D37F` | Gun phase 2. Track and fire. |
| `03:D386` | `2B D4` | `03` | `03:D42B` | `03:D37F` | Gun phase 4. Break. |
| `03:D388` | `98 D4` | `03` | `03:D498` | `03:D37F` | Gun phase 6. Delay. |
| `03:D38A` | `A1 D4` | `03` | `03:D4A1` | `03:D37F` | Gun phase 8. Sweep. |
| `03:D547` | `4B D5` | `03` | `03:D54B` | `03:D544` | Role 4 phase 0. Initialize and follow. |
| `03:D549` | `5F D5` | `03` | `03:D55F` | `03:D544` | Role 4 phase 2. Follow. |
| `03:D5B6` | `BA D5` | `03` | `03:D5BA` | `03:D5B3` | Role 6 phase 0. Initialize. |
| `03:D5B8` | `5F D5` | `03` | `03:D55F` | `03:D5B3` | Role 6 phase 2. Follow. |
| `04:DF5C` | `08 ED` | `04` | `04:ED08` | `2A:A833` | Stage $0A map 0 for gun 0. |
| `04:DF5E` | `2B ED` | `04` | `04:ED2B` | `2A:A833` | Stage $0A map 1 for gun 1. |
| `04:DF60` | `43 ED` | `04` | `04:ED43` | `2A:A833` | Stage $0A map 2 for gun 2. |
| `04:DF62` | `66 ED` | `04` | `04:ED66` | `2A:A833` | Stage $0A map 3 for gun 3. |
| `04:DF64` | `7E ED` | `04` | `04:ED7E` | `2A:A833` | Stage $0A map 4 for the body change. |
| `04:DF66` | `A9 ED` | `04` | `04:EDA9` | `2A:A833` | Stage $0A map 5 for the body change. |
| `04:DF68` | `B6 ED` | `04` | `04:EDB6` | `2A:A833` | Stage $0A map 6 for the body change. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:8036

Data-bank setup after the word copy.

```asm
; Source    M   X   Instruction       Interpretation
00:8036  16  16   SEP #$30          ; Narrow both registers from the copy loop.
00:8038   8   8   LDA #$06
00:803A   8   8   PHA
00:803B   8   8   PLB               ; Install DBR $06 for ordinary data reads. Program-bank jump tables use a different bank.
```

### 00:D1C1

Normal type 3 update loop.

```asm
; Source    M   X   Instruction       Interpretation
00:D1C1   8   8   REP #$20
00:D1C3  16   8   LDA #$0D18
00:D1C6  16   8   TCD               ; Use each 64-byte actor record as direct page.
00:D1C7  16   8   SEP #$30          ; Set M8 and X8 before dispatch.
00:D1C9   8   8   LDA $00
00:D1CB   8   8   BEQ $00:D1D0
00:D1CD   8   8   JSR $D211         ; Call only active slots. The selected bridge returns here by RTS.
00:D1D0   8   8   LDA $1F27
00:D1D3   8   8   BNE $00:D1FE      ; A nonzero $1F27 changes the traversal path.
00:D1D5   8   8   REP #$21
00:D1D7  16   8   TDC
00:D1D8  16   8   ADC #$0040
00:D1DB  16   8   CMP #$10D8
00:D1DE  16   8   BCC $00:D1C6      ; The normal scan ends before $10D8 after 15 records.
00:D1E0  16   8   SEP #$30
00:D1E2   8   8   RTS
```

### 00:D211

Save position and index a program-bank word table.

```asm
; Source    M   X   Instruction       Interpretation
00:D211   8   8   REP #$20
00:D213  16   8   LDA $05
00:D215  16   8   STA $22           ; Remember prior integer X in +$22.
00:D217  16   8   LDA $08
00:D219  16   8   STA $24           ; Remember prior integer Y in +$24.
00:D21B  16   8   SEP #$20
00:D21D   8   8   LDA #$80
00:D21F   8   8   TRB $0E           ; Clear bit 7 before the actor update.
00:D221   8   8   LDA $0A
00:D223   8   8   ASL A
00:D224   8   8   TAX
00:D225   8   8   JMP ($FB8E,X)     ; With M8/X8, ID $61 doubles to $C2. $FB8E + $C2 selects $FC50 in PB $00 or its $80 mirror.
```

### 80:FE36

Type 3 ID $61 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FE36   8   8   JSL $03D0CE       ; JSL enters bank $03 with actor D and byte indexes intact.
80:FE3A   8   8   RTS               ; The long return lands here for the short return to the actor loop.
```

### 03:D0CE

Select a role by unscaled byte offset.

```asm
; Source    M   X   Instruction       Interpretation
03:D0CE   8   8   LDX $0B           ; The placement uses +$0B = 0. Runtime children use 2, 4 or 6.
03:D0D0   8   8   JSR ($D0D4,X)     ; JSR through a PB $03 word. No bounds check or scaling.
03:D0D3   8   8   RTL               ; A role returns with RTS, then RTL returns to the bridge.
```

### 03:D0DC

Body phase dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
03:D0DC   8   8   LDX $01
03:D0DE   8   8   JMP ($D0E1,X)     ; Use +$01 directly as a byte index.
```

### 03:D0E7

Body entrance dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
03:D0E7   8   8   LDX $02
03:D0E9   8   8   JMP ($D0EC,X)     ; Even +$02 selects one of four setup steps.
```

### 03:D0F4

Request encounter setup once.

```asm
; Source    M   X   Instruction       Interpretation
03:D0F4   8   8   LDA #$02
03:D0F6   8   8   STA $02           ; Advance to the load wait before requesting services.
03:D0F8   8   8   LDA #$61
03:D0FA   8   8   JSL $00849D
03:D0FE   8   8   LDA $001F39
03:D102   8   8   BEQ $03:D10A      ; Zero at $00:1F39 bypasses the optional call.
03:D104   8   8   LDA #$26
03:D106   8   8   JSL $008457
03:D10A   8   8   LDA #$01
03:D10C   8   8   STA $1F18         ; Select resource set 1.
03:D10F   8   8   JSL $00AD18       ; Enter the shared load path. The next update checks $0040.
03:D113   8   8   RTS
```

### 03:D114

Wait for loading, then initialize the body.

```asm
; Source    M   X   Instruction       Interpretation
03:D114   8   8   LDA $0040
03:D117   8   8   BNE $03:D113      ; Return through $03:D113 while $0040 is nonzero.
03:D119   8   8   LDA #$02
03:D11B   8   8   TRB $00C1         ; Clear mask $02 in $C1 and then $C2.
03:D11E   8   8   LDA #$02
03:D120   8   8   TRB $00C2
03:D123   8   8   LDA #$7F
03:D125   8   8   STA $27           ; Body HP starts at $7F with contact value 4 and response row 0.
03:D127   8   8   LDA #$04
03:D129   8   8   STA $26
03:D12B   8   8   STZ $28
03:D12D   8   8   STZ $30
03:D12F   8   8   LDA #$01
03:D131   8   8   STA $0E
03:D133   8   8   LDA #$0A
03:D135   8   8   STA $1E99         ; Write $0A to both $1E99 and $1EAA.
03:D138   8   8   STA $1EAA
03:D13B   8   8   LDA #$00
03:D13D   8   8   STA $7FCD94       ; Clear $7F:CD94 and $7F:CD97 through CD9C. This sequence skips CD96.
03:D141   8   8   STA $7FCD97
03:D145   8   8   STA $7FCD98
03:D149   8   8   STA $7FCD99
03:D14D   8   8   STA $7FCD9A
03:D151   8   8   STA $7FCD9B
03:D155   8   8   STA $7FCD9C
03:D159   8   8   LDA #$FF
03:D15B   8   8   STA $7FCD95       ; Set the idle gun request to $FF.
03:D15F   8   8   REP #$20
03:D161  16   8   LDA #$DB5B
03:D164  16   8   STA $20           ; Initial collision data at $06:DB5B under the normal DBR.
03:D166  16   8   LDA #$0280
03:D169  16   8   STA $12           ; Reference X = $0280 and Y = $0480 for the scroll update.
03:D16B  16   8   LDA #$0480
03:D16E  16   8   STA $14
03:D170  16   8   LDA #$0BE0
03:D173  16   8   STA $05           ; Replace event coordinates with X = $0BE0 and Y = $0160 and mirror each word in bank $7F.
03:D175  16   8   STA $7FCD90
03:D179  16   8   LDA #$0160
03:D17C  16   8   STA $08
03:D17E  16   8   STA $7FCD92
03:D182  16   8   LDA #$0004
03:D185  16   8   STA $1F53         ; Initialize the global count and the local shadow with word stores of 4.
03:D188  16   8   STA $34
03:D18A  16   8   LDA #$FF80
03:D18D  16   8   STA $1A           ; Set X velocity to signed $FF80 and clear Y velocity.
03:D18F  16   8   STZ $1C
```

### 03:D191

Create four ID $17 objects in a separate pool.

```asm
; Source    M   X   Instruction       Interpretation
03:D191  16   8   SEP #$20
03:D193   8   8   REP #$10          ; Widen X and Y for addresses and table offsets.
03:D195   8  16   LDY #$0000
03:D198   8  16   JSL $00DA7D       ; $00:DA7D searches $1518 to below $1818 in $30-byte steps. It returns M8/X16 with Y intact.
03:D19C   8  16   INC $0000,X       ; Use returned X immediately. No branch checks pool exhaustion.
03:D19F   8  16   LDA #$17
03:D1A1   8  16   STA $000A,X
03:D1A4   8  16   TYA
03:D1A5   8  16   STA $000B,X       ; Use even subtype values 0, 2, 4 and 6.
03:D1A8   8  16   REP #$20
03:D1AA  16  16   LDA $DB90,Y       ; Read four X words from DBR $06 at $DB90. They give 2848, 2880, 2912 and 2944.
03:D1AD  16  16   STA $0005,X
03:D1B0  16  16   LDA #$0180
03:D1B3  16  16   STA $0008,X       ; All four use Y = 384.
03:D1B6  16  16   SEP #$20
03:D1B8   8  16   INY
03:D1B9   8  16   INY
03:D1BA   8  16   CPY #$0008
03:D1BD   8  16   BNE $03:D198      ; Increment Y twice and repeat until 8.
```

### 03:D1BF

Bind four guns to this direct page.

```asm
; Source    M   X   Instruction       Interpretation
03:D1BF   8  16   LDY #$0000
03:D1C2   8  16   JSL $00DAE5       ; $00:DAE5 searches the type 3 pool ($0D18 to below $10D8, stride $40). Return widths are M8/X16.
03:D1C6   8  16   INC $0000,X       ; All seven type 3 requests here assume space. The failure path returns A = 1 and X at the pool limit.
03:D1C9   8  16   LDA #$61
03:D1CB   8  16   STA $000A,X
03:D1CE   8  16   LDA #$02
03:D1D0   8  16   STA $000B,X       ; Each new $61 is role 2.
03:D1D3   8  16   TYA
03:D1D4   8  16   STA $0036,X       ; Store gun offset 0, 2, 4 or 6.
03:D1D7   8  16   REP #$20
03:D1D9  16  16   TDC
03:D1DA  16  16   STA $0034,X       ; TDC supplies the 16-bit owner record address.
03:D1DD  16  16   SEP #$20
03:D1DF   8  16   INY
03:D1E0   8  16   INY
03:D1E1   8  16   CPY #$0008
03:D1E4   8  16   BNE $03:D1C2      ; Repeat until Y reaches 8.
```

### 03:D1E6

Create both followers and the independent $63 peer.

```asm
; Source    M   X   Instruction       Interpretation
03:D1E6   8  16   JSL $00DAE5
03:D1EA   8  16   INC $0000,X
03:D1ED   8  16   LDA #$61
03:D1EF   8  16   STA $000A,X
03:D1F2   8  16   LDA #$04
03:D1F4   8  16   STA $000B,X
03:D1F7   8  16   REP #$20
03:D1F9  16  16   TDC
03:D1FA  16  16   STA $0034,X       ; Role 4 uses the same parent link at +$34.
03:D1FD  16  16   SEP #$20
03:D1FF   8  16   JSL $00DAE5
03:D203   8  16   INC $0000,X
03:D206   8  16   LDA #$61
03:D208   8  16   STA $000A,X
03:D20B   8  16   LDA #$06
03:D20D   8  16   STA $000B,X
03:D210   8  16   REP #$20
03:D212  16  16   TDC
03:D213  16  16   STA $0034,X       ; Role 6 receives that link too.
03:D216  16  16   SEP #$20
03:D218   8  16   JSL $00DAE5
03:D21C   8  16   INC $0000,X
03:D21F   8  16   LDA #$63
03:D221   8  16   STA $000A,X       ; Assign ID $63, routed by $80:FC54 through $80:FE40 to $02:CC84.
03:D224   8  16   STZ $000B,X       ; Set $63 subtype to zero. No +$34 owner store follows this request.
03:D227   8  16   REP #$20
03:D229  16  16   LDA #$00F0
03:D22C  16  16   STA $35           ; Write 240 over +$35..36. Only the low byte of the earlier +$34 count remains live.
03:D22E  16  16   LDA #$0A00
03:D231  16  16   STA $1E6E         ; Set horizontal camera limits to $0A00 and $0A80.
03:D234  16  16   LDA #$0A80
03:D237  16  16   STA $1E70
03:D23A  16  16   SEP #$30
03:D23C   8   8   LDA #$04
03:D23E   8   8   STA $02           ; Select step 4 and run it immediately.
```

### 03:D240

Wait for exact camera alignment.

```asm
; Source    M   X   Instruction       Interpretation
03:D240   8   8   REP #$20
03:D242  16   8   LDA $1E5D
03:D245  16   8   CMP #$0A80        ; Compare the full camera X word with $0A80.
03:D248  16   8   SEP #$20
03:D24A   8   8   BNE $03:D25E      ; Inequality skips to the scroll request even when X is greater than the target.
03:D24C   8   8   LDA #$02
03:D24E   8   8   TSB $00C1         ; Restore mask $02 in both $C1 and $C2.
03:D251   8   8   LDA #$02
03:D253   8   8   TSB $00C2
03:D256   8   8   LDA #$06
03:D258   8   8   STA $02           ; Step 6 starts on the next update.
03:D25A   8   8   JSL $08DCDD       ; Request the shared player transition.
03:D25E   8   8   JSL $00E26D       ; $00:E26D offers D to $1F42 when $1F3A is clear. $00:D228 computes scroll as reference plus camera minus actor position.
03:D262   8   8   RTS
```

### 03:D263

Integrate the entrance for 240 eligible calls.

```asm
; Source    M   X   Instruction       Interpretation
03:D263   8   8   JSL $00D9AF       ; $00:D9AF adds signed 8.8 X motion and subtracts Y motion, restoring P. At -0.5 per step the nominal endpoint is X = 2920.
03:D267   8   8   JSL $00E26D       ; Submit scroll before publishing the new position pair.
03:D26B   8   8   REP #$20
03:D26D  16   8   LDA $05
03:D26F  16   8   STA $7FCD90
03:D273  16   8   LDA $08
03:D275  16   8   STA $7FCD92
03:D279  16   8   DEC $35           ; Decrement the word at +$35.
03:D27B  16   8   SEP #$20
03:D27D   8   8   BNE $03:D28D      ; SEP changes M and preserves the zero test.
03:D27F   8   8   LDA #$02
03:D281   8   8   STA $01           ; Enter phase 2, clear both substeps and signal activation.
03:D283   8   8   STZ $02
03:D285   8   8   STZ $03
03:D287   8   8   LDA #$01
03:D289   8   8   STA $7FCD94       ; Publish 1 at $7F:CD94.
03:D28D   8   8   RTS
```

### 03:D28E

Active body update and phase exit.

```asm
; Source    M   X   Instruction       Interpretation
03:D28E   8   8   REP #$20
03:D290  16   8   LDA $20
03:D292  16   8   CMP #$DB5F
03:D295  16   8   BNE $03:D2B1      ; Only descriptor $DB5F gets the extra pass.
03:D297  16   8   LDA #$DB8B
03:D29A  16   8   STA $20           ; Temporarily substitute $DB8B and seed +$2C with $80.
03:D29C  16   8   SEP #$20
03:D29E   8   8   LDA #$80
03:D2A0   8   8   STA $2C
03:D2A2   8   8   JSL $08CC7F       ; Resolve player displacement.
03:D2A6   8   8   JSL $08D651       ; Update player side flags. Both helpers restore P.
03:D2AA   8   8   REP #$20
03:D2AC  16   8   LDA #$DB5F
03:D2AF  16   8   STA $20           ; Restore $DB5F before the movement substep.
03:D2B1  16   8   SEP #$20
03:D2B3   8   8   LDX $02
03:D2B5   8   8   JSR ($D2F6,X)     ; Call one of three movement steps via the byte at +$02.
03:D2B8   8   8   LDA $2C
03:D2BA   8   8   AND #$7F
03:D2BC   8   8   BEQ $03:D2C2      ; Skip carrying the player if only bit 7 or no bits are set.
03:D2BE   8   8   JSL $08CD2E       ; Apply the difference from the previous integer position.
03:D2C2   8   8   JSL $00E26D       ; Submit scroll, then process player contact and weapon hits.
03:D2C6   8   8   JSL $08D752
03:D2CA   8   8   JSL $08D79A
03:D2CE   8   8   REP #$20
03:D2D0  16   8   LDA $05
03:D2D2  16   8   STA $7FCD90       ; Refresh both position words in bank $7F.
03:D2D6  16   8   LDA $08
03:D2D8  16   8   STA $7FCD92
03:D2DC  16   8   SEP #$20
03:D2DE   8   8   LDA $7FCD9C
03:D2E2   8   8   BEQ $03:D2F5      ; Stay active while the peer signal is zero.
03:D2E4   8   8   LDA #$04
03:D2E6   8   8   STA $01           ; Move to phase 4 and set both body and shared Y to $0168.
03:D2E8   8   8   REP #$20
03:D2EA  16   8   LDA #$0168
03:D2ED  16   8   STA $08
03:D2EF  16   8   STA $7FCD92
03:D2F3  16   8   SEP #$20
03:D2F5   8   8   RTS
```

### 03:D2FC

Compare the gun counts and handle zero.

```asm
; Source    M   X   Instruction       Interpretation
03:D2FC   8   8   LDA $34
03:D2FE   8   8   CMP $1F53
03:D301   8   8   BEQ $03:D356      ; Equal bytes return at $03:D356 with no movement.
03:D303   8   8   LDA $1F53
03:D306   8   8   BNE $03:D342      ; A nonzero changed count takes the intermediate path. Zero bypasses any outstanding catch-up.
03:D308   8   8   LDA #$04
03:D30A   8   8   STA $02           ; Select the idle movement step 4.
03:D30C   8   8   LDA #$03
03:D30E   8   8   STA $7FCD94       ; Publish $03 at CD94 and $04 at CD96.
03:D312   8   8   LDA #$04
03:D314   8   8   STA $7FCD96
03:D318   8   8   LDA #$60
03:D31A   8   8   STA $33           ; Store $60. The selected step at $03:D362 never decrements it.
03:D31C   8   8   LDA #$80
03:D31E   8   8   LDX #$02
03:D320   8   8   LDY #$01
03:D322   8   8   JSL $08DFB2       ; $08:DFB2 records A = $80, X = 2 and Y = 1 and sets mask 2 at $1E88.
03:D326   8   8   LDA #$04
03:D328   8   8   JSL $2AA800       ; Run map updates 4, 5 and 6 in sequence. $2A:A800 restores D, DBR and P.
03:D32C   8   8   LDA #$05
03:D32E   8   8   JSL $2AA800
03:D332   8   8   LDA #$06
03:D334   8   8   JSL $2AA800
03:D338   8   8   REP #$20
03:D33A  16   8   LDA #$DB5F
03:D33D  16   8   STA $20           ; Switch to $DB5F after the map edits.
03:D33F  16   8   SEP #$20
03:D341   8   8   RTS
```

### 03:D342

Queue one intermediate advance.

```asm
; Source    M   X   Instruction       Interpretation
03:D342   8   8   LDA #$02
03:D344   8   8   STA $02           ; Select movement step 2.
03:D346   8   8   LDA #$40
03:D348   8   8   STA $33           ; Set 64 updates.
03:D34A   8   8   DEC $34           ; Decrease the shadow by one even if more than one gun was lost.
03:D34C   8   8   LDA #$80
03:D34E   8   8   LDX #$02
03:D350   8   8   LDY #$01
03:D352   8   8   JSL $08DFB2       ; Use the same shake request as the zero case.
03:D356   8   8   RTS
```

### 03:D357

Advance a nominal 32 pixels to the left.

```asm
; Source    M   X   Instruction       Interpretation
03:D357   8   8   JSL $00D9AF       ; Integrate once per eligible movement update.
03:D35B   8   8   DEC $33
03:D35D   8   8   BNE $03:D361      ; Keep moving until the byte becomes zero.
03:D35F   8   8   STZ $02           ; Recheck the global count on the following update.
03:D361   8   8   RTS
```

### 03:D362

Stop movement only.

```asm
; Source    M   X   Instruction       Interpretation
03:D362   8   8   RTS               ; Return immediately to the contact and mirror path.
```

### 03:D363

Keep a solid body after the peer signal.

```asm
; Source    M   X   Instruction       Interpretation
03:D363   8   8   REP #$20
03:D365  16   8   LDA #$DB8B
03:D368  16   8   STA $20           ; Use descriptor $DB8B continuously.
03:D36A  16   8   SEP #$20
03:D36C   8   8   LDA #$80
03:D36E   8   8   STA $2C
03:D370   8   8   JSL $08CC7F       ; Resolve displacement and update player side flags.
03:D374   8   8   JSL $08D651
03:D378   8   8   JSL $00E26D       ; Submit scroll. This phase has no local slot release.
03:D37C   8   8   RTS
```

### 03:D37D

Gun phase dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
03:D37D   8   8   LDX $01
03:D37F   8   8   JMP ($D382,X)     ; Use +$01 as an even offset into five words.
```

### 03:D38C

Prepare each gun and enter tracking immediately.

```asm
; Source    M   X   Instruction       Interpretation
03:D38C   8   8   LDA #$02
03:D38E   8   8   STA $01           ; Select phase 2. Clear the initial response and hit gate.
03:D390   8   8   STZ $28
03:D392   8   8   STZ $30
03:D394   8   8   LDA #$01
03:D396   8   8   STA $0E
03:D398   8   8   LDA #$20
03:D39A   8   8   STA $27           ; Each gun starts at 32 HP and contact value 4.
03:D39C   8   8   LDA #$04
03:D39E   8   8   STA $26
03:D3A0   8   8   REP #$20
03:D3A2  16   8   LDA $36
03:D3A4  16   8   AND #$00FF
03:D3A7  16   8   ASL A             ; Masking +$36 to a byte makes ASL clear carry before ADC.
03:D3A8  16   8   ADC #$DB63
03:D3AB  16   8   STA $20           ; Use $DB63 + 2 * gun offset. The four bank $06 records start at DB63, DB67, DB6B and DB6F with identical 0,0,10,10 values.
03:D3AD  16   8   SEP #$20
03:D3AF   8   8   STZ $02           ; Clear +$02 and fall through.
```

### 03:D3B1

Track the body, process contact, then test a firing request.

```asm
; Source    M   X   Instruction       Interpretation
03:D3B1   8   8   LDA $7FCD94
03:D3B5   8   8   BEQ $03:D3BB      ; A zero signal leaves the existing response row unchanged.
03:D3B7   8   8   LDA #$1D
03:D3B9   8   8   STA $28           ; Nonzero selects row $1D.
03:D3BB   8   8   REP #$31
03:D3BD  16  16   LDA $36
03:D3BF  16  16   AND #$00FF
03:D3C2  16  16   ASL A
03:D3C3  16  16   TAY               ; Twice the even gun offset selects byte index 0, 4, 8 or 12.
03:D3C4  16  16   LDX $34           ; Follow the owner pointer with X16.
03:D3C6  16  16   LDA $0005,X
03:D3C9  16  16   CLC
03:D3CA  16  16   ADC $DB73,Y       ; The X words at $06:DB73 + index are all -48.
03:D3CD  16  16   STA $05
03:D3CF  16  16   LDA $0008,X
03:D3D2  16  16   CLC
03:D3D3  16  16   ADC $DB75,Y       ; Y words at $06:DB75 + index are -56, -16, 24 and 64.
03:D3D6  16  16   STA $08
03:D3D8  16  16   SEP #$30
03:D3DA   8   8   JSL $08D752       ; Resolve player contact with M8/X8.
03:D3DE   8   8   JSL $08D79A       ; Weapon scan returns M8/X8 on both the miss and hit paths ($08:D7D0 and $08:DB70).
03:D3E2   8   8   BEQ $03:D3EE      ; Skip lethal processing on a zero return.
03:D3E4   8   8   LDA $27
03:D3E6   8   8   AND #$7F
03:D3E8   8   8   BNE $03:D3EE      ; A qualifying hit and zero low seven HP bits schedule phase 4.
03:D3EA   8   8   LDA #$04
03:D3EC   8   8   STA $01
03:D3EE   8   8   LDA $7FCD95       ; Even a newly lethal hit still reaches this request test.
03:D3F2   8   8   ASL A
03:D3F3   8   8   CMP $36
03:D3F5   8   8   BNE $03:D42A      ; Only a match between twice CD95 and +$36 attempts a shot.
03:D3F7   8   8   JSL $00DB1C       ; $00:DB1C scans eight $40-byte slots starting at $1318. Both exits leave M8/X16.
```

### 03:D3FB

Launch ID $2B from a matched gun.

```asm
; Source    M   X   Instruction       Interpretation
03:D3FB   8  16   BNE $03:D422      ; Nonzero skips the stores. Success at $00:DAFF sets Z with SEP #$22 and keeps the free slot in X16.
03:D3FD   8  16   INC $0000,X       ; Activate the allocated slot.
03:D400   8  16   LDA #$2B
03:D402   8  16   STA $000A,X
03:D405   8  16   LDA $36
03:D407   8  16   STA $000B,X       ; Pass the original even gun offset in +$0B.
03:D40A   8  16   REP #$20
03:D40C  16  16   LDA $05
03:D40E  16  16   STA $0005,X       ; Copy X and Y words without fractional bytes.
03:D411  16  16   LDA $08
03:D413  16  16   STA $0008,X
03:D416  16  16   SEP #$30          ; Return to byte widths before the success-only service.
03:D418   8   8   LDA $36
03:D41A   8   8   LSR A
03:D41B   8   8   CLC
03:D41C   8   8   ADC #$70
03:D41E   8   8   JSL $00851E
```

### 03:D422

Consume a matched request even when the pool is full.

```asm
; Source    M   X   Instruction       Interpretation
03:D422   8   8   SEP #$30          ; Success arrives with X8, failure with X16. Normalize both.
03:D424   8   8   LDA #$FF
03:D426   8   8   STA $7FCD95       ; Restore idle $FF on either outcome. A mismatch jumps past this write.
03:D42A   8   8   RTS
```

### 03:D42B

Break a gun and defer the last count change.

```asm
; Source    M   X   Instruction       Interpretation
03:D42B   8   8   JSL $08E0F0       ; $08:E0F0 attempts a short-lived ID $02 effect at the gun and restores P.
03:D42F   8   8   LDA #$02
03:D431   8   8   STA $0000         ; Set scratch $0000 to 2 and +$11 to $39.
03:D434   8   8   LDA #$39
03:D436   8   8   STA $11
03:D438   8   8   LDY #$27
03:D43A   8   8   JSL $2AD034       ; First of six $2A:D034 calls with Y = $27. Each attempts ID $37 with Y | $80 and +$11 plus scratch. Allocation failure skips creation.
03:D43E   8   8   LDY #$27
03:D440   8   8   JSL $2AD034
03:D444   8   8   LDY #$27
03:D446   8   8   JSL $2AD034
03:D44A   8   8   LDY #$27
03:D44C   8   8   JSL $2AD034
03:D450   8   8   LDY #$27
03:D452   8   8   JSL $2AD034
03:D456   8   8   LDY #$27
03:D458   8   8   JSL $2AD034
03:D45C   8   8   LDA $36
03:D45E   8   8   LSR A
03:D45F   8   8   JSL $2AA800       ; Map update selector is +$36 divided by two, in the range 0..3.
03:D463   8   8   LDA #$01
03:D465   8   8   STA $7FCD97       ; Signal a break at CD97.
03:D469   8   8   LDA $36
03:D46B   8   8   LSR A
03:D46C   8   8   TAX
03:D46D   8   8   LDA #$01
03:D46F   8   8   STA $7FCD98,X     ; Mark the individual gun at CD98 + ordinal.
03:D473   8   8   LDA $1F53
03:D476   8   8   CMP #$01
03:D478   8   8   BNE $03:D490      ; Counts other than 1 decrement and release now.
03:D47A   8   8   LDA #$06
03:D47C   8   8   STA $01           ; The last gun keeps the count at 1 and enters phase 6.
03:D47E   8   8   LDA #$48
03:D480   8   8   STA $33           ; Set a 72-call sweep, initial Y = 416 and a separate 30-call delay.
03:D482   8   8   REP #$20
03:D484  16   8   LDA #$01A0
03:D487  16   8   STA $08
03:D489  16   8   SEP #$20
03:D48B   8   8   LDA #$1E
03:D48D   8   8   STA $1C           ; Only the low byte of +$1C is written.
03:D48F   8   8   RTS
```

### 03:D490

Release an intermediate gun.

```asm
; Source    M   X   Instruction       Interpretation
03:D490   8   8   DEC $1F53         ; Decrement only the low byte of $1F53.
03:D493   8   8   JSL $00DB5C       ; $00:DB5C clears words at +$00, +$02 and +$0E and returns M8.
03:D497   8   8   RTS
```

### 03:D498

Delay the final gun sweep.

```asm
; Source    M   X   Instruction       Interpretation
03:D498   8   8   DEC $1C
03:D49A   8   8   BNE $03:D4A0      ; Count down 30 eligible calls.
03:D49C   8   8   LDA #$08
03:D49E   8   8   STA $01           ; Phase 8 starts on the next dispatch.
03:D4A0   8   8   RTS
```

### 03:D4A1

Sweep upward while following only the owner X.

```asm
; Source    M   X   Instruction       Interpretation
03:D4A1   8   8   REP #$31
03:D4A3  16  16   LDA $36
03:D4A5  16  16   AND #$00FF
03:D4A8  16  16   ASL A
03:D4A9  16  16   TAY
03:D4AA  16  16   LDX $34
03:D4AC  16  16   LDA $0005,X
03:D4AF  16  16   CLC
03:D4B0  16  16   ADC $DB73,Y       ; Reuse the signed X offset while preserving the sweep Y.
03:D4B3  16  16   STA $05
03:D4B5  16  16   SEP #$30
03:D4B7   8   8   DEC $33
03:D4B9   8   8   BEQ $03:D502      ; Zero enters the final burst before testing the low three bits.
03:D4BB   8   8   LDA $33
03:D4BD   8   8   AND #$07
03:D4BF   8   8   BNE $03:D501      ; Emit groups only for remaining counts 64, 56, 48, 40, 32, 24, 16 and 8.
03:D4C1   8   8   LDA #$02
03:D4C3   8   8   STA $0000
03:D4C6   8   8   LDA #$39
03:D4C8   8   8   STA $11
03:D4CA   8   8   LDY #$2C
03:D4CC   8   8   JSL $2AD034       ; Attempt effects with Y selectors $2C, $2D and $2E.
03:D4D0   8   8   LDY #$2D
03:D4D2   8   8   JSL $2AD034
03:D4D6   8   8   LDY #$2E
03:D4D8   8   8   JSL $2AD034
03:D4DC   8   8   JSL $08E0F0       ; Request the first explosion at the current X.
03:D4E0   8   8   REP #$21
03:D4E2  16   8   LDA $05
03:D4E4  16   8   STA $1A           ; Save X in the gun's +$1A word.
03:D4E6  16   8   ADC #$0010
03:D4E9  16   8   STA $05
03:D4EB  16   8   SEP #$20
03:D4ED   8   8   JSL $08E0F0       ; Request another at X + 16 before restoring X.
03:D4F1   8   8   REP #$20
03:D4F3  16   8   LDA $1A
03:D4F5  16   8   STA $05
03:D4F7  16   8   LDA $08
03:D4F9  16   8   SEC
03:D4FA  16   8   SBC #$0010
03:D4FD  16   8   STA $08           ; Move the next group up 16 pixels.
03:D4FF  16   8   SEP #$20
03:D501   8   8   RTS
```

### 03:D502

Attempt five more explosion pairs within one update.

```asm
; Source    M   X   Instruction       Interpretation
03:D502   8   8   LDA #$06
03:D504   8   8   STA $33           ; Seed the loop with 6 and restart Y at 424.
03:D506   8   8   REP #$20
03:D508  16   8   LDA #$01A8
03:D50B  16   8   STA $08
03:D50D  16   8   SEP #$20
03:D50F   8   8   DEC $33
03:D511   8   8   BEQ $03:D53A      ; Pre-decrement gives five iterations at Y = 424, 392, 360, 328 and 296.
03:D513   8   8   JSL $08E0F0       ; Use the same X and X + 16 pair.
03:D517   8   8   REP #$21
03:D519  16   8   LDA $05
03:D51B  16   8   STA $1A
03:D51D  16   8   ADC #$0010
03:D520  16   8   STA $05
03:D522  16   8   SEP #$20
03:D524   8   8   JSL $08E0F0
03:D528   8   8   REP #$20
03:D52A  16   8   LDA $1A
03:D52C  16   8   STA $05
03:D52E  16   8   LDA $08
03:D530  16   8   SEC
03:D531  16   8   SBC #$0020
03:D534  16   8   STA $08           ; Subtract 32 each iteration.
03:D536  16   8   SEP #$20
03:D538   8   8   BRA $03:D50F      ; Repeat in this invocation, without waiting for another update.
```

### 03:D53A

Publish the final gun loss.

```asm
; Source    M   X   Instruction       Interpretation
03:D53A   8   8   DEC $1F53         ; The global count reaches zero only after the 30-call delay and 72-call sweep.
03:D53D   8   8   JSL $00DB5C       ; Clear this slot. The body still needs to execute its count comparison.
03:D541   8   8   RTS
```

### 03:D542

Role 4 dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
03:D542   8   8   LDX $01
03:D544   8   8   JMP ($D547,X)     ; Use +$01 as the offset into two words.
```

### 03:D54B

Initialize role 4 and run its first follow step.

```asm
; Source    M   X   Instruction       Interpretation
03:D54B   8   8   JSL $00DA22       ; $00:DA22 sets phase 2 and uses the $06:A34D pair table indexed by 2 * (ID - 1). The $61 pair at $06:A40D is $8C,$93.
03:D54F   8   8   LDA #$04
03:D551   8   8   STA $12           ; Write 4 to +$12.
03:D553   8   8   LDA $11
03:D555   8   8   ORA #$30
03:D557   8   8   STA $11           ; Force mask $30 in +$11.
03:D559   8   8   LDA #$13
03:D55B   8   8   JSL $08C690       ; Select animation $13. Execution continues into the common step.
```

### 03:D55F

Follow the body and animate only during its movement steps.

```asm
; Source    M   X   Instruction       Interpretation
03:D55F   8   8   REP #$31
03:D561  16  16   LDX $34           ; Load the parent direct page from +$34.
03:D563  16  16   LDA $0005,X
03:D566  16  16   ADC #$0006        ; Use parent X + 6.
03:D569  16  16   STA $05
03:D56B  16  16   LDA $0008,X
03:D56E  16  16   CLC
03:D56F  16  16   ADC #$005A        ; Use parent Y + 90.
03:D572  16  16   STA $08
03:D574  16  16   LDX $34
03:D576  16  16   LDA $0001,X       ; The word at parent +$01 packs phase low and substep high.
03:D579  16  16   CMP #$0600
03:D57C  16  16   BEQ $03:D58A      ; Phase 0 step 6 branches directly to the call with M16/X16.
03:D57E  16  16   LDX $34
03:D580  16  16   LDA $0001,X
03:D583  16  16   CMP #$0202
03:D586  16  16   BNE $03:D58E      ; Phase 2 step 2 takes the narrower path. Other pairs skip animation.
03:D588  16  16   SEP #$30
03:D58A   8   8   JSL $08C673       ; $08:C673 saves P, sets byte widths and restores P at $08:C6D9. Both call widths are valid.
03:D58E   8   8   SEP #$30          ; Force byte widths on all paths.
03:D590   8   8   LDA $7FCD9C
03:D594   8   8   BNE $03:D59B      ; Nonzero CD9C requests effect and release.
03:D596   8   8   JSL $00D859       ; Otherwise test the camera bounds through $00:D859.
03:D59A   8   8   RTS
```

### 03:D59B

Release either follower.

```asm
; Source    M   X   Instruction       Interpretation
03:D59B   8   8   STZ $0000         ; Zero the effect attribute adjustment.
03:D59E   8   8   LDA $0B
03:D5A0   8   8   SEC
03:D5A1   8   8   SBC #$04
03:D5A3   8   8   LSR A
03:D5A4   8   8   CLC
03:D5A5   8   8   ADC #$32          ; Compute $32 + ((role - 4) >> 1).
03:D5A7   8   8   TAY
03:D5A8   8   8   JSL $2AD034       ; Request ID $37 with selector $32 or $33 before the high bit is added.
03:D5AC   8   8   JSL $00DB5C       ; Clear the follower regardless of allocation success.
03:D5B0   8   8   RTS
```

### 03:D5B1

Role 6 dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
03:D5B1   8   8   LDX $01
03:D5B3   8   8   JMP ($D5B6,X)     ; Its second pointer aliases the role 4 follow step.
```

### 03:D5BA

Initialize role 6 and return immediately.

```asm
; Source    M   X   Instruction       Interpretation
03:D5BA   8   8   JSL $00DA22       ; Initialize the common fields including phase 2.
03:D5BE   8   8   LDA #$06
03:D5C0   8   8   STA $12           ; Write 6 to +$12.
03:D5C2   8   8   LDA #$14
03:D5C4   8   8   JSL $08C690       ; Select animation $14.
03:D5C8   8   8   RTS               ; The first follow step waits one update longer than role 4.
```

### 2A:A814

Resolve stage map updates for gun and body losses.

```asm
; Source    M   X   Instruction       Interpretation
2A:A814   8   8   XBA
2A:A815   8   8   LDA #$00
2A:A817   8   8   XBA
2A:A818   8   8   ASL A             ; Scale the selector by two after $2A:A800 cleared the coordinate adjustments.
2A:A819   8   8   TAY
2A:A81A   8   8   PHD
2A:A81B   8   8   PHB
2A:A81C   8   8   LDA #$04
2A:A81E   8   8   PHA
2A:A81F   8   8   PLB               ; Install data bank $04. D becomes zero.
2A:A820   8   8   PEA $0000
2A:A823   8   8   PLD
2A:A824   8   8   REP #$31
2A:A826  16  16   LDA $1FAD
2A:A829  16  16   AND #$00FF
2A:A82C  16  16   ASL A
2A:A82D  16  16   TAX
2A:A82E  16  16   TYA
2A:A82F  16  16   ADC $DE24,X       ; Stage $0A adds $0138 from $04:DE38, yielding table base $04:DF5C.
2A:A832  16  16   TAX
2A:A833  16  16   LDA $DE24,X       ; Read one bank $04 word at the computed byte offset.
2A:A836  16  16   STA $20
```

### 02:CE8C

Linked $63 controller requests a gun.

```asm
; Source    M   X   Instruction       Interpretation
02:CE8C   8   8   TYA
02:CE8D   8   8   STA $7FCD95       ; Publish the ordinal from Y before testing its individual loss flag.
02:CE91   8   8   TAX
02:CE92   8   8   LDA $7FCD98,X
02:CE96   8   8   BEQ $02:CE9B      ; A cleared gun flag allows the following path. A set flag resets +$02.
02:CE98   8   8   STZ $02
02:CE9A   8   8   RTS
```

### 02:CD8F

Peer observes a gun loss.

```asm
; Source    M   X   Instruction       Interpretation
02:CD8F   8   8   LDA $7FCD97       ; Read CD97.
02:CD93   8   8   BEQ $02:CDAD
02:CD95   8   8   LDA $02
02:CD97   8   8   CMP #$0A
02:CD99   8   8   BEQ $02:CDAD      ; Do not interrupt step $0A a second time.
02:CD9B   8   8   STA $38
02:CD9D   8   8   LDA $03
02:CD9F   8   8   STA $39
02:CDA1   8   8   LDA #$0A
02:CDA3   8   8   STA $02           ; Save prior steps at +$38 and +$39, then select step $0A.
02:CDA5   8   8   STZ $03
02:CDA7   8   8   LDA #$00
02:CDA9   8   8   STA $7FCD97       ; Acknowledge CD97.
02:CDAD   8   8   LDA $36
```

### 02:D0D9

Peer supplies the body and follower exit signal.

```asm
; Source    M   X   Instruction       Interpretation
02:D0D9   8   8   LDA $2B
02:D0DB   8   8   AND #$04
02:D0DD   8   8   BEQ $02:D0EB      ; Test bit 2 of this actor's +$2B.
02:D0DF   8   8   LDA #$0A
02:D0E1   8   8   STA $39
02:D0E3   8   8   STA $7FCD9C       ; Set CD9C to $0A on the taken action.
02:D0E7   8   8   LDA #$28
02:D0E9   8   8   STA $33
02:D0EB   8   8   JSL $08C673
02:D0EF   8   8   RTS
```

## Sources

- `docs/bosses/X2.md`
- `EnemyExtractor/Data/catalog.json`
- `EnemyExtractor/RomImage.cs`
- `XSharp.Bosses.X2/Module.cs`
- `XSharp.LevelSandbox/Assets/Levels/X2/10.xlevel`

## Open questions

- The package preserves the original object and the native event. Live spawning, camera alignment, object order, update stalls and pool occupancy need a trace. Timings count eligible handler calls.
- No route through the entire $63 controller or global stage exit is established here. Phase 4 keeps the body active. The visual identities of the followers and effects are unresolved.
