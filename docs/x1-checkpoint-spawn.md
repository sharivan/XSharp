# X1 checkpoint teleport descent and platform selection

The initial Spark Mandrill and Boomer Kuwanger spawns stopped on an upper
platform in XSharp. Their coordinate fields were correct. The missing field was
the checkpoint byte called `telDwn` by MegaEDX: X1 uses it as a countdown that
suppresses world collision during part of teleport descent. It is not a bit flag,
an alternate platform number or a final landing coordinate.

## Original USA-ROM evidence

ROM payload SHA1: `449A00631208FBCC8D58209E66D0D488674B7FB1`.
Addresses below are SNES LoROM bus addresses, not file offsets. The
[machine-readable source record](../MegaEDXCore/Research/mmx1-checkpoint-spawn.json)
retains source bytes, span hashes and explicit interpretation limits.

1. Checkpoint directory: `$86:A780`. The stage's relative pointer selects a
   checkpoint-pointer array; the selected checkpoint is also relative to A780.
   An X1 record has 29 bytes. `telDwn` is byte offset 28, after `scroll` at 27.
2. `$80:E691` reads `$A79C,X` (DBR 86), writing player-relative `$64`, followed
   by checkpoint X/Y into `$05/$08`. The record base is A780+X; A79C is offset 28.
3. `$81:9D66..9D6F` tests `$64` and skips world collision `$84:91BE` while it
   is nonzero. The fixed player record starts at `$0BA8`, so this byte is WRAM
   `$7E:0C0C`. Do not reuse X2's player-record addresses for X1.
4. `$81:89FB..8A1A` initializes the descending beam at native VY F800 (up-positive
   signed 8.8, therefore 8 pixels downward/update).
5. `$81:8A1B..8A38` decrements nonzero `$64`, checks the latched floor-contact bit,
   and moves the beam if it has not landed. Collision and controller are separate
   phases. The countdown does not encode where to stop; ordinary collision after
   expiration finds the lower floor. Full entry scheduling/animation is not ported.

The disassembly reference is useful for labels but is not an address authority:
data labels can differ from the reviewed ROM, and code offsets need not shift by
the same amount. The operands above were checked against the ROM itself.

| Stage | Initial checkpoint record | Spawn X/Y | Collision delay | Upper platform Y | Intended floor Y |
|---|---|---|---|---|---|
| Intro (0) | 86A7F2 | 128 / 256 | 14 | none | 384 |
| Spark Mandrill (6) | 86AA19 | 128 / 768 | 8 | 800 | 928 |
| Boomer Kuwanger (7) | 86AA70 | 128 / 5888 | 8 | 5952 | 6064 |

The Mandrill/Kuwanger platform rows come from the original collision map (3B), not from guessed
visual dimensions. Fixture Y values are normalized to the start of their 256px
scene; `y_offset` restores original world coordinates.

## Engine/API change and validation

`MMXCore.TeleportCollisionDelay` exposes the selected checkpoint's raw byte.
`MMXCoreLoader` preserves its X1 meaning in `Checkpoint.TeleportCollisionDelay`;
`SpawnPlayer` passes it through `Player.SpawnCollisionDelay`. `Player.OnSpawn`
copies it into the serialized countdown. Each pending descent update bypasses
world/solid-sprite collision; after it expires the existing collision path resumes.
Zero retains the ordinary engine behavior for custom spawn callers. ROM loading
applies this interpretation to X1 only; X2/X3 control/pool semantics need their
own investigation. The raw metadata getter does not certify those semantics.

The headless tests use production player control/collision and the two extracted
scene windows. They explicitly reproduce upper-platform landing with delay zero
and lower-floor landing with the checkpoint's 8. Additional cases check the zero
default and selected-checkpoint metadata. They do not run a renderer or emulator.
The current engine collider leaves a one-pixel separation from flat cells;
assertions retain that policy. This fixes platform selection, without claiming
original frame timing, beam rendering, damage windows, sound or full spawn parity.
The focused metadata/spawn cases and existing `LadderGapPhysicsTests` passed
together (194 cases). The demo project compiled with zero warnings/errors.
The fixture now includes the intro as well as Mandrill/Kuwanger. Its collision
codes and checkpoint bytes are regenerated from the same pinned ROM.

### Intro regression: floor contact at countdown expiry

The intro's initial checkpoint has delay 14 and a highway floor at Y=384
(collision codes 34/35). With the engine's eight-pixel teleport speed and
collision-box foot offset of 16, X reaches that floor exactly as collision
suppression expires. The previous `WorldCollider.Landed` heuristic disabled
collision again whenever it found a floor at that point. X therefore passed
through the highway and remained in the descending spawn state.

Countdown expiry must restore collision unconditionally: the counter already
determines which platforms to bypass. An existing floor contact must also invoke
the teleport's landing transition. Otherwise vertical integration clears the
downward velocity before a sweep, and the zero-displacement path can return
without a new `OnLanded` callback. The player would stop but remain a beam.
Normal physics still applies the engine's one-pixel separation (feet at Y=383).

The ordinary abyss boundary now also applies to descending spawns, with the
existing no-clip exemption, so a custom level with no supporting floor cannot
leave the player descending forever. This is an engine recovery rule; no claim
is made that an invalid original checkpoint follows the same death sequence.

Regression coverage uses the actual intro cells and checkpoint counter with
X1, X2, X3 and legacy player profiles, retains both delayed/undelayed
Mandrill/Kuwanger cases and checks death for an unsupported teleport. The
`XSharp.LevelSmoke` host's `--spawn-landing` option additionally requires a
standing, grounded player with zero vertical speed after normal startup of an
imported package, without loading a ROM into the runtime.

The focused physics/metadata run passed 286 tests (zero failures/skips). The
DX9 startup smoke passed on the imported intro with profile `x1`: player X=128,
Y=367, feet Y=383, standing and grounded after 420 engine frames. The LevelSandbox
and smoke host built with zero warnings/errors. The same imported-level startup
check passed Mandrill (feet Y=927) and Kuwanger (feet Y=6063), retaining the
intended lower floors. This verifies the reported
landing regression, not a frame-paired comparison with the original game.
The regenerated three-stage fixture SHA256 is
`FC56057C7B51A12EBC3BE421B16FD103456E187D05164F2FB1079F6032401A8E`.

Regenerate the fixture using a local ROM, without distributing the ROM:

```powershell
dotnet run --project tools/CheckpointSpawnResearch -- '<local X1 USA ROM.sfc>' XSharp.Tests/Fixtures/X1/checkpoint-spawn.json
dotnet test XSharp.Tests --filter 'FullyQualifiedName~LadderGapPhysicsTests|FullyQualifiedName~CheckpointTeleportMetadataTests'
```

HunterBaseStudio can expose the raw field as a teleport collision-delay counter
for reviewed X1 revisions, independently of player rendering or runtime actors.
Preserve it in future checkpoint editing/writing; the older `ROMExporter`
`LevelWriter.AddCheckpoint` is still an empty stub and does not serialize it.
