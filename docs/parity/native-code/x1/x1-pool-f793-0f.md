# X1 — Anglerge linked volley and hostile $0F trajectory controller

X1 USA 1.0. The two type 3 owner records catalogued as Anglerge use ID $21. Owner action eight calls $82:B6A5 once and attempts four hostile $0F allocations. A single random route and descending sibling index select sixteen script starts. Waiting children test raw owner HP only off the exact $80 animation gate. Movement consumes a full duration byte and skips the last step. Both horizontal commands move left but use different transitions and records. The separate type 2 event $0F maps to the Sea Attacker spawner in XSharp.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Anglerge parent D, enemy pool | +$01 | 1 | Owner phase. Phase two dispatches actions and four handles death. | `82:AE13`, `82:AE77`, `82:AF83`, `82:AFBE` |
| Anglerge parent D, enemy pool | +$02 | 1 | Entrance offset, then active action. Eight leads to the volley. | `82:AE1C`, `82:AF85`, `82:AF97`, `82:B036`, `82:B078`, `82:AFF6` |
| Anglerge parent D, enemy pool | +$03 | 1 | Zero starts a volley, two selects recovery. | `82:AFDE`, `82:AFE9`, `82:AFF8`, `82:B038` |
| Anglerge parent D, enemy pool | +$0B | 1 | Placed as $80 or $82. Bit seven enables entrance. Bits 0..1 choose the action group. | `82:AE71`, `82:AEA6`, `82:B013` |
| Anglerge parent D, enemy pool | +$16 | 1 | Decision timer 20 or volley recovery 255. A full projectile pool still costs the recovery. | `82:B003`, `82:B00D`, `82:AFED`, `82:AFF2` |
| Anglerge parent D, enemy pool | +$27 | 1 | Raw owner HP goes from $40 initially to zero on the negative hit path. | `82:AE5D`, `82:AFC2`, `82:93E3` |
| Anglerge parent D, enemy pool | +$3A | 1 | Nonzero overrides the action with six. | `82:AE67`, `82:B064` |
| ROM, DBR $86 | $CBB6 | 12 | Owner choice bytes in groups of four. The two stage variants can produce action eight through indices three and ten. | `82:B033`, `82:B075` |
| ROM, DBR $86 | $CBCD | 8 | One table read per volley. Two entries yield zero, three yield two, two yield four and one yields six. | `82:B6AC` |
| ROM, DBR $86 | $CBD5 | 8 | Unsigned X,Y pairs by subtype 0..3. After Y correction the net offsets are (+57,+28), (+57,-10), (+45,+28), (+45,-10). | `82:B6E0`, `82:B6EC`, `82:B6F6` |
| Low WRAM | $0000 | 1 | Shared action byte during the owner loop, later reusable as Y sign scratch. | `82:B6AF`, `82:B6CD`, `82:822B` |
| Low WRAM | $0001 | 1 | Subtype counter from three down to zero during allocation. | `82:B6B4`, `82:B6D3`, `82:B6FE` |
| Current object direct page | +$00 | 1 | Activation byte. Allocation requires the word at +$00 to be zero. | `80:D4AB`, `82:835D`, `82:B6C5`, `82:83A5` |
| Current object direct page | +$01 | 1 | Phase word offset 0 setup, 2 active, 4 release. | `82:910A`, `82:9152`, `82:9123`, `82:93EA` |
| Current object direct page | +$02 | 1 | Initial route 0,2,4,6 from owner. $0C waits for launch, $08 fetches and $0A moves. | `82:B6D0`, `82:91BB`, `82:91F1`, `82:93B5`, `82:9387`, `82:939F` |
| Current object direct page | +$03 | 1 | Prior direction or launch marker saved before reading a new command. | `82:9273`, `82:928A`, `82:9381` |
| Current object direct page | +$04 | 3 | Fraction then little-endian X. Only the integer word is initialized at spawn. | `82:B6E9`, `82:820D`, `82:8211`, `82:821E` |
| Current object direct page | +$07 | 3 | Fraction then little-endian Y, with integer-only origin adjustments. | `82:B6F9`, `82:8223`, `82:8227`, `82:823A` |
| Current object direct page | +$0A | 1 | Hostile dispatch selector $0F. | `82:B6CA`, `80:D4F9` |
| Current object direct page | +$0B | 1 | Sibling index 3..0. One and three share the initial marker and collision record. | `82:B6D6`, `82:9189`, `82:91CF`, `82:93B7` |
| Current object direct page | +$0C | 2 | Absolute low RAM address of owner. Read during pending launch without verifying its ID. | `82:B6C0`, `82:93E1`, `82:93E3` |
| Current object direct page | +$0E | 1 | Tight visibility flag reset to zero or set to $81. Dispatch clears bit seven before processing. | `80:D4F7`, `82:80D6`, `82:80DD` |
| Current object direct page | +$0F | 1 | Animation gate. Both actions compare the entire byte to $80. | `82:938A`, `82:938C`, `82:93AD`, `82:93AF` |
| Current object direct page | +$11 | 1 | Status flags. Clear $0E mask on a surviving hit and OR back the saved bits on a zero attack result. | `82:916C`, `82:912C`, `82:9135` |
| Current object direct page | +$12 | 1 | Visibility queue offset initialized to zero. | `82:9176`, `82:80E1` |
| Current object direct page | +$16 | 1 | Animation group $33. | `82:9187` |
| Current object direct page | +$1A | 2 | Signed horizontal speed in 1/256 pixel units, added to position. | `82:917F`, `82:9286`, `82:9317`, `82:934B`, `82:937B`, `82:820F` |
| Current object direct page | +$1C | 2 | Signed vertical speed subtracted from position. Positive moves up. | `82:9181`, `82:9284`, `82:92CF`, `82:9319`, `82:934D`, `82:8225` |
| Current object direct page | +$20 | 2 | Collision record address in DBR $86. Launch, transition and moving phases install different records. | `82:919A`, `82:91AC`, `82:93C8`, `82:93D4`, `82:92BC`, `82:9307`, `82:933B`, `82:936F`, `82:9455`, `82:9461`, `82:946D`, `82:9479`, `82:9485` |
| Current object direct page | +$26 | 1 | Contact damage two. | `82:915A` |
| Current object direct page | +$27 | 1 | Starts at four. Raw zero skips collisions, masked zero following a weapon hit schedules release. | `82:9156`, `82:910F`, `82:9119`, `82:911B` |
| Current object direct page | +$28 | 1 | Initial response row one. | `82:915E` |
| Current object direct page | +$37 | 1 | Even byte offset into $86:C1B3. By subtype 0..3 the initial hex offsets for routes 0,2,4,6 are [0C,00,32,18], [58,4C,6E,64], [82,78,AE,8C] and [DA,D0,F0,E4]. | `82:91DD`, `82:91E3`, `82:91E7`, `82:91ED`, `82:9202`, `82:9208`, `82:920E`, `82:9214`, `82:9229`, `82:922F`, `82:9235`, `82:923B`, `82:9250`, `82:9256`, `82:925C`, `82:9262`, `82:9269`, `82:93A1`, `82:93A3` |
| Current object direct page | +$38 | 1 | Unmasked duration. Decrement before moving. A pair with duration one makes zero steps, zero wraps and allows 255. | `82:926E`, `82:9393`, `82:9395`, `82:911F` |
| Current object direct page | +$39 | 1 | Launch marker 7 or 8, then command 0..3. Default restores the old marker while applying horizontal speed. | `82:91A0`, `82:91B2`, `82:9271`, `82:9278`, `82:9383`, `82:93FB`, `82:943B` |
| Current object direct page | +$3A | 2 | Saved X during release. | `82:93F3`, `82:942C` |
| Current object direct page | +$3C | 2 | Saved Y during release. | `82:93F7`, `82:9430` |
| Current object direct page | +$3F | 1 | Saved bits one through three. | `82:9172`, `82:9131` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F7B1` | `3F F8` | `80` | `80:F83F` | `80:D4FD` | Hostile $0F at $F793 + 2*$0F. This pool has no direct stage family. |
| `80:F935` | `6C FA` | `80` | `80:FA6C` | `80:D55A` | Enemy $21 at $F8F3 + $42. Stage 01 placements 19 and 33 carry $80 and $82. |
| `82:AE16` | `1C AE` | `82` | `82:AE1C` | `82:AE13` | Owner phase offset $00, stride two in program bank $82. |
| `82:AE18` | `91 AF` | `82` | `82:AF91` | `82:AE13` | Owner phase offset $02, stride two in program bank $82. |
| `82:AE1A` | `42 B3` | `82` | `82:B342` | `82:AE13` | Owner phase offset $04, stride two in program bank $82. |
| `82:AFD4` | `FB AF` | `82` | `82:AFFB` | `82:AF99` | Owner action offset $00, stride two in program bank $82. |
| `82:AFD6` | `3B B1` | `82` | `82:B13B` | `82:AF99` | Owner action offset $02, stride two in program bank $82. |
| `82:AFD8` | `7B B0` | `82` | `82:B07B` | `82:AF99` | Owner action offset $04, stride two in program bank $82. |
| `82:AFDA` | `7B B0` | `82` | `82:B07B` | `82:AF99` | Owner action offset $06, stride two in program bank $82. |
| `82:AFDC` | `DE AF` | `82` | `82:AFDE` | `82:AF99` | Owner action offset $08, stride two in program bank $82. |
| `82:AFE3` | `E7 AF` | `82` | `82:AFE7` | `82:AFE0` | Volley substate offset $00, stride two in program bank $82. |
| `82:AFE5` | `F2 AF` | `82` | `82:AFF2` | `82:AFE0` | Volley substate offset $02, stride two in program bank $82. |
| `82:AE21` | `29 AE` | `82` | `82:AE29` | `82:AE1E` | Owner entrance offset $00, stride two in program bank $82. |
| `82:AE23` | `C4 AE` | `82` | `82:AEC4` | `82:AE1E` | Owner entrance offset $02, stride two in program bank $82. |
| `82:AE25` | `54 AF` | `82` | `82:AF54` | `82:AE1E` | Owner entrance offset $04, stride two in program bank $82. |
| `82:AE27` | `3C AF` | `82` | `82:AF3C` | `82:AE1E` | Owner entrance offset $06, stride two in program bank $82. |
| `82:914A` | `50 91` | `82` | `82:9150` | `82:910C` | Projectile phase offset $00, stride two in program bank $82. |
| `82:914C` | `BB 91` | `82` | `82:91BB` | `82:910C` | Projectile phase offset $02, stride two in program bank $82. |
| `82:914E` | `EF 93` | `82` | `82:93EF` | `82:910C` | Projectile phase offset $04, stride two in program bank $82. |
| `82:91C1` | `CF 91` | `82` | `82:91CF` | `82:91BD` | Projectile action offset $00, stride two in program bank $82. |
| `82:91C3` | `F4 91` | `82` | `82:91F4` | `82:91BD` | Projectile action offset $02, stride two in program bank $82. |
| `82:91C5` | `1B 92` | `82` | `82:921B` | `82:91BD` | Projectile action offset $04, stride two in program bank $82. |
| `82:91C7` | `42 92` | `82` | `82:9242` | `82:91BD` | Projectile action offset $06, stride two in program bank $82. |
| `82:91C9` | `69 92` | `82` | `82:9269` | `82:91BD` | Projectile action offset $08, stride two in program bank $82. |
| `82:91CB` | `8A 93` | `82` | `82:938A` | `82:91BD` | Projectile action offset $0A, stride two in program bank $82. |
| `82:91CD` | `AD 93` | `82` | `82:93AD` | `82:91BD` | Projectile action offset $0C, stride two in program bank $82. |
| `82:9198` | `6D C1` | `86` | `86:C16D` | `82:9197` | Collision descriptor word assigned to +$20. DBR $86, five-byte record spacing. |
| `82:91AA` | `72 C1` | `86` | `86:C172` | `82:91A9` | Collision descriptor word assigned to +$20. DBR $86, five-byte record spacing. |
| `82:93C6` | `77 C1` | `86` | `86:C177` | `82:93C5` | Collision descriptor word assigned to +$20. DBR $86, five-byte record spacing. |
| `82:93D2` | `7C C1` | `86` | `86:C17C` | `82:93D1` | Collision descriptor word assigned to +$20. DBR $86, five-byte record spacing. |
| `82:92BA` | `81 C1` | `86` | `86:C181` | `82:92B9` | Collision descriptor word assigned to +$20. DBR $86, five-byte record spacing. |
| `82:9305` | `86 C1` | `86` | `86:C186` | `82:9304` | Collision descriptor word assigned to +$20. DBR $86, five-byte record spacing. |
| `82:9339` | `8B C1` | `86` | `86:C18B` | `82:9338` | Collision descriptor word assigned to +$20. DBR $86, five-byte record spacing. |
| `82:936D` | `90 C1` | `86` | `86:C190` | `82:936C` | Collision descriptor word assigned to +$20. DBR $86, five-byte record spacing. |
| `82:9453` | `9A C1` | `86` | `86:C19A` | `82:9452` | Collision descriptor word assigned to +$20. DBR $86, five-byte record spacing. |
| `82:945F` | `9F C1` | `86` | `86:C19F` | `82:945E` | Collision descriptor word assigned to +$20. DBR $86, five-byte record spacing. |
| `82:946B` | `A4 C1` | `86` | `86:C1A4` | `82:946A` | Collision descriptor word assigned to +$20. DBR $86, five-byte record spacing. |
| `82:9477` | `A9 C1` | `86` | `86:C1A9` | `82:9476` | Collision descriptor word assigned to +$20. DBR $86, five-byte record spacing. |
| `82:9483` | `AE C1` | `86` | `86:C1AE` | `82:9482` | Collision descriptor word assigned to +$20. DBR $86, five-byte record spacing. |
| `82:B034` | `B6 CB` | `86` | `86:CBB6` | `82:B033` | Owner action choice via absolute indexed operand and DBR $86. |
| `82:B076` | `B6 CB` | `86` | `86:CBB6` | `82:B075` | Alternate action choice via absolute indexed operand and DBR $86. |
| `82:B6AD` | `CD CB` | `86` | `86:CBCD` | `82:B6AC` | Volley route via absolute indexed operand and DBR $86. |
| `82:B6E1` | `D5 CB` | `86` | `86:CBD5` | `82:B6E0` | Subtype X delta via absolute indexed operand and DBR $86. |
| `82:B6ED` | `D6 CB` | `86` | `86:CBD6` | `82:B6EC` | Subtype Y delta before subtracting 32 via absolute indexed operand and DBR $86. |
| `82:926C` | `B3 C1` | `86` | `86:C1B3` | `82:926B` | Duration via absolute indexed operand and DBR $86. |
| `82:9276` | `B3 C1` | `86` | `86:C1B3` | `82:9275` | Command at cursor plus one via absolute indexed operand and DBR $86. |
| `82:80EA` | `0B 81` | `82` | `82:810B` | `82:80E7` | First program-bank word of the visibility dispatch. |
| `80:D4B0` | `E9 D4` | `80` | `80:D4E9` | `80:D4AF` | Invoke the local dispatcher. |
| `80:F840` | `0A 91 82` | encoded | `82:910A` | `80:F83F` | Call $82:910A with M8 X8 and D pointing at the hostile slot. |
| `80:D50D` | `46 D5` | `80` | `80:D546` | `80:D50C` | Dispatch the parent through its own table. |
| `80:FA6D` | `11 AE 82` | encoded | `82:AE11` | `80:FA6C` | Call the owner routine in bank $82. |
| `82:AFA3` | `C1 B7` | `82` | `82:B7C1` | `82:AFA2` | Run the prior hit follow-up. |
| `82:AFA6` | `43 9B 84` | encoded | `84:9B43` | `82:AFA5` | Check owner against attack slots. |
| `82:AFB8` | `A2 B7` | `82` | `82:B7A2` | `82:AFB7` | Process the positive hit result. |
| `82:AFD1` | `03 9B 84` | encoded | `84:9B03` | `82:AFD0` | Tail-call the player contact routine. |
| `82:B007` | `6E 80 82` | encoded | `82:806E` | `82:B006` | Test the same extended window used by the projectile. |
| `82:B028` | `86 90 84` | encoded | `84:9086` | `82:B027` | Obtain a random byte with caller status restored. |
| `82:B047` | `71 B0` | `82` | `82:B071` | `82:B046` | At repeat two select the neighboring entry. |
| `82:B062` | `71 B0` | `82` | `82:B071` | `82:B061` | Toggle the low index bit for the alternate. |
| `82:AFF0` | `A5 B6` | `82` | `82:B6A5` | `82:AFEF` | Tail-jump into the projectile producer, returning directly to $AF9C. |
| `82:AE46` | `DB B7` | `82` | `82:B7DB` | `82:AE45` | Run owner setup. |
| `82:AE49` | `7D B6` | `82` | `82:B67D` | `82:AE48` | Call the next owner setup routine. |
| `82:AE4C` | `06 B7` | `82` | `82:B706` | `82:AE4B` | Call the first linked setup. |
| `82:AE4F` | `31 B7` | `82` | `82:B731` | `82:AE4E` | Call the next linked setup. |
| `82:AEBF` | `0D B4` | `82` | `82:B40D` | `82:AEBE` | Run the shared entrance helper. |
| `82:AEC7` | `0D B4` | `82` | `82:B40D` | `82:AEC6` | Call the entrance helper with A16. |
| `82:AF32` | `33 A3 84` | encoded | `84:A333` | `82:AF31` | Request the transition with argument $3C. |
| `82:AF38` | `A2 88 80` | encoded | `80:88A2` | `82:AF37` | Issue a control request with argument $30. |
| `82:AF55` | `59 B7` | `82` | `82:B759` | `82:AF54` | Run the first entrance update. |
| `82:AF58` | `2F B8` | `82` | `82:B82F` | `82:AF57` | Run the second setup update. |
| `82:AF8E` | `0D B4` | `82` | `82:B40D` | `82:AF8D` | Call the entrance helper with A16. |
| `82:B6A6` | `86 90 84` | encoded | `84:9086` | `82:B6A5` | Advance the shared random state once. |
| `82:B6B8` | `58 83 82` | encoded | `82:8358` | `82:B6B7` | Request a hostile slot. First entry X8, retries X16. The helper sets both widths before the first index operation and returns M8 X16. |
| `82:9114` | `43 9B 84` | encoded | `84:9B43` | `82:9113` | Check player attacks against this object. |
| `82:9126` | `3B 91` | `82` | `82:913B` | `82:9125` | Skip contact and continue to visibility. |
| `82:912F` | `3B 91` | `82` | `82:913B` | `82:912E` | Skip player contact this tick. |
| `82:9138` | `03 9B 84` | encoded | `84:9B03` | `82:9137` | Check player contact. |
| `82:913C` | `B4 80 82` | encoded | `82:80B4` | `82:913B` | Refresh visibility using the tighter window. |
| `82:9140` | `6E 80 82` | encoded | `82:806E` | `82:913F` | Test the extended window. |
| `82:9146` | `A3 83 82` | encoded | `82:83A3` | `82:9145` | Reset on an out-of-range coordinate. |
| `82:91A5` | `B6 91` | `82` | `82:91B6` | `82:91A4` | Join selector setup with A=1. |
| `82:91B7` | `07 8F 84` | encoded | `84:8F07` | `82:91B6` | Install the requested animation. |
| `82:927D` | `C3 92` | `82` | `82:92C3` | `82:927C` | Decode the other commands. |
| `82:9291` | `8A 94` | `82` | `82:948A` | `82:9290` | Shift by (-19,-18) pixels. |
| `82:9294` | `B1 92` | `82` | `82:92B1` | `82:9293` | Join the upward setup. |
| `82:929B` | `9F 94` | `82` | `82:949F` | `82:929A` | Shift by (-17,+17). |
| `82:929E` | `B1 92` | `82` | `82:92B1` | `82:929D` | Join the upward setup. |
| `82:92A5` | `B4 94` | `82` | `82:94B4` | `82:92A4` | Shift by (-6,+13). |
| `82:92A8` | `B1 92` | `82` | `82:92B1` | `82:92A7` | Join the upward setup. |
| `82:92AF` | `C9 94` | `82` | `82:94C9` | `82:92AE` | Shift by (-6,-14). |
| `82:92B4` | `07 8F 84` | encoded | `84:8F07` | `82:92B3` | Install selector nine. |
| `82:92C1` | `85 93` | `82` | `82:9385` | `82:92C0` | Enter action ten. |
| `82:92C8` | `0E 93` | `82` | `82:930E` | `82:92C7` | Continue decoding. |
| `82:92DC` | `9F 94` | `82` | `82:949F` | `82:92DB` | Shift by (-17,+17). |
| `82:92DF` | `FC 92` | `82` | `82:92FC` | `82:92DE` | Join the downward setup. |
| `82:92E6` | `DE 94` | `82` | `82:94DE` | `82:92E5` | Shift by (-19,-20). |
| `82:92E9` | `FC 92` | `82` | `82:92FC` | `82:92E8` | Join the downward setup. |
| `82:92F0` | `B4 94` | `82` | `82:94B4` | `82:92EF` | Shift by (-6,+13). |
| `82:92F3` | `FC 92` | `82` | `82:92FC` | `82:92F2` | Join the downward setup. |
| `82:92FA` | `C9 94` | `82` | `82:94C9` | `82:92F9` | Shift by (-6,-14). |
| `82:92FF` | `07 8F 84` | encoded | `84:8F07` | `82:92FE` | Install selector $0B. |
| `82:930C` | `85 93` | `82` | `82:9385` | `82:930B` | Enter action ten. |
| `82:9324` | `9F 94` | `82` | `82:949F` | `82:9323` | Shift by (-17,+17). |
| `82:9327` | `30 93` | `82` | `82:9330` | `82:9326` | Enter the common command-two setup. |
| `82:932E` | `F3 94` | `82` | `82:94F3` | `82:932D` | Shift by (-22,+22). |
| `82:9333` | `07 8F 84` | encoded | `84:8F07` | `82:9332` | Install selector $0C. |
| `82:9340` | `85 93` | `82` | `82:9385` | `82:933F` | Enter action ten. |
| `82:9358` | `08 95` | `82` | `82:9508` | `82:9357` | Shift by (-14,-21). |
| `82:935B` | `64 93` | `82` | `82:9364` | `82:935A` | Enter the common command-three setup. |
| `82:9362` | `08 95` | `82` | `82:9508` | `82:9361` | Shift by (-14,-21). |
| `82:9367` | `07 8F 84` | encoded | `84:8F07` | `82:9366` | Install selector $0A. |
| `82:9374` | `85 93` | `82` | `82:9385` | `82:9373` | Enter action ten. |
| `82:9391` | `3B 94` | `82` | `82:943B` | `82:9390` | Refresh the collision record before the countdown. |
| `82:9398` | `0A 82 82` | encoded | `82:820A` | `82:9397` | Integrate one horizontal and vertical step. |
| `82:93A6` | `AC 93` | `82` | `82:93AC` | `82:93A5` | Return without testing for a sentinel. |
| `82:93A9` | `EA 8E 84` | encoded | `84:8EEA` | `82:93A8` | Advance animation alone. Duration and cursor stay fixed. |
| `82:93CD` | `EC 93` | `82` | `82:93EC` | `82:93CC` | Return without checking the owner. |
| `82:93D9` | `EC 93` | `82` | `82:93EC` | `82:93D8` | Return without checking the owner. |
| `82:93DC` | `EA 8E 84` | encoded | `84:8EEA` | `82:93DB` | Advance animation before reading the link. |
| `82:9409` | `20 94` | `82` | `82:9420` | `82:9408` | Other markers leave the origin untouched. |
| `82:940C` | `08 95` | `82` | `82:9508` | `82:940B` | Apply the $9508 displacement. |
| `82:940F` | `20 94` | `82` | `82:9420` | `82:940E` | Join the effect requests. |
| `82:9412` | `F3 94` | `82` | `82:94F3` | `82:9411` | Apply the $94F3 displacement. |
| `82:9415` | `20 94` | `82` | `82:9420` | `82:9414` | Join the effect requests. |
| `82:9418` | `F3 94` | `82` | `82:94F3` | `82:9417` | Apply the $94F3 displacement. |
| `82:941B` | `20 94` | `82` | `82:9420` | `82:941A` | Join the effect requests. |
| `82:941E` | `DE 94` | `82` | `82:94DE` | `82:941D` | Direction three shifts by (-19,-20). |
| `82:9421` | `AB A4 84` | encoded | `84:A4AB` | `82:9420` | Request effects at the adjusted coordinates. |
| `82:9427` | `7F A3 84` | encoded | `84:A37F` | `82:9426` | Pass one to the random outcome selector. |
| `82:9437` | `A3 83 82` | encoded | `82:83A3` | `82:9436` | Clear the slot header. |
| `82:944E` | `89 94` | `82` | `82:9489` | `82:944D` | Otherwise preserve the previous descriptor. |
| `82:945A` | `89 94` | `82` | `82:9489` | `82:9459` | Return via $9489. |
| `82:9466` | `89 94` | `82` | `82:9489` | `82:9465` | Return via $9489. |
| `82:9472` | `89 94` | `82` | `82:9489` | `82:9471` | Return via $9489. |
| `82:947E` | `89 94` | `82` | `82:9489` | `82:947D` | Return via $9489. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:801B

Reset data bank.

```asm
; Source    M   X   Instruction       Interpretation
80:801B   8   8   LDA #$86          ; Load $86 for absolute table accesses.
80:801D   8   8   PHA
80:801E   8   8   PLB               ; Install DBR. Program-bank jump tables use their own bank.
```

### 80:D4A3

Visit eight hostile slots.

```asm
; Source    M   X   Instruction       Interpretation
80:D4A3   8   8   REP #$20
80:D4A5  16   8   LDA #$1428        ; First slot at $1428.
80:D4A8  16   8   TCD
80:D4A9  16   8   SEP #$30          ; Narrow both registers for object logic.
80:D4AB   8   8   LDA $00
80:D4AD   8   8   BEQ $80:D4B2      ; Skip inactive slot.
80:D4AF   8   8   JSR $D4E9         ; Invoke the local dispatcher.
80:D4B2   8   8   REP #$21          ; Widen A and clear carry.
80:D4B4  16   8   TDC
80:D4B5  16   8   ADC #$0040        ; Advance by $40.
80:D4B8  16   8   CMP #$1628
80:D4BB  16   8   BCC $80:D4A8      ; Stop before $1628.
80:D4BD  16   8   SEP #$30
80:D4BF   8   8   RTS
```

### 80:D4E9

Dispatch hostile ID.

```asm
; Source    M   X   Instruction       Interpretation
80:D4E9   8   8   REP #$20
80:D4EB  16   8   LDA $05
80:D4ED  16   8   STA $22           ; Snapshot integer X.
80:D4EF  16   8   LDA $08
80:D4F1  16   8   STA $24           ; Snapshot integer Y.
80:D4F3  16   8   SEP #$20
80:D4F5   8   8   LDA #$80
80:D4F7   8   8   TRB $0E           ; Clear flag $80 before logic.
80:D4F9   8   8   LDA $0A           ; Load the hostile ID.
80:D4FB   8   8   ASL A
80:D4FC   8   8   TAX
80:D4FD   8   8   JMP ($F793,X)     ; Double the ID in byte mode for a program-bank word.
```

### 80:F83F

Long-call bridge for hostile $0F.

```asm
; Source    M   X   Instruction       Interpretation
80:F83F   8   8   JSL $82910A       ; Call $82:910A with M8 X8 and D pointing at the hostile slot.
80:F843   8   8   RTS               ; Return to the pool scan after RTL.
```

### 80:D500

Visit the separate enemy slots.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20
80:D502  16   8   LDA #$0E68        ; Start at $0E68.
80:D505  16   8   TCD
80:D506  16   8   SEP #$30          ; Use byte A and index for family 3.
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F      ; Skip empty slots.
80:D50C   8   8   JSR $D546         ; Dispatch the parent through its own table.
80:D50F   8   8   REP #$21
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040
80:D515  16   8   CMP #$1228
80:D518  16   8   BCC $80:D505      ; Advance $40 bytes until $1228.
80:D51A  16   8   SEP #$30
80:D51C   8   8   RTS
```

