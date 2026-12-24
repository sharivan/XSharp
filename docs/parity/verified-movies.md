# Whole-movie verification

The [regression runner](../development/regression-testing.md) checks every
report in [verified-movies.json](verified-movies.json). An empty list means
zero certified movies. Keep partial or assisted comparisons out of the list.

## Independent entity inventory

Before deriving the four state digests, enumerate the original game's
entities from the captured pools and logical controllers at frame zero and
after each input. Use stable, unique identifiers, including invisible,
offscreen, pending and logical actors. Review the enumeration against the
game's slot layout and lifecycle. Deriving this list from XSharp, a visible
sprite list or the same filtered objects used to compute the entity digest
would hide shared omissions.

Store this inventory in `docs/parity/entity-inventories/<movieSha256>.json`.
The filename uses the lowercase SHA-256 of the complete BK2 file. This
synthetic example shows an invisible slot and a controller that retires
after input one.

```json
{
  "game": "x1",
  "movieSha256": "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa",
  "inputs": 1,
  "frames": [
    {"frame": 0, "entities": ["slot42", "door-controller"]},
    {"frame": 1, "entities": ["slot42"]}
  ]
}
```

An empty list is valid when the original has no entities in that domain.
Preserve any meaningful inactive slot state under the reviewed mapping.
The verifier compares exact identity sets and then checks the full state
digest, including position, visibility and timers. Inventory order is
irrelevant to the identity comparison. The inventory pin covers the entire
parsed document, including the original order.
Use unique JSON field names throughout the registry, reports, inventories
and engine rows. Duplicate keys can conceal a second actor or an incomplete
mapping and fail verification.

## Preparing or migrating a report

1. Retain the reviewed movie, ROM revision, source capture and mapping.
   Generate the independent inventory and set the report's top-level
   `entityInventorySha256` to `verified_movies.digest(inventory)`, where
   `inventory` is the parsed JSON object. The existing `movieSha256` still
   identifies the raw BK2 bytes.
2. For every original frame and every engine JSON line, record `frame`,
   `complete`, `assisted` and `unmapped` from the corresponding observation.
   Only `complete: true`, `assisted: false` and `unmapped: []` qualify.
   Retain the same declarations at report level. Generate new observations
   if an old capture lacks this information. Never fill missing declarations
   with assumed success.
3. Preserve all four original digests and the corresponding engine objects
   for `player`, `entities`, `camera` and `other`. The production adapter
   receives only the BK2 and an output path. It must run autonomously without
   reading the inventory, reference states or timing information.
4. Review the inventory source and coverage of all states before registering
   the report. Run `tools/Test-Regressions.ps1`. A matching inventory proves
   agreement with the recorded IDs. Review still determines whether the
   original census and each state mapping cover the game completely.

The isolated verifier tests use synthetic data and require no ROM or emulator.

```powershell
python -B -m unittest discover -s tools/parity -p test_verified_movies.py -v
```
