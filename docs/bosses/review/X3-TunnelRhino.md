# X3 Tunnel Rhino control

Event $55 on the supplied X3 revision B226F7EC59283B05C1E276E2F433893F45027CAC dispatches to $3F:E5E4. The initializer at $86:E432 gives assembly $25, graphics $1D, health 32 and receiver $18. The body overrides contact damage to 3 and empties the health bar during entry. The [stage 07 integration](tunnel-rhino/README.md) binds this controller in the optional X3 module.

## Body

- $3F:E617..E792 gates the initial and rematch rooms. Facing uses the original placement before the camera-relative move to (+208, -32). The body drops three pixels per update. Floor checks start strictly below camera Y + 152. Landing consumes 20 decrements and a separate zero check. Health increments every other update and release needs another two updates after reaching 32.
- $04:B94A and $04:B967 read the duration and marker stream for $3F:B8D8. Tick reads the current marker and advances the selector age on exit, including on a new selection. Selector 11 first exposes the end flag at age 76, selector 1 at 14 and selector 6 at 28. Selector 5 exposes the fire flag at 32..35. Selector 7 fires at 6..9 and loops after 62, with its first end marker at 56. The [selector review](tunnel-rhino/Timing.md) maps those markers and frame durations to the shared atlas.
- $3F:E85D..E925 and $3F:EB27..EB65 choose a four-pixel charge and an optional brake using bit 7 of world X. The brake moves before reducing speed by 64 subpixels. The zero-speed update takes the next branch. $02:D78E integrates both axes on entry. $02:D7F3 advances X alone during a charge, leaving the positive-down stored Y velocity at 3. A wall holds the body for 60 updates before the player recovery gate.
- $3F:E926..EAE3 and $3F:EB94..EBE0 select rush, charge or drills. HP below 12 skips the two random tests. The rush uses speed 5, contact damage 5 and receiver $0D. Its recovery requires palette completion and the selector 4 end marker. $3F:E793..E84E checks accepted damage after the action. Weapon IDs $07, $10, $18 and $21 select a distinct reaction. $02:DF64 restores the saved receiver on flash expiry. The existing saber study in docs/parity/x3-saber-damage-source.json independently identifies the ordinary receiver row.

## Projectile 26

$3F:EBE1..EC7C allocates from $02:D8DE. The projectile table at $00:F8D8 leads through $00:F9F7 to $08:AB9B. The host advances emitted Drill objects separately. Native creation and mode initialization are separate updates.

- $08:AC10..ACEC separates the upper and lower drills for 16 steps, waits 96 updates for those two and 160 for the middle drill, then accelerates horizontally by 64 subpixels to 4 pixels per update. Contact changes the horizontal register to +80 or -176 subpixels.
- $08:ACED..AD4B applies gravity to the carry object. MovePlayer requests the corrected player position. Grounding retires the object.
- $08:AD4C..AE68 selects spread offsets and velocities through $86:EFD6, $86:EFE7 and $86:E18E. On impact, arithmetic right shifts operate on the positive-up Y register before conversion. Release requests exactly one call to NotifyDrillRemoved. The body reserves three counts even on a partial or failed allocation. No synthetic timeout repairs that count.

## Initial isolated review, before stage 07 integration

Input carries camera and player positions, room checks, collision results and corrections, free projectile slots, available random bytes, palette status and accepted damage. Probes apply after the attempted move. The host must respect RandomReads, resolve weapon contacts against the current receiver before reporting Damage and schedule children with the correct owner. Damage amounts in branch tests include synthetic resolved hits to isolate the HP threshold. No weapon table, collision solver, RNG, slot scheduler, player control, music, graphics or palette service runs here. Defeat stops at a one-shot handoff. The rematch and previously cleared paths omit room bookkeeping. No scene parity, rendering, serialization round trip or playable encounter is established.

X3TunnelRhinoControlTests exercises the entry gates, landing and fill boundaries, charge and brake timing, both drill patterns, partial allocation, embedded drill motion, rush carry, receiver changes and defeat handoff. The isolated review did not execute these tests.
