# Hanged Reploid damage zones and surviving head

The X2 USA ROM (SHA1 `637079014421563283CDED6AEAA0604597B2E33C`)
selects separate support, head and torso weapon receivers. A torso hit leaves the
head suspended. A head hit leaves a falling headless body. Hitting the support
releases the intact actor or the surviving head. These are dismemberment branches;
the earlier description of `$01:C0EE` as a parasite-infection branch was wrong.

The dispatch table at `$01:BE45` is ordered `BE4F, BE9A, BF3C, C08D, C0EE`.
In particular, state 6 is the headless body and state 8 is the surviving head.
The collision descriptor order is support (`C2E0`), head (`C2EA`), torso (`C2F4`),
whole actor (`C2FE`). Addresses and hashes are in [the source record](hanged-reploid-source.json).

The head watches X, chooses horizontal facing there, and starts selector 8 when
the horizontal distance is below 48 pixels. Its animation event `$40` allocates
projectile 03. This does not emit a launch sound. The shot starts at an integer
owner offset of (+/-5,-5), preserves the allocated slot fractions, travels at
(+/-1,+2) pixels/update, and uses selector 9. Terrain contact snaps its position,
selects impact animation 10 and queues common command `$41`. Damage during the
impact uses the animation event flags before advancing the animation cursor.
The torso explosion queues `$23`; its next update emits five fragments with
subtypes `98,97,96,95,94`, using the original group 0D fragment poses.

## Evidence and checks

`MMX2_HangedReploid_DamageCapture.lua` loads an initialized native Stage Select,
selects Morph Moth, traverses the opening with Right/B, fires one ordinary Y shot,
and approaches with normal movement. It does not write actor, camera, VRAM or
palette state. The retained capture contains 733 active body records, 570 active
projectile records, 12 projectile allocations and 12 impact sound requests.

Pure controller tests compare the recorded position, velocity, HP, state, step,
animation address/timer/frame/flags and facing for the body, and position/state/
animation for the projectile. Supplied inputs are recorded player X, native tick
cadence, the accepted torso hit and the native flat-floor impact update. The
previous 1,013-record intact release/hop fixture continues to match.

These fixtures do not prove full-game collision, weapon-slot timing, global RNG,
camera or stage parity. Support graphics/allocation, native weapon/drop tables,
slope/region physics and complete native scheduling remain pending. The engine
weapon adapter queues accepted overlaps and preserves its notification path;
its transient dismemberment marker does not kill the surviving entity.

The full suite has 2,472 passing tests, 24 skipped and the same 25 existing failures
as before this milestone. The suite is not green. The DX9 imported-stage check passes explicit real-weapon torso/head receivers,
five fragment sprites, the red diagonal projectile, cached impact and explosion
cues, no gameplay audio loading, and a 180-update body/projectile/RNG/cue state
replay. The test positions its weapon for receiver checks; it is not an ordinary-
input paired-stage reproduction.

## Native sound assets

Common command `$41` is now named `Hanged Reploid Projectile Impact`. The extractor
renames its clip and individual `.clip.json` together and updates bank/cache
references. The original-to-semantic map remains in `docs/native-audio-renames.json`.
No audio was re-encoded for this naming update.