### 80:D546

Read the parent ID.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24
80:D550  16   8   SEP #$20
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E
80:D556   8   8   LDA $0A           ; Enemy selector $21 uses doubled index $42.
80:D558   8   8   ASL A
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Program-bank word at $80:F935.
```

### 80:FA6C

Enemy bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FA6C   8   8   JSL $82AE11       ; Call the owner routine in bank $82.
80:FA70   8   8   RTS               ; Return after its RTL.
```

### 82:AE11

Parent phase dispatch.

```asm
; Source    M   X   Instruction       Interpretation
82:AE11   8   8   LDX $01
82:AE13   8   8   JMP ($AE16,X)     ; Index the owner phase with the raw even byte.
```

### 82:AF91

Parent action dispatch and hit test.

```asm
; Source    M   X   Instruction       Interpretation
82:AF91   8   8   DEC $3B
82:AF93   8   8   BPL $82:AF97      ; Clamp a negative countdown to zero.
82:AF95   8   8   STZ $3B
82:AF97   8   8   LDX $02
82:AF99   8   8   JSR ($AFD4,X)     ; Call a program-bank action word. Offset eight enters the volley.
82:AF9C   8   8   LDA $2A
82:AF9E   8   8   BEQ $82:AFA5      ; Skip the follow-up when the owner latch is clear.
82:AFA0   8   8   STZ $2A
82:AFA2   8   8   JSR $B7C1         ; Run the prior hit follow-up.
82:AFA5   8   8   JSL $849B43       ; Check owner against attack slots.
82:AFA9   8   8   BEQ $82:AFC4      ; No hit skips both outcomes.
82:AFAB   8   8   BMI $82:AFBC      ; Negative result takes the owner death path.
82:AFAD   8   8   INC $2A
82:AFAF   8   8   LDA #$0A
82:AFB1   8   8   STA $3D
82:AFB3   8   8   LDA #$05
82:AFB5   8   8   STA $28           ; Temporarily select row five.
82:AFB7   8   8   JSR $B7A2         ; Process the positive hit result.
82:AFBA   8   8   BRA $82:AFC4      ; Rejoin the timer.
```

