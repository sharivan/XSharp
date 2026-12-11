# Ray Bit admission, weapon contacts and item-drop RNG

The first Penguin begin RNG divergence moved from original frame216 to420.
This is a bounded gameplay-prefix repair, not a certificate for the whole movie.
The actual muted production replay still first differs in position/camera at381,
stored velocity at398 and HP at413. Exact X/Y/VX/VY matches222 of the833 input
results159..991. Startup through158 remains a separately aligned adapter boundary.

Three independent source-backed issues caused the early Ray Bit mismatch:

- The placement at(347,1173) enters the native32-pixel camera column at205;
  its initial controller runs at206. The old viewport-bounds admission waited
  until216. Both the legacy factory and regenerated `enemy_raybit` placements
  now use existing `SpawnOnCameraColumn`, `SpawnOnNear` and `Respawnable` policy.
- Native87:D607 advances AI before checking completed player projectiles.
  This actor opts out of automatic weapon-touch delivery when the selected
  physics profile completes player motion before actors, then performs its own
  weapon pass. Explicit public `Weapon.Hit`/`Hurt` semantics remain intact.
- Fatal87:D61C creates the explosion and invokes item-drop argument1. The old
  generic drop receiver only inspected the seed. The reviewed helper advances
  RNG once before selecting an item, even when the item band is empty or the
  entity list cannot allocate a drop.

The retained original WRAM and actor traces protect consecutive frames200..220:
pending allocation205, active206, HP4 until210, HP2 from211 through215, retired216.
Tests compare allocation/liveness, masked native HP, native controller phase,
facing and8.8 coordinates. They reject intentional corruption of these fields.
Native inactive slot bytes are not interpreted as live HP. The production runner
also checks all8 sound channels remain output-muted after startup and every
compared update; this does not modify the user's audio settings.

`X1ItemDrops` is a device-independent Shared selector. Amenhopper retains its
existing reviewed bands and now delegates to that common implementation. Only
reviewed rows0/1/3/FF are supported; an unreviewed argument fails before changing
RNG. The FF row retains native M8 index wrapping and is not normalized. This is
not a replacement for every enemy's individual choice of native drop argument.

## Reusable source evidence

The canonical catalog at `MegaEDXCore/Research/mmx1-item-drops.json` retains8
symbols and160 source bytes per USA revision. The USA1.0 drop entry84:A37F moves
to84:A384 in Rev1; explosion84:A4AB moves to84:A4B5. RNG84:9086 and reviewed weight
tables keep their addresses. The original movie was recorded with BSNESv115+;
this repair reuses its retained capture and static ROM analysis, without another
emulator run or per-frame seed/position corrections.

```powershell
python tools/parity/extract_x1_item_drop_source.py --rom <USA1.0> --rev1 <USARev1> --check
python tools/parity/sync_x1_slope_research.py --catalog item-drops --studio <HunterBaseStudio>
python tools/parity/run_x1_penguin_begin_replay.py --movie 'C:/Program Files/BizHawk/Movies/Penguin Stage (begin).bk2' --output <new-directory>
```

MegaEDX exposes revision-specific named symbols without graphics, audio or ROM
runtime dependencies. The byte-identical catalog is embedded by HunterBaseStudio
and exposed by its matching profiles. Studio receives research metadata, not the
XSharp controller or a native scene/replay implementation.

## Open boundaries

The next known motion discrepancy is premature Axe Max log regeneration. Native
replacement countdown pauses in its throwing state; the engine currently creates
solid replacements too early. Startup/event/pool import, complete player-contact
ordering, exact animation/OAM composition, later RNG and full scene parity remain
open. Subsequent Penguin movies must retain the user's requested order after the
begin movie is resolved. Historical pinned baseline and slope-fix evidence are
preserved independently of this new receipt.
