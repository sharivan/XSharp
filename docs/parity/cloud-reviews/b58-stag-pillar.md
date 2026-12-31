# B58 · X2 Stag pillar at the left edge

**The pillar is visible even when its origin is outside the screen.**
In [Stag Final Climb](../stag-final-climb-source.json) the last pillar,
stage 04 event 67, contributes 439,735 opaque pixels over 321
displays. Every one matches the OBJ-only view and differs from the
background-only view. The latter uses 19–35
colors per display and has zero black pixels across all 333
samples. The movie passes this pillar twice without triggering a descent.

At display 2402 its origin is (−9, 295). Clipping leaves **163 pixels**.
A test that discards an off-screen origin would lose this entire sample.
This is a check for the host renderer. No host failure was demonstrated.

## What to compare

Display 0 is the saved state. The unmodified movie supplies inputs.
Coordinates are 256 × 224 buffer positions, with Y increasing downward.
The first OAM column gives the range of first physical slots occupied by
the pillar. Counts sum opaque screen coordinates once per display.

| Displays | Count | Origin X | Origin Y | First OAM | Total OBJs | Pixels per display | Pixels |
|---|---:|---:|---:|---:|---:|---:|---:|
| 844–1022 | 179 | -9 to 33 | 220 to 305 | 23–43 | 1,810 | 236–3073 | 352,107 |
| 1107–1144 | 38 | -9 to 0 | 273 to 304 | 28–34 | 212 | 236–723 | 15,604 |
| 2402–2505 | 104 | -9 to 7 | 273 to 305 | 21–32 | 606 | 163–1052 | 72,024 |

The 2,628 matching physical OBJs have priority 2 and use OBJ4.
At every measured pillar pixel, the search over all 128 records finds
exactly one opaque candidate. There is no observed rider overlap here.
The first and last displays of each interval give six checks. Colors are
BGR555 words reconstructed from the screenshots and checked against
CGRAM for the pillar. The BG column uses an independent replay with all
four OBJ priorities disabled.

| Display | Origin | Pixels | Screen point | OAM | Index | Pillar | BG |
|---:|---|---:|---|---:|---|---|---|
| 844 | (23, 299) | 659 | (23, 219) | 35 | `$C4` | `$2E17` | `$18E4` |
| 1022 | (0, 305) | 236 | (0, 209) | 26 | `$C7` | `$18EB` | `$0083` |
| 1107 | (-3, 299) | 268 | (0, 219) | 30 | `$C6` | `$1D4F` | `$08A3` |
| 1144 | (-1, 304) | 236 | (0, 208) | 32 | `$C7` | `$18EB` | `$0083` |
| 2402 | (-9, 295) | 163 | (0, 215) | 26 | `$C5` | `$29B3` | `$14E7` |
| 2505 | (-1, 305) | 221 | (0, 209) | 26 | `$C7` | `$18EB` | `$0083` |

## Camera timing

Across the 3,488 low-WRAM samples, slot `$1518` holds selector `$12`
on 797–1249 and 2390–2596. Its contact substate at `+$02` stays zero.
The two allocations, two initializations and two transitions to release
leave 654 consecutive active pairs. The isolated CPU test starts at
`$00:D834` on each pair with the preceding sample, D=`$1518`, DBR=`$06`,
M8/X8, decimal clear and queue 4 empty. It accepts 321
and rejects 333. All markers match the recording.
Each accepted visit has `+$0E = $81` and `$1518` at `$07C0`. A stale
queue word can remain after rejection, so checking the pointer alone
would be insufficient.

The gate checks the camera **before** scrolling. The new camera places
the accepted parts on the following display. Replacing the first camera
with the second changes exactly these six decisions.

| CPU visit | Y before scroll | Y after scroll | Accepted | Display checked |
|---:|---:|---:|---|---:|
| 842 | 307 | 303 | no | 843 |
| 1021 | 301 | 305 | yes | 1022 |
| 1105 | 307 | 303 | no | 1106 |
| 1143 | 300 | 304 | yes | 1144 |
| 2400 | 307 | 301 | no | 2401 |
| 2504 | 302 | 305 | yes | 2505 |

