# X2 — Morph Moth adult handoff, wing link, scatter, beam and defeat

X2 USA 637079014421563283cded6aeaa0604597b2e33c. No type 3 $4B placement was found. The $3B cocoon placements in stage $01 record 158 (5248,1808) and stage $0C record 22 (1152,1296), both parameter zero, lead to a dynamically allocated adult. The old slot passes HP, recenters the low X byte and retires. The adult uses a separately scheduled $10 wing, a checked $23 projectile request and a retained beam heading. The IDs belong to different tables. HunterBaseStudio src/HunterBaseStudio.Games.Mmx2/Research/mmx2-morph-moth.json identifies the two body words via their bank $00 mirrors. Here the executing bank is $80. The grouped C# states are a useful comparison, with differences in allocation and service timing.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Adult direct page | +$00 | 1 | Active byte in a $40-byte record. Allocation tests the first word. | `03:B2A4`, `03:EC98`, `00:DB5E` |
| Adult direct page | +$01 | 1 | Byte offset into phase table, 0 setup, 2 active, 4 defeat. | `29:8820`, `29:88F1`, `29:894D` |
| Adult direct page | +$02 | 1 | Setup or AI selector. During defeat the shared service owns it. | `29:882B`, `29:8903`, `29:8935`, `29:8D1E`, `2A:C006` |
| Adult direct page | +$03 | 1 | Inner selector, including scatter or beam byte offsets and defeat service cursor. | `29:8960`, `29:8A5E`, `29:8C4B`, `2A:BFDB` |
| Adult direct page | +$05 | 2 | Integer X copied to wing and projectile. Fraction at +$04 excluded. | `03:B2C2`, `29:8DBD`, `29:8E02` |
| Adult direct page | +$08 | 2 | Integer Y copied to children. Fraction at +$07 excluded. | `03:B2C7`, `29:8DC2`, `29:8E07` |
| Adult direct page | +$0A | 1 | Adult type selector $4B, unlike cocoon $3B. | `03:B2A9`, `80:D221` |
| Adult direct page | +$0B | 1 | Adult parameter explicitly zeroed by the cocoon. | `03:B2AC` |
| Adult direct page | +$0E | 1 | Nonzero permits the scatter wall random decision. | `29:8AA7` |
| Adult direct page | +$0F | 1 | Negative script marker permits a transition. | `29:8A64` |
| Adult direct page | +$11 | 1 | Facing bit $40 and low flag bits shared with wing. | `29:89B3`, `29:8C99`, `29:8DB6`, `29:8DDD` |
| Adult direct page | +$1A | 2 | Horizontal velocity in signed Q8. | `29:89AD`, `29:8B10`, `29:8E2B` |
| Adult direct page | +$1C | 2 | Vertical velocity in signed Q8, positive upward. | `29:8A41`, `29:8D2F`, `29:8E30` |
| Adult direct page | +$1E | 1 | Unsigned magnitude of vertical acceleration. | `29:897E`, `29:8A31`, `29:8D04` |
| Adult direct page | +$1F | 1 | Horizontal acceleration magnitude. | `29:8A2D`, `29:8D06` |
| Adult direct page | +$20 | 2 | Shape selector word, including $D5FD, $D607, $D611 and $D61B. | `29:8838`, `29:8A3C`, `29:8A6E`, `29:8D11` |
| Adult direct page | +$26 | 1 | Body contact value 8. | `29:886E` |
| Adult direct page | +$27 | 1 | Retained HP copied during handoff. | `03:B2B1` |
| Adult direct page | +$28 | 1 | Damage row $16 normally, $05 during recovery. | `29:8860`, `29:8922`, `29:8DA6` |
| Adult direct page | +$2B | 1 | Contact bits 0 and 1 mark sides, 2 ground and 3 ceiling. | `29:8A93`, `29:8D3A`, `29:8E3A` |
| Adult direct page | +$30 | 1 | Interaction gate set when player HP reaches zero. | `08:E2EE` |
| Adult direct page | +$33 | 1 | Beam timer, later the shared defeat latch. | `29:8B58`, `29:8BCB`, `29:8C64`, `29:8D4C`, `2A:C07F` |
| Adult direct page | +$34 | 1 | Recovery countdown then common defeat timer. | `29:891E`, `29:8D9C`, `2A:BFF5`, `2A:C065` |
| Adult direct page | +$35 | 1 | Control triplet cursor, later reused by shared defeat. | `29:8C41`, `29:8F95`, `29:8FB2`, `2A:C027` |
| Adult direct page | +$36 | 1 | Saved flags ORed during recovery. | `29:8864`, `29:8DA0` |
| Adult direct page | +$38 | 2 | Absolute low WRAM address of wing record. No generation check. | `29:887C`, `29:8DBB`, `29:8D6C` |
| Adult direct page | +$3A | 1 | Low seven bits transmitted to wing visibility byte. | `29:88EB`, `29:8A70`, `29:8DC9` |
| Adult direct page | +$3B | 1 | One-shot wing script command, zero if absent. | `29:896A`, `29:8DD0`, `29:8DD7` |
| Adult direct page | +$3C | 2 | Retained clamped beam angle. Only its low byte is compared after rejecting high headings. | `29:8C27`, `29:8E59`, `29:8EA4` |
| Adult direct page | +$3E | 1 | Defeat stage offset distinct from shared service state. | `29:8953`, `29:8CC0`, `29:8D17`, `29:8D4A`, `29:8D5E` |
| Wing direct page | +$0C | 2 | Parent DP saved from TDC and tested via X16. | `29:88A0`, `03:EC96` |
| Wing direct page | +$0B | 1 | Preset $21 initially, later masked script commands. | `29:8888`, `03:EAC9`, `03:ECA3`, `03:ECAD` |
| Wing direct page | +$03 | 1 | Visibility gate independent of script advancement. | `29:8893`, `29:8DCD`, `03:ECB5` |
| Projectile direct page | +$3A | 1 | Counter for periodic secondary children. | `29:C8F3`, `29:C90B` |
| Global WRAM | $1F1F | 2 | Live adult slot address, distinct from wing address. | `29:88E4` |
| Global WRAM | $0058 | 1 | Shared defeat service state checked for value 5 and later bit 7. | `2A:C02C`, `2A:C055` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FC04` | `81 FD` | `80` | `80:FD81` | `80:D225` | Cocoon word at $FB8E + twice $3B. |
| `80:F673` | `2B F7` | `80` | `80:F72B` | `80:D01C` | Small slot ID $10. |
| `03:EB26` | `92 EC` | `03` | `03:EC92` | `03:EB05` | Child offset $1E selects parent-linked wing logic. |
| `80:FA7D` | `47 FB` | `80` | `80:FB47` | `80:D1BE` | Projectile ID $23. |
| `29:8825` | `2B 88` | `29` | `29:882B` | `29:8822` | Phase byte index $00 in program bank. |
| `29:8827` | `F8 88` | `29` | `29:88F8` | `29:8822` | Phase byte index $02 in program bank. |
| `29:8829` | `C0 8C` | `29` | `29:8CC0` | `29:8822` | Phase byte index $04 in program bank. |
| `29:8830` | `34 88` | `29` | `29:8834` | `29:882D` | Setup byte index $00 in program bank. |
| `29:8832` | `54 88` | `29` | `29:8854` | `29:882D` | Setup byte index $02 in program bank. |
| `29:8956` | `5E 89` | `29` | `29:895E` | `29:8905` | Action byte index $00 in program bank. |
| `29:8958` | `11 8A` | `29` | `29:8A11` | `29:8905` | Action byte index $02 in program bank. |
| `29:895A` | `F6 8A` | `29` | `29:8AF6` | `29:8905` | Action byte index $04 in program bank. |
| `29:895C` | `88 8C` | `29` | `29:8C88` | `29:8905` | Action byte index $06 in program bank. |
| `29:8A21` | `2B 8A` | `29` | `29:8A2B` | `29:8A13` | Scatter byte index $00 in program bank. |
| `29:8A23` | `61 8A` | `29` | `29:8A61` | `29:8A13` | Scatter byte index $02 in program bank. |
| `29:8A25` | `7D 8A` | `29` | `29:8A7D` | `29:8A13` | Scatter byte index $04 in program bank. |
| `29:8A27` | `90 8A` | `29` | `29:8A90` | `29:8A13` | Scatter byte index $06 in program bank. |
| `29:8A29` | `ED 8A` | `29` | `29:8AED` | `29:8A13` | Scatter byte index $08 in program bank. |
| `29:8AFB` | `05 8B` | `29` | `29:8B05` | `29:8AF8` | Beam byte index $00 in program bank. |
| `29:8AFD` | `5F 8B` | `29` | `29:8B5F` | `29:8AF8` | Beam byte index $02 in program bank. |
| `29:8AFF` | `7E 8B` | `29` | `29:8B7E` | `29:8AF8` | Beam byte index $04 in program bank. |
| `29:8B01` | `B1 8B` | `29` | `29:8BB1` | `29:8AF8` | Beam byte index $06 in program bank. |
| `29:8B03` | `4E 8C` | `29` | `29:8C4E` | `29:8AF8` | Beam byte index $08 in program bank. |
| `29:8CD0` | `D8 8C` | `29` | `29:8CD8` | `29:8CC2` | Defeat byte index $00 in program bank. |
| `29:8CD2` | `1A 8D` | `29` | `29:8D1A` | `29:8CC2` | Defeat byte index $02 in program bank. |
| `29:8CD4` | `4F 8D` | `29` | `29:8D4F` | `29:8CC2` | Defeat byte index $04 in program bank. |
| `29:8CD6` | `61 8D` | `29` | `29:8D61` | `29:8CC2` | Defeat byte index $06 in program bank. |
| `29:C8B5` | `B9 C8` | `29` | `29:C8B9` | `29:C8B2` | Projectile byte index $00 in program bank. |
| `29:C8B7` | `FE C8` | `29` | `29:C8FE` | `29:C8B2` | Projectile byte index $02 in program bank. |
| `2A:BFD5` | `DB BF` | `2A` | `2A:BFDB` | `2A:BFD2` | Service byte index $00 in program bank. |
| `2A:BFD7` | `0B C0` | `2A` | `2A:C00B` | `2A:BFD2` | Service byte index $02 in program bank. |
| `2A:BFD9` | `65 C0` | `2A` | `2A:C065` | `2A:BFD2` | Service byte index $04 in program bank. |
| `2A:BFE3` | `E7 BF` | `2A` | `2A:BFE7` | `2A:BFDD` | Service startup byte index $00 in program bank. |
| `2A:BFE5` | `FC BF` | `2A` | `2A:BFFC` | `2A:BFDD` | Service startup byte index $02 in program bank. |
| `2A:C010` | `16 C0` | `2A` | `2A:C016` | `2A:C00D` | Service event byte index $00 in program bank. |
| `2A:C012` | `2C C0` | `2A` | `2A:C02C` | `2A:C00D` | Service event byte index $02 in program bank. |
| `2A:C014` | `55 C0` | `2A` | `2A:C055` | `2A:C00D` | Service event byte index $04 in program bank. |
| `80:FC24` | `D1 FD` | `80` | `80:FDD1` | `80:D225` | Indexed $FB8E dispatch word for local ID $4B. |
| `80:FDD2` | `20 88 29` | encoded | `29:8820` | `80:FDD1` | Complete 24-bit JSL operand of the bank $80 bridge. |
| `80:FD82` | `8D AA 03` | encoded | `03:AA8D` | `80:FD81` | Placed cocoon bridge / JSL operand. |
| `03:B2A1` | `E5 DA 00` | encoded | `00:DAE5` | `03:B2A0` | Cocoon to adult transfer / JSL operand. |
| `03:B2CD` | `5C DB 00` | encoded | `00:DB5C` | `03:B2CC` | Cocoon to adult transfer / JSL operand. |
| `29:8841` | `DF E2 08` | encoded | `08:E2DF` | `29:8840` | Begin loading / JSL operand. |
| `29:884C` | `18 AD 00` | encoded | `00:AD18` | `29:884B` | Begin loading / JSL operand. |
| `29:885B` | `22 DA 00` | encoded | `00:DA22` | `29:885A` | Adult initialization / JSL operand. |
| `29:8873` | `90 C6 08` | encoded | `08:C690` | `29:8872` | Adult initialization / JSL operand. |
| `29:8879` | `97 DA 00` | encoded | `00:DA97` | `29:8878` | Adult initialization / JSL operand. |
| `29:88B0` | `DF E2 08` | encoded | `08:E2DF` | `29:88AF` | Wing setup and normal camera / JSL operand. |
| `29:88F9` | `E5 E2 08` | encoded | `08:E2E5` | `29:88F8` | Combat order / JSL operand. |
| `29:890C` | `9A D7 08` | encoded | `08:D79A` | `29:890B` | Incoming hit scan / JSL operand. |
| `29:8916` | `1E 85 00` | encoded | `00:851E` | `29:8915` | Damage and common update / JSL operand. |
| `29:893A` | `52 D7 08` | encoded | `08:D752` | `29:8939` | Damage and common update / JSL operand. |
| `29:893E` | `73 C6 08` | encoded | `08:C673` | `29:893D` | Damage and common update / JSL operand. |
| `29:8942` | `59 D8 00` | encoded | `00:D859` | `29:8941` | Damage and common update / JML operand. |
| `29:8948` | `1E 85 00` | encoded | `00:851E` | `29:8947` | Lethal result / JSL operand. |
| `29:8965` | `90 C6 08` | encoded | `08:C690` | `29:8964` | Flight entry / JSL operand. |
| `29:8995` | `1E 85 00` | encoded | `00:851E` | `29:8994` | Flight steering and target / JSL operand. |
| `29:89D8` | `19 D9 00` | encoded | `00:D919` | `29:89D7` | Flight steering and target / JSL operand. |
| `29:89DE` | `57 D9 00` | encoded | `00:D957` | `29:89DD` | Flight terrain response / JSL operand. |
| `29:89E2` | `5E CD 08` | encoded | `08:CD5E` | `29:89E1` | Flight terrain response / JSL operand. |
| `29:8A59` | `90 C6 08` | encoded | `08:C690` | `29:8A58` | Set up scatter / JSL operand. |
| `29:8A75` | `90 C6 08` | encoded | `08:C690` | `29:8A74` | First moving transition / JSL operand. |
| `29:8A88` | `90 C6 08` | encoded | `08:C690` | `29:8A87` | Enter repeated scatter motion / JSL operand. |
| `29:8AA0` | `5C CB 08` | encoded | `08:CB5C` | `29:8A9F` | Wall decision / JSL operand. |
| `29:8AAC` | `42 CB 08` | encoded | `08:CB42` | `29:8AAB` | Wall decision / JSL operand. |
| `29:8AD2` | `90 C6 08` | encoded | `08:C690` | `29:8AD1` | Closing scatter transition / JSL operand. |
| `29:8B36` | `90 C6 08` | encoded | `08:C690` | `29:8B35` | Prepare beam traverse / JSL operand. |
| `29:8B6E` | `90 C6 08` | encoded | `08:C690` | `29:8B6D` | Unfold / JSL operand. |
| `29:8B88` | `1E 85 00` | encoded | `00:851E` | `29:8B87` | Traverse countdown / JSL operand. |
| `29:8B90` | `AF D9 00` | encoded | `00:D9AF` | `29:8B8F` | Traverse countdown / JSL operand. |
| `29:8B94` | `5E CD 08` | encoded | `08:CD5E` | `29:8B93` | Traverse countdown / JSL operand. |
| `29:8BA9` | `90 C6 08` | encoded | `08:C690` | `29:8BA8` | Enter aim / JSL operand. |
| `29:8BBB` | `1E 85 00` | encoded | `00:851E` | `29:8BBA` | Aim wait / JSL operand. |
| `29:8BC6` | `90 C6 08` | encoded | `08:C690` | `29:8BC5` | Acquire direction / JSL operand. |
| `29:8C46` | `1E 85 00` | encoded | `00:851E` | `29:8C45` | Latch direction and start beam / JSL operand. |
| `29:8C78` | `E4 DB 08` | encoded | `08:DBE4` | `29:8C77` | Active beam / JSL operand. |
| `29:8C8F` | `90 C6 08` | encoded | `08:C690` | `29:8C8E` | Stun setup / JSL operand. |
| `29:8CCC` | `59 D8 00` | encoded | `00:D859` | `29:8CCB` | Defeat wrapper / JML operand. |
| `29:8CDE` | `DD DC 08` | encoded | `08:DCDD` | `29:8CDD` | Enter defeat / JSL operand. |
| `29:8CFB` | `90 C6 08` | encoded | `08:C690` | `29:8CFA` | Defeat motion setup / JSL operand. |
| `29:8D1B` | `CB BF 2A` | encoded | `2A:BFCB` | `29:8D1A` | Fall gate / JSL operand. |
| `29:8D23` | `19 D9 00` | encoded | `00:D919` | `29:8D22` | Fall gate / JSL operand. |
| `29:8D37` | `5E CD 08` | encoded | `08:CD5E` | `29:8D36` | Landing test / JSL operand. |
| `29:8D50` | `CB BF 2A` | encoded | `2A:BFCB` | `29:8D4F` | Wait for burst / JSL operand. |
| `29:8D62` | `CB BF 2A` | encoded | `2A:BFCB` | `29:8D61` | Wait for completion / JSL operand. |
| `29:8D77` | `DF E2 08` | encoded | `08:E2DF` | `29:8D76` | Release both actors / JSL operand. |
| `29:8D87` | `5C DB 00` | encoded | `00:DB5C` | `29:8D86` | Release both actors / JSL operand. |
| `29:8D8C` | `F1 E2 08` | encoded | `08:E2F1` | `29:8D8B` | Rematch outcome / JSL operand. |
| `08:E2F5` | `57 84 00` | encoded | `00:8457` | `08:E2F4` | Shared rematch result / JSL operand. |
| `29:8DEA` | `1C DB 00` | encoded | `00:DB1C` | `29:8DE9` | Scatter allocation / JSL operand. |
| `29:8E16` | `57 D9 00` | encoded | `00:D957` | `29:8E15` | Scatter left motion / JSL operand. |
| `29:8E1C` | `74 D9 00` | encoded | `00:D974` | `29:8E1B` | Scatter motion and contact / JSL operand. |
| `29:8E20` | `5E CD 08` | encoded | `08:CD5E` | `29:8E1F` | Scatter motion and contact / JSL operand. |
| `29:8E98` | `83 26 7E` | encoded | `7E:2683` | `29:8E97` | Heading request / JSL operand. |
| `29:8EF0` | `83 26 7E` | encoded | `7E:2683` | `29:8EEF` | Beam origin / JSL operand. |
| `80:F72C` | `C3 EA 03` | encoded | `03:EAC3` | `80:F72B` | Wing bridge / JSL operand. |
| `03:EB00` | `90 C6 08` | encoded | `08:C690` | `03:EAFF` | Wing first tick / JML operand. |
| `03:EC9E` | `5C DB 00` | encoded | `00:DB5C` | `03:EC9D` | Wing owner check / JML operand. |
| `03:ECAA` | `90 C6 08` | encoded | `08:C690` | `03:ECA9` | Consume wing command / JSL operand. |
| `03:ECB2` | `73 C6 08` | encoded | `08:C673` | `03:ECB1` | Wing visibility / JSL operand. |
| `03:ECBB` | `59 D8 00` | encoded | `00:D859` | `03:ECBA` | Show wing / JML operand. |
| `80:FB48` | `B0 C8 29` | encoded | `29:C8B0` | `80:FB47` | Scatter bridge / JSL operand. |
| `29:C8F0` | `90 C6 08` | encoded | `08:C690` | `29:C8EF` | Scatter initialization / JSL operand. |
| `29:C8FF` | `13 D8 00` | encoded | `00:D813` | `29:C8FE` | Scatter retirement / JSL operand. |
| `29:C905` | `67 DB 00` | encoded | `00:DB67` | `29:C904` | Scatter retirement / JML operand. |
| `29:C914` | `97 DA 00` | encoded | `00:DA97` | `29:C913` | Scatter motion / JSL operand. |
| `29:C950` | `AF D9 00` | encoded | `00:D9AF` | `29:C94F` | Scatter motion / JSL operand. |
| `29:C954` | `52 D7 08` | encoded | `08:D752` | `29:C953` | Scatter motion / JSL operand. |
| `29:C958` | `59 D8 00` | encoded | `00:D859` | `29:C957` | Scatter motion / JML operand. |
| `2A:BFE8` | `82 C0 2A` | encoded | `2A:C082` | `2A:BFE7` | Shared preparation / JSL operand. |
| `2A:BFF0` | `FB 84 00` | encoded | `00:84FB` | `2A:BFEF` | Shared preparation / JSL operand. |
| `2A:C001` | `AE C0 2A` | encoded | `2A:C0AE` | `2A:C000` | Shared motion gate / JSL operand. |
| `2A:C01E` | `AC 81 00` | encoded | `00:81AC` | `2A:C01D` | Request event / JSL operand. |
| `2A:C048` | `1E 85 00` | encoded | `00:851E` | `2A:C047` | Burst signal / JML operand. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D21B

Actor dispatch after word coordinate handling

```asm
; Source    M   X   Instruction       Interpretation
80:D21B  16   8   SEP #$20          ; Restore byte A, X already byte.
80:D21D   8   8   LDA #$80
80:D21F   8   8   TRB $0E           ; Clear bit 7 before running the actor.
80:D221   8   8   LDA $0A           ; Double the local type 3 ID.
80:D223   8   8   ASL A
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; Same-bank indexed jump to the JSL stub.
```

### 80:FD81

Placed cocoon bridge

```asm
; Source    M   X   Instruction       Interpretation
80:FD81   8   8   JSL $03AA8D       ; Enter $03:AA8D. The final transfer is below.
80:FD85   8   8   RTS
```

### 03:B299

Cocoon countdown

```asm
; Source    M   X   Instruction       Interpretation
03:B299   8   8   DEC $34           ; Decrement the timer before testing.
03:B29B   8   8   BEQ $03:B29E      ; Only zero reaches allocation.
03:B29D   8   8   RTS
```

### 03:B29E

Cocoon to adult transfer

```asm
; Source    M   X   Instruction       Interpretation
03:B29E   8   8   REP #$10          ; Use X16 for a slot address.
03:B2A0   8  16   JSL $00DAE5       ; Search the actor pool.
03:B2A4   8  16   INC $0000,X       ; No failure branch before activation.
03:B2A7   8  16   LDA #$4B
03:B2A9   8  16   STA $000A,X       ; Adult ID $4B with parameter zero.
03:B2AC   8  16   STZ $000B,X
03:B2AF   8  16   LDA $27
03:B2B1   8  16   STA $0027,X       ; Copy HP into the new slot.
03:B2B4   8  16   STZ $0001,X
03:B2B7   8  16   LDA #$80
03:B2B9   8  16   STA $05           ; Replace only the low integer X byte of the source with $80.
03:B2BB   8  16   REP #$20
03:B2BD  16  16   STZ $0002,X       ; Reset both nested state bytes together.
03:B2C0  16  16   LDA $05
03:B2C2  16  16   STA $0005,X       ; Copy integer coordinates, omitting fractional bytes.
03:B2C5  16  16   LDA $08
03:B2C7  16  16   STA $0008,X
03:B2CA  16  16   SEP #$30
03:B2CC   8   8   JSL $00DB5C       ; Release the old slot.
03:B2D0   8   8   RTS
```

### 00:DAE5

Actor search

```asm
; Source    M   X   Instruction       Interpretation
00:DAE5   8  16   REP #$30
00:DAE7  16  16   LDX #$0D18        ; First of 15 records.
00:DAEA  16  16   LDA $0000,X
00:DAED  16  16   BEQ $00:DAFF      ; A zero header word is free.
00:DAEF  16  16   TXA
00:DAF0  16  16   CLC
00:DAF1  16  16   ADC #$0040        ; Step $40 bytes.
00:DAF4  16  16   TAX
00:DAF5  16  16   CPX #$10D8        ; Failure leaves X at $10D8.
00:DAF8  16  16   BCC $00:DAEA
00:DAFA  16  16   SEP #$20
00:DAFC   8  16   LDA #$01
00:DAFE   8  16   RTL
```

### 00:DA97

Small child search

```asm
; Source    M   X   Instruction       Interpretation
00:DA97   8  16   REP #$30
00:DA99  16  16   LDX #$1818        ; First of 40 records.
00:DA9C  16  16   LDA $0000,X
00:DA9F  16  16   BEQ $00:DAFF      ; Shared Z-set success.
00:DAA1  16  16   TXA
00:DAA2  16  16   CLC
00:DAA3  16  16   ADC #$0020        ; Stride $20.
00:DAA6  16  16   TAX
00:DAA7  16  16   CPX #$1D18        ; Failure leaves X at $1D18.
00:DAAA  16  16   BCC $00:DA9C
00:DAAC  16  16   SEP #$20
00:DAAE   8  16   LDA #$01
00:DAB0   8  16   RTL
```

### 00:DB1C

Projectile search

```asm
; Source    M   X   Instruction       Interpretation
00:DB1C   8  16   REP #$30
00:DB1E  16  16   LDX #$1318        ; First of eight $40-byte records.
00:DB21  16  16   LDA $0000,X
00:DB24  16  16   BEQ $00:DAFF      ; Test both header bytes.
00:DB26  16  16   TXA
00:DB27  16  16   CLC
00:DB28  16  16   ADC #$0040
00:DB2B  16  16   TAX
00:DB2C  16  16   CPX #$1518        ; End exclusive $1518, Z clears on failure.
00:DB2F  16  16   BCC $00:DB21
00:DB31  16  16   SEP #$20
00:DB33   8  16   LDA #$01
00:DB35   8  16   RTL
```

### 00:DAFF

Shared success

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Force Z set and M8 while leaving X16.
00:DB01   8  16   RTL
```

