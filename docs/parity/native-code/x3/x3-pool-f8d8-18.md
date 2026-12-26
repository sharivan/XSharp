# X3 — Ganseki Carrier projectile $18 and linked attachment

USA X3 SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. The $F8D8 projectile pool has no placement family. Seven type-three $35 carrier placements use parameters four (stage $00), one ($07) or two ($0D). The carrier requests two variants of $18. Variant zero submits before its 60-count predecrement and moves at most 59 times, three pixels per step, before separate retirement. Terrain precedes player contact. Only surviving motion on a tick divisible by eight can emit effect $10. Impact instead uses effect two. Variant one follows the carrier through reciprocal pointers, switches scripts on a release signal and skips ordinary impact when its owner clears or enters mode four.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Projectile D = $1318 + $40*n, n = 0..7 | +$00 | 1 | Status. The moving variant starts at one and the attachment sets bit six. Neither starts negative. | `3C:AFAE`, `3C:AFEE`, `08:CA47`, `80:DC83` |
| Projectile D = $1318 + $40*n, n = 0..7 | +$01 | 1 | Mode offset. Zero initializes, two runs, four retires and six through ten route field responses. | `08:C9C9`, `08:C9E3`, `08:CAB4`, `08:CACD` |
| Projectile D = $1318 + $40*n, n = 0..7 | +$02 | 1 | Live offset zero moves, two follows the owner. During retirement zero requests impact. | `08:C9E5`, `08:CA3B`, `08:CA76`, `08:CAB6`, `08:CACF`, `08:CB04` |
| Projectile D = $1318 + $40*n, n = 0..7 | +$03 | 1 | Attachment phase zero waits, two retracts, four holds. | `08:CAD4`, `08:CAF1`, `08:CB00` |
| Projectile D = $1318 + $40*n, n = 0..7 | +$04 | 3 | Fractional X then integer word. The carrier copies only the word. | `3C:AFCC`, `3C:B012`, `3C:B166`, `02:D791`, `02:D7A2` |
| Projectile D = $1318 + $40*n, n = 0..7 | +$07 | 3 | Fractional Y then integer word. Moving shots start 17 pixels above the owner. | `3C:AFD5`, `3C:B017`, `3C:B16B`, `02:D7A7`, `02:D7BE` |
| Projectile D = $1318 + $40*n, n = 0..7 | +$0A | 1 | Local ID $18 in the $F8D8 directory. | `3C:AFB3`, `3C:AFF3`, `80:DCB9` |
| Projectile D = $1318 + $40*n, n = 0..7 | +$0B | 1 | Variant zero moves. One is the linked attachment. | `3C:AFC5`, `3C:B007`, `08:C9F3` |
| Projectile D = $1318 + $40*n, n = 0..7 | +$0E | 1 | Submission status gates contact but does not by itself select retirement on the moving path. | `80:DCB7`, `02:D658`, `02:D65F`, `04:CB3A` |
| Projectile D = $1318 + $40*n, n = 0..7 | +$0F | 1 | Bit seven ends the retracting phase. | `08:CAF4`, `02:D939` |
| Projectile D = $1318 + $40*n, n = 0..7 | +$11 | 1 | Bit six selects velocity sign and the periodic effect shift. | `3C:AFBD`, `3C:B172`, `08:CA15`, `08:CB44` |
| Projectile D = $1318 + $40*n, n = 0..7 | +$12 | 1 | Queue selector four for the shot or eight for the mount. | `08:CA01`, `08:CA37`, `02:D663` |
| Projectile D = $1318 + $40*n, n = 0..7 | +$16 | 1 | Family copied from the owner. | `3C:AFC2`, `3C:B002` |
| Projectile D = $1318 + $40*n, n = 0..7 | +$18 | 1 | Carrier value inherited by both variants. | `3C:AFB8`, `3C:AFF8` |
| Projectile D = $1318 + $40*n, n = 0..7 | +$1A | 2 | Signed horizontal speed with eight fractional bits. | `08:C9EF`, `08:CA25`, `02:D793` |
| Projectile D = $1318 + $40*n, n = 0..7 | +$1C | 2 | Upward speed, initially zero. | `08:C9ED`, `02:D7A9` |
| Projectile D = $1318 + $40*n, n = 0..7 | +$1E | 2 | Acceleration bytes cleared during initialization. | `08:C9E7`, `08:C9E9` |
| Projectile D = $1318 + $40*n, n = 0..7 | +$20 | 2 | Moving-shot descriptor word $D3EB, read in bank $06. | `08:CA2A` |
| Projectile D = $1318 + $40*n, n = 0..7 | +$22 | 4 | Prior integer X and Y snapshots on the ordinary projectile pass. | `80:DCAD`, `80:DCB1` |
| Projectile D = $1318 + $40*n, n = 0..7 | +$26 | 1 | Moving-shot contact damage two. | `08:CA05` |
| Projectile D = $1318 + $40*n, n = 0..7 | +$27 | 1 | Moving-shot HP one. Zero bypasses contact. | `08:CA09`, `04:CB33` |
| Projectile D = $1318 + $40*n, n = 0..7 | +$28 | 1 | Receiver three, seeded by the allocator and both initializers. | `02:D8FC`, `08:CA0F`, `08:CA43` |
| Projectile D = $1318 + $40*n, n = 0..7 | +$2B | 1 | Nonzero terrain result triggers retirement before the contact service. | `08:CA9D` |
| Projectile D = $1318 + $40*n, n = 0..7 | +$2F | 1 | Common setup writes one. | `08:C9DF` |
| Projectile D = $1318 + $40*n, n = 0..7 | +$30 | 1 | Starts at zero for the shot or two for the attachment. Decremented by the delayed field response. | `08:CA0B`, `08:CA3D`, `08:CA54` |
| Projectile D = $1318 + $40*n, n = 0..7 | +$33 | 1 | Negative skips the delay in mode six. | `08:CA50` |
| Projectile D = $1318 + $40*n, n = 0..7 | +$34 | 1 | Mount selector supplied by the carrier. Release adds two. | `3C:B00B`, `08:CA49`, `08:CAE4`, `08:CAE9` |
| Projectile D = $1318 + $40*n, n = 0..7 | +$35 | 1 | Mount release signal from a loaded patrol or dive. | `08:CA3F`, `3C:AD52`, `3C:AECD`, `08:CAE0` |
| Projectile D = $1318 + $40*n, n = 0..7 | +$36 | 1 | Predecremented lifetime. Seed 60 allows at most 59 motion steps. | `08:CA13`, `08:CA91` |
| Projectile D = $1318 + $40*n, n = 0..7 | +$3E | 2 | Owner address read without a generation check. | `3C:B01B`, `08:CABB` |
| Carrier D = $0D18 + $40*n, n = 0..14 | +$0B | 1 | Placement parameter selecting one of five initializers. | `3C:AB73`, `3C:AB7A` |
| Carrier D = $0D18 + $40*n, n = 0..14 | +$02 | 1 | Carrier action offset, independent of projectile subtype. | `3C:ABE5`, `3C:AC82`, `3C:AD65`, `3C:AE63` |
| Carrier D = $0D18 + $40*n, n = 0..14 | +$03 | 1 | Interrupted patrol action or stationary firing phase. | `3C:AD61`, `3C:AD9D`, `3C:ADC2` |
| Carrier D = $0D18 + $40*n, n = 0..14 | +$34 | 1 | Stationary firing countdown, initially one then alternating 30 and 80. | `3C:ABE1`, `3C:ADAB`, `3C:ADD7` |
| Carrier D = $0D18 + $40*n, n = 0..14 | +$37 | 1 | High bit chooses reload interval. Low bit separates the two recoil markers. | `3C:AB71`, `3C:ADB8`, `3C:ADBE`, `3C:ADE2` |
| Carrier D = $0D18 + $40*n, n = 0..14 | +$3C | 2 | Link to the attachment. Allocation failure does not write a replacement. | `3C:B01E`, `3C:B162`, `3C:AD4E`, `3C:AEC9` |
| Effect D = $1818 + $20*n, n = 0..39 | +$0A | 1 | ID $10 for periodic emissions, two for impact. | `08:CB1F`, `04:D6BE`, `80:DB17` |
| Effect D = $1818 + $20*n, n = 0..39 | +$01 | 1 | The periodic effect starts preinitialized. The impact effect uses normal setup. | `08:CB24`, `02:F263`, `01:F31C` |
| Effect D = $1818 + $20*n, n = 0..39 | +$02 | 1 | Periodic action byte $10 indexes the $F2AC table directly. | `08:CB29`, `02:F2A7` |
| Effect D = $1818 + $20*n, n = 0..39 | +$0B | 1 | Impact selector five. | `04:D6CA`, `01:F338` |
| Effect D = $1818 + $20*n, n = 0..39 | +$1C | 2 | Periodic effect upward speed of 80 subpixels. | `08:CB5F`, `02:F367` |
| ROM $06:D3FF | +$00 | 4 | Two signed words, +10 and -11, for leftward and rightward projectile movement. | `08:CB51` |
| Low WRAM | +$09CC | 1 | Low three tick bits gate periodic emissions. | `08:CAA7` |
| Low WRAM | +$1F26 | 1 | Selects the next iteration's ordinary or restricted path. | `80:DC68`, `80:DC96` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F908` | `B1 F9` | `80` | `80:F9B1` | `80:DCBD` | Byte offset $30. Projectile $18 bridge. |
| `08:C9CF` | `DB C9` | `08` | `08:C9DB` | `08:C9CB` | Byte offset $00. Initialize common state. |
| `08:C9D1` | `72 CA` | `08` | `08:CA72` | `08:C9CB` | Byte offset $02. Submit before motion and advance afterward. |
| `08:C9D3` | `04 CB` | `08` | `08:CB04` | `08:C9CB` | Byte offset $04. Retire either variant. |
| `08:C9D5` | `50 CA` | `08` | `08:CA50` | `08:C9CB` | Byte offset $06. Mode six field response. |
| `08:C9D7` | `67 CA` | `08` | `08:CA67` | `08:C9CB` | Byte offset $08. Mode eight resume. |
| `08:C9D9` | `6D CA` | `08` | `08:CA6D` | `08:C9CB` | Byte offset $0A. Mode ten response. |
| `08:C9FB` | `FF C9` | `08` | `08:C9FF` | `08:C9F7` | Byte offset $00. Initialize the moving shot. |
| `08:C9FD` | `35 CA` | `08` | `08:CA35` | `08:C9F7` | Byte offset $02. Initialize the attachment. |
| `08:CA8D` | `91 CA` | `08` | `08:CA91` | `08:CA78` | Byte offset $00. Moving lifetime and ordered collision checks. |
| `08:CA8F` | `B9 CA` | `08` | `08:CAB9` | `08:CA78` | Byte offset $02. Validate the attachment owner. |
| `08:CADA` | `E0 CA` | `08` | `08:CAE0` | `08:CAD6` | Byte offset $00. Wait for carrier release. |
| `08:CADC` | `F4 CA` | `08` | `08:CAF4` | `08:CAD6` | Byte offset $02. Finish retracting. |
| `08:CADE` | `03 CB` | `08` | `08:CB03` | `08:CAD6` | Byte offset $04. Hold the attachment. |
| `80:FA99` | `10 FC` | `80` | `80:FC10` | `80:DD24` | Byte offset $6A. Carrier bridge. |
| `3C:AB49` | `55 AB` | `3C` | `3C:AB55` | `3C:AB45` | Byte offset $00. Decode the placement parameter. |
| `3C:AB4B` | `70 AC` | `3C` | `3C:AC70` | `3C:AB45` | Byte offset $02. Carrier action and mount ordering. |
| `3C:AB4D` | `BF AC` | `3C` | `3C:ACBF` | `3C:AB45` | Byte offset $04. External continuation in program bank $3C. |
| `3C:AB4F` | `40 AC` | `3C` | `3C:AC40` | `3C:AB45` | Byte offset $06. External continuation in program bank $3C. |
| `3C:AB51` | `5E AC` | `3C` | `3C:AC5E` | `3C:AB45` | Byte offset $08. External continuation in program bank $3C. |
| `3C:AB53` | `64 AC` | `3C` | `3C:AC64` | `3C:AB45` | Byte offset $0A. External continuation in program bank $3C. |
| `3C:AB94` | `9E AB` | `3C` | `3C:AB9E` | `3C:AB77` | Byte offset $00. Variant zero loaded patrol. |
| `3C:AB96` | `B9 AB` | `3C` | `3C:ABB9` | `3C:AB77` | Byte offset $02. Variant one loaded patrol. |
| `3C:AB98` | `D2 AB` | `3C` | `3C:ABD2` | `3C:AB77` | Byte offset $04. Variant two stationary gun. |
| `3C:AB9A` | `E8 AB` | `3C` | `3C:ABE8` | `3C:AB77` | Byte offset $06. Empty patrol and variant three. |
| `3C:AB9C` | `F9 AB` | `3C` | `3C:ABF9` | `3C:AB77` | Byte offset $08. Variant four rightward dive setup. |
| `3C:ACAF` | `1A AD` | `3C` | `3C:AD1A` | `3C:AC84` | Byte offset $00. Loaded-flight firing gate. |
| `3C:ACB1` | `6E AD` | `3C` | `3C:AD6E` | `3C:AC84` | Byte offset $02. Empty patrol firing gate. |
| `3C:ACB3` | `9D AD` | `3C` | `3C:AD9D` | `3C:AC84` | Byte offset $04. Stationary gun subphase. |
| `3C:ACB5` | `E5 AD` | `3C` | `3C:ADE5` | `3C:AC84` | Byte offset $06. External continuation in program bank $3C. |
| `3C:ACB7` | `0B AE` | `3C` | `3C:AE0B` | `3C:AC84` | Byte offset $08. External continuation in program bank $3C. |
| `3C:ACB9` | `1D AE` | `3C` | `3C:AE1D` | `3C:AC84` | Byte offset $0A. External continuation in program bank $3C. |
| `3C:ACBB` | `55 AE` | `3C` | `3C:AE55` | `3C:AC84` | Byte offset $0C. Patrol recoil. |
| `3C:ACBD` | `6E AE` | `3C` | `3C:AE6E` | `3C:AC84` | Byte offset $0E. Dive phase dispatch. |
| `3C:ADA7` | `AB AD` | `3C` | `3C:ADAB` | `3C:AD9F` | Byte offset $00. Stationary gun attempt. |
| `3C:ADA9` | `C5 AD` | `3C` | `3C:ADC5` | `3C:AD9F` | Byte offset $02. Reload after two marker tests. |
| `3C:AE74` | `7E AE` | `3C` | `3C:AE7E` | `3C:AE70` | Byte offset $00. Dive request gate. |
| `3C:AE76` | `C0 AE` | `3C` | `3C:AEC0` | `3C:AE70` | Byte offset $02. Dive release. |
| `3C:AE78` | `E5 AE` | `3C` | `3C:AEE5` | `3C:AE70` | Byte offset $04. External continuation in program bank $3C. |
| `3C:AE7A` | `F8 AE` | `3C` | `3C:AEF8` | `3C:AE70` | Byte offset $06. External continuation in program bank $3C. |
| `3C:AE7C` | `0F AF` | `3C` | `3C:AF0F` | `3C:AE70` | Byte offset $08. External continuation in program bank $3C. |
| `80:F547` | `FF F5` | `80` | `80:F5FF` | `80:DB1B` | Byte offset $20. Periodic effect bridge. |
| `80:F52B` | `B9 F5` | `80` | `80:F5B9` | `80:DB1B` | Byte offset $04. Impact effect bridge. |
| `02:F2BC` | `5B F3` | `02` | `02:F35B` | `02:F2A9` | Byte offset $10. Test periodic effect marker. |
| `80:DC66` | `A9 DC` | `80` | `80:DCA9` | `80:DC65` | Save prior coordinates and dispatch. |
| `80:DC8A` | `B3 DC` | `80` | `80:DCB3` | `80:DC89` | Negative records dispatch without the coordinate snapshot. |
| `80:DC93` | `36 D6 02` | encoded | `02:D636` | `80:DC92` | Submit without aging. |
| `80:F9B2` | `C9 C9 08` | encoded | `08:C9C9` | `80:F9B1` | Long call to the bank $08 controller, keeping D at the projectile record. |
| `08:CA31` | `67 B9 04` | encoded | `04:B967` | `08:CA30` | Initialize selector $0E. |
| `08:CA4C` | `67 B9 04` | encoded | `04:B967` | `08:CA4B` | Initialize it once. |
| `08:CA59` | `8A D5 02` | encoded | `02:D58A` | `08:CA58` | Test the extended camera margin. |
| `08:CA63` | `3F DB 02` | encoded | `02:DB3F` | `08:CA62` | Invoke the field response. |
| `08:CA6E` | `F6 DD 02` | encoded | `02:DDF6` | `08:CA6D` | Enter the ordinary shared reaction service. |
| `08:CA73` | `36 D6 02` | encoded | `02:D636` | `08:CA72` | Test and submit the current coordinates before accessing the lifetime. |
| `08:CA7C` | `4A B9 04` | encoded | `04:B94A` | `08:CA7B` | Advance the script even when the live branch has just selected retirement. |
| `08:CA96` | `8E D7 02` | encoded | `02:D78E` | `08:CA95` | Apply X plus velocity and Y minus velocity. |
| `08:CA9A` | `F7 C0 04` | encoded | `04:C0F7` | `08:CA99` | Resolve terrain using the previous integer position. |
| `08:CAA2` | `31 CB 04` | encoded | `04:CB31` | `08:CAA1` | Test contact only when terrain did not end the shot. |
| `08:CAAF` | `11 CB` | `08` | `08:CB11` | `08:CAAE` | Attempt a separate $10 effect. Its failure does not end the shot. |
| `08:CAEC` | `67 B9 04` | encoded | `04:B967` | `08:CAEB` | Initialize the new script. |
| `08:CAFB` | `67 B9 04` | encoded | `04:B967` | `08:CAFA` | Initialize fixed selector $0C. |
| `08:CB09` | `E0 D6 04` | encoded | `04:D6E0` | `08:CB08` | Attempt an impact effect for the moving shot. |
| `08:CB0D` | `33 D9 02` | encoded | `02:D933` | `08:CB0C` | Always release the projectile record. |
| `08:CB15` | `59 D8 02` | encoded | `02:D859` | `08:CB14` | Search for a free $20-byte slot with byte A and word indices. |
| `08:CB6D` | `67 B9 04` | encoded | `04:B967` | `08:CB6C` | Initialize selector zero immediately. |
| `80:FC11` | `43 AB 3C` | encoded | `3C:AB43` | `80:FC10` | Enter the producer in bank $3C. |
| `3C:AB56` | `5C E1 02` | encoded | `02:E15C` | `3C:AB55` | Initialize the type-three actor. |
| `3C:AB64` | `3F E1 02` | encoded | `02:E13F` | `3C:AB63` | Choose facing. |
| `3C:ABA1` | `75 AF` | `3C` | `3C:AF75` | `3C:ABA0` | Request mine $1B with subtype $82. |
| `3C:ABA6` | `27 B0` | `3C` | `3C:B027` | `3C:ABA5` | Attempt exhaust. |
| `3C:ABAB` | `E6 AF` | `3C` | `3C:AFE6` | `3C:ABAA` | Request a mount with selector eight. |
| `3C:ABAE` | `82 B0` | `3C` | `3C:B082` | `3C:ABAD` | Continue without testing the mount result. |
| `3C:ABB3` | `67 B9 04` | encoded | `04:B967` | `3C:ABB2` | Initialize selector zero. |
| `3C:ABBA` | `1B AF` | `3C` | `3C:AF1B` | `3C:ABB9` | Request cargo $33. |
| `3C:ABBF` | `27 B0` | `3C` | `3C:B027` | `3C:ABBE` | Attempt exhaust. |
| `3C:ABC4` | `E6 AF` | `3C` | `3C:AFE6` | `3C:ABC3` | Request a mount with selector nine. |
| `3C:ABC7` | `82 B0` | `3C` | `3C:B082` | `3C:ABC6` | Continue regardless of mount success. |
| `3C:ABCC` | `67 B9 04` | encoded | `04:B967` | `3C:ABCB` | Initialize selector one. |
| `3C:ABD7` | `E6 AF` | `3C` | `3C:AFE6` | `3C:ABD6` | Request a mount with selector twelve. |
| `3C:ABDC` | `67 B9 04` | encoded | `04:B967` | `3C:ABDB` | Set the gun script without testing allocation. |
| `3C:ABE9` | `82 B0` | `3C` | `3C:B082` | `3C:ABE8` | Set half-pixel speed. |
| `3C:ABEC` | `27 B0` | `3C` | `3C:B027` | `3C:ABEB` | Attempt exhaust without a mount request. |
| `3C:ABF1` | `67 B9 04` | encoded | `04:B967` | `3C:ABF0` | Initialize selector four. |
| `3C:AC33` | `97 B0` | `3C` | `3C:B097` | `3C:AC32` | Replace horizontal speed with the half-pixel helper. |
| `3C:AC38` | `67 B9 04` | encoded | `04:B967` | `3C:AC37` | Initialize selector zero. |
| `3C:AC75` | `36 D6 02` | encoded | `02:D636` | `3C:AC74` | Submit the carrier first. |
| `3C:AC8E` | `74 CB 04` | encoded | `04:CB74` | `3C:AC8D` | Scan weapons. |
| `3C:AC9A` | `60 B1` | `3C` | `3C:B160` | `3C:AC99` | Copy the updated carrier position and flags to its mount before body contact. |
| `3C:AC9D` | `31 CB 04` | encoded | `04:CB31` | `3C:AC9C` | Test contact. |
| `3C:AD1B` | `8E D7 02` | encoded | `02:D78E` | `3C:AD1A` | Integrate. |
| `3C:AD1F` | `78 B1` | `3C` | `3C:B178` | `3C:AD1E` | Align cargo. |
| `3C:AD22` | `A3 B1` | `3C` | `3C:B1A3` | `3C:AD21` | Check whether to release. |
| `3C:AD27` | `69 B0` | `3C` | `3C:B069` | `3C:AD26` | Check terrain ahead. |
| `3C:AD2C` | `C1 B0` | `3C` | `3C:B0C1` | `3C:AD2B` | Test patrol range. |
| `3C:AD35` | `DB B0` | `3C` | `3C:B0DB` | `3C:AD34` | Check horizontal player proximity. |
| `3C:AD3A` | `0D B1` | `3C` | `3C:B10D` | `3C:AD39` | Check vertical alignment and direction. |
| `3C:AD40` | `AC B0` | `3C` | `3C:B0AC` | `3C:AD3F` | Reverse direction and skip fire. |
| `3C:AD58` | `36 B1` | `3C` | `3C:B136` | `3C:AD57` | Choose the body release script. |
| `3C:AD68` | `A6 AF` | `3C` | `3C:AFA6` | `3C:AD67` | Attempt a moving $18. |
| `3C:AD6B` | `F6 B0` | `3C` | `3C:B0F6` | `3C:AD6A` | Animate recoil without a success test. |
| `3C:AD6F` | `8E D7 02` | encoded | `02:D78E` | `3C:AD6E` | Integrate. |
| `3C:AD73` | `69 B0` | `3C` | `3C:B069` | `3C:AD72` | Check terrain. |
| `3C:AD78` | `C1 B0` | `3C` | `3C:B0C1` | `3C:AD77` | Check patrol range. |
| `3C:AD7D` | `0D B1` | `3C` | `3C:B10D` | `3C:AD7C` | Test vertical alignment and direction. |
| `3C:AD8B` | `AC B0` | `3C` | `3C:B0AC` | `3C:AD8A` | Reverse direction. |
| `3C:AD97` | `A6 AF` | `3C` | `3C:AFA6` | `3C:AD96` | Attempt a moving $18. |
| `3C:AD9A` | `F6 B0` | `3C` | `3C:B0F6` | `3C:AD99` | Animate recoil regardless of the outcome. |
| `3C:ADA3` | `4A B9 04` | encoded | `04:B94A` | `3C:ADA2` | Advance the body script after the chosen path. |
| `3C:ADB2` | `67 B9 04` | encoded | `04:B967` | `3C:ADB1` | Begin selector seven. |
| `3C:ADB6` | `A6 AF` | `3C` | `3C:AFA6` | `3C:ADB5` | Attempt a moving $18. |
| `3C:ADDF` | `67 B9 04` | encoded | `04:B967` | `3C:ADDE` | Start selector four. |
| `3C:AE56` | `4A B9 04` | encoded | `04:B94A` | `3C:AE55` | Advance the script. |
| `3C:AE69` | `49 B1` | `3C` | `3C:B149` | `3C:AE68` | Choose the appropriate patrol selector. |
| `3C:AE8F` | `75 AF` | `3C` | `3C:AF75` | `3C:AE8E` | Request the mine first. |
| `3C:AE96` | `E6 AF` | `3C` | `3C:AFE6` | `3C:AE95` | Request a mount with selector eight. |
| `3C:AE9B` | `27 B0` | `3C` | `3C:B027` | `3C:AE9A` | Request exhaust last. |
| `3C:AEA2` | `8E D7 02` | encoded | `02:D78E` | `3C:AEA1` | Integrate and update the mine. |
| `3C:AEA6` | `78 B1` | `3C` | `3C:B178` | `3C:AEA5` | Align cargo. |
| `3C:AED3` | `36 B1` | `3C` | `3C:B136` | `3C:AED2` | Initialize the release script. |
| `3C:AFA9` | `DE D8 02` | encoded | `02:D8DE` | `3C:AFA8` | Search the projectile pool. |
| `3C:AFE0` | `2B 80 01` | encoded | `01:802B` | `3C:AFDF` | Send the firing command only after success. |
| `3C:AFE9` | `DE D8 02` | encoded | `02:D8DE` | `3C:AFE8` | Search the same eight-slot pool. |
| `3C:B123` | `08 D3 04` | encoded | `04:D308` | `3C:B122` | Read the relative direction helper. |
| `04:D6E4` | `00 80 01` | encoded | `01:8000` | `04:D6E3` | Issue the control command before testing effect capacity. |
| `04:D6B4` | `59 D8 02` | encoded | `02:D859` | `04:D6B3` | Search the same $1818 pool used for the periodic effect. |
| `80:F600` | `63 F2 02` | encoded | `02:F263` | `80:F5FF` | Enter local ID $10 in bank $02. |
| `02:F360` | `28 D9 02` | encoded | `02:D928` | `02:F35F` | Otherwise release before motion or submission. |
| `02:F364` | `4A B9 04` | encoded | `04:B94A` | `02:F363` | Advance first. |
| `02:F368` | `8E D7 02` | encoded | `02:D78E` | `02:F367` | Integrate the upward speed of 80 subpixels. |
| `02:F36C` | `36 D6 02` | encoded | `02:D636` | `02:F36B` | Submit after motion. A newly terminal marker is tested next visit. |
| `80:F5BA` | `1C F3 01` | encoded | `01:F31C` | `80:F5B9` | Enter local ID two in bank $01. |
| `01:F33B` | `67 B9 04` | encoded | `04:B967` | `01:F33A` | Initialize the script. |
| `01:F33F` | `36 D6 02` | encoded | `02:D636` | `01:F33E` | Submit without advancing on setup. |
| `01:F347` | `4A B9 04` | encoded | `04:B94A` | `01:F346` | Otherwise advance. |
| `01:F34F` | `36 D6 02` | encoded | `02:D636` | `01:F34E` | Submit surviving impact records. |
| `01:F353` | `28 D9 02` | encoded | `02:D928` | `01:F352` | Use the shared effect reset. |
| `04:CB38` | `BF CB` | `04` | `04:CBBF` | `04:CB37` | Return zero on zero HP. |
| `04:CB51` | `5C CC 04` | encoded | `04:CC5C` | `04:CB50` | Test the player record at $09D8. |
| `04:CB57` | `6A CD` | `04` | `04:CD6A` | `04:CB56` | Tail into the player response on overlap. |
| `04:CB67` | `5C CC 04` | encoded | `04:CC5C` | `04:CB66` | Check the alternate target. |
| `04:CB6D` | `8F CE` | `04` | `04:CE8F` | `04:CB6C` | Use the alternate response on overlap. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DC59

