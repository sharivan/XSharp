# B195. X at the first Kaiser missile contact

## Evidence from both opening runs

Use the [missile capture pair](b195-kaiser-engine-missiles.md) and the
same actor pass as the [held controller study](b195-kaiser-engine-death.md).
Read producer `ROOT+t` on display `ROOT+t+1`. The two original runs
agree on the complete opening framebuffer sequence and projectile records.
The local inspection covers 38 displays and a 256 × 224 raster.

| Visit | X submission | Palette | Opaque pixels |
| --- | --- | --- | --- |
| 143–148 | Rising shot 34, right | OBJ 9 | 515 |
| 149 | Same shot on lethal contact | OBJ 9 | 515 |
| 150–178 | Defeat 51, left | OBJ 9 | 548 |
| 179 | Last defeat image | OBJ 8 | 548 |
| 180 | Absent | — | 0 |

The missile occupies queue 4. X uses the fixed list. The impact uses
queue 0. For each contested point the leading opaque OAM entry wins.
X covers 57 missile pixels over the interval. The impact covers 2,356
missile pixels and eight player pixels. The eight occur together on t149.
Checking the three-object composite against all other OBJ and the
priority bits of both backgrounds gives these physical winners.

| X | Impact | Missile | Other OBJ | BG1 high | Total |
| --- | --- | --- | --- | --- | --- |
| 19,943 | 6,525 | 3,585 | 1,746 | 41 | 31,840 |

Read the visible color at every point from the native display and require
the BGR555 value of that winner. The [reference](b195-kaiser-engine-player.json)
covers the three submissions in isolation. Each window stores separate
SHA-256 digests of one byte of coverage per pixel and little-endian BGR555
words. A set high bit marks opaque ink, including black. Transparent words
are zero. These are localized checks of layer order and color. They do
not establish whole-frame or audio parity.

## Engine behavior

Before the change the game submitted 548 defeat pixels at t149, one
visit before the original release of the rising shot. The shared defeat
image occupied rows 52–87. The captured rows were 50–85. Correcting
that offset still left one pixel on X's face in the shot pose ($7BDE
instead of $2597), and 19 white pixels in the final flash ($7FFF
instead of $7FF3). Four packaged tests reproduced the first divergence
with and without the optional player banks and the native slot setting.

X retains the facing of his outgoing rising shot for the first display
of a lethal X3 actor contact. This changes only presentation. It leaves
health, recoil, input, the freeze and the [death clock](b195-kaiser-engine-death.md)
in the contact update. The original damage path distinguishes direct death
and contacts with other games or riders.

The ordinary pose selector at $06:B268 points to $05:CE45. Both rows
use three transfers, with the final row ending early. Check their bytes
against the live VRAM for every submitted pose. The private extraction
adds 2,562 bytes and preserves the Triad Thunder and Ray Splasher banks.
Use the normal two-white remap for the shared player palette. Keep the
raw indices for the death flash. Older packages use the shared cut with
the corrected anchor. Their two palette differences remain.

The observed route has no armor. For a separate extraction control,
project the lists $00, $18, $5D, $5F and $5E at (32,32) facing right
on the observed VRAM. Compare these projected indices with the real
base, helmet, arm, leg and body textures on each of the three palette
and pose combinations. Mixed-game sets keep their existing armor layers.

## Repeat

Use the private inputs and environment variables from the
[missile study](b195-kaiser-engine-missiles.md). In `tools/parity`,
run `python -B -m unittest test_x3_kaiser_engine_shots.PhysicalImpact`.
Only regenerate the player evidence with
`python -B test_x3_kaiser_engine_shots.py --write-player` after reviewing
the source and capture pair. In Release run
`MissileContactPreservesPlayerPoseAndOrderThroughTheFlash` and
`ContactTransfersRetainTheFiveArmorListsAndRejectMixedSets` together with
the horizontal dash, Triad Thunder, Ray Splasher and death controls.
