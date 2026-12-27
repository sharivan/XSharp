# X2 — Croaker Hopper body, companion handoff and volley slots

In X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C, the type 3 directory maps $17 to the body and $18 to a linked companion. All 13 primary ROM streams and their .xlevel native event records agree. Only stage 02 places $17, with 12 rows, all parameter 1. The first two at $29:DAFC and $29:DB04 are (432,948) and (656,884). None places $18. The companion lives in a separately allocated 64-byte enemy slot. Which slot is free determines whether its first update can occur later in the same ascending scan. The body and child exchange commands and replies, with distinct exits for terrain, attack, contact and camera loss. The volley uses three independent allocations from eight projectile slots. Program-bank pointers use their own bank. The near data lookups assume normal DB=$06. The double-hop timer precedes the pose-6 marker in the ROM. The child probe has two signed coordinates, and the return test includes the edge of each hitbox. $07:A653 maps to unheadered offset $03A653. Stage 02 weather and weapon probes now distinguish the applied byte at activation from the byte at the first choice. Entry on consecutive ticks can produce a different action or immediate removal with the same candidate and coordinates. The single hop at $07:A8A0 (file $03A8A0) and double hop at $07:AA12 ($03AA12) enter the same pose gate at different substeps. The CPU and managed controller first move the double-hop body on visit 14. Their first companion movements and second arcs already use different clocks. Two consecutive vertical tosses at $07:A81A (file $03A81A) expose the inclusive return height on the second flight. The mounted child keeps its own fractions at $07:AC6D ($03AC6D). A separate shot input kills the companion in flight and forces two redraws at the next owner decision. The launch loop at $07:A99B (file $03A99B) reuses residual fractions from the previous flight at $01:CE56 ($00CE56). A second scheduled volley exposes the difference without supplying residual coordinates. The departure countdown at $07:AAFF (file $03AAFF) triggers up to 23 particle requests in the tested stage 02 timing. The child starts falling when the owner slot is freed. A lethal body hit at $07:A6CD (file $03A6CD) can release the companion early enough to admit the same weapon again at $07:AC3D (file $03AC3D).

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Body D | +$01 | 1 | Phase byte offset, 0 initialize, 2 active, 4 release. The phase can change during an update without immediately freeing the slot. | `07:A653`, `07:A6F6`, `07:AB2A` |
| Body D | +$02 | 1 | Even action byte offset from 0 through $0E into eight bank $07 words. | `07:A6B1`, `07:A6B3`, `07:A742`, `07:A758`, `07:A75E`, `07:A79B`, `07:A7A1`, `07:A7B4` |
| Body D | +$03 | 1 | Substate reset on each decision. The same marker routine advances offset 2 of a single hop and offset 4 of a double hop. | `07:A7C9`, `07:A90E`, `07:AA4D`, `07:AA83`, `07:AAF4`, `07:AAFA` |
| Body D | +$0B | 1 | Zero forces volley after admission. All 12 direct placements in the 13 primary stage streams have value 1. | `07:A747` |
| Body D | +$0F | 1 | Pose flags. Bit 7 ends cycles, the hop wait reads bit 0 and the volley accepts any low-seven-bit marker. | `07:A7FD`, `07:A98F`, `07:AAA8`, `07:AAF4`, `07:AAF6` |
| Body D | +$11 | 1 | Bit $40 faces right and controls horizontal launch signs. | `07:A8EF`, `07:A9BC`, `07:AA5F`, `07:AB62`, `07:AB71` |
| Body D | +$20 | 2 | Hitbox pointer in DB=$06. +$3F zero selects $C4A7, otherwise $C4B1. | `07:AB4C`, `07:AB51`, `07:AB54` |
| Body D | +$34 | 1 | Four-tick double-hop countdown or 180-tick departure counter. Neither is decremented on entry. | `07:AA40`, `07:AA52`, `07:AB05`, `07:AB20` |
| Body D | +$35 | 1 | Rest repeats 1..4 or two landings for the double hop. | `07:A7F0`, `07:A802`, `07:AA44`, `07:AAAD` |
| Body D | +$37 | 2 | Child slot address, initially zero. A failed allocation leaves action zero. The death branch can clear the pointer after issuing command 4. | `07:A696`, `07:A716`, `07:A6D9`, `07:A6EE`, `07:A6F0`, `07:AB34` |
| Body D | +$39 | 2 | Home integer X, compared with the current position using magnitude for choice and unsigned bounds for facing. | `07:A68F`, `07:A787`, `07:A8CB` |
| Body D | +$3B | 2 | Near pointer in DB=$06 to one of two consecutive 16-byte action arrays. $C4BB has counts 5 rest, 3 toss, 5 hop and 3 volley. $C4CB has 0, 4, 8 and 4 respectively. | `07:A694`, `07:A7B2`, `07:A80F`, `07:A813`, `07:AAED` |
| Body D | +$3E | 1 | Copy of the scene byte made on entering the double hop. No later read established in this controller. | `07:AA46`, `07:AA49` |
| Body D | +$3F | 1 | Nonzero selects the combined damage region. A null link on the final double-hop check also sets this flag. | `07:A6A0`, `07:A82B`, `07:A87E`, `07:AAD0`, `07:AADE`, `07:AAE8`, `07:AB45` |
| Low WRAM | $1F53 | 1 | Scene byte. Value 2 blocks admission, while a later mobile choice maps 0 to departure, 1 to volley and 2..255 to normal behavior. The producer runs later in the schedule. $07:FF37 supplies a tentative mode. Observe applied writes instead, including $07:F87E for 0, $07:F991 for 1, $07:FA83 for 3 and $07:FC1E for 2. | `07:A65E`, `07:A663`, `07:A74B`, `07:A750`, `07:A754`, `07:AA46` |
| Low WRAM | $09CC | 1 | Logic counter. Low three bits gate departure effects. Bit zero gates drawing on the final 15 positive projectile lifetimes. | `07:AB75`, `07:AB78`, `01:CE9E`, `01:CEA1` |
| Companion D | +$02 | 1 | Action offset. Commands 1..5 convert to 0,2,4,6,8. Offset zero follows the body. In phase 4 this byte chooses the removal path. | `07:AC25`, `07:AC2B`, `07:AC59`, `07:AC60`, `07:AD6B`, `07:ADF9` |
| Companion D | +$03 | 1 | Launch substate. Both flight tables use offsets 0,2,4,6. The command handler resets it. | `07:AC27`, `07:AC85`, `07:AC8A`, `07:ACE9`, `07:ACFF`, `07:AD01` |
| Companion D | +$1A | 2 | Signed horizontal velocity in 1/256 pixel units. Command 4 leaves the existing value untouched on entry. | `07:ACA1`, `07:ACC5`, `07:ADB5` |
| Companion D | +$1C | 2 | Upward-positive velocity in 1/256 pixel units. Vertical and diagonal launches use $04A0 and $0680. The post-motion cap is -$0600. | `07:ACA6`, `07:ACCA`, `07:AD3A`, `07:AE15`, `07:AE21` |
| Companion D | +$20 | 2 | $06:C4E7 supplies offsets (0,0) and half extents (6,4). The owner's single region has offset (0,1) and half extents (9,9). | `07:AC0C`, `07:AD54`, `08:D8A5`, `08:D8A9`, `08:D8B4`, `08:D902`, `08:D949` |
| Companion D | +$29 | 2 | Two signed probe bytes at +$29 and +$2A. A word write of $FFFC populates both, so Y=-1 when X=-4. | `07:AD09`, `07:AD0B`, `07:AD17`, `07:AD7F`, `07:AD8D`, `08:CB78`, `08:CB8B` |
| Companion D | +$37 | 2 | Owner slot address copied from the body direct page. Used for following, the marker read and the return test. | `07:A73B`, `07:AC6F`, `07:ACF0`, `07:AD3E`, `07:AD54` |
| Companion D | +$39 | 1 | Local status. Zero continues, $40 requests silent removal, and $FF requests effectful removal. | `07:AC30`, `07:AC32`, `07:AC53`, `07:AD29`, `07:AD77`, `07:AD9E` |
| Companion D | +$3A | 1 | Reply to owner. 2 is outside return window, 6 is near descent, 8 is overlap and $FF signals loss. The toss waits for 6 before accepting 8. | `07:A84A`, `07:A870`, `07:AD2B`, `07:AD4F`, `07:AD5C`, `07:AD63`, `07:ADFF` |
| Companion D | +$3B | 1 | Single pending command consumed once and cleared. The body writes 1 mount, 2 vertical, 3 diagonal or 4 release. | `07:A7E1`, `07:A831`, `07:AA34`, `07:AB3A`, `07:AC1F`, `07:AC29` |
| Companion D | +$3C | 1 | Nonzero bypasses visible-child processing after the action. Command 4 does not explicitly clear it. | `07:A725`, `07:A7C4`, `07:A7DC`, `07:A97F`, `07:AA37`, `07:AC34`, `07:AC38` |
| ROM bank $06 | $C4DB | 12 | Three pairs of signed speed words in 1/256 pixel units. Reverse offsets 8,4,0 yield (195,473), (425,284), (512,0) before X mirroring. | `07:A99D`, `07:A9B6`, `07:A9C3`, `07:A9CD`, `07:A9F1` |
| Projectile D | +$37 | 1 | Lifetime initialized to 96. Decrement follows movement and contact. At zero no draw is submitted. | `01:CE80`, `01:CE93`, `01:CE96`, `01:CE98`, `01:CE9A` |
| Projectile slot X | +$05 | 2 | Integer X copied from the owner. The adjacent fraction byte +$04 is not assigned here. | `07:A9AA` |
| Projectile slot X | +$08 | 2 | Integer Y starts ten pixels above the body. The fraction byte +$07 is untouched by this write. | `07:A9B3` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:D1CE` | `11 D2` | `00` | `00:D211` | `00:D1CD` | Run one slot. |
| `00:FCD2` | `53 A6 07` | encoded | `07:A653` | `00:FCD1` | Call the bank $07 owner with D at its slot. |
| `00:FCD7` | `D8 AB 07` | encoded | `07:ABD8` | `00:FCD6` | The child has its own direct page. |
| `00:FAB2` | `56 CE 01` | encoded | `01:CE56` | `00:FAB1` | Enter the projectile handler and return to its scan. |
| `07:A666` | `4B DB 00` | encoded | `00:DB4B` | `07:A665` | Rearm the linked placement and free the slot. |
| `07:A66A` | `22 DA 00` | encoded | `00:DA22` | `07:A669` | Common setup sets phase 2. The $17 attributes resolve at $06:A379. |
| `07:A69D` | `90 C6 08` | encoded | `08:C690` | `07:A69C` | Initialize pose 0. |
| `07:A6A8` | `13 D8 00` | encoded | `00:D813` | `07:A6A7` | Check camera and run one action. |
| `07:A6B7` | `73 C6 08` | encoded | `08:C673` | `07:A6B6` | Pose step preserves the caller mode. X8 shown, X16 also reaches these width-independent calls. |
| `07:A6BB` | `43 AB` | `07` | `07:AB43` | `07:A6BA` | Select a hitbox and run the weapon test. |
| `07:A6C6` | `52 D7 08` | encoded | `08:D752` | `07:A6C5` | Test player contact. |
| `07:A6CA` | `59 D8 00` | encoded | `00:D859` | `07:A6C9` | Finish through the narrower draw window. |
| `07:A6CE` | `F0 E0 08` | encoded | `08:E0F0` | `07:A6CD` | Request the common effect. |
| `07:A6D4` | `F5 DF 08` | encoded | `08:DFF5` | `07:A6D3` | Run the secondary defeat service with A zero. |
| `07:A70E` | `E5 DA 00` | encoded | `00:DAE5` | `07:A70D` | The child uses the same pool as the body. First free slot is selected in ascending address order. |
| `07:A7A8` | `42 CB 08` | encoded | `08:CB42` | `07:A7A7` | Advance RNG once per attempt. |
| `07:A7E7` | `42 CB 08` | encoded | `08:CB42` | `07:A7E6` | Draw a new count. |
| `07:A7F5` | `90 C6 08` | encoded | `08:C690` | `07:A7F4` | Restart pose zero. |
| `07:A809` | `90 C6 08` | encoded | `08:C690` | `07:A808` | Restart the same pose without another draw. |
| `07:A837` | `5D AB` | `07` | `07:AB5D` | `07:A836` | Face the player. |
| `07:A83C` | `90 C6 08` | encoded | `08:C690` | `07:A83B` | Request pose 4. |
| `07:A859` | `90 C6 08` | encoded | `08:C690` | `07:A858` | Switch to pose 5 after reply 6. |
| `07:A8C9` | `5D AB` | `07` | `07:AB5D` | `07:A8C8` | Face player with word A preserved. |
| `07:A909` | `90 C6 08` | encoded | `08:C690` | `07:A908` | Select pose 6. |
| `07:A916` | `19 D9 00` | encoded | `00:D919` | `07:A915` | Accelerate and move. |
| `07:A91A` | `5E CD 08` | encoded | `08:CD5E` | `07:A919` | Resolve terrain. |
| `07:A92E` | `90 C6 08` | encoded | `08:C690` | `07:A92D` | Start pose 7. |
| `07:A96B` | `5D AB` | `07` | `07:AB5D` | `07:A96A` | Face player. |
| `07:A987` | `90 C6 08` | encoded | `08:C690` | `07:A986` | Initialize pose. |
| `07:A9A1` | `1C DB 00` | encoded | `00:DB1C` | `07:A9A0` | Eight-slot pool. First attempt enters M16, retries M8. The allocator normalizes internally and returns M8/X16. |
| `07:A9F8` | `1E 85 00` | encoded | `00:851E` | `07:A9F7` | Issue the common request after all attempts, including failures. |
| `07:AA26` | `90 C6 08` | encoded | `08:C690` | `07:AA25` | Select pose 4. |
| `07:AA2A` | `5D AB` | `07` | `07:AB5D` | `07:AA29` | Face player. |
| `07:AA7E` | `90 C6 08` | encoded | `08:C690` | `07:AA7D` | Select pose 6. |
| `07:AA87` | `19 D9 00` | encoded | `00:D919` | `07:AA86` | Apply acceleration before displacement. |
| `07:AA8B` | `5E CD 08` | encoded | `08:CD5E` | `07:AA8A` | Resolve collision. |
| `07:AAA0` | `90 C6 08` | encoded | `08:C690` | `07:AA9F` | Select pose 7. |
| `07:AABD` | `90 C6 08` | encoded | `08:C690` | `07:AABC` | Resume pose 6. |
| `07:AB1A` | `90 C6 08` | encoded | `08:C690` | `07:AB19` | Install departure pose. |
| `07:AB25` | `F0 E0 08` | encoded | `08:E0F0` | `07:AB24` | Request the terminal effect. |
| `07:AB30` | `75 AB` | `07` | `07:AB75` | `07:AB2F` | Return from the particle helper goes to the active body. |
| `07:AB40` | `4B DB 00` | encoded | `00:DB4B` | `07:AB3F` | Rearm the parent row and clear the slot. |
| `07:AB59` | `9A D7 08` | encoded | `08:D79A` | `07:AB58` | Run the weapon collision service. |
| `07:AB80` | `97 DA 00` | encoded | `00:DA97` | `07:AB7F` | Pool $1818..$1D17, 40 slots of $20 bytes. |
| `07:ABA8` | `42 CB 08` | encoded | `08:CB42` | `07:ABA7` | First RNG advance. |
| `07:ABBC` | `42 CB 08` | encoded | `08:CB42` | `07:ABBB` | Second advance. |
| `07:ABE4` | `22 DA 00` | encoded | `00:DA22` | `07:ABE3` | Common setup selects phase 2. |
| `07:AC04` | `90 C6 08` | encoded | `08:C690` | `07:AC03` | Select pose 1. |
| `07:AC3A` | `73 C6 08` | encoded | `08:C673` | `07:AC39` | Advance the visible child pose. Entry X can also be wide after a command. $08:D79A forces word indexes. |
| `07:AC3E` | `9A D7 08` | encoded | `08:D79A` | `07:AC3D` | Check incoming weapon hit. |
| `07:AC4A` | `52 D7 08` | encoded | `08:D752` | `07:AC49` | Check player contact. |
| `07:AC50` | `59 D8 00` | encoded | `00:D859` | `07:AC4F` | Otherwise draw if in range. |
| `07:ACFC` | `90 C6 08` | encoded | `08:C690` | `07:ACFB` | Switch to pose 2. |
| `07:AD1C` | `5C CB 08` | encoded | `08:CB5C` | `07:AD1B` | Read the collision byte before moving. |
| `07:AD24` | `F0 E0 08` | encoded | `08:E0F0` | `07:AD23` | Request effect on impact. |
| `07:AD31` | `0C AE` | `07` | `07:AE0C` | `07:AD30` | Move and clamp downward speed after displacement. |
| `07:AD55` | `65 D8 08` | encoded | `08:D865` | `07:AD54` | Use X=owner, D=child. The common test returns overlap in carry. |
| `07:AD68` | `90 C6 08` | encoded | `08:C690` | `07:AD67` | Select pose 3. |
| `07:AD70` | `13 D8 00` | encoded | `00:D813` | `07:AD6F` | Check camera before terrain. The attached flight at $AD04 lacks this test. |
| `07:AD92` | `5C CB 08` | encoded | `08:CB5C` | `07:AD91` | Check the full returned collision byte. |
| `07:AD9A` | `0C AE` | `07` | `07:AE0C` | `07:AD99` | Move without reinitializing launch velocity or touching the owner link. |
| `07:ADA8` | `42 CB 08` | encoded | `08:CB42` | `07:ADA7` | Advance RNG for X. |
| `07:ADB8` | `42 CB 08` | encoded | `08:CB42` | `07:ADB7` | Draw again. |
| `07:ADD5` | `13 D8 00` | encoded | `00:D813` | `07:ADD4` | Randomized flight. |
| `07:ADDB` | `19 D9 00` | encoded | `00:D919` | `07:ADDA` | Accelerate and move without the $AE0C cap. |
| `07:ADE3` | `5C CB 08` | encoded | `08:CB5C` | `07:ADE2` | Read terrain. |
| `07:AE02` | `F0 E0 08` | encoded | `08:E0F0` | `07:AE01` | Request the common effect. |
| `07:AE09` | `5C DB 00` | encoded | `00:DB5C` | `07:AE08` | Enter $00:DB5C after the placement rearm logic. Reply +$3A lies outside the cleared words. |
| `07:AE10` | `19 D9 00` | encoded | `00:D919` | `07:AE0F` | First subtract acceleration from upward speed and apply the resulting displacement. |
| `01:CE7B` | `90 C6 08` | encoded | `08:C690` | `01:CE7A` | Select pose 9. |
| `01:CE86` | `13 D8 00` | encoded | `00:D813` | `01:CE85` | Projectile movement, collision and blink. |
| `01:CE8C` | `AF D9 00` | encoded | `00:D9AF` | `01:CE8B` | Apply constant velocity. |
| `01:CE90` | `52 D7 08` | encoded | `08:D752` | `01:CE8F` | Contact runs even when visibility will be suppressed. |
| `01:CEA7` | `59 D8 00` | encoded | `00:D859` | `01:CEA6` | Draw only when biased unsigned deltas X+32 <320 and Y+16 <256. Failing this narrower window does not retire the shot. |
| `01:CEAB` | `67 DB 00` | encoded | `00:DB67` | `01:CEAA` | No linked row. Clear the projectile slot using $00:DB67. |
| `00:D167` | `AA D1` | `00` | `00:D1AA` | `00:D166` | Dispatch through $FA37. |
| `08:CBB3` | `3C CC` | `08` | `08:CC3C` | `08:CBB2` | Resolve the map cell. |
| `00:D18B` | `B4 D1` | `00` | `00:D1B4` | `00:D18A` | Only a negative activation byte dispatches the controller. |
| `00:D194` | `59 D8 00` | encoded | `00:D859` | `00:D193` | Try drawing without moving or decrementing lifetime. |
| `00:D1F2` | `1B D2` | `00` | `00:D21B` | `00:D1F1` | Negative activation permits dispatch. |
| `00:D1FB` | `34 D8 00` | encoded | `00:D834` | `00:D1FA` | Use the larger draw window without running the action. |
| `08:CB5D` | `60 CB` | `08` | `08:CB60` | `08:CB5C` | Child movement calls this wrapper before interpreting the returned collision byte. |
| `00:FBBC` | `D1 FC` | `00` | `00:FCD1` | `00:D225` | Enemy $17. |
| `00:FBBE` | `D6 FC` | `00` | `00:FCD6` | `00:D225` | Enemy $18. |
| `00:FA41` | `B1 FA` | `00` | `00:FAB1` | `00:D1BE` | Projectile $05. |
| `07:A658` | `5E A6` | `07` | `07:A65E` | `07:A655` | Initialize. |
| `07:A65A` | `A7 A6` | `07` | `07:A6A7` | `07:A655` | Active body. |
| `07:A65C` | `32 AB` | `07` | `07:AB32` | `07:A655` | Final release. |
| `07:A6F9` | `09 A7` | `07` | `07:A709` | `07:A6B3` | Allocate companion. |
| `07:A6FB` | `45 A7` | `07` | `07:A745` | `07:A6B3` | Choose. |
| `07:A6FD` | `CC A7` | `07` | `07:A7CC` | `07:A6B3` | Rest. |
| `07:A6FF` | `1A A8` | `07` | `07:A81A` | `07:A6B3` | Vertical toss. |
| `07:A701` | `A0 A8` | `07` | `07:A8A0` | `07:A6B3` | Single hop. |
| `07:A703` | `4A A9` | `07` | `07:A94A` | `07:A6B3` | Volley. |
| `07:A705` | `12 AA` | `07` | `07:AA12` | `07:A6B3` | Double hop. |
| `07:A707` | `FF AA` | `07` | `07:AAFF` | `07:A6B3` | Departure. |
| `07:A81F` | `27 A8` | `07` | `07:A827` | `07:A81C` | Launch setup. |
| `07:A821` | `44 A8` | `07` | `07:A844` | `07:A81C` | Wait for near descent. |
| `07:A823` | `6A A8` | `07` | `07:A86A` | `07:A81C` | Wait for overlap. |
| `07:A825` | `8E A8` | `07` | `07:A88E` | `07:A81C` | Wait for recovery. |
| `07:A8A5` | `AD A8` | `07` | `07:A8AD` | `07:A8A2` | Prepare hop. |
| `07:A8A7` | `F4 AA` | `07` | `07:AAF4` | `07:A8A2` | Wait for marker before single-hop movement. |
| `07:A8A9` | `11 A9` | `07` | `07:A911` | `07:A8A2` | Move. |
| `07:A8AB` | `36 A9` | `07` | `07:A936` | `07:A8A2` | Recover. |
| `07:A94F` | `57 A9` | `07` | `07:A957` | `07:A94C` | Enter. |
| `07:A951` | `8F A9` | `07` | `07:A98F` | `07:A94C` | Observe marker. |
| `07:A953` | `9B A9` | `07` | `07:A99B` | `07:A94C` | Allocate. |
| `07:A955` | `00 AA` | `07` | `07:AA00` | `07:A94C` | Wait for end. |
| `07:AA17` | `23 AA` | `07` | `07:AA23` | `07:AA14` | Prepare. |
| `07:AA19` | `50 AA` | `07` | `07:AA50` | `07:AA14` | Four-count windup. |
| `07:AA1B` | `F4 AA` | `07` | `07:AAF4` | `07:AA14` | Wait on marker. |
| `07:AA1D` | `86 AA` | `07` | `07:AA86` | `07:AA14` | Airborne. |
| `07:AA1F` | `A8 AA` | `07` | `07:AAA8` | `07:AA14` | Landing. |
| `07:AA21` | `CA AA` | `07` | `07:AACA` | `07:AA14` | Rejoin. |
| `07:ABDD` | `E3 AB` | `07` | `07:ABE3` | `07:ABDA` | Initialize companion. |
| `07:ABDF` | `1B AC` | `07` | `07:AC1B` | `07:ABDA` | Read command and run action. |
| `07:ABE1` | `F9 AD` | `07` | `07:ADF9` | `07:ABDA` | Finish removal. |
| `07:AC63` | `6D AC` | `07` | `07:AC6D` | `07:AC2D` | Command 1 follows the body. |
| `07:AC65` | `85 AC` | `07` | `07:AC85` | `07:AC2D` | Command 2, vertical flight. |
| `07:AC67` | `8A AC` | `07` | `07:AC8A` | `07:AC2D` | Command 3, diagonal flight. |
| `07:AC69` | `6F AD` | `07` | `07:AD6F` | `07:AC2D` | Command 4, independent motion. |
| `07:AC6B` | `A1 AD` | `07` | `07:ADA1` | `07:AC2D` | Command 5, randomized throw. Caller not established. |
| `07:AC8F` | `9F AC` | `07` | `07:AC9F` | `07:AC87` | Initialize flight. |
| `07:AC91` | `EC AC` | `07` | `07:ACEC` | `07:AC87` | Wait on owner. |
| `07:AC93` | `04 AD` | `07` | `07:AD04` | `07:AC87` | Advance flight. |
| `07:AC95` | `6E AD` | `07` | `07:AD6E` | `07:AC87` | Immediate return. |
| `07:AC97` | `AA AC` | `07` | `07:ACAA` | `07:AC8C` | Initialize flight. |
| `07:AC99` | `EC AC` | `07` | `07:ACEC` | `07:AC8C` | Wait on owner. |
| `07:AC9B` | `04 AD` | `07` | `07:AD04` | `07:AC8C` | Advance flight. |
| `07:AC9D` | `6E AD` | `07` | `07:AD6E` | `07:AC8C` | Immediate return. |
| `07:A692` | `BB C4` | `06` | `06:C4BB` | `07:A691` | Immediate choice-table word stored at +$3B. The indexed read at $A7B2 uses DB=$06. |
| `07:AAEB` | `BB C4` | `06` | `06:C4BB` | `07:AAEA` | Restore the normal table through a word index register. |
| `07:AB4D` | `A7 C4` | `06` | `06:C4A7` | `07:AB4C` | Single-body damage box. |
| `07:AB52` | `B1 C4` | `06` | `06:C4B1` | `07:AB51` | Combined damage box. |
| `07:AC0A` | `E7 C4` | `06` | `06:C4E7` | `07:AC09` | Companion hitbox. |
| `07:A9B7` | `DB C4` | `06` | `06:C4DB` | `07:A9B6` | Horizontal speed table. |
| `07:A9C4` | `DB C4` | `06` | `06:C4DB` | `07:A9C3` | Read the same magnitude for left-facing shots. |
| `07:A9CE` | `DD C4` | `06` | `06:C4DD` | `07:A9CD` | Vertical word two bytes into the first speed pair. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:C4DB` | `0344DB` | `07:A9B6`, `07:A9CD` | 3 | 4 | 2 + 2 | 12 | Projectile 05 horizontal magnitude and upward speed. The CPU observes DBR $06 and Y=8,4,0 at both word loads in the complete volley. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:D1C1