Ordinary projectile pass

```asm
; Source    M   X   Instruction       Interpretation
80:DC59   8   8   REP #$20
80:DC5B  16   8   LDA #$1318        ; Begin at $1318.
80:DC5E  16   8   TCD
80:DC5F  16   8   SEP #$30
80:DC61   8   8   LDA $00
80:DC63   8   8   BEQ $80:DC68      ; Skip inactive slots.
80:DC65   8   8   JSR $DCA9         ; Save prior coordinates and dispatch.
80:DC68   8   8   LDA $1F26
80:DC6B   8   8   BNE $80:DC96      ; A change to $1F26 selects the restricted continuation.
80:DC6D   8   8   REP #$21
80:DC6F  16   8   TDC
80:DC70  16   8   ADC #$0040        ; Advance $40 per slot below $1518.
80:DC73  16   8   CMP #$1518
80:DC76  16   8   BCC $80:DC5E
80:DC78  16   8   SEP #$30
80:DC7A   8   8   RTS
```

### 80:DC7B

Restricted projectile pass

```asm
; Source    M   X   Instruction       Interpretation
80:DC7B   8   8   REP #$20
80:DC7D  16   8   LDA #$1318
80:DC80  16   8   TCD
80:DC81  16   8   SEP #$30
80:DC83   8   8   LDA $00
80:DC85   8   8   BEQ $80:DC96      ; Skip inactive records.
80:DC87   8   8   BPL $80:DC8E      ; Positive status bypasses the controller. Fresh $18 children use $01 or $41.
80:DC89   8   8   JSR $DCB3         ; Negative records dispatch without the coordinate snapshot.
80:DC8C   8   8   BRA $80:DC96      ; Skip the fallback.
```

