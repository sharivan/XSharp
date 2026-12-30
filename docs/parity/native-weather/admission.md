# B90 · Why the four Wire Sponge weather orbs are missing

The X2/02 stage package supplies all four placements. At
[999a448e](https://github.com/sharivan/XSharp/tree/999a448e642383ac27becbd99b747a622864db12)
the four prepared actions reach the X2 content lookup. In eight
configurations, the lookup returns no actor on every call. This
occurs before a weather orb could draw, receive a hit or change
the climate.

## Identify the rows before tracing the manager

[Native events](README.md#placement-and-dispatch) use one index
space. `entities/entities.json` uses another. Match type 3, ID,
subtype and both coordinates. The two entries in the fifth and
sixth rows below are controls.

| Native event | Entity index | Hex ID | Subtype | X | Y | Role |
|---:|---:|---:|---:|---:|---:|---|
| 8 | 6 | $20 | 0 | 720 | 848 | First orb |
| 22 | 20 | $20 | 0 | 1456 | 864 | Second orb |
| 72 | 65 | $20 | 0 | 3136 | 336 | Third orb |
| 82 | 75 | $20 | 0 | 4304 | 336 | Fourth orb |
| 10 | 8 | $1A | 2 | 904 | 952 | Sole Solar |
| 73 | 66 | $2B | 0 | 3136 | 336 | Same origin as the third orb |

The prepared list contains 110 actions for 106 authored entities.
Of those actions 39 have both captured fields `id` and `position`.
The probe invokes only the entries above. Inspecting position alone
would conflate the third receiver with the next object.

## Follow a failed creation

1. [LevelEntityLoader.cs, lines 531–553](https://github.com/sharivan/XSharp/blob/999a448e642383ac27becbd99b747a622864db12/XSharp/Engine/IO/LevelEntityLoader.cs#L531-L553)
   checks the stage mask. `StageObjectEnabled(32)` is true.
   All four actions carry `subtype=0` and a null `sourceGame`.
   Line 551 calls `AddObjectEvent` with the current game set to X2.
2. [BaseEngine.cs, lines 5033–5067](https://github.com/sharivan/XSharp/blob/999a448e642383ac27becbd99b747a622864db12/XSharp/Engine/BaseEngine.cs#L5033-L5067)
   consults the registry. An independent `TryCreate` for X2/$20/0
   returns false and a null sprite at all four positions.
   The $20 fallback selects an X1 actor only. The live entity count
   stays unchanged for all four original calls and for the $2B
   control.
3. A diagnostic subtype registration for X2/$20/0 counts calls on
   a second pass. Its factory deliberately returns null. It sees
   the four expected positions, in order, exactly once per mode.
   The neighboring [Sole Solar](../native-sole-solar/README.md)
   uses the real factory with its test resources prepared.

## Separate the modules and the two options

The first four cases register the indicated X2 modules directly.
The last four call the nine-module factory in
[SandboxContent.cs](https://github.com/sharivan/XSharp/blob/999a448e642383ac27becbd99b747a622864db12/XSharp.LevelSandbox/SandboxContent.cs).
Native player animation and camera bounds stay off. The controller
columns record which types `CreateLevelControllers` returns for
X2 stage 02. The test does not advance those controllers.

| Modules | Original slots | Native dust | Weather controller | Player weapon controller | Solar instances | Orb instances |
|---|---|---|---|---|---:|---:|
| None | On | Off | No | No | 0 | 0 |
| Enemies | On | Off | No | No | 1 | 0 |
| Gameplay | On | Off | Yes | No | 0 | 0 |
| Both | On | Off | Yes | No | 1 | 0 |
| Sandbox | Off | Off | Yes | No | 1 | 0 |
| Sandbox | On | Off | Yes | No | 1 | 0 |
| Sandbox | Off | On | Yes | Yes | 1 | 0 |
| Sandbox | On | On | Yes | Yes | 1 | 0 |

## What to verify next

Trace admission of a separate X2/$20 receiver with 64 HP, no
contact damage and its own placement lifetime. Keep the automatic
selector independent. Follow the [native first hit](README.md#what-the-first-shot-changes)
and [command queue](commands.md), including the valid clear code
zero. Then check the visible orb, the companion at (3136,336),
re-entry after destruction and the effect on nearby actors. This
control stops at creation, before scene scheduling or rendering.

## Reproduce

Run `python tools/parity/test_x2_weather_admission.py` from XSharp.
The [package test](../../../tools/parity/test_x2_weather_admission.py)
checks the stage digest
`843cdae02d1f3ea4d1a2e187ed566a4bd336ef58517d1203f1bd548eea0fe6c9`
and all six correspondences. For the three compiled tests, use
.NET 9 and point `XSHARP_TEST_CLOCK_BUILD` to the reference
`XSharp.Tests/bin/Release/net9.0` with the gameplay and enemy
assemblies, dependencies and portable symbols. The checkout needs
the reference Git object. The runner checks the source hashes for
15 documents plus the linked module factory in the test symbols.
Other source files and the complete Windows session remain outside
this check.
