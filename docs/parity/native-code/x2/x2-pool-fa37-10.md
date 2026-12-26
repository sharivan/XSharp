# X2 — Projectile pool ID $10 and its eight subtype offsets

X2 pool $FA37 ID $10 is a dynamically allocated Wire Sponge projectile family. Its eight subtype offsets cover pull, guard, ceiling and entry hooks, seed, storm, a boosted link effect and side lightning. Type 3 body $23 occurs at stage $02 index 107 and stage $0C index 19 (decimal indexes). Body code requests seven subtypes directly. Small link calls to $03:F242 can request subtype $0C when $7F:CD94 equals 2 and the low three random bits are zero. That creator decrements activation to $FF, unlike the positive activation of the body requests. This affects the restricted scheduler.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Projectile record at $1318 plus $40 times slot index | +$00 | 1 | Activation byte. Ordinary dispatch tests nonzero. Restricted dispatch tests negative and leaves positive records to a presentation check. | `80:D162`, `80:D184`, `80:D188` |
| Projectile record at $1318 plus $40 times slot index | +$0A | 1 | ID $10 doubles to offset $20 in the family-independent projectile table. | `80:D1BA`, `80:D1BC` |
| Projectile record at $1318 plus $40 times slot index | +$0B | 1 | Subtype offset 0 through $0E in steps of two. This dispatch does not scale or validate it. | `03:D5C9`, `03:D5CB`, `04:9F8E`, `04:A186`, `04:A2D1`, `04:9B35`, `04:A465`, `04:A5D5`, `03:F262`, `04:A979` |
| Projectile record at $1318 plus $40 times slot index | +$0E | 1 | Bit 7 controls restricted presentation and is cleared before dispatch. | `80:D18F`, `80:D1B8` |
| Low RAM | $1F26 | 1 | Parent address on hooks and freshly created seeds. The seed overwrites it with a support slot on successful allocation. Later reads use it without an explicit local liveness guard. | `80:D169`, `80:D197`, `04:A483`, `03:DB4C`, `03:DB62`, `03:DC2C` |
| Projectile record at $1318 plus $40 times slot index | +$38 | 2 | Parent record address. Subtypes zero and 4 read the parent action through this word. The subtype 6 creator also explicitly installs its own address. | `04:9B57`, `03:D5E6`, `03:D5E8`, `03:D875`, `03:D877` |
| Projectile record at $1318 plus $40 times slot index | +$28 | 1 | Temporary byte. Subtype 2 borrows +$3B while subtype 8 uses 3. Both clear it on return. | `03:D6B1`, `03:D6B8`, `03:DA29`, `03:DA30` |
| Shared WRAM | $7FCD93 | 1 | Nonzero selects retirement at the common gate for subtypes 0, 2, 4 and 6. | `03:DD48`, `03:DD4C`, `03:DD4E` |
| Projectile record at $1318 plus $40 times slot index | +$01 | 1 | Phase usually indexes a word table by even offsets. Storm and side bolts increment once and use any nonzero phase as a setup latch. | `03:D5DF`, `03:D6B3`, `03:D86E`, `03:D968`, `03:DA2B`, `03:DC47`, `03:DC9D`, `03:DCF2` |
| Projectile record at $1318 plus $40 times slot index | +$02 | 1 | Guard hook uses offsets 0, 2, 4 and 6 for spin, wait, outward travel and retraction. | `03:D6FC`, `03:D729`, `03:D763`, `03:D7FF` |
| Projectile record at $1318 plus $40 times slot index | +$05 | 2 | Integer X, sampled from the parent, updated by movement or derived from a support. | `03:D779`, `03:D9CA`, `03:DBBE`, `03:DBF4` |
| Projectile record at $1318 plus $40 times slot index | +$08 | 2 | Integer Y. Pull and guard keep it seven pixels above the owner. | `03:D672`, `03:D782`, `03:D7E7`, `03:D841` |
| Projectile record at $1318 plus $40 times slot index | +$0F | 1 | Bit 7 retires bolts before contact. Lower values provide byte offsets for the bolt descriptor. | `03:DC7B`, `03:DC7D`, `03:DC89`, `03:DD26`, `03:DD34` |
| Projectile record at $1318 plus $40 times slot index | +$11 | 1 | Bit 6 directs horizontal casts. The bolt paths toggle bits 1 and 2 before testing status. | `03:D627`, `03:D770`, `03:DC77`, `03:DD22` |
| Projectile record at $1318 plus $40 times slot index | +$1A | 2 | Signed horizontal speed. Guard reversal negates the word. | `03:D630`, `03:D794`, `03:D80F`, `03:DA84` |
| Projectile record at $1318 plus $40 times slot index | +$1C | 2 | Signed vertical speed, with the seed cap following integration. | `03:D8B1`, `03:D99B`, `03:D9F5`, `03:DA89`, `03:DABA` |
| Projectile record at $1318 plus $40 times slot index | +$20 | 2 | Descriptor word either fixed by role or derived from bolt sequence state. | `03:D639`, `03:D6EC`, `03:D8B6`, `03:DA8E`, `03:DC8C`, `03:DCCA`, `03:DD37` |
| Projectile record at $1318 plus $40 times slot index | +$26 | 1 | Hook damage chosen by the shared boost check. Seed starts at 2. | `03:DDB5`, `03:DA94` |
| Projectile record at $1318 plus $40 times slot index | +$27 | 1 | Health, with the low seven bits used by guard and attached seed hit tests. | `03:D73A`, `03:DA98`, `03:DC24` |
| Projectile record at $1318 plus $40 times slot index | +$2B | 1 | Seed terrain flags tested in descending order for ceiling, floor and side contacts. | `03:DAC2`, `03:DACE`, `03:DADC`, `03:DAEC` |
| Projectile record at $1318 plus $40 times slot index | +$37 | 1 | Horizontal probe offset or seed orientation in steps of eight modulo 128. | `03:D796`, `03:D7EF`, `03:DAE4`, `03:DAF4`, `03:DB7B`, `03:DB87` |
| Projectile record at $1318 plus $40 times slot index | +$3A | 1 | Hook parity counter or entry hook countdown, 20 then 60 calls. | `03:D665`, `03:D7DA`, `03:D834`, `03:D8E2`, `03:D9E0`, `03:DA08`, `03:DA15` |
| Projectile record at $1318 plus $40 times slot index | +$3B | 1 | Saved guard parameter or seed flag mask. | `03:D6AF`, `03:D6D7`, `03:D765`, `03:DA5D`, `03:DB51` |
| Projectile record at $1318 plus $40 times slot index | +$3C | 1 | Guard outward limit of 20 calls. Reversal can occur sooner on a probe hit. | `03:D7AF`, `03:D7EB` |
| Shared WRAM | $7FCD90 | 1 | Unsigned extension byte. Outbound movement decrements it on even parity. Guard retraction increments it. | `03:D661`, `03:D7D6`, `03:D830`, `03:D8DE`, `03:D9AD` |
| Shared WRAM | $7FCD91 | 1 | Hook signal. Values 1 and 2 accompany transitions. Guard interruption publishes $FF. | `03:D692`, `03:D744`, `03:D803`, `03:D85A`, `03:D906`, `03:D956`, `04:A1AF` |
| Shared WRAM | $7FCD92 | 1 | Active seed count, incremented on successful allocation. | `04:A488`, `04:A48D` |
| Shared WRAM | $7FCD94 | 1 | Value 1 cancels the seed, while 2 raises hook damage and enables the link request gate. | `03:DAFA`, `03:DC0F`, `03:DDAB`, `03:F242` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FA57` | `E8 FA` | `80` | `80:FAE8` | `80:D1BE` | Projectile $10 dispatch word at $FA37 plus $20. |
| `80:FAE9` | `C9 D5 03` | encoded | `03:D5C9` | `80:FAE8` | Long call to the assigned entry. |
| `03:F253` | `1C DB 00` | encoded | `00:DB1C` | `03:F252` | Request $10 subtype $0C. |
| `04:9B26` | `1C DB 00` | encoded | `00:DB1C` | `04:9B25` | Request $10 subtype 6. |
| `03:D5CF` | `DF D5` | `03` | `03:D5DF` | `03:D5CB` | Offset $00 selects Dispatch subtype zero and inspect its parent. |
| `03:D5D1` | `AF D6` | `03` | `03:D6AF` | `03:D5CB` | Offset $02 selects Dispatch subtype 2. |
| `03:D5D3` | `6E D8` | `03` | `03:D86E` | `03:D5CB` | Offset $04 selects Dispatch subtype 4 and inspect parent. |
| `03:D5D5` | `68 D9` | `03` | `03:D968` | `03:D5CB` | Offset $06 selects Dispatch subtype 6. |
| `03:D5D7` | `27 DA` | `03` | `03:DA27` | `03:D5CB` | Offset $08 selects Dispatch subtype 8. |
| `03:D5D9` | `43 DC` | `03` | `03:DC43` | `03:D5CB` | Offset $0A selects Subtype $0A one-time setup and terminal test. |
| `03:D5DB` | `9D DC` | `03` | `03:DC9D` | `03:D5CB` | Offset $0C selects Dispatch subtype $0C. |
| `03:D5DD` | `EE DC` | `03` | `03:DCEE` | `03:D5CB` | Offset $0E selects Subtype $0E one-time setup and terminal test. |
| `03:D86A` | `67 DB 00` | encoded | `00:DB67` | `03:D869` | Reset activation and state words. |
| `03:DD4F` | `67 DB 00` | encoded | `00:DB67` | `03:DD4E` | Retire on the shared flag. |
| `03:D600` | `06 D6` | `03` | `03:D606` | `03:D5E1` | Offset $00 selects Launch subtype zero horizontally. |
| `03:D602` | `4F D6` | `03` | `03:D64F` | `03:D5E1` | Offset $02 selects Advance or stop the horizontal projectile. |
| `03:D604` | `A5 D6` | `03` | `03:D6A5` | `03:D5E1` | Offset $04 selects Hold the stopped projectile. |
| `03:D6BD` | `C3 D6` | `03` | `03:D6C3` | `03:D6B5` | Offset $00 selects Initialize subtype 2. |
| `03:D6BF` | `FC D6` | `03` | `03:D6FC` | `03:D6B5` | Offset $02 selects Run the action and check its parent. |
| `03:D6C1` | `69 D8` | `03` | `03:D869` | `03:D6B5` | Offset $04 selects Request common retirement. |
| `03:D886` | `90 D8` | `03` | `03:D890` | `03:D870` | Offset $00 selects Launch subtype 4 vertically. |
| `03:D888` | `CC D8` | `03` | `03:D8CC` | `03:D870` | Offset $02 selects Probe the vertical path. |
| `03:D88A` | `19 D9` | `03` | `03:D919` | `03:D870` | Offset $04 selects Wait on parent progress. |
| `03:D88C` | `3F D9` | `03` | `03:D93F` | `03:D870` | Offset $06 selects Compare the moving projectile to its parent. |
| `03:D88E` | `63 D9` | `03` | `03:D963` | `03:D870` | Offset $08 selects Retire subtype 4. |
| `03:D970` | `7A D9` | `03` | `03:D97A` | `03:D96A` | Offset $00 selects Prepare subtype 6. |
| `03:D972` | `AD D9` | `03` | `03:D9AD` | `03:D96A` | Offset $02 selects Check the shared start condition. |
| `03:D974` | `B8 D9` | `03` | `03:D9B8` | `03:D96A` | Offset $04 selects Compare subtype 6 with parent height. |
| `03:D976` | `02 DA` | `03` | `03:DA02` | `03:D96A` | Offset $06 selects Time the first subtype 6 wait. |
| `03:D978` | `15 DA` | `03` | `03:DA15` | `03:D96A` | Offset $08 selects Time the final subtype 6 interval. |
| `03:DCA2` | `A6 DC` | `03` | `03:DCA6` | `03:DC9F` | Offset $00 selects Initialize subtype $0C. |
| `03:DCA4` | `D8 DC` | `03` | `03:DCD8` | `03:DC9F` | Offset $02 selects Run subtype $0C while active. |
| `03:D714` | `1C D7` | `03` | `03:D71C` | `03:D6FE` | Offset $00 selects Wait for parent step 4 and test weapon contact. |
| `03:D716` | `56 D7` | `03` | `03:D756` | `03:D6FE` | Offset $02 selects Launch when parent step reaches 6. |
| `03:D718` | `C4 D7` | `03` | `03:D7C4` | `03:D6FE` | Offset $04 selects Advance the outbound hook. |
| `03:D71A` | `1E D8` | `03` | `03:D81E` | `03:D6FE` | Offset $06 selects Retract toward the parent. |
| `03:DA33` | `3B DA` | `03` | `03:DA3B` | `03:DA2D` | Offset $00 selects Initialize the seed. |
| `03:DA35` | `A6 DA` | `03` | `03:DAA6` | `03:DA2D` | Offset $02 selects Apply seed motion and resolve the first terrain bit. |
| `03:DA37` | `13 DB` | `03` | `03:DB13` | `03:DA2D` | Offset $04 selects Request a small linked record. |
| `03:DA39` | `51 DB` | `03` | `03:DB51` | `03:DA2D` | Offset $06 selects Compute the next seed orientation. |
| `03:DA7E` | `C1 81 04` | encoded | `04:81C1` | `03:DA7D` | Derive two speed words from positions and magnitude. |
| `03:DB1A` | `97 DA 00` | encoded | `00:DA97` | `03:DB19` | Request a separate small record. |
| `80:FBD4` | `0D FD` | `80` | `80:FD0D` | `80:D225` | Type 3 ID $23. |
| `80:FD0E` | `29 9A 04` | encoded | `04:9A29` | `80:FD0D` | Body long entry. |
| `04:9A2F` | `35 9A` | `04` | `04:9A35` | `04:9A2B` | Introduction phase. |
| `04:9A3E` | `00 9B` | `04` | `04:9B00` | `04:9A37` | Action 4. |
| `04:9B0A` | `1A 9B` | `04` | `04:9B1A` | `04:9B02` | Step zero. |
| `04:9F81` | `1C DB 00` | encoded | `00:DB1C` | `04:9F80` | Request projectile $10 subtype $00. |
| `04:A170` | `1C DB 00` | encoded | `00:DB1C` | `04:A16F` | Request projectile $10 subtype $02. |
| `04:A2BF` | `1C DB 00` | encoded | `00:DB1C` | `04:A2BE` | Request projectile $10 subtype $04. |
| `04:A456` | `1C DB 00` | encoded | `00:DB1C` | `04:A455` | Request projectile $10 subtype $08. |
| `04:A5C6` | `1C DB 00` | encoded | `00:DB1C` | `04:A5C5` | Request projectile $10 subtype $0A. |
| `04:A96A` | `1C DB 00` | encoded | `00:DB1C` | `04:A969` | Request projectile $10 subtype $0E. |
| `03:D685` | `53 DD 03` | encoded | `03:DD53` | `03:D684` | First of three pull impact attempts. |
| `03:D8F9` | `53 DD 03` | encoded | `03:DD53` | `03:D8F8` | First of three ceiling impact attempts. |
| `03:DD57` | `97 DA 00` | encoded | `00:DA97` | `03:DD56` | Request small $2B subtype $51. |
| `03:ED4E` | `42 F2` | `03` | `03:F242` | `03:ED4D` | Conditional projectile request from a small record. |
| `03:ED94` | `42 F2` | `03` | `03:F242` | `03:ED93` | Conditional projectile request from a small record. |
| `03:EE1A` | `42 F2` | `03` | `03:F242` | `03:EE19` | Conditional projectile request from a small record. |
| `03:EE4D` | `42 F2` | `03` | `03:F242` | `03:EE4C` | Conditional projectile request from a small record. |
| `03:EE78` | `42 F2` | `03` | `03:F242` | `03:EE77` | Conditional projectile request from a small record. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D15A

Iterate the ordinary projectile pool.

```asm
; Source    M   X   Instruction       Interpretation
80:D15A   8   8   REP #$20
80:D15C  16   8   LDA #$1318        ; Begin at $1318.
80:D15F  16   8   TCD
80:D160  16   8   SEP #$30          ; Select narrow registers for each slot.
80:D162   8   8   LDA $00
80:D164   8   8   BEQ $80:D169      ; Skip empty records.
80:D166   8   8   JSR $D1AA         ; Call the snapshot dispatcher.
80:D169   8   8   LDA $1F26
80:D16C   8   8   BNE $80:D197      ; Nonzero $1F26 selects the restricted advance.
80:D16E   8   8   REP #$21
80:D170  16   8   TDC
80:D171  16   8   ADC #$0040        ; Advance by $40.
80:D174  16   8   CMP #$1518        ; Stop before $1518 after eight possible records.
80:D177  16   8   BCC $80:D15F
80:D179  16   8   SEP #$30
80:D17B   8   8   RTS
```

### 80:D17C

Check restricted activation.

```asm
; Source    M   X   Instruction       Interpretation
80:D17C   8   8   REP #$20
80:D17E  16   8   LDA #$1318        ; Start at $1318.
80:D181  16   8   TCD
80:D182  16   8   SEP #$30
80:D184   8   8   LDA $00
80:D186   8   8   BEQ $80:D197      ; Empty slots skip processing.
80:D188   8   8   BPL $80:D18F      ; Positive activation takes the presentation test.
80:D18A   8   8   JSR $D1B4         ; Negative activation dispatches without snapshots.
```

### 80:D18D

Skip presentation after dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D18D   8   8   BRA $80:D197      ; Rejoin the advance code.
```