### 80:DC8E

Restricted submission and stride

```asm
; Source    M   X   Instruction       Interpretation
80:DC8E   8   8   LDA $0E
80:DC90   8   8   BPL $80:DC96      ; Positive records require an earlier negative submission byte.
80:DC92   8   8   JSL $02D636       ; Submit without aging.
80:DC96   8   8   LDA $1F26
80:DC99   8   8   BEQ $80:DC68      ; A clear $1F26 rejoins the ordinary continuation.
80:DC9B   8   8   REP #$21
80:DC9D  16   8   TDC
80:DC9E  16   8   ADC #$0040
80:DCA1  16   8   CMP #$1518
80:DCA4  16   8   BCC $80:DC80      ; Otherwise iterate the same eight slots.
80:DCA6  16   8   SEP #$30
80:DCA8   8   8   RTS
```

### 80:DCA9

Snapshot and dispatch

```asm
; Source    M   X   Instruction       Interpretation
80:DCA9   8   8   REP #$20
80:DCAB  16   8   LDA $05
80:DCAD  16   8   STA $22           ; Copy integer X to +$22.
80:DCAF  16   8   LDA $08
80:DCB1  16   8   STA $24           ; Copy Y to +$24.
80:DCB3  16   8   SEP #$20          ; Restricted callers join here with M8 X8. The ordinary pass enters this SEP with M16 X8.
80:DCB5   8   8   LDA #$80
80:DCB7   8   8   TRB $0E           ; Clear the prior submission bit.
80:DCB9   8   8   LDA $0A           ; Double the local ID.
80:DCBB   8   8   ASL A
80:DCBC   8   8   TAX
80:DCBD   8   8   JMP ($F8D8,X)     ; $18 selects the word at $80:F908 in the bank-zero mirror.
```

### 80:F9B1

Projectile $18 bridge

```asm
; Source    M   X   Instruction       Interpretation
80:F9B1   8   8   JSL $08C9C9       ; Long call to the bank $08 controller, keeping D at the projectile record.
80:F9B5   8   8   RTS               ; Return to the slot pass.
```

### 08:C9C9

Dispatch mode

```asm
; Source    M   X   Instruction       Interpretation
08:C9C9   8   8   LDX $01           ; Load the unscaled byte offset.
08:C9CB   8   8   JSR ($C9CF,X)     ; Six bank-$08 words include setup, operation, release and shared reactions.
08:C9CE   8   8   RTL               ; The selected short subroutine returns here for RTL.
```

### 08:C9DB

Initialize common state

```asm
; Source    M   X   Instruction       Interpretation
08:C9DB   8   8   SEP #$20
08:C9DD   8   8   LDA #$01
08:C9DF   8   8   STA $2F           ; Set +$2F to one.
08:C9E1   8   8   LDA #$02
08:C9E3   8   8   STA $01           ; Select live mode two.
08:C9E5   8   8   STZ $02           ; Default to the moving branch.
08:C9E7   8   8   STZ $1E           ; Clear both acceleration bytes.
08:C9E9   8   8   STZ $1F
08:C9EB   8   8   REP #$20
08:C9ED  16   8   STZ $1C           ; Clear both velocity words.
08:C9EF  16   8   STZ $1A
08:C9F1  16   8   SEP #$20
08:C9F3   8   8   LDA $0B           ; Read the actual projectile variant, independent of the carrier placement parameter.
08:C9F5   8   8   ASL A             ; Double zero or one.
08:C9F6   8   8   TAX
08:C9F7   8   8   JSR ($C9FB,X)     ; Call one of two initializers. No submission occurs on this setup visit.
08:C9FA   8   8   RTS
```

### 08:C9FF

Initialize the moving shot

