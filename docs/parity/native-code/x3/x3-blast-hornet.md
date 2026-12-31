# X3 — Blast Hornet targeting, return and swarm selection

X3 USA event $53 forces 8-bit A and indexes with an actor direct page. The dive and return share the wrapped, integer 32-direction selector but use different targets and speeds. The post-return HP override follows the volley decision. A static discrepancy appears in BlastHornetControl.AdvanceTracker. With both tracker flags clear and no bee capacity, native dispatch stays at $08. The managed BeesRemaining == 0 branch selects EndSignal instead. Four successful bees with no tracker notification are a focused regression case. The next expiry or lock should select EndSignal on a later dispatch.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Shared low RAM | $0D18 | 960 | Fifteen actor records with stride $40 before exclusive upper bound $10D8. The active record supplies the direct page used by event $53 and the owner address copied to shot records. | `80:DCC2`, `80:DCC5`, `80:DCC8`, `80:DCD7`, `80:DCDA`, `39:A292` |
| Blast Hornet direct page | +$0A | 1 | Event ID $53 selects the stub at $80:FCA6. Doubling the ID aligns the word table. Bank $80 is the high LoROM alias of bank $00 here. | `80:DD20`, `80:DD22`, `80:DD24`, `80:FCA6` |
| Projectile $21 record | +$01 | 1 | Primary routine offset. Common setup clears it. Live dispatch uses $02 and queued cleanup uses $04. | `39:A278`, `08:A0D7`, `08:A1E1`, `08:A397` |
| Blast Hornet direct page | +$01 | 1 | Even primary routine offset. $02 enters combat. The entry forces byte widths. | `39:9BAB` |
| Blast Hornet direct page | +$02 | 1 | Even action offset. $00 rises, $02 orbits, $04 dives and returns, $06 volleys, $08 tracks. Low HP overrides a new $02 or $06 only at the completed return decision. | `39:9DFE`, `39:9E9D`, `39:9EBB`, `39:9FD6`, `39:9FE3`, `39:A2A3` |
| Blast Hornet direct page | +$03 | 1 | Even substate offset within an action. Dive uses $00..$06, volley $00..$04 and tracker $00..$0E. Stalled tracker dispatch retains $08. | `39:9EC8`, `39:9FEB`, `39:A03D`, `39:A08E`, `39:A0A6`, `39:A0B1`, `39:A0D4` |
| Blast Hornet direct page | +$05 | 2 | Integer X in pixels. Flight stores only its low byte. Return targeting preserves the high byte and omits the separate fraction. | `39:9F36`, `39:9FA3`, `39:A191`, `04:D30B` |
| Blast Hornet direct page | +$08 | 2 | Integer Y in pixels. Rise subtracts two from only the low byte. Flight adds eight to the raw sample. Return targeting omits the addition. | `39:9E80`, `39:9F42`, `39:9FB5`, `39:A19E`, `04:D310` |
| Blast Hornet direct page | +$0B | 1 | Body pose selector stored before the pose-install call during windup, pullback, flight and volley setup. | `39:9EC1`, `39:9F15`, `39:9F22`, `39:9FFC` |
| Blast Hornet direct page | +$0F | 1 | Pose marker. Bit 7 ends windup or recovery. Bit 6 admits volley release or bee dispatch. | `39:9ED5`, `39:9F1C`, `39:A003`, `39:A077`, `39:A086`, `39:A0B4`, `39:A0BD` |
| Blast Hornet direct page | +$11 | 1 | Facing bit $40 selects positive X launch offsets. On return, nonnegative horizontal speed sets it, including zero. | `39:9F8D`, `39:9F95`, `39:A1BD`, `39:A1F4`, `39:A228` |
| Blast Hornet direct page | +$1A | 2 | Signed horizontal speed in 1/256 pixel per movement update. Double for the dive, use the base component on return, then clear at the independent X stop. | `39:9EEB`, `39:9F77`, `39:9FAE`, `39:9FC2` |
| Blast Hornet direct page | +$1C | 2 | Signed vertical speed in 1/256 pixel per movement update. Positive stored values move upward. The Y proximity test may clear this before X. | `39:9EF2`, `39:9F7D`, `39:9FC0`, `39:9FC4` |
| Blast Hornet direct page | +$26 | 1 | Contact damage. Dive writes 8 on release and 3 on the first terrain correction. | `39:9EF8`, `39:9F11` |
| Blast Hornet direct page | +$27 | 1 | Current HP. With ordinary fight values 1..32, 19 switches to tracker and 20 does not. The branch reads N after an eight-bit subtraction. | `39:A29B`, `39:A29D`, `39:A29F` |
| Blast Hornet direct page | +$2B | 1 | Terrain result byte after movement. Any nonzero value terminates the dive. | `39:9F07`, `39:9F09` |
| Blast Hornet direct page | +$36 | 1 | Zero permits tentative volley selection. A nonzero value instead resumes orbit, subject to the same HP check. Initial fill clears this byte. | `39:9DDD`, `39:9FD0` |
| Blast Hornet direct page | +$39 | 1 | Shared wrapping byte. Initial tracker delay 30, volley attempts 5 through 0, tracker windup 40, recovery reload 30. A delay entered from zero spends 256 decrements. | `39:9DE3`, `39:A015`, `39:A01A`, `39:A052`, `39:A21E`, `39:A061`, `39:A0D2` |
| Blast Hornet direct page | +$3A | 1 | Wrapping path index. Only the post-movement samples $10 and $90 consume an orbit draw. Pullback also selects one of these indices for its target. | `39:9E99`, `39:9EA7`, `39:9F31`, `39:A166`, `39:A173`, `39:A186`, `39:A18C` |
| Blast Hornet direct page | +$3B | 1 | Volley direction cursor or tracker bee capacity. A successful bee debit reduces 4 toward zero. Normal returns increment the full byte, marking exactly 4 as $84. The raw comparison at $39:A099 distinguishes these values. | `39:A011`, `39:A1EF`, `39:A05B`, `39:A097`, `39:A09D`, `39:A1B1`, `39:A0CC`, `08:A512`, `08:A51E` |
| Blast Hornet direct page | +$3C | 1 | Orbit reversal bit 0 toggles after a completed return. Reverse decrements twice on even updates. Tracker ignores this bit. | `39:9FCA`, `39:9FCE`, `39:A180` |
| Blast Hornet direct page | +$3F | 1 | Owner notifications. Expiry or tracker cleanup sets $40, lock sets $80. Either releases orbiting bees and enables the finished-tracker comparison. The next request clears both bits even on failure. | `39:A05D`, `39:A091`, `08:A34E`, `08:A36D`, `08:A3F1`, `08:A530` |
| Long WRAM | $7F:CD98 | 2 | Return target X. Current integer high byte, low byte $C5 for index $10 or $34 for $90. Compare after each integration. | `39:9F3E`, `39:9F57`, `39:9F9E` |
| Long WRAM | $7F:CD9A | 2 | Return target Y. Both samples use raw low byte $31. Ordinary flight at these samples instead writes $39. | `39:9F4A`, `39:9F66`, `39:9FB0` |
| Shared low RAM | $09CC | 1 | Logic counter bit zero selects one step on odd updates. Even tracker and reversed-orbit updates take two. | `39:A168`, `39:A175` |
| Shared low RAM | $09D6 | 2 | Generator word. The new high byte is the high byte of three times the old word modulo 65536. Add it to the old low byte modulo 256 for the draw. | `04:BE38`, `04:BE3D`, `04:BE43`, `04:BE47`, `04:BE4A` |
| Shared low RAM | $09DD | 2 | Player integer X copied into player-target scratch and into the attached tracker. | `04:D315`, `08:A378` |
| Shared low RAM | $09E0 | 2 | Player integer Y copied into player-target scratch and into the attached tracker. | `04:D31B`, `08:A37D` |
| Aim scratch at D = 0 | $0000 | 4 | Source pair, little-endian X and Y words in whole pixels. Supplied by the player-target wrapper or return preparation. | `04:D30D`, `04:D312`, `39:9F38`, `39:9F44`, `04:D332`, `04:D344` |
| Aim scratch at D = 0 | $0004 | 4 | Target pair, little-endian X and Y words in whole pixels. Return preparation replaces only the low bytes after copying the source. | `04:D318`, `04:D31E`, `39:9F54`, `39:9F63`, `04:D32F`, `04:D347` |
| Aim scratch at D = 0 | $0008 | 2 | First the wrapped X difference, then its magnitude, finally eight times the smaller magnitude. | `04:D334`, `04:D33C`, `04:D365`, `04:D372`, `04:D37D` |
| Aim scratch at D = 0 | $000A | 2 | First the reversed Y difference, then a magnitude, finally a mutable odd multiple of the larger magnitude. | `04:D349`, `04:D351`, `04:D362`, `04:D386` |
| Aim scratch at D = 0 | $000C | 2 | Twice the initial major magnitude modulo 65536, added on each failed threshold. | `04:D377`, `04:D384` |
| X3 data bank $06 | $B42C | 64 | Eight rows of eight bytes. Offsets $20, $10 and $08 mark negative X, negative upward-positive Y and horizontal dominance. A slope bin from 0 through 4 selects a heading from 0 through 31. | `04:D340`, `04:D355`, `04:D369`, `04:D388`, `04:D38F` |
| X3 data bank $06 | $E18E | 128 | Thirty-two horizontal and vertical signed word pairs indexed at four times the heading. Return and bee release use these values directly. Dive doubles both. | `39:9EE6`, `39:9EED`, `39:9F73`, `39:9F79`, `08:A40A`, `08:A410` |
| X3 data bank $06 | $E10E | 128 | Thirty-two slower component pairs for tracker retargeting. The second signed word of each entry is vertical. | `08:A552`, `08:A557` |
| X3 data bank $06 | $EAE5 | 256 | Horizontal path bytes, indexed by the wrapping path position. The return setup uses the explicit long bank. | `39:9F50`, `39:A18E` |
| X3 data bank $06 | $EBE5 | 128 | Vertical path bytes indexed by the low seven bits. A raw sample is used for return and an eight-pixel adjustment for orbit. | `39:9F5F`, `39:A198` |
| Shared low RAM | $1318 | 512 | Eight shot records at stride $40. A zero first word admits allocation. $1518 is the exclusive upper bound. | `02:D8E0`, `02:D8E3`, `02:D8EA`, `02:D8EE` |
| Projectile $21 record | +$0A | 1 | Common projectile family $21 on successful allocation. | `39:A275` |
| Projectile $21 record | +$0B | 1 | Initial volley direction or bee count OR $80. Reused as the countdown to a tracker retarget. | `39:A1EC`, `39:A1B7`, `08:A53D`, `08:A545` |
| Projectile $21 record | +$37 | 1 | Even role offset. Zero for volley, two for bee, four for tracker. The retirement table also has a forced-cleanup entry at six. | `39:A1E7`, `39:A1AE`, `39:A222`, `08:A4F1` |
| Projectile $21 record | +$38 | 2 | Owner direct page address saved from TDC. Child callbacks use this as the 16-bit index into the low-RAM boss record. | `39:A292`, `39:A293`, `08:A347`, `08:A366`, `08:A3EF`, `08:A510`, `08:A529` |
| Shared low RAM | $1F54 | 3 | Published primary, action and substate bytes. Shots use the primary to detect defeat and a tracker tests the substate for zero. | `39:9E61`, `39:9E66`, `39:9E6B`, `08:A1DA`, `08:A385` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D9BC` | `59 DC` | `80` | `80:DC59` | `80:D9BB` | Ordinary shot scan. |
| `80:D9D6` | `C0 DC` | `80` | `80:DCC0` | `80:D9D5` | Normal actor scan. |
| `80:DC66` | `A9 DC` | `80` | `80:DCA9` | `80:DC65` | Dispatch one active shot. |
| `80:DCCD` | `10 DD` | `80` | `80:DD10` | `80:DCCC` | Dispatch a single active actor. |
| `80:F91A` | `DE F9` | `80` | `80:F9DE` | `80:DCBD` | Projectile $21 uses $F8D8 + 2 times $21. The word addresses a long-call stub. |
| `80:F9DF` | `D7 A0 08` | encoded | `08:A0D7` | `80:F9DE` | Long target of the projectile $21 stub. |
| `80:FAD5` | `A6 FC` | `80` | `80:FCA6` | `80:DD24` | Event $53 uses $FA2F + 2 times $53. The word addresses a long-call stub. |
| `80:FCA7` | `A9 9B 39` | encoded | `39:9BA9` | `80:FCA6` | Long target of the event $53 stub. |
| `08:A0DE` | `DA A1` | `08` | `08:A1DA` | `08:A0D9` | Primary offset $02 routes to the live role table. |
| `08:A0E0` | `F1 A4` | `08` | `08:A4F1` | `08:A0D9` | Primary offset $04 routes to the retirement role table. |
| `39:9BB2` | `F6 9D` | `39` | `39:9DF6` | `39:9BAD` | Primary byte offset $02 selects the combat pass. The word resolves in the program bank. |
| `39:9E76` | `80 9E` | `39` | `39:9E80` | `39:9E00` | Action byte offset $00 selects rise. The word resolves in the program bank. |
| `39:9E78` | `A0 9E` | `39` | `39:9EA0` | `39:9E00` | Action byte offset $02 selects orbit. The word resolves in the program bank. |
| `39:9E7A` | `C8 9E` | `39` | `39:9EC8` | `39:9E00` | Action byte offset $04 selects dive and return. The word resolves in the program bank. |
| `39:9E7C` | `EB 9F` | `39` | `39:9FEB` | `39:9E00` | Action byte offset $06 selects volley. The word resolves in the program bank. |
| `39:9E7E` | `36 A0` | `39` | `39:A036` | `39:9E00` | Action byte offset $08 selects tracker and bee control. The word resolves in the program bank. |
| `39:9ECD` | `D5 9E` | `39` | `39:9ED5` | `39:9ECA` | Dive byte offset $00 selects windup. The word resolves in the program bank. |
| `39:9ECF` | `FF 9E` | `39` | `39:9EFF` | `39:9ECA` | Dive byte offset $02 selects moving dive. The word resolves in the program bank. |
| `39:9ED1` | `1C 9F` | `39` | `39:9F1C` | `39:9ECA` | Dive byte offset $04 selects pullback. The word resolves in the program bank. |
| `39:9ED3` | `98 9F` | `39` | `39:9F98` | `39:9ECA` | Dive byte offset $06 selects return to the path. The word resolves in the program bank. |
| `39:9FF0` | `F6 9F` | `39` | `39:9FF6` | `39:9FED` | Volley byte offset $00 selects pose setup. The word resolves in the program bank. |
| `39:9FF2` | `03 A0` | `39` | `39:A003` | `39:9FED` | Volley byte offset $02 selects burst release. The word resolves in the program bank. |
| `39:9FF4` | `23 A0` | `39` | `39:A023` | `39:9FED` | Volley byte offset $04 selects flight recovery. The word resolves in the program bank. |
| `39:A042` | `52 A0` | `39` | `39:A052` | `39:A03F` | Swarm byte offset $00 selects delay and allocation. The word resolves in the program bank. |
| `39:A044` | `68 A0` | `39` | `39:A068` | `39:A03F` | Swarm byte offset $02 selects windup. The word resolves in the program bank. |
| `39:A046` | `77 A0` | `39` | `39:A077` | `39:A03F` | Swarm byte offset $04 selects pose completion. The word resolves in the program bank. |
| `39:A048` | `86 A0` | `39` | `39:A086` | `39:A03F` | Swarm byte offset $06 selects signal. The word resolves in the program bank. |
| `39:A04A` | `91 A0` | `39` | `39:A091` | `39:A03F` | Swarm byte offset $08 selects bee dispatch. The word resolves in the program bank. |
| `39:A04C` | `B4 A0` | `39` | `39:A0B4` | `39:A03F` | Swarm byte offset $0A selects delay after an attempt. The word resolves in the program bank. |
| `39:A04E` | `BD A0` | `39` | `39:A0BD` | `39:A03F` | Swarm byte offset $0C selects closing pose. The word resolves in the program bank. |
| `39:A050` | `CC A0` | `39` | `39:A0CC` | `39:A03F` | Swarm byte offset $0E selects bee return wait. The word resolves in the program bank. |
| `08:A4FE` | `23 A5` | `08` | `08:A523` | `08:A4F3` | Retiring role byte offset $00 selects ordinary volley cleanup. The word resolves in the program bank. |
| `08:A500` | `0E A5` | `08` | `08:A50E` | `08:A4F3` | Retiring role byte offset $02 selects bee retirement. The word resolves in the program bank. |
| `08:A502` | `27 A5` | `08` | `08:A527` | `08:A4F3` | Retiring role byte offset $04 selects tracker retirement. The word resolves in the program bank. |
| `08:A504` | `06 A5` | `08` | `08:A506` | `08:A4F3` | Retiring role byte offset $06 selects forced removal. The word resolves in the program bank. |
| `08:A1EF` | `F5 A1` | `08` | `08:A1F5` | `08:A1EC` | Live role byte offset $00 selects volley updates. The word resolves in the program bank. |
| `08:A1F1` | `AB A3` | `08` | `08:A3AB` | `08:A1EC` | Live role byte offset $02 selects bee updates. The word resolves in the program bank. |
| `08:A1F3` | `EB A2` | `08` | `08:A2EB` | `08:A1EC` | Live role byte offset $04 selects tracker updates. The word resolves in the program bank. |
| `08:A30A` | `12 A3` | `08` | `08:A312` | `08:A2ED` | Tracker byte offset $00 selects moving acquisition. The word resolves in the program bank. |
| `08:A30C` | `54 A3` | `08` | `08:A354` | `08:A2ED` | Tracker byte offset $02 selects pending lock. The word resolves in the program bank. |
| `08:A30E` | `64 A3` | `08` | `08:A364` | `08:A2ED` | Tracker byte offset $04 selects lock publication. The word resolves in the program bank. |
| `08:A310` | `9A A3` | `08` | `08:A39A` | `08:A2ED` | Tracker byte offset $06 selects attached follow. The word resolves in the program bank. |
| `39:9EA5` | `60 A1` | `39` | `39:A160` | `39:9EA4` | Orbit calls the shared path sampler. |
| `39:A03B` | `60 A1` | `39` | `39:A160` | `39:A03A` | Tracking calls the same path sampler before substate logic. |
| `39:9EB2` | `35 BE 04` | encoded | `04:BE35` | `39:9EB1` | Generate the conditional orbit draw. |
| `39:9F29` | `35 BE 04` | encoded | `04:BE35` | `39:9F28` | Generate a separate pullback target draw. |
| `39:9EDE` | `08 D3 04` | encoded | `04:D308` | `39:9EDD` | Select the player-relative heading for the dive. |
| `39:9F6B` | `23 D3 04` | encoded | `04:D323` | `39:9F6A` | Calculate heading from two supplied scratch points. |
| `39:A00A` | `08 D3 04` | encoded | `04:D308` | `39:A009` | Compute the central heading for the volley. |
| `08:A548` | `08 D3 04` | encoded | `04:D308` | `08:A547` | Select a new tracker direction using the same selector. |
| `39:9FDF` | `99 A2` | `39` | `39:A299` | `39:9FDE` | Volley path tail call to the HP override. |
| `39:9FE8` | `99 A2` | `39` | `39:A299` | `39:9FE7` | Orbit path call to the same HP override. |
| `39:A018` | `DA A1` | `39` | `39:A1DA` | `39:A017` | Try one shot per burst iteration. |
| `39:A057` | `11 A2` | `39` | `39:A211` | `39:A056` | Attempt one tracker when the timer reaches zero. |
| `39:A0A2` | `A1 A1` | `39` | `39:A1A1` | `39:A0A1` | Attempt a bee using the current capacity. |
| `39:A1A4` | `DE D8 02` | encoded | `02:D8DE` | `39:A1A3` | Find a free record for a bee. |
| `39:A1DD` | `DE D8 02` | encoded | `02:D8DE` | `39:A1DC` | Find a free record for a volley projectile. |
| `39:A214` | `DE D8 02` | encoded | `02:D8DE` | `39:A213` | Find a free record for the tracker. |
| `39:A1AA` | `6E A2` | `39` | `39:A26E` | `39:A1A9` | Link the allocated bee to the owner. |
| `39:A1E3` | `6E A2` | `39` | `39:A26E` | `39:A1E2` | Link the allocated volley projectile to the owner. |
| `39:A21A` | `6E A2` | `39` | `39:A26E` | `39:A219` | Link the tracker to the owner. |
| `08:A321` | `39 A5` | `08` | `08:A539` | `08:A320` | Consume the retarget schedule on an unexpired flight update. |
| `08:A2F1` | `85 A3` | `08` | `08:A385` | `08:A2F0` | Test retirement after every tracker state update. |
| `08:A1E8` | `F1 A4` | `08` | `08:A4F1` | `08:A1E7` | Bypass ordinary callbacks on owner defeat. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:EAE5` | `036AE5` | `39:A18E` | 256 | 1 | 1 | 256 | Low integer X from the updated byte at +$3A. Full period in the forward nontracking control. Retains the room byte and fraction. |
| `06:EBE5` | `036BE5` | `39:A198` | 128 | 1 | 1 | 128 | Raw low integer Y from the same index masked by $7F. Add eight with carry clear and preserve the room byte and fraction. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:8036

