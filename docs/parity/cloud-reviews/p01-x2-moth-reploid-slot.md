# P01 · The Reploid's retained main slot

On the first Disk Boy visit, Neons at 397 and Burner at 383 both
exposed 43 rather than zero in the proximity byte. The owner of
`$0D18` immediately before the guard was a Hanged Reploid.

`$01:BDED` calls `$00:DA22` and copies the resident attributes at
`+$11` into `+$34`. The Moth load set supplies `$2B` for this sheet,
also checked independently by the resident-page cartridge test.
The write belongs to initialization. Camera reservation alone leaves
the old byte intact. On reuse the Disk Boy already takes this byte
from its slot and replaces it on its first proximity decision.

A bounded test starts with 7 in the vacant record. Retirement before
initialization preserves 7. One initialization changes the byte to
43 for the next owner. Before this change both paths left 7.
