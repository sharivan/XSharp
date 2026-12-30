# B162 · A moving scrap shot after the first Pararoid turn

Three contacts cost one HP each on this controlled path. The first
two come from attached parts. The last comes from a shot in a separate
pool. Its trajectory can pass over stationary X. This distinguishes
the objects by the actual writer even when the HP change is the same.

All visit numbers below are relative to the end of the 568-input Slope
Jumps recording. These are private continuations after detaching the
movie. They do not locate the player in the field report.

## Inputs and state

Use the first 425 inputs of the [existing room control](b164-pararoid-stacking.md).
The earlier [primary continuation](b162-pararoid-scraps.md) defeats
the chassis and has no occupied projectile slot at any of its 1,147
end samples. A second continuation holds Right from +426 to +915 and
adds Jump at +509..531. X stays at 28 HP through +541 and 27 for the
remainder of those 915 visits. Its sampled projectile pool is also empty.

To reach a real shot, keep the second route through +915, hold Right
through +1110, then Left through +1192. Release all buttons until +1231.
Hold Jump alone at +1231..1240. This requires no change to any actor,
random draw, camera or HP.

The CPU starts the longer check at +664, before the first selection.
Use the actor links from stage 01 marker 62 and the tube opening from
the existing control. Restore low WRAM, the bindings and the four
integer X/Y pairs in the relative ring at `$7F:CD91` from the last
four samples. The CPU runs `$00:98EE..9901` each time followed by
the HUD acknowledgement at `$00:D564..D568`. Presentation counters
are consumed separately. The comparison covers the logic clock
`$09CC` and each byte of `$09D6..$1D17`, including actor HP and
status, weapon, projectile and effect pools. It does not use future
WRAM to advance gameplay.

The new private normal and objects-only runs both reach 1,809
samples. Their first 1,484 low WRAM samples reproduce the complete
turn through +915. All 576 CPU predictions from +665 through +1240
match in the selected interval, 2,840,256 individual byte checks.
Both captures have the known Waterbox hash warning and two X11
BadMatch warnings each. The two domain logs, state logs and low
WRAM histories agree. Display visibility is a separate
[composition check](b162-pararoid-shot-display.md).

## Which part hit X

The direct page at `$08:D9E9` identifies the actor that changes HP.
Read the absolute descriptor-center difference and its limit immediately
before `$08:D902` and `$08:D949`. Each table pair gives distance / sum
of half sizes, in pixels. Failing the first comparison skips the second.

| Visit and fork | Owner | Descriptor | Origin | X origin | Horizontal | Vertical | HP |
|---|---|---|---|---|---:|---:|---|
| +542 | Upper guard `$0D98` | C3FD | (3024,444) | (3017,396) | 2 / 22 | 21 / 22 | 28 → 27 |
| +542 guard strength zero | Center `$0E58` | C3C5 | (3022,444) | (3017,396) | 4 / 20 | 36 / 36 | 28 → 27 |
| +1108 | Arm `$0ED8` | C407 | (3035,381) | (3064,431) | 26 / 27 | 35 / 39 | 27 → 26 |
| +1234 | Shot `$1318` | DE64 | (2990,408) | (2977,417) | 13 / 10 | skipped | 26 |
| +1235 | Same shot | DE64 | (2986,409) | (2977,412) | 9 / 10 | 2 / 17 | 26 → 25 |
| +1235 omit Jump | Same shot | DE64 | (2986,409) | (2977,431) | 9 / 10 | 21 / 17 | 26 |

At +542 the body slot `$0D18` still belongs to the attached
parasite. Its own horizontal check fails at 16 / 14. The guard hits
first. Replaying just this visit from +541 with either part's
strength cleared still gives 27 HP. Silencing the guard alone lets
the center take over exactly at the inclusive vertical edge. The
only byte difference at the end of that visit is `$0DBE`, the
strength changed for the test. Clearing both strengths leaves X at
28. The additional changes are `$09FF,$0A08,$0A62,$0A7B`.

At +1108 the arm has group `$14`, pose 36. At +1235 the shot has
group `$14`, pose 47. Silencing only the respective `+$26` strength
on either visit saves one HP. Apart from the test input only
`$09FF,$0A08,$0A41,$0A62,$0A7B` change in the compared interval.
Even with zero strength the shot begins its rebound.

## Selecting and dispatching the shot

The [selector](../native-code/x2/x2-shared-048607.md) saves a
distance band at `$04:8645`, draws at `$04:8648` and uses the low
three bits to select a script in bank 06. In the first pair below,
both branches reach the same random word. In the second pair the
CPU fork starting just before +1111 keeps Right.

| Visit and branch | X / chassis X | Distance | Random word | Script start | Action |
|---|---|---:|---|---:|---|
| +668 primary | 2923 / 3022 | 99 | 5B65 | 9 | Long jump 6 |
| +668 turn | 3064 / 3022 | 42 | 5B65 | 13 | Back jump 10 |
| +792 turn | 3064 / 2970 | 94 | 4D90 | 0 | Short jump 4 |
| +1178 reversal | 2998 / 3035 | 37 | 01CF | 17 | Wait 14 |
| +1220 keep Right | 3064 / 3035 | 29 | E614 | 7 | Short jump 4 |
| +1220 reversal | 2977 / 3035 | 58 | E614 | 15 | Shoot 12 |

* At +1221 `$04:88E6` reserves ID 6, subtype 0 in `$1318` at
  (3035,406). The projectile pass already ran. The slot still has
  state zero. Do not use the stale pose or pointer on this visit.
* At +1222 `$04:CD15` binds pose 47 and `$06:DE64`, then moves
  to (3032,406). The first replay missed just `$1329` on this
  visit. The initial low WRAM cannot supply the high resource
  table. Stage 01 load set 4 (`$1F18`) has entry `$12` at
  `$2A:B569`. Derive `$7F:8212/$7F:8312 = $00/$29` from this
  entry before dispatch. The body then has `+$18/+$11 = $A0/$2D`,
  different from the shot's base and attribute.
* On +1235 it enters state 4 with the old velocity
  `$FC80`. At +1236 `$04:CDD5` changes the horizontal step to
  `$01C0`, reaching (2988,409).
* Omitting only Jump leaves the same flight through +1235.
  X stays on the floor at (2977,431). The projectile remains in
  state 2 through +1240, reaching (2969,410). The jumping route
  has already bounced to (2995,413).

## Repeat

Use the private `XSHARP_TEST_PARAROID_DISPLAY` and
`XSHARP_TEST_PARAROID_TURN` roots for the two shorter paths.
With the approved `XSHARP_TEST_ROM_X2` image, run the following in
`tools/parity`. Set `XSHARP_TEST_PARAROID_SHOT` to a fresh directory
outside Git when collecting the longer pair. Omit the capture command
when reusing an existing pair.

```sh
python -B native_x2_pararoid_shot.py --shot "$XSHARP_TEST_PARAROID_SHOT" --capture \
  --emulator "$BIZHAWK" --movie "$SLOPE" --rom "$XSHARP_TEST_ROM_X2" --cx4 "$CX4"
python -B -m unittest -v test_x2_pararoid_shot
```

Without the long pair the same CPU test still predicts through +1240
and compares the observed part through +915. The Right-only, muted
strength and omitted Jump alternatives are synthetic CPU controls.