### 80:D18F

Test presentation and advance.

```asm
; Source    M   X   Instruction       Interpretation
80:D18F   8   8   LDA $0E
80:D191   8   8   BPL $80:D197      ; Skip presentation when +$0E bit 7 is clear.
80:D193   8   8   JSL $00D859       ; Call the shared submission helper.
80:D197   8   8   LDA $1F26
80:D19A   8   8   BEQ $80:D169      ; Return to the ordinary advance if $1F26 clears.
80:D19C   8   8   REP #$21
80:D19E  16   8   TDC
80:D19F  16   8   ADC #$0040        ; Advance by $40.
80:D1A2  16   8   CMP #$1518
80:D1A5  16   8   BCC $80:D181      ; Loop below $1518.
80:D1A7  16   8   SEP #$30
80:D1A9   8   8   RTS
```

### 80:D1AA

Dispatch the active record.

```asm
; Source    M   X   Instruction       Interpretation
80:D1AA   8   8   REP #$20
80:D1AC  16   8   LDA $05
80:D1AE  16   8   STA $22           ; Snapshot X.
80:D1B0  16   8   LDA $08
80:D1B2  16   8   STA $24           ; Snapshot Y.
80:D1B4  16   8   SEP #$20          ; Restricted activation enters after the snapshots.
80:D1B6   8   8   LDA #$80
80:D1B8   8   8   TRB $0E           ; Clear +$0E bit 7.
80:D1BA   8   8   LDA $0A           ; Read ID byte.
80:D1BC   8   8   ASL A             ; Double $10 to $20.
80:D1BD   8   8   TAX
80:D1BE   8   8   JMP ($FA37,X)     ; Select the word at $80:FA37 plus $20.
```

### 80:FAE8

Bridge to ID $10.

```asm
; Source    M   X   Instruction       Interpretation
80:FAE8   8   8   JSL $03D5C9       ; Call $03:D5C9 with the selected record as direct page.
80:FAEC   8   8   RTS               ; Return to the projectile sweep.
```

### 03:D5C9

Choose subtype.

```asm
; Source    M   X   Instruction       Interpretation
03:D5C9   8   8   LDX $0B           ; Load +$0B as a byte.
03:D5CB   8   8   JSR ($D5CF,X)     ; Use the raw even offset for one of eight bank $03 words.
03:D5CE   8   8   RTL               ; Return to the bank $80 bridge.
```

### 00:DB1C

Request a projectile slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DB1C   8   8   REP #$30
00:DB1E  16  16   LDX #$1318        ; Begin at $1318 with wide registers.
00:DB21  16  16   LDA $0000,X
00:DB24  16  16   BEQ $00:DAFF      ; A zero leading word takes the shared success exit.
00:DB26  16  16   TXA
00:DB27  16  16   CLC
00:DB28  16  16   ADC #$0040        ; Advance $40 bytes.
00:DB2B  16  16   TAX
00:DB2C  16  16   CPX #$1518        ; Compare against $1518.
00:DB2F  16  16   BCC $00:DB21
00:DB31  16  16   SEP #$20
00:DB33   8  16   LDA #$01          ; Exhaustion returns a nonzero byte and wide X.
00:DB35   8  16   RTL
```

### 00:DAFF

Return an available projectile slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Narrow A and set Z while preserving wide X.
00:DB01   8  16   RTL               ; Return the slot base in X.
```

### 03:F252

Request subtype $0C.

```asm
; Source    M   X   Instruction       Interpretation
03:F252   8   8   JSL $00DB1C       ; Request one projectile slot from the $1318 pool.
```

### 03:F256

Create a restricted-active projectile.

```asm
; Source    M   X   Instruction       Interpretation
03:F256   8  16   BNE $03:F2A2      ; A nonzero result skips initialization.
03:F258   8  16   DEC $0000,X       ; Decrement the free activation byte to $FF. This record can run under restriction.
03:F25B   8  16   LDA #$10
03:F25D   8  16   STA $000A,X       ; Store ID $10.
03:F260   8  16   LDA #$0C
03:F262   8  16   STA $000B,X       ; Store subtype $0C.
03:F265   8  16   LDA $11
03:F267   8  16   STA $0011,X       ; Copy creator flags.
03:F26A   8  16   REP #$20
03:F26C  16  16   LDA $05
03:F26E  16  16   STA $0005,X       ; Copy X.
03:F271  16  16   JSL $08CB42       ; Obtain a value from $08:CB42.
03:F275  16  16   AND #$0001
03:F278  16  16   BEQ $03:F28E      ; Bit zero selects the alternate vertical offset when clear.
03:F27A  16  16   LDA $0010,X
03:F27D  16  16   AND #$7FFF
03:F280  16  16   STA $0010,X       ; Clear the high bit of the child word at +$10.
03:F283  16  16   LDA $08
03:F285  16  16   CLC
03:F286  16  16   ADC #$0004
03:F289  16  16   STA $0008,X       ; Write creator Y plus four.
03:F28C  16  16   BRA $03:F2A0      ; Join the width restoration.
```

### 03:F28E

Place the alternate instance.

```asm
; Source    M   X   Instruction       Interpretation
03:F28E  16  16   LDA $0010,X
03:F291  16  16   ORA #$8000
03:F294  16  16   STA $0010,X       ; Set bit 15 of the word at +$10, which is bit 7 of +$11.
03:F297  16  16   LDA $08
03:F299  16  16   SEC
03:F29A  16  16   SBC #$0004
03:F29D  16  16   STA $0008,X       ; Write creator Y minus four.
03:F2A0  16  16   SEP #$20          ; Narrow A.
03:F2A2   8  16   SEP #$10          ; Narrow X also on failure.
03:F2A4   8   8   RTS
```

### 04:9B25

Request subtype 6.

```asm
; Source    M   X   Instruction       Interpretation
04:9B25   8  16   JSL $00DB1C       ; Use the same projectile allocator from a separate creator.
```

### 04:9B29

Link subtype 6 to its creator.

