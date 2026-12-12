# Gravity Well source extraction

This packet was originally mislabeled Frost Shield in commit9d0556f1.
It is now identified as Gravity Well. The corrected Frost Shield sources
are retained separately in ../x3-frost-shield.

Supported source is the X3 USA headerless ROM with SHA1
B226F7EC59283B05C1E276E2F433893F45027CAC.

This milestone retains source for the pending gameplay adaptation. It does not
register a firing controller or claim native graphics/audio/movie parity.
Remaining work includes ordinary and charged state adaptation, resident VRAM,
animation timing, water/contact variants, damage responses and host integration.

## Dispatch

Player weapon directory 80:F7A8 maps ordinary actor 0C through wrapper 80:F830
to 01:A3CD. Charged actor 15 goes through 80:F85D to 01:B915. Selection 0C
uses those actor ids in the rows at 06:B38B and 06:B396. Both initializers select
sprite assembly 0F. Enemy projectile pools have a separate directory.

Ordinary source extends to 01:A672, the next weapon entry. Charged source
extends to 01:BAC8. Exact spans, bytes and ROM identity are in native/source.json.

The ordinary initializer stores FC00 horizontal velocity, mirrored by the
facing helper, E0 acceleration, FF00 limiting velocity and a target 64 pixels
behind the gun. Later phases use collision pointers 06:B9E0 and 06:B9E5,
animation selectors 0..3 and a B4 lifetime byte. These values require full branch
context during adaptation. Charged initialization uses selector 4, a 012C word
timer, zero velocity and C0 acceleration.

## State table recovery

The ordinary routine table 01:A3D2 has 6 entries and secondary table 01:A457
has 5. Charged routine table 01:B91A has 6. Secondary table 01:B971 has exactly 3
pointers, to 01:B983,01:B9A5 and01:B9C0. Instructions occupy 01:B977..B982
before the first target. The first-target-distance heuristic inferred 9
entries and incorrectly interpreted these instructions as pointers.

Cpu65816.Recover now accepts reviewed per-table counts. Existing consumers
retain their default recovery policy. The exporter supplies all four counts.
Recovery remains exploratory for unresolved call return modes and other
inferred tables. Raw spans are authoritative. Instruction counts do not
measure reverse-engineering coverage.

## Regeneration and tests

Run with the supported local ROM.

~~~powershell
dotnet run --project EnemyExtractor -- --rom <X3-USA.sfc> --player-weapon x3-gravity-well --output <new-directory>
~~~

Output has 6 files: source.json, frames.json, ordinary.asm,
ordinary-recovery.json, charged.asm and charged-recovery.json. OAM metadata
is retained without inventing resident pixel contents.

All 127 EnemyExtractor tests passed with local X1/X2/X3 ROMs enabled.
They include synthetic gapped-table recovery, wrong-revision rejection before
output creation, exact source-byte comparisons and byte-identical exports.
Omitting the reviewed table counts reproduces the captured regression.
Restoring them makes it pass.
