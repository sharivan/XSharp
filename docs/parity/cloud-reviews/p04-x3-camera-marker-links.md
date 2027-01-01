# X3 consumed camera markers

An uninitialized type-two camera lock retains the two integer
marker coordinates. $03:DD89 then caches a rectangle pointer.
After $03:DDF3 both scratch words contain the vertical residence
margins. Interpreting them as the entry point would compare a
moving boundary to a fixed placement.

The original admission link at +0C survives this transition.
Its offset from $FA02 identifies a five-byte row in the complete
placement stream. The observer requires a unique active claim,
the live $01/$02 lock header, the rectangle range, both vertical
margins, the stage, family, selector and subtype. A failed check
leaves the marker unavailable. A changed managed coordinate is
reported as different.

The X2 and X3 readers now share the original-stream digest check
and row lookup. X2 retains its own rectangle range and life
selector. X3 also reads the secondary Doppler stream through its
own receipt. The offline path uses the checked source stream,
independently of the managed entity and its reported position.
Private controls decode the US images directly and verify 405 X3
camera placements, 312 X2 placements and 19 X2 lives.

## Replays

| Recording | Fresh | Resident | All actor fields equal | Different | Unavailable |
| --- | ---: | ---: | ---: | ---: | ---: |
| Catfish opening | 8 | 1,574 | 95,183 | 0 | 1,386 |
| Climb to body armor | 6 | 2,788 | 100,361 | 0 | 1,814 |
| Neons to Heart Tank | 14 | 2,738 | 47,230 | 0 | 506 |
| Heart Tank | 2 | 1,710 | 28,512 | 0 | 136 |
| Tornado Fang | 0 | 629 | 151,011 | 0 | 3,069 |
| Frost Shield | 0 | 0 | 475,036 | 0 | 13,404 |

The 9,439 resident markers and 30 fresh markers all agree.
Frost Shield has no resident camera lock. The independent CPU
directory also confirms each sampled rectangle pointer. The
remaining gaps include objects with no submitted priority and
splitters before their first side test. They are still counted
as unavailable. The observation adds no runtime inputs and
does not establish full playback or image parity.

The Python controls passed 166/166, including
`test_movie_scene_camera_links`, `test_x3_camera_marker_links`
and `test_x3_camera_rectangles`.
