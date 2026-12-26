# X3 — Bit projectile $2A in the $1318 pool

X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. The direct placement family is undefined for $F8D8. Stage types 3/$46 in stages $01..$08 can dispatch the Bit controller via $80:FABB, subject to encounter admission. Its throw and dash helpers allocate projectile $2A, distinct from the $1818 pool's $2A at $02:FCD1. The controller selects ring, dash flame or fireball by raw +$37 offsets $00, $02 or $04 before reading main mode +$01. Bank $80 mirrors the same program bytes in $00. All indexed jump and call tables below use unscaled even offsets into program-bank words after the initial doubled ID. The ordinary projectile scan precedes the type 3 scan in the reviewed scheduler path. Distinguish current owner fields from the global mode snapshot, and count timer changes in handler calls.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Projectile D | +$00 | 1 | Slot status. Allocation requires the +$00 word zero, then the parent increments the low byte. Scan bases $1318 to $14D8 step $40. | `02:D8E3`, `07:9450`, `80:DC61`, `80:DC83` |
| Projectile D | +$01 | 1 | Even mode. Zero initializes, four deletes, two and offsets six through ten run the active path. | `39:AA8F`, `39:AAA2`, `39:AC73`, `39:AC7A`, `39:ACE0` |
| Projectile D | +$02 | 1 | Flame offsets zero and two alias the owner-follow step. Fireball zero holds and two moves. | `39:ACB8`, `39:AD5B`, `39:AD7E` |
| Projectile D | +$03 | 1 | Ring step offsets 0, 2, 4, 6, 8 and 10 select formation, departure, drop, bounce, capture and cancellation. | `39:AB11`, `39:AB30`, `39:AB53`, `39:AB70`, `39:ABC5`, `39:ABC0` |
| Projectile D | +$05 | 2 | Integer X following fraction +$04. Ring and fireball spawn at owner X. Flame continuously copies X. Capture samples player X once. | `39:AADB`, `39:AD3E`, `39:ADEF`, `39:ABDC` |
| Projectile D | +$08 | 2 | Integer Y following fraction +$07. Launch at owner Y minus 24 except the flame. Capture adds an independent offset to player Y. | `39:AABB`, `39:AD12`, `39:ADF4`, `39:AC37` |
| Projectile D | +$0A | 1 | Projectile ID $2A indexes $F8D8 before the internal variant dispatch. | `07:9455`, `80:DCB9` |
| Projectile D | +$0E | 1 | Display eligibility. Fireball travel checks it before refreshing it. A prior $81 ordinarily becomes one after the scanner clears bit 7. | `80:DCB7`, `39:ADDF`, `39:AD60` |
| Projectile D | +$0F | 1 | Ring waits for sequence bit 7 before moving. The common tail advances it after the selected step. | `39:AB2A`, `39:AB1A` |
| Projectile D | +$11 | 1 | Inherited attribute byte. Facing bit 6 selects positive horizontal movement when set. | `07:9468`, `39:AABD`, `39:AABF`, `39:AD14`, `39:AD16` |
| Projectile D | +$12 | 1 | Display selector four on all variants. | `39:AAA6`, `39:AC91`, `39:ACF7` |
| Projectile D | +$1A | 2 | Signed X velocity, units of 1/256 pixel per movement call. Wall and floor reversals negate the word. | `39:AAD2`, `39:AB6A`, `39:ABB6`, `39:AD33`, `39:ADB4`, `39:ADD6` |
| Projectile D | +$1C | 2 | Signed Y velocity subtracted from Y. Ring drop $FE00 moves down two. Capture reuses this as signed integer drift starting at four. | `39:AAE5`, `39:AB77`, `39:ABE6`, `39:AC2A`, `39:ADBA`, `39:ADDB` |
| Projectile D | +$1E | 2 | Signed accumulated ring offset during capture, in whole pixels. | `39:ABE8`, `39:AC2F`, `39:AC31` |
| Projectile D | +$20 | 2 | Descriptor pointer in DBR $06. Ring $F0C9, flame $F0D3, fireball $F0D7. | `39:AAE0`, `39:ACA4`, `39:AD43` |
| Projectile D | +$22 | 4 | Previous integer X and Y recorded by the regular scan only. | `80:DCAD`, `80:DCB1`, `80:DC89` |
| Projectile D | +$26 | 1 | Contact damage zero, three or four. On the player branch $04:CD70 directs zero to $04:CD65, returning one without damage. | `39:AAAA`, `39:AC95`, `39:ACFB`, `39:AB37` |
| Projectile D | +$27 | 1 | HP initialized to 16, three or four respectively. | `39:AAAE`, `39:AC97`, `39:ACFD` |
| Projectile D | +$28 | 1 | Allocator default three becomes two in shared creation. Flame overwrites it with $0D and runs the weapon scan. | `02:D8FC`, `07:945A`, `39:AC9B`, `39:ACBD` |
| Projectile D | +$2B | 1 | Terrain bits 0 and 1 indicate side contact, bit 2 the floor. | `39:AB4B`, `39:AB5C`, `39:ABA8` |
| Projectile D | +$34 | 1 | Cached low byte of the live owner cycle, read through the +$38 link. | `39:AAF3`, `39:AAF6`, `39:AB07` |
| Projectile D | +$36 | 1 | Ring escape window countdown, or fireball steering decisions remaining. Each starts at 30. | `39:ABC9`, `39:AC46`, `39:AC52`, `39:AD7A`, `39:AD97` |
| Projectile D | +$37 | 1 | Variant offset. Even throw cycles use zero, dash two, odd throw cycles four. | `07:942F`, `07:9449`, `07:9436`, `39:AA84` |
| Projectile D | +$38 | 2 | Owner direct page stored by TDC, then used as a 16-bit low-WRAM index. No generation check appears here. | `07:946D`, `07:946E`, `39:AAB2`, `39:AAF1`, `39:ADEA`, `39:AD09` |
| Projectile D | +$3A | 1 | Bounce contact suppression count, normally cleared. Fireball uses this as hold 20, then intervals four or 16. | `39:AB55`, `39:AB84`, `39:AD49`, `39:AD76`, `39:AD9B`, `39:ADA7` |
| Projectile D | +$3C | 1 | Five-bit direction. Word initialization also clears +$3D. Travel updates only the low byte. | `39:AD21`, `39:AD2E`, `39:ADA1`, `39:ADCC` |
| Projectile D | +$3D | 1 | Ring count of updates with a nonzero input edge word, one increment maximum per call. | `39:ABCB`, `39:AC44`, `39:AC4A`, `39:AC54` |
| Projectile D | +$3E | 1 | Bounce side counter. The second decrement from initial one underflows to $FF. | `39:AB74`, `39:ABBA`, `39:ABBC` |
| Bit owner D | +$3B | 1 | Throw cycle incremented after the final jump. Its low bit also invalidates a live ring. | `07:92FC`, `07:9429`, `39:AAF3` |
| Bit owner D | +$3D | 1 | Throw latch advances on an attempt even when allocation fails. | `07:91D2`, `07:91DF`, `07:91ED` |
| WRAM | $7FCD91 | 1 | Shared capture latch. Fireball setup clears it. The forced ring exit leaves it unchanged when the owner snapshot is four. | `07:8FCA`, `39:AB3D`, `39:ABCF`, `39:ABFF`, `39:AC15`, `39:AC69`, `39:AD03` |
| WRAM | $1F54 | 3 | Owner mode, action and step mirrored to three successive bytes. Flame checks mode and step, fireball checks mode. | `07:9176`, `07:917B`, `07:9180`, `39:ACAE`, `39:ACD0`, `39:AD51` |
| WRAM | $00AC | 2 | Two input edge bytes ORed together before counting, including the last sample in a window. | `08:8606`, `39:AC3C`, `39:AC3F` |
| WRAM | $09DA | 1 | Player mode. $74 suppresses bounce capture and $1E is required to sustain capture. | `39:AB88`, `39:ABED` |
| WRAM | $09CC | 1 | Global frame low two bits gate fireball trail attempts during travel. | `39:AD85`, `39:AD88` |
| ROM bank $06 | $E18E | 128 | Thirty-two signed X/Y pairs at four-byte stride. The base cardinal magnitude is $0200. The aligned or exhausted path doubles both components. | `39:ADB0`, `39:ADB6`, `39:ADD3`, `39:ADD8` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F92C` | `0B FA` | `80` | `80:FA0B` | `80:DCBD` | JMP in bank $80, word at $F8D8 + $54. Projectile $2A bridge. |
| `80:FABB` | `65 FC` | `80` | `80:FC65` | `80:DD24` | JMP in bank $80, word at $FA2F + $8C. Type 3 $46 bridge. |
| `07:8F4C` | `16 91` | `07` | `07:9116` | `07:8F47` | JMP in bank $07, word at $8F4A + $02. Combat dispatch in the owner. |
| `07:91AF` | `B3 91` | `07` | `07:91B3` | `07:9120` | JSR in bank $07, word at $91AF + $00. Owner throw stages. |
| `07:91B1` | `32 92` | `07` | `07:9232` | `07:9120` | JSR in bank $07, word at $91AF + $02. Owner movement steps. |
| `07:91BA` | `D2 91` | `07` | `07:91D2` | `07:91B5` | JMP in bank $07, word at $91B8 + $02. Consume one throw request per marker. |
| `07:9239` | `83 92` | `07` | `07:9283` | `07:9234` | JMP in bank $07, word at $9237 + $02. Start a dash on sequence bit 7. |
| `07:923F` | `EB 92` | `07` | `07:92EB` | `07:9234` | JMP in bank $07, word at $9237 + $08. Complete each landing. |
| `39:AA89` | `8F AA` | `39` | `39:AA8F` | `39:AA86` | JMP in bank $39, word at $AA89 + $00. Ring main mode. |
| `39:AA8B` | `7A AC` | `39` | `39:AC7A` | `39:AA86` | JMP in bank $39, word at $AA89 + $02. Dash flame main mode. |
| `39:AA8D` | `E0 AC` | `39` | `39:ACE0` | `39:AA86` | JMP in bank $39, word at $AA89 + $04. Fireball mode. |
| `39:AA94` | `A0 AA` | `39` | `39:AAA0` | `39:AA91` | JMP in bank $39, word at $AA94 + $00. Initialize a zero-damage ring. |
| `39:AA96` | `EF AA` | `39` | `39:AAEF` | `39:AA91` | JMP in bank $39, word at $AA94 + $02. Read live owner state before every ring step. |
| `39:AA98` | `76 AC` | `39` | `39:AC76` | `39:AA91` | JMP in bank $39, word at $AA94 + $04. All three variants delete on mode four. |
| `39:AA9A` | `EF AA` | `39` | `39:AAEF` | `39:AA91` | JMP in bank $39, word at $AA94 + $06. Read live owner state before every ring step. |
| `39:AA9C` | `EF AA` | `39` | `39:AAEF` | `39:AA91` | JMP in bank $39, word at $AA94 + $08. Read live owner state before every ring step. |
| `39:AA9E` | `EF AA` | `39` | `39:AAEF` | `39:AA91` | JMP in bank $39, word at $AA94 + $0A. Read live owner state before every ring step. |
| `39:AB1E` | `2A AB` | `39` | `39:AB2A` | `39:AB13` | JSR in bank $39, word at $AB1E + $00. Wait for formation. |
| `39:AB20` | `33 AB` | `39` | `39:AB33` | `39:AB13` | JSR in bank $39, word at $AB1E + $02. Outward motion gives contact precedence over terrain. |
| `39:AB22` | `58 AB` | `39` | `39:AB58` | `39:AB13` | JSR in bank $39, word at $AB1E + $04. Check for a landing before moving downward. |
| `39:AB24` | `7C AB` | `39` | `39:AB7C` | `39:AB13` | JSR in bank $39, word at $AB1E + $06. Bounce uses a separate optional contact delay. |
| `39:AB26` | `ED AB` | `39` | `39:ABED` | `39:AB13` | JSR in bank $39, word at $AB1E + $08. Captured player state and voluntary escape. |
| `39:AB28` | `5A AC` | `39` | `39:AC5A` | `39:AB13` | JSR in bank $39, word at $AB1E + $0A. Forced cancellation. |
| `39:AC7F` | `8B AC` | `39` | `39:AC8B` | `39:AC7C` | JMP in bank $39, word at $AC7F + $00. Initialize the flame. |
| `39:AC81` | `AE AC` | `39` | `39:ACAE` | `39:AC7C` | JMP in bank $39, word at $AC7F + $02. Flame tests the global owner mode. |
| `39:AC83` | `76 AC` | `39` | `39:AC76` | `39:AC7C` | JMP in bank $39, word at $AC7F + $04. All three variants delete on mode four. |
| `39:AC85` | `AE AC` | `39` | `39:ACAE` | `39:AC7C` | JMP in bank $39, word at $AC7F + $06. Flame tests the global owner mode. |
| `39:AC87` | `AE AC` | `39` | `39:ACAE` | `39:AC7C` | JMP in bank $39, word at $AC7F + $08. Flame tests the global owner mode. |
| `39:AC89` | `AE AC` | `39` | `39:ACAE` | `39:AC7C` | JMP in bank $39, word at $AC7F + $0A. Flame tests the global owner mode. |
| `39:ACC9` | `CD AC` | `39` | `39:ACCD` | `39:ACBA` | JSR in bank $39, word at $ACC9 + $00. Copy parent position then evaluate dash completion. |
| `39:ACCB` | `CD AC` | `39` | `39:ACCD` | `39:ACBA` | JSR in bank $39, word at $ACC9 + $02. Copy parent position then evaluate dash completion. |
| `39:ACE5` | `F1 AC` | `39` | `39:ACF1` | `39:ACE2` | JMP in bank $39, word at $ACE5 + $00. Initialize the fireball. |
| `39:ACE7` | `51 AD` | `39` | `39:AD51` | `39:ACE2` | JMP in bank $39, word at $ACE5 + $02. Cancel fireball on owner snapshot four. |
| `39:ACE9` | `76 AC` | `39` | `39:AC76` | `39:ACE2` | JMP in bank $39, word at $ACE5 + $04. All three variants delete on mode four. |
| `39:ACEB` | `51 AD` | `39` | `39:AD51` | `39:ACE2` | JMP in bank $39, word at $ACE5 + $06. Cancel fireball on owner snapshot four. |
| `39:ACED` | `51 AD` | `39` | `39:AD51` | `39:ACE2` | JMP in bank $39, word at $ACE5 + $08. Cancel fireball on owner snapshot four. |
| `39:ACEF` | `51 AD` | `39` | `39:AD51` | `39:ACE2` | JMP in bank $39, word at $ACE5 + $0A. Cancel fireball on owner snapshot four. |
| `39:AD6C` | `70 AD` | `39` | `39:AD70` | `39:AD5D` | JSR in bank $39, word at $AD6C + $00. Stationary hold. |
| `39:AD6E` | `81 AD` | `39` | `39:AD81` | `39:AD5D` | JSR in bank $39, word at $AD6C + $02. Move first, optionally spawn a trail, then steer. |
| `80:DC66` | `A9 DC` | `80` | `80:DCA9` | `80:DC65` | Snapshot position and dispatch. |
| `80:DC8A` | `B3 DC` | `80` | `80:DCB3` | `80:DC89` | Negative status dispatches without a snapshot. |
| `80:DC93` | `36 D6 02` | encoded | `02:D636` | `80:DC92` | Refresh display only. |
| `80:FA0C` | `84 AA 39` | encoded | `39:AA84` | `80:FA0B` | Enter $39:AA84 with M8/X8 and D at the projectile. |
| `80:FC66` | `43 8F 07` | encoded | `07:8F43` | `80:FC65` | Call the owner controller in bank $07. |
| `07:9117` | `D5 D8 04` | encoded | `04:D8D5` | `07:9116` | Check masked player health. |
| `07:911B` | `64 DF 02` | encoded | `02:DF64` | `07:911A` | Handle the owner attribute timer. |
| `07:9184` | `4A B9 04` | encoded | `04:B94A` | `07:9183` | Tail-call sequence advancement. |
| `07:91DD` | `1E 94` | `07` | `07:941E` | `07:91DC` | Attempt ring or fireball. |
| `07:91F2` | `67 B9 04` | encoded | `04:B967` | `07:91F1` | Select sequence three. |
| `07:9288` | `3F E1 02` | encoded | `02:E13F` | `07:9287` | Update facing. |
| `07:92A6` | `3C 94` | `07` | `07:943C` | `07:92A5` | Request a flame. |
| `07:92AB` | `67 B9 04` | encoded | `04:B967` | `07:92AA` | Select sequence five even on failure. |
| `07:92F4` | `FD 93` | `07` | `07:93FD` | `07:92F3` | Otherwise return to jump initialization. |
| `07:9421` | `DE D8 02` | encoded | `02:D8DE` | `07:9420` | Call $02:D8DE with M16/X8. It returns M8/X16 and Z indicates success. |
| `07:9427` | `4E 94` | `07` | `07:944E` | `07:9426` | Commit the shared fields. |
| `07:943F` | `DE D8 02` | encoded | `02:D8DE` | `07:943E` | Call the same allocator with M8/X16. |
| `07:9445` | `4E 94` | `07` | `07:944E` | `07:9444` | Commit common fields. |
| `39:AAEC` | `67 B9 04` | encoded | `04:B967` | `39:AAEB` | Select sequence $0B and return long through the shared service. |
| `39:AB17` | `36 D6 02` | encoded | `02:D636` | `39:AB16` | Refresh display even after a step queues removal. |
| `39:AB1B` | `4A B9 04` | encoded | `04:B94A` | `39:AB1A` | Advance the sequence last. |
| `39:AB34` | `F3 D7 02` | encoded | `02:D7F3` | `39:AB33` | Integrate X only. |
| `39:AB38` | `31 CB 04` | encoded | `04:CB31` | `39:AB37` | Check player or ride contact. |
| `39:AB44` | `C3 AB` | `39` | `39:ABC3` | `39:AB43` | Begin capture. |
| `39:AB48` | `F7 C0 04` | encoded | `04:C0F7` | `39:AB47` | Refresh terrain flags. |
| `39:AB59` | `F7 C0 04` | encoded | `04:C0F7` | `39:AB58` | Test terrain. |
| `39:AB78` | `12 D8 02` | encoded | `02:D812` | `39:AB77` | Subtract +$1C from Y with its fractional byte. $FE00 moves down two pixels. |
| `39:AB7D` | `F3 D7 02` | encoded | `02:D7F3` | `39:AB7C` | Integrate X. |
| `39:AB95` | `31 CB 04` | encoded | `04:CB31` | `39:AB94` | Check contact. |
| `39:ABA1` | `C3 AB` | `39` | `39:ABC3` | `39:ABA0` | Start capture and skip the wall check. |
| `39:ABA5` | `F7 C0 04` | encoded | `04:C0F7` | `39:ABA4` | Refresh terrain flags. |
| `39:ABD4` | `CA D1 04` | encoded | `04:D1CA` | `39:ABD3` | Request the shared player lock. |
| `39:ABF5` | `3C AC` | `39` | `39:AC3C` | `39:ABF4` | Count one input sample and return success in carry. |
| `39:AC0B` | `EF D1 04` | encoded | `04:D1EF` | `39:AC0A` | Request player release. |
| `39:AC1D` | `B8 DA 02` | encoded | `02:DAB8` | `39:AC1C` | Test player Y minus ring Y with radius ten. |
| `39:AC6E` | `EF D1 04` | encoded | `04:D1EF` | `39:AC6D` | Request player release. |
| `39:AC77` | `33 D9 02` | encoded | `02:D933` | `39:AC76` | Tail-call the projectile cleanup that clears words at +$00, +$02, +$0E and +$2C. |
| `39:ACAB` | `67 B9 04` | encoded | `04:B967` | `39:ACAA` | Tail-call sequence $0D. |
| `39:ACBE` | `74 CB 04` | encoded | `04:CB74` | `39:ACBD` | Test weapons after the action, even when it just set mode four. |
| `39:ACC2` | `36 D6 02` | encoded | `02:D636` | `39:ACC1` | Refresh display. |
| `39:ACC6` | `4A B9 04` | encoded | `04:B94A` | `39:ACC5` | Tail-call sequence advancement. |
| `39:ACCE` | `E8 AD` | `39` | `39:ADE8` | `39:ACCD` | Follow owner D via +$38. |
| `39:ACDC` | `31 CB 04` | encoded | `04:CB31` | `39:ACDB` | Still test contact this update. |
| `39:AD4E` | `67 B9 04` | encoded | `04:B967` | `39:AD4D` | Select sequence eight. |
| `39:AD61` | `36 D6 02` | encoded | `02:D636` | `39:AD60` | Refresh display. |
| `39:AD65` | `31 CB 04` | encoded | `04:CB31` | `39:AD64` | Check contact even during hold. |
| `39:AD69` | `4A B9 04` | encoded | `04:B94A` | `39:AD68` | Tail-call sequence advancement. |
| `39:AD82` | `8E D7 02` | encoded | `02:D78E` | `39:AD81` | Integrate both axes before any change to speed. |
| `39:AD8D` | `F9 AD` | `39` | `39:ADF9` | `39:AD8C` | Attempt one effect. |
| `39:AD9E` | `08 D3 04` | encoded | `04:D308` | `39:AD9D` | Compute direction to player using $04:D308. |
| `39:ADC9` | `1F E1 02` | encoded | `02:E11F` | `39:ADC8` | Turn by one on a 32-direction circle. |
| `39:ADFD` | `59 D8 02` | encoded | `02:D859` | `39:ADFC` | Request $20 bytes from $02:D859 with X16. |
| `39:AE30` | `67 B9 04` | encoded | `04:B967` | `39:AE2F` | Select sequence $0A in the effect context. |
| `80:D9B7` | `7B DC` | `80` | `80:DC7B` | `80:D9B6` | Otherwise run the restricted scan. |
| `80:D9BC` | `59 DC` | `80` | `80:DC59` | `80:D9BB` | Run the regular projectile scan. |
| `80:D9C4` | `C2 DA` | `80` | `80:DAC2` | `80:D9C3` | Run its restricted scan. |
| `80:D9C9` | `A0 DA` | `80` | `80:DAA0` | `80:D9C8` | Run the intervening regular scan. |
| `80:D9D1` | `E2 DC` | `80` | `80:DCE2` | `80:D9D0` | Run the restricted actor pass. |
| `80:D9D6` | `C0 DC` | `80` | `80:DCC0` | `80:D9D5` | Run the actor scan that can reach Bit. |
| `39:AADE` | `C9 F0` | `06` | `06:F0C9` | `39:AADD` | Ring contact descriptor stored via +$20 with DBR $06. |
| `39:ACA2` | `D3 F0` | `06` | `06:F0D3` | `39:ACA1` | Flame contact descriptor stored to +$20. |
| `39:AD41` | `D7 F0` | `06` | `06:F0D7` | `39:AD40` | Fireball contact descriptor stored to +$20. |
| `39:AB3E` | `91 CD 7F` | encoded | `7F:CD91` | `39:AB3D` | Absolute long address of the capture latch for LDA. |
| `39:AB9B` | `91 CD 7F` | encoded | `7F:CD91` | `39:AB9A` | Absolute long address of the capture latch for LDA. |
| `39:ABD0` | `91 CD 7F` | encoded | `7F:CD91` | `39:ABCF` | Absolute long address of the capture latch for STA. |
| `39:AC00` | `91 CD 7F` | encoded | `7F:CD91` | `39:ABFF` | Absolute long address of the capture latch for STA. |
| `39:AC16` | `91 CD 7F` | encoded | `7F:CD91` | `39:AC15` | Absolute long address of the capture latch for STA. |
| `39:AC5B` | `91 CD 7F` | encoded | `7F:CD91` | `39:AC5A` | Absolute long address of the capture latch for LDA. |
| `39:AC6A` | `91 CD 7F` | encoded | `7F:CD91` | `39:AC69` | Absolute long address of the capture latch for STA. |
| `39:AD04` | `91 CD 7F` | encoded | `7F:CD91` | `39:AD03` | Absolute long address of the capture latch for STA. |
| `07:8FCB` | `91 CD 7F` | encoded | `7F:CD91` | `07:8FCA` | Absolute long address of the capture latch for STA. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DC59

Regular scan of eight projectile records.

```asm
; Source    M   X   Instruction       Interpretation
80:DC59   8   8   REP #$20
80:DC5B  16   8   LDA #$1318
80:DC5E  16   8   TCD               ; Install slot D.
80:DC5F  16   8   SEP #$30          ; Normalize M8/X8.
80:DC61   8   8   LDA $00
80:DC63   8   8   BEQ $80:DC68      ; Skip zero status.
80:DC65   8   8   JSR $DCA9         ; Snapshot position and dispatch.
80:DC68   8   8   LDA $1F26
80:DC6B   8   8   BNE $80:DC96      ; Switch tails if $1F26 changed.
80:DC6D   8   8   REP #$21
80:DC6F  16   8   TDC
80:DC70  16   8   ADC #$0040        ; Advance $40 bytes.
80:DC73  16   8   CMP #$1518
80:DC76  16   8   BCC $80:DC5E      ; Loop below $1518.
80:DC78  16   8   SEP #$30
80:DC7A   8   8   RTS
```

### 80:DC7B

Restricted scan.

```asm
; Source    M   X   Instruction       Interpretation
80:DC7B   8   8   REP #$20
80:DC7D  16   8   LDA #$1318
80:DC80  16   8   TCD
80:DC81  16   8   SEP #$30          ; Set M8/X8.
80:DC83   8   8   LDA $00
80:DC85   8   8   BEQ $80:DC96      ; Skip zero.
80:DC87   8   8   BPL $80:DC8E      ; Positive status permits display only.
80:DC89   8   8   JSR $DCB3         ; Negative status dispatches without a snapshot.
80:DC8C   8   8   BRA $80:DC96      ; Advance the loop.
```

### 80:DC8E

Restricted display and iteration.

```asm
; Source    M   X   Instruction       Interpretation
80:DC8E   8   8   LDA $0E
80:DC90   8   8   BPL $80:DC96      ; Skip display unless bit 7 is set.
80:DC92   8   8   JSL $02D636       ; Refresh display only.
80:DC96   8   8   LDA $1F26
80:DC99   8   8   BEQ $80:DC68      ; Zero selects the regular tail.
80:DC9B   8   8   REP #$21
80:DC9D  16   8   TDC
80:DC9E  16   8   ADC #$0040        ; Step $40.
80:DCA1  16   8   CMP #$1518
80:DCA4  16   8   BCC $80:DC80      ; Continue below $1518.
80:DCA6  16   8   SEP #$30
80:DCA8   8   8   RTS
```

### 80:DCA9

Normal position snapshot.

```asm
; Source    M   X   Instruction       Interpretation
80:DCA9   8   8   REP #$20          ; Widen A.
80:DCAB  16   8   LDA $05
80:DCAD  16   8   STA $22           ; Save whole X.
80:DCAF  16   8   LDA $08
80:DCB1  16   8   STA $24           ; Save whole Y.
```

### 80:DCB3

ID dispatch in the projectile pool.

```asm
; Source    M   X   Instruction       Interpretation
80:DCB3  16   8   SEP #$20          ; Normalize ordinary M16 and restricted M8 inputs with X8.
80:DCB5   8   8   LDA #$80
80:DCB7   8   8   TRB $0E           ; Clear display bit 7.
80:DCB9   8   8   LDA $0A           ; Fetch ID $2A.
80:DCBB   8   8   ASL A             ; Double to $54.
80:DCBC   8   8   TAX
80:DCBD   8   8   JMP ($F8D8,X)     ; Read $F8D8 + $54 in bank $80.
```

### 80:FA0B

Projectile $2A bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FA0B   8   8   JSL $39AA84       ; Enter $39:AA84 with M8/X8 and D at the projectile.
80:FA0F   8   8   RTS               ; Return to the scan.
```