### 82:AFBC

Owner death signal to linked children.

```asm
; Source    M   X   Instruction       Interpretation
82:AFBC   8   8   LDA #$04
82:AFBE   8   8   STA $01           ; Schedule owner death.
82:AFC0   8   8   STZ $03
82:AFC2   8   8   STZ $27           ; Clear the byte checked by waiting children.
82:AFC4   8   8   LDA $3D
82:AFC6   8   8   BEQ $82:AFD0      ; Skip a zero timer.
82:AFC8   8   8   DEC $3D
82:AFCA   8   8   BNE $82:AFD0      ; Leave the row alone until expiry.
82:AFCC   8   8   LDA #$01
82:AFCE   8   8   STA $28           ; Restore row one.
82:AFD0   8   8   JML $849B03       ; Tail-call the player contact routine.
```

### 82:AFFB

Start the parent decision delay.

```asm
; Source    M   X   Instruction       Interpretation
82:AFFB   8   8   LDX $03
82:AFFD   8   8   BNE $82:B006      ; Nonzero latch checks the camera.
82:AFFF   8   8   INC $03
82:B001   8   8   LDA #$14
82:B003   8   8   STA $16           ; Set twenty ticks and return without decrement.
82:B005   8   8   RTS
```

### 82:B006

Pause the delay outside the camera bounds.

```asm
; Source    M   X   Instruction       Interpretation
82:B006   8   8   JSL $82806E       ; Test the same extended window used by the projectile.
82:B00A   8   8   BCC $82:B00D      ; Continue only if carry is clear.
82:B00C   8   8   RTS
```

### 82:B00D

Choose the owner action.

```asm
; Source    M   X   Instruction       Interpretation
82:B00D   8   8   DEC $16
82:B00F   8   8   BNE $82:B070      ; Act only on expiry.
82:B011   8   8   REP #$21
82:B013  16   8   LDA $0B
82:B015  16   8   AND #$0003        ; Start at four times the low two bits of owner +$0B.
82:B018  16   8   ASL A
82:B019  16   8   ASL A
82:B01A  16   8   TAX
82:B01B  16   8   LDA $05
82:B01D  16   8   ADC #$FFC0        ; Compute owner X minus 64 with carry clear from the masked shifts.
82:B020  16   8   CMP $0BAD
82:B023  16   8   BCC $82:B027      ; Keep the first pair if the result is below player X. Otherwise add two.
82:B025  16   8   INX
82:B026  16   8   INX
82:B027  16   8   JSL $849086       ; Obtain a random byte with caller status restored.
82:B02B  16   8   AND #$0003
82:B02E  16   8   BEQ $82:B031      ; A zero low pair selects the first entry. Other draws increment X.
82:B030  16   8   INX
82:B031  16   8   SEP #$20
82:B033   8   8   LDA $CBB6,X       ; Read one action byte. For owner variants zero and two, indices three and ten respectively can yield $08.
82:B036   8   8   STA $02
82:B038   8   8   STZ $03           ; Reset the action latch.
82:B03A   8   8   CMP $18
82:B03C   8   8   BNE $82:B049      ; A changed action clears the repeat count.
82:B03E   8   8   INC $19
82:B040   8   8   LDA $19
82:B042   8   8   CMP #$02
82:B044   8   8   BCC $82:B04B      ; Retain the first repeat.
82:B046   8   8   JSR $B071         ; At repeat two select the neighboring entry.
82:B049   8   8   STZ $19
82:B04B   8   8   LDA $02
82:B04D   8   8   CMP #$02
82:B04F   8   8   BNE $82:B064      ; Only action two has the extra eligibility test.
82:B051   8   8   LDA $29
82:B053   8   8   BEQ $82:B061      ; A zero owner field selects the alternate.
82:B055   8   8   BIT $1F2C
82:B058   8   8   BVS $82:B061      ; An occupied global bit also selects the alternate.
82:B05A   8   8   LDA #$40
82:B05C   8   8   TSB $1F2C
82:B05F   8   8   BRA $82:B064      ; Rejoin the final override.
```

