# X3 — Gravity Beetle admission, combat and rematch exit

X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. Selector $59 is corroborated as Gravity Beetle by the module registration, body review and matching dispatch. Parsing all fifteen streams and checking packaged rows yielded stage $03 index 128 at (6816,384) from $3C:DC80 and stage $0C index 62 at (2944,1152) from $3C:FA4E. Both use subtype zero. The latter shares a location with other occupants and requires selector six. D identifies a 64-byte enemy record, with normal DBR $06 and local state words in bank $13. Entrance tests the rematch route before waiting for resources and player grounding. Combat applies recovery and the action before weapon resolution. The landing test uses N after the raw HP byte minus $10. For 0 through 32 HP a set high flag reverses which side of sixteen can pass. A failed field allocation still sets the latch. The dash wall test takes precedence over direct capture. The successful field-active dash effect can leave word indexes until the next width change. The first defeat visit both replaces the initial sixty-count timer with seventy and immediately decrements it to 69.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Enemy slot at D | +$01 | 1 | Primary byte offset into six words. Zero handles admission and entry, two combat and four defeat. | `13:F23B`, `13:F338`, `13:F3D4`, `13:F459` |
| Enemy slot at D | +$02 | 1 | Admission offset, then combat action. Even combat values zero through twelve select seven words. | `13:F26E`, `13:F331`, `13:F3F2`, `13:F42D`, `13:F439`, `13:F58E`, `13:F59E`, `13:F5A4` |
| Enemy slot at D | +$03 | 1 | Even phase offset within the current action. Table lengths vary and no local bounds checks precede dispatch. | `13:F346`, `13:F4A3`, `13:F5CB`, `13:F692`, `13:F6C4`, `13:F70F` |
| Enemy slot at D | +$05 | 2 | Integer X in pixels. Entry adds 208 to camera left. The field decision tests only its low byte. | `13:F30A`, `13:F582` |
| Enemy slot at D | +$08 | 2 | Integer Y. Entry starts 32 pixels above the camera top. | `13:F313`, `13:F37E` |
| Enemy slot at D | +$0F | 1 | Animation event flags sampled before the shared animation call. Bit seven marks the end and bit six releases a projectile. | `13:F3A9`, `13:F4F9`, `13:F6A8`, `13:F6DC`, `13:F6EC`, `13:F725` |
| Enemy slot at D | +$1A | 2 | Signed horizontal velocity in subpixels per step. Its high byte supplies the direction change. | `13:F4CD`, `13:F4E2`, `13:F538`, `13:F5F7`, `13:F605` |
| Enemy slot at D | +$1C | 2 | Upward-positive signed vertical velocity in 1/256 pixels per step. | `13:F318`, `13:F4D2`, `13:F4EC`, `13:F51A` |
| Enemy slot at D | +$1E | 1 | Acceleration starts at 64, dropping to 32 after the first downward step. | `13:F4F0`, `13:F522` |
| Enemy slot at D | +$20 | 2 | Bank $06 box address. Ordinary $ED06 and dash $ED10 each select two five-byte records. $ED1A briefly replaces the latter for a 28 by 28 player test. | `13:F31F`, `13:F5F2`, `13:F63C`, `13:F648`, `13:F68B`, `13:F68F` |
| Enemy slot at D | +$26 | 1 | Contact damage three becomes six on dash movement. Interruption explicitly restores three. | `13:F2F4`, `13:F5E5`, `13:F775` |
| Enemy slot at D | +$27 | 1 | Low seven bits are HP. The landing comparison reads the raw flagged byte before the weapon scan removes bit seven. | `13:F2EA`, `13:F3BE`, `13:F3C9`, `13:F57C`, `13:F580` |
| Enemy slot at D | +$28 | 1 | Active receiver. Normal $14, dash $0D and ordinary damage recovery one. | `13:F2E5`, `13:F44F`, `13:F5A8`, `13:F684`, `13:F779` |
| Enemy slot at D | +$2F | 1 | Airborne latch. Governs whether damage clears velocity and whether the stun countdown is deferred. | `13:F41F`, `13:F4FF`, `13:F540`, `13:F744` |
| Enemy slot at D | +$35 | 1 | Dash movement counter reset only at exact equality to four within the local helper. | `13:F812`, `13:F818`, `13:F81A` |
| Enemy slot at D | +$37 | 1 | Recovery timer set to sixty by ordinary damage or ninety on leaving grounded stun. | `13:F2A4`, `13:F44B`, `13:F757` |
| Enemy slot at D | +$38 | 1 | Saved facing and other flags from initial placement. The child receives the OR of current and saved flags plus two. | `13:F300`, `13:F463`, `13:F968`, `13:F96D` |
| Enemy slot at D | +$39 | 1 | Scratch reused as countdown, descent latch, first-marker latch and defeat countdown. | `13:F32D`, `13:F394`, `13:F51E`, `13:F6E2`, `13:F6FE`, `13:F7AE` |
| Enemy slot at D | +$3A | 1 | Landing count until defeat. Reset to zero for the three-entry exit table. | `13:F564`, `13:F875`, `13:F45F`, `13:F78A` |
| Projectile slot | +$38 | 2 | Parent slot address copied from D for all projectile $22 roles. | `13:F8A2`, `13:F8A3`, `13:F972`, `13:F973` |
| Projectile slot | +$0B | 1 | Subtype zero captures, two selects either orb direction and four requests the field. | `13:F891`, `13:F8B6`, `13:F8F1`, `13:F92D` |
| Low WRAM | $1FE0 | 1 | Room selector six admits this stage $0C rematch occupant. | `13:F287`, `13:F28A` |
| Low WRAM | $1FC6 | 1 | Ordinary acquisition flag in bit six. The normal completion path writes $FF. | `13:F27F`, `13:F282`, `13:F7C1` |
| Low WRAM | $1F54 | 3 | Published state triplet. Admission writes four at the first byte while primary remains zero. Combat copies all three slot states. | `13:F333`, `13:F338`, `13:F46D`, `13:F472`, `13:F477` |
| Low WRAM | $1F57 | 1 | Receiver restored after recovery. Saved separately from the active byte. | `13:F2E7`, `13:F5AA`, `13:F686`, `13:F77B` |
| Low WRAM | $08ED | 14 | Two seven-byte HDMA channel descriptors copied from $06:ED32, targeting registers $2126 and $2127. Both enable bytes are cleared. | `13:FA3F`, `13:FA67`, `13:FA6A` |
| Bank $7F | $CD90 | 1 | Field latch cleared on entry and set to four even if allocation fails. | `13:F2AC`, `13:F4E4`, `13:F576`, `13:F61F`, `13:F732` |
| Bank $7F | $E000 | 8 | Two four-byte indirect HDMA lists from $06:ED40 reference $E100 and $E200 in bank $7F. Each side receives 116 initialized bytes. | `13:FA4B`, `13:FA55`, `13:FA5A`, `13:FA60` |
| Bank $06 | $ED2E | 4 | Global-effect selector table with four entries indexed by the low two random bits. Values 4, 5, 6 and 5. | `13:F987`, `13:F9AE` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FAE1` | `C4 FC` | `80` | `80:FCC4` | `80:DD24` | Selector $59 points to the bridge in the same program bank. |
| `80:FCC5` | `39 F2 13` | encoded | `13:F239` | `80:FCC4` | Enter the Gravity Beetle body. |
| `13:F240` | `6E F2` | `13` | `13:F26E` | `13:F23D` | Admission and entrance. |
| `13:F242` | `EA F3` | `13` | `13:F3EA` | `13:F23D` | Combat. |
| `13:F244` | `8A F7` | `13` | `13:F78A` | `13:F23D` | Defeat. |
| `13:F246` | `4C F2` | `13` | `13:F24C` | `13:F23D` | Timed status. |
| `13:F248` | `58 F2` | `13` | `13:F258` | `13:F23D` | Resume combat. |
| `13:F24A` | `5E F2` | `13` | `13:F25E` | `13:F23D` | Shared status response. |
| `13:F255` | `3F DB 02` | encoded | `02:DB3F` | `13:F254` | Tail-transfer to shared status handling. |
| `13:F25F` | `FE DD 02` | encoded | `02:DDFE` | `13:F25E` | Process shared status. |
| `13:F269` | `57 F4` | `13` | `13:F457` | `13:F268` | Enter the defeat setup on primary four. |
| `13:F26C` | `EA F3` | `13` | `13:F3EA` | `13:F26B` | Enter combat before the recovery tick. |
| `13:F273` | `79 F2` | `13` | `13:F279` | `13:F270` | Route check. |
| `13:F275` | `D5 F2` | `13` | `13:F2D5` | `13:F270` | Wait for loading and a grounded player. |
| `13:F277` | `46 F3` | `13` | `13:F346` | `13:F270` | Entrance phase dispatch. |
| `13:F27A` | `CF D8 04` | encoded | `04:D8CF` | `13:F279` | Compare stage $1FAE with $0C. |
| `13:F285` | `B4 F7` | `13` | `13:F7B4` | `13:F284` | An already-cleared stage goes directly to route completion. |
| `13:F28F` | `28 D9 02` | encoded | `02:D928` | `13:F28E` | Release the slot through the entry that skips source-marker rearming. |
| `13:F298` | `CA D1 04` | encoded | `04:D1CA` | `13:F297` | Lock the player. |
| `13:F2B3` | `0F 85 00` | encoded | `00:850F` | `13:F2B2` | Submit the entry request. |
| `13:F2BF` | `BC 84 00` | encoded | `00:84BC` | `13:F2BE` | Invoke the conditional command service. |
| `13:F2C3` | `13 FA` | `13` | `13:FA13` | `13:F2C2` | Configure the display window and channel records. |
| `13:F2C6` | `CF D8 04` | encoded | `04:D8CF` | `13:F2C5` | Test stage $0C again. |
| `13:F2D1` | `DC B1 00` | encoded | `00:B1DC` | `13:F2D0` | Submit the resource task on rematch. |
| `13:F2E2` | `5C E1 02` | encoded | `02:E15C` | `13:F2E1` | Load five-byte properties at $06:E446 for event $59. |
| `13:F2FB` | `3F E1 02` | encoded | `02:E13F` | `13:F2FA` | Determine facing using the marker position. |
| `13:F343` | `67 B9 04` | encoded | `04:B967` | `13:F342` | Start script four and return without advancing it. |
| `13:F34C` | `36 D6 02` | encoded | `02:D636` | `13:F34B` | Refresh visibility. |
| `13:F350` | `4A B9 04` | encoded | `04:B94A` | `13:F34F` | Advance the current animation. |
| `13:F353` | `5D F3` | `13` | `13:F35D` | `13:F348` | Delay and save a row. |
| `13:F355` | `72 F3` | `13` | `13:F372` | `13:F348` | Descend. |
| `13:F357` | `97 F3` | `13` | `13:F397` | `13:F348` | Settle. |
| `13:F359` | `A9 F3` | `13` | `13:F3A9` | `13:F348` | Wait for the pose. |
| `13:F35B` | `B6 F3` | `13` | `13:F3B6` | `13:F348` | Fill health. |
| `13:F373` | `8E D7 02` | encoded | `02:D78E` | `13:F372` | Integrate velocity. |
| `13:F385` | `F7 C0 04` | encoded | `04:C0F7` | `13:F384` | Probe only after passing the threshold. |
| `13:F3A1` | `67 B9 04` | encoded | `04:B967` | `13:F3A0` | Select script thirteen. |
| `13:F3CE` | `2B 80 01` | encoded | `01:802B` | `13:F3CD` | Submit the increment notification. |
| `13:F3D7` | `68 F8` | `13` | `13:F868` | `13:F3D6` | Face the player and initialize the decision count. |
| `13:F3DA` | `EF D1 04` | encoded | `04:D1EF` | `13:F3D9` | Unlock the player. |
| `13:F3E6` | `BC 84 00` | encoded | `00:84BC` | `13:F3E5` | Invoke the gated service. |
| `13:F3EB` | `D5 D8 04` | encoded | `04:D8D5` | `13:F3EA` | Set the suppression timer if player HP is zero. |
| `13:F3EF` | `64 DF 02` | encoded | `02:DF64` | `13:F3EE` | Process recovery and restore the saved receiver on expiry. |
| `13:F3F8` | `74 CB 04` | encoded | `04:CB74` | `13:F3F7` | Scan weapons, including the new receiver from this action. |
| `13:F406` | `31 CB 04` | encoded | `04:CB31` | `13:F405` | Check player contact only on the surviving zero-response path. |
| `13:F495` | `A3 F4` | `13` | `13:F4A3` | `13:F3F4` | Jump and decision. |
| `13:F497` | `CB F5` | `13` | `13:F5CB` | `13:F3F4` | Dash. |
| `13:F499` | `92 F6` | `13` | `13:F692` | `13:F3F4` | Single orb. |
| `13:F49B` | `C4 F6` | `13` | `13:F6C4` | `13:F3F4` | Double orb. |
| `13:F49D` | `0F F7` | `13` | `13:F70F` | `13:F3F4` | Field. |
| `13:F49F` | `44 F7` | `13` | `13:F744` | `13:F3F4` | Timed stun. |
| `13:F4A1` | `5D F7` | `13` | `13:F75D` | `13:F3F4` | Interruption recovery. |
| `13:F40C` | `82 F4` | `13` | `13:F482` | `13:F40B` | Check the weapon column. |
| `13:F417` | `82 F4` | `13` | `13:F482` | `13:F416` | Check the same weakness columns. |
| `13:F432` | `67 B9 04` | encoded | `04:B967` | `13:F431` | Start script twelve. |
| `13:F43E` | `67 B9 04` | encoded | `04:B967` | `13:F43D` | Start script twelve. |
| `13:F446` | `00 80 01` | encoded | `01:8000` | `13:F445` | Submit the hit notification. |
| `13:F468` | `67 B9 04` | encoded | `04:B967` | `13:F467` | Start script twelve. |
| `13:F47B` | `36 D6 02` | encoded | `02:D636` | `13:F47A` | Refresh camera admission. |
| `13:F47F` | `4A B9 04` | encoded | `04:B94A` | `13:F47E` | Advance animation even on the defeat handoff. |
| `13:F4A8` | `B2 F4` | `13` | `13:F4B2` | `13:F4A5` | Ready. |
| `13:F4AA` | `F9 F4` | `13` | `13:F4F9` | `13:F4A5` | Crouch. |
| `13:F4AC` | `12 F5` | `13` | `13:F512` | `13:F4A5` | Flight. |
| `13:F4AE` | `60 F5` | `13` | `13:F560` | `13:F4A5` | Landing and decision. |
| `13:F4B0` | `C0 F5` | `13` | `13:F5C0` | `13:F4A5` | Special player wait. |
| `13:F4C4` | `67 B9 04` | encoded | `04:B967` | `13:F4C3` | Select script thirteen. |
| `13:F4F5` | `67 B9 04` | encoded | `04:B967` | `13:F4F4` | Start script two. |
| `13:F502` | `F8 D6 02` | encoded | `02:D6F8` | `13:F501` | Integrate velocity after subtracting acceleration. |
| `13:F50E` | `67 B9 04` | encoded | `04:B967` | `13:F50D` | Select script three. |
| `13:F513` | `F8 D6 02` | encoded | `02:D6F8` | `13:F512` | Integrate with the current acceleration. |
| `13:F527` | `67 B9 04` | encoded | `04:B967` | `13:F526` | Select script four. |
| `13:F52B` | `F7 C0 04` | encoded | `04:C0F7` | `13:F52A` | Resolve terrain. |
| `13:F549` | `A2 D5 04` | encoded | `04:D5A2` | `13:F548` | Request a twenty-update shake with X two and Y one. |
| `13:F553` | `2B 80 01` | encoded | `01:802B` | `13:F552` | Submit the landing notification. |
| `13:F559` | `67 B9 04` | encoded | `04:B967` | `13:F558` | Start script five. |
| `13:F55D` | `3A F8` | `13` | `13:F83A` | `13:F55C` | Tail-call the paired effect helper. |
| `13:F56B` | `3F E1 02` | encoded | `02:E13F` | `13:F56A` | Refresh facing. |
| `13:F56F` | `35 BE 04` | encoded | `04:BE35` | `13:F56E` | Always draw before checking the field. |
| `13:F595` | `35 BE 04` | encoded | `04:BE35` | `13:F594` | Draw only on the throw path. |
| `13:F5B0` | `67 B9 04` | encoded | `04:B967` | `13:F5AF` | Start script eight. |
| `13:F5B6` | `3F E1 02` | encoded | `02:E13F` | `13:F5B5` | Refresh facing. |
| `13:F5BC` | `67 B9 04` | encoded | `04:B967` | `13:F5BB` | Set script zero without entering another jump. |
| `13:F5D0` | `D8 F5` | `13` | `13:F5D8` | `13:F5CD` | Windup. |
| `13:F5D2` | `08 F6` | `13` | `13:F608` | `13:F5CD` | Moving. |
| `13:F5D4` | `68 F6` | `13` | `13:F668` | `13:F5CD` | Stop. |
| `13:F5D6` | `7A F6` | `13` | `13:F67A` | `13:F5CD` | Restore. |
| `13:F5D9` | `DA F7` | `13` | `13:F7DA` | `13:F5D8` | Rotate the saved-color working row. |
| `13:F5EA` | `67 B9 04` | encoded | `04:B967` | `13:F5E9` | Start script nine. |
| `13:F609` | `DA F7` | `13` | `13:F7DA` | `13:F608` | Rotate the row. |
| `13:F60C` | `8E D7 02` | encoded | `02:D78E` | `13:F60B` | Integrate velocity without acceleration. |
| `13:F610` | `12 F8` | `13` | `13:F812` | `13:F60F` | Step the movement-only dust counter. |
| `13:F61C` | `00 80 01` | encoded | `01:8000` | `13:F61B` | Submit the gated command. |
| `13:F626` | `79 F9` | `13` | `13:F979` | `13:F625` | Choose the ordinary dash effect. |
| `13:F62B` | `A0 F9` | `13` | `13:F9A0` | `13:F62A` | Request the field variant. A successful allocation leaves 16-bit X. |
| `13:F62E` | `F7 C0 04` | encoded | `04:C0F7` | `13:F62D` | Resolve terrain first. The field path can enter with word indexes. The following probe explicitly widens indexes. |
| `13:F642` | `5C CC 04` | encoded | `04:CC5C` | `13:F641` | Probe the player at $09D8. |
| `13:F64F` | `7C F8` | `13` | `13:F87C` | `13:F64E` | Attempt capture without testing allocation afterward. |
| `13:F658` | `67 B9 04` | encoded | `04:B967` | `13:F657` | Start script ten. |
| `13:F664` | `67 B9 04` | encoded | `04:B967` | `13:F663` | Start script ten without a capture request. |
| `13:F669` | `DA F7` | `13` | `13:F7DA` | `13:F668` | Rotate on the final stop visit too. |
| `13:F676` | `67 B9 04` | encoded | `04:B967` | `13:F675` | Set script zero. |
| `13:F67B` | `00 F8` | `13` | `13:F800` | `13:F67A` | Step the row restoration. |
| `13:F680` | `68 F8` | `13` | `13:F868` | `13:F67F` | Return to ready and draw a landing count. |
| `13:F697` | `9D F6` | `13` | `13:F69D` | `13:F694` | Start. |
| `13:F699` | `A8 F6` | `13` | `13:F6A8` | `13:F694` | Wait for release. |
| `13:F69B` | `B6 F6` | `13` | `13:F6B6` | `13:F694` | Wait for end. |
| `13:F6A0` | `67 B9 04` | encoded | `04:B967` | `13:F69F` | Start script six. |
| `13:F6AF` | `A9 F8` | `13` | `13:F8A9` | `13:F6AE` | Request the horizontal orb. |
| `13:F6BD` | `67 B9 04` | encoded | `04:B967` | `13:F6BC` | Reset the script. |
| `13:F6C1` | `68 F8` | `13` | `13:F868` | `13:F6C0` | Return to ready. |
| `13:F6C9` | `D1 F6` | `13` | `13:F6D1` | `13:F6C6` | Start. |
| `13:F6CB` | `DC F6` | `13` | `13:F6DC` | `13:F6C6` | First release. |
| `13:F6CD` | `EC F6` | `13` | `13:F6EC` | `13:F6C6` | Second edge. |
| `13:F6CF` | `01 F7` | `13` | `13:F701` | `13:F6C6` | Finish. |
| `13:F6D4` | `67 B9 04` | encoded | `04:B967` | `13:F6D3` | Select script seven. |
| `13:F6E5` | `A9 F8` | `13` | `13:F8A9` | `13:F6E4` | Attempt a horizontal orb. |
| `13:F6F7` | `E4 F8` | `13` | `13:F8E4` | `13:F6F6` | Request a vertical orb only after rearming. |
| `13:F708` | `67 B9 04` | encoded | `04:B967` | `13:F707` | Reset script. |
| `13:F70C` | `68 F8` | `13` | `13:F868` | `13:F70B` | Return to ready. |
| `13:F714` | `1A F7` | `13` | `13:F71A` | `13:F711` | Start. |
| `13:F716` | `25 F7` | `13` | `13:F725` | `13:F711` | Release. |
| `13:F718` | `37 F7` | `13` | `13:F737` | `13:F711` | Finish. |
| `13:F721` | `67 B9 04` | encoded | `04:B967` | `13:F720` | Select script eleven. |
| `13:F72C` | `1E F9` | `13` | `13:F91E` | `13:F72B` | Attempt projectile $22 subtype four. |
| `13:F73E` | `67 B9 04` | encoded | `04:B967` | `13:F73D` | Reset script. |
| `13:F742` | `68 F8` | `13` | `13:F868` | `13:F741` | Return to ready. |
| `13:F749` | `F8 D6 02` | encoded | `02:D6F8` | `13:F748` | Integrate the current acceleration. |
| `13:F74D` | `F7 C0 04` | encoded | `04:C0F7` | `13:F74C` | Resolve terrain and return without decrementing. |
| `13:F75A` | `68 F8` | `13` | `13:F868` | `13:F759` | Select ready. |
| `13:F787` | `68 F8` | `13` | `13:F868` | `13:F786` | Select ready. |
| `13:F78F` | `95 F7` | `13` | `13:F795` | `13:F78C` | Initialize defeat. |
| `13:F791` | `B0 F7` | `13` | `13:F7B0` | `13:F78C` | Shared tail. |
| `13:F793` | `B4 F7` | `13` | `13:F7B4` | `13:F78C` | Route completion. |
| `13:F7A9` | `BA E0 02` | encoded | `02:E0BA` | `13:F7A8` | Reset common state, increment offset $3A twice and clear the room owner. |
| `13:F7B1` | `E6 E0 02` | encoded | `02:E0E6` | `13:F7B0` | Enter the shared countdown on this same update. It tests before decrement and waits for the completion sign afterward. |
| `13:F7BA` | `CF D8 04` | encoded | `04:D8CF` | `13:F7B9` | Test for the rematch stage. |
| `13:F7CA` | `E1 D8 04` | encoded | `04:D8E1` | `13:F7C9` | Select checkpoint one and transition $80. |
| `13:F7D3` | `28 D9 02` | encoded | `02:D928` | `13:F7D2` | Release the actor without clearing the source marker. |
| `13:F80C` | `16 E0 02` | encoded | `02:E016` | `13:F80B` | Compare $0480 with $7F:CAC0 via offset $0180. Only words already equal count on this visit. |
| `13:F836` | `8A DF 02` | encoded | `02:DF8A` | `13:F835` | Request one trail effect. |
| `13:F854` | `8A DF 02` | encoded | `02:DF8A` | `13:F853` | Submit the first request. |
| `13:F85E` | `8A DF 02` | encoded | `02:DF8A` | `13:F85D` | Submit the second request. |
| `13:F869` | `3F E1 02` | encoded | `02:E13F` | `13:F868` | Face the player. |
| `13:F86D` | `35 BE 04` | encoded | `04:BE35` | `13:F86C` | Draw once. |
| `13:F87F` | `DE D8 02` | encoded | `02:D8DE` | `13:F87E` | Allocate a 64-byte projectile. |
| `13:F8AC` | `DE D8 02` | encoded | `02:D8DE` | `13:F8AB` | Allocate a projectile. |
| `13:F8B2` | `49 F9` | `13` | `13:F949` | `13:F8B1` | Apply common ownership fields. |
| `13:F8E7` | `DE D8 02` | encoded | `02:D8DE` | `13:F8E6` | Allocate independently. |
| `13:F8ED` | `49 F9` | `13` | `13:F949` | `13:F8EC` | Apply common ownership fields. |
| `13:F923` | `DE D8 02` | encoded | `02:D8DE` | `13:F922` | Try the same pool. |
| `13:F929` | `49 F9` | `13` | `13:F949` | `13:F928` | Apply common fields. |
| `13:F981` | `35 BE 04` | encoded | `04:BE35` | `13:F980` | Draw before checking allocation. |
| `13:F990` | `59 D8 02` | encoded | `02:D859` | `13:F98F` | Request a 32-byte effect slot. |
| `13:F996` | `CA F9` | `13` | `13:F9CA` | `13:F995` | Fill the slot. |
| `13:F9A8` | `35 BE 04` | encoded | `04:BE35` | `13:F9A7` | Draw even though the subtype will be overwritten. |
| `13:F9B7` | `59 D8 02` | encoded | `02:D859` | `13:F9B6` | Request a small slot. |
| `13:F9BD` | `CA F9` | `13` | `13:F9CA` | `13:F9BC` | Fill the effect. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DD10

ID dispatch within a 64-byte enemy slot. Bank $80 mirrors the low bank.

```asm
; Source    M   X   Instruction       Interpretation
80:DD10   8   8   REP #$20
80:DD12  16   8   LDA $05
80:DD14  16   8   STA $22           ; Save integer X.
80:DD16  16   8   LDA $08
80:DD18  16   8   STA $24           ; Save integer Y.
80:DD1A  16   8   SEP #$20
80:DD1C   8   8   LDA #$80
80:DD1E   8   8   TRB $0E           ; Clear the range sign.
80:DD20   8   8   LDA $0A           ; Read event $59.
80:DD22   8   8   ASL A             ; Double to $B2 using byte A.
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; Read a program-bank word from $FA2F plus X.
```

### 80:FCC4

Long-call bridge for type 3 event $59.

```asm
; Source    M   X   Instruction       Interpretation
80:FCC4   8   8   JSL $13F239       ; Enter the Gravity Beetle body.
80:FCC8   8   8   RTS               ; Return to the calling slot scan.
```

### 13:F239

Primary dispatch in bank $13 with the current enemy in D.

```asm
; Source    M   X   Instruction       Interpretation
13:F239   8   8   SEP #$30          ; Normalize A and indexes to bytes.
13:F23B   8   8   LDX $01           ; Read primary offset.
13:F23D   8   8   JMP ($F240,X)     ; Index six program-bank words without doubling.
```

### 13:F24C

Timed status path.

```asm
; Source    M   X   Instruction       Interpretation
13:F24C   8   8   LDA $33
13:F24E   8   8   BMI $13:F254      ; Negative status bypasses the decrement.
13:F250   8   8   DEC $30           ; Decrement the status timer.
13:F252   8   8   BNE $13:F26B      ; Nonzero resumes combat.
13:F254   8   8   JML $02DB3F       ; Tail-transfer to shared status handling.
```

### 13:F258

Resume after a secondary status.

```asm
; Source    M   X   Instruction       Interpretation
13:F258   8   8   LDA #$02
13:F25A   8   8   STA $01           ; Restore primary two.
13:F25C   8   8   BRA $13:F26B      ; Run combat immediately.
```

### 13:F25E

Honor a terminal status result.

```asm
; Source    M   X   Instruction       Interpretation
13:F25E   8   8   JSL $02DDFE       ; Process shared status.
13:F262   8   8   LDA $01
13:F264   8   8   CMP #$04
13:F266   8   8   BNE $13:F26B      ; Nonterminal results rejoin combat.
13:F268   8   8   JMP $F457         ; Enter the defeat setup on primary four.
```

### 13:F26B

Resume the ordinary combat sequence.

```asm
; Source    M   X   Instruction       Interpretation
13:F26B   8   8   JMP $F3EA         ; Enter combat before the recovery tick.
```

### 13:F26E

Admission dispatch by slot offset two.

```asm
; Source    M   X   Instruction       Interpretation
13:F26E   8   8   LDX $02
13:F270   8   8   JMP ($F273,X)     ; Index three bank-local entries.
```

### 13:F279

Select campaign or rematch.

```asm
; Source    M   X   Instruction       Interpretation
13:F279   8   8   JSL $04D8CF       ; Compare stage $1FAE with $0C.
13:F27D   8   8   BEQ $13:F287      ; Z set selects the rematch.
13:F27F   8   8   BIT $1FC6         ; BIT sets V from acquired bit six.
13:F282   8   8   BVC $13:F297      ; V clear starts the encounter.
13:F284   8   8   JMP $F7B4         ; An already-cleared stage goes directly to route completion.
```

### 13:F287

Reject mismatched rematch occupants.

```asm
; Source    M   X   Instruction       Interpretation
13:F287   8   8   LDA $1FE0
13:F28A   8   8   CMP #$06
13:F28C   8   8   BEQ $13:F292      ; Selector six alone reaches the player wait.
13:F28E   8   8   JML $02D928       ; Release the slot through the entry that skips source-marker rearming.
```

### 13:F292

Prepare the encounter and request the rematch resource only when needed.

```asm
; Source    M   X   Instruction       Interpretation
13:F292   8   8   LDA $09DA
13:F295   8   8   BNE $13:F2D4      ; Nonzero player action defers the rematch.
13:F297   8   8   JSL $04D1CA       ; Lock the player.
13:F29B   8   8   STZ $1F54         ; Clear the three published state bytes.
13:F29E   8   8   STZ $1F55
13:F2A1   8   8   STZ $1F56
13:F2A4   8   8   STZ $37           ; Reset recovery.
13:F2A6   8   8   LDA #$02
13:F2A8   8   8   STA $02           ; Advance to the load gate.
13:F2AA   8   8   LDA #$00
13:F2AC   8   8   STA $7FCD90       ; Clear the field latch.
13:F2B0   8   8   LDA #$5A
13:F2B2   8   8   JSL $00850F       ; Submit the entry request.
13:F2B6   8   8   LDA $001F39
13:F2BA   8   8   BEQ $13:F2C2      ; Skip the optional command when the global gate is zero.
13:F2BC   8   8   LDA #$27
13:F2BE   8   8   JSL $0084BC       ; Invoke the conditional command service.
13:F2C2   8   8   JSR $FA13         ; Configure the display window and channel records.
13:F2C5   8   8   JSL $04D8CF       ; Test stage $0C again.
13:F2C9   8   8   BNE $13:F2D4      ; Ordinary entry returns now.
13:F2CB   8   8   LDA #$06
13:F2CD   8   8   STA $1F18         ; Select object six.
13:F2D0   8   8   JSL $00B1DC       ; Submit the resource task on rematch.
13:F2D4   8   8   RTL
```

### 13:F2D5

Construct the body after both entry gates open.

```asm
; Source    M   X   Instruction       Interpretation
13:F2D5   8   8   LDA $0040
13:F2D8   8   8   BNE $13:F2D4      ; Wait for the object task to clear.
13:F2DA   8   8   LDA $0A03
13:F2DD   8   8   BIT #$04
13:F2DF   8   8   BEQ $13:F2D4      ; Require player ground bit two.
13:F2E1   8   8   JSL $02E15C       ; Load five-byte properties at $06:E446 for event $59.
13:F2E5   8   8   LDA $28
13:F2E7   8   8   STA $1F57         ; Preserve normal receiver $14 globally.
13:F2EA   8   8   STZ $27           ; Replace the default HP with zero.
13:F2EC   8   8   STZ $3B           ; Clear local byte $3B.
13:F2EE   8   8   LDA #$29
13:F2F0   8   8   STA $11           ; Set flags before facing.
13:F2F2   8   8   LDA #$03
13:F2F4   8   8   STA $26           ; Override contact damage to three.
13:F2F6   8   8   LDA #$06
13:F2F8   8   8   STA $12
13:F2FA   8   8   JSL $02E13F       ; Determine facing using the marker position.
13:F2FE   8   8   LDA $11
13:F300   8   8   STA $38           ; Save the flags for recovery.
13:F302   8   8   REP #$21          ; Clear carry and widen A.
13:F304  16   8   LDA #$00D0
13:F307  16   8   ADC $1E5D
13:F30A  16   8   STA $05           ; Write camera left plus 208 as integer X.
13:F30C  16   8   LDA #$FFE0
13:F30F  16   8   CLC
13:F310  16   8   ADC $1E60
13:F313  16   8   STA $08           ; Write camera top minus 32 as integer Y.
13:F315  16   8   LDA #$FD00
13:F318  16   8   STA $1C           ; Set downward speed to three pixels per step.
13:F31A  16   8   STZ $1A           ; Zero horizontal speed.
13:F31C  16   8   LDA #$ED06
13:F31F  16   8   STA $20           ; Use the normal $06:ED06 box pair.
13:F321  16   8   TDC
13:F322  16   8   STA $1F1F         ; Store the slot base as the room owner.
13:F325  16   8   SEP #$20
13:F327   8   8   LDA #$06
13:F329   8   8   STA $12
13:F32B   8   8   LDA #$08
13:F32D   8   8   STA $39           ; Delay eight visits.
13:F32F   8   8   LDA #$04
13:F331   8   8   STA $02           ; Select entrance dispatch.
13:F333   8   8   STA $1F54         ; Publish value four.
13:F336   8   8   STZ $03           ; Clear the entrance phase.
13:F338   8   8   STZ $01           ; Keep primary zero until filling ends.
13:F33A   8   8   STZ $1F55
13:F33D   8   8   STZ $1F56
13:F340   8   8   LDA #$04
13:F342   8   8   JML $04B967       ; Start script four and return without advancing it.
```

### 13:F346

Run one entrance handler before camera and animation services.

```asm
; Source    M   X   Instruction       Interpretation
13:F346   8   8   LDX $03
13:F348   8   8   JSR ($F353,X)     ; Index five phase words with the unscaled offset.
13:F34B   8   8   JSL $02D636       ; Refresh visibility.
13:F34F   8   8   JML $04B94A       ; Advance the current animation.
```

### 13:F35D

Defer descent while preserving a display row.

```asm
; Source    M   X   Instruction       Interpretation
13:F35D   8   8   DEC $39           ; Decrement the byte delay.
13:F35F   8   8   BNE $13:F371      ; Return until zero.
13:F361   8   8   LDX #$1F
13:F363   8   8   LDA $0480,X
13:F366   8   8   STA $7FCAC0,X     ; Back up 32 bytes to $7F:CAC0.
13:F36A   8   8   DEX
13:F36B   8   8   BPL $13:F363      ; Continue through index zero.
13:F36D   8   8   LDA #$02
13:F36F   8   8   STA $03           ; Select descent.
13:F371   8   8   RTS
```

### 13:F372

Move before testing entry terrain.

```asm
; Source    M   X   Instruction       Interpretation
13:F372   8   8   JSL $02D78E       ; Integrate velocity.
13:F376   8   8   REP #$21
13:F378  16   8   LDA $1E60
13:F37B  16   8   ADC #$0098
13:F37E  16   8   CMP $08           ; Compare camera top plus 152 against actor Y.
13:F380  16   8   SEP #$20
13:F382   8   8   BPL $13:F396      ; BPL bypasses terrain at equality and above the threshold on screen.
13:F384   8   8   JSL $04C0F7       ; Probe only after passing the threshold.
13:F388   8   8   LDA $2B
13:F38A   8   8   BIT #$04
13:F38C   8   8   BEQ $13:F396      ; Require floor bit two.
13:F38E   8   8   LDA #$04
13:F390   8   8   STA $03           ; Advance to settling.
13:F392   8   8   LDA #$14
13:F394   8   8   STA $39           ; Wait twenty updates.
13:F396   8   8   RTS
```

### 13:F397

Test before decrementing.

```asm
; Source    M   X   Instruction       Interpretation
13:F397   8   8   LDA $39
13:F399   8   8   BEQ $13:F39E      ; Only a zero at entry starts the pose.
13:F39B   8   8   DEC $39           ; Count down and return.
13:F39D   8   8   RTS
```

### 13:F39E

Begin the entrance pose.

```asm
; Source    M   X   Instruction       Interpretation
13:F39E   8   8   LDA #$0D
13:F3A0   8   8   JSL $04B967       ; Select script thirteen.
13:F3A4   8   8   LDA #$06
13:F3A6   8   8   STA $03           ; Enter the end-marker wait.
13:F3A8   8   8   RTS
```

### 13:F3A9

Wait for the previous animation marker.

```asm
; Source    M   X   Instruction       Interpretation
13:F3A9   8   8   LDA $0F
13:F3AB   8   8   BPL $13:F3B5      ; Bit seven clear keeps waiting.
13:F3AD   8   8   LDA #$08
13:F3AF   8   8   STA $03           ; Select health filling.
13:F3B1   8   8   LDA #$02
13:F3B3   8   8   STA $39           ; Start a two-visit interval.
13:F3B5   8   8   RTS
```

### 13:F3B6

Pulse health every second dispatch.

```asm
; Source    M   X   Instruction       Interpretation
13:F3B6   8   8   DEC $39           ; Decrement first.
13:F3B8   8   8   BNE $13:F3E9      ; Nonzero returns immediately.
13:F3BA   8   8   LDA #$02
13:F3BC   8   8   STA $39           ; Restart the interval.
13:F3BE   8   8   LDA $27
13:F3C0   8   8   AND #$7F          ; Ignore the HP sign flag.
13:F3C2   8   8   CMP #$20
13:F3C4   8   8   BEQ $13:F3D2      ; A pulse already at 32 releases the player.
13:F3C6   8   8   INC A
13:F3C7   8   8   ORA #$80
13:F3C9   8   8   STA $27           ; Increment and set bit seven, including the pulse reaching 32.
13:F3CB   8   8   LDA #$15
13:F3CD   8   8   JSL $01802B       ; Submit the increment notification.
13:F3D1   8   8   RTS
```

### 13:F3D2

The separate pulse at full health enters combat.

```asm
; Source    M   X   Instruction       Interpretation
13:F3D2   8   8   LDA #$02
13:F3D4   8   8   STA $01           ; Set primary two.
13:F3D6   8   8   JSR $F868         ; Face the player and initialize the decision count.
13:F3D9   8   8   JSL $04D1EF       ; Unlock the player.
13:F3DD   8   8   LDA $001F39
13:F3E1   8   8   BEQ $13:F3E9      ; Gate a separate command at release.
13:F3E3   8   8   LDA #$1A
13:F3E5   8   8   JSL $0084BC       ; Invoke the gated service.
13:F3E9   8   8   RTS
```

### 13:F3EA

Run one action before resolving weapons.

```asm
; Source    M   X   Instruction       Interpretation
13:F3EA   8   8   JSL $04D8D5       ; Set the suppression timer if player HP is zero.
13:F3EE   8   8   JSL $02DF64       ; Process recovery and restore the saved receiver on expiry.
13:F3F2   8   8   LDX $02
13:F3F4   8   8   JSR ($F495,X)     ; Call one action by even byte offset.
13:F3F7   8   8   JSL $04CB74       ; Scan weapons, including the new receiver from this action.
13:F3FB   8   8   BMI $13:F457      ; A negative response starts defeat.
13:F3FD   8   8   BVS $13:F40B      ; Overflow selects alternate handling.
13:F3FF   8   8   BNE $13:F416      ; A nonzero ordinary response selects damage handling.
13:F401   8   8   LDA $27
13:F403   8   8   BEQ $13:F457      ; Zero HP goes to defeat.
13:F405   8   8   JSL $04CB31       ; Check player contact only on the surviving zero-response path.
13:F409   8   8   BRA $13:F46B      ; Publish state.
```

### 13:F40B

Alternate response suppresses the ordinary player pass.

```asm
; Source    M   X   Instruction       Interpretation
13:F40B   8   8   JSR $F482         ; Check the weapon column.
13:F40E   8   8   BCC $13:F46B      ; A nonweak response joins publication.
13:F410   8   8   LDA $27
13:F412   8   8   BEQ $13:F457      ; Zero HP enters defeat.
13:F414   8   8   BRA $13:F437      ; Otherwise interrupt without the ordinary recovery writes.
```

### 13:F416

Ordinary damage can enter a timed stun.

```asm
; Source    M   X   Instruction       Interpretation
13:F416   8   8   JSR $F482         ; Check the same weakness columns.
13:F419   8   8   BCC $13:F443      ; Carry clear skips stun setup.
13:F41B   8   8   LDA #$1E
13:F41D   8   8   STA $39           ; Set a thirty-count timer.
13:F41F   8   8   LDA $2F
13:F421   8   8   BEQ $13:F42B      ; Only airborne hits clear both velocity words.
13:F423   8   8   STZ $1A           ; Zero the four velocity bytes.
13:F425   8   8   STZ $1B
13:F427   8   8   STZ $1C
13:F429   8   8   STZ $1D
13:F42B   8   8   LDA #$0A
13:F42D   8   8   STA $02           ; Select action ten.
13:F42F   8   8   LDA #$0C
13:F431   8   8   JSL $04B967       ; Start script twelve.
13:F435   8   8   BRA $13:F443      ; Join ordinary damage recovery.
```

### 13:F437

Select the alternate interruption.

```asm
; Source    M   X   Instruction       Interpretation
13:F437   8   8   LDA #$0C
13:F439   8   8   STA $02           ; Set action twelve.
13:F43B   8   8   LDA #$0C
13:F43D   8   8   JSL $04B967       ; Start script twelve.
13:F441   8   8   BRA $13:F46B      ; Skip the sixty-count recovery setup.
```

### 13:F443

Install the ordinary recovery receiver.

```asm
; Source    M   X   Instruction       Interpretation
13:F443   8   8   LDA #$21
13:F445   8   8   JSL $018000       ; Submit the hit notification.
13:F449   8   8   LDA #$3C
13:F44B   8   8   STA $37           ; Start sixty recovery ticks.
13:F44D   8   8   LDA #$01
13:F44F   8   8   STA $28           ; Activate receiver one, preserving the saved receiver.
13:F451   8   8   LDA #$0E
13:F453   8   8   TRB $11           ; Clear flags one through three.
13:F455   8   8   BRA $13:F46B      ; Join publication.
```

### 13:F457

Prepare the next dispatch for defeat.

```asm
; Source    M   X   Instruction       Interpretation
13:F457   8   8   LDA #$04
13:F459   8   8   STA $01           ; Set primary four.
13:F45B   8   8   STZ $02           ; Reset action.
13:F45D   8   8   STZ $03           ; Reset phase.
13:F45F   8   8   STZ $3A           ; Repurpose the decision counter as defeat offset zero.
13:F461   8   8   LDA $38
13:F463   8   8   TSB $11           ; Merge the saved flags.
13:F465   8   8   LDA #$0C
13:F467   8   8   JSL $04B967       ; Start script twelve.
```

### 13:F46B

Publish all three state bytes before animation.

```asm
; Source    M   X   Instruction       Interpretation
13:F46B   8   8   LDA $01
13:F46D   8   8   STA $1F54         ; Publish primary.
13:F470   8   8   LDA $02
13:F472   8   8   STA $1F55         ; Publish action.
13:F475   8   8   LDA $03
13:F477   8   8   STA $1F56         ; Publish phase.
13:F47A   8   8   JSL $02D636       ; Refresh camera admission.
13:F47E   8   8   JML $04B94A       ; Advance animation even on the defeat handoff.
```

### 13:F482

Return weakness membership in carry.

```asm
; Source    M   X   Instruction       Interpretation
13:F482   8   8   LDA $1F2F
13:F485   8   8   CMP #$0B
13:F487   8   8   BEQ $13:F493      ; Accept column $0B.
13:F489   8   8   CMP #$14
13:F48B   8   8   BEQ $13:F493      ; Accept $14.
13:F48D   8   8   CMP #$1C
13:F48F   8   8   BEQ $13:F493      ; Accept $1C.
13:F491   8   8   CLC               ; Other columns clear carry.
13:F492   8   8   RTS
```

### 13:F493

Weakness match.

```asm
; Source    M   X   Instruction       Interpretation
13:F493   8   8   SEC               ; Set carry.
13:F494   8   8   RTS
```

### 13:F4A3

Jump and decision phase dispatch.

```asm
; Source    M   X   Instruction       Interpretation
13:F4A3   8   8   LDX $03
13:F4A5   8   8   JMP ($F4A8,X)     ; Read five bank-local words using offset three.
```

### 13:F4B2

Player action $74 postpones the jump.

```asm
; Source    M   X   Instruction       Interpretation
13:F4B2   8   8   LDA $09DA
13:F4B5   8   8   CMP #$74
13:F4B7   8   8   BNE $13:F4C8      ; Other actions prepare velocity immediately.
13:F4B9   8   8   LDA #$08
13:F4BB   8   8   STA $03           ; Select phase eight.
13:F4BD   8   8   LDA #$1E
13:F4BF   8   8   STA $39           ; Wait for thirty qualifying updates.
13:F4C1   8   8   LDA #$0D
13:F4C3   8   8   JSL $04B967       ; Select script thirteen.
13:F4C7   8   8   RTS
```

### 13:F4C8

Prepare a normal or field-assisted jump without moving.

```asm
; Source    M   X   Instruction       Interpretation
13:F4C8   8   8   REP #$20
13:F4CA  16   8   LDA #$0100
13:F4CD  16   8   STA $1A           ; Start at one pixel right per update.
13:F4CF  16   8   LDA #$0400
13:F4D2  16   8   STA $1C           ; Set upward velocity to four pixels.
13:F4D4  16   8   SEP #$20
13:F4D6   8   8   LDA #$02
13:F4D8   8   8   STA $03           ; Enter crouch.
13:F4DA   8   8   LDA $11
13:F4DC   8   8   BIT #$40
13:F4DE   8   8   BNE $13:F4E4      ; Facing right retains the positive word.
13:F4E0   8   8   LDA #$FF
13:F4E2   8   8   STA $1B           ; Set its high byte to $FF for minus one pixel.
13:F4E4   8   8   LDA $7FCD90
13:F4E8   8   8   BEQ $13:F4EE      ; A zero field latch retains the normal jump.
13:F4EA   8   8   LDA #$06
13:F4EC   8   8   STA $1D           ; Otherwise increase launch speed to six.
13:F4EE   8   8   LDA #$40
13:F4F0   8   8   STA $1E           ; Set acceleration to 64 subpixels.
13:F4F2   8   8   LDA #$02
13:F4F4   8   8   JSL $04B967       ; Start script two.
13:F4F8   8   8   RTS
```

### 13:F4F9

Apply the first movement without a terrain probe.

```asm
; Source    M   X   Instruction       Interpretation
13:F4F9   8   8   LDA $0F
13:F4FB   8   8   BPL $13:F511      ; Wait for bit seven.
13:F4FD   8   8   LDA #$01
13:F4FF   8   8   STA $2F           ; Mark airborne.
13:F501   8   8   JSL $02D6F8       ; Integrate velocity after subtracting acceleration.
13:F505   8   8   LDA #$04
13:F507   8   8   STA $03           ; Select flight.
13:F509   8   8   STZ $39           ; Reset the descent latch.
13:F50B   8   8   LDA #$03
13:F50D   8   8   JSL $04B967       ; Select script three.
13:F511   8   8   RTS
```

### 13:F512

Resolve descent onset, then test floor before side contact.

```asm
; Source    M   X   Instruction       Interpretation
13:F512   8   8   JSL $02D6F8       ; Integrate with the current acceleration.
13:F516   8   8   LDA $39
13:F518   8   8   BNE $13:F52A      ; Skip the onset test once latched.
13:F51A   8   8   LDA $1D
13:F51C   8   8   BPL $13:F52A      ; Nonnegative native vertical speed includes zero.
13:F51E   8   8   INC $39           ; Latch the first downward step.
13:F520   8   8   LDA #$20
13:F522   8   8   STA $1E           ; Halve acceleration for subsequent steps.
13:F524   8   8   LDA #$04
13:F526   8   8   JSL $04B967       ; Select script four.
13:F52A   8   8   JSL $04C0F7       ; Resolve terrain.
13:F52E   8   8   LDA $2B
13:F530   8   8   BIT #$04
13:F532   8   8   BNE $13:F53C      ; Floor bit two takes priority over wall bits.
13:F534   8   8   BIT #$03
13:F536   8   8   BEQ $13:F55F      ; No side contact returns.
13:F538   8   8   STZ $1B           ; Clear only the high byte of horizontal velocity on side contact.
13:F53A   8   8   BRA $13:F55F      ; Return.
```

### 13:F53C

Land and emit paired effects.

```asm
; Source    M   X   Instruction       Interpretation
13:F53C   8   8   LDA #$06
13:F53E   8   8   STA $03           ; Enter landing.
13:F540   8   8   STZ $2F           ; Clear airborne.
13:F542   8   8   LDA #$14
13:F544   8   8   LDX #$02
13:F546   8   8   LDY #$01
13:F548   8   8   JSL $04D5A2       ; Request a twenty-update shake with X two and Y one.
13:F54C   8   8   LDA #$0A
13:F54E   8   8   STA $39           ; Write ten to the phase timer.
13:F550   8   8   LDA #$48
13:F552   8   8   JSL $01802B       ; Submit the landing notification.
13:F556   8   8   LDA #$05
13:F558   8   8   JSL $04B967       ; Start script five.
13:F55C   8   8   JMP $F83A         ; Tail-call the paired effect helper.
```

### 13:F55F

Flight return.

```asm
; Source    M   X   Instruction       Interpretation
13:F55F   8   8   RTS               ; Resume the combat scan.
```

### 13:F560

Consume a decision count only on an end marker.

```asm
; Source    M   X   Instruction       Interpretation
13:F560   8   8   LDA $0F
13:F562   8   8   BPL $13:F5BF      ; Nonterminal animation skips the decision.
13:F564   8   8   DEC $3A           ; Decrement the landing counter.
13:F566   8   8   BNE $13:F5B5      ; A remaining count changes script but leaves this phase active.
13:F568   8   8   STZ $03           ; Clear phase for a new action.
13:F56A   8   8   JSL $02E13F       ; Refresh facing.
13:F56E   8   8   JSL $04BE35       ; Always draw before checking the field.
13:F572   8   8   AND #$03
13:F574   8   8   BEQ $13:F5A2      ; A zero low pair selects dash.
13:F576   8   8   LDA $7FCD90
13:F57A   8   8   BNE $13:F5A2      ; A latched field forces dash on other draws.
13:F57C   8   8   LDA $27
13:F57E   8   8   CMP #$10
13:F580   8   8   BPL $13:F594      ; BPL tests bit seven of the byte subtraction HP minus $10. It does not mask the HP flag.
13:F582   8   8   LDA $05
13:F584   8   8   CMP #$50
13:F586   8   8   BCC $13:F594      ; Integer X low byte below $50 rejects the field.
13:F588   8   8   CMP #$B0
13:F58A   8   8   BCS $13:F594      ; $B0 and above also reject it.
13:F58C   8   8   LDA #$08
13:F58E   8   8   STA $02           ; Select action eight.
13:F590   8   8   STZ $03           ; Start at phase zero.
13:F592   8   8   BRA $13:F5BF      ; Return to the combat scan.
```

### 13:F594

A second draw distinguishes throw types.

```asm
; Source    M   X   Instruction       Interpretation
13:F594   8   8   JSL $04BE35       ; Draw only on the throw path.
13:F598   8   8   AND #$01
13:F59A   8   8   ASL A
13:F59B   8   8   CLC
13:F59C   8   8   ADC #$04
13:F59E   8   8   STA $02           ; Store four for single or six for double.
13:F5A0   8   8   BRA $13:F5BF      ; Exit.
```

### 13:F5A2

Begin dash windup before changing geometry.

```asm
; Source    M   X   Instruction       Interpretation
13:F5A2   8   8   LDA #$02
13:F5A4   8   8   STA $02           ; Select action two.
13:F5A6   8   8   LDA #$0D
13:F5A8   8   8   STA $28           ; Install receiver $0D.
13:F5AA   8   8   STA $1F57         ; Save it for recovery.
13:F5AD   8   8   LDA #$08
13:F5AF   8   8   JSL $04B967       ; Start script eight.
13:F5B3   8   8   BRA $13:F5BF      ; Exit.
```

### 13:F5B5

Keep landing phase six for another decision marker.

```asm
; Source    M   X   Instruction       Interpretation
13:F5B5   8   8   JSL $02E13F       ; Refresh facing.
13:F5B9   8   8   LDA #$00
13:F5BB   8   8   JSL $04B967       ; Set script zero without entering another jump.
13:F5BF   8   8   RTS
```

### 13:F5C0

Count only qualified waits.

```asm
; Source    M   X   Instruction       Interpretation
13:F5C0   8   8   LDA $0F
13:F5C2   8   8   BPL $13:F5CA      ; Ignore ticks without the end flag.
13:F5C4   8   8   DEC $39           ; Decrement the wait byte.
13:F5C6   8   8   BNE $13:F5CA      ; Stay here through nonzero results.
13:F5C8   8   8   STZ $03           ; Return to ready.
13:F5CA   8   8   RTS
```

### 13:F5CB

Dash phases.

```asm
; Source    M   X   Instruction       Interpretation
13:F5CB   8   8   LDX $03
13:F5CD   8   8   JMP ($F5D0,X)     ; Dispatch four local phases.
```

### 13:F5D8

Windup switches geometry only on the terminal marker.

```asm
; Source    M   X   Instruction       Interpretation
13:F5D8   8   8   JSR $F7DA         ; Rotate the saved-color working row.
13:F5DB   8   8   LDA $0F
13:F5DD   8   8   BPL $13:F607      ; Nonterminal windup does not move.
13:F5DF   8   8   LDA #$02
13:F5E1   8   8   STA $03           ; Select movement.
13:F5E3   8   8   LDA #$06
13:F5E5   8   8   STA $26           ; Raise contact damage to six.
13:F5E7   8   8   LDA #$09
13:F5E9   8   8   JSL $04B967       ; Start script nine.
13:F5ED   8   8   REP #$20
13:F5EF  16   8   LDA #$ED10
13:F5F2  16   8   STA $20           ; Switch to dash geometry.
13:F5F4  16   8   LDA #$0400
13:F5F7  16   8   STA $1A           ; Set positive four-pixel velocity.
13:F5F9  16   8   STZ $1C           ; Clear vertical speed.
13:F5FB  16   8   SEP #$20
13:F5FD   8   8   LDA $11
13:F5FF   8   8   BIT #$40
13:F601   8   8   BNE $13:F607      ; Right-facing retains positive X.
13:F603   8   8   LDA #$FC
13:F605   8   8   STA $1B           ; Left-facing replaces the high byte with $FC.
13:F607   8   8   RTS
```

### 13:F608

Move and request effects before checking walls.

```asm
; Source    M   X   Instruction       Interpretation
13:F608   8   8   JSR $F7DA         ; Rotate the row.
13:F60B   8   8   JSL $02D78E       ; Integrate velocity without acceleration.
13:F60F   8   8   JSR $F812         ; Step the movement-only dust counter.
13:F612   8   8   LDA $09CC
13:F615   8   8   AND #$07
13:F617   8   8   BNE $13:F61F      ; Every eighth global tick passes the gate.
13:F619   8   8   LDA #$73
13:F61B   8   8   JSL $018000       ; Submit the gated command.
13:F61F   8   8   LDA $7FCD90
13:F623   8   8   BNE $13:F62A      ; A latched field selects a different effect.
13:F625   8   8   JSR $F979         ; Choose the ordinary dash effect.
13:F628   8   8   BRA $13:F62D      ; Continue to terrain.
```

### 13:F62A

Field-active effect selection.

```asm
; Source    M   X   Instruction       Interpretation
13:F62A   8   8   JSR $F9A0         ; Request the field variant. A successful allocation leaves 16-bit X.
```

### 13:F62D

Wall contact suppresses capture even on overlapping updates.

```asm
; Source    M   X   Instruction       Interpretation
13:F62D   8   8   JSL $04C0F7       ; Resolve terrain first. The field path can enter with word indexes. The following probe explicitly widens indexes.
13:F631   8   8   LDA $2B
13:F633   8   8   BIT #$03
13:F635   8   8   BNE $13:F65D      ; Either side bit goes to stop without a player probe.
13:F637   8   8   REP #$10
13:F639   8  16   LDX #$ED1A        ; Select the short-lived probe descriptor.
13:F63C   8  16   STX $20           ; Temporarily install it.
13:F63E   8  16   LDX #$09D8
13:F641   8  16   JSL $04CC5C       ; Probe the player at $09D8.
13:F645   8  16   LDX #$ED10
13:F648   8  16   STX $20           ; Restore dash geometry before testing carry.
13:F64A   8  16   SEP #$10
13:F64C   8   8   BCC $13:F667      ; A miss continues dashing.
13:F64E   8   8   JSR $F87C         ; Attempt capture without testing allocation afterward.
13:F651   8   8   LDA #$04
13:F653   8   8   STA $03           ; Select stop even when full.
13:F655   8   8   LDA #$0A
13:F657   8   8   JSL $04B967       ; Start script ten.
13:F65B   8   8   BRA $13:F667      ; Return.
```

### 13:F65D

Wall stop.

```asm
; Source    M   X   Instruction       Interpretation
13:F65D   8   8   LDA #$04
13:F65F   8   8   STA $03           ; Select phase four.
13:F661   8   8   LDA #$0A
13:F663   8   8   JSL $04B967       ; Start script ten without a capture request.
13:F667   8   8   RTS
```

### 13:F668

Continue rotating until the stop pose completes.

```asm
; Source    M   X   Instruction       Interpretation
13:F668   8   8   JSR $F7DA         ; Rotate on the final stop visit too.
13:F66B   8   8   LDA $0F
13:F66D   8   8   BPL $13:F679      ; Wait for bit seven.
13:F66F   8   8   LDA #$06
13:F671   8   8   STA $03           ; Enter restoration.
13:F673   8   8   LDA #$00
13:F675   8   8   JSL $04B967       ; Set script zero.
13:F679   8   8   RTS
```

### 13:F67A

Normal dash recovery leaves contact damage unchanged.

```asm
; Source    M   X   Instruction       Interpretation
13:F67A   8   8   JSR $F800         ; Step the row restoration.
13:F67D   8   8   BCS $13:F691      ; Carry set waits.
13:F67F   8   8   JSR $F868         ; Return to ready and draw a landing count.
13:F682   8   8   LDA #$14
13:F684   8   8   STA $28           ; Restore receiver $14.
13:F686   8   8   STA $1F57         ; Update the recovery copy.
13:F689   8   8   LDA #$06
13:F68B   8   8   STA $20           ; Restore descriptor low byte.
13:F68D   8   8   LDA #$ED
13:F68F   8   8   STA $21           ; Complete $ED06. This path omits the contact reset at $13:F775.
13:F691   8   8   RTS
```

### 13:F692

Single throw.

```asm
; Source    M   X   Instruction       Interpretation
13:F692   8   8   LDX $03
13:F694   8   8   JMP ($F697,X)     ; Index three phases.
```

### 13:F69D

Prepare one horizontal release.

```asm
; Source    M   X   Instruction       Interpretation
13:F69D   8   8   LDA #$06
13:F69F   8   8   JSL $04B967       ; Start script six.
13:F6A3   8   8   LDA #$02
13:F6A5   8   8   STA $03           ; Select marker wait.
13:F6A7   8   8   RTS
```

### 13:F6A8

A failed allocation still consumes the release.

```asm
; Source    M   X   Instruction       Interpretation
13:F6A8   8   8   LDA $0F
13:F6AA   8   8   BIT #$40
13:F6AC   8   8   BEQ $13:F6B5      ; Wait for bit six.
13:F6AE   8   8   JSR $F8A9         ; Request the horizontal orb.
13:F6B1   8   8   LDA #$04
13:F6B3   8   8   STA $03           ; Advance regardless of availability.
13:F6B5   8   8   RTS
```

### 13:F6B6

Finish the single throw.

```asm
; Source    M   X   Instruction       Interpretation
13:F6B6   8   8   LDA $0F
13:F6B8   8   8   BPL $13:F6C3      ; Wait for bit seven.
13:F6BA   8   8   LDA #$00
13:F6BC   8   8   JSL $04B967       ; Reset the script.
13:F6C0   8   8   JMP $F868         ; Return to ready.
```

### 13:F6C3

Single throw wait return.

```asm
; Source    M   X   Instruction       Interpretation
13:F6C3   8   8   RTS               ; Keep the current phase.
```

### 13:F6C4

Double throw.

```asm
; Source    M   X   Instruction       Interpretation
13:F6C4   8   8   LDX $03
13:F6C6   8   8   JMP ($F6C9,X)     ; Index four phases.
```

### 13:F6D1

Begin the double throw.

```asm
; Source    M   X   Instruction       Interpretation
13:F6D1   8   8   LDA #$07
13:F6D3   8   8   JSL $04B967       ; Select script seven.
13:F6D7   8   8   LDA #$02
13:F6D9   8   8   STA $03           ; Await the first marker.
13:F6DB   8   8   RTS
```

### 13:F6DC

Remember the first release.

```asm
; Source    M   X   Instruction       Interpretation
13:F6DC   8   8   LDA $0F
13:F6DE   8   8   BIT #$40
13:F6E0   8   8   BEQ $13:F6EB      ; Wait for bit six.
13:F6E2   8   8   STA $39           ; Save the nonzero flag byte.
13:F6E4   8   8   JSR $F8A9         ; Attempt a horizontal orb.
13:F6E7   8   8   LDA #$04
13:F6E9   8   8   STA $03           ; Await the second edge.
13:F6EB   8   8   RTS
```

### 13:F6EC

Require a clear interval between releases.

```asm
; Source    M   X   Instruction       Interpretation
13:F6EC   8   8   LDA $0F
13:F6EE   8   8   BIT #$40
13:F6F0   8   8   BEQ $13:F6FE      ; Clear marker arms the next edge.
13:F6F2   8   8   LDA $39
13:F6F4   8   8   BNE $13:F6EB      ; A still-set latch suppresses duplicate attempts.
13:F6F6   8   8   JSR $F8E4         ; Request a vertical orb only after rearming.
13:F6F9   8   8   LDA #$06
13:F6FB   8   8   STA $03           ; Advance even if the pool was full.
13:F6FD   8   8   RTS
```

### 13:F6FE

Arm the second marker.

```asm
; Source    M   X   Instruction       Interpretation
13:F6FE   8   8   STZ $39           ; Clear the first release latch.
13:F700   8   8   RTS
```

### 13:F701

Finish the double throw.

```asm
; Source    M   X   Instruction       Interpretation
13:F701   8   8   LDA $0F
13:F703   8   8   BPL $13:F70E      ; Wait for bit seven.
13:F705   8   8   LDA #$00
13:F707   8   8   JSL $04B967       ; Reset script.
13:F70B   8   8   JMP $F868         ; Return to ready.
```

### 13:F70E

Double throw wait return.

```asm
; Source    M   X   Instruction       Interpretation
13:F70E   8   8   RTS               ; Keep the current phase.
```

### 13:F70F

Field release.

```asm
; Source    M   X   Instruction       Interpretation
13:F70F   8   8   LDX $03
13:F711   8   8   JMP ($F714,X)     ; Index three phases.
```

### 13:F71A

Start the field animation.

```asm
; Source    M   X   Instruction       Interpretation
13:F71A   8   8   LDA #$02
13:F71C   8   8   STA $03           ; Advance to release wait.
13:F71E   8   8   LDA #$0B
13:F720   8   8   JSL $04B967       ; Select script eleven.
13:F724   8   8   RTS
```

### 13:F725

Set the field latch independently of allocation.

```asm
; Source    M   X   Instruction       Interpretation
13:F725   8   8   LDA $0F
13:F727   8   8   BIT #$40
13:F729   8   8   BEQ $13:F736      ; Require bit six.
13:F72B   8   8   JSR $F91E         ; Attempt projectile $22 subtype four.
13:F72E   8   8   LDA #$04
13:F730   8   8   STA $03           ; Advance phase.
13:F732   8   8   STA $7FCD90       ; Store four to the field byte without checking allocation.
13:F736   8   8   RTS
```

### 13:F737

Finish the field pose.

```asm
; Source    M   X   Instruction       Interpretation
13:F737   8   8   LDA $0F
13:F739   8   8   BPL $13:F736      ; Wait until bit seven.
13:F73B   8   8   LDA #$00
13:F73D   8   8   JSL $04B967       ; Reset script.
13:F741   8   8   JMP $F868         ; Return to ready.
```

### 13:F744

Airborne stun defers its timer.

```asm
; Source    M   X   Instruction       Interpretation
13:F744   8   8   LDA $2F
13:F746   8   8   BEQ $13:F751      ; A grounded stun goes to the countdown.
13:F748   8   8   JSL $02D6F8       ; Integrate the current acceleration.
13:F74C   8   8   JSL $04C0F7       ; Resolve terrain and return without decrementing.
13:F750   8   8   RTS
```

### 13:F751

Grounded stun countdown.

```asm
; Source    M   X   Instruction       Interpretation
13:F751   8   8   DEC $39           ; Decrement once.
13:F753   8   8   BNE $13:F75C      ; Wait through nonzero results.
13:F755   8   8   LDA #$5A
13:F757   8   8   STA $37           ; Set recovery to ninety.
13:F759   8   8   JMP $F868         ; Select ready.
```

### 13:F75C

Stun wait return.

```asm
; Source    M   X   Instruction       Interpretation
13:F75C   8   8   RTS               ; Preserve stun.
```

### 13:F75D

Interruption restores normal contact damage explicitly.

```asm
; Source    M   X   Instruction       Interpretation
13:F75D   8   8   REP #$20
13:F75F  16   8   LDX #$1E
13:F761  16   8   LDA $7FCAC0,X
13:F765  16   8   STA $0480,X       ; Copy from the saved WRAM row.
13:F768  16   8   DEX
13:F769  16   8   DEX
13:F76A  16   8   BPL $13:F761      ; Step through sixteen words in reverse.
13:F76C  16   8   SEP #$20
13:F76E   8   8   LDA #$01
13:F770   8   8   STA $00A1         ; Mark the palette dirty.
13:F773   8   8   LDA #$03
13:F775   8   8   STA $26           ; Restore contact damage three.
13:F777   8   8   LDA #$14
13:F779   8   8   STA $28           ; Install normal receiver.
13:F77B   8   8   STA $1F57         ; Reset its backup.
13:F77E   8   8   LDA #$06
13:F780   8   8   STA $20           ; Restore descriptor low byte.
13:F782   8   8   LDA #$ED
13:F784   8   8   STA $21           ; Finish $ED06.
13:F786   8   8   JMP $F868         ; Select ready.
```

### 13:F78A

Defeat reuses the former landing count.

```asm
; Source    M   X   Instruction       Interpretation
13:F78A   8   8   LDX $3A
13:F78C   8   8   JMP ($F78F,X)     ; Dispatch by byte $3A.
```

### 13:F795

Defeat initializer.

```asm
; Source    M   X   Instruction       Interpretation
13:F795   8   8   LDX #$1F
13:F797   8   8   LDA $7FCAC0,X
13:F79B   8   8   STA $0480,X       ; Restore the working row.
13:F79E   8   8   DEX
13:F79F   8   8   BPL $13:F797      ; Copy 32 bytes.
13:F7A1   8   8   LDA #$01
13:F7A3   8   8   STA $00A1         ; Mark the palette dirty.
13:F7A6   8   8   STZ $0B           ; Clear subtype.
13:F7A8   8   8   JSL $02E0BA       ; Reset common state, increment offset $3A twice and clear the room owner.
13:F7AC   8   8   LDA #$46
13:F7AE   8   8   STA $39           ; Replace the shared sixty-count default with seventy.
```

### 13:F7B0

The first defeat decrement occurs immediately.

```asm
; Source    M   X   Instruction       Interpretation
13:F7B0   8   8   JML $02E0E6       ; Enter the shared countdown on this same update. It tests before decrement and waits for the completion sign afterward.
```

### 13:F7B4

Ordinary route completion.

```asm
; Source    M   X   Instruction       Interpretation
13:F7B4   8   8   LDA #$80
13:F7B6   8   8   TRB $1F3F         ; Clear display flag seven.
13:F7B9   8   8   JSL $04D8CF       ; Test for the rematch stage.
13:F7BD   8   8   BEQ $13:F7C9      ; Equal selects the alternate exit.
13:F7BF   8   8   LDA #$FF
13:F7C1   8   8   STA $1FC6         ; Store $FF to the stage reward byte.
13:F7C4   8   8   INC $1F36         ; Increment the transition selector.
13:F7C7   8   8   BRA $13:F7D2      ; Share retirement.
```

### 13:F7C9

Rematch return and common release.

```asm
; Source    M   X   Instruction       Interpretation
13:F7C9   8   8   JSL $04D8E1       ; Select checkpoint one and transition $80.
13:F7CD   8   8   LDA #$20
13:F7CF   8   8   TSB $1FDA         ; Set bit five of the rematch outcome mask.
13:F7D2   8   8   JML $02D928       ; Release the actor without clearing the source marker.
```

### 13:F7DA

Rotate the last fifteen working words.

```asm
; Source    M   X   Instruction       Interpretation
13:F7DA   8   8   REP #$20
13:F7DC  16   8   LDA $049E
13:F7DF  16   8   STA $0000         ; Save the last word.
13:F7E2  16   8   LDX #$1A
13:F7E4  16   8   LDA $0482,X
13:F7E7  16   8   STA $0484,X       ; Move one word to the right.
13:F7EA  16   8   DEX
13:F7EB  16   8   DEX
13:F7EC  16   8   BPL $13:F7E4      ; Iterate backward without overwriting the source.
13:F7EE  16   8   LDA $0000
13:F7F1  16   8   STA $0482         ; Wrap the last word to the second position.
13:F7F4  16   8   SEP #$20
13:F7F6   8   8   LDA #$01
13:F7F8   8   8   STA $00A1         ; Mark a full upload pending.
13:F7FB   8   8   RTS
```

### 13:F800

Check the sixteen-word restore target.

```asm
; Source    M   X   Instruction       Interpretation
13:F800   8   8   REP #$30
13:F802  16  16   LDA #$0010
13:F805  16  16   STA $0008         ; Set the word count.
13:F808  16  16   LDX #$0180
13:F80B  16  16   JSL $02E016       ; Compare $0480 with $7F:CAC0 via offset $0180. Only words already equal count on this visit.
13:F80F  16  16   SEP #$30          ; Reset widths without changing carry.
13:F811   8   8   RTS
```

### 13:F812

The local dash counter tests equality, not low bits.

```asm
; Source    M   X   Instruction       Interpretation
13:F812   8   8   INC $35           ; Count a moving dash pass.
13:F814   8   8   LDA $35
13:F816   8   8   CMP #$04
13:F818   8   8   BNE $13:F839      ; Only an exact four emits dust.
13:F81A   8   8   STZ $35           ; Clear before allocation.
13:F81C   8   8   REP #$20
13:F81E  16   8   LDA #$001C
13:F821  16   8   STA $0000         ; Set distance 28.
13:F824  16   8   LDA #$0018
13:F827  16   8   STA $0002         ; Offset 24.
13:F82A  16   8   STZ $0004         ; Clear lateral speed.
13:F82D  16   8   LDA #$00C0
13:F830  16   8   STA $0006         ; Set vertical speed 192.
13:F833  16   8   SEP #$20
13:F835   8   8   JSL $02DF8A       ; Request one trail effect.
13:F839   8   8   RTS
```

### 13:F83A

Request two mirrored landing effects.

```asm
; Source    M   X   Instruction       Interpretation
13:F83A   8   8   REP #$20
13:F83C  16   8   LDA #$0018
13:F83F  16   8   STA $0000         ; Set distance 24.
13:F842  16   8   LDA #$0018
13:F845  16   8   STA $0002         ; Offset 24.
13:F848  16   8   STZ $0004         ; Clear lateral speed.
13:F84B  16   8   LDA #$00C0
13:F84E  16   8   STA $0006         ; Set upward speed.
13:F851  16   8   SEP #$20
13:F853   8   8   JSL $02DF8A       ; Submit the first request.
13:F857   8   8   LDA $11
13:F859   8   8   EOR #$40
13:F85B   8   8   STA $11           ; Toggle facing.
13:F85D   8   8   JSL $02DF8A       ; Submit the second request.
13:F861   8   8   LDA $11
13:F863   8   8   EOR #$40
13:F865   8   8   STA $11           ; Restore facing.
13:F867   8   8   RTS
```

### 13:F868

Reset the action and phase while choosing a landing count.

```asm
; Source    M   X   Instruction       Interpretation
13:F868   8   8   JSL $02E13F       ; Face the player.
13:F86C   8   8   JSL $04BE35       ; Draw once.
13:F870   8   8   AND #$03
13:F872   8   8   BNE $13:F875      ; Keep one through three.
13:F874   8   8   INC A             ; Replace zero with one.
13:F875   8   8   STA $3A           ; Save the decision count.
13:F877   8   8   STZ $02           ; Select jump.
13:F879   8   8   STZ $03           ; Start at phase zero.
13:F87B   8   8   RTS
```

### 13:F87C

Capture uses a smaller initialization than the two orb roles.

```asm
; Source    M   X   Instruction       Interpretation
13:F87C   8   8   REP #$10
13:F87E   8  16   JSL $02D8DE       ; Allocate a 64-byte projectile.
13:F882   8  16   BNE $13:F8A6      ; On failure restore widths.
13:F884   8  16   INC $0000,X       ; Mark occupied.
13:F887   8  16   LDA #$22
13:F889   8  16   STA $000A,X       ; Write ID $22.
13:F88C   8  16   LDA #$02
13:F88E   8  16   STA $0028,X       ; Set receiver two.
13:F891   8  16   STZ $000B,X       ; Set subtype zero.
13:F894   8  16   REP #$20
13:F896  16  16   LDA $09DD
13:F899  16  16   STA $0005,X       ; Copy integer player X.
13:F89C  16  16   LDA $09E0
13:F89F  16  16   STA $0008,X       ; Copy integer player Y.
13:F8A2  16  16   TDC
13:F8A3  16  16   STA $0038,X       ; Save the owner slot address.
```

### 13:F8A6

End the capture attempt.

```asm
; Source    M   X   Instruction       Interpretation
13:F8A6  16  16   SEP #$30          ; Normalize widths. Failure enters with byte A.
13:F8A8   8   8   RTS
```

### 13:F8A9

Horizontal orb at the first marker.

```asm
; Source    M   X   Instruction       Interpretation
13:F8A9   8   8   REP #$10
13:F8AB   8  16   JSL $02D8DE       ; Allocate a projectile.
13:F8AF   8  16   BNE $13:F8E1      ; Failure skips initialization.
13:F8B1   8  16   JSR $F949         ; Apply common ownership fields.
13:F8B4   8  16   LDA #$02
13:F8B6   8  16   STA $000B,X       ; Select subtype two.
13:F8B9   8  16   LDY #$0000
13:F8BC   8  16   LDA $11
13:F8BE   8  16   BIT #$40
13:F8C0   8  16   BEQ $13:F8C5      ; Use word displacement zero when facing left.
13:F8C2   8  16   LDY #$0002        ; Select the right-facing word.
13:F8C5   8  16   REP #$21
13:F8C7  16  16   STZ $001C,X       ; Clear vertical speed.
13:F8CA  16  16   LDA $ED2A,Y
13:F8CD  16  16   STA $001A,X       ; Store horizontal speed of three pixels in the facing direction.
13:F8D0  16  16   LDA $05
13:F8D2  16  16   ADC $ED22,Y
13:F8D5  16  16   STA $0005,X       ; Integer X plus signed eighteen.
13:F8D8  16  16   LDA $08
13:F8DA  16  16   SEC
13:F8DB  16  16   SBC #$000B
13:F8DE  16  16   STA $0008,X       ; Integer Y minus eleven.
```

### 13:F8E1

Common orb return.

```asm
; Source    M   X   Instruction       Interpretation
13:F8E1  16  16   SEP #$30          ; Restore byte widths on success or failure.
13:F8E3   8   8   RTS
```

### 13:F8E4

Vertical orb on the second marker.

```asm
; Source    M   X   Instruction       Interpretation
13:F8E4   8   8   REP #$10
13:F8E6   8  16   JSL $02D8DE       ; Allocate independently.
13:F8EA   8  16   BNE $13:F8E1      ; Failure skips launch.
13:F8EC   8  16   JSR $F949         ; Apply common ownership fields.
13:F8EF   8  16   LDA #$02
13:F8F1   8  16   STA $000B,X       ; Use the same orb subtype.
13:F8F4   8  16   LDY #$0000
13:F8F7   8  16   LDA $11
13:F8F9   8  16   BIT #$40
13:F8FB   8  16   BEQ $13:F900      ; Facing left uses the first word.
13:F8FD   8  16   LDY #$0002        ; Otherwise select the second.
13:F900   8  16   REP #$21
13:F902  16  16   STZ $001A,X       ; Clear X velocity.
13:F905  16  16   LDA #$0300
13:F908  16  16   STA $001C,X       ; Three pixels upward.
13:F90B  16  16   LDA $05
13:F90D  16  16   ADC $ED26,Y
13:F910  16  16   STA $0005,X       ; Spawn fourteen pixels opposite the facing direction.
13:F913  16  16   LDA $08
13:F915  16  16   SEC
13:F916  16  16   SBC #$0013
13:F919  16  16   STA $0008,X       ; Spawn nineteen pixels above.
13:F91C  16  16   BRA $13:F8E1      ; Join the shared return.
```

### 13:F91E

Field projectile allocation.

```asm
; Source    M   X   Instruction       Interpretation
13:F91E   8   8   SEP #$20
13:F920   8   8   REP #$10
13:F922   8  16   JSL $02D8DE       ; Try the same pool.
13:F926   8  16   BNE $13:F946      ; Failure does not cancel the caller latch.
13:F928   8  16   JSR $F949         ; Apply common fields.
13:F92B   8  16   LDA #$04
13:F92D   8  16   STA $000B,X       ; Write subtype four.
13:F930   8  16   REP #$20
13:F932  16  16   LDA $05
13:F934  16  16   STA $0005,X       ; Copy body X.
13:F937  16  16   LDA $08
13:F939  16  16   SEC
13:F93A  16  16   SBC #$0020
13:F93D  16  16   STA $0008,X       ; Subtract 32 from body Y.
13:F940  16  16   LDA #$0200
13:F943  16  16   STA $001C,X       ; Set upward speed two.
```

### 13:F946

Normalize after the field request.

```asm
; Source    M   X   Instruction       Interpretation
13:F946  16  16   SEP #$30          ; Failure enters with byte A and success with word A.
13:F948   8   8   RTS
```

### 13:F949

Common setup for orb and field.

```asm
; Source    M   X   Instruction       Interpretation
13:F949   8  16   REP #$10
13:F94B   8  16   INC $0000,X       ; Mark occupied.
13:F94E   8  16   LDA #$22
13:F950   8  16   STA $000A,X       ; Write ID $22.
13:F953   8  16   STZ $0001,X       ; Reset primary state.
13:F956   8  16   LDA $18
13:F958   8  16   STA $0018,X       ; Copy resource selector.
13:F95B   8  16   LDA #$02
13:F95D   8  16   STA $0028,X       ; Set receiver two.
13:F960   8  16   LDA $16
13:F962   8  16   INC A
13:F963   8  16   STA $0016,X       ; Increment the assembly selector.
13:F966   8  16   LDA $11
13:F968   8  16   ORA $38
13:F96A   8  16   CLC
13:F96B   8  16   ADC #$02
13:F96D   8  16   STA $0011,X       ; Merge current and saved flags then add two.
13:F970   8  16   REP #$20
13:F972  16  16   TDC
13:F973  16  16   STA $0038,X       ; Write parent D as a low WRAM address.
13:F976  16  16   SEP #$20          ; Return with A byte and X still word.
13:F978   8  16   RTS
```

### 13:F979

Ordinary periodic dash effect.

```asm
; Source    M   X   Instruction       Interpretation
13:F979   8   8   LDA $09CC
13:F97C   8   8   AND #$03
13:F97E   8   8   BNE $13:F99D      ; Require the global tick divisible by four.
13:F980   8   8   JSL $04BE35       ; Draw before checking allocation.
13:F984   8   8   AND #$03
13:F986   8   8   TAY
13:F987   8   8   LDA $ED2E,Y       ; Use the four entries at $06:ED2E.
13:F98A   8   8   STA $0000         ; Save the effect subtype.
13:F98D   8   8   REP #$10
13:F98F   8  16   JSL $02D859       ; Request a 32-byte effect slot.
13:F993   8  16   BNE $13:F99D      ; Failure still spent the draw.
13:F995   8  16   JSR $F9CA         ; Fill the slot.
13:F998   8  16   LDA #$2B
13:F99A   8  16   STA $000A,X       ; Set type $2B.
```

### 13:F99D

Common short-circuit return.

```asm
; Source    M   X   Instruction       Interpretation
13:F99D   8  16   SEP #$30          ; Force byte registers from either incoming index width.
13:F99F   8   8   RTS
```

### 13:F9A0

The active field still consumes a random value.

```asm
; Source    M   X   Instruction       Interpretation
13:F9A0   8   8   LDA $09CC
13:F9A3   8   8   AND #$03
13:F9A5   8   8   BNE $13:F99D      ; Use the same global gate.
13:F9A7   8   8   JSL $04BE35       ; Draw even though the subtype will be overwritten.
13:F9AB   8   8   AND #$03
13:F9AD   8   8   TAY
13:F9AE   8   8   LDA $ED2E,Y
13:F9B1   8   8   STA $0000         ; Stage the ordinary selector.
13:F9B4   8   8   REP #$10
13:F9B6   8  16   JSL $02D859       ; Request a small slot.
13:F9BA   8  16   BNE $13:F99D      ; Failure joins the width reset.
13:F9BC   8  16   JSR $F9CA         ; Fill the effect.
13:F9BF   8  16   LDA #$23
13:F9C1   8  16   STA $000A,X       ; Replace the effect ID with $23.
13:F9C4   8  16   LDA #$02
13:F9C6   8  16   STA $000B,X       ; Force subtype two.
13:F9C9   8  16   RTS               ; Success returns with byte A but word indexes.
```

### 13:F9CA

Set up the dash effect before resolving terrain.

```asm
; Source    M   X   Instruction       Interpretation
13:F9CA   8  16   REP #$10
13:F9CC   8  16   LDA #$01
13:F9CE   8  16   STA $0000,X       ; Set active.
13:F9D1   8  16   LDA $16
13:F9D3   8  16   INC A
13:F9D4   8  16   STA $0016,X       ; Select the next assembly.
13:F9D7   8  16   LDA #$02
13:F9D9   8  16   STA $0012,X       ; Write byte $12.
13:F9DC   8  16   LDA $0000
13:F9DF   8  16   STA $000B,X       ; Apply the temporary selector.
13:F9E2   8  16   LDA $18
13:F9E4   8  16   STA $0018,X       ; Copy the resource byte.
13:F9E7   8  16   LDY #$FFE0
13:F9EA   8  16   LDA $11
13:F9EC   8  16   ORA $38
13:F9EE   8  16   CLC
13:F9EF   8  16   ADC #$02
13:F9F1   8  16   STA $0011,X       ; Store merged flags plus two.
13:F9F4   8  16   BIT #$40
13:F9F6   8  16   BEQ $13:F9FB      ; Keep minus 32 when facing left.
13:F9F8   8  16   LDY #$0020        ; Select plus 32 otherwise.
13:F9FB   8  16   REP #$20
13:F9FD  16  16   STZ $000C         ; Clear absolute scratch, not the actor link.
13:FA00  16  16   TYA
13:FA01  16  16   CLC
13:FA02  16  16   ADC $05
13:FA04  16  16   STA $0005,X       ; Write effect X.
13:FA07  16  16   LDA $08
13:FA09  16  16   CLC
13:FA0A  16  16   ADC #$0018
13:FA0D  16  16   STA $0008,X       ; Set Y to body Y plus 24.
13:FA10  16  16   SEP #$20          ; Restore byte A only.
13:FA12   8  16   RTS
```

### 13:FA13

Prepare two disabled HDMA descriptors and their indirect tables.

```asm
; Source    M   X   Instruction       Interpretation
13:FA13   8   8   LDA #$FF
13:FA15   8   8   STA $2126         ; Start with window edge $FF.
13:FA18   8   8   STZ $2127         ; Clear the opposite edge.
13:FA1B   8   8   LDA #$80
13:FA1D   8   8   TSB $1F3F         ; Mark bit seven of the display state.
13:FA20   8   8   LDA #$22
13:FA22   8   8   STA $00C5         ; Configure the window selection.
13:FA25   8   8   STZ $00C6         ; Clear the next shadow.
13:FA28   8   8   STZ $00C8         ; Clear the OBJ window shadow.
13:FA2B   8   8   LDA #$03
13:FA2D   8   8   STA $212E         ; Apply mask three.
13:FA30   8   8   STA $1FA9         ; Save the same mask.
13:FA33   8   8   REP #$30
13:FA35  16  16   PHB               ; Preserve DBR around both block moves.
13:FA36  16  16   LDX #$ED32
13:FA39  16  16   LDY #$08ED
13:FA3C  16  16   LDA #$000D
13:FA3F  16  16   MVN $06,$00       ; Copy fourteen bytes from $06:ED32 to $00:08ED, two seven-byte records.
13:FA42  16  16   LDX #$ED40
13:FA45  16  16   LDY #$E000
13:FA48  16  16   LDA #$0007
13:FA4B  16  16   MVN $06,$7F       ; Copy eight bytes from $06:ED40 to $7F:E000.
13:FA4E  16  16   PLB               ; Restore DBR.
13:FA4F  16  16   LDX #$0072
13:FA52  16  16   LDA #$FFFF
13:FA55  16  16   STA $7FE100,X     ; Initialize the first side to $FFFF.
13:FA59  16  16   INC A
13:FA5A  16  16   STA $7FE200,X     ; Increment wraps to zero for the second side.
13:FA5E  16  16   DEX
13:FA5F  16  16   DEX
13:FA60  16  16   BPL $13:FA52      ; Repeat through word offset zero, 58 words per side.
13:FA62  16  16   STZ $0300         ; Clear one word of working storage.
13:FA65  16  16   SEP #$30
13:FA67   8   8   STZ $08ED         ; Disable the first descriptor.
13:FA6A   8   8   STZ $08F4         ; Disable the second descriptor.
13:FA6D   8   8   RTS
```

## Sources

- `docs/bosses/encounters/X3-GravityBeetle.md`
- `docs/bosses/review/X3-GravityBeetle.md`
- `docs/bosses/review/gravity-beetle/README.md`
- `XSharp.Bosses.X3/Module.cs`
- `XSharp.Bosses.X3/GravityBeetle.cs`
- `XSharp.Bosses.X3/Controllers/GravityBeetleControl.cs`
- `tools/parity/native_notes/x3-gravity-beetle.json`
- `tools/parity/native_notes/x3-service-04d8cf.json`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `XSharp.Bosses.X3/GravityBeetleProjectiles.cs`

## Open questions

- Module.cs excludes stage 12 in the reviewed registration, so the rematch placement does not prove an enabled managed encounter. GravityBeetleControl accepts EntryBlocked and PlayerDelaysJump, but the reviewed GravityBeetle.OnThink input and projectile Prepare method leave both at defaults.
- The local dash dust counter tests equality to four. The C# modulo-four code agrees from zero. If byte +$35 started at four the ROM would wait 256 moving visits instead of four. No such live initial value is established.
- The field allocator is $13:F91E, whereas $13:F83A handles mirrored landing effects. The display setup leaves the two descriptors disabled. Later device timing, runtime slot reuse, projectile interaction and full encounter parity remain unmeasured.