### 00:DB5C

Body or wing release

```asm
; Source    M   X   Instruction       Interpretation
00:DB5C   8   8   REP #$20
00:DB5E  16   8   STZ $00           ; Clear the first four bytes.
00:DB60  16   8   STZ $02
00:DB62  16   8   STZ $0E           ; Clear the word at +$0E.
00:DB64  16   8   SEP #$20
00:DB66   8   8   RTL
```

### 29:8820

Adult entry

```asm
; Source    M   X   Instruction       Interpretation
29:8820   8   8   LDX $01           ; Byte phase from the actor loop.
29:8822   8   8   JMP ($8825,X)     ; Three words for setup, combat and defeat.
```

### 29:882B

Setup selector

```asm
; Source    M   X   Instruction       Interpretation
29:882B   8   8   LDX $02
29:882D   8   8   JMP ($8830,X)     ; Word offsets zero and two select request and wait.
```

### 29:8834

Begin loading

```asm
; Source    M   X   Instruction       Interpretation
29:8834   8   8   STZ $28           ; Disable the normal damage row.
29:8836   8   8   LDA #$FD
29:8838   8   8   STA $20
29:883A   8   8   LDA #$D5
29:883C   8   8   STA $21           ; Complete shape word $D5FD.
29:883E   8   8   LDX #$0F
29:8840   8   8   JSL $08E2DF       ; Test stage $0C.
29:8844   8   8   BNE $29:8848
29:8846   8   8   LDX #$01
29:8848   8   8   STX $1F18         ; Publish $0F normally or $01 for the rematch.
29:884B   8   8   JSL $00AD18       ; Request the service.
29:884F   8   8   LDA #$02
29:8851   8   8   STA $02           ; Set wait state.
29:8853   8   8   RTL
```