```asm
; Source    M   X   Instruction       Interpretation
08:C9FF   8   8   LDA #$04
08:CA01   8   8   STA $12           ; Choose queue four.
08:CA03   8   8   LDA #$02
08:CA05   8   8   STA $26           ; Contact damage two.
08:CA07   8   8   LDA #$01
08:CA09   8   8   STA $27           ; HP one.
08:CA0B   8   8   STZ $30
08:CA0D   8   8   LDA #$03
08:CA0F   8   8   STA $28           ; Select receiver three.
08:CA11   8   8   LDA #$3C
08:CA13   8   8   STA $36           ; Seed 60 before the first live dispatch.
08:CA15   8   8   LDA $11
08:CA17   8   8   BIT #$40
08:CA19   8   8   REP #$20
08:CA1B  16   8   BEQ $08:CA22      ; A clear flag bit six selects a negative speed.
08:CA1D  16   8   LDA #$0300
08:CA20  16   8   BRA $08:CA25      ; A set bit keeps positive three.
```

### 08:CA22

Install velocity and descriptor

```asm
; Source    M   X   Instruction       Interpretation
08:CA22  16   8   LDA #$FD00
08:CA25  16   8   STA $1A           ; Signed 8.8 speed is $FD00 or $0300.
08:CA27  16   8   LDA #$D3EB
08:CA2A  16   8   STA $20           ; Install the descriptor at $06:D3EB with half extents eight and four.
08:CA2C  16   8   SEP #$20
08:CA2E   8   8   LDA #$0E
08:CA30   8   8   JSL $04B967       ; Initialize selector $0E.
08:CA34   8   8   RTS
```

### 08:CA35

Initialize the attachment

```asm
; Source    M   X   Instruction       Interpretation
08:CA35   8   8   LDA #$08
08:CA37   8   8   STA $12           ; Choose queue eight.
08:CA39   8   8   LDA #$02
08:CA3B   8   8   STA $02           ; Select live offset two.
08:CA3D   8   8   STA $30           ; Also seed +$30 with two.
08:CA3F   8   8   STZ $35           ; Clear any earlier release signal.
08:CA41   8   8   LDA #$03
08:CA43   8   8   STA $28           ; Use receiver three.
08:CA45   8   8   LDA #$40
08:CA47   8   8   TSB $00           ; Set bit six in status without setting bit seven.
08:CA49   8   8   LDA $34           ; Read the parent-supplied selector.
08:CA4B   8   8   JSL $04B967       ; Initialize it once.
08:CA4F   8   8   RTS
```

### 08:CA50

Mode six field response

```asm
; Source    M   X   Instruction       Interpretation
08:CA50   8   8   LDA $33
08:CA52   8   8   BMI $08:CA58      ; Negative +$33 bypasses the countdown.
08:CA54   8   8   DEC $30
08:CA56   8   8   BNE $08:CA72      ; A nonzero decremented timer runs the live path.
08:CA58   8   8   JSL $02D58A       ; Test the extended camera margin.
08:CA5C   8   8   BCS $08:CA62      ; Carry set skips the visibility write.
08:CA5E   8   8   LDA #$01
08:CA60   8   8   STA $0E           ; In range, write one to +$0E.
08:CA62   8   8   JSL $02DB3F       ; Invoke the field response.
08:CA66   8   8   RTS
```

### 08:CA67

Mode eight resume

```asm
; Source    M   X   Instruction       Interpretation
08:CA67   8   8   LDA #$02
08:CA69   8   8   STA $01           ; Restore mode two.
08:CA6B   8   8   BRA $08:CA72      ; Execute live behavior immediately.
```

### 08:CA6D

Mode ten response

```asm
; Source    M   X   Instruction       Interpretation
08:CA6D   8   8   JSL $02DDF6       ; Enter the ordinary shared reaction service.
08:CA71   8   8   RTS
```

### 08:CA72

Submit before motion and advance afterward

```asm
; Source    M   X   Instruction       Interpretation
08:CA72   8   8   JSL $02D636       ; Test and submit the current coordinates before accessing the lifetime.
08:CA76   8   8   LDX $02
08:CA78   8   8   JSR ($CA8D,X)     ; Dispatch using +$02 as an unscaled byte offset.
08:CA7B   8   8   JSL $04B94A       ; Advance the script even when the live branch has just selected retirement.
08:CA7F   8   8   RTS
```

### 08:CA91

Moving lifetime and ordered collision checks

```asm
; Source    M   X   Instruction       Interpretation
08:CA91   8   8   DEC $36           ; Decrement before movement.
08:CA93   8   8   BEQ $08:CAB2      ; The sixtieth live call skips motion and both contact tests.
08:CA95   8   8   JSL $02D78E       ; Apply X plus velocity and Y minus velocity.
08:CA99   8   8   JSL $04C0F7       ; Resolve terrain using the previous integer position.
08:CA9D   8   8   LDA $2B
08:CA9F   8   8   BNE $08:CAB2      ; Any nonzero +$2B precedes and skips player contact.
08:CAA1   8   8   JSL $04CB31       ; Test contact only when terrain did not end the shot.
08:CAA5   8   8   BNE $08:CAB2      ; Nonzero result selects retirement.
08:CAA7   8   8   LDA $09CC         ; Test the global tick after movement and both checks.
08:CAAA   8   8   AND #$07
08:CAAC   8   8   BNE $08:CAB1      ; Require low three bits zero.
08:CAAE   8   8   JSR $CB11         ; Attempt a separate $10 effect. Its failure does not end the shot.
08:CAB1   8   8   RTS
```

### 08:CAB2

Request impact retirement

```asm
; Source    M   X   Instruction       Interpretation
08:CAB2   8   8   LDA #$04
08:CAB4   8   8   STA $01           ; Set mode four for the next controller dispatch.
08:CAB6   8   8   STZ $02           ; Zero +$02 requests impact.
08:CAB8   8   8   RTS
```

### 08:CAB9

Validate the attachment owner

```asm
; Source    M   X   Instruction       Interpretation
08:CAB9   8   8   REP #$10
08:CABB   8  16   LDX $3E           ; Load the parent's 16-bit slot address.
08:CABD   8  16   LDA $0000,X
08:CAC0   8  16   BEQ $08:CAC9      ; Zero parent status selects retirement.
08:CAC2   8  16   LDA $0001,X
08:CAC5   8  16   CMP #$04
08:CAC7   8  16   BNE $08:CAD2      ; Any active mode other than exactly four continues. No ID check occurs.
08:CAC9   8  16   SEP #$10
08:CACB   8   8   LDA #$04
08:CACD   8   8   STA $01           ; Set mode four.
08:CACF   8   8   STA $02           ; Also set +$02 to four so the retirement handler skips impact.
08:CAD1   8   8   RTS
```

### 08:CAD2

Dispatch attachment phases

```asm
; Source    M   X   Instruction       Interpretation
08:CAD2   8  16   SEP #$10          ; Restore byte indices after the owner check.
08:CAD4   8   8   LDX $03
08:CAD6   8   8   JSR ($CADA,X)     ; Use the unscaled +$03 byte to select one of three words.
08:CAD9   8   8   RTS
```

### 08:CAE0

Wait for carrier release

```asm
; Source    M   X   Instruction       Interpretation
08:CAE0   8   8   LDA $35
08:CAE2   8   8   BEQ $08:CAF3      ; Zero leaves the current script running.
08:CAE4   8   8   LDA $34
08:CAE6   8   8   CLC
08:CAE7   8   8   ADC #$02          ; Add two to the initial selector.
08:CAE9   8   8   STA $34           ; Save the incremented selector.
08:CAEB   8   8   JSL $04B967       ; Initialize the new script.
08:CAEF   8   8   LDA #$02
08:CAF1   8   8   STA $03           ; Advance to phase two.
08:CAF3   8   8   RTS
```

### 08:CAF4

Finish retracting

```asm
; Source    M   X   Instruction       Interpretation
08:CAF4   8   8   LDA $0F
08:CAF6   8   8   BPL $08:CB02      ; Wait for marker bit seven before the common script advance.
08:CAF8   8   8   LDA #$0C
08:CAFA   8   8   JSL $04B967       ; Initialize fixed selector $0C.
08:CAFE   8   8   LDA #$04
08:CB00   8   8   STA $03           ; Enter phase four.
08:CB02   8   8   RTS
```

### 08:CB03

Hold the attachment

```asm
; Source    M   X   Instruction       Interpretation
08:CB03   8   8   RTS               ; Return to the common advance. The next visit still checks the owner.
```

### 08:CB04

Retire either variant

```asm
; Source    M   X   Instruction       Interpretation
08:CB04   8   8   LDA $02
08:CB06   8   8   BNE $08:CB0C      ; Any nonzero +$02 suppresses impact.
08:CB08   8   8   JSL $04D6E0       ; Attempt an impact effect for the moving shot.
08:CB0C   8   8   JSL $02D933       ; Always release the projectile record.
08:CB10   8   8   RTS
```

### 08:CB11

Emit a periodic effect in the $1818 pool

```asm
; Source    M   X   Instruction       Interpretation
08:CB11   8   8   PHP
08:CB12   8   8   REP #$10
08:CB14   8  16   JSL $02D859       ; Search for a free $20-byte slot with byte A and word indices.
08:CB18   8  16   BNE $08:CB71      ; On failure restore flags without activating anything.
08:CB1A   8  16   INC $0000,X       ; Activate the record.
08:CB1D   8  16   LDA #$10
08:CB1F   8  16   STA $000A,X       ; Use ID $10 in the $F527 directory.
08:CB22   8  16   LDA #$01
08:CB24   8  16   STA $0001,X       ; Set mode one to bypass ordinary effect setup.
08:CB27   8  16   LDA #$10
08:CB29   8  16   STA $0002,X       ; Select action offset $10 at +$02.
08:CB2C   8  16   STZ $0003,X
08:CB2F   8  16   STZ $0018,X
08:CB32   8  16   LDA #$24
08:CB34   8  16   STA $0011,X       ; Supply flags $24.
08:CB37   8  16   LDA #$17
08:CB39   8  16   STA $0016,X       ; Use family $17.
08:CB3C   8  16   LDA #$02
08:CB3E   8  16   STA $0012,X       ; Choose queue two.
08:CB41   8  16   LDY #$0000
08:CB44   8  16   LDA $11
08:CB46   8  16   BIT #$40
08:CB48   8  16   BEQ $08:CB4C      ; Keep word offset zero for leftward shots.
08:CB4A   8  16   INY
08:CB4B   8  16   INY
08:CB4C   8  16   REP #$20
08:CB4E  16  16   LDA $05
08:CB50  16  16   CLC
08:CB51  16  16   ADC $D3FF,Y       ; Read $06:D3FF,Y. Add ten when moving left or subtract eleven when moving right.
08:CB54  16  16   STA $0005,X       ; Store integer X after the projectile moved.
08:CB57  16  16   LDA $08
08:CB59  16  16   STA $0008,X       ; Copy integer Y.
08:CB5C  16  16   LDA #$0050
08:CB5F  16  16   STA $001C,X       ; Set upward speed $0050.
08:CB62  16  16   STZ $001A,X       ; Clear horizontal velocity.
08:CB65  16  16   PHD
08:CB66  16  16   TXA
08:CB67  16  16   TCD               ; Temporarily use the effect direct page.
08:CB68  16  16   SEP #$30
08:CB6A   8   8   LDA #$00
08:CB6C   8   8   JSL $04B967       ; Initialize selector zero immediately.
08:CB70   8   8   PLD               ; Restore projectile D.
08:CB71   8   8   PLP               ; Restore saved status. Success enters M8 X8, exhaustion enters M8 X16.
```