```asm
; Source    M   X   Instruction       Interpretation
04:9B29   8  16   BNE $04:9B62      ; On failure bypass projectile writes and proceed to another pool request.
04:9B2B   8  16   INC $0000,X       ; Increment the free byte to 1. The restricted pass only tests this record for presentation.
04:9B2E   8  16   LDA #$10
04:9B30   8  16   STA $000A,X       ; Store ID $10.
04:9B33   8  16   LDA #$06
04:9B35   8  16   STA $000B,X       ; Set subtype 6.
04:9B38   8  16   LDA $18
04:9B3A   8  16   STA $0018,X       ; Copy +$18.
04:9B3D   8  16   LDA $11
04:9B3F   8  16   STA $0011,X       ; Copy flags.
04:9B42   8  16   REP #$20
04:9B44  16  16   LDA #$0006
04:9B47  16  16   CLC
04:9B48  16  16   ADC $05
04:9B4A  16  16   STA $0005,X       ; Set X to creator X plus six.
04:9B4D  16  16   LDA $08
04:9B4F  16  16   SEC
04:9B50  16  16   SBC #$0020
04:9B53  16  16   STA $0008,X       ; Set Y to creator Y minus 32.
04:9B56  16  16   TDC               ; Take the full direct-page address.
04:9B57  16  16   STA $0038,X       ; Save the parent pointer at +$38.
04:9B5A  16  16   SEP #$20
04:9B5C   8  16   LDA #$00
04:9B5E   8  16   STA $7FCD90       ; Clear shared $7F:CD90.
04:9B62   8  16   JSL $00DA97       ; Continue with an unrelated small-slot allocation.
```

### 03:D5DF

Dispatch subtype zero and inspect its parent.

```asm
; Source    M   X   Instruction       Interpretation
03:D5DF   8   8   LDX $01
03:D5E1   8   8   JSR ($D600,X)     ; Dispatch by +$01.
03:D5E4   8   8   REP #$10
03:D5E6   8  16   LDX $38           ; Load parent pointer.
03:D5E8   8  16   LDA $0002,X
03:D5EB   8  16   CMP #$04
03:D5ED   8  16   BNE $03:D5F6      ; Retire if parent +$02 differs from 4.
03:D5EF   8  16   LDA $0003,X
03:D5F2   8  16   CMP #$0C
03:D5F4   8  16   BMI $03:D5FB      ; A negative byte comparison result against $0C takes the shared gate.
03:D5F6   8  16   SEP #$10
03:D5F8   8   8   JMP $D869         ; Otherwise retire.
```

### 03:D5FB

Apply the shared gate to subtype zero.

```asm
; Source    M   X   Instruction       Interpretation
03:D5FB   8  16   SEP #$10          ; Restore narrow X.
03:D5FD   8   8   JMP $DD48         ; Check the shared retirement condition.
```

### 03:D6AF

Dispatch subtype 2.

```asm
; Source    M   X   Instruction       Interpretation
03:D6AF   8   8   LDA $3B
03:D6B1   8   8   STA $28           ; Copy +$3B into +$28 during this phase call.
03:D6B3   8   8   LDX $01
03:D6B5   8   8   JSR ($D6BD,X)     ; Dispatch by +$01.
03:D6B8   8   8   STZ $28           ; Clear the temporary value.
03:D6BA   8   8   JMP $DD48         ; Apply the shared gate.
```

### 03:D869

Request common retirement.

```asm
; Source    M   X   Instruction       Interpretation
03:D869   8   8   JSL $00DB67       ; Call $00:DB67. Some callers enter with wide indexes. The long call and return do not consume index immediates.
03:D86D   8   8   RTS
```

### 03:D86E

Dispatch subtype 4 and inspect parent.

```asm
; Source    M   X   Instruction       Interpretation
03:D86E   8   8   LDX $01
03:D870   8   8   JSR ($D886,X)     ; Dispatch by +$01.
03:D873   8   8   REP #$10
03:D875   8  16   LDX $38           ; Load the word parent address.
03:D877   8  16   LDA $0002,X
03:D87A   8  16   CMP #$08
03:D87C   8  16   BEQ $03:D881      ; Keep the projectile for the shared check only when parent +$02 is 8.
03:D87E   8  16   JMP $D869         ; Otherwise request retirement with X still wide.
```

### 03:D881

Check the subtype 4 retirement gate.

```asm
; Source    M   X   Instruction       Interpretation
03:D881   8  16   SEP #$10          ; Narrow X.
03:D883   8   8   JMP $DD48         ; Join the shared condition.
```

### 03:D968

Dispatch subtype 6.

```asm
; Source    M   X   Instruction       Interpretation
03:D968   8   8   LDX $01
03:D96A   8   8   JSR ($D970,X)     ; Index five words by phase.
03:D96D   8   8   JMP $DD48         ; Check the shared retirement condition.
```

### 03:DA27

Dispatch subtype 8.

```asm
; Source    M   X   Instruction       Interpretation
03:DA27   8   8   LDA #$03
03:DA29   8   8   STA $28           ; Set temporary +$28 to 3.
03:DA2B   8   8   LDX $01
03:DA2D   8   8   JSR ($DA33,X)     ; Index four words by phase.
03:DA30   8   8   STZ $28           ; Clear the temporary value and return locally.
03:DA32   8   8   RTS
```

### 03:DC43

Subtype $0A one-time setup and terminal test.

```asm
; Source    M   X   Instruction       Interpretation
03:DC43   8   8   LDA $01
03:DC45   8   8   BNE $03:DC75      ; Skip setup for every nonzero phase.
03:DC47   8   8   INC $01           ; Increment once as a latch.
03:DC49   8   8   LDA $7F8246
03:DC4D   8   8   STZ $18           ; Clear +$18.
03:DC4F   8   8   LDA $11
03:DC51   8   8   AND #$C0
03:DC53   8   8   ORA $7F8346       ; Merge the shared bits after masking +$11.
03:DC57   8   8   AND #$F1
03:DC59   8   8   ADC #$0A          ; Add ten. No explicit carry clear appears in this prefix.
03:DC5B   8   8   STA $11
03:DC5D   8   8   LDA #$02
03:DC5F   8   8   STA $26           ; Set +$26 to 2.
03:DC61   8   8   LDA #$01
03:DC63   8   8   STA $27           ; Set +$27 to 1.
03:DC65   8   8   STZ $28           ; Clear +$28.
03:DC67   8   8   LDA #$3E
03:DC69   8   8   STA $16           ; Set +$16 to $3E.
03:DC6B   8   8   LDA #$24
03:DC6D   8   8   JSL $08C690       ; Select sequence $24.
03:DC71   8   8   LDA #$02
03:DC73   8   8   STA $12           ; Set +$12 to 2.
03:DC75   8   8   LDA $11
03:DC77   8   8   EOR #$06          ; Toggle bits $06 of +$11.
03:DC79   8   8   STA $11
03:DC7B   8   8   LDA $0F
03:DC7D   8   8   BPL $03:DC84      ; A nonnegative +$0F continues.
03:DC7F   8   8   JSL $00DB67       ; Negative status requests retirement.
03:DC83   8   8   RTS
```

### 03:DC84

Subtype $0A update while active.

```asm
; Source    M   X   Instruction       Interpretation
03:DC84   8   8   REP #$21          ; Widen A and clear carry.
03:DC86  16   8   AND #$00FF
03:DC89  16   8   ADC #$DF4C        ; Add $DF4C to the zero-extended status.
03:DC8C  16   8   STA $20           ; Store the computed word at +$20.
03:DC8E  16   8   SEP #$20
03:DC90   8   8   JSL $08D752       ; Run player contact.
03:DC94   8   8   JSL $08C673       ; Tick the sequence.
03:DC98   8   8   JSL $00D859       ; Submit.
03:DC9C   8   8   RTS
```

### 03:DCEE

Subtype $0E one-time setup and terminal test.

```asm
; Source    M   X   Instruction       Interpretation
03:DCEE   8   8   LDA $01
03:DCF0   8   8   BNE $03:DD20      ; Skip setup for every nonzero phase.
03:DCF2   8   8   INC $01           ; Increment once as a latch.
03:DCF4   8   8   LDA $7F8246
03:DCF8   8   8   STZ $18           ; Clear +$18.
03:DCFA   8   8   LDA $11
03:DCFC   8   8   AND #$C0
03:DCFE   8   8   ORA $7F8346       ; Merge the shared bits after masking +$11.
03:DD02   8   8   AND #$F1
03:DD04   8   8   ADC #$0A          ; Add ten. No explicit carry clear appears in this prefix.
03:DD06   8   8   STA $11
03:DD08   8   8   LDA #$02
03:DD0A   8   8   STA $26           ; Set +$26 to 2.
03:DD0C   8   8   LDA #$01
03:DD0E   8   8   STA $27           ; Set +$27 to 1.
03:DD10   8   8   STZ $28           ; Clear +$28.
03:DD12   8   8   LDA #$3E
03:DD14   8   8   STA $16           ; Set +$16 to $3E.
03:DD16   8   8   LDA #$24
03:DD18   8   8   JSL $08C690       ; Select sequence $24.
03:DD1C   8   8   LDA #$02
03:DD1E   8   8   STA $12           ; Set +$12 to 2.
03:DD20   8   8   LDA $11
03:DD22   8   8   EOR #$06          ; Toggle bits $06 of +$11.
03:DD24   8   8   STA $11
03:DD26   8   8   LDA $0F
03:DD28   8   8   BPL $03:DD2F      ; A nonnegative +$0F continues.
03:DD2A   8   8   JSL $00DB67       ; Negative status requests retirement.
03:DD2E   8   8   RTS
```

### 03:DD2F

Subtype $0E update while active.

```asm
; Source    M   X   Instruction       Interpretation
03:DD2F   8   8   REP #$21          ; Widen A and clear carry.
03:DD31  16   8   AND #$00FF
03:DD34  16   8   ADC #$DF4C        ; Add $DF4C to the zero-extended status.
03:DD37  16   8   STA $20           ; Store the computed word at +$20.
03:DD39  16   8   SEP #$20
03:DD3B   8   8   JSL $08D752       ; Run player contact.
03:DD3F   8   8   JSL $08C673       ; Tick the sequence.
03:DD43   8   8   JSL $00D859       ; Submit.
03:DD47   8   8   RTS
```

### 03:DC9D

Dispatch subtype $0C.

```asm
; Source    M   X   Instruction       Interpretation
03:DC9D   8   8   LDX $01
03:DC9F   8   8   JMP ($DCA2,X)     ; Index two words by +$01.
```

### 03:DD48

Test the shared retirement condition.

```asm
; Source    M   X   Instruction       Interpretation
03:DD48   8   8   LDA $7FCD93       ; Read $7F:CD93.
03:DD4C   8   8   BEQ $03:DD52      ; Zero returns directly.
03:DD4E   8   8   JSL $00DB67       ; Nonzero requests retirement.
03:DD52   8   8   RTS
```

### 00:DB67

Reset projectile state.

```asm
; Source    M   X   Instruction       Interpretation
00:DB67   8   8   REP #$20
00:DB69  16   8   STZ $00           ; Clear activation and phase.
00:DB6B  16   8   STZ $02           ; Clear the next two state bytes.
00:DB6D  16   8   STZ $0E           ; Clear the status word.
00:DB6F  16   8   STZ $2C           ; Clear the word at +$2C.
00:DB71  16   8   SEP #$20          ; Narrow A, leaving index width unchanged.
00:DB73   8   8   RTL
```

### 03:D606

Launch subtype zero horizontally.