### 29:8854

Wait for loader

```asm
; Source    M   X   Instruction       Interpretation
29:8854   8   8   LDA $0040
29:8857   8   8   BEQ $29:885A      ; Proceed only on $0040 zero.
29:8859   8   8   RTL
```

### 29:885A

Adult initialization

```asm
; Source    M   X   Instruction       Interpretation
29:885A   8   8   JSL $00DA22       ; Apply common defaults.
29:885E   8   8   LDA #$16
29:8860   8   8   STA $28           ; Set row $16.
29:8862   8   8   LDA $11
29:8864   8   8   STA $36           ; Cache flags.
29:8866   8   8   LDA #$04
29:8868   8   8   STA $12
29:886A   8   8   STZ $33
29:886C   8   8   LDA #$08
29:886E   8   8   STA $26           ; Contact value 8.
29:8870   8   8   LDA #$01
29:8872   8   8   JSL $08C690       ; Install script 1.
29:8876   8   8   REP #$10          ; Widen X for the small pool.
29:8878   8  16   JSL $00DA97       ; Find one wing slot.
```

### 29:887C

Wing setup and normal camera

```asm
; Source    M   X   Instruction       Interpretation
29:887C   8  16   STX $38           ; Store X without testing failure.
29:887E   8  16   INC $0000,X
29:8881   8  16   LDA #$10
29:8883   8  16   STA $000A,X       ; Child type $10.
29:8886   8  16   LDA #$21
29:8888   8  16   STA $000B,X       ; Preset $21.
29:888B   8  16   STZ $0001,X
29:888E   8  16   LDA #$1E
29:8890   8  16   STA $0002,X       ; Set both child state and initial visibility to $1E.
29:8893   8  16   STA $0003,X
29:8896   8  16   LDA $11
29:8898   8  16   AND #$F1
29:889A   8  16   STA $0011,X       ; Inherit flags masked with $F1.
29:889D   8  16   REP #$20
29:889F  16  16   TDC
29:88A0  16  16   STA $000C,X       ; Store the parent direct page as a 16-bit backlink.
29:88A3  16  16   LDA $05
29:88A5  16  16   STA $0005,X       ; Copy integer X and Y.
29:88A8  16  16   LDA $08
29:88AA  16  16   STA $0008,X
29:88AD  16  16   SEP #$30
29:88AF   8   8   JSL $08E2DF       ; Repeat stage check.
29:88B3   8   8   REP #$20
29:88B5  16   8   BEQ $29:88CE      ; REP leaves Z intact.
29:88B7  16   8   LDA #$0620
29:88BA  16   8   STA $1E78         ; Set vertical pair $0620 and $0700.
29:88BD  16   8   LDA #$0700
29:88C0  16   8   STA $1E7E
29:88C3  16   8   LDA #$1400
29:88C6  16   8   STA $1E6E         ; Both horizontal limits become $1400.
29:88C9  16   8   STA $1E70
29:88CC  16   8   BRA $29:88E3
```

### 29:88CE

Rematch camera and shared activation

```asm
; Source    M   X   Instruction       Interpretation
29:88CE  16   8   LDA #$0400
29:88D1  16   8   STA $1E78         ; Vertical pair $0400 and $0500.
29:88D4  16   8   LDA #$0500
29:88D7  16   8   STA $1E7E
29:88DA  16   8   LDA #$0400
29:88DD  16   8   STA $1E6E         ; Horizontal limits both $0400.
29:88E0  16   8   STA $1E70
29:88E3  16   8   TDC
29:88E4  16   8   STA $1F1F         ; Register adult DP globally on either route.
29:88E7  16   8   SEP #$20
29:88E9   8   8   LDA #$01
29:88EB   8   8   STA $3A           ; Show wings.
29:88ED   8   8   STZ $34           ; Clear recovery.
29:88EF   8   8   LDA #$02
29:88F1   8   8   STA $01           ; Enter combat with both nested state bytes zero.
29:88F3   8   8   STZ $02
29:88F5   8   8   STZ $03
29:88F7   8   8   RTL
```

### 08:E2DF

Stage comparison

```asm
; Source    M   X   Instruction       Interpretation
08:E2DF   8   8   LDA $1FAD
08:E2E2   8   8   CMP #$0C          ; Z means stage $0C.
08:E2E4   8   8   RTL
```

### 08:E2E5

Player health gate

```asm
; Source    M   X   Instruction       Interpretation
08:E2E5   8   8   LDA $09FF
08:E2E8   8   8   AND #$7F          ; Ignore bit 7 of player health.
08:E2EA   8   8   BNE $08:E2F0
08:E2EC   8   8   LDA #$01
08:E2EE   8   8   STA $30           ; Set +$30 when the player has no remaining HP.
08:E2F0   8   8   RTL
```

### 29:88F8

Combat order

```asm
; Source    M   X   Instruction       Interpretation
29:88F8   8   8   JSL $08E2E5       ; Check player condition.
29:88FC   8   8   LDA #$01
29:88FE   8   8   STA $2F           ; Write 1 to +$2F.
29:8900   8   8   JSR $8D96         ; Run recovery before AI.
29:8903   8   8   LDX $02
29:8905   8   8   JSR ($8956,X)     ; Indexed call by +$02.
29:8908   8   8   JSR $8DB9         ; Synchronize wing after AI and before collision. Returns X16.
```

### 29:890B

Incoming hit scan

```asm
; Source    M   X   Instruction       Interpretation
29:890B   8  16   JSL $08D79A       ; Enter with X16 from the wing helper. The ordinary return uses X8.
```

### 29:890F

Damage and common update

```asm
; Source    M   X   Instruction       Interpretation
29:890F   8   8   BEQ $29:8939      ; Zero bypasses hit response.
29:8911   8   8   BMI $29:8945      ; Negative selects defeat.
29:8913   8   8   LDA #$21
29:8915   8   8   JSL $00851E       ; Submit command $21.
29:8919   8   8   JSR $8EF6         ; Clear beam controls on a positive hit.
29:891C   8   8   LDA #$3C
29:891E   8   8   STA $34           ; Arm 60 ticks.
29:8920   8   8   LDA #$05
29:8922   8   8   STA $28           ; Temporary damage row $05.
29:8924   8   8   LDA $1F2F
29:8927   8   8   CMP #$0E
29:8929   8   8   BEQ $29:8933      ; Codes $0E, $17 and $23 enter stun.
29:892B   8   8   CMP #$17
29:892D   8   8   BEQ $29:8933
29:892F   8   8   CMP #$23
29:8931   8   8   BNE $29:8939
29:8933   8   8   LDA #$06
29:8935   8   8   STA $02           ; Select stun and reset substate.
29:8937   8   8   STZ $03
29:8939   8   8   JSL $08D752       ; Contact runs before animation advance.
29:893D   8   8   JSL $08C673
29:8941   8   8   JML $00D859       ; Submit the body.
```

### 29:8945

Lethal result

```asm
; Source    M   X   Instruction       Interpretation
29:8945   8   8   LDA #$21
29:8947   8   8   JSL $00851E       ; Submit command $21.
29:894B   8   8   LDA #$04
29:894D   8   8   STA $01           ; Select phase four.
29:894F   8   8   STZ $02
29:8951   8   8   STZ $03
29:8953   8   8   STZ $3E           ; Clear the nested defeat cursor as well as +$02 and +$03.
29:8955   8   8   RTL
```

### 29:895E

Flight entry

