# X2 effective camera boundary transitions

The Stag USA replay has a camera-only discrepancy on frame 1272 while all four
player motion values still match. This research isolates its native cause;
the corresponding XSharp transition controller is not implemented yet.

## Executed observation

Source: original `Stag Final Climb.bk2`, 3,487 unchanged inputs, BizHawk 2.11 /
BSNESv115+, USA ROM SHA-1 `637079014421563283CDED6AEAA0604597B2E33C`.
[Metadata](parity/stag-camera-transition-source.json) pins the movie, sync
settings and hashes of [instructions](parity/stag-camera-transition-instructions.csv)
and [writes](parity/stag-camera-transition-writes.csv). The full frame CSV retains
SHA-256 `4A064AC42BCF037AF03D0CC8962D24E50D3BF0DBD704B8D6F3FFD1EFCF88A007`.

The camera uses direct page `$1E58`. On 1272, `$00:DEBD..DEDB` follows the player
and writes Y `046A` (1130). XSharp reaches that same candidate. Native
`$00:E0FB..E103` then clamps it against effective minimum Y `$1E6A=046B`,
producing 1131. Later in that update, `$00:E1E6..E229` copies requested minimum
Y `$1E78=0040` (64) into the effective field. The next frame can move above 1131.

| Frame | Camera Y after update | Effective minimum Y after update | Requested minimum Y |
| --- | ---: | ---: | ---: |
| 1269 | 1133 | 1131 | 64 |
| 1270 | 1133 | 1131 | 64 |
| 1271 | 1133 | 1131 | 64 |
| 1272 | 1131 | 64 | 64 |
| 1273 | 1125 | 64 | 64 |

This is neither a rounding correction nor a camera shake. The requested boundary
was already 64 before the mismatch; making it immediately effective loses the
old-bound clamp on the crossing update. Checkpoint bounds alone do not recreate
this state. The current comparison adapter imports effective limits once but
does not yet import/execute their pending transition.

## Native state and static translation targets

The existing shared catalog distinguishes effective limits `$1E66..1E6D` from
requests. Camera structure offsets are:

| Offset | Meaning observed in the native controller |
| --- | --- |
| `+05`, `+08` | Integer camera X/Y |
| `+0A`, `+0C` | Boundary transition step / ordinary follow movement cap; Stag uses 2/8 |
| `+0E`, `+10`, `+12`, `+14` | Effective minimum X, maximum X, minimum Y, maximum Y |
| `+16`, `+18`, `+20`, `+26` | Corresponding requested limits |
| `+22`, `+24` | Saved pre-follow camera X/Y |
| `+28`, `+2A` | Upper/lower player screen Y targets, 96/128 in this replay |
| `+2C`, `+2E` | Horizontal screen targets, both 128 in this replay |

`$00:E166..E26C` updates effective limits after following/clamping. Its expansion
paths consult the player integer position, the native previous-player words
`$09FA/$09FC`, the appropriate screen target and boundary transition step. Translate
the executed comparisons and carry semantics, rather than assuming a constant
linear interpolation or replacing limits with recorded per-frame values.
In particular, `SBC target; ADC #0002; CMP #0004` retains carry from subtraction.
The near-target interval needs a regression for each side before generalizing.

The proposed implementation belongs in the optional X2 gameplay module, with
a device-free model and serialized state. Common camera behavior and default
player physics must remain independent. The hosted replay should import this
native state once and generate later boundary requests from its own level
events. Source requests may be supplied only in explicitly isolated model tests,
not as a hidden correction in the continuous replay.

## Reproduction

`capture_bizhawk_movie.py --trace-camera 1269 1274` emits the camera-context
instruction subset and pre-completion writes to `$1E58..1E97`. It uses private
movie/configuration copies and only reads the original runtime. Write-time PCs
may identify the following instruction; pre-instruction entries retain the
executing PC and P/M/X context. Decode this camera path with M=16, X=8 where
the recorded P register requires it. The evidence exporter validates and retains
both camera CSV hashes alongside the original frame/WRAM/RNG capture.