```asm
; Source    M   X   Instruction       Interpretation
03:D606   8   8   LDA #$02
03:D608   8   8   STA $01           ; Set phase 2.
03:D60A   8   8   LDA #$03
03:D60C   8   8   STA $26
03:D60E   8   8   LDA #$06
03:D610   8   8   STA $12           ; Set submission offset 6.
03:D612   8   8   STZ $28
03:D614   8   8   STZ $30
03:D616   8   8   LDA $11
03:D618   8   8   AND #$C0
03:D61A   8   8   ORA $7F8345       ; Combine the top two flag bits with $7F:8345.
03:D61E   8   8   STA $11
03:D620   8   8   REP #$20
03:D622  16   8   LDA #$F900
03:D625  16   8   LDX #$00
03:D627  16   8   BIT $10           ; A word BIT at +$10 tests +$11 bit 6 through V.
03:D629  16   8   BVC $03:D630      ; Use $F900 when clear or $0700 when set.
03:D62B  16   8   LDA #$0700
03:D62E  16   8   LDX #$00
03:D630  16   8   STA $1A           ; Set horizontal speed.
03:D632  16   8   STX $37           ; Clear probe byte +$37.
03:D634  16   8   STZ $1C           ; Zero vertical speed.
03:D636  16   8   LDA #$DF2E
03:D639  16   8   STA $20           ; Set +$20 to $DF2E.
03:D63B  16   8   SEP #$20
03:D63D   8   8   LDA #$3E
03:D63F   8   8   STA $16
03:D641   8   8   LDA #$17
03:D643   8   8   JSL $08C690       ; Start sequence $17.
03:D647   8   8   STZ $3A           ; Clear the parity counter.
03:D649   8   8   LDA #$72
03:D64B   8   8   JSL $00851E       ; Issue a command and enter phase 2 immediately.
```

### 03:D64F

Advance or stop the horizontal projectile.

```asm
; Source    M   X   Instruction       Interpretation
03:D64F   8   8   JSR $DDA9         ; Call the common helper.
03:D652   8   8   JSL $08D752       ; Test player contact.
03:D656   8   8   LDA $3A
03:D658   8   8   AND #$01
03:D65A   8   8   BNE $03:D665      ; Skip the shared decrement on odd counts.
03:D65C   8   8   LDA $7FCD90
03:D660   8   8   DEC A
03:D661   8   8   STA $7FCD90       ; Write the decremented byte.
03:D665   8   8   INC $3A           ; Increment local parity.
03:D667   8   8   REP #$30
03:D669  16  16   LDX $38           ; Load the parent pointer.
03:D66B  16  16   LDA $0008,X
03:D66E  16  16   SEC
03:D66F  16  16   SBC #$0007
03:D672  16  16   STA $08           ; Set Y to parent Y minus seven.
03:D674  16  16   SEP #$30
03:D676   8   8   LDA $37
03:D678   8   8   STA $29           ; Copy +$37 into +$29.
03:D67A   8   8   STZ $2A
03:D67C   8   8   JSL $08CB5C       ; Call the probe helper.
03:D680   8   8   CMP #$00
03:D682   8   8   BEQ $03:D69C      ; Zero result permits movement.
03:D684   8   8   JSL $03DD53       ; Nonzero makes three calls to $03:DD53.
03:D688   8   8   JSL $03DD53
03:D68C   8   8   JSL $03DD53
03:D690   8   8   LDA #$01
03:D692   8   8   STA $7FCD91       ; Set $7F:CD91 to 1.
03:D696   8   8   LDA #$04
03:D698   8   8   STA $01           ; Select phase 4.
03:D69A   8   8   BRA $03:D6A0      ; Skip integration.
```

### 03:D69C

Move and submit subtype zero.

```asm
; Source    M   X   Instruction       Interpretation
03:D69C   8   8   JSL $00D9AF       ; Apply movement.
03:D6A0   8   8   JSL $00D859       ; Submit after moving or stopping.
03:D6A4   8   8   RTS
```

### 03:D6A5

Hold the stopped projectile.

```asm
; Source    M   X   Instruction       Interpretation
03:D6A5   8   8   JSL $00D859       ; Submit without another integration.
03:D6A9   8   8   RTS
```

### 03:D6C3

Initialize subtype 2.

```asm
; Source    M   X   Instruction       Interpretation
03:D6C3   8   8   LDA #$02
03:D6C5   8   8   STA $01           ; Set phase 2.
03:D6C7   8   8   STZ $02           ; Reset action.
03:D6C9   8   8   LDA #$03
03:D6CB   8   8   STA $26
03:D6CD   8   8   LDA #$01
03:D6CF   8   8   STA $27           ; Begin with health 1.
03:D6D1   8   8   LDA #$02
03:D6D3   8   8   STA $12
03:D6D5   8   8   LDA #$0A
03:D6D7   8   8   STA $3B           ; Save ten in +$3B.
03:D6D9   8   8   STA $28           ; Also set +$28 to ten.
03:D6DB   8   8   STZ $30
03:D6DD   8   8   LDA $11
03:D6DF   8   8   AND #$C0
03:D6E1   8   8   ORA $7F8345
03:D6E5   8   8   STA $11
03:D6E7   8   8   REP #$20
03:D6E9  16   8   LDA #$DF33
03:D6EC  16   8   STA $20           ; Store $DF33 at +$20.
03:D6EE  16   8   SEP #$20
03:D6F0   8   8   LDA #$3E
03:D6F2   8   8   STA $16
03:D6F4   8   8   LDA #$23
03:D6F6   8   8   JSL $08C690       ; Select sequence $23.
03:D6FA   8   8   STZ $3A           ; Reset local count and enter action dispatch.
```

### 03:D6FC

Run the action and check its parent.

```asm
; Source    M   X   Instruction       Interpretation
03:D6FC   8   8   LDX $02
03:D6FE   8   8   JSR ($D714,X)     ; Use +$02 to select a nested action.
03:D701   8   8   REP #$10
03:D703   8  16   LDX $38           ; Read the parent pointer.
03:D705   8  16   LDA $0002,X
03:D708   8  16   CMP #$06
03:D70A   8  16   BEQ $03:D711      ; Parent action 6 keeps the record.
03:D70C   8  16   SEP #$10
03:D70E   8   8   JMP $D869         ; Otherwise call retirement.
```

### 03:D711

Keep subtype 2 active.

```asm
; Source    M   X   Instruction       Interpretation
03:D711   8  16   SEP #$10          ; Narrow X and return to the outer temporary-byte cleanup.
03:D713   8   8   RTS
```

### 03:D890

Launch subtype 4 vertically.

```asm
; Source    M   X   Instruction       Interpretation
03:D890   8   8   LDA #$02
03:D892   8   8   STA $01           ; Set phase 2.
03:D894   8   8   LDA #$03
03:D896   8   8   STA $26
03:D898   8   8   LDA #$06
03:D89A   8   8   STA $12           ; Set submission offset 6.
03:D89C   8   8   STZ $28
03:D89E   8   8   STZ $30
03:D8A0   8   8   LDA $11
03:D8A2   8   8   AND #$C0
03:D8A4   8   8   ORA $7F8345
03:D8A8   8   8   STA $11
03:D8AA   8   8   REP #$20
03:D8AC  16   8   STZ $1A           ; Zero horizontal speed.
03:D8AE  16   8   LDA #$0700
03:D8B1  16   8   STA $1C           ; Set vertical speed $0700.
03:D8B3  16   8   LDA #$DF38
03:D8B6  16   8   STA $20           ; Set +$20 to $DF38.
03:D8B8  16   8   SEP #$20
03:D8BA   8   8   LDA #$3E
03:D8BC   8   8   STA $16
03:D8BE   8   8   LDA #$16
03:D8C0   8   8   JSL $08C690       ; Select sequence $16.
03:D8C4   8   8   STZ $3A           ; Reset parity.
03:D8C6   8   8   LDA #$72
03:D8C8   8   8   JSL $00851E       ; Issue a command and continue immediately.
```

### 03:D8CC

Probe the vertical path.

```asm
; Source    M   X   Instruction       Interpretation
03:D8CC   8   8   JSR $DDA9         ; Run the common helper.
03:D8CF   8   8   JSL $08D752       ; Test player contact.
03:D8D3   8   8   LDA $3A
03:D8D5   8   8   AND #$01
03:D8D7   8   8   BNE $03:D8E2      ; Skip decrement on odd counts.
03:D8D9   8   8   LDA $7FCD90
03:D8DD   8   8   DEC A
03:D8DE   8   8   STA $7FCD90       ; Update $7F:CD90.
03:D8E2   8   8   INC $3A           ; Increment parity.
03:D8E4   8   8   JSL $00D813
03:D8E8   8   8   BCS $03:D8F8      ; Carry set from $00:D813 leads to the stop path.
03:D8EA   8   8   STZ $29
03:D8EC   8   8   LDA #$10
03:D8EE   8   8   STA $2A           ; Otherwise set probe byte +$2A to $10.
03:D8F0   8   8   JSL $08CB5C
03:D8F4   8   8   CMP #$00
03:D8F6   8   8   BEQ $03:D910      ; Zero probe result permits movement.
03:D8F8   8   8   JSL $03DD53       ; The stop path requests the same helper three times.
03:D8FC   8   8   JSL $03DD53
03:D900   8   8   JSL $03DD53
03:D904   8   8   LDA #$01
03:D906   8   8   STA $7FCD91       ; Set $7F:CD91 to 1.
03:D90A   8   8   LDA #$04
03:D90C   8   8   STA $01           ; Set phase 4.
03:D90E   8   8   BRA $03:D914      ; Skip movement.
```

### 03:D910

Move and submit subtype 4.

```asm
; Source    M   X   Instruction       Interpretation
03:D910   8   8   JSL $00D9AF       ; Integrate vertical speed.
03:D914   8   8   JSL $00D859       ; Submit.
03:D918   8   8   RTS
```

### 03:D919

Wait on parent progress.

```asm
; Source    M   X   Instruction       Interpretation
03:D919   8   8   REP #$10
03:D91B   8  16   LDX $38
03:D91D   8  16   LDA $0003,X       ; Read parent +$03.
03:D920   8  16   SEP #$10
03:D922   8   8   CMP #$10
03:D924   8   8   BMI $03:D93A      ; A negative comparison result against $10 holds the projectile.
03:D926   8   8   REP #$20
03:D928  16   8   STZ $1A           ; Otherwise clear both speed words.
03:D92A  16   8   STZ $1C
03:D92C  16   8   SEP #$20
03:D92E   8   8   STZ $1F
03:D930   8   8   LDA #$40
03:D932   8   8   STA $1E           ; Set the acceleration word to $0040.
03:D934   8   8   LDA #$06
03:D936   8   8   STA $01           ; Select phase 6.
03:D938   8   8   BRA $03:D93F      ; Enter movement immediately.
```

### 03:D93A

Hold subtype 4.

```asm
; Source    M   X   Instruction       Interpretation
03:D93A   8   8   JSL $00D859       ; Submit while waiting.
03:D93E   8   8   RTS
```

### 03:D93F

Compare the moving projectile to its parent.

```asm
; Source    M   X   Instruction       Interpretation
03:D93F   8   8   JSL $00D98D       ; Run accelerated motion.
03:D943   8   8   REP #$30
03:D945  16  16   LDX $38
03:D947  16  16   LDA $0008,X
03:D94A  16  16   SEC
03:D94B  16  16   SBC #$0028        ; Subtract 40 from parent Y.
03:D94E  16  16   CMP $08
03:D950  16  16   SEP #$30
03:D952   8   8   BPL $03:D95E      ; Keep the phase while the comparison to own Y is nonnegative.
03:D954   8   8   LDA #$02
03:D956   8   8   STA $7FCD91       ; Otherwise send shared value 2.
03:D95A   8   8   LDA #$08
03:D95C   8   8   STA $01           ; Select phase 8.
03:D95E   8   8   JSL $00D859       ; Submit.
03:D962   8   8   RTS
```

