# X2 Spin Wheel source and portable charged controller

Source: X2 USA SHA1 `637079014421563283CDED6AEAA0604597B2E33C`.
This is controller groundwork for the first weapon in the user's priority
list. **Spin Wheel is not yet registered or playable in XSharp.** Portable
ordinary and charged controllers now exist; the concrete terrain adapter,
ground-effect actor, charged-special input, native palette binding, terrain
actions, receiver damage and hosted validation still need implementation.

## Regeneration and reusable extraction

The existing standalone C# `EnemyExtractor` console and public
`XSharp.Tools.Enemies.PlayerWeaponExtractor` API now accept player weapons:

```powershell
dotnet run --project EnemyExtractor -- --player-weapon x2-spin-wheel `
    --rom 'C:\ROMs\Mega Man X2 (USA).sfc' --output "$env:TEMP\spin-wheel"
```

The command rejects unsupported weapons, revisions and mixed extraction modes.
It validates the original directory bindings, all twenty animation selectors,
all twenty-seven frame assemblies and every referenced tile before creating
output. It needs no emulator, graphics driver, sound device or executable host.
The extractor emits data and assembly; **it does not transpile gameplay logic**.

Output contains ten files:

| File | Contents |
| --- | --- |
| `source.json` | Revision, raw instruction/table spans, semantic annotations, animation entries, fragment vectors, frame assemblies and raw DMA source hashes. |
| `ordinary.asm`, `charged.asm` | Bounded recovered 65C816 instruction graphs. |
| `ordinary-recovery.json`, `charged-recovery.json` | Instruction widths, recovered dispatches and explicit recovery diagnostics. |
| `animations.json` | Original selector entries and reached script bytes. |
| `frames.json` | Atlas rectangles and native pivots. |
| `tiles.4bpp` | Concatenated raw DMA uploads, in `Images[].Uploads[]` order from `source.json`; repeated/inherited uploads are intentional. |
| `sprites-indexed-preview.png` | Grayscale preview: index0 transparent and indices1..15 mapped to17..255. This is not a native-color runtime asset. |
| `X2SpinWheelData.g.cs` | Extracted animation scripts, launch vectors and rolling tables for the portable controller. |

Regenerate this directory's `source.json`, `frames.json` and preview from those
three corresponding output files; copy the generated C# table to
`XSharpShared/Engine/Players/X2/X2SpinWheelData.g.cs`. The assembly/tiles packet
can remain in a local extraction directory. Native code recovery retains its
existing M/X assumptions and unresolved contexts; the complete raw controller
spans are retained independently in `source.json` and remain authoritative.

## Reviewed bindings and behavior

| Source | Interpretation |
| --- | --- |
| `$00:F90D` | Weapon directory: actor0A -> trampolineF98B -> `$07:848D`; actor13 -> F9B8 -> `$07:894E`. |
| `$07:848D..894D` | Ordinary deployment, fall, ground drilling, slope-sensitive rolling, bounce, contact slowdown and retirement, translated into the portable controller. |
| `$07:894E..8AAD` | Charged parent and eight fragments. |
| `$06:B99D..B9DC` | Eight X/Y offsets and signed16-bit X/upward-Y launch velocities, in1/256-pixel units. Diagonals use724, cardinal velocities1024. |
| `$07:8A1B..8A6B` | Allocate fragment8 down through1; a failed first-free allocation skips that child and continues. No RNG draw. |
| `$07:8A88..8A94` | Parent waits until global weapon count0A0D is below2. This includes unrelated active weapons, not just children of this wheel. |
| `$08:D79A..D864` | Contact scans skip a weapon whose30 byte is nonzero. Initialization inhibits contact; parent8A0C and fragment8A95 clear that byte. |
| `$00:D813` | Removal uses the pre-motion unsigned integer window X[-64,320), Y[-64,288) relative to camera. D859's draw window is narrower. |
| `$05:9F2E` | Native raw DMA table. Frames with zero upload descriptors inherit a reviewed earlier pose; they are not blank and must not use arbitrary adjacent atlas pixels. |
| `$2F:EDD2` | Animation directory for sprite46, selectors0..19. |
| `$00:DAB1`, `$01:8589` | Small actor07 is the wheel's accompanying ground dust in the twelve-slot0B48 pool. It uses sprite46/default selector05, optional selector0B, and animation pause flag03. It is not another damaging wheel. |

The ordinary sound requests are4D (deployment),4E (rolling phase change) and50
(ground drill/contact), with charged startup4F. They are source identifications;
playback/semantic asset naming will be connected when the weapon is registered.

The charged controller owns only motion, native script timing, contact enable,
burst requests and retirement. The host must supply the actual weapon count,
perform first-free allocations and handle collision/terrain/damage. Child XY
copies replace integer coordinates while retaining the allocated slot fractions;
the controller accepts those fractions explicitly. Its launch vectors ignore
player facing. The initial parent uses the gun position supplied by player
placement, not the player's collision-box center.

`X2SpinWheelControl` now translates the ordinary dispatcher as well. Initial
deployment yields the falling state on update29, initializes gravity on30 and
first integrates the falling wheel on31. Ground contact requests the small dust
actor at Y+8, then the stationary thirty-update phase and subsequent rolling
phases synchronize it at Y+10. Dust request/sync/release are separate events;
the host must honor allocation failure without spawning a substitute projectile.

The six source slope classes apply16,-20,0,-16,-4,-4 to the unsigned direction-
independent rolling speed, with an upper limit of1024. Horizontal reversal in
the airborne wall branch loses16 units; free airborne motion loses4. The
blocked-ground branch waits30 updates while losing8 units per update, then hops
using its remaining speed. Gravity is64 units and the native downward clamp is
applied **after** integration: at the terminal rate the exposed speed is4 pixels
per update while the integration may already have advanced4.25 pixels.

The normal dispatcher cache3A/3B remains separate from contact routine02.
Consequently the ten-update contact inhibit slows the wheel without overwriting
its rolling/falling state. Save/restore retains both dispatchers. `IX2SpinWheelTerrain`
is an explicit protocol for material/slope queries and collision-mode-dependent
resolution; supplying a fake ground result in a unit test does not establish
engine terrain parity. The stage0E floor override is an explicit opt-in input.

The parent emits one burst at controller update14, after the original animation
event becomes visible to the next dispatch. Fragments use static frame selectors
12..19; their source path advances position but does not call the animation
advance helper. Hit/removal dispatches defer destruction to the following update.

## Graphics residency discovery

Frames1..3 retain deployment0. Rolling frame8 and dust10..13 retain the uploads
from6. Charged frames16..18 retain15. Compact retirement14 rewrites tiles28..2F,
but its16x16 assembly also samples38/39 from the preceding rolling6 upload.
The exporter explicitly composes that partial overwrite and verifies each tile.
All27 frames extract with no missing tiles. The preview was visually inspected;
native colors and in-game sprite rendering have not yet been validated.

## Validation limits

Focused tests cover ordinary deployment/fall/terminal integration, all six slope
classes, stationary drilling, dust offsets and request timing, movement in both
directions, contact slowdown without state loss, wall reversal, stalled hops,
material termination and ordinary save continuation. They also cover all eight vectors, retained fractions, static fragment
images, parent emission timing, global-count retirement, distinct pre-motion
removal/draw windows, damage inhibit, malformed state rejection, binary save and
explicit state continuation. Extractor tests check invalid revisions, original
script/geometry expectations and byte-identical repeated exports. Set
`XSHARP_TEST_ROM_X2` to the supported local ROM to run the two original-ROM tests;
without that input they are explicitly skipped.

These are source-adapted controller and extraction tests, **not original-game
movie parity or a playable-weapon acceptance result**. No new BizHawk session or
original-game observation was needed for this milestone. Existing recomp audit
`../../megaman-x2-recomp-audit.md` remains relevant: that project's generated code
executes original routines and is not a library of semantic weapon controllers.

Next: implement the concrete terrain protocol and small dust actor, resolve the
native weapon palette, then connect both forms to shared charge input, precache,
energy, damage, terrain actions and muted host/replay tests.
