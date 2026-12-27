# X1 — Thunder Slimer admission, held background, motion and slime burst conditions

X1 USA 1.0 SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. The only default type 3 ID $03 record is stage 06 index 41 at $85:9613, subtype 0, flags 4, (3126,929). The package binds Thunder Slimer. One of six actions runs before a slime sample every 64 clock ticks before weapon checks. A zero two-bit draw bypasses the damage threshold. A nonzero outstanding count blocks all variants. Stage 06 marker 41 at file $029613 follows the held vertical transition from event 40. A 300-visit replay follows the actor through its first pursuit. The actor publishes its slot after the action. The scheduler reads it after moving the camera and updates BG2 on the same visit. See test_x1_slimer_anchor and native_slimer_anchor for the controlled approach, post-movement sample and paired .NET comparison.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Thunder Slimer direct page | +$01 | 1 | Even byte offset into the main table. Entry 0 initializes, 2 runs actions and 4 runs defeat. | `84:AE3D`, `84:AE86`, `84:AF30` |
| Thunder Slimer direct page | +$02 | 1 | Separate even offset for entrance, action or defeat. The action order is admission, drop, rise, center and pursue, flatten and stretch, rebound. | `84:AE48`, `84:AE55`, `84:AE88`, `84:AF12`, `84:B772`, `84:B301`, `84:B314`, `84:B330`, `84:B363`, `84:B37A` |
| Thunder Slimer direct page | +$03 | 1 | Action offset or latch, reset on action changes. | `84:B774`, `84:B1EA`, `84:B07F`, `84:AFF3`, `84:B265`, `84:B28D`, `84:AF65` |
| Thunder Slimer direct page | +$04 | 3 | Fraction followed by integer X. The rebound generator borrows all three bytes but restores only the integer part. | `84:AEDF`, `84:B6AC`, `84:B6CA`, `84:B6D3`, `84:B6E4`, `84:B78C` |
| Thunder Slimer direct page | +$08 | 2 | Integer Y, following fraction +$07. Used for the rebound line and as the origin of projectile placement. | `84:AEE4`, `84:B5F4`, `84:B67F`, `84:B779` |
| Thunder Slimer direct page | +$10 | 1 | Auxiliary-state byte offset 0, 2 or 4 in a three-word table. | `84:AEAB`, `84:B273`, `84:B004`, `84:B43C`, `84:B449`, `84:B46D` |
| Thunder Slimer direct page | +$12 | 2 | Horizontal reference added to room left 3072 before the displacement lookup. | `84:AEE9`, `84:B781` |
| Thunder Slimer direct page | +$16 | 1 | Phase-dependent map selector, combat timer or rebound acceleration index. | `84:AE5F`, `84:AE6D`, `84:B22E`, `84:B0B7`, `84:B0D7`, `84:B16B`, `84:AF89`, `84:B69D` |
| Thunder Slimer direct page | +$17 | 1 | Eight-update map timer reused as an auxiliary sequence index. | `84:AE5B`, `84:AE65`, `84:B232`, `84:B23B`, `84:B44B`, `84:B464` |
| Thunder Slimer direct page | +$18 | 1 | Reused for charge pursuit quota, rebound time and defeat intervals. Defeat also initializes its high byte. | `84:B10D`, `84:B197`, `84:AFA0`, `84:AFBE`, `84:B324`, `84:B348`, `84:B367`, `84:B37E` |
| Thunder Slimer direct page | +$1A | 2 | Signed horizontal motion in units of 1/256 pixel per update. Reused by the rebound integrator. | `84:B0A7`, `84:B149`, `84:B2CA`, `84:B5CB`, `84:B69B`, `84:B6DC` |
| Thunder Slimer direct page | +$1C | 2 | Upward velocity in units of 1/256 pixel per update, or a temporary rebound increment. | `84:B267`, `84:B269`, `84:B2BB`, `84:B2E1`, `84:B2F3`, `84:B01F`, `84:B6A7`, `84:AF98`, `84:AF9C` |
| Thunder Slimer direct page | +$1E | 2 | Motion parameters initialized to 32, cleared during airborne flattening and restored at stretch entry. | `84:AEF8`, `84:B016`, `84:B041` |
| Thunder Slimer direct page | +$26 | 1 | Contact damage initialized to five. | `84:AEA1` |
| Thunder Slimer direct page | +$27 | 1 | Low seven bits are current HP. Starts at 48 or 96. Defeat writes $FF then clears this field. | `84:AE8C`, `84:AE95`, `84:B89B`, `84:B638`, `84:B318`, `84:B38D` |
| Thunder Slimer direct page | +$28 | 1 | Damage row 10 initially, 5 following a hit and 3 when protection ends. | `84:AE9D`, `84:AF3B`, `84:AF47` |
| Thunder Slimer direct page | +$2B | 1 | Terrain contact flags. Bit 2 means floor and bit 3 means ceiling in these branches. | `84:B26B`, `84:B2ED`, `84:B00A`, `84:B057` |
| Thunder Slimer direct page | +$30 | 1 | Hit-inhibition field, set during entry, cleared after the room seal and incremented in defeat. | `84:AE57`, `84:B24B`, `84:B31A` |
| Thunder Slimer direct page | +$31 | 2 | Address of the linked small-slot actor assigned ID $32. The selector helper uses this address directly. | `84:B427`, `84:B5D9` |
| Thunder Slimer direct page | +$33 | 1 | Bit 6 toggles per action update. Bit 7 suppresses terrain checks during flattening. | `84:AEA9`, `84:AF24`, `84:AF49`, `84:B008`, `84:B047` |
| Thunder Slimer direct page | +$35 | 1 | Flatten and stretch counter loaded with 24 and 114. The first load is decremented immediately. | `84:B027`, `84:B02E`, `84:B04B`, `84:B053` |
| Thunder Slimer direct page | +$36 | 1 | Previous HP sample, set before the optional HP doubling and refreshed on each clock multiple of 64. | `84:AE8E`, `84:B63F`, `84:B654` |
| Thunder Slimer direct page | +$37 | 1 | Outstanding slime count. Nonzero inhibits a burst. Each successful $19 allocation increments it. | `84:AEAD`, `84:B649`, `84:B665` |
| Thunder Slimer direct page | +$38 | 1 | Hurt counter initialized to eight and decremented to seven on the same positive hit path. | `84:AEA7`, `84:AF37`, `84:AF3D`, `84:AF41` |
| Linked child slot at X | +$0C | 2 | Parent direct-page address copied into the auxiliary actor and each slime projectile. | `84:B436`, `84:B689` |
| Projectile slot at X | +$0B | 1 | Slime variant, descending 3 through 0. Allocation can stop early. | `84:B66D` |
| Auxiliary slot at X | +$10 | 1 | Requested selector. A new request also clears the auxiliary substate at +$02. | `84:B5DB`, `84:B5DE` |
| Low WRAM | $0B9C | 1 | Shared clock. Low six bits gate slime checks, low three gate powered sparks and bit 0 controls the first defeat interval. | `84:B629`, `84:B11D`, `84:B34C` |
| Low WRAM | $0BAD | 2 | Integer player X. Used for room admission, aim and the pursuit comparison. | `84:B1F7`, `84:B294`, `84:B13F`, `84:B157`, `84:B5A4` |
| Low WRAM | $0C2B | 1 | Bit 7 selects the narrowest periodic bolt mask, 3. | `84:B179` |
| Low WRAM | $1F90 | 1 | Bit 6 suppresses recovery toggles and spark requests on the outage route. | `84:B110` |
| Low WRAM | $1F9E | 1 | Bit 7 doubles the initialized HP without doubling the initial sample. Activation of this option is not established. | `84:AE90` |
| Low WRAM | $1E56 | 8 | Four source words copied on initialization. First word is compared to camera X. | `84:AEC0`, `84:AEC7`, `84:AECE`, `84:AED5`, `84:B223` |
| Low WRAM | $1E5E | 4 | Minimum and maximum camera left, both set to 3072 and restored on defeat. | `84:B202`, `84:B205`, `84:B3D7`, `84:B3DE` |
| Low WRAM | $1E68 | 2 | One vertical camera bound written as 768. | `84:B20B`, `84:B3E5` |
| Low WRAM | $1E6E | 2 | Paired vertical camera bound written as 768. | `84:B20E`, `84:B3EC` |
| WRAM bank $7F | $D384 | 8 | Saved words from $1E56 through $1E5C, restored to the four camera bounds. | `84:AEC3`, `84:AECA`, `84:AED1`, `84:AED8`, `84:B3D3`, `84:B3DA`, `84:B3E1`, `84:B3E8` |
| WRAM bank $7F | $D1C2 | 450 | 225 signed horizontal displacement words. Smoothing uses index 32 as its target. The body reads index integer Y minus 768. | `84:B6B9`, `84:B74E`, `84:B758`, `84:B767`, `84:B788` |
| Data bank $86 | $C537 | 16 | Four rows of signed X and Y words. Variant order 0 through 3 gives offsets (-20,-20), (-29,-23), (29,-23), (20,-20) pixels. | `84:B679`, `84:B682` |
| Data bank $86 | $C547 | 10 | Five signed word increments indexed by a doubled selector 0 through 4. | `84:B6A2`, `84:B6A4` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F8F9` | `D6 F9` | `80` | `80:F9D6` | `80:D55A` | Program-bank directory word for ID $03 at $80:F8F3 plus six. |
| `84:AE42` | `48 AE` | `84` | `84:AE48` | `84:AE3F` | Offset 0 in the 3-word table at $84:AE42. |
| `84:AE44` | `12 AF` | `84` | `84:AF12` | `84:AE3F` | Offset 2 in the 3-word table at $84:AE42. |
| `84:AE46` | `01 B3` | `84` | `84:B301` | `84:AE3F` | Offset 4 in the 3-word table at $84:AE42. |
| `84:AE4D` | `53 AE` | `84` | `84:AE53` | `84:AE4A` | Offset 0 in the 3-word table at $84:AE4D. |
| `84:AE4F` | `65 AE` | `84` | `84:AE65` | `84:AE4A` | Offset 2 in the 3-word table at $84:AE4D. |
| `84:AE51` | `84 AE` | `84` | `84:AE84` | `84:AE4A` | Offset 4 in the 3-word table at $84:AE4D. |
| `84:AF55` | `EA B1` | `84` | `84:B1EA` | `84:AF14` | Offset 0 in the 6-word table at $84:AF55. |
| `84:AF57` | `61 B2` | `84` | `84:B261` | `84:AF14` | Offset 2 in the 6-word table at $84:AF55. |
| `84:AF59` | `89 B2` | `84` | `84:B289` | `84:AF14` | Offset 4 in the 6-word table at $84:AF55. |
| `84:AF5B` | `7F B0` | `84` | `84:B07F` | `84:AF14` | Offset 6 in the 6-word table at $84:AF55. |
| `84:AF5D` | `F3 AF` | `84` | `84:AFF3` | `84:AF14` | Offset 8 in the 6-word table at $84:AF55. |
| `84:AF5F` | `61 AF` | `84` | `84:AF61` | `84:AF14` | Offset 10 in the 6-word table at $84:AF55. |
| `84:B1EF` | `F5 B1` | `84` | `84:B1F5` | `84:B1EC` | Offset 0 in the 3-word table at $84:B1EF. |
| `84:B1F1` | `1E B2` | `84` | `84:B21E` | `84:B1EC` | Offset 2 in the 3-word table at $84:B1EF. |
| `84:B1F3` | `3B B2` | `84` | `84:B23B` | `84:B1EC` | Offset 4 in the 3-word table at $84:B1EF. |
| `84:B084` | `94 B0` | `84` | `84:B094` | `84:B081` | Offset 0 in the 8-word table at $84:B084. |
| `84:B086` | `AB B0` | `84` | `84:B0AB` | `84:B081` | Offset 2 in the 8-word table at $84:B084. |
| `84:B088` | `C3 B0` | `84` | `84:B0C3` | `84:B081` | Offset 4 in the 8-word table at $84:B084. |
| `84:B08A` | `DA B0` | `84` | `84:B0DA` | `84:B081` | Offset 6 in the 8-word table at $84:B084. |
| `84:B08C` | `28 B1` | `84` | `84:B128` | `84:B081` | Offset 8 in the 8-word table at $84:B084. |
| `84:B08E` | `36 B1` | `84` | `84:B136` | `84:B081` | Offset 10 in the 8-word table at $84:B084. |
| `84:B090` | `93 B1` | `84` | `84:B193` | `84:B081` | Offset 12 in the 8-word table at $84:B084. |
| `84:B092` | `B4 B1` | `84` | `84:B1B4` | `84:B081` | Offset 14 in the 8-word table at $84:B084. |
| `84:AFF8` | `FE AF` | `84` | `84:AFFE` | `84:AFF5` | Offset 0 in the 3-word table at $84:AFF8. |
| `84:AFFA` | `2E B0` | `84` | `84:B02E` | `84:AFF5` | Offset 2 in the 3-word table at $84:AFF8. |
| `84:AFFC` | `53 B0` | `84` | `84:B053` | `84:AFF5` | Offset 4 in the 3-word table at $84:AFF8. |
| `84:B306` | `12 B3` | `84` | `84:B312` | `84:B303` | Offset 0 in the 6-word table at $84:B306. |
| `84:B308` | `26 B3` | `84` | `84:B326` | `84:B303` | Offset 2 in the 6-word table at $84:B306. |
| `84:B30A` | `4C B3` | `84` | `84:B34C` | `84:B303` | Offset 4 in the 6-word table at $84:B306. |
| `84:B30C` | `6B B3` | `84` | `84:B36B` | `84:B303` | Offset 6 in the 6-word table at $84:B306. |
| `84:B30E` | `80 B3` | `84` | `84:B380` | `84:B303` | Offset 8 in the 6-word table at $84:B306. |
| `84:B310` | `88 B3` | `84` | `84:B388` | `84:B303` | Offset 10 in the 6-word table at $84:B306. |
| `84:B441` | `3B B4` | `84` | `84:B43B` | `84:B43E` | Offset 0 in the 3-word table at $84:B441. |
| `84:B443` | `47 B4` | `84` | `84:B447` | `84:B43E` | Offset 2 in the 3-word table at $84:B441. |
| `84:B445` | `5C B4` | `84` | `84:B45C` | `84:B43E` | Offset 4 in the 3-word table at $84:B441. |
| `80:F9D7` | `3D AE 84` | encoded | `84:AE3D` | `80:F9D6` | Call the bank-$84 root using the current enemy direct page. |
| `84:AE62` | `00 80 84` | encoded | `84:8000` | `84:AE61` | Tail-call the map service with that index. |
| `84:AE7C` | `CD 88 80` | encoded | `80:88CD` | `84:AE7B` | Tail-call the shared notification service. |
| `84:AE80` | `00 80 84` | encoded | `84:8000` | `84:AE7F` | Run the selected program. The early timer branch joins the RTL directly. |
| `84:AF0B` | `14 B4` | `84` | `84:B414` | `84:AF0A` | Attempt an auxiliary slot allocation. |
| `84:AF10` | `D7 B5` | `84` | `84:B5D7` | `84:AF0F` | Send selector 0 through the saved link and fall through to the combat dispatcher. |
| `84:AF18` | `29 B6` | `84` | `84:B629` | `84:AF17` | Sample for slime before processing a weapon hit on this update. |
| `84:AF1B` | `F3 B3` | `84` | `84:B3F3` | `84:AF1A` | Update scene tracking when eligible. |
| `84:AF1E` | `3C B4` | `84` | `84:B43C` | `84:AF1D` | Run the auxiliary state selected by +$10. |
| `84:AF27` | `43 9B 84` | encoded | `84:9B43` | `84:AF26` | Invoke the shared weapon collision pass. |
| `84:AF4E` | `BE 91 84` | encoded | `84:91BE` | `84:AF4D` | Resolve terrain for the other active phases. |
| `84:AF52` | `03 9B 84` | encoded | `84:9B03` | `84:AF51` | Tail-call the shared player contact pass. |
| `84:B218` | `E6 9F 84` | encoded | `84:9FE6` | `84:B217` | Request the player hold once. |
| `84:B237` | `00 80 84` | encoded | `84:8000` | `84:B236` | Issue program 0 on the alignment update. |
| `84:B250` | `CD 88 80` | encoded | `80:88CD` | `84:B24F` | Invoke the transition notification. |
| `84:B254` | `FE 9F 84` | encoded | `84:9FFE` | `84:B253` | Release the player hold. |
| `84:B25A` | `72 B7` | `84` | `84:B772` | `84:B259` | Select action 6 and clear its local substate. |
| `84:B25D` | `00 80 84` | encoded | `84:8000` | `84:B25C` | Pass the current program to the map service. |
| `84:B278` | `D0 B5` | `84` | `84:B5D0` | `84:B277` | Draw one low nibble. |
| `84:B282` | `72 B7` | `84` | `84:B772` | `84:B281` | Write the action without executing it on this update. |
| `84:B285` | `74 81 82` | encoded | `82:8174` | `84:B284` | Integrate acceleration and position. |
| `84:B2CF` | `D0 B5` | `84` | `84:B5D0` | `84:B2CE` | Draw one nibble with 16-bit indices. |
| `84:B2DA` | `9B B8` | `84` | `84:B89B` | `84:B2D9` | Compare the low seven HP bits with 24. |
| `84:B2E4` | `9F B5` | `84` | `84:B59F` | `84:B2E3` | Aim horizontally when the draw succeeded. |
| `84:B2EB` | `D7 B5` | `84` | `84:B5D7` | `84:B2EA` | Request selector zero. |
| `84:B2FA` | `72 B7` | `84` | `84:B772` | `84:B2F9` | Select action 2 for the next update. |
| `84:B2FD` | `74 81 82` | encoded | `82:8174` | `84:B2FC` | Apply the common acceleration and motion pass. |
| `84:B0BC` | `D7 B5` | `84` | `84:B5D7` | `84:B0BB` | Send selector 1 to the linked slot. |
| `84:B0BF` | `3E 82 82` | encoded | `82:823E` | `84:B0BE` | Apply only the X component. |
| `84:B0CE` | `3C A3 84` | encoded | `84:A33C` | `84:B0CD` | Call the shared effect service with A=$10, X=1 and Y=4. |
| `84:B0E9` | `D7 B5` | `84` | `84:B5D7` | `84:B0E8` | Request selector 3. |
| `84:B106` | `D0 B5` | `84` | `84:B5D0` | `84:B105` | Draw a low nibble. |
| `84:B125` | `04 B6` | `84` | `84:B604` | `84:B124` | Tail-call the small-slot request. |
| `84:B133` | `D7 B5` | `84` | `84:B5D7` | `84:B132` | Request selector 0. |
| `84:B137` | `3E 82 82` | encoded | `82:823E` | `84:B136` | Integrate horizontal motion first. |
| `84:B150` | `D8 B1` | `84` | `84:B1D8` | `84:B14F` | On a sign change skip the bolt tests and choose a new action. |
| `84:B170` | `9B B8` | `84` | `84:B89B` | `84:B16F` | Test HP against 24. |
| `84:B1A9` | `E4 B5` | `84` | `84:B5E4` | `84:B1A8` | Try one projectile allocation. |
| `84:B1BF` | `E4 B5` | `84` | `84:B5E4` | `84:B1BE` | Try the same projectile helper. |
| `84:B1DB` | `D0 B5` | `84` | `84:B5D0` | `84:B1DA` | Draw a nibble with action 8 as the default. |
| `84:B1E2` | `9F B5` | `84` | `84:B59F` | `84:B1E1` | Lower values compute a horizontal correction and choose action 2. |
| `84:B1E8` | `72 B7` | `84` | `84:B772` | `84:B1E7` | Commit the action and reset its substate. |
| `84:B02C` | `D7 B5` | `84` | `84:B5D7` | `84:B02B` | Request selector 4 and fall into the first decrement. |
| `84:B04F` | `B2 81 82` | encoded | `82:81B2` | `84:B04E` | Call the vertical motion helper on nonterminal ticks. |
| `84:B060` | `D0 B5` | `84` | `84:B5D0` | `84:B05F` | Draw a nibble. |
| `84:B06A` | `72 B7` | `84` | `84:B772` | `84:B069` | Enter the chosen action. |
| `84:B06F` | `D0 B5` | `84` | `84:B5D0` | `84:B06E` | Draw a nibble. |
| `84:B076` | `9F B5` | `84` | `84:B59F` | `84:B075` | Otherwise aim horizontally and choose a drop. |
| `84:B07C` | `72 B7` | `84` | `84:B772` | `84:B07B` | Reset the local substate for the next action. |
| `84:AF6A` | `86 90 84` | encoded | `84:9086` | `84:AF69` | Draw once for the shape selection. |
| `84:AF8E` | `95 B6` | `84` | `84:B695` | `84:AF8D` | Build the displacement buffer. |
| `84:AFA5` | `A2 88 80` | encoded | `80:88A2` | `84:AFA4` | Call the shared notification service. |
| `84:AFAF` | `4C B7` | `84` | `84:B74C` | `84:AFAE` | Move each line toward the reference line. |
| `84:AFB8` | `5D 82 82` | encoded | `82:825D` | `84:AFB7` | Move upward using the Y integrator. |
| `84:AFBC` | `77 B7` | `84` | `84:B777` | `84:AFBB` | Use integer Y to select a horizontal correction. |
| `84:AFCB` | `D0 B5` | `84` | `84:B5D0` | `84:AFCA` | Draw a nibble for the next action. |
| `84:AFD8` | `9F B5` | `84` | `84:B59F` | `84:AFD7` | Higher values aim and choose a drop. |
| `84:AFDE` | `72 B7` | `84` | `84:B772` | `84:AFDD` | Commit the chosen action. |
| `84:B415` | `D3 82 82` | encoded | `82:82D3` | `84:B414` | Search the 31 small slots at $1928 in steps of $20. The helper returns M8/X16. |
| `84:B459` | `A2 88 80` | encoded | `80:88A2` | `84:B458` | Call the shared notification service. |
| `84:B474` | `79 B4` | `84` | `84:B479` | `84:B473` | Call the auxiliary preparation routine. |
| `84:B477` | `14 B5` | `84` | `84:B514` | `84:B476` | Tail-call the subsequent update. |
| `84:B5D1` | `86 90 84` | encoded | `84:9086` | `84:B5D0` | The random helper preserves status. Some callers use X16, but no instruction here depends on the index width. |
| `84:B5E5` | `58 83 82` | encoded | `82:8358` | `84:B5E4` | Search eight 64-byte slots from $1428. Return with byte A, wide X and Z set for success. |
| `84:B605` | `D3 82 82` | encoded | `82:82D3` | `84:B604` | Search the small-slot pool and return M8/X16. |
| `84:B631` | `86 90 84` | encoded | `84:9086` | `84:B630` | Consume a draw on every sample before checking live slime. |
| `84:B64E` | `57 B6` | `84` | `84:B657` | `84:B64D` | Try a burst when none remain. |
| `84:B65D` | `58 83 82` | encoded | `82:8358` | `84:B65C` | Search for an available projectile slot while retaining the variant in Y. |
| `84:B31F` | `A2 88 80` | encoded | `80:88A2` | `84:B31E` | Invoke the transition notification. |
| `84:B32B` | `91 B7` | `84` | `84:B791` | `84:B32A` | A nonzero delay would call the common defeat effect. |
| `84:B35B` | `2B B8` | `84` | `84:B82B` | `84:B35A` | Run the intermediate effect calculation. |
| `84:B35E` | `91 B7` | `84` | `84:B791` | `84:B35D` | Invoke the shared defeat effect. |
| `84:B372` | `7F B8` | `84` | `84:B87F` | `84:B371` | Run the contraction helper. |
| `84:B375` | `91 B7` | `84` | `84:B791` | `84:B374` | Run the shared defeat effect. |
| `84:B385` | `91 B7` | `84` | `84:B791` | `84:B384` | Continue the defeat effect until expiry. |
| `84:B39E` | `00 80 84` | encoded | `84:8000` | `84:B39D` | Apply exit map program 3. |
| `84:B3A4` | `7F A3 84` | encoded | `84:A37F` | `84:B3A3` | Request the shared destruction service. |
| `84:B3BC` | `62 A4 84` | encoded | `84:A462` | `84:B3BB` | Request the effect at Y 912. |
| `84:B3D0` | `62 A4 84` | encoded | `84:A462` | `84:B3CF` | Repeat at Y 944. |
| `84:B3F0` | `98 83 82` | encoded | `82:8398` | `84:B3EF` | Tail-call the slot retirement helper. |
| `84:B3C6` | `62 A4 84` | encoded | `84:A462` | `84:B3C5` | Second exit effect request at Y 928. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D550

X1 enemy directory

```asm
; Source    M   X   Instruction       Interpretation
80:D550   8   8   SEP #$20          ; Narrow A. The route through $80:D52B has already set M8/X8 at $80:D523.
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear bit 7 at slot +$0E.
80:D556   8   8   LDA $0A           ; Read ID $03.
80:D558   8   8   ASL A             ; Scale the ID by two to index a word.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Directory word $80:F8F9 selects $80:F9D6 in the program bank.
```

### 80:F9D6

Stage 06 bridge

```asm
; Source    M   X   Instruction       Interpretation
80:F9D6   8   8   JSL $84AE3D       ; Call the bank-$84 root using the current enemy direct page.
80:F9DA   8   8   RTS               ; Return to the caller. RTS is independent of handler return widths.
```

### 84:AE3D

Primary mode

```asm
; Source    M   X   Instruction       Interpretation
84:AE3D   8   8   LDX $01           ; Offsets 0, 2 and 4 select entry, combat and defeat.
84:AE3F   8   8   JMP ($AE42,X)     ; Resolve a program-bank word without local bounds checks.
```

### 84:AE48

Entrance dispatch

```asm
; Source    M   X   Instruction       Interpretation
84:AE48   8   8   LDX $02           ; Read the entrance substate.
84:AE4A   8   8   JMP ($AE4D,X)     ; Jump through three words at $84:AE4D.
```

### 84:AE53

Outer seal

```asm
; Source    M   X   Instruction       Interpretation
84:AE53   8   8   LDA #$02
84:AE55   8   8   STA $02           ; Select countdown substate 2.
84:AE57   8   8   STA $30           ; Store 2 in the hit-inhibition field.
84:AE59   8   8   LDA #$08
84:AE5B   8   8   STA $17           ; Start an eight-update interval.
84:AE5D   8   8   LDA #$04
84:AE5F   8   8   STA $16           ; Select map program 4. At D=$0E68 and DBR=$86 programs 4, 5 and 6 run on visits 1, 9 and 17 after admission.
84:AE61   8   8   JML $848000       ; Tail-call the map service with that index.
```

### 84:AE65

Eight-update interval

```asm
; Source    M   X   Instruction       Interpretation
84:AE65   8   8   DEC $17
84:AE67   8   8   BNE $84:AE83      ; Return until the countdown expires.
84:AE69   8   8   LDA #$08
84:AE6B   8   8   STA $17           ; Reload eight.
84:AE6D   8   8   INC $16           ; Advance the program index.
84:AE6F   8   8   LDA $16
84:AE71   8   8   CMP #$07
84:AE73   8   8   BCC $84:AE7F      ; Values 5 and 6 issue map requests. Value 7 finishes the sequence.
84:AE75   8   8   LDA #$04
84:AE77   8   8   STA $02           ; Set substate 4 for the next update. On visit 25 the center is still (3126,929).
84:AE79   8   8   LDA #$20
84:AE7B   8   8   JML $8088CD       ; Tail-call the shared notification service.
```

### 84:AE7F

Approach maps

```asm
; Source    M   X   Instruction       Interpretation
84:AE7F   8   8   JSL $848000       ; Run the selected program. The early timer branch joins the RTL directly.
84:AE83   8   8   RTL
```

### 84:AE84

Body initialization and bounds

```asm
; Source    M   X   Instruction       Interpretation
84:AE84   8   8   LDA #$02
84:AE86   8   8   STA $01           ; Select combat mode.
84:AE88   8   8   STZ $02           ; Reset its action to zero.
84:AE8A   8   8   LDA #$30
84:AE8C   8   8   STA $27           ; Initialize HP to 48.
84:AE8E   8   8   STA $36           ; Save an initial sample of 48 before the optional doubling.
84:AE90   8   8   LDA $1F9E
84:AE93   8   8   BPL $84:AE97      ; If bit 7 of $1F9E is clear keep 48 HP.
84:AE95   8   8   ASL $27           ; Otherwise double only live HP to 96.
84:AE97   8   8   LDA #$01
84:AE99   8   8   STA $0E           ; Mark the slot for contact processing.
84:AE9B   8   8   LDA #$0A
84:AE9D   8   8   STA $28           ; Set initial damage row 10.
84:AE9F   8   8   LDA #$05
84:AEA1   8   8   STA $26           ; Set +$26 to 5 on visit 26. +$30 still holds 2. The inhibition byte does not prevent the subsequent player contact pass.
84:AEA3   8   8   STZ $11
84:AEA5   8   8   STZ $2F
84:AEA7   8   8   STZ $38           ; Clear hit countdown.
84:AEA9   8   8   STZ $33           ; Clear local control flags.
84:AEAB   8   8   STZ $10           ; Reset auxiliary state.
84:AEAD   8   8   STZ $37           ; Initialize the outstanding slime count to zero.
84:AEAF   8   8   LDA #$10
84:AEB1   8   8   STA $00C1         ; Initialize a display control byte.
84:AEB4   8   8   LDA #$02
84:AEB6   8   8   STA $00C9
84:AEB9   8   8   LDA #$42
84:AEBB   8   8   STA $00CA         ; Set the baseline byte subsequently toggled by bit 6.
84:AEBE   8   8   REP #$30          ; Use word loads and wide indices.
84:AEC0  16  16   LDA $1E56
84:AEC3  16  16   STA $7FD384       ; Save $1E56 in extended WRAM.
84:AEC7  16  16   LDA $1E58
84:AECA  16  16   STA $7FD386       ; Save $1E58.
84:AECE  16  16   LDA $1E5A
84:AED1  16  16   STA $7FD388       ; Save $1E5A.
84:AED5  16  16   LDA $1E5C
84:AED8  16  16   STA $7FD38A       ; Save $1E5C. Defeat restores these four saved values into a different set of registers.
84:AEDC  16  16   LDA #$0C80
84:AEDF  16  16   STA $05           ; Replace integer X with 3200 without changing the fraction.
84:AEE1  16  16   LDA #$0340
84:AEE4  16  16   STA $08           ; Replace integer Y with 832.
84:AEE6  16  16   LDA #$0048
84:AEE9  16  16   STA $12           ; Initialize the horizontal reference word to 72.
84:AEEB  16  16   LDA #$0458
84:AEEE  16  16   STA $14           ; Set +$14 to 1112. The two references form a BG2 pivot, distinct from the initial body center.
84:AEF0  16  16   LDA #$C4CB
84:AEF3  16  16   STA $20           ; M16/X16. Write $C4CB to +$20 (file offset $022EF3 for this store). The terrain pass reads +5..9 in bank $86. Player contact reads +2,+3 and +0,+1, then the overlapping word +1,+2 if X overlaps.
84:AEF5  16  16   LDA #$0020
84:AEF8  16  16   STA $1E           ; Set the motion parameter to 32.
84:AEFA  16  16   PHB
84:AEFB  16  16   LDX #$C4D5
84:AEFE  16  16   LDY #$0AA1
84:AF01  16  16   LDA #$0006
84:AF04  16  16   MVN $86,$00       ; Move seven bytes from $86:C4D5 to $00:0AA1. X and Y are wide, A counts down from 6. See x1-shared-84b479 for the descriptor and line effects.
84:AF07  16  16   PLB               ; Restore the incoming data bank.
84:AF08  16  16   SEP #$30
84:AF0A   8   8   JSR $B414         ; Attempt an auxiliary slot allocation.
84:AF0D   8   8   LDA #$00
84:AF0F   8   8   JSR $B5D7         ; Send selector 0 through the saved link and fall through to the combat dispatcher.
```

### 84:AF12

Action before damage

```asm
; Source    M   X   Instruction       Interpretation
84:AF12   8   8   LDX $02           ; Load a combat offset in 0, 2, 4, 6, 8 or 10.
84:AF14   8   8   JSR ($AF55,X)     ; Call the selected action. All paths rejoin at the sampling service.
84:AF17   8   8   JSR $B629         ; Sample for slime before processing a weapon hit on this update.
84:AF1A   8   8   JSR $B3F3         ; After the action and sample, update scene tracking. On visit 288 the new body X is 3201 before the slot is published.
84:AF1D   8   8   JSR $B43C         ; Run the auxiliary state selected by +$10.
84:AF20   8   8   LDA $33
84:AF22   8   8   EOR #$40
84:AF24   8   8   STA $33           ; Toggle bit 6 in the control byte without changing bit 7.
84:AF26   8   8   JSL $849B43       ; Invoke the shared weapon collision pass.
84:AF2A   8   8   BEQ $84:AF3D      ; A zero result skips setting a new hurt interval.
84:AF2C   8   8   BPL $84:AF35      ; A positive result takes the nonlethal path.
84:AF2E   8   8   LDA #$04
84:AF30   8   8   STA $01           ; A negative result selects defeat mode 4.
84:AF32   8   8   STZ $02           ; Reset the defeat substate and return before terrain and player contact.
84:AF34   8   8   RTL
```

### 84:AF35

Hit timer and terrain

```asm
; Source    M   X   Instruction       Interpretation
84:AF35   8   8   LDA #$08
84:AF37   8   8   STA $38           ; Load eight for a positive hit result.
84:AF39   8   8   LDA #$05
84:AF3B   8   8   STA $28           ; Use protection row 5.
84:AF3D   8   8   LDA $38
84:AF3F   8   8   BEQ $84:AF49      ; Skip the countdown when already zero.
84:AF41   8   8   DEC $38           ; This also decrements a newly written eight to seven on the hit update.
84:AF43   8   8   BNE $84:AF49      ; Remain protected while the counter is nonzero.
84:AF45   8   8   LDA #$03
84:AF47   8   8   STA $28           ; Restore damage row 3 on expiry.
84:AF49   8   8   LDA $33
84:AF4B   8   8   BMI $84:AF51      ; Bit 7 suppresses terrain checks during flattening.
84:AF4D   8   8   JSL $8491BE       ; Resolve terrain for the other active phases.
84:AF51   8   8   JML $849B03       ; Tail-call the player contact pass. In the Right trace $84:9CCE runs on visits 209..255, with player X from 3166 through 3233 and Y 943. Vertical separation prevents damage. A separate center-overlap fork from visit 25 reaches $84:9D07 on the first descriptor store.
```

### 84:B1EA

Room admission

```asm
; Source    M   X   Instruction       Interpretation
84:B1EA   8   8   LDX $03           ; Read the room substate.
84:B1EC   8   8   JMP ($B1EF,X)     ; Jump through three words beginning at $84:B1EF.
```

### 84:B1F5

Crossing at 3104

```asm
; Source    M   X   Instruction       Interpretation
84:B1F5   8   8   REP #$20
84:B1F7  16   8   LDA $0BAD
84:B1FA  16   8   CMP #$0C20
84:B1FD  16   8   BCC $84:B21B      ; Stay in the waiting state below unsigned X 3104. Equality qualifies.
84:B1FF  16   8   LDA #$0C00
84:B202  16   8   STA $1E5E         ; Set target $1E5E to 3072. The live minimum $1E56 advances toward it. At visit 91 camera X is 2976 after follow and the live minimum is 2978.
84:B205  16   8   STA $1E60         ; Set the matching maximum.
84:B208  16   8   LDA #$0300
84:B20B  16   8   STA $1E68         ; Set the first vertical bound to 768.
84:B20E  16   8   STA $1E6E         ; Set the paired bound.
84:B211  16   8   SEP #$20
84:B213   8   8   LDA #$02
84:B215   8   8   STA $03           ; Advance to alignment state 2.
84:B217   8   8   JSL $849FE6       ; Request the player hold once. Player X reaches 3104 on visit 91, also retiring the transition marker.
84:B21B   8   8   SEP #$20          ; Normalize A for both the threshold miss and hold paths.
84:B21D   8   8   RTS
```

### 84:B21E

Camera alignment

```asm
; Source    M   X   Instruction       Interpretation
84:B21E   8   8   REP #$20
84:B220  16   8   LDA $1E4D
84:B223  16   8   CMP $1E56         ; Compare camera left with $1E56. The camera reaches 3072 after the actor on visit 139, so equality here starts the seal on 140.
84:B226  16   8   SEP #$20
84:B228   8   8   BNE $84:B21D      ; Return on mismatch without comparing Y.
84:B22A   8   8   LDA #$04
84:B22C   8   8   STA $03           ; Set substate 4.
84:B22E   8   8   STZ $16           ; Reset the map index to zero.
84:B230   8   8   LDA #$08
84:B232   8   8   STA $17           ; Set eight updates.
84:B234   8   8   LDA #$00
84:B236   8   8   JSL $848000       ; Issue program 0 on the alignment update.
84:B23A   8   8   RTS
```

### 84:B23B

Inner seal and release

```asm
; Source    M   X   Instruction       Interpretation
84:B23B   8   8   DEC $17
84:B23D   8   8   BNE $84:B260      ; Return until eight updates have elapsed.
84:B23F   8   8   LDA #$08
84:B241   8   8   STA $17           ; Reload eight updates.
84:B243   8   8   INC $16           ; Advance the index.
84:B245   8   8   LDA $16
84:B247   8   8   CMP #$03
84:B249   8   8   BCC $84:B25C      ; Issue programs 1 and 2, then finish when the index reaches 3.
84:B24B   8   8   STZ $30           ; Clear +$30 on visit 164 after map programs 0, 1 and 2 on visits 140, 148 and 156.
84:B24D   8   8   LDA #$20
84:B24F   8   8   JSL $8088CD       ; Invoke the transition notification.
84:B253   8   8   JSL $849FFE       ; Release the player hold.
84:B257   8   8   LDA #$06
84:B259   8   8   JMP $B772         ; Select action 6 and clear its local substate.
```

### 84:B25C

Interior maps

```asm
; Source    M   X   Instruction       Interpretation
84:B25C   8   8   JSL $848000       ; Pass the current program to the map service.
84:B260   8   8   RTS
```

### 84:B261

Drop action

```asm
; Source    M   X   Instruction       Interpretation
84:B261   8   8   LDX $03
84:B263   8   8   BNE $84:B26B      ; After the first entry skip the velocity reset.
84:B265   8   8   INC $03           ; Mark the action initialized.
84:B267   8   8   STZ $1C           ; Clear the low byte of upward speed.
84:B269   8   8   STZ $1D           ; Clear its high byte.
84:B26B   8   8   LDA $2B
84:B26D   8   8   BIT #$04
84:B26F   8   8   BEQ $84:B284      ; Without contact bit 2 continue gravity and motion.
84:B271   8   8   LDA #$02
84:B273   8   8   STA $10           ; Start auxiliary substate 2 on contact.
84:B275   8   8   LDX #$04
84:B277   8   8   JSR $B5D0         ; Draw one low nibble.
84:B27A   8   8   CMP #$0A
84:B27C   8   8   BCS $84:B280      ; Values 10 through 15 retain action 4. Lower values choose flattening action 8.
84:B27E   8   8   LDX #$08
84:B280   8   8   TXA
84:B281   8   8   JMP $B772         ; Write the action without executing it on this update.
```

### 84:B284

Drop integration

```asm
; Source    M   X   Instruction       Interpretation
84:B284   8   8   JSL $828174       ; Integrate acceleration and position.
84:B288   8   8   RTS
```

### 84:B289

Initial rise velocity

```asm
; Source    M   X   Instruction       Interpretation
84:B289   8   8   LDX $03
84:B28B   8   8   BNE $84:B2ED      ; Repeated updates bypass the random setup.
84:B28D   8   8   INC $03           ; Set the initialized latch.
84:B28F   8   8   REP #$30
84:B291  16  16   LDX #$000A
84:B294  16  16   LDA $0BAD
84:B297  16  16   SEC
84:B298  16  16   SBC $05
84:B29A  16  16   BPL $84:B2A0      ; Take the magnitude of player X minus actor X.
84:B29C  16  16   EOR #$FFFF
84:B29F  16  16   INC A
84:B2A0  16  16   CMP #$0080
84:B2A3  16  16   BCS $84:B2A8      ; At distance 128 or greater retain threshold 10. Otherwise use 6.
84:B2A5  16  16   LDX #$0006
84:B2A8  16  16   STX $0000         ; Save the threshold word.
84:B2AB  16  16   LDX #$0421
84:B2AE  16  16   LDA $27
84:B2B0  16  16   AND #$007F
84:B2B3  16  16   CMP #$0018
84:B2B6  16  16   BCS $84:B2BB      ; At least 24 HP selects upward speed $0421. Lower HP uses $0600.
84:B2B8  16  16   LDX #$0600
84:B2BB  16  16   STX $1C           ; Write positive upward speed.
84:B2BD  16  16   LDX #$0100
84:B2C0  16  16   LDA $0BAD
84:B2C3  16  16   CMP $05
84:B2C5  16  16   BCS $84:B2CA      ; At player X equal to or greater than actor X retain +1 pixel per update. Otherwise select -1.
84:B2C7  16  16   LDX #$FF00
84:B2CA  16  16   STX $1A           ; Store the signed horizontal speed.
84:B2CC  16  16   SEP #$20          ; Narrow only A. X stays wide.
```

### 84:B2CE

Rise and ceiling checks

```asm
; Source    M   X   Instruction       Interpretation
84:B2CE   8  16   JSR $B5D0         ; Draw one nibble with 16-bit indices.
84:B2D1   8  16   CMP $0000
84:B2D4   8  16   BCS $84:B2E6      ; Draws at or above the distance threshold leave both initial speeds intact.
84:B2D6   8  16   LDX #$0507
84:B2D9   8  16   JSR $B89B         ; Compare the low seven HP bits with 24.
84:B2DC   8  16   BCS $84:B2E1      ; Keep $0507 at or above 24 HP. Otherwise use $0800.
84:B2DE   8  16   LDX #$0800
84:B2E1   8  16   STX $1C           ; Store the alternate upward speed.
84:B2E3   8  16   JSR $B59F         ; Aim horizontally when the draw succeeded.
84:B2E6   8  16   SEP #$10          ; Narrow X and Y for the selector call.
84:B2E8   8   8   LDA #$00
84:B2EA   8   8   JSR $B5D7         ; Request selector zero.
84:B2ED   8   8   LDA $2B
84:B2EF   8   8   BIT #$08
84:B2F1   8   8   BNE $84:B2F7      ; Ceiling contact bit 3 selects a drop.
84:B2F3   8   8   LDA $1D
84:B2F5   8   8   BPL $84:B2FC      ; Continue rising for nonnegative upward speed, including zero.
84:B2F7   8   8   LDA #$02
84:B2F9   8   8   JMP $B772         ; Select action 2 for the next update.
```

### 84:B2FC

Rise integration

```asm
; Source    M   X   Instruction       Interpretation
84:B2FC   8   8   JSL $828174       ; Apply the common acceleration and motion pass.
84:B300   8   8   RTS
```

### 84:B07F

Pursuit dispatch

```asm
; Source    M   X   Instruction       Interpretation
84:B07F   8   8   LDX $03           ; Read an even byte offset.
84:B081   8   8   JMP ($B084,X)     ; Eight entries occupy $84:B084 through $84:B093.
```

### 84:B094

Centering

```asm
; Source    M   X   Instruction       Interpretation
84:B094   8   8   LDA #$02
84:B096   8   8   STA $03           ; Set substate 2 and fall through to its position check.
84:B098   8   8   REP #$30
84:B09A  16  16   LDX #$0100
84:B09D  16  16   LDA #$0C80
84:B0A0  16  16   CMP $05
84:B0A2  16  16   BCS $84:B0A7      ; When actor X is no greater than 3200, choose +1 pixel per update. Above 3200 choose -1.
84:B0A4  16  16   LDX #$FF00
84:B0A7  16  16   STX $1A           ; Write the signed speed word.
84:B0A9  16  16   SEP #$30
```

### 84:B0AB

Center arrival

```asm
; Source    M   X   Instruction       Interpretation
84:B0AB   8   8   LDA $05
84:B0AD   8   8   CMP #$80
84:B0AF   8   8   BNE $84:B0BE      ; A low byte other than $80 continues movement.
84:B0B1   8   8   LDA #$04
84:B0B3   8   8   STA $03           ; Enter substate 4.
84:B0B5   8   8   LDA #$20
84:B0B7   8   8   STA $16           ; Set the charge timer to 32.
84:B0B9   8   8   LDA #$01
84:B0BB   8   8   JMP $B5D7         ; Send selector 1 to the linked slot.
```

### 84:B0BE

Centering motion

```asm
; Source    M   X   Instruction       Interpretation
84:B0BE   8   8   JSL $82823E       ; Apply only the X component.
84:B0C2   8   8   RTS
```

### 84:B0C3

Charge timer

```asm
; Source    M   X   Instruction       Interpretation
84:B0C3   8   8   DEC $16
84:B0C5   8   8   BNE $84:B0D9      ; Return until the charge expires.
84:B0C7   8   8   LDA #$10
84:B0C9   8   8   LDX #$01
84:B0CB   8   8   LDY #$04
84:B0CD   8   8   JSL $84A33C       ; Call the shared effect service with A=$10, X=1 and Y=4.
84:B0D1   8   8   LDA #$06
84:B0D3   8   8   STA $03           ; Enter recovery substate 6.
84:B0D5   8   8   LDA #$3C
84:B0D7   8   8   STA $16           ; Set 60 updates.
84:B0D9   8   8   RTS
```

### 84:B0DA

Direction and bolt quota

```asm
; Source    M   X   Instruction       Interpretation
84:B0DA   8   8   DEC $16
84:B0DC   8   8   BNE $84:B110      ; Nonzero time goes to the stage-dependent recovery path.
84:B0DE   8   8   LDA #$08
84:B0E0   8   8   STA $03           ; Enter substate 8.
84:B0E2   8   8   LDA #$1E
84:B0E4   8   8   STA $16           ; Set a 30-update pause.
84:B0E6   8   8   LDA #$03
84:B0E8   8   8   JSR $B5D7         ; Request selector 3.
84:B0EB   8   8   LDA #$42
84:B0ED   8   8   STA $00CA         ; Restore the baseline control byte.
84:B0F0   8   8   REP #$30
84:B0F2  16  16   LDX #$0100
84:B0F5  16  16   LDA $0BAD
84:B0F8  16  16   CMP $05
84:B0FA  16  16   BCS $84:B0FF      ; Equality chooses rightward movement.
84:B0FC  16  16   LDX #$FF00
84:B0FF  16  16   STX $1A           ; Set X velocity to plus or minus 1.
84:B101  16  16   SEP #$30
84:B103   8   8   LDX #$03
84:B105   8   8   JSR $B5D0         ; Draw a low nibble.
84:B108   8   8   CMP #$09
84:B10A   8   8   BCC $84:B10D      ; Values 0 through 8 keep quota 3. Values 9 through 15 reduce it to 2.
84:B10C   8   8   DEX
84:B10D   8   8   STX $18           ; Store the quota for proximity-triggered bolts.
84:B10F   8   8   RTS
```

### 84:B110

Outage check

```asm
; Source    M   X   Instruction       Interpretation
84:B110   8   8   BIT $1F90         ; BIT copies bit 6 of $1F90 into V.
84:B113   8   8   BVS $84:B127      ; The stage flag skips both the toggle and the periodic spark.
84:B115   8   8   LDA $00CA
84:B118   8   8   EOR #$40
84:B11A   8   8   STA $00CA         ; Toggle bit 6 of the control byte.
84:B11D   8   8   LDA $0B9C
84:B120   8   8   AND #$07
84:B122   8   8   BNE $84:B127      ; Skip the spark unless the low three clock bits are zero.
84:B124   8   8   JMP $B604         ; Tail-call the small-slot request.
```

### 84:B127

No spark

```asm
; Source    M   X   Instruction       Interpretation
84:B127   8   8   RTS               ; Both the outage and the clock miss return here.
```

### 84:B128

Pre-pursuit pause

```asm
; Source    M   X   Instruction       Interpretation
84:B128   8   8   DEC $16
84:B12A   8   8   BNE $84:B135      ; Remain paused until expiry.
84:B12C   8   8   LDA #$0A
84:B12E   8   8   STA $03           ; Set movement substate $0A.
84:B130   8   8   LDA #$00
84:B132   8   8   JMP $B5D7         ; Request selector 0.
```

### 84:B135

Pause return

```asm
; Source    M   X   Instruction       Interpretation
84:B135   8   8   RTS               ; No horizontal integration on the countdown path.
```

### 84:B136

Crossing the target

```asm
; Source    M   X   Instruction       Interpretation
84:B136   8   8   JSL $82823E       ; Integrate horizontal motion first.
84:B13A   8   8   REP #$30
84:B13C  16  16   LDX #$0100
84:B13F  16  16   LDA $0BAD
84:B142  16  16   CMP $05
84:B144  16  16   BCS $84:B149      ; Select +1 at equality or when the player is to the right.
84:B146  16  16   LDX #$FF00
84:B149  16  16   CPX $1A           ; Compare the desired sign with the stored speed.
84:B14B  16  16   SEP #$30
84:B14D   8   8   BEQ $84:B152      ; Continue if still moving toward the player.
84:B14F   8   8   JMP $B1D8         ; On a sign change skip the bolt tests and choose a new action.
```

### 84:B152

Bolt priorities

```asm
; Source    M   X   Instruction       Interpretation
84:B152   8   8   REP #$20
84:B154  16   8   LDA $05
84:B156  16   8   SEC
84:B157  16   8   SBC $0BAD
84:B15A  16   8   CLC
84:B15B  16   8   ADC #$000C
84:B15E  16   8   CMP #$0018
84:B161  16   8   SEP #$20
84:B163   8   8   BCS $84:B16D      ; Unsigned actor X minus player X plus 12 below 24 accepts signed offsets -12 through +11.
84:B165   8   8   LDA #$0C
84:B167   8   8   STA $03           ; Set proximity bolt state $0C.
84:B169   8   8   LDA #$1E
84:B16B   8   8   STA $16           ; Start a 30-update timer.
84:B16D   8   8   LDX #$1F
84:B16F   8   8   JSR $B89B         ; Test HP against 24.
84:B172   8   8   BCS $84:B176      ; Use mask 31 at or above 24 HP, otherwise 7.
84:B174   8   8   LDX #$07
84:B176   8   8   STX $0000         ; Save the mask.
84:B179   8   8   LDA $0C2B
84:B17C   8   8   BPL $84:B183      ; A negative player byte at $0C2B overrides either health mask.
84:B17E   8   8   LDA #$03
84:B180   8   8   STA $0000         ; Use mask 3 while captured.
84:B183   8   8   LDA $05
84:B185   8   8   AND $0000
84:B188   8   8   BNE $84:B192      ; A nonzero masked X leaves any earlier proximity choice intact.
84:B18A   8   8   LDA #$0E
84:B18C   8   8   STA $03           ; An aligned coordinate overrides proximity with periodic state $0E.
84:B18E   8   8   LDA #$1E
84:B190   8   8   STA $16           ; Restart the 30-update timer. The periodic mode leaves the quota untouched.
84:B192   8   8   RTS
```

### 84:B193

Quota decrement

```asm
; Source    M   X   Instruction       Interpretation
84:B193   8   8   DEC $16
84:B195   8   8   BNE $84:B1A2      ; A live timer follows the bolt request path.
84:B197   8   8   DEC $18           ; Only this substate consumes one remaining proximity bolt.
84:B199   8   8   BNE $84:B1CA      ; Resume pursuit if any quota remains.
84:B19B   8   8   LDA #$42
84:B19D   8   8   STA $00CA         ; Restore the baseline control byte.
84:B1A0   8   8   BRA $84:B1D8      ; On exhaustion choose a new action.
```

### 84:B1A2

Proximity bolt

```asm
; Source    M   X   Instruction       Interpretation
84:B1A2   8   8   LDA $16
84:B1A4   8   8   CMP #$0F
84:B1A6   8   8   BNE $84:B1AB      ; Skip allocation except at remaining time 15.
84:B1A8   8   8   JSR $B5E4         ; Try one projectile allocation.
84:B1AB   8   8   LDA $00CA
84:B1AE   8   8   EOR #$40
84:B1B0   8   8   STA $00CA         ; Toggle bit 6 even if allocation fails.
84:B1B3   8   8   RTS
```

### 84:B1B4

Periodic bolt

```asm
; Source    M   X   Instruction       Interpretation
84:B1B4   8   8   DEC $16
84:B1B6   8   8   BEQ $84:B1CA      ; Return directly to pursuit on expiry.
84:B1B8   8   8   LDA $16
84:B1BA   8   8   CMP #$0F
84:B1BC   8   8   BNE $84:B1C1      ; Only the midpoint requests a bolt.
84:B1BE   8   8   JSR $B5E4         ; Try the same projectile helper.
84:B1C1   8   8   LDA $00CA
84:B1C4   8   8   EOR #$40
84:B1C6   8   8   STA $00CA         ; Store the toggled control byte.
84:B1C9   8   8   RTS
```

### 84:B1CA

Resume pursuit

```asm
; Source    M   X   Instruction       Interpretation
84:B1CA   8   8   LDA #$0A
84:B1CC   8   8   STA $03           ; Restore substate $0A.
84:B1CE   8   8   LDA #$08
84:B1D0   8   8   STA $17           ; Write 8 at +$17. The movement handler itself does not test this byte as a delay.
84:B1D2   8   8   LDA #$42
84:B1D4   8   8   STA $00CA         ; Restore the baseline control value.
84:B1D7   8   8   RTS
```

### 84:B1D8

Post-pursuit choice

```asm
; Source    M   X   Instruction       Interpretation
84:B1D8   8   8   LDX #$08
84:B1DA   8   8   JSR $B5D0         ; Draw a nibble with action 8 as the default.
84:B1DD   8   8   CMP #$0A
84:B1DF   8   8   BCS $84:B1E6      ; Values 10 through 15 select flattening.
84:B1E1   8   8   JSR $B59F         ; Lower values compute a horizontal correction and choose action 2.
84:B1E4   8   8   LDX #$02
84:B1E6   8   8   TXA
84:B1E7   8   8   JMP $B772         ; Commit the action and reset its substate.
```

### 84:AFF3

Flattening dispatch

```asm
; Source    M   X   Instruction       Interpretation
84:AFF3   8   8   LDX $03           ; Read the local substate.
84:AFF5   8   8   JMP ($AFF8,X)     ; Jump through three program-bank words at $84:AFF8.
```

### 84:AFFE

Flatten in air

```asm
; Source    M   X   Instruction       Interpretation
84:AFFE   8   8   LDA #$02
84:B000   8   8   STA $03           ; Advance to substate 2.
84:B002   8   8   LDA #$02
84:B004   8   8   STA $10           ; Start auxiliary state 2.
84:B006   8   8   LDA #$80
84:B008   8   8   TSB $33           ; Set flag $80 to suppress terrain resolution.
84:B00A   8   8   LDA $2B
84:B00C   8   8   BIT #$04
84:B00E   8   8   BNE $84:B01A      ; Contact bit 2 takes the grounded setup.
84:B010   8   8   REP #$20
84:B012  16   8   STZ $1A           ; With no floor contact clear horizontal speed.
84:B014  16   8   STZ $1C           ; Clear vertical speed.
84:B016  16   8   STZ $1E           ; Clear gravity as well.
84:B018  16   8   BRA $84:B023      ; Join the timer setup in wide accumulator mode.
```

### 84:B01A

Grounded velocity

```asm
; Source    M   X   Instruction       Interpretation
84:B01A   8   8   REP #$20
84:B01C  16   8   LDA #$FE85
84:B01F  16   8   STA $1C           ; Store -379 in the upward velocity word.
84:B021  16   8   STZ $1A           ; Clear horizontal velocity.
```

### 84:B023

Immediate decrement

```asm
; Source    M   X   Instruction       Interpretation
84:B023  16   8   SEP #$20
84:B025   8   8   LDA #$18
84:B027   8   8   STA $35           ; Store 24 updates.
84:B029   8   8   LDA #$04
84:B02B   8   8   JSR $B5D7         ; Request selector 4 and fall into the first decrement.
84:B02E   8   8   DEC $35           ; The first update ends with 23 remaining.
84:B030   8   8   BNE $84:B04E      ; Nonzero time selects the motion helper.
84:B032   8   8   LDA #$04
84:B034   8   8   STA $03           ; On expiry enter substate 4.
84:B036   8   8   REP #$20
84:B038  16   8   STZ $1C           ; Clear vertical velocity.
84:B03A  16   8   LDA $08
84:B03C  16   8   STA $24           ; Save integer Y at +$24.
84:B03E  16   8   LDA #$0020
84:B041  16   8   STA $1E           ; Reset gravity to 32.
84:B043  16   8   SEP #$20
84:B045   8   8   LDA #$80
84:B047   8   8   TRB $33           ; Clear the terrain suppression bit.
84:B049   8   8   LDA #$72
84:B04B   8   8   STA $35           ; Set 114 stretch updates.
84:B04D   8   8   RTS
```

### 84:B04E

Flattening motion

```asm
; Source    M   X   Instruction       Interpretation
84:B04E   8   8   JSL $8281B2       ; Call the vertical motion helper on nonterminal ticks.
84:B052   8   8   RTS
```

### 84:B053

Stretch on floor

```asm
; Source    M   X   Instruction       Interpretation
84:B053   8   8   DEC $35
84:B055   8   8   BNE $84:B07E      ; Keep waiting until the 114-update timer expires.
84:B057   8   8   LDA $2B
84:B059   8   8   BIT #$04
84:B05B   8   8   BEQ $84:B06C      ; Without floor contact choose the alternate branch.
84:B05D   8   8   LDX #$04
84:B05F   8   8   JSR $B5D0         ; Draw a nibble.
84:B062   8   8   CMP #$04
84:B064   8   8   BCC $84:B068      ; Values 0 through 3 select rise action 4. The rest select rebound action $0A.
84:B066   8   8   LDX #$0A
84:B068   8   8   TXA
84:B069   8   8   JMP $B772         ; Enter the chosen action.
```

### 84:B06C

Stretch in air

```asm
; Source    M   X   Instruction       Interpretation
84:B06C   8   8   LDX #$06
84:B06E   8   8   JSR $B5D0         ; Draw a nibble.
84:B071   8   8   CMP #$0C
84:B073   8   8   BCC $84:B07A      ; Values below 12 choose the center action.
84:B075   8   8   JSR $B59F         ; Otherwise aim horizontally and choose a drop.
84:B078   8   8   LDX #$02
84:B07A   8   8   TXA
84:B07B   8   8   JMP $B772         ; Reset the local substate for the next action.
```

### 84:B07E

Stretch return

```asm
; Source    M   X   Instruction       Interpretation
84:B07E   8   8   RTS               ; No action change while the timer remains nonzero.
```

### 84:AF61

Rebound selection and timing

```asm
; Source    M   X   Instruction       Interpretation
84:AF61   8   8   LDX $03
84:AF63   8   8   BNE $84:AFA8      ; Skip initialization after the first update.
84:AF65   8   8   INC $03           ; Latch initialization.
84:AF67   8   8   STZ $16           ; Default to acceleration index 0.
84:AF69   8   8   JSL $849086       ; Draw once for the shape selection.
84:AF6D   8   8   AND #$03
84:AF6F   8   8   BEQ $84:AF8D      ; A zero low pair keeps index 0.
84:AF71   8   8   REP #$20
84:AF73  16   8   LDX #$01
84:AF75  16   8   LDA $05
84:AF77  16   8   CMP #$0C40
84:AF7A  16   8   BCC $84:AF89      ; Below 3136 retain index 1.
84:AF7C  16   8   INX
84:AF7D  16   8   CMP #$0C80
84:AF80  16   8   BCC $84:AF89      ; Below 3200 retain index 2.
84:AF82  16   8   INX
84:AF83  16   8   CMP #$0CC0
84:AF86  16   8   BCC $84:AF89      ; Below 3264 retain index 3. Otherwise use 4.
84:AF88  16   8   INX
84:AF89  16   8   STX $16           ; Store the index as a byte, even though A is wide.
84:AF8B  16   8   SEP #$20
84:AF8D   8   8   JSR $B695         ; Build the displacement buffer.
84:AF90   8   8   INC $0AA1         ; Enable the first auxiliary control byte.
84:AF93   8   8   INC $0AA8         ; Enable the second control byte.
84:AF96   8   8   LDA #$00
84:AF98   8   8   STA $1C
84:AF9A   8   8   LDA #$08
84:AF9C   8   8   STA $1D           ; Finish storing upward speed $0800.
84:AF9E   8   8   LDA #$5B
84:AFA0   8   8   STA $18           ; Set 91 before the first decrement.
84:AFA2   8   8   LDA #$46
84:AFA4   8   8   JSL $8088A2       ; Call the shared notification service.
84:AFA8   8   8   LDA $18
84:AFAA   8   8   CMP #$40
84:AFAC   8   8   BCS $84:AFB1      ; Skip smoothing when at least 64 remain.
84:AFAE   8   8   JSR $B74C         ; Move each line toward the reference line.
84:AFB1   8   8   LDA $18
84:AFB3   8   8   CMP #$4B
84:AFB5   8   8   BCS $84:AFBE      ; Skip movement while at least 75 remain.
84:AFB7   8   8   JSL $82825D       ; Move upward using the Y integrator.
84:AFBB   8   8   JSR $B777         ; Use integer Y to select a horizontal correction.
84:AFBE   8   8   DEC $18           ; Decrement on the initialization update too.
84:AFC0   8   8   BNE $84:AFE0      ; Nonterminal ticks shift the buffer.
84:AFC2   8   8   STZ $0AA1         ; Disable the first auxiliary byte.
84:AFC5   8   8   STZ $0AA8         ; Disable the second.
84:AFC8   8   8   LDX #$06
84:AFCA   8   8   JSR $B5D0         ; Draw a nibble for the next action.
84:AFCD   8   8   CMP #$08
84:AFCF   8   8   BCC $84:AFDC      ; Values below 8 choose centering.
84:AFD1   8   8   LDX #$08
84:AFD3   8   8   CMP #$0A
84:AFD5   8   8   BCC $84:AFDC      ; Values 8 and 9 choose flattening.
84:AFD7   8   8   JSR $B59F         ; Higher values aim and choose a drop.
84:AFDA   8   8   LDX #$02
84:AFDC   8   8   TXA
84:AFDD   8   8   JMP $B772         ; Commit the chosen action.
```

### 84:AFE0

Overlapping buffer shift

```asm
; Source    M   X   Instruction       Interpretation
84:AFE0   8   8   REP #$30
84:AFE2  16  16   PHB               ; Preserve DBR.
84:AFE3  16  16   LDX #$D1BC
84:AFE6  16  16   LDY #$D1BE
84:AFE9  16  16   LDA #$01BB        ; Set a 444-byte transfer using count minus one.
84:AFEC  16  16   MVP $7F,$7F       ; Copy backward in bank $7F from end $D1BC to end $D1BE, so the overlapping source survives.
84:AFEF  16  16   PLB               ; Restore DBR.
84:AFF0  16  16   SEP #$30          ; Restore byte widths.
84:AFF2   8   8   RTS
```

### 84:B695

Generate horizontal offsets

```asm
; Source    M   X   Instruction       Interpretation
84:B695   8   8   REP #$30
84:B697  16  16   LDA $05
84:B699  16  16   STA $22           ; Save integer X at +$22.
84:B69B  16  16   STZ $1A           ; Clear the horizontal accumulator.
84:B69D  16  16   LDA $16
84:B69F  16  16   AND #$00FF
84:B6A2  16  16   ASL A             ; Convert the selector to a two-byte index.
84:B6A3  16  16   TAX
84:B6A4  16  16   LDA $C547,X       ; With DBR $86 the five signed increments are 0, -3, -1, 1 and 3.
84:B6A7  16  16   STA $1C           ; Temporarily use +$1C for that increment.
84:B6A9  16  16   LDX #$012A        ; Start at offset 298 and step by two down to zero.
84:B6AC  16  16   STZ $04           ; Clear the low two position bytes, including the fraction.
84:B6AE  16  16   LDA $1E8D
84:B6B1  16  16   STA $05           ; Seed integer X from $1E8D.
84:B6B3  16  16   STA $7FD2EE       ; Also save the seed at $7F:D2EE.
84:B6B7  16  16   LDA $05
84:B6B9  16  16   STA $7FD1C2,X     ; Record the current integer word before advancing.
84:B6BD  16  16   STZ $0000
84:B6C0  16  16   LDA $1A
84:B6C2  16  16   BPL $84:B6C7      ; Nonnegative velocity has zero sign extension.
84:B6C4  16  16   DEC $0000         ; Negative velocity uses $FFFF as the extension.
84:B6C7  16  16   CLC
84:B6C8  16  16   ADC $04
84:B6CA  16  16   STA $04           ; Commit the low position word.
84:B6CC  16  16   SEP #$20
84:B6CE   8  16   LDA $06
84:B6D0   8  16   ADC $0000
84:B6D3   8  16   STA $06           ; Propagate carry and the sign byte into the high position byte.
84:B6D5   8  16   REP #$21
84:B6D7  16  16   LDA $1A
84:B6D9  16  16   CLC
84:B6DA  16  16   ADC $1C
84:B6DC  16  16   STA $1A           ; Apply the selected increment for the next iteration.
84:B6DE  16  16   DEX
84:B6DF  16  16   DEX
84:B6E0  16  16   BPL $84:B6B7      ; Repeat for all 150 entries.
84:B6E2  16  16   LDA $22
84:B6E4  16  16   STA $05           ; Restore the saved integer word only. The updated fraction remains in +$04.
```

### 84:B6E6

Control blocks and tail

```asm
; Source    M   X   Instruction       Interpretation
84:B6E6  16  16   PHB
84:B6E7  16  16   LDX #$C4DC
84:B6EA  16  16   LDY #$0AA8
84:B6ED  16  16   LDA #$0006
84:B6F0  16  16   MVN $86,$00       ; Copy seven control bytes from $86:C4DC to $00:0AA8.
84:B6F3  16  16   LDX #$C4E3
84:B6F6  16  16   LDY #$0B22
84:B6F9  16  16   LDA #$0013
84:B6FC  16  16   MVN $86,$00       ; Copy twenty control bytes from $86:C4E3 to $00:0B22.
84:B6FF  16  16   PLB               ; Restore the data bank.
84:B700  16  16   LDX #$0092
84:B703  16  16   LDA $1E8D
84:B706  16  16   STA $7FD2F0,X     ; Fill 74 more words beginning at $7F:D2F0 with the seed.
84:B70A  16  16   DEX
84:B70B  16  16   DEX
84:B70C  16  16   BPL $84:B706      ; Stop after offset 0.
84:B70E  16  16   LDX #$01BE
84:B711  16  16   LDA $1E90
84:B714  16  16   STA $7FD1C0       ; Initialize the paired reference word.
```

### 84:B74C

Smooth toward line 32

```asm
; Source    M   X   Instruction       Interpretation
84:B74C   8   8   REP #$30
84:B74E  16  16   LDA $7FD202       ; Read the target at offset $40 from $7F:D1C2.
84:B752  16  16   STA $0000         ; Save a fixed target for the pass.
84:B755  16  16   LDX #$01C0        ; Begin at offset $01C0, corresponding to element 224.
84:B758  16  16   LDA $7FD1C2,X
84:B75C  16  16   CMP $0000
84:B75F  16  16   BEQ $84:B767      ; Equal entries need no change.
84:B761  16  16   BPL $84:B766      ; With a positive comparison result take the decrement path.
84:B763  16  16   INC A             ; Otherwise increment by one.
84:B764  16  16   BRA $84:B767      ; Join the store.
```

### 84:B766

Finish smoothing

```asm
; Source    M   X   Instruction       Interpretation
84:B766  16  16   DEC A             ; Move a larger value down one.
84:B767  16  16   STA $7FD1C2,X     ; Store the adjusted value.
84:B76B  16  16   DEX
84:B76C  16  16   DEX
84:B76D  16  16   BPL $84:B758      ; Repeat every two bytes down through offset zero.
84:B76F  16  16   SEP #$30          ; Restore byte widths.
84:B771   8   8   RTS
```

### 84:B772

Action transition

```asm
; Source    M   X   Instruction       Interpretation
84:B772   8   8   STA $02           ; Store the even action offset.
84:B774   8   8   STZ $03           ; Clear the nested substate. The new action runs on a later dispatch.
84:B776   8   8   RTS
```

### 84:B777

Line feedback into X

```asm
; Source    M   X   Instruction       Interpretation
84:B777   8   8   REP #$30
84:B779  16  16   LDA $08
84:B77B  16  16   SEC
84:B77C  16  16   SBC #$0300        ; Subtract 768 from integer Y.
84:B77F  16  16   ASL A             ; Scale the result by two for a word array.
84:B780  16  16   TAX
84:B781  16  16   LDA $12           ; Start with the reference at +$12.
84:B783  16  16   CLC
84:B784  16  16   ADC #$0C00        ; Add 3072.
84:B787  16  16   SEC
84:B788  16  16   SBC $7FD1C2,X     ; Subtract the indexed horizontal word in bank $7F. No explicit range check occurs here.
84:B78C  16  16   STA $05           ; Replace integer X only.
84:B78E  16  16   SEP #$30
84:B790   8   8   RTS
```

### 84:B3F3

Scene tracking

```asm
; Source    M   X   Instruction       Interpretation
84:B3F3   8   8   LDA $1F27
84:B3F6   8   8   BNE $84:B413      ; Branch on nonzero $1F27. Forcing the page stream to 6 suppresses slot publication while the first contact descriptor is still installed.
84:B3F8   8   8   LDA $1E89
84:B3FB   8   8   CMP #$0C
84:B3FD   8   8   BNE $84:B413      ; Require hold mode $0C at $1E89. Mode 2 independently skips publication.
84:B3FF   8   8   REP #$20
84:B401  16   8   LDA $1E8D
84:B404  16   8   STA $1EAA         ; Copy $1E8D to $1EAA.
84:B407  16   8   LDA $1E90
84:B40A  16   8   STA $1EAC         ; Copy $1E90 to $1EAC.
84:B40D  16   8   TDC
84:B40E  16   8   STA $1F2E         ; M16/X8. Store D in $1F2E. The published value is $0E68 on visits 26..300. x1-event-0d documents $80:D55D. REP #$31 widens A and the indices and clears carry. Words at $1E8D and $1E90 become (camera + pivot − integer body), then $80:D57F consumes the slot by clearing it.
84:B411  16   8   SEP #$20
84:B413   8   8   RTS
```

### 84:B414

Auxiliary allocation

```asm
; Source    M   X   Instruction       Interpretation
84:B414   8   8   JSL $8282D3       ; Search the 31 small slots at $1928 in steps of $20. The helper returns M8/X16.
```

### 84:B418

Two-way link

```asm
; Source    M   X   Instruction       Interpretation
84:B418   8  16   BNE $84:B439      ; A failed search skips every link write.
84:B41A   8  16   INC $0000,X       ; Activate the selected slot.
84:B41D   8  16   LDA #$32
84:B41F   8  16   STA $000A,X       ; Assign small-slot ID $32.
84:B422   8  16   LDA #$30
84:B424   8  16   STA $0011,X       ; Initialize flags to $30.
84:B427   8  16   STX $31           ; Keep the child address at parent +$31.
84:B429   8  16   REP #$20
84:B42B  16  16   LDA $05
84:B42D  16  16   STA $0005,X       ; Copy integer X.
84:B430  16  16   LDA $08
84:B432  16  16   STA $0008,X       ; Copy integer Y.
84:B435  16  16   TDC
84:B436  16  16   STA $000C,X       ; Write the parent direct page into child +$0C.
84:B439  16  16   SEP #$30          ; Restore both byte widths.
84:B43B   8   8   RTS
```

### 84:B43C

Auxiliary dispatch

```asm
; Source    M   X   Instruction       Interpretation
84:B43C   8   8   LDX $10           ; Read +$10 as a byte offset.
84:B43E   8   8   JMP ($B441,X)     ; Three words select return, setup or countdown.
```

### 84:B447

Auxiliary sequence

```asm
; Source    M   X   Instruction       Interpretation
84:B447   8   8   LDA #$04
84:B449   8   8   STA $10           ; Select state 4.
84:B44B   8   8   STZ $17
84:B44D   8   8   DEC $17           ; Decrement the zeroed index to $FF.
84:B44F   8   8   INC $0AA1         ; Increment the auxiliary control byte.
84:B452   8   8   LDA #$01
84:B454   8   8   STA $16           ; Set the initial timer to one.
84:B456   8   8   LDA #$45
84:B458   8   8   JSL $8088A2       ; Call the shared notification service.
84:B45C   8   8   DEC $16           ; Fall through to the first decrement.
84:B45E   8   8   BNE $84:B473      ; A live timer skips the table step.
84:B460   8   8   LDA #$02
84:B462   8   8   STA $16           ; Reload two updates.
84:B464   8   8   INC $17           ; Advance the index.
84:B466   8   8   LDX $17
84:B468   8   8   LDA $C4F7,X
84:B46B   8   8   BPL $84:B473      ; Nonnegative entries continue the auxiliary update.
84:B46D   8   8   STZ $10           ; A negative entry clears the state.
84:B46F   8   8   STZ $0AA1         ; Disable its control byte.
84:B472   8   8   RTS
```

### 84:B473

Auxiliary update

```asm
; Source    M   X   Instruction       Interpretation
84:B473   8   8   JSR $B479         ; Call the auxiliary preparation routine.
84:B476   8   8   JMP $B514         ; Tail-call the subsequent update.
```

### 84:B59F

Swapped horizontal aim

```asm
; Source    M   X   Instruction       Interpretation
84:B59F   8   8   REP #$20
84:B5A1  16   8   STZ $0000         ; Clear the sign word.
84:B5A4  16   8   LDA $0BAD
84:B5A7  16   8   SEC
84:B5A8  16   8   SBC $05           ; Compute the word difference player X minus body X.
84:B5AA  16   8   BPL $84:B5B3      ; Nonnegative values skip negation.
84:B5AC  16   8   DEC $0000         ; Remember the negative sign.
84:B5AF  16   8   EOR #$FFFF
84:B5B2  16   8   INC A             ; Complete the magnitude conversion.
84:B5B3  16   8   XBA               ; Swap the two magnitude bytes before shifting.
84:B5B4  16   8   LSR A
84:B5B5  16   8   LSR A
84:B5B6  16   8   LSR A
84:B5B7  16   8   LSR A
84:B5B8  16   8   LSR A
84:B5B9  16   8   LSR A             ; After six word shifts the largest possible unsigned value is $03FF.
84:B5BA  16   8   CMP #$0500
84:B5BD  16   8   BCC $84:B5C2      ; The unsigned branch below $0500 therefore always skips the cap write.
84:B5BF  16   8   LDA #$0500
84:B5C2  16   8   BIT $0000
84:B5C5  16   8   BPL $84:B5CB      ; Nonnegative deltas keep this value.
84:B5C7  16   8   EOR #$FFFF
84:B5CA  16   8   INC A             ; Negate for a negative original delta.
84:B5CB  16   8   STA $1A           ; Store the signed result in units of 1/256 pixel per update.
84:B5CD  16   8   SEP #$20
84:B5CF   8   8   RTS
```

### 84:B5D0

Low nibble

```asm
; Source    M   X   Instruction       Interpretation
84:B5D0   8   8   JSL $849086       ; The random helper preserves status. Some callers use X16, but no instruction here depends on the index width.
84:B5D4   8   8   AND #$0F          ; Return the low four bits.
84:B5D6   8   8   RTS
```

### 84:B5D7

Linked selector

```asm
; Source    M   X   Instruction       Interpretation
84:B5D7   8   8   REP #$10
84:B5D9   8  16   LDX $31           ; Load the stored 16-bit slot address.
84:B5DB   8  16   STA $0010,X       ; Write the requested byte to child +$10.
84:B5DE   8  16   STZ $0002,X       ; Reset child +$02. This helper does not check for a zero link.
84:B5E1   8  16   SEP #$10          ; Restore byte indices.
84:B5E3   8   8   RTS
```

### 84:B5E4

Bolt allocation

```asm
; Source    M   X   Instruction       Interpretation
84:B5E4   8   8   JSL $828358       ; Search eight 64-byte slots from $1428. Return with byte A, wide X and Z set for success.
```

### 84:B5E8

Bolt origin

```asm
; Source    M   X   Instruction       Interpretation
84:B5E8   8  16   BNE $84:B601      ; Failure returns without a new actor.
84:B5EA   8  16   INC $0000,X       ; Activate the slot.
84:B5ED   8  16   LDA #$18
84:B5EF   8  16   STA $000A,X       ; Assign projectile ID $18.
84:B5F2   8  16   REP #$21
84:B5F4  16  16   LDA $08
84:B5F6  16  16   ADC #$0023
84:B5F9  16  16   STA $0008,X       ; Write parent integer Y plus 35.
84:B5FC  16  16   LDA $05
84:B5FE  16  16   STA $0005,X       ; Copy parent integer X.
84:B601  16  16   SEP #$30          ; Restore byte registers on both paths.
84:B603   8   8   RTS
```

### 84:B604

Spark allocation

```asm
; Source    M   X   Instruction       Interpretation
84:B604   8   8   JSL $8282D3       ; Search the small-slot pool and return M8/X16.
```

### 84:B608

Spark origin

```asm
; Source    M   X   Instruction       Interpretation
84:B608   8  16   BNE $84:B626      ; Skip all writes on allocation failure.
84:B60A   8  16   INC $0000,X       ; Activate the chosen slot.
84:B60D   8  16   LDA #$10
84:B60F   8  16   STA $000A,X       ; Assign small-slot ID $10.
84:B612   8  16   STA $000B,X       ; Use $10 as the subtype too.
84:B615   8  16   LDA #$30
84:B617   8  16   STA $0011,X       ; Set flags to $30.
84:B61A   8  16   REP #$20
84:B61C  16  16   LDA $05
84:B61E  16  16   STA $0005,X       ; Copy integer X.
84:B621  16  16   LDA $08
84:B623  16  16   STA $0008,X       ; Copy integer Y.
84:B626  16  16   SEP #$30          ; Restore both byte widths.
84:B628   8   8   RTS
```

### 84:B629

Slime eligibility

```asm
; Source    M   X   Instruction       Interpretation
84:B629   8   8   LDA $0B9C
84:B62C   8   8   AND #$3F
84:B62E   8   8   BNE $84:B656      ; Skip the entire sample unless the clock is a multiple of 64.
84:B630   8   8   JSL $849086       ; Consume a draw on every sample before checking live slime.
84:B634   8   8   AND #$03
84:B636   8   8   BEQ $84:B649      ; A zero low pair jumps directly to the outstanding-count check, bypassing the HP test.
84:B638   8   8   LDA $27
84:B63A   8   8   AND #$7F
84:B63C   8   8   STA $0000         ; For a nonzero draw save current HP masked to seven bits.
84:B63F   8   8   LDA $36
84:B641   8   8   SEC
84:B642   8   8   SBC $0000         ; Subtract it from the previous sample as a byte. A rise can wrap this value.
84:B645   8   8   CMP #$03
84:B647   8   8   BCC $84:B650      ; A difference below three skips the burst only on this nonzero-draw path.
84:B649   8   8   LDA $37           ; Both qualifying paths read the outstanding slime count.
84:B64B   8   8   BNE $84:B650      ; Any live count suppresses another burst.
84:B64D   8   8   JSR $B657         ; Try a burst when none remain.
84:B650   8   8   LDA $27
84:B652   8   8   AND #$7F
84:B654   8   8   STA $36           ; Update the sample even when no projectile was admitted.
84:B656   8   8   RTS
```

### 84:B657

Four attempts

```asm
; Source    M   X   Instruction       Interpretation
84:B657   8   8   REP #$10
84:B659   8  16   LDY #$0003        ; Start with variant 3 and wide indices.
84:B65C   8  16   JSL $828358       ; Search for an available projectile slot while retaining the variant in Y.
```

### 84:B660

Descending variants

```asm
; Source    M   X   Instruction       Interpretation
84:B660   8  16   BNE $84:B692      ; A full pool ends the remaining attempts immediately.
84:B662   8  16   INC $0000,X       ; Activate the selected slot.
84:B665   8  16   INC $37           ; Count only successful allocations.
84:B667   8  16   LDA #$19
84:B669   8  16   STA $000A,X       ; Assign projectile ID $19.
84:B66C   8  16   TYA
84:B66D   8  16   STA $000B,X       ; Write the variant byte.
84:B670   8  16   PHY               ; Save the loop index before forming the row offset.
84:B671   8  16   REP #$21
84:B673  16  16   TYA
84:B674  16  16   ASL A
84:B675  16  16   ASL A
84:B676  16  16   TAY               ; Four-byte stride gives two signed word displacements per variant.
84:B677  16  16   LDA $05
84:B679  16  16   ADC $C537,Y       ; Add the signed X displacement from the first word.
84:B67C  16  16   STA $0005,X       ; Commit integer X.
84:B67F  16  16   LDA $08
84:B681  16  16   CLC
84:B682  16  16   ADC $C539,Y       ; Add the matching Y displacement from the second word.
84:B685  16  16   STA $0008,X       ; Commit integer Y.
84:B688  16  16   TDC
84:B689  16  16   STA $000C,X       ; Write the parent direct page to child +$0C.
84:B68C  16  16   SEP #$20
84:B68E   8  16   PLY               ; Recover the original variant.
84:B68F   8  16   DEY
84:B690   8  16   BPL $84:B65C      ; Try variants 3, 2, 1 and 0 while slots are available.
84:B692   8  16   SEP #$10          ; Restore byte indices.
84:B694   8   8   RTS
```

### 84:B89B

Health threshold

```asm
; Source    M   X   Instruction       Interpretation
84:B89B   8   8   LDA $27
84:B89D   8   8   AND #$7F          ; Ignore bit 7 of the health byte.
84:B89F   8   8   CMP #$18          ; Carry is clear strictly below 24. The helper also runs with X16 during rise selection.
84:B8A1   8   8   RTS
```

### 84:B718

Second work buffer

```asm
; Source    M   X   Instruction       Interpretation
84:B718  16  16   STA $7FD000,X     ; Fill the high part of the word array from the saved reference.
84:B71C  16  16   DEX
84:B71D  16  16   DEX
84:B71E  16  16   CPX #$00EC
84:B721  16  16   BNE $84:B718      ; Continue down to the split at offset $EC.
84:B723  16  16   STZ $0000         ; Clear a group counter.
84:B726  16  16   INC A
84:B727  16  16   STA $7FD000,X     ; Store successive incremented words.
84:B72B  16  16   INC $0000
84:B72E  16  16   LDY $0000
84:B731  16  16   CPY #$0008
84:B734  16  16   BNE $84:B73A      ; Every eighth entry restarts the group counter.
84:B736  16  16   STZ $0000
84:B739  16  16   DEC A
84:B73A  16  16   DEX
84:B73B  16  16   DEX
84:B73C  16  16   CPX #$0014
84:B73F  16  16   BNE $84:B726      ; Continue to the low end of the ramp.
84:B741  16  16   STA $7FD000,X     ; Fill the final entries with a constant.
84:B745  16  16   DEX
84:B746  16  16   DEX
84:B747  16  16   BPL $84:B741      ; Stop below offset zero.
84:B749  16  16   SEP #$30          ; Restore both byte widths.
84:B74B   8   8   RTS
```

### 84:B301

Defeat dispatch

```asm
; Source    M   X   Instruction       Interpretation
84:B301   8   8   LDX $02           ; Read a separate phase offset at +$02.
84:B303   8   8   JMP ($B306,X)     ; Six words select setup, a one-count delay, clock-gated growth, contraction, the long wait or final cleanup.
```

### 84:B312

Defeat entry

```asm
; Source    M   X   Instruction       Interpretation
84:B312   8   8   LDA #$02
84:B314   8   8   STA $02           ; Select offset 2.
84:B316   8   8   LDA #$FF
84:B318   8   8   STA $27           ; Set the HP sentinel to $FF.
84:B31A   8   8   INC $30           ; Increment the hit-inhibition byte.
84:B31C   8   8   LDA #$21
84:B31E   8   8   JSL $8088A2       ; Invoke the transition notification.
84:B322   8   8   LDA #$01
84:B324   8   8   STA $18           ; Load 1.
84:B326   8   8   DEC $18           ; Immediately decrement it to zero on entry.
84:B328   8   8   BEQ $84:B32E      ; Continue into the next phase without waiting an extra update.
84:B32A   8   8   JSR $B791         ; A nonzero delay would call the common defeat effect.
84:B32D   8   8   RTL
```

### 84:B32E

Odd-clock interval

```asm
; Source    M   X   Instruction       Interpretation
84:B32E   8   8   LDA #$04
84:B330   8   8   STA $02           ; Select offset 4.
84:B332   8   8   INC $0AA1         ; Enable the auxiliary control byte.
84:B335   8   8   REP #$30
84:B337  16  16   PHB
84:B338  16  16   LDX #$C4E3
84:B33B  16  16   LDY #$0B22
84:B33E  16  16   LDA #$0009
84:B341  16  16   MVN $86,$00       ; Move ten bytes of control data from $86:C4E3 to $00:0B22.
84:B344  16  16   PLB               ; Restore DBR.
84:B345  16  16   LDA #$0001
84:B348  16  16   STA $18           ; Initialize the counter word to 1.
84:B34A  16  16   SEP #$30
84:B34C   8   8   LDA $0B9C
84:B34F   8   8   LSR A
84:B350   8   8   BCC $84:B35D      ; Even clocks skip the increment.
84:B352   8   8   INC $18           ; Odd clocks advance it.
84:B354   8   8   LDA $18
84:B356   8   8   CMP #$10
84:B358   8   8   BEQ $84:B361      ; The fifteenth odd update reaches 16 and enters the next phase immediately.
84:B35A   8   8   JSR $B82B         ; Run the intermediate effect calculation.
84:B35D   8   8   JSR $B791         ; Invoke the shared defeat effect.
84:B360   8   8   RTL
```

### 84:B361

Contraction

```asm
; Source    M   X   Instruction       Interpretation
84:B361   8   8   LDA #$06
84:B363   8   8   STA $02           ; Select offset 6.
84:B365   8   8   LDA #$10
84:B367   8   8   STA $18           ; Load 16.
84:B369   8   8   STZ $19           ; Clear the high byte.
84:B36B   8   8   DEC $18
84:B36D   8   8   DEC $18           ; Two decrements run on the entry update too.
84:B36F   8   8   BMI $84:B378      ; Branch when the byte wraps below zero. An exact zero still receives the intermediate update.
84:B371   8   8   JSR $B87F         ; Run the contraction helper.
84:B374   8   8   JSR $B791         ; Run the shared defeat effect.
84:B377   8   8   RTL
```

### 84:B378

Final wait

```asm
; Source    M   X   Instruction       Interpretation
84:B378   8   8   LDA #$08
84:B37A   8   8   STA $02           ; Select offset 8.
84:B37C   8   8   LDA #$F0
84:B37E   8   8   STA $18           ; Load 240 and fall through to the decrement.
84:B380   8   8   DEC $18           ; The entry update leaves 239.
84:B382   8   8   BEQ $84:B388      ; Expiry falls into cleanup on that same update.
84:B384   8   8   JSR $B791         ; Continue the defeat effect until expiry.
84:B387   8   8   RTL
```

### 84:B388

Exit and restore

```asm
; Source    M   X   Instruction       Interpretation
84:B388   8   8   LDA #$02
84:B38A   8   8   STA $1E89         ; Set scene mode 2.
84:B38D   8   8   STZ $27           ; Clear HP.
84:B38F   8   8   STZ $0AA1         ; Disable the first control byte.
84:B392   8   8   STZ $0AA8         ; Disable the second.
84:B395   8   8   STZ $1E9A         ; Clear the scene field.
84:B398   8   8   INC $1E88         ; Advance the scene counter.
84:B39B   8   8   LDA #$03
84:B39D   8   8   JSL $848000       ; Apply exit map program 3.
84:B3A1   8   8   LDA #$05
84:B3A3   8   8   JSL $84A37F       ; Request the shared destruction service.
84:B3A7   8   8   REP #$20
84:B3A9  16   8   LDA #$0CF8
84:B3AC  16   8   STA $0000         ; Set effect X to 3320.
84:B3AF  16   8   LDA #$0508
84:B3B2  16   8   STA $0004         ; Set its parameter word.
84:B3B5  16   8   LDA #$0390
84:B3B8  16   8   STA $0002
84:B3BB  16   8   JSL $84A462       ; Request the effect at Y 912.
84:B3BF  16   8   LDA #$03A0
84:B3C2  16   8   STA $0002
84:B3C5  16   8   JSL $84A462       ; Repeat at Y 928.
84:B3C9  16   8   LDA #$03B0        ; Select 944 for the final request.
84:B3CC  16   8   STA $0002
84:B3CF  16   8   JSL $84A462       ; Repeat at Y 944.
84:B3D3  16   8   LDA $7FD384
84:B3D7  16   8   STA $1E5E         ; Restore the first saved word to $1E5E.
84:B3DA  16   8   LDA $7FD386
84:B3DE  16   8   STA $1E60         ; Restore the second to $1E60.
84:B3E1  16   8   LDA $7FD388
84:B3E5  16   8   STA $1E68         ; Restore the third to $1E68.
84:B3E8  16   8   LDA $7FD38A
84:B3EC  16   8   STA $1E6E         ; Restore the fourth to $1E6E.
84:B3EF  16   8   JML $828398       ; Tail-call the slot retirement helper.
```

## Sources

- `docs/bosses/encounters/X1-ThunderSlimer.md`
- `EnemyExtractor/RomImage.cs`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `XSharpShared/Engine/Enemies/X1/ThunderSlimerControl.cs`
- `XSharp/Engine/Entities/Enemies/Minibosses/ThunderSlimer/ThunderSlimer.cs`
- `XSharp.Tests/ThunderSlimerTests.cs`
- `XSharp.LevelSandbox/Assets/Levels/X1/06.xlevel`
- `XSharp/Engine/Entities/Logical/BackgroundFollow.cs`
- `XSharp/Engine/Entities/Logical/BackgroundTransition.cs`
- `tools/parity/test_x1_plant_pages.py`
- `tools/parity/test_x1_slimer_anchor.py`
- `tools/parity/native_slimer_anchor.py`

## Open questions

- ThunderSlimer.OnThink and the notes require a nonzero low pair AND at least 3 HP lost. At $84:B636 zero bypasses the HP test even without damage. The ROM subtracts as an unsigned byte and optionally doubles initial HP, unlike the managed fixed 48.
- ThunderSlimerControl.Aim scales distance by four with cap 1280. Native swapped magnitude shifted six bits cannot exceed 1023. A delta of 256 gives 0 versus 1024. Reachability is untested.
- Rebound restores integer X only. The $84:AFEC move ends at $7F:D1BE below the $7F:D1C2 horizontal array shifted in C#. External writers remain untraced.
- Hit loads eight until the next Advance. The ROM decrements immediately. Managed alignment uses 3072 instead of live $1E56. Scheduling and effects on gameplay remain unverified.
- On the paired route the .NET 9 callbacks move the body to its initial center on visit 25, one call early. ContactDamage is zero through 163. The native +$26 already holds 5 from visit 26. The centered test is synthetic and does not establish early damage in normal play.
- The ThunderSlimer, BackgroundTransition and BackgroundFollow callbacks retain (256,1024) through visit 300. The native camera left moves 2879 to 2881 on visit 26, yielding (−247,1048). At the first pursuit step on 288 the background changes from −56 to −57 horizontally. An external diagnostic ApplyCameraAnchor after actor and camera motion matches both axes for all 300 samples.
- The two placement columns, stage 06 CP1 corridor limits, initial outage and starting player state are supplied. Native player motion and camera follow continue without coordinate overrides after setup. The .NET fixture supplies the measured camera and target path and inert map and pose data. Full-frame timing, the route between markers, pixels, effect scheduling and later attacks remain open.