Identify the startup data bank.

```asm
; Source    M   X   Instruction       Interpretation
00:8036  16  16   SEP #$30          ; After the 16-bit copy loop, select byte registers.
00:8038   8   8   LDA #$06          ; Prepare bank $06.
00:803A   8   8   PHA               ; Push exactly one byte.
00:803B   8   8   PLB               ; Load DBR. This establishes the startup mapping without proving all intervening calls preserve it.
```

### 80:D9BB

Visit the projectile pool first in this path.

```asm
; Source    M   X   Instruction       Interpretation
80:D9BB   8   8   JSR $DC59         ; Run the $1318 shot loop before the $0D18 actor loop.
80:D9BE   8   8   LDX $1F28
80:D9C1   8   8   BEQ $80:D9C8      ; Select the ordinary enemy scan when $1F28 is zero.
80:D9C3   8   8   JSR $DAC2         ; Other values use the alternate enemy path.
80:D9C6   8   8   BRA $80:D9CB      ; Both paths join at the actor gate.
```

### 80:D9C8

Choose the actor scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D9C8   8   8   JSR $DAA0         ; Run the ordinary enemy pass.
80:D9CB   8   8   LDA $1F27
80:D9CE   8   8   BEQ $80:D9D5      ; Zero selects the normal $0D18 loop.
80:D9D0   8   8   JSR $DCE2         ; Nonzero selects the alternate pass.
80:D9D3   8   8   BRA $80:D9D8      ; Skip the normal loop.
```

### 80:D9D5

Run the normal actor pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D9D5   8   8   JSR $DCC0         ; The producer of a newly allocated shot follows the ordinary projectile scan on this route.
```

