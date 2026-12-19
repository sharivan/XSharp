# X3 Mine Tortoise

The X3 packet `x3/1c-mine-tortoise` identifies event `1C` at `$07:CB66` in revision `B226F7EC59283B05C1E276E2F433893F45027CAC`. Static review of the supplied source covered the following paths.

- `$07:CB77..CC5F` stores the spawn point. The two inclusive 96-pixel tests on each axis prioritize return over pursuit. A return stroke checks only horizontal distance against 16 pixels and allows eight strokes.
- `$07:CC60..CD16` and selectors 0 through 2 at `$3F:9BD9` give a 90-update drift, six-tick poses and four moving poses per stroke. Steering uses the integer ratios at `$04:D308`, octants at `$06:B42C`, velocity at `$06:E18E` and signed deceleration at `$07:CE27`.
- `$07:CF4E..CFEA` and `$01:F64B..F6DC` allocate effect 0C. Drift releases bubbles on updates 8, 30 and 60. Two wake bubbles use the opposite heading on eligible even ticks. The old lob profile assigned mine body images to a damaging shot. This controller keeps those poses on the body.
- `$07:CD27..CE26` tests two upper corners on lethal damage. With space above, the same object takes 16 HP, suppresses contact and weapons for 30 updates, rises and bobs at the surface. Selectors 3 and 4 use frames 11 through 22. Both the release and final destruction call the shared explosion helper and request another cue 23.

## Coverage and limits

The `X3MineTortoise` integration cases exercise acquisition edges, return priority, drag, turning, drift, bubble allocation, damage conversion, sound requests and bob timing. The earlier idle implementation could neither move nor enter its mine phase.

This is a functional translation with engine terrain, hit processing, item drops and culling. Water uses the existing X3 stage surface helper with a map fallback. The single surface splash, debris, alternate water line, native weapon damage row, effect scheduling and exact collision ordering remain unverified or omitted. Bubble rendering reuses the existing Frost bubble sheet. No emulator or whole-scene comparison was performed.
