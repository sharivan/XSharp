# X1 — Anglerge entrance, camera lock and attack selection

X1 USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. The X1 catalog identifies regular type $21 as Anglerge. Stage 01 records 19 and 33 at $85:8640 and $85:86AD carry $80 at (3022,633) and $82 at (4382,633). Both request the rising entrance and use the same pair of vertical limits. Their attack rows differ. Once the camera has advanced past body X minus 256, the controller saves and replaces four camera bounds, then enters combat after the offset crosses below zero. Actions include a window scan, direct player displacement and a four-slot projectile attempt. The defeat countdown restores the saved bounds and requests drops before clearing the parent. The linked ID $0A component has six HP. Its independent lethal path clears body +$29, excluding the scan choice or aborting a scan already underway. Small $1C reacts to depleted parent HP. Small $1E remains until the parent activity byte clears. The body starts at $82:AE11 (file $012E11) with D=$0E68 for the first actor, DBR $86 and M8/X8. The two markers at file $028640 and $0286AD supply the normal variants. Numeric and HDMA controls from $86:CB74 through $86:CBF7 (file $034B74..034BF7) have separate read receipts. The two placements do not establish the middle selector. That input and a zero history word are directed controls. In the ordered stage 01 probe the item runs before the body, then the small effects and events. The item first runs on visit two. The paired small parts run from visit one. The first locked-camera attack is selected on visit 102. Visits are one-based and $0B9C receives the low byte.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Regular $21 direct page | +$01 | 1 | Outer phase offset. Zero enters initialization, two runs combat, four runs defeat. | `82:AE11`, `82:AE77`, `82:AF83`, `82:AFBE` |
| Regular $21 direct page | +$02 | 1 | Entrance step offset 0, 2, 4 or 6. Combat reuses it as an attack offset after the rise clears it. | `82:AE1C`, `82:AE7C`, `82:AEDB`, `82:AF2D`, `82:AF4C`, `82:AF85`, `82:AF97`, `82:B036`, `82:B06E` |
| Regular $21 direct page | +$0B | 1 | Native parameter. Bit seven selects the rise. The lower seven bits index entrance words. Observed bytes are $80 and $82. | `82:AE71`, `82:AEA6`, `82:AEA8`, `82:B013`, `82:B7F2` |
| Regular $21 direct page | +$33 | 3 | Entrance offset with fraction at +$33 and signed integer at +$34. The initial write sets the integer only. Later the window routine reuses this storage. | `82:AEBC`, `82:AF5C`, `82:AF62`, `82:AF6A`, `82:B411` |
| Low WRAM | $0BA1 | 1 | Shared hold byte written as two during approach. Zero is restored on the far wait and entrance completion. | `82:AE7E`, `82:AED6`, `82:AF50`, `82:AF87` |
| Low WRAM | $1F28 | 4 | Two adjacent words selected by the masked placement. Both confirmed variants receive 600 and 671. | `82:AEB0`, `82:AEB6` |
| WRAM bank $7F | $D61A | 8 | Four saved words, in the order $1E5E, $1E60, $1E68 and $1E6E. Restored at defeat. | `82:AEEC`, `82:AEF3`, `82:AEFA`, `82:AF01` |
| Regular $21 direct page | +$0F | 2 | Small $1E address during entry. Window attack reuses this unaligned word for the bottom row. | `82:B73D`, `82:AE9A`, `82:B78B`, `82:B1DD`, `82:B246`, `82:B57F` |
| Regular $21 direct page | +$1A | 2 | Small $1C address during entry, later reused by the combat states. | `82:B689`, `82:AE83`, `82:AF70`, `82:B75B`, `82:B117`, `82:B1C7`, `82:B25B`, `82:EB20` |
| Regular $21 direct page | +$1C | 2 | Middle part address during entry. The parent clears its startup flag on the last rising update. | `82:B715`, `82:AE8E`, `82:AF7A`, `82:B773`, `82:B1C9`, `82:B263` |
| Allocated part at X | +$0C | 2 | Owning regular slot copied from direct page to each linked part. Later combat reuses the parent pointer fields while the children retain these back-references. | `82:B68E`, `82:B71A`, `82:B742` |
| Middle $0A part at X | +$2B | 1 | The middle part receives $0A, then zero when the entrance completes. | `82:B712`, `82:AF7C` |
| Regular $21 direct page | +$03 | 1 | Action substep. The projectile and scan states use even offsets. Idle and displacement use a zero versus nonzero latch. | `82:AFC0`, `82:AFDE`, `82:AFFB`, `82:B038`, `82:B07B`, `82:B0E0` |
| Regular $21 direct page | +$16 | 1 | Countdown reused for the 20-update decision wait, 120-update displacement and 255-update burst delay. | `82:AFED`, `82:AFF2`, `82:B003`, `82:B00D`, `82:B085`, `82:B0CF` |
| Regular $21 direct page | +$18 | 1 | Last accepted action. Initialized to $FF and written after all overrides. | `82:AE6F`, `82:B03A`, `82:B06E` |
| Regular $21 direct page | +$19 | 1 | Consecutive identical proposals. Two reuses cause an alternate choice, then reset. | `82:AE6B`, `82:B03E`, `82:B040`, `82:B049` |
| Regular $21 direct page | +$1F | 1 | Displacement mode. During action six, zero chooses the stronger negative adjustment. The initial combat timer suppresses zero. | `82:B087`, `82:B0A8`, `82:B0B2`, `82:B10E` |
| Regular $21 direct page | +$2A | 1 | One-update hit restoration request. A nonlethal hit sets it after the action and the next post-action pass consumes it. | `82:AE69`, `82:AF9C`, `82:AFA0`, `82:AFAD` |
| Regular $21 direct page | +$3B | 2 | Initial word $012C. The combat path operates on the low byte alone, which reaches zero after 44 combat decrements. | `82:AE40`, `82:AF91`, `82:AF95`, `82:B0AC` |
| Regular $21 direct page | +$3D | 1 | Nonfatal response timer. Ten becomes nine in the same dispatch and expiry selects response one. | `82:AFB1`, `82:AFC4`, `82:AFC8`, `82:AFCE` |
| Data bank $86 | $CBB6 | 12 | Three verified rows of four single-byte offsets. Pair order is player X greater than body X minus 64, then at or below. $80 gives [2,4] and [4,8]. $82 gives [2,6] and [8,4]. Random low bits zero choose the first byte, one through three the second. Masking to two bits does not prove a fourth valid row. | `82:B015`, `82:B023`, `82:B033`, `82:B075` |
| Data bank $86 | $CBAE | 8 | Four signed words with stride two. Byte indexes zero or four from the player bit, plus two for nonzero mode. | `82:B109`, `82:B110`, `82:B114` |
| Low WRAM | $0BAC | 3 | Little-endian player X in 1/256 pixel units. The actor directly adds the selected signed displacement with carry propagation. | `82:B11D`, `82:B122`, `82:B131`, `82:B137` |
| Regular $21 direct page | +$12 | 2 | Scan extent. Starts at two, grows by six while below the 192 threshold and contributes to the exclusive bottom row. | `82:B1CE`, `82:B1DB`, `82:B226`, `82:B22B`, `82:B244` |
| Regular $21 direct page | +$17 | 1 | Publication toggle. Reset and toggled as a byte, but tested together with neighboring +$18 as a word. | `82:B1BE`, `82:B14E`, `82:B19E`, `82:B1A2` |
| Regular $21 direct page | +$29 | 1 | Middle component gate initialized to 64. Zero blocks selection or ends a running window action. | `82:AE5F`, `82:B051`, `82:B13B`, `82:EB6E` |
| Regular $21 direct page | +$3A | 1 | Detection count reset at window setup. A nonzero count ends the sweep, overrides the next decision to six and forces its mode mask to zero before the early timer rule. | `82:B1C0`, `82:B24F`, `82:B28C`, `82:B2CF`, `82:B064`, `82:B096`, `82:B09F` |
| Regular $21 direct page | +$38 | 2 | Adjacent byte limits. First corner code must not exceed +$38. Second corner must be at least +$39. | `82:B5B3`, `82:B5DE`, `82:B551`, `82:B572` |
| Data bank $86 | $CBC2 | 11 | Five direction and duration pairs in order (0,60), (1,90), (0,30), (1,30), (0,60), then $FF. The script advances by two and stops before reading a duration for the terminator. | `82:B294`, `82:B296`, `82:B298`, `82:B29A`, `82:B2AB` |
| Regular $21 direct page | +$27 | 1 | Health starts at 64. The defeat transition clears it to signal the attached parts. | `82:AE5D`, `82:AFC2`, `82:EB01`, `82:F389` |
| Regular $21 direct page | +$28 | 1 | Response index seven initially, then five for the hit countdown and one on expiry. | `82:AE63`, `82:AFB5`, `82:AFCE` |
| Projectile $0F at X | +$02 | 1 | Shared initial substep from the eight-entry control table at $86:CBCD. The same draw applies to all shots. | `82:B6AC`, `82:B6D0` |
| Projectile $0F at X | +$0B | 1 | Variant index three through zero, descending until allocation fails. | `82:B6D6`, `82:B6FE` |
| Projectile $0F at X | +$0C | 2 | Body direct page copied into the newly occupied projectile record. | `82:B6C0` |
| Data bank $86 | $CBD5 | 8 | Four unsigned byte pairs indexed by twice the projectile variant. Relative (X,Y) after subtracting 32 from the second byte are (57,28), (57,-10), (45,28) and (45,-10) for indexes zero through three. | `82:B6E0`, `82:B6EC`, `82:B6F6` |
| Data bank $86 | $CBDD | 8 | Four adjacent words 20, 32, 14 and -8. Descending Y indexes four, two and zero give cumulative drop offsets from the original body of (14,-40), (46,-58), (66,-58). | `82:B806`, `82:B80E`, `82:B814`, `82:B818` |
| Low WRAM | $1F2C | 1 | Bit six reserves the scan. A preexisting reservation selects the sibling proposal. The common cleanup uses TRB to preserve other bits. | `82:B055`, `82:B05C`, `82:B3F7` |
| Attached component direct page | +$0C | 2 | Regular parent link consumed to read health, action state, hit reaction and the active byte. | `82:EAFF`, `82:EB41`, `82:EB6C`, `82:F37E`, `82:F3F4` |
| Middle component direct page | +$2B | 1 | Startup weapon gate on the middle component. Nonzero blocks the scan, but the contact tail still runs. | `82:EB54`, `82:EB56`, `82:EB77` |
| Regular $21 direct page | +$2C | 1 | Startup pulse increments in the displacement setup and is cleared on the next attack update. Small $1E tests it before changing selector. | `82:B081`, `82:B0B5`, `82:F42A`, `82:F43B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F935` | `6C FA` | `80` | `80:FA6C` | `80:D55A` | Word for regular actor $21. |
| `80:FA6D` | `11 AE 82` | encoded | `82:AE11` | `80:FA6C` | Long entry for both confirmed parameter bytes. |
| `82:AE16` | `1C AE` | `82` | `82:AE1C` | `82:AE13` | Offset zero, entrance. |
| `82:AE18` | `91 AF` | `82` | `82:AF91` | `82:AE13` | Offset two, combat. |
| `82:AE1A` | `42 B3` | `82` | `82:B342` | `82:AE13` | Offset four, defeat. |
| `82:AE21` | `29 AE` | `82` | `82:AE29` | `82:AE1E` | Zero, setup. |
| `82:AE23` | `C4 AE` | `82` | `82:AEC4` | `82:AE1E` | Two, camera threshold. |
| `82:AE25` | `54 AF` | `82` | `82:AF54` | `82:AE1E` | Four, rise. |
| `82:AE27` | `3C AF` | `82` | `82:AF3C` | `82:AE1E` | Six, wait for the camera to approach again. |
| `82:AE46` | `DB B7` | `82` | `82:B7DB` | `82:AE45` | Save working values. |
| `82:AE49` | `7D B6` | `82` | `82:B67D` | `82:AE48` | Create first small part. |
| `82:AE4C` | `06 B7` | `82` | `82:B706` | `82:AE4B` | Create middle part. |
| `82:AE4F` | `31 B7` | `82` | `82:B731` | `82:AE4E` | Create final small part. |
| `82:AEBF` | `0D B4` | `82` | `82:B40D` | `82:AEBE` | Initialize scroll shadow. |
| `82:AF55` | `59 B7` | `82` | `82:B759` | `82:AF54` | Move attached parts. |
| `82:AF58` | `2F B8` | `82` | `82:B82F` | `82:AF57` | Rise effect. |
| `82:B67E` | `D3 82 82` | encoded | `82:82D3` | `82:B67D` | First small allocation. |
| `82:B707` | `B9 82 82` | encoded | `82:82B9` | `82:B706` | Allocate one of sixteen 48-byte parts. |
| `82:B732` | `D3 82 82` | encoded | `82:82D3` | `82:B731` | Second small allocation. |
| `82:AFD4` | `FB AF` | `82` | `82:AFFB` | `82:AF99` | Offset zero, idle decision delay. |
| `82:AFD6` | `3B B1` | `82` | `82:B13B` | `82:AF99` | Offset two, moving window. |
| `82:AFD8` | `7B B0` | `82` | `82:B07B` | `82:AF99` | Offset four, positive horizontal displacement. |
| `82:AFDA` | `7B B0` | `82` | `82:B07B` | `82:AF99` | Offset six, negative horizontal displacement. |
| `82:AFDC` | `DE AF` | `82` | `82:AFDE` | `82:AF99` | Offset eight, projectile burst. |
| `82:AFE3` | `E7 AF` | `82` | `82:AFE7` | `82:AFE0` | Zero, request a burst. |
| `82:AFE5` | `F2 AF` | `82` | `82:AFF2` | `82:AFE0` | Two, wait for cooldown. |
| `82:AFA3` | `C1 B7` | `82` | `82:B7C1` | `82:AFA2` | Restore saved working values. |
| `82:AFA6` | `43 9B 84` | encoded | `84:9B43` | `82:AFA5` | Check weapon damage. |
| `82:AFB8` | `A2 B7` | `82` | `82:B7A2` | `82:AFB7` | Temporary flash. |
| `82:AFD1` | `03 9B 84` | encoded | `84:9B03` | `82:AFD0` | Body contact tail. |
| `82:AFF0` | `A5 B6` | `82` | `82:B6A5` | `82:AFEF` | Burst spawner. |
| `82:B007` | `6E 80 82` | encoded | `82:806E` | `82:B006` | Camera margin check. |
| `82:B028` | `86 90 84` | encoded | `84:9086` | `82:B027` | Draw for choice. |
| `82:B047` | `71 B0` | `82` | `82:B071` | `82:B046` | Repeat replacement. |
| `82:B062` | `71 B0` | `82` | `82:B071` | `82:B061` | Reservation replacement. |
| `82:B0B8` | `30 B6` | `82` | `82:B630` | `82:B0B7` | Periodic effect. |
| `82:B0E4` | `E1 B5` | `82` | `82:B5E1` | `82:B0E3` | Three-way direction gate. |
| `82:B618` | `97 A0 84` | encoded | `84:A097` | `82:B617` | Direction code helper. |
| `82:B1A6` | `B4 B1` | `82` | `82:B1B4` | `82:B148` | Zero, initialize edges. |
| `82:B1A8` | `F5 B1` | `82` | `82:B1F5` | `82:B148` | Two, set window registers. |
| `82:B1AA` | `24 B2` | `82` | `82:B224` | `82:B148` | Four, extend the bottom. |
| `82:B1AC` | `54 B2` | `82` | `82:B254` | `82:B148` | Six, widen. |
| `82:B1AE` | `8C B2` | `82` | `82:B28C` | `82:B148` | Eight, sweep. |
| `82:B1B0` | `07 B3` | `82` | `82:B307` | `82:B148` | Ten, hold. |
| `82:B1B2` | `1A B3` | `82` | `82:B31A` | `82:B148` | Twelve, close. |
| `82:B144` | `E3 B3` | `82` | `82:B3E3` | `82:B143` | Abort the scan on loss of its middle component. |
| `82:B1F3` | `19 B4` | `82` | `82:B419` | `82:B1F2` | Build edge buffers. |
| `82:B24B` | `1C B5` | `82` | `82:B51C` | `82:B24A` | Detect on the extension path. |
| `82:B336` | `E3 B3` | `82` | `82:B3E3` | `82:B335` | Normal scan exit. |
| `82:B524` | `8B B5` | `82` | `82:B58B` | `82:B523` | Upper direction limit. |
| `82:B527` | `B6 B5` | `82` | `82:B5B6` | `82:B526` | Lower direction limit. |
| `82:B359` | `E3 B3` | `82` | `82:B3E3` | `82:B358` | Release an interrupted scan at defeat. |
| `82:B394` | `00 B8` | `82` | `82:B800` | `82:B393` | Three drop requests. |
| `82:B397` | `98 83 82` | encoded | `82:8398` | `82:B396` | Clear the actor without linked-placement release. |
| `82:B6B8` | `58 83 82` | encoded | `82:8358` | `82:B6B7` | Scan eight $40-byte projectile records in [$1428,$1628). |
| `82:B822` | `7F A3 84` | encoded | `84:A37F` | `82:B821` | Drop table selector. |
| `80:F34A` | `8E F3` | `80` | `80:F38E` | `80:D358` | ID $0A in the $1628 pool. |
| `80:F38F` | `BD EA 82` | encoded | `82:EABD` | `80:F38E` | Middle component controller. |
| `82:EAC2` | `C8 EA` | `82` | `82:EAC8` | `82:EABF` | Initialize the component. |
| `82:EAC4` | `F7 EA` | `82` | `82:EAF7` | `82:EABF` | Track parent state. |
| `82:EAC6` | `83 EB` | `82` | `82:EB83` | `82:EABF` | Separate and retire. |
| `80:F407` | `DB F4` | `80` | `80:F4DB` | `80:D36F` | Small attachment $1C. |
| `80:F4DC` | `53 F3 82` | encoded | `82:F353` | `80:F4DB` | Small $1C controller. |
| `80:F40B` | `E1 F4` | `80` | `80:F4E1` | `80:D36F` | Small attachment $1E. |
| `80:F4E2` | `C9 F3 82` | encoded | `82:F3C9` | `80:F4E1` | Small $1E controller. |
| `82:F358` | `5E F3` | `82` | `82:F35E` | `82:F355` | Initialize. |
| `82:F35A` | `76 F3` | `82` | `82:F376` | `82:F355` | Read parent hit state and health. |
| `82:F35C` | `B4 F3` | `82` | `82:F3B4` | `82:F355` | Detached motion. |
| `82:F3CE` | `D4 F3` | `82` | `82:F3D4` | `82:F3CB` | Initialize. |
| `82:F3D0` | `EC F3` | `82` | `82:F3EC` | `82:F3CB` | Monitor parent activity. |
| `82:F3D2` | `5A F4` | `82` | `82:F45A` | `82:F3CB` | Clear slot. |
| `82:AE2D` | `AA CB` | `86` | `86:CBAA` | `82:AE2F` | Word immediate installed for the short-index rectangle reader. $84:9C4E/59 read the radii and $84:9C80/CE read the signed offsets. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:CB74` | `034B74` | `82:AE3A` | 14 | 1 | 1 | 14 | Two disabled seven-byte channel records copied to $00:0AA1. Scan entry enables their leading bytes. |
| `86:CB82` | `034B82` | `82:B15B` | 20 | 1 | 1 | 20 | Two indirect-HDMA templates for the all-zero word at +$17. Observed under forced zero previous choice only. |
| `86:CB96` | `034B96` | `82:B181` | 20 | 1 | 1 | 20 | Normal templates copied to $00:0B22, pointing to the two 225-byte edge buffers at $7F:D3FC and $7F:D4FB. |
| `86:CBAE` | `034BAE` | `82:B114` | 4 | 2 | 2 | 8 | Signed X displacements for attack six, indexed by player bit two and nonzero mode. The four controlled combinations use X=0,2,4,6. |
| `86:CBB6` | `034BB6` | `82:B033` | 12 | 1 | 1 | 12 | Proposal byte for two distance intervals and two RNG outcomes. The middle group of four uses a synthetic $81 marker. $82:B075 toggles the low index after rejection. |
| `86:CBC2` | `034BC2` | `82:B29A`, `82:B2AB` | 5 | 2 | 1 + 1 | 10 | Direction and duration in calls for the five timed sweeps. Detection can cut this sequence short. |
| `86:CBCC` | `034BCC` | `82:B29A` | 1 | 1 | 1 | 1 | Operand `86:CBC2`, first byte index 10. Negative direction sentinel. The duration byte after this offset is not consumed by the script. |
| `86:CBCD` | `034BCD` | `82:B6AC` | 8 | 1 | 1 | 8 | One draw before the allocation loop supplies the shared +$02 action of up to four projectile $0F records. |
| `86:CBD5` | `034BD5` | `82:B6E0` | 4 | 2 | 2 | 8 | Four descending X offsets. The word load includes the Y byte and AND discards it. |
| `86:CBD6` | `034BD6` | `82:B6EC` | 4 | 2 | 2 | 8 | Y offsets before subtracting 32. Word reads overlap the next X byte or, for index six, the first byte of the drop table. |
| `86:CBDD` | `034BDD` | `82:B806` | 3 | 2 | 2 | 6 | Cumulative X increments from Y=4,2,0 at the final defeat count. The next two words are also used by the Y reader. |
| `86:CBDF` | `034BDF` | `82:B80E` | 3 | 2 | 2 | 6 | Signed Y increments before subtracting 32 on each step. The verified range ends at $CBE4. |
| `86:CBE9` | `034BE9` | `82:B81C` | 3 | 1 | 1 | 3 | Three drop rows passed to $84:A37F in reverse order. No claim on $CBE5..CBE8. |
| `86:CBEC` | `034BEC` | `82:AEAD` | 3 | 2 | 2 | 6 | Lower bound at $1F28. Index two is a direct unplaced control between the observed word offsets zero and four. |
| `86:CBF2` | `034BF2` | `82:AEB3` | 3 | 2 | 2 | 6 | Upper bound at $1F2A, with the same artificial middle read. The last word also lies at the base of later, separately indexed data. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D556

Regular object dispatch after the byte-mode slot setup.

```asm
; Source    M   X   Instruction       Interpretation
80:D556   8   8   LDA $0A           ; Read the actor ID from the current $40-byte slot.
80:D558   8   8   ASL A             ; Double $21 to get $42.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; The bank $80 word at $F8F3 plus $42 selects the local bridge.
```

### 80:FA6C

Bridge the local slot call to bank $82.

```asm
; Source    M   X   Instruction       Interpretation
80:FA6C   8   8   JSL $82AE11       ; Run the actor with its slot as direct page.
80:FA70   8   8   RTS               ; Return to the regular loop. No operands depend on widths here.
```

### 82:AE11

Three outer phases indexed by even byte offsets.

```asm
; Source    M   X   Instruction       Interpretation
82:AE11   8   8   LDX $01           ; Load the primary phase in byte X.
82:AE13   8   8   JMP ($AE16,X)     ; Program-bank indirect jump through three consecutive words.
```

### 82:AE1C

Four entrance steps.

```asm
; Source    M   X   Instruction       Interpretation
82:AE1C   8   8   LDX $02           ; Index with the byte at +$02.
82:AE1E   8   8   JMP ($AE21,X)     ; The final word is a fallback wait before the approach resumes.
```

### 82:AE29

Initialize the body, stage the window descriptors and reserve three independent parts.

```asm
; Source    M   X   Instruction       Interpretation
82:AE29   8   8   PHB               ; Preserve DB around the block transfer.
82:AE2A   8   8   REP #$31          ; Word accumulator and indices with carry clear.
82:AE2C  16  16   LDA #$CBAA
82:AE2F  16  16   STA $20           ; Install $86:CBAA. The pellet test observes signed offsets (+53,+9) and radii (46,25) at $84:9C0E.
82:AE31  16  16   LDX #$CB74
82:AE34  16  16   LDY #$0AA1
82:AE37  16  16   LDA #$000D
82:AE3A  16  16   MVN $86,$00       ; Copy 14 control bytes from $86:CB74 to $00:0AA1. Both seven-byte channel records start inactive.
82:AE3D  16  16   LDA #$012C
82:AE40  16  16   STA $3B           ; Store word $012C. Combat later decrements only its low byte, initially 44.
82:AE42  16  16   SEP #$30
82:AE44   8   8   PLB               ; Restore the caller bank after MVN.
82:AE45   8   8   JSR $B7DB         ; Save the current 32-byte working range using the placement selector.
82:AE48   8   8   JSR $B67D         ; Create a small $1C part.
82:AE4B   8   8   JSR $B706         ; Create an ID $0A part from the $1628 pool.
82:AE4E   8   8   JSR $B731         ; Create a small $1E part.
82:AE51   8   8   LDA #$01
82:AE53   8   8   STA $0E           ; Set the local presentation flag.
82:AE55   8   8   STZ $11
82:AE57   8   8   LDA #$04
82:AE59   8   8   STA $26           ; Contact damage four.
82:AE5B   8   8   LDA #$40
82:AE5D   8   8   STA $27           ; Health starts at 64.
82:AE5F   8   8   STA $29           ; The independent action gate at +$29 also starts at 64.
82:AE61   8   8   LDA #$07
82:AE63   8   8   STA $28           ; Initial response index seven.
82:AE65   8   8   STZ $2C           ; Reset the local handoff flag.
82:AE67   8   8   STZ $3A           ; Reset the scan detection latch.
82:AE69   8   8   STZ $2A           ; Clear the pending hit restoration.
82:AE6B   8   8   STZ $19           ; Clear the repetition counter.
82:AE6D   8   8   LDA #$FF
82:AE6F   8   8   STA $18           ; No previous attack.
82:AE71   8   8   LDA $0B
82:AE73   8   8   BMI $82:AE7A      ; Bit seven requests the staged entrance used by both placements.
82:AE75   8   8   LDA #$02
82:AE77   8   8   STA $01           ; Otherwise select combat immediately.
82:AE79   8   8   RTL
```

### 82:AE7A

High-bit entrance displaces all three children by 80 pixels and loads two vertical reference words.

```asm
; Source    M   X   Instruction       Interpretation
82:AE7A   8   8   LDA #$02
82:AE7C   8   8   STA $02           ; Select the approach check.
82:AE7E   8   8   STA $0BA1         ; Publish value two in the shared hold byte.
82:AE81   8   8   REP #$31          ; Widen both registers and clear carry before the first addition.
82:AE83  16  16   LDX $1A
82:AE85  16  16   LDA $0008,X
82:AE88  16  16   ADC #$0050
82:AE8B  16  16   STA $0008,X       ; Lower small $1C.
82:AE8E  16  16   LDX $1C
82:AE90  16  16   LDA $0008,X
82:AE93  16  16   CLC
82:AE94  16  16   ADC #$0050
82:AE97  16  16   STA $0008,X       ; Lower the $0A part.
82:AE9A  16  16   LDX $0F
82:AE9C  16  16   LDA $0008,X
82:AE9F  16  16   CLC
82:AEA0  16  16   ADC #$0050
82:AEA3  16  16   STA $0008,X       ; Lower small $1E.
82:AEA6  16  16   LDA $0B
82:AEA8  16  16   AND #$007F        ; Mask off the high bit. Double the remaining index to address words.
82:AEAB  16  16   ASL A
82:AEAC  16  16   TAX
82:AEAD  16  16   LDA $CBEC,X       ; The two confirmed selectors read $86:CBEC and $86:CBF0, both 600.
82:AEB0  16  16   STA $1F28         ; Store the first reference.
82:AEB3  16  16   LDA $CBF2,X       ; The second table starts at $86:CBF2, yielding 671 for either placement.
82:AEB6  16  16   STA $1F2A         ; Store the second reference.
82:AEB9  16  16   LDA #$0050
82:AEBC  16  16   STA $34           ; The offset integer word starts at 80.
82:AEBE  16  16   JSR $B40D         ; Set the scroll shadow from the camera and offset.
82:AEC1  16  16   SEP #$30          ; Restore byte widths.
82:AEC3   8   8   RTL
```

### 82:AEC4

Refresh the scroll offset and check the outer threshold first.

```asm
; Source    M   X   Instruction       Interpretation
82:AEC4   8   8   REP #$20
82:AEC6  16   8   JSR $B40D         ; The helper expects word A and does not use X.
82:AEC9  16   8   LDA $05
82:AECB  16   8   CLC
82:AECC  16   8   ADC #$FEE0        ; Compute body X minus 288 modulo 65536.
82:AECF  16   8   CMP $1E4D
82:AED2  16   8   BCC $82:AEDE      ; Only camera left strictly above this threshold reaches the inner check.
82:AED4  16   8   LDX #$00
82:AED6  16   8   STX $0BA1         ; Clear the hold when the camera is too far left.
82:AED9  16   8   LDX #$06
82:AEDB  16   8   STX $02           ; Select entrance step six using byte X.
82:AEDD  16   8   RTL               ; Return with word A. The regular scanner sets widths on the next slot.
```

### 82:AEDE

Lock the camera only after it crosses body X minus 256.

```asm
; Source    M   X   Instruction       Interpretation
82:AEDE  16   8   LDA $05
82:AEE0  16   8   CLC
82:AEE1  16   8   ADC #$FF00
82:AEE4  16   8   CMP $1E4D
82:AEE7  16   8   BCS $82:AF3B      ; Equality still waits. The early branch leaves A at word width.
82:AEE9  16   8   LDA $1E5E
82:AEEC  16   8   STA $7FD61A       ; Save the left bound.
82:AEF0  16   8   LDA $1E60
82:AEF3  16   8   STA $7FD61C       ; Save the right origin.
82:AEF7  16   8   LDA $1E68
82:AEFA  16   8   STA $7FD61E       ; Save the upper bound.
82:AEFE  16   8   LDA $1E6E
82:AF01  16   8   STA $7FD620       ; Save the bottom origin.
82:AF05  16   8   LDA $05
82:AF07  16   8   CLC
82:AF08  16   8   ADC #$FF60
82:AF0B  16   8   STA $1E5E         ; Set left bound to body X minus 160.
82:AF0E  16   8   LDA $05
82:AF10  16   8   CLC
82:AF11  16   8   ADC #$FF70
82:AF14  16   8   STA $1E60         ; Set right origin to body X minus 144.
82:AF17  16   8   LDA $08
82:AF19  16   8   CLC
82:AF1A  16   8   ADC #$FF30
82:AF1D  16   8   STA $1E68         ; Set top to body Y minus 208.
82:AF20  16   8   LDA $08
82:AF22  16   8   CLC
82:AF23  16   8   ADC #$FF80
82:AF26  16   8   STA $1E6E         ; Set lower origin to body Y minus 128.
82:AF29  16   8   SEP #$20
82:AF2B   8   8   LDA #$04
82:AF2D   8   8   STA $02           ; Advance to rise step four.
82:AF2F   8   8   LDA #$3C
82:AF31   8   8   JSL $84A333       ; Request a 60-unit shake.
82:AF35   8   8   LDA #$30
82:AF37   8   8   JSL $8088A2       ; Issue the entrance command.
```

### 82:AF3B

Return from the approach step.

```asm
; Source    M   X   Instruction       Interpretation
82:AF3B   8   8   RTL               ; RTL accepts the waiting word-A route and the byte-A lock route.
```

### 82:AF3C

Return from the far-left wait.

```asm
; Source    M   X   Instruction       Interpretation
82:AF3C   8   8   REP #$21
82:AF3E  16   8   LDA $05
82:AF40  16   8   ADC #$FEE0
82:AF43  16   8   CMP $1E4D         ; Compare body X minus 288 with camera left.
82:AF46  16   8   SEP #$20
82:AF48   8   8   BCS $82:AF53      ; At equality or below threshold keep waiting.
82:AF4A   8   8   LDA #$02
82:AF4C   8   8   STA $02           ; Otherwise reenter approach step two.
82:AF4E   8   8   LDA #$02
82:AF50   8   8   STA $0BA1         ; Reassert the hold byte.
82:AF53   8   8   RTL
```

### 82:AF54

Rise in 1/256 pixel units and change to combat when the high byte becomes negative.

```asm
; Source    M   X   Instruction       Interpretation
82:AF54   8   8   JSR $B759         ; Move three linked parts before updating the body offset.
82:AF57   8   8   JSR $B82F         ; Try a periodic small effect.
82:AF5A   8   8   REP #$20
82:AF5C  16   8   LDA $33
82:AF5E  16   8   SEC
82:AF5F  16   8   SBC #$0108
82:AF62  16   8   STA $33           ; Subtract $0108, or 1.03125 pixels, from the fractional and low integer bytes.
82:AF64  16   8   SEP #$20
82:AF66   8   8   LDA $35
82:AF68   8   8   SBC #$00
82:AF6A   8   8   STA $35           ; Propagate borrow into the high byte.
82:AF6C   8   8   BPL $82:AF8B      ; Keep the entrance active for zero and positive offsets.
82:AF6E   8   8   REP #$10
82:AF70   8  16   LDX $1A
82:AF72   8  16   LDA $08
82:AF74   8  16   CLC
82:AF75   8  16   ADC #$08
82:AF77   8  16   STA $0008,X       ; Snap the first part Y low byte to body Y low plus eight.
82:AF7A   8  16   LDX $1C
82:AF7C   8  16   STZ $002B,X       ; Clear the $0A child field at +$2B.
82:AF7F   8  16   SEP #$10
82:AF81   8   8   LDA #$02
82:AF83   8   8   STA $01           ; Enter combat.
82:AF85   8   8   STZ $02           ; Reset the action byte to zero.
82:AF87   8   8   STZ $0BA1         ; Release the hold.
82:AF8A   8   8   RTL
```

### 82:AF8B

Ongoing rise updates the scroll shadow.

```asm
; Source    M   X   Instruction       Interpretation
82:AF8B   8   8   REP #$20
82:AF8D  16   8   JSR $B40D         ; Compute the integer offset before returning with word A.
82:AF90  16   8   RTL
```

### 82:B40D

Shared entrance scroll computation. Both callers use word A, with either index width.

```asm
; Source    M   X   Instruction       Interpretation
82:B40D  16   8   LDA $1E50
82:B410  16   8   SEC
82:B411  16   8   SBC $34           ; Subtract the remaining rise offset from camera Y.
82:B413  16   8   STA $00C4         ; Store the scroll shadow without changing the body position.
82:B416  16   8   RTS
```

### 82:B67D

Allocate a small part. The shared helper returns with a word index.

```asm
; Source    M   X   Instruction       Interpretation
82:B67D   8   8   JSL $8282D3       ; The $1928 pool has 31 records at stride $20. The caller proceeds without a failure branch.
```

### 82:B681

Initialize small part $1C and store both directions of the link.

```asm
; Source    M   X   Instruction       Interpretation
82:B681   8  16   INC $0000,X       ; Activate the indexed record immediately.
82:B684   8  16   LDA #$1C
82:B686   8  16   STA $000A,X       ; Assign small actor $1C.
82:B689   8  16   STX $1A           ; Save its word address in the parent.
82:B68B   8  16   REP #$21
82:B68D  16  16   TDC
82:B68E  16  16   STA $000C,X       ; Copy the parent direct page to the child.
82:B691  16  16   LDA $05
82:B693  16  16   ADC #$0032
82:B696  16  16   STA $0005,X       ; Integer X is body X plus 50.
82:B699  16  16   LDA $08
82:B69B  16  16   CLC
82:B69C  16  16   ADC #$0008
82:B69F  16  16   STA $0008,X       ; Integer Y is body Y plus eight.
82:B6A2  16  16   SEP #$30          ; Restore byte widths.
82:B6A4   8   8   RTS
```

### 82:B706

Allocate a middle part from a separate pool.

```asm
; Source    M   X   Instruction       Interpretation
82:B706   8   8   JSL $8282B9       ; Search $1628 through $18F8 at stride $30. The next instruction assumes success.
```

### 82:B70A

Attach ID $0A from the 48-byte pool.

```asm
; Source    M   X   Instruction       Interpretation
82:B70A   8  16   INC $0000,X       ; Activate the indexed record.
82:B70D   8  16   LDA #$0A
82:B70F   8  16   STA $000A,X       ; Write ID $0A.
82:B712   8  16   STA $002B,X       ; Set the local startup field to the same value.
82:B715   8  16   STX $1C           ; Save its address in the parent.
82:B717   8  16   REP #$21
82:B719  16  16   TDC
82:B71A  16  16   STA $000C,X       ; Install parent back-reference.
82:B71D  16  16   LDA $05
82:B71F  16  16   ADC #$000E
82:B722  16  16   STA $0005,X       ; Copy integer X plus 14.
82:B725  16  16   LDA $08
82:B727  16  16   CLC
82:B728  16  16   ADC #$FFEF
82:B72B  16  16   STA $0008,X       ; Copy integer Y minus 17.
82:B72E  16  16   SEP #$30          ; Restore both widths.
82:B730   8   8   RTS
```

### 82:B731

Reserve another small record.

```asm
; Source    M   X   Instruction       Interpretation
82:B731   8   8   JSL $8282D3       ; Search the same pool as small $1C, also without testing the returned flag.
```

### 82:B735

Link the final small $1E part.

```asm
; Source    M   X   Instruction       Interpretation
82:B735   8  16   INC $0000,X       ; Mark the record active.
82:B738   8  16   LDA #$1E
82:B73A   8  16   STA $000A,X       ; Assign small ID $1E.
82:B73D   8  16   STX $0F           ; Save its word address at the unaligned offset $0F.
82:B73F   8  16   REP #$21
82:B741  16  16   TDC
82:B742  16  16   STA $000C,X       ; Store the parent direct page in the child.
82:B745  16  16   LDA $05
82:B747  16  16   ADC #$0000
82:B74A  16  16   STA $0005,X       ; Copy integer X.
82:B74D  16  16   LDA $08
82:B74F  16  16   CLC
82:B750  16  16   ADC #$0004
82:B753  16  16   STA $0008,X       ; Copy integer Y plus four.
82:B756  16  16   SEP #$30          ; Restore both widths.
82:B758   8   8   RTS
```

### 82:B759

Rise adjustment for the first small part.

```asm
; Source    M   X   Instruction       Interpretation
82:B759   8   8   REP #$30          ; Widen the accumulator and index.
82:B75B  16  16   LDX $1A           ; Load the current part word pointer from +$1A.
82:B75D  16  16   LDA $0007,X
82:B760  16  16   SEC
82:B761  16  16   SBC #$0108
82:B764  16  16   STA $0007,X       ; Write the fraction and low Y byte after subtracting $0108.
82:B767  16  16   SEP #$30          ; SEP #$30 also narrows X. Its upper byte is cleared before the following indexed read.
82:B769   8   8   LDA $0009,X       ; Read +$09 relative to the truncated index, not the original 16-bit slot address.
82:B76C   8   8   SBC #$00          ; Apply the borrow from the lower subtraction.
82:B76E   8   8   STA $0009,X       ; Write through the same byte index.
```

### 82:B771

Rise adjustment for the middle part.

```asm
; Source    M   X   Instruction       Interpretation
82:B771   8   8   REP #$30          ; Widen the accumulator and index.
82:B773  16  16   LDX $1C           ; Load the current part word pointer from +$1C.
82:B775  16  16   LDA $0007,X
82:B778  16  16   SEC
82:B779  16  16   SBC #$0108
82:B77C  16  16   STA $0007,X       ; Write the fraction and low Y byte after subtracting $0108.
82:B77F  16  16   SEP #$30          ; SEP #$30 also narrows X. Its upper byte is cleared before the following indexed read.
82:B781   8   8   LDA $0009,X       ; Read +$09 relative to the truncated index, not the original 16-bit slot address.
82:B784   8   8   SBC #$00          ; Apply the borrow from the lower subtraction.
82:B786   8   8   STA $0009,X       ; Write through the same byte index.
```

### 82:B789

Rise adjustment for the second small part.

```asm
; Source    M   X   Instruction       Interpretation
82:B789   8   8   REP #$30          ; Widen the accumulator and index.
82:B78B  16  16   LDX $0F           ; Load the current part word pointer from +$0F.
82:B78D  16  16   LDA $0007,X
82:B790  16  16   SEC
82:B791  16  16   SBC #$0108
82:B794  16  16   STA $0007,X       ; Write the fraction and low Y byte after subtracting $0108.
82:B797  16  16   SEP #$30          ; SEP #$30 also narrows X. Its upper byte is cleared before the following indexed read.
82:B799   8   8   LDA $0009,X       ; Read +$09 relative to the truncated index, not the original 16-bit slot address.
82:B79C   8   8   SBC #$00          ; Apply the borrow from the lower subtraction.
82:B79E   8   8   STA $0009,X       ; Write through the same byte index.
```

### 82:B7A1

Return to body rise.

```asm
; Source    M   X   Instruction       Interpretation
82:B7A1   8   8   RTS               ; The caller next updates its own offset.
```

### 82:B82F

Attempt a small effect on every fourth global tick.

```asm
; Source    M   X   Instruction       Interpretation
82:B82F   8   8   LDA $0B9C
82:B832   8   8   AND #$03
82:B834   8   8   BNE $82:B85F      ; Only counter values with both low bits clear proceed.
82:B836   8   8   JSL $8282D3       ; Request a small slot, returning word X.
```

### 82:B83A

Unlike the startup parts this effect checks allocation success.

```asm
; Source    M   X   Instruction       Interpretation
82:B83A   8  16   BNE $82:B85D      ; No slot skips all child writes and the random draw.
82:B83C   8  16   INC $0000,X       ; Activate this slot.
82:B83F   8  16   LDA #$20
82:B841   8  16   STA $000A,X       ; Use small ID $20.
82:B844   8  16   REP #$21
82:B846  16  16   LDA $08
82:B848  16  16   ADC #$0030
82:B84B  16  16   STA $0008,X       ; Spawn at body Y plus 48.
82:B84E  16  16   JSL $849086       ; The random helper preserves word A and X for this call.
82:B852  16  16   AND #$003F        ; Use only the low six bits.
82:B855  16  16   CLC
82:B856  16  16   ADC $05
82:B858  16  16   STA $0005,X       ; Set X in the range body X through body X plus 63.
82:B85B  16  16   SEP #$20
82:B85D   8  16   SEP #$10          ; Restore byte indices.
```

### 82:B85F

Shared rise-effect return.

```asm
; Source    M   X   Instruction       Interpretation
82:B85F   8   8   RTS               ; The global tick gate can return directly.
```

### 82:B7DB

Save sixteen working words on admission.

```asm
; Source    M   X   Instruction       Interpretation
82:B7DB   8   8   JSR $B7F2         ; Derive the final byte offset from the low placement bits.
82:B7DE   8   8   REP #$20
82:B7E0  16   8   LDY #$1E          ; Y is still byte-sized, starting at 30.
82:B7E2  16   8   LDA $0320,Y
82:B7E5  16   8   STA $7FD5FA,X     ; Copy from $0320 + Y into the bank $7F backup range.
82:B7E9  16   8   DEX
82:B7EA  16   8   DEX
82:B7EB  16   8   DEY
82:B7EC  16   8   DEY
82:B7ED  16   8   BPL $82:B7E2      ; Decrease both offsets by two until Y underflows.
82:B7EF  16   8   SEP #$20          ; Restore byte A.
82:B7F1   8   8   RTS
```

### 82:B7F2

Compute a byte-sized end index for the working range.

```asm
; Source    M   X   Instruction       Interpretation
82:B7F2   8   8   LDA $0B
82:B7F4   8   8   AND #$7F          ; Clear the high entrance flag.
82:B7F6   8   8   ASL A             ; Five byte shifts scale the masked value by 32 modulo 256.
82:B7F7   8   8   ASL A
82:B7F8   8   8   ASL A
82:B7F9   8   8   ASL A
82:B7FA   8   8   ASL A
82:B7FB   8   8   CLC
82:B7FC   8   8   ADC #$1E          ; Add 30 to select the last of sixteen words.
82:B7FE   8   8   TAX               ; Offsets are $1E for $80 and $5E for $82.
82:B7FF   8   8   RTS
```

### 82:AF91

Step the selected attack before testing weapon overlap.

```asm
; Source    M   X   Instruction       Interpretation
82:AF91   8   8   DEC $3B           ; Only the low byte of the $012C entrance word counts down in combat.
82:AF93   8   8   BPL $82:AF97      ; Nonnegative byte values are retained.
82:AF95   8   8   STZ $3B           ; Clamp negative results back to zero.
82:AF97   8   8   LDX $02
82:AF99   8   8   JSR ($AFD4,X)     ; Call one of five local attack handlers.
82:AF9C   8   8   LDA $2A
82:AF9E   8   8   BEQ $82:AFA5      ; If no pending restoration, proceed to the weapon check.
82:AFA0   8   8   STZ $2A           ; Consume the one-update flag.
82:AFA2   8   8   JSR $B7C1         ; Restore the saved working values before checking another hit.
82:AFA5   8   8   JSL $849B43       ; Scan weapons after the action.
82:AFA9   8   8   BEQ $82:AFC4      ; Zero bypasses the hit reaction.
82:AFAB   8   8   BMI $82:AFBC      ; A negative result switches to defeat.
82:AFAD   8   8   INC $2A           ; Set up restoration on the next update.
82:AFAF   8   8   LDA #$0A
82:AFB1   8   8   STA $3D           ; Ten-count response timer is decremented again in this update.
82:AFB3   8   8   LDA #$05
82:AFB5   8   8   STA $28           ; Select response index five.
82:AFB7   8   8   JSR $B7A2         ; Run the temporary flash transfer.
82:AFBA   8   8   BRA $82:AFC4      ; Join the response timer.
```

### 82:AFBC

Defeat transition and common post-hit tail.

```asm
; Source    M   X   Instruction       Interpretation
82:AFBC   8   8   LDA #$04
82:AFBE   8   8   STA $01           ; Select outer offset four for subsequent updates.
82:AFC0   8   8   STZ $03           ; Reset the substep while retaining the current action byte.
82:AFC2   8   8   STZ $27           ; Clear health.
82:AFC4   8   8   LDA $3D
82:AFC6   8   8   BEQ $82:AFD0      ; No countdown skips directly to contact.
82:AFC8   8   8   DEC $3D           ; Count down immediately, leaving nine on the first accepted nonlethal hit.
82:AFCA   8   8   BNE $82:AFD0      ; Wait for expiry before returning to response index one.
82:AFCC   8   8   LDA #$01
82:AFCE   8   8   STA $28           ; Restore index one, distinct from initial index seven.
82:AFD0   8   8   JML $849B03       ; Tail-call the shared contact pass.
```

### 82:AFDE

Projectile action uses a two-entry secondary table.

```asm
; Source    M   X   Instruction       Interpretation
82:AFDE   8   8   LDX $03
82:AFE0   8   8   JMP ($AFE3,X)     ; Choose start or recovery by even substep.
```

### 82:AFE7

Start the burst and initialize its delay before allocating.

```asm
; Source    M   X   Instruction       Interpretation
82:AFE7   8   8   LDA #$02
82:AFE9   8   8   STA $03           ; Select the waiting step.
82:AFEB   8   8   LDA #$FF
82:AFED   8   8   STA $16           ; Set a 255-update cooldown.
82:AFEF   8   8   JMP $B6A5         ; Tail-call the four-attempt spawner.
```

### 82:AFF2

Projectile cooldown.

```asm
; Source    M   X   Instruction       Interpretation
82:AFF2   8   8   DEC $16
82:AFF4   8   8   BNE $82:AFFA      ; Nonzero keeps waiting.
82:AFF6   8   8   STZ $02           ; Return to the idle decision action.
82:AFF8   8   8   STZ $03           ; Clear the step as well.
82:AFFA   8   8   RTS
```

### 82:AFFB

Arm the idle wait without spending an update yet.

```asm
; Source    M   X   Instruction       Interpretation
82:AFFB   8   8   LDX $03
82:AFFD   8   8   BNE $82:B006      ; A nonzero step enters the camera-gated countdown.
82:AFFF   8   8   INC $03           ; Mark the idle timer active.
82:B001   8   8   LDA #$14
82:B003   8   8   STA $16           ; Load 20.
82:B005   8   8   RTS
```

### 82:B006

Only idle checks camera margins before counting down.

```asm
; Source    M   X   Instruction       Interpretation
82:B006   8   8   JSL $82806E       ; Call the extended camera test.
82:B00A   8   8   BCC $82:B00D      ; Carry clear permits decrement. Outside returns without removing the body.
82:B00C   8   8   RTS
```

### 82:B00D

Build a two-choice index from parameter, player X and a two-bit draw.

```asm
; Source    M   X   Instruction       Interpretation
82:B00D   8   8   DEC $16
82:B00F   8   8   BNE $82:B070      ; A nonzero timer skips selection.
82:B011   8   8   REP #$21
82:B013  16   8   LDA $0B
82:B015  16   8   AND #$0003        ; Keep two low parameter bits, then scale by four. The placed variants select offsets zero and eight.
82:B018  16   8   ASL A
82:B019  16   8   ASL A
82:B01A  16   8   TAX
82:B01B  16   8   LDA $05
82:B01D  16   8   ADC #$FFC0        ; Compute body X minus 64. The preceding two shifts of a value at most three leave carry clear.
82:B020  16   8   CMP $0BAD
82:B023  16   8   BCC $82:B027      ; Player X strictly greater than body X minus 64 keeps the first pair. Equality or a smaller coordinate adds two.
82:B025  16   8   INX
82:B026  16   8   INX
82:B027  16   8   JSL $849086       ; Take one draw from the shared generator.
82:B02B  16   8   AND #$0003
82:B02E  16   8   BEQ $82:B031      ; Low two bits zero select the first byte. Otherwise increment X to select the second.
82:B030  16   8   INX
82:B031  16   8   SEP #$20
82:B033   8   8   LDA $CBB6,X       ; Read the DB-relative byte at $86:CBB6 + X.
82:B036   8   8   STA $02           ; Record the proposed action.
82:B038   8   8   STZ $03           ; Reset the secondary step.
82:B03A   8   8   CMP $18
82:B03C   8   8   BNE $82:B049      ; A changed proposal clears the repeat counter.
82:B03E   8   8   INC $19           ; Count consecutive reuses.
82:B040   8   8   LDA $19
82:B042   8   8   CMP #$02
82:B044   8   8   BCC $82:B04B      ; One repeat is allowed.
82:B046   8   8   JSR $B071         ; On the third identical proposal switch to the sibling byte without another draw.
82:B049   8   8   STZ $19           ; Restart repetition tracking.
82:B04B   8   8   LDA $02
82:B04D   8   8   CMP #$02
82:B04F   8   8   BNE $82:B064      ; Only action two needs the window reservation.
82:B051   8   8   LDA $29
82:B053   8   8   BEQ $82:B061      ; An unavailable middle part forces the sibling.
82:B055   8   8   BIT $1F2C         ; BIT tests global mask bit six via V.
82:B058   8   8   BVS $82:B061      ; An existing reservation also forces the sibling.
82:B05A   8   8   LDA #$40
82:B05C   8   8   TSB $1F2C         ; Set bit six before the detection override. The demonstrated second decision keeps this bit despite changing the actual attack to six.
82:B05F   8   8   BRA $82:B064      ; Proceed to the final override.
```

### 82:B061

A prior window detection can override a table result.

```asm
; Source    M   X   Instruction       Interpretation
82:B061   8   8   JSR $B071         ; The failed reservation uses the alternate byte.
82:B064   8   8   LDA $3A
82:B066   8   8   BEQ $82:B06C      ; A zero latch accepts the current choice.
82:B068   8   8   LDA #$06
82:B06A   8   8   STA $02           ; A nonzero latch forces action six after the reservation check.
82:B06C   8   8   LDA $02
82:B06E   8   8   STA $18           ; Remember the final action, including overrides.
82:B070   8   8   RTS
```

### 82:B071

Flip the low index bit to select the other byte of the current pair.

```asm
; Source    M   X   Instruction       Interpretation
82:B071   8   8   TXA
82:B072   8   8   EOR #$01          ; Toggle only bit zero.
82:B074   8   8   TAX
82:B075   8   8   LDA $CBB6,X       ; Read the sibling from the same row.
82:B078   8   8   STA $02           ; Overwrite the proposal without a fresh draw.
82:B07A   8   8   RTS
```

### 82:B07B

Start either horizontal displacement action.

```asm
; Source    M   X   Instruction       Interpretation
82:B07B   8   8   LDX $03
82:B07D   8   8   BNE $82:B0B5      ; A nonzero substep continues the active attack.
82:B07F   8   8   INC $03
82:B081   8   8   INC $2C           ; Pulse the child startup flag.
82:B083   8   8   LDA #$78
82:B085   8   8   STA $16           ; Set action duration to 120.
82:B087   8   8   STA $1F           ; Set the default mode byte to the same value.
82:B089   8   8   STZ $36           ; Clear the optional link low byte.
82:B08B   8   8   STZ $37           ; Clear its high byte too.
82:B08D   8   8   LDA $02
82:B08F   8   8   CMP #$06
82:B091   8   8   BNE $82:B0B4      ; Offset four skips the mode draw.
82:B093   8   8   STZ $0000         ; Default to a zero mask.
82:B096   8   8   LDA $3A
82:B098   8   8   BNE $82:B09F      ; A latched scan keeps the zero mask.
82:B09A   8   8   LDA #$03
82:B09C   8   8   STA $0000         ; Otherwise allow the low two random bits.
82:B09F   8   8   STZ $3A           ; Consume the detection flag.
82:B0A1   8   8   JSL $849086       ; Consume a draw even with a zero mask.
82:B0A5   8   8   AND $0000
82:B0A8   8   8   STA $1F           ; Store the masked mode for action six.
82:B0AA   8   8   BNE $82:B0B4      ; Nonzero mode is final.
82:B0AC   8   8   LDA $3B
82:B0AE   8   8   BNE $82:B0B2      ; During the initial combat timer, replace zero with one.
82:B0B0   8   8   BEQ $82:B0B4      ; After expiry zero may remain.
82:B0B2   8   8   INC $1F           ; Force the nonzero mode.
82:B0B4   8   8   RTS
```

### 82:B0B5

Run periodic effects, then spend the displacement timer.

```asm
; Source    M   X   Instruction       Interpretation
82:B0B5   8   8   STZ $2C           ; End the child startup pulse.
82:B0B7   8   8   JSR $B630         ; Try a periodic small actor before testing the timer.
82:B0BA   8   8   LDA $0B9C
82:B0BD   8   8   AND #$1F
82:B0BF   8   8   BNE $82:B0CF      ; Only every 32 global ticks reach the command path.
82:B0C1   8   8   LDA #$31
82:B0C3   8   8   LDX $02
82:B0C5   8   8   CPX #$06
82:B0C7   8   8   BNE $82:B0CB      ; The two action offsets choose different commands.
82:B0C9   8   8   LDA #$32
82:B0CB   8   8   JSL $8088A2       ; Request the selected command.
82:B0CF   8   8   DEC $16
82:B0D1   8   8   BNE $82:B0E3      ; A nonzero timer allows the positional tests.
82:B0D3   8   8   REP #$10          ; Widen the optional child pointer on timeout or early cancellation.
82:B0D5   8  16   LDX $36
82:B0D7   8  16   BEQ $82:B0DC      ; Skip the child notification when the link is zero.
82:B0D9   8  16   INC $000B,X       ; Increment the linked parameter if present.
82:B0DC   8  16   SEP #$10
82:B0DE   8   8   STZ $02           ; Return to idle.
82:B0E0   8   8   STZ $03           ; Reset the substep.
82:B0E2   8   8   RTS
```

### 82:B0E3

Only a positive directional test applies displacement.

```asm
; Source    M   X   Instruction       Interpretation
82:B0E3   8   8   JSR $B5E1         ; Get zero, one or $FF from the player test.
82:B0E6   8   8   BEQ $82:B0E2      ; Zero returns without moving the player.
82:B0E8   8   8   BMI $82:B0D3      ; The negative result exits the action early.
82:B0EA   8   8   REP #$10          ; Use a word index for the fixed-point displacement.
82:B0EC   8  16   LDA $02
82:B0EE   8  16   CMP #$06
82:B0F0   8  16   BEQ $82:B101      ; Offset six chooses the negative table.
82:B0F2   8  16   LDY #$0200        ; Offset four defaults to +512 subpixels.
82:B0F5   8  16   LDA $0BD3
82:B0F8   8  16   BIT #$04
82:B0FA   8  16   BEQ $82:B117      ; A clear player flag bit two retains that value.
82:B0FC   8  16   LDY #$01C0        ; Otherwise use +448.
82:B0FF   8  16   BRA $82:B117      ; Join the player position update.
```

### 82:B101

Apply a signed 16-bit adjustment to the 24-bit player position.

```asm
; Source    M   X   Instruction       Interpretation
82:B101   8  16   LDX #$0000
82:B104   8  16   LDA $0BD3
82:B107   8  16   BIT #$04
82:B109   8  16   BEQ $82:B10E      ; Bit two of $0BD3 chooses the second pair of signed words.
82:B10B   8  16   LDX #$0004
82:B10E   8  16   LDA $1F
82:B110   8  16   BEQ $82:B114      ; Mode zero keeps the first word in that pair.
82:B112   8  16   INX
82:B113   8  16   INX
82:B114   8  16   LDY $CBAE,X       ; Read -1024 or -512 with bit two clear, -768 or -320 with it set.
82:B117   8  16   STY $1A           ; Store the displacement at the former first child pointer.
82:B119   8  16   SEP #$10          ; Restore byte indices.
82:B11B   8   8   REP #$21
82:B11D  16   8   LDA $0BAC
82:B120  16   8   ADC $1A
82:B122  16   8   STA $0BAC         ; Update the fraction and low integer X byte directly.
82:B125  16   8   SEP #$20
82:B127   8   8   STZ $0000
82:B12A   8   8   LDA $1B
82:B12C   8   8   BPL $82:B131      ; Nonnegative speed has high extension zero.
82:B12E   8   8   DEC $0000         ; Negative speed gets sign extension $FF.
82:B131   8   8   LDA $0BAE
82:B134   8   8   ADC $0000         ; Preserve carry from the low-word addition.
82:B137   8   8   STA $0BAE         ; Write the high coordinate byte.
82:B13A   8   8   RTS
```

### 82:B5E1

Block the positional effect for two status bytes or an out-of-range direction.

```asm
; Source    M   X   Instruction       Interpretation
82:B5E1   8   8   REP #$21
82:B5E3  16   8   LDX $0C32
82:B5E6  16   8   BNE $82:B626      ; Nonzero $0C32 returns zero.
82:B5E8  16   8   LDX $1F0C
82:B5EB  16   8   BNE $82:B626      ; Nonzero $1F0C does the same.
82:B5ED  16   8   LDA $05
82:B5EF  16   8   ADC #$FF60
82:B5F2  16   8   CMP $0BAD
82:B5F5  16   8   BCS $82:B62B      ; Player X at or left of body X minus 160 returns $FF and ends the action.
82:B5F7  16   8   LDA $05
82:B5F9  16   8   CLC
82:B5FA  16   8   ADC #$0010
82:B5FD  16   8   STA $0000         ; First X is body X plus 16.
82:B600  16   8   LDA $08
82:B602  16   8   CLC
82:B603  16   8   ADC #$0009
82:B606  16   8   STA $0002         ; First Y is body Y plus nine.
82:B609  16   8   LDA $0BAD
82:B60C  16   8   STA $0004         ; Second X is the player.
82:B60F  16   8   LDA $0BB0
82:B612  16   8   STA $0006         ; Second Y is the player.
82:B615  16   8   SEP #$20
82:B617   8   8   JSL $84A097       ; Compute the direction code between the two points.
82:B61B   8   8   CMP #$1C
82:B61D   8   8   BCS $82:B626      ; Reject values at least $1C.
82:B61F   8   8   CMP #$15
82:B621   8   8   BCC $82:B626      ; Reject values below $15. Only $15..$1B inclusive return one.
82:B623   8   8   LDA #$01
82:B625   8   8   RTS
```

### 82:B626

Inactive displacement return.

```asm
; Source    M   X   Instruction       Interpretation
82:B626  16   8   SEP #$20          ; Normalize byte A on status and directional exits.
82:B628   8   8   LDA #$00          ; Zero leaves the action timer running.
82:B62A   8   8   RTS
```

### 82:B62B

Cancel on excessive horizontal separation.

```asm
; Source    M   X   Instruction       Interpretation
82:B62B  16   8   SEP #$20
82:B62D   8   8   LDA #$FF          ; The negative byte consumes no further action time after this update.
82:B62F   8   8   RTS
```

### 82:B13B

The scan action requires a live middle part.

```asm
; Source    M   X   Instruction       Interpretation
82:B13B   8   8   LDA $29
82:B13D   8   8   BNE $82:B146      ; A nonzero gate proceeds to the scan substep.
82:B13F   8   8   STZ $02           ; On zero return to idle.
82:B141   8   8   STZ $03           ; Reset the substep.
82:B143   8   8   JMP $B3E3         ; Release the window mask instead of publishing.
```

### 82:B146

Dispatch before reading the transfer selector as a word.

```asm
; Source    M   X   Instruction       Interpretation
82:B146   8   8   LDX $03
82:B148   8   8   JSR ($B1A6,X)     ; Call one of seven bank-local steps.
82:B14B   8   8   PHB               ; Save DB across the block moves.
82:B14C   8   8   REP #$30
82:B14E  16  16   LDA $17           ; The word includes both +$17 and +$18. Normal choice two keeps the word nonzero for every publication even as the low byte toggles.
82:B150  16  16   BNE $82:B178      ; Either nonzero byte chooses the second template. Ordinary entry from the chooser saved $02 at +$18.
82:B152  16  16   LDX #$CB82
82:B155  16  16   LDY #$0B22
82:B158  16  16   LDA #$0013
82:B15B  16  16   MVN $86,$00       ; Copy 20 control bytes from $86:CB82 to $00:0B22.
82:B15E  16  16   LDX #$D000
82:B161  16  16   LDY #$D1FE
82:B164  16  16   LDA #$00E0
82:B167  16  16   MVN $7F,$7F       ; Copy 225 bytes from $7F:D000 to $7F:D1FE.
82:B16A  16  16   LDX #$D0FF
82:B16D  16  16   LDY #$D2FD
82:B170  16  16   LDA #$00E0
82:B173  16  16   MVN $7F,$7F       ; Copy 225 bytes from $7F:D0FF to $7F:D2FD.
82:B176  16  16   BRA $82:B19C      ; Proceed to the low-byte toggle.
```

### 82:B178

The alternate publication copies two edge buffers.

```asm
; Source    M   X   Instruction       Interpretation
82:B178  16  16   LDX #$CB96
82:B17B  16  16   LDY #$0B22
82:B17E  16  16   LDA #$0013
82:B181  16  16   MVN $86,$00       ; Copy the alternate 20-byte list from $86:CB96.
82:B184  16  16   LDX #$D000
82:B187  16  16   LDY #$D3FC
82:B18A  16  16   LDA #$00E0
82:B18D  16  16   MVN $7F,$7F       ; First edge goes to $7F:D3FC.
82:B190  16  16   LDX #$D0FF
82:B193  16  16   LDY #$D4FB
82:B196  16  16   LDA #$00E0
82:B199  16  16   MVN $7F,$7F       ; Second edge goes to $7F:D4FB.
82:B19C  16  16   SEP #$30          ; Narrow both widths before toggling.
82:B19E   8   8   LDA $17
82:B1A0   8   8   EOR #$01          ; Toggle the low bit only.
82:B1A2   8   8   STA $17           ; Leave the adjacent attack byte intact.
82:B1A4   8   8   PLB               ; Restore DB on return.
82:B1A5   8   8   RTS
```

### 82:B1B4

Activate both channel descriptors and initialize the scan geometry.

```asm
; Source    M   X   Instruction       Interpretation
82:B1B4   8   8   LDA #$02
82:B1B6   8   8   STA $03           ; Advance to step two.
82:B1B8   8   8   INC $0AA1         ; Enable the first descriptor.
82:B1BB   8   8   INC $0AA8         ; Enable the second.
82:B1BE   8   8   STZ $17           ; Clear only the low toggle byte.
82:B1C0   8   8   STZ $3A           ; Reset the detection latch.
82:B1C2   8   8   REP #$20
82:B1C4  16   8   LDA #$FF80
82:B1C7  16   8   STA $1A           ; Initial first slope is -128.
82:B1C9  16   8   STA $1C           ; The second slope starts equal.
82:B1CB  16   8   LDA #$0002
82:B1CE  16   8   STA $12           ; Set extent to two.
82:B1D0  16   8   LDA $08
82:B1D2  16   8   SEC
82:B1D3  16   8   SBC #$0020
82:B1D6  16   8   SEC
82:B1D7  16   8   SBC $1E50
82:B1DA  16   8   CLC
82:B1DB  16   8   ADC $12
82:B1DD  16   8   STA $0F           ; Bottom row is body Y minus 32 minus camera top plus extent.
82:B1DF  16   8   LDA $0BCF
82:B1E2  16   8   AND #$007F
82:B1E5  16   8   BEQ $82:B1ED      ; Skip the working word when player health is zero.
82:B1E7  16   8   LDA #$231D
82:B1EA  16   8   STA $0300         ; Set the working word.
82:B1ED  16   8   SEP #$20
82:B1EF   8   8   INC $00A1         ; Request refresh even when the write was skipped.
82:B1F2   8   8   JMP $B419         ; Generate the first edges.
```

### 82:B1F5

Install the window registers and matching shadows.

```asm
; Source    M   X   Instruction       Interpretation
82:B1F5   8   8   LDA #$88
82:B1F7   8   8   STA $2123         ; Set the first window-selection register.
82:B1FA   8   8   STA $00C6         ; Update its shadow.
82:B1FD   8   8   LDA #$08
82:B1FF   8   8   STA $2124         ; Set the second selection register.
82:B202   8   8   STA $00C7         ; Update its shadow.
82:B205   8   8   STZ $2125         ; Clear the third register.
82:B208   8   8   STZ $00C8
82:B20B   8   8   STZ $212A         ; Clear the first logic register.
82:B20E   8   8   STZ $212B         ; Clear the second logic register.
82:B211   8   8   LDA #$07
82:B213   8   8   STA $212E         ; Set the main-screen mask to seven.
82:B216   8   8   STA $00CE
82:B219   8   8   STZ $212F         ; Clear the subscreen mask.
82:B21C   8   8   STZ $00CF
82:B21F   8   8   LDA #$04
82:B221   8   8   STA $03           ; Select the extension step.
82:B223   8   8   RTS
```

### 82:B224

Advance the extent by six per update.

```asm
; Source    M   X   Instruction       Interpretation
82:B224   8   8   REP #$21
82:B226  16   8   LDA $12
82:B228  16   8   ADC #$0006
82:B22B  16   8   STA $12           ; Store before testing the threshold.
82:B22D  16   8   CMP #$00C0
82:B230  16   8   BCC $82:B239      ; Below 192 recalculate the bottom row. At the first value at least 192 skip that recalculation.
82:B232  16   8   SEP #$20
82:B234   8   8   LDA #$06
82:B236   8   8   STA $03           ; Advance to step six with byte A.
82:B238   8   8   RTS
```

### 82:B239

Extension recalculates the scan bottom only on the continuing path.

```asm
; Source    M   X   Instruction       Interpretation
82:B239  16   8   LDA $08
82:B23B  16   8   SEC
82:B23C  16   8   SBC #$0020
82:B23F  16   8   SEC
82:B240  16   8   SBC $1E50
82:B243  16   8   CLC
82:B244  16   8   ADC $12
82:B246  16   8   STA $0F           ; Store body Y minus 32 minus camera top plus extent.
82:B248  16   8   SEP #$20
82:B24A   8   8   JSR $B51C         ; Test whether the player lies inside the current scan.
82:B24D   8   8   BEQ $82:B251      ; Zero leaves the counter alone.
82:B24F   8   8   INC $3A           ; Record a detection.
82:B251   8   8   JMP $B419         ; Rebuild both edges.
```

### 82:B254

Widen the two slopes by four in opposite directions.

```asm
; Source    M   X   Instruction       Interpretation
82:B254   8   8   REP #$21
82:B256  16   8   LDA $1A
82:B258  16   8   ADC #$FFFC
82:B25B  16   8   STA $1A           ; Subtract four from the first slope.
82:B25D  16   8   LDA $1C
82:B25F  16   8   CLC
82:B260  16   8   ADC #$0004
82:B263  16   8   STA $1C           ; Add four to the second.
82:B265  16   8   CMP #$FFC0
82:B268  16   8   BMI $82:B280      ; Remain in the widening phase until the second reaches -64.
82:B26A  16   8   LDA #$FF40
82:B26D  16   8   STA $1A           ; Clamp the first to -192.
82:B26F  16   8   LDA #$FFC0
82:B272  16   8   STA $1C           ; Clamp the second to -64.
82:B274  16   8   LDX #$08
82:B276  16   8   STX $03           ; Select sweep step eight with byte X.
82:B278  16   8   LDX #$00
82:B27A  16   8   STX $1E           ; Reset the script offset.
82:B27C  16   8   LDX #$01
82:B27E  16   8   STX $1F           ; Force a record fetch on the next step.
82:B280  16   8   SEP #$20
82:B282   8   8   JSR $B51C         ; Test the player.
82:B285   8   8   BEQ $82:B289      ; Skip the counter on zero.
82:B287   8   8   INC $3A           ; Increment the detection byte.
82:B289   8   8   JMP $B419         ; Regenerate the contour.
```

### 82:B28C

Sweep uses two-byte direction-duration records and a negative terminator.

```asm
; Source    M   X   Instruction       Interpretation
82:B28C   8   8   LDA $3A
82:B28E   8   8   BNE $82:B29F      ; A prior detection bypasses the remainder of the script.
82:B290   8   8   DEC $1F
82:B292   8   8   BNE $82:B2B0      ; Keep the current direction until its duration expires.
82:B294   8   8   LDX $1E           ; Read the current script byte offset.
82:B296   8   8   INC $1E           ; Two byte increments advance one record.
82:B298   8   8   INC $1E
82:B29A   8   8   LDA $CBC2,X       ; Read a direction at $86:CBC2 plus X.
82:B29D   8   8   BPL $82:B2A9      ; Nonnegative values have a following duration.
82:B29F   8   8   LDA #$0A
82:B2A1   8   8   STA $03           ; A detection or the terminator enters step ten.
82:B2A3   8   8   LDA #$10
82:B2A5   8   8   STA $16           ; Set a 16-update hold.
82:B2A7   8   8   BRA $82:B2C8      ; Still test detection and update the edges this time.
```

### 82:B2A9

Start a direction segment or move using the current segment.

```asm
; Source    M   X   Instruction       Interpretation
82:B2A9   8   8   STA $16           ; Store the direction byte.
82:B2AB   8   8   LDA $CBC3,X
82:B2AE   8   8   STA $1F           ; Copy the following duration.
82:B2B0   8   8   REP #$20
82:B2B2  16   8   LDX $16
82:B2B4  16   8   BNE $82:B2C0      ; Nonzero direction advances the second edge first.
82:B2B6  16   8   JSR $B2D4         ; Direction zero attempts to decrease the first slope.
82:B2B9  16   8   BMI $82:B2C8      ; If the first limit blocked the change, leave both unchanged.
82:B2BB  16   8   JSR $B2EF         ; Otherwise move the second slope as well.
82:B2BE  16   8   BRA $82:B2C8      ; Return to the common detection test.
```

### 82:B2C0

Reverse sweep order for the positive direction.

```asm
; Source    M   X   Instruction       Interpretation
82:B2C0  16   8   JSR $B2EF         ; Attempt the second slope first.
82:B2C3  16   8   BPL $82:B2C8      ; Nonnegative candidate means the change was refused.
82:B2C5  16   8   JSR $B2D4         ; Advance the first edge when allowed.
82:B2C8  16   8   SEP #$20          ; Both the hold trigger and slope movement resume in byte A.
82:B2CA   8   8   JSR $B51C         ; Test the player again.
82:B2CD   8   8   BEQ $82:B2D1      ; Zero skips the detection increment.
82:B2CF   8   8   INC $3A           ; Accumulate another detection.
82:B2D1   8   8   JMP $B419         ; Rebuild the edges.
```

### 82:B2D4

First slope helper preserves the comparison sign on return.

```asm
; Source    M   X   Instruction       Interpretation
82:B2D4  16   8   LDA #$FFFC
82:B2D7  16   8   LDX $16
82:B2D9  16   8   BEQ $82:B2DE      ; Direction zero keeps the default -4, otherwise choose +4.
82:B2DB  16   8   LDA #$0004
82:B2DE  16   8   STA $0000         ; Save the signed step.
82:B2E1  16   8   LDA $1A
82:B2E3  16   8   CLC
82:B2E4  16   8   ADC $0000
82:B2E7  16   8   CMP #$FE70
82:B2EA  16   8   BMI $82:B2EE      ; Reject values below $FE70 using the comparison sign.
82:B2EC  16   8   STA $1A           ; Commit an allowed candidate.
82:B2EE  16   8   RTS
```

### 82:B2EF

Second slope helper changes by three.

```asm
; Source    M   X   Instruction       Interpretation
82:B2EF  16   8   LDA #$FFFD
82:B2F2  16   8   LDX $16
82:B2F4  16   8   BEQ $82:B2F9      ; Direction zero decreases, the other direction increases.
82:B2F6  16   8   LDA #$0003
82:B2F9  16   8   STA $0000         ; Save the delta.
82:B2FC  16   8   LDA $1C
82:B2FE  16   8   CLC
82:B2FF  16   8   ADC $0000
82:B302  16   8   BPL $82:B306      ; Do not cross zero.
82:B304  16   8   STA $1C           ; Store only negative candidates.
82:B306  16   8   RTS
```

### 82:B307

Wait at the end of the sweep.

```asm
; Source    M   X   Instruction       Interpretation
82:B307   8   8   DEC $16
82:B309   8   8   BNE $82:B310      ; A nonzero timer continues testing detection.
82:B30B   8   8   LDA #$0C
82:B30D   8   8   STA $03           ; At zero enter the closing step.
82:B30F   8   8   RTS
```

### 82:B310

Continue detection during the hold.

```asm
; Source    M   X   Instruction       Interpretation
82:B310   8   8   JSR $B51C         ; Use the same two-corner test.
82:B313   8   8   BEQ $82:B317      ; Zero skips the increment.
82:B315   8   8   INC $3A           ; Accumulate detection.
82:B317   8   8   JMP $B419         ; Refresh the contour.
```

### 82:B31A

Close by moving the slopes back toward one another.

```asm
; Source    M   X   Instruction       Interpretation
82:B31A   8   8   REP #$21
82:B31C  16   8   LDA $1A
82:B31E  16   8   ADC #$0004
82:B321  16   8   STA $1A           ; Increase the first by four.
82:B323  16   8   LDA $1C
82:B325  16   8   CLC
82:B326  16   8   ADC #$FFFC
82:B329  16   8   STA $1C           ; Decrease the second by four.
82:B32B  16   8   CMP $1A
82:B32D  16   8   SEP #$20
82:B32F   8   8   BPL $82:B338      ; A nonnegative difference, including equality, continues the scan.
82:B331   8   8   STZ $02           ; After crossing return to idle.
82:B333   8   8   STZ $03           ; Clear the substep.
82:B335   8   8   JMP $B3E3         ; Disable the window pair and release the reservation.
```

### 82:B338

Update until the slopes cross.

```asm
; Source    M   X   Instruction       Interpretation
82:B338   8   8   JSR $B51C         ; Test for a final detection.
82:B33B   8   8   BEQ $82:B33F      ; Skip the increment on zero.
82:B33D   8   8   INC $3A           ; Record the detection for the next attack override.
82:B33F   8   8   JMP $B419         ; Rebuild the edges.
```

### 82:B51C

Player detection combines direction thresholds for two corners and a vertical bound.

```asm
; Source    M   X   Instruction       Interpretation
82:B51C   8   8   LDA $0C32
82:B51F   8   8   BNE $82:B588      ; A player status byte blocks detection.
82:B521   8   8   REP #$20
82:B523  16   8   JSR $B58B         ; Build the upper direction limit.
82:B526  16   8   JSR $B5B6         ; Build the lower limit.
82:B529  16   8   LDA $05
82:B52B  16   8   STA $0000         ; Set origin X to body X.
82:B52E  16   8   LDA $08
82:B530  16   8   CLC
82:B531  16   8   ADC #$FFE0
82:B534  16   8   STA $0002         ; Set origin Y to body Y minus 32.
82:B537  16   8   LDA $0BAD
82:B53A  16   8   CLC
82:B53B  16   8   ADC #$0008
82:B53E  16   8   STA $0004         ; First point is player X plus eight.
82:B541  16   8   LDA $0BB0
82:B544  16   8   CLC
82:B545  16   8   ADC #$0010
82:B548  16   8   STA $0006         ; First point Y is player Y plus 16.
82:B54B  16   8   SEP #$20
82:B54D   8   8   JSL $84A097       ; Compute the first direction code.
82:B551   8   8   CMP $38
82:B553   8   8   BEQ $82:B557      ; Equality is accepted.
82:B555   8   8   BCS $82:B588      ; Larger codes fail.
82:B557   8   8   REP #$21
82:B559  16   8   LDA $0BAD
82:B55C  16   8   ADC #$FFF8
82:B55F  16   8   STA $0004         ; Second point is player X minus eight.
82:B562  16   8   LDA $0BB0
82:B565  16   8   CLC
82:B566  16   8   ADC #$FFF0
82:B569  16   8   STA $0006         ; Second point Y is player Y minus 16.
82:B56C  16   8   SEP #$20
82:B56E   8   8   JSL $84A097       ; Compute the second direction code.
82:B572   8   8   CMP $39
82:B574   8   8   BCC $82:B588      ; Reject a value below the lower limit.
82:B576   8   8   REP #$20
82:B578  16   8   LDA $0BB0
82:B57B  16   8   SEC
82:B57C  16   8   SBC $1E50
82:B57F  16   8   CMP $0F
82:B581  16   8   SEP #$20
82:B583   8   8   BCS $82:B588      ; Require unsigned player screen Y strictly below the bottom word.
82:B585   8   8   LDA #$01          ; Return one on success.
82:B587   8   8   RTS
```

### 82:B588

Detection miss.

```asm
; Source    M   X   Instruction       Interpretation
82:B588   8   8   LDA #$00          ; Return zero without changing the detection latch.
82:B58A   8   8   RTS
```

### 82:B58B

Upper code starts at fifteen and increases at six slope thresholds.

```asm
; Source    M   X   Instruction       Interpretation
82:B58B  16   8   LDY #$0F          ; Y is a byte even though the slope in A is a word.
82:B58D  16   8   LDA $1A
82:B58F  16   8   CMP #$FFE0
82:B592  16   8   BPL $82:B595      ; Skip each increment when the signed difference is nonnegative.
82:B594  16   8   INY
82:B595  16   8   CMP #$FFA0
82:B598  16   8   BPL $82:B59B
82:B59A  16   8   INY
82:B59B  16   8   CMP #$FF60
82:B59E  16   8   BPL $82:B5A1
82:B5A0  16   8   INY
82:B5A1  16   8   CMP #$FF20
82:B5A4  16   8   BPL $82:B5A7
82:B5A6  16   8   INY
82:B5A7  16   8   CMP #$FEA0
82:B5AA  16   8   BPL $82:B5AD
82:B5AC  16   8   INY
82:B5AD  16   8   CMP #$FE71
82:B5B0  16   8   BPL $82:B5B3      ; Final threshold is $FE71.
82:B5B2  16   8   INY
82:B5B3  16   8   STY $38           ; Store one byte in the range 15..21.
82:B5B5  16   8   RTS
```

### 82:B5B6

Lower code starts at 23 and decreases against the reverse threshold order.

```asm
; Source    M   X   Instruction       Interpretation
82:B5B6  16   8   LDY #$17          ; Use a byte count and the second signed slope.
82:B5B8  16   8   LDA $1C
82:B5BA  16   8   CMP #$FE71
82:B5BD  16   8   BMI $82:B5C0      ; Skip a decrement when the difference is negative.
82:B5BF  16   8   DEY
82:B5C0  16   8   CMP #$FEA0
82:B5C3  16   8   BMI $82:B5C6
82:B5C5  16   8   DEY
82:B5C6  16   8   CMP #$FF20
82:B5C9  16   8   BMI $82:B5CC
82:B5CB  16   8   DEY
82:B5CC  16   8   CMP #$FF60
82:B5CF  16   8   BMI $82:B5D2
82:B5D1  16   8   DEY
82:B5D2  16   8   CMP #$FFA0
82:B5D5  16   8   BMI $82:B5D8
82:B5D7  16   8   DEY
82:B5D8  16   8   CMP #$FFE0
82:B5DB  16   8   BMI $82:B5DE      ; The last comparison uses $FFE0.
82:B5DD  16   8   DEY
82:B5DE  16   8   STY $39           ; Store a byte in 17..23.
82:B5E0  16   8   RTS
```

### 82:B342

Defeat entry uses one setup update before the 120-count sequence.

```asm
; Source    M   X   Instruction       Interpretation
82:B342   8   8   LDX $03
82:B344   8   8   BNE $82:B35C      ; An existing substep goes directly to the countdown.
82:B346   8   8   INC $03           ; Mark defeat active.
82:B348   8   8   LDA #$78
82:B34A   8   8   STA $16           ; Load 120.
82:B34C   8   8   LDA #$21
82:B34E   8   8   JSL $8088A2       ; Issue the start command.
82:B352   8   8   LDA $02
82:B354   8   8   CMP #$02
82:B356   8   8   BNE $82:B35B      ; Only interrupted action two requires immediate window cleanup.
82:B358   8   8   JSR $B3E3         ; Release the window reservation and descriptor flags.
82:B35B   8   8   RTL
```

### 82:B35C

On timer expiry restore the four saved camera words before releasing the body.

```asm
; Source    M   X   Instruction       Interpretation
82:B35C   8   8   DEC $16
82:B35E   8   8   BNE $82:B39A      ; While nonzero use the periodic effect path.
82:B360   8   8   REP #$21
82:B362  16   8   LDA $05
82:B364  16   8   STA $002C         ; Stage command origin is body X.
82:B367  16   8   LDA $08
82:B369  16   8   ADC #$FFE0
82:B36C  16   8   STA $002E         ; Set command Y to body Y minus 32.
82:B36F  16   8   LDA $7FD61A
82:B373  16   8   STA $1E5E         ; Restore the left bound.
82:B376  16   8   LDA $7FD61C
82:B37A  16   8   STA $1E60         ; Restore the right origin.
82:B37D  16   8   LDA $7FD61E
82:B381  16   8   STA $1E68         ; Restore the top bound.
82:B384  16   8   LDA $7FD620
82:B388  16   8   STA $1E6E         ; Restore the bottom origin.
82:B38B  16   8   SEP #$20
82:B38D   8   8   LDA #$00
82:B38F   8   8   JSL $848011       ; Apply command zero at the staged origin.
82:B393   8   8   JSR $B800         ; Make three consecutive drop requests.
82:B396   8   8   JML $828398       ; Clear this actor via the unlinked slot tail. It does not rearm a placement through +$0C.
```

### 82:B39A

While counting down, gate the stage command on the low transfer budget byte.

```asm
; Source    M   X   Instruction       Interpretation
82:B39A   8   8   REP #$21
82:B39C  16   8   LDA $1F25
82:B39F  16   8   AND #$00FF
82:B3A2  16   8   CMP #$0020
82:B3A5  16   8   BCS $82:B3C5      ; At least 32 skips the stage command but still reaches the effect request.
82:B3A7  16   8   LDA $05
82:B3A9  16   8   STA $002C         ; Use body X as the working origin.
82:B3AC  16   8   LDA $08
82:B3AE  16   8   ADC #$FFE0
82:B3B1  16   8   STA $002E         ; Subtract 32 from integer Y with carry clear from the budget comparison.
82:B3B4  16   8   LDX #$00
82:B3B6  16   8   LDA $0B9C
82:B3B9  16   8   BIT #$0002
82:B3BC  16   8   BEQ $82:B3C0      ; Counter bit one selects command zero or five.
82:B3BE  16   8   LDX #$05
82:B3C0  16   8   TXA
82:B3C1  16   8   JSL $848011       ; Shared helper preserves the word accumulator width.
82:B3C5  16   8   STZ $0000         ; Prepare an effect centered at horizontal offset zero.
82:B3C8  16   8   LDA #$FFE0
82:B3CB  16   8   STA $0002         ; Vertical offset is -32.
82:B3CE  16   8   LDA #$003F
82:B3D1  16   8   STA $0004         ; Write horizontal mask $003F.
82:B3D4  16   8   STA $0006         ; Write vertical mask $003F.
82:B3D7  16   8   SEP #$20
82:B3D9   8   8   LDA #$07
82:B3DB   8   8   STA $0008         ; Set cadence mask seven.
82:B3DE   8   8   JSL $84A4C6       ; Request the shared periodic destruction effect.
82:B3E2   8   8   RTL
```

### 82:B3E3

Shared scan cleanup handles normal completion, child loss and defeat.

```asm
; Source    M   X   Instruction       Interpretation
82:B3E3   8   8   STZ $0AA1         ; Disable descriptor zero.
82:B3E6   8   8   STZ $0AA8         ; Disable descriptor one.
82:B3E9   8   8   STZ $2123         ; Clear window selector one.
82:B3EC   8   8   STZ $00C6         ; Clear its shadow.
82:B3EF   8   8   STZ $2124         ; Clear window selector two.
82:B3F2   8   8   STZ $00C7         ; Clear its shadow.
82:B3F5   8   8   LDA #$40
82:B3F7   8   8   TRB $1F2C         ; Clear only bit six of the shared reservation byte.
82:B3FA   8   8   LDA $0BCF
82:B3FD   8   8   AND #$7F
82:B3FF   8   8   BEQ $82:B40C      ; Skip the final working write when player health is zero.
82:B401   8   8   STZ $0300         ; Clear the low working byte.
82:B404   8   8   LDA #$28
82:B406   8   8   STA $0301         ; Set the high byte to $28.
82:B409   8   8   INC $00A1         ; Request refresh.
82:B40C   8   8   RTS
```

### 82:B417

Early return from the edge builder.

```asm
; Source    M   X   Instruction       Interpretation
82:B417  16  16   PLP               ; Restore saved flags and widths when the starting row fails the screen test.
```

### 82:B418

Invalid start return.

```asm
; Source    M   X   Instruction       Interpretation
82:B418   8   8   RTS               ; Return with the caller status restored.
```

### 82:B419

Compute the starting point, blank a prefix and integrate the first edge.

```asm
; Source    M   X   Instruction       Interpretation
82:B419   8   8   PHP               ; Save caller flags. The active scan steps call this tail with byte widths.
82:B41A   8   8   REP #$30          ; Use word A and indices.
82:B41C  16  16   LDX #$0000
82:B41F  16  16   LDY #$0006
82:B422  16  16   LDA $1A
82:B424  16  16   CMP #$FF00
82:B427  16  16   BCC $82:B42F      ; First slope below $FF00 selects offsets zero and six. Otherwise use three and ten.
82:B429  16  16   LDX #$0003
82:B42C  16  16   LDY #$000A
82:B42F  16  16   STX $0000         ; Save the chosen X adjustment.
82:B432  16  16   STY $0002         ; Save the Y adjustment.
82:B435  16  16   STZ $33           ; Clear the fractional accumulator word.
82:B437  16  16   LDA $05
82:B439  16  16   SEC
82:B43A  16  16   SBC $1E4D
82:B43D  16  16   CLC
82:B43E  16  16   ADC $0000
82:B441  16  16   STA $34           ; Store adjusted body X relative to camera left.
82:B443  16  16   LDA $08
82:B445  16  16   SEC
82:B446  16  16   SBC #$0020
82:B449  16  16   SEC
82:B44A  16  16   SBC $1E50
82:B44D  16  16   CLC
82:B44E  16  16   ADC $0002
82:B451  16  16   STA $36           ; Start at body Y minus 32 minus camera top plus the adjustment.
82:B453  16  16   BMI $82:B417      ; Negative start leaves prior scratch contents untouched.
82:B455  16  16   CMP #$00E8
82:B458  16  16   BPL $82:B417      ; Rows at or above 232 also exit.
82:B45A  16  16   LDX #$0000
82:B45D  16  16   LDA #$FFFF
82:B460  16  16   STA $7FD000,X     ; Write two left blank bytes.
82:B464  16  16   LDA #$0000
82:B467  16  16   STA $7FD0FF,X     ; Write two right blank bytes at offset 255.
82:B46B  16  16   INX
82:B46C  16  16   INX
82:B46D  16  16   CPX $36
82:B46F  16  16   BCC $82:B45D      ; Continue until the prefix reaches the start row.
82:B471  16  16   LDA #$FFFF
82:B474  16  16   STA $7FD000,X     ; Write an extra left pair.
82:B478  16  16   LDA #$0000
82:B47B  16  16   STA $7FD0FF,X     ; Write an extra right pair.
82:B47F  16  16   LDX $36           ; Set X to the exact start row.
82:B481  16  16   LDA $33
82:B483  16  16   CLC
82:B484  16  16   ADC $1A
82:B486  16  16   STA $33           ; Add the first signed slope to the low fixed-point word.
82:B488  16  16   SEP #$20
82:B48A   8  16   LDA $35
82:B48C   8  16   ADC #$FF          ; Sign-extend with $FF and propagate the low-word carry.
82:B48E   8  16   STA $35
82:B490   8  16   REP #$20
82:B492  16  16   LDA $34
82:B494  16  16   BPL $82:B49B      ; Nonnegative integer X proceeds to the upper limit.
82:B496  16  16   LDA #$0000
82:B499  16  16   BRA $82:B4A3      ; Clamp a negative first edge to zero.
```

### 82:B49B

Limit the first edge and accumulate the second using the native carry chain.

```asm
; Source    M   X   Instruction       Interpretation
82:B49B  16  16   CMP #$0100
82:B49E  16  16   BCC $82:B4A3      ; Keep integer X below 256, otherwise use 255.
82:B4A0  16  16   LDA #$00FF
82:B4A3  16  16   STA $7FD000,X     ; Write the first edge as a word, advancing the cursor only one byte.
82:B4A7  16  16   INX
82:B4A8  16  16   CPX #$00E8
82:B4AB  16  16   BCS $82:B4BF      ; At 232 stop even if the dynamic bottom lies farther down.
82:B4AD  16  16   CPX $0F
82:B4AF  16  16   BCC $82:B481      ; Otherwise repeat until the bottom word is reached.
82:B4B1  16  16   LDA #$FFFF
82:B4B4  16  16   STA $7FD000,X     ; Blank the trailing first-edge pairs.
82:B4B8  16  16   INX
82:B4B9  16  16   INX
82:B4BA  16  16   CPX #$00E8
82:B4BD  16  16   BCC $82:B4B4      ; Continue until 232.
82:B4BF  16  16   LDA #$FFFF
82:B4C2  16  16   STA $7FD0E8       ; Place a final blank word at row 232.
82:B4C6  16  16   STZ $33           ; Reset the fraction and low coordinate.
82:B4C8  16  16   LDA $05
82:B4CA  16  16   SEC
82:B4CB  16  16   SBC $1E4D
82:B4CE  16  16   CLC
82:B4CF  16  16   ADC $0000
82:B4D2  16  16   STA $34           ; Restore the adjusted starting X.
82:B4D4  16  16   LDX $36
82:B4D6  16  16   LDA $33
82:B4D8  16  16   ADC $1C           ; Add the second slope without an intervening CLC. The initial carry comes from the starting X calculation and later loop passes from CPX.
82:B4DA  16  16   STA $33
82:B4DC  16  16   SEP #$20
82:B4DE   8  16   LDA $35
82:B4E0   8  16   ADC #$FF          ; Propagate into the high byte with negative extension.
82:B4E2   8  16   STA $35
82:B4E4   8  16   REP #$20
82:B4E6  16  16   LDA $34
82:B4E8  16  16   BPL $82:B4F6      ; Nonnegative coordinates proceed to the upper limit.
82:B4EA  16  16   LDA #$FFFF
82:B4ED  16  16   STA $7FD000,X     ; Negative second edge also blanks the first.
82:B4F1  16  16   LDA #$0000
82:B4F4  16  16   BRA $82:B4FE      ; Write second edge zero.
```

### 82:B4F6

Finish the second edge and blank the remaining rows.

```asm
; Source    M   X   Instruction       Interpretation
82:B4F6  16  16   CMP #$0100
82:B4F9  16  16   BCC $82:B4FE      ; Keep values below 256 and cap the rest at 255.
82:B4FB  16  16   LDA #$00FF
82:B4FE  16  16   STA $7FD0FF,X     ; Write the second edge at the base plus 255.
82:B502  16  16   INX
82:B503  16  16   CPX #$00E8
82:B506  16  16   BCS $82:B51A      ; Bound the scan at row 232.
82:B508  16  16   CPX $0F
82:B50A  16  16   BCC $82:B4D6      ; Repeat only while below the dynamic bottom row.
82:B50C  16  16   LDA #$0000
82:B50F  16  16   STA $7FD0FF,X     ; Blank remaining pairs with zero.
82:B513  16  16   INX
82:B514  16  16   INX
82:B515  16  16   CPX #$00E8
82:B518  16  16   BCC $82:B50F      ; Stop at the fixed row bound.
82:B51A  16  16   PLP               ; Restore the original widths and flags.
```

### 82:B51B

Regular edge-builder return.

```asm
; Source    M   X   Instruction       Interpretation
82:B51B   8   8   RTS               ; Return to the scan publisher.
```

### 82:B630

Try a small effect every fourth global tick during the displacement attack.

```asm
; Source    M   X   Instruction       Interpretation
82:B630   8   8   LDA $0B9C
82:B633   8   8   AND #$03
82:B635   8   8   BNE $82:B67C      ; Other ticks make no allocation or random draw.
82:B637   8   8   JSL $8282D3       ; Shared small-slot search returns X as a word.
```

### 82:B63B

Populate a successful small-effect slot with an action-specific parameter.

```asm
; Source    M   X   Instruction       Interpretation
82:B63B   8  16   BNE $82:B67A      ; Allocation failure skips all draws.
82:B63D   8  16   INC $0000,X       ; Activate the slot.
82:B640   8  16   LDA #$1B
82:B642   8  16   STA $000A,X       ; Select small $1B.
82:B645   8  16   LDY #$FFFF        ; Use a word-sized sentinel, later stored as one byte.
82:B648   8  16   LDA $02
82:B64A   8  16   CMP #$06
82:B64C   8  16   BEQ $82:B655      ; Action six retains $FF and skips the first draw.
82:B64E   8  16   JSL $849086       ; Action four draws a parameter.
82:B652   8  16   AND #$1C          ; Mask it to multiples of four from zero to 28.
82:B654   8  16   TAY
82:B655   8  16   TYA
82:B656   8  16   STA $000B,X       ; Write the low parameter byte.
82:B659   8  16   REP #$21          ; Word A and clear carry for the coordinate additions.
82:B65B  16  16   JSL $849086       ; The generator preserves status, including the cleared carry.
82:B65F  16  16   AND #$000F
82:B662  16  16   ADC $08
82:B664  16  16   STA $0008,X       ; Set Y to body Y plus zero through 15.
82:B667  16  16   JSL $849086       ; Draw the X jitter.
82:B66B  16  16   AND #$0007
82:B66E  16  16   CLC
82:B66F  16  16   ADC #$FFF4
82:B672  16  16   CLC
82:B673  16  16   ADC $05
82:B675  16  16   STA $0005,X       ; Set X to body X minus twelve through body X minus five.
82:B678  16  16   SEP #$20
82:B67A   8  16   SEP #$10          ; Restore byte indices.
```

### 82:B67C

Small effect return.

```asm
; Source    M   X   Instruction       Interpretation
82:B67C   8   8   RTS               ; Continue with the action timer.
```

### 82:B6A5

One common start offset for up to four projectiles.

```asm
; Source    M   X   Instruction       Interpretation
82:B6A5   8   8   JSL $849086       ; Draw before any allocation attempt.
82:B6A9   8   8   AND #$07          ; Use three random bits.
82:B6AB   8   8   TAY
82:B6AC   8   8   LDA $CBCD,Y       ; Look up the initial projectile substep at $86:CBCD.
82:B6AF   8   8   STA $0000         ; Cache this substep for all allocated records.
82:B6B2   8   8   LDA #$03
82:B6B4   8   8   STA $0001         ; Start at variant three and descend to zero.
82:B6B7   8   8   JSL $828358       ; Search the projectile pool. Subsequent iterations can enter with word X. The helper establishes word X itself.
```

### 82:B6BB

Allocate projectiles in descending variant order. First failure ends the loop.

```asm
; Source    M   X   Instruction       Interpretation
82:B6BB   8  16   BNE $82:B703      ; Keep any earlier successes. The cooldown is already active.
82:B6BD   8  16   REP #$20
82:B6BF  16  16   TDC
82:B6C0  16  16   STA $000C,X       ; Install the parent word address.
82:B6C3  16  16   SEP #$20
82:B6C5   8  16   INC $0000,X       ; Activate the projectile.
82:B6C8   8  16   LDA #$0F
82:B6CA   8  16   STA $000A,X       ; Projectile ID $0F.
82:B6CD   8  16   LDA $0000
82:B6D0   8  16   STA $0002,X       ; Write the shared even initial substep.
82:B6D3   8  16   LDA $0001
82:B6D6   8  16   STA $000B,X       ; Use the descending index as the subtype.
82:B6D9   8  16   REP #$20
82:B6DB  16  16   AND #$00FF
82:B6DE  16  16   ASL A             ; Scale by two for paired unsigned offsets.
82:B6DF  16  16   TAY
82:B6E0  16  16   LDA $CBD5,Y       ; X offset comes from the first byte of the pair.
82:B6E3  16  16   AND #$00FF
82:B6E6  16  16   CLC
82:B6E7  16  16   ADC $05
82:B6E9  16  16   STA $0005,X       ; Store integer X.
82:B6EC  16  16   LDA $CBD6,Y       ; Y comes from the second byte.
82:B6EF  16  16   AND #$00FF
82:B6F2  16  16   CLC
82:B6F3  16  16   ADC $08
82:B6F5  16  16   SEC
82:B6F6  16  16   SBC #$0020
82:B6F9  16  16   STA $0008,X       ; Store body Y plus the offset minus 32.
82:B6FC  16  16   SEP #$20
82:B6FE   8  16   DEC $0001         ; Decrement the variant in byte mode.
82:B701   8  16   BPL $82:B6B7      ; Continue for indexes two, one and zero.
82:B703   8  16   SEP #$10          ; Restore byte indices on both completion and failure.
```

### 82:B7A2

One-update working transfer on nonfatal hits.

```asm
; Source    M   X   Instruction       Interpretation
82:B7A2   8   8   LDA $0BCF
82:B7A5   8   8   AND #$7F
82:B7A7   8   8   BEQ $82:B7C0      ; A depleted player skips the transfer.
82:B7A9   8   8   REP #$20
82:B7AB  16   8   LDX #$1E
82:B7AD  16   8   CPX #$02
82:B7AF  16   8   BEQ $82:B7B7      ; Do not replace the word at offset two.
82:B7B1  16   8   LDA $0400,X
82:B7B4  16   8   STA $0320,X       ; Copy each remaining word into the working range.
82:B7B7  16   8   DEX
82:B7B8  16   8   DEX
82:B7B9  16   8   BPL $82:B7AD      ; Walk backwards two bytes per iteration.
82:B7BB  16   8   SEP #$20
82:B7BD   8   8   INC $00A1         ; Request refresh.
82:B7C0   8   8   RTS
```

### 82:B7C1

Restore the saved working block on the next combat pass.

```asm
; Source    M   X   Instruction       Interpretation
82:B7C1   8   8   JSR $B7F2         ; Derive the same placement-dependent offset used at setup.
82:B7C4   8   8   REP #$20
82:B7C6  16   8   LDY #$1E
82:B7C8  16   8   LDA $7FD5FA,X     ; Read from the saved bank $7F block.
82:B7CC  16   8   STA $0320,Y       ; Restore the working word.
82:B7CF  16   8   DEX
82:B7D0  16   8   DEX
82:B7D1  16   8   DEY
82:B7D2  16   8   DEY
82:B7D3  16   8   BPL $82:B7C8      ; Repeat through offset zero.
82:B7D5  16   8   SEP #$20
82:B7D7   8   8   INC $00A1         ; Request refresh.
82:B7DA   8   8   RTS
```

### 82:B800

Three drop requests use cumulative coordinates and overlapping word pairs.

```asm
; Source    M   X   Instruction       Interpretation
82:B800   8   8   LDX #$02          ; X indexes command bytes two, one and zero.
82:B802   8   8   LDY #$04          ; Y indexes coordinate words at four, two and zero.
82:B804   8   8   REP #$20
82:B806  16   8   LDA $CBDD,Y       ; Read a signed X adjustment from $86:CBDD plus Y.
82:B809  16   8   CLC
82:B80A  16   8   ADC $05
82:B80C  16   8   STA $05           ; Update body X in place. The next iteration starts from this value.
82:B80E  16   8   LDA $CBDF,Y       ; Y adjustment starts two bytes later in the same word array.
82:B811  16   8   CLC
82:B812  16   8   ADC $08
82:B814  16   8   SEC
82:B815  16   8   SBC #$0020
82:B818  16   8   STA $08           ; Update body Y in place after subtracting 32.
82:B81A  16   8   SEP #$20
82:B81C   8   8   LDA $CBE9,X       ; Rows at $86:CBE9 plus X are requested in order 3, 5, 1.
82:B81F   8   8   PHX
82:B820   8   8   PHY
82:B821   8   8   JSL $84A37F       ; Invoke the drop routine while saving both byte indexes.
82:B825   8   8   PLY
82:B826   8   8   PLX
82:B827   8   8   DEY
82:B828   8   8   DEY
82:B829   8   8   DEX
82:B82A   8   8   BPL $82:B804      ; Repeat until X underflows.
82:B82C   8   8   SEP #$20          ; Return to final slot clearing.
82:B82E   8   8   RTS
```

### 80:D354

ID $0A belongs to the 48-byte actor dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D354   8   8   LDA $0A           ; Load the small middle part ID in byte mode.
80:D356   8   8   ASL A             ; Double $0A for table offset $14.
80:D357   8   8   TAX
80:D358   8   8   JMP ($F336,X)     ; Use the bank $80 word at $F336 + $14.
```