### 80:DC59

Scan the eight shot records.

```asm
; Source    M   X   Instruction       Interpretation
80:DC59   8   8   REP #$20
80:DC5B  16   8   LDA #$1318        ; Start at the pool base used by the allocator.
80:DC5E  16   8   TCD               ; Set D to the slot address.
80:DC5F  16   8   SEP #$30          ; Both status width bits are set before testing the active byte.
80:DC61   8   8   LDA $00
80:DC63   8   8   BEQ $80:DC68      ; Skip inactive records.
80:DC65   8   8   JSR $DCA9         ; Call the ID dispatcher.
80:DC68   8   8   LDA $1F26
80:DC6B   8   8   BNE $80:DC96      ; A changed control flag leaves this ordinary loop.
80:DC6D   8   8   REP #$21
80:DC6F  16   8   TDC
80:DC70  16   8   ADC #$0040        ; Step $40 bytes.
80:DC73  16   8   CMP #$1518
80:DC76  16   8   BCC $80:DC5E      ; Remain below the exclusive address $1518.
80:DC78  16   8   SEP #$30
80:DC7A   8   8   RTS               ; Return to the caller after the last slot.
```

### 80:DCA9

Dispatch a live projectile ID.

```asm
; Source    M   X   Instruction       Interpretation
80:DCA9   8   8   REP #$20
80:DCAB  16   8   LDA $05
80:DCAD  16   8   STA $22           ; Save integer X before updating.
80:DCAF  16   8   LDA $08
80:DCB1  16   8   STA $24           ; Save integer Y before updating.
80:DCB3  16   8   SEP #$20
80:DCB5   8   8   LDA #$80
80:DCB7   8   8   TRB $0E           ; Clear bit 7 of the visibility byte.
80:DCB9   8   8   LDA $0A
80:DCBB   8   8   ASL A             ; Multiply the ID by two for the word table.
80:DCBC   8   8   TAX
80:DCBD   8   8   JMP ($F8D8,X)     ; ID $21 indexes offset $42 in program bank $80.
```

### 80:F9DE

Enter projectile $21 by long call.

```asm
; Source    M   X   Instruction       Interpretation
80:F9DE   8   8   JSL $08A0D7       ; Call the shared volley, bee and tracker handler.
80:F9E2   8   8   RTS               ; Return to the scanning loop.
```

### 08:A0D7

Dispatch the shot's primary routine.

```asm
; Source    M   X   Instruction       Interpretation
08:A0D7   8   8   LDX $01           ; The primary routine byte is already an even displacement.
08:A0D9   8   8   JMP ($A0DC,X)     ; Offsets $02 and $04 reach the live and retirement role tables.
```

### 80:DCC0

Scan the actor records.

```asm
; Source    M   X   Instruction       Interpretation
80:DCC0   8   8   REP #$20
80:DCC2  16   8   LDA #$0D18        ; Begin at $0D18.
80:DCC5  16   8   TCD               ; Point D at the current actor.
80:DCC6  16   8   SEP #$30          ; Force byte A and indexes.
80:DCC8   8   8   LDA $00
80:DCCA   8   8   BEQ $80:DCCF      ; Skip a zero active byte.
80:DCCC   8   8   JSR $DD10         ; Dispatch the current event ID.
80:DCCF   8   8   LDA $1F27
80:DCD2   8   8   BNE $80:DCFD      ; Leave the normal scan if the control flag changes.
80:DCD4   8   8   REP #$21
80:DCD6  16   8   TDC
80:DCD7  16   8   ADC #$0040        ; Step $40 bytes.
80:DCDA  16   8   CMP #$10D8
80:DCDD  16   8   BCC $80:DCC5      ; Continue below the exclusive address $10D8.
80:DCDF  16   8   SEP #$30
80:DCE1   8   8   RTS
```

### 80:DD10

Dispatch the actor ID through the X3 event table.

```asm
; Source    M   X   Instruction       Interpretation
80:DD10   8   8   REP #$20
80:DD12  16   8   LDA $05
80:DD14  16   8   STA $22           ; Cache integer X before the actor update.
80:DD16  16   8   LDA $08
80:DD18  16   8   STA $24           ; Cache integer Y.
80:DD1A  16   8   SEP #$20
80:DD1C   8   8   LDA #$80
80:DD1E   8   8   TRB $0E           ; Clear flag bit 7 before dispatch.
80:DD20   8   8   LDA $0A
80:DD22   8   8   ASL A             ; Twice the event ID locates the handler word.
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; For $53 use table offset $A6.
```

### 80:FCA6

Enter event $53 by long call.

```asm
; Source    M   X   Instruction       Interpretation
80:FCA6   8   8   JSL $399BA9       ; Call Blast Hornet in bank $39 with the slot still in D.
80:FCAA   8   8   RTS               ; Return to the actor loop.
```

### 39:9BA9

Enter event $53 with the boss record as direct page.

```asm
; Source    M   X   Instruction       Interpretation
39:9BA9   8   8   SEP #$30          ; Set M and X to 8 bits before reading the primary routine.
39:9BAB   8   8   LDX $01           ; Even byte offset from the boss record.
39:9BAD   8   8   JMP ($9BB0,X)     ; Jump via a 16-bit program-bank table. Offset $02 selects the active fight.
```

### 39:9DDD

Seed the shared delay at the end of the HP fill.

```asm
; Source    M   X   Instruction       Interpretation
39:9DDD   8   8   STZ $36           ; Clear the gate later tested on return.
39:9DDF   8   8   STZ $34
39:9DE1   8   8   LDA #$1E
39:9DE3   8   8   STA $39           ; Seed 30 before combat. Later volley attempts reuse this byte.
```

### 39:9DF6

Select movement before scanning incoming weapons.

```asm
; Source    M   X   Instruction       Interpretation
39:9DF6   8   8   JSL $04D8D5       ; Run the shared prepass.
39:9DFA   8   8   JSL $02DF64       ; Update the flash counter before movement.
39:9DFE   8   8   LDX $02           ; Use the action as a byte displacement, with no second scaling.
39:9E00   8   8   JSR ($9E76,X)     ; Call one of five handlers in program bank $39.
39:9E03   8   8   JSL $04CB74       ; A return finishing now used HP from before this scan.
39:9E07   8   8   BMI $39:9E4D      ; A negative result selects defeat.
39:9E09   8   8   BNE $39:9E39      ; A surviving nonzero result selects the hit response.
```