Normal enemy scan.

```asm
; Source    M   X   Instruction       Interpretation
00:D1C1   8   8   REP #$20
00:D1C3  16   8   LDA #$0D18        ; First of 15 slots.
00:D1C6  16   8   TCD               ; Use each slot as D.
00:D1C7  16   8   SEP #$30          ; Force byte registers before dispatch.
00:D1C9   8   8   LDA $00
00:D1CB   8   8   BEQ $00:D1D0      ; Skip inactive slots.
00:D1CD   8   8   JSR $D211         ; Run one slot.
00:D1D0   8   8   LDA $1F27
00:D1D3   8   8   BNE $00:D1FE      ; A changed scan mode diverts the loop.
00:D1D5   8   8   REP #$21
00:D1D7  16   8   TDC
00:D1D8  16   8   ADC #$0040        ; Advance by $40.
00:D1DB  16   8   CMP #$10D8
00:D1DE  16   8   BCC $00:D1C6      ; Stop at $10D8, exclusive.
00:D1E0  16   8   SEP #$30
00:D1E2   8   8   RTS
```

### 00:D211

Snapshot and dispatch a body or child.

```asm
; Source    M   X   Instruction       Interpretation
00:D211   8   8   REP #$20
00:D213  16   8   LDA $05
00:D215  16   8   STA $22           ; Save integer X.
00:D217  16   8   LDA $08
00:D219  16   8   STA $24           ; Save integer Y.
00:D21B  16   8   SEP #$20
00:D21D   8   8   LDA #$80
00:D21F   8   8   TRB $0E           ; Clear bit 7 of +$0E.
00:D221   8   8   LDA $0A
00:D223   8   8   ASL A             ; Double the ID for two-byte entries.
00:D224   8   8   TAX
00:D225   8   8   JMP ($FB8E,X)     ; Program bank $00 selects the veneer.
```

### 00:FCD1

Body veneer.

```asm
; Source    M   X   Instruction       Interpretation
00:FCD1   8   8   JSL $07A653       ; Call the bank $07 owner with D at its slot.
00:FCD5   8   8   RTS
```

### 00:FCD6

Companion veneer.

```asm
; Source    M   X   Instruction       Interpretation
00:FCD6   8   8   JSL $07ABD8       ; The child has its own direct page.
00:FCDA   8   8   RTS
```

### 00:D1AA

Projectile dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
00:D1AA   8   8   REP #$20
00:D1AC  16   8   LDA $05
00:D1AE  16   8   STA $22
00:D1B0  16   8   LDA $08
00:D1B2  16   8   STA $24
00:D1B4  16   8   SEP #$20          ; Select byte A after saving both positions.
00:D1B6   8   8   LDA #$80
00:D1B8   8   8   TRB $0E           ; Clear draw bit 7.
00:D1BA   8   8   LDA $0A
00:D1BC   8   8   ASL A
00:D1BD   8   8   TAX
00:D1BE   8   8   JMP ($FA37,X)     ; Index the bank-local word directory by twice the ID.
```

### 00:FAB1

Shot veneer.

```asm
; Source    M   X   Instruction       Interpretation
00:FAB1   8   8   JSL $01CE56       ; Enter the projectile handler and return to its scan.
00:FAB5   8   8   RTS
```

### 07:A653

Body phase dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:A653   8   8   LDX $01           ; Index with the byte phase.
07:A655   8   8   JMP ($A658,X)     ; Offsets 0, 2 and 4 select initialization, activity or removal.
```

### 07:A65E

Scene veto on entry.

```asm
; Source    M   X   Instruction       Interpretation
07:A65E   8   8   LDA $1F53         ; Read the applied $1F53 before the small-object update. In the Crystal Hunter control, tick 222 still reads 1 and tick 223 reads 2.
07:A661   8   8   CMP #$02
07:A663   8   8   BNE $07:A669      ; Only scene byte 2 blocks initialization. The veto precedes the placement check.
07:A665   8   8   JML $00DB4B       ; Rearm the linked placement and free the slot. The slot is already clear by the end of this enemy pass. Entry with a raw marker tests removal, leaving the imported placement-bit lifecycle open.
```

### 07:A669

Initialize the owner.

```asm
; Source    M   X   Instruction       Interpretation
07:A669   8   8   JSL $00DA22       ; Common setup sets phase 2. The $17 attributes resolve at $06:A379.
07:A66D   8   8   LDA #$04
07:A66F   8   8   STA $12           ; Queue selector 4.
07:A671   8   8   LDA #$02
07:A673   8   8   STA $28           ; Set response byte 2. Admitted owners use 2. The pressure controls keep it through the first choice. This is distinct from HP 12 and contact amount 3. The shared $00:DA28 write supplied row 3. The owner replaces it with 2. With DBR=$06 and D=$0D18 the common $08:DAB9 lookup therefore reads $06:F3A8, offset $00FE.
07:A675   8   8   LDA #$0C
07:A677   8   8   STA $27           ; 12 HP.
07:A679   8   8   LDA #$03
07:A67B   8   8   STA $26           ; Contact damage 3.
07:A67D   8   8   LDA #$40
07:A67F   8   8   STA $1E           ; Set acceleration to $40.
07:A681   8   8   STZ $1F
07:A683   8   8   LDA $11
07:A685   8   8   STA $33           ; Keep the initial attribute mask.
07:A687   8   8   REP #$20
07:A689  16   8   STZ $1A           ; Clear both velocity words.
07:A68B  16   8   STZ $1C
07:A68D  16   8   LDA $05
07:A68F  16   8   STA $39           ; Save home X.
07:A691  16   8   LDA #$C4BB
07:A694  16   8   STA $3B           ; Select normal actions at DB:$C4BB.
07:A696  16   8   STZ $37           ; Clear the child pointer.
07:A698  16   8   SEP #$20
07:A69A   8   8   LDA #$00
07:A69C   8   8   JSL $08C690       ; Initialize pose 0.
07:A6A0   8   8   STZ $3F           ; Start with the single-body hitbox.
07:A6A2   8   8   STZ $02           ; Action zero attempts allocation on the next update.
07:A6A4   8   8   STZ $03
07:A6A6   8   8   RTL
```

