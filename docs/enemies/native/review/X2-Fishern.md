# X2 Fishern

Static review of the supplied X2 USA image, SHA-1 `637079014421563283CDED6AEAA0604597B2E33C`, event `$19`, packet `x2/19-fishern`.

- `$04:915E..921D` initializes the home row, conditional 288-pixel approach shift, facing, 1 HP and 1 contact damage. `$06:C4FB` gives centered half-extents 13 and 9.
- `$04:921E..9365` moves before selecting the next swim velocity. Only cruise spends the 20-update decision budget. Forward probes at 64 and 16 pixels share a turn latch.
- `$04:9419..94C3` checks for a target behind on every third choice. The near and far distributions at `$06:C505/C515` split at 56 pixels. Tracking uses a saved target row. The surface and asymmetric home limits clear vertical velocity.
- `$04:9366..9409` ramps by 32 subpixels per update before moving. The central pivot flips facing on the update after the final pose appears. Assembly `$29` at `$06:A37D` uses selectors 0–2 at `$2F:B6A4`. The controller addresses the existing ten frame indices directly.
- No attack projectile is requested by the reviewed body. `$04:940A` delegates death to shared services. XSharp retains normal enemy death, drops and culling.

`FullyQualifiedName~X2FishernReview` covers placement, the engine movement boundary, both decision tables, tracking, forward and upper probes, and the complete turn. Static evidence only. Native terrain resolution, special global timer handling at `$1F72`, weapon tables, death effects and whole-scene playback remain unverified.