```asm
; Source    M   X   Instruction       Interpretation
29:895E   8   8   LDX $03
29:8960   8   8   BNE $29:8989      ; Nonzero substate skips setup.
29:8962   8   8   LDA #$01
29:8964   8   8   JSL $08C690       ; Install script 1.
29:8968   8   8   LDA #$80
29:896A   8   8   STA $3B           ; Wing command $80.
29:896C   8   8   REP #$20
29:896E  16   8   LDA #$FF00
29:8971  16   8   STA $1A           ; Start with negative horizontal velocity and zero vertical speed.
29:8973  16   8   STZ $1C
29:8975  16   8   LDA #$D5FD
29:8978  16   8   STA $20           ; Restore shape $D5FD.
29:897A  16   8   SEP #$20
29:897C   8   8   LDA #$10
29:897E   8   8   STA $1E           ; Vertical step $10.
29:8980   8   8   STZ $1F
29:8982   8   8   LDA #$40
29:8984   8   8   TRB $11           ; Clear facing bit.
29:8986   8   8   INC $03           ; Increment to a nonzero substate.
29:8988   8   8   RTS
```

### 29:8989

Flight steering and target

```asm
; Source    M   X   Instruction       Interpretation
29:8989   8   8   SEP #$20
29:898B   8   8   LDA $09CC
29:898E   8   8   BIT #$1F
29:8990   8   8   BNE $29:89B5      ; Reconsider direction every 32 global ticks.
29:8992   8   8   LDA #$73
29:8994   8   8   JSL $00851E
29:8998   8   8   LDA #$40
29:899A   8   8   TRB $11
29:899C   8   8   REP #$20
29:899E  16   8   LDA #$FF00
29:89A1  16   8   STA $1A
29:89A3  16   8   LDA $09DD
29:89A6  16   8   CMP $05
29:89A8  16   8   BCC $29:89B5      ; Keep left when player X is smaller.
29:89AA  16   8   LDA #$0100
29:89AD  16   8   STA $1A           ; Otherwise set positive speed.
29:89AF  16   8   SEP #$20
29:89B1   8   8   LDA #$40
29:89B3   8   8   TSB $11
29:89B5   8   8   REP #$20
29:89B7  16   8   LDA $09E0
29:89BA  16   8   SEC
29:89BB  16   8   SBC #$0080        ; Target player Y minus 128.
29:89BE  16   8   STA $0000
29:89C1  16   8   SBC $08           ; The second subtract consumes carry from the first even if the target underflows.
29:89C3  16   8   BPL $29:89C9
29:89C5  16   8   EOR #$FFFF
29:89C8  16   8   INC A
29:89C9  16   8   CMP #$0010
29:89CC  16   8   BCC $29:8A08      ; Absolute difference below 16 exits flight.
29:89CE  16   8   LDA $0000
29:89D1  16   8   CMP $08
29:89D3  16   8   SEP #$20
29:89D5   8   8   BCC $29:89DD      ; Choose acceleration from target order.
29:89D7   8   8   JSL $00D919       ; Apply negative native vertical acceleration.
29:89DB   8   8   BRA $29:89E1
```

### 29:89DD

Flight terrain response

```asm
; Source    M   X   Instruction       Interpretation
29:89DD   8   8   JSL $00D957       ; Apply positive native vertical acceleration.
29:89E1   8   8   JSL $08CD5E       ; Update collision flags.
29:89E5   8   8   LDA $2B
29:89E7   8   8   BIT #$03
29:89E9   8   8   BEQ $29:89FD      ; Skip reversal when both side bits are clear.
29:89EB   8   8   REP #$20
29:89ED  16   8   LDA $1A
29:89EF  16   8   EOR #$FFFF
29:89F2  16   8   INC A
29:89F3  16   8   STA $1A           ; Negate velocity.
29:89F5  16   8   SEP #$20
29:89F7   8   8   LDA $11
29:89F9   8   8   EOR #$40
29:89FB   8   8   STA $11           ; Flip facing.
29:89FD   8   8   LDA $2B
29:89FF   8   8   BIT #$0C
29:8A01   8   8   BEQ $29:8A07      ; A vertical contact clears vy.
29:8A03   8   8   STZ $1C
29:8A05   8   8   STZ $1D
29:8A07   8   8   RTS
```

### 29:8A08

Begin scatter

```asm
; Source    M   X   Instruction       Interpretation
29:8A08  16   8   SEP #$20          ; Return to byte A.
29:8A0A   8   8   LDA #$02
29:8A0C   8   8   STA $02           ; Choose scatter, clearing its cursor.
29:8A0E   8   8   STZ $03
29:8A10   8   8   RTS
```

### 29:8A11

Scatter wrapper

```asm
; Source    M   X   Instruction       Interpretation
29:8A11   8   8   LDX $03
29:8A13   8   8   JSR ($8A21,X)     ; Invoke the current substate first.
29:8A16   8   8   LDA $09CC
29:8A19   8   8   AND #$07
29:8A1B   8   8   BNE $29:8A20      ; Skip emission unless global tick is divisible by eight.
29:8A1D   8   8   JSR $8DE5         ; Request a projectile even if this call just changed state.
29:8A20   8   8   RTS
```

### 29:8A2B

Set up scatter

```asm
; Source    M   X   Instruction       Interpretation
29:8A2B   8   8   LDA #$20
29:8A2D   8   8   STA $1F           ; Horizontal acceleration $20.
29:8A2F   8   8   LDA #$01
29:8A31   8   8   STA $1E           ; Vertical acceleration 1.
29:8A33   8   8   LDA #$40
29:8A35   8   8   TRB $11
29:8A37   8   8   REP #$20
29:8A39  16   8   LDA #$D607
29:8A3C  16   8   STA $20           ; Shape $D607.
29:8A3E  16   8   LDA #$FE80
29:8A41  16   8   STA $1C           ; Seed vy at $FE80, then clear vx.
29:8A43  16   8   STZ $1A
29:8A45  16   8   LDA $09DD
29:8A48  16   8   CMP $05
29:8A4A  16   8   SEP #$20
29:8A4C   8   8   BCC $29:8A52      ; Branch on horizontal order.
29:8A4E   8   8   LDA #$40
29:8A50   8   8   TSB $11
29:8A52   8   8   LDA #$83
29:8A54   8   8   STA $3B           ; Both directions set wing command $83.
29:8A56   8   8   LDA #$02
29:8A58   8   8   JSL $08C690       ; Start script 2.
29:8A5C   8   8   LDA #$02
29:8A5E   8   8   STA $03           ; Advance cursor to 2.
29:8A60   8   8   RTS
```

### 29:8A61

First moving transition

```asm
; Source    M   X   Instruction       Interpretation
29:8A61   8   8   JSR $8E0F         ; Accelerate and check terrain.
29:8A64   8   8   LDA $0F
29:8A66   8   8   BPL $29:8A7C      ; Wait for negative script marker.
29:8A68   8   8   LDA #$11
29:8A6A   8   8   STA $20
29:8A6C   8   8   LDA #$D6
29:8A6E   8   8   STA $21
29:8A70   8   8   STZ $3A           ; Hide wing.
29:8A72   8   8   LDA #$04
29:8A74   8   8   JSL $08C690       ; Install script 4.
29:8A78   8   8   LDA #$04
29:8A7A   8   8   STA $03           ; Advance to 4.
29:8A7C   8   8   RTS
```

### 29:8A7D

Second moving transition

```asm
; Source    M   X   Instruction       Interpretation
29:8A7D   8   8   JSR $8E0F
29:8A80   8   8   LDA $0F
29:8A82   8   8   BMI $29:8A85      ; Negative marker selects the next script.
29:8A84   8   8   RTS
```

### 29:8A85

Enter repeated scatter motion

```asm
; Source    M   X   Instruction       Interpretation
29:8A85   8   8   LDA #$05          ; Select script 5 and advance cursor to 6.
29:8A87   8   8   JSL $08C690
29:8A8B   8   8   LDA #$06
29:8A8D   8   8   STA $03
29:8A8F   8   8   RTS
```

### 29:8A90

Wall decision

```asm
; Source    M   X   Instruction       Interpretation
29:8A90   8   8   JSR $8E0F
29:8A93   8   8   LDA $2B
29:8A95   8   8   BIT #$03
29:8A97   8   8   BEQ $29:8AC2      ; Require a side hit.
29:8A99   8   8   STZ $29
29:8A9B   8   8   LDA #$30
29:8A9D   8   8   STA $2A           ; Probe offset +48 on Y with zero X offset.
29:8A9F   8   8   JSL $08CB5C
29:8AA3   8   8   CMP #$33
29:8AA5   8   8   BCS $29:8AE6      ; Material at least $33 returns to flight.
29:8AA7   8   8   LDA $0E
29:8AA9   8   8   BEQ $29:8AB3      ; Skip random test if +$0E is zero.
29:8AAB   8   8   JSL $08CB42
29:8AAF   8   8   AND #$01
29:8AB1   8   8   BEQ $29:8AE2      ; A clear low bit selects beam.
29:8AB3   8   8   REP #$20
29:8AB5  16   8   LDA $08
29:8AB7  16   8   SEC
29:8AB8  16   8   SBC $09E0
29:8ABB  16   8   BMI $29:8AC2      ; Reject negative self Y minus player Y.
29:8ABD  16   8   CMP #$0030
29:8AC0  16   8   BCS $29:8AC5      ; At least 48 enters the closing transition.
29:8AC2  16   8   SEP #$20          ; Restore byte A for either width.
29:8AC4   8   8   RTS
```

### 29:8AC5

Closing scatter transition

```asm
; Source    M   X   Instruction       Interpretation
29:8AC5  16   8   SEP #$20
29:8AC7   8   8   LDA #$01
29:8AC9   8   8   STA $3A           ; Show wings.
29:8ACB   8   8   LDA #$83
29:8ACD   8   8   STA $3B           ; Request wing command $83.
29:8ACF   8   8   LDA #$02
29:8AD1   8   8   JSL $08C690       ; Script 2.
29:8AD5   8   8   LDA #$07
29:8AD7   8   8   STA $20
29:8AD9   8   8   LDA #$D6
29:8ADB   8   8   STA $21           ; Complete shape $D607.
29:8ADD   8   8   LDA #$08
29:8ADF   8   8   STA $03           ; Cursor 8.
29:8AE1   8   8   RTS
```

### 29:8AE2

Choose beam

```asm
; Source    M   X   Instruction       Interpretation
29:8AE2   8   8   LDA #$04
29:8AE4   8   8   BRA $29:8AE8      ; Share the reset below with state 4.
```

### 29:8AE6

Choose flight or accept beam

```asm
; Source    M   X   Instruction       Interpretation
29:8AE6   8   8   LDA #$00
29:8AE8   8   8   STA $02           ; Commit state zero or four and clear cursor.
29:8AEA   8   8   STZ $03
29:8AEC   8   8   RTS
```

### 29:8AED

End scatter

```asm
; Source    M   X   Instruction       Interpretation
29:8AED   8   8   LDA $0F
29:8AEF   8   8   BPL $29:8AF5      ; Wait for negative marker before clearing both state bytes.
29:8AF1   8   8   STZ $02
29:8AF3   8   8   STZ $03
29:8AF5   8   8   RTS
```

### 29:8AF6

Beam sequence

```asm
; Source    M   X   Instruction       Interpretation
29:8AF6   8   8   LDX $03
29:8AF8   8   8   JMP ($8AFB,X)     ; Five substate words selected directly by +$03.
```

### 29:8B05

Prepare beam traverse