### 08:CB72

Return from the effect attempt

```asm
; Source    M   X   Instruction       Interpretation
08:CB72   8   8   RTS               ; PHP and PLP preserve the caller's M8 X8 and condition flags.
```

### 02:D8DE

Projectile allocator

```asm
; Source    M   X   Instruction       Interpretation
02:D8DE   8  16   REP #$30
02:D8E0  16  16   LDX #$1318        ; Search the eight slot bases in ascending order.
02:D8E3  16  16   LDA $0000,X       ; Require the first word to be zero.
02:D8E6  16  16   BEQ $02:D8F8      ; Take the common success branch.
02:D8E8  16  16   TXA
02:D8E9  16  16   CLC
02:D8EA  16  16   ADC #$0040        ; Advance $40.
02:D8ED  16  16   TAX
02:D8EE  16  16   CPX #$1518        ; Stop before $1518.
02:D8F1  16  16   BCC $02:D8E3
02:D8F3  16  16   SEP #$20
02:D8F5   8  16   LDA #$01          ; Failure returns A one, Z clear, X16.
02:D8F7   8  16   RTL
```

### 02:D8F8

Projectile allocation success

```asm
; Source    M   X   Instruction       Interpretation
02:D8F8  16  16   SEP #$20
02:D8FA   8  16   LDA #$03
02:D8FC   8  16   STA $0028,X       ; Seed receiver three before activation.
02:D8FF   8  16   SEP #$22          ; Return with M8 X16 and Z set despite A containing three.
02:D901   8  16   RTL
```

### 02:D933

Release projectile words

```asm
; Source    M   X   Instruction       Interpretation
02:D933   8   8   REP #$20
02:D935  16   8   STZ $00           ; Clear status and mode.
02:D937  16   8   STZ $02           ; Clear both live selectors.
02:D939  16   8   STZ $0E           ; Clear visibility and animation marker.
02:D93B  16   8   STZ $2C           ; Clear +$2C..2D. The link words and fractional positions remain.
02:D93D  16   8   SEP #$20
02:D93F   8   8   RTL
```

### 02:D78E

Integrate signed velocity

```asm
; Source    M   X   Instruction       Interpretation
02:D78E   8   8   PHP
02:D78F   8   8   REP #$21          ; Widen A and clear carry.
02:D791  16   8   LDA $04
02:D793  16   8   ADC $1A           ; Add horizontal velocity to fraction and low X.
02:D795  16   8   STA $04
02:D797  16   8   SEP #$20
02:D799   8   8   LDA #$00
02:D79B   8   8   BIT $1B
02:D79D   8   8   BPL $02:D7A0      ; Extend the sign into high X while preserving carry.
02:D79F   8   8   DEC A
02:D7A0   8   8   ADC $06
02:D7A2   8   8   STA $06
02:D7A4   8   8   REP #$20
02:D7A6  16   8   SEC
02:D7A7  16   8   LDA $07
02:D7A9  16   8   SBC $1C           ; Subtract upward velocity from fraction and low Y.
02:D7AB  16   8   STA $07
02:D7AD  16   8   SEP #$20
02:D7AF   8   8   STZ $0000
02:D7B2   8   8   BIT $1D
02:D7B4   8   8   BPL $02:D7B9
02:D7B6   8   8   DEC $0000
02:D7B9   8   8   LDA $09
02:D7BB   8   8   SBC $0000         ; Propagate sign and borrow into high Y.
02:D7BE   8   8   STA $09
02:D7C0   8   8   PLP               ; Restore the entry flags and widths.
```

### 02:D7C1

Return from integration

```asm
; Source    M   X   Instruction       Interpretation
02:D7C1   8   8   RTL               ; This caller used M8 X8.
```

### 02:D58A

Extended margin check

```asm
; Source    M   X   Instruction       Interpretation
02:D58A   8   8   REP #$20
02:D58C  16   8   SEC
02:D58D  16   8   LDA $05
02:D58F  16   8   SBC $1E5D
02:D592  16   8   CLC
02:D593  16   8   ADC #$0040
02:D596  16   8   CMP #$0180
02:D599  16   8   BCS $02:D5A8      ; Set carry outside the camera-relative X interval [-64,320).
02:D59B  16   8   SEC
02:D59C  16   8   LDA $08
02:D59E  16   8   SBC $1E60
02:D5A1  16   8   CLC
02:D5A2  16   8   ADC #$0040
02:D5A5  16   8   CMP #$0160        ; The Y interval is [-64,288).
02:D5A8  16   8   SEP #$20          ; Narrow A while retaining carry.
02:D5AA   8   8   RTL
```

### 80:DD20

Carrier dispatch

```asm
; Source    M   X   Instruction       Interpretation
80:DD20   8   8   LDA $0A
80:DD22   8   8   ASL A
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; Type three ID $35 selects the word at $80:FA99. This uses a separate pool from projectile $18.
```

### 80:FC10

Carrier bridge

```asm
; Source    M   X   Instruction       Interpretation
80:FC10   8   8   JSL $3CAB43       ; Enter the producer in bank $3C.
80:FC14   8   8   RTS
```

### 3C:AB43

Carrier mode dispatch

```asm
; Source    M   X   Instruction       Interpretation
3C:AB43   8   8   LDX $01
3C:AB45   8   8   JSR ($AB49,X)     ; Mode zero selects initialization, two normal action and four removal.
3C:AB48   8   8   RTL
```

### 3C:AB55

Decode the placement parameter

```asm
; Source    M   X   Instruction       Interpretation
3C:AB55   8   8   JSL $02E15C       ; Initialize the type-three actor.
3C:AB59   8   8   LDA #$04
3C:AB5B   8   8   STA $12
3C:AB5D   8   8   LDA #$02
3C:AB5F   8   8   STA $01           ; Enter mode two.
3C:AB61   8   8   STZ $03
3C:AB63   8   8   JSL $02E13F       ; Choose facing.
3C:AB67   8   8   LDA $11
3C:AB69   8   8   STA $10
3C:AB6B   8   8   LDA #$01
3C:AB6D   8   8   STA $2F
3C:AB6F   8   8   LDA #$80
3C:AB71   8   8   STA $37           ; Start with high bit set for alternating reloads.
3C:AB73   8   8   LDA $0B           ; Read the placement variant.
3C:AB75   8   8   ASL A             ; Double only here for the five-entry setup table.
3C:AB76   8   8   TAX
3C:AB77   8   8   JSR ($AB94,X)     ; Call the setup for this variant.
3C:AB7A   8   8   LDA $0B
3C:AB7C   8   8   CMP #$04
3C:AB7E   8   8   BEQ $3C:AB8A      ; Variant four skips the patrol anchor. Its branch reaches the REP with M8 X8.
3C:AB80   8   8   STZ $1F
3C:AB82   8   8   STZ $1E
3C:AB84   8   8   REP #$20
3C:AB86  16   8   LDA $05
3C:AB88  16   8   STA $35           ; Other variants save X here.
3C:AB8A  16   8   REP #$20
3C:AB8C  16   8   LDA #$C5B4
3C:AB8F  16   8   STA $20           ; Install the carrier descriptor.
3C:AB91  16   8   SEP #$20
3C:AB93   8   8   RTS
```

### 3C:AB9E

Variant zero loaded patrol

```asm
; Source    M   X   Instruction       Interpretation
3C:AB9E   8   8   LDY #$82
3C:ABA0   8   8   JSR $AF75         ; Request mine $1B with subtype $82.
3C:ABA3   8   8   BNE $3C:ABE8      ; Failure selects the empty patrol.
3C:ABA5   8   8   JSR $B027         ; Attempt exhaust.
3C:ABA8   8   8   LDY #$08
3C:ABAA   8   8   JSR $AFE6         ; Request a mount with selector eight.
3C:ABAD   8   8   JSR $B082         ; Continue without testing the mount result.
3C:ABB0   8   8   LDA #$00
3C:ABB2   8   8   JSL $04B967       ; Initialize selector zero.
3C:ABB6   8   8   STZ $02
3C:ABB8   8   8   RTS
```

### 3C:ABB9

Variant one loaded patrol

```asm
; Source    M   X   Instruction       Interpretation
3C:ABB9   8   8   JSR $AF1B         ; Request cargo $33.
3C:ABBC   8   8   BNE $3C:ABE8      ; Failure selects the empty patrol.
3C:ABBE   8   8   JSR $B027         ; Attempt exhaust.
3C:ABC1   8   8   LDY #$09
3C:ABC3   8   8   JSR $AFE6         ; Request a mount with selector nine.
3C:ABC6   8   8   JSR $B082         ; Continue regardless of mount success.
3C:ABC9   8   8   LDA #$01
3C:ABCB   8   8   JSL $04B967       ; Initialize selector one.
3C:ABCF   8   8   STZ $02
3C:ABD1   8   8   RTS
```

### 3C:ABD2

Variant two stationary gun

```asm
; Source    M   X   Instruction       Interpretation
3C:ABD2   8   8   STZ $2F
3C:ABD4   8   8   LDY #$0C
3C:ABD6   8   8   JSR $AFE6         ; Request a mount with selector twelve.
3C:ABD9   8   8   LDA #$04
3C:ABDB   8   8   JSL $04B967       ; Set the gun script without testing allocation.
3C:ABDF   8   8   LDA #$01
3C:ABE1   8   8   STA $34           ; Seed the first firing delay with one.
3C:ABE3   8   8   LDA #$04
3C:ABE5   8   8   STA $02           ; Enter action four.
3C:ABE7   8   8   RTS
```

### 3C:ABE8

Empty patrol and variant three

```asm
; Source    M   X   Instruction       Interpretation
3C:ABE8   8   8   JSR $B082         ; Set half-pixel speed.
3C:ABEB   8   8   JSR $B027         ; Attempt exhaust without a mount request.
3C:ABEE   8   8   LDA #$04
3C:ABF0   8   8   JSL $04B967       ; Initialize selector four.
3C:ABF4   8   8   LDA #$02
3C:ABF6   8   8   STA $02           ; Enter action two.
3C:ABF8   8   8   RTS
```

### 3C:ABF9

Variant four rightward dive setup

```asm
; Source    M   X   Instruction       Interpretation
3C:ABF9   8   8   LDA $11
3C:ABFB   8   8   BIT #$40
3C:ABFD   8   8   REP #$20
3C:ABFF  16   8   BEQ $3C:AC10      ; When facing left use the mirrored offset.
3C:AC01  16   8   LDA $05
3C:AC03  16   8   STA $1E
3C:AC05  16   8   SEC
3C:AC06  16   8   SBC #$0032
3C:AC09  16   8   STA $05           ; Start 50 pixels left of the target.
3C:AC0B  16   8   LDA #$0100
3C:AC0E  16   8   BRA $3C:AC1D      ; Keep the positive initial value.
```

### 3C:AC10

Dive setup and action choice

