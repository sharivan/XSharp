# X2 Intro horizontal door art

Source for these measurements is the supplied headerless X2 USA image, SHA-1 `637079014421563283CDED6AEAA0604597B2E33C`. They describe the Intro event at (7304, 759), type $00, ID $06, subtype $80. The event uses a horizontal pair of shutters. Their graphic is independent of the three foreground maps that provide the closed door.

## Resource binding

- $81:DCA3 selects animation 2 of assembly $1B. The object reads the VRAM tile and attribute bindings at $7F:8238 and $7F:8338. Intro resource record $AA:B4D7 (`38 00 05 34 00 60`) pairs graphics $38 with palette $34.
- The descriptor at $86:FB19 points to $20:DBB3. It expands to $0160 bytes, eleven 4bpp tiles. The assembly pointer at $0D:8051 resolves to $0D:8B10.
- Poses 9 through 17 occupy the horizontal strip in increasing order. Each crop is 48 × 16 with a (24, 8) anchor. Draw the strip as RGBA with its own colors. Subtract 9 from the native pose before indexing the strip.

## Sequence

The script table at $2F:C877 is selected through $2F:A051. Each entry has duration, flags and pose. $08:C673 advances the animation before $01:DD4F or $01:DDBB checks bit 7. The final marked record ends the operation immediately. Its duration does not add another hold.

| Phase | Selector | Script | Pose × duration in ticks | Terminal entry | Active ticks |
| --- | --- | --- | --- | --- | ---: |
| Opening | 2 | $2F:C8E9 | 9×4, 13×2, 14×4, 13×2, 10×4, 11×4, 12×4, 9×4, 10×2, 11×4, 12×2, 13×2, 14×4, 13×2, 15×4, 16×4 | 17×16 | 52 |
| Closing | 3 | $2F:C91E | 17×16, 16×4, 15×4, 13×2, 14×4, 13×2, 9×16, 10×4, 11×4, 12×4, 9×4, 10×4, 11×4, 12×4, 13×2, 14×4 | 13×2 | 82 |

$81:DE92 reads six map words from $86:E365 + 12 × (subtype & $7F), in row order at offsets (−16, 0, +16) and Y offsets 0 and 16. Intro restores six empty maps. $81:DDF3 reads the three closed maps at $86:E375 + 6 × stage and repeats them on both rows. In stage 0 the triplet is $16, $17, $18. The closing sprite is centered 16 pixels below the opening origin.

## Reproduction

```powershell
dotnet run --project EnemyExtractor -c Release -- --rom $env:XSHARP_TEST_ROM_X2 --x2-room-door-art --output XSharp.Assets.X2/Objects
dotnet test EnemyExtractor.Tests -c Release --filter FullyQualifiedName~X2RoomDoorArtTests
```

The tests use a local X2 ROM to verify the complete scripts, the decoded RGBA digest and byte-for-byte equivalence with the packaged PNG source. They do not exercise a rendered playthrough.