The [platform routine](../native-code/x2/x2-pool-f59a-12.md) starts the
actor at (2544, 1544) plus 88 on Y. The rectangle covers −96 through 351
on X and −80 through 303 on Y. The observed queue index is 4. The
indirect word at `$00:D893` selects `$00:D8DA`. A full queue would
suppress the pointer write. No such loss occurred in this sample.

```text
ROM     SNES      M  X  Instruction        Role
015F80  02:DF80   8  8  LDA $7F8258       Read the tile bias for resource $58.
015FF3  02:DFF3   8  8  JML $00D834       Enter the camera gate from the active path.
005848  00:D848  16  8  SBC $1E60         Subtract camera top after SEC and LDA $08.
00584F  00:D84F  16  8  CMP #$0180        Compare the Y delta plus $50.
005852  00:D852  16  8  BCC $00:D87E      Carry clear accepts the shifted range.
0058E6  00:D8E6  16  8  STA $07C0,X       Store D at twice the previous count.
```

## Art and host

Stage 04 selectors 1, 2 and 3 start at `$2A:B7F9`, `$2A:B812` and
`$2A:B83D`. All produce the same 768 bytes from resource `$58`, sent
in two 384-byte runs to VRAM words `$6480` and `$6580`. The attribute
at `$7F:8358` is `$28` and the bias at `$7F:8258` is `$48`.
Group `$52` pose zero points to `$10:83EF` (file `$0803EF`). Its 22
parts occupy 32 × 176 around pivot (16, 96), with 5,405 opaque points.
Both runs and OBJ4 from `$05:BA20` (file `$02BA20`) agree with every
sampled VRAM and CGRAM pair, including the 12 boundary controls.

The in-memory ARGB digest agrees with the
[host frame test](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp.Tests/X2StagPillarTests.cs#L36-L48) at `79557df3a`.
Its [gate](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp/Engine/Entities/Objects/X2SinkingPlatform.cs#L236-L243) has the same bounds. Check the
[animation lookup](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp/Engine/Entities/Objects/X2SinkingPlatform.cs#L54-L79), [draw request](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp/Engine/Entities/Objects/X2SinkingPlatform.cs#L189-L193)
and final clipping with the examples above. The native actor requests
queue 4. This [host class](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp/Engine/Entities/Objects/X2SinkingPlatform.cs#L12-L34) specifies palette 4 and
inherits the [default queue](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp/Engine/Entities/Sprite.cs#L146-L151),
which yields null for X2. This is a source difference. Its visible
effect on a rider remains open. Windows, contact during descent, the
other seven pillars, the reported lava view and sound remain untested.

## Reproduction

The [observer](../../../tools/parity/linux_x2_stag_pillar.py) uses
Linux BizHawk 2.11, Lua 5.4, Xvfb, muted audio, the movie's BSNESv115+
core and three new private processes. Normal, BG-only and OBJ-only
playbacks agree on the sampled frame logs and WRAM, VRAM, CGRAM, OAM
and APURAM hashes. Low WRAM also matches [the earlier run](linux-wram.json).
The [numeric receipt](b58-stag-pillar.json) records a digest of the
per-display counts and the six boundary points. The logs report
Waterbox MemoryBlock hash warnings / X11 BadMatch warnings per run
(background 1/2, normal 1/2, objects 1/2). Each process completed the full requested prefix.
This comparison establishes repeatability on the pinned build.

Run from the repository root with Pillow. With neither private path
set, the generator checks the report against the numeric receipt.
To collect a new set, supply both paths below and add `--capture`,
`--emulator /path/to/EmuHawk.exe` and `--cx4 /path/to/firmware`.
Use the private [low-WRAM run](../../../tools/parity/linux_wram_reference.py)
for `XSHARP_TEST_SCENE_DIR`, a fresh non-Git directory for
`XSHARP_TEST_X2_STAG_PILLAR` and the unheadered USA ROM for
`XSHARP_TEST_ROM_X2`. The optional `--check-host` reads the pinned Git
object. Use `--write` to regenerate the files.

```sh
python -B tools/parity/linux_x2_stag_pillar.py --private "$XSHARP_TEST_X2_STAG_PILLAR" --scenes "$XSHARP_TEST_SCENE_DIR" --check-host
python -B tools/parity/test_x2_stag_pillar.py -v
```