```asm
; Source    M   X   Instruction       Interpretation
3C:AC10  16   8   LDA $05
3C:AC12  16   8   STA $1E
3C:AC14  16   8   CLC
3C:AC15  16   8   ADC #$0032
3C:AC18  16   8   STA $05           ; Mirrored start is 50 pixels right.
3C:AC1A  16   8   LDA #$FF00
3C:AC1D  16   8   STA $1A
3C:AC1F  16   8   LDA #$FD00
3C:AC22  16   8   STA $1C           ; Set downward velocity three.
3C:AC24  16   8   LDA $08
3C:AC26  16   8   STA $35           ; Save the Y target.
3C:AC28  16   8   SEC
3C:AC29  16   8   SBC #$0090
3C:AC2C  16   8   STA $08           ; Start 144 pixels above it.
3C:AC2E  16   8   STZ $3E           ; Clear the exhaust link before requesting dependents.
3C:AC30  16   8   SEP #$20
3C:AC32   8   8   JSR $B097         ; Replace horizontal speed with the half-pixel helper.
3C:AC35   8   8   LDA #$00
3C:AC37   8   8   JSL $04B967       ; Initialize selector zero.
3C:AC3B   8   8   LDA #$0E
3C:AC3D   8   8   STA $02           ; Select action $0E.
3C:AC3F   8   8   RTS
```

### 3C:AC70

Carrier action and mount ordering

```asm
; Source    M   X   Instruction       Interpretation
3C:AC70   8   8   LDA $10
3C:AC72   8   8   TSB $11
3C:AC74   8   8   JSL $02D636       ; Submit the carrier first.
3C:AC78   8   8   LDA $02
3C:AC7A   8   8   CMP #$0E
3C:AC7C   8   8   BEQ $3C:AC82      ; Dive bypasses the ordinary visibility requirement.
3C:AC7E   8   8   LDA $0E
3C:AC80   8   8   BEQ $3C:ACA1      ; Other off-window carriers schedule removal.
3C:AC82   8   8   LDX $02
3C:AC84   8   8   JSR ($ACAF,X)     ; Run the action before updating the mount.
3C:AC87   8   8   LDA $01
3C:AC89   8   8   CMP #$04
3C:AC8B   8   8   BEQ $3C:ACA0      ; Skip the follow call if the action selected mode four.
3C:AC8D   8   8   JSL $04CB74       ; Scan weapons.
3C:AC91   8   8   BMI $3C:ACA8      ; Lethal response also skips follow.
3C:AC93   8   8   BEQ $3C:AC99
3C:AC95   8   8   LDA #$0E
3C:AC97   8   8   TRB $11
3C:AC99   8   8   JSR $B160         ; Copy the updated carrier position and flags to its mount before body contact.
3C:AC9C   8   8   JSL $04CB31       ; Test contact.
3C:ACA0   8   8   RTS
```

### 3C:ACA1

Silent carrier exit

```asm
; Source    M   X   Instruction       Interpretation
3C:ACA1   8   8   LDA #$04
3C:ACA3   8   8   STA $01           ; Set mode and action to four.
3C:ACA5   8   8   STA $02
3C:ACA7   8   8   RTS
```

### 3C:ACA8

Destructive carrier exit

```asm
; Source    M   X   Instruction       Interpretation
3C:ACA8   8   8   LDA #$04
3C:ACAA   8   8   STA $01           ; Set mode four with zero action.
3C:ACAC   8   8   STZ $02
3C:ACAE   8   8   RTS
```

### 3C:AD1A

Loaded-flight firing gate

```asm
; Source    M   X   Instruction       Interpretation
3C:AD1A   8   8   JSL $02D78E       ; Integrate.
3C:AD1E   8   8   JSR $B178         ; Align cargo.
3C:AD21   8   8   JSR $B1A3         ; Check whether to release.
3C:AD24   8   8   BNE $3C:AD4C      ; Jump to the mount signal path if requested.
3C:AD26   8   8   JSR $B069         ; Check terrain ahead.
3C:AD29   8   8   BNE $3C:AD3F
3C:AD2B   8   8   JSR $B0C1         ; Test patrol range.
3C:AD2E   8   8   BNE $3C:AD3F
3C:AD30   8   8   LDA $0B
3C:AD32   8   8   BEQ $3C:AD39
3C:AD34   8   8   JSR $B0DB         ; Check horizontal player proximity.
3C:AD37   8   8   BNE $3C:AD43      ; Release cargo and signal the mount.
3C:AD39   8   8   JSR $B10D         ; Check vertical alignment and direction.
3C:AD3C   8   8   BNE $3C:AD5F      ; Attempt a shot if the firing gate passes.
3C:AD3E   8   8   RTS
```

### 3C:AD3F

Turn before firing

```asm
; Source    M   X   Instruction       Interpretation
3C:AD3F   8   8   JSR $B0AC         ; Reverse direction and skip fire.
3C:AD42   8   8   RTS
```

### 3C:AD43

Signal cargo and attachment

```asm
; Source    M   X   Instruction       Interpretation
3C:AD43   8   8   REP #$10
3C:AD45   8  16   LDX $39
3C:AD47   8  16   LDA #$01
3C:AD49   8  16   STA $003B,X       ; Set cargo release.
3C:AD4C   8  16   REP #$10          ; Enter REP with X16 on this path and X8 on the direct branch from $AD24.
3C:AD4E   8  16   LDX $3C           ; Read the separate mount link without an ID test.
3C:AD50   8  16   LDA #$01
3C:AD52   8  16   STA $0035,X       ; Set its +$35 release signal.
3C:AD55   8  16   SEP #$10
3C:AD57   8   8   JSR $B136         ; Choose the body release script.
3C:AD5A   8   8   LDA #$06
3C:AD5C   8   8   STA $02           ; Enter action six.
3C:AD5E   8   8   RTS
```

### 3C:AD5F

Loaded patrol shot

```asm
; Source    M   X   Instruction       Interpretation
3C:AD5F   8   8   LDA $02
3C:AD61   8   8   STA $03           ; Retain the interrupted action.
3C:AD63   8   8   LDA #$0C
3C:AD65   8   8   STA $02           ; Select action twelve.
3C:AD67   8   8   JSR $AFA6         ; Attempt a moving $18.
3C:AD6A   8   8   JSR $B0F6         ; Animate recoil without a success test.
3C:AD6D   8   8   RTS
```

### 3C:AD6E

Empty patrol firing gate

```asm
; Source    M   X   Instruction       Interpretation
3C:AD6E   8   8   JSL $02D78E       ; Integrate.
3C:AD72   8   8   JSR $B069         ; Check terrain.
3C:AD75   8   8   BNE $3C:AD8A
3C:AD77   8   8   JSR $B0C1         ; Check patrol range.
3C:AD7A   8   8   BNE $3C:AD8A
3C:AD7C   8   8   JSR $B10D         ; Test vertical alignment and direction.
3C:AD7F   8   8   BNE $3C:AD8E      ; Attempt fire when the gate passes.
3C:AD81   8   8   DEC $34           ; Otherwise decrement the action timer.
3C:AD83   8   8   BNE $3C:AD89
3C:AD85   8   8   LDA #$06
3C:AD87   8   8   STA $02
3C:AD89   8   8   RTS
```

### 3C:AD8A

Empty patrol turn

```asm
; Source    M   X   Instruction       Interpretation
3C:AD8A   8   8   JSR $B0AC         ; Reverse direction.
3C:AD8D   8   8   RTS
```

### 3C:AD8E

Empty patrol shot

```asm
; Source    M   X   Instruction       Interpretation
3C:AD8E   8   8   LDA $02
3C:AD90   8   8   STA $03           ; Save the current action.
3C:AD92   8   8   LDA #$0C
3C:AD94   8   8   STA $02           ; Select action twelve.
3C:AD96   8   8   JSR $AFA6         ; Attempt a moving $18.
3C:AD99   8   8   JSR $B0F6         ; Animate recoil regardless of the outcome.
3C:AD9C   8   8   RTS
```

### 3C:AD9D

Stationary gun subphase

```asm
; Source    M   X   Instruction       Interpretation
3C:AD9D   8   8   LDX $03
3C:AD9F   8   8   JSR ($ADA7,X)     ; Offset zero handles fire. Two handles recoil.
3C:ADA2   8   8   JSL $04B94A       ; Advance the body script after the chosen path.
3C:ADA6   8   8   RTS
```

### 3C:ADAB

Stationary gun attempt

```asm
; Source    M   X   Instruction       Interpretation
3C:ADAB   8   8   DEC $34
3C:ADAD   8   8   BNE $3C:ADC4      ; Wait until the firing delay reaches zero.
3C:ADAF   8   8   LDA #$07
3C:ADB1   8   8   JSL $04B967       ; Begin selector seven.
3C:ADB5   8   8   JSR $AFA6         ; Attempt a moving $18.
3C:ADB8   8   8   LDA $37
3C:ADBA   8   8   EOR #$80          ; Toggle the high bit even if the projectile pool is full.
3C:ADBC   8   8   AND #$80
3C:ADBE   8   8   STA $37           ; Clear low bits for the next recoil stage.
3C:ADC0   8   8   LDA #$02
3C:ADC2   8   8   STA $03           ; Select recoil.
3C:ADC4   8   8   RTS
```

### 3C:ADC5

Reload after two marker tests

```asm
; Source    M   X   Instruction       Interpretation
3C:ADC5   8   8   LDA $0F
3C:ADC7   8   8   BPL $3C:ADE4      ; Wait for marker bit seven.
3C:ADC9   8   8   LDA $37
3C:ADCB   8   8   AND #$7F
3C:ADCD   8   8   BEQ $3C:ADDC      ; Low bits zero select the first terminal event.
3C:ADCF   8   8   LDX #$50          ; Default to 80.
3C:ADD1   8   8   LDA $37
3C:ADD3   8   8   BMI $3C:ADD7      ; Negative selects 80, otherwise use 30.
3C:ADD5   8   8   LDX #$1E
3C:ADD7   8   8   STX $34           ; Save delay and resume the request phase.
3C:ADD9   8   8   STZ $03
3C:ADDB   8   8   RTS
```

### 3C:ADDC

Recoil intermediate selector

```asm
; Source    M   X   Instruction       Interpretation
3C:ADDC   8   8   LDA #$04
3C:ADDE   8   8   JSL $04B967       ; Start selector four.
3C:ADE2   8   8   INC $37           ; Set the low bit for the second marker.
3C:ADE4   8   8   RTS
```

### 3C:AE55

Patrol recoil

```asm
; Source    M   X   Instruction       Interpretation
3C:AE55   8   8   JSL $04B94A       ; Advance the script.
3C:AE59   8   8   LDA $0F
3C:AE5B   8   8   BPL $3C:AE6D      ; Wait for a terminal marker.
3C:AE5D   8   8   LDA $37
3C:AE5F   8   8   BEQ $3C:AE68      ; With +$37 zero first restore the patrol script.
3C:AE61   8   8   LDA $03
3C:AE63   8   8   STA $02           ; Otherwise restore the saved action.
3C:AE65   8   8   STZ $37
3C:AE67   8   8   RTS
```

### 3C:AE68

Restore the patrol script

```asm
; Source    M   X   Instruction       Interpretation
3C:AE68   8   8   JSR $B149         ; Choose the appropriate patrol selector.
3C:AE6B   8   8   INC $37
3C:AE6D   8   8   RTS
```

### 3C:AE6E

Dive phase dispatch

