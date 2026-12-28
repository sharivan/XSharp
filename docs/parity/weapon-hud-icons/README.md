# Native gameplay weapon-meter glyphs

The previous implementation reused16x16 equipment-menu icons. The original
gameplay HUD instead uploads its own smaller artwork into the meter's lower
cap. Its visible symbol fits a12x11 region, including the existing edge pixels.
Using the menu artwork extended outside that region and made every symbol look
too large. The corrected HUD uses native gameplay pixels at their original size;
the engine's normal HUD/window scale still applies.

Fresh references were captured on2026-12-07: X1 USA449A0063... on Snes9x,
X2 USA63707901... and X3 USAB226F7EC... on BSNESv115+. The private muted
emulators used initialized stages and ordinary R shoulder input. Inventory flags
were supplied for the experiment; stage positions, graphics and palettes were
not injected. The eight normal weapons and applicable Giga Crush, Item Tracer
and Hyper Charge entries were selected by native code. These original resource
abilities remain equipment abilities in XSharp's inventory.

All three native meters use the lower-cap crop `(26,82,12,11)` for the weapon
symbol at the prepared native256x224 viewport. The X glyph uses the equivalent
health-meter crop `(10,82,12,11)`. The complete meter, its height and its position
are not replaced by this change. The compact glyphs, colors and frame alignment
are the subject of this check; it is not a claim of whole-HUD or movie parity.

`EnemyExtractor/Data/WeaponHud/{X1,X2,X3}.json` retain all30 unscaled RGBA
regions, original screenshot hashes, rectangles, ROM identities and cores. The
retention tool verifies native selectors in WRAM (`BDB` in X1; `A0B` in X2/X3)
before accepting each named icon. Source screenshots are raw emulator PNGs;
the retained regions require no graphics dependency to decode or regenerate.
Snes9x exposes VRAM/WRAM but not OAM/CGRAM in this host; the X1 receipt therefore
uses the rendered original pixels rather than pretending those missing domains
were captured.

## Recapture and regenerate

Use `tools/parity/capture_weapon_meter.py` with the options of
`capture_pause_menu.py`. A prepared gameplay state must match the chosen core.
X1 can instead use the native Stage Select route, for example:

```powershell
python tools/parity/capture_weapon_meter.py --rom XSharp/Assets/ROMs/ShittyDash.mmx --bizhawk "C:\Program Files\BizHawk\EmuHawk.exe" --output C:\Temp\x1-meter --x1-stage 1 --wait-frames 0
python tools/parity/retain_weapon_meter_icons.py --game X1 --capture C:\Temp\x1-meter
python -m pip install -r tools/requirements-test.txt
python tools/Export-WeaponHudIcons.py
python -m unittest tools.tests.test_weapon_hud_icons
```

For X2/X3, pass `--state` with an initialized gameplay state and sufficient
`--wait-frames` for READY or dialogue transitions to finish before pausing.
The capture wrapper preserves the original config, ROM and state and uses the
repository's background desktop launcher. The export command alone requires
neither ROMs nor an emulator. Assets remain in separate per-game assemblies;
selecting a glyph does not initialize or mount a native pause menu.

For reproducible exports use Python package `zlib-ng==1.0.0` (encoder
2.2.5). It reproduces all three published atlases byte for byte. With
standard zlib 1.3.2, the final 144 bytes of the X1 scanlines use a
distance of 48 instead of 4,330. Both decode to the original RGBA
pixels, but the compressed stream is one byte shorter. The built-in
zlib fallback is for standalone use on systems without the wheel.

The three published `sourcePacketSha256` values cover CRLF packets.
The exporter restores those line endings for the digest on LF checkouts
as well. All other bytes, including whitespace and the final newline,
participate in the comparison. The source files remain untouched.