### 03:D963

Retire subtype 4.

```asm
; Source    M   X   Instruction       Interpretation
03:D963   8   8   JSL $00DB67       ; Reset the projectile.
03:D967   8   8   RTS
```

### 03:D97A

Prepare subtype 6.

```asm
; Source    M   X   Instruction       Interpretation
03:D97A   8   8   LDA #$02
03:D97C   8   8   STA $01           ; Select phase 2.
03:D97E   8   8   LDA #$03
03:D980   8   8   STA $26
03:D982   8   8   LDA #$06
03:D984   8   8   STA $12           ; Use submission offset 6.
03:D986   8   8   STZ $28
03:D988   8   8   STZ $30
03:D98A   8   8   LDA $11
03:D98C   8   8   AND #$C0
03:D98E   8   8   ORA $7F8345
03:D992   8   8   STA $11
03:D994   8   8   REP #$20
03:D996  16   8   STZ $1A           ; Zero horizontal speed.
03:D998  16   8   LDA #$FE00
03:D99B  16   8   STA $1C           ; Set vertical speed $FE00.
03:D99D  16   8   SEP #$20
03:D99F   8   8   STZ $1E           ; Clear low acceleration byte.
03:D9A1   8   8   LDA #$3E
03:D9A3   8   8   STA $16
03:D9A5   8   8   LDA #$16
03:D9A7   8   8   JSL $08C690       ; Start sequence $16.
03:D9AB   8   8   STZ $3A           ; Zero the local counter.
```

### 03:D9AD

Check the shared start condition.

```asm
; Source    M   X   Instruction       Interpretation
03:D9AD   8   8   LDA $7FCD90
03:D9B1   8   8   BNE $03:D9B7      ; Wait while $7F:CD90 is nonzero.
03:D9B3   8   8   LDA #$04
03:D9B5   8   8   STA $01           ; Advance to phase 4 when clear.
03:D9B7   8   8   RTS
```

### 03:D9B8

Compare subtype 6 with parent height.

```asm
; Source    M   X   Instruction       Interpretation
03:D9B8   8   8   REP #$30
03:D9BA  16  16   LDX $38
03:D9BC  16  16   LDA $0008,X
03:D9BF  16  16   SEC
03:D9C0  16  16   SBC #$0029        ; Subtract 41 from parent Y.
03:D9C3  16  16   CMP $08
03:D9C5  16  16   BPL $03:D9E8      ; A nonnegative difference against own Y selects motion.
03:D9C7  16  16   LDA $0005,X
03:D9CA  16  16   STA $05           ; Otherwise copy parent X.
03:D9CC  16  16   LDA $0008,X
03:D9CF  16  16   STA $08           ; Copy parent Y.
03:D9D1  16  16   SEP #$20
03:D9D3   8  16   LDA #$80
03:D9D5   8  16   STA $000F,X       ; Set parent +$0F to $80.
03:D9D8   8  16   SEP #$10
03:D9DA   8   8   LDA #$06
03:D9DC   8   8   STA $01           ; Select phase 6.
03:D9DE   8   8   LDA #$14
03:D9E0   8   8   STA $3A           ; Load a 20-call timer.
03:D9E2   8   8   LDA #$02
03:D9E4   8   8   STA $12           ; Change submission offset to 2.
03:D9E6   8   8   BRA $03:DA01      ; Return without moving.
```

### 03:D9E8

Move subtype 6.

```asm
; Source    M   X   Instruction       Interpretation
03:D9E8  16  16   SEP #$30          ; Restore narrow A and X for the motion branch.
03:D9EA   8   8   LDA $7FCD91
03:D9EE   8   8   BEQ $03:D9F9      ; Zero shared $7F:CD91 keeps the previous speed.
03:D9F0   8   8   REP #$20
03:D9F2  16   8   LDA #$FA00
03:D9F5  16   8   STA $1C           ; Nonzero forces $FA00.
03:D9F7  16   8   SEP #$20
03:D9F9   8   8   JSL $00D98D       ; Run accelerated movement.
03:D9FD   8   8   JSL $00D859       ; Submit.
03:DA01   8   8   RTS
```

### 03:DA02

Time the first subtype 6 wait.

```asm
; Source    M   X   Instruction       Interpretation
03:DA02   8   8   DEC $3A
03:DA04   8   8   BNE $03:DA14      ; Return until zero.
03:DA06   8   8   LDA #$3C
03:DA08   8   8   STA $3A           ; Load the next interval with 60.
03:DA0A   8   8   LDA #$08
03:DA0C   8   8   STA $01           ; Enter phase 8.
03:DA0E   8   8   LDA #$23
03:DA10   8   8   JSL $08C690       ; Start sequence $23.
03:DA14   8   8   RTS
```

### 03:DA15

Time the final subtype 6 interval.

```asm
; Source    M   X   Instruction       Interpretation
03:DA15   8   8   DEC $3A
03:DA17   8   8   BEQ $03:DA22      ; A zero decrement result skips the tick and retires.
03:DA19   8   8   JSL $08C673       ; Advance sequence.
03:DA1D   8   8   JSL $00D859       ; Submit.
03:DA21   8   8   RTS
```

### 03:DA22

Retire subtype 6.

```asm
; Source    M   X   Instruction       Interpretation
03:DA22   8   8   JSL $00DB67       ; Reset the record.
03:DA26   8   8   RTS
```

### 03:DCA6

Initialize subtype $0C.

```asm
; Source    M   X   Instruction       Interpretation
03:DCA6   8   8   LDA #$02
03:DCA8   8   8   STA $01           ; Set phase 2.
03:DCAA   8   8   LDA #$02
03:DCAC   8   8   STA $26
03:DCAE   8   8   LDA #$02
03:DCB0   8   8   STA $12           ; Set submission offset 2.
03:DCB2   8   8   STZ $28
03:DCB4   8   8   STZ $30
03:DCB6   8   8   STZ $18           ; Clear +$18.
03:DCB8   8   8   LDA $11
03:DCBA   8   8   AND #$C0
03:DCBC   8   8   ORA $7F8346
03:DCC0   8   8   CLC               ; Explicitly clear carry before adding 4 to merged flags.
03:DCC1   8   8   ADC #$04
03:DCC3   8   8   STA $11
03:DCC5   8   8   REP #$20
03:DCC7  16   8   LDA #$DF47
03:DCCA  16   8   STA $20           ; Set +$20 to $DF47.
03:DCCC  16   8   SEP #$20
03:DCCE   8   8   LDA #$3E
03:DCD0   8   8   STA $16
03:DCD2   8   8   LDA #$29
03:DCD4   8   8   JSL $08C690       ; Start sequence $29 and enter the update immediately.
```

### 03:DCD8

Run subtype $0C while active.

```asm
; Source    M   X   Instruction       Interpretation
03:DCD8   8   8   LDA $0F
03:DCDA   8   8   BMI $03:DCE9      ; Negative status requests release.
03:DCDC   8   8   JSL $08D752       ; Test contact.
03:DCE0   8   8   JSL $08C673       ; Advance sequence.
03:DCE4   8   8   JSL $00D859       ; Submit.
03:DCE8   8   8   RTS
```

### 03:DCE9

Retire subtype $0C.

```asm
; Source    M   X   Instruction       Interpretation
03:DCE9   8   8   JSL $00DB67       ; Reset the record.
03:DCED   8   8   RTS
```

### 03:D71C

Wait for parent step 4 and test weapon contact.

```asm
; Source    M   X   Instruction       Interpretation
03:D71C   8   8   REP #$10
03:D71E   8  16   LDX $38
03:D720   8  16   LDA $0003,X       ; Read parent +$03.
03:D723   8  16   CMP #$04
03:D725   8  16   BNE $03:D72B      ; Step 4 schedules action 2 without skipping the contact checks.
03:D727   8  16   LDA #$02
03:D729   8  16   STA $02
03:D72B   8  16   SEP #$10
03:D72D   8   8   JSR $DDA9         ; Update +$26.
03:D730   8   8   JSL $08D752       ; Test player contact.
03:D734   8   8   JSL $08D79A       ; Scan weapons.
03:D738   8   8   BEQ $03:D74D      ; Zero bypasses retirement.
03:D73A   8   8   LDA $27
03:D73C   8   8   AND #$7F
03:D73E   8   8   CMP #$7F
03:D740   8   8   BEQ $03:D74D      ; A low-seven-bit health value of $7F also bypasses retirement.
03:D742   8   8   LDA #$FF
03:D744   8   8   STA $7FCD91       ; Otherwise send $FF to $7F:CD91.
03:D748   8   8   JSL $00DB67       ; Reset the record.
03:D74C   8   8   RTS
```

### 03:D74D

Tick the waiting subtype 2.

```asm
; Source    M   X   Instruction       Interpretation
03:D74D   8   8   JSL $08C673       ; Advance sequence.
03:D751   8   8   JSL $00D859       ; Submit.
03:D755   8   8   RTS
```

### 03:D756

Launch when parent step reaches 6.

```asm
; Source    M   X   Instruction       Interpretation
03:D756   8   8   REP #$10
03:D758   8  16   LDX $38
03:D75A   8  16   LDA $0003,X
03:D75D   8  16   CMP #$06
03:D75F   8  16   BNE $03:D7C1      ; Return immediately unless parent +$03 equals 6.
03:D761   8  16   LDA #$04
03:D763   8  16   STA $02           ; Set action 4.
03:D765   8  16   STZ $3B           ; Zero the saved temporary parameter.
03:D767   8  16   REP #$20
03:D769  16  16   LDX $38
03:D76B  16  16   LDA #$FFDE
03:D76E  16  16   BIT $10
03:D770  16  16   BVC $03:D775      ; Select -34 or +34 from +$11 bit 6.
03:D772  16  16   LDA #$0022
03:D775  16  16   CLC
03:D776  16  16   ADC $0005,X
03:D779  16  16   STA $05           ; Add displacement to parent X.
03:D77B  16  16   LDA $0008,X
03:D77E  16  16   SEC
03:D77F  16  16   SBC #$0007
03:D782  16  16   STA $08           ; Set Y to parent Y minus seven.
03:D784  16  16   SEP #$10
03:D786  16   8   LDA #$F900
03:D789  16   8   LDX #$F0
03:D78B  16   8   BIT $10
03:D78D  16   8   BVC $03:D794      ; Use the same bit to choose horizontal speed and probe offset.
03:D78F  16   8   LDA #$0700
03:D792  16   8   LDX #$10
03:D794  16   8   STA $1A           ; Store $F900 or $0700.
03:D796  16   8   STX $37           ; Store $F0 or $10.
03:D798  16   8   STZ $1C
03:D79A  16   8   LDA #$DF2E
03:D79D  16   8   STA $20           ; Select $DF2E.
03:D79F  16   8   SEP #$20
03:D7A1   8   8   LDA #$00
03:D7A3   8   8   STA $12
03:D7A5   8   8   LDA #$08
03:D7A7   8   8   STA $1F
03:D7A9   8   8   STZ $1E
03:D7AB   8   8   STZ $3A           ; Clear parity.
03:D7AD   8   8   LDA #$14
03:D7AF   8   8   STA $3C           ; Seed 20 update calls.
03:D7B1   8   8   LDA #$17
03:D7B3   8   8   JSL $08C690       ; Select sequence $17.
03:D7B7   8   8   JSL $00D859       ; Submit.
03:D7BB   8   8   LDA #$72
03:D7BD   8   8   JSL $00851E
03:D7C1   8   8   SEP #$10          ; Restore narrow X on both paths.
03:D7C3   8   8   RTS
```

### 03:D7C4

Advance the outbound hook.

