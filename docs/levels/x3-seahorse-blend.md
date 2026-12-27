# Toxic Seahorse foreground and sprite blend

The X3 stage 04 event at (1152, 1920) belongs to family 2, ID `$08`.
Its source parameter `$80` selects a foreground effect. The ordinary
`$00` event in this stage controls the [water window](water-contacts.md#x3-window-release).
The two controls have different lifetimes. Crossing the water surface
does not switch off the foreground effect.

## Dispatch and lifetime

| SNES address | Instruction or operation | Meaning |
| --- | --- | --- |
| `$39:B6C4` | `LDA $0B`, `BPL`, otherwise `JMP $B9D4` | The sign bit selects the blend controller. |
| `$39:B9D4` | `LDX $01`, `JMP ($B9D9,X)` | Dispatch entry, retain or release at offsets 0, 2 or 4. |
| `$39:B9DF` | `JSR $BA6D`, `BCS` to release | On success set the TM, TS, CGWSEL and CGADSUB shadows at `$00C1/$00C2/$00C9/$00CA` to `13/10/02/4B` and advance to offset 2. |
| `$39:B9FD` | `JSR $BA6D` | Retain the effect while the same interval accepts X. |
| `$39:BA03` | Restore `13/00/00/00` and retire | A later camera admission can try again. |
| `$39:BA6D` | `REP #$20`, `LDA $09DD`, `CMP #$0400`, `BCC`, `CMP #$07F0`, `BCS` | The unsigned integer player coordinate must be in [1024, 2032). No vertical test follows admission. |

The level exporter checks the setup and reads both comparison operands.
It places an `env_foreground_blend` on the source camera column with
`MinimumPlayerX` inclusive and `MaximumPlayerX` exclusive. Native maps
exported before this change can recover the marker from the stored events.
Explicit authored limits take priority. A controller lacking an interval
keeps its existing StartBlend and StopBlend inputs.

`X3ForegroundBlendTests` covers first admission, immediate rejection,
leaving the interval after scrolling away, reentry, authored overrides and
legacy recovery. Pixel coverage of every priority combination in the
original stage remains open.