### 82:B061

Finalize the choice.

```asm
; Source    M   X   Instruction       Interpretation
82:B061   8   8   JSR $B071         ; Toggle the low index bit for the alternate.
82:B064   8   8   LDA $3A
82:B066   8   8   BEQ $82:B06C      ; Zero keeps the selection.
82:B068   8   8   LDA #$06
82:B06A   8   8   STA $02           ; Otherwise force action six, overriding a possible volley.
82:B06C   8   8   LDA $02
82:B06E   8   8   STA $18           ; Cache the final action.
82:B070   8   8   RTS
```

### 82:B071

Alternate action.

```asm
; Source    M   X   Instruction       Interpretation
82:B071   8   8   TXA
82:B072   8   8   EOR #$01          ; Toggle only bit zero.
82:B074   8   8   TAX
82:B075   8   8   LDA $CBB6,X       ; Read the opposite action of this pair.
82:B078   8   8   STA $02           ; Replace the action.
82:B07A   8   8   RTS
```

### 82:AFDE

Owner action eight.

```asm
; Source    M   X   Instruction       Interpretation
82:AFDE   8   8   LDX $03
82:AFE0   8   8   JMP ($AFE3,X)     ; Index by +$03, initially zero.
```

### 82:AFE7

Launch once.

```asm
; Source    M   X   Instruction       Interpretation
82:AFE7   8   8   LDA #$02
82:AFE9   8   8   STA $03           ; Set substate two before allocating.
82:AFEB   8   8   LDA #$FF
82:AFED   8   8   STA $16           ; Initialize the wait to $FF even if allocation fails.
82:AFEF   8   8   JMP $B6A5         ; Tail-jump into the projectile producer, returning directly to $AF9C.
```

### 82:AFF2

Owner recovery.

```asm
; Source    M   X   Instruction       Interpretation
82:AFF2   8   8   DEC $16           ; Decrement only on subsequent visits.
82:AFF4   8   8   BNE $82:AFFA      ; Wait until zero.
82:AFF6   8   8   STZ $02           ; Reset action and latch, allowing a new decision cycle.
82:AFF8   8   8   STZ $03
82:AFFA   8   8   RTS
```

### 82:AE1C

Owner phase zero.

```asm
; Source    M   X   Instruction       Interpretation
82:AE1C   8   8   LDX $02
82:AE1E   8   8   JMP ($AE21,X)     ; Dispatch entrance by the initial action byte.
```

### 82:AE29

Owner setup.

```asm
; Source    M   X   Instruction       Interpretation
82:AE29   8   8   PHB               ; Save DBR around a block move.
82:AE2A   8   8   REP #$31
82:AE2C  16  16   LDA #$CBAA
82:AE2F  16  16   STA $20
82:AE31  16  16   LDX #$CB74
82:AE34  16  16   LDY #$0AA1
82:AE37  16  16   LDA #$000D
82:AE3A  16  16   MVN $86,$00
82:AE3D  16  16   LDA #$012C
82:AE40  16  16   STA $3B
82:AE42  16  16   SEP #$30
82:AE44   8   8   PLB               ; Restore the original data bank.
82:AE45   8   8   JSR $B7DB         ; Run owner setup.
82:AE48   8   8   JSR $B67D         ; Call the next owner setup routine.
82:AE4B   8   8   JSR $B706         ; Call the first linked setup.
82:AE4E   8   8   JSR $B731         ; Call the next linked setup.
82:AE51   8   8   LDA #$01
82:AE53   8   8   STA $0E
82:AE55   8   8   STZ $11
82:AE57   8   8   LDA #$04
82:AE59   8   8   STA $26
82:AE5B   8   8   LDA #$40
82:AE5D   8   8   STA $27           ; Store 64 HP before launch can occur.
82:AE5F   8   8   STA $29
82:AE61   8   8   LDA #$07
82:AE63   8   8   STA $28
82:AE65   8   8   STZ $2C
82:AE67   8   8   STZ $3A           ; Clear the forced-action latch.
82:AE69   8   8   STZ $2A
82:AE6B   8   8   STZ $19
82:AE6D   8   8   LDA #$FF
82:AE6F   8   8   STA $18
82:AE71   8   8   LDA $0B
82:AE73   8   8   BMI $82:AE7A      ; Both stage placements have bit seven set and take the longer entrance.
82:AE75   8   8   LDA #$02
82:AE77   8   8   STA $01           ; Otherwise go straight to the active phase.
82:AE79   8   8   RTL
```

### 82:AE7A

High-bit owner entrance.

```asm
; Source    M   X   Instruction       Interpretation
82:AE7A   8   8   LDA #$02
82:AE7C   8   8   STA $02           ; Enter step two.
82:AE7E   8   8   STA $0BA1
82:AE81   8   8   REP #$31
82:AE83  16  16   LDX $1A
82:AE85  16  16   LDA $0008,X
82:AE88  16  16   ADC #$0050
82:AE8B  16  16   STA $0008,X       ; Offset the first linked Y by 80.
82:AE8E  16  16   LDX $1C
82:AE90  16  16   LDA $0008,X
82:AE93  16  16   CLC
82:AE94  16  16   ADC #$0050
82:AE97  16  16   STA $0008,X       ; Apply the same shift to the second link.
82:AE9A  16  16   LDX $0F
82:AE9C  16  16   LDA $0008,X
82:AE9F  16  16   CLC
82:AEA0  16  16   ADC #$0050
82:AEA3  16  16   STA $0008,X       ; Apply it to the third link.
82:AEA6  16  16   LDA $0B
82:AEA8  16  16   AND #$007F        ; Mask off bit seven for the word lookups.
82:AEAB  16  16   ASL A
82:AEAC  16  16   TAX
82:AEAD  16  16   LDA $CBEC,X
82:AEB0  16  16   STA $1F28         ; Store the first setup value.
82:AEB3  16  16   LDA $CBF2,X
82:AEB6  16  16   STA $1F2A         ; Store its counterpart.
82:AEB9  16  16   LDA #$0050
82:AEBC  16  16   STA $34           ; Start with offset 80.
82:AEBE  16  16   JSR $B40D         ; Run the shared entrance helper.
82:AEC1  16  16   SEP #$30          ; Restore byte widths.
82:AEC3   8   8   RTL
```

### 82:AEC4

Check camera against owner X minus 288.

```asm
; Source    M   X   Instruction       Interpretation
82:AEC4   8   8   REP #$20
82:AEC6  16   8   JSR $B40D         ; Call the entrance helper with A16.
82:AEC9  16   8   LDA $05
82:AECB  16   8   CLC
82:AECC  16   8   ADC #$FEE0
82:AECF  16   8   CMP $1E4D
82:AED2  16   8   BCC $82:AEDE      ; Continue if the threshold is below camera X.
82:AED4  16   8   LDX #$00
82:AED6  16   8   STX $0BA1
82:AED9  16   8   LDX #$06
82:AEDB  16   8   STX $02           ; Otherwise go to step six.
82:AEDD  16   8   RTL
```

### 82:AEDE

Wait for the camera and store bounds.

```asm
; Source    M   X   Instruction       Interpretation
82:AEDE  16   8   LDA $05
82:AEE0  16   8   CLC
82:AEE1  16   8   ADC #$FF00
82:AEE4  16   8   CMP $1E4D
82:AEE7  16   8   BCS $82:AF3B      ; Return through RTL if camera X has not passed owner X minus 256.
82:AEE9  16   8   LDA $1E5E
82:AEEC  16   8   STA $7FD61A       ; Preserve four original camera words in long WRAM.
82:AEF0  16   8   LDA $1E60
82:AEF3  16   8   STA $7FD61C
82:AEF7  16   8   LDA $1E68
82:AEFA  16   8   STA $7FD61E
82:AEFE  16   8   LDA $1E6E
82:AF01  16   8   STA $7FD620
82:AF05  16   8   LDA $05
82:AF07  16   8   CLC
82:AF08  16   8   ADC #$FF60
82:AF0B  16   8   STA $1E5E         ; Begin installing owner-relative bounds.
82:AF0E  16   8   LDA $05
82:AF10  16   8   CLC
82:AF11  16   8   ADC #$FF70
82:AF14  16   8   STA $1E60
82:AF17  16   8   LDA $08
82:AF19  16   8   CLC
82:AF1A  16   8   ADC #$FF30
82:AF1D  16   8   STA $1E68
82:AF20  16   8   LDA $08
82:AF22  16   8   CLC
82:AF23  16   8   ADC #$FF80
82:AF26  16   8   STA $1E6E
82:AF29  16   8   SEP #$20
82:AF2B   8   8   LDA #$04
82:AF2D   8   8   STA $02           ; Enter step four.
82:AF2F   8   8   LDA #$3C
82:AF31   8   8   JSL $84A333       ; Request the transition with argument $3C.
82:AF35   8   8   LDA #$30
82:AF37   8   8   JSL $8088A2       ; Issue a control request with argument $30.
82:AF3B   8   8   RTL
```

### 82:AF3C

Recheck after entering step six.

```asm
; Source    M   X   Instruction       Interpretation
82:AF3C   8   8   REP #$21
82:AF3E  16   8   LDA $05
82:AF40  16   8   ADC #$FEE0
82:AF43  16   8   CMP $1E4D
82:AF46  16   8   SEP #$20
82:AF48   8   8   BCS $82:AF53      ; Wait until camera X exceeds owner X minus 288.
82:AF4A   8   8   LDA #$02
82:AF4C   8   8   STA $02           ; Return to step two.
82:AF4E   8   8   LDA #$02
82:AF50   8   8   STA $0BA1
82:AF53   8   8   RTL
```

### 82:AF54

Complete the entrance.

