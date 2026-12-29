# Wire Sponge weather orbs and climate commands

## B90 admission

The missing pedestals and the outdoor weather controller have different
placements. Stage 02 uses type three $20 parameter zero for events 8, 22,
72 and 82. Its small weather owner is $19. Registering the latter still
left both enemy-module configurations without a receiver. The first
admission controls failed, as did automatic weather in the high region.

The original dispatch at $04:98C5 uses a 64-HP solid receiver with no
contact damage. The standing and side push checks precede the first
weapon overlap. The tile group, seven poses and five color indications
come from the local stage-effect build. The first visit advances the
16-count pose delay to 15. The low-health change is strict below 32.

## Damage and feedback

The receiver at $06:F40A decides damage separately from climate. A
fixed overlap gives the following pairs. This does not imply that a
normal launch of each of these weapons can reach that overlap.

| Selection | Ordinary and charged column | Damage | Command | Feedback offset |
| --- | --- | --- | ---: | ---: |
| Crystal Hunter | $07 and $10 | 1 and 3 | 10 | 96 |
| Bubble Splash | $08 and $11 | 2 and 5 | 8 | 128 |
| Strike Chain | $0C and $15 | 20 and 5 | 0 | 64 |
| Speed Burner | $0E and $17 | 5 and 1 | 2 | 32 |

A duplicate still renews both clocks. With zero player HP, the receiver
issues the command but does not transfer its indication. The last
decrement to zero retains the old indication for that visit. A captured
orb does not run this countdown. A lethal hit leaves one visit before
the two groups of five fragment requests, followed by the item roll.
Ordinary retirement allows another admission. A spent pedestal preserves
the marker on departure.

## Queue, hold and movement

The $07:FD27 owner consumes a separate 16-entry ring. It can keep the
outgoing action, the new head and the visible light distinct. Consider
a prepared shot on visit two after marker 3 and the pedestal crossing.
Visits are counted from zero. The hit renews the timer to 600 before the
owner reduces it to 599 in its own pass.

| Marker | Shot | Queue after the hit | Light changes, visit then value |
| --- | --- | --- | --- |
| 8 | Bubble Splash | 0, 2, 4, 8 | 0→1, 21→0, 138→1, 222→3 |
| 8 | Strike Chain | 0, 2, 0 | 0→1, 21→0, 138→1, 602→0 |
| 22 | Crystal Hunter | 0, 4, 8, 10 | 0→1, 106→3, 188→2 |
| 22 | Speed Burner | 0, 4, 8, 6, 2 | 0→1, 106→3, 188→1, 270→0 |

The storm action requests a separate transfer actor. Exhaustion on
entry at marker 22 skips the hold and changes the Crystal Hunter
transition to visit 169. A vacancy one visit later does not restore
that request. The wind helper belongs to the projectile pool. On the
marker 8 route it sees the storm on 223, one pass after the change.
It subtracts 128 horizontal subpixels when X is moving. It preserves
both speeds and skips dead X and actions $10, $12, $4A and $4C.

## Scope

The original controls are `test_x2_weather_orbs.py` and
`test_x2_weather_commands.py` on the shared research branch at
`26639f6d`. Their controlled crossings and actor scans do not constitute
a continuous stage replay. The local regressions exercise admission,
the command ring and the receiver with and without slot pressure. The
storm transfer actor reports page requests. A comparison of the final
rain, wind, lightning, object priority, palette uploads and displayed
pixels is still required. The adjacent $2B lightning actor has its own
dispatch and remains outside this measurement.