```asm
; Source    M   X   Instruction       Interpretation
03:D7C4   8   8   JSR $DDA9         ; Derive +$26.
03:D7C7   8   8   JSL $08D752       ; Test contact.
03:D7CB   8   8   LDA $3A
03:D7CD   8   8   AND #$01
03:D7CF   8   8   BNE $03:D7DA      ; Odd parity skips the shared decrement.
03:D7D1   8   8   LDA $7FCD90
03:D7D5   8   8   DEC A
03:D7D6   8   8   STA $7FCD90       ; Write the decremented byte.
03:D7DA   8   8   INC $3A           ; Increment parity.
03:D7DC   8   8   REP #$30
03:D7DE  16  16   LDX $38
03:D7E0  16  16   LDA $0008,X
03:D7E3  16  16   SEC
03:D7E4  16  16   SBC #$0007
03:D7E7  16  16   STA $08           ; Follow parent Y less seven.
03:D7E9  16  16   SEP #$30
03:D7EB   8   8   DEC $3C
03:D7ED   8   8   BEQ $03:D7FD      ; Timer expiry forces return.
03:D7EF   8   8   LDA $37
03:D7F1   8   8   STA $29
03:D7F3   8   8   STZ $2A
03:D7F5   8   8   JSL $08CB5C       ; Probe with horizontal offset from +$37.
03:D7F9   8   8   CMP #$00
03:D7FB   8   8   BEQ $03:D815      ; Zero result permits further travel.
03:D7FD   8   8   LDA #$06
03:D7FF   8   8   STA $02           ; Select action 6.
03:D801   8   8   LDA #$01
03:D803   8   8   STA $7FCD91       ; Send shared value 1.
03:D807   8   8   REP #$20
03:D809  16   8   LDA $1A
03:D80B  16   8   EOR #$FFFF
03:D80E  16   8   INC A
03:D80F  16   8   STA $1A           ; Negate horizontal speed as a word.
03:D811  16   8   SEP #$20
03:D813   8   8   BRA $03:D819      ; Skip integration on this reversal call.
```

### 03:D815

Move and submit the outbound hook.

```asm
; Source    M   X   Instruction       Interpretation
03:D815   8   8   JSL $00D9AF       ; Move only while outbound travel continues.
03:D819   8   8   JSL $00D859       ; Submit on both paths.
03:D81D   8   8   RTS
```

### 03:D81E

Retract toward the parent.

```asm
; Source    M   X   Instruction       Interpretation
03:D81E   8   8   JSR $DDA9
03:D821   8   8   JSL $08D752
03:D825   8   8   LDA $3A
03:D827   8   8   AND #$01
03:D829   8   8   BNE $03:D834      ; Odd parity skips the increment.
03:D82B   8   8   LDA $7FCD90
03:D82F   8   8   INC A
03:D830   8   8   STA $7FCD90       ; Increase the shared byte.
03:D834   8   8   INC $3A           ; Increment parity.
03:D836   8   8   REP #$30
03:D838  16  16   LDX $38
03:D83A  16  16   LDA $0008,X
03:D83D  16  16   SEC
03:D83E  16  16   SBC #$0007
03:D841  16  16   STA $08           ; Keep Y seven above parent.
03:D843  16  16   LDA $0005,X
03:D846  16  16   SEC
03:D847  16  16   SBC $05           ; Measure parent X minus hook X.
03:D849  16  16   BPL $03:D84F      ; Negative results are negated.
03:D84B  16  16   EOR #$FFFF
03:D84E  16  16   INC A
03:D84F  16  16   CMP #$0022        ; Compare horizontal distance against 34.
03:D852  16  16   SEP #$30
03:D854   8   8   BEQ $03:D858      ; Equality selects completion.
03:D856   8   8   BPL $03:D860      ; Larger positive differences continue movement.
03:D858   8   8   LDA #$02
03:D85A   8   8   STA $7FCD91       ; Publish shared value 2.
03:D85E   8   8   BRA $03:D864      ; Skip motion when complete.
```

### 03:D860

Move and submit the retracting hook.

```asm
; Source    M   X   Instruction       Interpretation
03:D860   8   8   JSL $00D9AF       ; Integrate on continued travel.
03:D864   8   8   JSL $00D859       ; Submit.
03:D868   8   8   RTS
```

### 03:DDA9

Select the contact parameter.

```asm
; Source    M   X   Instruction       Interpretation
03:DDA9   8   8   LDX #$02
03:DDAB   8   8   LDA $7FCD94       ; Read $7F:CD94.
03:DDAF   8   8   CMP #$02
03:DDB1   8   8   BNE $03:DDB5      ; Keep 2 except when the shared value equals 2.
03:DDB3   8   8   LDX #$04          ; In that case use 4.
03:DDB5   8   8   STX $26           ; Store it in +$26.
03:DDB7   8   8   RTS
```

### 03:DA3B

Initialize the seed.

```asm
; Source    M   X   Instruction       Interpretation
03:DA3B   8   8   LDA #$02
03:DA3D   8   8   STA $01           ; Select phase 2.
03:DA3F   8   8   LDA #$3E
03:DA41   8   8   STA $16
03:DA43   8   8   LDA #$26
03:DA45   8   8   JSL $08C690       ; Choose sequence $26.
03:DA49   8   8   LDA #$06
03:DA4B   8   8   STA $12
03:DA4D   8   8   STZ $30
03:DA4F   8   8   LDA $11
03:DA51   8   8   AND #$C0
03:DA53   8   8   ORA $7F8345
03:DA57   8   8   STA $11
03:DA59   8   8   LDA $11
03:DA5B   8   8   AND #$0E
03:DA5D   8   8   STA $3B           ; Save mask $0E of +$11.
03:DA5F   8   8   REP #$20
03:DA61  16   8   LDA $09DD
03:DA64  16   8   STA $0000         ; Copy player X and Y to scratch words $0000 and $0002.
03:DA67  16   8   LDA $09E0
03:DA6A  16   8   STA $0002
03:DA6D  16   8   LDA $05
03:DA6F  16   8   STA $0004         ; Copy seed X and Y to $0004 and $0006.
03:DA72  16   8   LDA $08
03:DA74  16   8   STA $0006
03:DA77  16   8   LDA #$0600
03:DA7A  16   8   STA $0008         ; Supply magnitude $0600.
03:DA7D  16   8   JSL $0481C1       ; Call the vector helper with word A.
03:DA81  16   8   LDA $0000
03:DA84  16   8   STA $1A           ; Store both output words as speeds.
03:DA86  16   8   LDA $0002
03:DA89  16   8   STA $1C
03:DA8B  16   8   LDA #$DF3D
03:DA8E  16   8   STA $20           ; Use $DF3D.
03:DA90  16   8   SEP #$20
03:DA92   8   8   LDA #$02
03:DA94   8   8   STA $26
03:DA96   8   8   LDA #$05
03:DA98   8   8   STA $27           ; Begin with health 5.
03:DA9A   8   8   STZ $1F
03:DA9C   8   8   LDA #$40
03:DA9E   8   8   STA $1E           ; Set acceleration $0040.
03:DAA0   8   8   LDA #$73
03:DAA2   8   8   JSL $00851E       ; Issue a command and continue into motion.
```

### 03:DAA6

Apply seed motion and resolve the first terrain bit.

```asm
; Source    M   X   Instruction       Interpretation
03:DAA6   8   8   LDA $3B
03:DAA8   8   8   TSB $11           ; Reapply saved flags.
03:DAAA   8   8   JSL $00D98D       ; Call accelerated motion.
03:DAAE   8   8   REP #$20
03:DAB0  16   8   LDA $1C
03:DAB2  16   8   CMP #$F800
03:DAB5  16   8   BPL $03:DABC      ; Keep the current vertical speed when the comparison with $F800 is nonnegative.
03:DAB7  16   8   LDA #$F800
03:DABA  16   8   STA $1C           ; Otherwise clamp it to $F800.
03:DABC  16   8   SEP #$20
03:DABE   8   8   JSL $08CD5E       ; Update collision flags.
03:DAC2   8   8   LDA $2B
03:DAC4   8   8   AND #$08
03:DAC6   8   8   BEQ $03:DACE      ; Test bit 3 first.
03:DAC8   8   8   STZ $1C           ; Clear both bytes of vertical speed on that bit.
03:DACA   8   8   STZ $1D
03:DACC   8   8   BRA $03:DAFA      ; Skip lower-priority bits.
```

### 03:DACE

Test seed contact bit 2.

```asm
; Source    M   X   Instruction       Interpretation
03:DACE   8   8   LDA $2B
03:DAD0   8   8   AND #$04
03:DAD2   8   8   BEQ $03:DADC      ; On zero try the next bit.
03:DAD4   8   8   STZ $37           ; Choose orientation zero.
03:DAD6   8   8   LDA #$04
03:DAD8   8   8   STA $01           ; Enter phase 4.
03:DADA   8   8   BRA $03:DAFA      ; Join the shared check.
```

### 03:DADC

Test seed contact bit 1.

```asm
; Source    M   X   Instruction       Interpretation
03:DADC   8   8   LDA $2B
03:DADE   8   8   AND #$02
03:DAE0   8   8   BEQ $03:DAEC      ; On zero try bit 0.
03:DAE2   8   8   LDA #$20
03:DAE4   8   8   STA $37           ; Choose orientation $20.
03:DAE6   8   8   LDA #$04
03:DAE8   8   8   STA $01           ; Enter phase 4.
03:DAEA   8   8   BRA $03:DAFA      ; Join the shared check.
```

### 03:DAEC

Test seed contact bit 0 and the global stop condition.

```asm
; Source    M   X   Instruction       Interpretation
03:DAEC   8   8   LDA $2B
03:DAEE   8   8   AND #$01
03:DAF0   8   8   BEQ $03:DAFA      ; No contact skips selection.
03:DAF2   8   8   LDA #$60
03:DAF4   8   8   STA $37           ; Choose orientation $60.
03:DAF6   8   8   LDA #$04
03:DAF8   8   8   STA $01           ; Enter phase 4.
03:DAFA   8   8   LDA $7FCD94
03:DAFE   8   8   DEC A             ; Decrement only the accumulator copy of $7F:CD94.
03:DAFF   8   8   BNE $03:DB0A      ; Continue unless it originally equaled 1.
03:DB01   8   8   JSL $08E0F0       ; Run the termination helper.
03:DB05   8   8   JSL $00DB67       ; Reset projectile.
03:DB09   8   8   RTS
```

### 03:DB0A

Submit the moving seed.

```asm
; Source    M   X   Instruction       Interpretation
03:DB0A   8   8   JSL $08D752       ; Test contact.
03:DB0E   8   8   JSL $00D859       ; Submit.
03:DB12   8   8   RTS
```

### 03:DB13

Request a small linked record.

```asm
; Source    M   X   Instruction       Interpretation
03:DB13   8   8   LDA #$06
03:DB15   8   8   STA $01           ; Enter phase 6 before requesting the slot.
03:DB17   8   8   REP #$10
03:DB19   8  16   JSL $00DA97       ; Call $00:DA97 with X already wide.
03:DB1D   8  16   BNE $03:DB4E      ; Failure skips link installation without reverting phase.
03:DB1F   8  16   INC $0000,X       ; Activate record.
03:DB22   8  16   LDA #$1F
03:DB24   8  16   STA $000A,X       ; Set small-pool ID $1F.
03:DB27   8  16   LDA #$08
03:DB29   8  16   STA $000B,X       ; Set subtype 8.
03:DB2C   8  16   LDA $18
03:DB2E   8  16   STA $0018,X       ; Copy +$18.
03:DB31   8  16   LDA $11
03:DB33   8  16   STA $0011,X       ; Copy +$11.
03:DB36   8  16   REP #$20
03:DB38  16  16   LDA $05
03:DB3A  16  16   STA $0005,X       ; Copy X.
03:DB3D  16  16   LDA $08
03:DB3F  16  16   STA $0008,X       ; Copy Y.
03:DB42  16  16   SEP #$20
03:DB44   8  16   LDA $37
03:DB46   8  16   STA $001E,X       ; Store orientation in the linked +$1E.
03:DB49   8  16   STZ $000C,X       ; Clear linked +$0C.
03:DB4C   8  16   STX $38           ; Store slot address at projectile +$38.
03:DB4E   8  16   SEP #$10          ; Return to narrow indexes.
03:DB50   8   8   RTS
```