```asm
; Source    M   X   Instruction       Interpretation
82:AF54   8   8   JSR $B759         ; Run the first entrance update.
82:AF57   8   8   JSR $B82F         ; Run the second setup update.
82:AF5A   8   8   REP #$20
82:AF5C  16   8   LDA $33
82:AF5E  16   8   SEC
82:AF5F  16   8   SBC #$0108        ; Reduce the offset by $0108 in fixed point.
82:AF62  16   8   STA $33
82:AF64  16   8   SEP #$20
82:AF66   8   8   LDA $35
82:AF68   8   8   SBC #$00
82:AF6A   8   8   STA $35
82:AF6C   8   8   BPL $82:AF8B      ; While nonnegative, stay in entrance.
82:AF6E   8   8   REP #$10
82:AF70   8  16   LDX $1A
82:AF72   8  16   LDA $08
82:AF74   8  16   CLC
82:AF75   8  16   ADC #$08
82:AF77   8  16   STA $0008,X       ; Update the linked coordinate byte.
82:AF7A   8  16   LDX $1C
82:AF7C   8  16   STZ $002B,X
82:AF7F   8  16   SEP #$10
82:AF81   8   8   LDA #$02
82:AF83   8   8   STA $01           ; Enter owner phase two.
82:AF85   8   8   STZ $02           ; Reset to the decision action.
82:AF87   8   8   STZ $0BA1
82:AF8A   8   8   RTL
```

### 82:AF8B

Continue the entrance.

```asm
; Source    M   X   Instruction       Interpretation
82:AF8B   8   8   REP #$20
82:AF8D  16   8   JSR $B40D         ; Call the entrance helper with A16.
82:AF90  16   8   RTL
```

### 82:B6A5

One route draw for the whole volley.

```asm
; Source    M   X   Instruction       Interpretation
82:B6A5   8   8   JSL $849086       ; Advance the shared random state once.
82:B6A9   8   8   AND #$07          ; Keep three bits.
82:B6AB   8   8   TAY
82:B6AC   8   8   LDA $CBCD,Y       ; Map 0..7 to action offsets 0,0,2,2,2,4,4,6 with DBR $86.
82:B6AF   8   8   STA $0000         ; Remember the shared action.
82:B6B2   8   8   LDA #$03
82:B6B4   8   8   STA $0001         ; Start at subtype three.
82:B6B7   8   8   JSL $828358       ; Request a hostile slot. First entry X8, retries X16. The helper sets both widths before the first index operation and returns M8 X16.
```

### 82:B6BB

Fill up to four slots in reverse order.

```asm
; Source    M   X   Instruction       Interpretation
82:B6BB   8  16   BNE $82:B703      ; Z clear means exhaustion. Retain successful allocations and abandon the remaining subtypes.
82:B6BD   8  16   REP #$20
82:B6BF  16  16   TDC
82:B6C0  16  16   STA $000C,X       ; Copy owner D as the child link word.
82:B6C3  16  16   SEP #$20
82:B6C5   8  16   INC $0000,X       ; Activate the free slot.
82:B6C8   8  16   LDA #$0F
82:B6CA   8  16   STA $000A,X       ; Assign hostile ID $0F.
82:B6CD   8  16   LDA $0000
82:B6D0   8  16   STA $0002,X       ; Use the same initial action for every sibling.
82:B6D3   8  16   LDA $0001
82:B6D6   8  16   STA $000B,X       ; Store descending subtype.
82:B6D9   8  16   REP #$20
82:B6DB  16  16   AND #$00FF
82:B6DE  16  16   ASL A
82:B6DF  16  16   TAY               ; Double the zero-extended subtype for a stride-two unsigned pair.
82:B6E0  16  16   LDA $CBD5,Y       ; Read X offset and discard the high byte.
82:B6E3  16  16   AND #$00FF
82:B6E6  16  16   CLC
82:B6E7  16  16   ADC $05
82:B6E9  16  16   STA $0005,X       ; Write integer X without touching the fraction.
82:B6EC  16  16   LDA $CBD6,Y       ; Read Y offset at the next byte.
82:B6EF  16  16   AND #$00FF
82:B6F2  16  16   CLC
82:B6F3  16  16   ADC $08
82:B6F5  16  16   SEC
82:B6F6  16  16   SBC #$0020        ; Subtract 32 after adding parent Y.
82:B6F9  16  16   STA $0008,X       ; Write integer Y.
82:B6FC  16  16   SEP #$20
82:B6FE   8  16   DEC $0001
82:B701   8  16   BPL $82:B6B7      ; Retry while the decremented subtype is nonnegative.
82:B703   8  16   SEP #$10          ; Restore byte index for both exits.
82:B705   8   8   RTS
```

### 82:8358

Allocate from the hostile pool.

```asm
; Source    M   X   Instruction       Interpretation
82:8358   8   8   REP #$30          ; Force M16 X16 even on retries.
82:835A  16  16   LDX #$1428
82:835D  16  16   LDA $0000,X       ; Test both active and mode bytes together.
82:8360  16  16   BEQ $82:833B      ; A zero word exits through $833B.
82:8362  16  16   TXA
82:8363  16  16   CLC
82:8364  16  16   ADC #$0040
82:8367  16  16   TAX
82:8368  16  16   CPX #$1628
82:836B  16  16   BCC $82:835D      ; Advance $40 to the next slot below $1628.
82:836D  16  16   SEP #$20
82:836F   8  16   LDA #$01          ; Return A=1 and Z clear on exhaustion.
82:8371   8  16   RTL
```

### 82:833B

