# Tornado Fang source packet

X3 USA, headerless SHA1 `B226F7EC59283B05C1E276E2F433893F45027CAC`.
This milestone prepares extraction for the weapon adapter; it does not yet
register a playable Tornado Fang in the engine.

The player-weapon directory is `80:F7A8`, reached by `00:DC03`. Its ordinary
actor `0E` calls `01:A9F6` and charged actor `17` calls `01:BE58`.
`80:F8D8` belongs to a different projectile pool and must not be used to
identify player weapons by the same index.

Selection `10` routes through `06:B38B` / `06:B396` to these actors. Base
energy is `0100`, with an additional `0200` for charge. The ordinary controller
distinguishes a first shot and a subsequent two-drill volley by another regular
player-weapon slot's status bit40. It retains a60-update admission marker,
staged five-byte motion rows, contact drilling, reflection and delayed removal.
The charged controller follows native player-image gun offsets, requires held
Shot and remaining energy, periodically debits energy and changes wall pose.
See the retained instructions and `source.json` for the surrounding services.

All42 OAM images and15 animation selectors use sprite13. Ordinary poses0..35
have a zero DMA descriptor: their tiles come from selection's raw program27,
not a per-image upload. Charged rendering additionally cycles programs29..2C.
The exporter resolves these four phases into a separate16-frame atlas, retaining
native pivots and verifying that no OAM part samples an unloaded tile. Projectile
palette50 uses destination offset30; player palette110 uses the common player
loader. The common receiver reflects ordinary0E and accepts charged17 for15
damage; this is a receiver policy, not a universal ordinary damage value.

Regenerate the complete device-free packet and art with:

```powershell
dotnet run --project EnemyExtractor -- --rom XSharp/Assets/ROMs/ZeroIsJegue.mmx --player-weapon x3-tornado-fang --output <output-directory>
```

Validation:93 EnemyExtractor tests passed with the local X2 and X3 ROMs enabled,
including dispatch/palette/script checks and byte-identical repeated exports of
all14 files. Both the42-frame ordinary atlas and16-frame charged phase atlas
contain no missing tiles. Runtime collision, sound, ownership, firing pose and
frame-by-frame original gameplay comparisons remain separate work.