```asm
; Source    M   X   Instruction       Interpretation
3C:AE6E   8   8   LDX $03
3C:AE70   8   8   JSR ($AE74,X)     ; Offsets zero and two request the mount and subsequently signal it.
3C:AE73   8   8   RTS
```

### 3C:AE7E

Dive request gate

```asm
; Source    M   X   Instruction       Interpretation
3C:AE7E   8   8   LDA $3E
3C:AE80   8   8   BNE $3C:AEA1      ; A nonzero exhaust low byte skips allocation.
3C:AE82   8   8   LDA $11
3C:AE84   8   8   BIT #$40
3C:AE86   8   8   BEQ $3C:AE8C      ; Choose the mine subtype from facing.
3C:AE88   8   8   LDY #$81
3C:AE8A   8   8   BRA $3C:AE8E      ; Preserve $81.
```

### 3C:AE8C

Dive requests in order

```asm
; Source    M   X   Instruction       Interpretation
3C:AE8C   8   8   LDY #$80
3C:AE8E   8   8   JSR $AF75         ; Request the mine first.
3C:AE91   8   8   BNE $3C:AEB7      ; Exit on failure.
3C:AE93   8   8   LDY #$08
3C:AE95   8   8   JSR $AFE6         ; Request a mount with selector eight.
3C:AE98   8   8   BNE $3C:AEB7      ; Failure aborts the dive, unlike patrol setup.
3C:AE9A   8   8   JSR $B027         ; Request exhaust last.
3C:AE9D   8   8   BNE $3C:AEB7      ; Exhaust failure also aborts.
3C:AE9F   8   8   BRA $3C:AEB6      ; Return without integrating on this allocation pass.
```

### 3C:AEA1

Descending carrier

```asm
; Source    M   X   Instruction       Interpretation
3C:AEA1   8   8   JSL $02D78E       ; Integrate and update the mine.
3C:AEA5   8   8   JSR $B178         ; Align cargo.
3C:AEA8   8   8   REP #$20
3C:AEAA  16   8   LDA $08
3C:AEAC  16   8   CMP $35
3C:AEAE  16   8   SEP #$20
3C:AEB0   8   8   BMI $3C:AEB6      ; Continue until the carrier reaches target Y.
3C:AEB2   8   8   LDA #$02
3C:AEB4   8   8   STA $03           ; Advance to the release signal.
3C:AEB6   8   8   RTS
```

### 3C:AEB7

Abort the dive

```asm
; Source    M   X   Instruction       Interpretation
3C:AEB7   8   8   STZ $3E           ; Clear only the low byte of the exhaust link.
3C:AEB9   8   8   LDA #$04
3C:AEBB   8   8   STA $01           ; Select mode and action four.
3C:AEBD   8   8   STA $02
3C:AEBF   8   8   RTS
```

### 3C:AEC0

Dive release

```asm
; Source    M   X   Instruction       Interpretation
3C:AEC0   8   8   REP #$10
3C:AEC2   8  16   LDX $39
3C:AEC4   8  16   LDA #$01
3C:AEC6   8  16   STA $003B,X       ; Signal the mine.
3C:AEC9   8  16   LDX $3C           ; Load the mount address.
3C:AECB   8  16   LDA #$01
3C:AECD   8  16   STA $0035,X       ; Signal the mount through +$35.
3C:AED0   8  16   SEP #$10
3C:AED2   8   8   JSR $B136         ; Initialize the release script.
3C:AED5   8   8   REP #$20
3C:AED7  16   8   LDA $1C
3C:AED9  16   8   EOR #$FFFF
3C:AEDC  16   8   STA $1C           ; Complement the vertical velocity.
3C:AEDE  16   8   SEP #$20
3C:AEE0   8   8   LDA #$04
3C:AEE2   8   8   STA $03           ; Enter phase four.
3C:AEE4   8   8   RTS
```

### 3C:AFA6

Construct moving projectile $18

```asm
; Source    M   X   Instruction       Interpretation
3C:AFA6   8   8   REP #$10
3C:AFA8   8  16   JSL $02D8DE       ; Search the projectile pool.
3C:AFAC   8  16   BNE $3C:AFE3      ; Failure skips initialization and command. The branch reaches SEP with X16.
3C:AFAE   8  16   INC $0000,X       ; Activate the slot.
3C:AFB1   8  16   LDA #$18
3C:AFB3   8  16   STA $000A,X       ; Write ID $18.
3C:AFB6   8  16   LDA $18
3C:AFB8   8  16   STA $0018,X       ; Inherit the carrier byte at +$18.
3C:AFBB   8  16   LDA $11
3C:AFBD   8  16   STA $0011,X       ; Copy facing and display flags.
3C:AFC0   8  16   LDA $16
3C:AFC2   8  16   STA $0016,X       ; Copy family.
3C:AFC5   8  16   STZ $000B,X       ; Choose subtype zero.
3C:AFC8   8  16   REP #$20
3C:AFCA  16  16   LDA $05
3C:AFCC  16  16   STA $0005,X       ; Copy integer X only.
3C:AFCF  16  16   LDA $08
3C:AFD1  16  16   SEC
3C:AFD2  16  16   SBC #$0011
3C:AFD5  16  16   STA $0008,X       ; Write integer Y minus 17.
3C:AFD8  16  16   LDA #$0000
3C:AFDB  16  16   SEP #$30
3C:AFDD   8   8   LDA #$13
3C:AFDF   8   8   JSL $01802B       ; Send the firing command only after success.
3C:AFE3   8   8   SEP #$10          ; Restore X8 on both outcomes.
3C:AFE5   8   8   RTS
```

### 3C:AFE6

Construct attachment $18

```asm
; Source    M   X   Instruction       Interpretation
3C:AFE6   8   8   REP #$10
3C:AFE8   8  16   JSL $02D8DE       ; Search the same eight-slot pool.
3C:AFEC   8  16   BNE $3C:B024      ; Failure returns nonzero without publishing a link.
3C:AFEE   8  16   INC $0000,X
3C:AFF1   8  16   LDA #$18
3C:AFF3   8  16   STA $000A,X       ; Write ID $18.
3C:AFF6   8  16   LDA $18
3C:AFF8   8  16   STA $0018,X
3C:AFFB   8  16   LDA $11
3C:AFFD   8  16   STA $0011,X
3C:B000   8  16   LDA $16
3C:B002   8  16   STA $0016,X
3C:B005   8  16   LDA #$01
3C:B007   8  16   STA $000B,X       ; Choose subtype one.
3C:B00A   8  16   TYA
3C:B00B   8  16   STA $0034,X       ; Save Y as the initial selector.
3C:B00E   8  16   REP #$20
3C:B010  16  16   LDA $05
3C:B012  16  16   STA $0005,X       ; Copy integer coordinates.
3C:B015  16  16   LDA $08
3C:B017  16  16   STA $0008,X
3C:B01A  16  16   TDC
3C:B01B  16  16   STA $003E,X       ; Store the carrier's D as owner in mount +$3E.
3C:B01E  16  16   STX $3C           ; Publish the reverse link in carrier +$3C.
3C:B020  16  16   SEP #$30
3C:B022   8   8   LDA #$00          ; Success returns zero.
3C:B024   8   8   SEP #$10          ; SEP restores X8 on the failure path while preserving Z.
3C:B026   8   8   RTS
```

### 3C:B10D

Check patrol alignment

```asm
; Source    M   X   Instruction       Interpretation
3C:B10D   8   8   REP #$20
3C:B10F  16   8   LDA $08
3C:B111  16   8   SEC
3C:B112  16   8   SBC $09E0         ; Compute integer carrier Y minus player Y.
3C:B115  16   8   BPL $3C:B11B
3C:B117  16   8   EOR #$FFFF
3C:B11A  16   8   INC A
3C:B11B  16   8   CMP #$0010        ; Test the magnitude against 16.
3C:B11E  16   8   SEP #$20
3C:B120   8   8   BPL $3C:B133      ; Ordinary magnitudes of 16 or more fail.
3C:B122   8   8   JSL $04D308       ; Read the relative direction helper.
3C:B126   8   8   AND #$10
3C:B128   8   8   ASL A
3C:B129   8   8   ASL A
3C:B12A   8   8   EOR $11           ; Compare its shifted bit four with facing.
3C:B12C   8   8   AND #$40
3C:B12E   8   8   BEQ $3C:B133      ; A matching bit rejects fire.
3C:B130   8   8   LDA #$01          ; Return nonzero to the firing branches.
3C:B132   8   8   RTS
```

### 3C:B133

Reject the patrol shot

```asm
; Source    M   X   Instruction       Interpretation
3C:B133   8   8   LDA #$00          ; Return zero.
3C:B135   8   8   RTS
```

### 3C:B160

Update the attachment after carrier motion

```asm
; Source    M   X   Instruction       Interpretation
3C:B160   8   8   REP #$30
3C:B162  16  16   LDX $3C           ; Read the address directly without a local presence or ID check.
3C:B164  16  16   LDA $05
3C:B166  16  16   STA $0005,X       ; Write integer X.
3C:B169  16  16   LDA $08
3C:B16B  16  16   STA $0008,X       ; Write integer Y.
3C:B16E  16  16   SEP #$20
3C:B170   8  16   LDA $11
3C:B172   8  16   STA $0011,X       ; Copy all flags from +$11.
3C:B175   8  16   SEP #$10          ; Return with both widths eight.
3C:B177   8   8   RTS
```

### 04:D6E0

Prepare moving-shot impact

```asm
; Source    M   X   Instruction       Interpretation
04:D6E0   8   8   PHP
04:D6E1   8   8   LDA #$23
04:D6E3   8   8   JSL $018000       ; Issue the control command before testing effect capacity.
04:D6E7   8   8   REP #$20
04:D6E9  16   8   LDA $05
04:D6EB  16   8   STA $0000         ; Save the final projectile X and Y to scratch.
04:D6EE  16   8   LDA $08
04:D6F0  16   8   STA $0002
04:D6F3  16   8   LDA #$0508
04:D6F6  16   8   STA $0004         ; Supply family eight and selector five as two adjacent bytes.
04:D6F9  16   8   BRA $04:D6AF      ; Continue at the common effect allocator with M16 X8.
```

### 04:D6AF

Construct impact effect

```asm
; Source    M   X   Instruction       Interpretation
04:D6AF  16   8   REP #$10
04:D6B1  16  16   SEP #$20
04:D6B3   8  16   JSL $02D859       ; Search the same $1818 pool used for the periodic effect.
04:D6B7   8  16   BNE $04:D6DE      ; Skip all effect writes if full.
04:D6B9   8  16   INC $0000,X
04:D6BC   8  16   LDA #$02
04:D6BE   8  16   STA $000A,X       ; Set local ID two.
04:D6C1   8  16   LDA $0004
04:D6C4   8  16   STA $0016,X       ; Copy family eight.
04:D6C7   8  16   LDA $0005
04:D6CA   8  16   STA $000B,X       ; Copy selector five.
04:D6CD   8  16   STZ $0018,X
04:D6D0   8  16   REP #$20
04:D6D2  16  16   LDA $0000
04:D6D5  16  16   STA $0005,X       ; Copy integer X and Y.
04:D6D8  16  16   LDA $0002
04:D6DB  16  16   STA $0008,X
04:D6DE  16  16   PLP               ; Restore original flags from PHP. This joins M16 X16 success and M8 X16 failure.
```

### 04:D6DF