Successful allocation.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Force M8 and Z set while keeping X16 as the slot address.
82:833D   8  16   RTL
```

### 82:910A

Hostile $0F phase and weapon result.

```asm
; Source    M   X   Instruction       Interpretation
82:910A   8   8   LDX $01           ; Read the phase as a byte offset.
82:910C   8   8   JSR ($914A,X)     ; Call a word from $82:914A before the shared tail.
82:910F   8   8   LDA $27
82:9111   8   8   BEQ $82:913B      ; Raw zero HP skips collision checks.
82:9113   8   8   JSL $849B43       ; Check player attacks against this object.
82:9117   8   8   BEQ $82:9131      ; Zero result selects restoration and player contact.
82:9119   8   8   LDA $27
82:911B   8   8   AND #$7F          ; Ignore HP bit seven for the lethal test.
82:911D   8   8   BNE $82:9128      ; Surviving hits hide the saved bits temporarily.
82:911F   8   8   STZ $38           ; Clear the duration.
82:9121   8   8   LDA #$04
82:9123   8   8   STA $01           ; Request phase four on a later dispatch.
82:9125   8   8   JMP $913B         ; Skip contact and continue to visibility.
```

### 82:9128

Surviving weapon hit.

```asm
; Source    M   X   Instruction       Interpretation
82:9128   8   8   LDA #$F1
82:912A   8   8   AND $11
82:912C   8   8   STA $11           ; Clear bits one through three in +$11.
82:912E   8   8   JMP $913B         ; Skip player contact this tick.
```

### 82:9131

Contact, visibility and removal.

```asm
; Source    M   X   Instruction       Interpretation
82:9131   8   8   LDA $3F
82:9133   8   8   ORA $11
82:9135   8   8   STA $11           ; OR the saved mask back into +$11.
82:9137   8   8   JSL $849B03       ; Check player contact.
82:913B   8   8   JSL $8280B4       ; Refresh visibility using the tighter window.
82:913F   8   8   JSL $82806E       ; Test the extended window.
82:9143   8   8   BCC $82:9149      ; Carry clear keeps the slot.
82:9145   8   8   JSL $8283A3       ; Reset on an out-of-range coordinate.
82:9149   8   8   RTL               ; Return through the bridge.
```

### 82:9150

Initialize a linked hostile object.

```asm
; Source    M   X   Instruction       Interpretation
82:9150   8   8   LDA #$02
82:9152   8   8   STA $01           ; Set phase two while preserving the route in +$02.
82:9154   8   8   LDA #$04
82:9156   8   8   STA $27           ; Install four HP.
82:9158   8   8   LDA #$02
82:915A   8   8   STA $26           ; Set contact damage two.
82:915C   8   8   LDA #$01
82:915E   8   8   STA $28           ; Select row one.
82:9160   8   8   LDA $7F8231
82:9164   8   8   STA $18
82:9166   8   8   LDA $7F8331
82:916A   8   8   ORA #$30
82:916C   8   8   STA $11           ; Merge $30 into the flags from long address $7F:8331.
82:916E   8   8   LDA $11
82:9170   8   8   AND #$0E
82:9172   8   8   STA $3F           ; Cache only bits one through three.
82:9174   8   8   LDA #$00
82:9176   8   8   STA $12           ; Select offset zero for the visibility helper.
82:9178   8   8   STZ $3E
82:917A   8   8   REP #$20
82:917C  16   8   LDA #$FC80
82:917F  16   8   STA $1A
82:9181  16   8   STA $1C           ; Initialize both speed words to -896 without moving.
82:9183  16   8   SEP #$20
82:9185   8   8   LDA #$33
82:9187   8   8   STA $16           ; Use animation group $33.
82:9189   8   8   LDA $0B
82:918B   8   8   BEQ $82:91A7      ; Subtype zero uses the second setup.
82:918D   8   8   CMP #$01
82:918F   8   8   BEQ $82:9195      ; One joins three.
82:9191   8   8   CMP #$03
82:9193   8   8   BNE $82:91A7      ; Subtype two and unexpected values use the second setup.
82:9195   8   8   REP #$20
82:9197  16   8   LDA #$C16D
82:919A  16   8   STA $20           ; Bind the first collision descriptor.
82:919C  16   8   SEP #$20
82:919E   8   8   LDA #$08
82:91A0   8   8   STA $39           ; Mark the previous direction as eight.
82:91A2   8   8   LDA #$01
82:91A4   8   8   JMP $91B6         ; Join selector setup with A=1.
```

### 82:91A7

Second launch setup and common selector.

```asm
; Source    M   X   Instruction       Interpretation
82:91A7   8   8   REP #$20
82:91A9  16   8   LDA #$C172
82:91AC  16   8   STA $20           ; Bind the second descriptor.
82:91AE  16   8   SEP #$20
82:91B0   8   8   LDA #$07
82:91B2   8   8   STA $39           ; Mark previous direction seven.
82:91B4   8   8   LDA #$00          ; Use selector zero.
82:91B6   8   8   JSL $848F07       ; Install the requested animation.
82:91BA   8   8   RTS               ; Return to the common HP test.
```

### 82:91BB

Dispatch active actions.

```asm
; Source    M   X   Instruction       Interpretation
82:91BB   8   8   LDX $02
82:91BD   8   8   JSR ($91C1,X)     ; Use the unscaled, even action byte to call one of seven words.
82:91C0   8   8   RTS
```

### 82:91E1

Route $00, subtype 0.

```asm
; Source    M   X   Instruction       Interpretation
82:91E1   8   8   LDA #$0C          ; Use byte offset $0C into $86:C1B3.
82:91E3   8   8   STA $37
82:91E5   8   8   BRA $82:91EF
```

### 82:91E7

Route $00, subtype 1.

```asm
; Source    M   X   Instruction       Interpretation
82:91E7   8   8   STZ $37           ; Use byte offset $00 into $86:C1B3.
82:91E9   8   8   BRA $82:91EF
```

### 82:91EB

Route $00, subtype 2.

```asm
; Source    M   X   Instruction       Interpretation
82:91EB   8   8   LDA #$32          ; Use byte offset $32 into $86:C1B3.
82:91ED   8   8   STA $37
82:91EF   8   8   LDA #$0C
82:91F1   8   8   STA $02           ; All four branches install action $0C before returning.
82:91F3   8   8   RTS
```

### 82:91CF

Route $00, subtype 3 or other unmatched value.

```asm
; Source    M   X   Instruction       Interpretation
82:91CF   8   8   LDA $0B
82:91D1   8   8   BEQ $82:91E1      ; Zero takes the first slot.
82:91D3   8   8   CMP #$01
82:91D5   8   8   BEQ $82:91E7      ; One takes the second slot.
82:91D7   8   8   CMP #$02
82:91D9   8   8   BEQ $82:91EB      ; Two takes the third slot.
82:91DB   8   8   LDA #$18          ; Use byte offset $18 into $86:C1B3.
82:91DD   8   8   STA $37
82:91DF   8   8   BRA $82:91EF
```

### 82:9206

Route $02, subtype 0.

```asm
; Source    M   X   Instruction       Interpretation
82:9206   8   8   LDA #$58          ; Use byte offset $58 into $86:C1B3.
82:9208   8   8   STA $37
82:920A   8   8   BRA $82:9216
```

### 82:920C

Route $02, subtype 1.

```asm
; Source    M   X   Instruction       Interpretation
82:920C   8   8   LDA #$4C          ; Use byte offset $4C into $86:C1B3.
82:920E   8   8   STA $37
82:9210   8   8   BRA $82:9216
```

### 82:9212

Route $02, subtype 2.

```asm
; Source    M   X   Instruction       Interpretation
82:9212   8   8   LDA #$6E          ; Use byte offset $6E into $86:C1B3.
82:9214   8   8   STA $37
82:9216   8   8   LDA #$0C
82:9218   8   8   STA $02           ; All four branches install action $0C before returning.
82:921A   8   8   RTS
```

### 82:91F4

Route $02, subtype 3 or other unmatched value.

```asm
; Source    M   X   Instruction       Interpretation
82:91F4   8   8   LDA $0B
82:91F6   8   8   BEQ $82:9206      ; Zero takes the first slot.
82:91F8   8   8   CMP #$01
82:91FA   8   8   BEQ $82:920C      ; One takes the second slot.
82:91FC   8   8   CMP #$02
82:91FE   8   8   BEQ $82:9212      ; Two takes the third slot.
82:9200   8   8   LDA #$64          ; Use byte offset $64 into $86:C1B3.
82:9202   8   8   STA $37
82:9204   8   8   BRA $82:9216
```

### 82:922D

Route $04, subtype 0.

```asm
; Source    M   X   Instruction       Interpretation
82:922D   8   8   LDA #$82          ; Use byte offset $82 into $86:C1B3.
82:922F   8   8   STA $37
82:9231   8   8   BRA $82:923D
```

### 82:9233

Route $04, subtype 1.

```asm
; Source    M   X   Instruction       Interpretation
82:9233   8   8   LDA #$78          ; Use byte offset $78 into $86:C1B3.
82:9235   8   8   STA $37
82:9237   8   8   BRA $82:923D
```

### 82:9239

Route $04, subtype 2.

```asm
; Source    M   X   Instruction       Interpretation
82:9239   8   8   LDA #$AE          ; Use byte offset $AE into $86:C1B3.
82:923B   8   8   STA $37
82:923D   8   8   LDA #$0C
82:923F   8   8   STA $02           ; All four branches install action $0C before returning.
82:9241   8   8   RTS
```

### 82:921B

Route $04, subtype 3 or other unmatched value.

```asm
; Source    M   X   Instruction       Interpretation
82:921B   8   8   LDA $0B
82:921D   8   8   BEQ $82:922D      ; Zero takes the first slot.
82:921F   8   8   CMP #$01
82:9221   8   8   BEQ $82:9233      ; One takes the second slot.
82:9223   8   8   CMP #$02
82:9225   8   8   BEQ $82:9239      ; Two takes the third slot.
82:9227   8   8   LDA #$8C          ; Use byte offset $8C into $86:C1B3.
82:9229   8   8   STA $37
82:922B   8   8   BRA $82:923D
```

### 82:9254

Route $06, subtype 0.

```asm
; Source    M   X   Instruction       Interpretation
82:9254   8   8   LDA #$DA          ; Use byte offset $DA into $86:C1B3.
82:9256   8   8   STA $37
82:9258   8   8   BRA $82:9264
```

### 82:925A

Route $06, subtype 1.

```asm
; Source    M   X   Instruction       Interpretation
82:925A   8   8   LDA #$D0          ; Use byte offset $D0 into $86:C1B3.
82:925C   8   8   STA $37
82:925E   8   8   BRA $82:9264
```

### 82:9260

Route $06, subtype 2.

```asm
; Source    M   X   Instruction       Interpretation
82:9260   8   8   LDA #$F0          ; Use byte offset $F0 into $86:C1B3.
82:9262   8   8   STA $37
82:9264   8   8   LDA #$0C
82:9266   8   8   STA $02           ; All four branches install action $0C before returning.
82:9268   8   8   RTS
```

### 82:9242

Route $06, subtype 3 or other unmatched value.

```asm
; Source    M   X   Instruction       Interpretation
82:9242   8   8   LDA $0B
82:9244   8   8   BEQ $82:9254      ; Zero takes the first slot.
82:9246   8   8   CMP #$01
82:9248   8   8   BEQ $82:925A      ; One takes the second slot.
82:924A   8   8   CMP #$02
82:924C   8   8   BEQ $82:9260      ; Two takes the third slot.
82:924E   8   8   LDA #$E4          ; Use byte offset $E4 into $86:C1B3.
82:9250   8   8   STA $37
82:9252   8   8   BRA $82:9264
```

### 82:9269

Action eight fetches a duration and command.

```asm
; Source    M   X   Instruction       Interpretation
82:9269   8   8   LDX $37           ; Load the byte cursor with X8.
82:926B   8   8   LDA $C1B3,X       ; Read the unmasked duration.
82:926E   8   8   STA $38           ; Store it without decrement.
82:9270   8   8   INX               ; Advance X locally, leaving the cursor unchanged.
82:9271   8   8   LDA $39
82:9273   8   8   STA $03           ; Preserve the old direction.
82:9275   8   8   LDA $C1B3,X       ; Fetch the second byte of the pair.
82:9278   8   8   STA $39
82:927A   8   8   BEQ $82:927F      ; Zero selects upward motion.
82:927C   8   8   JMP $92C3         ; Decode the other commands.
```

### 82:927F

Command zero, upward.

```asm
; Source    M   X   Instruction       Interpretation
82:927F   8   8   REP #$20
82:9281  16   8   LDA #$0380
82:9284  16   8   STA $1C           ; Vertical speed +$0380 is subtracted by the integrator.
82:9286  16   8   STZ $1A           ; Clear horizontal speed.
82:9288  16   8   SEP #$20
82:928A   8   8   LDA $03
82:928C   8   8   CMP #$03
82:928E   8   8   BNE $82:9296      ; Compare previous direction to three.
82:9290   8   8   JSR $948A         ; Shift by (-19,-18) pixels.
82:9293   8   8   JMP $92B1         ; Join the upward setup.
```

### 82:9296

Upward from two.

```asm
; Source    M   X   Instruction       Interpretation
82:9296   8   8   CMP #$02
82:9298   8   8   BNE $82:92A0      ; Test direction two.
82:929A   8   8   JSR $949F         ; Shift by (-17,+17).
82:929D   8   8   JMP $92B1         ; Join the upward setup.
```

### 82:92A0

Upward from launch marker seven.

```asm
; Source    M   X   Instruction       Interpretation
82:92A0   8   8   CMP #$07
82:92A2   8   8   BNE $82:92AA      ; Compare to seven.
82:92A4   8   8   JSR $94B4         ; Shift by (-6,+13).
82:92A7   8   8   JMP $92B1         ; Join the upward setup.
```

### 82:92AA

Upward from launch marker eight and common setup.

```asm
; Source    M   X   Instruction       Interpretation
82:92AA   8   8   CMP #$08
82:92AC   8   8   BNE $82:92B1      ; Other directions skip translation.
82:92AE   8   8   JSR $94C9         ; Shift by (-6,-14).
82:92B1   8   8   LDA #$09
82:92B3   8   8   JSL $848F07       ; Install selector nine.
82:92B7   8   8   REP #$20
82:92B9  16   8   LDA #$C181
82:92BC  16   8   STA $20           ; Set the transitional collision record.
82:92BE  16   8   SEP #$20
82:92C0   8   8   JMP $9385         ; Enter action ten.
```

### 82:92C3

Select downward command.

```asm
; Source    M   X   Instruction       Interpretation
82:92C3   8   8   CMP #$01
82:92C5   8   8   BEQ $82:92CA      ; Command one moves down.
82:92C7   8   8   JMP $930E         ; Continue decoding.
```

### 82:92CA

Command one, downward.

```asm
; Source    M   X   Instruction       Interpretation
82:92CA   8   8   REP #$20
82:92CC  16   8   LDA #$FC80
82:92CF  16   8   STA $1C           ; Vertical speed -$0380 yields +3.5 pixels in screen Y.
82:92D1  16   8   STZ $1A           ; Zero horizontal speed.
82:92D3  16   8   SEP #$20
82:92D5   8   8   LDA $03
82:92D7   8   8   CMP #$02
82:92D9   8   8   BNE $82:92E1      ; Test previous direction two.
82:92DB   8   8   JSR $949F         ; Shift by (-17,+17).
82:92DE   8   8   JMP $92FC         ; Join the downward setup.
```

### 82:92E1

Downward from three.

```asm
; Source    M   X   Instruction       Interpretation
82:92E1   8   8   CMP #$03
82:92E3   8   8   BNE $82:92EB      ; Test previous direction three.
82:92E5   8   8   JSR $94DE         ; Shift by (-19,-20).
82:92E8   8   8   JMP $92FC         ; Join the downward setup.
```

### 82:92EB

Downward from launch marker seven.

```asm
; Source    M   X   Instruction       Interpretation
82:92EB   8   8   CMP #$07
82:92ED   8   8   BNE $82:92F5      ; Test previous direction seven.
82:92EF   8   8   JSR $94B4         ; Shift by (-6,+13).
82:92F2   8   8   JMP $92FC         ; Join the downward setup.
```

### 82:92F5

Downward from launch marker eight and common setup.

```asm
; Source    M   X   Instruction       Interpretation
82:92F5   8   8   CMP #$08
82:92F7   8   8   BNE $82:92FC      ; Skip translation for other values.
82:92F9   8   8   JSR $94C9         ; Shift by (-6,-14).
82:92FC   8   8   LDA #$0B
82:92FE   8   8   JSL $848F07       ; Install selector $0B.
82:9302   8   8   REP #$20
82:9304  16   8   LDA #$C186
82:9307  16   8   STA $20           ; Set the transitional record.
82:9309  16   8   SEP #$20
82:930B   8   8   JMP $9385         ; Enter action ten.
```

### 82:930E

Command two, left.

```asm
; Source    M   X   Instruction       Interpretation
82:930E   8   8   CMP #$02
82:9310   8   8   BNE $82:9342      ; Continue if the command differs.
82:9312   8   8   REP #$20
82:9314  16   8   LDA #$FC80
82:9317  16   8   STA $1A           ; Set horizontal speed -$0380.
82:9319  16   8   STZ $1C           ; Zero vertical speed.
82:931B  16   8   SEP #$20
82:931D   8   8   LDA $03
82:931F   8   8   CMP #$00
82:9321   8   8   BNE $82:9329      ; Check for a prior upward path.
82:9323   8   8   JSR $949F         ; Shift by (-17,+17).
82:9326   8   8   JMP $9330         ; Enter the common command-two setup.
```

### 82:9329

Command two from downward.

```asm
; Source    M   X   Instruction       Interpretation
82:9329   8   8   CMP #$01
82:932B   8   8   BNE $82:9330      ; Skip translation unless direction one.
82:932D   8   8   JSR $94F3         ; Shift by (-22,+22).
82:9330   8   8   LDA #$0C
82:9332   8   8   JSL $848F07       ; Install selector $0C.
82:9336   8   8   REP #$20
82:9338  16   8   LDA #$C18B
82:933B  16   8   STA $20           ; Install the transitional record.
82:933D  16   8   SEP #$20
82:933F   8   8   JMP $9385         ; Enter action ten.
```

### 82:9342

Command three, also left.

```asm
; Source    M   X   Instruction       Interpretation
82:9342   8   8   CMP #$03
82:9344   8   8   BNE $82:9376      ; Other command values take the default path.
82:9346   8   8   REP #$20
82:9348  16   8   LDA #$FC80
82:934B  16   8   STA $1A           ; Use -$0380, the same X speed as command two.
82:934D  16   8   STZ $1C           ; Zero vertical speed.
82:934F  16   8   SEP #$20
82:9351   8   8   LDA $03
82:9353   8   8   CMP #$00
82:9355   8   8   BNE $82:935D      ; Check for a prior upward path.
82:9357   8   8   JSR $9508         ; Shift by (-14,-21).
82:935A   8   8   JMP $9364         ; Enter the common command-three setup.
```

### 82:935D

Command three from downward.

```asm
; Source    M   X   Instruction       Interpretation
82:935D   8   8   CMP #$01
82:935F   8   8   BNE $82:9364      ; Skip translation unless direction one.
82:9361   8   8   JSR $9508         ; Shift by (-14,-21).
82:9364   8   8   LDA #$0A
82:9366   8   8   JSL $848F07       ; Install selector $0A.
82:936A   8   8   REP #$20
82:936C  16   8   LDA #$C190
82:936F  16   8   STA $20           ; Install the transitional record.
82:9371  16   8   SEP #$20
82:9373   8   8   JMP $9385         ; Enter action ten.
```

### 82:9376

Other commands and the shared exit.

```asm
; Source    M   X   Instruction       Interpretation
82:9376   8   8   REP #$20
82:9378  16   8   LDA #$FC80
82:937B  16   8   STA $1A           ; Default to leftward movement.
82:937D  16   8   STZ $1C           ; Zero vertical speed.
82:937F  16   8   SEP #$20
82:9381   8   8   LDA $03
82:9383   8   8   STA $39           ; Restore the previous direction without changing the selector or descriptor. This includes command six in the launch rows.
82:9385   8   8   LDA #$0A
82:9387   8   8   STA $02           ; Every decoded pair enters action $0A.
82:9389   8   8   RTS
```

### 82:938A

Action ten, gated movement.

```asm
; Source    M   X   Instruction       Interpretation
82:938A   8   8   LDA $0F
82:938C   8   8   CMP #$80
82:938E   8   8   BNE $82:93A8      ; Only exact $80 permits a decrement.
82:9390   8   8   JSR $943B         ; Refresh the collision record before the countdown.
82:9393   8   8   DEC $38           ; Decrement the full byte, including wrap from zero.
82:9395   8   8   BEQ $82:939D      ; On zero advance the cursor without moving.
82:9397   8   8   JSL $82820A       ; Integrate one horizontal and vertical step.
82:939B   8   8   BRA $82:93AC      ; Return without advancing animation.
```

### 82:939D

End a motion segment.

```asm
; Source    M   X   Instruction       Interpretation
82:939D   8   8   LDA #$08
82:939F   8   8   STA $02           ; Fetch the next pair on a later dispatch.
82:93A1   8   8   INC $37           ; Increment the stored cursor twice.
82:93A3   8   8   INC $37
82:93A5   8   8   JMP $93AC         ; Return without testing for a sentinel.
```

### 82:93A8

Wait for the movement gate.

```asm
; Source    M   X   Instruction       Interpretation
82:93A8   8   8   JSL $848EEA       ; Advance animation alone. Duration and cursor stay fixed.
82:93AC   8   8   RTS
```

### 82:93AD

Action twelve waits for the launch gate.

```asm
; Source    M   X   Instruction       Interpretation
82:93AD   8   8   LDA $0F
82:93AF   8   8   CMP #$80
82:93B1   8   8   BNE $82:93DB      ; Anything except $80 advances animation and checks the link.
82:93B3   8   8   LDA #$08
82:93B5   8   8   STA $02           ; Commit action eight before selecting the descriptor.
82:93B7   8   8   LDA $0B
82:93B9   8   8   BEQ $82:93CF      ; Zero joins two.
82:93BB   8   8   CMP #$01
82:93BD   8   8   BEQ $82:93C3      ; One joins three.
82:93BF   8   8   CMP #$03
82:93C1   8   8   BNE $82:93CF      ; Other subtypes take the second descriptor.
82:93C3   8   8   REP #$20
82:93C5  16   8   LDA #$C177
82:93C8  16   8   STA $20           ; Set the odd-subtype record.
82:93CA  16   8   SEP #$20
82:93CC   8   8   JMP $93EC         ; Return without checking the owner.
```

### 82:93CF

Even launch descriptor.

```asm
; Source    M   X   Instruction       Interpretation
82:93CF   8   8   REP #$20
82:93D1  16   8   LDA #$C17C
82:93D4  16   8   STA $20           ; Set the even-subtype record.
82:93D6  16   8   SEP #$20
82:93D8   8   8   JMP $93EC         ; Return without checking the owner.
```

### 82:93DB

Owner check on the pending launch path.

```asm
; Source    M   X   Instruction       Interpretation
82:93DB   8   8   JSL $848EEA       ; Advance animation before reading the link.
82:93DF   8   8   REP #$10          ; Widen X only.
82:93E1   8  16   LDX $0C           ; Load the full parent address.
82:93E3   8  16   LDA $0027,X       ; Read raw owner HP through X, with A still eight bits.
82:93E6   8  16   BNE $82:93EC      ; Nonzero owner HP keeps the child waiting.
82:93E8   8  16   LDA #$04
82:93EA   8  16   STA $01           ; Otherwise schedule phase four.
82:93EC   8  16   SEP #$10          ; Restore narrow index on all paths.
82:93EE   8   8   RTS
```

### 82:93EF

Phase four stores the effect origin.

```asm
; Source    M   X   Instruction       Interpretation
82:93EF   8   8   REP #$20
82:93F1  16   8   LDA $05
82:93F3  16   8   STA $3A           ; Preserve integer X.
82:93F5  16   8   LDA $08
82:93F7  16   8   STA $3C           ; Preserve integer Y.
82:93F9  16   8   SEP #$20
82:93FB   8   8   LDA $39
82:93FD   8   8   BEQ $82:940B      ; Direction zero uses the first translation.
82:93FF   8   8   DEC A
82:9400   8   8   BEQ $82:9411      ; One uses the second.
82:9402   8   8   DEC A
82:9403   8   8   BEQ $82:9417      ; Two repeats the second.
82:9405   8   8   DEC A
82:9406   8   8   BEQ $82:941D      ; Three uses a different origin.
82:9408   8   8   JMP $9420         ; Other markers leave the origin untouched.
```

### 82:940B

Effect origin for direction 0.

```asm
; Source    M   X   Instruction       Interpretation
82:940B   8   8   JSR $9508         ; Apply the $9508 displacement.
82:940E   8   8   JMP $9420         ; Join the effect requests.
```

### 82:9411

Effect origin for direction 1.

```asm
; Source    M   X   Instruction       Interpretation
82:9411   8   8   JSR $94F3         ; Apply the $94F3 displacement.
82:9414   8   8   JMP $9420         ; Join the effect requests.
```

### 82:9417

Effect origin for direction 2.

```asm
; Source    M   X   Instruction       Interpretation
82:9417   8   8   JSR $94F3         ; Apply the $94F3 displacement.
82:941A   8   8   JMP $9420         ; Join the effect requests.
```

### 82:941D

Emit, restore the origin and release.

```asm
; Source    M   X   Instruction       Interpretation
82:941D   8   8   JSR $94DE         ; Direction three shifts by (-19,-20).
82:9420   8   8   JSL $84A4AB       ; Request effects at the adjusted coordinates.
82:9424   8   8   LDA #$01
82:9426   8   8   JSL $84A37F       ; Pass one to the random outcome selector.
82:942A   8   8   REP #$20
82:942C  16   8   LDA $3A
82:942E  16   8   STA $05           ; Restore original integer X.
82:9430  16   8   LDA $3C
82:9432  16   8   STA $08           ; Restore original integer Y.
82:9434  16   8   SEP #$20
82:9436   8   8   JSL $8283A3       ; Clear the slot header.
82:943A   8   8   RTS               ; Return to $910F. This path does not bypass the shared tail.
```

### 82:943B

Moving collision descriptors.

```asm
; Source    M   X   Instruction       Interpretation
82:943B   8   8   LDA $39
82:943D   8   8   BEQ $82:9450      ; Zero selects record one.
82:943F   8   8   DEC A
82:9440   8   8   BEQ $82:945C      ; One selects record two.
82:9442   8   8   DEC A
82:9443   8   8   BEQ $82:9468      ; Two selects record three.
82:9445   8   8   DEC A
82:9446   8   8   BEQ $82:9474      ; Three selects record four.
82:9448   8   8   DEC A
82:9449   8   8   DEC A
82:944A   8   8   DEC A
82:944B   8   8   BEQ $82:9480      ; After three more decrements only six selects record five.
82:944D   8   8   JMP $9489         ; Otherwise preserve the previous descriptor.
```

### 82:9450

Moving direction 0.

```asm
; Source    M   X   Instruction       Interpretation
82:9450   8   8   REP #$20
82:9452  16   8   LDA #$C19A
82:9455  16   8   STA $20           ; Bind $86:C19A through the descriptor word.
82:9457  16   8   SEP #$20
82:9459   8   8   JMP $9489         ; Return via $9489.
```

### 82:945C

Moving direction 1.

```asm
; Source    M   X   Instruction       Interpretation
82:945C   8   8   REP #$20
82:945E  16   8   LDA #$C19F
82:9461  16   8   STA $20           ; Bind $86:C19F through the descriptor word.
82:9463  16   8   SEP #$20
82:9465   8   8   JMP $9489         ; Return via $9489.
```

### 82:9468

Moving direction 2.

```asm
; Source    M   X   Instruction       Interpretation
82:9468   8   8   REP #$20
82:946A  16   8   LDA #$C1A4
82:946D  16   8   STA $20           ; Bind $86:C1A4 through the descriptor word.
82:946F  16   8   SEP #$20
82:9471   8   8   JMP $9489         ; Return via $9489.
```

### 82:9474

Moving direction 3.

```asm
; Source    M   X   Instruction       Interpretation
82:9474   8   8   REP #$20
82:9476  16   8   LDA #$C1A9
82:9479  16   8   STA $20           ; Bind $86:C1A9 through the descriptor word.
82:947B  16   8   SEP #$20
82:947D   8   8   JMP $9489         ; Return via $9489.
```

### 82:9480

Moving direction 6.

```asm
; Source    M   X   Instruction       Interpretation
82:9480   8   8   REP #$20
82:9482  16   8   LDA #$C1AE
82:9485  16   8   STA $20           ; Bind $86:C1AE through the descriptor word.
82:9487  16   8   SEP #$20
82:9489   8   8   RTS
```

### 82:948A

Adjust integer coordinates without changing their fractions.

```asm
; Source    M   X   Instruction       Interpretation
82:948A   8   8   REP #$20
82:948C  16   8   LDA $05
82:948E  16   8   SEC
82:948F  16   8   SBC #$0013
82:9492  16   8   STA $05           ; X -19 pixels.
82:9494  16   8   LDA $08
82:9496  16   8   SEC
82:9497  16   8   SBC #$0012
82:949A  16   8   STA $08           ; Y -18 pixels.
82:949C  16   8   SEP #$20
82:949E   8   8   RTS
```

### 82:949F

Adjust integer coordinates without changing their fractions.

```asm
; Source    M   X   Instruction       Interpretation
82:949F   8   8   REP #$20
82:94A1  16   8   LDA $05
82:94A3  16   8   SEC
82:94A4  16   8   SBC #$0011
82:94A7  16   8   STA $05           ; X -17 pixels.
82:94A9  16   8   LDA $08
82:94AB  16   8   CLC
82:94AC  16   8   ADC #$0011
82:94AF  16   8   STA $08           ; Y +17 pixels.
82:94B1  16   8   SEP #$20
82:94B3   8   8   RTS
```

### 82:94B4

Adjust integer coordinates without changing their fractions.

```asm
; Source    M   X   Instruction       Interpretation
82:94B4   8   8   REP #$20
82:94B6  16   8   LDA $05
82:94B8  16   8   SEC
82:94B9  16   8   SBC #$0006
82:94BC  16   8   STA $05           ; X -6 pixels.
82:94BE  16   8   LDA $08
82:94C0  16   8   CLC
82:94C1  16   8   ADC #$000D
82:94C4  16   8   STA $08           ; Y +13 pixels.
82:94C6  16   8   SEP #$20
82:94C8   8   8   RTS
```

### 82:94C9

Adjust integer coordinates without changing their fractions.

```asm
; Source    M   X   Instruction       Interpretation
82:94C9   8   8   REP #$20
82:94CB  16   8   LDA $05
82:94CD  16   8   SEC
82:94CE  16   8   SBC #$0006
82:94D1  16   8   STA $05           ; X -6 pixels.
82:94D3  16   8   LDA $08
82:94D5  16   8   SEC
82:94D6  16   8   SBC #$000E
82:94D9  16   8   STA $08           ; Y -14 pixels.
82:94DB  16   8   SEP #$20
82:94DD   8   8   RTS
```

### 82:94DE

Adjust integer coordinates without changing their fractions.

```asm
; Source    M   X   Instruction       Interpretation
82:94DE   8   8   REP #$20
82:94E0  16   8   LDA $05
82:94E2  16   8   SEC
82:94E3  16   8   SBC #$0013
82:94E6  16   8   STA $05           ; X -19 pixels.
82:94E8  16   8   LDA $08
82:94EA  16   8   SEC
82:94EB  16   8   SBC #$0014
82:94EE  16   8   STA $08           ; Y -20 pixels.
82:94F0  16   8   SEP #$20
82:94F2   8   8   RTS
```

### 82:94F3

Adjust integer coordinates without changing their fractions.

```asm
; Source    M   X   Instruction       Interpretation
82:94F3   8   8   REP #$20
82:94F5  16   8   LDA $05
82:94F7  16   8   SEC
82:94F8  16   8   SBC #$0016
82:94FB  16   8   STA $05           ; X -22 pixels.
82:94FD  16   8   LDA $08
82:94FF  16   8   CLC
82:9500  16   8   ADC #$0016
82:9503  16   8   STA $08           ; Y +22 pixels.
82:9505  16   8   SEP #$20
82:9507   8   8   RTS
```

### 82:9508

Adjust integer coordinates without changing their fractions.

```asm
; Source    M   X   Instruction       Interpretation
82:9508   8   8   REP #$20
82:950A  16   8   LDA $05
82:950C  16   8   SEC
82:950D  16   8   SBC #$000E
82:9510  16   8   STA $05           ; X -14 pixels.
82:9512  16   8   LDA $08
82:9514  16   8   SEC
82:9515  16   8   SBC #$0015
82:9518  16   8   STA $08           ; Y -21 pixels.
82:951A  16   8   SEP #$20
82:951C   8   8   RTS
```

### 82:820A

Integrate signed 8.8 velocity in 24-bit coordinates.

```asm
; Source    M   X   Instruction       Interpretation
82:820A   8   8   PHP               ; Save caller widths.
82:820B   8   8   REP #$21
82:820D  16   8   LDA $04
82:820F  16   8   ADC $1A           ; Add X velocity to fraction and low pixel byte.
82:8211  16   8   STA $04
82:8213  16   8   SEP #$20
82:8215   8   8   LDA #$00
82:8217   8   8   BIT $1B
82:8219   8   8   BPL $82:821C      ; Sign-extend via zero or $FF.
82:821B   8   8   DEC A
82:821C   8   8   ADC $06           ; Propagate carry to the high byte.
82:821E   8   8   STA $06
82:8220   8   8   REP #$20
82:8222  16   8   SEC
82:8223  16   8   LDA $07
82:8225  16   8   SBC $1C           ; Subtract Y velocity from the low word.
82:8227  16   8   STA $07
82:8229  16   8   SEP #$20
82:822B   8   8   STZ $0000
82:822E   8   8   BIT $1D
82:8230   8   8   BPL $82:8235      ; Use zero or $FF as its extension.
82:8232   8   8   DEC $0000
82:8235   8   8   LDA $09
82:8237   8   8   SBC $0000         ; Propagate the borrow.
82:823A   8   8   STA $09
82:823C   8   8   PLP               ; Restore saved widths and flags.
```

### 82:823D

Return from motion.

```asm
; Source    M   X   Instruction       Interpretation
82:823D   8   8   RTL               ; Original M8 X8 at this caller.
```

### 82:806E

Extended camera test.

```asm
; Source    M   X   Instruction       Interpretation
82:806E   8   8   REP #$20
82:8070  16   8   SEC
82:8071  16   8   LDA $05
82:8073  16   8   SBC $1E4D         ; Subtract camera X.
82:8076  16   8   CLC
82:8077  16   8   ADC #$0040
82:807A  16   8   CMP #$0180
82:807D  16   8   BCS $82:808C      ; Outside [-64,319] sets carry and skips the vertical test.
82:807F  16   8   SEC
82:8080  16   8   LDA $08
82:8082  16   8   SBC $1E50         ; Subtract camera Y.
82:8085  16   8   CLC
82:8086  16   8   ADC #$0040
82:8089  16   8   CMP #$0160        ; Keep Y in [-64,287].
82:808C  16   8   SEP #$20          ; Preserve the comparison carry.
82:808E   8   8   RTL
```

### 82:80B4

Tighter visibility window.

```asm
; Source    M   X   Instruction       Interpretation
82:80B4   8   8   REP #$20
82:80B6  16   8   SEC
82:80B7  16   8   LDA $05
82:80B9  16   8   SBC $1E4D
82:80BC  16   8   CLC
82:80BD  16   8   ADC #$0020
82:80C0  16   8   CMP #$0140
82:80C3  16   8   BCS $82:80D4      ; Reject X outside [-32,287].
82:80C5  16   8   SEC
82:80C6  16   8   LDA $08
82:80C8  16   8   SBC $1E50
82:80CB  16   8   CLC
82:80CC  16   8   ADC #$0010
82:80CF  16   8   CMP #$0100
82:80D2  16   8   BCC $82:80D9      ; Accept Y in [-16,239] after X succeeds.
82:80D4  16   8   SEP #$20
82:80D6   8   8   STZ $0E           ; Clear +$0E when outside.
82:80D8   8   8   RTL
```

### 82:80D9

Accept and dispatch by visibility queue.

```asm
; Source    M   X   Instruction       Interpretation
82:80D9   8   8   SEP #$20
82:80DB   8   8   LDA #$81
82:80DD   8   8   STA $0E           ; Set +$0E to $81.
82:80DF   8   8   SEP #$30          ; Force narrow A and indexes.
82:80E1   8   8   LDX $12
82:80E3   8   8   BPL $82:80E7      ; Negative offsets use $0A.
82:80E5   8   8   LDX #$0A
82:80E7   8   8   JMP ($80EA,X)     ; With the initialized offset zero use $810B.
```

### 82:810B

First queue.

```asm
; Source    M   X   Instruction       Interpretation
82:810B   8   8   LDA $00E8
82:810E   8   8   CMP #$20
82:8110   8   8   BCS $82:811F      ; At 32 entries return without enqueuing.
82:8112   8   8   ASL A
82:8113   8   8   TAX
82:8114   8   8   REP #$20
82:8116  16   8   TDC
82:8117  16   8   STA $0960,X       ; Store D as a word at twice the count.
82:811A  16   8   SEP #$20
82:811C   8   8   INC $00E8         ; Increase count.
82:811F   8   8   RTL
```

### 82:83A3

Partial slot reset.

```asm
; Source    M   X   Instruction       Interpretation
82:83A3   8   8   REP #$20
82:83A5  16   8   STZ $00           ; Clear activation and phase.
82:83A7  16   8   STZ $02           ; Clear action and previous direction.
82:83A9  16   8   STZ $0E           ; Clear visibility and animation flags.
82:83AB  16   8   STZ $2C           ; Clear +$2C..2D. Link, HP and positions are untouched.
82:83AD  16   8   SEP #$20
82:83AF   8   8   RTL
```

## Sources

- `docs/bosses/X1.md`
- `docs/parity/native-dispatch/x1.md`
- `docs/parity/native-code/x1/x1-actor-flamer.md`
- `XSharp.LevelSandbox/Assets/Levels/X1/01.xlevel`
- `XSharp.Enemies.X1/Enemies/Functional/SeaAttackerSpawner.cs`

## Open questions

- Static analysis only. The stage package lists the parent as original_object. Its name comes from the boss catalog. No encounter, allocation pressure, link reuse or C# parity was tested.
- The absolute tables assume reset DBR $86. No terminal marker is tested in this motion path. Whether camera cleanup or damage preempts later pairs depends on live positions and timing.
- Other owner attacks, helper internals and additional possible producers remain outside this trace.