```asm
; Source    M   X   Instruction       Interpretation
29:8B05   8   8   SEP #$20
29:8B07   8   8   LDA #$40
29:8B09   8   8   TRB $11           ; Clear facing.
29:8B0B   8   8   REP #$20
29:8B0D  16   8   LDA #$FE00
29:8B10  16   8   STA $1A           ; Begin at -512 in Q8.
29:8B12  16   8   STZ $1C
29:8B14  16   8   LDA $09DD
29:8B17  16   8   CMP $05
29:8B19  16   8   BCC $29:8B29      ; Keep negative vx if player is left.
29:8B1B  16   8   LDA $1A
29:8B1D  16   8   EOR #$FFFF
29:8B20  16   8   INC A
29:8B21  16   8   STA $1A           ; Otherwise reverse and face right.
29:8B23  16   8   SEP #$20
29:8B25   8   8   LDA #$40
29:8B27   8   8   TSB $11
29:8B29   8   8   SEP #$20
29:8B2B   8   8   LDA #$01
29:8B2D   8   8   STA $3A
29:8B2F   8   8   LDA #$83
29:8B31   8   8   STA $3B           ; Request wing $83.
29:8B33   8   8   LDA #$02
29:8B35   8   8   JSL $08C690       ; Script 2.
29:8B39   8   8   STZ $08DF
29:8B3C   8   8   STZ $08E6
29:8B3F   8   8   REP #$30
29:8B41  16  16   PHB
29:8B42  16  16   LDX #$D625
29:8B45  16  16   LDY #$08DF
29:8B48  16  16   LDA #$000D
29:8B4B  16  16   MVN $06,$00       ; Copy 14 control bytes from $06:D625 to $00:08DF.
29:8B4E  16  16   PLB               ; Restore DB.
29:8B4F  16  16   LDA #$D607
29:8B52  16  16   STA $20
29:8B54  16  16   SEP #$30
29:8B56   8   8   LDA #$30
29:8B58   8   8   STA $33           ; Initialize 48 ticks.
29:8B5A   8   8   LDA #$02
29:8B5C   8   8   STA $03           ; Set substate 2.
29:8B5E   8   8   RTS
```

### 29:8B5F

Unfold

```asm
; Source    M   X   Instruction       Interpretation
29:8B5F   8   8   LDA $0F
29:8B61   8   8   BPL $29:8B7D      ; Wait for script marker.
29:8B63   8   8   LDA #$01
29:8B65   8   8   STA $3A
29:8B67   8   8   LDA #$80
29:8B69   8   8   STA $3B           ; Wing $80.
29:8B6B   8   8   LDA #$01
29:8B6D   8   8   JSL $08C690       ; Script 1.
29:8B71   8   8   LDA #$FD
29:8B73   8   8   STA $20
29:8B75   8   8   LDA #$D5
29:8B77   8   8   STA $21           ; Complete shape $D5FD.
29:8B79   8   8   LDA #$04
29:8B7B   8   8   STA $03           ; Start traverse.
29:8B7D   8   8   RTS
```

### 29:8B7E

Traverse countdown

```asm
; Source    M   X   Instruction       Interpretation
29:8B7E   8   8   LDA $09CC
29:8B81   8   8   BIT #$1F
29:8B83   8   8   BNE $29:8B8B      ; Global 32-tick cadence.
29:8B85   8   8   LDA #$73
29:8B87   8   8   JSL $00851E
29:8B8B   8   8   DEC $33           ; Decrement 48 before moving.
29:8B8D   8   8   BEQ $29:8BA2      ; Zero bypasses movement, leaving 47 integrations.
29:8B8F   8   8   JSL $00D9AF       ; Apply velocity.
29:8B93   8   8   JSL $08CD5E       ; Query contact.
29:8B97   8   8   LDA $2B
29:8B99   8   8   BIT #$03
29:8B9B   8   8   BEQ $29:8BA1
29:8B9D   8   8   STZ $1A           ; A side hit zeroes vx.
29:8B9F   8   8   STZ $1B
29:8BA1   8   8   RTS
```

### 29:8BA2

Enter aim

```asm
; Source    M   X   Instruction       Interpretation
29:8BA2   8   8   LDA #$81
29:8BA4   8   8   STA $3A           ; Wing control $81.
29:8BA6   8   8   LDA #$07
29:8BA8   8   8   JSL $08C690       ; Install script 7.
29:8BAC   8   8   LDA #$06
29:8BAE   8   8   STA $03           ; Cursor 6.
29:8BB0   8   8   RTS
```

### 29:8BB1

Aim wait

```asm
; Source    M   X   Instruction       Interpretation
29:8BB1   8   8   LDA $09CC
29:8BB4   8   8   BIT #$1F
29:8BB6   8   8   BNE $29:8BBE
29:8BB8   8   8   LDA #$73
29:8BBA   8   8   JSL $00851E
29:8BBE   8   8   LDA $0F
29:8BC0   8   8   BMI $29:8BC3      ; Negative marker permits firing.
29:8BC2   8   8   RTS
```

### 29:8BC3

Acquire direction

```asm
; Source    M   X   Instruction       Interpretation
29:8BC3   8   8   LDA #$08
29:8BC5   8   8   JSL $08C690       ; Script 8.
29:8BC9   8   8   LDA #$10
29:8BCB   8   8   STA $33           ; Arm 16 ticks.
29:8BCD   8   8   LDA $00CB
29:8BD0   8   8   STA $1F53         ; Preserve three control bytes starting at $1F53.
29:8BD3   8   8   LDA $00CC
29:8BD6   8   8   STA $1F54
29:8BD9   8   8   LDA $00CD
29:8BDC   8   8   STA $1F55
29:8BDF   8   8   LDA #$FF
29:8BE1   8   8   STA $00CB         ; Write $FF to all three.
29:8BE4   8   8   STA $00CC
29:8BE7   8   8   STA $00CD
29:8BEA   8   8   JSR $8E75         ; Compute current heading.
29:8BED   8   8   LDA $11
29:8BEF   8   8   BIT #$40
29:8BF1   8   8   REP #$20
29:8BF3  16   8   BNE $29:8C0F      ; Select limits by facing.
29:8BF5  16   8   LDA $7F86
29:8BF8  16   8   AND #$01FF        ; Keep nine bits.
29:8BFB  16   8   CMP #$00E0
29:8BFE  16   8   BCC $29:8C05      ; Cap leftward heading at 224.
29:8C00  16   8   LDA #$00E0
29:8C03  16   8   BRA $29:8C27
```

### 29:8C05

Left minimum

```asm
; Source    M   X   Instruction       Interpretation
29:8C05  16   8   CMP #$0080
29:8C08  16   8   BCS $29:8C27      ; Keep angles at least 128.
29:8C0A  16   8   LDA #$0080
29:8C0D  16   8   BRA $29:8C27
```

### 29:8C0F

Right minimum

```asm
; Source    M   X   Instruction       Interpretation
29:8C0F  16   8   LDA $7F86
29:8C12  16   8   AND #$01FF
29:8C15  16   8   CMP #$0020
29:8C18  16   8   BCS $29:8C1F      ; Keep angles at least 32.
29:8C1A  16   8   LDA #$0020
29:8C1D  16   8   BRA $29:8C27
```

### 29:8C1F

Latch direction and start beam

```asm
; Source    M   X   Instruction       Interpretation
29:8C1F  16   8   CMP #$0080
29:8C22  16   8   BCC $29:8C27      ; Cap rightward heading at 128.
29:8C24  16   8   LDA #$0080
29:8C27  16   8   STA $3C           ; Save angle once.
29:8C29  16   8   SEP #$20
29:8C2B   8   8   JSR $8F74         ; Set controls, project, then transfer buffers.
29:8C2E   8   8   JSR $8E9C
29:8C31   8   8   JSR $8F19
29:8C34   8   8   LDA #$01
29:8C36   8   8   STA $08DF         ; Activate both channels.
29:8C39   8   8   STA $08E6
29:8C3C   8   8   LDA #$80
29:8C3E   8   8   TSB $1F3F         ; Set enable bit $80.
29:8C41   8   8   STZ $35           ; Clear cursor after the first control update.
29:8C43   8   8   LDA #$74
29:8C45   8   8   JSL $00851E
29:8C49   8   8   LDA #$08
29:8C4B   8   8   STA $03           ; Advance to 8.
29:8C4D   8   8   RTS
```

### 29:8C4E

Active beam

```asm
; Source    M   X   Instruction       Interpretation
29:8C4E   8   8   JSR $8F74         ; Update projection and buffers before decrementing.
29:8C51   8   8   JSR $8E9C
29:8C54   8   8   JSR $8F19
29:8C57   8   8   LDA #$01
29:8C59   8   8   STA $08DF
29:8C5C   8   8   STA $08E6
29:8C5F   8   8   LDA #$80
29:8C61   8   8   TSB $1F3F
29:8C64   8   8   DEC $33           ; Decrement counter.
29:8C66   8   8   BEQ $29:8C7C      ; Zero terminates before testing, leaving 15 possible checks.
29:8C68   8   8   LDA $0A62
29:8C6B   8   8   BNE $29:8C7B      ; Nonzero $0A62 blocks damage.
29:8C6D   8   8   JSR $8E45         ; Test current heading against retained direction.
29:8C70   8   8   BNE $29:8C7B      ; Reject when Z clear.
29:8C72   8   8   LDA #$02
29:8C74   8   8   STA $09FE         ; Supply damage 2.
29:8C77   8   8   JSL $08DBE4       ; Invoke player damage.
29:8C7B   8   8   RTS
```

### 29:8C7C

Beam completion

```asm
; Source    M   X   Instruction       Interpretation
29:8C7C   8   8   JSR $8EF6         ; Release controls.
29:8C7F   8   8   LDA #$01
29:8C81   8   8   STA $3A           ; Show wings and return to flight.
29:8C83   8   8   STZ $02
29:8C85   8   8   STZ $03
29:8C87   8   8   RTS
```

### 29:8C88

Stun setup

```asm
; Source    M   X   Instruction       Interpretation
29:8C88   8   8   LDX $03
29:8C8A   8   8   BNE $29:8CB4      ; Skip entry on later updates.
29:8C8C   8   8   LDA #$09
29:8C8E   8   8   JSL $08C690       ; Install script 9.
29:8C92   8   8   LDA $11
29:8C94   8   8   AND #$BF
29:8C96   8   8   ORA $1F2D
29:8C99   8   8   STA $11           ; Replace facing from $1F2D.
29:8C9B   8   8   LDA #$01
29:8C9D   8   8   STA $3A
29:8C9F   8   8   LDA #$86
29:8CA1   8   8   STA $3B           ; Wing $86.
29:8CA3   8   8   REP #$20
29:8CA5  16   8   STZ $1A           ; Stop both axes.
29:8CA7  16   8   STZ $1C
29:8CA9  16   8   SEP #$20
29:8CAB   8   8   LDA #$05
29:8CAD   8   8   STA $28           ; Keep row 5.
29:8CAF   8   8   LDA #$02
29:8CB1   8   8   STA $03
29:8CB3   8   8   RTS
```

### 29:8CB4

Stun threshold

```asm
; Source    M   X   Instruction       Interpretation
29:8CB4   8   8   LDA $34
29:8CB6   8   8   CMP #$1E
29:8CB8   8   8   BCC $29:8CBB      ; Exit strictly below 30 after recovery decrement.
29:8CBA   8   8   RTS
```

### 29:8CBB

Resume flight

```asm
; Source    M   X   Instruction       Interpretation
29:8CBB   8   8   STZ $02           ; Reset both state bytes.
29:8CBD   8   8   STZ $03
29:8CBF   8   8   RTS
```

### 29:8CC0

Defeat wrapper

```asm
; Source    M   X   Instruction       Interpretation
29:8CC0   8   8   LDX $3E
29:8CC2   8   8   JSR ($8CD0,X)     ; Dispatch by independent +$3E.
29:8CC5   8   8   LDA $3E
29:8CC7   8   8   CMP #$06
29:8CC9   8   8   BCS $29:8CCF      ; Post-call value at least six skips body submission.
29:8CCB   8   8   JML $00D859       ; Tail to presentation.
```

### 29:8CCF

Late defeat

