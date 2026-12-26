# Material byte and floor handler selection

This audit begins with the [native layout definitions](../native-layouts/README.md). It uses the original foreground layer of each package plus the three alternate X3 directories. It counts each directory separately. A position is one placed 16×16-pixel map. Reusing a map many times increases positions, while reusing its file offset never increases [global coverage](../../reverse-engineering-coverage.md).

| Game | Directories | Distinct map IDs per directory, summed | Material bytes observed | Floor slots | Distinct destinations |
| --- | ---: | ---: | ---: | ---: | ---: |
| [X1](x1.md) | 13 | 6,758 | 39 | 64 | 23 |
| [X2](x2.md) | 13 | 5,517 | 33 | 64 | 22 |
| [X3](x3.md) | 17 | 8,812 | 39 | 64 | 22 |

## Entry conditions and observations

The CPU probe loads the foreground through the real layer expansion, then supplies the directory’s material base and a private actor at `0A80`. In X1 the caller provides D=0 and X=actor, M8/X16. X2 uses D=actor, M8/X16 in this test. X3 uses D=actor, M8/X8. DB is `86` in X1 and `06` in X2/X3. Signed byte offsets at actor `+29/+2A` are added to the integer words at `+05/+08`. A fixture with offsets −1 and +127 tests sign extension and carry across the low byte.

The sampler selects a cell from the 32-column grid. It reads the complete 16-bit map ID into Y and uses that as a byte displacement at the 24-bit material base. Tests record the three direct-page pointer reads and both bytes of the indirect data read. A word mask retains only the low data byte. The saved D, X, widths, C and V survive. The final PLX and PLD can update N/Z. In X3 this fixture restores X8, so Y is truncated after the read.

A second probe enters just after the floor sample, M8/X16, D=0, X=actor, with one saved offset on the stack. It seeds hidden B with A5 to verify that the index formation discards it. It tries every byte 00–FF including controlled values absent from the stages. The routine retains the byte in actor `+2E` and scratch `18`, sets `28` to `2 × (code & 3Fh)`, saves the actor index in `2C`, restores the signed offset and clears bit 2 of `+2B`. The indexed JSR pushes a near return address. The probe verifies the destination before executing a handler. Dedicated cases below additionally follow selected handlers through RTS.

## Cases for the engine team

- In X1 stage `02`, 62 of the 104 out-of-cache positions address 46 distinct ROM locations. Another 42 point into the low half of bank `96` outside the LoROM window. The two controlled response values are not predictions of the hardware. There is no evidence here that an actor reaches these cells or that their words survive later writes.
- In X2 stage `09` the large IDs address `17:000D` and `17:070D`, mirrors of low WRAM. Seeding the bytes with `A5` and `5A` changes the result. At the first location the high byte at `000E` contains the sampler’s own Y subcell value. It is discarded. These are not ROM offsets.
- X2 stage `05` has 15 IDs and 118 positions with `0F`. The [manual spotlight](../native-code/x2/x2-actor-blecker-spotlight.md) uses the player’s integer position after an overlap. An exact `0F` decrements its countdown without raising the alarm. The guard in `XSharp.Enemies.X2/Enemies/Functional/BleckerSpotlight.cs` names the same code `UNKNOW0F`. Separately, the floor entry `08:D22A` returns zero and can apply additional writes when `1F2E` is nonzero.
- In the X3 dam (stage `04`), `30` occurs in 56 positions and `31` in 279. The floor path for both reaches `04:C716`, loads zero and returns without setting the floor-contact bit. This only establishes the sampled floor response. The names `UNKNOW30` and `UNKNOW31` in `XSharpShared/Engine/Collision/CollisionData.cs` leave other consumer-specific meanings open.

## Reproduction

Run `python -B tools/parity/native_materials.py --execute-all` to compare the report, execute all supported lookups, probe each exceptional placement at opposite corners, and check the three indexed floor calls. Add `--write` to regenerate. Stage new receipts before `python -B tools/parity/native_review_queue.py --write`. `test_native_material_cpu.py` covers consumer-specific fixtures and `test_native_materials.py` runs the complete inventory. The 128-byte floor directory per game is the only new receipt. Neither a table entry nor an isolated response proves movement parity or scene timing.
