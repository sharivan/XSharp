# Sole Solar (X2, event 1A)

Static review against the supplied X2 revision `637079014421563283CDED6AEAA0604597B2E33C`, packet `x2/1a-sole-solar`. The earlier projectile receipt in `../projectile-source.json` distinguishes primary 07 from secondary 08. The previous controller stayed idle.

* $07:AE25–B3D2 initializes eight HP, gates wake at horizontal distance below 128 and raises the body by 64 one-pixel updates after the wake marker. $07:B3C2 gates the two placements at light indices 2 and 3. Placement zero selects the beam. Other placements select a homing burst. The body samples facing and attack strength on opening, then adds the current light-dependent rate from $06:C533 (6, 3, 1) until carry. Burst size uses $06:C52F (3, 2, 1). A light loss during opening or charging starts retraction.
* $2F:B01C and $08:C673 supply frame durations, loop points and flags. The current flag is read before advancing. Selectors 05 and 0A have one-update launch markers. $07:B050 attempts a horizontal beam at (±8, −5). $07:B117 attempts a seeker at (±12, −5) and limits the body to five outstanding seekers. Only successful allocations request Common 5E or 13. A rejected seeker terminates the burst.
* $04:CE11, $06:DE82 and $02:D81B distinguish the projectile damage and lifetimes. Seekers steer in 8.8 angular units on the global four-update cadence, using $08:DD6A, $06:B04F and $06:F224. The angle-to-frame mapping uses selectors 0B through 1A.

Reviewed SHA-256 receipts, half-open CPU address ranges

| Range | SHA-256 |
| --- | --- |
| 07AE25–07B3D3 | 067F8E9F1FB5B7AC469A09BDA3C22D0C61ABFBCB35390DDA74915E8BC9BDED62 |
| 06C525–06C536 | 36D80B1ECCA797ABE547CE986362B0DAE230DE07DE80C60661DE26B6EB654C07 |
| 2FB01C–2FB1BF | D8B675F9102969564E13F4B7ED83148A593FC60760123EAC7C92E6678AFD6B2A |
| 04CE11–04CE79 | D8616CEEC3BA00058A9C64DCB62723D3DD77F9F1731AAB30FC0B2355ADCE8D10 |
| 02D81B–02D920 | E2C36F9F61907493401F1303979EAE27098CBE401CA9AF7EF2DE21C8ACCF068F |
| 06F224–06F2A4 | 017819754C0D4C0D5AFDBA2ADE46F4CA6D9B350ED2B02ED86D07708D3699FE13 |

`X2SoleSolarReviewTests.cs` covers the wake boundary and rise, attack timers and markers, beam facing, damage, expiry and allocation failure, light loss, homing placement, burst count and direction quantization. These are source-based expectations. Integrated tests and whole-scene comparisons remain pending.

The host must supply changes to `Light` (default bright). Stem and charging effects, riding contact and the resulting movement branch, slot reuse, exact weapon and terrain interactions, native destruction and debris, and visual parity remain open. The beam reuses the existing frame 18 and generic projectile contact handling across strengths. The seeker uses the engine's map and lifetime cleanup. No emulator parity claim.
