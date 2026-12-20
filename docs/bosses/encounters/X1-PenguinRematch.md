# Chill Penguin in Sigma Fortress II

Source revision: X1 USA v1.0. [The range catalog](../../../MegaEDXCore/Research/mmx1-penguin-rematch.json)
pins the original code and data by address, length and SHA-256.

## Room ownership

The stage 10 column stream puts door 07 at (1528,1383), type 3 enemy 02
at (1744,1288) and type 2 exit 02 at (1784,1416). Their records start at
`$85:A11C`, `$85:A12C` and `$85:A134`. Enemy 02 also appears in stage 08.
The test for a defeated Maverick at `$84:AAD3` always admits fortress stages.

Previously the last boss loaded from the level, Rangda Bangda, took the first
door. The X1 module now places Penguin as a camera-column rematch in stage 10.
The door hands over the battle at camera (1536,1280). The existing stage 08
factory still creates the regular boss. The shared room controller restores
the final encounter after the rematch. Existing level records carry all
necessary inputs, so regeneration uses the same exported events.

## Update order

* `$81:B519` locks input, requests music command 2E when enabled and
  decrements the initial 60-count timer on the first update. Selector 07
  becomes visible on expiry. The fall starts on the next actor update.
* `$81:B577` runs the descent, landing 08 and pose 10 (hex), then
  requests object 12 for the lever. The rematch reuses the regular
  Penguin controller for the descent, HP, attacks and defeat sequence.
* `$81:B5E5` increments HP on odd ticks. At 32 HP the original selects
  idle and requests 1E. The next update gives control back to X.
* `$81:BB4D` waits for the common defeat routine. Fortress stages request
  1B followed by F5/03 and retire the actor. XSharp uses the shared
  fortress music return controller.

## Why the gate stayed shut

The palette event at `$85:A068` is type 1, ID 33, program 19.
`$80:DD5F` indexes `$82:82B1` by twice the low type nibble.
Type 1 uses 31 effect slots starting at $1928 with stride $20.
The duplicate check at `$82:F9DA` scans this same range. Type 3 uses
15 enemy slots starting at $0E68 with stride $40. In the failing run
the palette occupied $0E68 throughout the fight and after retirement.
The X1 camera spawner now reserves a shared effect slot for these
palette controllers when original slots are enabled.

`$87:F7C0` requires all 15 enemy slots to be vacant. After 60, 10 and
10 updates the gate replaces successive cells with map 0002 from
`$86:E41A`. Row zero sets maximum camera left to 3328
(`$86:E444`, right edge 3584) and checkpoint 1 (`$86:E452`).

## Regression boundary

[PenguinRematchSmoke](../../../tests/XSharp.LevelSmoke/PenguinRematchSmoke.cs)
starts near the door in X1/10 checkpoint 0 with original slots enabled.
It checks handoff, reveal, HP, control, pool ownership before and after
save restoration, first action, retirement, three tile changes and
checkpoint progression. Music checks run with the soundtrack enabled.
The test calls `Die()` to isolate the exit path. It does not cover a
complete player-driven clear, every attack, or uninterrupted frame parity.
