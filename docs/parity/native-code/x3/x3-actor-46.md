# X3 — Bit admission, projectile phases and officer outcomes

X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. Type 3 ID $46 uses the Bit room controller, confirmed by the $80:FABB word, the $80:FC65 bridge and the class data at $06:E3E7. The eight subtype-zero records on stages $01 through $08 have native indices 90, 43, 32, 37, 92, 42, 53 and 77 respectively. Each immediately follows a subtype-zero $47 at the same coordinates. That order describes the native event stream. It does not establish which officer will activate. The current stage weapon, eight inventory words, retry stage, random parity and outcome bits decide admission. During combat the actor submits its position before scanning weapons. Ring and fireball throws alternate by completed leap cycles. A full projectile pool still consumes the release marker. Defeat splits by the last weapon column into destruction or retreat. The retreat amplitude depends on the global gameplay clock. Its final step byte becomes the exit delay.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Body D = $0D18 + $40*n, n=0..14 | +$01 | 1 | Outer mode byte offset. Values 0, 2, 4, 6, 8 and 10 dispatch through $07:8F4A. | `07:8F45`, `07:8FE3`, `07:9103`, `07:9152` |
| Body D = $0D18 + $40*n, n=0..14 | +$02 | 1 | Setup phase, then combat family (zero throws, two jumps) and later explosion state. | `07:8F78`, `07:8FE1`, `07:9049`, `07:911E`, `07:9154` |
| Body D = $0D18 + $40*n, n=0..14 | +$03 | 1 | Family-specific byte offset into word tables. Mirrored to $1F56. | `07:9053`, `07:91B3`, `07:9232`, `07:917E` |
| Body D = $0D18 + $40*n, n=0..14 | +$05 | 2 | Integer X in pixels after its fractional byte at +$04. | `07:902A`, `39:AAD4` |
| Body D = $0D18 + $40*n, n=0..14 | +$08 | 2 | Integer Y in pixels after its fractional byte at +$07. | `07:9033`, `07:9083`, `05:A9E6` |
| Body D = $0D18 + $40*n, n=0..14 | +$0F | 1 | Marker. Bit 6 releases the attack, bit 7 signals completion. | `07:91D6`, `07:91E5`, `07:9283` |
| Body D = $0D18 + $40*n, n=0..14 | +$11 | 1 | Facing is bit 6. Hit processing clears bits 1 to 3. | `07:901E`, `07:9149`, `07:928F` |
| Body D = $0D18 + $40*n, n=0..14 | +$1A | 2 | 8.8 horizontal speed. Dash overwrites the high byte. | `07:903F`, `07:929F`, `07:92BD` |
| Body D = $0D18 + $40*n, n=0..14 | +$1C | 2 | Upward-positive 8.8 speed. During retreat this word holds the reference Y. | `07:903D`, `07:92A1`, `07:940D`, `05:A9BB` |
| Body D = $0D18 + $40*n, n=0..14 | +$1E | 1 | Downward velocity change per update in 1/256 pixel units. | `07:92C3`, `07:9413` |
| Body D = $0D18 + $40*n, n=0..14 | +$20 | 2 | Descriptor address $EA49 in data bank $06. | `07:9038` |
| Body D = $0D18 + $40*n, n=0..14 | +$27 | 1 | Low seven health bits with a high status bit during refill. | `07:9014`, `07:90ED`, `07:90F8`, `07:91FA` |
| Body D = $0D18 + $40*n, n=0..14 | +$28 | 1 | Receiver $1A becomes one during recovery. Its row is $06:E4A5 plus the word $03D6 at $06:E4D9. | `07:8FDA`, `07:9145` |
| Body D = $0D18 + $40*n, n=0..14 | +$2B | 1 | Terrain flags. Bit 2 is floor, bits 0 and 1 indicate side hits. | `07:908D`, `07:9249`, `07:92B7` |
| Body D = $0D18 + $40*n, n=0..14 | +$2F | 1 | Airborne latch. Delays defeat until a landing. | `07:9253`, `07:9409`, `07:9325` |
| Body D = $0D18 + $40*n, n=0..14 | +$37 | 1 | Hit recovery countdown in updates. | `07:8FE7`, `07:9141` |
| Body D = $0D18 + $40*n, n=0..14 | +$38 | 1 | Saved display flag mask. | `07:9020`, `07:9164`, `07:9462` |
| Body D = $0D18 + $40*n, n=0..14 | +$39 | 1 | Shared wait, health divider, repeat delay and retreat step byte. Last retreat step becomes the final countdown. | `07:904D`, `07:90E5`, `07:9208`, `05:A9D2`, `07:93C2` |
| Body D = $0D18 + $40*n, n=0..14 | +$3A | 1 | Throw attempts, remaining leaps or exit table byte offset depending on phase. | `07:91E1`, `07:921E`, `07:92EF`, `07:9303` |
| Body D = $0D18 + $40*n, n=0..14 | +$3B | 1 | Cycle parity for projectile selection. The body setup shown does not explicitly initialize it. | `07:92FC`, `07:9429` |
| Body D = $0D18 + $40*n, n=0..14 | +$3B | 2 | Overlapping retreat distance in pixels. | `05:A9B7`, `05:A9E1`, `05:A9ED` |
| Body D = $0D18 + $40*n, n=0..14 | +$3D | 1 | Release guard, falling script guard, then zero for destruction or one for retreat. | `07:91DF`, `07:9264`, `07:91A8`, `07:92FF` |
| Projectile $1318 + $40*n, n=0..7 | +$0A | 1 | ID $2A in the projectile directory. | `07:9455`, `80:DCB9` |
| Projectile $1318 + $40*n, n=0..7 | +$37 | 1 | Byte offset zero for ring, two for flame or four for fireball. | `07:942F`, `07:9436`, `07:9449`, `39:AA84` |
| Projectile $1318 + $40*n, n=0..7 | +$38 | 2 | Raw 16-bit body address. | `07:946E`, `39:AAB2`, `39:AD09` |
| Low WRAM ($7E:0000) | +$09CC | 1 | Gameplay counter. Low three bits govern retreat speed and bit zero selects its side. | `05:A9CB`, `05:A9D0`, `05:A9D4` |
| Low WRAM ($7E:0000) | +$1F1F | 2 | Published body address. Cleared after airborne defeat resolves. | `07:9042`, `07:933A` |
| Low WRAM ($7E:0000) | +$1F2F | 1 | Lethal weapon column used to choose the outcome. | `07:9187` |
| Low WRAM ($7E:0000) | +$1F54 | 3 | Three byte mirrors of body mode, family and phase. | `07:9176`, `07:917B`, `07:9180`, `39:ACAE` |
| Low WRAM ($7E:0000) | +$1F57 | 1 | Saved receiver for the flash service. | `07:8FDC`, `07:911A` |
| Low WRAM ($7E:0000) | +$1FAE | 1 | Current stage index. | `07:8FA0`, `07:9001`, `02:E27B` |
| Low WRAM ($7E:0000) | +$1FB2 | 1 | Bit 2 records introduction presentation independently of the retry stage. | `07:90B4`, `07:90C6` |
| Low WRAM ($7E:0000) | +$1FBB | 16 | Eight little-endian inventory words with two-byte stride. | `02:E282`, `02:E0FF`, `02:E102` |
| Low WRAM ($7E:0000) | +$1FD8 | 1 | Low bits. Either blocks admission. Retreat sets one, destruction sets both. | `07:8FAD`, `07:939B`, `07:93F2` |
| Low WRAM ($7E:0000) | +$1FD9 | 1 | Low nibble for Bit. The successful admission OR preserves the high nibble and any already set low bits. | `07:8F9B`, `07:8FC0` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FABB` | `65 FC` | `80` | `80:FC65` | `80:DD24` | Byte offset $8C. Enter the room controller. |
| `07:8F4A` | `78 8F` | `07` | `07:8F78` | `07:8F47` | Byte offset $00. Dispatch encounter setup. |
| `07:8F4C` | `16 91` | `07` | `07:9116` | `07:8F47` | Byte offset $02. Run action, submission, weapons and contact in order. |
| `07:8F4E` | `FF 92` | `07` | `07:92FF` | `07:8F47` | Byte offset $04. Select the retreat table. |
| `07:8F50` | `56 8F` | `07` | `07:8F56` | `07:8F47` | Byte offset $06. Delayed common field effect. |
| `07:8F52` | `62 8F` | `07` | `07:8F62` | `07:8F47` | Byte offset $08. Resume the aerial family. |
| `07:8F54` | `68 8F` | `07` | `07:8F68` | `07:8F47` | Byte offset $0A. Resolve the alternate weapon response. |
| `07:8F7D` | `85 8F` | `07` | `07:8F85` | `07:8F7A` | Byte offset $00. Check the current stage and acquired weapon count. |
| `07:8F7F` | `F1 8F` | `07` | `07:8FF1` | `07:8F7A` | Byte offset $02. Count the startup delay. |
| `07:8F81` | `0E 90` | `07` | `07:900E` | `07:8F7A` | Byte offset $04. Hold until the transfer completes. |
| `07:8F83` | `53 90` | `07` | `07:9053` | `07:8F7A` | Byte offset $06. Update the entrance phase then submit and advance. |
| `07:9060` | `6C 90` | `07` | `07:906C` | `07:9055` | Byte offset $00. Select the falling script. |
| `07:9062` | `77 90` | `07` | `07:9077` | `07:9055` | Byte offset $02. Fall until the floor probe qualifies. |
| `07:9064` | `9E 90` | `07` | `07:909E` | `07:9055` | Byte offset $04. Observe the existing marker. |
| `07:9066` | `AD 90` | `07` | `07:90AD` | `07:9055` | Byte offset $06. Check the wait before decrement. |
| `07:9068` | `D7 90` | `07` | `07:90D7` | `07:9055` | Byte offset $08. Wait for the dialogue flag. |
| `07:906A` | `E5 90` | `07` | `07:90E5` | `07:9055` | Byte offset $0A. Fill on even intervals. |
| `07:91AF` | `B3 91` | `07` | `07:91B3` | `07:9120` | Byte offset $00. Dispatch the throwing family. |
| `07:91B1` | `32 92` | `07` | `07:9232` | `07:9120` | Byte offset $02. Dispatch the five airborne phases. |
| `07:91B8` | `C0 91` | `07` | `07:91C0` | `07:91B5` | Byte offset $00. Start the throw family. |
| `07:91BA` | `D2 91` | `07` | `07:91D2` | `07:91B5` | Byte offset $02. Consume the release marker. |
| `07:91BC` | `F6 91` | `07` | `07:91F6` | `07:91B5` | Byte offset $04. Choose a second throw at low health. |
| `07:91BE` | `23 92` | `07` | `07:9223` | `07:91B5` | Byte offset $06. Restart the throw without clearing the count. |
| `07:9237` | `41 92` | `07` | `07:9241` | `07:9234` | Byte offset $00. Integrate the leap and test support first. |
| `07:9239` | `83 92` | `07` | `07:9283` | `07:9234` | Byte offset $02. Choose dash direction on the terminal marker. |
| `07:923B` | `AF 92` | `07` | `07:92AF` | `07:9234` | Byte offset $04. Dash horizontally until a side hit. |
| `07:923D` | `D0 92` | `07` | `07:92D0` | `07:9234` | Byte offset $06. Resolve falling during combat or defeat. |
| `07:923F` | `EB 92` | `07` | `07:92EB` | `07:9234` | Byte offset $08. Count completed leaps. |
| `07:9319` | `25 93` | `07` | `07:9325` | `07:9305` | Byte offset $00. Resolve airborne defeat first. |
| `07:931B` | `72 93` | `07` | `07:9372` | `07:9305` | Byte offset $02. Count down the retreat message separately. |
| `07:931D` | `85 93` | `07` | `07:9385` | `07:9305` | Byte offset $04. Wait for the outcome message to close. |
| `07:931F` | `F0 93` | `07` | `07:93F0` | `07:9305` | Byte offset $06. Commit retreat. |
| `07:9321` | `F9 93` | `07` | `07:93F9` | `07:9305` | Byte offset $08. Continue retreat. |
| `07:9323` | `C2 93` | `07` | `07:93C2` | `07:9305` | Byte offset $0A. Count down and release the room. |
| `07:930D` | `25 93` | `07` | `07:9325` | `07:930A` | Byte offset $00. Resolve airborne defeat first. |
| `07:930F` | `5F 93` | `07` | `07:935F` | `07:930A` | Byte offset $02. Count down and request the destruction message. |
| `07:9311` | `85 93` | `07` | `07:9385` | `07:930A` | Byte offset $04. Wait for the outcome message to close. |
| `07:9313` | `90 93` | `07` | `07:9390` | `07:930A` | Byte offset $06. Commit destruction and select the shared explosion. |
| `07:9315` | `A8 93` | `07` | `07:93A8` | `07:930A` | Byte offset $08. Guard the explosion by the remaining delay. |
| `07:9317` | `C2 93` | `07` | `07:93C2` | `07:930A` | Byte offset $0A. Count down and release the room. |
| `80:F92C` | `0B FA` | `80` | `80:FA0B` | `80:DCBD` | Byte offset $54. Child veneer. |
| `39:AA89` | `8F AA` | `39` | `39:AA8F` | `39:AA86` | Byte offset $00. Ring states. |
| `39:AA8B` | `7A AC` | `39` | `39:AC7A` | `39:AA86` | Byte offset $02. Dash flame states. |
| `39:AA8D` | `E0 AC` | `39` | `39:ACE0` | `39:AA86` | Byte offset $04. Fireball states. |
| `39:AA94` | `A0 AA` | `39` | `39:AAA0` | `39:AA91` | Byte offset $00. Place the ring relative to its owner. |
| `39:AC7F` | `8B AC` | `39` | `39:AC8B` | `39:AC7C` | Byte offset $00. Set up the flame. |
| `39:AC81` | `AE AC` | `39` | `39:ACAE` | `39:AC7C` | Byte offset $02. Observe the published body mode. |
| `39:ACE5` | `F1 AC` | `39` | `39:ACF1` | `39:ACE2` | Byte offset $00. Place the fireball. |
| `80:FC66` | `43 8F 07` | encoded | `07:8F43` | `80:FC65` | Pass the body direct page to bank $07. |
| `07:8F5F` | `3F DB 02` | encoded | `02:DB3F` | `07:8F5E` | Tail-call the common effect controller. |
| `07:8F69` | `FE DD 02` | encoded | `02:DDFE` | `07:8F68` | Invoke the shared boss variant of the status service. |
| `07:8F73` | `4D 91` | `07` | `07:914D` | `07:8F72` | Otherwise take the common defeat setup. |
| `07:8F76` | `16 91` | `07` | `07:9116` | `07:8F75` | Execute the active handler on this dispatch. |
| `07:8F86` | `7B E2 02` | encoded | `02:E27B` | `07:8F85` | Check the indexed stage weapon byte. Carry set rejects. |
| `07:8F8C` | `FB E0 02` | encoded | `02:E0FB` | `07:8F8B` | Count the eight nonzero weapon words. |
| `07:8FA6` | `35 BE 04` | encoded | `04:BE35` | `07:8FA5` | Only unmatched stages at those counts consume one RNG value. |
| `07:8FB5` | `28 D9 02` | encoded | `02:D928` | `07:8FB4` | Reject via record release without clearing the linked source byte. |
| `07:8FD3` | `6D 85 00` | encoded | `00:856D` | `07:8FD2` | Call the shared command service. |
| `07:8FD7` | `5C E1 02` | encoded | `02:E15C` | `07:8FD6` | With DB=$06, record $E28E+5*($46-1) gives assembly $8A, contact 1, HP 32 and receiver $1A. The initializer returns both widths at eight. |
| `07:8FEE` | `CA D1 04` | encoded | `04:D1CA` | `07:8FED` | Tail-call the player lock service. |
| `07:900B` | `DC B1 00` | encoded | `00:B1DC` | `07:900A` | Schedule the task which sets $0040. |
| `07:9050` | `CA D1 04` | encoded | `04:D1CA` | `07:904F` | Reassert the player lock. |
| `07:9059` | `36 D6 02` | encoded | `02:D636` | `07:9058` | Request drawing after the selected phase returns. |
| `07:905D` | `4A B9 04` | encoded | `04:B94A` | `07:905C` | Advance the script even when the phase already advanced it. |
| `07:9073` | `67 B9 04` | encoded | `04:B967` | `07:9072` | Initialize selector four. |
| `07:9078` | `12 D8 02` | encoded | `02:D812` | `07:9077` | Subtract vertical velocity from position. |
| `07:908A` | `F7 C0 04` | encoded | `04:C0F7` | `07:9089` | Check terrain only after passing that threshold. |
| `07:909A` | `4A B9 04` | encoded | `04:B94A` | `07:9099` | The actual target is the countdown advance $B94A, not the initializer $B967. A=$06 does not select a new script here. |
| `07:90A9` | `67 B9 04` | encoded | `04:B967` | `07:90A8` | Initialize selector zero. |
| `07:90D3` | `B1 FC 02` | encoded | `02:FCB1` | `07:90D2` | Request the introduction through the shared message routine. |
| `07:90FD` | `2B 80 01` | encoded | `01:802B` | `07:90FC` | Queue the increment command. |
| `07:910C` | `EF D1 04` | encoded | `04:D1EF` | `07:910B` | Release normal player action when the player state permits. |
| `07:9112` | `BC 84 00` | encoded | `00:84BC` | `07:9111` | Invoke the shared transition command. |
| `07:9117` | `D5 D8 04` | encoded | `04:D8D5` | `07:9116` | If player HP masked by $7F is zero the guard writes one to +$30. |
| `07:911B` | `64 DF 02` | encoded | `02:DF64` | `07:911A` | The common flash service restores +$28 from $1F57 when +$37 counts down to zero. |
| `07:9124` | `36 D6 02` | encoded | `02:D636` | `07:9123` | Refresh submission before checking damage. |
| `07:9128` | `74 CB 04` | encoded | `04:CB74` | `07:9127` | Read the weapon result through the shared scan. |
| `07:9134` | `31 CB 04` | encoded | `04:CB31` | `07:9133` | Only the zero-result surviving path checks player contact. |
| `07:913C` | `00 80 01` | encoded | `01:8000` | `07:913B` | Dispatch the hit command. |
| `07:914E` | `87 91` | `07` | `07:9187` | `07:914D` | Classify the last damage column. |
| `07:9169` | `CA D1 04` | encoded | `04:D1CA` | `07:9168` | Inhibit the player. |
| `07:9171` | `6D 85 00` | encoded | `00:856D` | `07:9170` | Issue the shared command before falling through. |
| `07:9184` | `4A B9 04` | encoded | `04:B94A` | `07:9183` | Advance the script after all checks. |
| `07:91C1` | `3F E1 02` | encoded | `02:E13F` | `07:91C0` | The signed integer player-minus-body X difference sets facing right at equality. |
| `07:91CF` | `67 B9 04` | encoded | `04:B967` | `07:91CE` | Initialize selector two. |
| `07:91DD` | `1E 94` | `07` | `07:941E` | `07:91DC` | Attempt a child allocation. |
| `07:91F2` | `67 B9 04` | encoded | `04:B967` | `07:91F1` | Initialize selector three. |
| `07:9211` | `67 B9 04` | encoded | `04:B967` | `07:9210` | Use selector zero while waiting. |
| `07:9216` | `35 BE 04` | encoded | `04:BE35` | `07:9215` | Consume one RNG value. |
| `07:9221` | `FD 93` | `07` | `07:93FD` | `07:9220` | Reuse the common leap setup. |
| `07:922E` | `67 B9 04` | encoded | `04:B967` | `07:922D` | Restart script two. The release test runs on a later visit. |
| `07:9242` | `F8 D6 02` | encoded | `02:D6F8` | `07:9241` | Apply acceleration before moving. |
| `07:9246` | `F7 C0 04` | encoded | `04:C0F7` | `07:9245` | Resolve the body against the map. |
| `07:9258` | `67 B9 04` | encoded | `04:B967` | `07:9257` | Unlike the introduction, this initializes script six. |
| `07:9269` | `67 B9 04` | encoded | `04:B967` | `07:9268` | Initialize script four. |
| `07:9273` | `B8 DA 02` | encoded | `02:DAB8` | `07:9272` | With Y=$18 the unsigned test is player Y minus body Y plus 24 below 48. |
| `07:927F` | `67 B9 04` | encoded | `04:B967` | `07:927E` | Initialize script one without integrating another step. |
| `07:9288` | `3F E1 02` | encoded | `02:E13F` | `07:9287` | Face the player again. |
| `07:92A6` | `3C 94` | `07` | `07:943C` | `07:92A5` | Attempt the flame regardless of pool availability. |
| `07:92AB` | `67 B9 04` | encoded | `04:B967` | `07:92AA` | Initialize selector five. |
| `07:92B0` | `F3 D7 02` | encoded | `02:D7F3` | `07:92AF` | Integrate X only. |
| `07:92B4` | `F7 C0 04` | encoded | `04:C0F7` | `07:92B3` | Refresh terrain flags. |
| `07:92CC` | `67 B9 04` | encoded | `04:B967` | `07:92CB` | Enter the falling script. |
| `07:92D1` | `F8 D6 02` | encoded | `02:D6F8` | `07:92D0` | Integrate using current velocity and acceleration. |
| `07:92D5` | `F7 C0 04` | encoded | `04:C0F7` | `07:92D4` | Probe for ground. |
| `07:92E7` | `67 B9 04` | encoded | `04:B967` | `07:92E6` | Select script six. |
| `07:92F4` | `FD 93` | `07` | `07:93FD` | `07:92F3` | Otherwise start the next leap now. |
| `07:932A` | `D0 92` | `07` | `07:92D0` | `07:9329` | Otherwise reuse the falling handler until it clears +$2F. |
| `07:932D` | `36 D6 02` | encoded | `02:D636` | `07:932C` | Submit after motion. |
| `07:9331` | `4A B9 04` | encoded | `04:B94A` | `07:9330` | Advance before testing grounded exit on a later dispatch. |
| `07:9337` | `67 B9 04` | encoded | `04:B967` | `07:9336` | Initialize selector zero. |
| `07:9346` | `3F E1 02` | encoded | `02:E13F` | `07:9345` | Face the player. |
| `07:936D` | `B1 FC 02` | encoded | `02:FCB1` | `07:936C` | Request the destructive outcome message. |
| `07:9380` | `B1 FC 02` | encoded | `02:FCB1` | `07:937F` | Use the alternate message request. |
| `07:93A5` | `36 D6 02` | encoded | `02:D636` | `07:93A4` | Shared body submission for the exit states. |
| `07:93B1` | `C9 E1 3F` | encoded | `3F:E1C9` | `07:93B0` | Call the effect state machine. |
| `07:93CF` | `4A 80 01` | encoded | `01:804A` | `07:93CE` | Call the shared service with word indices. |
| `07:93E3` | `BC 84 00` | encoded | `00:84BC` | `07:93E2` | Dispatch the stage restoration command. |
| `07:93E7` | `EF D1 04` | encoded | `04:D1EF` | `07:93E6` | Release player control through the shared guard. |
| `07:93ED` | `28 D9 02` | encoded | `02:D928` | `07:93EC` | Clear the body without rearming its source. |
| `07:93F6` | `B2 A9 05` | encoded | `05:A9B2` | `07:93F5` | Enter the shared retreat initializer. |
| `07:93FA` | `CB A9 05` | encoded | `05:A9CB` | `07:93F9` | Tail-call the oscillating retreat motion. |
| `07:93FE` | `3F E1 02` | encoded | `02:E13F` | `07:93FD` | Refresh facing. |
| `07:941A` | `67 B9 04` | encoded | `04:B967` | `07:9419` | Initialize selector seven. |
| `07:9421` | `DE D8 02` | encoded | `02:D8DE` | `07:9420` | $02:D8DE scans for a zero word at $1318 through $14D8, stride $40. It returns M8 X16 and sets Z only on success. |
| `07:9427` | `4E 94` | `07` | `07:944E` | `07:9426` | Initialize the reserved slot. |
| `07:943F` | `DE D8 02` | encoded | `02:D8DE` | `07:943E` | Both allocation outcomes return M8 X16. |
| `07:9445` | `4E 94` | `07` | `07:944E` | `07:9444` | Reuse projectile setup. |
| `80:FA0C` | `84 AA 39` | encoded | `39:AA84` | `80:FA0B` | Enter the common projectile handler. |
| `39:AAEC` | `67 B9 04` | encoded | `04:B967` | `39:AAEB` | Initialize selector eleven. |
| `39:ACAB` | `67 B9 04` | encoded | `04:B967` | `39:ACAA` | Initialize selector thirteen. |
| `39:AD4E` | `67 B9 04` | encoded | `04:B967` | `39:AD4D` | Initialize selector eight. |
| `05:A9C8` | `36 D6 02` | encoded | `02:D636` | `05:A9C7` | Submit and return. |
| `05:AA03` | `36 D6 02` | encoded | `02:D636` | `05:AA02` | Reuse the common window service. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DD1A

Identify the enemy by its bank-local word

```asm
; Source    M   X   Instruction       Interpretation
80:DD1A  16   8   SEP #$20          ; Normal entry follows the word-sized position copies at $DD10. The regular pass sets D to $0D18 + $40*n for n from zero to fourteen and narrows X before this dispatcher.
80:DD1C   8   8   LDA #$80
80:DD1E   8   8   TRB $0E           ; Clear the previous submission high bit.
80:DD20   8   8   LDA $0A
80:DD22   8   8   ASL A             ; Double byte ID $46.
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; Index $FA2F by $8C. Bank $80 here is the ROM alias of bank $00.
```

### 80:FC65

Enter the room controller

```asm
; Source    M   X   Instruction       Interpretation
80:FC65   8   8   JSL $078F43       ; Pass the body direct page to bank $07.
80:FC69   8   8   RTS               ; Return to the enemy pass.
```

### 07:8F43

Dispatch six outer modes

```asm
; Source    M   X   Instruction       Interpretation
07:8F43   8   8   SEP #$30          ; Select byte accumulator and index widths.
07:8F45   8   8   LDX $01
07:8F47   8   8   JMP ($8F4A,X)     ; +$01 is a word-table byte offset, with no range check.
```

### 07:8F56

Delayed common field effect

```asm
; Source    M   X   Instruction       Interpretation
07:8F56   8   8   LDA $33
07:8F58   8   8   BMI $07:8F5E      ; A negative effect byte skips the delay.
07:8F5A   8   8   DEC $30
07:8F5C   8   8   BNE $07:8F75      ; While the countdown remains nonzero run ordinary combat.
07:8F5E   8   8   JML $02DB3F       ; Tail-call the common effect controller.
```

### 07:8F62

Resume the aerial family

```asm
; Source    M   X   Instruction       Interpretation
07:8F62   8   8   LDA #$02
07:8F64   8   8   STA $02           ; Select action offset two.
07:8F66   8   8   BRA $07:8F75      ; Continue to the active pass.
```

### 07:8F68

Resolve the alternate weapon response

```asm
; Source    M   X   Instruction       Interpretation
07:8F68   8   8   JSL $02DDFE       ; Invoke the shared boss variant of the status service.
07:8F6C   8   8   LDA $01
07:8F6E   8   8   CMP #$04
07:8F70   8   8   BNE $07:8F75      ; Unless it set mode four, enter the active pass.
07:8F72   8   8   JMP $914D         ; Otherwise take the common defeat setup.
```

### 07:8F75

Rejoin combat

```asm
; Source    M   X   Instruction       Interpretation
07:8F75   8   8   JMP $9116         ; Execute the active handler on this dispatch.
```

### 07:8F78

Dispatch encounter setup

```asm
; Source    M   X   Instruction       Interpretation
07:8F78   8   8   LDX $02
07:8F7A   8   8   JMP ($8F7D,X)     ; +$02 selects admission, delay, transfer wait or entrance.
```

### 07:8F85

Check the current stage and acquired weapon count

```asm
; Source    M   X   Instruction       Interpretation
07:8F85   8   8   JSL $02E27B       ; Check the indexed stage weapon byte. Carry set rejects.
07:8F89   8   8   BCS $07:8FB4
07:8F8B   8   8   JSL $02E0FB       ; Count the eight nonzero weapon words.
07:8F8F   8   8   CMP #$04
07:8F91   8   8   BEQ $07:8FAD      ; Four bypasses both the retry and random gates.
07:8F93   8   8   CMP #$05
07:8F95   8   8   BPL $07:8FB4      ; For counts zero through eight, nonnegative after subtracting five rejects five or more.
07:8F97   8   8   CMP #$02
07:8F99   8   8   BMI $07:8FB4      ; Reject zero and one.
07:8F9B   8   8   LDA $1FD9
07:8F9E   8   8   AND #$0F
07:8FA0   8   8   CMP $1FAE
07:8FA3   8   8   BEQ $07:8FAD      ; At two or three compare the low retry nibble with the current stage.
07:8FA5   8   8   JSL $04BE35       ; Only unmatched stages at those counts consume one RNG value.
07:8FA9   8   8   AND #$01
07:8FAB   8   8   BEQ $07:8FB4      ; Reject even rolls.
07:8FAD   8   8   LDA $1FD8
07:8FB0   8   8   BIT #$03
07:8FB2   8   8   BEQ $07:8FB8      ; Both result bits must be clear. This test occurs after the possible RNG call.
07:8FB4   8   8   JML $02D928       ; Reject via record release without clearing the linked source byte.
```

### 07:8FB8

Reserve the encounter and inhibit normal player action

```asm
; Source    M   X   Instruction       Interpretation
07:8FB8   8   8   LDA $1FAE
07:8FBB   8   8   AND #$0F
07:8FBD   8   8   ORA $1FD9
07:8FC0   8   8   STA $1FD9         ; OR the low four stage bits into the existing byte without replacing the saved nibble.
07:8FC3   8   8   LDA #$01
07:8FC5   8   8   TSB $1F5F         ; Set encounter bit zero.
07:8FC8   8   8   LDA #$00
07:8FCA   8   8   STA $7FCD91       ; Clear the shared projectile byte.
07:8FCE   8   8   LDY #$01
07:8FD0   8   8   LDA #$F6
07:8FD2   8   8   JSL $00856D       ; Call the shared command service.
07:8FD6   8   8   JSL $02E15C       ; With DB=$06, record $E28E+5*($46-1) gives assembly $8A, contact 1, HP 32 and receiver $1A. The initializer returns both widths at eight.
07:8FDA   8   8   LDA $28
07:8FDC   8   8   STA $1F57         ; Save the receiver for restoration after a hit.
07:8FDF   8   8   LDA #$02
07:8FE1   8   8   STA $02           ; Advance to offset two.
07:8FE3   8   8   STZ $01           ; Override the common active mode to stay in setup.
07:8FE5   8   8   STZ $03
07:8FE7   8   8   STZ $37           ; Clear hit flash time.
07:8FE9   8   8   LDA #$1E
07:8FEB   8   8   STA $39           ; Start a 30-visit wait.
07:8FED   8   8   JML $04D1CA       ; Tail-call the player lock service.
```

### 07:8FF1

Count the startup delay

```asm
; Source    M   X   Instruction       Interpretation
07:8FF1   8   8   DEC $39
07:8FF3   8   8   BEQ $07:8FF6      ; Advance on the decrement reaching zero.
07:8FF5   8   8   RTL
```

### 07:8FF6

Begin the room transfer

```asm
; Source    M   X   Instruction       Interpretation
07:8FF6   8   8   LDA #$04
07:8FF8   8   8   STA $02           ; Select the transfer wait.
07:8FFA   8   8   LDA $1F18
07:8FFD   8   8   STA $7FCD90       ; Save the previous request in bank $7F.
07:9001   8   8   LDX $1FAE
07:9004   8   8   LDA $EA53,X       ; For the eight stage indices the DB=$06 table supplies $10.
07:9007   8   8   STA $1F18         ; Publish the stage-indexed request.
07:900A   8   8   JML $00B1DC       ; Schedule the task which sets $0040.
```

### 07:900E

Hold until the transfer completes

```asm
; Source    M   X   Instruction       Interpretation
07:900E   8   8   LDA $0040
07:9011   8   8   BEQ $07:9014      ; Continue only at task byte zero.
07:9013   8   8   RTL
```

### 07:9014

Set the room-relative drop origin

```asm
; Source    M   X   Instruction       Interpretation
07:9014   8   8   STZ $27           ; Start the fill at zero health.
07:9016   8   8   STZ $18           ; Clear the resource byte.
07:9018   8   8   LDA #$06
07:901A   8   8   STA $12           ; Pick draw queue offset six.
07:901C   8   8   LDA #$29
07:901E   8   8   STA $11
07:9020   8   8   STA $38           ; Cache the new display flags for hit recovery.
07:9022   8   8   REP #$21
07:9024  16   8   LDA #$00D0
07:9027  16   8   ADC $1E5D
07:902A  16   8   STA $05           ; Integer X is camera left plus 208.
07:902C  16   8   LDA #$FFE0
07:902F  16   8   CLC
07:9030  16   8   ADC $1E60
07:9033  16   8   STA $08           ; Integer Y is camera top minus 32.
07:9035  16   8   LDA #$EA49
07:9038  16   8   STA $20           ; DB=$06 descriptor $EA49 has contact and terrain radii 16 and 24, with inset four.
07:903A  16   8   LDA #$FD00
07:903D  16   8   STA $1C           ; $FD00 is minus three in 8.8 velocity. Vertical integration subtracts it, so the body drops three pixels.
07:903F  16   8   STZ $1A
07:9041  16   8   TDC
07:9042  16   8   STA $1F1F         ; Publish D as a word.
07:9045  16   8   SEP #$20
07:9047   8   8   LDA #$06
07:9049   8   8   STA $02           ; Enter the entrance dispatcher.
07:904B   8   8   LDA #$1E
07:904D   8   8   STA $39           ; Seed the later dialogue wait to 30.
07:904F   8   8   JML $04D1CA       ; Reassert the player lock.
```

### 07:9053

Update the entrance phase then submit and advance

```asm
; Source    M   X   Instruction       Interpretation
07:9053   8   8   LDX $03
07:9055   8   8   JSR ($9060,X)     ; Use +$03 as the byte offset.
07:9058   8   8   JSL $02D636       ; Request drawing after the selected phase returns.
07:905C   8   8   JML $04B94A       ; Advance the script even when the phase already advanced it.
```

### 07:906C

Select the falling script

```asm
; Source    M   X   Instruction       Interpretation
07:906C   8   8   LDA #$02
07:906E   8   8   STA $03           ; Set offset two for the next update.
07:9070   8   8   LDA #$04
07:9072   8   8   JSL $04B967       ; Initialize selector four.
07:9076   8   8   RTS
```

### 07:9077

Fall until the floor probe qualifies

```asm
; Source    M   X   Instruction       Interpretation
07:9077   8   8   JSL $02D812       ; Subtract vertical velocity from position.
07:907B   8   8   REP #$21
07:907D  16   8   LDA $1E60
07:9080  16   8   ADC #$0098
07:9083  16   8   CMP $08
07:9085  16   8   SEP #$20
07:9087   8   8   BPL $07:909D      ; Skip collision when the sign of camera top + 152 minus Y is clear, including equality.
07:9089   8   8   JSL $04C0F7       ; Check terrain only after passing that threshold.
07:908D   8   8   LDA $2B
07:908F   8   8   BIT #$04
07:9091   8   8   BEQ $07:909D      ; Require floor bit 2.
07:9093   8   8   LDA #$04
07:9095   8   8   STA $03           ; Advance to offset four.
07:9097   8   8   LDA #$06
07:9099   8   8   JSL $04B94A       ; The actual target is the countdown advance $B94A, not the initializer $B967. A=$06 does not select a new script here.
07:909D   8   8   RTS
```

### 07:909E

Observe the existing marker

```asm
; Source    M   X   Instruction       Interpretation
07:909E   8   8   LDA $0F
07:90A0   8   8   BPL $07:909D      ; Wait for bit 7 of the animation marker.
07:90A2   8   8   LDA #$06
07:90A4   8   8   STA $03           ; Select the delay phase.
07:90A6   8   8   LDA #$00
07:90A8   8   8   JSL $04B967       ; Initialize selector zero.
07:90AC   8   8   RTS
```

### 07:90AD

Check the wait before decrement

```asm
; Source    M   X   Instruction       Interpretation
07:90AD   8   8   LDA $39
07:90AF   8   8   BEQ $07:90B4      ; A counter seeded to 30 reaches the next logic on visit 31.
07:90B1   8   8   DEC $39           ; A decrement to zero still returns.
07:90B3   8   8   RTS
```

### 07:90B4

Choose first presentation or repeat

```asm
; Source    M   X   Instruction       Interpretation
07:90B4   8   8   LDA $1FB2
07:90B7   8   8   BIT #$04
07:90B9   8   8   BEQ $07:90C4      ; A clear bit 2 requests introductory dialogue.
07:90BB   8   8   LDA #$0A
07:90BD   8   8   STA $03           ; On repeat skip directly to the fill phase.
07:90BF   8   8   LDA #$78
07:90C1   8   8   STA $39           ; Delay its first increment by 120 visits.
07:90C3   8   8   RTS
```

### 07:90C4

Mark the first presentation

```asm
; Source    M   X   Instruction       Interpretation
07:90C4   8   8   LDA #$04
07:90C6   8   8   TSB $1FB2         ; Set bit 2 independently of the remembered stage.
07:90C9   8   8   LDA #$08
07:90CB   8   8   STA $03           ; Move to the dialogue wait.
07:90CD   8   8   LDA #$38
07:90CF   8   8   STA $0008
07:90D2   8   8   JSL $02FCB1       ; Request the introduction through the shared message routine.
07:90D6   8   8   RTS
```

### 07:90D7

Wait for the dialogue flag

```asm
; Source    M   X   Instruction       Interpretation
07:90D7   8   8   LDA $1F3F
07:90DA   8   8   BMI $07:90E4      ; While $1F3F is negative stay here.
07:90DC   8   8   LDA #$0A
07:90DE   8   8   STA $03           ; Move to fill.
07:90E0   8   8   LDA #$02
07:90E2   8   8   STA $39           ; First-time presentation uses a two-visit delay.
07:90E4   8   8   RTS
```

### 07:90E5

Fill on even intervals

```asm
; Source    M   X   Instruction       Interpretation
07:90E5   8   8   DEC $39
07:90E7   8   8   BNE $07:9115      ; Skip on a nonzero remaining delay.
07:90E9   8   8   LDA #$02
07:90EB   8   8   STA $39           ; Reload two.
07:90ED   8   8   LDA $27
07:90EF   8   8   AND #$7F
07:90F1   8   8   CMP #$20
07:90F3   8   8   BEQ $07:9101      ; Check 32 before incrementing. Starting from zero without interruption takes 66 visits to the fill phase for a first presentation or 184 for a repeat, including the last full-bar test.
07:90F5   8   8   INC A
07:90F6   8   8   ORA #$80
07:90F8   8   8   STA $27           ; Store the incremented HP with the high bit set.
07:90FA   8   8   LDA #$15
07:90FC   8   8   JSL $01802B       ; Queue the increment command.
07:9100   8   8   RTS
```

### 07:9101

Enter combat after the full-bar check

```asm
; Source    M   X   Instruction       Interpretation
07:9101   8   8   LDA #$02
07:9103   8   8   STA $01           ; Switch to mode two. The first combat update is on the next dispatch.
07:9105   8   8   STZ $02           ; Clear the action and phase.
07:9107   8   8   STZ $03
07:9109   8   8   STZ $3D           ; Clear the release latch.
07:910B   8   8   JSL $04D1EF       ; Release normal player action when the player state permits.
07:910F   8   8   LDA #$1A
07:9111   8   8   JSL $0084BC       ; Invoke the shared transition command.
07:9115   8   8   RTS
```

### 07:9116

Run action, submission, weapons and contact in order

```asm
; Source    M   X   Instruction       Interpretation
07:9116   8   8   JSL $04D8D5       ; If player HP masked by $7F is zero the guard writes one to +$30.
07:911A   8   8   JSL $02DF64       ; The common flash service restores +$28 from $1F57 when +$37 counts down to zero.
07:911E   8   8   LDX $02
07:9120   8   8   JSR ($91AF,X)     ; Choose throw or airborne action.
07:9123   8   8   JSL $02D636       ; Refresh submission before checking damage.
07:9127   8   8   JSL $04CB74       ; Read the weapon result through the shared scan.
07:912B   8   8   BMI $07:914D      ; Negative means defeat.
07:912D   8   8   BNE $07:9139      ; A positive result skips player contact and enters hit recovery.
07:912F   8   8   LDA $27
07:9131   8   8   BEQ $07:914D      ; On zero result, empty HP still defeats the actor.
07:9133   8   8   JSL $04CB31       ; Only the zero-result surviving path checks player contact.
07:9137   8   8   BRA $07:9174      ; Join state publication.
```

### 07:9139

Enter hit recovery

```asm
; Source    M   X   Instruction       Interpretation
07:9139   8   8   LDA #$21
07:913B   8   8   JSL $018000       ; Dispatch the hit command.
07:913F   8   8   LDA #$3C
07:9141   8   8   STA $37           ; Hold the alternate receiver for 60 countdown visits.
07:9143   8   8   LDA #$01
07:9145   8   8   STA $28           ; Set receiver one.
07:9147   8   8   LDA #$0E
07:9149   8   8   TRB $11           ; Clear display bits 1 through 3.
07:914B   8   8   BRA $07:9174      ; Skip contact.
```

### 07:914D

Choose outcome and freeze movement

```asm
; Source    M   X   Instruction       Interpretation
07:914D   8   8   JSR $9187         ; Classify the last damage column.
07:9150   8   8   LDA #$04
07:9152   8   8   STA $01           ; Set mode four.
07:9154   8   8   STZ $02           ; Clear action, phase and outcome step.
07:9156   8   8   STZ $03
07:9158   8   8   STZ $3A
07:915A   8   8   STZ $34           ; Clear the shared explosion progress byte.
07:915C   8   8   STZ $1A           ; Clear both velocity words. The airborne latch and vertical acceleration remain unchanged here.
07:915E   8   8   STZ $1B
07:9160   8   8   STZ $1C
07:9162   8   8   STZ $1D
07:9164   8   8   LDA $38
07:9166   8   8   TSB $11           ; Restore saved display bits.
07:9168   8   8   JSL $04D1CA       ; Inhibit the player.
07:916C   8   8   LDY #$01
07:916E   8   8   LDA #$F6
07:9170   8   8   JSL $00856D       ; Issue the shared command before falling through.
```

### 07:9174

Publish the body state

```asm
; Source    M   X   Instruction       Interpretation
07:9174   8   8   LDA $01
07:9176   8   8   STA $1F54         ; Publish outer mode for the child handlers.
07:9179   8   8   LDA $02
07:917B   8   8   STA $1F55         ; Publish action.
07:917E   8   8   LDA $03
07:9180   8   8   STA $1F56         ; Publish phase.
07:9183   8   8   JML $04B94A       ; Advance the script after all checks.
```

### 07:9187

Classify the lethal column

```asm
; Source    M   X   Instruction       Interpretation
07:9187   8   8   LDA $1F2F         ; The global column is compared directly.
07:918A   8   8   CMP #$0D
07:918C   8   8   BEQ $07:91AC      ; $0D selects destruction.
07:918E   8   8   CMP #$16
07:9190   8   8   BEQ $07:91AC      ; $16 selects destruction.
07:9192   8   8   CMP #$21
07:9194   8   8   BEQ $07:91AC      ; $21 selects destruction.
07:9196   8   8   CMP #$09
07:9198   8   8   BEQ $07:91AC      ; $09 selects destruction.
07:919A   8   8   CMP #$1B
07:919C   8   8   BEQ $07:91AC      ; $1B selects destruction.
07:919E   8   8   CMP #$0F
07:91A0   8   8   BEQ $07:91AC      ; $0F selects destruction.
07:91A2   8   8   CMP #$12
07:91A4   8   8   BEQ $07:91AC      ; $12 selects destruction.
07:91A6   8   8   LDA #$01
07:91A8   8   8   STA $3D           ; All other columns set +$3D to one for retreat.
07:91AA   8   8   BRA $07:91AE      ; Bypass the destructive clear.
```

### 07:91AC

Mark destruction

```asm
; Source    M   X   Instruction       Interpretation
07:91AC   8   8   STZ $3D           ; Zero chooses the first exit table.
07:91AE   8   8   RTS
```

### 07:91B3

Dispatch the throwing family

```asm
; Source    M   X   Instruction       Interpretation
07:91B3   8   8   LDX $03
07:91B5   8   8   JMP ($91B8,X)     ; Offset +$03 selects four word entries.
```

### 07:91C0

Start the throw family

```asm
; Source    M   X   Instruction       Interpretation
07:91C0   8   8   JSL $02E13F       ; The signed integer player-minus-body X difference sets facing right at equality.
07:91C4   8   8   LDA #$02
07:91C6   8   8   STA $03           ; Enter the release check and fall through on this same visit.
07:91C8   8   8   STZ $3D           ; Clear the fired latch.
07:91CA   8   8   STZ $3A           ; Reset throw count for this family.
07:91CC   8   8   LDA #$02
07:91CE   8   8   JSL $04B967       ; Initialize selector two.
```

### 07:91D2

Consume the release marker

```asm
; Source    M   X   Instruction       Interpretation
07:91D2   8   8   LDA $3D
07:91D4   8   8   BNE $07:91E5      ; An already consumed release waits for the terminal flag.
07:91D6   8   8   LDA $0F
07:91D8   8   8   BIT #$40
07:91DA   8   8   BEQ $07:91F5      ; Before release, require marker bit 6.
07:91DC   8   8   JSR $941E         ; Attempt a child allocation.
07:91DF   8   8   INC $3D           ; Mark the release even if the pool was full.
07:91E1   8   8   INC $3A           ; Count the attempt, independent of successful allocation.
07:91E3   8   8   BRA $07:91F5      ; Return without testing the end marker again.
```

### 07:91E5

Wait for throw completion

```asm
; Source    M   X   Instruction       Interpretation
07:91E5   8   8   LDA $0F
07:91E7   8   8   BPL $07:91F5      ; Only a negative marker starts recovery.
07:91E9   8   8   LDA #$04
07:91EB   8   8   STA $03           ; Set phase four.
07:91ED   8   8   STZ $3D           ; Clear the fired latch.
07:91EF   8   8   LDA #$03
07:91F1   8   8   JSL $04B967       ; Initialize selector three.
07:91F5   8   8   RTS
```

### 07:91F6

Choose a second throw at low health

```asm
; Source    M   X   Instruction       Interpretation
07:91F6   8   8   LDA $0F
07:91F8   8   8   BPL $07:9214      ; Await marker bit 7.
07:91FA   8   8   LDA $27
07:91FC   8   8   CMP #$10
07:91FE   8   8   BPL $07:9215      ; BPL uses the subtraction sign. For ordinary unflagged HP, 16 or more goes to the jump counter.
07:9200   8   8   LDA $3A
07:9202   8   8   CMP #$02
07:9204   8   8   BEQ $07:9215      ; At two throws, jump even with low HP.
07:9206   8   8   LDA #$28
07:9208   8   8   STA $39           ; Otherwise wait 40 visits.
07:920A   8   8   LDA #$06
07:920C   8   8   STA $03           ; Set repeat phase six.
07:920E   8   8   LDA #$00
07:9210   8   8   JSL $04B967       ; Use selector zero while waiting.
07:9214   8   8   RTS
```

### 07:9215

Choose three through six leaps

```asm
; Source    M   X   Instruction       Interpretation
07:9215   8   8   JSL $04BE35       ; Consume one RNG value.
07:9219   8   8   AND #$03
07:921B   8   8   CLC
07:921C   8   8   ADC #$03
07:921E   8   8   STA $3A           ; Store three plus its low two bits.
07:9220   8   8   JMP $93FD         ; Reuse the common leap setup.
```

### 07:9223

Restart the throw without clearing the count

```asm
; Source    M   X   Instruction       Interpretation
07:9223   8   8   DEC $39
07:9225   8   8   BNE $07:9231      ; Wait for zero after decrement.
07:9227   8   8   LDA #$02
07:9229   8   8   STA $03           ; Reenter phase two.
07:922B   8   8   LDA #$02
07:922D   8   8   JSL $04B967       ; Restart script two. The release test runs on a later visit.
07:9231   8   8   RTS
```

### 07:9232

Dispatch the five airborne phases

```asm
; Source    M   X   Instruction       Interpretation
07:9232   8   8   LDX $03
07:9234   8   8   JMP ($9237,X)     ; Jump using the current phase offset.
```

### 07:9241

Integrate the leap and test support first

```asm
; Source    M   X   Instruction       Interpretation
07:9241   8   8   JSL $02D6F8       ; Apply acceleration before moving.
07:9245   8   8   JSL $04C0F7       ; Resolve the body against the map.
07:9249   8   8   LDA $2B
07:924B   8   8   BIT #$04
07:924D   8   8   BEQ $07:925C      ; When unsupported, continue to the downward dash test.
07:924F   8   8   LDA #$08
07:9251   8   8   STA $03           ; Choose the landing wait.
07:9253   8   8   STZ $2F           ; Clear airborne state.
07:9255   8   8   LDA #$06
07:9257   8   8   JSL $04B967       ; Unlike the introduction, this initializes script six.
07:925B   8   8   RTS
```

### 07:925C

Check vertical proximity only on descent

```asm
; Source    M   X   Instruction       Interpretation
07:925C   8   8   LDA $3D
07:925E   8   8   BNE $07:926C      ; Skip a second change of the falling selector.
07:9260   8   8   LDA $0F
07:9262   8   8   BPL $07:926C      ; Require the old marker's sign bit to change script.
07:9264   8   8   INC $3D           ; Latch this change once per leap.
07:9266   8   8   LDA #$04
07:9268   8   8   JSL $04B967       ; Initialize script four.
07:926C   8   8   LDA $1D
07:926E   8   8   BPL $07:9282      ; Dash eligibility requires negative internal vertical speed, which is downward.
07:9270   8   8   LDY #$18
07:9272   8   8   JSL $02DAB8       ; With Y=$18 the unsigned test is player Y minus body Y plus 24 below 48.
07:9276   8   8   BCS $07:9282      ; Carry set rejects. The accepted interval is -24 through +23 pixels.
07:9278   8   8   LDA #$02
07:927A   8   8   STA $03           ; Select windup phase two.
07:927C   8   8   LDA #$01
07:927E   8   8   JSL $04B967       ; Initialize script one without integrating another step.
07:9282   8   8   RTS
```

### 07:9283

Choose dash direction on the terminal marker

```asm
; Source    M   X   Instruction       Interpretation
07:9283   8   8   LDA $0F
07:9285   8   8   BPL $07:92AE      ; Hold during the windup.
07:9287   8   8   JSL $02E13F       ; Face the player again.
07:928B   8   8   LDA #$04
07:928D   8   8   STA $03           ; Select phase four.
07:928F   8   8   LDA $11
07:9291   8   8   BIT #$40
07:9293   8   8   REP #$20
07:9295  16   8   BEQ $07:929C      ; REP changes width but preserves the bit-test Z. A clear facing bit selects left.
07:9297  16   8   LDA #$0004
07:929A  16   8   BRA $07:929F      ; Use high velocity byte four.
```

### 07:929C

Install dash speed and emit its child

```asm
; Source    M   X   Instruction       Interpretation
07:929C  16   8   LDA #$00FC        ; Left uses high byte $FC.
07:929F  16   8   STA $1B           ; The word at +$1B overlaps +$1C. It leaves horizontal fraction byte +$1A untouched.
07:92A1  16   8   STZ $1C           ; Clear the entire vertical speed word.
07:92A3  16   8   SEP #$20
07:92A5   8   8   JSR $943C         ; Attempt the flame regardless of pool availability.
07:92A8   8   8   LDA #$05
07:92AA   8   8   JSL $04B967       ; Initialize selector five.
07:92AE   8   8   RTS
```

### 07:92AF

Dash horizontally until a side hit

```asm
; Source    M   X   Instruction       Interpretation
07:92AF   8   8   JSL $02D7F3       ; Integrate X only.
07:92B3   8   8   JSL $04C0F7       ; Refresh terrain flags.
07:92B7   8   8   LDA $2B
07:92B9   8   8   BIT #$03
07:92BB   8   8   BEQ $07:92CF      ; Neither low bit set keeps the dash running.
07:92BD   8   8   STZ $1A           ; Stop both bytes of horizontal speed.
07:92BF   8   8   STZ $1B
07:92C1   8   8   LDA #$40
07:92C3   8   8   STA $1E           ; Restore downward acceleration of $40 subpixels per visit.
07:92C5   8   8   LDA #$06
07:92C7   8   8   STA $03           ; Select fall phase six.
07:92C9   8   8   LDA #$04
07:92CB   8   8   JSL $04B967       ; Enter the falling script.
07:92CF   8   8   RTS
```

### 07:92D0

Resolve falling during combat or defeat

```asm
; Source    M   X   Instruction       Interpretation
07:92D0   8   8   JSL $02D6F8       ; Integrate using current velocity and acceleration.
07:92D4   8   8   JSL $04C0F7       ; Probe for ground.
07:92D8   8   8   LDA $2B
07:92DA   8   8   BIT #$04
07:92DC   8   8   BEQ $07:92EA      ; No floor keeps the existing airborne latch.
07:92DE   8   8   LDA #$08
07:92E0   8   8   STA $03           ; Set landing phase eight.
07:92E2   8   8   STZ $2F           ; Permit grounded defeat logic on the next visit.
07:92E4   8   8   LDA #$06
07:92E6   8   8   JSL $04B967       ; Select script six.
07:92EA   8   8   RTS
```

### 07:92EB

Count completed leaps

```asm
; Source    M   X   Instruction       Interpretation
07:92EB   8   8   LDA $0F
07:92ED   8   8   BPL $07:92FE      ; Wait for the landing marker.
07:92EF   8   8   DEC $3A
07:92F1   8   8   BEQ $07:92F6      ; Zero ends the family.
07:92F3   8   8   JMP $93FD         ; Otherwise start the next leap now.
```

### 07:92F6

Alternate projectile family after the last landing

```asm
; Source    M   X   Instruction       Interpretation
07:92F6   8   8   STZ $02           ; Reset action and phase to zero.
07:92F8   8   8   STZ $03
07:92FA   8   8   STZ $3D           ; Clear the auxiliary latch.
07:92FC   8   8   INC $3B           ; Increment cycle byte. The next throw checks its low bit.
07:92FE   8   8   RTS
```

### 07:92FF

Select the retreat table

```asm
; Source    M   X   Instruction       Interpretation
07:92FF   8   8   LDA $3D
07:9301   8   8   BEQ $07:9308      ; Zero chooses destruction.
07:9303   8   8   LDX $3A
07:9305   8   8   JMP ($9319,X)     ; Otherwise +$3A indexes the retreat words.
```

### 07:9308

Select the destruction table

```asm
; Source    M   X   Instruction       Interpretation
07:9308   8   8   LDX $3A
07:930A   8   8   JMP ($930D,X)     ; Index the six words at $930D.
```

### 07:9325

Resolve airborne defeat first

```asm
; Source    M   X   Instruction       Interpretation
07:9325   8   8   LDA $2F
07:9327   8   8   BEQ $07:9334      ; A grounded body can start its exit.
07:9329   8   8   JSR $92D0         ; Otherwise reuse the falling handler until it clears +$2F.
07:932C   8   8   JSL $02D636       ; Submit after motion.
07:9330   8   8   JML $04B94A       ; Advance before testing grounded exit on a later dispatch.
```

### 07:9334

Restore idle and clear the published owner

```asm
; Source    M   X   Instruction       Interpretation
07:9334   8   8   LDA #$00
07:9336   8   8   JSL $04B967       ; Initialize selector zero.
07:933A   8   8   STZ $1F1F         ; Clear both bytes of the body address.
07:933D   8   8   STZ $1F20
07:9340   8   8   LDA #$40
07:9342   8   8   TRB $0A41         ; Clear the player-facing bit.
07:9345   8   8   JSL $02E13F       ; Face the player.
07:9349   8   8   LDA $11
07:934B   8   8   AND #$40
07:934D   8   8   EOR #$40
07:934F   8   8   ORA $0A41
07:9352   8   8   STA $0A41         ; Write the opposite bit to $0A41.
07:9355   8   8   LDA #$1E
07:9357   8   8   STA $39           ; Load 30.
07:9359   8   8   LDA #$02
07:935B   8   8   STA $3A           ; Select outcome phase two.
07:935D   8   8   STZ $03           ; Clear +$03 and fall through to the first decrement on both outcomes.
```

### 07:935F

Count down and request the destruction message

```asm
; Source    M   X   Instruction       Interpretation
07:935F   8   8   DEC $39
07:9361   8   8   BNE $07:93A4      ; Nonzero keeps drawing. The first decrement is shared with retreat.
07:9363   8   8   LDA #$04
07:9365   8   8   STA $3A           ; Advance to step four.
07:9367   8   8   LDA #$3A
07:9369   8   8   STA $0008
07:936C   8   8   JSL $02FCB1       ; Request the destructive outcome message.
07:9370   8   8   BRA $07:93A4      ; Return through submission.
```

### 07:9372

Count down the retreat message separately

```asm
; Source    M   X   Instruction       Interpretation
07:9372   8   8   DEC $39
07:9374   8   8   BNE $07:93A4      ; Submit while waiting.
07:9376   8   8   LDA #$04
07:9378   8   8   STA $3A           ; Advance to step four.
07:937A   8   8   LDA #$39
07:937C   8   8   STA $0008
07:937F   8   8   JSL $02FCB1       ; Use the alternate message request.
07:9383   8   8   BRA $07:93A4      ; Rejoin submission.
```

### 07:9385

Wait for the outcome message to close

```asm
; Source    M   X   Instruction       Interpretation
07:9385   8   8   LDA $1F3F
07:9388   8   8   BMI $07:93A4      ; A negative message status holds the actor.
07:938A   8   8   LDA #$06
07:938C   8   8   STA $3A           ; Advance to step six.
07:938E   8   8   BRA $07:93A4      ; Submit before committing the result on the next pass.
```

### 07:9390

Commit destruction and select the shared explosion

```asm
; Source    M   X   Instruction       Interpretation
07:9390   8   8   STZ $00CB         ; Clear the three fixed-color shadows.
07:9393   8   8   STZ $00CC
07:9396   8   8   STZ $00CD
07:9399   8   8   LDA #$03
07:939B   8   8   TSB $1FD8         ; Set both low result bits in $1FD8.
07:939E   8   8   LDA #$08
07:93A0   8   8   STA $3A           ; Set step eight.
07:93A2   8   8   STA $0B           ; Also write eight to +$0B.
07:93A4   8   8   JML $02D636       ; Shared body submission for the exit states.
```

### 07:93A8

Guard the explosion by the remaining delay

```asm
; Source    M   X   Instruction       Interpretation
07:93A8   8   8   LDA $39
07:93AA   8   8   BEQ $07:93B0      ; Zero permits the shared effect.
07:93AC   8   8   DEC $39           ; Otherwise decrement.
07:93AE   8   8   BRA $07:93A4      ; Rejoin drawing.
```

### 07:93B0

Run the common explosion service

```asm
; Source    M   X   Instruction       Interpretation
07:93B0   8   8   JSL $3FE1C9       ; Call the effect state machine.
07:93B4   8   8   LDA $34
07:93B6   8   8   BMI $07:93B9      ; Completion requires bit 7 of +$34.
07:93B8   8   8   RTL
```

### 07:93B9

Install the destruction exit timer

```asm
; Source    M   X   Instruction       Interpretation
07:93B9   8   8   LDA #$0A
07:93BB   8   8   STA $3A           ; Select the final step.
07:93BD   8   8   LDA #$1E
07:93BF   8   8   STA $39           ; Load 30 only on this path.
07:93C1   8   8   RTL
```

### 07:93C2

Count down and release the room

```asm
; Source    M   X   Instruction       Interpretation
07:93C2   8   8   DEC $39
07:93C4   8   8   BNE $07:93C1      ; Nonzero waits. Retreat inherits its last step size here.
07:93C6   8   8   REP #$10
07:93C8   8  16   LDX #$00A0
07:93CB   8  16   LDY #$001C
07:93CE   8  16   JSL $01804A       ; Call the shared service with word indices.
07:93D2   8  16   SEP #$10
07:93D4   8   8   LDA #$81
07:93D6   8   8   TRB $1F5F         ; Clear bits 7 and 0 of the encounter flags.
07:93D9   8   8   STZ $1F2C         ; Reset $1F2C.
07:93DC   8   8   LDX $1FAE
07:93DF   8   8   LDA $890B,X
07:93E2   8   8   JSL $0084BC       ; Dispatch the stage restoration command.
07:93E6   8   8   JSL $04D1EF       ; Release player control through the shared guard.
07:93EA   8   8   SEP #$10
07:93EC   8   8   JML $02D928       ; Clear the body without rearming its source.
```

### 07:93F0

Commit retreat

```asm
; Source    M   X   Instruction       Interpretation
07:93F0   8   8   LDA #$01
07:93F2   8   8   TSB $1FD8         ; Set only bit 0 of the encounter result.
07:93F5   8   8   JML $05A9B2       ; Enter the shared retreat initializer.
```

### 07:93F9

Continue retreat

```asm
; Source    M   X   Instruction       Interpretation
07:93F9   8   8   JML $05A9CB       ; Tail-call the oscillating retreat motion.
```

### 07:93FD

Initialize one leap

```asm
; Source    M   X   Instruction       Interpretation
07:93FD   8   8   JSL $02E13F       ; Refresh facing.
07:9401   8   8   LDA #$02
07:9403   8   8   STA $02           ; Select airborne family two and phase zero.
07:9405   8   8   STZ $03
07:9407   8   8   LDA #$01
07:9409   8   8   STA $2F           ; Mark the body airborne.
07:940B   8   8   LDA #$07
07:940D   8   8   STA $1D
07:940F   8   8   STZ $1C           ; Set vertical speed to $0700, positive upward.
07:9411   8   8   LDA #$40
07:9413   8   8   STA $1E           ; Downward acceleration is 64 subpixels per update.
07:9415   8   8   STZ $3D           ; Reset the one-shot falling selector guard.
07:9417   8   8   LDA #$07
07:9419   8   8   JSL $04B967       ; Initialize selector seven.
07:941D   8   8   RTS
```

### 07:941E

Try to reserve the thrown child

```asm
; Source    M   X   Instruction       Interpretation
07:941E   8   8   REP #$20
07:9420  16   8   JSL $02D8DE       ; $02:D8DE scans for a zero word at $1318 through $14D8, stride $40. It returns M8 X16 and sets Z only on success.
```

### 07:9424

Choose the throw by cycle parity

```asm
; Source    M   X   Instruction       Interpretation
07:9424   8  16   BNE $07:9439      ; A full pool jumps to width restoration.
07:9426   8  16   JSR $944E         ; Initialize the reserved slot.
07:9429   8  16   LDA $3B
07:942B   8  16   BIT #$01
07:942D   8  16   BNE $07:9434      ; Odd cycle selects fireball.
07:942F   8  16   STZ $0037,X       ; Even cycle selects ring.
07:9432   8  16   BRA $07:9439      ; Return through the common width reset.
```

### 07:9434

Odd throw and common return

```asm
; Source    M   X   Instruction       Interpretation
07:9434   8  16   LDA #$04
07:9436   8  16   STA $0037,X       ; Use byte offset four.
07:9439   8  16   SEP #$10          ; Restore both indices to byte width.
07:943B   8   8   RTS
```

### 07:943C

Request the dash flame

```asm
; Source    M   X   Instruction       Interpretation
07:943C   8   8   REP #$10
07:943E   8  16   JSL $02D8DE       ; Both allocation outcomes return M8 X16.
07:9442   8  16   BNE $07:9439      ; Failure exits without a retry.
07:9444   8  16   JSR $944E         ; Reuse projectile setup.
07:9447   8  16   LDA #$02
07:9449   8  16   STA $0037,X       ; Use byte offset two.
07:944C   8  16   BRA $07:9439      ; Return through the same SEP.
```

### 07:944E

Link the projectile to Bit

```asm
; Source    M   X   Instruction       Interpretation
07:944E   8  16   REP #$10
07:9450   8  16   INC $0000,X       ; Activate the previously free record.
07:9453   8  16   LDA #$2A
07:9455   8  16   STA $000A,X       ; Choose ID $2A in the projectile pool.
07:9458   8  16   LDA #$02
07:945A   8  16   STA $0028,X       ; Override the allocator's receiver three with two.
07:945D   8  16   LDA $16
07:945F   8  16   STA $0016,X       ; Copy the assembly index.
07:9462   8  16   LDA $38
07:9464   8  16   ORA $11
07:9466   8  16   INC A
07:9467   8  16   INC A
07:9468   8  16   STA $0011,X       ; Store the OR of saved and live flags plus two.
07:946B   8  16   REP #$20
07:946D  16  16   TDC
07:946E  16  16   STA $0038,X       ; Store the body direct page as the child's little-endian owner pointer.
07:9471  16  16   SEP #$20          ; Leave M8 X16.
07:9473   8  16   RTS
```

### 80:DCB3

Index the projectile directory

```asm
; Source    M   X   Instruction       Interpretation
80:DCB3  16   8   SEP #$20          ; Normal entry follows the word-sized position copies at $DCA9.
80:DCB5   8   8   LDA #$80
80:DCB7   8   8   TRB $0E           ; Clear the previous submission high bit.
80:DCB9   8   8   LDA $0A
80:DCBB   8   8   ASL A             ; Double the child ID.
80:DCBC   8   8   TAX
80:DCBD   8   8   JMP ($F8D8,X)     ; Use offset $54 in the bank-local $F8D8 table, separate from the body directory.
```

### 80:FA0B

Child veneer

```asm
; Source    M   X   Instruction       Interpretation
80:FA0B   8   8   JSL $39AA84       ; Enter the common projectile handler.
80:FA0F   8   8   RTS
```

### 39:AA84

Choose the projectile family

```asm
; Source    M   X   Instruction       Interpretation
39:AA84   8   8   LDX $37
39:AA86   8   8   JMP ($AA89,X)     ; Three words indexed by unscaled child +$37.
```

### 39:AA8F

Ring states

```asm
; Source    M   X   Instruction       Interpretation
39:AA8F   8   8   LDX $01
39:AA91   8   8   JMP ($AA94,X)     ; The first word initializes the ring.
```

### 39:AAA0

Place the ring relative to its owner

```asm
; Source    M   X   Instruction       Interpretation
39:AAA0   8   8   LDA #$02
39:AAA2   8   8   STA $01           ; Enter state two.
39:AAA4   8   8   LDA #$04
39:AAA6   8   8   STA $12
39:AAA8   8   8   STZ $18
39:AAAA   8   8   STZ $26           ; Clear contact damage.
39:AAAC   8   8   LDA #$10
39:AAAE   8   8   STA $27           ; Set HP to 16.
39:AAB0   8   8   REP #$30
39:AAB2  16  16   LDX $38           ; Read the body address.
39:AAB4  16  16   LDA $0008,X
39:AAB7  16  16   SEC
39:AAB8  16  16   SBC #$0018
39:AABB  16  16   STA $08           ; Integer Y starts 24 pixels above the body.
39:AABD  16  16   LDA $11
39:AABF  16  16   BIT #$0040
39:AAC2  16  16   BEQ $39:AACC      ; Facing bit 6 selects the sign.
39:AAC4  16  16   LDY #$0002
39:AAC7  16  16   LDA #$0200
39:AACA  16  16   BRA $39:AAD2      ; Right starts at two pixels per update.
```

### 39:AACC

Set ring velocity and contact descriptor

```asm
; Source    M   X   Instruction       Interpretation
39:AACC  16  16   LDY #$0000
39:AACF  16  16   LDA #$FE00
39:AAD2  16  16   STA $1A           ; Store horizontal speed.
39:AAD4  16  16   LDA $0005,X
39:AAD7  16  16   CLC
39:AAD8  16  16   ADC $F0DB,Y
39:AADB  16  16   STA $05           ; Add the facing-indexed displacement to owner X. Both $06:F0DB words are zero.
39:AADD  16  16   LDA #$F0C9
39:AAE0  16  16   STA $20           ; Set the descriptor pointer.
39:AAE2  16  16   LDA #$FE00
39:AAE5  16  16   STA $1C           ; $FE00 gives two pixels downward.
39:AAE7  16  16   SEP #$30
39:AAE9   8   8   LDA #$0B
39:AAEB   8   8   JML $04B967       ; Initialize selector eleven.
```

### 39:AC7A

Dash flame states

```asm
; Source    M   X   Instruction       Interpretation
39:AC7A   8   8   LDX $01
39:AC7C   8   8   JMP ($AC7F,X)     ; State zero initializes the flame.
```

### 39:AC8B

Set up the flame

```asm
; Source    M   X   Instruction       Interpretation
39:AC8B   8   8   LDA #$02
39:AC8D   8   8   STA $01
39:AC8F   8   8   LDA #$04
39:AC91   8   8   STA $12
39:AC93   8   8   LDA #$03
39:AC95   8   8   STA $26           ; Contact and HP both become three.
39:AC97   8   8   STA $27
39:AC99   8   8   LDA #$0D
39:AC9B   8   8   STA $28           ; Override the receiver with $0D.
39:AC9D   8   8   STZ $18
39:AC9F   8   8   REP #$20
39:ACA1  16   8   LDA #$F0D3
39:ACA4  16   8   STA $20           ; Set descriptor $F0D3.
39:ACA6  16   8   SEP #$20
39:ACA8   8   8   LDA #$0D
39:ACAA   8   8   JML $04B967       ; Initialize selector thirteen.
```

### 39:ACAE

Observe the published body mode

```asm
; Source    M   X   Instruction       Interpretation
39:ACAE   8   8   LDA $1F54
39:ACB1   8   8   CMP #$04
39:ACB3   8   8   BNE $39:ACB8      ; Other modes continue to the movement dispatcher.
39:ACB5   8   8   STA $01           ; Body mode four schedules the child exit.
39:ACB7   8   8   RTL
```

### 39:ACE0

Fireball states

```asm
; Source    M   X   Instruction       Interpretation
39:ACE0   8   8   LDX $01
39:ACE2   8   8   JMP ($ACE5,X)     ; The offset-zero word initializes the fireball.
```

### 39:ACF1

Place the fireball

```asm
; Source    M   X   Instruction       Interpretation
39:ACF1   8   8   LDA #$02
39:ACF3   8   8   STA $01
39:ACF5   8   8   LDA #$04
39:ACF7   8   8   STA $12
39:ACF9   8   8   LDA #$04
39:ACFB   8   8   STA $26           ; Contact and HP both become four.
39:ACFD   8   8   STA $27
39:ACFF   8   8   STZ $18
39:AD01   8   8   LDA #$00
39:AD03   8   8   STA $7FCD91       ; Clear the shared flag.
39:AD07   8   8   REP #$30
39:AD09  16  16   LDX $38           ; Read the body address.
39:AD0B  16  16   LDA $0008,X
39:AD0E  16  16   SEC
39:AD0F  16  16   SBC #$0018
39:AD12  16  16   STA $08           ; Start 24 pixels above it.
39:AD14  16  16   LDA $11
39:AD16  16  16   BIT #$0040
39:AD19  16  16   BEQ $39:AD28      ; A clear facing bit selects left.
39:AD1B  16  16   LDY #$0002
39:AD1E  16  16   LDA #$0008
39:AD21  16  16   STA $3C           ; Set direction index eight.
39:AD23  16  16   LDA #$0200
39:AD26  16  16   BRA $39:AD33      ; Join velocity setup.
```

### 39:AD28

Select fireball speed and delay

```asm
; Source    M   X   Instruction       Interpretation
39:AD28  16  16   LDY #$0000
39:AD2B  16  16   LDA #$0018
39:AD2E  16  16   STA $3C           ; Set direction index 24 for left.
39:AD30  16  16   LDA #$FE00
39:AD33  16  16   STA $1A           ; Horizontal velocity is two pixels per update in the selected direction.
39:AD35  16  16   STZ $1C           ; No initial vertical speed.
39:AD37  16  16   LDA $0005,X
39:AD3A  16  16   CLC
39:AD3B  16  16   ADC $F0DB,Y
39:AD3E  16  16   STA $05           ; Start at the owner's integer X with the same zero offsets as the ring.
39:AD40  16  16   LDA #$F0D7
39:AD43  16  16   STA $20           ; Set descriptor $F0D7.
39:AD45  16  16   SEP #$30
39:AD47   8   8   LDA #$14
39:AD49   8   8   STA $3A           ; Seed the 20-visit delay.
39:AD4B   8   8   LDA #$08
39:AD4D   8   8   JML $04B967       ; Initialize selector eight.
```

### 05:A9B2

Set up retreat in the same body record

```asm
; Source    M   X   Instruction       Interpretation
05:A9B2   8   8   REP #$20
05:A9B4  16   8   LDA #$0001
05:A9B7  16   8   STA $3B           ; Reuse +$3B as a word distance initialized to one.
05:A9B9  16   8   LDA $08
05:A9BB  16   8   STA $1C           ; Save current integer Y as the reference height.
05:A9BD  16   8   SEP #$20
05:A9BF   8   8   LDA #$01
05:A9C1   8   8   STA $39           ; Start with step one.
05:A9C3   8   8   LDA #$08
05:A9C5   8   8   STA $3A           ; Select phase eight.
05:A9C7   8   8   JML $02D636       ; Submit and return.
```

### 05:A9CB

Use global clock phase for the lower excursion

```asm
; Source    M   X   Instruction       Interpretation
05:A9CB   8   8   LDA $09CC
05:A9CE   8   8   BIT #$07
05:A9D0   8   8   BNE $05:A9D4      ; Skip doubling unless the low three gameplay-clock bits are zero.
05:A9D2   8   8   ASL $39           ; Double the step modulo 256.
05:A9D4   8   8   LSR A             ; Clock parity enters carry.
05:A9D5   8   8   REP #$20
05:A9D7  16   8   BCC $05:A9EA      ; Even goes above the reference height.
05:A9D9  16   8   LDA $39
05:A9DB  16   8   AND #$00FF
05:A9DE  16   8   CLC
05:A9DF  16   8   ADC $3B
05:A9E1  16   8   STA $3B           ; Odd increases the word distance by the zero-extended step.
05:A9E3  16   8   CLC
05:A9E4  16   8   ADC $1C
05:A9E6  16   8   STA $08           ; Write reference plus distance.
05:A9E8  16   8   BRA $05:AA00      ; Submit without testing escape.
```

### 05:A9EA

Upper excursion and exit test

```asm
; Source    M   X   Instruction       Interpretation
05:A9EA  16   8   LDA $1C
05:A9EC  16   8   SEC
05:A9ED  16   8   SBC $3B
05:A9EF  16   8   STA $08           ; Write reference minus distance.
05:A9F1  16   8   CLC
05:A9F2  16   8   ADC #$0030
05:A9F5  16   8   CMP $1E60
05:A9F8  16   8   BCS $05:AA00      ; Continue if unsigned Y plus 48 is at least camera top.
05:A9FA  16   8   SEP #$20
05:A9FC   8   8   LDA #$0A
05:A9FE   8   8   STA $3A           ; Otherwise select final step ten without replacing +$39.
05:AA00   8   8   SEP #$20          ; Both byte and word paths normalize A before submission.
05:AA02   8   8   JML $02D636       ; Reuse the common window service.
```

### 02:E27B

Check the current stage's weapon byte

```asm
; Source    M   X   Instruction       Interpretation
02:E27B   8   8   LDX $1FAE
02:E27E   8   8   LDA $BC4D,X       ; Under DB=$06, stages one through eight use offsets 3, 13, 11, 1, 5, 7, 15 and 9 respectively.
02:E281   8   8   TAX
02:E282   8   8   LDA $1FBB,X
02:E285   8   8   BEQ $02:E289      ; Zero takes the carry-clear path.
02:E287   8   8   SEC               ; Any nonzero high byte sets carry.
02:E288   8   8   RTL
```

### 02:E289

Permit the stage

```asm
; Source    M   X   Instruction       Interpretation
02:E289   8   8   CLC               ; Clear carry.
02:E28A   8   8   RTL
```

### 02:E0FB

Count the eight weapon words

```asm
; Source    M   X   Instruction       Interpretation
02:E0FB   8   8   LDX #$0E          ; Start at the final word offset 14.
02:E0FD   8   8   LDY #$00
02:E0FF   8   8   LDA $1FBB,X
02:E102   8   8   ORA $1FBC,X
02:E105   8   8   BEQ $02:E108      ; Only a pair of zero bytes is absent.
02:E107   8   8   INY               ; Increment once per nonzero pair.
02:E108   8   8   DEX
02:E109   8   8   DEX
02:E10A   8   8   BPL $02:E0FF      ; Step backwards by two through offset zero.
02:E10C   8   8   TYA               ; Return the count in A.
02:E10D   8   8   RTL
```

## Sources

- `docs/bosses/encounters/X3-Bit.md`
- `docs/levels/native-stage-variants.md`
- `docs/parity/native-code/x3/x3-proximity.md`
- `docs/parity/native-code/x3/x3-stage-route.md`
- `XSharp.Bosses.X3/Controllers/BitControl.cs`
- `XSharp.Bosses.X3/BitOfficer.cs`
- `XSharp.Bosses.X3/PoliceOfficer.cs`
- `XSharp.Bosses.X3/BitProjectile.cs`
- `XSharp/Engine/Games/X3PoliceEncounter.cs`

## Open questions

- The stage and outcome rules in X3PoliceEncounter agree for the ordinary inputs reviewed. The ROM ORs the current stage into $1FD9 and checks a separate $1FB2 presentation bit. PoliceOfficer.Enter uses a saved encounter for retry presentation. No history involving a different pending stage was replayed.
- The initial landing at $07:9099 calls $04:B94A after loading six. That service decrements the current animation duration, then $07:905C calls it again. This differs from the selector-six initializer used for combat landings and in BitControl.Drop. The ROM wait checks zero before decrementing, while BitControl.Wait changes phase when its decrement reaches zero. Relative to a matched wait entry at 30, those are visits 31 and 30.
- BitOfficer.UpdateEncounter calls Hurt on overlap before CheckFirstX3Weapon. The native pass branches around player contact on a nonzero weapon result. Also, BitControl uses target.X > X for facing while $02:E13F sets the right-facing bit at equal integer X. These are static ordering and boundary differences. Actual simultaneous hits and tie positions were not traced.
- BitControl.Retreat times flips and doubling from its own timer and transitions directly to Exit above the upper limit. The original samples $09CC and reuses +$39 in the following exit countdown. Room entry, explosion internals, child behavior after the dispatch paths shown, and precise rendered timing remain unverified. No emulator, build or new runtime tests were run.