### 07:A6A7

Check camera and run one action.

```asm
; Source    M   X   Instruction       Interpretation
07:A6A7   8   8   JSL $00D813
07:A6AB   8   8   BCS $07:A6F2      ; Carry set selects phase 4 first. The lifetime test uses biased unsigned deltas X+64 >=384 or Y+64 >=352 from the camera.
07:A6AD   8   8   LDA $33
07:A6AF   8   8   TSB $11           ; Merge saved attributes.
07:A6B1   8   8   LDX $02
07:A6B3   8   8   JSR ($A6F9,X)     ; Use even byte offset +$02. Some actions return with X16.
```

### 07:A6B6

Advance pose before collision.

```asm
; Source    M   X   Instruction       Interpretation
07:A6B6   8   8   JSL $08C673       ; Pose step preserves the caller mode. X8 shown, X16 also reaches these width-independent calls.
07:A6BA   8   8   JSR $AB43         ; Select a hitbox and run the weapon test.
```

### 07:A6BD

Respond to the hit result.

```asm
; Source    M   X   Instruction       Interpretation
07:A6BD   8   8   BEQ $07:A6C5      ; Zero bypasses the visual flag change.
07:A6BF   8   8   BMI $07:A6CD      ; A negative result enters the defeat path. In the scripted pair a full hit on visit 5 writes HP $84 and sets the weapon to phase 8 with +$30=1. On visit 35 a semi-charged hit leaves HP $80 via $08:DB28..36. The N-set return takes this exit. A normal shot here leaves HP $81 and does not release the child.
07:A6C1   8   8   LDA #$0E
07:A6C3   8   8   TRB $11           ; Positive clears bits 1 through 3.
07:A6C5   8   8   JSL $08D752       ; Test player contact.
07:A6C9   8   8   JML $00D859       ; Finish through the narrower draw window.
```

### 07:A6CD

Defeat handling before retirement.

```asm
; Source    M   X   Instruction       Interpretation
07:A6CD   8   8   JSL $08E0F0       ; Request the common effect.
07:A6D1   8   8   LDA #$00
07:A6D3   8   8   JSL $08DFF5       ; Run the secondary defeat service with A zero. In the switched retreat control, $08:CB42 advances $1DB1 to $590A before the weather pass advances it to $0B15. The hidden-child control produces $C236 to $467C to $D34F.
07:A6D7   8   8   REP #$10
07:A6D9   8  16   LDX $37
07:A6DB   8  16   BEQ $07:A6F2      ; No link skips child handling.
07:A6DD   8  16   LDA $0001,X
07:A6E0   8  16   CMP #$02
07:A6E2   8  16   BNE $07:A6F2      ; Require child phase 2.
07:A6E4   8  16   LDA $0002,X
07:A6E7   8  16   BNE $07:A6F2      ; Only action zero receives the early release.
07:A6E9   8  16   LDA #$04
07:A6EB   8  16   STA $003B,X       ; Send command 4 to the mounted child. M8/X16 with X=$0D58. This does not clear +$3C or retire the weapon. The higher record consumes the command in the same pass. Cleanup on visit 36 sees a zero link.
07:A6EE   8  16   STZ $37           ; Clear both pointer bytes to avoid sending twice.
07:A6F0   8  16   STZ $38
07:A6F2   8  16   SEP #$30          ; Also reached directly on camera loss. Normalize A and indexes to bytes.
07:A6F4   8   8   LDA #$04
07:A6F6   8   8   STA $01           ; Defer final release until phase 4 runs.
07:A6F8   8   8   RTL
```

### 07:A709

Retry the enemy pool.

```asm
; Source    M   X   Instruction       Interpretation
07:A709   8   8   SEP #$20
07:A70B   8   8   REP #$10
07:A70D   8  16   JSL $00DAE5       ; The child uses the same pool as the body. First free slot is selected in ascending address order.
07:A711   8  16   BEQ $07:A716      ; Z set means X contains a slot.
07:A713   8  16   SEP #$10
07:A715   8   8   RTS               ; Failure leaves action zero. With fourteen inactive but reserved $0200 headers, allocation retries on ticks 1 and 2. One released word on 3 suffices. No fresh scene veto occurs.
```

### 07:A716

Build both links before the child is scheduled.

```asm
; Source    M   X   Instruction       Interpretation
07:A716   8  16   STX $37           ; Store child address in the owner.
07:A718   8  16   INC $0000,X       ; Activate the free slot.
07:A71B   8  16   LDA #$18
07:A71D   8  16   STA $000A,X       ; Child ID $18.
07:A720   8  16   STZ $000B,X       ; Clear placement parameter.
07:A723   8  16   LDA #$FF
07:A725   8  16   STA $003C,X       ; Set child +$3C to $FF. This gates its pose, collision and drawing, but still permits following.
07:A728   8  16   STZ $0001,X       ; Clear phase.
07:A72B   8  16   REP #$20
07:A72D  16  16   STZ $0002,X       ; Word clear covers action and substate.
07:A730  16  16   LDA $05
07:A732  16  16   STA $0005,X       ; Seed only integer X.
07:A735  16  16   LDA $08
07:A737  16  16   STA $0008,X       ; Seed only integer Y.
07:A73A  16  16   TDC
07:A73B  16  16   STA $0037,X       ; TDC supplies the owner's address for the reverse link. In the lower-owner case $0D18 points to $0D58 and the child records $0D18 here.
07:A73E  16  16   SEP #$20
07:A740   8  16   LDA #$02
07:A742   8  16   STA $02           ; Decision is a later action. This path returns X16.
07:A744   8  16   RTS
```

### 07:A745

Choose scene override or distance test.

```asm
; Source    M   X   Instruction       Interpretation
07:A745   8   8   SEP #$30
07:A747   8   8   LDA $0B
07:A749   8   8   BEQ $07:A75C      ; Parameter zero forces volley.
07:A74B   8   8   LDA $1F53         ; With Buster at (695,854) the read changes from 1 on 21 to 0 on 22. At (1416,900) it changes from 1 on 106 to 3 on 107. Choice is two ticks after entry with a free child slot.
07:A74E   8   8   CMP #$02
07:A750   8   8   BCS $07:A762      ; A scene byte >=2 uses proximity. Even value 2 takes this route after the initial veto has been passed. A tick-222 Crystal Hunter entry admits the owner. Child allocation on 223 still succeeds. The choice on 224 samples 2 and reaches double hop.
07:A752   8   8   CMP #$00
07:A754   8   8   BNE $07:A75C      ; Scene 1 also forces volley.
07:A756   8   8   LDA #$0E
07:A758   8   8   STA $02           ; Scene 0 selects departure.
07:A75A   8   8   BRA $07:A7C0      ; Join the common reset.
```

### 07:A75C

Force volley.

```asm
; Source    M   X   Instruction       Interpretation
07:A75C   8   8   LDA #$0A
07:A75E   8   8   STA $02           ; Select action $0A.
07:A760   8   8   BRA $07:A7C0      ; Skip distance and RNG.
```

### 07:A762

Strict integer thresholds.

```asm
; Source    M   X   Instruction       Interpretation
07:A762   8   8   REP #$20
07:A764  16   8   SEP #$11          ; Set carry and retain byte indexes.
07:A766  16   8   LDA $05
07:A768  16   8   SBC $09DD
07:A76B  16   8   BPL $07:A771      ; Negate the word difference if negative.
07:A76D  16   8   EOR #$FFFF
07:A770  16   8   INC A
07:A771  16   8   CMP #$0040
07:A774  16   8   BCS $07:A7A5      ; Absolute X >=64 takes the random path.
07:A776  16   8   LDA $08
07:A778  16   8   SEC
07:A779  16   8   SBC $09E0
07:A77C  16   8   BPL $07:A782
07:A77E  16   8   EOR #$FFFF
07:A781  16   8   INC A
07:A782  16   8   CMP #$0030
07:A785  16   8   BCS $07:A7A5      ; Absolute Y >=48 does the same.
07:A787  16   8   LDA $39
07:A789  16   8   SEC
07:A78A  16   8   SBC $05
07:A78C  16   8   BPL $07:A792
07:A78E  16   8   EOR #$FFFF
07:A791  16   8   INC A
07:A792  16   8   CMP #$0080        ; Compare absolute distance from home with 128.
07:A795  16   8   SEP #$20
07:A797   8   8   BCC $07:A79F      ; Strictly below 128 selects a double hop.
07:A799   8   8   LDA #$08
07:A79B   8   8   STA $02           ; At or beyond the limit select a single hop.
07:A79D   8   8   BRA $07:A7C0
```

### 07:A79F

Close, within home radius.

```asm
; Source    M   X   Instruction       Interpretation
07:A79F   8   8   LDA #$0C
07:A7A1   8   8   STA $02           ; Select action $0C.
07:A7A3   8   8   BRA $07:A7C0
```

### 07:A7A5

Draw and validate a weighted action.

```asm
; Source    M   X   Instruction       Interpretation
07:A7A5  16   8   SEP #$30          ; Normalize widths, also on a retry with X16.
07:A7A7   8   8   JSL $08CB42       ; Advance RNG once per attempt.
07:A7AB   8   8   LSR A
07:A7AC   8   8   LSR A
07:A7AD   8   8   LSR A
07:A7AE   8   8   LSR A
07:A7AF   8   8   AND #$0F
07:A7B1   8   8   TAY               ; Y is bits 4..7 of the low result byte.
07:A7B2   8   8   LDA ($3B),Y       ; Read the byte selected by Y through +$3B in bank $06. Nibble ranges differ after rest. The probe observes M8/X8, D=$0D18, DB=$06 and all 16 Y values for each live pointer. A16 at $07:A691 loads $C4BB and $07:A694 writes it to +$3B. After rest, $07:A80D/A80F and $07:A811/A813 supply $CB then $C4 as separate bytes. Thus the two data ranges are $06:C4BB..C4CA and $06:C4CB..C4DA (file $0344BB..0344DA).
07:A7B4   8   8   STA $02           ; Store the candidate.
07:A7B6   8   8   REP #$10
07:A7B8   8  16   LDX $37
07:A7BA   8  16   BNE $07:A7C0      ; Any candidate is legal with a child link.
07:A7BC   8  16   CMP #$08
07:A7BE   8  16   BCC $07:A7A5      ; Without a child, redraw while action <8. There is no retry counter. With a forced null link and seed $0055, the same toss and seed recur on three bounded attempts. Seed $0056 reaches hop on the fourth draw. This control does not establish a naturally stalled encounter.
07:A7C0   8  16   REP #$10          ; The scene and proximity branches arrive M8/X8. Fall-through from a weighted draw arrives M8/X16. REP #$10 unifies the widths before the child lookup.
07:A7C2   8  16   LDX $37
07:A7C4   8  16   STZ $003C,X       ; Clear child +$3C. With link zero this is absolute $003C, not owner +$3C. The scene-0 choice at tick 22 clears the initial $FF. The retreat keeps this gate open.
07:A7C7   8  16   SEP #$10
07:A7C9   8   8   STZ $03           ; Restart the substate.
07:A7CB   8   8   RTS
```

### 07:A7CC

Rest entry.

```asm
; Source    M   X   Instruction       Interpretation
07:A7CC   8   8   LDX $03
07:A7CE   8   8   BNE $07:A7FD      ; Already resting waits for pose end.
07:A7D0   8   8   SEP #$20
07:A7D2   8   8   REP #$10
07:A7D4   8  16   LDA #$01
07:A7D6   8  16   STA $3F           ; Select combined box.
07:A7D8   8  16   LDX $37
07:A7DA   8  16   LDA #$FF
07:A7DC   8  16   STA $003C,X       ; Hide the companion.
07:A7DF   8  16   LDA #$01
07:A7E1   8  16   STA $003B,X       ; Command 1 requests following.
07:A7E4   8  16   SEP #$10
07:A7E6   8   8   JSL $08CB42       ; Draw a new count. This draw is separate from the preceding action choice. Seeds 0..3 after initial activation produce one through four repetitions.
07:A7EA   8   8   LDA $09D6
07:A7ED   8   8   AND #$03
07:A7EF   8   8   INC A
07:A7F0   8   8   STA $35           ; Store 1..4 repeats.
07:A7F2   8   8   LDA #$00
07:A7F4   8   8   JSL $08C690       ; Restart pose zero.
07:A7F8   8   8   LDA #$02
07:A7FA   8   8   STA $03           ; Select the waiting phase.
07:A7FC   8   8   RTS
```

### 07:A7FD

Rest wait.

```asm
; Source    M   X   Instruction       Interpretation
07:A7FD   8   8   LDA $0F
07:A7FF   8   8   BMI $07:A802      ; Advance on bit 7 only.
07:A801   8   8   RTS
```

### 07:A802

Rest repeat.

```asm
; Source    M   X   Instruction       Interpretation
07:A802   8   8   DEC $35
07:A804   8   8   BEQ $07:A80D      ; Zero ends this rest. End checks succeed on visits 35, 67, 99 and 131 in the four-repeat control. The final pass installs the alternate choice table.
07:A806   8   8   LDA #$00
07:A808   8   8   JSL $08C690       ; Restart the same pose without another draw.
07:A80C   8   8   RTS
```

### 07:A80D

Use alternate weights.

```asm
; Source    M   X   Instruction       Interpretation
07:A80D   8   8   LDA #$CB
07:A80F   8   8   STA $3B           ; Set low byte $CB.
07:A811   8   8   LDA #$C4
07:A813   8   8   STA $3C           ; Set high byte $C4.
07:A815   8   8   LDA #$02
07:A817   8   8   STA $02           ; Return to choice with no rest entry in that table.
07:A819   8   8   RTS
```

### 07:A81A

