# P01 · X2 object list selection

The X2 dispatcher at `$00:D88C` reads the object's `+$12`. The selector determines
a list separately from the priority bits in `+$11` and the order within a layer.
A wrong selector can be invisible in a pair comparison when no peer shares the
layer or the two lists happen to put the pair in the same order.

`MovieSceneTrace` now records `draw.x2Queue` for live visible X2 actor sprites
outside X's own dispatcher. A missing property keeps older traces comparable.
An explicit null means the engine has no selector, while zero means list zero.
`compare_movie_scene.py` reports `objQueue` in the matched actor's pool only
after unique ownership and the dispatcher check. It also checks the early or
late `$0B48` pool. Without an initialized native actor requesting submission or a
known managed selector, the observation remains unavailable. The existing
`objPriority` and `sameLayerOrder` comparisons retain their original coverage.

## Private controls before further changes to sprite order

| Unassisted playback | States | Equal | Different | Unavailable |
| --- | ---: | ---: | ---: | ---: |
| Begin with Neons | 918 | 2,070 | 75 | 288 |
| Burner | 798 | 1,322 | 0 | 168 |
| Slope Jumps | 569 | 1,434 | 0 | 527 |

Every pre-existing field of the 2,285 engine states and every previous actor
comparison was unchanged. Of the Neons disagreements, 58 belong to arm trails
and 17 to purple buster satellites. All exchange lists two and six.
Unavailable selectors include 477 Slope chain links and 128 Neons and 73
Burner stage lives. These are separate from cases without a native submission.

The focused C# trace test and the Python selector and validation tests failed
before the changes. The C# trace group passed 46 tests and the Python
comparison group passed 160, including X1 and X3. No timing, actor or drawing
decision consumes comparison results. This check does not establish full movie
or pixel parity.
