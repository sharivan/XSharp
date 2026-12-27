# X1 Intro checkpoint selection after losing a life

With one or more extra lives, the standard restart path preserves checkpoint 2. The game reloads X at (6767, 256) and the camera at (6639, 256). Checkpoint 1 would place both 3118 pixels farther left. The selector 2 therefore requires its own record.

This is a static reading of the two unmodified USA payloads plus the archived Intro recordings. No emulator was launched. None of the seven clips shows X dying or respawning after the carrier trigger. The positions are initialization coordinates before teleport descent, with no claim about final floor contact.

## Evidence and revisions

The package's level.json names USA 1.0. The seven movie manifests name USA Rev 1. All offsets below are SNES LoROM bus addresses. Both payload hashes exclude the optional 512-byte copier header.

| Source | SHA-1 |
| --- | --- |
| USA 1.0 | `449a00631208fbcc8d58209e66d0d488674b7fb1` |
| USA Rev 1 | `c65216760ba99178100a10d98457cf11496c2097` |

All seven archived scene.bin SHA-256 values matched docs/parity/x1-intro/0.json through 6.json. The bytes at $1F81 are 0 through clip 2 sample 116, 1 from 2:117 through 4:928, and 2 from 4:929 through 6:3107. This includes 5:0 and 6:0. Across these recordings, $1F80 is 2, $1F0B and $1F7F stay zero and no sample has ($D2,$D3) = ($04,$06).

## Why checkpoint 2 survives the restart

The following addresses use Rev 1 unless both revisions are listed.

1. The $0B marker at (3649,384) uses $81:FF22. It stores the low six bits of its parameter at $1F81 on crossing. The $0E placement at (6848,384) uses $82:FB36. At integer player X at least $1B60 (7008), it sets the requested camera limits and executes LDX #$02, STX $1F81 at $82:FB50â€“54. It advances the event to phase 1 and returns. The enemy allocation happens on a later dispatch.
2. At $80:9AC2 a zero $0BCF selects substate $D3 = $06. The death sequence increments $1F0B at $81:8B31. The $80:9B23 handler waits for that byte. At $80:9B3E the lives counter $1F80 selects two paths. Zero lives leads to $80:9B67 and $D2 = $0A. With lives remaining, $80:9B43 decrements only the byte at $1F80 and selects $D2 = $04, $D3 = $00, $D4 = $00. The adjacent $1F81 survives.
3. The clear at $80:DB3F starts at $0BA8 and writes $09D1 words, ending at $1F49 inclusive. The restart bypasses the stage-entry reset at $80:995D. The dispatch at $80:953F uses the $9544 table to select $80:9976, then the $997B table selects $80:9989. The $1F82 test at $80:99AF gates only the $80:DB5A event-data clear. The $80:99B7 call to $80:9D9E runs on either branch.
4. The loader calls $80:E68E to compute X, the relative record offset. It reads $1F81 as an unsigned byte and doubles it, adds that to the directory word for $1F7A, then reads the relative record offset at $86:A780 plus the result. Stage zero and checkpoint 2 select $001A + $0004 = $001E, then [$86:A79E] = $00AC. The record starts at $86:A82C. There is no operation here that changes selector 2 to 1.
5. $80:9D9E copies offsets 0 through 2 to $1F08â€“0A. The $80:E5F7 camera setup reads offsets 7 and 9 into $1E4D and $1E50. The call at $80:99FC enters $80:E673, which reads offset 28 into player-local $64 and words at offsets 3 and 5 into $05 and $08. The player initializer at $81:81F5 calls the same routine again.

| Function | USA 1.0 | USA Rev 1 |
| --- | --- | --- |
| $0B marker | $81:FF12 | $81:FF22 |
| $0E request | $82:FB2F | $82:FB36 |
| Death completed flag | $81:8B27 | $81:8B31 |
| Death substate | $80:9B39 | $80:9B23 |
| Check lives | $80:9B54 | $80:9B3E |
| Clear transient RAM | $80:DB55 | $80:DB3F |
| Select checkpoint resources | $80:9DB4 | $80:9D9E |
| Resolve record offset | $80:E6A4 | $80:E68E |
| Restore camera | $80:E60D | $80:E5F7 |
| Restore player | $80:E689 | $80:E673 |

