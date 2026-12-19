# X3 Walk Blaster

Review used the supplied X3 image with SHA-1 `B226F7EC59283B05C1E276E2F433893F45027CAC`, the existing assembly $59 poses and the WalkBlaster entry in `docs/enemies/native/projectile-source.json`.

- $07:E65D–E78A starts 10 pixels above placement. Walk and reverse use separate scripts. The terminal flag is sampled on every update and the counter starts at six. Zero-flag updates probe clearance and support using different masks. $07:E88C–E931 applies the low-nibble displacement once per pose and chooses a crouch when the player shot count increases within 112 horizontal pixels.
- $07:E7E2–E877 and the script table at $3F:9D5E drive the high and low recoil poses. The low shot holds for 16 updates before the next decision. An active player shot repeats the low attack. `PlayerShots` uses the engine's live or spawning switch-blocking weapon convention as a proxy for $0A0D.
- $07:E932–E98F uses the pairs at $06:C2D3. High and low muzzles are 32 and 4 pixels forward with vertical offsets of -3 and +16. The existing successful-allocation cue is preserved. $3A:F980–FA47 gives horizontal speed 3, contact damage 1, two ticks per image, 64 contact updates and 32 further movement updates. Flight remains independent of the body.
- $07:E6CC–E6FE queues the next routine after lethal damage. The engine handles explosion and drops. The unsupported-center path applies quarter-pixel acceleration until its terrain probe detects support.

`X3WalkBlasterReviewTests.cs` covers reverse stepping, the seventh terminal update, both muzzle directions, the 111/112 boundary, repeated low fire, independent projectile expiry and death before a scheduled shot. These cases target the former idle controller and generic muzzle and lifetime behavior.

The current bridge retains engine body and projectile collision boxes, projectile handling on player contact, culling, generic death effects and drop distribution. Posture-specific receiver geometry, dust, native projectile blink rendering, weapon-specific special cases and exact slot ordering remain open. No full-scene or emulator parity claim.