Toss dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:A81A   8   8   LDX $03
07:A81C   8   8   JMP ($A81F,X)     ; Select one of four even offsets.
```

### 07:A827

Start vertical toss.

```asm
; Source    M   X   Instruction       Interpretation
07:A827   8   8   SEP #$20
07:A829   8   8   REP #$10
07:A82B   8  16   STZ $3F           ; Separate the two hitboxes.
07:A82D   8  16   LDX $37
07:A82F   8  16   LDA #$02
07:A831   8  16   STA $003B,X       ; Send vertical command 2. The normal vertical toss sends command 2 on visits 3 and 92. The later child slot consumes the command in the same pass.
07:A834   8  16   SEP #$10
07:A836   8   8   JSR $AB5D         ; Face the player.
07:A839   8   8   LDA #$04
07:A83B   8   8   JSL $08C690       ; Request pose 4.
07:A83F   8   8   LDA #$02
07:A841   8   8   STA $03           ; Wait for the companion's reply.
07:A843   8   8   RTS
```

### 07:A844

Wait specifically for reply 6.

```asm
; Source    M   X   Instruction       Interpretation
07:A844   8   8   SEP #$20
07:A846   8   8   REP #$10
07:A848   8  16   LDX $37
07:A84A   8  16   LDA $003A,X       ; Read the child's reply.
07:A84D   8  16   CMP #$FF
07:A84F   8  16   BEQ $07:A861      ; $FF loses the link.
07:A851   8  16   CMP #$06
07:A853   8  16   BEQ $07:A856      ; Only 6 advances. An immediate 8 is not accepted here. Reply 8 arriving before 6 fails this test. A prepared direct return on 9 leaves action 6, substep 2 through 100.
07:A855   8  16   RTS
```

### 07:A856

Begin recovery pose.

```asm
; Source    M   X   Instruction       Interpretation
07:A856   8  16   LDA #$05
07:A858   8  16   JSL $08C690       ; Switch to pose 5 after reply 6. The normal owner consumes reply 6 on visits 39 and 128, one update after each publication.
07:A85C   8  16   LDA #$04
07:A85E   8  16   STA $03           ; Now wait for reply 8.
07:A860   8  16   RTS
```

### 07:A861

Lost while waiting for descent.

```asm
; Source    M   X   Instruction       Interpretation
07:A861   8  16   STZ $37           ; Clear both link bytes. A pre-motion material hit on 9 clears this link on 10. A Buster defeat on 17 publishes the terminal reply on 18 and clears this link on 19.
07:A863   8  16   STZ $38
07:A865   8  16   LDA #$02
07:A867   8  16   STA $02           ; Choose again.
07:A869   8  16   RTS
```

### 07:A86A

Toss return gate.

```asm
; Source    M   X   Instruction       Interpretation
07:A86A   8   8   SEP #$20
07:A86C   8   8   REP #$10
07:A86E   8  16   LDX $37
07:A870   8  16   LDA $003A,X
07:A873   8  16   CMP #$08
07:A875   8  16   BEQ $07:A87C      ; 8 means overlap.
07:A877   8  16   CMP #$FF
07:A879   8  16   BEQ $07:A885      ; $FF discards the link.
07:A87B   8  16   RTS
```

### 07:A87C

Successful rejoin.

```asm
; Source    M   X   Instruction       Interpretation
07:A87C   8  16   LDA #$01
07:A87E   8  16   STA $3F           ; Select combined box.
07:A880   8  16   LDA #$06
07:A882   8  16   STA $03           ; Wait for recovery end. With fractions retained, recovery begins on 43 and 131. Discarding the child's fractional Y during mounted copies moves the second recovery to 132.
07:A884   8  16   RTS
```

### 07:A885

Lost while waiting for rejoin.

```asm
; Source    M   X   Instruction       Interpretation
07:A885   8  16   STZ $37           ; Clear the link. The same material hit on 39 occurs after the first descent notice. Owner substep 4 handles it on 40.
07:A887   8  16   STZ $38
07:A889   8  16   LDA #$02
07:A88B   8  16   STA $02           ; Return to choice.
07:A88D   8  16   RTS
```

### 07:A88E

Recovery waits.

```asm
; Source    M   X   Instruction       Interpretation
07:A88E   8   8   LDA $0F
07:A890   8   8   BMI $07:A893      ; Finish when bit 7 is set.
07:A892   8   8   RTS
```

### 07:A893

Finish toss.

```asm
; Source    M   X   Instruction       Interpretation
07:A893   8   8   LDA #$BB
07:A895   8   8   STA $3B
07:A897   8   8   LDA #$C4
07:A899   8   8   STA $3C           ; Restore table $C4BB.
07:A89B   8   8   LDA #$02
07:A89D   8   8   STA $02           ; Select decision. Decision is ready on visits 90 and 179 despite the second-flight rejoin offset.
07:A89F   8   8   RTS
```

### 07:A8A0

Single-hop dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:A8A0   8   8   LDX $03
07:A8A2   8   8   JMP ($A8A5,X)     ; Offset 2 uses $AAF4. Offset 4 moves only after the marker.
```

### 07:A8AD

Single-hop home bounds.

```asm
; Source    M   X   Instruction       Interpretation
07:A8AD   8   8   SEP #$20
07:A8AF   8   8   REP #$10
07:A8B1   8  16   STZ $3F
07:A8B3   8  16   LDX $37
07:A8B5   8  16   BEQ $07:A8BE      ; No link skips mounting.
07:A8B7   8  16   LDA #$01
07:A8B9   8  16   STA $003B,X       ; Command 1.
07:A8BC   8  16   STA $3F           ; Use combined box when linked.
07:A8BE   8  16   LDA #$40
07:A8C0   8  16   STA $1E
07:A8C2   8  16   STZ $1F
07:A8C4   8  16   SEP #$10
07:A8C6   8   8   REP #$20
07:A8C8  16   8   JSR $AB5D         ; Face player with word A preserved.
07:A8CB  16   8   LDA $39
07:A8CD  16   8   SEC
07:A8CE  16   8   SBC #$0080
07:A8D1  16   8   CMP $05
07:A8D3  16   8   BCS $07:A8E5      ; Unsigned home-128 >= X forces right, including equality. At X=432 a home X of 560 forces right even for a target one pixel to the left. The same test holds for wrapped home X=127.
07:A8D5  16   8   CLC
07:A8D6  16   8   ADC #$0100
07:A8D9  16   8   CMP $05
07:A8DB  16   8   BCS $07:A8EB      ; If home+128 >= X keep the original facing. At X=432 and home X=304 the upper bound is inclusive for retaining the prior facing. Home X=303 forces left.
07:A8DD  16   8   SEP #$20
07:A8DF   8   8   LDA #$40
07:A8E1   8   8   TRB $11           ; Strictly beyond the upper limit force left.
07:A8E3   8   8   BRA $07:A8EB      ; Merge before the speed selection.
```

### 07:A8E5

Set rightward facing.

```asm
; Source    M   X   Instruction       Interpretation
07:A8E5  16   8   SEP #$20
07:A8E7   8   8   LDA #$40
07:A8E9   8   8   TSB $11           ; Set bit 6.
07:A8EB   8   8   SEP #$20          ; Normalize A. Unsigned upper-bound retention can also reach this point with word A.
07:A8ED   8   8   LDA $11
07:A8EF   8   8   BIT #$40
07:A8F1   8   8   REP #$20
07:A8F3  16   8   BNE $07:A8FA      ; Bit 6 selects positive speed.
07:A8F5  16   8   LDA #$FE80
07:A8F8  16   8   BRA $07:A8FD      ; Left uses -$0180.
```

### 07:A8FA

Launch single hop.

```asm
; Source    M   X   Instruction       Interpretation
07:A8FA  16   8   LDA #$0180
07:A8FD  16   8   STA $1A           ; Write signed speed, 1.5 pixels per update.
07:A8FF  16   8   LDA #$0300
07:A902  16   8   STA $1C           ; Upward speed is 3.
07:A904  16   8   SEP #$20
07:A906   8   8   LDA #$06
07:A908   8   8   JSL $08C690       ; Select pose 6.
07:A90C   8   8   LDA #$02
07:A90E   8   8   STA $03           ; Substate 2 waits for the low marker bit before moving. Visit 3 sets both launch words. The low marker bit appears after animation advances on visit 8. Body state changes on 9.
07:A910   8   8   RTS
```

### 07:A911

Single-hop motion.

```asm
; Source    M   X   Instruction       Interpretation
07:A911   8   8   LDA #$40
07:A913   8   8   STA $1E           ; Use $40 acceleration.
07:A915   8   8   JSL $00D919       ; Accelerate and move. First displacement on visit 10. The upward word has fallen from 768 to 704 by the first position store.
07:A919   8   8   JSL $08CD5E       ; Resolve terrain.
07:A91D   8   8   LDA $2B
07:A91F   8   8   BIT #$03
07:A921   8   8   BEQ $07:A927      ; Bits 0 or 1 stop horizontal motion.
07:A923   8   8   STZ $1A
07:A925   8   8   STZ $1B
07:A927   8   8   BIT #$04
07:A929   8   8   BEQ $07:A935      ; Bit 2 selects landing.
07:A92B   8   8   LDA #$07
07:A92D   8   8   JSL $08C690       ; Start pose 7.
07:A931   8   8   LDA #$06
07:A933   8   8   STA $03           ; Enter landing wait.
07:A935   8   8   RTS
```

### 07:A936

Landing wait.

```asm
; Source    M   X   Instruction       Interpretation
07:A936   8   8   LDA $0F
07:A938   8   8   BMI $07:A93B      ; Pose end enables the next decision.
07:A93A   8   8   RTS
```

### 07:A93B

End single hop.

```asm
; Source    M   X   Instruction       Interpretation
07:A93B   8   8   LDA #$BB
07:A93D   8   8   STA $3B
07:A93F   8   8   LDA #$C4
07:A941   8   8   STA $3C           ; Restore $C4BB.
07:A943   8   8   LDA #$02
07:A945   8   8   STA $02           ; Select decision.
07:A947   8   8   STZ $03           ; Clear substate.
07:A949   8   8   RTS
```

### 07:A94A

Volley dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:A94A   8   8   LDX $03
07:A94C   8   8   JMP ($A94F,X)     ; Four even states separate marker detection from allocation.
```

### 07:A957

Freeze and face before firing.

```asm
; Source    M   X   Instruction       Interpretation
07:A957   8   8   SEP #$20
07:A959   8   8   REP #$10
07:A95B   8  16   STZ $3F
07:A95D   8  16   LDX $37
07:A95F   8  16   BEQ $07:A968      ; No link leaves the single box.
07:A961   8  16   LDA #$01
07:A963   8  16   STA $003B,X       ; Command 1.
07:A966   8  16   STA $3F           ; Enable combined box.
07:A968   8  16   SEP #$10
07:A96A   8   8   JSR $AB5D         ; Face player.
07:A96D   8   8   REP #$20
07:A96F  16   8   STZ $1A           ; Clear both speeds.
07:A971  16   8   STZ $1C
07:A973  16   8   SEP #$20
07:A975   8   8   REP #$10
07:A977   8  16   LDA #$08
07:A979   8  16   LDX $37
07:A97B   8  16   BEQ $07:A984      ; Default to pose 8. After forced material-$40 child loss, decision 11 under scene 1 starts the unpaired action on 12. Pose 8 first shows frame 3. Marker 94 and release 96 preserve the paired delay.
07:A97D   8  16   LDA #$01
07:A97F   8  16   STA $003C,X       ; Disable companion updates after motion.
07:A982   8  16   LDA #$0A          ; Select pose 10 if linked.
07:A984   8  16   SEP #$10
07:A986   8   8   JSL $08C690       ; Initialize pose.
07:A98A   8   8   LDA #$02
07:A98C   8   8   STA $03           ; Wait for marker.
07:A98E   8   8   RTS
```

### 07:A98F

Read volley marker.

```asm
; Source    M   X   Instruction       Interpretation
07:A98F   8   8   LDA $0F
07:A991   8   8   AND #$7F
07:A993   8   8   BNE $07:A996      ; Any nonzero low seven bits schedule release. From the first stage 02 marker with the linked child, pose frame 26 shows the low marker on visit 85. This gate reads it on 86.
07:A995   8   8   RTS
```

### 07:A996

Separate the release update.

```asm
; Source    M   X   Instruction       Interpretation
07:A996   8   8   LDA #$04
07:A998   8   8   STA $03           ; Set substate 4 and return without allocating.
07:A99A   8   8   RTS
```

### 07:A99B

Start reverse traversal.

```asm
; Source    M   X   Instruction       Interpretation
07:A99B   8   8   REP #$30
07:A99D  16  16   LDY #$0008        ; Three four-byte velocity pairs. Begin at offset 8.
07:A9A0  16  16   JSL $00DB1C       ; Eight-slot pool. First attempt enters M16, retries M8. The allocator normalizes internally and returns M8/X16. Visit 87 follows the normal projectile scan. The weather actor $19 holds $1318, so the free choices are $1358, $1398 and $13D8.
```

### 07:A9A4

Populate each available shot.

```asm
; Source    M   X   Instruction       Interpretation
07:A9A4   8  16   BNE $07:A9ED      ; Failure skips this vector and still advances Y. Z set succeeds with X pointing to a zero word. Z clear has X=$1518. Each attempt retains the current Y. Tested all 256 vacancy masks with inactive $0200 headers as reservations.
07:A9A6   8  16   REP #$20
07:A9A8  16  16   LDA $05
07:A9AA  16  16   STA $0005,X       ; Copy integer X only.
07:A9AD  16  16   LDA $08
07:A9AF  16  16   SEC
07:A9B0  16  16   SBC #$000A
07:A9B3  16  16   STA $0008,X       ; Set integer Y ten pixels above the body.
07:A9B6  16  16   LDA $C4DB,Y       ; Horizontal magnitude from DB:$C4DB+Y. The live DBR is $06, D=$0D18, M16/X16 and Y=8,4,0 on full success. File $0344DB..$0344E6 supplies magnitudes 195, 425 and 512 in firing order. The left branch rereads the same indices at $07:A9C3.
07:A9B9  16  16   STA $001A,X
07:A9BC  16  16   LDA $11
07:A9BE  16  16   BIT #$0040
07:A9C1  16  16   BNE $07:A9CD      ; Facing bit 6 keeps positive X.
07:A9C3  16  16   LDA $C4DB,Y
07:A9C6  16  16   EOR #$FFFF
07:A9C9  16  16   INC A
07:A9CA  16  16   STA $001A,X       ; Otherwise negate the word.
07:A9CD  16  16   LDA $C4DD,Y       ; Positive upward speed follows at +2. The corresponding upward words are 473, 284 and 0. Velocities are in 1/256 pixel per update.
07:A9D0  16  16   STA $001C,X
07:A9D3  16  16   STZ $0002,X       ; Clear substate pair.
07:A9D6  16  16   SEP #$20
07:A9D8   8  16   INC $0000,X       ; Activate.
07:A9DB   8  16   LDA #$05
07:A9DD   8  16   STA $000A,X       ; Write projectile $05.
07:A9E0   8  16   STZ $0001,X       ; Initialize its phase.
07:A9E3   8  16   LDA $11
07:A9E5   8  16   STA $0011,X       ; Copy attribute byte.
07:A9E8   8  16   LDA $18
07:A9EA   8  16   STA $0018,X       ; Copy tile base byte.
07:A9ED   8  16   DEY               ; Subtract four from Y.
07:A9EE   8  16   DEY
07:A9EF   8  16   DEY
07:A9F0   8  16   DEY
07:A9F1   8  16   BPL $07:A9A0      ; Continue for offsets 4 and 0, stopping at $FFFC.
07:A9F3   8  16   SEP #$10
07:A9F5   8   8   LDA #$2E
07:A9F7   8   8   JSL $00851E       ; Issue the common request after all attempts, including failures. One request $2E with M8/X8, Y=$FC even on total exhaustion.
07:A9FB   8   8   LDA #$06
07:A9FD   8   8   STA $03           ; Enter recovery.
07:A9FF   8   8   RTS
```

### 07:AA00

Volley wait.

```asm
; Source    M   X   Instruction       Interpretation
07:AA00   8   8   LDA $0F
07:AA02   8   8   BMI $07:AA05      ; Only the end bit finishes.
07:AA04   8   8   RTS
```

### 07:AA05

Finish volley.

```asm
; Source    M   X   Instruction       Interpretation
07:AA05   8   8   LDA #$BB
07:AA07   8   8   STA $3B
07:AA09   8   8   LDA #$C4
07:AA0B   8   8   STA $3C           ; Restore $C4BB.
07:AA0D   8   8   LDA #$02
07:AA0F   8   8   STA $02           ; Enter decision. Paired visit 136 restores decision with +$03 still 6. The next selection fires again at 222.
07:AA11   8   8   RTS
```

### 07:AA12

Double-hop dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:AA12   8   8   LDX $03
07:AA14   8   8   JMP ($AA17,X)     ; Offsets 2 and 4 lead to countdown and pose-6 marker wait in that order.
```

### 07:AA23

Prepare double hop.

```asm
; Source    M   X   Instruction       Interpretation
07:AA23   8   8   LDA #$04
07:AA25   8   8   JSL $08C690       ; Select pose 4.
07:AA29   8   8   JSR $AB5D         ; Face player.
07:AA2C   8   8   REP #$10
07:AA2E   8  16   LDX $37
07:AA30   8  16   BEQ $07:AA3C      ; No link skips child writes.
07:AA32   8  16   LDA #$03
07:AA34   8  16   STA $003B,X       ; Command 3 requests diagonal flight.
07:AA37   8  16   STZ $003C,X       ; Permit child presentation.
07:AA3A   8  16   STZ $3F           ; Use single body region.
07:AA3C   8  16   SEP #$10
07:AA3E   8   8   LDA #$04
07:AA40   8   8   STA $34           ; Seed a four-count delay. Visit 3 installs the delay. The pose 4 sequence is interrupted at the end of the countdown, before its own marker.
07:AA42   8   8   LDA #$02
07:AA44   8   8   STA $35           ; Two landings remain.
07:AA46   8   8   LDA $1F53
07:AA49   8   8   STA $3E           ; Snapshot scene byte into +$3E.
07:AA4B   8   8   LDA #$02
07:AA4D   8   8   STA $03           ; Start at offset 2 for four ticks of delay before the marker gate.
07:AA4F   8   8   RTS
```

