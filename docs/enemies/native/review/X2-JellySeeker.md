# X2 Jelly Seeker body animation

The local X2 image matched the SHA-1 in `docs/enemies/native/jelly-seeker-source.json`. The body at $2A:C65F–C673 checks the previous decision. It starts selector 3 on entry to swimming and advances the current script on consecutive swims. The retained JellySeeker animation table at $2F:C638 gives frames 6, 7 and 8 for 15, 15 and 12 updates. Selecting 0 instead showed frames 0, 1 and 2.

The discharge handler at $2A:C6D9–C702 advances selector 2 before checking the cue and counter. On expiration it resets the collision and state fields without loading another script. Update 179 emits the last cue on frame 5. Update 180 returns to choosing on frame 4, which the previous reset to selector 0 replaced with frame 0.

`X2JellySeekerReviewTests` checks a full swim loop across two movement decisions and the last discharge marker through the next swim. This is a static body review. Companion allocation and rendering, death effects, combat and live playback remain unverified.