### 39:9E80

Rise into orbit.

```asm
; Source    M   X   Instruction       Interpretation
39:9E80   8   8   DEC $08           ; Two byte decrements move Y without borrowing into the next byte.
39:9E82   8   8   DEC $08
39:9E84   8   8   REP #$21          ; Clear carry and switch to 16-bit A.
39:9E86  16   8   LDA #$0000
39:9E89  16   8   STA $7FCD90       ; Clear the separate word at $7F:CD90.
39:9E8D  16   8   LDA $1E60
39:9E90  16   8   ADC #$0058        ; Camera top plus 88 pixels.
39:9E93  16   8   CMP $08
39:9E95  16   8   SEP #$20
39:9E97   8   8   BMI $39:9E9F      ; A negative difference keeps the current action. SEP preserved N.
39:9E99   8   8   STZ $3A           ; Start the path index at zero.
39:9E9B   8   8   LDA #$02
39:9E9D   8   8   STA $02           ; Enter orbit.
39:9E9F   8   8   RTS
```

### 39:9EA0

Roll only at the two post-motion orbit samples.

```asm
; Source    M   X   Instruction       Interpretation
39:9EA0   8   8   JSL $02E13F       ; Set facing from the player before sampling flight.
39:9EA4   8   8   JSR $A160         ; Update path index and the low integer coordinate bytes.
39:9EA7   8   8   LDA $3A
39:9EA9   8   8   CMP #$10
39:9EAB   8   8   BEQ $39:9EB1      ; Index $10 reaches the draw.
39:9EAD   8   8   CMP #$90
39:9EAF   8   8   BNE $39:9EC7      ; Skip the draw outside $10 and $90.
39:9EB1   8   8   JSL $04BE35       ; Advance the shared generator once.
39:9EB5   8   8   AND #$0F
39:9EB7   8   8   BEQ $39:9EC7      ; A zero low nibble keeps flying.
39:9EB9   8   8   LDA #$04
39:9EBB   8   8   STA $02           ; Nonzero selects action $04.
39:9EBD   8   8   STZ $03           ; Start the dive windup at substate zero.
39:9EBF   8   8   LDA #$06
39:9EC1   8   8   STA $0B           ; Record pose selector 6.
39:9EC3   8   8   JSL $04B967       ; Install that selector.
39:9EC7   8   8   RTS
```

### 39:9EC8

Split dive and return into four phases.

```asm
; Source    M   X   Instruction       Interpretation
39:9EC8   8   8   LDX $03           ; Read the unscaled even substate.
39:9ECA   8   8   JMP ($9ECD,X)     ; Jump through the four words beginning at $39:9ECD.
```

### 39:9ED5

Sample aim only at the end of the windup.

```asm
; Source    M   X   Instruction       Interpretation
39:9ED5   8   8   LDA $0F
39:9ED7   8   8   BPL $39:9EFE      ; Wait for bit 7 of the pose marker.
39:9ED9   8   8   JSL $02E13F       ; Refresh facing on the release update.
39:9EDD   8   8   JSL $04D308       ; Aim at the current integer player position.
39:9EE1   8   8   ASL A             ; Two shifts make a four-byte component pair offset.
39:9EE2   8   8   ASL A
39:9EE3   8   8   TAX
39:9EE4   8   8   REP #$20
39:9EE6  16   8   LDA $06E18E,X     ; Read horizontal velocity for the heading.
39:9EEA  16   8   ASL A
39:9EEB  16   8   STA $1A           ; Store twice the horizontal component.
39:9EED  16   8   LDA $06E190,X     ; The next word is the upward-positive vertical component.
39:9EF1  16   8   ASL A
39:9EF2  16   8   STA $1C           ; Store twice that component for the dive.
39:9EF4  16   8   SEP #$20
39:9EF6   8   8   LDA #$08
39:9EF8   8   8   STA $26           ; Raise contact damage to 8.
39:9EFA   8   8   LDA #$02
39:9EFC   8   8   STA $03           ; Choose moving dive for the next dispatch.
39:9EFE   8   8   RTS
```

### 39:9EFF

React to terrain after applying both components.

```asm
; Source    M   X   Instruction       Interpretation
39:9EFF   8   8   JSL $02D78E       ; Update fractional and integer position.
39:9F03   8   8   JSL $04C0F7       ; Resolve terrain using the current collision record.
39:9F07   8   8   LDA $2B
39:9F09   8   8   BEQ $39:9F1B      ; Any nonzero terrain flag ends the moving dive.
39:9F0B   8   8   LDA #$04
39:9F0D   8   8   STA $03           ; Enter pullback.
39:9F0F   8   8   LDA #$03
39:9F11   8   8   STA $26           ; Restore contact damage to 3.
39:9F13   8   8   LDA #$07
39:9F15   8   8   STA $0B           ; Record pose 7.
39:9F17   8   8   JSL $04B967       ; Install the new pose.
39:9F1B   8   8   RTS
```

### 39:9F1C

Build a return target in the current coordinate pages.

```asm
; Source    M   X   Instruction       Interpretation
39:9F1C   8   8   LDA $0F
39:9F1E   8   8   BPL $39:9F97      ; Wait until the pullback marker has bit 7 set.
39:9F20   8   8   LDA #$04
39:9F22   8   8   STA $0B           ; Restore pose selector 4.
39:9F24   8   8   JSL $04B967       ; Install the flight animation.
39:9F28   8   8   JSL $04BE35       ; Use a new draw independent of the orbit gate.
39:9F2C   8   8   AND #$80
39:9F2E   8   8   CLC
39:9F2F   8   8   ADC #$10
39:9F31   8   8   STA $3A           ; Store $10 or $90 from the high bit plus $10.
39:9F33   8   8   TAX
39:9F34   8   8   REP #$20
39:9F36  16   8   LDA $05
39:9F38  16   8   STA $0000         ; Seed source X and copy it into both target words.
39:9F3B  16   8   STA $0004
39:9F3E  16   8   STA $7FCD98
39:9F42  16   8   LDA $08
39:9F44  16   8   STA $0002         ; Seed source Y and copy it into both target words.
39:9F47  16   8   STA $0006
39:9F4A  16   8   STA $7FCD9A
39:9F4E  16   8   SEP #$20
39:9F50   8   8   LDA $06EAE5,X     ; Path X at these indices is $C5 or $34.
39:9F54   8   8   STA $0004         ; Overwrite only the low byte of target X.
39:9F57   8   8   STA $7FCD98       ; Save that byte for later stop tests.
39:9F5B   8   8   TXA
39:9F5C   8   8   AND #$7F          ; Fold both indices to $10 for Y.
39:9F5E   8   8   TAX
39:9F5F   8   8   LDA $06EBE5,X     ; Raw Y is $31. The flight-only +8 is absent.
39:9F63   8   8   STA $0006         ; Replace the target low byte while preserving its page.
39:9F66   8   8   STA $7FCD9A       ; Retain the exact Y target for the return.
39:9F6A   8   8   JSL $04D323       ; Enter the selector with the two prepared points.
39:9F6E   8   8   ASL A             ; Multiply heading by four.
39:9F6F   8   8   ASL A
39:9F70   8   8   TAX
39:9F71   8   8   REP #$20
39:9F73  16   8   LDA $06E18E,X
39:9F77  16   8   STA $1A           ; Use the base horizontal component without doubling.
39:9F79  16   8   LDA $06E190,X
39:9F7D  16   8   STA $1C           ; Use the base vertical component.
39:9F7F  16   8   SEP #$20
39:9F81   8   8   LDA #$06
39:9F83   8   8   STA $03           ; Advance to the return substate.
39:9F85   8   8   LDA $1B
39:9F87   8   8   BPL $39:9F91      ; Nonnegative horizontal velocity, including zero, faces right.
39:9F89   8   8   LDA $11
39:9F8B   8   8   AND #$BF
39:9F8D   8   8   STA $11           ; Negative velocity clears facing bit 6.
39:9F8F   8   8   BRA $39:9F97      ; Return through the common exit.
```

### 39:9F91

Set nonnegative facing and exit.

```asm
; Source    M   X   Instruction       Interpretation
39:9F91   8   8   LDA $11
39:9F93   8   8   ORA #$40
39:9F95   8   8   STA $11           ; Set bit 6 for right facing.
39:9F97   8   8   RTS               ; Also the wait and negative-facing exit.
```

### 39:9F98

Stop each velocity component independently, then choose a follow-up.

```asm
; Source    M   X   Instruction       Interpretation
39:9F98   8   8   REP #$20          ; Use 16-bit A across the movement call and the stop tests.
39:9F9A  16   8   JSL $02D78E       ; Integrate once. The helper restores the caller flags.
39:9F9E  16   8   LDA $7FCD98
39:9FA2  16   8   SEC
39:9FA3  16   8   SBC $05           ; Use saved target X minus current integer X.
39:9FA5  16   8   CLC
39:9FA6  16   8   ADC #$0002
39:9FA9  16   8   CMP #$0004
39:9FAC  16   8   BCS $39:9FB0      ; Unsigned delta plus two below four accepts -2 through +1.
39:9FAE  16   8   STZ $1A           ; Zero only the horizontal speed. No coordinate snap.
39:9FB0  16   8   LDA $7FCD9A
39:9FB4  16   8   SEC
39:9FB5  16   8   SBC $08           ; Use the same signed window on integer Y.
39:9FB7  16   8   CLC
39:9FB8  16   8   ADC #$0002
39:9FBB  16   8   CMP #$0004
39:9FBE  16   8   BCS $39:9FC2      ; Keep the vertical component outside that window.
39:9FC0  16   8   STZ $1C           ; Stop vertical speed independently.
39:9FC2  16   8   LDA $1A
39:9FC4  16   8   ORA $1C           ; Test both full velocity words before returning to byte mode.
39:9FC6  16   8   SEP #$20
39:9FC8   8   8   BNE $39:9FEA      ; A nonzero component keeps the return active.
39:9FCA   8   8   LDA $3C
39:9FCC   8   8   EOR #$01
39:9FCE   8   8   STA $3C           ; Toggle bit 0 after both components stop.
39:9FD0   8   8   LDA $36
39:9FD2   8   8   BNE $39:9FE1      ; A nonzero gate bypasses volley preparation and the facing update.
39:9FD4   8   8   LDA #$06
39:9FD6   8   8   STA $02           ; Tentatively choose volley.
39:9FD8   8   8   STZ $03           ; Reset the substate.
39:9FDA   8   8   JSL $02E13F       ; Face the player even if HP will override this choice.
39:9FDE   8   8   JMP $A299         ; Tail-jump to the common HP test.
```