### 03:DB51

Compute the next seed orientation.

```asm
; Source    M   X   Instruction       Interpretation
03:DB51   8   8   LDA $3B
03:DB53   8   8   TSB $11           ; Restore masked flags.
03:DB55   8   8   JSL $08DD6A       ; Obtain a direction value.
03:DB59   8   8   AND #$FE          ; Clear low bit and shift twice to form the target offset.
03:DB5B   8   8   ASL A
03:DB5C   8   8   ASL A
03:DB5D   8   8   STA $0000
03:DB60   8   8   REP #$10
03:DB62   8  16   LDY $38           ; Load linked record pointer.
03:DB64   8  16   LDA $001E,Y
03:DB67   8  16   SEC
03:DB68   8  16   SBC $0000         ; Subtract target from its +$1E byte.
03:DB6B   8  16   BEQ $03:DB89      ; Equality skips adjustment.
03:DB6D   8  16   AND #$7F
03:DB6F   8  16   CMP #$40
03:DB71   8  16   BPL $03:DB7F      ; A masked difference at least $40 selects addition.
03:DB73   8  16   LDA $001E,Y
03:DB76   8  16   SEC
03:DB77   8  16   SBC #$08          ; Otherwise subtract eight.
03:DB79   8  16   AND #$7F          ; Wrap to seven bits.
03:DB7B   8  16   STA $37           ; Save the orientation.
03:DB7D   8  16   BRA $03:DB89      ; Join selection.
```

### 03:DB7F

Position and test the attached seed.

```asm
; Source    M   X   Instruction       Interpretation
03:DB7F   8  16   LDA $001E,Y
03:DB82   8  16   CLC
03:DB83   8  16   ADC #$08          ; Add eight on the opposite rotation branch.
03:DB85   8  16   AND #$7F          ; Wrap to seven bits.
03:DB87   8  16   STA $37
03:DB89   8  16   SEP #$10
03:DB8B   8   8   LDX $37
03:DB8D   8   8   LDA $DF78,X       ; Read selector by current orientation.
03:DB90   8   8   JSL $08C690
03:DB94   8   8   LDX $37
03:DB96   8   8   LDA $11
03:DB98   8   8   AND #$3F
03:DB9A   8   8   ORA $DF79,X       ; Merge the orientation flags.
03:DB9D   8   8   STA $11
03:DB9F   8   8   REP #$30
03:DBA1  16  16   LDY $38           ; Re-read the linked address.
03:DBA3  16  16   TXA
03:DBA4  16  16   AND #$00FF
03:DBA7  16  16   TAX
03:DBA8  16  16   LDA $DF7A,X
03:DBAB  16  16   AND #$00FF
03:DBAE  16  16   BIT $DF79,X       ; Test bit 6 of the $DF7A byte through a word BIT.
03:DBB1  16  16   BVC $03:DBB6
03:DBB3  16  16   ORA #$FF00
03:DBB6  16  16   EOR #$FFFF
03:DBB9  16  16   INC A
03:DBBA  16  16   CLC
03:DBBB  16  16   ADC $0005,Y
03:DBBE  16  16   STA $05           ; Subtract the extended offset from linked X.
03:DBC0  16  16   LDA $DF7B,X
03:DBC3  16  16   AND #$00FF
03:DBC6  16  16   BIT $DF7A,X
03:DBC9  16  16   BVC $03:DBCE
03:DBCB  16  16   ORA #$FF00
03:DBCE  16  16   EOR #$FFFF
03:DBD1  16  16   INC A
03:DBD2  16  16   CLC
03:DBD3  16  16   ADC $0008,Y
03:DBD6  16  16   STA $08           ; Apply the second component to linked Y.
03:DBD8  16  16   LDA $001E,Y       ; Take the linked orientation for a second adjustment.
03:DBDB  16  16   AND #$00FF
03:DBDE  16  16   TAX
03:DBDF  16  16   LDA $DF7C,X
03:DBE2  16  16   AND #$00FF
03:DBE5  16  16   BIT $DF7B,X
03:DBE8  16  16   BVC $03:DBED
03:DBEA  16  16   ORA #$FF00
03:DBED  16  16   EOR #$FFFF
03:DBF0  16  16   INC A
03:DBF1  16  16   CLC
03:DBF2  16  16   ADC $05
03:DBF4  16  16   STA $05           ; Save adjusted X.
03:DBF6  16  16   LDA $DF7D,X
03:DBF9  16  16   AND #$00FF
03:DBFC  16  16   BIT $DF7C,X
03:DBFF  16  16   BVC $03:DC04
03:DC01  16  16   ORA #$FF00
03:DC04  16  16   EOR #$FFFF
03:DC07  16  16   INC A
03:DC08  16  16   CLC
03:DC09  16  16   ADC $08
03:DC0B  16  16   STA $08           ; Save adjusted Y.
03:DC0D  16  16   SEP #$30
03:DC0F   8   8   LDA $7FCD94
03:DC13   8   8   DEC A
03:DC14   8   8   BEQ $03:DC2A      ; Shared value 1 forces teardown.
03:DC16   8   8   JSL $08D752       ; Test player contact.
03:DC1A   8   8   JSL $08D79A       ; Scan weapons.
03:DC1E   8   8   BEQ $03:DC3E      ; Zero result keeps the record.
03:DC20   8   8   LDA #$0E
03:DC22   8   8   TRB $11           ; Clear bits $0E on a hit.
03:DC24   8   8   LDA $27
03:DC26   8   8   AND #$7F
03:DC28   8   8   BNE $03:DC3E      ; Nonzero remaining health keeps the record.
03:DC2A   8   8   REP #$10
03:DC2C   8  16   LDX $38
03:DC2E   8  16   LDA #$06
03:DC30   8  16   STA $0001,X       ; Set linked phase 6.
03:DC33   8  16   SEP #$10
03:DC35   8   8   JSL $08E0F0       ; Run the termination helper.
03:DC39   8   8   JSL $00DB67       ; Reset projectile.
03:DC3D   8   8   RTS
```

### 03:DC3E

Submit the surviving seed.

```asm
; Source    M   X   Instruction       Interpretation
03:DC3E   8   8   JSL $00D859       ; Call the camera gate.
03:DC42   8   8   RTS
```

### 80:D221

Select the creator by type 3 ID.

```asm
; Source    M   X   Instruction       Interpretation
80:D221   8   8   LDA $0A           ; Read type 3 ID.
80:D223   8   8   ASL A             ; Double $23 to $46.
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; Select the bank $80 word at $FB8E plus $46.
```

### 80:FD0D

Bridge Wire Sponge.

```asm
; Source    M   X   Instruction       Interpretation
80:FD0D   8   8   JSL $049A29       ; Call $04:9A29.
80:FD11   8   8   RTS               ; Resume the actor scheduler.
```

### 04:9A29

Select body phase.

```asm
; Source    M   X   Instruction       Interpretation
04:9A29   8   8   LDX $01
04:9A2B   8   8   JSR ($9A2F,X)     ; Use +$01 as a bank $04 table offset.
04:9A2E   8   8   RTL
```

### 04:9A35

Select introduction action.

```asm
; Source    M   X   Instruction       Interpretation
04:9A35   8   8   LDX $02
04:9A37   8   8   JMP ($9A3A,X)     ; Action 4 uses the table word at $9A3E.
```

### 04:9B00

Select introduction step.

```asm
; Source    M   X   Instruction       Interpretation
04:9B00   8   8   LDX $03
04:9B02   8   8   JSR ($9B0A,X)     ; Offset zero reaches entry hook setup.
04:9B05   8   8   JSL $00D859       ; Submit body.
04:9B09   8   8   RTS
```

### 04:9B1A

Prepare entry hook.

```asm
; Source    M   X   Instruction       Interpretation
04:9B1A   8   8   LDA #$02
04:9B1C   8   8   STA $03           ; Advance step to 2.
04:9B1E   8   8   REP #$10          ; Widen X.
04:9B20   8  16   LDX #$FE00
04:9B23   8  16   STX $1C           ; Initialize the body vertical speed and proceed to allocation.
```

### 04:9F7E

Request the pull hook.

```asm
; Source    M   X   Instruction       Interpretation
04:9F7E   8   8   REP #$10
04:9F80   8  16   JSL $00DB1C
04:9F84   8  16   BNE $04:A000      ; Fail directly to $04:A000.
04:9F86   8  16   INC $0000,X
04:9F89   8  16   LDA #$10
04:9F8B   8  16   STA $000A,X       ; Write ID $10.
04:9F8E   8  16   STZ $000B,X       ; Clear subtype.
04:9F91   8  16   LDA $18
04:9F93   8  16   STA $0018,X
04:9F96   8  16   LDA $11
04:9F98   8  16   STA $0011,X
04:9F9B   8  16   REP #$21
04:9F9D  16  16   LDA #$FFE2
04:9FA0  16  16   BIT $10
04:9FA2  16  16   BVC $04:9FA7      ; Choose negative or positive 30 by facing.
04:9FA4  16  16   LDA #$001E
04:9FA7  16  16   CLC
04:9FA8  16  16   ADC $05
04:9FAA  16  16   STA $0005,X       ; Save displaced X.
04:9FAD  16  16   TDC
04:9FAE  16  16   STA $0038,X       ; Link parent.
04:9FB1  16  16   SEP #$20
04:9FB3   8  16   LDA #$00
04:9FB5   8  16   STA $7FCD90       ; Reset extension.
```

### 04:A16D

Request the guard hook.

```asm
; Source    M   X   Instruction       Interpretation
04:A16D   8   8   REP #$10
04:A16F   8  16   JSL $00DB1C
04:A173   8  16   BEQ $04:A17C      ; Branch on allocation success.
04:A175   8  16   SEP #$10
04:A177   8   8   STZ $02           ; Failure clears body action.
04:A179   8   8   STZ $03           ; Also reset body step.
04:A17B   8   8   RTS
```

### 04:A17C

Install guard subtype 2.

```asm
; Source    M   X   Instruction       Interpretation
04:A17C   8  16   INC $0000,X
04:A17F   8  16   LDA #$10
04:A181   8  16   STA $000A,X       ; Write ID $10.
04:A184   8  16   LDA #$02
04:A186   8  16   STA $000B,X       ; Write subtype 2.
04:A189   8  16   LDA $18
04:A18B   8  16   STA $0018,X
04:A18E   8  16   LDA $11
04:A190   8  16   STA $0011,X
04:A193   8  16   REP #$20
04:A195  16  16   LDA $05
04:A197  16  16   STA $0005,X       ; Copy body X.
04:A19A  16  16   LDA $08
04:A19C  16  16   STA $0008,X       ; Copy Y.
04:A19F  16  16   TDC
04:A1A0  16  16   STA $0038,X       ; Link the parent.
04:A1A3  16  16   STZ $33
04:A1A5  16  16   SEP #$20
04:A1A7   8  16   SEP #$30
04:A1A9   8   8   LDA #$05
04:A1AB   8   8   JSL $08C690
04:A1AF   8   8   LDA $7FCD91
04:A1B3   8   8   CMP #$FF
04:A1B5   8   8   BNE $04:A1BE      ; Test for the shared $FF signal.
04:A1B7   8   8   LDA #$02
04:A1B9   8   8   STA $02           ; Select body action 2 on that result.
04:A1BB   8   8   STZ $03
```

