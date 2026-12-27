# Spin Wheel drillable map-block investigation

User regression reference: the three blocks sealing the early life pickup in
Bubble Crab's stage. This investigation identifies the missing native actor;
the map-backed `func_breakable` adaptation is now implemented and regenerated.

X2 USA, headerless SHA1 `637079014421563283CDED6AEAA0604597B2E33C`:

- The retained stage03 native event list contains actor64 (hex), source variant24,
  at `(696,376)`, `(712,376)` and `(728,376)`. The life pickup is at `(710,442)`.
- These placed metatiles are ID1 with material34, not the existing BREAKABLE3C.
  The next metatile, ID2, is empty/non-solid. Merely letting the wheel clear all
  ordinary solid material34 would therefore be incorrect.
- Enemy/interaction directory80:FB8E maps actor64 to trampoline80:FE45, which
  calls02:D218. Initialization sets HP2, receiver row19 and collision descriptor
  06:DC0B (`00 00 09 09`). It has no separately drawn body: the level draws it.
- Receiver row19 is at06:F727. It reflects ordinary, semi/full and dash buster
  columns00/01/03/06 (`80`). Ordinary Spin Wheel0A deals1 and charged13 deals5.
  The remaining accepted columns are Shoryuken04=16 and Giga Crush0F=1.
  Purple buster is column1D, not04. Power alone does not imply acceptance.
- On lethal contact,02:D245 emits four debris requests throughD269, then invokes
  08:CBE5 and00:B69A before00:DB5C removal.08:CBE9 increments the placed16-bit
  foreground metatile word. This is a local replacement, not destruction of every
  shared template instance. Positive surviving contact requests native sound20.
- Debris requests use small actor37 and the source variant plus two1-bit RNG
  draws, OR80. Each successful allocation consumes those two draws; allocation
  failure ends the loop. The variant's visual meaning still needs review before
  translating it to an authored property; it must not become a runtime `subid`.

The runtime models the receiver as `Breakable` / `func_breakable`, controlling
only the placed map cells through existing map/save-state infrastructure. The
importer and additional regeneration hook emit semantic weapon names, damage,
bounds and replacements, without exposing native actor IDs or subids as entity
properties. All13 X2 runtime packages and editable projects were regenerated.
There is no Crab-only script or global change to material34.

`drillable-block-source.json` retains the exact code/table spans identified here.
Regenerate/check this receipt using `tools/parity/extract_breakable_source.py`.
No new live BizHawk run was needed to establish these bindings. Visual debris,
its exact allocation/RNG protocol and full native contact timing remain pending.
The receiver does not substitute an unrelated enemy explosion or guess RNG draws.

## Family audit

| Native family | Source behavior | Adaptation |
| --- | --- | --- |
| Small receiver64 | `02:D218`, HP2, centered half-size9x9, row19. Increment one map word. | 17 placements in stages01/03/10 use `func_breakable`. |
| Large receiver66 | `02:D2AA`, HP2, centered half-size17x17, same row19. Calls stage-relative map service2A:A811. | 14 placements in stage07 use `func_breakable` with four map writes. Source material1E selects recipe0B/map14; material21 selects recipe09/map32. |
| Ice Block40 | `03:CB2C`, HP8, row15 at06:F6B5, two damage stages and falling/terrain states. Spin Wheel and Speed Burner 0E/17 reflect. Converted ID23 deals one. | [Shared state, falling and two-stage damage](../../enemies/native/review/X2-IceBlock.md). |
| Wheel Gator barrier42 | `03:CF68`, HP32, the same row15. | [Four-column demolition and room release](../../enemies/native/review/X2-WheelGatorBarrier.md). |
| Crystal Block51 | `05:91CC`, multi-state motion/contact controller. | [Four motion routes and placed terrain changes](../../enemies/native/review/X2-CrystalBlock.md). |
| Wall52 | `29:97F4`, HP15, default row0F at06:F643, timed destruction and persistent recipes07/0A. Many weapons are accepted. | Keep separate; full animation/persistence adaptation remains pending. |
| Roader65 | `2A:DD32`, mobile enemy, HP7 and row01. | Not a terrain receiver. |

`Mmx2MapRecipes.ReadForeground` reuses the existing Slidame/Sea Canthller recipe
decoder. The ROM source check verifies both large-block presets against the
actual stage07 recipes. The shared catalog and Python hook use the same data.
Game-wide hooks run before stage-specific hooks and are idempotent.

The muted Direct3D9 fixture `tools/parity/run_breakable_smoke.py` uses the real
Crab package: proximity activation, anchored receiver positions, buster rejection,
ordinary wheel contact/HP1 intermediate state, local map replacements, save-state
continuation and unchanged asset caches. It caught receiver gravity and an
exclusive bottom/right contact boundary before delivery. This is engine
integration evidence, not original-game movie parity.

The final fixture additionally verifies that the neighboring unbroken receiver
keeps HP2, then a charged fragment destroys it in one contact (native damage5).
The separate slope regression covers12 individual materials in both directions
and eight full ramps. The general engine suite passed6750 tests, with17
environment-dependent skips; regeneration hook tests and shipped-package
placement/hash checks also passed. Sandbox and Demo builds completed with no
warnings/errors. Test execution was muted.

## X1 and X3

X1 boots/helmet terrain already uses the reviewed probes81:98F2 /81:9E97,
collision3C and placed-map increment84:9129. The exporter writes `breaksTo`.
Preserve that path instead of creating duplicate receivers over those tiles.

The X1 igloo retains its Tombot controller and deferred six-by-four map rewrite.
Its row11 at86:F15D now accepts Fire Wave0A=3 /14=4, Hadouken04=32 and Ride
Armor fists19=5 /1A=10, while rejecting buster fire. The Fire Wave receiver is
prepared; a playable Fire Wave controller remains separate work. Source receipt:
`../x1-breakables-source.json` (`extract_breakable_source.py --game X1`).

X3 requires individual review alongside Tornado Fang. Its ordinary/charged
controller source and graphics packet exists, but playable weapon and
map-specific destruction adaptations remain pending. Collision3C in X3 must not
automatically inherit X1 armor behavior or X2 row19. This audit does not claim
that every destructible object/trigger in all three games is finished.