### 39:9FE1

Alternate return exit.

```asm
; Source    M   X   Instruction       Interpretation
39:9FE1   8   8   LDA #$02
39:9FE3   8   8   STA $02           ; Tentatively choose orbit when the gate is nonzero.
39:9FE5   8   8   STZ $03           ; Initialize its substate.
39:9FE7   8   8   JSR $A299         ; Apply the same override as the volley branch.
39:9FEA   8   8   RTS               ; Also the early exit while a component is moving.
```

### 39:A299

Override the chosen follow-up only for low HP.

```asm
; Source    M   X   Instruction       Interpretation
39:A299   8   8   SEP #$30          ; Use byte widths for both counters and action state.
39:A29B   8   8   LDA $27
39:A29D   8   8   CMP #$14          ; Subtract 20 for flags without changing HP.
39:A29F   8   8   BPL $39:A2A7      ; BPL uses N, so HP 20 through 32 preserves the choice. A synthetic out-of-range byte need not behave like an unsigned comparison.
39:A2A1   8   8   LDA #$08
39:A2A3   8   8   STA $02           ; For ordinary HP below 20, replace the action with tracker.
39:A2A5   8   8   STZ $03           ; Clear its substate without reloading the delay.
39:A2A7   8   8   RTS
```

### 39:9FEB

Dispatch the three volley phases.

```asm
; Source    M   X   Instruction       Interpretation
39:9FEB   8   8   LDX $03           ; Read the even volley substate.
39:9FED   8   8   JMP ($9FF0,X)     ; Jump via $39:9FF0.
```

### 39:9FF6

Prepare a volley.

```asm
; Source    M   X   Instruction       Interpretation
39:9FF6   8   8   LDA #$02
39:9FF8   8   8   STA $03           ; Choose release on the next dispatch.
39:9FFA   8   8   LDA #$05
39:9FFC   8   8   STA $0B           ; Remember selector 5.
39:9FFE   8   8   JSL $04B967       ; Install the pose.
39:A002   8   8   RTS
```

### 39:A003

Make five attempts once per release marker.

```asm
; Source    M   X   Instruction       Interpretation
39:A003   8   8   LDA $0F
39:A005   8   8   BIT #$40
39:A007   8   8   BEQ $39:A022      ; Bit 6 of the marker admits the entire burst.
39:A009   8   8   JSL $04D308       ; Get one shared direction for all attempts.
39:A00D   8   8   DEC A
39:A00E   8   8   DEC A
39:A00F   8   8   AND #$1F          ; Mask only the starting argument after subtracting two.
39:A011   8   8   STA $3B           ; Store the direction cursor.
39:A013   8   8   LDA #$05
39:A015   8   8   STA $39           ; Replace the tracker delay with the attempt count 5.
39:A017   8   8   JSR $A1DA         ; Allocate a single shot. A miss preserves the direction.
39:A01A   8   8   DEC $39           ; Spend an attempt whether allocation succeeded or failed.
39:A01C   8   8   BNE $39:A017      ; Repeat until the shared byte reaches zero.
39:A01E   8   8   LDA #$04
39:A020   8   8   STA $03           ; Stop further release attempts for this pose.
39:A022   8   8   RTS
```

### 39:A023

Leave the volley.

```asm
; Source    M   X   Instruction       Interpretation
39:A023   8   8   LDA $0F
39:A025   8   8   BPL $39:A035      ; Wait for the terminal marker.
39:A027   8   8   LDA #$02
39:A029   8   8   STA $02           ; Return to orbit without a fresh HP comparison.
39:A02B   8   8   STZ $03           ; Clear substate while leaving the timer at zero.
39:A02D   8   8   LDA #$04
39:A02F   8   8   STA $0B           ; Record pose 4.
39:A031   8   8   JSL $04B967       ; Install the flight pose.
39:A035   8   8   RTS
```

### 39:A036

Advance flight before each tracker substate.

```asm
; Source    M   X   Instruction       Interpretation
39:A036   8   8   JSL $02E13F       ; Face the player.
39:A03A   8   8   JSR $A160         ; Move even on the timer and wait paths.
39:A03D   8   8   LDX $03           ; Use substate as a byte offset.
39:A03F   8   8   JMP ($A042,X)     ; Jump via the eight program-bank words at $39:A042.
```

### 39:A052

Count down and request one tracker.

```asm
; Source    M   X   Instruction       Interpretation
39:A052   8   8   DEC $39           ; Decrement before testing. Initial zero waits 256 dispatches.
39:A054   8   8   BNE $39:A067      ; Keep flying until the byte wraps back to zero.
39:A056   8   8   JSR $A211         ; Try once. The caller ignores the allocation result.
39:A059   8   8   LDA #$04
39:A05B   8   8   STA $3B           ; Set nominal capacity to four on either outcome.
39:A05D   8   8   STZ $3F           ; Clear both tracker flags even on a miss.
39:A05F   8   8   LDA #$28
39:A061   8   8   STA $39           ; Set 40, overwriting a successful helper's transient 30.
39:A063   8   8   LDA #$02
39:A065   8   8   STA $03           ; Advance to the fixed windup.
39:A067   8   8   RTS
```

### 39:A068

Wait 40 tracker updates.

```asm
; Source    M   X   Instruction       Interpretation
39:A068   8   8   DEC $39           ; Spend one windup update.
39:A06A   8   8   BNE $39:A076      ; Return until zero.
39:A06C   8   8   LDA #$09
39:A06E   8   8   JSL $04B967       ; Install selector 9.
39:A072   8   8   LDA #$04
39:A074   8   8   STA $03           ; Wait for its end marker.
39:A076   8   8   RTS
```

### 39:A077

Wait for pose 9 to complete.

```asm
; Source    M   X   Instruction       Interpretation
39:A077   8   8   LDA $0F
39:A079   8   8   BPL $39:A085      ; Only bit 7 advances this state.
39:A07B   8   8   LDA #$0A
39:A07D   8   8   JSL $04B967       ; Install the signal pose $0A.
39:A081   8   8   LDA #$06
39:A083   8   8   STA $03           ; Choose signal substate $06.
39:A085   8   8   RTS
```

### 39:A086

Wait for the release marker.

```asm
; Source    M   X   Instruction       Interpretation
39:A086   8   8   LDA $0F
39:A088   8   8   BIT #$40
39:A08A   8   8   BEQ $39:A090      ; Stay in signal while marker bit 6 is clear.
39:A08C   8   8   LDA #$08
39:A08E   8   8   STA $03           ; Enter dispatch on the next update.
39:A090   8   8   RTS
```

### 39:A091

Distinguish a stalled four-bee dispatch from a finished tracker.

```asm
; Source    M   X   Instruction       Interpretation
39:A091   8   8   LDA $3F
39:A093   8   8   BIT #$C0          ; Mask expiry and lock together.
39:A095   8   8   BEQ $39:A09D      ; Neither bit set skips the comparison with four.
39:A097   8   8   LDA $3B
39:A099   8   8   CMP #$04          ; If finished, only the exact byte $04 allows an attempt. $84 differs.
39:A09B   8   8   BNE $39:A0A9      ; A finished tracker with any other capacity selects the closing pose.
39:A09D   8   8   LDA $3B           ; Reload the full byte. This test does not mask the return bit.
39:A09F   8   8   BEQ $39:A0A8      ; Zero branches to RTS at $39:A0A8 and keeps substate $08. It does not choose $0C.
39:A0A1   8   8   JSR $A1A1         ; Try a bee when capacity is nonzero.
39:A0A4   8   8   LDA #$0A
39:A0A6   8   8   STA $03           ; Select delay even when no slot was free.
39:A0A8   8   8   RTS               ; The zero-capacity wait and attempted launch share this exit.
```

### 39:A0A9

End the signal only through the finished-tracker comparison.

```asm
; Source    M   X   Instruction       Interpretation
39:A0A9   8   8   LDA #$0B
39:A0AB   8   8   JSL $04B967       ; Install selector $0B.
39:A0AF   8   8   LDA #$0C
39:A0B1   8   8   STA $03           ; Advance to substate $0C.
39:A0B3   8   8   RTS
```

### 39:A0B4

Wait after a bee attempt.

```asm
; Source    M   X   Instruction       Interpretation
39:A0B4   8   8   LDA $0F
39:A0B6   8   8   BPL $39:A0BC      ; Only a terminal marker allows another signal.
39:A0B8   8   8   LDA #$06
39:A0BA   8   8   STA $03           ; Return to substate $06.
39:A0BC   8   8   RTS
```

### 39:A0BD

Resume ordinary flight pose while waiting for returns.

```asm
; Source    M   X   Instruction       Interpretation
39:A0BD   8   8   LDA $0F
39:A0BF   8   8   BPL $39:A0CB      ; Wait for the end marker.
39:A0C1   8   8   LDA #$0E
39:A0C3   8   8   STA $03           ; Select wait-for-return substate $0E.
39:A0C5   8   8   LDA #$04
39:A0C7   8   8   JSL $04B967       ; Install pose 4 while the action remains tracker.
39:A0CB   8   8   RTS
```