```asm
; Source    M   X   Instruction       Interpretation
29:8CCF   8   8   RTL               ; No submission on this path.
```

### 29:8CD8

Enter defeat

```asm
; Source    M   X   Instruction       Interpretation
29:8CD8   8   8   LDA #$01
29:8CDA   8   8   STA $1F1D
29:8CDD   8   8   JSL $08DCDD       ; Request global defeat handling.
29:8CE1   8   8   JSR $8EF6         ; Release beam state.
29:8CE4   8   8   LDA $11
29:8CE6   8   8   AND #$BF
29:8CE8   8   8   ORA $1F2D
29:8CEB   8   8   STA $11           ; Copy facing.
29:8CED   8   8   LDA #$86
29:8CEF   8   8   STA $3B           ; Wing $86.
29:8CF1   8   8   LDA #$01
29:8CF3   8   8   STA $3A
29:8CF5   8   8   JSR $8DB9         ; Synchronize and retain wide X.
```

### 29:8CF8

Defeat motion setup

```asm
; Source    M   X   Instruction       Interpretation
29:8CF8   8  16   LDA #$09
29:8CFA   8  16   JSL $08C690       ; Install script 9.
29:8CFE   8  16   LDA $36
29:8D00   8  16   TSB $11           ; OR saved flags into current flags.
29:8D02   8  16   LDA #$40
29:8D04   8  16   STA $1E           ; Gravity step $40.
29:8D06   8  16   STZ $1F
29:8D08   8  16   REP #$20
29:8D0A  16  16   STZ $1A           ; Stop both axes.
29:8D0C  16  16   STZ $1C
29:8D0E  16  16   LDA #$D61B
29:8D11  16  16   STA $20           ; Shape $D61B.
29:8D13  16  16   SEP #$20
29:8D15   8  16   LDA #$02
29:8D17   8  16   STA $3E           ; Start fall state.
29:8D19   8  16   RTS
```

### 29:8D1A

Fall gate

```asm
; Source    M   X   Instruction       Interpretation
29:8D1A   8   8   JSL $2ABFCB       ; Run shared service on every update.
29:8D1E   8   8   LDA $02
29:8D20   8   8   BEQ $29:8D4E      ; Remain still while +$02 is zero.
29:8D22   8   8   JSL $00D919       ; Accelerate and move.
29:8D26   8   8   REP #$20
29:8D28  16   8   LDA #$FC00
29:8D2B  16   8   CMP $1C
29:8D2D  16   8   BCC $29:8D31      ; Unsigned clamp against $FC00 occurs after movement.
29:8D2F  16   8   STA $1C
29:8D31  16   8   SEP #$20
29:8D33   8   8   JSR $8DB9         ; Copy coordinates before contact correction.
```

### 29:8D36

Landing test

```asm
; Source    M   X   Instruction       Interpretation
29:8D36   8  16   JSL $08CD5E       ; Refresh terrain.
29:8D3A   8  16   LDA $2B
29:8D3C   8  16   BIT #$03
29:8D3E   8  16   BEQ $29:8D44
29:8D40   8  16   STZ $1A           ; Clear vx at a wall.
29:8D42   8  16   STZ $1B
29:8D44   8  16   BIT #$04
29:8D46   8  16   BEQ $29:8D4E      ; Require bit 2 for ground.
29:8D48   8  16   LDA #$04
29:8D4A   8  16   STA $3E           ; Enter wait and clear service latch.
29:8D4C   8  16   STZ $33
29:8D4E   8  16   RTS
```

### 29:8D4F

Wait for burst

```asm
; Source    M   X   Instruction       Interpretation
29:8D4F   8   8   JSL $2ABFCB
29:8D53   8   8   LDA $33
29:8D55   8   8   BEQ $29:8D60      ; Zero +$33 keeps waiting.
29:8D57   8   8   STZ $3A           ; Hide wing.
29:8D59   8   8   JSR $8DB9         ; Copy hidden state.
```

### 29:8D5C

Suppress body

```asm
; Source    M   X   Instruction       Interpretation
29:8D5C   8  16   LDA #$06
29:8D5E   8  16   STA $3E           ; Cursor six bypasses body submission.
29:8D60   8  16   RTS
```

### 29:8D61

Wait for completion

```asm
; Source    M   X   Instruction       Interpretation
29:8D61   8   8   JSL $2ABFCB
29:8D65   8   8   LDA $33
29:8D67   8   8   BMI $29:8D6A      ; Require bit 7 of +$33.
29:8D69   8   8   RTS
```

### 29:8D6A

Release both actors

```asm
; Source    M   X   Instruction       Interpretation
29:8D6A   8   8   REP #$30
29:8D6C  16  16   LDX $38
29:8D6E  16  16   STZ $0000,X       ; Clear wing header and state without rechecking the pointer.
29:8D71  16  16   STZ $0002,X
29:8D74  16  16   SEP #$30
29:8D76   8   8   JSL $08E2DF       ; Test rematch.
29:8D7A   8   8   BEQ $29:8D8B
29:8D7C   8   8   LDA #$FF
29:8D7E   8   8   STA $1FBF         ; Normal path writes $FF to $1FBF and 1 to $1F36.
29:8D81   8   8   LDA #$01
29:8D83   8   8   STA $1F36
29:8D86   8   8   JSL $00DB5C       ; Both paths release adult.
29:8D8A   8   8   RTS
```

### 29:8D8B

Rematch outcome

```asm
; Source    M   X   Instruction       Interpretation
29:8D8B   8   8   JSL $08E2F1       ; Call rematch service.
29:8D8F   8   8   LDA #$01
29:8D91   8   8   TSB $1FD9         ; Also set bit 0 in $1FD9.
29:8D94   8   8   BRA $29:8D86
```

### 08:E2F1

Shared rematch result

```asm
; Source    M   X   Instruction       Interpretation
08:E2F1   8   8   LDA $8846
08:E2F4   8   8   JSL $008457
08:E2F8   8   8   LDA #$01
08:E2FA   8   8   STA $1FB4         ; Set $1FB4 to 1.
08:E2FD   8   8   LDA #$80
08:E2FF   8   8   STA $1F36         ; Set $1F36 to $80.
08:E302   8   8   RTL
```

### 29:8D96

Recovery check

```asm
; Source    M   X   Instruction       Interpretation
29:8D96   8   8   LDA $34
29:8D98   8   8   BNE $29:8D9B      ; A zero counter is idle.
29:8D9A   8   8   RTS
```

### 29:8D9B

Recovery terminal update

```asm
; Source    M   X   Instruction       Interpretation
29:8D9B   8   8   DEC A
29:8D9C   8   8   STA $34           ; Store decremented value.
29:8D9E   8   8   BNE $29:8DA9      ; Nonzero selects flashing.
29:8DA0   8   8   LDA $36
29:8DA2   8   8   TSB $11
29:8DA4   8   8   LDA #$16
29:8DA6   8   8   STA $28           ; Restore row $16.
29:8DA8   8   8   RTS
```

### 29:8DA9

Recovery flags

```asm
; Source    M   X   Instruction       Interpretation
29:8DA9   8   8   LDA $36
29:8DAB   8   8   TSB $11           ; Restore saved bits.
29:8DAD   8   8   LDA $09CB
29:8DB0   8   8   BIT #$02
29:8DB2   8   8   BEQ $29:8DB8      ; Skip masking if global bit 1 is clear.
29:8DB4   8   8   LDA #$0E
29:8DB6   8   8   TRB $11           ; Otherwise clear bits $0E.
29:8DB8   8   8   RTS
```

### 29:8DB9

Parent writes to wing

```asm
; Source    M   X   Instruction       Interpretation
29:8DB9   8   8   REP #$30
29:8DBB  16  16   LDX $38           ; Use saved small-slot address.
29:8DBD  16  16   LDA $05
29:8DBF  16  16   STA $0005,X       ; Copy integer coordinates.
29:8DC2  16  16   LDA $08
29:8DC4  16  16   STA $0008,X
29:8DC7  16  16   SEP #$20
29:8DC9   8  16   LDA $3A
29:8DCB   8  16   AND #$7F
29:8DCD   8  16   STA $0003,X       ; Visibility receives the low seven bits.
29:8DD0   8  16   LDA $3B
29:8DD2   8  16   BEQ $29:8DD9      ; Zero means no command.
29:8DD4   8  16   STA $000B,X       ; Queue command then consume body latch.
29:8DD7   8  16   STZ $3B
29:8DD9   8  16   LDA $3A
29:8DDB   8  16   BPL $29:8DDD      ; Zero displacement reaches the same flags copy on either outcome.
29:8DDD   8  16   LDA $11
29:8DDF   8  16   STA $0011,X       ; Copy full flags.
29:8DE2   8  16   SEP #$20          ; SEP affects only M, leaving X16.
29:8DE4   8  16   RTS
```

### 29:8DE5

Scatter allocation

```asm
; Source    M   X   Instruction       Interpretation
29:8DE5   8   8   SEP #$20
29:8DE7   8   8   REP #$10
29:8DE9   8  16   JSL $00DB1C       ; Request a projectile.
29:8DED   8  16   BNE $29:8E0C      ; Failure skips every slot write.
29:8DEF   8  16   INC $0000,X
29:8DF2   8  16   LDA #$23
29:8DF4   8  16   STA $000A,X       ; Type $23 in the projectile table with parameter zero.
29:8DF7   8  16   STZ $000B,X
29:8DFA   8  16   STZ $0001,X
29:8DFD   8  16   REP #$20
29:8DFF  16  16   STZ $0002,X       ; Clear both substate bytes.
29:8E02  16  16   LDA $05
29:8E04  16  16   STA $0005,X       ; Copy integer coordinates.
29:8E07  16  16   LDA $08
29:8E09  16  16   STA $0008,X
29:8E0C  16  16   SEP #$30          ; Restore M8/X8.
29:8E0E   8   8   RTS
```

### 29:8E0F

Scatter left motion

```asm
; Source    M   X   Instruction       Interpretation
29:8E0F   8   8   LDA $11
29:8E11   8   8   BIT #$40
29:8E13   8   8   BNE $29:8E1B      ; Select right branch via bit 6.
29:8E15   8   8   JSL $00D957       ; Subtract horizontal acceleration.
29:8E19   8   8   BRA $29:8E1F
```

### 29:8E1B

Scatter motion and contact

```asm
; Source    M   X   Instruction       Interpretation
29:8E1B   8   8   JSL $00D974       ; Add horizontal acceleration.
29:8E1F   8   8   JSL $08CD5E       ; Refresh contact after movement.
29:8E23   8   8   LDA $2B
29:8E25   8   8   BIT #$03
29:8E27   8   8   BEQ $29:8E3A      ; Either side hit resets vx.
29:8E29   8   8   REP #$20
29:8E2B  16   8   STZ $1A
29:8E2D  16   8   LDA #$FE80
29:8E30  16   8   STA $1C           ; Reset vy to $FE80.
29:8E32  16   8   SEP #$20
29:8E34   8   8   LDA $11
29:8E36   8   8   EOR #$40
29:8E38   8   8   STA $11           ; Flip facing.
29:8E3A   8   8   LDA $2B
29:8E3C   8   8   BIT #$0C
29:8E3E   8   8   BEQ $29:8E44      ; Vertical contact then cancels vy.
29:8E40   8   8   STZ $1C
29:8E42   8   8   STZ $1D
29:8E44   8   8   RTS
```

### 29:8E45

Beam interval

