# X3 Mine Tortoise

The X3 packet `x3/1c-mine-tortoise` identifies event `1C` at `$07:CB66` in revision `B226F7EC59283B05C1E276E2F433893F45027CAC`. Static review of the supplied source covered the following paths.

- `$07:CB77..CC5F` stores the spawn point. The two inclusive 96-pixel tests on each axis prioritize return over pursuit. A return stroke checks only horizontal distance against 16 pixels and allows eight strokes.
- `$07:CC60..CD16` and selectors 0 through 2 at `$3F:9BD9` give a 90-update drift, six-tick poses and four moving poses per stroke. Steering uses the integer ratios at `$04:D308`, octants at `$06:B42C`, velocity at `$06:E18E` and signed deceleration at `$07:CE27`.
- `$07:CF4E..CFEA` and `$01:F64B..F6DC` allocate effect 0C. Drift releases bubbles on updates 8, 30 and 60. Two wake bubbles use the opposite heading on eligible even ticks. The old lob profile assigned mine body images to a damaging shot. This controller keeps those poses on the body.
- `$07:CD27..CE26` tests two upper corners on lethal damage. With space above, the same object takes 16 HP, suppresses contact and weapons for 30 updates, rises and bobs at the surface. Selectors 3 and 4 use frames 11 through 22. Both the release and final destruction call the shared explosion helper and request another cue 23.

## Release, damage and removal

- The swimmer at `$07:CD17` submits its image with the 32-pixel camera margin, then tests retention with the 64-pixel margin. The mine at `$07:CE0E` only submits. Both use player contact before weapon contact at `$07:CEEA`. An offscreen swimmer retires on the following dispatch without rolling an item.
- The descriptor at `$06:E315` selects receiver 03 (`$06:E583`). Weapon 03 deals 9 HP. Column 08 routes to a special handler without a direct HP debit. At zero HP the swimmer checks both upper corners against terrain `0x33` or higher. Free space changes the receiver immediately to 0E (`$06:E4EB`). During protection both contacts are suppressed. Afterwards the mine reflects entries with value `0x80`, ignores zero entries and accepts damage in columns 0E, 17, 19, 1A and 22 (hexadecimal). The damage extractor verifies both rows.
- The mine integrates acceleration before the speed limit. Its terrain box starts at (-12,-15) and measures 24 by 24. A collision takes precedence over the water test. The lower probe at Y+4 selects floating when strictly above the water line. The USA routine at `$02:DF16` uses Y=960 on 04 and Y=2096 or 512 on 11, switching at camera X=4096.
- A blocked release, lethal mine hit or terrain impact schedules `$07:D000`. The following update rolls health row 2, requests a small explosion and the second cue 23, then requests four fragments in order (poses 23, 23, 24, 24). No orientation rolls occur during allocation. The next update releases the slot.

## Coverage and limits

The `X3MineTortoise` cases check both sets of 38 weapon columns, acquisition, drift, steering, bubbles, player and weapon ordering, release protection, retirement, drop boundaries, limited effects and bob timing. Run `XSharp.LevelSmoke` with `--mine-tortoise` on the exported X3 levels 04 and 11 with and without `--original-object-slots`. These tests move the camera into the activation region and force lethal damage to isolate the transition.

- On 04 the swimmer starts at (2768,1264). The rising mine hits a roof on update 207, emits four fragments on 208 and retires on 209.
- On 11 the swimmer starts at (1872,2368). The mine enters pose 17 at Y=2091.9375 on update 270.

These timings are XSharp regression observations. Full per-frame comparison remains open, including native water enablement, the second water line, column 08 attachment, wake effects and damage feedback. The upper probe at Y-4 requests a one-shot splash and cue 14 on successful allocation (`$07:CF27`). Its group 1A selector 0 uses poses 0 through 6 at `$3F:AB1C`. The existing weapon effect package provides only bubble poses 7 through 12 from that group. Splash graphics and cue are pending.