### 39:A0CC

Restart tracker after the last retirement.

```asm
; Source    M   X   Instruction       Interpretation
39:A0CC   8   8   LDA $3B
39:A0CE   8   8   BPL $39:A0D6      ; Only a negative capacity byte passes. The normal retirement path writes $84.
39:A0D0   8   8   LDA #$1E
39:A0D2   8   8   STA $39           ; Reload 30.
39:A0D4   8   8   STZ $03           ; Reset substate without changing the action.
39:A0D6   8   8   RTS
```

### 39:A160

Tracker action overrides the direction toggle.

```asm
; Source    M   X   Instruction       Interpretation
39:A160   8   8   LDA $02
39:A162   8   8   CMP #$08
39:A164   8   8   BNE $39:A180      ; Ordinary orbit checks the reversal flag instead.
39:A166   8   8   INC $3A           ; Tracker always advances the index.
39:A168   8   8   LDA $09CC
39:A16B   8   8   AND #$01
39:A16D   8   8   BNE $39:A18C      ; Odd logic counter skips the second increment.
39:A16F   8   8   INC $3A           ; Even logic counter adds a second step.
39:A171   8   8   BRA $39:A18C      ; Use the updated path index.
```

### 39:A173

Reversed ordinary orbit.

```asm
; Source    M   X   Instruction       Interpretation
39:A173   8   8   DEC $3A           ; Subtract one index.
39:A175   8   8   LDA $09CC
39:A178   8   8   AND #$01
39:A17A   8   8   BNE $39:A18C      ; Odd counter takes one step only.
39:A17C   8   8   DEC $3A           ; Subtract a second index on even counters.
39:A17E   8   8   BRA $39:A18C      ; Sample after both possible decrements.
```

### 39:A180

Default orbit direction.

```asm
; Source    M   X   Instruction       Interpretation
39:A180   8   8   LDA $3C
39:A182   8   8   AND #$01
39:A184   8   8   BNE $39:A173      ; Reversed orbit takes the variable-rate decrement path.
39:A186   8   8   INC $3A           ; Forward ordinary orbit advances exactly one index regardless of parity.
39:A188   8   8   BRA $39:A18C      ; Skip the intervening decrement.
```

### 39:A18C

Sample the wrapped flight path.

```asm
; Source    M   X   Instruction       Interpretation
39:A18C   8   8   LDX $3A
39:A18E   8   8   LDA $EAE5,X       ; Read path X using all eight bits.
39:A191   8   8   STA $05           ; Replace only the integer low byte without changing the fraction.
39:A193   8   8   LDA $3A
39:A195   8   8   AND #$7F          ; Path Y has half the X period.
39:A197   8   8   TAX
39:A198   8   8   LDA $EBE5,X       ; Read the raw Y byte at the masked index.
39:A19B   8   8   CLC
39:A19C   8   8   ADC #$08          ; Add the flight offset of eight pixels.
39:A19E   8   8   STA $08           ; Replace only the low integer Y byte.
39:A1A0   8   8   RTS
```

### 39:A1A1

Request a bee and debit capacity only on success.

```asm
; Source    M   X   Instruction       Interpretation
39:A1A1   8   8   REP #$10          ; Use 16-bit indexes for slot addresses.
39:A1A3   8  16   JSL $02D8DE       ; Find an available shot record.
39:A1A7   8  16   BNE $39:A1D7      ; A failed lookup jumps directly to width restoration.
39:A1A9   8  16   JSR $A26E         ; Initialize the slot and link its owner.
39:A1AC   8  16   LDA #$02
39:A1AE   8  16   STA $0037,X       ; Set bee role $02.
39:A1B1   8  16   DEC $3B           ; Spend one capacity unit.
39:A1B3   8  16   LDA $3B
39:A1B5   8  16   ORA #$80
39:A1B7   8  16   STA $000B,X       ; Pass the remaining count with bit 7 set as the child argument.
39:A1BA   8  16   LDY #$FFF0
39:A1BD   8  16   LDA $11
39:A1BF   8  16   BIT #$40
39:A1C1   8  16   BEQ $39:A1C6      ; Choose -16 or +16 X using facing.
39:A1C3   8  16   LDY #$0010
39:A1C6   8  16   REP #$21
39:A1C8  16  16   TYA
39:A1C9  16  16   ADC $05
39:A1CB  16  16   STA $0005,X       ; Store integer child X.
39:A1CE  16  16   LDA $08
39:A1D0  16  16   CLC
39:A1D1  16  16   ADC #$0014
39:A1D4  16  16   STA $0008,X       ; Store integer child Y plus 20.
39:A1D7  16  16   SEP #$30          ; Return with both widths at 8 bits.
39:A1D9   8   8   RTS
```

### 39:A1DA

Allocate one volley projectile.

```asm
; Source    M   X   Instruction       Interpretation
39:A1DA   8   8   REP #$10
39:A1DC   8  16   JSL $02D8DE       ; Query the same eight-slot pool.
39:A1E0   8  16   BNE $39:A20E      ; Failure consumes no direction.
39:A1E2   8  16   JSR $A26E         ; Publish the common record.
39:A1E5   8  16   LDA #$00
39:A1E7   8  16   STA $0037,X       ; Set volley role zero.
39:A1EA   8  16   LDA $3B
39:A1EC   8  16   STA $000B,X       ; Copy the current direction before incrementing it.
39:A1EF   8  16   INC $3B           ; No second mask. Five successful arguments may reach 35.
39:A1F1   8  16   LDY #$FFE0
39:A1F4   8  16   LDA $11
39:A1F6   8  16   BIT #$40
39:A1F8   8  16   BEQ $39:A1FD      ; Choose -32 or +32 from facing.
39:A1FA   8  16   LDY #$0020
39:A1FD   8  16   REP #$21
39:A1FF  16  16   TYA
39:A200  16  16   ADC $05
39:A202  16  16   STA $0005,X       ; Store integer launch X.
39:A205  16  16   LDA $08
39:A207  16  16   SEC
39:A208  16  16   SBC #$000F
39:A20B  16  16   STA $0008,X       ; Store launch Y minus 15.
39:A20E  16  16   SEP #$30          ; Restore byte registers even after a miss.
39:A210   8   8   RTS
```

### 39:A211

Allocate the tracker.

```asm
; Source    M   X   Instruction       Interpretation
39:A211   8   8   REP #$10
39:A213   8  16   JSL $02D8DE       ; Look for a free slot.
39:A217   8  16   BNE $39:A242      ; Failure skips all child writes.
39:A219   8  16   JSR $A26E         ; Create the common record.
39:A21C   8  16   LDA #$1E
39:A21E   8  16   STA $39           ; Write 30 only on success. The parent replaces it with 40 before yielding.
39:A220   8  16   LDA #$04
39:A222   8  16   STA $0037,X       ; Tracker role $04.
39:A225   8  16   LDY #$FFF8
39:A228   8  16   LDA $11
39:A22A   8  16   BIT #$40
39:A22C   8  16   BEQ $39:A231      ; Choose -8 or +8 according to facing.
39:A22E   8  16   LDY #$0008
39:A231   8  16   REP #$21
39:A233  16  16   TYA
39:A234  16  16   ADC $05
39:A236  16  16   STA $0005,X       ; Store launch X.
39:A239  16  16   LDA $08
39:A23B  16  16   SEC
39:A23C  16  16   SBC #$0018
39:A23F  16  16   STA $0008,X       ; Store launch Y minus 24.
39:A242  16  16   SEP #$30          ; Both paths restore byte registers.
39:A244   8   8   RTS
```

### 39:A26E

Initialize a shot with a 16-bit slot index and caller's direct page.

```asm
; Source    M   X   Instruction       Interpretation
39:A26E   8  16   REP #$10
39:A270   8  16   INC $0000,X       ; Mark the previously free record active.
39:A273   8  16   LDA #$21
39:A275   8  16   STA $000A,X       ; Projectile ID $21 is common to all three roles.
39:A278   8  16   STZ $0001,X       ; Reset the primary routine.
39:A27B   8  16   LDA $18
39:A27D   8  16   STA $0018,X       ; Copy owner byte $18.
39:A280   8  16   LDA $16
39:A282   8  16   INC A
39:A283   8  16   STA $0016,X       ; Use the group after the boss's group.
39:A286   8  16   LDA $11
39:A288   8  16   ORA $38
39:A28A   8  16   CLC
39:A28B   8  16   ADC #$02
39:A28D   8  16   STA $0011,X       ; Store (owner flags OR saved bits) plus two as one byte.
39:A290   8  16   REP #$20
39:A292  16  16   TDC               ; Read the direct page register while A is 16 bits.
39:A293  16  16   STA $0038,X       ; Save the boss record address in the child.
39:A296  16  16   SEP #$20          ; Return with A at 8 bits and X still 16.
39:A298   8  16   RTS
```

### 02:D8DE

Scan the shared shot records.

```asm
; Source    M   X   Instruction       Interpretation
02:D8DE   8  16   REP #$30          ; Force both register widths to 16 bits.
02:D8E0  16  16   LDX #$1318        ; First slot at $1318.
02:D8E3  16  16   LDA $0000,X       ; The first word, including both active and routine bytes, must be zero.
02:D8E6  16  16   BEQ $02:D8F8      ; Take the first free record.
02:D8E8  16  16   TXA
02:D8E9  16  16   CLC
02:D8EA  16  16   ADC #$0040        ; Stride $40 bytes.
02:D8ED  16  16   TAX
02:D8EE  16  16   CPX #$1518
02:D8F1  16  16   BCC $02:D8E3      ; Scan through $14D8, excluding $1518.
02:D8F3  16  16   SEP #$20
02:D8F5   8  16   LDA #$01          ; Return A=1 and Z clear on a full pool.
02:D8F7   8  16   RTL
```