### 04:A2BC

Request the ceiling hook.

```asm
; Source    M   X   Instruction       Interpretation
04:A2BC   8   8   REP #$10
04:A2BE   8  16   JSL $00DB1C
04:A2C2   8  16   BEQ $04:A2C7      ; Success enters subtype setup.
04:A2C4   8  16   JMP $A371         ; Failure jumps away.
```

### 04:A2C7

Install ceiling subtype 4.

```asm
; Source    M   X   Instruction       Interpretation
04:A2C7   8  16   INC $0000,X
04:A2CA   8  16   LDA #$10
04:A2CC   8  16   STA $000A,X       ; Write ID $10.
04:A2CF   8  16   LDA #$04
04:A2D1   8  16   STA $000B,X       ; Write subtype 4.
04:A2D4   8  16   LDA $18
04:A2D6   8  16   STA $0018,X
04:A2D9   8  16   LDA $11
04:A2DB   8  16   STA $0011,X
04:A2DE   8  16   REP #$20
04:A2E0  16  16   LDA #$0006
04:A2E3  16  16   BIT $10
04:A2E5  16  16   BVC $04:A2EA      ; Facing selects +6 or -6.
04:A2E7  16  16   LDA #$FFFA
04:A2EA  16  16   CLC
04:A2EB  16  16   ADC $05
04:A2ED  16  16   STA $0005,X       ; Set X.
04:A2F0  16  16   LDA $08
04:A2F2  16  16   SEC
04:A2F3  16  16   SBC #$002A
04:A2F6  16  16   STA $0008,X       ; Set Y 42 above body.
04:A2F9  16  16   TDC
04:A2FA  16  16   STA $0038,X       ; Link parent.
04:A2FD  16  16   SEP #$20
04:A2FF   8  16   LDA #$00
04:A301   8  16   STA $7FCD90       ; Reset extension.
```

### 04:A453

Request seed subtype 8.

```asm
; Source    M   X   Instruction       Interpretation
04:A453   8   8   REP #$10
04:A455   8  16   JSL $00DB1C
04:A459   8  16   BNE $04:A491      ; Failure bypasses child setup and count increment.
04:A45B   8  16   INC $0000,X
04:A45E   8  16   LDA #$10
04:A460   8  16   STA $000A,X       ; Store ID $10.
04:A463   8  16   LDA #$08
04:A465   8  16   STA $000B,X       ; Store subtype 8.
04:A468   8  16   LDA $18
04:A46A   8  16   STA $0018,X
04:A46D   8  16   LDA $11
04:A46F   8  16   STA $0011,X
04:A472   8  16   REP #$20
04:A474  16  16   LDA $05
04:A476  16  16   STA $0005,X       ; Copy body X.
04:A479  16  16   LDA $08
04:A47B  16  16   SEC
04:A47C  16  16   SBC #$0020
04:A47F  16  16   STA $0008,X       ; Place seed 32 above body.
04:A482  16  16   TDC               ; TDC obtains the body direct page.
04:A483  16  16   STA $0038,X       ; Save this nonzero address in child +$38.
04:A486  16  16   SEP #$20
04:A488   8  16   LDA $7FCD92
04:A48C   8  16   INC A
04:A48D   8  16   STA $7FCD92       ; Increment the shared seed count on success.
04:A491   8  16   SEP #$10          ; Restore narrow X.
04:A493   8   8   JSL $08C673
04:A497   8   8   RTS
```

### 04:A5C5

Request the storm bolt.

```asm
; Source    M   X   Instruction       Interpretation
04:A5C5   8   8   JSL $00DB1C       ; Allocate a projectile.
```

### 04:A5C9

Install subtype $0A.

```asm
; Source    M   X   Instruction       Interpretation
04:A5C9   8  16   BNE $04:A5F5      ; Failure skips the writes.
04:A5CB   8  16   INC $0000,X
04:A5CE   8  16   LDA #$10
04:A5D0   8  16   STA $000A,X       ; Store ID $10.
04:A5D3   8  16   LDA #$0A
04:A5D5   8  16   STA $000B,X       ; Store subtype $0A.
04:A5D8   8  16   LDA $11
04:A5DA   8  16   STA $0011,X
04:A5DD   8  16   REP #$20
04:A5DF  16  16   LDA $05
04:A5E1  16  16   STA $0005,X
04:A5E4  16  16   LDA $08
04:A5E6  16  16   SEC
04:A5E7  16  16   SBC #$0052
04:A5EA  16  16   STA $0008,X       ; Place Y 82 above creator.
04:A5ED  16  16   SEP #$20
04:A5EF   8  16   STZ $39           ; Clear bolt cursor.
04:A5F1   8  16   LDA #$14
04:A5F3   8  16   STA $33           ; Seed body timer 20.
04:A5F5   8  16   SEP #$10
```

### 04:A969

Request a side bolt.

```asm
; Source    M   X   Instruction       Interpretation
04:A969   8   8   JSL $00DB1C       ; Request a slot before advancing the offset cursor.
```

### 04:A96D

Install subtype $0E.

```asm
; Source    M   X   Instruction       Interpretation
04:A96D   8  16   BNE $04:A9AD      ; On failure skip the search.
04:A96F   8  16   INC $0000,X
04:A972   8  16   LDA #$10
04:A974   8  16   STA $000A,X       ; Set ID $10.
04:A977   8  16   LDA #$0E
04:A979   8  16   STA $000B,X       ; Set subtype $0E.
04:A97C   8  16   LDA $11
04:A97E   8  16   STA $0011,X
04:A981   8  16   REP #$20
04:A983  16  16   LDA $39
04:A985  16  16   AND #$00FF
04:A988  16  16   ASL A
04:A989  16  16   TAY
04:A98A  16  16   INC $39           ; Increment the cursor after doubling its low byte for indexing.
04:A98C  16  16   LDA $05
04:A98E  16  16   CLC
04:A98F  16  16   ADC $C9CF,Y
04:A992  16  16   STA $0005,X       ; Write trial X.
04:A995  16  16   SEC
04:A996  16  16   SBC $1E5D
04:A999  16  16   SEC
04:A99A  16  16   SBC #$0008
04:A99D  16  16   CMP #$00F0
04:A9A0  16  16   BCS $04:A983      ; Retry until unsigned X minus camera X minus eight is below 240.
04:A9A2  16  16   LDA $08
04:A9A4  16  16   SEC
04:A9A5  16  16   SBC #$0022
04:A9A8  16  16   STA $0008,X       ; Set Y 34 above creator.
04:A9AB  16  16   SEP #$20
04:A9AD   8  16   SEP #$10
```

### 03:F242

Gate subtype $0C production.

```asm
; Source    M   X   Instruction       Interpretation
03:F242   8   8   LDA $7FCD94
03:F246   8   8   CMP #$02
03:F248   8   8   BNE $03:F2A2      ; Require shared state 2.
03:F24A   8   8   JSL $08CB42       ; Call the random helper.
03:F24E   8   8   AND #$07
03:F250   8   8   BNE $03:F2A2      ; Only a zero low-three-bit result requests the projectile.
```

### 03:DD53

Request an impact record.

```asm
; Source    M   X   Instruction       Interpretation
03:DD53   8   8   PHP               ; Preserve status.
03:DD54   8   8   SEP #$30
03:DD56   8   8   JSL $00DA97       ; Request a small record from another pool.
```

### 03:DD5A

Initialize the impact record on success.

```asm
; Source    M   X   Instruction       Interpretation
03:DD5A   8  16   BNE $03:DDA7      ; Failure returns without drawing a random value.
03:DD5C   8  16   INC $0000,X
03:DD5F   8  16   LDA #$2B
03:DD61   8  16   STA $000A,X       ; Set ID $2B.
03:DD64   8  16   LDA $11
03:DD66   8  16   STA $0011,X
03:DD69   8  16   STZ $000C,X
03:DD6C   8  16   LDA #$51
03:DD6E   8  16   STA $000B,X       ; Set subtype $51.
03:DD71   8  16   REP #$20
03:DD73  16  16   LDA $05
03:DD75  16  16   STA $0005,X       ; Copy X.
03:DD78  16  16   LDA $08
03:DD7A  16  16   STA $0008,X       ; Copy Y.
03:DD7D  16  16   JSL $08CB42
03:DD81  16  16   AND #$01FF        ; Retain nine bits.
03:DD84  16  16   LDY $0B
03:DD86  16  16   CPY #$0004
03:DD89  16  16   BNE $03:DD8F      ; Subtype 4 subtracts $0100.
03:DD8B  16  16   SEC
03:DD8C  16  16   SBC #$0100
03:DD8F  16  16   BIT $10
03:DD91  16  16   BVC $03:DD97      ; Facing controls negation.
03:DD93  16  16   EOR #$FFFF
03:DD96  16  16   INC A
03:DD97  16  16   STA $001A,X       ; Store horizontal speed.
03:DD9A  16  16   STZ $001C,X       ; Clear vertical speed.
03:DD9D  16  16   SEP #$20
03:DD9F   8  16   STZ $001F,X
03:DDA2   8  16   LDA #$40
03:DDA4   8  16   STA $001E,X       ; Set acceleration $40.
03:DDA7   8  16   PLP               ; Restore status.
```

### 03:DDA8

Return to the impact caller.

```asm
; Source    M   X   Instruction       Interpretation
03:DDA8   8   8   RTL               ; Both ordinary triple-call sites enter with narrow A and X.
```

### 03:ED4D

Check the boosted link effect.

```asm
; Source    M   X   Instruction       Interpretation
03:ED4D   8   8   JSR $F242         ; Call the subtype $0C gate from the small-record hook link code.
```

### 03:ED93

Check the boosted link effect.

```asm
; Source    M   X   Instruction       Interpretation
03:ED93   8   8   JSR $F242         ; Call the subtype $0C gate from the small-record hook link code.
```

### 03:EE19

Check the boosted link effect.

```asm
; Source    M   X   Instruction       Interpretation
03:EE19   8   8   JSR $F242         ; Call the subtype $0C gate from the small-record hook link code.
```

### 03:EE4C

Check the boosted link effect.

```asm
; Source    M   X   Instruction       Interpretation
03:EE4C   8   8   JSR $F242         ; Call the subtype $0C gate from the small-record hook link code.
```

### 03:EE77

Check the boosted link effect.

```asm
; Source    M   X   Instruction       Interpretation
03:EE77   8   8   JSR $F242         ; Call the subtype $0C gate from the small-record hook link code.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `EnemyExtractor/Cpu65816.cs`
- `docs/parity/native-code/x2/x2-service-00d834.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `docs/parity/native-code/x2/x2-weapon-slots.md`
- `docs/bosses/X2.md`
- `docs/bosses/review/wire-sponge/Hooks.md`
- `docs/bosses/review/wire-sponge/Projectiles.md`
- `docs/parity/native-code/x2/x2-wire-sponge.md`
- `XSharp.Bosses.X2/Controllers/WireSpongeHook.cs`
- `XSharp.Bosses.X2/Controllers/WireSpongeProjectile.cs`

## Open questions

- The seed pointer differs from the description in Projectiles.md. $04:A482 transfers the body direct page, then $04:A483 writes it to child +$38. Only successful support allocation at $03:DB4C replaces it. Failure still leaves phase 6 selected. No exhaustion was observed, so the actual later effect and host fallback equivalence remain open.
- The observed offset and state tables identify possible dispatch and creation. They do not establish that every role runs during either encounter. The review does not establish live collision order, link scheduling or exact parity with the C# controllers.
- The bolt initializers add ten without a local carry clear. The normal ID doubling for $10 leaves carry clear. Other entry contexts were not tested. Position and descriptor reads with absolute operands require the caller data bank.
