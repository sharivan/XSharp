# Initial low WRAM from the X1 Snes9x core

## Supported input

The read-only adapter covers the **USA 1.0** revision with ROM SHA1
`449A00631208FBCC8D58209E66D0D488674B7FB1` and the Snes9x core shipped
in the local BizHawk 2.11 installation. Input playback remains available
when the game, core build, layout, required pages or initialized player
cannot be verified. The separate BSNESv115+ adapter retains its existing
X1 USA Rev 1, X2 USA and X3 USA checks.

The importer extracts the first 8 KiB of WRAM for the existing partial
startup path. It never executes code or restores the host CPU, emulated
CPU, graphics memory, audio or emulator threads. X1 USA 1.0 has no
verified READY task adapter. The gameplay alignment checks still apply
to the selected map and the player's pose.

## Locating RAM

The [BizHawk 2.11 memory writer](https://github.com/TASEmulators/BizHawk/blob/2.11/waterbox/waterboxhost/src/memory_block/mod.rs#L879-L913)
stores a status byte and a dirty flag per page, followed by dirty visible
pages in address order. The [ELF loader](https://github.com/TASEmulators/BizHawk/blob/2.11/waterbox/waterboxhost/src/elf.rs#L103-L124)
marks the aligned `.invis` section invisible. The [core name](https://github.com/TASEmulators/BizHawk/blob/2.11/src/BizHawk.Emulation.Cores/CoreNames.cs#L57)
is `Snes9x`.

The observed ELF has SHA256
`B2DF5E15A1C8C6B84E1C370DF0BCB298F78D3EA87FDABA551488C31A65ECA7FA`.
The ELF symbol `Memory` begins at base + `0x440868`. Its WRAM begins
36 bytes later, confirmed by an address reference and the matching
independent RAM dumps. The reader checks the build, block fingerprint, address span and the two
thread markers at 165 and 87 bytes from the end before reading page data.

| Field | Value in this core build |
| --- | --- |
| Base and size | `0x36F00000000` and `0x1AD5000` |
| Page size and page count | `0x1000` and `0x1AD5` |
| Status, dirty flags and payload | `0x10C`, `0x1BE1` and `0x36B6` |
| Invisible page preceding WRAM | `0x317` |
| Required WRAM pages | `0x440`, `0x441`, `0x442` |
| Offset within the first page | `0x88C` |

For each dirty visible page before page `0x440`, advance by 4 KiB from
the payload start. All three requested pages must be present and writable.
A missing page cannot be reconstructed from the other pages. Among the
17 inspected states, the calculated low WRAM offset was `0xFF42` twice
and `0x10F42` fifteen times. Only the latter group included paired
independent WRAM dumps.

## Regression evidence

`Snes9xMovieStateTests` covers zero, twelve, thirteen and twenty-eight
preceding pages using synthetic data, as well as missing pages, wrong
fingerprints, truncated data, unsupported revisions and an uninitialized
player. The tests pass the compressed payload through the BK2 reader.

Set `XSHARP_TEST_X1_SNES9X_CAPTURE` to the existing `camera-normal`
directory containing `manifest.json`, the eleven paired `.State` files
and their matching `*-WRAM.bin` files. The local check verifies each
independent dump against its manifest, wraps the existing compressed
state with one synthetic input in memory, and compares all 8,192 bytes
to that dump. The samples contain the stage 8 menu investigation with
controlled inventory. They verify the low memory region, leaving replay
of live gameplay, menus and whole-scene parity unverified.