### 02:D8F8

Report one available shot record.

```asm
; Source    M   X   Instruction       Interpretation
02:D8F8  16  16   SEP #$20
02:D8FA   8  16   LDA #$03
02:D8FC   8  16   STA $0028,X       ; Seed slot byte $28 with 3.
02:D8FF   8  16   SEP #$22          ; Set Z explicitly. Success carries A=3, so callers must branch on the flag.
02:D901   8  16   RTL
```

### 04:D308

Player-target entry used by windup, volley and tracker.

```asm
; Source    M   X   Instruction       Interpretation
04:D308   8   8   PHP               ; Remember the caller widths and flags.
04:D309   8   8   REP #$20
04:D30B  16   8   LDA $05
04:D30D  16   8   STA $0000         ; Save the actor's integer X in scratch word 0.
04:D310  16   8   LDA $08
04:D312  16   8   STA $0002         ; Save its Y in word 2.
04:D315  16   8   LDA $09DD
04:D318  16   8   STA $0004         ; Target player X in word 4.
04:D31B  16   8   LDA $09E0
04:D31E  16   8   STA $0006         ; Target player Y in word 6.
04:D321  16   8   BRA $04:D326      ; Join the common selector with 16-bit A.
```

### 04:D323

Prepared-target entry used by the return.

```asm
; Source    M   X   Instruction       Interpretation
04:D323   8   8   PHP               ; Preserve flags without overwriting the caller's four scratch words.
04:D324   8   8   REP #$20          ; Enter the shared path with 16-bit A.
```

### 04:D326

Construct the octant and select one of five slope bins.

```asm
; Source    M   X   Instruction       Interpretation
04:D326  16   8   SEP #$10          ; Use 8-bit X and Y. Both entry paths have 16-bit A.
04:D328  16   8   PHD               ; Save the actor direct page before selecting scratch page zero.
04:D329  16   8   LDA #$0000
04:D32C  16   8   TCD               ; Set D to zero.
04:D32D  16   8   LDX #$00          ; Start table index at zero.
04:D32F  16   8   LDA $04
04:D331  16   8   SEC
04:D332  16   8   SBC $00           ; Wrapped target X minus source X.
04:D334  16   8   STA $08
04:D336  16   8   BPL $04:D344      ; Keep nonnegative values. Otherwise negate and add $20 to the index.
04:D338  16   8   EOR #$FFFF
04:D33B  16   8   INC A
04:D33C  16   8   STA $08           ; Store the 16-bit horizontal magnitude.
04:D33E  16   8   TXA
04:D33F  16   8   CLC
04:D340  16   8   ADC #$0020        ; Set the negative-X contribution.
04:D343  16   8   TAX
04:D344  16   8   LDA $02
04:D346  16   8   SEC
04:D347  16   8   SBC $06           ; Wrapped source Y minus target Y, positive upward.
04:D349  16   8   STA $0A
04:D34B  16   8   BPL $04:D359      ; A negative value contributes $10 after negation.
04:D34D  16   8   EOR #$FFFF
04:D350  16   8   INC A
04:D351  16   8   STA $0A           ; Store the vertical magnitude.
04:D353  16   8   TXA
04:D354  16   8   CLC
04:D355  16   8   ADC #$0010        ; Set the negative-Y contribution.
04:D358  16   8   TAX
04:D359  16   8   LDA $0A
04:D35B  16   8   CMP $08
04:D35D  16   8   BCS $04:D36D      ; If Y magnitude is at least X magnitude, skip the swap. A tie keeps the original octant.
04:D35F  16   8   PHA
04:D360  16   8   LDA $08
04:D362  16   8   STA $0A           ; Move the larger X magnitude into the major word.
04:D364  16   8   PLA
04:D365  16   8   STA $08           ; Move Y into the minor word.
04:D367  16   8   TXA
04:D368  16   8   CLC
04:D369  16   8   ADC #$0008        ; Add 8 for horizontal dominance.
04:D36C  16   8   TAX
04:D36D  16   8   LDA $08
04:D36F  16   8   ASL A
04:D370  16   8   ASL A
04:D371  16   8   ASL A
04:D372  16   8   STA $08           ; Scale the minor word by eight with word wrap.
04:D374  16   8   LDA $0A
04:D376  16   8   ASL A
04:D377  16   8   STA $0C           ; Save twice the initial major value as a constant increment.
04:D379  16   8   LDY #$04          ; Limit slope-bin increments to four.
04:D37B  16   8   LDA $0A
04:D37D  16   8   CMP $08
04:D37F  16   8   BCS $04:D38C      ; Stop on unsigned major >= scaled minor. Exact boundaries stay in the lower bin.
04:D381  16   8   LDA $0A
04:D383  16   8   CLC
04:D384  16   8   ADC $0C           ; Try the next odd multiple of the original major, wrapping at 16 bits.
04:D386  16   8   STA $0A
04:D388  16   8   INX               ; Advance the heading table index once per failed threshold.
04:D389  16   8   DEY
04:D38A  16   8   BNE $04:D37B      ; At most four tests, against 1, 3, 5 and 7 times the initial major.
04:D38C  16   8   PLD               ; Restore the actor direct page.
04:D38D  16   8   SEP #$20
04:D38F   8   8   LDA $B42C,X       ; Read a byte at DBR:$B42C+X, with the X3 bank $06. Each octant uses offsets 0 through 4 of an eight-byte row. Coincident points select heading zero.
04:D392   8   8   PLP               ; Restore caller status without discarding the heading.
```

### 04:D393

Return the selected direction.

```asm
; Source    M   X   Instruction       Interpretation
04:D393   8   8   RTL               ; All three reviewed body callers requested an 8-bit result. PLP restored their widths.
```

### 04:BE35

Compute a draw from the two-byte generator state.

```asm
; Source    M   X   Instruction       Interpretation
04:BE35   8   8   PHP               ; Save the caller status.
04:BE36   8   8   REP #$20
04:BE38  16   8   LDA $09D6         ; Read the old state as a word.
04:BE3B  16   8   ASL A
04:BE3C  16   8   CLC
04:BE3D  16   8   ADC $09D6         ; Triple the old word modulo 65536.
04:BE40  16   8   XBA               ; Bring the product's high byte into the low accumulator.
04:BE41  16   8   SEP #$20
04:BE43   8   8   STA $09D7         ; Store the high byte as the new upper state byte.
04:BE46   8   8   CLC
04:BE47   8   8   ADC $09D6         ; Add the old low byte modulo 256.
04:BE4A   8   8   STA $09D6         ; Store and return the new low byte for the orbit or return mask.
04:BE4D   8   8   PLP               ; Restore the flags saved at this call.
```

### 04:BE4E

Return the generator output.

```asm
; Source    M   X   Instruction       Interpretation
04:BE4E   8   8   RTL               ; Both reviewed body calls enter and exit with byte registers.
```

### 08:A312

Advance the tracker before deciding whether it can still acquire.

```asm
; Source    M   X   Instruction       Interpretation
08:A312   8   8   JSL $02D78E       ; Move the child before testing its old timer.
08:A316   8   8   REP #$20
08:A318  16   8   LDA $34
08:A31A  16   8   BEQ $08:A343      ; An already-zero timer takes the expiry route.
08:A31C  16   8   DEC $34           ; Decrement the full 16-bit timer.
08:A31E  16   8   SEP #$20
08:A320   8   8   JSR $A539         ; Retarget on the separate byte schedule.
08:A323   8   8   REP #$10
08:A325   8  16   LDX #$09D8
08:A328   8  16   JSL $04CC5C       ; Test player overlap with X pointing at the player record.
08:A32C   8  16   SEP #$10
08:A32E   8   8   BCC $08:A340      ; No carry leaves the tracker in flight.
08:A330   8   8   LDA #$02
08:A332   8   8   STA $02           ; Select the contact pose state.
08:A334   8   8   LDA #$72
08:A336   8   8   JSL $01802B       ; Request the contact cue.
08:A33A   8   8   LDA #$01
08:A33C   8   8   JSL $04B967       ; Install pose 1 without setting owner lock yet.
08:A340   8   8   SEP #$30          ; Leave in byte mode.
08:A342   8   8   RTS
```

### 08:A343

Publish tracker expiry.

```asm
; Source    M   X   Instruction       Interpretation
08:A343  16   8   SEP #$20          ; The branch from $08:A31A enters with 16-bit A.
08:A345   8   8   REP #$10
08:A347   8  16   LDX $38           ; Read the saved 16-bit owner record address.
08:A349   8  16   LDA #$40
08:A34B   8  16   ORA $003F,X
08:A34E   8  16   STA $003F,X       ; OR bit 6 into the owner flag byte, preserving any lock.
08:A351   8  16   SEP #$10          ; Return with byte indexes.
08:A353   8   8   RTS
```

### 08:A354

Publish tracker lock only after the contact marker.

```asm
; Source    M   X   Instruction       Interpretation
08:A354   8   8   SEP #$20
08:A356   8   8   LDA $0F
08:A358   8   8   BPL $08:A376      ; Before the marker, only copy the player coordinates.
08:A35A   8   8   LDA #$04
08:A35C   8   8   STA $02           ; Write the intermediate child action.
08:A35E   8   8   LDA #$02
08:A360   8   8   JSL $04B967       ; Install the locked pose.
08:A364   8   8   REP #$10
08:A366   8  16   LDX $38           ; Use a word index for the owner record.
08:A368   8  16   LDA $003F,X
08:A36B   8  16   ORA #$80
08:A36D   8  16   STA $003F,X       ; Set owner flag bit 7 without erasing bit 6.
08:A370   8  16   LDA #$06
08:A372   8  16   STA $02           ; Store the following action.
08:A374   8  16   SEP #$10
08:A376   8   8   REP #$20
08:A378  16   8   LDA $09DD
08:A37B  16   8   STA $05           ; Copy player integer X without touching the fraction.
08:A37D  16   8   LDA $09E0
08:A380  16   8   STA $08           ; Copy player integer Y without touching the fraction.
08:A382  16   8   SEP #$20
08:A384   8   8   RTS
```

