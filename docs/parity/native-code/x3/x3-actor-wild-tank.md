# X3 — Wild Tank charge delay, shell ownership and bomb capture

X3 USA, SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. Enemy $1D allocates projectile $0D in a separate pool. Charge writes velocity before waiting. The nonzero branch at $07:D28D skips both the probe and horizontal integration, landing on the dust test. With the normal initial $46, visits 1 through 69 of action $08 reach dust without charge motion. Visit 70 is the first that can move. The timer then stays at one until blocked. Receiver $04 response $84 links a tank to an ordinary Parasitic Bomb through another pair of fields. The scheduler selects byte widths and the direct page for each record. The word operations use explicit width changes. Absolute low addresses assume WRAM mirrors and the data tables assume DBR $06.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Tank direct page | +$01 | 1 | Even routine byte. $04 removes the body and $0A delegates to special processing. | `07:D011`, `07:D031`, `07:D0DB`, `07:D0E2` |
| Tank direct page | +$02 | 1 | Even action while active. On removal zero permits effects and a nonzero byte suppresses them. | `07:D0B4`, `07:D0DD`, `07:D0E4`, `07:D0F7`, `07:D288` |
| Tank direct page | +$03 | 1 | Nested ambush or volley byte offset, interpreted by the current action. | `07:D12C`, `07:D14E`, `07:D1FF`, `07:D22B`, `07:D258` |
| Tank direct page | +$0B | 1 | Placement byte. Zero starts buried and one starts the exposed wait. | `07:D058`, `07:D05C` |
| Tank direct page | +$0F | 1 | Script flags. Bit seven marks the terminal condition and the exact value one requests launch. | `07:D20B`, `07:D248`, `07:D25A`, `07:D262` |
| Tank direct page | +$1A | 2 | Signed horizontal velocity in 1/256 pixel units. Setting velocity does not itself integrate X. | `07:D1BF`, `07:D1E5`, `07:D276`, `07:D298`, `07:D383` |
| Tank direct page | +$27 | 1 | HP byte. The returned-shell damage check branches on zero or a negative subtraction. | `07:D0C1`, `07:D0C6` |
| Tank direct page | +$28 | 1 | Receiver index. Initially four, temporarily one during ambush. | `07:D02B`, `07:D066`, `07:D140` |
| Tank direct page | +$34 | 1 | Action timer. Charge starts at 70, then rechecks with a one-count timer after expiry. Overlapped by the high byte of the bomb link in routine $0A. | `07:D081`, `07:D189`, `07:D256`, `07:D27E`, `07:D28B`, `07:D28F` |
| Tank direct page | +$36 | 1 | Remaining rounds, three through zero. Copied before recoil consumes a round. | `07:D049`, `07:D1EC`, `07:D24C`, `07:D2E2` |
| Tank direct page | +$39 | 1 | Repeated damage latch assigned from the returning shell. Tested after action and player contact. | `07:D043`, `07:D0BD` |
| Tank direct page | +$3C | 1 | Outstanding initialized shell count. Allows offscreen updates and gates admission of a new volley. | `07:D045`, `07:D0AC`, `07:D3C7` |
| Shell direct page | +$01 | 1 | Even routine offset. Release is deferred to routine four. | `04:F8DE`, `04:F905`, `04:F9FB`, `04:FB07`, `04:FB14` |
| Shell direct page | +$02 | 1 | Exit reason. Nonzero suppresses fragments and explosion. | `04:F979`, `04:F9F3`, `04:F9F7`, `04:FB09` |
| Shell direct page | +$03 | 1 | Even shell substate, 0 flight, 2 activation, 4 planted, 6 expiry. | `04:F907`, `04:F9B9`, `04:F9EE`, `04:FA40`, `04:FAA3`, `04:FAC3` |
| Shell direct page | +$0B | 1 | Owner round count at launch. Values three, two and one select descending speeds. | `04:F92B`, `04:F92D`, `04:F92E` |
| Shell direct page | +$11 | 1 | Live attributes. Bits 1 through 3 are masked on even nonzero expiry counts. | `04:F9AB`, `04:FA5A`, `04:FB21` |
| Shell direct page | +$1A | 2 | Signed launch speed. Right 672, 592, 512. Left -673, -593, -513. | `04:F93B`, `04:F943` |
| Shell direct page | +$20 | 2 | Bank $06 paired collision record. Five ten-byte records begin at $D25D. Each holds two five-byte descriptors. | `04:F94D`, `04:FA36`, `04:FA72`, `04:FA80`, `04:FA95`, `04:FACF` |
| Shell direct page | +$39 | 1 | Activation bit and payload for owner +$39. A normal return transfers zero. | `04:F921`, `04:FA91`, `04:FAFE`, `04:FB00` |
| Shell direct page | +$3A | 1 | Initial $FF sentinel, 127 eligible countdown visits and 16 expiry visits. | `04:F925`, `04:FAB3`, `04:FABB`, `04:FABD`, `04:FAC7`, `04:FB0E` |
| Shell direct page | +$3E | 2 | Low WRAM address of the tank. Both allocation accounting and the proximity test use this pointer. | `04:F8F4`, `04:F972`, `04:F99E`, `04:FAAA`, `04:FAD1`, `04:FAFC` |
| Tank routine $0A | +$33 | 2 | Player weapon address set by response $84. Overlaps the normal timer. | `04:D028`, `02:DE63`, `02:DE69` |
| Player weapon | +$38 | 2 | Reciprocal tank address for Parasitic Bomb capture. | `04:D02B` |
| ROM bank $06 | $C10B | 8 | Two pairs of signed word offsets. Facing clear gives (+3,-33) and facing set gives (-4,-33). | `07:D2FC`, `07:D305` |
| ROM bank $06 | $D28F | 6 | Three little-endian unsigned speed magnitudes selected with stride two. | `04:F938`, `04:F940` |
| ROM bank $06 | $E5A9 | 38 | Receiver four row. Column eight is $84, interpreted as an indirect handler offset after masking. | `04:CEF3`, `04:CF0E`, `04:CF19` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:FA69` | `98 FB` | `00` | `00:FB98` | `00:DD24` | Enemy directory $FA2F plus twice $1D. |
| `00:F8F2` | `7A F9` | `00` | `00:F97A` | `00:DCBD` | Projectile directory $F8D8 plus twice $0D. |
| `00:FB99` | `11 D0 07` | encoded | `07:D011` | `00:FB98` | Wild Tank handler. |
| `00:F97B` | `DE F8 04` | encoded | `04:F8DE` | `00:F97A` | Wild Tank shell handler. |
| `07:D017` | `23 D0` | `07` | `07:D023` | `07:D013` | Even offset $00. Initialize. |
| `07:D019` | `A0 D0` | `07` | `07:D0A0` | `07:D013` | Even offset $02. Active body. |
| `07:D01B` | `F1 D0` | `07` | `07:D0F1` | `07:D013` | Even offset $04. Removal. |
| `07:D01D` | `88 D0` | `07` | `07:D088` | `07:D013` | Even offset $06. Temporary reaction. |
| `07:D01F` | `95 D0` | `07` | `07:D095` | `07:D013` | Even offset $08. Resume body. |
| `07:D021` | `9B D0` | `07` | `07:D09B` | `07:D013` | Even offset $0A. Shared linked reaction. |
| `07:D060` | `64 D0` | `07` | `07:D064` | `07:D05C` | Even offset $00. Buried placement. |
| `07:D062` | `75 D0` | `07` | `07:D075` | `07:D05C` | Even offset $02. Exposed placement. |
| `07:D09C` | `F6 DD 02` | encoded | `02:DDF6` | `07:D09B` | Shared special-state entry. |
| `07:D0E7` | `2C D1` | `07` | `07:D12C` | `07:D0B6` | Even offset $00. Ambush. |
| `07:D0E9` | `9B D1` | `07` | `07:D19B` | `07:D0B6` | Even offset $02. Wait. |
| `07:D0EB` | `C4 D1` | `07` | `07:D1C4` | `07:D0B6` | Even offset $04. Patrol. |
| `07:D0ED` | `FF D1` | `07` | `07:D1FF` | `07:D0B6` | Even offset $06. Volley. |
| `07:D0EF` | `8B D2` | `07` | `07:D28B` | `07:D0B6` | Even offset $08. Delayed charge. |
| `07:D132` | `36 D1` | `07` | `07:D136` | `07:D12E` | Even offset $00. Test player proximity. |
| `07:D134` | `64 D1` | `07` | `07:D164` | `07:D12E` | Even offset $02. Move and check emergence completion. |
| `07:D205` | `0B D2` | `07` | `07:D20B` | `07:D201` | Even offset $00. Raise or reload. |
| `07:D207` | `48 D2` | `07` | `07:D248` | `07:D201` | Even offset $02. Fire or recoil. |
| `07:D209` | `62 D2` | `07` | `07:D262` | `07:D201` | Even offset $04. Lower and prepare charge. |
| `07:D25F` | `C8 D2` | `07` | `07:D2C8` | `07:D25E` | Allocate on the launch marker. |
| `07:D294` | `AB D3` | `07` | `07:D3AB` | `07:D293` | Path check, first eligible on visit 70. |
| `07:D299` | `F3 D7 02` | encoded | `02:D7F3` | `07:D298` | Integrate stored charge speed. |
| `07:D2CB` | `DE D8 02` | encoded | `02:D8DE` | `07:D2CA` | First free projectile record in [$1318,$1518). |
| `04:F8E4` | `F0 F8` | `04` | `04:F8F0` | `04:F8E0` | Even offset $00. Launch. |
| `04:F8E6` | `9C F9` | `04` | `04:F99C` | `04:F8E0` | Even offset $02. Update. |
| `04:F8E8` | `70 F9` | `04` | `04:F970` | `04:F8E0` | Even offset $04. Release. |
| `04:F8EA` | `58 F9` | `04` | `04:F958` | `04:F8E0` | Even offset $06. Temporary reaction. |
| `04:F8EC` | `65 F9` | `04` | `04:F965` | `04:F8E0` | Even offset $08. Resume. |
| `04:F8EE` | `6B F9` | `04` | `04:F96B` | `04:F8E0` | Even offset $0A. Linked reaction. |
| `04:F9FE` | `06 FA` | `04` | `04:FA06` | `04:F9BB` | Even offset $00. Flight. |
| `04:FA00` | `8D FA` | `04` | `04:FA8D` | `04:F9BB` | Even offset $02. Activate. |
| `04:FA02` | `A6 FA` | `04` | `04:FAA6` | `04:F9BB` | Even offset $04. Planted. |
| `04:FA04` | `0C FB` | `04` | `04:FB0C` | `04:F9BB` | Even offset $06. Expiry. |
| `04:F9AE` | `C2 D7 02` | encoded | `02:D7C2` | `04:F9AD` | Apply acceleration before movement. |
| `04:FA07` | `F7 C0 04` | encoded | `04:C0F7` | `04:FA06` | Terrain service before the landing-priority test. |
| `04:CFE8` | `0E D0` | `04` | `04:D00E` | `04:CF19` | Response $84 uses a four-byte displacement in the program-bank table at $CFE4. |
| `07:D0CD` | `74 CB 04` | encoded | `04:CB74` | `07:D0CC` | Common player weapon scan before reaction dispatch. |
| `04:F9BF` | `74 CB 04` | encoded | `04:CB74` | `04:F9BE` | Shell uses the same scan with receiver seven. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:DD10

Enemy dispatch with byte indexes from $00:DCC6.

```asm
; Source    M   X   Instruction       Interpretation
00:DD10   8   8   REP #$20
00:DD12  16   8   LDA $05
00:DD14  16   8   STA $22           ; Save old integer X and Y.
00:DD16  16   8   LDA $08
00:DD18  16   8   STA $24
00:DD1A  16   8   SEP #$20
00:DD1C   8   8   LDA #$80
00:DD1E   8   8   TRB $0E           ; Clear submission bit 7.
00:DD20   8   8   LDA $0A
00:DD22   8   8   ASL A             ; Double the actor byte. $1D selects offset $3A.
00:DD23   8   8   TAX
00:DD24   8   8   JMP ($FA2F,X)     ; Program-bank words for the fifteen $40-byte slots from $0D18 through $10D7.
```

### 00:DCA9

Projectile dispatch with a distinct directory.

```asm
; Source    M   X   Instruction       Interpretation
00:DCA9   8   8   REP #$20
00:DCAB  16   8   LDA $05
00:DCAD  16   8   STA $22           ; Save old integer X and Y.
00:DCAF  16   8   LDA $08
00:DCB1  16   8   STA $24
00:DCB3  16   8   SEP #$20
00:DCB5   8   8   LDA #$80
00:DCB7   8   8   TRB $0E           ; Clear submission bit 7.
00:DCB9   8   8   LDA $0A
00:DCBB   8   8   ASL A             ; Double $0D for offset $1A.
00:DCBC   8   8   TAX
00:DCBD   8   8   JMP ($F8D8,X)     ; Program-bank words for the eight $40-byte slots from $1318 through $1517.
```

### 00:FB98

Body entry veneer.

```asm
; Source    M   X   Instruction       Interpretation
00:FB98   8   8   JSL $07D011       ; D selects the current enemy.
00:FB9C   8   8   RTS               ; Return to the scheduler after RTL.
```

### 00:F97A

Shell entry veneer.

```asm
; Source    M   X   Instruction       Interpretation
00:F97A   8   8   JSL $04F8DE       ; D selects the projectile.
00:F97E   8   8   RTS               ; Return after the long service.
```

### 07:D011

Dispatch tank routine by byte offset.

```asm
; Source    M   X   Instruction       Interpretation
07:D011   8   8   LDX $01
07:D013   8   8   JSR ($D017,X)     ; Six local program-bank words. The index is already doubled.
07:D016   8   8   RTL
```

### 07:D023

Initialize the body and dispatch the placement.

```asm
; Source    M   X   Instruction       Interpretation
07:D023   8   8   JSL $02E15C       ; Descriptor $06:E28E + 5 * ($1D - 1) = $06:E31A supplies contact 4, HP 18 and receiver 4.
07:D027   8   8   LDA $26
07:D029   8   8   STA $3B           ; Save contact damage for emergence.
07:D02B   8   8   LDA $28
07:D02D   8   8   STA $3A           ; Save original receiver.
07:D02F   8   8   LDA #$02
07:D031   8   8   STA $01           ; Select active routine.
07:D033   8   8   STZ $02
07:D035   8   8   STZ $03
07:D037   8   8   JSL $02E13F       ; Face the player using integer X.
07:D03B   8   8   LDA $11
07:D03D   8   8   STA $10
07:D03F   8   8   STZ $35
07:D041   8   8   STZ $2F
07:D043   8   8   STZ $39           ; Clear repeated damage from returned shells.
07:D045   8   8   STZ $3C           ; Reset outstanding count.
07:D047   8   8   LDA #$03
07:D049   8   8   STA $36           ; Seed three rounds.
07:D04B   8   8   REP #$20
07:D04D  16   8   LDA $05
07:D04F  16   8   STA $37           ; Save integer spawn X.
07:D051  16   8   LDA #$C101
07:D054  16   8   STA $20           ; Install paired collision record.
07:D056  16   8   SEP #$20
07:D058   8   8   LDA $0B
07:D05A   8   8   ASL A             ; Double placement. Only zero and one have local entries.
07:D05B   8   8   TAX
07:D05C   8   8   JSR ($D060,X)     ; Dispatch without a range check.
07:D05F   8   8   RTS
```

### 07:D064

Suppress normal damage while buried.

```asm
; Source    M   X   Instruction       Interpretation
07:D064   8   8   LDA #$01
07:D066   8   8   STA $28           ; Replace receiver 4 with 1.
07:D068   8   8   LDA #$01
07:D06A   8   8   STA $30           ; Inhibit weapon scan.
07:D06C   8   8   STZ $26           ; Disable player contact damage.
07:D06E   8   8   LDA #$0C
07:D070   8   8   STA $12
07:D072   8   8   STZ $02           ; Action zero waits for the player.
07:D074   8   8   RTS
```

### 07:D075

Start exposed in the wait state.

```asm
; Source    M   X   Instruction       Interpretation
07:D075   8   8   LDA #$06
07:D077   8   8   STA $12
07:D079   8   8   LDA #$01
07:D07B   8   8   JSL $04B967       ; Select waiting script.
07:D07F   8   8   LDA #$3C
07:D081   8   8   STA $34           ; Load 60 visits.
07:D083   8   8   LDA #$02
07:D085   8   8   STA $02           ; Select action two.
07:D087   8   8   RTS
```

### 07:D088

Process temporary reaction.

```asm
; Source    M   X   Instruction       Interpretation
07:D088   8   8   LDA $33
07:D08A   8   8   BMI $07:D090      ; Negative +$33 bypasses the countdown.
07:D08C   8   8   DEC $30
07:D08E   8   8   BNE $07:D0A0      ; Nonzero still allows normal processing.
07:D090   8   8   JSL $02DB3F       ; Invoke the shared reaction helper.
07:D094   8   8   RTS
```

### 07:D095

Resume the body immediately.

```asm
; Source    M   X   Instruction       Interpretation
07:D095   8   8   LDA #$02
07:D097   8   8   STA $01           ; Restore routine two and continue.
07:D099   8   8   BRA $07:D0A0
```

### 07:D09B

Delegate routine $0A.

```asm
; Source    M   X   Instruction       Interpretation
07:D09B   8   8   JSL $02DDF6       ; Skip the normal action and weapon passes.
07:D09F   8   8   RTS
```

### 07:D0A0

Refresh visibility, dispatch the action and resolve contacts.

```asm
; Source    M   X   Instruction       Interpretation
07:D0A0   8   8   LDA $10
07:D0A2   8   8   TSB $11           ; Restore saved bits.
07:D0A4   8   8   JSL $02D636       ; Evaluate submission before movement.
07:D0A8   8   8   LDA $0E
07:D0AA   8   8   BNE $07:D0B0      ; Visible bodies proceed.
07:D0AC   8   8   LDA $3C
07:D0AE   8   8   BEQ $07:D0D9      ; Hidden bodies continue only with an outstanding shell.
07:D0B0   8   8   JSL $04B94A       ; Advance script before reading flags.
07:D0B4   8   8   LDX $02
07:D0B6   8   8   JSR ($D0E7,X)     ; Dispatch +$02.
07:D0B9   8   8   JSL $04CB31       ; Player contact precedes shell damage.
07:D0BD   8   8   LDA $39
07:D0BF   8   8   BEQ $07:D0CC      ; Zero skips owner damage.
07:D0C1   8   8   LDA $27
07:D0C3   8   8   SEC
07:D0C4   8   8   SBC #$03          ; Subtract three every visit while +$39 is nonzero.
07:D0C6   8   8   STA $27
07:D0C8   8   8   BEQ $07:D0E0      ; Zero and negative results schedule defeat before weapons.
07:D0CA   8   8   BMI $07:D0E0
07:D0CC   8   8   JSL $04CB74       ; Check weapons with updated HP.
07:D0D0   8   8   BMI $07:D0E0      ; A negative result requests defeat.
07:D0D2   8   8   BEQ $07:D0D8
07:D0D4   8   8   LDA #$0E
07:D0D6   8   8   TRB $11           ; Clear bits 1 through 3 on a surviving nonzero result.
07:D0D8   8   8   RTS
```

### 07:D0D9

Schedule quiet offscreen removal.

```asm
; Source    M   X   Instruction       Interpretation
07:D0D9   8   8   LDA #$04
07:D0DB   8   8   STA $01           ; Set routine four.
07:D0DD   8   8   STA $02           ; A nonzero action suppresses breakup.
07:D0DF   8   8   RTS
```

### 07:D0E0

Schedule defeat.

```asm
; Source    M   X   Instruction       Interpretation
07:D0E0   8   8   LDA #$04
07:D0E2   8   8   STA $01           ; Set routine four.
07:D0E4   8   8   STZ $02           ; A zero action enables breakup.
07:D0E6   8   8   RTS
```

### 07:D0F1

Separate defeat from quiet removal.

```asm
; Source    M   X   Instruction       Interpretation
07:D0F1   8   8   REP #$20
07:D0F3  16   8   STZ $3E           ; Clear the word at +$3E.
07:D0F5  16   8   SEP #$20
07:D0F7   8   8   LDA $02
07:D0F9   8   8   BNE $07:D127      ; Skip pieces, explosion and drop on a nonzero action.
07:D0FB   8   8   LDA #$02
07:D0FD   8   8   STA $0000
07:D100   8   8   LDA #$2B
07:D102   8   8   STA $0001
07:D105   8   8   LDA #$0D
07:D107   8   8   JSL $02D9C0       ; First of four requests with selectors $0D through $10.
07:D10B   8   8   LDA #$0E
07:D10D   8   8   JSL $02D9C0
07:D111   8   8   LDA #$0F
07:D113   8   8   JSL $02D9C0
07:D117   8   8   LDA #$10
07:D119   8   8   JSL $02D9C0
07:D11D   8   8   JSL $04D6E0       ; Request explosion.
07:D121   8   8   LDA #$00
07:D123   8   8   JSL $04D5E5       ; Drop argument zero.
07:D127   8   8   JSL $02D917       ; Both paths release the body.
07:D12B   8   8   RTS
```

### 07:D12C

Dispatch ambush substate.

```asm
; Source    M   X   Instruction       Interpretation
07:D12C   8   8   LDX $03
07:D12E   8   8   JSR ($D132,X)     ; Use the even byte at +$03.
07:D131   8   8   RTS
```

### 07:D136

Rearm the tank inside the half-open interval.

```asm
; Source    M   X   Instruction       Interpretation
07:D136   8   8   LDY #$10
07:D138   8   8   JSL $02DA99       ; Compare unsigned player X minus tank X plus 16 to 32.
07:D13C   8   8   BCS $07:D163      ; Carry rejects offsets outside -16 through +15.
07:D13E   8   8   LDA $3A
07:D140   8   8   STA $28           ; Restore receiver 4 and reenable weapon scanning.
07:D142   8   8   STZ $30
07:D144   8   8   LDA $3B
07:D146   8   8   STA $26           ; Restore contact damage.
07:D148   8   8   LDA #$06
07:D14A   8   8   STA $12
07:D14C   8   8   LDA #$02
07:D14E   8   8   STA $03           ; Enter moving substate.
07:D150   8   8   REP #$20
07:D152  16   8   LDA #$0020
07:D155  16   8   STA $1C           ; Positive $0020 is upward in the native integrator.
07:D157  16   8   SEP #$20
07:D159   8   8   LDA #$02
07:D15B   8   8   JSL $04B967
07:D15F   8   8   LDA #$50
07:D161   8   8   STA $34           ; Seed 80 visits.
07:D163   8   8   RTS
```

### 07:D164

Move before testing emergence completion.

```asm
; Source    M   X   Instruction       Interpretation
07:D164   8   8   JSL $02D812       ; Integrate even on the last visit.
07:D168   8   8   JSR $D3E8         ; Test the dust clock.
07:D16B   8   8   DEC $34
07:D16D   8   8   BNE $07:D19A      ; Wait for zero.
07:D16F   8   8   INC $34           ; Pin to one for later end-marker checks.
07:D171   8   8   LDA $0F
07:D173   8   8   BPL $07:D19A      ; Nonnegative flags defer completion.
07:D175   8   8   LDA $35
07:D177   8   8   BEQ $07:D192      ; First marker takes an auxiliary selector.
07:D179   8   8   REP #$20
07:D17B  16   8   STZ $1C           ; Later marker clears Y speed.
07:D17D  16   8   SEP #$20
07:D17F   8   8   STZ $35
07:D181   8   8   LDA #$02
07:D183   8   8   STA $02           ; Enter wait and reset substate.
07:D185   8   8   STZ $03
07:D187   8   8   LDA #$3C
07:D189   8   8   STA $34           ; Set 60 visits.
07:D18B   8   8   LDA #$01
07:D18D   8   8   JSL $04B967
07:D191   8   8   RTS
```

### 07:D192

Latch first emergence marker.

```asm
; Source    M   X   Instruction       Interpretation
07:D192   8   8   LDA #$19
07:D194   8   8   JSL $04B967       ; Request selector $19.
07:D198   8   8   INC $35           ; Set latch for the next marker.
07:D19A   8   8   RTS
```

### 07:D19B

Wait before selecting patrol velocity.

```asm
; Source    M   X   Instruction       Interpretation
07:D19B   8   8   DEC $34
07:D19D   8   8   BNE $07:D1C3      ; Return until expiry.
07:D19F   8   8   LDA #$04
07:D1A1   8   8   STA $02           ; Set action four.
07:D1A3   8   8   LDA #$00
07:D1A5   8   8   JSL $04B967
07:D1A9   8   8   JSL $02E13F       ; Face the player.
07:D1AD   8   8   LDA $11
07:D1AF   8   8   STA $10
07:D1B1   8   8   BIT #$40
07:D1B3   8   8   REP #$20
07:D1B5  16   8   BEQ $07:D1BC      ; Bit 6 clear selects the negative word.
07:D1B7  16   8   LDA #$0080        ; Right speed is 128 subpixels.
07:D1BA  16   8   BRA $07:D1BF
```

### 07:D1BC

Store patrol speed.

```asm
; Source    M   X   Instruction       Interpretation
07:D1BC  16   8   LDA #$FF80        ; Left speed is -128.
07:D1BF  16   8   STA $1A           ; Both paths store a word before restoring byte mode.
07:D1C1  16   8   SEP #$20
07:D1C3   8   8   RTS
```

### 07:D1C4

Patrol integrates before testing the edge.

```asm
; Source    M   X   Instruction       Interpretation
07:D1C4   8   8   JSL $02D7F3       ; Move by the word at +$1A.
07:D1C8   8   8   LDY #$00
07:D1CA   8   8   JSR $D3AB         ; Probe the new X.
07:D1CD   8   8   BNE $07:D1D5      ; Blocked turns immediately.
07:D1CF   8   8   JSR $D3C7         ; Test shell count and distance.
07:D1D2   8   8   BNE $07:D1EA      ; Nonzero admits a volley.
07:D1D4   8   8   RTS
```

### 07:D1D5

Reverse after a failed patrol probe.

```asm
; Source    M   X   Instruction       Interpretation
07:D1D5   8   8   LDA $11
07:D1D7   8   8   EOR #$40
07:D1D9   8   8   STA $11           ; Flip bit 6 and cache at +$10.
07:D1DB   8   8   STA $10
07:D1DD   8   8   REP #$20
07:D1DF  16   8   LDA $1A
07:D1E1  16   8   EOR #$FFFF
07:D1E4  16   8   INC A
07:D1E5  16   8   STA $1A           ; Complement plus increment negates speed exactly.
07:D1E7  16   8   SEP #$20
07:D1E9   8   8   RTS
```

### 07:D1EA

Prepare a new volley.

```asm
; Source    M   X   Instruction       Interpretation
07:D1EA   8   8   LDA #$03
07:D1EC   8   8   STA $36           ; Reset three rounds.
07:D1EE   8   8   STZ $35
07:D1F0   8   8   LDA #$06
07:D1F2   8   8   STA $02           ; Action six with substate zero.
07:D1F4   8   8   STZ $03
07:D1F6   8   8   JSL $02E13F       ; Reevaluate facing.
07:D1FA   8   8   LDA $11
07:D1FC   8   8   STA $10
07:D1FE   8   8   RTS
```

### 07:D1FF

Dispatch volley substate.

```asm
; Source    M   X   Instruction       Interpretation
07:D1FF   8   8   LDX $03
07:D201   8   8   JSR ($D205,X)     ; Use even offsets 0, 2 and 4.
07:D204   8   8   RTS
```

### 07:D20B

Advance only on an end marker.

```asm
; Source    M   X   Instruction       Interpretation
07:D20B   8   8   LDA $0F
07:D20D   8   8   BPL $07:D247      ; Nonnegative flags wait.
07:D20F   8   8   LDA $35
07:D211   8   8   BEQ $07:D22E      ; First admission raises the launcher.
07:D213   8   8   DEC $34
07:D215   8   8   BNE $07:D247      ; Wait for reload expiry.
07:D217   8   8   LDA $36
07:D219   8   8   BEQ $07:D23B      ; No rounds selects lowering.
07:D21B   8   8   JSL $02E13F       ; Reevaluate facing for each shot.
07:D21F   8   8   LDA $11
07:D221   8   8   STA $10
07:D223   8   8   LDA #$04
07:D225   8   8   JSL $04B967       ; Start firing script.
07:D229   8   8   LDA #$02
07:D22B   8   8   STA $03           ; Set substate two.
07:D22D   8   8   RTS
```

### 07:D22E

Raise the launcher.

```asm
; Source    M   X   Instruction       Interpretation
07:D22E   8   8   LDA #$02
07:D230   8   8   JSL $04B967       ; Request selector two.
07:D234   8   8   LDA #$01
07:D236   8   8   STA $34           ; Seed one eligible visit.
07:D238   8   8   INC $35           ; Mark the raising request.
07:D23A   8   8   RTS
```

### 07:D23B

Lower after final reload.

```asm
; Source    M   X   Instruction       Interpretation
07:D23B   8   8   LDA #$05
07:D23D   8   8   JSL $04B967       ; Request selector five.
07:D241   8   8   STZ $35
07:D243   8   8   LDA #$04
07:D245   8   8   STA $03           ; Select substate four.
07:D247   8   8   RTS
```

### 07:D248

Separate launch and recoil markers.

```asm
; Source    M   X   Instruction       Interpretation
07:D248   8   8   LDA $0F
07:D24A   8   8   BPL $07:D25A      ; Nonnegative flags go directly to comparison.
07:D24C   8   8   DEC $36           ; A negative marker consumes the round even if allocation failed earlier.
07:D24E   8   8   LDA #$03
07:D250   8   8   JSL $04B967
07:D254   8   8   LDA #$30
07:D256   8   8   STA $34           ; Set a 48-visit reload.
07:D258   8   8   STZ $03           ; Clear substate with A still $30.
07:D25A   8   8   CMP #$01
07:D25C   8   8   BNE $07:D261      ; Only exactly one launches.
07:D25E   8   8   JSR $D2C8         ; Try the pool once.
07:D261   8   8   RTS
```

### 07:D262

Choose charge speed at the lowering end marker.

```asm
; Source    M   X   Instruction       Interpretation
07:D262   8   8   LDA $0F
07:D264   8   8   BPL $07:D28A      ; Nonnegative keeps waiting.
07:D266   8   8   LDA $11
07:D268   8   8   BIT #$40
07:D26A   8   8   REP #$20
07:D26C  16   8   BEQ $07:D273      ; Clear facing bit selects the negative word.
07:D26E  16   8   LDA #$0200        ; Rightward motion is two pixels per integration.
07:D271  16   8   BRA $07:D276
```

### 07:D273

Arm delayed charge with nonzero velocity.

```asm
; Source    M   X   Instruction       Interpretation
07:D273  16   8   LDA #$FE00        ; Left speed is -512 subpixels.
07:D276  16   8   STA $1A           ; Both directions install velocity immediately.
07:D278  16   8   STZ $3E
07:D27A  16   8   SEP #$20
07:D27C   8   8   LDA #$46
07:D27E   8   8   STA $34           ; Set timer $46, decimal 70.
07:D280   8   8   LDA #$06
07:D282   8   8   JSL $04B967
07:D286   8   8   LDA #$08
07:D288   8   8   STA $02           ; Select action eight without moving.
07:D28A   8   8   RTS
```

### 07:D28B

Delay probing and motion together.

```asm
; Source    M   X   Instruction       Interpretation
07:D28B   8   8   DEC $34           ; Decrement each visit.
07:D28D   8   8   BNE $07:D2A4      ; Nonzero jumps to $D2A4. Visits 1 through 69 bypass both $D293 and $D298.
07:D28F   8   8   INC $34           ; Restore one on expiry to repeat the test next visit.
07:D291   8   8   LDY #$01
07:D293   8   8   JSR $D3AB         ; Sample leading tread before motion.
07:D296   8   8   BNE $07:D2B1      ; Obstruction turns without moving.
07:D298   8   8   JSL $02D7F3       ; Only a successful probe integrates.
07:D29C   8   8   LDA #$80
07:D29E   8   8   STA $2C           ; Set contact byte $80.
07:D2A0   8   8   JSL $04DD5A       ; Run player overlap service on the movement path only.
07:D2A4   8   8   LDA $09CC         ; Waiting and moving both sample the global clock.
07:D2A7   8   8   AND #$0F
07:D2A9   8   8   BNE $07:D2B0      ; Low nibble zero admits dust.
07:D2AB   8   8   LDA #$00
07:D2AD   8   8   JSR $D312         ; Selector zero uses a trailing offset.
07:D2B0   8   8   RTS
```

### 07:D2B1

Leave charge on obstruction.

```asm
; Source    M   X   Instruction       Interpretation
07:D2B1   8   8   LDA $11
07:D2B3   8   8   EOR #$40
07:D2B5   8   8   STA $11           ; Reverse facing and cache it.
07:D2B7   8   8   STA $10
07:D2B9   8   8   LDA #$02
07:D2BB   8   8   STA $02           ; Return to wait without explicitly clearing velocity.
07:D2BD   8   8   LDA #$01
07:D2BF   8   8   JSL $04B967
07:D2C3   8   8   LDA #$3C
07:D2C5   8   8   STA $34           ; Arm 60 visits.
07:D2C7   8   8   RTS
```

### 07:D379

Sample leading clearance.

```asm
; Source    M   X   Instruction       Interpretation
07:D379   8   8   LDA #$05
07:D37B   8   8   STA $2A           ; Vertical offset +5.
07:D37D   8   8   LDA #$EC
07:D37F   8   8   STA $29
07:D381   8   8   REP #$20
07:D383  16   8   LDA $1A
07:D385  16   8   SEP #$20
07:D387   8   8   BMI $07:D38D      ; Negative speed keeps -20. Otherwise use +20.
07:D389   8   8   LDA #$14
07:D38B   8   8   STA $29
07:D38D   8   8   JSL $04BE4F       ; Read the map attribute.
07:D391   8   8   RTS
```

### 07:D392

Sample support.

```asm
; Source    M   X   Instruction       Interpretation
07:D392   8   8   LDA #$13
07:D394   8   8   STA $2A           ; Vertical offset +19.
07:D396   8   8   LDA #$EC
07:D398   8   8   STA $29
07:D39A   8   8   REP #$20
07:D39C  16   8   LDA $1A
07:D39E  16   8   SEP #$20
07:D3A0   8   8   BMI $07:D3A6      ; Negative speed keeps the left offset.
07:D3A2   8   8   LDA #$14
07:D3A4   8   8   STA $29
07:D3A6   8   8   JSL $04BE4F       ; Read the support attribute.
07:D3AA   8   8   RTS
```

### 07:D3AB

Reduce both materials to a pass decision.

```asm
; Source    M   X   Instruction       Interpretation
07:D3AB   8   8   JSR $D379
07:D3AE   8   8   AND #$7F
07:D3B0   8   8   BNE $07:D3C4      ; Nonzero masked clearance blocks.
07:D3B2   8   8   JSR $D392
07:D3B5   8   8   AND #$7F
07:D3B7   8   8   BEQ $07:D3C4      ; Reject zero support.
07:D3B9   8   8   CMP #$02
07:D3BB   8   8   BEQ $07:D3C4      ; Reject material two.
07:D3BD   8   8   CMP #$01
07:D3BF   8   8   BEQ $07:D3C4      ; Reject material one.
07:D3C1   8   8   LDA #$00          ; Accept other support values.
07:D3C3   8   8   RTS
```

### 07:D3C4

Signal obstruction.

```asm
; Source    M   X   Instruction       Interpretation
07:D3C4   8   8   LDA #$01          ; Return one.
07:D3C6   8   8   RTS
```

### 07:D3C7

Gate volleys on shell count and X distance.

```asm
; Source    M   X   Instruction       Interpretation
07:D3C7   8   8   LDA $3C
07:D3C9   8   8   CMP #$02
07:D3CB   8   8   BPL $07:D3E2      ; BPL after subtracting two rejects two or more in the normal pool range.
07:D3CD   8   8   REP #$20
07:D3CF  16   8   LDA $05
07:D3D1  16   8   SEC
07:D3D2  16   8   SBC $09DD         ; Subtract integer player X.
07:D3D5  16   8   BPL $07:D3DB      ; Negate a negative result in word mode.
07:D3D7  16   8   EOR #$FFFF
07:D3DA  16   8   INC A
07:D3DB  16   8   CMP #$0040
07:D3DE  16   8   SEP #$20
07:D3E0   8   8   BMI $07:D3E5      ; Test sign after comparing to 64. Equality fails.
07:D3E2   8   8   LDA #$00          ; Reject with zero.
07:D3E4   8   8   RTS
```

### 07:D3E5

Permit a volley.

```asm
; Source    M   X   Instruction       Interpretation
07:D3E5   8   8   LDA #$02          ; Return two with Z clear.
07:D3E7   8   8   RTS
```

### 07:D2C8

Allocate one shell without replacing its fractions.

```asm
; Source    M   X   Instruction       Interpretation
07:D2C8   8   8   REP #$10
07:D2CA   8  16   JSL $02D8DE       ; Scan the eight projectile headers.
07:D2CE   8  16   BNE $07:D30F      ; Failure jumps to width restoration, with M8/X16 instead of the successful M16/X16.
07:D2D0   8  16   INC $0000,X       ; Claim the slot.
07:D2D3   8  16   LDA #$0D
07:D2D5   8  16   STA $000A,X       ; Set type $0D.
07:D2D8   8  16   LDA $18
07:D2DA   8  16   STA $0018,X
07:D2DD   8  16   LDA $16
07:D2DF   8  16   STA $0016,X
07:D2E2   8  16   LDA $36
07:D2E4   8  16   STA $000B,X       ; Pass remaining rounds as a one-based launch index.
07:D2E7   8  16   LDY #$0000
07:D2EA   8  16   LDA $11
07:D2EC   8  16   STA $0011,X       ; Copy attributes.
07:D2EF   8  16   BIT #$40
07:D2F1   8  16   BEQ $07:D2F7      ; Facing bit clear keeps Y zero, otherwise increment four times.
07:D2F3   8  16   INY
07:D2F4   8  16   INY
07:D2F5   8  16   INY
07:D2F6   8  16   INY
07:D2F7   8  16   REP #$20
07:D2F9  16  16   LDA $05
07:D2FB  16  16   CLC
07:D2FC  16  16   ADC $C10B,Y       ; X offsets +3 and -4.
07:D2FF  16  16   STA $0005,X
07:D302  16  16   LDA $08
07:D304  16  16   CLC
07:D305  16  16   ADC $C10D,Y       ; Both Y offsets are -33.
07:D308  16  16   STA $0008,X
07:D30B  16  16   TDC
07:D30C  16  16   STA $003E,X       ; Save the full owner direct page at child +$3E.
07:D30F  16  16   SEP #$30          ; Normalize widths on success and failure.
```

### 07:D311

Return from allocation.

```asm
; Source    M   X   Instruction       Interpretation
07:D311   8   8   RTS               ; Both outcomes reach the launch handler in byte mode.
```

### 02:D8DE

Find the first zero header word.

```asm
; Source    M   X   Instruction       Interpretation
02:D8DE   8  16   REP #$30
02:D8E0  16  16   LDX #$1318
02:D8E3  16  16   LDA $0000,X       ; Check two bytes per candidate.
02:D8E6  16  16   BEQ $02:D8F8      ; A zero word is available.
02:D8E8  16  16   TXA
02:D8E9  16  16   CLC
02:D8EA  16  16   ADC #$0040        ; Step $40 bytes.
02:D8ED  16  16   TAX
02:D8EE  16  16   CPX #$1518
02:D8F1  16  16   BCC $02:D8E3      ; Stop at the exclusive limit.
02:D8F3  16  16   SEP #$20
02:D8F5   8  16   LDA #$01          ; Return nonzero when full.
02:D8F7   8  16   RTL
```

### 02:D8F8

Report a free projectile slot.

```asm
; Source    M   X   Instruction       Interpretation
02:D8F8  16  16   SEP #$20
02:D8FA   8  16   LDA #$03
02:D8FC   8  16   STA $0028,X       ; Seed receiver three before the shell overrides it.
02:D8FF   8  16   SEP #$22          ; SEP sets Z explicitly while retaining the wide X pointer.
02:D901   8  16   RTL
```

### 04:F8DE

Dispatch shell routine.

```asm
; Source    M   X   Instruction       Interpretation
04:F8DE   8   8   LDX $01
04:F8E0   8   8   JSR ($F8E4,X)     ; Six program-bank words use an even byte offset.
04:F8E3   8   8   RTL
```

### 04:F8F0

Initialize the shell without integrating.

```asm
; Source    M   X   Instruction       Interpretation
04:F8F0   8   8   SEP #$20
04:F8F2   8   8   REP #$10
04:F8F4   8  16   LDX $3E           ; Read the owner word with wide indexes.
04:F8F6   8  16   INC $003C,X       ; Increment a single byte in the owner, only on shell initialization.
04:F8F9   8  16   SEP #$10
04:F8FB   8   8   LDA #$04
04:F8FD   8   8   STA $12
04:F8FF   8   8   LDA #$07
04:F901   8   8   STA $28           ; Select receiver seven.
04:F903   8   8   LDA #$02
04:F905   8   8   STA $01           ; Routine two, flight substate zero.
04:F907   8   8   STZ $03
04:F909   8   8   STZ $30
04:F90B   8   8   STZ $2F
04:F90D   8   8   LDA $11
04:F90F   8   8   STA $10
04:F911   8   8   LDA #$02
04:F913   8   8   STA $26           ; Contact damage two.
04:F915   8   8   LDA #$04
04:F917   8   8   STA $27           ; Four HP.
04:F919   8   8   LDA #$40
04:F91B   8   8   STA $1E           ; Downward acceleration $40 subpixels per tick squared.
04:F91D   8   8   STZ $1F
04:F91F   8   8   STZ $35
04:F921   8   8   STZ $39           ; Clear activation.
04:F923   8   8   LDA #$FF
04:F925   8   8   STA $3A           ; Set the unstarted countdown sentinel.
04:F927   8   8   LDA #$01
04:F929   8   8   STA $2F           ; Set the flight flag.
04:F92B   8   8   LDA $0B
04:F92D   8   8   DEC A
04:F92E   8   8   ASL A             ; Twice the one-based launch index minus two.
04:F92F   8   8   TAY
04:F930   8   8   LDA $11
04:F932   8   8   BIT #$40
04:F934   8   8   REP #$20
04:F936  16   8   BNE $04:F940      ; Facing bit set takes the stored speed.
04:F938  16   8   LDA $D28F,Y
04:F93B  16   8   EOR #$FFFF        ; Left is the bitwise complement without adding one.
04:F93E  16   8   BRA $04:F943
```

### 04:F940

Install launch speeds and flight record.

```asm
; Source    M   X   Instruction       Interpretation
04:F940  16   8   LDA $D28F,Y       ; Positive speeds for indices 1, 2, 3 are 512, 592, 672 subpixels.
04:F943  16   8   STA $1A           ; Store the signed word from either branch.
04:F945  16   8   LDA #$0500
04:F948  16   8   STA $1C           ; Upward velocity five pixels.
04:F94A  16   8   LDA #$D25D
04:F94D  16   8   STA $20           ; First paired contact record.
04:F94F  16   8   SEP #$20
04:F951   8   8   LDA #$07
04:F953   8   8   JSL $04B967       ; Load selector seven and return.
04:F957   8   8   RTS
```

### 04:F958

Handle a temporary shell reaction.

```asm
; Source    M   X   Instruction       Interpretation
04:F958   8   8   LDA $33
04:F95A   8   8   BMI $04:F960      ; Negative byte skips the countdown.
04:F95C   8   8   DEC $30
04:F95E   8   8   BNE $04:F99C      ; Nonzero resumes active processing.
04:F960   8   8   JSL $02DB3F       ; Otherwise call the shared helper.
04:F964   8   8   RTS
```

### 04:F965

Resume the active shell.

```asm
; Source    M   X   Instruction       Interpretation
04:F965   8   8   LDA #$02
04:F967   8   8   STA $01           ; Set two and continue.
04:F969   8   8   BRA $04:F99C
```

### 04:F96B

Handle linked reaction.

```asm
; Source    M   X   Instruction       Interpretation
04:F96B   8   8   JSL $02DDF6       ; Same entry as the body. The shell receiver row differs.
04:F96F   8   8   RTS
```

### 04:F970

Release the owner count before checking for debris.

```asm
; Source    M   X   Instruction       Interpretation
04:F970   8   8   REP #$10
04:F972   8  16   LDX $3E           ; Read the owner word.
04:F974   8  16   DEC $003C,X       ; Decrement its byte count before the quiet-removal test.
04:F977   8  16   SEP #$10
04:F979   8   8   LDA $02
04:F97B   8   8   BNE $04:F997      ; Nonzero skips pieces and explosion.
04:F97D   8   8   LDA #$02
04:F97F   8   8   STA $0000
04:F982   8   8   LDA #$2D
04:F984   8   8   STA $0001
04:F987   8   8   LDA #$0B
04:F989   8   8   JSL $02D9C0       ; First of two fragment requests.
04:F98D   8   8   LDA #$0C
04:F98F   8   8   JSL $02D9C0
04:F993   8   8   JSL $04D6E0       ; Request explosion.
04:F997   8   8   JSL $02D933       ; Release the projectile slot.
04:F99B   8   8   RTS
```

### 04:F99C

Gate the shell by owner and visibility before the substate.

```asm
; Source    M   X   Instruction       Interpretation
04:F99C   8   8   REP #$10
04:F99E   8  16   LDX $3E
04:F9A0   8  16   LDA $0001,X       ; Read the owner routine directly.
04:F9A3   8  16   SEP #$10
04:F9A5   8   8   CMP #$04
04:F9A7   8   8   BEQ $04:F9F7      ; Routine four selects destructive exit before motion.
04:F9A9   8   8   LDA $10
04:F9AB   8   8   TSB $11           ; Reinstate cached attribute bits.
04:F9AD   8   8   JSL $02D7C2       ; Accelerate and integrate before testing the draw window.
04:F9B1   8   8   JSL $02D636
04:F9B5   8   8   LDA $0E
04:F9B7   8   8   BEQ $04:F9F1      ; Culled selects quiet exit before terrain.
04:F9B9   8   8   LDX $03
04:F9BB   8   8   JSR ($F9FE,X)     ; Substate dispatch precedes weapon checks.
04:F9BE   8   8   JSL $04CB74       ; The weapon scan still runs after a substate returns.
04:F9C2   8   8   BEQ $04:F9DD      ; No hit goes straight to player contact.
04:F9C4   8   8   BMI $04:F9F7      ; Lethal response schedules breakup.
04:F9C6   8   8   LDA $1F2F
04:F9C9   8   8   CMP #$1B
04:F9CB   8   8   BEQ $04:F9E6      ; Columns $1B, $09, $0F and $12 check planting.
04:F9CD   8   8   CMP #$09
04:F9CF   8   8   BEQ $04:F9E6
04:F9D1   8   8   CMP #$0F
04:F9D3   8   8   BEQ $04:F9E6
04:F9D5   8   8   CMP #$12
04:F9D7   8   8   BEQ $04:F9E6
04:F9D9   8   8   LDA #$0E
04:F9DB   8   8   TRB $11           ; Other surviving responses clear bits 1 through 3.
04:F9DD   8   8   JSL $04CB31       ; Test player contact.
04:F9E1   8   8   JSL $04B94A       ; Advance script.
04:F9E5   8   8   RTS
```

### 04:F9E6

Admit activation only after the planted state is selected.

```asm
; Source    M   X   Instruction       Interpretation
04:F9E6   8   8   LDA $03
04:F9E8   8   8   CMP #$04
04:F9EA   8   8   BNE $04:F9DD      ; Any state other than four rejoins player contact.
04:F9EC   8   8   LDA #$02
04:F9EE   8   8   STA $03           ; Set substate two and skip contact and script advancement this visit.
04:F9F0   8   8   RTS
```

### 04:F9F1

Request quiet exit.

```asm
; Source    M   X   Instruction       Interpretation
04:F9F1   8   8   LDA #$01
04:F9F3   8   8   STA $02           ; Store one at +$02 before the shared removal request.
04:F9F5   8   8   BRA $04:F9F9
```

### 04:F9F7

Request destructive exit.

```asm
; Source    M   X   Instruction       Interpretation
04:F9F7   8   8   STZ $02           ; Clear the quiet marker.
04:F9F9   8   8   LDA #$04
04:F9FB   8   8   STA $01           ; Set routine four for the next dispatch.
04:F9FD   8   8   RTS
```

### 04:FA06

Resolve terrain on the moved position.

```asm
; Source    M   X   Instruction       Interpretation
04:FA06   8   8   JSL $04C0F7       ; Probe both axes.
04:FA0A   8   8   LDA $2B
04:FA0C   8   8   BEQ $04:FA19      ; No flags goes to orientation.
04:FA0E   8   8   BIT #$04
04:FA10   8   8   BNE $04:FA25      ; Floor bit two takes priority at a corner.
04:FA12   8   8   LDA #$04
04:FA14   8   8   STA $01           ; Other contact schedules destructive release.
04:FA16   8   8   STZ $02
04:FA18   8   8   RTS
```

### 04:FA19

Retain the launch pose at high upward velocity.

```asm
; Source    M   X   Instruction       Interpretation
04:FA19   8   8   REP #$20
04:FA1B  16   8   LDA $1C
04:FA1D  16   8   CMP #$0180
04:FA20  16   8   BMI $04:FA46      ; A signed difference below $0180 enters the lower speed checks.
04:FA22  16   8   SEP #$20
04:FA24   8   8   RTS
```

### 04:FA25

Plant at the corrected integer coordinates.

```asm
; Source    M   X   Instruction       Interpretation
04:FA25   8   8   REP #$20
04:FA27  16   8   STZ $1C           ; Zero both velocity words.
04:FA29  16   8   STZ $1A
04:FA2B  16   8   CLC
04:FA2C  16   8   LDA $08
04:FA2E  16   8   ADC #$0008
04:FA31  16   8   STA $08           ; Lower the integer Y by eight pixels on screen without clearing its fraction.
04:FA33  16   8   LDA #$D27B
04:FA36  16   8   STA $20           ; Install the landing record.
04:FA38  16   8   SEP #$20
04:FA3A   8   8   STZ $1E           ; Remove gravity.
04:FA3C   8   8   STZ $2F           ; Clear the flight gate.
04:FA3E   8   8   LDA #$04
04:FA40   8   8   STA $03           ; Enter planted substate four.
04:FA42   8   8   LDA #$11
04:FA44   8   8   BRA $04:FA88      ; Start selector $11.
```

### 04:FA46

Classify apex and downward flight.

```asm
; Source    M   X   Instruction       Interpretation
04:FA46  16   8   CMP #$FE80
04:FA49  16   8   BPL $04:FA7C      ; Values from -384 through +383 use the horizontal record.
04:FA4B  16   8   CMP #$FB00
04:FA4E  16   8   BMI $04:FA6E      ; Below -1280 switches to vertical flight.
04:FA50  16   8   SEP #$20
04:FA52   8   8   LDA $35
04:FA54   8   8   BNE $04:FA60      ; Flip at most once in the intermediate band.
04:FA56   8   8   LDA $11
04:FA58   8   8   EOR #$40
04:FA5A   8   8   STA $11
04:FA5C   8   8   STA $10           ; Save flipped attributes.
04:FA5E   8   8   INC $35
04:FA60   8   8   SEP #$20
04:FA62   8   8   LDA #$5D
04:FA64   8   8   STA $20           ; Select the initial record again.
04:FA66   8   8   LDA #$D2
04:FA68   8   8   STA $21
04:FA6A   8   8   LDA #$07
04:FA6C   8   8   BRA $04:FA88
```

### 04:FA6E

Select steep descent.

```asm
; Source    M   X   Instruction       Interpretation
04:FA6E  16   8   SEP #$20
04:FA70   8   8   LDA #$67
04:FA72   8   8   STA $20           ; Install $D267 before selector nine.
04:FA74   8   8   LDA #$D2
04:FA76   8   8   STA $21
04:FA78   8   8   LDA #$09
04:FA7A   8   8   BRA $04:FA88
```

### 04:FA7C

Select horizontal flight and join script loading.

```asm
; Source    M   X   Instruction       Interpretation
04:FA7C  16   8   SEP #$20
04:FA7E   8   8   LDA #$85
04:FA80   8   8   STA $20           ; Install $D285.
04:FA82   8   8   LDA #$D2
04:FA84   8   8   STA $21
04:FA86   8   8   LDA #$08
04:FA88   8   8   JSL $04B967       ; Other pose branches also join this call in byte mode.
04:FA8C   8   8   RTS
```

### 04:FA8D

Latch an activated shell.

```asm
; Source    M   X   Instruction       Interpretation
04:FA8D   8   8   LDA $39
04:FA8F   8   8   ORA #$01
04:FA91   8   8   STA $39           ; Set bit zero of the payload copied back to the tank.
04:FA93   8   8   LDA #$71
04:FA95   8   8   STA $20           ; Install $D271.
04:FA97   8   8   LDA #$D2
04:FA99   8   8   STA $21
04:FA9B   8   8   LDA #$0A
04:FA9D   8   8   JSL $04B967       ; Select the active script.
04:FAA1   8   8   LDA #$04
04:FAA3   8   8   STA $03           ; Return to planted state for the next visit.
04:FAA5   8   8   RTS
```

### 04:FAA6

Run the countdown only after the final round.

```asm
; Source    M   X   Instruction       Interpretation
04:FAA6   8   8   SEP #$20
04:FAA8   8   8   REP #$10
04:FAAA   8  16   LDX $3E
04:FAAC   8  16   LDA $0036,X       ; Read remaining rounds in the owner.
04:FAAF   8  16   SEP #$10
04:FAB1   8   8   BNE $04:FACA      ; Nonzero skips countdown but still tests return distance.
04:FAB3   8   8   LDA $3A
04:FAB5   8   8   CMP #$FF
04:FAB7   8   8   BNE $04:FABD      ; A running timer skips initialization.
04:FAB9   8   8   LDA #$7F
04:FABB   8   8   STA $3A           ; Load 127.
04:FABD   8   8   DEC $3A           ; Decrement on that same visit, yielding 126.
04:FABF   8   8   BNE $04:FACA      ; A remaining count still permits owner contact.
04:FAC1   8   8   LDA #$06
04:FAC3   8   8   STA $03           ; Move to expiry on zero.
04:FAC5   8   8   LDA #$10
04:FAC7   8   8   STA $3A           ; Arm 16 visits and skip the proximity test this time.
04:FAC9   8   8   RTS
```

### 04:FACA

Require both integer coordinate distances below 16.

```asm
; Source    M   X   Instruction       Interpretation
04:FACA   8   8   REP #$30
04:FACC  16  16   LDA #$D267
04:FACF  16  16   STA $20           ; Install $D267 even when stationary.
04:FAD1  16  16   LDX $3E
04:FAD3  16  16   LDA $0005,X
04:FAD6  16  16   SEC
04:FAD7  16  16   SBC $05           ; Subtract shell X from owner X.
04:FAD9  16  16   BPL $04:FADF      ; Negate negative differences.
04:FADB  16  16   EOR #$FFFF
04:FADE  16  16   INC A
04:FADF  16  16   AND #$FFF0
04:FAE2  16  16   BNE $04:FAF5      ; Any absolute X at least 16 rejects.
04:FAE4  16  16   LDA $0008,X
04:FAE7  16  16   SEC
04:FAE8  16  16   SBC $08           ; Repeat for integer Y.
04:FAEA  16  16   BPL $04:FAF0
04:FAEC  16  16   EOR #$FFFF
04:FAEF  16  16   INC A
04:FAF0  16  16   AND #$FFF0
04:FAF3  16  16   BEQ $04:FAF8      ; Zero after masking out the low nibble accepts.
04:FAF5  16  16   SEP #$30          ; Restore widths on rejection.
04:FAF7   8   8   RTS
```

### 04:FAF8

Transfer the activation byte back to the tank.

```asm
; Source    M   X   Instruction       Interpretation
04:FAF8  16  16   REP #$10
04:FAFA  16  16   SEP #$20          ; Narrow A while retaining the owner word index.
04:FAFC   8  16   LDX $3E
04:FAFE   8  16   LDA $39
04:FB00   8  16   STA $0039,X       ; Copy the entire byte. Zero can stop damage from an earlier activated shell.
04:FB03   8  16   SEP #$10
04:FB05   8   8   LDA #$04
04:FB07   8   8   STA $01           ; Schedule destructive removal.
04:FB09   8   8   STZ $02
04:FB0B   8   8   RTS
```

### 04:FB0C

Expire the shell.

```asm
; Source    M   X   Instruction       Interpretation
04:FB0C   8   8   SEP #$20
04:FB0E   8   8   DEC $3A
04:FB10   8   8   BNE $04:FB19      ; Nonzero checks parity after decrement.
04:FB12   8   8   LDA #$04
04:FB14   8   8   STA $01           ; Zero schedules destructive release before the parity check.
04:FB16   8   8   STZ $02
04:FB18   8   8   RTS
```

### 04:FB19

Mask attributes on alternating expiry visits.

```asm
; Source    M   X   Instruction       Interpretation
04:FB19   8   8   LDA $3A
04:FB1B   8   8   AND #$01
04:FB1D   8   8   BNE $04:FB23      ; Odd values return without changing attributes.
04:FB1F   8   8   LDA #$0E
04:FB21   8   8   TRB $11           ; With an initial 16, values 14, 12, 10, 8, 6, 4 and 2 clear bits 1 through 3. The main routine restores saved bits next visit.
04:FB23   8   8   RTS
```

### 04:CEDC

Resolve receiver $04 and column $08 for a visible hit.

```asm
; Source    M   X   Instruction       Interpretation
04:CEDC   8  16   STZ $33           ; The common scan enters with M8/X16 and X at the player weapon.
04:CEDE   8  16   REP #$20
04:CEE0  16  16   STX $1F30         ; Preserve the player weapon slot.
04:CEE3  16  16   LDA $000A,X
04:CEE6  16  16   AND #$00FF
04:CEE9  16  16   STA $0000         ; Save its masked column.
04:CEEC  16  16   LDA $28
04:CEEE  16  16   AND #$00FF
04:CEF1  16  16   ASL A             ; Double the receiver byte.
04:CEF2  16  16   TAY
04:CEF3  16  16   LDA $E4A5,Y       ; At $06:E4AD the relative word $0104 points from $E4A5 to $E5A9.
04:CEF6  16  16   CLC
04:CEF7  16  16   ADC $0000         ; Add column eight for $06:E5B1.
04:CEFA  16  16   TAY
04:CEFB  16  16   SEP #$20
04:CEFD   8  16   STZ $0005
04:CF00   8  16   LDA $0000
04:CF03   8  16   STA $1F2F         ; Publish the weapon column.
04:CF06   8  16   LDA #$01
04:CF08   8  16   STA $0004
04:CF0B   8  16   LDA #$00
04:CF0D   8  16   XBA               ; Clear the hidden accumulator byte before TAX.
04:CF0E   8  16   LDA $E4A5,Y
04:CF11   8  16   BPL $04:CF22      ; Positive or zero goes to ordinary damage. Here $84 takes the special dispatch.
04:CF13   8  16   STX $0000         ; Save the weapon pointer before X becomes a byte offset.
04:CF16   8  16   AND #$7F          ; Mask bit seven to obtain four.
04:CF18   8  16   TAX
04:CF19   8  16   JSR ($CFE4,X)     ; Offset four selects the word at $04:CFE8.
04:CF1C   8  16   LDX $0000
04:CF1F   8  16   JMP $CFA3         ; Rejoin the shared result path without ordinary HP subtraction.
```

### 04:D00E

Link a bomb and its captive using reciprocal low WRAM addresses.

```asm
; Source    M   X   Instruction       Interpretation
04:D00E   8  16   TXY               ; Retain the special offset in Y.
04:D00F   8  16   LDX $0000         ; Restore X to the player weapon slot.
04:D012   8  16   LDA #$06
04:D014   8  16   STA $0001,X       ; Request weapon routine six.
04:D017   8  16   LDA #$FF
04:D019   8  16   STA $0002,X       ; Write $FF to weapon +$02.
04:D01C   8  16   TYA
04:D01D   8  16   STA $0003,X       ; Write offset four to weapon +$03.
04:D020   8  16   LDA #$0A
04:D022   8  16   STA $01           ; Change the tank to routine $0A.
04:D024   8  16   REP #$20
04:D026  16  16   STA $33           ; Temporary word is immediately replaced.
04:D028  16  16   STX $33           ; Save the complete weapon pointer over tank +$33 and the old +$34 timer.
04:D02A  16  16   TDC
04:D02B  16  16   STA $0038,X       ; Write the tank direct page to weapon +$38.
04:D02E  16  16   SEP #$20
04:D030   8  16   STZ $0004         ; Return a zero result marker.
04:D033   8  16   RTS
```

### 02:DDF6

Enter the shared special-state handler.

```asm
; Source    M   X   Instruction       Interpretation
02:DDF6   8   8   LDA #$00
02:DDF8   8   8   STA $7FCFE0       ; Zero the global mode byte for this entry.
02:DDFC   8   8   BRA $02:DE04      ; Join the common selection test.
```

### 02:DE04

Identify the ordinary bomb route from the player selection.

```asm
; Source    M   X   Instruction       Interpretation
02:DE04   8   8   JSR $DEA7         ; Refresh actor attributes.
02:DE07   8   8   LDA $0A0B
02:DE0A   8   8   CMP #$10
02:DE0C   8   8   BEQ $02:DE3B      ; Selection $10 takes a different path.
02:DE0E   8   8   CMP #$04
02:DE10   8   8   BEQ $02:DE63      ; Selection $04 tests the link. This is a weapon selection, distinct from attack column $08.
```

### 02:DE63

Inspect the link before copying carrier coordinates.

```asm
; Source    M   X   Instruction       Interpretation
02:DE63   8   8   LDA $33
02:DE65   8   8   BEQ $02:DE2F      ; This test uses only the low byte of the weapon pointer. Normal $10D8 + 64*i slots never have a zero low byte.
02:DE67   8   8   REP #$30
02:DE69  16  16   LDX $33           ; Load the full word only after that test.
02:DE6B  16  16   LDA $0000,X
02:DE6E  16  16   AND #$0040
02:DE71  16  16   BNE $02:DE7E      ; Header bit 6 set branches with A still 16-bit.
02:DE73  16  16   SEP #$20          ; Otherwise switch to byte loads.
02:DE75   8  16   LDA #$00
02:DE77   8  16   EOR $000E,X
02:DE7A   8  16   STA $02           ; Save carrier +$0E in tank +$02.
02:DE7C   8  16   BEQ $02:DE9C      ; A zero draw byte schedules removal. A nonzero byte falls through with M8.
```

### 02:DE7E

The width at the common copy depends on carrier bit 6.

```asm
; Source    M   X   Instruction       Interpretation
02:DE7E  16  16   LDA $0005,X       ; Shown for bit 6 set, copying integer words. The M8 alternate flow copies only the low coordinate bytes at the same instruction boundaries.
02:DE81  16  16   STA $05           ; Replace X, leaving the fractional byte untouched.
02:DE83  16  16   LDA $0008,X
02:DE86  16  16   STA $08           ; Replace Y at the corresponding width.
```

### 02:DE88

Normalize the two widths and test removal.

```asm
; Source    M   X   Instruction       Interpretation
02:DE88  16  16   SEP #$30          ; SEP normalizes both arrivals.
02:DE8A   8   8   LDA $7FCFE0
02:DE8E   8   8   BNE $02:DEA0      ; The tank entry set the mode byte to zero.
02:DE90   8   8   JSL $02D636       ; Update draw state.
02:DE94   8   8   JSL $02D58A
02:DE98   8   8   BCC $02:DEA0      ; Carry clear returns.
02:DE9A   8   8   INC $01
02:DE9C   8   8   LDA #$04          ; An absent carrier draw byte also jumps here with M8/X16.
02:DE9E   8   8   STA $01           ; Write routine four.
02:DEA0   8   8   SEP #$10          ; Restore byte indexes.
02:DEA2   8   8   RTL
```

## Sources

- `docs/enemies/native/review/X3-WildTank.md`
- `docs/enemies/native/projectile-source.json`
- `docs/parity/x3-parasitic-bomb/README.md`
- `XSharp.Enemies.X3/Enemies/Functional/WildTank.cs`
- `XSharp.Enemies.X3/Enemies/Functional/WildTankShell.cs`
- `XSharp/Engine/Entities/Weapons/X3ParasiticBombWeapon.cs`
- `XSharp.Tests/X3WildTankReviewTests.cs`
- `XSharp.Tests/X3EnemyVolleySlotTests.cs`

## Open questions

- WildTank.AdvanceAction gates PathBlocked at tick 70 but adds Velocity every charge tick. WildTankReviewVolleyRefacesAndConsumesThreeShotsBeforeCharge expects two pixels on the first visit. Compare visits 1, 69, 70 and 71 on clear terrain and obstruction at 70. The native displacement call is conditional even though signed speed is set. External displacement and interruptions are outside this comparison.
- Shell expiry masks attribute bits on even nonzero results. WildTankShell counts down without this operation. Rendering was not measured.
- The special response proves reciprocal pointers. Script duration, unusual weapon changes and asynchronous slot reuse were not tested. Only the normal bomb selection is traced through routine $0A. No gameplay run or live placement comparison.