Return from impact

```asm
; Source    M   X   Instruction       Interpretation
04:D6DF   8   8   RTL               ; Resume projectile release regardless of the outcome.
```

### 02:D859

Shared effect allocator

```asm
; Source    M   X   Instruction       Interpretation
02:D859   8  16   REP #$30
02:D85B  16  16   LDX #$1818        ; Start at $1818.
02:D85E  16  16   LDA $0000,X
02:D861  16  16   BEQ $02:D8C1      ; Accept the first zero word.
02:D863  16  16   TXA
02:D864  16  16   CLC
02:D865  16  16   ADC #$0020        ; Step by $20.
02:D868  16  16   TAX
02:D869  16  16   CPX #$1D18        ; Stop before $1D18 after forty candidates.
02:D86C  16  16   BCC $02:D85E
02:D86E  16  16   SEP #$20
02:D870   8  16   LDA #$01          ; Return one on failure.
02:D872   8  16   RTL
```

### 02:D8C1

Effect allocation success

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Return Z set with M8 X16.
02:D8C3   8  16   RTL
```

### 80:DB07

Ordinary effect dispatch

```asm
; Source    M   X   Instruction       Interpretation
80:DB07   8   8   REP #$20
80:DB09  16   8   LDA #$1818
80:DB0C  16   8   TCD               ; Set D to each record before narrowing the registers.
80:DB0D  16   8   SEP #$30
80:DB0F   8   8   LDA $00
80:DB11   8   8   BEQ $80:DB1E      ; Check status even for positive records.
80:DB13   8   8   LDA #$80
80:DB15   8   8   TRB $0E
80:DB17   8   8   LDA $0A
80:DB19   8   8   ASL A
80:DB1A   8   8   TAX
80:DB1B   8   8   JSR ($F527,X)     ; Index the $F527 word directory. Both new effects start with status one.
80:DB1E   8   8   REP #$21
80:DB20  16   8   TDC
80:DB21  16   8   ADC #$0020
80:DB24  16   8   CMP #$1D18
80:DB27  16   8   BCC $80:DB0C      ; Step by $20.
80:DB29  16   8   SEP #$30
80:DB2B   8   8   RTS
```

### 80:F5FF

Periodic effect bridge

```asm
; Source    M   X   Instruction       Interpretation
80:F5FF   8   8   JSL $02F263       ; Enter local ID $10 in bank $02.
80:F603   8   8   RTS
```

### 02:F263

Skip default constructor

```asm
; Source    M   X   Instruction       Interpretation
02:F263   8   8   LDA $01
02:F265   8   8   BNE $02:F2A7      ; The caller supplied +$01 one, so execution goes directly to $F2A7.
```

### 02:F2A7

Dispatch preinitialized effect

```asm
; Source    M   X   Instruction       Interpretation
02:F2A7   8   8   LDX $02
02:F2A9   8   8   JMP ($F2AC,X)     ; Action $10 selects the word at $02:F2BC.
```

### 02:F35B

Test periodic effect marker

```asm
; Source    M   X   Instruction       Interpretation
02:F35B   8   8   LDA $0F
02:F35D   8   8   BPL $02:F363      ; Continue only if bit seven is clear before animation.
02:F35F   8   8   JML $02D928       ; Otherwise release before motion or submission.
```

### 02:F363

Move the periodic effect

```asm
; Source    M   X   Instruction       Interpretation
02:F363   8   8   JSL $04B94A       ; Advance first.
02:F367   8   8   JSL $02D78E       ; Integrate the upward speed of 80 subpixels.
02:F36B   8   8   JML $02D636       ; Submit after motion. A newly terminal marker is tested next visit.
```

### 80:F5B9

Impact effect bridge

```asm
; Source    M   X   Instruction       Interpretation
80:F5B9   8   8   JSL $01F31C       ; Enter local ID two in bank $01.
80:F5BD   8   8   RTS
```

### 01:F31C

Begin impact effect

```asm
; Source    M   X   Instruction       Interpretation
01:F31C   8   8   LDA $01
01:F31E   8   8   BNE $01:F342      ; A nonzero latch goes to the visibility check.
01:F320   8   8   INC $01           ; Latch initialization.
01:F322   8   8   LDA $1F5D
01:F325   8   8   BIT #$01
01:F327   8   8   BEQ $01:F32D      ; Bit zero of $1F5D chooses fixed or player-derived flags.
01:F329   8   8   LDA #$34
01:F32B   8   8   BRA $01:F334      ; Keep fixed $34.
```

### 01:F32D

Initialize impact script

```asm
; Source    M   X   Instruction       Interpretation
01:F32D   8   8   LDA $09E9
01:F330   8   8   AND #$30
01:F332   8   8   ORA #$04
01:F334   8   8   STA $11           ; Store the selected flags.
01:F336   8   8   STZ $12           ; Select queue zero.
01:F338   8   8   LDA $0B           ; Load selector five from this effect's subtype.
01:F33A   8   8   JSL $04B967       ; Initialize the script.
01:F33E   8   8   JML $02D636       ; Submit without advancing on setup.
```

### 01:F342

Continue impact

```asm
; Source    M   X   Instruction       Interpretation
01:F342   8   8   LDA $0E
01:F344   8   8   BEQ $01:F352      ; Release immediately on zero visibility.
01:F346   8   8   JSL $04B94A       ; Otherwise advance.
01:F34A   8   8   LDA $0F
01:F34C   8   8   BMI $01:F352      ; A terminal marker frees the effect on this same visit.
01:F34E   8   8   JML $02D636       ; Submit surviving impact records.
```

### 01:F352

End impact

```asm
; Source    M   X   Instruction       Interpretation
01:F352   8   8   JML $02D928       ; Use the shared effect reset.
```

### 02:D928

Reset effect

```asm
; Source    M   X   Instruction       Interpretation
02:D928   8   8   REP #$20
02:D92A  16   8   STZ $00           ; Clear the status and latch.
02:D92C  16   8   STZ $02           ; Clear the action word.
02:D92E  16   8   STZ $0E           ; Clear visibility and animation marker.
02:D930  16   8   SEP #$20
02:D932   8   8   RTL
```

### 04:CB31

Contact eligibility

```asm
; Source    M   X   Instruction       Interpretation
04:CB31   8   8   REP #$10
04:CB33   8  16   LDA $27
04:CB35   8  16   BNE $04:CB3A      ; Only nonzero HP reaches the visibility check.
04:CB37   8  16   JMP $CBBF         ; Return zero on zero HP.
```

### 04:CBBF

No contact for zero HP

```asm
; Source    M   X   Instruction       Interpretation
04:CBBF   8  16   SEP #$30
04:CBC1   8   8   LDA #$00          ; Force Z set with both widths eight.
04:CBC3   8   8   RTL
```

### 04:CB3A

Contact with the player

```asm
; Source    M   X   Instruction       Interpretation
04:CB3A   8  16   LDA $0E
04:CB3C   8  16   BEQ $04:CB6F      ; A failed submission skips contact without ending the shot here.
04:CB3E   8  16   LDA $1F1D
04:CB41   8  16   BNE $04:CB6F      ; Global suppression also returns zero.
04:CB43   8  16   LDA $0A62
04:CB46   8  16   BNE $04:CB59      ; Either player state byte can redirect to the alternate target.
04:CB48   8  16   LDA $0A60
04:CB4B   8  16   BNE $04:CB59
04:CB4D   8  16   LDX #$09D8
04:CB50   8  16   JSL $04CC5C       ; Test the player record at $09D8.
04:CB54   8  16   BCC $04:CB6F      ; Carry clear means no overlap.
04:CB56   8  16   JMP $CD6A         ; Tail into the player response on overlap.
```

### 04:CB59

Alternate contact

```asm
; Source    M   X   Instruction       Interpretation
04:CB59   8  16   LDA $0CC8
04:CB5C   8  16   BEQ $04:CB6F      ; Require an active record at $0CC8.
04:CB5E   8  16   LDA $0CF8
04:CB61   8  16   BNE $04:CB6F      ; Reject nonzero cooldown.
04:CB63   8  16   LDX #$0CC8
04:CB66   8  16   JSL $04CC5C       ; Check the alternate target.
04:CB6A   8  16   BCC $04:CB6F      ; Carry clear means no overlap.
04:CB6C   8  16   JMP $CE8F         ; Use the alternate response on overlap.
```

### 04:CB6F

No contact

```asm
; Source    M   X   Instruction       Interpretation
04:CB6F   8  16   SEP #$10
04:CB71   8   8   LDA #$00          ; Set Z and return with both widths eight.
04:CB73   8   8   RTL
```

### 02:D636

Submission margin

```asm
; Source    M   X   Instruction       Interpretation
02:D636   8   8   REP #$20
02:D638  16   8   SEC
02:D639  16   8   LDA $05
02:D63B  16   8   SBC $1E5D
02:D63E  16   8   CLC
02:D63F  16   8   ADC #$0020
02:D642  16   8   CMP #$0140
02:D645  16   8   BCS $02:D656      ; Skip outside camera-relative X in [-32,288).
02:D647  16   8   SEC
02:D648  16   8   LDA $08
02:D64A  16   8   SBC $1E60
02:D64D  16   8   CLC
02:D64E  16   8   ADC #$0020
02:D651  16   8   CMP #$0120
02:D654  16   8   BCC $02:D65B      ; Accept Y in [-32,256).
02:D656  16   8   SEP #$20
02:D658   8   8   STZ $0E           ; Clear +$0E without releasing the projectile.
02:D65A   8   8   RTL
```

### 02:D65B

Queue a visible record

```asm
; Source    M   X   Instruction       Interpretation
02:D65B  16   8   SEP #$20          ; Enter this SEP with word A.
02:D65D   8   8   LDA #$81
02:D65F   8   8   STA $0E           ; Mark the submission $81.
02:D661   8   8   SEP #$30
02:D663   8   8   LDX $12           ; Read queue selector.
02:D665   8   8   BPL $02:D669
02:D667   8   8   LDX #$0A          ; Negative selects fallback ten.
02:D669   8   8   JMP ($D66C,X)     ; Continue through the shared queue directory.
```

## Sources

- `docs/parity/native-code/x3/x3-actor-ganseki-carrier.md`
- `docs/enemies/native/review/X3-GansekiCarrier.md`
- `docs/parity/native-code/x3/x3-actor-helit.md`
- `docs/parity/native-code/x3/x3-service-04c0f7.md`
- `XSharp.Enemies.X3/Enemies/Functional/GansekiCarrier.cs`
- `XSharp.Enemies.X3/Enemies/Functional/GansekiCarrierShot.cs`
- `XSharp.Tests/X3GansekiCarrierReviewTests.cs`

## Open questions

- GansekiCarrierShot reproduces the lifetime and speed but tests one leading-edge map point. The ROM calls the shared terrain resolver and tests the full result byte. The periodic and impact requests are absent from this class's update and retirement paths. Other engine services and actual room output were not tested.
- GansekiCarrierAttachment tests a typed owner reference and uses six-tick frame arithmetic. The native controller reads status and mode from a raw address, changes selectors and waits for script bit seven. The effect of slot reuse, failed links and updates before initialization remains unmeasured.
- The two primary producers and the carrier signals are established statically. Shared field response internals, exceptional transitions, complete hit processing and simultaneous allocation outcomes remain outside this trace.
