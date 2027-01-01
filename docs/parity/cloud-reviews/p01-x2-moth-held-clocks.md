# P01 · X2 clocks retained by movement requests

Five observations had a known image and no remaining count. The
runtime test checks the independent player script against the managed
request on these transitions.

* Both arrivals bind the idle cell at `$2F:A4D1` before the immediate
  pre-walk request at 258. The held atlas row keeps all 80 ticks.
* In Neons the first and second arm shots finish at 450 and 499.
  The fall requests retain images 94 and 98 and the terminal count
  of 255. The arm controller supplies the count before releasing the
  action. A trace without this observation still reports it unavailable.
* Reversing an idle dash in Neons at 811 selects the startup cell
  at `$2F:A614`. The outgoing stop at 812 uses `$2F:A622`. They share
  image 54 and a count of two. The sequence check distinguishes them.

| Run | Previous clock coverage | Current clock coverage | Different |
| --- | ---: | ---: | ---: |
| Neons | 725 | 729 | 0 |
| Burner | 608 | 609 | 0 |
| Slope Jumps | 569 | 569 | 0 |

The two arrivals each have 189 states before the player is present.
No clock is assigned there. Replaying the three traces preserved the
actor pool measurements, the submission order reports and every other
player metric. This checks the reported countdown independently of the
image. Whole-scene rendering and the other script fields are separate.
