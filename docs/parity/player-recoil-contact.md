# Recoil next to a wall

Holding toward a wall can shorten damage recovery in all three games. The
input test uses the side resolved by the **previous** collision pass. A wall
within kick range alone is insufficient. No new blocked event is required.

| Revision | Wall test | Last hurt visit without body armor | Last hurt visit with body armor |
| --- | --- | ---: | ---: |
| X1 USA Rev 1 | $81:86D3 | 30 | 29 |
| X2 USA | $08:9A4D | 30 | 21 |
| X3 USA | $04:86B6 | 30 | 21 |

Count the first dispatch of action $0E as visit one. This initializes the row.
The second and later visits can use held directions at +$37 and saved contact
at +$5E to request $12. The outgoing cell is still submitted. The new
controller starts on the next visit. The transition grants 60 protected
updates and keeps the last physical sweep. The terminal marker takes priority
on the normal recovery visit.

The ordinary row starts at image $33 and uses $34 and $35. Body armor selects
$4D through $4F, halves the magnitude of the initial vertical impulse from
512 to 256 subpixels and shortens the late hold. The horizontal impulse has
magnitude 138 subpixels. The atlas uses the existing hurt sequence for both
rows, with the last cell sampled at the corresponding marker.

## Reproduction

- `tools/parity/test_x1_recoil.py` and `test_x23_recoil_contact.py` run the
  original routines in isolation. Supply the locally approved image paths.
  The latter varies direction, contact, armor and dispatch age, including a
  floor-only control and the terminal visit.
- `PlayerRecoilContactTests` drives the player through the input matrix,
  actual foreground probes, fifth-visit flash and ordinary recovery.
  `X1RecoilWallTests` and `X3RecoilTransitionTests` cover neighboring
  controller behavior. Check the old guard at four updates when diagnosing
  older builds. It missed a held contact as well as early exits.
- A scripted capture has a separate pose clock. These tests make no timing
  claim about the start of a capture or an entire recorded route.