### 07:AA50

Windup.

```asm
; Source    M   X   Instruction       Interpretation
07:AA50   8   8   SEP #$20
07:AA52   8   8   DEC $34           ; Count down once per action update. Visits 4..7 change the count from 4 to 0. Both velocity words are ready at the end of 7.
07:AA54   8   8   BEQ $07:AA57      ; Only zero launches.
07:AA56   8   8   RTS
```

### 07:AA57

Select fast hop direction.

```asm
; Source    M   X   Instruction       Interpretation
07:AA57   8   8   REP #$20
07:AA59  16   8   LDA #$02A0
07:AA5C  16   8   STA $0000         ; Magnitude $02A0.
07:AA5F  16   8   LDA $11
07:AA61  16   8   BIT #$0040
07:AA64  16   8   BEQ $07:AA6B      ; Bit clear negates.
07:AA66  16   8   LDA $0000
07:AA69  16   8   BRA $07:AA72      ; Positive speed joins the launch.
```

### 07:AA6B

Launch after the delay.

```asm
; Source    M   X   Instruction       Interpretation
07:AA6B  16   8   LDA $0000
07:AA6E  16   8   EOR #$FFFF
07:AA71  16   8   INC A
07:AA72  16   8   STA $1A           ; Store signed X.
07:AA74  16   8   LDA #$0200
07:AA77  16   8   STA $1C           ; Upward speed 2.
07:AA79  16   8   SEP #$20
07:AA7B   8   8   LDA #$06
07:AA7D   8   8   JSL $08C690       ; Select pose 6.
07:AA81   8   8   LDA #$04
07:AA83   8   8   STA $03           ; Select substate 4. Wait on pose 6 bit 0 before entering motion at offset 6.
07:AA85   8   8   RTS
```

### 07:AA86

Double-hop movement.

```asm
; Source    M   X   Instruction       Interpretation
07:AA86   8   8   JSL $00D919       ; Apply acceleration before displacement. First arc movement on 14. At X=432, both signs land on 27. The next arc moves on 45 and lands on 57.
07:AA8A   8   8   JSL $08CD5E       ; Resolve collision.
07:AA8E   8   8   LDA $2B
07:AA90   8   8   BIT #$03
07:AA92   8   8   BEQ $07:AA98      ; Wall flags clear both horizontal bytes.
07:AA94   8   8   STZ $1A           ; With target X=1416 the first arc meets the wall on 17. Stored horizontal speed remains zero for the next launch.
07:AA96   8   8   STZ $1B
07:AA98   8   8   BIT #$04
07:AA9A   8   8   BNE $07:AA9D      ; Landing flag advances.
07:AA9C   8   8   RTS
```

### 07:AA9D

Landing pose.

```asm
; Source    M   X   Instruction       Interpretation
07:AA9D   8   8   LDA #$07
07:AA9F   8   8   JSL $08C690       ; Select pose 7.
07:AAA3   8   8   LDA #$08
07:AAA5   8   8   STA $03           ; Wait for pose end.
07:AAA7   8   8   RTS
```

### 07:AAA8

Landing wait.

```asm
; Source    M   X   Instruction       Interpretation
07:AAA8   8   8   LDA $0F
07:AAAA   8   8   BMI $07:AAAD      ; Bit 7 gates the hop counter.
07:AAAC   8   8   RTS
```

### 07:AAAD

Relaunch or wait for link.

```asm
; Source    M   X   Instruction       Interpretation
07:AAAD   8   8   DEC $35
07:AAAF   8   8   BEQ $07:AAC5      ; After two landings proceed to rejoin.
07:AAB1   8   8   REP #$20
07:AAB3  16   8   LDA #$0200
07:AAB6  16   8   STA $1C           ; Only vertical speed is reset. A wall-stopped first leap leaves the next vertical.
07:AAB8  16   8   SEP #$20
07:AABA   8   8   LDA #$06
07:AABC   8   8   JSL $08C690       ; Resume pose 6.
07:AAC0   8   8   LDA #$04
07:AAC2   8   8   STA $03           ; Return to the pose marker wait at substate 4. Visit 38 restores the pose-6 gate. The low marker bit is present after animation on 43 and consumed on 44.
07:AAC4   8   8   RTS
```

### 07:AAC5

Switch to rejoin.

```asm
; Source    M   X   Instruction       Interpretation
07:AAC5   8   8   LDA #$0A
07:AAC7   8   8   STA $03           ; Select offset $0A.
07:AAC9   8   8   RTS
```

### 07:AACA

Double-hop completion.

```asm
; Source    M   X   Instruction       Interpretation
07:AACA   8   8   SEP #$20
07:AACC   8   8   REP #$10
07:AACE   8  16   LDX $37
07:AAD0   8  16   BEQ $07:AAE6      ; A null link takes the same branch as reply 8.
07:AAD2   8  16   LDA $003A,X
07:AAD5   8  16   CMP #$FF
07:AAD7   8  16   BEQ $07:AADE      ; Only explicit $FF clears the combined flag.
07:AAD9   8  16   CMP #$08
07:AADB   8  16   BEQ $07:AAE6      ; 8 rejoins. Other replies keep waiting.
07:AADD   8  16   RTS
```

### 07:AADE

Lost on double hop.

```asm
; Source    M   X   Instruction       Interpretation
07:AADE   8  16   STZ $3F           ; Clear combined flag and both link bytes.
07:AAE0   8  16   STZ $37
07:AAE2   8  16   STZ $38
07:AAE4   8  16   BRA $07:AAEA      ; Skip the combined write.
```

### 07:AAE6

End with a return or a missing link.

```asm
; Source    M   X   Instruction       Interpretation
07:AAE6   8  16   LDA #$01
07:AAE8   8  16   STA $3F           ; Set combined flag even on the null-link branch from $AAD0.
07:AAEA   8  16   LDX #$C4BB
07:AAED   8  16   STX $3B           ; Word store restores the normal table.
07:AAEF   8  16   LDA #$02
07:AAF1   8  16   STA $02           ; Select decision.
07:AAF3   8  16   RTS
```

### 07:AAF4

Shared marker gate.

```asm
; Source    M   X   Instruction       Interpretation
07:AAF4   8   8   LDA $0F
07:AAF6   8   8   BIT #$01          ; Test bit 0 alone, unlike the volley.
07:AAF8   8   8   BEQ $07:AAFE      ; Wait if clear. This marker follows the double-hop countdown.
07:AAFA   8   8   INC $03           ; Advance by two. The single hop enters here at offset 2, the double hop at offset 4. The shared gate advances on visit 9 for one hop, or on 13 and 44 for two. A successful test still returns before this actor moves.
07:AAFC   8   8   INC $03
07:AAFE   8   8   RTS
```

### 07:AAFF

Departure entry.

```asm
; Source    M   X   Instruction       Interpretation
07:AAFF   8   8   LDX $03
07:AB01   8   8   BNE $07:AB20      ; Later updates count down.
07:AB03   8   8   LDA #$B4
07:AB05   8   8   STA $34           ; Store 180. On the switch route admission 20, allocation 21 and decision 22 precede entry 23. The first decrement occurs on 24.
07:AB07   8   8   STZ $3F           ; Start with single box.
07:AB09   8   8   LDA $37
07:AB0B   8   8   ORA $38
07:AB0D   8   8   BNE $07:AB13      ; Test both link bytes.
07:AB0F   8   8   LDA #$0B
07:AB11   8   8   BRA $07:AB19      ; Use pose 11 without a child.
```

### 07:AB13

Combined departure.

```asm
; Source    M   X   Instruction       Interpretation
07:AB13   8   8   LDA #$01
07:AB15   8   8   STA $3F           ; Combined box and pose 12. The child keeps its own collision pass while the owner uses $06:C4B1.
07:AB17   8   8   LDA #$0C
07:AB19   8   8   JSL $08C690       ; Install departure pose.
07:AB1D   8   8   INC $03           ; Mark initialized.
07:AB1F   8   8   RTS
```

### 07:AB20

Departure lifetime.

```asm
; Source    M   X   Instruction       Interpretation
07:AB20   8   8   DEC $34
07:AB22   8   8   BNE $07:AB2F      ; Only nonterminal ticks can allocate a particle. The 180th decrement on 203 skips the cadence even in a control with $09CC=208.
07:AB24   8   8   JSL $08E0F0       ; Request the terminal effect. $08:E0F0 issues command $23 even on small-pool failure. The active main loop resumes at $07:A6B6 and checks collisions again.
07:AB28   8   8   LDA #$04
07:AB2A   8   8   STA $01           ; Schedule phase 4.
07:AB2C   8   8   STZ $02           ; Clear action. The active caller still resumes this update.
07:AB2E   8   8   RTS
```

### 07:AB2F

Tail-call departure particle logic.

```asm
; Source    M   X   Instruction       Interpretation
07:AB2F   8   8   JMP $AB75         ; Return from the particle helper goes to the active body.
```

### 07:AB32

Release link and free body.

```asm
; Source    M   X   Instruction       Interpretation
07:AB32   8   8   REP #$10
07:AB34   8  16   LDX $37
07:AB36   8  16   BEQ $07:AB3D      ; Null link skips the command.
07:AB38   8  16   LDA #$04
07:AB3A   8  16   STA $003B,X       ; Send command 4 to a linked child without touching its +$3C gate. Tick 204. The child later in the same scan consumes 4, moves downward 64 subpixels and clears its command latch.
07:AB3D   8  16   SEP #$10
07:AB3F   8   8   JML $00DB4B       ; Rearm the parent row and clear the slot.
```

### 07:AB43

Select the body hitbox.

```asm
; Source    M   X   Instruction       Interpretation
07:AB43   8   8   REP #$20
07:AB45  16   8   LDA $3F
07:AB47  16   8   AND #$00FF        ; Ignore the adjacent byte.
07:AB4A  16   8   BNE $07:AB51      ; Combined flag selects $C4B1.
07:AB4C  16   8   LDA #$C4A7
07:AB4F  16   8   BRA $07:AB54      ; Otherwise use $C4A7.
```

### 07:AB51

Publish the body hitbox.

```asm
; Source    M   X   Instruction       Interpretation
07:AB51  16   8   LDA #$C4B1
07:AB54  16   8   STA $20           ; Write the bank-local pointer.
07:AB56  16   8   SEP #$20
07:AB58   8   8   JSL $08D79A       ; Run the weapon collision service. The weapon ID stored by $08:B86A becomes the column at $08:DAA0, masked to eight bits with M16/X16. The reader takes the row word at $08:DAB9 and adds the column. $08:DAD4 reads one byte at $06:F3A4+Y with M8/X16. For body row 2 and columns 0, 1 and 3 this gives $06:F4A2/A3/A5, values 3, 5 and 8.
07:AB5C   8   8   RTS
```

### 07:AB5D

Face the player.

```asm
; Source    M   X   Instruction       Interpretation
07:AB5D   8   8   PHP               ; Save status. The single hop can enter with word A.
07:AB5E   8   8   SEP #$20
07:AB60   8   8   LDA #$40
07:AB62   8   8   TRB $11           ; Default to left.
07:AB64   8   8   REP #$20
07:AB66  16   8   LDA $09DD
07:AB69  16   8   CMP $05
07:AB6B  16   8   SEP #$20
07:AB6D   8   8   BCC $07:AB73      ; Keep left if player X is strictly smaller.
07:AB6F   8   8   LDA #$40
07:AB71   8   8   TSB $11           ; Equality faces right.
07:AB73   8   8   PLP               ; Restore the incoming A width.
```

### 07:AB74

Facing return.

```asm
; Source    M   X   Instruction       Interpretation
07:AB74   8   8   RTS               ; RTS also accepts word A from the single-hop call.
```

### 07:AB75

Departure particle cadence.

```asm
; Source    M   X   Instruction       Interpretation
07:AB75   8   8   LDA $09CC
07:AB78   8   8   AND #$07          ; Low three bits of the global logic counter. With tick 0 as initial clock the first and last attempts in this path occur at 24 and 200. A separate eight-phase sweep confirms the gate.
07:AB7A   8   8   BEQ $07:AB7D      ; Attempt only on multiples of eight.
07:AB7C   8   8   RTS
```

### 07:AB7D

Request one small-effect slot.

```asm
; Source    M   X   Instruction       Interpretation
07:AB7D   8   8   REP #$10
07:AB7F   8  16   JSL $00DA97       ; Pool $1818..$1D17, 40 slots of $20 bytes.
07:AB83   8  16   BEQ $07:AB88      ; Only success consumes the two random draws. Return M8/X16. A clear Z and X=$1D18 take failure. Header $0200 counts as occupied even when inactive.
07:AB85   8  16   SEP #$10
07:AB87   8   8   RTS               ; Failure returns without retrying this tick.
```

### 07:AB88

Initialize a departure particle.

```asm
; Source    M   X   Instruction       Interpretation
07:AB88   8  16   INC $0000,X       ; Activate the slot.
07:AB8B   8  16   LDA #$10
07:AB8D   8  16   STA $000A,X       ; Effect $10.
07:AB90   8  16   STZ $0001,X
07:AB93   8  16   LDA #$10
07:AB95   8  16   STA $0002,X       ; Set its local mode to $10. ID $10, mode $10 and parameter $14 select the effect reader $03:EAC3 and later $03:EBC3. Its table row begins at $06:E83F. In this use the Y speed is $0100.
07:AB98   8  16   STZ $0003,X
07:AB9B   8  16   LDA #$14
07:AB9D   8  16   STA $000B,X       ; Parameter $14.
07:ABA0   8  16   LDA #$34
07:ABA2   8  16   STA $0011,X       ; Attribute $34.
07:ABA5   8  16   REP #$20
07:ABA7  16  16   JSL $08CB42       ; First RNG advance. The first particle on tick 24 advances $C8C3 to $5A1D and then $0E2B at $07:ABBB, setting (661,879). The later weather selection advances to $2A55.
07:ABAB  16  16   LDA $09D6
07:ABAE  16  16   AND #$000F
07:ABB1  16  16   SEC
07:ABB2  16  16   SBC #$0008
07:ABB5  16  16   CLC
07:ABB6  16  16   ADC $05
07:ABB8  16  16   STA $0005,X       ; X offset from -8 to +7.
07:ABBB  16  16   JSL $08CB42       ; Second advance.
07:ABBF  16  16   AND #$001F
07:ABC2  16  16   SEC
07:ABC3  16  16   SBC #$0010
07:ABC6  16  16   CLC
07:ABC7  16  16   ADC $08
07:ABC9  16  16   STA $0008,X       ; Y offset from -16 to +15.
07:ABCC  16  16   STZ $001A,X       ; No horizontal velocity.
07:ABCF  16  16   LDA #$0100
07:ABD2  16  16   STA $001C,X       ; Upward velocity 1 pixel per update.
07:ABD5  16  16   SEP #$20
07:ABD7   8  16   RTS               ; X stays wide on this success path. Initialized via $00:D008 on the same tick. The first instance moves on ticks 25..48, sets a negative marker on 48 and retires before motion on 49. A single free slot serves every fourth attempt.
```

### 07:ABD8

