# X1 Scrap source review

The proposed pile uses packet `x1/32-object-32` from X1 SHA-1
`449A00631208FBCC8D58209E66D0D488674B7FB1`. Its association is invalid.
The catalog names $67 as Vile in Mech Armor. Both $32 and $67 select
sprite group $52 and resource $49 in the directory at $86:A5E4.
The $32 passenger is independently identified in `tools/parity/x1_vile_poses.py`.

The proposed Scrap movement frames 35–39 are exactly the two passes of
selector $0D in group $52 ($AF:C700), two updates per image. The $32 hit
branch at $83:D002 requests $0D through $83:CD18, which creates effect $2C.
The same frame sequence is already covered by `IntroArmorFlashTests.cs`.
This explains why a sheet reserved for the passenger contains those frames.

A static scan of the 13 stage event lists rooted at $85:82C2 found no direct
type-3 placement of $32. This check does not cover dynamic spawns. Neither
the X1 identification catalog nor the empty legacy Scrap class provides
another verified mapping. Keep the optional variant idle until the actual
placement or parent allocation, sprite resources and control path are known.
Falling, landing, damage and death behavior remain unverified.

Run the `X1ScrapReview` filter. The optional source test uses
`XSHARP_TEST_ROM_X1`. The headless case checks spawn with an initial
launch velocity through update 21, spanning the unrelated flash lifetime.
No gameplay or visual parity is claimed.