### 80:DD20

Separate type 3 dispatch for the owner.

```asm
; Source    M   X   Instruction       Interpretation
80:DD20   8   8   LDA $0A           ; Read owner ID $46 in M8/X8.
80:DD22   8   8   ASL A
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; Its doubled ID selects $FABB.
```

### 80:FC65

Type 3 $46 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FC65   8   8   JSL $078F43       ; Call the owner controller in bank $07.
80:FC69   8   8   RTS               ; Return to the actor scan.
```

### 07:8F43

Bit main mode table.

```asm
; Source    M   X   Instruction       Interpretation
07:8F43   8   8   SEP #$30          ; Force byte widths.
07:8F45   8   8   LDX $01
07:8F47   8   8   JMP ($8F4A,X)     ; Offset two selects combat.
```

### 07:9116

Combat dispatch in the owner.

```asm
; Source    M   X   Instruction       Interpretation
07:9116   8   8   JSL $04D8D5       ; Check masked player health.
07:911A   8   8   JSL $02DF64       ; Handle the owner attribute timer.
07:911E   8   8   LDX $02
07:9120   8   8   JSR ($91AF,X)     ; Select throw or movement through $91AF.
```

### 07:9174

Publish owner state for the projectile pass.

```asm
; Source    M   X   Instruction       Interpretation
07:9174   8   8   LDA $01
07:9176   8   8   STA $1F54         ; Copy main mode to $1F54.
07:9179   8   8   LDA $02
07:917B   8   8   STA $1F55         ; Copy action to $1F55.
07:917E   8   8   LDA $03
07:9180   8   8   STA $1F56         ; Copy step to $1F56.
07:9183   8   8   JML $04B94A       ; Tail-call sequence advancement.
```

### 07:91B3

Owner throw stages.

```asm
; Source    M   X   Instruction       Interpretation
07:91B3   8   8   LDX $03           ; Read step.
07:91B5   8   8   JMP ($91B8,X)     ; Offset two reaches the release marker check.
```

### 07:91D2

Consume one throw request per marker.

```asm
; Source    M   X   Instruction       Interpretation
07:91D2   8   8   LDA $3D
07:91D4   8   8   BNE $07:91E5      ; Already fired goes to recovery check.
07:91D6   8   8   LDA $0F
07:91D8   8   8   BIT #$40
07:91DA   8   8   BEQ $07:91F5      ; Wait for bit 6.
07:91DC   8   8   JSR $941E         ; Attempt ring or fireball.
07:91DF   8   8   INC $3D           ; Mark fired even on a full pool.
07:91E1   8   8   INC $3A           ; Count the attempt.
07:91E3   8   8   BRA $07:91F5      ; Return.
```

### 07:91E5

Recovery after the release.

```asm
; Source    M   X   Instruction       Interpretation
07:91E5   8   8   LDA $0F
07:91E7   8   8   BPL $07:91F5      ; Wait for bit 7.
07:91E9   8   8   LDA #$04
07:91EB   8   8   STA $03           ; Select step four.
07:91ED   8   8   STZ $3D           ; Reset release latch.
07:91EF   8   8   LDA #$03
07:91F1   8   8   JSL $04B967       ; Select sequence three.
07:91F5   8   8   RTS
```

### 07:9232

Owner movement steps.

```asm
; Source    M   X   Instruction       Interpretation
07:9232   8   8   LDX $03           ; Read step.
07:9234   8   8   JMP ($9237,X)     ; Offset two leads to dash release and eight to cycle completion.
```

### 07:9283

Start a dash on sequence bit 7.

```asm
; Source    M   X   Instruction       Interpretation
07:9283   8   8   LDA $0F
07:9285   8   8   BPL $07:92AE      ; Otherwise return.
07:9287   8   8   JSL $02E13F       ; Update facing.
07:928B   8   8   LDA #$04
07:928D   8   8   STA $03           ; Select dash step four.
07:928F   8   8   LDA $11
07:9291   8   8   BIT #$40
07:9293   8   8   REP #$20
07:9295  16   8   BEQ $07:929C      ; Clear bit 6 selects the opposite sign.
07:9297  16   8   LDA #$0004
07:929A  16   8   BRA $07:929F      ; Use positive four.
```

### 07:929C

Common dash velocity and flame request.

```asm
; Source    M   X   Instruction       Interpretation
07:929C  16   8   LDA #$00FC        ; Low byte $FC gives negative four at +$1B.
07:929F  16   8   STA $1B           ; Store the integer velocity byte.
07:92A1  16   8   STZ $1C           ; Zero the vertical word.
07:92A3  16   8   SEP #$20          ; Restore M8.
07:92A5   8   8   JSR $943C         ; Request a flame.
07:92A8   8   8   LDA #$05
07:92AA   8   8   JSL $04B967       ; Select sequence five even on failure.
07:92AE   8   8   RTS
```

### 07:92EB

Complete each landing.

```asm
; Source    M   X   Instruction       Interpretation
07:92EB   8   8   LDA $0F
07:92ED   8   8   BPL $07:92FE      ; Wait for bit 7.
07:92EF   8   8   DEC $3A
07:92F1   8   8   BEQ $07:92F6      ; Last jump completes the cycle.
07:92F3   8   8   JMP $93FD         ; Otherwise return to jump initialization.
```

### 07:92F6

Return to throws and change parity.

```asm
; Source    M   X   Instruction       Interpretation
07:92F6   8   8   STZ $02           ; Clear action, step and release latch.
07:92F8   8   8   STZ $03
07:92FA   8   8   STZ $3D
07:92FC   8   8   INC $3B           ; Increment the cycle byte tested by the throw and live ring.
07:92FE   8   8   RTS
```

### 07:941E

Request a projectile on the throw marker.

```asm
; Source    M   X   Instruction       Interpretation
07:941E   8   8   REP #$20          ; Widen A only.
07:9420  16   8   JSL $02D8DE       ; Call $02:D8DE with M16/X8. It returns M8/X16 and Z indicates success.
```

### 07:9424

Successful throw uses cycle parity.

```asm
; Source    M   X   Instruction       Interpretation
07:9424   8  16   BNE $07:9439      ; Failure skips all slot writes.
07:9426   8  16   JSR $944E         ; Commit the shared fields.
07:9429   8  16   LDA $3B
07:942B   8  16   BIT #$01
07:942D   8  16   BNE $07:9434      ; Odd cycle selects fireball.
07:942F   8  16   STZ $0037,X       ; Even cycle stores ring offset zero.
07:9432   8  16   BRA $07:9439      ; Restore X8.
```

### 07:9434

Odd throw.

```asm
; Source    M   X   Instruction       Interpretation
07:9434   8  16   LDA #$04
07:9436   8  16   STA $0037,X       ; Store fireball offset four.
```

### 07:9439

Common allocation return.

```asm
; Source    M   X   Instruction       Interpretation
07:9439   8  16   SEP #$10          ; Restore byte index registers on both outcomes.
07:943B   8   8   RTS
```

### 07:943C

Dash requests the flame variant.

```asm
; Source    M   X   Instruction       Interpretation
07:943C   8   8   REP #$10          ; Widen indexes.
07:943E   8  16   JSL $02D8DE       ; Call the same allocator with M8/X16.
07:9442   8  16   BNE $07:9439      ; Failure skips setup.
07:9444   8  16   JSR $944E         ; Commit common fields.
07:9447   8  16   LDA #$02
07:9449   8  16   STA $0037,X       ; Set offset two.
07:944C   8  16   BRA $07:9439      ; Return through $9439.
```

### 07:944E

Commit a projectile and retain owner D.

```asm
; Source    M   X   Instruction       Interpretation
07:944E   8  16   REP #$10
07:9450   8  16   INC $0000,X       ; Increment the free header.
07:9453   8  16   LDA #$2A
07:9455   8  16   STA $000A,X       ; Write ID $2A.
07:9458   8  16   LDA #$02
07:945A   8  16   STA $0028,X       ; Override the allocator receiver with two.
07:945D   8  16   LDA $16
07:945F   8  16   STA $0016,X       ; Copy the sequence group.
07:9462   8  16   LDA $38
07:9464   8  16   ORA $11
07:9466   8  16   INC A
07:9467   8  16   INC A
07:9468   8  16   STA $0011,X       ; Attributes become (owner +$38 OR +$11) plus two, modulo 256.
07:946B   8  16   REP #$20          ; Widen A.
07:946D  16  16   TDC
07:946E  16  16   STA $0038,X       ; Store the original D as a two-byte owner base.
07:9471  16  16   SEP #$20          ; Restore byte A.
07:9473   8  16   RTS
```

### 02:D8DE

First free word in the eight-slot pool.

```asm
; Source    M   X   Instruction       Interpretation
02:D8DE  16   8   REP #$30          ; Normalize throw M16/X8 and dash M8/X16 to M16/X16.
02:D8E0  16  16   LDX #$1318
02:D8E3  16  16   LDA $0000,X
02:D8E6  16  16   BEQ $02:D8F8      ; A zero header word succeeds.
02:D8E8  16  16   TXA
02:D8E9  16  16   CLC
02:D8EA  16  16   ADC #$0040        ; Advance $40 bytes.
02:D8ED  16  16   TAX
02:D8EE  16  16   CPX #$1518
02:D8F1  16  16   BCC $02:D8E3      ; Search below $1518.
02:D8F3  16  16   SEP #$20
02:D8F5   8  16   LDA #$01          ; Failure returns one with Z clear and X16.
02:D8F7   8  16   RTL
```

### 02:D8F8

Allocator success.

```asm
; Source    M   X   Instruction       Interpretation
02:D8F8  16  16   SEP #$20
02:D8FA   8  16   LDA #$03
02:D8FC   8  16   STA $0028,X       ; Set default receiver three.
02:D8FF   8  16   SEP #$22          ; SEP #$22 establishes M8 and Z set, leaving X16.
02:D901   8  16   RTL
```

### 39:AA84

Dispatch by projectile variant.

```asm
; Source    M   X   Instruction       Interpretation
39:AA84   8   8   LDX $37           ; Read +$37 without scaling.
39:AA86   8   8   JMP ($AA89,X)     ; Follow one of three program-bank words at $AA89.
```

### 39:AA8F

Ring main mode.

```asm
; Source    M   X   Instruction       Interpretation
39:AA8F   8   8   LDX $01           ; Read mode in X8.
39:AA91   8   8   JMP ($AA94,X)     ; Select initialization, processing or shared deletion.
```

### 39:AAA0

Initialize a zero-damage ring.

```asm
; Source    M   X   Instruction       Interpretation
39:AAA0   8   8   LDA #$02
39:AAA2   8   8   STA $01           ; Set mode two.
39:AAA4   8   8   LDA #$04
39:AAA6   8   8   STA $12           ; Set display selector four.
39:AAA8   8   8   STZ $18
39:AAAA   8   8   STZ $26           ; Clear contact damage.
39:AAAC   8   8   LDA #$10
39:AAAE   8   8   STA $27           ; Set HP to 16.
```

### 39:AAB0

Read the owner pointer and establish the right-facing launch.

```asm
; Source    M   X   Instruction       Interpretation
39:AAB0   8   8   REP #$30          ; Widen A and indexes.
39:AAB2  16  16   LDX $38           ; Load the parent base from +$38.
39:AAB4  16  16   LDA $0008,X
39:AAB7  16  16   SEC
39:AAB8  16  16   SBC #$0018
39:AABB  16  16   STA $08           ; Store owner Y minus 24.
39:AABD  16  16   LDA $11
39:AABF  16  16   BIT #$0040
39:AAC2  16  16   BEQ $39:AACC      ; Clear facing selects the opposite sign.
39:AAC4  16  16   LDY #$0002        ; Second offset word and positive speed $0200.
39:AAC7  16  16   LDA #$0200
39:AACA  16  16   BRA $39:AAD2      ; Join horizontal setup.
```

### 39:AACC

Finish ring placement and movement parameters.

```asm
; Source    M   X   Instruction       Interpretation
39:AACC  16  16   LDY #$0000        ; First offset word and negative speed $FE00.
39:AACF  16  16   LDA #$FE00
39:AAD2  16  16   STA $1A           ; Store signed horizontal speed.
39:AAD4  16  16   LDA $0005,X
39:AAD7  16  16   CLC
39:AAD8  16  16   ADC $F0DB,Y       ; Both $06:F0DB words are zero.
39:AADB  16  16   STA $05           ; Store owner X plus offset.
39:AADD  16  16   LDA #$F0C9
39:AAE0  16  16   STA $20           ; Install descriptor $F0C9.
39:AAE2  16  16   LDA #$FE00
39:AAE5  16  16   STA $1C           ; Seed vertical velocity $FE00 for a later drop.
39:AAE7  16  16   SEP #$30          ; Restore byte widths.
```

### 39:AAE9

Ring initialization tail.

```asm
; Source    M   X   Instruction       Interpretation
39:AAE9   8   8   LDA #$0B
39:AAEB   8   8   JML $04B967       ; Select sequence $0B and return long through the shared service.
```

### 39:AAEF

Read live owner state before every ring step.

```asm
; Source    M   X   Instruction       Interpretation
39:AAEF   8   8   REP #$10          ; Widen indexes only.
39:AAF1   8  16   LDX $38           ; Read the 16-bit owner link.
39:AAF3   8  16   LDA $003B,X
39:AAF6   8  16   STA $34           ; Cache owner +$3B.
39:AAF8   8  16   LDA $0001,X       ; Fetch owner mode.
39:AAFB   8  16   SEP #$10          ; Restore X8.
39:AAFD   8   8   CMP #$04
39:AAFF   8   8   BNE $39:AB07      ; Unless mode four, test cycle parity.
39:AB01   8   8   LDA #$0A
39:AB03   8   8   STA $03           ; Queue cancellation step $0A.
39:AB05   8   8   BRA $39:AB11      ; Run the selected step immediately.
```

### 39:AB07

Cancel on an odd live cycle.

```asm
; Source    M   X   Instruction       Interpretation
39:AB07   8   8   LDA $34
39:AB09   8   8   AND #$01
39:AB0B   8   8   BEQ $39:AB11      ; Even parity preserves the current step.
39:AB0D   8   8   LDA #$0A
39:AB0F   8   8   STA $03           ; Odd parity selects cancellation.
```

### 39:AB11

Ring step and common tail.

```asm
; Source    M   X   Instruction       Interpretation
39:AB11   8   8   LDX $03
39:AB13   8   8   JSR ($AB1E,X)     ; Call one of six words by +$03.
39:AB16   8   8   JSL $02D636       ; Refresh display even after a step queues removal.
39:AB1A   8   8   JML $04B94A       ; Advance the sequence last.
```

### 39:AB2A

Wait for formation.

```asm
; Source    M   X   Instruction       Interpretation
39:AB2A   8   8   LDA $0F
39:AB2C   8   8   BPL $39:AB32      ; Wait until bit 7 is set.
39:AB2E   8   8   LDA #$02
39:AB30   8   8   STA $03           ; Select outward motion for the next call.
39:AB32   8   8   RTS
```

### 39:AB33

Outward motion gives contact precedence over terrain.

```asm
; Source    M   X   Instruction       Interpretation
39:AB33   8   8   JSL $02D7F3       ; Integrate X only.
39:AB37   8   8   JSL $04CB31       ; Check player or ride contact.
39:AB3B   8   8   BEQ $39:AB47      ; Zero result goes to terrain.
39:AB3D   8   8   LDA $7FCD91
39:AB41   8   8   BNE $39:AB47      ; Occupied capture latch also goes to terrain.
39:AB43   8   8   JSR $ABC3         ; Begin capture.
39:AB46   8   8   RTS               ; Skip terrain on success.
```

### 39:AB47

First side contact starts a drop.

```asm
; Source    M   X   Instruction       Interpretation
39:AB47   8   8   JSL $04C0F7       ; Refresh terrain flags.
39:AB4B   8   8   LDA $2B
39:AB4D   8   8   BIT #$03
39:AB4F   8   8   BEQ $39:AB57      ; Neither low bit means keep traveling.
39:AB51   8   8   LDA #$04
39:AB53   8   8   STA $03           ; Choose drop step four.
39:AB55   8   8   STZ $3A           ; Clear the later contact delay.
39:AB57   8   8   RTS
```

### 39:AB58

Check for a landing before moving downward.

```asm
; Source    M   X   Instruction       Interpretation
39:AB58   8   8   JSL $04C0F7       ; Test terrain.
39:AB5C   8   8   LDA $2B
39:AB5E   8   8   BIT #$04
39:AB60   8   8   BEQ $39:AB77      ; Without floor bit 2, apply Y motion.
39:AB62   8   8   REP #$20
39:AB64  16   8   LDA $1A
39:AB66  16   8   EOR #$FFFF
39:AB69  16   8   INC A
39:AB6A  16   8   STA $1A           ; Negate the horizontal word on landing.
39:AB6C  16   8   SEP #$20
39:AB6E   8   8   LDA #$06
39:AB70   8   8   STA $03           ; Start bounce step six.
39:AB72   8   8   LDA #$01
39:AB74   8   8   STA $3E           ; Set the side counter to one.
39:AB76   8   8   RTS
```

### 39:AB77

Drop without horizontal movement.

```asm
; Source    M   X   Instruction       Interpretation
39:AB77   8   8   JSL $02D812       ; Subtract +$1C from Y with its fractional byte. $FE00 moves down two pixels.
39:AB7B   8   8   RTS
```

### 39:AB7C

Bounce uses a separate optional contact delay.

```asm
; Source    M   X   Instruction       Interpretation
39:AB7C   8   8   JSL $02D7F3       ; Integrate X.
39:AB80   8   8   LDA $3A
39:AB82   8   8   BEQ $39:AB88      ; Zero permits the capture checks.
39:AB84   8   8   DEC $3A           ; Decrement nonzero delay.
39:AB86   8   8   BRA $39:ABA4      ; Skip capture but still check side flags.
```

### 39:AB88

Bounce-only capture exclusions.

```asm
; Source    M   X   Instruction       Interpretation
39:AB88   8   8   LDA $09DA
39:AB8B   8   8   CMP #$74
39:AB8D   8   8   BEQ $39:ABA4      ; Player mode $74 bypasses capture.
39:AB8F   8   8   LDA $0A43
39:AB92   8   8   BNE $39:ABA4      ; A nonzero $0A43 also bypasses capture.
39:AB94   8   8   JSL $04CB31       ; Check contact.
39:AB98   8   8   BEQ $39:ABA4      ; Zero falls through to terrain.
39:AB9A   8   8   LDA $7FCD91
39:AB9E   8   8   BNE $39:ABA4      ; An occupied latch suppresses capture.
39:ABA0   8   8   JSR $ABC3         ; Start capture and skip the wall check.
39:ABA3   8   8   RTS
```

### 39:ABA4

Bounce wall handling.

```asm
; Source    M   X   Instruction       Interpretation
39:ABA4   8   8   JSL $04C0F7       ; Refresh terrain flags.
39:ABA8   8   8   LDA $2B
39:ABAA   8   8   BIT #$03
39:ABAC   8   8   BEQ $39:ABC2      ; Require bit 0 or 1.
39:ABAE   8   8   REP #$20
39:ABB0  16   8   LDA $1A
39:ABB2  16   8   EOR #$FFFF
39:ABB5  16   8   INC A
39:ABB6  16   8   STA $1A           ; Reverse horizontal speed.
39:ABB8  16   8   SEP #$20
39:ABBA   8   8   DEC $3E           ; Decrement the byte from one to zero, then $FF.
39:ABBC   8   8   BPL $39:ABC2      ; Nonnegative keeps the bounce active.
39:ABBE   8   8   LDA #$0A
39:ABC0   8   8   STA $03           ; Second contact selects cancellation for the next call.
39:ABC2   8   8   RTS
```

### 39:ABC3

Begin capture and initialize the first escape window.

```asm
; Source    M   X   Instruction       Interpretation
39:ABC3   8   8   LDA #$08
39:ABC5   8   8   STA $03           ; Set step eight.
39:ABC7   8   8   LDA #$1E
39:ABC9   8   8   STA $36           ; Seed 30 calls.
39:ABCB   8   8   STZ $3D           ; Reset counted updates.
39:ABCD   8   8   LDA #$01
39:ABCF   8   8   STA $7FCD91       ; Claim the global latch.
39:ABD3   8   8   JSL $04D1CA       ; Request the shared player lock.
39:ABD7   8   8   REP #$20
39:ABD9  16   8   LDA $09DD
39:ABDC  16   8   STA $05           ; Copy player X once.
39:ABDE  16   8   LDA $09E0
39:ABE1  16   8   STA $08           ; Copy player Y.
39:ABE3  16   8   LDA #$0004
39:ABE6  16   8   STA $1C           ; Repurpose +$1C as integer drift four.
39:ABE8  16   8   STZ $1E           ; Zero the word offset at +$1E.
39:ABEA  16   8   SEP #$20
39:ABEC   8   8   RTS
```

### 39:ABED

Captured player state and voluntary escape.

```asm
; Source    M   X   Instruction       Interpretation
39:ABED   8   8   LDA $09DA
39:ABF0   8   8   CMP #$1E
39:ABF2   8   8   BNE $39:AC0F      ; Any player mode other than $1E abandons capture.
39:ABF4   8   8   JSR $AC3C         ; Count one input sample and return success in carry.
39:ABF7   8   8   BCC $39:AC1A      ; Carry clear runs the vertical oscillation.
39:ABF9   8   8   LDA #$04
39:ABFB   8   8   STA $01           ; Escape sets mode four.
39:ABFD   8   8   LDA #$00
39:ABFF   8   8   STA $7FCD91       ; Clear the latch before the owner-state check.
39:AC03   8   8   LDA $1F54
39:AC06   8   8   CMP #$04
39:AC08   8   8   BEQ $39:AC19      ; Owner snapshot four skips release.
39:AC0A   8   8   JSL $04D1EF       ; Request player release.
39:AC0E   8   8   RTS
```

### 39:AC0F

Player state no longer captured.

```asm
; Source    M   X   Instruction       Interpretation
39:AC0F   8   8   LDA #$04
39:AC11   8   8   STA $01           ; Queue removal.
39:AC13   8   8   LDA #$00
39:AC15   8   8   STA $7FCD91       ; Clear the latch without the release call.
39:AC19   8   8   RTS
```

### 39:AC1A

Oscillate around current player Y.

```asm
; Source    M   X   Instruction       Interpretation
39:AC1A   8   8   LDY #$0A
39:AC1C   8   8   JSL $02DAB8       ; Test player Y minus ring Y with radius ten.
39:AC20   8   8   REP #$20
39:AC22  16   8   BCC $39:AC2C      ; Carry clear means difference from -10 through +9.
39:AC24  16   8   LDA $1C
39:AC26  16   8   EOR #$FFFF
39:AC29  16   8   INC A
39:AC2A  16   8   STA $1C           ; Outside this interval negate integer drift.
39:AC2C  16   8   LDA $1C
39:AC2E  16   8   CLC
39:AC2F  16   8   ADC $1E
39:AC31  16   8   STA $1E           ; Accumulate signed offset.
39:AC33  16   8   CLC
39:AC34  16   8   ADC $09E0
39:AC37  16   8   STA $08           ; Store current player Y plus offset. No matching X refresh occurs.
39:AC39  16   8   SEP #$20
39:AC3B   8   8   RTS
```

### 39:AC3C

Count updates with any new input.

```asm
; Source    M   X   Instruction       Interpretation
39:AC3C   8   8   LDA $00AC
39:AC3F   8   8   ORA $00AD         ; Combine the two edge bytes.
39:AC42   8   8   BEQ $39:AC46      ; No new bits leaves the count unchanged.
39:AC44   8   8   INC $3D           ; Increment once regardless of simultaneous buttons.
39:AC46   8   8   DEC $36           ; Decrement after counting.
39:AC48   8   8   BNE $39:AC56      ; Test six only on expiry.
39:AC4A   8   8   LDA $3D
39:AC4C   8   8   CMP #$06
39:AC4E   8   8   BPL $39:AC58      ; With counts 0..30, BPL accepts six or more.
39:AC50   8   8   LDA #$1E
39:AC52   8   8   STA $36           ; Failed window reloads 30.
39:AC54   8   8   STZ $3D           ; Discard the previous count.
39:AC56   8   8   CLC               ; Return carry clear.
39:AC57   8   8   RTS
```

### 39:AC58

Successful window.

```asm
; Source    M   X   Instruction       Interpretation
39:AC58   8   8   SEC               ; Return carry set on the thirtieth call.
39:AC59   8   8   RTS
```

### 39:AC5A

Forced cancellation.

```asm
; Source    M   X   Instruction       Interpretation
39:AC5A   8   8   LDA $7FCD91
39:AC5E   8   8   BEQ $39:AC71      ; Empty latch skips release.
39:AC60   8   8   LDA $1F54
39:AC63   8   8   CMP #$04
39:AC65   8   8   BEQ $39:AC71      ; Owner mode four also skips the latch clear and release here.
39:AC67   8   8   LDA #$00
39:AC69   8   8   STA $7FCD91       ; Otherwise clear the latch.
39:AC6D   8   8   JSL $04D1EF       ; Request player release.
39:AC71   8   8   LDA #$04
39:AC73   8   8   STA $01           ; Set mode four.
39:AC75   8   8   RTS
```

### 39:AC76

All three variants delete on mode four.

```asm
; Source    M   X   Instruction       Interpretation
39:AC76   8   8   JML $02D933       ; Tail-call the projectile cleanup that clears words at +$00, +$02, +$0E and +$2C.
```

### 39:AC7A

Dash flame main mode.

```asm
; Source    M   X   Instruction       Interpretation
39:AC7A   8   8   LDX $01           ; Load mode.
39:AC7C   8   8   JMP ($AC7F,X)     ; Six words at $AC7F share the deletion path with the ring.
```

### 39:AC8B

Initialize the flame.

```asm
; Source    M   X   Instruction       Interpretation
39:AC8B   8   8   LDA #$02
39:AC8D   8   8   STA $01           ; Set mode two.
39:AC8F   8   8   LDA #$04
39:AC91   8   8   STA $12           ; Select display offset four.
39:AC93   8   8   LDA #$03
39:AC95   8   8   STA $26           ; Set damage and HP to three.
39:AC97   8   8   STA $27
39:AC99   8   8   LDA #$0D
39:AC9B   8   8   STA $28           ; Set receiver $0D.
39:AC9D   8   8   STZ $18
39:AC9F   8   8   REP #$20
39:ACA1  16   8   LDA #$F0D3
39:ACA4  16   8   STA $20           ; Store descriptor $F0D3.
39:ACA6  16   8   SEP #$20
39:ACA8   8   8   LDA #$0D
39:ACAA   8   8   JML $04B967       ; Tail-call sequence $0D.
```

### 39:ACAE

Flame tests the global owner mode.

```asm
; Source    M   X   Instruction       Interpretation
39:ACAE   8   8   LDA $1F54
39:ACB1   8   8   CMP #$04
39:ACB3   8   8   BNE $39:ACB8      ; If different from four run the action.
39:ACB5   8   8   STA $01           ; Otherwise copy four to mode and return before collision.
39:ACB7   8   8   RTL
```

### 39:ACB8

Flame runs contact before the weapon test.

```asm
; Source    M   X   Instruction       Interpretation
39:ACB8   8   8   LDX $02
39:ACBA   8   8   JSR ($ACC9,X)     ; Both action words point to $ACCD.
39:ACBD   8   8   JSL $04CB74       ; Test weapons after the action, even when it just set mode four.
39:ACC1   8   8   JSL $02D636       ; Refresh display.
39:ACC5   8   8   JML $04B94A       ; Tail-call sequence advancement.
```

### 39:ACCD

Copy parent position then evaluate dash completion.

```asm
; Source    M   X   Instruction       Interpretation
39:ACCD   8   8   JSR $ADE8         ; Follow owner D via +$38.
39:ACD0   8   8   LDA $1F56
39:ACD3   8   8   CMP #$06
39:ACD5   8   8   BMI $39:ACDB      ; Negative result of owner step minus six skips removal.
39:ACD7   8   8   LDA #$04
39:ACD9   8   8   STA $01           ; Otherwise set mode four.
39:ACDB   8   8   JSL $04CB31       ; Still test contact this update.
39:ACDF   8   8   RTS
```

### 39:ACE0

Fireball mode.

```asm
; Source    M   X   Instruction       Interpretation
39:ACE0   8   8   LDX $01           ; Read mode.
39:ACE2   8   8   JMP ($ACE5,X)     ; Six words share the deletion handler.
```

### 39:ACF1

Initialize the fireball.

```asm
; Source    M   X   Instruction       Interpretation
39:ACF1   8   8   LDA #$02
39:ACF3   8   8   STA $01           ; Set mode two.
39:ACF5   8   8   LDA #$04
39:ACF7   8   8   STA $12           ; Set display selector four.
39:ACF9   8   8   LDA #$04
39:ACFB   8   8   STA $26           ; Assign contact damage and HP four.
39:ACFD   8   8   STA $27
39:ACFF   8   8   STZ $18
39:AD01   8   8   LDA #$00
39:AD03   8   8   STA $7FCD91       ; Clear the shared capture latch on launch.
```

### 39:AD07

Position and choose heading.

```asm
; Source    M   X   Instruction       Interpretation
39:AD07   8   8   REP #$30          ; Widen A and indexes.
39:AD09  16  16   LDX $38           ; Load owner base.
39:AD0B  16  16   LDA $0008,X
39:AD0E  16  16   SEC
39:AD0F  16  16   SBC #$0018
39:AD12  16  16   STA $08           ; Store owner Y minus 24.
39:AD14  16  16   LDA $11
39:AD16  16  16   BIT #$0040
39:AD19  16  16   BEQ $39:AD28      ; Clear facing selects negative horizontal velocity.
39:AD1B  16  16   LDY #$0002
39:AD1E  16  16   LDA #$0008
39:AD21  16  16   STA $3C           ; Store heading eight as a word.
39:AD23  16  16   LDA #$0200
39:AD26  16  16   BRA $39:AD33      ; Join velocity setup.
```

### 39:AD28

Left heading and common launch setup.

```asm
; Source    M   X   Instruction       Interpretation
39:AD28  16  16   LDY #$0000
39:AD2B  16  16   LDA #$0018
39:AD2E  16  16   STA $3C           ; Store heading $18 as a word.
39:AD30  16  16   LDA #$FE00
39:AD33  16  16   STA $1A           ; Save signed X velocity $0200 or $FE00.
39:AD35  16  16   STZ $1C           ; Zero vertical speed.
39:AD37  16  16   LDA $0005,X
39:AD3A  16  16   CLC
39:AD3B  16  16   ADC $F0DB,Y       ; Both DBR $06 offsets are zero.
39:AD3E  16  16   STA $05           ; Copy owner X.
39:AD40  16  16   LDA #$F0D7
39:AD43  16  16   STA $20           ; Install descriptor $F0D7.
39:AD45  16  16   SEP #$30          ; Restore byte widths.
```

### 39:AD47

Fireball launch tail.

```asm
; Source    M   X   Instruction       Interpretation
39:AD47   8   8   LDA #$14
39:AD49   8   8   STA $3A           ; Set hold to 20.
39:AD4B   8   8   LDA #$08
39:AD4D   8   8   JML $04B967       ; Select sequence eight.
```

### 39:AD51

Cancel fireball on owner snapshot four.

```asm
; Source    M   X   Instruction       Interpretation
39:AD51   8   8   LDA $1F54
39:AD54   8   8   CMP #$04
39:AD56   8   8   BNE $39:AD5B      ; Other modes continue.
39:AD58   8   8   STA $01           ; Queue removal and return immediately.
39:AD5A   8   8   RTL
```

### 39:AD5B

Fireball action precedes display, contact and sequence.

```asm
; Source    M   X   Instruction       Interpretation
39:AD5B   8   8   LDX $02
39:AD5D   8   8   JSR ($AD6C,X)     ; Select hold or travel via $AD6C.
39:AD60   8   8   JSL $02D636       ; Refresh display.
39:AD64   8   8   JSL $04CB31       ; Check contact even during hold.
39:AD68   8   8   JML $04B94A       ; Tail-call sequence advancement.
```

### 39:AD70

Stationary hold.

```asm
; Source    M   X   Instruction       Interpretation
39:AD70   8   8   DEC $3A
39:AD72   8   8   BNE $39:AD80      ; Wait until decrement reaches zero.
39:AD74   8   8   LDA #$04
39:AD76   8   8   STA $3A           ; Reload four for steering.
39:AD78   8   8   LDA #$1E
39:AD7A   8   8   STA $36           ; Set 30 steering decisions.
39:AD7C   8   8   LDA #$02
39:AD7E   8   8   STA $02           ; Enter travel for the next call.
39:AD80   8   8   RTS
```

### 39:AD81

Move first, optionally spawn a trail, then steer.

```asm
; Source    M   X   Instruction       Interpretation
39:AD81   8   8   JSL $02D78E       ; Integrate both axes before any change to speed.
39:AD85   8   8   LDA $09CC
39:AD88   8   8   AND #$03
39:AD8A   8   8   BNE $39:AD8F      ; Skip trail unless global low two bits are clear.
39:AD8C   8   8   JSR $ADF9         ; Attempt one effect.
39:AD8F   8   8   LDA $36
39:AD91   8   8   BEQ $39:ADA9      ; An exhausted budget uses the doubled vector for the next move, bypassing timer and aim.
39:AD93   8   8   DEC $3A
39:AD95   8   8   BNE $39:ADDF      ; A nonzero timer skips steering.
39:AD97   8   8   DEC $36           ; Consume one decision.
39:AD99   8   8   LDA #$04
39:AD9B   8   8   STA $3A           ; Default next interval four.
39:AD9D   8   8   JSL $04D308       ; Compute direction to player using $04:D308.
39:ADA1   8   8   CMP $3C
39:ADA3   8   8   BNE $39:ADC0      ; An unequal direction takes the single-step path.
39:ADA5   8   8   LDA #$10
39:ADA7   8   8   STA $3A           ; An exact match extends the interval to 16.
39:ADA9   8   8   LDA $3C
39:ADAB   8   8   ASL A
39:ADAC   8   8   ASL A
39:ADAD   8   8   TAX               ; Four bytes per angle, indexed with X8.
39:ADAE   8   8   REP #$20
39:ADB0  16   8   LDA $E18E,X
39:ADB3  16   8   ASL A
39:ADB4  16   8   STA $1A           ; Store doubled X component.
39:ADB6  16   8   LDA $E190,X
39:ADB9  16   8   ASL A
39:ADBA  16   8   STA $1C           ; Store doubled Y component.
39:ADBC  16   8   SEP #$20
39:ADBE   8   8   BRA $39:ADDF      ; Join the prior-display test.
```

### 39:ADC0

Turn one step and use the base vector.

```asm
; Source    M   X   Instruction       Interpretation
39:ADC0   8   8   STA $0000         ; Write target to absolute scratch.
39:ADC3   8   8   LDA $3C
39:ADC5   8   8   STA $0002         ; Write current direction to $0002.
39:ADC8   8   8   JSL $02E11F       ; Turn by one on a 32-direction circle.
39:ADCC   8   8   STA $3C           ; Save the returned byte.
39:ADCE   8   8   ASL A
39:ADCF   8   8   ASL A
39:ADD0   8   8   TAX
39:ADD1   8   8   REP #$20
39:ADD3  16   8   LDA $E18E,X
39:ADD6  16   8   STA $1A           ; Store base X component.
39:ADD8  16   8   LDA $E190,X
39:ADDB  16   8   STA $1C           ; Store base Y component.
39:ADDD  16   8   SEP #$20
39:ADDF   8   8   LDA $0E           ; Test existing display status before the caller refreshes it.
39:ADE1   8   8   BNE $39:ADE7      ; Nonzero keeps the current mode.
39:ADE3   8   8   LDA #$04
39:ADE5   8   8   STA $01           ; Zero queues mode four.
39:ADE7   8   8   RTS
```

### 39:ADE8

Flame follows whole-pixel position.

```asm
; Source    M   X   Instruction       Interpretation
39:ADE8   8   8   REP #$30          ; Widen A and indexes.
39:ADEA  16  16   LDX $38           ; Read the owner link.
39:ADEC  16  16   LDA $0005,X
39:ADEF  16  16   STA $05           ; Copy X.
39:ADF1  16  16   LDA $0008,X
39:ADF4  16  16   STA $08           ; Copy Y without an offset.
39:ADF6  16  16   SEP #$30          ; Restore M8/X8.
39:ADF8   8   8   RTS
```

### 39:ADF9

Fireball trail from a distinct effect pool.

```asm
; Source    M   X   Instruction       Interpretation
39:ADF9   8   8   PHP               ; Preserve P.
39:ADFA   8   8   REP #$10
39:ADFC   8  16   JSL $02D859       ; Request $20 bytes from $02:D859 with X16.
39:AE00   8  16   BNE $39:AE34      ; Failure skips every effect write and D change.
39:AE02   8  16   INC $0000,X       ; Increment effect status.
39:AE05   8  16   LDA #$10
39:AE07   8  16   STA $000A,X       ; Assign ID $10 in the $1818 pool.
39:AE0A   8  16   LDA #$01
39:AE0C   8  16   STA $0001,X       ; Set mode one.
39:AE0F   8  16   STZ $0018,X       ; Clear +$18.
39:AE12   8  16   LDA $16
39:AE14   8  16   STA $0016,X       ; Copy group.
39:AE17   8  16   LDA $11
39:AE19   8  16   STA $0011,X       ; Copy attributes.
39:AE1C   8  16   REP #$20
39:AE1E  16  16   LDA $05
39:AE20  16  16   STA $0005,X       ; Copy X.
39:AE23  16  16   LDA $08
39:AE25  16  16   STA $0008,X       ; Copy Y.
39:AE28  16  16   PHD               ; Save projectile D.
39:AE29  16  16   TXA
39:AE2A  16  16   TCD               ; Use the new effect slot as D.
39:AE2B  16  16   SEP #$30
39:AE2D   8   8   LDA #$0A
39:AE2F   8   8   JSL $04B967       ; Select sequence $0A in the effect context.
39:AE33   8   8   PLD               ; Restore projectile D.
```

### 39:AE34

Restore trail caller status.

```asm
; Source    M   X   Instruction       Interpretation
39:AE34   8   8   PLP               ; PLP accepts either success M8/X8 or failure M8/X16 and restores M8/X8.
```

### 39:AE35

Return after PLP.

```asm
; Source    M   X   Instruction       Interpretation
39:AE35   8   8   RTS               ; Continue steering even after an allocation miss.
```

### 02:E11F

Choose the shorter direction around the circle.

```asm
; Source    M   X   Instruction       Interpretation
02:E11F   8   8   PHP               ; Preserve input status.
02:E120   8   8   SEP #$20
02:E122   8   8   LDA $0000
02:E125   8   8   SEC
02:E126   8   8   SBC $0002         ; A becomes target minus current.
02:E129   8   8   BIT #$0F
02:E12B   8   8   BEQ $02:E137      ; A low nibble of zero takes increment, including a separation of 16.
02:E12D   8   8   BIT #$10
02:E12F   8   8   BEQ $02:E137      ; Separations one through 15 increment.
02:E131   8   8   LDA $0002
02:E134   8   8   DEC A             ; Separations 17 through 31 decrement current.
02:E135   8   8   BRA $02:E13B      ; Join wrapping.
```

### 02:E137

Increment option and common wrap.

```asm
; Source    M   X   Instruction       Interpretation
02:E137   8   8   LDA $0002
02:E13A   8   8   INC A             ; Increment current.
02:E13B   8   8   AND #$1F          ; Mask to five bits.
02:E13D   8   8   PLP               ; Restore P. The caller consumes A.
```

### 02:E13E

Return direction in A.

```asm
; Source    M   X   Instruction       Interpretation
02:E13E   8   8   RTL               ; Resume at $39:ADCC with M8/X8.
```

### 80:D9B1

Scheduler chooses the projectile scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D9B1   8   8   LDA $1F26
80:D9B4   8   8   BEQ $80:D9BB      ; Zero $1F26 selects the regular scan.
80:D9B6   8   8   JSR $DC7B         ; Otherwise run the restricted scan.
80:D9B9   8   8   BRA $80:D9BE      ; Continue at $D9BE.
```