### 80:F38E

Middle component bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F38E   8   8   JSL $82EABD       ; Call the destructible component.
80:F392   8   8   RTS               ; Resume the 48-byte slot pass.
```

### 82:EABD

Middle component follows three local states.

```asm
; Source    M   X   Instruction       Interpretation
82:EABD   8   8   LDX $01
82:EABF   8   8   JMP ($EAC2,X)     ; Offsets zero, two and four select the corresponding handler.
```

### 82:EAC8

Initialize a six-HP component and follow the parent link.

```asm
; Source    M   X   Instruction       Interpretation
82:EAC8   8   8   LDA #$02
82:EACA   8   8   STA $01           ; Advance to tracking.
82:EACC   8   8   LDA #$04
82:EACE   8   8   STA $12
82:EAD0   8   8   LDA #$03
82:EAD2   8   8   STA $28           ; Set response index three.
82:EAD4   8   8   LDA #$06
82:EAD6   8   8   STA $27           ; Six initial health.
82:EAD8   8   8   LDA #$04
82:EADA   8   8   STA $26           ; Four contact damage.
82:EADC   8   8   REP #$20
82:EADE  16   8   LDA #$DA9F
82:EAE1  16   8   STA $20           ; Install the independent contact descriptor.
82:EAE3  16   8   SEP #$20
82:EAE5   8   8   LDA $7F8231
82:EAE9   8   8   STA $18
82:EAEB   8   8   LDA #$33
82:EAED   8   8   STA $16
82:EAEF   8   8   LDA #$04
82:EAF1   8   8   STA $29           ; Remember selector four.
82:EAF3   8   8   JSL $848F07       ; Start the selector.
82:EAF7   8   8   LDA $7F8331
82:EAFB   8   8   STA $11           ; Refresh local flags.
82:EAFD   8   8   REP #$10
82:EAFF   8  16   LDX $0C           ; Use the word parent pointer at +$0C.
82:EB01   8  16   LDA $0027,X
82:EB04   8  16   AND #$7F
82:EB06   8  16   BNE $82:EB10      ; Continue tracking if parent health has any low bits.
82:EB08   8  16   LDA #$04
82:EB0A   8  16   STA $01           ; Otherwise enter phase four.
82:EB0C   8  16   SEP #$10
82:EB0E   8   8   BRA $82:EB73      ; Skip new weapon processing on this transition.
```

### 82:EB10

Read the active scan slope from the parent when both outer and action offsets are two.

```asm
; Source    M   X   Instruction       Interpretation
82:EB10   8  16   LDA $0001,X
82:EB13   8  16   CMP #$02
82:EB15   8  16   BNE $82:EB35      ; Default to selector four outside parent combat.
82:EB17   8  16   LDA $0002,X
82:EB1A   8  16   CMP #$02
82:EB1C   8  16   BNE $82:EB35      ; Default to selector four outside the window action.
82:EB1E   8  16   LDA #$05
82:EB20   8  16   LDY $001A,X       ; Read the parent first slope in word Y.
82:EB23   8  16   CPY #$FF00
82:EB26   8  16   BCC $82:EB29      ; Below $FF00 keep five, otherwise choose six.
82:EB28   8  16   INC A
82:EB29   8  16   CMP $29
82:EB2B   8  16   BEQ $82:EB41      ; Do not restart an unchanged selector.
82:EB2D   8  16   STA $29           ; Cache the new selector.
82:EB2F   8  16   JSL $848F07       ; The selector helper restores the caller widths.
82:EB33   8  16   BRA $82:EB41      ; Continue through the parent flag read.
```

### 82:EB35

Apply the launch gate before independent component damage.

```asm
; Source    M   X   Instruction       Interpretation
82:EB35   8  16   LDA #$04
82:EB37   8  16   CMP $29
82:EB39   8  16   BEQ $82:EB41      ; Avoid restarting selector four.
82:EB3B   8  16   STA $29           ; Save the default selector.
82:EB3D   8  16   JSL $848F07       ; Start it.
82:EB41   8  16   LDX $0C           ; Reload the parent address.
82:EB43   8  16   LDA $002A,X       ; Read parent +$2A.
82:EB46   8  16   SEP #$10
82:EB48   8   8   BPL $82:EB4E      ; Bit seven clear bypasses local flag clearing. A value of one alone cannot take the clear path.
82:EB4A   8   8   LDA #$0E
82:EB4C   8   8   TRB $11           ; Clear flag mask $0E.
82:EB4E   8   8   LDA $30
82:EB50   8   8   STA $2A           ; Save the previous status.
82:EB52   8   8   STZ $30           ; Temporarily clear the status byte.
82:EB54   8   8   LDA $2B
82:EB56   8   8   BNE $82:EB73      ; A nonzero +$2B blocks the weapon scan until the rising parent clears it.
82:EB58   8   8   JSL $849B43       ; Use the shared weapon test on the component itself.
82:EB5C   8   8   BEQ $82:EB73      ; Zero bypasses the hit reaction.
82:EB5E   8   8   BMI $82:EB66      ; Negative is the lethal child path.
82:EB60   8   8   LDA #$0E
82:EB62   8   8   TRB $11           ; A nonfatal hit clears the local flag bits.
82:EB64   8   8   BRA $82:EB73      ; Proceed to status restoration.
```

### 82:EB66

Independent component death removes the parent scan option.

```asm
; Source    M   X   Instruction       Interpretation
82:EB66   8   8   LDA #$04
82:EB68   8   8   STA $01           ; Select detached phase four.
82:EB6A   8   8   REP #$10
82:EB6C   8  16   LDX $0C           ; Follow the stored word parent address.
82:EB6E   8  16   STZ $0029,X       ; Clear parent +$29 before the body runs. A fatal middle-part pellet can disable the pending window on the same ordered pass.
82:EB71   8  16   SEP #$10
82:EB73   8   8   LDA $2A
82:EB75   8   8   STA $30           ; Restore the saved local status.
82:EB77   8   8   JSL $849B03       ; Run component contact.
82:EB7B   8   8   JSL $848EEA       ; Advance its selector.
82:EB7F   8   8   JML $8280B4       ; Tail-call presentation.
```

### 82:EB83

Detach the middle component.

```asm
; Source    M   X   Instruction       Interpretation
82:EB83   8   8   LDX $02
82:EB85   8   8   BNE $82:EBAC      ; A nonzero substep continues detached movement.
82:EB87   8   8   REP #$10
82:EB89   8  16   INC $02           ; Mark the detached initialization complete.
82:EB8B   8  16   LDX #$FF00
82:EB8E   8  16   STX $1A           ; Horizontal speed -256.
82:EB90   8  16   LDX #$0100
82:EB93   8  16   STX $1C           ; Vertical speed +256.
82:EB95   8  16   STZ $1F
82:EB97   8  16   LDA #$10
82:EB99   8  16   STA $1E           ; Set acceleration $10.
82:EB9B   8  16   LDA $7F8331
82:EB9F   8  16   STA $11
82:EBA1   8  16   JSL $82806E       ; Check the extended camera bounds.
82:EBA5   8  16   BCS $82:EBAB      ; An outside result skips the initial effect.
82:EBA7   8  16   JML $84A4AB       ; Otherwise request the common destruction effect.
```

### 82:EBAB

Outside return after the first detach step.

```asm
; Source    M   X   Instruction       Interpretation
82:EBAB   8  16   RTL               ; No width-dependent operand is used on return.
```

### 82:EBAC

Subsequent detached updates check retirement first.

```asm
; Source    M   X   Instruction       Interpretation
82:EBAC   8   8   JSL $82806E
82:EBB0   8   8   BCC $82:EBB6      ; Inside the extended bounds permits motion.
82:EBB2   8   8   JML $828398       ; Clear the component without rearming any placement.
```

### 82:EBB6

Detached component motion and alternating presentation.

```asm
; Source    M   X   Instruction       Interpretation
82:EBB6   8   8   JSL $828174       ; Advance the detached part.
82:EBBA   8   8   LDA $0B9B
82:EBBD   8   8   LSR A
82:EBBE   8   8   BCC $82:EB7F      ; A clear counter low bit reuses the presentation tail.
82:EBC0   8   8   RTL               ; Other updates return directly.
```

### 80:D36B

Small dispatch selects two distinct attachment controllers.

```asm
; Source    M   X   Instruction       Interpretation
80:D36B   8   8   LDA $0A           ; Read the small record ID.
80:D36D   8   8   ASL A
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; Word lookup in the program bank at $F3CF plus twice the ID.
```

### 80:F4DB

Small attachment $1C bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F4DB   8   8   JSL $82F353       ; Run its own phase machine.
80:F4DF   8   8   RTS               ; Resume the small-object loop.
```