```asm
; Source    M   X   Instruction       Interpretation
29:8E45   8   8   SEP #$20
29:8E47   8   8   JSR $8E75         ; Recompute player heading.
29:8E4A   8   8   REP #$20
29:8E4C  16   8   LDA $7F86
29:8E4F  16   8   CMP #$0100
29:8E52  16   8   BCS $29:8E70      ; Reject at or above 256.
29:8E54  16   8   SEP #$20
29:8E56   8   8   STA $0000
29:8E59   8   8   LDA $3C
29:8E5B   8   8   AND #$FF
29:8E5D   8   8   SEC
29:8E5E   8   8   SBC #$04
29:8E60   8   8   CMP $0000
29:8E63   8   8   BCS $29:8E70      ; Reject headings at or below stored angle minus four.
29:8E65   8   8   CLC
29:8E66   8   8   ADC #$08
29:8E68   8   8   CMP $0000
29:8E6B   8   8   BCC $29:8E70      ; Reject above angle plus four.
29:8E6D   8   8   SEP #$22          ; Return Z set on success.
29:8E6F   8   8   RTS
```

### 29:8E70

Beam miss

```asm
; Source    M   X   Instruction       Interpretation
29:8E70   8   8   SEP #$20
29:8E72   8   8   REP #$02          ; Force Z clear even after an equal comparison.
29:8E74   8   8   RTS
```

### 29:8E75

Heading request

```asm
; Source    M   X   Instruction       Interpretation
29:8E75   8   8   REP #$20
29:8E77  16   8   SEP #$10
29:8E79  16   8   LDA $09DD
29:8E7C  16   8   SEC
29:8E7D  16   8   SBC $05
29:8E7F  16   8   STA $7F80         ; Player minus adult X.
29:8E82  16   8   LDA $09E0
29:8E85  16   8   SEC
29:8E86  16   8   SBC $08
29:8E88  16   8   STA $7F83         ; Player minus adult Y.
29:8E8B  16   8   SEP #$20
29:8E8D   8   8   STZ $7F82         ; Clear extension bytes.
29:8E90   8   8   STZ $7F85
29:8E93   8   8   LDA #$02
29:8E95   8   8   LDY #$1F
29:8E97   8   8   JSL $7E2683       ; Call WRAM service with A=2 and Y=$1F.
29:8E9B   8   8   RTS
```

### 29:8E9C

Projection inputs

```asm
; Source    M   X   Instruction       Interpretation
29:8E9C   8   8   REP #$20
29:8E9E  16   8   SEP #$10
29:8EA0  16   8   LDA #$0080
29:8EA3  16   8   SEC
29:8EA4  16   8   SBC $3C
29:8EA6  16   8   AND #$01FF
29:8EA9  16   8   STA $7F8C         ; Store (128 minus angle) modulo 512 twice.
29:8EAC  16   8   STA $7F8F
29:8EAF  16   8   LDA #$0F00
29:8EB2  16   8   STA $7F92         ; Supply $0F00.
29:8EB5  16   8   LDA $1E5D
29:8EB8  16   8   STA $7F80         ; Store camera coordinates.
29:8EBB  16   8   LDA $1E60
29:8EBE  16   8   STA $7F83
29:8EC1  16   8   LDA $11
29:8EC3  16   8   BIT #$0040
29:8EC6  16   8   BNE $29:8ECD      ; Right side chooses +6, left side -20.
29:8EC8  16   8   LDA #$FFEC
29:8ECB  16   8   BRA $29:8ED0
```

### 29:8ECD

Beam origin

```asm
; Source    M   X   Instruction       Interpretation
29:8ECD  16   8   LDA #$0006
29:8ED0  16   8   CLC
29:8ED1  16   8   ADC $05
29:8ED3  16   8   STA $7F86         ; Apply side offset to X.
29:8ED6  16   8   LDA $08
29:8ED8  16   8   CLC
29:8ED9  16   8   ADC #$0006
29:8EDC  16   8   STA $7F89         ; Origin Y is body Y plus six.
29:8EDF  16   8   SEP #$20
29:8EE1   8   8   LDX #$12
29:8EE3   8   8   STZ $7F82,X       ; Clear extension bytes at stride three.
29:8EE6   8   8   DEX
29:8EE7   8   8   DEX
29:8EE8   8   8   DEX
29:8EE9   8   8   BPL $29:8EE3
29:8EEB   8   8   LDA #$02
29:8EED   8   8   LDY #$22
29:8EEF   8   8   JSL $7E2683       ; Request projection with Y=$22.
29:8EF3   8   8   SEP #$30          ; Restore byte widths.
29:8EF5   8   8   RTS
```

### 29:8EF6

Release beam controls

```asm
; Source    M   X   Instruction       Interpretation
29:8EF6   8   8   STZ $08DF         ; Clear channel enables and control bytes.
29:8EF9   8   8   STZ $08E6
29:8EFC   8   8   STZ $00C5
29:8EFF   8   8   STZ $00C6
29:8F02   8   8   STZ $00C8
29:8F05   8   8   STZ $00C9
29:8F08   8   8   STZ $00CA
29:8F0B   8   8   LDA #$FF
29:8F0D   8   8   STA $2126
29:8F10   8   8   STZ $2127
29:8F13   8   8   LDA #$80
29:8F15   8   8   TRB $1F3F         ; Clear bit 7 of $1F3F.
29:8F18   8   8   RTS
```

### 29:8F19

Buffer selection

```asm
; Source    M   X   Instruction       Interpretation
29:8F19   8   8   PHP
29:8F1A   8   8   PHB
29:8F1B   8   8   REP #$30
29:8F1D  16  16   LDA $09CC
29:8F20  16  16   BIT #$0001
29:8F23  16  16   BNE $29:8F4B      ; Odd parity selects alternate pair.
29:8F25  16  16   LDX #$6800
29:8F28  16  16   LDY #$E000
29:8F2B  16  16   LDA #$00E1
29:8F2E  16  16   MVN $00,$7F       ; Copy 226 bytes per buffer to $7F:E000 and $7F:E100.
29:8F31  16  16   LDX #$6900
29:8F34  16  16   LDY #$E100
29:8F37  16  16   LDA #$00E1
29:8F3A  16  16   MVN $00,$7F
29:8F3D  16  16   LDX #$D633
29:8F40  16  16   LDY #$095C
29:8F43  16  16   LDA #$000D
29:8F46  16  16   MVN $06,$00       ; Copy 14 control bytes to $00:095C.
29:8F49  16  16   BRA $29:8F6F
```

### 29:8F4B

Alternate pair and return

```asm
; Source    M   X   Instruction       Interpretation
29:8F4B  16  16   LDX #$6800
29:8F4E  16  16   LDY #$E200
29:8F51  16  16   LDA #$00E1
29:8F54  16  16   MVN $00,$7F       ; Alternate destinations $7F:E200 and $7F:E300.
29:8F57  16  16   LDX #$6900
29:8F5A  16  16   LDY #$E300
29:8F5D  16  16   LDA #$00E1
29:8F60  16  16   MVN $00,$7F
29:8F63  16  16   LDX #$D641
29:8F66  16  16   LDY #$095C
29:8F69  16  16   LDA #$000D
29:8F6C  16  16   MVN $06,$00       ; Copy alternate control descriptor.
29:8F6F  16  16   SEP #$30
29:8F71   8   8   PLB               ; Restore DB.
29:8F72   8   8   PLP               ; Restore original processor status.
```

### 29:8F73

Restored byte context

```asm
; Source    M   X   Instruction       Interpretation
29:8F73   8   8   RTS               ; Return to beam code.
```

### 29:8F74

Beam control cycling

```asm
; Source    M   X   Instruction       Interpretation
29:8F74   8   8   STZ $00C5
29:8F77   8   8   STZ $00C6
29:8F7A   8   8   LDA #$20
29:8F7C   8   8   STA $00C8
29:8F7F   8   8   STZ $212A
29:8F82   8   8   STZ $1FAA
29:8F85   8   8   STZ $212B
29:8F88   8   8   STZ $1FAB
29:8F8B   8   8   LDA #$10
29:8F8D   8   8   STA $00C9
29:8F90   8   8   LDA #$17
29:8F92   8   8   STA $00CA
29:8F95   8   8   LDX $35           ; Load a byte cursor.
29:8F97   8   8   LDA $D64F,X
29:8F9A   8   8   STA $00CB         ; Write three control bytes from the current triplet.
29:8F9D   8   8   LDA $D650,X
29:8FA0   8   8   STA $00CC
29:8FA3   8   8   LDA $D651,X
29:8FA6   8   8   STA $00CD
29:8FA9   8   8   INX
29:8FAA   8   8   INX
29:8FAB   8   8   INX
29:8FAC   8   8   CPX #$15
29:8FAE   8   8   BCC $29:8FB2      ; Advance three and wrap at $15.
29:8FB0   8   8   LDX #$00
29:8FB2   8   8   STX $35           ; Retain the next cursor.
29:8FB4   8   8   LDA #$17
29:8FB6   8   8   STA $212E
29:8FB9   8   8   STA $1FA8
29:8FBC   8   8   STZ $212F
29:8FBF   8   8   STZ $1FA9
29:8FC2   8   8   RTS
```

### 80:D018

Small-slot dispatch

```asm
; Source    M   X   Instruction       Interpretation
80:D018   8   8   LDA $0A
80:D01A   8   8   ASL A
80:D01B   8   8   TAX
80:D01C   8   8   JSR ($F653,X)     ; Indexed call uses the small-slot table.
```

### 80:F72B

Wing bridge

```asm
; Source    M   X   Instruction       Interpretation
80:F72B   8   8   JSL $03EAC3       ; Common small effect handler.
80:F72F   8   8   RTS
```

### 03:EAC3

Wing first tick

```asm
; Source    M   X   Instruction       Interpretation
03:EAC3   8   8   LDA $01
03:EAC5   8   8   BNE $03:EB03      ; Existing slots skip initialization.
03:EAC7   8   8   INC $01
03:EAC9   8   8   LDA $0B
03:EACB   8   8   STZ $0B           ; Consume preset $21.
03:EACD   8   8   ASL A
03:EACE   8   8   ASL A             ; Four-byte descriptor offset $84.
03:EACF   8   8   TAY
03:EAD0   8   8   LDA $E7EF,Y       ; Read descriptor index.
03:EAD3   8   8   TAX
03:EAD4   8   8   LDA #$02
03:EAD6   8   8   STA $7F82FE
03:EADA   8   8   LDA $7F8200,X
03:EADE   8   8   STA $18
03:EAE0   8   8   LDA $11
03:EAE2   8   8   BIT #$0E
03:EAE4   8   8   BNE $03:EAF2      ; Keep nonzero flag bits when already set.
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
03:EAFF   8   8   JML $08C690       ; Install initial script without advancing.
```

### 03:EB03

Child substate

```asm
; Source    M   X   Instruction       Interpretation
03:EB03   8   8   LDX $02
03:EB05   8   8   JMP ($EB08,X)     ; Byte cursor +$02 selects a program-bank word.
```

### 03:EC92

Wing owner check

```asm
; Source    M   X   Instruction       Interpretation
03:EC92   8   8   SEP #$20
03:EC94   8   8   REP #$10
03:EC96   8  16   LDX $0C           ; Load parent address as X16.
03:EC98   8  16   LDA $0000,X
03:EC9B   8  16   BNE $03:ECA1      ; Test only active byte.
03:EC9D   8  16   JML $00DB5C       ; Release if zero.
```

### 03:ECA1

Consume wing command

```asm
; Source    M   X   Instruction       Interpretation
03:ECA1   8   8   SEP #$10
03:ECA3   8   8   LDA $0B
03:ECA5   8   8   BEQ $03:ECB1      ; No command selects ordinary advance.
03:ECA7   8   8   AND #$7F          ; Mask off high bit.
03:ECA9   8   8   JSL $08C690       ; Install script.
03:ECAD   8   8   STZ $0B
03:ECAF   8   8   BRA $03:ECB5      ; Skip advancement this update.
```

### 03:ECB1

Wing visibility