## What the exporter misses

The directory at $86:A780 starts with the words $001A and $0022. Their difference gives four two-byte pointers in the Intro group. Both USA revisions have identical directories, Intro pointers and four 29-byte records.

| Index | Pointer location | Record | X position | Camera position | OBJ, BG, palette | Delay |
| --- | --- | --- | --- | --- | --- | --- |
| 0 | $86:A79A | $86:A7F2 | (128, 256) | (0, 256) | 0, 0, 0 | 14 |
| 1 | $86:A79C | $86:A80F | (3649, 256) | (3521, 256) | 5, 0, 1 | 10 |
| 2 | $86:A79E | $86:A82C | (6767, 256) | (6639, 256) | 7, 1, 3 | 10 |
| 3 | $86:A7A0 | $86:A849 | (8208, 895) | (7936, 768) | 0, 0, 0 | 10 |

The point 2 record has background position (3319, 0), scroll limits X = 0â€¦6912 and Y = 256â€¦256, forced background (0, âˆ’128) and scroll mode 0. The shipped resource index already includes (7,1,3). The point 2 camera's initial scan covers column 6848, so the existing carrier placement is within the newly loaded view.

The fourth record serves a separate mode. $80:9C79 sets $1F7F to 1, stage zero and $D2/$D3 to $02/$16. This selects $80:991B, where $80:995D clears $1F81 then $80:9960â€“69 assigns 3 if $1F7F is nonzero. This is separate from the ordinary extra-life path and from the $0E carrier event. A selector value 3 has a ROM meaning even when a gameplay-only package omits it.

At review time, MMXCore.LoadCheckpoints in MegaEDXCore/MegaEDX/MMXCore.cs inferred the count from type-2 IDs $0B and $02. The Intro's only $0B has subtype 1. The type-2 $0E placement is present at index 87 in events/native.json, so the missing piece is the checkpoint record selected by its controller. The stage also has a special-mode record at index 3. There is no missing $0B placement to synthesize. The existing exporter reads the correct pointer once it enumerates the desired point. These observations concern ordinary unexpanded X1 Intro only.

## Runtime handling

The exporter includes point 2 when the unexpanded X1 Intro contains
the type-2 carrier event. The ordinary restart list stops at 2. Point 3
belongs to a separate mode. The earlier two-point package remains
unchanged on disk. The loader adds the missing record in memory only
for the reviewed Intro identity, with native controllers enabled, the
original event and carrier placement, and the required graphics state.
An explicit third point in a package takes precedence.

Crossing the threshold records the respawn point before the enemy slot is
claimed. Selecting the record does not reload the map or reset the
current graphics. Reloading the stage later uses its spawn, camera,
graphics and teleport delay. The initial camera also covers the waiting
carrier. The importer can reuse that controller before activation without
claiming a second slot or repeating the spawn.

For replay startup the saved selector chooses the starting point. During
comparison the two observations remain independent. The reference comes
from the recorded RAM at $1F81 and the engine observation comes from
the current gameplay checkpoint. Neither side translates 2 to 1.
The crossing and initial state are observable in these clips. The
extra-life restart path still rests on static evidence.

## Independent data checks

| Span, inclusive | SHA-256 in both USA payloads |
| --- | --- |
| $86:A79Aâ€“A7A1 | `819f8807c8fa19f1d88225fcaa062caa9ebd22d341965901c49e81d3febeff4c` |
| $86:A7F2â€“A865 | `7528ac34318e8c8942b577da9fbf371d11629f654cee0ddbb23c8ca8cd73e7dc` |
| 35-byte offset resolver | `cd5becc3e98bee47af90d653308dc260126c5887575096cd4e6dff6a57dcf4ff` |
