# X3 — Godkarmachine replacement slot, attack timing and child completion

X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. No type-three ID $5D occurs in the 1,637 stage records. Stage $0A index 127 instead places $45 at (5808,1920), separate from $5A at index 128. After fusion, $45 attempts to allocate $5D while its own slot remains occupied. Failure leaves a retry path. Body HP is cleared after common setup and rises to 32 on fill visit 64. Combat starts on visit 66. Cannon rise admits a player exactly 32 pixels above the body. Hand and orb waits depend on explicit shared signals, even after a failed allocation. Ordinary dispatch starts with byte registers and DB 06.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Godkarmachine body at D, $40-byte primary record | +$01 | 1 | Outer offset zero, two, four, six, eight or ten. | `05:8E14`, `05:8F71`, `05:8FC7` |
| Godkarmachine body at D, $40-byte primary record | +$02 | 1 | Setup or action selector. Active offsets zero, two, four and six select idle, cannon, hands and orbs. | `05:8E47`, `05:8F96`, `05:900B` |
| Godkarmachine body at D, $40-byte primary record | +$03 | 1 | Even offset local to each action or setup sequence. | `05:8EDE`, `05:9020`, `05:9155`, `05:91C8` |
| Godkarmachine body at D, $40-byte primary record | +$05 | 2 | Integer X begins at camera X plus 156. | `05:8EB8`, `05:92EB`, `05:9353` |
| Godkarmachine body at D, $40-byte primary record | +$08 | 2 | Integer Y begins at camera Y plus 138. Low-byte height classification precedes full-word rise checks. | `05:8EC1`, `05:905E`, `05:90AE`, `02:DACA` |
| Godkarmachine body at D, $40-byte primary record | +$0F | 1 | Bit six can release a child. Bit seven controls cannon exit after the latch. | `05:90BD`, `05:90C8`, `05:9175`, `05:91A7` |
| Godkarmachine body at D, $40-byte primary record | +$1E | 2 | Initial work word. Entering rise replaces this with low byte 64, high byte zero for drop acceleration. | `05:8EC7`, `05:9085`, `05:908B` |
| Godkarmachine body at D, $40-byte primary record | +$20 | 2 | Collision-box table word, normal DB 06. | `05:8ECC` |
| Godkarmachine body at D, $40-byte primary record | +$26 | 1 | Contact value overridden to eight after common setup. | `05:8E9E` |
| Godkarmachine body at D, $40-byte primary record | +$27 | 1 | HP in low seven bits. Fill increments it while setting the high bit. | `05:8EA0`, `05:8F5B`, `05:8F66` |
| Godkarmachine body at D, $40-byte primary record | +$28 | 1 | Receiver $14, replaced with one during the timed response. | `05:8F77`, `05:8FBD`, `02:DF87` |
| Godkarmachine body at D, $40-byte primary record | +$31 | 2 | Bank 05 table base passed to the transfer service. | `05:8ED1`, `05:8FF0` |
| Godkarmachine body at D, $40-byte primary record | +$34 | 1 | Defeat sequence result tested for negative, zero and positive. | `05:8FCF`, `05:925B` |
| Godkarmachine body at D, $40-byte primary record | +$35 | 1 | Number of remaining volleys, one to four. | `05:903C`, `05:912A` |
| Godkarmachine body at D, $40-byte primary record | +$36 | 1 | Wave release latch set before allocation. | `05:9068`, `05:909C`, `05:90C3` |
| Godkarmachine body at D, $40-byte primary record | +$37 | 1 | Response countdown set to sixty on a positive hit result. | `05:8FB9`, `02:DF7C` |
| Godkarmachine body at D, $40-byte primary record | +$38 | 1 | Saved flags merged during restoration and constructing children. | `05:8EAE`, `02:DF80`, `05:92E0` |
| Godkarmachine body at D, $40-byte primary record | +$39 | 1 | State-dependent timer. The second reveal delay compares before decrementing. | `05:8F29`, `05:8F3E`, `05:8F53`, `05:8FFC` |
| Godkarmachine body at D, $40-byte primary record | +$3A | 1 | Rise helper counter, then defeat dispatch offset after reset. | `05:9368`, `05:9397`, `05:8FCD`, `05:9209` |
| Godkarmachine body at D, $40-byte primary record | +$3B | 1 | Stationary shot flag. Value eight bypasses drop on marker completion. | `05:9066`, `05:90CC` |
| Arrival owner, primary ID $45 | +$34 | 1 | Bits zero and one start set. Each successful participant request clears the corresponding bit. | `07:8AF9`, `07:8B11`, `07:8DCD`, `07:8DE8` |
| Primary child $43 or projectile $1D | +$3E | 2 | Direct-page address of the combat owner. | `05:92F6`, `05:935E` |
| Auxiliary child $1A | +$1E | 2 | Direct-page address of the combat owner. | `05:9392` |
| Projectile $1D subtype two | +$3A | 1 | Individual completion mask one or two. | `05:9291`, `05:92A4`, `08:9C16` |
| Long WRAM | $7FCD90 | 1 | Arrival synchronization later reused for hand response bits. | `07:8C73`, `07:8C93`, `05:916A`, `05:9183`, `05:91B5` |
| Long WRAM | $7FCD91 | 1 | Orb completion byte tested for exact equality with three. | `05:91E8`, `05:91F4`, `08:9C18` |
| Low WRAM mirror | $1F54 | 3 | Current body mode, action and phase published after combat. | `05:8FDF`, `05:8FE4`, `05:8FE9` |
| Low WRAM mirror | $1F57 | 1 | Reveal progression, then saved receiver. The same address changes roles. | `05:8EFF`, `05:8F0F`, `05:8F79`, `02:DF84` |
| Low WRAM mirror | $1F1F | 2 | Body address published before fill and cleared in defeat mode. | `05:8F38`, `05:9245`, `05:9248` |
| Low WRAM mirror | $09DD | 1 | Low integer player X byte tested against 160. | `05:9002` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FAB9` | `60 FC` | `80` | `80:FC60` | `80:DD24` | Primary ID $45 bridge. |
| `80:FAE9` | `D8 FC` | `80` | `80:FCD8` | `80:DD24` | Primary ID $5D bridge. |
| `80:FC61` | `A3 8A 07` | encoded | `07:8AA3` | `80:FC60` | Call introduction owner. |
| `80:FCD9` | `14 8E 05` | encoded | `05:8E14` | `80:FCD8` | Call replacement body. |
| `07:8AA8` | `AE 8A` | `07` | `07:8AAE` | `07:8AA5` | Byte offset $00, arrival setup. |
| `07:8AAA` | `98 8B` | `07` | `07:8B98` | `07:8AA5` | Byte offset $02, arrival updates. |
| `07:8AAC` | `A2 8D` | `07` | `07:8DA2` | `07:8AA5` | Byte offset $04, arrival exit. |
| `07:8AB3` | `B9 8A` | `07` | `07:8AB9` | `07:8AB0` | Byte offset $00, placed owner. |
| `07:8AB5` | `3C 8B` | `07` | `07:8B3C` | `07:8AB0` | Byte offset $02, first participant. |
| `07:8AB7` | `6A 8B` | `07` | `07:8B6A` | `07:8AB0` | Byte offset $04, second participant. |
| `07:8AC2` | `6D 85 00` | encoded | `00:856D` | `07:8AC1` | Invoke transition service. |
| `07:8AD9` | `CA D1 04` | encoded | `04:D1CA` | `07:8AD8` | Tail-call stop service. |
| `07:8AE9` | `DC B1 00` | encoded | `00:B1DC` | `07:8AE8` | Tail-call loader. |
| `07:8B03` | `B6 8D` | `07` | `07:8DB6` | `07:8B02` | Attempt first participant. |
| `07:8B0F` | `D1 8D` | `07` | `07:8DD1` | `07:8B0E` | Attempt second participant. |
| `07:8B39` | `28 D9 02` | encoded | `02:D928` | `07:8B38` | Clear the introduction slot. |
| `07:8DB9` | `A7 D8 02` | encoded | `02:D8A7` | `07:8DB8` | Search the primary pool with X16. |
| `07:8DBF` | `ED 8D` | `07` | `07:8DED` | `07:8DBE` | Activate ID $45. |
| `07:8DD4` | `A7 D8 02` | encoded | `02:D8A7` | `07:8DD3` | Search again for second participant. |
| `07:8DDA` | `ED 8D` | `07` | `07:8DED` | `07:8DD9` | Activate ID $45. |
| `07:8B9D` | `A3 8B` | `07` | `07:8BA3` | `07:8B9A` | Byte offset $00, owner. |
| `07:8B9F` | `B4 8C` | `07` | `07:8CB4` | `07:8B9A` | Byte offset $02, first participant. |
| `07:8BA1` | `2D 8D` | `07` | `07:8D2D` | `07:8B9A` | Byte offset $04, second participant. |
| `07:8BA8` | `B2 8B` | `07` | `07:8BB2` | `07:8BA5` | Byte offset $00, dialogue request. |
| `07:8BAA` | `C8 8B` | `07` | `07:8BC8` | `07:8BA5` | Byte offset $02, dialogue gate. |
| `07:8BAC` | `F1 8B` | `07` | `07:8BF1` | `07:8BA5` | Byte offset $04, begin window. |
| `07:8BAE` | `32 8C` | `07` | `07:8C32` | `07:8BA5` | Byte offset $06, expand window. |
| `07:8BB0` | `93 8C` | `07` | `07:8C93` | `07:8BA5` | Byte offset $08, replace owner. |
| `07:8BC5` | `B1 FC 02` | encoded | `02:FCB1` | `07:8BC4` | Request dialogue. |
| `07:8C03` | `16 E0 02` | encoded | `02:E016` | `07:8C02` | Invoke helper. |
| `07:8C9E` | `A7 D8 02` | encoded | `02:D8A7` | `07:8C9D` | Primary allocator tests fifteen $40-byte records from $0D18 through $1098. It returns A8 X16 and Z set on success. |
| `07:8CAE` | `28 D9 02` | encoded | `02:D928` | `07:8CAD` | Clear the old slot through $02D928, bypassing event rearm. |
| `05:8E19` | `47 8E` | `05` | `05:8E47` | `05:8E16` | Byte offset $00, setup. |
| `05:8E1B` | `8E 8F` | `05` | `05:8F8E` | `05:8E16` | Byte offset $02, combat. |
| `05:8E1D` | `09 92` | `05` | `05:9209` | `05:8E16` | Byte offset $04, defeat. |
| `05:8E1F` | `25 8E` | `05` | `05:8E25` | `05:8E16` | Byte offset $06, timed response. |
| `05:8E21` | `31 8E` | `05` | `05:8E31` | `05:8E16` | Byte offset $08, resume. |
| `05:8E23` | `37 8E` | `05` | `05:8E37` | `05:8E16` | Byte offset $0A, shared hold. |
| `05:8E2E` | `3F DB 02` | encoded | `02:DB3F` | `05:8E2D` | Delegate to common response. |
| `05:8E38` | `FE DD 02` | encoded | `02:DDFE` | `05:8E37` | Alternate hold entry suppresses its ordinary submission checks. |
| `05:8E42` | `C5 8F` | `05` | `05:8FC5` | `05:8E41` | Begin defeat. |
| `05:8E45` | `8E 8F` | `05` | `05:8F8E` | `05:8E44` | Jump to active dispatch. |
| `05:8E4C` | `52 8E` | `05` | `05:8E52` | `05:8E49` | Byte offset $00, request program. |
| `05:8E4E` | `5F 8E` | `05` | `05:8E5F` | `05:8E49` | Byte offset $02, initialize. |
| `05:8E50` | `DE 8E` | `05` | `05:8EDE` | `05:8E49` | Byte offset $04, reveal. |
| `05:8E5C` | `DC B1 00` | encoded | `00:B1DC` | `05:8E5B` | Tail-call loader. |
| `05:8E8F` | `5C E1 02` | encoded | `02:E15C` | `05:8E8E` | Common ID $5D row $06E45A gives assembly $69, resource $D0, contact one, HP 32 and receiver $14. |
| `05:8ECA` | `91 ED` | `06` | `06:ED91` | `05:8EC9` | Box pointer for normal DB 06. |
| `05:8ECF` | `4F F6` | `05` | `05:F64F` | `05:8ECE` | Transfer-table base dereferenced in bank 05 by the shared service. |
| `05:8EE4` | `36 D6 02` | encoded | `02:D636` | `05:8EE3` | Submit body. |
| `05:8EE8` | `4A B9 04` | encoded | `04:B94A` | `05:8EE7` | Advance script. |
| `05:8EEC` | `A2 BC 04` | encoded | `04:BCA2` | `05:8EEB` | Tail-call transfer service. |
| `05:8EEF` | `FB 8E` | `05` | `05:8EFB` | `05:8EE0` | Byte offset $00, clear state. |
| `05:8EF1` | `0F 8F` | `05` | `05:8F0F` | `05:8EE0` | Byte offset $02, wait for progress. |
| `05:8EF3` | `29 8F` | `05` | `05:8F29` | `05:8EE0` | Byte offset $04, publish owner. |
| `05:8EF5` | `3E 8F` | `05` | `05:8F3E` | `05:8EE0` | Byte offset $06, second delay. |
| `05:8EF7` | `4A 8F` | `05` | `05:8F4A` | `05:8EE0` | Byte offset $08, arm fill. |
| `05:8EF9` | `53 8F` | `05` | `05:8F53` | `05:8EE0` | Byte offset $0A, increment HP. |
| `05:8F0B` | `67 B9 04` | encoded | `04:B967` | `05:8F0A` | Set script zero. |
| `05:8F17` | `FD E1 02` | encoded | `02:E1FD` | `05:8F16` | Otherwise process only pending work and recheck next update. |
| `05:8F6B` | `2B 80 01` | encoded | `01:802B` | `05:8F6A` | Issue a service command after each increment. |
| `05:8F81` | `FC 92` | `05` | `05:92FC` | `05:8F80` | Request primary ID $43 subtype zero. |
| `05:8F84` | `EF D1 04` | encoded | `04:D1EF` | `05:8F83` | Run start helper even on allocation failure. |
| `05:8F8A` | `BC 84 00` | encoded | `00:84BC` | `05:8F89` | Issue control command. |
| `05:8F8F` | `D5 D8 04` | encoded | `04:D8D5` | `05:8F8E` | If masked player HP is zero, $04D8D5 writes one to +30. |
| `05:8F93` | `64 DF 02` | encoded | `02:DF64` | `05:8F92` | Process response timer. |
| `05:8F9C` | `36 D6 02` | encoded | `02:D636` | `05:8F9B` | Refresh submission. |
| `05:8FA0` | `74 CB 04` | encoded | `04:CB74` | `05:8F9F` | Scan weapons first. |
| `05:8FAC` | `31 CB 04` | encoded | `04:CB31` | `05:8FAB` | Only a zero result with nonzero HP reaches player contact. |
| `05:8FB4` | `00 80 01` | encoded | `01:8000` | `05:8FB3` | Send command. |
| `05:8FD6` | `6D 85 00` | encoded | `00:856D` | `05:8FD5` | Request transition. |
| `05:8FDA` | `CA D1 04` | encoded | `04:D1CA` | `05:8FD9` | Invoke stop helper. |
| `05:8FED` | `4A B9 04` | encoded | `04:B94A` | `05:8FEC` | Advance animation afterward. |
| `05:8FF1` | `A2 BC 04` | encoded | `04:BCA2` | `05:8FF0` | Tail-transfer to pending service. |
| `05:8FF4` | `FC 8F` | `05` | `05:8FFC` | `05:8F98` | Byte offset $00, idle. |
| `05:8FF6` | `20 90` | `05` | `05:9020` | `05:8F98` | Byte offset $02, cannon. |
| `05:8FF8` | `55 91` | `05` | `05:9155` | `05:8F98` | Byte offset $04, hands. |
| `05:8FFA` | `C8 91` | `05` | `05:91C8` | `05:8F98` | Byte offset $06, orb pair. |
| `05:900F` | `35 BE 04` | encoded | `04:BE35` | `05:900E` | Advance RNG. |
| `05:9025` | `35 90` | `05` | `05:9035` | `05:9022` | Byte offset $00, choose count. |
| `05:9027` | `50 90` | `05` | `05:9050` | `05:9022` | Byte offset $02, aim. |
| `05:9029` | `5B 90` | `05` | `05:905B` | `05:9022` | Byte offset $04, compare height. |
| `05:902B` | `90 90` | `05` | `05:9090` | `05:9022` | Byte offset $06, rise. |
| `05:902D` | `B9 90` | `05` | `05:90B9` | `05:9022` | Byte offset $08, fire. |
| `05:902F` | `DE 90` | `05` | `05:90DE` | `05:9022` | Byte offset $0A, drop. |
| `05:9031` | `26 91` | `05` | `05:9126` | `05:9022` | Byte offset $0C, recover. |
| `05:9033` | `44 91` | `05` | `05:9144` | `05:9022` | Byte offset $0E, close. |
| `05:9036` | `35 BE 04` | encoded | `04:BE35` | `05:9035` | Draw again. |
| `05:9047` | `A9 92` | `05` | `05:92A9` | `05:9046` | Try projectile $1D subtype four. |
| `05:904C` | `67 B9 04` | encoded | `04:B967` | `05:904B` | Start script two even if allocation failed. |
| `05:906D` | `67 B9 04` | encoded | `04:B967` | `05:906C` | Set script four. |
| `05:9073` | `2B 80 01` | encoded | `01:802B` | `05:9072` | Issue command. |
| `05:908E` | `64 93` | `05` | `05:9364` | `05:908D` | Tail jump to auxiliary requests. |
| `05:9093` | `B8 DA 02` | encoded | `02:DAB8` | `05:9092` | Compare unsigned playerY minus bodyY plus 32 against 64. |
| `05:90A1` | `67 B9 04` | encoded | `04:B967` | `05:90A0` | Set script four. |
| `05:90A7` | `2B 80 01` | encoded | `01:802B` | `05:90A6` | Issue command. |
| `05:90C6` | `BB 92` | `05` | `05:92BB` | `05:90C5` | Attempt projectile subtype zero once. |
| `05:90DF` | `F8 D6 02` | encoded | `02:D6F8` | `05:90DE` | Apply velocity change and integrate. |
| `05:9114` | `99 D5 04` | encoded | `04:D599` | `05:9113` | Request impact. |
| `05:9122` | `2B 80 01` | encoded | `01:802B` | `05:9121` | Send command. |
| `05:9140` | `67 B9 04` | encoded | `04:B967` | `05:913F` | Start script three. |
| `05:9151` | `67 B9 04` | encoded | `04:B967` | `05:9150` | Set script zero. |
| `05:915A` | `64 91` | `05` | `05:9164` | `05:9157` | Byte offset $00, arm. |
| `05:915C` | `75 91` | `05` | `05:9175` | `05:9157` | Byte offset $02, hook. |
| `05:915E` | `83 91` | `05` | `05:9183` | `05:9157` | Byte offset $04, first response. |
| `05:9160` | `A7 91` | `05` | `05:91A7` | `05:9157` | Byte offset $06, punch. |
| `05:9162` | `B5 91` | `05` | `05:91B5` | `05:9157` | Byte offset $08, final response. |
| `05:9171` | `67 B9 04` | encoded | `04:B967` | `05:9170` | Set script five. |
| `05:917C` | `11 93` | `05` | `05:9311` | `05:917B` | Try primary $43 subtype two. |
| `05:9198` | `67 B9 04` | encoded | `04:B967` | `05:9197` | Set script zero. |
| `05:91A3` | `67 B9 04` | encoded | `04:B967` | `05:91A2` | Set script six. |
| `05:91AE` | `23 93` | `05` | `05:9323` | `05:91AD` | Try primary $43 subtype four. |
| `05:91C4` | `67 B9 04` | encoded | `04:B967` | `05:91C3` | Set script zero. |
| `05:91CD` | `D3 91` | `05` | `05:91D3` | `05:91CA` | Byte offset $00, arm timer. |
| `05:91CF` | `E2 91` | `05` | `05:91E2` | `05:91CA` | Byte offset $02, make requests. |
| `05:91D1` | `F4 91` | `05` | `05:91F4` | `05:91CA` | Byte offset $04, wait for both signals. |
| `05:91DE` | `67 B9 04` | encoded | `04:B967` | `05:91DD` | Set script one. |
| `05:91ED` | `7F 92` | `05` | `05:927F` | `05:91EC` | Try two allocations. |
| `05:9205` | `67 B9 04` | encoded | `04:B967` | `05:9204` | Set script zero. |
| `05:920E` | `1A 92` | `05` | `05:921A` | `05:920B` | Byte offset $00, arm. |
| `05:9210` | `26 92` | `05` | `05:9226` | `05:920B` | Byte offset $02, count down. |
| `05:9212` | `30 92` | `05` | `05:9230` | `05:920B` | Byte offset $04, pause. |
| `05:9214` | `36 92` | `05` | `05:9236` | `05:920B` | Byte offset $06, clear owner. |
| `05:9216` | `4F 92` | `05` | `05:924F` | `05:920B` | Byte offset $08, sequence. |
| `05:9218` | `6F 92` | `05` | `05:926F` | `05:920B` | Byte offset $0A, release. |
| `05:924C` | `36 D6 02` | encoded | `02:D636` | `05:924B` | Tail-submit. |
| `05:9258` | `C9 E1 3F` | encoded | `3F:E1C9` | `05:9257` | Call sequence helper. |
| `05:927C` | `28 D9 02` | encoded | `02:D928` | `05:927B` | Clear record without touching any source link. |
| `05:9282` | `DE D8 02` | encoded | `02:D8DE` | `05:9281` | Search $40-byte slots starting at $1318. Result A8 X16. |
| `05:9288` | `CC 92` | `05` | `05:92CC` | `05:9287` | Initialize projectile. |
| `05:9295` | `DE D8 02` | encoded | `02:D8DE` | `05:9294` | Try another slot. |
| `05:929B` | `CC 92` | `05` | `05:92CC` | `05:929A` | Initialize second projectile. |
| `05:92AC` | `DE D8 02` | encoded | `02:D8DE` | `05:92AB` | Search projectile pool. |
| `05:92B2` | `CC 92` | `05` | `05:92CC` | `05:92B1` | Initialize child. |
| `05:92BE` | `DE D8 02` | encoded | `02:D8DE` | `05:92BD` | Search for wave slot. |
| `05:92C4` | `CC 92` | `05` | `05:92CC` | `05:92C3` | Initialize wave. |
| `05:92FF` | `A7 D8 02` | encoded | `02:D8A7` | `05:92FE` | Try primary allocation. |
| `05:9305` | `36 93` | `05` | `05:9336` | `05:9304` | Initialize child. |
| `05:9314` | `A7 D8 02` | encoded | `02:D8A7` | `05:9313` | Try hook. |
| `05:931A` | `36 93` | `05` | `05:9336` | `05:9319` | Initialize hook. |
| `05:9326` | `A7 D8 02` | encoded | `02:D8A7` | `05:9325` | Try punch. |
| `05:932C` | `36 93` | `05` | `05:9336` | `05:932B` | Initialize punch. |
| `05:936B` | `59 D8 02` | encoded | `02:D859` | `05:936A` | Allocate $20-byte auxiliary record with X16. |
| `08:9C0B` | `8E D7 02` | encoded | `02:D78E` | `08:9C0A` | Integrate position. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DD20

Primary record dispatch in the bank 80 mirror.

```asm
; Source    M   X   Instruction       Interpretation
80:DD20   8   8   LDA $0A           ; Read record ID.
80:DD22   8   8   ASL A             ; Double it for the word directory.
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; Select the bridge in the program bank.
```

### 80:FC60

ID $45 introduction.

```asm
; Source    M   X   Instruction       Interpretation
80:FC60   8   8   JSL $078AA3       ; Call introduction owner.
80:FC64   8   8   RTS               ; Return to the slot walk.
```

### 80:FCD8

ID $5D combat.

```asm
; Source    M   X   Instruction       Interpretation
80:FCD8   8   8   JSL $058E14       ; Call replacement body.
80:FCDC   8   8   RTS               ; Return to the slot walk.
```

### 07:8AA3

Introduction owner.

```asm
; Source    M   X   Instruction       Interpretation
07:8AA3   8   8   LDX $01           ; Load +01.
07:8AA5   8   8   JMP ($8AA8,X)     ; Select one of three bank 07 words.
```

### 07:8AAE

Arrival setup subtypes.

```asm
; Source    M   X   Instruction       Interpretation
07:8AAE   8   8   LDX $0B           ; Load +0B.
07:8AB0   8   8   JMP ($8AB3,X)     ; Placed subtype zero controls the introduction.
```

### 07:8AB9

Arrival program request.

```asm
; Source    M   X   Instruction       Interpretation
07:8AB9   8   8   LDA $02
07:8ABB   8   8   BNE $07:8ADC      ; Nonzero tests whether to request the program.
07:8ABD   8   8   LDY #$01
07:8ABF   8   8   LDA #$F6
07:8AC1   8   8   JSL $00856D       ; Invoke transition service.
07:8AC5   8   8   LDA #$01
07:8AC7   8   8   STA $02           ; Advance setup once.
07:8AC9   8   8   STZ $00CB         ; Clear transition bytes through $00CD and $00CA.
07:8ACC   8   8   STZ $00CC
07:8ACF   8   8   STZ $00CD
07:8AD2   8   8   STZ $00CA
07:8AD5   8   8   STZ $2131         ; Reset blending.
07:8AD8   8   8   JML $04D1CA       ; Tail-call stop service.
```

### 07:8ADC

Arrival program request.

```asm
; Source    M   X   Instruction       Interpretation
07:8ADC   8   8   LDA $02
07:8ADE   8   8   DEC A
07:8ADF   8   8   BNE $07:8AEC      ; Skip the request after setup step one.
07:8AE1   8   8   INC $02           ; Enter step two.
07:8AE3   8   8   LDA #$0D
07:8AE5   8   8   STA $1F18         ; Select program thirteen.
07:8AE8   8   8   JML $00B1DC       ; Tail-call loader.
```

### 07:8AEC

Admission and the two participant requests.

```asm
; Source    M   X   Instruction       Interpretation
07:8AEC   8   8   LDA $0040
07:8AEF   8   8   BNE $07:8B2F      ; Wait while the loader byte is nonzero.
07:8AF1   8   8   LDA #$00
07:8AF3   8   8   STA $7FCD90       ; Reset shared phase byte.
07:8AF7   8   8   LDA #$03
07:8AF9   8   8   STA $34           ; Initialize both absent bits.
07:8AFB   8   8   LDA $1FD8
07:8AFE   8   8   BIT #$02
07:8B00   8   8   BNE $07:8B05      ; Bit one set suppresses first request.
07:8B02   8   8   JSR $8DB6         ; Attempt first participant.
07:8B05   8   8   LDA $1FD8
07:8B08   8   8   AND #$0C
07:8B0A   8   8   CMP #$0C
07:8B0C   8   8   BEQ $07:8B11      ; Suppress second if bits two and three are both set.
07:8B0E   8   8   JSR $8DD1         ; Attempt second participant.
07:8B11   8   8   LDA $34
07:8B13   8   8   CMP #$03
07:8B15   8   8   BEQ $07:8B30      ; Neither allocation succeeded. Signal completion without starting fusion.
07:8B17   8   8   LDA #$02
07:8B19   8   8   STA $01           ; Enter mode two.
07:8B1B   8   8   STZ $02           ; Clear phase.
07:8B1D   8   8   REP #$30
07:8B1F  16  16   PHB
07:8B20  16  16   LDX #$0300
07:8B23  16  16   LDY #$C940
07:8B26  16  16   LDA #$00FF
07:8B29  16  16   MVN $00,$7F       ; Save 256 work bytes. Restore DB and narrow registers afterward.
07:8B2C  16  16   PLB
07:8B2D  16  16   SEP #$30
07:8B2F   8   8   RTL
```

### 07:8B30

Admission and the two participant requests.

```asm
; Source    M   X   Instruction       Interpretation
07:8B30   8   8   LDA #$01
07:8B32   8   8   STA $1FAF         ; Set completion flag.
07:8B35   8   8   INC $1F36         ; Advance transition byte.
07:8B38   8   8   JML $02D928       ; Clear the introduction slot.
```

### 07:8DB6

Arrival participant factories.

```asm
; Source    M   X   Instruction       Interpretation
07:8DB6   8   8   REP #$10
07:8DB8   8  16   JSL $02D8A7       ; Search the primary pool with X16.
07:8DBC   8  16   BNE $07:8DEA      ; Failure leaves the corresponding bit in +34.
07:8DBE   8  16   JSR $8DED         ; Activate ID $45.
07:8DC1   8  16   LDA #$02
07:8DC3   8  16   STA $000B,X       ; First subtype two.
07:8DC6   8  16   LDA #$2D
07:8DC8   8  16   STA $0011,X       ; Set first flags.
07:8DCB   8  16   LDA #$01
07:8DCD   8  16   TRB $34           ; Clear absent bit zero.
07:8DCF   8  16   BRA $07:8DEA      ; Join byte return.
```

### 07:8DD1

Second arrival participant.

```asm
; Source    M   X   Instruction       Interpretation
07:8DD1   8   8   REP #$10
07:8DD3   8  16   JSL $02D8A7       ; Search again for second participant.
07:8DD7   8  16   BNE $07:8DEA      ; Failure leaves bit one set.
07:8DD9   8  16   JSR $8DED         ; Activate ID $45.
07:8DDC   8  16   LDA #$04
07:8DDE   8  16   STA $000B,X       ; Second subtype four.
07:8DE1   8  16   LDA #$2F
07:8DE3   8  16   STA $0011,X       ; Set second flags.
07:8DE6   8  16   LDA #$02
07:8DE8   8  16   TRB $34           ; Clear absent bit one.
07:8DEA   8  16   SEP #$30          ; Restore byte widths.
07:8DEC   8   8   RTS
```

### 07:8DED

Initialize an arrival participant.

```asm
; Source    M   X   Instruction       Interpretation
07:8DED   8  16   REP #$10          ; Keep X16 for the selected slot.
07:8DEF   8  16   STZ $3A           ; Reset owner +3A.
07:8DF1   8  16   INC $0000,X       ; Activate child.
07:8DF4   8  16   LDA #$45
07:8DF6   8  16   STA $000A,X       ; Assign introduction ID.
07:8DF9   8  16   LDA #$AC
07:8DFB   8  16   STA $0016,X       ; Set selector.
07:8DFE   8  16   STZ $0018,X       ; Clear +18.
07:8E01   8  16   LDA #$04
07:8E03   8  16   STA $0012,X       ; Set child submission selector four.
07:8E06   8  16   RTS
```

### 07:8B98

Running arrival subtypes.

```asm
; Source    M   X   Instruction       Interpretation
07:8B98   8   8   LDX $0B           ; Read +0B.
07:8B9A   8   8   JMP ($8B9D,X)     ; Subtype zero selects $8BA3.
```

### 07:8BA3

Running owner phases.

```asm
; Source    M   X   Instruction       Interpretation
07:8BA3   8   8   LDX $02           ; Read +02.
07:8BA5   8   8   JMP ($8BA8,X)     ; Five even offsets.
```

### 07:8BB2

Introduction sequencing.

```asm
; Source    M   X   Instruction       Interpretation
07:8BB2   8   8   LDA $7FCD90
07:8BB6   8   8   BEQ $07:8BF0      ; Wait for a nonzero participant signal.
07:8BB8   8   8   LDA #$02
07:8BBA   8   8   STA $02           ; Select phase two.
07:8BBC   8   8   LDA #$4C
07:8BBE   8   8   SEC
07:8BBF   8   8   SBC $34
07:8BC1   8   8   STA $0008         ; Pass $4C minus absent mask.
07:8BC4   8   8   JML $02FCB1       ; Request dialogue.
```

### 07:8BC8

Introduction sequencing.

```asm
; Source    M   X   Instruction       Interpretation
07:8BC8   8   8   LDA $1F3F
07:8BCB   8   8   BMI $07:8BF0      ; Wait while the high bit is set.
07:8BCD   8   8   LDA #$02
07:8BCF   8   8   STA $7FCD90       ; Publish phase two.
07:8BD3   8   8   LDA #$80
07:8BD5   8   8   TSB $1F5F         ; Set bit seven of $1F5F.
07:8BD8   8   8   LDA #$04
07:8BDA   8   8   STA $02           ; Enter phase four.
07:8BDC   8   8   REP #$20
07:8BDE  16   8   LDX #$3E
07:8BE0  16   8   LDA #$7FFF
07:8BE3  16   8   STA $7FCB00,X     ; Initialize transition words.
07:8BE7  16   8   DEX
07:8BE8  16   8   DEX
07:8BE9  16   8   BPL $07:8BE3      ; Continue down through zero.
07:8BEB  16   8   STA $0300         ; Publish work word.
07:8BEE  16   8   SEP #$20
07:8BF0   8   8   RTL
```

### 07:8BF1

Introduction sequencing.

```asm
; Source    M   X   Instruction       Interpretation
07:8BF1   8   8   REP #$30
07:8BF3  16  16   LDA #$7FFF
07:8BF6  16  16   STA $0300         ; Refresh work word.
07:8BF9  16  16   LDA #$0020
07:8BFC  16  16   STA $0008         ; Pass 32 to the transition helper.
07:8BFF  16  16   LDX #$01C0
07:8C02  16  16   JSL $02E016       ; Invoke helper.
07:8C06  16  16   SEP #$30
07:8C08   8   8   BCS $07:8C31      ; Carry set defers advance.
07:8C0A   8   8   LDA #$80
07:8C0C   8   8   TSB $1F3F         ; Set $1F3F bit seven.
07:8C0F   8   8   LDA $05
07:8C11   8   8   STA $2126         ; Both window edges and +35,+36 start at the low X byte.
07:8C14   8   8   STA $2127
07:8C17   8   8   STA $35
07:8C19   8   8   STA $36
07:8C1B   8   8   STZ $39           ; Reset tick count.
07:8C1D   8   8   LDA #$03
07:8C1F   8   8   STA $212E         ; Configure the window registers and their mirrors.
07:8C22   8   8   STA $1FA9
07:8C25   8   8   LDA #$22
07:8C27   8   8   STA $00C5
07:8C2A   8   8   STA $2123
07:8C2D   8   8   LDA #$06
07:8C2F   8   8   STA $02           ; Select expansion phase.
07:8C31   8   8   RTL
```

### 07:8C32

Expansion tests the old left edge before subtracting.

```asm
; Source    M   X   Instruction       Interpretation
07:8C32   8   8   INC $39           ; Increment before the threshold tests.
07:8C34   8   8   LDA $39
07:8C36   8   8   CMP #$10
07:8C38   8   8   BMI $07:8C46      ; Use one through tick 15.
07:8C3A   8   8   CMP #$20
07:8C3C   8   8   BMI $07:8C42      ; Use two through tick 31.
07:8C3E   8   8   LDA #$04
07:8C40   8   8   BRA $07:8C48      ; Then choose four.
```

### 07:8C42

Expansion tests the old left edge before subtracting.

```asm
; Source    M   X   Instruction       Interpretation
07:8C42   8   8   LDA #$02
07:8C44   8   8   BRA $07:8C48      ; Join step two.
```

### 07:8C46

Expansion tests the old left edge before subtracting.

```asm
; Source    M   X   Instruction       Interpretation
07:8C46   8   8   LDA #$01          ; Step one.
07:8C48   8   8   STA $38           ; Save speed.
07:8C4A   8   8   LDA $36
07:8C4C   8   8   CMP #$FF
07:8C4E   8   8   BEQ $07:8C5E      ; A saturated right edge needs no update.
07:8C50   8   8   CLC
07:8C51   8   8   ADC $38
07:8C53   8   8   CMP #$80
07:8C55   8   8   BCS $07:8C59      ; Detect wrap.
07:8C57   8   8   LDA #$FF
07:8C59   8   8   STA $36           ; Store the right edge and publish it.
07:8C5B   8   8   STA $2127
07:8C5E   8   8   LDA $35
07:8C60   8   8   BEQ $07:8C71      ; Only zero on entry proceeds. Reaching zero by subtraction still returns first.
07:8C62   8   8   SEC
07:8C63   8   8   SBC $38
07:8C65   8   8   CMP #$F0
07:8C67   8   8   BCC $07:8C6B      ; Clamp wrapped left edge to zero.
07:8C69   8   8   LDA #$00
07:8C6B   8   8   STA $35           ; Store the left edge and publish it.
07:8C6D   8   8   STA $2126
07:8C70   8   8   RTL
```

### 07:8C71

Final expansion pass.

```asm
; Source    M   X   Instruction       Interpretation
07:8C71   8   8   LDA #$03
07:8C73   8   8   STA $7FCD90       ; Publish shared value three.
07:8C77   8   8   REP #$20
07:8C79  16   8   LDA #$7FFF
07:8C7C  16   8   LDX #$DE
07:8C7E  16   8   STA $0320,X       ; Finish the transition word loop.
07:8C81  16   8   DEX
07:8C82  16   8   DEX
07:8C83  16   8   BNE $07:8C7E      ; Repeat until X reaches zero.
07:8C85  16   8   REP #$20
07:8C87  16   8   LDA #$0001
07:8C8A  16   8   STA $00A1         ; Publish change flag.
07:8C8D  16   8   LDA #$0008
07:8C90  16   8   STA $02           ; Word store selects phase eight and clears +03. Next dispatch restores narrow registers.
07:8C92  16   8   RTL
```

### 07:8C93

Allocate the body before releasing the owner.

```asm
; Source    M   X   Instruction       Interpretation
07:8C93   8   8   LDA $7FCD90
07:8C97   8   8   CMP #$03
07:8C99   8   8   BNE $07:8CB1      ; Require exact value three.
07:8C9B   8   8   REP #$10
07:8C9D   8  16   JSL $02D8A7       ; Primary allocator tests fifteen $40-byte records from $0D18 through $1098. It returns A8 X16 and Z set on success.
07:8CA1   8  16   BNE $07:8CB1      ; Failure returns without clearing the owner, which can try again.
07:8CA3   8  16   INC $0000,X       ; Increment the free header.
07:8CA6   8  16   LDA #$5D
07:8CA8   8  16   STA $000A,X       ; Write only combat ID $5D here. No owner link is installed.
07:8CAB   8  16   SEP #$10          ; Restore byte index.
07:8CAD   8   8   JML $02D928       ; Clear the old slot through $02D928, bypassing event rearm.
```

### 07:8CB1

Allocate the body before releasing the owner.

```asm
; Source    M   X   Instruction       Interpretation
07:8CB1   8   8   SEP #$10          ; Both a failed test and a full pool leave the state intact.
07:8CB3   8   8   RTL
```

### 05:8E14

Combat dispatch.

```asm
; Source    M   X   Instruction       Interpretation
05:8E14   8   8   LDX $01           ; Load +01 as byte index.
05:8E16   8   8   JMP ($8E19,X)     ; Jump through six bank 05 words.
```

### 05:8E25

Reaction modes.

```asm
; Source    M   X   Instruction       Interpretation
05:8E25   8   8   LDA $33
05:8E27   8   8   BMI $05:8E2D      ; Negative +33 selects shared response.
05:8E29   8   8   DEC $30           ; Decrement +30.
05:8E2B   8   8   BNE $05:8E44      ; A live count enters combat now.
05:8E2D   8   8   JML $02DB3F       ; Delegate to common response.
```

### 05:8E31

Reaction modes.

```asm
; Source    M   X   Instruction       Interpretation
05:8E31   8   8   LDA #$02
05:8E33   8   8   STA $01           ; Select active mode.
05:8E35   8   8   BRA $05:8E44      ; Join combat.
```

### 05:8E37

Reaction modes.

```asm
; Source    M   X   Instruction       Interpretation
05:8E37   8   8   JSL $02DDFE       ; Alternate hold entry suppresses its ordinary submission checks.
05:8E3B   8   8   LDA $01
05:8E3D   8   8   CMP #$04
05:8E3F   8   8   BNE $05:8E44      ; Only mode four bypasses combat.
05:8E41   8   8   JMP $8FC5         ; Begin defeat.
```

### 05:8E44

Reaction modes.

```asm
; Source    M   X   Instruction       Interpretation
05:8E44   8   8   JMP $8F8E         ; Jump to active dispatch.
```

### 05:8E47

Setup dispatch.

```asm
; Source    M   X   Instruction       Interpretation
05:8E47   8   8   LDX $02           ; Index +02.
05:8E49   8   8   JMP ($8E4C,X)     ; Select the bank 05 routine.
```

### 05:8E52

Program selection and loader gate.

```asm
; Source    M   X   Instruction       Interpretation
05:8E52   8   8   LDA #$02
05:8E54   8   8   STA $02           ; Select setup two.
05:8E56   8   8   LDA #$0C
05:8E58   8   8   STA $1F18         ; Request twelve.
05:8E5B   8   8   JML $00B1DC       ; Tail-call loader.
```

### 05:8E5F

Program selection and loader gate.

```asm
; Source    M   X   Instruction       Interpretation
05:8E5F   8   8   LDA $0040
05:8E62   8   8   BEQ $05:8E65      ; Zero permits initialization.
05:8E64   8   8   RTL               ; Return in the same phase while busy.
```

### 05:8E65

Initialize the replacement record.

```asm
; Source    M   X   Instruction       Interpretation
05:8E65   8   8   REP #$30          ; Widen both registers.
05:8E67  16  16   PHB               ; Save DB.
05:8E68  16  16   LDX #$0480
05:8E6B  16  16   LDY #$CAC0
05:8E6E  16  16   LDA #$003F
05:8E71  16  16   MVN $00,$7F       ; Transfer 64 work bytes from $000480 to $7FCAC0.
05:8E74  16  16   PLB               ; Restore DB.
05:8E75  16  16   LDA #$7FFF
05:8E78  16  16   LDX #$003E
05:8E7B  16  16   STA $0480,X       ; Replace 32 source words.
05:8E7E  16  16   DEX
05:8E7F  16  16   DEX
05:8E80  16  16   BPL $05:8E7B      ; Iterate down through zero.
05:8E82  16  16   SEP #$30          ; Restore bytes.
05:8E84   8   8   LDA #$01
05:8E86   8   8   STA $00A1         ; Set change flag.
05:8E89   8   8   LDA #$02
05:8E8B   8   8   STA $1EA5         ; Set background high byte.
05:8E8E   8   8   JSL $02E15C       ; Common ID $5D row $06E45A gives assembly $69, resource $D0, contact one, HP 32 and receiver $14.
05:8E92   8   8   LDA #$02
05:8E94   8   8   STA $02           ; Temporarily set phase two.
05:8E96   8   8   STZ $01           ; Keep outer setup.
05:8E98   8   8   STZ $03           ; Reset subphase.
05:8E9A   8   8   STZ $37           ; Clear reaction timer.
05:8E9C   8   8   LDA #$08
05:8E9E   8   8   STA $26           ; Override contact to eight.
05:8EA0   8   8   STZ $27           ; Clear HP for filling.
05:8EA2   8   8   STZ $18           ; Clear +18.
05:8EA4   8   8   STZ $10           ; Clear +10.
05:8EA6   8   8   LDA #$06
05:8EA8   8   8   STA $12           ; Set submission selector six.
05:8EAA   8   8   LDA #$39
05:8EAC   8   8   STA $11           ; Set flags $39.
05:8EAE   8   8   STA $38           ; Save those flags.
05:8EB0   8   8   REP #$21          ; Widen A and clear carry.
05:8EB2  16   8   LDA #$009C
05:8EB5  16   8   ADC $1E5D
05:8EB8  16   8   STA $05           ; Store camera X plus 156.
05:8EBA  16   8   LDA #$008A
05:8EBD  16   8   CLC
05:8EBE  16   8   ADC $1E60
05:8EC1  16   8   STA $08           ; Store camera Y plus 138.
05:8EC3  16   8   CLC
05:8EC4  16   8   ADC #$0100
05:8EC7  16   8   STA $1E           ; Save Y plus another 256 in +1E.
05:8EC9  16   8   LDA #$ED91
05:8ECC  16   8   STA $20           ; Save box pointer.
05:8ECE  16   8   LDA #$F64F
05:8ED1  16   8   STA $31           ; Save transfer-table pointer.
05:8ED3  16   8   SEP #$20          ; Narrow A.
05:8ED5   8   8   LDA #$04
05:8ED7   8   8   STA $02           ; Select phase four.
05:8ED9   8   8   LDA #$1E
05:8EDB   8   8   STA $39           ; Seed +39 with thirty, replaced before timed countdown.
05:8EDD   8   8   RTL
```

### 05:8EDE

Setup four wraps the reveal callback.

```asm
; Source    M   X   Instruction       Interpretation
05:8EDE   8   8   LDX $03           ; Load +03.
05:8EE0   8   8   JSR ($8EEF,X)     ; Call a local phase, including on the final promotion update.
05:8EE3   8   8   JSL $02D636       ; Submit body.
05:8EE7   8   8   JSL $04B94A       ; Advance script.
05:8EEB   8   8   JML $04BCA2       ; Tail-call transfer service.
```

### 05:8EFB

Reveal stages.

```asm
; Source    M   X   Instruction       Interpretation
05:8EFB   8   8   LDA #$02
05:8EFD   8   8   STA $03           ; Select phase two.
05:8EFF   8   8   STZ $1F57         ; Clear progress.
05:8F02   8   8   STZ $2123         ; Clear window register.
05:8F05   8   8   STZ $00C5         ; Clear mirror.
05:8F08   8   8   LDA #$00
05:8F0A   8   8   JSL $04B967       ; Set script zero.
05:8F0E   8   8   RTS
```

### 05:8F0F

Reveal stages.

```asm
; Source    M   X   Instruction       Interpretation
05:8F0F   8   8   LDA $1F57
05:8F12   8   8   CMP #$03
05:8F14   8   8   BEQ $05:8F1B      ; Require exact progress three.
05:8F16   8   8   JSL $02E1FD       ; Otherwise process only pending work and recheck next update.
05:8F1A   8   8   RTS
```

### 05:8F1B

Reveal stages.

```asm
; Source    M   X   Instruction       Interpretation
05:8F1B   8   8   LDA #$80
05:8F1D   8   8   TRB $1F5F         ; Clear bit seven of $1F5F.
05:8F20   8   8   LDA #$1E
05:8F22   8   8   STA $39           ; Set thirty.
05:8F24   8   8   LDA #$04
05:8F26   8   8   STA $03           ; Advance to phase four.
05:8F28   8   8   RTS
```

### 05:8F29

Two thirty-count delays differ by one visit.

```asm
; Source    M   X   Instruction       Interpretation
05:8F29   8   8   DEC $39           ; Count down.
05:8F2B   8   8   BNE $05:8F28      ; Continue on visit thirty.
05:8F2D   8   8   LDA #$06
05:8F2F   8   8   STA $03           ; Select phase six.
05:8F31   8   8   LDA #$1E
05:8F33   8   8   STA $39           ; Reload thirty.
05:8F35   8   8   REP #$20
05:8F37  16   8   TDC
05:8F38  16   8   STA $1F1F         ; Publish body pointer at $1F1F.
05:8F3B  16   8   SEP #$20
05:8F3D   8   8   RTS
```

### 05:8F3E

Two thirty-count delays differ by one visit.

```asm
; Source    M   X   Instruction       Interpretation
05:8F3E   8   8   LDA $39
05:8F40   8   8   BEQ $05:8F45      ; Already zero advances on visit 31.
05:8F42   8   8   DEC $39           ; Visits one through thirty decrement then return.
05:8F44   8   8   RTS
```

### 05:8F45

Two thirty-count delays differ by one visit.

```asm
; Source    M   X   Instruction       Interpretation
05:8F45   8   8   LDA #$08
05:8F47   8   8   STA $03           ; Select phase eight.
05:8F49   8   8   RTS
```

### 05:8F4A

Two thirty-count delays differ by one visit.

```asm
; Source    M   X   Instruction       Interpretation
05:8F4A   8   8   LDA #$0A
05:8F4C   8   8   STA $03           ; Set phase ten on a separate update.
05:8F4E   8   8   LDA #$02
05:8F50   8   8   STA $39           ; Arm the two-update divider.
05:8F52   8   8   RTS
```

### 05:8F53

HP rises to 32 before the start test.

```asm
; Source    M   X   Instruction       Interpretation
05:8F53   8   8   DEC $39           ; Count down.
05:8F55   8   8   BNE $05:8F8D      ; Skip odd visits.
05:8F57   8   8   LDA #$02
05:8F59   8   8   STA $39           ; Restore two.
05:8F5B   8   8   LDA $27
05:8F5D   8   8   AND #$7F          ; Ignore high bit of HP.
05:8F5F   8   8   CMP #$20
05:8F61   8   8   BEQ $05:8F6F      ; Branch if already full, on visit 66.
05:8F63   8   8   INC A
05:8F64   8   8   ORA #$80
05:8F66   8   8   STA $27           ; Save incremented HP with bit seven set. Visit 64 stores $A0.
05:8F68   8   8   LDA #$15
05:8F6A   8   8   JSL $01802B       ; Issue a service command after each increment.
05:8F6E   8   8   RTS
```

### 05:8F6F

HP rises to 32 before the start test.

```asm
; Source    M   X   Instruction       Interpretation
05:8F6F   8   8   LDA #$02
05:8F71   8   8   STA $01           ; Enter combat.
05:8F73   8   8   STZ $02           ; Reset action.
05:8F75   8   8   STZ $03           ; Reset subphase.
05:8F77   8   8   LDA $28
05:8F79   8   8   STA $1F57         ; Save receiver $14 into the former progress byte.
05:8F7C   8   8   LDA #$0A
05:8F7E   8   8   STA $39           ; Seed ten idle updates.
05:8F80   8   8   JSR $92FC         ; Request primary ID $43 subtype zero.
05:8F83   8   8   JSL $04D1EF       ; Run start helper even on allocation failure.
05:8F87   8   8   LDA #$22
05:8F89   8   8   JSL $0084BC       ; Issue control command.
05:8F8D   8   8   RTS
```

### 05:8F8E

Actions precede the weapon and player scans.

```asm
; Source    M   X   Instruction       Interpretation
05:8F8E   8   8   JSL $04D8D5       ; If masked player HP is zero, $04D8D5 writes one to +30.
05:8F92   8   8   JSL $02DF64       ; Process response timer.
05:8F96   8   8   LDX $02           ; Index +02.
05:8F98   8   8   JSR ($8FF4,X)     ; Call the action before checking contact.
05:8F9B   8   8   JSL $02D636       ; Refresh submission.
05:8F9F   8   8   JSL $04CB74       ; Scan weapons first.
05:8FA3   8   8   BMI $05:8FC5      ; Negative result enters defeat.
05:8FA5   8   8   BNE $05:8FB1      ; Positive bypasses player contact.
05:8FA7   8   8   LDA $27
05:8FA9   8   8   BEQ $05:8FC5      ; Zero also enters defeat if HP byte is zero.
05:8FAB   8   8   JSL $04CB31       ; Only a zero result with nonzero HP reaches player contact.
05:8FAF   8   8   BRA $05:8FDD      ; Publish state.
```

### 05:8FB1

Actions precede the weapon and player scans.

```asm
; Source    M   X   Instruction       Interpretation
05:8FB1   8   8   LDA #$21
05:8FB3   8   8   JSL $018000       ; Send command.
05:8FB7   8   8   LDA #$3C
05:8FB9   8   8   STA $37           ; Set response count sixty.
05:8FBB   8   8   LDA #$01
05:8FBD   8   8   STA $28           ; Select receiver one temporarily.
05:8FBF   8   8   LDA #$0E
05:8FC1   8   8   TRB $11           ; Clear bits $0E of +11.
05:8FC3   8   8   BRA $05:8FDD      ; Join publication.
```

### 05:8FC5

Start defeat or publish current combat state.

```asm
; Source    M   X   Instruction       Interpretation
05:8FC5   8   8   LDA #$04
05:8FC7   8   8   STA $01           ; Set mode four.
05:8FC9   8   8   STZ $02           ; Reset action.
05:8FCB   8   8   STZ $03           ; Reset phase.
05:8FCD   8   8   STZ $3A           ; Reset defeat state.
05:8FCF   8   8   STZ $34           ; Clear completion.
05:8FD1   8   8   LDY #$01
05:8FD3   8   8   LDA #$F6
05:8FD5   8   8   JSL $00856D       ; Request transition.
05:8FD9   8   8   JSL $04D1CA       ; Invoke stop helper.
05:8FDD   8   8   LDA $01
05:8FDF   8   8   STA $1F54         ; Publish mode.
05:8FE2   8   8   LDA $02
05:8FE4   8   8   STA $1F55         ; Publish action.
05:8FE7   8   8   LDA $03
05:8FE9   8   8   STA $1F56         ; Publish phase.
05:8FEC   8   8   JSL $04B94A       ; Advance animation afterward.
05:8FF0   8   8   JML $04BCA2       ; Tail-transfer to pending service.
```

### 05:8FFC

Idle chooses an action on timer expiry.

```asm
; Source    M   X   Instruction       Interpretation
05:8FFC   8   8   DEC $39           ; Decrement +39.
05:8FFE   8   8   BNE $05:900D      ; Nonzero returns.
05:9000   8   8   STZ $03           ; Clear subphase.
05:9002   8   8   LDA $09DD         ; Read low byte of integer player X without camera subtraction.
05:9005   8   8   CMP #$A0
05:9007   8   8   BCC $05:900E      ; Below 160 draw one random number.
05:9009   8   8   LDA #$06
05:900B   8   8   STA $02           ; Otherwise choose orbs with no draw.
05:900D   8   8   RTS
```

### 05:900E

Idle chooses an action on timer expiry.

```asm
; Source    M   X   Instruction       Interpretation
05:900E   8   8   JSL $04BE35       ; Advance RNG.
05:9012   8   8   AND #$01
05:9014   8   8   BEQ $05:901B      ; Even chooses cannon.
05:9016   8   8   LDA #$04
05:9018   8   8   STA $02           ; Odd chooses hands.
05:901A   8   8   RTS
```

### 05:901B

Idle chooses an action on timer expiry.

```asm
; Source    M   X   Instruction       Interpretation
05:901B   8   8   LDA #$02
05:901D   8   8   STA $02           ; Set action two. Count draw occurs next dispatch.
05:901F   8   8   RTS
```

### 05:9020

Cannon phases.

```asm
; Source    M   X   Instruction       Interpretation
05:9020   8   8   LDX $03           ; Read +03.
05:9022   8   8   JMP ($9025,X)     ; Eight words.
```

### 05:9035

Choose volley count and aim.

```asm
; Source    M   X   Instruction       Interpretation
05:9035   8   8   JSL $04BE35       ; Draw again.
05:9039   8   8   AND #$03
05:903B   8   8   INC A
05:903C   8   8   STA $35           ; Save low two bits plus one, one to four volleys.
05:903E   8   8   LDA #$02
05:9040   8   8   STA $03           ; Select phase two.
05:9042   8   8   LDA #$14
05:9044   8   8   STA $39           ; Set twenty.
05:9046   8   8   JSR $92A9         ; Try projectile $1D subtype four.
05:9049   8   8   LDA #$02
05:904B   8   8   JSL $04B967       ; Start script two even if allocation failed.
05:904F   8   8   RTS
```

### 05:9050

Choose volley count and aim.

```asm
; Source    M   X   Instruction       Interpretation
05:9050   8   8   DEC $39           ; Count down.
05:9052   8   8   BNE $05:905A      ; Nonzero returns.
05:9054   8   8   LDA #$04
05:9056   8   8   STA $03           ; Select height comparison for next dispatch.
05:9058   8   8   STZ $3B           ; Clear stationary marker.
05:905A   8   8   RTS
```

### 05:905B

Height test uses low Y bytes.

```asm
; Source    M   X   Instruction       Interpretation
05:905B   8   8   LDA $09E0         ; Read player Y low byte.
05:905E   8   8   CMP $08
05:9060   8   8   BCC $05:9077      ; Lower unsigned value than body Y selects rise.
05:9062   8   8   LDA #$08
05:9064   8   8   STA $03           ; Otherwise enter fire.
05:9066   8   8   STA $3B           ; Save stationary value eight.
05:9068   8   8   STZ $36           ; Clear launch latch.
05:906A   8   8   LDA #$04
05:906C   8   8   JSL $04B967       ; Set script four.
05:9070   8   8   LDA #$46
05:9072   8   8   JSL $01802B       ; Issue command.
05:9076   8   8   RTS
```

### 05:9077

Height test uses low Y bytes.

```asm
; Source    M   X   Instruction       Interpretation
05:9077   8   8   LDA #$50
05:9079   8   8   STA $39           ; Limit rise to eighty steps.
05:907B   8   8   LDA #$06
05:907D   8   8   STA $03           ; Select phase six.
05:907F   8   8   REP #$20
05:9081  16   8   STZ $1A           ; Clear X speed.
05:9083  16   8   STZ $1C           ; Clear Y speed.
05:9085  16   8   STZ $1E           ; Clear acceleration pair.
05:9087  16   8   SEP #$20
05:9089   8   8   LDA #$40
05:908B   8   8   STA $1E           ; Set acceleration 64.
05:908D   8   8   JMP $9364         ; Tail jump to auxiliary requests.
```

### 05:9090

Rise checks integer Y before movement.

```asm
; Source    M   X   Instruction       Interpretation
05:9090   8   8   LDY #$20
05:9092   8   8   JSL $02DAB8       ; Compare unsigned playerY minus bodyY plus 32 against 64.
05:9096   8   8   BCS $05:90AB      ; Outside [-32,32) takes one rise step. Equality at -32 fires.
05:9098   8   8   LDA #$08
05:909A   8   8   STA $03           ; Enter fire.
05:909C   8   8   STZ $36           ; Clear latch.
05:909E   8   8   LDA #$04
05:90A0   8   8   JSL $04B967       ; Set script four.
05:90A4   8   8   LDA #$46
05:90A6   8   8   JSL $01802B       ; Issue command.
05:90AA   8   8   RTS
```

### 05:90AB

Rise checks integer Y before movement.

```asm
; Source    M   X   Instruction       Interpretation
05:90AB   8   8   INC $1EA4         ; Increment background low byte.
05:90AE   8   8   DEC $08           ; Decrement Y low byte without high-byte borrow.
05:90B0   8   8   DEC $39           ; Consume one step.
05:90B2   8   8   BNE $05:90B8      ; Nonzero continues rise.
05:90B4   8   8   LDA #$0A
05:90B6   8   8   STA $03           ; Timeout selects drop without firing.
05:90B8   8   8   RTS
```

### 05:90B9

Wave release.

```asm
; Source    M   X   Instruction       Interpretation
05:90B9   8   8   LDA $36
05:90BB   8   8   BNE $05:90C8      ; A prior launch skips the marker test.
05:90BD   8   8   LDA $0F
05:90BF   8   8   BIT #$40
05:90C1   8   8   BEQ $05:90DD      ; Without bit six return before checking completion.
05:90C3   8   8   INC $36           ; Latch before allocation.
05:90C5   8   8   JSR $92BB         ; Attempt projectile subtype zero once.
05:90C8   8   8   LDA $0F
05:90CA   8   8   BPL $05:90DD      ; Require bit seven to finish.
05:90CC   8   8   LDA $3B
05:90CE   8   8   BEQ $05:90D9      ; An airborne shot enters drop.
05:90D0   8   8   LDA #$30
05:90D2   8   8   STA $39           ; Stationary shot sets 48.
05:90D4   8   8   LDA #$0C
05:90D6   8   8   STA $03           ; Enter recovery.
05:90D8   8   8   RTS
```

### 05:90D9

Wave release.

```asm
; Source    M   X   Instruction       Interpretation
05:90D9   8   8   LDA #$0A
05:90DB   8   8   STA $03           ; Airborne branch sets phase ten.
05:90DD   8   8   RTS
```

### 05:90DE

Drop integrates before landing.

```asm
; Source    M   X   Instruction       Interpretation
05:90DE   8   8   JSL $02D6F8       ; Apply velocity change and integrate.
05:90E2   8   8   LDA $08
05:90E4   8   8   SEC
05:90E5   8   8   SBC $24           ; Subtract previous integer Y low byte.
05:90E7   8   8   STA $0000         ; Store difference.
05:90EA   8   8   LDA $1EA4
05:90ED   8   8   SEC
05:90EE   8   8   SBC $0000
05:90F1   8   8   STA $1EA4         ; Subtract from background low byte.
05:90F4   8   8   LDA $08
05:90F6   8   8   CMP #$8A
05:90F8   8   8   BCC $05:9125      ; Below 138 return.
05:90FA   8   8   REP #$20
05:90FC  16   8   LDA $1E60
05:90FF  16   8   CLC
05:9100  16   8   ADC #$008A
05:9103  16   8   STA $08           ; Clamp integer Y to camera plus 138, leaving the fraction.
05:9105  16   8   LDA #$0280
05:9108  16   8   STA $1EA4         ; Set background word $0280.
05:910B  16   8   SEP #$20
05:910D   8   8   LDA #$1E
05:910F   8   8   LDX #$02
05:9111   8   8   LDY #$01
05:9113   8   8   JSL $04D599       ; Request impact.
05:9117   8   8   LDA #$30
05:9119   8   8   STA $39           ; Set 48.
05:911B   8   8   LDA #$0C
05:911D   8   8   STA $03           ; Select recovery.
05:911F   8   8   LDA #$48
05:9121   8   8   JSL $01802B       ; Send command.
05:9125   8   8   RTS
```

### 05:9126

Recovery and closing.

```asm
; Source    M   X   Instruction       Interpretation
05:9126   8   8   DEC $39           ; Count down.
05:9128   8   8   BNE $05:9143      ; Nonzero returns.
05:912A   8   8   DEC $35           ; Decrement volley count.
05:912C   8   8   BEQ $05:9135      ; Zero selects close.
05:912E   8   8   LDA #$04
05:9130   8   8   STA $03           ; Otherwise repeat height comparison without another aim delay.
05:9132   8   8   STZ $3B           ; Clear stationary marker.
05:9134   8   8   RTS
```

### 05:9135

Recovery and closing.

```asm
; Source    M   X   Instruction       Interpretation
05:9135   8   8   LDA #$0E
05:9137   8   8   STA $03           ; Select closing phase.
05:9139   8   8   LDA #$1E
05:913B   8   8   STA $39           ; Set thirty.
05:913D   8   8   LDA #$03
05:913F   8   8   JSL $04B967       ; Start script three.
05:9143   8   8   RTS
```

### 05:9144

Recovery and closing.

```asm
; Source    M   X   Instruction       Interpretation
05:9144   8   8   DEC $39           ; Count down.
05:9146   8   8   BNE $05:9154      ; Wait while nonzero.
05:9148   8   8   LDA #$3C
05:914A   8   8   STA $39           ; Set idle delay sixty.
05:914C   8   8   STZ $02           ; Reset action.
05:914E   8   8   LDA #$00
05:9150   8   8   JSL $04B967       ; Set script zero.
05:9154   8   8   RTS
```

### 05:9155

Hand phases.

```asm
; Source    M   X   Instruction       Interpretation
05:9155   8   8   LDX $03           ; Index +03.
05:9157   8   8   JMP ($915A,X)     ; Select one of five phases.
```

### 05:9164

Hand markers and explicit completion bits.

```asm
; Source    M   X   Instruction       Interpretation
05:9164   8   8   LDA #$02
05:9166   8   8   STA $03           ; Select phase two.
05:9168   8   8   LDA #$00
05:916A   8   8   STA $7FCD90       ; Clear shared byte.
05:916E   8   8   LDA #$05
05:9170   8   8   JSL $04B967       ; Set script five.
05:9174   8   8   RTS
```

### 05:9175

Hand markers and explicit completion bits.

```asm
; Source    M   X   Instruction       Interpretation
05:9175   8   8   LDA $0F
05:9177   8   8   BIT #$40
05:9179   8   8   BEQ $05:9182      ; Wait for bit six.
05:917B   8   8   JSR $9311         ; Try primary $43 subtype two.
05:917E   8   8   LDA #$04
05:9180   8   8   STA $03           ; Enter response wait even after failure.
05:9182   8   8   RTS
```

### 05:9183

Hand markers and explicit completion bits.

```asm
; Source    M   X   Instruction       Interpretation
05:9183   8   8   LDA $7FCD90       ; Read shared flags.
05:9187   8   8   BIT #$01
05:9189   8   8   BNE $05:919C      ; Bit zero wins over bit one.
05:918B   8   8   BIT #$02
05:918D   8   8   BEQ $05:919B      ; Neither bit set keeps waiting.
05:918F   8   8   LDA #$3C
05:9191   8   8   STA $39           ; Bit one alone sets sixty.
05:9193   8   8   STZ $02           ; Idle.
05:9195   8   8   LDA #$00
05:9197   8   8   JSL $04B967       ; Set script zero.
05:919B   8   8   RTS
```

### 05:919C

Hand markers and explicit completion bits.

```asm
; Source    M   X   Instruction       Interpretation
05:919C   8   8   LDA #$06
05:919E   8   8   STA $03           ; Arm punch.
05:91A0   8   8   LDA #$06
05:91A2   8   8   JSL $04B967       ; Set script six.
05:91A6   8   8   RTS
```

### 05:91A7

Hand markers and explicit completion bits.

```asm
; Source    M   X   Instruction       Interpretation
05:91A7   8   8   LDA $0F
05:91A9   8   8   BIT #$40
05:91AB   8   8   BEQ $05:91B4      ; Wait for bit six.
05:91AD   8   8   JSR $9323         ; Try primary $43 subtype four.
05:91B0   8   8   LDA #$08
05:91B2   8   8   STA $03           ; Enter final response wait even on failure.
05:91B4   8   8   RTS
```

### 05:91B5

Hand markers and explicit completion bits.

```asm
; Source    M   X   Instruction       Interpretation
05:91B5   8   8   LDA $7FCD90
05:91B9   8   8   BPL $05:91C7      ; Require shared bit seven.
05:91BB   8   8   LDA #$3C
05:91BD   8   8   STA $39           ; Set sixty.
05:91BF   8   8   STZ $02           ; Idle.
05:91C1   8   8   LDA #$00
05:91C3   8   8   JSL $04B967       ; Set script zero.
05:91C7   8   8   RTS
```

### 05:91C8

Orb phases.

```asm
; Source    M   X   Instruction       Interpretation
05:91C8   8   8   LDX $03           ; Index +03.
05:91CA   8   8   JMP ($91CD,X)     ; Three words.
```

### 05:91D3

Orb tracking requires exact value three.

```asm
; Source    M   X   Instruction       Interpretation
05:91D3   8   8   LDA #$1E
05:91D5   8   8   STA $39           ; Set thirty.
05:91D7   8   8   LDA #$02
05:91D9   8   8   STA $03           ; Select phase two.
05:91DB   8   8   LDA #$01
05:91DD   8   8   JSL $04B967       ; Set script one.
05:91E1   8   8   RTS
```

### 05:91E2

Orb tracking requires exact value three.

```asm
; Source    M   X   Instruction       Interpretation
05:91E2   8   8   DEC $39           ; Decrement timer.
05:91E4   8   8   BNE $05:91F3      ; Wait until zero.
05:91E6   8   8   LDA #$00
05:91E8   8   8   STA $7FCD91       ; Clear completion byte.
05:91EC   8   8   JSR $927F         ; Try two allocations.
05:91EF   8   8   LDA #$04
05:91F1   8   8   STA $03           ; Enter tracking even after failure.
05:91F3   8   8   RTS
```

### 05:91F4

Orb tracking requires exact value three.

```asm
; Source    M   X   Instruction       Interpretation
05:91F4   8   8   LDA $7FCD91       ; Read $7FCD91.
05:91F8   8   8   CMP #$03
05:91FA   8   8   BNE $05:9208      ; A value other than three keeps waiting. No local timeout.
05:91FC   8   8   LDA #$3C
05:91FE   8   8   STA $39           ; Set sixty.
05:9200   8   8   STZ $02           ; Idle.
05:9202   8   8   LDA #$00
05:9204   8   8   JSL $04B967       ; Set script zero.
05:9208   8   8   RTS
```

### 05:9209

Defeat dispatch.

```asm
; Source    M   X   Instruction       Interpretation
05:9209   8   8   LDX $3A           ; Read +3A.
05:920B   8   8   JMP ($920E,X)     ; Six word targets.
```

### 05:921A

Defeat and delayed release.

```asm
; Source    M   X   Instruction       Interpretation
05:921A   8   8   LDA #$1E
05:921C   8   8   STA $39           ; Set thirty.
05:921E   8   8   LDA $38
05:9220   8   8   TSB $11           ; Merge saved flags.
05:9222   8   8   LDA #$02
05:9224   8   8   STA $3A           ; Select phase two.
05:9226   8   8   DEC $39           ; First decrement occurs on this same call.
05:9228   8   8   BNE $05:924B      ; Nonzero submits.
05:922A   8   8   LDA #$04
05:922C   8   8   STA $3A           ; Set four.
05:922E   8   8   BRA $05:924B      ; Submit.
```

### 05:9230

Defeat and delayed release.

```asm
; Source    M   X   Instruction       Interpretation
05:9230   8   8   LDA #$06
05:9232   8   8   STA $3A           ; Set six.
05:9234   8   8   BRA $05:924B      ; Submit.
```

### 05:9236

Defeat and delayed release.

```asm
; Source    M   X   Instruction       Interpretation
05:9236   8   8   STZ $00CB         ; Clear three transition bytes.
05:9239   8   8   STZ $00CC
05:923C   8   8   STZ $00CD
05:923F   8   8   LDA #$08
05:9241   8   8   STA $3A           ; Set eight.
05:9243   8   8   STA $0B           ; Also write +0B.
05:9245   8   8   STZ $1F1F         ; Clear low owner byte.
05:9248   8   8   STZ $1F20         ; Clear high byte.
05:924B   8   8   JML $02D636       ; Tail-submit.
```

### 05:924F

Defeat and delayed release.

```asm
; Source    M   X   Instruction       Interpretation
05:924F   8   8   LDA $39
05:9251   8   8   BEQ $05:9257      ; Zero runs sequence.
05:9253   8   8   DEC $39           ; Otherwise decrement.
05:9255   8   8   BRA $05:924B      ; Submit.
```

### 05:9257

Defeat and delayed release.

```asm
; Source    M   X   Instruction       Interpretation
05:9257   8   8   JSL $3FE1C9       ; Call sequence helper.
05:925B   8   8   LDA $34
05:925D   8   8   BMI $05:9266      ; Negative skips flag clear.
05:925F   8   8   BEQ $05:926E      ; Zero waits.
05:9261   8   8   LDA #$02
05:9263   8   8   TRB $00C1         ; Positive clears global bit one.
05:9266   8   8   LDA #$0A
05:9268   8   8   STA $3A           ; Set phase ten.
05:926A   8   8   LDA #$1E
05:926C   8   8   STA $39           ; Set thirty.
05:926E   8   8   RTL
```

### 05:926F

Defeat and delayed release.

```asm
; Source    M   X   Instruction       Interpretation
05:926F   8   8   DEC $39           ; Decrement.
05:9271   8   8   BNE $05:926E      ; Wait while nonzero.
05:9273   8   8   LDA #$01
05:9275   8   8   STA $1FAF         ; Mark complete.
05:9278   8   8   INC $1F36         ; Advance transition byte.
05:927B   8   8   JML $02D928       ; Clear record without touching any source link.
```

### 05:927F

Attempt two projectile-pool allocations.

```asm
; Source    M   X   Instruction       Interpretation
05:927F   8   8   REP #$10
05:9281   8  16   JSL $02D8DE       ; Search $40-byte slots starting at $1318. Result A8 X16.
05:9285   8  16   BNE $05:92C9      ; Failure returns and skips the second request.
05:9287   8  16   JSR $92CC         ; Initialize projectile.
05:928A   8  16   LDA #$02
05:928C   8  16   STA $000B,X       ; First subtype two.
05:928F   8  16   LDA #$01
05:9291   8  16   STA $003A,X       ; Give first completion mask one.
05:9294   8  16   JSL $02D8DE       ; Try another slot.
05:9298   8  16   BNE $05:92C9      ; Failure keeps the first child.
05:929A   8  16   JSR $92CC         ; Initialize second projectile.
05:929D   8  16   LDA #$02
05:929F   8  16   STA $000B,X       ; Second subtype two.
05:92A2   8  16   LDA #$02
05:92A4   8  16   STA $003A,X       ; Give second mask two.
05:92A7   8  16   BRA $05:92C9      ; Join return.
```

### 05:92A9

Cannon helper and wave allocation.

```asm
; Source    M   X   Instruction       Interpretation
05:92A9   8   8   REP #$10
05:92AB   8  16   JSL $02D8DE       ; Search projectile pool.
05:92AF   8  16   BNE $05:92C9      ; Failure returns.
05:92B1   8  16   JSR $92CC         ; Initialize child.
05:92B4   8  16   LDA #$04
05:92B6   8  16   STA $000B,X       ; Set subtype four.
05:92B9   8  16   BRA $05:92C9      ; Join return.
```

### 05:92BB

Wave allocation.

```asm
; Source    M   X   Instruction       Interpretation
05:92BB   8   8   REP #$10
05:92BD   8  16   JSL $02D8DE       ; Search for wave slot.
05:92C1   8  16   BNE $05:92C9      ; Failure returns.
05:92C3   8  16   JSR $92CC         ; Initialize wave.
05:92C6   8  16   STZ $000B,X       ; Set subtype zero.
05:92C9   8  16   SEP #$30          ; Restore byte registers.
05:92CB   8   8   RTS
```

### 05:92CC

Projectile constructor.

```asm
; Source    M   X   Instruction       Interpretation
05:92CC   8  16   REP #$10
05:92CE   8  16   INC $0000,X       ; Activate slot.
05:92D1   8  16   LDA #$1D
05:92D3   8  16   STA $000A,X       ; Assign projectile ID $1D.
05:92D6   8  16   LDA $16
05:92D8   8  16   STA $0016,X       ; Copy assembly.
05:92DB   8  16   STZ $0018,X       ; Clear +18.
05:92DE   8  16   LDA $11
05:92E0   8  16   ORA $38
05:92E2   8  16   ORA #$30
05:92E4   8  16   INC A
05:92E5   8  16   INC A
05:92E6   8  16   STA $0011,X       ; Combine flags and increment twice.
05:92E9   8  16   REP #$20
05:92EB  16  16   LDA $05
05:92ED  16  16   STA $0005,X       ; Copy integer X.
05:92F0  16  16   LDA $08
05:92F2  16  16   STA $0008,X       ; Copy integer Y.
05:92F5  16  16   TDC
05:92F6  16  16   STA $003E,X       ; Save body pointer in child +3E.
05:92F9  16  16   SEP #$20          ; Return A8 X16.
05:92FB   8  16   RTS
```

### 05:92FC

Primary-pool requests for the guard and two hands.

```asm
; Source    M   X   Instruction       Interpretation
05:92FC   8   8   REP #$10
05:92FE   8  16   JSL $02D8A7       ; Try primary allocation.
05:9302   8  16   BNE $05:9333      ; Failure returns.
05:9304   8  16   JSR $9336         ; Initialize child.
05:9307   8  16   STZ $000B,X       ; Set guard subtype zero.
05:930A   8  16   LDA $28
05:930C   8  16   STA $0028,X       ; Copy receiver.
05:930F   8  16   BRA $05:9333      ; Join return.
```

### 05:9311

Request the hook.

```asm
; Source    M   X   Instruction       Interpretation
05:9311   8   8   REP #$10
05:9313   8  16   JSL $02D8A7       ; Try hook.
05:9317   8  16   BNE $05:9333      ; Failure returns.
05:9319   8  16   JSR $9336         ; Initialize hook.
05:931C   8  16   LDA #$02
05:931E   8  16   STA $000B,X       ; Set subtype two.
05:9321   8  16   BRA $05:9333      ; Join return.
```

### 05:9323

Request the punch.

```asm
; Source    M   X   Instruction       Interpretation
05:9323   8   8   REP #$10
05:9325   8  16   JSL $02D8A7       ; Try punch.
05:9329   8  16   BNE $05:9333      ; Failure returns.
05:932B   8  16   JSR $9336         ; Initialize punch.
05:932E   8  16   LDA #$04
05:9330   8  16   STA $000B,X       ; Set subtype four.
05:9333   8  16   SEP #$30          ; Restore byte widths.
05:9335   8   8   RTS
```

### 05:9336

Primary child constructor.

```asm
; Source    M   X   Instruction       Interpretation
05:9336   8  16   REP #$10
05:9338   8  16   INC $0000,X       ; Activate slot.
05:933B   8  16   LDA #$43
05:933D   8  16   STA $000A,X       ; Set primary ID $43.
05:9340   8  16   LDA $16
05:9342   8  16   STA $0016,X       ; Copy assembly.
05:9345   8  16   STZ $0018,X       ; Clear +18.
05:9348   8  16   LDA $11
05:934A   8  16   ORA $38
05:934C   8  16   ORA #$30
05:934E   8  16   STA $0011,X       ; Store combined flags.
05:9351   8  16   REP #$20
05:9353  16  16   LDA $05
05:9355  16  16   STA $0005,X       ; Copy integer X.
05:9358  16  16   LDA $08
05:935A  16  16   STA $0008,X       ; Copy integer Y.
05:935D  16  16   TDC
05:935E  16  16   STA $003E,X       ; Save 16-bit owner in child +3E.
05:9361  16  16   SEP #$20          ; Return A8 X16.
05:9363   8  16   RTS
```

### 05:9364

Rise auxiliary requests.

```asm
; Source    M   X   Instruction       Interpretation
05:9364   8   8   REP #$10
05:9366   8  16   LDA #$02
05:9368   8  16   STA $3A           ; Start at two.
05:936A   8  16   JSL $02D859       ; Allocate $20-byte auxiliary record with X16.
05:936E   8  16   BNE $05:939B      ; Failure ends the loop.
05:9370   8  16   INC $0000,X       ; Activate slot.
05:9373   8  16   LDA #$1A
05:9375   8  16   STA $000A,X       ; Set ID $1A.
05:9378   8  16   LDA $16
05:937A   8  16   STA $0016,X       ; Copy assembly.
05:937D   8  16   STZ $0018,X       ; Clear +18.
05:9380   8  16   LDA $11
05:9382   8  16   ORA $38
05:9384   8  16   INC A
05:9385   8  16   INC A
05:9386   8  16   STA $0011,X       ; Store combined flags plus two.
05:9389   8  16   LDA $3A
05:938B   8  16   ASL A
05:938C   8  16   STA $000B,X       ; Write twice the counter, producing subtypes four, two, zero.
05:938F   8  16   REP #$20
05:9391  16  16   TDC
05:9392  16  16   STA $001E,X       ; Store owner at child +1E.
05:9395  16  16   SEP #$20
05:9397   8  16   DEC $3A           ; Decrement count.
05:9399   8  16   BPL $05:936A      ; Repeat through zero.
05:939B   8  16   SEP #$30          ; Restore bytes.
05:939D   8   8   RTS
```

### 02:DAB8

Rise range helper with Y equal to 32.

```asm
; Source    M   X   Instruction       Interpretation
02:DAB8   8   8   PHP               ; Preserve caller status.
02:DAB9   8   8   REP #$20
02:DABB  16   8   TYA
02:DABC  16   8   AND #$00FF
02:DABF  16   8   STA $0000         ; Save unsigned radius.
02:DAC2  16   8   ASL A
02:DAC3  16   8   STA $0002         ; Save twice the radius.
02:DAC6  16   8   LDA $09E0
02:DAC9  16   8   SEC
02:DACA  16   8   SBC $08           ; Subtract integer body Y.
02:DACC  16   8   CLC
02:DACD  16   8   ADC $0000         ; Add radius.
02:DAD0  16   8   CMP $0002         ; Compare with doubled radius.
02:DAD3  16   8   BCS $02:DAD8      ; Carry set takes the outside exit.
02:DAD5  16   8   PLP               ; Restore status.
```

### 02:DAD6

In range.

```asm
; Source    M   X   Instruction       Interpretation
02:DAD6   8   8   CLC               ; Return carry clear for an in-range position.
02:DAD7   8   8   RTL
```

### 02:DAD8

Outside range.

```asm
; Source    M   X   Instruction       Interpretation
02:DAD8  16   8   PLP               ; Restore status on outside path.
```

### 02:DAD9

Outside range.

```asm
; Source    M   X   Instruction       Interpretation
02:DAD9   8   8   SEC               ; Return carry set.
02:DADA   8   8   RTL
```

### 02:DF64

Body receiver restoration on a later combat pass.

```asm
; Source    M   X   Instruction       Interpretation
02:DF64   8   8   LDA $37
02:DF66   8   8   BNE $02:DF6D      ; Nonzero begins timed branch.
02:DF68   8   8   LDA $38
02:DF6A   8   8   TSB $11           ; Otherwise merge saved flags.
02:DF6C   8   8   RTL
```

### 02:DF6D

Body receiver restoration on a later combat pass.

```asm
; Source    M   X   Instruction       Interpretation
02:DF6D   8   8   LDA #$0E
02:DF6F   8   8   TRB $11           ; Clear bits $0E.
02:DF71   8   8   LDA $09CC
02:DF74   8   8   LSR A
02:DF75   8   8   LSR A
02:DF76   8   8   BCC $02:DF7C      ; Clock bit one chooses flag display.
02:DF78   8   8   LDA $38
02:DF7A   8   8   TSB $11           ; Merge saved flags.
02:DF7C   8   8   DEC $37           ; Decrement +37.
02:DF7E   8   8   BNE $02:DF89      ; Wait until zero.
02:DF80   8   8   LDA $38
02:DF82   8   8   TSB $11           ; Restore flags.
02:DF84   8   8   LDA $1F57
02:DF87   8   8   STA $28           ; Restore saved receiver from $1F57 before the next scan.
02:DF89   8   8   RTL
```

### 08:9C0A

Orb departure contribution.

```asm
; Source    M   X   Instruction       Interpretation
08:9C0A   8   8   JSL $02D78E       ; Integrate position.
08:9C0E   8   8   LDA $0E
08:9C10   8   8   BNE $08:9C20      ; Nonzero submission bypasses this departure branch.
08:9C12   8   8   LDA $7FCD91       ; Load shared completion byte.
08:9C16   8   8   ORA $3A           ; OR in child +3A.
08:9C18   8   8   STA $7FCD91       ; Publish this mask.
08:9C1C   8   8   LDA #$04
08:9C1E   8   8   STA $01           ; Select retirement state.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `docs/bosses/encounters/X3-Godkarmachine.md`
- `XSharp.Bosses.X3/Controllers/GodkarmachineControl.cs`
- `XSharp.Bosses.X3/Godkarmachine.cs`
- `XSharp.Tests/GodkarmachineTests.cs`
- `XSharp.LevelSandbox/Assets/Levels/X3/10.xlevel`
- `XSharp/Engine/StageProgress.cs`
- `XSharp.Bosses.X3/GodkarmachineShot.cs`
- `XSharp.Bosses.X3/GodkarmachinePart.cs`

## Open questions

- Both full routine spans, the hand and projectile spans, and the 38 receiver bytes matched the local hashes or damage constants in GodkarmachineTests and GodkarmachineControl. These comparisons were made directly with the supplied image. No executable or test suite was run.
- The game can retry the $5D request when the primary pool is full. XSharp keeps one owner over both phases. The two-step native orb allocation may leave only the first child. Its mask one alone cannot satisfy exact equality with three. Native hand requests also enter their wait on failure. Check other writers, cleanup and actual pool saturation before inferring an indefinite wait. The managed controller tests live references and TryCreate can return null.
- In a rising pass with body Y 138 and player Y 106, the native bound includes -32. GodkarmachineControl.Rise requires absolute distance below 32, so it decrements Y first. From identical idle expiry the managed branch also sets up a chosen attack immediately. The native selection stores +02 and returns before the next phase begins. These are static timing differences, independent of whether the same positions occur in play.
- A positive hit result bypasses the local player contact call. Godkarmachine performs its victim intersection before CheckFirstX3Weapon. Compare simultaneous overlaps, captures and hit guards in an original trace. Single-survivor entries, transition duration, full child logic and gameplay parity remain unresolved.