Companion phase dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:ABD8   8   8   LDX $01
07:ABDA   8   8   JMP ($ABDD,X)     ; Use independent child phase +$01.
```

### 07:ABE3

Child initialization.

```asm
; Source    M   X   Instruction       Interpretation
07:ABE3   8   8   JSL $00DA22       ; Common setup selects phase 2. A free slot above the owner initializes in the allocation pass. If $0D58 owns $0D18 the lower child keeps phase zero until the next pass. D=$0D58 retains row 3. This selects $06:F3AA, offset $0124. Rows 4, 17, 18 and 19 share its payload. The selector actually observed is 3.
07:ABE7   8   8   LDA #$06
07:ABE9   8   8   STA $12           ; Use draw selector 6.
07:ABEB   8   8   LDA #$03
07:ABED   8   8   STA $27           ; 3 HP.
07:ABEF   8   8   STA $26           ; 3 contact damage.
07:ABF1   8   8   LDA #$40
07:ABF3   8   8   STA $1E           ; $40 acceleration.
07:ABF5   8   8   STZ $1F
07:ABF7   8   8   LDA $11
07:ABF9   8   8   STA $33           ; Save the attribute mask.
07:ABFB   8   8   STZ $30
07:ABFD   8   8   STZ $39           ; Clear local result.
07:ABFF   8   8   STZ $3B           ; Clear pending command. The reverse link and suppression byte survive.
07:AC01   8   8   LDA #$01
07:AC03   8   8   JSL $08C690       ; Select pose 1.
07:AC07   8   8   REP #$20
07:AC09  16   8   LDA #$C4E7
07:AC0C  16   8   STA $20           ; Hitbox pointer $C4E7.
07:AC0E  16   8   STZ $1A           ; Clear both velocities.
07:AC10  16   8   STZ $1C
07:AC12  16   8   SEP #$20
07:AC14   8   8   STZ $3A           ; Reset reply, action and substate.
07:AC16   8   8   STZ $02
07:AC18   8   8   STZ $03
07:AC1A   8   8   RTL
```

### 07:AC1B

Consume one owner command.

```asm
; Source    M   X   Instruction       Interpretation
07:AC1B   8   8   LDA $33
07:AC1D   8   8   TSB $11           ; Restore saved attributes.
07:AC1F   8   8   LDA $3B
07:AC21   8   8   BEQ $07:AC2B      ; Zero preserves the current action.
07:AC23   8   8   DEC A
07:AC24   8   8   ASL A
07:AC25   8   8   STA $02           ; Write 2*(command-1) as the action byte. After a delayed allocation on 3 the $0C double hop sends command 3 on tick 5. A higher child consumes it on 5. A lower child still has +$3B=3, action 0 on 5 and advances to action 4 on 6. Command 4 maps to action 6. At (656,884), $07:AD91 sees air and the first step adds 1/4 pixel before the hit check.
07:AC27   8   8   STZ $03           ; Restart the action's substate.
07:AC29   8   8   STZ $3B           ; Acknowledge by clearing the command.
07:AC2B   8   8   LDX $02
07:AC2D   8   8   JSR ($AC63,X)     ; Dispatch before testing local result or suppression. X16 can return after the marker wait or rejoin.
```

### 07:AC30

Resolve current child result.

```asm
; Source    M   X   Instruction       Interpretation
07:AC30   8   8   LDA $39
07:AC32   8   8   BNE $07:AC53      ; Nonzero +$39 branches with N from the load.
07:AC34   8   8   LDA $3C
07:AC36   8   8   BEQ $07:AC39      ; Zero gate allows pose, damage and contact.
07:AC38   8   8   RTL               ; A suppressed child already ran its action. X16 returns also use this byte-only gate. In FireOnly at (432,948), +$3C stays 1 after command 4 on visit 35. The child falls ten times to Y=961.75. Terrain ends the fall on 45 and the slot clears on 47, still carrying 3 HP.
```

### 07:AC39

Visible child collision sequence.

```asm
; Source    M   X   Instruction       Interpretation
07:AC39   8   8   JSL $08C673       ; Advance the visible child pose. Entry X can also be wide after a command. $08:D79A forces word indexes.
07:AC3D   8   8   JSL $08D79A       ; Check incoming weapon hit. With the switch path this runs on ticks 22..213. Eligibility alone does not prove an accepted hit. The lethal-hit test exercises acceptance separately. With dx −16 in Retreat the same slot $10D8 enters this check on visit 35 in phase 6, +$30=0. Row 3 column 1 reads 5 at $06:F4C9. The earlier hit on the body did not consume the slot. At dx −32 the second overlap comes on visit 37 in phase 2.
07:AC41   8   8   BEQ $07:AC49      ; No hit continues to contact.
07:AC43   8   8   BMI $07:AC55      ; Negative status requests removal. Both HP bytes are $80 by the end of visit 35 for the centered Retreat case. The two phase-4 records clear separately on visits 36 and 37.
07:AC45   8   8   LDA #$0E
07:AC47   8   8   TRB $11           ; Positive clears bits 1..3.
07:AC49   8   8   JSL $08D752       ; Check player contact.
07:AC4D   8   8   BNE $07:AC55      ; Any nonzero return removes the child.
07:AC4F   8   8   JML $00D859       ; Otherwise draw if in range.
```

### 07:AC53

Choose effectful or silent removal.

```asm
; Source    M   X   Instruction       Interpretation
07:AC53   8   8   BPL $07:AC5C      ; A positive +$39 goes to $AC5C. A negative result falls through.
07:AC55   8   8   LDA #$04
07:AC57   8   8   STA $01           ; Enter phase 4.
07:AC59   8   8   STZ $02           ; Zero action requests the extra removal step.
07:AC5B   8   8   RTL
```

### 07:AC5C

Positive result.

```asm
; Source    M   X   Instruction       Interpretation
07:AC5C   8   8   LDA #$04
07:AC5E   8   8   STA $01           ; Phase 4.
07:AC60   8   8   STA $02           ; Nonzero action skips the extra removal effect and reply.
07:AC62   8   8   RTL
```

### 07:AC6D

Follow by copying integer fields.

```asm
; Source    M   X   Instruction       Interpretation
07:AC6D   8   8   REP #$30
07:AC6F  16  16   LDX $37           ; Read the reverse link.
07:AC71  16  16   LDA $0005,X
07:AC74  16  16   STA $05           ; Copy owner X word only.
07:AC76  16  16   LDA $0008,X
07:AC79  16  16   STA $08           ; Copy Y without the fractional byte. STA writes the integer word at +$08. On visit 43 the child goes from Y=891.5 to 900.5. The 128 at +$07 survives this operation in all subsequent mounted copies.
07:AC7B  16  16   SEP #$20
07:AC7D   8  16   LDA $0011,X
07:AC80   8  16   STA $11           ; Also copy the owner's attribute byte.
07:AC82   8  16   SEP #$10          ; Return with byte indexes.
07:AC84   8   8   RTS
```

### 07:AC85

Vertical child dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:AC85   8   8   LDX $03
07:AC87   8   8   JMP ($AC8F,X)     ; Use +$03 as the even offset.
```

### 07:AC8A

Diagonal child dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:AC8A   8   8   LDX $03
07:AC8C   8   8   JMP ($AC97,X)     ; Only the initial state differs.
```

### 07:AC9F

Vertical launch setup.

```asm
; Source    M   X   Instruction       Interpretation
07:AC9F   8   8   REP #$20
07:ACA1  16   8   STZ $1A           ; Zero horizontal speed.
07:ACA3  16   8   LDA #$04A0
07:ACA6  16   8   STA $1C           ; Store upward speed $04A0.
07:ACA8  16   8   BRA $07:ACCC      ; Join facing setup.
```

### 07:ACAA

Diagonal launch setup.

```asm
; Source    M   X   Instruction       Interpretation
07:ACAA   8   8   REP #$20
07:ACAC  16   8   LDA #$0180
07:ACAF  16   8   STA $0000         ; Magnitude $0180.
07:ACB2  16   8   LDA $09DD
07:ACB5  16   8   CMP $05
07:ACB7  16   8   BCC $07:ACBE      ; Use the player's current X relative to this child, independently of the body facing.
07:ACB9  16   8   LDA $0000
07:ACBC  16   8   BRA $07:ACC5      ; Player on or to the right keeps positive X.
```

### 07:ACBE

Diagonal left and shared launch settings.

```asm
; Source    M   X   Instruction       Interpretation
07:ACBE  16   8   LDA $0000
07:ACC1  16   8   EOR #$FFFF        ; Negate X with complement and increment.
07:ACC4  16   8   INC A
07:ACC5  16   8   STA $1A           ; Commit signed X.
07:ACC7  16   8   LDA #$0680
07:ACCA  16   8   STA $1C           ; Store upward speed $0680.
07:ACCC  16   8   SEP #$20          ; Vertical path rejoins here.
07:ACCE   8   8   LDA #$40
07:ACD0   8   8   TRB $11           ; Default to left.
07:ACD2   8   8   REP #$20
07:ACD4  16   8   LDA $09DD
07:ACD7  16   8   CMP $05
07:ACD9  16   8   SEP #$20
07:ACDB   8   8   BCC $07:ACE1      ; Keep left for strictly smaller player X.
07:ACDD   8   8   LDA #$40
07:ACDF   8   8   TSB $11           ; Otherwise set right.
07:ACE1   8   8   STZ $1F           ; No X acceleration.
07:ACE3   8   8   LDA #$40
07:ACE5   8   8   STA $1E           ; Y acceleration $40.
07:ACE7   8   8   LDA #$02
07:ACE9   8   8   STA $03           ; Enter owner-marker wait.
07:ACEB   8   8   RTS
```

### 07:ACEC

Wait for the owner's pose flag.

```asm
; Source    M   X   Instruction       Interpretation
07:ACEC   8   8   SEP #$20
07:ACEE   8   8   REP #$10
07:ACF0   8  16   LDX $37           ; Resolve body by the reverse link.
07:ACF2   8  16   LDA $000F,X
07:ACF5   8  16   AND #$7F          ; Keep the low seven owner flags.
07:ACF7   8  16   BEQ $07:AD03      ; No flag leaves the child waiting.
07:ACF9   8  16   LDA #$02
07:ACFB   8  16   JSL $08C690       ; Switch to pose 2.
07:ACFF   8  16   INC $03           ; Increment twice to reach flight state 4. X remains wide.
07:AD01   8  16   INC $03
07:AD03   8  16   RTS
```

### 07:AD04

Attached flight terrain probe.

```asm
; Source    M   X   Instruction       Interpretation
07:AD04   8   8   REP #$20
07:AD06  16   8   LDA #$0004
07:AD09  16   8   STA $29           ; Default horizontal sample is +4.
07:AD0B  16   8   STZ $2A           ; Clear the vertical byte and neighboring +$2B.
07:AD0D  16   8   LDA $11
07:AD0F  16   8   BIT #$0040
07:AD12  16   8   BEQ $07:AD19      ; Facing left keeps +4.
07:AD14  16   8   LDA #$FFFC
07:AD17  16   8   STA $29           ; Word $FFFC overwrites both signed probe bytes. Facing right samples (-4,-1).
07:AD19  16   8   SEP #$20
07:AD1B   8   8   JSL $08CB5C       ; Read the collision byte before moving.
07:AD1F   8   8   CMP #$00
07:AD21   8   8   BEQ $07:AD2E      ; Only zero permits motion.
07:AD23   8   8   JSL $08E0F0       ; Request effect on impact.
07:AD27   8   8   LDA #$FF
07:AD29   8   8   STA $39           ; Set terminal result $FF.
07:AD2B   8   8   STA $3A           ; Also notify owner immediately with $FF. At the eastern wall the companion exits phase 2 with $FF on 67. The owner sees the terminal reply when ready on 69.
07:AD2D   8   8   RTS
```

### 07:AD2E

Advance flight before testing return.

```asm
; Source    M   X   Instruction       Interpretation
07:AD2E   8   8   SEP #$20
07:AD30   8   8   JSR $AE0C         ; Move and clamp downward speed after displacement.
07:AD33   8   8   LDA $39
07:AD35   8   8   BEQ $07:AD38      ; Only a zero local result proceeds.
07:AD37   8   8   RTS
```

### 07:AD38

Select the descent window.

```asm
; Source    M   X   Instruction       Interpretation
07:AD38   8   8   REP #$30
07:AD3A  16  16   LDA $1C
07:AD3C  16  16   BPL $07:AD4B      ; Vertical speed is upward-positive. Zero and positive report 2.
07:AD3E  16  16   LDX $37           ; Use the parent as X.
07:AD40  16  16   LDA $0008,X
07:AD43  16  16   SEC
07:AD44  16  16   SBC $08           ; Subtract child Y from parent Y.
07:AD46  16  16   CMP #$0018
07:AD49  16  16   BCC $07:AD52      ; Unsigned difference 0..23 permits overlap testing. A child below its owner fails. In the leftward eastern double hop the companion enters the near-descent window on visit 60 and publishes reply 8 on 63.
07:AD4B  16  16   SEP #$20
07:AD4D   8  16   LDA #$02
07:AD4F   8  16   STA $3A           ; Reply 2 means outside this descent window.
07:AD51   8  16   RTS
```

### 07:AD52

Test the actual pair of hitboxes.

```asm
; Source    M   X   Instruction       Interpretation
07:AD52  16  16   SEP #$20
07:AD54   8  16   JSL $08D865       ; Use X=owner, D=child. The common test returns overlap in carry. At D=$0D58 and X=$0D18 this checks the same single-owner and child boxes as the 858-pair sweep. Carry set admits the boundary at |dx|=15 or height 12.
07:AD58   8  16   BCS $07:AD5F      ; On overlap skip the near-only reply.
07:AD5A   8  16   LDA #$06
07:AD5C   8  16   STA $3A           ; Reply 6 reports near descent without overlap.
07:AD5E   8  16   RTS
```

### 07:AD5F

Overlap and remount.

```asm
; Source    M   X   Instruction       Interpretation
07:AD5F   8  16   SEP #$20
07:AD61   8  16   LDA #$08
07:AD63   8  16   STA $3A           ; Send reply 8 directly. There need not be a prior reply 6. First return on 42. The second on 130 uses integer 900 minus 888. The child is still at Y=888.125 until the following copy.
07:AD65   8  16   LDA #$03
07:AD67   8  16   JSL $08C690       ; Select pose 3.
07:AD6B   8  16   STZ $02           ; Select follow action zero. This call does not yet snap position or clear flight velocities.
07:AD6D   8  16   RTS
```

### 07:AD6E

Unused terminal substate.

```asm
; Source    M   X   Instruction       Interpretation
07:AD6E   8   8   RTS               ; Both child tables have an RTS at byte offset 6.
```

### 07:AD6F

Independent motion after release.

```asm
; Source    M   X   Instruction       Interpretation
07:AD6F   8   8   JSL $00D813       ; Check camera before terrain. The attached flight at $AD04 lacks this test.
07:AD73   8   8   BCC $07:AD7A      ; Inside proceeds to the probe.
07:AD75   8   8   LDA #$40
07:AD77   8   8   STA $39           ; $40 chooses the positive removal path.
07:AD79   8   8   RTS
```

### 07:AD7A

Detached probe.

```asm
; Source    M   X   Instruction       Interpretation
07:AD7A   8   8   REP #$20
07:AD7C  16   8   LDA #$0004
07:AD7F  16   8   STA $29           ; Sample +4 horizontally by default.
07:AD81  16   8   STZ $2A           ; Zero the vertical probe.
07:AD83  16   8   LDA $11
07:AD85  16   8   BIT #$0040
07:AD88  16   8   BEQ $07:AD8F      ; Facing left leaves +4.
07:AD8A  16   8   LDA #$FFFC
07:AD8D  16   8   STA $29           ; Word $FFFC sets horizontal -4 and vertical -1.
07:AD8F  16   8   SEP #$20
07:AD91   8   8   JSL $08CB5C       ; Check the full returned collision byte. The released child facing left probes four pixels to its right before moving. From Y=884 it reaches 897.75 on 213. Next tick sees $3B at (660,897).
07:AD95   8   8   CMP #$00
07:AD97   8   8   BNE $07:AD9C      ; Any nonzero value stops motion.
07:AD99   8   8   JMP $AE0C         ; Move without reinitializing launch velocity or touching the owner link.
```

### 07:AD9C

Detached impact.

```asm
; Source    M   X   Instruction       Interpretation
07:AD9C   8   8   LDA #$FF
07:AD9E   8   8   STA $39           ; $FF schedules effectful retirement. The tick-214 collision requests phase 4 and action 0. The effect request follows on 215 and slot cleanup on 216. The separate camera-loss control bypasses the effect via +$39=$40.
07:ADA0   8   8   RTS
```

### 07:ADA1

Fifth action, distinct from release.

```asm
; Source    M   X   Instruction       Interpretation
07:ADA1   8   8   LDX $03
07:ADA3   8   8   BNE $07:ADD4      ; Nonzero substate continues the throw.
07:ADA5   8   8   REP #$20
07:ADA7  16   8   JSL $08CB42       ; Advance RNG for X.
07:ADAB  16   8   LDA $09D6
07:ADAE  16   8   AND #$03FF
07:ADB1  16   8   SEC
07:ADB2  16   8   SBC #$0200
07:ADB5  16   8   STA $1A           ; Signed horizontal speed in [-512,511] subpixels per update.
07:ADB7  16   8   JSL $08CB42       ; Draw again.
07:ADBB  16   8   LDA $09D6
07:ADBE  16   8   AND #$03FF
07:ADC1  16   8   CLC
07:ADC2  16   8   ADC #$0300
07:ADC5  16   8   STA $1C           ; Upward speed in [768,1791].
07:ADC7  16   8   SEP #$20
07:ADC9   8   8   LDA #$40
07:ADCB   8   8   STA $1E           ; Acceleration $40.
07:ADCD   8   8   STZ $1F
07:ADCF   8   8   STZ $39           ; Clear the local result.
07:ADD1   8   8   INC $03           ; Start motion next update.
07:ADD3   8   8   RTS
```

### 07:ADD4

Randomized flight.

```asm
; Source    M   X   Instruction       Interpretation
07:ADD4   8   8   JSL $00D813
07:ADD8   8   8   BCS $07:ADF2      ; Outside camera selects silent cleanup.
07:ADDA   8   8   JSL $00D919       ; Accelerate and move without the $AE0C cap.
07:ADDE   8   8   STZ $29           ; Clear both probe offsets.
07:ADE0   8   8   STZ $2A
07:ADE2   8   8   JSL $08CB5C       ; Read terrain.
07:ADE6   8   8   CMP #$33
07:ADE8   8   8   BCS $07:ADEB      ; Only values >=$33 select the impact exit.
07:ADEA   8   8   RTS
```

### 07:ADEB

Throw impact.

```asm
; Source    M   X   Instruction       Interpretation
07:ADEB   8   8   LDA #$04
07:ADED   8   8   STA $01           ; Select phase 4.
07:ADEF   8   8   STZ $02           ; Request the effect step.
07:ADF1   8   8   RTS
```

### 07:ADF2

Throw left camera.

```asm
; Source    M   X   Instruction       Interpretation
07:ADF2   8   8   LDA #$04
07:ADF4   8   8   STA $01           ; Select phase 4.
07:ADF6   8   8   STA $02           ; Skip the effect.
07:ADF8   8   8   RTS
```

### 07:ADF9

Child terminal phase.

```asm
; Source    M   X   Instruction       Interpretation
07:ADF9   8   8   LDX $02
07:ADFB   8   8   BNE $07:AE08      ; A nonzero action goes directly to cleanup.
07:ADFD   8   8   LDA #$FF
07:ADFF   8   8   STA $3A           ; Publish $FF to the reply field.
07:AE01   8   8   JSL $08E0F0       ; Request the common effect.
07:AE05   8   8   INC $02           ; On the next scan skip directly to cleanup.
07:AE07   8   8   RTL
```

### 07:AE08

Release linked-only slot.

```asm
; Source    M   X   Instruction       Interpretation
07:AE08   8   8   JML $00DB5C       ; Enter $00:DB5C after the placement rearm logic. Reply +$3A lies outside the cleared words.
```

### 07:AE0C

Post-motion fall cap.

```asm
; Source    M   X   Instruction       Interpretation
07:AE0C   8   8   PHP
07:AE0D   8   8   SEP #$20
07:AE0F   8   8   JSL $00D919       ; First subtract acceleration from upward speed and apply the resulting displacement.
07:AE13   8   8   REP #$20
07:AE15  16   8   LDA $1C
07:AE17  16   8   BPL $07:AE23      ; Rising motion is uncapped.
07:AE19  16   8   CMP #$FA00
07:AE1C  16   8   BCS $07:AE23      ; Keep values from -$0600 through -1.
07:AE1E  16   8   LDA #$FA00
07:AE21  16   8   STA $1C           ; Clamp faster falling to -6 pixels per update only after movement.
07:AE23  16   8   PLP               ; Restore saved widths.
```

### 07:AE24

Flight helper return.

```asm
; Source    M   X   Instruction       Interpretation
07:AE24   8   8   RTS               ; Returns to attached or detached caller.
```

### 01:CE56

Initialize projectile $05.

```asm
; Source    M   X   Instruction       Interpretation
01:CE56   8   8   LDX $01
01:CE58   8   8   BNE $01:CE85      ; A nonzero phase bypasses setup.
01:CE5A   8   8   LDA #$04
01:CE5C   8   8   STA $12           ; Draw selector 4.
01:CE5E   8   8   LDA #$03
01:CE60   8   8   STA $28
01:CE62   8   8   LDA #$4E
01:CE64   8   8   STA $20
01:CE66   8   8   LDA #$DE
01:CE68   8   8   STA $21           ; Complete the $DE4E hitbox pointer.
01:CE6A   8   8   LDA #$01
01:CE6C   8   8   STA $26           ; One contact damage.
01:CE6E   8   8   LDA #$FF
01:CE70   8   8   STA $27           ; Set both HP and +$30 to $FF.
01:CE72   8   8   STA $30
01:CE74   8   8   LDA #$1C
01:CE76   8   8   STA $16           ; Use group $1C.
01:CE78   8   8   LDA #$09
01:CE7A   8   8   JSL $08C690       ; Select pose 9.
01:CE7E   8   8   LDA #$60
01:CE80   8   8   STA $37           ; 96 movement updates remain.
01:CE82   8   8   INC $01           ; Mark active and return without moving. In the paired run release 87 precedes setup 88 and the first displacement on 89.
01:CE84   8   8   RTL
```

### 01:CE85

Projectile movement, collision and blink.

```asm
; Source    M   X   Instruction       Interpretation
01:CE85   8   8   JSL $00D813
01:CE89   8   8   BCS $01:CEAA      ; Outside camera retires before movement. Pre-motion bounds relative to the camera are [-64,320) horizontally and [-64,288) vertically. The rejected endpoint keeps timer 96 in the retired record.
01:CE8B   8   8   JSL $00D9AF       ; Apply constant velocity.
01:CE8F   8   8   JSL $08D752       ; Contact runs even when visibility will be suppressed.
01:CE93   8   8   LDA $37
01:CE95   8   8   DEC A
01:CE96   8   8   STA $37           ; Store the decremented lifetime.
01:CE98   8   8   BEQ $01:CEAA      ; Zero retires after the last move.
01:CE9A   8   8   CMP #$10
01:CE9C   8   8   BCS $01:CEA6      ; 16 or more takes the draw path.
01:CE9E   8   8   LDA $09CC
01:CEA1   8   8   BIT #$01
01:CEA3   8   8   BEQ $01:CEA6      ; With 1..15 left only even $09CC updates draw. Visits 169..183 use this branch. Normal dispatch has already cleared bit 7 of +$0E. A restricted scan on the next visit resubmits the last accepted draw and skips a suppressed one without advancing the timer.
01:CEA5   8   8   RTL               ; Odd logic counter skips drawing without freeing the shot.
```

### 01:CEA6

Narrow draw test.

```asm
; Source    M   X   Instruction       Interpretation
01:CEA6   8   8   JML $00D859       ; Draw only when biased unsigned deltas X+32 <320 and Y+16 <256. Failing this narrower window does not retire the shot.
```

### 01:CEAA

Projectile cleanup.

```asm
; Source    M   X   Instruction       Interpretation
01:CEAA   8   8   JML $00DB67       ; No linked row. Clear the projectile slot using $00:DB67.
```

### 00:D15A

Ordinary projectile scan.

```asm
; Source    M   X   Instruction       Interpretation
00:D15A   8   8   REP #$20
00:D15C  16   8   LDA #$1318        ; Start at $1318.
00:D15F  16   8   TCD
00:D160  16   8   SEP #$30          ; Use byte A and X before dispatch.
00:D162   8   8   LDA $00
00:D164   8   8   BEQ $00:D169      ; Skip inactive slots.
00:D166   8   8   JSR $D1AA         ; Dispatch through $FA37.
00:D169   8   8   LDA $1F26
00:D16C   8   8   BNE $00:D197      ; Check for a change of mode.
00:D16E   8   8   REP #$21
00:D170  16   8   TDC
00:D171  16   8   ADC #$0040        ; Advance one $40-byte slot.
00:D174  16   8   CMP #$1518
00:D177  16   8   BCC $00:D15F      ; Exclude $1518.
00:D179  16   8   SEP #$30
00:D17B   8   8   RTS
```

### 00:DB1C

Allocate a projectile.

```asm
; Source    M   X   Instruction       Interpretation
00:DB1C  16  16   REP #$30          ; Widen both registers on each attempt.
00:DB1E  16  16   LDX #$1318        ; Start at $1318 even on repeated requests.
00:DB21  16  16   LDA $0000,X
00:DB24  16  16   BEQ $00:DAFF      ; A zero first word succeeds through $DAFF.
00:DB26  16  16   TXA
00:DB27  16  16   CLC
00:DB28  16  16   ADC #$0040
00:DB2B  16  16   TAX
00:DB2C  16  16   CPX #$1518
00:DB2F  16  16   BCC $00:DB21      ; Search eight $40-byte slots.
00:DB31  16  16   SEP #$20
00:DB33   8  16   LDA #$01          ; Failure returns A=1. X remains a word.
00:DB35   8  16   RTL
```

### 00:DAFF

Shared allocation success.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set M and Z without narrowing X. Z signals success independently of A.
00:DB01   8  16   RTL
```