```asm
; Source    M   X   Instruction       Interpretation
03:ECB1   8   8   JSL $08C673       ; Advance without command.
03:ECB5   8   8   LDA $03
03:ECB7   8   8   BNE $03:ECBA      ; Submit only when visibility byte is nonzero.
03:ECB9   8   8   RTL
```

### 03:ECBA

Show wing

```asm
; Source    M   X   Instruction       Interpretation
03:ECBA   8   8   JML $00D859       ; Tail to common presentation.
```

### 80:D1BA

Projectile dispatch

```asm
; Source    M   X   Instruction       Interpretation
80:D1BA   8   8   LDA $0A
80:D1BC   8   8   ASL A
80:D1BD   8   8   TAX
80:D1BE   8   8   JMP ($FA37,X)     ; The $23 selector indexes $FA37.
```

### 80:FB47

Scatter bridge

```asm
; Source    M   X   Instruction       Interpretation
80:FB47   8   8   JSL $29C8B0       ; Enter scatter handler.
80:FB4B   8   8   RTS
```

### 29:C8B0

Scatter projectile entry

```asm
; Source    M   X   Instruction       Interpretation
29:C8B0   8   8   LDX $01
29:C8B2   8   8   JMP ($C8B5,X)     ; Choose initialization or live motion.
```

### 29:C8B9

Scatter initialization

```asm
; Source    M   X   Instruction       Interpretation
29:C8B9   8   8   LDA $7F8273
29:C8BD   8   8   STA $18
29:C8BF   8   8   LDA $7F8373
29:C8C3   8   8   STA $11
29:C8C5   8   8   STA $37           ; Save starting flags.
29:C8C7   8   8   LDA #$04
29:C8C9   8   8   STA $12
29:C8CB   8   8   LDA #$03
29:C8CD   8   8   STA $28           ; Row 3.
29:C8CF   8   8   LDA #$02
29:C8D1   8   8   STA $26           ; Contact value 2.
29:C8D3   8   8   LDA #$FF
29:C8D5   8   8   STA $27
29:C8D7   8   8   STA $30           ; Set +$27 and +$30 to $FF.
29:C8D9   8   8   REP #$20
29:C8DB  16   8   LDA #$E16D
29:C8DE  16   8   STA $20
29:C8E0  16   8   STZ $1A
29:C8E2  16   8   LDA #$FE00
29:C8E5  16   8   STA $1C           ; Start with vy $FE00.
29:C8E7  16   8   SEP #$20
29:C8E9   8   8   LDA #$69
29:C8EB   8   8   STA $16
29:C8ED   8   8   LDA #$00
29:C8EF   8   8   JSL $08C690
29:C8F3   8   8   STZ $3A           ; Zero secondary counter.
29:C8F5   8   8   LDA #$02
29:C8F7   8   8   STA $01
29:C8F9   8   8   STA $02           ; Set phase and state to two.
29:C8FB   8   8   STZ $03
29:C8FD   8   8   RTL
```

### 29:C8FE

Scatter retirement

```asm
; Source    M   X   Instruction       Interpretation
29:C8FE   8   8   JSL $00D813
29:C902   8   8   BCC $29:C908      ; Carry clear continues.
29:C904   8   8   JML $00DB67       ; Otherwise release via $00:DB67.
```

### 29:C908

Scatter motion

```asm
; Source    M   X   Instruction       Interpretation
29:C908   8   8   LDA $3A
29:C90A   8   8   INC A
29:C90B   8   8   STA $3A           ; Increment counter.
29:C90D   8   8   AND #$0F
29:C90F   8   8   BNE $29:C94D      ; Only multiples of 16 request a secondary small slot.
29:C911   8   8   REP #$10
29:C913   8  16   JSL $00DA97
29:C917   8  16   BNE $29:C94D      ; Allocation failure skips the spawn.
29:C919   8  16   INC $0000,X
29:C91C   8  16   LDA #$10
29:C91E   8  16   STA $000A,X       ; Type $10 in the small pool.
29:C921   8  16   LDA #$23
29:C923   8  16   STA $000B,X       ; This $23 is a preset, independent of projectile ID.
29:C926   8  16   LDA $11
29:C928   8  16   AND #$F1
29:C92A   8  16   STA $0011,X
29:C92D   8  16   STZ $0001,X
29:C930   8  16   LDA #$10
29:C932   8  16   STA $0002,X       ; Child state $10, distinct from the wing.
29:C935   8  16   STZ $0003,X
29:C938   8  16   REP #$20
29:C93A  16  16   LDA $05
29:C93C  16  16   STA $0005,X
29:C93F  16  16   LDA $08
29:C941  16  16   STA $0008,X
29:C944  16  16   LDA #$FF00
29:C947  16  16   STA $001C,X       ; Child vy $FF00.
29:C94A  16  16   STZ $001A,X
29:C94D  16  16   SEP #$30
29:C94F   8   8   JSL $00D9AF       ; Move the original projectile.
29:C953   8   8   JSL $08D752       ; Contact then submission.
29:C957   8   8   JML $00D859
```

### 2A:BFCB

Shared defeat dispatch

```asm
; Source    M   X   Instruction       Interpretation
2A:BFCB   8   8   LDA #$7F
2A:BFCD   8   8   STA $1F4F         ; Write $7F globally.
2A:BFD0   8   8   LDX $02
2A:BFD2   8   8   JMP ($BFD5,X)     ; Index by +$02.
```

### 2A:BFDB

Shared startup dispatch

```asm
; Source    M   X   Instruction       Interpretation
2A:BFDB   8   8   LDX $03
2A:BFDD   8   8   JSR ($BFE3,X)     ; Index by +$03.
2A:BFE0   8   8   JMP $C158         ; Continue to shared presentation.
```

### 2A:BFE7

Shared preparation

```asm
; Source    M   X   Instruction       Interpretation
2A:BFE7   8   8   JSL $2AC082       ; Run common setup.
2A:BFEB   8   8   LDA #$F6
2A:BFED   8   8   LDY #$03
2A:BFEF   8   8   JSL $0084FB
2A:BFF3   8   8   LDA #$3C
2A:BFF5   8   8   STA $34           ; Arm 60 on the initial call.
2A:BFF7   8   8   LDA #$02
2A:BFF9   8   8   STA $03           ; Select countdown for later calls.
2A:BFFB   8   8   RTS
```

### 2A:BFFC

Shared motion gate

```asm
; Source    M   X   Instruction       Interpretation
2A:BFFC   8   8   DEC $34           ; Decrement on later calls only.
2A:BFFE   8   8   BNE $2A:C00A      ; Return while nonzero.
2A:C000   8   8   JSL $2AC0AE
2A:C004   8   8   LDA #$02
2A:C006   8   8   STA $02           ; Set +$02 to 2 on expiry, enabling motion on that call.
2A:C008   8   8   STZ $03
2A:C00A   8   8   RTS
```

### 2A:C00B

Shared second phase

```asm
; Source    M   X   Instruction       Interpretation
2A:C00B   8   8   LDX $03
2A:C00D   8   8   JMP ($C010,X)     ; Index by +$03 again.
```

### 2A:C016

Request event

```asm
; Source    M   X   Instruction       Interpretation
2A:C016   8   8   LDA #$93
2A:C018   8   8   XBA
2A:C019   8   8   LDA #$A8
2A:C01B   8   8   LDX #$20
2A:C01D   8   8   JSL $0081AC       ; Schedule service.
2A:C021   8   8   LDA #$02
2A:C023   8   8   STA $03           ; Select event wait.
2A:C025   8   8   LDA #$01
2A:C027   8   8   STA $35           ; Write 1 to +$35.
2A:C029   8   8   JMP $C158
```

### 2A:C02C

Burst signal

```asm
; Source    M   X   Instruction       Interpretation
2A:C02C   8   8   LDA $0058
2A:C02F   8   8   CMP #$05
2A:C031   8   8   BNE $2A:C04B      ; Require $0058 equal to five.
2A:C033   8   8   LDA $1EAA
2A:C036   8   8   BEQ $2A:C03D
2A:C038   8   8   LDA #$02
2A:C03A   8   8   TRB $00C1
2A:C03D   8   8   LDA #$01
2A:C03F   8   8   STA $33           ; Write 1 to +$33.
2A:C041   8   8   LDA #$04
2A:C043   8   8   STA $03           ; Select negative wait.
2A:C045   8   8   LDA #$29
2A:C047   8   8   JML $00851E
```

### 2A:C04B

Other service values

```asm
; Source    M   X   Instruction       Interpretation
2A:C04B   8   8   CMP #$03
2A:C04D   8   8   BCS $2A:C052      ; Values below three also call $C0DC.
2A:C04F   8   8   JSR $C0DC
2A:C052   8   8   JMP $C12A
```

### 2A:C055

Final hold

```asm
; Source    M   X   Instruction       Interpretation
2A:C055   8   8   LDA $0058
2A:C058   8   8   BPL $2A:C064      ; Wait for negative $0058.
2A:C05A   8   8   LDA #$3C
2A:C05C   8   8   STA $34           ; Arm 60.
2A:C05E   8   8   LDA #$04
2A:C060   8   8   STA $02           ; Switch to final countdown.
2A:C062   8   8   STZ $03
2A:C064   8   8   RTL
```

### 2A:C065

Completion signal

```asm
; Source    M   X   Instruction       Interpretation
2A:C065   8   8   DEC $34
2A:C067   8   8   BNE $2A:C081      ; Wait until timer expires.
2A:C069   8   8   LDA $09FF
2A:C06C   8   8   AND #$7F
2A:C06E   8   8   BEQ $2A:C07D      ; Player low-seven HP zero skips horizontal lock update.
2A:C070   8   8   REP #$20
2A:C072  16   8   LDA $1E5D
2A:C075  16   8   STA $1E70
2A:C078  16   8   STA $1E6E
2A:C07B  16   8   SEP #$20
2A:C07D   8   8   LDA #$FF
2A:C07F   8   8   STA $33           ; Signal completion with $FF.
2A:C081   8   8   RTL
```

### 80:FDD1

Bank $80 trampoline

```asm
; Source    M   X   Instruction       Interpretation
80:FDD1   8   8   JSL $298820       ; Long call into bank $29.
80:FDD5   8   8   RTS               ; Return to the pool caller.
```

## Sources

- `docs/bosses/review/X2-MorphMoth.md`
- `docs/bosses/encounters/X2-MorphMoth.md`
- `docs/bosses/review/morph-moth/README.md`
- `tools/parity/native_notes/x2-morph-moth.json`
- `XSharp.Bosses.X2/Controllers/MorphMothControl.cs`
- `XSharp.Bosses.X2/MorphMoth.cs`
- `XSharp.Bosses.X2/Controllers/MorphMothProjectile.cs`
- `XSharp.Bosses.X2/MorphMothShot.cs`
- `XSharp.Tests/X2MorphMothControlTests.cs`
- `XSharp.LevelSandbox/Assets/Levels/X2/01.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X2/12.xlevel`

## Open questions

- The native actor and wing requests do not guard the end pointer. Static flow does not show that exhaustion occurs. The projectile and secondary small-slot requests do branch on failure.
- MorphMothControl exposes Loading, while MorphMoth.OnThink does not supply the loader busy byte. XSharp keeps one managed body and a wing animation layer. Its pose handler sets age zero and the ordinary layer update advances age, whereas the linked native child skips advancement when consuming a command. Relative scheduler timing needs a trace.
- On an uninterrupted fall, $2A:BFE7 initializes 60 and the next 60 calls decrement before movement starts. The host uses ++defeatDelay >= 60, DeathBurst on DeathWait and an explosion completion signal. Verify the first moving tick, $0058 transitions and the terminal 60 ticks in both rooms.
- No emulator run. The WRAM geometry service, global loader completion, collision internals, buffer effects and contact immunity mapping remain unverified at runtime. The static control paths do not establish encounter parity.