### 08:A3EA

Keep bees in orbit until the same owner flags allow release.

```asm
; Source    M   X   Instruction       Interpretation
08:A3EA   8   8   JSR $A55F         ; Sample the orbit before deciding on release.
08:A3ED   8   8   REP #$10
08:A3EF   8  16   LDX $38           ; Load the 16-bit owner address.
08:A3F1   8  16   LDA $003F,X       ; Read the shared tracker status.
08:A3F4   8  16   SEP #$10
08:A3F6   8   8   BIT #$C0
08:A3F8   8   8   BEQ $08:A425      ; Neither status bit set keeps the bee orbiting.
08:A3FA   8   8   LDA $3B
08:A3FC   8   8   LSR A
08:A3FD   8   8   LSR A
08:A3FE   8   8   EOR #$FF
08:A400   8   8   INC A
08:A401   8   8   AND #$1F
08:A403   8   8   STA $35           ; Use the negated quarter-index modulo 32 as the initial heading.
08:A405   8   8   ASL A
08:A406   8   8   ASL A
08:A407   8   8   TAX
08:A408   8   8   REP #$20
08:A40A  16   8   LDA $06E18E,X
08:A40E  16   8   STA $1A           ; Store horizontal flight speed.
08:A410  16   8   LDA $06E190,X
08:A414  16   8   STA $1C           ; Store vertical speed.
08:A416  16   8   LDA #$012C
08:A419  16   8   STA $3C           ; Store lifetime 300 as a word.
08:A41B  16   8   SEP #$20
08:A41D   8   8   LDA #$04
08:A41F   8   8   STA $02           ; Select the next bee state.
08:A421   8   8   LDA #$14
08:A423   8   8   STA $34           ; Set the delay byte to 20.
08:A425   8   8   RTS
```

### 08:A4F1

Route cleanup by shot role.

```asm
; Source    M   X   Instruction       Interpretation
08:A4F1   8   8   LDX $37           ; The even role indexes the retirement table.
08:A4F3   8   8   JMP ($A4FE,X)     ; Jump through four words at $08:A4FE.
```

### 08:A50E

Retire a bee exactly once on the normal return path.

```asm
; Source    M   X   Instruction       Interpretation
08:A50E   8   8   REP #$10
08:A510   8  16   LDX $38           ; Load the parent from the child word at +$38.
08:A512   8  16   INC $003B,X       ; Restore one unit of the parent's capacity.
08:A515   8  16   LDA $003B,X
08:A518   8  16   CMP #$04
08:A51A   8  16   BNE $08:A523      ; If the new value differs from four, skip the final marker and jump directly to release with X still 16-bit.
08:A51C   8  16   ORA #$80
08:A51E   8  16   STA $003B,X       ; Publish $84 so the body can distinguish all returned from all available at launch.
08:A521   8  16   SEP #$10          ; The marked path restores 8-bit indexes.
```

### 08:A523

Common shot cleanup.

```asm
; Source    M   X   Instruction       Interpretation
08:A523   8   8   JML $02D933       ; Tail-call the slot release. The long jump encodes no width-dependent operand. Nonfinal bee retirement arrives with 16-bit indexes, other paths with 8-bit indexes.
```

### 08:A527

Retire a tracker while preserving lock.

```asm
; Source    M   X   Instruction       Interpretation
08:A527   8   8   REP #$10
08:A529   8  16   LDX $38           ; Recover the parent pointer.
08:A52B   8  16   LDA $003F,X
08:A52E   8  16   ORA #$40
08:A530   8  16   STA $003F,X       ; Set expiry even if lock had been published earlier.
08:A533   8  16   SEP #$10
08:A535   8   8   JML $02D933       ; Transfer to slot release.
```

### 08:A539

Select a fresh, slower heading on the tracker's own schedule.

```asm
; Source    M   X   Instruction       Interpretation
08:A539   8   8   LDA $03
08:A53B   8   8   BEQ $08:A55E      ; Zero budget disables retargeting.
08:A53D   8   8   DEC $0B           ; Spend a countdown tick.
08:A53F   8   8   BNE $08:A55E      ; Only zero selects a new direction.
08:A541   8   8   DEC $03           ; Consume a retarget opportunity.
08:A543   8   8   LDA #$0A
08:A545   8   8   STA $0B           ; Reload ten ticks.
08:A547   8   8   JSL $04D308       ; Use the player-target selector also used by the body.
08:A54B   8   8   AND #$1F          ; Keep the low five bits and multiply by four.
08:A54D   8   8   ASL A
08:A54E   8   8   ASL A
08:A54F   8   8   TAX
08:A550   8   8   REP #$20
08:A552  16   8   LDA $E10E,X       ; Read the slower component pair at DBR:$E10E+4*heading.
08:A555  16   8   STA $1A           ; Write horizontal speed.
08:A557  16   8   LDA $E110,X
08:A55A  16   8   STA $1C           ; Write upward-positive vertical speed.
08:A55C  16   8   SEP #$20
08:A55E   8   8   RTS
```

### 08:A1DA

Force role six if the owner is defeated.

```asm
; Source    M   X   Instruction       Interpretation
08:A1DA   8   8   LDA $1F54
08:A1DD   8   8   CMP #$04
08:A1DF   8   8   BNE $08:A1EA      ; Continue to ordinary role dispatch unless the published primary state is four.
08:A1E1   8   8   STA $01           ; Select the cleanup routine.
08:A1E3   8   8   LDA #$06
08:A1E5   8   8   STA $37           ; Override the role with six, bypassing the normal owner callback.
08:A1E7   8   8   JMP $A4F1         ; Jump directly to retirement.
```

### 08:A1EA

Dispatch a live shot.

```asm
; Source    M   X   Instruction       Interpretation
08:A1EA   8   8   LDX $37           ; Use the ordinary role byte as an even offset.
08:A1EC   8   8   JMP ($A1EF,X)     ; Jump through the three words at $08:A1EF.
```

### 08:A2EB

Separate tracker logic from the display cadence.

```asm
; Source    M   X   Instruction       Interpretation
08:A2EB   8   8   LDX $02           ; Use the tracker action byte.
08:A2ED   8   8   JSR ($A30A,X)     ; Call the update selected by four 16-bit entries.
08:A2F0   8   8   JSR $A385         ; Evaluate retirement after state logic.
08:A2F3   8   8   LDA $09CC
08:A2F6   8   8   LSR A
08:A2F7   8   8   BCS $08:A2FA      ; An odd counter continues to visibility and display. An even counter returns.
08:A2F9   8   8   RTL
```

### 08:A385

Schedule tracker retirement.

```asm
; Source    M   X   Instruction       Interpretation
08:A385   8   8   LDA $1F56
08:A388   8   8   BEQ $08:A395      ; A zero published owner substate requests cleanup.
08:A38A   8   8   REP #$10
08:A38C   8  16   LDX $38           ; Load the owner address as a 16-bit index.
08:A38E   8  16   LDA $003B,X       ; Read the owner's full capacity byte.
08:A391   8  16   SEP #$10
08:A393   8   8   BPL $08:A399      ; A clear sign bit keeps the tracker active.
08:A395   8   8   LDA #$04
08:A397   8   8   STA $01           ; Request retirement on the next dispatch.
08:A399   8   8   RTS
```

### 39:9E5F

Publish the boss state for the projectile pool.

```asm
; Source    M   X   Instruction       Interpretation
39:9E5F   8   8   LDA $01
39:9E61   8   8   STA $1F54         ; Cache the boss primary state for defeat detection.
39:9E64   8   8   LDA $02
39:9E66   8   8   STA $1F55         ; Publish the current action.
39:9E69   8   8   LDA $03
39:9E6B   8   8   STA $1F56         ; Publish the substate checked by the tracker.
39:9E6E   8   8   JSL $02D636       ; Update visibility.
39:9E72   8   8   JML $04B94A       ; End through the pose advance.
```

## Sources

- `docs/bosses/X3.md`
- `docs/bosses/encounters/X3-BlastHornet.md`
- `docs/bosses/review/X3-BlastHornet.md`
- `docs/bosses/review/X3-BlastHornet-details.md`
- `XSharp.Bosses.X3/Controllers/BlastHornetControl.cs`
- `XSharpShared/Engine/Enemies/Native/NativeAim32.cs`
- `XSharp.Tests/X3BlastHornetControlTests.cs`
- `XSharp.Bosses.X3/BlastHornetProjectiles.cs`
- `docs/parity/cloud-reviews/x3-hornet-orbit.md`

## Open questions

- Static analysis of the local USA revision only. No encounter replay, measured timing or verification of gameplay equivalence.
- Startup loads DBR $06 at $00:803B. Absolute indexed octant and flight references assume that mapping in the actor context. The intervening bank history was not traced. The scheduler and its tables use the $80 LoROM mirror of bank $00.
- The admission and defeat handlers, Gravity Well interruption, full hitbox resolution and later projectile motion are outside this control-flow slice. No positive writer of the volley gate was established here.
- The isolated Fly and AdvanceTracker implementations at ec8ed7b1f agree on all 2,048 orbit updates and 48 dispatch cases tested. The two fixed-point files and the controller are unchanged at ce0f310a6. With neither status bit and zero capacity both wait for a notification. The earlier suspicion of immediate closure in this case did not reproduce. Verify the first notification and actual retirement order after four successful launches in a full encounter.