### 00:DB67

Retire the projectile.

```asm
; Source    M   X   Instruction       Interpretation
00:DB67   8   8   REP #$20
00:DB69  16   8   STZ $00           ; Free the first word.
00:DB6B  16   8   STZ $02           ; Clear local state.
00:DB6D  16   8   STZ $0E           ; Clear draw and pose flags.
00:DB6F  16   8   STZ $2C           ; Also clear +$2C. Coordinate fractions +$04 and +$07 survive this helper. The 96th step on visit 184 leaves fractions (32,160), (96,128), (0,0) facing right. At 222 the allocator reuses those exact slots and fractions. Facing left gives X fractions 224,160,0.
00:DB71  16   8   SEP #$20
00:DB73   8   8   RTL
```

### 08:CB60

Resolve the caller's signed probe bytes.

```asm
; Source    M   X   Instruction       Interpretation
08:CB60   8   8   PHD               ; Save the actor's direct page.
08:CB61   8   8   PHX
08:CB62   8   8   PHP
08:CB63   8   8   REP #$30
08:CB65  16  16   TDC
08:CB66  16  16   TAX               ; X receives its slot base.
08:CB67  16  16   LDA #$0000
08:CB6A  16  16   TCD               ; Select D zero for scratch.
08:CB6B  16  16   SEP #$20
08:CB6D   8  16   BRA $08:CB76      ; Use the common probe reader.
```

### 08:CB76

Terrain lookup used by flight and release.

```asm
; Source    M   X   Instruction       Interpretation
08:CB76   8  16   STZ $01
08:CB78   8  16   LDA $29,X         ; Read signed horizontal displacement from +$29.
08:CB7A   8  16   BPL $08:CB7E
08:CB7C   8  16   DEC $01           ; Extend a negative offset into the high scratch byte.
08:CB7E   8  16   CLC
08:CB7F   8  16   ADC $05,X         ; Add actor X low.
08:CB81   8  16   STA $00
08:CB83   8  16   LDA $06,X
08:CB85   8  16   ADC $01
08:CB87   8  16   STA $01           ; Store resulting X high.
08:CB89   8  16   STZ $03
08:CB8B   8  16   LDA $2A,X         ; Read signed vertical displacement separately from +$2A.
08:CB8D   8  16   BPL $08:CB91
08:CB8F   8  16   DEC $03           ; Sign extend negative Y too.
08:CB91   8  16   CLC
08:CB92   8  16   ADC $08,X         ; Add actor Y low.
08:CB94   8  16   STA $02
08:CB96   8  16   AND #$F0
08:CB98   8  16   STA $0A
08:CB9A   8  16   LDA $09,X
08:CB9C   8  16   ADC $03
08:CB9E   8  16   STA $03           ; Store resulting Y high.
08:CBA0   8  16   STA $0B
08:CBA2   8  16   LDA $00
08:CBA4   8  16   AND #$0F
08:CBA6   8  16   INC A
08:CBA7   8  16   STA $0C
08:CBA9   8  16   LDA $02
08:CBAB   8  16   AND #$0F
08:CBAD   8  16   INC A
08:CBAE   8  16   STA $0E
08:CBB0   8  16   REP #$20
08:CBB2  16  16   JSR $CC3C         ; Resolve the map cell.
08:CBB5  16  16   LDA $7E2800,X     ; Use its tile index.
08:CBB9  16  16   TAY
08:CBBA  16  16   LDA $09C2
08:CBBD  16  16   STA $10
08:CBBF  16  16   LDA $09C4
08:CBC2  16  16   STA $12
08:CBC4  16  16   LDA [$10],Y       ; Read the collision descriptor via a long pointer.
08:CBC6  16  16   AND #$00FF        ; Mask only to a full byte. The companion compares this result to zero.
08:CBC9  16  16   PLP               ; Restore entry status.
```

### 08:CBCA

Return sampled byte.

```asm
; Source    M   X   Instruction       Interpretation
08:CBCA   8   8   PLX               ; Recover saved X and D for the illustrated M8/X8 child call.
08:CBCB   8   8   PLD
08:CBCC   8   8   RTS
```

### 08:D8A5

Extents used when a flyer meets its uncombined owner.

```asm
; Source    M   X   Instruction       Interpretation
08:D8A5   8  16   LDA $0002,X       ; The successful pointer checks at $08:D865 and $08:D86D leave X=child hitbox and Y=owner hitbox here with D zero.
08:D8A8   8  16   CLC
08:D8A9   8  16   ADC $0002,Y       ; $C4E7 and $C4A7 have horizontal half widths 6 and 9.
08:D8AC   8  16   STA $00           ; The horizontal sum is 15.
08:D8AE   8  16   STZ $01
08:D8B0   8  16   LDA $0003,X
08:D8B3   8  16   CLC
08:D8B4   8  16   ADC $0003,Y       ; Vertical half heights 4 and 9 give 13.
08:D8B7   8  16   STA $02
08:D8B9   8  16   STZ $03           ; Clear the high byte of that sum.
```

### 08:D8FF

Horizontal boundary for rejoining.

```asm
; Source    M   X   Instruction       Interpretation
08:D8FF  16  16   LDA $00
08:D901  16  16   SEC
08:D902  16  16   SBC $04           ; Subtract the absolute center gap from 15. Equality leaves carry set.
08:D904  16  16   INC A
08:D905  16  16   STA $04
08:D907  16  16   BIT $0F
08:D909  16  16   BMI $08:D90F
08:D90B  16  16   EOR #$FFFF
08:D90E  16  16   INC A
08:D90F  16  16   STA $00
08:D911  16  16   BCC $08:D958      ; The intervening INC and sign adjustments leave carry intact. Only a larger gap exits early.
```

### 08:D946

Vertical boundary for rejoining.

```asm
; Source    M   X   Instruction       Interpretation
08:D946  16  16   LDA $02
08:D948  16  16   SEC
08:D949  16  16   SBC $06           ; Subtract absolute Y separation from 13. With owner center Y+1 and child center Y, height 12 above the owner still passes.
08:D94B  16  16   INC A
08:D94C  16  16   STA $06
08:D94E  16  16   BIT $0F
08:D950  16  16   BMI $08:D956
08:D952  16  16   EOR #$FFFF
08:D955  16  16   INC A
08:D956  16  16   STA $02
08:D958  16  16   SEP #$20          ; Both the early horizontal exit and final Y comparison preserve carry while A narrows.
08:D95A   8  16   PLD
08:D95B   8  16   PLX
08:D95C   8  16   PLY
08:D95D   8  16   RTL               ; Carry reports the overlap to $07:AD58.
```

### 00:D17C

Restricted projectile pass.

```asm
; Source    M   X   Instruction       Interpretation
00:D17C   8   8   REP #$20
00:D17E  16   8   LDA #$1318        ; Use the same projectile pool.
00:D181  16   8   TCD
00:D182  16   8   SEP #$30
00:D184   8   8   LDA $00
00:D186   8   8   BEQ $00:D197      ; Zero is inactive.
00:D188   8   8   BPL $00:D18F      ; Positive activation, as set by the volley, bypasses simulation.
00:D18A   8   8   JSR $D1B4         ; Only a negative activation byte dispatches the controller.
00:D18D   8   8   BRA $00:D197
```