### 80:F4E1

Small attachment $1E bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F4E1   8   8   JSL $82F3C9       ; Run its own phase machine.
80:F4E5   8   8   RTS               ; Resume the small-object loop.
```

### 82:F353

Small $1C dispatch.

```asm
; Source    M   X   Instruction       Interpretation
82:F353   8   8   LDX $01
82:F355   8   8   JMP ($F358,X)     ; State two tracks health and state four leaves the parent.
```

### 82:F35E

Small $1C detaches when the parent health low bits reach zero.

```asm
; Source    M   X   Instruction       Interpretation
82:F35E   8   8   LDA #$02
82:F360   8   8   STA $01           ; Select tracking.
82:F362   8   8   LDA #$04
82:F364   8   8   STA $12
82:F366   8   8   LDA $7F8231
82:F36A   8   8   STA $18
82:F36C   8   8   LDA #$33
82:F36E   8   8   STA $16
82:F370   8   8   LDA #$02
82:F372   8   8   JSL $848F07       ; Start selector two.
82:F376   8   8   LDA $7F8331
82:F37A   8   8   STA $11
82:F37C   8   8   REP #$10
82:F37E   8  16   LDX $0C           ; Follow the parent link.
82:F380   8  16   LDA $002A,X
82:F383   8  16   BEQ $82:F389      ; Any nonzero parent +$2A clears local bits, unlike the middle component sign test.
82:F385   8  16   LDA #$0E
82:F387   8  16   TRB $11           ; Clear mask $0E.
82:F389   8  16   LDA $0027,X
82:F38C   8  16   AND #$7F
82:F38E   8  16   BNE $82:F3AA      ; Keep tracking while parent health is nonzero.
82:F390   8  16   LDA #$04
82:F392   8  16   STA $01           ; Select detached movement.
82:F394   8  16   LDA $7F8331
82:F398   8  16   STA $11
82:F39A   8  16   LDX #$0100
82:F39D   8  16   STX $1A           ; Set horizontal speed +256.
82:F39F   8  16   LDX #$0200
82:F3A2   8  16   STX $1C           ; Set vertical speed +512.
82:F3A4   8  16   STZ $1F
82:F3A6   8  16   LDA #$10
82:F3A8   8  16   STA $1E           ; Acceleration is $10.
82:F3AA   8  16   SEP #$10
82:F3AC   8   8   JSL $848EEA       ; Advance the local selector.
82:F3B0   8   8   JML $8280B4
```

### 82:F3B4

Small $1C bounds test.

```asm
; Source    M   X   Instruction       Interpretation
82:F3B4   8   8   JSL $82806E
82:F3B8   8   8   BCC $82:F3BE      ; Inside allows the movement helper.
82:F3BA   8   8   JML $828398       ; Outside clears the detached part.
```

### 82:F3BE

Small $1C moves with intermittent presentation.

```asm
; Source    M   X   Instruction       Interpretation
82:F3BE   8   8   JSL $828174       ; Run the movement helper.
82:F3C2   8   8   LDA $0B9B
82:F3C5   8   8   LSR A
82:F3C6   8   8   BCC $82:F3B0      ; A clear counter bit takes the shared presentation tail.
82:F3C8   8   8   RTL
```

### 82:F3C9

Small $1E dispatch.

```asm
; Source    M   X   Instruction       Interpretation
82:F3C9   8   8   LDX $01
82:F3CB   8   8   JMP ($F3CE,X)     ; State four clears the slot immediately on the next dispatch.
```

### 82:F3D4

Small $1E tests the parent activity byte.

```asm
; Source    M   X   Instruction       Interpretation
82:F3D4   8   8   LDA #$02
82:F3D6   8   8   STA $01           ; Set tracking state.
82:F3D8   8   8   LDA #$04
82:F3DA   8   8   STA $12
82:F3DC   8   8   LDA $7F8231
82:F3E0   8   8   STA $18
82:F3E2   8   8   LDA #$33
82:F3E4   8   8   STA $16
82:F3E6   8   8   LDA #$03
82:F3E8   8   8   JSL $848F07       ; Start selector three.
82:F3EC   8   8   LDA $7F8331
82:F3F0   8   8   STA $11
82:F3F2   8   8   REP #$10
82:F3F4   8  16   LDX $0C           ; Read the owner pointer in word X.
82:F3F6   8  16   LDA $0027,X
82:F3F9   8  16   BPL $82:F3FF      ; Parent health bit seven gates a local flag clear.
82:F3FB   8  16   LDA #$0E
82:F3FD   8  16   TRB $11
82:F3FF   8  16   LDA $0000,X
82:F402   8  16   BNE $82:F41E      ; If the parent remains active, X still addresses the owner.
82:F404   8  16   LDA #$04
82:F406   8  16   STA $01           ; A cleared parent schedules phase four.
82:F408   8  16   LDA $7F8331
82:F40C   8  16   STA $11
82:F40E   8  16   LDX #$FEE0
82:F411   8  16   STX $1A           ; Install -288 as a speed.
82:F413   8  16   LDX #$0200
82:F416   8  16   STX $1C           ; Set +512 and leave X=$0200 on this branch.
82:F418   8  16   STZ $1F
82:F41A   8  16   LDA #$10
82:F41C   8  16   STA $1E
82:F41E   8  16   LDA $0001,X       ; X only still addresses the parent on the active branch. The just-cleared branch reaches this read with X=$0200.
82:F421   8  16   BEQ $82:F454      ; Zero skips the action-dependent selection.
82:F423   8  16   LDA $0002,X
82:F426   8  16   CMP #$04
82:F428   8  16   BNE $82:F437      ; Compare the observed action with four.
82:F42A   8  16   LDA $002C,X
82:F42D   8  16   BEQ $82:F450      ; A zero startup pulse skips the selector change.
82:F42F   8  16   LDA #$03
82:F431   8  16   JSL $848F07       ; Start selector three.
82:F435   8  16   BRA $82:F450      ; Continue with the animation step.
```

### 82:F437

Small $1E selects a different animation for action six mode zero.

```asm
; Source    M   X   Instruction       Interpretation
82:F437   8  16   CMP #$06
82:F439   8  16   BNE $82:F454      ; Skip when the observed action is neither four nor six.
82:F43B   8  16   LDA $002C,X
82:F43E   8  16   BEQ $82:F450      ; Only a startup pulse changes the selector.
82:F440   8  16   LDY #$0003
82:F443   8  16   LDA $001F,X
82:F446   8  16   BNE $82:F44B      ; Nonzero mode keeps selector three.
82:F448   8  16   LDY #$0007        ; Mode zero chooses seven.
82:F44B   8  16   TYA
82:F44C   8  16   JSL $848F07       ; Set the selected animation.
82:F450   8  16   JSL $848EEA       ; Advance the selector.
82:F454   8  16   SEP #$10          ; Restore byte indices before presentation.
82:F456   8   8   JML $8280B4
```

### 82:F45A

Small $1E phase four.

```asm
; Source    M   X   Instruction       Interpretation
82:F45A   8   8   JML $828398       ; Clear directly. No separate movement pass is called here.
```

## Sources

- `EnemyExtractor/Data/catalog.json`
- `docs/bosses/X1.md`
- `docs/enemies/common-enemy-roster.md`
- `XSharp.LevelSandbox/Assets/Levels/X1/01.xlevel`
- `XSharp.Enemies.X1/Roster.cs`
- `docs/parity/native-code/x1/x1-proximity.md`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `XSharp.Bosses.X1/Module.cs`
- `tools/parity/test_x1_anglerge.py`
- `tools/parity/test_x1_anglerge_window.py`

## Open questions

- Both records are present as original_object. BaseEngine.AddObjectEvent first tries registered content. The examined X1 enemy roster, X1 boss module and fallback switch have no $21 creation route. This agrees with docs/bosses/X1.md. The static path does not prove gameplay parity.
- Only placement bytes $80 and $82 were found for this selector. A high-bit-clear start goes directly to combat without saving bounds here. No assumption is made about external initialization for that branch.
- At both entrances the camera left edge equal to X minus 256 waits. One pixel farther locks X minus 160 through X minus 144 and Y=425..505. Three child pointers receive an 80-pixel offset. The rise subtracts 264 subpixels on 78 calls through t81. SEP #$30 reduces X before each high-byte adjustment, directing page writes to $31,$31,$51. The normal child coordinates do not borrow across pages. A forced Y of 512 exposes the missed high-byte update. Under synthetic saturation an item search can return $1928, aliasing the first part and writing +$2B into the next small slot. Two failed small searches can write to $1D08, the event lane. The pressure controls stop before dispatching artificial occupants.
- With row 19, X=2959, camera (2862,505), seed zero and $0C32=1, attack two opens on t103. The original publisher stages channels 7 and 6 for $2128/$2129 with runs of 112,112,1 and mask $C0. Row 106 alone has an ordered pair of 162 and 162. On t104 the body writes $88,$08,$00 to $2123..25 and $07,$00 to $212E..2F. The script begins on t153, changes on t213,303,333,363 and ends on t423. After the hold through t439 the close finishes on t460 with mask zero. The ordinary low toggle never selects the $CB82 template. These counts describe the fixed-camera CPU trial. Ordered pairs are not a measurement of clipped pixels or display latency.
- Clearing $0C32 at t156 with the player at (2974,653) admits both angle tests at threshold 18. (2942,663) misses. The latch increments on further qualifying calls and reaches 28 at cleanup on t190. A fresh reservation on t211 precedes the late override to six and remains set through the exit at X=2862 on t241 after 28 moves of -1024 subpixels. Returning X to 2960 on t262 gives four, versus two when only the reservation is cleared. No external player or camera updates run in this branch. The high byte of +$3B remains one when the low byte reaches zero at t125.
- A centered ID zero pellet against one body HP on t104 allows the window setup first. Body phase four closes it on t105. Horizontal and vertical boundaries are inclusive at 50 and 29 pixels, with one more pixel missing. The 64 HP control leaves $BF with the damage flag set and timer nine. A one-HP middle part instead closes the window on the same t104 before setup. Body defeat stops before the unmapped $84:A46D write at t112. An independent terminal timer of one restores the saved bounds, makes three drop requests and clears the body. Its clock label 225 extrapolates the timer, without simulating the intervening device work.
