# X1 Creeper release

The existing object 1F translation already handles the waiting and airborne
states. The X1 USA dispatch at `$82:A9C9` sends mode 2 to the return at
`$82:AA22`. The parent owns the release. Initialization loads the signed
horizontal velocity from the facing bit and the magnitude at `$86:CB64..CB69`.
Mode 4 at `$82:AA23` calls `$82:81E8`, which subtracts 64 subpixels from
the stored vertical velocity each tick for this actor. The air script at
`$AF:B970..B97A` repeats frames 8, 9 and 10 at two ticks each.

`CreeperReleasePreservesLaunchSpeedAndStartsTheAirLoopOnce` covers the
adapter in the engine fixture. It releases before spawn notification or
after seven held updates, then checks position, both velocity conventions,
direction and animation through the first loop and the following tick.
The timing of spawn notification is an engine boundary. The test drives
release directly and does not validate parent scheduling, damage handling,
terrain contacts or live gameplay. No controller change was warranted.