### 00:D18F

Restricted shot drawing.

```asm
; Source    M   X   Instruction       Interpretation
00:D18F   8   8   LDA $0E
00:D191   8   8   BPL $00:D197      ; Require prior draw bit 7.
00:D193   8   8   JSL $00D859       ; Try drawing without moving or decrementing lifetime.
00:D197   8   8   LDA $1F26
00:D19A   8   8   BEQ $00:D169      ; State zero returns to the ordinary loop.
00:D19C   8   8   REP #$21
00:D19E  16   8   TDC
00:D19F  16   8   ADC #$0040
00:D1A2  16   8   CMP #$1518
00:D1A5  16   8   BCC $00:D181      ; Otherwise stay in the restricted loop.
00:D1A7  16   8   SEP #$30
00:D1A9   8   8   RTS
```

### 00:D1E3

Restricted body and companion scan.

```asm
; Source    M   X   Instruction       Interpretation
00:D1E3   8   8   REP #$20
00:D1E5  16   8   LDA #$0D18
00:D1E8  16   8   TCD
00:D1E9  16   8   SEP #$30
00:D1EB   8   8   LDA $00
00:D1ED   8   8   BEQ $00:D1FE      ; Skip inactive.
00:D1EF   8   8   BPL $00:D1F6      ; Positive activation skips both controller and child command processing.
00:D1F1   8   8   JSR $D21B         ; Negative activation permits dispatch.
00:D1F4   8   8   BRA $00:D1FE
```

### 00:D1F6

Restricted enemy drawing.

```asm
; Source    M   X   Instruction       Interpretation
00:D1F6   8   8   LDA $0E
00:D1F8   8   8   BPL $00:D1FE      ; Require previous draw bit 7.
00:D1FA   8   8   JSL $00D834       ; Use the larger draw window without running the action.
00:D1FE   8   8   LDA $1F27
00:D201   8   8   BEQ $00:D1D0      ; Return to ordinary scanning on mode zero.
00:D203   8   8   REP #$21
00:D205  16   8   TDC
00:D206  16   8   ADC #$0040
00:D209  16   8   CMP #$10D8
00:D20C  16   8   BCC $00:D1E8      ; Continue restricted scan otherwise.
00:D20E  16   8   SEP #$30
00:D210   8   8   RTS
```

### 00:DAE5

Request the separate child in the enemy pool.

```asm
; Source    M   X   Instruction       Interpretation
00:DAE5   8  16   REP #$30
00:DAE7  16  16   LDX #$0D18        ; Start at $0D18.
00:DAEA  16  16   LDA $0000,X
00:DAED  16  16   BEQ $00:DAFF      ; First zero leading word wins.
00:DAEF  16  16   TXA
00:DAF0  16  16   CLC
00:DAF1  16  16   ADC #$0040
00:DAF4  16  16   TAX
00:DAF5  16  16   CPX #$10D8
00:DAF8  16  16   BCC $00:DAEA      ; Check all 15 slots of stride $40.
00:DAFA  16  16   SEP #$20
00:DAFC   8  16   LDA #$01          ; No free child leaves the body retrying.
00:DAFE   8  16   RTL
```

### 00:DA97

Effect allocation for departure.

```asm
; Source    M   X   Instruction       Interpretation
00:DA97   8  16   REP #$30
00:DA99  16  16   LDX #$1818        ; Start at $1818.
00:DA9C  16  16   LDA $0000,X
00:DA9F  16  16   BEQ $00:DAFF      ; Require a free leading word.
00:DAA1  16  16   TXA
00:DAA2  16  16   CLC
00:DAA3  16  16   ADC #$0020
00:DAA6  16  16   TAX
00:DAA7  16  16   CPX #$1D18
00:DAAA  16  16   BCC $00:DA9C      ; Check $20-byte records up to $1D18 exclusive.
00:DAAC  16  16   SEP #$20
00:DAAE   8  16   LDA #$01          ; No space suppresses the two random draws.
00:DAB0   8  16   RTL
```

### 08:CB5C

Shared terrain entry.

```asm
; Source    M   X   Instruction       Interpretation
08:CB5C   8   8   JSR $CB60         ; Child movement calls this wrapper before interpreting the returned collision byte.
08:CB5F   8   8   RTL
```

## Sources

- `docs/enemies/native/review/X2-CroakerHopper.md`
- `XSharp.Enemies.X2/Enemies/Functional/CroakerHopper.cs`
- `XSharp.Enemies.X2/Enemies/Functional/CroakerHopperCompanion.cs`
- `XSharp.Enemies.X2/Enemies/Functional/CroakerHopperProjectile.cs`
- `XSharp.Enemies.X2/Enemies/Functional/CroakerHopperPose.cs`
- `XSharp.Enemies.X2/X2ActorDispatcher.cs`
- `XSharp.Enemies.X2/X2ActorCulling.cs`
- `XSharp.Enemies.X2/Roster.cs`
- `XSharp.Tests/X2CroakerHopperReviewTests.cs`
- `XSharp.LevelSandbox/Assets/Levels/X2/02.xlevel`
- `docs/levels/native-spatial-triggers.md`
- `XSharp.Gameplay.X2/WeatherSelectionController.cs`
- `XSharp.Gameplay.X2/X2WeatherSelection.cs`
- `XSharp.Enemies.Common/ContentEnemyRegistration.cs`
- `XSharp.Tests/CommonEnemyIntegrationTests.cs`
- `tools/parity/native_notes/x2-actor-20.json`
- `tools/parity/native_notes/x2-pool-f653-19.json`
- `tools/parity/test_x2_croaker_weather.py`
- `tools/parity/native_croaker_weather.py`
- `tools/parity/test_x2_croaker_hop.py`
- `tools/parity/native_croaker_hop.py`
- `tools/parity/test_x2_croaker_toss.py`
- `tools/parity/native_croaker_toss.py`
- `tools/parity/native_notes/x2-boot-scheduler.json`
- `tools/parity/native_notes/x2-weapon-slots.json`
- `tools/parity/test_x2_croaker_volley.py`
- `tools/parity/native_croaker_volley.py`
- `XSharpShared/Engine/Parity/SnesObjectSlotPool.cs`
- `XSharp.Tests/X2CameraEnemyPoolTests.cs`
- `tools/parity/test_x2_croaker_retreat.py`
- `tools/parity/native_croaker_retreat.py`
- `tools/parity/native_notes/x2-shared-03909e.json`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/Entities/SnesObjectPoolController.cs`
- `tools/parity/test_x2_croaker_hit.py`
- `tools/parity/native_croaker_hit.py`
- `tools/parity/native_damage_rows.py`
- `tools/parity/native_notes/x2-buster-storage.json`
- `XSharp/Engine/Entities/Entity.cs`
- `XSharp/Engine/Entities/Weapons/Weapon.cs`
- `XSharp/Engine/Entities/Weapons/X2StoredBuster.cs`
- `XSharpShared/Engine/Players/X2/X2BusterControl.cs`

## Open questions

- Visit 0 initializes the owner. Visit 1 allocates the companion, 2 decides and 3 starts the action. The controlled single hops choose index 8 under seed $0080 with |dx|=64. Their first displacement is on visit 10. CroakerHopper.Hop moves on 4 even though both pose markers appear on 8. The decision becomes ready on 42 in the CPU and 37 in the managed fixture.
- For a double hop the ROM countdown precedes the pose-6 marker. The controller waits for the pose-4 marker before counting down, as asserted by CroakerHopperReviewWaitsForTheMarkerThenFourUpdatesBeforeTheDoubleHop. The first body displacement agrees at 14. Companion motion begins on 13 in the ROM and 9 in XSharp. The second rise begins on 45 and 40 respectively. At (432,948) the first CPU landing on 27 sets Y=948.25 while XSharp is at 946.25. Horizontal displacement at return to decision totals 70.875 versus 78.75 pixels in either direction.
- The CPU test repeats both near-target eastern paths with the original small-pool weather controller active and marker (1416,900) admitted on weather tick 105. The resulting positions, velocities, pose frames, marker bits, actions and child availability agree with the scene-3 controls. A target at X=1415 sends the body off the left edge of the platform to (1313.625,932.5). The CPU child rejoins. The host loses it on 65 and finishes at (1308.375,932.75). The test compares the relevant terrain classes, leaving the precise collision correction and continuous player route open.
- The weighted choice with no child rejects a toss and immediately redraws. In the prepared $0055 fixed-point control the CPU repeats that edge without changing the RNG. XSharp exits the loop if the seed did not change. The $0056 control accepts an action after four draws and clears $003C in low WRAM through the null X index. Actual occurrence of the fixed-point case after a legitimate child loss remains open.
- With the single body box and child box the CPU accepts |dx|<=15 and integer height 0..12. Follow requires |dx|<15 and height<12. Both pass 792 of 858 test pairs into the near window. The CPU accepts 403 returns and XSharp accepts 348. The 55 differences are exactly the two sides and the remaining top edge. The 12-pixel edge occurs in the second scheduled toss below. The horizontal limits are controlled geometry cases.
- The original stage 02 foreground and all twelve markers give a first return on 42 in both directions under the prepared active-scene control. For the scheduled pair, $00:809F..80A4 sets $0D37. A controlled prefix of 21 RNG calls gives $EAF9. Admit the mobile actor at (1416,900) on weather tick 105 with the target 64 pixels to either side. Visits 2 and 91 draw before weather. RNG calls 108 and 198 after the prefix change $1A07 to $4E55 and $469C to $D36F. Both choose action 6. This confirms two tosses without editing the choice, queue or actor state in between. A cold-start path to these inputs remains open.
- Follow copies the entire owner position. The first difference is a half pixel on visit 43. At 130 the CPU child reaches Y=888.125 and returns. The host reaches 887.625 and returns on 131. Even supplying the missing half pixel to the host at 92 leaves the strict comparison at height 12. Moving both children one pixel down before 130 restores simultaneous return at 11. Conversely, clearing +$07 after each native mounted copy from 43 makes all nine fields agree across both 179-visit paths. Preserve the residual byte and the edge together when checking the host.
- A separate Buster request on visit 7 uses ($09DD,$09E0)=(1352,870). At 17 the Buster at (1383,862) kills the airborne child at (1416,869), leaving body HP 12. After cleanup, visit 20 rejects nibbles 5 and 6 without a child and accepts 9 on the third draw. With player Y=800 before firing the shot misses, the child survives and the owner continues waiting. These inputs use the advancing reset-seed prefix. The fixed-point redraw control remains separate.
- Both probes assign signed bytes (-4,-1) when facing right or (+4,0) when facing left. TouchesTerrain uses a zero vertical offset in both directions and masks to six bits. $08:CB60 returns all eight bits. Attached flight lacks the host's direct camera check. Among the attached and released paths, command 4 explicitly checks distance before the terrain sample.
- The owner uses a raw slot link and the child runs independently in the enemy scan. The C# owner steps its linked child through Follow. Host Detach clears hidden, while the release command does not itself clear +$3C. The table contains a randomized fifth action. No owner command 5 was found here.
- The native double-hop exit on a null link sets the combined hitbox flag. The host sets combined from whether a companion exists.
- The CPU comparison starts with the first mobile placement at (432,948), a fixed player target 50 pixels to either side and a camera centered at (432 ± 64,864). Scene 1 follows the initial weather scan. The managed test supplies FireOnly and reserves slot zero. Both runs admit three shots at 87 with an open budget. The CPU vacancy mask changes from $FE to $F0. In the native-slot fixture it remains $FE. CroakerHopper.Shoot checks the global entity limit and bypasses the dispatcher pool. Masks $00, $10 and $42 yield zero, one and two shots in the CPU versus three each in the host. Both issue one $2E command per release.
- The CPU and managed movement agree through expiration with empty fractional bytes and aligned clocks. At 222 the host uses (432,938) for all three shots, losing the first two sets of fractions in both directions. With dispatcher and CPU logic counters offset by one from FrameCounter, all three final sets of 15 draw decisions invert. The comparison measures branch and visibility choices, leaving rendered pixels and a full stage traversal open.
- The stage 02 CPU fixture imports mobile parameter 1 at the original coordinates, with controlled admission times. Tick zero starts the first small-pool weather marker. Execution begins with M8/X8 and DB=$06. $00:CEAB through $00:CF0F schedules the weapon and actor scans. $00:D008 processes $1818 afterward. The actor in $0D18 checks its child in $0D58 before those late writes. Tick zero at (432,948) therefore admits with scene 0 but chooses volley two updates later under 1. No parameter-zero placement occurs in the twelve rows.
- With player (695,854), a prepared edge at $08:98CD on tick 2 admits the shot. Selection/request 0/2 gives ID 1 and 2/0 gives ID 7. $08:DAC9 sees both at (720,846) against actor $20 at (720,848). Buster leaves masked HP 59. Crystal Hunter leaves 63 and queues 4 then 10 after 0 and 2. Both reach applied scene 0 on tick 21. Crystal Hunter also reaches 1 on 138 and 2 on 222. The same body at (656,884) gives volley for entry 220, double hop for 221 and 222, and removal for 223. Buster still yields retreat on 223. A complete traversal with automatic placement and player movement remains open.
- WeatherSelectionController and the game agree on candidates at all tested points. The managed placement does not derive Condition from the applied queue. Seven of ten default three-visit cases differ. Explicitly supplying the entry byte through allocation and refreshing at choice leaves one difference. A suppressed placement survives until the first Allocate update in the host. Sampling again during Allocate also removes a valid tick-222 entrant. Check suppression on activation, permit retries and apply the independent choice rule on each decision. See native_croaker_weather.py for both controlled variants.
- For a switched retreat, start the reset seed $0D37 and the real stage 02 weather marker at tick 0, request Buster at (695,854) on 2 and admit (656,884) on 20. The queue applies scene 0 after the child allocation on 21. Both the CPU and the managed Retreat fixture initialize the counter on 23 and finish on 203. The child checks incoming hits from 22. CheckTouchingEntities stays false through 202 in XSharp.
- With body before child, the managed AdvanceEntityControllers pass steps the orphan immediately on 203. The ROM sends release when freeing the owner on 204. The host marks the child for removal on 213 and the CPU enters cleanup on 214. Commands $23 from owner on 203 and child on 215 appear only in the CPU fixture. The host comparison leaves the switch queue, actual damage and rendering open.
- The 39, 1 and 0 free small-slot controls produce 23, 6 and 0 successful particles. The corresponding extra 46, 12 and 0 calls to $08:CB42 precede the weather draw. No particle reservations or extra draws occur in the managed body path. Region 6 still selects candidate 2 in all cases. With a full pool all RNG words agree from tick 20 through 216. No visual or continuous gameplay parity follows from these tests.
- test_x2_croaker_hit.py stages a stationary right-facing player at owner+(dx,1) on visit 4, runs $08:B711 with +$59=4 and repeats with 2 on 35. Visit 0 is owner setup. FireOnly starts at logic count 0 and switched Retreat at 20. The first full shot has +$30=2 on 4 even when the prior switch shot left descriptor $B5DE. Only on 5 does the slot expose $B688. On 35, moving only the requesting hand over (656,884) yields body X −17..19, Y −33..15 and a second hit at child X −15..15, Y −18..8, one axis at a time and inclusive.
- native_croaker_hit.py exercises automatic touches with the controller scheduler, floor and X2 profiles. In 62966228 the centered setup damages the body on 4 and 35, then the detached child on 36 in both scenes. The CPU damages the body on 5 and 35 and the centered visible companion on 35. Its suppressed counterpart survives with three HP until terrain retirement. The host controls supply the scene and shot requests. A full pad path and concurrent stage traffic are still open.
- A separate 3f93d11e run of this fixture observes the centered X2StoredBuster touching at zero damage on 4. On 5 the reported damage is 8 and CanHit is true, yet body HP stays 12. Entity.OnFrame handles touch before OnThink. Weapon.OnStartTouch calls Hit, which requires positive damage. Check persistence before retrying a touch. Suppressing body touches through 4 still misses, through 5 allows a hit on 6. In a 65-position muzzle sweep the CPU damages 45 offsets by 5, the historical controller 43 by 4 and this later controller 18 by 6. Counts refer to the controlled frame horizon.
