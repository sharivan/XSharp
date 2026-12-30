# B90 · Three placements at the third weather pedestal

The stage 02 column containing the third [weather orb](x2-weather-placement.md)
also admits two hidden controllers. The type 1 observer $21 uses the
small pool. The orb $20 and the lightning controller $2B use the enemy
pool in that order. Their identical integer coordinates do not make
them the same placement. The links are $FB65, $FB6A and $FB6F.

The camera scan at $00:DC50 reads each link and allocates the first
free header in the selected pool. A failed allocation leaves that
link unclaimed. A repeat of the same search attempts only the missing
placements. Occupancy includes a nonzero second byte even when the
first byte is zero.

| Busy small slots | Busy enemy slots | First scan, master cycles | Repeated scan |
|---:|---:|---:|---:|
| 0 | 0 | 8256 | 3054 |
| 0 | 1 | 8604 | 3054 |
| 0 | 2 | 8952 | 3054 |
| 0 | 14 | 12116 | 6328 |
| 0 | 15 | 11278 | 9602 |
| 1 | 0 | 8430 | 3054 |
| 40 | 0 | 14204 | 10678 |
| 40 | 15 | 17226 | 17226 |

The original CPU took 6580 cycles on the first scan with an already
claimed observer and both enemy slots free. The second scan took 3054.
The [CPU check](../../../tools/parity/test_x2_sponge_column.py) verifies
the allocation records and link writes on two passes with each occupancy
pattern. The measured intervals above are separate controls for
`X2WeatherColumnTests`.

The placement buffer exposes new observers separately from palette and
Item Tracer records. Its caller must supply the small pool mask and opt
into the pending enemy pass. A Scriver-only caller still rejects these
events. This verifies allocation and ownership before initialization.
It does not advance the gravity observer, the lightning controller or
the whole stage clock.