### 80:D9BB

Projectile processing precedes the intervening pool.

```asm
; Source    M   X   Instruction       Interpretation
80:D9BB   8   8   JSR $DC59         ; Run the regular projectile scan.
80:D9BE   8   8   LDX $1F28
80:D9C1   8   8   BEQ $80:D9C8      ; Zero selects the regular intervening scan.
80:D9C3   8   8   JSR $DAC2         ; Run its restricted scan.
80:D9C6   8   8   BRA $80:D9CB      ; Continue to the type 3 test.
```

### 80:D9C8

Next, schedule type 3 actors.

```asm
; Source    M   X   Instruction       Interpretation
80:D9C8   8   8   JSR $DAA0         ; Run the intervening regular scan.
80:D9CB   8   8   LDA $1F27
80:D9CE   8   8   BEQ $80:D9D5      ; Zero $1F27 selects the ordinary actor pass.
80:D9D0   8   8   JSR $DCE2         ; Run the restricted actor pass.
80:D9D3   8   8   BRA $80:D9D8      ; Continue past the actor pass.
```

### 80:D9D5

Type 3 actor pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D9D5   8   8   JSR $DCC0         ; Run the actor scan that can reach Bit.
```

### 07:8FC8

Encounter initialization.

```asm
; Source    M   X   Instruction       Interpretation
07:8FC8   8   8   LDA #$00
07:8FCA   8   8   STA $7FCD91       ; Clear the long-address capture latch.
```

### 08:85E2

Controller-one edge calculation when D is zero.

Executed from `7E:25E2` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:85E2  7E:25E2   8   8   REP #$30          ; Widen A and indexes.
08:85E4  7E:25E4  16  16   LDA $4218
08:85E7  7E:25E7  16  16   LDA $1F63
08:85EA  7E:25EA  16  16   AND #$00FF
08:85ED  7E:25ED  16  16   BNE $08:8608      ; Nonzero low $1F63 skips this update.
08:85EF  7E:25EF  16  16   LDA $A8
08:85F1  7E:25F1  16  16   STA $AA           ; Remember the previous sample.
08:85F3  7E:25F3  16  16   LDA $4218         ; Read controller one.
08:85F6  7E:25F6  16  16   TAX
08:85F7  7E:25F7  16  16   AND #$000F
08:85FA  7E:25FA  16  16   BEQ $08:85FF      ; Accept a sample with zero low nibble.
08:85FC  7E:25FC  16  16   LDX #$0000        ; Otherwise force zero.
08:85FF  7E:25FF  16  16   STX $A8           ; Store the new sample.
08:8601  7E:2601  16  16   TXA
08:8602  7E:2602  16  16   EOR $AA
08:8604  7E:2604  16  16   AND $A8
08:8606  7E:2606  16  16   STA $AC           ; Store (new XOR old) AND new. This matches the two bytes read by the ring when D is zero.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `EnemyExtractor/Cpu65816.cs`
- `docs/bosses/encounters/X3-Bit.md`
- `XSharp.Bosses.X3/BitProjectile.cs`
- `XSharp.Bosses.X3/BitOfficer.cs`
- `XSharp.Bosses.X3/Controllers/BitControl.cs`
- `XSharp.Bosses.X3/X3BossProjectiles.cs`
- `XSharp.Tests/BitRoomTests.cs`

## Open questions

- Static control flow only. Encounter admission, exact first update after creation, contention with other projectiles and player or ride reactions require traces. Existing BitRoomTests check attack selection. Complete projectile paths remain untested here.
- Compare ring cancellation with XSharp's owner cycle inequality. The original tests the low bit of the live cycle, and the bounce pass has additional player-state gates. The managed flame checks a weapon before hurting the player. The original invokes player contact first, including the transition to removal. Measure simultaneous overlaps before changing the implementation.
- The fireball trail requests and last unequal steering decision warrant comparison. The original refreshes the doubled vector on a zero budget after movement, whereas AdvanceFireball returns early at zero. Actual visibility, host ordering and exact contact windows remain unverified.
- The edge routine is conditional and uses direct page. Its exact call context and any alternate input writers remain unverified. The ring itself always reads absolute $00AC and $00AD.
